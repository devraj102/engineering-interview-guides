# Advanced C# Language Features

*Small lessons, one idea at a time: what each feature does, what it promises, and how to explain it*

Last updated: 24 December 2026

You have probably used most of these features for years: lambdas, events, generics, `string?`, `using`. This guide explains what really happens when you use them. Each lesson starts with a small problem from an online shop, and has one main idea. You should know basic C#: classes, methods and interfaces.

It describes C# 14 on .NET 10, [the long-term support version](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). C# 15 came out in November 2026. Where it changes something, the lesson says so. Object-oriented design, `async` and LINQ are subjects of their own.

**How sure is a statement?** Where it matters, the text says so:

- **Documented:** Microsoft's documentation or the C# specification says it.
- **Implementation detail:** today's compiler or runtime does it this way. It may change.
- **Experimentally observed:** we saw it in our own runs.
- **Recommendation:** engineering judgment. Good developers may disagree.

All printed output comes from real runs. Before a result, take a moment to predict it. Coming back before an interview? Go to [Brush up](#28-brush-up). It takes about 20 minutes.

<!-- toc -->

- [1. Delegates: hand over a method](#1-delegates-hand-over-a-method)
- [2. Lambdas: a method without a name](#2-lambdas-a-method-without-a-name)
- [3. Closures: what does a lambda capture?](#3-closures-what-does-a-lambda-capture)
  - [Experiment 1: the discount changes](#experiment-1-the-discount-changes)
  - [Experiment 2: three mails](#experiment-2-three-mails)
- [4. Closures: what a lambda keeps alive](#4-closures-what-a-lambda-keeps-alive)
  - [Experiment 3: one number, 100 megabytes](#experiment-3-one-number-100-megabytes)
- [5. Multicast delegates: several methods](#5-multicast-delegates-several-methods)
  - [Experiment 4: the second one fails](#experiment-4-the-second-one-fails)
- [6. Events: only the owner may raise them](#6-events-only-the-owner-may-raise-them)
- [7. Event leaks: objects kept alive](#7-event-leaks-objects-kept-alive)
  - [Experiment 5: a closed page](#experiment-5-a-closed-page)
  - [Experiment 6: remove a lambda](#experiment-6-remove-a-lambda)
- [8. Expression trees: code as data](#8-expression-trees-code-as-data)
  - [Experiment 7: the same lambda, twice](#experiment-7-the-same-lambda-twice)
- [9. Func or Expression: which for queries?](#9-func-or-expression-which-for-queries)
  - [Experiment 8: 10,000 products](#experiment-8-10000-products)
- [10. Generics: one class for many types](#10-generics-one-class-for-many-types)
  - [Experiment 9: who shares the counter?](#experiment-9-who-shares-the-counter)
- [11. Generic constraints: what may I do with T?](#11-generic-constraints-what-may-i-do-with-t)
- [12. Variance: is a book list a product list?](#12-variance-is-a-book-list-a-product-list)
  - [Experiment 10: a helmet among books](#experiment-10-a-helmet-among-books)
- [13. Extension methods: extend any type](#13-extension-methods-extend-any-type)
  - [Experiment 11: three calls](#experiment-11-three-calls)
- [14. Nullable reference types: can this be null?](#14-nullable-reference-types-can-this-be-null)
  - [Experiment 12: null from outside](#experiment-12-null-from-outside)
- [15. Nullable attributes: promises about null](#15-nullable-attributes-promises-about-null)
- [16. Pattern matching: ask about the shape](#16-pattern-matching-ask-about-the-shape)
  - [Experiment 13: a new status](#experiment-13-a-new-status)
- [17. Exceptions: when something goes wrong](#17-exceptions-when-something-goes-wrong)
  - [Experiment 14: an exception on its way](#experiment-14-an-exception-on-its-way)
  - [Experiment 15: throw or throw ex](#experiment-15-throw-or-throw-ex)
- [18. Custom exceptions: when to write one](#18-custom-exceptions-when-to-write-one)
- [19. Attributes and reflection](#19-attributes-and-reflection)
  - [Experiment 16: a note that nobody reads](#experiment-16-a-note-that-nobody-reads)
- [20. Iterators: one by one with yield return](#20-iterators-one-by-one-with-yield-return)
  - [Experiment 17: who runs when?](#experiment-17-who-runs-when)
- [21. IDisposable and using: clean up safely](#21-idisposable-and-using-clean-up-safely)
- [22. Span: a window instead of a copy](#22-span-a-window-instead-of-a-copy)
- [23. dynamic: ask at run time](#23-dynamic-ask-at-run-time)
- [24. Problems from production](#24-problems-from-production)
  - [Problem 1: memory that only grows](#problem-1-memory-that-only-grows)
  - [Problem 2: the search that loads the whole table](#problem-2-the-search-that-loads-the-whole-table)
  - [Problem 3: null, and no warning](#problem-3-null-and-no-warning)
  - [Problem 4: the order is saved, but there's no label](#problem-4-the-order-is-saved-but-theres-no-label)
  - [Problem 5: the log points to the wrong place](#problem-5-the-log-points-to-the-wrong-place)
  - [Problem 6: the new status with the old answer](#problem-6-the-new-status-with-the-old-answer)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [25. Decisions about design](#25-decisions-about-design)
- [26. Preparing for the interview](#26-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [27. Answers](#27-answers)
- [28. Brush up](#28-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [29. Sources](#29-sources)

<!-- /toc -->

## 1. Delegates: hand over a method

The shop has a discount on Black Friday. In summer, there's another one.

```csharp
class PriceService
{
    void PrintPrice(int price, string season)
    {
        if (season == "blackfriday") price = price * 80 / 100;
        if (season == "summer") price = price - 5;
        Console.WriteLine($"You pay {price} euros");
    }
}
```

### The problem

Each new discount changes `PrintPrice`, although printing has nothing to do with discounts. Can the caller bring the calculation along?

### The solution

We can hand over a method, just as we hand over a number:

```csharp
class Program
{
    static void Main()
    {
        PrintPrice(100, NoDiscount);
        PrintPrice(100, BlackFriday);
    }

    static void PrintPrice(int price, Func<int, int> rule)
    {
        int toPay = rule(price);             // calls the method we received
        Console.WriteLine($"You pay {toPay} euros");
    }

    static int NoDiscount(int price) => price;
    static int BlackFriday(int price) => price * 80 / 100;
}
```

```text
You pay 100 euros
You pay 80 euros
```

`Func<int, int>` means: a method that takes an `int` and returns an `int`. The last type is always the result.

Look at `NoDiscount` in `Main`. It has no brackets after it. We don't call the method there. We hand it over, and `PrintPrice` calls it later.

### What happens inside

What does `PrintPrice` really receive? Here, the method belongs to an object:

```csharp
class Voucher(int euros)
{
    public int Apply(int price) => price - euros;
    public override string ToString() => $"a voucher of {euros} euros";
}

class Program
{
    static void Main()
    {
        Voucher voucher = new(20);
        Func<int, int> rule = voucher.Apply;

        Console.WriteLine($"Method: {rule.Method.Name}");
        Console.WriteLine($"Target: {rule.Target}");
        Console.WriteLine($"Result: {rule(100)}");
    }
}
```

```text
Method: Apply
Target: a voucher of 20 euros
Result: 80
```

So `rule` is an object that remembers two things: **which method** to call, and **on which object**. For a static method, there is no object to remember.

### The definition

**A delegate is a type-safe object that refers to a method, and to the object on which to call it, if there is one.** Type-safe means: the compiler checks the parameters and the result.

You rarely need to declare a delegate type yourself:

| Type | For |
| --- | --- |
| `Action<int>` | A method that takes an `int` and returns nothing |
| `Func<int, string>` | A method that takes an `int` and returns a `string` |
| `Predicate<int>` | A method that takes an `int` and returns a `bool` |
| `delegate int PriceRule(int price);` | Your own type, when a name makes the code clearer |

Two delegate types with the same parameters are still two types. A `Func<int, int>` can't be assigned to a variable of type `PriceRule`. The compiler refuses it with `CS0029`.

### Remember

- A delegate is a method that you can store, pass on and call later.
- It keeps its object alive. This becomes important in lessons 4 and 7.

### Check your understanding

**Check yourself 1.** What's the difference between `PrintPrice(100, BlackFriday)` and `PrintPrice(100, BlackFriday(100))`?

**Check yourself 2.** A static list keeps a delegate to `voucher.Apply`. Nobody else uses `voucher` any more. Can the garbage collector remove it?

[Answers](#answers-to-lesson-1)

## 2. Lambdas: a method without a name

A discount of five euros is needed in one place only. Must we write a method for it, and find a name?

### The solution

We write it where we need it:

```csharp
class Checkout
{
    void Print()
    {
        PrintPrice(100, price => price - 5);
    }
}
```

Read `=>` as "goes to": the price goes to the price minus five. This is a **lambda expression**. The compiler sees that `PrintPrice` wants a `Func<int, int>`. So it knows that `price` is an `int`.

This is an **expression lambda**: one expression, and its value is the result. A **statement lambda** has a block: `price => { Log(price); return price - 5; }`.

### What happens inside

The compiler writes a normal method for you, with a name that you can't type. Then it creates a delegate to it. So at run time, there's nothing special left.

### Is a lambda a delegate?

Not exactly, and the difference matters in lesson 8. A lambda is a piece of **source code**. What it becomes depends on the place where you write it:

- where a delegate type is expected, the compiler turns it into a delegate
- where an `Expression<...>` is expected, it turns it into data that describes the code

### The definition

**A lambda expression is a short way to write a function without a name. The compiler converts it to a delegate or to an expression tree.**

### Check your understanding

**Check yourself 3.** A colleague says: "Lambdas are slower than methods, because they are interpreted at run time." What do you answer?

[Answer](#answers-to-lesson-2)

## 3. Closures: what does a lambda capture?

So far, our lambdas used only their own parameter. But a lambda can also use a variable of the method around it.

### Experiment 1: the discount changes

**Objective.** See when a lambda reads an outer variable.

```csharp
class Program
{
    static void Main()
    {
        int discount = 10;
        Func<int, int> rule = price => price - discount;

        discount = 50;
        Console.WriteLine(rule(100));
    }
}
```

**Predict.** When we create the lambda, the discount is 10. When we call it, the discount is 50. Is the result 90 or 50?

**Observe.**

```text
50
```

**Explain.** The lambda doesn't remember the number 10. It remembers the **variable** `discount`. It reads it when the lambda **runs**, and by then it holds 50.

**Apply.** Ask two questions about every lambda: which variables does it use, and who can change them before it runs?

### What happens inside

How can a lambda use a local variable? `Main` could be finished long before the lambda runs. Then its local variables are gone.

So the compiler moves the variable somewhere else. It writes a small class, and puts the variable into it. We can do the same by hand:

```csharp
class Closure
{
    public int discount;
    public int Rule(int price) => price - discount;
}

class Program
{
    static void Main()
    {
        Closure c = new();
        c.discount = 10;
        Func<int, int> rule = c.Rule;

        c.discount = 50;
        Console.WriteLine(rule(100));
    }
}
```

```text
50
```

1. The compiler creates one `Closure` object when the block with the variable begins.
2. `discount` isn't a local variable any more. It's a field of this object.
3. The lambda becomes a method of the same class.
4. The delegate remembers the object, as every delegate does.

Our method and our lambda now use **the same field**. That's why the change is seen on both sides.

### The definition

**A lambda captures variables, not values. A closure is the function together with the variables it has captured.** [Documented](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/expressions#122262-captured-outer-variables): a captured variable lives at least as long as the delegate can still be reached.

### Experiment 2: three mails

**Objective.** See how many variables a loop has.

```csharp
class Program
{
    static void Main()
    {
        List<Action> jobs = [];
        for (int i = 1; i <= 3; i++)
            jobs.Add(() => Console.Write($"mail {i}  "));
        foreach (Action job in jobs) job();
        Console.WriteLine();

        jobs.Clear();
        foreach (int i in new[] { 1, 2, 3 })
            jobs.Add(() => Console.Write($"mail {i}  "));
        foreach (Action job in jobs) job();
        Console.WriteLine();
    }
}
```

**Predict.** Both loops count from 1 to 3. Do both print the same?

**Observe.**

```text
mail 4  mail 4  mail 4
mail 1  mail 2  mail 3
```

**Explain.** A `for` loop has **one** variable `i` for all rounds. All three lambdas share it. When they run, the loop is over, and `i` is 4.

A `foreach` loop has [a new variable in each round](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/statements#1395-the-foreach-statement). So each lambda has its own. It wasn't always like this: before C# 5, `foreach` also had one variable for all rounds.

The cure for the `for` loop is a new variable inside the loop:

```csharp
class Mails
{
    void Prepare(List<Action> jobs)
    {
        for (int i = 1; i <= 3; i++)
        {
            int number = i;            // a new variable in each round
            jobs.Add(() => Console.Write($"mail {number}  "));
        }
    }
}
```

Now it prints `mail 1  mail 2  mail 3`.

**Apply.** This error hurts when the lambda runs **later**: in a list of jobs, a timer or a task. If it runs inside the loop at once, nobody notices.

### Remember

- Captured means shared, not copied.
- The question "how many variables are there?" explains both experiments.

### Check your understanding

**Check yourself 4.** Two lambdas in one method use the same counter variable. The first adds one to it. Does the second see the change?

**Check yourself 5.** You want the lambda in experiment 1 to keep the discount of 10, whatever happens later. What do you change?

[Answers](#answers-to-lesson-3)

## 4. Closures: what a lambda keeps alive

A closure is an object, and it holds the captured variables. What if one of them is very big?

### Experiment 3: one number, 100 megabytes

**Objective.** See what stays in memory together with a lambda.

We load a report of 100 MB. One lambda checks the size, and it's used at once. The other returns the number of lines, and we keep that one.

```csharp
class Program
{
    static void Main()
    {
        Func<int> count = LoadReport();
        Console.WriteLine($"In use: {GC.GetTotalMemory(true) / 1_000_000} MB");
        Console.WriteLine($"Lines:  {count()}");
    }

    static Func<int> LoadReport()
    {
        byte[] file = new byte[100_000_000];
        int lines = 42;

        Action check = () => Console.WriteLine($"Loaded: {file.Length} bytes");
        check();

        return () => lines;
    }
}
```

**Predict.** `GC.GetTotalMemory(true)` cleans up first, and then measures. We kept only the lambda with the small number. How much memory is in use?

**Observe.**

```text
Loaded: 100000000 bytes
In use: 100 MB
Lines:  42
```

**Explain.** The compiler created **one** closure object for both lambdas, because both variables live in the same block. It has two fields, `file` and `lines`. The lambda that we kept needs only `lines`. But it holds the whole object, and so the big array too.

**Implementation detail:** the specification promises only that a captured variable lives long enough. That two lambdas share one object is how today's compiler does it.

**The cure.** Put the big work into a method of its own. Then it has a closure of its own:

```csharp
class Reports
{
    static Func<int> LoadReport()
    {
        int lines = ReadFile();        // the big array stays in there
        return () => lines;
    }
}
```

With this change, the same program printed `In use: 0 MB`.

**Apply.** Look closely at lambdas that live long: in a cache, in a static field, in an event. Short ones, such as in a `Where`, are harmless.

### Using a field captures the whole object

```csharp
class Shop
{
    private int _discount = 10;

    public Func<int, int> GetRule() => price => price - _discount;
}
```

This lambda uses no local variable. Still, it captures something: `_discount` is short for `this._discount`. So it captures `this`, the whole shop. In our run, `rule.Target` was the shop itself.

### What does it cost?

We measured the memory for one million lambdas:

| Lambda | Memory for each call |
| --- | --- |
| `price => price - 10`, captures nothing | 0 bytes |
| `price => price - d`, captures a parameter | 88 bytes |

A lambda that captures nothing can be created once and used again. **Implementation detail:** today's compiler does this. A lambda with a capture normally needs a closure object and a delegate each time. You won't feel 88 bytes in a web request. In a loop that runs millions of times, you may.

If a lambda must not capture anything, write `static` in front of it. Then the compiler refuses a capture:

```csharp
class Checkout
{
    void Prepare()
    {
        int discount = 10;
        Func<int, int> rule = static price => price - discount;   // CS8820
    }
}
```

```text
error CS8820: A static anonymous function cannot contain a reference to
'discount'.
```

### Remember

- A lambda that lives long keeps everything alive that its closure holds.
- A lambda that uses a field holds the whole object.

### Check your understanding

**Check yourself 6.** A web page object registers `() => _customerId` in a static list. The object also has a field with a 5 MB picture. What stays in memory?

[Answer](#answers-to-lesson-4)

<!-- pending cross-reference: memory leaks and generations, Memory and garbage collection -->

## 5. Multicast delegates: several methods

When a customer places an order, three things must happen: a mail, less stock, and a label for the parcel. Can one delegate call all three?

### The solution

Yes. With `orderPlaced += UpdateStock`, you add another method to a delegate. It then has a list of methods, the **invocation list**. One call goes through the whole list, one after another, on the same thread.

### Experiment 4: the second one fails

**Objective.** See what happens to the others when one method throws.

```csharp
class Program
{
    static void Main()
    {
        Action<int> orderPlaced = SendMail;
        orderPlaced += UpdateStock;
        orderPlaced += PrintLabel;

        try
        {
            orderPlaced(1001);
        }
        catch (Exception error)
        {
            Console.WriteLine($"Error: {error.Message}");
        }
    }

    static void SendMail(int id) => Console.WriteLine($"Mail for order {id}");
    static void UpdateStock(int id) => throw new Exception("no connection");
    static void PrintLabel(int id) => Console.WriteLine($"Label for order {id}");
}
```

**Predict.** `UpdateStock` has no connection and throws. Is the label printed?

**Observe.**

```text
Mail for order 1001
Error: no connection
```

**Explain.** The exception stops the walk through the list. The mail was sent before. [The remaining methods aren't called](https://learn.microsoft.com/en-us/dotnet/csharp/delegates-patterns), although `PrintLabel` has no problem at all.

**Apply.** If the methods are independent of each other, call them one by one, and catch each error:

```csharp
class Orders
{
    void PlaceOrder(Action<int> orderPlaced, int id)
    {
        foreach (Action<int> handler in orderPlaced.GetInvocationList())
        {
            try { handler(id); }
            catch (Exception error) { Log(handler.Method.Name, error); }
        }
    }
}
```

We ran it this way, too: the mail and the label came, and only the stock failed.

### What about results?

If a delegate returns something, and it has several methods, you get only the result of the **last** one. We added `price - 10` and then `price - 30`, and called it with 100. The result was 70. The 90 of the first method was lost. So use several methods only with a delegate that returns nothing.

### The original doesn't change

A delegate never changes after it's created. `+=` makes a **new** one with the longer list, and puts it into your variable.

### The definition

**A multicast delegate has more than one method in its invocation list. A call runs them in order, and an exception ends the call.**

### Check your understanding

**Check yourself 7.** You add the same method twice with `+=`, and then remove it once with `-=`. How often does it run?

**Check yourself 8.** Which part of the order is in danger in experiment 4: the mail, the stock or the label? What does the customer see?

[Answers](#answers-to-lesson-5)

## 6. Events: only the owner may raise them

Our shop now offers its delegate to everybody:

```csharp
class Shop
{
    public Action<int>? OrderPlaced;
}
```

### The problem

The mail module writes `shop.OrderPlaced += SendMail`. Fine. Then a new colleague adds the label module, and makes a small typing mistake:

```csharp
class LabelModule
{
    void Connect(Shop shop)
    {
        shop.OrderPlaced = PrintLabel;     // = instead of +=
    }
}
```

It compiles. The mail module is gone, and nobody gets an error. And there's more: any class can write `shop.OrderPlaced(999)`, and announce an order that doesn't exist.

### The solution

One word: `event`.

```csharp
class Shop
{
    public event Action<int>? OrderPlaced;

    public void PlaceOrder(int id)
    {
        Console.WriteLine($"Order {id} is saved");
        OrderPlaced?.Invoke(id);
    }
}

class Program
{
    static void Main()
    {
        Shop shop = new();
        shop.PlaceOrder(1001);               // nobody listens yet

        shop.OrderPlaced += id => Console.WriteLine($"  Mail for order {id}");
        shop.OrderPlaced += id => Console.WriteLine($"  Label for order {id}");
        shop.PlaceOrder(1002);
    }
}
```

```text
Order 1001 is saved
Order 1002 is saved
  Mail for order 1002
  Label for order 1002
```

From outside, only `+=` and `-=` are allowed now. We tried the other two, and got the same error for both:

```text
error CS0070: The event 'Shop.OrderPlaced' can only appear on the left hand side
of += or -= (except when used from within the type 'Shop')
```

### Who does what?

- The **publisher** is the shop. It owns the event, and decides when to raise it.
- The **subscribers** are the mail and the label. They add their method and wait.

This way of working together is called **publish and subscribe**, or the **observer pattern**.

The shop doesn't know them. It doesn't even know whether anybody listens. That's the point: we can add a third subscriber, and we don't change the shop.

### Why the question mark?

If nobody has subscribed, `OrderPlaced` is `null`. That's why order 1001 printed only one line. `OrderPlaced?.Invoke(id)` means: call it, if there is something to call.

It also helps with several threads. The delegate is read once, and then used. If somebody unsubscribes at that moment, it can't suddenly become `null`. But that subscriber may still be called one last time.

### The definition

**An event is a member of a class that lets others add and remove methods, while only the class itself can raise it.** Even a derived class can't raise it. If it should, the base class offers a protected method for that, often called `OnOrderPlaced`.

### Delegate or event?

This is a favourite question. The short answer: a delegate is a **type**, and an event is a **member** that uses a delegate and protects it.

| | Public delegate field | Event |
| --- | --- | --- |
| Add and remove a method | Everybody | Everybody |
| Replace all methods with `=` | Everybody | Only the class itself |
| Call it | Everybody | Only the class itself |
| Allowed in an interface | No, instance fields aren't | Yes |

It's like a property and its field. Inside, the compiler writes a private delegate field, and two methods called `add` and `remove`. `+=` calls `add`, and `-=` calls `remove`.

And when do you use which? Microsoft gives [a good rule](https://learn.microsoft.com/en-us/dotnet/csharp/distinguish-delegates-events). If your code **needs** the other code to do its work, pass a delegate: sorting needs a comparison. If your code can finish without any listener, offer an event.

### The usual form

In libraries, events have two parameters, the sender and the data:

```csharp
class OrderPlacedEventArgs(int id) : EventArgs
{
    public int Id { get; } = id;
}

class Shop
{
    public event EventHandler<OrderPlacedEventArgs>? OrderPlaced;

    public void PlaceOrder(int id) =>
        OrderPlaced?.Invoke(this, new OrderPlacedEventArgs(id));
}

class Program
{
    static void Main()
    {
        Shop shop = new();
        shop.OrderPlaced += (sender, e) =>
            Console.WriteLine($"{sender} sold order {e.Id}");
        shop.PlaceOrder(1001);
    }
}
```

```text
Shop sold order 1001
```

Follow this form in a public library, because everybody knows it. Inside your own application, `Action<int>` is fine.

### If a listener needs time

All subscribers run on the thread that raises the event, one after another. If the mail needs three seconds, everybody waits. So people write an `async` lambda:

```csharp
class MailModule
{
    void Connect(Shop shop)
    {
        shop.OrderPlaced += async id => await SendMailAsync(id);
    }
}
```

`Action<int>` returns nothing, so this is an `async void` method. The shop goes on at the first real `await`, and can't wait for the end. And if the mail fails later, no `try` in the shop can catch it. We tried it, also with a `try` around the call: the program ended with the exception. The async guide [shows the better ways](async-await/async-await.md#10-work-after-the-answer-background-jobs).

### Remember

- `event` takes away two rights from the outside: replacing and calling.
- The subscribers run one after another on the publisher's thread. One exception stops the rest, and goes back to the shop.

### Check your understanding

**Check yourself 9.** `PlaceOrder` saves the order, and then raises the event. A subscriber throws. Is the order saved? What does the caller of `PlaceOrder` see?

**Check yourself 10.** The mail needs three seconds. How long does the customer wait for `PlaceOrder`?

[Answers](#answers-to-lesson-6)

<!-- pending cross-reference: events between services and lost messages, System Design -->

## 7. Event leaks: objects kept alive

A page shows new orders. It subscribes to the shop when it opens. Then the customer closes it, and nobody uses the page object any more.

### Experiment 5: a closed page

**Objective.** See whether the garbage collector can remove a subscriber.

```csharp
class Shop
{
    public event Action<int>? OrderPlaced;
    public void PlaceOrder(int id) => OrderPlaced?.Invoke(id);
}

class OrderPage
{
    public OrderPage(Shop shop) => shop.OrderPlaced += Show;
    private void Show(int id) => Console.WriteLine($"  a page shows order {id}");
}

class Program
{
    static void Main()
    {
        Shop shop = new();                   // lives as long as the application
        WeakReference page = OpenAndForget(shop);

        GC.Collect();
        Console.WriteLine($"Page still in memory? {page.IsAlive}");
        shop.PlaceOrder(1001);
    }

    static WeakReference OpenAndForget(Shop shop)
    {
        OrderPage page = new(shop);
        return new WeakReference(page);      // doesn't keep the page alive
    }
}
```

`WeakReference` lets us watch an object without keeping it alive.

**Predict.** We have no variable for the page any more. Is it still in memory? And what happens at the next order?

**Observe.**

```text
Page still in memory? True
  a page shows order 1001
```

**Explain.** Follow the references:

```mermaid
flowchart TD
    A[Application] --> S[Shop, lives long]
    S --> E[OrderPlaced, a delegate]
    E --> P[OrderPage, closed long ago]
    P --> D[Everything the page holds]
```

*The arrow goes from the shop to the page. People often expect it the other way round.*

A delegate remembers its object (lesson 1). The shop holds the delegate, so the shop holds the page. As long as the shop lives, the page lives. It even still works, and shows orders that nobody sees.

With every page that opens, one more object stays. This is one of the best-known memory leaks in .NET.

**Apply.** Who subscribes must also unsubscribe. A good place is `Dispose`:

```csharp
class OrderPage : IDisposable
{
    private readonly Shop _shop;

    public OrderPage(Shop shop)
    {
        _shop = shop;
        _shop.OrderPlaced += Show;
    }

    public void Dispose() => _shop.OrderPlaced -= Show;

    private void Show(int id) => Console.WriteLine($"  a page shows order {id}");
}
```

We ran it again, and closed the page with `using`. Then the result was `Page still in memory? False`.

### When is it not a leak?

If publisher and subscriber are given up together, nothing stays. A window that listens to its own button is fine. The danger is a **long-lived publisher with short-lived subscribers**: a static event, or a singleton with an event that a scoped service subscribes to.

What if nobody can say when the subscriber is finished? Then there are [weak events](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/weak-event-patterns), where the publisher doesn't keep the subscriber alive. They're mostly used in desktop applications.

### Experiment 6: remove a lambda

**Objective.** See whether you can unsubscribe a lambda.

```csharp
class Shop
{
    public event Action<int>? OrderPlaced;
    public void PlaceOrder(int id) => OrderPlaced?.Invoke(id);
}

class Program
{
    static void Main()
    {
        Shop shop = new();
        shop.OrderPlaced += id => Console.WriteLine($"Mail for order {id}");
        shop.OrderPlaced -= id => Console.WriteLine($"Mail for order {id}");
        shop.PlaceOrder(1001);

        Action<int> label = id => Console.WriteLine($"Label for order {id}");
        shop.OrderPlaced += label;
        shop.OrderPlaced -= label;
        shop.PlaceOrder(1002);
    }
}
```

**Predict.** We add and remove a mail, and then a label. What is printed?

**Observe.**

```text
Mail for order 1001
Mail for order 1002
```

**Explain.** The mail is still sent. The two lambdas look the same, but the compiler made two methods. So `-=` found nothing in the list, and said nothing: [no error, no change](https://learn.microsoft.com/en-us/dotnet/api/system.delegate.remove). The label works, because we removed the same delegate that we added.

**Apply.** If you want to unsubscribe, use a named method, or keep the lambda in a variable. Don't rely on our result: the specification allows a compiler to treat two such lambdas as equal, but doesn't require it.

### Check your understanding

**Check yourself 11.** A scoped service subscribes to an event of a singleton, and never unsubscribes. What does the memory do, and what happens each time the event is raised?

[Answer](#answers-to-lesson-7)

## 8. Expression trees: code as data

The customer looks for cheap products. We write `p => p.Price < 20`. The products are in a database, and a database doesn't understand C#. It wants `WHERE Price < 20`.

### The problem

Could a library read our lambda, and write SQL from it? Not from a delegate. A delegate can be called, and that's all. Nobody can ask it: "What do you compare with what?"

### Experiment 7: the same lambda, twice

**Objective.** See what the compiler makes of one lambda in two places.

```csharp
using System.Linq.Expressions;

class Product
{
    public int Price { get; set; }
    public int Stock { get; set; }
}

class Program
{
    static void Main()
    {
        Func<Product, bool> code = p => p.Price < 20;
        Expression<Func<Product, bool>> data = p => p.Price < 20;

        Console.WriteLine(code);
        Console.WriteLine(data);

        var body = (BinaryExpression)data.Body;
        Console.WriteLine($"{body.NodeType}: {body.Left} and {body.Right}");
    }
}
```

**Predict.** The two lambdas are the same text. What does each variable print?

**Observe.**

```text
System.Func`2[Product,System.Boolean]
p => (p.Price < 20)
LessThan: p.Price and 20
```

**Explain.** The first line is only the name of a type. The delegate knows how to run, but it can't tell us what it does.

The second variable knows everything. It's an object that **describes** the code: a "less than", with `p.Price` on the left and `20` on the right. The compiler didn't write a method here. It wrote code that builds this description.

```mermaid
flowchart TD
    L["Lambda: p => ..."] --> B["LessThan"]
    B --> M["Member: p.Price"]
    B --> C["Constant: 20"]
```

*The code as a tree: each part of the expression is an object of its own.*

**Apply.** If somebody must **run** your lambda, a delegate is enough. If somebody must **understand** it, they need an expression tree.

### Let's build a translator

With such a tree, the way to SQL is short. We walk through it, and write each part as text:

```csharp
class Translator
{
    public static string ToSql(Expression node)
    {
        if (node is MemberExpression member) return member.Member.Name;
        if (node is ConstantExpression constant) return $"{constant.Value}";
        if (node is BinaryExpression both)
        {
            string left = ToSql(both.Left), right = ToSql(both.Right);
            return $"({left} {Sign(both.NodeType)} {right})";
        }
        throw new NotSupportedException($"I can't translate {node.NodeType}");
    }

    static string Sign(ExpressionType type)
    {
        if (type == ExpressionType.LessThan) return "<";
        if (type == ExpressionType.GreaterThan) return ">";
        if (type == ExpressionType.AndAlso) return "AND";
        throw new NotSupportedException($"I can't translate {type}");
    }
}
```

Then we try it:

```csharp
class Program
{
    static void Main()
    {
        Expression<Func<Product, bool>> filter = p => p.Price < 20 && p.Stock > 0;

        Console.WriteLine($"WHERE {Translator.ToSql(filter.Body)}");

        Func<Product, bool> code = filter.Compile();
        Console.WriteLine(code(new Product { Price = 15, Stock = 3 }));
    }
}
```

```text
WHERE ((Price < 20) AND (Stock > 0))
True
```

Entity Framework Core does the same in principle, with far more kinds of nodes.

Look at the last two lines of the program. `Compile` goes the other way: it turns the description into a delegate that you can call.

### The definition

**An expression tree is an object that describes code as data. A program can read it, translate it, or compile it into a delegate.** It can't be changed. To change something, you [build a new tree](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/).

### Side by side

| | `Func<Product, bool>` | `Expression<Func<Product, bool>>` |
| --- | --- | --- |
| What it is | Code, ready to run | A description of the code |
| You can call it | Yes | Only after `Compile()` |
| You can read what it does | No | Yes |
| Typical use | Filter objects in memory | Queries, mapping and mocking libraries |

### Remember

- Same lambda, two results. The type that is expected at this place decides.
- Your translator needs an answer for every node. That's why real ones refuse some code.

### Check your understanding

**Check yourself 12.** Why can't Entity Framework Core take a `Func`, and look inside it?

**Check yourself 13.** The price isn't written as `20`, but stands in a local variable: `p => p.Price < limit`. Think of lesson 3. What kind of node does our translator find on the right side?

[Answers](#answers-to-lesson-8)

## 9. Func or Expression: which for queries?

Both look the same when you write them. So what happens if you choose the wrong one?

### Experiment 8: 10,000 products

**Objective.** See what each type means for a database query.

This class offers the same search twice. Only the type of the parameter differs. `db` is an Entity Framework Core context with 10,000 products, and 200 of them cost less than 20.

```csharp
public class Finder(ShopDb db)
{
    public List<Product> WithFunc(Func<Product, bool> filter) =>
        db.Products.Where(filter).ToList();

    public List<Product> WithExpression(Expression<Func<Product, bool>> filter) =>
        db.Products.Where(filter).ToList();
}
```

We call both with `p => p.Price < 20`, and count how many products are loaded.

**Predict.** Both find 200 products. Where is the difference?

**Observe.**

```text
Func:
SELECT "p"."Id", "p"."Price"
FROM "Products" AS "p"
found 200, loaded 10000

Expression:
SELECT "p"."Id", "p"."Price"
FROM "Products" AS "p"
WHERE "p"."Price" < 20
found 200, loaded 200
```

**Explain.** There are two methods called `Where`:

- The one for `IQueryable<T>` takes an `Expression`. It collects the description, and a library translates it later.
- The one for `IEnumerable<T>` takes a `Func`. It calls the delegate for each object in memory.

`WithFunc` has only a `Func`, and nobody can turn that back into a description. So the compiler silently chooses the `Where` for memory. The whole table comes over the network, and C# filters it.

**Apply.** If a method of your own passes a filter to a database query, its parameter must be `Expression<Func<...>>`. Here, the result is the same with both, so a test of the result doesn't find the mistake. Look at the SQL.

### The same mistake without a Func

The compiler also looks at the type of the **source**. Here, nobody writes `Func`:

```csharp
public class Source(ShopDb db)
{
    public IEnumerable<Product> AsEnumerable() => db.Products;
    public IQueryable<Product> AsQueryable() => db.Products;
}
```

We called both with `.Where(p => p.Price < 20)`:

```text
IEnumerable:
found 200, loaded 10000
IQueryable:
WHERE "p"."Price" < 20
found 200, loaded 200
```

An `IEnumerable<Product>` has only the `Where` for memory. So everything that the caller adds runs in C#. As a return type, `IEnumerable` is the border: before it, the database works, and after it, your program does.

### And a variable?

Real filters rarely contain a fixed `20`. We used a local variable, `p => p.Price < limit`. Entity Framework Core sent this:

```text
SELECT "p"."Id", "p"."Price"
FROM "Products" AS "p"
WHERE "p"."Price" < @limit
```

The tree holds the captured variable, as lesson 3 explains. Entity Framework Core reads its value, and sends it as a [parameter](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics#query-caching-and-parameterization). The fixed `20` in experiment 8 stood directly in the SQL text.

### What a tree can't hold

The compiler refuses some lambdas, because a tree can't describe them. We tried these three:

| Lambda | Error |
| --- | --- |
| `p => { return p.Price < 20; }` | `CS0834`: no statement body |
| `p => p?.Price` | `CS8072`: no `?.` operator |
| `p => p is { Price: 3 }` | `CS8122`: no patterns |

There's a [longer list](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/#limitations) in the documentation.

And some trees compile, but the library can't translate them. If your filter calls a method of your own, Entity Framework Core sees only its name. It can't look inside:

```text
InvalidOperationException: The LINQ expression 'DbSet<Product>()
    .Where(p => Program.IsCheap(p))' could not be translated.
```

So with expression trees, some errors come only at **run time**. Every query needs a test against a real database.

### Compile is expensive

We measured `filter.Compile()` for a small tree. One compilation with one call took about half a millisecond. A call to the finished delegate took less than 10 **nanoseconds**. That's tens of thousands of times less. So compile once, and keep the delegate.

### Remember

- `Func`: you ask for code. `Expression`: you ask for a description.
- With a `Func`, or with an `IEnumerable<T>` as the source, the filter runs in memory.

### Check your understanding

**Check yourself 14.** A repository has the method `Find(Func<Order, bool> filter)`. In the test with 20 orders, all is fine. What will you see in production, and where do you look?

[Answer](#answers-to-lesson-9)

## 10. Generics: one class for many types

The shop needs a list of prices, a list of names and a list of orders. Must we write three list classes?

### The old answer

Before C# 2, there was one list for everything. It stored `object`, because everything is an `object`:

```csharp
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList prices = [10, 20, "30"];   // a list of object
        int sum = 0;
        foreach (object item in prices)
        {
            sum += (int)item;
            Console.WriteLine($"Sum: {sum}");
        }
    }
}
```

```text
Sum: 10
Sum: 30
Unhandled exception. System.InvalidCastException: Unable to cast object of type
'System.String' to type 'System.Int32'.
```

It compiles. The mistake is in the first line of `Main`, where `"30"` is a text. But the error comes in the loop, at run time, perhaps weeks later in another part of the program.

There's a second problem. An `int` isn't an object on the heap. To put it into such a list, .NET has to wrap it into one. This is called **boxing**, and it costs memory for each number.

### The solution

We tell the list which type it holds. Then the compiler can check it:

```csharp
class Basket
{
    void Fill()
    {
        List<int> prices = [10, 20];
        prices.Add("30");              // doesn't compile
    }
}
```

```text
error CS1503: Argument 1: cannot convert from 'string' to 'int'
```

There's no cast any more, and no boxing. `List<T>` was written once, and works for every type.

### The definition

**Generics let you write a class or a method with a placeholder for a type. The compiler checks each use with the real type.** `T` is the type parameter. `int` in `List<int>` is the type argument.

### Experiment 9: who shares the counter?

**Objective.** See whether `Repository<Order>` and `Repository<Customer>` are one class or two.

```csharp
class Repository<T>
{
    public static int Created;
    public Repository() => Created++;
}

class Order;
class Customer;

class Program
{
    static void Main()
    {
        new Repository<Order>();
        new Repository<Order>();
        new Repository<Customer>();

        Console.WriteLine($"Order: {Repository<Order>.Created}");
        Console.WriteLine($"Customer: {Repository<Customer>.Created}");
    }
}
```

**Predict.** `Created` is static, so there's one for the class. What is printed: 3 and 3, or something else?

**Observe.**

```text
Order: 2
Customer: 1
```

**Explain.** `Repository<T>` is only a pattern. `Repository<Order>` and `Repository<Customer>` are two different types at run time. Each has its own static fields.

**Apply.** A static cache in a generic class isn't one cache. It's one for each type argument. Sometimes that's exactly what you want, and sometimes it's a surprise.

### What happens inside

In some languages, such as Java, the type argument mostly disappears after compilation. This is called **type erasure**. .NET doesn't do it. The runtime knows that a list is a `List<int>`.

When a generic type is used for the first time, the runtime [creates machine code for it](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/generics-in-the-run-time):

- For **value types** such as `int` and `decimal`, each type gets code of its own. So no boxing is needed.
- **Reference types** such as `Order` and `Customer` share one version of the code, because all references have the same size.

### Remember

- Generics move errors from run time to compile time.
- Each closed type, such as `Repository<Order>`, is a type of its own.

### Check your understanding

**Check yourself 15.** Which one creates more machine code: `List<Order>` and `List<Customer>`, or `List<int>` and `List<decimal>`?

[Answer](#answers-to-lesson-10)

## 11. Generic constraints: what may I do with T?

We want one method that finds the cheapest item in a list. It should work for books and for helmets.

```csharp
class Offers
{
    static T Cheapest<T>(List<T> items)
    {
        T best = items[0];
        foreach (T item in items)
            if (item.Price < best.Price) best = item;     // doesn't compile
        return best;
    }
}
```

### The problem

`T` could be anything, also an `int` or a `Stream`. Do they have a `Price`? The compiler can't know, so it refuses:

```text
error CS1061: 'T' does not contain a definition for 'Price' and no accessible
extension method 'Price' accepting a first argument of type 'T' could be found
(are you missing a using directive or an assembly reference?)
```

### The solution

We make a promise: only types with a price are allowed.

```csharp
interface IHasPrice { int Price { get; } }

record Book(string Author, int Price) : IHasPrice;

class Program
{
    static void Main()
    {
        List<Book> books = [new("Orwell", 12), new("Tolstoy", 9)];

        Book best = Cheapest(books);         // a Book, not only an IHasPrice
        Console.WriteLine($"{best.Author}, {best.Price} euros");
    }

    static T Cheapest<T>(List<T> items) where T : IHasPrice
    {
        T best = items[0];
        foreach (T item in items)
            if (item.Price < best.Price) best = item;
        return best;
    }
}
```

```text
Tolstoy, 9 euros
```

`where T : IHasPrice` is a **constraint**. It works in two directions. The caller may use only types that have a price. In return, the method may use `Price`.

### Why not just use the interface?

This is a good interview question. We could write `static IHasPrice Cheapest(List<IHasPrice> items)`, without generics. But there are two losses:

- The caller gets an `IHasPrice` back, and not a `Book`. The author is gone, unless they cast.
- They can't even pass their `List<Book>`. Why not? That's the subject of the next lesson.

There's a third reason for structs: as a parameter of an interface type, a struct is boxed. With a constraint, it isn't.

**Recommendation:** use a type parameter if it connects something: a parameter with the result, or two parameters with each other. If `T` appears only once, a plain interface is usually enough.

### The most useful constraints

| Constraint | T must be | What you gain |
| --- | --- | --- |
| `where T : IHasPrice` | A type with this interface | You can use its members |
| `where T : Product` | This class, or derived from it | You can use its members |
| `where T : class` | A reference type | You can write `item as T` |
| `where T : struct` | A value type, not nullable | `T?` is a `Nullable<T>` |
| `where T : notnull` | Not nullable | Useful for keys of a dictionary |
| `where T : new()` | A type with a public constructor without parameters | You can write `new T()` |

You can combine many of them. `class`, `struct` or `notnull` stands first, and only one of them is allowed. `new()` stands after the others, and doesn't go with `struct`. The documentation has [the complete list](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters).

### Calculate with T

Since C# 11, an interface can also promise static members, such as an operator. They're called **static abstract members**. .NET uses this for numbers:

```csharp
using System.Numerics;

class Program
{
    static void Main()
    {
        Console.WriteLine(Sum([1, 2, 3]));
        Console.WriteLine(Sum([1.5m, 2.5m]));
    }

    static T Sum<T>(List<T> values) where T : INumber<T>
    {
        T total = T.Zero;
        foreach (T value in values) total += value;
        return total;
    }
}
```

```text
6
4.0
```

One method adds whole numbers and decimals. `INumber<T>` promises `T.Zero` and `+`. You'll meet this mostly in libraries.

### Remember

- Without a constraint, you can do with `T` only what every object can do.
- A constraint is checked by the compiler, on both sides.

### Check your understanding

**Check yourself 16.** A colleague writes `void Save<T>(T item) where T : IOrder`. The method returns nothing. Does it need to be generic?

[Answer](#answers-to-lesson-11)

## 12. Variance: is a book list a product list?

Every book is a product. So a list of books should be a list of products. The compiler disagrees:

```csharp
class Catalog
{
    void Show()
    {
        List<Book> books = [];
        List<Product> products = books;    // doesn't compile
    }
}
```

```text
error CS0029: Cannot implicitly convert type
'System.Collections.Generic.List<Book>' to
'System.Collections.Generic.List<Product>'
```

### Why?

Imagine that it were allowed. Then we could write `products.Add(new Helmet())`. A helmet is a product, so that line is fine. But `products` and `books` are the same list. Now there's a helmet in the list of books.

So the compiler stops us at the first line. For arrays, it doesn't.

### Experiment 10: a helmet among books

**Objective.** See what happens when the language allows it.

Arrays have this freedom since the first version of C#.

```csharp
class Product;
class Book : Product;
class Helmet : Product;

class Program
{
    static void Main()
    {
        Product[] products = new Book[2];    // allowed
        products[0] = new Book();
        Console.WriteLine("The book is in");
        products[1] = new Helmet();          // compiles, too
        Console.WriteLine("The helmet is in");
    }
}
```

**Predict.** It compiles. Which lines are printed?

**Observe.**

```text
The book is in
Unhandled exception. System.ArrayTypeMismatchException: Attempted to access an
element as a type incompatible with the array.
```

**Explain.** The variable has the type `Product[]`, but the array itself knows that it holds books. So .NET checks each write, [at run time](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/arrays#176-array-covariance). The helmet is refused with an exception.

**Apply.** The compiler can't protect you here. If a method only reads from an array, ask for an `IEnumerable<Product>` or a `ReadOnlySpan<Product>` instead.

### Reading is safe

The danger was the **writing**. What if we can only take things out?

```csharp
class Catalog
{
    void Show(List<Book> books)
    {
        IEnumerable<Product> products = books;    // this is allowed
    }
}
```

An `IEnumerable<Product>` can only give you items. Everything that comes out is a book, and so it's a product. Nothing can go wrong.

.NET tells the compiler this with one word: `interface IEnumerable<out T>`. `out` means: `T` only comes **out** of it.

### The other direction

Now think of a method that prints the price of any product. Can we use it for a book?

```csharp
class Labels
{
    void Prepare()
    {
        Action<Product> printAny = p => Console.WriteLine($"Price: {p.Price}");
        Action<Book> printBook = printAny;        // this is allowed, too
    }
}
```

Of course. Whoever can handle every product can handle a book. Look at the direction: here, a `Product` version is used where a `Book` version is expected. That's the opposite of the list.

`Action` is declared as `Action<in T>`. `in` means: `T` only goes **in**.

### The definition

**Variance says whether a generic type with one type argument can be used in place of the same generic type with another.**

| Name | Word | T is used | Allowed |
| --- | --- | --- | --- |
| Covariance | `out` | Only as a result | `IEnumerable<Book>` as `IEnumerable<Product>` |
| Contravariance | `in` | Only as a parameter | `Action<Product>` as `Action<Book>` |
| Invariance | Nothing | In both ways | Neither: `List<Book>` stays `List<Book>` |

`Func<in T, out TResult>` has both.

### In your own interfaces

```csharp
interface ISource<out T> { T Next(); }
interface IHandler<in T> { void Handle(T item); }

class Product;
class Book : Product;

class BookShelf : ISource<Book> { public Book Next() => new(); }
class Packer : IHandler<Product>
{
    public void Handle(Product item) => Console.WriteLine($"packed a {item}");
}

class Program
{
    static void Main()
    {
        ISource<Product> source = new BookShelf();
        IHandler<Book> handler = new Packer();
        Console.WriteLine($"got a {source.Next()}");
        handler.Handle(new Book());
    }
}
```

```text
got a Book
packed a Book
```

The compiler checks your promise. If you write `out T` and then use `T` as a parameter, you get the error `CS1961`.

### When do you need it?

Mostly, you profit from it without writing it: through `IEnumerable<T>`, `Func`, `Action` and `IComparer<T>`. In an interface of your own, ask what your callers want to do:

- They want to use a source of books where a source of products is expected: add `out`.
- They want to use one handler for all products, also for books: add `in`.

The price is that the interface can then use `T` in one direction only. If you need both later, split it into a reading and a writing part.

### Three limits

[Documented](https://learn.microsoft.com/en-us/dotnet/standard/generics/covariance-and-contravariance):

- Only **interfaces and delegates** can have `in` and `out`. A class such as `List<T>` can't.
- It works only for **reference types**. In our run, a `List<int>` wasn't an `IEnumerable<object>`. An `int` would need boxing first.
- `+=` with two delegates of different types compiles if variance allows it. But it throws an `ArgumentException` at run time.

There's a fourth in practice. The compiler knows variance, but other tools may not. We registered an `IHandler<Product>` in the built-in container of .NET, and asked for an `IHandler<Book>`. **Experimentally observed:** the container found nothing. It doesn't use variance when it searches its list.

### Remember

- `out`: only results. `in`: only parameters.
- Variance is about safety: can a wrong object get in somewhere?

### Check your understanding

**Check yourself 17.** You have an `IComparer<Product>` that compares by price. Can you sort a list of books with it?

**Check yourself 18.** Why does `IList<T>` have neither `in` nor `out`?

[Answers](#answers-to-lesson-12)

## 13. Extension methods: extend any type

Long titles must be shortened: `title.Shorten(11)`. But `string` belongs to .NET. We can't open it and add a method.

### The solution

```csharp
static class TextExtensions
{
    public static string Shorten(this string text, int length) =>
        text.Length <= length ? text : text[..length] + "...";
}

class Program
{
    static void Main()
    {
        string title = "A very long name of a book";
        Console.WriteLine(title.Shorten(11));
        Console.WriteLine(TextExtensions.Shorten(title, 11));
    }
}
```

```text
A very long...
A very long...
```

The word `this` in front of the first parameter makes it an **extension method**.

### What happens inside

Nothing was added to `string`. Look at the last two lines of `Main`: both print the same. The compiler turns the first into the second. It's a static method with nicer spelling.

This explains all its rules. The compiler chooses the method, and it does so with the types that it sees in the source code.

### Experiment 11: three calls

**Objective.** See which method the compiler chooses.

```csharp
class Product
{
    public string Label() => "from the class";
}
class Book : Product;

static class Extensions
{
    public static string Label(this Product p) => "from the extension";
    public static string Kind(this Product p) => "a product";
    public static string Kind(this Book b) => "a book";
    public static bool IsMissing(this Product? p) => p is null;
}

class Program
{
    static void Main()
    {
        Product item = new Book();
        Console.WriteLine($"1. {item.Label()}");
        Console.WriteLine($"2. {item.Kind()}");

        Product? nothing = null;
        Console.WriteLine($"3. {nothing.IsMissing()}");
    }
}
```

**Predict.** `item` is declared as a `Product`, but it holds a `Book`. What do lines 1 and 2 print? And does line 3 throw a `NullReferenceException`?

**Observe.**

```text
1. from the class
2. a product
3. True
```

**Explain.**

1. The class has its own `Label`. If a method of the type itself fits the call, it [always wins](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods#binding-extension-members-at-compile-time). The extension is never called, and nobody warns you.
2. The compiler sees a `Product`, so it takes the version for products. That there's a book inside is known only at run time, and then it's too late. An extension method can't be overridden like a virtual method.
3. It's a static method, and `null` is only its argument. So the call works.

**Apply.** Imagine that a new version of a library adds a method with the same name and matching parameters as your extension. After the next compilation, your code calls the new one, without a message.

### New in C# 14: more than methods

Since C# 14, there's a second way to write them, the `extension` block. With it, you can also add properties and static members:

```csharp
static class TextExtensions
{
    extension(string text)
    {
        public bool IsLong => text.Length > 20;                      // a property
        public string Shorten(int length) =>
            text.Length <= length ? text : text[..length] + "...";
    }

    extension(string)
    {
        public static string Line => new('-', 14);                   // on the type
    }
}

class Program
{
    static void Main()
    {
        string title = "A very long name of a book";
        Console.WriteLine(title.IsLong);
        Console.WriteLine(title.Shorten(11));
        Console.WriteLine(string.Line);
    }
}
```

```text
True
A very long...
--------------
```

The old form still works, and there's no need to rewrite it. C# 15 adds [indexers](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15#extension-indexers) to these blocks.

### When to use them

**Recommendation:** use extensions for small helpers that need nothing else, on types that you don't own, or on interfaces. LINQ is the best example: `Where` works for every `IEnumerable<T>`.

Don't put a database call into one. The caller can't replace it in a test, and doesn't see that it's more than a small helper.

### Check your understanding

**Check yourself 19.** Can an extension method read a private field of the type that it extends?

**Check yourself 20.** You write an extension `ToString(this Order order)`. What does `order.ToString()` call?

[Answers](#answers-to-lesson-13)

## 14. Nullable reference types: can this be null?

```csharp
class Mailer
{
    public string? FindName(int customerId) { ... }

    public void Greet(int customerId)
    {
        string name = FindName(customerId);
        Console.WriteLine($"Hello, you have {name.Length} letters");
    }
}
```

A customer without a name leads to a `NullReferenceException`. For many years, nothing in the code told you that `FindName` can return `null`.

### The solution

Now it does. With **nullable reference types**, you say what you mean:

- `string` means: this should never be `null`.
- `string?` means: this can be `null`. Check it first.

The compiler follows each variable through your code. This is called **flow analysis**. At each place, it knows whether the variable may be `null`, and warns:

```text
warning CS8600: Converting null literal or possible null value to non-nullable
type.
warning CS8602: Dereference of a possibly null reference.
```

The first says: "Something that may be `null` goes into a variable that shouldn't be." The second says: "You use something that may be `null`."

After a check, it knows more, and the warning goes away:

```csharp
class Mailer
{
    public void Greet(int customerId)
    {
        string? name = FindName(customerId);
        if (name is null) return;
        Console.WriteLine($"Hello, you have {name.Length} letters");  // fine
    }
}
```

New projects have this switched on, with `<Nullable>enable</Nullable>` in the project file.

### A property that nobody fills

A class makes promises, too:

```csharp
class Customer
{
    public string Name { get; set; }       // warning CS8618
}
```

`Name` promises to be a text, but a new `Customer` has `null` there. You have three honest answers: set it in the constructor, write `required` so that the caller must set it, or admit it with `string?`. Many people write `= null!` instead. That only silences the warning.

### Experiment 12: null from outside

**Objective.** See whether a `string` can be `null`, if the compiler has no complaint.

```csharp
using System.Text.Json;

class Customer
{
    public string Name { get; set; } = "";
}

class Program
{
    static void Main()
    {
        string json = """{ "Name": null }""";
        Customer customer = JsonSerializer.Deserialize<Customer>(json)!;

        try
        {
            Console.WriteLine(customer.Name.Length);
        }
        catch (Exception error)
        {
            Console.WriteLine(error.GetType().Name);
        }
    }
}
```

**Predict.** `Name` is a `string`, and it even has a default value. The compiler gives no warning about it. What is printed?

**Observe.**

```text
NullReferenceException
```

**Explain.** The JSON says `null`, and the serializer writes it into the property. The question mark, or its absence, is a note for the **compiler**. When the program runs, `string` and `string?` are [the same type](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-reference-types). Nobody checks an assignment then.

**Apply.** The compiler sees your code. It doesn't see JSON, databases, or callers that ignore warnings. So check data where it enters your system.

### What it guarantees, and what it doesn't

This is the most important question about this feature.

| It does | It doesn't |
| --- | --- |
| Warn when something that may be `null` is used | Stop the program: they are warnings, and not errors |
| Say in a signature what the author promises | Check anything at run time |
| Follow checks and assignments inside a method | Look into the methods that you call |

And there are [holes](https://learn.microsoft.com/en-us/dotnet/csharp/nullable-references#known-pitfalls) that give no warning at all. We tried three, and all three values were `null`:

```csharp
class Holes
{
    void Show()
    {
        string[] names = new string[3];      // three times null
        Address address = default;           // a struct: its City is null
        string promised = null!;             // "trust me"
    }
}
```

The `!` is the **null-forgiving operator**. It changes nothing at run time. It only tells the compiler to be quiet. So each `!` is a promise of yours, and it can be wrong.

### string? is not like int?

They look alike, but they are different things. `int?` is a real type of its own, `Nullable<int>`, with a flag for "no value". `string?` is only a `string` with a note.

### Some frameworks read the note

The runtime ignores the note, but it's stored in the program, and libraries can read it:

- Entity Framework Core makes a column [required](https://learn.microsoft.com/en-us/ef/core/miscellaneous/nullable-reference-types) for a `string`, and optional for a `string?`.
- ASP.NET Core MVC refuses `null` for a non-nullable property, [as if it had `[Required(AllowEmptyStrings = true)]`](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation#non-nullable-reference-types-and-required-attribute).
- `System.Text.Json` checks it only if you ask for it, with [`RespectNullableAnnotations`](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/nullable-annotations).

So changing `string` to `string?` can change a database column. It isn't always only a note.

### The definition

**Nullable reference types are annotations and warnings at compile time. They describe which references may be `null`. They don't change the type, and they add no check at run time.**

### Check your understanding

**Check yourself 21.** A project has no nullable warnings. Can it still throw a `NullReferenceException`? Name two ways.

**Check yourself 22.** `List<string?>` and `List<string>`: is it one type at run time, or two?

[Answers](#answers-to-lesson-14)

## 15. Nullable attributes: promises about null

Sometimes `string` and `string?` aren't enough to say what a method promises.

### The problem

```csharp
class Customers
{
    public bool TryFind(int id, out string? name) { ... }

    public void Greet()
    {
        if (TryFind(1, out string? name))
            Console.WriteLine(name.Length);      // warning CS8602
    }
}
```

We know: if the result is `true`, there is a name. The compiler doesn't know it. It never looks into the method. So it warns, although all is fine.

Many people now write `name!.Length`. That's a promise in the wrong place, and every caller must repeat it.

### The solution

Put the promise into the signature, once:

```csharp
using System.Diagnostics.CodeAnalysis;

class Program
{
    static readonly Dictionary<int, string> Names = new() { [1] = "Asha" };

    static void Main()
    {
        if (TryFind(1, out string? name))
            Console.WriteLine(name.Length);  // no warning here
        Console.WriteLine(TryFind(2, out name));
    }

    static bool TryFind(int id, [NotNullWhen(true)] out string? name) =>
        Names.TryGetValue(id, out name);
}
```

```text
4
False
```

`[NotNullWhen(true)]` says: "If I return `true`, this isn't `null`." The warning is gone for every caller.

Is it only a claim? Partly, the compiler checks it. We wrote a method that returns `true` with `null` as the name, and got this:

```text
warning CS8762: Parameter 'name' must have a non-null value when exiting with
'true'.
```

### The ones you will meet

| Attribute | The promise |
| --- | --- |
| `[NotNullWhen(true)]` | Not `null`, if the method returns `true` |
| `[NotNullIfNotNull("text")]` | The result isn't `null`, if `text` isn't `null` |
| `[MemberNotNull("_name")]` | This field isn't `null` after the method |
| `[NotNull]` | The argument isn't `null`, if the method comes back at all |

There are [more of them](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/attributes/nullable-analysis), but you'll rarely write them.

### At the border, check for real

A promise at compile time doesn't stop data from outside. So a public method of a library checks its arguments when it runs:

```csharp
class Labels
{
    public static void Print(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Console.WriteLine(name.Length);
    }
}
```

```text
Value cannot be null. (Parameter 'name')
```

This is better than a `NullReferenceException` three methods later. It names the argument, and it comes at the place of the mistake.

For JSON, a strict serializer does the same. We changed `Customer` to `public required string Name`, switched on `RespectNullableAnnotations`, and tried two texts. The first had a `null`, and the second had no name at all:

```text
The property or field 'Name' on type 'Customer' doesn't allow setting null values.
Consider updating its nullability annotation. Path: $.Name | LineNumber: 0 |
BytePositionInLine: 14.
JSON deserialization for type 'Customer' was missing required properties
including: 'Name'.
```

Notice that you need both. The option finds the `null`, and `required` finds the missing name. The option has [limits](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/nullable-annotations#limitations): in our run, a `null` inside a `List<string>` still got through.

### Remember

- Inside: trust the annotations, and don't check everything twice.
- At the border: check once, for real.

### Check your understanding

**Check yourself 23.** Your team has 300 places with `!`. What does this tell you, and what would you do?

[Answer](#answers-to-lesson-15)

## 16. Pattern matching: ask about the shape

How much is the shipping? It depends on the country, on the total, and on whether it must be fast.

```csharp
class Shipping
{
    static int Cost(Order? order)
    {
        if (order == null) return 0;
        if (order.Express) return 15;
        if (order.Total >= 100) return 0;
        if (order.Country == "DE" || order.Country == "AT" || order.Country == "CH")
            return 5;
        return 20;
    }
}
```

### The problem

It works. But the rules hide between `if`, `return` and brackets. Did we forget a case? Nobody can tell us.

### The solution

```csharp
record Order(string Country, int Total, bool Express);

class Program
{
    static void Main()
    {
        Console.WriteLine(Shipping(new("DE", 120, false)));
        Console.WriteLine(Shipping(new("DE", 30, true)));
        Console.WriteLine(Shipping(new("IN", 30, false)));
        Console.WriteLine(Shipping(null));
    }

    static int Shipping(Order? order) => order switch
    {
        null                                  => 0,
        { Express: true }                     => 15,
        { Total: >= 100 }                     => 0,
        { Country: "DE" or "AT" or "CH" }     => 5,
        _                                     => 20
    };
}
```

```text
0
15
20
0
```

This is a **switch expression**. Each line is an **arm**: a pattern on the left, and a value on the right. Now it reads like a table.

### What happens when it runs

1. The arms are tried from top to bottom. The **first** one that matches wins.
2. So the order matters. An express order of 120 euros costs 15, because `Express` stands above `Total`.
3. `_` matches everything that is left. It's called the **discard pattern**.

The compiler helps with the order. If an arm can never be reached, because an earlier one takes everything, you get the error `CS8510`.

### Ask for the type, and use it

Patterns can also check the type, and give you a variable in the same step:

```csharp
abstract record Payment;
record Card(string Number) : Payment;
record Invoice(int Days) : Payment;
record Voucher(int Value) : Payment;

class Program
{
    static void Main()
    {
        Payment[] all = [new Card("4000123412341234"), new Invoice(30),
            new Invoice(14), new Voucher(50)];
        foreach (Payment payment in all) Console.WriteLine(Describe(payment));
    }

    static string Describe(Payment payment) => payment switch
    {
        Card card              => $"Card ending in {card.Number[^4..]}",
        Invoice(> 14 and var d) => $"Invoice, {d} days: check the customer",
        Invoice                => "Invoice",
        _                      => "Unknown payment"
    };
}
```

```text
Card ending in 1234
Invoice, 30 days: check the customer
Invoice
Unknown payment
```

`Card card` means: if it's a `Card`, call it `card`. There's no cast.

| Pattern | Example | Matches |
| --- | --- | --- |
| Type | `Card card` | A card, never `null` |
| Constant | `null`, `"DE"` | This value |
| Relational | `>= 100` | A range |
| Property | `{ Total: >= 100 }` | An object with this property, never `null` |
| Positional | `Invoice(> 14)` | An object that can be taken apart, with a method `Deconstruct`. Records have one. |
| Logical | `and`, `or`, `not` | Combinations |
| List | `[1, .., 9]` | A list that starts and ends so |

You can use them after `is` as well: `if (payment is Invoice { Days: > 14 } late)`.

One small detail: `order is null` always asks about `null`. `order == null` can call an operator that somebody has written for the class. [Documented](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#constant-pattern): `is null` never does.

### Experiment 13: a new status

**Objective.** See what happens to old switches when a new value is added.

```csharp
enum Status { Paid, Sent, Returned }         // Returned is new

class Program
{
    static void Main()
    {
        Console.WriteLine(WithDiscard(Status.Returned));
        try
        {
            Console.WriteLine(WithoutDiscard(Status.Returned));
        }
        catch (Exception error)
        {
            Console.WriteLine($"{error.GetType().Name}: {error.Message}");
        }
    }

    static string WithDiscard(Status status) => status switch
    {
        Status.Paid => "We are packing",
        _           => "On its way"
    };

    static string WithoutDiscard(Status status) => status switch
    {
        Status.Paid => "We are packing",
        Status.Sent => "On its way"
    };
}
```

**Predict.** `Returned` was added today. Both methods were written last year. What does the customer read? And what does the compiler say?

**Observe.**

```text
On its way
SwitchExpressionException: Non-exhaustive switch expression failed to match its
input.
Unmatched value was Returned.
```

When we compiled it, there was one warning, for `WithoutDiscard`:

```text
warning CS8509: The switch expression does not handle all possible values of its
input type (it is not exhaustive). For example, the pattern 'Status.Returned' is
not covered.
```

**Explain.** `WithDiscard` has an answer for everything. The customer sends a parcel back, and reads "On its way". It's wrong, and nobody was told: no warning, no exception.

`WithoutDiscard` has no `_`. The compiler noticed the gap. We ignored the warning, so the program threw a `SwitchExpressionException`. That's still better than a wrong answer.

**Apply.** `_` means "all others, also those that don't exist yet". Write it only if that's what you mean. If each new value needs a decision, list all of them.

There's a catch with an `enum`. If you list all names, you get another warning, `CS8524`, because `(Status)7` is also possible. An arm `_ => throw ...` silences both warnings. Then a new status isn't found by the compiler, but only when it happens. **Recommendation:** leave `_` out, switch `CS8524` off, and treat `CS8509` as an error.

### C# 15: closed families

The same problem exists with classes. `Payment` has three kinds, but the compiler can't know that nobody adds a fourth. So `Describe` needed the `_`.

C# 15 has two answers, and both are [documented](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15). We didn't run them:

```csharp
public closed record Payment;                   // only this assembly may derive

public union PaymentResult(Paid, Declined);     // one of exactly these types
```

A `switch` that handles all kinds is then complete, without `_`. If somebody adds a kind, the compiler shows you every place that must decide.

### Remember

- The first matching arm wins.
- The compiler can only find a gap if you don't cover it with `_`.

### Check your understanding

**Check yourself 24.** In `Shipping`, you move `{ Total: >= 100 }` above `{ Express: true }`. Does it compile? What changes for the customer?

**Check yourself 25.** When would you prefer a virtual method in `Payment` to a `switch` over its kinds? ([Virtual methods](oop.md#16-polymorphism-one-call-different-behaviour) are explained in the OOP guide.)

[Answers](#answers-to-lesson-16)

## 17. Exceptions: when something goes wrong

`Pay` can't reach the bank. It can't solve the problem, and it can't return a sensible value. Somebody above it must decide. How does the error get there?

### Experiment 14: an exception on its way

**Objective.** See in which order the lines run.

`A` calls `B`, and `B` calls `C`. `C` fails.

```csharp
class Program
{
    static void Main()                       // A
    {
        try
        {
            PlaceOrder();
        }
        catch (Exception error) when (Check(error))
        {
            Console.WriteLine("4. A: the catch block runs");
        }
        Console.WriteLine("5. A: goes on");
    }
```

The rest of the same class:

```csharp
    static void PlaceOrder()                 // B
    {
        try
        {
            Pay();
        }
        finally
        {
            Console.WriteLine("3. B: finally runs");
        }
    }

    static void Pay()                        // C
    {
        Console.WriteLine("1. C: throws");
        throw new TimeoutException();
    }

    static bool Check(Exception error)
    {
        Console.WriteLine("2. A: the filter looks at the error");
        return error is TimeoutException;
    }
}
```

`when` is an **exception filter**. The `catch` block is used only if the condition is true.

**Predict.** The numbers are in the texts, so cover them. Which comes first: the `finally` in B, or the filter in A?

**Observe.**

```text
1. C: throws
2. A: the filter looks at the error
3. B: finally runs
4. A: the catch block runs
5. A: goes on
```

**Explain.**

1. `C` throws. The normal way ends here.
2. .NET looks for somebody who wants the exception. It asks `C`, then `B`, then `A`. `A` has a filter, so the filter runs.
3. The filter says yes. **Only now** does .NET leave `C` and `B`. On the way, the `finally` block of `B` runs.
4. The `catch` block of `A` runs.
5. `A` goes on after the `try`. Nobody returns to the place of the error.

So there are two walks up the calls: first the search, then the cleaning. The second is called **stack unwinding**. A filter runs [before anything is cleaned up](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/exception-handling-statements#a-when-exception-filter).

**Apply.** If you aren't sure that you can handle an exception, ask in the filter, and not in the `catch` block.

### Does finally always run?

No. We tried `Environment.Exit(0)` inside a `try`: the program ended, and `finally` didn't run. It also doesn't run if the process is killed.

And if nobody catches the exception? In our run, `finally` still ran before the program ended. But the documentation [doesn't promise it](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/exception-handling-statements#the-try-finally-statement): it depends on the operating system.

So `finally` is good for cleaning up inside the process. Work that must happen, such as giving back a reserved helmet, needs something that survives a crash.

### Experiment 15: throw or throw ex

**Objective.** See what a small difference does to the log.

Often you catch an exception, write something to the log, and send it on.

```csharp
class Program
{
    static void Main()
    {
        foreach (Action place in new Action[] { PlaceWithThrow, PlaceWithThrowEx })
        {
            try { place(); }
            catch (Exception error) { Console.WriteLine(error.StackTrace); }
            Console.WriteLine();
        }
    }

    static void PlaceWithThrow()
    {
        try { Pay(); }
        catch (Exception) { throw; }
    }

    static void PlaceWithThrowEx()
    {
        try { Pay(); }
        catch (Exception error) { throw error; }
    }

    static void Pay() => CallBank();
    static void CallBank() => throw new InvalidOperationException("no answer");
}
```

**Predict.** The error happens in `CallBank`. Which of the two lists shows this method?

**Observe.** We removed the paths of the files, and added the two headings:

```text
With throw;
   at Program.CallBank() line 26
   at Program.Pay() line 25
   at Program.PlaceWithThrow() line 15
   at Program.Main() line 7

With throw error;
   at Program.PlaceWithThrowEx() line 22
   at Program.Main() line 7
```

**Explain.** `throw;` sends the exception on as it is. `throw error;` starts the list again at this line. `Pay` and `CallBank` are gone, and with them the place of the error.

**Apply.** Always use `throw;`. The compiler's analyzer warns about the other with `CA2200`. If you must throw it later, in another place, use [`ExceptionDispatchInfo`](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions#capture-and-rethrow-exceptions-properly).

### What does it cost?

A `try` that goes well costs very little. Throwing is expensive. We compared two ways to find out that `"abc"` isn't a number:

| Way | Time for one bad text, in three rounds |
| --- | --- |
| `int.TryParse` | 17 to 33 nanoseconds |
| `int.Parse` and `catch` | 5 to 10 **micro**seconds |

For a real error, that's fine. For something that happens all the time, it isn't. That's why .NET has pairs such as `int.Parse` and `int.TryParse`.

### Remember

- First the search for a handler, then `finally`, then `catch`.
- `throw;` keeps the place of the error.

### Check your understanding

**Check yourself 26.** A `catch (Exception)` stands above a `catch (TimeoutException)`. What happens?

**Check yourself 27.** Somebody writes `catch (Exception) { }`, because "the import must not stop". Name two problems.

[Answers](#answers-to-lesson-17)

## 18. Custom exceptions: when to write one

The database says `CHECK constraint failed`. The checkout wants to offer the customer another helmet. Should it search the text for `CHECK`?

### The solution

We translate the error into the language of the shop:

```csharp
class OutOfStockException : Exception
{
    public int ProductId { get; }

    public OutOfStockException(int productId, Exception? inner = null)
        : base($"Product {productId} is out of stock", inner)
    {
        ProductId = productId;
    }
}
```

The stock catches the error of the database, and throws ours. The checkout catches ours:

```csharp
class Program
{
    static void Main()
    {
        try
        {
            Take(7);
        }
        catch (OutOfStockException error)
        {
            Console.WriteLine($"Offer something similar to {error.ProductId}");
            Console.WriteLine($"Cause: {error.InnerException?.Message}");
        }
    }

    static void Take(int productId)
    {
        try
        {
            // this stands for the database
            throw new InvalidOperationException("CHECK constraint failed");
        }
        catch (InvalidOperationException error)
        {
            throw new OutOfStockException(productId, error);
        }
    }
}
```

```text
Offer something similar to 7
Cause: CHECK constraint failed
```

Look at three things:

- The name says what happened, and ends with `Exception`.
- It carries **data**: the number of the product. Nobody must read it out of a text.
- The original error is inside, as the `InnerException`. Without it, the real cause is lost for the log.

### When is it worth it?

**Ask one question: will somebody catch it, and do something different?** The checkout will: it offers another product. So the class is useful.

If nobody treats it differently, use [one that exists](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions#use-predefined-exception-types):

| Situation | Exception |
| --- | --- |
| An argument is wrong | `ArgumentException`, `ArgumentNullException` |
| The object isn't ready for this call | `InvalidOperationException` |
| This operation isn't supported | `NotSupportedException` |

Microsoft recommends [three constructors](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions#include-three-constructors) for an exception in a library: without parameters, with a message, and with a message and an inner exception. Inside an application, write the ones that you need.

### Is it an exception at all?

"Out of stock" happens every day in a shop. Then a normal result can be the better choice:

```csharp
class Stock
{
    public bool TryTake(int productId) { ... }     // false: nothing left
}
```

- **An expected outcome** that the caller must handle: return it.
- **Something that prevents the work**, and that this method can't solve: throw.

### Where to catch

Catch an exception where you can **do** something: try again, take another way, or give the user an answer. Everywhere else, let it pass.

In a web application, most errors end in one place. ASP.NET Core has [`IExceptionHandler`](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling#iexceptionhandler) for it. There, you write one log entry with all details, and send the customer a short answer without them.

### Remember

- A new exception class needs a reader: somebody who catches it.
- Keep the original error inside.
- Catch where you can act.

### Check your understanding

**Check yourself 28.** Every layer of an application catches, logs and throws again. What do you see in the log for one error?

[Answer](#answers-to-lesson-18)

## 19. Attributes and reflection

A customer's name may have at most five letters. We could write this check by hand, for this property and for the next fifty. Or we write the rule beside the property, and let one piece of code check them all.

### Experiment 16: a note that nobody reads

**Objective.** See when an attribute does something.

```csharp
using System.Reflection;

[AttributeUsage(AttributeTargets.Property)]
class MaxLengthAttribute : Attribute
{
    public int Length { get; }

    public MaxLengthAttribute(int length)
    {
        Console.WriteLine("  the attribute is created");
        Length = length;
    }
}

class Customer
{
    [MaxLength(5)] public string Name { get; set; } = "";
}

class Program
{
    static void Main()
    {
        Customer customer = new() { Name = "Alexandra" };
        Console.WriteLine($"Name: {customer.Name}");

        Console.WriteLine("Now somebody looks:");
        foreach (PropertyInfo property in typeof(Customer).GetProperties())
        {
            var limit = property.GetCustomAttribute<MaxLengthAttribute>();
            var text = (string)property.GetValue(customer)!;
            if (text.Length > limit?.Length)
                Console.WriteLine($"  {property.Name}: more than {limit.Length}");
        }
    }
}
```

**Predict.** `Alexandra` has nine letters. Is there an error when we set the name? And when is the attribute object created?

**Observe.**

```text
Name: Alexandra
Now somebody looks:
  the attribute is created
  Name: more than 5
```

**Explain.** Setting the name works. The attribute didn't stop it. It wasn't even created then.

An **attribute** is a note, stored in the compiled program. It does nothing by itself. Only when somebody asks with `GetCustomAttribute`, .NET creates the object. Then **our** loop did the check. Asking a program about itself at run time is called **reflection**.

**Apply.** If an attribute seems to have no effect, ask who reads it. `[Required]` does nothing if nobody runs a validation.

A few attributes are read by the compiler itself, such as `[Obsolete]`, or `[NotNullWhen]` from lesson 15.

### You use it every day

ASP.NET Core finds your controllers with reflection, the serializer finds your properties, and a test tool finds your `[Fact]` methods.

### The price

- **No help from the compiler.** `GetProperty("Name")` finds nothing after somebody renames the property. `nameof(Customer.Name)` helps, where you can use it.
- **Slower than a direct call.** So read once at the start, and keep the result.
- **Trimming and native code.** When an application is published in a smaller form, unused code is removed. Code that only reflection uses can [look unused](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/incompatibilities).

The modern alternative is a **source generator**. It reads the same notes while you compile, and writes normal code. `System.Text.Json` has [both ways](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/source-generation-modes).

**A small trap.** The arguments of an attribute must be constants. For anything else, the compiler reports `CS0182`.

### Check your understanding

**Check yourself 29.** You write `[MaxLength(5)]` on a parameter of a normal method, and call it with a long text. What happens?

[Answer](#answers-to-lesson-19)

## 20. Iterators: one by one with yield return

We read orders from a big file. The caller may need only the first two. Must we read them all, and put them into a list?

### Experiment 17: who runs when?

**Objective.** Follow the control between two methods.

`A` asks for orders. `B` delivers them with `yield return`.

```csharp
class Program
{
    static void Main()                       // A
    {
        Console.WriteLine("1. A: calls ReadOrders");
        IEnumerable<int> orders = ReadOrders();
        Console.WriteLine("2. A: has the list, or so it seems");

        foreach (int order in orders)
        {
            Console.WriteLine($"   A: works on {order}");
            if (order == 1002) break;
        }
        Console.WriteLine("   A: is done");
    }

    static IEnumerable<int> ReadOrders()     // B
    {
        Console.WriteLine("   B: opens the file");
        try
        {
            yield return 1001;
            Console.WriteLine("   B: goes on after 1001");
            yield return 1002;
            Console.WriteLine("   B: goes on after 1002");
            yield return 1003;
        }
        finally
        {
            Console.WriteLine("   B: closes the file");
        }
    }
}
```

**Predict.** `A` calls `ReadOrders` in the second line. Is "B: opens the file" printed before or after "2. A: has the list"?

**Observe.**

```text
1. A: calls ReadOrders
2. A: has the list, or so it seems
   B: opens the file
   A: works on 1001
   B: goes on after 1001
   A: works on 1002
   B: closes the file
   A: is done
```

**Explain.**

1. `A` calls `ReadOrders`. **Nothing in `B` runs.** `A` only gets an object that can deliver orders later.
2. The `foreach` asks for the first order. Now `B` starts, and opens the file.
3. `B` reaches `yield return 1001`. It hands over the number and **pauses**.
4. `A` works on 1001, and asks for the next one.
5. `B` continues exactly after its `yield return`, and delivers 1002.
6. `A` leaves the loop with `break`.
7. `foreach` disposes of the object, and that runs the `finally` in `B`. The file is closed. "goes on after 1002" is never printed.

**Apply.** Only what is asked for is read. And `finally` and `using` are safe inside such a method, as long as the caller uses `foreach`.

### What happens inside

The compiler turns `B` into a small class. It remembers the position and the local variables, much like the closure in lesson 3 remembers its variables. Each `foreach` step calls its method `MoveNext`, which runs until the next `yield return`.

If you know how `await` works, this is familiar. It's the same idea: [a method that pauses and continues](async-await/async-await.md#15-how-it-works-inside-a-method-that-can-pause).

### The definition

**An iterator is a method with `yield return`. It delivers its values one by one, and runs only while somebody asks.**

This is called **deferred execution**: the call only prepares the work.

### Two traps

**Trap 1: an error that comes late.** If `ReadOrders` checks its arguments, the check also waits for the first step of the loop:

```text
Late: no error yet
Late: error in the loop
Early: error in the call
```

"Late" is one method with the check and the `yield`. "Early" is split: a normal method checks, and then returns the result of a second method with the `yield`:

```csharp
static IEnumerable<int> Early(int count)
{
    ArgumentOutOfRangeException.ThrowIfNegative(count);
    return Read(count);
}

static IEnumerable<int> Read(int count)
{
    for (int i = 1; i <= count; i++) yield return 1000 + i;
}
```

**Trap 2: everything runs again.** Two `foreach` loops over the same object start `B` twice. In our run, the file was opened twice. If you need the values again, put them into a list first.

A `yield return` can't stand in a `try` block that has a `catch`. The compiler refuses it with `CS1626`.

If the next value must be waited for, use `IAsyncEnumerable<T>` with `await foreach`. The async guide [has a chapter about it](async-await/async-await.md#14-async-streams-one-item-after-another).

### Check your understanding

**Check yourself 30.** A method opens a database connection with `using`, and returns `ReadRows(connection)`, an iterator. The caller gets an error in the loop. Why?

[Answer](#answers-to-lesson-20)

<!-- pending cross-reference: deferred execution in LINQ, Collections and LINQ -->

## 21. IDisposable and using: clean up safely

The garbage collector frees memory, at some time. But a file must be closed **now**, because another program wants to read it. A connection must go back **now**, because others are waiting for it.

### The solution

A class that holds such a thing implements `IDisposable`, with one method: `Dispose`. And `using` calls it for you, in the good case and in the bad one:

```csharp
class Resource(string name) : IDisposable
{
    public void Dispose() => Console.WriteLine($"  {name} is closed");
}

class Program
{
    static void Main()
    {
        try
        {
            using Resource connection = new("connection");
            using Resource file = new("file");
            Console.WriteLine("  working");
            throw new Exception("something failed");
        }
        catch (Exception error)
        {
            Console.WriteLine($"  caught: {error.Message}");
        }
    }
}
```

```text
  working
  file is closed
  connection is closed
  caught: something failed
```

### What happens inside

The compiler makes a `try` with a `finally` out of it. That's why `Dispose` runs even after an exception that somebody catches, or after a `return`. It has the same limits as [every `finally`](#does-finally-always-run).

- The last one opened is closed first. The file may need the connection, so this order is right.
- `using Resource file = ...;` closes at the end of the block. The older form with brackets, `using (...) { }`, closes at the end of its own block.

### The definition

**`IDisposable` is a promise: this object holds something that must be released, and `Dispose` does it now. `using` makes sure that it's called.** `Dispose` doesn't free the memory of the object. That's still the work of the garbage collector.

### When Dispose fails

```csharp
class Export : IDisposable
{
    public void Dispose() => throw new Exception("can't close the file");
}

class Program
{
    static void Main()
    {
        try
        {
            using Export export = new();
            throw new Exception("the disk is full");
        }
        catch (Exception error)
        {
            Console.WriteLine(error.Message);
        }
    }
}
```

**Before you read on:** two exceptions are thrown here. Which one reaches the `catch` block?

```text
can't close the file
```

The disk was full, but the log says something else. The second exception replaced the first. **So `Dispose` shouldn't throw.** It should also be safe [to call it twice](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/implementing-dispose).

### If closing takes time

Sometimes closing means work: send the last lines over the network, for example. Then a class implements `IAsyncDisposable`, and you write `await using`:

```csharp
class Upload : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(100);               // sends the last lines
        Console.WriteLine("The last lines are written");
    }
}

class Program
{
    static async Task Main()
    {
        await using (Upload upload = new())
        {
            Console.WriteLine("Writing");
        }
        Console.WriteLine("The file is complete");
    }
}
```

```text
Writing
The last lines are written
The file is complete
```

If a class has only `DisposeAsync`, a normal `using` doesn't compile (`CS8418`).

### Who closes it?

**Whoever creates it, closes it.** If you wrote `new`, use `using`. If somebody passed it to you, leave it open, unless the documentation says that it's now yours.

Objects from a dependency injection container [belong to the container](dependency-injection.md#11-disposal-who-cleans-up).

You write `Dispose` yourself if your class **owns** something that is disposable, or if it subscribed to an event of somebody who lives longer (lesson 7).

### Check your understanding

**Check yourself 31.** A constructor opens a file, and then throws because the second file is missing. The caller has `using` in front of it. Is the first file closed?

[Answer](#answers-to-lesson-21)

<!-- pending cross-reference: finalizers and the garbage collector, Memory and garbage collection -->

## 22. Span: a window instead of a copy

Each line of a big file looks like this: `1001;Helmet;49`. We need the number at the beginning. `line.Substring(0, 4)` gives us a new string with a copy of four letters. For millions of lines, that's millions of small objects, which are thrown away at once.

### The solution

Don't copy. Look at a part of what is already there:

```csharp
class Program
{
    static void Main()
    {
        int[] prices = [10, 20, 30, 40];

        int[] copy = prices[1..3];           // a new array
        Span<int> window = prices.AsSpan(1, 2);

        copy[0] = 99;
        Console.WriteLine($"After the copy:   {string.Join(" ", prices)}");
        window[0] = 99;
        Console.WriteLine($"After the window: {string.Join(" ", prices)}");
    }
}
```

```text
After the copy:   10 20 30 40
After the window: 10 99 30 40
```

`prices[1..3]` made a new array. Changing it doesn't touch the old one. `AsSpan` made a **window** onto the same array. Changing the window changes the array.

### What does it save?

We read the number from the line one million times:

```csharp
long start = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Times; i++) total += int.Parse(line.Substring(0, 4));
long middle = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Times; i++) total += int.Parse(line.AsSpan(0, 4));
long end = GC.GetAllocatedBytesForCurrentThread();
```

```text
Substring: 32 bytes per line
AsSpan:    0 bytes per line
```

Only the memory was measured here, and not the time. The numbers are the same, so nothing else changes for the caller.

### The definition

**`Span<T>` is a view of a continuous piece of memory. It owns nothing and copies nothing. `ReadOnlySpan<T>` is the same without writing.** The memory can be an array, a part of a string, or a place on the stack.

### Why it has limits

A span may point to memory on the stack, and that's gone when its method ends. So a span itself must also stay on the stack. A type with this rule is called a [`ref struct`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct), and the compiler enforces it:

- it can't be a field of a class
- a lambda can't capture it (`CS8175`), because a closure is an object on the heap
- it can't be kept over an `await` (`CS4007`)

For these cases, there's `Memory<T>`. It can be stored, and used in async methods. When you work with the data, you ask it for its `Span`.

### When do you need it?

In business code: rarely. You use it without noticing, because many methods of .NET accept spans, such as `int.Parse` above. **Recommendation:** use it when a measurement shows that a piece of code creates too much garbage. Typical places are parsers, file formats and network code.

### Check your understanding

**Check yourself 32.** You keep a `ReadOnlyMemory<byte>` over a part of a buffer, and the owner of the buffer fills it with new data. What do you see?

[Answer](#answers-to-lesson-22)

## 23. dynamic: ask at run time

With `dynamic`, you tell the compiler: "Don't check this. We'll see when it runs."

```csharp
class Product { public int Price => 15; }

static class Extensions
{
    public static int Half(this Product p) => p.Price / 2;
}

class Program
{
    static void Main()
    {
        Product known = new();
        dynamic item = known;

        Console.WriteLine(item.Price);
        Console.WriteLine(known.Half());
        Try(() => item.Prise);
        Try(() => item.Half());
    }

    static void Try(Func<object> call)
    {
        try { Console.WriteLine(call()); }
        catch (Exception error)
        {
            Console.WriteLine($"{error.GetType().Name}: {error.Message}");
        }
    }
}
```

`Prise` is a typing mistake. It compiles.

```text
15
7
RuntimeBinderException: 'Product' does not contain a definition for 'Prise'
RuntimeBinderException: 'Product' does not contain a definition for 'Half'
```

### What happens

For each use of `item`, the compiler writes down what you want to do. While the program runs, a part of .NET called the **binder** looks at the real object, and searches for the member.

- `item.Price` is found.
- `item.Prise` isn't. You get a `RuntimeBinderException`, and not a compile error.
- `item.Half()` isn't found either, although `known.Half()` works. Extension methods are chosen by the compiler (lesson 13), and here the compiler was told to stay out.

### Three words that sound alike

| | The type is known | A typing mistake is found |
| --- | --- | --- |
| `var x = new Product();` | By the compiler: it's a `Product` | When you compile |
| `object x = new Product();` | By the compiler: it's an `object` | When you compile |
| `dynamic x = new Product();` | Only at run time | When this line runs |

### The trade-off

You gain freedom when types are really unknown: Office automation, objects of a script language, or some libraries.

You pay for it: no errors from the compiler, no suggestions in the editor, a rename that misses these places, and slower calls. And it spreads. The result of a dynamic call is usually `dynamic` again.

**Recommendation:** in business code, there's nearly always something better. For JSON, use a class or `JsonNode`. For several types, use an interface, generics or pattern matching.

### Check your understanding

**Check yourself 33.** `var` and `dynamic` both leave out the type. A colleague wants to forbid `var` for this reason. What do you say?

[Answer](#answers-to-lesson-23)

## 24. Problems from production

Here are six problems as you would meet them: first the sign, then the cause.

### Problem 1: memory that only grows

**What you see.** The memory grows for days, and a restart helps. An analysis shows thousands of objects of a class that should live only for one request.

**What happens.** Something that lives long holds them. Often it's an event of a singleton, a static event, or a lambda in a cache (lessons 4 and 7).

**How to confirm it.** Take a memory dump, and ask who holds one of these objects:

```text
dotnet-dump collect -p <process id>
dotnet-dump analyze <file>
> dumpheap -stat
> dumpheap -mt <MT of the type, from the list>
> gcroot <address of one object>
```

`gcroot` shows the chain of references. If you see a delegate such as `Action` or `EventHandler` in it, you have found it.

**The fix.** Unsubscribe in `Dispose`, or don't use an event between a long life and a short one.

**The price.** Somebody must really call `Dispose`.

### Problem 2: the search that loads the whole table

**What you see.** A page becomes slower every month. The database sends far more rows than the page shows.

**What happens.** A method takes a `Func` and passes it to `Where`. Or a method returns `IEnumerable<T>`, and the caller adds a `Where`. In both cases, all rows are loaded, and filtered in C# (lesson 9).

**How to confirm it.** Look at the SQL in the log. The condition is missing.

**The fix.** Change the parameter to `Expression<Func<...>>`, or put the condition into the method that builds the query.

**The price.** Some filters that worked before now fail, because they can't be translated. Comparisons of text can also give other results, because [the database has its own rules](https://learn.microsoft.com/en-us/ef/core/miscellaneous/collations-and-case-sensitivity) for upper and lower case. So test all callers.

### Problem 3: null, and no warning

**What you see.** A `NullReferenceException` in a project without a single nullable warning.

**What happens.** The `null` came from outside: from JSON, a database, an old library, or behind a `!` (lesson 14).

**How to confirm it.** Follow the value back to the place where it entered. Search for `!` on the way.

**The fix.** Check at the border: `required`, `RespectNullableAnnotations`, a validation, or `ThrowIfNull`.

**The price.** Requests that were half accepted before are now refused. Tell the callers first.

### Problem 4: the order is saved, but there's no label

**What you see.** Some orders have no label. In the log, there's an error from the statistics module.

**What happens.** Both listen to the same event. Statistics came first and threw, so the label was never called (lesson 5).

**How to confirm it.** Look at the order in which the subscribers are added. In the stack trace, the failing one is called directly by the method that raises the event.

**The fix.** If the label must be printed, it isn't a listener. Call it directly. If all are independent, call them one by one, and catch each error.

**The price.** Caught errors must be seen by somebody. And in memory, work is still lost if the process ends.

### Problem 5: the log points to the wrong place

**What you see.** Every error seems to come from the same line of `OrderService`.

**What happens.** That line says `throw ex;` (lesson 17). Or a new exception is created there without the original one inside.

**How to confirm it.** Look at the line.

**The fix.** Write `throw;`, or pass the original as the inner exception. Make `CA2200` an error in the build.

**The price.** None.

### Problem 6: the new status with the old answer

**What you see.** Since the last release, customers who return a parcel read "On its way".

**What happens.** A `switch` has the arm `_`, and the new status falls into it (lesson 16).

**How to confirm it.** Search for all switches over this type.

**The fix.** List all values, and make `CS8509` an error.

**The price.** Each new value needs work in many places. If there are too many, the behaviour belongs into one place, for example a method of the type.

### From the sign to the cause

| What you see | Look first for |
| --- | --- |
| Memory grows, short-lived objects stay | An event or a static list with delegates |
| All lambdas see the last value | A variable shared by a `for` loop |
| Too many rows from the database | A `Func` parameter, or an `IEnumerable<T>` before the `Where` |
| `NullReferenceException` without a warning | Data from outside, or a `!` |
| Some listeners aren't called | An exception in an earlier one |
| The stack trace is too short | `throw ex;` |
| A wrong answer for a new value | The arm `_` in a `switch` |
| An argument error appears late, in a loop | A check inside an iterator |

## 25. Decisions about design

The lessons were about features. In a senior interview, the question is when you use them, and when you don't. These are recommendations.

### Delegate, interface or event?

| Situation | A good choice |
| --- | --- |
| I need one small piece of behaviour from the caller | A delegate |
| I need several methods that belong together, or a name that everybody knows | An interface |
| I tell others that something happened, and don't need an answer | An event |

A delegate is short, and easy in a test. But it can't be registered well in a container, and its type says little: what does a `Func<int, int, bool>` mean? When it has two or three siblings, it's time for an interface.

### An event, a direct call or a message?

An event looks like loose coupling. But it's still a call, in the same process and on the same thread. So ask what happens if a listener fails:

- **The work must happen, or the order isn't valid:** call it directly. Then everybody can see it in the code.
- **It's nice to have, in this process:** an event is fine.
- **It must happen, but it can happen later:** an event isn't enough. After a crash, nobody knows what was missing. Store the work, or use a message queue. That has a price, too: a message can come late or twice, and somebody must run the queue.

In web applications, C# events are rare. The publisher is often a singleton, the listeners are scoped, and that's exactly the leak of lesson 7.

### How generic should it be?

Generic code is right when it's the **same** for all types: a list, a cache, a retry. It's wrong when you find `if (typeof(T) == typeof(Order))` inside. Then you have several methods in one.

Write it for one type first. Make it generic when the second type really comes.

A public library must think earlier. If you add `out` to an interface later, that's usually harmless. If you add a new constraint, the code of your users may not compile any more.

### Exception or result?

Both can be right. What hurts is a mix without a rule. Decide for the team:

- Expected outcomes are results, such as "not found" or "out of stock".
- Broken promises and broken systems are exceptions.
- At the border of the application, one place turns them into answers for the customer.

The price of results: every caller must look at them, and one who forgets it goes on with a wrong state. An exception can't be overlooked so easily.

### Turn on nullability in an old application

An application of ten years can get thousands of warnings at once. Microsoft describes [several ways](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/update-applications/nullable-migration-strategies). This order works well:

1. Leave it off for the project, and put `#nullable enable` at the top of each file that you change.
2. Start with the classes that everybody uses and that use nobody, such as the model.
3. Don't silence warnings with `!`. That turns an open question into a hidden one.
4. When most files are done, switch it on for the project. Then make the warnings errors.

Watch out with Entity Framework Core. A `string` without `?` becomes a required column in the next migration.

### Reflection, a generator or by hand?

Reflection is right for tools that must work with types they don't know. For your own ten classes, simple code is easier to read, and the compiler checks it. If start-up time, trimming or native code matters, prefer a source generator.

### How new should the code be?

C# gets new syntax every year. Not every feature makes your code better.

- Take new syntax if a reader understands the code faster. Switch expressions often do.
- Agree in the team, and put the rules into an `.editorconfig`. Then no review has to discuss them.
- Don't rewrite working code only for the syntax.

### Check your understanding

**Check yourself 34.** A colleague suggests an event `OrderPlaced`, and a listener that charges the credit card. What do you say?

[Answer](#answers-to-chapter-25)

## 26. Preparing for the interview

This chapter helps you to **say** what you now understand. Answer aloud first. Then compare with the points. Questions about the language are mostly questions for seniors. In a staff interview, they're often the way into a bigger one: rules for libraries, for many teams, and for old code. Two of the scenarios go there. Decisions for a whole system aren't covered here.

### What separates the levels

The question: **"What's the difference between a delegate and an event?"**

- **A basic answer** says that an event is used for buttons, and a delegate is a pointer to a method.
- **A senior answer** says that a delegate is a type, and an event is a member that restricts access to one: others can only add and remove. It adds the leak, and what one exception does to the others.
- **A staff answer** also says when an event is the wrong tool: if the work must not get lost, an event in memory isn't enough.

### Say it in one minute

Practise these until they come easily. The points are an outline, so use your own words. Here is how such an answer can sound:

> "A lambda captures variables, not values. The compiler moves the captured variable into a small object, and the lambda and the method share it. So if I change the variable later, the lambda sees the new value. That's why all lambdas of a for loop see the same value, the one after the loop. The price is memory: as long as the lambda lives, everything in that object lives too."

It names the mechanism, a failure and the price. Try the same for the others.

**What is an expression tree, compared with a delegate?**

- A delegate is code: I can call it, but I can't look inside.
- An expression tree is data that describes the code. A library can read it and write SQL from it.
- The same lambda becomes one or the other. The expected type decides.
- The failure: a `Func`, or an `IEnumerable` as the source, and the filter runs in memory. The whole table is loaded.
- The price: not all code can be described, and `Compile()` is expensive, so I keep the result.

**Why generics, and what is variance?**

- Generics: one implementation, checked by the compiler for each type, without casts and boxing.
- Variance: may I use an `IEnumerable<Book>` as an `IEnumerable<Product>`? Yes, because it only gives books out.
- `out` for results, `in` for parameters. A list does both, so it's invariant.
- It works for interfaces and delegates, and only with reference types.
- The failure: arrays allow too much, so a wrong write throws at run time.
- In my own interfaces, I add it when callers need it. The price: `T` can go in one direction only.

**What do nullable reference types guarantee?**

- They're annotations and warnings at compile time. The type doesn't change, and nothing is checked at run time.
- The compiler follows my code. It doesn't see JSON, old libraries, or what is behind a `!`.
- So I still check at the border.
- Some frameworks read the annotations, for example for required columns.
- The price: many warnings in old code, and each `!` hides an open question.

**What happens when an exception is thrown?**

- .NET first searches upwards for a handler, and asks the filters.
- Then it leaves the methods, and the `finally` blocks run. Then comes the `catch` block.
- `throw;` keeps the stack trace. `throw ex;` starts it again.
- I catch where I can act, and otherwise in one place at the border.
- The price: throwing is slow, so I don't use it for everyday results.

**How does an event cause a memory leak?**

- The publisher holds a delegate, and the delegate holds the subscriber.
- If the publisher lives longer, the subscriber stays, and even still reacts.
- The cure is to unsubscribe, usually in `Dispose`, with the same delegate.

### Questions to practise

**1. Delegate versus event: why isn't a public delegate enough?** *They want to see whether you know what is protected, and from whom.*

- With a public delegate, anybody can replace the whole list with `=`, or call it.
- `event` leaves only `+=` and `-=` for others. Even derived classes can't raise it.
- **Follow-up: a subscriber throws. What happens?** The rest isn't called, and the exception goes to the publisher.
- **Follow-up: is an event asynchronous?** No. All run one after another on the thread that raises it.
- **Follow-up: and with an `async` handler?** Then it's `async void`. The publisher doesn't wait for it, and can't catch its later errors.
- See [lesson 6](#6-events-only-the-owner-may-raise-them).

**2. What does a lambda capture?** *They test whether you know the mechanism, or only the loop puzzle.*

- The variable itself, moved into an object of a class that the compiler writes.
- If it uses a field, it captures `this`.
- **Follow-up: `for` and `foreach`, what's the difference?** One variable for all rounds, or a new one in each round.
- **Follow-up: two lambdas in one method, one with a big array?** Today, they share one object if the variables are in the same block. So the small one can keep the big array.
- See [lesson 3](#3-closures-what-does-a-lambda-capture) and [lesson 4](#4-closures-what-a-lambda-keeps-alive).

**3. Expression tree versus delegate: when do you need which?** *They look for real work with a database.*

- To run it: a delegate. To understand it: an expression tree.
- `IQueryable<T>` collects trees for a translator. `IEnumerable<T>` calls delegates in memory.
- **Follow-up: your method returns `IEnumerable<Order>`, and the caller adds a `Where`. Where does it run?** In memory, after all orders are loaded.
- **Follow-up: how does a local variable get into the SQL?** The tree holds the captured variable. Entity Framework Core reads it, and sends a parameter.
- **Follow-up: your filter calls a method of your own. What happens?** It compiles, because it's a valid tree. At run time, Entity Framework Core can't translate it, and throws. In the last `Select`, it would [run it in C#](https://learn.microsoft.com/en-us/ef/core/querying/client-eval) instead.
- See [lesson 8](#8-expression-trees-code-as-data) and [lesson 9](#9-func-or-expression-which-for-queries).

**4. Why can't I pass a `List<Book>` where a `List<Product>` is expected?** *They want the reason, and not the word "invariant".*

- Because the method could add a helmet to it.
- **Follow-up: and an array?** The compiler allows it. The write then fails at run time with an `ArrayTypeMismatchException`.
- **Follow-up: how do you change the method so that it works?** If it only reads, take an `IEnumerable<Product>` or an `IReadOnlyList<Product>`. Both are covariant.
- See [lesson 12](#12-variance-is-a-book-list-a-product-list).

**5. When is a generic method better than a parameter with an interface?** *They look for judgment, not for a love of generics.*

- When the type connects something, for example the parameter and the result.
- When boxing of structs matters.
- **Follow-up: when not?** If `T` appears only once, or if the code asks for the type of `T`.
- See [lesson 11](#11-generic-constraints-what-may-i-do-with-t).

**6. Your project has no nullable warnings. Is it safe from null?** *They test the border between compile time and run time.*

- No. JSON, databases, old libraries, arrays, default structs and `!` can all bring in a `null`.
- **Follow-up: what do you do about it?** Real checks at the border. Inside, trust the annotations.
- **Follow-up: `int?` and `string?`, is it the same idea?** No. `int?` is a type of its own at run time.
- See [lesson 14](#14-nullable-reference-types-can-this-be-null).

**7. `throw` or `throw ex`? And what does a filter add?** *They check whether you have read stack traces.*

- `throw;` keeps the trace. `throw ex;` starts it at this line.
- A filter with `when` decides before `finally` blocks run. If it says no, the search simply goes on.
- **Follow-up: when do you write your own exception class?** When somebody catches it and does something different.
- **Follow-up: does `finally` always run?** Not if the process is killed, or ends with `Environment.Exit`. Without any handler, it isn't promised.
- See [lesson 17](#17-exceptions-when-something-goes-wrong) and [lesson 18](#18-custom-exceptions-when-to-write-one).

**8. An iterator checks its argument in the first line. When does the caller get the error?** *They test delayed execution.*

- At the first step of the loop, and not at the call.
- **Follow-up: how do you change that?** A normal method checks, and returns the result of a private iterator.
- See [lesson 20](#20-iterators-one-by-one-with-yield-return).

**9. An extension method and a method of the class have the same signature. Which one runs?** *They ask who decides: the compiler or the runtime.*

- The one of the class. The compiler looks for an extension only if no method of the class fits the call.
- **Follow-up: is an extension method polymorphic?** No. The type in the source code decides.
- See [lesson 13](#13-extension-methods-extend-any-type).

**10. Would you write a `_` arm in a switch over an enum?** *They want to know who finds the gap: the compiler or the customer.*

- Only if "all others" is really the meaning. A new value then gets this answer, silently.
- Without it, the compiler warns with `CS8509`, and the program throws if nobody listened.
- **Follow-up: when is a virtual method better than a switch?** When new kinds come often, and the operations stay the same.
- See [lesson 16](#16-pattern-matching-ask-about-the-shape).

**11. A product is out of stock. Exception or result?** *They look for a rule, and for its price.*

- It's an expected outcome, and the caller must decide something. So a result fits well.
- An exception is right if the work can't go on, and this method can't solve it. It's slow, but hard to overlook.
- **Follow-up: where do you catch?** Where I can act. The rest goes to one place at the border, which logs it once.
- See [lesson 18](#18-custom-exceptions-when-to-write-one) and [chapter 25](#exception-or-result).

### Scenarios

**1. The server that needs a restart.** *Senior.* Every four days, your API runs out of memory. Somebody has already set up a restart each night. What do you do?

- The restart hides the problem. But keep it until the cause is found.
- Take two memory dumps, some hours apart, and compare which type grows.
- Ask who holds one of these objects. A delegate in the chain means an event or a stored lambda.
- Fix the owner: unsubscribe in `Dispose`, or remove the event.
- See [problem 1](#problem-1-memory-that-only-grows).

**2. The flexible repository.** *Senior.* A colleague shows a new base class: `List<T> Find(Func<T, bool> filter)`, for all tables. "Generic, and everybody can filter as they like." What do you say?

- Every search loads the whole table. In the test with 20 rows, nobody notices.
- With `Expression<Func<T, bool>>`, the filter reaches the database. But then some filters fail at run time, because they can't be translated.
- Ask what the class is for. If callers can write any filter, nobody knows which queries exist, and which indexes they need. A few methods with names may be the better design.
- Suggest a test that looks at the SQL.
- See [lesson 9](#9-func-or-expression-which-for-queries).

**3. The shared library.** *Staff.* Twenty teams use your NuGet package. You want to switch on nullable reference types, and add a new case to a public `enum`. What can break?

- The runtime ignores annotations. But Entity Framework Core, MVC and a strict serializer read them. So annotated model classes can change behaviour for the teams that use them.
- Teams that treat warnings as errors get a build that fails. Announce it, and use a new major version if many are affected.
- Correct annotations matter more than fast ones. A wrong `string` makes twenty teams remove their checks.
- Keep the checks with `ThrowIfNull` in public methods. Not every caller uses the feature.
- The new case hides in other people's switches. With `_`, it gets the general answer, without a message. Without `_`, the build warns, and a program that ignores the warning throws. Say so in the release notes.
- **The decision:** two separate releases, so that nobody has to solve both at once. First the annotations, with one team that tries them. Then the new case.
- An old program that receives an unknown value should stop this one order and report it. It shouldn't guess. So the programs that read the value are updated first, and the one that sends it comes last.
- See [lesson 15](#15-nullable-attributes-promises-about-null) and [lesson 16](#16-pattern-matching-ask-about-the-shape).

**4. Ten years without question marks.** *Staff.* An application with 40 projects and five teams has never used nullable reference types. The first try gave 9,000 warnings. What is your plan?

- Say what you want to gain: fewer null errors at run time. Look first at where they come from today. If most come from outside, checks at the border help sooner.
- Go from the inside to the outside: first the projects that others use, such as the model. A file that is touched gets `#nullable enable`.
- Forbid two things: a `!` without a reason, and turning warnings off for a whole project. New projects start with everything on.
- Make the warnings errors as soon as a project is clean. Otherwise they come back.
- Watch the database model: required columns can appear in the next migration.
- See [chapter 25](#turn-on-nullability-in-an-old-application).

### From your own work

For each story, also say what you chose, what you gave up, and how you knew that it worked.

- Tell of a memory problem. What held the objects, and how did you find it?
- Tell of a place where you chose between an event, a direct call and a message. What would have happened after a crash?
- Tell of an error that took long to find, because the log said the wrong thing. What did you change afterwards?

### You are ready when you can

- say who holds whom between a publisher and a subscriber
- explain why the same lambda can become SQL or code
- name three ways in which a `null` gets into a `string`
- say in which order a filter, `finally` and `catch` run
- decide between a delegate, an interface, an event and a message

## 27. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. The first hands over the method, and `PrintPrice` calls it. The second calls it at once and hands over the result, a number. It doesn't compile, because `PrintPrice` expects a method.
2. No. The delegate remembers the object on which it must call the method. As long as the list holds the delegate, the voucher stays.

### Answers to lesson 2

3. That's wrong. The compiler turns the lambda into a normal method. Creating the delegate can cost a little memory, and the call goes through the delegate. Nothing is interpreted.

### Answers to lesson 3

4. Yes. Both have captured the same variable, and not a copy.
5. Copy it into a new variable that nobody changes: `int fixedDiscount = discount;`, and use this one in the lambda.

### Answers to lesson 4

6. The whole page object, with the picture. `_customerId` means `this._customerId`, so the lambda captures the object. If you copy the number into a local variable first, only the number is held.

### Answers to lesson 5

7. Once. `-=` removes one entry, the last one that fits.
8. The stock and the label. The mail was sent, but the stock wasn't reduced, and no label was printed. The customer has a mail for an order that nobody packs. This shows that such steps need more than a list of methods.

### Answers to lesson 6

9. The order is saved, because that came first. But the exception goes from the subscriber to `PlaceOrder`, and on to its caller. It looks as if the order had failed. The customer may order again.
10. Three seconds. The subscribers run on the same thread, and `PlaceOrder` returns only when all are done.

### Answers to lesson 7

11. The memory grows with each request, and never falls. The singleton holds every service of every past request. Each time the event is raised, all of them are called, so it also gets slower and slower. Services that are already disposed are called too, and they may throw.

### Answers to lesson 8

12. A `Func` is compiled code. The names, the operators and the structure of the expression aren't there any more in a form that it could ask for.
13. A `MemberExpression`, and not a constant. The captured variable is a field of the closure object. We looked: the member was a field called `limit`. Our translator would write `Price < limit`, and that's wrong SQL. A real one reads the value of the field, and sends it as a parameter.

### Answers to lesson 9

14. The page gets slower with each new order, because all orders are loaded each time. Look at the SQL: it has no `WHERE`. The parameter must be an `Expression`.

### Answers to lesson 10

15. The second pair. `int` and `decimal` are value types, so each gets code of its own. `Order` and `Customer` are reference types and share it.

### Answers to lesson 11

16. No. `T` appears only once and connects nothing. `void Save(IOrder item)` does the same and is easier to read. There's one exception: if the method needs to know the exact type, for example for a serializer.

### Answers to lesson 12

17. Yes. `IComparer<in T>` is contravariant. Whoever can compare any two products can compare two books.
18. It uses `T` in both ways: `Add(T item)` takes one in, and the indexer gives one out. With either word, one of the two would be unsafe.

### Answers to lesson 13

19. No. It's a static method of another class, so it sees only what other classes can see.
20. The method of the class. Every object has a `ToString()` without parameters, and a method of the type always wins. Your extension is never called this way.

### Answers to lesson 14

21. Yes. Data from outside, such as JSON. A `!` that is wrong. A new array of strings, or a default struct. Old libraries without annotations.
22. One. We compared the two types at run time, and they were the same. The question mark isn't part of the type.

### Answers to lesson 15

23. Each `!` is a place where somebody knew better than the compiler, or was in a hurry. Look for groups: often, one method without a contract causes fifty of them. Fix its signature with an attribute, and they can go. The rest needs a real check, or a reason in a comment.

### Answers to lesson 16

24. It compiles, because an order can match one arm and not the other. An express order of 120 euros is now free, and no longer costs 15.
25. When new kinds come often, and the operations stay the same. Then each new class brings its own method, and nothing else changes. A `switch` is better when the kinds are fixed, and new operations come often.

### Answers to lesson 17

26. It doesn't compile: `CS0160`. The first block already takes everything, so the second could never be reached. Write the special one first.
27. Nobody learns that something failed, so wrong or missing data is found much later. And it hides all errors, also those that you didn't think of, such as a mistake in your own code. Catch only what you expect, and write it to the log.

### Answers to lesson 18

28. The same error several times, with slightly different texts. It looks like several problems. Log it once, where it's handled.

### Answers to lesson 19

29. Nothing. The attribute is stored, but nobody reads it. In ASP.NET Core, the framework reads such attributes for the parameters of an endpoint or an action, if validation is active. For your own method calls, nobody does.

### Answers to lesson 20

30. The method returns at once, and its `using` closes the connection. The iterator starts only in the caller's loop, and then the connection is already closed. Put the `using` into the iterator, or read everything into a list first.

### Answers to lesson 21

31. No. `using` can only close an object that it has received. The constructor threw, so there's no object. The constructor must close the first file itself, in a `catch` block, before it throws again.

### Answers to lesson 22

32. The new data. It's a window, and not a copy. If you need the old data, copy it, for example with `ToArray()`. This is why you must know who owns the buffer.

### Answers to lesson 23

33. The two have nothing in common. With `var`, the compiler knows the exact type, and checks everything. You only don't write it. With `dynamic`, it checks nothing.

### Answers to chapter 25

34. Not here. If the card can't be charged, the order isn't valid. So it's a part of the work, and not an announcement. With an event, nobody sees in `PlaceOrder` that money moves. An earlier listener that fails would prevent the payment. Call it directly, and raise the event afterwards.

## 28. Brush up

Everything on a few pages. Each point leads to its lesson.

### Delegates, lambdas and events

- **A delegate** is a type-safe object that refers to a method, and to the object on which to call it. So it keeps that object alive. ([Lesson 1](#1-delegates-hand-over-a-method))
- **A lambda** is a function without a name. The compiler converts it to a delegate or to an expression tree, whichever is expected. ([Lesson 2](#2-lambdas-a-method-without-a-name))
- **It captures variables, not values.** The compiler moves them into an object that the method and the lambda share. A change is seen by both. ([Lesson 3](#3-closures-what-does-a-lambda-capture))
- **A `for` loop has one variable** for all rounds, and a `foreach` loop has a new one in each round. ([Experiment 2](#experiment-2-three-mails))
- **A stored lambda holds its whole closure.** If it uses a field, it holds `this`. ([Lesson 4](#4-closures-what-a-lambda-keeps-alive))
- **A multicast delegate** calls several methods in order. An exception stops the rest. Only the last result is returned. ([Lesson 5](#5-multicast-delegates-several-methods))
- **An event** lets others only add and remove. Only the declaring class can raise it. Inside, it's a private delegate field with `add` and `remove`. Without subscribers it's `null`, so raise it with `?.Invoke`. ([Lesson 6](#6-events-only-the-owner-may-raise-them))
- **Raising an event is a normal call:** all subscribers run one after another on the same thread. An `async` handler is `async void`, so its later errors can't be caught by the publisher. ([Lesson 6](#if-a-listener-needs-time))
- **The publisher holds the subscriber.** If the publisher lives longer and nobody unsubscribes, that's a leak. `-=` needs the same delegate, and is silent if it finds nothing. ([Lesson 7](#7-event-leaks-objects-kept-alive))

### Expression trees

- **An expression tree** describes code as data. A library can read it, translate it, or compile it. ([Lesson 8](#8-expression-trees-code-as-data))
- **`Func` in front of a database query** loads the whole table. `Expression<Func<...>>` becomes a `WHERE`. ([Experiment 8](#experiment-8-10000-products))
- **The source counts, too:** `Where` on an `IQueryable<T>` goes to the database, and on an `IEnumerable<T>` it runs in memory. ([Lesson 9](#the-same-mistake-without-a-func))
- A tree can't hold everything: no statement body, no `?.`, no patterns. A call to your own method compiles, but Entity Framework Core usually can't translate it in a filter. ([Lesson 9](#what-a-tree-cant-hold))
- `Compile()` is expensive, so keep the delegate. ([Lesson 9](#compile-is-expensive))

### Generics and variance

- **Generics:** one implementation, checked for each type, without casts and boxing. Each closed type has its own static fields. Each value type gets machine code of its own, and reference types share it. ([Lesson 10](#10-generics-one-class-for-many-types))
- **A constraint**, such as `where T : IHasPrice`, limits the caller, and in return allows the method to do more with `T`. Use a type parameter if it connects something. ([Lesson 11](#11-generic-constraints-what-may-i-do-with-t))
- **`out`, covariance:** `T` only as a result. `IEnumerable<Book>` works as `IEnumerable<Product>`. ([Lesson 12](#reading-is-safe))
- **`in`, contravariance:** `T` only as a parameter. `Action<Product>` works as `Action<Book>`. ([Lesson 12](#the-other-direction))
- Both work only for interfaces and delegates, and only with reference types. `List<T>` is invariant, because somebody could add a wrong object. ([Lesson 12](#three-limits))
- Arrays of reference types are covariant, and a wrong write fails at run time. ([Experiment 10](#experiment-10-a-helmet-among-books))

### Null, patterns and extension methods

- **Nullable reference types** are annotations and warnings at compile time. No other type, no check at run time. `int?` is different: it's `Nullable<int>`. ([Lesson 14](#14-nullable-reference-types-can-this-be-null))
- **`null` still comes in** through JSON, databases, old libraries, new arrays, default structs and `!`. Check at the border with `ThrowIfNull`, `required` and `RespectNullableAnnotations`, which misses a `null` inside a list. ([Lesson 15](#at-the-border-check-for-real))
- **`[NotNullWhen(true)]`** and its relatives tell the compiler what a method promises. ([Lesson 15](#15-nullable-attributes-promises-about-null))
- **A switch expression** takes the first arm that matches. If none does, it throws. The arm `_` also takes values that don't exist yet, so the compiler can't warn you. ([Lesson 16](#16-pattern-matching-ask-about-the-shape))
- **An extension method** is a static method with nicer spelling. The compiler chooses it by the declared type, and a method of the class wins if it fits the call. ([Lesson 13](#13-extension-methods-extend-any-type))

### Exceptions and cleaning up

- **The order:** search for a handler, with filters, then `finally` on the way, then `catch`. ([Experiment 14](#experiment-14-an-exception-on-its-way))
- **`throw;`** keeps the stack trace. `throw ex;` starts it again. ([Experiment 15](#experiment-15-throw-or-throw-ex))
- **`finally` doesn't always run:** not if the process is killed, or ends with `Environment.Exit`. ([Lesson 17](#does-finally-always-run))
- **Throwing is expensive,** so it isn't for everyday results. Catch where you can act, and the rest in one place at the border. ([Lesson 18](#where-to-catch))
- **Your own exception class** is worth it if somebody catches it and acts differently. Give it data, and keep the inner exception. ([Lesson 18](#18-custom-exceptions-when-to-write-one))
- **`using`** becomes `try` and `finally`. The last one opened is closed first. If `Dispose` throws, it hides the first error. ([Lesson 21](#21-idisposable-and-using-clean-up-safely))
- **Whoever creates it, closes it.** If closing must wait for something, use `await using`. ([Lesson 21](#who-closes-it))

### Good to know

- **An attribute** is only a note. Somebody must read it, usually with reflection. ([Lesson 19](#19-attributes-and-reflection))
- **An iterator** runs only while somebody asks. Its checks come late, and each loop starts it again. ([Lesson 20](#20-iterators-one-by-one-with-yield-return))
- **`Span<T>`** is a window onto memory, without a copy. It can't be a field of a class, be captured, or be kept over an `await`. `Memory<T>` can. ([Lesson 22](#22-span-a-window-instead-of-a-copy))
- **`dynamic`** moves the check to run time. A typing mistake becomes a `RuntimeBinderException`, and extension methods aren't found. ([Lesson 23](#23-dynamic-ask-at-run-time))

### Which one do I choose?

The reasons are in [chapter 25](#25-decisions-about-design).

| Situation | Choice |
| --- | --- |
| I need one piece of behaviour from the caller | A delegate |
| I need several methods that belong together | An interface |
| I tell others something, and don't need them | An event |
| The work belongs to the operation | A direct call |
| It must happen, but can happen later | A stored job or a message |
| An expected outcome that the caller must handle | A result |
| The work can't go on | An exception |
| My interface only returns `T`, or only takes it | `out`, or `in`, if callers need it |

### Easy to mix up

These pairs come from lessons [3](#3-closures-what-does-a-lambda-capture), [6](#delegate-or-event), [8](#side-by-side), [12](#12-variance-is-a-book-list-a-product-list), [14](#string-is-not-like-int) and [23](#three-words-that-sound-alike).

| This | Is not this |
| --- | --- |
| Delegate: a type, an object that you can call | Event: a member that protects a delegate |
| `Func`: code that runs | `Expression`: a description of code |
| Captured: the variable is shared | Copied: the value is fixed |
| Covariance: results, `out` | Contravariance: parameters, `in` |
| `string?`: a note for the compiler | `int?`: a type of its own |
| `var`: the compiler knows the type | `dynamic`: nobody knows it before run time |

### What happens if ...

- **... one of three subscribers throws?** Those before it have run. Those after it don't. The exception goes to the publisher. ([Experiment 4](#experiment-4-the-second-one-fails))
- **... you unsubscribe with a second lambda that looks the same?** In our run, nothing: the first stayed. The specification doesn't promise either result, so keep the delegate in a variable. ([Experiment 6](#experiment-6-remove-a-lambda))
- **... a new enum value meets an old switch?** With `_`, it gets the general answer, without a message. Without `_`, you get a warning, and an exception at run time. ([Experiment 13](#experiment-13-a-new-status))
- **... JSON has a `null` for a `string` property?** By default, `System.Text.Json` writes it into the property. ([Experiment 12](#experiment-12-null-from-outside))
- **... an iterator is left with `break`?** `foreach` disposes of it, and its `finally` runs. ([Experiment 17](#experiment-17-who-runs-when))

### One sentence for the interview

"For each language feature, I ask who does the check, the compiler or the running program, and what the feature keeps alive."

## 29. Sources

- Delegates and events: [delegate patterns](https://learn.microsoft.com/en-us/dotnet/csharp/delegates-patterns), [delegates and events compared](https://learn.microsoft.com/en-us/dotnet/csharp/distinguish-delegates-events) and [Delegate.Remove](https://learn.microsoft.com/en-us/dotnet/api/system.delegate.remove)
- Lambdas: [lambda expressions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions) and [the C# specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/expressions#122262-captured-outer-variables)
- Expression trees: [overview and limits](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/), [running them](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/expression-trees-execution) and [what Entity Framework Core translates](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
- Generics and extensions: [at run time](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/generics-in-the-run-time), [constraints](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters), [variance](https://learn.microsoft.com/en-us/dotnet/standard/generics/covariance-and-contravariance) and [extension members](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods)
- Null: [nullable reference types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-reference-types), [the attributes](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/attributes/nullable-analysis) and [migration](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/update-applications/nullable-migration-strategies)
- Patterns and exceptions: [patterns](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns), [the switch expression](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression), [the exception statements](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/exception-handling-statements) and [best practices](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions)
- More: [attributes and reflection](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/), [yield](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield), [Dispose](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/implementing-dispose), [ref struct types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct) and [dynamic](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/interop/using-type-dynamic)
- Versions: [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) and [C# 15](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15)

**How the experiments were run.** In December 2026, with the C# 14 compiler of the .NET SDK 10.0.402, on .NET 10.0.13, optimised, under Windows 11. Each program was compiled and run as its own process. The database was SQLite with Entity Framework Core 10. A script copied code and output into the guide. We removed file paths, and shortened some output of Entity Framework Core. The compiler messages come from small programs with the same mistake.

**How reliable the numbers are.** Times and memory are from one computer, and each measurement ran two or three times. Read them as a comparison, and not as a benchmark.

**What was not run.** Everything about C# 15, `dotnet-dump`, trimming, source generators, ASP.NET Core and weak events. That comes from the documentation. Short snippets without output only show the idea.

**What is opinion.** Chapters 25 and 26, and everything marked "Recommendation". This guide was written with the help of Claude, an AI assistant.
