# Dependency Injection in .NET

*The interview book: short explanations, programs to run, and the questions that are really asked*

Last updated: 27 December 2026

The first three chapters explain what dependency injection is, how long objects live, and what goes wrong when a long-living object holds a short-living one. Chapters 4 and 5 show what you do when there is no request, and who cleans up. Chapters 6 and 7 cover several implementations and configuration, and chapter 8 the decisions in a large application. The answers are in chapter 9, and chapter 11 is a summary for the evening before the interview.

<!-- toc -->

- [Before you start](#before-you-start)
- [1. Dependency injection and the container](#1-dependency-injection-and-the-container)
  - [Pass the dependency in](#pass-the-dependency-in)
  - [The container](#the-container)
  - [In ASP.NET Core](#in-aspnet-core)
  - [What you must know about dependency injection](#what-you-must-know-about-dependency-injection)
- [2. Lifetimes: transient, scoped, singleton](#2-lifetimes-transient-scoped-singleton)
  - [Which lifetime to choose](#which-lifetime-to-choose)
  - [A singleton is shared by all requests](#a-singleton-is-shared-by-all-requests)
  - [Why DbContext is scoped](#why-dbcontext-is-scoped)
  - [What you must know about lifetimes](#what-you-must-know-about-lifetimes)
- [3. Captive dependencies](#3-captive-dependencies)
  - [The same context for two requests](#the-same-context-for-two-requests)
  - [Scope validation finds it](#scope-validation-finds-it)
  - [What the checks don't see](#what-the-checks-dont-see)
  - [Middleware is a hidden singleton](#middleware-is-a-hidden-singleton)
  - [How to fix a captive dependency](#how-to-fix-a-captive-dependency)
  - [What you must know about captive dependencies](#what-you-must-know-about-captive-dependencies)
- [4. Scopes that you create: background work](#4-scopes-that-you-create-background-work)
  - [Where the scope begins and ends](#where-the-scope-begins-and-ends)
  - [Exceptions in a hosted service](#exceptions-in-a-hosted-service)
  - [A new scope has new, empty objects](#a-new-scope-has-new-empty-objects)
  - [Work that goes on after the request](#work-that-goes-on-after-the-request)
  - [Several operations at the same time](#several-operations-at-the-same-time)
  - [Scoped services at start-up](#scoped-services-at-start-up)
  - [What you must know about your own scopes](#what-you-must-know-about-your-own-scopes)
- [5. Disposal: who cleans up](#5-disposal-who-cleans-up)
  - [A disposable transient can fill the memory](#a-disposable-transient-can-fill-the-memory)
  - [Asynchronous disposal](#asynchronous-disposal)
  - [When Dispose throws](#when-dispose-throws)
  - [What you must know about disposal](#what-you-must-know-about-disposal)
- [6. Several implementations of one service](#6-several-implementations-of-one-service)
  - [One object behind two interfaces](#one-object-behind-two-interfaces)
  - [Add behaviour around a service](#add-behaviour-around-a-service)
  - [Open generics](#open-generics)
  - [Two mistakes that the container reports](#two-mistakes-that-the-container-reports)
  - [What you must know about registrations](#what-you-must-know-about-registrations)
- [7. Configuration and options](#7-configuration-and-options)
  - [The options pattern](#the-options-pattern)
  - [Check the values](#check-the-values)
  - [What you must know about options](#what-you-must-know-about-options)
- [8. Dependency injection in a large application](#8-dependency-injection-in-a-large-application)
  - [Keep the registrations with their code](#keep-the-registrations-with-their-code)
  - [The service locator](#the-service-locator)
  - [Too many constructor parameters](#too-many-constructor-parameters)
  - [Testing](#testing)
  - [Another container](#another-container)
  - [What you must know about large applications](#what-you-must-know-about-large-applications)
- [9. Answers](#9-answers)
- [10. More questions, in short](#10-more-questions-in-short)
- [11. Everything to remember](#11-everything-to-remember)
- [Sources](#sources)
  - [Where the questions come from](#where-the-questions-come-from)
  - [Technical facts](#technical-facts)
  - [How the examples were run](#how-the-examples-were-run)

<!-- /toc -->

## Before you start

We work for an online shop. It takes orders, saves them in a database, sends an email for each one, and writes invoices in the background. Many customers use it at the same moment. Most problems in this book come from one question: who shares which object with whom?

**The programs:** every example is one complete C# file. Save it, for example as `lifetimes.cs`, and run it with `dotnet run lifetimes.cs`. You need the .NET 10 SDK or later. Lines that start with `#:` tell `dotnet` which packages the file needs, and the first run downloads them. `#:property PublishAot=false` switches off [native compilation](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps), which some of the libraries don't support. No database server is needed: the examples use SQLite, inside the program.

**Versions:** the results come from .NET 10, the current long-term support version. Where .NET 11 behaves differently, the text says so.

**How to practise:** try the questions at the end of a chapter first, and then click a question to see its answer. Do it again after a few days without the book. Trying to remember helps much more than reading twice.

## 1. Dependency injection and the container

When a customer places an order, the shop sends an email. The first version of the code creates the email sender itself:

```csharp
class OrderService
{
    private readonly SmtpEmailSender _email = new("smtp.shop.test", 25);

    public void Place(string customer) =>
        _email.Send(customer, "Your order is saved.");
}
```

This works, but `OrderService` now decides which sender is used and how it is configured. A test of `Place` sends a real email. Moving to another email provider means changing the order code. The object that `OrderService` needs is called its **dependency**, and here the dependency is fixed inside the class.

### Pass the dependency in

**Dependency injection** means that a class doesn't create the objects that it needs. It receives them from outside, usually as parameters of its constructor. The class asks for an interface, so any implementation fits. Here, the program passes in the real sender, and a test passes in a fake that only remembers what it was told to send:

```csharp
#:property PublishAot=false

// The program creates the objects and passes them in.
var real = new OrderService(new SmtpEmailSender());
real.Place("maria@shop.test");

// A test passes in a fake, and no email leaves the computer.
var fake = new FakeEmailSender();
new OrderService(fake).Place("tom@shop.test");
Console.WriteLine($"The fake received: {string.Join(", ", fake.Recipients)}");
```

The types are at the end of the same file:

```csharp
interface IEmailSender
{
    void Send(string recipient, string text);
}

class SmtpEmailSender : IEmailSender
{
    public void Send(string recipient, string text) =>
        Console.WriteLine($"SMTP: '{text}' to {recipient}");
}

class FakeEmailSender : IEmailSender
{
    public List<string> Recipients { get; } = [];
    public void Send(string recipient, string text) => Recipients.Add(recipient);
}

class OrderService(IEmailSender email)
{
    public void Place(string customer) =>
        email.Send(customer, "Your order is saved.");
}
```

```text
SMTP: 'Your order is saved.' to maria@shop.test
The fake received: tom@shop.test
```

`OrderService` is the same in both cases. That is the main benefit: **which object is used is decided outside the class.** The place where the program creates its objects and connects them is called the **composition root**.

Interviews often mix up these terms:

| Term | What it means |
| --- | --- |
| Dependency inversion principle (the D in SOLID, a set of five design principles) | Business code depends on an abstraction, such as `IEmailSender`, and not on a detail, such as SMTP, the protocol that sends email |
| Dependency injection | The technique above: the object is passed in |
| Inversion of control | The general idea that something else calls or creates your code, as a framework does |
| DI container | A library that does the creating and passing in for you |

### The container

By hand, this is easy with two classes. With 300 classes, the composition root becomes long, and every new constructor parameter must be passed in somewhere. A **DI container** does this work. We tell it once which class to create for which type, and this is called a **registration**. When we ask for an object, the container looks at its constructor, creates the dependencies first, and then the object. Asking the container for an object is called **resolving** it, and a class that the container creates and passes on is usually called a **service**.

In .NET, the registrations are an `IServiceCollection`, and the built container is an `IServiceProvider`. The words `Transient` and `Scoped` in the method names say how long an object lives, which chapter 2 explains.

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();          // the list of registrations
services.AddTransient<IEmailSender, SmtpEmailSender>();
services.AddTransient<OrderService>();

using var provider = services.BuildServiceProvider();      // the container

// The container sees that OrderService needs an IEmailSender, and creates both.
provider.GetRequiredService<OrderService>().Place("maria@shop.test");

// Nothing was registered for ISmsSender.
var missing = provider.GetService<ISmsSender>();
Console.WriteLine($"GetService: {(missing is null ? "null" : "found")}");
try
{
    provider.GetRequiredService<ISmsSender>();
}
catch (InvalidOperationException error)
{
    Console.WriteLine($"GetRequiredService: {error.Message}");
}
```

The types are at the end of the same file:

```csharp
interface IEmailSender { void Send(string recipient, string text); }
interface ISmsSender { void Send(string number, string text); }

class SmtpEmailSender : IEmailSender
{
    public void Send(string recipient, string text) =>
        Console.WriteLine($"SMTP: '{text}' to {recipient}");
}

class OrderService(IEmailSender email)
{
    public void Place(string customer) =>
        email.Send(customer, "Your order is saved.");
}
```

```text
SMTP: 'Your order is saved.' to maria@shop.test
GetService: null
GetRequiredService: No service for type 'ISmsSender' has been registered.
```

`GetService` returns `null` for a type that isn't registered, and `GetRequiredService` throws an exception that names the type. Use `GetRequiredService` unless the dependency is really optional.

### In ASP.NET Core

A web application has one container. We register in `Program.cs` through `builder.Services`, and `builder.Build()` creates the container. After that, [the framework resolves for us](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection): constructor parameters of controllers, and parameters of endpoints, the methods that handle HTTP requests.

```csharp
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
var app = builder.Build();

app.MapPost("/orders/{customer}", (string customer, IEmailSender email) =>
{
    email.Send(customer, "Your order is saved.");
    return Results.Accepted();
});
```

So there are two usual ways to receive a dependency:

- **Constructor injection** is the normal one. The object can't exist without its dependencies, and they are all visible in one place.
- **Method injection** passes the dependency to one method, such as the endpoint above. Use it when only that method needs it.

A third way, **property injection**, sets a property after the object is created. The built-in container doesn't do it.

### What you must know about dependency injection

- **It separates using an object from creating it,** so you can replace the implementation, for a test or a new provider, without changing the class that uses it.
- **It doesn't need a container.** A container saves you the work of connecting many objects and of cleaning them up.
- **The container fails at run time, not at compile time.** A missing registration compiles, and throws when the object is resolved, or at start-up if the container is checked then (chapter 3).
- **An interface is useful where a second implementation is real,** such as a fake for an external system. A class can also be registered as itself: `AddScoped<OrderService>()`.
- **Its price is that the code doesn't show which implementation runs.** You have to look at the registrations.

**Questions to try:**

- [1.1 A test fails only on the last day of each month, because the code reads `DateTime.UtcNow`. What do you change?](#answer-1-1)
- [1.2 A colleague gives every class an interface "because of DI". What do you say?](#answer-1-2)

## 2. Lifetimes: transient, scoped, singleton

The container creates objects for us, so it must know how long to keep each one. The shop has three kinds of objects. The price list is large and the same for everybody, so one copy is enough. The shopping basket belongs to one request of one customer. A receipt is a new document each time.

A **lifetime** says when the container gives you an existing object, and when it creates a new one. You choose it with the registration: `AddSingleton`, `AddScoped` or `AddTransient`.

- **Transient:** a new object each time something asks the container for it. Two classes that both need a `Receipt` get two objects.
- **Singleton:** one object for the whole life of the container, so in a web application until it stops. All requests share it.
- **Scoped:** one object for each **scope**. A scope is a part of the program's work with a clear beginning and end. ASP.NET Core creates one for each HTTP request. Everything in that request gets the same object, and the next request gets a new one.

This program asks twice for each kind, in two requests. Each object gets a number when it is created:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<PriceList>();
services.AddScoped<Basket>();
services.AddTransient<Receipt>();
using var provider = services.BuildServiceProvider(validateScopes: true);

for (var request = 1; request <= 2; request++)
{
    // ASP.NET Core does this for every HTTP request.
    using var scope = provider.CreateScope();
    Console.WriteLine($"Request {request}");
    AskTwice<PriceList>(scope.ServiceProvider);
    AskTwice<Basket>(scope.ServiceProvider);
    AskTwice<Receipt>(scope.ServiceProvider);
}

static void AskTwice<T>(IServiceProvider services) where T : Numbered
{
    var first = services.GetRequiredService<T>();
    var second = services.GetRequiredService<T>();
    Console.WriteLine($"  {typeof(T).Name,-9}  object {first.Number}, "
        + $"then object {second.Number}");
}
```

The types are at the end of the same file:

```csharp
abstract class Numbered
{
    private static readonly Dictionary<Type, int> Created = [];
    public int Number { get; }
    protected Numbered() =>
        Number = Created[GetType()] = Created.GetValueOrDefault(GetType()) + 1;
}

class PriceList : Numbered;
class Basket : Numbered;
class Receipt : Numbered;
```

```text
Request 1
  PriceList  object 1, then object 1
  Basket     object 1, then object 1
  Receipt    object 1, then object 2
Request 2
  PriceList  object 1, then object 1
  Basket     object 2, then object 2
  Receipt    object 3, then object 4
```

The price list is always object 1. The basket is the same inside a request and new in the next. The receipt is new every time.

### Which lifetime to choose

| The object | Lifetime |
| --- | --- |
| Holds data of one request or one piece of work, such as a basket or a `DbContext` (explained below) | Scoped |
| Holds data that everybody shares, such as a cache, or is expensive to create, and needs only singletons | Singleton |
| Is small, and each user of it needs a fresh one | Transient |

For a service without any data, all three work. Microsoft advises [using the singleton lifetime only](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines) for data that is shared or expensive to create. If you are unsure, scoped is usually a safe choice in a web application: nothing is shared between requests.

### A singleton is shared by all requests

A singleton looks harmless until many requests use it at once. This one counts the orders:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<Statistics>();
using var provider = services.BuildServiceProvider();
var statistics = provider.GetRequiredService<Statistics>();

// Many requests use the one object at the same time.
Parallel.For(0, 1_000_000, _ => statistics.CountOrder());

Console.WriteLine("Orders placed: 1000000");
Console.WriteLine($"count++:       {statistics.Unsafe}");
Console.WriteLine($"Interlocked:   {statistics.Safe}");

class Statistics
{
    private int _unsafe;
    private int _safe;
    public int Unsafe => _unsafe;
    public int Safe => _safe;

    public void CountOrder()
    {
        _unsafe++;                         // read, add, write: three steps
        Interlocked.Increment(ref _safe);  // one step that nobody can interrupt
    }
}
```

```text
Orders placed: 1000000
count++:       424825
Interlocked:   1000000
```

`_unsafe++` reads the number, adds one and writes it back. Two threads can read the same value, and then one count is lost. Your number will differ on each run. So **a singleton must be safe for many threads.** The container doesn't do this for you. The choices, the best one first:

- **Have no data that changes.** Most services are like this.
- **Use what is built for many threads,** such as `ConcurrentDictionary` or `Interlocked`.
- **Use a lock** around the data, and keep the work inside it short.

With `ConcurrentDictionary.GetOrAdd`, two threads can both run the function that creates a value, and only one result is kept. If that function is expensive or changes something, store a `Lazy<T>` as the value: two `Lazy` objects may be created, but only the one that is kept ever runs the function.

Also, "singleton" means one object **in one container**, so one for each running process. If the shop runs on three servers, there are three caches, and they can hold different values.

### Why DbContext is scoped

`DbContext` is the class of Entity Framework Core that reads and saves data. `AddDbContext` registers it as scoped, and there are [two reasons](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/):

- **It is one unit of work.** It remembers the objects that it has loaded and the changes to them, and `SaveChanges` saves the changes together. Two requests must not share that memory.
- **It isn't safe for many threads.** It can run only one operation at a time.

A request is not always what a scope stands for. In a Blazor Server application, where the user interface runs on the server over a lasting connection, a scope lasts [as long as the user's connection](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection), which can be hours. In a console program or a background worker, there is no scope until you create one.

### What you must know about lifetimes

- **Transient means new for each resolve, not for each method call.** An object that received a transient keeps that one object as long as it lives.
- **Scoped means one for each scope,** and in ASP.NET Core a request is a scope.
- **Singleton means one for each container,** so one for each process, shared by all requests and threads.
- **A singleton must be thread-safe,** because requests run at the same time.
- **`DbContext` is scoped,** because it holds the changes of one unit of work and can't be used by two threads at once.
- **Don't keep data of one user in a singleton field.** The next request sees it.
- **Choose by the data:** scoped for data of one request, singleton for data that all share or that is expensive to create, transient for a small object that each user needs fresh.

**Questions to try:**

- [2.1 Which lifetime for a `DbContext`, a price calculator without fields, an exchange rate cache, and the current customer's company?](#answer-2-1)
- [2.2 A service with a `Dictionary` field sometimes throws under load, and never on your computer. Why?](#answer-2-2)
- [2.3 After a price change, customers see the old and the new price in turns. Why?](#answer-2-3)

## 3. Captive dependencies

A developer sees that the shop reads prices all the time, and makes the `PriceReader` a singleton, so that it is created only once. It uses the `DbContext`, which is scoped. The program still reads the price from the database on every call. Then an administrator changes the price:

```csharp
#:package Microsoft.EntityFrameworkCore.Sqlite@10.0.16
#:property PublishAot=false
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

// A database in memory. It lives as long as this connection is open.
var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

var services = new ServiceCollection();
services.AddDbContext<ShopDb>(o => o.UseSqlite(connection));   // scoped
services.AddSingleton<PriceReader>();                          // singleton
using var provider = services.BuildServiceProvider();          // no checks yet

using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
    db.Database.EnsureCreated();
    db.Add(new Product { Id = 1, Name = "Keyboard", Price = 49 });
    db.SaveChanges();
}

ShowPrice("Request 1");

using (var scope = provider.CreateScope())        // an administrator
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
    db.Products.ExecuteUpdate(p => p.SetProperty(x => x.Price, 59m));
    var now = db.Products.Select(x => x.Price).Single();
    Console.WriteLine($"The price in the database is now {now}");
}

ShowPrice("Request 2");

void ShowPrice(string request)
{
    using var scope = provider.CreateScope();
    var reader = scope.ServiceProvider.GetRequiredService<PriceReader>();
    Console.WriteLine($"{request} reads {reader.PriceOf(1)}");
}
```

The types are at the end of the same file:

```csharp
class PriceReader(ShopDb db)
{
    // This line runs a query every time.
    public decimal PriceOf(int id) => db.Products.Single(p => p.Id == id).Price;
}

class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
}

class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
```

```text
Request 1 reads 49.0
The price in the database is now 59.0
Request 2 reads 49.0
```

The database says 59, and the second request reads 49. The singleton was created once, with one `DbContext`, and it holds that context for ever. The second query does run. But the context keeps one object for each row that it has loaded, so that your unsaved changes aren't overwritten. So it returns the object that it already has, with the old price.

This is a **captive dependency**: a service holds a dependency with a shorter lifetime, so the dependency lives as long as the service that holds it, the **holder**. The `DbContext` was registered as scoped, and it behaves like a singleton. The rule is that **a service should only depend on services that live at least as long as it does.**

### The same context for two requests

Old data is one result. There is a second one: all requests use the one context, and a `DbContext` refuses to run two operations at once:

```csharp
#:package Microsoft.EntityFrameworkCore.Sqlite@10.0.16
#:property PublishAot=false
using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();
var options = new DbContextOptionsBuilder<ShopDb>()
    .UseSqlite(connection)
    .AddInterceptors(new SlowNetwork())
    .Options;

using var db = new ShopDb(options);      // one context for everybody
db.Database.EnsureCreated();

try
{
    // Two requests arrive at the same moment.
    await Task.WhenAll(db.Products.ToListAsync(), db.Products.ToListAsync());
}
catch (InvalidOperationException error)
{
    Console.WriteLine(error.Message);
}
```

The types are at the end of the same file:

```csharp
class Product { public int Id { get; set; } }

class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

// Makes every query take a moment, as with a database on another computer.
class SlowNetwork : DbCommandInterceptor
{
    public override async ValueTask<InterceptionResult<DbDataReader>>
        ReaderExecutingAsync(DbCommand command, CommandEventData data,
            InterceptionResult<DbDataReader> result,
            CancellationToken token = default)
    {
        await Task.Delay(100, token);
        return result;
    }
}
```

```text
A second operation was started on this context instance before a previous
  operation completed. This is usually caused by different threads concurrently
  using the same instance of DbContext. For more information on how to avoid
  threading issues with DbContext, see
  https://go.microsoft.com/fwlink/?linkid=2097913.
```

On a developer's computer, with one request at a time, this doesn't happen. It appears in production, under load. The one context also keeps more and more objects in memory, and a change that failed stays in it (chapter 4). The same message can appear without any captive dependency, when code starts a query without `await` and then a second one.

### Scope validation finds it

The container can check the lifetimes. This check is called **scope validation**, and ASP.NET Core [switches it on only in Development](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview), the environment name that is normal on a developer's computer:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

foreach (var environment in new[] { "Production", "Development" })
{
    var builder = WebApplication.CreateBuilder(
        new WebApplicationOptions { EnvironmentName = environment });
    builder.Logging.ClearProviders();
    builder.Services.AddScoped<ShopDb>();
    builder.Services.AddSingleton<PriceReader>();   // needs the scoped ShopDb
    try
    {
        using var app = builder.Build();
        Console.WriteLine($"{environment}: the application starts");
    }
    catch (AggregateException error)
    {
        var cause = error.InnerExceptions[0].InnerException!;
        Console.WriteLine($"{environment}: {cause.Message}");
    }
}

class ShopDb;
class PriceReader(ShopDb db)
{
    public ShopDb Database => db;
}
```

```text
Production: the application starts
Development: Cannot consume scoped service 'ShopDb' from singleton
  'PriceReader'.
```

In Development, the application doesn't start, and the message names both services. In Production, the same mistake starts and runs. Two checks are at work. Scope validation refuses a scoped service where there is no scope, at the moment when it is resolved. **Validation on build** tries every registration at start-up, to see that it can be created. So `ValidateScopes` alone reports a captive dependency only at the first use, and `ValidateOnBuild` alone doesn't look at lifetimes. Together, they report it at start-up. The checks do extra work, and you can switch them on everywhere:

```csharp
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;    // no scoped service without a scope
    options.ValidateOnBuild = true;   // can every registration be created?
});
```

### What the checks don't see

A **factory registration** gives the container a function that builds the object. For a singleton, this function receives the **root provider**, which is the container itself, outside any scope. So, with scope validation on, asking it for a scoped service fails, and without it, the singleton gets a captive one.

With both checks on, these three mistakes still pass the start:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

// Development: ValidateScopes and ValidateOnBuild are both switched on.
var builder = WebApplication.CreateBuilder(
    new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.Services.AddScoped<ShopDb>();
builder.Services.AddTransient<Formatter>();
builder.Services.AddHttpClient<PaymentClient>();       // a transient service
builder.Services.AddSingleton<Report>();               // takes the transient
builder.Services.AddSingleton<Checkout>();             // takes the HTTP client
builder.Services.AddSingleton(                         // registered with a factory
    provider => new Mailer(provider.GetRequiredService<ShopDb>()));

using var app = builder.Build();
Console.WriteLine("The application starts");

using (var first = app.Services.CreateScope())
using (var second = app.Services.CreateScope())
{
    var one = first.ServiceProvider.GetRequiredService<Report>().Formatter;
    var two = second.ServiceProvider.GetRequiredService<Report>().Formatter;
    Console.WriteLine($"Two requests, same Formatter: {ReferenceEquals(one, two)}");

    app.Services.GetRequiredService<Checkout>();
    Console.WriteLine("Singleton with an HTTP client: no error");

    try
    {
        first.ServiceProvider.GetRequiredService<Mailer>();
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine($"Factory: {error.Message}");
    }
}
```

The types are at the end of the same file:

```csharp
class ShopDb;
class Formatter;
class Report(Formatter formatter) { public Formatter Formatter => formatter; }
class PaymentClient(HttpClient http) { public HttpClient Http => http; }
class Checkout(PaymentClient client) { public PaymentClient Client => client; }
class Mailer(ShopDb db) { public ShopDb Database => db; }
```

```text
The application starts
Two requests, same Formatter: True
Singleton with an HTTP client: no error
Factory: Cannot resolve scoped service 'ShopDb' from root provider.
```

- **A transient inside a singleton is allowed.** The `Formatter` lives for ever. That is fine if it holds no data, and a bug if it does, or if it isn't thread-safe.
- **A typed HTTP client inside a singleton is allowed, too.** A typed client is a class that receives an `HttpClient`, and it is transient. .NET creates it with `IHttpClientFactory`, which also renews the part that holds the open connections, the **handler**, every two minutes by default, so that a new address of a server is noticed. A singleton keeps its one client for ever, so the renewal never reaches it. Since .NET 9, the default handler [closes old connections itself](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/9.0/default-handler), so usually nothing goes wrong. With a handler that you configure yourself and without a limit for the age of a connection (`PooledConnectionLifetime`), or before .NET 9, the singleton can go on calling the old address. So in a singleton, [inject `IHttpClientFactory`](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#avoid-typed-clients-in-singleton-services) and create a client when you need it.
- **A factory registration isn't looked into at start-up.** The mistake appears when the object is first resolved.

Start-up validation also skips [open generic registrations](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.serviceprovideroptions.validateonbuild), which register a generic class without its type argument (chapter 6), and controllers, which the framework creates itself. A controller with a missing dependency fails on its first request.

### Middleware is a hidden singleton

**Middleware** is code that every request passes through. A middleware class of the usual kind is created once, when the application starts. So its constructor is like the constructor of a singleton:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

await Run<WrongMiddleware>();
await Run<RightMiddleware>();

static async Task Run<TMiddleware>()
{
    var builder = WebApplication.CreateBuilder(
        new WebApplicationOptions { EnvironmentName = "Development" });
    builder.Logging.ClearProviders();
    builder.WebHost.UseUrls("http://127.0.0.1:0");   // any free port
    builder.Services.AddScoped<ShopDb>();
    await using var app = builder.Build();

    try
    {
        app.UseMiddleware<TMiddleware>();
        app.MapGet("/", () => "OK");
        await app.StartAsync();
        using var client = new HttpClient();
        var answer = await client.GetStringAsync(app.Urls.First());
        Console.WriteLine($"{typeof(TMiddleware).Name}: {answer}");
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine($"{typeof(TMiddleware).Name}: {error.Message}");
    }
}
```

The types are at the end of the same file:

```csharp
class ShopDb;

class WrongMiddleware(RequestDelegate next, ShopDb db)
{
    // Created once, when the application starts, so db would live for ever.
    public Task InvokeAsync(HttpContext context) => next(context);
    public ShopDb Database => db;
}

class RightMiddleware(RequestDelegate next)
{
    // Parameters of InvokeAsync come from the scope of the request.
    public Task InvokeAsync(HttpContext context, ShopDb db) => next(context);
}
```

```text
WrongMiddleware: Cannot resolve scoped service 'ShopDb' from root provider.
RightMiddleware: OK
```

Put scoped services into the parameters of `InvokeAsync`. Another way is to implement `IMiddleware` and to register the class as scoped or transient. Then the framework takes it from the scope of each request. Without validation, the wrong version runs, with one `ShopDb` for all requests.

### How to fix a captive dependency

| The situation | The fix |
| --- | --- |
| The holder doesn't need to live so long | Make the holder scoped. This is the usual fix |
| The dependency holds no data and is thread-safe | Make the dependency a singleton |
| The holder needs only a value, such as the customer's company | Pass the value as a method parameter |
| The holder must live long and needs a `DbContext` | Create a scope, or use a context factory (chapter 4) |

### What you must know about captive dependencies

- **A captive dependency is a shorter-living service held by a longer-living one.** It then lives as long as its holder.
- **The usual fix is to make the holder scoped.** A holder that must live long creates a scope, or uses a context factory.
- **The signs are old data, "A second operation was started", growing memory and data of the wrong company.** They often appear only under load.
- **Scope validation is on in Development only, by default.** A test or a server that runs under another environment name has no check.
- **No check finds a captured transient,** so look at what each singleton takes in its constructor.
- **A singleton keeps a typed client for ever,** so the factory can't renew its connections, and no check reports it. Use `IHttpClientFactory` there.
- **Middleware of the usual kind is created once.** Its scoped dependencies belong in `InvokeAsync`.

**Questions to try:**

- [3.1 A singleton takes a scoped `TenantContext`, which says which company (the tenant) the request belongs to. What happens?](#answer-3-1)
- [3.2 After the payment provider changes its servers, your service fails until it is restarted. What do you suspect?](#answer-3-2)
- [3.3 You want to switch on both checks in a large application that has never had them in production. How?](#answer-3-3)

## 4. Scopes that you create: background work

The shop writes invoices in the background, after the customer has gone. In .NET, such work runs in a **hosted service**, usually a class that inherits from `BackgroundService`. It starts with the application and runs until it stops. `AddHostedService` registers it as a singleton, so it must not receive a `DbContext` in its constructor. With scope validation on, the application doesn't start. Without it, the worker silently gets a captive one. There is also no request, so nobody creates a scope.

So the worker creates its own. It asks for an `IServiceScopeFactory`, which is a singleton, and [creates a scope for each piece of work](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service):

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.EntityFrameworkCore.Sqlite@10.0.16
#:property PublishAot=false
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

var builder = Host.CreateApplicationBuilder(
    new HostApplicationBuilderSettings { EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.Services.AddDbContext<ShopDb>(o => o.UseSqlite(connection));
builder.Services.AddHostedService<InvoiceWorker>();      // a singleton
using var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
    db.Database.EnsureCreated();
}
await host.RunAsync();
```

The types are at the end of the same file:

```csharp
class InvoiceWorker(IServiceScopeFactory scopes, IHostApplicationLifetime app)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        // Order 2 arrives with an invoice number that order 1 already has.
        (int Order, string Invoice)[] work = [(1, "A-1"), (2, "A-1"), (3, "A-3")];

        foreach (var (order, invoice) in work)
        {
            // One scope, and so one new context, for each order.
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
            try
            {
                db.Add(new Invoice { Number = invoice, OrderId = order });
                await db.SaveChangesAsync(stop);
                Console.WriteLine($"Order {order}: saved");
            }
            catch (DbUpdateException error)
            {
                var cause = error.InnerException!.Message;
                Console.WriteLine($"Order {order}: {cause}");
            }
        }
        app.StopApplication();
    }
}

class Invoice
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public int OrderId { get; set; }
}

class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    protected override void OnModelCreating(ModelBuilder model) =>
        model.Entity<Invoice>().HasIndex(i => i.Number).IsUnique();
}
```

```text
Order 1: saved
Order 2: SQLite Error 19: 'UNIQUE constraint failed: Invoices.Number'.
Order 3: saved
```

The scope is the unit of work: everything inside it shares one context, and when it ends, the context is thrown away. `CreateAsyncScope` is used with `await using`, so that services which close asynchronously can do so.

### Where the scope begins and ends

It is tempting to create one scope when the worker starts, and to use it for everything. These are the changed lines:

```csharp
// WRONG: one scope, and so one context, for all orders.
await using var scope = scopes.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<ShopDb>();

foreach (var (order, invoice) in work)
{
    // ... the same try and catch as before
}
```

```text
Order 1: saved
Order 2: SQLite Error 19: 'UNIQUE constraint failed: Invoices.Number'.
Order 3: SQLite Error 19: 'UNIQUE constraint failed: Invoices.Number'.
```

Order 3 has nothing wrong with it. But the invoice of order 2 is still in the context, waiting to be saved, so the next `SaveChanges` tries it again and fails again. From now on, this worker can't save anything. With a scope for each order, one bad order fails alone.

### Exceptions in a hosted service

A hosted service must catch its exceptions. By default, an exception that leaves `ExecuteAsync` [stops the whole application](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling). Before .NET 11, the program then ended as if all had gone well. Since .NET 11, it [ends with an error](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure).

### A new scope has new, empty objects

A scoped service often holds facts about the current work, such as which company it is for. In a web request, a middleware usually fills this object from the signed-in user. In a scope that you create, nobody fills it:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddScoped<TenantContext>();
services.AddScoped<InvoiceJob>();
using var provider = services.BuildServiceProvider(validateScopes: true);

foreach (var company in new[] { "Acme", "Globex" })
{
    using var scope = provider.CreateScope();
    // A new scope has an empty TenantContext. We fill it first.
    scope.ServiceProvider.GetRequiredService<TenantContext>().Company = company;
    scope.ServiceProvider.GetRequiredService<InvoiceJob>().Run();
}

using (var scope = provider.CreateScope())           // somebody forgot to fill it
{
    scope.ServiceProvider.GetRequiredService<InvoiceJob>().Run();
}
```

The types are at the end of the same file:

```csharp
class TenantContext
{
    public string? Company { get; set; }
}

class InvoiceJob(TenantContext tenant)
{
    public void Run() =>
        Console.WriteLine($"Invoices for: {tenant.Company ?? "(no company!)"}");
}
```

```text
Invoices for: Acme
Invoices for: Globex
Invoices for: (no company!)
```

So pass the company with the work, and fill the object as the first step of each new scope. Code that needs the company should fail when it is empty, and never fall back to a default.

### Work that goes on after the request

To answer quickly, a developer starts the slow work and returns at once:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.EntityFrameworkCore.Sqlite@10.0.16
#:property PublishAot=false
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");           // any free port
builder.Services.AddDbContext<ShopDb>(o => o.UseSqlite("Data Source=:memory:"));
await using var app = builder.Build();
var done = new TaskCompletionSource();

app.MapPost("/orders", (ShopDb db) =>
{
    // WRONG: the task uses the context that belongs to the request.
    _ = Task.Run(async () =>
    {
        await Task.Delay(500);                  // the answer is long gone
        try
        {
            await db.Database.ExecuteSqlRawAsync("SELECT 1");
            Console.WriteLine("Background work: done");
        }
        catch (ObjectDisposedException error)
        {
            Console.WriteLine($"Background work: {error.Message.Split('.')[0]}.");
        }
        done.SetResult();
    });
    return Results.Accepted();
});

await app.StartAsync();
using var client = new HttpClient { BaseAddress = new(app.Urls.First()) };
var response = await client.PostAsync("/orders", null);
Console.WriteLine($"The client got: {(int)response.StatusCode}");
await done.Task;
```

The types are at the end of the same file:

```csharp
class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options);
```

```text
The client got: 202
Background work: Cannot access a disposed context instance.
```

The scope of the request ended with the answer, and the container disposed the context. The task still holds it. The task needs a scope of its own:

```csharp
app.MapPost("/orders", (IServiceScopeFactory scopes) =>
{
    _ = Task.Run(async () =>
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
        // ... the work
    });
    return Results.Accepted();
});
```

This removes the exception, but not the real weakness: if the application restarts, the work is lost, and nobody knows. For work that matters, save it in a queue or a database table first, and let a hosted service do it. Also pass plain values, such as the order number, into background work, and not `HttpContext` or loaded objects. Loaded objects belong to a context that is disposed with the request, and `HttpContext` [belongs to the request and isn't thread-safe](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-context).

### Several operations at the same time

A report needs two counts, and runs both queries at once. One context can't do that. A **context factory**, registered with `AddDbContextFactory`, creates a new context whenever you ask:

```csharp
#:package Microsoft.EntityFrameworkCore.Sqlite@10.0.16
#:property PublishAot=false
using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

const string Database = "Data Source=shop;Mode=Memory;Cache=Shared";
using var keepAlive = new SqliteConnection(Database);
keepAlive.Open();
var network = new SlowNetwork();

var services = new ServiceCollection();
services.AddDbContextFactory<ShopDb>(
    o => o.UseSqlite(Database).AddInterceptors(network));
using var provider = services.BuildServiceProvider(validateScopes: true);
var factory = provider.GetRequiredService<IDbContextFactory<ShopDb>>();

using (var db = factory.CreateDbContext())
{
    db.Database.EnsureCreated();
    db.AddRange(new Order { Status = "New" }, new Order { Status = "Paid" });
    db.SaveChanges();
}

// Two queries at the same time, each with a context of its own.
var counts = await Task.WhenAll(Count("New"), Count("Paid"));
Console.WriteLine($"New: {counts[0]}, paid: {counts[1]}");
Console.WriteLine($"Queries running at the same moment: {network.Most}");

async Task<int> Count(string status)
{
    await using var db = await factory.CreateDbContextAsync();  // we dispose it
    return await db.Orders.CountAsync(o => o.Status == status);
}
```

The types are at the end of the same file:

```csharp
class Order
{
    public int Id { get; set; }
    public required string Status { get; set; }
}

class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}

// Makes every query take a moment, and counts the queries that overlap.
class SlowNetwork : DbCommandInterceptor
{
    private int _running;
    public int Most { get; private set; }

    public override async ValueTask<InterceptionResult<DbDataReader>>
        ReaderExecutingAsync(DbCommand command, CommandEventData data,
            InterceptionResult<DbDataReader> result,
            CancellationToken token = default)
    {
        Most = Math.Max(Most, Interlocked.Increment(ref _running));
        await Task.Delay(100, token);
        Interlocked.Decrement(ref _running);
        return result;
    }
}
```

```text
New: 1, paid: 1
Queries running at the same moment: 2
```

The container didn't create these contexts in a scope, so **you dispose them,** here with `await using`.

### Scoped services at start-up

A scope is also needed when the application starts, for example to add first data. `app.Services` is the root of the container, and a scoped service must not come from it:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
    // ... prepare the data
}
```

### What you must know about your own scopes

- **A request is a scope that the framework creates for you.** Everywhere else, you create it with `IServiceScopeFactory`.
- **Create one scope for each unit of work,** such as one message or one order, and not one for the life of the worker.
- **A failed change stays in the context.** A new scope gives a clean one.
- **A new scope has new scoped objects.** What a middleware fills in a request, you fill yourself.
- **A background task must not use the services of a request,** because they are disposed when the request ends.
- **Work started with `Task.Run` is lost on a restart.** Important work needs a queue that survives it.
- **Run operations at the same time only with a context for each,** from a context factory or separate scopes.

**Questions to try:**

- [4.1 A worker receives 20 messages and processes 5 at a time. Where do you create scopes?](#answer-4-1)
- [4.2 To save time, a worker creates one scope for each batch of 500 messages. Is that fine?](#answer-4-2)
- [4.3 The confirmation email that is started after the response sometimes never arrives. What do you do?](#answer-4-3)

## 5. Disposal: who cleans up

Some objects hold something that must be given back, such as a database connection or a file. In C#, such a class implements `IDisposable`, and `Dispose` gives it back. With DI, the class that uses the object didn't create it. So who calls `Dispose`?

**The rule is: the one who creates an object disposes it.** The container disposes what it created: scoped and transient objects when their scope ends, and singletons when the application stops. It doesn't dispose an object that you created and gave to it:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<PriceList>();              // the container creates it
services.AddSingleton(new ExchangeRates());      // we create it
services.AddScoped<UnitOfWork>();
services.AddTransient<Receipt>();

using (var provider = services.BuildServiceProvider())
{
    using (var scope = provider.CreateScope())
    {
        var s = scope.ServiceProvider;
        s.GetRequiredService<PriceList>();
        s.GetRequiredService<ExchangeRates>();
        s.GetRequiredService<UnitOfWork>();
        s.GetRequiredService<Receipt>();
        Console.WriteLine("The request ends");
    }
    Console.WriteLine("The application stops");
}
```

The types are at the end of the same file:

```csharp
abstract class Disposable : IDisposable
{
    public void Dispose() => Console.WriteLine($"  disposed: {GetType().Name}");
}

class PriceList : Disposable;
class ExchangeRates : Disposable;
class UnitOfWork : Disposable;
class Receipt : Disposable;
```

```text
The request ends
  disposed: Receipt
  disposed: UnitOfWork
The application stops
  disposed: PriceList
```

The objects of the scope are disposed in the opposite order of their creation. `PriceList` follows when the application stops. `ExchangeRates` is missing, because we created it with `new` and [registered the finished object](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines). `AddSingleton<ExchangeRates>()` would let the container create and dispose it.

So a class doesn't dispose what it receives. If `OrderService` puts a `using` around an injected, shared service, every later user gets a closed object.

### A disposable transient can fill the memory

To dispose an object later, the container must keep it. This matters for an object that is both disposable and transient:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<Report>();                 // disposable and transient
using var provider = services.BuildServiceProvider();

Show("From the root provider", Create(() => provider.GetRequiredService<Report>()));

Show("From a scope each time", Create(() =>
{
    using var scope = provider.CreateScope();
    return scope.ServiceProvider.GetRequiredService<Report>();
}));

// Creates 1000 reports and keeps only weak references to them, which don't
// stop the garbage collector from removing an object.
[MethodImpl(MethodImplOptions.NoInlining)]
static List<WeakReference> Create(Func<Report> create) =>
    Enumerable.Range(0, 1000).Select(_ => new WeakReference(create())).ToList();

static void Show(string title, List<WeakReference> reports)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    var alive = reports.Count(r => r.IsAlive);
    Console.WriteLine($"{title}: {alive} of 1000 in memory");
}
```

The types are at the end of the same file:

```csharp
class Report : IDisposable
{
    private readonly byte[] _data = new byte[10_000];
    public int Size => _data.Length;
    public void Dispose() { }
}
```

```text
From the root provider: 1000 of 1000 in memory
From a scope each time: 0 of 1000 in memory
```

The **root provider** is the container itself, outside any scope. What it creates is disposed only when the application stops, so it keeps all 1,000 reports, and memory grows with each call. The same happens inside a scope that lives very long, such as the single long scope of the wrong worker in chapter 4.

To fix it, resolve such objects inside a short scope. Or don't let the container own them: register a **factory class,** such as the context factory of chapter 4. It creates a new object each time you call it, and you dispose it. (A factory registration, in chapter 6, is different: the container disposes what its function returns.)

### Asynchronous disposal

Some classes can only close asynchronously: they implement `IAsyncDisposable` and not `IDisposable`. A scope that is closed with a plain `using` can't do that:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddScoped<FileUpload>();
await using var provider = services.BuildServiceProvider();

try
{
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<FileUpload>();
}                                        // the synchronous Dispose runs here
catch (InvalidOperationException error)
{
    Console.WriteLine(error.Message);
}

await using (var scope = provider.CreateAsyncScope())
{
    scope.ServiceProvider.GetRequiredService<FileUpload>();
}                                        // DisposeAsync runs here
```

The types are at the end of the same file:

```csharp
class FileUpload : IAsyncDisposable      // and not IDisposable
{
    public ValueTask DisposeAsync()
    {
        Console.WriteLine("The upload is closed");
        return ValueTask.CompletedTask;
    }
}
```

```text
'FileUpload' type only implements IAsyncDisposable. Use DisposeAsync to dispose
  the container.
The upload is closed
```

ASP.NET Core closes its request scopes asynchronously. In your own code, prefer `CreateAsyncScope` with `await using`.

### When Dispose throws

In .NET 10 and earlier, one exception from `Dispose` stops the cleaning up, and the objects that would follow are never disposed. Since .NET 11, the container [disposes all the others first](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions), and then throws the error, or an `AggregateException` if there were several.

### What you must know about disposal

- **The container disposes what it creates,** when the scope ends or, for singletons, when the application stops.
- **It doesn't dispose an instance that you registered,** such as `AddSingleton(new X())`.
- **Don't dispose an injected service.** You don't own it, and others may use it.
- **The root provider keeps every disposable transient that it creates until the application stops,** which looks like a memory leak.
- **What a factory class creates for you, you dispose,** such as a context from `IDbContextFactory`.
- **Use `await using` with your own scopes,** because a plain `using` fails for a service that only disposes asynchronously.

**Questions to try:**

- [5.1 To stop the leak, a developer adds `using` around each report that comes from the root provider. Is the leak gone?](#answer-5-1)
- [5.2 The memory of a service grows until it restarts. How do you find out whether DI is the cause?](#answer-5-2)

## 6. Several implementations of one service

The shop now tells customers about a shipped parcel by email or by text message. There are two classes behind one interface, `INotifier`. What does a constructor that asks for one `INotifier` get?

The program registers them in several ways, which the list after it explains:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

var services = new ServiceCollection();
services.AddSingleton<INotifier, EmailNotifier>();
services.AddSingleton<INotifier, SmsNotifier>();
services.TryAddSingleton<INotifier, PushNotifier>();   // INotifier exists: ignored

services.AddKeyedSingleton<INotifier, EmailNotifier>("email");
services.AddKeyedSingleton<INotifier, SmsNotifier>("sms");
services.AddTransient<OrderShipped>();

using var provider = services.BuildServiceProvider();

var one = provider.GetRequiredService<INotifier>();
var all = provider.GetServices<INotifier>();
Console.WriteLine($"One:  {one.GetType().Name}");
Console.WriteLine($"All:  {string.Join(", ", all.Select(n => n.GetType().Name))}");

var shipped = provider.GetRequiredService<OrderShipped>();
shipped.Notify("sms");       // the customer's choice, known only at run time
shipped.Notify(null);        // the customer chose nothing
```

The types are at the end of the same file:

```csharp
interface INotifier { void Send(string text); }
class EmailNotifier : INotifier
{
    public void Send(string text) => Console.WriteLine($"Email: {text}");
}
class SmsNotifier : INotifier
{
    public void Send(string text) => Console.WriteLine($"SMS:   {text}");
}
class PushNotifier : INotifier
{
    public void Send(string text) => Console.WriteLine($"Push:  {text}");
}

class OrderShipped(IServiceProvider services,
    [FromKeyedServices("email")] INotifier usual)
{
    public void Notify(string? channel)
    {
        var notifier = channel is null
            ? usual
            : services.GetRequiredKeyedService<INotifier>(channel);
        notifier.Send("Your parcel is on the way.");
    }
}
```

```text
One:  SmsNotifier
All:  EmailNotifier, SmsNotifier
SMS:   Your parcel is on the way.
Email: Your parcel is on the way.
```

- **One object: the last registration wins.** A constructor with `INotifier` gets the `SmsNotifier`.
- **All objects: ask for `IEnumerable<INotifier>`,** and you get every registration, in the order of registration. This fits rules or handlers that must all run.
- **`TryAdd` registers only if the service has no registration yet.** A library uses it, so that it doesn't replace what the application has registered. `TryAddEnumerable` adds one more implementation to a list, unless the same one is already there.
- **Keyed services, since .NET 8,** give each registration a name, the **key**. `[FromKeyedServices("email")]` picks one in a constructor. They are registered apart: the two plain registrations and the two keyed ones don't mix.

When the key is only known at run time, such as the customer's choice, resolve by key with `GetRequiredKeyedService`, as `OrderShipped` does. Keep that in one small factory class, and give the other classes the result.

### One object behind two interfaces

A price cache has an interface for reading and one for writing. `AddSingleton<IPriceReader, PriceCache>()` and `AddSingleton<IPriceWriter, PriceCache>()` look right, and create **two** caches, because a lifetime counts for each registration. Register the class once, and let both interfaces point to it:

```csharp
services.AddSingleton<PriceCache>();
services.AddSingleton<IPriceReader>(p => p.GetRequiredService<PriceCache>());
services.AddSingleton<IPriceWriter>(p => p.GetRequiredService<PriceCache>());
```

The same is needed when other classes must use a hosted service, because `AddHostedService` doesn't register the class under its own type: register it as a singleton, and add it with `AddHostedService(p => p.GetRequiredService<MailWorker>())`.

### Add behaviour around a service

Every email should be written to the log, and we don't want to change the sender. A **decorator** is a class with the same interface that wraps the real one:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<SmtpEmailSender>();
services.AddTransient<IEmailSender>(provider =>
    new LoggingEmailSender(provider.GetRequiredService<SmtpEmailSender>()));

using var provider = services.BuildServiceProvider();
provider.GetRequiredService<IEmailSender>().Send("maria@shop.test");

interface IEmailSender { void Send(string recipient); }

class SmtpEmailSender : IEmailSender
{
    public void Send(string recipient) =>
        Console.WriteLine($"SMTP: to {recipient}");
}

// Same interface, and it wraps the real one.
class LoggingEmailSender(IEmailSender inner) : IEmailSender
{
    public void Send(string recipient)
    {
        Console.WriteLine("Log: sending");
        inner.Send(recipient);
        Console.WriteLine("Log: sent");
    }
}
```

```text
Log: sending
SMTP: to maria@shop.test
Log: sent
```

This is a factory registration, as in chapter 3: the function receives the provider and builds the object. Use one when the constructor needs something that the container can't find by type, such as a value from the configuration. The built-in container has no special method for decorators. The [Scrutor](https://github.com/khellang/Scrutor) library adds one.

### Open generics

A **repository** is a class that reads and saves one kind of object. One registration can serve a whole family of such types:

```csharp
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
```

Asking for `IRepository<Order>` now creates a `Repository<Order>`. It is scoped, because a repository usually needs a `DbContext`. The logger, `ILogger<T>`, is an open generic registration, too.

### Two mistakes that the container reports

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;

// Two services that need each other.
Try<OrderService>(s =>
{
    s.AddScoped<OrderService>();
    s.AddScoped<InvoiceService>();
});

// Two constructors, and the container can use both of them.
Try<ReportService>(s =>
{
    s.AddSingleton<Clock>();
    s.AddSingleton<Printer>();
    s.AddSingleton<ReportService>();
});

static void Try<T>(Action<IServiceCollection> register) where T : notnull
{
    var services = new ServiceCollection();
    register(services);
    try
    {
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<T>();
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine(error.Message);
        Console.WriteLine();
    }
}
```

The types are at the end of the same file:

```csharp
class OrderService(InvoiceService invoices)
{
    public InvoiceService Invoices => invoices;
}
class InvoiceService(OrderService orders)
{
    public OrderService Orders => orders;
}

class Clock;
class Printer;
class ReportService
{
    public ReportService(Clock clock) { }
    public ReportService(Printer printer) { }
}
```

```text
A circular dependency was detected for the service of type 'OrderService'.
OrderService -> InvoiceService -> OrderService

Unable to activate type 'ReportService'. The following constructors are
  ambiguous:
Void .ctor(Clock)
Void .ctor(Printer)
```

A **circular dependency** means that services need each other, so none can be created first. Move the part that both need into a third class, or let one publish an event instead of calling back. Resolving later through `IServiceProvider` only hides the circle. With **several constructors,** the container takes the one with the most parameters that it can all supply. If there is no clear choice, it throws. A service should have one public constructor.

### What you must know about registrations

- **The last registration wins** for a single service, and `IEnumerable<T>` returns all of them.
- **`TryAdd` keeps an existing registration,** and `Add` adds one that then wins.
- **Keyed services select by name.**
- **Two registrations are two objects,** even for one class. Register the class once, and let both interfaces return it.
- **A decorator needs a factory registration** in the built-in container, or a library.
- **A circular dependency means mixed responsibilities.** Split the classes.

**Questions to try:**

- [6.1 The payment provider depends on the customer's country. How do you design the registration?](#answer-6-1)
- [6.2 Add caching to `IProductRepository` without changing the class. How?](#answer-6-2)
- [6.3 Your team writes a library that other teams add to their applications. How do you register its services?](#answer-6-3)

## 7. Configuration and options

The shop's email server is different on a developer's computer and in production, and the discount changes with each campaign. Such values don't belong in the code. ASP.NET Core collects them from several **sources** into one `IConfiguration`, and [a later source overwrites an earlier one](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration). By default, the order is: `appsettings.json`, then `appsettings.{Environment}.json`, then user secrets (in Development only), then environment variables, then the command line.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

// The program writes its own settings files, so that it is complete.
var folder = Directory.CreateTempSubdirectory().FullName;
File.WriteAllText(Path.Combine(folder, "appsettings.json"), """
    { "Shop": { "Currency": "EUR", "PageSize": 20, "Name": "Shop" } }
    """);
File.WriteAllText(Path.Combine(folder, "appsettings.Production.json"), """
    { "Shop": { "PageSize": 50 } }
    """);
Environment.SetEnvironmentVariable("Shop__Currency", "USD");   // two underscores

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    ContentRootPath = folder,
    EnvironmentName = "Production",
    Args = ["--Shop:Name=Corner Shop"]                          // command line
});

var configuration = builder.Configuration;
Console.WriteLine($"Name:     {configuration["Shop:Name"]}");
Console.WriteLine($"Currency: {configuration["Shop:Currency"]}");
Console.WriteLine($"PageSize: {configuration["Shop:PageSize"]}");
Directory.Delete(folder, recursive: true);
```

```text
Name:     Corner Shop
Currency: USD
PageSize: 50
```

Each value comes from the last source that has it. `PageSize` comes from the Production file, `Currency` from the environment variable, and `Name` from the command line. In an environment variable, two underscores stand for the colon.

Passwords and keys don't belong in `appsettings.json`, which is stored with the code. Use user secrets on your computer, and a secret store such as Azure Key Vault or AWS Secrets Manager in production.

### The options pattern

Reading strings such as `configuration["Shop:Discount"]` all over the code is fragile. With the **options pattern**, a **section**, the settings under one name such as `Shop`, is copied into the properties of a class. This is called **binding**, and services receive that class:

```csharp
class ShopOptions { public int Discount { get; set; } }

builder.Services.Configure<ShopOptions>(
    builder.Configuration.GetSection("Shop"));
```

A service can ask for it in three ways, and they differ in **when the value is read:**

- **`IOptions<T>`** is a singleton. It reads the value the first time it is used, and never again.
- **`IOptionsSnapshot<T>`** is scoped. Each request reads the current value once and keeps it, so one request sees one value from start to end.
- **`IOptionsMonitor<T>`** is a singleton. `CurrentValue` is always the latest value, and `OnChange` runs your code when it changes. In a test, `OnChange` ran twice for one saved file.

This program reads all three, and changes the value while a request is running:

```csharp
#:package Microsoft.Extensions.Hosting@10.0.12
#:property PublishAot=false
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection([new("Shop:Discount", "10")])
    .Build();

var services = new ServiceCollection();
services.Configure<ShopOptions>(configuration.GetSection("Shop"));
using var provider = services.BuildServiceProvider(validateScopes: true);
var monitor = provider.GetRequiredService<IOptionsMonitor<ShopOptions>>();

using (var request = provider.CreateScope())
{
    Show("Request 1", request.ServiceProvider);

    // As if somebody saved the settings file while the request is running.
    configuration["Shop:Discount"] = "25";
    configuration.Reload();

    Show("Request 1", request.ServiceProvider);
}
using (var request = provider.CreateScope())
{
    Show("Request 2", request.ServiceProvider);
}

void Show(string when, IServiceProvider s)
{
    var options = s.GetRequiredService<IOptions<ShopOptions>>().Value;
    var snapshot = s.GetRequiredService<IOptionsSnapshot<ShopOptions>>().Value;
    var latest = monitor.CurrentValue;
    Console.WriteLine($"{when}:  IOptions {options.Discount}"
        + $"  Snapshot {snapshot.Discount}  Monitor {latest.Discount}");
}
```

The types are at the end of the same file:

```csharp
class ShopOptions
{
    public int Discount { get; set; }
}
```

```text
Request 1:  IOptions 10  Snapshot 10  Monitor 10
Request 1:  IOptions 10  Snapshot 10  Monitor 25
Request 2:  IOptions 10  Snapshot 25  Monitor 25
```

After the change, only the monitor shows 25 inside the running request. The next request's snapshot shows it, too.

| Type | Choose it when |
| --- | --- |
| `IOptions<T>` | The value doesn't change while the application runs |
| `IOptionsSnapshot<T>` | A request must use one value throughout, and the consumer is scoped or transient |
| `IOptionsMonitor<T>` | A singleton, such as a background worker, needs the latest value |

A singleton must not take `IOptionsSnapshot<T>`, because it is scoped: with scope validation, it fails, and without it, the value silently never changes. Also, the snapshot [builds the object again in every request](https://learn.microsoft.com/en-us/dotnet/core/extensions/options), so for a very busy service, the monitor is cheaper.

### Check the values

A wrong value should be found before a customer finds it. `ValidateDataAnnotations` checks rules such as `[Range]`, and `ValidateOnStart` does it when the application starts:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

foreach (var checkAtStart in new[] { false, true })
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    builder.WebHost.UseUrls("http://127.0.0.1:0");
    builder.Configuration["Shop:Discount"] = "500";          // a typing mistake

    var options = builder.Services.AddOptions<ShopOptions>()
        .BindConfiguration("Shop")
        .ValidateDataAnnotations();
    if (checkAtStart) options.ValidateOnStart();

    Console.WriteLine($"ValidateOnStart: {checkAtStart}");
    await using var app = builder.Build();
    try
    {
        await app.StartAsync();
        Console.WriteLine("  The application is running");
        _ = app.Services.GetRequiredService<IOptions<ShopOptions>>().Value;
    }
    catch (OptionsValidationException error)
    {
        Console.WriteLine($"  {error.Message}");
    }
}
```

The types are at the end of the same file:

```csharp
class ShopOptions
{
    [Range(0, 90)]
    public int Discount { get; set; }
}
```

```text
ValidateOnStart: False
  The application is running
  DataAnnotation validation failed for 'ShopOptions' members: 'Discount' with
  the error: 'The field Discount must be between 0 and 90.'.
ValidateOnStart: True
  DataAnnotation validation failed for 'ShopOptions' members: 'Discount' with
  the error: 'The field Discount must be between 0 and 90.'.
```

`AddOptions<T>().BindConfiguration("Shop")` binds like `Configure`, and lets you add checks. Without `ValidateOnStart`, the application runs, and fails later, when something reads the value.

A value can also become wrong **while** the application runs, because files are read again when they are saved. Environment variables and the command line are read only at the start.

This program saves a wrong value into a real settings file while it runs:

```csharp
#:package Microsoft.Extensions.Hosting@10.0.12
#:package Microsoft.Extensions.Options.DataAnnotations@10.0.12
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var folder = Directory.CreateTempSubdirectory().FullName;
void Save(int discount) => File.WriteAllText(
    Path.Combine(folder, "discount.json"),
    $$"""{ "Shop": { "Discount": {{discount}} } }""");

Save(10);
var configuration = new ConfigurationBuilder()
    .SetBasePath(folder)
    .AddJsonFile("discount.json", optional: false, reloadOnChange: true)
    .Build();
var services = new ServiceCollection();
services.AddOptions<ShopOptions>()
    .Bind(configuration.GetSection("Shop"))
    .ValidateDataAnnotations();
await using var provider = services.BuildServiceProvider();
var monitor = provider.GetRequiredService<IOptionsMonitor<ShopOptions>>();

await Read("At the start");
Save(500);                                 // somebody makes a typing mistake
await Read("After the mistake");
Save(20);
await Read("After the fix");

async Task Read(string when)
{
    await Task.Delay(1000);                // the file watcher needs a moment
    try
    {
        Console.WriteLine($"{when}: {monitor.CurrentValue.Discount}");
    }
    catch (OptionsValidationException error)
    {
        Console.WriteLine($"{when}: {error.GetType().Name}");
    }
}
```

The types are at the end of the same file:

```csharp
class ShopOptions
{
    [Range(0, 90)]
    public int Discount { get; set; }
}
```

```text
At the start: 10
After the mistake: OptionsValidationException
After the fix: 20
```

There are two different cases:

- **The value breaks a rule,** as here. The monitor doesn't fall back to the last good value. Every read fails until somebody corrects the file.
- **The file is no longer valid JSON.** This is harder to see. In a test with a half-written file, `configuration["Shop:Discount"]` became empty, and a new `IOptionsSnapshot<T>` showed 0, the default of the class. 0 passes a rule from 0 to 90, so nothing fails. `IOptions<T>` and the monitor, which had read the value before, still showed the old 10.

So a change of configuration in production needs the same care as a change of code. .NET 11 adds [asynchronous validation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries#caching-configuration-and-logging), for checks that must call something.

### What you must know about options

- **Later sources overwrite earlier ones,** so an environment variable beats `appsettings.json`.
- **`IOptions<T>` never changes, `IOptionsSnapshot<T>` changes between requests, `IOptionsMonitor<T>` immediately.**
- **`IOptionsSnapshot<T>` is scoped,** so a singleton can't use it.
- **Only sources that can reload change a running application,** such as files. Environment variables and the command line don't.
- **Validate options at start-up,** or a typing mistake appears at the first use.
- **`OnChange` can run more than once for one saved file,** so make the code in it safe to repeat.

**Questions to try:**

- [7.1 You changed a value in a settings file that is mounted into a Docker container, and the service still uses the old one. What do you check?](#answer-7-1)
- [7.2 A background worker must notice a new limit without a restart. What does it inject?](#answer-7-2)

## 8. Dependency injection in a large application

With five teams and hundreds of registrations, the questions change from "how does it work?" to "how do we keep it understandable?"

### Keep the registrations with their code

One `Program.cs` with 300 lines of `Add...` hides who owns what. Each module offers one method that registers its services, and the application calls them:

```csharp
public static class OrderingRegistration
{
    public static IServiceCollection AddOrdering(this IServiceCollection services)
    {
        services.TryAddScoped<IOrderStore, OrderStore>();
        services.TryAddEnumerable(
            ServiceDescriptor.Scoped<IOrderRule, StockRule>());
        return services;
    }
}
```

The business classes have plain constructors and use nothing from the container. Only the registration method and the composition root know it, so only they need the DI package.

The container enforces no border between modules: any class can ask for any registered service. Borders come from the code. Keep implementations `internal`, publish only interfaces, and put each module into its own project.

### The service locator

A **service locator** is an object that a class asks for whatever it needs. Injecting `IServiceProvider` and calling `GetRequiredService` inside methods turns the container into one:

```csharp
class OrderService(IServiceProvider services)
{
    public void Place(Order order) =>
        services.GetRequiredService<IEmailSender>()
            .Send(order.Customer, "Your order is saved.");
}
```

The constructor now says nothing about what the class needs. A missing registration isn't found by start-up validation, and fails when that line runs. A test has to build a provider. The [guidelines advise against it](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines).

Asking the provider is right in the places whose job is to create objects: factory registrations, a factory that selects by key, and a worker that creates scopes.

### Too many constructor parameters

A constructor with ten parameters is not a DI problem. DI only makes it visible that the class does too much. Look for parameters that are used together: they usually form a class of their own, such as a `Checkout` that has the payment, stock and invoice steps. Hiding them behind a service locator, or one large "helper" object, keeps the problem and removes the warning.

### Testing

A **unit test** needs no container: create the class with `new` and pass in fakes, as in chapter 1. An **integration test** runs the real application with its real registrations, and replaces only the parts that call something outside, such as email or payments. `WebApplicationFactory` [starts the application inside the test](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests):

```csharp
var fake = new FakeEmailSender();
var client = factory.WithWebHostBuilder(builder =>
    builder.ConfigureTestServices(services =>
    {
        services.RemoveAll<IEmailSender>();
        services.AddSingleton<IEmailSender>(fake);
    })).CreateClient();

var response = await client.PostAsync("/orders/maria", null);

Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
Assert.Equal(["maria"], fake.Recipients);
```

`ConfigureTestServices` runs after the application's own registrations, so the fake wins. Such a test also finds registrations that are missing, and, run in the Development environment, captive dependencies.

### Another container

The built-in container is small on purpose. Libraries such as [Autofac](https://autofac.org/) add features such as property injection, registration by convention (finding and registering classes by their names or interfaces) and interception, which means running code around each method call. Before you replace it, ask which feature you really need. A decorator or a scan of an assembly can be added with Scrutor. Another container costs a second way of working for the whole team, and frameworks and libraries are tested mainly with the built-in one.

### What you must know about large applications

- **Each module registers its own services,** and only the composition root puts them together.
- **A service locator hides dependencies** and moves errors from start-up to run time.
- **Many constructor parameters show a class with too many jobs.**
- **Unit tests need no container,** and integration tests replace only external services.
- **Keep the built-in container** unless you can name the feature that you miss.

**Questions to try:**

- [8.1 A team injects `IServiceProvider` almost everywhere. How do you change that?](#answer-8-1)
- [8.2 Several teams add modules to one application, and one team's registration silently replaces another's. What do you do?](#answer-8-2)

## 9. Answers

#### <a id="answer-1-1"></a>1.1 A test that depends on the date

The clock is a hidden dependency, so make it a visible one. Since .NET 8, `TimeProvider` is made for this: register `TimeProvider.System`, inject `TimeProvider`, and call `GetUtcNow()`. The test passes in its own clock with a fixed date. The trap is to change only the test, for example to run it on another day.

```csharp
builder.Services.AddSingleton(TimeProvider.System);
```

#### <a id="answer-1-2"></a>1.2 An interface for every class

DI doesn't need it: a class can be registered and injected as itself. An interface pays off where there is a second implementation or a border that a test must replace, such as email, payments, the clock or another team's module. Interfaces with exactly one implementation and no such reason are extra files that make the code harder to follow.

#### <a id="answer-2-1"></a>2.1 Four lifetimes

The `DbContext` is scoped. The calculator without fields can be a singleton, and transient or scoped also work: it holds nothing. The exchange rate cache is a singleton, because it must be shared, and it must be thread-safe. The customer's company is data of one request, so it is scoped, and it must never be kept in a singleton.

#### <a id="answer-2-2"></a>2.2 A Dictionary that fails under load

The service is probably a singleton, so many requests use the one `Dictionary` at the same time, and `Dictionary` doesn't allow that when somebody writes to it. It can throw, or lose entries. On your computer, requests come one by one. Use `ConcurrentDictionary`, or build a new dictionary and replace the whole reference when the data changes.

#### <a id="answer-2-3"></a>2.3 Old and new price in turns

Each server has its own singleton cache, and the load balancer sends requests to different servers. A singleton is one for each process, not one for the system. Give cache entries a short expiry time, tell all servers about the change, or use a shared cache such as Redis.

#### <a id="answer-3-1"></a>3.1 A tenant in a singleton

With both start-up checks on, the application fails at start-up. Without them, the singleton keeps the `TenantContext` that existed when it was created, so every later company works with the first company's identity. That is a data leak, not just a bug. Pass the tenant as a parameter, or make the service scoped.

#### <a id="answer-3-2"></a>3.2 Fails until it is restarted

Connections that stay with the old DNS address. The usual cause is an `HttpClient` that was created with `new` and kept for ever, without `PooledConnectionLifetime`, a setting that closes connections after a time, so that the address is looked up again. A typed client kept by a singleton can do the same, if you configured its handler yourself without that setting. Use `IHttpClientFactory`, or set the lifetime on the handler.

#### <a id="answer-3-3"></a>3.3 Switching on the checks

Don't start in production, because every mistake that is found stops the application from starting. First run both checks in the build pipeline: a test that creates the application with its production settings, but with the checks on. Fix what it finds, then switch them on in the test environment, and then in production. Also search for what no check finds: transient services in singletons, and `GetService` calls. A factory registration is only checked when it runs, so let a test resolve each of those services.

#### <a id="answer-4-1"></a>4.1 Five messages at a time

One scope for each message, created inside the code that handles that message. Then each has its own `DbContext`, five can run at once, and a failed one leaves nothing behind. A retry of a message gets a new scope, too.

```csharp
await Parallel.ForEachAsync(
    messages, new ParallelOptions { MaxDegreeOfParallelism = 5 },
    async (message, stop) =>
    {
        await using var scope = scopes.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<OrderHandler>();
        await handler.Handle(message, stop);
    });
```

#### <a id="answer-4-2"></a>4.2 One scope for a batch

It is a trade-off, and usually not worth it. A scope is cheap compared with the database work of a message. With one context for 500 messages, one failed change makes every later save fail, loaded objects pile up, and the messages can't run in parallel. If the batch really is one unit of work, saved with one `SaveChanges` so that all succeed or all fail, then one scope is right.

#### <a id="answer-4-3"></a>4.3 The email that never arrives

Work started with `Task.Run` lives only in the memory of the process. A deployment, a crash or a recycle ends it, and an exception in it is seen by nobody. Save "send this email" together with the order, in a table or a queue, and let a hosted service send it, with retries. A retry can send the email twice, for example when the process stops after sending and before saving that it was sent, so make the job safe to repeat. The trap is to add only a `try` and `catch`, which helps with errors but not with restarts.

#### <a id="answer-5-1"></a>5.1 using around an object from the root

No. `using` calls `Dispose`, which closes what the object holds, but the root provider still keeps its reference until the application stops. In a test with 1,000 objects, all stayed in memory. Resolve from a short scope instead. Also, never write `using` around a shared injected service, such as a scoped `DbContext`: the next class that uses it gets an `ObjectDisposedException`.

#### <a id="answer-5-2"></a>5.2 Memory that grows

Take two memory dumps with `dotnet-dump`, or snapshots with a profiler, some time apart, and see which types grow and what holds them. If the service provider or a scope holds them, look for disposable transients resolved from the root, and for a scope that is never disposed. If a singleton's own list or dictionary holds them, it is a cache without a limit. A growing `DbContext` points to a captive or long-lived one.

#### <a id="answer-6-1"></a>6.1 A payment provider for each country

Register each provider as a keyed service, with the provider's name as the key. A small factory class takes the country, looks up the provider's name in the configuration, and resolves it by key. The order code asks the factory. A new country is then a change of configuration, and a new provider is one class and one registration. Unknown countries must fail with a clear error, not fall back silently.

#### <a id="answer-6-2"></a>6.2 Caching without changing the class

Write a `CachedProductRepository` that implements the same interface and takes the real repository and a cache, and register it with a factory, as in the decorator example. The real class is registered as itself. The repository and the decorator are scoped, because the repository uses a `DbContext`, and only the cache is a singleton: a singleton decorator would capture the repository. Then say what a cache costs: old data for some time, so decide how long, and what removes an entry after a change.

#### <a id="answer-6-3"></a>6.3 Registrations of a library

Offer one extension method, such as `AddShopPayments`. Use `TryAdd`, so that an application which registered its own implementation first keeps it, and `TryAddEnumerable` for handlers. Take settings through an options class, and validate them at start-up. Don't call `BuildServiceProvider` inside the method: it would create a second container with its own singletons.

#### <a id="answer-7-1"></a>7.1 The old value stays

First, the reader in the code: `IOptions<T>` and a value copied into a field of a singleton never change. Second, the source: an environment variable with the same name wins over the file. Third, the notification: for files that are mounted into a Docker container, changes can be missed, and setting [`DOTNET_USE_POLLING_FILE_WATCHER`](https://learn.microsoft.com/en-us/dotnet/core/extensions/options) to `true` makes .NET check the file regularly. A file that isn't valid JSON can also look like this: the monitor keeps the old value, although a new snapshot already shows the default.

#### <a id="answer-7-2"></a>7.2 A new limit for a worker

`IOptionsMonitor<T>`, and it reads `CurrentValue` each time it needs the limit. Copying the value into a field in the constructor freezes it. `IOptionsSnapshot<T>` doesn't belong in the constructor of a worker, because it is scoped.

#### <a id="answer-8-1"></a>8.1 IServiceProvider everywhere

Explain the price with an example from their code: a dependency that no constructor shows, and an error that appears at run time. Then change it step by step. Stop new uses with a review rule or a Roslyn analyzer, move dependencies to constructors in the classes that are changed anyway, and switch on the validation. Where a constructor then becomes very long, split the class. Leave the provider in factories and scope creation.

#### <a id="answer-8-2"></a>8.2 Registrations that replace each other

The last registration wins, without any message. Give each module its own interfaces with `internal` implementations, and let shared ones be registered in one place that has an owner. Modules use `TryAdd` for defaults. A test can check the service collection, for example that no single-value service is registered twice. It is an ordinary list, so the test is short.

## 10. More questions, in short

- **Can you register a service after `builder.Build()`?** No. It throws "The service collection cannot be modified because it is read-only", because the container has been built from the list.
- **What is the difference between `AddSingleton<X>()`, `AddSingleton(new X())` and `AddSingleton(p => new X(...))`?** The first lets the container create and dispose the object. The second is your object, created at once, and the container doesn't dispose it. The third creates it on first use with your code, and the container disposes it.
- **Is the singleton lifetime the same as the singleton pattern?** No. The pattern is a class that makes sure that only one object of it exists, usually with a static property. The lifetime is a setting of the container: the class is ordinary, and a test can create its own.
- **When is a static class better than a singleton service?** For pure functions without data or dependencies. As soon as a test needs to replace it, or it needs another service, register a service.
- **How does a service get the current user?** Register the accessor with `AddHttpContextAccessor`, inject `IHttpContextAccessor`, and read what you need during the request. It returns no context outside a request, so don't use it in background work. Better, pass the user's ID as a parameter.
- **What do `AddDbContext`, `AddDbContextPool` and `AddDbContextFactory` do?** The first creates a context for each scope. The pool reuses context objects from earlier requests, to save the cost of creating them. The factory gives you a new context whenever you ask.
- **Is context pooling safe?** EF Core [resets its own state](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics#dbcontext-pooling), not fields that you add. In a test, a tenant name that one request wrote into a field of a pooled context was still there in the next. Set such values each time the context is given out.
- **Does dependency injection make an application slow?** Resolving is rarely the cost in a web request, but a slow constructor can be. Keep constructors free of input and output, because the container calls them while it builds an object and its dependencies.
- **Can a factory registration be `async`?** No, the container has no asynchronous resolving. Waiting with `.Result` inside a factory [can deadlock](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines). Do the asynchronous work at start-up, or offer an `InitializeAsync` method.
- **How is a dependency made optional?** Give the constructor parameter a default value, such as `IAuditLog? log = null`. The `?` alone isn't enough: without the default, resolving fails when nothing is registered.
- **How do you register different implementations for each environment?** With an ordinary `if` in `Program.cs`, for example a fake email sender in Development, or with a factory that reads an option. Run the start-up checks with the production registrations, too.
- **What do `Replace` and `RemoveAll` do?** `Replace` removes the first registration of a service and adds a new one, and `RemoveAll` removes all of them. Tests use them to swap an external service.
- **Why use `IHttpClientFactory`?** A new `HttpClient` for every call can use up the connections of the computer, and one client for ever, without `PooledConnectionLifetime`, can miss a changed DNS address. [The factory](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory) reuses connection handlers and replaces them from time to time.
- **How does DI support a layered or clean architecture?** The business code defines the interfaces that it needs, the infrastructure code implements them, and only the composition root knows both. So the business code doesn't depend on the database or the email library.
- **What changed for DI in .NET 11?** Disposal goes on after a failure (chapter 5). The DI abstractions, with some other `Microsoft.Extensions` libraries, are now [part of the runtime](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/extensions-in-shared-framework), so a library that targets .NET 11 no longer needs to reference them. An application without ASP.NET Core still references the container package.

## 11. Everything to remember

**The idea**

- Dependency injection means that a class receives what it needs, usually in its constructor, instead of creating it.
- The dependency inversion principle is about depending on abstractions, and dependency injection is one technique that helps with it.
- DI lets you replace an implementation, for a test or a new provider, without changing the class that uses it.
- A container creates objects from registrations, together with their dependencies.
- `GetService` returns `null` for an unregistered type, and `GetRequiredService` throws.

**Lifetimes**

- Transient gives a new object for each resolve, scoped one for each scope, and singleton one for each container.
- A scope is a part of the work with a beginning and an end, and in ASP.NET Core each request is one.
- Scoped suits data of one request, singleton shared or expensive data, and transient a small object that each user needs fresh.
- A singleton is shared by all threads, so it must be thread-safe.
- A singleton is one for each process, not one for all servers.
- `DbContext` is scoped, because it holds one unit of work and isn't thread-safe.

**Captive dependencies**

- A captive dependency is a shorter-living service that a longer-living one keeps alive.
- The usual fix is a shorter lifetime for the service that holds it. A service that must live long creates a scope.
- By default, the two start-up checks, scope validation and validation on build, are on only in Development.
- No check finds a transient or a typed HTTP client inside a singleton, and a factory registration is checked only when it runs.
- Middleware of the usual kind is created once, so scoped services go into `InvokeAsync`.

**Scopes and background work**

- Outside a request, create a scope with `IServiceScopeFactory`, one for each unit of work.
- A scope that you create has new, empty scoped objects, so fill them first.
- A change that failed stays in the context, so don't reuse a context for the next piece of work.
- A background task must not use the services of a request.
- Work started with `Task.Run` is lost when the process stops.

**Disposal**

- The container disposes what it creates, and not an instance that you registered.
- Don't dispose an injected service, and do dispose what a factory class, such as `IDbContextFactory`, creates for you.
- Disposable transients resolved from the root provider stay in memory until the application stops.

**Registrations**

- The last registration wins, and `IEnumerable<T>` returns all.
- `TryAdd` keeps an existing registration.
- Keyed services select an implementation by a key.
- A decorator wraps a service behind the same interface, and the built-in container needs a factory registration for it.
- A circular dependency means that responsibilities are mixed.

**Configuration**

- A later source overwrites an earlier one: files, then environment variables, then the command line.
- `IOptions<T>` never changes, `IOptionsSnapshot<T>` is scoped and changes between requests, and `IOptionsMonitor<T>` changes immediately.
- Validate options at start-up, and remember that a value which breaks a rule, saved later, makes every read through the monitor or a new snapshot fail.

**Design**

- Unit tests create the class with fakes, and integration tests replace only external services.
- A service locator hides what a class needs.
- A long constructor shows a class with too many jobs.
- Keep the built-in container unless you miss a named feature.

## Sources

### Where the questions come from

The questions were collected on 27 December 2026 from the pages below. The number is how many lines about dependency injection, lifetimes and configuration could be read on each page. Many pages repeat each other, so the numbers show what is asked often, and not how likely a question is. No detailed report of a real interview about this subject was found.

| Page | Questions read |
| --- | --- |
| [orthogonallife.blogspot.com](https://orthogonallife.blogspot.com/p/dependency-injection.html) | 51 |
| [passdotnet.netlify.app](https://passdotnet.netlify.app/dependency-injection-interview-questions) | 49 |
| [codewithmukesh.com](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) | 20 |
| [codewithmukesh.com, another page](https://codewithmukesh.com/blog/when-to-use-transient-scoped-singleton-dotnet/) | 20 |
| [adaface.com](https://adaface.com/blog/dot-net-core-interview-questions) | 18 |
| [prepstack.co.in](https://prepstack.co.in/blog/aspnet-core-senior-interview-questions-middleware-di-kestrel-auth-deep-answers) | 18 |
| [fullstack.cafe](https://www.fullstack.cafe/blog/dependency-injection-interview-questions) | 16 |
| [bool.dev](https://bool.dev/blog/detail/part6-aspnet-core-csharp-interview-questions) | 15 |
| [climbtheladder.com](https://climbtheladder.com/dependency-injection-interview-questions/) | 13 |
| [raw.githubusercontent.com](https://raw.githubusercontent.com/Devinterview-io/dependency-injection-interview-questions/main/README.md) | 12 |
| [codewithmukesh.com, another page](https://codewithmukesh.com/blog/keyed-services-dotnet-advanced-di/) | 10 |
| [dev.to](https://dev.to/cuongnguyencnn/7-dependency-injection-interview-questions-every-net-developer-should-know-kn8) | 9 |
| [cloudsoftsol.com](https://cloudsoftsol.com/blog/dotnet-core-interview-questions-2026) | 8 |
| [experthire.io](https://www.experthire.io/blog/question-bank-csharp) | 6 |
| [harmeet773.github.io](https://harmeet773.github.io/notes/dotNet.html) | 4 |
| [ryzlabs.com](https://www.ryzlabs.com/interview-questions/c-sharp) | 4 |
| [dev.to, another page](https://dev.to/bytehide/net-core-interview-question-answers-4bc1) | 3 |
| interviewbit.com, not reachable later | 3 |
| [learnixo.io](https://learnixo.io/blog/dotnet-senior-interview-high-priority) | 2 |
| [articuler.ai](https://www.articuler.ai/resources/guides/net-interview-questions/) | 1 |
| [dev.to, another page](https://dev.to/costinmanda/interview-question-dependency-injection-5ggo) | 1 |
| [mindstick.com](https://www.mindstick.com/interview/34474/what-is-dependency-injection-in-dot-net-core.md) | 1 |
| [scholarhat.com](https://www.scholarhat.com/tutorial/aspnet/asp-net-core-interview-questions) | 1 |
| [taylorbobaylor.github.io](https://taylorbobaylor.github.io/dotnet-sql-learning/csharp/dependency-injection) | 1 |

Lists rarely contain what staff engineers and architects are asked. So Claude added questions of its own, as a hiring architect would ask them: finding a captive dependency in production, switching on validation in a large application, one customer seeing another's data, work that is lost after the response, registrations that several teams share, and what an upgrade to .NET 11 changes.

### Technical facts

- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview), [service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes) and [guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- [Dependency injection in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
- [Scoped services in a BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service)
- [DbContext lifetime and configuration](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory)
- [The options pattern](https://learn.microsoft.com/en-us/dotnet/core/extensions/options) and [configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration)
- [Disposal change in .NET 11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions) and [what is new in the .NET 11 libraries](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries)

### How the examples were run

The programs ran with the .NET 10.0.402 SDK on Windows, with the .NET and ASP.NET Core 10.0.13 runtimes, Entity Framework Core 10.0.16 and SQLite. The disposal example also ran with version 11.0.1 of the DI package. The integration test ran with xUnit and `Microsoft.AspNetCore.Mvc.Testing` 10.0.16. The other, shorter pieces of code were compiled or are parts of the programs. Nothing was run on the .NET 11 runtime.

Left out on purpose: the life of a background service and scheduled jobs, which belong to async and await; middleware and filters, which have their own book; the details of testing; how other containers are configured; and native compilation.

Claude, an AI assistant, helped to research and write this book.
