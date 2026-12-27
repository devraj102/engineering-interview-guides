# Model chapter

This chapter is the model for every interview book: for its language, and for how one step leads to the next. A need comes first, one thing changes, the reader sees the result, and then the idea gets its name. A choice is shown with both sides in use, and an answer is written as somebody would say it. Its facts, its length and its number of steps belong to this topic. Section 4 of the skill lists other shapes. In a book, the answers have their own chapter near the end. The programs ran on .NET 10.

The chapter belongs to a book about an online shop, which sends the message "We got your order" for each order.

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

## Answers

#### <a id="answer-1-1"></a>1.1 What it is, and why

"A class gets the objects it needs from outside, usually through its constructor,
instead of creating them. So I can replace an implementation without changing the
class. For example, my order code asks for a message sender. In production it gets the
email sender, and in a test it gets a fake, so no email is sent. The price is that the
class alone doesn't show which implementation runs."

#### <a id="answer-1-2"></a>1.2 The test that depends on the date

The clock is a dependency too, but a hidden one. Pass it in. Since .NET 8, there is a
class for this, `TimeProvider`:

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
