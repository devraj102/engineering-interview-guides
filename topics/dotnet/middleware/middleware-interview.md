# The ASP.NET Core Pipeline: Middleware and Filters

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

"What is middleware?" is one of the most common questions in a .NET interview, and nearly everybody can answer it. Then it gets harder: "Your log says 200, but the customer got half a file. How?", "Why did the errors disappear from the dashboard after the update?", "Fifteen teams need this. Where do you put it?" This book is built around those follow-ups, with small programs that show what the pipeline really does.

<!-- toc -->

- [Try these first](#try-these-first)
- [How to use this book](#how-to-use-this-book)
- [1. What the pipeline is](#1-what-the-pipeline-is)
  - [1. What is middleware, and how does the request pipeline work?](#1-what-is-middleware-and-how-does-the-request-pipeline-work)
  - [2. Walk me through a request, from the socket to your code and back.](#2-walk-me-through-a-request-from-the-socket-to-your-code-and-back)
  - [3. What is a RequestDelegate?](#3-what-is-a-requestdelegate)
- [2. Branches and exits](#2-branches-and-exits)
  - [4. What is the difference between Use, Run and Map?](#4-what-is-the-difference-between-use-run-and-map)
  - [5. How does short-circuiting work, and when do you use it?](#5-how-does-short-circuiting-work-and-when-do-you-use-it)
  - [6. How do you run middleware only for some requests?](#6-how-do-you-run-middleware-only-for-some-requests)
- [3. The order](#3-the-order)
  - [7. Why does the order of middleware matter?](#7-why-does-the-order-of-middleware-matter)
  - [8. You use WebApplication and never call UseRouting. How does it still work?](#8-you-use-webapplication-and-never-call-userouting-how-does-it-still-work)
  - [9. How do you find out which middleware really runs, and in which order?](#9-how-do-you-find-out-which-middleware-really-runs-and-in-which-order)
- [4. Routing: the board](#4-routing-the-board)
  - [10. How does endpoint routing work, and what was better than before?](#10-how-does-endpoint-routing-work-and-what-was-better-than-before)
  - [11. How do attribute routing and conventional routing differ?](#11-how-do-attribute-routing-and-conventional-routing-differ)
  - [12. How do you let a health check skip most of the pipeline?](#12-how-do-you-let-a-health-check-skip-most-of-the-pipeline)
- [5. Writing your own middleware](#5-writing-your-own-middleware)
  - [13. How do you write custom middleware?](#13-how-do-you-write-custom-middleware)
  - [14. Why can't middleware take a scoped service in its constructor?](#14-why-cant-middleware-take-a-scoped-service-in-its-constructor)
  - [15. A middleware calls next without await. What happens?](#15-a-middleware-calls-next-without-await-what-happens)
  - [16. How does one middleware hand something to a later one?](#16-how-does-one-middleware-hand-something-to-a-later-one)
- [6. When the response has started](#6-when-the-response-has-started)
  - [17. You get "Headers are read-only, response has already started". What is wrong?](#17-you-get-headers-are-read-only-response-has-already-started-what-is-wrong)
  - [18. The access log says 200, but customers report broken downloads. How is that possible?](#18-the-access-log-says-200-but-customers-report-broken-downloads-how-is-that-possible)
- [7. Reading and changing bodies](#7-reading-and-changing-bodies)
  - [19. You must log request and response bodies for all endpoints. How do you do it?](#19-you-must-log-request-and-response-bodies-for-all-endpoints-how-do-you-do-it)
  - [20. After adding an audit middleware, memory rises and the first byte comes late. What do you suspect?](#20-after-adding-an-audit-middleware-memory-rises-and-the-first-byte-comes-late-what-do-you-suspect)
- [8. Errors](#8-errors)
  - [21. How do you handle exceptions in one place?](#21-how-do-you-handle-exceptions-in-one-place)
  - [22. You update to .NET 10, and the error dashboard goes quiet. Has the software become better?](#22-you-update-to-net-10-and-the-error-dashboard-goes-quiet-has-the-software-become-better)
  - [23. Your error page saves a row in the database. Suddenly, half an order is saved, too. How?](#23-your-error-page-saves-a-row-in-the-database-suddenly-half-an-order-is-saved-too-how)
  - [24. The client gets a 405 instead of your error page. Why?](#24-the-client-gets-a-405-instead-of-your-error-page-why)
  - [25. Your middleware sets a header with the correlation ID. On error answers, it's missing. Why?](#25-your-middleware-sets-a-header-with-the-correlation-id-on-error-answers-its-missing-why)
  - [26. A client closes the browser while your endpoint works. What do you see?](#26-a-client-closes-the-browser-while-your-endpoint-works-what-do-you-see)
- [9. MVC filters](#9-mvc-filters)
  - [27. Which kinds of filters are there, and in which order do they run?](#27-which-kinds-of-filters-are-there-and-in-which-order-do-they-run)
  - [28. How does a filter get its services?](#28-how-does-a-filter-get-its-services)
  - [29. Which exceptions does an exception filter not catch?](#29-which-exceptions-does-an-exception-filter-not-catch)
  - [30. Your own validation filter never runs. Why?](#30-your-own-validation-filter-never-runs-why)
  - [31. What is the difference between IActionFilter and IAsyncActionFilter?](#31-what-is-the-difference-between-iactionfilter-and-iasyncactionfilter)
- [10. Endpoint filters](#10-endpoint-filters)
  - [32. How does an endpoint filter differ from an action filter?](#32-how-does-an-endpoint-filter-differ-from-an-action-filter)
- [11. Middleware, filter or something else?](#11-middleware-filter-or-something-else)
  - [33. When do you use middleware, and when a filter?](#33-when-do-you-use-middleware-and-when-a-filter)
  - [34. Where would you put logging, validation and transactions, if a MediatR behaviour or a decorator could do it, too?](#34-where-would-you-put-logging-validation-and-transactions-if-a-mediatr-behaviour-or-a-decorator-could-do-it-too)
  - [35. How do you make a write endpoint idempotent in the pipeline?](#35-how-do-you-make-a-write-endpoint-idempotent-in-the-pipeline)
- [12. Seeing what happens](#12-seeing-what-happens)
  - [36. How do you add a correlation ID to every request?](#36-how-do-you-add-a-correlation-id-to-every-request)
  - [37. What do you measure in the pipeline, and where?](#37-what-do-you-measure-in-the-pipeline-and-where)
- [13. In front of your application](#13-in-front-of-your-application)
  - [38. After the move behind a load balancer, the browser reports "too many redirects". Why?](#38-after-the-move-behind-a-load-balancer-the-browser-reports-too-many-redirects-why)
  - [39. What is Kestrel, and do you need a proxy in front of it?](#39-what-is-kestrel-and-do-you-need-a-proxy-in-front-of-it)
- [14. Limits and foreign pages](#14-limits-and-foreign-pages)
  - [40. How do you limit the rate of requests?](#40-how-do-you-limit-the-rate-of-requests)
  - [41. The browser reports a CORS error, but the server log shows 401. What is going on?](#41-the-browser-reports-a-cors-error-but-the-server-log-shows-401-what-is-going-on)
  - [42. How do you make sure that a request doesn't run for ever?](#42-how-do-you-make-sure-that-a-request-doesnt-run-for-ever)
- [15. Testing and cost](#15-testing-and-cost)
  - [43. How do you test middleware?](#43-how-do-you-test-middleware)
  - [44. What does middleware cost? We have 25 of them.](#44-what-does-middleware-cost-we-have-25-of-them)
- [16. Deciding for a whole system](#16-deciding-for-a-whole-system)
  - [45. Fifteen teams need the same behaviour for errors, logs and trace IDs. How do you do it?](#45-fifteen-teams-need-the-same-behaviour-for-errors-logs-and-trace-ids-how-do-you-do-it)
  - [46. Where does authentication belong: gateway or service?](#46-where-does-authentication-belong-gateway-or-service)
  - [47. You serve many customers with one application. How does the pipeline know the tenant?](#47-you-serve-many-customers-with-one-application-how-does-the-pipeline-know-the-tenant)
  - [48. You inherit an old ASP.NET application with twelve HTTP modules. How do you move it?](#48-you-inherit-an-old-aspnet-application-with-twelve-http-modules-how-do-you-move-it)
  - [49. A fault in your shared package has stopped several services. What do you change?](#49-a-fault-in-your-shared-package-has-stopped-several-services-what-do-you-change)
- [17. Quick answers to rarer questions](#17-quick-answers-to-rarer-questions)
  - [50. What were HTTP modules, handlers and OWIN?](#50-what-were-http-modules-handlers-and-owin)
  - [51. What do Startup.Configure and ConfigureServices do?](#51-what-do-startupconfigure-and-configureservices-do)
  - [52. Where do static files belong in the order?](#52-where-do-static-files-belong-in-the-order)
  - [53. What do UseHttpsRedirection and UseHsts do?](#53-what-do-usehttpsredirection-and-usehsts-do)
  - [54. What is the difference between response caching and output caching?](#54-what-is-the-difference-between-response-caching-and-output-caching)
  - [55. Where does response compression go?](#55-where-does-response-compression-go)
  - [56. What is a DelegatingHandler?](#56-what-is-a-delegatinghandler)
  - [57. How do you reach HttpContext in a class deep inside?](#57-how-do-you-reach-httpcontext-in-a-class-deep-inside)
  - [58. Does the pipeline run for SignalR and gRPC as well?](#58-does-the-pipeline-run-for-signalr-and-grpc-as-well)
  - [59. Can a controller itself be a filter?](#59-can-a-controller-itself-be-a-filter)
  - [60. What filters does Razor Pages have?](#60-what-filters-does-razor-pages-have)
  - [61. What does UseDeveloperExceptionPage show, and why never in production?](#61-what-does-usedeveloperexceptionpage-show-and-why-never-in-production)
  - [62. How do you handle a 404 for an API and a page for a website in one application?](#62-how-do-you-handle-a-404-for-an-api-and-a-page-for-a-website-in-one-application)
  - [63. Can middleware change the path?](#63-can-middleware-change-the-path)
  - [64. How do you build a link to another endpoint?](#64-how-do-you-build-a-link-to-another-endpoint)
  - [65. Can you run middleware inside MVC, only for one action?](#65-can-you-run-middleware-inside-mvc-only-for-one-action)
- [18. Practise: diagnose, predict, decide](#18-practise-diagnose-predict-decide)
- [19. The last day before the interview](#19-the-last-day-before-the-interview)
- [All the questions](#all-the-questions)
- [Sources](#sources)

<!-- /toc -->

## Try these first

These are the main questions. Answer each one aloud before you read anything, and mark how it went. Then read only where you were unsure or stuck.

<!-- main -->

- [1. What is middleware, and how does the request pipeline work?](#1-what-is-middleware-and-how-does-the-request-pipeline-work) <br>☐ easy ☐ unsure ☐ stuck
- [4. What is the difference between Use, Run and Map?](#4-what-is-the-difference-between-use-run-and-map) <br>☐ easy ☐ unsure ☐ stuck
- [5. How does short-circuiting work, and when do you use it?](#5-how-does-short-circuiting-work-and-when-do-you-use-it) <br>☐ easy ☐ unsure ☐ stuck
- [7. Why does the order of middleware matter?](#7-why-does-the-order-of-middleware-matter) <br>☐ easy ☐ unsure ☐ stuck
- [8. You use WebApplication and never call UseRouting. How does it still work?](#8-you-use-webapplication-and-never-call-userouting-how-does-it-still-work) <br>☐ easy ☐ unsure ☐ stuck
- [10. How does endpoint routing work, and what was better than before?](#10-how-does-endpoint-routing-work-and-what-was-better-than-before) <br>☐ easy ☐ unsure ☐ stuck
- [13. How do you write custom middleware?](#13-how-do-you-write-custom-middleware) <br>☐ easy ☐ unsure ☐ stuck
- [14. Why can't middleware take a scoped service in its constructor?](#14-why-cant-middleware-take-a-scoped-service-in-its-constructor) <br>☐ easy ☐ unsure ☐ stuck
- [15. A middleware calls next without await. What happens?](#15-a-middleware-calls-next-without-await-what-happens) <br>☐ easy ☐ unsure ☐ stuck
- [17. You get "Headers are read-only, response has already started". What is wrong?](#17-you-get-headers-are-read-only-response-has-already-started-what-is-wrong) <br>☐ easy ☐ unsure ☐ stuck
- [18. The access log says 200, but customers report broken downloads. How is that possible?](#18-the-access-log-says-200-but-customers-report-broken-downloads-how-is-that-possible) <br>☐ easy ☐ unsure ☐ stuck
- [19. You must log request and response bodies for all endpoints. How do you do it?](#19-you-must-log-request-and-response-bodies-for-all-endpoints-how-do-you-do-it) <br>☐ easy ☐ unsure ☐ stuck
- [21. How do you handle exceptions in one place?](#21-how-do-you-handle-exceptions-in-one-place) <br>☐ easy ☐ unsure ☐ stuck
- [22. You update to .NET 10, and the error dashboard goes quiet. Has the software become better?](#22-you-update-to-net-10-and-the-error-dashboard-goes-quiet-has-the-software-become-better) <br>☐ easy ☐ unsure ☐ stuck
- [24. The client gets a 405 instead of your error page. Why?](#24-the-client-gets-a-405-instead-of-your-error-page-why) <br>☐ easy ☐ unsure ☐ stuck
- [25. Your middleware sets a header with the correlation ID. On error answers, it's missing. Why?](#25-your-middleware-sets-a-header-with-the-correlation-id-on-error-answers-its-missing-why) <br>☐ easy ☐ unsure ☐ stuck
- [27. Which kinds of filters are there, and in which order do they run?](#27-which-kinds-of-filters-are-there-and-in-which-order-do-they-run) <br>☐ easy ☐ unsure ☐ stuck
- [28. How does a filter get its services?](#28-how-does-a-filter-get-its-services) <br>☐ easy ☐ unsure ☐ stuck
- [29. Which exceptions does an exception filter not catch?](#29-which-exceptions-does-an-exception-filter-not-catch) <br>☐ easy ☐ unsure ☐ stuck
- [32. How does an endpoint filter differ from an action filter?](#32-how-does-an-endpoint-filter-differ-from-an-action-filter) <br>☐ easy ☐ unsure ☐ stuck
- [33. When do you use middleware, and when a filter?](#33-when-do-you-use-middleware-and-when-a-filter) <br>☐ easy ☐ unsure ☐ stuck
- [34. Where would you put logging, validation and transactions, if a MediatR behaviour or a decorator could do it, too?](#34-where-would-you-put-logging-validation-and-transactions-if-a-mediatr-behaviour-or-a-decorator-could-do-it-too) <br>☐ easy ☐ unsure ☐ stuck
- [36. How do you add a correlation ID to every request?](#36-how-do-you-add-a-correlation-id-to-every-request) <br>☐ easy ☐ unsure ☐ stuck
- [37. What do you measure in the pipeline, and where?](#37-what-do-you-measure-in-the-pipeline-and-where) <br>☐ easy ☐ unsure ☐ stuck
- [38. After the move behind a load balancer, the browser reports "too many redirects". Why?](#38-after-the-move-behind-a-load-balancer-the-browser-reports-too-many-redirects-why) <br>☐ easy ☐ unsure ☐ stuck
- [40. How do you limit the rate of requests?](#40-how-do-you-limit-the-rate-of-requests) <br>☐ easy ☐ unsure ☐ stuck
- [41. The browser reports a CORS error, but the server log shows 401. What is going on?](#41-the-browser-reports-a-cors-error-but-the-server-log-shows-401-what-is-going-on) <br>☐ easy ☐ unsure ☐ stuck
- [43. How do you test middleware?](#43-how-do-you-test-middleware) <br>☐ easy ☐ unsure ☐ stuck
- [44. What does middleware cost? We have 25 of them.](#44-what-does-middleware-cost-we-have-25-of-them) <br>☐ easy ☐ unsure ☐ stuck
- [45. Fifteen teams need the same behaviour for errors, logs and trace IDs. How do you do it?](#45-fifteen-teams-need-the-same-behaviour-for-errors-logs-and-trace-ids-how-do-you-do-it) <br>☐ easy ☐ unsure ☐ stuck
- [46. Where does authentication belong: gateway or service?](#46-where-does-authentication-belong-gateway-or-service) <br>☐ easy ☐ unsure ☐ stuck
- [47. You serve many customers with one application. How does the pipeline know the tenant?](#47-you-serve-many-customers-with-one-application-how-does-the-pipeline-know-the-tenant) <br>☐ easy ☐ unsure ☐ stuck

<!-- /main -->

## How to use this book

### Where the questions come from

This book started with interview questions from 64 sources: lists on websites, articles, question collections and interview reports. Together they hold 606 questions about middleware, filters, routing and errors. Many ask the same thing in other words, so they were put together by topic. The table shows in how many sources each topic appears.

| Topic | Sources out of 64 | Chapter |
| --- | --- | --- |
| What middleware is, and how a request goes through the pipeline | 43 | 1 |
| Handling errors in one place | 37 | 8 |
| Routing | 28 | 4 |
| The order of middleware | 27 | 3 |
| Middleware or filter? | 26 | 11 |
| Writing your own middleware, and its services | 27 | 5 |
| `Use`, `Run`, `Map` and branches | 22 | 2 |
| Logs, traces and correlation IDs | 19 | 12 |
| The kinds of filters and their order | 16 | 9 |
| Short-circuiting, and a response that has started | 16 | 1, 2, 6 |
| Kestrel and proxies | 14 | 13 |
| Rate limiting and CORS | 14 | 14 |
| Endpoint filters | 10 | 10 |
| Testing and cost | 6 | 15 |
| Reading and changing bodies | 5 | 7 |
| Decisions for a whole system | 4 | 16 |

Read these numbers with care. Websites copy from each other, and nobody can promise you which questions will come.

### Which level the book is for

The basics are here, but short. Most of the space belongs to what senior engineers, staff engineers and architects are asked: finding a fault in production, choosing between two ways, saying what a choice costs, and the effect on the whole system.

The sources are weaker here than one would like. 26 of the 64 say that they are for senior or experienced people, or have a part for them. Only two of these name staff engineers or architects, and in one of the two, that part couldn't be read. Five are single reports of real interviews, and a sixth source says that its questions come from recorded interviews. So the direction comes from these sources, and most of the deeper follow-ups were written for this book, from the documentation, the source code of ASP.NET Core and the experiments.

### How a chapter works

Each chapter first explains one idea, usually with a small program and its real output. Then the interview starts. A numbered question comes with an answer that you can **say aloud** in about half a minute. After it come the follow-ups, and each one goes a little deeper than the last.

A star marks a main question. The three boxes below it are for your reviews: answer the question again after one day, after three days and after seven days, and tick the box when it came easily.

**If time is short,** do the main questions and then chapter 18, with the cases to diagnose and the scenarios. If you already know the basics, skim chapters 1 and 2 and start with chapter 3. On the last day, use chapter 19.

This book stands alone. [Dependency injection](../dependency-injection/dependency-injection-interview.md) explains lifetimes in depth, and [async and await](../async-await/async-await-interview.md) explains what happens to the threads while a request waits.

### Running the programs

You need to know C# and the basics of a web application. The code is for .NET 10, and the text says where .NET 11 behaves differently.

To try a program, create a project with `dotnet new web`, replace the contents of `Program.cs`, and put the file [Try.cs](Try.cs) beside it. This helper keeps the examples short. `Try.Builder()` is a normal `WebApplication.CreateBuilder` for the environment `Production`, without log output. `app.Send(...)` starts the application, sends real HTTP requests to it and prints the answers:

```text
> GET /orders/7 X-Key:secret      a request, here with one header
  guard: in                       written by the program while it works
< 200 order 7                     the status and the body of the answer
```

`Try.Show` names response headers that are printed too, in square brackets. `AddPretendLogin()` replaces a real login: the header `X-User` says who it is. It's only for trying things out.

### The workshop

One picture goes through the whole book: a repair workshop with a **driveway**. A car comes in at the gate and drives past several stations. One writes down the time, one checks the papers, one reads the job sheet and says which bay the car belongs to. At the end is the **bay**, where the work is done. Then the car drives back over the same driveway, past the same stations, in the opposite order. So each station sees the car twice, and a station can also send it back at once.

| In the workshop | In ASP.NET Core |
| --- | --- |
| The car | A request, and on the way out its response |
| A station on the driveway | Middleware |
| The driveway with all stations | The pipeline |
| The board that says which bay | Routing |
| The bay | The endpoint: a controller action or a handler |
| Helpers inside the bay, who see the parts on the bench | Filters |
| The front wheels are on the street | The response has started |

The picture has a limit: in ASP.NET Core, each station *calls* the next one and waits until that call is finished.

## 1. What the pipeline is

*Asked in 43 of the 64 sources, more often than anything else*

Every request needs the same things around it: a log entry, a check of the login, an answer if something breaks. If each endpoint does this by itself, somebody will forget it in one of a hundred places. So this work stands in front of the endpoints, once.

How can one piece of code stand *around* another one? It gets the next step as a value, and decides when to call it. This program builds a pipeline by hand, without a web server:

```csharp
using Step = System.Func<System.Action<string>, System.Action<string>>;

Step door = next => car =>
{
    Console.WriteLine($"door:  {car} comes in");
    next(car);
    Console.WriteLine($"door:  {car} goes out");
};

Step guard = next => car =>
{
    if (car.StartsWith("unknown"))
    {
        Console.WriteLine($"guard: {car} is sent back");
        return;                                   // next is not called
    }
    Console.WriteLine($"guard: {car} may pass");
    next(car);
    Console.WriteLine($"guard: {car} passes again");
};

Action<string> pipeline = car => Console.WriteLine($"bay:   {car} is repaired");
foreach (var step in new[] { door, guard }.Reverse())
    pipeline = step(pipeline);                    // wrap it, from the inside out

pipeline("red car");
Console.WriteLine();
pipeline("unknown car");
```

```text
door:  red car comes in
guard: red car may pass
bay:   red car is repaired
guard: red car passes again
door:  red car goes out

door:  unknown car comes in
guard: unknown car is sent back
door:  unknown car goes out
```

The stations are put together from the inside out: first the bay, then the guard around it, then the door around both. That is why the first one that you register becomes the outermost. The unknown car never reaches the bay, because the guard doesn't call `next`. But the door still sees it go out.

`ApplicationBuilder.Build()` in ASP.NET Core [works in the same way](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/Http/Http/src/Builder/ApplicationBuilder.cs). It goes through its list backwards and wraps one step around the other. The type of a step is `Func<RequestDelegate, RequestDelegate>`, and a `RequestDelegate` is a function that takes an `HttpContext` and returns a `Task`. The innermost step sets the status 404, so that a request that nobody has answered still gets an answer.

This is how it looks in an application:

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("  door: in");
    await next(context);
    Console.WriteLine($"  door: out, status {context.Response.StatusCode}");
});
app.Use(async (context, next) =>
{
    if (context.Request.Headers["X-Key"] != "secret")
    {
        context.Response.StatusCode = 401;
        return;                                   // short-circuit
    }
    Console.WriteLine("  guard: in");
    await next(context);
    Console.WriteLine("  guard: out");
});
app.MapGet("/orders/7", () =>
{
    Console.WriteLine("  endpoint");
    return "order 7";
});
```

**Predict.** Which lines are printed for a request with the key, and which for one without it?

```text
> GET /orders/7 X-Key:secret
  door: in
  guard: in
  endpoint
  guard: out
  door: out, status 200
< 200 order 7
> GET /orders/7
  door: in
  door: out, status 401
< 401
```

The guard answers the second request itself and returns without calling `next`. That is called **short-circuiting**. The door runs its second half in both cases, and there it can read the status.

![A car passes the stations on the way in, and the same stations in the opposite order on the way out](images/pipeline-driveway.svg)

*The first station is the outermost: it sees every request first and every response last.*

**Remember:** Middleware is code around the rest of the pipeline. What stands before `next` runs on the way in, and what stands after it runs on the way out, in the opposite order.

### 1. What is middleware, and how does the request pipeline work?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Middleware is a component that handles every request on its way to the endpoint and the response on its way back. Each one receives the `HttpContext` and a delegate for the next step. It can do something before, call the next one, and do something after it, or it can answer by itself and end the way there. The order of registration is the order on the way in, and it's reversed on the way out. Logging, error handling, routing, authentication and authorization are all built like this.

**"How does the framework build it from my calls to Use?"**

Each `Use` adds a function to a list. At the start, `Build` goes through the list from the last to the first and gives each function the step that comes after it. The result is one delegate that calls all the others. This happens once, and the list isn't changed afterwards. So middleware can't be added while the application runs. If I need a switch, the middleware asks a setting on each request and calls `next` if it's off.

**"What travels through the pipeline?"**

One `HttpContext` for each request. It holds the request, the response, the user, the services of this request, a signal that the client has gone away, and `Items`, a small store for things that one step leaves for a later one. It [isn't safe for several threads](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-context), and the server uses it again for another request, so nobody may keep it.

**"What happens if a middleware forgets to call next?"**

Nothing behind it runs. If it also writes nothing, the client gets a status 200 with an empty body, because 200 is the value at the beginning. That is a nasty fault, since all monitoring looks green.

**"And if nobody forgets it, but no endpoint fits?"**

Then the request reaches the end of the pipeline, and the built-in last step sets 404. The error number is set there and not by routing. A station of mine that runs after `next` can still change it, because nothing has been sent yet.

### 2. Walk me through a request, from the socket to your code and back.

**Say this:** The operating system hands the connection to Kestrel, the web server inside the process. Kestrel reads the bytes, understands the HTTP message, and an `HttpContext` is created for it. The hosting layer starts the activity for tracing and calls the pipeline. The outer middleware runs first, then routing chooses the endpoint, then authentication and authorization decide. The endpoint binds its parameters, passes its filters, and my handler runs. The result is written to the response, and control goes back through the same middleware. When the body is finished, the services of the request are disposed.

**"When is the scope for scoped services created?"**

On first use. `HttpContext.RequestServices` creates it when somebody asks for a service, and it's disposed after the response is complete. So the `DbContext` in my handler and the one that a middleware takes from `RequestServices` are the same object.

**"Is there one thread for each request?"**

No. A request takes a thread while there's something to calculate. While it waits for the database with `await`, it holds none, and it may continue on another thread. That is why values that belong to a request must live in the `HttpContext` or in a scoped service, and not in a `[ThreadStatic]` field.

**"Two requests come over one connection. Do they share anything?"**

With HTTP/1.1, they run one after the other, and Kestrel uses the same objects again for the second. With HTTP/2, many run at the same time over one connection. In both cases each request has its own context during its time. Chapter 5 shows what happens if one request keeps working after its end: its answer lands in the next one.

### 3. What is a RequestDelegate?

**Say this:** A function that takes an `HttpContext` and returns a `Task`. It represents "everything that comes from here on". My middleware gets one as `next`, and the whole finished pipeline is one, too. An endpoint also holds one. So all parts fit together, because they have the same shape.

**"Why does it return a Task?"**

Because the rest of the pipeline waits for databases and networks. The middleware must know when the work behind it is finished, before its own second half runs. If I don't await this task, the outer part goes on while the inner part still writes. Then the response is closed too early.

## 2. Branches and exits

*Asked in 22 of the 64 sources*

Not every car drives the same way. The driveway can end at a station, or it can fork. A fork has one question that decides everything: **does it lead back to the main road?**

| Method | When it applies | Does it lead back? |
| --- | --- | --- |
| `Use` | Always | It can call `next` |
| `Run` | Always | No. It has no `next` |
| `Map` | The path starts with this segment | No |
| `MapWhen` | A condition is true | No |
| `UseWhen` | A condition is true | Yes, if nothing in the branch ends it |
| `MapGet`, `MapPost`, `MapControllers` | They don't add a step. They register endpoints for routing | – |

The last line is the trap. `app.Map("/admin", branch => ...)` with a pipeline inside is a fork in the road. `app.MapGet("/admin", ...)` only writes a bay on the board, and routing leads there.

```csharp
var app = Try.Builder().Build();

app.Map("/admin", branch => branch.Run(context =>
    context.Response.WriteAsync(
        $"admin branch, PathBase {context.Request.PathBase}, "
        + $"Path {context.Request.Path}")));

app.MapWhen(context => context.Request.Query.ContainsKey("preview"), branch =>
    branch.Run(context => context.Response.WriteAsync("preview branch")));

app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), branch =>
    branch.Use(async (context, next) =>
    {
        context.Response.Headers["X-Api"] = "yes";
        await next(context);
    }));

app.MapGet("/api/orders", () => "orders");
app.MapGet("/home", () => "home");

Try.Show = ["X-Api"];
await app.Send("GET /admin/users", "GET /home?preview=1",
    "GET /api/orders", "GET /home",
    "GET /administrator");
```

**Predict.** What does the admin branch see as its path? And does `/administrator` go into it?

```text
> GET /admin/users
< 200 admin branch, PathBase /admin, Path /users
> GET /home?preview=1
< 200 preview branch
> GET /api/orders
< 200 orders [X-Api: yes]
> GET /home
< 200 home
> GET /administrator
< 404
```

`Map` cuts the matched part off the path and moves it to `PathBase`, so a branch doesn't need to know where it was attached. It compares whole segments, so `/administrator` isn't `/admin`. The branch for `/api` adds a header and leads back, and the normal endpoint answers.

**Remember:** `Map` and `MapWhen` leave the main road for good. `UseWhen` is a detour.

### 4. What is the difference between Use, Run and Map?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `Use` adds middleware that can call the next one. `Run` adds the end: it gets no `next`, so everything registered behind it is unreachable. `Map` opens a branch for a path, with its own small pipeline, and it doesn't come back. For a condition that isn't a path, there are `MapWhen`, which doesn't come back, and `UseWhen`, which does. In daily work I mostly write `Use`, and I leave the choice by path to routing.

**"Somebody adds an app.Run with a delegate. Now all endpoints are gone, although they are registered before it. Why?"**

```csharp
app.MapGet("/orders/7", () => "order 7");
app.Run(context => context.Response.WriteAsync("nobody else gets the request"));

await app.Send("GET /orders/7");
```

```text
> GET /orders/7
< 200 nobody else gets the request
```

Because the order in the file isn't the order of the pipeline here. `MapGet` only registers an endpoint. `WebApplication` puts the step that *executes* endpoints [at the very end](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware#middleware-order), behind all my middleware. The `Run` stands in front of it and answers everything. The call `app.Run()` without a delegate is something else: it starts the server.

**"How do I answer everything that no endpoint wants, then?"**

With `app.MapFallback(...)`. It's an endpoint with the lowest priority, so it takes part in routing and authorization. But it takes more than one expects. Chapter 4 shows how it hides a wrong method.

**"Would you use Map to give the admin area its own authentication?"**

Rather not. Inside such a branch, my own `Run` has no endpoint, so `[Authorize]` and policies have nothing to stand on, and I'd check by hand. A route group does the same job better: `app.MapGroup("/admin").RequireAuthorization("Admin")`. I use `Map` for something that is a small application of its own.

### 5. How does short-circuiting work, and when do you use it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A middleware answers the request itself and doesn't call `next`. Static files do that when the file exists, authorization does it for a refused request, the rate limiter for one too many, a cache for a hit. It saves all the work behind it, so a cheap check that refuses many requests belongs near the front. What ran before it still gets its second half, so the outer log also sees refused requests.

**"What do you have to set when you short-circuit?"**

A status and, for an API, a body in the same error format as everywhere else. Otherwise, it's a 200 without content. I also keep in mind who runs *outside* of me. If CORS stands behind my middleware, a browser can't read my 401, and the front end reports a CORS error.

**"Can too much short-circuiting be a problem?"**

Yes, when the check needs something that comes later. A middleware that answers from a cache before authorization gives the cached page of one customer to everybody. So the question isn't only "how early?" but "what must be known first?"

### 6. How do you run middleware only for some requests?

**Say this:** If it depends on the path or a header, `UseWhen` with a condition is enough. If it depends on *which endpoint* will run, I put a marker on the endpoint, as metadata, and the middleware looks for it after routing. That is safer, because a path in a condition is a copy of the route, and one of the two will be changed without the other. If only a few endpoints need it, an endpoint filter is simpler still.

**"When is the condition of UseWhen evaluated?"**

For each request, when it reaches this place. But the branch is built once, at the start. So the middleware in the branch is also created once, and a setting read while building it doesn't change later.

**"Somebody writes if (app.Environment.IsDevelopment()) around a Use. Is that the same?"**

No. This `if` runs once at the start and decides whether the step exists at all. It's right for a developer page. It's wrong for a feature that should be switched on without a restart.

## 3. The order

*Asked in 27 of the 64 sources*

A guard who checks papers can stand before or after the board that says which bay the car needs. If different bays have different rules, the guard must know the bay first. This is the pattern behind every question about order: **each station needs something that an earlier one has found out.**

| Step | What it needs from before | Who needs it |
| --- | --- | --- |
| `UseForwardedHeaders` | – | Everybody who reads the scheme, host or client address |
| `UseExceptionHandler` | – | Everybody: it catches only what happens behind it |
| `UseHsts`, `UseHttpsRedirection` | The real scheme | – |
| `UseStaticFiles` | – | – |
| `UseRouting` | The final path | CORS, authorization, limits and timeouts for single endpoints |
| `UseCors` | The endpoint, if it has its own policy | The browser, also for refused requests |
| `UseAuthentication` | The scheme, for cookies and redirects | Authorization, limits for each user |
| `UseAuthorization` | The endpoint and the user | – |
| `UseRateLimiter` | The endpoint, and the user if the limit counts users | – |
| `UseOutputCache` | CORS, authentication and authorization | – |
| The endpoint | All of the above | – |

This isn't a list to learn by heart. Read the second column, and the order follows from it. Where the limiter stands is a choice, and chapter 14 comes back to it.

In a `WebApplication`, some of these steps [appear without being written](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/DefaultBuilder/src/WebApplicationBuilder.cs):

| Added automatically | Under which condition | Where |
| --- | --- | --- |
| The developer exception page | The environment is Development | At the front |
| Routing | There are endpoints, and I didn't call `UseRouting` | Before my middleware |
| Authentication, authorization | Their services are registered, and I didn't call them | Before all my middleware. In .NET 11, behind my own `UseRouting` if I call it |
| The check against foreign forms (CSRF) | From .NET 11, with endpoints | After routing |
| The execution of the endpoints | There are endpoints | At the end |

Let's test the most famous rule. The same endpoint needs a login, and only the order changes:

```csharp
await Run("nothing written", app => { });
await Run("authorization before authentication", app =>
{
    app.UseAuthorization();
    app.UseAuthentication();
});
await Run("authorization before routing", app =>
{
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRouting();
});
await Run("routing, authentication, authorization", app =>
{
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();
});
```

**Predict.** Asha has valid papers. In which of the four cases does she get her orders? And does anybody without papers get in?

```text
-- nothing written
> GET /orders X-User:asha
< 200 orders of asha
> GET /orders
< 401
-- authorization before authentication
> GET /orders X-User:asha
< 401
> GET /orders
< 401
-- authorization before routing
> GET /orders X-User:asha
< 500
> GET /orders
< 500
-- routing, authentication, authorization
> GET /orders X-User:asha
< 200 orders of asha
> GET /orders
< 401
```

Nobody gets in without a login, whatever the order. With authorization first, there is no user yet, so even Asha gets 401. With routing last, authorization ran without knowing the endpoint. The endpoint notices that nobody checked its rule and throws an exception. A wrong order fails closed here.

But this safety net exists only for *endpoints*. It doesn't cover a middleware that answers by itself:

```csharp
var builder = Try.Builder();
builder.Services.AddPretendLogin();
var authorization = builder.Services.AddAuthorizationBuilder();
if (fallback)
    authorization.SetFallbackPolicy(new Microsoft.AspNetCore.Authorization
        .AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
var app = builder.Build();

app.Use((context, next) => context.Request.Path == "/export-early"
    ? context.Response.WriteAsync("all customers")
    : next(context));
app.UseAuthentication();
app.UseAuthorization();
app.Use((context, next) => context.Request.Path == "/export"
    ? context.Response.WriteAsync("all customers")
    : next(context));
app.MapGet("/orders", () => "orders");

await app.Send("GET /export-early", "GET /export",
    "GET /orders", "GET /nothing");
```

```text
-- fallback policy: False
> GET /export-early
< 200 all customers
> GET /export
< 200 all customers
> GET /orders
< 200 orders
> GET /nothing
< 404
-- fallback policy: True
> GET /export-early
< 200 all customers
> GET /export
< 401
> GET /orders
< 401
> GET /nothing
< 401
```

Without a fallback policy, both exports are open, even the one *behind* `UseAuthorization`. A middleware has no endpoint and so no rule, and authorization lets it pass. A **fallback policy** says: whoever has no rule of their own needs a login. It protects everything behind `UseAuthorization`, but nothing in front of it. It also turns the 404 into a 401, and it asks a health check for a login.

**Remember:** Ask of each step: what must be known before it, and who must still see its answer?

### 7. Why does the order of middleware matter?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Because each one works with what the earlier ones have found out, and wraps what comes later. The exception handler must be outside, since it only catches what runs inside it. Authorization needs the user from authentication and the endpoint from routing. CORS must be outside of everything that can refuse, so that the browser may read the refusal. If something should be cheap, such as serving a file, it goes early, and if it must know more, it goes later.

**"UseAuthorization stands before UseAuthentication. Is that a security hole?"**

In my test, it wasn't: everybody got 401, even those with a valid login. Authorization uses the user that is already there, and there was none. If the policy names its authentication scheme, authorization [calls that scheme itself](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/limitingidentitybyscheme), and it may even work. The real holes are elsewhere: middleware or files that answer before authorization, and endpoints that simply have no rule.

**"How do you protect yourself against an endpoint without a rule?"**

With a fallback policy that asks for a login, so that every open endpoint must say `AllowAnonymous`. If somebody forgets the rule, the result is a 401 that is noticed on the first day. Without the policy, it would be open data that nobody notices. After the change, I check the health endpoints, the login page and static files that run behind authorization. The error page belongs to them, too: `UseExceptionHandler("/error")` sends the request through authorization again, and in my test, somebody without a login got a 401 instead of the error.

**"What happens if the exception handler isn't first?"**

```text
Exception handler first: True
> GET /
< 500 sorry, something failed
> GET /?bad
< 500 sorry, something failed
Exception handler first: False
> GET /
< 500 sorry, something failed
> GET /?bad
< 500
```

It protects only what stands behind it. In the second half, a middleware in front of it throws for a bad key, and the client gets an empty 500 from the server. The error is in the server's log, but not in my format and not with my extra data. So it goes to the front, and only things that must also see its answers stand outside, such as a request log.

**"Where does your own middleware go?"**

I ask three questions. Does it need the endpoint or the user? Then after routing or authentication. Must it see refused requests, too, like an access log? Then before the ones that refuse. Can its own error be handled? Then after the exception handler. If it writes headers, I also ask whether they must be on error answers.

### 8. You use WebApplication and never call UseRouting. How does it still work?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `WebApplication` adds it. If there are endpoints and I haven't called `UseRouting` myself, routing runs before my middleware, and the execution of the endpoints is added at the end. In the same way, authentication and authorization are added, right behind this routing and before my own middleware, if their services are registered. So in a simple API, I can write none of them. I write them down as soon as something must stand between them, because then the place matters.

**"Does middleware that I register after MapGet still run?"**

```csharp
app.MapGet("/orders/7", () => "order 7");

app.Use(async (context, next) =>
{
    Console.WriteLine("  registered after MapGet, still runs for "
        + context.Request.Path);
    await next(context);
});
```

```text
> GET /orders/7
  registered after MapGet, still runs for /orders/7
< 200 order 7
> GET /nothing
  registered after MapGet, still runs for /nothing
< 404
```

Yes, for all requests. Registering an endpoint isn't a step in the pipeline, so it doesn't matter whether `MapGet` stands above or below. People who come from Express in Node.js expect the opposite, because there the first matching handler wins.

**"When do you have to call UseRouting yourself?"**

When a middleware must run *before* the route is chosen, because it changes the path. Without my call, routing has already happened, and my rewrite comes too late. With `app.UseRouting()` behind the rewrite, it uses the new path. But then I must write the two login steps behind it as well:

```csharp
foreach (var ownLogin in new[] { false, true })
{
    Console.WriteLine($"-- UseRouting by hand, login steps by hand: {ownLogin}");
    var builder = Try.Builder();
    builder.Services.AddPretendLogin();
    builder.Services.AddAuthorization();
    var app = builder.Build();
    app.UseRouting();
    if (ownLogin)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    }
    app.MapGet("/orders", () => "orders").RequireAuthorization();
    await app.Send("GET /orders", "GET /orders X-User:asha");
}
```

```text
-- UseRouting by hand, login steps by hand: False
> GET /orders
< 500
> GET /orders X-User:asha
< 500
-- UseRouting by hand, login steps by hand: True
> GET /orders
< 401
> GET /orders X-User:asha
< 200 orders
```

On .NET 10, the automatic login steps stay in front of *my* `UseRouting`. They see no endpoint, and each protected endpoint answers 500. .NET 11 puts them behind it, and both cases work there. Writing them down is right in both versions.

**"What is dangerous about the automatic steps?"**

That I can't see them. Say I register authentication and authorization, call neither, and add my own middleware that reads the user. It works, since both ran before mine. Then somebody adds an explicit `UseAuthentication()` at the end of the file "to make it clear". Now it runs *there*, and my middleware sees nobody. So a team writes the security steps explicitly, in one place.

### 9. How do you find out which middleware really runs, and in which order?

**Say this:** In the debugger, I look at the `app` object, which lists its middleware. While it runs, I switch on the category `Microsoft.AspNetCore` at the level `Debug` and see routing, authorization and the endpoint at work. To be sure about a rule, I write a test that starts the pipeline and sends a request: without a login, with a foreign origin, with an error. The test also protects the order against the next change.

**"The order in Program.cs looks right, but something runs before it. What can that be?"**

An `IStartupFilter`. A package can register one, and it wraps the whole pipeline of the application:

```csharp
class CompanyDefaults : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(
        Action<IApplicationBuilder> next) => app =>
    {
        app.Use((context, inner) =>
        {
            var endpoint = context.GetEndpoint()?.DisplayName ?? "(none)";
            Console.WriteLine($"  company middleware, endpoint {endpoint}");
            return inner(context);
        });
        next(app);
    };
}
```

```text
> GET /
  company middleware, endpoint (none)
  middleware of the team
< 200 ok
```

It ran before everything the team wrote, even before routing, so it sees no endpoint. That's useful for a company package and confusing if nobody knows about it. I search the registered services for `IStartupFilter`.

## 4. Routing: the board

*Asked in 28 of the 64 sources*

At the board, somebody reads the job sheet and says: "Bay 7." The car isn't there yet. It still has to pass the guard, and the guard now knows which rules bay 7 has.

This is **endpoint routing**. Choosing and executing are two separate steps, and middleware can stand between them:

```csharp
app.Use((context, next) =>
{
    Print("before routing", context);
    return next(context);
});
app.UseRouting();
app.Use((context, next) =>
{
    Print("after routing ", context);
    return next(context);
});

app.MapGet("/orders/{id:int}", (int id) => $"order {id}");

await app.Send("GET /orders/7", "GET /orders/seven");

static void Print(string where, HttpContext context) =>
    Console.WriteLine($"  {where}: endpoint "
        + (context.GetEndpoint()?.DisplayName ?? "(none)"));
```

```text
> GET /orders/7
  before routing: endpoint (none)
  after routing : endpoint HTTP: GET /orders/{id:int}
< 200 order 7
> GET /orders/seven
  before routing: endpoint (none)
  after routing : endpoint (none)
< 404
```

`UseRouting` finds the endpoint and puts it into the `HttpContext`. At the end of the pipeline, the endpoint middleware executes it. In between, everybody can ask `context.GetEndpoint()` and read the notes that are attached to it, its **metadata**. `[Authorize]`, a CORS policy, a name for OpenAPI and a timeout are all such notes. The attribute itself does nothing. A middleware reads it and acts.

We can use the same mechanism for ourselves. This one notes who used certain endpoints. It works only for those that ask for it:

```csharp
var app = Try.Builder().Build();

app.UseRouting();
app.Use(async (context, next) =>
{
    var access = context.GetEndpoint()?.Metadata.GetMetadata<AccessAttribute>();
    try { await next(context); }
    finally
    {
        if (access is not null)
            Console.WriteLine($"  access: {access.Action}, "
                + $"status {context.Response.StatusCode}");
    }
});

var prices = app.MapGroup("/prices")
    .WithMetadata(new AccessAttribute("prices read"));
prices.MapGet("/{id:int}", (int id) => 25.00m);
prices.MapPut("/{id:int}", [Access("price change")] (int id) =>
    Results.NoContent());
app.MapGet("/products", () => "all products");

await app.Send("GET /prices/7", "PUT /prices/7", "GET /products");

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
class AccessAttribute(string action) : Attribute
{
    public string Action => action;
}
```

```text
> GET /prices/7
  access: prices read, status 200
< 200 25.00
> PUT /prices/7
  access: price change, status 204
< 204
> GET /products
< 200 all products
```

The middleware contains no path. A new endpoint in the group is noted without anybody thinking of it, and the note at the endpoint wins over the one at the group, because `GetMetadata` returns the last one. This is a record of *access*. It doesn't know which price was changed to what, and it never sees a job that changes prices. A real audit of changes is written together with the change, as chapter 7 explains. And after an exception, the status here is still 200, because the handler outside sets the 500 later. The log in chapter 18 stands outside of the handler for this reason.

**Remember:** Routing decides early and executes late. What stands between can act on the decision.

### 10. How does endpoint routing work, and what was better than before?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `UseRouting` compares the request with all registered routes and puts the chosen endpoint into the context. The endpoint is executed at the end of the pipeline. Middleware between the two knows what will run and can read its metadata. In the old model, MVC chose the route inside itself, at the end. So authorization or CORS as middleware couldn't know which action was meant, and each framework needed its own solution. Now controllers, minimal APIs, gRPC and SignalR all use the same authorization.

**"Does it get slow with a thousand routes?"**

Hardly. The routes are compiled at the start into [a kind of state machine](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing#url-matching) that goes through the path segment by segment. It doesn't try one route after the other. Microsoft tests it with thousands of endpoints. If routing looks slow in a profile, the cause is usually a custom middleware or an expensive constraint.

**"Two routes match the same path. Which one wins?"**

The more specific one. A fixed text beats a parameter, a parameter with a constraint beats one without, and a catch-all comes last. The order of registration doesn't matter. If two are equally specific, there's an `AmbiguousMatchException` and a 500 when the request comes, not at the start. The analyzer in the SDK warns about it for minimal APIs.

**"When does a route parameter give 404, and when 400?"**

```csharp
app.MapGet("/orders/{id:int}", (int id) => $"constraint: order {id}");
app.MapGet("/invoices/{id}", (int id) => $"no constraint: invoice {id}");

app.MapGet("/products/{name}", (string name) => $"product {name}");
app.MapGet("/products/new", () => "the form for a new product");

app.MapGet("/bills/{id}", (string id) => "by id");
app.MapGet("/bills/{number}", (string number) => "by number");

app.MapPost("/carts", () => "created");
app.MapFallback(() => Results.Text("the page of the front end"));
```

```text
> GET /orders/7
< 200 constraint: order 7
> GET /orders/seven
< 200 the page of the front end
> GET /invoices/seven
< 400
> GET /products/new
< 200 the form for a new product
> GET /bills/7
< 500
> GET /carts
< 200 the page of the front end
> GET /anything
< 200 the page of the front end
```

Look at the second and third requests. With the constraint `{id:int}`, "seven" doesn't match the route, so there's no such address: normally 404, and here the fallback. Without it, the route matches, and binding the parameter fails: 400. A constraint is for telling routes apart. For checking input, [it's the wrong tool](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing#route-constraints), because the client learns nothing about the mistake.

**"And why does GET /carts deliver a page, when only POST exists?"**

Because of the fallback. Without it, routing would answer 405, "method not allowed". The fallback matches every method and every path that doesn't look like a file name, so it wins over the 405. An API client that uses the wrong method then gets a 200 with HTML. I limit it: `app.MapFallback("/app/{**path}", ...)`, or I add one for `/api/{**path}` that returns 404.

### 11. How do attribute routing and conventional routing differ?

**Say this:** With attribute routing, each action carries its own template, such as `[HttpGet("orders/{id}")]`. With conventional routing, one pattern such as `{controller=Home}/{action=Index}/{id?}` applies to all. I use attributes for APIs, because the address is a promise to clients and shouldn't change when somebody renames a method. Conventions fit classic MVC pages. With `[ApiController]`, attributes are required.

**"What does MapGroup give you?"**

One prefix and one place for rules: authorization, filters, limits, metadata. Groups can be nested. The filters of the outer group run first. It's my first choice for "all endpoints under /admin need this", because the rule and the address stand together.

### 12. How do you let a health check skip most of the pipeline?

**Say this:** With `.ShortCircuit()` on the endpoint. Routing then executes it at once, and everything behind routing is skipped: authentication, logs, limits. .NET 11 adds the attribute `[ShortCircuit]`, which also works on controllers. For addresses that only robots ask for, such as `favicon.ico`, there's `MapShortCircuit(404, ...)`.

```csharp
app.Use((context, next) =>
{
    Console.WriteLine("  before routing");
    return next(context);
});
app.UseRouting();
app.Use((context, next) =>
{
    Console.WriteLine("  after routing");
    return next(context);
});
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => "healthy").ShortCircuit();
app.MapGet("/orders", () => "orders").RequireAuthorization().ShortCircuit();
app.MapShortCircuit(404, "favicon.ico");

await app.Send("GET /health", "GET /favicon.ico", "GET /orders X-User:asha");
```

```text
> GET /health
  before routing
< 200 healthy
> GET /favicon.ico
  before routing
< 404
> GET /orders X-User:asha
  before routing
< 500
```

**"What happened to the orders in the last request?"**

The endpoint asks for authorization and for the shortcut, and both together make no sense. The framework refuses with an exception, and the client gets 500. The same check exists for CORS.

**"So can nobody switch off a login by accident with it?"**

Unfortunately, they can. The check looks only at rules on the endpoint itself. Here, a fallback policy asks for a login everywhere, and no endpoint has a rule of its own:

```text
> GET /normal
< 401
> GET /short
< 200 orders
```

`/short` is marked with `.ShortCircuit()`, so it runs before authorization, and the fallback policy never gets its turn. There's no error and no warning. That's why I search for this call in a review, and test without a login which addresses answer.

**"Is it a good idea for a busy public endpoint?"**

Usually not. I'd lose the limiter, the request log if it stands behind routing, and CORS. The gain is tiny. It's for health checks and for noise.

## 5. Writing your own middleware

*Asked in 27 of the 64 sources*

There are three ways to write a station:

| | Lambda | Class by convention | `IMiddleware` |
| --- | --- | --- | --- |
| Looks like | `app.Use(async (context, next) => ...)` | A constructor with `RequestDelegate`, and `InvokeAsync(HttpContext, ...)` | A class that implements the interface |
| Created | – | Once, when the pipeline is built | By the container, for each request |
| Registered as a service | No | No | Yes, or it fails |
| Scoped services | `context.RequestServices` | As parameters of `InvokeAsync` | In the constructor |
| Arguments with `UseMiddleware` | – | Yes | No |

The second row decides most of the questions. The people on the driveway never go home: the class is created once and serves all requests at the same time.

```csharp
var builder = Try.Builder();
builder.Services.AddTransient<FromTheContainer>();
var app = builder.Build();

app.UseMiddleware<ByConvention>();
app.UseMiddleware<FromTheContainer>();
app.MapGet("/", () => "ok");

await app.Send("GET /", "GET /", "GET /");

class ByConvention
{
    readonly RequestDelegate next;
    public ByConvention(RequestDelegate next)
    {
        this.next = next;
        Console.WriteLine("  ByConvention created");
    }
    public Task InvokeAsync(HttpContext context) => next(context);
}

class FromTheContainer : IMiddleware
{
    public FromTheContainer() => Console.WriteLine("  FromTheContainer created");
    public Task InvokeAsync(HttpContext context, RequestDelegate next) =>
        next(context);
}
```

```text
  ByConvention created
> GET /
  FromTheContainer created
< 200 ok
> GET /
  FromTheContainer created
< 200 ok
> GET /
  FromTheContainer created
< 200 ok
```

That gives the class by convention two weak points. The first is its fields:

```csharp
var app = Try.Builder().Build();
app.UseMiddleware<AuditMiddleware>();
app.MapGet("/", async () => { await Task.Delay(600); return "ok"; });

class AuditMiddleware(RequestDelegate next)
{
    string? user;                                 // one field for all requests

    public async Task InvokeAsync(HttpContext context)
    {
        user = context.Request.Query["user"];
        await next(context);
        Console.WriteLine($"request of {context.Request.Query["user"]}, "
            + $"audit says {user}");
    }
}
```

**Predict.** Two customers send a request, the second one 300 milliseconds after the first. Both wait 600 milliseconds at the endpoint. What does the audit write?

```text
request of asha, audit says ravi
request of ravi, audit says ravi
```

Asha's action is now in the books under Ravi's name. No exception, no warning, and in a test with one user everything is fine. The value belongs in a local variable or in `context.Items`.

The second weak point is the constructor. It runs without a request, so everything in it comes from the root of the container:

```text
-- scoped service in the constructor, Development
  start fails: Cannot resolve scoped service 'ShopDb' from root provider.
-- scoped service in the constructor, Production
> GET /
< 200 ok
-- IMiddleware not registered, Development
> GET /
< 500 the first request fails
-- IMiddleware not registered, Production
> GET /
< 500 the first request fails
-- two Invoke methods, Development
  start fails: Multiple public 'Invoke' or 'InvokeAsync' methods are available.
-- two Invoke methods, Production
  start fails: Multiple public 'Invoke' or 'InvokeAsync' methods are available.
```

In Development, a scoped service in the constructor stops the start. In Production, this check is off by default. The application runs, and one `ShopDb` serves all requests until the next restart.

**Remember:** Middleware by convention is a singleton. Fields are shared by all requests, and scoped services belong in `InvokeAsync`.

### 13. How do you write custom middleware?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** For a real one, I write a class with a constructor that takes the `RequestDelegate` and singletons such as a logger, and a method `InvokeAsync` that takes the `HttpContext` and the scoped services. I add an extension method such as `UseRequestLog`, so that `Program.cs` reads well. In `InvokeAsync`, I work before or after `await next(context)`, keep everything about the request in local variables, and don't touch the headers after the response has started.

**"How does the framework call InvokeAsync, if there's no interface?"**

`UseMiddleware` looks for one public method called `Invoke` or `InvokeAsync` that returns a `Task` and takes the `HttpContext` first. If that's missing, or there are two, the start fails. For further parameters, it builds a small function once that fetches each service from `RequestServices` and then calls the method. So the search costs something only at the start.

**"How do you pass settings to it?"**

As `IOptions<T>` in the constructor if they are fixed, or `IOptionsMonitor<T>` if they may change while it runs. `IOptionsSnapshot<T>` is scoped, so it belongs in `InvokeAsync`. For a middleware that is used twice with different settings, I pass the values with `UseMiddleware<T>(arguments)`.

### 14. Why can't middleware take a scoped service in its constructor?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Because the constructor runs once, when the pipeline is built, and there's no request then. The service would come from the root and live as long as the application. For a `DbContext`, that means that all requests share one: errors under load, old data, growing memory. In Development, scope validation stops it at the start. In Production, it runs. So I take scoped services as parameters of `InvokeAsync`, which are fetched from the scope of the request.

**"Does it always show itself in Development?"**

If the service is registered as scoped, yes. If somebody made it transient to silence the message, nothing complains, and it's still one object for ever. I also switch on `ValidateScopes` in all environments, because then a mistake stops the release before a customer meets it.

**"When do you choose IMiddleware?"**

When I want the container to create it: with scoped services in the constructor, or because a strict type is easier to test and to find. The price is that it must be registered. If I forget that, the application starts, and *every request* fails with 500. It can't take arguments from `UseMiddleware`, and it's a little slower, which chapter 15 measures. For most middleware, I stay with the convention.

**"Is one object for each request also safe for its fields?"**

If it's registered as transient or scoped, yes. If somebody registers it as a singleton, we're back at the start.

### 15. A middleware calls next without await. What happens?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The outer code goes on while the inner code still works. The server thinks that the request is finished and sends an empty 200. Errors behind it are lost, because nobody looks at the task. And it gets worse: the inner code still holds an `HttpContext` that the server already uses for the next request.

This isn't theory. Here, the first endpoint returns salaries and the second one products. Both requests come over one connection, as they would from a proxy:

```csharp
var app = Try.Builder().Build();
app.Use((context, next) =>
{
    if (context.Request.Path != "/salaries") return next(context);
    _ = next(context);                            // the await is missing
    return Task.CompletedTask;
});
app.MapGet("/salaries", async () =>
{
    await Task.Delay(100);
    return "salaries: 90, 120";
});
app.MapGet("/products", async () =>
{
    await Task.Delay(300);
    return "helmet, lamp";
});
await app.Listen();
```

```text
GET /salaries is answered with:
  HTTP/1.1 200 OK
  Content-Length: 0
  Content-Type: text/plain; charset=utf-8
  Server: Kestrel
GET /products is answered with:
  HTTP/1.1 200 OK
  Content-Type: text/plain; charset=utf-8
  Server: Kestrel
  Transfer-Encoding: chunked
  11
  salaries: 90, 120
  c
  helmet, lamp
  0
```

The answer about the products contains the salaries. The request for `/salaries` was already answered, and 100 milliseconds later its endpoint wrote into the context, which by then belonged to somebody else.

**"Would the compiler have warned you?"**

Only sometimes. In an `async` method, a call without `await` gives the warning CS4014. Here the method isn't `async`, and `_ =` says "I know what I'm doing", so the compiler is silent. I treat this warning as an error in the build, and I search for `_ = next(` in reviews. If work should really go on after the answer, it goes to a queue with its own copy of the data, never with the `HttpContext`.

**"Is 'return next(context)' without async a mistake as well?"**

No, that's good. The task goes to the caller, who awaits it. It's the shortest form for a middleware that does nothing afterwards. But it must not stand inside `try` or `using`, because the block would end before the work does.

### 16. How does one middleware hand something to a later one?

**Say this:** For a quick value, there's `HttpContext.Items`, a dictionary for one request. For something that my code uses often, I prefer a small scoped service or a typed feature with `context.Features.Set<T>()`, because then the compiler checks the name and the type. I set it in one place, and the others only read it.

**"Why not put the tenant into a static AsyncLocal?"**

It works, and `IHttpContextAccessor` does the same inside. But the dependency is invisible. A method deep below suddenly needs a request, and in a background job it finds nothing. I'd use a scoped `CurrentTenant` that the middleware fills, and that a job can fill as well.

**"Can the later one also give something back?"**

Yes, through the same objects, and the earlier one reads it after `next`. That's how a request log gets the route or the user. One surprise: after an exception, the exception handler has [cleared the endpoint](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/Middleware/Diagnostics/src/ExceptionHandler/ExceptionHandlerMiddlewareImpl.cs). The log outside of it then finds the original one in `IExceptionHandlerFeature`.

## 6. When the response has started

*Asked in 16 of the 64 sources, together with short-circuiting*

The front wheels are on the street. From now on, nobody can paint the car.

An HTTP response sends the status and the headers first, and then the body. As soon as the first byte of the body goes out, the status and the headers have gone, too. ASP.NET Core calls this *started*, and `context.Response.HasStarted` shows it.

```csharp
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-On-Starting"] = "set in time";
        return Task.CompletedTask;
    });
    await next(context);
    Console.WriteLine($"  after next: started = {context.Response.HasStarted}");
    try
    {
        context.Response.Headers["X-Time"] = $"measured";
    }
    catch (InvalidOperationException e) { Console.WriteLine($"  {e.Message}"); }
});
app.MapGet("/orders", () => "orders");
app.MapDelete("/orders/7", () => Results.NoContent());

Try.Show = ["X-On-Starting", "X-Time"];
await app.Send("GET /orders", "DELETE /orders/7");
```

**Predict.** Both endpoints work. Which of the two answers has the header `X-Time`, which is set after `next`?

```text
> GET /orders
  after next: started = True
  Headers are read-only, response has already started.
< 200 orders [X-On-Starting: set in time]
> DELETE /orders/7
  after next: started = False
< 204  [X-On-Starting: set in time] [X-Time: measured]
```

Only the one *without* a body. The first endpoint wrote some text, so the response had started before control came back. That's why this fault is so common: the middleware worked in the test with an empty answer.

The way out is `OnStarting`. It registers a piece of code that runs at the last possible moment, just before the headers go out.

And what if something fails after this moment?

```csharp
app.Use(async (context, next) =>
{
    try { await next(context); }
    finally
    {
        Console.WriteLine($"  access log: status {context.Response.StatusCode}");
    }
});
app.UseExceptionHandler(errors => errors.Run(context =>
    context.Response.WriteAsync("sorry, something failed")));

app.MapGet("/early", string () =>
    throw new TimeoutException("the database is away"));
app.MapGet("/report", async (HttpResponse response) =>
{
    await response.WriteAsync("line 1\n");
    await response.Body.FlushAsync();
    throw new TimeoutException("the database is away");
});

await app.Send("GET /early", "GET /report");
```

```text
> GET /early
  access log: status 500
< 500 sorry, something failed
> GET /report
  access log: status 200
< the connection broke before the answer was complete
```

The access log says 200, and that is even true: 200 was sent. But the client got half a report. The exception handler was in the right place and could do nothing. It passes the exception on, and the server breaks the connection. That is right: a broken connection is the only way left to say "this isn't complete".

**Remember:** After the first byte, status and headers are fixed. Set headers before `next` or in `OnStarting`, and expect that an error after the start can only break the connection.

### 17. You get "Headers are read-only, response has already started". What is wrong?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Somebody sets a header or the status after the first part of the body has been sent. Mostly, it's a middleware that works after `next`, or an error handler that writes a second answer. If it's a header, I move it before `next` or into `Response.OnStarting`. If it's an error, I check `HasStarted` first, and if it's true, I log and let the exception pass. Swallowing it would make a broken answer look complete.

**"Why can't the framework simply wait before sending?"**

It could, by keeping the whole answer in memory, and some middleware does exactly that. Then a download of 2 GB needs 2 GB, and the user sees nothing until the end. Sending early is the right default, and the price is that the start can't be taken back.

**"In which order do several OnStarting callbacks run?"**

The last one registered runs first, as with a stack. Behind it is the same idea as with the pipeline: the outer one has the last word. The callback must be quick and must not write to the body.

**"What is OnCompleted for?"**

It runs after the response has been sent, for example to clean something up. It isn't a place for work that must not get lost. The client may have what it wants, but the request is still alive, and if the process stops, the work is gone.

### 18. The access log says 200, but customers report broken downloads. How is that possible?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The status is sent with the first byte, so it only says that the answer *began* well. If the database fails in the middle of a stream, the log still shows 200, and the client sees a broken connection. I look for exceptions with the same trace ID, and for the message that the response had already started. I also compare the number of bytes. For the future, the request log needs a field of its own for "not completed".

**"How do you design a large export so that this hurts less?"**

I separate making from delivering. A job creates the file, checks it and puts it into a store such as S3, and the client gets a link. Then an error happens before the first byte, and a retry is easy. If it must be a stream, I send the number of rows or a checksum at the end, so that the receiver can detect a cut.

**"The middleware has a try and catch and writes a friendly JSON error. Why is that worse than nothing here?"**

Because the JSON lands *behind* half a report, still with status 200, and the connection ends normally. A program that reads the file now believes that it's complete. The exception must go on, so that the server cuts the connection.

## 7. Reading and changing bodies

*Asked in 5 of the 64 sources*

A car carries a box with parts. If a helper on the driveway opens the box and takes the parts out, the bay gets an empty box.

The body of a request is a stream from the network. It can be read once. A middleware that logs the body takes it away from the endpoint, unless it puts it back:

```csharp
await Run("only read", context => { }, context => { });
await Run("buffering, but no rewind",
    context => context.Request.EnableBuffering(), context => { });
await Run("buffering and rewind",
    context => context.Request.EnableBuffering(),
    context => context.Request.Body.Position = 0);

static async Task Run(string title,
    Action<HttpContext> before, Action<HttpContext> after)
{
    Console.WriteLine($"-- {title}");
    var app = Try.Builder().Build();
    app.Use(async (context, next) =>
    {
        before(context);
        using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
        var text = await reader.ReadToEndAsync();
        Console.WriteLine($"  middleware read {text.Length} characters");
        after(context);
        await next(context);
    });
    app.MapPost("/orders", (Order order) => $"order {order.Id}");
    await app.Send("""POST /orders {"id":7}""");
}
```

```text
-- only read
> POST /orders {"id":7}
  middleware read 8 characters
< 400
-- buffering, but no rewind
> POST /orders {"id":7}
  middleware read 8 characters
< 400
-- buffering and rewind
> POST /orders {"id":7}
  middleware read 8 characters
< 200 order 7
```

`EnableBuffering` keeps a copy while the body is read, in memory at first and [above about 30 KB in a temporary file](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/Http/Http/src/Extensions/HttpRequestRewindExtensions.cs). But the reading position stays at the end. Without `Position = 0`, the endpoint still finds nothing. `leaveOpen: true` keeps the reader from closing the stream when it's disposed.

The response is the opposite case. Nobody can read `Response.Body`, because it only leads outwards. So a middleware that wants to log or change the answer puts a `MemoryStream` in its place:

```csharp
app.Use(async (context, next) =>
{
    var original = context.Response.Body;
    using var copy = new MemoryStream();
    context.Response.Body = copy;
    try
    {
        await next(context);
        // ... log the text in copy ...
        copy.Position = 0;
        await copy.CopyToAsync(original);
    }
    finally { context.Response.Body = original; }
});
```

It works in every small test. The price shows with a larger answer. In this test, the endpoint sends 10 MB in ten parts, within one second:

```text
capture False: first byte after    3 ms
capture True : first byte after 1013 ms
```

The client waits for the first byte until the last one is ready. A stream has become a parcel. And each of these requests holds its whole answer in memory. With server-sent events, which never end, the client would get nothing at all.

**Remember:** A request body can be read once, and a captured response is no longer a stream.

### 19. You must log request and response bodies for all endpoints. How do you do it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** First, I ask what it's for, because bodies contain passwords, tokens and personal data, and logs live long and are read by many. If it's for finding faults, the route, status, duration and trace ID are usually enough. If bodies are really needed, I log them only for chosen endpoints, up to a fixed size, only for JSON or text, and with sensitive fields removed. Technically, I'd use the built-in [HTTP logging](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-logging/), which has limits for the size and can be set for each endpoint.

**"Legal says: 'We need every change, with old and new values.' Is a body log the answer?"**

No. That's an audit, and it belongs to the business action. The body says what was *asked*, not what was changed. And a log may lose entries. I'd write the audit entry in the same database transaction as the change, for example from the EF Core change tracker.

**"The middleware reads the body with reader.ReadToEnd(). What happens?"**

An exception. Kestrel doesn't allow synchronous reading of the body [by default](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/3/allowsynchronousio-disabled), because it would block a thread while the client sends slowly. The right way is `ReadToEndAsync`.

**"A client sends 5 GB. Who protects you?"**

Kestrel limits a body to [about 28.6 MB](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/options#maximum-request-body-size) by default and answers 413 when more is read. For an upload endpoint, I raise the limit there and nowhere else. A body log with `EnableBuffering` would write each upload to the disk of the server, so I leave these endpoints out.

### 20. After adding an audit middleware, memory rises and the first byte comes late. What do you suspect?

**Say this:** That it captures the response body. It replaces `Response.Body` with a memory stream, so every answer is kept whole before it goes out. I check it with a large download: if the first byte comes only when everything is ready, that's it. The fix is to stop capturing. The audit gets what it needs from the endpoint, or the middleware captures only small JSON answers of marked endpoints.

**"Why does the memory not go down again at once?"**

Large byte arrays live in the large object heap, which is cleaned only together with the oldest generation. And a `MemoryStream` that grows copies itself into an array of twice the size again and again. If capturing is really necessary, a pooled buffer with a fixed limit is much cheaper.

**"Some logged bodies are only strange characters. Why?"**

They are compressed. Response compression stands behind the capture, so the capture sees the packed bytes. Seen from the client, the capture must stand *inside* the compression, which means it must be registered after it.

## 8. Errors

*Asked in 37 of the 64 sources*

When something breaks in a bay, the customer shouldn't stand in front of smoke. There's one person at the gate who takes over, says something helpful, and notes what happened.

That person is `UseExceptionHandler`. The pieces around it have different jobs:

| Piece | Its job |
| --- | --- |
| `UseExceptionHandler` | Catches exceptions from everything behind it |
| `IExceptionHandler` | My code that knows one kind of exception. Several are asked in the order of registration |
| `AddProblemDetails` | Writes the answer in [the standard error format](https://www.rfc-editor.org/rfc/rfc9457), called problem details |
| `UseStatusCodePages` | Gives a body to errors *without* an exception, such as a 404 |
| Developer exception page | Shows the details, only in Development |

```csharp
var builder = Try.Builder();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<OutOfStockHandler>();
var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapPost("/orders", IResult () => throw new OutOfStockException("helmet"));
app.MapGet("/orders", IResult () =>
    throw new TimeoutException("server db-07 is away"));

await app.Send("POST /orders", "GET /orders", "GET /nothing");
```

```csharp
class OutOfStockHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken stop)
    {
        if (exception is not OutOfStockException e) return false;   // not mine

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problems.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails =
            {
                Title = "Out of stock",
                Detail = $"There is no {e.Product} left."
            }
        });
    }
}
```

**Predict.** The second endpoint fails with the message "server db-07 is away". Does the client read this name?

```text
> POST /orders
< 409 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.10",
      "title":"Out of stock","status":409,"detail":"There is no helmet left.",
      "traceId":"0HNR2JKMB23AB:00000001"}
> GET /orders
< 500 {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1",
      "title":"An error occurred while processing your request.","status":500,
      "traceId":"0HNR2JKMB23AB:00000002"}
> GET /nothing
< 404 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5",
      "title":"Not Found","status":404,"traceId":"0HNR2JKMB23AB:00000003"}
```

The handler knows its exception and answers 409. For the other one, it returns `false`, and the default answer is a 500 *without* the message. The `traceId` connects the answer with the log, so the support team can find the details, and the client doesn't see them. Here it's only Kestrel's number for the request, because the examples run without logging. In a normal application, it contains the trace ID from chapter 12, between a version number and the ID of the single step. .NET 11 gives the title "Internal Server Error" instead, so clients shouldn't compare this text.

The handler is a singleton. A `DbContext` in its constructor is the same mistake as in middleware.

**Remember:** One place turns exceptions into answers. The client gets a trace ID, and the log gets the truth.

### 21. How do you handle exceptions in one place?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `UseExceptionHandler` stands at the front, with `AddProblemDetails` for one error format. If the endpoint itself sees that an order is missing, it returns 404, without an exception. If the case comes up deep inside, as when the stock runs out while saving, the code there throws, and an `IExceptionHandler` turns this kind into a 409. What nobody knows becomes a 500 without details, with a trace ID. It's logged once, there. In the endpoints, I catch only what I can really solve on the spot.

**"Why not your own middleware with try and catch?"**

It takes ten lines, and most versions forget something. The built-in one checks whether the response has started, clears headers that were already set, prevents the error answer from being cached, treats a client that has gone away separately, keeps the original exception if the handler itself fails, and counts errors as a metric. I write one myself only if I need something that it can't do.

**"When would you use an exception, and when a return value?"**

My rule is the distance. If the direct caller can do something with it, it's a return value: not found, wrong input. If the case would have to be passed up through several layers that can't do anything about it, it's an exception with a name, as with `OutOfStockException` above. An exception costs more time, and it can jump over code that somebody has to know about. Teams differ here, so what matters most is one common rule.

**"What if your handler throws an exception itself?"**

```csharp
class SaysTrueOnly : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception e, CancellationToken stop) =>
        ValueTask.FromResult(true);
}
class FailsItself : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception e, CancellationToken stop) =>
        throw new FormatException("a bug in the handler");
}
```

```text
> GET /
  SaysTrueOnly: no exception left
< 500
> GET /
  FailsItself: TimeoutException
< 500
```

The original exception wins and goes on. The client gets an empty 500 from the server. The first case shows another trap: a handler that returns `true` without writing anything. The error counts as handled, the client gets an empty 500, and from .NET 10, nothing is logged either.

### 22. You update to .NET 10, and the error dashboard goes quiet. Has the software become better?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Probably not. In .NET 8 and 9, the exception middleware logged every exception, including those that an `IExceptionHandler` had handled. [From .NET 10](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling), it's silent if a handler returned `true`. If one of our handlers answers everything and doesn't log, the errors are now invisible. I check the rate of 500 answers in the metrics, which still counts them, and then log in the handler, or set a `SuppressDiagnosticsCallback` that returns `false`.

```csharp
await Run("default", new ExceptionHandlerOptions());
await Run("SuppressDiagnosticsCallback returns false",
    new ExceptionHandlerOptions { SuppressDiagnosticsCallback = _ => false });

class HandlesEverything : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken stop)
    {
        await context.Response.WriteAsync("sorry", stop);
        return true;
    }
}
```

```text
-- default
> GET /
< 500 sorry
-- SuppressDiagnosticsCallback returns false
> GET /
  log: Error, TimeoutException
< 500 sorry
```

**"Why did they change it?"**

Because of duplicates. A handler that treats "out of stock" as a normal case doesn't want an error entry for it, and it could only be switched off for all exceptions together. The new default fits handlers for special cases. It's dangerous for one handler that catches everything.

**"How would you have noticed it before production?"**

With a test that causes an unknown exception and checks two things: the answer has no details, and an error entry was written. And with an alert on the *rate of 5xx answers* instead of the number of log entries. A dashboard that depends on log lines can always go quiet for the wrong reason.

### 23. Your error page saves a row in the database. Suddenly, half an order is saved, too. How?

**Say this:** The error handler runs in the same scope as the failed request. So it gets the same `DbContext`, and that still holds the changes the endpoint had added before it failed. The `SaveChanges` for the error row saves everything. The option `CreateScopeForErrors` gives the handler a scope of its own.

```csharp
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    CreateScopeForErrors = newScope,
    ExceptionHandler = async context =>
    {
        var db = context.RequestServices.GetRequiredService<ShopDb>();
        db.Add("a row for the error table");
        db.SaveChanges();
        await context.Response.WriteAsync("sorry");
    }
});
app.MapPost("/orders", string (ShopDb db) =>
{
    db.Add("half an order");
    throw new InvalidOperationException("the payment was refused");
});
```

```text
-- CreateScopeForErrors = False
> POST /orders
  saved: half an order + a row for the error table
< 500 sorry
-- CreateScopeForErrors = True
> POST /orders
  saved: a row for the error table
< 500 sorry
```

`ShopDb` is a small class here that behaves like a `DbContext`: it collects changes and saves them all together.

**"Does that also help an IExceptionHandler?"**

Only halfway. The handler itself is a singleton, so it must not take the context in its constructor. If it fetches it from `context.RequestServices`, it gets the new scope with this option and the old one without it.

**"Should an error handler write to the database at all?"**

I avoid it. Often the database is the reason for the error, and then the handler fails, too. The log goes out through its own channel. If the business needs a record of failed orders, that's a function of the order process and not of the error page.

### 24. The client gets a 405 instead of your error page. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** With a path such as `UseExceptionHandler("/error")`, the pipeline behind the handler runs a second time with that path and with the *original method*. If a POST fails and the error endpoint only accepts GET, routing answers 405. The endpoint must accept all methods, so I use `Map` instead of `MapGet`.

```csharp
await Run("MapGet(\"/error\")", app => app.MapGet("/error", () => "sorry"));
await Run("Map(\"/error\")", app => app.Map("/error", () => "sorry"));

static async Task Run(string title, Action<WebApplication> errorPage)
{
    Console.WriteLine($"-- {title}");
    var app = Try.Builder().Build();
    var counted = 0;
    app.UseExceptionHandler("/error");
    app.Use((context, next) =>
    {
        Console.WriteLine($"  request {++counted}: "
            + $"{context.Request.Method} {context.Request.Path}");
        return next(context);
    });
    app.MapPost("/orders", string () => throw new TimeoutException());
    errorPage(app);
    await app.Send("POST /orders");
}
```

```text
-- MapGet("/error")
> POST /orders
  request 1: POST /orders
  request 2: POST /error
< 405
-- Map("/error")
> POST /orders
  request 1: POST /orders
  request 2: POST /error
< 500 sorry
```

**"What else follows from the second run?"**

Every middleware behind the handler runs twice for a failed request. A counter counts two, and a rate limiter takes two permits. Code that puts something into `Items` with `Add` fails, because it's there already. So what counts requests stands outside of the handler, or I use a handler without a path, which doesn't run the pipeline again.

### 25. Your middleware sets a header with the correlation ID. On error answers, it's missing. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The exception handler clears the response before it writes the error, and with it all headers that were set before. That's right in general, since a `Content-Length` or a caching header of the failed answer would be wrong. My header must be set in `Response.OnStarting`, which runs after the clearing. That works as long as the handler writes the answer. If nobody handles the exception, Kestrel sends an empty 500 without any of these headers.

```csharp
var app = Try.Builder().Build();
app.UseExceptionHandler(errors => errors.Run(context =>
    context.Response.WriteAsync("sorry")));

app.Use((context, next) =>
{
    context.Response.Headers["X-Request-Id"] = "42";
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Request-Id-Late"] = "42";
        return Task.CompletedTask;
    });
    return next(context);
});
```

```text
> GET /orders
< 200 orders [X-Request-Id: 42] [X-Request-Id-Late: 42]
> GET /broken
< 500 sorry [X-Request-Id-Late: 42]
```

**"Do the CORS headers disappear as well?"**

No. The CORS middleware [sets them in OnStarting](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/Middleware/CORS/src/Infrastructure/CorsMiddleware.cs), for exactly this reason. If they are missing on a 500, I look for one of three causes: the exception came from a step in front of CORS, nobody handled it and Kestrel answered by itself, or the origin isn't allowed.

**"The most important answer for the ID is the error. Would you have found this without a real error?"**

Only if a test asks for it. That's why each piece of cross-cutting code gets the same four tests: a success, a refused request, an exception, and a client that leaves.

### 26. A client closes the browser while your endpoint works. What do you see?

```csharp
app.Use(async (context, next) =>
{
    await next(context);
    var status = context.Response.StatusCode;
    Console.WriteLine($"  {context.Request.Path}: status {status}");
});
app.UseExceptionHandler();
app.MapGet("/slow", async (CancellationToken stop) =>
{
    await Task.Delay(5000, stop);
    return "done";
});
```

```text
  /slow: status 499
exceptions that reached a handler: 0
```

**Say this:** `HttpContext.RequestAborted` is cancelled. If my code passes the token on, the database call stops with an `OperationCanceledException`. The exception middleware recognizes this case: it isn't an error, no handler is asked, and the status for the log becomes 499. If I ignore the token, the work runs to the end for nobody.

**"Your dashboard shows many 499s. Is that harmless?"**

Single ones are. Many mean that clients give up, so something is too slow, or the timeout of a proxy is shorter than our work. I look at the duration of these requests. If they all end at 30 seconds, it's a timeout somewhere in front of me.

**"Would you cancel a payment when the client leaves?"**

No. From the first step that can't be taken back, I no longer use the token of the request. Otherwise, the money is taken and the order isn't saved. Reading may be cancelled, but writing finishes, with a time limit of its own. The server can still crash at this moment, so the step must also be safe to repeat.

**"At every release, a few customers get a 502. Why, and what do you change?"**

The old instance stops while requests are still running, or the load balancer sends new ones to it for a moment longer. When the platform sends its stop signal, the application takes no new connections and waits for running requests, [30 seconds by default](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host#host-shutdown-in-web-server-scenarios). So first the health check "ready" must turn red, then a short pause until the balancer has noticed, and only then the stop. And the platform must wait longer than the application, or it kills it halfway.

## 9. MVC filters

*Asked in 16 of the 64 sources*

On the driveway, everybody sees only the car from outside. The helpers in the bay see more: which work was ordered, which parts lie on the bench, and what the result looks like before it's packed. These helpers are **filters**. They belong to MVC, so they run for controllers and Razor Pages, inside the endpoint.

There are five kinds, and each has its place:

| Filter | Runs | Typical use |
| --- | --- | --- |
| Authorization | First | Rules that need MVC. Mostly, a policy is better |
| Resource | Around everything after it, before model binding | Serving from a cache, switching off form binding for uploads |
| Action | Directly around the method, after model binding | Working with arguments and the result |
| Exception | If the action or an action filter throws | Other error answers for a few controllers |
| Result | Around writing the result | Changing the answer or its headers |

This program has one class that is four filters at once. It's registered globally, at the controller and at the action. To keep the output short, only the action filter reports from all three places:

```csharp
var builder = Try.Builder();
builder.Services.AddControllers(options =>
    options.Filters.Add(new Steps("global")));
var app = builder.Build();
app.Use(async (context, next) =>
{
    Console.WriteLine("middleware in");
    await next(context);
    Console.WriteLine("middleware out");
});
app.MapControllers();
await app.Send("GET /orders/7");

[ApiController, Route("orders"), Steps("controller")]
public class OrdersController : ControllerBase
{
    [HttpGet("{id:int}"), Steps("action")]
    public IActionResult Get(int id)
    {
        Console.WriteLine($"        action: order {id}");
        return Ok("order 7");
    }
}
```

```text
> GET /orders/7
middleware in
  authorization filter
  resource filter in
      action filter in, global, id = 7
      action filter in, controller, id = 7
      action filter in, action, id = 7
        action: order 7
      action filter out, action
      action filter out, controller
      action filter out, global
    result filter in, started = False
    result filter out, started = True
  resource filter out
middleware out
< 200 order 7
```

Two things are worth a second look. The scopes lie around each other like the skins of an onion: global, controller, action, and back. And `started` is still false when the result filter begins. The action has returned an *object*, and nobody has written it yet. That is what a filter can do and a middleware can't: change the result before it becomes bytes.

![Middleware around the endpoint, and inside it the five kinds of filters around the action](images/filter-rings.svg)

*The driveway is outside. Inside the bay, each filter surrounds what comes after it.*

**Remember:** Filters run inside the endpoint, after routing and authorization. They know arguments and results, and middleware knows only the HTTP message.

### 27. Which kinds of filters are there, and in which order do they run?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Authorization filters come first. Then resource filters, which surround everything else and run before model binding. Then the model is bound, and action filters run directly around the method. Exception filters catch what goes wrong in this inner part. Result filters surround the writing of the result. Within one kind, global filters are outermost, then those of the controller, then those of the action. On the way back, it's the reverse.

**"How do you change the order within one kind?"**

With the property `Order`. It counts before the scope, and a lower number runs earlier on the way in. I use it rarely. If two filters depend on each other's order, they're often one task in two classes.

**"What happens when a filter sets the Result?"**

```csharp
[Outer, Inner, Always]
public class DemoController : ControllerBase
{
    [HttpGet("/by/{who}")]
    public string Get(string who)
    {
        Console.WriteLine("  action method");
        return "from the action";
    }
}
```

`Outer` is a resource filter. `Inner` is an action and result filter in one class. `Always` is an `IAlwaysRunResultFilter`. The path says who stops the request:

```text
> GET /by/resource
  always-run result filter
< 200 stopped by the resource filter
> GET /by/action
  action filter in
  normal result filter
  always-run result filter
< 200 stopped by the action filter
> GET /by/nobody
  action filter in
  action method
  action filter out
  normal result filter
  always-run result filter
< 200 from the action
```

On the way in, that means "stop here". If an action filter does it, the action doesn't run, but the result filters do. If a resource filter or an authorization filter does it, the normal result filters are skipped as well. Only an `IAlwaysRunResultFilter` still runs. That matters for a filter that adds something to every answer.

**"And why did 'action filter out' not appear for the filter that stopped?"**

Because its own second half belongs to a step it never took. The filters around it do get their second half, with `Canceled` set to true.

### 28. How does a filter get its services?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** An attribute can't have services in its constructor, because its arguments must be constants. So I use `[ServiceFilter<T>]`, which takes the filter from the container, or `[TypeFilter<T>]`, which creates it and fetches only its dependencies. For global filters, `options.Filters.Add<T>()` does the same. A simple attribute can also ask `context.HttpContext.RequestServices`, but that hides what it needs.

```csharp
public class DemoController : ControllerBase
{
    [HttpGet("/plain"), Plain] public string A() => "ok";
    [HttpGet("/service"), ServiceFilter<FromContainer>] public string B() => "ok";
    [HttpGet("/type"), TypeFilter<NotRegistered>] public string C() => "ok";
}
```

```text
  Plain created
  Plain created
> GET /plain
< 200 ok
> GET /plain
< 200 ok
> GET /service
  FromContainer created
< 200 ok
> GET /service
  FromContainer created
< 200 ok
> GET /type
  NotRegistered created
< 200 ok
> GET /type
  NotRegistered created
< 200 ok
```

**"'Plain' was created only at the beginning. What follows from that?"**

(It appears twice, because the attributes are read twice at the start.) A normal attribute is created once for each place where it stands and is then used for all requests. So it's a singleton in practice, like middleware. A stopwatch in a field, started in `OnActionExecuting` and read in `OnActionExecuted`, measures nonsense as soon as two requests run together. The asynchronous form solves it, because a local variable is enough: I start it before `await next()` and read it afterwards.

**"What does IsReusable do?"**

Both attributes are factories: they implement `IFilterFactory` and make the real filter. `IsReusable` allows MVC to keep this filter instead of making it for each request. That's only right if the filter has no state and all its services are singletons. With a scoped service inside, it's a captive dependency again.

### 29. Which exceptions does an exception filter not catch?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Everything outside the inner part of MVC. It sees exceptions from creating the controller, model binding, action filters and the action. It doesn't see those from middleware and routing, from resource filters, from result filters or from writing the result. So I use the exception middleware as the general net, and a filter only when some controllers need another error format.

```csharp
public class PlacesController : ControllerBase
{
    [HttpGet("/action")] public string InAction() => throw new Exception();
    [HttpGet("/filter/action"), Fail("action")] public string A() => "ok";
    [HttpGet("/filter/resource"), Fail("resource")] public string B() => "ok";
    [HttpGet("/filter/result"), Fail("result")] public string C() => "ok";
    [HttpGet("/writing")] public Bad D() => new();
}

public class Bad
{
    public string Name => throw new Exception("while writing the JSON");
}
```

```text
> GET /action
< 500 caught by the exception filter
> GET /filter/action
< 500 caught by the exception filter
> GET /filter/resource
< 500 caught by the middleware
> GET /filter/result
< 500 caught by the middleware
> GET /writing
< 500 caught by the middleware
> GET /middleware
< 500 caught by the middleware
```

**"The fifth case is interesting. Why does it reach the middleware?"**

The action returned an object, and everything looked fine. The exception came while the object was turned into JSON, from a property. At that time, the exception filters were already done. This happens with lazy loading: the serializer touches a navigation property, and the database is asked while the answer is written. If part of the JSON had already been sent, not even the middleware could help.

**"Then why do exception filters exist at all?"**

They know the action and the model state. An old API that must keep its own error format, next to a new one with problem details, is a good case. For new code, I'd first try an `IExceptionHandler`, which can read the metadata of the failed endpoint, too.

### 30. Your own validation filter never runs. Why?

```csharp
[ApiController, Route("orders")]
public class OrdersController : ControllerBase
{
    [HttpPost, OwnValidation]
    public string Post(NewOrder order) => "saved";
}

public class OwnValidation : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("  my validation filter runs");
        if (!context.ModelState.IsValid)
            context.Result = new BadRequestObjectResult("my own error format");
    }
}
```

```text
-- SuppressModelStateInvalidFilter = False
> POST /orders {"product":"helmet","quantity":0}
< 400 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1",
      "title":"One or more validation errors occurred.","status":400,
      "errors":{"Quantity":["The field Quantity must be between 1 and 10."]},
      "traceId":"0HNR2JKN1O4G3:00000001"}
-- SuppressModelStateInvalidFilter = True
> POST /orders {"product":"helmet","quantity":0}
  my validation filter runs
< 400 my own error format
```

**Say this:** Because of `[ApiController]`. It adds a filter of its own that answers an invalid model with 400, and with its order of -2000, it runs before mine. If I only want another format, I change `InvalidModelStateResponseFactory` and keep the filter. If I want to do it all myself, I switch it off with `SuppressModelStateInvalidFilter`.

**"Where does validation belong in general?"**

The form of the input, such as required fields and ranges, belongs at the border: the attribute or a filter, before my code runs. Rules that need data, such as "is it still in stock", belong in the business code.

### 31. What is the difference between IActionFilter and IAsyncActionFilter?

**Say this:** The first has two methods, one before and one after the action. The second has one method with `next`, like middleware. I use the asynchronous one as soon as I await something or need a value from before in the part after. A class should implement only one of the two. If it has both, [only the asynchronous one is called](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters#implementation).

**"Can an action filter turn an exception into a success?"**

Yes, in the second half: it sets `ExceptionHandled` and a `Result`. But the change in the database may be half done, and the client reads that all is well.

## 10. Endpoint filters

*Asked in 10 of the 64 sources*

Minimal APIs don't use MVC, so they have no MVC filters. They have one kind of their own, the **endpoint filter**. It gets the arguments of the handler and its result, and it's written like middleware:

```csharp
var orders = app.MapGroup("/orders").RequireAuthorization()
    .AddEndpointFilter(async (call, next) =>
    {
        Console.WriteLine("  group filter in");
        var result = await next(call);
        Console.WriteLine($"  group filter out, "
            + $"result is {result?.GetType().Name}, "
            + $"started = {call.HttpContext.Response.HasStarted}");
        return result;
    });

orders.MapPost("/", (NewOrder order) =>
{
    Console.WriteLine("  handler");
    return TypedResults.Ok($"saved {order.Quantity}");
})
.AddEndpointFilter(async (call, next) =>
{
    var order = call.GetArgument<NewOrder>(0);
    Console.WriteLine($"  endpoint filter in, quantity {order.Quantity}");
    return order.Quantity is < 1 or > 10
        ? TypedResults.Problem("Between 1 and 10, please.", statusCode: 400)
        : await next(call);
});
```

```text
> POST /orders X-User:asha {"quantity":2}
  group filter in
  endpoint filter in, quantity 2
  handler
  group filter out, result is Ok`1, started = False
< 200 "saved 2"
> POST /orders X-User:asha {"quantity":0}
  group filter in
  endpoint filter in, quantity 0
  group filter out, result is ProblemHttpResult, started = False
< 400 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1",
      "title":"Bad Request","status":400,"detail":"Between 1 and 10, please."}
> POST /orders {"quantity":0}
< 401
```

The filter of the group is outside, the one of the endpoint inside. The result comes back as an object, and the response hasn't started, so a filter can still replace it. The third request shows where filters stand in the whole pipeline: without a login, no filter runs at all, because authorization stands in front of the endpoint.

**Remember:** An endpoint filter is a small middleware for one endpoint or one group, with typed arguments and a result.

### 32. How does an endpoint filter differ from an action filter?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The endpoint filter belongs to minimal APIs, the action filter to MVC. An endpoint filter is one simple form around the handler, comparable to an action filter and a result filter in one. There aren't five kinds, and there are no scopes and no `Order`. The place in the code decides: outer group, inner group, endpoint, and in each of them the order of the calls. Both run after routing, authentication and authorization.

**"When does an endpoint filter run if the input can't be bound?"**

```text
> GET /plain/x
< 400
> GET /orders/7
  filter runs, status 200
< 200 order 7
> GET /orders/x
  filter runs, status 400
< 400 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1",
      "title":"Bad Request","status":400,
      "detail":"The number of the order can't be read."}
> POST /orders {"quantity":"many"}
< 400
```

In my test on .NET 10 and 11, the filter ran when the *route value* couldn't be read. The status was already 400, the handler was skipped, and the filter could give the answer a body. When the *JSON* was unreadable, it didn't run. The documentation [describes the same difference](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/min-api-filters). So a filter mustn't assume that its arguments are filled, and it isn't a reliable place for one error format. In Development, such errors are thrown as exceptions by default, so the behaviour there is different.

**"GetArgument&lt;T>(0) depends on the position. Isn't that fragile?"**

Yes. If somebody adds a parameter in front, the cast fails while the application runs. For a filter that is used in many places, I search `context.Arguments` for the type, or I use a filter factory. The factory looks at the signature of the handler once at the start and returns a filter that knows its position, or no filter at all.

**"Do you still write validation filters yourself?"**

Rarely. From .NET 10, minimal APIs have [built-in validation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis#validation-support-in-minimal-apis) with `AddValidation()`, which checks the usual attributes and answers with problem details. My own filter remains for rules that attributes can't express.

## 11. Middleware, filter or something else?

*Asked in 26 of the 64 sources*

You now know all the places. The question in an interview is seldom "what is a filter?" It's "where do you put it, and why there?"

![Decision path: what must the code know, and for whom does it apply](images/where-to-put-it.svg)

*Start with what the code must know. That usually leaves one place.*

| Task | Place | Why |
| --- | --- | --- |
| A trace ID for every answer | Middleware | It must also cover 404 and errors |
| Errors into one format | Exception middleware with handlers | Only it sees everything |
| A login for some endpoints | Policy with `RequireAuthorization` | The mechanism exists, and it fails closed |
| "May this customer see *this* order?" | In the handler, with the order loaded | Before that, nobody knows whose order it is |
| Checking input for one group | Endpoint filter, or validation of the framework | It needs the bound arguments |
| An idempotency key | Filter with a store, or in the business code | It must know the result, and save it together with the change |
| Caching a public list | Output cache | It keys by route and query, and it handles many equal requests at once |
| A log entry for every change of a price | Business code | It must also happen when a job changes the price |
| Repeating a failed call to another service | `HttpClient` handler | It belongs to the outgoing call |

**Remember:** Middleware for HTTP and all requests, filters for arguments and results, business code for business rules.

### 33. When do you use middleware, and when a filter?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I ask two things. What must the code know? If the HTTP message is enough, it's middleware. If it needs the bound arguments or the result object, it's a filter. And for whom does it apply? Middleware sees every request, including those that match no endpoint. A filter runs only for the endpoints it's attached to. So trace IDs, errors and compression are middleware, and validating a request object or changing a result is a filter.

**"You need to know which endpoint runs, but not its arguments. Does it have to be a filter?"**

No. After routing, middleware can read the endpoint and its metadata. That's how authorization works. The advantage over a filter is that it works in the same way for controllers, minimal APIs and gRPC. It's my choice for a rule of the whole company.

**"A colleague puts the permission check into an action filter. What do you say?"**

I'd ask what happens to the endpoints that aren't controllers: a minimal API, a SignalR hub, a file. They have no such filter. And if somebody forgets the attribute, the endpoint is open. A policy covers all of them, and a fallback policy covers the forgotten one. A filter for permissions also makes it hard to answer "who may do what?" from one place.

**"And if the rule needs the data, such as 'only the owner'?"**

Then it can't stand in front. I load the order and ask `IAuthorizationService` with the order as the resource, in the handler. For lists, the filter belongs in the query: `WHERE CustomerId = ...`. Somebody who asks for somebody else's order gets a 404 from me, so that they don't learn that it exists.

### 34. Where would you put logging, validation and transactions, if a MediatR behaviour or a decorator could do it, too?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** At the level where the task belongs. The request log is about HTTP, so it's middleware. A transaction is about a use case, so it's around the handler of the use case, as a decorator or a pipeline behaviour, because a message from a queue needs the same transaction and has no HTTP pipeline. If the application has only HTTP and a few endpoints, a filter is enough, and I save a layer.

**"Why not one transaction for each request, in a middleware?"**

It looks tidy, and it's expensive. The transaction starts before the login check and ends after the answer has been written, so locks are held while a slow client reads. If the commit fails, the client has already seen a 200. And a request that only reads doesn't need it. The transaction should be short and end before the answer begins.

**"How do you keep such rules from being spread over five mechanisms?"**

By writing down one page: what goes where, with one example each, such as the table above. And with a template that has the common parts already in it. In a review, the question is then "why not at the usual place?" and not a discussion of taste.

### 35. How do you make a write endpoint idempotent in the pipeline?

**Say this:** The client sends a key with the request, and the same key sent twice must have one effect. A filter can read the key, look for a stored answer and return it. But the key and the change must be saved in *one* transaction. If the filter saves the key after the handler, a crash in between leaves the change without its key, and the repeat does it again. So the filter handles the HTTP part, and the saving belongs in the transaction of the business code.

**"Two requests with the same key arrive at the same moment. What now?"**

Both find nothing. Only a unique index on the key decides. The second one gets an error for the duplicate and answers with the result of the first or with 409, "already in progress". A check without the index is only a hope.

## 12. Seeing what happens

*Asked in 19 of the 64 sources*

A car went through six workshops, and something was wrong at the end. If each workshop writes its own number on its papers, nobody can put the story together. So the car gets **one number at the first gate**, and everybody writes it down.

Many teams write a middleware for this, with a header such as `X-Correlation-Id`. For the way between services, .NET has it built in. The W3C standard [Trace Context](https://www.w3.org/TR/trace-context/) defines the header `traceparent`, ASP.NET Core reads it, and `HttpClient` passes it on:

```csharp
var stock = Try.Builder().Build();                // the second service
stock.MapGet("/stock", () =>
    Console.WriteLine($"  stock:  trace {Activity.Current?.TraceId}"));
await stock.Listen();

var orders = Try.Builder().Build();               // the first service
var http = stock.Client();
orders.MapGet("/orders", async () =>
{
    Console.WriteLine($"  orders: trace {Activity.Current?.TraceId}");
    await http.GetAsync("/stock");
    return "orders";
});

await orders.Send("GET /orders",
    "GET /orders traceparent:"
    + "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01");
```

```text
> GET /orders
  orders: trace 6e586824dfeb352c9ddb0bee5060f50a
  stock:  trace 6e586824dfeb352c9ddb0bee5060f50a
< 200 orders
> GET /orders traceparent:00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
  orders: trace 4bf92f3577b34da6a3ce929d0e0e4736
  stock:  trace 4bf92f3577b34da6a3ce929d0e0e4736
< 200 orders
```

There's no code in these services that carries the ID. In the second request, the caller had already sent one, and both services continued it. The listener at the start of the program stands in for OpenTelemetry. Without a listener or a logger, no activity is created, and the ID would be empty.

**Remember:** One trace ID from the first gate to the last service. It's in every log entry, and in every error answer.

### 36. How do you add a correlation ID to every request?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** For the connection between services, I use the trace ID that .NET already creates. It comes in with `traceparent`, travels on with `HttpClient`, and is in the log scope. In a middleware, I only return it to the client as a header, set in `OnStarting`, so that it's on the answers of the exception handler as well. If a partner sends an ID of their own, I log it as an extra field and don't replace mine with it.

**"Would you accept an ID from outside?"**

As a piece of text from a stranger, yes: with a maximum length and only letters, digits and a few signs. Otherwise, somebody writes line breaks into the log or sends a megabyte. For traces from the internet, I often start a new one at the edge and note the foreign one as a link. Then nobody outside decides which of our requests are recorded.

**"The trace breaks at the message queue. Why, and what do you do?"**

`HttpClient` adds the header by itself, but a message has no HTTP header. The sender must write the trace context into the properties of the message, and the receiver must continue it from there. Many client libraries do it if their OpenTelemetry support is on. I test it with one order through the whole system.

**"Tracing everything is expensive. What do you record?"**

A few percent of the normal requests, and as many of the errors and slow ones as possible. To choose by the result, the decision must come at the end, in a collector that sees the whole trace. It costs memory there. Metrics count every request in any case, so rates and durations don't depend on the sample.

### 37. What do you measure in the pipeline, and where?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Rate, errors and duration for each route. ASP.NET Core measures this itself: `http.server.request.duration`, with the route *template*, the method and the status. I'd only write a middleware for what is special to us. It stands at the front, so that it also counts refused requests and errors. The label is the template `/orders/{id}`, never the real path, because each order number would otherwise become its own time series.

**"The average is 80 ms. Customers still complain. What do you look at?"**

The slowest one and five percent, for each route. The average hides them. Then I take a trace of one slow request and look for where the time goes. If it's between two pieces of work, a request waited for something: a thread, a connection from the pool, a limiter.

**"Your timing middleware shows 5 ms, and the client measures 2 seconds. Who is right?"**

Both. The middleware measures only from its place inwards. Outside of it are the network, the proxy, the queue in front of the server, and the time a request waits for a free thread before the pipeline begins. I compare with the log of the load balancer. If that shows 2 seconds as well, the time was lost between the balancer and my middleware. If it shows 5 ms, it was lost on the way to the client.

## 13. In front of your application

*Asked in 14 of the 64 sources, mostly as a question about Kestrel*

In production, the car seldom comes directly from the street. In front of the workshop is a big gate for the whole area: a load balancer or a proxy. It takes the car, and one of its own drivers brings it to us. So our gate always sees the same driver, and on a private road.

For ASP.NET Core, this means two wrong impressions. The client address is that of the proxy. And the scheme is `http`, because the proxy ended the HTTPS connection. The proxy writes the truth into the headers `X-Forwarded-For` and `X-Forwarded-Proto`, and `UseForwardedHeaders` puts it back into the request.

But anybody can write a header. Here, a client has sent a false address, 6.6.6.6, and the proxy has added the real one, 203.0.113.9:

```csharp
const string fromProxy =
    "GET / X-Forwarded-For:6.6.6.6,203.0.113.9 X-Forwarded-Proto:https";
await Run("without the middleware", null);
await Run("trusts this computer (default)", new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
var otherProxy = new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
otherProxy.KnownIPNetworks.Clear();
otherProxy.KnownProxies.Clear();
otherProxy.KnownProxies.Add(IPAddress.Parse("10.0.0.5"));
await Run("trusts only 10.0.0.5", otherProxy);
```

```text
-- without the middleware
> GET / X-Forwarded-For:6.6.6.6,203.0.113.9 X-Forwarded-Proto:https
< 200 http from 127.0.0.1
-- trusts this computer (default)
> GET / X-Forwarded-For:6.6.6.6,203.0.113.9 X-Forwarded-Proto:https
< 200 https from 203.0.113.9
-- trusts only 10.0.0.5
> GET / X-Forwarded-For:6.6.6.6,203.0.113.9 X-Forwarded-Proto:https
< 200 http from 127.0.0.1
```

By default, the middleware accepts only the *last* address and only from known proxies, which means from the same computer. The false address at the front was ignored. If the request comes from another machine that isn't in the list, the headers aren't used, and that's why it often "doesn't work" in a container.

**Remember:** Behind a proxy, scheme and client address are wrong until you correct them. Believe the headers only from proxies you know.

### 38. After the move behind a load balancer, the browser reports "too many redirects". Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

```csharp
var app = Try.Builder().Build();
if (forwarded)
    app.UseForwardedHeaders(new ForwardedHeadersOptions
        { ForwardedHeaders = ForwardedHeaders.XForwardedProto });
app.Use((context, next) =>                    // what UseHttpsRedirection does
{
    if (context.Request.IsHttps) return next(context);
    context.Response.Redirect($"https://shop.example{context.Request.Path}");
    return Task.CompletedTask;
});
app.MapGet("/orders", () => "orders");
await app.Send("GET /orders X-Forwarded-Proto:https");
```

```text
-- forwarded headers: False
> GET /orders X-Forwarded-Proto:https
< 302  [Location: https://shop.example/orders]
-- forwarded headers: True
> GET /orders X-Forwarded-Proto:https
< 200 orders
```

**Say this:** The load balancer ends HTTPS and talks to my application over HTTP. If an HTTPS port is configured, `UseHttpsRedirection` sees `http` and sends the browser to the HTTPS address. The browser is already there, comes again, and gets the same answer. The fix is `UseForwardedHeaders` at the very front, with `X-Forwarded-Proto` and the network of the proxy. Then the request counts as HTTPS.

The program uses a few lines of its own instead of `UseHttpsRedirection`, because the real one needs to know an HTTPS port. Without one, it only writes a warning and [doesn't redirect](https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl).

**"Couldn't you just remove the redirection?"**

It would stop the loop, and many do the redirect only at the load balancer, which is fine. But the scheme would still be wrong, and other things depend on it: the return address for a login, links in emails, and whether cookies are marked as secure. So I repair the cause.

**"Somebody 'fixes' it by clearing KnownProxies and KnownIPNetworks. What is the risk?"**

Empty lists mean that everybody is trusted. If the application can also be reached without the proxy, a client can write any address into the header and get around limits and blocks by address. It's acceptable only if the network lets nobody else in. I prefer to enter the network of the load balancer. The setting `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`, which many use in containers, adds the step at the front without a line in `Program.cs`. It [trusts every sender](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer#forward-the-scheme-for-linux-and-non-iis-reverse-proxies), too, so the same condition holds.

**"There are two proxies, a CDN and a load balancer. What changes?"**

The header has one more address, and `ForwardLimit` is 1. So I'd see the address of the CDN. I raise the limit to 2 and enter both networks. Then the middleware goes back from the right as long as it knows the sender.

### 39. What is Kestrel, and do you need a proxy in front of it?

**Say this:** Kestrel is the web server inside the ASP.NET Core process. It speaks HTTP/1.1, HTTP/2 and HTTP/3 and can stand directly on the internet. I still usually have something in front of it, because of what it doesn't do: balancing over several instances, one address for several applications, central certificates, a web application firewall. In Kubernetes or on ECS, the load balancer already does this, and another proxy in the container would only be one more thing to run.

**"What about IIS?"**

On Windows, the application can run inside the IIS process, and then the IIS server takes the place of Kestrel. IIS adds starting, stopping and Windows authentication. The pipeline of my application is the same. What differs are limits and settings, which then come from IIS, too.

**"The application runs under /shop behind the gateway. All links are wrong. What do you do?"**

There are two cases. If the gateway passes on `/shop/orders`, `app.UsePathBase("/shop")` moves this part into `PathBase`. To be sure that routing works with the new path, I call `UseRouting` and the two login steps explicitly after it. If the gateway has already cut it off, it can send `X-Forwarded-Prefix`, which the forwarded headers middleware reads if `XForwardedPrefix` is switched on. Links are built with `PathBase`, so they are right again.

## 14. Limits and foreign pages

*Rate limiting and CORS are asked about in 14 of the 64 sources*

The workshop can take in only so many cars at once. If everybody drives in, nothing moves any more. So somebody at the entrance counts. The important question is **by which name the cars are counted**.

```csharp
builder.Services.AddRateLimiter(options =>
    options.GlobalLimiter = PartitionedRateLimiter
        .Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.Identity?.Name ?? "nobody",
            _ => new() { PermitLimit = 2, Window = TimeSpan.FromMinutes(1) })));
var app = builder.Build();
if (before) app.UseRateLimiter();
app.UseAuthentication();
if (!before) app.UseRateLimiter();
app.MapGet("/", () => "ok");
await app.Send("GET / X-User:asha", "GET / X-User:asha", "GET / X-User:asha",
    "GET / X-User:ravi");
```

Each user may send two requests a minute. The program runs once with the limiter before authentication, and once behind it.

**Predict.** Asha sends three requests, and then Ravi sends his first one. Does Ravi get an answer?

```text
-- limiter before authentication: True
> GET / X-User:asha
< 200 ok
> GET / X-User:asha
< 200 ok
> GET / X-User:asha
< 503
> GET / X-User:ravi
< 503
-- limiter before authentication: False
> GET / X-User:asha
< 200 ok
> GET / X-User:asha
< 200 ok
> GET / X-User:asha
< 503
> GET / X-User:ravi
< 200 ok
```

In front of authentication, everybody is called "nobody". Asha used up the common limit, and Ravi paid for it. The second surprise is the status. The built-in limiter answers [503 by default](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.ratelimiting.ratelimiteroptions.rejectionstatuscode). A client reads that as "the server is broken", and alerts for 5xx go off. `RejectionStatusCode = 429` says what is meant.

**Remember:** A limit is only as good as its key. Behind a proxy or before the login, the key is often the same for everybody.

### 40. How do you limit the rate of requests?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** With the built-in rate limiter, and with a key that fits the purpose. Against misuse by customers, I count by user or API key, so it stands behind authentication. Against a flood from outside, I count by address, before the expensive steps, and better still at the edge. I set the status to 429 and send `Retry-After`. And I say clearly that the counters live in one process: with four instances, the real limit is up to four times as high.

**"The limit must hold exactly, over all instances. What then?"**

Then the counter must be in a common place: at the API gateway, or in Redis with a step that reads and counts at once. It costs a network call for each request, and a new question: what happens if Redis is down? For protection against overload, I let requests through and fall back to the local limit. For a paid quota, it's a business decision.

**"Which algorithm do you choose?"**

A fixed window is simple, but allows double the amount around the border between two windows. A token bucket allows short bursts and holds the average, which fits most APIs. If the problem isn't the number but how many run at the same time, such as an expensive report, I use the concurrency limiter.

**"Right after the move behind a new proxy, all customers get 429. What is your first guess?"**

That the limiter counts by address, and the address is now that of the proxy. Everybody shares one limit. I look at the key in the log of the refused requests. The fix is `UseForwardedHeaders` *before* the limiter. As a first step, I raise the limit, because that can be done in a minute.

### 41. The browser reports a CORS error, but the server log shows 401. What is going on?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The real problem is the 401. The browser hides it, because the answer had no CORS headers. That happens when authorization stands before `UseCors`: the refused request never reaches the CORS middleware. With `UseCors` in front, the front end gets a readable 401 and can send the user to the login. In a `WebApplication`, I must then write `UseAuthentication` and `UseAuthorization` myself, behind it. The automatic ones run before my `UseCors`, even if it's the first line in the file.

```csharp
if (corsFirst) app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
if (!corsFirst) app.UseCors();
app.MapGet("/orders", () => "orders").RequireAuthorization();

await app.Send(
    "OPTIONS /orders Origin:https://shop.example "
        + "Access-Control-Request-Method:GET",
    "GET /orders Origin:https://shop.example");
```

```text
-- authorization first
> OPTIONS /orders Origin:https://shop.example Access-Control-Request-Method:GET
< 204  [Access-Control-Allow-Origin: https://shop.example]
> GET /orders Origin:https://shop.example
< 401
-- authorization first, fallback policy
> OPTIONS /orders Origin:https://shop.example Access-Control-Request-Method:GET
< 401
> GET /orders Origin:https://shop.example
< 401
-- CORS first, fallback policy
> OPTIONS /orders Origin:https://shop.example Access-Control-Request-Method:GET
< 204  [Access-Control-Allow-Origin: https://shop.example]
> GET /orders Origin:https://shop.example
< 401  [Access-Control-Allow-Origin: https://shop.example]
```

**"Many articles say that a wrong order also breaks the preflight. Your first case shows 204. Why?"**

The preflight is an `OPTIONS` request without a login. In the first case, the only endpoint for this path accepts GET, so routing has no endpoint with a rule for `OPTIONS`, and authorization lets it pass. With a fallback policy, everything without a rule needs a login, and the preflight gets a 401. It also fails if the endpoint has its own CORS rule. So whether it breaks depends on the settings, and that's a reason to put CORS first and not to think about it.

**"Does CORS protect your API?"**

No, it's the opposite: CORS is an *exception*. The protection is the same-origin policy of the browser. It stops a foreign page from reading the answers of my API with the user's cookies. With CORS, I allow it for the origins that I name. So a careless policy makes things worse, for example one that accepts every origin together with cookies. And only browsers care. A script with `curl` ignores all of it. An API is protected by authentication and authorization.

**"UseCors is first, and the browser still reports a CORS error now and then. Where do you look?"**

At answers that my application didn't write. A 502, 504, 413 or 429 from the proxy or the gateway has no CORS headers. I compare the status in the browser's network view with my access log. If my log has no entry for it, it was the proxy. If there's an entry, there are three causes: a step in front of `UseCors` answered or failed, nobody handled an exception, or the origin isn't allowed. If the preflight itself is refused, the policy lacks a header or a method.

**"When does the browser send a preflight at all?"**

When the request is more than an old HTML form could send: with PUT or DELETE, with extra headers such as `Authorization`, or with the content type `application/json`. Simple GET and form requests go out at once. The foreign page can't read the answer, but the request has had its effect. That's why a GET must never change anything.

**"And against a foreign page that only wants to send something?"**

That's cross-site request forgery. The foreign page doesn't need to read the answer if the browser sends the cookie along. A token in the `Authorization` header isn't affected, because the browser doesn't add that by itself. JSON with a login cookie is protected by the preflight, as long as the endpoint insists on `application/json` and CORS doesn't allow foreign origins. A cookie with `SameSite` is a second line. For forms with cookies, there are antiforgery tokens. From .NET 11, a built-in middleware also checks the header `Sec-Fetch-Site`, in which browsers say where a request comes from. In a test, a form endpoint without any antiforgery code gave:

```text
/form, same-origin: 200
/json, same-origin: 200
/form, cross-site: 400
/json, cross-site: 200
/form, no browser: 200
/json, no browser: 200
```

On .NET 10, the same program answers all three form requests with 500, because the endpoint asks for an antiforgery check and none is there. JSON endpoints aren't checked in either version, so the 200 for a foreign page looks worse than it is. My program sends the request directly, and a browser would have asked with a preflight first.

### 42. How do you make sure that a request doesn't run for ever?

**Say this:** With `AddRequestTimeouts` and `UseRequestTimeouts`, for all endpoints or for single ones. After the time, `RequestAborted` is cancelled, and the client gets a 504. But it only cancels the token. Code that doesn't pass the token on works to the end.

```csharp
app.MapGet("/listens", async (CancellationToken stop) =>
{
    await Task.Delay(1000, stop);
    return "done";
}).WithRequestTimeout(TimeSpan.FromMilliseconds(200));
app.MapGet("/ignores", async () =>
{
    await Task.Delay(1000);
    return "done";
}).WithRequestTimeout(TimeSpan.FromMilliseconds(200));
```

```text
/listens: 504 after about 200 ms
/ignores: 200 after about 1000 ms
```

**"Which value do you choose?"**

One that is shorter than the timeout of everybody who waits for me. If the load balancer gives up after 30 seconds, I stop at 25, so that *I* write the answer and the log entry. And the timeouts of my own calls to the database and other services must fit inside it, including their retries.

**"You set 25 seconds for all endpoints. What breaks?"**

Everything that is long on purpose: large downloads, server-sent events, uploads over a slow line. They need a value of their own or `DisableRequestTimeout`. If the answer has already started, there can't be a 504 any more, only a broken connection. And the code can't tell from the token whether the time was up or the client left. The status in the log shows it: 504 or 499. And if you try it out with a debugger attached, nothing happens, because request timeouts are switched off then.

## 15. Testing and cost

*Testing is asked about in 5 of the 64 sources, and cost in 3*

A middleware is a small class with a clear border, so it's easy to test alone. But most faults in this book weren't faults *inside* one class. They came from the order, the settings or the neighbours. So there are two kinds of tests.

The first checks the class. The next step is a function that I write myself:

```csharp
public class KeyMiddlewareTests
{
    [Fact]
    public async Task Without_a_key_the_next_step_is_not_called()
    {
        var called = false;
        var middleware = new KeyMiddleware(_ =>
        {
            called = true;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();

        await middleware.InvokeAsync(context);

        Assert.False(called);
        Assert.Equal(401, context.Response.StatusCode);
    }
}
```

The second checks the pipeline, as it's really put together. The `TestServer` sends requests through it in memory, without a network:

```csharp
public class PipelineTests
{
    [Theory]
    [InlineData("/orders", null, 401)]
    [InlineData("/orders", "secret", 200)]
    [InlineData("/health", null, 200)]
    public async Task The_pipeline_protects_orders_but_not_health(
        string path, string? key, int expected)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        await using var app = builder.Build();
        app.UseWhen(context => context.Request.Path != "/health",
            branch => branch.UseMiddleware<KeyMiddleware>());
        app.MapGet("/orders", () => "orders");
        app.MapGet("/health", () => "healthy");
        await app.StartAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (key is not null) request.Headers.Add("X-Key", key);
        var answer = await app.GetTestClient().SendAsync(request);

        Assert.Equal(expected, (int)answer.StatusCode);
    }
}
```

Both classes pass in my run. In a real project, the second kind uses `WebApplicationFactory<Program>`, which starts the application with its own `Program.cs`. Otherwise, I'd test an order that exists only in the test.

**Remember:** The unit test checks the station, and the test through the pipeline checks the driveway.

### 43. How do you test middleware?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Logic inside one class with a unit test: a `DefaultHttpContext`, and a `next` that notes whether it was called. The order and the settings with requests through the real pipeline, using `WebApplicationFactory`. There I check what a client sees: status, headers and body, for a success, a refusal, an exception and an unknown path. If I can afford only one kind, I take the second.

**"What does DefaultHttpContext not show you?"**

There's no server behind it. The response never starts by itself, `OnStarting` callbacks don't run, and the default body [throws everything away](https://learn.microsoft.com/en-us/aspnet/core/test/middleware). So faults such as "headers are read-only" can't appear. For those, I need the `TestServer` or a real Kestrel.

**"And what does TestServer not show?"**

Everything about the network: limits of Kestrel, HTTPS, a proxy in front, a client that reads slowly. So there are a few tests against the deployed system as well: one request through the real load balancer that checks the scheme, the client address and an error answer.

**"Which one test would you write for the security of the pipeline?"**

One that goes through *all* endpoints. It reads them from `EndpointDataSource` and checks that each has either a rule for the login or an explicit `AllowAnonymous`. The list of public endpoints stands in the test. So a new public endpoint changes that list, and somebody sees it in the review. What this test doesn't see are answers from middleware: static files, a `Map` branch, an endpoint with `ShortCircuit`. For those, I add a few real requests without a login.

### 44. What does middleware cost? We have 25 of them.

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The passing itself costs almost nothing. What counts is what a middleware does: a call to Redis, copying a body, a log entry that is written at once. I measure before I combine or remove anything.

```text
 0 that return next(context)        5 to 5 ns
 1 that return next(context)        4 to 4 ns
10 that return next(context)       32 to 34 ns
50 that return next(context)      118 to 118 ns
10 with async and await            88 to 89 ns
10 IMiddleware, transient         614 to 644 ns
```

These are nanoseconds. Ten middleware that only pass the request on cost about 30 of them. With `async` and `await` in each, it's nearly 90. The same ten as transient `IMiddleware` need about 0.6 microseconds, because each is fetched from the container for each request. A database query over the network often takes a thousand times longer. The numbers come from one small measurement and will be different on your computer.

**"Then when does a middleware get expensive?"**

If it waits for something for *every* request. One call of 2 ms to a cache for a list of blocked users is added to each answer, and to a health check as well. And if the cache is slow, everything is slow. I'd keep the list in memory and refresh it in the background, and decide what happens when it can't be refreshed.

**"How do you find the one that is slow?"**

With a trace in which the outgoing calls are visible. A gap between the start of the request and the endpoint belongs to the middleware. If there's no outgoing call in the gap, I take a CPU profile under load. Commenting them out one after the other is my last resort.

## 16. Deciding for a whole system

*Asked in 4 of the 64 sources, and typical for staff engineers and architects*

Until now, there was one workshop. A company has many, and each has its own driveway. The questions change: Which checks does everybody need? Who builds them? What happens when we change one?

The same task can live in several places:

| Place | Good for | The price |
| --- | --- | --- |
| Edge or gateway | Certificates, blocking floods, coarse limits, routing | Doesn't know the data. A fault there stops everybody |
| Sidecar or service mesh | Encryption between services, retries, metrics for any language | One more process beside each service, and more to operate |
| Shared package | Error format, trace IDs, common rules with knowledge of .NET | Teams update at different times |
| The service itself | Permissions that depend on data, business rules | Everybody writes it |

A package can bring middleware without a line in the `Program.cs` of the team. `IStartupFilter` puts it in front of everything the team writes:

```csharp
var builder = Try.Builder();
builder.Services.AddTransient<IStartupFilter, CompanyDefaults>();
var app = builder.Build();

app.Use((context, next) =>
{
    Console.WriteLine("  middleware of the team");
    return next(context);
});
app.MapGet("/", () => "ok");
await app.Send("GET /");

class CompanyDefaults : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(
        Action<IApplicationBuilder> next) => app =>
    {
        app.Use((context, inner) =>
        {
            var endpoint = context.GetEndpoint()?.DisplayName ?? "(none)";
            Console.WriteLine($"  company middleware, endpoint {endpoint}");
            return inner(context);
        });
        next(app);
    };
}
```

```text
> GET /
  company middleware, endpoint (none)
  middleware of the team
< 200 ok
```

The output shows the price as well. The company middleware is at the very front, so the endpoint isn't known yet. And nobody who reads `Program.cs` can see it.

**Remember:** Decide by knowledge and by damage: who knows enough to decide, and how many stop working if it goes wrong?

### 45. Fifteen teams need the same behaviour for errors, logs and trace IDs. How do you do it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I separate the *contract* from the code. The contract is short: the error format, the fields in the log, the header for the trace. Every service must keep it, in whatever language. For .NET, I offer a package with one call, `AddCompanyDefaults`, and a template for new services. The package brings only what has one right answer for everybody. A small test in the pipeline of each team calls the running service and checks the contract. So I measure the result and not whether they use my package.

**"Why not all of it in the gateway?"**

The gateway sees only the outside. It can't know which exception stood behind a 500, and calls between services don't pass through it. It's right for certificates, floods and coarse limits. If business rules go there, the gateway team has to work on every feature, and one mistake stops all fifteen.

**"A team doesn't want your package. What do you do?"**

First, I ask why. Often they're right: it brings too many dependencies, or it does something they can't switch off. If they keep the contract in their own way and the test is green, that's fine. I'd insist only where the damage is not theirs alone, such as personal data in logs.

**"You must change the error format. How do you do this without breaking anyone?"**

The clients read this format, so it's a change of the contract. I only *add* fields as long as I can. If something must go, both versions are served for a time, and I measure who still reads the old one. The package needs a version number that shows the break. And I plan for some services being a year behind, because that's normal.

### 46. Where does authentication belong: gateway or service?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The gateway can check the token and refuse what is clearly wrong. But each service checks the token again, because not every call comes through the gateway, and a wrong network rule shouldn't open everything. Whether a customer may see *this* order can only be decided by the service that owns the orders.

**"Doesn't it cost too much to check twice?"**

No. The check of a signed token is a calculation in memory. The keys are fetched once and kept. What costs is a call to a central service for each request. That also makes this service the point at which everything fails.

**"The gateway passes on a header X-User-Id. Can the service trust it?"**

Only if nobody else can reach the service, and the gateway removes such a header when it comes from outside. That is one network rule away from "anybody can be anybody". A signed token carries its own proof, so I pass on the token or a new one for the inner services.

### 47. You serve many customers with one application. How does the pipeline know the tenant?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** One middleware finds the tenant, right after authentication, and puts it into a scoped service. The source is the *token*. If the host name or a header names a tenant, it must match the token, or the answer is 403. No tenant, no access: a forgotten case must end in an error and not in the data of everybody. Endpoints without a tenant, such as the health check and the login, say so with a mark in their metadata. From there, the data access uses it for each query.

**"Is a filter on each query enough protection?"**

It's the first line. It fails if somebody writes SQL by hand or ignores the query filters. As a second line, I'd use row-level security in the database or a database for each tenant, depending on what a mix-up would cost us. And the tenant belongs in every cache key, which is what people forget most often.

**"Which tenant does a background job have?"**

None, and that's the trap. There's no request, so no middleware. The message must carry the tenant, and the worker sets the same scoped service before it calls the business code. That's the reason for the scoped service: the code behind it doesn't need `HttpContext`.

**"One tenant sends as much as all the others. What do you do?"**

A limit for each tenant, behind the step that finds it, so that one can't take the place of all. If the tenant pays for more, it's a setting and not a release. When the difference stays large, I give them their own instances. Then the question isn't in the pipeline any more.

### 48. You inherit an old ASP.NET application with twelve HTTP modules. How do you move it?

**Say this:** Not all at once. In front of the old application, I put a new one that has a few endpoints itself and forwards the rest, for example with the YARP proxy. For each module, I ask what it does today and whether somebody still needs it. Many are covered: errors, compression, login. The rest becomes middleware or a filter. The difference to keep in mind is the order. Modules hook into fixed *events* of the application, and middleware runs in the order in which it's written.

**"What is the largest risk?"**

What nobody has written down: a module that quietly adds a header on which a partner depends. So I compare both applications: status, headers and body. Reading requests can go to both. Writing ones may not, or each order exists twice. I replay them in a test environment, with cleaned data.

**"How does a user stay logged in while moving between the two?"**

One application owns the login, at first the old one. The new one accepts it, either through a cookie that both can read, with common keys, if the old one uses the OWIN cookie login, or by asking the old application. Microsoft's [System.Web adapters](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/areas/authentication) offer this for login and [session](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/areas/session). The session itself moves last, and the best solution is often to need none.

### 49. A fault in your shared package has stopped several services. What do you change?

**Say this:** First, I stop the damage. If the feature has a switch in the configuration, I turn it off. If not, each service goes back to its last release, because a new version of the package would need a build for each of them. For that, I have to know within minutes who uses which version. Then I look at how a fault could reach so many at once. New versions go to one service first, then to a few, then to all. Anything risky has a switch. And the package must fail softly: if the log target is away, the request goes on.

**"Must every step in the pipeline fail softly?"**

No, and this decision should be made on purpose for each one. Logs, metrics and a limit for overload: let the request through. Login, tenant and permissions: refuse it. For each piece, I write down what happens if the thing it needs is away, and I test exactly that.

## 17. Quick answers to rarer questions

### 50. What were HTTP modules, handlers and OWIN?

**Say this:** The ancestors. In the old ASP.NET, modules hooked into events of each request, and a handler made the answer. All of it was tied to IIS. OWIN described a common interface between server and application, and Katana was Microsoft's implementation. ASP.NET Core took over the idea of steps in a row and made it the only model.

### 51. What do Startup.Configure and ConfigureServices do?

**Say this:** They're the older form of what now stands in `Program.cs`. `ConfigureServices` fills the container, and `Configure` builds the pipeline. There, nothing is added automatically, so `UseRouting` and `UseEndpoints` must be written. The form still works, and many large applications use it.

### 52. Where do static files belong in the order?

**Say this:** `UseStaticFiles` stands early and answers without a login. That's right for pictures and scripts. Files that need a permission mustn't be in this folder. I deliver them through an endpoint. In newer applications, `MapStaticAssets` makes endpoints from the files that are known at build time, compressed and with fingerprints, so they take part in routing.

### 53. What do UseHttpsRedirection and UseHsts do?

**Say this:** The first answers an HTTP request with a redirect to HTTPS. The second sends a header that tells the browser to use only HTTPS for this address from now on. HSTS is hard to take back, since the browser remembers it, so I begin with a short time. For an API, a redirect is only half a help: the client has already sent its data in the clear. There, I don't offer HTTP at all.

### 54. What is the difference between response caching and output caching?

**Say this:** Response caching follows the HTTP headers, so the client can decide to go around it. Output caching is decided by the server. It has rules for each endpoint, can remove entries by tag, and lets only one request compute a missing entry while the others wait. For my own API, I use output caching. For both, answers that depend on the user must not land in a common entry.

### 55. Where does response compression go?

**Say this:** Early, because it must surround everything that writes. It's switched off for HTTPS by default. If an answer contains a secret together with text from outside, the compressed size can [give away the secret](https://learn.microsoft.com/en-us/aspnet/core/performance/response-compression). Often the proxy or the CDN does it, and then I don't do it twice.

### 56. What is a DelegatingHandler?

**Say this:** The same idea for *outgoing* calls. `HttpClient` has a chain of handlers, each around the next, for example for a token, a retry or a log entry. Middleware is for requests that come in, and a delegating handler for those that go out.

### 57. How do you reach HttpContext in a class deep inside?

**Say this:** With `IHttpContextAccessor`, and as seldom as possible. It hides what the class needs, and in a background job it's null. I'd rather take the value out at the border and pass it on, or put it into a scoped service such as `CurrentUser`.

### 58. Does the pipeline run for SignalR and gRPC as well?

**Say this:** For the *connection*, yes. With WebSockets, a SignalR connection passes through it at the beginning, and the messages after that don't. With the fallback transports, each message from the client is a request of its own. For rules about messages, there are hub filters, which work in both cases. With gRPC, each call is an HTTP request and passes through the middleware, but the errors look different: the status stands in a trailer, so an error page in JSON doesn't help. There, I use interceptors.

### 59. Can a controller itself be a filter?

**Say this:** Yes. `Controller` has the methods `OnActionExecuting` and `OnActionExecuted`, and I can override them. They run for each action of this controller, as the outermost action filter unless another one has the lowest possible `Order`. For a rule in one controller, that's practical. A base class for all controllers with a lot of logic in it is hard to get rid of later.

### 60. What filters does Razor Pages have?

**Say this:** Instead of action filters, there are page filters, `IPageFilter`, with one more step after the choice of the handler method and before model binding. Authorization, resource, exception and result filters work for pages, too. An action filter is ignored there.

### 61. What does UseDeveloperExceptionPage show, and why never in production?

**Say this:** The exception with its stack, the request headers, cookies and the route. In production, that's a map for an attacker. `WebApplication` adds it by itself only in Development. If somebody sets the environment variable to `Development` on a server "for a moment", it's open. That's why the health of a release includes a check of the environment name.

### 62. How do you handle a 404 for an API and a page for a website in one application?

**Say this:** `UseStatusCodePages` with problem details for the API, and for pages `UseStatusCodePagesWithReExecute`, which runs the pipeline again with the path of the error page. I split them with `UseWhen` on `/api`. I avoid the variant with a redirect: the client gets a 302 and then a 200, and a search engine never sees the 404.

### 63. Can middleware change the path?

**Say this:** Yes, if it stands before routing. My own middleware needs an explicit `UseRouting` behind it. `UseRewriter` starts routing again by itself. In both cases, I write the login steps *after* it. With my own `UseRouting`, protected endpoints would otherwise answer 500 on .NET 10. With `UseRewriter`, it's worse: the automatic steps have already judged the old path.

That isn't a detail. Here, `/products` is open, `/salaries` needs a login, and a rule leads from the first to the second. The request comes without a login:

```csharp
app.UseRewriter(new RewriteOptions()
    .AddRewrite("^products$", "salaries", skipRemainingRules: true));

app.MapGet("/products", () => "products");
app.MapGet("/salaries", () => "salaries").RequireAuthorization();
await app.Send("GET /products");
```

```text
-- login steps by hand, after the rewriter: False
> GET /products
< 200 salaries
-- login steps by hand, after the rewriter: True
> GET /products
< 401
```

### 64. How do you build a link to another endpoint?

**Say this:** With the name of the endpoint and never by joining strings: `Results.CreatedAtRoute` in minimal APIs, `CreatedAtAction` in a controller, or `LinkGenerator` in any other class. The link then follows when the route changes. It also contains `PathBase`, and with an absolute address the scheme and the host. Behind a proxy, that's right only if the forwarded headers are handled.

### 65. Can you run middleware inside MVC, only for one action?

**Say this:** Yes, with `[MiddlewareFilter<T>]`. It runs a small pipeline at the place of a resource filter, so after routing and with the route data. I'd use it when existing middleware, for example for localization, needs the route values. For new code, a filter or metadata is easier to understand.

## 18. Practise: diagnose, predict, decide

Answer aloud before you read on. The solutions are at the end of the chapter.

### What is wrong here?

For each case, say what you suspect, how you'd check it, and what you'd change. All of them are based on experiments from this book.

**Case 1.** The application moved behind a new load balancer at 9:00. Since 9:05, nearly all customers get 429. The traffic is the same as yesterday.

**Case 2.** Customers say that the exported file is sometimes cut off. The access log has only 200 for this path. The error log has entries from the database at the same times.

**Case 3.** After an update from .NET 8 to .NET 10, the number of logged errors falls to almost zero. The team is pleased. The support team has as many calls as before.

**Case 4.** The front end team reports: "Since the last release, we get CORS errors, but only for some users, and only after about an hour of work."

**Case 5.** An audit middleware was added last week. The memory of the servers has doubled. A page that shows progress live now shows everything at once, at the end.

**Case 6.** In the audit table, some changes have the name of the wrong user. It happens only on busy days. Nobody can reproduce it on their own computer.

**Case 7.** To close a gap, somebody set a fallback policy: everything needs a login. An hour later, Kubernetes restarts all pods again and again.

**Case 8.** An endpoint has an idempotency filter with a key. Still, two orders exist with the same key. The log shows a restart of the server at that moment.

### What does it print?

**Program 1.**

```csharp
var app = Try.Builder().Build();
app.UseExceptionHandler(errors => errors.Run(context =>
    context.Response.WriteAsync("sorry")));

app.Use(async (context, next) =>
{
    Console.Write("A ");
    await next(context);
    Console.Write("B ");
});
app.Use(async (context, next) =>
{
    try { Console.Write("C "); await next(context); }
    finally { Console.Write("D "); }
});
app.MapGet("/", string () =>
{
    Console.Write("E ");
    throw new TimeoutException();
});

await app.Send("GET /");
```

**Program 2.**

```csharp
var app = Try.Builder().Build();
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), branch =>
{
    branch.Use((context, next) => { Console.Write("A "); return next(context); });
    branch.Run(context => context.Response.WriteAsync("from the branch"));
});
app.MapGet("/api/orders", () => "orders");

await app.Send("GET /api/orders");
```

**Program 3.** `A` is conventional middleware, and `B` comes from the container as transient.

```csharp
var builder = Try.Builder();
builder.Services.AddTransient<B>();
var app = builder.Build();
app.UseMiddleware<A>();
app.UseMiddleware<B>();
app.MapGet("/", () => "ok");

await app.Send("GET /", "GET /", "GET /");

class A(RequestDelegate next)
{
    int count;
    public Task InvokeAsync(HttpContext context)
    {
        Console.Write($"A{++count} ");
        return next(context);
    }
}
class B : IMiddleware
{
    int count;
    public Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        Console.Write($"B{++count} ");
        return next(context);
    }
}
```

**Program 4.**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

var builder = Try.Builder();
builder.Services.AddControllers(options => options.Filters.Add(new Say("global")));
var app = builder.Build();
app.MapControllers();
await app.Send("GET /");

[Say("controller")]
public class HomeController : ControllerBase
{
    [HttpGet("/"), Say("early", Order = -1), Say("action")]
    public string Get() => "ok";
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class Say(string name) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context) =>
        Console.Write($"{name} ");
}
```

**Program 5.**

```csharp
var app = Try.Builder().Build();
app.Use(async (context, next) =>
{
    await next(context);
    if (context.Response.StatusCode == 404)
        await context.Response.WriteAsync("nothing here");
});
app.MapGet("/orders/{id:int}", (int id) =>
    id == 7 ? Results.Ok("order 7") : Results.NotFound());
app.MapGet("/text/{id:int}", (int id) => Results.NotFound("no such text"));

await app.Send("GET /orders/8", "GET /nowhere", "GET /text/8");
```

### Find the faults

A colleague asks for a review: "It logs every request, with the errors. It works on my computer." Find at least six faults, and begin with the one that does the most damage.

```csharp
var builder = Try.Builder();
builder.Services.AddScoped<ShopDb>();
var app = builder.Build();
app.UseMiddleware<RequestLogMiddleware>();
app.MapPost("/login", (Login login) => $"hello {login.Name}");
app.MapGet("/report", async (HttpResponse response) =>
{
    await response.WriteAsync("line 1\n");
    throw new TimeoutException("server db-07 is away");
});
app.MapGet("/orders", string () =>
    throw new TimeoutException("server db-07 is away"));
```

```csharp
class RequestLogMiddleware(RequestDelegate next, ShopDb db)
{
    private string? body;

    public async Task InvokeAsync(HttpContext context)
    {
        body = await new StreamReader(context.Request.Body).ReadToEndAsync();
        try
        {
            await next(context);
        }
        catch (Exception e)
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync(e.Message);
        }
        db.Add($"{context.Request.Path} {context.Response.StatusCode} {body}");
        await db.SaveChangesAsync();
    }
}
```

### Scenario 1: a slow morning

**"Every morning at eight, the application is slow for ten minutes. The endpoints themselves are fast, 20 ms in our own log. The customers measure five seconds. What do you do?"**

Our log and the customer measure different things, so I first look for *where* the time is lost. If the load balancer also measures five seconds, it's between the balancer and my log. If the balancer shows 20 ms, too, it's the network or the browser. The timing middleware begins only when the pipeline runs. A request that waits for a free thread or for a permit in front of it isn't in its number.

At eight, everybody comes at once. I look at the length of the thread pool queue, the queues of the rate limiter, and the number of connections. My first guess is that something blocks threads, for example `.Result` in a middleware. It fits the 20 ms if our log measures only the endpoint, or if the blocking line stands in front of the timing. But there's a doubt: an endpoint that awaits a database needs a thread afterwards, so its own time should rise a little as well. A dump or `dotnet-stack` at eight o'clock shows it: many threads with the same line. If the threads are free, the next candidates are new instances that are still cold, new connections with their TLS handshakes, and a queue at the balancer.

If it is that line, I make it asynchronous. If it's only a cold start, because new instances begin at eight, I'd start them earlier and warm them up before they get traffic.

**"The threads are fine, but the first requests of each new instance are slow. What does the pipeline have to do with it?"**

The first request builds a lot: caches, compiled code, connections, metadata of the login server. If the health check says "ready" as soon as the process answers, traffic comes too early. I separate the two: "alive" checks only the process, and "ready" turns green after the warm-up.

**"Your boss says: 'Double the servers.' Is that wrong?"**

As a first step, no. It's quick, and the customers feel it. But if threads are blocked, it only moves the border. I'd do it today and still look for the cause, with a date on which the additional servers go away again.

### Scenario 2: the partner interface

**"A partner sends us orders. They want limits per contract, a log of each request for disputes, signed bodies, and they repeat a request if they don't get an answer in five seconds. Design the way in."**

First, the order of the steps, because each needs something from the one before it:

1. Exception handler and trace ID, so that every answer has both.
2. A size limit for the body, and a coarse limit by address, before anybody does expensive work. The coarse limit is best at the edge.
3. The signature. It covers the method, the path, the time, the idempotency key and the raw bytes of the body. So this step reads the body with buffering and rewinds it. It also tells me who the partner is.
4. The exact rate limit by partner, with 429 and `Retry-After`. It's behind the signature, because before that, the name is only a claim.
5. The endpoint. It reads the idempotency key and saves the order and the key in *one* transaction, with a unique index over partner and key.

The five seconds are a condition for my design. I accept the order with 202 after saving it, and do the slow work in a worker. If the repetition comes, it finds the key and gets the same answer.

For disputes, a log file is too weak. I save everything that the signature covers, together with the signature, at the point of acceptance, with a rule for how long, and with limited access. The hardest dispute is "we sent it, and you refused it", so I also keep the refused requests: time, reason, the partner they claimed to be, and a hash of the body.

**"Why does the signature check stand in a middleware and not in a filter?"**

An action filter or an endpoint filter would see the bound object. The signature is over the *bytes*, and the order of the fields or a blank would already be lost. Better still is an authentication handler of our own: then the partner is a normal user, policies work as usual, and the check applies to each endpoint that asks for this scheme.

**"Somebody records a signed request and sends it again a day later. What happens?"**

The key makes it harmless: the same answer, no second order. That holds only because the key is part of the signature. If only the body were signed, the thief could send it with a new key. The signature also includes a time, and I refuse everything older than a few minutes, because I don't keep the keys for ever. An honest repetition uses the same key with a new time and a new signature.

**"The limit counts in memory. You have six instances. What do you tell the partner?"**

If the contract says 100 a second, that's a promise with money behind it, so it must be counted in one place, at the gateway or in Redis. As protection for us, the local limit stays in addition, set higher. And I'd say in the contract how it's measured, because otherwise we argue about the borders of a second.

### Scenario 3: platform for forty services

**"Forty services, five languages, most in .NET. Each has its own error format and its own way to log in. You have half a year and two people. What do you do?"**

I wouldn't start with a framework. First, I'd ask what hurts. If on-call people can't follow a request through the services, tracing comes first. If an audit found open endpoints, the login does.

Then a contract of one page for errors, trace and login. Because of the five languages, it's described in HTTP and not in C#. The mechanisms come from standards: problem details, W3C trace context, OpenID Connect. The gateway checks tokens and limits floods. For .NET, there's a package with sensible defaults, and for the others an example.

I'd begin with two services whose teams have the problem themselves. When it works there, I publish a table that shows for every service which points of the contract it meets, measured by an automatic test. That convinces people more than an instruction. After half a year, I expect the twenty most important services to be done, and not all forty.

**"The two people leave. What remains?"**

What is written in the contract and checked by the test. A package without an owner becomes a danger, since everybody depends on it and nobody updates it. So before the start, I'd settle which team owns it, with time for it in the plan. If nobody wants to, I make the package smaller.

**"A service mesh is suggested instead. When would you agree?"**

If the main problem is encryption and rules between services in five languages, a mesh solves this without touching the services. It doesn't know the error format, the tenant or the permissions on data. And somebody must run it at night. With two people, I'd be careful.

**"How do you show after half a year that it was worth it?"**

With numbers from before the start: the time to find the cause of a fault across several services, the number of endpoints without a rule, the hours a new service needs until it's in production. If none of them moves, I should say so and stop.

### Solutions to the cases

**Case 1.** The limiter counts by client address, and this is now the address of the load balancer. All customers share one limit. Check: log the key of refused requests. Repair: `UseForwardedHeaders` with the network of the balancer, *before* the limiter. As a first step, raise the limit. Chapters 13 and 14.

**Case 2.** The database fails after the first bytes have been sent. The status was already on its way. Check: compare the trace ID of the database error with the exports, or record in the log whether the request was broken off. Repair: create the file first and deliver it afterwards. Chapter 6.

**Case 3.** Since .NET 10, exceptions handled by an `IExceptionHandler` aren't logged by the middleware. The handler answers everything and doesn't log. Check: the rate of 500 in the metrics hasn't changed. Repair: log in the handler, or set a `SuppressDiagnosticsCallback` that returns `false`. Alerts should use the rate of 5xx. Chapter 8.

**Case 4.** After an hour, the token has expired. The answer is a 401, and it has no CORS headers, because authorization now stands before `UseCors`. The browser reports only CORS. Check: the server log shows 401 for these requests. Repair: `UseCors` first, and `UseAuthentication` and `UseAuthorization` written behind it, because the automatic ones run too early. Then the front end can renew the token. Chapter 14.

**Case 5.** The middleware captures the response in memory. Every answer lies there completely, and a stream arrives only at the end. Check: the time to the first byte with and without the middleware. Repair: no capture, or only for marked endpoints with small answers. Chapter 7.

**Case 6.** The user is kept in a *field* of a conventional middleware, or in an attribute filter. There's one object for all requests, so a second request overwrites the field while the first one waits. Check: two requests at once, the first with a delay. Repair: a local variable, or a scoped service. What is already in the table stays doubtful, so I mark the period, correct the names from the access log where I can, and tell the people who rely on the audit. Chapters 5 and 9.

**Case 7.** The health check has no rule of its own, so the fallback policy applies, and Kubernetes gets 401. Check: call `/health` without a token. Repair: `AllowAnonymous` on the health endpoint. Add a test for the list of all public endpoints. Chapters 3 and 15.

**Case 8.** The filter saved the key *after* the handler had saved the order. The server stopped in between. The client repeated the request, and no key was found. Check: compare the time of the restart with the two orders. Repair: order and key in the same transaction, with a unique index. Before that, somebody has to settle the duplicate orders, because the index can't be created while duplicates exist. Chapter 11.

### The answers to the programs

**Program 1: A C E D, then 500 sorry.** The exception goes back through the pipeline. `D` stands in a `finally`, so it runs. `B` is an ordinary line after `await next`, and it's skipped. That's why cleaning up and measuring belong in a `finally`.

**Program 2: A, and "from the branch".** `UseWhen` returns to the main pipeline only if the branch lets it. Here, `Run` ends the branch, so the endpoint never gets its turn. Without the `Run`, the answer would be "orders".

**Program 3: A1 B1, A2 B1, A3 B1.** Conventional middleware is created once, so its field keeps counting. As a transient `IMiddleware`, `B` is new for each request and always starts from zero.

**Program 4: early, global, controller, action.** `Order` counts before the scope. The filter with -1 stands on the action and still runs first. The others have 0, so the scope decides.

**Program 5: "nothing here" twice, and then two texts stuck together.** The middleware can't distinguish an unknown path from an order that doesn't exist, because both are 404. In the third case, the endpoint had already written something. The added text destroys the JSON. The built-in `UseStatusCodePages` avoids this, because it checks whether there's already a body.

### The faults in the log middleware

This is the output of the colleague's program:

```text
> POST /login {"name":"asha","password":"secret"}
  saved: /login 400 {"name":"asha","password":"secret"}
< 400
> GET /orders
  saved: /orders 500 
< 500 server db-07 is away
> GET /report
< the connection broke before the answer was complete
```

1. **It logs passwords.** The body of the login lands in the database, readable by everybody with access. That's the most serious one, and a new release doesn't undo it. The rows must be deleted, in copies and backups too, as far as possible, and the passwords must be changed. Whoever is responsible for data protection has to know.
2. **It takes the body away.** The login answers 400, because the endpoint gets an empty body.
3. **It shows inner details.** The client reads the name of the database server.
4. **It writes after the start.** In the report, the status can't be changed any more. The second exception from this line hides the first one.
5. **The `DbContext` is in the constructor.** There's one for all requests, for ever. In Development, the application wouldn't even start.
6. **The body is kept in a field.** With two requests at once, the wrong body is logged.
7. **Nobody learns of the error.** The exception is swallowed. There's no error entry and no stack.
8. **Every request waits for the log.** If the log database is away, no order works.

The repair separates the tasks. The built-in handler answers errors, and the middleware only measures and passes the entry on:

```csharp
class RequestLogMiddleware(RequestDelegate next, Channel<RequestEntry> log)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var start = Stopwatch.GetTimestamp();
        var broken = true;
        try
        {
            await next(context);
            broken = false;
        }
        finally
        {
            // after an exception, the endpoint is only in the feature
            var failed = context.Features.Get<IExceptionHandlerFeature>();
            var endpoint = failed?.Endpoint
                ?? context.GetEndpoint();
            var route = (endpoint as RouteEndpoint)?.RoutePattern.RawText;
            log.Writer.TryWrite(new(context.Request.Method, route,
                context.Response.StatusCode, broken,
                Stopwatch.GetElapsedTime(start)));
        }
    }
}
```

```csharp
builder.Services.AddSingleton(Channel.CreateBounded<RequestEntry>(
    new BoundedChannelOptions(10_000)
        { FullMode = BoundedChannelFullMode.DropWrite }));
builder.Services.AddHostedService<RequestLogWriter>();
var app = builder.Build();

app.UseMiddleware<RequestLogMiddleware>();          // sees the final status
app.UseExceptionHandler();                // the only place that answers errors
```

A `BackgroundService` reads the channel and saves many entries at once. For the same requests, and one more, it gives:

```text
> POST /login {"name":"asha","password":"secret"}
  log: POST /login 200
< 200 hello asha
> GET /orders/7
  log: GET /orders/{id:int} 200
< 200 order 7
> GET /orders
  log: GET /orders 500
< 500 {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1",
      "title":"An error occurred while processing your request.","status":500,
      "traceId":"0HNR2JKMKOLTL:00000003"}
> GET /report
  log: GET /report 200, broken
< the connection broke before the answer was complete
```

The entry has the template of the route and no body. The broken report is marked as "broken", although its status is 200. And if the channel is full, entries are dropped, and the orders go on. `TryWrite` returns `true` even then, so in production I'd count the losses with the `itemDropped` callback of the channel. That's right for a request log and wrong for an audit.

## 19. The last day before the interview

*Don't learn anything new today. Try to remember first, and look things up after that.*

### Draw the map

Fill in the seven gaps in pencil. The full map is on the next page.

![Map of the topic with seven gaps](images/pipeline-map-gaps.svg)

*Gaps 1 and 2: the way of a request. Gap 3: what does a filter know? Gaps 4 to 7: what is the cause, or what helps?*

### Finish the sentence

Cover the right side.

| Chapter | Start | End |
| --- | --- | --- |
| 1 | A middleware is around ... | everything that comes after it |
| 1 | A request that nobody wants ends with ... | a 404 |
| 2 | `Map` never comes back, and `UseWhen` ... | returns to the main road |
| 3 | An exception handler protects only ... | what stands behind it |
| 3 | An endpoint without a rule is ... | open, unless there's a fallback policy |
| 4 | Routing chooses the endpoint, and it runs ... | at the end |
| 4 | With `.ShortCircuit()`, a fallback policy ... | isn't asked any more |
| 5 | Conventional middleware is created ... | once, and used by all requests at the same time |
| 5 | Scoped services go into ... | `InvokeAsync` |
| 6 | After the first byte ... | status and headers are fixed |
| 6 | Status 200 in the log means ... | only that the answer began well |
| 7 | A request body can be read ... | once, unless it's buffered and rewound |
| 7 | A captured response is ... | no longer a stream |
| 8 | From .NET 10, a handled exception is ... | not logged by the middleware |
| 8 | `UseExceptionHandler("/error")` keeps ... | the original method |
| 9 | Filters run ... | inside the endpoint, after routing and authorization |
| 9 | An attribute filter is ... | shared by all requests |
| 9 | An exception filter doesn't see ... | middleware, resource filters, result filters and the writing |
| 10 | An endpoint filter knows ... | the arguments and the result |
| 11 | Business rules belong ... | in business code, because jobs need them, too |
| 12 | The label of a metric is ... | the route template, never the path |
| 13 | Behind a proxy, you can't trust ... | the scheme and the client address |
| 14 | A limiter before the login ... | counts everybody as one |
| 14 | A CORS error often hides ... | a 401, or an answer from in front of the application |
| 15 | The order can be tested only ... | through the whole pipeline |
| 16 | Logs fail softly, and permissions ... | fail closed |

### The full map

![Map of the topic: the way of a request, where code belongs, and the usual faults with their repair](images/pipeline-map.svg)

*Above, the way in, and the way back in the opposite direction. In the middle, what each place knows. Below, the usual faults.*

### Your half minute

Many interviews start with "What is middleware?" Here is an answer that opens the door to everything in this book. Say it in your own words, not by heart, and only as far as it's true for you.

**Say this:** The pipeline is a chain of steps around my endpoint. Each one can look at the request, pass it on, do something on the way back, or stop. So the order decides: errors outside, then routing, CORS, login, permissions, and the endpoint at the end. Filters are inside the endpoint and know arguments and results. What costs the most time in practice isn't writing a middleware. It's what happens at the borders: a response that has already started, state shared by all requests, and a proxy in front that changes the address.

### The same question at different levels

Everybody is asked "How do you handle errors in ASP.NET Core?", and the interviewer listens for how far the answer goes.

| Level | What the answer shows |
| --- | --- |
| Basic | `UseExceptionHandler` at the front, and no details for the client. |
| Senior | Problem details, a handler for each kind of exception, a trace ID. What happens after the response has started, and when the client has gone. |
| Staff | How you notice that errors are no longer visible. What is an expected result and what is an exception. Alerts on rates, and a test with a real failure. |
| Principal | One contract for all services and languages, how it changes without breaking clients, who owns it, and how you measure that it's kept. |

### From your own work

An example that you lived through is stronger than any definition. Prepare one for each of these, with numbers, and be honest about what you didn't know at first:

- A fault that came from the order of the steps, or from something in front of the application. How did you find it?
- An error that nobody saw for a long time. Why was it invisible, and what did you change?
- Something you built for several teams. Who didn't want it, and were they right?
- A middleware or a filter that you removed, or decided not to write. Why?

### If you don't know the answer

You will get a question that isn't in this book. Then go back to the driveway and ask yourself four things: Who has already seen the car, and who hasn't? Are the front wheels on the street yet? Does this person work for one car or for all at once? And who stands in front of our gate?

Then say what you know and what you'd check: "I'm not sure what this middleware does with a streamed answer. If it changes the body, it must hold it back, so I'd expect the first byte to come late. I'd check that with ten lines of code."

## All the questions

Print these pages and use them without the book. Answer aloud, and put a mark beside each question where you got stuck. A star marks a main question. The follow-ups are under each numbered question.

<!-- questions -->

#### 1. What the pipeline is

★ **[1. What is middleware, and how does the request pipeline work?](#1-what-is-middleware-and-how-does-the-request-pipeline-work)** <br>How does the framework build it from my calls to Use? · What travels through the pipeline? · What happens if a middleware forgets to call next? · And if nobody forgets it, but no endpoint fits?

**[2. Walk me through a request, from the socket to your code and back.](#2-walk-me-through-a-request-from-the-socket-to-your-code-and-back)** <br>When is the scope for scoped services created? · Is there one thread for each request? · Two requests come over one connection. Do they share anything?

**[3. What is a RequestDelegate?](#3-what-is-a-requestdelegate)** <br>Why does it return a Task?

#### 2. Branches and exits

★ **[4. What is the difference between Use, Run and Map?](#4-what-is-the-difference-between-use-run-and-map)** <br>Somebody adds an app.Run with a delegate. Now all endpoints are gone, although they are registered before it. Why? · How do I answer everything that no endpoint wants, then? · Would you use Map to give the admin area its own authentication?

★ **[5. How does short-circuiting work, and when do you use it?](#5-how-does-short-circuiting-work-and-when-do-you-use-it)** <br>What do you have to set when you short-circuit? · Can too much short-circuiting be a problem?

**[6. How do you run middleware only for some requests?](#6-how-do-you-run-middleware-only-for-some-requests)** <br>When is the condition of UseWhen evaluated? · Somebody writes if (app.Environment.IsDevelopment()) around a Use. Is that the same?

#### 3. The order

★ **[7. Why does the order of middleware matter?](#7-why-does-the-order-of-middleware-matter)** <br>UseAuthorization stands before UseAuthentication. Is that a security hole? · How do you protect yourself against an endpoint without a rule? · What happens if the exception handler isn't first? · Where does your own middleware go?

★ **[8. You use WebApplication and never call UseRouting. How does it still work?](#8-you-use-webapplication-and-never-call-userouting-how-does-it-still-work)** <br>Does middleware that I register after MapGet still run? · When do you have to call UseRouting yourself? · What is dangerous about the automatic steps?

**[9. How do you find out which middleware really runs, and in which order?](#9-how-do-you-find-out-which-middleware-really-runs-and-in-which-order)** <br>The order in Program.cs looks right, but something runs before it. What can that be?

#### 4. Routing: the board

★ **[10. How does endpoint routing work, and what was better than before?](#10-how-does-endpoint-routing-work-and-what-was-better-than-before)** <br>Does it get slow with a thousand routes? · Two routes match the same path. Which one wins? · When does a route parameter give 404, and when 400? · And why does GET /carts deliver a page, when only POST exists?

**[11. How do attribute routing and conventional routing differ?](#11-how-do-attribute-routing-and-conventional-routing-differ)** <br>What does MapGroup give you?

**[12. How do you let a health check skip most of the pipeline?](#12-how-do-you-let-a-health-check-skip-most-of-the-pipeline)** <br>What happened to the orders in the last request? · So can nobody switch off a login by accident with it? · Is it a good idea for a busy public endpoint?

#### 5. Writing your own middleware

★ **[13. How do you write custom middleware?](#13-how-do-you-write-custom-middleware)** <br>How does the framework call InvokeAsync, if there's no interface? · How do you pass settings to it?

★ **[14. Why can't middleware take a scoped service in its constructor?](#14-why-cant-middleware-take-a-scoped-service-in-its-constructor)** <br>Does it always show itself in Development? · When do you choose IMiddleware? · Is one object for each request also safe for its fields?

★ **[15. A middleware calls next without await. What happens?](#15-a-middleware-calls-next-without-await-what-happens)** <br>Would the compiler have warned you? · Is 'return next(context)' without async a mistake as well?

**[16. How does one middleware hand something to a later one?](#16-how-does-one-middleware-hand-something-to-a-later-one)** <br>Why not put the tenant into a static AsyncLocal? · Can the later one also give something back?

#### 6. When the response has started

★ **[17. You get "Headers are read-only, response has already started". What is wrong?](#17-you-get-headers-are-read-only-response-has-already-started-what-is-wrong)** <br>Why can't the framework simply wait before sending? · In which order do several OnStarting callbacks run? · What is OnCompleted for?

★ **[18. The access log says 200, but customers report broken downloads. How is that possible?](#18-the-access-log-says-200-but-customers-report-broken-downloads-how-is-that-possible)** <br>How do you design a large export so that this hurts less? · The middleware has a try and catch and writes a friendly JSON error. Why is that worse than nothing here?

#### 7. Reading and changing bodies

★ **[19. You must log request and response bodies for all endpoints. How do you do it?](#19-you-must-log-request-and-response-bodies-for-all-endpoints-how-do-you-do-it)** <br>Legal says: 'We need every change, with old and new values.' Is a body log the answer? · The middleware reads the body with reader.ReadToEnd(). What happens? · A client sends 5 GB. Who protects you?

**[20. After adding an audit middleware, memory rises and the first byte comes late. What do you suspect?](#20-after-adding-an-audit-middleware-memory-rises-and-the-first-byte-comes-late-what-do-you-suspect)** <br>Why does the memory not go down again at once? · Some logged bodies are only strange characters. Why?

#### 8. Errors

★ **[21. How do you handle exceptions in one place?](#21-how-do-you-handle-exceptions-in-one-place)** <br>Why not your own middleware with try and catch? · When would you use an exception, and when a return value? · What if your handler throws an exception itself?

★ **[22. You update to .NET 10, and the error dashboard goes quiet. Has the software become better?](#22-you-update-to-net-10-and-the-error-dashboard-goes-quiet-has-the-software-become-better)** <br>Why did they change it? · How would you have noticed it before production?

**[23. Your error page saves a row in the database. Suddenly, half an order is saved, too. How?](#23-your-error-page-saves-a-row-in-the-database-suddenly-half-an-order-is-saved-too-how)** <br>Does that also help an IExceptionHandler? · Should an error handler write to the database at all?

★ **[24. The client gets a 405 instead of your error page. Why?](#24-the-client-gets-a-405-instead-of-your-error-page-why)** <br>What else follows from the second run?

★ **[25. Your middleware sets a header with the correlation ID. On error answers, it's missing. Why?](#25-your-middleware-sets-a-header-with-the-correlation-id-on-error-answers-its-missing-why)** <br>Do the CORS headers disappear as well? · The most important answer for the ID is the error. Would you have found this without a real error?

**[26. A client closes the browser while your endpoint works. What do you see?](#26-a-client-closes-the-browser-while-your-endpoint-works-what-do-you-see)** <br>Your dashboard shows many 499s. Is that harmless? · Would you cancel a payment when the client leaves? · At every release, a few customers get a 502. Why, and what do you change?

#### 9. MVC filters

★ **[27. Which kinds of filters are there, and in which order do they run?](#27-which-kinds-of-filters-are-there-and-in-which-order-do-they-run)** <br>How do you change the order within one kind? · What happens when a filter sets the Result? · And why did 'action filter out' not appear for the filter that stopped?

★ **[28. How does a filter get its services?](#28-how-does-a-filter-get-its-services)** <br>'Plain' was created only at the beginning. What follows from that? · What does IsReusable do?

★ **[29. Which exceptions does an exception filter not catch?](#29-which-exceptions-does-an-exception-filter-not-catch)** <br>The fifth case is interesting. Why does it reach the middleware? · Then why do exception filters exist at all?

**[30. Your own validation filter never runs. Why?](#30-your-own-validation-filter-never-runs-why)** <br>Where does validation belong in general?

**[31. What is the difference between IActionFilter and IAsyncActionFilter?](#31-what-is-the-difference-between-iactionfilter-and-iasyncactionfilter)** <br>Can an action filter turn an exception into a success?

#### 10. Endpoint filters

★ **[32. How does an endpoint filter differ from an action filter?](#32-how-does-an-endpoint-filter-differ-from-an-action-filter)** <br>When does an endpoint filter run if the input can't be bound? · GetArgument&lt;T>(0) depends on the position. Isn't that fragile? · Do you still write validation filters yourself?

#### 11. Middleware, filter or something else?

★ **[33. When do you use middleware, and when a filter?](#33-when-do-you-use-middleware-and-when-a-filter)** <br>You need to know which endpoint runs, but not its arguments. Does it have to be a filter? · A colleague puts the permission check into an action filter. What do you say? · And if the rule needs the data, such as 'only the owner'?

★ **[34. Where would you put logging, validation and transactions, if a MediatR behaviour or a decorator could do it, too?](#34-where-would-you-put-logging-validation-and-transactions-if-a-mediatr-behaviour-or-a-decorator-could-do-it-too)** <br>Why not one transaction for each request, in a middleware? · How do you keep such rules from being spread over five mechanisms?

**[35. How do you make a write endpoint idempotent in the pipeline?](#35-how-do-you-make-a-write-endpoint-idempotent-in-the-pipeline)** <br>Two requests with the same key arrive at the same moment. What now?

#### 12. Seeing what happens

★ **[36. How do you add a correlation ID to every request?](#36-how-do-you-add-a-correlation-id-to-every-request)** <br>Would you accept an ID from outside? · The trace breaks at the message queue. Why, and what do you do? · Tracing everything is expensive. What do you record?

★ **[37. What do you measure in the pipeline, and where?](#37-what-do-you-measure-in-the-pipeline-and-where)** <br>The average is 80 ms. Customers still complain. What do you look at? · Your timing middleware shows 5 ms, and the client measures 2 seconds. Who is right?

#### 13. In front of your application

★ **[38. After the move behind a load balancer, the browser reports "too many redirects". Why?](#38-after-the-move-behind-a-load-balancer-the-browser-reports-too-many-redirects-why)** <br>Couldn't you just remove the redirection? · Somebody 'fixes' it by clearing KnownProxies and KnownIPNetworks. What is the risk? · There are two proxies, a CDN and a load balancer. What changes?

**[39. What is Kestrel, and do you need a proxy in front of it?](#39-what-is-kestrel-and-do-you-need-a-proxy-in-front-of-it)** <br>What about IIS? · The application runs under /shop behind the gateway. All links are wrong. What do you do?

#### 14. Limits and foreign pages

★ **[40. How do you limit the rate of requests?](#40-how-do-you-limit-the-rate-of-requests)** <br>The limit must hold exactly, over all instances. What then? · Which algorithm do you choose? · Right after the move behind a new proxy, all customers get 429. What is your first guess?

★ **[41. The browser reports a CORS error, but the server log shows 401. What is going on?](#41-the-browser-reports-a-cors-error-but-the-server-log-shows-401-what-is-going-on)** <br>Many articles say that a wrong order also breaks the preflight. Your first case shows 204. Why? · Does CORS protect your API? · UseCors is first, and the browser still reports a CORS error now and then. Where do you look? · When does the browser send a preflight at all? · And against a foreign page that only wants to send something?

**[42. How do you make sure that a request doesn't run for ever?](#42-how-do-you-make-sure-that-a-request-doesnt-run-for-ever)** <br>Which value do you choose? · You set 25 seconds for all endpoints. What breaks?

#### 15. Testing and cost

★ **[43. How do you test middleware?](#43-how-do-you-test-middleware)** <br>What does DefaultHttpContext not show you? · And what does TestServer not show? · Which one test would you write for the security of the pipeline?

★ **[44. What does middleware cost? We have 25 of them.](#44-what-does-middleware-cost-we-have-25-of-them)** <br>Then when does a middleware get expensive? · How do you find the one that is slow?

#### 16. Deciding for a whole system

★ **[45. Fifteen teams need the same behaviour for errors, logs and trace IDs. How do you do it?](#45-fifteen-teams-need-the-same-behaviour-for-errors-logs-and-trace-ids-how-do-you-do-it)** <br>Why not all of it in the gateway? · A team doesn't want your package. What do you do? · You must change the error format. How do you do this without breaking anyone?

★ **[46. Where does authentication belong: gateway or service?](#46-where-does-authentication-belong-gateway-or-service)** <br>Doesn't it cost too much to check twice? · The gateway passes on a header X-User-Id. Can the service trust it?

★ **[47. You serve many customers with one application. How does the pipeline know the tenant?](#47-you-serve-many-customers-with-one-application-how-does-the-pipeline-know-the-tenant)** <br>Is a filter on each query enough protection? · Which tenant does a background job have? · One tenant sends as much as all the others. What do you do?

**[48. You inherit an old ASP.NET application with twelve HTTP modules. How do you move it?](#48-you-inherit-an-old-aspnet-application-with-twelve-http-modules-how-do-you-move-it)** <br>What is the largest risk? · How does a user stay logged in while moving between the two?

**[49. A fault in your shared package has stopped several services. What do you change?](#49-a-fault-in-your-shared-package-has-stopped-several-services-what-do-you-change)** <br>Must every step in the pipeline fail softly?

#### 17. Quick answers to rarer questions

**[50. What were HTTP modules, handlers and OWIN?](#50-what-were-http-modules-handlers-and-owin)**

**[51. What do Startup.Configure and ConfigureServices do?](#51-what-do-startupconfigure-and-configureservices-do)**

**[52. Where do static files belong in the order?](#52-where-do-static-files-belong-in-the-order)**

**[53. What do UseHttpsRedirection and UseHsts do?](#53-what-do-usehttpsredirection-and-usehsts-do)**

**[54. What is the difference between response caching and output caching?](#54-what-is-the-difference-between-response-caching-and-output-caching)**

**[55. Where does response compression go?](#55-where-does-response-compression-go)**

**[56. What is a DelegatingHandler?](#56-what-is-a-delegatinghandler)**

**[57. How do you reach HttpContext in a class deep inside?](#57-how-do-you-reach-httpcontext-in-a-class-deep-inside)**

**[58. Does the pipeline run for SignalR and gRPC as well?](#58-does-the-pipeline-run-for-signalr-and-grpc-as-well)**

**[59. Can a controller itself be a filter?](#59-can-a-controller-itself-be-a-filter)**

**[60. What filters does Razor Pages have?](#60-what-filters-does-razor-pages-have)**

**[61. What does UseDeveloperExceptionPage show, and why never in production?](#61-what-does-usedeveloperexceptionpage-show-and-why-never-in-production)**

**[62. How do you handle a 404 for an API and a page for a website in one application?](#62-how-do-you-handle-a-404-for-an-api-and-a-page-for-a-website-in-one-application)**

**[63. Can middleware change the path?](#63-can-middleware-change-the-path)**

**[64. How do you build a link to another endpoint?](#64-how-do-you-build-a-link-to-another-endpoint)**

**[65. Can you run middleware inside MVC, only for one action?](#65-can-you-run-middleware-inside-mvc-only-for-one-action)**

<!-- /questions -->

## Sources

### Where the questions come from

The number in brackets shows how many questions about this topic were read there.

[Orthogonal Life](https://orthogonallife.blogspot.com/p/middleware.html) (46), [Spot Interview, routing](https://spotinterview.blogspot.com/2024/10/routing-in-net-core.html) (45), [Spot Interview, middleware](https://spotinterview.blogspot.com/2024/10/what-is-middleware-in-aspnet-core.html) (42), [HelpBox](https://www.helpbox.in/2026/09/net-interview-question.html) (32), [Interview Prep, action filters](https://interviewprep.org/asp-net-mvc-action-filter-interview-questions/) (24), [Spot Interview, filters](https://spotinterview.blogspot.com/2024/11/what-are-filters-in-aspnet-core-and-how.html) (23), [Adaface](https://www.adaface.com/blog/dot-net-core-interview-questions) (7), [Second Talent](https://www.secondtalent.com/interview-guide/aspnet-core-developers/) (6), [Tech Interview Prep](https://techinterviewprep.netlify.app/aspnet-core-middleware-interview-questions/) (22), [WeCreateProblems](https://wecreateproblems.com/interview-questions/dot-net-core-interview-questions) (23), [Learnixo, Q81 to Q250](https://learnixo.io/blog/dotnet-interview-senior) (20), [MeetAssist (from interviews)](https://meetassist.io/interview-questions/csharp-dotnet/aspnet-web) (16), [Code with Mukesh, ASP.NET Core](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (15), [Intervue](https://www.intervue.io/interview-questions/dot-net-core-interview-questions/) (15), [Utkrusht](https://utkrusht.ai/blog/net-core-interview-questions) (15), [YogiHosting](https://www.yogihosting.com/aspnet-core-interview-questions/) (14), [Code with Mukesh, Web API](https://codewithmukesh.com/blog/dotnet-webapi-interview-questions/) (12), [C# Stack, pipeline](https://csharpstack.dev/03-aspnetcore/middleware-pipeline.html) (12), [ScholarHat on SlideShare](https://www.slideshare.net/slideshow/asp-net-core-interview-questions-pdf-by-scholarhat-pdf/270252968) (11), [Hyring](https://hyring.com/jobseeker-toolkit/interview-questions/technical/asp-net) (11), [C# Stack, errors](https://csharpstack.dev/03-aspnetcore/problem-details-and-error-handling.html) (10), [Jopr](https://jopr.org/blog/detail/part6-aspnet-core-csharp-interview-questions) (9), [passdotnet](https://passdotnet.netlify.app/aspnet-core-interview-questions) (9), [Copilot Interview](https://copilotinterview.com/blog/asp-net-core-interview-questions) (9), [SharpSkill](https://sharpskill.dev/en/blog/dotnet/aspnet-core-interview-questions-middleware-di-minimal-apis) (9), [C# Stack, endpoint filters](https://csharpstack.dev/03-aspnetcore/endpoint-filters-and-route-groups.html) (8), [Code with Mukesh, filters](https://codewithmukesh.com/blog/filters-in-aspnet-core/) (8), [Code with Mukesh, middleware](https://www.codewithmukesh.com/blog/middlewares-in-aspnet-core/) (8), [PrepStack](https://prepstack.co.in/blog/aspnet-core-senior-interview-questions-middleware-di-kestrel-auth-deep-answers) (8), [coddy](https://coddy.tech/interview-questions/dotnet/aspnet-core) (7), [igmGuru](https://www.igmguru.com/blog/aspnet-core-interview-questions) (7), [Papers Adda](https://papersadda.com/article/asp-net-core-interview-questions-2026/) (6), [Harmeet](https://harmeet773.github.io/notes/dotNet.html) (6), [Khalid Abuhakmeh](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (5), [goodspace](https://goodspace.ai/interview-questions/dotnet) (5), [Skillhives](https://skillhives.in/net-core-interview-questions/) (5), [Indian Techno Era](https://indiantechnoera.blogspot.com/2026/04/aspnet-core-filters-deep-dive.html) (5), [RTSALL](https://rtsall.com/asp-dot-net-mvc/asp-net-interview-questions-answers/) (4), [Dot Net Tutorials](https://dotnettutorials.net/lesson/asp-net-core-experienced-interview-questions-and-answers/) (4), [The Code Forge, middleware](https://thecodeforge.io/csharp/middleware-pipeline-dotnet/) (4), [OctogleHire](https://www.octoglehire.com/interview-questions/aspnet-core) (4), [Join Round Zero](https://joinroundzero.com/interview-questions/aspnet-core) (4), [ByteHide on DEV](https://dev.to/bytehide/net-core-interview-question-answers-4bc1) (3), [Cloudsoft](https://cloudsoftsol.com/blog/dotnet-core-interview-questions-2026) (3), [HelloIntern](https://blog.hellointern.in/aspnet-interview-questions-and-answers-for-10-years-experience-24633) (3), [InterviewBit](https://www.interviewbit.com/dot-net-interview-questions/) (3), [Code with Mukesh, .NET](https://codewithmukesh.com/blog/dotnet-interview-questions/) (3), [Code with Mukesh, system design](https://codewithmukesh.com/blog/dotnet-system-design-interview-questions/) (6), [Code with Mukesh, microservices](https://codewithmukesh.com/blog/microservices-interview-questions-dotnet) (8), [Beetroot](https://beetroot.co/team/18-interview-questions-to-ask-a-senior-net-developer/) (2), [Interview Champ](https://interviewchamp.ai/learn/dotnet-interview-questions-2026) (2), [Learnixo, high priority](https://learnixo.io/blog/dotnet-senior-interview-high-priority) (2), [MentorCruise](https://mentorcruise.com/questions/dotnet/) (2), [Prasad Raju, technical lead](https://medium.com/@mail2prasadraju/interview-questions-for-net-technical-lead-with-angular-ffa7a6c78d50) (2), [Varma on DEV](https://dev.to/varma36a/dotnet-core-interview-questions-56d0) (2), [Oleinic, tech lead](https://oleinicvasea45.medium.com/how-i-structure-a-net-developer-position-interview-as-a-tech-lead-2415451a5a5f) (2), [MindStick, pipeline](https://www.mindstick.com/forum/163318/how-does-the-asp-net-core-request-pipeline-work-and-why-does-middleware-order-matter.md) (1), [MindStick, exceptions](https://www.mindstick.com/forum/163327/how-do-you-handle-exceptions-globally-in-asp-net-core.md) (1), [ExpertHire](https://www.experthire.io/blog/question-bank-csharp) (1), [CG-VAK (report)](https://www.glassdoor.co.in/Interview/explain-Dependency-Injection-in-NET-Core-What-is-Middleware-and-how-does-the-request-pipeline-work-What-are-the-service-QTN_9015494.htm) (1), [NatWest Group, technical lead (report)](https://www.glassdoor.com/Interview/Middlewares-and-Filters-in-Net-core-QTN_4655696.htm) (1), [Teletext, technical lead (report)](https://www.glassdoor.co.uk/Interview/Teletext-Technical-Lead-Interview-Questions-EI_IE38698.0,8_KO9,23.htm) (1), [EPAM Systems, lead engineer (report)](https://www.glassdoor.es/Entrevista/EPAM-Systems-Entrevista-E15544-RVW79434889.htm) (1), [Wipro (report)](https://www.glassdoor.co.in/Interview/Wipro-Interview-E9936-RVW81341276.htm) (1).

Only questions that could be read were counted. The groups and counts were made for this book.

### Technical facts

- [Middleware in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/), [writing your own](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write), and [the version from the container](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/extensibility)
- [Routing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing)
- [Error handling](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling), and [in APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api)
- [Filters in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters), and [in minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/min-api-filters)
- [HTTP logging](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-logging/), and [the built-in metrics](https://learn.microsoft.com/en-us/aspnet/core/log-mon/metrics/built-in)
- [Proxies and load balancers](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer)
- [Rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit), and [request timeouts](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts)
- [CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors)
- [Tests of middleware](https://learn.microsoft.com/en-us/aspnet/core/test/middleware), and [integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [What is new in ASP.NET Core in .NET 11](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/), and [problem details, RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)
- [Source code of ASP.NET Core 11.0.1](https://github.com/dotnet/aspnetcore/tree/v11.0.1/src)

### How the programs were run

All programs ran on 25 December 2026 with the .NET SDK 10.0.405, on a Linux cloud machine. The requests are real HTTP requests to Kestrel on the same machine, except in the tests. A script copied the programs and their output into this book. Long programs are shown only in part. All were run a second time with .NET 11, runtime 11.0.1. The text names the differences: the title of the error answer, the check against foreign pages, and the place of the automatic login steps.

The login in the examples is a pretend one: it believes the header `X-User`. Never use it in a real application. `ShopDb` is a small class that behaves like a `DbContext` where it matters. The times come from one small measurement each and will be different on your computer.

What wasn't tested: IIS, a real proxy or load balancer, a CDN, Kubernetes, SignalR, gRPC, Razor Pages, YARP, Redis, a service mesh, HTTPS certificates and HTTP/3. These parts rest on the documentation, the source code or general experience.

Left out on purpose: login and tokens in depth, the design of a web API, lifetimes in the container in depth, how caching is designed, and the server side of system design. Each of these is a subject of its own.

The workshop picture and the advice on how to answer are teaching decisions. Claude, an AI assistant, researched and helped write this book.
