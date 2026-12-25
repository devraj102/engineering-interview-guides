# Object-Oriented Programming in C#

*Small lessons, one idea at a time: understand it, use it in real code, and explain it*

Last updated: 24 December 2026

This guide teaches the building blocks of object-oriented programming in C#: classes, structs, records, encapsulation, equality, immutability, inheritance, interfaces and polymorphism. It starts with one shopping cart, and ends with decisions about design. Each lesson has one main idea and a small example from an online shop. You should be able to read simple C# code. Nothing else is needed.

It describes .NET 10 with C# 14. .NET 11 with C# 15 came out in November 2026. What it adds to this topic is in [lesson 20](#20-sealed-and-nested-types).

**How sure is a statement?** Where it matters, the text says so:

- **Documented:** Microsoft's documentation says it.
- **Implementation detail:** true for the version that we name. It may change.
- **Recommendation:** engineering judgment. Good developers may disagree.

All printed output comes from real runs. Before a result, you are asked to predict it. Take a moment to do it.

Coming back before an interview? Go to [Brush up](#25-brush-up). It takes about 15 minutes.

<!-- toc -->

- [1. Classes and objects](#1-classes-and-objects)
- [2. Encapsulation: an object protects its data](#2-encapsulation-an-object-protects-its-data)
- [3. Access modifiers: who may use this?](#3-access-modifiers-who-may-use-this)
- [4. Constructors: objects that start out valid](#4-constructors-objects-that-start-out-valid)
  - [Experiment 1: the birth of an object](#experiment-1-the-birth-of-an-object)
- [5. init and required: set once, never forget](#5-init-and-required-set-once-never-forget)
- [6. Value and reference types: what is copied?](#6-value-and-reference-types-what-is-copied)
  - [Experiment 2: change the copy](#experiment-2-change-the-copy)
- [7. Parameters: give an object to a method](#7-parameters-give-an-object-to-a-method)
- [8. Structs: when, and what to watch for](#8-structs-when-and-what-to-watch-for)
  - [Experiment 3: three visits](#experiment-3-three-visits)
- [9. Equality: same object or same content?](#9-equality-same-object-or-same-content)
- [10. Hash codes: objects as keys in a dictionary](#10-hash-codes-objects-as-keys-in-a-dictionary)
  - [Experiment 4: a key that nobody finds](#experiment-4-a-key-that-nobody-finds)
  - [Experiment 5: a key that changes](#experiment-5-a-key-that-changes)
- [11. Records: types that compare by content](#11-records-types-that-compare-by-content)
  - [Experiment 6: a copy that isn't complete](#experiment-6-a-copy-that-isnt-complete)
- [12. Immutability: objects that never change](#12-immutability-objects-that-never-change)
  - [Experiment 7: who sees the new item?](#experiment-7-who-sees-the-new-item)
- [13. Object lifetime: when is an object removed?](#13-object-lifetime-when-is-an-object-removed)
- [14. Static members: one for the whole class](#14-static-members-one-for-the-whole-class)
- [15. Inheritance: build one class on another](#15-inheritance-build-one-class-on-another)
- [16. Polymorphism: one call, different behaviour](#16-polymorphism-one-call-different-behaviour)
  - [Experiment 8: two methods, two answers](#experiment-8-two-methods-two-answers)
- [17. Interfaces: one contract, several classes](#17-interfaces-one-contract-several-classes)
- [18. Interface or abstract class?](#18-interface-or-abstract-class)
- [19. Inheritance or composition?](#19-inheritance-or-composition)
  - [Experiment 9: the cart that counts twice](#experiment-9-the-cart-that-counts-twice)
- [20. Sealed and nested types](#20-sealed-and-nested-types)
- [21. Problems from production](#21-problems-from-production)
  - [Problem 1: the entry is there, and nobody finds it](#problem-1-the-entry-is-there-and-nobody-finds-it)
  - [Problem 2: a password in the log](#problem-2-a-password-in-the-log)
  - [Problem 3: the data arrives empty](#problem-3-the-data-arrives-empty)
  - [Problem 4: a value that the constructor forbids](#problem-4-a-value-that-the-constructor-forbids)
  - [Problem 5: one customer sees the data of another](#problem-5-one-customer-sees-the-data-of-another)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [22. Decisions about design](#22-decisions-about-design)
- [23. Preparing for the interview](#23-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [24. Answers](#24-answers)
- [25. Brush up](#25-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [26. Sources](#26-sources)

<!-- /toc -->

## 1. Classes and objects

Anna and Ben are shopping at the same time. Each has a cart with prices in it.

### The problem

We could keep the prices in two lists, and write a method that adds them up. Then the data is in one place, and the code that knows what to do with it is somewhere else. With each new customer, we need another list, and must always give the right list to the right method.

### The solution

Put the data and the code that works with it together:

```csharp
class Program
{
    static void Main()
    {
        var anna = new Cart();                  // one object
        var ben = new Cart();                   // another object

        anna.Add(20);
        anna.Add(15);
        ben.Add(7);

        Console.WriteLine($"Anna pays {anna.Total}");
        Console.WriteLine($"Ben pays {ben.Total}");
    }
}

class Cart
{
    private readonly List<decimal> _prices = new();             // state

    public void Add(decimal price) => _prices.Add(price);       // behaviour

    public decimal Total => _prices.Sum();
}
```

The arrow `=>` is a short form for a member with a single expression. `Total => _prices.Sum()` means: "return the sum".

This is a complete program. It starts in `Main`, and you can copy it into a file and run it with `dotnet run`.

```text
Anna pays 35
Ben pays 7
```

### What happens

`Cart` is a **class**. It's a plan: it says what every cart has and what it can do. Nothing exists yet.

`new Cart()` builds an **object** from the plan. We call it twice, so there are two carts. Each has its own list of prices. That's why Ben doesn't pay for Anna's things.

An object has two sides:

- **State:** what it remembers. Here, that's the list `_prices`.
- **Behaviour:** what it can do. Here, that's `Add` and `Total`.

There is a third thing: **identity**. Two carts with the same prices are still two carts. We'll need this in [lesson 9](#9-equality-same-object-or-same-content).

### The definition

**A class describes state and behaviour. An object is one instance of a class, with its own state.**

### Remember

- One class, many objects.
- The code stands next to the data that it uses.

### Check your understanding

**Check yourself 1.** Anna has 35 euros in her cart. We write `anna = new Cart();`. What is `anna.Total` now, and what happened to the old cart?

[Answer](#answers-to-lesson-1)

## 2. Encapsulation: an object protects its data

The shop has one helmet left. Somebody sells three.

### The problem

```csharp
class Program
{
    static void Main()
    {
        var helmet = new Product();
        helmet.Stock = 1;

        helmet.Stock = helmet.Stock - 3;        // somebody sells three

        Console.WriteLine($"Stock: {helmet.Stock}");
    }
}

class Product
{
    public int Stock;                           // everybody can write it
}
```

```text
Stock: -2
```

Two helmets less than nothing. The program doesn't complain, because `Stock` is only a number that everybody may write.

We could check the number before each sale. But who checks? The web shop, the import at night, the admin page? There are many places, and one of them will forget it.

### The solution

Let the product protect its own stock:

```csharp
class Program
{
    static void Main()
    {
        var helmet = new Product(stock: 1);

        Console.WriteLine($"Sell 3: {helmet.TrySell(3)}");
        Console.WriteLine($"Sell 1: {helmet.TrySell(1)}");
        Console.WriteLine($"Stock: {helmet.Stock}");
    }
}

class Product
{
    public int Stock { get; private set; }      // read: all, write: Product

    public Product(int stock)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stock);
        Stock = stock;
    }

    public bool TrySell(int count)
    {
        if (count <= 0 || count > Stock) return false;
        Stock -= count;
        return true;
    }
}
```

```text
Sell 3: False
Sell 1: True
Stock: 0
```

Everybody can still **read** the stock. But only the code inside `Product` can **write** it, because of `private set`. The compiler enforces this. If other code tries it, we get:

```text
error CS0272: The property or indexer 'Product.Stock' cannot be used in this
  context because the set accessor is inaccessible
```

### What did we win?

There is now one door to the stock: `TrySell`. The check stands at this door, so nobody can forget it.

A rule that must always be true for an object is called an **invariant**. Here it is: "the stock is never negative". The constructor checks it at the start, and `TrySell` keeps it.

Two threads that call `TrySell` at the same moment can still break it, because "check, then change" is two steps. Encapsulation decides **who** may change the state. It doesn't make a class safe for several threads. Inside one program, a `lock` helps. If the shop runs on several servers, the database must decide.

### A property isn't encapsulation

Many classes look like this: `public int Stock { get; set; }`. It's a property and not a field. But everybody can still write any number, so nothing is protected. Such a class is fine for carrying data, for example to a web page. It's then called a **data transfer object** (DTO). It's a bad place for rules.

### The definition

**Encapsulation means that an object controls its own state. Other code can change it only through members that keep the rules.**

### Remember

- Don't ask for the data to change it yourself. Tell the object what you want.
- `private set` lets others look, but not write.

### Check your understanding

**Check yourself 2.** `Order` has the property `public List<string> Items { get; }`, without a `set`. Can other code change the items of an order?

[Answer](#answers-to-lesson-2)

## 3. Access modifiers: who may use this?

`private` and `public` are only two of the choices. All answer one question: **who may use this?** An **assembly** is the file that a project is compiled into, normally a `.dll`. A **derived class** builds on another class. We'll come to it in [lesson 15](#15-inheritance-build-one-class-on-another).

| Modifier | Who may use it |
| --- | --- |
| `private` | Only the same class |
| `private protected` | The class, and derived classes in the same assembly |
| `protected` | The class, and all derived classes |
| `internal` | Everything in the same assembly |
| `protected internal` | The same assembly, **or** a derived class anywhere |
| `public` | Everybody |

*Source: [access modifiers](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/access-modifiers).*

The two double names are easy to mix up. `protected internal` is wide: one of the two conditions is enough. `private protected` is narrow: both must be true.

If you write nothing, a member of a class is `private`, and a class directly in a namespace is `internal`.

### How do you choose?

Start with `private`, and open only what somebody needs. Making a private member public takes a minute. Making a public member private breaks everybody who uses it. In a library for other teams, `internal` says: "This is ours, and we may change it tomorrow."

These modifiers protect your design, and not your secrets. Reflection, the part of .NET that inspects types at run time, can still read private fields.

### Remember

- Start closed, and open when needed.
- Every `public` member is a promise.

### Check your understanding

**Check yourself 3.** A base class in a library has a `private protected` method. You derive from this class in your own application. Can you call the method?

[Answer](#answers-to-lesson-3)

## 4. Constructors: objects that start out valid

In lesson 2, we wrote `new Product(stock: 1)`. The code that ran there is the **constructor**. It has one job: when it's finished, the object is complete and its rules are true.

```csharp
class Product
{
    public int Stock { get; private set; }

    public Product(int stock)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stock);
        Stock = stock;
    }
}
```

Without this constructor, C# gives us an empty one, and `new Product()` works. As soon as we write our own, the empty one is gone. So nobody can create a product and forget the stock.

If the constructor throws an exception, the caller gets no object at all. That's what we want: a wrong product never comes into the program.

### Experiment 1: the birth of an object

**Objective.** See in which order the parts of an object are set.

`WebOrder` is derived from `Order`. That means that a `WebOrder` has everything that an `Order` has, plus something of its own.

```csharp
class Program
{
    static void Main()
    {
        var order = new WebOrder { Note = Log.Step("object initializer") };
    }
}

static class Log
{
    public static string Step(string text)
    {
        Console.WriteLine(text);
        return text;
    }
}

class Order
{
    private string _a = Log.Step("field of Order");

    public Order() => Log.Step("constructor of Order");
}

class WebOrder : Order
{
    private string _b = Log.Step("field of WebOrder");

    public WebOrder() => Log.Step("constructor of WebOrder");

    public string Note { get; set; } = "";
}
```

**Predict.** Five lines are printed. Put them in order. Which comes first: something from `Order`, or something from `WebOrder`?

**Observe.**

```text
field of WebOrder
field of Order
constructor of Order
constructor of WebOrder
object initializer
```

**Explain.**

1. The fields of `WebOrder` get their first values.
2. The fields of `Order` get theirs.
3. The constructor of `Order` runs. The base part is ready.
4. The constructor of `WebOrder` runs. Now the whole object is constructed.
5. The object initializer, the part in `{ }`, sets `Note`. It runs **after** all constructors.

So fields go from the derived class to the base, and constructors go from the base to the derived class.

**Apply.** Step 5 has a consequence. A constructor can't check a value that comes from an object initializer, because it isn't there yet.

### A trap: calling a method that a child replaces

Here the constructor of the base class calls `Preview`, and the derived class decides what `Preview` does:

```csharp
class Program
{
    static void Main()
    {
        var mail = new EmailMessage("anna@example.com");
    }
}

abstract class Message
{
    protected Message()
    {
        Console.WriteLine($"Preview: {Preview()}");     // calls the child
    }

    public abstract string Preview();
}

class EmailMessage : Message
{
    private readonly string _to;

    public EmailMessage(string to) => _to = to;

    public override string Preview() => $"mail to '{_to}'";
}
```

```text
Preview: mail to ''
```

The address is missing. Look at the order again: the constructor of `Message` is step 3, and `_to` is set in step 4. So `Preview` ran in an object that was only half ready.

**Don't call a method from a constructor if a derived class can replace it.** Microsoft has [a rule for this, CA2214](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca2214). It isn't enabled by default.

### A shorter form

Since C# 12, a class can have its parameters directly after its name:

```csharp
class CountingCart(ICart inner)
{
    public void Add(string item) => inner.Add(item);
}
```

This is a **primary constructor**. All methods of the class can use `inner`. Be careful: in a class, `inner` isn't a property, and it isn't readonly. A method could assign something else to it. If that worries you, copy it into a `private readonly` field.

### Remember

- After the constructor, the object must be valid.
- Base first, then derived, then the object initializer.

### Check your understanding

**Check yourself 4.** A colleague wants to check in the constructor that `Note` isn't empty. Callers write `new WebOrder { Note = "gift" }`. What will the check see?

[Answer](#answers-to-lesson-4)

## 5. init and required: set once, never forget

An address has a street, a city and perhaps a note. We could write a constructor with three strings. Then a caller writes `new Address("Leeds", "Mill Road 4", "")`. Did you notice that the city and the street are swapped? The compiler didn't.

### The solution

```csharp
class Program
{
    static void Main()
    {
        var address = new Address
        {
            Street = "Mill Road 4",
            City = "Leeds"
        };

        Console.WriteLine($"{address.Street}, {address.City}, '{address.Note}'");
    }
}

class Address
{
    public required string Street { get; init; }
    public required string City { get; init; }
    public string Note { get; init; } = "";
}
```

```text
Mill Road 4, Leeds, ''
```

Now the caller names each value. Two words do the work:

- **`required`**: the caller must set this when creating the object.
- **`init`**: it can be set only while the object is being created. After that, it's fixed.

What if we forget the city, and try to change the street later? Neither line compiles:

```text
error CS9035: Required member 'Address.City' must be set in the object initializer
  or attribute constructor.
error CS8852: Init-only property or indexer 'Address.Street' can only be assigned
  in an object initializer, or on 'this' or 'base' in an instance constructor or
  an 'init' accessor.
```

### The limits

`required` checks that you **set** the value. It doesn't check that the value makes sense. `City = ""` is fine for the compiler. If a value has a rule, check it in the property or in a constructor. And if a class has both a constructor and `required`, the caller must still set the property. The attribute `[SetsRequiredMembers]` on the constructor changes that, but then the compiler trusts you and checks nothing.

And it's the **compiler** that checks. Code that creates objects in other ways isn't stopped by it. Libraries can look for `required` themselves, and `System.Text.Json` does: if a required property is missing in the JSON, it throws an exception. We'll see it in [chapter 21](#21-problems-from-production).

### Constructor or initializer?

| You have | Use |
| --- | --- |
| Rules that connect several values | A constructor |
| Many plain values, some optional | `required` and `init` |
| Two or three plain values | A record, see [lesson 11](#11-records-types-that-compare-by-content) |

### Remember

- `required`: you must set it. `init`: you can't change it later.
- They are independent. You can use one without the other.

### Check your understanding

**Check yourself 5.** A property is declared as `public required string City { get; set; }`. What does the compiler still allow that `init` would forbid?

[Answer](#answers-to-lesson-5)

## 6. Value and reference types: what is copied?

Here is a question that decides many things in C#: what is **inside** a variable?

### Experiment 2: change the copy

**Objective.** See what `b = a` copies.

The two types below differ in a single word: `class` or `struct`.

```csharp
class Program
{
    static void Main()
    {
        var a = new PointClass { X = 1 };
        var b = a;                              // copies the reference
        b.X = 99;

        var c = new PointStruct { X = 1 };
        var d = c;                              // copies the value
        d.X = 99;

        Console.WriteLine($"class:  a.X = {a.X}, b.X = {b.X}");
        Console.WriteLine($"struct: c.X = {c.X}, d.X = {d.X}");
    }
}

class PointClass { public int X; }

struct PointStruct { public int X; }
```

**Predict.** We only change `b` and `d`. What are `a.X` and `c.X`?

**Observe.**

```text
class:  a.X = 99, b.X = 99
struct: c.X = 1, d.X = 99
```

**Explain.** With the class, `a` changed too. With the struct, `c` stayed the same.

Think of an object as a house. A variable of a class type doesn't contain the house. It contains **a note with the address**. `b = a` copies the note. Now there are two notes, and still one house. If you paint the house through `b`, you see the new colour through `a`.

A variable of a struct type contains **the thing itself**. `d = c` copies all of it. Now there are two things, and they don't know each other.

```mermaid
flowchart TD
    a["a: a note"] --> H["one object: X = 99"]
    b["b: a note"] --> H
    c["c: the value itself, X = 1"]
    d["d: the value itself, X = 99"]
```

*Two notes lead to one object. The two struct values have nothing in common.*

**Apply.** When you see `b = a` in real code, first ask: is this a class or a struct?

### The names

The note is called a **reference**. So a class is a **reference type**, and a struct is a **value type**.

| Reference types | Value types |
| --- | --- |
| `class`, `record`, `interface`, `delegate` | `struct`, `record struct`, `enum` |
| `string`, arrays, `List<T>`, `object` | `int`, `decimal`, `bool`, `DateTime`, `Guid` |

A note can be empty. That's `null`. If you follow an empty note, you get a `NullReferenceException`. A value is always there, so an `int` can't be `null`. For "no number", there is `int?`.

### Isn't it about stack and heap?

Often you hear: "Structs are on the stack, classes are on the heap." That's too simple. Take an `int` that is a field of a class. It's a value type, and it lies inside the object, on the heap. An array of structs is on the heap too.

A better sentence: **a value is stored where its variable is.** For a local variable, that's usually the stack. For a field, it's inside the object that has the field.

For classes, the heap is the normal place. But the runtime may choose another one if nobody can notice: [.NET 10 can put some small arrays on the stack](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/runtime#stack-allocation). That's an implementation detail. The way of copying is the part that your code depends on.

### Remember

- Class: the variable holds a reference. Copying gives a second way to the same object.
- Struct: the variable holds the value. Copying gives a second value.

### Check your understanding

**Check yourself 6.** A struct `Parcel` has the field `List<string> Items`. We write `var second = first;` and then `second.Items.Add("lock");`. Does `first` see the lock?

[Answer](#answers-to-lesson-6)

## 7. Parameters: give an object to a method

What does a method get when we pass a cart to it? Many people answer: "Objects are passed by reference." It's nearly right, and that makes it dangerous.

```csharp
class Program
{
    static void Main()
    {
        var cart = new Cart { Count = 1 };

        Change(cart);
        Console.WriteLine($"after Change:  {cart.Count}");

        Replace(cart);
        Console.WriteLine($"after Replace: {cart.Count}");

        ReplaceByRef(ref cart);
        Console.WriteLine($"after ByRef:   {cart.Count}");
    }

    static void Change(Cart c) => c.Count = 2;

    static void Replace(Cart c) => c = new Cart { Count = 3 };

    static void ReplaceByRef(ref Cart c) => c = new Cart { Count = 4 };
}

class Cart { public int Count; }
```

```text
after Change:  2
after Replace: 2
after ByRef:   4
```

### What happens

1. `Change(cart)` gets a **copy of the note**. Both notes lead to the same cart. The method changes that cart, and we see it: 2.
2. `Replace(cart)` gets a copy of the note, too. It writes a new address on **its own** note. Our note still leads to the old cart, so nothing changes for us: still 2.
3. `ReplaceByRef(ref cart)` gets **our note itself**. When it writes a new address, it's on our note: 4.

### The definition

**By default, C# passes every argument by value: the method gets a copy of the variable. For a class, the variable is a reference, so the reference is copied, and not the object.** ([Documented](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/method-parameters))

A struct is copied as a whole. So a method that changes its struct parameter changes only its own copy.

### Remember

- A method can change your object.
- Without `ref`, it can't make your variable point to another object.

### Check your understanding

**Check yourself 7.** A method receives a `List<int>` and runs `list.Clear(); list = new List<int> { 1 };`. What does the caller's list contain afterwards?

[Answer](#answers-to-lesson-7)

## 8. Structs: when, and what to watch for

If a struct is copied and a class isn't, why do we need structs?

### What a struct can save

We made a million points with two `int` values each, first as a struct and then as a class:

```csharp
class Program
{
    static void Main()
    {
        var before = GC.GetAllocatedBytesForCurrentThread();
        var structs = new PointStruct[1_000_000];
        for (var i = 0; i < structs.Length; i++) structs[i] = new PointStruct(i, i);
        Report("structs", before);

        before = GC.GetAllocatedBytesForCurrentThread();
        var classes = new PointClass[1_000_000];
        for (var i = 0; i < classes.Length; i++) classes[i] = new PointClass(i, i);
        Report("classes", before);

        GC.KeepAlive(structs);
        GC.KeepAlive(classes);
    }

    static void Report(string name, long before)
    {
        var bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Console.WriteLine($"{name}: {bytes / 1_000_000.0:0} MB");
    }
}

readonly struct PointStruct(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;
}

class PointClass(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;
}
```

```text
structs: 8 MB
classes: 32 MB
```

One point has 8 bytes of data. In the array of structs, the points lie side by side, and that's all. In the array of classes, each place holds a reference of 8 bytes. Behind it is an object with 8 bytes of data and 16 bytes that the runtime needs for itself. This was measured on 64-bit .NET 10, and the size of an object is an implementation detail.

The garbage collector, which frees memory, also has more work. It runs more often, and it must follow a million objects as long as they are in use. The array of structs is one object.

### When is a struct right?

Microsoft's [design guidelines](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/choosing-between-class-and-struct) say: avoid a struct, unless all four are true.

1. It stands for **one value**, like a number or a date.
2. It's **small**: under 16 bytes.
3. It's **immutable**: it never changes.
4. It isn't **boxed** often. We'll see what that means below.

Point 2 is a rule of thumb from an old book, and not a hard limit. A `decimal` alone has 16 bytes, and .NET itself has made it a struct. The idea behind the rule is that a big struct is expensive to copy, and it's copied often.

Point 3 is the important one. Let's see why.

### Experiment 3: three visits

**Objective.** See what happens when a struct changes itself.

```csharp
class Program
{
    static void Main()
    {
        var shop = new Shop();

        shop.Visit();
        shop.Visit();
        shop.Visit();

        Console.WriteLine($"visits: {shop.Visits}");
    }
}

class Shop
{
    private readonly Counter _counter;          // a readonly field

    public void Visit() => _counter.Add();

    public int Visits => _counter.Value;
}

struct Counter
{
    public int Value;
    public void Add() => Value++;
}
```

**Predict.** We visit the shop three times. What is printed?

**Observe.**

```text
visits: 0
```

**Explain.** The field is `readonly`, so its value must not change. But `Add` wants to change it. The compiler solves this quietly: it makes a copy, and calls `Add` on the copy. The copy counts to 1 and is thrown away. This happens three times.

There is no error, and we saw no warning about it. If `Counter` were a class, and the field were created with `= new()`, the result would be 3. `readonly` would then protect only the reference.

**Apply.** Write `readonly struct`. Then the compiler refuses every method that tries to change the value, and this trap is gone.

### The same trap in a list

```csharp
class Program
{
    static void Main()
    {
        var lines = new List<Line> { new Line { Quantity = 1 } };

        var line = lines[0];                    // a copy of the struct
        line.Quantity = 5;

        Console.WriteLine($"in the list: {lines[0].Quantity}");

        lines[0] = line;                        // put the copy back
        Console.WriteLine($"in the list: {lines[0].Quantity}");
    }
}

struct Line { public int Quantity; }
```

```text
in the list: 1
in the list: 5
```

`lines[0]` gives us a copy. We changed the copy, and the list doesn't know. If we try it in one step, `lines[0].Quantity = 5`, the compiler helps us:

```text
error CS1612: Cannot modify the return value of 'List<Line>.this[int]' because it
  is not a variable
```

### A struct that nobody constructed

Here the constructor refuses every quantity below 1. Is the struct always valid?

```csharp
class Program
{
    static void Main()
    {
        var one = new Quantity(3);
        var empty = new Quantity();
        var none = default(Quantity);
        var shelf = new Quantity[2];

        Console.WriteLine($"new Quantity(3): {one.Value}");
        Console.WriteLine($"new Quantity():  {empty.Value}");
        Console.WriteLine($"default:         {none.Value}");
        Console.WriteLine($"in an array:     {shelf[0].Value}");
    }
}

readonly struct Quantity
{
    public int Value { get; }

    public Quantity(int value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
        Value = value;
    }
}
```

```text
new Quantity(3): 3
new Quantity():  0
default:         0
in an array:     0
```

No. A struct always has a **default value**, where every field is zero, `false` or `null`. An array is filled with it, and [our constructor doesn't run](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct#struct-initialization-and-default-values). The same is true for `new Quantity()`. A class loses its empty constructor when you write your own (lesson 4). A struct never does. So a struct is a good choice only if "everything is zero" is acceptable. If it isn't, use a class.

### Boxing

What if somebody puts a value into a variable of the type `object`? Such a variable needs a reference. So .NET makes a new object on the heap and copies the value into it. This is called **boxing**.

```csharp
class Program
{
    static void Main()
    {
        int count = 5;
        object box = count;                     // boxing: a copy on the heap

        count = 6;

        Console.WriteLine($"count = {count}, box = {box}");
    }
}
```

```text
count = 6, box = 5
```

The box has its own copy. The same happens when you store a struct in a variable of an **interface** type. One box is cheap. A million boxes in a loop are a million objects.

### Remember

- Struct: small, one value, `readonly`, and valid when all is zero.
- In all other cases, use a class.

### Check your understanding

**Check yourself 8.** A colleague changes the class `Customer`, with 15 properties, into a struct "for speed". Name two things that can go wrong.

[Answer](#answers-to-lesson-8)

## 9. Equality: same object or same content?

Anna's helmet has the code `HELMET-1`. The warehouse list has a `HELMET-1`, too. Is it the same? It depends on the question. "Is it the **same object**?" is one question. "Do they have the **same content**?" is another. C# can answer both, and sometimes the same `==` answers a different one.

```csharp
class Program
{
    static void Main()
    {
        var a = new Sku("HELMET-1");
        var b = new Sku("HELMET-1");
        var c = a;

        Console.WriteLine($"a == b:      {a == b}");
        Console.WriteLine($"a.Equals(b): {a.Equals(b)}");
        Console.WriteLine($"a == c:      {a == c}");

        string s1 = "HELMET-1";
        string s2 = string.Concat("HELMET", "-1");
        Console.WriteLine($"s1 == s2:    {s1 == s2}");
        Console.WriteLine($"same object: {ReferenceEquals(s1, s2)}");

        object o1 = s1, o2 = s2;
        Console.WriteLine($"o1 == o2:    {o1 == o2}");
        Console.WriteLine($"o1.Equals:   {o1.Equals(o2)}");
    }
}

class Sku
{
    public string Code { get; }
    public Sku(string code) => Code = code;
}
```

```text
a == b:      False
a.Equals(b): False
a == c:      True
s1 == s2:    True
same object: False
o1 == o2:    False
o1.Equals:   True
```

### What happens

**`Sku` is a class.** `a` and `b` have the same code, but they are two objects. For a class, `==` and `Equals` compare the addresses by default. So only `a == c` is true. This is **reference equality**: both references lead to the same object.

**`string` is a class, too.** But its authors decided that two texts with the same letters are equal. So `s1 == s2` is true, although `ReferenceEquals` tells us that there are two objects. This is **value equality**: the contents are the same.

**The two lines with `object` are the surprise.** The strings are the same two as before. Why is `o1 == o2` false?

- `==` is chosen by the **compiler**. It looks at the types of the variables. Both are `object`, so it takes the comparison of `object`, which compares references.
- `Equals` is chosen when the program **runs**. It looks at the real object, finds a string, and compares the letters.

### What do you get without doing anything?

| Type | `Equals` compares | `==` compares |
| --- | --- | --- |
| `class` | References | References |
| `struct` | All fields | Doesn't compile |
| `record`, `record struct` | All fields | All fields |
| `string` | The letters | The letters |

For a plain struct, the default `Equals` [may use reflection](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/struct), and that's slow. And `==` gives this error:

```text
error CS0019: Operator '==' cannot be applied to operands of type 'Size' and
  'Size'
```

### Which one do you want?

- A **customer** stays the same after a change of address, and two customers with the same name are two people. Identity counts, usually an ID. This is called an **entity**.
- **20 euros** are 20 euros, whichever they are. The content counts. This is called a **value object**.

### Check your understanding

**Check yourself 9.** Why does `x == y` give `false` in a method with the parameters `object x, object y`, if both contain the number 5?

[Answer](#answers-to-lesson-9)

## 10. Hash codes: objects as keys in a dictionary

We want to look up the stock with a `Sku` object. Two objects with the same code should find the same entry. So we override `Equals`, and compare the codes.

### Experiment 4: a key that nobody finds

**Objective.** See whether `Equals` is enough for a dictionary.

```csharp
#pragma warning disable CS0659            // the compiler warns about this class
class Program
{
    static void Main()
    {
        var stock = new Dictionary<Sku, int>();
        stock[new Sku("HELMET-1")] = 4;

        var same = new Sku("HELMET-1");

        Console.WriteLine($"Equals: {stock.Keys.First().Equals(same)}");
        Console.WriteLine($"found:  {stock.ContainsKey(same)}");
    }
}

class Sku
{
    public string Code { get; }
    public Sku(string code) => Code = code;

    public override bool Equals(object? obj) =>
        obj is Sku other && other.Code == Code;

    // GetHashCode is missing
}
```

**Predict.** `Equals` says that both keys are equal. Does the dictionary find the entry?

**Observe.**

```text
Equals: True
found:  False
```

**Explain.** The dictionary never asked `Equals`. Let's see how it searches.

### How a dictionary finds something

A dictionary with a million entries doesn't compare your key with all of them. It works like a cloakroom with numbered shelves.

1. It asks the key for a number: `GetHashCode()`. This number is the **hash code**.
2. The number decides on which shelf it looks. Such a shelf is called a **bucket**.
3. In this bucket, it looks at the entries with the same hash code, and only those are compared with `Equals`.

We didn't write `GetHashCode`. So we got the version of `object`, which gives different objects different numbers, as a rule. The second `Sku` was sent to another shelf, or found an entry with another number. `Equals` had nothing to do.

The compiler warns about this mistake with `CS0659`. In the example, we turned it off.

### The rule

**If two objects are equal, their hash codes must be equal.** ([Documented](https://learn.microsoft.com/en-us/dotnet/api/system.object.gethashcode))

The other direction isn't true. Two different objects may have the same hash code. This **collision** is allowed, and step 3 sorts it out. Many collisions make the dictionary slow.

Here is a class with both methods:

```csharp
sealed class Sku : IEquatable<Sku>
{
    public string Code { get; }
    public Sku(string code) => Code = code;

    public bool Equals(Sku? other) => other is not null && other.Code == Code;

    public override bool Equals(object? obj) => Equals(obj as Sku);

    public override int GetHashCode() => Code.GetHashCode();
}
```

```text
found:  True
a == b: False
```

The dictionary finds the entry now. But look at the second line: `a == b` is still `False`. `==` doesn't use our `Equals`. If you want it to, you must also write the operators `==` and `!=`. A record does all of this for you, as we'll see in the next lesson.

`IEquatable<Sku>` is an interface for a comparison with the exact type. For a struct, it also avoids boxing. If several fields count, write `HashCode.Combine(Code, Size)`.

The class is `sealed` for a reason. If a derived class compared one more field, `a.Equals(b)` could be true and `b.Equals(a)` false. Equality must give the same answer in both directions.

Never save a hash code in a database. For strings, it's different after each start of the program.

### Experiment 5: a key that changes

**Objective.** See what happens to an entry when its key changes.

This `Sku` is a record, so the compiler writes `Equals` and `GetHashCode` for us. They use `Code`. But this record has a mistake: `Code` can be changed.

```csharp
class Program
{
    static void Main()
    {
        var key = new Sku { Code = "HELMET-1" };
        var stock = new Dictionary<Sku, int> { [key] = 4 };

        key.Code = "HELMET-2";                  // the key changes inside

        var oldCode = new Sku { Code = "HELMET-1" };
        var newCode = new Sku { Code = "HELMET-2" };

        Console.WriteLine($"same object: {stock.ContainsKey(key)}");
        Console.WriteLine($"old code:    {stock.ContainsKey(oldCode)}");
        Console.WriteLine($"new code:    {stock.ContainsKey(newCode)}");
        Console.WriteLine($"entries:     {stock.Count}");
    }
}

record Sku
{
    public required string Code { get; set; }
}
```

**Predict.** There is one entry. Which of the three keys finds it?

**Observe.**

```text
same object: False
old code:    False
new code:    False
entries:     1
```

**Explain.** None of them, although the entry is still there.

1. The entry was stored under the hash code of `HELMET-1`.
2. `key`, and also `newCode`, now have the hash code of `HELMET-2`. The dictionary searches with the wrong number.
3. `oldCode` has the right number and finds the entry. Then `Equals` compares `HELMET-1` with the changed key, `HELMET-2`. They aren't equal.

Even the very object that was used as the key doesn't find it. And the entry stays in memory.

**Apply.** Override `Equals` and `GetHashCode` together. And what counts for them must not change while the object is a key in a dictionary or an element of a `HashSet`. The easy way is a key that can never change: a `string`, an `int`, or a record with `init`.

### What about a customer?

Should a `Customer` compare its `Id`? Often, it's simpler to use the ID itself as the key. If you do override `Equals`, think of a new customer. The database gives the ID only when it's saved. Before that, all new customers have the ID 0, so they are all "equal". After saving, the hash code is different, and that's Experiment 5 again.

### When you can't change the key class

`helmet-1` should find `HELMET-1`, too. We can't change `string`, but we can give the dictionary another way to compare:

```csharp
class Program
{
    static void Main()
    {
        var stock = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        stock["HELMET-1"] = 4;

        Console.WriteLine(stock.ContainsKey("helmet-1"));
    }
}
```

```text
True
```

This is a **comparer**, an `IEqualityComparer<T>`. The dictionary asks it instead of the key.

### Check your understanding

**Check yourself 10.** A colleague writes `public override int GetHashCode() => 1;`. Does a dictionary still find the right entries?

**Check yourself 11.** `Customer` compares only the `Id` in `Equals` and `GetHashCode`. The name changes while the customer is in a `HashSet`. Is that a problem?

[Answers](#answers-to-lesson-10)

## 11. Records: types that compare by content

In the last lesson, we wrote three methods, only to say "compare the code". With five properties, we would have to remember every one of them, and the next developer who adds a sixth, too.

### The solution

```csharp
class Program
{
    static void Main()
    {
        var a = new Money(20, "EUR");
        var b = new Money(20, "EUR");

        Console.WriteLine($"a == b:      {a == b}");
        Console.WriteLine($"same object: {ReferenceEquals(a, b)}");
        Console.WriteLine(a);

        var c = a with { Amount = 25 };
        Console.WriteLine(c);
        Console.WriteLine(a);
    }
}

record Money(decimal Amount, string Currency);
```

```text
a == b:      True
same object: False
Money { Amount = 20, Currency = EUR }
Money { Amount = 25, Currency = EUR }
Money { Amount = 20, Currency = EUR }
```

One line, `record Money(decimal Amount, string Currency);`, gave us all this:

- a constructor, and two properties that can't be changed after creation
- `Equals`, `GetHashCode`, `==` and `!=`, which compare all fields
- a `ToString` that shows the content
- `with`, which makes a changed copy

A `record` is **still a class**. The variable holds a reference, and `b = a` copies the reference. Only the meaning of "equal" is different.

### The definition

**A record is a class or a struct for which the compiler writes value equality, a readable `ToString` and support for copying with `with`.**

### Experiment 6: a copy that isn't complete

**Objective.** See how deep the compiler looks.

```csharp
class Program
{
    static void Main()
    {
        var a = new Order(1, new List<string> { "helmet" });
        var b = new Order(1, new List<string> { "helmet" });
        Console.WriteLine($"a == b: {a == b}");

        var copy = a with { Id = 2 };
        copy.Items.Add("lock");
        Console.WriteLine($"items of a: {string.Join(", ", a.Items)}");
    }
}

record Order(int Id, List<string> Items);
```

**Predict.** Both orders have the ID 1 and one helmet. Are they equal? And does `a` get the lock?

**Observe.**

```text
a == b: False
items of a: helmet, lock
```

**Explain.** Remember the notes with addresses. The property `Items` contains such a note.

- **Equality:** the record asks each field for its own `Equals`. A `List` is a normal class, so it compares references. Two lists are two lists.
- **Copy:** `with` copies all fields, and so it copies the note. Both orders now share one list. This is called a **shallow copy**.

**Apply.** Records work best with simple values and with other records. If a record has a list, equality is probably not what you expect. We'll repair it in [lesson 12](#12-immutability-objects-that-never-change).

### Record struct

`record` alone means `record class`. If you want a value type, write `record struct`:

```csharp
class Program
{
    static void Main()
    {
        var a = new Size(10, 20);
        var b = a;                              // copies the value
        b.Width = 99;                           // allowed: it has a setter

        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(a == new Size(10, 20));

        var p = new Price(5, "EUR");
        Console.WriteLine(p with { Amount = 6 });
    }
}

record struct Size(int Width, int Height);

readonly record struct Price(decimal Amount, string Currency);
```

```text
Size { Width = 10, Height = 20 }
Size { Width = 99, Height = 20 }
True
Price { Amount = 6, Currency = EUR }
```

There's a difference that surprises many people:

| You write | Kind | Properties in the brackets |
| --- | --- | --- |
| `record Money(...)` | Class | Can't change after creation (`init`) |
| `record struct Size(...)` | Struct | **Can change** (`set`) |
| `readonly record struct Price(...)` | Struct | Can't change after creation (`init`) |

*Source: [records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record).*

So if you want a small value type, write `readonly record struct`. All that we said about structs is still true: it's copied, and it has a default value of zeros.

### When not to use a record

- **For entities.** A customer is more than the sum of the fields. Microsoft says that records [aren't appropriate as entity types in Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record#value-equality), because it depends on reference equality.
- **For services** such as `OrderService`. Nobody wants to compare them.
- **For secrets.** `ToString` shows everything. We'll come back to it in [chapter 21](#21-problems-from-production).

### Records and inheritance

A record can derive from another record, but not from a normal class. Two records are equal only if they also have the same type at run time. In our test, a `Discount(10)` wasn't equal to a `Coupon(10, "XMAS")` that is derived from it.

### Remember

- A record is about equality and copying, and not about "never changes".
- `with` copies one level. Lists inside are shared.

### Check your understanding

**Check yourself 12.** You put two equal `Money` records into a `HashSet<Money>`. How many elements does it have?

[Answer](#answers-to-lesson-11)

## 12. Immutability: objects that never change

You give an order to a method that prints an invoice. Afterwards, one item is missing. The method "only wanted to sort something". How can you be sure that this never happens?

### The idea

Make an object that can't be changed after its creation. Then you can give it to anybody. This is called **immutable**.

But how do you add an item to an order that can't change? You make a **new** order:

```csharp
using System.Collections.Immutable;

class Program
{
    static void Main()
    {
        var items = new List<string> { "helmet" };
        var first = new Order(1, items);

        items.Add("bell");                          // the caller's list
        var second = first.Add("lock");             // a new order

        Console.WriteLine($"first:  {string.Join(", ", first.Items)}");
        Console.WriteLine($"second: {string.Join(", ", second.Items)}");
    }
}

sealed class Order
{
    public int Id { get; }
    public ImmutableArray<string> Items { get; }

    public Order(int id, IEnumerable<string> items)
    {
        Id = id;
        Items = items.ToImmutableArray();           // our own copy
    }

    public Order Add(string item) => new(Id, Items.Add(item));
}
```

```text
first:  helmet
second: helmet, lock
```

You know this already: `string` works in the same way. `"abc".ToUpper()` doesn't change the text. It gives you a new one.

### readonly isn't enough

```csharp
class Program
{
    static void Main()
    {
        var order = new Order();
        order.Items.Add("helmet");              // allowed
        Console.WriteLine(order.Items.Count);
    }
}

class Order
{
    public readonly List<string> Items = new();
}
```

```text
1
```

It says `readonly`, and still we can add an item. `readonly` protects **the note, and not the house**. We can't write another address, but we can go to the house and move the furniture. The same is true for `get` without `set`, and for `init`.

### Experiment 7: who sees the new item?

**Objective.** Compare three ways to give a list to others.

```csharp
using System.Collections.Immutable;

class Program
{
    static void Main()
    {
        var list = new List<string> { "helmet" };

        IReadOnlyList<string> sameList = list;
        var wrapper = list.AsReadOnly();
        var copy = list.ToImmutableArray();

        list.Add("lock");

        Console.WriteLine($"IReadOnlyList:  {sameList.Count}");
        Console.WriteLine($"AsReadOnly:     {wrapper.Count}");
        Console.WriteLine($"ImmutableArray: {copy.Length}");
    }
}
```

**Predict.** We add a lock to the original list at the end. Who sees two items?

**Observe.**

```text
IReadOnlyList:  2
AsReadOnly:     2
ImmutableArray: 1
```

**Explain.**

- `IReadOnlyList<string>` is **the same list**, only seen through a smaller window. Whoever has it can't add anything, unless they convert it back to `List<string>`. The owner can still change it.
- `AsReadOnly()` is a wrapper around the same list. Converting it back doesn't help now, but it still shows the owner's changes.
- `ToImmutableArray()` is a copy, and nobody can change it.

**Read-only** means "**you** can't change it". **Immutable** means "**nobody** can change it".

**Apply.** Look at the class `Order` above. The constructor makes its own copy. Without it, the caller's `items.Add("bell")` would have changed our order.

### Immutable doesn't mean equal

Back to the record with a list. Does an immutable list repair its equality? We put an `ImmutableArray` into the record `Filter`, and compare two filters with the same content. The second record, `SafeFilter`, compares the elements itself:

```csharp
sealed record Filter(string Color, ImmutableArray<string> Categories);

sealed record SafeFilter(string Color, ImmutableArray<string> Categories)
{
    public bool Equals(SafeFilter? other) =>
        other is not null
        && Color == other.Color
        && Categories.SequenceEqual(other.Categories);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Color);
        foreach (var category in Categories) hash.Add(category);
        return hash.ToHashCode();
    }
}
```

```text
ImmutableArray inside: False
own Equals:            True
same hash code:        True
```

`ImmutableArray` stops the changes, but it still doesn't compare its elements. These are two different questions: "Can it change?" and "How is it compared?"

So if a record needs a list, you have three choices:

- Write `Equals` and `GetHashCode` yourself, as above. You must then remember each new field.
- Build a simple key from the values, for example one `string`.
- Don't compare such records. For a message or the data of an API, nobody needs it.

### A recipe

1. Properties with `get` or `init` only.
2. The constructor checks all values. If a value has a rule, use `get`, or check it in the `init`. A check only in the constructor can be bypassed, as [problem 4](#problem-4-a-value-that-the-constructor-forbids) shows.
3. Copy lists on the way in, and use immutable collections.
4. Everything inside must be immutable, too.
5. Changes give a new object.
6. Make the class `sealed`, so that no derived class adds something that changes.

### What do you get?

- **It's safe to share.** Several threads can read it without a lock, because nobody writes. The variable that points to it is a different matter: replacing it still needs care.
- **It's a good key** in a dictionary.
- **It stays valid.** If every way into the object checks the rules, they are true for its whole life.

### What does it cost?

Each change makes a new object. For an order, you won't notice it. If you build something in 100,000 steps, use a mutable tool first and make the result immutable at the end. `StringBuilder` does that for `string`.

And some things really change. The stock of a product goes down with every sale. **Recommendation:** make values, messages and settings immutable. Let entities change, but only through methods, as in lesson 2.

### Remember

- Immutable means: all the way down, and for everybody.
- `readonly` protects the reference, and not the object behind it.

### Check your understanding

**Check yourself 13.** A class has only one property: `public IReadOnlyList<string> Tags { get; }`. The constructor writes `Tags = tags;`. Is the class immutable?

[Answer](#answers-to-lesson-12)

## 13. Object lifetime: when is an object removed?

We write `new` many times, but never "delete". So who cleans up?

### Memory: the garbage collector

As long as your program can reach an object, it stays. "Reach" means that there is a way to it: from a local variable that is still used, from a static field, or from another object that is still reachable.

When there is no way left, the object is garbage. Some time later, the **garbage collector** takes the memory back. You don't know when. It runs, for example, when [enough new memory has been used](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals#conditions-for-a-garbage-collection).

This has a consequence. An object that you no longer need, but that is still in a static list, is never cleaned up. That's how memory leaks happen in .NET.

### Everything else: Dispose

The garbage collector knows about memory. It doesn't know that a file is open or that a database connection is waiting. Such things must be given back **at once**, and not "some time later".

For this, there is `IDisposable` with one method, `Dispose`. And there is `using`, which calls it for you:

```csharp
class Program
{
    static void Main()
    {
        using var file = new Receipt("receipt-1");
        file.Write("1 helmet");
        Console.WriteLine("end of Main");
    }
}

sealed class Receipt : IDisposable
{
    private readonly string _name;
    private bool _closed;

    public Receipt(string name)
    {
        _name = name;
        Console.WriteLine($"{_name}: opened");
    }

    public void Write(string line)
    {
        ObjectDisposedException.ThrowIf(_closed, this);
        Console.WriteLine($"{_name}: {line}");
    }

    public void Dispose()
    {
        _closed = true;
        Console.WriteLine($"{_name}: closed");
    }
}
```

```text
receipt-1: opened
receipt-1: 1 helmet
end of Main
receipt-1: closed
```

`Dispose` ran at the end of `Main`, because the variable ended there. It also runs when an exception leaves the method, as long as somebody catches it further up. That's the reason to write `using`, and not `file.Dispose()` in the last line.

### Who must call it?

**Recommendation:** whoever creates the object cleans it up. If you received it from somebody else, it isn't yours. With dependency injection, the container creates the objects, so it also [disposes them](dependency-injection.md).

There is also the **finalizer**, `~Receipt()`. The garbage collector calls it before it takes the memory of the object. You need it only if your class holds something from the operating system directly, and that's very rare.

### Remember

- The garbage collector frees memory, some time after the last way to the object is gone.
- `Dispose` gives back everything else, at a moment that you decide.
- The garbage collector doesn't call `Dispose`.

### Check your understanding

**Check yourself 14.** A method opens a file without `using` and forgets `Dispose`. Nobody else has a reference to it. What happens to the file?

[Answer](#answers-to-lesson-13)

## 14. Static members: one for the whole class

Each order needs a number: 1, 2, 3. Who remembers the last one? It can't be the order, because every order has its own state.

### The solution

Some state belongs to the **class**, and not to an object:

```csharp
class Program
{
    static void Main()
    {
        Console.WriteLine("start");
        var a = new Order();
        var b = new Order();
        Console.WriteLine($"a is number {a.Number}, b is number {b.Number}");
        Console.WriteLine($"created: {Order.Created}");
    }
}

class Order
{
    public static int Created { get; private set; }     // one for the type
    public int Number { get; }                          // one for each object

    static Order() => Console.WriteLine("static constructor runs");

    public Order() => Number = ++Created;
}
```

```text
start
static constructor runs
a is number 1, b is number 2
created: 2
```

`Created` exists once, however many orders there are. `Number` exists once **for each order**.

The **static constructor** prepares the class. The runtime calls it by itself, [at most once](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/static-constructors), before the first use. Look at the output: "start" comes first. If it throws an exception, the class can't be used until the program is restarted.

### Static classes

If a class has no state, it doesn't need objects:

```csharp
class Program
{
    static void Main()
    {
        Console.WriteLine(Vat.Add(100));
    }
}

static class Vat
{
    private const decimal Rate = 0.20m;

    public static decimal Add(decimal net) => net * (1 + Rate);
}
```

```text
120.00
```

You can't write `new Vat()`, and you can't derive from it. This is good for small helpers that take something and give something back. `Math` is such a class.

### The danger

In a web application, all requests share the static fields. We wrote a cart in this way, and two customers used it, one after the other:

```csharp
class Program
{
    static void Main()
    {
        CurrentCart.Items.Add("helmet");        // Anna's request
        CurrentCart.Items.Add("lock");          // Ben's request

        var items = string.Join(", ", CurrentCart.Items);
        Console.WriteLine($"Ben's cart: {items}");
    }
}

static class CurrentCart
{
    public static List<string> Items { get; } = new();
}
```

```text
Ben's cart: helmet, lock
```

Ben gets Anna's helmet. If both come at the same moment, a `List<string>` can also be damaged, because it isn't made for several threads. `++Created` has the same weakness: two threads can get the same number.

There's a second price. Code that calls `Vat.Add` directly is tied to it. In a test, you can't put something else in its place. For a calculation, that's no problem. For something that sends mails or reads the clock, it is. Then use an object behind an interface ([lesson 17](#17-interfaces-one-contract-several-classes)).

### Remember

- Static: one for the whole program.
- Static and unchanging is fine. Static and changing is dangerous.

### Check your understanding

**Check yourself 15.** Your shop runs on three servers. Does the static counter `Created` count all orders?

[Answer](#answers-to-lesson-14)

## 15. Inheritance: build one class on another

The shop delivers parcels. An express delivery is a delivery too, only with a different price. Must we copy the whole class?

### The solution

```csharp
class Program
{
    static void Main()
    {
        var parcel = new ExpressDelivery();
        Console.WriteLine(parcel.Describe());
    }
}

class Delivery
{
    protected decimal BasePrice => 5;

    public virtual decimal Price() => BasePrice;

    public string Describe() => $"{GetType().Name}: {Price()} euros";
}

class ExpressDelivery : Delivery
{
    public override decimal Price() => base.Price() + 4;
}
```

```text
ExpressDelivery: 9 euros
```

`ExpressDelivery` **inherits** from `Delivery`. It gets `Describe` without writing it. `Delivery` is the **base class**, and `ExpressDelivery` is the **derived class**.

New words:

- `virtual`: a derived class **may** replace this method.
- `override`: here is the replacement.
- `base.Price()`: call the version of the base class.
- `protected`: visible for derived classes, but not for others.

Did you notice something? `Describe` stands in the base class and calls `Price()`. But it got 9, the price of the derived class. How does the base class know? That's the next lesson.

### The rules in C#

- A class has exactly one base class. If you name none, it's `object`. That's why every object has `Equals`, `GetHashCode` and `ToString`.
- Methods are **not** virtual by default. The author must allow a replacement.
- Constructors aren't inherited. The derived class has its own, and it calls one of the base class.
- A struct can't have a base class of your choice, but it can implement interfaces.

### When does it fit?

Inheritance says: "An express delivery **is a** delivery." So everywhere where the program expects a delivery, an express delivery must work without surprises. If you must write "not supported" in a derived class, the sentence wasn't true.

### Remember

- The derived class gets everything from the base class, whether it wants it or not.
- `virtual` allows, `override` replaces.

### Check your understanding

**Check yourself 16.** `GiftCard` derives from `Product`, and `Product` has `Weight` and `Ship()`. A gift card is sent by mail. What's wrong?

[Answer](#answers-to-lesson-15)

## 16. Polymorphism: one call, different behaviour

A variable has the type `Delivery`. The object in it is an `ExpressDelivery`. We call a method. Whose version runs?

### Experiment 8: two methods, two answers

**Objective.** See who decides which method runs.

```csharp
class Program
{
    static void Main()
    {
        Delivery d = new ExpressDelivery();                     // A

        Console.WriteLine($"Price: {d.Price()}");               // B
        Console.WriteLine($"Name:  {d.Name()}");                // C
    }
}

class Delivery
{
    public virtual decimal Price() => 5;
    public string Name() => "normal delivery";
}

class ExpressDelivery : Delivery
{
    public override decimal Price() => 9;                       // D
    public new string Name() => "express delivery";             // E
}
```

`Price` is replaced with `override`. `Name` is written again with `new`.

**Predict.** What do the lines B and C print?

**Observe.**

```text
Price: 9
Name:  normal delivery
```

**Explain.** Let's follow it step by step.

1. **A** creates an `ExpressDelivery` object. The variable `d` has the type `Delivery`. The object doesn't change because of that. It's still an `ExpressDelivery`.
2. **B** calls `d.Price()`. The compiler sees that `Price` is `virtual`. So it doesn't choose a version. It writes: "Ask the object when we get there."
3. The program runs and reaches B. The runtime looks at the object, and finds an `ExpressDelivery`. This class has replaced `Price`. The call goes to **D**, and returns 9.
4. **C** calls `d.Name()`. `Name` isn't virtual. The compiler decides now, and it knows only the type of the variable: `Delivery`. It chooses the version of `Delivery`.
5. The program reaches C and runs this version. Nobody asks the object. **E** never runs.

`new` before a method doesn't replace anything. It **hides** the old method. There are now two methods with the same name, and the type of the variable decides. If you write neither `new` nor `override`, you also get hiding, and the compiler warns: `CS0114` if the old method is virtual, `CS0108` if it isn't. Take these warnings seriously. Somebody probably wanted `override`.

**Apply.** If a replaced method doesn't run, look for a missing `virtual` and `override`.

### The definition

**Polymorphism means that one call can run different code, depending on the object. For virtual methods, the runtime chooses by the type of the object, and not by the type of the variable. This choice is called runtime dispatch, or dynamic dispatch.**

### Why is this useful?

`Describe` in the last lesson was written without knowing `ExpressDelivery`. Tomorrow, somebody adds a `BicycleDelivery`, and `Describe` works with it, unchanged. Without polymorphism, we would write `if (type == "express")`, and look for all those places with each new kind.

### How it works inside

Every object on the heap carries a hidden reference to a table for its type, the **method table**. Among other things, it has numbered places for the virtual methods. `ExpressDelivery` has the same places as `Delivery`, but at the place for `Price` there is its own version.

So a virtual call goes: from the object to its table, to the place, to the code. It costs very little. Often, the compiler that creates the machine code can even see which type it must be, and calls the method directly. These are implementation details. Calls through an interface use [another way](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/virtual-stub-dispatch.md), with the same result: the object decides.

### A trap: the parameter doesn't count

Here are two methods with the same name and different parameters. That's called **overloading**:

```csharp
class Program
{
    static void Main()
    {
        Delivery d = new ExpressDelivery();
        new Printer().Print(d);
    }
}

class Delivery { }

class ExpressDelivery : Delivery { }

class Printer
{
    public void Print(Delivery d) => Console.WriteLine("label: normal");

    public void Print(ExpressDelivery d) => Console.WriteLine("label: express");
}
```

```text
label: normal
```

The object is an express delivery, but we get the normal label. Overloads are chosen by the **compiler**, and it knows only the type of the variable. Only the object **before the dot** is asked at run time.

### Remember

- `override`: the object decides, at run time.
- `new` and overloads: the variable decides, at compile time.

### Check your understanding

**Check yourself 17.** We change line A to `ExpressDelivery d = new ExpressDelivery();`. What do B and C print now?

[Answer](#answers-to-lesson-16)

## 17. Interfaces: one contract, several classes

The shop takes cards and gift cards. They have nothing in common inside. One calls a bank, the other changes a number in our database. A common base class would be empty. But the checkout wants to treat both in the same way.

### The solution

Say only **what** must be possible, and not how:

```csharp
class Program
{
    static void Main()
    {
        var payments = new List<IPayment> { new CardPayment(), new GiftCard() };

        foreach (var payment in payments)
            Console.WriteLine(Checkout.Pay(payment, 30));
    }
}

interface IPayment
{
    string Charge(decimal amount);
}

class CardPayment : IPayment
{
    public string Charge(decimal amount) => $"card charged {amount}";
}

class GiftCard : IPayment
{
    public string Charge(decimal amount) => $"gift card reduced by {amount}";
}

static class Checkout
{
    public static string Pay(IPayment payment, decimal amount) =>
        payment.Charge(amount);
}
```

```text
card charged 30
gift card reduced by 30
```

### What happens

1. `IPayment` is a contract: "Whoever signs it has a method `Charge`."
2. `CardPayment` and `GiftCard` sign it. The compiler checks that they really have the method.
3. `Checkout` knows only the contract. At run time, the object decides whose `Charge` runs, as in lesson 16.

So this is polymorphism again, but without a common base class.

### The definition

**An interface is a contract: it says what a type can do. It has no instance fields, and a class can implement many interfaces.**

Interfaces are the clearest form of **abstraction**: the caller sees what matters, and not how it's done. Don't mix it up with encapsulation. Abstraction makes things simple for the caller. Encapsulation protects the state of the object. Together with inheritance and polymorphism, these are the "four pillars" that interviewers ask about.

### Methods with a body

Since C# 8, an interface may contain a default version of a method:

```csharp
class Program
{
    static void Main()
    {
        IPayment payment = new CardPayment();
        Console.WriteLine(payment.Refund(10));
    }
}

interface IPayment
{
    string Charge(decimal amount);

    string Refund(decimal amount) => "refund by hand";      // a default
}

class CardPayment : IPayment                                // no Refund here
{
    public string Charge(decimal amount) => $"card charged {amount}";
}
```

```text
refund by hand
```

Why? Imagine that 50 teams have implemented your `IPayment`. Now you add a method. Without a default version, the code of all 50 no longer compiles. With one, it does.

There's a catch: the class itself doesn't get the method. If the variable has the type `CardPayment`, this happens. We shortened the message:

```text
error CS1061: 'CardPayment' does not contain a definition for 'Refund' ...
```

You reach it [only through the interface](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface#default-interface-members).

### Two interfaces, one name

What if a class implements two interfaces, and both have a method `Show`? One public `Show` serves both. If they need different code, write the name of the interface before the method: `string IScreen.Show() => "screen";`. This is an **explicit implementation**. It can also be reached only through the interface.

### Do you need an interface for every class?

No. An interface is useful if there are several implementations, if a test needs to replace something slow or external, or if two teams want to agree on something. An `IVat` with exactly one `Vat` behind it only gives you one more file to open.

### Remember

- An interface is a promise about behaviour.
- Keep it small. Each member is work for everybody who implements it.

### Check your understanding

**Check yourself 18.** You add a method without a body to a public interface. Who has a problem, and when do they see it?

[Answer](#answers-to-lesson-17)

## 18. Interface or abstract class?

The shop exports orders as CSV, and later as JSON. Each export counts its runs and always follows the same steps. Only the format is different.

With an interface, each export would have to write the counting and the steps again. With a normal base class, somebody could create an "export" without a format. We need something in the middle.

### The solution

```csharp
class Program
{
    static void Main()
    {
        Export export = new CsvExport();
        Console.WriteLine(export.Run(new[] { "helmet", "lock" }));
    }
}

abstract class Export
{
    private int _runs;                                  // shared state

    public string Run(IReadOnlyList<string> rows)       // the fixed steps
    {
        _runs++;
        return $"run {_runs}: {Format(rows)}";
    }

    protected abstract string Format(IReadOnlyList<string> rows);
}

sealed class CsvExport : Export
{
    protected override string Format(IReadOnlyList<string> rows) =>
        string.Join(";", rows);
}
```

```text
run 1: helmet;lock
```

`Export` is an **abstract class**. It has finished parts, such as `Run` and the counter. And it has a gap: `Format` is `abstract`, so each derived class **must** fill it. The compiler checks both sides. If you forget to fill a gap, or try to create the unfinished class, you get errors:

```text
error CS0534: 'JsonExport' does not implement inherited abstract member
  'Export.Format()'
```

```text
error CS0144: Cannot create an instance of the abstract type or interface 'Export'
```

`Run` fixes the steps, and the derived class fills one of them. This pattern has a name: **template method**.

### The comparison

| Question | Interface | Abstract class |
| --- | --- | --- |
| Can it have fields for each object? | No | Yes |
| Can it have a constructor? | No | Yes |
| How many can a class have? | Many | One |
| Can a struct use it? | Yes | No |
| Can it have finished methods? | Yes, as default versions | Yes |
| What does it say? | "**can do** this" | "**is a kind of** this" |

"Only an abstract class can have code" was true before C# 8. If you say it in an interview today, you'll be corrected. The differences that count are **state**, and **one or many**.

### How do you choose?

- Unrelated types with the same ability: an interface.
- Closely related types that share state and steps: an abstract class.
- Both: a small interface for the callers, and an abstract class that helps to implement it. Nobody is forced to use the helper.

**Recommendation:** if you aren't sure, start with an interface. A class has only one place for a base class, and an abstract class takes it.

### Check your understanding

**Check yourself 19.** All payments should write the same log line before they charge. A colleague says: "So we need an abstract class." Do you agree?

[Answer](#answers-to-lesson-18)

## 19. Inheritance or composition?

We want to know how many items are added to carts. Another team has written `Cart`. We derive from it, and count.

### Experiment 9: the cart that counts twice

**Objective.** See what a derived class must know about its base class.

```csharp
class Cart                                          // another team's class
{
    private readonly List<string> _items = new();

    public virtual void Add(string item) => _items.Add(item);

    public virtual void AddMany(params string[] items)
    {
        foreach (var item in items) Add(item);
    }
}

class CountingCart : Cart                           // our class
{
    public int Added { get; private set; }

    public override void Add(string item)
    {
        Added++;
        base.Add(item);
    }

    public override void AddMany(params string[] items)
    {
        Added += items.Length;
        base.AddMany(items);
    }
}
```

We add three things:

```csharp
class Program
{
    static void Main()
    {
        var cart = new CountingCart();
        cart.AddMany("helmet", "lock", "bell");
        Console.WriteLine($"added: {cart.Added}");
    }
}
```

**Predict.** What does `Added` say?

**Observe.**

```text
added: 6
```

**Explain.** Six, for three things. Both methods of ours look right. Follow the calls:

1. Our `AddMany` adds 3 to the counter, and calls `base.AddMany`.
2. The `AddMany` of `Cart` calls `Add` for each item.
3. `Add` is virtual, and the object is a `CountingCart`. So **our** `Add` runs, three times, and counts to 6.

Could we simply not count in `AddMany`? Then the result is right, today. But next month the other team makes `AddMany` faster, so that it no longer calls `Add`. Nothing changes for their users, and we count 0.

Our class depends on **how** `Cart` works inside, although nobody ever promised it. This is called the **fragile base class problem**.

**Apply.** Before you override a method, ask: who calls it, also inside the base class?

### The solution

Don't **be** a cart. **Have** one:

```csharp
interface ICart
{
    void Add(string item);
    void AddMany(params string[] items);
}

class CountingCart(ICart inner) : ICart             // has a cart
{
    public int Added { get; private set; }

    public void Add(string item)
    {
        Added++;
        inner.Add(item);
    }

    public void AddMany(params string[] items)
    {
        Added += items.Length;
        inner.AddMany(items);
    }
}
```

`Cart` stays as it is. It only says `class Cart : ICart` now. We put one into the other: `new CountingCart(new Cart())`. The same three things again:

```text
added: 3
```

When `Cart` calls its own `Add` now, it's really its own. It doesn't know that we exist. We depend only on the contract `ICart`.

This is **composition**: a class uses other objects for its work, instead of inheriting from them. This special form, with the same interface outside and inside, is called a **decorator**.

### What else do we win?

- **Combinations.** Counting, logging and checking can be three small wrappers, which you stack as you like. With inheritance, you would need a class for each combination.
- **Change at run time.** The object inside can be chosen when the program starts, or in a test.
- **A small surface.** You show only what you want. A derived class shows everything of its base class.

### And the price

- You must pass on every method, even those that don't interest you.
- There are more objects, and you must look at one more place to see what happens.
- The wrapper sees only calls that come through it. What `Cart` calls inside stays hidden from it. Here, that was what we wanted.
- A wrapper can hide what the inner object can do.

The last point is easy to miss. Remember the default version of `Refund` in lesson 17. Now a payment is wrapped for logging, and nobody has updated the wrapper:

```csharp
class LoggedPayment(IPayment inner) : IPayment              // not updated yet
{
    public string Charge(decimal amount)
    {
        Console.WriteLine($"log: {amount}");
        return inner.Charge(amount);
    }
}
```

The card itself has a real `Refund`. We ask it directly, and then through the wrapper:

```text
card:   card refunded 10
logged: refund by hand
```

Nothing failed, no warning appeared, and the refund went the wrong way. So when an interface gets a new member, look at all wrappers first.

### So is inheritance bad?

No. It's right if the sentence "is a" is really true, and if the base class was **made** for it. `Export` in lesson 18 is such a case. So are `Exception` and `BackgroundService` in .NET: they belong to somebody else, but their documentation says what you may override. **Recommendation:** use composition to reuse code. Use inheritance to say that something is a kind of something else.

### Remember

- Inheritance ties you to the inside of the base class.
- Composition ties you to its contract.

### Check your understanding

**Check yourself 20.** A colleague derives `OrderList` from `List<Order>`, so that "all the methods are there already". Which rules can `OrderList` no longer protect?

[Answer](#answers-to-lesson-19)

## 20. Sealed and nested types

### Sealed: nobody derives from this

In the last lesson, we saw how hard it is to be a good base class. If a class wasn't planned as one, say so:

```csharp
sealed class Money { }

class Price : Money { }
```

```text
error CS0509: 'Price': cannot derive from sealed type 'Money'
```

You can also close a single method. `public sealed override decimal Price()` means: "I replace it, and after me nobody does."

Why would you do that?

- **It's honest.** You didn't think about derived classes, so you don't promise anything.
- **You stay free.** You can open a sealed class later without breaking anybody. Closing an open one breaks those who derive from it.
- **It can be faster.** The runtime knows that there is no replacement, and can call methods directly. There's [an analyzer rule, CA1852](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1852), that finds internal classes to seal. It's off by default. Don't expect that a user will notice the speed.

The price: a test can't replace a sealed class with a fake one by deriving from it. That's one more reason to put an interface at the borders of your system.

**Recommendation:** make classes `sealed` by default, and open them when you have a reason. Structs and static classes are closed anyway.

### Nested: only I need this

```csharp
class Program
{
    static void Main()
    {
        var order = new Order();
        order.Add("helmet", 2);
        Console.WriteLine(order.Summary());
    }
}

class Order
{
    private readonly List<Line> _lines = new();

    public void Add(string product, int quantity) =>
        _lines.Add(new Line(product, quantity));

    public string Summary() =>
        string.Join(", ", _lines.Select(l => $"{l.Quantity} x {l.Product}"));

    private sealed record Line(string Product, int Quantity);
}
```

```text
2 x helmet
```

Nobody outside needs to know the lines of an order. So `Line` is a private **nested type**: it stands inside `Order`, and we can change it tomorrow. A nested type may use the private members of the class around it, but it doesn't automatically know an **object** of that class. Keep nested types private: Microsoft's guidelines [advise against public ones](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/nested-types).

### New in C# 15: a closed family

A payment is a card, a gift card or an invoice, and nothing else. C# 15 can say this in two ways (we didn't run them):

- `closed`: [a class with this word](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed) can be derived from directly only inside its own assembly.
- `union`: [a type](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union) that is exactly one of several named types.

The compiler then knows the whole list, and can check that a `switch` handles every case.

### Check your understanding

**Check yourself 21.** You publish a library with a public class that isn't sealed. In the next version, you make it `sealed`. Is that a small change?

[Answer](#answers-to-lesson-20)


## 21. Problems from production

Here are five problems as you would meet them: first the sign, then the cause.

### Problem 1: the entry is there, and nobody finds it

**What you see.** A cache in memory grows and grows. The same product is loaded again and again. In the debugger, you can see the entry in the dictionary, but `ContainsKey` says `false`.

**What happens.** Either the key has `Equals` without `GetHashCode`, or the key was changed after it was added ([lesson 10](#10-hash-codes-objects-as-keys-in-a-dictionary)).

**How to confirm it.** Search the build output for `CS0659`. Then look at the class of the key: does a property that counts for equality have a `set`? As a test, print `key.GetHashCode()` when you add the entry and when you search for it.

**The fix.** An immutable key: a `string`, a number, or a record with `init` properties and without lists.

**The price.** If the key must change, you have to remove the entry and add it again.

### Problem 2: a password in the log

**What you see.** A security check finds passwords in the log files.

**The code.** It looks harmless:

```csharp
class Program
{
    static void Main()
    {
        var login = new Login("anna@example.com", "blue-horse-7");
        Console.WriteLine($"Login failed: {login}");
    }
}

record Login(string Email, string Password);
```

```text
Login failed: Login { Email = anna@example.com, Password = blue-horse-7 }
```

**What happens.** A record writes all its public properties in `ToString`. An interpolated string calls `ToString`.

**How to confirm it.** Search for records with names such as `Login`, `Token` or `Card`, and for log lines that write a whole object.

**The fix.** Write your own `ToString` in the record that leaves the secret out. Better, keep the secret in a small type of its own whose `ToString` returns `***`. Then every record that contains it is safe.

**The price.** A little more code. And the passwords that are already in the logs must be treated as stolen.

### Problem 3: the data arrives empty

**What you see.** A developer cleans up a class and makes all setters private. The tests of the class are green. In production, the web API suddenly reads products without a code and with stock 0. There is no error.

**The code.**

```csharp
class PrivateSet
{
    public string Code { get; private set; } = "";
    public int Stock { get; private set; }
}

record WithRecord(string Code, int Stock);

class WithRequired
{
    public required string Code { get; init; }
    public required int Stock { get; init; }
}
```

**What happens.** We read `{ "Code": "HELMET-1", "Stock": 4 }` into the first two classes. Then we left the stock out, and tried the record and the third class:

```text
private set: '', 0
record:      'HELMET-1', 4
no stock:    'HELMET-1', 0
required:    refused, Stock is missing
```

`System.Text.Json` creates the object and then sets the properties from outside. It isn't allowed to use a private setter, so it [skips it](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/immutability). For a record, it uses the constructor, and that works. But look at the line "no stock": if a value is missing, the record silently gets 0. Only [`required`](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/required-properties) turns missing data into an error.

**How to confirm it.** Write a test that turns the object into JSON and back, and compares.

**The fix.** Use a separate, simple type with `required` properties for the data that comes in. Then create your protected object from it, through its constructor. If you must read directly into the class, `[JsonInclude]` allows the private setter.

**The price.** Two classes and a small piece of code between them. In return, the shape of your API and the inside of your model can change separately.

### Problem 4: a value that the constructor forbids

**What you see.** An order with the quantity -5. But the constructor checks it!

**The code.**

```csharp
record Quantity
{
    public int Value { get; init; }

    public Quantity(int value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
        Value = value;
    }
}
```

**What happens.** `with` copies the object and then sets the property. It doesn't call your constructor with the new value:

```csharp
class Example
{
    static void Main()
    {
        var one = new Quantity(1);
        var bad = one with { Value = -5 };      // no error
    }
}
```

There is a second way to such an object. If `Quantity` were a struct, `default(Quantity)` and `new Quantity()` would have the value 0, also without your constructor ([lesson 8](#8-structs-when-and-what-to-watch-for)).

**How to confirm it.** Search for `with {` and for `default` with this type.

**The fix.** Put the check where every way passes: into the property. In C# 14, [`field`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/field) stands for the hidden field behind it:

```csharp
record SafeQuantity
{
    public int Value
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
            field = value;
        }
    }

    public SafeQuantity(int value) => Value = value;
}
```

We tried `with { Value = -5 }` on both:

```text
Quantity:     -5
SafeQuantity: refused
```

You can also write `get` without `init`. Then `with` can't set the property at all.

**The price.** This works for a rule about one value. A rule about two values, such as "the start is before the end", can't be checked in one setter. Then use `get` only, and a method that calls the constructor.

### Problem 5: one customer sees the data of another

**What you see.** Rarely, and only when many people are online, a customer sees a wrong name or a wrong cart. Nobody can repeat it.

**What happens.** Something that belongs to one request is kept in a `static` field, or in an object that all requests share ([lesson 14](#14-static-members-one-for-the-whole-class)).

**How to confirm it.** Search for `static` fields and properties that can change. Then send two requests at once, with different customers.

**The fix.** Keep the data in an object that lives only for this request, and pass it on.

**The price.** You must pass something that was "simply there" before. Take the search seriously, and treat it as a data protection incident.

### From the sign to the cause

| What you see | Look first for |
| --- | --- |
| A dictionary doesn't find its entry | `GetHashCode` is missing, or the key has changed |
| A change is lost without an error | A struct was copied, and the copy was changed |
| A change appears where nobody expected it | Two references to one object, or a shared list |
| An object has impossible values | `with`, `default`, or a public `set` |
| An overridden method doesn't run | `new` instead of `override`, or an overload |
| A `NullReferenceException` in a half-built object | A constructor calls a virtual method |
| Data of another customer | Changing static state |

## 22. Decisions about design

The lessons were about single tools. In a senior interview, the question is usually: which one, and why? These are recommendations, so think about when you would decide differently.

### Class, struct or record?

```mermaid
flowchart TD
    A["Does it have an identity,<br/>or does it do work?"] -->|yes| B["<b>class</b>"]
    A -->|"no: only the content counts"| C["Is it one small value,<br/>and are all zeros valid?"]
    C -->|no| D["<b>sealed record</b>"]
    C -->|yes| E["Are there very many of them?"]
    E -->|no| D
    E -->|yes| F["<b>readonly record struct</b>"]
```

*Two questions lead to most answers: does identity count, and is it really small?*

In our shop:

| Thing | Choice | Reason |
| --- | --- | --- |
| `Order`, `Customer` | `class` | They have an identity and change over time |
| `OrderService`, `CardPayment` | `sealed class` | They do work. Nobody compares them |
| `Address`, `OrderPlaced`, data of an API | `sealed record` | Only the content counts |
| `Point`, `Size` | `readonly record struct` | Small, often thousands of them, and all zeros are fine |

**And money?** Both answers are possible. Money is a value, so it's not a plain class. We used a record class, because `default` would give a struct without a currency. If you calculate with millions of amounts, a `readonly record struct` can be worth it. Then you must decide what an amount without a currency means.

If you hesitate between a record and a struct, take the record. A wrong class costs a little memory. A wrong struct can cost a night of searching.

### Where does a rule belong?

Put a rule into the object that has the data for it. "Stock is never negative" belongs to `Product`. "A gold customer pays no shipping" needs a customer and an order, so it belongs to neither. Give it a small class of its own.

There are two extremes. In one, all classes only have `get; set;`, and all rules are in big services. Then the same rule appears three times. This is called an **anemic domain model**. In the other, `Order` can also save itself, print itself and send mails. Look for the middle: objects protect their own state, and services connect them.

### How deep may a family be?

One level is easy to understand: a base class and its children. With three levels, you jump between four files to find out what happens. If you feel the need for a third level, there are usually two different things that change independently. Then make one of them an object that the other **has**.

### What do you promise to other teams?

As soon as somebody outside uses your type, every change has a price.

| Change | Danger for others |
| --- | --- |
| New method with a body in a class | Low |
| New method without a body in an interface | High: all implementers must change |
| New method with a default version in an interface | Low, but the default must make sense for everybody |
| New `abstract` method in a base class | High: all derived classes must change |
| New `required` property | High: all callers must change |
| Another parameter in a positional record | High: the constructor changes |
| Closing a class with `sealed` | High for those who derive from it |
| Same method, other behaviour | High, and no compiler tells them |

So publish little: `internal` by default, small interfaces, sealed classes. You can always give more later.

And if you must break something? Then do it in steps:

1. Add the new way beside the old one.
2. Mark the old one with `[Obsolete]` and say what to use instead. Everybody who compiles gets a warning.
3. Find out who still uses it, and give them a date.
4. Remove it in a new major version.

For data that travels between services, the order counts, too. If you add a `required` property to a message, a reader with the new version refuses all old messages, as in [problem 3](#problem-3-the-data-arrives-empty). So first add it as optional. When all senders fill it, make it required.

### Is OOP always right?

No. A calculation that takes values and returns a value can be a simple static method. A report can be a query. A script of 50 lines needs no classes of its own. Objects are worth their price when there is state with rules, or behaviour that must be exchangeable.

### Rules for a team

- Fields are `private`. A public `set` needs a reason.
- Values and messages are immutable.
- New classes are `sealed`, until somebody needs a base class.
- No static state that changes.
- The warnings `CS0108`, `CS0114` and `CS0659` are errors in the build.

## 23. Preparing for the interview

This chapter helps you to **say** what you now understand. Answer aloud first. Then compare with the points.

Most questions about this topic are asked at the senior level. At the staff level, they turn into questions about contracts between teams. For a principal, this topic is only the ground on which others stand.

### What separates the levels

The question: **"Interface or abstract class?"**

- **A basic answer** lists the syntax: one has code, the other doesn't. Since C# 8, that's wrong.
- **A senior answer** starts with the purpose: a contract, or a shared unfinished class. It names state and "one or many" as the real differences, and gives an example.
- **A staff answer** adds time: 50 teams depend on this contract. So keep the interface small, put new abilities into a second interface, and plan how an old member is removed.

### Say it in one minute

Practise these six until they come easily. The points are an outline, so use your own words. Here is how such an answer can sound:

> "I ask first whether identity counts. An order stays the same order when it changes, so it's a class. If only the content counts, such as an address or a message, I take a record, because the compiler writes the equality for me. I use a struct only for a small single value that never changes, and when there are many of them, because a struct is copied each time. The danger of a struct is a change that goes into a copy and is lost. The danger of a record is a list inside, because it's compared by reference and shared by `with`."

It names the choice, the reason, the failure and the price. Try the same order for the others. The follow-ups are what usually comes next.

- **Follow-up: your record needs a list and value equality. What now?** An immutable list isn't enough, because it compares by reference. Write `Equals` and `GetHashCode` for the elements, or use a simple key.
- See [lesson 11](#11-records-types-that-compare-by-content), [lesson 12](#immutable-doesnt-mean-equal) and [the decision tree](#class-struct-or-record).

**Interface or abstract class?**

- An interface is a contract. A class can have many, and structs can use them.
- An abstract class is an unfinished class with state, constructors and fixed steps. A class can have only one.
- Default methods in interfaces exist since C# 8, so "code or no code" isn't the difference any more.
- Both together: a small interface for callers, an abstract class as a helper.
- The price: a new member in an interface breaks everybody who implements it, unless it has a default version.
- **Follow-up: why not always use default methods?** They have no state, a class doesn't get them itself, and a wrapper that isn't updated runs the default instead of the real method.
- See [lesson 18](#18-interface-or-abstract-class).

**Inheritance or composition?**

- Inheritance says "is a", and ties you to the inside of the base class.
- Example of a failure: a counter in a derived class counts twice, because the base class calls its own virtual method.
- Composition says "has a", and depends only on a contract. The parts can be combined and replaced.
- The price: more objects, and methods that only pass the call on.
- Inheritance is right for a real "is a", with a base class that was made for it.
- **Follow-up: you derive from framework classes every week. Is that wrong?** No. They were designed and documented for it.
- See [lesson 19](#19-inheritance-or-composition).

**What does immutability mean in practice?**

- Nobody can change the object after its creation. A change gives a new object.
- `readonly` and `init` protect only the reference. A list behind it can still change.
- So: copy lists on the way in, use immutable collections, and check each value on every way in.
- You win: safe sharing between threads, safe keys, and objects that stay valid.
- The price: more objects, so use a builder for many small steps.
- **Follow-up: your constructor checks the value. Is the object always valid?** Not if the property has `init`. An object initializer and `with` set it after the constructor.
- See [lesson 12](#12-immutability-objects-that-never-change).

**How do equality and hashing affect dictionary keys?**

- The hash code chooses the bucket. `Equals` decides inside it.
- Equal objects must have equal hash codes. The other direction isn't needed.
- With `Equals` only, the entry isn't found. If the key changes later, it isn't found either, and it stays in memory.
- Use strings, numbers or immutable records without lists as keys.
- **Follow-up: do you compare entities by ID?** Only with care. A new entity has no ID yet, and its hash code changes when it's saved. Using the ID as the key is simpler.
- **Second follow-up: and if you can't change the class of the key?** Give the dictionary an `IEqualityComparer<T>`, such as `StringComparer.OrdinalIgnoreCase`.
- See [lesson 10](#10-hash-codes-objects-as-keys-in-a-dictionary).

**What is runtime dispatch?**

- For a virtual method, the type of the object decides, at run time.
- For a non-virtual method, a method hidden with `new`, and the choice between overloads, the type of the variable decides, at compile time.
- Inside, the object leads to the method table of its type, where the right version is found.
- The use: old code works with new types. The danger: if you forget `override` for a virtual method, you get only a warning, `CS0114`.
- See [lesson 16](#16-polymorphism-one-call-different-behaviour).

### Questions to practise

**1. Is a parameter of a class type passed by reference?** *They want to see whether you know the difference between a reference and passing by reference.*

- No. The reference is passed by value. The method gets a copy of it.
- So the method can change the object, but it can't replace the caller's object.
- **Follow-up: what does `ref` change?** The method gets the variable itself, and can replace the object.
- See [lesson 7](#7-parameters-give-an-object-to-a-method).

**2. Are structs always on the stack?** *They test whether you repeat a sentence or understand it.*

- No. A value is stored where its variable is. A struct field of a class is on the heap, inside the object.
- What you can rely on is copying, and not the place.
- **Follow-up: when does a struct cause an allocation?** When it's boxed: stored as `object` or as an interface.
- See [lesson 6](#6-value-and-reference-types-what-is-copied) and [lesson 8](#8-structs-when-and-what-to-watch-for).

**3. Is a record immutable?** *They look for exact knowledge.*

- Not by itself. You can write a `set` in a record.
- The properties in the brackets have `init` in a `record` and in a `readonly record struct`, but `set` in a `record struct`.
- Even with `init`, a list inside can change.
- **Follow-up: what does `with` copy?** One level. References inside are shared.
- **Second follow-up: is your check in the constructor still safe?** Not with `init`: `with` sets the property without it. Check in the property, or offer no `init`.
- See [lesson 11](#11-records-types-that-compare-by-content) and [problem 4](#problem-4-a-value-that-the-constructor-forbids).

**4. `==` or `Equals`?** *They want to hear who decides, and when.*

- `==` is chosen by the compiler from the types of the variables. `Equals` is virtual, so the object decides.
- Two equal strings in variables of the type `object`: `==` can be false, `Equals` is true.
- **Follow-up: and with `null`?** `a.Equals(b)` throws an exception if `a` is null. `Equals(a, b)` and `==` don't.
- See [lesson 9](#9-equality-same-object-or-same-content).

**5. Why is it bad to call a virtual method in a constructor?** *They test the order of creation.*

- The base constructor runs before the derived one.
- The replaced method runs in an object whose own constructor hasn't run yet.
- **Follow-up: what do you do instead?** Pass the finished value to the base constructor, or create the object first and call the method afterwards.
- See [lesson 4](#4-constructors-objects-that-start-out-valid).

**6. Why seal a class?** *They look for design, and not for speed.*

- To be a base class is a promise. If you didn't plan it, don't make it.
- Opening later is easy, closing later breaks others.
- **Follow-up: how do you test code that uses a sealed class?** Use the real one if it's fast. At the border of the system, put an interface in front of it.
- See [lesson 20](#20-sealed-and-nested-types).

### Scenarios

**1. The slow import.** *Senior.* An import creates ten million small objects with two numbers each. The garbage collector works a lot. A colleague wants to change all classes of the project into structs. What do you say?

- Measure first: which type causes the allocations?
- Change only this one. It's small, one value, and there are many of them. A `readonly record struct` in an array or a `List<T>` fits.
- Check that it isn't boxed, for example through an interface.
- Leave the others. Big structs are copied, and changes get lost in copies.
- Measure again, and keep the change only if it helped.
- See [lesson 8](#8-structs-when-and-what-to-watch-for).

**2. Three kinds of discount.** *Senior.* Your shop has discounts for customers, for days and for products. They can be combined. The first design has `DayDiscount : Discount`, and now somebody writes `CustomerAndDayDiscount`. What do you suggest?

- Each combination needs a class. With three kinds, that's already seven, and with four it's fifteen.
- Make each discount an object with one interface. The order **has** a list of them.
- Decide openly on the order in which they are applied, and on a limit. That's a business rule, and it needs its own place.
- Say what it costs: to understand one price, you must know which discounts were in the list. So write them into the order.
- See [lesson 19](#19-inheritance-or-composition).

**3. The cache that never hits.** *Senior.* Search results are kept in a dictionary. The key is a record with a colour and a list of categories. The memory grows, and every search goes to the database. What's wrong, and what do you do?

- The key looks right, because it's a record. But the list inside is compared by reference, so no two keys are equal.
- Confirm it: create two equal filters in a test and compare them.
- An immutable list alone doesn't help. Compare the elements in `Equals` and `GetHashCode`, or build a `string` from the sorted values.
- Decide whether the order of the categories counts.
- And give the cache a limit. Also with a right key, it must not grow forever.
- See [lesson 12](#immutable-doesnt-mean-equal).

**4. The shared contract.** *Staff.* Twelve teams implement your interface `IPaymentProvider`. You need a new method for refunds. What are your choices?

- Add it without a body: all twelve must change before they can update.
- Add it with a default version: nobody breaks. But what should the default do? "Not supported" moves the error into production.
- Make a second interface, `IRefundProvider`. Who supports refunds implements it, and the checkout asks for it. Nobody is broken, and the ability is visible.
- **A good decision:** the second interface, a date by which all important providers support it, and one team that owns the contract.
- Name the price: callers must handle providers that can't refund.
- **Follow-up: after the release, the checkout says that no provider supports refunds. Why?** All of them are wrapped, for example for logging, and the wrapper implements only the first interface. Update the wrappers first, or ask the inner object.
- **Second follow-up: how do you get rid of an old method one day?** Add the new one, mark the old one with `[Obsolete]`, find out who still uses it, agree on a date, and remove it in a major version.
- See [lesson 17](#17-interfaces-one-contract-several-classes) and [chapter 22](#22-decisions-about-design).

### From your own work

- Tell of a class that everybody was afraid to change. What did you decide, and which other way did you reject?
- Tell of an interface or a library that other teams used. How did you change it without breaking them?
- Tell of a class hierarchy that you made flatter, or of one that worked well. What was the difference?
- Tell of an error that came from shared or copied data. How did you find it?

### You are ready when you can

- choose between class, struct and record for five things in your own project, and give the reasons
- say what `b = a` copies, for a class, a struct and a record with a list
- explain why a dictionary doesn't find a changed key
- predict which method runs with `override`, with `new` and with an overload
- build an object that is really immutable, and name the places where a leak is possible
- turn a derived class into a composition, and say what it costs

## 24. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. It's 0. `new` made a new object with its own empty list. The old cart still exists for a moment, but nobody can reach it, so its memory will be taken back later ([lesson 13](#13-object-lifetime-when-is-an-object-removed)).

### Answers to lesson 2

2. Yes: `order.Items.Add("lock")`. Without a `set`, nobody can put another list there, but the list itself is open. Show a read-only view, and offer a method `Add` that checks the rules.

### Answers to lesson 3

3. No. Both conditions must be true: derived **and** in the same assembly. You are derived, but in another assembly. With `protected internal`, it would work.

### Answers to lesson 4

4. It sees the empty text, because the object initializer runs after the constructor. The check would always fail. Take the note as a parameter of the constructor, or check it in the property.

### Answers to lesson 5

5. Changing it later: `address.City = "York";`. `required` only says that it must be set at the start.

### Answers to lesson 6

6. Yes. The struct is copied, but the field `Items` contains a reference, and only this reference is copied. Both structs lead to one list.

### Answers to lesson 7

7. Nothing, it's empty. `Clear` worked on the caller's list. The assignment only changed the method's own copy of the reference.

### Answers to lesson 8

8. For example: a method changes its copy, and the change is lost. Every assignment copies 15 values. `default(Customer)` is a customer without a name and without an ID. It would probably not even be faster.

### Answers to lesson 9

9. Each 5 was boxed, so there are two objects on the heap. `==` on `object` compares references. `x.Equals(y)` gives `true`.

### Answers to lesson 10

10. Yes. Equal objects have equal hash codes, so the rule is kept. But all entries are in one bucket, and the dictionary must compare them one after another. With many entries, it's very slow.
11. No. The name counts neither for `Equals` nor for the hash code. Only a changed `Id` would be a problem.

### Answers to lesson 11

12. One. Both have the same hash code and are equal, so the set doesn't accept the second one.

### Answers to lesson 12

13. Not surely. If the caller gave a `List<string>` and keeps it, the caller can still change it. Copy it: `Tags = tags.ToImmutableArray();`.

### Answers to lesson 13

14. It stays open for a while. Some time later, the garbage collector finds the object, and the finalizer inside .NET's file classes closes the file. Until then, others may not be able to open it. Text that was still waiting in memory may never be written.

### Answers to lesson 14

15. No. Each server has its own process and its own counter, and each starts at 0 again after a restart. A number that must be right for all belongs in the database.

### Answers to lesson 15

16. "A gift card is a product with a weight" isn't true. `Ship()` must do nothing or throw an exception, and both surprise the caller. Move the shipping into an ability of its own, for example an interface `IShippable`, and let only real parcels have it.

### Answers to lesson 16

17. B prints 9 again, because the object decides. C now prints "express delivery", because the variable has the type `ExpressDelivery`, and the compiler finds the new method there.

### Answers to lesson 17

18. Everybody who implements the interface. Usually they see it when they compile against your new version. If they don't compile again, and only your new DLL is put beside their old one, the program fails while it runs, with a `TypeLoadException`.

### Answers to lesson 18

19. No, there's another way. Write one class `LoggedPayment` that implements `IPayment`, contains another `IPayment`, writes the line and passes the call on. That's the decorator from [lesson 19](#19-inheritance-or-composition). An abstract class would work, too, but it takes the only place for a base class.

### Answers to lesson 19

20. All rules about its content. Everybody can call `Clear`, `Insert` or `RemoveAt`. The methods of `List<T>` aren't virtual, so `OrderList` can't even stop them. Keep a private list inside, and offer only what makes sense.

### Answers to lesson 20

21. No. Everybody who derived from the class can't compile any more. It belongs in a new major version.

## 25. Brush up

Everything on a few pages. Each point leads to its lesson.

### The core

- **Class and object:** a class describes state and behaviour. An object is one instance with its own state and its own identity. ([Lesson 1](#1-classes-and-objects))
- **Encapsulation:** an object controls its own state, and others change it only through members that keep the rules. A public `get; set;` protects nothing. ([Lesson 2](#2-encapsulation-an-object-protects-its-data))
- **Inheritance:** a derived class takes over the members of its one base class. It should be true that it "is a" base class. ([Lesson 15](#15-inheritance-build-one-class-on-another))
- **Polymorphism:** one call, different code, depending on the object. ([Lesson 16](#16-polymorphism-one-call-different-behaviour))
- **Interface:** a contract without state for its objects. A class can implement many. ([Lesson 17](#17-interfaces-one-contract-several-classes))
- **Abstract class:** an unfinished class with state, constructors and gaps that derived classes must fill. ([Lesson 18](#18-interface-or-abstract-class))
- **Abstraction:** the caller sees what matters, and not how it's done. ([Lesson 17](#17-interfaces-one-contract-several-classes))
- **Composition:** a class **has** other objects and uses their contracts. A decorator has the same interface as the object inside it. ([Lesson 19](#19-inheritance-or-composition))
- **Immutability:** nobody can change the object, and a change gives a new one. It's safe to share between threads and safe as a key. The price is more objects. ([Lesson 12](#12-immutability-objects-that-never-change))

### Which one, and why?

| Choice | Take it when | It fails when |
| --- | --- | --- |
| Interface | Unrelated types can do the same, or callers need a stable contract | It grows: each new member without a default version breaks all implementers |
| Abstract class | Closely related types share state and fixed steps | A type already has another base class |
| Both | Callers use the interface, and the abstract class only helps to implement it | It's done for a single class |
| Inheritance | "Is a" is really true, and the base class was made for it | The derived class depends on how the base class works inside (fragile base class) |
| Composition | You want to reuse or combine behaviour | Wrappers aren't updated, and hide a new ability |

"Only abstract classes have code" is wrong since C# 8. The difference is state, and one or many. More: [lesson 18](#18-interface-or-abstract-class) and [lesson 19](#19-inheritance-or-composition).

### Class, struct, record

| | `class` | `record` | `struct` | `readonly record struct` |
| --- | --- | --- | --- | --- |
| Kind | Reference type | Reference type | Value type | Value type |
| `b = a` copies | The reference | The reference | The value | The value |
| `Equals` compares | References | All fields and the type | All fields | All fields |
| `==` | References | All fields and the type | Not available | All fields |
| `with` | No | Yes | Yes | Yes |
| Use it for | Identity, services, changing state | Content: data, messages | Small values in large numbers | The same, with `==` and `ToString` |

This table shows the defaults, if you don't write your own `Equals` or operators. More: [lesson 6](#6-value-and-reference-types-what-is-copied), [lesson 8](#8-structs-when-and-what-to-watch-for), [lesson 9](#9-equality-same-object-or-same-content), [lesson 11](#11-records-types-that-compare-by-content) and [the decision tree in chapter 22](#class-struct-or-record).

- **A struct fits** if it's one value, small (the guideline says under 16 bytes), immutable and rarely boxed, and if all zeros are a valid state. ([Lesson 8](#8-structs-when-and-what-to-watch-for))
- **`default`, new arrays and `new Quantity()` skip your constructor** of a struct, so all fields are zero, `false` or `null`. ([Lesson 8](#a-struct-that-nobody-constructed))
- **"Structs are on the stack" is too simple.** A value is stored where its variable is: inside an object, that's on the heap. ([Lesson 6](#isnt-it-about-stack-and-heap))
- **Boxing:** a value stored as `object` or as an interface becomes a copy on the heap. ([Lesson 8](#boxing))
- **The properties in the brackets** have `init` in `record` and `readonly record struct`, but `set` in `record struct`. ([Lesson 11](#record-struct))

### Easy to mix up

| This | Is not this |
| --- | --- |
| A reference passed by value: the normal case, the object can be changed | `ref`: the variable itself is passed and can be replaced ([lesson 7](#7-parameters-give-an-object-to-a-method)) |
| `override`: replaces, the object decides | `new`: hides, the variable decides ([lesson 16](#16-polymorphism-one-call-different-behaviour)) |
| Overriding: chosen at run time | Overloading: chosen by the compiler ([lesson 16](#a-trap-the-parameter-doesnt-count)) |
| Abstraction: hides details from the caller | Encapsulation: protects the state ([lesson 17](#17-interfaces-one-contract-several-classes)) |
| `==`: chosen by the types of the variables | `Equals`: chosen by the object ([lesson 9](#9-equality-same-object-or-same-content)) |
| Read-only: **you** can't change it | Immutable: **nobody** can change it ([lesson 12](#12-immutability-objects-that-never-change)) |
| `required`: must be set at creation | `init`: can be set only at creation ([lesson 5](#5-init-and-required-set-once-never-forget)) |
| `protected internal`: same assembly **or** derived | `private protected`: same assembly **and** derived ([lesson 3](#3-access-modifiers-who-may-use-this)) |
| Garbage collector: memory, some time later | `Dispose`: files and connections, now ([lesson 13](#13-object-lifetime-when-is-an-object-removed)) |

### Rules, with their reason

- **Equal objects need equal hash codes.** The hash code chooses the bucket, and `Equals` is asked only for entries with the same hash code. ([Lesson 10](#10-hash-codes-objects-as-keys-in-a-dictionary))
- **What counts for the hash code of a key must not change** while it's in the collection. Otherwise the entry can't be found, and it stays in memory. ([Experiment 5](#experiment-5-a-key-that-changes))
- **No virtual calls in a constructor.** The base constructor runs before the derived one. ([Lesson 4](#4-constructors-objects-that-start-out-valid))
- **The object initializer runs after all constructors,** so a constructor can't check its values. ([Experiment 1](#experiment-1-the-birth-of-an-object))
- **Copy lists on the way in** if the object should be immutable. `readonly` protects only the reference. ([Lesson 12](#12-immutability-objects-that-never-change))
- **No records as entities in Entity Framework Core.** It depends on reference equality. ([Lesson 11](#when-not-to-use-a-record))
- **No static state that changes** in a web application. All requests share it. ([Lesson 14](#14-static-members-one-for-the-whole-class))
- **`sealed` unless planned as a base class.** Opening later is easy, closing breaks others. ([Lesson 20](#20-sealed-and-nested-types))
- **Nested types stay private.** They are details of one class. ([Lesson 20](#nested-only-i-need-this))

### What happens if ...

- **... a struct in a `readonly` field changes itself?** The change goes into a copy and is lost, without an error. `readonly struct` prevents it. ([Experiment 3](#experiment-3-three-visits))
- **... two records with equal lists are compared?** They aren't equal, unless both hold the same list. An `ImmutableArray` doesn't change that. Compare the elements yourself. ([Lesson 12](#immutable-doesnt-mean-equal))
- **... `with` sets a value that the constructor forbids?** It works, if only the constructor checks. Check in the property. ([Problem 4](#problem-4-a-value-that-the-constructor-forbids))
- **... you log a record?** All public properties are written, also a password. ([Problem 2](#problem-2-a-password-in-the-log))
- **... `System.Text.Json` meets a private setter?** By default, it skips the property without an error. A positional record is read, but missing values become 0 or `null`. Only `required` reports them. ([Problem 3](#problem-3-the-data-arrives-empty))
- **... a base class calls its own virtual method, and you override both?** Your code may run twice. ([Experiment 9](#experiment-9-the-cart-that-counts-twice))
- **... you add a method to a public interface?** Everybody who implements it must change, unless it has a default version. ([Lesson 17](#17-interfaces-one-contract-several-classes))

### One sentence for the interview

"I use classes for things with an identity, records for content and small readonly structs for single values, I let objects protect their own rules, and I prefer composition, because a contract is easier to keep than the inside of a base class."

## 26. Sources

- Types: [classes and objects](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/objects), [structs](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct), [records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record), [choosing between class and struct](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/choosing-between-class-and-struct) and [boxing](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/types/boxing-and-unboxing)
- Creating objects: [constructors](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors), [required](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/required) and [static constructors](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/static-constructors)
- Equality: [equality comparisons](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/statements-expressions-operators/equality-comparisons) and [GetHashCode](https://learn.microsoft.com/en-us/dotnet/api/system.object.gethashcode)
- Families of types: [inheritance](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/inheritance), [polymorphism](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/polymorphism), [interfaces](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) and [sealed](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/sealed)
- Lifetime: [garbage collection](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals) and [using objects that implement IDisposable](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/using-objects)
- Others: [immutable types in System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/immutability) and [what's new in C# 15](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15)

The three pages of design guidelines come from a book of 2008. Their reasons are still good, but some details are old. For example, they say that C# doesn't allow a struct to have a constructor without parameters. Today it does.

**How the experiments were run.** In December 2026, with the .NET SDK 10.0.402 and C# 14, under Windows 11. Each example is one file, started with `dotnet run file.cs`. A script copied code and output into this guide. From the error messages, we removed the file name and wrapped long lines. The JSON example needs the line `#:property PublishAot=false` at the top of its file.

**What was not run.** Everything about C# 15, two threads at the same moment, the `TypeLoadException` in the answer to lesson 17, `[SetsRequiredMembers]`, the way in which the runtime finds a virtual method, and the short examples without output. What we say about them comes from the documentation or from general knowledge of the platform. We measured memory, but no speed.

**What is opinion.** Most of chapter 22, the points in chapter 23, and everything marked "Recommendation". This guide was written with the help of Claude, an AI assistant.
