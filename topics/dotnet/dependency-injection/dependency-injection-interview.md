# Dependency Injection in ASP.NET Core

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

Nearly every .NET interview asks for the difference between transient, scoped and singleton, and nearly everybody can answer. Then the interviewer goes on: "Your singleton needs the database. What happens?", "Why does it work on your computer?", "Who closes it?" This book is built around those follow-ups, with small programs that show what the container really does.

<!-- toc -->

- [Try these first](#try-these-first)
- [How to use this book](#how-to-use-this-book)
- [1. Why dependency injection exists](#1-why-dependency-injection-exists)
  - [1. What is dependency injection, and which problem does it solve?](#1-what-is-dependency-injection-and-which-problem-does-it-solve)
  - [2. What is the difference between inversion of control, dependency injection and dependency inversion?](#2-what-is-the-difference-between-inversion-of-control-dependency-injection-and-dependency-inversion)
  - [3. Which kinds of injection are there, and why is the constructor preferred?](#3-which-kinds-of-injection-are-there-and-why-is-the-constructor-preferred)
  - [4. Does every class need an interface?](#4-does-every-class-need-an-interface)
- [2. The container](#2-the-container)
  - [5. How does the container create an object?](#5-how-does-the-container-create-an-object)
  - [6. What are IServiceCollection and IServiceProvider?](#6-what-are-iservicecollection-and-iserviceprovider)
  - [7. What happens if a service isn't registered?](#7-what-happens-if-a-service-isnt-registered)
  - [8. Why shouldn't you call BuildServiceProvider yourself in Program.cs?](#8-why-shouldnt-you-call-buildserviceprovider-yourself-in-programcs)
- [3. The three lifetimes](#3-the-three-lifetimes)
  - [9. What is the difference between AddTransient, AddScoped and AddSingleton?](#9-what-is-the-difference-between-addtransient-addscoped-and-addsingleton)
  - [10. How do you choose the right lifetime?](#10-how-do-you-choose-the-right-lifetime)
  - [11. Is a singleton thread-safe?](#11-is-a-singleton-thread-safe)
  - [12. How is AddSingleton different from the Singleton pattern or a static class?](#12-how-is-addsingleton-different-from-the-singleton-pattern-or-a-static-class)
- [4. Scopes](#4-scopes)
  - [13. What is a scope, and who creates it?](#13-what-is-a-scope-and-who-creates-it)
  - [14. You need the database in Program.cs, before the first request. How do you do it?](#14-you-need-the-database-in-programcs-before-the-first-request-how-do-you-do-it)
  - [15. A service deep in your code needs the current user. How does it get there?](#15-a-service-deep-in-your-code-needs-the-current-user-how-does-it-get-there)
- [5. When a singleton holds a scoped service](#5-when-a-singleton-holds-a-scoped-service)
  - [16. What happens when a singleton depends on a scoped service?](#16-what-happens-when-a-singleton-depends-on-a-scoped-service)
  - [17. How do you find such mistakes before production, and what does the check not see?](#17-how-do-you-find-such-mistakes-before-production-and-what-does-the-check-not-see)
  - [18. How do you repair a captive dependency?](#18-how-do-you-repair-a-captive-dependency)
- [6. DbContext and background work](#6-dbcontext-and-background-work)
  - [19. Why is a DbContext scoped, and what happens with another lifetime?](#19-why-is-a-dbcontext-scoped-and-what-happens-with-another-lifetime)
  - [20. How do you use a scoped service, such as a DbContext, in a BackgroundService?](#20-how-do-you-use-a-scoped-service-such-as-a-dbcontext-in-a-backgroundservice)
  - [21. An endpoint should show the progress of your BackgroundService. How do you inject the worker?](#21-an-endpoint-should-show-the-progress-of-your-backgroundservice-how-do-you-inject-the-worker)
  - [22. An endpoint starts Task.Run and answers at once. What can go wrong?](#22-an-endpoint-starts-taskrun-and-answers-at-once-what-can-go-wrong)
  - [23. What is IDbContextFactory, and when do you use it?](#23-what-is-idbcontextfactory-and-when-do-you-use-it)
  - [24. What does AddDbContextPool change?](#24-what-does-adddbcontextpool-change)
- [7. Who cleans up?](#7-who-cleans-up)
  - [25. Who disposes the services, and when?](#25-who-disposes-the-services-and-when)
  - [26. How can a transient service cause a memory leak?](#26-how-can-a-transient-service-cause-a-memory-leak)
  - [27. Why is there CreateAsyncScope next to CreateScope?](#27-why-is-there-createasyncscope-next-to-createscope)
- [8. Several implementations, keys and factories](#8-several-implementations-keys-and-factories)
  - [28. You register three classes for the same interface. What do you get?](#28-you-register-three-classes-for-the-same-interface-what-do-you-get)
  - [29. What are keyed services, and when do you use them?](#29-what-are-keyed-services-and-when-do-you-use-them)
  - [30. What is the difference between Add, TryAdd and Replace?](#30-what-is-the-difference-between-add-tryadd-and-replace)
  - [31. One class implements two interfaces. How do you register it so that both give the same object?](#31-one-class-implements-two-interfaces-how-do-you-register-it-so-that-both-give-the-same-object)
  - [32. Your class needs a value that is known only at run time, such as an order number. How do you inject it?](#32-your-class-needs-a-value-that-is-known-only-at-run-time-such-as-an-order-number-how-do-you-inject-it)
  - [33. What must you know about factory registrations?](#33-what-must-you-know-about-factory-registrations)
  - [34. What is an open generic registration?](#34-what-is-an-open-generic-registration)
  - [35. How do you add caching or logging around a service without changing it?](#35-how-do-you-add-caching-or-logging-around-a-service-without-changing-it)
- [9. The options pattern](#9-the-options-pattern)
  - [36. What is the difference between IOptions, IOptionsSnapshot and IOptionsMonitor?](#36-what-is-the-difference-between-ioptions-ioptionssnapshot-and-ioptionsmonitor)
  - [37. Why not simply inject IConfiguration?](#37-why-not-simply-inject-iconfiguration)
  - [38. How do you make sure that a wrong setting is found at the start, and not at night?](#38-how-do-you-make-sure-that-a-wrong-setting-is-found-at-the-start-and-not-at-night)
- [10. Injection in ASP.NET Core](#10-injection-in-aspnet-core)
  - [39. Your middleware needs a scoped service. How do you inject it?](#39-your-middleware-needs-a-scoped-service-how-do-you-inject-it)
  - [40. How do endpoints and controllers get their services?](#40-how-do-endpoints-and-controllers-get-their-services)
  - [41. Why do you use IHttpClientFactory instead of creating an HttpClient?](#41-why-do-you-use-ihttpclientfactory-instead-of-creating-an-httpclient)
- [11. When injection goes wrong](#11-when-injection-goes-wrong)
  - [42. What is the service locator, and why is it called an anti-pattern?](#42-what-is-the-service-locator-and-why-is-it-called-an-anti-pattern)
  - [43. What is a circular dependency, and how do you solve it?](#43-what-is-a-circular-dependency-and-how-do-you-solve-it)
  - [44. A class has twelve constructor parameters. What do you do?](#44-a-class-has-twelve-constructor-parameters-what-do-you-do)
  - [45. When is dependency injection too much?](#45-when-is-dependency-injection-too-much)
- [12. Testing](#12-testing)
  - [46. How does dependency injection make testing easier?](#46-how-does-dependency-injection-make-testing-easier)
  - [47. How do you test that everything is registered correctly?](#47-how-do-you-test-that-everything-is-registered-correctly)
- [13. Inside the container](#13-inside-the-container)
  - [48. What happens inside when a service is requested for the first time?](#48-what-happens-inside-when-a-service-is-requested-for-the-first-time)
  - [49. Does the container make an application slow?](#49-does-the-container-make-an-application-slow)
  - [50. Would you use a different container from the built-in one?](#50-would-you-use-a-different-container-from-the-built-in-one)
- [14. Designing with dependency injection](#14-designing-with-dependency-injection)
  - [51. What is the composition root?](#51-what-is-the-composition-root)
  - [52. Many companies use your application, and each may only see its own data. What does dependency injection have to do with it?](#52-many-companies-use-your-application-and-each-may-only-see-its-own-data-what-does-dependency-injection-have-to-do-with-it)
  - [53. Fifteen teams build services with you. How do you prevent wrong lifetimes everywhere?](#53-fifteen-teams-build-services-with-you-how-do-you-prevent-wrong-lifetimes-everywhere)
  - [54. You publish a package with AddCompanyMessaging() for fifteen teams. What do you watch out for?](#54-you-publish-a-package-with-addcompanymessaging-for-fifteen-teams-what-do-you-watch-out-for)
  - [55. How do you bring dependency injection into an old application full of static classes?](#55-how-do-you-bring-dependency-injection-into-an-old-application-full-of-static-classes)
- [15. Quick answers to rarer questions](#15-quick-answers-to-rarer-questions)
  - [56. Why can you inject ILogger into a singleton?](#56-why-can-you-inject-ilogger-into-a-singleton)
  - [57. How do you register a service only under a condition?](#57-how-do-you-register-a-service-only-under-a-condition)
  - [58. Can you inject Func of T or Lazy of T?](#58-can-you-inject-func-of-t-or-lazy-of-t)
  - [59. How do health checks use dependency injection?](#59-how-do-health-checks-use-dependency-injection)
  - [60. How do you handle logging, validation and other tasks that every service needs?](#60-how-do-you-handle-logging-validation-and-other-tasks-that-every-service-needs)
  - [61. Can you use the container outside ASP.NET Core?](#61-can-you-use-the-container-outside-aspnet-core)
  - [62. Does dependency injection work between microservices?](#62-does-dependency-injection-work-between-microservices)
  - [63. What is new for dependency injection in recent versions of .NET?](#63-what-is-new-for-dependency-injection-in-recent-versions-of-net)
- [16. Practise: read, repair, decide](#16-practise-read-repair-decide)
- [17. The last day before the interview](#17-the-last-day-before-the-interview)
- [All the questions](#all-the-questions)
- [Sources](#sources)

<!-- /toc -->

## Try these first

These are the main questions. Answer each one aloud before you read anything, and mark how it went. Then read only where you were unsure or stuck.

<!-- main -->

- [1. What is dependency injection, and which problem does it solve?](#1-what-is-dependency-injection-and-which-problem-does-it-solve) <br>☐ easy ☐ unsure ☐ stuck
- [2. What is the difference between inversion of control, dependency injection and dependency inversion?](#2-what-is-the-difference-between-inversion-of-control-dependency-injection-and-dependency-inversion) <br>☐ easy ☐ unsure ☐ stuck
- [4. Does every class need an interface?](#4-does-every-class-need-an-interface) <br>☐ easy ☐ unsure ☐ stuck
- [5. How does the container create an object?](#5-how-does-the-container-create-an-object) <br>☐ easy ☐ unsure ☐ stuck
- [7. What happens if a service isn't registered?](#7-what-happens-if-a-service-isnt-registered) <br>☐ easy ☐ unsure ☐ stuck
- [9. What is the difference between AddTransient, AddScoped and AddSingleton?](#9-what-is-the-difference-between-addtransient-addscoped-and-addsingleton) <br>☐ easy ☐ unsure ☐ stuck
- [10. How do you choose the right lifetime?](#10-how-do-you-choose-the-right-lifetime) <br>☐ easy ☐ unsure ☐ stuck
- [11. Is a singleton thread-safe?](#11-is-a-singleton-thread-safe) <br>☐ easy ☐ unsure ☐ stuck
- [13. What is a scope, and who creates it?](#13-what-is-a-scope-and-who-creates-it) <br>☐ easy ☐ unsure ☐ stuck
- [16. What happens when a singleton depends on a scoped service?](#16-what-happens-when-a-singleton-depends-on-a-scoped-service) <br>☐ easy ☐ unsure ☐ stuck
- [17. How do you find such mistakes before production, and what does the check not see?](#17-how-do-you-find-such-mistakes-before-production-and-what-does-the-check-not-see) <br>☐ easy ☐ unsure ☐ stuck
- [18. How do you repair a captive dependency?](#18-how-do-you-repair-a-captive-dependency) <br>☐ easy ☐ unsure ☐ stuck
- [19. Why is a DbContext scoped, and what happens with another lifetime?](#19-why-is-a-dbcontext-scoped-and-what-happens-with-another-lifetime) <br>☐ easy ☐ unsure ☐ stuck
- [20. How do you use a scoped service, such as a DbContext, in a BackgroundService?](#20-how-do-you-use-a-scoped-service-such-as-a-dbcontext-in-a-backgroundservice) <br>☐ easy ☐ unsure ☐ stuck
- [22. An endpoint starts Task.Run and answers at once. What can go wrong?](#22-an-endpoint-starts-taskrun-and-answers-at-once-what-can-go-wrong) <br>☐ easy ☐ unsure ☐ stuck
- [25. Who disposes the services, and when?](#25-who-disposes-the-services-and-when) <br>☐ easy ☐ unsure ☐ stuck
- [26. How can a transient service cause a memory leak?](#26-how-can-a-transient-service-cause-a-memory-leak) <br>☐ easy ☐ unsure ☐ stuck
- [28. You register three classes for the same interface. What do you get?](#28-you-register-three-classes-for-the-same-interface-what-do-you-get) <br>☐ easy ☐ unsure ☐ stuck
- [29. What are keyed services, and when do you use them?](#29-what-are-keyed-services-and-when-do-you-use-them) <br>☐ easy ☐ unsure ☐ stuck
- [32. Your class needs a value that is known only at run time, such as an order number. How do you inject it?](#32-your-class-needs-a-value-that-is-known-only-at-run-time-such-as-an-order-number-how-do-you-inject-it) <br>☐ easy ☐ unsure ☐ stuck
- [36. What is the difference between IOptions, IOptionsSnapshot and IOptionsMonitor?](#36-what-is-the-difference-between-ioptions-ioptionssnapshot-and-ioptionsmonitor) <br>☐ easy ☐ unsure ☐ stuck
- [38. How do you make sure that a wrong setting is found at the start, and not at night?](#38-how-do-you-make-sure-that-a-wrong-setting-is-found-at-the-start-and-not-at-night) <br>☐ easy ☐ unsure ☐ stuck
- [39. Your middleware needs a scoped service. How do you inject it?](#39-your-middleware-needs-a-scoped-service-how-do-you-inject-it) <br>☐ easy ☐ unsure ☐ stuck
- [41. Why do you use IHttpClientFactory instead of creating an HttpClient?](#41-why-do-you-use-ihttpclientfactory-instead-of-creating-an-httpclient) <br>☐ easy ☐ unsure ☐ stuck
- [42. What is the service locator, and why is it called an anti-pattern?](#42-what-is-the-service-locator-and-why-is-it-called-an-anti-pattern) <br>☐ easy ☐ unsure ☐ stuck
- [43. What is a circular dependency, and how do you solve it?](#43-what-is-a-circular-dependency-and-how-do-you-solve-it) <br>☐ easy ☐ unsure ☐ stuck
- [44. A class has twelve constructor parameters. What do you do?](#44-a-class-has-twelve-constructor-parameters-what-do-you-do) <br>☐ easy ☐ unsure ☐ stuck
- [46. How does dependency injection make testing easier?](#46-how-does-dependency-injection-make-testing-easier) <br>☐ easy ☐ unsure ☐ stuck
- [47. How do you test that everything is registered correctly?](#47-how-do-you-test-that-everything-is-registered-correctly) <br>☐ easy ☐ unsure ☐ stuck
- [51. What is the composition root?](#51-what-is-the-composition-root) <br>☐ easy ☐ unsure ☐ stuck
- [53. Fifteen teams build services with you. How do you prevent wrong lifetimes everywhere?](#53-fifteen-teams-build-services-with-you-how-do-you-prevent-wrong-lifetimes-everywhere) <br>☐ easy ☐ unsure ☐ stuck

<!-- /main -->

## How to use this book

### Where the questions come from

This book started with interview questions from 42 sources: lists on websites, articles, question collections on GitHub and public interview reports. Together they hold 269 questions about dependency injection. Many ask the same thing in other words, so they were put together by topic. The table shows in how many sources each topic appears.

| Topic | Sources out of 42 | Chapter |
| --- | --- | --- |
| What dependency injection is, and why we use it | 32 | 1 |
| The three lifetimes, and how to choose | 22 | 3, 4 |
| `DbContext` and background services | 13 | 6 |
| The options pattern | 14 | 9 |
| A singleton that holds a scoped service | 13 | 5 |
| Registering services, and what the container does | 13 | 2, 13 |
| Several implementations, keyed services, factories | 12 | 8 |
| The service locator and circular dependencies | 8 | 11 |
| Testing | 7 | 12 |
| Large applications and design | 5 | 14 |
| Middleware and `HttpClient` | 4 | 10 |

Read these numbers with care. Websites copy from each other, and nobody can promise you which questions will come. Seven of the sources are reports of real interviews. In most of them, the opening question is broad: "What is dependency injection, and how is it implemented in .NET Core?" The deep questions come after your answer. Who disposes a service is asked in only 1 of the sources, but it decides many of the follow-ups, so it has a chapter of its own.

### How a chapter works

Each chapter first explains one idea, usually with a small program and its real output. Then the interview starts. A numbered question comes with an answer that you can **say aloud** in about half a minute. After it come the follow-ups, and each one goes a little deeper than the last.

A star marks a main question. The three boxes below it are for your reviews: answer the question again after one day, after three days and after seven days, and tick the box when it came easily.

**If time is short,** read the first question of chapter 1, then chapters 3 to 7, because most of the difficult follow-ups come from there, and chapter 9 on options. Then do the faults in chapter 16: you see a piece of code and say what is wrong before you read the solution. On the last day, use chapter 17.

### Running the programs

You need to know C# and the basics of a web application. The code is for .NET 10, and the text says where .NET 11 behaves differently. Each complete program can replace the contents of `Program.cs` in a new project that you create with `dotnet new web`. The ones with Entity Framework Core also need the package `Microsoft.EntityFrameworkCore.Sqlite`. A few short pieces show only the lines that matter, and the text says so. The classes stand in one file and have no access modifiers, to keep the examples short.

### The workshop

One picture goes through the whole book: a repair workshop with a **storekeeper**.

A mechanic doesn't build tools. On a card, the mechanic writes what the work needs, and the storekeeper hands it over before the work begins. In .NET, the mechanic is your class, the card is its constructor, and the storekeeper is the **container**. The storekeeper has a **list** of everything that can be asked for. Three kinds of things are on it:

- **Gloves:** a new pair each time somebody asks. That is *transient*.
- **The toolbox of a job:** everybody who works on the same car shares it, and the next car gets another one. That is *scoped*.
- **The compressor:** one for the whole workshop, and everybody uses it at the same time. That is a *singleton*.

The job is a **scope**. In a web application, that's usually one request.

The picture stops being true in one place. A real mechanic can put a pair of gloves back, and somebody else can take them. The container never hands the same transient object out a second time.

## 1. Why dependency injection exists

*Asked in 32 of the 42 sources, more often than anything else*

A shop confirms each order by email:

```csharp
class OrderService
{
    readonly SmtpSender email = new SmtpSender("smtp.example.com");

    public void Place(int id, string customer)
    {
        // ... save the order ...
        email.Send(customer, $"Order {id} is confirmed");
    }
}
```

It works. But the word `new` has decided three things that have nothing to do with orders: *which* class sends the email, *how* it's built, and *how long* it lives. If marketing wants another mail provider, you must change `OrderService`. If you want to test `Place`, a real email goes out. And if ten classes contain this line, there are ten senders and ten places to change.

Here the mechanic builds the tools in the middle of the repair. Let's put the need on the card instead, and let somebody else decide:

```csharp
var email = new RecordingEmail();
var orders = new OrderService(email);

orders.Place(1001, "asha@example.com");

Console.WriteLine(email.Sent.Single());

interface IEmailSender { void Send(string to, string text); }

class OrderService(IEmailSender email)
{
    public void Place(int id, string customer)
    {
        // ... save the order ...
        email.Send(customer, $"Order {id} is confirmed");
    }
}

class RecordingEmail : IEmailSender
{
    public List<string> Sent { get; } = [];
    public void Send(string to, string text) => Sent.Add($"{to}: {text}");
}
```

```text
asha@example.com: Order 1001 is confirmed
```

`OrderService` now says in its constructor what it needs, and somebody outside provides it. That's **dependency injection**, and no container was needed. In the test, somebody provides a `RecordingEmail`, which sends nothing and only remembers. In production, it's the real sender.

What the class needs in order to work is called a **dependency**. The compact form `OrderService(IEmailSender email)` is a primary constructor. It does the same as a normal constructor that stores the parameter.

**Remember:** A class asks for what it needs, and doesn't decide which one it gets, how it's built or how long it lives.

### 1. What is dependency injection, and which problem does it solve?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It means that a class receives the objects it needs from outside, normally through its constructor, instead of creating them. If a class creates them itself, it's tied to one implementation, and it also decides how that object is built and how long it lives. With injection, I can change the implementation in one place, share an object where that's useful, and hand over a fake in a test. In ASP.NET Core, the built-in container creates the objects for me.

**"Isn't that just passing parameters?"**

Technically, yes. What changes is who decides. The class describes a need, and one central place in the application decides how to fulfil it. The container is only a tool that saves me from writing this wiring by hand.

**"What do you pay for it?"**

I can't see at the place of use which implementation runs, so reading the code takes one more step. A mistake in the wiring shows up at run time, and the compiler doesn't report it. And it invites people to put an interface in front of everything. In a small tool with three classes, I'd just use `new`.

**"The code compiles. Can a dependency still be missing?"**

Yes. The compiler checks calls that stand in my code. Here, the container calls the constructor while the program runs, with whatever is on its list. If I forgot a registration, I see it when the object is created, or at the start if I switch on a check for it. Chapter 5 shows this check.

**"Which things would you still create with new?"**

Objects that only carry data, such as an order or a list, and small helpers without dependencies. I inject things that *do* something at a border: a database, a mail server, the clock, another service. The rule of thumb is: would I ever want to replace it or share it?

### 2. What is the difference between inversion of control, dependency injection and dependency inversion?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Inversion of control is the general idea that something outside my class is in charge, for example a framework that calls my code. Dependency injection is one technique for it: objects are handed to my class. The dependency inversion principle is a design rule, the D in SOLID. It says that business code shouldn't depend on technical details, and that both should depend on an abstraction. I can use the technique and still break the rule.

**"Show me how. Injection everywhere, and the principle still broken."**

The order project gets an `ISqlExecutor` with the method `ExecuteQuery(string sql)` injected, and this interface lives in the database project. Everything is injected. But the order project references the database project, and it writes SQL. The dependency still points from the business to the technology.

**"And how do you repair it?"**

I turn it around. The order project defines what it needs in its own words, such as `IOrderStore` with `GetUnpaidOrders`. The database project references the order project and implements it. The side that *uses* an interface should own it, because then it's shaped by the need and not by the tool.

**"Give me inversion of control without dependency injection."**

A minimal API endpoint. I write the method, but I never call it. ASP.NET Core calls it when a request arrives. An event handler is the same.

### 3. Which kinds of injection are there, and why is the constructor preferred?

**Say this:** Through the constructor, through a method, or through a property. I prefer the constructor, because the object is complete from the first moment, the needs are visible in one place, and I can keep them in read-only fields. Method injection fits when only one method needs the service. With property injection, the object can exist without its dependency, and the error comes later, as a null reference.

**"Your class uses a primary constructor. Is the dependency read-only then?"**

No. A parameter of a primary constructor of a class [can be assigned again](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/instance-constructors#primary-constructors) in any method. In practice, people rarely do that by accident. If the team wants the guarantee, I store it in a `readonly` field.

**"Where does ASP.NET Core use method injection?"**

In endpoints of a minimal API, in actions with `[FromServices]`, and in the method `InvokeAsync` of middleware. There it's more than a question of taste: the middleware object lives for the whole application, but its method runs once for each request. Chapter 10 shows why that matters.

**"Does the built-in container support property injection?"**

No. It's on [Microsoft's list of missing features](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines). Blazor components have `[Inject]` for properties, but that's done by Blazor. Other containers, such as Autofac, offer it.

### 4. Does every class need an interface?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** No. The container can register a class by itself. I add an interface where it pays: at a border such as a database or an outside service, when there really are several implementations, or when the real one is too slow or unpredictable for a test. A class that only calculates needs none. An interface costs a file, a step for every reader and one more thing to change.

**"How do you replace the class in a test, then?"**

Often I don't. If `TaxCalculator` takes numbers and returns a number, my test uses the real one. It's fast, and the test proves more. I replace what leaves the process: the payment, the mail, the clock.

**"The class comes from a library, is sealed and has no interface. You need to test code that uses it."**

I write a small class of my own around it, with an interface that has only the methods I need. My code depends on that. As a side effect, the library appears in one place only, so replacing it later is easier.

**"Is one interface with one implementation always wrong?"**

No. At the border between two modules, it says what the other side may use, and the implementation can stay internal. It's suspicious when it copies every public method of a class in the same project, and the tests only check that one method called another.

## 2. The container

*Registration and the container were asked about in 13 of the 42 sources*

Without a container, somebody must write this at the start of the application:

```csharp
var fonts = new PdfFonts();
var db = new ShopDb(connectionString);
var email = new SmtpSender(settings);
var invoices = new InvoiceService(db, fonts);
var orders = new OrderService(db, email, invoices);
```

With 5 classes, that's fine. With 500, it's a program of its own. And it leaves a hard question open: many requests run at the same time. Which of them may share `db`, and who closes it?

The container does this work. It needs two things: a list, and somebody who asks.

```csharp
var services = new ServiceCollection();                    // an empty list
services.AddTransient<IEmailSender, SmtpSender>();         // registration
services.AddTransient<OrderService>();                     // registration

using var provider = services.BuildServiceProvider();      // the container
var orders = provider.GetRequiredService<OrderService>();  // resolution
```

**Registration** adds a line to the list: "If somebody asks for `IEmailSender`, make an `SmtpSender`." Nothing is created. **Resolution** means asking the container for an object. The storekeeper looks at the constructor of `OrderService`, sees that it needs an `IEmailSender`, finds it on the list, creates it first, and then creates `OrderService` with it.

In a web application, `builder.Services` is this list, and `builder.Build()` makes the container. You rarely ask for anything yourself. When a request arrives, ASP.NET Core asks for what your endpoint or controller needs, and the container creates everything below it.

What if a line is missing from the list?

```csharp
var services = new ServiceCollection();
services.AddTransient<OrderService>();        // IEmailSender was forgotten
using var provider = services.BuildServiceProvider();
Console.WriteLine("The container is ready");
try
{
    provider.GetRequiredService<OrderService>();
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

interface IEmailSender;
class OrderService(IEmailSender email);
```

**Predict.** Does it compile? If so, which line fails?

```text
The container is ready
Unable to resolve service for type 'IEmailSender' while attempting to activate 'OrderService'.
```

It compiles, and even the container is created. The error comes only when somebody asks. In a web application, that can be the first customer who opens this one page.

**Remember:** Registration only writes a list. Objects are created when somebody asks.

### 5. How does the container create an object?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** When somebody asks for a type, the container looks for its registration and reads the constructor. For each parameter, it does the same again, so it builds from the bottom up. Then it calls the constructor and returns the finished object. The lifetime decides whether it creates a new object or hands out one that already exists. When I call a method on the object, the container isn't involved any more. It only comes back at the end of the scope, to dispose what it created.

**"The class has two constructors. Which one is called?"**

The one with the [most parameters that the container can provide](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview#constructor-selection-rules). That's a trap: if somebody registers one more service, another constructor can suddenly be used. If two constructors fit and neither contains all the parameters of the other, I get an error about ambiguous constructors. So I give a service exactly one public constructor.

**"What can the container not find out by itself?"**

Values such as a number, a string or an address. For those, I use options, or I register a factory, which is a small function that creates the object: `AddSingleton(sp => new Courier("https://..."))`.

**"Can you change the list after the application has been built?"**

No. In ASP.NET Core, I get the error "The service collection cannot be modified because it is read-only". And with my own `ServiceCollection`, a later line has no effect on a provider that already exists.

### 6. What are IServiceCollection and IServiceProvider?

**Say this:** `IServiceCollection` is the list of registrations. Each entry is a `ServiceDescriptor` with three parts: the type that is asked for, how to create it, and its lifetime. `IServiceProvider` is the finished container that I can ask. I fill the first one at the start, and the framework uses the second one while the application runs.

**"What is the difference between GetService and GetRequiredService?"**

If the type isn't registered, `GetService` returns `null` and `GetRequiredService` throws an exception with the name of the type. I use the second one. Otherwise, the error appears later as a null reference, far away from its cause.

**"I ask for IServiceProvider in my own constructor. Which one do I get?"**

The one of the scope in which my object was created. A scoped or transient service gets the provider of the current request. A singleton gets the root provider, which belongs to the whole application. That's why a singleton that asks its provider for a scoped service has a problem.

### 7. What happens if a service isn't registered?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The application compiles and usually starts. When somebody asks for a class that needs it, the container throws an `InvalidOperationException`: "Unable to resolve service for type A while attempting to activate B". B is the class with the constructor, and A is what's missing. With `ValidateOnBuild`, I get this error at the start instead, for all registered classes at once.

**"Can a class work without the missing service?"**

If the parameter has a default value, the container passes it: `OrderService(IEmailSender? email = null)`. There's no error and no warning. I'd rather register an implementation that does nothing. Then the decision "we send no emails here" is visible on the list.

**"And if I ask for IEnumerable of something that isn't registered?"**

Then I get an empty collection, and no error. This is useful for plug-ins and dangerous for rules. If somebody forgets to register the fraud check, all orders simply pass.

### 8. Why shouldn't you call BuildServiceProvider yourself in Program.cs?

**Say this:** Because it creates a second container, with its own singletons. Somebody needs a service during the registration, builds a provider quickly, and now two caches exist where there should be one. The second container is also never disposed. I use a factory registration instead, because it gets the provider of the real container when that one is ready.

```csharp
var services = new ServiceCollection();
services.AddSingleton<PriceMemory>();

var early = services.BuildServiceProvider();              // a second container
var memory = early.GetRequiredService<PriceMemory>();
services.AddSingleton(new PriceImport(memory));

using var provider = services.BuildServiceProvider();     // the real one
provider.GetRequiredService<PriceImport>().Run();
Console.WriteLine("prices in the shop: " +
    provider.GetRequiredService<PriceMemory>().Count);
```

```csharp
class PriceMemory : List<decimal>;
class PriceImport(PriceMemory memory)
{
    public void Run()
    {
        memory.Add(499);
        Console.WriteLine($"prices after the import: {memory.Count}");
    }
}
```

```text
prices after the import: 1
prices in the shop: 0
```

The import filled one price list, and the shop reads another.

**"How do you repair this one?"**

With one line: `services.AddSingleton<PriceImport>()`. The container sees the constructor and passes its own `PriceMemory`. If I need more control: `AddSingleton(sp => new PriceImport(sp.GetRequiredService<PriceMemory>()))`.

**"Would anything warn you?"**

In an ASP.NET Core project, the analyzer rule [ASP0000](https://learn.microsoft.com/en-gb/aspnet/core/diagnostics/asp0000) reports the call while I compile. I'd turn this warning into an error in the build.

**"But I need a setting during the registration."**

For that, I need no container. `builder.Configuration` can be read directly while I register services.

## 3. The three lifetimes

*Asked in 22 of the 42 sources*

The **lifetime** is the third part of every registration. It answers one question: if somebody asks, do they get a new object or one that's already there?

Two mechanics, one for the brakes and one for the engine, need the same three things. There are two jobs. Each object gets a number when it's created:

```csharp
var services = new ServiceCollection();
services.AddTransient<Gloves>();
services.AddScoped<Toolbox>();
services.AddSingleton<Compressor>();
services.AddTransient<Brakes>();
services.AddTransient<Engine>();
using var provider = services.BuildServiceProvider();

foreach (var job in new[] { "Job A", "Job B" })
{
    using var scope = provider.CreateScope();
    Console.WriteLine(job);
    Console.WriteLine(scope.ServiceProvider.GetRequiredService<Brakes>());
    Console.WriteLine(scope.ServiceProvider.GetRequiredService<Engine>());
}

class Gloves { static int n; public int Id { get; } = ++n; }
class Toolbox { static int n; public int Id { get; } = ++n; }
class Compressor { static int n; public int Id { get; } = ++n; }

class Brakes(Gloves g, Toolbox t, Compressor c)
{
    public override string ToString() =>
        $"  brakes: gloves {g.Id}, toolbox {t.Id}, compressor {c.Id}";
}
class Engine(Gloves g, Toolbox t, Compressor c)
{
    public override string ToString() =>
        $"  engine: gloves {g.Id}, toolbox {t.Id}, compressor {c.Id}";
}
```

**Predict.** How many pairs of gloves, toolboxes and compressors are created?

```text
Job A
  brakes: gloves 1, toolbox 1, compressor 1
  engine: gloves 2, toolbox 1, compressor 1
Job B
  brakes: gloves 3, toolbox 2, compressor 1
  engine: gloves 4, toolbox 2, compressor 1
```

Four pairs of gloves, two toolboxes, one compressor. Everything follows from three rules:

| Lifetime | You get | Typical use |
| --- | --- | --- |
| Transient | a new object each time somebody asks | light helpers without shared data |
| Scoped | the same object within one scope, and another one in the next | `DbContext`, the current user, one unit of work |
| Singleton | the same object for as long as the container lives | caches, `TimeProvider`, clients that are safe for many threads |

The first line is often misunderstood. Here, two services send emails, and the sender is transient:

```csharp
var services = new ServiceCollection();
services.AddTransient<IEmailSender, SmtpSender>();
services.AddTransient<OrderService>();
services.AddTransient<RefundService>();
using var provider = services.BuildServiceProvider();

var orders = provider.GetRequiredService<OrderService>();
orders.Place(1001);
orders.Place(1002);
provider.GetRequiredService<RefundService>().Refund(1001);

interface IEmailSender { void Send(string text); }
class SmtpSender : IEmailSender
{
    static int count;
    readonly int id = ++count;
    public SmtpSender() => Console.WriteLine($"created sender {id}");
    public void Send(string text) => Console.WriteLine($"  sender {id}: {text}");
}
class OrderService(IEmailSender email)
{
    public void Place(int id) => email.Send($"order {id} placed");
}
class RefundService(IEmailSender email)
{
    public void Refund(int id) => email.Send($"order {id} refunded");
}
```

**Predict.** Three emails are sent. How many senders are created?

```text
created sender 1
  sender 1: order 1001 placed
  sender 1: order 1002 placed
created sender 2
  sender 2: order 1001 refunded
```

Two. `OrderService` asked once, in its constructor, and kept what it got. The method `Place` asks nobody. So "transient" doesn't mean a new object for each call or for each email. It means a new one for each **resolution**: each time the container has to fill a constructor parameter or answer a `GetRequiredService`.

One more detail prevents surprises later. "One" always means one for each *registration*. If you register the same class as a singleton twice, for two interfaces, there are two objects.

**Remember:** The lifetime is decided at the moment of asking. After that, the object lives as long as somebody holds it.

### 9. What is the difference between AddTransient, AddScoped and AddSingleton?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** They decide when the container creates a new object. Transient means a new one each time it's resolved. Scoped means one for each scope, and in a web application that's normally the request, so all classes in one request share it. Singleton means one for the whole container, so all requests and threads use the same object. A `DbContext` is typically scoped, a cache is a singleton, and a small helper without state is transient.

**"Two classes in one request need the same transient service. How many objects?"**

Two, because each constructor parameter is a resolution of its own. If both must see the same data, transient is the wrong lifetime.

**"When is a singleton created? At the start?"**

No. It's created when somebody asks for the first time. If that takes long, the first customer waits. Some exist earlier: an instance that I created myself, a singleton that a hosted service or middleware needs in its constructor, and whatever I resolve myself in `Program.cs`.

**"You have three servers. How many singletons?"**

Three. A singleton is one object for each container, so normally one for each process. If a singleton counts orders or holds a lock, that's wrong as soon as there's a second server. Shared data then belongs in the database or in a cache such as Redis.

**"Where exactly does the container keep these objects?"**

Singletons are kept by the root, scoped objects by their scope. A transient object isn't kept at all, with one exception: if it's disposable, the scope remembers it so that it can dispose it later. This exception leads to a memory leak in chapter 7.

### 10. How do you choose the right lifetime?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I ask two questions. Does the object hold data that changes, and who does this data belong to? If it belongs to one request, such as a `DbContext` or the current user, it's scoped. If the whole application shares it, it's a singleton, and it must be safe for many threads. If there's no data, all three work, and I look at what it depends on: a class that uses something scoped must not be a singleton. When I'm unsure, I start with scoped.

**"Why not make everything a singleton? It saves memory."**

Because then every class must be safe for many threads, and none may hold a `DbContext`, not even through another class. The saving is tiny. Creating a small object takes a few nanoseconds, and a database call takes a million of them.

**"Then why not everything transient? That sounds safest."**

It's safe for threads, but nothing is shared. In one request, the order and the stock would each get their own `DbContext`, and one `SaveChanges` would save only half. And if a singleton holds a transient service, that service isn't short-lived any more.

**"Is scoped slower than singleton?"**

A little, because the object must be created once for each request and the scope must look it up. That's far less than a single query costs, so I don't choose a lifetime for this reason. An expensive *constructor* can matter, and then I repair the constructor.

**"A stateless service with only singleton dependencies. Singleton or transient?"**

Both work today, so I think about tomorrow. If the class will stay a pure calculation, a singleton is fine and saves objects. For ordinary business classes, I take neither of the two and stay with scoped. If somebody adds a `DbContext` to the constructor one day, nothing breaks. The price is that a singleton can't use the class. Microsoft also advises [against singletons without a reason](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines).

### 11. Is a singleton thread-safe?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Its creation is. The container makes sure that only one is created, even if fifty requests ask at the same moment. But it does nothing for the code inside. All requests use the same object at the same time, so every field that changes is shared by many threads. My first choice is a singleton without changing data. If it needs some, I use `Interlocked`, a concurrent collection, or I replace the whole object in one step.

```csharp
class OrderCounter
{
    public int Plain;
    public int Safe;
    public void Add()
    {
        Plain++;                            // read, add, write: three steps
        Interlocked.Increment(ref Safe);    // one step
    }
}
```

A million orders are counted in this singleton, from many threads:

```csharp
var services = new ServiceCollection();
services.AddSingleton<OrderCounter>();
using var provider = services.BuildServiceProvider();

Parallel.For(0, 1_000_000, _ =>
{
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<OrderCounter>().Add();
});

var counter = provider.GetRequiredService<OrderCounter>();
var lost = counter.Plain < 1_000_000;
Console.WriteLine($"plain field: {(lost ? "orders lost" : "all")}");
Console.WriteLine($"Interlocked: {counter.Safe:N0}");
```

```text
plain field: orders lost
Interlocked: 1,000,000
```

In one run, 37,636 of a million orders weren't counted. `Plain++` reads, adds and writes. Between the first step and the last, another thread can write its own result, and one of the two is lost.

**"Would scoped solve the counter problem?"**

The error disappears, and so does the counter. Each request would count its own orders from zero. The lifetime must follow the meaning of the data, and this number belongs to the whole shop.

**"Then are scoped services always safe?"**

Only while the request does one thing at a time. If I start two tasks with `Task.WhenAll` in one request, both use the same scoped objects. A `DbContext` fails then, because it allows one operation at a time.

**"You put a lock around it. What do you pay?"**

All requests go through this place one after another. It must be short, and there can be no `await` inside a `lock` statement. If it must contain an `await`, I use a `SemaphoreSlim`. And it still protects only one process.

### 12. How is AddSingleton different from the Singleton pattern or a static class?

**Say this:** The number of objects is the same, but the responsibility is somewhere else. In the pattern, the class itself prevents a second instance, and everybody reaches for `PriceList.Instance`. With `AddSingleton`, it's a normal class with a normal constructor. The container keeps one. So the dependency is visible, a test can create its own, and I can change the lifetime in one line.

**"When is a static class fine?"**

For pure functions: the same input gives the same result, and nothing is stored. `Math.Round` doesn't need to be injected. As soon as it reads a file, the clock or a setting, or stores something, I want an instance.

## 4. Scopes

*Scopes stand behind most questions about lifetimes, which were asked in 22 of the 42 sources*

What is a scope really? Think of the job sheet that the storekeeper starts when a car comes in. It has two columns:

- **Handed out for this job.** If somebody on this job asks for the toolbox, the storekeeper looks here first. If it's there, everybody gets the same one.
- **To put away afterwards.** When the car leaves, the storekeeper goes through this column and cleans up.

A new job gets a new, empty sheet. In .NET, `CreateScope()` starts one, and `Dispose()` finishes it. ASP.NET Core does both for you: it creates a scope when a request arrives and closes it after the response.

The workshop itself has a sheet, too. The container that you build first is the **root**, and it's closed only when the application stops. What happens if you ask the root for something scoped, and what happens with a scope inside a scope?

```csharp
var services = new ServiceCollection();
services.AddScoped<ShopDb>();
using var provider = services.BuildServiceProvider();        // no checks

for (var i = 1; i <= 2; i++)
    Console.WriteLine($"root: ShopDb {provider.GetRequiredService<ShopDb>().Id}");

using (var scope = provider.CreateScope())
{
    var outer = scope.ServiceProvider;
    using var inner = outer.CreateScope();
    Console.WriteLine("outer scope: ShopDb " +
        outer.GetRequiredService<ShopDb>().Id);
    Console.WriteLine("inner scope: ShopDb " +
        inner.ServiceProvider.GetRequiredService<ShopDb>().Id);
}
Console.WriteLine("end of the program");

class ShopDb : IDisposable
{
    static int count;
    public int Id { get; } = ++count;
    public void Dispose() => Console.WriteLine($"  disposed ShopDb {Id}");
}
```

**Predict.** How many `ShopDb` objects are created, and when is each one disposed?

```text
root: ShopDb 1
root: ShopDb 1
outer scope: ShopDb 2
inner scope: ShopDb 3
  disposed ShopDb 3
  disposed ShopDb 2
end of the program
  disposed ShopDb 1
```

The root gave out the same `ShopDb` twice and kept it until the end of the program. So a scoped service from the root is a singleton in practice. And the inner scope didn't see the object of the outer one. Scopes aren't nested, although the code looks like it. Each one is a sheet of its own, directly under the workshop.

**Remember:** A scope remembers what it has handed out, and what it must clean up.

### 13. What is a scope, and who creates it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A scope is the border around one piece of work. It does two things: within it, everybody gets the same scoped objects, and at its end, it disposes what it created. In ASP.NET Core, the framework creates one for each request. But the container knows nothing about HTTP. In a background service, a console application or a test, nobody creates a scope for me, so I do it with `CreateScope` or `CreateAsyncScope`.

**"When does 'scoped' not mean 'per request'?"**

In SignalR, each call of a hub method has its own scope, although the connection stays open. In [Blazor on the server](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection), it's the other way round: the scope lasts as long as the user's session on the server, which is called a circuit, perhaps for hours. That's why a scoped `DbContext` is a bad idea there, and people use a context factory.

**"Can an inner scope use the scoped objects of the outer one?"**

No. The two know nothing about each other. If I create a scope inside a request, for example for a second `DbContext`, then the current tenant or user isn't set there either. I have to pass on what the new scope needs.

**"Two parallel tasks in one request ask for the same scoped service. One object or two?"**

One. The scope makes sure that it's created only once, even then. That's the danger, because both tasks now use one object that usually isn't made for it.

### 14. You need the database in Program.cs, before the first request. How do you do it?

**Say this:** I create a scope myself, resolve the service from it, do the work and close the scope. If I ask `app.Services` directly, I ask the root. In Development, I get the error "Cannot resolve scoped service from root provider". In Production, it works silently, and the `DbContext` lives until the application stops.

```csharp
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
    // ... check or prepare something ...
}
await app.RunAsync();
```

**"Would you run the migrations of the database there?"**

In a small application with one server, that's acceptable. If five copies start together, EF Core [has used a lock since version 9](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying), so only one of them migrates at a time. But the others wait, the old version still runs against the changed tables, and the application needs the right to change them. I prefer a separate step in the release.

### 15. A service deep in your code needs the current user. How does it get there?

**Say this:** I use a scoped class such as `CurrentUser`. Early in the request, middleware or an endpoint filter fills it from the signed-in user. Every class in this request that asks for `CurrentUser` gets the same object. The business code then doesn't know HTTP, and a test simply creates a `CurrentUser`.

**"Why not inject IHttpContextAccessor everywhere?"**

It works, but then my business code depends on the web. Outside a request there's no `HttpContext`, so the same code fails in a background worker or a queue consumer. I use the accessor in one place, at the edge, and pass on my own small type.

**"The accessor is a singleton. How can it know the user of the current request?"**

It has no field with the context. It reads an [`AsyncLocal`](https://github.com/dotnet/aspnetcore/blob/main/src/Http/Http/src/HttpContextAccessor.cs), a value that follows the flow of one request through every `await`. So one accessor can serve all requests. The rule for me is to read `HttpContext` when I need it, and never to store it in a field.

**"A background job needs to know the user, too."**

Then the user's ID must travel in the job's message. The worker creates a scope and fills `CurrentUser` from the message before it resolves anything else. Chapter 14 does the same with tenants.

## 5. When a singleton holds a scoped service

*Asked in 13 of the 42 sources*

One employee of the workshop never goes home: the caretaker. On the first day, the caretaker borrows a toolbox that belongs to a job, and never gives it back. All jobs that need the caretaker now depend on this one toolbox.

A price cache looks like a natural singleton. It loads its prices from the database, so it takes the scoped `ShopDb` in its constructor:

```csharp
var services = new ServiceCollection();
services.AddScoped<ShopDb>();
services.AddScoped<Checkout>();
services.AddSingleton<PriceCache>();
using var provider = services.BuildServiceProvider();        // no checks

for (var request = 1; request <= 2; request++)
{
    Console.WriteLine($"Request {request}");
    using var scope = provider.CreateScope();
    Console.WriteLine(scope.ServiceProvider.GetRequiredService<Checkout>());
    Console.WriteLine(scope.ServiceProvider.GetRequiredService<PriceCache>());
}
Console.WriteLine("The application stops");

class ShopDb : IDisposable
{
    static int count;
    public int Id { get; } = ++count;
    public void Dispose() => Console.WriteLine($"  disposed ShopDb {Id}");
}
class Checkout(ShopDb db)
{
    public override string ToString() => $"  Checkout uses ShopDb {db.Id}";
}
class PriceCache(ShopDb db)
{
    public override string ToString() => $"  PriceCache uses ShopDb {db.Id}";
}
```

**Predict.** Does the cache use the same `ShopDb` as the checkout in request 1? And which one does it use in request 2?

```text
Request 1
  Checkout uses ShopDb 1
  PriceCache uses ShopDb 2
  disposed ShopDb 1
Request 2
  Checkout uses ShopDb 3
  PriceCache uses ShopDb 2
  disposed ShopDb 3
The application stops
  disposed ShopDb 2
```

Many people expect the cache to use `ShopDb` 1, because request 1 created it. It doesn't. A singleton belongs to the whole application, so the container builds it from the root, with everything that it needs. The cache gets number 2, keeps it in every later request, and it's closed only when the application stops.

![Two requests with their own ShopDb, and a singleton that keeps a third one for ever](images/captive.svg)

*Each request has its own context and closes it. The singleton keeps one that no request ever closes.*

This is a **captive dependency**: a short-lived object, held by a long-lived one. The registration still says "scoped", but the object lives as long as its holder.

.NET can find it. Two switches control the checks:

- **`ValidateScopes`** reports scoped services that are held by a singleton or resolved from the root. It looks when a service is first resolved.
- **`ValidateOnBuild`** goes through the whole list when the container is built, and checks that every registered class could be created.

```csharp
var services = new ServiceCollection();
services.AddScoped<ShopDb>();
services.AddSingleton<PriceCache>();
```

```text
no checks: no error
ValidateScopes: error at the first use
ValidateOnBuild: no error
both: error at the start

AggregateException
Cannot consume scoped service 'ShopDb' from singleton 'PriceCache'.
```

Only both together report the mistake at the start. In ASP.NET Core, both are switched on in the Development environment, and off in all others.

**Remember:** Whoever holds an object decides how long it really lives. A singleton turns everything it holds into a singleton.

### 16. What happens when a singleton depends on a scoped service?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The singleton is created once, so its scoped dependency is resolved once, too, from the root. From then on, all requests share this one object. With a `DbContext`, that means errors under load, data that gets old, and memory that grows. This is called a captive dependency. In Development, ASP.NET Core refuses to start and names both classes. In Production, the check is off by default, so the mistake runs.

**"How does it look in production, when there's no error message?"**

On a quiet day, everything works. Under load, random requests fail with "A second operation was started on this context instance before a previous operation completed". In a test with 200 calls at once on a shared `DbContext`, about 190 failed. With one scope for each call, none did, in 20 runs. The memory also grows, because the context remembers every row it has loaded.

**"Do only the calls that use the shared context fail?"**

Not even that is certain. In the first version of the same test, the correct calls ran *after* the wrong ones, and once, two of them failed as well. The misuse had left damaged connections in the pool, and innocent code picked them up. So the error message can point to a class that does everything right.

**"Somebody registers the DbContext as transient, and the error at the start is gone. Is it solved?"**

No. With `AddDbContext`, it isn't even silent: the options of the context stay scoped, so the start still fails. If somebody makes the options transient, too, the check says nothing any more:

```text
only the context is transient: error at the start
context and options are transient: no error
```

That's worse. The cache still gets one context and keeps it for ever. The warning was right, and only the warning was removed.

**"Which lifetime may use which?"**

A service may use everything that lives at least as long as itself. The table shows what becomes of the inner object:

| Holder | Transient inside | Scoped inside | Singleton inside |
| --- | --- | --- | --- |
| Transient | lives as long as the holder | lives until the scope ends | lives as long as the application |
| Scoped | kept for the whole scope | the normal case | the normal case |
| Singleton | kept for ever, no warning | captive, found by the checks | the normal case |

**"Is a transient service in a singleton always wrong?"**

No. It becomes a singleton in practice, and the question is whether it would be safe as one. A formatter without data is fine. A builder that collects text in a list isn't, because all requests write into the same list. The container can't know the difference, so it says nothing.

### 17. How do you find such mistakes before production, and what does the check not see?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I switch on `ValidateScopes` and `ValidateOnBuild` in every environment, so that a wrong registration stops the release and not a customer. But the check only reads constructors. It can't look into factories, it doesn't follow calls of `GetRequiredService`, and it says nothing about a transient service in a singleton. For factories and hidden calls, I start the real application in a test and call the important endpoints. Shared data is a third case. For that, I look at the fields of our singletons, and I test with two customers at the same time.

```csharp
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});
```

A worker without a web server has no `builder.Host`. There, the same two switches go into `ConfigureContainer`:

```csharp
builder.ConfigureContainer(new DefaultServiceProviderFactory(
    new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }));
```

Each of these cases was tried with both switches on:

| Mistake | Found at the start? |
| --- | --- |
| A singleton asks for a scoped service, directly or through a transient one | yes |
| A dependency isn't registered, also with a key | yes |
| Two classes need each other | yes |
| The same mistakes inside a factory, such as `AddSingleton(sp => ...)` | no |
| A class asks an injected `IServiceProvider` for something that's missing | no |
| An unregistered parameter with a default value, or an empty `IEnumerable` | no |
| An open generic class such as `Repository<>` | only if a registered class asks for a closed form, such as `Repository<Order>` |
| A controller that needs something unregistered | only with `AddControllersAsServices` |
| A transient service with data in a singleton | no |

**"Your endpoint test is green. Is the singleton safe now?"**

No. The test calls one endpoint after another, so nobody shares anything at the same moment. It proves that everything can be created. A changing field shows its fault only when two requests overlap. So the test for that sends two customers at once and checks that each one gets their own data.

**"Why is it off in Production by default?"**

It costs a little time at the start, and an application that ran yesterday could refuse to start today. It's a careful default. In a test with 393 registrations, the check at the start took about 10 milliseconds, and the check of scopes made no clear difference for a request. I'd rather pay that than search for the error at night.

**"You switch it on for an old application, and it doesn't start any more. What now?"**

Then it has shown me mistakes that were there before. I don't switch it on in production first. I run the start in the build, collect all messages, repair them, and then switch it on. If something can't be repaired soon, it's written down with an owner and a date.

**"A factory hides a captive scoped service. Is it ever found?"**

When the factory runs. With `ValidateScopes`, `sp.GetRequiredService<ShopDb>()` in a singleton's factory throws "Cannot resolve scoped service from root provider", but only at the first use. That's one reason to prefer `AddSingleton<PriceCache>()` whenever the container can build the class by itself.

### 18. How do you repair a captive dependency?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I first ask whether the class must be a singleton at all. Often nobody decided that, and scoped is right. If it must be one, for example a cache, it shouldn't hold the scoped service. It holds a factory, and creates a scope or a context for each operation. And sometimes the class does two jobs: *keeping* the prices is work for a singleton, and *loading* them is work for a scoped class. Then I split it.

```csharp
class PriceCache(IServiceScopeFactory scopes)
{
    volatile IReadOnlyDictionary<int, decimal> prices =
        new Dictionary<int, decimal>();

    public async Task ReloadAsync()
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
        prices = await db.LoadPricesAsync();     // replaces everything in one step
    }
}
```

**"Why IServiceScopeFactory and not IServiceProvider?"**

In a singleton, both lead to the root, and `provider.CreateScope()` would work. The factory says what I want: I create scopes. With a provider in my hand, the next developer writes `provider.GetRequiredService<ShopDb>()`, and that's the same mistake again.

**"Isn't that the service locator that everybody warns about?"**

It's close. Inside this method, the class does ask the container, and the constructor no longer shows that it needs the database. I accept that at the border where a new scope begins, and nowhere else. If I only need a `DbContext`, `IDbContextFactory<ShopDb>` is better, because the constructor stays honest.

**"While the prices are reloaded, other requests read them. Is that safe?"**

Yes, in this form. The new dictionary is finished before the field points to it, and nobody changes it afterwards. A reader sees the old prices or the new ones, never a mixture. `volatile` makes sure that other threads see the new dictionary, and see it complete. Clearing the old one and filling it again would be wrong.

**"Who calls ReloadAsync, and what does the first customer see?"**

It must not depend on the first customer, whose request would find an empty list. A hosted service loads the prices in `StartAsync`, and the server waits for that. After that, it reloads them with a timer:

```csharp
class PriceLoader(PriceCache cache, ILogger<PriceLoader> log) : BackgroundService
{
    public override async Task StartAsync(CancellationToken stop)
    {
        await cache.ReloadAsync();                 // the server waits for this
        await base.StartAsync(stop);               // starts ExecuteAsync
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(
            TimeSpan.FromMilliseconds(200));       // in the shop: some minutes
        while (await timer.WaitForNextTickAsync(stop))
        {
            try { await cache.ReloadAsync(); }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                log.LogError(e, "Reload failed, the old prices stay");
            }
        }
    }
}
```

In a test, the second load failed. The old prices stayed, and the third load brought the new ones. If the very first load fails, the application doesn't start, and for a shop without prices, I want that.

**"The reload fails for six hours. Who notices?"**

Nobody, if it's only written to the log. The cache remembers when it was last loaded, and a health check or a metric reports it when that's too long ago. How old a price may be is a question for the business, so I ask.

## 6. DbContext and background work

*The lifetime of a `DbContext` and scopes in background services were asked about in 13 of the 42 sources*

The toolbox of a job is a good picture for a `DbContext`. It collects the changes for one car, and `SaveChanges` puts them all in. What happens if it has the wrong lifetime?

The following program runs with each of the three lifetimes. Asha puts a bicycle into her basket and changes her mind, so she never saves. Then Ravi orders a lamp. Two classes work on his order: `Basket` adds the order, and `Stock` adds the reservation and saves.

```csharp
using (var asha = provider.CreateScope())               // Asha changes her mind
    asha.ServiceProvider.GetRequiredService<Basket>().Add("Asha: 1 bicycle");

using (var ravi = provider.CreateScope())               // Ravi pays
{
    var sp = ravi.ServiceProvider;
    sp.GetRequiredService<Basket>().Add("Ravi: 1 lamp");
    sp.GetRequiredService<Stock>().ReserveAndSave("Reserved: 1 lamp");
}
```

```csharp
class Basket(ShopDb db)
{
    public void Add(string text) => db.Rows.Add(new Row { Text = text });
}
class Stock(ShopDb db)
{
    public void ReserveAndSave(string text)
    {
        db.Rows.Add(new Row { Text = text });
        db.SaveChanges();
    }
}
```

**Predict.** Which rows are saved with each lifetime?

```text
ShopDb is Singleton
  saved: Asha: 1 bicycle
  saved: Ravi: 1 lamp
  saved: Reserved: 1 lamp

ShopDb is Transient
  saved: Reserved: 1 lamp

ShopDb is Scoped
  saved: Ravi: 1 lamp
  saved: Reserved: 1 lamp
```

With a **singleton**, Asha's bicycle is saved, although she never confirmed it. Ravi's request saved everything that was in the shared context. This happened with one request after another, without any load. With a **transient** context, the order is lost: `Basket` and `Stock` each got their own context, and only one of them was saved. Nobody saw an error. **Scoped** is right, because everybody in one request shares one context, and nobody else does.

**Remember:** One unit of work, one `DbContext`. In a web request, that's scoped.

### 19. Why is a DbContext scoped, and what happens with another lifetime?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A `DbContext` stands for one unit of work. It remembers the entities it has loaded and the changes, and `SaveChanges` writes them together. In a request, all classes should share it, so scoped fits. As a singleton, it would be shared by all customers: it isn't safe for several threads, one request can save the changes of another, and its memory grows. If it's transient, each class gets its own, and their changes are no longer saved together.

**"Order and stock use the same scoped context. Are their changes one transaction?"**

Only if they're saved by one `SaveChanges`, because EF Core wraps each call in a transaction. If each class calls it for itself, there are two transactions, and the second can fail after the first has succeeded. Then I open a transaction around both, or, better, only one place saves at the end.

**"The memory of the shared context grows. What exactly grows?"**

The change tracker. A context remembers every entity from a normal query, so that it can find changes. In a test, a shared context loaded three pages of 300 prices, and after three requests it remembered 900 rows. In a request, all this disappears at the end. In a singleton, never.

**"You need two queries at the same time in one request. What now?"**

Not with one context. I give each query its own, from an `IDbContextFactory`. Then they're separate units of work, and one `SaveChanges` can't cover both. Before I do that, I'd measure whether it's worth it, because two connections per request also cost something under load.

### 20. How do you use a scoped service, such as a DbContext, in a BackgroundService?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A hosted service is registered as a singleton, and [nobody creates a scope for it](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service). So I can't put the `DbContext` into the constructor. I inject `IServiceScopeFactory` and create a scope for each round of work or each message. In this scope, I resolve the class that does the work. At the end of the round, the scope disposes everything, and the next round starts fresh.

```csharp
class EmailWorker(IServiceScopeFactory scopes, ILogger<EmailWorker> log,
    IHostApplicationLifetime app) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
        for (var round = 1; await timer.WaitForNextTickAsync(stop); round++)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var emails = scope.ServiceProvider
                    .GetRequiredService<PendingEmails>();
                await emails.SendNextAsync(round, stop);
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                Console.WriteLine($"  round {round} failed: {e.Message}");
                log.LogError(e, "Sending failed, trying again in the next round");
            }
            if (round == 3) app.StopApplication();       // only for this example
        }
    }
}
```

`PendingEmails` takes a `ShopDb` in its constructor. In this run, the mail server fails in round 2:

```text
round 1 uses ShopDb 1
  disposed ShopDb 1
round 2 uses ShopDb 2
  disposed ShopDb 2
  round 2 failed: mail server
round 3 uses ShopDb 3
  disposed ShopDb 3
```

Each round has its own context, and the failed round doesn't stop the worker.

**"Why is the scope inside the loop? One scope for the whole worker would be simpler."**

Because then one `DbContext` would live for weeks. It would grow, and it could be poisoned: if one message can't be saved, it stays in the context as a pending change, and every later `SaveChanges` tries it again and fails. Chapter 16 has this fault as a puzzle.

**"What does the catch do there, and why this condition?"**

Without it, an exception ends the worker, and by default it [stops the whole application](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling). The condition lets an exception through only when the application is stopping. I don't filter by `OperationCanceledException`, because a timeout of `HttpClient` is also one, and then a slow partner could stop my worker.

**"Three servers run this worker. What happens?"**

Three workers look for emails, and two of them may take the same one. A scope doesn't help here, because it only separates objects within one process. The worker has to claim a row in the database before it sends, and sending twice must do little harm. I mark the row as sent, and if the mail provider can recognise repeated requests, I pass the number of the row along. Otherwise, a rare second email is the price.

### 21. An endpoint should show the progress of your BackgroundService. How do you inject the worker?

**Say this:** `AddHostedService` registers the worker only as `IHostedService`, so nobody can ask for the class itself. I could register it as a singleton and let the hosted service point to it. But I prefer a third class, such as `ImportProgress`, as a singleton. The worker writes to it, and the endpoint reads it. Then the endpoint can't start or stop the worker, and the two don't know each other.

```csharp
Show("AddHostedService only", s => s.AddHostedService<ImportWorker>());
Show("singleton and hosted service", s =>
{
    s.AddSingleton<ImportWorker>();
    s.AddHostedService<ImportWorker>();
});
Show("one object for both", s =>
{
    s.AddSingleton<ImportWorker>();
    s.AddHostedService(sp => sp.GetRequiredService<ImportWorker>());
});
```

A small test asked for `ImportWorker` and compared it with the worker that the host starts:

```text
AddHostedService only: can't be injected
singleton and hosted service: another object
one object for both: the running worker
```

**"What's wrong with the second version?"**

There are two workers. The host starts one, and the endpoint gets the other, which never runs, so its progress is always zero. It's the detail from chapter 3 again: "one" means one for each registration.

**"What must ImportProgress take care of?"**

It's written by one thread and read by many. One number can be changed with `Interlocked`. If several values belong together, I put them into a small record and replace it in one step. With several servers, each has its own progress, so then it belongs in the database.

### 22. An endpoint starts Task.Run and answers at once. What can go wrong?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The work inside uses services of the request, and the request is over. ASP.NET Core closes the scope after the response, so the `DbContext` is disposed while the task still uses it. The exception is thrown in a task that nobody awaits, so nobody sees it. And if the server restarts, the work is lost. If it must not be lost, I store it and let a background service do it.

```csharp
app.MapPost("/orders/{id}", (int id, ShopDb db) =>
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(300);                // the mail server is slow
        try { Console.WriteLine($"mail for {db.Customer(id)}"); }
        catch (Exception e)
        {
            Console.WriteLine($"background: {e.GetType().Name}");
        }
        finished.SetResult();
    });
    return "Thank you for your order";
});
```

`ShopDb` throws an exception when it's used after `Dispose`, as a real context does:

```text
customer: Thank you for your order
background: ObjectDisposedException
```

The customer reads "Thank you", and the email is never sent.

**"Would it always fail?"**

No, and that's why it's hard to find. If the mail server is fast, the task finishes before the scope is closed. On a developer's computer, it works nearly every time.

**"I inject IServiceScopeFactory and create a scope in the task. Is it good now?"**

The `ObjectDisposedException` is gone, because the new scope belongs to the task. The factory is a singleton, so it stays usable after the request. If I used the request's `IServiceProvider` instead, creating the scope would fail, because this provider is closed. But errors are still invisible, and a restart still loses the work.

**"Then how do you do it right?"**

In the same transaction as the order, I save a row that says "send this email". A `BackgroundService` reads these rows and sends them, each in its own scope. If it fails, the row is still there. This is the outbox pattern. If the worker stops between sending and marking the row, the email goes out a second time. For an email, that's acceptable. For a payment, it isn't, and the other side must recognise the repetition.

### 23. What is IDbContextFactory, and when do you use it?

**Say this:** It creates a `DbContext` when I ask for one, and then I own it and dispose it. I use it when the scope doesn't match the unit of work: in a singleton cache, in Blazor on the server, or for parallel queries. The factory is a singleton by default, so a singleton may hold it, and the constructor shows clearly that this class uses the database.

The registration is `AddDbContextFactory<ShopDb>(...)` instead of `AddDbContext<ShopDb>(...)`. It also registers the context itself as scoped, so the normal classes keep working.

```csharp
class PriceCache(IDbContextFactory<ShopDb> contexts)
{
    volatile IReadOnlyList<Price> prices = [];

    public async Task ReloadAsync()
    {
        await using var db = await contexts.CreateDbContextAsync();
        prices = await db.Prices.AsNoTracking().ToListAsync();
    }
}
```

**"Who disposes this context?"**

I do, with `await using`. The container doesn't know it, because I created it through the factory and didn't resolve it. That's the general rule: whoever creates an object cleans it up.

**"When would you prefer a scope?"**

When the work needs more than the context: a service that uses the `DbContext`, the current tenant and a logger. In a scope, all of them get the same context. With the factory, I'd have to pass the context along by hand.

### 24. What does AddDbContextPool change?

**Say this:** Without a pool, each scope creates a new context. With it, a context goes back into a pool at the end of the scope, is reset, and is used again. This saves some work when there are very many requests. It doesn't share a context between two requests at the same time. But EF Core only resets its own state, so my own fields in the context survive.

`AddDbContext` is replaced by `AddDbContextPool`:

```csharp
using Microsoft.EntityFrameworkCore;

var services = new ServiceCollection();
services.AddDbContextPool<ShopDb>(o => o.UseSqlite("Data Source=pool.db"));
using var provider = services.BuildServiceProvider(validateScopes: true);

using (var acme = provider.CreateScope())
    acme.ServiceProvider.GetRequiredService<ShopDb>().Tenant = "Acme";

using (var birla = provider.CreateScope())
{
    var db = birla.ServiceProvider.GetRequiredService<ShopDb>();
    Console.WriteLine($"a new request, tenant: {db.Tenant ?? "none"}");
}

class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public string? Tenant { get; set; }
}
```

```text
a new request, tenant: Acme
```

The second request belongs to nobody yet, but its context still carries the tenant of the first one.

**"So how do you use a tenant with a pool?"**

I set it each time a context is handed out. Microsoft [describes](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics#managing-state-in-pooled-contexts) a scoped factory that takes a context from the pool and sets the tenant before anybody uses it. A filter that uses a wrong tenant shows one company the data of another, so I'd write a test for exactly this. If the pool doesn't bring a gain that I can measure, I leave it out.

**"Can a pooled context have a scoped service in its constructor?"**

No. The pool creates its contexts from the root. In a test with the checks on, that was an error. Without them, the context got the root's object, which no request had ever filled. It's the captive dependency again, in another costume.

## 7. Who cleans up?

*Disposal was asked about directly in only 1 of the 42 sources, but it stands behind many follow-ups*

Some objects hold something that must be given back: a database connection, a file, a network connection. In .NET, they implement `IDisposable`. The garbage collector doesn't do this work for us. It frees memory when it wants to, and it doesn't know that the database allows only 100 connections.

In the workshop, the storekeeper cleans up everything that the storekeeper handed out. But if you bring your own radio, that's your business:

```csharp
var services = new ServiceCollection();
services.AddSingleton<Compressor>();
services.AddScoped<Toolbox>();
services.AddTransient<Lamp>();
var radio = new Radio();
services.AddSingleton(radio);                 // we created this one ourselves
var provider = services.BuildServiceProvider();

using (var scope = provider.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<Compressor>();
    scope.ServiceProvider.GetRequiredService<Toolbox>();
    scope.ServiceProvider.GetRequiredService<Lamp>();
    scope.ServiceProvider.GetRequiredService<Lamp>();
    scope.ServiceProvider.GetRequiredService<Radio>();
    Console.WriteLine("End of the job");
}
Console.WriteLine("End of the application");
provider.Dispose();

abstract class Thing(string name) : IDisposable
{
    public void Dispose() => Console.WriteLine($"  disposed: {name}");
}
class Compressor() : Thing("compressor (singleton)");
class Toolbox() : Thing("toolbox (scoped)");
class Lamp() : Thing("lamp (transient)");
class Radio() : Thing("radio (created by us)");
```

**Predict.** Five things were handed out. Which are cleaned up at the end of the job, in which order, and what about the radio?

```text
End of the job
  disposed: lamp (transient)
  disposed: lamp (transient)
  disposed: toolbox (scoped)
End of the application
  disposed: compressor (singleton)
```

- The scope works **backwards**. What was created last goes first, because it may still use something that was created before it.
- **Both lamps** were disposed. They're transient, but they're disposable, so the scope wrote them on its sheet.
- The compressor waits for the end of the application.
- **The radio is never disposed.** We created it with `new` and only handed it over, so the container doesn't own it.

**Remember:** Whoever creates an object disposes it. What your factory returns to the container counts as created by the container.

### 25. Who disposes the services, and when?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The container disposes what it has created. Scoped and transient services are disposed at the end of the scope they came from, in a web application after the response. Singletons are disposed when the application stops. If I create an object myself and register that instance, the container leaves it alone, and disposing it is my job. And I never dispose a service that was injected, because others may still use it.

**"What happens if you do dispose an injected service?"**

The next class in the same request gets a closed object. In a test, `Invoicing` wrote `using (db)` around its work, and then `Shipping` failed with an `ObjectDisposedException`. The error shows up in the innocent class, which makes it hard to find.

**"AddSingleton(new Radio()) or AddSingleton(sp => new Radio()). Is there a difference?"**

Yes, in ownership. In the first line, I made the object, so I must dispose it. In the second, the container calls my function and owns the result. It goes further: if a scoped factory always returns the same shared object, the first scope that closes disposes it, and the next request gets a closed one.

**"One Dispose throws an exception. What about the others?"**

That depends on the version. Up to .NET 10, the scope stops there, and the remaining objects aren't disposed. [From .NET 11 on](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions), it goes on with all of them and reports the errors at the end. A test showed both. In any version, a `Dispose` method shouldn't throw.

### 26. How can a transient service cause a memory leak?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** If it's disposable and it's resolved from the root. The container must dispose it one day, so it keeps a reference to it. A scope is closed soon, and the reference disappears. The root is closed only when the application stops. So every object stays in memory, and the garbage collector can't free it, because the container still points to it.

The program resolves 10,000 invoices of about 10 KB each, once from the root and once with a scope for each:

```csharp
static long Measure(bool oneScopeEach)
{
    var services = new ServiceCollection();
    services.AddTransient<InvoicePdf>();
    using var provider = services.BuildServiceProvider();
    var before = GC.GetTotalMemory(forceFullCollection: true);
    for (var i = 0; i < 10_000; i++)
    {
        if (oneScopeEach)
        {
            using var scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<InvoicePdf>();
        }
        else provider.GetRequiredService<InvoicePdf>();
    }
    return (GC.GetTotalMemory(forceFullCollection: true) - before) / 1_000_000;
}
```

```text
from the root:          100 MB
one scope for each PDF: 0 MB
```

**"Who would resolve from the root? I never do that."**

Often nobody does it on purpose. A singleton that has an `IServiceProvider` in its constructor gets the root provider. If it calls `GetRequiredService<InvoicePdf>()` for each message, this is the leak.

**"How would you find it?"**

I take two snapshots of the memory some minutes apart, with `dotnet-gcdump`, and compare which type has grown. Then I ask what holds these objects. If the answer is a list in `ServiceProviderEngineScope`, a scope holds them. Usually it's the root, or a scope that nobody closes. A full dump shows which, because it also contains the value of `IsRootScope`.

**"How do you repair it?"**

I create a scope for each piece of work, or I inject a small factory that creates the object, and dispose it myself with `using`. Microsoft even [advises against](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines) registering disposable services as transient.

**"Is there also a leak with scoped services?"**

Yes, if something that lives longer points to them. The usual case is an event: a scoped `ProductPage` subscribes to an event of a singleton. The scope ends, but the event still holds the page. In a test with 1,000 scopes, the singleton held 1,000 pages afterwards, and no check said a word. The page has to unsubscribe in its `Dispose`.

**"Would it also leak if InvoicePdf weren't disposable?"**

No. Then the container has no reason to remember it. After the caller lets go, the garbage collector can free it.

### 27. Why is there CreateAsyncScope next to CreateScope?

**Say this:** Because some services can only be cleaned up asynchronously. They implement `IAsyncDisposable`, for example to send their last messages. A normal scope is closed with `Dispose`, which can't await anything, so it throws an exception. `CreateAsyncScope` with `await using` can do both. In asynchronous code, I always use it.

```csharp
var services = new ServiceCollection();
services.AddScoped<MessageBus>();
await using var provider = services.BuildServiceProvider();

try
{
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<MessageBus>();
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

await using (var scope = provider.CreateAsyncScope())
{
    scope.ServiceProvider.GetRequiredService<MessageBus>();
}

class MessageBus : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(10);                 // sends the last messages
        Console.WriteLine("The bus is closed");
    }
}
```

```text
'MessageBus' type only implements IAsyncDisposable. Use DisposeAsync to dispose the container.
The bus is closed
```

**"Do I have to think about this in a request?"**

No. ASP.NET Core closes the scope of a request asynchronously. It matters where I create the scope myself: in workers, tests and `Program.cs`.

## 8. Several implementations, keys and factories

*Asked in 12 of the 42 sources, often as "one interface, two classes. What do you get?"*

Before the shop accepts an order, it must pass some rules. Each rule is a small class. What happens if we register two classes for the same interface?

```csharp
var services = new ServiceCollection();
services.AddScoped<IOrderRule, NotEmpty>();
services.AddScoped<IOrderRule, Limit>();
services.AddScoped<OrderChecker>();
using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();

var one = scope.ServiceProvider.GetRequiredService<IOrderRule>();
Console.WriteLine($"one rule: {one.GetType().Name}");
var checker = scope.ServiceProvider.GetRequiredService<OrderChecker>();
Console.WriteLine($"all rules: {string.Join(", ", checker.Names)}");

interface IOrderRule { bool Allows(decimal total); }
class NotEmpty : IOrderRule { public bool Allows(decimal total) => total > 0; }
class Limit : IOrderRule { public bool Allows(decimal total) => total <= 100_000; }

class OrderChecker(IEnumerable<IOrderRule> rules)
{
    public bool Allows(decimal total) => rules.All(r => r.Allows(total));
    public IEnumerable<string> Names => rules.Select(r => r.GetType().Name);
}
```

**Predict.** Is the second registration an error? What does the first line print?

```text
one rule: Limit
all rules: NotEmpty, Limit
```

There's no error. The list simply has two lines for `IOrderRule`. Whoever asks for **one** gets the last one. Whoever asks for `IEnumerable<IOrderRule>` gets **all**, in the order of registration.

That gives us two tools in one. To *replace* something, register it later. To *collect* things, ask for all. A new rule needs one class and one line, and `OrderChecker` never changes.

**Remember:** One: the last registration wins. All: `IEnumerable<T>`.

### 28. You register three classes for the same interface. What do you get?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** If I ask for the interface, I get the last one that was registered, without a warning. If I ask for `IEnumerable` of it, I get all three in the order of registration. So for rules or handlers that should all run, I inject the collection. If I need exactly one, chosen by a fixed name, I use a keyed service. If data decides, such as the payment method of the order, I inject all and let a small class choose.

```csharp
class PaymentChooser(IEnumerable<IPayment> payments)
{
    readonly Dictionary<string, IPayment> byMethod =
        payments.ToDictionary(p => p.Method);

    public IPayment For(string method) =>
        byMethod.TryGetValue(method, out var payment)
            ? payment
            : throw new NotSupportedException($"No payment for '{method}'");
}
```

**"Why not a switch in the order service?"**

Because then the order service must know all payment methods and change with each new one. Here, each class says itself which method it handles. The choice is in one place and easy to test, and an unknown method gives a clear error. For two cases that never change, a `switch` is fine.

**"All implementations are created although I need only one. Is that a problem?"**

Usually not, because constructors should be cheap. If one is expensive, that's the first thing to repair. If it can't be avoided, a keyed service creates only the one I ask for. Then the choosing class calls `GetRequiredKeyedService`, and no other class does.

**"The order of the rules matters. Do you rely on the order of registration?"**

The container keeps it, but I wouldn't build business logic on it. Somebody sorts the lines in `Program.cs` one day, and the discount is calculated before the tax. If the order matters, I make it visible, for example with a property `Order` that I sort by.

### 29. What are keyed services, and when do you use them?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Since .NET 8, a registration can have a key. So I can register two payments for the same interface, one as "card" and one as "upi", and a class asks for the one it needs with `[FromKeyedServices("upi")]`. I use it when the choice is fixed when I write the code. For example, refunds always go through UPI, or the report uses the read-only database. If the choice depends on data, I prefer a class that chooses.

```csharp
var services = new ServiceCollection();
services.AddKeyedScoped<IPayment, CardPayment>("card");
services.AddKeyedScoped<IPayment, UpiPayment>("upi");
services.AddScoped<Refunds>();
using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();
var sp = scope.ServiceProvider;

Console.WriteLine(sp.GetRequiredService<Refunds>().Pay(499));
Console.WriteLine(sp.GetRequiredKeyedService<IPayment>("card").Pay(499));
var unnamed = sp.GetService<IPayment>();                // asks without a key
Console.WriteLine($"without a key: {unnamed?.Pay(499) ?? "nothing"}");

interface IPayment { string Pay(decimal amount); }
class CardPayment : IPayment { public string Pay(decimal a) => $"card pays {a}"; }
class UpiPayment : IPayment { public string Pay(decimal a) => $"UPI pays {a}"; }

class Refunds([FromKeyedServices("upi")] IPayment payment)
{
    public string Pay(decimal amount) => $"refund: {payment.Pay(amount)}";
}
```

```text
refund: UPI pays 499
card pays 499
without a key: nothing
```

**"The last line prints 'nothing', although two payments are registered. Why?"**

Because keyed and normal registrations are separate. Whoever asks without a key finds only registrations without a key. If one of them should be the default, I register it a second time without a key.

**"What are the disadvantages?"**

The key is a string in the constructor of my class, so the class knows something about the wiring again. A typing error is found at run time, or at the start with `ValidateOnBuild`. I use constants for the keys. And if I call `GetRequiredKeyedService` all over the code, it's a service locator with labels.

**"Did anything change since .NET 8?"**

Yes, two details. At first, a parameter with `[FromKeyedServices]` silently got the normal service if the key was missing. [Since .NET 9, and in .NET 8 since 8.0.9](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/9.0/non-keyed-params), it's an error. And in .NET 10, asking for one service with `KeyedService.AnyKey`, the special key that stands for "every key", [throws an exception](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/10.0/getkeyedservice-anykey).

### 30. What is the difference between Add, TryAdd and Replace?

**Say this:** `Add` always adds a line, even if there's one already. `TryAdd` adds it only if nothing is registered for this interface. That's for libraries: they offer a default and respect what the application has chosen. `TryAddEnumerable` also looks at the class, so a list can grow, but the same class isn't added twice. `Replace` removes the first registration of the interface and adds the new one.

```csharp
services.TryAddScoped<IOrderRule, NotEmpty>();        // added: nothing was there
services.TryAddScoped<IOrderRule, Limit>();           // ignored: IOrderRule exists
services.TryAddEnumerable(
    ServiceDescriptor.Scoped<IOrderRule, Limit>());   // added: a new class
services.TryAddEnumerable(
    ServiceDescriptor.Scoped<IOrderRule, Limit>());   // ignored: already there
Show();

services.Replace(ServiceDescriptor.Scoped<IOrderRule, Strict>());
Show();

void Show() => Console.WriteLine(
    string.Join(", ", services.Select(d => d.ImplementationType!.Name)));
```

```text
NotEmpty, Limit
Limit, Strict
```

**"Look at the second line of the output. What's strange?"**

`Replace` removed only the **first** registration. `Limit` is still there. If I want to be sure that only mine is left, I use `RemoveAll<IOrderRule>()` and then add mine.

**"The application registers its own class after the library's TryAdd. Who wins?"**

Whoever asks for one gets the application's class, because it's the last. But both are on the list, so `IEnumerable` returns both. `TryAdd` only sees what was registered before it.

### 31. One class implements two interfaces. How do you register it so that both give the same object?

**Say this:** If I register the class for each interface, I get two objects, even as a singleton, because each registration has its own. So I register the class itself once, and let both interfaces point to it with a small factory. Then there's one object for each scope.

```csharp
Show("two registrations", services =>
{
    services.AddScoped<IOrderReader, OrderStore>();
    services.AddScoped<IOrderWriter, OrderStore>();
});
Show("one object behind both", services =>
{
    services.AddScoped<OrderStore>();
    services.AddScoped<IOrderReader>(sp => sp.GetRequiredService<OrderStore>());
    services.AddScoped<IOrderWriter>(sp => sp.GetRequiredService<OrderStore>());
});
```

```text
two registrations: same object? False
  Dispose was called 2 times
one object behind both: same object? True
  Dispose was called 3 times
```

**"Dispose was called three times on one object?"**

Yes, on .NET 10. The container remembers the object once for each registration that returned it. In the same test on .NET 11, `Dispose` was called once. So in every version, it should be safe to call `Dispose` twice.

### 32. Your class needs a value that is known only at run time, such as an order number. How do you inject it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I don't put the value into the container. Services go into the constructor, and data goes into the method: `Export(orderId)`. If the object really must be created with the value, I inject a small factory. It gets the services from the container and the value from the caller. `ActivatorUtilities.CreateInstance` helps, because it fills the remaining parameters from the container.

```csharp
class InvoiceExport(int orderId, PdfFonts fonts) : IDisposable
{
    public string Describe() => $"invoice-{orderId}.pdf with the font {fonts.Name}";
    public void Dispose() => Console.WriteLine("the export is closed");
}

class InvoiceExports(IServiceProvider provider)
{
    public InvoiceExport For(int orderId) =>
        ActivatorUtilities.CreateInstance<InvoiceExport>(provider, orderId);
}
```

`exports.For(1001)` returned this:

```text
invoice-1001.pdf with the font Inter
the export is closed
```

**"Who disposes the export?"**

The caller, with `using`. An object from `ActivatorUtilities` isn't known to the container.

**"InvoiceExports takes an IServiceProvider. Isn't that a service locator?"**

A factory is one of the places where I accept it, because creating objects is its job. The provider doesn't leave this class. The rest of the code sees only `InvoiceExports`, and its name says what it does.

### 33. What must you know about factory registrations?

**Say this:** `AddScoped(sp => new ...)` lets me create the object in my own code. The lifetime works as always, and the container disposes the result. The price is that the check at the start can't look inside. A missing service or a scoped one in a singleton is found only when the factory runs. So I use it only if the container can't build the object by itself.

**"Can the factory be async?"**

No. The container [resolves synchronously](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines), and `.Result` inside a factory blocks and can end in a deadlock. If something must be loaded asynchronously, a hosted service does it in `StartAsync`, or the class has an async method that loads it at the first call.

**"A singleton's factory throws once, because the network was down. Is it broken for ever?"**

No. The failed object isn't stored. In a test, the second request ran the factory again and got the object. That's different from a `Lazy<Task<T>>` that I write myself, because it stores the failed task. You'll meet that in chapter 16.

### 34. What is an open generic registration?

**Say this:** One line for a whole family of types. I register `IRepository<>` with `Repository<>`, and when somebody asks for `IRepository<Order>`, the container fills in `Order`. A registration for one closed type can still replace it. ASP.NET Core does the same: `ILogger<>` is registered once, and each class gets its own `ILogger<T>`.

```csharp
var services = new ServiceCollection();
services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped<IRepository<Customer>, AuditedCustomers>();
using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();
var sp = scope.ServiceProvider;
Console.WriteLine(sp.GetRequiredService<IRepository<Order>>());
Console.WriteLine(sp.GetRequiredService<IRepository<Customer>>());

record Order;
record Customer;
interface IRepository<T>;
class Repository<T> : IRepository<T>
{
    public override string ToString() => $"Repository for {typeof(T).Name}";
}
class AuditedCustomers : Repository<Customer>
{
    public override string ToString() => "Repository for Customer, with an audit";
}
```

```text
Repository for Order
Repository for Customer, with an audit
```

**"What is the trap?"**

The check at the start skips the open form, because it can't know the types. A mistake in `Repository<>` is reported only if some registered class asks for a closed form in its constructor.

### 35. How do you add caching or logging around a service without changing it?

**Say this:** With a decorator. It's a class that implements the same interface and holds the original one inside. It does its extra work and passes the call on. The callers notice nothing. The built-in container has no method for it, so I write a factory: the interface returns the decorator, and the decorator gets the real class.

```csharp
services.AddScoped<SqlPrices>();
services.AddSingleton<PriceMemory>();
services.AddScoped<IPrices>(sp => new CachedPrices(
    sp.GetRequiredService<SqlPrices>(), sp.GetRequiredService<PriceMemory>()));

class CachedPrices(IPrices inner, PriceMemory memory) : IPrices
{
    public decimal Get(int product) => memory.GetOrAdd(product, inner.Get);
}
```

Two requests ask for the same price, and only the first one reaches the database:

```text
  asks the database
Request 1: price 499
Request 2: price 499
```

**"Which lifetime does the decorator have, and why?"**

Scoped, because it holds the scoped `SqlPrices`. Only the memory behind it is a singleton. If I made the decorator a singleton, it would capture the database context. And the check at the start wouldn't tell me, because all this happens inside a factory.

**"The price changes. When does the customer see it?"**

In this short version, never, because nothing is removed from the memory. A real cache needs a limit for the age of an entry, or the change must remove it. `IMemoryCache` can do the first. The decorator is also a good place for it, because neither the shop nor the database class has to know.

**"You need logging around caching around the database, for forty services. Still by hand?"**

No. Forty factories are forty places to get the order wrong. The library Scrutor adds a `Decorate` method to the built-in container, and Autofac and others have it built in. I'd also ask whether the task really belongs around each service, or in one place that all calls pass anyway, such as middleware.

## 9. The options pattern

*Asked in 14 of the 42 sources*

In the workshop, there's a notice board with settings: "Free delivery from 500 rupees." Some mechanics read it once, in the morning. Some read it once for each job. And some look up every time.

The **options pattern** turns a section of the configuration into a class, and offers these three ways of reading it. The shop changes the limit from 500 to 900 while the application runs, and one request is still in progress:

```csharp
using Microsoft.Extensions.Options;

var settings = new ConfigurationBuilder()
    .AddInMemoryCollection([new("Shipping:FreeFrom", "500")]).Build();
var services = new ServiceCollection();
services.AddOptions<ShippingOptions>().Bind(settings.GetSection("Shipping"));
using var provider = services.BuildServiceProvider();

Show("before");
using var request = provider.CreateScope();
var snapshot = request.ServiceProvider
    .GetRequiredService<IOptionsSnapshot<ShippingOptions>>();
Console.WriteLine($"a request starts, snapshot {snapshot.Value.FreeFrom}");

settings["Shipping:FreeFrom"] = "900";
settings.Reload();

Show("after ");
Console.WriteLine($"the same request, snapshot {snapshot.Value.FreeFrom}");

void Show(string when)
{
    using var scope = provider.CreateScope();
    var sp = scope.ServiceProvider;
    var fixedOnes = sp.GetRequiredService<IOptions<ShippingOptions>>();
    var perScope = sp.GetRequiredService<IOptionsSnapshot<ShippingOptions>>();
    var current = sp.GetRequiredService<IOptionsMonitor<ShippingOptions>>();
    Console.WriteLine($"{when}: IOptions {fixedOnes.Value.FreeFrom}, " +
        $"Snapshot {perScope.Value.FreeFrom}, " +
        $"Monitor {current.CurrentValue.FreeFrom}");
}

class ShippingOptions { public decimal FreeFrom { get; set; } }
```

**Predict.** Which of the three show 900 after the change? And what does the request that started before it see?

```text
before: IOptions 500, Snapshot 500, Monitor 500
a request starts, snapshot 500
after : IOptions 500, Snapshot 900, Monitor 900
the same request, snapshot 500
```

- `IOptions` read the board once and never again.
- `IOptionsMonitor` always shows the current value.
- `IOptionsSnapshot` reads the value at its first use in a scope, and then keeps it. This request had already read 500, so it keeps 500 until its end, and the next one sees 900.

| Inject | Registered as | Use it when |
| --- | --- | --- |
| `IOptions<T>` | singleton | the setting doesn't change while the application runs |
| `IOptionsSnapshot<T>` | scoped | each request needs one consistent, current value |
| `IOptionsMonitor<T>` | singleton | a singleton or a background service needs the current value |

**Remember:** `IOptions` once, `Snapshot` once per request, `Monitor` always now.

### 36. What is the difference between IOptions, IOptionsSnapshot and IOptionsMonitor?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `IOptions` is a singleton and keeps the value from its first use. `IOptionsSnapshot` is scoped: it calculates the value once for each request, so it sees changes, and it stays the same during a request. `IOptionsMonitor` is a singleton that always gives the current value and can tell me when it changes. For fixed settings, I use `IOptions`. In a singleton that must see changes, it has to be the monitor.

**"Why can't a singleton use the snapshot?"**

Because the snapshot is scoped, and that's the captive dependency from chapter 5. With the checks on, the application doesn't start. Without them, the singleton keeps the first snapshot for ever, so it never sees a change.

**"You read CurrentValue twice in one method. What can happen?"**

The setting can change between the two lines. Then I calculate the first half with the old value and the second half with the new one. So I read it once into a variable, and use that for the whole operation.

**"You have two payment providers with the same settings class. How do you configure them?"**

With named options. I register the class twice, each time with a name and its own section, and read it with `Get`:

```csharp
builder.Configuration["Payment:Card:Url"] = "https://cards.example.com";
builder.Configuration["Payment:Upi:Url"] = "https://upi.example.com";
foreach (var name in new[] { "Card", "Upi" })
    builder.Services.AddOptions<PaymentOptions>(name)
        .BindConfiguration($"Payment:{name}");

var options = host.Services.GetRequiredService<IOptionsMonitor<PaymentOptions>>();
Console.WriteLine($"Card: {options.Get("Card").Url}");
Console.WriteLine($"Upi: {options.Get("Upi").Url}");
Console.WriteLine($"without a name: '{options.CurrentValue.Url}'");
```

`Get` exists on the monitor and on the snapshot. Plain `IOptions` knows only the options without a name, and in this test those were empty.

**"You changed the setting in production, and nothing happens. Why?"**

Perhaps the class uses `IOptions`. Or the source can't be reloaded: environment variables are read at the start, and only sources such as JSON files [report changes](https://learn.microsoft.com/en-us/dotnet/core/extensions/options). In containers and on network drives, even the file messages can be missing. And if the value was copied into a field in a constructor of a singleton, no interface helps.

### 37. Why not simply inject IConfiguration?

**Say this:** Because then the class can read everything, and nobody sees which settings it needs. The names are strings, so a typing error gives null at run time. With an options class, I have types, default values and a check at the start. And in a test, I write `Options.Create(new EmailOptions { ... })` and need no configuration.

**"Should business classes know IOptions at all?"**

I can avoid it. I can register the finished value: `AddSingleton(sp => sp.GetRequiredService<IOptions<EmailOptions>>().Value)`. The class then asks for `EmailOptions` only. It loses the ability to see changes, so I do that only for fixed settings.

### 38. How do you make sure that a wrong setting is found at the start, and not at night?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I bind the section to a class, add rules, for example with data annotations, and call `ValidateOnStart`. Then the application checks the settings when it starts and stops with a clear message. Without `ValidateOnStart`, the rules run only when somebody reads the options for the first time, and that can be the first customer who pays by card.

```csharp
builder.Services.AddOptions<EmailOptions>()
    .BindConfiguration("Email")
    .ValidateDataAnnotations()
    .ValidateOnStart();

class EmailOptions
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; }
}
```

With the port set to 0:

```text
The application doesn't start:
DataAnnotation validation failed for 'EmailOptions' members: 'Port' with the error: 'The field Port must be between 1 and 65535.'.
```

**"The new version doesn't start in production because of this. Isn't that worse?"**

No, if the release is built for it. The old version keeps running until the new one is healthy, so no customer notices. The other choice is a version that starts and fails with every payment.

**"The settings are valid at the start. Somebody breaks them while the application runs. What happens?"**

The rules run again when the options are created again. In a test, the port was changed to 0 and reloaded. The reload itself threw an exception, and after that, `CurrentValue` of the monitor threw an `OptionsValidationException`. So a wrong change can break a running application. For important settings, I'd rather change them through a release, with a check in the pipeline.

**"Can the check ask a server, for example whether the key is accepted?"**

Up to .NET 10, the check is synchronous. .NET 11 adds [asynchronous validation](https://learn.microsoft.com/en-gb/dotnet/core/compatibility/extensions/11/async-options-validation-sync-access) that runs with `ValidateOnStart`. After a later change, the options are created synchronously, so I'd keep at least one normal rule beside it. I'd use it with care: if the other server is down, my application can't start either. For that, a health check is often the better place. This feature wasn't tried for this book.

**"Data annotations are on a nested class. Are they checked?"**

Not by themselves. Only the outer class is checked, unless I mark the property with `[ValidateObjectMembers]`, or `[ValidateEnumeratedItems]` for a list.

## 10. Injection in ASP.NET Core

*Middleware and `HttpClient` were asked about in 4 of the 42 sources*

The framework creates most objects in a web application, and not all of them follow your registrations. The most famous case is middleware. A middleware class is built **once**, when the application starts, although you never registered it as a singleton. It's like the caretaker in chapter 5.

Here, middleware finds out who the customer is and writes the name into the scoped `CurrentCustomer`. There are two versions. One takes it in the constructor, the other in the method:

```csharp
class InConstructor(RequestDelegate next, CurrentCustomer customer)
{
    public Task InvokeAsync(HttpContext http)
    {
        customer.Name = http.Request.Query["name"]!;
        return next(http);
    }
}
class InMethod(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext http, CurrentCustomer customer)
    {
        customer.Name = http.Request.Query["name"]!;
        return next(http);
    }
}
```

The endpoint answers "hello" and the name from its own `CurrentCustomer`. Asha and Ravi call it, one after the other.

**Predict.** What does the endpoint answer with the first version?

```text
CurrentCustomer in the constructor
  Asha: hello (nobody)
  Ravi: hello (nobody)
  Development: Cannot resolve scoped service 'CurrentCustomer' from root provider.
CurrentCustomer in InvokeAsync
  Asha: hello Asha
  Ravi: hello Ravi
```

With the constructor in Production, nobody is greeted by name. The middleware got one `CurrentCustomer` from the root and wrote the names into it. The endpoint got the object of its request, which is empty. In Development, the application doesn't even start. With the parameter in `InvokeAsync`, the object comes from the current request, and all is well.

**Remember:** Constructor of middleware: once for the application. Parameters of `InvokeAsync`: for each request.

### 39. Your middleware needs a scoped service. How do you inject it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** As a parameter of `InvokeAsync`. A conventional middleware class is created once at the start, so everything in its constructor lives as long as the application. The method runs for each request, and its parameters are resolved from the scope of that request. The constructor may only take `next` and services that are safe as singletons, such as a logger.

**"Can middleware be created for each request?"**

Yes, if it implements [`IMiddleware`](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/extensibility). I register the class as scoped or transient, and ASP.NET Core resolves it for each request. Then scoped services can stand in the constructor.

**"What else must you not do in conventional middleware?"**

Store something about the request in a field. The object is shared by all requests, so one customer overwrites the data of another. Data about the request belongs in a local variable, in `HttpContext.Items` or in a scoped service.

### 40. How do endpoints and controllers get their services?

**Say this:** In a minimal API, the services are parameters of the handler. In a controller, they go into the constructor, or into an action with `[FromServices]`. In both cases, ASP.NET Core resolves them from the scope of the request before my code runs. If one is missing, a controller answers with a 500. In a minimal API, the missing service can even be mistaken for the body of the request. The check at the start usually finds neither.

**"In a minimal API, how does ASP.NET Core know that a parameter is a service?"**

It asks the container whether the type is registered. If a class such as `Discount` isn't, a POST endpoint takes it for the [body of the request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding). This can be dangerous. In a test, a class `Discount` wasn't registered, and a caller sent `{"percent": 90}`:

```csharp
app.MapPost("/pay", (Discount discount) => $"you save {discount.Percent} percent");
app.MapPost("/pay-safely", (
    [Microsoft.AspNetCore.Mvc.FromServices] Discount discount) =>
        $"you save {discount.Percent} percent");
```

```text
/pay: 200 you save 90 percent
/pay-safely: 500
```

In the first endpoint, the caller filled in our service and got 90 percent. With `[FromServices]`, the call fails, and the log names the missing type.

**"Why does the check at the start miss a controller?"**

By default, controllers aren't on the container's list. ASP.NET Core creates them itself and only takes their parameters from the container. With `AddControllersAsServices()`, they're registered, and `ValidateOnBuild` checks them, too.

### 41. Why do you use IHttpClientFactory instead of creating an HttpClient?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A new `HttpClient` for each call opens new connections, and closed ones block their ports for a while. Under load, the server runs out of ports. One client for ever can miss that the address behind a name has changed. The factory solves both: the clients are cheap and short-lived, and the expensive handlers behind them are shared and renewed, by default [every two minutes](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory).

**"Which ways are there to use the factory?"**

Mainly three. I can call `CreateClient()` for a plain client. I can give a configuration a name and call `CreateClient("courier")`. Or I register a **typed client**: a class of my own that gets a ready `HttpClient` in its constructor.

```csharp
builder.Services.AddHttpClient<PaymentClient>(
    http => http.BaseAddress = new Uri("https://pay.example.com"));
```

I prefer the typed one, because the address and the calls are together in one class. Around each client, I can also put **message handlers**. They are like middleware for outgoing calls, for example to add a header.

**"You inject a typed client into a singleton. What happens?"**

A typed client is transient, so it becomes captive and keeps its first handler. Up to .NET 8, it could miss that an address had changed. [Since .NET 9](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/9.0/default-handler), the default handler also renews its connections by itself, because so many people had made this mistake. I still don't rely on it: in a singleton, I inject `IHttpClientFactory` and create a client for each operation.

**"Your message handler needs the current customer. Can you inject it?"**

Not as it looks. The factory creates handlers in [a scope of their own](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory), and they serve several requests. So the handler gets a different `CurrentCustomer` from the request. This doesn't cause an error, and the checks are silent. Chapter 16 has it as a puzzle.

## 11. When injection goes wrong

*The service locator and circular dependencies were asked about in 8 of the 42 sources*

A mechanic stands on a ladder in the middle of the work and calls to the storekeeper: "I need a drill!" Perhaps there is one. If not, the work stops halfway. The card said only "I need the storekeeper", so nobody could see in advance what was missing.

In code, it looks like this:

```csharp
class OrderService(IServiceProvider provider)
{
    public void Place(int id)
    {
        var db = provider.GetRequiredService<ShopDb>();
        // ... two pages later ...
        var email = provider.GetRequiredService<IEmailSender>();
    }
}
```

It's called a **service locator**. The class still doesn't create its tools, but it hides which ones it needs. The constructor lies: it says "a provider", and means a database and a mail server. The check at the start sees nothing, and a test must build a container to find out by trial what the class asks for.

**Remember:** The constructor is the honest list of what a class needs. Problems with that list are problems of the design, so don't hide the list.

### 42. What is the service locator, and why is it called an anti-pattern?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The class gets the container itself and asks it for what it needs, instead of naming its dependencies in the constructor. That hides them. I must read the whole class to know what it uses, a missing registration is found only when that line runs, and each test needs a container. With constructor injection, the compiler tells me in every test what's missing.

**"But you use IServiceScopeFactory in workers. Isn't that the same?"**

It's the same technique in a place where it's justified. At the start of a unit of work, somebody has to create a scope and ask for the first object. The framework does it for requests, and I do it in a worker. The rule is: infrastructure may ask the container, business code may not.

**"How do you clean up a project that has it in a hundred classes?"**

Class by class. I put the services that are asked for into the constructor and delete the provider. Often the constructor then has ten parameters. That isn't a new problem. It was hidden before, and now I can see which class to split.

### 43. What is a circular dependency, and how do you solve it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A needs B to be created, and B needs A. The container can't start with either of them, so it throws an exception that shows the circle. The quick fix is to ask later, with `Lazy<T>` or the provider. The error is gone, but the two classes still depend on each other. I look for what both need, and move it into a third class, or I let one of them announce an event.

```csharp
class Orders(Payments payments);
class Payments(Orders orders);
```

```text
A circular dependency was detected for the service of type 'Orders'.
Orders -> Payments -> Orders
```

**"Give me an example of the third class."**

`Payments` needs `Orders` only to read the total. So I create `OrderTotals`, which reads totals. `Orders` uses `Payments`, `Payments` uses `OrderTotals`, and the circle is open. It's often a sign that one class had two jobs.

**"Is Lazy ever acceptable?"**

As a bridge in an old system, with a note that says why. It works at run time: the built-in container doesn't know `Lazy<T>`, so I have to register it with a factory. But now there's a new trap: if one of the constructors uses the other object at once, I'm back in the circle.

**"Two factories ask for each other. What does the container say?"**

On .NET 10, nothing. In a test with two singletons, both checks were on, and the first resolution never came back. The container can't see the circle, because it's in my code. .NET 11 reported it as a circular dependency when the service was resolved. If an application hangs at the start, that's one of the things I look for.

### 44. A class has twelve constructor parameters. What do you do?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I take it as a sign that the class does too much. Dependency injection didn't cause that, but it made it visible. I look at which methods use which parameters. Usually there are groups, such as four parameters for prices and three for messages, and each group is a class of its own. Then the big class has three dependencies with good names.

**"A colleague puts the twelve into one class 'OrderServices' and injects that. Good?"**

No. That only hides the number. The class still depends on twelve things, and now other classes start to use this bag, too. A new class is good if it has behaviour of its own, such as `PriceCalculation.For(order)`. A bag with twelve properties has none.

**"Is there a limit that you use in reviews?"**

No fixed number. At five or six I start to ask. A class that coordinates a process can have more than one that calculates something. A logger and the options don't say much about the design, so I don't count them.

**"The constructor also loads data from the database. What do you say?"**

A constructor should only store what it gets. If it loads data, creating the object is slow, it can't be async, and an error there looks like a problem of the container. Every class that needs this one waits, even if it never uses the data. I move it into a method, or into the `StartAsync` of a hosted service.

### 45. When is dependency injection too much?

**Say this:** When it costs more than it gives. A script of 100 lines needs no container. Data objects, simple calculations and helpers of one class can be created with `new`. I also stop when there's an interface for each class, a factory for each interface, and I need five files to follow one call. The goal is code that's easy to change. If injection makes that harder, I leave it out.

**"Can you use the pattern without the container?"**

Yes. In a small tool, `Program.cs` creates the objects and passes them to constructors. It's sometimes called pure dependency injection. The compiler checks everything, and I can add a container when the list gets long, without changing the classes.

**"Your team injects every small helper. How do you discuss it?"**

I take one concrete class and ask: which second implementation do we expect? What would we replace in a test? If the answer is "none" and "nothing", the interface has no job. I'd remove it in this place and see whether anybody misses it. A rule for all doesn't convince as much as one simpler class.

## 12. Testing

*Asked in 7 of the 42 sources, mostly as "how does injection help with testing?"*

"The delivery fee is 49, on Sundays 99." How do you test the Sunday, if today is Friday? If the class calls `DateTime.Now`, you can't. Time is a dependency, like a database. .NET has a class for it, `TimeProvider`:

```csharp
var monday = new FixedTime(DateTimeOffset.Parse("2026-12-21T09:00Z"));
var sunday = new FixedTime(DateTimeOffset.Parse("2026-12-27T09:00Z"));

Console.WriteLine($"Monday: {new DeliveryFee(monday).Amount}");
Console.WriteLine($"Sunday: {new DeliveryFee(sunday).Amount}");

class DeliveryFee(TimeProvider time)
{
    public decimal Amount =>
        time.GetLocalNow().DayOfWeek == DayOfWeek.Sunday ? 99 : 49;
}

class FixedTime(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
```

```text
Monday: 49
Sunday: 99
```

No container and no library was needed, only a class that says what it depends on. In production, `TimeProvider.System` is registered as a singleton. Microsoft also offers a ready-made `FakeTimeProvider` whose clock you can move forward.

There are two kinds of tests, and they answer different questions:

- **Tests of one class** ask: is the logic right? You create the class yourself and hand over what it needs.
- **Tests of the application** ask: is it wired correctly? They use the real container with the real registrations, and replace only what's outside, such as the payment service.

**Remember:** Unit tests don't need a container. Tests of the wiring need the real one.

### 46. How does dependency injection make testing easier?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The class receives its dependencies, so a test can hand over others: a fake payment that charges nobody, or a clock that shows Sunday. I just call the constructor. I don't need a container for that, and I avoid one in unit tests. If it's hard to create a class in a test, because it needs nine things, the test is telling me something about the design.

**"Do you use a mocking library or write fakes by hand?"**

Both work. For a border that many tests use, such as the mail sender, I like a small fake written by hand, because it can remember what was sent and all tests share it. A mocking library is quick for one special case, such as "the second call fails". I try to check the result, and not that method A called method B, because such a test breaks with every change inside.

**"What do you do with a private dependency that the class creates itself?"**

If it only calculates, it stays there, and I test it through the class. If it goes outside, it's a hidden dependency. Then I move it into the constructor. In an old class with many callers, I can keep a second constructor for a while that passes in the real one. I register the class with a factory then, so that it's clear which constructor the container uses.

### 47. How do you test that everything is registered correctly?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I start the real application in a test with `WebApplicationFactory` and call each important endpoint once. That uses the real `Program.cs`, so a missing registration, a mistake in a factory or a wrong setting shows up. I replace only what must not be called in a test, such as the payment service. The environment is Development by default, so the checks of the container run, too.

```csharp
class FakePayments : IPayments
{
    public Task<string> PayAsync(int order) => Task.FromResult($"paid {order}");
}
```

```csharp
public class ShopTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    readonly HttpClient client = factory.WithWebHostBuilder(web =>
        web.ConfigureTestServices(services =>
        {
            services.RemoveAll<IPayments>();
            services.AddScoped<IPayments, FakePayments>();
        })).CreateClient();

    [Fact]
    public async Task An_order_can_be_paid()
    {
        var answer = await client.PostAsync("/orders/1001", null);
        Assert.Equal("paid 1001", await answer.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_refund_page_answers() =>
        (await client.GetAsync("/refunds")).EnsureSuccessStatusCode();
}
```

In this application, somebody forgot to register what `/refunds` needs:

```text
Failed ShopTests.The_refund_page_answers
  Response status code does not indicate success: 500 (Internal Server Error).

Failed: 1, Passed: 1
```

The order was paid by the fake, and the missing registration was found before a customer could find it.

**"Why RemoveAll? The last registration wins anyway."**

It wins only for somebody who asks for one. If a class asks for `IEnumerable<IPayments>`, it gets the real one *and* the fake. In a small test of this, `AddScoped` alone returned `CardPayment, FakePayment`. A test that charges a real card is worse than no test. So I remove the real one first.

**"What about the database in such a test?"**

I use the real database engine in a container, because a replacement in memory behaves differently: it has other rules for transactions, collations and constraints. The test of the wiring can share one database. For the injection, I only replace the connection string.

**"Do these tests make unit tests unnecessary?"**

No. They're slower, and if one fails, I know *that* something is wrong but not where. I use a few of them for the wiring and the important paths, and many small ones for the rules of the business.

## 13. Inside the container

*Containers themselves were compared in only 2 of the 42 sources, but "how does it work?" is a favourite follow-up*

"Write a simple container" sounds like a hard task, and it's twenty lines. Try it before you read on: a method `Add` that remembers which class belongs to an interface, and a method `Get` that creates it with everything it needs.

```csharp
var box = new TinyContainer();
box.Add<IEmailSender, SmtpSender>(keep: true);
box.Add<OrderService, OrderService>(keep: false);

var first = box.Get<OrderService>();
var second = box.Get<OrderService>();
Console.WriteLine($"same service? {ReferenceEquals(first, second)}");
Console.WriteLine($"same sender?  {ReferenceEquals(first.Email, second.Email)}");

class TinyContainer
{
    readonly Dictionary<Type, (Type Implementation, bool Keep)> list = [];
    readonly Dictionary<Type, object> kept = [];

    public void Add<TService, TImplementation>(bool keep)
        where TImplementation : TService =>
        list[typeof(TService)] = (typeof(TImplementation), keep);

    public T Get<T>() => (T)Get(typeof(T));

    object Get(Type service)
    {
        if (kept.TryGetValue(service, out var existing)) return existing;
        if (!list.TryGetValue(service, out var entry))
            throw new InvalidOperationException($"{service.Name} isn't registered");

        var constructor = entry.Implementation.GetConstructors().Single();
        var arguments = constructor.GetParameters()
            .Select(p => Get(p.ParameterType)).ToArray();
        var created = constructor.Invoke(arguments);
        if (entry.Keep) kept[service] = created;
        return created;
    }
}

interface IEmailSender;
class SmtpSender : IEmailSender;
class OrderService(IEmailSender email) { public IEmailSender Email => email; }
```

```text
same service? False
same sender?  True
```

The heart is the line with `Select(p => Get(p.ParameterType))`. To create one object, `Get` calls itself for each parameter.

The real container does the same and adds what's missing here: scopes, disposal, safety for many threads, a search for circles, collections, generic types, and speed.

**Remember:** Look at the constructor, get each parameter in the same way, then create the object.

### 48. What happens inside when a service is requested for the first time?

**Say this:** The container makes a plan. It finds the last registration for the type, chooses the constructor with reflection, and does the same for each parameter. It keeps this plan, so the reflection is needed only once for each type. Then it follows the plan: singletons from the root, scoped ones from the scope, transient ones new. After a few calls, it turns the plan into compiled code in the background, and from then on, it's nearly as fast as `new`.

**"How does your small container behave with a circle?"**

It calls itself until the stack is full, and the process ends. The real one remembers which types it's working on right now. If one of them appears again, it stops and shows the circle.

**"And if two threads ask for the same singleton at the same time?"**

My small one could create two, and a `Dictionary` that is changed by two threads can break. The real one takes a lock for this singleton: the first thread creates it, and the second waits for the result.

**"What changes with Native AOT?"**

There, no code can be generated at run time. The container [follows its plan each time](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceProvider.cs) instead of compiling it. The rules for lifetimes are the same. That's from the source code and wasn't tried for this book.

### 49. Does the container make an application slow?

**Say this:** Hardly ever. In a small measurement, one object took about 16 nanoseconds with `new` and about 27 with the container. For eight connected objects, it was 99 and 111. A database call of one millisecond is a million nanoseconds. What can be slow is my own code in constructors, or a very large tree of objects that's created for each request although it's rarely needed.

**"The first request after a release takes two seconds. The container?"**

Probably a constructor. A singleton is created at the first request, and if it loads all products, that customer waits. And so do all others who come at the same time:

```text
loaded in the constructor: first requests 2.1 s, 2.1 s, 2.1 s
loaded before the start: first requests 0.0 s, 0.0 s, 0.0 s
```

In the first case, a singleton needed two seconds in its constructor. Three customers came at the same moment, and all three waited. In the second case, a hosted service loaded the data in `StartAsync`, and the server waits for that. It doesn't wait for `ExecuteAsync` of a `BackgroundService`.

**"So you move everything to the start?"**

Only what every request needs. The start gets longer, and the platform must know when the application is ready, for example with a readiness check. If the product service is down, I also have to decide: don't start, or start without the data.

### 50. Would you use a different container from the built-in one?

**Say this:** For most applications, the built-in one is enough. It's fast, everybody knows it, and all libraries work with it. It leaves out some features on purpose: child containers with their own extra registrations, property injection, decorators, lifetimes of my own, and registering all classes by a rule. If the team really needs one of these and works around it every week, I look at Autofac, Simple Injector or a similar one. "We've always used it" isn't a reason.

**"How hard is it to change the container?"**

At the edge, it's easy: `UseServiceProviderFactory` with the factory of the other container. The registrations in `builder.Services` keep working. It gets hard when business code uses features of the container, such as its attributes or its own types. So I keep the container in the registration code.

**"You only want to register all classes that end with 'Handler'."**

For that, I don't need another container. Scrutor adds such a scan to the built-in one, or I write ten lines with reflection. I'm careful, though: with a scan, I can't search for the line that registers a class. And a class that somebody adds by accident is registered, too.

## 14. Designing with dependency injection

*Large applications and design were asked about in 5 of the 42 sources, and at staff level these follow-ups decide*

An application with 30 classes has a clear `Program.cs`. With 600 classes and five teams, it has 900 lines, and every team changes it. Somebody uses an internal class of another module, because the container gives it out without asking.

The place where everything is connected is called the **composition root**. In ASP.NET Core, it's `Program.cs` and the methods that it calls. It's the only place that knows all parts, and the only place that should know the container. That gives you a quick test for any code base: search for `IServiceProvider`. Every hit outside the registration code needs a good reason.

To keep it readable, each module registers itself:

```csharp
public static class BillingRegistration
{
    public static IServiceCollection AddBilling(this IServiceCollection services)
    {
        services.AddScoped<IInvoices, InvoiceService>();   // public for others
        services.AddScoped<TaxCalculator>();                 // internal
        services.AddScoped<IInvoiceStore, SqlInvoiceStore>();  // internal
        return services;
    }
}
```

`Program.cs` then reads like a table of contents: `AddOrders()`, `AddBilling()`, `AddShipping()`.

**Remember:** One place connects everything. All other code only says what it needs.

### 51. What is the composition root?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It's the one place where the application is put together: which class stands behind which interface, and with which lifetime. In ASP.NET Core, that's `Program.cs` with the registration methods of the modules. Everything else only names its needs in constructors. So I can change an implementation, run a test with a fake, or even replace the container, without touching the business code.

**"There are 500 registrations. How do you organise them?"**

One extension method for each module, in the project of that module, such as `AddBilling()`. The team that owns the module owns the method. Inside, only the interface for others is public, and the classes are `internal`. The methods use `TryAdd` if the application should be able to override something.

**"Does the container protect the borders between modules?"**

No. It has one common list, and whoever knows a type can ask for it. The borders come from the compiler, with `internal` and separate projects, and from a test that fails when one project references another that it shouldn't.

**"One team replaces a registration of another by accident. How do you notice?"**

The last one wins, silently, so the order in `Program.cs` decides. In a test, I can go through `builder.Services` and report every interface of our own that is registered twice without being meant as a collection. The check is cheap, and it finds the problem in the build.

### 52. Many companies use your application, and each may only see its own data. What does dependency injection have to do with it?

**Say this:** The current company, the tenant, is a scoped service. Early in the request, middleware sets it from the signed-in user. The `DbContext` is scoped, too, and uses it to filter every query. The danger is every singleton: a cache without the tenant in its key, or a captive `DbContext`, can show one company the data of another. So wrong lifetimes are a security problem here.

```csharp
foreach (var message in new[] { ("Acme", 1), ("Birla", 2), (null, 3) })
{
    var (tenant, id) = message;
    await using var scope = scopes.CreateAsyncScope();
    if (tenant is not null)
        scope.ServiceProvider.GetRequiredService<CurrentTenant>().Set(tenant);
    try
    {
        var invoices = scope.ServiceProvider.GetRequiredService<Invoices>();
        Console.WriteLine(invoices.Find(id));
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"invoice {id}: {e.Message}");
    }
}

class CurrentTenant
{
    string? name;
    public string Name =>
        name ?? throw new InvalidOperationException("No tenant is set");
    public void Set(string tenant) => name = tenant;
}
```

This worker handles three messages, and the third has no tenant:

```text
invoice 1: found for Acme
invoice 2: found for Birla
invoice 3: No tenant is set
```

**"Why do you throw an exception instead of returning null?"**

Because an empty tenant must never mean "all tenants". If somebody forgets to set it, I want an error that everybody sees. A query without a filter gives a result that looks fine and is a data leak.

**"There are twenty workers. How do you make sure that each one sets the tenant?"**

I don't leave it to twenty places. One shared class opens the scope, sets the tenant from the message, and calls the handler. A handler can't be started in another way. Then I test this one class.

**"One tenant wants a different tax calculation. A child container for each tenant?"**

I'd avoid that. Containers for each tenant cost memory, and their singletons exist many times. I'd use a normal class that chooses the calculation by tenant, like the payment chooser in chapter 8. If tenants differ in nearly everything, separate deployments may be more honest.

### 53. Fifteen teams build services with you. How do you prevent wrong lifetimes everywhere?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I don't rely on a document, because rules only help if they work by themselves. The shared template switches on both checks in every environment. Each service has one test that starts the application and calls its endpoints. That covers wrong registrations. Shared data can't be found by a tool so easily, so every new singleton gets one question in the review: what changes in it, and who shares it? How a team structures its classes is its own business, because a mistake there hurts nobody else.

**"The template only reaches new services. What about the forty that exist?"**

I put the checks into the shared package that all services already use, first as a report: a test in the build lists the problems and fails nothing. Then we start with the services where mixed data would hurt customers most. After a date that everybody knows, the check fails the build. The package has an owner, and that owner helps the teams instead of only sending them a list.

**"A team says the check breaks their service and they have no time."**

Then the check has found something, and I look at it with them. If it's harmless, they can turn it off for a while, with a reason, an owner and a date. If it's a `DbContext` in a singleton, I'd show them what it does under load, because then it isn't a matter of style.

**"How do you know that it helped?"**

I count. How many services run with the checks on? How many incidents came from shared state or wrong lifetimes in the last half year, and how many before? If the number doesn't change, the problem was somewhere else, and I should stop spending time on it.

### 54. You publish a package with AddCompanyMessaging() for fifteen teams. What do you watch out for?

**Say this:** Nobody should be surprised by it. It registers its defaults with `TryAdd`, so an application can choose something else. Its settings are an options class that's checked at the start. It never builds a provider, and it never replaces a service of the application silently. Only a few types are public. And the documentation says for each of them which lifetime it has and whether it may be used from several threads.

**"In the next version, you change a service from transient to singleton. Is that a breaking change?"**

Yes, although everything still compiles. A team may keep data in a field of the object, because each class had its own. Now all requests share it. The other direction also hurts: if a singleton becomes scoped, every singleton of the teams that uses it fails at the start, or keeps it silently. So a lifetime is a part of the contract, and a change needs a new major version.

**"A team needs a behaviour that your package doesn't have. What do you offer?"**

An interface that they can implement and register before they call my method. I'd rather have two or three such places on purpose than twenty switches. If five teams replace the same part, my default is wrong, and I change that instead.

### 55. How do you bring dependency injection into an old application full of static classes?

**Say this:** Step by step, and where we work anyway. I take one static class that hurts, usually because it can't be tested. I write a normal class with a constructor and move the logic there. The static method stays for a while and only calls the new class, so the 300 callers still work. New code uses the constructor. When the last caller is gone, I delete the static method.

**"What's the risk in between?"**

There are two ways to do the same thing, and people copy the old one. The static bridge must also get its object from somewhere, so it's a service locator for that time. I mark it as obsolete, so that the compiler warns about new uses, and I set a date for the end.

**"The new class needs the DbContext. Which one does the static method use?"**

That's the hard part, and I don't like any of the answers. From the root, it's a captive context. With a new scope for each call, its changes are no longer saved together with the request. As a bridge, the static method can take the services of the current request through `IHttpContextAccessor`, and it fails outside a request. So I begin with static classes that need nothing scoped, and for the others I change the callers first.

**"The static class has a dictionary that all requests change. What do you watch out for?"**

It's shared state that perhaps nobody has noticed. If I register the new class as scoped, each request gets an empty dictionary, and the behaviour changes. As a singleton, it behaves as before, including its threading problems. So first I find out what the dictionary is for, and then I choose the lifetime.

## 15. Quick answers to rarer questions

These were asked rarely, or they need only a short answer.

### 56. Why can you inject ILogger into a singleton?

**Say this:** Because loggers are singletons themselves and are made for use from many threads. `ILogger<T>` is registered once as an open generic, and each class gets one with its own name.

### 57. How do you register a service only under a condition?

**Say this:** `Program.cs` is normal code, so an `if` is enough: in Development a fake mail sender, otherwise the real one. That decides once, at the start. If a feature flag can change while the application runs, I register both and let a small class choose for each call.

**"What's the danger of the if?"**

The branch for production never runs on my computer. So I have a test that builds the application with the production settings.

### 58. Can you inject Func of T or Lazy of T?

**Say this:** Not without help. The built-in container doesn't provide them, and other containers do. I can register a factory: `AddTransient(sp => new Lazy<Report>(sp.GetRequiredService<Report>))`. I need it rarely, for something expensive that most requests don't use.

### 59. How do health checks use dependency injection?

**Say this:** A health check is a class with a constructor, such as one that takes the `DbContext`. I register it with `AddCheck<T>()`, and it's created with a scope for each check. So it can use scoped services, and it tests the same wiring as the application.

### 60. How do you handle logging, validation and other tasks that every service needs?

**Say this:** For everything that belongs to the request, middleware or an endpoint filter is enough. For work around single services, I use decorators. Some teams send every action through a mediator, one object that finds the right handler and can run extra steps around it. I choose the simplest place that sees all the calls I need, because each layer makes the path harder to follow.

### 61. Can you use the container outside ASP.NET Core?

**Say this:** Yes. It's a normal package, `Microsoft.Extensions.DependencyInjection`. In a worker or a console application, `Host.CreateApplicationBuilder` gives me the same configuration, logging and services. The difference is that nobody creates scopes for me.

### 62. Does dependency injection work between microservices?

**Say this:** No. It connects objects inside one process. For another service, I inject a client that hides the call. But I don't hide that it's a network call: it can be slow or fail, so its methods are async, they take a cancellation token, and there's a time limit.

### 63. What is new for dependency injection in recent versions of .NET?

**Say this:** .NET 8 brought keyed services. .NET 9 switched on the checks in Development for [every type of host](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/9/hostbuilder-validation), and .NET 10 made the rules for keys stricter. In .NET 11, a scope disposes all its services even if one of them throws, and options can be validated asynchronously. The three lifetimes haven't changed since the first version.

## 16. Practise: read, repair, decide

Interviewers like to put a piece of code on the table: "What does it print?" or "What's wrong here?" Then they ask why. Answer aloud first. The answers to the programs and the faults come after them.

### What does it print?

**Program 1.**

```csharp
var services = new ServiceCollection();
services.AddTransient<Counter>();
services.AddTransient<Page>();
using var provider = services.BuildServiceProvider();

var page = provider.GetRequiredService<Page>();
page.Open();
page.Open();
Console.WriteLine(provider.GetRequiredService<Counter>().Value);
Console.WriteLine(page.Views);

class Counter { public int Value; }
class Page(Counter counter)
{
    public void Open() => counter.Value++;
    public int Views => counter.Value;
}
```

**Program 2.**

```csharp
var services = new ServiceCollection();
services.AddScoped<Basket>();
services.AddTransient<Header>();
services.AddTransient<Checkout>();
using var provider = services.BuildServiceProvider();

using var scope = provider.CreateScope();
var sp = scope.ServiceProvider;
sp.GetRequiredService<Checkout>().Basket.Add("lamp");
sp.GetRequiredService<Checkout>().Basket.Add("bicycle");
Console.WriteLine(sp.GetRequiredService<Header>().Basket.Count);
Console.WriteLine(sp.GetRequiredService<IServiceScopeFactory>().CreateScope()
    .ServiceProvider.GetRequiredService<Header>().Basket.Count);

class Basket : List<string>;
class Header(Basket basket) { public Basket Basket => basket; }
class Checkout(Basket basket) { public Basket Basket => basket; }
```

**Program 3.** One of the three registrations is a factory.

```csharp
var services = new ServiceCollection();
services.AddSingleton<Clock>();
services.AddSingleton<IClock, Clock>();
services.AddSingleton<IClock>(sp => sp.GetRequiredService<Clock>());
using var provider = services.BuildServiceProvider();

var clock = provider.GetRequiredService<Clock>();
Console.WriteLine(ReferenceEquals(clock, provider.GetRequiredService<IClock>()));
Console.WriteLine(provider.GetServices<IClock>().Distinct().Count());
Console.WriteLine(Clock.Created);

interface IClock;
class Clock : IClock
{
    public static int Created;
    public Clock() => Created++;
}
```

**Program 4.** When is each log closed?

```csharp
var services = new ServiceCollection();
services.AddTransient<Log>();
services.AddScoped<Order>();
services.AddSingleton<Report>();
using var provider = services.BuildServiceProvider();

using (var scope = provider.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<Report>();
    scope.ServiceProvider.GetRequiredService<Order>();
    Console.WriteLine("A");
}
Console.WriteLine("B");

class Log : IDisposable
{
    public void Dispose() => Console.WriteLine("log closed");
}
class Order(Log log);
class Report(Log log);
```

**Program 5.**

```csharp
var services = new ServiceCollection();
services.AddSingleton<Greeting>(new Greeting("Hello"));
services.AddSingleton<Greeting>(sp => new Greeting("Namaste"));
services.AddTransient<Page>();
using var provider = services.BuildServiceProvider();

Console.WriteLine(provider.GetRequiredService<Page>().Text);
Console.WriteLine(provider.GetServices<Greeting>().Count());
Console.WriteLine(provider.GetServices<IFormatProvider>().Count());

record Greeting(string Word);
class Page(Greeting greeting) { public string Text => $"{greeting.Word}, Asha"; }
```

**Program 6.** No check is switched on.

```csharp
var services = new ServiceCollection();
services.AddScoped<Step>();
services.AddTransient<Import>();
using var provider = services.BuildServiceProvider();

for (var i = 0; i < 3; i++)
    provider.GetRequiredService<Import>().Run();

using (var scope = provider.CreateScope())
    scope.ServiceProvider.GetRequiredService<Import>().Run();

class Step { public int Number; }
class Import(Step step)
{
    public void Run() => Console.WriteLine($"step {++step.Number}");
}
```

**Program 7.** The draft is used after its scope is closed.

```csharp
var services = new ServiceCollection();
services.AddScoped<Draft>();
services.AddScoped<Editor>();
using var provider = services.BuildServiceProvider();

Draft draft;
using (var scope = provider.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<Editor>().Write("hello");
    draft = scope.ServiceProvider.GetRequiredService<Draft>();
}
Console.WriteLine(draft.Text);
Console.WriteLine(draft.Closed);

class Draft : IDisposable
{
    public string Text = "";
    public bool Closed;
    public void Dispose() => Closed = true;
}
class Editor(Draft draft) { public void Write(string text) => draft.Text += text; }
```

### The answers to the programs

**Program 1: 0, then 2.** `Page` got its own counter in the constructor and used it for both calls. The line that prints the 0 asks for another counter. `Counter` is transient, so it gets a new one, and nobody has used that yet.

**Program 2: 2, then 0.** In the first scope, there are two `Checkout` objects and one `Header`, all transient, but they share the one `Basket` of the scope. The second line asks in a new scope. That scope was created from the first one, and still it has an empty basket, because scopes aren't nested. The program also never closes this second scope. In real code, that would be a mistake.

**Program 3: True, 2, 2.** The last registration for `IClock` is the factory, and it returns the object of the first line, so both are the same. But the second line has a `Clock` of its own, because it's a separate registration. It's created when somebody asks for *all* clocks. So "singleton" means one for each registration.

**Program 4: A, log closed, B, log closed.** `Order` is scoped, and its log was created for this scope, so it's closed at the end of the scope. `Report` is a singleton. Its log was created by the root, although the request asked for it, and it's closed at the end of the program.

**Program 5: "Namaste, Asha", 2, 0.** The last registration wins for `Page`. `GetServices` returns both greetings. For something that was never registered, it returns an empty collection, and there's no error.

**Program 6: step 1, step 2, step 3, step 1.** The first three imports are different objects, but all come from the root, so they share the scoped `Step` that the root keeps. The last one has a scope and starts from 1. With `ValidateScopes`, the first line of the output would be an exception.

**Program 7: "hello", then True.** The object still exists, because the variable holds it. Closing the scope doesn't delete anything. It only calls `Dispose`. A simple class still works after that, and a real `DbContext` throws an exception. The reference left the scope, and that's the mistake.

### What's wrong here?

Six faults. All of them compile, and none was found by the checks of the container. For each one, say what the user sees, what the cause is, and how you'd repair it.

**Fault 1.** The middleware finds out who the customer is. "Sometimes, customers see the orders of somebody else. We can't reproduce it."

```csharp
class CustomerMiddleware(RequestDelegate next)
{
    string? customer;

    public async Task InvokeAsync(HttpContext http)
    {
        customer = http.Request.Query["name"];
        await Task.Delay(300);                    // checks the customer's account
        http.Items["customer"] = customer;
        await next(http);
    }
}
```

**Fault 2.** A worker saves emails, and one message in the queue is broken. "Since last night, nothing is saved any more. After a restart, it works until the next broken message."

```csharp
await using (var outer = scopes.CreateAsyncScope())
{
    var db = outer.ServiceProvider.GetRequiredService<ShopDb>();

    foreach (var text in messages) await SaveAsync(db, text);
}
```

`SaveAsync` adds one email to the context, calls `SaveChangesAsync`, and catches the error.

**Fault 3.** Each call to the courier must carry the name of the customer. The request has set `CurrentCustomer` to Asha.

```csharp
class CustomerHeader(CurrentCustomer customer) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage message, CancellationToken stop)
    {
        message.Headers.Add("X-Customer", customer.Name);
        return base.SendAsync(message, stop);
    }
}
```

It's registered with `AddTransient<CustomerHeader>()` and `AddHttpMessageHandler<CustomerHeader>()`.

**Fault 4.** The builder is transient, "so everybody gets a new one".

```csharp
class MessageBuilder
{
    readonly List<string> lines = [];
    public MessageBuilder Add(string line) { lines.Add(line); return this; }
    public string Build() => string.Join(" | ", lines);
}
class Notifier(MessageBuilder builder)
{
    public string Confirm(string customer) =>
        builder.Add($"Dear {customer}").Add("your order is confirmed").Build();
}
```

It's registered with `AddTransient<MessageBuilder>()` and `AddSingleton<Notifier>()`.

**Fault 5.** A singleton loads the exchange rate only once. "The bank was down for a second this morning. Our prices were gone for the whole day."

```csharp
class Rates
{
    public static int Asked;
    readonly Lazy<Task<decimal>> rate = new(LoadAsync);
    public Task<decimal> GetAsync() => rate.Value;

    static async Task<decimal> LoadAsync()
    {
        await Task.Delay(10);
        if (++Asked == 1) throw new HttpRequestException("the bank is down");
        return 83.5m;
    }
}
```

**Fault 6.** The office has one `Printer`, and the class is disposable. "The first label is printed. After that, every label fails."

```csharp
var printer = new Printer();
services.AddScoped(sp => printer);           // "only one printer, so we share it"
```

### The solutions

**Fault 1: a field in an object that everybody shares.** The middleware exists once. Asha's request writes her name into `customer` and waits for the check of her account. During this time, Ravi's request overwrites the field. The program sent the two requests a short time apart:

```text
Asha sees: orders of Ravi
Ravi sees: orders of Ravi
```

A local variable instead of the field repairs it. The name says nothing about sharing, so in a review, I look for changing fields in every singleton and every middleware. (A real application takes the customer from the signed-in user, never from the address.)

**Fault 2: one context for ever.** The broken email stays in the context as "to be added". Each later `SaveChanges` tries to save it again, together with the new one, and fails:

```text
one scope outside the loop
  order 1: saved
  broken message: failed
  order 3: failed
  order 4: failed
one scope for each message
  order 1: saved
  broken message: failed
  order 3: saved
  order 4: saved
```

One scope for each message solves it, because the broken email disappears with its context. The broken message itself must also leave the queue after a few attempts, or it comes back for ever.

**Fault 3: the handler lives in another scope.** `IHttpClientFactory` creates handlers in a scope of its own and uses them for several requests. This `CurrentCustomer` was never filled:

```text
the courier sees: (nobody)
```

If the handler had remembered a name, it would have been worse: the next customer would have used it, too. One repair is to set the header in the class that makes the call, because this class belongs to the request. In a web application, the handler can also read the user through `IHttpContextAccessor` at the moment of the call.

**Fault 4: a transient service with a memory, in a singleton.** The notifier asked for its builder once. Ravi's message now contains Asha's:

```text
Dear Asha | your order is confirmed
Dear Asha | your order is confirmed | Dear Ravi | your order is confirmed
```

A builder is a helper for one moment, so `Confirm` should create it with `new MessageBuilder()`. No check reports this fault, because a transient service in a singleton is allowed.

**Fault 5: the failure is stored.** `Lazy` runs the method once and keeps the task, even a failed one. All later calls get the same old error:

```text
call 1: failed
call 2: failed
call 3: failed
the bank was asked 1 time(s)
```

I'd store only a success. A `SemaphoreSlim` lets one caller load the rate, and the others wait and then take it. If it fails, nothing is stored, and the next call tries again. A cache that removes failed entries does the same. And an exchange rate needs an expiry time anyway.

**Fault 6: the scope disposes a shared object.** The factory returns the same printer each time, but it's registered as scoped. So the container believes that it owns it, and closes it with the first request:

```text
label 1: printed
label 2: the printer is closed
```

`AddSingleton(printer)` is right. Then the container doesn't close it at all, and we do that at the end of the application. With `AddSingleton<Printer>()`, the container does both.

### A code review

**"What do you say about this code?"**

Find at least six problems before you read on:

```csharp
builder.Services.AddScoped<ShopDb>();
builder.Services.AddSingleton<OrderService>();
builder.Services.AddTransient<PaymentClient>();
var settings = builder.Services.BuildServiceProvider()
    .GetRequiredService<IConfiguration>()["PaymentUrl"];
builder.Services.AddSingleton(new PaymentSettings(settings!));

class OrderService(IServiceProvider provider)
{
    decimal total;

    public async Task<string> PlaceAsync(int id)
    {
        using var db = provider.GetRequiredService<ShopDb>();
        total = await db.TotalAsync(id);
        await db.ReserveAsync(id);
        var payments = provider.GetRequiredService<PaymentClient>();
        await payments.PayAsync(id, total);
        return $"order {id} is paid";
    }
}

class PaymentClient(PaymentSettings settings) : IDisposable
{
    readonly HttpClient http = new() { BaseAddress = new Uri(settings.Url) };

    public Task PayAsync(int order, decimal amount) =>
        http.PostAsJsonAsync("/pay", new { order, amount });

    public void Dispose() => http.Dispose();
}
```

1. **`total` is a field in a singleton.** Two orders at the same moment overwrite it, and one customer pays the amount of another.
2. **`OrderService` is a singleton and asks its provider for the scoped `ShopDb`.** A singleton has the root provider. In Development, the first order fails. In Production, all orders would share one context.
3. **`using var db` closes this shared context.** So in Production, the first order works, and with a real `DbContext`, every order after it fails.
4. **`PaymentClient` is transient, disposable and comes from the root.** The container keeps every single one until the application stops. That's a leak. And each one has a new `HttpClient` with its own connections.
5. **`IServiceProvider` hides what the class needs.** The checks at the start can't see any of these problems.
6. **`BuildServiceProvider` creates a second container,** only to read one setting. `builder.Configuration` would do. If the setting is missing, `settings!` silences the compiler, and the first payment fails.
7. **Nobody looks at the answer of the payment service.** The customer reads "is paid", even if it answered 500.
8. **There's no cancellation token and no time limit of our own.** If the customer closes the page before the payment, the work goes on for nobody.

**"Which one do you repair first?"**

One change comes first, because without it, only one order works in Production and amounts can be mixed up. `OrderService` becomes scoped, names its needs in the constructor and keeps `total` in a local variable. Together with a typed client for the payment, that removes the first five faults. Right after that comes the seventh, because goods would leave without being paid.

```csharp
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payment")
    .Validate(o => Uri.IsWellFormedUriString(o.Url, UriKind.Absolute),
        "Payment:Url is wrong")
    .ValidateOnStart();
builder.Services.AddScoped<ShopDb>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddHttpClient<PaymentClient>((sp, http) =>
{
    var options = sp.GetRequiredService<IOptions<PaymentOptions>>().Value;
    http.BaseAddress = new Uri(options.Url);
    http.Timeout = TimeSpan.FromSeconds(10);
});
```

```csharp
class PaymentClient(HttpClient http)
{
    public async Task PayAsync(int order, decimal amount)
    {
        var payment = new { order, amount };
        var answer = await http.PostAsJsonAsync("/pay", payment);
        answer.EnsureSuccessStatusCode();
    }
}

class OrderService(ShopDb db, PaymentClient payments)
{
    public async Task<string> PlaceAsync(int id, CancellationToken stop)
    {
        var total = await db.TotalAsync(id, stop);
        await db.ReserveAsync(id, stop);
        stop.ThrowIfCancellationRequested();      // the last moment to turn back
        await payments.PayAsync(id, total);
        return $"order {id} is paid";
    }
}
```

**"What is still missing here?"**

Two things. The payment isn't safe against a repetition. If the call times out, nobody knows whether the customer has paid. It needs a key that stays the same for each attempt, and the order must store its state. And if the payment fails, the stock stays reserved, so something must release it. Both are subjects of their own, and I'd say so instead of pretending that the code is finished.

**"Why doesn't the payment get the cancellation token?"**

Because the token belongs to the browser. If the customer closes the page while the payment is on its way, the call would be cancelled, and the bank may have taken the money already. So the last moment to turn back is just before it. After that, only our own time limit ends the call.

### Scenario 1: somebody else's data

**"A customer calls. She sees the name and address of a stranger. What do you do?"**

First I limit the damage. This is a data leak, so I tell the people who are responsible for security and data protection. If I can switch off the page or go back to the previous version, I do that now and search later.

Then I ask what the two customers have in common: the same server, the same minute? That points to something shared in the memory of one process.

**"It's always the same server, and only under load. Where do you look?"**

At everything that lives longer than a request and can hold something about a user:

1. singletons and middleware with a field that changes,
2. a scoped object held by a singleton, such as the current user or a `DbContext`,
3. static fields,
4. a cache whose key doesn't contain the user.

I look at the changes of the last release first. A cache in the browser or in front of the server can also cause this, so I check the headers of the answer, too.

**"You found it: a field in a singleton. How do you prove that this was the cause?"**

I write a test that sends requests for two customers at the same time and compares each answer with its customer. It must fail with the old code and pass with the new one. One request after another would pass with both.

**"And how do you prevent the next one?"**

The test stays in the build. The checks go on in every environment, although they wouldn't have found this fault. So I also go through the list of our singletons with the team and ask for each one: what changes in here, and who shares it? In most services, that's a short list.

### Scenario 2: notifications

**"Our shop sends email. Now it should also send SMS and push messages, and each customer chooses. Design it."**

I start with an interface that's owned by the code that sends: `INotificationChannel`, with a name and a method `SendAsync`. There's one class for each channel. The service gets `IEnumerable<INotificationChannel>` and chooses by the customer's settings. A new channel is a new class and one registration.

**"Why not keyed services?"**

Because the choice comes from the customer's data, and one customer can choose two channels. With the collection, the decision stays in one class that I can test without a container. Keys fit when a class always needs the same one.

**"SMS costs money. We want a limit per customer. Where does it go?"**

I'd use a decorator around the SMS channel, or a check in the choosing class if the limit applies to all channels. The counter can't be a field in a singleton, because we have several servers. It belongs in a shared store.

**"The SMS provider is down. Does the order fail?"**

It must not. The order saves a row "notify this customer" in its own transaction. A worker reads it and sends it, with a scope for each message. If SMS fails, it's tried again later, and the order was never in danger.

**"How many interfaces does your design have?"**

One for the channels, because there really are several. The settings and the choice are plain classes. I'd add another interface when a second implementation or a test needs it.

### Scenario 3: a hundred thousand orders

**"A worker takes one order after the other from a queue. It's too slow. Make it parallel."**

The first question is what limits it. If it waits for the database or a partner most of the time, several at once will help. I'd use `Parallel.ForEachAsync` with a limit, and each order gets its own scope:

```csharp
var failed = new ConcurrentQueue<(int Order, string Reason)>();
var limit = new ParallelOptions { MaxDegreeOfParallelism = 8 };
await Parallel.ForEachAsync(orders, limit, async (order, stop) =>
{
    try
    {
        await using var scope = scopes.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<OrderHandler>();
        await handler.HandleAsync(order, stop);
    }
    catch (Exception e) when (!stop.IsCancellationRequested)
    {
        failed.Enqueue((order, e.Message));      // reported after the run
    }
});
```

So each order has its own `DbContext`, and nothing scoped is shared.

**"Order 17 throws an exception. What happens to the others?"**

With the `catch` inside, they go on, and at the end I report number 17. Without it, `Parallel.ForEachAsync` starts no new orders after the first exception. In a small test with 10,000 orders and a fault in the 17th, only 21 were done. The scope protects the data of the others, and the `catch` protects the run.

**"Two orders of the same customer now run at the same moment. Does it matter?"**

It can, for example if both use up the same voucher. Before, the order of the queue prevented that by accident. The database must protect it, with a check in the same statement or a version number of the row. Or I give all orders of one customer to the same worker, one after the other.

**"Why not one scope for each of the eight workers? That saves 99,992 contexts."**

A context is cheap to create, compared with a query. A shared one collects the entities of all orders, and one broken order spoils the next. The order is the unit of work, so it gets the scope.

**"Which objects are shared now that weren't before?"**

All singletons that the handler uses. Until now, one order at a time used them, so a fault could stay hidden. Before I switch it on, I look at each of them for fields that change.

**"With eight at once, it's six times faster. With fifty, the shop gets slow. Why?"**

The worker and the shop use the same database. Fifty connections and their locks take something away from the customers. The limit isn't a technical detail of the worker. It's a decision about who may use how much of the database. I'd raise it step by step and watch the shop, not only the worker.

### Scenario 4: a new container?

**"A new colleague wants to replace the built-in container with Autofac, because he knows it. What do you say?"**

I ask which problem we'd solve. If there's one, I want to see it in our code: forty decorators written by hand, or a module system that we rebuild again and again. Then I compare: a small library for this one feature, or another container.

**"The team votes for it. It's only one line, they say."**

The first line is one line. After that, people use its modules, its attributes and its own lifetimes, and soon we can't go back. New colleagues have to learn it. Somebody must follow its versions with each new .NET.

**"So the answer is no?"**

It's "not without a reason". I'd offer a small test with one service for two weeks and write down what got simpler. If the gain is real, I agree, with one rule: only the registration code may know the container. Then the decision can still be changed later.

## 17. The last day before the interview

*Don't learn anything new today. Try to remember first, and look things up after that.*

### Draw the map

Say each line as a sentence: "A singleton is kept by the root." Fill in the seven gaps in pencil. The full map is on the next page.

![Map of the topic with seven gaps](images/di-map-gaps.svg)

*Gaps 1 to 3: when is there a new object, and who keeps it? Gaps 4 to 7: what is the cause, or what helps?*

### Finish the sentence

Cover the right side.

| Chapter | Start | End |
| --- | --- | --- |
| 1 | With injection, a class doesn't decide ... | which object it gets, how it's built and how long it lives |
| 1 | An interface should belong to ... | the side that uses it |
| 2 | Registration creates ... | nothing. It only writes a list |
| 2 | A second `BuildServiceProvider` gives you ... | a second set of singletons |
| 3 | Transient means a new object for each ... | resolution, and not for each method call |
| 3 | One singleton means one for each ... | registration |
| 3 | The container protects a singleton's ... | creation, and not its fields |
| 4 | A scoped service from the root ... | lives until the application stops |
| 4 | An inner scope and an outer scope share ... | only the singletons |
| 5 | A captive dependency lives as long as ... | its holder |
| 5 | The checks can't look inside ... | factories |
| 6 | A transient `DbContext` means that ... | two classes no longer save together |
| 6 | In a worker, the scope belongs ... | inside the loop |
| 6 | `Task.Run` after the answer uses ... | services that are already disposed |
| 7 | The container disposes ... | what it created, and what a factory gave it |
| 7 | Disposable, transient and from the root means ... | a memory leak |
| 8 | Ask for one, and you get ... | the last registration |
| 8 | Data goes into ... | the method, and services into the constructor |
| 9 | A singleton that needs current settings takes ... | `IOptionsMonitor` |
| 10 | Middleware gets scoped services through ... | the parameters of `InvokeAsync` |
| 11 | Twelve parameters in a constructor mean ... | that the class does too much |
| 12 | A test of one class needs ... | no container |
| 14 | Only the composition root knows ... | the container |

### The full map

![Map of the topic: who asks, who keeps the object, the usual faults and their repair](images/di-map.svg)

*Above, the way from the list to the disposal. In the middle, the three lifetimes. Below, the usual faults with cause and repair.*

### Your half minute

Many interviews start with "What is dependency injection?" Here is an answer that opens the door to everything in this book. Say it in your own words, not by heart, and only as far as it's true for you.

**Say this:** A class says in its constructor what it needs, and somebody else provides it. So I can replace parts, test them alone, and decide in one place how long each object lives. In ASP.NET Core, the built-in container does that. Transient is new each time, scoped is one per request, and a singleton is one for the application. Most problems I've seen come from lifetimes, for example a singleton that holds a `DbContext`. So I switch on the checks in every environment.

### The same question at different levels

Everybody is asked "What is the difference between transient, scoped and singleton?", and the interviewer listens for how far the answer goes.

| Level | What the answer shows |
| --- | --- |
| Basic | The three definitions, and that a `DbContext` is scoped. |
| Senior | The lifetime is decided when the service is resolved. What a singleton does to a scoped service, who disposes what, and why a singleton must be safe for threads. |
| Staff | What it does to customers: mixed data, lost changes, leaks. What the checks miss, and how such faults are found before the release. |
| Principal | Where shared state should live when there are many servers and teams, and which few rules are worth enforcing for all. |

### From your own work

An example that you lived through is stronger than any definition. Prepare one for each of these, and be honest about what you didn't know at first:

- A fault that came from a wrong lifetime or from shared data. How did it look, and how did you find it?
- A class that was hard to test. What did you change, and what did that cost?
- An interface or a layer that you removed, or decided not to add. Why?
- A rule or a decision that affected several teams. Who disagreed, and what did it cost?

### When somebody shows you code

1. Ask how the classes are registered, if it isn't shown.
2. For each singleton: what does it hold, and does it have fields that change?
3. For each scoped or disposable object: who creates it, and who closes it?
4. Say what the customer would notice, and only then the name of the fault.
5. Suggest one repair, and say what it costs and how you'd test it.

### If you don't know the answer

You will get a question that isn't in this book. Then go back to the workshop and ask yourself four things: Who asks the storekeeper, and when? On whose sheet is the object written? Who else is using it at this moment? Who cleans it up?

Then say what you know and what you'd check: "I'm not sure how the container behaves in this case. The object comes from the root, so I'd expect it to live until the application stops. I'd check that with ten lines of code."

## All the questions

Print these pages and use them without the book. Answer aloud, and put a mark beside each question where you got stuck. A star marks a main question. The follow-ups are under each numbered question.

<!-- questions -->

#### 1. Why dependency injection exists

★ **[1. What is dependency injection, and which problem does it solve?](#1-what-is-dependency-injection-and-which-problem-does-it-solve)** <br>Isn't that just passing parameters? · What do you pay for it? · The code compiles. Can a dependency still be missing? · Which things would you still create with new?

★ **[2. What is the difference between inversion of control, dependency injection and dependency inversion?](#2-what-is-the-difference-between-inversion-of-control-dependency-injection-and-dependency-inversion)** <br>Show me how. Injection everywhere, and the principle still broken. · And how do you repair it? · Give me inversion of control without dependency injection.

**[3. Which kinds of injection are there, and why is the constructor preferred?](#3-which-kinds-of-injection-are-there-and-why-is-the-constructor-preferred)** <br>Your class uses a primary constructor. Is the dependency read-only then? · Where does ASP.NET Core use method injection? · Does the built-in container support property injection?

★ **[4. Does every class need an interface?](#4-does-every-class-need-an-interface)** <br>How do you replace the class in a test, then? · The class comes from a library, is sealed and has no interface. You need to test code that uses it. · Is one interface with one implementation always wrong?

#### 2. The container

★ **[5. How does the container create an object?](#5-how-does-the-container-create-an-object)** <br>The class has two constructors. Which one is called? · What can the container not find out by itself? · Can you change the list after the application has been built?

**[6. What are IServiceCollection and IServiceProvider?](#6-what-are-iservicecollection-and-iserviceprovider)** <br>What is the difference between GetService and GetRequiredService? · I ask for IServiceProvider in my own constructor. Which one do I get?

★ **[7. What happens if a service isn't registered?](#7-what-happens-if-a-service-isnt-registered)** <br>Can a class work without the missing service? · And if I ask for IEnumerable of something that isn't registered?

**[8. Why shouldn't you call BuildServiceProvider yourself in Program.cs?](#8-why-shouldnt-you-call-buildserviceprovider-yourself-in-programcs)** <br>How do you repair this one? · Would anything warn you? · But I need a setting during the registration.

#### 3. The three lifetimes

★ **[9. What is the difference between AddTransient, AddScoped and AddSingleton?](#9-what-is-the-difference-between-addtransient-addscoped-and-addsingleton)** <br>Two classes in one request need the same transient service. How many objects? · When is a singleton created? At the start? · You have three servers. How many singletons? · Where exactly does the container keep these objects?

★ **[10. How do you choose the right lifetime?](#10-how-do-you-choose-the-right-lifetime)** <br>Why not make everything a singleton? It saves memory. · Then why not everything transient? That sounds safest. · Is scoped slower than singleton? · A stateless service with only singleton dependencies. Singleton or transient?

★ **[11. Is a singleton thread-safe?](#11-is-a-singleton-thread-safe)** <br>Would scoped solve the counter problem? · Then are scoped services always safe? · You put a lock around it. What do you pay?

**[12. How is AddSingleton different from the Singleton pattern or a static class?](#12-how-is-addsingleton-different-from-the-singleton-pattern-or-a-static-class)** <br>When is a static class fine?

#### 4. Scopes

★ **[13. What is a scope, and who creates it?](#13-what-is-a-scope-and-who-creates-it)** <br>When does 'scoped' not mean 'per request'? · Can an inner scope use the scoped objects of the outer one? · Two parallel tasks in one request ask for the same scoped service. One object or two?

**[14. You need the database in Program.cs, before the first request. How do you do it?](#14-you-need-the-database-in-programcs-before-the-first-request-how-do-you-do-it)** <br>Would you run the migrations of the database there?

**[15. A service deep in your code needs the current user. How does it get there?](#15-a-service-deep-in-your-code-needs-the-current-user-how-does-it-get-there)** <br>Why not inject IHttpContextAccessor everywhere? · The accessor is a singleton. How can it know the user of the current request? · A background job needs to know the user, too.

#### 5. When a singleton holds a scoped service

★ **[16. What happens when a singleton depends on a scoped service?](#16-what-happens-when-a-singleton-depends-on-a-scoped-service)** <br>How does it look in production, when there's no error message? · Do only the calls that use the shared context fail? · Somebody registers the DbContext as transient, and the error at the start is gone. Is it solved? · Which lifetime may use which? · Is a transient service in a singleton always wrong?

★ **[17. How do you find such mistakes before production, and what does the check not see?](#17-how-do-you-find-such-mistakes-before-production-and-what-does-the-check-not-see)** <br>Your endpoint test is green. Is the singleton safe now? · Why is it off in Production by default? · You switch it on for an old application, and it doesn't start any more. What now? · A factory hides a captive scoped service. Is it ever found?

★ **[18. How do you repair a captive dependency?](#18-how-do-you-repair-a-captive-dependency)** <br>Why IServiceScopeFactory and not IServiceProvider? · Isn't that the service locator that everybody warns about? · While the prices are reloaded, other requests read them. Is that safe? · Who calls ReloadAsync, and what does the first customer see? · The reload fails for six hours. Who notices?

#### 6. DbContext and background work

★ **[19. Why is a DbContext scoped, and what happens with another lifetime?](#19-why-is-a-dbcontext-scoped-and-what-happens-with-another-lifetime)** <br>Order and stock use the same scoped context. Are their changes one transaction? · The memory of the shared context grows. What exactly grows? · You need two queries at the same time in one request. What now?

★ **[20. How do you use a scoped service, such as a DbContext, in a BackgroundService?](#20-how-do-you-use-a-scoped-service-such-as-a-dbcontext-in-a-backgroundservice)** <br>Why is the scope inside the loop? One scope for the whole worker would be simpler. · What does the catch do there, and why this condition? · Three servers run this worker. What happens?

**[21. An endpoint should show the progress of your BackgroundService. How do you inject the worker?](#21-an-endpoint-should-show-the-progress-of-your-backgroundservice-how-do-you-inject-the-worker)** <br>What's wrong with the second version? · What must ImportProgress take care of?

★ **[22. An endpoint starts Task.Run and answers at once. What can go wrong?](#22-an-endpoint-starts-taskrun-and-answers-at-once-what-can-go-wrong)** <br>Would it always fail? · I inject IServiceScopeFactory and create a scope in the task. Is it good now? · Then how do you do it right?

**[23. What is IDbContextFactory, and when do you use it?](#23-what-is-idbcontextfactory-and-when-do-you-use-it)** <br>Who disposes this context? · When would you prefer a scope?

**[24. What does AddDbContextPool change?](#24-what-does-adddbcontextpool-change)** <br>So how do you use a tenant with a pool? · Can a pooled context have a scoped service in its constructor?

#### 7. Who cleans up?

★ **[25. Who disposes the services, and when?](#25-who-disposes-the-services-and-when)** <br>What happens if you do dispose an injected service? · AddSingleton(new Radio()) or AddSingleton(sp => new Radio()). Is there a difference? · One Dispose throws an exception. What about the others?

★ **[26. How can a transient service cause a memory leak?](#26-how-can-a-transient-service-cause-a-memory-leak)** <br>Who would resolve from the root? I never do that. · How would you find it? · How do you repair it? · Is there also a leak with scoped services? · Would it also leak if InvoicePdf weren't disposable?

**[27. Why is there CreateAsyncScope next to CreateScope?](#27-why-is-there-createasyncscope-next-to-createscope)** <br>Do I have to think about this in a request?

#### 8. Several implementations, keys and factories

★ **[28. You register three classes for the same interface. What do you get?](#28-you-register-three-classes-for-the-same-interface-what-do-you-get)** <br>Why not a switch in the order service? · All implementations are created although I need only one. Is that a problem? · The order of the rules matters. Do you rely on the order of registration?

★ **[29. What are keyed services, and when do you use them?](#29-what-are-keyed-services-and-when-do-you-use-them)** <br>The last line prints 'nothing', although two payments are registered. Why? · What are the disadvantages? · Did anything change since .NET 8?

**[30. What is the difference between Add, TryAdd and Replace?](#30-what-is-the-difference-between-add-tryadd-and-replace)** <br>Look at the second line of the output. What's strange? · The application registers its own class after the library's TryAdd. Who wins?

**[31. One class implements two interfaces. How do you register it so that both give the same object?](#31-one-class-implements-two-interfaces-how-do-you-register-it-so-that-both-give-the-same-object)** <br>Dispose was called three times on one object?

★ **[32. Your class needs a value that is known only at run time, such as an order number. How do you inject it?](#32-your-class-needs-a-value-that-is-known-only-at-run-time-such-as-an-order-number-how-do-you-inject-it)** <br>Who disposes the export? · InvoiceExports takes an IServiceProvider. Isn't that a service locator?

**[33. What must you know about factory registrations?](#33-what-must-you-know-about-factory-registrations)** <br>Can the factory be async? · A singleton's factory throws once, because the network was down. Is it broken for ever?

**[34. What is an open generic registration?](#34-what-is-an-open-generic-registration)** <br>What is the trap?

**[35. How do you add caching or logging around a service without changing it?](#35-how-do-you-add-caching-or-logging-around-a-service-without-changing-it)** <br>Which lifetime does the decorator have, and why? · The price changes. When does the customer see it? · You need logging around caching around the database, for forty services. Still by hand?

#### 9. The options pattern

★ **[36. What is the difference between IOptions, IOptionsSnapshot and IOptionsMonitor?](#36-what-is-the-difference-between-ioptions-ioptionssnapshot-and-ioptionsmonitor)** <br>Why can't a singleton use the snapshot? · You read CurrentValue twice in one method. What can happen? · You have two payment providers with the same settings class. How do you configure them? · You changed the setting in production, and nothing happens. Why?

**[37. Why not simply inject IConfiguration?](#37-why-not-simply-inject-iconfiguration)** <br>Should business classes know IOptions at all?

★ **[38. How do you make sure that a wrong setting is found at the start, and not at night?](#38-how-do-you-make-sure-that-a-wrong-setting-is-found-at-the-start-and-not-at-night)** <br>The new version doesn't start in production because of this. Isn't that worse? · The settings are valid at the start. Somebody breaks them while the application runs. What happens? · Can the check ask a server, for example whether the key is accepted? · Data annotations are on a nested class. Are they checked?

#### 10. Injection in ASP.NET Core

★ **[39. Your middleware needs a scoped service. How do you inject it?](#39-your-middleware-needs-a-scoped-service-how-do-you-inject-it)** <br>Can middleware be created for each request? · What else must you not do in conventional middleware?

**[40. How do endpoints and controllers get their services?](#40-how-do-endpoints-and-controllers-get-their-services)** <br>In a minimal API, how does ASP.NET Core know that a parameter is a service? · Why does the check at the start miss a controller?

★ **[41. Why do you use IHttpClientFactory instead of creating an HttpClient?](#41-why-do-you-use-ihttpclientfactory-instead-of-creating-an-httpclient)** <br>Which ways are there to use the factory? · You inject a typed client into a singleton. What happens? · Your message handler needs the current customer. Can you inject it?

#### 11. When injection goes wrong

★ **[42. What is the service locator, and why is it called an anti-pattern?](#42-what-is-the-service-locator-and-why-is-it-called-an-anti-pattern)** <br>But you use IServiceScopeFactory in workers. Isn't that the same? · How do you clean up a project that has it in a hundred classes?

★ **[43. What is a circular dependency, and how do you solve it?](#43-what-is-a-circular-dependency-and-how-do-you-solve-it)** <br>Give me an example of the third class. · Is Lazy ever acceptable? · Two factories ask for each other. What does the container say?

★ **[44. A class has twelve constructor parameters. What do you do?](#44-a-class-has-twelve-constructor-parameters-what-do-you-do)** <br>A colleague puts the twelve into one class 'OrderServices' and injects that. Good? · Is there a limit that you use in reviews? · The constructor also loads data from the database. What do you say?

**[45. When is dependency injection too much?](#45-when-is-dependency-injection-too-much)** <br>Can you use the pattern without the container? · Your team injects every small helper. How do you discuss it?

#### 12. Testing

★ **[46. How does dependency injection make testing easier?](#46-how-does-dependency-injection-make-testing-easier)** <br>Do you use a mocking library or write fakes by hand? · What do you do with a private dependency that the class creates itself?

★ **[47. How do you test that everything is registered correctly?](#47-how-do-you-test-that-everything-is-registered-correctly)** <br>Why RemoveAll? The last registration wins anyway. · What about the database in such a test? · Do these tests make unit tests unnecessary?

#### 13. Inside the container

**[48. What happens inside when a service is requested for the first time?](#48-what-happens-inside-when-a-service-is-requested-for-the-first-time)** <br>How does your small container behave with a circle? · And if two threads ask for the same singleton at the same time? · What changes with Native AOT?

**[49. Does the container make an application slow?](#49-does-the-container-make-an-application-slow)** <br>The first request after a release takes two seconds. The container? · So you move everything to the start?

**[50. Would you use a different container from the built-in one?](#50-would-you-use-a-different-container-from-the-built-in-one)** <br>How hard is it to change the container? · You only want to register all classes that end with 'Handler'.

#### 14. Designing with dependency injection

★ **[51. What is the composition root?](#51-what-is-the-composition-root)** <br>There are 500 registrations. How do you organise them? · Does the container protect the borders between modules? · One team replaces a registration of another by accident. How do you notice?

**[52. Many companies use your application, and each may only see its own data. What does dependency injection have to do with it?](#52-many-companies-use-your-application-and-each-may-only-see-its-own-data-what-does-dependency-injection-have-to-do-with-it)** <br>Why do you throw an exception instead of returning null? · There are twenty workers. How do you make sure that each one sets the tenant? · One tenant wants a different tax calculation. A child container for each tenant?

★ **[53. Fifteen teams build services with you. How do you prevent wrong lifetimes everywhere?](#53-fifteen-teams-build-services-with-you-how-do-you-prevent-wrong-lifetimes-everywhere)** <br>The template only reaches new services. What about the forty that exist? · A team says the check breaks their service and they have no time. · How do you know that it helped?

**[54. You publish a package with AddCompanyMessaging() for fifteen teams. What do you watch out for?](#54-you-publish-a-package-with-addcompanymessaging-for-fifteen-teams-what-do-you-watch-out-for)** <br>In the next version, you change a service from transient to singleton. Is that a breaking change? · A team needs a behaviour that your package doesn't have. What do you offer?

**[55. How do you bring dependency injection into an old application full of static classes?](#55-how-do-you-bring-dependency-injection-into-an-old-application-full-of-static-classes)** <br>What's the risk in between? · The new class needs the DbContext. Which one does the static method use? · The static class has a dictionary that all requests change. What do you watch out for?

#### 15. Quick answers to rarer questions

**[56. Why can you inject ILogger into a singleton?](#56-why-can-you-inject-ilogger-into-a-singleton)**

**[57. How do you register a service only under a condition?](#57-how-do-you-register-a-service-only-under-a-condition)** <br>What's the danger of the if?

**[58. Can you inject Func of T or Lazy of T?](#58-can-you-inject-func-of-t-or-lazy-of-t)**

**[59. How do health checks use dependency injection?](#59-how-do-health-checks-use-dependency-injection)**

**[60. How do you handle logging, validation and other tasks that every service needs?](#60-how-do-you-handle-logging-validation-and-other-tasks-that-every-service-needs)**

**[61. Can you use the container outside ASP.NET Core?](#61-can-you-use-the-container-outside-aspnet-core)**

**[62. Does dependency injection work between microservices?](#62-does-dependency-injection-work-between-microservices)**

**[63. What is new for dependency injection in recent versions of .NET?](#63-what-is-new-for-dependency-injection-in-recent-versions-of-net)**

<!-- /questions -->

## Sources

### Where the questions come from

The number in brackets shows how many questions about this topic were read there.

[coddy](https://coddy.tech/interview-questions/dotnet/dependency-injection) (9), [passdotnet](https://passdotnet.netlify.app/dependency-injection-interview-questions) (50), [Orthogonal Life](https://orthogonallife.blogspot.com/p/dependency-injection.html) (56), [Final Round AI](https://www.finalroundai.com/blog/dependency-injection-interview-questions) (25), [Code with Mukesh, ASP.NET Core](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) (10), [Code with Mukesh, .NET](https://codewithmukesh.com/blog/dotnet-interview-questions/) (2), [Code with Mukesh, EF Core](https://codewithmukesh.com/blog/efcore-interview-questions/) (5), [Jopr](https://jopr.org/blog/detail/net-interview-questions) (10), [WeCreateProblems](https://wecreateproblems.com/interview-questions/dot-net-core-interview-questions) (10), [Cuong Nguyen on DEV](https://dev.to/cuongnguyencnn/7-dependency-injection-interview-questions-every-net-developer-should-know-kn8) (7), [Costin Manda on DEV](https://dev.to/costinmanda/interview-question-dependency-injection-5ggo) (10), [Khalid Abuhakmeh](https://khalidabuhakmeh.com/aspnet-core-interview-questions-and-answers) (6), [Triksbuddy](https://triksbuddy.blogspot.com/2026/03) (6), [Adaface](https://www.adaface.com/blog/dot-net-core-interview-questions) (6), [Skillhives](https://skillhives.in/net-core-interview-questions/) (5), [Papers Adda](https://papersadda.com/article/asp-net-core-interview-questions-2026/) (5), [Dataford](https://dataford.io/interview-guides/questions/dependency-injection-container-resolution) (4), [Cloudsoft](https://cloudsoftsol.com/blog/dotnet-core-interview-questions-2026) (4), [BestHub](https://www.besthub.dev/articles/why-dbcontext-must-be-scoped-the-lifetime-trade-offs-behind-the-interview-question-d5f85e1f1267) (3), [igmGuru](https://www.igmguru.com/blog/aspnet-core-interview-questions) (3), [Harmeet](https://harmeet773.github.io/notes/dotNet.html) (3), [Hyring](https://hyring.com/jobseeker-toolkit/interview-questions/technical/dot-net) (3), [Testbook](https://testbook.com/interview/asp-dot-net-core-interview-questions) (3), [Dev Sanctuary](https://dev-sanctuary.vercel.app/software-engineering/05-architecture/patterns/dependency-injection) (2), [MentorCruise](https://mentorcruise.com/questions/dotnet/) (2), [Devinterview.io](https://github.com/Devinterview-io/dependency-injection-interview-questions) (2), [Interview Secrets](https://interview-secrets.net/net-core-interview-questions/) (2), [TechPrep](https://www.techprep.app/problems/c-sharp-what-are-the-different-dependency-injection-lifetimes-in-net) (1), [Brainscape](https://brainscape.com/flashcards/aspnet-core-18249550/packs/22651413) (1), [ByteHide on DEV](https://dev.to/bytehide/net-core-interview-question-answers-4bc1) (1), [LockedIn AI](https://www.lockedinai.com/blog/dotnet-interview-questions) (1), [Indeed](https://in.indeed.com/career-advice/interviewing/net-developer-interview-questions) (1), [HiPeople](https://hipeople.io/interview-questions/dot-net-core-interview-questions) (1), [Stefan, GitHub](https://uithub.com/StefanTheCode/dotnet_interview_questions) (1), [MindStick](https://www.mindstick.com/interview/34531/what-is-addkeyedtransient.md) (1), [Legado (report)](https://www.glassdoor.com/Interview/How-would-you-implement-dependency-injection-in-an-ASP-NET-Core-application-QTN_7713857.htm) (1), [CG-VAK (report)](https://www.glassdoor.co.in/Interview/explain-Dependency-Injection-in-NET-Core-What-is-Middleware-and-how-does-the-request-pipeline-work-What-are-the-service-QTN_9015494.htm) (2), [Ideagen (report)](https://www.glassdoor.com/Interview/-What-is-Dependency-Injection-and-how-is-it-implemented-in-NET-Core-QTN_8398172.htm) (1), [Ascendion (report)](https://www.glassdoor.sg/Interview/Ascendion-Interview-E7774544-RVW84495376.htm) (1), [Blackthorn Vision (report)](https://www.glassdoor.com/Interview/Blackthorn-Vision-Interview-E2024852-RVW96938909.htm) (1), [Ding (report)](https://www.glassdoor.co.in/Interview/Ding-Interview-E842546-RVW71334747.htm) (1), [Computools (report)](https://www.glassdoor.ca/Interview/Computools-Full-Stack-Developer-Interview-Questions-EI_IE1148241.0,10_KO11,31.htm) (1).

Some pages were longer than the part that could be read, and only the questions that were read count. A few websites appear with several pages or articles, because the questions on them are different. The reports are short: most candidates remember only the opening question. The groups and counts were made for this book.

### Technical facts

- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview), and [the guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- [Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Dependency injection in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
- [Scoped services in a BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service)
- [Lifetime and configuration of a DbContext](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/), and [context pooling](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [The options pattern](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)
- [IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory)
- [Middleware that is created for each request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/extensibility)
- [Dependency injection in Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection)
- [Integration tests in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [Checks of the container in the host](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/9/hostbuilder-validation)
- [Disposal in .NET 11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions)
- [Source code of the container](https://github.com/dotnet/runtime/tree/v11.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src)

### How the programs were run

All programs ran on 25 December 2026 with the .NET SDK 10.0.405, on a Linux cloud machine with four processor cores. A script copied the programs and their output into this book. For long programs, only the part that matters is shown. They were run a second time with the SDK 11.0.101, except the two measurements and the test with a shared `DbContext`. The output was the same, apart from the three differences that the text names: what happens when `Dispose` throws, how often it's called for a shared object, and the circle of two factories.

The examples with Entity Framework Core use version 10 with a SQLite database. Most other examples use small stand-ins for `ShopDb`, because they show more clearly which object is used and when it's disposed. In the test with 200 calls at once, the number of failures changes with each run. The times come from one small measurement each and will be different on your computer.

What wasn't tested: Blazor, SignalR, Native AOT, Autofac, Scrutor and other libraries, asynchronous validation of options, the renewal of connections by `IHttpClientFactory`, and applications on several servers. These parts rest on the documentation, the source code or general experience.

Left out on purpose: the order of middleware and the details of filters, the SOLID principles beyond dependency inversion, transactions and queries in EF Core, and the outbox pattern in detail. Each of these is a subject of its own.

The workshop, the storekeeper and the advice on how to answer are teaching decisions, not official rules. Claude, an AI assistant, researched and helped write this book.
