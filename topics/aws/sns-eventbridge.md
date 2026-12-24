# Amazon SNS and EventBridge

*A complete guide to announcing events: understand them, run them in production, and explain them*

Last updated: 24 December 2026

This guide teaches two AWS services that carry news from one program to many others: Amazon Simple Notification Service (SNS) and Amazon EventBridge. It starts with a shop that must tell three teams about every order, and it ends with the decisions an architect makes. Each chapter solves a problem that the previous one left open.

You don't need to know AWS. You should be able to read C#. It helps to know what a queue is, and the guide to [Amazon SQS](sqs.md) teaches that from the beginning. New words are explained where they first appear. Before each result you are asked to predict it, and the output printed here is real. The programs talk to a simulator on our own machine, not to a real AWS account. The last page says exactly what that means and what we couldn't test.

**How sure can you be of a statement?** Where it matters, the text says which kind it is:

- **Documented:** described by AWS. You can build on it.
- **Recommendation:** engineering judgment. Good engineers may disagree.

<!-- toc -->

- [1. Why announce something?](#1-why-announce-something)
  - [Experiment 1: three sends, one wrong name](#experiment-1-three-sends-one-wrong-name)
- [2. A mail room, made by hand](#2-a-mail-room-made-by-hand)
  - [Experiment 2: one bad listener](#experiment-2-one-bad-listener)
- [3. Meet Amazon SNS](#3-meet-amazon-sns)
  - [Experiment 3: publish once](#experiment-3-publish-once)
- [4. Words that sound alike](#4-words-that-sound-alike)
- [5. The envelope](#5-the-envelope)
  - [Experiment 4: a thank-you for order 0](#experiment-4-a-thank-you-for-order-0)
- [6. Who wants what: filters](#6-who-wants-what-filters)
  - [Experiment 5: the filter that found nothing](#experiment-5-the-filter-that-found-nothing)
- [7. When a copy can't be delivered](#7-when-a-copy-cant-be-delivered)
  - [Experiment 6: who survives an outage?](#experiment-6-who-survives-an-outage)
- [8. Meet Amazon EventBridge](#8-meet-amazon-eventbridge)
  - [Experiment 7: three events, two rules](#experiment-7-three-events-two-rules)
- [9. Patterns in depth](#9-patterns-in-depth)
  - [Experiment 8: fourteen patterns, one event](#experiment-8-fourteen-patterns-one-event)
- [10. Publishing safely](#10-publishing-safely)
  - [Experiment 9: three letters, one torn](#experiment-9-three-letters-one-torn)
  - [Experiment 10: a program that hears itself](#experiment-10-a-program-that-hears-itself)
- [11. Twice, and in the wrong order](#11-twice-and-in-the-wrong-order)
  - [Experiment 11: the answer that got lost](#experiment-11-the-answer-that-got-lost)
  - [Experiment 12: the parcel that goes backwards](#experiment-12-the-parcel-that-goes-backwards)
- [12. Going back: archive and replay](#12-going-back-archive-and-replay)
  - [Experiment 13: the loyalty team catches up](#experiment-13-the-loyalty-team-catches-up)
- [13. The new event bus](#13-the-new-event-bus)
- [14. Building it, and the helpers around it](#14-building-it-and-the-helpers-around-it)
- [15. Running it](#15-running-it)
- [16. Eight problems from production](#16-eight-problems-from-production)
  - [Problem 1: one team hears nothing, and nobody notices](#problem-1-one-team-hears-nothing-and-nobody-notices)
  - [Problem 2: the filter that is always quiet](#problem-2-the-filter-that-is-always-quiet)
  - [Problem 3: "PutEvents succeeded", but the event isn't there](#problem-3-putevents-succeeded-but-the-event-isnt-there)
  - [Problem 4: the bill has doubled overnight](#problem-4-the-bill-has-doubled-overnight)
  - [Problem 5: everybody gets last month's emails](#problem-5-everybody-gets-last-months-emails)
  - [Problem 6: a release loses events](#problem-6-a-release-loses-events)
  - [Problem 7: a new field breaks an old listener](#problem-7-a-new-field-breaks-an-old-listener)
  - [Problem 8: the new bus gives up too early](#problem-8-the-new-bus-gives-up-too-early)
- [17. Architecture and design](#17-architecture-and-design)
- [18. Preparing for the interview](#18-preparing-for-the-interview)
- [19. Answers to the check questions](#19-answers-to-the-check-questions)
- [20. Quick revision](#20-quick-revision)
- [21. Sources](#21-sources)

<!-- /toc -->

## 1. Why announce something?

### The shop that must know everybody

Our online shop sells jewellery. When a customer places order 1001, three other programs have work to do. One sends the email, one reserves the stock, and one takes the payment. Each has its own queue, so that a slow or broken program doesn't hold up the others.

The simplest way is to let the shop send three messages, one after the other. It works on the first day. Then two things happen.

First, the company grows. The loyalty team wants to know about orders, then the fraud team, then the people who make reports. Each time, somebody must change, test and release the **shop**, although nothing about ordering has changed.

The second problem is quieter, and it's worse.

### Experiment 1: three sends, one wrong name

**Objective.** See what happens when one of several sends fails.

Last night, the stock team replaced its queue, and the shop still uses the old name:

```csharp
public record OrderPlaced(int OrderId, decimal Total);
```

```csharp
async Task PlaceOrderAsync(OrderPlaced order)
{
    await SaveAsync(order);
    var task = JsonSerializer.Serialize(order);
    await sqs.SendMessageAsync(emailQueue, task);
    await sqs.SendMessageAsync(stockQueue, task);
    await sqs.SendMessageAsync(paymentQueue, task);
}
```

**Predict.** The customer orders a ring. What does the customer see? What do the three programs do?

**Observe.**

```text
error in the log:   QueueDoesNotExistException
the customer sees:  Sorry, something went wrong
orders saved:       1
in the email queue: 1 task
in the payment queue: 0 tasks
```

**Explain.** The second send failed, so the method stopped there. Follow the damage:

- The order **is** saved, and the customer gets a confirmation email.
- The stock isn't reserved, and **the payment is never taken**, although nothing is wrong with the payment queue.
- The customer sees an error and probably orders again.

A mistake in the **stock** team's world broke the **payment**. The shop can't undo the first send either. A message that has left can't be called back.

**Apply.** Several sends in a row are several chances to stop halfway. The more listeners you add, the more often it will happen.

**Check yourself 1.** A colleague puts a `try` and `catch` around each send, so that one failure doesn't stop the others. Which of the two problems does that solve?

### Turn it around

Look at the three messages again: send an email, reserve stock, take a payment. The shop is giving **orders to others**. So it must know who they are and what they do.

But the shop really knows only one thing: **order 1001 was placed**. What if it just said that, once? Whoever is interested could listen.

![Before, the shop sends three messages. After, it announces one event and three listeners hear it](images/sns-before-after.svg)

*On the left, a new listener means a change in the shop. On the right, the shop doesn't notice.*

A message that says what **has happened** is called an **event**. Announcing it to everyone who listens is called **publish and subscribe**, or pub/sub. The one who announces is the **publisher**, and each listener is a **subscriber**.

But who carries the news from the one to the many? Let's build that part ourselves first.

## 2. A mail room, made by hand

### A list of listeners

We need something in the middle. It keeps a list of listeners, and it passes every piece of news on to all of them. That's only a few lines:

```csharp
public class Announcer
{
    private readonly List<Func<string, Task>> _listeners = [];

    public void Subscribe(Func<string, Task> listener) => _listeners.Add(listener);

    public async Task PublishAsync(string news)
    {
        foreach (var listener in _listeners)
            await listener(news);
    }
}
```

The publisher calls `PublishAsync` and doesn't know who is on the list. A new listener calls `Subscribe`. Our first problem is solved.

### Experiment 2: one bad listener

**Objective.** Find out whether the listeners are really independent of each other.

```csharp
announcer.Subscribe(Email);       // needs two seconds today
announcer.Subscribe(Stock);       // is down today
announcer.Subscribe(Payment);     // is healthy
```

**Predict.** Then the shop publishes the news of order 1001. Which listeners hear it, and what does the shop notice?

**Observe.** The first part of the output shows the code above. The second shows an improved version, which follows below.

```text
[one after the other]
  2.0 s  email:   order 1001 was placed
  2.0 s  the shop gets an error: stock is down
[each one on its own]
  0.0 s  one listener failed: stock is down
  0.0 s  payment: order 1001 was placed
  2.0 s  email:   order 1001 was placed
  2.0 s  the shop is finished
```

**Explain.** The first version calls the listeners one after the other. So payment first waits two seconds for the email. Then the stock listener fails, and payment hears **nothing**. The error even reaches the shop, which is only the messenger. We have moved the problem of chapter 1 to another place, but we haven't solved it.

The improved version treats each listener on its own:

```csharp
public Task PublishAsync(string news) =>
    Task.WhenAll(_listeners.Select(async listener =>
    {
        try { await listener(news); }
        catch (Exception ex) { Log($"one listener failed: {ex.Message}"); }
    }));
```

Now payment hears the news at once, and the slow and the broken listener hurt only themselves. But two problems remain. Look at them closely, because the rest of this guide is about them:

1. **The stock listener has missed the news for good.** We wrote a line to the log and went on.
2. **Everything lives in memory.** If our program stops after `PublishAsync` has begun, nobody knows which listeners have heard the news.

**Apply.** Separating the listeners in the **code** isn't enough. Each one needs its own delivery, with its own retries and its own place for failures.

**Check yourself 2.** We could simply call the stock listener again and again until it works. Who would have to wait in the meantime, and what would happen if our server restarted?

### What a real mail room must do

| It must | Because |
| --- | --- |
| Store the news safely before it says "thank you" | The publisher forgets it from that moment on |
| Treat every listener separately | One broken listener mustn't hurt the others |
| Try again when a delivery fails | Most failures are short |
| Put news aside that it can't deliver | Somebody must be able to look at it |
| Let listeners come and go | The publisher shouldn't have to change |
| Let listeners say what they want | Not every piece of news is for everyone |

You could build all this yourself. AWS has built it twice, and the first of the two is Amazon SNS.

## 3. Meet Amazon SNS

### The mail room and its cards

Think of the mail room in a large company. The shop department brings a letter: "Order 1001 was placed." The clerk doesn't ask who should get it. On the wall hangs a box of **cards**. Each card says, "I want a copy. Bring it to this address."

The clerk makes **one copy for every card** and sends the copies out. Then the original goes into the shredder. The clerk keeps nothing.

![The mail room: one letter comes in, the clerk copies it for every card, and the original is shredded](images/sns-mail-room.svg)

*The cards decide who gets a copy. The sender never sees them.*

Nearly every rule in this guide follows from this picture, so keep it in mind:

| In the mail room | In Amazon SNS |
| --- | --- |
| The counter for one kind of letter | A **topic** |
| Bringing a letter | **Publish** |
| A card with an address | A **subscription** |
| "Only if the order is over 500 euros" on the card | A **filter policy** |
| A locked door at the address | A missing permission |
| A box for copies that couldn't be delivered | A **dead-letter queue** |

(The SQS guide compares SNS with a loudspeaker. That fits a small part of the story: whoever isn't listening misses the news. In this guide we need the cards, so we use a mail room.)

### Addresses

A card can carry several kinds of addresses. SNS calls them protocols:

- **Programs:** an SQS queue, a Lambda function, a web address (HTTP or HTTPS), or a Firehose stream that stores the news.
- **People:** an email address, a phone number for text messages, or an app on a phone.

This guide is about the first group. For programs, the usual address is an **SQS queue**, and we'll see why in chapter 7.

### Experiment 3: publish once

**Objective.** Publish three orders while listeners come and go.

We need two small functions, one to publish and one to hang up a card. (An **ARN** is the full name of a thing in AWS, such as a queue.)

```csharp
async Task PublishAsync(OrderPlaced order)
{
    var text = JsonSerializer.Serialize(order);
    var answer = await sns.PublishAsync(topicArn, text);
    Console.WriteLine(
        $"published order {order.OrderId}: HTTP {(int)answer.HttpStatusCode}");
}

async Task SubscribeAsync(string queueArn)
{
    await sns.SubscribeAsync(new SubscribeRequest
    {
        TopicArn = topicArn,
        Protocol = "sqs",
        Endpoint = queueArn,
        Attributes = new() { ["RawMessageDelivery"] = "true" }     // see chapter 5
    });
}
```

Then we publish, and add listeners in between:

```csharp
await PublishAsync(new(1001, 40));        // nobody has subscribed yet
await SubscribeAsync(email.Arn);
await SubscribeAsync(stock.Arn);
await PublishAsync(new(1002, 800));
await SubscribeAsync(loyalty.Arn);        // a new team joins
await PublishAsync(new(1003, 25));
```

**Predict.** Which orders does each of the three queues contain at the end? And what does the first `PublishAsync` do, when there isn't a single card?

**Observe.**

```text
published order 1001: HTTP 200
published order 1002: HTTP 200
published order 1003: HTTP 200
email queue:   1002, 1003
stock queue:   1002, 1003
loyalty queue: 1003
```

**Explain.** Walk through it with the clerk:

- **Order 1001** arrived when the card box was empty. The clerk shredded the original, and **the shop got a normal "200 OK".**
- **Order 1002** found two cards, so there were two copies.
- The loyalty team's card came later. It got order 1003, but **not the two before**. There was nothing left to give.

```mermaid
sequenceDiagram
    participant S as Shop
    participant T as Topic
    participant E as Email queue
    participant K as Stock queue
    S->>T: publish order 1002
    T-->>S: 200 OK
    T->>E: copy
    T->>K: copy
```

*The answer comes when SNS has stored the news, not when somebody has received it.*

**Documented:** SNS stores an accepted message in several separate data centres before it answers. Then it's responsible for the delivery, and the shop can go on.

**Apply.** Create the queues and the subscriptions **before** you publish the first event. And never read "200 OK" as "somebody has got it".

**Check yourself 3.** The loyalty team wants to calculate the points of the last year. It subscribes to the topic. What will it get?

### Topic plus queues

Why did we subscribe queues, and not the programs? If a program is closed, the clerk stands before a shut door. A queue is a letterbox that is always there, and its letters wait for up to 14 days.

This pattern is called **fan-out**: one topic, and behind it **one queue for each listener**. SNS spreads the news, and SQS keeps it until the work is done.

## 4. Words that sound alike

People say, "The event was sent," and may mean four different things. Let's fix the words before we go on.

### An event or a command

| | **Event** | **Command** |
| --- | --- | --- |
| It says | "Order 1001 was placed" | "Send the email for order 1001" |
| It's about | Something that **has happened** | Something that **should happen** |
| Listeners | None, one or many | Exactly one |
| Who knows whom | The listener knows the event | The sender knows the receiver |
| Usual home | A topic or an event bus | A queue |

A good test is the name. An event has a verb in the past, such as `OrderPlaced`. If the name is `SendEmail`, it's a command, even if you publish it on a topic.

### Four stages of one event

| Word | What it means | Who knows it |
| --- | --- | --- |
| **Accepted** | The service has stored it | The publisher, from the answer |
| **Matched** | At least one card wants it | Only the service's metrics |
| **Delivered** | A copy has reached the address, such as the queue | Only the service's metrics |
| **Handled** | The work is done | Only the listener |

The publisher sees only the first stage. That's the price of not knowing the listeners. Chapter 15 shows how to watch the other three.

### The same idea, three names

| The idea | SNS | EventBridge with rules | New event bus |
| --- | --- | --- | --- |
| The mail room | Topic | Event bus | Event bus |
| The card | Subscription | Rule with a target | Subscriber |
| The wish | Filter policy | Event pattern | Filter |
| Bringing a letter | `Publish` | `PutEvents` | `PutEvents` |
| The failure box | Its dead-letter queue | Its dead-letter queue | On-failure destination |

EventBridge follows in chapter 8, and the new bus in chapter 13.

## 5. The envelope

In experiment 3, one line said `RawMessageDelivery`, and we promised an explanation. Without that line, it's easy to spend an afternoon looking for a bug.

### Experiment 4: a thank-you for order 0

**Objective.** See what really arrives in the queue.

Two queues listen to the same topic. The first uses the normal settings, the second has raw delivery turned on. Both messages go to the same small function:

```csharp
void Handle(string body)
{
    var order = JsonSerializer.Deserialize<OrderPlaced>(body)!;
    Console.WriteLine($"thank you for order {order.OrderId}, total {order.Total}");
}
```

**Predict.** The shop publishes order 1001 with a total of 40 euros. What does each line say?

**Observe.**

```text
with the envelope: thank you for order 0, total 0
raw delivery:      thank you for order 1001, total 40
---
  "Message": "{\"OrderId\":1001,\"Total\":40}"
  "MessageId": "34ec7259-099b-43b4-8d43-8c0212502cd6"
  "Signature": "RMjKbTs59YW4B..."
  "SignatureVersion": "2"
  "SigningCertURL": "https://sns.e..."
  "Timestamp": "2026-12-24T04:22:23.538Z"
  "TopicArn": "arn:aws:sns:e..."
  "Type": "Notification"
  "UnsubscribeURL": "https://sns.u..."
--- raw
{"OrderId":1001,"Total":40}
SQS message IDs equal: False
```

(Long values are shortened.)

**Explain.** The clerk doesn't put your letter into the letterbox as it is. The clerk puts it into the **mail room's own envelope**. On the envelope are the time, the topic and a signature. Your letter is inside, in the field `Message`, as a piece of text.

Now the important part. The function looked for `OrderId`, but at the top level there is only `Message`, `Type` and so on. The JSON reader of .NET ignores unknown fields and uses 0 for missing numbers. So there was **no error**, only a thank-you for order 0.

```mermaid
flowchart TD
    subgraph W["Normal delivery"]
        X["Envelope: Type, Topic, Time, Signature"] --> Y["Message, as text"]
        Y --> Z["OrderId 1001"]
    end
    subgraph R["Raw delivery"]
        Q["OrderId 1001"]
    end
```

*With the envelope, you must unpack twice: first the envelope, then the text inside it.*

**Apply.** Decide on purpose:

| Choose | When |
| --- | --- |
| **Raw delivery** | Your own programs read the message from a queue. This is the usual case. |
| **The envelope** | You need the topic, the publishing time or the signature, for example at a public web address |

And let the program **refuse** a message that makes no sense. In .NET, mark the property as `required`, and the JSON reader throws an error if it's missing.

**Check yourself 4.** A team turns on raw delivery for a queue that is already in use. What happens to the program that reads it?

### Three details for later

- **There are two message IDs.** SNS gives the news one ID, and each queue gives its copy another. So you can't recognise a repeated event by the ID from SQS. Chapter 11 returns to this.
- **Labels travel separately.** You can add **message attributes**, small labels beside the text. In the envelope, they are one more field. With raw delivery, they become attributes of the SQS message. **Documented:** with raw delivery, a message with more than 100 labels is thrown away.
- **A web address must check who is knocking.** It first has to confirm the subscription. After that, anyone can send a request to a public address. So check the signature **and** that the topic is really yours. Otherwise, a stranger's topic could send you "real" SNS messages.

## 6. Who wants what: filters

The shop has a new listener: a small team that calls every customer who spends 500 euros or more. Most orders are smaller. If this team gets a copy of everything, it pays for thousands of messages just to throw them away.

It's better to write the wish on the card: "Only if the total is 500 or more." SNS calls this a **filter policy**.

### Experiment 5: the filter that found nothing

**Objective.** Filter orders by their total, and learn where SNS looks for it.

Queues A and B use the same filter. B has one extra line:

```csharp
const string policy = """{ "Total": [ { "numeric": [">=", 500] } ] }""";

await SubscribeAsync(queueA.Arn, new() { ["FilterPolicy"] = policy });
await SubscribeAsync(queueB.Arn, new()
{
    ["FilterPolicy"] = policy,
    ["FilterPolicyScope"] = "MessageBody"
});
```

We publish three orders: 1001 for 40 euros, 1002 for 800 and 1003 for 650. The total is in the message, as always: `{"OrderId":1002,"Total":800}`.

**Predict.** What will be in queue A, and what in queue B?

For a third queue, C, we use the filter of queue A, but we **publish** differently. The total is also attached as a label:

```csharp
await sns.PublishAsync(new PublishRequest
{
    TopicArn = topicArn,
    Message = JsonSerializer.Serialize(order),
    MessageAttributes = new()
    {
        ["Total"] = new() { DataType = "Number", StringValue = $"{order.Total}" }
    }
});
```

**Observe.** Orders 1004 (40 euros) and 1005 (800 euros) were sent with the label.

```text
queue A, filter as it is:         nothing
queue B, scope is MessageBody:    1002, 1003
queue C, total sent as a label:   1005
```

**Explain.** Queue A got **nothing**, not even the order for 800 euros. The filter is correct, and so are the orders. But they never met.

By default, the clerk **doesn't open the letter**. The clerk reads only the labels on the outside, the message attributes. Our letters had no label called `Total`, so no copy was made. There's no error, because "nobody wanted it" is a normal result.

Queue B told the clerk to open the letter: `FilterPolicyScope = MessageBody`. And with queue C, the shop wrote the total on the outside.

| | Look at the labels (default) | Look into the message |
| --- | --- | --- |
| Setting | `MessageAttributes` | `MessageBody` |
| Who must do something | The publisher adds a label for each wish | Nobody, if the message is JSON |
| Fields inside fields | No | Yes |
| Cost | Free | A small price for the data that is read |

**Apply.** After you create a filter, publish one event that **should** match and check that it arrives. A wrong filter looks exactly like a quiet day.

**Check yourself 5.** The team writes `"total"` with a small t in the filter, with the scope `MessageBody`. The message contains `"Total"`. What arrives?

### How several wishes combine

One filter can name several fields, and each field can have several values:

```json
{
  "Country": ["DE", "AT"],
  "Total": [ { "numeric": [">=", 500] } ]
}
```

Read it like this: values in one list are joined by **or**, and different fields are joined by **and**. So this means: Germany **or** Austria, **and** 500 or more.

There are more comparisons, such as "anything but". EventBridge uses nearly the same language, and chapter 9 looks at its surprises.

### Filters have limits

**Documented:**

- A changed filter needs **up to 15 minutes** until it works everywhere. So don't test it after ten seconds, and don't use it as a switch for emergencies.
- A policy can have five fields at most, and a topic 200 filter policies. If that's too little, you need a mail room with a better rule book. Chapter 8 has one.

## 7. When a copy can't be delivered

It's Tuesday night. The door of the stock team is locked, because somebody changed the permissions of its queue. The clerk stands there with a copy. What now? The answer decides whether you **lose** events, so this chapter is the most important one in the first half.

### Two kinds of failure

SNS separates two situations, as in the SQS guide: "not now" and "never like this".

| What the clerk finds | Examples | What SNS does |
| --- | --- | --- |
| **Nobody opens** | The address is overloaded or has an error of its own | Tries again, with growing pauses |
| **The door is locked, or the house is gone** | A missing permission, a deleted queue or function | **Doesn't try again.** The copy is given up at once. |

The second row surprises people. **Documented:** SNS doesn't retry such client-side errors, because another try would end in the same way. So a wrong permission doesn't delay your events. It **loses** them, one after the other, from the first second. The publisher still gets its "200 OK".

### How long does it try?

For the first row, the patience depends on the address. AWS publishes the exact plan:

| Address | Tries again | For how long |
| --- | --- | --- |
| SQS, Lambda, Firehose | 100,015 times | 23 days |
| Email, text message, phone app | 50 times | More than 6 hours |
| A web address, normal setting | 3 times, 20 seconds apart | **1 minute** |
| A web address, longest setting | You choose | 1 hour at most |

### Experiment 6: who survives an outage?

**Objective.** Turn these plans into an answer to a practical question: how long may a listener be down before events are lost?

A small program adds up the pauses in each plan. (Where AWS gives only the first and last pause of a growing series, we assume even growth.) Then it compares the sum with four outages. Two lines are about EventBridge, which we'll meet soon.

**Predict.** Your company runs a web service that listens to a topic over HTTPS. A release goes wrong, and the service is down for half an hour. What happens to the events in the meantime?

**Observe.**

```text
                                       tries for  2 min    30 min   5 hours  2 days
SNS to a web address, normal setting   1 min      LOST     LOST     LOST     LOST
New bus, normal setting                5 min      perhaps  LOST     LOST     LOST
SNS to a web address, longest allowed  1 h        arrives  arrives  LOST     LOST
SNS to email or text message           7 h        arrives  arrives  arrives  LOST
EventBridge rule, normal setting       24 h       arrives  arrives  arrives  LOST
SNS to a queue or Lambda               23 days    arrives  arrives  arrives  arrives
```

**Explain.** Look at the first line. With normal settings, a web address gets one minute. **Any release that takes longer loses events.** Even the longest setting covers only an hour.

A queue is different for two reasons. SNS tries for 23 days, and more importantly, a queue is almost never down. The web service behind it can be closed for days, and its letters wait in the letterbox.

The second line says "perhaps", because that service stops after five tries **or** five minutes, whichever comes first. We don't know how fast it uses up its five tries.

**Apply.** For events that matter, put a **queue** between the topic and your program. Use a web address directly only if losing some news is acceptable, or if the receiver is outside your company and you have no choice.

**Check yourself 6.** A Lambda function is subscribed directly to the topic. It starts, and then fails with an error in your code. Will SNS try again for 23 days?

### A box for what couldn't be delivered

Without instructions, the clerk shreds a copy that can't be delivered. With one line, you can name a box for it: a **dead-letter queue** (DLQ) for the **subscription**. It's a normal SQS queue in the same account and Region.

Now there are two such boxes in the picture, and people often confuse them:

```mermaid
flowchart TD
    T["Topic"] --> Q["Email queue"]
    T -.-> D1["DLQ of the subscription"]
    Q --> W["Email worker"]
    Q -.-> D2["DLQ of the queue"]
```

*Dotted lines are failures. The upper box holds copies that never arrived. The lower box holds messages that arrived, but couldn't be handled.*

| | DLQ of the **subscription** | DLQ of the **queue** |
| --- | --- | --- |
| Who puts the message there | SNS | SQS |
| What went wrong | The way to the queue | The work in your program |
| Typical cause | A permission, a deleted queue | A bug, bad data |

**Recommendation:** use both, with an alarm on each. The first box is nearly always empty. When something is in it, a whole listener is probably cut off.

### The locked door

How does the queue know that it may let the clerk in? A queue has its own list of who may do what, the **queue policy**. This is the entry that SNS needs:

```json
{
  "Effect": "Allow",
  "Principal": { "Service": "sns.amazonaws.com" },
  "Action": "sqs:SendMessage",
  "Resource": "arn:aws:sqs:eu-west-1:111122223333:emails",
  "Condition": {
    "ArnEquals": {
      "aws:SourceArn": "arn:aws:sns:eu-west-1:111122223333:order-placed"
    }
  }
}
```

The condition matters. Without it, **every** topic in the world could write into your queue. The box for undelivered copies needs the same entry, or the copy is lost after all.

Encryption is a second lock. **Documented:** SNS can't use the key that AWS manages for SQS in its key service, KMS. Use the normal encryption of SQS, or a key of your own that allows SNS.

## 8. Meet Amazon EventBridge

### One counter for everything

After a year, the company has 30 topics: `order-placed`, `order-cancelled`, `payment-failed`, `customer-moved`. The fraud team must subscribe to nine of them. The shop publishes some events, a payment provider sends others, and AWS itself has news, too, such as "a file has arrived in storage".

It would be easier to have **one** counter for all letters. But then the clerk needs a way to tell them apart, and a better rule book. That's **Amazon EventBridge**.

Compare the two mail rooms:

| | SNS | EventBridge |
| --- | --- | --- |
| Counters | One **topic** for each kind of letter | One **bus** for many kinds |
| The letter | Any text | A standard form in JSON |
| Who gets it | Everyone with a card, less the filters | Whoever has a **rule** that matches |
| Who writes to it | Your programs, some AWS services | Your programs, most AWS services, other companies |
| Addresses | Queues, functions, the web, people | Queues, functions, the web and many AWS services, but no people |

First, a word about names. In September 2026, AWS introduced a new event bus and gave the existing one the name **Custom Event Bus - Classic**. This chapter and the next four are about the bus with **rules**. It has been in use for years, and the news from AWS itself still arrives on a bus of this kind. The new bus gets chapter 13, and nearly everything you learn here is needed there, too.

### The standard form

Every letter at this counter is a form with the same fields at the top:

| Field | Meaning | Example |
| --- | --- | --- |
| `source` | Who says it | `shop.orders` |
| `detail-type` | What has happened | `OrderPlaced` |
| `detail` | The facts, in your own shape | `{ "OrderId": 1001 }` |
| `id`, `time`, `account`, `region` | Filled in by EventBridge | `eu-west-1` |

This is how the shop fills in the form:

```csharp
async Task PublishAsync(string what, OrderPlaced order)
{
    var response = await events.PutEventsAsync(new PutEventsRequest
    {
        Entries =
        [
            new()
            {
                EventBusName = busName,
                Source = "shop.orders",
                DetailType = what,
                Detail = JsonSerializer.Serialize(order)
            }
        ]
    });
    Console.WriteLine(
        $"{what} {order.OrderId}: failed entries {response.FailedEntryCount}");
}
```

### Rules and targets

A listener's card is called a **rule**. It has two parts. The **event pattern** says which events it wants, and the **target** says where they should go:

```csharp
await events.PutRuleAsync(new PutRuleRequest
{
    Name = name,
    EventBusName = busName,
    EventPattern = pattern
});
await events.PutTargetsAsync(new PutTargetsRequest
{
    Rule = name,
    EventBusName = busName,
    Targets = [new() { Id = "queue", Arn = queueArn }]
});
```

### Experiment 7: three events, two rules

**Objective.** See how rules choose, and what happens to an event that nobody chooses.

```csharp
await CreateRuleAsync("emails", """
    { "detail-type": ["OrderPlaced"] }
    """, email.Arn);

await CreateRuleAsync("large-orders", """
    { "detail-type": ["OrderPlaced"],
      "detail": { "Total": [ { "numeric": [">=", 500] } ] } }
    """, vip.Arn);
```

**Predict.** We publish `OrderPlaced` for order 1001 (40 euros) and for 1002 (800 euros). Then we publish `OrderCancelled` for order 1001. No rule asks for cancelled orders. What does the answer to the third event say?

**Observe.** Below the line is the first event, as it arrived in the email queue.

```text
OrderPlaced 1001: failed entries 0
OrderPlaced 1002: failed entries 0
OrderCancelled 1001: failed entries 0
email queue:        1001, 1002
large-orders queue: 1002
---
{
  "id": "17b28ed0...",
  "time": "2026-12-24T04:30:02Z",
  "version": "0",
  "detail-type": "OrderPlaced",
  "source": "shop.orders",
  "region": "eu-west-1",
  "resources": [],
  "detail": {"OrderId": 1001, "Total": 40},
}
```

**Explain.** Three points.

**The pattern looks like the event.** You write the same fields in the same places, but each value is a **list** of what you accept. Fields that you don't mention don't matter.

**Order 1002 went to two places.** The rules don't know each other, and there is no "first rule wins".

**The third event is gone.** No rule wanted it, so EventBridge dropped it, and the answer was the same: zero failed entries. "Failed" only means "I couldn't accept it". It doesn't mean "nobody wanted it".

(The simulator leaves out one field, `account`. The real service adds it.)

```mermaid
flowchart TD
    S["Shop"] -->|"PutEvents"| B["Event bus"]
    B --> R1["Rule: emails"] --> Q1["Email queue"]
    B --> R2["Rule: large orders"] --> Q2["Queue for large orders"]
    B -.->|"no rule matches"| X["Dropped, without an error"]
```

*Every rule looks at every event on its own.*

**Apply.** Test a rule together with a real event. And give your bus one extra rule that writes all events to a log for a few days. It makes the lost ones visible.

**Check yourself 7.** The shop makes a typing mistake and publishes to a bus called `shpo`. What do you expect? (The answer isn't what our simulator does. It's in the documentation.)

### When delivery fails here

The ideas of chapter 7 hold, but the numbers differ. **Documented:**

- EventBridge tries again for **24 hours** and up to **185 times**. You can shorten both.
- If a permission is missing or the target is gone, it doesn't try again.
- Each **target** can have its own dead-letter queue. Without one, the event is dropped.
- A message in that queue says why, in its attributes: the rule, the target, the error code and the number of tries.

A rule can have five targets. **Recommendation:** use one target for each rule, as AWS advises. Then each listener can change or delete its own rule without touching anyone else's.

## 9. Patterns in depth

A pattern that is wrong gives no error. It just stays quiet, or it lets too much through. So it pays to know the rules exactly.

AWS has published the library that does the matching. It's called **Event Ruler**. That means we don't have to trust a simulator here: this experiment runs the matching code from AWS itself.

### Experiment 8: fourteen patterns, one event

**Objective.** Predict which patterns match, and find the rules behind the surprises.

This is the event. Look at the types, the capital letters and the two items in the list:

```json
{
  "source": "shop.orders",
  "detail": {
    "Total": 800,
    "Coupon": null,
    "Status": "PAID",
    "Customer": { "Country": "DE" },
    "Items": [
      { "Product": "ring",  "Quantity": 1 },
      { "Product": "chain", "Quantity": 5 }
    ]
  }
}
```

And these are the patterns. Each one is the part inside `detail`:

```json
A  {"Total": ["800"]}
B  {"Total": [ {"numeric": [">=", 500]} ]}
C  {"Status": ["paid"]}
D  {"Status": [ {"equals-ignore-case": "paid"} ]}
E  {"Country": ["DE"]}
F  {"Region": [ {"anything-but": "EU"} ]}
G  {"Customer": [ {"exists": true} ]}
H  {"Customer": {"Country": [ {"exists": true} ]}}
I  {"Items": {"Product": [ {"anything-but": "ring"} ]}}
J  {"Items": {"Product": ["ring"], "Quantity": [5]}}
K  {"Items": {"Product": ["ring"], "Quantity": [1]}}
L  {"Coupon": [""]}
M  {"Coupon": [null]}
N  {"Region": [ {"exists": false} ]}
```

**Predict.** Write "match" or "no match" next to each letter before you go on. Take your time with F, G and I.

**Observe.**

```text
no match  A  {"Total": ["800"]}
match     B  {"Total": [ {"numeric": [">=", 500]} ]}
no match  C  {"Status": ["paid"]}
match     D  {"Status": [ {"equals-ignore-case": "paid"} ]}
no match  E  {"Country": ["DE"]}
no match  F  {"Region": [ {"anything-but": "EU"} ]}
no match  G  {"Customer": [ {"exists": true} ]}
match     H  {"Customer": {"Country": [ {"exists": true} ]}}
match     I  {"Items": {"Product": [ {"anything-but": "ring"} ]}}
no match  J  {"Items": {"Product": ["ring"], "Quantity": [5]}}
match     K  {"Items": {"Product": ["ring"], "Quantity": [1]}}
no match  L  {"Coupon": [""]}
match     M  {"Coupon": [null]}
match     N  {"Region": [ {"exists": false} ]}
```

**Explain.** Seven rules explain all fourteen:

1. **Types count (A, B).** `800` and `"800"` are different values. The same trap works the other way: if the event has the total as text, `numeric` never matches.
2. **Capital letters count (C, D),** in names and in values, unless you ask for the opposite.
3. **The place counts (E).** A pattern has the same levels as the event. `Country` on its own isn't found inside `Customer`.
4. **"Anything but" needs a value (F).** "Anything but EU" sounds as if "nothing at all" should count. It doesn't. The field must be there.
5. **"Exists" asks about values, not about boxes (G, H).** `Customer` holds other fields. It isn't a value itself. So `exists` works only at the lowest level.
6. **In a list, one hit is enough (I).** The order contains a ring, but it also contains a chain, and the chain is "anything but a ring". So the pattern matches. It means "contains something other than a ring", **not** "contains no ring".
7. **Fields of one item belong together (J, K).** The order has a ring and a quantity of 5, but not in the same item. The library notices that.

L, M and N are about "nothing". An empty text, `null` and a missing field are three different things.

**Apply.** Keep one real event for each rule in your repository, together with the answer you expect, and check it in an automated test. EventBridge has a call for this, `TestEventPattern`, and so has the console.

**Check yourself 8.** The gift team wants all orders that contain **no** ring. Which pattern does that?

### This or that, across fields

Different fields are joined by **and**. If you need **or** across fields, there is `$or`:

```json
{
  "detail": {
    "$or": [
      { "Status": ["NEW"] },
      { "Total": [ { "numeric": [">", 500] } ] }
    ]
  }
}
```

We ran this one, too. It matches our event, because its total is above 500.

### Be as exact as you can

**Recommendation:** always name `source` and `detail-type`. A pattern such as `{"detail": {"Status": ["PAID"]}}` works today. But next month, the invoice team publishes its first event with a `Status`, and your program receives letters that it has never seen before.

## 10. Publishing safely

So far, we looked at the listeners. Now we go back to the counter, where the shop hands in its letters. Two things go wrong here, and both do so without an exception.

### Experiment 9: three letters, one torn

**Objective.** See what happens when a part of a request is bad.

`PutEvents` accepts up to ten events at once. The JSON of the second one is broken, because of the quotation marks around the name:

```csharp
var response = await events.PutEventsAsync(new PutEventsRequest
{
    Entries =
    [
        Entry("""{ "OrderId": 1001 }"""),
        Entry("""{ "OrderId": 1002, "Note": "for "Anna"" }"""),   // broken JSON
        Entry("""{ "OrderId": 1003 }""")
    ]
});
```

**Predict.** Is there an exception? Which events reach the queue?

**Observe.**

```text
HTTP 200, no exception
failed entries: 1
  entry 0: accepted
  entry 1: MalformedDetail
  entry 2: accepted
in the queue: 1001, 1003
```

**Explain.** The clerk looks at each letter on its own. Two were fine and were accepted. The torn one was pushed back over the counter, with a note. The program got a successful answer, because the **request** as a whole was understood.

A program that only waits for exceptions would log "3 events published". Order 1002 is lost, and nobody knows.

**Apply.** After every `PutEvents`, look at `FailedEntryCount`. The answers have the same order as your entries, so you can find the failed ones and send **only these** again. (`PublishBatch` of SNS and `SendMessageBatch` of SQS work in the same way.)

**Check yourself 9.** Why shouldn't you simply send all three again?

### A publisher that notices

Hide this detail in one place, so that nobody can forget it:

```csharp
public interface IEventPublisher
{
    Task PublishAsync<T>(string what, T detail, CancellationToken ct = default);
}

public class EventBridgePublisher(IAmazonEventBridge events, string busName)
    : IEventPublisher
{
    public async Task PublishAsync<T>(
        string what, T detail, CancellationToken ct = default)
    {
        var response = await events.PutEventsAsync(new PutEventsRequest
        {
            Entries =
            [
                new()
                {
                    EventBusName = busName,
                    Source = "shop.orders",
                    DetailType = what,
                    Detail = JsonSerializer.Serialize(detail)
                }
            ]
        }, ct);

        if (response.FailedEntryCount > 0)      // no exception was thrown for this
        {
            var entry = response.Entries[0];
            throw new InvalidOperationException($"Not accepted: {entry.ErrorCode}");
        }
    }
}
```

```csharp
builder.Services.AddAWSService<IAmazonEventBridge>();
builder.Services.AddSingleton<IEventPublisher>(services =>
    new EventBridgePublisher(
        services.GetRequiredService<IAmazonEventBridge>(),
        builder.Configuration["EventBus"]!));
```

We ran it with an event that has no name, and got an exception: `Not accepted: InvalidArgument`. (Why a singleton? See the guide to [dependency injection](../dotnet/dependency-injection.md).)

This code still **can't** see a wrong bus name, or an event that no rule wants. For both, the real service reports success.

### Save and announce

The shop saves the order in its database, and **then** it publishes the event. If it crashes in between, the order exists, but nobody hears about it. If you swap the steps, you announce orders that may never exist.

The solution is the **outbox**. Save the event in a table, in the **same transaction** as the order. A second program reads the table and publishes. It may publish an event twice after a crash, but it never forgets one. The [SQS guide](sqs.md) shows it step by step.

### Experiment 10: a program that hears itself

**Objective.** See what happens when a listener publishes what it listens to.

The shop has a small helper. When an order changes, it corrects the spelling of the address and saves the order. That is a change, too, so it properly announces `OrderChanged`:

```csharp
foreach (var message in await ReceiveAllAsync())
{
    // ... correct the spelling of the address, save the order ...
    await PublishAsync("shop.address-check");      // "OrderChanged" again
    handled++;
}
```

**Predict.** A customer changes one order, once. How often does the helper run in five seconds?

**Observe.** We ran it with two different rules.

```text
the rule matches every change: one change led to 57 run(s) in 5 seconds
the rule leaves out our own events: one change led to 1 run(s) in 5 seconds
```

**Explain.** The helper publishes `OrderChanged`. The rule matches `OrderChanged`. So the helper gets its own news and announces it again. This **infinite loop** costs money at every turn, and it stopped only because our experiment ended.

The second rule leaves out what the helper itself has said, with this line:

```json
"source": [ { "anything-but": "shop.address-check" } ]
```

**Apply.** Break the circle in the **work**, too: publish only if something has really changed. Then even a wrong rule can't start a loop.

**Check yourself 10.** The helper leaves out its own events. Now a second helper, from another team, also listens to `OrderChanged` and publishes it. What can happen?

## 11. Twice, and in the wrong order

The listeners get their events, and failures go into a box. Two uncomfortable facts remain. They were already in the SQS guide, and with several listeners, they get bigger.

### Experiment 11: the answer that got lost

**Objective.** See what one repeated publish causes.

The shop publishes order 1001, and EventBridge accepts it. Then the network breaks **before the answer arrives**. The shop can't know that, so it does the only sensible thing and tries again:

```csharp
var detail = """{ "EventId": "order-1001-placed", "OrderId": 1001 }""";
for (var attempt = 1; attempt <= 2; attempt++)        // the first answer got lost
{
    await events.PutEventsAsync(new PutEventsRequest
    {
        Entries = [new() { EventBusName = busName, Source = "shop.orders",
                           DetailType = "OrderPlaced", Detail = detail }]
    });
}
```

Three rules listen: email, stock and payment.

**Predict.** How many deliveries are there? And can a listener recognise the second one by the `id` of the event?

**Observe.**

```text
email:
  id 03ad..., our EventId order-1001-placed
  id 5c25..., our EventId order-1001-placed
stock:
  id 03ad..., our EventId order-1001-placed
  id 5c25..., our EventId order-1001-placed
payment:
  id 03ad..., our EventId order-1001-placed
  id 5c25..., our EventId order-1001-placed
one order, 6 deliveries
```

**Explain.** The clerk got two letters and copied each for every card. Two letters times three cards is six deliveries. A small problem at the counter has become three problems behind it.

The `id` doesn't help. EventBridge gives a new one to every letter that it accepts, and for the clerk these were two letters. But our own `EventId`, which the shop wrote **into the letter**, is the same.

**Apply.** Put a stable key of your own into every event, such as `order-1001-placed`. Create it once, when the thing happens, and not when you publish. Each listener uses it to recognise a repeat, with a unique key in its database.

**Check yourself 11.** The email and the stock program share one table with the event IDs that are "already handled". What goes wrong?

### Where duplicates come from

| Where | What happens |
| --- | --- |
| The publisher | It publishes again after a lost answer, or its outbox does |
| The service | **Documented:** SNS delivers *at least once*, and in rare cases, EventBridge runs a rule or a target more than once |
| The queue | A worker takes too long or crashes before it deletes the message |
| You | A replay (next chapter), or messages moved back from a dead-letter queue |

No setting removes all four. So the rule from the SQS guide becomes even more important: **every listener must be able to handle the same event twice.**

### Experiment 12: the parcel that goes backwards

**Objective.** Handle events that arrive in the wrong order.

Neither a standard topic nor an event bus with rules promises an order. The page "Where is my order?" shows the latest status. Compare two ways to update it:

```csharp
public record OrderChanged(int OrderId, string Status, int Version);

public class OrderPage                                  // what the customer sees
{
    private string _status = "unknown";
    private int _version;

    public void HandleSimply(OrderChanged e) => _status = e.Status;

    public void HandleWithVersion(OrderChanged e)
    {
        if (e.Version <= _version) return;              // older than what we know
        (_status, _version) = (e.Status, e.Version);
    }

    public override string ToString() => _status;
}
```

**Predict.** The events arrive as *placed*, *shipped*, *packed*. What does each page show at the end?

**Observe.**

```text
arrived: placed,   version 1   simple page: placed    careful page: placed
arrived: shipped,  version 3   simple page: shipped   careful page: shipped
arrived: packed,   version 2   simple page: packed    careful page: shipped
```

**Explain.** The simple page believes the last event that it **heard**. So the parcel goes from "shipped" back to "packed", and it stays there. The careful page compares the version and believes the last event that **happened**.

**Apply.** Give every event a number that the **owner of the data** counts up, once for each change of that order. The time isn't good enough. Two changes can have the same millisecond, and two servers never have exactly the same clock.

**Check yourself 12.** This works because each event carries the whole status. Suppose the events said "add one ring" and "remove one ring". Would the version check still help?

### When you need a real order

If the steps must be handled one after the other, there are **FIFO topics** in SNS. FIFO means "first in, first out". They work together with FIFO queues:

- The order holds within one **message group**, for example one order number. Groups don't wait for each other.
- A repeated publish with the same **deduplication ID** is dropped, for **five minutes**.
- Normal queues can listen, too, but they lose the order.

There is a price. **Documented:** such a topic can have 100 subscriptions, not millions, and only queues can listen. A blocked message in a FIFO queue also blocks its whole group. The rules with groups are explained in the [SQS guide](sqs.md).

**Recommendation:** first try the version number. It costs one field and one comparison, and it works with every service. Use FIFO only if each step really needs the one before it.

## 12. Going back: archive and replay

In experiment 3, the loyalty team came late and missed the first orders. With SNS and with a plain event bus, that's final. The clerk keeps nothing.

EventBridge can put a **filing cabinet** next to the counter. It's called an **archive**. It stores a copy of every event, or only those that match a pattern:

```csharp
var archive = await events.CreateArchiveAsync(new CreateArchiveRequest
{
    ArchiveName = archiveName,
    EventSourceArn = busArn,
    RetentionDays = 30
});
```

Later, you can start a **replay**. The clerk takes the events of a chosen time out of the cabinet and puts them on the counter again:

```csharp
await events.StartReplayAsync(new StartReplayRequest
{
    ReplayName = "loyalty-catches-up",
    EventSourceArn = archive.ArchiveArn,
    EventStartTime = start,
    EventEndTime = DateTime.UtcNow,
    Destination = new() { Arn = busArn }
});
```

### Experiment 13: the loyalty team catches up

**Objective.** Bring old events to a new listener, and see who else is affected.

Two orders are placed while only the email team listens. Then the loyalty team adds its rule, and we start the replay above.

**Predict.** What does the loyalty queue contain after the replay? And the email queue?

**Observe.**

```text
before the replay, email queue:   1001, 1002
loyalty joins, loyalty queue:     nothing
after the replay, loyalty queue:  1001 (replay), 1002 (replay)
after the replay, email queue:    1001 (replay), 1002 (replay)
```

**Explain.** The loyalty team got what it wanted. But look at the last line. The clerk doesn't know **why** the old letters are back on the counter. They are treated like any other letters, for **every** card. So the email team gets both orders a second time, and the customers get a second confirmation for a ring that they bought last month.

**Documented:** you can name the rules that should receive a replay. In our simulator, this choice has no effect, so we didn't test it. Use it anyway, every time: it's the difference between "one team catches up" and "everybody does everything again".

**Apply.** Before a replay, answer three questions:

1. **Who** should get the events? Name the rules.
2. Can the listener handle a **repeat**? Then an event that it already knows does no harm.
3. Does the work still make sense **today**? Points for an old order do. An email that says "your parcel arrives tomorrow" doesn't.

A replayed event has an extra field, `replay-name`. A rule can use it to leave out all replays: `"replay-name": [ { "exists": false } ]`.

**Check yourself 13.** A bug in the stock program has ignored all orders since Monday. The bug is fixed now. The events are in the archive. Is a replay a good idea?

### Small print

**Documented:**

- An event needs some time until it's in the archive. AWS advises waiting ten minutes before you replay.
- A replay doesn't keep the exact order. It works through the events minute by minute.
- It can only go back to the bus that the events came from.
- The archive keeps events **forever**, unless you choose a number of days. Events often contain names and addresses, so choose one, and ask whoever is responsible for data protection.

SNS has something similar, but only for FIFO topics: up to 365 days, and each subscription starts its own replay.

## 13. The new event bus

We have built a good mail room by now, with rules, a box for failures and a filing cabinet. But we had to add the cabinet ourselves. The rules for all teams hang on one common board. And a replay reaches everybody, unless we are careful.

In September 2026, AWS introduced a second generation, simply called **Custom Event Bus**. The one with rules is now "Classic". AWS recommends the new one for new applications. It isn't in every Region yet, so check the list first.

**Please note:** no simulator that we know supports this bus yet, and we don't use a real account. So this chapter has **no experiment**. Everything here comes from the documentation. The code compiles with the AWS library, but we never ran it.

### One idea changes everything

In the old mail room, the clerk copies a letter and shreds it. In the new one, the clerk **files every letter first**. The cabinet isn't an extra. It's the counter itself.

And the cards are different. Each one has a **bookmark**: "I have read up to here."

![The bus keeps every event, and each subscriber has its own place in it](images/eventbridge-new-bus.svg)

*Each subscriber moves at its own pace. A new one can start in the past, and nobody else notices.*

Many things follow from this:

| Situation | Bus with rules | New bus |
| --- | --- | --- |
| A new team needs the last three days | A replay from an archive, if there is one | It starts its bookmark three days ago |
| Who else notices? | All rules, unless you choose | Nobody |
| A listener must stop for an hour | Its events pile up elsewhere or are lost | Pause it, then continue where it stopped |
| How long are events kept? | Only in an archive | 1 day by default, up to 365 |

If you know Kafka or Kinesis, you recognise the idea. It's a stream with filters, without servers to manage.

### Publishing

The form is the same, but there are new fields. This event carries its own key against repeats:

```csharp
var bus = await client.CreateEventBusAsync(new V2.CreateEventBusRequest
{
    Name = "shop",
    StorageConfiguration = new() { RetentionPeriodInDays = 7 }
});

await client.PutEventsAsync(new V2.PutEventsRequest
{
    EventBusArn = bus.EventBusArn,
    Entries =
    [
        new()
        {
            Source = "shop.orders",
            DetailType = "OrderPlaced",
            Detail = """{ "OrderId": 1001, "Total": 40 }""",
            SystemMetadata = new() { DeduplicationId = "order-1001-placed" }
        }
    ]
});
```

If the same key arrives twice within five minutes, the bus keeps only the first. The answer to the second is still a success, with the code `DEDUPLICATED`. That solves the first row in the table of chapter 11, but only for five minutes, and only that row. **Listeners must still handle repeats.**

A second call, `PutRawEvents`, takes data in any shape, without the standard form. One request can have 100 events, instead of ten.

### Subscribing

One **subscriber** replaces a rule and its target. The team that listens creates it, even from another AWS account if the owner shares the bus:

```csharp
await client.CreateSubscriberAsync(new V2.CreateSubscriberRequest
{
    Name = "loyalty-orders",
    EventBusArn = bus.EventBusArn,
    StartingPosition = StartingPosition.POINT_IN_TIME,       // start in the past
    PointInTimeConfiguration = new()
    {
        PointType = PointType.TIMESTAMP,
        StartingPoint = DateTime.UtcNow.AddDays(-3)
    },
    FilterConfiguration = new()
    {
        Filters =
        [
            new()
            {
                Scope = FilterScope.DATA,
                Pattern = """{ "detail-type": ["OrderPlaced"] }"""
            }
        ]
    },
    InvokeConfiguration = new() { TargetArn = queueArn, RoleArn = roleArn },
    RetryPolicy = new() { MaxRetryAttempts = 185, MaxEventAgeInSeconds = 86_400 },
    OnFailureConfiguration = new() { Arn = failedQueueArn }
});
```

Read it from top to bottom: start three days ago, take only placed orders, bring them to this queue. The last two settings are there for a reason.

### Three traps when you come from the old bus

**1. The patience is much shorter.** The old bus tries for 24 hours. The new one tries **five times or for five minutes**, whichever ends first. After that, the event goes into the box for failures, or it's dropped. That's why the code above asks for 185 tries and 86,400 seconds, the maximum.

**2. The box doesn't contain the letter.** The old dead-letter queue holds the event itself. The new one holds only a **note**: which event, which subscriber, which error. The event is still in the cabinet, and you fetch it from there. So the note is worthless when the cabinet has already been emptied. With a retention of one day, a failure on Friday evening can't be repaired on Monday. **Recommendation:** keep events for at least a week.

**3. "FIFO" means something else.** The new bus can keep the order within an **event group**. But in SQS, a failed message blocks only its own group. Here, it holds up **all groups** of that subscriber, until it succeeds or is given up. So one bad order can stop everybody's orders.

If you move an existing rule, your patterns still work, with one exception: comparisons with `wildcard` aren't supported.

### Which one should I take?

**Recommendation:**

- **For something new,** begin with the new bus if it's in your Region and your tools support it. Built-in history and separate subscribers remove whole groups of problems.
- **For something that runs well,** there is no hurry. AWS says that both remain available, and events can flow from one to the other.
- **For news from AWS itself,** the bus with rules is still involved. The new bus can take in such events through an **event source**, but behind the scenes, AWS creates a rule on the old kind of bus to bring them over.
- **In an interview,** know both. The new one is only three months old, so most people still mean the bus with rules when they say EventBridge.

## 14. Building it, and the helpers around it

### The infrastructure as code

You shouldn't click topics and rules together by hand. The locked door of chapter 7 is a typical result. This is the topic for large orders, with the AWS CDK in TypeScript:

```ts
const orderPlaced = new sns.Topic(this, 'OrderPlaced');
orderPlaced.grantPublish(shop);

const largeOrders = new sqs.Queue(this, 'LargeOrders', { enforceSSL: true });
const undelivered = new sqs.Queue(this, 'LargeOrdersUndelivered', {
  retentionPeriod: Duration.days(14),
  enforceSSL: true,
});

orderPlaced.addSubscription(new SqsSubscription(largeOrders, {
  rawMessageDelivery: true,
  filterPolicyWithMessageBody: {
    Total: sns.FilterOrPolicy.filter(
      sns.SubscriptionFilter.numericFilter({ greaterThanOrEqualTo: 500 })),
  },
  deadLetterQueue: undelivered,             // for copies that never arrived
}));
```

We built this and looked at the result. From these few lines, the CDK has written the permission for the queue **and** the one for the box of undelivered copies, each with the condition that names our topic. These are exactly the parts that people forget.

And this is the bus, with one rule for the emails:

```ts
const bus = new events.EventBus(this, 'ShopBus');
bus.grantPutEventsTo(shop);

const emails = new sqs.Queue(this, 'Emails', { enforceSSL: true });
const notSent = new sqs.Queue(this, 'EmailsUndelivered', {
  retentionPeriod: Duration.days(14),
  enforceSSL: true,
});
```

```ts
new events.Rule(this, 'EmailRule', {
  eventBus: bus,
  eventPattern: { source: ['shop.orders'], detailType: ['OrderPlaced'] },
  targets: [new targets.SqsQueue(emails, {
    deadLetterQueue: notSent,
    message: events.RuleTargetInput.fromEventPath('$.detail'),
  })],
});
```

The line `fromEventPath('$.detail')` sends only the facts, without the standard form. It's the raw delivery of EventBridge. The alarm watches the box:

```ts
new cw.Alarm(this, 'EmailEventsNotDelivered', {
  metric: notSent.metricApproximateNumberOfMessagesVisible({
    period: Duration.minutes(1),
  }),
  threshold: 1,
  evaluationPeriods: 1,
});
```

### Changing the letter on the way

Sometimes the target expects another shape, for example a chat tool that wants a field called `text`. A small **input transformer** can do it, without a program:

```csharp
new()
{
    Id = "chat",
    Arn = arn,
    InputTransformer = new()
    {
        InputPathsMap = new()
        {
            ["id"] = "$.detail.OrderId",
            ["sum"] = "$.detail.Total"
        },
        InputTemplate = """{ "text": "Order <id> was placed for <sum> euros" }"""
    }
}
```

For order 1002, the target received:

```text
{"text": "Order 1002 was placed for 800 euros"}
```

**Recommendation:** use this to rename and to pick fields. As soon as you want to calculate something, write a small function. You can test a function, but you can't easily test a template.

### Lambda as a target

A rule can call a Lambda function directly. Know who is responsible for what: EventBridge and SNS only hand the event over. Lambda **accepts** it into a waiting line of its own and says "thank you" at once. For the mail room, the delivery is done.

If your code then fails, that's Lambda's business. By default, it tries twice more, and then the event is gone, unless the **function** has its own destination for failures. So you'd need a second box, in a second place. A queue in front of the function is often easier to understand, because all waiting and all failures are in one place.

### Three relatives

The name EventBridge covers more than the bus. Three helpers solve problems for which people often write programs:

| Helper | What it does | Example |
| --- | --- | --- |
| **Scheduler** | Calls something at a certain time, once or again and again | "Remind the customer in 24 hours if the order isn't paid" |
| **Pipes** | Connects **one** source with **one** target, with a filter in between | From a queue to a workflow, without your own worker |
| **API destinations** | Calls a web address, with a login and a speed limit | Sends events to a partner |

API destinations have one trap. **Documented:** the partner must answer within **five seconds**. If the partner is slower, the call counts as failed and is repeated, although the partner may have done the work.

## 15. Running it

### What to watch

With a queue, there is one number that tells you nearly everything: the age of the oldest message. A mail room has no such number, because nothing waits there for long. Instead, compare the four stages of chapter 4:

| Stage | SNS | EventBridge, with rules |
| --- | --- | --- |
| Accepted | `NumberOfMessagesPublished` | `PutEventsFailedEntriesCount` should be 0 |
| Matched | `NumberOfNotificationsFilteredOut` | `MatchedEvents`, `TriggeredRules` |
| Delivered | `NumberOfNotificationsDelivered` | `Invocations`, less `FailedInvocations` |
| Given up | `NumberOfNotificationsFailed` | `FailedInvocations`, `InvocationsSentToDlq` |
| Handled | The age and the DLQ of each queue | The age and the DLQ of each queue |

**Recommendation:** start with these four alarms.

1. **Something is in a dead-letter queue** of a subscription or target. One message is enough.
2. **The box itself can't be reached:** `NumberOfNotificationsFailedToRedriveToDlq` in SNS, `InvocationsFailedToBeSentToDlq` in EventBridge. These events are lost.
3. **It has become too quiet.** If the shop usually has 200 orders an hour, and the rule matches none, something is wrong. No error will tell you, so only this alarm can find a wrong filter, a wrong bus name or a publisher that has stopped.
4. **The age of the oldest message** in every queue behind it.

The third alarm is the easiest one to forget.

### Following one order

An order now passes through a shop, a bus, three queues and three programs. When a customer calls, you want to find all of its traces. So put a **correlation ID** into every event, copy it into every event that follows from it, and write it into every log line. Later, you search for one value and see the whole story.

### Who may do what

There are two doors, and each has its own lock:

- **Who may publish?** The shop's role needs `sns:Publish` or `events:PutEvents`, for this topic or bus only. Whoever can publish `OrderPlaced` can make your company ship jewellery.
- **Who may deliver?** The queue must let the mail room in, and only for this topic or rule. The new bus uses a role for this instead of a queue policy.

If another account should use your bus, its owner needs a permission in the policy of the bus. And think about what's inside: **everybody who may listen can read the whole event.** A filter saves money. It isn't protection for secret data.

### What it costs

An example: 10 million orders a month, three listeners behind queues, 2 KB for each event. These are list prices from December 2026 for the Region in Virginia, without the free amounts and without the queues:

| | How you pay | Our example |
| --- | --- | --- |
| **SNS,** normal topic | $0.50 for a million publishes. Copies to queues are free. | $5 |
| **EventBridge,** with rules | $1.00 for a million events. Rules and targets in your account are free. | $10 |
| **EventBridge,** new bus | $0.18 for each GB in, $0.05 for each GB out to a listener | $6.60 |

The three are close. But look at **how** each one counts. SNS and the old bus count events, and each 64 KB counts as one. The new bus weighs them. With 64 KB for each event instead of 2 KB, the first two cost the same as before, and the new bus costs about **32 times** as much. So keep events small.

The queues and the programs behind them cost extra. **Prices change,** so check them before you decide.

### Limits worth knowing

**Documented,** and many can be raised:

| | SNS, normal topic | EventBridge, with rules | New bus |
| --- | --- | --- | --- |
| Size of one event | 256 KB, up to 1 MB if you ask | Just under 1 MB for the whole request | 1 MB for the whole request |
| Events in one request | 10 | 10 | 100 |
| Listeners | 12.5 million for each topic | 300 rules on a bus in most Regions | 10,000 on a bus |
| Speed | 300 to 30,000 a second, depending on the Region | Depends strongly on the Region | 500,000 a second on a bus |

Look up the speed for **your** Region before a big sale. For the bus with rules in Mumbai, for example, it's 600 requests a second, far less than in the largest Regions.

If an event is too large, put the data into storage (S3) and send only its address.

## 16. Eight problems from production

Each problem follows the same path: what you see, the code, what happens, how to confirm it, and the fix with its price.

### Problem 1: one team hears nothing, and nobody notices

**What you see.** For three days, no stock has been reserved. There are no errors in the shop and none in the stock program. Its queue is empty.

**The code.** Nothing has changed in the code. Somebody "tidied up" the policy of the stock queue.

**What happens.** SNS may no longer write into the queue. That is a locked door, so it doesn't retry. Every copy is given up at once.

**How to confirm it.** `NumberOfNotificationsFailed` has risen since the change. It counts for the whole topic, but the topic's delivery logs, if you turn them on, name the queue and the error.

**The fix.** Restore the permission, with the topic as a condition. Add a dead-letter queue to the subscription, with an alarm. Then bring back the lost orders from the database.

**The trade-off.** Another queue for every subscription. It costs almost nothing while it's empty.

### Problem 2: the filter that is always quiet

**What you see.** The team for large orders gets no messages, and its members think that business is slow.

**The code.** A filter for `Total`, without `FilterPolicyScope`. The total is in the message.

**What happens.** SNS looks at the labels, finds no `Total`, and drops the copy. This is experiment 5.

**How to confirm it.** The metric `NumberOfNotificationsFilteredOut-NoMessageAttributes` counts exactly this case.

**The fix.** Set the scope to `MessageBody`, or let the publisher add the label.

**The trade-off.** Looking into the message has a small price. With labels, the publisher must know what listeners want to filter by.

### Problem 3: "PutEvents succeeded", but the event isn't there

**What you see.** The log says "published". No rule was triggered.

**The code.** `await events.PutEventsAsync(request);` and nothing after it.

**What happens.** One of three things: the entry was refused, and nobody looked at `FailedEntryCount`. The name of the bus was wrong. Or no rule matched.

**How to confirm it.** Log the failed entries with their error codes. Compare the bus name letter by letter. Then test the pattern with the real event.

**The fix.** The publisher class from chapter 10. Read the bus name from the settings that the infrastructure code writes, and never type it by hand.

**The trade-off.** The caller must now decide what to do when publishing fails. An outbox can simply try again later.

### Problem 4: the bill has doubled overnight

**What you see.** Millions of `OrderChanged` events, although the shop is quiet.

**The code.** A listener that saves the order and announces the change.

**What happens.** It hears itself, as in experiment 10.

**How to confirm it.** Take one order and count its events. If hundreds have the same content, it's a loop.

**The fix.** First, turn off the rule. That stops the loop at once. Then leave out the program's own `source`, and publish only if something has really changed.

**The trade-off.** Somebody must compare the old and the new data. A budget alarm for the account helps against the next loop.

### Problem 5: everybody gets last month's emails

**What you see.** Thousands of customers get a confirmation for an old order.

**The code.** `StartReplay` for one new team, without a list of rules.

**What happens.** The replay went to all rules, including the one for emails.

**How to confirm it.** The events in the email queue have the field `replay-name`.

**The fix.** Cancel the replay at once with `CancelReplay`. Next time, name the rules. Let the email rule leave out replayed events, and let the email program drop orders older than a day.

**The trade-off.** The email team can't use a replay any more after its own outage, unless it changes the rule for that time.

### Problem 6: a release loses events

**What you see.** After every release of the partner service, a few orders are missing.

**The code.** A subscription with a web address, and the normal retry settings.

**What happens.** The release takes three minutes. SNS tries for one, as experiment 6 shows.

**How to confirm it.** The times of the missing orders fall into the release.

**The fix.** Subscribe a queue, and let the service read from it.

**The trade-off.** The service must now ask for its messages instead of being called.

### Problem 7: a new field breaks an old listener

**What you see.** The shop releases a small improvement, and the reports are wrong.

**The code.** The shop renamed `Total` to `TotalAmount`.

**What happens.** The report program finds no `Total` and calculates with 0. No error, as in experiment 4.

**How to confirm it.** Compare events from before and after the release.

**The fix.** Publish both fields until no listener needs the old one. In general: **add** fields, but never rename or remove them, or change what they mean.

**The trade-off.** Events carry old fields for months. That is the price of not knowing your listeners.

### Problem 8: the new bus gives up too early

**What you see.** A team has moved to the new event bus. After its target was down for ten minutes, events are missing.

**The code.** A subscriber without `RetryPolicy` and without `OnFailureConfiguration`.

**What happens.** The new bus tries for five minutes at most, and then it drops the event. The old one tried for a day.

**How to confirm it.** The metric `EventsDropped` of the subscriber.

**The fix.** Set both limits and a destination for failures. The events are still on the bus, so start a second subscriber at the time of the failure. It fetches what was lost, if the retention is long enough.

**The trade-off.** With an ordered subscriber, long retries hold up everything behind them.

### From symptom to cause

| What you see | Look first at |
| --- | --- |
| One listener gets nothing, others do | The queue policy, then the filter |
| Nobody gets anything | The bus name, `FailedEntryCount`, the region |
| `OrderId` is 0 or empty | The envelope, or a renamed field |
| Events are missing after a release | A web address without a queue |
| The same event twice | The publisher tried again, or a replay if there is a `replay-name` |
| Many events for one order | A loop |

## 17. Architecture and design

This chapter is mostly **recommendation**. It's about when to announce, what to say, and who is responsible.

### What you gain, and what you pay

| You gain | You pay |
| --- | --- |
| New listeners without changing the publisher | Nobody sees the whole process in one place |
| One broken listener doesn't hurt the others | Results come later, and not all at the same time |
| The publisher is fast | "Sent" says nothing about "done" |
| Teams can work separately | The event becomes a contract that is hard to change |

There is a third party that people forget: the customer. Right after the order, the email is there, but the points aren't. Decide what the page shows in the meantime.

### Choosing the mail room

```mermaid
flowchart TD
    A["Must exactly one program do the work?"] -->|"yes"| B["A queue: SQS"]
    A -->|"no, several want the news"| C["Many kinds of events, other accounts, or news from AWS?"]
    C -->|"no"| D["SNS, with a queue for each listener"]
    C -->|"yes"| E["Must listeners go back in time?"]
    E -->|"sometimes, or no"| F["EventBridge"]
    E -->|"often, and at high volume"| G["The new bus,<br/>Kinesis or Kafka"]
```

*Start with the first question. Many "events" are really tasks for one program.*

| | Strong at | Weak at |
| --- | --- | --- |
| **SNS** | Speed, very many listeners, messages to people, a low price | Keeps nothing. One topic for each kind of event. |
| **EventBridge, with rules** | Choosing by content, AWS events, partners | Fewer listeners, no order |
| **EventBridge, new bus** | History for each listener, order, high volume | New, not in every Region, few tools yet |
| **Kinesis, Kafka** | Strict order in each part, very high volume, your own way of reading | You manage more, and there are no simple filters |

They also work together. A common design has an event bus between teams, and inside one team, SNS or plain queues.

### How much should an event say?

| | A thin event | A full event |
| --- | --- | --- |
| Example | `{ "OrderId": 1001 }` | The order with items, prices and address |
| The listener | Must ask the shop for the rest | Has everything it needs |
| Danger | All listeners call the shop at the same moment. The answer may already be newer than the event. | Personal data in many places. Every field becomes a promise. |

**Recommendation:** the middle way. Send the IDs, the version, and the few facts that most listeners need, such as the total and the country. Leave out what is private or large.

It could look like this:

```json
{ "EventId": "order-1001-placed", "CorrelationId": "7f3a",
  "OrderId": 1001, "Version": 1, "Total": 40, "Country": "DE" }
```

### An event is a promise

You don't know who listens, so you can't know whom a change will break. Treat events like a public API:

- **Add** fields freely. Listeners must ignore what they don't know.
- **Never** rename, remove or change the meaning of a field.
- For a really new shape, publish a new `detail-type`, such as `OrderPlaced.v2`, **beside** the old one until nobody uses the old one.
- Write down every event, with an owner and an example. EventBridge can collect the shapes in a **schema registry**.

### Who leads the process?

An order needs payment, stock and shipping. There are two ways to connect these steps.

**Everybody dances to the music.** Payment listens to `OrderPlaced` and announces `PaymentTaken`. Shipping listens to that. Nobody leads. This is called **choreography**.

**Somebody leads.** One program, or a service such as AWS Step Functions, says, "Now take the payment. Now send the parcel. If that fails, give the money back." This is called **orchestration**.

| | Choreography | Orchestration |
| --- | --- | --- |
| Adding a listener | Easy | A change in the leader |
| "Where is order 1001 right now?" | Hard. You collect it from many logs. | One look |
| Undoing steps after a failure | Every team must think of it | In one place |

**Recommendation:** lead what must succeed **together**, such as payment, stock and shipping. Announce what merely **follows** from it, such as emails, points and reports.

### Who owns what?

- The **publisher** owns the event: its name, its shape and its promise.
- The **listener** owns its rule or subscription, its queue, its two dead-letter queues and its alarms.
- A **platform team** may own the bus, the naming rules and the templates. But it shouldn't have to approve every rule.

### When not to announce

- **You need the answer now.** "Is this card valid?" is a question. Ask it with a direct call.
- **There is one receiver, and it must act.** That's a command. Use a queue.
- **Both parts live in one program and one database.** A method call in one transaction is simpler, and it can't get lost.
- **Nobody can say who will watch it.** Every bus needs someone who notices the silence.

### Plan for the bad day

Before an event goes live, answer these questions for every important listener:

1. What happens if it's down for two hours? And for two days?
2. How would we notice that it hears nothing?
3. How do we bring back what it has missed: from an archive, the bus or the database?
4. What happens if it gets everything twice?

## 18. Preparing for the interview

### What to study, and how deeply

This table sorts the topics in two ways. **Depth:** **L1** means you can look it up, **L2** means you can explain and use it, and **L3** means you know what happens inside and can find errors. **Priority:** **P1** is critical in an interview, **P2** is important, and **P3** is a bonus.

| Topic | Chapter | Depth | Priority |
| --- | --- | --- | --- |
| Why publish and subscribe, and when not to | 1, 17 | L3 | P1 |
| Fan-out: a topic with one queue for each listener | 3, 7 | L3 | P1 |
| Events and commands | 4 | L3 | P1 |
| Accepted, matched, delivered, handled | 4, 15 | L3 | P1 |
| Failed deliveries, and the two dead-letter queues | 7 | L3 | P1 |
| Duplicates, order and idempotent listeners | 11 | L3 | P1 |
| SNS, EventBridge, SQS and streams compared | 8, 17 | L3 | P1 |
| Outbox: save and announce | 10 | L3 | P1 |
| Filters and patterns | 6, 9 | L2 | P1 |
| Half-failed requests | 10 | L2 | P2 |
| Archive, replay and their dangers | 12 | L2 | P2 |
| Changing the shape of an event | 17 | L3 | P2 |
| Choreography and orchestration | 17 | L2 | P2 |
| Monitoring silence | 15 | L2 | P2 |
| The new event bus | 13 | L2 | P2 |
| Prices and exact limits | 15 | L1 | P3 |

If you have one evening, read chapters 3, 7 and 11 and do their experiments. Then answer the four questions at the end of chapter 17 for a system that you know.

### What interviewers are really testing

**Choosing the service.** They want to know whether you choose by the problem or by habit.

| Answer | What it shows |
| --- | --- |
| Basic | "SNS is push, SQS is pull, and EventBridge is newer" |
| Senior | Separates tasks from news, puts a queue behind each listener, and names what each service doesn't keep |
| Staff or principal | Starts with who owns the event and who needs history, adds cost and limits, and says when a direct call is better |

**Lost events.** They want to know whether you believe "200 OK".

| Answer | What it shows |
| --- | --- |
| Basic | "SNS retries, so nothing gets lost" |
| Senior | Knows that a missing permission isn't retried, that no match means no error, and that there are two different dead-letter queues |
| Staff or principal | Finds silence with alarms, has a plan to bring events back, and tests it before the bad day |

**Duplicates and order.** They want to know whether you put the solution in the right place.

| Answer | What it shows |
| --- | --- |
| Basic | "We use FIFO, so it can't happen" |
| Senior | Uses a stable event ID from the publisher and a version number, and knows what FIFO covers and what it doesn't |
| Staff or principal | Makes repeats harmless by design, tests them automatically, and can say which steps really need an order |

**Living with events for years.** They want to know whether you have seen a system grow.

| Answer | What it shows |
| --- | --- |
| Basic | "Services are decoupled" |
| Senior | Changes events only by adding, traces one order through all services, and avoids loops |
| Staff or principal | Treats events as contracts with owners, decides what is led and what is only announced, and sees the cost of a process that nobody can see as a whole |

### Questions to practise

These have no answers here on purpose. Say yours aloud, then compare it with the chapter.

1. The shop gets "200 OK" from `Publish`. What do you know now, and what don't you know?
2. Why do we put a queue between a topic and a program? When would you leave it out?
3. A topic has three queues. One of them gets nothing. How do you find out why?
4. What is the difference between the dead-letter queue of a subscription and that of a queue?
5. A filter policy is correct, and still nothing arrives. Name three reasons.
6. When would you choose EventBridge instead of SNS? And when the other way round?
7. `PutEvents` returns without an exception. What must the code do next?
8. The same event arrives twice with different IDs. Where did it come from, and how do you recognise it?
9. What can go wrong during a replay?
10. You must rename a field in an event that eight teams use. How do you do it?

### Scenarios for a longer conversation

Take five to ten minutes for each, and ask questions first.

1. **The silent week.** The finance team finds out on Friday that it has received no orders since Monday. Nobody saw an error. Find the cause, bring back the orders, and make sure that it's noticed within an hour next time.
2. **The eighth listener.** A shop calls seven services one after the other when an order is placed, and it takes four seconds. An eighth service is coming. Redesign it. Which calls stay as they are, and why?
3. **The big migration.** A company has 60 SNS topics and 200 subscriptions, and wants "one event bus for everything". What do you ask, what do you move first, and what do you leave alone?
4. **The angry customers.** After a replay, 8,000 customers got an old email. Explain to a manager what happened, and design the process so that it can't happen again.

### You are ready when you can

- Draw one topic, three queues and all the boxes for failures, and say what lands in each.
- Name four ways to lose an event without any error message.
- Say from memory how patiently each kind of address is treated: minutes, hours or days.
- Read an event pattern with a list in the event, and predict the result.
- Explain the difference between an event and a command with your own example.
- Describe what the new event bus changes, and one danger that it brings.

## 19. Answers to the check questions

1. **Only the second, and only partly.** The other listeners get their messages now. But the failed one is still lost, and the shop must still know everybody.
2. **The shop would wait,** or at least keep a part of its memory busy, and with it perhaps the customer. After a restart, the list of open deliveries would be gone. So deliveries must be stored, and somebody else must do the waiting.
3. **Only the orders from now on.** SNS keeps nothing. The old orders must come from the database or a report.
4. **It breaks, or worse.** It still unpacks the envelope and looks for `Message`, which isn't there any more. Messages of both kinds can also be in the queue at the same time. So first teach the program to read both, and then change the setting.
5. **Nothing.** Names in a filter must be written exactly as in the message.
6. **No.** Lambda accepted the event, so for SNS, the delivery is done. Now Lambda's own rules apply: by default, two more tries. Chapter 14 comes back to this.
7. **A success.** The documentation says that the answer is a 200, the event isn't counted as failed, and it's dropped. (Our simulator reports an error instead, so a test on your computer finds the mistake, but production doesn't.)
8. **None that we have tried.** "Anything but ring" is true as soon as one item isn't a ring. The simplest solution is a field from the shop, such as `"ContainsRing": false`. Another is to let all orders through and check in the program.
9. **The two good ones would be published twice,** and each listener would get them twice.
10. **A loop with two helpers.** A publishes, B hears it and publishes, A hears that, and so on. Each leaves out only its own events. That's why "publish only if something has changed" is the better protection.
11. **Whoever comes first wins, and the other does nothing.** If the email program writes down the event, the stock program thinks that it's finished. Each listener needs its own list, or its own name in the key.
12. **No.** Each event holds only one step, so none may be skipped, and the older one mustn't be thrown away. You need all of them, in order: a FIFO topic, or better, events that carry the whole result.
13. **Yes, if you name only the rule of the stock program.** It must also cope with orders that were changed or cancelled since Monday. And orders that it did handle must not be counted twice.

## 20. Quick revision

### The ideas that explain the rest

1. **An event says what has happened.** The publisher doesn't know who listens.
2. **Accepted isn't delivered, and delivered isn't handled.** "200 OK" is only the first step.
3. **The clerk keeps nothing.** Whoever has no card at that moment misses the news.
4. **One queue for each listener.** The mail room spreads the news, and the queue keeps it.
5. **A locked door isn't tried again.** A missing permission loses events from the first second.
6. **Silence is not an error.** A wrong filter, a wrong bus and a quiet day look the same.
7. **A successful request can contain failed entries.**
8. **Your own ID and your own version** go into every event. They make repeats and wrong order harmless.
9. **A replay is for everybody,** unless you name the rules.
10. **An event is a promise.** Add to it, but never take away.

### The services side by side

| | SNS | EventBridge, with rules | New event bus |
| --- | --- | --- | --- |
| Keeps events | No | Only in an archive | Yes, 1 to 365 days |
| Chooses by | Labels, or fields of the message | Any field, with more comparisons | The same, without `wildcard` |
| Tries a queue for | 23 days | 24 hours | 5 minutes, if you change nothing |
| Order | Only FIFO topics | No | Per group, if you ask for it |
| Counts against you | Each publish | Each event | Each GB in and out |
| Sends to people | Yes | No | No |

### If you want to

| Goal | Use |
| --- | --- |
| Tell many programs one thing, simply and cheaply | An SNS topic with a queue for each listener |
| Choose by the content, or listen to AWS itself | EventBridge |
| Give one program one task | SQS, without a mail room |
| Find out why a copy never arrived | A dead-letter queue on the subscription or target |
| Notice that nothing arrives | An alarm on too **few** events |
| Bring old events to one new listener | A replay with a named rule, or a subscriber that starts in the past |
| Save data and announce it safely | The outbox pattern |
| Do something in 24 hours | EventBridge Scheduler |
| Connect one queue to one target without code | EventBridge Pipes |
| Stop a loop right now | Disable the rule |

## 21. Sources

**AWS documentation**

- SNS: [retries](https://docs.aws.amazon.com/sns/latest/dg/sns-message-delivery-retries.html), [dead-letter queues](https://docs.aws.amazon.com/sns/latest/dg/sns-dead-letter-queues.html), [raw delivery](https://docs.aws.amazon.com/sns/latest/dg/sns-large-payload-raw-message-delivery.html) and [encryption keys](https://docs.aws.amazon.com/sns/latest/dg/sns-key-management.html)
- SNS filters: [where they look](https://docs.aws.amazon.com/sns/latest/dg/sns-message-filtering-scope.html) and [their limits](https://docs.aws.amazon.com/sns/latest/dg/subscription-filter-policy-constraints.html)
- SNS: [FIFO topics](https://docs.aws.amazon.com/sns/latest/dg/sns-fifo-topics.html), [metrics](https://docs.aws.amazon.com/sns/latest/dg/sns-monitoring-using-cloudwatch.html) and [limits](https://docs.aws.amazon.com/general/latest/gr/sns.html)
- EventBridge: [publishing](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-putevents.html), [patterns](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-event-patterns.html) and [good patterns](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-patterns-best-practices.html)
- EventBridge: [retries](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rule-retry-policy.html), [dead-letter queues](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rule-dlq.html), [archive](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-archive.html), [metrics](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-monitoring.html) and [limits](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-quota.html)
- The new bus: [overview](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus.html), [differences from Classic](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-migrate.html), [retries and records](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-retry.html), [order and repeats](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-ordering.html) and [starting in the past](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-replay.html)
- Lambda: [failed events](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html)
- Prices: [SNS](https://aws.amazon.com/sns/pricing/) and [EventBridge](https://aws.amazon.com/eventbridge/pricing/). Library: [Event Ruler](https://github.com/aws/event-ruler)

**How the experiments were run.** In December 2026, on .NET 10 under Windows, with the real AWS SDK for .NET, version 4. The programs talked to **moto** 5.2.7, a simulator on our machine. A script copied the code and the output into this guide. Experiments 2 and 12 need no AWS. Experiment 6 is arithmetic with numbers from the documentation. Experiment 8 ran AWS's own library, Event Ruler 2.3.0, on Java 17. The infrastructure code was built with the AWS CDK 2.279, and its result passed a check with cfn-lint.

**What was not run.** Nothing ran in a real AWS account. The simulator delivers each event once and in order. It never tries again, has no dead-letter queues for deliveries and doesn't check permissions. So the failures in chapter 7 come from the documentation, as do the rare duplicates, the 15 minutes for a changed filter, FIFO topics and the choice of rules in a replay. **The new event bus in chapter 13 wasn't run at all.** Its code was only compiled. The numbers of experiment 10 describe our machine, not AWS.

**What is opinion.** Chapter 17 and everything marked "Recommendation" are engineering judgment. The prices are from AWS's public list for Virginia. This guide was written with the help of Claude, an AI assistant.
