# C# and ASP.NET Core

*Runtime, async and web API guide for senior .NET engineers*

Last updated: 23 December 2026

Use this guide in three passes. Read sections 1 to 11 for understanding, answer section 13 out loud without looking, then use only the cheat sheet on the last day. Examples target .NET 10, and version differences are marked where they matter.

## Cheat sheet

| Topic | Remember |
| --- | --- |
| Class or struct | Reference or copied value. "Struct = stack" is only half true. |
| GC | Gen 0 is cheap, gen 2 is costly. 85,000 bytes or more = LOH. |
| Memory leak | Something long-lived still holds a reference |
| Dispose | For files, sockets, connections. GC alone is too late. |
| async/await | Frees the thread during I/O. It doesn't make I/O faster. |
| `.Result` | Blocks a thread. Under load, the pool runs out. |
| `async void` | An exception can end the process. Return `Task`. |
| Many calls at once | Limit them. `Task.WhenAll` alone has no limit. |
| Lock with await | `SemaphoreSlim`, not `lock` |
| IEnumerable | Runs again each time you loop over it |
| Lifetimes | Transient each time, scoped per request, singleton once |
| Captive dependency | A singleton holding a scoped service |
| Middleware order | Errors, routing, CORS, authentication, authorization |
| Errors to clients | ProblemDetails, never the exception message |
| 401 or 403 | Not signed in, or signed in but not allowed |
| JWT | Signed, not encrypted. Hard to cancel, so keep it short. |
| CORS | A browser rule. It doesn't protect your API. |
| HttpClient | Reuse it. Set timeouts. Retry only safe calls. |
| Cache | Decide how it expires before you add it |
| Slow API | Trace, find the biggest part, fix, measure p99 |
| Health checks | Liveness: is it running? Readiness: can it take work? |
| Every answer | How it works, what it costs, my default, my example |

<!-- toc -->

- [Cheat sheet](#cheat-sheet)
- [Topic map](#topic-map)
- [1. Types and equality](#1-types-and-equality)
  - [Records](#records)
  - [Equality and strings](#equality-and-strings)
- [2. Memory and garbage collection](#2-memory-and-garbage-collection)
  - [Generations](#generations)
  - [Memory leaks in managed code](#memory-leaks-in-managed-code)
  - [Dispose and finalizers](#dispose-and-finalizers)
  - [Reducing allocations](#reducing-allocations)
- [3. async and await](#3-async-and-await)
  - [What really happens](#what-really-happens)
  - [Thread pool starvation](#thread-pool-starvation)
  - [Mistakes interviewers look for](#mistakes-interviewers-look-for)
  - [Running calls together](#running-calls-together)
  - [ConfigureAwait and ValueTask](#configureawait-and-valuetask)
- [4. Concurrency and shared state](#4-concurrency-and-shared-state)
  - [The GetOrAdd trap](#the-getoradd-trap)
  - [Limit parallel work](#limit-parallel-work)
  - [Deadlocks](#deadlocks)
- [5. Language and design](#5-language-and-design)
  - [Interface or abstract class?](#interface-or-abstract-class)
  - [SOLID in one line each](#solid-in-one-line-each)
  - [LINQ](#linq)
  - [Collections](#collections)
  - [Exceptions](#exceptions)
- [6. Dependency injection and configuration](#6-dependency-injection-and-configuration)
  - [The captive dependency](#the-captive-dependency)
  - [Details worth knowing](#details-worth-knowing)
  - [Options](#options)
- [7. The request pipeline](#7-the-request-pipeline)
  - [Middleware or filter?](#middleware-or-filter)
  - [Error handling](#error-handling)
- [8. Designing web APIs](#8-designing-web-apis)
  - [Methods and status codes](#methods-and-status-codes)
  - [Making POST safe to repeat](#making-post-safe-to-repeat)
  - [Other design choices](#other-design-choices)
  - [Background work](#background-work)
- [9. Security](#9-security)
  - [Authorization on the resource](#authorization-on-the-resource)
  - [JWT](#jwt)
  - [Where should a browser keep a token?](#where-should-a-browser-keep-a-token)
  - [CORS and CSRF](#cors-and-csrf)
  - [Other points](#other-points)
- [10. Calling other services and caching](#10-calling-other-services-and-caching)
  - [HttpClient](#httpclient)
  - [Timeouts, retries and circuit breakers](#timeouts-retries-and-circuit-breakers)
  - [Choosing a cache](#choosing-a-cache)
- [11. Production, diagnostics and testing](#11-production-diagnostics-and-testing)
  - [An endpoint is slow](#an-endpoint-is-slow)
  - [Logs, metrics and traces](#logs-metrics-and-traces)
  - [Health checks and shutdown](#health-checks-and-shutdown)
  - [Testing](#testing)
  - [Versions](#versions)
- [12. What a senior interviewer listens for](#12-what-a-senior-interviewer-listens-for)
  - [How the answer grows with the role](#how-the-answer-grows-with-the-role)
  - [Your own examples](#your-own-examples)
- [13. Test yourself](#13-test-yourself)
  - [Mock interview scenarios](#mock-interview-scenarios)
- [Sources](#sources)

<!-- /toc -->

## Topic map

If time is short, study the P1 rows first. Depth and priority are separate: "never return exception messages" needs one line, but you must know it.

- **Depth:** L1 = reference, L2 = working understanding, L3 = internals and failure modes.
- **Priority:** P1 = critical, P2 = important, P3 = supporting. These are judgments based on published question sets and everyday engineering work, not measured frequencies.

| Topic | Section | Depth | Priority |
| --- | --- | --- | --- |
| Value and reference types | 1 | L2 | P1 |
| Garbage collection and memory leaks | 2 | L3 | P1 |
| async/await and thread pool starvation | 3 | L3 | P1 |
| Locks and shared state | 4 | L2 | P1 |
| Dependency injection lifetimes | 6 | L3 | P1 |
| Middleware pipeline and error handling | 7 | L3 | P1 |
| API design and idempotency | 8 | L2 | P1 |
| Authentication, authorization and JWT | 9 | L3 | P1 |
| Calling other services safely | 10 | L2 | P1 |
| Diagnosing production problems | 11 | L3 | P1 |
| Interfaces, abstract classes and SOLID | 5 | L2 | P2 |
| LINQ and collections | 5 | L2 | P2 |
| Bounded parallel work and channels | 4 | L2 | P2 |
| Options and configuration | 6 | L2 | P2 |
| Background work | 8 | L2 | P2 |
| Caching and cache stampede | 10 | L2 | P2 |
| CORS and CSRF | 9 | L2 | P2 |
| Testing strategy | 11 | L2 | P2 |
| Logging, metrics and tracing | 11 | L2 | P2 |
| Minimal APIs or controllers | 8 | L1 | P3 |
| `Span<T>`, pooling and `ValueTask` | 2, 3 | L1 | P3 |

## 1. Types and equality

**Depth L2 · Priority P1**

The real difference between a class and a struct is what gets copied. Assigning a class copies a reference. Assigning a struct copies the value.

| | Class | Struct |
| --- | --- | --- |
| Assignment copies | The reference | The whole value |
| Default equality | Same object | Same field values |
| Can be null | Yes | Only as `T?` |
| Inheritance | Yes | Interfaces only |
| Use it for | Most types | Small, unchanging values such as a date or a point |

**"Structs live on the stack" is only half true.** A local struct often does. A struct inside a class, an array or a lambda lives on the heap with its owner. Size and copying matter more than location. A large struct is slow because it is copied every time you pass it.

**Boxing** wraps a value type in an object on the heap, for example when you pass an `int` as `object`. It costs an allocation each time, which matters in a tight loop. Generics avoid it.

**Mutable structs cause real bugs,** because you may change a copy. Make them `readonly`.

### Records

A record gives you equality by value, a readable `ToString`, and a `with` copy. That suits DTOs and domain values.

```csharp
public record Money(decimal Amount, string Currency);

var price = new Money(100, "INR");
var same = new Money(100, "INR");
var discounted = price with { Amount = 90 };

Console.WriteLine(price == same);               // True: compared by value
Console.WriteLine(ReferenceEquals(price, same)); // False: two objects
```

Two limits. A `with` copy is shallow, so a list inside it is shared. And a record that holds a list compares the list by reference, not by its items.

Don't use records for EF Core entities. An entity's identity is its key, not its values.

### Equality and strings

- If you override `Equals`, override `GetHashCode` too. Equal objects must have equal hash codes, or dictionaries lose them.
- Never change a field used in the hash code while the object is a dictionary key.
- Strings can't be changed, so `+` in a loop creates a new string each time. Use `StringBuilder` when you join many parts.
- Compare codes and keys with `StringComparison.Ordinal` or `OrdinalIgnoreCase`. Culture-aware comparison can surprise you in some languages.

**Say this:** "I choose a struct for its copy behaviour, not to avoid the heap, and only when it's small and unchanging."

## 2. Memory and garbage collection

**Depth L3 · Priority P1**

The garbage collector frees objects that nothing can reach. Most objects die young, so it checks new objects often and old ones rarely.

### Generations

| Area | Holds | Collected |
| --- | --- | --- |
| Gen 0 | New objects | Very often, and quickly |
| Gen 1 | Objects that survived once | Less often |
| Gen 2 | Long-lived objects | Rarely, and at a higher cost |
| Large object heap | Objects of 85,000 bytes or more | With gen 2; not normally compacted |

An object that survives a collection moves up a generation. The worst pattern is an object that lives just long enough to reach gen 2, then dies.

A collection starts when a memory budget is used up, when the machine is low on memory, or when someone calls `GC.Collect()`. Don't call it in normal code.

**Server GC or workstation GC?** Server GC uses one heap and one GC thread per CPU, which gives higher throughput and uses more memory. ASP.NET Core apps normally use it when more than one CPU is available. From .NET 9, server GC adjusts its heap to the app's real needs by default, which helps in containers.

### Memory leaks in managed code

The collector can't free what is still referenced. A leak means something long-lived is holding on:

- A static list or dictionary that only grows.
- An `IMemoryCache` with no size limit and no expiry.
- An event handler that is never removed. The publisher keeps the subscriber alive.
- A timer, or a singleton that stores request data.
- A disposable service resolved from the root container, which keeps it until shutdown.

**To find one,** take two memory dumps some time apart and compare which type grew. Then ask what holds it. If the managed heap is small but the process is large, look at native memory or fragmentation instead.

### Dispose and finalizers

The collector handles memory. It doesn't know that a connection or file handle is scarce. `Dispose` returns those at once.

```csharp
await using var connection = new SqlConnection(connectionString);
await connection.OpenAsync(cancellationToken);
// closed here, even if an exception is thrown
```

- Write a finalizer only if you own a raw unmanaged handle, and prefer `SafeHandle`. Objects with finalizers live longer and cost more to collect.
- Dispose what you create. Don't dispose what the container gives you.

### Reducing allocations

Measure first. In hot paths, `ArrayPool<T>` reuses large buffers, and `Span<T>` reads part of an array or string without copying it. Neither is worth the extra complexity in ordinary business code.

**Say this:** "A managed leak is a reference problem, not a GC problem. I compare two dumps, find the type that grows, then find what still holds it."

## 3. async and await

**Depth L3 · Priority P1**

`await` gives the thread back while the work is waiting. It makes a server handle more requests. It doesn't make one database call faster.

![await gives the thread back while the work is waiting](images/csharp-async-await.svg)

*The database takes the same time in both cases. Only the thread's time differs.*

### What really happens

1. The method runs normally until it awaits a task that hasn't finished.
2. The compiler has turned the method into a state machine. It saves the local variables and returns a `Task` to the caller.
3. The thread goes back to the pool. During real I/O, no thread is waiting.
4. When the I/O completes, a pool thread picks up the state machine and continues.

If the task has already finished, `await` simply continues on the same thread. `async` by itself never creates a new thread.

### Thread pool starvation

`.Result`, `.Wait()` and `.GetAwaiter().GetResult()` hold a thread that does nothing. Under load, more and more threads are stuck, new requests queue, and the pool adds threads slowly. The signs are clear: **high latency, low CPU, and a thread count that keeps climbing.**

In a small test for this guide, 300 requests arrived together and each waited 200 ms:

| Handler | Total time | Most threads |
| --- | --- | --- |
| `await Task.Delay(200)` | 0.26 seconds | 19 |
| `Task.Delay(200).Wait()` | 19.5 seconds | 109 |

That was .NET 10 with a pool minimum of 2 threads. Your numbers will differ, but not the pattern. The fix is to be async all the way. Raising the minimum thread count only delays the problem.

**A common mix-up:** the classic `.Result` deadlock needs a synchronization context, which old ASP.NET and desktop apps have. ASP.NET Core doesn't have one, so there you get starvation instead of that deadlock.

### Mistakes interviewers look for

| Mistake | What goes wrong | Do this |
| --- | --- | --- |
| `async void` | The caller can't await it, and an exception can end the process | Return `Task` |
| `Task.Run` around I/O in a request | Adds extra work for no gain | Await the I/O directly |
| Awaiting independent calls one by one | The times add up | Start them, then `Task.WhenAll` |
| `Task.WhenAll` over 5,000 calls | Overloads the other service | Limit it, see section 4 |
| `_ = SendEmailAsync()` in a request | Errors vanish, and scoped services are disposed | Use a queue and a background service |
| Ignoring the cancellation token | Work continues after the user leaves | Pass it to every call |

### Running calls together

```csharp
var customerTask = customers.GetAsync(id, cancellationToken);
var ordersTask = orders.GetRecentAsync(id, cancellationToken);

await Task.WhenAll(customerTask, ordersTask);

return new Dashboard(await customerTask, await ordersTask);
```

- The two calls must not share a `DbContext`, because it isn't thread-safe.
- If both fail, `await` throws only the first exception. The task's `Exception` property holds them all.

### ConfigureAwait and ValueTask

- **`ConfigureAwait(false)`** skips the return to the original context. Use it in shared libraries. ASP.NET Core application code doesn't need it.
- **`ValueTask`** avoids an allocation when the result is usually ready at once, such as a cache hit. Await it only once. `Task` is the right default.

**Say this:** "Async is about threads, not speed. If latency is high and CPU is low while threads climb, I look for blocking calls first."

## 4. Concurrency and shared state

**Depth L2 · Priority P1**

The safest shared state is none. If you must share, choose the smallest tool that protects it.

| Need | Use | Watch out for |
| --- | --- | --- |
| Add to a counter | `Interlocked.Increment` | Protects only one variable |
| Protect a few lines, no `await` | `lock` | Keep it short, never call outside code |
| Protect code that awaits | `SemaphoreSlim(1, 1)` | Release it in `finally` |
| Shared lookup table | `ConcurrentDictionary` | Each call is safe, but two calls together aren't |
| Producer and consumer | `Channel<T>` | Give it a limit |
| Several servers | A database constraint or a distributed lock | `lock` works in one process only |

`count++` isn't safe. It reads, adds and writes, so two threads can both read 5 and both write 6.

### The GetOrAdd trap

`ConcurrentDictionary.GetOrAdd` is thread-safe, but its factory can run more than once when several threads miss together. Only one result is kept. If the work is expensive or must run once, store a `Lazy<T>`:

```csharp
private readonly ConcurrentDictionary<string, Lazy<Report>> _reports = new();

public Report Get(string key) =>
    _reports.GetOrAdd(key, k => new Lazy<Report>(() => BuildReport(k))).Value;
```

A failure is also remembered. If `BuildReport` throws, the same exception comes back every time until you remove the key.

### Limit parallel work

```csharp
var options = new ParallelOptions
{
    MaxDegreeOfParallelism = 10,
    CancellationToken = cancellationToken
};

await Parallel.ForEachAsync(invoices, options, async (invoice, token) =>
{
    await gateway.SendAsync(invoice, token);
});
```

Choose the limit from what the other side can take, not from your CPU count.

### Deadlocks

Two threads each hold a lock the other needs. Take locks in the same order everywhere, hold them briefly, and never call a callback or a remote service while holding one.

**Say this:** "Thread-safe means each call is safe. A check followed by an update is still a race unless it's one atomic operation."

## 5. Language and design

**Depth L2 · Priority P2**

These come up as warm-up questions. Short, exact answers with one example work best.

### Interface or abstract class?

An interface says what a type can do. An abstract class shares state and behaviour between closely related types. A class can implement many interfaces but inherit from one class.

Since C# 8, an interface can also contain default methods, so "interfaces have no code" is out of date. It still can't hold instance fields. Default methods exist mainly to add a member without breaking existing implementations.

Prefer composition to deep inheritance. It is easier to test and to change.

### SOLID in one line each

| Principle | In practice |
| --- | --- |
| Single responsibility | One reason to change |
| Open/closed | Add a new class for a new case instead of editing a growing `switch` |
| Liskov substitution | A subclass must keep the promises of its base. `NotSupportedException` is a warning sign. |
| Interface segregation | Many small interfaces rather than one large one |
| Dependency inversion | Business code depends on its own interface, and the database code implements it |

A senior answer includes the cost. An interface with a single implementation and no test need is often just extra files.

### LINQ

LINQ queries are lazy. They run when you loop, and they run **again** each time you loop:

```csharp
var numbers = new List<int> { 1, 2, 3 };
var big = numbers.Where(n => n > 1); // nothing has run yet

numbers.Add(4);

Console.WriteLine(big.Count()); // 3, because it runs now
Console.WriteLine(big.Count()); // it runs a second time
```

Call `ToList()` once if you need the result more than once. With EF Core, also remember that `IQueryable` becomes SQL and `IEnumerable` runs in memory.

### Collections

| Type | Good at | Cost to know |
| --- | --- | --- |
| `List<T>` | Order, access by index | `Contains` checks every item |
| `Dictionary<K,V>` | Lookup by key | Needs good hash codes |
| `HashSet<T>` | "Have I seen this?" | No duplicates and no index |
| `Queue<T>`, `Stack<T>` | First in first out, last in first out | No search |
| `FrozenDictionary<K,V>` | Built once, read very often | Slow to build |

A `List.Contains` inside a loop is the most common hidden slowdown. With 10,000 items on each side, it can mean up to 100 million checks. Use a `HashSet`.

### Exceptions

- Use them for unexpected failures, not for normal results such as "not found". They are slow and hide the flow.
- `throw;` keeps the original stack trace. `throw ex;` resets it.
- Catch only what you can handle. Otherwise let it reach one central handler.

**Say this:** "I add an interface when I need a second implementation, a test seam or a boundary, not for every class."

## 6. Dependency injection and configuration

**Depth L3 · Priority P1**

A class asks for what it needs, and the container decides how to build it and how long it lives. Most serious bugs here are lifetime bugs.

| Lifetime | Created | Use it for |
| --- | --- | --- |
| Transient | Every time it is asked for | Light, stateless services |
| Scoped | Once per request | `DbContext`, the current user, a unit of work |
| Singleton | Once per app | Caches, clients, configuration. It must be thread-safe. |

### The captive dependency

If a singleton takes a scoped service in its constructor, that service lives as long as the app. A captured `DbContext` is shared by all requests, which causes errors and wrong data.

In the Development environment, the container checks scopes and throws an error. In Production, that check is off by default. To use scoped services from a singleton, create a scope for each piece of work:

```csharp
public class CleanupWorker(IServiceScopeFactory scopes, ILogger<CleanupWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var cleanup = scope.ServiceProvider.GetRequiredService<ICleanupService>();
                await cleanup.RunAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Cleanup failed and will run again next hour");
            }
        }
    }
}
```

### Details worth knowing

- **Registering twice:** the last one wins for a single service. Asking for `IEnumerable<IService>` gives you all of them. Libraries use `TryAdd` so they don't replace yours.
- **Keyed services** (.NET 8 and later) choose between implementations by name.
- **Disposal:** the container disposes what it creates, at the end of the scope.
- **Service locator:** calling `GetService` inside business code hides what the class needs. Use the constructor.
- **Too many constructor parameters** usually means the class does too much.

### Options

| Type | Lifetime | Sees changes? |
| --- | --- | --- |
| `IOptions<T>` | Singleton | No |
| `IOptionsSnapshot<T>` | Scoped | Yes, on the next request |
| `IOptionsMonitor<T>` | Singleton | Yes, at any time |

Check settings when the app starts, so a missing value fails the deployment and not a customer's request:

```csharp
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payment")
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

Later sources override earlier ones: `appsettings.json`, then the environment's file, then environment variables, then command-line values. Keep secrets out of all files in Git. Use a secret store or a managed identity.

**Say this:** "I ask one question about each dependency: can it safely live as long as the thing that holds it?"

## 7. The request pipeline

**Depth L3 · Priority P1**

A request passes through middleware in the order you add it, and the response comes back in reverse. Most "it doesn't work" problems here are order problems.

![Middleware runs in order going in, and in reverse coming out](images/aspnet-pipeline.svg)

*An error can only be caught by middleware that was added before the code that throws.*

```csharp
var app = builder.Build();

app.UseExceptionHandler();   // first, so it sees every error
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Web");          // after routing, before authorization
app.UseAuthentication();     // who is calling?
app.UseAuthorization();      // are they allowed?
app.UseRateLimiter();        // after sign-in, to limit per user

app.MapControllers();
app.Run();
```

- If authorization comes before authentication, the user is always anonymous.
- Once the response has started, you can't change its status or headers. Check `Response.HasStarted`.

### Middleware or filter?

| | Middleware | Filter |
| --- | --- | --- |
| Runs for | Every request | Only the actions or endpoints you choose |
| Knows | The raw HTTP request | The action, its arguments and its result |
| Use it for | Errors, correlation, security headers | Validation, audit of certain actions |

**Lifetime trap:** a normal middleware class is created once. Don't take scoped services in its constructor. Take them as parameters of `InvokeAsync`:

```csharp
public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantContext tenant)
    {
        tenant.Set(context.User.FindFirst("tenant_id")?.Value);
        await next(context);
    }
}
```

### Error handling

Handle unexpected errors in one place, as standard ProblemDetails:

```csharp
public class GlobalExceptionHandler(IProblemDetailsService problems,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled error on {Path}", context.Request.Path);
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Title = "Something went wrong", Status = 500 }
        });
    }
}
```

Register it with `AddProblemDetails()` and `AddExceptionHandler<GlobalExceptionHandler>()`.

- **Never send `exception.Message` to the client.** It can reveal table names or personal data. Log it and return a trace ID.
- **Don't turn every `ArgumentException` into a 400.** It may be your own bug. Map only your own exception types.
- **401 and 403 aren't exceptions,** so this handler never sees them. `UseStatusCodePages` gives them the same format.

**Say this:** "The exception handler goes first in the pipeline, so nothing after it can fail without being caught."

## 8. Designing web APIs

**Depth L2 · Priority P1**

A good API is predictable. Clients should be able to guess the next endpoint, and safely repeat a call that timed out.

### Methods and status codes

| Method | Use | Safe to repeat? |
| --- | --- | --- |
| GET | Read | Yes |
| PUT | Replace the whole resource | Yes |
| DELETE | Remove | Yes: the end state is the same |
| PATCH | Change part of it | Not always |
| POST | Create, or run an action | No, unless you design for it |

| Code | Meaning |
| --- | --- |
| 201 | Created, with the new address in `Location` |
| 202 | Accepted, still working. Give a URL to check progress. |
| 204 | Done, nothing to return |
| 400 | The request is wrong |
| 401, 403 | Not signed in, or not allowed |
| 404 | Not there, or you don't want to say it exists |
| 409, 412 | Conflicts with the current state, or the version check failed |
| 429 | Too many requests. Say when to try again. |

### Making POST safe to repeat

A client sends a payment, the connection drops, and it can't know whether you received it. Let the client send an idempotency key, such as a GUID, and store it:

1. Insert the key into a table with a unique constraint, in the same transaction as the work.
2. If the insert fails, this is a repeat. Return the stored result.
3. If the first call is still running, return 409 and let the client retry.

The unique constraint is what makes this safe. Checking first and inserting later has a race. The payment provider needs the same key, because your transaction can't undo its charge.

### Other design choices

- **Paging:** set a maximum page size on the server. For large or changing lists, page from the last key instead of a page number.
- **Versioning:** adding an optional field isn't a breaking change. Removing or renaming one is. Version only when you must, and publish an end date for the old one.
- **Validation:** check shape and format at the edge. Check business rules in the domain.
- **DTOs:** never bind a request straight to an entity. A client could set fields such as `IsAdmin`. This is called overposting or mass assignment.
- **Minimal APIs or controllers?** Both are good. Minimal APIs have less overhead and suit small services. Controllers suit large APIs with many shared conventions. Being consistent matters more.

### Background work

Don't make the user wait for an email or a report. Return 202 and do it later:

| Option | Good for | If the app restarts |
| --- | --- | --- |
| `Channel<T>` with `BackgroundService` | Work you can afford to lose | Waiting items are lost |
| A table in the database | Work that must not be lost | Continues where it stopped |
| A message queue | Several services, high volume | Delivered again, so handle repeats |

An unhandled exception in a `BackgroundService` stops the whole app by default, so catch errors inside the loop.

**Say this:** "I design every write as if the client will send it twice, because one day a timeout will make that happen."

## 9. Security

**Depth L3 · Priority P1**

Authentication asks who you are. Authorization asks what you may do. The most common serious API bug is checking the first and forgetting the second.

### Authorization on the resource

A signed-in user changes `/orders/100` to `/orders/101` and sees another customer's order. A role check doesn't stop this. Filter by owner in the query itself:

```csharp
var order = await db.Orders
    .Where(o => o.Id == id && o.CustomerId == currentUser.CustomerId)
    .FirstOrDefaultAsync(cancellationToken);

return order is null ? Results.NotFound() : Results.Ok(order);
```

Use policies for rules that several endpoints share. Require sign-in everywhere by default, then open specific endpoints with `AllowAnonymous`. A forgotten attribute then fails safely.

### JWT

A JWT is **signed, not encrypted**. Anyone can read it, but nobody can change it without breaking the signature.

- **Check** the signature, issuer, audience and expiry. Skipping the audience check lets a token meant for another API work on yours.
- **It is hard to cancel.** The API trusts the token until it expires, so a removed role stays active. Use a short life of a few minutes, plus a refresh token that you can cancel.
- **For instant removal,** check a user version or a blocklist on sensitive actions. That costs a lookup, which is part of the trade-off.
- **Keep it small,** and never put secrets in it.

### Where should a browser keep a token?

| Place | Risk |
| --- | --- |
| `localStorage` | Any injected script (XSS) can steal it |
| `HttpOnly` cookie | Scripts can't read it, but the browser sends it automatically (CSRF) |
| Backend for frontend | The browser holds only a cookie, and the server keeps the tokens |

For a browser app, the backend-for-frontend approach is the safest default. Use `HttpOnly`, `Secure` and `SameSite` cookies, plus anti-forgery protection.

### CORS and CSRF

**CORS isn't API security.** Browsers block scripts on one site from reading replies from another. CORS relaxes that rule for sites you name. Postman, a mobile app or another server ignores it completely. Never use "allow any origin" together with credentials.

**CSRF** is when another site makes the browser send a request with your user's cookie. It matters when you use cookies. An API that reads a token from the `Authorization` header isn't open to it, because browsers don't add that header by themselves.

### Other points

- **Secrets:** use a secret store or managed identity, never Git. If one leaks, replace it. Deleting the commit isn't enough.
- **Several servers:** cookies and anti-forgery tokens are encrypted with data protection keys. If the servers don't share those keys, users are signed out at random.
- **Behind a proxy:** configure forwarded headers, or your app sees the wrong client address and scheme. Trust only your own proxy.
- **Passwords:** use a slow hash made for passwords, such as the one in ASP.NET Core Identity. Better still, use an identity provider.
- **Rate limiting:** the built-in limiter counts per server, not across all of them.

**Say this:** "For every endpoint I ask two questions: is the user signed in, and does this exact record belong to them?"

## 10. Calling other services and caching

**Depth L2 · Priority P1**

Every remote call will sometimes be slow, fail, or succeed without telling you. Plan for all three.

### HttpClient

Creating a new `HttpClient` per request wastes connections. Closed ones stay in TIME-WAIT, and under load the machine runs out of ports. A client kept forever has the opposite problem: it can miss DNS changes.

Use `IHttpClientFactory`, or one shared client with a connection lifetime:

```csharp
builder.Services.AddHttpClient<ShippingClient>(client =>
{
    client.BaseAddress = new Uri("https://shipping.example.com");
    client.Timeout = TimeSpan.FromSeconds(5);
});
```

A typed client is transient. If a singleton holds one, it loses the benefit of the factory.

### Timeouts, retries and circuit breakers

- **Timeout:** always set one. The default for `HttpClient` is 100 seconds, which is far too long for a web request.
- **Retry:** only for temporary failures, and only when repeating is safe. Wait longer each time and add a random part, so all clients don't retry together.
- **Circuit breaker:** after many failures, stop calling for a while. This protects both sides.
- **Retry storms:** if three layers each try three times, one user click can become 27 calls. Retry in one layer.
- **Total time:** all attempts together must fit inside what your own caller will wait for.

Microsoft's `Microsoft.Extensions.Http.Resilience` package has a standard setup for these.

### Choosing a cache

| Cache | Shared between servers? | Best for |
| --- | --- | --- |
| `IMemoryCache` | No | Small, rarely changing data on each server |
| `IDistributedCache` with Redis | Yes | Sessions and data every server must agree on |
| `HybridCache` | Yes, with a local copy | A good default for new code |
| Output cache | Depends on its store | Whole responses that are the same for many users |

**Cache stampede.** A popular item expires, and 500 requests rebuild it together. `HybridCache` lets one caller per server do the work while the others wait. With the older caches you must handle this yourself.

**Expiry is the hard part.** Ask how old the data may be. Choose a time limit, clear the entry after a write, or both. In a multi-tenant app, put the tenant in the key, or one customer will see another's data.

**Don't cache** to hide a slow query you could fix, when every user gets a different result, or when old data causes harm, such as an account balance.

**Say this:** "Before I add a cache I decide who may see old data, for how long, and what happens when the cache is empty or down."

## 11. Production, diagnostics and testing

**Depth L3 · Priority P1 for diagnosis, P2 for the rest**

### An endpoint is slow

1. **Define slow.** Look at p95 and p99, not the average. Is it all users, one tenant or one region? Since when?
2. **Open a trace** of a slow request. See whether the time goes to the database, a remote call, waiting or your own code.
3. **Fix the largest part.** In business apps this is often queries: too many of them, or a missing index.
4. **Measure again** under realistic load.

| What you see | Likely cause | Next step |
| --- | --- | --- |
| High latency, low CPU, threads climbing | Thread pool starvation | Find `.Result` and `.Wait()` with `dotnet-stack` |
| High CPU | A tight loop, heavy JSON, regex, or constant GC | CPU profile with `dotnet-trace` |
| Memory climbs until restart | Something still holds references | Compare two dumps with `dotnet-gcdump` |
| p50 is fine, p99 is terrible | Locks, GC pauses, cold cache or one slow dependency | Compare a slow trace with a fast one |
| Errors only at peak | Connection pool or a remote limit | Check pool waits and 429 responses |

Start with `dotnet-counters`. It is light enough to run in production, and it shows CPU, GC, threads and request rate together.

### Logs, metrics and traces

- **Metrics** tell you something is wrong. **Traces** tell you where. **Logs** tell you why.
- **Use message templates.** `logger.LogInformation("Order {OrderId} paid", id)` keeps `OrderId` searchable. String interpolation loses it.
- **Follow one request across services.** .NET passes the standard W3C `traceparent` header between services by itself, so OpenTelemetry often replaces a hand-made correlation ID.
- **Never log** passwords, tokens or personal data.

### Health checks and shutdown

- **Liveness:** should this instance be restarted? Don't check the database here. If the database is down, restarting every instance makes things worse.
- **Readiness:** should it receive traffic now? Checking its own warm-up belongs here.
- **Shutdown:** stop taking requests, finish the current ones, then exit. Pass the cancellation token to background work.

### Testing

| Kind | What it proves | Tools |
| --- | --- | --- |
| Unit | Business rules, quickly | xUnit, with few mocks |
| Integration | Routing, validation, SQL and security work together | `WebApplicationFactory` and a real database in a container |
| Load | It holds up under real traffic | k6 or similar |

- Mocking `DbContext` proves very little. Test queries against a real database.
- If a test needs six mocks, the design has a problem.
- Use the built-in `TimeProvider` instead of your own date interface. Tests can then control time.

### Versions

| Version | Type | Supported until |
| --- | --- | --- |
| .NET 11 | Standard support | November 2028 |
| .NET 10 | Long-term support | November 2028 |
| .NET 8 and 9 | Out of support | Ended November 2026 |

**Say this:** "I don't optimize from a guess. A trace shows me where the time goes, and I fix the biggest part first."

## 12. What a senior interviewer listens for

At 10+ years, the definition only gets you to the next question. A strong answer says how it works, what it costs, what you'd choose by default, and when it mattered in production.

| Topic | An average answer | What they're waiting to hear |
| --- | --- | --- |
| async/await | "It makes things faster" | It frees threads during I/O; starvation and its signs |
| Garbage collection | "It has three generations" | How you found a real leak, and what was holding it |
| Singleton | "One instance" | Thread safety, and what it must not hold |
| `ConcurrentDictionary` | "It's thread-safe" | The factory can run twice, and two calls aren't atomic |
| Error handling | "Try/catch everywhere" | One handler, ProblemDetails, nothing leaked |
| JWT | "Stateless, so it scales" | You can't cancel it easily, and what you do about that |
| CORS | "It secures the API" | Only browsers enforce it |
| Retry | "Three times with Polly" | Only if safe to repeat, with a random delay, in one layer |
| Caching | "Add Redis" | Expiry, stampedes, tenant keys and what happens when it's down |
| Microservices | "They scale better" | When a well-structured single app is the better choice |

**If you don't know,** say what you do know and how you'd find out. That sounds more senior than a guess.

### How the answer grows with the role

Take one problem: "Our API times out every day at 10 a.m." Titles vary by company, so treat this as a guide to scope.

| Role | What the answer covers |
| --- | --- |
| Senior | Reads traces and thread counts, finds a blocking call and a missing timeout, fixes both, and adds an alert |
| Staff | Finds the same pattern in other services, creates a shared client with timeouts and retries, and adds load tests to the pipeline |
| Principal or Architect | Asks why so much must happen during the request, moves work to a queue, sets reliability targets with the business, and decides what may fail |

### Your own examples

Fill these in with real numbers where you can. One true story can answer several questions.

| Prompt | Your example |
| --- | --- |
| A performance problem you solved: p99 before, cause, p99 after | |
| A production incident you led, and what changed afterwards | |
| A bug caused by concurrency or a wrong lifetime | |
| A security weakness you found or fixed | |
| A technical decision you'd make differently today | |
| A time you persuaded a team to change direction | |

## 13. Test yourself

Say your answer out loud, then open the question to check. The follow-ups are in the order an interviewer would usually go deeper.

<details>
<summary>What actually happens when you await a database call?</summary>

**Answer:** The method runs until the call is sent. Its state is saved, a task is returned, and the thread goes back to the pool. When the reply arrives, a pool thread continues the method.

**Follow-up:** Which thread waits for the database? None. The operating system tells .NET when the data arrives.

**Then:** So is it faster? Not for one request. The server can handle more requests at the same time.

**Avoid:** "It runs on a background thread."

</details>

<details>
<summary>An API has 8-second responses, but CPU is at 15%. What do you suspect?</summary>

**Answer:** Requests are waiting, not working. I check the thread count. If it climbs steadily, it's thread pool starvation from blocking calls. If it's flat, I look at the database, connection pool or a slow remote service.

**Follow-up:** How do you find the blocking line? Capture thread stacks with `dotnet-stack` and look for pool threads waiting in a `Result` or `Wait` call.

**Then:** You can't deploy until tomorrow. What helps now? More instances, or a higher minimum thread count as a temporary measure. I'd say clearly that it isn't a fix.

**Avoid:** Adding CPU.

</details>

<details>
<summary>Memory grows all day and drops after a restart. Walk me through it.</summary>

**Answer:** First I check whether the managed heap grows or only the process. If it's the heap, I take two dumps an hour apart, compare them, and follow the growing type back to what holds it.

**Follow-up:** What are the usual causes? A static collection, a cache with no limit, or event handlers that are never removed.

**Then:** The heap is flat but the process grows. What now? Native memory: a library, undisposed handles or fragmentation.

**Avoid:** Calling `GC.Collect()` or restarting every night.

</details>

<details>
<summary>A singleton service needs a DbContext. How do you do it?</summary>

**Answer:** I don't inject it. I inject `IDbContextFactory` or `IServiceScopeFactory` and create a context for each piece of work.

**Follow-up:** What if you did inject it? In Development, the scope check throws. In Production it may run, and all requests share one context that isn't thread-safe.

**Then:** How do you stop this reaching production? Turn on `ValidateScopes` and `ValidateOnBuild` in tests or in every environment.

**Avoid:** Making the DbContext a singleton.

</details>

<details>
<summary>You must call another API for 10,000 records. How?</summary>

**Answer:** `Parallel.ForEachAsync` with a limit based on what the other API allows, plus a timeout and retries for temporary failures.

**Follow-up:** Why not `Task.WhenAll`? It starts everything at once, which can overload them and us.

**Then:** It stops at record 6,000. What happens? I record progress per item, so the next run continues, and each call must be safe to repeat. For regular jobs I'd use a queue.

**Avoid:** A loop that takes three hours, or no limit at all.

</details>

<details>
<summary>How do you cancel a JWT when a user is removed?</summary>

**Answer:** You can't cancel the token itself. I keep access tokens short, cancel the refresh token, and accept a gap of a few minutes.

**Follow-up:** The business wants it at once. What now? Check a token version or blocklist on each request, or only on sensitive ones.

**Then:** Doesn't that lose the benefit of being stateless? Partly. A small, shared cache makes the check cheap. It's a trade-off between speed and control.

**Avoid:** "Delete it from the browser."

</details>

<details>
<summary>A customer was charged twice. How do you prevent it?</summary>

**Answer:** The client sends an idempotency key. I store it with a unique constraint in the same transaction as the order, and pass a key to the payment provider too.

**Follow-up:** Two requests with the same key arrive together. What happens? One insert wins. The other fails on the constraint and returns the first result, or 409 if it is still running.

**Then:** The provider charges the card, then your app crashes. What now? A job compares pending payments with the provider and completes or refunds them.

**Avoid:** Disabling the button in the browser as the only fix.

</details>

<details>
<summary>Why did the exception handler not catch a 401?</summary>

**Answer:** Because no exception was thrown. The authorization step ended the request and set the status itself.

**Follow-up:** How do you give 401 and 403 the same JSON format? `AddProblemDetails` with `UseStatusCodePages`, or the events of the authentication handler.

**Then:** Where does the exception handler go? First, so it covers everything after it.

**Avoid:** Throwing an exception just to get a 401.

</details>

<details>
<summary>When would you not use a cache?</summary>

**Answer:** When old data causes harm, when almost every request is different, or when the real problem is a query I can fix.

**Follow-up:** What does a cache add to the system? Another thing that can fail, data that can be wrong, and bugs that are hard to reproduce.

**Then:** Redis goes down. What should happen? The app should still work, more slowly, with a limit so the database isn't flooded.

**Avoid:** "Caching always helps."

</details>

<details>
<summary>How would you move a large .NET Framework 4.8 app to modern .NET?</summary>

**Answer:** In steps. I put a proxy in front and move one route at a time, starting with something small but real. Shared code moves first to libraries both can use.

**Follow-up:** What blocks you most often? Web Forms, WCF, `HttpContext.Current` in business code, and old packages.

**Then:** How do you justify the cost? Support dates, security, hosting cost and hiring. I'd show the first results in weeks, not after a year.

**Avoid:** A full rewrite with a single switch-over.

</details>

<details>
<summary>Would you split this application into microservices?</summary>

**Answer:** Not by default. I'd first give the single app clear modules. I'd split a module when it needs its own scaling, its own release schedule or its own team.

**Follow-up:** What do you lose? Simple transactions, easy debugging and simple deployment. You gain network failures and more to operate.

**Then:** How do you keep data correct across services? An outbox and events, or a saga with steps that undo the work. Some data will be out of date for a short time.

**Avoid:** "Yes, because it scales."

</details>

<details>
<summary>What is wrong with one repository, one service and one interface for every table?</summary>

**Answer:** Often nothing is broken, but most of it only passes calls along. It adds files without protecting anything, and it hides what EF Core can do.

**Follow-up:** When is a layer worth it? When it holds real rules, hides an outside system or lets you test something that matters.

**Then:** You join a team that works this way. What do you do? I follow the pattern, then improve the places that cause pain. I wouldn't rewrite it because of my own taste.

**Avoid:** "It's clean architecture."

</details>

### Mock interview scenarios

These have no answers on purpose. Give each one 10 minutes out loud: ask your questions first, then state your assumptions.

1. **Order API at a sale.** Traffic goes from 200 to 5,000 requests a second for one hour. Payments go through an outside provider that allows 300 a second. Design it, and say what the customer sees.
2. **Friday deployment.** After a release, 2% of requests fail with 500 and nobody can reproduce it. Tests passed. What do you do in the first 15 minutes, and what do you change next week?
3. **Inherited system.** You join as the most senior engineer on a six-year-old .NET app. There are three patterns for data access and no tests, and releases take a day. What do you do in the first 90 days?

## Sources

Most platform facts were checked against Microsoft's documentation:

- [Garbage collection fundamentals](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)
- [Workstation and server GC](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/workstation-server-gc)
- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [Debug thread pool starvation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation)
- [Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Options pattern](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options)
- [Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/)
- [ASP.NET Core best practices](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices)
- [CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors)
- [HttpClient guidelines](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)
- [Caching overview](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/overview)
- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)

**What was tested:** all the C# samples were compiled with the .NET 10 SDK, using simple stand-ins for the database types. These claims were also run: record equality, `GetOrAdd` calling its factory more than once, the scope check in Development and Production, error and 401 responses, a failing background service, and thread pool starvation.

**Still to verify:** points not covered by the pages above, such as JWT and token storage advice, resilience settings and migration advice, are general engineering knowledge. .NET 11 behaviour was not tested.

Question topics were compared with published sets for [senior .NET](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) and [.NET web APIs](https://codewithmukesh.com/blog/dotnet-webapi-interview-questions/). The follow-up chains, design advice and "Say this" lines are Claude's own suggestions, not quotes from real interviews.
