# Async and Await in ASP.NET Core

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

Most people can answer the first question about async and await. The difficulty starts with the second one: "Why?", "And what happens then?", "How do you know?" This book is built around those follow-ups.

<!-- toc -->

- [How to use this book](#how-to-use-this-book)
- [1. Why async exists](#1-why-async-exists)
  - [1. What are async and await, and why do we use them?](#1-what-are-async-and-await-and-why-do-we-use-them)
  - [2. Does async make my code faster?](#2-does-async-make-my-code-faster)
  - [3. What is the difference between Thread.Sleep and Task.Delay?](#3-what-is-the-difference-between-threadsleep-and-taskdelay)
- [2. What await really does](#2-what-await-really-does)
  - [4. What happens, step by step, when the code reaches await?](#4-what-happens-step-by-step-when-the-code-reaches-await)
  - [5. Does calling an async method start a new thread?](#5-does-calling-an-async-method-start-a-new-thread)
  - [6. What happens if you call an async method without awaiting it?](#6-what-happens-if-you-call-an-async-method-without-awaiting-it)
- [3. Task and thread](#3-task-and-thread)
  - [7. What is the difference between a Task and a Thread?](#7-what-is-the-difference-between-a-task-and-a-thread)
  - [8. What is the difference between concurrency and parallelism?](#8-what-is-the-difference-between-concurrency-and-parallelism)
- [4. Blocking: .Result, .Wait() and starvation](#4-blocking-result-wait-and-starvation)
  - [9. Why should you not use .Result or .Wait()?](#9-why-should-you-not-use-result-or-wait)
  - [10. What is thread pool starvation, and how do you recognise it?](#10-what-is-thread-pool-starvation-and-how-do-you-recognise-it)
- [5. Deadlock and ConfigureAwait](#5-deadlock-and-configureawait)
  - [11. How does an async deadlock happen?](#11-how-does-an-async-deadlock-happen)
  - [12. What does ConfigureAwait(false) do?](#12-what-does-configureawaitfalse-do)
  - [13. What is a synchronization context?](#13-what-is-a-synchronization-context)
- [6. Under the hood](#6-under-the-hood)
  - [14. What does the compiler do with an async method?](#14-what-does-the-compiler-do-with-an-async-method)
  - [15. When would you use ValueTask instead of Task?](#15-when-would-you-use-valuetask-instead-of-task)
- [7. Task.Run and work that calculates](#7-taskrun-and-work-that-calculates)
  - [16. When should you use Task.Run?](#16-when-should-you-use-taskrun)
  - [17. How do you decide between async and parallel code?](#17-how-do-you-decide-between-async-and-parallel-code)
  - [18. What is the difference between Task.Run and Task.Factory.StartNew?](#18-what-is-the-difference-between-taskrun-and-taskfactorystartnew)
- [8. Several calls at once](#8-several-calls-at-once)
  - [19. How do you call three independent services as fast as possible?](#19-how-do-you-call-three-independent-services-as-fast-as-possible)
  - [20. What is the difference between Task.WhenAll and Task.WaitAll?](#20-what-is-the-difference-between-taskwhenall-and-taskwaitall)
  - [21. What does Task.WhenAny do?](#21-what-does-taskwhenany-do)
  - [22. Can you run two EF Core queries at the same time?](#22-can-you-run-two-ef-core-queries-at-the-same-time)
- [9. Exceptions, async void and lost tasks](#9-exceptions-async-void-and-lost-tasks)
  - [23. How are exceptions handled in async methods?](#23-how-are-exceptions-handled-in-async-methods)
  - [24. Why is async void dangerous?](#24-why-is-async-void-dangerous)
  - [25. What happens to an exception in a task that nobody awaits?](#25-what-happens-to-an-exception-in-a-task-that-nobody-awaits)
  - [26. Is return await different from returning the task directly?](#26-is-return-await-different-from-returning-the-task-directly)
- [10. Cancellation and timeouts](#10-cancellation-and-timeouts)
  - [27. How does cancellation work in .NET?](#27-how-does-cancellation-work-in-net)
  - [28. How do you add a timeout to a call?](#28-how-do-you-add-a-timeout-to-a-call)
  - [29. A payment call timed out. Do you try again?](#29-a-payment-call-timed-out-do-you-try-again)
- [11. Race conditions and limits](#11-race-conditions-and-limits)
  - [30. How can async code have a race condition?](#30-how-can-async-code-have-a-race-condition)
  - [31. What is the difference between lock and SemaphoreSlim?](#31-what-is-the-difference-between-lock-and-semaphoreslim)
  - [32. How do you limit the number of operations that run at once?](#32-how-do-you-limit-the-number-of-operations-that-run-at-once)
- [12. Work after the answer](#12-work-after-the-answer)
  - [33. How do you run work in the background in ASP.NET Core?](#33-how-do-you-run-work-in-the-background-in-aspnet-core)
  - [34. What happens if a BackgroundService throws an exception?](#34-what-happens-if-a-backgroundservice-throws-an-exception)
- [13. Async streams](#13-async-streams)
  - [35. What is IAsyncEnumerable, and when do you use it?](#35-what-is-iasyncenumerable-and-when-do-you-use-it)
  - [36. What is IAsyncDisposable?](#36-what-is-iasyncdisposable)
- [14. Quick answers to rarer questions](#14-quick-answers-to-rarer-questions)
  - [37. How do you test async code?](#37-how-do-you-test-async-code)
  - [38. What is a TaskCompletionSource?](#38-what-is-a-taskcompletionsource)
  - [39. What does Task.Yield do?](#39-what-does-taskyield-do)
  - [40. What is AsyncLocal?](#40-what-is-asynclocal)
  - [41. How do you report progress from an async method?](#41-how-do-you-report-progress-from-an-async-method)
  - [42. Can a constructor be async?](#42-can-a-constructor-be-async)
  - [43. What is ContinueWith, and would you use it?](#43-what-is-continuewith-and-would-you-use-it)
  - [44. How do you find async problems in a running system?](#44-how-do-you-find-async-problems-in-a-running-system)
- [15. Practise: code and scenarios](#15-practise-code-and-scenarios)
- [16. The last day before the interview](#16-the-last-day-before-the-interview)
- [All the questions](#all-the-questions)
- [Sources](#sources)

<!-- /toc -->

## How to use this book

### Where the questions come from

This book started with the interview questions from 32 sources: lists on websites, articles, public interview reports on Glassdoor, and one study of real interviews. Together they hold 416 questions about async, tasks and threads. Many ask the same thing in other words, so they were put together by topic. The table shows in how many sources each topic appears.

| Topic | Sources out of 32 | Chapter |
| --- | --- | --- |
| Deadlocks and blocking with `.Result` or `.Wait()` | 22 | 4, 5 |
| What async and await are, and why they exist | 19 | 1, 2 |
| `ConfigureAwait` and the synchronization context | 19 | 5 |
| Task and thread | 18 | 3 |
| Cancellation | 16 | 10 |
| `ValueTask` | 14 | 6 |
| The state machine inside | 13 | 6 |
| Race conditions, `lock` and `SemaphoreSlim` | 12 | 11 |
| Async streams | 12 | 13 |
| Exceptions | 11 | 9 |
| Background work and channels | 11 | 12 |

The most useful source is [MeetAssist](https://meetassist.io/interview-questions/csharp-dotnet), a company that says it counted the questions in 108 real .NET interviews between January and November 2026. Async and threading came up in 34 of them. Among these, the question asked most often was simply how async and await work.

Read these numbers with care. Websites copy from each other, and nobody can promise you which questions will come. What you can prepare is the understanding behind them, because there are far fewer ideas than questions.

### How a chapter works

Each chapter first explains one idea, with a small program and its real result. Then the interview starts. A numbered question comes with an answer that you can **say aloud** in about half a minute. After it come the follow-ups, and each one goes a little deeper than the last.

Cover the answers with a sheet of paper, and speak before you read. If you get stuck at the third "why?", you've found the exact place to read again.

**If time is short,** read chapters 1 to 5 first. Together they carry the topics that are asked about most, and the other chapters build on them. On the last day, use chapter 16.

### Before you start

You need to know C# methods and the basics of a web application. The code is for .NET 10. Lines such as `app.MapGet` belong in the `Program.cs` of an ASP.NET Core application, which needs no class around them. "Sources" at the end says how the programs were run.

## 1. Why async exists

*Asked in 22 of the 32 sources*

Imagine a small restaurant with four waiters. A guest orders, and the waiter takes the order to the kitchen. Cooking takes ten minutes. What does the waiter do in that time?

In a badly run restaurant, the waiter **stands at the kitchen door** until the food is ready. With five tables, the fifth guest can't even order, although nobody is really working. The kitchen isn't too slow, and there aren't too few waiters. They are only busy waiting.

In a well-run restaurant, the waiter leaves an **order slip** and goes to the next table. When the food is ready, a waiter who is free brings it. The food takes the same ten minutes, but four waiters can now serve a whole room.

![Two waiters: one stands at the kitchen, and one leaves a slip and serves other tables](images/waiter-timeline.svg)

*The kitchen needs the same time in both cases. What changes is what the waiter can do meanwhile.*

A web server has the same problem. Its waiters are **threads**. A thread is what runs your code, and it can run only one piece of code at a time. The kitchen is everything outside your program: a database, another service or a file. Waiting for such a thing is called **input and output**, or **I/O**.

This picture stays with us through the whole book:

| In the restaurant | In your program |
| --- | --- |
| A waiter | A thread |
| The team of waiters | The thread pool, which all requests share |
| The kitchen | A database, another service, a file |
| The order slip | A `Task` |
| Leaving the slip and serving somebody else | `await` |
| Standing at the kitchen door | A blocking call: `Thread.Sleep`, `.Result`, `.Wait()` |

### The same moment, twice: 200 customers

Here are both restaurants in code. Each page needs one second for the answer from a shipping company.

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

`Thread.Sleep` and `Task.Delay` stand for the slow call here, because both take exactly one second.

**Predict.** We send 200 requests at once to a server with four processor cores. How long does the slowest customer wait on each page?

**Observe.**

| Page | Fastest | Middle | Slowest | Most threads |
| --- | --- | --- | --- | --- |
| `/sync` | 1.0 s | 25.0 to 28.9 s | 26.0 to 29.0 s | 8 to 26 |
| `/async` | 1.0 s | 1.0 s | 1.0 s | 5 |

The test ran three times, each time with a newly started server. The table shows the lowest and the highest result. Server and test client ran on the same computer, so your numbers will be different. The difference between the two rows is what counts.

On the first page, nearly every waiter was at the kitchen door. The pool did hire more, but only slowly. On the second page, a handful of threads was enough.

**Remember:** `await` doesn't make the kitchen faster. It gives the thread back while your code waits, so that a few threads can serve many requests.

### 1. What are async and await, and why do we use them?

**Say this:** They let a method wait without holding a thread. When my code waits for a database or another service, `await` pauses the method and gives the thread back to the pool, so the thread can serve other requests. When the answer arrives, the method goes on. In a web application, that means more requests with the same number of threads. A single request doesn't get faster.

**"Why does it matter that a thread waits? A waiting thread uses no processor."**

That's true, and it's why the problem is easy to miss: the processor looks idle. But a thread is still something you have only a limited number of. Each one needs memory for its own stack, and the pool starts with about [one thread per logical processor](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads). When all of them wait, a new request has nobody to run it. It queues, even if it needs only a millisecond of work.

**"Then why not simply create 1,000 threads?"**

You could, and it would help for a while. But you pay with memory for each thread, and the operating system has to switch between them. Above all, you only move the limit: with 1,000 blocked threads, request 1,001 waits. An operation that waits asynchronously needs only a small object in memory, so ten thousand of them are no problem. Chapter 3 shows exactly that.

**"If no thread waits for the answer, who does?"**

For a call over the network, which includes most database calls, nobody in your program does. .NET hands the request to the operating system and the network card. When the answer comes in, the hardware tells the operating system, and the operating system tells .NET. Only then does a thread get work again: to run the rest of your method. So while the data travels, there is no thread that belongs to your request.

Files are an exception. On Linux, and for a file stream that wasn't opened for asynchronous use, [.NET lets a pool thread wait for the file](https://devblogs.microsoft.com/dotnet/file-io-improvements-in-dotnet-6). `await` still frees *your* thread, but another one is busy.

### 2. Does async make my code faster?

**Say this:** Not a single operation. If a query takes one second, `await` still takes one second, and it even adds a tiny bit of work. What improves is throughput, which means how many requests the server can finish per second. A single request gets faster only when it starts several independent operations together.

**"How many threads does it save? Can you estimate it?"**

Yes. Multiply the requests per second by the time each one waits. With 500 requests per second that each wait 0.2 seconds for a database, about 500 × 0.2 = 100 requests are waiting at any moment. If the waiting blocks, that is about 100 threads that do nothing. With `await`, it's 100 small objects.

**"When does async not help at all?"**

In three cases. When the work is calculation, because then the waiter cooks and can't leave. When there are so few users that threads are never short. And when something else is the limit: if the database can handle only 50 queries at a time, async lets more requests *reach* it, but it doesn't make it stronger. It can even make things worse, because the slow threads no longer hold back the crowd.

**"So should I make every method async?"**

No. Make a method async when it awaits something. A method that only calculates should stay synchronous, because `async` would add cost and promise a wait that isn't there. In a web application, the usual rule is: use the asynchronous version for every database, network and file call, and let `async` go all the way up to the endpoint.

### 3. What is the difference between Thread.Sleep and Task.Delay?

**Say this:** `Thread.Sleep` holds the thread for the whole time. `await Task.Delay` sets a timer and gives the thread back. So `Thread.Sleep` in a web request takes a thread away from other users, and `Task.Delay` doesn't.

**"How can Task.Delay wait without a thread?"**

It registers a timer. The timers of the program share one mechanism that wakes up when the next one is due. When your time is over, it completes the task, and the rest of your method is queued to run. A thousand delays need a thousand small timer entries, not a thousand threads.

## 2. What await really does

*Asked in 20 of the 32 sources*

Many people say "await waits for the result". That's not wrong, but it hides the interesting half: *who* waits? The **method** waits. The **thread** doesn't.

Follow the numbers in this program:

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

Three things surprise people here:

- Calling `GetPriceAsync` runs it **at once**, on the same thread. Line 2 comes before line 3.
- At the first `await` on something unfinished, the method returns to its caller with a `Task`. That's why line 3 can print although the price doesn't exist yet.
- The caller's own `await` then pauses `Main` as well. When the price is there, both go on, first the inner method and then the outer one.

In the restaurant, the waiter takes the order, brings it to the kitchen and gets a slip. Until then, nothing has been "in the background". Only the cooking happens without the waiter.

### When await doesn't wait

If the task is already finished, there's nothing to wait for, and the method simply goes on. This method remembers prices it has seen before:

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

The second call found its value and returned a finished task. No pause took place, and the same thread went straight on. An `async` method runs like a normal method **until it reaches something that isn't finished yet**.

**Remember:** `await` asks "is it finished?" If it is, the code goes on. If it isn't, the method returns an unfinished task to its caller, and the rest runs later.

### 4. What happens, step by step, when the code reaches await?

**Say this:** First the method on the right is called, and it runs until its own first real wait. It returns a task. `await` checks whether that task is finished. If yes, my method just continues. If not, my method saves where it is and returns a task to its caller, and the thread is free. When the awaited task finishes, the rest of my method is scheduled, and it continues with the result or the exception.

**"Which thread runs the rest of the method?"**

In ASP.NET Core, any free thread of the pool. In a test, eight requests printed the thread number before and after an `await`, and seven of them went on with a different thread. In a desktop application, the rest runs on the window thread again, because there `await` finds a synchronization context. Chapter 5 explains it.

**"Then how does the method still know its local variables?"**

They don't stay on the thread's stack. The compiler turns the method into an object with a field for each variable that is needed after the `await`. The new thread gets this object and goes on. Chapter 6 opens it up.

**"Does something that is tied to the thread get lost?"**

Yes, such as a value in a `[ThreadStatic]` field. That's why there is `AsyncLocal<T>`, which follows the logical flow of your code instead of the thread. .NET carries it in the *execution context*, and `await` restores that context before your method goes on.

### 5. Does calling an async method start a new thread?

**Say this:** No. The method starts on the thread that calls it, and runs like any other method until the first `await` that isn't finished. The `async` keyword creates no thread. It only allows `await` in the method and lets the compiler build the pausing.

**"So if I do heavy work before the first await, who is blocked?"**

Your caller. A loop that calculates for two seconds before the first `await` holds the caller for two seconds, although the method is called `SomethingAsync`. In a desktop application, the window freezes.

**"What if there is no await in the method at all?"**

Then it runs completely synchronously and returns a finished task. Older compilers warned about it with CS1998. The .NET 10 SDK used for this book stayed silent, so don't rely on a warning. For example, someone writes `async Task` around `Thread.Sleep` and believes that it is now asynchronous. It isn't: the thread still waits.

**"What should I write if an interface demands a Task but I have nothing to await?"**

Leave out `async`. Return `Task.CompletedTask`, or `Task.FromResult(value)` if there is a result. One detail changes: without `async`, an exception is thrown directly at the caller instead of being stored in the task.

### 6. What happens if you call an async method without awaiting it?

**Say this:** It starts and runs, but nobody knows when it ends or whether it failed. My code goes on immediately. In an `async` method, the compiler warns with CS4014. An exception stays in the task, where nobody looks at it. And in a web request, the request can end first, so services such as the `DbContext` are already closed when the forgotten work wants to use them.

**"Isn't that useful when I don't need the result?"**

You may not need the result, but you usually need to know that it happened. "Send the confirmation mail" has no result, but if it fails silently, the customer calls you. Chapter 12 shows how to hand such work over safely.

**"Is it the same if I store the task and await it later?"**

No, that's a good technique. The work starts at once, you do something else, and then you await the task. You see the result and the exception, only later. This is how several calls run at the same time in chapter 8. The rule isn't "await immediately" but "await every task at some point".

## 3. Task and thread

*Asked in 22 of the 32 sources*

A **thread** is a worker. A **task** is a promise that something will be finished, and it later holds the result or the error. The waiter is not the order slip.

| | Thread | Task |
| --- | --- | --- |
| What it is | Something that runs code | An object that stands for an operation |
| In the restaurant | A waiter | The order slip |
| Gives a result | No | Yes, with `Task<TResult>` |
| Reports an error | An unhandled one ends the program | Stored, and thrown when you await |
| Cost | Its own stack, known to the operating system | A small object |

`Task` stands for an operation without a result, and `Task<TResult>` for one that ends with a value of type `TResult`.

A task doesn't even need a thread. We can prove it:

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

Ten thousand slips, two waiters. The operations wait for a timer, and a timer needs nobody to stand beside it.

### Concurrency and parallelism

**Concurrency** means that several things are in progress in the same period. **Parallelism** means that several things are being worked on at the same instant. One waiter with five tables is concurrent. Two waiters who carry plates at the same moment work in parallel.

Asynchronous code gives you concurrency, and one thread can be enough for it. Parallelism needs several threads and several processor cores.

**Remember:** A thread does work. A task tells you about work. Many tasks can be unfinished while no thread is working on them.

### 7. What is the difference between a Task and a Thread?

**Say this:** A thread is a worker of the operating system that runs code. A task is an object that represents an operation, with a state, a result or an exception. A task may use a thread, for example with `Task.Run`, but a task for a database call uses none while it waits. In modern code I work with tasks and let the thread pool manage the threads.

**"Then does Task.Run create a thread?"**

It puts the work in the queue of the thread pool. A pool thread that is free takes it. A new thread is created only if the pool decides that it needs one.

**"What is the thread pool, and why do we need it?"**

It is a group of threads that .NET keeps and reuses. Creating a thread costs time and memory, and most pieces of work are very short. So the threads stay, take the next piece from a queue, and nobody has to create or end them. ASP.NET Core runs your requests on this pool, too.

**"How does the pool decide to add a thread?"**

Up to its minimum, it adds threads as soon as there is work. The [default minimum is the number of logical processors](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads). Above that, it is careful and [adds only one or two per second](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation), because more threads than processors help only if some of them are blocked. For blocking calls on tasks, it has added them faster since .NET 6. This is the reason why blocking hurts so much in a sudden rush.

**"When would you create a thread yourself?"**

Rarely: for work that keeps one thread busy for the whole life of the program, or when a library needs special settings for its thread.

### 8. What is the difference between concurrency and parallelism?

**Say this:** Concurrency means that several operations are in progress at the same time, even if only one is worked on at any instant. Parallelism means that they really run at the same instant on several cores. Async is mainly about concurrency while waiting. `Parallel.For` is about parallel calculation.

**"Can async code run in parallel, too?"**

Yes. In ASP.NET Core, when two awaited operations finish at the same moment, two pool threads can run the code after them at the same instant. So "there is only async and no thread in my code" doesn't protect shared data. Chapter 11 shows two ways in which that goes wrong.

**"Give me an example where you'd choose one or the other."**

For three service calls, I use `Task.WhenAll`, because the program only waits. To resize 500 pictures, I use `Parallel.ForEach`, because the processor is the bottleneck.

## 4. Blocking: .Result, .Wait() and starvation

*Asked in 22 of the 32 sources*

Now the waiter has an order slip, but goes to the kitchen door anyway and stands there until the food is ready. That is `.Result`:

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

The method `GetPriceAsync` is written well. It gives its thread back. But the endpoint calls it and then holds *its own* thread until the answer is there. This is called **sync over async**: synchronous code that blocks on asynchronous code.

It's worse than it looks. After the second is over, `GetPriceAsync` has one more line to run, and that line **may need another thread** from the pool. If all of them stand at the kitchen door, the food is ready and there is nobody to carry it.

**Predict.** We send the same 200 requests. In chapter 1, the page with `Thread.Sleep` finished its first customer after one second. When will half of the customers be finished here?

**Observe.**

| Page | Fastest | Middle | Slowest | Most threads |
| --- | --- | --- | --- | --- |
| `/result` | 2.3 to 11.1 s | 10.1 to 11.1 s | 11.1 to 12.1 s | 66 to 71 |

A few customers were lucky in two of the runs. Most of the others waited about ten seconds, and then nearly all of them were served at once. This is what the first run looked like from inside:

| After | Threads | Waiting work |
| --- | --- | --- |
| 0 s | 6 | 3 |
| 1 s | 23 | 181 |
| 2 s | 31 | 162 |
| 4 s | 41 | 146 |
| 6 s | 50 | 122 |
| 8 s | 58 | 99 |
| 10 s | 66 | 78 |
| 12 s | 71 | 0 |

"Waiting work" is the queue of the thread pool. The pool keeps adding threads, but new requests take them, and they block as well. The last line of `GetPriceAsync` stands in the same queue. When it has run at last, the finished answer still has to be sent, and that needs a moment on a pool thread, too. In a further run, we counted inside the server: after ten seconds, 100 of the 200 endpoints had their price, and no customer had received an answer.

This state is called **thread pool starvation**: there is work to do, but no free thread to do it. The dangerous sign is that the processor has almost nothing to do meanwhile.

### Three ways to block, and one that doesn't

All of these hold the thread: `.Result`, `.Wait()` and `.GetAwaiter().GetResult()`. The last one looks more clever, but it differs only in the exception:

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

`.Result` and `.Wait()` put the exception into an `AggregateException`. `GetResult()` throws the original one, like `await` does. The thread is blocked in the first two lines of that output, and only `await` lets it go.

**Remember:** `.Result` holds one thread, and the answer may need a second one to finish. Under load, that is how a server stops although its processor is idle.

### 9. Why should you not use .Result or .Wait()?

**Say this:** Because they block the thread until the task is finished, and that takes away the whole benefit of async. In ASP.NET Core, many blocked threads lead to thread pool starvation: new requests queue although the processor is idle. In applications with a synchronization context, such as desktop applications or old ASP.NET, it can even cause a deadlock. I use `await` all the way up.

**"Why is one .Result such a problem? It's only one thread."**

It's one thread *per request*. With 200 requests at the same moment, it's 200 threads. And the task often needs a further thread to run its last lines. So the code uses more threads exactly when there are the fewest free ones.

**"My tests are green, and it works on my computer. Why?"**

Because with one user, there is always a free thread. The mistake costs almost nothing until the number of requests is higher than the number of threads the pool can offer quickly. That's why it shows up in production, at the busiest hour, and only a load test finds it earlier.

**"Is .Result ever acceptable?"**

When the task is certainly finished, it doesn't block. After `await Task.WhenAll(a, b)`, reading `a.Result` is safe, though `await a` is just as good and nobody has to think about it. Blocking can also be acceptable in a small console tool. In code that handles requests, I avoid it.

**"And if an old interface is synchronous, but I must call async code?"**

First I ask whether the interface can get an async method, or whether the library has a synchronous version, because that needs only one thread. If neither works, I block in one single place, write down why, and test it with realistic load. Wrapping the call in `Task.Run(...).Result` avoids the synchronization context, and with it the classic deadlock, but the request now needs a second thread even to begin the call.

### 10. What is thread pool starvation, and how do you recognise it?

**Say this:** All pool threads are busy, mostly blocked, and work queues up because no thread is free. The typical signs come together: response times rise for all endpoints, even the simple ones, the processor is far from full, and the number of threads climbs slowly but steadily.

**"Show me how you would prove it."**

I'd watch three numbers with `dotnet-counters`: the threads in the pool, the length of its queue, and the processor. A queue that stays long while the processor has room is the strongest hint. Then I'd look at what the threads are doing with `dotnet-stack`. If many of them sit in the same method below a `.Result` or `.Wait()`, I've found the place. [Microsoft describes the same path](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation).

**"Could a slow database look the same?"**

Yes, from outside. That's why one number isn't enough. If the code awaits correctly and the database is slow, the requests that use it are slow, but a simple endpoint such as `/ping` still answers at once, and the queue of the pool stays short. With starvation, `/ping` is slow as well. In the test above, one `/ping` sent during the rush needed 9.8 to 10.8 seconds.

**"The system is down now. What do you do first?"**

I separate first aid from the cure. More servers or a higher minimum with `ThreadPool.SetMinThreads` can bring the site back, because more threads are there at once. That only hides the cause. The cure is to replace the blocking calls with `await`. While I look for them, I'd also check what changed: a new release, a slower dependency, or more traffic.

**"Which hidden blocking calls would you look for?"**

`.Result`, `.Wait()` and `.GetAwaiter().GetResult()` are easy to search for. Harder to see are synchronous versions of I/O, such as `ToList()` on a database query instead of `ToListAsync()`, `Thread.Sleep`, a `lock` that many requests want, and a library that blocks inside.

## 5. Deadlock and ConfigureAwait

*Asked in 25 of the 32 sources, more than any other chapter*

Starvation is slow, but it can end. A **deadlock** never ends: two sides wait for each other.

Imagine a restaurant with a strict rule: *only the waiter who opened a table may serve it.* The waiter brings the order to the kitchen and stands at the door. The food is ready. But only this waiter may take it to the table, and this waiter doesn't move before the food is on the table.

![The circle of a deadlock: the thread waits for the task, and the task waits for the thread](images/deadlock.svg)

*Break one of the two arrows, and the circle is gone. `await` breaks the first one. `ConfigureAwait(false)` breaks the second.*

In .NET, the strict rule is called a **synchronization context**. It decides where code goes on after an `await`. A window application has one, because only the window's own thread may change a button. Old ASP.NET, on the .NET Framework, had one too: only one thread at a time could work on a request.

**ASP.NET Core has none.** A test shows it: we asked for `SynchronizationContext.Current` in an endpoint, and the answer was "none". So this deadlock doesn't happen there by itself. What you get there instead is the starvation of chapter 4.

### See it happen

To show the deadlock, we need a context. This program builds the smallest possible one: a single thread that runs all the work, like the thread of a window. Then it blocks that thread with `.Result`.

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

```text
await                             finished after 3 s? False
await with ConfigureAwait(false)  finished after 3 s? True
```

"False" means that it never finished. The rest of `PlainAsync` was sent back to the one thread, and that thread stood at `.Result`. It would stay like this for ever. In the second version, `ConfigureAwait(false)` said "any waiter may finish this", so a pool thread did it, and `.Result` got its value.

### Starvation and deadlock side by side

| | Starvation | Deadlock |
| --- | --- | --- |
| What happens | Too few free threads | A circle of waiting |
| Does it end? | It can, when enough threads arrive | No, unless something breaks the circle |
| Needs many requests | Yes | No, one is enough |
| Typical place | ASP.NET Core under load | Desktop applications, old ASP.NET |
| Cure | `await` instead of blocking | `await` instead of blocking |

**Remember:** The deadlock needs two things together: somebody blocks the one thread that is allowed to go on, and the code after `await` insists on that thread.

### 11. How does an async deadlock happen?

**Say this:** A thread with a synchronization context, such as the window thread, calls an async method and blocks with `.Result`. Inside, `await` has remembered that context and wants to continue there. But the thread is blocked and waits for exactly this method. Each waits for the other. The best fix is to use `await` instead of `.Result`.

**"Can this happen in ASP.NET Core?"**

Not this classic form, because ASP.NET Core has no synchronization context. The code after `await` can go on with any pool thread. Blocking is still harmful there, because it leads to starvation. If someone says "`.Result` is fine in ASP.NET Core, it can't deadlock", the first half is the mistake.

**"Why does the same code work in a console application?"**

For the same reason: a console application has no context by default. The code after `await` runs on a pool thread while the main thread is blocked. That's a trap for libraries. A test in a console says nothing about how the library behaves when a window application blocks on it.

**"Can there be other deadlocks in ASP.NET Core?"**

Yes, whenever there is a circle. Two requests can each hold one lock and wait for the other's. Or a method takes a `SemaphoreSlim` and calls a second method that wants the same one. Async isn't the cause there, but no processor use and no progress look just the same.

**"No thread is blocked, the queue is empty, and one request never ends. How do you find it?"**

Then something is waiting for a task that nobody finishes: a `SemaphoreSlim` that wasn't released, or a `TaskCompletionSource` that was forgotten. No thread stands there, so the thread stacks show nothing. The last line in the log of this request tells me where it stopped. If that isn't enough, I take a memory dump with `dotnet-dump`. Its command [`dumpasync`](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/sos-debugging-extension) lists the async methods that are still waiting. Afterwards, I give that wait a time limit, so that it fails with an error next time.

### 12. What does ConfigureAwait(false) do?

**Say this:** It tells `await` that the rest of the method doesn't have to go back to the captured context. The code can continue on any pool thread. That saves the way back, and it prevents the classic deadlock if a caller blocks. It is meant for general library code. In ASP.NET Core application code it changes practically nothing, because there is no context to return to.

**"So does it make code run on another thread?"**

Not by itself. It removes a wish, and it doesn't give an order. If the awaited task is already finished, the method goes straight on, on the same thread and still inside the context. That is why a library needs it at *every* `await`, and not only at the first.

**"Would you write it everywhere in an ASP.NET Core project?"**

No. It would add noise without a benefit. I'd use it in a library that others may call from a window application. Microsoft's own [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/) gives the same advice: general-purpose libraries yes, application code normally no.

**"If it prevents deadlocks, why isn't it the cure for .Result?"**

Because it must be right in every method down the chain, including code that isn't yours. One forgotten place brings the deadlock back. And even where it works, the thread is still blocked. It limits the damage in a library, and `await` at the top removes the cause.

**"What happens if I use it in a button click and then change a label?"**

The code after it may run on a pool thread, and changing the label from there throws an exception, because only the window thread may do that. Code that touches the window needs the context, so it must not use `ConfigureAwait(false)` before that point.

### 13. What is a synchronization context?

**Say this:** It is an object that says how to send work to a certain place, for example to the window thread. `await` looks for the current one, remembers it, and sends the rest of the method there. If there is none, the rest runs on whichever thread completes the task, normally one of the pool.

**"Why did Microsoft leave it out of ASP.NET Core?"**

Without it, there's less work at every `await`, and any free thread can go on. It also removes the classic deadlock. The price is that you lose a protection which many people didn't know they had: in old ASP.NET, only one thread at a time worked on a request. In ASP.NET Core, two tasks that you start in one request can really run at the same instant.

**"What does that mean for HttpContext?"**

It is [not safe to use from several threads](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices). If I start parallel work in a request, I first read what I need from it, such as the path or the user, into normal variables, and pass those on.

## 6. Under the hood

*Asked in 16 of the 32 sources*

You can use `await` for years without this chapter. In a senior interview, it's often where the follow-ups lead: how can a method stop in the middle and go on later?

A normal method can't. Its local variables live on the stack of the thread, and when the method returns, they're gone. So the compiler rewrites an `async` method as an object that remembers two things: **where** it stopped, and **what** it still needs. This is called a **state machine**.

In the restaurant, it's the note on the slip: "table 7, starters are done, bring the main course next". With such a note, any waiter can go on.

Here is a small one written by hand. It does what the compiler would do for a method with one `await`:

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

Read `MoveNext` slowly, because it answers half of all the follow-ups. The first call runs until the wait, writes the next step into `_state`, says "call me again when it's finished", and **returns**. This `return` is the moment in which the thread becomes free. Later, somebody calls `MoveNext` again. It skips the first part, takes the result and finishes the task for its caller.

The real code from the compiler also handles exceptions and avoids an object where it can, but the idea is the same.

### Task and ValueTask

If a method usually has its answer ready, as with the saved prices in chapter 2, it still has to create a `Task` object for most results. That is cheap, but in code that runs millions of times, the garbage collector notices it. `ValueTask<TResult>` can hold the result directly, without that object.

The price is a set of rules. A `ValueTask` may be [awaited only once](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1), and you must not read its result before it's finished. The object behind it may already be in use for another operation.

```csharp
ValueTask<int> price = GetPriceAsync("Delhi");
int first = await price;
int second = await price;          // wrong: the result is undefined
```

**Remember:** At the first real wait, the method writes down its position and *returns*. Going on means that somebody calls it again.

### 14. What does the compiler do with an async method?

**Say this:** It turns it into a state machine: a type with a field for the position, fields for the variables that must survive a wait, and a method called `MoveNext`. At an unfinished `await`, it stores the position, registers itself to be called later, and returns. When the task is finished, `MoveNext` is called again and jumps to the saved position.

**"Where are the local variables kept while the method waits?"**

In the fields of the state machine, on the heap. In a release build, the state machine is first a struct. It is moved to the heap only when the method really has to wait. So a call that never waits is cheaper.

**"Who calls MoveNext the second time?"**

The task that was awaited. It holds a list of what to run when it finishes, called its **continuations**. When it completes, it runs them or hands them to the right place: to the captured context if there is one. Otherwise, the thread that completed the task usually runs the continuation directly, and in ASP.NET Core that is normally a thread of the pool.

**"What does async cost, then?"**

A few objects when the method really waits, and some work to store and restore the position. Next to a database call of several milliseconds, you won't notice it. In a tiny method that is called millions of times in a loop, you can. There I'd measure, and then perhaps await once outside the loop.

**"Can the compiler's work be avoided altogether?"**

There is a new approach called [runtime async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async). The runtime itself pauses the method, instead of a state machine from the compiler. It is a preview feature in .NET 11, and you have to switch it on. The way you write and reason about `await` stays the same. It wasn't run for this book.

### 15. When would you use ValueTask instead of Task?

**Say this:** `Task` is my default. I use `ValueTask` when a method is called very often, usually has its result ready, and a measurement shows that the task objects matter. A typical case is a cache or a buffer that rarely has to wait. In exchange, the caller may await it only once.

**"Why not use it everywhere, if it can save memory?"**

Because it's easier to use wrongly. You can't await it twice, and you can't pass it directly to `Task.WhenAll`. If the method really waits most of the time, there is no saving: a task or something similar is needed anyway. And a `ValueTask` is bigger to copy than one reference.

**"What goes wrong if somebody awaits it twice?"**

The result is undefined. It may work in every test, because an ordinary `Task` was behind it. With a reused object behind it, you could get the answer of a different operation. If I need it twice, I call `AsTask()` once and keep that task.

**"Does Task always create an object, then?"**

No. For an operation without a result, the runtime can use one finished task again and again, and it also keeps tasks for a few common values, such as `true`, `false` and small numbers. So the benefit of `ValueTask` can be smaller than expected. That's one more reason to measure.

**"The cache is empty, and 500 requests ask for the same price at once. What happens?"**

All 500 find nothing and call the service, although one call would be enough. That is a race condition without wrong data, but with a lot of load. I keep the running task for each key, so that the others await the same one. If it fails, it must leave the cache, or everybody gets the old error. .NET has `HybridCache`, which [does this for you within one server](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid).

## 7. Task.Run and work that calculates

*Asked in 12 of the 32 sources*

So far, the kitchen did the work and the waiter only waited. Now a guest orders a salad that the **waiter has to make**. There's no slip to leave and nobody else to do it. The waiter is busy until the salad is ready.

This is **CPU-bound** work: calculating, resizing a picture, creating a PDF. The opposite is **I/O-bound** work, where your program waits for something outside.

People often try to repair it like this:

```csharp
app.MapGet("/cpu", () => Work());                        // calculates

app.MapGet("/cpu-run", async () => await Task.Run(() => Work()));
```

`Task.Run` gives the work to a thread of the pool. But the request was *already* running on a thread of the pool. One waiter hands the salad to another waiter, and still one waiter is busy.

**Predict.** We send 100 requests at once to each page, on four cores. Does `Task.Run` help?

**Observe.**

| Page | Fastest | Middle | Slowest |
| --- | --- | --- | --- |
| `/cpu` | 0.1 to 2.3 s | 2.3 s | 2.3 to 2.4 s |
| `/cpu-run` | 0.1 to 0.3 s | 2.2 to 2.3 s | 2.3 to 2.4 s |

There is no difference that matters. The processor had a fixed amount of work, and `Task.Run` doesn't make it smaller. While it was working, a simple `/ping` waited about two seconds on both pages.

### Where Task.Run is right

In a desktop application, it's a good tool. There, one special thread draws the window. If it calculates, the window freezes. `Task.Run` moves the calculation to a pool thread, and the window stays alive. The calculation isn't faster, but it's in a better place.

A web server has no such special thread. For heavy work, there are other answers: do less of it, save the result, limit how many run at once, or move it to a separate worker (chapter 12).

**Remember:** `Task.Run` moves work to another pool thread. It doesn't remove work, and on a web server the other thread comes from the same team.

### 16. When should you use Task.Run?

**Say this:** For work that calculates and must not hold the current thread, mainly to keep the window of a desktop application responsive. I don't use it around I/O, because `await` already frees the thread there. In ASP.NET Core, I normally don't use it in a request, because the request already runs on a pool thread.

**"What happens if I wrap a synchronous database call in Task.Run?"**

The call still blocks a thread, only a different one. In a web application you gain nothing and pay for the change of threads. The method now looks asynchronous, so the next developer trusts it. The honest fix is the asynchronous version of the call. [Microsoft gives the same advice](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices).

**"And if the library has only a synchronous version?"**

Then a thread will be blocked, and the question is how many at once. I'd call it directly, and limit the number of parallel calls so that they can't use up the pool. In the long run, I'd look for a library with real asynchronous calls.

**"Is Task.Run useful for parallel calculation in a request?"**

It can make one request faster, because it uses several cores. But it takes those cores from the other users. With one user it looks great, and under load it's worse. I'd do it only for a rare request, with a limit, and after measuring under realistic load.

### 17. How do you decide between async and parallel code?

**Say this:** I ask what the operation is doing. If it waits for a database, a file or a service, it's I/O-bound, and I use `await`. If it calculates, it's CPU-bound, and I use one thread, or several with `Parallel` when there are free cores. Many real operations have both parts, and then I treat each part in its own way.

**"How do you find out which one it is?"**

I look at the processor while it runs. If one core is full, it calculates. If the processor is idle and the operation still takes a long time, it waits. A profiler or a trace then shows the exact method.

**"What about a report that reads from the database and then creates a PDF?"**

The reading gets `await`. The PDF calculates, so it holds a thread in any case. If a report takes a few milliseconds, I leave it in the request. If it takes seconds, I accept the job, answer with 202, and let a worker create it.

### 18. What is the difference between Task.Run and Task.Factory.StartNew?

**Say this:** `Task.Run` is the simple version with safe defaults, and it understands async code. `StartNew` is older and has more options. With an async lambda it returns a task *inside* a task, so one `await` only waits until the inner one has started.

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

**"Why did StartNew need zero seconds?"**

The outer task means "the lambda has returned". An async lambda returns at its first real wait, so that happens at once. The delay belongs to the inner task, which nobody awaited. `Task.Run` unwraps the inner task for you. With `StartNew`, you'd need `.Unwrap()`.

**"When would you still use StartNew?"**

For one of its options, mainly `TaskCreationOptions.LongRunning`. It hints that the work will hold a thread for a long time, and .NET then normally gives it a thread of its own. It makes no sense with an async lambda, because that thread would be needed only until the first `await`.

## 8. Several calls at once

*Asked in 10 of the 32 sources*

A product page needs the stock, the price and the reviews. No call needs the answer of another. A waiter with three orders for the same table wouldn't bring the first one, wait for the food, and only then bring the second. All three slips go to the kitchen together.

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

One after another, the times add up. Together, only the slowest one counts. Notice what makes the difference: the calls run together because they were **started** before the first `await`. `Task.WhenAll` doesn't start anything. It gives you one task that is finished when all of them are.

### The trap: one DbContext

Now two of the calls are database queries on the same `DbContext` of Entity Framework Core:

```csharp
var count = db.Orders.CountAsync();
var total = db.Orders.SumAsync(order => order.Total);
await Task.WhenAll(count, total);            // don't do this
```

We ran this in 100 requests against a PostgreSQL database. In 97 of them, it failed with this message:

```text
A second operation was started on this context instance before a previous
operation completed
```

In the other three, the first query was finished before the second one started. That's what makes this mistake dangerous: with a fast local database, it can pass a test.

A `DbContext` is [made for one operation at a time](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues). Await each query before you start the next. If two slow queries really should run together, give each its own context from an `IDbContextFactory`.

**Remember:** Start independent calls first, then await them all. On one `DbContext`, always one query at a time.

### 19. How do you call three independent services as fast as possible?

**Say this:** I start all three tasks without awaiting them, and then I await `Task.WhenAll`. The total time is close to the slowest call instead of the sum. Before I do that, I check that they are really independent and don't share something that isn't safe, such as one `DbContext`.

**"What does WhenAll add? I could await the three tasks one by one."**

If all goes well, the time is the same, because they're already running. The difference comes with errors. If the first `await` throws, you leave the method while the other two are still running, and nobody sees their errors. `WhenAll` waits for all of them, even if one fails early.

**"One of the three is only for reviews, and it is down. Should the whole page fail?"**

That's a business decision, and I'd ask. Usually price and stock are needed, and reviews are optional. So I catch the error inside the method that loads the reviews and return an empty list there. Then `WhenAll` sees a successful task. I'd also give that call a short time limit and log the failure.

**"Would you do the same for 5,000 calls?"**

No. `WhenAll` has no limit, because everything has been started before it sees the tasks. 5,000 calls at once can overload the other service or use up connections. Chapter 11 limits them.

**"Do these calls run on three threads?"**

While they wait, they need none. When the answers arrive, pool threads run the rest of each method, and that can be the same thread or different ones.

### 20. What is the difference between Task.WhenAll and Task.WaitAll?

**Say this:** `WhenAll` returns a task that I can await, so the thread is free meanwhile. `WaitAll` blocks the current thread until everything is finished. In a web application I use `WhenAll`.

**"And how do their errors differ?"**

`WaitAll` throws an `AggregateException` with all the errors. `await Task.WhenAll(...)` throws only one of them, although the task holds them all. Chapter 9 shows how to read the rest.

### 21. What does Task.WhenAny do?

**Say this:** It returns a task that finishes as soon as the first of several tasks has finished, and its result *is* that task. "Finished" can also mean failed. So I still have to await the task I get back to see its result or its exception.

**"What happens to the tasks that lost?"**

They run on. `WhenAny` stops nothing. If I don't need them any more, I have to cancel them with a token. And if I never look at them, their errors get lost.

**"Would you use it for a timeout?"**

People did, with `WhenAny(work, Task.Delay(1000))`. The work goes on after the timeout, which is easy to forget. Today I pass a token with a time limit, so the work can really stop. If a method accepts no token, `task.WaitAsync(timeout)` is the shorter way, but it also stops only the *waiting*.

**"I want to handle each result as soon as it arrives. How?"**

Since .NET 9, there has been [Task.WhenEach](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wheneach). It gives the tasks in the order in which they finish, and you loop over them with `await foreach`. Before that, people called `WhenAny` in a loop, which gets slow with many tasks.

### 22. Can you run two EF Core queries at the same time?

**Say this:** Not on the same `DbContext`. It handles one operation at a time and isn't thread-safe. I await the queries one after another, or I create a separate context for each with `IDbContextFactory`. Before I do that, I check whether one better query could bring all the data.

**"Isn't async exactly for that?"**

Async frees the *thread* while the query runs. It says nothing about whether the *object* can do two things at once. A waiter can leave after giving the slip to the kitchen. But one order pad can't be used by two waiters who write at the same moment.

**"You call two different services in a WhenAll, each with its own repository. Can it still fail?"**

Yes. The two services belong to the same request, and `DbContext` is registered as scoped by default, which means one object for each request. So both use the same context, although the code doesn't show it. I check the lifetime before I run anything in parallel.

**"What do I give up with two contexts?"**

Each uses its own database connection, so one request takes two from the connection pool. The two queries also don't share a transaction, so they may see slightly different states of the data. And an object loaded by one context isn't tracked by the other.

## 9. Exceptions, async void and lost tasks

*Asked in 14 of the 32 sources*

What if the kitchen drops the plate? With a slip, there's a clear answer: the bad news is written on the slip, and whoever picks it up reads it. When an `async Task` method fails, .NET **stores the exception in the task**, and `await` throws it again at the place where you wait. So `try` and `catch` around `await` work as in normal code.

This leads to a question that is asked a lot: what if two of three calls fail?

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

```text
Reviews finished
Caught: Stock failed
In the task: Stock failed
In the task: Price failed
```

`await` throws only **one** exception, but the task keeps **both**. And "Reviews finished" comes first: `WhenAll` waited for the last call, although the first one had failed long before.

### An order without a slip

A method can also be `async void`. Then there's no task, which means: no slip. Nobody can wait for it, and the bad news has nowhere to go.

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

**Predict.** Two methods fail in the same way. There's a `try` around both. What does the program print?

```text
Forgotten task: no error to see
Unhandled exception. System.Exception: The mail server is down
   at Program.SendMail()
   ...
```

The first failure is silent. The task holds the error, but nobody looked. The second one **ends the whole program**, and the `catch` didn't help. A `catch` only sees what is thrown on its own way through the code, or what comes out of an `await`. When `SendMail` failed, `Main` had long passed the call. Since there was no task to store the exception in, .NET threw it on a pool thread, and [an unhandled exception there ends the process](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool#exceptions-in-thread-pool-threads). On a web server, that takes down every request.

### async void in disguise

You may never write `async void`, and still have it. `List<T>.ForEach` expects a method that returns nothing, so an async lambda becomes `async void`:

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

`ForEach` was "done" before a single order was saved. A normal `foreach` loop with `await` does what you mean.

**Remember:** A task carries the error to whoever awaits it. No `await` means nobody sees it, and `async void` means that nobody *can*.

### 23. How are exceptions handled in async methods?

**Say this:** If an `async Task` method throws, the exception is stored in the task. It's thrown again when I await the task, so I put `try` and `catch` around the `await`. If nobody awaits, nobody sees the error. With `async void`, there's no task, and I can't catch it from outside.

**"The method throws in its first line, before any await. Where does the exception come out?"**

Still at the `await`, not at the call. The compiler puts the whole body of an `async` method under this rule. If a wrong argument should fail right at the call, check it in a normal method that then calls the async one.

**"What is different with .Result?"**

`.Result` and `.Wait()` wrap it in an `AggregateException`, so a `catch (TimeoutException)` doesn't match any more. `await` throws the original exception.

**"Two tasks in WhenAll fail. How do I see both errors?"**

I keep the task from `WhenAll` in a variable, await it in a `try`, and in the `catch` I read `all.Exception.InnerExceptions`. If I need to know *which* call failed, I look at each task by itself, or let each method return its own result with success or error.

**"Does WhenAll stop the others when one fails?"**

No, it always waits for all. If the others should stop, I pass the same cancellation token to all of them, and cancel it when one fails. That's worth it if the remaining work is expensive.

### 24. Why is async void dangerous?

**Say this:** The caller gets no task. So it can't wait for the end, can't catch an exception, and a test can't check it. An exception inside can end the whole process. The only normal use is an event handler, because its signature demands `void`.

**"How do I handle errors in an async event handler?"**

With a `try` and `catch` inside it, around everything. No one outside can do it. I keep the handler very short: it awaits a normal `async Task` method, which I can also test.

**"Why does the exception not go into the try block around the call?"**

Because an `async void` method [never throws to its caller](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/common-async-bugs), not even from its first line. There is no task that could carry the exception. It goes to the synchronization context, if there was one, or to the thread pool. After the first real wait, the caller has usually left the `try` block anyway.

**"Where does async void appear without the word void?"**

When an async lambda is passed to something that expects an `Action`: `List<T>.ForEach` or `Parallel.ForEach`. The callback of a `Timer` returns nothing either, so it has the same problem. I check the type of the parameter. `Func<Task>` is safe, because the receiver gets the task. `Action` is a warning sign.

### 25. What happens to an exception in a task that nobody awaits?

**Say this:** It stays in the task, and the program goes on as if nothing had happened. When the garbage collector removes the task, .NET raises the event `TaskScheduler.UnobservedTaskException`. By default, that doesn't end the process, so the error is usually simply lost.

**"Can I use that event to catch everything?"**

Only as an alarm for the log. It comes at some later time, when the garbage collector happens to run, or never if the process ends first. The operation it belongs to is long gone, so you can't repair anything there.

### 26. Is return await different from returning the task directly?

**Say this:** Without `await`, the method passes the task on and is finished itself. That saves a state machine. But a `using` or `try` block in that method then ends too early. So I write `return await` as my default, and return the task directly only in very simple methods that pass something through.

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

**"Explain why the second one fails."**

`return connection.ReadAsync()` starts reading and returns the unfinished task. With the `return`, the `using` block ends and closes the connection. A moment later, the reading wants to go on with a closed connection. With `await`, the method stays inside the block until the reading is finished. A `try` block behaves the same way: its `catch` misses every error that comes later.

## 10. Cancellation and timeouts

*Asked in 16 of the 32 sources*

A guest orders and then leaves the restaurant. The kitchen doesn't know, and cooks the whole menu for an empty table. On a web server, this happens all the time: somebody closes the browser, and the server goes on working.

Here is a test with a report of four parts, half a second each. The customer left after 1.2 seconds:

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

| Version | Parts that the server prepared |
| --- | --- |
| Without the token | 1, 2, 3 and 4 |
| With the token, as above | 1 and 2 |

A `CancellationToken` is the way to tell the kitchen. ASP.NET Core [gives the endpoint a token](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding) that is cancelled when the client disconnects. You only have to pass it on, all the way down: `ToListAsync(stop)`, `SendAsync(request, stop)`.

Nothing is stopped by force. The token is only a message, and the code that receives it has to look. This is called **cooperative cancellation**. Code that never looks never stops.

### A time limit

A guest may also say: "If it takes more than ten minutes, I'll have only a coffee." For the program, that is a **timeout**. In .NET, it is a token that cancels itself:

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

```text
Too slow: price not available
Customer left: TaskCanceledException
```

There are now two reasons to stop: our own limit, and the customer who left. `CreateLinkedTokenSource` joins them into one token. Then the `when` tells them apart. After our limit, we go on without the price. When the customer has left, nobody needs an answer, so the exception goes on up.

**Where the picture gets serious.** When you stop waiting, the kitchen may still cook. A timeout tells you that *you* got no answer. It doesn't tell you whether the other side did the work.

**Remember:** A token is a request to stop, and it works only where it's passed on. After a timeout, you don't know what happened on the other side.

### 27. How does cancellation work in .NET?

**Say this:** There are two parts. A `CancellationTokenSource` gives the signal, and its `CancellationToken` is passed to the methods that should listen. They check it or pass it on, and stop with an `OperationCanceledException`. It's cooperative: nothing is killed, and a method that ignores the token runs to its end.

**"Why doesn't .NET simply stop the thread?"**

Because the thread could be in the middle of something: holding a lock, or halfway through changing two objects. The program would go on with broken data. With a token, the code itself chooses a point where stopping is safe. And while an async operation waits, there is no thread to stop anyway.

**"In a loop that calculates, there's nothing to await. How does it listen?"**

It asks: `stop.ThrowIfCancellationRequested()` in each round, or every thousand rounds if one is very short. The question itself is cheap.

**"When would you NOT pass the token on?"**

After the point where stopping would leave a mess. If the card has been charged, saving the order must not stop because the customer closed the page. For such a step, I use `CancellationToken.None`, perhaps with a time limit of its own.

**"Is a cancelled request an error in your logs?"**

Not a real one. A customer who leaves isn't a fault of the server. I handle `OperationCanceledException` separately when the request's token is cancelled, so it raises no alarm. If I log it as an error, real problems drown in it.

### 28. How do you add a timeout to a call?

**Say this:** I create a `CancellationTokenSource`, call `CancelAfter`, link it with the token of the request, and pass the token to the call. For a whole endpoint, ASP.NET Core has request timeouts. For `HttpClient`, I set a limit that fits, because the [default is 100 seconds](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout), which is far too long for a web page.

**"I set a request timeout of one second, and the endpoint still ran for three. Why?"**

Because the endpoint didn't use the token. [The timeout only cancels the token of the request](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts). We tried both with an endpoint that needs three seconds. With the token, the client got status 504 after 1.0 seconds. Without it, the client got a normal 200 after 3.0 seconds. If you try it yourself, do it without a debugger, because the timeout doesn't trigger while one is attached.

**"The page may take 3 seconds. It calls two services one after another, each with a limit of 2 seconds. Is that right?"**

No. If the first needs 1.9 seconds, only 1.1 are left for the second, and the page's own limit cuts it off. I start with the time that the customer accepts and divide it, or I call both at the same time if they are independent.

**"How do I know whether HttpClient timed out or was cancelled?"**

Both give a `TaskCanceledException`. In a test with a server that never answers, the timeout had a `TimeoutException` as its inner exception. So I look at that, or I check whether my own token was cancelled.

**"Why dispose the CancellationTokenSource?"**

With `CancelAfter`, it holds a timer, and a linked one is registered with its parent. Without `using`, these stay longer than needed. Under load, that adds up.

### 29. A payment call timed out. Do you try again?

**Say this:** Not blindly. A timeout means that I don't know whether the payment went through. If I repeat it, the customer may pay twice. I retry only if the operation is safe to repeat, for example because each payment has its own key and the payment service recognises a key that it has already seen.

**"What is such an operation called?"**

**Idempotent**: doing it twice has the same effect as doing it once. Reading is idempotent by nature. "Set the status to paid" is, too. "Take 20 euros" isn't, unless a key makes it so.

**"Who creates the key, and when?"**

The caller, before the first attempt, and it saves the key together with the order. Every retry sends the same key. If the key is created anew for each attempt, it protects nothing.

**"Do libraries handle that for me?"**

Only partly. The standard resilience handler for `HttpClient` makes [up to three retries, and by default for all HTTP methods, including POST](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience). If a POST isn't safe to repeat, you have to switch that off with `DisableForUnsafeHttpMethods()`.

**"Why wait between retries, and not try again at once?"**

The other side is probably overloaded. If a thousand clients repeat immediately, they keep it down. So the waiting time grows with each attempt, and a little randomness is added, so that they don't all come back at the same moment.

## 11. Race conditions and limits

*Asked in 13 of the 32 sources*

One dessert is left. A waiter looks into the fridge for the first guest and sees it. The guest looks for some money, and meanwhile the waiter serves a second guest: a look into the fridge, and the dessert is still there. A third guest gets the same answer. Then all three pay.

This is a **race condition**: the result depends on who happens to come first. Between *looking* and *taking*, others can look, too. With `await` in that gap, there's plenty of time.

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

**Predict.** One helmet, three buyers. How many are sold in each version?

```text
Without a door: 3 sold
With a door:    1 sold
```

Notice that no thread was needed at the same instant. All three had passed the check before the first one reached `helmets--`. So async code can have a race even when only one thread is running.

The second version puts a **door** in front of it. `SemaphoreSlim(1, 1)` lets one in at a time, and the others wait asynchronously. This isn't the kitchen door where waiters stand around: whoever waits here has left a slip and is called when it's their turn. The `finally` matters: if the door isn't opened again after an error, everybody waits for ever.

### Why not lock?

`lock` does the same for normal code, but the compiler refuses an `await` inside it:

```text
error CS1996: Cannot await in the body of a lock statement
```

A `lock` belongs to a *thread*. The same thread that closed it must open it. After an `await`, the method may go on with another thread, and that one has no right to open it.

### More than one, but not all

With a higher number, the same tool becomes a limit: *at most ten orders in the kitchen*. For a list of work, `Parallel.ForEachAsync` does it for you:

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

```text
All at once:   0.1 s, at most 200 at once
Ten at a time: 2.0 s, at most 10 at once
```

All at once was faster here, because our "shipping company" is only a delay and never gets tired. A real service with 200 calls at once may answer slowly or refuse. The limit trades some of your speed for its survival.

**Remember:** Every `await` between looking and changing is a gap in which the world can change.

### 30. How can async code have a race condition?

**Say this:** The typical case is two operations that share data, with an `await` between reading and writing it. During the wait, the other one reads the old value, so it doesn't even need two threads. Without an `await`, it still happens when two threads run the code at the same instant. I make the check and the change one step that can't be divided, with a `SemaphoreSlim` in one process, or in the database when there are several servers.

**"Would a ConcurrentDictionary have solved it?"**

It makes each *single* operation safe, such as one `TryAdd`. It doesn't make two operations together safe. "Look, wait, then change" is still open in the middle. It helps when the whole decision fits into one call, such as `TryUpdate`.

**"Is count++ safe if there is no await in it?"**

No. It looks like one step, but it is three: read the value, add one, write it back. If two threads read the same value, one of the additions is lost. Here, 1,000 tasks add 1,000 each:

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

In five runs, `count++` lost between 27 and 32 percent, and never the same number. `Interlocked` was right each time. For one number, `Interlocked` is enough. If several values must change together, I use a `lock`.

**"You have three servers. Does your SemaphoreSlim still help?"**

No. It lives in the memory of one process, so each server has its own door. The decision has to be made where the shared data is. For the stock, that's the database:

```text
UPDATE Products SET Stock = Stock - 1 WHERE Id = 7 AND Stock > 0
```

Looking and taking are now one statement. If it changed one row, you got the helmet. If it changed none, it was sold out.

**"And if the decision is too complex for one statement?"**

Then I use a version number. I read the row with its version, decide, and write only if the version is still the same. If somebody was faster, I read again and decide again. EF Core supports this with a *concurrency token*. A lock in the database also works, but it makes others wait.

**"Where should the payment be, before or after taking the helmet?"**

I wouldn't keep a database lock while I call a payment service, because that can take seconds. I'd *reserve* the helmet first in one short step, then charge the card, and then confirm. If the payment fails or takes too long, the reservation is given back.

### 31. What is the difference between lock and SemaphoreSlim?

**Say this:** `lock` lets one thread in, blocks the others, and can't contain an `await`. `SemaphoreSlim` can let in one or several, and with `WaitAsync` the others wait without holding a thread. For a few quick lines in memory I use `lock`, because it's simple and fast. If I must await inside, I use `SemaphoreSlim`.

**"Why does lock need the same thread when SemaphoreSlim doesn't?"**

`lock` remembers its owner. That is why the same thread can enter twice without a problem. `SemaphoreSlim` only counts: `WaitAsync` takes one, `Release` gives one back, and nobody checks who does it. So any thread may release it.

**"What do you lock on?"**

On a private object that has no other job, so no other code can lock it by accident. Since .NET 9 and C# 13, there has been [a type of its own for this, `System.Threading.Lock`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock), as in the program above. An `await` inside the `lock` block is still not allowed.

**"What new mistake does SemaphoreSlim allow?"**

Two of them. If a method holds the semaphore and calls another method that wants it too, it waits for itself for ever, because no owner is remembered. And one `Release` too many lets two in at once. So I keep the area small and always release in `finally`.

**"Where do I put WaitAsync, inside or outside the try?"**

Before the `try`. If `WaitAsync` is cancelled, you never got in, and then `finally` must not release.

### 32. How do you limit the number of operations that run at once?

**Say this:** For a list, I use `Parallel.ForEachAsync` with `MaxDegreeOfParallelism`. For calls that come from many places, such as all requests, I share one `SemaphoreSlim` with the number I allow. I choose the number from what the other side can take, and I test it.

**"Why not simply Task.WhenAll?"**

It has no limit. With 50,000 orders, you'd start 50,000 calls at once. They'd wait for connections, run into timeouts and fill the memory, and the other service might block you.

**"What does Parallel.ForEachAsync take if I give no limit?"**

The [number of processors](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync). That's sensible for calculation, but for I/O it has nothing to do with what the other side can take. So I always set it myself.

**"A colleague used Parallel.ForEach with an async lambda. What happens?"**

`Parallel.ForEach` expects an `Action`, so the lambda becomes `async void`. The loop ends when every lambda has reached its first real wait. Nothing is limited, and an exception can end the process. `Parallel.ForEachAsync` is the right one.

**"One of the 50,000 fails. What now?"**

By default, `Parallel.ForEachAsync` starts no new items after an error, and throws at the end. For an import, I'd rather catch the error for each item, note its number, go on, and report the failures at the end. Then only those are repeated.

**"All places are taken, and the partner has become slow. What do the waiting requests do?"**

With a plain `WaitAsync()`, they wait without an end, and more arrive every second. So I pass the token of the request and a short time limit, for example `WaitAsync(TimeSpan.FromSeconds(2), stop)`. If it returns `false`, I refuse at once with status 503, or I show an older price. A quick "please try later" is better than a page that hangs. The limit also counts for one server only: with ten places on each of three servers, the partner sees up to thirty calls.

## 12. Work after the answer

*Asked in 11 of the 32 sources*

After an order, the shop sends a mail. That takes two seconds, and the customer shouldn't wait for it. The tempting line is:

```csharp
_ = SendMailAsync(order);        // start it and forget it
return Results.Ok();
```

This is called **fire and forget**. In the restaurant, you shout an order through the door without a slip and hope that somebody heard it. Three things can go wrong:

1. **The error is lost.** You saw it in chapter 9: a task that nobody awaits fails silently.
2. **The request is over.** ASP.NET Core closes the services of the request, such as the `DbContext`. We tried it, with a query half a second after the answer:
   ```text
   ObjectDisposedException: Cannot access a disposed context instance
   ```
3. **The server stops.** At the next release, the process ends, and nobody knows about the unfinished mail.

### A box for later work

A better way is a box beside the kitchen door. The waiter drops a note into it, and one person takes the notes out and handles them, one by one. In .NET, the box is a `Channel`, and the person is a `BackgroundService`.

```csharp
builder.Services.AddSingleton(Channel.CreateBounded<int>(100));
builder.Services.AddHostedService<MailWorker>();

app.MapPost("/order/{id}", async (int id, Channel<int> queue) =>
{
    // The order is saved by now, so the customer's token isn't used here.
    await queue.Writer.WriteAsync(id);       // only the number, not the object
    return Results.Accepted();               // 202: accepted, not yet done
});
```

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

**Where this stops.** The box stands in the memory of the process. If the process crashes, the notes are gone. If a job must never be lost, it has to be saved outside the process: in a table of the database, or in a message queue.

**Remember:** Work that outlives the request needs its own home: its own error handling, its own services, and, if it matters, its own storage.

### 33. How do you run work in the background in ASP.NET Core?

**Say this:** I don't start a task and forget it. I put a message into a channel, and a `BackgroundService` processes it. The request answers with 202. The worker handles errors and stops cleanly at shutdown. If the job must survive a crash, I use a queue outside the process or a table in the database.

**"What is wrong with Task.Run and no await? It works."**

It works as long as nothing goes wrong. Errors are lost, nothing limits the work when many requests come, and nobody waits for it at shutdown. That may be acceptable for something you can afford to lose.

**"The worker needs a DbContext, but it's a singleton. What do you do?"**

A `DbContext` normally lives as long as one request, and the worker lives as long as the program. So the worker creates a **scope** for each message, takes the context from it, and lets it be closed at the end:

```csharp
await using var scope = scopes.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
```

Here, `scopes` is an `IServiceScopeFactory` from the constructor. One scope for the whole life of the worker would be wrong: the context would collect every object it has ever loaded.

**"Why put only the order number into the channel, and not the order?"**

The order object may belong to the `DbContext` of the request, which will soon be closed. With the number, the worker reads the current state.

**"Why a bounded channel? What happens when it's full?"**

Without a limit, the box grows until the memory is full if the worker is slower than the customers. With `CreateBounded(100)`, `WriteAsync` waits by default until there is room. So the pressure goes back to the caller, which is called **backpressure**. The customer notices it as a slower answer. If that isn't acceptable, `TryWrite` returns `false` at once when the box is full, and I can answer with status 503.

**"Can the background work use HttpContext?"**

No. It [belongs to the request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices), and ASP.NET Core reuses it afterwards. I read what I need first, such as the user ID, and pass it on.

### 34. What happens if a BackgroundService throws an exception?

**Say this:** From .NET 6 on, an unhandled exception in `ExecuteAsync` [is logged and stops the whole application](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling) by default. So I catch errors inside the loop, for each message, and only let through what really should stop the worker.

**"Why would they stop the whole application? That sounds hard."**

Before, the worker died silently while the web pages went on. A process that stops is seen and can be restarted. You can change the setting to `Ignore`, but then you need another way to notice.

One detail matters for the restart. Before .NET 11, the process [usually ends with exit code 0](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure), which means success. A tool that restarts only after a failure then does nothing, so I'd set an exit code for failure myself.

**"What changed in .NET 10?"**

Before, the part of `ExecuteAsync` in front of its first `await` ran while the application was starting, and a slow first part held up the other services. [From .NET 10 on](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/10.0/backgroundservice-executeasync-task), all of `ExecuteAsync` runs on a background thread. Work that must be finished before the application starts belongs in `StartAsync`.

**"What happens to the message that failed?"**

In the small worker above, it's only written to the log. For a real shop, I'd try again a few times with growing pauses. If it still fails, I'd put it aside in a place where somebody can look at it. Message queues have this built in, under the name *dead-letter queue*.

**"And at shutdown?"**

The host cancels the `stop` token and [waits up to 30 seconds by default](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services) for the service to end. In our worker, the mail that is being sent is cancelled, and the exception ends the loop. What is still in the channel is lost. We tried it with five orders: two mails were sent, one was cancelled, and two orders stayed in the channel. For mails, I'd save them as "not sent yet" in the same transaction as the order, so the worker finds them after the restart. This is the **outbox pattern**.

**"With an outbox, can a mail be sent twice?"**

Yes. If the process stops after sending and before marking it as sent, the next start sends it again. You choose between "maybe never" and "maybe twice". For most work, "maybe twice" is better, and the receiver has to recognise repeats. That's idempotency from chapter 10 again.

## 13. Async streams

*Asked in 12 of the 32 sources*

Five dishes are ordered. You can wait until all five are ready and carry them out together, or bring each one as it's ready. In the second case, the last dish comes no earlier, but the guests start to eat much sooner.

`Task<List<Order>>` is the first way: one wait, then everything. `IAsyncEnumerable<Order>` is the second: a wait before *each* item.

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

The total time is the same. But the stream shows something five times earlier, and the server never has to hold the whole list in memory. With five numbers, nobody cares. With 500,000 orders in an export, it decides whether the server survives.

**Remember:** `Task<List<T>>` waits once and brings everything. `IAsyncEnumerable<T>` waits before each item and brings one at a time.

### 35. What is IAsyncEnumerable, and when do you use it?

**Say this:** It's a sequence whose items arrive over time. I read it with `await foreach`, and between two items the thread is free. I use it for large results that I handle one by one, such as an export, or when the first items are useful before the last one is there.

**"How is it different from IEnumerable?"**

`IEnumerable` has to deliver the next item synchronously. If the item comes from a database, the thread waits. `IAsyncEnumerable` returns something you can await for each step, so it can wait without a thread.

**"And from Task&lt;IEnumerable&lt;T>>?"**

There, you wait once for the whole sequence, and after that everything is there or is read synchronously. Neither the memory nor the time to the first item gets better.

**"How do I cancel a stream?"**

The method takes a `CancellationToken` marked with `[EnumeratorCancellation]`, and the reader passes one with `.WithCancellation(stop)`. With EF Core, that looks like `await foreach (var order in db.Orders.AsAsyncEnumerable().WithCancellation(stop))`.

**"What do I pay for streaming in a web API?"**

Status 200 has already been sent with the first item. If the database fails at item 1,000, you can't change it to 500 any more, and the client gets a broken answer. The database connection also stays open while a slow client is reading. For a normal page of 50 items, a list is simpler and better.

**"Does everything between database and browser have to stream?"**

Yes. One `ToListAsync()` in the middle collects everything again, and the benefit is gone. ASP.NET Core [streams the items with System.Text.Json](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types), but a proxy in front of it may still collect the answer.

### 36. What is IAsyncDisposable?

**Say this:** It's `IDisposable` for closing that has to wait, for example to send the last data over the network. The method is `DisposeAsync`, and I use it with `await using`. The thread isn't blocked while the resource closes.

**"What if I use the normal using on such an object?"**

If the class also has a synchronous `Dispose`, that one runs, and it may block the thread or skip work that only `DisposeAsync` does. If the class has only `DisposeAsync`, the compiler refuses the normal `using`.

## 14. Quick answers to rarer questions

*Each of these came up in only a few sources. A short answer is usually enough.*

### 37. How do you test async code?

**Say this:** The test method returns `Task` and awaits the method, just like normal code. For an expected error, I use the asynchronous version of the check, such as `await Assert.ThrowsAsync<...>`, and I must await it.

**"Why must a test not be async void?"**

The tool gets no task that it could wait for. xUnit v3 [refuses such a test](https://xunit.net/docs/getting-started/v3/migration), and another tool may not notice when it ends or fails.

**"How do you test a timeout of 30 seconds without waiting 30 seconds?"**

I don't use the real clock. .NET has `TimeProvider`, which `Task.Delay` and `CancellationTokenSource` accept. In a test, I pass a fake one and move the time forward by hand. The same helps to test races: I control with a `TaskCompletionSource` when each step finishes, instead of hoping that `Task.Delay(100)` is long enough.

### 38. What is a TaskCompletionSource?

**Say this:** It's a task that I finish by hand, with `SetResult` or `SetException`. I use it to turn something that isn't a task into one, for example an old library that reports its result with an event.

**"Is there something to watch out for?"**

Two things. Every way through the code must finish it, or the caller waits for ever. And I create it with `TaskCreationOptions.RunContinuationsAsynchronously`. Without that, the code that waits can run directly inside my call of `SetResult`, on my thread, and perhaps while I hold a lock.

### 39. What does Task.Yield do?

**Say this:** `await Task.Yield()` always lets go of the thread, and the rest of the method is queued to run right afterwards. In ASP.NET Core, I hardly ever need it. It also [isn't a reliable way to keep a window responsive](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.yield), because the rest may run before drawing and input.

### 40. What is AsyncLocal?

**Say this:** A value that follows the flow of the async code instead of the thread, such as the current user or a request ID. A method that I call sees my value, even after a change of threads. If the called async method changes the value, I don't see the change.

This program shows both halves:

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

```text
Inside the call: Asha
After the call:  Asha
```

### 41. How do you report progress from an async method?

**Say this:** The method takes an `IProgress<T>` and calls `Report`. The caller creates a `Progress<T>` with a function that shows the value. `Progress<T>` remembers the context in which it was created, so a desktop application can change its window directly.

### 42. Can a constructor be async?

**Say this:** No, because a constructor can't return a task. I use a static method such as `CreateAsync` that creates the object, awaits the preparation and returns it. I don't block in the constructor.

### 43. What is ContinueWith, and would you use it?

**Say this:** It's the older way to say "when this task is finished, do that". `await` does the same with normal code, so I use `await`. With `ContinueWith`, errors, the context and async lambdas need extra care, and it's easy to get one of them wrong.

### 44. How do you find async problems in a running system?

**Say this:** I start with the pattern: is everything slow, or one endpoint? Then I look at the processor, the threads and the queue of the pool with `dotnet-counters`. With `dotnet-stack` I see what the threads are doing, and `dotnet-trace` shows it over time. Logs with a request ID connect the steps of one request, even if ten threads worked on it.

## 15. Practise: code and scenarios

Interviewers like to put a piece of code on the table and ask: what does it print, or how long does it take? Then they ask why. Answer aloud first. The answers come at the end of this chapter.

### What does this code do?

**Program 1. How long does it take?**

```csharp
class Program
{
    static async Task Main()
    {
        await Task.Delay(1);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var first = Task.Delay(1000);
        await Task.Delay(1000);
        await first;
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s");
    }
}
```

**Program 2. Both methods start together. How long does it take?**

```csharp
class Program
{
    static async Task Main()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        await Task.WhenAll(LoadAsync(), LoadAsync());
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s");
    }

    static async Task LoadAsync()
    {
        Thread.Sleep(1000);
        await Task.Delay(10);
    }
}
```

**Program 3. How many calls are made for three IDs?**

```csharp
class Program
{
    static int calls;

    static async Task Main()
    {
        var ids = new[] { 1, 2, 3 };
        var tasks = ids.Select(id => LoadAsync(id));
        await Task.WhenAll(tasks);
        foreach (var task in tasks) await task;
        Console.WriteLine($"{calls} calls");
    }

    static async Task LoadAsync(int id)
    {
        calls++;
        await Task.Delay(100);
    }
}
```

**Program 4. In which order are the letters printed?**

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

**Program 5. What is printed, and is the slow call stopped?**

```csharp
class Program
{
    static async Task Main()
    {
        var slow = LoadAsync("slow", 300);
        var fast = LoadAsync("fast", 100);
        var winner = await Task.WhenAny(slow, fast);
        Console.WriteLine($"winner: {await winner}");
        await Task.Delay(500);
    }

    static async Task<string> LoadAsync(string name, int time)
    {
        await Task.Delay(time);
        Console.WriteLine($"{name} finished");
        return name;
    }
}
```

### Scenario 1: slow at noon

**"Every day at noon, all pages of our shop get slow, even the health check. The processor is at 15 percent. What do you do?"**

The most important hint is "even the health check". I first ask what it does. If it needs no database, a slow database alone can't explain it. With a processor at 15 percent, this looks like thread pool starvation, but I say "looks like" until I've checked.

1. I look at the threads and the queue of the pool. A long queue and a slowly rising number of threads would support the idea.
2. With `dotnet-stack`, I look at what the threads are waiting for.
3. If they sit in blocking calls, I replace those with `await`. Until the release, a higher minimum of threads or another server can help.
4. I repeat the noon traffic in a load test, before and after.

**"The queue is empty. What now?"**

Then my idea was wrong, and I look for something else that all pages share: the connection pool of the database, a lock, a proxy in front, long pauses of the garbage collector, or a limit on the processor set for the container.

**"200 places use .Result, and four teams own the code. Where do you start?"**

Where the traffic multiplied by the waiting time is highest, because that is where the most threads are blocked. I change one chain of calls at a time, from the database call at the bottom up to the endpoint, since a half-changed chain still blocks. To stop new cases, I switch on the analyzer rule [CA1849](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1849), which is off by default. I mark the old places as known exceptions, and let the build fail for every new one. It finds `.Result` and `.Wait()` only in methods that return a task, so in synchronous methods I search for them. An alarm on the queue of the pool shows whether it really gets better.

### Scenario 2: the import

**"We must send 50,000 orders to a partner every night. Today, it takes four hours. Make it faster."**

I first calculate. Four hours are 14,400 seconds, so one call takes about 0.3 seconds, one after another. With ten at a time, it would take about 24 minutes, if the partner can take it.

I'd use `Parallel.ForEachAsync` with a limit that I agree with the partner, and raise it step by step while I watch their response times. Each order has its own key, so repeating it does no harm. I mark which ones were sent, and after a crash the import goes on from there.

**"Why not 500 at a time?"**

Because the partner is the limit then, not we. If their answers get slower, more calls don't bring more orders per second. They only make the queue longer.

**"What else could help?"**

Asking whether they accept 100 orders in one call. That often helps more than any number of threads.

### Scenario 3: the report that takes three minutes

**"A manager clicks 'Create report', and after some time the browser shows an error. The report takes three minutes. Can async fix that?"**

No. Async frees the thread, but the browser or a proxy in between still gives up before three minutes are over. The *design* has to change. The first request saves a job and answers 202 with an address for the status. A worker creates the report, and the page asks for the status from time to time or gets a message with SignalR.

**"The server restarts in the middle. What happens?"**

If the job is only in memory, it's gone. So I save it in the database with a status. The worker takes up unfinished jobs after the start.

**"And with two servers?"**

Then a server has to take a job in one step that can't be divided, so that both don't do the same one. That's the helmet from chapter 11.

### Scenario 4: a code review

**"What do you say about this endpoint?"**

```csharp
app.MapPost("/buy/{id}", async (int id, ShopDb db, HttpClient http) =>
{
    var order = db.Orders.First(o => o.Id == id);
    var price = http.GetStringAsync("/price/" + id).Result;
    var paid = await http.PostAsync("/pay/" + id, null);
    Task.Run(() => SendMail(db, order));
    return "Thank you";
});

static async void SendMail(ShopDb db, Order order) { /* ... */ }
```

Try to find at least six problems before you read on.

1. `First` is synchronous and holds the thread while the database works. `FirstAsync` doesn't. If the order doesn't exist, both throw, and the customer gets a 500 instead of a 404.
2. `.Result` blocks the thread, and under load that leads to starvation.
3. There's no cancellation token and no short time limit.
4. After a timeout of the payment, nobody knows whether it went through. There's no key that makes a repeat safe.
5. Nobody checks whether `paid` was successful. The customer reads "Thank you" even if the payment failed.
6. The mail is fire and forget, and its error can end the process because of `async void`.
7. The mail uses the `DbContext` of a request that will be over.

**"Which one do you fix first?"**

The payment, points 4 and 5, because it costs customers money and trust. Then the mail, because one error there can take down the whole server. Then `.Result`. An order by damage shows more experience than a complete list.

**"Now say how the correct version works."**

1. Load the order with `FirstOrDefaultAsync` and the token of the request, and answer 404 if it doesn't exist.
2. Get the price with `await`, the token and a short time limit.
3. In one step that can't be divided, change the order from "new" to "payment started" and save a new key with it. If it was already started or paid, stop here, so that a double click doesn't pay twice.
4. Pay with this key. Only a clear yes makes the order "paid", and only a clear no makes it "refused".
5. After a timeout, the order stays "payment started", and a worker asks the payment service later with the same key, as long as the service still remembers it.
6. Save "paid" and a note for the mail in one transaction. The worker from chapter 12 sends it.

### Scenario 5: the big migration

**"Our application is ten years old. It has 400 endpoints, and nearly all of them block. Should we make everything async?"**

I first ask for the goal: fewer servers, or no more trouble at noon? Without a goal, nobody knows when the work is done. Then I'd go step by step:

1. I measure. For each endpoint, I multiply the requests per second by the waiting time. Usually, a few endpoints hold most of the threads.
2. I set limits for the calls to the database and to other services, before I change anything else.
3. I change one path completely, from the database call up to the endpoint, and repeat the load test.
4. I stop new blocking calls in the build and in the code review.
5. I stop when the goal is reached. An endpoint that is called ten times a day can stay as it is.

**"Why limits first?"**

Because the blocked threads were a brake, although a bad one. Only as many requests as there were threads could reach the database at once. Async removes this brake, and the database may be the next thing that fails.

**"Management asks what they get for it. What do you say?"**

More customers on the same servers, and pages that stay fast in a rush. A single request doesn't get faster, unless we also start independent calls together. I'd say this before the project begins and not after it.

### The answers to the five programs

1. **1.0 seconds.** The first delay was started without `await`, so both run at the same time. When the second one is over, the first is over, too. If the first line had an `await`, it would take two seconds.
2. **2.0 seconds,** although it says `WhenAll`. `Thread.Sleep` comes before the first `await`, so the first call holds the thread for a second and only then returns its task. The second call can start only after that. "Started together" needs methods that give the thread back early.
3. **6 calls.** `Select` is lazy: it runs again each time somebody reads the sequence. `WhenAll` read it once and `foreach` a second time, so every call was made twice. Write `.ToList()` or `.ToArray()` after the `Select`. With payments instead of a counter, this mistake is expensive.
4. **A, then B.** The method fails in its first line, but the exception is stored in the task and thrown only at the `await`. `C` is never printed.
5. **"fast finished", "winner: fast", "slow finished".** `WhenAny` stops nothing. The slow call ran to its end. If it should stop, it needs a cancellation token.

## 16. The last day before the interview

*Don't learn anything new today. Try to remember first, and look things up after that.*

### Draw the map

Say each arrow as a sentence: "A request calls an async method." Fill in the five gaps in pencil. The full map is on the next page.

![Map of the topic with five gaps](images/book-map-gaps.svg)

*Gaps 1 and 2: what happens to the thread? Gaps 3 to 5: who lends it, and what is missing when it is held too often?*

### Finish the sentence

Cover the right side.

| Chapter | Start | End |
| --- | --- | --- |
| 1 | `await` gives back ... | the thread, while the method waits |
| 1 | A single request with async is ... | not faster, but more requests fit |
| 4 | `.Result` in ASP.NET Core leads to ... | starvation, not to the classic deadlock |
| 5 | The deadlock needs ... | a context, and somebody who blocks its thread |
| 5 | `ConfigureAwait(false)` belongs in ... | libraries |
| 6 | You may await a `ValueTask` ... | only once |
| 7 | `Task.Run` in a request ... | only moves the work to another pool thread |
| 8 | `await` on `WhenAll` throws ... | one exception, and the task keeps all |
| 8 | One `DbContext` handles ... | one query at a time |
| 9 | `async void` is only for ... | event handlers |
| 10 | A token stops only ... | code that listens to it |
| 10 | After a timeout, you don't know ... | whether the work was done |
| 11 | Between looking and changing ... | an `await` opens a gap |
| 11 | `SemaphoreSlim` protects ... | one process, not three servers |
| 12 | Work after the answer needs ... | its own scope, error handling and storage |
| 13 | `IAsyncEnumerable` gives you ... | one item after another, and waits between them |

### The full map

![Map of the topic: await gives the thread back, and .Result holds it](images/book-map.svg)

*Follow the blue arrow and the red ones. They are the heart of the topic.*

### Your half minute

Many interviews start with "Tell me about async and await". Here is an answer that opens the door to everything in this book. Say it in your own words, not by heart.

**Say this:** Async and await are about not wasting threads. When my code waits for a database or a service, `await` pauses the method and gives the thread back, so a web server can handle many more requests with a few threads. It doesn't make a single call faster, and it doesn't help with calculation. The compiler turns the method into a state machine that can continue later. The most common mistake is to block with `.Result`, which leads to starvation under load. So I use async all the way, pass a cancellation token, and limit how many calls run at once.

### The same question at different levels

Everybody is asked "Why do we use async in a web application?", and the interviewer listens for how far the answer goes.

| Level | What the answer shows |
| --- | --- |
| Basic | "It makes things faster." For a single request, that's wrong. |
| Senior | A waiting request holds no thread, so few threads serve many requests. It doesn't help with calculation, and blocking leads to starvation. |
| Staff | What follows for the system: async removes a natural limit, so time limits and shared limits are needed, and all teams follow the same rules. |
| Principal | Whether the change is worth its cost, where to start, how to measure it, and when to stop. |

### From your own work

An example that you lived through is stronger than any definition. Prepare one for each of these, and be honest about what you didn't know at first:

- An application that was slow under load. What did you see first, what did you think it was, and what was it really?
- Work that you moved out of the request. How did you decide that it could wait, and how did the customer learn the result?
- A call to another system that failed or hung. Which limit did you choose, and why that number?

### If you don't know the answer

You will get a question that isn't in this book. Then go back to the restaurant and ask yourself four things: Who holds a thread now? Who goes on, and where? What happens if it fails halfway? What if a thousand do it at the same time?

Then say what you know and what you'd check: "I'm not sure about that detail. I would expect this, because the thread is free at that point, and I'd test it with a small program." That's how an experienced developer answers, too.

## All the questions

Print these pages and use them without the book. Answer aloud, and put a mark beside each question where you got stuck. The follow-ups are under each numbered question.

<!-- questions -->

#### 1. Why async exists

**1. What are async and await, and why do we use them?** <br>Why does it matter that a thread waits? A waiting thread uses no processor. · Then why not simply create 1,000 threads? · If no thread waits for the answer, who does?

**2. Does async make my code faster?** <br>How many threads does it save? Can you estimate it? · When does async not help at all? · So should I make every method async?

**3. What is the difference between Thread.Sleep and Task.Delay?** <br>How can Task.Delay wait without a thread?

#### 2. What await really does

**4. What happens, step by step, when the code reaches await?** <br>Which thread runs the rest of the method? · Then how does the method still know its local variables? · Does something that is tied to the thread get lost?

**5. Does calling an async method start a new thread?** <br>So if I do heavy work before the first await, who is blocked? · What if there is no await in the method at all? · What should I write if an interface demands a Task but I have nothing to await?

**6. What happens if you call an async method without awaiting it?** <br>Isn't that useful when I don't need the result? · Is it the same if I store the task and await it later?

#### 3. Task and thread

**7. What is the difference between a Task and a Thread?** <br>Then does Task.Run create a thread? · What is the thread pool, and why do we need it? · How does the pool decide to add a thread? · When would you create a thread yourself?

**8. What is the difference between concurrency and parallelism?** <br>Can async code run in parallel, too? · Give me an example where you'd choose one or the other.

#### 4. Blocking: .Result, .Wait() and starvation

**9. Why should you not use .Result or .Wait()?** <br>Why is one .Result such a problem? It's only one thread. · My tests are green, and it works on my computer. Why? · Is .Result ever acceptable? · And if an old interface is synchronous, but I must call async code?

**10. What is thread pool starvation, and how do you recognise it?** <br>Show me how you would prove it. · Could a slow database look the same? · The system is down now. What do you do first? · Which hidden blocking calls would you look for?

#### 5. Deadlock and ConfigureAwait

**11. How does an async deadlock happen?** <br>Can this happen in ASP.NET Core? · Why does the same code work in a console application? · Can there be other deadlocks in ASP.NET Core? · No thread is blocked, the queue is empty, and one request never ends. How do you find it?

**12. What does ConfigureAwait(false) do?** <br>So does it make code run on another thread? · Would you write it everywhere in an ASP.NET Core project? · If it prevents deadlocks, why isn't it the cure for .Result? · What happens if I use it in a button click and then change a label?

**13. What is a synchronization context?** <br>Why did Microsoft leave it out of ASP.NET Core? · What does that mean for HttpContext?

#### 6. Under the hood

**14. What does the compiler do with an async method?** <br>Where are the local variables kept while the method waits? · Who calls MoveNext the second time? · What does async cost, then? · Can the compiler's work be avoided altogether?

**15. When would you use ValueTask instead of Task?** <br>Why not use it everywhere, if it can save memory? · What goes wrong if somebody awaits it twice? · Does Task always create an object, then? · The cache is empty, and 500 requests ask for the same price at once. What happens?

#### 7. Task.Run and work that calculates

**16. When should you use Task.Run?** <br>What happens if I wrap a synchronous database call in Task.Run? · And if the library has only a synchronous version? · Is Task.Run useful for parallel calculation in a request?

**17. How do you decide between async and parallel code?** <br>How do you find out which one it is? · What about a report that reads from the database and then creates a PDF?

**18. What is the difference between Task.Run and Task.Factory.StartNew?** <br>Why did StartNew need zero seconds? · When would you still use StartNew?

#### 8. Several calls at once

**19. How do you call three independent services as fast as possible?** <br>What does WhenAll add? I could await the three tasks one by one. · One of the three is only for reviews, and it is down. Should the whole page fail? · Would you do the same for 5,000 calls? · Do these calls run on three threads?

**20. What is the difference between Task.WhenAll and Task.WaitAll?** <br>And how do their errors differ?

**21. What does Task.WhenAny do?** <br>What happens to the tasks that lost? · Would you use it for a timeout? · I want to handle each result as soon as it arrives. How?

**22. Can you run two EF Core queries at the same time?** <br>Isn't async exactly for that? · You call two different services in a WhenAll, each with its own repository. Can it still fail? · What do I give up with two contexts?

#### 9. Exceptions, async void and lost tasks

**23. How are exceptions handled in async methods?** <br>The method throws in its first line, before any await. Where does the exception come out? · What is different with .Result? · Two tasks in WhenAll fail. How do I see both errors? · Does WhenAll stop the others when one fails?

**24. Why is async void dangerous?** <br>How do I handle errors in an async event handler? · Why does the exception not go into the try block around the call? · Where does async void appear without the word void?

**25. What happens to an exception in a task that nobody awaits?** <br>Can I use that event to catch everything?

**26. Is return await different from returning the task directly?** <br>Explain why the second one fails.

#### 10. Cancellation and timeouts

**27. How does cancellation work in .NET?** <br>Why doesn't .NET simply stop the thread? · In a loop that calculates, there's nothing to await. How does it listen? · When would you NOT pass the token on? · Is a cancelled request an error in your logs?

**28. How do you add a timeout to a call?** <br>I set a request timeout of one second, and the endpoint still ran for three. Why? · The page may take 3 seconds. It calls two services one after another, each with a limit of 2 seconds. Is that right? · How do I know whether HttpClient timed out or was cancelled? · Why dispose the CancellationTokenSource?

**29. A payment call timed out. Do you try again?** <br>What is such an operation called? · Who creates the key, and when? · Do libraries handle that for me? · Why wait between retries, and not try again at once?

#### 11. Race conditions and limits

**30. How can async code have a race condition?** <br>Would a ConcurrentDictionary have solved it? · Is count++ safe if there is no await in it? · You have three servers. Does your SemaphoreSlim still help? · And if the decision is too complex for one statement? · Where should the payment be, before or after taking the helmet?

**31. What is the difference between lock and SemaphoreSlim?** <br>Why does lock need the same thread when SemaphoreSlim doesn't? · What do you lock on? · What new mistake does SemaphoreSlim allow? · Where do I put WaitAsync, inside or outside the try?

**32. How do you limit the number of operations that run at once?** <br>Why not simply Task.WhenAll? · What does Parallel.ForEachAsync take if I give no limit? · A colleague used Parallel.ForEach with an async lambda. What happens? · One of the 50,000 fails. What now? · All places are taken, and the partner has become slow. What do the waiting requests do?

#### 12. Work after the answer

**33. How do you run work in the background in ASP.NET Core?** <br>What is wrong with Task.Run and no await? It works. · The worker needs a DbContext, but it's a singleton. What do you do? · Why put only the order number into the channel, and not the order? · Why a bounded channel? What happens when it's full? · Can the background work use HttpContext?

**34. What happens if a BackgroundService throws an exception?** <br>Why would they stop the whole application? That sounds hard. · What changed in .NET 10? · What happens to the message that failed? · And at shutdown? · With an outbox, can a mail be sent twice?

#### 13. Async streams

**35. What is IAsyncEnumerable, and when do you use it?** <br>How is it different from IEnumerable? · And from Task&lt;IEnumerable&lt;T>>? · How do I cancel a stream? · What do I pay for streaming in a web API? · Does everything between database and browser have to stream?

**36. What is IAsyncDisposable?** <br>What if I use the normal using on such an object?

#### 14. Quick answers to rarer questions

**37. How do you test async code?** <br>Why must a test not be async void? · How do you test a timeout of 30 seconds without waiting 30 seconds?

**38. What is a TaskCompletionSource?** <br>Is there something to watch out for?

**39. What does Task.Yield do?**

**40. What is AsyncLocal?**

**41. How do you report progress from an async method?**

**42. Can a constructor be async?**

**43. What is ContinueWith, and would you use it?**

**44. How do you find async problems in a running system?**

<!-- /questions -->

## Sources

### Where the questions come from

The number in brackets shows how many questions about this topic were read there.

bytehide.com (2 lists) (26); coddy.tech (2 lists) (20); passdotnet (50); climbtheladder.com (15); jopr.org and bool.dev (same list) (31); StefanTheCode (GitHub) (3); codewithmukesh.com (2 lists) (12); mentorcruise.com (8); taylorbobaylor (GitHub) (4); startup.jobs (2 lists) (3); hyring.com (8); dev.to/libintombaby (1); adaface.com (2 lists) (16); wecreateproblems.com (12); upgrad.com (8); secondtalent.com (2); dev.to/tyrrrz (12); devgenius.io (14); levelup.gitconnected.com (2); glassdoor.com (6 interview reports); simplilearn.com (8); talent500.com (2); indeed.com (3); meetassist.io (108 interviews) (71); coder000.com (16); sharpskill.dev (2); techprep.app (11); stackoverflowtips.com (16); techsyntax.net (10); toptal.com (7); skillveris.com (12); sevenmentor.com (5).

Some of these pages were cut off when they were read. Bool.dev and jopr.org show the same list, so it counts as one source. The groups and counts were made for this book. The numbers from MeetAssist are the company's own, and they couldn't be checked.

### Technical facts

- [Async and await in depth, by Stephen Toub](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/)
- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [Common async bugs](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/common-async-bugs)
- [Runtime async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/runtime-async)
- [Debug thread pool starvation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation)
- [Best practices for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices)
- [Request timeouts in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts)
- [Background tasks with hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services)
- [HTTP resilience in .NET](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- [DbContext and threads](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues)
- [ValueTask, rules of use](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1)
- [Thread pool, minimum number of threads](https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads)
- [Exceptions in pool threads](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool#exceptions-in-thread-pool-threads)
- [Task.WhenEach](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wheneach)
- [Parallel.ForEachAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.foreachasync)
- [HttpClient.Timeout](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout)
- [Cancellation token in an endpoint](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding)
- [Exit code after a failed BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure)
- [BackgroundService in .NET 10](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/10.0/backgroundservice-executeasync-task)
- [File access in .NET 6](https://devblogs.microsoft.com/dotnet/file-io-improvements-in-dotnet-6)
- [The lock statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
- [Exceptions in a BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling)
- [Streaming from a web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types)
- [Unobserved task exceptions](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception)

### How the programs were run

All results were produced on 25 December 2026 with the .NET SDK 10.0.116 on Ubuntu 24.04, on a cloud machine with four processor cores. The web server and the test client were two programs on the same machine. The load tests ran three times, each with a newly started server. The database was PostgreSQL 16, with EF Core 10.

The endpoints are shown as briefly as possible. In the test application, some lines for measuring were around them. The code review in chapter 15 and the parts of code without a result beside them were not run.

What wasn't tested: old ASP.NET on the .NET Framework, a real desktop application, runtime async in .NET 11, the diagnostic tool `dotnet-trace`, a system with several servers, and any real cloud service. These parts rest on the documentation or on general experience.

The restaurant picture and the advice on how to answer are teaching decisions, not official rules. Claude, an AI assistant, researched and helped write this book.
