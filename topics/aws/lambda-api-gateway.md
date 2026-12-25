# AWS Lambda and API Gateway

*A complete guide to running code without managing servers*

Last updated: 24 December 2026

This guide teaches AWS Lambda, which runs your code when something happens, and Amazon API Gateway, which gives that code a web address. It follows one online shop. In each chapter the shop gains something, and then something new goes wrong. By the end you can explain what happens to a request at every step, what happens when a step fails, and which decisions an architect has to defend.

You don't need to know AWS. You should be able to read C#. The guide is complete on its own. Where another guide goes deeper, there is a link. For revision, use the [Brush up](#19-brush-up).

AWS changed a lot in this area in 2026. The original kind of Lambda function is now called an [Event Function](https://docs.aws.amazon.com/lambda/latest/dg/welcome.html), because two new kinds stand beside it. This guide is about Event Functions, and simply calls them functions. It uses .NET 10, uploaded as a zip file, behind an HTTP API with payload format 2.0. Where a REST API or another setup behaves differently, the text says so. Limits and prices are from December 2026.

**How sure can you be of a statement?** Where it matters, the text says which kind it is:

- **Documented:** AWS describes it. The link beside it leads to the page.
- **Experimentally observed:** we saw it in our own run. It may differ elsewhere.
- **Recommendation:** engineering judgment. Good engineers may disagree.

The output under **Observe** comes from real runs on our own computer, not from an AWS account. The last chapter says how they were run and what they can't show.

<!-- toc -->

- [1. Lambda: code without your own server](#1-lambda-code-without-your-own-server)
- [2. The handler: your first function](#2-the-handler-your-first-function)
  - [Experiment 1: three orders, one constructor](#experiment-1-three-orders-one-constructor)
- [3. Execution environment: where code runs](#3-execution-environment-where-code-runs)
  - [Experiment 2: Ben buys Anna's ring](#experiment-2-ben-buys-annas-ring)
  - [Experiment 3: the email that waits](#experiment-3-the-email-that-waits)
- [4. Concurrency: many orders at once](#4-concurrency-many-orders-at-once)
  - [Experiment 4: one after the other, then together](#experiment-4-one-after-the-other-then-together)
  - [Experiment 5: a limit of two](#experiment-5-a-limit-of-two)
- [5. Cold starts: why the first order is slow](#5-cold-starts-why-the-first-order-is-slow)
- [6. Errors and timeouts: stopped halfway](#6-errors-and-timeouts-stopped-halfway)
  - [Experiment 6: the printer hangs](#experiment-6-the-printer-hangs)
- [7. API Gateway: a front door for Lambda](#7-api-gateway-a-front-door-for-lambda)
  - [Experiment 7: one function, two doors](#experiment-7-one-function-two-doors)
- [8. API Gateway timeouts: when work is slow](#8-api-gateway-timeouts-when-work-is-slow)
  - [Experiment 8: the impatient caller](#experiment-8-the-impatient-caller)
- [9. Invocation types: three ways to call](#9-invocation-types-three-ways-to-call)
  - [Experiment 9: "got it" and three emails](#experiment-9-got-it-and-three-emails)
- [10. Idempotency: the same order twice](#10-idempotency-the-same-order-twice)
- [11. Security: who may do what?](#11-security-who-may-do-what)
- [12. Deployments: versions and safe releases](#12-deployments-versions-and-safe-releases)
- [13. Logs and metrics: find out what happened](#13-logs-and-metrics-find-out-what-happened)
- [14. Cost: what do you pay for?](#14-cost-what-do-you-pay-for)
- [15. Seven problems from production](#15-seven-problems-from-production)
  - [Problem 1: the database falls over during the sale](#problem-1-the-database-falls-over-during-the-sale)
  - [Problem 2: customers are charged twice](#problem-2-customers-are-charged-twice)
  - [Problem 3: a customer sees somebody else's data](#problem-3-a-customer-sees-somebody-elses-data)
  - [Problem 4: some events never had an effect](#problem-4-some-events-never-had-an-effect)
  - [Problem 5: everything hangs after "a small network change"](#problem-5-everything-hangs-after-a-small-network-change)
  - [Problem 6: a quiet function stops the shop](#problem-6-a-quiet-function-stops-the-shop)
  - [Problem 7: a function that calls itself](#problem-7-a-function-that-calls-itself)
- [16. Architecture and design](#16-architecture-and-design)
- [17. Preparing for the interview](#17-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Explain it aloud](#explain-it-aloud)
  - [Questions, with the points of a good answer](#questions-with-the-points-of-a-good-answer)
  - [Scenarios](#scenarios)
- [18. Answers to the check questions](#18-answers-to-the-check-questions)
- [19. Brush up](#19-brush-up)
  - [Defaults and limits](#defaults-and-limits)
  - [Easy to get wrong](#easy-to-get-wrong)
  - [Quick scenarios](#quick-scenarios)
- [20. Sources](#20-sources)

<!-- /toc -->

## 1. Lambda: code without your own server

Our shop has one small server. It runs the order API day and night.

Look at what that server does on a normal Tuesday. Between midnight and six, almost nothing. At lunch, a few orders each minute. In the evening, some more. The shop pays for 24 hours and uses perhaps two of them.

Now look at the day of the big sale. At ten o'clock, 40 times the normal traffic arrives. The server can't take it, and customers see errors. On the one day that matters most, the server is too small.

So the shop pays too much on most days and has too little on the best day. A bigger server makes the first problem worse. More servers need somebody to add and remove them. And each server needs updates, monitoring and a person who gets up at night.

### What would we like instead?

Think about what the shop really wants: *when an order arrives, run this code*. If no order arrives, run nothing and pay nothing. If 200 orders arrive together, run the code 200 times at once.

That is the idea of **AWS Lambda**. You give AWS a piece of code. AWS finds a place to run it, runs it when it's needed, and sends a bill for the time it ran. The formal name for this is a **serverless compute service**. There are servers, of course. They just aren't yours to choose, update or count.

### What you give up

- **You don't control where your code runs, or how long that place exists.** Anything you keep in memory can disappear.
- **Your code can't run forever.** One run may take [at most 30 minutes](https://aws.amazon.com/about-aws/whats-new/2026/11/aws-lambda-30-minute-ondemand-event-functions/). (Until November 2026 it was 15, so many articles still say that.)
- **The first request after a quiet time is slower,** because a place to run must be prepared.
- **If the code is always busy, a server can be cheaper.**

Most of this guide is about these four points.

### Check your understanding

**Check yourself 1.** A program compares prices for 20 hours of each day without a break. Is saving money a good reason to move it to Lambda?

**Check yourself 2.** A colleague says, "With Lambda we no longer need to think about capacity." What did they forget? Think of what stands *behind* the code. ([Answers](#18-answers-to-the-check-questions))

## 2. The handler: your first function

What is the smallest piece of code that Lambda can run? It needs one method that Lambda can call:

```csharp
public class PlaceOrder
{
    private int _count;

    public PlaceOrder() => Console.WriteLine("constructor");

    public Answer Handle(Order order, ILambdaContext context)
    {
        _count++;
        Console.WriteLine($"handler: order {order.Id}, _count is {_count}");
        return new Answer(order.Id, "accepted");
    }
}
```

`Order` and `Answer` are small records:

```csharp
public record Order(int Id, string[] Items);
public record Answer(int OrderId, string Text);
```

There is no `Main`, no web server and no loop that waits for work. We only say what to do with **one** order.

A few names, now that you have seen the code:

- The method that Lambda calls is the **handler**.
- The input is the **event**. It's always JSON. Lambda turns it into an `Order` for us.
- The second parameter is the **context**. It knows things about this run, such as its ID and how much time is left.
- One run of the handler is an **invocation**.

### How does Lambda find the method?

You tell it, with a text of three parts:

```text
Shop::Shop.PlaceOrder::Handle
```

That's the assembly, the class with its namespace, and the method. One more line in the project says how JSON becomes a C# object:

```csharp
[assembly: LambdaSerializer(
    typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]
```

And one trap that we met ourselves. A Lambda project is a class library, so .NET doesn't write a `runtimeconfig.json` for it. Without that file, the function doesn't start. Put this in the project file:

```xml
<GenerateRuntimeConfigurationFiles>true</GenerateRuntimeConfigurationFiles>
```

### Calling it

A program with the AWS library and the permission calls it like this:

```csharp
var response = await lambda.InvokeAsync(new InvokeRequest
{
    FunctionName = "shop",
    Payload = """{ "Id": 1001, "Items": ["ring"] }"""
});
```

Now the first real question. The class has a constructor and a field called `_count`. When do they run, and how long do they live?

### Experiment 1: three orders, one constructor

**Objective.** Find out which part of the class runs for each order.

We call the function three times, one order after the other. The constructor and the handler both print a line.

**Predict.** How many times does "constructor" appear? What is `_count` in the third call?

**Observe.**

```text
env #1  constructor
env #1  handler: order 1001, _count is 1
answer  {"OrderId":1001,"Text":"accepted"}
env #1  handler: order 1002, _count is 2
answer  {"OrderId":1002,"Text":"accepted"}
env #1  handler: order 1003, _count is 3
answer  {"OrderId":1003,"Text":"accepted"}
```

(`env #1` is the place where the code runs. The next chapter explains it.)

**Explain.** The constructor ran **once**. The handler ran three times, on the same object. That's why `_count` went on to 3.

Many people expect a fresh start for every call, because "Lambda is stateless". The code shows that it isn't so simple. Lambda built one object, kept it, and used it again.

**Apply.** This is useful. Slow things that every order needs, such as reading settings or creating a database client, belong in the constructor. Then they happen once. It's also dangerous, as the next chapter shows.

### Check your understanding

**Check yourself 3.** A developer creates a new `HttpClient` inside the handler. It works. What does it cost?

**Check yourself 4.** `_count` was 3 at the end. Can the shop use this field to count the orders of the day? ([Answers](#18-answers-to-the-check-questions))

## 3. Execution environment: where code runs

Lambda doesn't run your code "in the cloud". It runs it in a real place: a small, isolated virtual machine with a processor, memory, a disk and your files. AWS calls it an **execution environment**. In this guide we say *environment*.

It helps to imagine a workbench that is set up for one job.

| At the workbench | In Lambda |
| --- | --- |
| Carrying the bench in and laying out the tools | **Init**: load your code, start .NET, run the constructor |
| Working on one order | **Invoke**: run the handler |
| The worker stops in the middle of a movement when no order is there | The environment is **frozen** |
| A drawer in the bench | The folder `/tmp` |
| The bench is carried away | The environment is **shut down** |

Two rules of this workshop explain most of what follows. **At one bench, only one order is worked on at a time.** And **you never know when a bench is carried away.**

### The life of one environment

![An environment is created once, works on one order at a time, and is frozen in between](images/lambda-environment.svg)

*Init happens once. Between two orders, the environment is frozen, not running.*

1. An order arrives, and there is no free environment. Lambda creates one.
2. **Init** runs: your code is loaded, .NET starts, and the constructor runs. **Documented:** this phase may take [up to 10 seconds](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html).
3. **Invoke** runs: the handler gets the order and returns an answer.
4. Lambda **freezes** the environment. Memory and disk stay as they are, but nothing moves.
5. If another order arrives, Lambda thaws the environment and goes to step 3. There is no Init this time.
6. At some point, Lambda removes the environment. This happens after a quiet time. **Documented:** it also happens [every few hours](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html) to environments that are always in use.

Who decides about step 6? Lambda alone. Your code gets no reliable goodbye.

### Experiment 2: Ben buys Anna's ring

**Objective.** See what happens to data that stays in a field.

This function writes a confirmation. It collects the lines in a list:

```csharp
public class Confirm
{
    private readonly List<string> _lines = [];

    public Answer Handle(Order order)
    {
        _lines.AddRange(order.Items);
        return new Answer(order.Id, "You bought: " + string.Join(", ", _lines));
    }
}
```

Anna orders a ring and a lamp. A moment later, Ben orders a cup.

**Predict.** What does Ben's confirmation say?

**Observe.**

```text
Anna    {"OrderId":1001,"Text":"You bought: ring, lamp"}
Ben     {"OrderId":1002,"Text":"You bought: ring, lamp, cup"}
```

**Explain.** Ben got Anna's items. The list belongs to the object, and the object lives as long as the environment. Anna's order put two lines in the list. Nobody took them out. Then Ben's order arrived at the same bench.

Think about how hard this is to find. On the developer's computer, each test starts a new program, so the list is always empty. In production, it depends on who gets which environment. Sometimes it works, sometimes it doesn't. And here a customer sees another customer's data.

**Apply.** Keep in fields only what is right for **every** customer: clients, settings, a price list. Everything that belongs to one order goes into variables inside the handler. Here, the fix is to move the list into `Handle`.

**Check yourself 5.** Would the bug disappear if Ben's order arrived three hours later?

### Experiment 3: the email that waits

**Objective.** See what "frozen" means for work that isn't finished.

A developer wants a fast answer. So the function starts the email and doesn't wait for it:

```csharp
public class PlaceAndEmail
{
    public Answer Handle(Order order)
    {
        _ = SendEmailAsync(order.Id);             // started, not awaited
        Console.WriteLine($"order {order.Id} is saved");
        return new Answer(order.Id, "accepted");
    }

    private static async Task SendEmailAsync(int id)
    {
        await Task.Delay(500);                    // the mail server takes a moment
        Console.WriteLine($"email for order {id} is sent");
    }
}
```

In a normal ASP.NET Core server, this mostly works. The server keeps running, and half a second later the email is sent.

Anna orders. Then nothing happens for five seconds. Then Ben orders.

**Predict.** When is Anna's email sent?

**Observe.**

```text
 4.9 s  env #1  order 1001 is saved
 5.3 s  Anna    {"OrderId":1001,"Text":"accepted"}
10.3 s          (five quiet seconds)
10.4 s  env #1  email for order 1001 is sent
10.4 s  env #1  order 1002 is saved
10.7 s  Ben     {"OrderId":1002,"Text":"accepted"}
13.7 s          (three quiet seconds, the end)
```

**Explain.** Anna's answer left before the half second was over. At that moment, Lambda had no more work, so the environment was frozen, with the email half done. Five seconds passed, and nothing was sent. Then Ben's order thawed the environment, and Anna's email went out **during Ben's order**.

And Ben's email? It's waiting now. If nobody else orders, it may never be sent, because the environment can be removed at any time. No error appears in any log.

```mermaid
sequenceDiagram
    participant A as Anna
    participant E as Environment
    participant B as Ben
    A->>E: order 1001
    Note over E: starts the email
    E-->>A: accepted
    Note over E: frozen, the email is half done
    B->>E: order 1002
    Note over E: thaws, Anna's email is sent now
    E-->>B: accepted
    Note over E: frozen again, Ben's email waits
```

*Answering is the end of the work. Whatever isn't finished then stops in the middle.*

(In our run, we froze the environment ourselves with a container tool. AWS [describes the same effect](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html): background work that isn't complete when the function ends continues if Lambda uses the environment again.)

**Apply.** Before the handler returns, everything must be finished: `await` it. If the customer shouldn't wait for the email, give the email to something that lasts, such as a queue or a second function. Chapter 9 shows how.

### So is Lambda stateless?

The exact answer is this. **Lambda may keep your state, but it never promises to.** The next order may meet the same environment, another one or a new one. So treat it as a **cache**: good if it's there, no harm if it isn't. Real data belongs in a database.

### Check your understanding

**Check yourself 6.** A function downloads a list of 50 MB at each call. How could `/tmp` help, and what must the code check first?

**Check yourself 7.** A log library collects lines in memory and sends them every ten seconds. What goes wrong in Lambda? ([Answers](#18-answers-to-the-check-questions))

## 4. Concurrency: many orders at once

One environment works on one order at a time. So what happens when three customers press "Buy" at the same moment?

### Experiment 4: one after the other, then together

**Objective.** See when Lambda creates another environment.

The function takes one second. We send three orders one after the other. Then three together. Then three together again.

```csharp
public class SlowOrder
{
    public SlowOrder() => Console.WriteLine("constructor");

    public async Task<Answer> Handle(Order order)
    {
        Console.WriteLine($"works on order {order.Id}");
        await Task.Delay(1000);
        return new Answer(order.Id, "accepted");
    }
}
```

**Predict.** How many environments exist at the end? Nine orders were sent.

**Observe.**

```text
Three orders, one after the other
env #1  constructor
env #1  works on order 1001
env #1  works on order 1002
env #1  works on order 1003
Three orders at the same moment
env #1  works on order 1004
env #2  constructor
env #3  constructor
env #3  works on order 1006
env #2  works on order 1005
Three more at the same moment
env #2  works on order 1008
env #3  works on order 1007
env #1  works on order 1009
```

**Explain.** Follow the three groups.

- **One after the other:** a single environment did everything. Each time an order arrived, it was free again.
- **Together:** `env #1` could take only one of them. For the other two, new environments had to be created. You can see their constructors.
- **Together again:** three environments were ready now, so there was no new constructor.

Nine orders needed three environments. What counted wasn't the number of orders. It was how many were **in progress at the same moment**.

(In this experiment, our own small program decided which environment gets an order. It follows the [documented rule](https://docs.aws.amazon.com/lambda/latest/dg/lambda-concurrency.html): use a free one, otherwise create a new one.)

### Concurrency

That number has a name. **Concurrency** is the number of requests that your function is working on at the same time. You can estimate its **average** with one multiplication. A sudden peak needs more:

```text
average concurrency = requests per second × seconds per request
```

| Requests per second | Time for each | Concurrency |
| --- | --- | --- |
| 100 | 0.2 s | 20 |
| 100 | 1 s | 100 |
| 100 | 3 s | 300 |

Read the table again, because it holds a surprise. The traffic is the same in every line. Only the function became slower. **A slow database makes your concurrency grow, although no extra customer arrived.** Many incidents begin exactly like this.

### Where it ends

Concurrency isn't endless. These are the [documented limits](https://docs.aws.amazon.com/lambda/latest/dg/gettingstarted-limits.html):

| Limit | Value | Good to know |
| --- | --- | --- |
| Concurrency for each account and Region | 1,000 by default | A quota that AWS can raise. All functions **share** it. New accounts start lower. |
| Growth of each function | 1,000 more environments every 10 seconds | Fixed. Enough for most, but not for every sudden peak |
| Direct calls per second | 10 times the concurrency limit | Matters for very fast functions, under 100 ms. Asynchronous calls (chapter 9) don't have this limit. |

When no environment is free and none may be created, Lambda refuses the request. This is called **throttling**.

### Experiment 5: a limit of two

**Objective.** See what the caller gets when the limit is reached.

We allow two environments, and send four orders at the same moment.

**Predict.** Do orders three and four wait, or do they fail?

**Observe.**

```text
refused order 1002: 429 TooManyRequestsException,
                ReservedFunctionConcurrentInvocationLimitExceeded
refused order 1001: 429 TooManyRequestsException,
                ReservedFunctionConcurrentInvocationLimitExceeded
env #1  constructor
env #2  constructor
env #2  works on order 1004
env #1  works on order 1003
answer  {"OrderId":1004,"Text":"accepted"}
answer  {"OrderId":1003,"Text":"accepted"}
```

**Explain.** Two orders were refused **at once**, with status 429. Nobody put them in a line. For a direct call, Lambda has no waiting room.

In the real library, you may not notice at first. The AWS SDK repeats a refused call a few times by itself. We turned that off to see the refusal. (Here, too, our own program played Lambda and refused the calls.)

**Apply.** Somebody must decide what happens to a refused order. With a direct call, that's the **caller**. Chapter 9 shows two other ways to call, where the order does wait.

### Reserved concurrency: a wall on both sides

The account has 1,000 places, and all functions share them. Suppose a small report function goes wild and takes 990. Then the order function is refused, although it did nothing wrong.

The answer is **reserved concurrency**. You reserve, for example, 100 places for the order function. This does two things at once:

- **Nobody else can take these 100.** The order function is protected.
- **The order function can never use more than 100.** So whatever stands behind it is protected, too.

People often remember only the first half. The second is just as valuable. It costs nothing extra, but the places are gone for all other functions, even while they're unused. **Documented:** at least [100 places](https://docs.aws.amazon.com/lambda/latest/dg/configuration-concurrency.html) must stay unreserved.

There is also a useful emergency switch: reserve **0**, and the function stops.

### Your database can't grow like that

Here is the most common production problem with Lambda.

Each environment has its own memory, so each has its own database connections. With 300 environments, there are at least 300 connections. A connection pool doesn't help, because a pool works inside one environment only, and that environment handles one order at a time.

Lambda grows in seconds. A relational database doesn't. So the function survives the sale, and the database falls over.

There are three answers, and you may need more than one:

1. **Limit the function** with reserved concurrency, to a number that the database can take.
2. **Put a proxy in between.** [Amazon RDS Proxy](https://docs.aws.amazon.com/lambda/latest/dg/services-rds.html) keeps a pool of connections that all environments share. AWS recommends it for functions that connect often and briefly. It has its own price.
3. **Let the work wait in a queue,** if the customer doesn't need the result now.

### Check your understanding

**Check yourself 8.** The order function handles 50 requests per second, each in 200 ms. Then the payment provider becomes slow, and each request takes 4 seconds. How many environments does the shop need before and after?

**Check yourself 9.** To protect the order function, somebody reserves 100 for it. In the next sale, it's throttled, while the account still has 600 free places. Why?

**Check yourself 10.** Each environment opens a pool with ten connections. How many can one environment use at the same moment, if the handler makes one query after the other? ([Answers](#18-answers-to-the-check-questions))

## 5. Cold starts: why the first order is slow

In experiment 4, two customers had to wait until a new environment was ready. This has a famous name: a **cold start**. An order that meets a ready environment gets a **warm start**.

### What takes the time?

Before your handler runs in a new environment, four things happen:

1. Lambda prepares the environment and fetches your code.
2. .NET starts.
3. Your constructor runs, and everything it needs is created.
4. Your code runs for the first time, so .NET must still compile parts of it.

The first is AWS's work. The rest depends on you: how much code you bring, how many libraries you load, and what you do at the start.

How bad is it? **Documented:** cold starts typically happen in [under 1% of invocations](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html), and take from under 100 ms to over one second. Don't trust anybody's number for your function, and not ours either. Measure it. Lambda writes the time into the log as `Init Duration`.

### When does it happen?

Many people say, "after a quiet time". That's only half of it. A cold start happens whenever **no free environment** exists:

- on the first order after a quiet time
- when traffic **grows**, because each step up needs new environments
- after a release, because new code needs new environments
- after a crash or a time limit, because the environment is started again

The second point has a nasty side. During a sale, the traffic grows quickly, so many customers meet a cold start at the busiest moment.

This also explains why the old trick fails. Some teams call their function every five minutes "to keep it warm". That keeps **one** environment ready. The second customer at the same moment still waits.

### What to do about it, in this order

**1. Ask whether it matters.** When a function reads from a queue at night, nobody notices one extra second. For a payment page, it counts.

**2. Do less at the start.** Remove libraries you don't use. Create rarely needed clients only when they're needed.

**3. Give it more memory.** In Lambda, the processor grows with the memory. **Documented:** at [1,769 MB](https://docs.aws.amazon.com/lambda/latest/dg/configuration-memory.html) you get the equal of one full virtual processor. The default is 128 MB, a small fraction of that, and starting .NET is mostly processor work. It costs more for each second, but there may be fewer seconds.

**4. Compile before the start.** Normally, .NET compiles your methods when they first run. You can move part of this work to the build:

- **ReadyToRun** puts ready machine code into your files. It's [one line in the project](https://docs.aws.amazon.com/lambda/latest/dg/csharp-package-cli.html), and nearly all code still works. The package gets larger.
- **Native AOT** compiles everything, and no compiler is needed at the start. **Documented:** it [can reduce the cold start](https://docs.aws.amazon.com/lambda/latest/dg/dotnet-native-aot.html). The price is higher: libraries that depend on reflection may not work, and you must build on the same Linux version that Lambda uses. The AWS page still describes it for .NET 8 only, so check the support for your version first.

**5. Start from a photo.** With [SnapStart](https://docs.aws.amazon.com/lambda/latest/dg/snapstart.html), Lambda runs Init once, when you publish a version, and saves a picture of the memory. New environments start from that picture. It works for .NET 8 and later. For .NET, you pay for keeping and restoring the picture.

There is a trap. All environments begin with the **same** memory, so a random ID from the constructor is the same everywhere. An open connection may be dead. Create such things after the start.

**6. Pay for ready environments.** With **provisioned concurrency**, Lambda keeps a number of environments initialised all the time, for example 20. They belong to a version or an alias (chapter 12), and count towards your 1,000 places. Up to 20 orders at once meet a warm environment. Order number 21 gets an ordinary environment, with a cold start if none is free. You pay for the 20 all day, whether orders come or not. A schedule can lower the number at night. (You can't [combine it with SnapStart](https://docs.aws.amazon.com/lambda/latest/dg/snapstart.html).)

| | Reserved concurrency | Provisioned concurrency |
| --- | --- | --- |
| Question it answers | How many at **most**, and are they safe from others? | How many are **ready now**? |
| Prevents cold starts | No | Yes, up to the number you set |
| Limits the function | Yes | No |
| Extra price | None | Yes |

Reserved is a wall. Provisioned is a set of benches that are already laid out.

### Check your understanding

**Check yourself 11.** The shop keeps one environment warm with a timer. At noon, 30 customers order in the same second. How many cold starts are there, at most?

**Check yourself 12.** With 20 provisioned environments, a dashboard shows some slow first requests every evening. What would you look at first? ([Answers](#18-answers-to-the-check-questions))

## 6. Errors and timeouts: stopped halfway

Code can fail in two ways. It can throw an error, or it can simply not come back. The second one is worse.

### An ordinary error

If the handler throws, Lambda catches the error and gives it to the caller. The invocation has failed. The environment normally lives on, and the next order can use it.

There is a detail that surprises people who call Lambda from code. The HTTP status of the call is still **200**. AWS says "I ran your function", and that's true. That the function failed is written in another field, `FunctionError`. So a caller must check it:

```csharp
if (response.FunctionError is not null)
    throw new InvalidOperationException("The function failed");
```

### The time limit

Every function has a **timeout**. The default is 3 seconds, and [the maximum is 1,800](https://docs.aws.amazon.com/lambda/latest/dg/configuration-timeout.html), which is 30 minutes. (Only Lambda Managed Instances, from chapter 16, allow more for some calls.) What happens when time is up?

### Experiment 6: the printer hangs

**Objective.** See what Lambda does to a function that takes too long, and what remains.

The function reserves the label printer, prints and releases the printer in a `finally` block. It also leaves a note in `/tmp`. For order 1001, the printer hangs:

```csharp
public class PrintLabel
{
    public PrintLabel() => Console.WriteLine(
        $"constructor, the note in /tmp exists: {File.Exists("/tmp/note")}");

    public async Task<Answer> Handle(Order order)
    {
        File.WriteAllText("/tmp/note", "printer reserved");
        Console.WriteLine($"order {order.Id}: printer reserved");
        try
        {
            if (order.Id == 1001) await Task.Delay(60_000);     // the printer hangs
            return new Answer(order.Id, "label printed");
        }
        finally
        {
            Console.WriteLine($"order {order.Id}: printer released");
        }
    }
}
```

The timeout is 3 seconds. After order 1001, we send order 1002.

**Predict.** `finally` always runs, or so we learn. Is the printer released for order 1001?

**Observe.**

```text
3.5 s  env #1  constructor, the note in /tmp exists: False
4.1 s  env #1  order 1001: printer reserved
6.4 s  caller  status 200, FunctionError: Unhandled,
                {"errorMessage":"Task timed out after 3.00 seconds"}
7.0 s  env #1  constructor, the note in /tmp exists: True
7.6 s  env #1  order 1002: printer reserved
7.6 s  env #1  order 1002: printer released
7.9 s  caller  status 200, FunctionError: none,
                {"OrderId":1002,"Text":"label printed"}
```

**Explain.** Look for the line "order 1001: printer released". It isn't there. Lambda didn't cancel the code politely. It **stopped the process**. No `finally`, no `catch`, no `Dispose`. As far as the printer knows, it's still reserved.

Then look at order 1002. The constructor ran again, so .NET was started again and all fields are empty. But the note in `/tmp` still exists. **Documented:** after a crash or a timeout, Lambda resets the environment, and [doesn't clear `/tmp`](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html).

| After a timeout or a crash | What you find |
| --- | --- |
| Code that was running | Stopped in the middle |
| `finally`, `Dispose` | Don't run |
| Fields, clients, connections | Gone, created again by the constructor |
| Files in `/tmp` | Still there, perhaps half written |
| Changes in the database | Whatever was already saved stays saved |

**Apply.** The last line is the important one. A timeout isn't an "undo". It cuts your work at any point. So ask of every step: what if this was the last thing that ever happened?

The same is true if the function uses more memory than it has. The process ends, without a goodbye.

### Stop yourself before Lambda does

The function can do better. It knows how much time is left, and can stop itself one second earlier:

```csharp
public async Task<Answer> Handle(Order order, ILambdaContext context)
{
    using var stop = new CancellationTokenSource(
        context.RemainingTime - TimeSpan.FromSeconds(1));      // keep one second

    Console.WriteLine($"order {order.Id}: printer reserved");
    try
    {
        await Task.Delay(60_000, stop.Token);                  // the printer hangs
        return new Answer(order.Id, "label printed");
    }
    catch (OperationCanceledException)
    {
        return new Answer(order.Id, "printer too slow, try later");
    }
    finally
    {
        Console.WriteLine($"order {order.Id}: printer released");
    }
}
```

The same hanging printer, the same three seconds:

```text
3.9 s  env #1  order 1001: printer reserved
4.8 s  env #1  order 1001: printer released
5.2 s  caller  status 200, FunctionError: none,
                {"OrderId":1001,"Text":"printer too slow, try later"}
```

Now `finally` ran, the printer is free, and the caller got a clear answer instead of an error.

Why did it stop after 0.9 seconds, and not after two? That's a property of our tool, not of Lambda. AWS's emulator starts the clock while .NET is still starting. In real Lambda, a normal Init has [its own limit](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html) and isn't taken from your three seconds. There are two exceptions. If Init needs more than ten seconds, Lambda starts it again with the first order. And after a crash or a timeout, it must run again, too. In both cases, it uses up the function's time.

So ask `context.RemainingTime` and don't calculate it yourself. And if less than one second could be left, check for that first, because a negative time throws an error.

Pass this cancellation token to every slow call: the database, the HTTP client, the AWS client. A call that ignores the token can't be stopped this way.

### Which timeout should you choose?

**Recommendation:**

- Measure the slowest normal runs, and leave clear room above them.
- Give each call **inside** the function a shorter limit than the function itself. Otherwise, one slow provider uses up everything, and you never get the chance to handle it.
- Don't choose 30 minutes "to be safe". You pay for each second in which the function hangs, and each hanging invocation holds a place of your concurrency.

### Check your understanding

**Check yourself 13.** A function saves the order, charges the card and writes "paid" to the database. The timeout strikes during the last step. What is true now, and what does the database say?

**Check yourself 14.** The HTTP client inside the function has a limit of 100 seconds, the function has 10. The provider hangs. Which error does your code log? ([Answers](#18-answers-to-the-check-questions))

## 7. API Gateway: a front door for Lambda

Our function works. But a browser can't use it. A call to Lambda needs AWS credentials and the AWS format, and we can't give either to our customers.

The browser speaks HTTP: a web address, `POST`, headers, JSON. Somebody must stand in between and translate. That is the job of **Amazon API Gateway**.

### What it does with one request

```mermaid
sequenceDiagram
    participant C as Browser
    participant G as API Gateway
    participant L as Lambda
    participant E as Environment
    C->>G: POST /orders with a token
    Note over G: which route is it?<br/>is the token good?<br/>too many requests?
    G->>L: Invoke, the request as JSON
    L->>E: event
    E-->>L: status, headers, body as JSON
    L-->>G: the function's result
    Note over G: makes an HTTP response of it
    G-->>C: 201 Created
```

*API Gateway speaks HTTP on the left and Lambda on the right. It waits until the function has answered.*

The words you need:

- A **route** is a method and a path, such as `POST /orders` or `GET /orders/{id}`.
- An **integration** says what stands behind the route. Here, it's a function. It can also be another web server or an AWS service.
- A **stage** is a published copy of the API, such as `test` or `prod`, with its own settings. An HTTP API can publish each change by itself. A REST API can't: [until you deploy it](https://docs.aws.amazon.com/apigateway/latest/developerguide/how-to-deploy-api.html), customers get the old version.
- An **authorizer** checks who is calling, before your code runs.

And notice the arrow with "Invoke". The call from API Gateway to Lambda is a normal **direct call**. Everything from chapter 4 is still true: there is no waiting room, and a full function means a refused order.

### What the function receives

With the usual setting, called **proxy integration**, API Gateway packs the whole request into one JSON object. This is a shortened event from an HTTP API:

```json
{
  "version": "2.0",
  "routeKey": "GET /orders/{id}",
  "rawPath": "/orders/1001",
  "headers": { "accept": "application/json" },
  "queryStringParameters": { "lang": "en" },
  "pathParameters": { "id": "1001" },
  "requestContext": { "requestId": "...", "http": { "method": "GET" } },
  "isBase64Encoded": false
}
```

Look at `version`. There are [two formats](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-develop-integrations-lambda.html). An HTTP API can send 2.0 or 1.0, and a REST API always sends the older one, without a `version` field. They have different fields, and in .NET different classes: `APIGatewayHttpApiV2ProxyRequest` for 2.0 and `APIGatewayProxyRequest` for the older one. With the wrong class, there's often no error. Some fields are just empty. For an HTTP API, AWS SAM and the AWS console choose 2.0. With the AWS CLI, CloudFormation or an SDK, you must set it yourself.

The function reads what it needs, and returns the answer in the same style:

```csharp
public class GetOrder
{
    public APIGatewayHttpApiV2ProxyResponse Handle(
        APIGatewayHttpApiV2ProxyRequest request)
    {
        var id = request.PathParameters["id"];
        if (id != "1001")
            return Reply(404, new { error = $"no order {id}" });

        return Reply(200, new { orderId = 1001, status = "packed" });
    }

    private static APIGatewayHttpApiV2ProxyResponse Reply(
        int status, object body) => new()
    {
        StatusCode = status,
        Headers = new Dictionary<string, string>
        {
            ["content-type"] = "application/json"
        },
        Body = JsonSerializer.Serialize(body)
    };
}
```

We called it through AWS's API Gateway emulator:

```text
HTTP API
  GET /orders/1001 200  {"orderId":1001,"status":"packed"}
  GET /orders/1002 404  {"error":"no order 1002"}
```

The status is in **your** hands. A missing order isn't an error of the function. It's an answer with the number 404. That difference becomes important now.

### Two places that can say no

A request can be refused at the door or behind it.

**API Gateway** counts requests per second. You set a **rate**, such as 200, and a **burst**, a small reserve for a sudden peak. Think of a bucket of tokens. Each request takes one, and 200 new ones arrive every second. The burst is the size of the bucket. When it's empty, the customer gets 429. All APIs of the account in one Region [share a total](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-throttling.html), and the limits are targets, not exact walls.

**Lambda** counts requests that are in progress. So the two don't replace each other. 200 requests per second need 40 places if each takes 0.2 seconds. If each takes four seconds, they need 800, and API Gateway sees no difference.

What does a refused customer's app do next? If 5,000 apps try again at once, the peak comes back. They should wait longer after each failure (**exponential backoff**) and add a random part (**jitter**), so that they don't all return together.

### Two kinds of doors

API Gateway sells two products for ordinary web APIs, with confusing names. Both are used for REST-style APIs.

- An **HTTP API** is newer, simpler and cheaper.
- A **REST API** is older and has many more features.

They don't only differ in price. They even read your answer differently.

### Experiment 7: one function, two doors

**Objective.** See what each kind of API makes of the same result.

The function gives a different answer for each path:

```csharp
return path switch
{
    "/plain" => new { orderId = 1001 },
    "/full" => new { statusCode = 201, body = "{\"orderId\":1001}" },
    "/missing" => new { statusCode = 404, body = "{\"error\":\"no such order\"}" },
    _ => throw new InvalidOperationException("The database is asleep")
};
```

**Predict.** `/plain` returns only `{ orderId: 1001 }`, without a status. What does the customer see behind each door?

**Observe.**

```text
HTTP API
  GET /plain     200  {"orderId":1001}
  GET /full      201  {"orderId":1001}
  GET /missing   404  {"error":"no such order"}
  GET /crash     500  {"message":"Internal Server Error"}
REST API
  GET /plain     502  {"message": "Internal server error"}
  GET /full      201  {"orderId":1001}
  GET /missing   404  {"error":"no such order"}
  GET /crash     502  {"message":"Internal server error"}
```

**Explain.**

- **`/plain`** is the surprise. With format 2.0, the HTTP API sees no status, assumes 200, and sends the object as the body. The REST API insists on the full format. It answers 502, although the function worked perfectly. ([HTTP API](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-develop-integrations-lambda.html), [REST API](https://docs.aws.amazon.com/lambda/latest/dg/services-apigateway-errors.html))
- **`/full` and `/missing`** are the same behind both, because the function said clearly what it wants.
- **`/crash`** gives a general error with no detail. That's right, because the inside of our database is none of the customer's business. But it means that **you** must look into the log to find the reason.

**Apply.** Always return the full format, with a status. And catch the errors that you expect, and turn them into a clear 4xx answer. Then a 5xx really means that something is broken.

### Which one should you choose?

| You need | HTTP API | REST API |
| --- | --- | --- |
| Routes to functions, own domain name | Yes | Yes |
| Permission for other websites (CORS) | You set it at the API | Your function must send it, too |
| Check of JSON Web Tokens (JWT) | Yes | Yes |
| API keys and limits **for each customer** | No | Yes, but not as protection |
| Check of the request body before your code runs | No | Yes |
| Saved answers (caching) | No | Yes |
| AWS WAF, the web firewall, directly in front | No | Yes |
| A private API inside your network | No | Yes |
| Tracing with X-Ray | No | Yes |
| Streaming a long answer | No | Yes |
| Price for a million requests, US East | $1.00 | $3.50 |

(From the [comparison by AWS](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-vs-rest.html) and the [price list](https://aws.amazon.com/api-gateway/pricing/), December 2026. Larger volumes cost less.)

Two lines need an explanation.

**CORS** is the browser's question: "May a page from another web address read this answer?" With an HTTP API, you configure the answer once, and API Gateway [ignores what your function says](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-cors.html) about it. With a REST API and proxy integration, [your function must send the headers itself](https://docs.aws.amazon.com/apigateway/latest/developerguide/how-to-cors.html). After moving from one to the other, a page may suddenly stop working in the browser, while the same call works in a test tool.

**API keys** tell you who is calling, but they aren't a login. AWS says [not to use them for authentication](https://docs.aws.amazon.com/apigateway/latest/developerguide/api-gateway-api-usage-plans.html), and that a customer can sometimes exceed the limit. So use them for fair sharing, and not for security or for a promise about cost.

**Recommendation:** start with an HTTP API. Take a REST API when you can name the line in this table that you need. Our shop takes an HTTP API.

### Is there a simpler way?

Yes. A function can have its own web address, a **function URL**. There is no extra service and no extra price. But there are also no routes, no limits for each route, and [only IAM or no check at all](https://docs.aws.amazon.com/lambda/latest/dg/apig-http-invoke-decision.html) for who is calling. It fits an internal tool or a single webhook.

### Check your understanding

**Check yourself 15.** An order doesn't exist, and the developer throws a `NotFoundException`. What does the browser see? What do the alarms see?

**Check yourself 16.** A team moves from a REST API to an HTTP API to save money. Which question should they ask before they look at the price? ([Answers](#18-answers-to-the-check-questions))

## 8. API Gateway timeouts: when work is slow

The shop adds a yearly report. It takes 45 seconds. The function's timeout is set to 60, so all should be well. But customers see an error after half a minute.

### Two clocks

There are **two** clocks, and they know nothing about each other.

| Clock | How long | Who reacts |
| --- | --- | --- |
| API Gateway waits for the function | HTTP API: [at most 30 seconds, fixed](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-quotas.html). REST API: [29 by default](https://docs.aws.amazon.com/apigateway/latest/developerguide/api-gateway-execution-service-limits-table.html) | The customer gets an error |
| Lambda's timeout | Up to 30 minutes | The function is stopped |

(For a regional or private REST API, AWS can raise the 29 seconds. That may lower the number of requests your account may send.)

After 30 seconds, API Gateway stops waiting. And the function? **Documented:** [it keeps running](https://docs.aws.amazon.com/lambda/latest/dg/lambda-services.html) until it's done or reaches its own timeout, and you pay for it.

So the customer sees "error", while the work goes on behind the door. Now think of a payment instead of a report.

### Experiment 8: the impatient caller

**Objective.** See what a caller does that waits for less time than the work takes.

This function charges a card. The bank is slow today:

```csharp
public class Pay
{
    public async Task<Answer> Handle(Order order)
    {
        await Task.Delay(3000);                 // the bank is slow today
        Console.WriteLine($"card charged for order {order.Id}");
        return new Answer(order.Id, "paid");
    }
}
```

Our caller uses the AWS SDK. It waits one second, and otherwise keeps the normal settings. Our program calls `InvokeAsync` **once**.

**Predict.** How often is the card charged? The caller gets an error, so perhaps never?

**Observe.**

```text
 0.4 s  caller  InvokeAsync, once
 4.4 s  caller  gives up: TimeoutException, inside TaskCanceledException
 9.4 s  env #1  card charged for order 1001
10.9 s  env #2  card charged for order 1001
11.2 s  env #3  card charged for order 1001
12.5 s  caller  SDK defaults: mode Standard, MaxErrorRetry 2
```

**Explain.** The card was charged **three times**. The caller was told that it failed.

Go through it slowly:

1. The SDK called the function and waited one second. No answer came, so it stopped waiting.
2. But stopping to wait doesn't stop the function. `env #1` went on.
3. The SDK did what it always does with a network problem: it tried again. `env #1` was busy, so `env #2` started. Then the same happened with `env #3`.
4. After three tries, the SDK gave up and threw an error.
5. All three functions finished their work, and nobody was listening.

(The charges come late in our output because starting a container on a laptop takes seconds. The order of events is what counts.)

The last line of the output shows the setting: two retries, on by default.

```mermaid
sequenceDiagram
    participant C as Caller
    participant E1 as env #35;1
    participant E2 as env #35;2
    C->>E1: pay order 1001
    Note over C: waits one second,<br/>then gives up
    C->>E2: pay order 1001, second try
    Note over C: gives up again
    Note over E1: card charged
    Note over E2: card charged
```

*Two of the three tries. "No answer" doesn't mean "not done".*

**Apply.** This isn't special to Lambda. Every caller with a time limit and a retry can do it: a browser, a phone app, a customer who presses the button again. Two rules follow.

- **The outer clock must be longer than the inner one.** The caller waits longest, the function shorter, the calls inside the function shortest. Behind an HTTP API, give the function clearly less than 30 seconds. Then the function can still send a proper answer.
- **"No answer" means "I don't know".** So a second try must be harmless. Chapter 10 shows how.

### What if the work really takes 45 seconds?

Then don't let the customer stand at the door. Split the work in two:

1. `POST /reports` saves the wish, passes the work on, and answers at once with **202 Accepted** and an address, such as `/reports/77`.
2. Another function creates the report in its own time.
3. The browser asks `GET /reports/77` now and then, until the report is ready.

A REST API can also [stream a long answer](https://docs.aws.amazon.com/apigateway/latest/developerguide/response-transfer-mode.html) piece by piece, for up to 15 minutes. That suits text from a language model. In .NET, this is [possible since July 2026](https://aws.amazon.com/blogs/developer/announcing-response-streaming-for-net-on-aws-lambda/), from .NET 8 on, with `Amazon.Lambda.Core` 3.3.0 or later. Older articles still say that .NET can't do it. Streaming doesn't help when a connection breaks in the middle of important work.

### How large may it be?

There are two sizes, too. API Gateway accepts 10 MB. A direct call to Lambda takes [6 MB](https://docs.aws.amazon.com/lambda/latest/dg/gettingstarted-limits.html) for the request and 6 MB for the answer. The smaller one decides. An asynchronous call (chapter 9) takes only 1 MB. And binary files grow by a third, because they're packed as text (Base64).

For pictures and documents, don't send the file through the function at all. The function creates a short-lived upload address for Amazon S3, and the browser sends the file straight there.

### Check your understanding

**Check yourself 17.** The timeout of a function behind an HTTP API is raised from 30 to 120 seconds, "because customers see errors". What changes for the customer? What changes on the bill?

**Check yourself 18.** In experiment 8, would it help to turn off the retries of the SDK? ([Answers](#18-answers-to-the-check-questions))

## 9. Invocation types: three ways to call

After an order, the shop sends a receipt by email. The customer doesn't need to wait for that. Lambda has a second way of calling, made for this:

```csharp
await lambda.InvokeAsync(new InvokeRequest
{
    FunctionName = "receipt",
    InvocationType = InvocationType.Event,          // don't wait for the result
    Payload = """{ "Id": 1001, "Items": ["ring"] }"""
});
```

This is an **asynchronous invocation**. Lambda puts the event into a queue of its own and says "got it", with status 202. It runs the function afterwards.

(Don't confuse this with `async` and `await` in C#. There, a thread doesn't wait. Here, the **caller** doesn't wait.)

Sounds perfect. But if nobody waits, who notices an error?

### Experiment 9: "got it" and three emails

**Objective.** See what the caller learns, and what Lambda does after an error.

This function sends the email. Then it tries to save a copy, and that fails:

```csharp
public class Receipt
{
    public void Handle(Order order)
    {
        Console.WriteLine($"email sent for order {order.Id}");
        throw new InvalidOperationException("The archive is full");
    }
}
```

**Predict.** What does the caller see? How many emails does the customer get?

**Observe.**

```text
1.1 s  caller  answer: 202, error: none, body: 0 bytes
4.8 s  env #1  email sent for order 1001
5.0 s  lambda  try 1 failed: The archive is full
6.1 s  env #1  email sent for order 1001
6.2 s  lambda  try 2 failed: The archive is full
8.4 s  env #1  email sent for order 1001
8.5 s  lambda  try 3 failed: The archive is full
8.5 s  lambda  no tries left, the event goes to the failure destination
```

**Explain.** The caller saw 202 and no error, **before the function had even started**. "Got it" isn't "done".

Then the function failed. Nobody was there to be told, so Lambda acted by itself: it ran the function again, and once more. But the email is sent **before** the error. So the customer got three emails.

**Documented:** after an error, Lambda tries [two more times](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html). It waits one minute before the second try, and two minutes before the third. (In our run, a program of ours played the queue, with one and two seconds.)

**Apply.** A retry repeats the **whole** handler, not only the part that failed. So put the step that may fail first, or make each step safe to repeat.

### What happens after the last try?

By default, the event is **thrown away**. There's no error for anybody, only a log line and a number in the metrics.

So give the function a place for its failures, an **on-failure destination**: a queue, a topic, a storage bucket, an event bus or another function. Lambda sends a record there with the event and the error. The older way is a **dead-letter queue**. It gets the event, but only a short error message with it.

Set this up for **every** function that is called asynchronously. It's one of the first things to check in a review. And put an alarm on it, because a place that nobody looks at doesn't help.

You can also choose fewer retries and a shorter maximum age. If no environment is free, the event waits and, by default, Lambda tries for [up to six hours](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html). A price alert from six hours ago may be worse than none.

### The third way: Lambda asks

Some sources never call anybody. A queue such as Amazon SQS only holds messages until someone fetches them. Here, Lambda runs a reader for you, called an **event source mapping**. It asks the queue, takes a group of messages, and calls your function with them.

If the function succeeds, the reader deletes the messages. If it fails, the **whole group** comes back after a while, also the messages that were already done. Your function can avoid that by [reporting which ones failed](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-errorhandling.html). So the **queue** decides about retries, and not Lambda.

### Who tries again?

For any function, first ask **who calls it**.

| | Direct (synchronous) | Asynchronous | Event source mapping |
| --- | --- | --- | --- |
| Typical callers | API Gateway, function URL, your code | SNS, EventBridge, S3 | SQS, Kinesis, DynamoDB streams |
| Who learns of an error? | The caller | Nobody, unless you set a destination | The reader |
| Who tries again? | Only the caller | Lambda, twice | The source repeats the group |
| No free environment | Refused with 429 | Waits, up to 6 hours | Tried again later |
| Where do failures end? | At the caller | In the destination, or nowhere | Queue: its dead-letter queue. Stream: a destination, if you set one |

API Gateway never repeats a call to Lambda. It [passes the error on](https://docs.aws.amazon.com/lambda/latest/dg/services-apigateway-errors.html). Only the customer's side can try again.

SNS and EventBridge only repeat the handover to Lambda. If your code fails afterwards, Lambda's two retries count.

Two traps hide in the last column:

- **A limit on a function that reads from SQS.** With a small reserved concurrency, the reader still takes messages out of the queue and is then refused. It [tries again](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-errorhandling.html) until the message's visibility timeout is over. Then the message is back in the queue, and one of its deliveries is used up. So a healthy message can end in the dead-letter queue. Set the [maximum concurrency of the event source mapping](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-scaling.html) instead, not above the reserved concurrency.
- **One bad record in a stream.** A stream keeps its order. So a group that fails is repeated, and everything behind it in the same part of the stream waits. By default, this goes on [until the record expires](https://docs.aws.amazon.com/lambda/latest/dg/services-kinesis-parameters.html). Limit the number of tries and set a failure destination.

<!-- pending cross-reference: queues and groups that fail in part, Amazon SQS -->

<!-- pending cross-reference: failed deliveries, Amazon SNS and EventBridge -->

### Direct to Lambda, or through a queue?

**Recommendation:** the asynchronous call is enough for small side jobs. Take a queue when the work matters, when you want to see what waits, or when you need more retries or a steady pace.

### Check your understanding

**Check yourself 19.** The caller of an asynchronous function gets 202, and an hour later the customer still has no email. Where do you look, and in which order?

**Check yourself 20.** During a sale, the account has no free places left. What happens to an order from API Gateway, to an event from SNS, and to a message in SQS? ([Answers](#18-answers-to-the-check-questions))

## 10. Idempotency: the same order twice

Look back at what we have seen. The impatient caller charged a card three times. A retry sent three emails. A customer can press "Buy" twice. AWS adds one more: even without an error, an asynchronous event [can arrive more than once](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html).

So this isn't an accident that good code avoids. It's normal. The function must be able to get the same order twice and do the work **once**. Such an operation is called **idempotent**.

### How do you recognise the same order?

Not by its content. A customer may really want to buy the same ring twice.

The one who sends must say it. The browser creates a key when the customer opens the payment page, and sends the same key with every try:

```text
POST /orders
Idempotency-Key: cart-77
```

Save the key together with the customer's ID from the token. Otherwise, somebody who sends another customer's key gets the other customer's answer.

A new try has the same key. A new order has a new one. The request ID from Lambda or API Gateway doesn't help, because a customer's second try is a new request with a new ID.

### Where do you remember the key?

Not in a field. The second try may reach another environment, as in experiment 8. All environments must see the same list, so it belongs in a database.

The obvious way is "look whether the key exists, and if not, do the work". It has a gap. Two tries at the same moment both look, both find nothing, and both do the work.

So looking and writing must be **one step**. In Amazon DynamoDB, a write can have a condition:

```csharp
static async Task<string> PlaceAsync(string key)
{
    var item = new Dictionary<string, AttributeValue>
    {
        ["Key"] = new(key),
        ["State"] = new("working")
    };
    try
    {
        await _db.PutItemAsync(new PutItemRequest
        {
            TableName = "OrderKeys",
            Item = item,
            ConditionExpression = "attribute_not_exists(#k)", // the first wins
            ExpressionAttributeNames = new() { ["#k"] = "Key" }
        });
    }
    catch (ConditionalCheckFailedException)
    {
        return await ReadAnswerAsync(key);
    }
```

Whoever gets past this point is the only one, and does the work:

```csharp
    var answer = await SaveOrderAsync();                          // the real work
    item["State"] = new("done");
    item["Answer"] = new(answer);
    await _db.PutItemAsync("OrderKeys", item);
    return answer;
}
```

If two tries arrive together, the database lets only one of them write. The other gets an error, and reads the saved answer. In a relational database, a unique key does the same.

We sent the same order twice at the same moment, against a local simulator of DynamoDB:

```text
two at once:  order 1001 accepted  |  409, still working on it
later again:  order 1001 accepted  (saved answer)
another cart: order 1002 accepted
```

### The case that is left

One question remains, and good interviewers ask it. What if the function writes the key and is then stopped by a timeout?

Now the key says "working", and nobody is working. Without a rule, this order is blocked forever. So the note needs an end: "working, until 10:05". After that, another try may take over. Your code must compare the time itself. DynamoDB can delete old entries automatically, but it may take [a few days](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/TTL.html). Taking over is again **one** conditional write, or two late tries both do it.

Our code above doesn't have this end yet. Choose it longer than the function's timeout. Otherwise, a second try starts while the first is still working.

But what did the first try finish before it died? That depends on where the work is:

- **In your own database:** the order may be saved, although the note still says "working". The takeover would save it again. So write the order and "done" in **one transaction**. Then both exist or neither does. This only works if both are in the same database. If your orders are in SQL Server, keep the note there, too.
- **At the payment provider:** your database can't know. Send **the same key** with the charge. Good providers accept such a key and don't charge twice for it. If yours doesn't, ask it for the state of the payment before you try again.

An ordinary error leaves the note at "working", too. If nothing was done yet, remove the note, so that the customer can try again at once.

You don't have to write all this yourself. [Powertools for AWS Lambda](https://docs.aws.amazon.com/powertools/dotnet/utilities/idempotency/) has a ready part for .NET that saves answers, handles two tries at once and lets notes expire.

<!-- pending cross-reference: idempotency and delivery guarantees, System Design (designing for failure) -->

### Check your understanding

**Check yourself 21.** A developer creates the key inside the function, with `Guid.NewGuid()`. What does it protect against?

**Check yourself 22.** The first try is still running, and the second try arrives with the same key. What should the function answer? ([Answers](#18-answers-to-the-check-questions))

## 11. Security: who may do what?

Permissions in Lambda look confusing until you see that there are **three separate questions**. Most errors come from answering the wrong one.

```mermaid
flowchart LR
    C[Customer] -->|"1. Who are you?"| G[API Gateway]
    G -->|"2. May you call<br/>this function?"| L[Function]
    L -->|"3. May you touch<br/>this table?"| D[(Database)]
```

*Three doors, three different locks.*

### 1. Who is the customer?

API Gateway can check this **before** your code runs, with an authorizer.

- **JWT authorizer:** the customer signs in somewhere else and gets a signed token. API Gateway checks the signature, the issuer, the audience and the expiry. This is the usual choice for customers. The function finds the checked facts in the event.
- **IAM:** the caller signs the request with AWS credentials. Good between your own services.
- **Lambda authorizer:** a function of yours decides. Flexible, but it's one more function that costs time, can have a cold start and can fail. Its answers can be kept for a while.

There is a limit you must know. The authorizer answers "Who is this, and may they use this route?" It doesn't answer "Does order 1001 belong to Anna?" **Your code must check that.** If it doesn't, Anna only has to change the number in the address to read Ben's order. This is one of the most common security holes in web APIs.

### 2. Who may call the function?

The function has a list of its own, the **resource-based policy**. It says, for example: "API Gateway may call me, but only from this API and this route."

If this entry is missing, the customer gets a general 5xx error, and the function has **no log**, because it never ran. Tools such as AWS SAM write the entry for you. If you connect the parts by hand, it's easy to forget.

### 3. What may the function do?

The function works with a role, the **execution role**. Lambda takes on this role and gives your code temporary credentials. So you never put AWS keys into the code or the settings.

Give each function its own role, with only what it needs. A function that shows an order may read one table and write its own log, and nothing else. (Without the permission for logs, the function runs, but you see nothing. AWS SAM adds it for you.) If somebody finds a hole in the code, they get one table and not the whole account.

This is also a good reason not to put everything into one large function: one function has one role, and its role is the sum of all needs.

### Secrets

Settings are given to a function as **environment variables**. AWS encrypts them when they're stored. But everybody who may read the function's settings can see them. **Documented:** for passwords and keys, AWS recommends [Secrets Manager](https://docs.aws.amazon.com/lambda/latest/dg/configuration-envvars.html).

Read the secret once and keep it, but not forever. An environment can live for hours. If the password is changed in the meantime, the function must read it again.

### Private networks

A function can reach the internet by default, but not a database in your private network. For that, you connect it to the network (VPC).

And then a classic surprise follows: now it reaches the database, but **no longer the internet**. **Documented:** it [can only reach what is in the VPC](https://docs.aws.amazon.com/lambda/latest/dg/configuration-vpc.html), unless you give the network a way out. You see this as calls that hang until the timeout. So connect a function to the network only if it needs something there.

### Check your understanding

**Check yourself 23.** Customers get an error 500. The function has no log lines at all for the last hour. What do you suspect?

**Check yourself 24.** A JWT authorizer protects `GET /orders/{id}`. What must the function still check? ([Answers](#18-answers-to-the-check-questions))

## 12. Deployments: versions and safe releases

You could click through the AWS website and upload a file. Next month, nobody knows what was set, and the test system looks different from production. So describe everything in a file, keep it in Git, and let a tool build it. This is called **infrastructure as code**.

We use AWS SAM here. AWS CDK and Terraform do the same job.

### The whole thing in one file

First, the API, with its limits and its token check:

```yaml
ShopApi:
  Type: AWS::Serverless::HttpApi
  Properties:
    DefaultRouteSettings:
      ThrottlingRateLimit: 200          # requests per second, a target
      ThrottlingBurstLimit: 100
    Auth:
      DefaultAuthorizer: Customers
      Authorizers:
        Customers:
          IdentitySource: $request.header.Authorization
          JwtConfiguration:
            issuer: https://login.shop.example/
            audience: [shop-api]
```

Then `GetOrder` from chapter 7, with its route, its limits and its role:

```yaml
GetOrder:
  Type: AWS::Serverless::Function
  Properties:
    Runtime: dotnet10
    Handler: Shop::Shop.GetOrder::Handle
    CodeUri: publish/
    MemorySize: 512                     # MB, and CPU grows with it
    Timeout: 10                         # seconds, below the 30 of the API
    ReservedConcurrentExecutions: 50    # what the database can take
    Environment:
      Variables:
        TABLE: !Ref Orders
    Policies:
      - Statement:
          Effect: Allow
          Action: dynamodb:GetItem
          Resource: !GetAtt Orders.Arn
    Events:
      Show:
        Type: HttpApi
        Properties: { ApiId: !Ref ShopApi, Path: "/orders/{id}", Method: GET }
```

You know nearly every line of it from the last chapters. That is the good thing about such a file: a review can discuss "why 50?" before it costs money.

### Versions and aliases

When you upload new code, all customers get it at once. If it's broken, everybody has a broken shop. Can we be more careful?

Lambda has two tools for that:

- A **version** is a photo of the function: its code and nearly all its settings. It gets a number and can never be changed.
- An **alias** is a name that points to a version. `live` points to version 7.

The API calls `live`, and never a number. A release moves the pointer from 7 to 8. If something goes wrong, you move it back. Nothing has to be built or uploaded again, so going back takes seconds.

The code without a number is called `$LATEST`. It changes with every upload. **Recommendation:** never let production point to it. Provisioned concurrency also belongs to a version or an alias. If the API calls another one, you pay for ready environments that nobody uses.

### Ten percent first

An alias can also [point to two versions](https://docs.aws.amazon.com/lambda/latest/dg/configuring-alias-routing.html), with a share for each. So 10% of the orders go to the new version, and 90% to the old one. This is a **canary release**. SAM can do it for you:

```yaml
AutoPublishAlias: live
DeploymentPreference:
  Type: Canary10Percent5Minutes
  Alarms: [!Ref OrderErrors]
```

It sends 10% to the new version and waits five minutes. If the alarm rings, it goes back. If not, all orders go to the new version. This is only as good as the alarm. Without one, you have just made a slow release.

Three things to think of:

- **Both versions run at the same time.** They must both understand the database and the messages. So change a database in steps: first add the new column, then use it, and remove the old one much later.
- **Going back doesn't undo data.** If the new version wrote a new format, the old one must be able to read it. So release the reading first, and the writing later.
- **The choice is made for each call, by chance.** The same customer can get the new version now and the old one a moment later.

### Who updates .NET?

**Documented:** Lambda [updates the runtime by itself](https://docs.aws.amazon.com/lambda/latest/dg/runtimes-update.html), such as a new security fix for .NET 10. That's the good part. It's true for zip files with the default setting. If you deliver a container image, you must build it again yourself. But a runtime also reaches its end. For `dotnet10`, AWS plans [14 November 2028](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtimes.html). With 200 functions, somebody must own the job of moving them all. Plan for it.

### Check your understanding

**Check yourself 25.** Version 8 renames a column in the database and is released as a canary. What happens to the other 90% of the orders?

**Check yourself 26.** Settings are changed directly on `$LATEST` in production, and "it doesn't work". The API calls the alias `live`. Why? ([Answers](#18-answers-to-the-check-questions))

## 13. Logs and metrics: find out what happened

A customer calls: "I got an error at ten past three." You have no server to log in to, and the environment may be gone. What do you have?

### Logs

Everything that your function prints goes to Amazon CloudWatch Logs. Lambda adds a line of its own at the end of every invocation. This example is from the [AWS documentation](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html):

```text
REPORT RequestId: 527cb862-4f5e-49a9-9ae4-a7edc90f0fda
Duration: 3016.78 ms   Billed Duration: 3101 ms
Memory Size: 128 MB    Max Memory Used: 31 MB
Init Duration: 84.00 ms   Status: timeout
```

This one line tells a whole story:

- **`Status: timeout`** says how it ended. `Duration` is just above 3,000, so the limit was three seconds.
- **`Init Duration`** appears only if there was a cold start. After a crash or a timeout, the new start isn't shown separately. It hides in `Duration`.
- **`Max Memory Used`** close to `Memory Size` means that the function may soon run out of memory.
- **`Billed Duration`** is what you pay for. It's 3,017 plus 84, so the cold start is included.

**Recommendation:** write your own log lines as JSON, with the order number in a field of its own. Then you can search for order 1001 in all functions at once. Never log tokens, passwords or card numbers, because many people can read logs. And set how long logs are kept, because by default [they never expire](https://docs.aws.amazon.com/AmazonCloudWatch/latest/logs/Working-with-log-groups-and-streams.html), and you pay for them.

### Follow one request through both services

API Gateway and Lambda have separate logs and separate request IDs. You need a bridge between them. Turn on **access logs** for the API, and write at least these [values](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-logging-variables.html):

| Value | What it tells you |
| --- | --- |
| `$context.requestId` | The ID in API Gateway. The function finds it in the event, so log it there, too. |
| `$context.status` | What the customer got |
| `$context.integrationStatus` | What **Lambda** answered, before your code's own status |
| `$context.integrationErrorMessage` | Why the call failed, for example a missing permission |
| `$context.integrationLatency` | How long the call to Lambda took, with a cold start |
| `$context.responseLatency` | How long the customer waited for API Gateway in total |

The developer guide doesn't say which status an HTTP API sends to the customer when Lambda refuses the call with 429, or when the 30 seconds are over. So test it, and don't build an alarm on a guess. `$context.integrationStatus` and the error message show what really happened.

The two times answer an old argument: is it the API or the function? If both numbers are high, it's the function. If only the second is, look at the API: the authorizer, for example.

### Numbers to watch

| Metric | Question it answers |
| --- | --- |
| `Errors` divided by `Invocations` | How often does my code fail? |
| `Throttles` | Were orders refused? **They count neither as invocations nor as errors.** |
| `Duration`, the 95th or 99th percentile | How slow are the slow ones? An average hides them. |
| `ConcurrentExecutions`, the maximum | How close are we to the limit? |
| `AsyncEventAge` | How long do asynchronous events wait? |
| `AsyncEventsDropped`, `DestinationDeliveryFailures` | How many events did Lambda give up on? They were sent to the destination first, if there is one. Did that fail, too? |
| `5xx` and `Latency` of the API | What does the customer feel? |

(From the [list of metrics](https://docs.aws.amazon.com/lambda/latest/dg/monitoring-metrics-types.html).)

The line about throttles deserves a second look. If all orders are refused, the error rate of the function is **zero**. The dashboard is green, and the shop is closed. So always watch the API as well.

This is the simple alarm that our canary release uses:

```yaml
OrderErrors:
  Type: AWS::CloudWatch::Alarm
  Properties:
    Namespace: AWS/Lambda
    MetricName: Errors
    Dimensions: [{ Name: FunctionName, Value: !Ref GetOrder }]
    Statistic: Sum
    Period: 60
    EvaluationPeriods: 1
    Threshold: 5
    ComparisonOperator: GreaterThanOrEqualToThreshold
    TreatMissingData: notBreaching
```

Is it a good alarm? Do the calculation, because interviewers do. Suppose this function gets three million calls a month, so about 70 a minute. The canary gets 10%, and that's **seven**. For five errors in a minute, most of the canary's calls must fail. A version that breaks one call in five passes the test and reaches everybody.

There are better choices, and each has a price:

- **A longer canary,** for example 30 minutes. More calls are seen, and the release takes longer.
- **A rate instead of a number,** and only for the new version, so that the healthy 90% don't hide it.
- **The 5xx of the API as well.** An error that your code turns into an answer isn't in `Errors`.

### Where do you start?

For a web request that failed, walk from the outside to the inside:

```mermaid
flowchart TD
    A[Customer sees an error] --> B{Status in the<br/>access log?}
    B -->|429| C[API limit reached:<br/>check the route limits]
    B -->|401 or 403| D[Token or authorizer]
    B -->|5xx| E{Did the function<br/>write a log?}
    E -->|No| F[Invocations is zero? Permission<br/>missing or throttled. Otherwise, it<br/>may not write logs]
    E -->|Yes| G{How does the<br/>REPORT line end?}
    G -->|timeout| H[Look at the slow call inside]
    G -->|error| I[Read the exception,<br/>check the memory]
    G -->|no error| J[Wrong answer format, or the<br/>API stopped waiting first]
```

*Each question cuts the possible causes in half.*

For requests that pass through several functions and services, **tracing** shows the whole path with times. AWS X-Ray does this. An HTTP API doesn't take part in X-Ray itself, but the function behind it can.

### Check your understanding

**Check yourself 27.** The function's error rate is zero, and customers complain about errors. Name two causes that fit.

**Check yourself 28.** `Duration` is 200 ms on average. Customers say that it sometimes takes three seconds. Where do you look? ([Answers](#18-answers-to-the-check-questions))

## 14. Cost: what do you pay for?

Lambda's bill has two parts: a small price for each call, and a price for the time multiplied by the memory. The unit is the **GB-second**: one gigabyte for one second.

```text
compute = calls × seconds × memory in GB
```

### Our shop

The shop has three million orders a month. Each takes 0.2 seconds with 512 MB (0.5 GB).

| Part | Calculation | Per month |
| --- | --- | --- |
| Lambda compute | 3,000,000 × 0.2 × 0.5 = 300,000 GB-seconds, at $0.0000166667 | $5.00 |
| Lambda calls | 3 million, at $0.20 for each million | $0.60 |
| HTTP API | 3 million, at $1.00 | $3.00 |
| Total | $5.00 + $0.60 + $3.00 | **$8.60** |

(US East, Intel processors, December 2026, without the free tier, logs, data transfer and database. An HTTP API counts each started 512 KB as one request, and our orders are smaller. Prices from [Lambda](https://aws.amazon.com/lambda/pricing/) and [API Gateway](https://aws.amazon.com/api-gateway/pricing/). With a REST API, the third line is $10.50.)

### What makes it grow

**Waiting.** Suppose the payment provider is slow and each run takes two seconds. The function does nothing but wait, and the compute part rises from $5 to **$50**. You pay for time, not for work. So the worst design is a function that calls another function and waits: you pay for both, one of them for doing nothing.

**Memory that isn't needed.** But don't simply take the least. A function with twice the memory gets twice the processor. If it then takes half the time, it costs the same and is faster. Only a test tells you. [AWS Lambda Power Tuning](https://github.com/alexcasalboni/aws-lambda-power-tuning) runs such a test for you.

**Cold starts.** Since August 2025, [Init is billed](https://aws.amazon.com/blogs/compute/aws-lambda-standardizes-billing-for-init-phase/) for all functions.

**Environments that wait for customers.** Ten provisioned environments with 512 MB cost about **$54** a month, before a single order arrives.

**Surprises.** Set a budget with an alarm on the cost, and an alarm on unusually many calls. The bill tells you a month later.

**Everything around it.** Logs, the API, the network gateway and the database are often more expensive than Lambda. Look at the whole bill.

### When is a server cheaper?

Take a different business, with 100 requests per second, day and night:

| Part | Per month |
| --- | --- |
| Lambda compute, 25.9 million GB-seconds | $432 |
| Lambda calls, 259 million | $52 |
| HTTP API | $259 |
| Total | **$743** |

At 0.2 seconds each, that's a concurrency of only 20. If the requests mostly wait for the database, a few containers can handle it, because one server process works on many waiting requests at once. A Lambda environment works on one.

So calculate the other side, too. Take three containers with one processor and 2 GB each: two for the traffic and one to spare, if one fails. With the [Fargate prices](https://aws.amazon.com/fargate/pricing/) for US East, they cost about **$107** a month. A [load balancer](https://aws.amazon.com/elasticloadbalancing/pricing/) adds roughly $20 to $40. Compare that with the $484 for Lambda alone. The $259 for API Gateway may stay in both.

The weak point of this calculation is "three containers". Only a load test shows whether they're enough. And the traffic must really be steady. With a peak of ten times the average, you also need containers for the peak, and Lambda looks better again.

**Recommendation:** Lambda is strong for traffic that comes and goes, for small amounts and for work started by events. Constant high traffic is where you should calculate. And add the people to the calculation. Nobody has to patch, scale and watch servers. For a small team, that's often worth more than the difference on the bill.

### Check your understanding

**Check yourself 29.** A function waits two seconds for another service. A colleague suggests halving its memory to save money. Could that be right here? ([Answers](#18-answers-to-the-check-questions))

## 15. Seven problems from production

### Problem 1: the database falls over during the sale

**What you see.** At ten o'clock, the database reports "too many connections". Lambda looks healthy.

**What happens.** The traffic rose, and Lambda created hundreds of environments. Each opened its own connections. The database became slow, so each order took longer. Longer orders need even more environments, and so on. The problem feeds itself.

**How to confirm it.** Lay `ConcurrentExecutions` over the number of database connections. They rise together.

**The fix.** At once: set reserved concurrency to what the database can take. Later: add RDS Proxy, keep the pool in each environment very small, or put a queue in front of the writes.

**The trade-off.** With a limit, some customers are refused. That's better than a shop that is down for everybody, but tell the customer clearly to try again.

### Problem 2: customers are charged twice

**What you see.** A few customers have two payments. The log shows no errors, only slow calls.

**What happens.** Experiment 8. Somebody outside waited for less time than the payment took, and tried again.

**How to confirm it.** Search for two invocations with the same order and different request IDs, a few seconds apart.

**The fix.** A key from the customer's side, a claim in the database, and the same key for the payment provider (chapter 10). Then put the clocks in order, with the longest outside.

**The trade-off.** One more write for each order, and a rule for notes that nobody finished.

### Problem 3: a customer sees somebody else's data

**What you see.** Rare, strange reports, impossible to repeat on your own computer.

**The code.** A field, a `static` variable or a singleton that holds something of **one** customer: a list, the current user, a token.

**What happens.** Experiment 2. The next customer meets the same environment.

**How to confirm it.** Write the ID of the environment into the log. It's in `context.LogStreamName`, because each environment writes its own log stream. The wrong answer comes from the same environment as the customer before.

**The fix.** Move the data into the handler. In a test, call the handler twice **on the same object**, with two customers. This one test finds the whole family of bugs.

**The trade-off.** None. This is a security incident, so treat it as one.

### Problem 4: some events never had an effect

**What you see.** Some receipts are missing. Nobody got an error.

**What happens.** The function is called asynchronously. It failed three times, and Lambda threw the event away.

**How to confirm it.** Compare `AsyncEventsReceived` with the successful runs, and look at `AsyncEventsDropped`.

**The fix.** An on-failure destination, an alarm on it, and a way to send the events again after the repair. The function must be idempotent, or sending again causes problem 2.

**The trade-off.** Somebody has to look at the failures. Decide who.

### Problem 5: everything hangs after "a small network change"

**What you see.** The function runs into its timeout at each call. The code didn't change.

**What happens.** Somebody connected the function to the private network to reach a database. Now the way to the internet is gone, and the call to the payment provider waits for an answer that can't come.

**How to confirm it.** Calls inside the network work, and calls to the outside hang. The time of the change fits.

**The fix.** Give the network a way out (a NAT gateway), use private endpoints for AWS services, or split the function in two: one inside the network and one outside.

**The trade-off.** A NAT gateway has a price for each hour and for the data.

### Problem 6: a quiet function stops the shop

**What you see.** The order function is throttled, although the number of orders is normal.

**What happens.** Another function in the same account uses up the shared 1,000 places. Perhaps somebody loaded a million files into a bucket, and each one starts a function.

**How to confirm it.** Look at the concurrency of the **account**, then at each function.

**The fix.** Reserve places for the important function, and limit the greedy one. In the long run, give important systems an account of their own.

**The trade-off.** Reserved places are lost to all others.

### Problem 7: a function that calls itself

**What you see.** The bill jumps, and the number of invocations never goes down, even at night.

**What happens.** A function reacts to each change in the orders table. It then writes "last checked" with the time into the **same** table. That's a change, so the function runs again.

**How to confirm it.** The time between the runs is short and regular, and the input of one run is the output of the last.

**The fix.** At once: disable the event source mapping. Then react only to new orders, or write the result into another table.

Doesn't Lambda stop such loops? **Documented:** [it does](https://docs.aws.amazon.com/lambda/latest/dg/invocation-recursion.html), after about 16 rounds, if the loop goes through SQS, SNS, S3 or an EventBridge custom bus, and if your AWS SDK is new enough. A loop through DynamoDB isn't detected. And 16 rounds for every file or message is still an expensive mistake.

**The trade-off.** While the mapping is off, the changes wait in the stream. DynamoDB keeps them for [24 hours](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/Streams.html), so the repair can't take longer.

### From symptom to cause

| What you see | Look first at | Chapter |
| --- | --- | --- |
| Error at the customer after 29 or 30 seconds | The function is slower than the API waits | 8 |
| Error, and no log from the function | Permission missing, or throttled | 11, 4 |
| 502 behind a REST API, and the function reports success | Wrong answer format | 7 |
| Slow only sometimes | Cold starts, or a slow call to the outside | 5, 13 |
| Work done two or three times | A retry from outside, or from Lambda | 8, 9 |
| Work never done, and no error | A lost asynchronous event, or work after the answer | 9, 3 |
| Data of another customer | A field that survived | 3 |
| Errors rise together with the traffic | Connections or limits behind the function | 4 |

## 16. Architecture and design

### One big function or many small ones?

The shop's API has 25 routes. You can build 25 functions, or one function that handles them all.

The one big function isn't as wrong as people say. You can take an ordinary ASP.NET Core application and [run it in Lambda](https://docs.aws.amazon.com/lambda/latest/dg/csharp-package-asp.html) with one extra line:

```csharp
builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);
```

The team keeps its routes, its middleware and its tests, and the application can move to a container later.

| | One function for each route | One function for the whole API |
| --- | --- | --- |
| Permissions | Exactly what the route needs | The sum of all routes |
| Memory, timeout, limits | Set for each route | One setting for all |
| Cold starts | Small, but one for each function | Larger, but fewer, because all routes keep it warm |
| A bad release | Hits one route | Hits everything |
| Work for the team | Many parts to build and watch | One familiar application |

**Recommendation:** cut where the **needs** differ, and not at every route. Our shop has one function for the ordinary order routes. The payment has its own, with a strict role and its own limit. The report has its own, because it needs much memory and a long time.

### Don't let functions wait for functions

If the order function calls the stock function, and that one calls the price function, then:

- you pay three times for the same waiting
- one customer needs three places of your concurrency
- three timeouts must fit into each other
- if the last one fails, the first has perhaps already saved something

If the pieces always belong together, put them into **one** function and call a normal method. If they don't need an answer, pass an event on. And if the steps must happen in order, with waiting and undoing, use a tool that remembers where it is: [AWS Step Functions](https://docs.aws.amazon.com/step-functions/latest/dg/welcome.html), or [durable functions](https://docs.aws.amazon.com/lambda/latest/dg/durable-functions.html), a part of Lambda that saves its progress and can wait up to a year.

### Lambda, or something else?

| Take | When |
| --- | --- |
| A Lambda function | Work started by events, traffic that comes and goes, pieces that end in seconds or minutes |
| Containers, for example on Amazon ECS | Constant high traffic, long connections, programs that keep much in memory, full control of the machine |
| [Lambda Managed Instances](https://docs.aws.amazon.com/lambda/latest/dg/lambda-managed-instances.html) | You want the Lambda way of working with steady, high traffic. One environment can handle several requests at once, so shared fields need the same care as in a web server. |
| [Lambda Web Functions](https://docs.aws.amazon.com/lambda/latest/dg/web-functions.html) | New in 2026: a normal web server without API Gateway, with several requests in each environment. For Node.js and Python, not for .NET. |

Ask three questions, in this order. **Shape:** does the work come in bursts or all the time? **Limits:** does it fit into 30 minutes, 6 MB, and one request for each environment? **People:** who runs it at night, and what do they know?

### Can we leave Lambda again?

"We'll be locked in" is a common objection. Look at where the ties really are. If all your logic sits in the handler and works with AWS types, moving is hard. If the handler only translates, and calls ordinary classes, moving the code takes days:

```csharp
public async Task<APIGatewayHttpApiV2ProxyResponse> Handle(
    APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
{
    var command = Read(request);                       // AWS types end here
    var result = await _checkout.PlaceAsync(command);  // ordinary code
    return Write(result);
}
```

Where does `_checkout` come from? Build the services once, in the constructor. But an object that belongs to one order, such as an EF Core `DbContext`, needs a new scope for each invocation. Otherwise, experiment 2 happens again, this time with a database. The guide to [dependency injection](../dotnet/dependency-injection.md) explains scopes.

The ties are stronger around the code: permissions, events, monitoring and the habits of the team. That isn't bad. It's a price, and you should know it. This style also makes `_checkout` easy to test without Lambda. What no local test shows are permissions, limits and timeouts. For those, you need a real test environment.

### When many teams use it

One function is easy. Three hundred functions from twelve teams are a different task. These decisions are larger than one team:

- **Accounts.** The 1,000 places are for an account and Region. If all teams share one account, one team's mistake stops the others. Separate accounts for important systems are the strongest wall that AWS offers.
- **A common start.** A template with logs, alarms, a failure destination, limits and a role. A new function should be healthy from its first day, without heroism.
- **A budget for shared systems.** The database can take 400 connections. Who gets how many? Somebody must keep this list, or the teams find out during the sale.
- **Ownership.** Each function has a team, and each failure destination has a reader. Runtimes end, so somebody must see which functions are old.
- **A rule for exceptions.** "Lambda first, and containers with a reason" is a good rule. "Lambda always" isn't.

### What if a data centre fails?

An AWS Region has several separate locations, called Availability Zones. **Documented:** Lambda [runs your function in several of them](https://docs.aws.amazon.com/lambda/latest/dg/security-resilience.html). If you connect it to a private network, that depends on **you**: give it subnets in at least two zones. The database behind it needs the same care.

If a whole Region fails, nothing moves by itself. You need the function, the API and above all the **data** in a second Region, and a way to send customers there. The code is the easy part. The hard questions are how much data you may lose, and who practises the move. For many shops, the honest answer is: we accept this risk, and we have written it down.

### When not to use Lambda

- The traffic is high and steady, and the calculation from chapter 14 says no.
- Each answer must be fast, always, and you'd pay for ready environments all day.
- The work needs open connections for a long time, or data in memory that must not disappear.
- The team knows containers well and has no problem that Lambda would solve.

### Check your understanding

**Check yourself 30.** A team splits its API into 25 functions, each used a few times an hour. Customers complain that it's slow. Why?

**Check yourself 31.** The database allows 400 connections. Three functions use it. Without limits, what decides who gets them? What would you do? ([Answers](#18-answers-to-the-check-questions))

## 17. Preparing for the interview

You've read the explanations. An interview asks for something else: say it aloud, in your own words, in about a minute, and then survive the next question.

### How a good answer is built

For a "how does it work" question, use four steps:

1. **The problem,** in one sentence.
2. **The mechanism:** who does what, in which order.
3. **The failure:** what happens when it breaks or happens twice.
4. **The price:** what you give up.

Most people stop after step 2. Steps 3 and 4 are where experience shows.

### What separates the levels

The difference isn't a longer answer. It's the size of the decision. Take one problem: **the order function is throttled during the sale.**

- **Senior:** finds the cause and repairs it. *Is it the function's own limit or the account? Why did the duration rise? Correct the slow call, set a sensible limit, add the alarm that was missing.*
- **Staff:** makes sure that it can't spread. *Which functions share this account and this database? Divide the connections between them. Decide what may be refused, what may wait in a queue and what must always work. Put it into the template that all teams use.*
- **Principal:** asks whether the arrangement is right. *Should payments share an account with reports at all? What does a minute of downtime cost, against the price of separation? Is Lambda still right for this traffic in two years, and who will run it?*

### Explain it aloud

Take one topic, set a timer for one minute, and speak. Then compare with the points.

**1. What happens from the click to the answer?** (chapters [3](#3-execution-environment-where-code-runs), [7](#7-api-gateway-a-front-door-for-lambda))

- API Gateway finds the route, checks the token and the limits, and calls Lambda directly
- A free environment, or a new one with Init
- The handler, the answer in the right format, then freezing
- One failure: no free place, or the 30 seconds

**2. What is a cold start, and what do you do about it?** (chapter [5](#5-cold-starts-why-the-first-order-is-slow))

- It happens when no **free** environment exists, so also during growth
- What it consists of, and which part is yours
- First ask whether it matters. Then less code, more memory, compiling at build time, SnapStart, provisioned concurrency
- The price of each step

**3. Reserved or provisioned concurrency?** (chapters [4](#4-concurrency-many-orders-at-once), [5](#5-cold-starts-why-the-first-order-is-slow))

- A wall on both sides, against environments that are ready
- An example for each, and a different tool when the source is SQS
- They cost differently, and can be used together

**4. What happens when a function fails?** (chapters [6](#6-errors-and-timeouts-stopped-halfway), [9](#9-invocation-types-three-ways-to-call))

- "It depends on who called it", then the three ways
- Who tries again, how often, and where the event ends
- Why the code must be safe to repeat

**5. How do you stop a customer from paying twice?** (chapters [8](#8-api-gateway-timeouts-when-work-is-slow), [10](#10-idempotency-the-same-order-twice))

- "No answer" isn't "not done"
- A key from the customer's side, looking and writing in one step
- The first try can die before or after the work: one transaction for your own data, the same key for the provider

### Questions, with the points of a good answer

Answer first. Then look.

**1. "Is Lambda stateless?"** (chapter [3](#3-execution-environment-where-code-runs))

*What they evaluate:* Whether you know what survives between two requests, or only repeat the word.

- The environment does keep memory and `/tmp`, but nothing is promised
- Use: clients and caches. Danger: data of one customer
- Durable data goes outside
- *Follow-up: how would you find such a bug? Two calls on the same object in a test, and the log stream in production.*

**2. "Your function takes 40 seconds behind an API. What do you do?"** (chapter [8](#8-api-gateway-timeouts-when-work-is-slow))

*What they evaluate:* Whether you see that the caller and the function have separate limits, and redesign the flow instead of raising a number.

- Name the two clocks, and say that the function goes on after the error
- First ask why it takes 40 seconds
- 202 with an address to ask, and a queue or an asynchronous call
- *Follow-up: the customer closes the browser. What now? The work goes on. The state is saved under the ID, so they can come back.*

**3. "HTTP API or REST API?"** (chapter [7](#7-api-gateway-a-front-door-for-lambda))

*What they evaluate:* Whether you choose from requirements, and know what a change breaks.

- Begin with needs, not with price
- Name two or three features that decide it
- The different handling of answers, if you move from one to the other
- *Follow-up: do API keys protect your API? No. They count and share, but they aren't a login, and the limits aren't exact.*
- *Follow-up: you need limits for each customer, but also the lower price? Then you build a shared counter. It costs one more call, it can fail, and a refused request has already started your function.*

**4. "How do you protect a relational database behind Lambda?"** (chapter [4](#4-concurrency-many-orders-at-once))

*What they evaluate:* Whether you look at what stands behind the function, and can decide who has to wait.

- One environment, one set of connections, so a pool doesn't help
- Limit, proxy, queue, and what each one costs
- *Follow-up: the limit is reached. What does the customer see? An error, and the developer guide doesn't give the exact status for an HTTP API, so test it. The real decision: refuse, queue, or offer less, such as the shop without recommendations.*
- *Follow-up: the same function reads from SQS. Is your limit still right? No, limit the event source mapping (chapter 9).*

**5. "How do you release a function safely?"** (chapter [12](#12-deployments-versions-and-safe-releases))

*What they evaluate:* Whether you plan the way back before the release, for the code and for the data.

- Code as configuration, versions, an alias, a canary with an alarm
- Two versions run together, so the data must fit both
- *Follow-up: the new version has already written data in a new format, and you go back. What happens? The old version must be able to read it. If it can't, you can only go forward, and you should know that before the release.*
- *Follow-up: how many requests does your canary see? Chapter 13 has the calculation.*

**6. "The bill has tripled. How do you find out why?"** (chapters [14](#14-cost-what-do-you-pay-for), [15](#15-seven-problems-from-production))

*What they evaluate:* Whether you divide a problem and measure, or guess.

- Split it: calls, duration, memory, and the services around Lambda
- More calls (retries, a loop), longer calls (a slow partner), or more logs
- *Follow-up: which alarm would have told you on the first day? One on the number of calls and one on the daily cost.*

**7. "When would you not use Lambda?"** (chapter [16](#16-architecture-and-design))

*What they evaluate:* Whether you can argue against a tool you like, with numbers.

- Shape, limits, people
- A number: requests per second multiplied by the duration, compared with containers
- *Follow-up: the team loves Lambda. How do you convince them, or do you? Agree on the criteria first, then test one function with real traffic. Be ready to lose.*

**8. "Who may read order 1001?"** (chapter [11](#11-security-who-may-do-what))

*What they evaluate:* Whether you separate knowing the customer from checking what belongs to them.

- Three locks: customer, call, role
- The authorizer doesn't know who owns the order
- *Follow-up: where do you put this check, so that no route forgets it? In the query itself: read the order by its ID **and** the customer. And test every route with a second customer.*

### Scenarios

**Scenario A: repair it.** *Since this morning, one in fifty orders fails with a general error. The function reports no errors. There was a release yesterday evening.*

Points: the access log of the API first. Compare what the customer got with what Lambda answered. Throttled, missing permission, wrong format, or an API that stopped waiting? Does the time of the release fit? Move the alias back first, and search afterwards. Which test or alarm was missing?

**Scenario B: prevent it.** *Four teams have functions that use the same database. In the last three months, there were three outages, each caused by a different team.*

Points: it isn't three mistakes. It's one missing rule. How many connections exist, and who gets them? Limits in the common template, a proxy, and queues for everything that may wait. What happens when a team needs more? Which signs show the problem before customers feel it? How do you bring in the rule without blocking four teams?

**Scenario C: decide.** *A company has 300 functions in one account. It costs 40,000 dollars a month, two outages spread from one system to another, and a manager asks for a move to containers.*

Points: understand the numbers before you answer. Which ten functions cause most of the cost? Those with steady traffic may be better in containers, and the other 290 may not be. The outages come from the shared account, and containers don't solve that. Compare the price of the move, the skills and the risk. Suggest steps that can be stopped, and say what you would measure to know that you were wrong.

### From your own work

Prepare two or three short stories of your own:

- Something was done twice, or got lost. How did you notice?
- A system that broke because something behind it couldn't grow. What was the first sign?
- A decision for or against a cloud service. What would you decide today?
- A release that went wrong. How long did it take to go back, and why?

If you haven't used Lambda in production, say so, and take an example from your own systems.

### Are you ready?

You are, if you can do these without the guide:

- draw the path of a request, and say what happens when each arrow breaks
- calculate the concurrency, and say who tries again and where a failed event ends
- explain why one call can charge a card three times, and how to prevent it
- find the cause of a 5xx, and give one good reason **against** Lambda

## 18. Answers to the check questions

### Chapter 1

1. **Not for this reason.** Lambda saves money when nothing happens. This program is nearly always busy. There may be other reasons, such as less work for the team.
2. **Everything behind the code.** The database, the payment provider and the account's limits don't grow by themselves. Lambda moves the bottleneck. It doesn't remove it.

### Chapter 2

3. **A new connection for each order.** Every connection has to be opened and secured first, and that takes time in each call. In the constructor, it happens once for each environment.
4. **No.** The field counts the orders of one environment. Another environment has its own field, and all of them can disappear. The number belongs in a database.

### Chapter 3

5. **Probably, but not surely.** After three quiet hours, the environment was most likely removed. That's the unpleasant part: the bug hides when there is little traffic and appears when the shop is busy.
6. **Save the list in `/tmp`.** Then the next order in this environment finds it. The code must check whether the file exists, whether it's complete and how old it is. After a timeout, a half written file may be there.
7. **The last lines stay in memory.** After the answer, the environment is frozen and the timer doesn't run. The lines are sent later with another order, or never. Write them out before the handler returns.

### Chapter 4

8. **10 before, 200 after.** 50 × 0.2 = 10, and 50 × 4 = 200. The number of customers is the same.
9. **Reserved is also a maximum.** The function may use its 100 and nothing else, even when the account is empty.
10. **One.** The handler makes one query at a time, so the other nine connections are of no use. With 300 environments, that can be 2,700 useless connections. Set the pool to a very small number.

### Chapter 5

11. **29.** One customer meets the warm environment. All others need their own, unless one becomes free in time.
12. **Whether more than 20 orders come at once in the evening.** The metric `ProvisionedConcurrencySpilloverInvocations` shows it. Order 21 gets an ordinary environment, with a cold start if none is free.

### Chapter 6

13. **The card is charged, and the database says it isn't.** The timeout stopped the work between two steps. The next try might charge again. Chapter 10 has the solution.
14. **None.** After ten seconds, the process is stopped, long before the HTTP client gives up. Only Lambda writes a line about the timeout. That's why the inner limit must be shorter.

### Chapter 7

15. **The browser sees a general 5xx error,** with no word about the order. The alarms see an error of the function, although nothing is broken. Return 404 instead.
16. **Which features of the REST API do we use?** For example keys for each customer, the check of the body, caching or the web firewall. After that: do all functions return the full format?

### Chapter 8

17. **Nothing for the customer.** The API still stops after 30 seconds. But the function now runs up to 120, and you pay for it. It also holds its place for longer, so throttling becomes more likely.
18. **Only a little.** This caller would charge once. But the customer still sees an error and presses the button again. Turning off retries hides one cause. A key solves all of them.

### Chapter 9

19. **At the function, not at the caller.** 202 only means that Lambda has the event. First the failure destination, then the function's log and `Errors`, then `AsyncEventAge` and `Throttles`, to see whether it's still waiting.
20. **The order is refused at once,** and the customer sees an error. **The event waits** in Lambda's queue, for up to six hours. **The message goes back** to SQS and comes later. But each round uses up one delivery, so after a long shortage it can end in the dead-letter queue. The same shortage has three different results, because three different callers are waiting.

### Chapter 10

21. **Against nothing.** Each try creates a new key, so no two tries look the same. The key must come from the one who sends, and stay the same for all tries.
22. **"Still in progress."** It must not start the work again, and it has no result yet. Status 409 with a clear text is common, and the customer's side asks again a moment later.

### Chapter 11

23. **Probably, the function never runs.** `Invocations` shows it. Either API Gateway may not call it (the resource-based policy), or it's throttled. The access log shows which one it is. If it does run, its role may not write logs.
24. **Whether this order belongs to this customer.** The authorizer checked the token, and not the order.

### Chapter 12

25. **They fail.** The old version is looking for the old name. Both versions run at the same time, so the change must be split: add, use, and remove later.
26. **`live` points to a numbered version.** A version is a photo, and a change to `$LATEST` doesn't reach it. A new version is needed, and `live` must point to it.

### Chapter 13

27. **For example, throttling and a missing permission.** In both cases, the function doesn't run, so it counts no error. A third one: the API stops waiting, and the function finishes successfully later.
28. **At the 99th percentile, and at `Init Duration` in the log.** The average hides the few slow ones. `Duration` doesn't include the cold start.

### Chapter 14

29. **Yes, here it could be.** The time is spent waiting, and a faster processor doesn't make another service faster. But check that the memory is still enough and that Init doesn't become too slow. Even better: don't wait.

### Chapter 16

30. **Nearly every call is a cold start.** Each function has its own environments, and they're removed between two calls. In one function, all routes together would keep it warm.
31. **The first one to grow gets them.** That's a race, and not a decision. Divide the 400, keep some for the operators, set reserved concurrency for each function so that the sum fits, and put a proxy in front.

## 19. Brush up

Read this chapter when you know the guide and need it back in about 15 minutes. Cover the text after each bold name, say what you know, and then compare. If an item doesn't come back to you quickly, follow its link. As in the whole guide, "function" means an Event Function, and the numbers are from December 2026.

### The function and its environment

**What Lambda is** ([chapter 1](#1-lambda-code-without-your-own-server)). You give AWS your code, and AWS runs it when an event arrives. You pay for the calls, and for the time multiplied by the memory. In return, you don't control where the code runs or how long that place exists. **Remember:** the servers are no longer your job. The limits of the database behind them still are.

**The names** ([chapter 2](#2-the-handler-your-first-function)). The **handler** is the method that Lambda calls. The **event** is its input, always JSON. The **context** knows the ID of this run and the time that is left. One run is an **invocation**.

**The execution environment** ([chapter 3](#the-life-of-one-environment)). **Init** runs once: your code is loaded, .NET starts, and the constructor runs. Then the environment works on one request at a time, and it's frozen in between. Lambda alone decides when it disappears. **Remember:** clients and settings belong in fields. Data of one customer never does, because the next customer may meet the same object.

**Work after the answer** ([chapter 3](#experiment-3-the-email-that-waits)). When the handler returns, everything that isn't finished stops in the middle. It goes on during a later request, or never. **Remember:** `await` everything, or give the work to something that lasts, such as a queue.

### Many requests at once

**Concurrency** ([chapter 4](#concurrency)). It's the number of requests in progress at the same time. On average, that's requests per second × seconds per request. **Remember:** if a database becomes slow, concurrency rises without one extra customer.

**Throttling** ([chapter 4](#where-it-ends)). If no environment is free and none may be created, Lambda refuses the request. A direct call gets status 429 at once. **Remember:** throttles count neither as invocations nor as errors, so the function's error rate can be zero while the shop is closed.

**Reserved or provisioned** ([chapter 5](#what-to-do-about-it-in-this-order)). **Reserved concurrency** is a wall on both sides: nobody else can take these places, and the function can't use more. It has no extra price. **Provisioned concurrency** keeps environments ready, and you pay for them all day. **Remember:** only provisioned prevents cold starts, and only up to its number.

**Cold starts** ([chapter 5](#when-does-it-happen)). They happen whenever no **free** environment exists: after a quiet time, while traffic grows, and after a release or a crash. First ask whether it matters. Then load less, give more memory (the processor grows with it), compile at build time, use SnapStart, or pay for provisioned concurrency. **Remember:** a timer that calls the function keeps only one environment warm.

**The database behind it** ([chapter 4](#your-database-cant-grow-like-that)). Each environment has its own connections, so a normal connection pool doesn't limit the total. Limit the function, put a proxy in between, or let the work wait in a queue. **Remember:** a limit refuses some customers. Without one, the database may fail for all of them.

### When something fails

**A timeout** ([chapter 6](#experiment-6-the-printer-hangs)). Lambda stops the process. `finally` and `Dispose` don't run, and fields are gone. Files in `/tmp` stay, and so does everything that was already saved. **Remember:** a timeout isn't an undo. Give the calls inside a shorter limit than the function, so that your code can still react.

**An error in the code** ([chapter 6](#an-ordinary-error)). If you call Lambda directly with the SDK, the HTTP status is still 200. The error is in `FunctionError`, and the caller must check it.

**Two clocks** ([chapter 8](#two-clocks)). API Gateway stops waiting after about half a minute. The function doesn't know that. It keeps running, finishes its work, and you pay for it. **Remember:** the outer clock must be the longest, and "no answer" means "I don't know", not "not done". For long work, answer 202 with an address to ask.

**Who tries again** ([chapter 9](#who-tries-again)). It depends on who called:

| Way of calling | Who tries again | Where a failure ends |
| --- | --- | --- |
| Direct, such as API Gateway | Only the caller. API Gateway doesn't. | At the caller |
| Asynchronous, such as SNS or S3 | Lambda, two more times | In the failure destination. Without one, the event is thrown away. |
| Event source mapping, such as SQS | The source gives the whole group again | For SQS, in the queue's dead-letter queue. For a stream, in a destination, if you set one. |

**The same order twice** ([chapter 10](#10-idempotency-the-same-order-twice)). An operation is **idempotent** if repeating it does the work only once. The sender creates a key and sends it with every try. The function saves it with **one** conditional write, because "look first, then write" lets two tries through. **Remember:** the function can die halfway. Save the order and "done" in one transaction, send the same key to the payment provider, and let the note "working" expire later than the function's timeout.

### The API and its locks

**HTTP API or REST API** ([chapter 7](#which-one-should-you-choose)). The HTTP API is simpler and cheaper. Take a REST API if you can name the feature you need, such as limits for each customer, checking the body, caching, the web firewall in front or a private API. **Remember:** they read answers differently. Without a status, an HTTP API with format 2.0 assumes 200, and a REST API answers 502. So always return the full format.

**Two limits** ([chapter 7](#two-places-that-can-say-no)). API Gateway counts requests **per second**. Lambda counts requests **in progress**. **Remember:** if each request becomes slower, only Lambda notices.

**Three locks** ([chapter 11](#11-security-who-may-do-what)). The **authorizer** checks who the customer is. The **resource-based policy** says who may call the function. The **execution role** says what the function may do. **Remember:** no authorizer knows whether order 1001 belongs to Anna. Your code must check that.

### Running and deciding

**Releases** ([chapter 12](#versions-and-aliases)). A **version** never changes, and an **alias** points to one. Going back means moving the alias. A canary sends a small share to the new version first, and it's only as good as its alarm. **Remember:** both versions run at the same time, so the data must fit both.

**Finding the cause** ([chapter 13](#where-do-you-start)). Go from the outside to the inside: the status in the API's access log, then whether the function wrote a log, then its `REPORT` line. **Remember:** no log at all often means that the function never ran, because of a missing permission or throttling.

**Cost** ([chapter 14](#what-makes-it-grow)). You pay for time, and waiting is time, too. **Remember:** twice the memory costs the same if the function then needs half the time. Measure it.

**Lambda or containers** ([chapter 16](#lambda-or-something-else)). Lambda fits work that comes in bursts or is started by events. For constant high traffic, long connections or data that must stay in memory, compare it with containers. **Remember:** calculate the people, too, and not only the bill.

### Defaults and limits

| What | Value | Chapter |
| --- | --- | --- |
| Timeout of a function | 3 seconds by default, at most 30 minutes | [6](#the-time-limit) |
| Memory | 128 MB by default. At 1,769 MB, one full virtual processor | [5](#what-to-do-about-it-in-this-order) |
| Concurrency | 1,000 for each account and Region by default, shared by all functions. AWS can raise it. | [4](#where-it-ends) |
| Growth of one function | 1,000 more environments every 10 seconds, fixed | [4](#where-it-ends) |
| How long the API waits | HTTP API: at most 30 seconds, fixed. REST API: 29 by default, and AWS can raise it for a regional or private one | [8](#two-clocks) |
| Size of a request | API Gateway 10 MB, direct call 6 MB, asynchronous call 1 MB | [8](#how-large-may-it-be) |
| Asynchronous errors | Two more tries, after one and then two minutes | [9](#experiment-9-got-it-and-three-emails) |
| Asynchronous event without a free environment | Waits up to 6 hours by default | [9](#what-happens-after-the-last-try) |

### Easy to get wrong

| People say | What is true | Chapter |
| --- | --- | --- |
| "Lambda is stateless." | It may keep your state, but it never promises to. | [3](#so-is-lambda-stateless) |
| "202 means that it worked." | Lambda has the event. The function may not even have started. | [9](#experiment-9-got-it-and-three-emails) |
| "The caller got an error, so nothing happened." | The function may still finish, and a retry may do the work again. | [8](#experiment-8-the-impatient-caller) |
| "An API key protects the API." | It tells you who is calling. It isn't a login, and its limits aren't exact. | [7](#which-one-should-you-choose) |
| "Lambda stops endless loops." | Only on some paths, and after about 16 rounds. A loop through DynamoDB isn't detected. | [15](#problem-7-a-function-that-calls-itself) |

### Quick scenarios

Cover the middle column, and answer first.

| What happens if ... | Result | Chapter |
| --- | --- | --- |
| 50 requests arrive per second, and each needs 4 seconds instead of 0.2? | Concurrency rises from 10 to 200, and so do the database connections. | [4](#concurrency) |
| the timeout strikes after the card is charged, but before "paid" is saved? | The customer has paid, and your database doesn't know. Without a key, the next try may charge again. | [10](#the-case-that-is-left) |
| you connect a function to a private network, and its calls to the internet hang? | The network has no way out. Add a NAT gateway, or split the function. | [15](#problem-5-everything-hangs-after-a-small-network-change) |
| a canary release renames a database column? | The old version still gets most of the orders and fails. Add first, remove much later. | [12](#ten-percent-first) |
| a function that reads from SQS has a small reserved concurrency? | Healthy messages can end in the dead-letter queue. Limit the event source mapping instead. | [9](#who-tries-again) |

## 20. Sources

Read in December 2026.

**AWS Lambda**

- [What is Lambda, and the names of its parts](https://docs.aws.amazon.com/lambda/latest/dg/welcome.html)
- [The execution environment and its life](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtime-environment.html)
- [Concurrency](https://docs.aws.amazon.com/lambda/latest/dg/lambda-concurrency.html), [reserved concurrency](https://docs.aws.amazon.com/lambda/latest/dg/configuration-concurrency.html), [provisioned concurrency](https://docs.aws.amazon.com/lambda/latest/dg/provisioned-concurrency.html) and [how fast it grows](https://docs.aws.amazon.com/lambda/latest/dg/scaling-behavior.html)
- [Limits](https://docs.aws.amazon.com/lambda/latest/dg/gettingstarted-limits.html), [timeout](https://docs.aws.amazon.com/lambda/latest/dg/configuration-timeout.html), [memory](https://docs.aws.amazon.com/lambda/latest/dg/configuration-memory.html) and [the news about 30 minutes](https://aws.amazon.com/about-aws/whats-new/2026/11/aws-lambda-30-minute-ondemand-event-functions/)
- [Asynchronous calls](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async.html), [their errors](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html) and [failure destinations](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-retain-records.html)
- [Retries](https://docs.aws.amazon.com/lambda/latest/dg/invocation-retries.html), [event source mappings](https://docs.aws.amazon.com/lambda/latest/dg/invocation-eventsourcemapping.html) and [how long callers wait](https://docs.aws.amazon.com/lambda/latest/dg/lambda-services.html)
- [SnapStart](https://docs.aws.amazon.com/lambda/latest/dg/snapstart.html), [versions](https://docs.aws.amazon.com/lambda/latest/dg/configuration-versions.html), [weighted aliases](https://docs.aws.amazon.com/lambda/latest/dg/configuring-alias-routing.html) and [runtimes](https://docs.aws.amazon.com/lambda/latest/dg/lambda-runtimes.html)
- [Execution role](https://docs.aws.amazon.com/lambda/latest/dg/lambda-intro-execution-role.html), [private networks](https://docs.aws.amazon.com/lambda/latest/dg/configuration-vpc.html), [settings](https://docs.aws.amazon.com/lambda/latest/dg/configuration-envvars.html), [databases](https://docs.aws.amazon.com/lambda/latest/dg/services-rds.html) and [loops](https://docs.aws.amazon.com/lambda/latest/dg/invocation-recursion.html)
- [Metrics](https://docs.aws.amazon.com/lambda/latest/dg/monitoring-metrics-types.html), [prices](https://aws.amazon.com/lambda/pricing/) and [billing of Init](https://aws.amazon.com/blogs/compute/aws-lambda-standardizes-billing-for-init-phase/)

**Amazon API Gateway**

- [HTTP API or REST API](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-vs-rest.html) and [prices](https://aws.amazon.com/api-gateway/pricing/)
- [Lambda behind an HTTP API](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-develop-integrations-lambda.html) and [errors of the function](https://docs.aws.amazon.com/lambda/latest/dg/services-apigateway-errors.html)
- Limits of [HTTP APIs](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-quotas.html) and [REST APIs](https://docs.aws.amazon.com/apigateway/latest/developerguide/api-gateway-execution-service-limits-table.html), and [throttling](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-throttling.html)
- [JWT authorizers](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-jwt-authorizer.html), [values for the access log](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-logging-variables.html) and [streaming](https://docs.aws.amazon.com/apigateway/latest/developerguide/response-transfer-mode.html)

**How the experiments were run.** On one Windows laptop, in December 2026, with .NET 10 and without an AWS account. Each environment was a container with AWS's own Lambda image for .NET 10, which includes the [Runtime Interface Emulator](https://github.com/aws/aws-lambda-runtime-interface-emulator). So the start, the handler, the timeout and the reset come from AWS's own code. The calls used the real AWS SDK for .NET. For experiment 7 and the order example, the API Gateway emulator from the [AWS Lambda Test Tool](https://github.com/aws/aws-lambda-dotnet/tree/master/Tools/LambdaTestTool-v2) 0.17.0 stood in front. A small program of ours played the rest of Lambda, following the documentation: it chose the environment, froze it after each answer, refused calls over the limit, and repeated failed asynchronous events with shortened waiting times. The code for the same order twice ran against [moto](https://github.com/getmoto/moto), a simulator of AWS services. The emulator counts the start of .NET in the function's timeout, which Lambda normally doesn't. The times in the output include the start of a container on this laptop, and say nothing about the speed of AWS.

**What wasn't run.** Nothing ran in AWS. We didn't test real cold start times, how fast Lambda grows, permissions, private networks, SnapStart, provisioned concurrency, releases with an alias, logs and metrics, or the 30 seconds of API Gateway, which the emulator doesn't have. These parts come from the documentation. The deployment file was checked with AWS's `cfn-lint`, but never deployed. The line that runs ASP.NET Core in Lambda was compiled, but not run. The prices are from the price lists, and the monthly sums are our own calculation.

**What is opinion.** Everything marked as a recommendation, the choice of problems in chapter 15, and what interviewers listen for in chapter 17.

This guide was written with the help of Claude, an AI assistant.
