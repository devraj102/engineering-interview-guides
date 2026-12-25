# Dependency Injection in ASP.NET Core

*A complete guide: understand it, use it in production, and explain it*

Last updated: 24 December 2026

This guide teaches dependency injection from the first problem to the decisions an architect makes. It follows one small order application, and each part adds one thing to it.

It describes .NET 10, [the current long-term support version](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), with ASP.NET Core 10 and Entity Framework Core 10. Where we know that another version behaves differently, the text says so. Every experiment was run on .NET 10, and the output printed here came from those runs. Before each result, you are asked to predict it. A wrong prediction teaches more than a correct one.

**How sure can you be of a statement?** Where it matters, the text says which kind it is:

- **Documented:** described in Microsoft's documentation. You can build on it.
- **Implementation detail:** true in the .NET 10 source code. Good for understanding, but don't depend on it.
- **Experimentally observed:** we saw it in our runs, on the computers that Sources describes. It may differ on yours.
- **Recommendation:** engineering judgment. Good developers may disagree.

Read it from start to finish once. Later, use the [Brush up in chapter 16](#16-brush-up), which takes about 15 minutes, or go straight to the production problems.

<!-- toc -->

- [1. Why dependency injection exists](#1-why-dependency-injection-exists)
- [2. From new to constructor injection](#2-from-new-to-constructor-injection)
- [3. The container: who creates your objects?](#3-the-container-who-creates-your-objects)
- [4. Six words: from registration to disposal](#4-six-words-from-registration-to-disposal)
- [5. Resolution: when do you get a new object?](#5-resolution-when-do-you-get-a-new-object)
  - [Experiment 1: two methods, one dependency](#experiment-1-two-methods-one-dependency)
  - [Experiment 2: two classes, one registration](#experiment-2-two-classes-one-registration)
  - [Experiment 3: asking directly, twice](#experiment-3-asking-directly-twice)
- [6. Scopes: one set of objects for each request](#6-scopes-one-set-of-objects-for-each-request)
  - [Experiment 4: two consumers, two scopes](#experiment-4-two-consumers-two-scopes)
  - [Experiment 5: two real requests](#experiment-5-two-real-requests)
  - [Experiment 6: a scoped service without a scope](#experiment-6-a-scoped-service-without-a-scope)
- [7. Lifetimes: transient, scoped and singleton](#7-lifetimes-transient-scoped-and-singleton)
  - [Experiment 7: many threads, one singleton](#experiment-7-many-threads-one-singleton)
- [8. Captive dependencies: kept for too long](#8-captive-dependencies-kept-for-too-long)
  - [Experiment 8: a singleton holds a transient service](#experiment-8-a-singleton-holds-a-transient-service)
  - [Experiment 9: a singleton holds a scoped service](#experiment-9-a-singleton-holds-a-scoped-service)
- [9. Inside the container: how objects are built](#9-inside-the-container-how-objects-are-built)
- [10. Factories, keyed services, options and more](#10-factories-keyed-services-options-and-more)
- [11. Disposal: who cleans up?](#11-disposal-who-cleans-up)
  - [Experiment 10: who is disposed, and when?](#experiment-10-who-is-disposed-and-when)
  - [Experiment 11: the leak you can't see](#experiment-11-the-leak-you-cant-see)
- [12. Ten problems from production](#12-ten-problems-from-production)
  - [Problem 1: the database context inside a singleton](#problem-1-the-database-context-inside-a-singleton)
  - [Problem 2: a transient service with a memory](#problem-2-a-transient-service-with-a-memory)
  - [Problem 3: a scoped service from the root](#problem-3-a-scoped-service-from-the-root)
  - [Problem 4: work that outlives its request](#problem-4-work-that-outlives-its-request)
  - [Problem 5: a singleton that changes its data](#problem-5-a-singleton-that-changes-its-data)
  - [Problem 6: memory that only grows](#problem-6-memory-that-only-grows)
  - [Problem 7: a second container by accident](#problem-7-a-second-container-by-accident)
  - [Problem 8: two services that need each other](#problem-8-two-services-that-need-each-other)
  - [Problem 9: the slow first customer](#problem-9-the-slow-first-customer)
  - [Problem 10: every server has its own truth](#problem-10-every-server-has-its-own-truth)
- [13. Architecture and design](#13-architecture-and-design)
- [14. Preparing for the interview](#14-preparing-for-the-interview)
  - [What interviewers are really testing](#what-interviewers-are-really-testing)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios for a longer conversation](#scenarios-for-a-longer-conversation)
- [15. Answers](#15-answers)
  - [Points for the practice questions](#points-for-the-practice-questions)
  - [Points for the scenarios](#points-for-the-scenarios)
- [16. Brush up](#16-brush-up)
  - [Lifetimes on one page](#lifetimes-on-one-page)
  - [Quick scenarios](#quick-scenarios)
  - [The exact terms for the interview](#the-exact-terms-for-the-interview)
- [17. Sources](#17-sources)

<!-- /toc -->

## 1. Why dependency injection exists

### An application that works

Our application takes orders. When an order is placed, the customer receives an email. Here is the first version:

```csharp
public class EmailService
{
    private readonly string _server = "smtp.example.com";

    public void Send(string to, string message)
        => Console.WriteLine($"Email through {_server} to {to}: {message}");
}

public class OrderService
{
    private readonly EmailService _email = new EmailService();

    public void Place(Order order)
    {
        // ... save the order ...
        _email.Send(order.Email, $"Order {order.Id} is confirmed");
    }
}
```

There is nothing wrong with the result. An order is placed, and an email is sent. The question is what will happen to this code over the next few years.

### What this class has decided

`OrderService` needs an `EmailService` to do its job. In programming, something you need in order to work is called a **dependency**. Every useful class has dependencies, so having one isn't the problem.

The problem is the word `new`. By writing `new EmailService()`, `OrderService` has made three decisions that aren't about orders:

1. **Which class** sends the email. It must be exactly `EmailService`.
2. **How that class is built.** If `EmailService` later needs a server address and a password, `OrderService` must find them.
3. **How long that object lives.** There is one email service for each order service, because that is where it is created.

When one class knows this much about another, we say they are **tightly coupled**. A change in one forces a change in the other.

### Where it starts to hurt

Imagine the next few months:

- **A new requirement.** Marketing wants emails sent through an outside provider. You must open and edit `OrderService`, although nothing about orders has changed. The same edit is needed in every class that wrote `new EmailService()`.
- **A test.** You want to check that placing an order works. Every run sends a real email, or fails because there is no mail server. You can't put anything else in its place, because the class builds its own.
- **A growing chain.** The email service now needs settings and a template. Those need other things. `OrderService` must build all of it, only to send one message.
- **A shared resource.** You want every class to use the same database connection during one operation. But each class creates its own, so there is nothing to share.

All four have the same cause. The class that **uses** something is also responsible for **creating** it. Those are two different jobs. Dependency injection is what you get when you separate them.

## 2. From `new` to constructor injection

### Let the caller provide it

The smallest possible change is to stop creating the email service and ask for it instead:

```csharp
public class OrderService
{
    private readonly EmailService _email;

    public OrderService(EmailService email)   // the caller must provide it
    {
        _email = email;
    }

    public void Place(Order order)
    {
        // ... save the order ...
        _email.Send(order.Email, $"Order {order.Id} is confirmed");
    }
}
```

The **constructor** is the code that runs when an object is created. It now says, "You can't have an `OrderService` unless you give me an `EmailService`." Someone else has to create it:

```csharp
var email = new EmailService();
var orders = new OrderService(email);

orders.Place(new Order(1001, "asha@example.com"));
```

This is **dependency injection**. An object receives the things it needs from outside, instead of creating them. Because they arrive through the constructor, this form is called **constructor injection**. No framework is involved, and nothing is hidden.

Look at what the constructor gives you for free. It is an honest list of what the class needs, and the object has all of it from the moment it exists. Here, the compiler even helps you to remember. If you write `new OrderService()`, the program isn't built:

```text
error CS7036: There is no argument given that corresponds to the required
parameter 'email' of 'OrderService.OrderService(EmailService)'
```

Be exact about this promise. The compiler checks the code that **calls** the constructor, and at the moment that is your own code. In chapter 3, a container makes the call while the program runs. Then a forgotten dependency is no longer a compiler error.

### Ask for a role, not for a class

`OrderService` still names one exact class. What it really needs is anything that can send an email. In C#, you describe such a role with an **interface**:

```csharp
public interface IEmailService
{
    void Send(string to, string message);
}

public class EmailService : IEmailService
{
    public void Send(string to, string message)
        => Console.WriteLine($"Email to {to}: {message}");
}

public class OrderService(IEmailService email)
{
    public void Place(Order order)
    {
        // ... save the order ...
        email.Send(order.Email, $"Order {order.Id} is confirmed");
    }
}
```

`OrderService(IEmailService email)` is the short form of the constructor above, called a **primary constructor**. It does nearly the same job with less typing, so the rest of the guide uses it where it reads well. (One difference: `email` isn't a `readonly` field, so a method of the class could replace it.)

Now a test can hand over something else that fits the role. This one sends nothing and only remembers what it was asked to send:

```csharp
public class RecordingEmailService : IEmailService
{
    public List<string> Sent { get; } = [];
    public void Send(string to, string message) => Sent.Add($"{to}: {message}");
}
```

```csharp
var email = new RecordingEmailService();
var orders = new OrderService(email);

orders.Place(new Order(1001, "asha@example.com"));

Console.WriteLine(email.Sent.Single());
```

There is no mail server, no waiting, and no container either. That is worth noticing. The benefit in tests comes from constructor injection itself. The tool we are about to meet is only a convenience on top.

### Who is in charge now?

Before, `OrderService` controlled everything: it chose the email class, built it and decided how long it lived. Now those decisions are made outside, and the class only receives the result. The control has moved from the class to whoever creates it. That general idea is called **inversion of control**, because the usual direction is turned around. Dependency injection is one way to do it.

You already know another. In ASP.NET Core, you write a method for `/orders`, but you never call it. The framework calls it when a request arrives. That is also inversion of control, and it has nothing to do with dependency injection. So the two terms aren't the same: one is the general idea, and the other is a specific technique.

### The new problem

We moved the work of creating objects out of our classes. But the work didn't disappear. In a real application, someone must write this:

```csharp
var settings = new SmtpSettings();
var template = new Template();
var sender = new SmtpEmail(settings, template);
var db = new OrderDb();
var tax = new TaxRules();
var pricing = new Pricing(db, tax);
var bigOrders = new BigOrderService(sender, db, pricing);
```

Seven lines for one service. The order matters: `pricing` can't be created before `db`. When `Pricing` needs one more thing, this code changes. In an application with 200 classes, it becomes a program of its own.

And there is a harder question that this code doesn't answer. A web application handles many requests at the same time. Should they all use the same `db` object? Should each request get its own? When it is finished, who closes it? You could write all this by hand, and people have. But it is the same work in every application, so it was given to a tool.

## 3. The container: who creates your objects?

### What it is

A **dependency injection container** is an object that creates other objects for you. It needs two things from you: a list of what exists, and a request for what you want. It works out everything in between.

```csharp
var services = new ServiceCollection();                   // an empty list

services.AddTransient<IEmailService, EmailService>();     // registration
services.AddTransient<OrderService>();                    // registration

using var provider = services.BuildServiceProvider();     // the container

var service = provider.GetRequiredService<OrderService>(); // resolution
service.Place(new Order(1001, "asha@example.com"));
```

Read it slowly, because these few lines contain the four ideas everything else is built on:

1. `ServiceCollection` is only a **list**. Nothing else has been created yet.
2. `AddTransient` adds a line to that list. The first one means, "When somebody asks for `IEmailService`, create an `EmailService`." This is called **registration**. The word *transient* says how long the object should live, and we'll come back to it soon.
3. `BuildServiceProvider` turns the list into a container. Its name in .NET is **service provider**.
4. `GetRequiredService<OrderService>()` asks for an object. This is called **resolution**.

A **service** here is simply an object that does something useful for another object. It has nothing to do with web services.

### What the list contains

There is no magic in the list. If you print it, you see one entry for each registration:

```csharp
foreach (var d in services)
    Console.WriteLine($"{d.ServiceType.Name} -> {d.ImplementationType?.Name}, {d.Lifetime}");
```

```text
IEmailService -> EmailService, Transient
OrderService -> OrderService, Transient
```

Each entry is a `ServiceDescriptor`: the type people will ask for, how to make it, and how long to keep it. Registration does nothing else. It creates no object, and it doesn't check whether something is missing from the list. The compiler does check one thing: in `AddTransient<IEmailService, EmailService>()`, the class must implement the interface.

### What happens when you ask

`OrderService` was registered, but we never told the container that it needs an email service. The container found out by itself, by reading the constructor:

```mermaid
sequenceDiagram
    participant Code as Your code
    participant C as Container
    participant E as EmailService
    participant O as OrderService
    Code->>C: GetRequiredService(OrderService)
    Note over C: Reads the OrderService constructor.<br/>It needs an IEmailService.
    Note over C: Looks in the list.<br/>IEmailService means EmailService.
    C->>E: new EmailService()
    E-->>C: the email object
    C->>O: new OrderService(email object)
    O-->>C: the order object
    C-->>Code: the finished OrderService
```

*The container builds from the bottom up. Dependencies are created before the objects that need them.*

If `EmailService` had dependencies, the same steps would run for them first. The resulting tree of objects is called the **object graph**.

Now look at the last arrow. The container hands over the finished object, and then **its part is over**. When you later call `orders.Place(...)`, that's an ordinary method call on an ordinary object. Keep this in mind, because it answers many questions about lifetimes.

### What if something is missing?

Now somebody deletes the line that registers the email service. `OrderService` still requires one in its constructor. Will the compiler complain?

```csharp
var services = new ServiceCollection();
services.AddTransient<OrderService>();         // IEmailService was forgotten
using var provider = services.BuildServiceProvider();
Console.WriteLine("The container is ready");
provider.GetRequiredService<OrderService>();
```

```text
The container is ready
InvalidOperationException:
Unable to resolve service for type 'IEmailService'
while attempting to activate 'OrderService'.
```

It compiles, it starts, and it even builds the container. It fails only when somebody asks for an `OrderService`. In a web application, that can be the first customer who opens one particular page.

The reason is who calls the constructor. Nowhere in this program does it say `new OrderService(...)`, so the compiler has no call to check. The container makes that call while the program runs, with whatever the list contains at that time. For the compiler, the list is only data.

So the same mistake can be found at three moments:

| When | What is found |
| --- | --- |
| The code is compiled | A missing argument where **your code** calls the constructor |
| The container is built | A missing registration, but only if you turn on a check called `ValidateOnBuild` (chapter 8) |
| The object is resolved | A missing registration that this object requires. A few cases stay silent, as you'll see below and in chapters 8 and 10. |

Can it be found earlier? With other tools, yes. [Jab](https://github.com/pakrym/jab), for example, is a container that generates its code during compilation. We forgot the same registration there, and the compiler reported it as an error. The built-in container doesn't do that.

One "solution" only hides the mistake: `OrderService(IEmailService? email = null)`. The container [accepts a parameter with a default value](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview#constructor-injection-behavior) and passes `null`. We tried it, and no check reported anything. Use it only if the class really works without that service.

### In ASP.NET Core, you rarely ask

In a web application, you add to the same kind of list, `builder.Services`, and `builder.Build()` creates the container. When a request arrives, the framework looks at your endpoint or controller and resolves what it needs, before your code runs. So the framework asks for the first object, and the container asks for everything below it.

### Check your understanding

**Check yourself 1.** A colleague says, "We use constructor injection everywhere, so a missing dependency can't reach production." Where is that right, and where is it wrong?

**Check yourself 2.** A team injects everything, but always asks for the class: `OrderService(EmailService email)`. Which of the four pains from chapter 1 are gone, and which are still there? ([Answers](#15-answers))

## 4. Six words: from registration to disposal

Many explanations of this topic are confusing because they use one word for several different moments. Before we go on, let's give each moment its own name.

| Word | The question it answers | Where you see it |
| --- | --- | --- |
| **Registration** | What exists, and how is it made? | `services.AddTransient<...>()`, once, at start |
| **Resolution** | Who is asking for one, and when? | `GetRequiredService`, or a constructor parameter |
| **Construction** | Is a new object being created right now? | The class's constructor runs |
| **Reuse** | Or is an existing object handed out again? | No constructor runs |
| **Ownership** | Who is responsible for cleaning it up? | The scope or container that created it |
| **Disposal** | When is it cleaned up? | `Dispose` or `DisposeAsync` runs |

The most useful line in this table is the one between resolution and construction. **Resolving** means asking the container. **Constructing** means that a new object is created. One doesn't always lead to the other. Sometimes the container answers a request with an object it already has.

A service's **lifetime** is the rule that decides between the two. It answers one question: *when somebody asks, do they get a new object or one that already exists?*

.NET has three such rules:

- **Transient:** always a new object.
- **Singleton:** always the same object, for as long as the container exists.
- **Scoped:** the same object within one *scope*, and a different one in the next.

Microsoft describes all three under [service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes).

These lines are correct, but they aren't yet understanding. "Always a new object" sounds as if something happens each time you *use* it, and that isn't what it means. The next chapter shows the difference. The word *scope* needs a chapter of its own, so we leave it until then.

## 5. Resolution: when do you get a new object?

To understand lifetimes, you must be able to see **which** object you have. So we give each object a number. The first email service that is created becomes number 1, the next number 2, and so on:

```csharp
public class EmailService : IEmailService
{
    private static int _created;
    public int InstanceId { get; } = Interlocked.Increment(ref _created);

    public EmailService() => Console.WriteLine($"  created EmailService #{InstanceId}");

    public void Send(string message)
        => Console.WriteLine($"  EmailService #{InstanceId}: {message}");
}
```

(`Interlocked.Increment` adds one safely, even with several threads. A `Guid` would work too, but numbers are easier to compare.)

Two classes need this service. Each prints a line when it is created. The first one handles orders:

```csharp
public class OrderService
{
    private readonly IEmailService _email;

    public OrderService(IEmailService email)
    {
        _email = email;
        Console.WriteLine("  created OrderService");
    }

    public void Place(int id) => _email.Send($"order {id} placed");
    public void Cancel(int id) => _email.Send($"order {id} cancelled");
}
```

The second one has the same shape:

```csharp
public class RefundService
{
    private readonly IEmailService _email;

    public RefundService(IEmailService email)
    {
        _email = email;
        Console.WriteLine("  created RefundService");
    }

    public void Refund(int id) => _email.Send($"order {id} refunded");
}
```

Every "created" line is a constructor running. Watch those lines.

### Experiment 1: two methods, one dependency

**Objective.** Find out whether a transient service is created each time you use it.

```csharp
services.AddTransient<IEmailService, EmailService>();
services.AddTransient<OrderService>();
using var provider = services.BuildServiceProvider();

var orders = provider.GetRequiredService<OrderService>();
Console.WriteLine("OrderService is ready");
orders.Place(1001);
orders.Cancel(1001);
```

**Predict.** `IEmailService` is transient. We call two methods, and both send an email. How many email services are created? Are they created before or after "OrderService is ready"?

**Observe.**

```text
  created EmailService #1
  created OrderService
OrderService is ready
  EmailService #1: order 1001 placed
  EmailService #1: order 1001 cancelled
```

**Explain.** There is only one email service, and both methods use it. In the words of the last chapter: we **resolved** `OrderService` once. To construct it, the container resolved `IEmailService` once and constructed `EmailService` #1. `OrderService` stored that object in its `_email` field. When `Place` and `Cancel` ran, they used the field. Nobody asked the container for anything.

**Apply.** "Transient" doesn't mean a new object for each method call. It means a new object for each **resolution**. After the constructor has run, the object stays with whoever holds it. If a class truly needs a fresh object for each operation, constructor injection of a transient service won't give it one.

**Check yourself 3.** If `Place` calls `_email.Send` in a loop of 100 orders, how many email services exist?

### Experiment 2: two classes, one registration

**Objective.** See what happens when two different classes need the same transient service. We add one registration and resolve both classes:

```csharp
services.AddTransient<RefundService>();
```

```csharp
var orders = provider.GetRequiredService<OrderService>();
var refunds = provider.GetRequiredService<RefundService>();
orders.Place(1001);
refunds.Refund(1001);
```

**Predict.** Do they share one email service?

**Observe.**

```text
  created EmailService #1
  created OrderService
  created EmailService #2
  created RefundService
  EmailService #1: order 1001 placed
  EmailService #2: order 1001 refunded
```

**Explain.** Each class has its own constructor, so the container resolved `IEmailService` twice: once while building `OrderService` and once while building `RefundService`. The rule for transient is "always a new object", so it constructed two. Each class now holds its own.

**Apply.** Two classes that inject the same transient service don't share it. If `EmailService` collected messages to send later, neither class would see what the other had added. If they must share, the lifetime has to change.

**Check yourself 4.** `OrderService` takes an `IEmailService` and a `ReminderService`, and `ReminderService` also takes an `IEmailService`. All are transient. You resolve one `OrderService`. How many email services are created?

### Experiment 3: asking directly, twice

**Objective.** Remove the classes in between and ask the container directly. Then compare transient with singleton.

```csharp
var first = provider.GetRequiredService<IEmailService>();
var second = provider.GetRequiredService<IEmailService>();
Console.WriteLine($"  Same object? {ReferenceEquals(first, second)}");
```

**Predict.** We run the same code twice, first with `AddTransient` and then with `AddSingleton`. What is printed each time?

**Observe.**

```text
[AddTransient]
  created EmailService #1
  created EmailService #2
  Same object? False
[AddSingleton]
  created EmailService #3
  Same object? True
```

**Explain.** Both runs contain two **resolutions**. In the transient run, each one leads to a **construction**. In the singleton run, only the first does. The second is answered by **reuse**: the container kept the object and handed it out again.

A singleton is created when somebody first asks for it, not at registration. If nobody asks, it is never created.

**Apply.** Lifetime is a rule about resolutions. To predict what happens, count them.

**Check yourself 5.** In experiment 2, only `IEmailService` becomes a singleton. How many email services and order services are created?

### Check your understanding

**Check yourself 6.** In question 3, the loop called `Send`. Now a method receives the container itself, and calls `GetRequiredService<IEmailService>()` inside a loop of 100 orders. `IEmailService` is transient. How many email services exist this time?

**Check yourself 7.** `OrderService` is now a singleton, and `IEmailService` is still transient. You resolve `OrderService` three times. How many email services are created? ([Answers](#15-answers))

## 6. Scopes: one set of objects for each request

Transient and singleton are two extremes: never share, and always share. Real applications need something in between.

### The problem that scopes solve

Our application now has a database. Saving an order touches two classes: `Checkout` writes the order, and `Stock` reduces the number of items. Both need a database object, which we'll call `OrderDb`:

```csharp
public class OrderDb : IDisposable
{
    private static int _created;
    public int InstanceId { get; } = Interlocked.Increment(ref _created);

    public OrderDb() => Console.WriteLine($"  created OrderDb #{InstanceId}");
    public void Dispose() => Console.WriteLine($"  disposed OrderDb #{InstanceId}");
}

public class Checkout(OrderDb db)
{
    public void Save() => Console.WriteLine($"  Checkout uses OrderDb #{db.InstanceId}");
}

public class Stock(OrderDb db)
{
    public void Reserve() => Console.WriteLine($"  Stock uses OrderDb #{db.InstanceId}");
}
```

(In a real application, `OrderDb` would be an Entity Framework Core `DbContext`. `AddDbContext` registers it as scoped [by default](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes#scoped). This small stand-in has the same lifetime problems and is easier to watch. Later in this chapter, we use a real one.)

Which lifetime should it have?

- **Transient?** `Checkout` and `Stock` would each get their own. The order and the stock change would be in two separate objects, normally with two connections, so one save couldn't include both.
- **Singleton?** Then all customers share one database object. Two requests would use it at the same moment, and one customer's half-finished changes could be saved by another customer's request.

What we want is one object **for each piece of work**: shared by everything that belongs to this order, separate from every other order, and closed when the work is done. For that, the container needs to know where a piece of work begins and ends. That is what a scope is for.

### What a scope really is

A **scope** is a boundary around one piece of work. You open it, resolve services from it, and close it.

It helps to imagine a scope as a notebook with two pages.

- **Page one: "already created here".** When someone asks this scope for a scoped service, it looks on this page. If the service is there, it hands out the same object. If not, it creates one and writes it down.
- **Page two: "to clean up".** When this scope creates an object that needs cleaning up, it writes it down here. When the scope is closed, it goes through this page and cleans up each one.

A new scope is a new, empty notebook. That is why a scoped service is the same object inside one scope and a different object in another. Nothing more mysterious is happening. It is simply another notebook. (In the source code, the two pages are a dictionary called `ResolvedServices` and a list called `_disposables`.)

In code, you open a scope with `CreateScope()`. The scope has its own `ServiceProvider`, and you must ask **that one**:

### Experiment 4: two consumers, two scopes

**Objective.** See who shares a scoped service and who doesn't.

```csharp
services.AddScoped<OrderDb>();
services.AddTransient<Checkout>();
services.AddTransient<Stock>();
using var provider = services.BuildServiceProvider();

foreach (var name in new[] { "Scope A", "Scope B" })
{
    Console.WriteLine(name);
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<Checkout>().Save();
    scope.ServiceProvider.GetRequiredService<Stock>().Reserve();
}
```

**Predict.** `Checkout` and `Stock` are transient, and `OrderDb` is scoped. How many `OrderDb` objects are created in total? When is each one disposed?

**Observe.**

```text
Scope A
  created OrderDb #1
  Checkout uses OrderDb #1
  Stock uses OrderDb #1
  disposed OrderDb #1
Scope B
  created OrderDb #2
  Checkout uses OrderDb #2
  Stock uses OrderDb #2
  disposed OrderDb #2
```

**Explain.** In scope A, `Checkout` was resolved first. Its constructor needs an `OrderDb`. The first page of notebook A was empty, so the container constructed #1 and wrote it down. Then `Stock` needed an `OrderDb`. This time the page had an entry, so #1 was reused. At the end of the `using` block, the scope was closed and #1 was disposed.

Scope B began with an empty notebook, so everything happened again with #2.

`Checkout` and `Stock` are different objects, and both are transient. They still share the same `OrderDb`, because sharing depends on the lifetime of the **dependency**, not of the consumer.

**Apply.** Use scoped for things that belong to one piece of work, above all the database context. Everything in that piece of work then uses the same object, so its changes **can** be saved together. That doesn't happen by itself, as you'll see after the next experiment.

**Check yourself 8.** Inside one scope, you ask for `Checkout` twice. How many `Checkout` objects exist, and how many `OrderDb` objects?

### One scope for each web request

In a web application, one piece of work is usually one HTTP request. So ASP.NET Core creates a scope for every request and closes it when the request is finished. You don't write this code, but it is the same mechanism you have just used.

### Experiment 5: two real requests

**Objective.** Watch the framework do it. This is a real web server receiving two requests, one after the other.

```csharp
builder.Services.AddScoped<OrderDb>();
builder.Services.AddTransient<Checkout>();
builder.Services.AddTransient<Stock>();
var app = builder.Build();

app.MapPost("/orders/{id}", (int id, Checkout checkout, Stock stock) =>
{
    Console.WriteLine($"  handling order {id}");
    checkout.Save();
    stock.Reserve();
});
```

**Predict.** We never call `CreateScope`. Will the two requests share an `OrderDb`? Is it created before or after "handling order"?

**Observe.**

```text
Request for order 1001
  created OrderDb #1
  handling order 1001
  Checkout uses OrderDb #1
  Stock uses OrderDb #1
  disposed OrderDb #1
Request for order 1002
  created OrderDb #2
  handling order 1002
  Checkout uses OrderDb #2
  Stock uses OrderDb #2
  disposed OrderDb #2
```

**Explain.** The pattern is the same as in experiment 4, but now the framework opened and closed the scopes. Also notice the order: `OrderDb` was created **before** our code ran. The framework had to resolve `Checkout` and `Stock` first in order to call our endpoint with them.

```mermaid
sequenceDiagram
    participant A as Request 1001
    participant W as ASP.NET Core
    participant S1 as Scope 1
    participant S2 as Scope 2
    participant B as Request 1002
    A->>W: POST /orders/1001
    W->>S1: create scope
    Note over S1: creates OrderDb #35;1 for Checkout,<br/>reuses it for Stock
    W-->>A: response
    W->>S1: close scope, dispose OrderDb #35;1
    B->>W: POST /orders/1002
    W->>S2: create scope, a new notebook
    Note over S2: creates OrderDb #35;2 for Checkout,<br/>reuses it for Stock
    W-->>B: response
    W->>S2: close scope, dispose OrderDb #35;2
```

*Two requests, two scopes. The same would be true if both requests ran at the same time.*

**Apply.** Inside a request, you can inject a scoped service anywhere and trust that all classes get the same one. After the response, it is gone. Nothing that belongs to a request may be used after that request.

**Check yourself 9.** Customer A opens two browser tabs and sends a request from each. Do the two requests share a scoped service?

### Sharing a context isn't a transaction

`Checkout` and `Stock` now share one database context. If the stock change fails, is the order undone, too?

We tried it with a real Entity Framework Core context, `ShopDb`, and a SQLite table that refuses a stock below zero. There is no helmet left. First, we save after each step:

```csharp
checkout.Add(1001);                  // both classes use the same ShopDb
await db.SaveChangesAsync();
await stock.TakeAsync(1);            // one helmet less, but none is left
await db.SaveChangesAsync();
```

```text
Two saves
  DbUpdateException: SQLite Error 19: 'CHECK constraint failed: Left_not_negative'.
  orders in the database: 1
```

The order is in the database, although there is nothing to deliver. The shared context remembered the changes of both classes, but it didn't open a transaction for the whole scope. **Documented:** by default, [each call to `SaveChanges` is one transaction](https://learn.microsoft.com/en-us/ef/core/saving/transactions), if the database supports them. Two calls are two transactions, and the first was already finished when the second failed.

There are two ways to make them succeed or fail together. Usually, one save at the end is enough. If you need several saves, put them into one transaction:

```csharp
await using var tx = await db.Database.BeginTransactionAsync();
checkout.Add(1001);
await db.SaveChangesAsync();
await stock.TakeAsync(1);
await db.SaveChangesAsync();
await tx.CommitAsync();              // never reached here, so all is undone
```

```text
One save at the end
  DbUpdateException: SQLite Error 19: 'CHECK constraint failed: Left_not_negative'.
  orders in the database: 0
Two saves in one transaction
  DbUpdateException: SQLite Error 19: 'CHECK constraint failed: Left_not_negative'.
  orders in the database: 0
```

In the last case, the first save had worked. The exception left the block before `CommitAsync`, and `await using` disposed the open transaction, which undid it. If your application [repeats failed database calls automatically](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency#execution-strategies-and-transactions), Entity Framework Core refuses such a transaction, unless you run the whole block through `Database.CreateExecutionStrategy()`.

So keep two things apart. The **scope** decides who shares the context. **You** decide what is saved as one unit, by where you call `SaveChanges`. **Recommendation:** let one place in each request save, and not every class for itself.

### "Scoped" doesn't mean "per request"

You will often read that a scoped service lives "once per request". For normal web requests, that is what you see. But the container knows nothing about HTTP. The real rule is **once per scope**, and other parts of .NET create scopes at other moments:

| Where | Who creates the scope | So a scoped service lives |
| --- | --- | --- |
| A normal web request | ASP.NET Core, for each request | Until the request is finished |
| A SignalR hub | SignalR, for each call to a hub method | For that one call |
| Blazor on the server | Blazor, for each open browser tab | As long as the tab stays connected, perhaps hours |
| A background service | Nobody, unless you do it | As long as you decide |
| A console program or a test | Nobody, unless you do it | As long as you decide |

Microsoft describes the [hub](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs) and [Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection) lines. In Blazor, the connection of one tab is called a **circuit**.

The Blazor line is a common surprise. A developer who believes "scoped is per request" registers a database context as scoped and finds the same context still in use an hour later. Whoever remembers "per scope" asks the right question: *who created this scope, and when does it end?*

### The root provider

What if you ask the container itself, outside any scope? The provider you get from `BuildServiceProvider` is called the **root provider**. It has a notebook of its own, but that notebook is closed only when the **application stops**.

That is exactly right for singletons. Everything else should normally come from a scope, and the next experiment shows why.

### Experiment 6: a scoped service without a scope

**Objective.** Compare the root provider with a child scope.

```csharp
services.AddScoped<OrderDb>();
using var provider = services.BuildServiceProvider();   // no validation

var a = provider.GetRequiredService<OrderDb>();          // from the root
var b = provider.GetRequiredService<OrderDb>();          // from the root again
using (var scope = provider.CreateScope())
{
    var c = scope.ServiceProvider.GetRequiredService<OrderDb>();
    Console.WriteLine($"  root #{a.InstanceId}, root #{b.InstanceId}, "
        + $"child #{c.InstanceId}");
}
Console.WriteLine("  the child scope has ended");
```

**Predict.** Three resolutions of a scoped service. Which of them return the same object? When is each one disposed?

**Observe.**

```text
  created OrderDb #1
  created OrderDb #2
  root #1, root #1, child #2
  disposed OrderDb #2
  the child scope has ended
  disposed OrderDb #1
```

**Explain.** The two requests to the root returned the same object, #1, because they used the same notebook. It was disposed only at the very end, together with the container. So a scoped service that is resolved from the root **behaves like a singleton**. Nobody changed its registration. It just landed in the one notebook that stays open until the end.

This is almost always a mistake, so .NET can check for it. If you turn validation on, the first line that asks the root fails:

```csharp
using var provider = services.BuildServiceProvider(validateScopes: true);
provider.GetRequiredService<OrderDb>();
```

```text
InvalidOperationException:
Cannot resolve scoped service 'OrderDb' from root provider.
```

ASP.NET Core turns this check on by default in the Development environment. We'll come back to its exact settings in chapter 8.

**Apply.** Never resolve scoped services from the root provider. `app.Services` in a web application **is** the root provider. If you need a scoped service during start-up, for example to prepare the database, create a scope first.

**Check yourself 10.** Is the root provider also a parent of the other scopes, so that a child scope can find scoped services in it?

### Scopes don't nest

You can create a scope from another scope, and it looks as if one is inside the other. It isn't. Each scope has its own notebook, and none of them looks into another's. We tested both parts: an inner scope doesn't share scoped services with the outer one, and it isn't closed when the outer one closes. Only singletons are shared by all scopes, because they are kept for the whole container.

### Check your understanding

**Check yourself 11.** A console program imports 50,000 orders. It opens one scope at the start and resolves everything from it. What happens to `OrderDb`, and where would you put the border instead?

**Check yourself 12.** During a request, a class opens a scope of its own and saves a log entry through the `OrderDb` it finds there. `Checkout` saves the order through the `OrderDb` of the request. Can the two be saved together or not at all? ([Answers](#15-answers))

## 7. Lifetimes: transient, scoped and singleton

This chapter puts the three rules side by side and adds what the short definitions leave out: who holds the object, who cleans it up, and what several threads or servers change.

![How long each object lives during two requests](images/di-lifetimes.svg)

*Two requests, each resolving the service twice. The numbers count the objects created for each lifetime.*

### Transient

**Why it exists.** Some objects shouldn't be shared, because they are cheap, hold something for one user only, or aren't safe to share. Transient guarantees that each consumer gets its own.

**When it is created and kept.** The container constructs one for every resolution. It doesn't keep a copy to hand out again. After that, the object lives as long as somebody refers to it, in a web request usually until the request ends.

There is an exception that surprises people. If the class implements `IDisposable`, the scope writes it on its "to clean up" page. So it stays in memory until the scope ends, even if you stopped using it long ago. Chapter 11 shows what that can do.

**Thread safety.** Each consumer has its own object, so there is normally nothing to protect. But if the *consumer* is shared between threads, its transient dependency is shared with it.

**Typical use.** Small services that hold no data: a validator, a formatter, a calculator.

**Common mistakes.** Expecting a new object for each method call (experiment 1), and expecting two classes to share one (experiment 2).

### Scoped

**Why it exists.** Several classes work together on one piece of work and must see the same state, but different pieces of work must stay apart.

**When it is created and kept.** It is constructed when it is first resolved in a scope. The scope keeps it and hands out the same object until it closes. Then the scope disposes it.

**Thread safety.** One request is usually handled by one thread at a time, so scoped services rarely need protection. The exception is when **you** start parallel work inside a request, for example with `Task.WhenAll`. Then several tasks use the same scoped object at once. An Entity Framework Core `DbContext` [doesn't allow that](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues).

**Typical use.** The database context, the current user, the current customer company, and most business services that use them.

**Common mistakes.** Using it after the request has ended, resolving it from the root, or letting a singleton hold it.

### Singleton

**Why it exists.** Some things are expensive to create, or only make sense when everybody shares them, such as a cache.

**When it is created and kept.** It is constructed when it is first resolved, from any scope. The container keeps it until the application stops, and then disposes it. (If you create the object yourself, you own it. See chapter 11.)

**Thread safety.** Many requests use the same object at the same moment. The container makes sure that it is **created** only once, even if two threads ask together. It can't protect what happens **inside** your class. That is your job, [as documented](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines#thread-safety).

**Typical use.** Caches, settings and clients that are designed to be shared.

**Common mistakes.** Keeping data of one user in a field, changing data without protection, and holding a scoped service.

### Side by side

| | Transient | Scoped | Singleton |
| --- | --- | --- | --- |
| New object when | Every resolution | First resolution in each scope | First resolution in the container |
| Shared by two classes in one request | No | Yes | Yes |
| Shared by two methods of one class | Yes, through its field | Yes | Yes |
| Shared by two requests | No | No | Yes |
| Shared by two servers or processes | No | No | **No** |
| Who keeps it | The consumer. The scope too, if it is disposable. | The scope | The container |
| Disposed when | The scope it was resolved from ends | The scope ends | The application stops |
| Must be safe for many threads | Only if its consumer is shared | Only if you work in parallel | Yes |

### One singleton for each process

The line about servers deserves attention. "One object for the whole application" is true only for **one running process**. In production, you often run several copies of the application behind a load balancer. Each has its own container and therefore its own singleton.

We started the same small program twice at the same time. Each copy counted its orders in a singleton:

```text
Process A: count = 3
Process B: count = 2
```

Five orders were counted, but no copy knows about all five. If you keep a visitor limit, a lock or a "current sale" in a singleton, it works on your machine and gives wrong answers on three servers. Data that all copies must agree on belongs outside the process, in a database or a shared cache.

### Choosing a lifetime

Start with one question, which isn't a law: who does the state belong to?

1. **To this piece of work?** The database context, the current user. Use **scoped**.
2. **To everybody?** A cache, or something expensive and safe to share. Use **singleton**, and make it safe for many threads.
3. **To nobody, because there is none?** Transient is simple and safe. A singleton also works and creates fewer objects, but the day someone adds a scoped dependency to it, you have a bug. Microsoft's pages don't agree here: the [guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines#recommendations) advise against singletons without state, and the [lifetimes page](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes#singleton) calls them common.

**Recommendation:** when you are unsure in a web application, start with scoped. It can use both scoped and singleton services without trouble. But no singleton may hold it, and parallel work mustn't share it.

The database context shows where the rule ends. Scoped fits a normal request. For parallel work, or in Blazor, where a scope can last for hours, it's often better to create [a context for each operation](https://learn.microsoft.com/en-us/aspnet/core/blazor/blazor-ef-core). Problem 1 in chapter 12 shows the factory for it.

### Experiment 7: many threads, one singleton

**Objective.** See what "not safe for many threads" looks like.

```csharp
public class OrderStats                              // registered as a singleton
{
    private int _count;
    public int Count => _count;
    public void Add() => _count++;
    public void AddSafely() => Interlocked.Increment(ref _count);
}
```

```csharp
var stats = provider.GetRequiredService<OrderStats>();
Parallel.For(0, 1_000_000, _ => stats.Add());
```

**Predict.** One million calls to `Add()`. What is the count? Will it be the same each time?

**Observe.** Three runs with `Add`, then one with `AddSafely`:

```text
Run 1, Add:       860,425
Run 2, Add:       770,573
Run 3, Add:       660,231
Run 4, AddSafely: 1,000,000
```

**Explain.** `_count++` looks like one step, but it is three: read the value, add one, write it back. Two threads can both read 500, both add one, and both write 501. Two orders came in, and the count grew by one. This is a **race condition**: the result depends on which thread is faster. `Interlocked.Increment` does all three as one step that nobody can interrupt, an **atomic operation**.

These numbers changed on every run. In an earlier run, two of the three results were **exactly 1,000,000**. That is the dangerous part. Such a bug can hide on the day you test and appear on the day of the sale.

**Apply.** A singleton is code that many threads run at once. The best protection is to keep no changing data in it. If you must, use `Interlocked`, a lock, or a collection made for it, such as `ConcurrentDictionary`. A test that passes doesn't prove that it's safe.

**Check yourself 13.** Would registering `OrderStats` as scoped fix the count?

### Check your understanding

**Check yourself 14.** An endpoint starts `checkout.SaveAsync()` and `stock.ReserveAsync()` together with `Task.WhenAll`. The two are different objects, and both are transient. Both take the scoped database context. Is this safe?

**Check yourself 15.** `PriceFormatter` has no fields and is a singleton. A colleague adds a field for "the currency of the current customer". What goes wrong, and what is a better change than a new lifetime? ([Answers](#15-answers))

## 8. Captive dependencies: kept for too long

You know the three rules. Most serious lifetime bugs come from one thing the rules don't say: a rule applies only at the moment of **resolution**. What happens to the object afterwards depends on who is holding it.

### Registered lifetime and effective lifetime

The **registered lifetime** is what you wrote in `Program.cs`. The **effective lifetime** is how long the object really lives. They are often the same, but not always.

In C#, an object stays alive as long as another living object refers to it. So if a singleton stores a transient service in a field, that transient object lives as long as the singleton does: until the application stops. The registration still says "transient". The object doesn't know that.

This is called a **captive dependency**. The short-lived object is held captive by the long-lived one.

### Experiment 8: a singleton holds a transient service

**Objective.** See the effective lifetime of a transient service inside a singleton.

We add a monitor that warns the team about strange orders. There is only one for the whole application:

```csharp
public class OrderMonitor(IEmailService email)      // registered as a singleton
{
    public void Alert(string text) => email.Send(text);
}
```

```csharp
services.AddTransient<IEmailService, EmailService>();
services.AddTransient<OrderService>();
services.AddSingleton<OrderMonitor>();
using var provider = services.BuildServiceProvider();

for (var request = 1; request <= 2; request++)
{
    Console.WriteLine($"Request {request}");
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<OrderService>().Place(1000 + request);
    scope.ServiceProvider.GetRequiredService<OrderMonitor>().Alert("checked");
}
```

**Predict.** `IEmailService` is transient. In request 2, will the monitor have a new one?

**Observe.**

```text
Request 1
  created EmailService #1
  created OrderService
  EmailService #1: order 1001 placed
  created EmailService #2
  EmailService #2: checked
Request 2
  created EmailService #3
  created OrderService
  EmailService #3: order 1002 placed
  EmailService #2: checked
```

**Explain.** Request 2 gave `OrderService` a new email service, #3. But the monitor used #2 again. It was constructed once, in request 1, and its constructor ran once. So its `IEmailService` was resolved **once**. It will use #2 until the application stops.

**Is this a bug?** Not by itself, and this is where many explanations are too simple. Ask what the captured object holds:

- `EmailService` keeps no changing data. Sharing it forever does no harm.
- If it collected messages in a list, many threads would now change that list together, and it would grow forever. That would be a bug.
- If it held a password that is renewed every hour, the monitor would keep the old one. Also a bug.

The container doesn't warn you about a transient service in a singleton, because it can't know which case you have. We tried it with all checks on, and nothing was reported.

**Apply.** When you inject a transient service into a singleton, you are making it a singleton. That is fine if it would be safe **as** a singleton. If not, change the design.

**Check yourself 16.** A scoped service holds a transient one. What is the effective lifetime of the transient object?

### Experiment 9: a singleton holds a scoped service

**Objective.** See what happens when a singleton needs the database.

A price cache looks like a natural singleton, and it reads its prices from the database:

```csharp
public class PriceCache(OrderDb db)                 // registered as a singleton
{
    public void Reload() => Console.WriteLine($"  PriceCache uses OrderDb #{db.InstanceId}");
}
```

```csharp
services.AddScoped<OrderDb>();
services.AddTransient<Checkout>();
services.AddSingleton<PriceCache>();
using var provider = services.BuildServiceProvider();   // no validation

for (var request = 1; request <= 2; request++)
{
    Console.WriteLine($"Request {request}");
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<Checkout>().Save();
    scope.ServiceProvider.GetRequiredService<PriceCache>().Reload();
}
Console.WriteLine("The application stops");
```

**Predict.** In request 1, will the cache use the same `OrderDb` as `Checkout`? And in request 2?

**Observe.**

```text
Request 1
  created OrderDb #1
  Checkout uses OrderDb #1
  created OrderDb #2
  PriceCache uses OrderDb #2
  disposed OrderDb #1
Request 2
  created OrderDb #3
  Checkout uses OrderDb #3
  PriceCache uses OrderDb #2
  disposed OrderDb #3
The application stops
  disposed OrderDb #2
```

**Explain.** This result surprises most people twice.

First, the cache doesn't use the `OrderDb` of request 1. It gets one of its own, #2. A singleton belongs to the whole container, so the container builds it, and everything it needs, from the **root** provider. The notebook of the current request isn't used.

Second, #2 is never replaced. Requests come and go with #1 and #3, but the cache keeps #2, and it is closed only when the application stops.

![The cache keeps its own database object for as long as the application runs](images/di-effective.svg)

*Each request has its own object. The singleton holds one that no request will ever close.*

**Why it is a problem.** Unlike the email service, a database context must never be used by two requests at the same moment. All requests that use the cache now share one, so two of them can do exactly that. The sections below show what that does.

**Check yourself 17.** Why does the database connection of request 1 close correctly, although the singleton was created during request 1?

### What if the captured object is the current user?

People often say that every customer then becomes the first one. We tried it. For each request, we filled the scoped `CurrentUser` with a name, first Asha and then Ravi. The singleton saw an **empty** name both times. It held another object, from the root, that nobody ever filled.

Customer data leaks in a slightly different way. Something long-lived **writes** to the object that it shares, or it copies the first customer's name into a field and keeps it. So if you suspect a leak, ask two questions: which object is shared, and who puts customer data into it?

### The same mistake with a real database context

`OrderDb` only showed us **which** object is used. What does sharing it do? Here is a price cache with a real Entity Framework Core context, `ShopDb`, and a SQLite database with 900 prices:

```csharp
public class PriceCache(ShopDb db)               // registered as a singleton
{
    public Task<List<Price>> LoadAsync(int page) => db.Prices
        .OrderBy(p => p.Id).Skip(page * 300).Take(300).ToListAsync();

    public int Remembered => db.ChangeTracker.Entries().Count();
}
```

First, three requests come one after the other, and each loads another page of 300 prices:

```text
Request 1: the context remembers 300 rows
Request 2: the context remembers 600 rows
Request 3: the context remembers 900 rows
```

A context remembers each entity that it loads in a normal query, so that it can later save the changes. In a request, that's useful and short. Here, nobody ever closes the context, so it only grows.

Then we started 200 loads at once. As a comparison, a second version opens a scope for each load:

```text
Shared context, 200 requests at once: 186 failed
Own scope, 200 requests at once: 0 failed
```

Nearly all the errors had the same text: "A second operation was started on this context instance before a previous operation completed". The rest looked unrelated, such as `ObjectDisposedException`. **Experimentally observed:** in three runs, between 184 and 195 of the 200 loads failed. The exact number depends on timing. The lesson is in the first three requests: **with one request at a time, nothing fails at all.** That is why this bug passes the test on your machine.

### Let the container find it

.NET can detect this second case. Two settings control the checks:

```csharp
services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
```

```text
InvalidOperationException:
Cannot consume scoped service 'OrderDb' from singleton 'PriceCache'.
```

(This is the message inside. With `ValidateOnBuild`, .NET puts all the mistakes that it finds into one `AggregateException`.)

- `ValidateScopes` looks for scoped services that are held by singletons or resolved from the root. On its own, it does so when a service is first resolved, perhaps hours after the start.
- `ValidateOnBuild` goes through all registrations when the container is built and checks that each one *could* be created. It creates nothing. Without it, a missing registration is discovered when somebody first asks for it.

Only the two together report a captive dependency **at start**. We tried `ValidateOnBuild` alone, and it said nothing, because it doesn't look at lifetimes.

**Documented:** in an ASP.NET Core application, both are [on by default in the Development environment](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/9/hostbuilder-validation) and off elsewhere. If you call `BuildServiceProvider()` yourself, as in our small programs, both are off. **Recommendation:** turn them on everywhere. The start is slightly slower, but a mistake stops the release and not a customer:

```csharp
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});
```

### What the checks can't see

The checks read constructors, so anything else is invisible to them. We tried each case with both settings on:

| Mistake | Found at start? |
| --- | --- |
| A singleton asks for a scoped service in its constructor | Yes |
| A dependency was never registered | Yes |
| Two services need each other in a circle | Yes |
| The same mistakes inside a factory, such as `AddSingleton(sp => ...)` | No. A factory is code, and the container can't look inside. A scoped service taken from the root still fails when the factory runs. |
| A generic registration such as `Repository<>` | Not by itself. It's checked when a registered class names a closed form, such as `Repository<Order>`, in its constructor. |
| A controller that asks for an unregistered service | No, only when it is called. By default, controllers aren't in the container's list. With [`AddControllersAsServices`](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/dependency-injection), they are, and then it was found at start. |
| An unregistered parameter with a default value, such as `IEmailService? email = null` | No. The container passes the default value (chapter 3). |
| A minimal API endpoint that does the same | It depends, see below |
| A singleton that holds a **transient** service | Not reported, unless the transient one needs something scoped |

**Minimal APIs behave in their own way,** because the container isn't the first to read the parameters. If ASP.NET Core doesn't find a type in the container, it takes the parameter for the **body** of the request. A `GET` can't have such a body, so our application didn't start: "Body was inferred but the method does not allow inferred body parameters". With `POST`, it started, and a call without a body got a 400, as if the customer had sent wrong data. The dangerous case is a `POST` **with** a body: we forgot to register a class `Discounts`, sent `{"percent": 90}`, and the endpoint ran with a discount of 90. The caller had filled in our service. With `[FromServices]` before the parameter, the call failed with a clear message: "No service for type 'Missing' has been registered". The rules are described under [parameter binding](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding).

**A circle inside factories is worse than an error.** **Experimentally observed:** two singletons were registered with factories, and each factory asked for the other. Both checks were on. The container was built without a complaint, and the first resolution never came back. We stopped the program after eight seconds. That was .NET 10. According to its [source code](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceLookup/CallSiteRuntimeResolver.cs), .NET 11 notices this for singletons and reports a circular dependency.

To find most of the rest, start the real application in a test and call each important endpoint. Chapter 13 shows such a test.

### How to fix a captive dependency

1. **Make the consumer shorter-lived.** Often it can be scoped, too.
2. **Create a scope when you need it.** Inject `IServiceScopeFactory`, and open and close a scope for each operation.
3. **Split the class.** Our cache **keeps** prices, which is a singleton's job, and **loads** them, which needs the database. Let a scoped service load them and hand over the result.

Don't make the database context a singleton too. The message disappears, but the problem stays.

### Check your understanding

**Check yourself 18.** `PriceCache` is a singleton and holds the scoped `OrderDb`, so validation stops the application. Somebody registers `OrderDb` as **transient**, and the application starts again. Is the problem solved?

**Check yourself 19.** In Production, with default settings, `AddSingleton(sp => new PriceCache(sp.GetRequiredService<CurrentUser>()))` is registered, and `CurrentUser` is scoped. What do the customers see? What changes when `ValidateScopes` is on? ([Answers](#15-answers))

## 9. Inside the container: how objects are built

You can use the container well without this chapter. But it explains why the rules are as they are, and senior interviewers like to go here. The names in this chapter come from the .NET 10 source code. **They are implementation details.** The behaviour they explain is mostly documented, but the classes may change.

### From a list to a plan

When you ask for `OrderService` for the first time, the container doesn't create it at once. First it makes a plan. In the source code, one step of that plan is called a **call site**.

```mermaid
flowchart TD
    A["Somebody asks for OrderService"] --> B{"Is there a plan for this type?"}
    B -- "No" --> C["Find the last registration, read the constructor,<br/>plan each parameter, and keep the plan"]
    B -- "Yes" --> F{"What is the lifetime?"}
    C --> F
    F -- "Singleton" --> G["Take it from the container,<br/>or create it once in the root"]
    F -- "Scoped" --> H["Take it from this scope,<br/>or create it and keep it"]
    F -- "Transient" --> I["Create a new object"]
```

*The plan is made once for each type. The lifetime decision is made at every resolution. A new object that is disposable is also written on the clean-up list.*

Making the plan is the slow part, because reading constructors uses **reflection**, the ability of a program to examine its own classes. So the plan is kept and used again.

While making a plan, the container remembers which types it is currently working on. If it meets one of them again, it has found a circle and stops with an error. Without this, it would run forever.

### Which constructor is used?

If a class has several public constructors, the container picks the one with the **most parameters that it can provide**. This rule is [documented](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview#constructor-selection-rules):

```csharp
public class Notifier
{
    public Notifier(IEmail email) => Used = "email";
    public Notifier(IEmail email, ISms sms) => Used = "email and text message";
    public string Used { get; }
}
```

With only `IEmail` registered, the first one is used. When `ISms` is registered too, the second one is. So adding a registration somewhere else can silently change how this class is built. "Most parameters" isn't the whole rule, though. Among the constructors that would work, the longest must also contain every parameter type of the others. We gave a class one constructor with `IEmail`, and another with `ISms` and `IClock`, and registered all three. The second one is longer, and we still got an error about ambiguous constructors.

**Recommendation:** give each service exactly one public constructor.

### Where the objects are kept

This is the technical version of the notebook:

- **Singletons** are kept with their plan, once for the whole container. If two threads ask for a singleton that doesn't exist yet, the first one takes a lock and creates it, and the second waits.
- **Scoped** objects are kept in a dictionary that belongs to the scope. While one is being created, the scope is locked. So two parallel tasks in one request get the same object.
- **Transient** objects aren't kept anywhere, unless they are disposable. Then they are added to the scope's clean-up list.

Now experiment 6 makes sense. The root provider is also a scope. If you ask it for a scoped service, the object is kept in the root, which lasts until the application stops.

### Which provider do I receive?

You can inject `IServiceProvider` itself. Which one do you get? The one from the scope in which **your object** was built. We checked: a transient service receives the provider of the current scope, and a singleton receives the **root** provider. So a singleton that calls `provider.GetRequiredService<OrderDb>()` asks the root, with all the problems of experiment 6.

### Why it is fast

The first resolutions follow the plan step by step. When a type has been resolved twice, .NET 10 prepares a compiled version of its plan in the background and uses that from then on.

We measured it on a laptop that was also doing other work. Each number is the middle value of 25 rounds of one million repeats, after a warm-up. The table shows the lowest and highest result of three runs:

| | With `new` | Through the container |
| --- | --- | --- |
| One small object | 31 to 54 ns | 79 to 121 ns |
| Eight connected objects | 159 to 178 ns | 185 to 308 ns |

A nanosecond (ns) is a billionth of a second. Even a database query that takes only one millisecond takes a million of them. The numbers will differ on your machine, but the conclusion won't: the container is almost never your performance problem. Slow constructors can be, as you'll see in chapter 12.

Where .NET may not create code while running, as with Native AOT, the container skips the compiled version and follows the plan each time. The rules for lifetimes are the same. But a few registrations don't work there, such as an open generic (chapter 10) that is used with a value type like `int`.

### Check your understanding

**Check yourself 20.** The first call of an endpoint takes 900 milliseconds, and later calls take 5. A colleague blames the container and wants to replace it. What would you check first?

**Check yourself 21.** A scoped service receives `IServiceProvider` and puts it into a static field, so that other code can use it later. What happens after the request? ([Answers](#15-answers))

## 10. Factories, keyed services, options and more

This chapter covers what you'll meet in real ASP.NET Core applications. For each tool: what problem it solves, how to use it, and where it stops helping.

### Factory registrations

Sometimes the container can't work out how to build an object, for example because a constructor needs a value that isn't a service. Then you give it a small function:

```csharp
builder.Services.AddSingleton(sp =>
    new OrderMonitor(sp.GetRequiredService<IEmailService>()));
```

`sp` is the provider of the current scope, or the root provider for a singleton. The lifetime rules stay the same: this function runs once, because it is a singleton.

**Limits.** The start-up checks can't look inside. The function must be quick and can't be `async`. Waiting for a task inside it with `.Result` can cause a deadlock. If something needs slow or asynchronous preparation, do it in a hosted service at start-up.

### Several implementations of one interface

Before an order is accepted, it must pass a number of rules. Each rule is a small class, and new ones will be added. Register them all for the same interface:

```csharp
public interface IOrderRule { string? Check(Order order); }

public class NotEmptyRule : IOrderRule
{
    public string? Check(Order order) => order.Total > 0 ? null : "The order is empty";
}

public class LimitRule : IOrderRule
{
    public string? Check(Order order) => order.Total <= 100_000 ? null : "Needs approval";
}

public class OrderChecker(IEnumerable<IOrderRule> rules)
{
    public string[] Check(Order order)
        => rules.Select(r => r.Check(order)).OfType<string>().ToArray();
}
```

```csharp
services.AddScoped<IOrderRule, NotEmptyRule>();
services.AddScoped<IOrderRule, LimitRule>();
services.AddScoped<OrderChecker>();
```

`OrderChecker` asks for `IEnumerable<IOrderRule>` and receives all of them, in the order they were registered. To add a rule, you add a class and one line. `OrderChecker` never changes.

If you ask for a single `IOrderRule`, you get the **last** one registered, here `LimitRule`. There is no warning. If nothing is registered, asking for one fails, but asking for the collection gives you an empty one. A rule that somebody forgot to register is therefore silently skipped, so test that all of them are present.

### Adding only when it's missing

If you write a library, you want to offer a default without replacing what the application chose. For that, there are the `TryAdd` methods:

```csharp
services.TryAddScoped<IOrderRule, NotEmptyRule>();      // added, the list was empty
services.TryAddScoped<IOrderRule, LimitRule>();         // ignored, IOrderRule exists

services.TryAddEnumerable(ServiceDescriptor.Scoped<IOrderRule, LimitRule>());  // added
services.TryAddEnumerable(ServiceDescriptor.Scoped<IOrderRule, LimitRule>());  // ignored
```

The result is two registrations: `NotEmptyRule` and `LimitRule`. `TryAdd` looks only at the **interface**: is anything registered for it? `TryAddEnumerable` looks at the interface **and the class**. Use it for collections, where several are fine but the same one twice is a mistake.

The order matters, because `TryAdd` sees only what was registered **before** it. If the application uses a normal `Add` after your library's `TryAdd`, both are in the list. Asking for one still gives the application's class, because it's the last. But asking for `IEnumerable` gives both.

### One class behind two interfaces

A small trap. `OrderStore` implements both `IOrderReader` and `IOrderWriter`, and you register it for both as scoped. In one request, do both interfaces give you the same object? **No.** Each registration is kept separately, so you get two objects that don't know about each other's data. The same is true for singletons: "one object" means one **for each registration**.

If you want one object, register the class once and let both interfaces point to it:

```csharp
services.AddScoped<OrderStore>();
services.AddScoped<IOrderReader>(sp => sp.GetRequiredService<OrderStore>());
services.AddScoped<IOrderWriter>(sp => sp.GetRequiredService<OrderStore>());
```

**A detail for experts.** When we ran this on .NET 10 with a disposable `OrderStore`, its `Dispose` method was called **three times** at the end of the scope, once for each registration. The [source code of .NET 11](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceLookup/ServiceProviderEngineScope.cs) removes such duplicates. The general lesson holds for every version: `Dispose` must be safe to call more than once.

### Adding something around a service

Prices are read far more often than they change, so we want to remember them. Neither `SqlPrices` nor the classes that use `IPrices` should notice. So we write a class that **is** an `IPrices` and also **holds** one:

```csharp
public class CachedPrices(IPrices inner, PriceMemory memory) : IPrices
{
    public decimal Get(int product) => memory.GetOrAdd(product, inner.Get);
}
```

This is a **decorator**: it has the same interface as the object inside, and adds something before or after. The built-in container has no method for it, but a factory is enough:

```csharp
services.AddScoped<SqlPrices>();
services.AddScoped<IPrices>(sp => new CachedPrices(
    sp.GetRequiredService<SqlPrices>(), sp.GetRequiredService<PriceMemory>()));
services.AddSingleton<PriceMemory>();
```

We asked for a price in two requests. Only the first one went to the database:

```text
Request 1
  asks the database
  price 499
Request 2
  price 499
```

Look at the lifetimes. The **decorator** is scoped, because it holds `SqlPrices`, which uses the scoped database context. Only the **memory** is a singleton. If you made the decorator a singleton, it would capture the context, and the check at start wouldn't see it, because it's inside a factory.

**Limits.** With two decorators, the order is decided inside the factory: logging around caching also logs the cache hits, and caching around logging doesn't. Each decorated interface needs such a factory, and each new constructor parameter must be added there. For three interfaces, that's nothing. For sixty, it's a reason to look at a library or another container. This small cache also never forgets a price. A real one needs an expiry time.

### Keyed services

The shop accepts cards and UPI. Both are payment gateways, but refunds must go through UPI. Since .NET 8, you can give each registration a [**key**](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview#keyed-services):

```csharp
services.AddKeyedScoped<IPaymentGateway, CardGateway>("card");
services.AddKeyedScoped<IPaymentGateway, UpiGateway>("upi");
```

```csharp
public class RefundPayments([FromKeyedServices("upi")] IPaymentGateway gateway)
{
    // ...
}
```

When the key is known only at run time, use `GetRequiredKeyedService<IPaymentGateway>(key)`. Asking **without** a key doesn't find keyed services, and asking with a key doesn't find one that was registered without.

**Limits.** The key becomes part of the consumer's code. That is fine for a fixed choice. If the choice depends on data, such as what the customer selected, inject all gateways and let each one say what it can handle. Then the decision stays in one place and can be tested.

### Generic registrations

You have a `Repository<T>` for each kind of data and don't want one registration for each. Register the pattern once:

```csharp
public interface IRepository<T> { string Describe(); }

public class Repository<T> : IRepository<T>
{
    public string Describe() => $"Repository for {typeof(T).Name}";
}
```

```csharp
services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
services.AddScoped<IRepository<Customer>, AuditedRepository>();
```

This is called an **open generic** registration, because `T` is still open. When somebody asks for `IRepository<Product>`, the container fills in `Product`. The second line shows that you can still choose a special class for one type: `IRepository<Customer>` gives you `AuditedRepository`.

**Limit.** The start-up check skips the open registration itself, because it can't know which types you'll use. It does check `IRepository<Product>` when a registered class asks for it in its constructor.

### Settings: the options pattern

Classes shouldn't read the configuration file themselves. Describe the settings in a class and let .NET fill it:

```csharp
public class EmailOptions
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; }
}
```

```csharp
builder.Services.AddOptions<EmailOptions>()
    .BindConfiguration("Email")
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

```csharp
public class SmtpClientFactory(IOptions<EmailOptions> options)
{
    public string Address => $"{options.Value.Host}:{options.Value.Port}";
}
```

`ValidateOnStart` is worth the extra line. With port 0 in the configuration, our application refused to start:

```text
OptionsValidationException:
DataAnnotation validation failed for 'EmailOptions' members:
'Port' with the error: 'The field Port must be between 1 and 65535.'.
```

Without it, the check runs only when the settings are first used, perhaps by your first customer. There are three ways to receive the settings, and each has a lifetime you now understand:

| Inject | Lifetime | Use it when |
| --- | --- | --- |
| `IOptions<T>` | Singleton | The settings don't change while the application runs |
| `IOptionsSnapshot<T>` | Scoped | Each request should see the current settings. A singleton can't use it. |
| `IOptionsMonitor<T>` | Singleton | A singleton needs current settings, or wants to know when they change |

The last two see a change only if the [source of the setting can be reloaded](https://learn.microsoft.com/en-us/dotnet/core/extensions/options#use-ioptionssnapshot-to-read-updated-data), as the JSON files of an ASP.NET Core application are by default.

### Calling other services over HTTP

Creating a new `HttpClient` for each call can use up the network connections of the machine. Keeping one forever can mean that it never notices when the address behind a name changes. `IHttpClientFactory` solves both, because it shares and renews the connections underneath:

```csharp
public class CourierClient(HttpClient http)
{
    public Task<string> TrackAsync(int orderId)
        => http.GetStringAsync($"parcels/{orderId}");
}
```

```csharp
builder.Services.AddHttpClient<CourierClient>(http =>
{
    http.BaseAddress = new Uri("https://courier.example.com/");
    http.Timeout = TimeSpan.FromSeconds(5);
});
```

This is a **typed client**. It is registered as **transient**, and by default the connection handler behind it is renewed [every two minutes](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#httpclient-lifetime-management). Now you can see the trap yourself: if a singleton holds a `CourierClient`, it is captive, and the renewal never reaches it. In a singleton, inject `IHttpClientFactory` and create a client when you need one. The documented alternative is one long-lived client whose `SocketsHttpHandler` has a `PooledConnectionLifetime`, so that it renews its connections itself.

### Middleware

Every request passes through a chain of small components, such as the one that checks who the user is. They are called **middleware**. A normal middleware class is built [**once**](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write), when the application starts. So it is a singleton in practice, although you never registered it as one:

```csharp
public class CustomerMiddleware(RequestDelegate next)      // built once, at start
{
    public async Task InvokeAsync(HttpContext http, CurrentCustomer customer)
    {                                    // customer is resolved for each request
        customer.Name = http.Request.Headers["X-Customer"];
        await next(http);
    }
}
```

The constructor may take only things that are safe to keep forever. Anything that belongs to a request goes into the parameters of `InvokeAsync`, because those are resolved from the request's scope each time. If you put the scoped `CurrentCustomer` in the constructor, it would be resolved from the root.

There is a second kind. A middleware class that implements `IMiddleware` and is registered as scoped or transient is [created for each request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/extensibility), so its constructor may take scoped services.

(The header keeps this example short. In a real application, never believe a name that the caller sends. Take it from the signed-in user.)

### Background work

A `BackgroundService` runs beside the web requests, for example to send emails that are waiting. Hosted services are **singletons**, and nobody creates a scope for them. If you inject a scoped service in the constructor, Development stops you with the message you already know.

So the service creates its own scope, one for each round of work:

```csharp
public class EmailWorker(IServiceScopeFactory scopes, ILogger<EmailWorker> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(stop))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var emails = scope.ServiceProvider.GetRequiredService<PendingEmails>();
                await emails.SendNextAsync(stop);
            }
            catch (Exception ex) when (!stop.IsCancellationRequested)
            {
                log.LogError(ex, "Sending failed. Trying again in the next round");
            }
        }
    }
}
```

```mermaid
sequenceDiagram
    participant W as EmailWorker (one, forever)
    participant F as IServiceScopeFactory
    participant S as Scope for this round
    participant D as Scoped services
    loop every 5 seconds
        W->>F: CreateAsyncScope()
        F->>S: a new, empty notebook
        W->>S: resolve PendingEmails
        S->>D: create it and its database context
        W->>D: SendNextAsync()
        W->>S: end of the round, close the scope
        S->>D: dispose
    end
```

*The worker lives as long as the application. Each round gets fresh scoped services.*

Three details in this code matter. The scope is created **inside** the loop. One scope for the whole life of the worker would keep a single database context open for weeks. `CreateAsyncScope` is used so that services with asynchronous clean-up work correctly. And errors are caught **inside** the loop, because by default an unhandled error in a background service [stops the whole application](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling).

Look at the condition after `catch`, too. It lets an exception through only when the application is stopping. Many examples say `ex is not OperationCanceledException` instead. But a timeout of `HttpClient` is such an exception, too. We tried both with a client that always timed out. With that condition, the first timeout stopped the application. With ours, the worker was still running after 15 rounds.

### Creating an object that isn't registered

Sometimes you need an object that takes some values from you and some services from the container. `ActivatorUtilities` combines the two:

```csharp
public class InvoiceExport(int orderId, PdfFonts fonts)
{
    public string FileName => $"invoice-{orderId}.pdf";
}
```

```csharp
var export = ActivatorUtilities.CreateInstance<InvoiceExport>(provider, 1001);
```

You gave the number, and the container provided `PdfFonts`. The new object is **not** tracked by the container. If it is disposable, you must dispose it. ASP.NET Core uses this method itself, for example to build middleware. In your own code, a small factory class that uses it is better than calling it everywhere.

### Asking for the provider yourself

You could inject `IServiceProvider` and ask for things when you need them. This is called the **service locator** pattern, and it is usually a bad idea:

- The constructor says "I need a provider", and hides what the class really needs.
- A missing registration is found only when that line runs.
- A test must build a container, or a fake one, instead of handing over one object.

There are good uses: creating a scope in a background service, writing a factory, or building a framework. There, the provider is the honest dependency.

### Check your understanding

**Check yourself 22.** Two modules both register `LimitRule` with `AddScoped<IOrderRule, LimitRule>()`. What does the customer notice, and how could the modules have prevented it?

**Check yourself 23.** `CustomerMiddleware` takes the scoped `CurrentCustomer` in its constructor, and the application runs in Production with default settings. Two customers send requests. What does each request see? ([Answers](#15-answers))

## 11. Disposal: who cleans up?

Some objects hold something that must be given back: a database connection, a file, a network socket. In .NET, such classes implement `IDisposable`, with a method `Dispose()` that gives it back. If giving it back takes time, for example because the last messages must still be sent, they implement `IAsyncDisposable`, with `DisposeAsync()`.

The garbage collector doesn't replace this. It frees **memory**, at a time of its own choosing. It doesn't know that a database allows only 100 connections.

### One rule

**Whoever creates an object is responsible for disposing it.** The container [follows this rule](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines#disposal-of-services), and so should you.

### Experiment 10: who is disposed, and when?

**Objective.** See when each lifetime is cleaned up, and what the container leaves alone.

```csharp
public abstract class Tracked(string name) : IDisposable
{
    public void Dispose() => Console.WriteLine($"  disposed {name}");
}
public class Receipt() : Tracked("Receipt (transient)");
public class Session() : Tracked("Session (scoped)");
public class Connection() : Tracked("Connection (singleton)");
public class Printer() : Tracked("Printer (created by us)");
```

```csharp
services.AddTransient<Receipt>();
services.AddScoped<Session>();
services.AddSingleton<Connection>();
var printer = new Printer();
services.AddSingleton(printer);          // we created this one

var provider = services.BuildServiceProvider();
using (var scope = provider.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<Connection>();
    scope.ServiceProvider.GetRequiredService<Session>();
    scope.ServiceProvider.GetRequiredService<Receipt>();
    scope.ServiceProvider.GetRequiredService<Receipt>();
    scope.ServiceProvider.GetRequiredService<Printer>();
    Console.WriteLine("End of the scope:");
}

Console.WriteLine("End of the application:");
provider.Dispose();
```

**Predict.** We resolve five times: a connection, a session, two receipts and a printer. Which are disposed at the end of the scope, in which order, and what is left for the end?

**Observe.**

```text
End of the scope:
  disposed Receipt (transient)
  disposed Receipt (transient)
  disposed Session (scoped)
End of the application:
  disposed Connection (singleton)
```

**Explain.** When the scope ended, it went through its clean-up list **backwards**: the last object created was disposed first. This order is deliberate. An object that was created later may still use one that was created earlier, so the earlier one must stay usable.

Both receipts were disposed. They are transient, but they are disposable, so the scope remembered each of them.

The connection is a singleton, so it stayed until the container was disposed.

```mermaid
sequenceDiagram
    participant Y as Your code
    participant S as Scope
    participant R as Root
    Y->>S: resolve Connection
    S->>R: create it, note it on the root's clean-up list
    Y->>S: resolve Session, Receipt, Receipt
    Note over S: creates them and notes them<br/>on its own clean-up list
    Y->>S: end of the scope
    Note over S: disposes Receipt, Receipt, Session
    Y->>R: end of the application
    Note over R: disposes Connection
```

*Each object goes on the list of whoever keeps it. Each list is worked through backwards.*

The printer was **never** disposed. We created it with `new` and only handed it over. The container didn't create it, so it doesn't own it.

**Apply.** `AddSingleton(new Printer())` leaves the clean-up to you. `AddSingleton<Printer>()` and `AddSingleton(sp => new Printer())` leave it to the container. In the first, it makes the object itself. In the second, it calls your function, and then owns whatever the function returns.

**Check yourself 24.** Why is it safe for an order service to use its database context inside its own `Dispose` method?

### Don't dispose what you were given

A common mistake is to clean up an injected service "to be safe":

```csharp
public class Invoicing(InvoiceDb db)
{
    public void Create()
    {
        using (db)                           // wrong: we didn't create it
        {
            db.Save("Invoicing");
        }
    }
}
```

`Invoicing` didn't create the database object, so it isn't its job. In our test, `Invoicing` saved its data, and then `Shipping`, later in the same request, failed:

```text
  Invoicing saved
  Shipping failed: ObjectDisposedException
```

The correct version is shorter. Use the object and leave it alone. The scope will dispose it at the end of the request.

If you need an object for a **shorter** time than the scope, don't take it from the container. Take a factory. For Entity Framework Core, that is `IDbContextFactory<T>`. It creates a context when you ask, and then **you** own it and dispose it with `using`.

### Ownership across a border

The same question comes up when you write a library: the application gives you a connection. Who closes it? If both sides think "the other one", it stays open, and the database soon refuses new connections. If both close it, somebody works with a closed object. So say it where the caller can't miss it. If the caller passes an **object**, the caller keeps it, and the library never disposes it. If the caller passes a **factory**, the library creates the object and disposes it. That is a recommendation, and not every .NET class works like this. `StreamReader` [closes the stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader.-ctor) that you pass, unless you set `leaveOpen` to `true`. So check it when you use a library, and say it clearly in your own.

### Asynchronous clean-up

If a class has only `DisposeAsync`, a normal `using` can't clean it up. This message bus must send its last messages first:

```csharp
public class MessageBus : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(10);                // sends the last messages
        Console.WriteLine("  MessageBus closed");
    }
}
```

With `using (var scope = provider.CreateScope())`, we got an error when the scope ended:

```text
InvalidOperationException:
'MessageBus' type only implements IAsyncDisposable.
Use DisposeAsync to dispose the container.
```

With an asynchronous scope, it worked:

```csharp
await using (var scope = provider.CreateAsyncScope())
{
    scope.ServiceProvider.GetRequiredService<MessageBus>();
}
```

ASP.NET Core closes the request scope asynchronously, so inside a request you don't need to think about it. When you create a scope yourself in `async` code, use `CreateAsyncScope` with `await using`.

### Experiment 11: the leak you can't see

**Objective.** See what happens to disposable transient objects that are resolved from the root.

```csharp
public class InvoicePdf : IDisposable
{
    private readonly byte[] _buffer = new byte[10_000];
    public void Dispose() { }
}
```

```csharp
// A: from the root provider
for (var i = 0; i < 10_000; i++)
    provider.GetRequiredService<InvoicePdf>();
```

```csharp
// B: one scope for each PDF
for (var i = 0; i < 10_000; i++)
{
    using var scope = provider.CreateScope();
    scope.ServiceProvider.GetRequiredService<InvoicePdf>();
}
```

**Predict.** Each PDF uses about 10 KB, and we keep none of them. After each loop, we ask .NET to free all memory it can. How much is still in use after A, and after B?

**Observe.**

```text
A: 100 MB still in memory
B: 0 MB still in memory
```

**Explain.** `InvoicePdf` is disposable, so the container writes each one on a clean-up list. In A, that list belongs to the root, which is closed when the application stops. So 10,000 PDFs wait there, and the garbage collector can't free them because the list still refers to them. In B, each scope is closed at once, and its list disappears with it.

**Apply.** Never resolve disposable transient services from the root, and don't let a singleton create them through the root provider. In a real system, memory then rises slowly for days.

**Check yourself 25.** Would the same leak happen if `InvoicePdf` didn't implement `IDisposable`?

### If disposal fails

`Dispose` should never throw an exception. If it does, versions differ. **Documented:** up to .NET 10, the scope stops at the first exception, and the remaining objects are not disposed. From .NET 11, it [continues with all of them](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions) and reports the errors at the end. On .NET 10, we resolved `First` and then `Second`, and `Second` threw. `First` was never disposed:

```text
  Second throws
  scope: InvalidOperationException: Second failed
```

### Check your understanding

**Check yourself 26.** You keep one `printer` in a variable and register it with `AddScoped(sp => printer)`. The first request prints. What happens in the second?

**Check yourself 27.** At the end of a request, the scope disposes three objects on .NET 10. The first `Dispose` throws. What happened to the database context, which was created before the other two? ([Answers](#15-answers))

## 12. Ten problems from production

Each of these happens in real systems. They are described the way you would meet them: first what you see, then what is behind it. You have already seen the mechanism of several in an experiment. Here you learn to recognise them from the outside.

### Problem 1: the database context inside a singleton

**What you see.** Under load, random requests fail with "A second operation was started on this context instance before a previous operation completed." On a quiet test system, all is well. Memory grows slowly.

**The code.** `PriceCache` is a singleton and takes the database context in its constructor.

**What happens.** The cache gets one context from the root provider and keeps it (experiment 9). All requests that use the cache share that one context. It isn't made for several threads, and it remembers every entity it has loaded.

**How to confirm it.** Turn on both checks and start the application. The message names both classes. (With `ValidateScopes` alone, it appears only when the singleton is first resolved.) If it reports nothing, look for a factory registration, because the check can't see inside one.

**The fix.** If the class doesn't have to be a singleton, make it scoped. If it does, open a scope for each reload:

```csharp
public class PriceCache(IServiceScopeFactory scopes)
{
    private IReadOnlyList<string> _prices = [];

    public async Task ReloadAsync()
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
        _prices = db.Prices();               // replaces the old list in one step
    }
}
```

**The trade-off.** The dependency on the database is no longer visible in the constructor. With Entity Framework Core, a context factory is a clearer alternative, because its name says what the class needs:

```csharp
public class PriceCache(IDbContextFactory<ShopDb> contexts)      // a singleton
{
    private IReadOnlyList<Price> _prices = [];

    public async Task ReloadAsync()
    {
        await using var db = await contexts.CreateDbContextAsync();
        _prices = await db.Prices.AsNoTracking().ToListAsync();
    }
}
```

You register it with `AddDbContextFactory`. The factory itself is a singleton by default, so a singleton may hold it, and both checks accept it. It isn't a context. It makes a new one for each call, and because **you** asked for it, **you** dispose it. That is what `await using` does here.

### Problem 2: a transient service with a memory

**What you see.** Some customers receive a message that belongs to somebody else's order. It happens rarely, and only when the site is busy.

**The code.** A transient `MessageBuilder` collects lines of text in a list and then produces the message. A singleton `NotificationSender` takes it in its constructor.

**What happens.** The developer of `MessageBuilder` assumed that each user gets a new one, because it is transient. But the singleton resolved it once (experiment 8). All requests now add lines to the same list.

**How to confirm it.** No check reports this. Write an instance number to the log, as in our experiments. If the same number appears in many requests, the object is shared. In a code review, look for every singleton and ask what each of its dependencies keeps.

**The fix.** Let the singleton create a new builder for each message, with `new` or a small factory. A builder is a short-lived helper, not a service.

**The trade-off.** None worth mentioning. This is a case where `new` is the better tool.

### Problem 3: a scoped service from the root

**What you see.** "Cannot resolve scoped service 'OrderDb' from root provider" on a developer's machine. Or, in Production, no error at all and old data.

**The code.** In `Program.cs`: `app.Services.GetRequiredService<OrderDb>()`, usually to prepare the database at start.

**What happens.** `app.Services` is the root provider. In Development, validation stops you. In Production, where validation is off by default, it works, and the object lives until the application stops (experiment 6).

**How to confirm it.** Production gives you no message, so make it appear earlier: start the application once in the build with both checks on. In the code, search for `app.Services` and for `IServiceProvider` in singletons.

**The fix.** Create a scope around the start-up work:

```csharp
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    // prepare the database
}
```

**The trade-off.** The fix itself has none. But consider whether this work belongs in the application at all. If five copies start together, all five will try to prepare the database. A separate step in the release is often safer.

### Problem 4: work that outlives its request

**What you see.** Customers get "Thank you for your order", but some confirmation emails never arrive. There is nothing in the log.

**The code.**

```csharp
app.MapPost("/orders/{id}", (int id, OrderDb db) =>
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(500);        // the email service is slow
        SendConfirmation(db, id);     // db belongs to a request that is over
    });
    return "Thank you for your order";
});
```

**What happens.** The response is sent, so the request is over. ASP.NET Core closes its scope and disposes `db`. Half a second later, the background work tries to use it. We ran a small version with the hidden error made visible:

```text
customer: Thank you for your order
background: ObjectDisposedException
```

In the original code, nobody waits for the task, so nobody sees the error.

**How to confirm it.** Search the code for `Task.Run` and for `_ =` in endpoints and controllers. Log exceptions inside the background work.

**The fix.** Save a message in the same database and the same transaction as the order. With Entity Framework Core, one `SaveChanges` for both is enough (chapter 6). A `BackgroundService` reads it later, passes it on, and handles each message in its own scope, as in chapter 10. For work that may be lost without harm, creating a new scope inside `Task.Run` is enough. Inject `IServiceScopeFactory` for it. The `IServiceProvider` of the request is closed together with the request.

**The trade-off.** A queue adds a moving part and a short delay, and a message can be handled twice, so the work must be safe to repeat. In return, it survives a restart. With `Task.Run`, everything in progress is lost when the server stops.

Don't send to a separate queue right after saving the order and believe that it's the same. If the process stops between the two steps, the order exists and the message doesn't. Saving the message first, in the order's transaction, closes that gap. This is called the **transactional outbox**.

<!-- pending cross-reference: transactional outbox, System Design -->

### Problem 5: a singleton that changes its data

**What you see.** The daily order count is a little too low. Nobody can reproduce it.

**What happens.** Several threads change the same field at once, and some changes are lost (experiment 7). With a normal `Dictionary` instead of a number, it can be worse: broken contents, or an exception from inside the collection.

**How to confirm it.** Find every singleton with a field that changes after the constructor. Then run a test with many parallel calls. If the test passes, you still don't know that it's safe. If it fails, you know that it isn't.

**The fix.** First try to remove the changing data. If it must stay, use `Interlocked` for a number and `ConcurrentDictionary` for a collection. If the contents are replaced as a whole, build a new list and exchange it in one step.

**The trade-off.** A lock makes the code correct, but requests must wait for each other. The `lock` statement can't be held across an `await`. And with several servers, the count is still wrong (problem 10).

### Problem 6: memory that only grows

**What you see.** Memory climbs a little every hour. A restart "fixes" it. After two days, the application is stopped because it uses too much.

**The code.** A singleton keeps an `IServiceProvider` and asks it for an `InvoicePdf` for each invoice.

**What happens.** A singleton receives the **root** provider. Each disposable object it creates there is kept until the application stops (experiment 11).

**How to confirm it.** Take two memory snapshots some minutes apart, with `dotnet-gcdump` or Visual Studio, and compare them. One type will have grown. Ask what is holding it. The answer will be a list inside `ServiceProviderEngineScope`, which is the root's clean-up page.

**The fix.** Create a scope for each invoice. Or inject a factory that creates the PDF, and dispose it yourself with `using`. Microsoft's guidance goes further and [advises against](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines#general-idisposable-guidelines) registering disposable services as transient at all.

**The trade-off.** With a factory, the caller owns the object and must remember to dispose it. With a scope, the clean-up is automatic but happens a little later.

### Problem 7: a second container by accident

**What you see.** A cache that should be shared is empty in one part of the application. Or two objects exist where there should be one.

**The code.** During registration, somebody needed a service, so they built a container to get it:

```csharp
services.AddSingleton<IEmailService, EmailService>();

var early = services.BuildServiceProvider();              // a second container
var email = early.GetRequiredService<IEmailService>();
services.AddSingleton(new OrderMonitor(email));

using var provider = services.BuildServiceProvider();     // the real one
provider.GetRequiredService<OrderMonitor>().Alert("from the monitor");
provider.GetRequiredService<IEmailService>().Send("from the application");
```

**What happens.** `BuildServiceProvider` was called twice, so there are **two containers**, each with its own singletons:

```text
  created EmailService #1
  EmailService #1: from the monitor
  created EmailService #2
  EmailService #2: from the application
```

The monitor uses #1, and the rest of the application uses #2. In addition, the first container is never disposed, so its services are never cleaned up.

**How to confirm it.** Search for `BuildServiceProvider` in the start-up code. In ASP.NET Core projects, an analyzer looks for this pattern and warns you while the code is compiled ([ASP0000](https://learn.microsoft.com/en-us/aspnet/core/diagnostics/asp0000)).

**The fix.** Use a factory registration. It receives the provider of the one real container, at a time when it is ready:

```csharp
services.AddSingleton(sp => new OrderMonitor(sp.GetRequiredService<IEmailService>()));
```

**The trade-off.** The start-up check can't look inside the factory. If the class can be built by the container from its constructor alone, a plain `AddSingleton<OrderMonitor>()` is better still.

### Problem 8: two services that need each other

**What you see.** The application doesn't start, or one page always fails:

```text
InvalidOperationException:
A circular dependency was detected for the service of type 'Orders'.
Orders -> Payments -> Orders
```

**What happens.** To create `Orders`, the container needs `Payments`. To create `Payments`, it needs `Orders`. Neither can be first.

**How to confirm it.** The message prints the whole circle. If there is no message and the application simply hangs at the first use, look for factories that ask for each other (chapter 8).

**The fix.** The tempting solution is to inject `IServiceProvider`, or a `Lazy<T>` that you registered yourself, and ask later. The error disappears, but the design problem stays: two classes that can't exist without each other are really one class, or they are missing a third.

Look for what they both need and move it out. Perhaps `Payments` only wants to read the order's total. Then it needs an `IOrderTotals`, not all of `Orders`. Or `Orders` can announce "order placed", and `Payments` reacts, without either one knowing the other.

**The trade-off.** A third class or an event is one more thing to follow when you read the code. With an event, the two steps may also no longer be saved together, so decide whether they must be.

### Problem 9: the slow first customer

**What you see.** After each release, the first requests take seconds. The health check may fail, and new copies are restarted before they are ready.

**The code.** A singleton loads all products in its constructor, which takes two seconds.

**What happens.** A singleton is created when it is first needed, so the first **request** pays for it. And it isn't only one customer. We sent three requests at the same moment, and one more afterwards:

```text
The application has started
Customer 1: 2.1 s
Customer 2: 2.1 s
Customer 3: 2.1 s
Customer 4: 0.0 s
```

While the first thread creates the singleton, the others wait for it.

**How to confirm it.** Compare the first request after a start with the later ones. Search constructors for database calls, file access and `.Result`.

**The fix.** A constructor should store what it receives and do nothing else. Move the slow work into a hosted service that runs before the application accepts requests:

```csharp
public class Catalog
{
    public IReadOnlyList<string> Products { get; private set; } = [];

    public async Task LoadAsync(CancellationToken stop)
    {
        await Task.Delay(2000, stop);                // loads all products
        Products = ["ring", "helmet"];
    }
}

public class CatalogLoader(Catalog catalog) : IHostedService
{
    public Task StartAsync(CancellationToken stop) => catalog.LoadAsync(stop);
    public Task StopAsync(CancellationToken stop) => Task.CompletedTask;
}
```

With this version, our application took two seconds to **start**, and then the first customer waited no measurable time.

**The trade-off.** The start is slower, and if loading fails, the application doesn't start. Often that's what you want. If the data isn't essential, load it in the background and report "not ready" in the health check until it is there.

### Problem 10: every server has its own truth

**What you see.** A customer is limited to five orders a day, but some manage fifteen. It began when the application moved from one server to three.

**The code.** A singleton counts the orders of each customer in a dictionary.

**What happens.** Each server has its own process, its own container and its own singleton. In chapter 7, two processes each knew only their own orders. With three servers, each allows five. When a server restarts, its count starts at zero.

**How to confirm it.** Log the machine name together with the count. Or run two copies on your own machine.

**The fix.** Keep the number where all servers can see it, such as the database or a shared cache like Redis, and let that system do the counting in one step.

**The trade-off.** Every check is now a network call, and you must decide what happens when the cache is down. A singleton is still fine as a **local** copy of data that may be a little old, such as product names.

### From symptom to cause

| What you see | Think of first |
| --- | --- |
| "Cannot consume scoped service ... from singleton" | A captive dependency (1) |
| "Cannot resolve scoped service ... from root provider" | A missing scope at start or in a singleton (3) |
| "A second operation was started on this context instance" | A shared context: a singleton, or parallel work in one request (1, 5) |
| `ObjectDisposedException` | Work after the request (4), or somebody disposed an injected service |
| "Unable to resolve service for type ..." | A missing registration |
| "A circular dependency was detected" | Two classes without a clear border (8) |
| Memory that grows for days | Disposable objects in the root (6), or a singleton that only adds |
| One user sees another user's data | A singleton or a captive object that stores something about a user (1, 2) |
| Works on one server, wrong on three | State in a singleton (10) |
| Slow only after a release | Work in constructors (9) |

## 13. Architecture and design

So far we asked, "How do I use the container correctly?" An architect asks something else: "How do I keep a large system easy to change for ten years?" Dependency injection helps with that, but only if it is used with a clear idea of where the borders are.

### Three terms, one more time

You have met the first two. The third is the important one for design.

| Term | In one sentence | Kind of thing |
| --- | --- | --- |
| Inversion of control | Something outside your class decides, for example the framework | A general idea |
| Dependency injection | Objects receive what they need from outside | A technique |
| Dependency inversion principle | Important code shouldn't depend on technical details. Both should depend on an abstraction. | A design rule |

They are independent of each other. You can use dependency injection everywhere and still break the dependency inversion principle. The next section shows how.

### Who owns the interface?

Our order logic saves orders through an interface called `IOrderStore`. A class called `SqlOrderStore` implements it. In which project does the interface belong?

If it is in the **database** project, the order project must reference the database project. The business rules now depend on the technical details. Everything is injected, and the arrow still points the wrong way.

If it is in the **order** project, next to the code that uses it, the database project must reference the order project. Now the business rules know nothing about SQL Server.

![Moving the interface turns the arrow around](images/di-arrows.svg)

*The same three types in both pictures. Only the place of the interface has changed.*

That is why the principle is called dependency **inversion**: the arrow between the projects is turned around. The practical rule is: **the side that uses an interface should own it.** Then it will also be shaped by its needs. It will say `GetUnpaidOrders`, not `ExecuteQuery`.

### The composition root

Somewhere, all the pieces must be connected. That place is called the **composition root**. In ASP.NET Core, it is `Program.cs` and the registration methods it calls. It is the only place that may know every project and the only place that should know the container.

This gives you a quick test for any codebase. If a business class mentions `IServiceProvider`, or a project references another only to register its classes, knowledge has leaked out of the composition root.

Why does it matter? As long as only one place knows how things are connected, you can change the connections in one place. You can use a different email provider in testing, move a module into its own service, or replace the container, and the business code doesn't notice.

### Modules that register themselves

A **modular monolith** is one application that is divided inside into parts with clear borders, such as orders, billing and shipping. It is released as one, but each part can be understood alone.

If `Program.cs` registers every class of every module, it grows to a thousand lines and must know all the internal details. So let each module bring its own registration method:

```csharp
public static class BillingModule
{
    public static IServiceCollection AddBilling(this IServiceCollection services)
    {
        services.AddScoped<IInvoices, InvoiceService>();      // the public part
        services.AddScoped<TaxCalculator>();                  // internal details
        services.AddScoped<IInvoiceStore, SqlInvoiceStore>();
        return services;
    }
}
```

`Program.cs` then reads like a table of contents: `AddOrders()`, `AddBilling()`, `AddShipping()`. In our example, only `IInvoices` is public. The other classes are `internal`. If each module is a project of its own, the compiler stops other modules from using them. Inside one project, `internal` protects nothing.

```mermaid
flowchart TD
    P["Program.cs<br/>composition root"]
    subgraph O["Orders module"]
        O1["OrderService"]
    end
    subgraph B["Billing module"]
        B1["IInvoices (public)"]
        B2["InvoiceService, TaxCalculator,<br/>SqlInvoiceStore (internal)"]
    end
    P -- "AddOrders()" --> O
    P -- "AddBilling()" --> B
    O1 -- "may use" --> B1
    B2 -- "implements" --> B1
```

*Only the composition root knows both modules. Orders knows one interface of billing and nothing else.*

There is a limit you should know. The built-in container has **one common list**. If a developer in orders makes an internal class public and injects it elsewhere, the container won't object. The borders are kept by the compiler, by project references and by automated tests, not by the container.

If billing ever becomes a separate service, you know exactly what must be replaced: whatever stands behind `IInvoices`. But don't assume that this makes the move easy. A call inside one process is fast and either works or fails. A call over a network can be slow, or fail halfway. And two services can no longer simply save their data together in one transaction, so decide which one owns it.

### When is an interface worth it?

"Every class needs an interface" is a rule that many teams follow without asking why. An interface has a cost: one more file, one more step when you read the code, and one more thing to change. It should bring something in return.

It usually does when:

- it stands at a **border**: the database, another company's service, the clock, another module,
- there really are **several implementations**, or soon will be, or
- the real one is too **slow or unpredictable** for a test.

It usually doesn't when a class only calculates something. `TaxCalculator` takes numbers and returns a number. Register the class itself, or create it with `new`, and test it directly. If a second version ever appears, your tools can extract an interface in a minute.

Watch for one more sign: an interface with a single implementation that has exactly the same methods, and tests that only check that A called B. Those tests break with each change and find few real bugs.

### Testing at two levels

**Tests of single classes** don't need a container. Create the object, hand over what it needs, and check the result. If that is hard because the constructor asks for nine things, the class is telling you that it does too much.

**Tests of the whole application** should use the real container with the real registrations, and replace only what is outside, such as the payment provider. In ASP.NET Core, `WebApplicationFactory` does that. For every endpoint that they call, these tests find what the start-up checks can't: missing registrations, and mistakes inside factories.

In this shop, `/orders/{id}` charges a card. A test must not do that, so it replaces only the payment service:

```csharp
public class ShopTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.WithWebHostBuilder(web =>
        web.ConfigureTestServices(services =>
            services.AddScoped<IPayments, FakePayments>())).CreateClient();

    [Fact]
    public async Task An_order_can_be_paid()
    {
        var response = await _client.PostAsync("/orders/1001", null);
        response.EnsureSuccessStatusCode();
        Assert.Equal("paid 1001", await response.Content.ReadAsStringAsync());
    }

    // the second test follows below
}
```

A second test in the same class only asks whether a page answers. Somebody forgot to register what `/refunds` needs. Its parameter is marked with `[FromServices]`, so the application starts in spite of it (chapter 8):

```csharp
[Fact]
public async Task The_refund_page_answers()
    => (await _client.GetAsync("/refunds")).EnsureSuccessStatusCode();
```

`FakePayments` answers "paid 1001" and calls nobody. `ConfigureTestServices` runs after the registrations of the application, so our fake is the last one registered for `IPayments`, and the last one wins. Everything else is real. We ran both tests:

```text
Failed ShopTests.The_refund_page_answers
  Response status code does not indicate success: 500 (Internal Server Error).
Failed: 1, Passed: 1
```

The order passed, although no card company was called. The second test found the missing registration before a customer did. Microsoft describes the method under [integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests).

You need both. The first kind shows that the logic is right. The second shows that the application is connected correctly.

### Is the built-in container enough?

For most applications, yes. It is fast and well known, and Microsoft [recommends it](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines#default-service-container-replacement) unless you need a feature that it doesn't have. These are missing:

- child containers with their own registrations,
- registering all classes that match a naming rule,
- easy decorators, where one class wraps another to add caching or logging,
- injection through properties,
- lifetimes of your own.

Autofac, Simple Injector, DryIoc and others offer some or all of these. Before you add one, ask three questions. *Which* feature do we need? How do we solve it today, and what does that cost us? Who will maintain the knowledge in five years?

"We register 60 decorators by hand and get the order wrong" can be a good reason. "We have always used it" isn't one. If you do change, keep the container inside the composition root. Then the decision can be reversed.

### Several client companies in one system

Many business systems serve hundreds of client companies from one application. Each is called a **tenant**. Here, the ideas of this guide become a security question.

A common design has three parts. An early middleware finds out which tenant the signed-in user belongs to and stores it in a **scoped** `CurrentTenant`. The database context, also scoped, reads it and filters every query. Every **singleton**, above all the cache, includes the tenant in its key.

A captive dependency in such a system doesn't only give wrong results. It can show one company the data of another. So here I would require validation in every environment, a test that runs two tenants in parallel, and a review of each new singleton.

**Take care with context pooling.** To save work, `AddDbContextPool` keeps used contexts and gives them to later requests. A context is then no longer new in each scope. Entity Framework Core resets its own state, but not yours. We set a tenant on a pooled context in one scope, and the next scope received the same object with the same tenant. A pooled context that takes `CurrentTenant` in its constructor is no better: with validation off, two scopes shared one tenant object from the root. With both checks on, the application still started, and the error came only with the first request. With pooling, the tenant must be set each time a context is handed out. Microsoft [shows how](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics#managing-state-in-pooled-contexts).

**What about work outside a request?** A worker creates its own scope, and a new scope has a new, empty `CurrentTenant`. No middleware runs there to fill it. `IHttpContextAccessor`, which gives other code access to the current request, doesn't help either, because there is no request. So the tenant must travel **in the message**, and the worker sets it before it resolves anything else:

```csharp
await using var scope = scopes.CreateAsyncScope();
scope.ServiceProvider.GetRequiredService<CurrentTenant>().Set(message.Tenant);
scope.ServiceProvider.GetRequiredService<InvoiceQuery>().Describe(message.Id);
```

And if somebody forgets? Then the query must fail. An empty tenant must never mean "all tenants":

```csharp
public class CurrentTenant
{
    private string? _name;
    public string Name
        => _name ?? throw new InvalidOperationException("No tenant is set");
    public void Set(string name) => _name = name;
}
```

We ran it with two messages, and then once without setting the tenant:

```text
invoice 1 for Acme
invoice 2 for Birla
InvalidOperationException: No tenant is set
```

With many workers, put this into one shared class that opens the scope and sets the tenant. Then no team can forget it.

### Bringing it into an old application

A static class, `PriceList`, opens its own database connection, and 300 places call it. You can't change them all in one release, so go step by step:

1. **Write a normal class** with a constructor that takes what it needs, and test it.
2. **Keep the static method as a thin layer** that only calls the new class. The callers don't notice.
3. **Move the callers one by one** to the constructor, when a team works on that code anyway.
4. **Delete the static method** when the last caller has moved.

The time in between has a price: there are two ways to do the same thing, and the thin layer is usually a service locator. So agree on an end date and an owner. And if the static class has changing fields, a singleton has the same threading problems.

**Turning validation on** in running services needs a plan, too. One with a hidden mistake will no longer start. Run the check in the build first, repair what it finds, then switch it on service by service.

### Rules that survive a busy week

A rule in a document is soon forgotten. Put it where it works by itself:

1. **Validation on in every environment,** in a shared package that all services use.
2. **A test in the build** that starts the application and calls each important endpoint once.
3. **A test for the arrows** that fails when the order project references the database project.
4. **One question in each code review** for a new singleton: "What does it hold, and who shares it?"

**The shared package has a price.** Somebody must own it, answer questions and release new versions, and some services will always be one version behind. A team that can't start with validation on needs an exception, with a reason, an owner and an end date. And measure whether it helps: how many services run with validation on, and how many incidents came from a wrong lifetime this year and last year?

Leave the rest to the teams. An architect who decides about each interface slows everybody down.

### Check your understanding

**Check yourself 28.** The database project contains the interface `ISqlExecutor` with the method `ExecuteQuery(string sql)`. The order project references it and receives it through a constructor. Is the dependency inverted?

**Check yourself 29.** Orders keeps using internal classes of billing. A team suggests another container, with a child container for each module. What would you try first? ([Answers](#15-answers))

## 14. Preparing for the interview

### What to study, and how deeply

This table sorts the topics in two ways. **Depth** says how well you should understand a topic: **L1** is enough to look it up, **L2** means you can explain and use it, and **L3** means you can explain what happens inside and find errors. **Priority** says how likely it is to matter in an interview: **P1** is critical, **P2** is important, and **P3** is a bonus.

| Topic | Chapter | Depth | Priority |
| --- | --- | --- | --- |
| Why dependency injection exists | [1](#1-why-dependency-injection-exists), [2](#2-from-new-to-constructor-injection) | L2 | P1 |
| Resolution, construction and reuse | [4](#4-six-words-from-registration-to-disposal), [5](#5-resolution-when-do-you-get-a-new-object) | L3 | P1 |
| Scopes, and who creates them | [6](#6-scopes-one-set-of-objects-for-each-request) | L3 | P1 |
| The three lifetimes | [7](#7-lifetimes-transient-scoped-and-singleton) | L3 | P1 |
| Captive dependencies and validation | [8](#8-captive-dependencies-kept-for-too-long) | L3 | P1 |
| Background work and scopes | [10](#10-factories-keyed-services-options-and-more), [12](#12-ten-problems-from-production) | L3 | P1 |
| Disposal and ownership | [11](#11-disposal-who-cleans-up) | L3 | P1 |
| Thread safety of singletons | [7](#7-lifetimes-transient-scoped-and-singleton), [12](#12-ten-problems-from-production) | L3 | P1 |
| Dependency inversion and interface ownership | [13](#13-architecture-and-design) | L3 | P1 |
| Composition root and modules | [13](#13-architecture-and-design) | L2 | P2 |
| Options, HTTP clients, middleware | [10](#10-factories-keyed-services-options-and-more) | L2 | P2 |
| Collections, `TryAdd`, decorators, keyed services | [10](#10-factories-keyed-services-options-and-more) | L2 | P2 |
| How the container works inside | [9](#9-inside-the-container-how-objects-are-built) | L2 | P2 |
| Service locator, and when it is acceptable | [10](#10-factories-keyed-services-options-and-more) | L2 | P2 |
| Open generics, `ActivatorUtilities` | [10](#10-factories-keyed-services-options-and-more) | L1 | P3 |
| Other containers | [13](#13-architecture-and-design) | L1 | P3 |

If you have one evening, read chapters 5, 6 and 8, and do their experiments. Those three make the biggest difference. On the day itself, read chapter 16.

### What interviewers are really testing

The same question is asked at every level. The difference is in what they hope to hear.

**Lifetimes.** They want to know whether you can predict what code does, or only repeat definitions.

| Answer | What it shows |
| --- | --- |
| Basic | Defines the three lifetimes correctly |
| Senior | Explains that lifetime is decided at resolution, that "scoped" means per scope, and what happens when a singleton holds a shorter-lived service |
| Staff or principal | Adds what changes with several processes, how the team prevents mistakes automatically, and when shared state shouldn't be in memory at all |

**Captive dependencies.** They want to know whether you have met this bug, or only read about it.

| Answer | What it shows |
| --- | --- |
| Basic | "A singleton can't use a scoped service" |
| Senior | Explains why, how it looks in production, how to find it, and what validation misses. Knows that a captured transient isn't always wrong. |
| Staff or principal | Treats it as a risk for the business, such as leaking one client's data to another, and describes the checks they would put in place for all teams |

**Disposal.** They want to know whether you think about who owns a resource.

| Answer | What it shows |
| --- | --- |
| Basic | "The container disposes services" |
| Senior | Knows what it doesn't dispose, why disposable transients in the root leak, and why you never dispose an injected service |
| Staff or principal | Connects it to what production runs out of, connections and memory, and makes ownership visible where two teams or a library and its users meet |

**Design.** They want to know whether you use rules or understand reasons.

| Answer | What it shows |
| --- | --- |
| Basic | "Dependency injection gives loose coupling and testability" |
| Senior | Separates dependency injection from dependency inversion and says where interfaces help and where they don't |
| Staff or principal | Talks about module borders, who owns them, what it costs to keep them, and how to improve an old system step by step |

### Say it in one minute

You may use all of this every day, and still find it hard to explain. So practise it. Read only the heading, say your own version aloud, and then compare. Cover the right side of each table, too. Don't learn these by heart. They show how much fits into a minute.

#### Dependency injection, and why we use it

A class shouldn't create the things it needs. If it does, it also decides which implementation to use and how long it lives, and a test can't replace it. With dependency injection, the class asks for what it needs in its constructor, and someone else provides it. This form is called constructor injection. In .NET, the one who provides it is usually the container. I register the services once at start, and the container builds the objects. The gain is that I can change and test each part separately. The price is that I can't see in one place what is behind an interface, and a mistake in a registration shows up at run time and not in the compiler.

| They ask next | Your answer needs |
| --- | --- |
| Can you do it without a container? | Yes. Calling `new` in one central place and passing objects to constructors is dependency injection, too. |
| The code compiles. Can a dependency still be missing? | Yes. The compiler checks only calls in your own code. The container calls the constructor at run time, so a missing registration shows when the object is resolved, or at start with `ValidateOnBuild`. |
| Is it the same as inversion of control? | No. That's the general idea that something outside decides. Dependency injection is one way to do it. |
| Does every class need an interface? | No. At a border, for several implementations, or if the real one is too slow or unpredictable for a test |

#### The three lifetimes

A lifetime answers one question: when somebody asks the container, do they get a new object or an existing one? Transient means a new object for every resolution. Scoped means one object for each scope, and in a web request that's usually the request. Singleton means one object for each container, so normally one for each process. The decision is made when the service is resolved, and not when I call a method. I choose by asking who the state belongs to. If it belongs to one piece of work, such as a database context, it's scoped. If everybody shares it, it's a singleton, and it must be safe for many threads. If there is no state, transient is a safe choice. The mistake to avoid is a singleton that holds something scoped, because then all requests share it.

| They ask next | Your answer needs |
| --- | --- |
| Two classes in one request inject the same transient. How many objects? | Two, because each constructor parameter is its own resolution |
| Why not make everything a singleton? | It must be thread-safe, and it can't safely hold a scoped service, such as a database context. |
| You have three servers. How many singletons? | Three. Shared data belongs in a database or a shared cache. |

#### What a scope is

A scope is a boundary around one piece of work. It does two things. It remembers the scoped objects it has created, so everybody inside gets the same one. And it remembers what it must dispose at the end. ASP.NET Core opens a scope for each request and closes it afterwards. But the container knows nothing about HTTP. In a background service, nobody creates a scope for me, so I create one for each round of work. If I resolve a scoped service from the root provider, it lives until the application stops. In Development, scope validation reports that mistake by default.

| They ask next | Your answer needs |
| --- | --- |
| An endpoint answers, and sends the email in `Task.Run`. What can go wrong? | The scope is closed and its services are disposed. Nobody sees the error, and a restart loses the work. A stored message survives, but may be handled twice. |
| Can an inner scope see the scoped objects of the outer one? | No. Scopes don't nest. They share only the singletons. |
| Two services share the scoped `DbContext`. Are their changes one transaction? | Only if one `SaveChanges` saves both, or if you open a transaction around several saves. |
| Why create the scope inside the worker's loop? | One scope outside it would keep one database context open for as long as the worker runs. |
| When is "scoped" not "per request"? | In SignalR, for each call to a hub method. In Blazor on the server, for each open browser tab, perhaps for hours |

#### Captive dependencies

A captive dependency is a short-lived service that is held by a longer-lived one. The typical case is a singleton with a database context in its constructor. The singleton is built once, so its context is resolved once, from the root provider. From then on, all requests share one context that isn't thread-safe. Under load, that gives errors or wrong data. If the shared object also keeps something about one customer, another one may see it. .NET finds many of these cases if I turn on scope validation and validation on build. They're on by default only in Development, so I turn them on everywhere. The fix is to make the holder scoped, or to open a scope for each operation. The price of the second is that the constructor no longer shows the dependency.

| They ask next | Your answer needs |
| --- | --- |
| Is a transient in a singleton always wrong? | No. It becomes a singleton in practice. It's fine if it would be safe as one. |
| Validation is on. What does it still miss? | The inside of a factory at start, an open generic that no registered class names in its constructor, what controllers and endpoints ask for, and a transient inside a singleton |
| How do you prevent it in fifteen teams? | Validation in a shared package, a test that calls each endpoint, and one review question for each new singleton: what does it hold, and who shares it? |

#### Who disposes what

The rule is that whoever creates an object disposes it. The container disposes what it has created: transient and scoped objects at the end of their scope, and singletons when the application stops. It works backwards, so the object created last goes first. If I create an object myself and register that instance, the container doesn't dispose it. And I never dispose a service that was injected, because others may still use it. The trap is a disposable transient that is resolved from the root. The container keeps it until the application stops, so memory grows for days. The garbage collector can't help, because the container still refers to those objects.

| They ask next | Your answer needs |
| --- | --- |
| How do you find that leak? | Compare two memory snapshots, and ask what holds the type that has grown. |
| You need a database context for a shorter time. | Inject `IDbContextFactory`, create one, and dispose it yourself. |
| Why `CreateAsyncScope`? | A service with only `DisposeAsync` causes an error when a normal scope closes. |

#### Singletons and threads

The container makes sure that a singleton is created only once, even if two threads ask at the same moment. It doesn't protect what happens inside my class. Many requests run its code at once. Even adding one to a counter is three steps, so updates can get lost. My first choice is a singleton without changing data. If it needs some, I use an atomic operation such as `Interlocked`, a concurrent collection, or I build a new list and replace the old one in one step. A test that passes doesn't prove that the class is safe. And with several servers, each has its own copy, so a lock in memory doesn't protect anything that they share.

| They ask next | Your answer needs |
| --- | --- |
| Would scoped fix a wrong counter? | No. Each request would count for itself, and the total would be gone. |
| Are scoped services always safe? | No. Parallel tasks in one request share them, and a `DbContext` doesn't allow that. |
| What is the price of a lock? | Requests wait for each other, and a `lock` can't be held across an `await`. |

#### Dependency injection and dependency inversion

They sound alike, but they answer different questions. Dependency injection is a technique: an object receives what it needs from outside. Dependency inversion is a design rule: business code shouldn't depend on technical details, and both should depend on an abstraction. I can inject everything and still break the rule. For example, if the repository interface is in the database project, my business project must reference the database project. If the interface belongs to the business code that uses it, the arrow between the projects turns around. So the question that I ask in a design review is who owns the interface. The place that connects everything is the composition root, in ASP.NET Core `Program.cs`.

| They ask next | Your answer needs |
| --- | --- |
| When is the extra interface not worth it? | When a class only calculates something. An interface costs a file, a step for the reader and one more thing to change. |
| How do you stop the arrow from turning back next year? | A test in the build that fails when the business project references the database project |
| Does the container keep module borders? | No. It has one common list. The compiler, project references and tests keep them. |

### Questions to practise

Say your answer aloud, with the reason. Then look at [what a good answer contains](#points-for-the-practice-questions).

1. A transient service is injected into a controller that has five actions. How many instances are created during one request?
2. What exactly is a scope? Who creates it in a web request, in a background service and in a unit test?
3. You register a class as scoped, but the same instance is used in every request. Give two different reasons.
4. When is it fine for a singleton to hold a transient service? How do you decide?
5. Validation is on, and the captive dependency still reached production. How?
6. Why is an object created with `AddSingleton(new Something())` treated differently from `AddSingleton<Something>()`?
7. The container is thread-safe. What does that promise you, and what doesn't it?
8. How would you explain the difference between dependency injection and dependency inversion to a new colleague?
9. When would you accept `IServiceProvider` in a constructor?
10. How would you introduce dependency injection into a ten-year-old application full of static classes?

### Scenarios for a longer conversation

Take five to ten minutes for each, and ask questions first. Then compare with [the points](#points-for-the-scenarios).

1. **The Monday incident.** On Friday, a release added a cache. On Monday morning, two customers report seeing each other's order history. What do you do first, and how do you find the cause?
2. **The worker that slows down.** A background service handles messages. It is fast after a restart, slower after a day, and very slow after a week. The database looks healthy. What do you suspect, and how would you prove it?
3. **The platform question.** You are responsible for the standards of fifteen teams. One wants a different container, another wants to forbid interfaces, and a third has had two incidents with singletons. What do you standardise, and what do you leave open?
4. **The split.** Billing must become a separate service within six months. Today it is a module, and other modules inject its classes. Describe your steps and the risks.

### From your own work

Your own stories are worth more than any answer in this book. Write down a few words for each, and then tell it in two minutes: the situation, your decision, the reason, the result with a number if you have one, and what you would do differently today. Then name the term from this guide that it shows.

- A service lived longer than somebody expected. How did you notice it?
- Memory grew, or connections ran out. What was holding them?
- Something worked on one server and failed on several.
- You removed an interface or a layer, or decided against one. What did it make simpler?
- You untangled an old class that created everything itself. Where did you start?

### You are ready when you can

- Explain each of the seven topics above in one minute.
- Predict the number of objects for any mix of lifetimes by counting resolutions.
- Draw two requests with their scopes, and show where a singleton gets its dependencies.
- Name a captive dependency that is harmless, one that isn't, and one that validation misses.
- Say who disposes a transient, a scoped, a singleton and an object you created.
- Tell one true story about a lifetime bug. If you have none, run experiment 9 yourself first.

## 15. Answers

Compare not only the result, but also your reason. The points for the interview questions are at the end.

### Chapter 3

1. **It's right where your own code calls the constructor,** for example in a test that writes `new OrderService(...)`. The compiler checks that call. **It's wrong for everything that the container builds.** There, a missing registration is found when the object is resolved. If that happens only on a page that nobody tests, the mistake reaches production. Chapter 8 shows how to find most of these mistakes at the start.
2. **Creating and sharing are solved.** The caller builds the email service with everything it needs, and can give the same one to several classes. **Replacing is not.** The constructor accepts only `EmailService`, so another provider or a test needs an edit, or a class that inherits from it.

### Chapter 5

3. **One.** The loop calls a method on the object in the field. Nothing is resolved.
4. **Two.** One for `OrderService` and one for `ReminderService`. Each constructor parameter is its own resolution.
5. **One email service**, shared by both. Still **one order service and one refund service**, because each was resolved once.
6. **100.** The difference isn't the loop, but what is inside it. `Send` uses an object. `GetRequiredService` is a resolution, and each one creates a new transient object.
7. **One.** `OrderService` is constructed once, so its constructor parameter is resolved once. The second and third resolution reuse the finished object. Chapter 8 is about what follows from this.

### Chapter 6

8. **Two `Checkout` objects**, because transient means a new one for each resolution. **One `OrderDb`**, because the scope reuses it.
9. **No.** They are two requests, so they have two scopes. The container knows nothing about users or browser tabs.
10. **No.** Scopes don't look into each other or into the root for scoped services. They share only singletons.
11. **There is one `OrderDb` for all 50,000 orders,** because the scope reuses it. A real context would remember more and more rows, and one failed order could disturb the next. Open a scope for each order. If that's too slow, open one for each group of orders that may succeed or fail together.
12. **Not simply.** Two scopes mean two `OrderDb` objects, normally each with its own connection. The log entry can be saved while the order fails. Sometimes that's what you want, for example for a log of failed attempts. If not, both must use the context of the request, **and** be saved by one `SaveChanges` or inside one transaction. Sharing the context alone isn't enough.

### Chapter 7

13. **No.** Each request would have its own counter, starting at zero. The error would disappear, and so would the total. A shared count needs shared state that is protected, or a database.
14. **No.** The two objects are different, but the scope gave both the same context. Two operations then run on it at the same time, and Entity Framework Core doesn't support that. Await one after the other, or give each its own context from a factory.
15. **All requests share the field.** One customer's currency overwrites another's. Scoped would hide the error, but the class would still depend on who sets the field first. Pass the currency to the method as a parameter. Then the class has no state, and any lifetime is safe.

### Chapter 8

16. **As long as the scoped object that holds it**, which is usually until the end of the scope. That is normally fine.
17. Because the singleton never had it. It received its own from the root provider. The connection of request 1 belongs to the scope of request 1.
18. **No, only the message is gone.** The singleton is still built once, so it still receives one `OrderDb` and keeps it. All requests share it as before. And it's worse now, because no check reports the transient object itself. With a real context, even the message stays: `AddDbContext` keeps the **options** of the context scoped unless you change that too, and validation finds them below the singleton. We tried both.
19. **The cache has a user that nobody filled.** The factory runs once, with the root provider, so the cache keeps a `CurrentUser` that belongs to no request. Depending on the code, everybody is treated as a guest, or a null error appears. If the cache ever writes to that object, all customers share what it wrote. With `ValidateScopes`, the factory fails with "Cannot resolve scoped service from root provider". That happens at the first use, not at start, because no check looks inside a factory.

### Chapter 9

20. **The constructors.** The first call makes the plan, but it also creates every singleton that is needed, and their constructors may load data or open connections. Measure those first. Making a plan is a small part of 900 milliseconds. The first database connection and just-in-time compilation also belong to a first call.
21. **It throws an `ObjectDisposedException`.** The service received the provider of its own scope, and that scope is closed. While requests overlap, it's worse: other code may get objects from a stranger's request.

### Chapter 10

22. **The same message appears twice,** because `OrderChecker` receives all registrations, and there are two. `TryAddEnumerable` ignores the second one, because the interface and the class are the same.
23. **Both use the same `CurrentCustomer`.** The middleware is built once, from the root provider, and keeps that object. The second request overwrites the first one's name. The endpoint has another problem: it gets the scoped object of its own request, which nobody has filled. In Development, scope validation stops this at start.

### Chapter 11

24. Because objects are disposed in the reverse order of creation. The database context was created first, so it is disposed after the order service.
25. **No.** The container keeps only disposable transients. A simple object that nobody refers to is garbage, and a later collection frees it.
26. **It gets a printer that is already disposed.** We tried it. The container treats whatever a factory returns as its own, so the first scope disposed it. `AddSingleton(printer)` says what you mean: one object, and it's yours.
27. **It was never disposed.** The scope works backwards, so the context would have been last, and .NET 10 stops at the first exception. Often nobody notices, because Entity Framework Core normally gives the connection back after each query. But an open transaction keeps its connection, and now nobody closes it. .NET 11 goes on with the others.

### Chapter 13

28. **No.** The arrow still goes from the orders to the database, because that's where the interface is. Its method also speaks the language of the database. An `IOrderStore` with `GetUnpaidOrders`, owned by the order project, turns the arrow around.
29. **Put billing into its own project, make its classes `internal`, and offer one public interface.** Then the compiler keeps the border, and a test in the build checks the project references. The container isn't the cause: a constructor can only name a class that it can see. Ask what the child container adds after that, and who will maintain it.

### Points for the practice questions

These are points, not finished answers. If you've said most of them with a reason, your answer was good.

| Question | A good answer contains | Read again |
| --- | --- | --- |
| 1. Five actions | One, if only the controller asks for it. The constructor runs once for each request, and one request calls one action. Every other consumer gets its own. | [5](#5-resolution-when-do-you-get-a-new-object), [7](#7-lifetimes-transient-scoped-and-singleton) |
| 2. A scope | A boundary that remembers scoped objects and what to dispose. ASP.NET Core creates it for a request. In a worker, or in a test that uses the container, you do. | [6](#6-scopes-one-set-of-objects-for-each-request) |
| 3. Scoped, but shared | A singleton holds it, or it was resolved from the root. Validation reports both, but it's off by default outside Development. | [6](#6-scopes-one-set-of-objects-for-each-request), [8](#8-captive-dependencies-kept-for-too-long) |
| 4. A transient in a singleton | Fine if it would be safe as a singleton: no changing data, and nothing that expires. Ask what it holds. | [8](#8-captive-dependencies-kept-for-too-long) |
| 5. Validation missed it | A transient with changing data in a singleton is never reported: log an instance number, and review what each singleton holds. Factories aren't checked at start, and neither are the needs of controllers and endpoints: test each endpoint. Also check that validation was really on in production. | [8](#8-captive-dependencies-kept-for-too-long), [12](#12-ten-problems-from-production), [13](#13-architecture-and-design) |
| 6. Two registrations | You created the first object, so you dispose it. The container creates the second one and disposes it. | [11](#11-disposal-who-cleans-up) |
| 7. "Thread-safe" | Many threads may ask at once, and a singleton is still created only once. It doesn't protect the data inside your class. | [7](#7-lifetimes-transient-scoped-and-singleton), [9](#9-inside-the-container-how-objects-are-built) |
| 8. Injection and inversion | A technique against a design rule. The side that uses an interface should own it. Give an example with two projects. | [13](#13-architecture-and-design) |
| 9. `IServiceProvider` | To create scopes, in factories and in frameworks. `IServiceScopeFactory` says it more clearly. Never to hide what business code needs. | [10](#10-factories-keyed-services-options-and-more) |
| 10. An old application | Start at one border that hurts, such as the database or the clock. Write a normal class, keep the static method as a thin layer that calls it, and move the callers one by one. Set an end date. Look for changing data before a static class becomes a singleton. | [2](#2-from-new-to-constructor-injection), [7](#7-lifetimes-transient-scoped-and-singleton), [13](#13-architecture-and-design) |

### Points for the scenarios

| Scenario | A good answer contains | Read again |
| --- | --- | --- |
| 1. The Monday incident | Stop the damage first: turn off or roll back the cache, and report the data leak. Compare with Friday's release. Three suspects, each with its own proof. A cache key without the customer: read the code that builds the key. It needs only two customers, one after the other. Customer data stored in a singleton: log an instance number, and look for fields that change. A captive scoped service: turn on both checks. They can't find a wrong key. A quiet weekend with few customers can hide all three. Prevent it with validation, and with a test that runs two customers in parallel. | [8](#8-captive-dependencies-kept-for-too-long), [12](#12-ten-problems-from-production), [13](#13-architecture-and-design) |
| 2. The slow worker | Suspect one scope for the whole life of the worker. Its context remembers every row it has loaded, so each round has more to look through. Or disposable objects are kept in the root. Compare two memory snapshots. Create one scope for each message. | [10](#10-factories-keyed-services-options-and-more), [11](#11-disposal-who-cleans-up), [12](#12-ten-problems-from-production) |
| 3. The platform question | Standardise what prevents incidents: validation everywhere, a start-up test, and one review question for each singleton. Name the owner of the shared package, how a team gets an exception, and what you measure. Switch validation on in the build first, then service by service. Leave interfaces to the teams. Ask which feature the other container is needed for, and what its absence costs. | [13](#13-architecture-and-design) |
| 4. The split | First let the others use only a public interface, and make the classes internal in a project of their own. Then separate the data and decide who owns it. Only then replace what stands behind the interface, with a way back. A network call can be slow or fail halfway, and the two sides can't simply share one transaction any more. Advise against it if the module's borders aren't clear yet. | [12](#12-ten-problems-from-production), [13](#13-architecture-and-design) |

## 16. Brush up

Read this chapter when you know the guide and need it back in about 15 minutes. If an item doesn't come back to you quickly, follow its link, or read its chapter again.

### The idea

**Dependency injection** ([chapter 1](#1-why-dependency-injection-exists) and [chapter 2](#2-from-new-to-constructor-injection)). A class asks for what it needs in its constructor, and doesn't create it. So somebody else decides which implementation it gets and how long it lives. **Remember:** it works without a container, too. The container only does the building for you.

**The container** ([chapter 3](#what-happens-when-you-ask)). You register at start what exists and how it's made. When a service is needed, the container reads the constructor and builds everything that is missing. In ASP.NET Core, the framework asks it for you. **Remember:** a missing registration isn't a compiler error. It appears when the object is resolved, or at start with validation.

**Resolution and construction** ([chapter 4](#4-six-words-from-registration-to-disposal) and [chapter 5](#5-resolution-when-do-you-get-a-new-object)). Resolving means asking. Constructing means that a new object is made. The lifetime decides whether the first leads to the second. **Remember:** each constructor parameter is one resolution. Calling a method on an injected object resolves nothing.

### Lifetimes

**Choosing a lifetime** ([chapter 7](#choosing-a-lifetime)). Ask who the state belongs to. To one piece of work: scoped. To everybody: singleton. To nobody: transient. **Remember:** if you're unsure in a web application, start with scoped.

**Scopes** ([chapter 6](#what-a-scope-really-is)). A scope keeps the scoped objects of one piece of work, and disposes them at the end. A web request gets one automatically. A background service doesn't. **Remember:** "scoped" means per scope, not per request. In Blazor, that can be hours. A shared context isn't a transaction. One `SaveChanges` is.

**The root provider** ([chapter 6](#the-root-provider)). It's closed only when the application stops. A scoped service that is resolved from it behaves like a singleton. **Remember:** `app.Services` is the root provider. Create a scope for work at start-up.

**Captive dependencies** ([chapter 8](#8-captive-dependencies-kept-for-too-long)). An object lives at least as long as its holder. If a singleton takes a database context, all requests share that one context. **Remember:** a transient in a singleton is fine only if it would be safe as a singleton. No check reports the transient itself.

**Validation** (chapter 8: [what it finds](#let-the-container-find-it) and [what it misses](#what-the-checks-cant-see)). `ValidateScopes` finds scoped services in singletons or from the root. `ValidateOnBuild` finds missing registrations at start. In ASP.NET Core, both are on by default only in Development, so turn them on everywhere. **Remember:** at start, they miss the inside of a factory, what controllers and endpoints ask for, and open generics that no registered class names.

**Threads and processes** (chapter 7: [threads](#experiment-7-many-threads-one-singleton) and [processes](#one-singleton-for-each-process)). The container creates a singleton once. It doesn't protect the data inside. Avoid changing data, or use `Interlocked` or a concurrent collection. **Remember:** three servers have three singletons.

### Everyday use

**Several implementations** ([chapter 10](#several-implementations-of-one-interface)). Ask for `IEnumerable<T>` to get them all, in the order of registration. Ask for one, and you get the last. Keyed services give a fixed choice a name. **Remember:** if one class is registered for two interfaces, one scope holds two objects, unless both registrations point to the same one.

**Settings** ([chapter 10](#settings-the-options-pattern)). `IOptions<T>` for settings that don't change, `IOptionsSnapshot<T>` for each request, and `IOptionsMonitor<T>` for a singleton that needs current values. **Remember:** `ValidateOnStart` stops a wrong setting before the first customer meets it.

**HTTP clients** ([chapter 10](#calling-other-services-over-http)). `IHttpClientFactory` shares the connections and renews them. A typed client is transient. **Remember:** a singleton that holds one never gets the renewal.

**Middleware and background work** (chapter 10: [middleware](#middleware) and [background work](#background-work)). Middleware is normally built once, so take scoped services in `InvokeAsync`. A background service creates one scope for each round. **Remember:** work that outlives its request can't use that request's scoped services. The scope has already disposed them.

### Cleaning up

**Who disposes** ([chapter 11](#one-rule)). Whoever created the object. The container disposes what it built, in reverse order. **Remember:** never dispose an injected service. And an instance that you created and registered yourself stays yours.

**The quiet leak** ([chapter 11](#experiment-11-the-leak-you-cant-see) and [problem 6](#problem-6-memory-that-only-grows)). A disposable transient from the root is kept until the application stops. A singleton that asks its `IServiceProvider` for one does exactly that. **Remember:** use one scope for each piece of work, or a factory and `using`.

### Start-up and design

**Mistakes at start** (chapter 12: [problem 7](#problem-7-a-second-container-by-accident), [problem 8](#problem-8-two-services-that-need-each-other) and [problem 9](#problem-9-the-slow-first-customer)). Two classes that need each other can't be built: look for the third class that's missing. `BuildServiceProvider` in your own start-up code creates a second container with its own singletons. **Remember:** a constructor only stores what it receives. Slow work belongs in a hosted service.

**Dependency inversion** ([chapter 13](#who-owns-the-interface)). Business code shouldn't depend on technical details. The side that uses an interface should own it, and then the arrow between the projects turns around. **Remember:** you can inject everything and still break this rule.

**The composition root** ([chapter 13](#the-composition-root)). One place connects everything: `Program.cs` and the registration methods it calls. Each module brings its own method. **Remember:** the container doesn't keep the borders between modules. The compiler, project references and tests do.

**When not to** ([chapter 13](#when-is-an-interface-worth-it) and, for the provider, [chapter 10](#asking-for-the-provider-yourself)). An interface is worth it at a border, for several implementations, or for something slow in a test. Not for a class that only calculates. **Remember:** `IServiceProvider` in business code hides what the class needs.

### Lifetimes on one page

The full comparison is in [chapter 7](#side-by-side).

| | Transient | Scoped | Singleton |
| --- | --- | --- | --- |
| New object | Each resolution | First resolution in each scope | First resolution in the container |
| Disposed | With its scope | With its scope | When the application stops |
| Many threads | If the consumer is shared | If you work in parallel | Always |
| Holds a transient? | Yes | Yes | Only if it is safe to share |
| Holds a scoped? | Yes, inside a scope | Yes | **No** |
| Holds a singleton? | Yes | Yes | Yes |
| Good for | Helpers without data | Database context | Caches, settings |

### Quick scenarios

Cover the middle column, and answer first.

| What happens if ... | Result | Chapter |
| --- | --- | --- |
| two classes in one request inject the same transient service? | Two objects. Each constructor parameter is its own resolution. | [5](#experiment-2-two-classes-one-registration) |
| a singleton takes a database context in its constructor? | All requests share one context that isn't thread-safe. Under load, you get errors or wrong data. | [8](#experiment-9-a-singleton-holds-a-scoped-service) |
| two parallel tasks in one request use the same scoped database context? | Entity Framework Core doesn't support that. Await one after the other, or give each task its own context. | [7](#scoped) |
| an endpoint answers, and `Task.Run` goes on with its scoped services? | The scope is closed, so they are already disposed. | [12](#problem-4-work-that-outlives-its-request) |
| a worker creates one scope outside its loop? | One database context stays open for as long as the worker runs. Create the scope inside the loop. | [10](#background-work) |
| three servers use a lock or a counter in a singleton? | Three locks and three counters. Shared data belongs outside the process. | [7](#one-singleton-for-each-process) |

### The exact terms for the interview

| Term | Say it like this |
| --- | --- |
| Dependency injection | An object receives what it needs from outside, and doesn't create it. |
| Constructor injection | The constructor lists what the class needs. |
| Inversion of control | Something outside your code decides, for example the framework or the container. |
| Dependency inversion | Business code and technical details both depend on an abstraction. |
| Resolution | Somebody asks the container for a service. |
| Lifetime | The rule that decides between a new object and an existing one. |
| Scope | A boundary around one piece of work, with its own scoped objects and its own clean-up. |
| Root provider | The container's own provider. It's closed only when the application stops. |
| Captive dependency | A short-lived service that a longer-lived one holds on to. |
| Composition root | The one place where all parts are connected. |
| Race condition | The result depends on which thread is faster. |
| Atomic operation | A change that no other thread can interrupt. |
| Service locator | A class asks the provider for services, and doesn't name them in its constructor. |
| Open generic | One registration for a whole family of types, such as `Repository<>`. |

## 17. Sources

**Microsoft documentation**

- [Dependency injection guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Service registration](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-registration)
- [Overview, including how a constructor is chosen](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview)
- [Checks that are on by default in Development](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/9/hostbuilder-validation)
- [Scoped services in a background service](https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service)
- [Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write)
- [Options pattern](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)
- [HTTP client factory](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory)
- [Entity Framework Core contexts](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Scopes in Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection)
- [Changes to disposal in .NET 11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions)
- [Errors in a background service](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/hosting-exception-handling)
- [SignalR hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs)
- [Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [Transactions in Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Automatic retries in Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
- [Context pooling](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Entity Framework Core in Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/blazor-ef-core)
- [Middleware that is created for each request](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/extensibility)
- [Controllers as services](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/dependency-injection)
- [Analyzer rule ASP0000](https://learn.microsoft.com/en-us/aspnet/core/diagnostics/asp0000)
- [`StreamReader` and `leaveOpen`](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader.-ctor)
- [Parameter binding in minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding)

**Source code**

- [Jab, a container that is generated during compilation](https://github.com/pakrym/jab)
- [The container in .NET 10](https://github.com/dotnet/runtime/tree/v10.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src)
- [Closing a scope in .NET 11](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceLookup/ServiceProviderEngineScope.cs)
- [Resolving in .NET 11, with the check for circles](https://github.com/dotnet/runtime/blob/v11.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceLookup/CallSiteRuntimeResolver.cs)

**How the experiments were run.** The printed results of experiments 1 to 11 come from .NET 10.0.16 on Linux with two processor cores. Every example with printed output was compiled and run, and the output was copied by a script. We ran all of them again on Windows, with .NET 10.0.13 and eight logical processors. The objects, the order and the messages were the same. Experiment 7 lost other numbers of updates, as expected. In experiment 11, one run on Windows ended early because the computer itself had no memory left. Three repeats gave the printed result. The timings in chapter 9 were measured on the Windows computer.

These parts ran only on Windows: everything with a real database context (Entity Framework Core 10 with SQLite in memory: the saves in chapter 6, chapter 8, the context factory in problem 1, question 18 and the pooled contexts in chapter 13), the missing registration and the compiler errors in chapters 2 and 3, the longer constructor in chapter 9, the order of `TryAdd`, the endpoints and controllers that ask for an unregistered service, the circle inside factories, the captured user, the decorator, the shared printer of question 26, the failing disposal, the two conditions in the background worker, the tenant in a worker, and the test in chapter 13. Namespaces in type names were removed, long messages were broken into lines, and of nested exceptions, only the innermost message is shown. The output of the test run is shortened. Some start-up code was left out to keep the examples short.

**What was not run.** Everywhere else, a small stand-in class plays the part of the database context, and SQLite in memory doesn't show how a database server behaves under load. .NET 11 came out in November 2026. The text says where it differs, and those statements come from its documentation and source code. SignalR and Blazor weren't tested. Problem 2 and the exact code behind problems 6 and 10 are descriptions. The behaviour behind them was tested in experiments 8 and 11 and in chapter 7.

**What is opinion.** Chapter 13, the interview answers, and everything marked "Recommendation" are engineering judgment. The interview advice is a suggestion, not a quote from any company. This guide was written with the help of Claude, an AI assistant.
