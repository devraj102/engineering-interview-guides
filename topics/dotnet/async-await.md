# Async, Await and Threads in .NET

*A complete guide: understand it, use it in production, and explain it*

Last updated: 24 December 2026

This guide teaches asynchronous code in .NET from the first problem to the decisions an architect makes. It follows one small online shop. The shop asks other systems for answers: a stock service, a courier company, a bank and a database. Each chapter improves the shop, or shows how it breaks.

You need to read C#. You don't need to know anything about threads. Before each result, you are asked to predict it. A wrong prediction teaches more than a correct one.

**How sure can you be of a statement?** Where it matters, the text says which kind it is:

- **Documented:** described in Microsoft's documentation. You can build on it.
- **Implementation detail:** true in the source code or behaviour of .NET 10. Good for understanding, but don't depend on it.
- **Experimentally observed:** we saw it in our runs, on the computer that Sources describes. It may differ on yours.
- **Recommendation:** engineering judgment. Good developers may disagree.

Read it from start to finish once. Later, use the Brush up in chapter 16, or go straight to the production problems.

<!-- toc -->

- [1. Why asynchronous code exists](#1-why-asynchronous-code-exists)
  - [Experiment 1: two hundred customers](#experiment-1-two-hundred-customers)
- [2. The waiter who doesn't wait](#2-the-waiter-who-doesnt-wait)
  - [Experiment 2: ten thousand customers wait](#experiment-2-ten-thousand-customers-wait)
- [3. What happens at an await](#3-what-happens-at-an-await)
  - [Experiment 3: follow the thread](#experiment-3-follow-the-thread)
  - [Experiment 4: an await that doesn't pause](#experiment-4-an-await-that-doesnt-pause)
  - [Experiment 5: one second of calculation](#experiment-5-one-second-of-calculation)
- [4. Words that sound alike](#4-words-that-sound-alike)
- [5. One after another, or together](#5-one-after-another-or-together)
  - [Experiment 6: ask first, wait afterwards](#experiment-6-ask-first-wait-afterwards)
  - [Experiment 7: the courier says no](#experiment-7-the-courier-says-no)
- [6. When something fails](#6-when-something-fails)
  - [Experiment 8: when does it throw?](#experiment-8-when-does-it-throw)
  - [Experiment 9: the email that nobody waits for](#experiment-9-the-email-that-nobody-waits-for)
- [7. Stopping: cancellation and timeouts](#7-stopping-cancellation-and-timeouts)
  - [Experiment 10: listening, or not](#experiment-10-listening-or-not)
  - [Experiment 11: cancelled, but charged](#experiment-11-cancelled-but-charged)
- [8. Blocking on asynchronous code](#8-blocking-on-asynchronous-code)
  - [Experiment 12: the window that freezes](#experiment-12-the-window-that-freezes)
  - [Experiment 13: a server that does nothing](#experiment-13-a-server-that-does-nothing)
- [9. How it works inside](#9-how-it-works-inside)
  - [Experiment 14: a state machine by hand](#experiment-14-a-state-machine-by-hand)
  - [Experiment 15: information that travels along](#experiment-15-information-that-travels-along)
- [10. Threads and shared data](#10-threads-and-shared-data)
  - [Experiment 16: selling what isn't there](#experiment-16-selling-what-isnt-there)
  - [Experiment 17: a door for one](#experiment-17-a-door-for-one)
  - [Experiment 18: who asks the database?](#experiment-18-who-asks-the-database)
- [11. Everyday tools](#11-everyday-tools)
  - [Experiment 19: a channel with little room](#experiment-19-a-channel-with-little-room)
- [12. Eight problems from production](#12-eight-problems-from-production)
  - [Problem 1: everything is slow, and the processor is bored](#problem-1-everything-is-slow-and-the-processor-is-bored)
  - [Problem 2: the process is suddenly gone](#problem-2-the-process-is-suddenly-gone)
  - [Problem 3: some emails were never sent](#problem-3-some-emails-were-never-sent)
  - [Problem 4: charged twice](#problem-4-charged-twice)
  - [Problem 5: after some errors, nothing works any more](#problem-5-after-some-errors-nothing-works-any-more)
  - [Problem 6: the window freezes forever](#problem-6-the-window-freezes-forever)
  - [Problem 7: "A second operation was started on this context"](#problem-7-a-second-operation-was-started-on-this-context)
  - [Problem 8: the worker stops at night, with exit code 0](#problem-8-the-worker-stops-at-night-with-exit-code-0)
- [13. Architecture and design](#13-architecture-and-design)
- [14. Preparing for the interview](#14-preparing-for-the-interview)
- [15. Answers](#15-answers)
- [16. Brush up](#16-brush-up)
- [17. Sources](#17-sources)

<!-- /toc -->

## 1. Why asynchronous code exists

### A page that works

Our shop shows a delivery date on every product page. The date comes from the courier company, over the network. The courier needs half a second to answer.

Here is the page, written twice. Both versions are correct, and both show the right date:

```csharp
app.MapGet("/blocking/{id}", (int id, IHttpClientFactory factory) =>
{
    var courier = factory.CreateClient("courier");
    return courier.GetStringAsync($"/date/{id}").Result;   // the thread stands here
});

app.MapGet("/async/{id}", async (int id, IHttpClientFactory factory) =>
{
    var courier = factory.CreateClient("courier");
    return await courier.GetStringAsync($"/date/{id}");       // the thread is free
});
```

`GetStringAsync` sends the question and returns a **task**: an object that stands for an answer that will come later. The two pages do different things with it. The first one uses `.Result`, which means "stop here until the answer is there". The second one uses `await`. We'll look closely at that word in chapter 3.

A developer tests both. Each page needs about half a second. There seems to be no difference.

### Experiment 1: two hundred customers

**Objective.** Compare the two pages when many customers come at the same moment.

The shop runs as a real web server on a computer with eight processor cores. The courier is a second program, and a third one plays the customers. It sends 200 requests at once and measures how long each customer waits.

**Predict.** The courier needs half a second for each answer, and it can answer everybody at the same time. How long does the slowest customer wait on each page?

**Observe.**

```text
blocking  fastest 1.1 s   middle 2.3 s   slowest 3.3 s   threads 51
```

```text
async     fastest 0.5 s   middle 0.6 s   slowest 0.6 s   threads 9
```

**Explain.** On the `async` page, everybody waited a little more than half a second. On the `blocking` page, half of the customers waited more than two seconds, and the slowest more than three. (The number of threads is the highest that we saw. The next chapter explains what it means.)

We repeated the run twice. Both times, the slowest customer on the `blocking` page then waited 8.6 seconds. The slowest on the `async` page never waited longer than 0.7 seconds.

The courier wasn't slower, and the shop had nothing more to calculate. In fact, the shop's processor had almost nothing to do. It was a queue of customers in front of a computer that was idle.

**Apply.** One user on a developer's machine can't show this difference. It appears only when many requests wait at the same time, which means on your busiest day.

### Where the time went

Follow one request through the `blocking` page:

1. The server receives the request and gives it to a **thread**. A thread is a worker inside the program. It executes your code, one line after another.
2. The thread sends the question to the courier. That takes far less than a millisecond.
3. The thread waits for half a second. It does nothing, and it can't do anything else.
4. The answer arrives. The thread builds the page, which again takes almost no time.

So the thread was busy for perhaps one millisecond, and occupied for five hundred. A server has only a limited number of threads ready. When all of them are waiting, the next customer waits too, although the processor is free.

You could buy a bigger server, but that would be strange: this one isn't working. You could also create one thread for every customer. That helps for a while, but every thread costs memory, and the system must switch between them.

The better question is this: **why does somebody have to stand there while we wait?**

### Check your understanding

**Check yourself 1.** The courier becomes faster and answers in 5 milliseconds. Does the difference between the two pages disappear for 200 customers? What would you expect?

**Check yourself 2.** Another page calculates a discount for half a second and calls nobody. Would the idea "don't stand there while you wait" help it? ([Answers](#15-answers))

## 2. The waiter who doesn't wait

### A restaurant

Think of a restaurant with a few waiters and many tables.

A waiter takes an order from table 5 and brings it to the kitchen. The meal needs twenty minutes. In a badly run restaurant, the waiter now stands at the kitchen door for twenty minutes until the plate appears. With eight waiters, the restaurant can serve eight tables. The ninth table waits, although nobody is really working in the dining room.

No real restaurant does this. The waiter gives the order to the kitchen and gets a **ticket number**. On a note, the waiter writes what to do when the plate is ready: "ticket 12, table 5, bring bread, too". Then the waiter serves other tables. When the kitchen calls number 12, **any** free waiter takes the note and goes on.

This picture explains most of the guide:

| In the restaurant | In .NET | What it does |
| --- | --- | --- |
| A waiter | A **thread** | Executes code. It can do only one thing at a time. |
| The team of waiters | The **thread pool** | Keeps threads ready and gives them work |
| The kitchen | The database, the courier, the disk | Works outside our program |
| The ticket | A **task** | Stands for an answer that will come |
| The note | The **continuation** | Says what to do when the answer is there |

An operation where our program waits for somebody outside is called **input/output**, or **I/O**: a database query, an HTTP call, reading a file. Code that calculates uses the processor, which is also called the **CPU**. We'll call the two kinds **I/O-bound** and **CPU-bound**. A waiter can walk away from the kitchen door. A waiter who is cutting the bread can't.

### Where threads come from

A program starts with one thread. You can create more yourself. .NET then asks the operating system for a new thread, and the operating system gives it a stack, the memory for its method calls. It also decides which thread runs on which processor core, and for how long. When a core changes from one thread to another, the state of the first is saved, and the state of the second is loaded. This is a **context switch**.

How much does your own thread cost? We created 1,000 of them without any work, and compared them with 1,000 empty calls of `Task.Run`:

```csharp
var threads = new List<Thread>();
for (var i = 0; i < 1000; i++)
{
    var thread = new Thread(() => { }) { IsBackground = true };
    thread.Start();
    threads.Add(thread);
}
threads.ForEach(t => t.Join());              // wait until all have ended
```

Then we let 1,000 threads wait, and 1,000 tasks. Windows reported the number of threads:

```text
1,000 new threads:        368.8 ms
1,000 tasks in the pool:    1.9 ms
1,000 waiting threads:     39 MB more, 1000 more threads in Windows
1,000 waiting tasks:     0.3 MB more, 1 more threads in Windows
```

A new thread took about a third of a millisecond. A waiting thread also needed far more memory than a waiting task. (For threads, we measured the memory of the process, and for tasks, what .NET allocated.) Context switches cost time, too, but this test doesn't measure them.

### The thread pool

That's why .NET keeps a team. In ASP.NET Core, each request runs on a thread from the **thread pool**. When the thread is finished, it goes back to the team and takes the next piece of work from a queue.

You seldom need a thread of your own, except for work that keeps a thread busy all the time. There is one more difference: pool threads are **background threads**, and the program doesn't wait for them when it ends. Your own thread is a **foreground thread**, unless you set `IsBackground`, and it keeps the program alive ([documented](https://learn.microsoft.com/en-us/dotnet/standard/threading/foreground-and-background-threads)).

How large is the team? It grows in two steps:

- **Up to a minimum,** new threads are added as soon as they're needed. The minimum is the number of processors by default ([documented](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.setminthreads)). On our computer, it is eight.
- **Above the minimum,** the pool becomes careful. It adds threads slowly, because too many of them make a program slower ([documented](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool)).

That's why experiment 1 went wrong so quickly: new waiters were hired only a few at a time.

### Who waits, if no thread does?

If no thread waits for the courier's answer, who does? Nobody in our program. The question has left the computer. Later, the network card receives the answer and tells the operating system. The operating system tells .NET, and .NET puts the continuation into the queue of the thread pool. Only then is a thread needed again, for a very short time.

Our picture has a limit here. In a kitchen, cooks are working. In .NET, there is no hidden thread behind an I/O operation that "does the waiting". If there were one, we'd have gained nothing.

### Experiment 2: ten thousand customers wait

**Objective.** Count the threads that are needed while many operations wait.

```csharp
static async Task CustomerAsync() => await Task.Delay(2000);     // waits for 2 s
```

```csharp
var customers = Enumerable.Range(1, 10_000).Select(_ => CustomerAsync()).ToList();
Say($"customers waiting: {customers.Count(c => !c.IsCompleted)}");
await Task.Delay(1000);
Say($"still waiting: {customers.Count(c => !c.IsCompleted)}");
Say($"threads in the pool: {ThreadPool.ThreadCount}");
await Task.WhenAll(customers);
Say("everybody is served");
```

`Task.Delay` stands for any slow answer from outside. It completes after the given time, and like a network call, it doesn't occupy a thread. `Say` prints the time since the start and the number of the thread that runs the line. We number the threads in the order in which we first see them.

**Predict.** Ten thousand customers wait at the same time. How many threads does the pool have after one second: about ten thousand, a few hundred, or fewer?

**Observe.**

```text
 0.0 s  thread 1  customers waiting: 10000
 1.1 s  thread 2  still waiting: 10000
 1.1 s  thread 2  threads in the pool: 2
 2.0 s  thread 2  everybody is served
```

**Explain.** Ten thousand customers were waiting, and the pool had two threads. Each customer got a ticket and left. After two seconds, one or two threads were enough to finish the rest.

**Apply.** Waiting isn't work. A server that awaits its calls is limited by memory, by connections and by the systems it calls, and no longer by its number of threads.

### Doing it by hand

Without any special help, you could hand over a function that is called later:

```csharp
static void ShowPage(int product, Action<string> done, Action<Exception> failed)
{
    StockAsync(product).ContinueWith(stock =>
    {
        if (stock.IsFaulted) { failed(stock.Exception!); return; }
        CourierAsync(product).ContinueWith(courier =>
        {
            if (courier.IsFaulted) { failed(courier.Exception!); return; }
            done($"{stock.Result} left, delivery on {courier.Result}");
        });
    });
}
```

```text
 0.0 s  thread 1    stock: question sent
 0.0 s  thread 1  the thread is free
 0.3 s  thread 2    stock: answer received
 0.9 s  thread 2  7 left, delivery on Friday
```

It works: the first thread was free immediately. Such a function is a **callback**.

But look at the code. We only wanted this: ask for the stock, then ask the courier, then show the page. Now the order is hidden in brackets, and errors must be checked after each step, because a `catch` can't reach into a function that runs later.

`async` and `await` give us this behaviour in the readable form of the `blocking` page.

### In exact words

- A **thread** has a stack, and is what the operating system gives processor time.
- The **thread pool** is a set of reusable background threads.
- A **task** is an object that represents an operation and its later result. It isn't a thread. `Task.Run` uses a pool thread. An asynchronous I/O operation uses none while it waits.
- A **continuation** is the code that runs after a task is completed.

### Check your understanding

**Check yourself 3.** A colleague says, "With async, the database call runs on a background thread." What would you correct?

**Check yourself 4.** Eight threads, 100 requests, and each one calculates for 100 milliseconds. What does the ninth request experience, and would tickets help? ([Answers](#15-answers))

## 3. What happens at an `await`

### Two words

Here is a method that asks the stock service. The service is simulated, and needs 0.3 seconds:

```csharp
static async Task<int> StockAsync(int product)
{
    Say("  stock: question sent");
    await Task.Delay(300);                       // the stock service needs 0.3 s
    Say("  stock: answer received");
    return 7;
}
```

The two words have different jobs:

- **`async`** is a note to the compiler: "this method may pause, so prepare it for that". It doesn't start a thread, and it doesn't make anything run in the background.
- **`await`** marks a place where the method **may** pause. It means: "if the answer isn't there yet, write the note, and let the thread go".

The method returns `Task<int>`, although we write `return 7`. The caller gets the ticket, and the number 7 is delivered through the ticket later. A method without a result returns `Task`.

### Experiment 3: follow the thread

**Objective.** See who runs which line, and when the caller gets control back. As on a web server, the page starts on a thread of the pool.

```csharp
Say("page: start");
Task<int> question = StockAsync(42);
Say($"page: I have a task. Completed? {question.IsCompleted}");
int left = await question;
Say($"page: {left} left");
```

**Predict.** In which order do these four lines appear: "question sent", "I have a task", "answer received", "7 left"? Does the call start a new thread?

**Observe.**

```text
 0.0 s  thread 1  page: start
 0.0 s  thread 1    stock: question sent
 0.0 s  thread 1  page: I have a task. Completed? False
 0.3 s  thread 1    stock: answer received
 0.3 s  thread 1  page: 7 left
```

**Explain.** Read it line by line:

1. The page starts on thread 1.
2. It calls `StockAsync`. This is an ordinary method call. The **same thread** enters the method and sends the question. No new thread was started.
3. In `StockAsync`, the thread reaches `await Task.Delay(300)`. The answer isn't there. So the rest of the method is written on a note, and `StockAsync` **returns to its caller** with a task that isn't completed.
4. The page prints that it has a task. Then it reaches its own `await`. This task isn't completed either, so the page pauses as well. Thread 1 has nothing left to do here, and goes back to the pool.
5. After 0.3 seconds, the timer rings. A thread takes the note and continues `StockAsync` after its `await`. The method ends, so its task is completed with the value 7.
6. This completes what the page was waiting for, so the page goes on.

```mermaid
sequenceDiagram
    participant T as Thread
    participant P as Page
    participant S as StockAsync
    participant O as Outside world
    T->>P: runs the page
    P->>S: call
    S->>O: question
    S-->>P: a task, not completed
    Note over P: await: writes a note
    P-->>T: free for other work
    O->>T: answer: any free thread continues
    T->>S: after the await
    S-->>P: the task is completed with 7
    T->>P: after the await
```

*The thread leaves at the first await that must really wait, and some thread comes back when the answer is there.*

In this run, the same thread came back. In our callback example, another one did. In ASP.NET Core and in console programs, you can't rely on either, because any free waiter may take the note.

**Apply.** The name for the part after the `await` is the **continuation**. Everything the method needs to continue is kept for it: the local variables, and the place where it stopped. So after an `await`, you still have your variables, but perhaps not your thread.

**Check yourself 5.** In `StockAsync`, somebody replaces `await Task.Delay(300)` with `Thread.Sleep(300)`. Which line of the output changes its place?

### Experiment 4: an `await` that doesn't pause

**Objective.** Find out whether every `await` lets the thread go.

The shop now remembers the prices it has already read. (Only one page runs here. With many at once, this simple dictionary wouldn't be safe, as chapter 10 shows.)

```csharp
static readonly Dictionary<int, decimal> Prices = new() { [42] = 19.90m };

static async Task<decimal> PriceAsync(int product)
{
    if (Prices.TryGetValue(product, out var known)) return known;  // no wait
    await Task.Delay(300);                                       // ask the database
    return Prices[product] = 24.90m;
}
```

```csharp
foreach (var product in new[] { 42, 43, 43 })
{
    Say($"ask for the price of {product}");
    var task = PriceAsync(product);
    Say($"  completed at once? {task.IsCompleted}");
    Say($"  price {await task}");
}
```

**Predict.** Product 42 is known. Product 43 isn't known the first time. For which calls is the task already completed when it is returned?

**Observe.**

```text
 0.0 s  thread 1  ask for the price of 42
 0.0 s  thread 1    completed at once? True
 0.0 s  thread 1    price 19.90
 0.0 s  thread 1  ask for the price of 43
 0.0 s  thread 1    completed at once? False
 0.3 s  thread 1    price 24.90
 0.3 s  thread 1  ask for the price of 43
 0.3 s  thread 1    completed at once? True
 0.3 s  thread 1    price 24.90
```

**Explain.** For product 42, the method never came to an `await`. It ran from start to end like any normal method and returned a task that was already completed. The page's own `await` then looked at the ticket, saw that the plate was already there, and went on without a pause. The same happened with the second question for product 43.

So the rule is: **an `await` pauses only if the task isn't completed yet.** This case is called **synchronous completion**.

**Apply.** An `async` method runs on the caller's thread until its first `await` that must really wait. This has two sides. An answer that is already known costs very little. But everything before that point also keeps the caller busy, as the next experiment shows.

### Experiment 5: one second of calculation

**Objective.** See what `async` does for code that calculates.

```csharp
static async Task<int> InvoiceAsync()
{
    Say("  invoice: calculating");
    var sum = 0;
    var end = DateTime.UtcNow.AddSeconds(1);
    while (DateTime.UtcNow < end) sum++;         // one second of real work
    await Task.Delay(100);                       // then save the file
    return sum;
}
```

```csharp
Say("page: start");
var invoice = InvoiceAsync();
Say("page: I have the task");
await invoice;
Say("page: done");
```

**Predict.** `InvoiceAsync` is an `async` method, and the page doesn't await it at first. When does "I have the task" appear?

**Observe.**

```text
 0.0 s  thread 1  page: start
 0.0 s  thread 1    invoice: calculating
 1.0 s  thread 1  page: I have the task
 1.1 s  thread 1  page: done
```

**Explain.** The page got its task only after one second. There was no `await` during the calculation, so the thread couldn't leave. It was cutting the bread. The word `async` changed nothing about it.

**Apply.** Asynchronous code helps while you **wait**. It doesn't make a calculation faster, and it doesn't move it to another thread. If you want that, you must say so, with `Task.Run`. Chapter 11 explains when it helps, and why it seldom does in a web application.

### The rule for callers

If a method returns a task, its caller should await it. Then the caller becomes `async`, too, and so does the caller's caller, up to the framework. ASP.NET Core awaits your endpoint, so the chain ends there. This is often called **async all the way**. Chapter 8 shows what happens when somebody breaks the chain.

### In exact words

- An `async` method runs on the caller's thread until it awaits a task that isn't completed.
- There, the method saves its state, registers its continuation with that task, and returns its own task to the caller. The thread is free.
- When the operation is completed, the continuation runs on a pool thread, and it can be any of them. Usually it's queued. It can also run directly on the thread that completed the task. If there is a synchronization context, as in a window program, the continuation goes there instead (chapter 8).
- If the awaited task is already completed, the method simply goes on, on the same thread.
- The compiler turns the `async` method into a **state machine**, which holds that state (chapter 9). A task alone has none.

### Check your understanding

**Check yourself 6.** A method has the word `async`, but contains no `await`. On which thread does it run, and when does the caller get control back?

**Check yourself 7.** After an `await`, a method reads a variable that belongs to one thread, a so-called `[ThreadStatic]` field. Why is that dangerous in ASP.NET Core? ([Answers](#15-answers))

## 4. Words that sound alike

Many explanations are confusing because several words are used for one thing. Let's give each its own meaning before we go on.

| Word | What it means | In the restaurant |
| --- | --- | --- |
| **Asynchronous** | You start something and don't stand there until it ends. | Leaving the kitchen door with a ticket |
| **Concurrent** | Several pieces of work are in progress during the same time. | One waiter looks after five tables. |
| **Parallel** | Several pieces of work are executed at the same instant, on several cores. | Three waiters carry plates at once. |
| **Multithreaded** | Several threads are used. | There is more than one waiter. |
| **Blocking** | A thread waits and can't do anything else. | Standing at the kitchen door |
| **Non-blocking** | Waiting without holding a thread | The ticket |

Experiment 2 was concurrent, but hardly parallel: ten thousand customers in progress, and two threads. A large calculation that is divided over eight cores is parallel, and there may be nothing asynchronous about it.

The life of a task also has separate moments:

| Moment | What happens | Where you see it |
| --- | --- | --- |
| **Started** | The work begins. | At the **call**: `var task = StockAsync(42)` |
| **Completed** | The result, an error or a cancellation is stored in the task. | `task.IsCompleted` |
| **Awaited** | Somebody wants the outcome, and gets the result or the error. | `await task` |

The most useful line in this table is the first one. **The call starts the work. The `await` only waits for it.** The next chapter is built on this difference.

A completed task has one of three states. **RanToCompletion** means that it has a result. **Faulted** means that it holds an exception. **Canceled** means that it was stopped before it was finished. A task never changes again after that, so you can await the same task several times and always get the same outcome.

## 5. One after another, or together

### A slow page made of fast answers

The product page has grown. It now shows the stock, the delivery date and the reviews. These come from three services that need 0.3, 0.5 and 0.4 seconds:

```csharp
Reset();
var stock = await Stock(42);                 // 0.3 s
var courier = await CourierAsync(42);        // 0.5 s
var reviews = await ReviewsAsync(42);        // 0.4 s
Say($"one after another: {stock}, {courier}, {reviews}");
```

```text
 1.2 s  thread 1  one after another: 7, Friday, 4.5 stars
```

Nothing blocks a thread here. The shop can serve thousands of such pages. But this one customer still waits for 1.2 seconds, because each question is asked only after the previous answer has arrived.

That's an important distinction. Asynchronous code makes the **server** serve more customers. It doesn't make **one page** faster by itself.

### Experiment 6: ask first, wait afterwards

**Objective.** Start all three questions before waiting for any of them.

```csharp
Reset();
var stock = Stock(42);                       // started
var courier = CourierAsync(42);              // started
var reviews = ReviewsAsync(42);              // started
await Task.WhenAll(stock, courier, reviews); // wait for all three
Say($"B: {await stock} left, {await courier}, {await reviews}");
```

**Predict.** The answers need 0.3, 0.5 and 0.4 seconds. When is the page ready?

**Observe.** Version A is the code from above. Version B is the new one:

```text
 1.2 s  thread 1  A: 7 left, Friday, 4.5 stars
 0.5 s  thread 2  B: 7 left, Friday, 4.5 stars
```

**Explain.** The three calls start the work, one right after the other. Now three tickets are open. `Task.WhenAll` returns a task that is completed when all three are. So the page waits as long as the **slowest** answer needs, and not for the sum.

After `WhenAll`, each `await` finds a completed task and only fetches its result.

**Apply.** Ask yourself for each call: does it need the answer of the one before? The stock, the courier and the reviews don't depend on each other. But "charge the card" must wait for "reserve the helmet". Together is only for independent work.

**Check yourself 8.** Somebody writes `await Task.WhenAll(Stock(42))` and, on the next line, `await Task.WhenAll(CourierAsync(42))`. Do the two calls overlap?

### What must not run together

Some objects can do only one thing at a time. The most important one in everyday work is the database context of Entity Framework Core. This looks like a clever improvement:

```csharp
var count = db.Orders.CountAsync();
var sum = db.Orders.SumAsync(o => o.Total);  // the same context
await Task.WhenAll(count, sum);
```

We ran exactly this code 200 times against a real SQL Server:

```text
200 tries, 199 errors
InvalidOperationException:
A second operation was started on this context instance before a previous
operation completed. This is usually caused by different threads concurrently
using the same instance of DbContext. For more information on how to avoid
threading issues with DbContext, see
https://go.microsoft.com/fwlink/?linkid=2097913.
5000 orders, 12502500.00 in total
```

(The last line belongs to the correct version below.)

One context has one connection and one list of the objects that it follows. It [doesn't support several operations at once](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues). Look at the count, too: 199 errors and not 200. Now and then, the first query is finished before the second one begins, and nothing happens. We repeated it several times, and one or two of the 200 tries always succeeded. A test that passes once doesn't prove that this code is right.

If you really need two queries at once, give each its own context:

```csharp
async Task<T> ReadAsync<T>(Func<ShopDb, Task<T>> query)
{
    await using var own = await factory.CreateDbContextAsync();
    return await query(own);
}

var count = ReadAsync(x => x.Orders.CountAsync());
var sum = ReadAsync(x => x.Orders.SumAsync(o => o.Total));
Console.WriteLine($"{await count} orders, {await sum} in total");
```

The price: two connections instead of one, and two separate transactions. Often, one after the other is the better choice. Best of all is one query that returns both numbers.

### Two hundred at once

Every evening, the shop prints labels for all orders of the day. A label comes from the courier. With `WhenAll`, that is one line of code. But the courier accepts only 20 requests at a time and refuses the rest.

### Experiment 7: the courier says no

**Objective.** Compare "all at once" with "ten at a time".

```csharp
await Task.WhenAll(orders.Select(id => PrintLabelAsync(id)));      // all at once
```

```csharp
await Parallel.ForEachAsync(
    orders,
    new ParallelOptions { MaxDegreeOfParallelism = 10 },
    async (id, stop) => await PrintLabelAsync(id, stop));
```

`Parallel.ForEachAsync` goes through a list and keeps a limited number of operations in progress. When one is finished, it starts the next one.

**Predict.** There are 200 orders, and each label needs 0.1 seconds. How many labels are printed by each version?

**Observe.**

```text
all at once   0.2 s   printed  20   refused 180   most at once  22
ten at a time  2.2 s   printed 200   refused   0   most at once  10
```

**Explain.** The first version sent 200 questions within a moment. The courier accepted the first 20 and refused 180. We were quick, and had 20 labels.

The second version never had more than ten questions open. It needed two seconds and printed all 200.

**Apply.** While a call blocked a thread, the number of threads was a natural limit. Asynchronous code removes that limit, and with it a protection that nobody had noticed. **So you must choose a limit yourself** whenever the length of a list decides how many calls are made. The number comes from the other side: what does the courier, the database or its connection pool allow?

If you don't choose, `Parallel.ForEachAsync` uses [the number of processors](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync). That has nothing to do with what the courier can take, so set the number.

That number counts for **all** your servers together. If the courier allows 20 calls and you run four servers, each may use only five. When a fifth server starts at noon, the sum is wrong again. There are three ways out: divide the limit and leave room for growth, send all label work through a queue to one worker, or use a limiter that all servers share. The first wastes some capacity, the second adds a program, and the third adds a call and one more thing that can fail.

### At the same time, or per second?

There are two kinds of limits, and they are easily confused:

- A **concurrency limit** says how many calls may be open **at the same time**.
- A **rate limit** says how many calls may be made **in a period**, for example 50 per second.

You can keep one and break the other. Another service of the courier answers in about 0.05 seconds and allows 50 calls per second. Ten at a time sounds careful. But each of the ten places is free again after 0.05 seconds, so that's up to 200 calls per second.

For a rate, .NET has the package [`System.Threading.RateLimiting`](https://learn.microsoft.com/en-us/dotnet/core/extensions/http-ratelimiter), which ASP.NET Core already contains. A **token bucket** is a bucket that is filled at a steady speed. Each call takes one token, and waits if the bucket is empty:

```csharp
using var limiter = new TokenBucketRateLimiter(new()
{
    TokenLimit = 4,                          // at most four tokens saved up
    TokensPerPeriod = 4,
    ReplenishmentPeriod = TimeSpan.FromMilliseconds(100),   // 40 per second
    QueueLimit = int.MaxValue                // the others wait in a queue
});

await Parallel.ForEachAsync(orders, ten, async (id, stop) =>
{
    using var permit = await limiter.AcquireAsync(1, stop);
    if (await PrintLabelAsync(id, stop)) Interlocked.Increment(ref ok);
});
```

(`ten` is the option from above, with at most ten at a time.) We printed 200 labels, first with ten at a time only, and then also with the token bucket:

```text
ten at a time              0.4 s   printed  50   refused 150
and at most 40 per second  5.0 s   printed 200   refused   0
```

Without the second limit, the courier refused 150 labels. With it, the work took five seconds, and nothing was refused. That's 200 labels at 40 per second, with a little room below the courier's limit.

With a smaller queue, `AcquireAsync` can also say no. Then check `permit.IsAcquired` before the call.

Use both limits if the other side has both. The error code is often the same, 429, so read its documentation. Some services also say in a `Retry-After` header how long to wait. And like the first limit, this one counts for all your servers together.

### When one of many fails

One order has no address, and its label can't be printed. What happens to the others? We ran 200 orders with at most ten at a time, and let order 25 fail. The second version catches errors for each order:

```csharp
var failed = new ConcurrentBag<(int Order, string Reason)>();
await Parallel.ForEachAsync(orders, ten, async (id, stop) =>
{
    try
    {
        await PrintLabelAsync(id, stop);
    }
    catch (Exception ex) when (!stop.IsCancellationRequested)
    {
        failed.Add((id, ex.Message));
    }
});
```

```text
without a catch inside:  27 of 200 printed. Order 25 has no address
with a catch inside:     199 of 200 printed, 1 on the list of failures
```

Without the inner `catch`, one bad order stopped the evening's work. `Parallel.ForEachAsync` starts nothing new after the first exception, and signals the token that it gave to the running calls. In four runs, 27 to 29 labels were printed. That's the opposite of `WhenAll`, which lets everything finish, as the next chapter shows.

So decide: if one failure makes the rest useless, let it stop. If the items are independent, catch each error, collect it, and report the list at the end. (The `when` line is explained in chapter 7.)

### Showing answers as they arrive

Three couriers make an offer, and the page should show each offer as soon as it's there. `Task.WhenEach`, new in .NET 9, returns the tasks in the order in which they are **completed**:

```csharp
Task<string>[] quotes =
    [Quote("North", 500), Quote("Fast", 200), Quote("Blue", 350)];
await foreach (var quote in Task.WhenEach(quotes))
    Say($"show the offer from {await quote}");
```

```text
 0.3 s  thread 1  show the offer from Fast
 0.4 s  thread 1  show the offer from Blue
 0.5 s  thread 1  show the offer from North
```

`await foreach` is a loop that may pause between two elements. We'll meet it again in chapter 11.

### In exact words

- `Task.WhenAll` doesn't start work. It returns a task that is completed when all given tasks are completed.
- Independent I/O calls that are started together are **concurrent**. The total time is about that of the slowest.
- A `DbContext` isn't thread-safe and allows one operation at a time.
- A **concurrency limit** bounds the open operations: `SemaphoreSlim`, or `MaxDegreeOfParallelism`. A **rate limit** bounds the operations in a period: a `RateLimiter`.

### Check your understanding

**Check yourself 9.** Inside a loop over 50 orders, a developer writes `await PrintLabelAsync(id)`. How many requests does the courier see at the same time? Is that good or bad?

**Check yourself 10.** A page makes three independent calls together, and it now needs 0.5 seconds instead of 1.2. What has become worse for the services behind it?

**Check yourself 11.** An API allows 100 calls per second. Each call takes 0.2 seconds. How many may be open at the same time so that you stay just at the limit? What happens if the API suddenly answers in 0.05 seconds? ([Answers](#15-answers))

## 6. When something fails

### An error needs a place to go

In normal code, an exception travels up to whoever called the method. But when `StockAsync` fails after half a second, its caller has long gone on. Nobody is standing there to catch anything.

So the exception is written on the ticket. The task stores it, and whoever awaits the task gets it.

### Experiment 8: when does it throw?

**Objective.** Find the exact line where an error appears.

```csharp
static async Task<string> FailAsync(string name, int milliseconds)
{
    await Task.Delay(milliseconds);
    throw new InvalidOperationException($"{name} is down");
}

static async Task<string> SlowAsync()
{
    await Task.Delay(600);
    Say("reviews: finished anyway");
    return "4.5 stars";
}
```

```csharp
Task<string>? courier = null;
try
{
    courier = FailAsync("courier", 200);
    Say("the call itself didn't fail");
    await Task.Delay(400);
    Say($"status: {courier.Status}. Still no exception here");
    await courier;
}
catch (InvalidOperationException ex)
{
    Say($"caught at the await: {ex.Message}");
}
```

**Predict.** The courier fails after 0.2 seconds. We wait for 0.4 seconds before we await the task. At which line do we land in the `catch`?

**Observe.**

```text
 0.0 s  thread 1  the call itself didn't fail
 0.4 s  thread 1  status: Faulted. Still no exception here
 0.4 s  thread 1  caught at the await: courier is down
```

**Explain.** The call didn't fail. At 0.4 seconds, the task had been in the state **Faulted** for a while, and still nothing had happened to us. Only the `await` took the exception out of the task and threw it, in the normal way, into the normal `catch`.

**Apply.** The `try` must surround the **`await`**, not only the call. This code has a hole:

```csharp
Task<string> AskAsync()
{
    try { return CourierAsync(42); }     // no await: the catch sees nothing
    catch (HttpRequestException) { return Task.FromResult("unknown"); }
}
```

The method returns the ticket before the error exists. With `return await CourierAsync(42)` in an `async` method, the `catch` works. The same is true for `using`: without the `await`, the object is disposed while the work is still using it.

### Two errors, one exception

What if several tasks fail? Here, the courier fails after 0.3 seconds and the stock service after 0.1. The reviews need 0.6 seconds and succeed:

```csharp
var all = Task.WhenAll(
    FailAsync("courier", 300), FailAsync("stock", 100), SlowAsync());
try
{
    await all;
}
catch (Exception ex)
{
    Say($"caught: {ex.Message}");
    foreach (var each in all.Exception!.InnerExceptions)
        Say($"  inside the task: {each.Message}");
}
```

```text
 0.6 s  thread 1  reviews: finished anyway
 0.6 s  thread 1  caught: courier is down
 0.6 s  thread 1    inside the task: courier is down
 0.6 s  thread 1    inside the task: stock is down
```

There are three surprises in it:

1. **`WhenAll` waited for everybody.** The first failure came after 0.1 seconds, but the `catch` ran after 0.6. `WhenAll` doesn't stop the others when one fails.
2. **`await` threw only one exception.** The task holds both, in an `AggregateException`, which is a container for several errors. If each one matters, read them from the task, as above.
3. **It wasn't the first in time.** Stock failed first, and we caught the courier's error. In our run, it was the first in the order of the list. (We didn't find a promise about this order in the documentation, so don't build on it.)

If you need to know which calls failed, look at each task after the `catch`. It knows its own state.

### Experiment 9: the email that nobody waits for

**Objective.** See what happens to an error when there is no `await`.

After an order, the shop sends an email. The customer shouldn't wait for it, so a developer doesn't wait either. The mail server is down. Here is the first version. Its method returns `void` instead of `Task`:

```csharp
static async void SendMail(int order)            // async void
{
    await Task.Delay(200);
    throw new InvalidOperationException("The mail server is down");
}
```

```csharp
try
{
    SendMail(1001);                          // nothing to await
    Say("mail: no error");
}
catch (Exception ex)
{
    Say($"caught: {ex.Message}");
}
await Task.Delay(1000);
Say("the shop is still open");
```

**Predict.** There is a `try` and a `catch` around the call. Does it catch the error? Is the shop still open?

**Observe.** The part below the line is what the operating system received when the program ended:

```text
 0.0 s  thread 1  mail: no error
--- stderr, the process ended
Unhandled exception. System.InvalidOperationException: The mail server is down
   at Basics.SendMail(Int32 order)
   at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_1(Object state)
   at System.Threading.ThreadPoolWorkQueue.Dispatch()
   at System.Threading.PortableThreadPool.WorkerThread.WorkerThreadStart()
   ...
```

**Explain.** The whole program is gone. One failed email closed the shop for everybody.

An **`async void`** method has no ticket. Its caller can't await it, and the exception has no task to live in. So it's thrown on a thread of the pool, where nobody can catch it, and an unhandled exception ends the process.

Now the second version. It returns `Task`, but nobody awaits it:

```csharp
_ = SendMailAsync(1001);                     // the same error, but in a task
```

```text
 0.0 s  thread 1  mail: no error
 1.0 s  thread 2  the shop is still open
```

This time, the shop stays open, but the error has vanished. It's stored in a task that nobody looks at. There is no email, no log entry and no alarm. .NET raises an event for such errors, `TaskScheduler.UnobservedTaskException`, but only when the garbage collector finds the task, and the process [doesn't end by default](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception).

**Apply.** Never write `async void`. The one exception is an event handler in a user interface, whose form requires it. There, put a `try` and `catch` around the whole body.

And starting work without waiting, often called **fire and forget**, is a decision: "I accept that this may fail, and that nobody will know." The compiler warns about it with **CS4014**. The `_ =` in our line switches the warning off, so write it only if you mean it. For an email that matters, use a queue. Chapter 11 shows one.

### In exact words

- An `async Task` method stores its exception in the task, and the task becomes **Faulted**. `await` throws it again.
- The task from `WhenAll` holds all exceptions in an `AggregateException`. `await` throws only one of them.
- An exception from `async void` is raised on the synchronization context or on the thread pool, and normally ends the process.
- An exception in a task that nobody awaits is **unobserved**. By default, it doesn't end the process.

### Check your understanding

**Check yourself 12.** A colleague removes the `Task.Delay` from the `async void` version, so it throws before any `await`. Would the `try` around `SendMail` catch the error now?

**Check yourself 13.** You start three calls. Then an ordinary line of code throws, before you reach `WhenAll`. What happens to the three calls? ([Answers](#15-answers))

## 7. Stopping: cancellation and timeouts

### The customer has left

The shop has a report page that needs more than a second to build. An impatient customer closes the browser after 0.7 seconds. Does the shop stop working?

Not by itself. The code is running on the server, and it knows nothing about the browser. ASP.NET Core does notice that the connection is gone, and it can tell your code. But your code must listen.

### Experiment 10: listening, or not

**Objective.** See what happens to work whose customer has left.

```csharp
app.MapGet("/report/{listen}", async (
    bool listen, CancellationToken customerLeft) =>
{
    var token = listen ? customerLeft : CancellationToken.None;
    for (var part = 1; part <= 4; part++)
    {
        await Task.Delay(300, token);        // one part of a slow report
        Say($"report: part {part} ready");
    }
    return "report";
});
```

A **`CancellationToken`** is a signal that somebody can switch on, and that others can look at. If an endpoint has a parameter of this type, ASP.NET Core passes in the signal "the customer has left" ([documented](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/use-http-context#requestaborted)).

The page has two versions. One hands the signal on to `Task.Delay`. The other one ignores it. The clock starts at the first line, so 0.3 seconds after the request.

**Predict.** The customer leaves 0.7 seconds after the request. Which parts are prepared by each version?

**Observe.** Without listening:

```text
 0.0 s  thread 1  report: part 1 ready
 0.3 s  thread 1  report: part 2 ready
 0.6 s  thread 1  report: part 3 ready
 0.9 s  thread 1  report: part 4 ready
```

With the token:

```text
 0.0 s  thread 1  report: part 1 ready
 0.3 s  thread 1  report: part 2 ready
```

**Explain.** The first version built the whole report for nobody. The second one was waiting for part 3 when the signal came. `Task.Delay` ended at once and its task became **Canceled**. The `await` threw an `OperationCanceledException`, and the method was over.

**Apply.** Take the token as a parameter, and pass it on to every call that accepts one: database, HTTP, delays. When a slow system makes customers press "reload" again and again, this keeps the old requests from eating up the capacity that the new ones need.

### Cancellation is a request

Nobody stops your code by force. In .NET, cancellation is **cooperative**: one side asks, and the other side decides when it can stop safely. There are three consequences:

- **No listener, no effect.** A token that isn't passed on does nothing.
- **A calculation must look by itself.** There is no `await` in it that could notice the signal. So it checks now and then:

```csharp
static decimal Total(IReadOnlyList<decimal> prices, CancellationToken stop)
{
    var sum = 0m;
    for (var i = 0; i < prices.Count; i++)
    {
        if (i % 1000 == 0) stop.ThrowIfCancellationRequested();
        sum += prices[i];
    }
    return sum;
}
```

- **You decide what to finish.** After the card is charged, the order must be saved, even if the customer has left. So don't pass the customer's token to that step. Give it its own time limit instead.

The side that gives the signal owns a `CancellationTokenSource`. Dispose it when you're done, because it may hold a timer. `using` does it for you.

### Two reasons to stop

A courier that never answers is as bad as one that answers with an error. So each call to the outside needs a **timeout**, a longest time that we're willing to wait.

`HttpClient` has one already: [100 seconds](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout). No customer waits that long for a delivery date. We want to stop after two seconds, **or** when the customer leaves. A **linked** source combines both signals:

```csharp
async Task<string> DeliveryDateAsync(int id, CancellationToken customerLeft)
{
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(customerLeft);
    stop.CancelAfter(TimeSpan.FromSeconds(2));
    try
    {
        return await http.GetStringAsync($"/date/{id}", stop.Token);
    }
    catch (OperationCanceledException) when (!customerLeft.IsCancellationRequested)
    {
        return "3 to 5 days";                    // the courier was too slow
    }
}
```

Both reasons arrive as the same kind of exception, but they need different answers. If the customer has left, there is nobody to answer, and the exception may simply travel up. If the courier was too slow, the customer is still there, and gets a useful sentence. The `when` line tells them apart.

ASP.NET Core can also limit a whole request, with its [request timeouts middleware](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts). It isn't active by default. It uses the same signal, so again it stops only code that listens. And it changes the meaning of the signal: "the customer has left **or** the request took too long". In the second case, somebody is still waiting for an answer.

Sometimes, the method you call has no token at all. Then you can at least stop waiting:

```csharp
try
{
    await SlowOfferAsync().WaitAsync(TimeSpan.FromMilliseconds(300));
}
catch (TimeoutException)
{
    Say("page: shown without the offer");
}
await Task.Delay(1000);
```

```text
 0.3 s  thread 1  page: shown without the offer
 0.8 s  thread 1  offer: ready
```

The page went on after 0.3 seconds. But look at the second line: the offer was still being prepared, and nobody wanted it any more. **`WaitAsync` stops the waiting, not the work.**

### When one fails, stop the others

If the courier's answer is missing, the rest of a page may be useless. `WhenAll` won't stop the other calls, and a `catch` behind it comes too late, because by then all of them are finished. So the failing call itself must give the signal:

```csharp
using var stop = new CancellationTokenSource();

async Task OrStopAll(Task call)
{
    try { await call; }
    catch { stop.Cancel(); throw; }          // tell the others, then report
}

try
{
    await Task.WhenAll(
        OrStopAll(Courier(stop.Token)), OrStopAll(Reviews(stop.Token)));
}
catch (HttpRequestException ex)
{
    Say($"page: {ex.Message}");
}
```

```text
 0.1 s  thread 1  reviews: stopped
 0.2 s  thread 1  page: courier is down
```

The reviews would have needed a whole second. They stopped after 0.1 seconds, because they were listening.

### Experiment 11: cancelled, but charged

**Objective.** Find out what a timeout tells us about a payment.

The bank needs 0.8 seconds for a payment. The shop waits only 0.5 seconds and then tries once more:

```csharp
async Task<string> PayAsync()
{
    using var time = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
    using var request = new HttpRequestMessage(HttpMethod.Post, $"/pay/{order}");
    if (withKey) request.Headers.Add("Idempotency-Key", $"order-{order}");
    using var answer = await http.SendAsync(request, time.Token);
    return await answer.Content.ReadAsStringAsync(time.Token);
}
```

**Predict.** Both tries end with a timeout. How often was the customer charged?

**Observe.**

```text
Without a key
 0.5 s  thread 1  try 1: TaskCanceledException
 1.0 s  thread 1  try 2: TaskCanceledException
 2.1 s  thread 1  the bank charged order 1001: 2 time(s)
With a key
 0.5 s  thread 2  try 1: TaskCanceledException
 0.5 s  thread 1  try 2: this payment is known
 1.5 s  thread 3  the bank charged order 1002: 1 time(s)
```

**Explain.** Without a key, both tries failed from the shop's point of view, and the customer paid twice. The timeout ended **our waiting**. The question had long arrived at the bank, and the bank did its job.

In the second half, each try sent the same **idempotency key**, a value that means "this is still the same payment". The bank recognised the second try and didn't charge again. (Look at the time, too. The first payment was still running when the second try got its answer. So a known key doesn't mean "paid". Our bank is a small simulation. With a real one, read the state of the payment.)

**Apply.** After a timeout, you don't know whether the work was done. The states are "yes", "no" and "**unknown**". For reading, that's harmless: ask again. For anything that changes something, repeat only with a key, or first ask the other side what happened.

### In exact words

- Cancellation in .NET is **cooperative**. A `CancellationTokenSource` gives the signal, and code that holds the token decides how to react.
- A cancelled operation ends with an `OperationCanceledException`, and its task becomes **Canceled**.
- A **linked** token source is cancelled when any of its sources is.
- A timeout on the client doesn't cancel the work on the server. The result is unknown, so a repeated write needs an **idempotency key**.

### Check your understanding

**Check yourself 14.** A page calls the database with the customer's token and saves the order with it, too. The customer pays and immediately closes the browser. What can go wrong?

**Check yourself 15.** Your logs are full of errors called `TaskCanceledException`. Nobody has complained. What are the two likely causes, and how should each be logged? ([Answers](#15-answers))

## 8. Blocking on asynchronous code

In chapter 1, `.Result` made a page slow. It's time to look at it properly, because this mistake causes most of the serious problems with asynchronous code.

There are three common forms: `task.Result`, `task.Wait()` and `task.GetAwaiter().GetResult()`. They differ only in how they throw exceptions. All three hold the thread until the task is completed. This is called **sync over async**: a synchronous method on top of an asynchronous one.

### Experiment 12: the window that freezes

**Objective.** See how a program can wait for itself.

In a desktop application, only one special thread may touch the window. So after an `await`, the code must come back to **that** thread. In our restaurant, only one waiter is allowed to serve this table, and any note about it goes to that waiter.

.NET has a class for this rule, the **`SynchronizationContext`**. By default, an `await` looks at the current context and later sends the continuation to it. Here is a very small one. It has one thread and a list of work:

```csharp
// One thread does all the work, like the window of a desktop application.
class OneThread : SynchronizationContext
{
    readonly BlockingCollection<(SendOrPostCallback, object?)> _list = [];
    public override void Post(SendOrPostCallback work, object? state)
        => _list.Add((work, state));
    public void Run()
    {
        SetSynchronizationContext(this);
        foreach (var (work, state) in _list.GetConsumingEnumerable()) work(state);
    }
}
```

A button is clicked, and its code asks for a price:

```csharp
static async Task<decimal> PriceAsync(bool anyThread)
{
    Say("price: question sent");
    await Task.Delay(300).ConfigureAwait(!anyThread);
    Say("price: answer received");
    return 19.90m;
}
```

```csharp
Say("button: clicked");
var task = PriceAsync(anyThread: _free);
var inTime = task.Wait(TimeSpan.FromSeconds(3));   // .Result would wait forever
Say(inTime ? $"button: {task.Result}" : "button: gave up after 3 s");
```

`ConfigureAwait(false)` tells the `await`: "I don't need to come back to that context. Any thread will do." In the first run, we don't use it, so `anyThread` is `false`. We give up after three seconds, so that the program can end. With `.Result`, it would wait forever.

**Predict.** The price needs 0.3 seconds. Does the button get it within three seconds?

**Observe.**

```text
 0.0 s  thread 1  button: clicked
 0.0 s  thread 1  price: question sent
 3.0 s  thread 1  button: gave up after 3 s
 3.0 s  thread 1  price: answer received
```

**Explain.** After 0.3 seconds, the answer was there. The note said, "only the waiter of this table". But this waiter was standing at the kitchen door and waiting for exactly this ticket. The waiter can't take the note before the ticket is done, and the ticket can't be done before the waiter takes the note. Two sides wait for each other forever. That's a **deadlock**.

```mermaid
flowchart LR
    A["Thread 1 waits<br/>for the task"] --> B["The task waits for<br/>its continuation"]
    B --> C["The continuation<br/>waits for thread 1"]
    C --> A
```

*A circle of waiting. Remove any one arrow, and it's solved.*

Only when we gave up at 3.0 seconds was the thread free, and the price arrived immediately.

Now the same run with `anyThread` set to `true`:

```text
 0.0 s  thread 1  button: clicked
 0.0 s  thread 1  price: question sent
 0.3 s  thread 2  price: answer received
 0.3 s  thread 1  button: 19.90
```

A second thread took the note, and the circle was broken.

**Apply.** The real repair is the other arrow: use `await` in the button's code, and don't block at all.

### Where is there such a context?

| Kind of application | Context? | What blocking does there |
| --- | --- | --- |
| WPF, Windows Forms, .NET MAUI | Yes, one thread | Freezes the window, and can deadlock |
| ASP.NET on the old .NET Framework | Yes, one thread at a time for each request | Can deadlock the request |
| Blazor | [Yes, one for each user's session](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/synchronization-context) | Freezes that session, and can deadlock |
| ASP.NET Core APIs, workers, console | [No](https://blog.stephencleary.com/2017/03/aspnetcore-synchronization-context.html) | No deadlock of this kind, but a blocked thread |

So `.Result` in an ASP.NET Core API usually doesn't deadlock. That's the reason why it survives code reviews: it works on every developer's machine. It fails in another way.

### Experiment 13: a server that does nothing

**Objective.** Watch a server while its threads are blocked.

The shop has an older page that calls the courier through a synchronous method. Next to it is a page that needs no other system at all:

```csharp
app.MapGet("/sync/{id}", (int id, IHttpClientFactory factory) =>
{
    var courier = factory.CreateClient("courier");
    using var request = new HttpRequestMessage(HttpMethod.Get, $"/date/{id}");
    using var answer = courier.Send(request);    // no task: a synchronous call
    using var reader = new StreamReader(answer.Content.ReadAsStream());
    return reader.ReadToEnd();
});
```

```csharp
app.MapGet("/ping", () => "pong");               // needs nobody
```

We send 200 requests to the old page. Half a second later, one customer opens `/ping`. Meanwhile, the shop prints the state of its pool every second.

**Predict.** How long does `/ping` take? How busy is the processor?

**Observe.**

```text
sync      fastest 2.1 s   middle 6.1 s   slowest 11.3 s   threads 17
/ping, a page that does nothing, needed 10.7 s
```

```text
  0 s    11 threads     30 waiting   CPU 6 %
  1 s    11 threads     38 waiting   CPU 5 %
  2 s    11 threads     30 waiting   CPU 8 %
  3 s    11 threads     24 waiting   CPU 7 %
  4 s    11 threads     21 waiting   CPU 10 %
  5 s    11 threads      3 waiting   CPU 7 %
  6 s    11 threads      1 waiting   CPU 10 %
  7 s    11 threads      1 waiting   CPU 8 %
  8 s    11 threads      1 waiting   CPU 1 %
  9 s    11 threads      1 waiting   CPU 1 %
 10 s    11 threads      1 waiting   CPU 0 %
 11 s    17 threads      2 waiting   CPU 4 %
```

**Explain.** `/ping` has no fault at all, and it needed more than ten seconds. It had to wait for a free waiter, like everybody else. During all this time, the processor was nearly idle.

This state is called **thread pool starvation**: there is work to do, there is processor time to do it, and there is no free thread. The pool added new threads very slowly. In this run, it needed eleven seconds to go from 11 to 17. (The "waiting" column counts pieces of work in the pool's queue. That isn't the same as the number of customers.)

The same test with the `async` page:

```text
async     fastest 0.5 s   middle 0.6 s   slowest 0.7 s   threads 9
/ping, a page that does nothing, needed 0.0 s
```

**Apply.** The typical signs are: response times rise on **all** pages, even simple ones, the processor is quiet, and the number of threads often grows slowly but steadily. In our run, it stayed the same for ten seconds, so a steady number doesn't prove that all is well. Microsoft describes the [same pattern](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation).

You may have noticed that this page is slower than the `.Result` page in chapter 1. Since .NET 6, the pool notices when a thread blocks **on a task**, and adds threads faster (documented on the same page). A thread that waits inside a synchronous network call doesn't give it this hint. The help hides the mistake for a while, but it doesn't remove it.

Could the slow part have been opening 200 new connections, and not the waiting? We tested that, and opened all of them before the measurement. In two runs, `/ping` still needed 7.7 and 11.2 seconds.

### "Then let's raise the number of threads"

`ThreadPool.SetMinThreads` tells the pool to have more threads ready at once. It can stop the pain during an incident, and Microsoft mentions it [for exactly this purpose](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.setminthreads), together with a warning that too high a value costs performance. It's a bandage. Write down when it comes off.

### When you can't use `await`

Now and then, you're in a place that can't be asynchronous: a constructor, a property, an interface from an old library. Try these in order:

1. **Move the work.** A constructor can take the finished value, and an `async` factory method creates the object: `await Shop.CreateAsync()`. Startup work belongs in a hosted service or before `app.RunAsync()`.
2. **Use a synchronous method**, if the library has one. It also blocks a thread, but it was built for that, and doesn't need your context to continue.
3. **Block on purpose,** in one place, with a comment, and never on a path that many requests use.

### `ConfigureAwait(false)`: who needs it?

The advice is [short](https://devblogs.microsoft.com/dotnet/configureawait-faq/):

- **In a general library,** use it on every `await`. You don't know who calls you, and perhaps they have a context.
- **In application code,** don't. In a desktop application, you usually want to come back. In ASP.NET Core, there is no context, so it changes nothing.

It isn't a cure for `.Result`. It works only if **every** `await` in the whole chain has it, including those in packages that you don't own.

### In exact words

- **Sync over async** blocks a thread until an asynchronous operation is completed.
- **Deadlock:** the blocked thread is the only one on which the synchronization context may run the continuation. Each waits for the other.
- **Thread pool starvation:** work is queued, but all pool threads are blocked, and the pool adds new ones slowly. It ends by itself when the load falls. A deadlock never does.
- `ConfigureAwait(false)` says that the continuation doesn't have to run on the captured context.

### Check your understanding

**Check yourself 16.** A team moves an old ASP.NET application to ASP.NET Core. The deadlocks are gone, although `.Result` is still there. The team says, "So it's fixed." What do you answer?

**Check yourself 17.** Why did `/ping` suffer, although its code was perfect? What does this mean for the health check of a container? ([Answers](#15-answers))

## 9. How it works inside

You can use `async` and `await` well without this chapter. But three questions often come up in interviews: what does the compiler create, how does information travel over an `await`, and what does all this cost?

### The compiler writes the note

A method normally keeps its local variables on the thread's **stack**, a piece of memory that belongs to this one thread. When the thread leaves the method, that place is used for something else. So how can a method go on later, perhaps on another thread?

The compiler turns the method into an object. The variables become fields of the object, and a number remembers where to go on. Such an object is called a **state machine**. We'll write one by hand for this small method:

```csharp
async Task<string> PageAsync()
{
    int left = await Stock();
    return $"{left} left, delivery on {await Courier()}";
}
```

### Experiment 14: a state machine by hand

**Objective.** Replace `async` and `await` with plain code that does the same.

First, the fields. This is the note of our waiter:

```csharp
class PageMachine : IAsyncStateMachine
{
    public AsyncTaskMethodBuilder<string> Builder =
        AsyncTaskMethodBuilder<string>.Create();
    int _step;                                   // where to go on
    int _left;                                   // a variable that must survive
    TaskAwaiter<int> _stock;
    TaskAwaiter<string> _courier;
```

An **awaiter** is the small object behind each `await`. It can say whether the answer is there, give the result, and call somebody later. The **builder** makes the task for the caller. Now the heart of it, one method that is called again and again:

```csharp
public void MoveNext()
{
    Say($"MoveNext, step {_step}");
    try
    {
        if (_step == 0)
        {
            _stock = Stock().GetAwaiter();
            _step = 1;
            if (!_stock.IsCompleted) { Pause(ref _stock); return; }
        }
        if (_step == 1)
        {
            _left = _stock.GetResult();
            _courier = Courier().GetAwaiter();
            _step = 2;
            if (!_courier.IsCompleted) { Pause(ref _courier); return; }
        }
        Builder.SetResult($"{_left} left, delivery on {_courier.GetResult()}");
    }
    catch (Exception ex) { Builder.SetException(ex); }
}
```

And the last part, which asks to be called later:

```csharp
void Pause<T>(ref T awaiter) where T : ICriticalNotifyCompletion
{
    var me = this;
    Builder.AwaitUnsafeOnCompleted(ref awaiter, ref me);   // call MoveNext later
}

public void SetStateMachine(IAsyncStateMachine machine) { }
```

This starts it:

```csharp
var machine = new PageMachine();
machine.Builder.Start(ref machine);          // runs the first part now
Say("the caller has the task");
Say(await machine.Builder.Task);
```

**Predict.** The method has two `await`s, and both must really wait. How often is `MoveNext` called?

**Observe.**

```text
 0.0 s  thread 1  MoveNext, step 0
 0.0 s  thread 1  the caller has the task
 0.3 s  thread 2  MoveNext, step 1
 0.8 s  thread 2  MoveNext, step 2
 0.8 s  thread 2  7 left, delivery on Friday
```

**Explain.** It was called three times: once for the start, and once after each `await`. In step 0, it asked for the stock, wrote down step 1, and returned. The caller had its task immediately. When the stock was there, `MoveNext` was called again, jumped to step 1, and went on.

You can now see several earlier results in the code. `if (!_stock.IsCompleted)` is why an `await` doesn't always pause. `Builder.SetException` is why an exception lands in the task. And in this code, there is no thread that waits.

**Apply.** The real code of the compiler has the same form, with more details. In a release build, the state machine is a `struct`, a value that needs no memory on the heap until the method must really pause ([Stephen Toub describes every step](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/)). This is an **implementation detail**.

### Experiment 15: information that travels along

**Objective.** Find out how a value can follow a request over several threads.

You want every log line of a request to carry the order number, without passing it to each method. A static field would be shared by all requests. A field for each thread fails, because the thread changes. `AsyncLocal<T>` belongs to the **flow** of the code:

```csharp
static readonly AsyncLocal<string> OrderNumber = new();

static async Task PackAsync()
{
    await Task.Delay(100);                       // perhaps another thread now
    Say($"  pack: {OrderNumber.Value}");
    OrderNumber.Value = "changed by pack";
}
```

Two orders are handled at the same time, each with this code:

```csharp
OrderNumber.Value = $"order {id}";
await PackAsync();
Say($"handler: {OrderNumber.Value}");
```

**Predict.** Do the two orders mix up their numbers? And after `PackAsync` has changed the value, what does the handler see?

**Observe.**

```text
 0.1 s  thread 1    pack: order 1001
 0.1 s  thread 2    pack: order 1002
 0.1 s  thread 1  handler: order 1001
 0.1 s  thread 2  handler: order 1002
```

**Explain.** Nothing was mixed up. At each `await`, .NET keeps a package of such values, the **`ExecutionContext`**, and gives it to whichever thread goes on. This is how logging scopes and the trace ID of a request follow your code.

The second result surprises many people. The handler still sees its own number, and not "changed by pack". An `async` method works with its own copy. Values travel **down** into the methods you call, and changes that an `async` method makes don't come back **up**. (A normal method, without the word `async`, has no such copy. Its change stays.)

**Apply.** Don't confuse the two contexts. The `SynchronizationContext` decides **where** the code goes on. The `ExecutionContext` carries **what** it knows. `ConfigureAwait(false)` affects only the first.

### What it costs

A task is an object, and objects must be cleaned up by the garbage collector. If a method usually has its answer ready, that can be avoided. `ValueTask<T>` is a small value that holds either the result or a real task:

```csharp
static readonly decimal Known = 19.90m;
static async Task<decimal> AsTask() => Known;             // no waiting inside
static async ValueTask<decimal> AsValueTask() => Known;   // no waiting inside
```

We called each one a million times:

```text
Task:      80 bytes for each call
ValueTask: 0 bytes for each call
```

Eighty bytes don't matter for a call to a database. They can matter in code that runs a million times per second and nearly always finds the answer in memory.

The price is stricter rules. A `ValueTask` may be awaited **only once**, and you may not read its result before it's completed ([documented](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1)). For anything else, call `AsTask()` first. **Recommendation:** return `Task`, and change to `ValueTask` only when a measurement gives you a reason.

### What changes in .NET 11

Until now, the compiler did all this work, and the runtime knew nothing about it. With **Runtime Async**, the runtime itself learns to pause a method and go on later. The compiler no longer writes the state machine. The code you write stays the same. The documented advantages are less overhead and clearer stack traces.

In .NET 11, the runtime and its own libraries are already built this way. For your code, it's still [a preview feature](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async) that you must switch on in the project file. We didn't run it for this guide. Everything about threads, tasks, errors and blocking stays true.

### In exact words

- The compiler generates a type that implements `IAsyncStateMachine`. Its fields hold the local variables that are needed after an `await`, the awaiters and the current state.
- `MoveNext` runs the code up to the next incomplete `await`, saves the state, and registers itself as the continuation.
- The method builder creates the task and completes it with the result or the exception.
- The `ExecutionContext` flows over an `await`, and with it every `AsyncLocal` value.

### Check your understanding

**Check yourself 18.** Why can't the local variables of an `async` method simply stay on the thread's stack?

**Check yourself 19.** A middleware sets an `AsyncLocal` value and then calls `await next()`. Does the endpoint see it? If the endpoint changes it, does the middleware see the change? ([Answers](#15-answers))

## 10. Threads and shared data

### One helmet, three customers

Each request runs on its own thread, or on several one after another. As long as every request works with its own data, nothing can go wrong. The trouble begins when two of them use the **same** object.

The shop has one helmet left:

```csharp
static int _left = 1;                            // one helmet left

static async Task<bool> SellAsync(int customer)
{
    if (_left == 0) return false;                // 1. look
    await Task.Delay(100);                       // 2. charge the card
    _left--;                                     // 3. take it off the shelf
    Say($"customer {customer} bought a helmet");
    return true;
}
```

### Experiment 16: selling what isn't there

**Objective.** See what happens between a check and a change.

```csharp
await Task.WhenAll(SellAsync(1), SellAsync(2), SellAsync(3));
```

**Predict.** Only one helmet is left. How many customers can buy one?

**Observe.**

```text
 0.1 s  thread 1  customer 3 bought a helmet
 0.1 s  thread 3  customer 1 bought a helmet
 0.1 s  thread 2  customer 2 bought a helmet
 0.1 s  thread 2  helmets left: -2
```

**Explain.** All three customers looked, and all three saw one helmet. Then all three paid. Then each of them took one off the shelf, which left -2.

Between step 1 and step 3, there is an `await`, and other customers can run during it. The check was true when it was made, and no longer true when it was used. An error that depends on who comes first is called a **race condition**.

The number may even be wrong without any `await`. `_left--` looks like one step, but the processor reads, subtracts and writes. Two threads can read the same value. For a simple counter, `Interlocked.Decrement` does it in one step.

**Apply.** Whenever you see "check, then wait, then change", ask what others can do during the wait.

### `lock` doesn't fit

The classic tool is `lock`. Only one thread may be inside at a time, and the others wait outside. (Since .NET 9, there is a special type for the object, `System.Threading.Lock`.) But around our three steps, the compiler refuses it:

```text
error CS1996: Cannot await in the body of a lock statement
```

There is a good reason. A lock belongs to the thread that took it, and after an `await`, another thread may go on. It couldn't open a lock that isn't its own.

So the rule is simple. **`lock` is right for a few quick lines in memory, without an `await`.** If you must wait inside, you need another tool.

### Two locks, and nobody goes on

`lock` has a danger of its own. Here, two methods need the same two locks, but take them in a different order:

```csharp
static readonly Lock Stock = new();
static readonly Lock Prices = new();

static void Sell()
{
    lock (Stock) { Pause(); lock (Prices) Say("sold"); }
}

static void ChangePrice()
{
    lock (Prices) { Pause(); lock (Stock) Say("price changed"); }
}
```

`Pause` waits for 50 milliseconds, so that both threads surely have their first lock. In a real system, that happens rarely, and usually on a busy day. We ran both methods at the same moment. The first time, we changed `ChangePrice` so that it also takes `Stock` first:

```text
The same order
 0.1 s  thread 1  price changed
 0.1 s  thread 2  sold
Opposite order
 3.0 s  thread 3  finished? False and False
```

In the opposite order, one thread holds `Stock` and waits for `Prices`. The other holds `Prices` and waits for `Stock`. Neither can ever go on. It's a deadlock again, this time without any task.

**The rule:** if code needs several locks, everybody takes them in the same order. Better still, never call foreign code while you hold a lock, because you don't know what it locks. Two semaphores can block each other in exactly the same way.

### Experiment 17: a door for one

**Objective.** Protect code that contains an `await`.

A **`SemaphoreSlim`** holds a number of entry tickets. `WaitAsync` takes one, or waits without holding a thread. `Release` gives it back. It doesn't matter which thread does that. With one ticket, it works like a door for one person:

```csharp
static readonly SemaphoreSlim Door = new(1, 1);  // one at a time

static async Task<bool> SellSafelyAsync(int customer)
{
    await Door.WaitAsync();                      // waits without holding a thread
    try
    {
        return await SellAsync(customer);
    }
    finally
    {
        Door.Release();
    }
}
```

**Predict.** Three customers come again. What do the second and the third experience?

**Observe.**

```text
 0.1 s  thread 1  customer 1 bought a helmet
 0.1 s  thread 2  helmets left: 0
```

**Explain.** The second customer came in only after the first had finished, looked, and saw 0.

**Apply.** The `finally` is not optional, as problem 5 in chapter 12 shows. And be careful with two properties. A `SemaphoreSlim` doesn't know who holds it, so a method that takes it and calls itself waits forever. And while one customer pays, all the others wait, even those who want another product.

### `lock` and its older relatives

With an ordinary object, `lock` is a short form for the class **`Monitor`**. The compiler writes `Monitor.Enter`, a `try`, and `Monitor.Exit` in the `finally`. You need `Monitor` itself when you don't want to wait forever:

```csharp
if (Monitor.TryEnter(door, TimeSpan.FromSeconds(1)))
{
    try { Say("one second was enough"); }
    finally { Monitor.Exit(door); }
}
```

Interviewers like to ask how `lock` and `SemaphoreSlim` differ. We asked both to let us in twice, without leaving in between:

```csharp
var door = new object();
lock (door)
    lock (door)                              // the same thread, once more
        Say("lock: I'm in");

var gate = new SemaphoreSlim(1, 1);
await gate.WaitAsync();
var second = await gate.WaitAsync(TimeSpan.FromSeconds(1));
Say($"semaphore: did I get in again? {second}");
```

```text
 0.0 s  thread 1  lock: I'm in
 1.0 s  thread 2  semaphore: did I get in again? False
 1.0 s  thread 2  one second was enough
mutex released by another thread: ApplicationException
```

A `lock` knows its owner, and lets the same thread in again. That's called **reentrant**. A `SemaphoreSlim` only counts. Its one ticket was gone, so the second try failed after a second. Without the time limit, it would have waited forever. (The third line is from `TryEnter`, and the last one from a `Mutex`, which is in the table below. We tried to release it from another thread.)

| Tool | Who may enter | Belongs to a thread? | Use it for |
| --- | --- | --- | --- |
| `Interlocked` | Nobody waits: one step in memory | No | A counter, or replacing one reference |
| `lock`, `Monitor` | One thread | Yes | A few quick lines in memory |
| `SemaphoreSlim` | As many as you allow | No | Code with an `await`, or a concurrency limit |
| `ReaderWriterLockSlim` | Many readers, or one writer | Yes | Much reading and little writing, if a measurement shows a gain |
| `Mutex` | One thread, also over several processes if it has a name | Yes | One instance of a program on one computer |

What belongs to a thread doesn't fit around an `await`, because another thread may go on afterwards. The [documentation](https://learn.microsoft.com/en-us/dotnet/standard/threading/overview-of-synchronization-primitives) calls this **thread affinity**. And even a `Mutex` with a name works on only one computer.

### The door is only in one building

There is a larger problem, and a good interviewer will ask about it. The shop runs on three servers. Each has its own memory, its own `_left` and its own `SemaphoreSlim`. So three customers on three servers can again buy one helmet.

What must be true for the **whole** shop must be decided where all servers meet, usually in the database. One statement checks and changes in a single step:

```sql
UPDATE Products SET Stock = Stock - 1
WHERE Id = 42 AND Stock > 0;
```

If it changes one row, you have the helmet. If it changes none, somebody was faster. No lock in C# is needed.

And where does the payment go? **Reserve first, then charge.** The `UPDATE` takes the helmet. In the same transaction, save a reservation with the order number and an end time. If the card is declined, give the helmet back. If the server crashes or the bank's answer is "unknown", the reservation is still there. When its time is over, first ask the bank, and only then give the helmet back. The other order, charging first, would mean paying money back when nothing is left.

<!-- pending cross-reference: System Design, outbox and saga (undoing steps) -->

Letting the database decide helps in many places. For many problems that look like threading problems, the best repair is to share nothing in memory.

### One hundred customers, one question

There is one kind of sharing that you often do want. The catalog is read from the database once and then kept. In the evening, the stored copy expires, and a hundred customers arrive at the same moment.

### Experiment 18: who asks the database?

**Objective.** Count how often a missing value is loaded.

The usual code looks like this:

```csharp
if (simple.TryGetValue(id, out var found)) return found;
var loaded = await LoadAsync(id);        // everybody arrives here together
return simple[id] = loaded;
```

`ConcurrentDictionary` is a dictionary that several threads may use at once. In the second version, we store the **task** instead of the result, inside a `Lazy`:

```csharp
var cache = new ConcurrentDictionary<int, Lazy<Task<string>>>();

Task<string> GetAsync(int id)
    => cache.GetOrAdd(id, key =>
        new Lazy<Task<string>>(() => LoadAsync(key))).Value;
```

**Predict.** A hundred customers ask at the same moment. How often does each version ask the database?

**Observe.**

```text
check, load, store:   100 loads for 100 customers
one shared task:      1 load for 100 customers
```

**Explain.** In the first version, everybody looked, everybody found nothing, and everybody asked. The dictionary was never damaged. It protects **itself**, but not the steps around it. This rush after an expired value is called a **cache stampede**.

In the second version, the first customer stores a ticket, and all the others wait for the same ticket. A task can be awaited by many. The `Lazy` is needed because `GetOrAdd` may call its function [several times](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.getoradd) when threads arrive together. It then keeps only one of the results.

**Apply.** This small version has gaps: a failed load would be kept forever, and nothing expires. For real use, take [`HybridCache`](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid). It gives you the same protection, and its entries expire. This is again a door in one building: three servers can still ask the database three times.

### In exact words

- A **race condition** exists when the result depends on the order in which threads run. A **critical section** is code that only one may run at a time.
- `lock` gives mutual exclusion inside one process. It's reentrant, and it has thread affinity.
- `SemaphoreSlim` limits how many enter. It has no owner, isn't reentrant, and supports `await` with `WaitAsync`.
- `Interlocked` changes one value as an **atomic** operation, so no other thread can see a half-finished step.
- A **deadlock** needs a circle of waiting. `Interlocked` alone can't cause one, because nobody waits.

### Check your understanding

**Check yourself 20.** A class registered as a singleton has a field `List<string> _errors`, and each request adds to it. There is no `await` anywhere. Is it safe?

**Check yourself 21.** The shop has one server and will never have two. Is the door for one good enough for the last helmet? What happens after a crash between payment and `_left--`? ([Answers](#15-answers))

## 11. Everyday tools

### `Task.Run`: give it to another waiter

`Task.Run` puts work into the queue of the thread pool. It's for **calculations** that shouldn't keep the current thread busy.

| Where | Is it useful? | Why |
| --- | --- | --- |
| A desktop application, before a long calculation | Yes | The window stays alive while another thread works. |
| A web request, around a calculation | Seldom | One pool thread is freed, and another one is taken. |
| A web request, around a blocking call | No | It still blocks a thread, only a different one. |
| "I'll finish this after the answer" | No | See "Work after the answer" below. |

Microsoft's advice for ASP.NET Core is [equally clear](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices): don't call `Task.Run` and immediately await it. If a page needs a long calculation, limit how many run at once, or move it to a separate worker.

### Several cores for one calculation

`Task.Run` moves a calculation, but doesn't make it faster. `Parallel.For` and `Parallel.ForEach` divide it over several cores. Here, we count the prime numbers below six million:

```csharp
Parallel.For(0, Max,
    () => 0L,                                          // each worker's own count
    (n, loop, mine) => IsPrime(n) ? mine + 1 : mine,
    mine => Interlocked.Add(ref total, mine));         // add up at the end
```

```text
one core: 4.4 s   Parallel.For: 0.6 s   both found 412,849
5,000,000 times wrong++ gives 821,314
async lambda: Parallel.ForEach returned after 0 of 100
```

On eight cores, it was about seven times faster. Look at how the results are added up. Each worker counts for itself, and only the finished counts are added, with `Interlocked`. The second line of the output shows what happens if all workers simply use `wrong++` on one shared number: more than four million steps got lost.

The third line is a trap. We gave `Parallel.ForEach` an `async` function that waits for 0.1 seconds. The loop returned at once, and none of the 100 was finished. The loop doesn't know tasks, so the function becomes `async void`. For work that waits, use `Parallel.ForEachAsync`. And in a web server, remember that the other requests need the cores, too.

### Work after the answer

The email in chapter 6 should be sent after the customer has the answer. `_ = Task.Run(...)` is the tempting solution, and it has three weaknesses. Errors vanish. When the server restarts, the work is lost, because nobody knows about it. And objects that belong to the request, such as its database context, are disposed when the request ends, while your work still uses them.

A better way is a queue inside the program, with one worker who empties it. A **`Channel`** is such a queue. One side writes, the other reads, and both can wait without a thread:

```csharp
public class MailQueue
{
    readonly Channel<int> _orders = Channel.CreateBounded<int>(1000);
    public ValueTask AddAsync(int order, CancellationToken stop)
        => _orders.Writer.WriteAsync(order, stop);
    public IAsyncEnumerable<int> ReadAllAsync(CancellationToken stop)
        => _orders.Reader.ReadAllAsync(stop);
}

public class MailWorker(
    MailQueue queue, IServiceScopeFactory scopes, ILogger<MailWorker> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        await foreach (var order in queue.ReadAllAsync(stop))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();   // new context
                var mail = scope.ServiceProvider.GetRequiredService<IMailSender>();
                await mail.SendAsync(order, stop);
            }
            catch (Exception ex) when (!stop.IsCancellationRequested)
            {
                log.LogError(ex, "No email for order {Order}", order);
            }
        }
    }
}
```

The endpoint calls `AddAsync` and answers. The worker creates its own **scope** for each order, so it has its own database context. It catches errors for each order, so that one bad order doesn't stop the emails for the others.

Look at the condition after `catch`. It lets an exception out only when the application is stopping. Many examples write `ex is not OperationCanceledException` instead. But a slow mail server causes exactly such an exception, and then one timeout would end the worker. We ran our version with an order that fails, one that times out and a good one behind them. The good email was sent.

Two questions decide whether this is enough:

- **What if the channel is full?** With 1,000 orders waiting, `AddAsync` waits, and so does the customer. That can be right for a few seconds. If the mail server is down for an hour, it means that nobody can order. You can pass a token with a time limit, give up the email, or save it elsewhere. Choose before it happens.
- **What if the server stops?** At every release, the worker is told to stop, and the waiting orders are gone.

It's only memory. If a loss at a release or a crash isn't acceptable, the work belongs in a [queue outside the program](../aws/sqs.md) or in the database.

### Experiment 19: a channel with little room

**Objective.** See what a fast writer does when the reader is slow.

An export reads orders quickly and writes them slowly. The channel has room for three:

```csharp
var orders = Channel.CreateBounded<int>(3);  // room for three

async Task ReadAsync()                       // fast: reads orders from the database
{
    Exception? error = null;
    try
    {
        for (var id = 1; id <= 7; id++)
        {
            await orders.Writer.WriteAsync(id);  // waits while it's full
            Say($"read order {id}");
        }
    }
    catch (Exception ex) { error = ex; }
    orders.Writer.Complete(error);           // no more orders, or an error
}

async Task WriteAsync()                      // slow: writes the export file
{
    await foreach (var id in orders.Reader.ReadAllAsync())
    {
        await Task.Delay(300);
        Say($"          wrote order {id}");
    }
}

await Task.WhenAll(ReadAsync(), WriteAsync());
```

**Predict.** Reading takes almost no time. Are all seven orders read at the beginning?

**Observe.**

```text
 0.0 s  thread 1  read order 1
 0.1 s  thread 1  read order 2
 0.1 s  thread 1  read order 3
 0.1 s  thread 2  read order 4
 0.4 s  thread 2            wrote order 1
 0.4 s  thread 3  read order 5
 0.7 s  thread 3            wrote order 2
 0.7 s  thread 4  read order 6
 1.0 s  thread 4            wrote order 3
 1.0 s  thread 2  read order 7
 1.3 s  thread 2            wrote order 4
 1.6 s  thread 2            wrote order 5
 1.9 s  thread 2            wrote order 6
 2.2 s  thread 2            wrote order 7
```

**Explain.** Four orders were read at once: one was already in the writer's hands, and three were in the channel. Then it was full, and `WriteAsync` waited. From then on, each written order made room for the next one. The slow side sets the pace. This is called **backpressure**.

The code also shows how an error travels. If reading fails, `Complete(error)` hands the exception to the other side, which throws it after the last order. Without it, the writer would wait forever for orders that never come. The opposite direction has the same danger: if the writer fails, nobody empties the channel, and the reader waits forever. For that, use a shared `CancellationTokenSource`, as in chapter 7.

**Apply.** Always decide how large a channel may become. Without a limit, a fast writer fills the memory until the program ends.

### Answers one at a time

A list of a million orders shouldn't be loaded into memory at once. `IAsyncEnumerable<T>` is a sequence whose next element may have to be waited for:

```csharp
async IAsyncEnumerable<Order> LargeOrdersAsync(
    [EnumeratorCancellation] CancellationToken stop = default)
{
    await using var db = await factory.CreateDbContextAsync(stop);
    var orders = db.Orders.AsNoTracking()        // the context doesn't keep them
        .Where(o => o.Total > 4998)              // the database filters
        .AsAsyncEnumerable();
    await foreach (var order in orders.WithCancellation(stop))
        yield return order;
}
```

Each order is handed on before all of them are read. While waiting for the database, no thread is held. `AsNoTracking` is important: without it, the context remembers every order that it has read, and the memory fills up after all. `[EnumeratorCancellation]` connects the parameter with the token from a caller's `WithCancellation`.

`await using` does the same as `using`, for objects whose closing may need a network call (`IAsyncDisposable`).

### Doing something regularly

```csharp
async Task CleanUpEveryHourAsync(CancellationToken stop)
{
    using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
    while (await timer.WaitForNextTickAsync(stop))
        await RemoveOldCartsAsync(stop);         // the next round waits
}
```

With the older `System.Threading.Timer`, slow rounds overlap. Here, the loop waits for its own work first.

### Making your own ticket

Some older libraries raise an event instead of returning a task. With a **`TaskCompletionSource`**, you decide yourself when a task is completed:

```csharp
static Task<string> ScanAsync(Scanner scanner)
{
    var ticket = new TaskCompletionSource<string>(
        TaskCreationOptions.RunContinuationsAsynchronously);
    scanner.Scanned += code => ticket.TrySetResult(code);
    scanner.Failed += error => ticket.TrySetException(error);
    scanner.Start();
    return ticket.Task;
}
```

If you forget the failure, the caller waits forever. Without `RunContinuationsAsynchronously`, the waiting code can run inside `TrySetResult` and keep the scanner's thread busy.

### Check your understanding

**Check yourself 22.** Creating a PDF takes one second of calculation. The team wraps it in `await Task.Run(...)` in the endpoint. What changes for 100 customers at the same time?

**Check yourself 23.** Why does the mail worker create a scope for each order, and not get `IMailSender` through its constructor? ([Answers](#15-answers))

## 12. Eight problems from production

Each problem starts with what you can see, because that is all you have in the beginning. Try to name the cause before you read on.

### Problem 1: everything is slow, and the processor is bored

**What you see.** At noon, all pages need ten seconds, even the simple ones. The processor shows 8 %. After a restart, it's good for a few minutes.

**The code.**

```csharp
var customer = _customers.GetAsync(id).Result;
```

**What happens.** Threads stand and wait. The pool adds new ones too slowly, so work queues up in front of it. This is thread pool starvation, as in experiment 13.

**How to confirm it.** Watch two numbers with [`dotnet-counters`](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/built-in-metrics-runtime): `dotnet.thread_pool.thread.count` often grows slowly, and `dotnet.thread_pool.queue.length` often isn't zero. Neither is certain. The proof comes from `dotnet-stack report -p <process id>`, which prints what each thread is doing. Many threads stand in the same method, below `Task.Wait`, `Result` or a synchronous network call.

**The fix.** Use `await` from the endpoint down to the call. During the incident, more servers or a higher minimum of threads give you time.

**The trade-off.** One change to `async` moves up through all callers. Start with the page that has the most traffic, and not with the whole system.

### Problem 2: the process is suddenly gone

**What you see.** Several times a week, the application restarts. All requests that were in progress fail. The last lines of the log look harmless.

**The code.**

```csharp
orders.ForEach(async order => await SendMailAsync(order));
```

**What happens.** `List.ForEach` expects a method that returns nothing. So this small function becomes `async void`, although nobody wrote these words. `ForEach` returns before a single email is sent. One exception then ends the process, as in experiment 9.

**How to confirm it.** The unhandled exception is on the standard error output and, on Windows, in the event log. Its stack trace contains `Task.<>c.<ThrowAsync>`. Search the code for `async void` and for `async` functions that are passed to something expecting an `Action`.

**The fix.** Use a normal `foreach` with `await`, or `Parallel.ForEachAsync` with a limit.

**The trade-off.** The caller now waits until the emails are sent. If that's too long, the work belongs in a queue.

### Problem 3: some emails were never sent

**What you see.** Customers miss their confirmation, mostly after a release. There is no error in the log.

**The code.**

```csharp
_ = Task.Run(() => mail.SendAsync(order));
return Results.Ok();
```

**What happens.** Nobody holds this task. An error stays in it unseen. A release stops the process, and the open tasks disappear. Sometimes, the error is `ObjectDisposedException`, because the request ended and took its objects with it.

**How to confirm it.** Compare the times of the missing emails with the times of the releases. Put a `try` and `catch` with a log entry into the function, and the hidden errors appear.

**The fix.** The queue and the worker from chapter 11 make the errors visible and give each email its own objects. But they don't survive a release. So if no email may be lost, save the task in the database or in a message queue before you answer.

**The trade-off.** You have one more part to watch: how long is the queue, and how old is its oldest entry?

### Problem 4: charged twice

**What you see.** The bank is slow for ten minutes. Afterwards, 40 customers have paid twice. Your log shows only timeouts.

**The code.** A payment with a timeout and an automatic retry, as in experiment 11.

**What happens.** The timeout ended our waiting and not the bank's work. The retry then started a second payment.

**How to confirm it.** Compare your payment attempts with the bank's list, by order number. Both payments of an order are there, a few seconds apart.

**The fix.** Send the same idempotency key with each try of the same payment. Save the key before the first call. Treat a timeout as "unknown", and ask the bank for the state.

**The trade-off.** The order needs a state such as "payment being checked", and the customer must see it.

### Problem 5: after some errors, nothing works any more

**What you see.** The courier had a short disturbance. It has been over for an hour, but our labels are still stuck. There are no errors, only waiting. A restart helps.

**The code.**

```csharp
await Lines.WaitAsync();
await AskCourierAsync(fail);                 // throws sometimes
Lines.Release();                             // skipped after an exception
```

**What happens.** Each error skips `Release`, and one entry ticket is lost for good. We ran it with two tickets and two errors:

```text
 0.1 s  thread 1  after failure 1: 1 of 2 lines free
 0.1 s  thread 1  after failure 2: 0 of 2 lines free
 2.2 s  thread 1  a normal call, 2 seconds later: completed? False
```

**How to confirm it.** Log `CurrentCount`. It is 0, although no call is in progress. The same happens to database connections that aren't disposed.

**The fix.**

```csharp
await Lines.WaitAsync();
try
{
    await AskCourierAsync(fail);
}
finally
{
    Lines.Release();                         // always
}
```

**The trade-off.** None. But also give the waiting a limit, with a token or a timeout, so that a full gate becomes an error that you can see.

### Problem 6: the window freezes forever

**What you see.** In an old desktop program, a click freezes the window. The processor is idle, and it never recovers. In the unit tests, the same code works.

**The code.**

```csharp
void Price_Click(object sender, EventArgs e) => Label.Text = PriceAsync().Result;
```

**What happens.** The window's thread waits for the task, and the task's continuation waits for the window's thread. It's the circle of experiment 12. The test has no such context, so there the continuation runs anywhere.

**How to confirm it.** Pause the program in the debugger. The main thread stands in `Result`, and no other thread is doing anything.

**The fix.** Make the handler `async void`, the one place where that is right, use `await`, and catch exceptions inside it.

**The trade-off.** The window now stays alive during the wait, so the customer can click again. Switch the button off until the answer is there.

### Problem 7: "A second operation was started on this context"

**What you see.** After somebody made a page faster, it sometimes fails with this error of Entity Framework Core. On the developer's machine, it was fine.

**The code.** Two queries on the same context in one `Task.WhenAll`, as in chapter 5. A forgotten `await` before `SaveChangesAsync` causes the same error, and so does a context that is shared by several requests.

**What happens.** The context allows one operation at a time. Whether the two really meet depends on how quickly the first one is finished.

**How to confirm it.** Look for `WhenAll`, for the compiler warning CS4014, and for a context that is held by a singleton.

**The fix.** Await one after the other, write one query for both, or take a separate context from `IDbContextFactory` for each.

**The trade-off.** Separate contexts need more connections and don't share a transaction.

### Problem 8: the worker stops at night, with exit code 0

**What you see.** In the morning, the background service isn't running. The operating system reports a normal end. So the container platform, which restarts only after failures, didn't restart it.

**The code.** This is a worker that has no `catch`:

```csharp
class Mail : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        var round = 0;
        while (!stop.IsCancellationRequested)
        {
            await Task.Delay(200, stop);
            Say($"worker: round {++round}");
            if (round == 2) throw new InvalidOperationException("Mail server down");
        }
    }
}
```

**What happens.** Since .NET 6, an unhandled exception in a `BackgroundService` is logged and then [stops the whole application](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling). We ran it on .NET 10:

```text
 0.2 s  thread 1  worker: round 1
 0.4 s  thread 1  worker: round 2
 0.5 s  thread 1  application: stopping
 0.5 s  thread 2  application: ended without an error
```

`RunAsync` ended without an exception, and the exit code was 0. .NET 11 [changes this](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure): there, `RunAsync` throws.

**How to confirm it.** Search the log for "BackgroundService failed", shortly before the end.

**The fix.** Catch and log errors inside the loop, for each piece of work, as `MailWorker` does. Let the application stop only if going on makes no sense, and then set `Environment.ExitCode` to 1.

**The trade-off.** A worker that catches everything can fail for days without stopping. So count its failures, and set an alarm.

### From symptom to cause

| What you see | Look first at | Chapter |
| --- | --- | --- |
| Everything slow, processor quiet, threads growing | Blocking calls: `.Result`, `.Wait()`, synchronous I/O | 8 |
| Everything slow, processor at 100 % | A calculation, not waiting. `async` won't help. | 3, 11 |
| Many pages slow, but few threads, and `/ping` is fast | Waiting for a database connection or for a slow neighbour | 5, 13 |
| One page slow, all others fast | Calls one after another, or a slow system behind it | 5 |
| The process ends without a warning | `async void`, also hidden in an `Action` | 6 |
| Work is missing, and there is no error | A task that nobody awaits | 6, 11 |
| It hangs forever, and the processor is idle | A deadlock, a lost `Release`, a channel or a ticket that nobody completes | 8, 10, 11 |
| Many answers "429", or no free connections | `WhenAll` over a long list | 5 |
| Wrong numbers, only under load | Shared data and an `await` between check and change | 10 |
| Work is done twice after a timeout | A retry without an idempotency key | 7 |

## 13. Architecture and design

So far, we've looked at single methods. An architect asks other questions: where does this matter, how much does it bring, and what does the rest of the system feel?

### How many threads would we need?

A simple formula helps you to decide with numbers instead of beliefs. It's known as **Little's law**:

**requests in progress = requests per second × seconds per request**

Suppose the shop gets 400 requests per second, and each one waits 0.5 seconds for the courier. Then 200 requests are in progress at any moment. If each one blocks a thread, you need about 200 threads on that path. If nobody blocks, a handful is enough.

Now take an internal tool with 2 requests per second and 50 milliseconds each. That is 0.1 requests in progress. Whether it blocks or not makes no difference that anybody could measure. An `async` version is still a good habit in ASP.NET Core, but it's no reason to rebuild an old tool.

The formula has a second use. If the courier slows down from 0.5 to 5 seconds, the same 400 requests per second become 2,000 in progress. So **a slow neighbour is more dangerous than a broken one**. That's why every call needs a timeout.

### The limit moves

Blocking code has one natural limit, the number of threads. When you remove it, more requests reach the next narrow place: the pool of database connections, the courier's limits, or memory. That's good, if you've thought about it before.

| Question | Tool |
| --- | --- |
| How long do we wait at most? | A timeout for each call, shorter than the timeout of whoever calls us |
| How many calls at once to this one system? | A concurrency limit, such as `SemaphoreSlim`, or one from a resilience library |
| How many calls per second? | A rate limit, such as `TokenBucketRateLimiter` |
| What do we do with the rest? | Refuse early with 429 or 503, or put it into a queue |
| What does the customer see? | A fallback, such as "3 to 5 days" |

A limit for each neighbour is also called a **bulkhead**, after the walls that keep one leak from sinking a ship. A **circuit breaker** goes one step further: after many failures, it stops calling for a while and fails at once. Both keep one bad neighbour from using up everything.

Remember that each server counts for itself. Ten servers with 50 connections each are 500 connections for one database.

`Microsoft.Extensions.Http.Resilience` brings [timeouts, retries and limits](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience) for `HttpClient`. Be careful with its retries for calls that change something, for the reason we saw in experiment 11.

<!-- pending cross-reference: System Design, designing for failure (timeouts, retries, circuit breaker, bulkhead) -->

### `async` or a queue?

These two are often mixed up, because both are called "asynchronous".

| | `async` and `await` | A message queue |
| --- | --- | --- |
| Who waits? | The customer still waits for the answer. No thread does. | Nobody. The customer has an answer already. |
| After a crash | The work is lost. | The message is still there. |
| Good for | Answers that are needed now | Work that may be finished later |
| Price | Hardly any | A second program, repeats, and a state such as "in progress" |

`async` saves **threads**. A queue separates two systems in **time**. A good checkout uses both: it awaits the payment, and puts the email and the courier order [into a queue](../aws/sqs.md).

### Where blocking is right

Asynchronous code isn't a goal in itself. A small console tool that does one thing for one user may block. A calculation in memory gets nothing from `async`. And inside a `lock` of a few lines, everything is synchronous for a good reason.

Avoid pairs such as `GetPrice` and `GetPriceAsync` in which one calls the other. If the first is only `GetPriceAsync().Result`, its name hides a blocked thread. If the second is only `Task.Run(GetPrice)`, it promises something that it doesn't do. A library should let its callers see [the truth about its work](https://devblogs.microsoft.com/dotnet/should-i-expose-asynchronous-wrappers-for-synchronous-methods/).

### Moving an old application

A system with ten years of synchronous code can't be changed in a week. A way that works:

1. **Measure.** Is there starvation at all? Which page has the most blocked time?
2. **Take one path** from the endpoint down to the call, and change it completely. A half-changed path still blocks somewhere.
3. **Start at the bottom.** Add an `async` method beside the old one in data access. Then move its callers, one after another. Delete the old one when nobody uses it.
4. **Test under load,** with a slow system behind it, and compare threads and response times. A test with one user shows nothing.
5. **Check the next limits** before the release: database connections and the systems you call.
6. **Keep it that way** with rules that the build checks.

### Rules that the build can check

| Rule | It finds |
| --- | --- |
| CS4014 | A call that isn't awaited, inside an `async` method. Elsewhere, only calls to methods marked `async`. |
| [IDE0390](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/style-rules/ide0390-ide0391) | An `async` method without an `await`. Older compilers warned with CS1998. Ours, from the .NET 10 SDK, no longer did. |
| [CA1849](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1849) | A blocking call in an `async` method, when an `async` version exists. You must switch it on. |
| [CA2012](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca2012) | A `ValueTask` that is used wrongly |
| [CA2007](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca2007) | A missing `ConfigureAwait`. For libraries, not for applications. |

**Recommendation:** treat CS4014 and CA1849 as errors in web projects. A rule that fails the build is stronger than a sentence on a wiki page. But CA1849 looks only at methods that return a task. The `blocking` page from chapter 1 passes it. So also search for `.Result`, `.Wait()` and `GetResult()`.

### What to watch

- **The number of pool threads and the length of the pool's queue.** They show starvation before customers call you.
- **The number of requests in progress.** By Little's law, it rises when anything behind you gets slower.
- **The response time of a page that needs nobody,** such as `/ping`. If it's slow, the cause is in your own process.
- **Timeouts and cancellations, counted separately.** The first is a problem of a neighbour. The second is an impatient customer.

### When twelve teams have the same problem

One team can repair its own endpoints. For many teams, the question is a different one: what do we decide once, for everybody?

- **Worth sharing:** a project template with the build rules, an `HttpClient` setup with a timeout and a limit, and a dashboard with the numbers above. A team gets them without thinking about it.
- **Better left to each team:** the values. Only the team knows whether its customer waits two seconds or ten.
- **The price:** somebody must own the shared part, keep it up to date and answer questions. If nobody has the time, a short guideline and three build rules are the more honest choice.

And not every service needs the change. Start with those whose requests in progress are high, and say openly which ones stay as they are.

### A decision, written down

This is how such a decision can look in a short record:

- **Decision.** The checkout awaits stock and payment, and puts the courier order and the email into a queue.
- **Why.** The customer needs the first two answers now. The other two may come later, and must survive a restart.
- **Limits.** Two seconds for stock, ten for payment. At most 50 payments at once for each server.
- **What we accept.** The page can say "payment being checked". The email can arrive a minute late, or twice.
- **What we turned down.** Queueing the payment, too. The customer would leave without knowing whether the order is valid, and support would have to explain it.
- **When we look again.** If the payment provider can report results by itself.

### Check your understanding

**Check yourself 24.** A service gets 100 requests per second. Its database slows down from 20 milliseconds to 2 seconds. How many requests are in progress before and after? What breaks first if there are 100 database connections?

**Check yourself 25.** A manager says, "We'll make the whole system async, so the checkout gets faster." What is right about it, what is wrong, and what would you measure first? ([Answers](#15-answers))

## 14. Preparing for the interview

### What to study, and how deeply

This table sorts the topics in two ways. **Depth:** **L1** means you can look it up, **L2** means you can explain and use it, and **L3** means you know what happens inside and can find errors. **Priority:** **P1** is critical in an interview, **P2** is important, and **P3** is a bonus.

| Topic | Chapter | Depth | Priority |
| --- | --- | --- | --- |
| Why asynchronous code exists, and when it doesn't help | 1, 2 | L3 | P1 |
| Threads, the thread pool and tasks | 2 | L3 | P1 |
| What happens at an `await` | 3 | L3 | P1 |
| Asynchronous, concurrent and parallel | 4 | L3 | P1 |
| `WhenAll`, concurrency limits and rate limits | 5 | L3 | P1 |
| Exceptions in tasks, and `async void` | 6 | L3 | P1 |
| Cancellation and timeouts | 7 | L3 | P1 |
| Deadlocks and thread pool starvation | 8 | L3 | P1 |
| `lock` and `SemaphoreSlim`, race conditions, order of locks | 10 | L3 | P1 |
| `Monitor`, `Mutex`, `ReaderWriterLockSlim` | 10 | L1 | P2 |
| `ConfigureAwait` and the `SynchronizationContext` | 8 | L2 | P1 |
| The state machine | 9 | L2 | P2 |
| `Task.Run`, several cores, and work after the answer | 11 | L2 | P1 |
| Channels, asynchronous streams | 11 | L2 | P2 |
| Capacity, limits, `async` against a queue | 13 | L3 | P1 for architects |
| `AsyncLocal` and the `ExecutionContext` | 9 | L2 | P2 |
| `ValueTask` | 9 | L2 | P2 |
| Runtime Async | 9 | L1 | P3 |

If you have one evening, read chapters 3, 5 and 8 and predict their experiments. On the day itself, read chapter 16.

### What interviewers are really testing

**Your picture of a thread.** They want to know whether you understand what is freed.

| Answer | What it shows |
| --- | --- |
| Basic | "Async runs the method in the background" |
| Senior | Says that the thread returns to the pool at the first `await` that must wait, and that no thread waits for I/O |
| Staff | Calculates how many requests are in progress, and says where the next limit is, over all servers |
| Principal | Uses the number to choose between faster code, a queue, or a different promise to the customer |

**Blocking.** They want to know whether you've seen it in production.

| Answer | What it shows |
| --- | --- |
| Basic | "`.Result` is bad practice" |
| Senior | Separates the deadlock, which needs a context, from starvation, which happens in ASP.NET Core |
| Staff | Proves it with metrics and stacks, plans the change path by path, and prevents its return in the build |
| Principal | Decides which systems are worth the change, sets shared defaults with an owner, and says what stays as it is |

**Failure.** They want to know whether you think about the second half of a call.

| Answer | What it shows |
| --- | --- |
| Basic | Puts a `try` and `catch` around everything |
| Senior | Knows where a task keeps its error, avoids `async void`, passes tokens on and sets timeouts |
| Staff or principal | Treats a timeout as "unknown", makes repeats safe, and decides what may be lost |

**Shared data.** They want to know whether you see more than one server.

| Answer | What it shows |
| --- | --- |
| Basic | Puts a `lock` around it |
| Senior | Sees the `await` between check and change, and uses a `SemaphoreSlim` with `finally` |
| Staff or principal | Moves the rule to the database, or removes the sharing |

### Say it in one minute

You may have written `await` for years, and still find it hard to explain. So practise it: read only the heading, say your own version aloud, and then compare. Cover the right side of each table, too, and answer before you look. Don't learn these by heart. They show how much fits into a minute, and which words an interviewer listens for. After each one, add your own example: "We had this when ..."

#### What happens at an `await`

When I call an async method, it runs on my thread like any other method, until it reaches an `await` whose task isn't completed. There, the method keeps its variables and its position, returns a task to its caller, and the thread goes back to the pool. While the database works, no thread of ours is waiting. When the answer arrives, the rest of the method, the continuation, is queued, and any pool thread can run it. If the task was already completed, there is no pause at all. So async doesn't make a single call faster. It lets a server handle many waiting requests with few threads.

| They ask next | Your answer needs |
| --- | --- |
| Which thread does the waiting? | None. The operating system tells .NET when the answer is there. |
| Does `async` create a thread? | No. Only something like `Task.Run` asks the pool for one. |
| Is a task a thread? | No. It represents an operation. A thread is a worker of the operating system, with its own stack. |
| What does the compiler create? | A state machine: the variables as fields, a number for the position, and a method that goes on from there |
| Is it useful for a calculation? | No. The thread is busy, not waiting. |

#### Asynchronous, concurrent and parallel

Asynchronous means that I start something and don't hold a thread until it ends. Concurrent means that several things are in progress during the same time. Parallel means that several things are really executed at the same instant, on several cores. A server with ten thousand waiting requests and two threads is highly concurrent, and hardly parallel. For work that waits, such as HTTP or database calls, I use async and `Task.WhenAll`. For heavy calculations, I use `Parallel.ForEach` or `Task.Run`, because there I need more cores and not less waiting.

| They ask next | Your answer needs |
| --- | --- |
| Is `WhenAll` parallel? | No. The calls start the work, and `WhenAll` waits for it. The operations are concurrent. |
| When do you use `Parallel.ForEachAsync`? | For many asynchronous operations with a limit on how many run at once |
| Would you use `Task.Run` in an API? | Rarely. It moves the work from one pool thread to another and frees nothing. |
| What if you pass an `async` function to `Parallel.ForEach`? | It becomes `async void`. The loop returns before anything is finished. |

#### Why `.Result` is dangerous

`.Result` holds the thread until the task is completed. That can hurt in two ways. With a synchronization context, as in WPF or the old ASP.NET, the continuation needs exactly the thread that I'm blocking. Both wait for each other, and that's a deadlock. ASP.NET Core has no such context, so it usually works there. But under load, all pool threads end up waiting, and the pool adds new ones only slowly. Every request gets slow, even simple ones, while the processor is idle. That's thread pool starvation. The solution is `await` from the endpoint down to the last call.

| They ask next | Your answer needs |
| --- | --- |
| How do you prove starvation? | The processor is quiet, and the pool's threads and queue often grow. The proof is `dotnet-stack`: many threads blocked in the same place. |
| Does `ConfigureAwait(false)` solve it? | It can avoid the deadlock if every `await` in the chain has it. The thread is still blocked. |
| Why not just raise the minimum of threads? | It helps in an incident. It costs memory and switching, and the next peak is higher. |
| You must call async code from a constructor. What do you do? | Move the work to an async factory method or to the startup |

#### Several calls at once

If calls don't depend on each other, I start them all and then await `Task.WhenAll`. The page then needs as long as the slowest call, and not the sum. But I check three things. First, whether the objects allow it: a `DbContext` handles only one operation at a time. Second, how many calls there can be. For a list of orders, I use `Parallel.ForEachAsync` with a limit that fits the other system, or I'd overload it. Third, what happens when one fails: `WhenAll` still waits for the others, and `await` throws only one of the exceptions.

| They ask next | Your answer needs |
| --- | --- |
| How do you get all exceptions? | Keep the task of `WhenAll` and read its `Exception.InnerExceptions`, or look at each task. |
| How do you stop the others after the first failure? | A shared `CancellationTokenSource`, cancelled in the failing call. They stop only if they listen. |
| One item in `Parallel.ForEachAsync` fails. What about the rest? | Nothing new is started. If the items are independent, catch errors for each one and collect them. |
| "20 at a time" or "100 per second": what is the difference? | The first is a concurrency limit, the second a rate limit. If the answers get faster, a concurrency limit alone lets more calls through. |
| How do you choose the limit? | From what the other side allows, divided by the number of servers |
| Two queries at once with EF Core? | A separate context for each, or better, one query |

#### Errors, and `async void`

An async method that returns a task stores its exception in the task. It's thrown again where somebody awaits it. So the `try` must be around the `await`. If nobody awaits the task, the error is silent: no log, no alarm. With `async void`, there is no task. The exception is thrown on a pool thread, nobody can catch it, and the process ends. So I use `async void` only for event handlers in a user interface, with a `try` inside. I also look for hidden ones, such as an async lambda that is passed to `List.ForEach`.

| They ask next | Your answer needs |
| --- | --- |
| How do you send an email after the answer? | A queue in memory with a `BackgroundService`. If it must survive a crash, a queue outside or a table |
| What is wrong with `_ = Task.Run(...)`? | Errors vanish, a restart loses the work, and the request's objects are already disposed. |
| `return task` or `return await task`? | Inside `try` or `using`, always `await`. Otherwise, the difference is small, and `await` gives better stack traces. |

#### Cancellation and timeouts

Cancellation in .NET is a request and not force. The caller gives me a `CancellationToken`. I pass it to every call, and in a long calculation I check it myself. In ASP.NET Core, the token tells me that the customer has left, so I don't work for nobody. Every call to another system also gets its own timeout, because the 100 seconds of `HttpClient` are far too long. I combine both with a linked token. The important part is what a timeout means. I stopped waiting, but the other side may have done the work. So for a payment, I send an idempotency key.

| They ask next | Your answer needs |
| --- | --- |
| When don't you pass the token on? | When something must be finished, such as saving the order after the payment |
| How do you tell a timeout from a customer who left? | Check which token was cancelled. One is a problem to log as a warning, the other is normal. |
| What does `WaitAsync` do? | It ends the waiting. The work goes on. |

#### Shared data across an `await`

Between a check and a change, an `await` lets other requests run. So two customers can both see the last item and both buy it. A `lock` doesn't work here. The compiler forbids an `await` inside, because the lock belongs to a thread, and the thread can change. In one process, I use a `SemaphoreSlim` with one ticket, `WaitAsync`, and `Release` in a `finally`. But that protects only one server. With several servers, the rule belongs in the database, for example as one `UPDATE` that checks the stock and lowers it. Best of all is not to share the data.

| They ask next | Your answer needs |
| --- | --- |
| You lowered the stock, and the card is declined. What now? | Reserve, charge, then confirm or give back. Save the reservation with an end time. When it's over, ask the bank before you give anything back. |
| Is `ConcurrentDictionary` enough? | It protects itself, not a check followed by a change. `GetOrAdd` may call its factory several times. |
| How does `lock` differ from `SemaphoreSlim`? | `lock` belongs to a thread and is reentrant. The semaphore only counts, so it works with `await`, and a second entry waits. |
| Show me a deadlock without `.Result`. | Two locks, taken in opposite order. Everybody must take them in the same order. |
| What happens without the `finally`? | After an exception, the ticket is lost. When all are lost, everybody waits forever. |
| How do you stop a hundred requests from loading the same value? | Share one task, or use `HybridCache`. Each server may still load it once. |

#### `async`, a queue, and how much a server can take

I start with a simple number: requests per second times seconds per request gives the requests in progress. With 400 per second and half a second each, that's 200. If each one blocks a thread, I need 200 threads. With async, I need a handful, but then the next limit appears, such as database connections. So I set a timeout and a limit for each neighbour. Async only frees threads. The customer still waits. If the work may be finished later, I put it into a queue. Then the customer can go, and the work survives a crash. In a checkout, I await the payment and queue the email.

| They ask next | Your answer needs |
| --- | --- |
| The database gets ten times slower. What happens? | Ten times more requests in progress. The connections run out, and requests wait and time out. |
| You deploy with 600 emails waiting in memory. What happens? | They are lost. Save them in a table or a message queue before you answer the customer. |
| Four servers, and the courier allows 20 calls. What is your limit? | Five for each, or one worker behind a queue, or a shared limiter. Name the price of each. |

### Questions to practise

The points for a good answer are at the end of chapter 15. Answer first.

1. Your API is slow at 200 users, but the processor is at 10 %. How do you proceed?
2. What exactly happens between `var task = GetAsync()` and `await task`?
3. A colleague wraps a synchronous database call in `Task.Run` and calls it async. What do you say?
4. Three calls take 0.3, 0.5 and 0.4 seconds. How long does the page need, and what does it depend on?
5. Why does the same `.Result` freeze a WPF window, but not an ASP.NET Core API?
6. How do you process 100,000 orders with an API that allows 20 calls at a time?
7. Where do you use `ConfigureAwait(false)`, and why?
8. When would you return `ValueTask`?
9. How do you protect a counter, a cache entry and the last item in stock?
10. A `BackgroundService` has stopped working, and nobody noticed. What do you change?

### Scenarios for a longer conversation

1. **The slow neighbour.** The courier's API now needs 8 seconds instead of 0.5. Your whole shop is down, although only the product page uses it. Explain what happened, what you do in the next ten minutes, and what you change afterwards.
2. **The old monolith.** An application with 300 endpoints is synchronous everywhere. The management wants "async in this quarter". What do you ask, what do you do first, and what do you promise?
3. **The nightly export.** Two million orders must be read, enriched by calling another service, and written into a file, within two hours. Design it, and say how it continues after a crash.
4. **The disagreement.** A strong developer in your team wants `ConfigureAwait(false)` and `ValueTask` everywhere "for performance". How do you lead this discussion?

### From your own work

Prepare one true story for each of these. For each, write down five things: what the situation was, what **you** decided, why, which other way you turned down, and what you would do differently today. Use numbers if you have them.

- A slow or frozen system whose cause was waiting and not calculating
- An error that appeared only under load
- A call to another system that failed halfway, and how you made it safe
- A time when you decided **against** making something asynchronous or parallel

### You are ready when you can

- Explain an `await` with the waiter and then again with the exact terms, each in a minute
- Draw the circle of a deadlock, and say which arrow you would remove
- Name the signs of starvation, and the tools that prove it
- Calculate the requests in progress for a system that you know
- Say what a timeout tells you about a payment, and what it doesn't
- Find the mistakes in chapter 12 from their symptoms alone

## 15. Answers

Compare not only the result, but also your reason. The points for the interview questions are at the end.

### Chapter 1

1. **It gets much smaller, but it doesn't disappear.** With eight threads and 5 milliseconds for each customer, 200 customers need roughly an eighth of a second. Few people would notice. With more customers, or on the day when the courier gets slow, it's back.
2. **No.** Here, the thread doesn't stand around. It works. Somebody must do the calculation.

### Chapter 2

3. **No thread runs or waits for it on our side.** The database works on its own computer. Our thread sends the question and is free. A thread of the pool is needed again only when the answer arrives.
4. **It waits until one of the first eight is finished, so about 100 milliseconds.** Tickets don't help, because all waiters are really working. You need more or faster processors, or less work.

### Chapter 3

5. **"I have a task" moves behind "answer received".** `Thread.Sleep` blocks the thread inside `StockAsync`. The page gets the task only after 0.3 seconds, and it's already completed.
6. **On the caller's thread, from beginning to end.** The caller gets control back when everything is done. Older compilers warned about it with CS1998.
7. **Another thread may go on after the `await`.** It has its own value of that field, perhaps one that belongs to another request. For this purpose, there is `AsyncLocal`, which we meet in chapter 9.

### Chapter 5

8. **No.** The second call is started only after the first `await` is finished. `WhenAll` with one task changes nothing. The **start** decides, not the waiting.
9. **One at a time.** That's gentle, and good for a few items or when the order matters. For many items it's slow, because the waiting times add up.
10. **They get the calls at the same moment.** The number of calls is the same, but the peaks are higher. If one service is already struggling, that can be too much.
11. **Twenty.** By 100 calls per second × 0.2 seconds, that's 20 in progress. If the API answers in 0.05 seconds, the same 20 places make 400 calls per second, and most are refused. So a faster neighbour can break a design that has only a concurrency limit. Use a rate limiter.

### Chapter 6

12. **No.** Even before any `await`, an exception in an `async void` method isn't given to the caller. It's sent to the synchronization context or to the thread pool, and it ends the process in the same way.
13. **They go on, and nobody listens to them.** Their results are lost, and their errors stay unseen. Do the work that can fail before you start the calls, or cancel them with a shared token when that line fails.

### Chapter 7

14. **The money is taken, and the order may not be saved.** The customer's token cancels the saving. After the payment, use a token of your own with a time limit, and be ready to find a payment without an order.
15. **Customers who left, and calls that took too long.** The first is normal: count it, or log it as information. The second is a warning, with the name of the system that was too slow. Look at which token was cancelled.

### Chapter 8

16. **The deadlock is gone, but the blocked thread isn't.** There is no context any more, so the circle can't form. Under load, the same line causes starvation, which is harder to recognise.
17. **It waited for a free thread, and not for any code of its own.** A health check waits in the same way. If it takes too long, the platform restarts the container. The remaining servers get its traffic and are blocked even faster.

### Chapter 9

18. **The stack belongs to the thread, and the thread leaves.** It uses the same memory for its next work. The method may go on later on another thread, so its variables must live in an object.
19. **The endpoint sees it. The middleware doesn't see the change,** if the endpoint is an `async` method. Such values travel down and not back up. If you need a way back, put a changeable object into the `AsyncLocal` before the call, or use `HttpContext.Items`.

### Chapter 10

20. **No.** Many requests change the list at the same time, on different threads. A normal `List` can lose entries or throw. Use a `lock` around the short access, or a `ConcurrentQueue`.
21. **It prevents selling twice, but it isn't safe.** After a crash, the payment is done, and the number in memory is gone. Save a reservation with an end time in the database before the payment. Then a crash leaves a trace that can be repaired.

### Chapter 11

22. **Nearly nothing.** One pool thread is freed, and another one is busy for a second. With eight cores, about eight PDFs are finished per second in any case. Limit how many run at once, or give them to a separate worker.
23. **The worker lives as long as the application.** A service from its constructor would live as long, including its database context. With a scope, each order gets fresh objects, which are disposed afterwards.

### Chapter 13

24. **First 2, then 200.** That's 100 × 0.02 and 100 × 2. With 100 connections, half of the requests wait for one, and the queue keeps growing, because only 50 requests per second can be finished. They end with a timeout.
25. **Right: the server can handle more waiting customers. Wrong: one checkout gets faster.** That needs calls that run together, or work that moves out of the request. First measure where the time of one checkout goes, and whether threads are blocked at all.

### Questions to practise

These are points, not finished answers. If you've said most of them with a reason, your answer was good.

| Question | A good answer contains | Read again |
| --- | --- | --- |
| 1. Slow, and idle | Waiting, not calculating. Look at the pool's threads and queue, and at the calls to other systems. `dotnet-stack` shows blocked threads. Test the repair under load. | 8, 12 |
| 2. Between call and `await` | The call runs until the first real wait and returns a task. The work is in progress. At the `await`, the method goes on at once or pauses. | 3, 4 |
| 3. `Task.Run` around a blocking call | A pool thread is still blocked, plus extra work for the pool. Useful for a window, not in an API. Use the async method of the library. | 11, 13 |
| 4. Three calls | 1.2 seconds one after another, 0.5 together. Only if they are independent, and the objects and the other systems allow it. | 5 |
| 5. WPF and ASP.NET Core | The context sends the continuation to the blocked thread. ASP.NET Core has none, but suffers from starvation. | 8 |
| 6. 100,000 orders | A limit of 20 at a time for all servers together, a rate limit if there is one, a stream instead of a full list, timeouts, errors caught for each order, repeats with a key, and a note of what is done | 5, 11 |
| 7. `ConfigureAwait(false)` | General libraries. Not needed in ASP.NET Core, and wrong in window code that touches the window afterwards. | 8 |
| 8. `ValueTask` | A very frequent call that usually has its answer ready, proved by a measurement. Await it only once. | 9 |
| 9. Three kinds of sharing | Counter: `Interlocked`, one step in memory. Cache: one shared task or `HybridCache`, up to once for each server. Stock: one statement in the database, because all servers must agree. | 10 |
| 10. The silent worker | Catch errors for each piece of work, count and log them. If it must stop, end with an exit code that isn't 0. Set an alarm on the age of the oldest work. | 11, 12 |

| Scenario | A good answer contains | Read again |
| --- | --- | --- |
| 1. The slow neighbour | Sixteen times more requests in progress. Threads or connections run out, and all pages suffer. Confirm it with `/ping` and the open connections. Now: switch the courier's part off. Customers lose the exact date, but can buy. Later: a timeout, a limit for each neighbour, no blocking, and a load test with a slow neighbour. | 8, 13 |
| 2. The old monolith | Ask which problem it solves, and measure it. Change complete paths, the busiest first, from the bottom up. Promise a result for users, such as a response time at a certain load, and not a number of changed methods. | 13 |
| 3. The nightly export | Two million in 7,200 seconds is about 280 calls per second. At 0.1 seconds each, that's 28 in progress, so ask what the service allows, or for a call that takes many orders. Stream, limit, use a channel with little room. Orders finish out of order, so there is no simple "position": work in blocks of 1,000, one file part for each, and note a block only when its part is complete. After a crash, repeat the open block. | 5, 11, 13 |
| 4. The disagreement | Listen for the real problem. Measure the path together. Explain the price: stricter rules and code that is harder to read. Agree on a rule for libraries and one for applications, and let the build check it. | 8, 9 |

## 16. Brush up

You know this already, and need it back quickly. If a topic doesn't come back to you, read its chapter again.

### The idea

**Why `async`** (chapters 1 and 2). A blocked thread waits and does nothing. With `await`, it goes back to the pool while the database or the network works. So a few threads can look after thousands of waiting requests. **Remember:** it helps the server, not the single request, and it doesn't help calculations.

**Who waits** (chapter 2). No thread does. The operating system reports the answer, and a pool thread runs the continuation. **Remember:** 10,000 customers were waiting, and the pool had two threads.

**What happens at an `await`** (chapter 3). The method runs on the caller's thread until the first task that isn't completed. Then it returns a task. Later, any pool thread goes on. **Remember:** the call starts the work, and the `await` waits for it.

**The state machine** (chapter 9). The variables become fields, and a number remembers the position. `MoveNext` runs at the start and after each real pause. **Remember:** two pauses mean three calls.

### Several things at once

**Together** (chapter 5). Start independent calls first, then await `Task.WhenAll`. The slowest call decides. **Remember:** a `DbContext` can do only one thing at a time.

**Limits** (chapter 5). `WhenAll` over a list sends everything at once. `Parallel.ForEachAsync` or a `SemaphoreSlim` limits it. One error stops the loop, unless you catch it for each item. **Remember:** "at the same time" and "per second" are two limits, and both count for all servers together.

**Shared data** (chapter 10). An `await` between check and change lets others in. `lock` can't contain an `await`, so use a `SemaphoreSlim` with `finally`. Take several locks always in the same order. **Remember:** it protects one process. For several servers, let the database decide: reserve, charge, confirm.

**Loading a value once** (chapter 10). When a stored value expires, everybody loads it. Share one task, or use `HybridCache`. **Remember:** a `ConcurrentDictionary` protects itself, and not the steps around it.

### When something goes wrong

**Exceptions** (chapter 6). The task keeps the exception, and the `await` throws it. `WhenAll` waits for all tasks, and `await` throws only one error. **Remember:** the `try` belongs around the `await`.

**`async void`** (chapter 6). There is no task, so nobody can catch the error, and the process ends. **Remember:** an `async` lambda given to `List.ForEach` is `async void`, too.

**Forgotten tasks** (chapters 6 and 11). An error in a task that nobody awaits is silent. For work after the answer, use a channel with a `BackgroundService`. **Remember:** memory is lost at every release. Important work needs a queue outside.

**Cancellation** (chapter 7). A token is a request. Pass it on, and check it in long calculations. **Remember:** don't pass the customer's token to a step that must be finished, such as saving after a payment.

**Timeouts** (chapter 7). `HttpClient` waits 100 seconds by default. Set your own limit, linked with the customer's token. **Remember:** a timeout ends your waiting, not the other side's work. Repeat a payment only with an idempotency key.

**Deadlock** (chapter 8). `.Result` holds the one thread that the continuation needs. It happens in window programs, old ASP.NET and Blazor. **Remember:** a circle of waiting. `await` removes it.

**Starvation** (chapter 8). In ASP.NET Core, blocked threads make every page slow. The processor is quiet, and the number of threads often grows slowly. `dotnet-stack` proves it. **Remember:** even `/ping` needed ten seconds.

### Design

**`ConfigureAwait(false)`** (chapter 8). It means "any thread may go on". Use it in general libraries, and not in application code. **Remember:** it's no cure for `.Result`.

**`Task.Run`** (chapter 11). It's for calculations, above all to keep a window alive. **Remember:** in a web request, it takes one pool thread to free another.

**`ValueTask`** (chapter 9). It saves an object when the answer is usually ready. **Remember:** await it only once, and measure before you use it.

**Requests in progress** (chapter 13). Requests per second × seconds per request. **Remember:** a neighbour who is ten times slower means ten times more requests in progress.

**`async` or a queue** (chapter 13). `async` saves threads while the customer waits. A queue lets the customer go, and survives a crash. **Remember:** await the payment, and queue the email.

### Which tool for which problem?

| You want to | Use | Don't use |
| --- | --- | --- |
| Wait for a database or an HTTP call | `await` | `.Result`, `.Wait()`, `Task.Run` |
| Make three independent calls | `Task.WhenAll` | Three `await`s in a row |
| Make 10,000 calls | `Parallel.ForEachAsync` | `WhenAll` over the list |
| Calculate on several cores | `Parallel.For`, `Parallel.ForEach` | `async`, or an `async` function inside them |
| Let only one in, with an `await` inside | `SemaphoreSlim` | `lock` |
| Change a number in memory | `Interlocked` | `count++` |
| Do work after the answer | A channel and a `BackgroundService` | `_ = Task.Run(...)` |
| Wait for an event from an old library | `TaskCompletionSource` | A loop with `Thread.Sleep` |

### The exact terms for the interview

| Term | Say it like this |
| --- | --- |
| Thread pool | A set of reusable threads that .NET keeps for short pieces of work. |
| Task | An object that stands for an operation and its later result. |
| Continuation | The code that runs after the awaited task is completed. |
| State machine | The object that remembers a method's variables and its position. |
| I/O-bound, CPU-bound | Limited by waiting for something outside, or by calculation. |
| Synchronization context | A rule that says where a continuation must run. |
| Execution context | Data, such as a trace ID, that flows with the code over an `await`. |
| Thread pool starvation | Work is waiting, the processor is free, and no thread is. |
| Deadlock | Two sides wait for each other, and neither can go on. |
| Race condition | The result depends on who comes first. |
| Cooperative cancellation | One side asks for a stop, and the other decides when. |
| Concurrency, rate limit | How many may be open at once, and how many may start in a period. |
| Backpressure | The slow side makes the fast side wait. |
| Bulkhead | A separate limit for each neighbour, so that one can't use up everything. |
| Circuit breaker | After many failures, stop calling for a while and fail at once. |

## 17. Sources

- Basics: [asynchronous programming in C#](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/), [the task-based pattern](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap) and [the thread pool](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool)
- Who waits: Stephen Cleary, [There Is No Thread](https://blog.stephencleary.com/2013/11/there-is-no-thread.html)
- Inside: Stephen Toub, [How Async/Await Really Works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/) and [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- Runtime Async: [documentation](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async)
- Starvation: [how to find it](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation) and [the runtime's metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/built-in-metrics-runtime)
- ASP.NET Core: [best practices](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices), [no synchronization context](https://blog.stephencleary.com/2017/03/aspnetcore-synchronization-context.html) and [request timeouts](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts)
- Cancellation: [in managed threads](https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads)
- Shared data: [an overview of all locks](https://learn.microsoft.com/en-us/dotnet/standard/threading/overview-of-synchronization-primitives), [the lock statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock) and [HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid)
- Entity Framework Core: [threading issues with a context](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues)

**How the experiments were run.** In December 2026, on .NET 10.0 in a release build, under Windows 11 on a computer with eight processor cores. A script copied code and output into this guide. The shop, the courier and the customers were three separate programs on the same computer, over real HTTP. The queries ran against SQL Server LocalDB with Entity Framework Core 10. The stock service and the other slow answers inside one program are simulated with `Task.Delay`. Most of them start their code on a thread of the pool, as a web server does. In the output of `async void`, we shortened the stack trace and removed the paths.

**How reliable the numbers are.** The load tests ran at least four times, and twice more with connections that were already open. The order of the versions was always the same, but the exact times and thread counts changed from run to run. All programs shared one computer, so don't take the numbers as a benchmark. The number of a thread can also differ each time.

**What was not run.** Runtime Async, WPF, Blazor and the old ASP.NET. The deadlock uses our own small context with one thread, which follows the same rule. The tools `dotnet-counters` and `dotnet-stack` weren't run either. What they show comes from the documentation.

**What is opinion.** Most of chapter 13, the interview answers, and everything marked "Recommendation". This guide was written with the help of Claude, an AI assistant.
