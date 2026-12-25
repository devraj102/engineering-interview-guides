# Async and Await in ASP.NET Core

*Small lessons, one idea at a time: understand it, use it in production, and explain it*

Last updated: 24 December 2026

This guide teaches `async` and `await` for web applications. It starts with one slow request, and ends with problems from production and decisions about design. Each lesson has one main idea and a small example from an online shop. You should know basic C# and what a web request is. Nothing else is needed.

It describes .NET 10 with ASP.NET Core 10 and Entity Framework Core 10. .NET 10 is [the long-term support version](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). .NET 11 came out in November 2026. What it changes is in [lesson 17](#17-the-state-machine-how-await-works-inside).

**How sure is a statement?** Where it matters, the text says so:

- **Documented:** Microsoft's documentation says it.
- **Experimentally observed:** we saw it in our own runs. Your computer may show something else.
- **Recommendation:** engineering judgment. Good developers may disagree.

All printed output comes from real runs. Before a result, you are asked to predict it. Take a moment to do it.

Coming back before an interview? Go to [Brush up](#23-brush-up). It takes about 15 minutes.

<!-- toc -->

- [1. Why async exists: a thread that only waits](#1-why-async-exists-a-thread-that-only-waits)
  - [Experiment 1: 200 customers at the same moment](#experiment-1-200-customers-at-the-same-moment)
- [2. async and await: what runs first?](#2-async-and-await-what-runs-first)
  - [Experiment 2: follow the numbers](#experiment-2-follow-the-numbers)
- [3. Task: a result that comes later](#3-task-a-result-that-comes-later)
- [4. Completed tasks: when await doesn't wait](#4-completed-tasks-when-await-doesnt-wait)
  - [Experiment 3: the second call](#experiment-3-the-second-call)
- [5. Blocking calls: why .Result hurts](#5-blocking-calls-why-result-hurts)
  - [Experiment 4: 200 customers and .Result](#experiment-4-200-customers-and-result)
- [6. Task.WhenAll: several calls at once](#6-taskwhenall-several-calls-at-once)
- [7. Exceptions: when a call fails](#7-exceptions-when-a-call-fails)
  - [Experiment 5: two errors and one success](#experiment-5-two-errors-and-one-success)
- [8. DbContext: one query at a time](#8-dbcontext-one-query-at-a-time)
- [9. Cancellation: the customer leaves](#9-cancellation-the-customer-leaves)
  - [Experiment 6: a report for nobody](#experiment-6-a-report-for-nobody)
- [10. Timeouts: when nobody answers](#10-timeouts-when-nobody-answers)
- [11. Fire and forget: work that gets lost](#11-fire-and-forget-work-that-gets-lost)
  - [Experiment 7: the mail server is down](#experiment-7-the-mail-server-is-down)
- [12. Background services: work for later](#12-background-services-work-for-later)
- [13. Race conditions: one helmet left](#13-race-conditions-one-helmet-left)
  - [Experiment 8: three customers, one helmet](#experiment-8-three-customers-one-helmet)
- [14. Limited concurrency: not too many at once](#14-limited-concurrency-not-too-many-at-once)
- [15. CPU-bound work: a busy processor](#15-cpu-bound-work-a-busy-processor)
  - [Experiment 9: 100 requests that calculate](#experiment-9-100-requests-that-calculate)
- [16. Async streams: lists piece by piece](#16-async-streams-lists-piece-by-piece)
- [17. The state machine: how await works inside](#17-the-state-machine-how-await-works-inside)
- [18. Deadlock: each waits for the other](#18-deadlock-each-waits-for-the-other)
- [19. Problems from production](#19-problems-from-production)
  - [Problem 1: slow pages, and a processor that does nothing](#problem-1-slow-pages-and-a-processor-that-does-nothing)
  - [Problem 2: "A second operation was started on this context"](#problem-2-a-second-operation-was-started-on-this-context)
  - [Problem 3: the server restarts, and no request has failed](#problem-3-the-server-restarts-and-no-request-has-failed)
  - [Problem 4: some mails were never sent](#problem-4-some-mails-were-never-sent)
  - [Problem 5: one slow service makes everything slow](#problem-5-one-slow-service-makes-everything-slow)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [20. Decisions about design](#20-decisions-about-design)
- [21. Preparing for the interview](#21-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [22. Answers](#22-answers)
- [23. Brush up](#23-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [24. Sources](#24-sources)

<!-- /toc -->

## 1. Why async exists: a thread that only waits

A customer opens the page of a product. The shop asks a shipping company for the price. The answer takes one second.

```csharp
app.MapGet("/sync", () =>
{
    Thread.Sleep(1000);            // the thread stands still
    return "Shipping: 5 euros";
});
```

In ASP.NET Core, lines such as `app.MapGet` stand in the file `Program.cs`, which needs no class around it. Other code in this guide stands in a class.

`Thread.Sleep(1000)` stands for the slow call. It means: wait here for one second.

### The problem

Your code is run by a **thread**. Think of it as a worker. ASP.NET Core doesn't hire a new worker for each request. It takes one from a group that is reused, the **thread pool**, and the worker goes back when it's free.

In this code, the worker does nothing for a whole second. But it isn't free. It stands still and waits for the answer.

One customer doesn't notice. What happens when 200 customers come at the same moment? Then 200 workers would have to stand still, and the pool quickly gives only about [one per processor](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads). After that, it adds more slowly.

### The solution

Let the worker go while we wait.

```csharp
app.MapGet("/async", async () =>
{
    await Task.Delay(1000);        // the thread is free
    return "Shipping: 5 euros";
});
```

Three things changed:

- `Task.Delay` instead of `Thread.Sleep`. Both take one second, but `Task.Delay` doesn't hold a thread.
- `await` means: "Continue here when this is finished. Until then, the thread can do other work."
- `async` allows us to use `await` in this method.

### Experiment 1: 200 customers at the same moment

**Objective.** See what a waiting thread costs.

We send 200 requests at once, first to `/sync` and then to `/async`. Each request still needs one second for the shipping company.

**Predict.** How long does the slowest customer wait in each version?

**Observe.**

| Version | Fastest | Middle | Slowest | Threads | `/ping` |
| --- | --- | --- | --- | --- | --- |
| `/sync` | 3.1 s | 10.1 s | 20.2 s | 12 | 18.9 s |
| `/async` | 1.0 s | 1.1 s | 1.1 s | 9 | 0.0 s |

The column `threads` shows the highest number of pool threads that we saw. We'll use `ping` in lesson 5.

**Explain.** In `/sync`, each waiting request keeps a thread. When all threads stand still, the next customers wait in a queue. The pool adds threads, but slowly: in this run, we never saw more than 12. Even the fastest customer waited 3 seconds. The server also needs free threads to read requests and to send answers.

In `/async`, no request keeps a thread while it waits. So 9 threads were enough for all 200.

**Now with one customer.** We ran both again with a single request:

| Version | Fastest | Middle | Slowest | Threads | `/ping` |
| --- | --- | --- | --- | --- | --- |
| `/sync` | 1.0 s | 1.0 s | 1.0 s | 5 | 0.0 s |
| `/async` | 1.0 s | 1.0 s | 1.0 s | 6 | 0.0 s |

There's no difference. **Async didn't make the request faster.** The shipping company still needs its second.

**Apply.** Use `await` when your code waits for something outside of it: a database, another API, a file.

### In real code

You won't write `Task.Delay` in a shop. These calls take its place:

| You wait for | Without async | With async |
| --- | --- | --- |
| Another API | `http.Send(request)` | `await http.SendAsync(request)` |
| A database | `db.Orders.ToList()` | `await db.Orders.ToListAsync()` |
| A file | `File.ReadAllText(path)` | `await File.ReadAllTextAsync(path)` |

This kind of waiting has a name: **input and output**, or **I/O**. The processor has nothing to do. The answer comes from somewhere else.

### The definition

**Asynchronous code doesn't hold a thread while it waits. `await` pauses the method, and not the thread.**

### Remember

- Async doesn't make one request faster.
- It lets the same few threads serve many more requests.

### Check your understanding

**Check yourself 1.** A page needs 2 seconds, because a database query is slow. A colleague changes `ToList` to `await ToListAsync`. How long does the page need for a single customer now?

**Check yourself 2.** An internal page has three users. Will they notice that you made it async?

[Answers](#answers-to-lesson-1)

## 2. async and await: what runs first?

`await` pauses a method. But who continues, and when? This is the part that confuses most people, so let's look at it line by line.

### Experiment 2: follow the numbers

**Objective.** See the order in which the lines run.

```csharp
class Program
{
    static async Task Main()
    {
        Console.WriteLine("1. Start");
        Task<int> task = GetPriceAsync();
        Console.WriteLine("3. I have a task, but no price yet");
        int price = await task;
        Console.WriteLine($"5. The price is {price}");
    }

    static async Task<int> GetPriceAsync()
    {
        Console.WriteLine("2. Ask the shipping company");
        await Task.Delay(1000);
        Console.WriteLine("4. The answer is here");
        return 5;
    }
}
```

This is a complete program, and it starts in `Main`. You can copy it and run it.

**Predict.** The texts already have numbers. Cover them, and ask yourself: which text comes directly after "Ask the shipping company"?

**Observe.**

```text
1. Start
2. Ask the shipping company
3. I have a task, but no price yet
4. The answer is here
5. The price is 5
```

**Explain.**

1. We print "Start".
2. We call `GetPriceAsync`. It runs **at once, on the same thread**, like any other method. It prints line 2.
3. It reaches `await Task.Delay(1000)`. The second isn't over, so the method pauses here. It gives us a **task** back.
4. We continue with the line after the call, and print line 3. We don't have a price yet.
5. We reach `await task`. The task isn't finished, so now we pause too.
6. One second later, `GetPriceAsync` continues after its `await`. It prints line 4 and returns 5.
7. Now the task is finished. We continue after our `await`, and get the 5 out of it.

The same steps as a picture:

```mermaid
sequenceDiagram
    participant C as Our code
    participant G as GetPriceAsync
    participant S as Shipping company
    C->>G: call
    G->>S: ask
    G-->>C: a task, not finished
    Note over C: prints line 3, then awaits
    Note over C,G: no thread is waiting here
    S-->>G: the answer
    Note over G: prints line 4
    G-->>C: the task is finished: 5
```

*Look at the middle: both methods are paused, and no thread is held.*

### Two mistakes that people make

**Mistake 1:** "The method starts when I await it." No. It starts when you call it. `await` only waits for the end.

**Mistake 2:** "An async method runs on another thread." No. It runs on the caller's thread until its first `await` that has to wait.

### In ASP.NET Core

It works the same way in an endpoint. When your code pauses, the thread goes back to the pool and can serve another request. When the answer arrives, any free thread of the pool continues your code. It can be the same one or another one.

```csharp
app.MapGet("/who/{id}", async (int id) =>
{
    Console.WriteLine(
        $"request {id} before: thread {Environment.CurrentManagedThreadId}");
    await Task.Delay(1000);
    Console.WriteLine(
        $"request {id} after:  thread {Environment.CurrentManagedThreadId}");
});
```

We sent 40 requests at the same moment. Here are three of them:

```text
request 1 before: thread 9
request 1 after:  thread 11
```

So don't store anything on "your" thread. After an `await`, you may be on another one. If data must follow the request, pass it as a parameter. The type `AsyncLocal<T>` can also carry it across an `await`.

### A calls B, then C

Real code is rarely one method. Here, `A` calls `B`, and later `C`. Think of `B` and `C` as two database queries. `Say` prints a text with the second in front of it.

```csharp
class Program
{
    static System.Diagnostics.Stopwatch clock = new();

    static async Task Main()
    {
        clock.Start();
        await A();
    }

    static async Task A()
    {
        Say("A starts");
        await B();
        await C();
        Say("A ends");
    }

    static async Task B()
    {
        Say("B starts");
        await Task.Delay(1000);              // an I/O operation
        Say("B ends");
    }

    static async Task C()
    {
        Say("C starts");
        await Task.Delay(1000);              // another I/O operation
        Say("C ends");
    }

    static void Say(string text) =>
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0} s  {text}");
}
```

```text
0 s  A starts
0 s  B starts
1 s  B ends
1 s  C starts
2 s  C ends
2 s  A ends
```

1. `A` calls `B`. The thread goes into `B`.
2. `B` starts the I/O operation and reaches its `await`.
3. The operation isn't finished, so `B` pauses, and then `A` pauses.
4. **Now** the thread is free.
5. The I/O operation completes. A free thread continues `B`, maybe a different one.
6. `B` finishes, so `A` continues and calls `C`.
7. The same happens again: `C` pauses, and the thread is free.
8. `C` finishes, and then `A` finishes.

While the I/O is running, **no thread is working on it or waiting for it**.

### Remember

- Calling the method starts the work.
- `await` waits for the result, without holding the thread.
- After `await`, any thread of the pool can continue.

### Check your understanding

**Check yourself 3.** In experiment 2, we remove the line `int price = await task;` and the line after it. Is the shipping company still asked?

**Check yourself 4.** An async method calculates for two seconds, and only then reaches its first `await`. When does the caller get the task back?

[Answers](#answers-to-lesson-2)

## 3. Task: a result that comes later

In lesson 2, `GetPriceAsync` gave us a task before it had a price. What did we get?

### An example

You order a coffee and get a number. The number isn't the coffee. But you can wait with it, and you get your coffee when it's ready. Or you hear that the machine is broken.

A `Task<int>` is like that number. It isn't the price. It stands for a price that comes later.

### The definition

**A task is an object that represents an operation. It tells you whether the operation is finished, and it holds the result or the error.**

A task ends in one of three ways:

| State | What it means | What `await` does |
| --- | --- | --- |
| `RanToCompletion` | It worked | Gives you the result |
| `Faulted` | It failed | Throws the exception |
| `Canceled` | It was stopped | Throws an `OperationCanceledException` |

### Which type do I return?

| Your method gives back | Write |
| --- | --- |
| A value, such as a price | `async Task<int>` |
| Nothing | `async Task` |
| Nothing, and nobody can wait for it | `async void`: don't, see [lesson 11](#11-fire-and-forget-work-that-gets-lost) |

Inside the method, you write `return 5;`. The compiler puts the 5 into the task for you.

### A task is not a thread

This is a favourite question in interviews. While we wait for another API, **which thread is waiting?**

None. We sent the request over the network. Now the answer is on its way, and there is nothing to calculate. When it arrives, the operating system tells .NET, and a thread of the pool continues our method. The task only remembers what must happen then.

Some tasks do need a thread: `Task.Run` gives work to the thread pool, and a thread runs it. So a task can use a thread, but it isn't one. We'll look at `Task.Run` in [lesson 15](#15-cpu-bound-work-a-busy-processor).

### Remember

- A task is a promise of a result, and not a worker.
- `await` takes the result, or the exception, out of the task.

### Check your understanding

**Check yourself 5.** 500 requests are waiting for a database at this moment. The code uses `await`. How many threads are waiting?

**Check yourself 6.** What is wrong here: `int price = GetPriceAsync();`?

[Answers](#answers-to-lesson-3)

## 4. Completed tasks: when await doesn't wait

We said that `await` pauses the method. That isn't always true.

### The problem

Asking the shipping company takes a second each time. But the price for a city rarely changes. So we keep it in memory after the first call.

### Experiment 3: the second call

**Objective.** See what a task looks like when the answer is already there.

```csharp
class Program
{
    // the prices that we already know
    static Dictionary<string, int> saved = new();

    static async Task Main()
    {
        Task<int> first = GetPriceAsync("Delhi");
        Console.WriteLine($"First call, already finished?  {first.IsCompleted}");
        await first;

        Task<int> second = GetPriceAsync("Delhi");
        Console.WriteLine($"Second call, already finished? {second.IsCompleted}");
    }

    static async Task<int> GetPriceAsync(string city)
    {
        if (saved.TryGetValue(city, out var price)) return price;
        await Task.Delay(1000);
        saved[city] = 5;
        return 5;
    }
}
```

**Predict.** `IsCompleted` says whether a task is finished. We look directly after each call. What do the two lines print?

**Observe.**

```text
First call, already finished?  False
Second call, already finished? True
```

**Explain.** The first call reaches `await Task.Delay(1000)`. It pauses, and we get an unfinished task.

The second call finds the price in memory and returns. It never reaches an `await`. So its task is finished before we get it.

What happens if you `await` a finished task? The method simply goes on, on the same thread. It doesn't pause, and it doesn't give the thread back. This is [documented](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/await).

This dictionary is fine for one caller. If many requests share it, use a `ConcurrentDictionary`, because a normal one isn't made for several threads.

**Apply.** The exact sentence for an interview is: **`await` pauses the method only if the operation isn't finished yet.**

### Remember

- `async` in front of a method doesn't make it wait, and doesn't move it to another thread.
- An async method with no real waiting runs like a normal method.

### Check your understanding

**Check yourself 7.** A method is marked `async`, but it only calculates and has no `await`. Does the caller's thread become free while it runs?

[Answer](#answers-to-lesson-4)

## 5. Blocking calls: why .Result hurts

We have an async method:

```csharp
public static class Shipping
{
    public static async Task<string> GetPriceAsync()
    {
        await Task.Delay(1000);        // the shipping company needs one second
        return "Shipping: 5 euros";
    }
}
```

Now an old method, which isn't async, needs the price. It gets a task, but it wants the text. There is a tempting shortcut:

```csharp
app.MapGet("/result", () =>
{
    return Shipping.GetPriceAsync().Result;
});
```

It compiles, and on your computer it works. `.Result` means: **stand here until the task is finished, then give me the value.** `.Wait()` and `.GetAwaiter().GetResult()` stand and wait too. If the task fails, `.Result` and `.Wait()` even wrap the error in another one, an `AggregateException`.

### The problem

The thread stands still again, as in lesson 1. And there's something new. Now one request needs two threads:

1. The first thread stands at `.Result` and waits for the task.
2. The answer arrives. A **second** thread is needed to continue `GetPriceAsync` after its `await`.
3. Only then is the task finished, and the first thread can go on.

What if all threads of the pool stand at `.Result`? Then nobody is free for step 2.

### Experiment 4: 200 customers and .Result

**Objective.** See what blocked threads do to the whole application.

We send 200 requests at once to `/result`, and then to a version that uses `await`. Shortly after they start, one more customer opens `/ping`. That page does nothing at all. It only returns the word "pong".

**Predict.** How long does `/ping` take?

**Observe.**

| Version | Fastest | Middle | Slowest | Threads | `/ping` |
| --- | --- | --- | --- | --- | --- |
| `/result` | 2.8 s | 9.4 s | 14.0 s | 29 | 12.7 s |
| `/async` | 1.0 s | 1.1 s | 1.1 s | 9 | 0.0 s |

And this is what happened inside the server, second by second, in the version with `.Result`:

```text
0 s   threads  11   waiting work   21
1 s   threads  12   waiting work   27
2 s   threads  13   waiting work   12
3 s   threads  14   waiting work    1
4 s   threads  17   waiting work    2
5 s   threads  19   waiting work    2
6 s   threads  20   waiting work    3
7 s   threads  22   waiting work    1
8 s   threads  24   waiting work    1
```

**Explain.** `/ping` needs almost no time. But it needs a thread, and all threads were standing at `.Result`. So it waited nearly 13 seconds in the queue.

Look at the number of threads. It grows by one or two each second. The pool sees that work is waiting and adds threads, but carefully. The last column gets small long before the waiting is over. It counts only the queue of the pool, and the web server probably keeps some waiting work in queues of its own. So a short queue doesn't prove that all is well.

One detail may surprise you: `.Result` was faster here than `Thread.Sleep` in experiment 1. Since .NET 6, the pool [reacts better](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation) when a thread waits for a task. It's still far from the version with `await`.

**Apply.** One slow page that blocks can stop pages that have nothing to do with it, even the health check. A load balancer may then think that the server is broken.

### The definition

**Thread pool starvation means that all threads of the pool are busy or blocked, so new work has to wait for a free one.**

Look for the typical signs: requests are slow, **the processor has little to do**, and the number of threads [grows slowly and steadily](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation).

### The solution

Use `await`, and make the calling method async too:

```csharp
app.MapGet("/good", async () =>
{
    return await Shipping.GetPriceAsync();
});
```

Then its caller must be async as well, and so on, up to the endpoint. This is called **async all the way**. ASP.NET Core supports it everywhere: endpoints, controllers, middleware and filters.

### What about the famous deadlock?

You may have heard that `.Result` freezes the application forever. That happens in WPF, Windows Forms and the old ASP.NET. There, the rest of the method must continue on one special thread, and that thread is standing at `.Result`. We look at it step by step in [lesson 18](#18-deadlock-each-waits-for-the-other).

The object that brings the code back to that thread is called the **synchronization context**. ASP.NET Core [doesn't have one](https://devblogs.microsoft.com/dotnet/configureawait-faq/). We checked: in our endpoint, `SynchronizationContext.Current` is `null`. So this deadlock doesn't happen there. But starvation does.

### Remember

- Never use `.Result`, `.Wait()` or `.GetAwaiter().GetResult()` on a task that may not be finished.
- In ASP.NET Core, the danger isn't the classic deadlock. It's starvation.

### Check your understanding

**Check yourself 8.** The application is slow. The processor is at 5%. A colleague wants a bigger server. What do you say?

**Check yourself 9.** After `await Task.WhenAll(a, b)`, someone writes `a.Result`. Does this block a thread?

[Answers](#answers-to-lesson-5)

## 6. Task.WhenAll: several calls at once

The product page needs three things: the stock, the shipping price and the reviews.

```csharp
class ProductPage
{
    async Task LoadAsync()
    {
        var stock = await GetStockAsync();        // 0.3 s
        var price = await GetPriceAsync();        // 0.5 s
        var reviews = await GetReviewsAsync();    // 0.4 s
    }
}
```

No thread is blocked. And still, the customer waits 1.2 seconds. Why?

### The problem

Each call starts only when the one before is finished. But the price doesn't need the stock. The three calls have nothing to do with each other. Why should they wait for each other?

### The solution

Start all three first. Wait afterwards.

```csharp
class Program
{
    static async Task Main()
    {
        await GetStockAsync();                    // a first run, to warm up
        var clock = System.Diagnostics.Stopwatch.StartNew();
        await OneAfterAnotherAsync();
        Console.WriteLine($"One after another: {clock.Elapsed.TotalSeconds:0.0} s");

        clock.Restart();
        await TogetherAsync();
        Console.WriteLine($"Together:          {clock.Elapsed.TotalSeconds:0.0} s");
    }

    static async Task OneAfterAnotherAsync()
    {
        var stock = await GetStockAsync();        // 0.3 s
        var price = await GetPriceAsync();        // 0.5 s
        var reviews = await GetReviewsAsync();    // 0.4 s
    }

    static async Task TogetherAsync()
    {
        var stockTask = GetStockAsync();
        var priceTask = GetPriceAsync();
        var reviewsTask = GetReviewsAsync();
        await Task.WhenAll(stockTask, priceTask, reviewsTask);

        var stock = await stockTask;
        var price = await priceTask;
        var reviews = await reviewsTask;
    }

    static async Task<int> GetStockAsync() { await Task.Delay(300); return 7; }
    static async Task<int> GetPriceAsync() { await Task.Delay(500); return 5; }
    static async Task<int> GetReviewsAsync() { await Task.Delay(400); return 12; }
}
```

```text
One after another: 1.2 s
Together:          0.5 s
```

Now it takes as long as the slowest call, which is the price.

### What happens inside

1. The three calls start the work. We learned in lesson 2 that the **call** starts it.
2. `Task.WhenAll` starts nothing. It gives us one task, which is finished when all three are finished.
3. The three lines at the end don't wait any more. They only take the results out.

### Started first, step by step

Now `A` starts `B` and `C` before it awaits: `await Task.WhenAll(B(), C());`

1. `A` calls `B`. `B` starts its I/O operation, pauses, and gives back a task.
2. `A` doesn't await yet, so it goes on and calls `C`.
3. `C` starts its I/O operation, pauses, and gives back a task.
4. **Now** `A` awaits both tasks. `A` pauses, and the thread is free.
5. Both operations run during the same time.
6. When both are finished, `A` continues.

### When not to do this

- **The second call needs the result of the first.** Then you must wait.
- **The calls use the same `DbContext`.** That fails, see [lesson 8](#8-dbcontext-one-query-at-a-time).
- **There are many calls.** Three are fine. A thousand can break the other side, see [lesson 14](#14-limited-concurrency-not-too-many-at-once).

### Two words that are often mixed up

- **Concurrent:** several operations are in progress in the same period. Our three calls are concurrent, although hardly any thread is busy.
- **Parallel:** several threads run code at the very same moment.

### The definition

**`Task.WhenAll` returns a task that is finished when all the given tasks are finished.**

### Remember

- `await` directly at each call: one after another.
- Start first, then `await Task.WhenAll`: together.

### Check your understanding

**Check yourself 10.** What is different here, and how long does it take? `await Task.WhenAll(GetStockAsync(), GetPriceAsync());`

**Check yourself 11.** First you load the customer, and then the orders of this customer by ID. Can you use `Task.WhenAll`?

[Answers](#answers-to-lesson-6)

## 7. Exceptions: when a call fails

A single call is easy. `await` throws the exception, and you catch it as always:

```csharp
class ProductPage
{
    async Task ShowAsync()
    {
        try
        {
            var price = await GetPriceAsync();
        }
        catch (HttpRequestException)
        {
            // show the page without a shipping price
        }
    }
}
```

But what if we wait for three calls, and two of them fail?

### Experiment 5: two errors and one success

**Objective.** See what `Task.WhenAll` does after an error.

```csharp
class Program
{
    static async Task Main()
    {
        var all = Task.WhenAll(
            CallAsync("Stock", 100, works: false),
            CallAsync("Price", 200, works: false),
            CallAsync("Reviews", 300, works: true));
        try
        {
            await all;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Caught: {ex.Message}");
            var count = all.Exception!.InnerExceptions.Count;
            Console.WriteLine($"All errors: {count}");
        }
    }

    static async Task CallAsync(string name, int time, bool works)
    {
        await Task.Delay(time);
        if (!works) throw new Exception($"{name} failed");
        Console.WriteLine($"{name} finished");
    }
}
```

"Stock" fails after 0.1 seconds, "Price" fails after 0.2 seconds, and "Reviews" works, after 0.3 seconds.

**Predict.** Is "Reviews finished" printed? And how many errors do we catch?

**Observe.**

```text
Reviews finished
Caught: Stock failed
All errors: 2
```

**Explain.** There are two surprises.

First, "Reviews" finished, although "Stock" had failed long before. `Task.WhenAll` **doesn't stop the others**. It doesn't return early either. It waits until all of them have ended, and only then throws.

Second, we caught one error, but there were two. `await` throws only one of them. The task has them all. That's why we kept it in the variable `all`.

**Apply.** If you log only the exception that you caught, you lose the others. Keep the task, and log `all.Exception`.

### When one part may fail

A product page without reviews is still useful. So handle the error inside the call that may fail:

```csharp
class ProductPage
{
    async Task<int> GetReviewsOrZeroAsync()
    {
        try { return await GetReviewsAsync(); }
        catch (HttpRequestException) { return 0; }
    }
}
```

Now `Task.WhenAll` doesn't see this error, and the page is shown.

### Stop the others at the first error

Sometimes the other results are worthless after one error. Then give all calls the same token, and let the failing call cancel it:

```csharp
class Program
{
    static CancellationTokenSource stopAll = new();

    static async Task Main()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            await Task.WhenAll(
                CallAsync("Reviews", 5000, works: true),
                CallAsync("Stock", 100, works: false));
        }
        catch (Exception e)
        {
            var seconds = clock.Elapsed.TotalSeconds;
            Console.WriteLine($"{e.Message} after {seconds:0.0} s");
        }
    }

    static async Task CallAsync(string name, int time, bool works)
    {
        try
        {
            await Task.Delay(time, stopAll.Token);
            if (!works) throw new Exception($"{name} failed");
        }
        catch
        {
            stopAll.Cancel();                  // tell the others
            throw;
        }
    }
}
```

We started "Reviews", which needs 5 seconds, and "Stock", which fails after 0.1 seconds:

```text
Stock failed after 0.1 s
```

You may also meet `Task.WhenAny`. It's finished when the **first** task is finished. It doesn't stop the others either.

### Remember

- `await` throws one exception. The task of `WhenAll` holds all of them.
- One failure doesn't stop the other calls, unless you cancel them yourself.

### Check your understanding

**Check yourself 12.** The stock call fails after 0.1 seconds. The price call needs 30 seconds. When does the customer see the error page?

**Check yourself 13.** Where is the exception between the moment when the call fails and the moment when you `await` the task?

[Answers](#answers-to-lesson-7)

## 8. DbContext: one query at a time

We learned to start calls together. So why not do the same with two database queries?

```csharp
public class OrderReport
{
    public static async Task BothAsync(ShopDb db)
    {
        var count = db.Orders.CountAsync();
        var total = db.Orders.SumAsync(o => o.Total);   // the same db object
        await Task.WhenAll(count, total);
    }
```

### The problem

We tried it 100 times against a real SQL Server. 98 of the tries failed:

```text
A second operation was started on this context instance before a previous
operation completed.
```

The first query was still running when the second one started, on the same `DbContext`. Entity Framework Core [doesn't support that](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues).

And look at the other two tries. They worked, because the first query happened to be finished in time. That's why this error can hide: it may pass every test, and appear only in production.

### Why?

A `DbContext` is made for one piece of work at a time. It has one connection, and a list of the objects that it has loaded. Two queries at once would disturb each other.

### The solution

Usually, simply wait for each query:

```csharp
class OrderReport
{
    async Task ShowAsync(ShopDb db)
    {
        var count = await db.Orders.CountAsync();
        var total = await db.Orders.SumAsync(o => o.Total);
    }
}
```

This is the normal way. If the queries are slow, and only then, give each its own `DbContext`:

```csharp
public static async Task<(int, decimal)> BothSafelyAsync(
    IDbContextFactory<ShopDb> factory)
{
    await using var db1 = await factory.CreateDbContextAsync();
    await using var db2 = await factory.CreateDbContextAsync();

    var count = db1.Orders.CountAsync();
    var total = db2.Orders.SumAsync(o => o.Total);
    await Task.WhenAll(count, total);
    return (await count, await total);
}
```

The `factory` is an `IDbContextFactory<ShopDb>`. You register it with `AddDbContextFactory`.

The price: this page needs two database connections at the same moment. The number of connections is limited too. And the two queries don't share a transaction.

**Recommendation:** first ask whether one better query can bring both numbers.

### A trap: two services, one DbContext

This looks harmless:

```csharp
await Task.WhenAll(orders.CountAsync(), customers.CountAsync());
```

But `orders` and `customers` are two services of the same request. A `DbContext` is registered as **scoped** by default, which means one object for each request. So both services hold **the same** `DbContext`, and the error is back.

### Remember

- One `DbContext` can do one thing at a time.
- `await` each query before you start the next one.

### Check your understanding

**Check yourself 14.** Two different requests use the database at the same moment. Is that a problem?

[Answer](#answers-to-lesson-8)

## 9. Cancellation: the customer leaves

A customer opens a slow report, gets tired of waiting, and closes the browser. What does your server do?

### Experiment 6: a report for nobody

**Objective.** See whether the server stops when nobody waits any more.

The report has four parts, and each needs half a second. The customer leaves after 1.2 seconds.

```csharp
app.MapGet("/report", async () =>
{
    for (var part = 1; part <= 4; part++)
    {
        await Task.Delay(500);
        Console.WriteLine($"part {part} is ready");
    }
    return "report";
});
```

**Predict.** Which parts are printed?

**Observe.**

```text
part 1 is ready
part 2 is ready
part 3 is ready
part 4 is ready
```

**Explain.** The server finished the whole report, and nobody read it. ASP.NET Core noticed that the customer had left. But it can't stop your code from outside. It can only tell you.

### The solution

Add a parameter of the type `CancellationToken`, and pass it on:

```csharp
app.MapGet("/report-stop", async (CancellationToken stop) =>
{
    for (var part = 1; part <= 4; part++)
    {
        await Task.Delay(500, stop);
        Console.WriteLine($"part {part} is ready");
    }
    return "report";
});
```

```text
part 1 is ready
part 2 is ready
```

Now the work stops after part 2.

### What happens inside

1. ASP.NET Core sees the parameter and fills it with [`HttpContext.RequestAborted`](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding). It works in controllers too.
2. The customer leaves. ASP.NET Core changes the token to "cancelled".
3. `Task.Delay` watches the token. It ends early and throws an `OperationCanceledException`.
4. The exception ends our method, like any other exception.

Nothing is stopped by force. **A cancellation token is a request to stop.** If you don't pass it on, nobody hears it. So give it to every call that takes one: `ToListAsync(stop)`, `SendAsync(request, stop)`.

### When not to stop

Reading a report can stop at any time. But what about this?

1. Charge the card.
2. Save the order.

If the customer leaves between the two steps, the card is charged and there is no order. So from the moment when something important has started, **don't pass the token of the request any more**. Finish the work.

This helps when the customer leaves. It doesn't help when the server crashes between the two steps. And the payment call still needs a time limit, which is the next lesson.

### The definition

**A cancellation token tells running code that it should stop. The code decides whether and when it does.**

### Remember

- Add `CancellationToken` to your endpoints, and pass it all the way down.
- Stop reading work early. Finish important changes.

### Check your understanding

**Check yourself 15.** Your endpoint has a token, but you call `db.Orders.ToListAsync()` without it. The customer leaves. What happens to the query?

**Check yourself 16.** Your payment call was cancelled after 2 seconds. Was the card charged?

[Answers](#answers-to-lesson-9)

## 10. Timeouts: when nobody answers

In lesson 9, the customer stopped waiting. Now look at the other side: the shipping company doesn't answer. How long do **you** wait?

### The problem

`HttpClient` waits [100 seconds](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout) by default. No thread is blocked, because we use `await`. But each waiting request keeps its memory, its connection and perhaps a database connection. And no customer waits 100 seconds for a price.

### The solution: a limit for one call

```csharp
public class RateClient
{
    public static async Task<string> GetRateAsync(
        HttpClient http, CancellationToken stop)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(stop);
        limit.CancelAfter(TimeSpan.FromSeconds(2));
        return await http.GetStringAsync(
            "https://rates.example/today", limit.Token);
    }
}
```

A `CancellationTokenSource` is the object that can cancel a token. This one is **linked**: its token is cancelled when the customer leaves, **or** when two seconds are over. Whichever comes first.

### Go on without the answer

What does the customer see when the two seconds are over? Without a `catch`, an error. But the page is still useful without a price:

```csharp
public class PriceService
{
    public static async Task<string> GetPriceOrDefaultAsync(CancellationToken stop)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(stop);
        limit.CancelAfter(TimeSpan.FromSeconds(2));
        try
        {
            return await AskShippingCompanyAsync(limit.Token);
        }
        catch (OperationCanceledException) when (!stop.IsCancellationRequested)
        {
            return "Price not available";          // our limit, not the customer
        }
    }

    static Task<string> AskShippingCompanyAsync(CancellationToken stop) =>
        Supplier.AskAsync(5000, stop);
}
```

Look at `when`. The same exception comes in two cases: our limit is over, or the customer has left. If `stop` is cancelled, it was the customer. Then nobody needs an answer, and we let the exception pass.

We ran both cases, with a shipping company that needs 5 seconds:

```text
too slow:        Price not available
customer leaves: TaskCanceledException
```

A `TaskCanceledException` is a kind of `OperationCanceledException`.

### A limit for the whole request

ASP.NET Core has [a middleware for this](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts). It does nothing until you set a limit:

```csharp
builder.Services.AddRequestTimeouts();
app.UseRequestTimeouts();
```

```csharp
app.MapGet("/slow", async (CancellationToken stop) =>
{
    await Task.Delay(5000, stop);
    return "done";
}).WithRequestTimeout(TimeSpan.FromSeconds(1));
```

After one second, the customer gets the status code 504. We ran a second version of this endpoint, which needed three seconds and **didn't use the token**. The customer waited all three seconds and got a normal answer. The middleware only cancels the token. It's the same rule as in lesson 9: a request to stop, and not a stop by force.

The timeout doesn't work while a debugger is attached. So test it without one.

### After a timeout, you don't know what happened

You ask the bank to charge a card, and stop waiting after two seconds. Was the card charged? Maybe the bank never got your request. Or it charged the card, and only the answer was slow. **You can't know.** If you simply try again, the customer may pay twice.

So a payment call needs a key that the bank recognises. If it sees the same key again, it doesn't charge again. This is called an **idempotency key**.

<!-- pending cross-reference: idempotency and retries, System Design -->

### Remember

- Every call to another system needs a time limit that you chose yourself.
- A timeout means "I stopped waiting". It doesn't mean "it didn't happen".

### Check your understanding

**Check yourself 17.** The page has a limit of 3 seconds. It calls two services one after another, each with a limit of 2 seconds. What can happen?

[Answer](#answers-to-lesson-10)

## 11. Fire and forget: work that gets lost

After an order, the shop sends a mail. The customer shouldn't wait for the mail server. So why not start the mail, and answer at once?

### The problem

There are two tempting ways. The first is `async void`:

```csharp
public static partial class OrderMail
{
    public static async void SendMail()
    {
        await Task.Delay(100);
        throw new InvalidOperationException("The mail server is down");
    }
}
```

```csharp
app.MapPost("/order-void", () =>
{
    OrderMail.SendMail();
    return "Thank you";
});
```

The second returns a task, and throws it away. The `_ =` means "I don't need this result":

```csharp
public static partial class OrderMail
{
    public static async Task SendMailAsync()
    {
        await Task.Delay(100);
        throw new InvalidOperationException("The mail server is down");
    }
}
```

```csharp
app.MapPost("/order-forget", () =>
{
    _ = OrderMail.SendMailAsync();
    return "Thank you";
});
```

### Experiment 7: the mail server is down

**Objective.** See where the error goes when nobody waits for it.

In both versions, sending the mail fails after 0.1 seconds.

**Predict.** The customer has already got the answer "Thank you". What happens to the server?

**Observe.** The version with the forgotten task prints nothing. No error, no log. The version with `async void` prints this:

```text
Unhandled exception. System.InvalidOperationException: The mail server is down
   at OrderMail.SendMail()
   at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_1(Object state)
   ...
```

**The whole server process ended.** All other customers lost their requests too.

**Explain.** An exception is normally stored in the task (lesson 7). With `_ =`, it is stored there, and nobody looks. So the mail is lost in silence.

An `async void` method has no task. There is no place for the exception, so it's thrown on a thread of the pool. No `try` of yours surrounds it there. And an exception that nobody catches on a pool thread [ends the process](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool#exceptions-in-thread-pool-threads).

**Apply.** Never write `async void` in ASP.NET Core. It exists for event handlers, such as a button click in a desktop application.

### Another trap: the request is over

What if the forgotten work uses the database?

```csharp
public static class OrderLog
{
    public static async Task WriteLogAsync(ShopDb db)
    {
        await Task.Delay(500);                  // the request is over by now
        var count = await db.Orders.CountAsync();
        Console.WriteLine($"{count} orders");
    }
}
```

ASP.NET Core cleans up the `DbContext` when the request ends. But our work is still running, and now it uses an object that is already closed. Normally you would see nothing. For this test, we caught the error and printed it:

```text
ObjectDisposedException: Cannot access a disposed context instance.
```

The same is true for `HttpContext`. It's [only valid while the request is active](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices).

### The simplest solution

Wait for it:

```csharp
app.MapPost("/order-await", async () =>
{
    await OrderMail.SendMailAsync();
    return "Thank you";
});
```

Now the error is visible. In our run, the customer got the status code 500. But is that what we want? The order is fine, and only the mail failed. And the customer waits for the mail server again. So we need something better, in the next lesson.

### Remember

- `async void`: an error can end the process.
- `_ = SomethingAsync()`: an error disappears.
- Every task needs somebody who waits for it.

### Check your understanding

**Check yourself 18.** A colleague puts `try` and `catch` around the call `SendMail();`, which is `async void`. Does that help?

[Answer](#answers-to-lesson-11)

## 12. Background services: work for later

The customer should get an answer at once. The mail should be sent a moment later. And errors must be seen. How do we get all three?

### The idea

Write the work on a list. One worker takes the jobs from the list and does them, one after another.

### The solution

The list is a `Channel`: a queue in memory. The worker is a `BackgroundService`, a class that ASP.NET Core starts together with the application.

```csharp
builder.Services.AddSingleton(Channel.CreateBounded<int>(100));
builder.Services.AddHostedService<MailWorker>();
```

The endpoint only writes the order number into the queue:

```csharp
app.MapPost("/order/{id}", async (int id, Channel<int> queue) =>
{
    // save the order here
    await queue.Writer.WriteAsync(id);     // no token: finish this
    return Results.Accepted();
});
```

We don't pass the token of the request to `WriteAsync`. The order is saved, so the mail must be queued, even if the customer leaves now (lesson 9).

`Accepted` is the status code 202. It means: "I have taken your job, but it isn't finished."

The worker reads from the queue:

```csharp
public class MailWorker(Channel<int> queue) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        await foreach (var orderId in queue.Reader.ReadAllAsync(stop))
        {
            try
            {
                await Mail.SendAsync(orderId, stop);
                Console.WriteLine($"order {orderId}: mail sent");
            }
            catch (Exception ex) when (!stop.IsCancellationRequested)
            {
                Console.WriteLine($"order {orderId}: {ex.Message}");
            }
        }
    }
}
```

We sent three orders. The mail for order 2 fails:

```text
order 1: mail sent
order 2: The mail server is down
order 3: mail sent
```

### What happens inside

1. `await foreach` waits for the next number. While the queue is empty, no thread is held.
2. The worker sends one mail and waits for it. So this task isn't forgotten.
3. If a mail fails, the `catch` inside the loop reports it, and the worker goes on with the next one.
4. When the application stops, the token `stop` is cancelled, and the loop ends.

Why is the `try` **inside** the loop? If an exception leaves `ExecuteAsync`, [the whole application stops by default](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling).

The queue has room for 100 jobs. If it's full, `WriteAsync` waits. That's good: the queue can't grow until the memory is full.

### If the worker needs a DbContext

The worker lives as long as the application, but a `DbContext` should live only for one job. So create a **scope** for each job. The class gets an `IServiceScopeFactory` in its constructor:

```csharp
class MailJob(IServiceScopeFactory scopes)
{
    async Task RunAsync()
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
    }
}
```

More about scopes is in the guide about [dependency injection](dependency-injection.md#6-scopes-one-set-of-objects-for-each-request).

### The limit of this solution

The queue is in memory. If the server restarts, **the jobs in it are lost**. For a mail, that may be acceptable. For a payment, it isn't.

Then the job must be stored outside of the process: in a database table or in a message queue such as Amazon SQS.

### Remember

- The endpoint writes the job down, and the worker does it.
- A queue in memory doesn't survive a restart.

### Check your understanding

**Check yourself 19.** The endpoint has answered 202. Ten seconds later, the server is restarted for a new version. Was the mail sent?

[Answer](#answers-to-lesson-12)

## 13. Race conditions: one helmet left

There is one helmet left. Three customers press "Buy" at the same moment.

```csharp
public class Shelf                             // a singleton
{
    private int _helmets = 1;                  // one helmet left

    public async Task<string> BuyAsync()
    {
        if (_helmets == 0) return "Sold out";  // 1. look
        await Task.Delay(100);                 // 2. charge the card
        _helmets--;                            // 3. take it
        return $"Sold. Helmets left: {_helmets}";
    }
}
```

The class is registered as a singleton, so all requests share it.

### Experiment 8: three customers, one helmet

**Objective.** See what other requests can do during an `await`.

**Predict.** Line 1 checks whether a helmet is left. How many customers can buy it?

**Observe.**

```text
Sold. Helmets left: -1
Sold. Helmets left: 0
Sold. Helmets left: -2
```

**Explain.** All three customers got a helmet, and we had only one.

1. Customer A looks: one helmet is left. Good. A pays, and the method pauses at `await`.
2. Now the thread is free for other requests. Customers B and C look. There is **still** one helmet, because A hasn't taken it yet.
3. All three finish paying, and all three take the helmet.

This is called a **race condition**: the result depends on who is faster.

There is a second error in the output. Three helmets were taken, so somebody should see -2. Nobody does. `_helmets--` looks like one step, but it's three: read, subtract, write. Two threads did it at the same moment, and one change was lost. We ran the test six more times. All three customers got a helmet every time, but this second error didn't come back. Such errors are rare, and that makes them hard to find.

**Apply.** During an `await`, the world changes. What you checked before it may be wrong after it.

### Why not use lock?

`lock` lets only one thread in at a time. But the compiler doesn't allow an `await` inside:

```text
error CS1996: Cannot await in the body of a lock statement
```

There's a good reason. A `lock` belongs to a thread, and after an `await`, another thread may continue.

### The solution

`SemaphoreSlim` is a door that you can wait for with `await`. `new SemaphoreSlim(1, 1)` means: one at a time.

```csharp
public class SafeShelf
{
    private readonly SemaphoreSlim _door = new(1, 1);
    private int _helmets = 1;

    public async Task<string> BuyAsync()
    {
        await _door.WaitAsync();
        try
        {
            if (_helmets == 0) return "Sold out";
            await Task.Delay(100);
            _helmets--;
            return $"Sold. Helmets left: {_helmets}";
        }
        finally
        {
            _door.Release();
        }
    }
}
```

```text
Sold out
Sold out
Sold. Helmets left: 0
```

The `finally` is important. If an exception skips `Release`, the door stays closed, and all later customers wait forever.

### The limit of this solution

The door is in the memory of **one** server. If your shop runs on two, each has its own door and its own number. Then both can sell the last helmet.

So the real stock belongs in the database, and the database must decide:

```sql
UPDATE Products SET Stock = Stock - 1 WHERE Id = 7 AND Stock > 0;
```

This checks and changes in one step. If no row was changed, the helmet is sold out.

### Which tool for which data?

| You share | Use |
| --- | --- |
| One number that you only count | `Interlocked.Increment(ref count)` |
| A dictionary | `ConcurrentDictionary` |
| Several steps without `await` | `lock` |
| Several steps with `await` | `SemaphoreSlim` |
| Data that several servers use | The database |

### Remember

- `await` inside "check, then change" opens a gap for others.
- `SemaphoreSlim` protects one process. The database protects all servers.

### Check your understanding

**Check yourself 20.** `BuyAsync` has no `await` at all, only the check and `_helmets--`. Is it safe now?

**Check yourself 21.** Why is it a bad idea to have one `SemaphoreSlim(1, 1)` for all products?

[Answers](#answers-to-lesson-13)

## 14. Limited concurrency: not too many at once

At night, the shop prints 200 shipping labels. Each label is a call to the shipping company. We know `Task.WhenAll`, so we start all of them:

```csharp
class LabelPrinter
{
    async Task PrintAllAsync(List<int> orders)
    {
        await Task.WhenAll(orders.Select(id => PrintLabelAsync(id)));
    }
}
```

### The problem

Now the shipping company gets 200 calls at the same moment. Perhaps it allows only 20. Then it refuses the others, usually with the status code 429, "too many requests". Or it becomes slow for everybody.

### The solution

```csharp
class Program
{
    static int now, most;                         // calls in progress, and the peak
    static object gate = new();

    static async Task Main()
    {
        var orders = Enumerable.Range(1, 200).ToList();
        await PrintLabelAsync(0);                 // a first run, to warm up

        most = 0;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        await Task.WhenAll(orders.Select(id => PrintLabelAsync(id)));
        Report("All at once:  ", clock);

        most = 0;
        clock.Restart();
        await Parallel.ForEachAsync(
            orders,
            new ParallelOptions { MaxDegreeOfParallelism = 10 },
            async (id, stop) => await PrintLabelAsync(id, stop));
        Report("Ten at a time:", clock);
    }

    static async Task PrintLabelAsync(int id, CancellationToken stop = default)
    {
        lock (gate) most = Math.Max(most, ++now);
        await Task.Delay(100, stop);              // the shipping company
        lock (gate) now--;
    }

    static void Report(string name, System.Diagnostics.Stopwatch clock)
    {
        var time = clock.Elapsed.TotalSeconds;
        Console.WriteLine(
            $"{name} {time:0.0} s, at most {most} calls at the same time");
    }
}
```

```text
All at once:   0.1 s, at most 200 calls at the same time
Ten at a time: 2.1 s, at most 10 calls at the same time
```

`Parallel.ForEachAsync` starts ten calls. When one is finished, it starts the next. So there are never more than ten at the same time.

Each simulated call needs 0.1 seconds. 200 labels, ten at a time, make 20 rounds, so about two seconds.

### Be careful with two things

- **Always set `MaxDegreeOfParallelism`.** Without it, `Parallel.ForEachAsync` uses the [number of processors](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync). That number says nothing about what the other service can take.
- **An error stops the rest.** No new calls are started, and the `stop` token is cancelled. That's different from `Task.WhenAll`. If the others should go on, catch the error inside.

### One limit for all requests

`Parallel.ForEachAsync` limits one loop. But the product page is opened by 300 customers at once, and each request makes its own call. So we need one limit that all requests share. We know the tool from lesson 13. This time, the door lets 20 in:

```csharp
public class ShippingClient                      // a singleton
{
    private readonly SemaphoreSlim _places = new(20, 20);

    public async Task<string?> GetPriceAsync(CancellationToken stop)
    {
        var free = await _places.WaitAsync(TimeSpan.FromSeconds(1), stop);
        if (!free) return null;                  // too many: refuse
        try
        {
            return await Supplier.AskAsync(stop);
        }
        finally
        {
            _places.Release();
        }
    }
}
```

We called it 300 times at once. Each call needs 0.4 seconds:

```text
served 60, refused 240, at most 20 calls at the same time
```

Caller number 21 waits for a free place, but for one second at most. After that, the answer is `null`, and the page is shown without a price. A quick "no" is better than an endless queue. This limit counts for one server. With three servers, it's up to 60 calls.

### Remember

- `Task.WhenAll` is for a few calls. `Parallel.ForEachAsync` is for many.
- The limit counts for this loop only. Two servers with ten calls each make twenty.

### Check your understanding

**Check yourself 22.** Your product page makes 5 calls with `Task.WhenAll`. That's a small number. 300 customers open the page at the same moment. How many calls does the other service get?

[Answer](#answers-to-lesson-14)

## 15. CPU-bound work: a busy processor

So far, our code was waiting for somebody else. But some work is real calculation: making an image smaller, creating a PDF, encrypting a file. Does async help here?

### The problem

```csharp
app.MapGet("/cpu", () => Work());
app.MapGet("/cpu-run", async () => await Task.Run(() => Work()));
```

`Work` calculates and never waits. The second version puts it into `Task.Run`, which gives the work to a thread of the pool. The idea: "Then my request thread is free."

### Experiment 9: 100 requests that calculate

**Objective.** See whether `Task.Run` helps a busy server.

**Predict.** Which version serves 100 customers faster, on a computer with 8 processors?

**Observe.**

| Version | Fastest | Middle | Slowest | Threads | `/ping` |
| --- | --- | --- | --- | --- | --- |
| `/cpu` | 0.6 s | 1.4 s | 1.5 s | 9 | 1.1 s |
| `/cpu-run` | 1.5 s | 1.5 s | 1.5 s | 9 | 1.2 s |

**Explain.** There is no real difference. The slowest customer waits 1.5 seconds in both. 100 calculations need the same time on 8 processors, whichever thread runs them.

`Task.Run` takes a thread of the pool, to make a thread of the **same** pool free. Nothing is won. Microsoft [advises against it](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices): don't call `Task.Run` and await it immediately in ASP.NET Core.

**Apply.** `await` helps when the thread has nothing to do. Here it has a lot to do.

### What does help?

- **Do less:** keep the result and use it again.
- **Do it later:** put it into a queue, as in lesson 12, and limit how many run at once.
- **Do it elsewhere:** on a separate server, so that the shop stays fast.
- **Use more processors.** For real calculation, a bigger server is the right answer.

### When is Task.Run right?

- In a desktop application. It keeps the calculation away from the thread that draws the window.
- In a web application, sometimes, to let two long calculations of **one** request run in parallel. It makes that request faster and takes processors from the others.

### Remember

| The thread | Name | What helps |
| --- | --- | --- |
| Waits for an answer | I/O-bound work | `await` |
| Calculates | CPU-bound work | Less work, or more processors |

### Check your understanding

**Check yourself 23.** An old library has only a blocking method, `Load()`. A colleague writes `await Task.Run(() => library.Load())` in an endpoint. Is a thread still blocked?

[Answer](#answers-to-lesson-15)

## 16. Async streams: lists piece by piece

An export returns many orders. Reading them takes a while.

### The problem

Usually we collect everything first and then send it. The customer sees nothing until the last order is there. And all orders are in memory at the same time.

### The solution

Send each order as soon as it's there. The type for this is `IAsyncEnumerable<T>`: a list whose elements arrive one after another.

```csharp
app.MapGet("/list", async () =>
{
    var orders = new List<int>();
    await foreach (var order in ReadOrdersAsync())
        orders.Add(order);
    return orders;
});

app.MapGet("/stream", () => ReadOrdersAsync());

async IAsyncEnumerable<int> ReadOrdersAsync()
{
    for (var order = 1; order <= 5; order++)
    {
        await Task.Delay(400);         // the next order is on its way
        yield return order;
    }
}
```

`yield return` gives one order to the reader, and then the method continues. Each order needs 0.4 seconds here:

```text
/list    first order after 2.0 s   last after 2.1 s
/stream  first order after 0.4 s   last after 2.1 s
```

Both need the same time in total. But with `/stream`, the first order arrives much earlier.

### What happens inside

1. ASP.NET Core asks for the next order and waits for it with `await`.
2. It writes the order into the response.
3. It asks for the next one, until there are no more.

With Entity Framework Core, you get such a list from `db.Orders.AsNoTracking().AsAsyncEnumerable()`. Without `AsNoTracking`, the `DbContext` [remembers every order](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying) that it has loaded, and the memory grows after all.

### The price

- The status code 200 is already sent with the first order. If order 500 fails, you can't change it to 500 any more. The customer gets a broken answer.
- The database connection stays open until the slowest customer has read everything.
- In controllers, it works with the standard JSON formatter. [Newtonsoft.Json and XML collect everything first](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types).

**Recommendation:** for normal pages, use paging: 50 orders at a time. Streaming is for exports.

### Remember

- `Task<List<T>>`: everything at the end.
- `IAsyncEnumerable<T>`: one after another, while they arrive.

### Check your understanding

**Check yourself 24.** Does streaming make the whole export faster?

[Answer](#answers-to-lesson-16)

## 17. The state machine: how await works inside

A method stops in the middle, and continues later on another thread. A normal method can't do that. So how does it work?

### The idea

The compiler cuts the method into pieces at each `await`. It also writes down two things in an object: **which piece comes next**, and **the local variables**. This object is called a **state machine**.

### Let's build one

This is `GetPriceAsync` from lesson 2, written by hand and made simpler:

```csharp
using System.Runtime.CompilerServices;

class Program
{
    static async Task Main()
    {
        var machine = new PriceMachine();
        machine.MoveNext();
        Console.WriteLine("The caller goes on");
        Console.WriteLine($"The price is {await machine.Result.Task}");
    }
}

class PriceMachine
{
    private int _state = 0;
    private TaskAwaiter _awaiter;
    public TaskCompletionSource<int> Result = new();

    public void MoveNext()
    {
        if (_state == 0)
        {
            Console.WriteLine("Ask the shipping company");
            _awaiter = Task.Delay(1000).GetAwaiter();
            _state = 1;                             // where to go on later
            if (!_awaiter.IsCompleted)
            {
                _awaiter.OnCompleted(MoveNext);     // "call me again"
                return;                             // the thread is free
            }
        }
        _awaiter.GetResult();                       // throws if it failed
        Console.WriteLine("The answer is here");
        Result.SetResult(5);
    }
}
```

```text
Ask the shipping company
The caller goes on
The answer is here
The price is 5
```

### What happens

1. `MoveNext` runs for the first time. The state is 0, so the first piece runs.
2. The delay isn't finished. We tell it: "Call `MoveNext` again when you are ready." Then we **return**. The thread is free. This is the whole secret of `await`.
3. The caller goes on.
4. One second later, a thread of the pool calls `MoveNext`. The state is 1, so the first piece is skipped.
5. The second piece runs, and puts the result into the task.

The piece after the `await` is called the **continuation**.

If the work is already finished, `IsCompleted` is true, and we simply go on. That's lesson 4.

### What does it cost?

A little memory and time for each method that really pauses. Next to a database call, you won't notice it.

**`ValueTask<T>`** can save that memory when a method usually finishes at once, for example because the value is in a cache. But it has a strict rule: [await it only once](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1). **Recommendation:** use `Task`, until a measurement shows that you need something else.

### New in .NET 11

In .NET 11, the runtime itself can pause and continue methods. This is called [Runtime Async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async). The compiler then doesn't create a state machine. For your own code, it's a preview feature that you switch on. You write `async` and `await` as before. We didn't run it.

### Remember

- `await` on unfinished work means: note where I am, and return.
- The rest of the method runs later, as a continuation.

### Check your understanding

**Check yourself 25.** Where is a local variable kept while the method is paused? Why can't it stay on the thread's stack?

[Answer](#answers-to-lesson-17)

## 18. Deadlock: each waits for the other

In lesson 5, we said that `.Result` can freeze an application forever, but not in ASP.NET Core. Interviewers like to ask why. Now we know enough to answer.

### The problem

In a desktop application, only one thread may change the window. A customer clicks a button:

```csharp
public class MainWindow
{
    static string Label = "";

    public static void ButtonClick()
    {
        Label = GetPriceAsync().Result;        // the window thread stands here
    }

    static async Task<string> GetPriceAsync()
    {
        await Task.Delay(1000);
        return "5 euros";                      // must run on the window thread
    }
}
```

The window freezes. It never comes back.

### What happens inside

1. The window thread runs `ButtonClick` and calls `GetPriceAsync`.
2. `GetPriceAsync` reaches its `await`. It notes: "Continue me on the **window thread**." Then it returns a task.
3. The window thread stands at `.Result`, and waits for this task.
4. One second later, the rest of `GetPriceAsync` should run on the window thread. But that thread is standing at `.Result`.

The thread waits for the task. The task waits for the thread. **This is a deadlock: two sides wait for each other, and neither can go on.**

The note in step 2 comes from the **synchronization context**. ASP.NET Core has none, so any thread of the pool can do step 4. That's why there is no deadlock of this kind there, only starvation.

### ConfigureAwait(false)

`await Task.Delay(1000).ConfigureAwait(false)` means: "I don't need to come back to that thread." Then a thread of the pool does step 4, and the task is finished.

We built a small context with one thread, which follows the same rule as a window, and ran both versions:

```text
Without                    finished after 3 seconds? False
With ConfigureAwait(false) finished after 3 seconds? True
```

But **every** `await` on the way needs it, also in the libraries that you call. One is forgotten, and the deadlock is back. So the real solution is the same as always: `await` instead of `.Result`.

**Recommendation:** use `ConfigureAwait(false)` in libraries that may also run in desktop applications. In the code of an ASP.NET Core application, you don't need it.

### Remember

- The deadlock needs two things: somebody who blocks, and a context with one thread.
- ASP.NET Core has no such context. Blocking is still harmful.

### Check your understanding

**Check yourself 26.** You move a class with `.Result` from ASP.NET Core into a desktop application. It worked for years. What can happen?

[Answer](#answers-to-lesson-18)

## 19. Problems from production

Here are five problems as you would meet them: first the sign, then the cause.

### Problem 1: slow pages, and a processor that does nothing

**What you see.** At noon, all pages become slow, even the health check. The processor is at 10%. After a restart it's fine for a while.

**What happens.** Some code blocks threads: `.Result`, `.Wait()`, `Thread.Sleep` or a database call without `Async`. With few users, nobody notices. With many, the pool has no free threads (lesson 5).

**How to confirm it.** Look at the threads of the running process:

```text
dotnet-counters monitor -n Shop
dotnet-stack report -n Shop
```

The first tool shows `dotnet.thread_pool.thread.count` and `dotnet.thread_pool.queue.length`. If the thread count grows slowly and steadily while the processor is far from busy, it's starvation. The second shows where the threads stand. Look for many that stand at the same line. Microsoft has [a step-by-step example](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation).

**The fix.** Make this path async, from the endpoint down to the call.

**The price.** Many methods may have to change. If you need time, raise the minimum number of threads with `ThreadPool.SetMinThreads`. That hides the problem, and costs memory. It doesn't solve it.

### Problem 2: "A second operation was started on this context"

**What you see.** This error comes sometimes, and never on your own computer.

**What happens.** Two queries use one `DbContext` at the same time: a `Task.WhenAll`, a forgotten `await`, or a `DbContext` inside a singleton (lesson 8).

**How to confirm it.** Read the stack trace, and look for a query without `await` near it. The compiler warns about many forgotten ones with `CS4014`.

**The fix.** Await each query, or give each its own `DbContext`.

**The price.** Queries one after another take longer. Several contexts need several connections.

### Problem 3: the server restarts, and no request has failed

**What you see.** The process ends from time to time. The customer's request was a success.

**What happens.** An `async void` method threw an exception (lesson 11). It can be hidden, for example in a lambda: a method that expects an `Action` gets `async () => ...`. That's `async void` too.

There is a second cause: an exception left `ExecuteAsync` of a `BackgroundService` (lesson 12).

**How to confirm it.** Look for "Unhandled exception" in the output of the process, not in the log of the requests. Search the code for `async void`.

**The fix.** Return `Task`, and await it. In a `BackgroundService`, catch errors inside the loop.

**The price.** The caller must become async too.

### Problem 4: some mails were never sent

**What you see.** Customers miss mails, mostly on days with a new version. There is no error.

**What happens.** Either a task was started and forgotten, or the jobs were in a queue in memory when the server restarted (lessons 11 and 12).

**How to confirm it.** Compare the times of the missing mails with the restarts. Search for `_ =` and for calls without `await`.

**The fix.** Store the job in a database table or a message queue before you answer the customer.

**The price.** One more thing to run. And a job may now be done twice, so the worker must recognise repeated jobs.

### Problem 5: one slow service makes everything slow

**What you see.** The shipping company has a problem. Now your whole shop has one, although all code is async.

**What happens.** Nobody set a time limit. Each request waits up to 100 seconds. No thread is blocked, but thousands of waiting requests hold memory and connections (lesson 10).

**How to confirm it.** The number of threads is normal, but the number of active requests grows. The duration of the calls to this one service grows too.

**The fix.** A short time limit for each call, a limit for the number of calls, and a page that works without the shipping price.

**The price.** Some customers don't see a price, although it would have come after four seconds.

### From the sign to the cause

| What you see | Look first for |
| --- | --- |
| Slow, processor idle, threads grow | Blocked threads |
| Slow, processor idle, threads normal | A slow service without a time limit |
| Slow, processor at 100% | Real calculation (lesson 15) |
| "A second operation was started" | One `DbContext`, two queries |
| The process ends | `async void`, or an exception in a `BackgroundService` |
| Work is missing, no error | A forgotten task, or a queue in memory |
| Wrong numbers under load | A race around an `await` (lesson 13) |

## 20. Decisions about design

The lessons were about code. In a senior or architect interview, the questions are bigger. These are recommendations, so think about when you would decide differently.

### Should everything be async?

Everything that **waits** should be. For new web applications that's easy, because ASP.NET Core, Entity Framework Core and `HttpClient` all support it.

Code that only calculates should stay synchronous. An `Async` in the name would promise something that isn't true.

An internal tool with ten users gains nothing visible. Still, writing it async from the start is cheap, and changing it later is expensive.

### How do you bring async into an old application?

Don't change everything at once. Measure first, and find the endpoints with many requests and long waiting times. Change one of them **completely**, from the endpoint down to the database. Half a change is the worst state: an async method that somebody blocks with `.Result`.

Where a library offers only blocking methods, accept it. Limit how many such calls can run at once, and look for another library.

### Together or one after another?

Calling five services together makes a page faster. It also sends five calls at the same moment, and any of them can fail. So decide for each: is the page still useful without this part? If yes, give it a short limit and a default. If no, the page fails with it.

If a page needs very many services, the problem isn't async. Then ask whether the services are cut in the right way.

### Now, or later?

| The customer needs the result | The work must not get lost | A good choice |
| --- | --- | --- |
| Now | Yes or no | `await` in the request |
| Later | No | A queue in memory and a `BackgroundService` |
| Later | Yes | A database table or a message queue, and a worker |

"Later" makes the system harder to understand. The customer needs a way to see the state, and errors appear when nobody is looking. Choose it only for a reason.

### Async removes a brake

When threads were blocked, the thread pool was a limit, although a bad one. Async takes it away. Now 5,000 requests can wait at once, and all of them want the same database.

So **decide on limits yourself**: how many requests you accept, how many calls go out, how long each may take. It's better to refuse some requests quickly than to serve all of them too late.

### Rules for a team

- No `.Result`, no `.Wait()`, no `async void`.
- Every async method that waits has a `CancellationToken`, and passes it on, until an important change has begun.
- Every call to another system has a time limit.
- The compiler warning `CS4014`, a forgotten `await`, is treated as an error.
- Load tests run before a release, because these problems don't appear with one user.

## 21. Preparing for the interview

This chapter helps you to **say** what you now understand. Answer aloud first. Then compare with the points.

### What separates the levels

The question: **"Why do we use async in a web application?"**

- **A basic answer** says that it makes things faster. That's wrong for a single request.
- **A senior answer** says that a waiting request doesn't hold a thread, so few threads can serve many requests. It names starvation, and says that async doesn't help with calculation.
- **A staff answer** adds what follows for the system: async removes a natural limit, so time limits and shared limits are needed, and all teams should follow the same rules.
- **A principal answer** also decides: is the change worth its cost, where do we start, and when do we stop?

### Say it in one minute

Practise these six until they come easily. The points are an outline, so use your own words. Here is how such an answer can sound:

> "A web server has a limited number of threads. If each request keeps one while it waits for the database, we run out of them, and all pages get slow although the processor is idle. With `await`, the thread goes back to the pool while we wait. The request isn't faster, but the server can take many more. The price is that nothing slows us down any more, so we need our own limits."

It names the problem, the mechanism, the failure and the price. Try the same order for the others.

**What happens at `await`?**

- The method runs on the caller's thread until an operation that isn't finished.
- It saves its position and its variables, and returns a task to the caller.
- The thread goes back to the pool. Nobody waits.
- When the operation finishes, a pool thread runs the rest.
- If the operation was already finished, the method just goes on.
- The price is small: some memory for each paused method. The danger is somebody who blocks the task.

**What is thread pool starvation?**

- All pool threads are blocked, often by `.Result` or synchronous I/O.
- The pool adds threads only slowly, so new requests wait in a queue.
- The signs: slow answers, an idle processor, and a slowly growing number of threads.
- The fix is async all the way. More minimum threads only win time.

**Why does `.Result` freeze a desktop application, and not ASP.NET Core?**

- The rest of the async method must run on the window thread.
- That thread is standing at `.Result`. Each waits for the other.
- ASP.NET Core has no synchronization context, so any pool thread can continue.
- `ConfigureAwait(false)` avoids it only if every `await` on the way has it.

**What is a race condition around `await`?**

- You check something, wait, and then change it. Other requests run in between.
- The failure: the last item is sold twice.
- In one process, `SemaphoreSlim` closes the gap. With several servers, one atomic update in the database does.
- The price of a door: others wait. So keep it small, for example one for each product.

**How does cancellation work?**

- A token is a request to stop, and it works only if the code watches it.
- ASP.NET Core cancels the token of the request when the customer leaves.
- You pass it down to the database and to HTTP calls.
- After an important change has begun, you don't pass it on.

**How do you do work after the response?**

- Not with `async void` or a forgotten task: errors end the process or disappear.
- A queue and a `BackgroundService`, with a scope for each job.
- If the work must survive a restart, store it outside of the process.

### Questions to practise

**1. Is a task a thread?** *They want to see whether you know who waits.*

- No. A task represents an operation, and holds its state and result.
- During I/O, no thread waits at all.
- `Task.Run` does use a thread, from the pool.
- **Follow-up: which thread continues after `await`?** In ASP.NET Core, any thread of the pool, because there is no synchronization context.
- See [lesson 3](#3-task-a-result-that-comes-later).

**2. Why is `.Result` dangerous in ASP.NET Core, if it can't cause the classic deadlock?** *They test whether you know a rule, or its reason.*

- It holds one thread, and a second one is needed to finish the task.
- Under load, all threads wait, and nobody can finish anything.
- It hurts all pages, not only the one with the mistake.
- **Follow-up: is it ever fine?** On a task that is surely finished, it doesn't block. `await` is still the better habit: `.Result` wraps errors in an `AggregateException`.
- See [lesson 5](#5-blocking-calls-why-result-hurts).

**3. Two of three calls in `Task.WhenAll` fail. What happens?** *They test exact knowledge of errors.*

- `WhenAll` waits for all three. The third isn't stopped.
- `await` throws one exception. All of them are in the `Exception` of the task.
- **Follow-up: how do you stop the others early?** Give all calls the token of one `CancellationTokenSource`. The failing call catches its own error, cancels the source, and throws again.
- See [lesson 7](#7-exceptions-when-a-call-fails).

**4. Can I speed up a page by running its database queries together?** *They look for the limit of one `DbContext`, and for judgment.*

- Not on one `DbContext`. It supports one operation at a time.
- With a factory, each query gets its own, and its own connection.
- First ask whether one better query is enough.
- **Follow-up: what does it cost under load?** Two or three connections for each request. The connection pool can run empty, and the page becomes slower than before.
- See [lesson 8](#8-dbcontext-one-query-at-a-time).

**5. Does `Task.Run` help in a controller?** *They test the difference between waiting and calculating.*

- For I/O, no: use the async method.
- For calculation, it only moves the work to another thread of the same pool.
- **Follow-up: and with an old library that blocks?** A pool thread is still blocked. Limit such calls.
- See [lesson 15](#15-cpu-bound-work-a-busy-processor).

**6. How do you protect shared data if you need `await` in the middle?** *They look for race conditions and for more than one server.*

- `lock` doesn't allow `await` inside. `SemaphoreSlim` with `WaitAsync` does.
- `Release` belongs in `finally`.
- **Follow-up: you have three servers now.** The semaphore protects one process. Use one atomic update in the database.
- See [lesson 13](#13-race-conditions-one-helmet-left).

### Scenarios

**1. The slow noon.** *Senior.* Your API answers in 100 ms in the morning, and in 15 seconds at noon. The processor is at 12%, and the database is bored. What do you do?

- Don't guess, and don't buy a bigger server. An idle processor means that somebody waits.
- Look at the number of pool threads and its queue. If the count grows slowly, take the stacks and find the blocking line.
- If the threads are normal, look at the duration of outgoing calls and the connection pools.
- To survive today: more servers or a higher minimum of threads. The real fix: async for this path, and a load test that proves it.
- See [lesson 5](#5-blocking-calls-why-result-hurts) and [chapter 19](#19-problems-from-production).

**2. The payment that ran twice.** *Staff.* Your shop calls the bank with a limit of 2 seconds and tries again after a timeout. Some customers paid twice. What went wrong, and what do you change?

- A timeout doesn't say whether the bank did the work.
- Trying again without a key is a second payment.
- Send an idempotency key that stays the same for all tries of one order, and save it before the first call.
- If the result stays unknown, ask the bank for the state, and tell the customer "in progress", not "failed".
- Don't cancel the payment call when the customer leaves.
- See [lesson 10](#10-timeouts-when-nobody-answers).

**3. The big migration.** *Principal.* An application of ten years has 400 endpoints, and nearly all of them block. The management asks whether you should make everything async. What do you say?

- Ask for the goal first: fewer servers, or no more outages at noon?
- Measure. Usually, a few endpoints cause most of the waiting. Start there, and change each path completely.
- Stop new problems at once. A code analyzer in the build can report `.Result` and `.Wait()`. Old places go on a list that may only get shorter.
- Say what it costs and what it brings: fewer servers, but no faster single request.
- Name the risk: the database will get more work at the same moment, because the threads no longer slow it down. So add limits first.
- Say when you would stop: when the remaining endpoints are rarely used.
- See [chapter 20](#20-decisions-about-design).

### From your own work

- Tell of an application that was slow under load. What did you see first, what did you think it was, and what was it really?
- Tell of work that you moved out of the request. How did you decide that it could wait, and how did the customer learn the result?
- Tell of a call to another system that failed or hung. Which limit did you choose, and why that number?

### You are ready when you can

- say in which order the lines of an async method run, without looking
- explain who waits during a database call
- find starvation from its signs, and name the two tools
- say what happens to an exception in a task, in `Task.WhenAll` and in `async void`
- decide between waiting, a queue in memory and a stored job
- say what async doesn't solve

## 22. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. Still 2 seconds. The query isn't faster. Only the thread is free while it runs.
2. Probably not. Three users never use up the thread pool.

### Answers to lesson 2

3. Yes. The call starts the work. The `await` only waits for the result.
4. After two seconds. Until the first `await` on unfinished work, the method runs on the caller's thread like any other method.

### Answers to lesson 3

5. None. Each request is only a task that remembers how to continue.
6. The method returns a `Task<int>`, and not an `int`. It doesn't compile. Write `int price = await GetPriceAsync();`.

### Answers to lesson 4

7. No. Nothing pauses, so the thread does all the calculation. `async` alone never frees a thread.

### Answers to lesson 5

8. A bigger server gives more processor, and the processor is idle. Look for blocked threads first.
9. No. `WhenAll` is finished, so `a` is finished too. `.Result` only takes the value out. Still, `await a` is the better habit, because nobody has to check whether it's safe.

### Answers to lesson 6

10. The calls inside the brackets run first and start the work. So they run together, for 0.5 seconds. It's the same as with variables. Here, nobody keeps the results. `int[] results = await Task.WhenAll(...)` would, because both calls return an `int`.
11. No. You need the customer's ID for the second call. Wait for the first one.

### Answers to lesson 7

12. After 30 seconds. `WhenAll` waits for all calls, also after an error. A time limit for the price call helps.
13. In the task. `await` takes it out and throws it. If nobody awaits, nobody sees it.

### Answers to lesson 8

14. No. Each request has its own `DbContext`, because it's scoped.

### Answers to lesson 9

15. The query runs to the end, because nobody told the database to stop. The token must be passed to each call.
16. You don't know. Cancelling means that **you** stopped waiting. The bank may have done the work.

### Answers to lesson 10

17. The first call takes 1.9 seconds and works. The second is stopped by the limit of the page after 1.1 seconds, although its own limit is 2. The limits of the parts must fit into the limit of the whole.

### Answers to lesson 11

18. No. At its first `await`, the method returns to the caller, and the `try` is left. The exception comes later, when nobody is there to catch it.

### Answers to lesson 12

19. Probably, but it isn't certain. If the job was still in the queue, or in the middle, it's lost. The 202 only said that the job was accepted.

### Answers to lesson 13

20. No. Two threads can still run it at the very same moment. But now there is no `await`, so a simple `lock` is enough, inside one process.
21. A customer who buys a helmet would wait for a customer who buys gloves. All sales of the shop would go through one door.

### Answers to lesson 14

22. Up to 1,500. The limit inside one page doesn't limit the whole server. For that, all requests must share one limit, as `ShippingClient` does.

### Answers to lesson 15

23. Yes, a thread of the pool stands at `Load()`. It's only a different one.

### Answers to lesson 16

24. No. In our run, both took about 2 seconds. Only the first order came earlier, and less memory is needed at once.

### Answers to lesson 17

25. In the state machine object. The method has returned, so its place on the stack is gone. And another thread, with another stack, may continue.

### Answers to lesson 18

26. It can freeze. The class was never correct, but ASP.NET Core has no synchronization context. The window has one.

## 23. Brush up

Everything on a few pages. Each point leads to its lesson.

### The core

- **Asynchronous code** doesn't hold a thread while it waits. A single request doesn't get faster, but the same threads serve many more. ([Lesson 1](#1-why-async-exists-a-thread-that-only-waits))
- **A task** is an object that represents an operation, with its state and its result or error. It isn't a thread. During I/O, no thread waits. ([Lesson 3](#3-task-a-result-that-comes-later))
- **The call starts the work.** The method runs on the caller's thread until its first `await` on unfinished work. ([Lesson 2](#2-async-and-await-what-runs-first))
- **`await`** pauses the method, and only if the operation isn't finished yet. Afterwards, any thread of the pool can continue. ([Lesson 4](#4-completed-tasks-when-await-doesnt-wait))
- **Inside**, the compiler builds a state machine that keeps the position and the variables. The rest of the method is the continuation. In .NET 11, the runtime can do this itself, as a preview feature for your code. ([Lesson 17](#17-the-state-machine-how-await-works-inside))

### Easy to mix up

These pairs come from lessons [3](#3-task-a-result-that-comes-later), [6](#6-taskwhenall-several-calls-at-once), [12](#12-background-services-work-for-later), [14](#14-limited-concurrency-not-too-many-at-once), [15](#15-cpu-bound-work-a-busy-processor) and [18](#18-deadlock-each-waits-for-the-other).

| This | Is not this |
| --- | --- |
| Task: an operation | Thread: a worker |
| Concurrent: in progress in the same period | Parallel: running at the same moment |
| I/O-bound: waiting, `await` helps | CPU-bound: calculating, `await` doesn't help |
| Starvation: no free threads, happens in ASP.NET Core | The classic deadlock: needs a synchronization context, which ASP.NET Core doesn't have |
| `Task.WhenAll`: a few calls, an error doesn't stop the others | `Parallel.ForEachAsync`: many calls with a limit, an error stops new ones |
| 202: the job is accepted | 200: the job is done |

### Errors and cancellation

- `await` on `Task.WhenAll` throws one exception. The others are in the `Exception` of its task. ([Lesson 7](#7-exceptions-when-a-call-fails))
- An exception in `async void` can't be caught by the caller, and normally ends the process. In a forgotten task, it disappears. ([Lesson 11](#11-fire-and-forget-work-that-gets-lost))
- A cancellation token is only a request to stop. Pass it to every call. Don't pass it on after an important change has begun. ([Lesson 9](#9-cancellation-the-customer-leaves))
- After a timeout, you don't know whether the other side did the work. ([Lesson 10](#10-timeouts-when-nobody-answers))

### Rules, with their reason

- **No `.Result` or `.Wait()` on an unfinished task.** One thread stands, and another is needed to finish the task. ([Lesson 5](#5-blocking-calls-why-result-hurts))
- **One `DbContext`, one query at a time.** Two at once usually throw an `InvalidOperationException`, but not always. ([Lesson 8](#8-dbcontext-one-query-at-a-time))
- **Several independent calls:** start all of them first, then `await Task.WhenAll`. ([Lesson 6](#6-taskwhenall-several-calls-at-once))
- **`ConfigureAwait(false)`** means: don't come back to the original context. Useful in libraries, not needed in ASP.NET Core applications. ([Lesson 18](#18-deadlock-each-waits-for-the-other))
- **No `Task.Run` around code in an endpoint, just to await it.** It uses the same thread pool. ([Lesson 15](#15-cpu-bound-work-a-busy-processor))
- **`SemaphoreSlim` instead of `lock` when you need `await` inside,** with `Release` in `finally`. It protects one process only. ([Lesson 13](#13-race-conditions-one-helmet-left))
- **A limit for many calls,** shared by all requests, and a time limit for each. `HttpClient` waits 100 seconds by default. ([Lesson 14](#14-limited-concurrency-not-too-many-at-once), [lesson 10](#10-timeouts-when-nobody-answers))
- **Work after the response** goes to a queue and a `BackgroundService`. In memory, it's lost at a restart. If it must not be lost, store it in a database table or a message queue. ([Lesson 12](#12-background-services-work-for-later))

### What happens if ...

- **... 200 requests block at once?** The pool adds threads slowly. All pages become slow, and the processor stays idle. Confirm it with `dotnet-counters` (threads grow slowly), then find the line with `dotnet-stack`. ([Experiment 4](#experiment-4-200-customers-and-result))
- **... your time limit is over?** You get an `OperationCanceledException`. Check the customer's token to know who stopped, and return a default if the page works without the answer. ([Lesson 10](#10-timeouts-when-nobody-answers))
- **... the customer closes the browser?** The token is cancelled. Without a token in your code, the work goes on to the end. ([Experiment 6](#experiment-6-a-report-for-nobody))
- **... two customers buy the last item, and there is an `await` between check and change?** Both can get it. ([Experiment 8](#experiment-8-three-customers-one-helmet))
- **... an exception leaves `ExecuteAsync` of a `BackgroundService`?** By default, the application stops. ([Lesson 12](#12-background-services-work-for-later))
- **... a streamed response fails in the middle?** The status 200 is already sent, so the customer gets a broken answer. ([Lesson 16](#16-async-streams-lists-piece-by-piece))

### One sentence for the interview

"Async lets a request wait without holding a thread, so it helps with many requests that wait, and it needs limits, because it removes the one that the threads gave us."

## 24. Sources

- Basics: [asynchronous programming in C#](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/), [the await operator](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/await) and [return types](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-return-types)
- ASP.NET Core: [best practices](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices), [request timeouts](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts), [background tasks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services) and [return types of actions](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types)
- Threads: [the thread pool](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool) and [how to find starvation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation)
- Cancellation: [in managed threads](https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads)
- Entity Framework Core: [threading issues with a context](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues)
- Inside: Stephen Toub, [How Async/Await Really Works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/) and [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/), and [Runtime Async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async)

**How the experiments were run.** In December 2026, on .NET 10.0.13 in a release build, under Windows 11 on a computer with 8 logical processors. The server and the customers were two separate programs on the same computer, over real HTTP. The queries ran against SQL Server LocalDB. The shipping company, the bank and the mail server were simulated with `Task.Delay` or `Thread.Sleep`. A script copied code and output into this guide. In the output of `async void`, we removed a file path and some lines at the end.

**How reliable the numbers are.** The load tests ran three times. The order of the versions was the same each time, but the times changed: the slowest customer of `/sync` waited between 18 and 22 seconds, and of `/result` between 12 and 14. Read them as a comparison, and not as a benchmark.

**What was not run.** Runtime Async, `dotnet-counters`, `dotnet-stack`, a real desktop application and the old ASP.NET. The deadlock in lesson 18 uses our own small context with one thread. The method with the linked token and the short examples without output in lessons 7, 8, 10, 12 and 13 weren't run. What we say about them comes from the documentation. The SQL statement in lesson 13 wasn't run either.

**What is opinion.** Most of chapter 20, the points in chapter 21, and everything marked "Recommendation". This guide was written with the help of Claude, an AI assistant.
