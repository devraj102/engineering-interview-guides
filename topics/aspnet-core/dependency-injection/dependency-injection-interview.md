# Dependency Injection in .NET

*The interview book: short explanations, programs to run, and the questions that are really asked*

Last updated: 27 December 2026

The first two chapters explain the idea and the tool. Chapters 3 to 6 explain how long objects live, what goes wrong, who closes them, and what to do without a request. Chapters 7 to 9 are about several implementations, settings and large applications. The answers are in chapter 10, and chapter 12 is one summary to read the evening before.

<!-- toc -->

- [Before you start](#before-you-start)
- [1. Dependency injection](#1-dependency-injection)
  - [A class that needs a helper](#a-class-that-needs-a-helper)
  - [Why is new a problem here?](#why-is-new-a-problem-here)
  - [Step 1: pass the sender in](#step-1-pass-the-sender-in)
  - [Step 2: ask for any sender](#step-2-ask-for-any-sender)
  - [The name for this](#the-name-for-this)
  - [Interface or concrete class?](#interface-or-concrete-class)
  - [Two beliefs that are wrong](#two-beliefs-that-are-wrong)
  - [Do not mix it up with dependency inversion](#do-not-mix-it-up-with-dependency-inversion)
  - [What you must know about the idea](#what-you-must-know-about-the-idea)
- [2. The container](#2-the-container)
  - [Writing every new ourselves](#writing-every-new-ourselves)
  - [A tool that does this for us](#a-tool-that-does-this-for-us)
  - [The names](#the-names)
  - [What the container did](#what-the-container-did)
  - [When we forget a line](#when-we-forget-a-line)
  - [A value that the container cannot guess](#a-value-that-the-container-cannot-guess)
  - [In a web application](#in-a-web-application)
  - [Finding a missing line early](#finding-a-missing-line-early)
  - [Do we always need a container?](#do-we-always-need-a-container)
  - [What you must know about the container](#what-you-must-know-about-the-container)
- [3. Lifetimes: transient, singleton, scoped](#3-lifetimes-transient-singleton-scoped)
  - [A price list that is loaded twice](#a-price-list-that-is-loaded-twice)
  - [One object for everybody](#one-object-for-everybody)
  - [Many requests share a singleton](#many-requests-share-a-singleton)
  - [A basket for each customer](#a-basket-for-each-customer)
  - [Scoped: one for each request](#scoped-one-for-each-request)
  - [Why DbContext is scoped](#why-dbcontext-is-scoped)
  - [What you must know about lifetimes](#what-you-must-know-about-lifetimes)
- [4. Captive dependencies](#4-captive-dependencies)
  - [A singleton that needs a basket](#a-singleton-that-needs-a-basket)
  - [Let the container check](#let-the-container-check)
  - [What the checks do not see](#what-the-checks-do-not-see)
  - [Middleware is created once](#middleware-is-created-once)
  - [How to fix a captive dependency](#how-to-fix-a-captive-dependency)
  - [What you must know about captives](#what-you-must-know-about-captives)
- [5. Disposal: who closes the objects](#5-disposal-who-closes-the-objects)
  - [Some objects must be closed](#some-objects-must-be-closed)
  - [The container closes what it creates](#the-container-closes-what-it-creates)
  - [A disposable transient can fill the memory](#a-disposable-transient-can-fill-the-memory)
  - [Objects that close with await](#objects-that-close-with-await)
  - [What you must know about disposal](#what-you-must-know-about-disposal)
- [6. Scopes of your own: background work](#6-scopes-of-your-own-background-work)
  - [Work without a request](#work-without-a-request)
  - [The worker creates a scope](#the-worker-creates-a-scope)
  - [One scope for each piece of work](#one-scope-for-each-piece-of-work)
  - [A context without a scope](#a-context-without-a-scope)
  - [Work that continues after the response](#work-that-continues-after-the-response)
  - [What you must know about your own scopes](#what-you-must-know-about-your-own-scopes)
- [7. Several implementations](#7-several-implementations)
  - [Two senders: which one do we get?](#two-senders-which-one-do-we-get)
  - [Choosing one by name](#choosing-one-by-name)
  - [A default that does not replace](#a-default-that-does-not-replace)
  - [Adding behaviour around a service](#adding-behaviour-around-a-service)
  - [One object behind two interfaces](#one-object-behind-two-interfaces)
  - [Two services that need each other](#two-services-that-need-each-other)
  - [What you must know about registrations](#what-you-must-know-about-registrations)
- [8. Settings: the options pattern](#8-settings-the-options-pattern)
  - [A value that differs between computers](#a-value-that-differs-between-computers)
  - [A class for the settings](#a-class-for-the-settings)
  - [When the value changes while running](#when-the-value-changes-while-running)
  - [Check the values at start-up](#check-the-values-at-start-up)
  - [What you must know about options](#what-you-must-know-about-options)
- [9. Large applications](#9-large-applications)
  - [Registrations next to their code](#registrations-next-to-their-code)
  - [Testing](#testing)
  - [Signs that the design needs care](#signs-that-the-design-needs-care)
  - [Another container](#another-container)
  - [What you must know about large applications](#what-you-must-know-about-large-applications)
- [10. Answers](#10-answers)
- [11. More questions, in short](#11-more-questions-in-short)
- [12. Everything to remember](#12-everything-to-remember)
- [Sources](#sources)
  - [Where the questions come from](#where-the-questions-come-from)
  - [How others explain it](#how-others-explain-it)
  - [Technical facts](#technical-facts)
  - [How the examples were run](#how-the-examples-were-run)

<!-- /toc -->

## Before you start

We work for an online shop. When a customer places an order, the shop sends a message: "We got your order". The same shop grows through the whole book, and each step starts from a need that the last one left.

**The programs.** The examples are C#. To run one, you need the .NET SDK, version 10 or later. A program is one file. In the file, the lines that do the work come first, and the classes come below them. The text shows the classes first, when the story needs them, and then the lines that use them.

A file also needs these lines at the top. The first line downloads the package with the container, the tool of chapter 2, and `PublishAot=false` switches off a build step that some libraries do not support:

```csharp
#:package Microsoft.Extensions.DependencyInjection@10.0.16
#:property PublishAot=false
using Microsoft.Extensions.DependencyInjection;
```

Some examples need other lines at the top. A web application starts with `#:sdk Microsoft.NET.Sdk.Web`. `TryAdd` and `Replace` need `using Microsoft.Extensions.DependencyInjection.Extensions;`, settings need `using Microsoft.Extensions.Options;`, and their rules need `using System.ComponentModel.DataAnnotations;`. The pages show the parts of a program that matter for the point, and not always every line. Keep a program in one file, such as `shop.cs`, and run it with `dotnet run shop.cs`.

**How to use the book.** At the end of each chapter, answer the questions aloud before you look. Come back after a few days and answer them again.

## 1. Dependency injection

### A class that needs a helper

Here is the first version of the shop. One class takes orders, and one sends emails:

```csharp
class EmailSender
{
    public void Send(string text) => Console.WriteLine($"Email: {text}");
}

class OrderService
{
    private readonly EmailSender _sender = new EmailSender();

    public void PlaceOrder(string product)
    {
        _sender.Send($"We got your order: {product}");
    }
}
```

We place an order:

```csharp
var orders = new OrderService();
orders.PlaceOrder("Keyboard");
```

```text
Email: We got your order: Keyboard
```

It works. `OrderService` cannot do its job without `EmailSender`, so we say that
`EmailSender` is a **dependency** of `OrderService`.

Having a dependency is normal. The problem is in one small part of one line:
`new EmailSender()`.

### Why is `new` a problem here?

Now some customers want an SMS, a text message on their phone, and not an email.

**Before you read on:** which class must we change?

We must open `OrderService` and edit it. Nothing about orders has changed, but the
order code must change. This happens because `OrderService` does two jobs: it takes
orders, and it also decides who sends the message.

There is a second problem. When we test `PlaceOrder`, it sends a real email, every
time. We cannot stop it from outside, because the sender is created inside.

### Step 1: pass the sender in

Let's take the decision out of `OrderService`. It no longer creates the sender. It
asks for one in its **constructor**, the code that runs when an object is created:

```csharp
class OrderService
{
    private readonly EmailSender _sender;

    public OrderService(EmailSender sender)
    {
        _sender = sender;
    }

    public void PlaceOrder(string product)
    {
        _sender.Send($"We got your order: {product}");
    }
}
```

Now the code that uses `OrderService` creates the sender, and passes it in:

```csharp
var orders = new OrderService(new EmailSender());
orders.PlaceOrder("Keyboard");
```

The `new` did not disappear. It moved **out of the class**.

Now suppose that we write an `SmsSender`, a class with the same `Send` method, and
try to pass it in. The program does not compile:

```text
error CS1503: Argument 1: cannot convert from 'SmsSender' to 'EmailSender'
```

`OrderService` receives its sender now, but it still accepts only one kind.

### Step 2: ask for any sender

`OrderService` does not care how a message travels. It only needs something with a
`Send` method. In C#, we describe this with an **interface**: a list of methods that a
class promises to have.

```csharp
interface IMessageSender
{
    void Send(string text);
}
```

A class that keeps the promise is called an **implementation** of the interface.
`EmailSender` and a new `SmsSender` are two. So is `FakeSender`,
which we write for tests. It sends nothing, and only remembers the messages:

```csharp
class EmailSender : IMessageSender
{
    public void Send(string text) => Console.WriteLine($"Email: {text}");
}

class SmsSender : IMessageSender
{
    public void Send(string text) => Console.WriteLine($"SMS: {text}");
}

class FakeSender : IMessageSender
{
    public List<string> Messages { get; } = [];
    public void Send(string text) => Messages.Add(text);
}
```

In `OrderService`, only the type changes, from `EmailSender` to `IMessageSender`:

```csharp
class OrderService
{
    private readonly IMessageSender _sender;

    public OrderService(IMessageSender sender)
    {
        _sender = sender;
    }

    public void PlaceOrder(string product)
    {
        _sender.Send($"We got your order: {product}");
    }
}
```

Now we use the same class in three ways:

```csharp
var byEmail = new OrderService(new EmailSender());
byEmail.PlaceOrder("Keyboard");

var bySms = new OrderService(new SmsSender());
bySms.PlaceOrder("Mouse");

var fake = new FakeSender();                       // for a test
var underTest = new OrderService(fake);
underTest.PlaceOrder("Monitor");
Console.WriteLine($"Nothing was sent. The test saw: {fake.Messages[0]}");
```

```text
Email: We got your order: Keyboard
SMS: We got your order: Mouse
Nothing was sent. The test saw: We got your order: Monitor
```

We changed the sender twice, and we did not touch `OrderService`.

### The name for this

**Dependency injection means that a class receives the objects it needs from outside,
instead of creating them itself.**

"Inject" only means "pass in". We passed the sender through the constructor, so this
is called **constructor injection**. It is the usual way. It has a price: by reading
`OrderService` alone, we cannot tell which sender runs.

### Interface or concrete class?

Dependency injection does not require an interface. In step 1 we passed in
`EmailSender`, a **concrete class**: an ordinary class that we can create with `new`.
That was already dependency injection. An interface is a choice that we make for each
dependency.

The shop must now add tax to each price. This is our own calculation, and there is
only one way to do it:

```csharp
class PriceCalculator
{
    private readonly decimal _taxRate;

    public PriceCalculator(decimal taxRate)
    {
        _taxRate = taxRate;
    }

    public decimal Total(decimal price) => price + price * _taxRate;
}
```

`OrderService` now receives two dependencies, one of each kind:

```csharp
class OrderService
{
    private readonly IMessageSender _sender;       // the provider can change
    private readonly PriceCalculator _prices;      // our own calculation

    public OrderService(IMessageSender sender, PriceCalculator prices)
    {
        _sender = sender;
        _prices = prices;
    }

    public void PlaceOrder(string product, decimal price)
    {
        _sender.Send($"{product}: you pay {_prices.Total(price):F2}");
    }
}
```

In a test, we replace only the sender. The calculator is the real one:

```csharp
var prices = new PriceCalculator(0.18m);           // 18 percent tax

var orders = new OrderService(new EmailSender(), prices);
orders.PlaceOrder("Keyboard", 100m);

var fake = new FakeSender();                       // only the sender is fake
var underTest = new OrderService(fake, prices);
underTest.PlaceOrder("Mouse", 50m);
Console.WriteLine($"Nothing was sent. The test saw: {fake.Messages[0]}");
```

```text
Email: Keyboard: you pay 118.00
Nothing was sent. The test saw: Mouse: you pay 59.00
```

`PriceCalculator` needs no interface. It is our own code, it calls nothing outside the
program, and it is fast, so a test can use it as it is. A fake calculator would even
hide a mistake in the real one.

Why do we still pass it in? It needs a tax rate. We set the rate once, where the
program starts, and `OrderService` does not need to know it.

| You pass in | Choose it when |
| --- | --- |
| A concrete class | There is one version, and a test can use the real one |
| An interface | The provider can change, or a test must not call the real thing |
| An abstract class | Several versions share some code |

An **abstract class** is a class that we cannot create directly. Other classes are
built on it, and each is a version of it. So, like an interface, it lets us replace
one version with another. It can also hold code that all versions share. .NET has one
for the clock, `TimeProvider`, and answer 1.2 uses it.

When we pass in a concrete class, we expect that no second version will come. That is
only a guess, and it is fine to make it. If a second version appears, we add the
interface then.

### Two beliefs that are wrong

**"Dependency injection needs a container or a framework."** A container is a tool
that creates objects for you. We did not use one. We used a constructor and `new`.

**"With dependency injection, we never write `new`."** It is fine to create a list or
a simple data object with `new`. Pass in the things that talk to the outside world,
that need settings, or that you want to replace.

### Do not mix it up with dependency inversion

The names are similar. **Dependency injection** is about how a class gets its helper:
it is passed in. The **dependency inversion principle** is about what the class depends
on. It should be an **abstraction**, something that only says what can be done, such
as `IMessageSender`, and not a detail, such as email. It is called inversion because
of who follows whom. In the first version, the order code had to follow the email
code. Now the email code follows the interface that the order code asks for. So
passing in a concrete class is injection without inversion.

### What you must know about the idea

- **A class receives its dependencies and does not create them,** so you can replace
  one without changing the class.
- **Testing is the most common everyday benefit,** because a test can pass in a fake.
- **Dependency injection does not need a container.** A constructor is enough.
- **It does not need an interface either.** A concrete class is fine when there is one
  version and a test can use the real one.
- **It is not the same thing as dependency inversion,** which is about depending on an
  abstraction.
- **It has a price.** By reading `OrderService` alone, you cannot tell which sender
  runs. You must look at the code that creates it.

**Questions to try:**

- [1.1 What is dependency injection, and why would you use it?](#answer-1-1)
- [1.2 A test fails only on the last day of each month. The code reads
  `DateTime.UtcNow`. What do you change?](#answer-1-2)
- [1.3 A teammate wants an interface for every class, "because of dependency
  injection". What do you say?](#answer-1-3)

**What comes next.** We wrote every `new` by hand, and with two objects that was easy. A real application
has hundreds, and many need other objects first. Who writes all those lines? That is
the question of chapter 2.

## 2. The container

### Writing every `new` ourselves

The shop now writes a line to a log each time it sends an email. So `EmailSender`
needs a helper of its own, a `Log`:

```csharp
class EmailSender : IMessageSender
{
    private readonly Log _log;

    public EmailSender(Log log)
    {
        _log = log;
    }

    public void Send(string text)
    {
        _log.Write("sending an email");
        Console.WriteLine($"Email: {text}");
    }
}
```

```csharp
class Log
{
    public void Write(string line) => Console.WriteLine($"Log: {line}");
}
```

`OrderService` is the simple one again, which asks only for an `IMessageSender`. To
get an `OrderService`, we now write three lines:

```csharp
var log = new Log();
var sender = new EmailSender(log);
var orders = new OrderService(sender);
orders.PlaceOrder("Keyboard");
```

```text
Log: sending an email
Email: We got your order: Keyboard
```

The order of the lines matters. We need the log before the sender, and the sender
before the order service. A real application has hundreds of classes. When one of
them needs a new helper, we must find the place that creates it, and add the lines
there in the right order.

### A tool that does this for us

Look at the constructors. They already say what each class needs. Could a tool read
them, and write the `new` lines for us?

We only have to tell it which classes we have. We write them in a list:

```csharp
var services = new ServiceCollection();           // the list
services.AddTransient<OrderService>();
services.AddTransient<IMessageSender, EmailSender>();
services.AddTransient<Log>();
```

The third line means: "when something needs an `IMessageSender`, create an
`EmailSender`". `Transient` means: create a new object each time. Chapter 3 shows the
other choices.

Then we build the tool from the list, and ask it for an `OrderService`:

```csharp
var provider = services.BuildServiceProvider();   // the tool that reads the list

var orders = provider.GetRequiredService<OrderService>();
orders.PlaceOrder("Keyboard");
```

**Before you read on:** how many times did we write `new` for our three classes?

```text
Log: sending an email
Email: We got your order: Keyboard
```

Not once. The result is the same as before.

### The names

This tool is a **DI container**. Three more words come with it:

| Word | What it means | In the code |
| --- | --- | --- |
| Registration | One line in the list | `AddTransient<Log>()` |
| Resolving | Asking the container for an object | `GetRequiredService<OrderService>()` |
| Service | A class that the container creates and hands to others | All three of our classes |

In .NET, the list is an `IServiceCollection`, and the container is an
`IServiceProvider`.

### What the container did

We asked for one object, and the container worked backwards:

1. It looked at the constructor of `OrderService`. It needs an `IMessageSender`.
2. The list says that this means `EmailSender`. Its constructor needs a `Log`.
3. `Log` needs nothing. The container creates it.
4. It creates the `EmailSender` with the log, and then the `OrderService` with the
   sender.

We listed `OrderService` first, although it needs the other two. The order of the
list did not matter. The container follows the constructors.

### When we forget a line

We remove the line for `IMessageSender`, and ask again:

```csharp
var services = new ServiceCollection();
services.AddTransient<OrderService>();
services.AddTransient<Log>();                     // no line for IMessageSender
```

The program still compiles. It fails only when it runs, at the moment when we ask:

```text
Unable to resolve service for type 'IMessageSender' while attempting to activate
'OrderService'.
```

Read it from the end: the container was creating `OrderService`, it needed an
`IMessageSender`, and the list has no line for it.

Many people expect the compiler to find this mistake. The compiler cannot, because it
does not read the list. When we write `new` ourselves, without a list, the compiler
does find a missing helper. If we forget the log in
`new EmailSender()`, the program does not compile:

```text
error CS7036: There is no argument given that corresponds to the required
parameter 'log' of 'EmailSender.EmailSender(Log)'
```

There is a second way to ask. `GetService` returns `null` when the type that you ask
for is not in the list:

```csharp
var sender = provider.GetService<IMessageSender>();
Console.WriteLine($"GetService returned null: {sender is null}");
```

```text
GetService returned null: True
```

Use `GetRequiredService`, unless the program can really work without that object. With
`null`, the program fails later, in a place that does not say what is missing. And if
`OrderService` is in the list, but its sender is not, both ways throw.

### A value that the container cannot guess

The price calculator from chapter 1 needs a tax rate, a number:

```csharp
    public PriceCalculator(decimal taxRate)
    {
        _taxRate = taxRate;
    }
```

If we only register it, with `AddTransient<PriceCalculator>()`, asking for it fails:

```text
Unable to resolve service for type 'System.Decimal' while attempting to activate
'PriceCalculator'.
```

The container can create classes from the list, but no list says which number we
mean. So we give it a small function that creates the object:

```csharp
services.AddTransient(provider => new PriceCalculator(0.18m));
```

```text
You pay 118.00
```

This is a **factory registration**. The word `provider` is the container itself, so
the function can also ask it for other services.

### In a web application

In ASP.NET Core, the list is called `builder.Services`, and `builder.Build()` creates
the container. An **endpoint** is a function that answers one web address. It only
names what it needs:

```csharp
builder.Services.AddTransient<OrderService>();
builder.Services.AddTransient<IMessageSender, EmailSender>();
builder.Services.AddTransient<Log>();

var app = builder.Build();

app.MapPost("/orders/{product}", (string product, OrderService orders) =>
{
    orders.PlaceOrder(product);
    return Results.Accepted();
});
```

A web application answers **requests**: each time a browser or an app calls it, that
is one request. When a customer's request arrives, we get the same two lines:

```text
Log: sending an email
Email: We got your order: Keyboard
```

We never call `GetRequiredService` here. **The framework asks the container for us.**
Our classes do not ask the container either. Each names what it needs in its
constructor, so anybody can see it.

### Finding a missing line early

A missing line that fails during a customer's order is a bad surprise. ASP.NET Core
can check the registrations when the application starts. We built the same application,
without the line for `IMessageSender`, in two environments:

```text
Development: the application does not start
Production: the application starts
```

An **environment** is a name that says where the application runs, set with the
variable `ASPNETCORE_ENVIRONMENT`. Without it, the name is Production.
**Development** is the usual name on a developer's computer, and there the check is
[on by default](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview).
In Production, the application starts, and fails later, when a request first needs the
sender. Chapter 4 shows how to switch the check on everywhere.

### Do we always need a container?

No. For a small console tool, three lines of `new` are easier to read, and the
compiler checks them.

| | By hand, with `new` | With a container |
| --- | --- | --- |
| A missing helper | The program does not compile | It fails when it runs, or at start-up |
| A new helper in a constructor | We edit the places that create the class | We add one line to the list |
| Fits | A small program with few classes | An application with many classes |

In ASP.NET Core, the container is already there and the framework uses it, so we use
it too.

### What you must know about the container

- **A container creates objects and passes in what they need,** by reading
  constructors and a list of registrations.
- **It is a tool for dependency injection, not the idea itself.** Chapter 1 had the
  idea without the tool.
- **It also decides how long each object lives, and closes it,** as chapters 3 and 5
  show.
- **A missing registration is not a compile error.** It appears when the program runs.
- **For a type that is not registered, `GetRequiredService` throws and `GetService`
  returns `null`.** Prefer the first.
- **The container cannot guess a number or a piece of text,** so we give it a factory
  registration, for example.

**Questions to try:**

- [2.1 What does a DI container do?](#answer-2-1)
- [2.2 The application compiles, but fails with "Unable to resolve service for type
  'IMessageSender'". What do you check?](#answer-2-2)
- [2.3 A class asks for `IServiceProvider` in its constructor, and then asks it for
  whatever it needs. What do you say?](#answer-2-3)

**What comes next.** Our sender is `Transient`, a new object each time. But a list of prices that is large,
and the same for everybody, should not be loaded again and again. When do two classes
get the same object? That is chapter 3.

## 3. Lifetimes: transient, singleton, scoped

### A price list that is loaded twice

The shop has a price list. Loading it takes time. Our class prints a line when it is
created, so that we can see each load:

```csharp
class PriceList
{
    public PriceList()
    {
        Console.WriteLine("Loading the price list");
    }
}
```

We register it as before, with `AddTransient`, and ask for it twice:

```csharp
var services = new ServiceCollection();
services.AddTransient<PriceList>();
var provider = services.BuildServiceProvider();

var first = provider.GetRequiredService<PriceList>();
var second = provider.GetRequiredService<PriceList>();
Console.WriteLine($"Same object: {first == second}");
```

```text
Loading the price list
Loading the price list
Same object: False
```

The price list is loaded two times. `Transient` means: a new object each time something asks
the container for it.

### One object for everybody

The prices are the same for all customers. One copy is enough. We change one word in
the registration, `AddTransient` to `AddSingleton`:

```text
Loading the price list
Same object: True
```

A **singleton** is one object for the whole life of the container. In a web
application, that means until the application stops. Keeping a copy of data in memory,
so that it is not loaded again, is called a **cache**.

### Many requests share a singleton

Now the shop counts its orders in a singleton. A web application handles many requests
at the same time, each on a **thread**, a line of work that runs next to the others.
So many threads call `Count` at once:

```csharp
class OrderCounter
{
    private int _unsafe;
    private int _safe;
    public int Unsafe => _unsafe;
    public int Safe => _safe;

    public void Count()
    {
        _unsafe++;                          // read, add, write: three steps
        Interlocked.Increment(ref _safe);   // one step that nothing can interrupt
    }
}
```

We register the counter as a singleton, ask for it, and send it the orders:

```csharp
var services = new ServiceCollection();
services.AddSingleton<OrderCounter>();
var provider = services.BuildServiceProvider();
var counter = provider.GetRequiredService<OrderCounter>();

// 100,000 orders arrive, many at the same moment.
Parallel.For(0, 100_000, _ => counter.Count());
```

**Before you read on:** what do the two counters show at the end?

```text
count++:     39169
Interlocked: 100000
```

The line `count++` in the output is the counter with `_unsafe++`. It reads the
number, adds one, and writes it back. Two threads can read the
same number, and then one order is lost. The first number is different on each run.

So **a singleton must be thread-safe**: it must work correctly when many threads use
it at once. The container does not do this for you. There are three ways, and the
first is the best:

- Keep nothing that changes. Most services are like this.
- Use types that are made for it, such as `Interlocked` or `ConcurrentDictionary`.
- Put a `lock` around the data, and keep the work inside short.

"Singleton" means one object for each registration in one container. An application
normally has one container in each **process**, one running copy of the program. If the
shop runs on three servers, it has three price lists.

### A basket for each customer

Maria and Tom are shopping at the same time. `ProductPage` puts a product into a
`Basket`, and `Checkout` reads the basket. For one customer, both must get the
**same** basket. The other customer must get another one.

```csharp
class Basket
{
    public List<string> Items { get; } = [];
}

class ProductPage(Basket basket)
{
    public void Add(string item) => basket.Items.Add(item);
}

class Checkout(Basket basket)
{
    public void Show(string customer)
    {
        var all = string.Join(", ", basket.Items);
        Console.WriteLine($"{customer} pays for: {all}");
    }
}
```

`class ProductPage(Basket basket)` is a short way to write a constructor that receives
a `Basket`. It is called a **primary constructor**.

We try `Transient` first:

```csharp
services.AddTransient<Basket>();
services.AddTransient<ProductPage>();
services.AddTransient<Checkout>();
```

Then we do what a web application does. For each request, it opens a **scope**: a
piece of work with a clear beginning and end. `CreateScope` opens one, and `using`
closes it at the closing brace. Inside it we ask `request.ServiceProvider`, which
gives the objects of this request. The `provider` of the earlier programs is the
container itself, outside any scope.

```csharp
var shoppers = new[] { ("Maria", "Keyboard"), ("Tom", "Mouse") };
foreach (var (customer, item) in shoppers)
{
    using var request = provider.CreateScope();   // one request of one customer
    var parts = request.ServiceProvider;
    parts.GetRequiredService<ProductPage>().Add(item);
    parts.GetRequiredService<Checkout>().Show(customer);
}
```

```text
Maria pays for: 
Tom pays for: 
```

Both baskets are empty. `ProductPage` got one new basket, and `Checkout` got another
one. A singleton would be worse: Tom would see Maria's keyboard.

### Scoped: one for each request

We need something between the two. We change one word again, to `AddScoped`:

```text
Maria pays for: Keyboard
Tom pays for: Mouse
```

**Scoped** means one object for each scope. In ASP.NET Core, the framework creates a
scope for each request, and closes it after the response.

The three choices are called **lifetimes**:

| Lifetime | A new object | Choose it for |
| --- | --- | --- |
| Transient | Each time something asks | Small objects that keep no data |
| Scoped | Once in each scope | Data of one request, such as a basket |
| Singleton | Once in the application | Data that all share, or that is slow to create |

A service whose data never changes works with all three. Later the shop also sells to
companies, and each request then belongs to one of them.

### Why DbContext is scoped

`DbContext` is the class of Entity Framework Core that reads and saves data.
`AddDbContext` registers it as scoped, for
[two reasons](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/):

- **It remembers one piece of work:** what it has loaded and changed, until
  `SaveChanges`.
- **It is not thread-safe.** It can do only one thing at a time.

### What you must know about lifetimes

- **Transient means new each time the container is asked,** not at each method call.
- **Scoped means one for each scope,** and in ASP.NET Core each request is a scope.
- **Singleton means one for each registration,** shared by all requests and threads.
- **A singleton must be thread-safe,** because requests run at the same time.
- **Do not keep the data of one user in a singleton.** The next user can see it.

**Questions to try:**

- [3.1 Which lifetime for a `DbContext`, a tax calculator, a cache of exchange rates
  and the current company?](#answer-3-1)
- [3.2 A service with a `Dictionary` field throws under load. Why?](#answer-3-2)
- [3.3 After a price change, customers see the old price and the new price in turns.
  Why?](#answer-3-3)

**What comes next.** A singleton lives as long as the application, and a basket lives for one request. What
happens when a singleton needs a basket? That is chapter 4.

## 4. Captive dependencies

### A singleton that needs a basket

The shop has a `Basket`. Each request should get its own, so we register it as scoped.
Somebody wants to create `Checkout` only once, and registers it as a singleton:

```csharp
var services = new ServiceCollection();
services.AddScoped<Basket>();
services.AddSingleton<Checkout>();
var provider = services.BuildServiceProvider();
```

`Checkout` asks for a `Basket` in its constructor. In this chapter it has one method,
`Buy`, which adds a product and shows the basket:

```csharp
class Checkout(Basket basket)
{
    public void Buy(string customer, string item)
    {
        basket.Items.Add(item);
        var all = string.Join(", ", basket.Items);
        Console.WriteLine($"{customer} pays for: {all}");
    }
}
```

The `shoppers` are the same as in chapter 3: Maria buys a keyboard, and then Tom buys
a mouse. Each of them has a request of their own:

```csharp
    foreach (var (customer, item) in shoppers)
    {
        using var request = provider.CreateScope();
        var checkout = request.ServiceProvider.GetRequiredService<Checkout>();
        checkout.Buy(customer, item);
    }
```

**Before you read on:** how many baskets does `Checkout` get?

```text
Maria pays for: Keyboard
Tom pays for: Keyboard, Mouse
```

Only one. `Checkout` is created once, so its constructor runs once. It keeps that
basket until the application stops. Tom pays for Maria's keyboard.

This is a **captive dependency**: a short-living object is held by a long-living one,
and so it lives as long as its holder. The `Basket` is registered as scoped, but here
it behaves like a singleton. The rule is: **a service must only depend on services
that live at least as long as it does.** The harmless exception is a
transient that keeps no data: nothing goes wrong when one holder keeps it for ever.

In real systems the captive is often a `DbContext`. It was made for one request, and
now all requests use it. It keeps what it has loaded, so you see old data, and the
memory grows. When two requests use it at the same moment, it throws "A second
operation was started on this context instance". So that error often appears only
under load.

### Let the container check

The container can find this mistake. This is called **scope validation**, and we
switch it on when we build the container:

```csharp
var provider = services.BuildServiceProvider(validateScopes: true);
```

```text
Cannot consume scoped service 'Basket' from singleton 'Checkout'.
```

ASP.NET Core switches on two checks
[in Development](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview).
`ValidateScopes` is the check that we just saw. `ValidateOnBuild` tries the
registrations when the container is built, so that a
[problem appears at start-up](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.serviceprovideroptions.validateonbuild)
and not at the first use. In Production both are off, so the application starts and
runs with the mistake. You can switch them on everywhere:

```csharp
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;     // no scoped service without a scope
    options.ValidateOnBuild = true;    // try the registrations at start-up
});
```

`ValidateOnBuild` checks registrations, not every class that asks for a service. It
skips open generics, which are registrations that each cover a whole family of
types (chapter 11). By
default it also does not see a controller, a class that answers web requests, because
ASP.NET Core creates controllers without a registration.

### What the checks do not see

Many people think that the checks find every captive dependency. They do not. We make
the basket **transient** instead of scoped, and keep the check on:

```text
Maria pays for: Keyboard
Tom pays for: Keyboard, Mouse
```

No error, and the same bug. The check looks only for scoped services. A singleton may
take a transient, and then the transient lives as long as the singleton.

The second blind spot is a **factory registration**, the function from chapter 2. The
check at start-up does not run your function, so it cannot see what the function asks
for:

```csharp
services.AddSingleton(
    provider => new Checkout(provider.GetRequiredService<Basket>()));
```

```text
The check at start-up passed
Cannot resolve scoped service 'Basket' from root provider.
```

The error comes only at the first use. **Root provider** means the container itself,
outside any scope. A singleton belongs to no scope, so its function receives the
container itself. The message is not the same as the first one. The check never saw
that `Checkout` needs a `Basket`, so the message only says that somebody asked the
container itself for a scoped service.

### Middleware is created once

**Middleware** is code that every request passes through. A middleware class of the
usual kind is created once, by the container itself, so its constructor is like that
of a singleton. The parameters of `InvokeAsync` are
different: they come from the scope of each request.

```csharp
class WrongMiddleware(RequestDelegate next, Basket basket)
{
    public Task InvokeAsync(HttpContext context) => next(context);
    public Basket Basket => basket;
}

class RightMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context, Basket basket) => next(context);
}
```

Here `next` passes the request on. In Development, with the checks on:

```text
WrongMiddleware: Cannot resolve scoped service 'Basket' from root provider.
RightMiddleware: OK
```

### How to fix a captive dependency

| The situation | The fix |
| --- | --- |
| The holder does not need to live so long | Register the holder as scoped. This is the usual fix |
| The dependency keeps nothing about one request | Register the dependency as a singleton |
| The holder needs only a value, such as a company number | Pass the value to the method |
| The holder must live long | Let it create a scope (chapter 6) |

### What you must know about captives

- **A captive dependency is a shorter-living object held by a longer-living one.**
- **Depend only on services that live at least as long,** or on a transient that
  keeps no data.
- **By default, ASP.NET Core has the checks on only in Development.**
- **The checks miss a transient inside a singleton,** and what a factory asks for is
  checked only when it runs.
- **Middleware of the usual kind is created once.** Put scoped services into
  `InvokeAsync`.

**Questions to try:**

- [4.1 A singleton takes a scoped `TenantContext`, the company of the request. What
  happens?](#answer-4-1)
- [4.2 Both checks are on, and one customer still sees data of another. Where do you
  look?](#answer-4-2)
- [4.3 A large application never had the checks in production. How do you switch them
  on?](#answer-4-3)

**What comes next.** A scope ends when its request ends. What happens then to the objects in it? That is
chapter 5.

## 5. Disposal: who closes the objects

### Some objects must be closed

Some objects hold something that must be given back, such as a database connection or
a file. In C#, such a class implements `IDisposable`, and its method `Dispose` gives
it back. With `using`, C# calls `Dispose` for us at the end of the block.

With dependency injection, our class receives the object. It did not create it. So who
calls `Dispose`?

### The container closes what it creates

We use four classes that print a line when they are closed:

```csharp
class Disposable : IDisposable
{
    public void Dispose() => Console.WriteLine($"  closed: {GetType().Name}");
}

class PriceList : Disposable;
class ExchangeRates : Disposable;
class Basket : Disposable;
class Receipt : Disposable;
```

We register all four. Three of them the container creates. `ExchangeRates` we create
ourselves with `new`:

```csharp
services.AddSingleton<PriceList>();              // the container creates it
services.AddSingleton(new ExchangeRates());      // we create it
services.AddScoped<Basket>();
services.AddTransient<Receipt>();
```

We ask for all four inside one request, then the request ends, and then the
application stops:

```text
The request ends
  closed: Receipt
  closed: Basket
The application stops
  closed: PriceList
```

The rule is: **whoever creates an object closes it.** Closing is called **disposal**.
The container disposes scoped and transient objects when their scope ends, and
singletons when the application stops. `ExchangeRates` is missing, because we created
it. With `AddSingleton<ExchangeRates>()`, the container would create it and close it.
An object from a factory registration counts as created by the container: it closes what your
function returns, even an object that you made earlier.

So **do not dispose an object that you received.** If `OrderService` puts `using`
around an injected, shared service, the next class that uses it finds it closed.

### A disposable transient can fill the memory

The container itself behaves like a scope that ends only when the application stops.
To close an object at that moment, it must keep it until then. That matters for an
object that is both disposable and transient. `Report` counts how many of its objects were closed:

```csharp
class Report : IDisposable
{
    public static int Closed;
    public void Dispose() => Closed++;
}
```

We register it as transient, and ask the container itself for 1,000 reports, without
any scope:

```csharp
for (var i = 0; i < 1000; i++)
    provider.GetRequiredService<Report>();          // from the container itself
Console.WriteLine($"From the container:  {Report.Closed} of 1000 closed");
```

Then we ask for 1,000 more, each in a short scope:

```csharp
for (var i = 0; i < 1000; i++)
{
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<Report>();
}
```

```text
From the container:  0 of 1000 closed
From a short scope:  1000 of 1000 closed
After the stop:      2000 of 2000 closed
```

The first 1,000 stay open, and in memory, until the application stops. In a running
server this looks like a memory leak. The same happens in a scope that lives very
long.

Closing such an object ourselves does not make the container forget it. To fix it,
ask for such objects in a short scope. Or create them yourself, with a
small class whose job is to create them, and dispose them yourself.

### Objects that close with await

Some classes can only close asynchronously: they implement `IAsyncDisposable` and not
`IDisposable`. This upload is one of them:

```csharp
class FileUpload : IAsyncDisposable
{
    public ValueTask DisposeAsync()
    {
        Console.WriteLine("The upload is closed");
        return ValueTask.CompletedTask;
    }
}
```

A scope that is closed with a plain `using` cannot close it:

```csharp
try
{
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<FileUpload>();
}                                               // closes without await
catch (InvalidOperationException error)
{
    Console.WriteLine(error.Message);
}

await using (var scope = provider.CreateAsyncScope())
{
    scope.ServiceProvider.GetRequiredService<FileUpload>();
}                                               // closes with await
```

```text
'FileUpload' type only implements IAsyncDisposable. Use DisposeAsync to dispose the
  container.
The upload is closed
```

In this message, "container" means the scope that is being closed. So when you create
a scope yourself, use `CreateAsyncScope` with `await using`. ASP.NET Core already
closes its request scopes this way.

What if one `Dispose` throws? Since .NET 11, the container
[disposes all the others, and then throws](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions).

### What you must know about disposal

- **The container disposes what it creates,** at the end of the scope, or for a
  singleton when the application stops.
- **It does not dispose an object that you created and registered,** but it disposes
  whatever a factory function returns.
- **Do not dispose an injected service.** You do not own it.
- **A disposable transient that comes from the container itself stays until the
  application stops.**
- **Use `await using` for your own scopes.**

**Questions to try:**

- [5.1 To stop the leak, a developer puts `using` around each report that comes from
  the container itself. Is the leak gone?](#answer-5-1)
- [5.2 The memory of an application grows until it restarts. How do you find out whether
  dependency injection is the cause?](#answer-5-2)
- [5.3 A method does `using var db = ...` with a `DbContext` that was injected. What
  can happen?](#answer-5-3)

**What comes next.** A web request gets its scope from the framework. Work that runs without a request gets
none. That is chapter 6.

## 6. Scopes of your own: background work

### Work without a request

The shop writes invoices in the background, after the customer has gone. In .NET, such
work often runs in a **background service**: a class that starts with the application
and runs until it stops. Ours is called `InvoiceWorker`, the worker. An invoice is a
class with its lines:

```csharp
class Invoice
{
    public List<string> Lines { get; } = [];
}
```

Each invoice has its own lines, so we register it as scoped. We register the worker
with `AddHostedService`:

```csharp
builder.Services.AddScoped<Invoice>();
builder.Services.AddHostedService<InvoiceWorker>();
```

The first try asks for an `Invoice` in the constructor:

```csharp
class InvoiceWorker(Invoice invoice) : BackgroundService
```

`AddHostedService` registers the worker as a singleton. So a worker that asks for a
scoped service in its constructor is the captive dependency of chapter 4. In
Development, the application does not start. The message names `IHostedService`, the
interface under which the worker was registered:

```text
Cannot consume scoped service 'Invoice' from singleton
  'Microsoft.Extensions.Hosting.IHostedService'.
```

And there is no request, so nobody creates a scope for it.

### The worker creates a scope

The worker asks for an `IServiceScopeFactory` instead. This is a singleton that
[creates scopes](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service).
A first try is to create one scope, and to use it for all orders:

```csharp
class InvoiceWorker(IServiceScopeFactory scopes, IHostApplicationLifetime app)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        string[] orders = ["Keyboard", "Mouse"];

        await using var scope = scopes.CreateAsyncScope();   // one for all orders

        foreach (var product in orders)
        {
            var invoice = scope.ServiceProvider.GetRequiredService<Invoice>();
            invoice.Lines.Add(product);
            Console.WriteLine($"Invoice: {string.Join(", ", invoice.Lines)}");
        }
        app.StopApplication();
    }
}
```

`ExecuteAsync` is the method that does the work of a background service. The worker
also asks for `IHostApplicationLifetime`, here named `app`, and calls
`StopApplication`, so that our example ends after the two orders.

**Before you read on:** there are two orders, a keyboard and a mouse. What is on the
second invoice?

```text
Invoice: Keyboard
Invoice: Keyboard, Mouse
```

The keyboard of the first order is on the second invoice. One scope means one
`Invoice` object for all orders.

### One scope for each piece of work

We move one line into the loop:

```csharp
        foreach (var product in orders)
        {
            await using var scope = scopes.CreateAsyncScope(); // one for each order

            var invoice = scope.ServiceProvider.GetRequiredService<Invoice>();
            invoice.Lines.Add(product);
            Console.WriteLine($"Invoice: {string.Join(", ", invoice.Lines)}");
        }
```

```text
Invoice: Keyboard
Invoice: Mouse
```

The rule is: **one scope for each piece of work**, such as one order or one message.

With a `DbContext` the mistake is worse. When `SaveChanges` fails, the failed change
stays in the context, and the next `SaveChanges` tries it again. If the data caused
the error, it fails again, even for an order that has nothing wrong with it. A new
scope gives a new, clean context.

The same rule holds for work that runs at the same time: each piece gets its own
scope, because a `DbContext` can do only one thing at a time. In a loop such as
`Parallel.ForEachAsync`, also catch the errors of each piece, because one error stops
the loop from starting the rest.

A scope that you create also has **new, empty** scoped objects. In a web request, a
middleware often writes the company of the request into a scoped object. In your own
scope, you write it yourself, as the first step.

### A context without a scope

For a `DbContext` there is a second way. `AddDbContextFactory` registers a **factory
class**, `IDbContextFactory<T>`, whose only job is to create contexts. It is a
singleton, so any class can take it. Our context reads a table of orders:

```csharp
class Order
{
    public int Id { get; set; }
    public required string Status { get; set; }
}
```

```csharp
class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}
```

We register the factory, and ask for it. `Database` is the connection string:

```csharp
services.AddDbContextFactory<ShopDb>(o => o.UseSqlite(Database));
var provider = services.BuildServiceProvider();
var factory = provider.GetRequiredService<IDbContextFactory<ShopDb>>();
```

Here two queries are started together, each with a context of its own. With SQL Server
they overlap, while the SQLite driver of this example
[runs them one after the other](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/async):

```csharp
var counts = await Task.WhenAll(Count("New"), Count("Paid"));
Console.WriteLine($"New: {counts[0]}, paid: {counts[1]}");
```

```csharp
async Task<int> Count(string status)
{
    await using var db = await factory.CreateDbContextAsync();   // we dispose it
    return await db.Orders.CountAsync(order => order.Status == status);
}
```

The container did not create these contexts, so **you dispose each one**, here with
`await using`. Take the factory when one method needs a context of its own. Create a
scope when the work needs several scoped services that share one context. The
example uses the package `Microsoft.EntityFrameworkCore.Sqlite`.

### Work that continues after the response

To answer a customer quickly, a developer starts the slow work and returns at once.
Here `ShopDatabase` is a small class that stands for a database connection. It is
scoped, so it is closed at the end of its scope:

```csharp
class ShopDatabase : IDisposable        // stands for a database connection
{
    private bool _closed;

    public void SaveEmailLog()
    {
        ObjectDisposedException.ThrowIf(_closed, this);
        Console.WriteLine("Background work: saved");
    }

    public void Dispose() => _closed = true;
}
```

The endpoint starts the work, and answers without waiting for it. `done` only lets
our example wait for the end of the work:

```csharp
app.MapPost("/orders", (ShopDatabase database) =>
{
    _ = Task.Run(async () =>            // starts the work and does not wait
    {
        await Task.Delay(500);          // the answer is sent long before this ends
        try
        {
            database.SaveEmailLog();
        }
        catch (ObjectDisposedException)
        {
            Console.WriteLine("Background work: the database is already closed");
        }
        done.SetResult();
    });
    return Results.Accepted();
});
```

```text
The customer has the answer
Background work: the database is already closed
```

The scope of the request ended with the response, and the container disposed the
database. The task still holds it. The task needs a scope of its own:

```csharp
app.MapPost("/orders", (IServiceScopeFactory scopes) =>
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(500);
        await using var scope = scopes.CreateAsyncScope();   // a scope of its own
        var database = scope.ServiceProvider.GetRequiredService<ShopDatabase>();
        database.SaveEmailLog();
        done.SetResult();
    });
    return Results.Accepted();
});
```

```text
The customer has the answer
Background work: saved
```

The error is gone, but a weakness stays. The work lives only in the memory of the
process. If the application restarts, it is lost, and nobody knows. For work that
matters, write it first into a database table, in the same transaction as the order,
and let a background service do it from there. That service can also pass it on to a
**queue**, a list of waiting work that is kept outside your application.

### What you must know about your own scopes

- **A request is a scope that the framework creates.** Everywhere else, you create it
  with `IServiceScopeFactory`.
- **Create one scope for each piece of work,** not one for the life of the worker.
- **A new scope has new scoped objects,** so fill them first.
- **Background work must not use the services of a request.** They are closed when
  the request ends.
- **Work started with `Task.Run` lives only in the process,** so a restart loses what
  is not finished.
- **To run work in parallel, give each piece its own scope,** because a `DbContext`
  cannot be shared.
- **For a context of your own, take `IDbContextFactory<T>`,** and dispose the
  context.

**Questions to try:**

- [6.1 A worker gets 20 messages and handles 5 at a time. Where do you create
  scopes?](#answer-6-1)
- [6.2 The confirmation email that is started after the response sometimes never
  arrives. What do you do?](#answer-6-2)
- [6.3 In your own scope, the company of the user is empty. In a web request it is
  always filled. Why?](#answer-6-3)

**What comes next.** So far, each interface had one registration. What if there are two? That is chapter 7.

## 7. Several implementations

### Two senders: which one do we get?

The shop can send by email or by SMS. We register both for the same interface:

```csharp
services.AddTransient<IMessageSender, EmailSender>();
services.AddTransient<IMessageSender, SmsSender>();
```

Then we ask for one sender, and after that for all of them:

```csharp
var one = provider.GetRequiredService<IMessageSender>();
one.Send("We got your order");

Console.WriteLine("All of them:");
foreach (var sender in provider.GetServices<IMessageSender>())
    sender.Send("We got your order");
```

**Before you read on:** which sender is the one?

```text
SMS: We got your order
All of them:
Email: We got your order
SMS: We got your order
```

**The last registration wins** when a class asks for one. A class that asks for
`IEnumerable<IMessageSender>` in its constructor gets all of them, in the order of the
registrations. Nothing tells you that there were two.

### Choosing one by name

A password reset must always go by email. An order message goes the way that the
customer chose. We give each registration a name, a **key**. These are
**keyed services**, available since .NET 8:

```csharp
services.AddKeyedTransient<IMessageSender, EmailSender>("email");
services.AddKeyedTransient<IMessageSender, SmsSender>("sms");
```

When the choice is fixed, a class names the key in its constructor:

```csharp
class PasswordReset([FromKeyedServices("email")] IMessageSender sender)
{
    public void Start() => sender.Send("Reset your password");
}
```

When the choice is known only while the program runs, we ask the container with the
key:

```csharp
class OrderService(IServiceProvider provider)
{
    public void PlaceOrder(string channel)
    {
        var sender = provider.GetRequiredKeyedService<IMessageSender>(channel);
        sender.Send("We got your order");
    }
}
```

We run a password reset, then Maria's order and Tom's order. Maria chose SMS, and Tom
chose email:

```text
Email: Reset your password
SMS: We got your order
Email: We got your order
```

`OrderService` now asks the container, although chapter 2 said that our classes do
not do that. Here the choice needs it. In a larger application, put that one line into a small class whose only job
is to choose the sender.

### A default that does not replace

A library offers an email sender, but the application already has its own. The `Add`
methods would add a second one, and the last would win. `TryAdd` registers only when
there is no registration for that type yet:

```csharp
services.AddTransient<IMessageSender, SmsSender>();      // the application's choice

services.TryAddTransient<IMessageSender, EmailSender>(); // a library's default
```

```text
SMS: We got your order
```

Use `TryAdd` in code that others add to their application. The order matters: `TryAdd`
only sees what was registered before it. Sometimes several implementations are wanted
side by side, such as several checks that every order must pass. `TryAdd` would skip a
check when another is already registered. `TryAddEnumerable` adds each one once.

### Adding behaviour around a service

We want a log line before and after each message, without changing `EmailSender`. We
write a class with the same interface that wraps the real one, a **decorator**:

```csharp
class LoggingSender(IMessageSender inner) : IMessageSender
{
    public void Send(string text)
    {
        Console.WriteLine("Log: sending");
        inner.Send(text);
        Console.WriteLine("Log: sent");
    }
}
```

The built-in container has no special method for decorators, so we use a factory
registration:

```csharp
services.AddTransient<EmailSender>();
services.AddTransient<IMessageSender>(provider =>
    new LoggingSender(provider.GetRequiredService<EmailSender>()));
```

```text
Log: sending
Email: We got your order
Log: sent
```

We register `EmailSender` as itself, so that the function can ask for it. If
the function asked for `IMessageSender`, it would ask for itself.

The library [Scrutor](https://github.com/khellang/Scrutor) adds a `Decorate` method
for this.

### One object behind two interfaces

A price cache has an interface for reading and one for writing:

```csharp
interface IPriceReader;
interface IPriceWriter;
class PriceCache : IPriceReader, IPriceWriter;
```

Two ordinary registrations look right:

```csharp
wrong.AddSingleton<IPriceReader, PriceCache>();
wrong.AddSingleton<IPriceWriter, PriceCache>();
```

They create **two** caches, because each registration has its own object. So register
the class once, and let both interfaces return it:

```csharp
right.AddSingleton<PriceCache>();
right.AddSingleton<IPriceReader>(p => p.GetRequiredService<PriceCache>());
right.AddSingleton<IPriceWriter>(p => p.GetRequiredService<PriceCache>());
```

The program compares the two objects, first with the two ordinary registrations and
then with these:

```text
One cache for both: False
One cache for both: True
```

### Two services that need each other

`OrderService` needs `InvoiceService`, and `InvoiceService` needs `OrderService`. The
container cannot create either of them first:

```text
A circular dependency was detected for the service of type 'OrderService'.
OrderService -> InvoiceService -> OrderService
```

A **circular dependency** usually means that the two classes share a job. Move that
part into a third class that both can use.

### What you must know about registrations

- **When a class asks for one implementation, the last registration wins,** and
  `IEnumerable<T>` gives all.
- **`TryAdd` keeps what is already registered.**
- **Keyed services select by name,** with an attribute or with
  `GetRequiredKeyedService`.
- **A decorator needs a factory registration** in the built-in container, or a
  library.
- **Two registrations of one class can mean two objects.**
- **A circular dependency fails when the object is created.** Split the classes.

**Questions to try:**

- [7.1 The payment provider depends on the country of the customer. How do you design
  that?](#answer-7-1)
- [7.2 Add caching to `IProductRepository` without changing the class. How?
  ](#answer-7-2)
- [7.3 Your team writes a library that other teams add to their applications. How do
  you register its services?](#answer-7-3)

**What comes next.** The tax rate in chapter 2 was a number written into the code. Real values change
between computers and over time. That is chapter 8.

## 8. Settings: the options pattern

### A value that differs between computers

The tax rate, the address of the email server and the size of a page are settings.
They do not belong in the code. ASP.NET Core collects them from several places into
one `IConfiguration`, and
[a later place overwrites an earlier one](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration).
By default the order is:

1. `appsettings.json`
2. `appsettings.{Environment}.json`, such as `appsettings.Production.json`
3. User secrets, only in Development
4. Environment variables
5. The command line

In an environment variable, two underscores stand for one level of the settings:
`Shop__TaxRate` is the value `Shop:TaxRate`. A small program keeps this text in
`file`. `Show` reads it, then the environment variables, and prints the value:

```json
{
  "Shop": {
    "TaxRate": 0.18
  }
}
```

```csharp
Show("The file alone");
Environment.SetEnvironmentVariable("Shop__TaxRate", "0.20");
Show("With the variable");
```

```csharp
void Show(string when)
{
    var configuration = new ConfigurationBuilder()
        .AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(file)))
        .AddEnvironmentVariables()                  // a later source wins
        .Build();
    Console.WriteLine($"{when}: {configuration["Shop:TaxRate"]}");
}
```

```text
The file alone: 0.18
With the variable: 0.20
```

Passwords and keys do not belong in `appsettings.json`, because it is stored with the
code. Use user secrets on your computer, and a secret store in production.

### A class for the settings

Reading `configuration["Shop:TaxRate"]` in many places is fragile: the name is written
again in each place, and every value is text. So we copy one group of settings into a
class, where each property has the name of its setting:

```csharp
class ShopOptions
{
    public decimal TaxRate { get; set; }
}
```

In our example, the settings come from a list in memory:

```csharp
var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection([new("Shop:TaxRate", "0.18")])  // stands for a file
    .Build();
```

We tell the container which group of settings fills the class:

```csharp
services.Configure<ShopOptions>(configuration.GetSection("Shop"));
services.AddTransient<PriceCalculator>();
```

A class that needs the settings asks for `IOptions<ShopOptions>`:

```csharp
class PriceCalculator(IOptions<ShopOptions> options)
{
    public decimal Total(decimal price) => price + price * options.Value.TaxRate;
}
```

With a tax rate of 0.18 in the settings, we ask for the calculator and use it:

```csharp
var provider = services.BuildServiceProvider();

var prices = provider.GetRequiredService<PriceCalculator>();
Console.WriteLine($"You pay {prices.Total(100m):F2}");
```

```text
You pay 118.00
```

This is the **options pattern**. The class gets typed values, and does not know where
they come from.

### When the value changes while running

A settings file can change while the application runs. Does the running code see the
new value? That depends on what it asks for. There are three interfaces:

- **`IOptions<T>`** reads the value once, and keeps it.
- **`IOptionsSnapshot<T>`** reads it once for each scope, which in a web application
  means each request.
- **`IOptionsMonitor<T>`** always gives the latest value, in `CurrentValue`.

We change a discount from 10 to 25 while the first request is running. `Reload`
stands here for a saved settings file. The settings class of this program has a
discount:

```csharp
class ShopOptions
{
    public int Discount { get; set; }
}
```

`Show` asks for the three interfaces, and prints what each one says:

```csharp
    var once = parts.GetRequiredService<IOptions<ShopOptions>>();
    var perRequest = parts.GetRequiredService<IOptionsSnapshot<ShopOptions>>();
    var latest = parts.GetRequiredService<IOptionsMonitor<ShopOptions>>();
```

We call `Show` in two requests, and change the setting inside the first one:

```csharp
using (var request = provider.CreateScope())
{
    Show("Request 1, before", request.ServiceProvider);

    configuration["Shop:Discount"] = "25";   // somebody changes the setting
    configuration.Reload();

    Show("Request 1, after ", request.ServiceProvider);
}
using (var request = provider.CreateScope())
{
    Show("Request 2        ", request.ServiceProvider);
}
```

```text
Request 1, before: IOptions 10, Snapshot 10, Monitor 10
Request 1, after : IOptions 10, Snapshot 10, Monitor 25
Request 2        : IOptions 10, Snapshot 25, Monitor 25
```

| Ask for | Choose it when |
| --- | --- |
| `IOptions<T>` | The value does not change while the application runs |
| `IOptionsSnapshot<T>` | One request must use one value from start to end |
| `IOptionsMonitor<T>` | A singleton, such as a background service, needs the latest |

`IOptionsSnapshot<T>` is **scoped**, so a singleton cannot use it. Only sources that
can be read again, such as files, change a running application. Environment variables
and the command line are read at the start.

A value that you copy into a field keeps its old value, even with the monitor. Read
`CurrentValue` each time you need it.

### Check the values at start-up

A wrong value should be found before a customer finds it. We add rules to the class,
and ask for the check at start-up:

```csharp
builder.Services.AddOptions<ShopOptions>()
    .BindConfiguration("Shop")
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

```csharp
class ShopOptions
{
    [Range(0, 90)]
    public int Discount { get; set; }
}
```

With a discount of 500 in the settings, the application does not start:

```text
DataAnnotation validation failed for 'ShopOptions' members: 'Discount' with the
  error: 'The field Discount must be between 0 and 90.'.
```

`BindConfiguration("Shop")` fills the class like `Configure`, and lets us add checks.
Without `ValidateOnStart`, the error appears only when the value is first read. Since
.NET 11, a check at start-up can also be
[asynchronous](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-11.0),
for example to call another system.

The rules check values, not names. If a name is misspelled, such as `Shop:Discont`,
the property stays 0, and 0 passes this rule. To catch that, write a rule that the
empty value does not pass, such as `[Range(1, 90)]` for a value that is never 0.

### What you must know about options

- **A later source overwrites an earlier one,** so an environment variable beats
  `appsettings.json`.
- **`IOptions<T>` does not change, `IOptionsSnapshot<T>` changes between requests,
  and `IOptionsMonitor<T>` changes at once.**
- **A singleton cannot use `IOptionsSnapshot<T>`,** because it is scoped.
- **A value that is copied into a field stays as it was,** even with the monitor.
- **Validate at start-up,** so that a value that breaks a rule stops the application,
  not an order of a customer.
- **A misspelled name is not reported.** The property keeps its empty value.

**Questions to try:**

- [8.1 You changed a value in the settings file, and the application still uses the old
  one. What do you check?](#answer-8-1)
- [8.2 A background worker must notice a new limit without a restart. What does it
  ask for?](#answer-8-2)

**What comes next.** With five teams and hundreds of registrations, the question changes from "how does it
work?" to "how do we keep it clear?" That is chapter 9.

## 9. Large applications

### Registrations next to their code

One `Program.cs` with hundreds of registration lines hides who owns what. So each part
of the application offers one method that registers its own services:

```csharp
static class OrderingRegistration
{
    public static IServiceCollection AddOrdering(this IServiceCollection services)
    {
        services.TryAddTransient<IMessageSender, EmailSender>();
        services.TryAddTransient<OrderService>();
        return services;
    }
}
```

`Program.cs` then calls one line for each part, such as `AddOrdering()`. The place
where the application puts itself together is called the **composition root**. The
business classes have plain constructors, and do not know about the container.

The container does not protect borders between teams: any class can ask for any
registered service. Borders come from the code. Put each part in a project of its own,
keep implementations `internal`, and share only interfaces. `internal` hides a class
only from other projects, so inside one project it protects nothing.

### Testing

A **unit test** needs no container. It creates the class with `new` and passes in
fakes, as in chapter 1.

An **integration test** runs the application with its real registrations, and replaces
only what calls the outside world, such as email or payments. Here a test takes the
same registrations as the application, and swaps one:

```csharp
var services = new ServiceCollection();
services.AddOrdering();                              // the application's own list

var fake = new FakeSender();                         // a test swaps one line
services.Replace(ServiceDescriptor.Singleton<IMessageSender>(fake));
```

`Replace` removes the first registration of that service, and adds the new one. A
`ServiceDescriptor` is one registration, written as an object.

```text
The test saw: We got your order: Keyboard
```

Such a test also finds missing registrations, in the classes that it uses. For a web application,
[`WebApplicationFactory`](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
starts the whole application inside the test. With `WithWebHostBuilder` and
`ConfigureTestServices`, the test replaces services in the same way.

### Signs that the design needs care

| What you see | What it usually means | What to do |
| --- | --- | --- |
| A constructor with ten parameters | The class does too many jobs | Group the parameters that work together into a class of their own |
| `IServiceProvider` in business classes | Dependencies are hidden | Ask for the real types |
| Two parts register the same interface | One replaces the other without a message | Give each part its own interface |

Dependency injection does not cause a long constructor. It only makes it visible.

### Another container

The built-in container is small on purpose. Libraries such as
[Autofac](https://autofac.org/) add features, such as setting properties or
registering classes by their names. Before you replace it, ask which feature you
really need. For example, an older application that already registers hundreds of
classes with Autofac can keep it when it moves to ASP.NET Core. In a new application,
another container is one more thing that the whole team must learn.

### What you must know about large applications

- **Each part registers its own services,** and the composition root puts them
  together.
- **A container call inside business code hides dependencies.**
- **Unit tests need no container,** and integration tests replace only what calls the
  outside world.
- **Many constructor parameters show a class with too many jobs.**
- **Keep the built-in container,** unless you can name the feature that you miss.

**Questions to try:**

- [9.1 A team asks `IServiceProvider` for services almost everywhere. How do you
  change that?](#answer-9-1)
- [9.2 Several teams add their parts to one application, and one team's registration
  replaces another's. What do you do?](#answer-9-2)
- [9.3 A constructor has twelve parameters. Is that a problem of dependency
  injection?](#answer-9-3)

## 10. Answers

#### <a id="answer-1-1"></a>1.1 What it is, and why

"A class gets the objects it needs from outside, usually through its constructor,
instead of creating them. So I can replace an implementation without changing the
class. For example, my order code asks for a message sender. In production it gets the
email sender, and in a test it gets a fake, so no email is sent. The price is that the
class alone doesn't show which implementation runs."

#### <a id="answer-1-2"></a>1.2 The test that depends on the date

The clock is a dependency too, but a hidden one. Pass it in. .NET 8 added a class for this, `TimeProvider`:

```csharp
class Invoices(TimeProvider clock)
{
    public bool IsMonthEnd()
    {
        var today = clock.GetUtcNow();
        return today.AddDays(1).Month != today.Month;
    }
}

class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
```

`class Invoices(TimeProvider clock)` is a short way to write a constructor. The real
application passes in `TimeProvider.System`, and a test passes in a `FixedClock` with
the date that it wants to check:

```text
31 January: True
15 January: False
```

#### <a id="answer-1-3"></a>1.3 An interface for every class

"Dependency injection doesn't need it. We can pass in a concrete class. I add an
interface where we really need to replace something, such as email or payments, or
where two versions exist. An interface with one implementation and no such reason is
one more file to read."

#### <a id="answer-2-1"></a>2.1 What a container does

"We register which class to use for which type. When something asks for an object,
the container reads its constructor, creates what it needs first, and then creates the
object. It also controls how long each object lives, and it closes the objects that
it created. In ASP.NET Core, the framework does the asking, so I mostly only register
classes and write constructors."

#### <a id="answer-2-2"></a>2.2 Unable to resolve service

"The message names the missing type and the class that needed it. I check that the
type is registered, and that the registration is really reached, for example that the
method which adds it is called. I also check that the constructor asks for the same
type that I registered: if I registered only `EmailSender`, asking for `IMessageSender`
fails."

#### <a id="answer-2-3"></a>2.3 A class that takes IServiceProvider

"It works, but the constructor no longer tells me what the class needs. I have to read
every method to find out, a test has to build a container, and a missing line fails
later. I would ask for the real dependencies in the constructor. Code whose job is to
create objects, such as a factory registration, is different: there, asking the
container is right."

This habit is called the **service locator** pattern. Many authors, for example
[Mark Seemann](https://blog.ploeh.dk/2010/02/03/ServiceLocatorisanAnti-Pattern/), call
it an anti-pattern, a solution that usually causes more problems than it solves.

#### <a id="answer-3-1"></a>3.1 Four lifetimes

"The `DbContext` is scoped. The tax calculator has no data that changes, so any lifetime works,
and I pick singleton, because there is no reason to create it again and again. The cache of exchange rates is a singleton,
because all users share it, and so it must be thread-safe. The company of the current
user is data of one request, so it is scoped."

#### <a id="answer-3-2"></a>3.2 A Dictionary that fails under load

"The service is probably a singleton, so many requests use one `Dictionary` at the
same time, and `Dictionary` does not allow that when somebody writes to it. It does not fail on my computer, because there the requests come one after another. I would use `ConcurrentDictionary`, or
build a new dictionary and replace the old one in one step."

#### <a id="answer-3-3"></a>3.3 Old and new price in turns

"Each server has its own singleton cache, and requests go to different servers. A
singleton is one for each process, not one for the whole system. I would give the
cache entries a short lifetime, tell all servers about a change, or use a shared
cache."

#### <a id="answer-4-1"></a>4.1 A tenant in a singleton

"In Development, where both checks are on, the application does not start. Without
the checks, the singleton gets
a `TenantContext` of its own, created outside any request, and keeps it for ever. The
code that fills the context for each request fills another object. So the singleton
sees no company, or a wrong one. I would pass the company as a parameter, or make the
service scoped."

#### <a id="answer-4-2"></a>4.2 Data of another customer

"First I stop the leak, for example by switching off a suspect cache. The checks only
look for scoped services. So I look at every singleton: its fields, what its
constructor takes, above all transient services that keep data, its factory
registrations, and middleware fields. I also look for `static` fields, and for a cache
whose key leaves out the company. With pooled `DbContext` objects, I look for a field
of the context that keeps the company."

#### <a id="answer-4-3"></a>4.3 Switching on the checks

"I do not start in production. The check at start-up stops the application, and a
mistake that only `ValidateScopes` sees can throw later, in a request. So in a test
environment I switch both checks on, start the application, and run its requests and
background work. I fix what I find, and then switch them on in production. A rare path can still throw
there, and a loud error is better than an object that requests share without one."

#### <a id="answer-5-1"></a>5.1 using around an object from the container

"No. `using` closes what the report holds, but the container still keeps a reference
to every report until the application stops. So the memory is still not freed. I
would ask for the report inside a short scope."

#### <a id="answer-5-2"></a>5.2 Memory that grows

"I take two memory dumps, copies of the memory of the running process, some time
apart, for example with
[`dotnet-dump`](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump),
and see which types grow and what holds them. If the service provider or a scope holds
them, I look for disposable transients that come from the container itself, and for
scopes that are never closed. If a list in a singleton holds them, it is a cache
without a limit."

#### <a id="answer-5-3"></a>5.3 using on an injected DbContext

"The `using` disposes a context that the method does not own. The next class in the
same request that uses it gets an `ObjectDisposedException`. I remove the `using`,
because the container disposes the context when the request ends."

#### <a id="answer-6-1"></a>6.1 Five messages at a time

"One scope for each message, created where that message is handled. Then each message
has its own `DbContext`, five can run at once, and a failed one loses only its own
unsaved changes. I catch errors for each message, because otherwise one error stops
`Parallel.ForEachAsync` from starting the rest. A failed message is not confirmed to
the queue, so that it comes again."

```csharp
await Parallel.ForEachAsync(
    orders,
    new ParallelOptions { MaxDegreeOfParallelism = 5 },
    async (product, stop) =>
    {
        await using var scope = scopes.CreateAsyncScope();   // one for each message
        var invoice = scope.ServiceProvider.GetRequiredService<Invoice>();
        try
        {
            invoice.Lines.Add(product);
            await Task.Delay(100, stop);                     // stands for the work
            Console.WriteLine($"Invoice for {product}: {invoice.Lines.Count} line");
        }
        catch (Exception error) when (!stop.IsCancellationRequested)
        {
            Console.WriteLine($"{product}: {error.Message}");
        }
    });
```

In one test run without the `catch`, with 20 messages and one error, only 8 were handled.

#### <a id="answer-6-2"></a>6.2 The email that never arrives

"Work started with `Task.Run` lives only in the process. A deployment or a crash ends
it, and nobody sees an exception inside it. I would write 'send this email' into a table,
in the same transaction as the order, and let a background service send it from there
and retry. A retry can send it twice, so I record what was sent, and check that first. A crash
between sending and recording can still cause a second email, which we usually
accept."

#### <a id="answer-6-3"></a>6.3 The company is empty in my own scope

"A new scope creates new scoped objects. In a web request, a middleware fills the
object. Nothing does that in a scope that I create, so I set the company as the first
step, and let the code fail if it is empty."

#### <a id="answer-7-1"></a>7.1 A payment provider for each country

"I register each provider as a keyed service, with the name of the provider as the
key. A small class takes the country, finds the provider name for it in a table of
countries, and asks for that key. The order code asks this class. An unknown country fails with a
clear error, and never falls back without a message."

#### <a id="answer-7-2"></a>7.2 Caching without changing the class

"I write a `CachedProductRepository` with the same interface, which takes the real
repository and a cache, and register it with a factory. The repository and the wrapper
are scoped, because the repository uses a `DbContext`. Only the cache is a singleton.
Then I decide how long data may be old, and what removes it after a change."

#### <a id="answer-7-3"></a>7.3 Registrations of a library

"One method, such as `AddShopPayments`. Inside it I use `TryAdd`, so that an
application which registered its own class first keeps it, and `TryAddEnumerable`
where I add one of several implementations. The application passes its settings to the
method, for example as a function that fills an options class, and I validate them at
start-up. I never call `BuildServiceProvider` inside the method, because that creates
a second container with its own singletons."

#### <a id="answer-8-1"></a>8.1 The old value stays

"First the code: does it use `IOptions<T>`, or did it copy the value into a field?
Both keep the old value. Then the sources: an environment variable, such as
`Shop__TaxRate`, wins over the file. Then the file itself: am I changing the one that the application
reads, for this environment?"

#### <a id="answer-8-2"></a>8.2 A new limit for a worker

"`IOptionsMonitor<T>`, and it reads `CurrentValue` each time it needs the limit.
`IOptionsSnapshot<T>` is scoped, so a worker cannot take it in its constructor."

#### <a id="answer-9-1"></a>9.1 IServiceProvider everywhere

"I start with an example from their code: a dependency that no constructor shows, and
an error that appears only when that line runs. Then I change it in steps. New code
asks for real types, and old classes change when somebody works on them. To stop new
cases, a test fails when a business class takes `IServiceProvider`. Factories and code
that creates scopes may still ask the container."

#### <a id="answer-9-2"></a>9.2 Registrations that replace each other

"The last registration wins without a message. Each team gets its own project, and its
classes are `internal`. Each shared interface has one owner, who registers it in one
place, and the teams use `TryAdd` for defaults. A test lists the services that must
have exactly one registration, and fails when one has two."

#### <a id="answer-9-3"></a>9.3 Twelve constructor parameters

"The problem is the class, not dependency injection. It does too many jobs. I look for
parameters that are used together, and move each group with its code into a class of
its own. Hiding them behind `IServiceProvider` keeps the problem and only removes the
warning."

## 11. More questions, in short

- **What is inversion of control?** The general idea that other code creates or calls
  your code, as a web framework does. Dependency injection is one case of it, and the
  dependency inversion principle is a rule about what a class depends on.
- **Which kinds of injection are there?** Constructor injection is the normal one.
  Method injection passes the dependency to one method, such as an endpoint.
  Property injection sets a property after the object is created, and
  [the built-in container does not do it](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines).
- **Why is constructor injection preferred?** The object cannot exist without what it
  needs, and all its dependencies are visible in one place.
- **What do `Replace` and `RemoveAll` do?** `Replace` removes the first registration of
  a service and adds a new one, and `RemoveAll` removes all of them. Tests use them.
- **How do `Dispose` and a finalizer differ?** Your code or the container calls
  `Dispose` at a known moment. The garbage collector calls a finalizer later, at an
  unknown time, as a safety net.
- **Can you build an ASP.NET Core application without dependency injection?** You can
  create your own classes with `new`, but the framework itself uses the container, so
  it is always there.
- **Can you register a service after `builder.Build()`?** No. It throws, "the service
  collection cannot be modified because it is read-only".
- **How do `AddSingleton<X>()`, `AddSingleton(new X())` and a factory differ?** With
  the first, the container creates the object and disposes it. With a factory, it
  disposes whatever your function returns. With `new X()`, you created it, and the
  container does not dispose it.
- **Is the singleton lifetime the singleton pattern?** No. The pattern is a class that
  allows only one object of itself. The lifetime is a setting of the container, and
  the class is an ordinary class.
- **A static class or a singleton service?** A static class suits functions that keep
  no data and need nothing. As soon as a test must replace it, register a service.
- **A class has several constructors. Which one is used?** The longest one that the
  container can supply. It throws if another one that it could also supply needs a type
  that the longest does not have.
- **How do you make a dependency optional?** Give the parameter a default value, such
  as `IAudit? audit = null`. The `?` alone is not enough.
- **How do you pass a value that is known only at run time, such as an order number?**
  Pass it to the method. If the object needs it in its constructor, write a small
  class that creates the object.
- **A class that you cannot change has no interface. How do you replace it in tests?**
  Wrap it in a class of your own with an interface, and inject that.
- **How does a service get the current user?** Register `AddHttpContextAccessor` and
  inject `IHttpContextAccessor`. It works only during a request. Better, pass the user
  to the method.
- **How should a service use `HttpClient`?** Not a new one for each request: closed
  connections stay occupied for a while, and under load your own machine
  [runs out of ports](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines),
  the numbers that connections use. One client for ever can miss a change of the
  server's address. `IHttpClientFactory` solves both, because it reuses connections and replaces
  them from time to time. The other way is one client whose handler,
  `SocketsHttpHandler`, has `PooledConnectionLifetime` set.
- **What is a typed client?** A class of your own that receives an `HttpClient` from
  the factory. Do not keep one in a singleton,
  [where it is captive](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#avoid-typed-clients-in-singleton-services).
- **What are `AddDbContext`, `AddDbContextPool` and `AddDbContextFactory`?** A context
  for each scope, a context that is reused from a pool to save the cost of creating
  it, and a factory that creates a context whenever you ask. The price of the pool: a
  field or a connection state that you change
  [can reach the next request](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics),
  so put it back yourself.
- **What is an open generic registration?** One line for a whole family, such as
  `AddScoped(typeof(IRepository<>), typeof(Repository<>))`. The logger,
  `ILogger<T>`, works this way.
- **Can middleware be scoped?** Yes. A class that implements `IMiddleware` and is
  registered as scoped or transient is taken from the scope of each request.
- **Can a factory registration be `async`?** No. Waiting with `.Result` inside it
  [can deadlock](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines).
  Do asynchronous work with `await` after `builder.Build()` and before `app.Run()`, in
  a scope of your own when it needs a scoped service.
- **Does dependency injection make an application slow?** Creating objects is rarely
  the cost of a web request. Keep constructors free of database and network calls.
- **How does dependency injection help a layered design?** The business code defines
  the interfaces that it needs, other code implements them, and only the composition
  root knows both.
- **What is new in .NET 11?** Disposal goes on after one failure. A failed background
  service now
  [makes `RunAsync` fail](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure).
  The basic dependency injection types are now
  [part of .NET itself](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/extensions-in-shared-framework).

## 12. Everything to remember

**The idea**

- Dependency injection means that a class receives the objects it needs from outside,
  instead of creating them itself.
- You can pass in an interface or a concrete class.
- Its price is that a class alone does not show which implementation runs.
- The dependency inversion principle is about depending on an abstraction, and is not
  the same thing.

**The container**

- A container creates objects from a list of registrations and their constructors.
- A missing registration is not a compile error.
- For a type that is not registered, `GetRequiredService` throws, and `GetService`
  returns `null`.

**Lifetimes**

- Transient gives a new object each time, scoped one for each scope, and singleton one
  for each registration, so normally one in each process.
- In ASP.NET Core, each request is a scope.
- A singleton must be thread-safe.
- Do not keep the data of one user in a singleton.
- `DbContext` is scoped, because it holds one piece of work and is not thread-safe.

**Captive dependencies**

- A captive dependency is a shorter-living object held by a longer-living one. A
  captive `DbContext` gives old data, and errors under load.
- The usual fix is to make the holder scoped.
- By default, ASP.NET Core has the checks on only in Development.
- The checks do not find a transient inside a singleton, and the check at start-up
  does not run factory registrations.
- Middleware of the usual kind is created once, so scoped services go into
  `InvokeAsync`.

**Disposal**

- The container disposes what it creates and what a factory returns, not an object
  that you registered yourself.
- Do not dispose a service that was injected into you.
- A disposable transient from the container itself stays until the application stops.

**Background work**

- Outside a request, create a scope with `IServiceScopeFactory`, one for each piece of
  work.
- A new scope has new, empty scoped objects.
- Work that runs at the same time needs a scope for each piece.
- A class can take `IDbContextFactory<T>`, and then disposes the contexts itself.
- Background work must not use the services of a request.
- Work started with `Task.Run` that is not finished is lost on a restart.

**Registrations**

- When a class asks for one implementation, the last registration wins, and
  `IEnumerable<T>` gives all.
- `TryAdd` registers only if there is no registration yet.
- Keyed services choose an implementation by a key.
- A decorator needs a factory registration or a library.
- Two registrations of one class can mean two objects.
- Two classes that need each other are a circular dependency. Split them.

**Settings**

- A later source overwrites an earlier one, so an environment variable beats the file.
- `IOptions<T>` does not change, `IOptionsSnapshot<T>` changes between requests, and
  `IOptionsMonitor<T>` changes at once, when the source can be read again.
- A value that you copy into a field stays as it was.
- `IOptionsSnapshot<T>` is scoped, so a singleton cannot use it.
- `ValidateOnStart` finds a value that breaks a rule, not a misspelled name.

**Design**

- Unit tests need no container, and integration tests replace only what calls the
  outside world.
- Asking the container inside business code hides what a class needs.
- A very long constructor shows a class with too many jobs.

## Sources

### Where the questions come from

The questions were collected on 27 December 2026 from the pages below. The number is how many relevant questions could be read on each page. Pages copy each other, so the numbers show what appears often, and not how likely a question is. Only two pages were first-hand reports of an interview.

| Page | Questions read |
| --- | --- |
| [meetassist.io](https://meetassist.io/interview-questions/oop/dependency-injection), many languages | 59 |
| [orthogonallife.blogspot.com](https://orthogonallife.blogspot.com/p/dependency-injection.html), with repeats | 56 |
| [passdotnet.netlify.app](https://passdotnet.netlify.app/dependency-injection-interview-questions) | 49 |
| [heynatively.com](https://heynatively.com/interview-questions/dependency-injection), many languages | 38 |
| [devinterview.io](https://devinterview.io/questions/web-and-mobile-development/dependency-injection-interview-questions/), mostly Java | 35 |
| [adaface.com](https://www.adaface.com/blog/dot-net-core-interview-questions) | 22 |
| [codingdroplets.hashnode.dev](https://codingdroplets.hashnode.dev/asp-net-core-dependency-injection-interview-questions-for-senior-net-developers-2026) | 21 |
| [bool.dev](https://bool.dev/blog/detail/part6-aspnet-core-csharp-interview-questions) | 15 |
| [wecreateproblems.com](https://wecreateproblems.com/interview-questions/dot-net-core-interview-questions) | 15 |
| [codewithmukesh.com](https://codewithmukesh.com/blog/aspnet-core-interview-questions/) | 14 |
| [github.com/byraviprakash](https://github.com/byraviprakash/aspnet-core-senior-interview-notes) | 13 |
| [sharpskill.dev](https://sharpskill.dev/en/blog/dotnet/aspnet-core-interview-questions-middleware-di-minimal-apis) | 10 |
| [khalidabuhakmeh.com](https://khalidabuhakmeh.com/posts/aspnet-core-interview-questions-and-answers/) | 9 |
| [dev.to, seven questions](https://dev.to/cuongnguyencnn/7-dependency-injection-interview-questions-every-net-developer-should-know-kn8) | 7 |
| [cloudsoftsol.com](https://cloudsoftsol.com/blog/dotnet-core-interview-questions-2026) | 7 |
| [learnixo.io](https://learnixo.io/blog/dotnet-senior-interview-high-priority) | 7 |
| [dev.to, an interviewer's report](https://dev.to/costinmanda/interview-question-dependency-injection-5ggo) | 6 |
| [fullstack.cafe](https://www.fullstack.cafe/blog/dependency-injection-interview-questions) | 6 |
| [github.com/hossamElgainy](https://github.com/hossamElgainy/DotNet-Interview-Questions) | 5 |
| [dev.to, senior questions](https://dev.to/kirandeepjassalcrypto/aspnet-core-interview-questions-for-senior-developers-in-2026-middleware-pipeline-di-lifetimes-3mkf) | 3 |
| [manilarecruitment.com](https://manilarecruitment.com/manila-recruitment-articles-advice/7-screening-questions-for-c-developers-and-what-good-answers-sound-like/) | 3 |
| [dev.to, a candidate's report](https://dev.to/nmiller15/interviewers-will-ask-you-about-this-dependency-injection-made-simple-1ped) | 1 |

Lists rarely contain what senior and staff engineers are asked. So Claude added questions of its own, as a hiring architect would ask them: one customer seeing another's data, switching on the checks in a large application, work that is lost after the response, registrations that teams share, and a long constructor.

### How others explain it

- [Martin Fowler](https://martinfowler.com/articles/injection.html), [Fowler and Schuchert](https://martinfowler.com/articles/dipInTheWild.html) and [James Shore](https://www.jamesshore.com/v2/blog/2006/dependency-injection-demystified), on the idea
- [Mark Seemann](https://blog.ploeh.dk/2012/11/06/WhentouseaDIContainer/) and [Simple Injector](https://blog.simpleinjector.org/2015/12/when-should-you-use-a-container/), on when a container helps. The second is written by the makers of a container.
- [Mark Seemann](https://blog.ploeh.dk/2014/06/02/captive-dependency/), on captive dependencies
- [Andrew Lock](https://andrewlock.net/the-difference-between-getservice-and-getrquiredservice-in-asp-net-core/), on the two ways to ask

### Technical facts

- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview) and its [guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- [Scoped services in a background service](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service)
- [DbContext lifetime](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration) and [options](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)
- [ValidateOnBuild](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.serviceprovideroptions.validateonbuild)
- [HttpClient guidelines](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines) and [context pooling](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)

### How the examples were run

The programs ran with the .NET 10 SDK on Windows, with version 10.0.16 of the packages. The behaviour of a failed change in a `DbContext` was checked with Entity Framework Core 10.0.16 and SQLite. What .NET 11 changes is taken from the documentation and was not run.

Left out on purpose: how background services start and stop, and scheduled jobs; middleware and filters; testing in depth; how other containers are set up; and native compilation.

Claude, an AI assistant, helped to research and write this book.
