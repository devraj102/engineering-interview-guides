# Async and Await in ASP.NET Core

*The learning guide: from one waiting thread to a service that stays fast under load*

Last updated: 25 December 2026

This guide explains how async and await work, step by step, from the first waiting thread to the decisions behind a large application. You need to know C# methods and the basics of a web application. You don't need to know anything about threads.

It describes .NET 10 and C# 14. Where a newer or older version behaves differently, the text says so.

<!-- toc -->

- [How to read this guide](#how-to-read-this-guide)
- [1. Why async exists: a server whose threads only wait](#1-why-async-exists-a-server-whose-threads-only-wait)
  - [Experiment 1: 200 customers at the same moment](#experiment-1-200-customers-at-the-same-moment)
- [2. async and await: what runs first, and what runs later](#2-async-and-await-what-runs-first-and-what-runs-later)
  - [Experiment 2: follow the numbers](#experiment-2-follow-the-numbers)
  - [Experiment 3: when await doesn't wait](#experiment-3-when-await-doesnt-wait)
  - [Experiment 4: a page that calls two methods](#experiment-4-a-page-that-calls-two-methods)
- [3. Task: a result that comes later](#3-task-a-result-that-comes-later)
  - [Experiment 5: does a waiting task need a thread?](#experiment-5-does-a-waiting-task-need-a-thread)
- [4. Blocking: how .Result stops a server](#4-blocking-how-result-stops-a-server)
  - [Experiment 6: the good method and the bad caller](#experiment-6-the-good-method-and-the-bad-caller)
  - [Experiment 7: does a bigger pool cure it?](#experiment-7-does-a-bigger-pool-cure-it)
- [5. Task.WhenAll: several calls at once](#5-taskwhenall-several-calls-at-once)
  - [Experiment 8: one after another, and together](#experiment-8-one-after-another-and-together)
  - [Experiment 9: three IDs, six calls](#experiment-9-three-ids-six-calls)
- [6. Exceptions: where an error goes](#6-exceptions-where-an-error-goes)
  - [Experiment 10: two errors and one success](#experiment-10-two-errors-and-one-success)
- [7. DbContext: one query at a time](#7-dbcontext-one-query-at-a-time)
  - [Experiment 11: the same report, 100 times](#experiment-11-the-same-report-100-times)
- [8. Cancellation: the customer leaves](#8-cancellation-the-customer-leaves)
  - [Experiment 12: a report for nobody](#experiment-12-a-report-for-nobody)
- [9. Timeouts and retries: when nobody answers](#9-timeouts-and-retries-when-nobody-answers)
  - [Experiment 13: the payment that ran twice](#experiment-13-the-payment-that-ran-twice)
- [10. Work after the answer: background jobs](#10-work-after-the-answer-background-jobs)
  - [Experiment 14: the server stops in the middle](#experiment-14-the-server-stops-in-the-middle)
- [11. Race conditions: one helmet left](#11-race-conditions-one-helmet-left)
  - [Experiment 15: three customers, one helmet](#experiment-15-three-customers-one-helmet)
- [12. Limits: not too many at once](#12-limits-not-too-many-at-once)
  - [Experiment 16: ten orders in the kitchen](#experiment-16-ten-orders-in-the-kitchen)
  - [Experiment 17: one limit for all requests](#experiment-17-one-limit-for-all-requests)
- [13. Task.Run and work that calculates](#13-taskrun-and-work-that-calculates)
  - [Experiment 18: 100 requests that calculate](#experiment-18-100-requests-that-calculate)
- [14. Async streams: one item after another](#14-async-streams-one-item-after-another)
  - [Experiment 19: a list and a stream](#experiment-19-a-list-and-a-stream)
- [15. How it works inside: a method that can pause](#15-how-it-works-inside-a-method-that-can-pause)
  - [Experiment 20: build one by hand](#experiment-20-build-one-by-hand)
  - [Experiment 21: what does it cost?](#experiment-21-what-does-it-cost)
- [16. Deadlock and ConfigureAwait](#16-deadlock-and-configureawait)
  - [Experiment 22: see it happen](#experiment-22-see-it-happen)
- [17. Testing async code](#17-testing-async-code)
  - [Experiment 23: a race without luck](#experiment-23-a-race-without-luck)
  - [Experiment 24: 30 minutes in no time](#experiment-24-30-minutes-in-no-time)
- [18. Problems from production](#18-problems-from-production)
  - [Problem 1: everything is slow, and the processor is idle](#problem-1-everything-is-slow-and-the-processor-is-idle)
  - [Problem 2: "A second operation was started on this context"](#problem-2-a-second-operation-was-started-on-this-context)
  - [Problem 3: the process ends, and no request has failed](#problem-3-the-process-ends-and-no-request-has-failed)
  - [Problem 4: some mails were never sent](#problem-4-some-mails-were-never-sent)
  - [Problem 5: one slow service makes everything slow](#problem-5-one-slow-service-makes-everything-slow)
  - [Problem 6: one request never ends](#problem-6-one-request-never-ends)
- [19. Decisions about design](#19-decisions-about-design)
- [20. Answers](#20-answers)
- [21. The rules at a glance](#21-the-rules-at-a-glance)
- [Sources](#sources)

<!-- /toc -->

## How to read this guide

One picture goes through the whole guide: a restaurant with waiters, a kitchen and order slips. Chapter 1 introduces it, and every later chapter uses it to explain one more rule. Where the picture stops being true, the text says that, too.

The examples come from an online shop. Most of them are complete programs that you can copy into a file and run. Lines such as `app.MapGet` belong in the `Program.cs` of an ASP.NET Core application, which needs no class around them.

When you see a box with **Predict**, stop and answer before you read on. A wrong guess is useful, because it shows you which idea to look at again. The result below it is real: the programs were run, and a script copied their code and their output into this text. "Sources" at the end describes the computer they ran on.

At the end of each chapter there are a few questions called **Check yourself**. They ask what would happen in a new situation. The answers are in [chapter 20](#20-answers), with their reasons.

Three kinds of statements are easy to confuse, so watch the wording:

- What Microsoft documents has a link beside it.
- What we saw in a test is described as a test. On another computer, the numbers will differ.
- A **Recommendation** is a judgment. The reason stands beside it, so you can decide differently.

Read the chapters in order the first time. Each one starts with a problem that the one before left open. When you come back later, [chapter 21](#21-the-rules-at-a-glance) has the rules at a glance, with the way back to each explanation.

## 1. Why async exists: a server whose threads only wait

Imagine a small restaurant with four waiters. A guest orders, and the waiter takes the order to the kitchen. Cooking takes ten minutes. What does the waiter do in that time?

In a badly run restaurant, the waiter **stands at the kitchen door** until the food is ready. With five tables, the fifth guest can't even order, although nobody is really working. The kitchen isn't too slow, and there aren't too few waiters. They are only busy waiting.

In a well-run restaurant, the waiter leaves an **order slip** and goes to the next table. When the food is ready, a waiter who is free brings it. The food takes the same ten minutes, but four waiters can now serve a whole room.

![Two waiters: one stands at the kitchen, and one leaves a slip and serves other tables](images/waiter-timeline.svg)

*The kitchen needs the same time in both cases. What changes is what the waiter can do meanwhile.*

### From the restaurant to the server

A web server has the same problem. Its waiters are **threads**. A thread is what runs your code, and it can run only one piece of code at a time. ASP.NET Core doesn't create a new thread for each request. It borrows one from a group that all requests share, called the **thread pool**.

The computer has a few **processor cores**. A core can run one thread at a time, so four cores run four threads at the same instant, and the operating system switches between the others. A thread that waits uses no core. It's still taken, though, and can't serve anybody else. That's why a server can be out of threads while its processor has nothing to do.

The kitchen is everything outside your program: a database, another service or a file. Waiting for such a thing is called **input and output**, or **I/O**. A product page may need two milliseconds of real work and then wait 200 milliseconds for the database. During those 200 milliseconds, there is nothing to calculate.

| In the restaurant | In your program |
| --- | --- |
| A waiter | A thread |
| The team of waiters | The thread pool, which all requests share |
| The kitchen | A database, another service, a file |
| The order slip | A `Task`, explained in chapter 3 |
| Leaving the slip and serving somebody else | `await` |
| Standing at the kitchen door | A blocking call, such as `Thread.Sleep` |

### Experiment 1: 200 customers at the same moment

Here are both restaurants in code. Each page needs one second for the answer from a shipping company. `Thread.Sleep` and `Task.Delay` stand for the slow call, because both take exactly one second.

```csharp
app.MapGet("/sync", () =>
{
    Thread.Sleep(1000);            // the thread stands and waits
    return "Shipping: 5 euros";
});

app.MapGet("/async", async () =>
{
    await Task.Delay(1000);        // the thread is free
    return "Shipping: 5 euros";
});
```

**Predict.** We send 200 requests at once to a server with four processor cores. How long does the slowest customer wait on each page?

**Observe.**

| Page | Fastest | Middle | Slowest | Most threads |
| --- | --- | --- | --- | --- |
| `/sync` | 1.0 s | 25.0 to 28.9 s | 26.0 to 29.0 s | 8 to 26 |
| `/async` | 1.0 s | 1.0 s | 1.0 s | 5 |

The test ran three times, each time with a newly started server. The table shows the lowest and the highest result. "Middle" means that half of the customers had their answer by then.

On the first page, the first few requests took all the threads that were there, and each thread was held for a full second. The other requests stood in a queue. Even an answer that was ready had to wait, because sending it needs a moment on a thread, too. .NET did add threads, but only slowly, and chapter 4 explains why. On the second page, a request used its thread for a tiny moment, gave it back, and used one again for a tiny moment at the end. Five threads were enough for everybody.

Nobody's shipping price arrived earlier because of `await`. The fastest customer needed one second on both pages. What changed is how many customers could wait **at the same time**, and so how many requests the server can finish per second. This number is called **throughput**.

### Calculate it yourself

You can estimate how many requests wait at any moment. Multiply the number of requests per second by the time that each one waits.

A shop with 500 requests per second, which each wait 0.2 seconds for a database, has about 500 × 0.2 = **100 requests waiting** at any moment. If the code blocks, that is about 100 threads which do nothing. If the code awaits, it is 100 small objects in memory.

The same calculation shows when a slow dependency becomes dangerous. If the database suddenly needs 2 seconds instead of 0.2, the shop has 1,000 requests waiting. Nothing about the customers has changed.

### Why not simply have 1,000 threads?

It would help for a while. But each thread needs memory for its own **stack**, the place where a running method keeps its local variables, and the operating system has to switch between all of them. Above all, it only moves the limit. With 1,000 threads that all block, request 1,001 waits. An operation that waits asynchronously needs a small object, so ten thousand of them are no problem. Chapter 3 shows exactly that.

### If no thread waits, who does?

For a call over the network, which includes most database calls, nobody in your program does. .NET hands the request to the operating system and the network card. When the answer comes in, the hardware tells the operating system, and the operating system tells .NET. Only then does a thread get work again, to run the rest of your method.

Files are an exception. On Linux, and for a file that wasn't opened for asynchronous use, [.NET lets a pool thread wait for the file](https://devblogs.microsoft.com/dotnet/file-io-improvements-in-dotnet-6). `await` still frees *your* thread, but another one is busy.

### What async can't do

- **It doesn't make one operation faster.** A query of one second still takes one second. The pausing even adds a tiny bit of work.
- **It doesn't help with calculation.** If the waiter has to prepare the salad, there is no kitchen to leave the slip at. Chapter 13 is about this case.
- **It doesn't make the kitchen bigger.** If the database can handle 50 queries at a time, async lets more requests *reach* it. That can make things worse, and chapter 12 shows how to limit it.

**Remember:** `await` gives the thread back while your code waits, so a few threads can serve many requests. The waiting itself doesn't get shorter.

### Check your understanding

**Check yourself 1.** A page needs 2 seconds because of one slow query. A colleague changes the code to `await`. How long does one customer wait now, if there are no other customers?

**Check yourself 2.** An internal tool has three users. Will they notice whether it uses async?

**Check yourself 3.** A service gets 300 requests per second, and each waits 0.5 seconds for another service. About how many threads would be blocked if the code didn't use async?

## 2. async and await: what runs first, and what runs later

Chapter 1 said that `await` gives the thread back. But a normal method can't stop in the middle. So what exactly runs, and in which order?

### Experiment 2: follow the numbers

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

**Predict.** In which order do the five lines appear? Look closely at line 3.

```text
1. Start
2. Ask the shipping company
3. I have a task, but no price yet
4. The answer is here
5. The price is 5
```

Go through it slowly:

1. `Main` prints line 1 and calls `GetPriceAsync`. The call goes into the method **at once**, on the same thread, like any other call. So line 2 comes before line 3.
2. `GetPriceAsync` reaches `await Task.Delay(1000)`. The delay isn't finished, so the method can't go on. It returns to its caller, although it isn't at its end. What the caller gets is a `Task<int>`, which stands for "an `int` that comes later".
3. `Main` goes on and prints line 3. It has the task, and the price doesn't exist yet.
4. `Main` reaches `await task`. The task isn't finished, so `Main` pauses as well. **From this moment on, no thread is running our code.** (.NET itself keeps the first thread of a console program waiting, so that the program doesn't end too early.)
5. After one second, the delay is finished. A thread runs the rest of `GetPriceAsync`: line 4 and `return 5`. This finishes the task.
6. Because the task is finished, the rest of `Main` can run, and it prints line 5.

Many people say "await waits for the result". That's not wrong, but it hides the interesting half. The **method** waits. The **thread** doesn't.

### What the two words do

`async` creates no thread and makes nothing run in the background. It allows you to write `await` in the method, and it tells the compiler to build a method that can pause.

`await` asks a question about the task to its right: *is it finished?*

- If it is, the method simply goes on, on the same thread.
- If it isn't, the method remembers where it is and returns an unfinished task to its caller. The rest of the method runs when the awaited task is finished.

The rest of the method, everything after the `await`, is called the **continuation**.

### Experiment 3: when await doesn't wait

The first of these two cases is easy to forget. This method remembers prices that it has seen before:

```csharp
class Program
{
    static readonly Dictionary<string, int> saved = new();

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

```text
First call, already finished?  False
Second call, already finished? True
```

The second call found its value, reached no unfinished `await`, and returned a task that was already finished. No pause took place.

This has a practical side. An `async` method runs on its caller's thread **until it reaches something that isn't finished yet**. If it calculates for two seconds before its first `await`, the caller is held for two seconds, although the method is called `SomethingAsync`.

### Experiment 4: a page that calls two methods

Real code is rarely one method. Here, a page loads the customer and then the orders. `Say` prints the time in front of the text.

```csharp
class Program
{
    static readonly System.Diagnostics.Stopwatch clock = new();

    static async Task Main()
    {
        clock.Start();
        await ShowPageAsync();
    }

    static async Task ShowPageAsync()
    {
        Say("page: starts");
        await LoadCustomerAsync();
        await LoadOrdersAsync();
        Say("page: ends");
    }

    static async Task LoadCustomerAsync()
    {
        Say("  customer: question sent");
        await Task.Delay(1000);                   // the database works
        Say("  customer: answer received");
    }

    static async Task LoadOrdersAsync()
    {
        Say("  orders: question sent");
        await Task.Delay(1000);                   // the database works again
        Say("  orders: answer received");
    }

    static void Say(string text) =>
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0} s  {text}");
}
```

**Predict.** At which second does each line appear? And how many threads are busy in the middle of the first second?

```text
0 s  page: starts
0 s    customer: question sent
1 s    customer: answer received
1 s    orders: question sent
2 s    orders: answer received
2 s  page: ends
```

While the first query runs, *both* `LoadCustomerAsync` and `ShowPageAsync` are paused, and `Main` as well. Each awaits the task of the method that it called. When the delay is finished, they go on from the inside to the outside. So the number of threads that run our code in the middle of the first second is zero.

The orders are only asked for after the customer has arrived, because that's what the code says. `await` one after another means one after another. If the two queries don't depend on each other, that wastes a second, and [chapter 5](#5-taskwhenall-several-calls-at-once) repairs it.

### In ASP.NET Core

An endpoint works in the same way, and ASP.NET Core is the caller. It calls your method, gets a task, and awaits it. While your method is paused, the thread goes back to the pool. When the task is finished, ASP.NET Core sends the response.

```mermaid
sequenceDiagram
    participant C as Customer
    participant T as Threads of the pool
    participant D as Database
    C->>T: GET /product/7
    Note over T: thread 5 runs your code
    T->>D: query sent
    Note over T: await: thread 5 is free<br/>and serves other customers
    D-->>T: answer arrives
    Note over T: thread 9 runs the rest
    T-->>C: the page
```

*Look at the middle: the request is still open, but no thread belongs to it.*

**Which thread runs the rest?** In ASP.NET Core, any thread of the pool that is free. In a test, eight requests printed their thread number before and after an `await`:

```text
request 1: thread 10 before, thread 9 after
request 2: thread 14 before, thread 13 after
request 3: thread 7 before, thread 14 after
request 4: thread 13 before, thread 14 after
request 5: thread 13 before, thread 9 after
request 6: thread 14 before, thread 10 after
request 7: thread 9 before, thread 10 after
request 8: thread 7 before, thread 7 after
```

Only request 8 happened to go on with the same thread. So don't tie anything to a thread. Your local variables are safe, because the paused method keeps them in an object of its own, and [chapter 15](#15-how-it-works-inside-a-method-that-can-pause) opens that object. A `[ThreadStatic]` field isn't safe. It has a separate value for each thread, and you may have left the thread that holds yours. In a desktop application, the rule is different: there, the code after `await` normally goes back to the thread of the window. [Chapter 16](#16-deadlock-and-configureawait) explains why.

### Three mistakes at the beginning

**`async` without a real wait.** Someone writes `async Task` around `Thread.Sleep` and believes that the method is asynchronous now. It isn't. Nothing in it can pause, so it holds the thread to the end.

**Forgetting the `await`.** `var price = GetPriceAsync();` gives you a task. If you then use it as a number, the compiler stops you. If you don't use the result at all, the program compiles, and the work goes on without you. In an `async` method, the compiler warns about this with `CS4014`. [Chapter 10](#10-work-after-the-answer-background-jobs) shows what can go wrong.

**Stopping halfway up.** A method that calls an `async` method should be `async` itself, and so should its own caller, up to the endpoint. This is called *async all the way*. If one method in the chain blocks instead, the benefit is gone, and chapter 4 shows how badly.

By convention, the names of such methods end with `Async`. The compiler doesn't care, but the reader sees at once that an `await` belongs there.

**Remember:** Calling the method starts the work. `await` waits for the result without holding the thread. After an `await` that really paused, another thread may go on.

### Check your understanding

**Check yourself 4.** You call `SaveAsync()` without `await`. Does the saving start?

**Check yourself 5.** A method calculates for two seconds and then awaits a query. You call it, store the task, and want to print "started". When does the text appear?

**Check yourself 6.** In experiment 4, someone removes the `await` in front of `LoadCustomerAsync()`. Which lines appear at a different moment?

## 3. Task: a result that comes later

In the last chapter, a method gave back something before its result existed. That thing is a `Task`, the order slip of our restaurant. It pays to look at it closely, because every later chapter works with tasks.

### What a task is

**A `Task` is an object that stands for an operation.** It knows whether the operation is still going on, whether it was successful or failed, and what should run when it's finished. `Task<TResult>` also holds the result.

| | Thread | Task |
| --- | --- | --- |
| What it is | Something that runs code | An object that stands for an operation |
| In the restaurant | A waiter | The order slip |
| Gives a result | No | Yes, with `Task<TResult>` |
| Reports an error | An unhandled one ends the program | Stored, and thrown when you await |
| Cost | Its own stack, known to the operating system | A small object |

A slip is written once. A task ends in one of three ways, and after that it never changes again:

| The operation | Property that is `true` | What `await` does |
| --- | --- | --- |
| Is still going on | None of the following | Pauses the method |
| Was successful | `IsCompletedSuccessfully` | Gives you the result |
| Failed | `IsFaulted` | Throws the exception |
| Was cancelled | `IsCanceled` | Throws an `OperationCanceledException` |

`IsCompleted` is true for the last three. It means "over", which isn't the same as "successful".

Because a finished task never changes, you may await the same task twice. The second `await` finds it finished and gives you the same result. The work isn't done again.

### Experiment 5: does a waiting task need a thread?

```csharp
class Program
{
    static async Task Main()
    {
        var tasks = new List<Task>();
        for (var i = 0; i < 10_000; i++)
            tasks.Add(Task.Delay(2000));          // 10,000 operations

        await Task.Delay(1000);                   // look while they wait
        var waiting = tasks.Count(t => !t.IsCompleted);
        Console.WriteLine($"Unfinished tasks:    {waiting}");
        Console.WriteLine($"Threads in the pool: {ThreadPool.ThreadCount}");
        await Task.WhenAll(tasks);
    }
}
```

**Predict.** How many threads does the pool have while 10,000 operations are waiting?

```text
Unfinished tasks:    10000
Threads in the pool: 2
```

Ten thousand slips, two waiters. The operations wait for a timer, and a timer needs nobody to stand beside it. An open database call is the same: while the data is on its way, the task only remembers who wants to know about it.

So there are two kinds of tasks. Some stand for **waiting**, such as a delay, a query or a call to another service, and those need no thread meanwhile. Others stand for **code that runs**: `Task.Run(() => Calculate())` gives the calculation to the pool, and one thread is busy until it's finished. A task may use a thread, but it never *is* one.

### The thread pool in a few sentences

Creating a thread costs time and memory, and most pieces of work are very short. So .NET keeps a group of threads and reuses them. Work goes into a queue, a free thread takes the next piece, runs it, and comes back for more. ASP.NET Core runs your requests on this pool. The code after your `await` runs there, too.

The pool starts small. Up to its minimum, it adds a thread as soon as there is work. That minimum is by default [the number of logical processors](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads). Above it, the pool becomes careful, because more threads than processors only help if some of them are blocked. This caution will matter a lot in the next chapter.

### What to write as the return type

| Your method gives back | Write | Why |
| --- | --- | --- |
| A value, such as a price | `async Task<int>` | You write `return 5;`, and the compiler puts the 5 into the task |
| Nothing | `async Task` | The caller can still wait for the end and see an error |
| Nothing, in an event handler | `async void` | Only because the event demands it, see [chapter 6](#6-exceptions-where-an-error-goes) |
| A value that is usually ready at once, in very busy code | `async ValueTask<int>` | A saving with strict rules, see [chapter 15](#15-how-it-works-inside-a-method-that-can-pause) |
| Many values, one after another | `async IAsyncEnumerable<int>` | A stream, see [chapter 14](#14-async-streams-one-item-after-another) |

What if an interface demands a `Task`, but your method has nothing to wait for? Then leave out `async`, and return a finished task yourself:

```csharp
class NoMail : IMailSender
{
    public Task SendAsync(Order order) => Task.CompletedTask;
}
```

For a result, there is `Task.FromResult(5)`.

### Concurrency and parallelism

These two words are often used as if they meant the same.

**Concurrency** means that several things are in progress during the same period. One waiter with five tables is concurrent. **Parallelism** means that several things are being worked on at the same instant. Two waiters who carry plates at the same moment work in parallel.

Async code gives you concurrency, and one thread can be enough for it. Parallelism needs several threads and several processor cores. In ASP.NET Core you often get both without asking for it, because two pool threads can run the code after two different `await`s at the same instant. [Chapter 11](#11-race-conditions-one-helmet-left) shows what this means for shared data.

**Remember:** A thread does work. A task tells you about work. Many tasks can be unfinished while no thread is working on them.

### Check your understanding

**Check yourself 7.** 5,000 requests wait for a slow service, all with `await`. How many threads do they hold?

**Check yourself 8.** You await the same `Task<int>` in two places. Is the price asked for twice?

**Check yourself 9.** A log line says `task.IsCompleted` was `true`, and still the order wasn't saved. How is that possible?

## 4. Blocking: how .Result stops a server

You have an old method that isn't `async`, and now it needs a price from an `async` method. You can't write `await` there. But a task has a property `Result`, and it gives you an `int`. The program compiles, and on your computer it works. So where is the problem?

### Experiment 6: the good method and the bad caller

```csharp
public static class Shipping
{
    public static async Task<string> GetPriceAsync()
    {
        await Task.Delay(1000);          // the shipping company
        return "Shipping: 5 euros";
    }
}

app.MapGet("/result", () => Shipping.GetPriceAsync().Result);
```

`GetPriceAsync` is written well and gives its thread back. But the endpoint calls it and then holds *its own* thread until the answer is there. The waiter has an order slip, and still goes to stand at the kitchen door. This is called **sync over async**: synchronous code that blocks on asynchronous code.

**Predict.** We send the same 200 requests as in chapter 1. There, the page with `Thread.Sleep` had its first customer finished after one second. When will half of the customers be finished here?

**Observe.**

| Page | Fastest | Middle | Slowest | Most threads |
| --- | --- | --- | --- | --- |
| `/result` | 2.3 to 11.1 s | 10.1 to 11.1 s | 11.1 to 12.1 s | 66 to 71 |

In the first of the three runs, **nobody** had an answer before 11.1 seconds, although each price was ready after one second. To see why, we ran the test once more and counted inside the server as well:

| After | Threads | Endpoints that had begun | Endpoints that had their price | Answers at the customers |
| --- | --- | --- | --- | --- |
| 1 s | 23 | 23 | 0 | 0 |
| 2 s | 31 | 47 | 16 | 0 |
| 4 s | 41 | 88 | 47 | 0 |
| 6 s | 49 | 119 | 70 | 0 |
| 8 s | 57 | 139 | 82 | 0 |
| 10 s | 65 | 165 | 100 | 0 |
| 12 s | 73 | 191 | 118 | 0 |
| 13 s | 77 | 200 | 191 | nearly all |

Look at the row for 10 seconds. 65 threads were there, and exactly 65 endpoints had begun and had no price yet. Every single thread stood at the kitchen door. Follow one request to see what it waited for:

1. The request gets a thread, calls `GetPriceAsync`, and blocks at `.Result`.
2. After one second, the delay is finished. `GetPriceAsync` has one more line to run, and **that line needs a thread, too**. It goes into the queue of the pool, behind the work that is already there.
3. The pool adds a thread. The new thread takes the next piece of work, which is often a new request. It blocks as well.
4. At some point, the last line gets its turn, and the endpoint has its price. Now the answer has to be sent, and **sending needs a moment on a pool thread as well**. This work also joins the queue.

So after 10 seconds, 100 prices were known on the server, and no customer had seen one. The food is ready, and nobody is free to carry it, because all the waiters stand at the door and wait for food. In this test, the answers got out only when the new requests had run out.

With `Thread.Sleep` in chapter 1, step 2 is missing, because no second thread is needed for the price. Step 4 hurts there, too.

### The name for it

This state is called **thread pool starvation**: there is work to do, but no free thread to do it. Its dangerous sign is that the processor has almost nothing to do meanwhile. A dashboard that only shows the processor looks perfectly healthy.

Starvation also hits people who did nothing wrong. During the rush, we asked for a page `/ping` that only returns a word. It needed 9.8 to 10.8 seconds, because its request stood in the same queue. That's why a single blocking page can slow down a whole application, including its health check.

**Why doesn't the pool simply add 200 threads?** Because it can't know whether they would help. If the threads were calculating, more of them would only get in each other's way. So above its minimum, the pool [adds only one or two threads per second](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation). For blocking on tasks, .NET has been faster since version 6, and the table above shows the effect: about 20 threads after the first second, and then four or five more per second. With `Thread.Sleep` in chapter 1, there were often only 8 threads in the end.

### Why nobody notices it in time

With one user, there is always a free thread, so the mistake costs nothing. The tests are green, and it works on every developer's computer. The trouble begins when the number of requests in progress is higher than the number of threads the pool can offer quickly. That happens in production, at the busiest hour.

The calculation from chapter 1 tells you how close you are. With 20 requests per second and 0.2 seconds of blocking, 4 threads are held. With 200 requests per second and a service that needs a full second today, it's 200.

### All the ways to block

`.Result`, `.Wait()` and `GetAwaiter().GetResult()` hold the thread in the same way. They differ only in the exception you get when the task fails. This program compares two of them with `await`:

```csharp
class Program
{
    static async Task Main()
    {
        try { var x = PriceAsync().Result; }
        catch (Exception e) { Console.WriteLine($".Result:      {e.GetType().Name}"); }

        try { var x = PriceAsync().GetAwaiter().GetResult(); }
        catch (Exception e) { Console.WriteLine($"GetResult(): {e.GetType().Name}"); }

        try { var x = await PriceAsync(); }
        catch (Exception e) { Console.WriteLine($"await:        {e.GetType().Name}"); }
    }

    static async Task<int> PriceAsync()
    {
        await Task.Delay(100);
        throw new TimeoutException();
    }
}
```

```text
.Result:      AggregateException
GetResult(): TimeoutException
await:        TimeoutException
```

`.Result` and `.Wait()` put the exception into an `AggregateException`, so a `catch (TimeoutException)` no longer matches. `GetAwaiter().GetResult()` throws the original one, which looks better, but it blocks just as much.

Other blocking calls are harder to see:

- **Synchronous versions of I/O,** such as `ToList()` on a database query instead of `ToListAsync()`, or `SaveChanges()` instead of `SaveChangesAsync()`.
- **`Thread.Sleep`,** and a `lock` that many requests want. A `lock` lets one thread into a piece of code, and the others stand and wait.
- **A library that blocks inside,** even though its method has a friendly name.

For reading a request or writing a response, ASP.NET Core protects you: [synchronous I/O is refused by default](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.server.kestrel.core.kestrelserveroptions.allowsynchronousio). For your database and your other services, nobody does.

### Experiment 7: does a bigger pool cure it?

You can raise the minimum of the pool. Then it adds threads at once up to that number. We put this line at the top of `Program.cs`, started the server again, and sent the same 200 requests to `/result`:

```csharp
ThreadPool.SetMinThreads(250, 4);       // 4 stays the number for I/O threads
```

**Predict.** Is the problem gone?

**Observe.** In all three runs, every customer had an answer after 1.0 seconds. The pool used 206 to 211 threads.

So it does work, and in an emergency it can bring a site back within minutes. But look at what it bought: more than 200 threads for something that five threads can do with `await`. If the shipping company needs three seconds tomorrow, or 600 customers come, the same trouble starts again at a higher number. **Recommendation:** use it as first aid, write down why, and remove it when the blocking calls are gone.

### The real cure

Replace the blocking call with `await`, and make the caller `async`, up to the endpoint:

```csharp
app.MapGet("/price", async () => await Shipping.GetPriceAsync());
```

If you change a chain of five methods and one in the middle still blocks, the thread is still held. So change one path completely before you start the next.

Sometimes you really can't. An old interface may be synchronous, and you don't own it. Then ask in this order:

1. Can the interface get an additional `async` method?
2. Does the library have a real synchronous version? It holds one thread, while sync over async holds one and needs a second.
3. If neither works, block in **one** place, write down why, and test it with realistic load.

Is `.Result` ever harmless? When the task is certainly finished, it doesn't block, for example after `await Task.WhenAll(a, b)`. But `await a` is just as short, and nobody has to check whether it's safe.

**Remember:** A blocked request holds one thread and may need a second one to finish. Under load, that is how a server stops although its processor is idle.

### Check your understanding

**Check yourself 10.** All pages are slow, and the processor is at 12 percent. A colleague wants to order a bigger server. What do you say?

**Check yourself 11.** Page A blocks. Page B uses `await` everywhere. Can page B be slow because of page A?

**Check yourself 12.** Someone "repairs" the endpoint with `Task.Run(() => Shipping.GetPriceAsync()).Result`. How many threads does one request need now, at the busiest moment?

## 5. Task.WhenAll: several calls at once

The blocking is gone, and still the product page is slow. It needs the stock, the price and the reviews from three services, and it asks for them one after another. No call needs the answer of another. A waiter with three orders for the same table wouldn't bring the first one to the kitchen, wait for the food, and only then bring the second. All three slips go there together.

### Experiment 8: one after another, and together

```csharp
class Program
{
    static async Task Main()
    {
        await StockAsync();                       // a first run, to warm up
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var stock = await StockAsync();
        var price = await PriceAsync();
        var reviews = await ReviewsAsync();
        Console.WriteLine($"One after another: {clock.Elapsed.TotalSeconds:0.0} s");

        clock.Restart();
        var stockTask = StockAsync();             // start all three first
        var priceTask = PriceAsync();
        var reviewsTask = ReviewsAsync();
        await Task.WhenAll(stockTask, priceTask, reviewsTask);
        Console.WriteLine($"Together:          {clock.Elapsed.TotalSeconds:0.0} s");
    }

    static async Task<int> StockAsync() { await Task.Delay(300); return 7; }
    static async Task<int> PriceAsync() { await Task.Delay(500); return 5; }
    static async Task<int> ReviewsAsync() { await Task.Delay(400); return 12; }
}
```

**Predict.** The calls need 0.3, 0.5 and 0.4 seconds. How long does each version take?

```text
One after another: 1.2 s
Together:          0.5 s
```

One after another, the times add up. Together, only the slowest one counts.

After `WhenAll`, you take the results out of the tasks. They are finished, so these lines don't wait any more:

```csharp
class ProductPage
{
    async Task<string> ShowAsync()
    {
        var stockTask = StockAsync();
        var priceTask = PriceAsync();
        await Task.WhenAll(stockTask, priceTask);

        var stock = await stockTask;
        var price = await priceTask;
        return $"{stock} left, {price} euros";
    }
}
```

If all the calls return the same type, `WhenAll` gives you the results as an array: `int[] numbers = await Task.WhenAll(stockTask, priceTask);`.

![Three calls one after another, and the same three calls together](images/together.svg)

*The bars have the same length in both halves. Only their starting points moved.*

### What really made the difference

It's tempting to say "`WhenAll` runs them in parallel". Look at the program again. `StockAsync()` was called without an `await`, so it started, reached its own wait, and gave back a task. The same happened with the other two. When the program reached `Task.WhenAll`, **all three were already running**.

**`Task.WhenAll` starts nothing.** It returns one task that is finished when all the given tasks are finished. If you had awaited the three tasks one by one after starting them, the time would have been the same 0.5 seconds. The difference shows when something fails: if the first `await` throws, you leave the method while the other two are still running, and nobody sees their errors. `WhenAll` waits for all of them.

Compare these two lines, because the mistake is common:

```csharp
class ProductPage
{
    async Task LoadAsync()
    {
        // One after another: the await belongs to each call.
        var stock = await StockAsync();
        var price = await PriceAsync();

        // Together: first both calls, then the awaits.
        var stockTask = StockAsync();
        var priceTask = PriceAsync();
        await Task.WhenAll(stockTask, priceTask);
    }
}
```

There is one trap in the second form. A method runs on your thread until its first real wait, as chapter 2 showed. If `StockAsync` begins with a second of calculation, or with a blocking call, `PriceAsync` can't start before that second is over. "Together" needs methods that give the thread back early.

### Experiment 9: three IDs, six calls

For a list of IDs, `Select` is a short way to start the calls. It has a trap:

```csharp
class Program
{
    static int calls;

    static async Task Main()
    {
        int[] ids = [1, 2, 3];

        var lazy = ids.Select(id => LoadAsync(id));
        await Task.WhenAll(lazy);
        foreach (var task in lazy) await task;
        Console.WriteLine($"Select alone:   {calls} calls");

        calls = 0;
        var started = ids.Select(id => LoadAsync(id)).ToArray();
        await Task.WhenAll(started);
        foreach (var task in started) await task;
        Console.WriteLine($"With ToArray(): {calls} calls");
    }

    static async Task LoadAsync(int id)
    {
        calls++;
        await Task.Delay(100);
    }
}
```

**Predict.** There are three IDs. How many calls does each half make?

```text
Select alone:   6 calls
With ToArray(): 3 calls
```

`Select` doesn't run at once. It's a recipe that runs again **each time somebody reads the sequence**. `WhenAll` read it once, `foreach` read it a second time, and every call was made twice. `ToArray()` runs the recipe once and keeps the tasks. With payments instead of a counter, this mistake is expensive.

### Taking the first answers first

`WhenAll` gives you everything at the end. Sometimes you want to go on earlier.

**`Task.WhenAny`** is finished when the *first* task is finished. Its result is that task, and "finished" can also mean failed, so you still have to await it. The other tasks run on, because `WhenAny` stops nothing. In older code, you find `Task.WhenAny(work, Task.Delay(1000))` as a time limit. After one second, the program goes on, and so does the work. [Chapter 9](#9-timeouts-and-retries-when-nobody-answers) shows a limit that can stop it.

**`Task.WhenEach`**, available [since .NET 9](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wheneach), gives you each task as soon as it's finished. We ask three courier companies for an offer and show each one when it arrives:

```csharp
class Program
{
    static async Task Main()
    {
        Task<string>[] offers =
        [
            OfferAsync("Slow Post", 300),
            OfferAsync("Fast Bikes", 100),
            OfferAsync("City Vans", 200)
        ];

        await foreach (var offer in Task.WhenEach(offers))
            Console.WriteLine(await offer);
    }

    static async Task<string> OfferAsync(string company, int time)
    {
        await Task.Delay(time);
        return $"{company} answered after {time} ms";
    }
}
```

```text
Fast Bikes answered after 100 ms
City Vans answered after 200 ms
Slow Post answered after 300 ms
```

"Slow Post" was asked first and came last. The loop doesn't care about the order in which the calls started.

One name is easy to confuse with these: **`Task.WaitAll`** also waits for all tasks, but it blocks the thread. It belongs to the calls of chapter 4.

### When not to do it

- **The second call needs the result of the first.** If you need the customer's ID to load the orders, you must wait.
- **The calls share something that can do only one thing at a time.** The most important example is a `DbContext`, and [chapter 7](#7-dbcontext-one-query-at-a-time) is about it.
- **The calls use `HttpContext`.** It's [not made for several threads](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices), even while the request is running. Read what you need first, such as the path or the user, into normal variables, and start the parallel calls after that.
- **There are many calls.** Three are fine. With 5,000 orders in a list, `WhenAll` has no limit, because all the calls are started before it sees them. [Chapter 12](#12-limits-not-too-many-at-once) limits them.
- **The other side is already at its limit.** Calling five services together makes your page faster and gives those services more to do at the same moment.

**Remember:** Start independent calls first, then await them all.

### Check your understanding

**Check yourself 13.** Somebody writes `await Task.WhenAll(StockAsync(), PriceAsync());` in one line, without variables. Do the calls run together?

**Check yourself 14.** A page has to load a customer by email, and then the orders of that customer's ID. It also needs today's offers. What can run together?

**Check yourself 15.** Two methods each begin with `Thread.Sleep(1000)` and then await a short delay. You start both and use `WhenAll`. How long does it take?

## 6. Exceptions: where an error goes

Three calls run together now, and one day one of them fails. In normal code, an exception goes up to the method that made the call. But here, the calling method may have moved on long ago. Where does the exception go?

### The bad news is written on the slip

If the kitchen drops the plate, the news is written on the order slip, and whoever picks it up reads it. When an `async Task` method throws, .NET **stores the exception in the task**. The `await` takes it out and throws it again, at the place where you wait. So `try` and `catch` around an `await` work as in normal code.

This is true for the whole method, including its first line:

```csharp
class Program
{
    static async Task Main()
    {
        Task task = SaveAsync(null);
        Console.WriteLine("A");
        try { await task; }
        catch (ArgumentNullException) { Console.WriteLine("B"); }
    }

    static async Task SaveAsync(string? name)
    {
        ArgumentNullException.ThrowIfNull(name);
        await Task.Delay(100);
        Console.WriteLine("C");
    }
}
```

**Predict.** In which order are the letters printed, and which one is missing?

```text
A
B
```

`SaveAsync` failed at once, before any wait. Still, the call itself threw nothing, so "A" was printed. The exception came out at `await task`. If a wrong argument should fail right at the call, check it in a normal method, which then calls the `async` one.

### Experiment 10: two errors and one success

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
            foreach (var error in all.Exception!.InnerExceptions)
                Console.WriteLine($"In the task: {error.Message}");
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

**Predict.** Two of three calls fail. Which errors does the `catch` see? And does "Reviews finished" appear?

```text
Reviews finished
Caught: Stock failed
In the task: Stock failed
In the task: Price failed
```

- **`await` throws only one exception,** but the task of `WhenAll` keeps all of them. That's why the program stores it in the variable `all`. If you only log the exception that you caught, the second error is never seen.
- **`WhenAll` waits for everybody.** "Reviews finished" comes first, because the `await` throws only when the last call is over, although "Stock" failed much earlier. If one of the calls hangs for 30 seconds, you see the error after 30 seconds.

### When one part may fail

A product page without reviews is still useful, and a page without a price isn't. That's a decision about the shop, so ask somebody who knows it. If a part may be missing, handle its error inside the call:

```csharp
class ProductPage
{
    async Task<int> GetReviewsOrZeroAsync()
    {
        try
        {
            return await GetReviewsAsync();
        }
        catch (HttpRequestException ex)
        {
            _log.LogWarning(ex, "Reviews are not available");
            return 0;
        }
    }
}
```

`Task.WhenAll` now sees a successful task, and the page is shown. Don't leave out the log line. Without it, the reviews can be missing for weeks before somebody notices.

### Stop the others at the first error

Sometimes the other results are worthless after one error. Then the remaining calls should stop early. They need a common signal for this, called a `CancellationTokenSource`. [Chapter 8](#8-cancellation-the-customer-leaves) explains it properly. Here it's enough to know that `Cancel` sends the signal, and that the methods which received its `Token` can hear it.

```csharp
class Program
{
    static async Task Main()
    {
        using var others = new CancellationTokenSource();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            await Task.WhenAll(
                CallAsync("Reviews", 5000, works: true, others),
                CallAsync("Stock", 100, works: false, others));
        }
        catch (InvalidOperationException ex)
        {
            var time = clock.Elapsed.TotalSeconds;
            Console.WriteLine($"{ex.Message} after {time:0.0} s");
        }
    }

    static async Task CallAsync(
        string name, int time, bool works, CancellationTokenSource others)
    {
        try
        {
            await Task.Delay(time, others.Token);
            if (!works) throw new InvalidOperationException($"{name} failed");
        }
        catch (InvalidOperationException)
        {
            others.Cancel();                      // tell the other calls
            throw;
        }
    }
}
```

"Reviews" would have needed five seconds, and "Stock" failed after 0.1:

```text
Stock failed after 0.1 s
```

Two tasks ended badly here: "Stock" failed, and "Reviews" was cancelled. When at least one task has failed, `WhenAll` reports the failure, so the `catch` sees the real reason.

### return await, or return the task?

If a method only passes a task on, you can leave out `async` and `await` and return the task directly. In this program, that breaks something:

```csharp
class Connection : IDisposable
{
    private bool _closed;
    public void Dispose() => _closed = true;

    public async Task<int> ReadAsync()
    {
        await Task.Delay(100);
        return _closed ? throw new ObjectDisposedException("Connection") : 5;
    }
}

class Program
{
    static async Task Main()
    {
        Console.WriteLine($"With await:    {await GoodAsync()}");
        try { await BadAsync(); }
        catch (Exception e) { Console.WriteLine($"Without await: {e.GetType().Name}"); }
    }

    static async Task<int> GoodAsync()
    {
        using var connection = new Connection();
        return await connection.ReadAsync();
    }

    static Task<int> BadAsync()
    {
        using var connection = new Connection();
        return connection.ReadAsync();            // closes before the answer
    }
}
```

```text
With await:    5
Without await: ObjectDisposedException
```

`BadAsync` starts the reading and returns the unfinished task. With its `return`, the `using` block ends and closes the connection. A moment later, the reading wants to go on with a closed connection. `GoodAsync` stays inside the block until the reading is finished.

A `try` block has the same trap: its `catch` misses every error that comes after the `return`. **Recommendation:** write `return await` by default. Return the task directly only in very simple methods that pass something through.

### async void: an order without a slip

A method can also be `async void`. Then there is no slip, and the bad news has nowhere to go.

```csharp
class Program
{
    static async Task Main()
    {
        try
        {
            _ = SendMailAsync();                  // a task that nobody awaits
            await Task.Delay(500);
            Console.WriteLine("Forgotten task: no error to see");

            SendMail();                           // async void
            await Task.Delay(500);
            Console.WriteLine("This line is never printed");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Caught: {ex.Message}");
        }
    }

    static async Task SendMailAsync()
    {
        await Task.Delay(100);
        throw new Exception("The mail server is down");
    }

    static async void SendMail()
    {
        await Task.Delay(100);
        throw new Exception("The mail server is down");
    }
}
```

**Predict.** Two methods fail, with a `try` around both. What does the program print?

```text
Forgotten task: no error to see
Unhandled exception. System.Exception: The mail server is down
   at Program.SendMail()
   ...
```

The first failure is silent: nobody looked at the task that holds the error. The second one **ends the whole program**. The `catch` didn't help, because it only sees what its own code throws, or what comes out of an `await`. When `SendMail` failed, `Main` had long passed the call. There was no task to store the exception in, so .NET threw it on a pool thread, and [an unhandled exception there ends the process](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool#exceptions-in-thread-pool-threads). On a web server, every running request goes with it.

Even an exception in the first line of an `async void` method [doesn't reach its caller](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/common-async-bugs). Use it only for an event handler in a desktop application, with a `try` and `catch` inside.

### async void in disguise

`List<T>.ForEach` expects a method that returns nothing, so an `async` lambda becomes `async void`:

```csharp
class Program
{
    static async Task Main()
    {
        var orders = new List<int> { 1, 2, 3 };
        orders.ForEach(async id => await SaveAsync(id));
        Console.WriteLine("ForEach is done");
        await Task.Delay(500);
        foreach (var id in orders) await SaveAsync(id);
        Console.WriteLine("foreach is done");
    }

    static async Task SaveAsync(int id)
    {
        await Task.Delay(100 * id);
        Console.WriteLine($"  order {id} saved");
    }
}
```

```text
ForEach is done
  order 1 saved
  order 2 saved
  order 3 saved
  order 1 saved
  order 2 saved
  order 3 saved
foreach is done
```

`ForEach` was "done" before a single order was saved. A normal `foreach` with `await` does what you mean. The same thing happens wherever a method expects a function that returns nothing, such as `Parallel.ForEach` or a `Timer`. Look at the parameter: `Func<Task>` is safe, because the receiver gets the task, and `Action` is a warning sign.

**Remember:** A task carries the error to whoever awaits it. With `async void`, nobody can.

### Check your understanding

**Check yourself 16.** In a `WhenAll`, one call fails after 0.1 seconds, and another never ends. When does your `catch` run?

**Check yourself 17.** A `try` stands around `SaveAsync();` without `await`. The saving fails later. What does the `catch` do?

**Check yourself 18.** A timer calls `async _ => await CleanUpAsync()`. The clean-up fails, and the application is gone. Why?

## 7. DbContext: one query at a time

You've learned to start independent calls together. A report needs the number of orders and their total, which are two independent queries. So it looks right to do the same here:

```csharp
class OrderReport(ShopDb db)
{
    public async Task LoadAsync()
    {
        var count = db.Orders.CountAsync();
        var total = db.Orders.SumAsync(order => order.Total);
        await Task.WhenAll(count, total);            // don't do this
    }
}
```

`ShopDb` is a `DbContext` of Entity Framework Core, the object through which the shop talks to its database.

### Experiment 11: the same report, 100 times

**Predict.** We call an endpoint with this code 100 times, one after another, against a PostgreSQL database. How often does it work?

**Observe.**

```text
97 x A second operation was started on this context instance before a previous
     operation completed
 3 x worked
```

In the other three requests, the first query was probably finished before the second one started. That makes this mistake dangerous. With a fast database on your own computer, it can pass a test and then fail for customers.

### Why the object refuses

A `DbContext` holds one connection to the database, and it keeps a list of the objects that it has loaded. Two operations at once would use the same connection and change the same list. So it is [made for one operation at a time](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues). When it notices a second one, it throws this exception. Microsoft warns that it doesn't notice every case, and that the data can then be wrong without an error.

Async didn't cause this, and it can't solve it. `await` frees the *thread* while the query runs. It says nothing about whether the *object* can do two things. An object that several callers may use at the same moment is called **thread-safe**, and a `DbContext` isn't. A waiter can leave after giving the slip to the kitchen, but two waiters can't write on one order pad at the same moment.

### Three ways out

**Await each query before you start the next.** This is the normal way. The parameter `stop` is a token as in chapter 6, and the next chapter explains why each query gets it.

```csharp
class OrderReport(ShopDb db)
{
    public async Task LoadAsync(CancellationToken stop)
    {
        var count = await db.Orders.CountAsync(stop);
        var total = await db.Orders.SumAsync(order => order.Total, stop);
    }
}
```

**Ask one better question.** Two numbers from the same table don't need two queries. One query can return both, and it's faster than any clever use of tasks:

```csharp
class OrderReport(ShopDb db)
{
    public async Task LoadAsync(CancellationToken stop)
    {
        var both = await db.Orders
            .GroupBy(order => 1)                      // all orders in one group
            .Select(all => new
            {
                Count = all.Count(),
                Total = all.Sum(order => order.Total)
            })
            .FirstOrDefaultAsync(stop);               // null if there are none
    }
}
```

**Give each query its own context,** if both are slow and can't be joined. An `IDbContextFactory`, which you register with `AddDbContextFactory`, creates them:

```csharp
class OrderReport(IDbContextFactory<ShopDb> factory)
{
    public async Task LoadAsync(CancellationToken stop)
    {
        await using var db1 = await factory.CreateDbContextAsync(stop);
        await using var db2 = await factory.CreateDbContextAsync(stop);

        var count = db1.Orders.CountAsync(stop);
        var total = db2.Orders.SumAsync(order => order.Total, stop);
        await Task.WhenAll(count, total);
    }
}
```

The third way has a price. One request now takes two database connections at the same moment, and the next section shows why that matters. The two queries don't share a transaction, so an order that arrives in between can be in one number and not in the other. And an object that one context loaded isn't tracked by the other.

### The other limit: database connections

Opening a connection to a database is slow, so the database driver keeps a group of open connections, the **connection pool**. A query borrows one and gives it back at the end. The pool has a maximum, often 100 by default.

If all connections are out, the next query waits for one, and after a time limit it fails. With `await`, no thread is blocked meanwhile, so nothing in the thread pool looks wrong. After a move to `async`, this is often the next limit that you meet, because many more requests now get as far as the database. So keep a context open only as long as you need it, and don't wait for another service while a transaction is open.

### The same mistake, better hidden

This line looks harmless:

```csharp
await Task.WhenAll(orders.CountAsync(stop), customers.CountAsync(stop));
```

`orders` and `customers` are two different services, and each uses "its own" context. But `AddDbContext` registers the context as **scoped** by default, which means one object for each request. Both services were created for the same request, so both hold **the same** `DbContext`, and the exception is back. The guide about [dependency injection](../dependency-injection.md#6-scopes-one-set-of-objects-for-each-request) explains scopes in detail.

A forgotten `await` leads to the same place. The first query is still running when the next line starts another one.

**Remember:** Async frees the thread. It doesn't make an object ready for two callers. On one `DbContext`, await each query before you start the next.

### Check your understanding

**Check yourself 19.** Two customers open the same page at the same moment, and both requests query the database. Is that a problem?

**Check yourself 20.** Two calls with the same `HttpClient` may run together, and two queries on the same `DbContext` may not. What do you have to know about an object before you share it like this?

## 8. Cancellation: the customer leaves

A guest orders and then leaves the restaurant. The kitchen doesn't know, and cooks the whole menu for an empty table. On a web server, this happens all the time. Somebody closes the browser or clicks on another page, and the server goes on working for nobody.

### Experiment 12: a report for nobody

A report has four parts, half a second each:

```csharp
app.MapGet("/report-stop", async (CancellationToken stop) =>
{
    for (var part = 1; part <= 4; part++)
    {
        await Task.Delay(500, stop);         // stands for a query
        Console.WriteLine($"part {part} is ready");
    }
    return "report";
});
```

A second endpoint was the same, but without `CancellationToken` and `stop`.

**Predict.** The customer leaves after 1.2 seconds. How many parts does each version prepare?

**Observe.**

| Version | Parts that the server prepared |
| --- | --- |
| Without the token | 1, 2, 3 and 4 |
| With the token, as above | 1 and 2 |

### What happens inside

1. ASP.NET Core sees the parameter of type `CancellationToken` and [fills it with the token of the request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding), `HttpContext.RequestAborted`. This works in controllers, too.
2. The customer closes the connection. ASP.NET Core notices it and marks the token as cancelled.
3. `Task.Delay` was given the token and listens to it. It ends early, and its task is cancelled.
4. The `await` throws an `OperationCanceledException`, and this ends our method like any other exception.

Two objects are involved. The **`CancellationTokenSource`** gives the signal, and only its owner can do that. The **`CancellationToken`** is what you pass to others, and it only lets them listen. For the request, ASP.NET Core owns the source.

### The token is only a request

Nothing in this chain stops a method from outside. The token is a message, and the code that receives it has to look. This is called **cooperative cancellation**. Code that never looks runs to its end.

Why doesn't .NET simply stop the thread? Because the thread could be in the middle of something. It may hold a lock, or it has changed one of two objects that belong together. The rest of the program would go on with broken data. With a token, the code itself chooses the points where stopping is safe. And while an async operation waits, there is no thread to stop anyway.

So you have to pass the token on, all the way down:

```csharp
class OrderPage(ShopDb db, HttpClient http)
{
    public async Task<string> LoadAsync(CancellationToken stop)
    {
        var count = await db.Orders.CountAsync(stop);
        using var answer = await http.GetAsync("/price/7", stop);
        answer.EnsureSuccessStatusCode();         // 404 or 500 is no price
        var price = await answer.Content.ReadAsStringAsync(stop);
        return $"{count} orders, price {price}";
    }
}
```

If one method in the middle has no such parameter, nothing below it can be stopped.

In a loop that calculates, there is nothing to await. There, your code has to check the token itself, in each round or every thousand rounds: `stop.ThrowIfCancellationRequested();`. The check is cheap.

### When not to stop

Loading a report can stop at any point, because nothing has changed. Buying is different:

1. Charge the card.
2. Save the order.

If the customer leaves between these steps and the token stops step 2, the card is charged, and there is no order. From the moment when something important has begun, the work must be finished, whether the customer is still there or not:

```csharp
class Checkout(IBank bank, IOrderStore orders)
{
    public async Task BuyAsync(Order order, CancellationToken stop)
    {
        stop.ThrowIfCancellationRequested();      // the last chance to leave

        // From here on, the customer's token is not passed on any more.
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await bank.ChargeAsync(order, limit.Token);
        await orders.SaveAsync(order, CancellationToken.None);
    }
}
```

This helps when the *customer* leaves. Two gaps are still open. The bank may need longer than our 30 seconds, or the *server* may crash between the two steps. In both cases, the card may be charged without an order. To close them, the shop has to write something down *before* it pays, and [chapter 9](#9-timeouts-and-retries-when-nobody-answers) shows what.

### A cancelled request is not a failure

A customer who leaves isn't a fault of your server. If every `OperationCanceledException` is logged as an error, the real errors drown among them. If you write your own error logging, catch this case first:

```csharp
class PageLoader(ILogger<PageLoader> log)
{
    async Task TryLoadAsync(CancellationToken stop)
    {
        try
        {
            await LoadAsync(stop);
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            log.LogInformation("The request was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            log.LogError(ex, "The page could not be loaded");
            throw;
        }
    }
}
```

Do this in one central place, so that you don't repeat it in each endpoint. If you use the exception handler of ASP.NET Core, `app.UseExceptionHandler()`, it already does so: it [treats an aborted request separately](https://github.com/dotnet/aspnetcore/blob/release/10.0/src/Middleware/Diagnostics/src/ExceptionHandler/ExceptionHandlerMiddlewareImpl.cs) and sets status 499 if nothing has been sent yet.

**Remember:** A token is a request to stop, and it works only where it's passed on. Stop reading early, but finish what has changed something.

### Check your understanding

**Check yourself 21.** An endpoint takes a `CancellationToken` and calls `db.Orders.ToListAsync()`. The customer leaves. What happens to the query?

**Check yourself 22.** You cancel a call to the bank while it's running. Was the card charged?

**Check yourself 23.** A method gets a token, passes it nowhere, and calculates for ten seconds. What does cancelling do?

## 9. Timeouts and retries: when nobody answers

The customer is still there, but the shipping company doesn't answer. No error arrives, and nothing happens at all. How long will the page wait?

If you use `HttpClient` and set nothing, the answer is [100 seconds](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout). No customer waits that long. The requests that do wait keep their memory and their connections, and new ones arrive every second. Every call to another system needs a time limit that you have chosen yourself.

### A limit for one call

A guest may say: "If it takes more than ten minutes, I'll have only a coffee." In .NET, a time limit is a token that cancels itself. The page still wants to listen to the customer as well, so there are two reasons to stop. `CreateLinkedTokenSource` joins them into one token.

```csharp
class Program
{
    static async Task Main()
    {
        using var customer = new CancellationTokenSource();
        Console.WriteLine($"Too slow: {await PriceOrDefaultAsync(customer.Token)}");

        customer.CancelAfter(500);                // the customer leaves
        try
        {
            await PriceOrDefaultAsync(customer.Token);
        }
        catch (OperationCanceledException ex)
        {
            Console.WriteLine($"Customer left: {ex.GetType().Name}");
        }
    }

    static async Task<string> PriceOrDefaultAsync(CancellationToken stop)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(stop);
        limit.CancelAfter(TimeSpan.FromSeconds(1));
        try
        {
            await Task.Delay(5000, limit.Token);  // the slow shipping company
            return "5 euros";
        }
        catch (OperationCanceledException) when (!stop.IsCancellationRequested)
        {
            return "price not available";         // our limit, not the customer
        }
    }
}
```

**Predict.** The shipping company needs five seconds. In the first call, our limit of one second is over first. In the second call, the customer leaves after half a second. What does the program print?

```text
Too slow: price not available
Customer left: TaskCanceledException
```

Look at the `when`. The same type of exception arrives in both cases, but they need different answers. If our limit was reached, the page goes on without a price. If the customer has left, nobody needs an answer, and the exception goes on up.

The `using` matters, too. A source with `CancelAfter` holds a timer, and a linked one is registered with its parent. Without `using`, both stay longer than needed.

### A limit for HttpClient

For a real call, there are two places for a limit. You can set `Timeout` once, and it applies to every call of this client:

```csharp
builder.Services.AddHttpClient<PriceClient>(client =>
{
    client.BaseAddress = new Uri("https://shipping.example");
    client.Timeout = TimeSpan.FromSeconds(2);
});
```

Or you pass a token with a limit, as in the program above, when one page needs a shorter time than the others: `await http.GetAsync("/price/7", limit.Token)`. Both can be used together, and the shorter one wins.

The limit of the client also reports a `TaskCanceledException`. To tell it from a real cancellation, look inside. In a test with a server that never answers, the timeout had a `TimeoutException` as its inner exception:

```text
TaskCanceledException inside: TimeoutException
```

### A limit for the whole request

ASP.NET Core can [set a limit for an endpoint](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts). You add it in two places, and then choose the time:

```csharp
builder.Services.AddRequestTimeouts();
// ...
app.UseRequestTimeouts();

app.MapGet("/slow", async (CancellationToken stop) =>
{
    await Task.Delay(3000, stop);
    return "done";
}).WithRequestTimeout(TimeSpan.FromSeconds(1));
```

We called this endpoint, and a second one that did the same work but **didn't use the token**:

```text
/slow: 504 after 1.0 s
/slow-deaf: 200 after 3.0 s
```

With the token, the customer gets status 504 after one second. Without it, the limit had no effect at all, and the customer waited three seconds for a normal answer. The middleware can only cancel the token, so the rule of the last chapter is still valid: it's a request to stop. It also means that a cancelled token no longer proves that the customer has left. Our own limit cancels the same one. If you try this yourself, start the program without a debugger, because the timeout doesn't trigger while one is attached.

**The limits must fit together.** If a page has three seconds and calls two services one after another, two limits of two seconds each are too long. The second call would be cut off by the limit of the page. Start with the time that the customer accepts, and divide it.

### After a timeout, you don't know what happened

When you stop waiting, the kitchen may still cook. You ask the bank to charge a card and stop waiting after two seconds. Perhaps the bank never got the request. Perhaps it charged the card, and only the answer was slow. **You can't know which one it was.**

### Experiment 13: the payment that ran twice

Here, the bank charges the card at once, but its first answer needs half a second. The shop waits only 0.2 seconds and then tries again. In the first run, every try gets a new key. In the second run, both tries send the key of the order.

```csharp
class Bank
{
    private readonly Dictionary<string, string> _done = new();
    public int Charged;                           // how often money was taken

    public async Task<string> PayAsync(string key, CancellationToken stop)
    {
        // The work goes on, even if the caller stops waiting.
        return await ChargeAsync(key).WaitAsync(stop);
    }

    private async Task<string> ChargeAsync(string key)
    {
        if (_done.TryGetValue(key, out var old)) return old;
        Charged++;
        _done[key] = "paid";
        await Task.Delay(Charged == 1 ? 500 : 10);    // the first answer is slow
        return "paid";
    }
}

class Program
{
    static async Task Main()
    {
        var bank = new Bank();
        await BuyAsync(bank, () => Guid.NewGuid().ToString());
        Console.WriteLine($"New key for each try, times charged:  {bank.Charged}");

        bank = new Bank();
        await BuyAsync(bank, () => "order-1001");
        Console.WriteLine($"One key for the order, times charged: {bank.Charged}");
    }

    static async Task BuyAsync(Bank bank, Func<string> getKey)
    {
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            using var limit = new CancellationTokenSource(200);
            try
            {
                var answer = await bank.PayAsync(getKey(), limit.Token);
                Console.WriteLine($"  try {attempt}: {answer}");
                return;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"  try {attempt}: no answer in time");
            }
        }
    }
}
```

**Predict.** In both runs, the customer sees that the second try worked. How often is the card charged?

```text
  try 1: no answer in time
  try 2: paid
New key for each try, times charged:  2
  try 1: no answer in time
  try 2: paid
One key for the order, times charged: 1
```

From the shop's side, the two runs look exactly the same. On the customer's bank statement, they don't. The bank could only protect the customer when it was able to recognise that both tries meant the same payment.

An operation that has the same effect when it's done twice is called **idempotent**. Reading is idempotent by nature, and so is "set the status to paid". "Take 20 euros" isn't. The key makes it idempotent, and therefore it's called an **idempotency key**. Three conditions belong to it:

- The *caller* creates it, once for each payment and not once for each try.
- It's saved **before** the first try. If the server crashes in the middle, the next start finds the key and can ask again without a second payment.
- The other side has to support it. A key that the bank ignores protects nothing.

Now the gaps of chapter 8 can be closed, too. The shop buys in these steps:

1. In one database step, change the order from "new" to "payment started", and save a new key with it. If the order was already started or paid, stop here. This also catches a double click.
2. Charge the card with this key.
3. Only a clear "yes" makes the order "paid", and only a clear "no" makes it "refused".
4. After a timeout or a crash, the order is still "payment started". A worker looks for such orders every few minutes and asks the bank again **with the same key**, until the answer is clear. Meanwhile, tell the customer "in progress", because "failed" may be wrong.

Ask the bank how long it remembers a key. Stripe, for example, may [remove keys after 24 hours](https://docs.stripe.com/api/idempotent_requests), and the same key would then be a new payment. An order that has been open for longer must be looked up at the bank or checked by a person.

### Trying again without doing harm

Many failures are over after a moment, so a second try is often right. Four rules keep it from making things worse:

1. **Repeat only what is safe to repeat.** The standard resilience handler for `HttpClient` makes [up to three retries, by default for all HTTP methods, including POST](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience). If a POST isn't safe to repeat, switch that off with `DisableForUnsafeHttpMethods()`.
2. **Repeat only what can change.** A timeout or a status 503 may be over in a second. A wrong password won't be.
3. **Wait longer each time, and add a little randomness.** If a service was overloaded and a thousand clients come back at the same moment, they push it down again.
4. **Stop at some point,** and count the time of all tries against the limit of the page. Three tries of two seconds each are six seconds for the customer.

**Remember:** Choose a time limit for every call to another system. A timeout means "I stopped waiting", and it doesn't mean "it didn't happen".

### Check your understanding

**Check yourself 24.** A page has a limit of 3 seconds. It calls two services one after another, each with a limit of 2 seconds. The first answers after 1.9 seconds. How long may the second one take?

**Check yourself 25.** A payment timed out, and the server creates a new key for the second try "to be on the safe side". What is wrong with that?

**Check yourself 26.** Why should an endpoint that saves an order think about repeats, even if your own code never retries?

## 10. Work after the answer: background jobs

After an order, the shop sends a mail. The mail server needs two seconds, and the customer shouldn't wait for it. The order itself is safe already. The tempting line is this one:

```csharp
_ = SendMailAsync(order);        // start it and forget it
return Results.Ok();
```

This is called **fire and forget**. In the restaurant, somebody shouts an order through the door without a slip and hopes that the kitchen has heard it.

### Three things that go wrong

**The error is lost.** Chapter 6 showed it: a task that nobody awaits fails silently. When the garbage collector removes such a task, .NET raises the event `TaskScheduler.UnobservedTaskException`. It comes too late to repair anything, so it's only useful for the log.

**The request is over.** At the end of a request, ASP.NET Core disposes the scoped services of that request, such as the `DbContext`. The forgotten work still holds them. We tried it with a query half a second after the answer:

```text
ObjectDisposedException: Cannot access a disposed context instance
```

`HttpContext` is just as dangerous, because [it belongs to the request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices), and ASP.NET Core can use the object again for somebody else.

**The server stops.** At the next release, the process ends. Nobody knows about the unfinished mail, so nobody waits for it, and nobody sends it later.

`Task.Run(() => SendMailAsync(order))` without an `await` has the same three problems. It only starts them on another thread.

### A box for later work

A better way is a box beside the kitchen door. The waiter drops a note into it, and one person takes the notes out and handles them, one by one. In .NET, the box is a `Channel`, and the person is a `BackgroundService`.

```mermaid
flowchart TD
    A[Request: save the order] -->|order number| B[(Channel, 100 places)]
    A --> C[Answer 202 to the customer]
    B --> D[BackgroundService]
    D -->|its own scope for each job| E[Mail server]
```

*The customer waits only until the number is in the box. The worker has its own time, its own errors and its own services.*

The endpoint writes the number of the order and answers with status 202, which means "accepted, but not yet done":

```csharp
builder.Services.AddSingleton(Channel.CreateBounded<int>(100));
builder.Services.AddHostedService<MailWorker>();

app.MapPost("/order/{id}", async (int id, Channel<int> queue) =>
{
    // The order is saved by now. Only its number goes into the box.
    await queue.Writer.WriteAsync(id);
    return Results.Accepted();
});
```

There is no token here on purpose. The order has been saved, so the note must be written even if the customer has just left. It's the rule from chapter 8.

The worker runs as long as the application:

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
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                Console.WriteLine($"order {orderId}: {e.Message}");
            }
        }
    }
}
```

We sent three orders, and the mail server failed for the second one. All three customers got their 202, and the worker printed:

```text
order 1: mail sent
order 2: The mail server is down
order 3: mail sent
```

### Why each part is there

- **Only the number goes into the box.** The order object may belong to the `DbContext` of the request, which will soon be closed. With the number, the worker reads the current state.
- **The box has 100 places.** Without a limit, it would grow until the memory is full if the worker is slower than the customers. When the box is full, `WriteAsync` waits by default until there is room. So the pressure goes back to the caller, which is called **backpressure**. If the customer shouldn't wait there, `TryWrite` returns `false` at once, and you can answer with status 503.
- **`await foreach` waits for the next note** without holding a thread. [Chapter 14](#14-async-streams-one-item-after-another) explains this loop.
- **The `try` is inside the loop.** One failed mail must not end the worker. The `when` lets one exception through: the cancellation at shutdown, which *should* end the loop. If any other exception leaves `ExecuteAsync`, [.NET logs it and stops the whole application](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling) by default. That sounds hard, but a worker that dies silently is worse.

In our run, the mail of order 2 was only written to the log, and nobody sent it later. For a real shop, try again a few times with growing pauses. If it still fails, put the job aside in a place where somebody can look at it. Message queues have this built in, under the name *dead-letter queue*.

### If the job needs a DbContext

The worker lives as long as the application, and a `DbContext` should live only for one job. So each job gets a **scope** of its own, takes the context from it, and lets it be closed at the end:

```csharp
class MailJob(IServiceScopeFactory scopes)
{
    public async Task RunAsync(int orderId, CancellationToken stop)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
        var order = await db.Orders.FindAsync([orderId], stop);
        if (order is null) return;                // deleted in the meantime
        await Mail.SendAsync(order.Id, stop);
    }
}
```

Register it with `AddSingleton<MailJob>()`, and add it to the constructor of the worker. In the loop, `await job.RunAsync(orderId, stop);` then takes the place of `Mail.SendAsync`.

### Experiment 14: the server stops in the middle

This small application accepts five orders. Each mail needs 0.2 seconds, and after half a second the application is told to stop. We run it twice. The first time, the worker passes `stop` to the mail as well. The second time, a mail that has begun is always finished.

The class `Host` belongs to ASP.NET Core, so this program needs a web project or a worker project.

```csharp
using System.Threading.Channels;

var finishMail = args.Contains("finish");
var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton(Channel.CreateBounded<int>(100));
builder.Services.AddHostedService(services => new MailWorker(
    services.GetRequiredService<Channel<int>>(), finishMail));
using var app = builder.Build();
await app.StartAsync();

var queue = app.Services.GetRequiredService<Channel<int>>();
for (var order = 1; order <= 5; order++) await queue.Writer.WriteAsync(order);
Console.WriteLine("5 orders accepted");

await Task.Delay(500);
Console.WriteLine("the server stops");
await app.StopAsync();
Console.WriteLine($"still in the queue: {queue.Reader.Count}");

class MailWorker(Channel<int> queue, bool finishMail) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        var mailToken = finishMail ? CancellationToken.None : stop;
        await foreach (var order in queue.Reader.ReadAllAsync(stop))
        {
            await Task.Delay(200, mailToken);     // stands for sending a mail
            Console.WriteLine($"  mail {order} sent");
        }
    }
}
```

**Predict.** How many mails are sent in each run?

**Observe.** First with the token, and then without it:

```text
5 orders accepted
  mail 1 sent
  mail 2 sent
the server stops
still in the queue: 2
```

```text
5 orders accepted
  mail 1 sent
  mail 2 sent
the server stops
  mail 3 sent
  mail 4 sent
  mail 5 sent
still in the queue: 0
```

In the first run, the third mail was cancelled while it was being sent. The exception left the loop, and two orders stayed in the box. When the process ends, all three are gone, although three customers were told "accepted".

In the second run, `stop` was cancelled as well, and still the worker emptied the box. `ReadAllAsync` checks the token only when it has to *wait* for a new item, and items were already there. Don't rely on this. The host [waits up to 30 seconds by default](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services) for its services, and after that the process ends in any case. And if the server loses power, no token is cancelled at all.

**Recommendation:** finish the mail that you have begun, with a short time limit of its own, and leave the loop before the next one with `if (stop.IsCancellationRequested) break;`. What is still in the box then has to be saved somewhere else, and that's the next question.

### When a job must never be lost

The box stands in the memory of one process. For a mail with a discount code, that may be good enough. For an invoice, it isn't. Then the job has to be saved outside the process **before** the customer gets the answer: in a table of the database, or in a message queue.

There is one more gap. If the shop first saves the order and then sends a message to the queue, it can crash between the two. If both are written to the *same* database in *one* transaction, either both are there or neither. A worker then reads the table and sends what is open. This is the **outbox pattern**.

It has a price as well. If the worker stops after sending and before marking the mail as sent, the mail is sent again after the restart. You can choose between "maybe never" and "maybe twice", and for most work "maybe twice" is better. The receiver then has to recognise repeats, which is the idempotency of chapter 9 again.

### Work that repeats

Some work has no customer at all, such as deleting old baskets every hour. It also belongs in a `BackgroundService`, with a `PeriodicTimer`:

```csharp
class CleanUp(IServiceScopeFactory scopes, ILogger<CleanUp> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stop))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                // ... delete the old baskets, with the token
            }
            catch (Exception ex) when (!stop.IsCancellationRequested)
            {
                log.LogError(ex, "The clean-up failed");
            }
        }
    }
}
```

The loop waits for the next hour without a thread, and two rounds never overlap, because one has to end before the next can begin. If the shop runs on three servers, each of them cleans up. That may be harmless here. A daily invoice mail needs one place that decides who does it, for example a row in the database.

### Two changes that older articles don't know

- Before .NET 10, the part of `ExecuteAsync` in front of its first `await` ran while the application was starting, and a slow first part held up the other services. [From .NET 10 on](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/10.0/backgroundservice-executeasync-task), all of `ExecuteAsync` runs on a background thread. Work that must be finished before the application starts belongs in `StartAsync`.
- When a failed worker stops the application, the process [usually ends with exit code 0](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure) before .NET 11. Zero means success, so a tool that only restarts after a failure does nothing. Set an exit code for failure yourself.

**Remember:** Work that outlives the request needs a home of its own, with its own error handling, its own services and, if it matters, its own storage.

### Check your understanding

**Check yourself 27.** A customer got status 202, and then the server crashed. Will the mail be sent?

**Check yourself 28.** The worker creates one scope in front of the loop and uses its `DbContext` for every job. What happens after some days?

**Check yourself 29.** The mail server needs two seconds for each mail, and the shop gets two orders per second. What happens to the box with 100 places?

## 11. Race conditions: one helmet left

Chapter 3 said that a few requests can be in progress at the same time. Now two of them want the same thing.

One helmet is left in the shop. Three customers click "buy" at the same moment. In the restaurant, one waiter looks into the fridge for the first guest and sees the last dessert. The guest looks for some money, and meanwhile the waiter serves a second guest: a look into the fridge, and the dessert is still there. A third guest gets the same answer. Then all three pay.

### Experiment 15: three customers, one helmet

```csharp
class Program
{
    static int helmets;
    static readonly SemaphoreSlim door = new(1, 1);

    static async Task Main()
    {
        helmets = 1;
        var open = await Task.WhenAll(BuyAsync(), BuyAsync(), BuyAsync());
        Console.WriteLine($"Without a door: {open.Count(sold => sold)} sold");

        helmets = 1;
        var safe = await Task.WhenAll(SafeAsync(), SafeAsync(), SafeAsync());
        Console.WriteLine($"With a door:    {safe.Count(sold => sold)} sold");
    }

    static async Task<bool> BuyAsync()
    {
        if (helmets == 0) return false;           // 1. look
        await Task.Delay(100);                    // 2. charge the card
        helmets--;                                // 3. take it
        return true;
    }

    static async Task<bool> SafeAsync()
    {
        await door.WaitAsync();                   // one at a time
        try { return await BuyAsync(); }
        finally { door.Release(); }
    }
}
```

**Predict.** How many helmets are sold in each version?

```text
Without a door: 3 sold
With a door:    1 sold
```

Look at `BuyAsync` step by step. The first customer checks the stock, sees 1, and pauses at the payment. Now the thread is free, and the second customer checks. The stock is still 1, because nobody has taken the helmet yet. The third customer sees the same. After the payment, all three reduce the stock. It's now minus 2, and two customers have paid for a helmet that doesn't exist.

This is a **race condition**: the result depends on who happens to come first. Notice that no two threads had to run at the same instant. The gap was the `await` between *looking* and *taking*. **Every `await` is a moment in which the world can change.** What you checked before it may not be true after it.

### The door

`SafeAsync` puts a door in front of the critical part. `new SemaphoreSlim(1, 1)` lets one in at a time. The others wait at `WaitAsync`. This isn't the kitchen door of chapter 1, where waiters stood around: whoever waits here has left a slip, is called when it's their turn, and holds no thread. The `finally` opens the door again, even after an error. If you forget it, everybody else waits for ever, and problem 6 in [chapter 18](#18-problems-from-production) shows how to find such a case.

`WaitAsync` stands *before* the `try` for a reason. If the waiting itself is cancelled, you never got in, and then `finally` must not open the door.

### Why not lock?

C# has a simpler tool, `lock`. It also lets only one in, but the others *stand and wait*, so their threads are blocked. For a few quick lines, that doesn't matter. The compiler refuses an `await` inside it:

```text
error CS1996: Cannot await in the body of a lock statement
```

A `lock` belongs to a *thread*. The thread that closed it must open it. After an `await`, the method may go on with another thread, and that one has no right to do so.

`SemaphoreSlim` has no owner. It only counts how many are inside, and nobody checks who gives the place back. This difference has a second effect:

```csharp
class Program
{
    static async Task Main()
    {
        var gate = new Lock();
        lock (gate)
            lock (gate)
                Console.WriteLine("lock: the same thread may enter twice");

        var door = new SemaphoreSlim(1, 1);
        await door.WaitAsync();
        var again = await door.WaitAsync(TimeSpan.FromSeconds(1));
        Console.WriteLine($"SemaphoreSlim: entered twice? {again}");
    }
}
```

```text
lock: the same thread may enter twice
SemaphoreSlim: entered twice? False
```

A `lock` recognises the thread that is already inside. `SemaphoreSlim` doesn't. If a method holds the door and calls a second method that wants the same door, it waits for itself for ever. We only got an answer here because of the time limit of one second. So keep the protected part small, and don't call unknown code from it.

### Without an await, there can still be a race

If there is no `await` in the critical part, the gap of the last example is gone. But two pool threads can still run the same line at the same instant. Even one short line isn't safe. Here, 1,000 tasks add 1,000 each to two counters:

```csharp
class Program
{
    static int plain, safe;

    static async Task Main()
    {
        await Task.WhenAll(Enumerable.Range(1, 1000).Select(_ => AddAsync()));
        Console.WriteLine($"count++:     {plain}");
        Console.WriteLine($"Interlocked: {safe}");
    }

    static async Task AddAsync()
    {
        await Task.Yield();                       // go on with a pool thread
        for (var i = 0; i < 1000; i++)
        {
            plain++;                              // read, add, write
            Interlocked.Increment(ref safe);      // the same in one step
        }
    }
}
```

```text
count++:     728429
Interlocked: 1000000
```

`plain++` looks like one step, but it's three: read the value, add one, write it back. If two threads read the same value, one of the additions is lost. In five runs, `plain` lost between 27 and 32 percent, and never the same number. `Interlocked` does all three as one step that can't be divided, and it was right each time.

### Which tool for which data?

| You share | Use | Why |
| --- | --- | --- |
| One number | `Interlocked` | One step, and very fast |
| Several values, without `await` | `lock`, with a private `System.Threading.Lock` | Simple, and the thread waits only for a moment |
| Several steps with an `await` between them | `SemaphoreSlim` | The others wait without a thread |
| Single dictionary calls | `ConcurrentDictionary` | Each single operation is safe |
| Data of several servers | The database | All of them see it |

A `ConcurrentDictionary` makes each *single* call safe, such as `TryAdd`. "Look, wait, then change" is still three steps with a gap in the middle. `System.Threading.Lock` [exists since .NET 9 and C# 13](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock). In older code, you see a private `object`. Often, the best protection is to share nothing.

### Two servers, two doors

The door is in the memory of **one** process. If the shop runs on three servers, each has its own door and its own number, and the last helmet can be sold three times. The decision has to be made where the shared data is. For the stock, that's the database:

```sql
UPDATE Products SET Stock = Stock - 1 WHERE Id = 7 AND Stock > 0;
```

Looking and taking are now one statement, and the database lets nobody in between. If it changed one row, the customer got the helmet. If it changed none, the helmet was sold out.

Some decisions don't fit into one statement. Then use a **version number**: read the row with its version, decide, and write only if the version is still the same. If somebody was faster, read again and decide again. EF Core supports this with a *concurrency token*. A lock in the database also works, but the others have to wait for it.

**And the payment?** Keep it out of the transaction, because it can take seconds, and the row would be locked all that time. *Reserve* the helmet in one short step, charge the card, and then confirm. If no confirmation comes, the reservation ends after some time.

**Remember:** Between looking and changing, an `await` opens a gap. Close it with one step that can't be divided, in the place that everybody shares.

### Check your understanding

**Check yourself 30.** You remove the `await` for the payment from `BuyAsync`, so the check and the change stand directly beside each other. Is it safe now?

**Check yourself 31.** The shop uses one door for all products. What does a customer who buys gloves notice?

**Check yourself 32.** `if (!prices.ContainsKey(city)) prices[city] = await AskAsync(city);` uses a `ConcurrentDictionary`. What can go wrong?

## 12. Limits: not too many at once

At night, the shop prints labels for 5,000 orders. The shipping company creates a label in 0.1 seconds. One after another, that takes more than eight minutes. With `Task.WhenAll`, all 5,000 calls start at once. What does the shipping company do then?

Perhaps it answers slowly, perhaps it refuses, and perhaps it blocks your account. On your own side, thousands of calls wait for connections and run into their time limits. "One" is too slow and "all" is too much, so you need a number in between.

### Experiment 16: ten orders in the kitchen

```csharp
class Program
{
    static int now, most;                         // calls in progress, and the peak
    static readonly Lock gate = new();

    static async Task Main()
    {
        var orders = Enumerable.Range(1, 200).ToList();
        await LabelAsync(0);                      // a first run, to warm up

        most = 0;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        await Task.WhenAll(orders.Select(id => LabelAsync(id)));
        Report("All at once:  ", clock);

        most = 0;
        clock.Restart();
        await Parallel.ForEachAsync(
            orders,
            new ParallelOptions { MaxDegreeOfParallelism = 10 },
            async (id, stop) => await LabelAsync(id, stop));
        Report("Ten at a time:", clock);
    }

    static async Task LabelAsync(int id, CancellationToken stop = default)
    {
        lock (gate) most = Math.Max(most, ++now);
        await Task.Delay(100, stop);              // the shipping company
        lock (gate) now--;
    }

    static void Report(string name, System.Diagnostics.Stopwatch clock) =>
        Console.WriteLine(
            $"{name} {clock.Elapsed.TotalSeconds:0.0} s, at most {most} at once");
}
```

**Predict.** Each call needs 0.1 seconds. How long do 200 labels take when at most ten calls run at the same time?

```text
All at once:   0.1 s, at most 200 at once
Ten at a time: 2.0 s, at most 10 at once
```

`Parallel.ForEachAsync` starts ten calls. When one is finished, it starts the next. 200 labels, ten at a time, make 20 rounds of 0.1 seconds.

"All at once" was faster here, because our shipping company is only a delay and never gets tired. A real one does. The limit gives up some of your speed so that the other side survives.

Know two details of `Parallel.ForEachAsync` before you use it:

- **Without a number, it uses [the number of processors](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync).** That makes sense for calculation. It says nothing about what another service can take, so always set `MaxDegreeOfParallelism` yourself.
- **After an error, it starts no new items** and cancels the token `stop`. For an import, you usually want the opposite: catch the error of each item, note the item's number, go on, and repeat only the failed ones later.

Don't use `Parallel.ForEach` with an `async` lambda. It expects an `Action`, so the lambda becomes `async void`, as in chapter 6. The loop ends at once, nothing is limited, and an error can end the process.

### How do you choose the number?

Ask the other side first, because they may have a rule. Otherwise calculate. With ten calls at a time and 0.1 seconds each, you get 10 ÷ 0.1 = 100 labels per second. Then measure while you raise the number slowly. At some point, each answer takes longer, and the number of labels per second stops growing. Beyond this point, more calls only make the queue on the other side longer, so stay below it.

A limit on calls *at the same time* isn't a limit on calls *per second*. If the answers get faster, the same ten places send more calls per second. If the partner allows "50 calls per second", you need a rate limiter from `System.Threading.RateLimiting`, such as `TokenBucketRateLimiter`.

### Experiment 17: one limit for all requests

`Parallel.ForEachAsync` limits one loop. But the product page is opened by 300 customers at once, and each request makes its own call. Now all requests together need one limit. We know the tool from chapter 11, and this time the door lets 20 in:

```csharp
class ShippingClient                              // one object for all requests
{
    private readonly SemaphoreSlim _places = new(20, 20);
    private readonly Lock _gate = new();
    private int _now;
    public int Most;                              // the highest number at once

    public async Task<string?> GetPriceAsync(CancellationToken stop)
    {
        if (!await _places.WaitAsync(TimeSpan.FromSeconds(1), stop))
            return null;                          // too many: refuse quickly
        try
        {
            lock (_gate) Most = Math.Max(Most, ++_now);
            await Task.Delay(400, stop);          // the shipping company
            return "5 euros";
        }
        finally
        {
            lock (_gate) _now--;
            _places.Release();
        }
    }
}

class Program
{
    static async Task Main()
    {
        var client = new ShippingClient();
        var answers = await Task.WhenAll(Enumerable.Range(0, 300)
            .Select(_ => client.GetPriceAsync(CancellationToken.None)));

        Console.WriteLine($"With a price: {answers.Count(a => a is not null)}");
        Console.WriteLine($"Refused:      {answers.Count(a => a is null)}");
        Console.WriteLine($"Most at once: {client.Most}");
    }
}
```

**Predict.** Each call needs 0.4 seconds, and nobody waits longer than one second for a place. How many of the 300 customers get a price?

```text
With a price: 60
Refused:      240
Most at once: 20
```

In one second, the 20 places can be used three times: at 0, at 0.4 and at 0.8 seconds. That makes 60 prices. The other 240 customers get a quick "no", and the page is shown without a shipping price.

Refusing 240 customers looks bad. Compare it with the alternative. Without the time limit, everybody waits, new customers arrive every second, and the queue grows until all of them give up. **A quick "no" for some is better than an endless wait for all.**

The object must be registered as a singleton. If each request had its own `ShippingClient`, each would have its own door. And as in chapter 11, the limit applies to one server. With three servers, the shipping company sees up to 60 calls.

### The same question 500 times

Sometimes the best limit is not to ask at all. The price for Delhi is the same for everybody, so the shop keeps it in memory. But what happens in the moment after a restart, when nothing is saved yet and 500 customers ask for it?

```csharp
using System.Collections.Concurrent;

class Program
{
    static int calls;
    static readonly ConcurrentDictionary<string, int> values = new();
    static readonly ConcurrentDictionary<string, Lazy<Task<int>>>
        tasks = new();

    static async Task Main()
    {
        var requests = Enumerable.Range(0, 500);
        await Task.WhenAll(requests.Select(_ => SaveValueAsync("Delhi")));
        Console.WriteLine($"Calls, saving the value: {calls}");

        calls = 0;
        await Task.WhenAll(requests.Select(_ => SaveTaskAsync("Delhi")));
        Console.WriteLine($"Calls, saving the task:  {calls}");
    }

    static async Task<int> SaveValueAsync(string city)
    {
        if (values.TryGetValue(city, out var price)) return price;
        price = await AskAsync(city);
        values[city] = price;
        return price;
    }

    static async Task<int> SaveTaskAsync(string city)
    {
        var shared = tasks.GetOrAdd(
            city, key => new Lazy<Task<int>>(() => AskAsync(key)));
        try
        {
            return await shared.Value;
        }
        catch when (shared.Value.IsFaulted || shared.Value.IsCanceled)
        {
            // the call itself failed: don't keep the error
            tasks.TryRemove(KeyValuePair.Create(city, shared));
            throw;
        }
    }

    static async Task<int> AskAsync(string city)
    {
        Interlocked.Increment(ref calls);
        await Task.Delay(200);                    // the shipping company
        return 5;
    }
}
```

**Predict.** How many calls does the shipping company get in each version?

```text
Calls, saving the value: 500
Calls, saving the task:  1
```

In the first version, all 500 look in memory, find nothing, and ask. It's the race from chapter 11 again, only without wrong data. This is called a **cache stampede**.

The second version keeps the *task* and not the value. The first customer puts a slip into the dictionary, and the other 499 find it and await the same slip. `Lazy` makes sure that the call starts only once, even if two threads create a slip at the same instant.

A failed task must not stay in memory, because everybody would get the old error. The `catch` removes it. Two more things are missing in this short example. A saved price needs an end date. And the shared call must not listen to the token of *one* customer, because the others still wait for it. A customer can stop only their own waiting, with `await shared.Value.WaitAsync(stop)`. The call itself goes on for the others, and the `when` keeps the shared task in memory, because it hasn't failed. .NET has `HybridCache`, which [solves the stampede for you within one server](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid).

**Remember:** `Task.WhenAll` has no limit. Choose one from what the other side can take, share it between all requests, and refuse quickly when it's full.

### Check your understanding

**Check yourself 33.** A page loads 30 pictures with `Parallel.ForEachAsync` and a limit of 10. At noon, 150 customers open it at the same moment. How many calls can run at once?

**Check yourself 34.** The partner has become slow, and each call needs 4 seconds instead of 0.4. How many of the 300 customers in experiment 17 get a price within their second of waiting?

**Check yourself 35.** You register `ShippingClient` as scoped by mistake. What changes?

## 13. Task.Run and work that calculates

So far, the kitchen did the work and the waiter only waited. Now a guest orders a salad that the **waiter has to make**. There is no slip to leave, and nobody else to do it. The waiter is busy until the salad is ready.

This is **CPU-bound** work: calculating, resizing a picture, creating a PDF. The opposite is the **I/O-bound** work of the earlier chapters, where your program waits for something outside. Here, `await` can't help, because there is nothing to wait for. People often try to repair it like this:

```csharp
app.MapGet("/cpu", () => Work());                        // calculates

app.MapGet("/cpu-run", async () => await Task.Run(() => Work()));
```

`Task.Run` puts the work into the queue of the pool and gives you a task for it. The endpoint awaits this task, so *its* thread is free. That sounds like the solution.

### Experiment 18: 100 requests that calculate

**Predict.** We send 100 requests at once to each page, on four processor cores. Does `Task.Run` help?

**Observe.**

| Page | Fastest | Middle | Slowest |
| --- | --- | --- | --- |
| `/cpu` | 0.1 to 2.3 s | 2.3 s | 2.3 to 2.4 s |
| `/cpu-run` | 0.1 to 0.3 s | 2.2 to 2.3 s | 2.3 to 2.4 s |

There is no difference that matters. The request was already running on a pool thread, and `Task.Run` gave the work to another one. One waiter hands the salad to another, and still one waiter is busy. The amount of work for the four cores stays the same. During the test, a simple `/ping` waited about two seconds in both cases.

So `Task.Run` in a request usually only adds a change of threads. It's worse around a *blocking* call, such as `Task.Run(() => LoadOrders())` with a synchronous query inside. The method then looks asynchronous, the next developer trusts it, and still a thread stands at the kitchen door.

### Where Task.Run is right

**In a desktop application.** There, one special thread draws the window. If it calculates, the window freezes. `Task.Run` moves the calculation to a pool thread, and the window stays alive. A web server has no such special thread.

**For parallel calculation inside one rare request.** If a report needs two long calculations, two tasks can use two cores and finish sooner. Those cores are then missing for the other customers. Test it with many users.

### What does help on a server

- **Do less.** Keep the result and use it again, or calculate it once at night.
- **Limit it.** Let only a few run at once, with the door from chapter 11. The other cores stay free.
- **Do it later.** Accept the job, answer with 202, and let a worker do it, as in chapter 10.
- **Do it elsewhere.** On a server of its own, the calculation can't slow down the shop.
- **Buy more processor.** For real calculation, this is an honest answer. For starvation, it isn't.

### Waiting or calculating?

Often you don't know which of the two makes something slow. Look at the processor while it runs. If a core is full, the code calculates. If the processor is idle and the work still takes a long time, the code waits. A profiler or a trace then shows the method.

Many operations have both parts. A report reads from the database, with `await`, and then creates a PDF, which holds a thread in any case. A few milliseconds of this can stay in the request. Several seconds belong in a worker.

### An older relative: StartNew

Older code uses `Task.Factory.StartNew`. It doesn't understand `async` lambdas:

```csharp
class Program
{
    static async Task Main()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        await Task.Run(async () => await Task.Delay(1000));
        Console.WriteLine($"Task.Run: {clock.Elapsed.TotalSeconds:0.0} s");

        clock.Restart();
        await Task.Factory.StartNew(async () => await Task.Delay(1000));
        Console.WriteLine($"StartNew: {clock.Elapsed.TotalSeconds:0.0} s");
    }
}
```

```text
Task.Run: 1.0 s
StartNew: 0.0 s
```

The outer task of `StartNew` means "the lambda has returned", and an `async` lambda returns at its first real wait. Nobody awaited the inner task with the delay. `Task.Run` unwraps it, so prefer that.

**Remember:** `await` helps when your program waits. When it calculates, a thread is busy, and `Task.Run` only decides which one.

### Check your understanding

**Check yourself 36.** A library has only a synchronous `Load()`. A colleague writes `await Task.Run(() => Load())` in an endpoint. Is a thread blocked?

**Check yourself 37.** A page needs 0.4 seconds of pure calculation. The server has four cores. About how many of these pages can it create per second?

## 14. Async streams: one item after another

The shop exports 500,000 orders. The endpoint loads them all into a list and then sends them. The customer sees nothing for a long time, and the server holds all the orders in memory. If three people export at the same moment, the memory may not be enough.

In the restaurant, five dishes are ordered. You can wait until all five are ready and carry them out together, or bring each one when it's ready. In the second case, the last dish comes no earlier, but the guests start to eat much sooner.

### Experiment 19: a list and a stream

`Task<List<Order>>` is the first way: one wait, then everything. `IAsyncEnumerable<Order>` is the second: a wait before *each* item. Here, both read the same five orders:

```csharp
async IAsyncEnumerable<int> ReadOrdersAsync()
{
    for (var order = 1; order <= 5; order++)
    {
        await Task.Delay(400);         // stands for reading from a database
        yield return order;            // hand over this one, then go on
    }
}

app.MapGet("/list", async () =>
{
    var orders = new List<int>();
    await foreach (var order in ReadOrdersAsync()) orders.Add(order);
    return orders;
});

app.MapGet("/stream", () => ReadOrdersAsync());
```

**Predict.** Each order needs 0.4 seconds. When does the client get the first one, and when the last?

**Observe.**

| Page | First order | Last order |
| --- | --- | --- |
| `/list` | 2.0 s | 2.0 s |
| `/stream` | 0.4 s | 2.0 s |

### What happens inside

`await foreach` is the reader of a stream. It awaits the next item, runs its body, and asks again. For `/stream`, ASP.NET Core does the same while it writes the response, so the request is still open and its services can be used.

1. The reader asks for the next item. `ReadOrdersAsync` runs until its `await` and pauses. The thread is free.
2. The item arrives. The method goes on to `yield return` and hands it over. There it stops again, until the reader asks for more.
3. The reader handles the item, for example by writing it into the response, and asks for the next one.

So the reader sets the speed. If it's slow, the method simply waits with the next item, and nothing piles up in between. A normal `IEnumerable<T>` works in the same way, but it has to deliver the next item synchronously. If that item comes from a database, a thread waits for it.

With EF Core, you get a stream from a query like this:

```csharp
app.MapGet("/export", (ShopDb db) =>
    db.Orders.AsNoTracking().AsAsyncEnumerable());
```

`AsNoTracking` matters here. Without it, the `DbContext` [remembers every order that it has loaded](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying), and the memory grows after all.

### Stopping a stream

If you write such a method yourself, it needs a token like any other, and `ReadOrdersAsync(stop)` is enough when you call it directly. But sometimes a method receives only the finished stream and wants to stop it. It uses `WithCancellation`, and the attribute `[EnumeratorCancellation]` says which parameter gets that token:

```csharp
class Export
{
    async IAsyncEnumerable<int> ReadOrdersAsync(
        [EnumeratorCancellation] CancellationToken stop = default)
    {
        for (var order = 1; order <= 5; order++)
        {
            await Task.Delay(400, stop);
            yield return order;
        }
    }

    async Task WriteAsync(CancellationToken stop)
    {
        await foreach (var order in ReadOrdersAsync().WithCancellation(stop))
            Console.WriteLine(order);
    }
}
```

### Closing something that has to wait

A stream often holds a resource, such as a file or a connection. Closing it can mean sending the last data, and that is I/O again. For this, there is `IAsyncDisposable` with its method `DisposeAsync`. You use it with `await using`:

```csharp
class OrderFile
{
    async Task SaveAsync(string path, string text, CancellationToken stop)
    {
        await using var writer = new StreamWriter(path);
        await writer.WriteAsync(text.AsMemory(), stop);
    }                                     // the rest is written here, with await
}
```

With a normal `using`, the synchronous `Dispose` runs, and it may block a thread. `await foreach` closes its stream with `DisposeAsync` by itself, even if you leave the loop early.

### What you pay for streaming

- **Errors come too late.** Status 200 is sent with the first order. If order 1,000 fails, you can't change it to 500 any more, and the client gets a broken answer.
- **The connection stays open.** A client that reads slowly holds your database connection for all that time.
- **Everything in between has to stream.** One `ToListAsync()` in the middle collects everything again. ASP.NET Core [streams with System.Text.Json](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types), but not with every formatter, and a proxy in front of it may still collect the answer.

**Recommendation:** for a normal page, load 50 items at a time into a list. Use streams for exports, and for results that are useful one by one.

**Remember:** `Task<List<T>>` waits once and brings everything. `IAsyncEnumerable<T>` waits before each item and brings one at a time.

### Check your understanding

**Check yourself 38.** Does streaming make the whole export finish earlier?

**Check yourself 39.** An export streams its orders and fails in the middle. The client must be able to notice that something is missing. Is the status code enough?

## 15. How it works inside: a method that can pause

You can use `await` for years without this chapter. But some questions have stayed open. How can a method stop in the middle? Where are its variables while it waits? And what does it cost?

A normal method can't stop. Its local variables live on the stack of the thread, and when the method returns, they're gone. So the compiler rewrites an `async` method as an object that remembers two things: **where** it stopped, and **what** it still needs. This is called a **state machine**.

In the restaurant, it's a note on the slip: "table 7, starters are done, bring the main course next". With such a note, any waiter can go on.

### Experiment 20: build one by hand

This class does what the compiler would do for a method with one `await`:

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

**Predict.** `MoveNext` is written only once in `Main`. How often does it run?

```text
Ask the shipping company
The caller goes on
The answer is here
The price is 5
```

`MoveNext` runs twice. Read it slowly:

1. **The first call.** `_state` is 0. The method prints its first line and starts the delay.
2. It writes the next step into `_state` and asks whether the delay is finished. It isn't.
3. `OnCompleted(MoveNext)` says "call me again when it's finished". Then comes the line that all the other chapters rest on: **`return`**. The method has really returned, so the thread is free, and `Main` prints "The caller goes on".
4. **The second call.** One second later, the finished delay calls `MoveNext` again, on a thread of the pool. `_state` is now 1, so the first part is skipped.
5. `GetResult` takes the result, or throws the stored exception. This is how an error comes out at the `await`.
6. `Result.SetResult(5)` finishes the task that the caller was given, and so the caller can go on.

So "pausing" is really *returning* with a note, and "going on" is *being called again*. The code from the compiler also handles exceptions and saves memory where it can, but the idea is the same.

### Who makes the second call?

The task that was awaited. It holds a list of what has to run when it's finished. These are the continuations of chapter 2. When the task completes, it runs them or hands them to the right place. If there is no special context, the thread that completed the task usually runs the continuation directly. In ASP.NET Core, that is normally a thread of the pool. For a delay or a finished query, completing the task is itself a piece of work for the pool. In experiment 6, that work was standing in the queue.

This explains a detail of `TaskCompletionSource`, which the program above uses. It's **a task that you finish by hand**, with `SetResult` or `SetException`. It's useful for turning something old, such as an event, into a task. Because the waiting code can run *inside* your call of `SetResult`, create it with `TaskCreationOptions.RunContinuationsAsynchronously` in real code. Otherwise somebody else's code can run on your thread, perhaps while you hold a lock.

### What travels with the method

The local variables that are needed after an `await` become fields of the state machine, so they are there on any thread. Some values aren't local variables, such as the current user or a request ID for the log. For those, there is `AsyncLocal<T>`. It follows the flow of your code and not the thread. .NET carries it in the **execution context** and restores that before a method goes on.

```csharp
class Program
{
    static readonly AsyncLocal<string> user = new();

    static async Task Main()
    {
        user.Value = "Asha";
        await ChildAsync();
        Console.WriteLine($"After the call:  {user.Value}");
    }

    static async Task ChildAsync()
    {
        await Task.Delay(100);                    // may go on with another thread
        Console.WriteLine($"Inside the call: {user.Value}");
        user.Value = "Ben";
    }
}
```

**Predict.** The called method changes the value. What does the caller see?

```text
Inside the call: Asha
After the call:  Asha
```

The value flows *down* into the methods that you call, even across threads. A change in the called `async` method doesn't flow back up. That's useful for a request ID, and it's a trap if you hoped to return something this way.

### Experiment 21: what does it cost?

This program counts the memory that each call needs. The first two methods have their answer ready. The third one always pauses.

```csharp
class Program
{
    const int Calls = 100_000;

    static async Task Main()
    {
        for (var run = 0; run < 20; run++)        // let .NET optimise first
        {
            await MeasureAsync(print: run == 19);
            await Task.Delay(50);
        }
    }

    static async Task MeasureAsync(bool print)
    {
        var start = GC.GetTotalAllocatedBytes(true);
        for (var i = 0; i < Calls; i++) await ReadyTaskAsync();
        var a = GC.GetTotalAllocatedBytes(true);
        for (var i = 0; i < Calls; i++) await ReadyValueTaskAsync();
        var b = GC.GetTotalAllocatedBytes(true);
        for (var i = 0; i < Calls; i++) await PausedTaskAsync();
        var c = GC.GetTotalAllocatedBytes(true);
        if (!print) return;

        Console.WriteLine($"Ready, Task:      {(a - start) / Calls,4} bytes per call");
        Console.WriteLine($"Ready, ValueTask: {(b - a) / Calls,4} bytes per call");
        Console.WriteLine($"Paused, Task:     {(c - b) / Calls,4} bytes per call");
    }

    static async Task<int> ReadyTaskAsync() => 500;
    static async ValueTask<int> ReadyValueTaskAsync() => 500;
    
    static async Task<int> PausedTaskAsync()
    {
        await Task.Yield();                       // always pauses
        return 500;
    }
}
```

```text
Ready, Task:        72 bytes per call
Ready, ValueTask:    0 bytes per call
Paused, Task:       96 bytes per call
```

These numbers come from one 64-bit computer with .NET 10, and other versions will differ. They show that we are talking about less than 100 bytes per call. Next to a query of several milliseconds, you won't notice that. In a tiny method that is called millions of times per second, the garbage collector will. So don't avoid `async` in normal code to save memory.

The first line also shows a detail. The method didn't pause, so its state machine needed no memory, but the finished `Task<int>` with the 500 did. .NET keeps ready-made tasks for a few common values, such as `true`, `false` and small numbers. 500 isn't one of them.

### ValueTask: no object if there is no wait

`ValueTask<TResult>` can hold the result directly. That's why the second line shows 0 bytes. It's useful for a method that is called very often and nearly always has its answer ready.

The rules are strict. A `ValueTask` may be [awaited only once](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1), and you must not read its result before it's finished:

```csharp
ValueTask<int> price = GetPriceAsync("Delhi");
int first = await price;
int second = await price;          // wrong: the result is undefined
```

"Undefined" is worse than an error. It may work in every test. In production, a reused object may stand behind it, and you get the answer of a different operation. If you need the result twice or want to use `WhenAll`, call `AsTask()` once and keep that task. **Recommendation:** use `Task`, until a measurement says otherwise.

### What changes in .NET 11

A new approach is called [runtime async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async). The runtime itself pauses the method, instead of a state machine from the compiler. It's a preview feature that you have to switch on, and we didn't run it. You write `async` and `await` as before, and the rules of this guide stay the same.

### Smaller tools around tasks

| Name | What it is for | What to know |
| --- | --- | --- |
| `ContinueWith` | The older way to say "when it's finished, do that" | `await` does the same with normal code, and handles errors and the context for you |
| `IProgress<T>` | Reporting progress | The method calls `Report`. `Progress<T>` runs your function in the context where it was created |
| `Task.Yield()` | Always lets go of the thread, and queues the rest | Hardly ever needed in ASP.NET Core, and [not a reliable way to keep a window alive](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.yield) |
| `WaitAsync(limit)` | Limits the waiting for a task | The work itself goes on |
| `CreateAsync()` | A replacement for a constructor | A constructor can't return a task, so it can't be `async` |

**Remember:** At a real wait, the method notes its position and *returns*. Later, it's called again.

### Check your understanding

**Check yourself 40.** A method has a local variable `total` before and after an `await`. Where is `total` during the wait, and why not on the stack?

**Check yourself 41.** A method is called ten times per second and rarely has to wait. Is `ValueTask` worth it?

**Check yourself 42.** In experiment 20, someone forgets `Result.SetResult(5)`. What happens?

## 16. Deadlock and ConfigureAwait

In chapter 4, `.Result` made a server slow, but in the end all customers got an answer. In a desktop application, the same line can stop the program for ever, with only one user. The reason is the question that chapter 2 left open: *where* does a method go on after an `await`?

### A place where code has to run

In a window application, only one thread may change a button or a label. If a method runs on this thread and awaits something, the rest should also run there, or it couldn't change the window. .NET solves this with a **synchronization context**: an object that says how to send work to a certain place. `await` looks for the current one, remembers it, and sends the rest of the method there.

Old ASP.NET, on the .NET Framework, had such a context, too. It made sure that only one thread at a time worked on a request.

**ASP.NET Core has none.** We asked for `SynchronizationContext.Current` in an endpoint, and the answer was "none". The rest of a method can run on any pool thread. This saves work at every `await`, but it also removes a protection. Two tasks that you start in one request can really run at the same instant.

### How the circle closes

Imagine a restaurant with a strict rule: *only the waiter who opened a table may serve it.* The waiter brings the order to the kitchen and stands at the door. The food is ready. But only this waiter may take it to the table, and this waiter doesn't move before the food is on the table.

![The circle of a deadlock: the thread waits for the task, and the task waits for the thread](images/deadlock.svg)

*Break one of the two arrows, and the circle is gone. `await` breaks the first one. `ConfigureAwait(false)` breaks the second.*

A **deadlock** is a circle of waiting that never ends. This one needs two things together: somebody blocks the only thread that is allowed to go on, and the code after `await` insists on that thread.

### Experiment 22: see it happen

To show it without a window, this program builds the smallest possible context: a single thread that runs all the work. Then it blocks that thread with `.Result`.

```csharp
using System.Collections.Concurrent;

// One thread that runs all work, like the window thread of a desktop application
class OneThread : SynchronizationContext
{
    private readonly BlockingCollection<Action> _work = new();

    public OneThread() => new Thread(() =>
    {
        SetSynchronizationContext(this);
        foreach (var job in _work.GetConsumingEnumerable()) job();
    }) { IsBackground = true }.Start();

    public override void Post(SendOrPostCallback job, object? state) =>
        _work.Add(() => job(state));
}
```

The second half of the same file calls two methods that differ only in `ConfigureAwait(false)`:

```csharp
class Program
{
    static void Main()
    {
        Try("await                       ", PlainAsync);
        Try("await with ConfigureAwait(false)", FalseAsync);
    }

    static async Task<int> PlainAsync()
    {
        await Task.Delay(100);
        return 5;
    }

    static async Task<int> FalseAsync()
    {
        await Task.Delay(100).ConfigureAwait(false);
        return 5;
    }

    static void Try(string name, Func<Task<int>> getPrice)
    {
        var finished = new ManualResetEventSlim();
        new OneThread().Post(_ =>
        {
            var price = getPrice().Result;        // blocks the only thread
            finished.Set();
        }, null);
        var ok = finished.Wait(3000);
        Console.WriteLine($"{name.Trim(),-33} finished after 3 s? {ok}");
    }
}
```

**Predict.** Which of the two calls finishes?

```text
await                             finished after 3 s? False
await with ConfigureAwait(false)  finished after 3 s? True
```

"False" means that it never finished. We only waited three seconds, but it would stay like this for ever:

1. The only thread calls `PlainAsync`, which reaches its `await`. The `await` remembers the context, and the method returns a task.
2. The thread blocks at `.Result`.
3. The delay is finished. The rest of `PlainAsync` is sent to the context, and there it waits for the only thread.
4. That thread waits for the task, and the task waits for step 3.

In the second version, **`ConfigureAwait(false)`** says "this doesn't have to go back to the context". A pool thread runs the rest and finishes the task, and `.Result` gets its value.

### When to use ConfigureAwait(false)

It only removes the wish to go back. It doesn't move your code to another thread. If the awaited task is already finished, the method goes straight on, on the same thread and still inside the context. The *next* `await` would then remember the context again. That's why a library needs `ConfigureAwait(false)` at *every* `await`.

| You write | Use it? | Why |
| --- | --- | --- |
| An ASP.NET Core application | No | There is no context to go back to, so it only adds noise |
| A library that anybody can use | Yes, at each `await` | A window application may call it and block |
| Code that changes a window afterwards | No | The rest must run on the window's thread |

Microsoft's own [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/) gives the same advice.

It isn't the cure for `.Result`. It has to be right in every method down the chain, including code that isn't yours, and one forgotten place brings the deadlock back. Even where it works, the thread is still blocked. The cure is the same as for starvation: `await` instead of blocking.

### Starvation and deadlock side by side

| | Starvation | Deadlock |
| --- | --- | --- |
| What happens | Too few free threads | A circle of waiting |
| Does it end? | It can, when enough threads arrive | No, unless something breaks the circle |
| Needs many requests | Yes | No, one is enough |
| Typical place | ASP.NET Core under load | Desktop applications, old ASP.NET |
| Cure | `await` instead of blocking | `await` instead of blocking |

ASP.NET Core can't have *this* deadlock, but it can have others, because any circle is enough. Two requests can each hold one lock and wait for the other's. Always take several locks in the same order, and this circle can't close.

**Remember:** The classic deadlock needs a context with one thread, and somebody who blocks that thread. ASP.NET Core has no such context, and there, blocking leads to starvation.

### Check your understanding

**Check yourself 43.** You test a library in a console application. It blocks on its own `async` method with `.Result`, and all is well. What have you proved about a desktop application?

**Check yourself 44.** Someone says: "ASP.NET Core can't deadlock, so `.Result` is fine there." What is right, and what is wrong?

## 17. Testing async code

The code works on your computer. But most of the mistakes in this guide appear only when things happen in an unlucky order, or after 30 minutes. A good test shouldn't need luck, and it shouldn't need 30 minutes either.

### The basics

A test method returns `Task` and awaits the code, like any other method. Never write it as `async void`. xUnit v3 [refuses such a test](https://xunit.net/docs/getting-started/v3/migration), and another tool may not notice when it ends or fails. For an expected error, there is an asynchronous check, such as `Assert.ThrowsAsync` in xUnit, and it has to be awaited, too. A forgotten `await` there gives you a green test that checks nothing.

### Experiment 23: a race without luck

A test with `Task.Delay(100)` in the hope that "this is long enough" sometimes fails on a slow computer. It's better to decide yourself when each step finishes. A `TaskCompletionSource` stands for the payment, and the test holds it in its hand:

```csharp
class Shop(Func<Task> chargeCard)
{
    private int _helmets = 1;

    public async Task<bool> BuyAsync()
    {
        if (_helmets == 0) return false;
        await chargeCard();
        Interlocked.Decrement(ref _helmets);
        return true;
    }
}

class Program
{
    static async Task Main()
    {
        var card = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var shop = new Shop(() => card.Task);

        var first = shop.BuyAsync();              // both have looked,
        var second = shop.BuyAsync();             // and both wait for the card
        card.SetResult();                         // now the card is charged

        var sold = await Task.WhenAll(first, second);
        Console.WriteLine($"Sold: {sold.Count(s => s)} of 1");
    }
}
```

**Predict.** One helmet and two customers. What does the program print?

```text
Sold: 2 of 1
```

Both customers have looked at the stock before anybody takes the helmet, and this is so in every run, because the test finishes the payment only after both calls. The mistake no longer depends on luck.

Now the shop gets the door from chapter 11, and the same idea becomes a real test. This one uses xUnit v3:

```csharp
using Xunit;

public class SafeShop(Func<Task> chargeCard)
{
    private readonly SemaphoreSlim _door = new(1, 1);
    private int _helmets = 1;

    public async Task<bool> BuyAsync(string? customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        await _door.WaitAsync();
        try
        {
            if (_helmets == 0) return false;
            await chargeCard();
            _helmets--;
            return true;
        }
        finally { _door.Release(); }
    }
}
```

The tests stand in the same file:

```csharp
public class ShopTests
{
    [Fact]
    public async Task The_last_helmet_is_sold_once()
    {
        var card = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var shop = new SafeShop(() => card.Task);

        var first = shop.BuyAsync("Asha");        // inside, and waits for the card
        var second = shop.BuyAsync("Ben");        // waits at the door
        card.SetResult();

        Assert.True(await first);
        Assert.False(await second);
    }

    [Fact]
    public async Task A_missing_customer_is_refused()
    {
        var shop = new SafeShop(() => Task.CompletedTask);
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => shop.BuyAsync(null));
    }
}
```

Both tests passed. Note that `card.SetResult()` comes after both calls again, so the second customer really stands at the door when the payment ends.

### Experiment 24: 30 minutes in no time

The shop sends a reminder if a payment hasn't arrived after 30 minutes. In .NET, a class can take its clock from outside, as a `TimeProvider`. In production it gets the real one, and in a test it gets a fake one that you move by hand. `FakeTimeProvider` comes from the package `Microsoft.Extensions.TimeProvider.Testing`.

```csharp
using Microsoft.Extensions.Time.Testing;

class Reminder(TimeProvider time)
{
    public async Task<string> WaitForPaymentAsync(Task payment)
    {
        try
        {
            await payment.WaitAsync(TimeSpan.FromMinutes(30), time);
            return "paid";
        }
        catch (TimeoutException)
        {
            return "reminder sent";
        }
    }
}

class Program
{
    static async Task Main()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var time = new FakeTimeProvider();
        var never = new TaskCompletionSource();       // a payment that never comes

        var result = new Reminder(time).WaitForPaymentAsync(never.Task);
        Console.WriteLine($"Finished at once? {result.IsCompleted}");

        time.Advance(TimeSpan.FromMinutes(30));       // half an hour passes
        Console.WriteLine(await result);
        Console.WriteLine($"The test took {clock.Elapsed.TotalSeconds:0.0} s");
    }
}
```

```text
Finished at once? False
reminder sent
The test took 0.0 s
```

`Task.Delay` and `CancellationTokenSource` accept a `TimeProvider` as well, so time limits can be tested in the same way.

### What a normal test can't show

A test with one request will always be green, whether the code blocks or not. So for the important pages, you need a **load test**: send as many requests at once as on your busiest day, and give the stand-ins for other services realistic waiting times. The average hides the problem, so look at the *slowest* answers, and at a simple page such as `/ping`.

You don't need a big tool to begin with. This program sends 200 requests at once to the address that you give it, such as `/result`. With it, you can repeat experiments 1, 6 and 7 on your own computer. The server needs one more endpoint, `app.MapGet("/ping", () => "pong");`, and has to listen at the same address: `app.Run("http://127.0.0.1:5080");`.

```csharp
using System.Diagnostics;

class Program
{
    static readonly HttpClient http = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:5080"),
        Timeout = TimeSpan.FromMinutes(5)         // we want to see slow answers
    };

    static async Task Main(string[] args)
    {
        await http.GetStringAsync("/ping");       // a first call, to warm up
        var times = await Task.WhenAll(
            Enumerable.Range(0, 200).Select(_ => MeasureAsync(args[0])));

        Array.Sort(times);
        Console.WriteLine($"fastest {times[0]:0.0} s, middle {times[100]:0.0} s, "
            + $"slowest {times[^1]:0.0} s");
    }

    static async Task<double> MeasureAsync(string path)
    {
        var clock = Stopwatch.StartNew();
        await http.GetStringAsync(path);
        return clock.Elapsed.TotalSeconds;
    }
}
```

**Remember:** Control the order with a `TaskCompletionSource` and the time with a `TimeProvider`. Blocking shows itself only under load.

### Check your understanding

**Check yourself 45.** A test for the door from chapter 11 is green. Does it prove that the shop can't sell the last helmet twice if the shop runs on two servers?

**Check yourself 46.** A load test calls one page with 200 users, and all answers are quick. The stand-in for the shipping company answers in 1 millisecond. Why doesn't that say much?

## 18. Problems from production

In production, nobody tells you "this is starvation". You see a sign, and you have to find the cause. Here are six problems as you would meet them. Each one uses something that you already know.

### Problem 1: everything is slow, and the processor is idle

**What you see.** At noon, all pages become slow, even the health check. The processor is at 10 percent. After a restart, it's fine for a while.

**What happens.** Some code blocks threads, and with many requests the pool has no free ones ([chapter 4](#4-blocking-how-result-stops-a-server)). The strongest hint is the health check. If it needs no database, a slow database can't explain why it's slow, too.

**How to confirm it.** Three tools look into a running process. They are installed with `dotnet tool install`, and `1234` stands for the number of the process:

```text
dotnet-counters monitor -p 1234 --counters System.Runtime
dotnet-stack report -p 1234
dotnet-dump collect -p 1234
```

First, watch `dotnet.thread_pool.thread.count` and `dotnet.thread_pool.queue.length`. If the number of threads grows steadily and the queue stays long while the processor has room, that's [the picture of starvation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation). Then look at what the threads are doing. We ran `dotnet-stack` during the rush of experiment 6. Many threads showed nearly the same lines, here shortened:

```text
System.Threading.ManualResetEventSlim.Wait(...)
System.Threading.Tasks.Task.SpinThenBlockingWait(...)
System.Threading.Tasks.Task.InternalWaitCore(...)
System.Threading.Tasks.Task.InternalWait(...)
Anonymously Hosted DynamicMethods Assembly!dynamicClass.lambda_method36(...)
Microsoft.AspNetCore.Http.Timeouts.RequestTimeoutsMiddleware.Invoke(...)
```

Read it from bottom to top: ASP.NET Core calls the endpoint, and the endpoint waits for a task by blocking. `Task.InternalWait` in many threads is the fingerprint of `.Result` and `.Wait()`. Our endpoint was so short that .NET had built it into its caller, and its own name is missing. Larger methods usually appear by name directly below these lines.

**The fix.** Make this path `async`, from the call at the bottom up to the endpoint.

**The price.** Many methods may have to change. If you need time, `SetMinThreads` or more servers bring the site back, as experiment 7 showed. They hide the cause and don't remove it.

### Problem 2: "A second operation was started on this context"

**What you see.** This error comes sometimes, and never on your own computer.

**What happens.** Two operations use one `DbContext` at the same moment ([chapter 7](#7-dbcontext-one-query-at-a-time)). The usual causes are a `Task.WhenAll`, a forgotten `await`, or a context that lives inside a singleton and is shared by all requests.

**How to confirm it.** Read the stack trace, and look for a second query near it. Search the warnings of the build for `CS4014`. If the two queries belong to different requests, look at how long the object that holds the context lives.

**The fix.** Await each query, or give each its own context.

**The price.** Queries one after another take longer, and several contexts need several connections.

### Problem 3: the process ends, and no request has failed

**What you see.** The application restarts from time to time. The log of the requests shows only successes.

**What happens.** An `async void` method threw an exception, and this ended the process ([chapter 6](#6-exceptions-where-an-error-goes)). It can be hidden in a lambda that was passed as an `Action`. The second candidate is an exception that left `ExecuteAsync` of a `BackgroundService` ([chapter 10](#10-work-after-the-answer-background-jobs)).

**How to confirm it.** Look for "Unhandled exception" in the output of the *process*, and not in the log of the requests. For a worker, the host writes a message before it stops. Search the code for `async void`, and for `async` lambdas in `ForEach` and in timers.

**The fix.** Return a `Task` and await it. In a worker, catch errors inside the loop.

**The price.** The caller has to become `async`, too.

### Problem 4: some mails were never sent

**What you see.** Customers miss mails, mostly on days with a release. There is no error anywhere.

**What happens.** Either a task was started and forgotten, or the jobs were in a box in memory when the process ended ([chapter 10](#10-work-after-the-answer-background-jobs)).

**How to confirm it.** Compare the times of the missing mails with the times of the restarts. Search for `_ =` and for calls without `await`.

**The fix.** Save the job outside the process before you answer the customer, and let a worker do it.

**The price.** One more thing to run and to watch. And a job may now be done twice, so the worker has to recognise repeats.

### Problem 5: one slow service makes everything slow

**What you see.** The shipping company has a problem, and now your whole shop has one, although all the code is `async`.

**What happens.** Nobody has set a time limit ([chapter 9](#9-timeouts-and-retries-when-nobody-answers)). No thread is blocked, but thousands of requests wait, and each holds memory and connections.

**How to confirm it.** The number of threads is normal and the queue of the pool is short. The number of open requests grows, and so does the duration of the calls to this one service.

**The fix.** Set a short time limit for each call and one shared limit for all calls ([chapter 12](#12-limits-not-too-many-at-once)), and build a page that still works without the shipping price.

**The price.** Some customers see no price, although it would have come after four seconds.

### Problem 6: one request never ends

**What you see.** Most customers are happy. But sometimes a page hangs until the browser gives up, and it's always the same product.

**What happens.** The request awaits a task that nobody will ever finish. Perhaps a `SemaphoreSlim` was not released after an error, or a `TaskCompletionSource` was forgotten.

**How to confirm it.** `dotnet-stack` shows nothing, because no thread stands there. That's the difference from problem 1. You need a list of the *methods* that are waiting, and it's in the memory of the process. We built an endpoint that never opens its door again and called it three times: the first call got through, and the others waited. Then we took a dump and opened it with `dotnet-dump analyze`. Its command [`dumpasync`](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/sos-debugging-extension) printed this, here without the addresses and the lines above it:

```text
STACK 4
System.Threading.SemaphoreSlim+TaskNode
  (0) Shelf+<BuyAsync>d__1
    (0) Program+<>c+<<<Main>$>b__0_8>d
      (0) Microsoft.AspNetCore.Http.RequestDelegateFactory+...
```

Read from top to bottom, it says: a place in a `SemaphoreSlim` is awaited by `Shelf.BuyAsync`, which is awaited by an endpoint, which is awaited by ASP.NET Core. These are the state machines of chapter 15, and the number in brackets is the position at which each one stopped.

**The fix.** Release in `finally`. In addition, give the waiting a time limit, so that the next mistake of this kind fails with an error and doesn't hang silently.

**The price.** You have to decide what a customer sees when the limit is reached. A dump contains the memory of the process, including personal data, so treat the file with care.

### From the sign to the cause

| What you see | Look first for |
| --- | --- |
| Everything is slow, processor idle, threads and queue grow | Blocked threads |
| Slow, processor idle, threads normal | A slow service without a time limit, or no free database connection ([chapter 7](#7-dbcontext-one-query-at-a-time)) |
| Slow, processor at 100 percent | Real calculation ([chapter 13](#13-taskrun-and-work-that-calculates)) |
| One request hangs, all others are fine | A task that nobody finishes |
| "A second operation was started" | One `DbContext`, two queries |
| The process ends | `async void`, or an exception in a worker |
| Work is missing, without an error | A forgotten task, or a box in memory |
| Wrong numbers under load | A race around an `await` ([chapter 11](#11-race-conditions-one-helmet-left)) |

### Check your understanding

**Check yourself 47.** The pages are slow, the queue of the pool is empty, and the threads are few. The team wants to search for `.Result`. What do you suggest?

**Check yourself 48.** Why does a restart help with starvation "for a while"?

## 19. Decisions about design

The chapters so far were about single methods. This one is about the whole application and the people who work on it. Everything here is a **recommendation**, so look at the reasons and decide whether they hold for you.

### Should everything be async?

Everything that **waits** should be. For a new web application, this is easy, because ASP.NET Core, Entity Framework Core and `HttpClient` all support it. Code that only calculates should stay synchronous.

An internal tool with ten users gains nothing visible. Writing it `async` from the start still costs almost nothing, and changing it later is expensive, because the change moves up through all the callers.

### How do you bring async into an old application?

A ten-year-old application has 400 endpoints, and nearly all of them block. Changing everything takes months, and customers see nothing of it. A better way:

1. **Ask for the goal.** Is it fewer servers, or no more trouble at noon? Without a goal, nobody knows when the work is done.
2. **Measure.** For each endpoint, multiply the requests per second by the waiting time. Usually, a few endpoints hold most of the threads.
3. **Set limits first.** The next section explains why.
4. **Change one path completely,** from the database call up to the endpoint. A half-changed path still blocks, and it's harder to read.
5. **Stop new cases.** The analyzer rule [CA1849](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1849) finds blocking calls in methods that already return a task. It's off by default. Switch it on, list the old places as known exceptions, and let the build fail for every new one. It doesn't look into synchronous methods, so search those for `.Result` and `.Wait()` in the code review.
6. **Stop when the goal is reached.** An endpoint that is called ten times a day can stay as it is.

### Async removes a brake

When threads were blocked, the thread pool was a limit, although a bad one. Only as many requests as there were threads could reach the database at the same moment. Async takes this brake away. Now 5,000 requests can wait at once, and all of them want the same database.

So a change to `async` can move the trouble from your server to your database. **Decide on the limits yourself:** how many requests you accept, how many calls go out at the same moment, and how long each may take. .NET has a rate limiting middleware for the first one, and chapters 9 and 12 cover the others.

### Together, or one after another?

Calling five services together makes a page faster. It also sends five calls at the same moment, and each of them can fail. Decide for each part: is the page still useful without it? If yes, give it a short limit and a default. If no, the page fails with it. If each service works 99.9 percent of the time, a page that needs all five works in only about 99.5 percent of the cases, provided that they fail independently.

If a page needs very many services, async isn't the real question. Then ask whether the services were cut in the right places.

### Now, or later?

| The customer needs the result | The work must not get lost | A good choice |
| --- | --- | --- |
| Now | Yes or no | `await` in the request |
| Later | No | A box in memory and a `BackgroundService` |
| Later | Yes | A table or a message queue, and a worker |

"Later" makes a system harder to understand: the customer needs a way to see the state, and errors appear when nobody is looking. So choose it for a reason.

A report that needs three minutes is a good reason. No `await` can save it, because the browser or a proxy gives up first. The first request saves a job and answers 202 with an address for the status, a worker creates the report, and the page asks for the status from time to time.

### Rules for a team

These few rules cover most of the mistakes in this guide:

- No `.Result`, no `.Wait()` and no `async void`, except in event handlers.
- The warning `CS4014`, a forgotten `await`, is treated as an error.
- Every method that waits takes a `CancellationToken` and passes it on, until something important has been changed.
- Every call to another system has a time limit, and somebody can say why it's that number.
- Work that continues after the answer goes to a worker, never into a forgotten task.
- A load test runs before a release that changes an important path.

### When async is not the answer

- A query is slow. Look at the query first, because `await` only makes the waiting cheaper.
- The processor is full. Do less work, or use more processor.
- The database is at its limit. More requests at the same moment make it worse.
- The page needs an answer that takes minutes. A keyword can't change that, so change the design.

**Remember:** Async lets you wait cheaply. What to wait for, how long and how much at once are still your decisions.

### Check your understanding

**Check yourself 49.** After a big change to `async`, the web servers have little to do, and the database is overloaded. What happened, and what was forgotten?

**Check yourself 50.** A manager asks how much faster a page will be after the change to `async`. What do you answer?

## 20. Answers

Each answer comes first, and then its reason. If your answer was different, go back to the chapter.

### Answers to chapter 1

**1.** Still 2 seconds. The query isn't faster. Only the thread is free while it runs, and with one customer, nobody else needs it.

**2.** Probably not. Three users never use up the thread pool. It's still a good habit, because it costs almost nothing.

**3.** About 150. Multiply 300 requests per second by 0.5 seconds of waiting.

### Answers to chapter 2

**4.** Yes. The call starts the work, and `await` only waits for its end. But without `await`, you don't know when it ends or whether it failed.

**5.** After two seconds. The calculation comes before the first `await`, so it runs on your thread, and the call doesn't return earlier.

**6.** Three lines. "orders: question sent" now appears at 0 seconds, because nobody waits for the customer any more. "orders: answer received" and "page: ends" follow at 1 second instead of 2. The page also ends without looking at the task of the customer, so an error there would be lost. With a real `DbContext`, this would fail, as [chapter 7](#7-dbcontext-one-query-at-a-time) shows.

### Answers to chapter 3

**7.** None, while they wait. Each request is only a task that remembers what has to run next.

**8.** No. The second `await` finds a finished task and takes the same result out of it. The work was started by the call, and there was only one call.

**9.** `IsCompleted` means "over". The task may have failed or been cancelled. `IsCompletedSuccessfully` is the property that means success, and an `await` would have thrown the exception.

### Answers to chapter 4

**10.** The processor is idle, so a stronger one has nothing to do. If even simple pages are slow, look for blocked threads first.

**11.** Yes. Both pages use the same pool. When page A holds all the threads, the requests for page B wait in the same queue, before their first line runs.

**12.** Up to two, as before, but the second one is now needed twice: once to *begin* the call, and once to finish it. The endpoint's own thread is blocked all the time. So with no free thread, the request can now get stuck even before the shipping company is asked.

### Answers to chapter 5

**13.** Yes. Both calls in the brackets run before `WhenAll` gets their tasks. It's the same as with variables. If both calls return an `int`, `int[] results = await Task.WhenAll(...)` also keeps the results.

**14.** The customer and the offers can start together. The orders need the customer's ID, so they start when the customer is there. You can await the offers at the end.

**15.** About two seconds. The first method blocks your thread for a second before it returns its task, and only then can the second one start.

### Answers to chapter 6

**16.** Perhaps never. `WhenAll` waits for every call, and one of them has no time limit. The error is known after 0.1 seconds, but you don't see it. [Chapter 9](#9-timeouts-and-retries-when-nobody-answers) adds the limit.

**17.** Nothing. The call returns at the first wait, and the program leaves the `try`. The exception is stored in a task that nobody has. Only `await SaveAsync();` brings it into the `catch`.

**18.** The callback of the timer returns `void`, so the lambda is `async void`. Its exception has no task to go to, and it ends the process. Put a `try` and `catch` inside the lambda, or use a `BackgroundService` with a `PeriodicTimer`, which [chapter 10](#10-work-after-the-answer-background-jobs) shows.

### Answers to chapter 7

**19.** No. Each request has its own `DbContext`, because it's scoped. The rule is about one object, and the database itself can serve many connections.

**20.** Whether it is made for use by several callers at the same moment. This is what *thread-safe* means, and the documentation says it for each type. The usual methods of `HttpClient` are, and `DbContext` isn't.

### Answers to chapter 8

**21.** It runs to its end, because nobody told the database to stop. The endpoint has the token but doesn't pass it on: `ToListAsync(stop)`.

**22.** You don't know. Cancelling means that **you** stopped waiting. The bank may have done its work already.

**23.** Nothing. The token is marked as cancelled, and nobody looks at it. The method needs `stop.ThrowIfCancellationRequested()` in its loop.

### Answers to chapter 9

**24.** 1.1 seconds. The page has 3 seconds in all, and 1.9 are gone. The second service's own limit of 2 seconds is never reached.

**25.** To the bank, a new key is a new payment. If only the first answer was slow, the customer pays twice. The key has to be created once for the payment, and saved.

**26.** Because others repeat. The customer clicks twice, the browser or a proxy sends the request again, or the client's library retries. The endpoint can't see the difference without a key.

### Answers to chapter 10

**27.** You can't be sure. If the job was only in the memory of the process, it's lost. The 202 said "accepted" and nothing more.

**28.** The context remembers every object that it has loaded, so it needs more and more memory and becomes slow. It may also show old values. Create one scope for each job.

**29.** It fills up. Two orders arrive per second, and the worker handles one in two seconds, so about 1.5 more orders wait after each second. After a little more than a minute, all 100 places are taken, and the next customers wait at `WriteAsync`. The box smooths a short rush, but it can't help a worker that is always too slow.

### Answers to chapter 11

**30.** Not by itself. Two pool threads can still run the check at the same instant. But without an `await` in between, a simple `lock` is enough, inside one process.

**31.** A customer who buys gloves waits for a customer who buys a helmet. All sales go through one door. One door for each product would be better, and a decision in the database better still.

**32.** The check and the change are two steps with an `await` between them. Several requests can find nothing and ask at the same moment. The dictionary stays intact, but the work is done several times, as in [chapter 12](#12-limits-not-too-many-at-once).

### Answers to chapter 12

**33.** Up to 1,500. Each page has its own limit of ten. If the other side can't take that, all requests need one shared limit.

**34.** 20. They take the places at the start and hold them for 4 seconds. Nobody else gets one within a second. So the shared limit also protects your own customers from long waits when the partner is slow.

**35.** Each request gets its own object with its own 20 places. Nothing is shared, so the limit has no effect, and nobody sees an error.

### Answers to chapter 13

**36.** Yes. A thread of the pool stands in `Load()`. It's only a different one from before. It's more honest to call `Load()` directly, to limit how many such calls run at once, and to look for a library with real asynchronous calls.

**37.** About ten: 4 cores ÷ 0.4 seconds. No keyword changes that, so the choice is to do less, to keep a finished result, or to use more processor.

### Answers to chapter 14

**38.** No. In the experiment, both needed 2.0 seconds. Only the first order came earlier, and the server needs less memory at once.

**39.** No. Status 200 was sent with the first order. Often the client notices that the answer was cut off, because the JSON isn't complete. It's safer to send something at the end that proves completeness, such as the number of orders.

### Answers to chapter 15

**40.** In a field of the state machine object. The method has really returned, so its place on the stack is gone. And another thread, with another stack, may go on.

**41.** No. Ten small objects per second are nothing for the garbage collector. The risk that somebody awaits the `ValueTask` twice is higher than the benefit.

**42.** "The price is 5" never appears, and the program never ends. `Main` waits for a task that nobody finishes. The delay ends normally, and there is no error to see. [Problem 6](#problem-6-one-request-never-ends) is this case in production.

### Answers to chapter 16

**43.** Nothing. A console application has no synchronization context, so the rest of the method finds a free pool thread. In a window application, the same code can stop for ever.

**44.** The first half is mostly right: the *classic* deadlock doesn't happen there, because there is no synchronization context. Other circles of locks are still possible. The second half is wrong, because blocking leads to starvation under load.

### Answers to chapter 17

**45.** No. The door is in the memory of one process, and the test ran in one process. For two servers, the decision has to be made in the database, and the test has to include it.

**46.** A blocked thread is free again after 1 millisecond, so blocking doesn't show. With realistic waiting times, for example 300 milliseconds, the same test could look very different.

### Answers to chapter 18

**47.** Search elsewhere first. Few threads and an empty queue mean that nobody is waiting for a thread. Look at the duration of the calls to other services, at the pool of database connections and at locks.

**48.** All waiting requests are gone, and the process begins with an empty queue. The blocking code is still there, so the trouble comes back with the next rush.

### Answers to chapter 19

**49.** The blocked threads had limited how many requests reached the database at once. Async removed this brake, and nobody put a limit in its place. Limit the calls that go out, and look at the slowest queries.

**50.** For one customer, not at all, unless independent calls now run together. The benefit is that the page stays fast when many customers come, with fewer servers.

## 21. The rules at a glance

Use this chapter when you have read the guide before and want to have the rules in front of you. Each one has its reason and the way back to the explanation.

### The picture

![Map of the topic: await gives the thread back, and .Result holds it](images/book-map.svg)

*Follow the blue arrow and the red ones. They are the heart of the topic.*

### Rules, with their reason

| Rule | Because | Chapter |
| --- | --- | --- |
| Use `await` for every database, network and file call | A waiting thread is missing for other customers | [1](#1-why-async-exists-a-server-whose-threads-only-wait) |
| Do no heavy work before the first `await` | Until then, the method runs on the caller's thread | [2](#2-async-and-await-what-runs-first-and-what-runs-later) |
| Don't block with `.Result` or `.Wait()` | One request holds a thread and may need a second one | [4](#4-blocking-how-result-stops-a-server) |
| Start independent calls first, then await them | The call starts the work, and `WhenAll` only waits | [5](#5-taskwhenall-several-calls-at-once) |
| Return `Task`, not `void` | Without a task, nobody can wait or see the error | [6](#6-exceptions-where-an-error-goes) |
| On one `DbContext`, one query at a time | It has one connection and one list of objects | [7](#7-dbcontext-one-query-at-a-time) |
| Pass the token on | Cancelling is a request, and only listeners stop | [8](#8-cancellation-the-customer-leaves) |
| Finish what has changed something | A half-done purchase is worse than a late one | [8](#8-cancellation-the-customer-leaves) |
| Give each outside call a time limit | The default of `HttpClient` is 100 seconds | [9](#9-timeouts-and-retries-when-nobody-answers) |
| Repeat a payment only with the same key | After a timeout, you don't know what happened | [9](#9-timeouts-and-retries-when-nobody-answers) |
| Give later work a worker, a scope and storage | The request, its services and the process can end | [10](#10-work-after-the-answer-background-jobs) |
| Look and change in one step | Every `await` is a gap for others | [11](#11-race-conditions-one-helmet-left) |
| Limit how many calls run at once | `WhenAll` has no limit, and the other side has one | [12](#12-limits-not-too-many-at-once) |
| Use `ConfigureAwait(false)` in general libraries | A caller with a context might block | [16](#16-deadlock-and-configureawait) |

### Easy to mix up

| Not the same | The difference |
| --- | --- |
| Task and thread | A task stands for an operation. A thread runs code. |
| Concurrent and parallel | In progress during the same period, or running at the same instant |
| `Thread.Sleep` and `Task.Delay` | One holds the thread, and the other sets a timer |
| `WhenAll` and `WaitAll` | One can be awaited, and the other blocks |
| `WhenAny` and a real timeout | `WhenAny` stops nothing. A token can stop the work. |
| Starvation and deadlock | Too few threads, or a circle of waiting that never ends |
| `lock` and `SemaphoreSlim` | One has an owner and allows no `await`. The other only counts, and can be awaited. |
| At the same time and per second | `SemaphoreSlim` limits the first. A rate limiter limits the second. |
| Finished and successful | `IsCompleted` is also true after an error |

### What happens if ...

| If ... | Then ... | Chapter |
| --- | --- | --- |
| the awaited task is already finished | the method goes on without a pause | [2](#2-async-and-await-what-runs-first-and-what-runs-later) |
| a task fails and nobody awaits it | the error is lost, and the program goes on | [6](#6-exceptions-where-an-error-goes) |
| an `async void` method fails | the process normally ends | [6](#6-exceptions-where-an-error-goes) |
| one of the tasks in `WhenAll` fails | it still waits for all, and `await` throws one of the errors | [6](#6-exceptions-where-an-error-goes) |
| the customer leaves and the token isn't passed on | the work goes on for nobody | [8](#8-cancellation-the-customer-leaves) |
| the process ends while jobs are in a `Channel` | the jobs are lost | [10](#10-work-after-the-answer-background-jobs) |
| an exception leaves `ExecuteAsync` | the whole application stops, by default | [10](#10-work-after-the-answer-background-jobs) |
| two servers use a `SemaphoreSlim` | each has its own, so nothing is shared | [11](#11-race-conditions-one-helmet-left) |

### If you're lost

When a piece of `async` code confuses you, go back to the restaurant and ask four questions. Who holds a thread now? Who goes on, and where? What happens if it fails halfway? What if a thousand do it at the same time?

## Sources

### Official documentation

- [File access in .NET 6](https://devblogs.microsoft.com/dotnet/file-io-improvements-in-dotnet-6)
- [Thread pool, minimum number of threads](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads)
- [Debug thread pool starvation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation)
- [Kestrel options: synchronous I/O](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.server.kestrel.core.kestrelserveroptions.allowsynchronousio)
- [Task.WhenEach](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wheneach)
- [Best practices for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices)
- [Exceptions in pool threads](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool#exceptions-in-thread-pool-threads)
- [Common async bugs](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/common-async-bugs)
- [DbContext and threads](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues)
- [Cancellation token in an endpoint](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding)
- [HttpClient.Timeout](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout)
- [Request timeouts in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts)
- [Stripe: how long an idempotency key is kept](https://docs.stripe.com/api/idempotent_requests)
- [HTTP resilience in .NET](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- [Exceptions in a BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling)
- [Background tasks with hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services)
- [BackgroundService in .NET 10](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/10.0/backgroundservice-executeasync-task)
- [Exit code after a failed BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure)
- [The lock statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
- [Parallel.ForEachAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync)
- [HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid)
- [Efficient querying in EF Core](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Streaming from a web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types)
- [ValueTask, rules of use](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1)
- [Runtime async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async)
- [Task.Yield](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.yield)
- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [xUnit v3: async void tests](https://xunit.net/docs/getting-started/v3/migration)
- [dumpasync and other commands for a dump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/sos-debugging-extension)
- [Analyzer rule CA1849](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1849)

### How the programs were run

All results were produced on 25 December 2026 with the .NET SDK 10.0.116 on Ubuntu 24.04, on a cloud machine with four processor cores. The web server and the test client were two programs on the same machine. The load tests ran three times, each with a newly started server. The database was PostgreSQL 16, with EF Core 10. The table from inside the server in chapter 4 comes from a fourth run, with counters added to the endpoint. The tests of the running server used version 11.0 of `dotnet-counters`, `dotnet-stack` and `dotnet-dump`.

The endpoints are shown as briefly as possible. In the test application, some lines for measuring were around them. The short pieces of code without a result beside them were compiled, but not run. The SQL statement was not run.

**What wasn't tested:** old ASP.NET on the .NET Framework, a real desktop application, runtime async in .NET 11, a system with several servers, a real payment service, and any real cloud service. These parts rest on the documentation, on small programs that imitate the situation, or on general experience.

The restaurant picture, the recommendations and the choice of topics are judgments, and other engineers may decide differently. Claude, an AI assistant, researched and helped write this guide.
