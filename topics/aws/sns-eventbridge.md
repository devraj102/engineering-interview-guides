# Amazon SNS and EventBridge

*A complete guide to announcing events: understand them, run them in production, and explain them*

Last updated: 24 December 2026

This guide teaches two AWS services that carry news from one program to many others: Amazon Simple Notification Service (SNS) and Amazon EventBridge. It follows one online shop. In each chapter the shop gains something, and then something new goes wrong. By the end, you'll have seen why each feature exists, how it behaves when things fail, and which decisions an architect has to defend.

You don't need to know AWS. You should be able to read C#. The little that you need about queues is explained on the way, and the guide to [Amazon SQS](sqs.md) teaches the rest. The output printed here is real. The programs talk to a simulator on our own machine, not to a real AWS account, and the last page says what we couldn't test.

**How sure can you be of a statement?** Where it matters, the text says which kind it is:

- **Documented:** AWS promises it. The link beside it leads to the page.
- **Experimentally observed:** we saw it on our machine. It may differ elsewhere.
- **Recommendation:** engineering judgment. Good engineers may disagree.

<!-- toc -->

- [1. Why announce something?](#1-why-announce-something)
  - [Experiment 1: three sends, one wrong name](#experiment-1-three-sends-one-wrong-name)
- [2. A mail room, made by hand](#2-a-mail-room-made-by-hand)
  - [Experiment 2: the power cut](#experiment-2-the-power-cut)
- [3. Meet Amazon SNS](#3-meet-amazon-sns)
  - [Experiment 3: listeners come and go](#experiment-3-listeners-come-and-go)
- [4. Words that sound alike](#4-words-that-sound-alike)
- [5. The envelope](#5-the-envelope)
  - [Experiment 4: a thank-you for order 0](#experiment-4-a-thank-you-for-order-0)
- [6. Who wants what: filters](#6-who-wants-what-filters)
  - [Experiment 5: the filter that found nothing](#experiment-5-the-filter-that-found-nothing)
- [7. When a copy can't be delivered](#7-when-a-copy-cant-be-delivered)
- [8. Twice, and in the wrong order](#8-twice-and-in-the-wrong-order)
  - [Experiment 6: the answer that got lost](#experiment-6-the-answer-that-got-lost)
  - [Experiment 7: one list for everybody](#experiment-7-one-list-for-everybody)
- [9. Meet Amazon EventBridge](#9-meet-amazon-eventbridge)
  - [Experiment 8: three events, two rules](#experiment-8-three-events-two-rules)
- [10. Patterns in depth](#10-patterns-in-depth)
  - [Experiment 9: eight patterns, one event](#experiment-9-eight-patterns-one-event)
- [11. Publishing safely](#11-publishing-safely)
  - [Experiment 10: three letters, one torn](#experiment-10-three-letters-one-torn)
- [12. Going back: archive and replay](#12-going-back-archive-and-replay)
  - [Experiment 11: the loyalty team catches up](#experiment-11-the-loyalty-team-catches-up)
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
- [20. Brush up](#20-brush-up)
- [21. Sources](#21-sources)

<!-- /toc -->

## 1. Why announce something?

### The shop that must know everybody

Our online shop sells jewellery. When a customer places order 1001, three other programs have work to do. One sends the email, one reserves the stock, and one takes the payment. Each has its own queue, so that a slow program doesn't hold up the others.

A **queue** keeps messages until a program, the **worker**, has time for them. The worker does the work and then deletes the message. If it crashes before that, the message comes back. After several failures, the queue can move it to a second queue.

The simplest way is to let the shop send three messages, one after the other. It works on the first day. Then the company grows. The loyalty team wants to know about orders, then the fraud team, then the people who make reports. Each time, somebody must change, test and release the **shop**, although nothing about ordering has changed. The second problem is quieter, and it's worse.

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

### Turn it around

Look at the three messages again: send an email, reserve stock, take a payment. The shop is giving **orders to others**. So it must know who they are and what they do.

But the shop really knows only one thing: **order 1001 was placed**. What if it just said that, once? Whoever is interested could listen.

![Before, the shop sends three messages. After, it announces one event and three listeners hear it](images/sns-before-after.svg)

*On the left, a new listener means a change in the shop. On the right, the shop doesn't notice.*

A message that says what **has happened** is called an **event**. Announcing it to everyone who listens is called **publish and subscribe**, or pub/sub. The one who announces is the **publisher**, and each listener is a **subscriber**, or more generally a **consumer**.

**Still open.** Somebody must carry the news from the one to the many. Who, and what happens if that somebody falls over?

### Check your understanding

**Check yourself 1.** A colleague puts a `try` and `catch` around each of the three sends, so that one failure doesn't stop the others. Which of our two problems does that solve?

**Check yourself 2.** Another colleague moves the payment to first place in the method. The stock queue still has the wrong name. What is better now, and what isn't? ([Answers](#19-answers-to-the-check-questions))

## 2. A mail room, made by hand

Before we use a service, let's build the part in the middle ourselves. It's small, and it shows what such a service must do behind its door.

### First try: a list of listeners

The obvious solution is a list. Everyone who is interested puts a function on it, and the shop's news is passed to each one in turn:

```csharp
foreach (var listener in listeners)
    await listener("order 1001 was placed");
```

The shop no longer knows who listens. But if the second listener fails, the third hears nothing. That's experiment 1 again, only in a different place. And if we catch the error and go on, the second listener has missed the news for good.

What is missing is a **memory**. Somebody must know who has got the news and who hasn't.

### The mail room and its delivery book

Think of the mail room in a large company. On the wall hang **cards**. Each card says, "I want a copy. Bring it to this address." At the counter sits a clerk, and in front of the clerk lies the **delivery book**.

1. The shop brings a letter: "Order 1001 was placed."
2. The clerk writes **one line in the book for each card**. Only then does the clerk say "thank you", and the shop can leave.
3. The clerk walks to the addresses. When a copy has been handed over, its line gets a **tick**.
4. If a door is closed, the line stays open, and the clerk tries again later.

![The mail room: a letter becomes one line in the delivery book for each card, and each line has its own fate](images/sns-mail-room.svg)

*The book remembers copies, not letters. A letter without a matching card leaves no line at all.*

This picture will explain nearly every rule in this guide, so let's test it at once. In code, the book is a list of lines, and the clerk adds lines and walks:

```csharp
public class Line(string letter, string address)      // one line in the book
{
    public string Letter => letter;
    public string Address => address;
    public bool Done { get; set; }
}

public class Clerk(List<Line> book, Dictionary<string, Action<string>> cards)
{
    public void Accept(string letter)
    {
        foreach (var address in cards.Keys)
            book.Add(new Line(letter, address));
    }                                                 // now say "thank you"

    public void Walk()                                // one round of deliveries
    {
        foreach (var line in book.Where(line => !line.Done))
        {
            try { cards[line.Address](line.Letter); }
            catch (DoorClosed) { continue; }          // stays open, try later
            line.Done = true;                         // the tick
        }
    }
}
```

### Experiment 2: the power cut

**Objective.** Find out what the book saves when the clerk stops in the middle of a walk.

```csharp
var book = new List<Line>();                      // think of a stored table
var clerk = new Clerk(book, cards);
clerk.Accept("order 1001");
```

The stock department is closed on the first walk. And at the payment department, the worst moment happens: the copy is handed over, and **before the clerk can write the tick**, the power fails. A new clerk takes over the same book.

**Predict.** Which departments get the letter in the end? Does anyone get it twice?

**Observe.**

```text
first walk
  email got order 1001
  stock is closed
  payment got order 1001
  power cut, before the tick
  book: email done, stock open, payment open
a new clerk, the same book
  stock got order 1001
  payment got order 1001
  book: email done, stock done, payment done
```

**Explain.** Go through the lines of the book:

- **Email** had its tick. The new clerk didn't go there again.
- **Stock** had an open line, because the door was closed. So it got its copy on the second walk. Without the book, this news would be lost.
- **Payment** also had an open line, although the copy **had** arrived. The new clerk can't know that. The book looks the same in both cases: open.

So payment got the letter twice. Could the clerk write the tick first and hand over the copy afterwards? Then a power cut in between would leave a tick without a delivery, and the news would be lost. Handing over and ticking are two steps, and something can always happen between them.

A mail room must choose: **maybe twice, or maybe never.** SNS and EventBridge choose "maybe twice". This promise is called **at-least-once delivery**.

**Apply.** Whenever something is delivered over a network and confirmed afterwards, expect repeats. They aren't a bug in the service. They are the price of not losing anything.

**The shop now** says its news once, and each listener has its own line in the book. **Still open:** our book lives in memory. A real one must be stored safely, and somebody must run this mail room day and night.

### Check your understanding

**Check yourself 3.** The clerk says "thank you" **before** writing the lines, to be faster. Then the power fails. What does the shop believe, and what is true?

**Check yourself 4.** The stock department is closed for a whole day. Does the email department notice anything? Which part of the design decides that? ([Answers](#19-answers-to-the-check-questions))

## 3. Meet Amazon SNS

### The same mail room, run by AWS

Everything from the last chapter has a name in SNS:

| In the mail room | In Amazon SNS |
| --- | --- |
| The counter for one kind of letter | A **topic** |
| Bringing a letter | **Publish** |
| A card with an address | A **subscription** |
| "Only if the order is over 500 euros" on the card | A **filter policy** |
| The lines and ticks in the delivery book | Kept inside SNS. You see them only as metrics. |
| A door that is locked for the clerk | A missing permission |
| A box for copies that couldn't be delivered | A **dead-letter queue** |

**Documented:** SNS stores an accepted message in several separate data centres [before it answers](https://aws.amazon.com/sns/faqs/). That's the "thank you" after writing in the book.

(The SQS guide compares SNS with a loudspeaker. That fits one part of the story: whoever isn't listening misses the news. But a loudspeaker can't try again, and SNS can.)

A card can carry several kinds of addresses, which SNS calls **protocols**. For programs, there are SQS queues, Lambda functions (your code, started by AWS when something arrives), web addresses, and Firehose, which writes data into storage. For people, there are email addresses, phone numbers and phone apps. This guide is about programs.

### Experiment 3: listeners come and go

**Objective.** Find out who gets which order when listeners join at different times.

We need two small functions, one to publish and one to hang up a card. (An **ARN** is the full name of a thing in AWS, such as a queue.)

```csharp
async Task PublishAsync(OrderPlaced order)
{
    var text = JsonSerializer.Serialize(order);
    var answer = await sns.PublishAsync(topicArn, text);
    Console.WriteLine(
        $"published order {order.OrderId}: HTTP {(int)answer.HttpStatusCode}");
}
```

```csharp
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

**Explain.** Look at the cards that were on the wall **at the moment of each letter**:

- **Order 1001:** no cards, so no lines in the book. There was nothing to deliver, and the letter was gone. **The shop still got a normal "200 OK".**
- **Order 1002:** two cards, two lines, two copies.
- **Order 1003:** three cards. The loyalty team got this order, but not the two before. When its card went up, their lines were already ticked or had never existed.

```mermaid
sequenceDiagram
    participant S as Shop
    participant T as Topic
    participant E as Email queue
    participant K as Stock queue
    S->>T: publish order 1002
    Note over T: writes two lines
    T-->>S: 200 OK
    T->>E: copy, then tick
    T->>K: copy, then tick
```

*The answer comes after the book, and before the deliveries. So it says nothing about them.*

**Apply.** Create the queues and the subscriptions **before** you publish the first event. And never read "200 OK" as "somebody has got it".

### Topic plus queues

Why did we subscribe queues, and not the programs themselves? Because a program is sometimes closed, for a release or after a crash. A queue is a **letterbox** that is always there, and it keeps its letters for up to [14 days](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/quotas-messages.html). The clerk gets the tick at once, and the program reads when it can.

This pattern is called **fan-out**: one topic, and behind it **one queue for each listener**. SNS spreads the news, and SQS keeps it until the work is done.

**The shop now** publishes `OrderPlaced` to one topic, with one queue for each team. **Still open:** the loyalty team has missed the old orders. We'll come back to that in chapter 12.

### Check your understanding

**Check yourself 5.** The email team and the marketing team share **one** queue behind the topic, to save money. Both programs read from it. What happens to order 1002?

**Check yourself 6.** The loyalty team wants to calculate the points of the last year, and subscribes to the topic today. What will it get?

**Check yourself 7.** The stock worker is down for two days. Where is the news about the orders in the meantime: in the delivery book of SNS, or somewhere else? ([Answers](#19-answers-to-the-check-questions))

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

| Word | What it means | In the mail room | Who knows it |
| --- | --- | --- | --- |
| **Accepted** | The service has stored it | The clerk said "thank you" | The publisher |
| **Matched** | At least one card wants it | There is a line in the book | Only the service's metrics |
| **Delivered** | A copy has reached the address | The line has a tick | Only the service's metrics |
| **Handled** | The work is done | Nobody in the mail room knows | Only the listener |

The publisher sees only the first stage. That's the price of not knowing the listeners. Chapter 15 shows how to watch the other three.

### Check your understanding

**Check yourself 8.** The shop publishes `SendWelcomeEmail` to a topic. One day, a second team subscribes, because it wants to know about new customers. What happens, and what was the real mistake?

**Check yourself 9.** A customer didn't get an email. The metrics of SNS say "delivered". Where do you look next? ([Answers](#19-answers-to-the-check-questions))

## 5. The envelope

The email team connects its worker to the new queue. An hour later, customers write in: they've been thanked for **order 0**. In experiment 3, one line said `RawMessageDelivery`. The email team left it out.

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
  "MessageId": "58006e64-4fdb-4569-a969-f69e5f13fe06"
  "Signature": "BKHCjolefMVwO..."
  "SignatureVersion": "2"
  "SigningCertURL": "https://sns.e..."
  "Timestamp": "2026-12-24T04:56:50.301Z"
  "TopicArn": "arn:aws:sns:e..."
  "Type": "Notification"
  "UnsubscribeURL": "https://sns.u..."
--- raw
{"OrderId":1001,"Total":40}
SQS message IDs equal: False
```

(Long values are shortened.)

**Explain.** The clerk doesn't put your letter into the letterbox as it is. The clerk puts it into the **mail room's own envelope**. On the envelope are the time, the topic and a signature. Your letter is inside, in the field `Message`, as a piece of text.

The function looked for `OrderId`, but at the top level there is only `Message`, `Type` and so on. By default, the JSON reader of .NET ignores unknown fields and leaves missing numbers at 0. So there was **no error**, only a thank-you for order 0.

**Apply.** Decide on purpose:

| Choose | When |
| --- | --- |
| **Raw delivery** | Your own programs read the message from a queue. This is the usual case. |
| **The envelope** | You need the topic, the publishing time or the signature, for example at a public web address |

And let the program **refuse** a message that makes no sense. In .NET, mark the property as [`required`](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/required-properties), and the JSON reader throws an error if it's missing.

### Three details for later

- **There are two message IDs.** SNS gives the news one ID, and each queue gives its copy another. The last line of the output shows that the two copies have different SQS IDs. Remember this for chapter 8.
- **Labels travel separately.** You can add **message attributes**, small labels beside the text. In the envelope, they are one more field. With raw delivery, they become attributes of the SQS message. **Documented:** with raw delivery, a message with more than [100 labels](https://docs.aws.amazon.com/sns/latest/dg/sns-large-payload-raw-message-delivery.html) is thrown away.
- **A web address must check who is knocking.** Anyone can send a request to a public address. So [check the signature](https://docs.aws.amazon.com/sns/latest/dg/sns-verify-signature-of-message.html) **and** that the topic is really yours. Otherwise, a stranger's topic could send you "real" SNS messages.

**The shop now** sends correct emails, because every queue uses raw delivery. **Still open:** every team gets every order, whether it cares or not.

### Check your understanding

**Check yourself 10.** A team turns on raw delivery for a queue that is already in use. The worker isn't changed. What happens to it?

**Check yourself 11.** A worker reads `Total` and finds 0. Name two very different reasons, and one check that tells them apart. ([Answers](#19-answers-to-the-check-questions))

## 6. Who wants what: filters

The shop has a new listener: a small team that calls every customer who spends 500 euros or more. Most orders are smaller. If this team gets a copy of everything, it pays for thousands of messages just to throw them away.

It's better to write the wish on the card: "Only if the total is 500 or more." SNS calls this a **filter policy**. The clerk checks it **before** writing the line. No match, no line.

### Experiment 5: the filter that found nothing

**Objective.** Learn where SNS looks for the value that a filter names.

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

For a third queue, C, we use the filter of queue A, but we **publish** differently. The total is also attached as a label. Orders 1004 (40 euros) and 1005 (800 euros) are sent this way:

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

**Predict.** What will be in queue A, what in B, and what in C?

**Observe.**

```text
queue A, filter as it is:         nothing
queue B, scope is MessageBody:    1002, 1003
queue C, total sent as a label:   1005
```

**Explain.** Queue A got **nothing**, not even the order for 800 euros. The filter is correct, and so are the orders. But they never met.

By default, the clerk **doesn't open the letter**. The clerk reads only the labels on the outside, the message attributes. Our letters had no label called `Total`, so no line was written. There's no error, because "nobody wanted it" is a normal result.

Queue B told the clerk to open the letter: `FilterPolicyScope = MessageBody`. And for queue C, the shop wrote the total on the outside. That works only as long as **every** publisher does so.

| | Look at the labels (default) | Look into the message |
| --- | --- | --- |
| [Scope](https://docs.aws.amazon.com/sns/latest/dg/sns-message-filtering-scope.html) | `MessageAttributes` | `MessageBody` |
| Fields inside fields | No | Yes |
| [Cost](https://aws.amazon.com/sns/pricing/) | Free | A small price for the data that is read |

**Apply.** After you create a filter, publish one event that **should** match and check that it arrives. A wrong filter looks exactly like a quiet day.

### How several wishes combine

One filter can name several fields, and each field can have several values:

```json
{ "Country": ["DE", "AT"], "Total": [ { "numeric": [">=", 500] } ] }
```

Values in one list are joined by **or**, and different fields are joined by **and**. So this means: Germany **or** Austria, **and** 500 or more.

### Filters have limits

**Documented:**

- A changed filter needs [up to 15 minutes](https://docs.aws.amazon.com/sns/latest/dg/sns-subscription-filter-policies.html) until it works everywhere. So it's no switch for emergencies.
- A policy can have [five fields](https://docs.aws.amazon.com/sns/latest/dg/subscription-filter-policy-constraints.html) at most, and by default a topic can have 200 filter policies.

**The shop now** tells each team only what it wants to know. **Still open:** we've always assumed that the clerk finds an open door.

### Check your understanding

**Check yourself 12.** A filter with the scope `MessageBody` asks for `"total"` with a small t. The message contains `"Total"`. What arrives?

**Check yourself 13.** You make a mistake in a filter at 10:00, and 40 orders are filtered out. At 10:30 you correct it. Do the 40 orders arrive now? ([Answers](#19-answers-to-the-check-questions))

## 7. When a copy can't be delivered

It's Tuesday night. Somebody has "tidied up" the permissions of the stock queue, and the clerk isn't allowed in any more. The line in the book is open. What now? The answer decides whether you **lose** events, so this chapter is the most important one in the first half.

### Two kinds of failure

Our own clerk knew only one kind of closed door. SNS separates two:

| What the clerk finds | Examples | What happens to the line |
| --- | --- | --- |
| **Nobody opens** | The address is overloaded or has an error of its own | It stays open. SNS tries again, with growing pauses. |
| **The door is locked, or the house is gone** | A missing permission, a deleted queue or function | **It's crossed out at once.** There is no second try. |

The second row surprises people. **Documented:** SNS [doesn't retry client-side errors](https://docs.aws.amazon.com/sns/latest/dg/sns-dead-letter-queues.html), such as a deleted address or a changed policy, because another try would end in the same way.

So a wrong permission doesn't delay your events. It **loses** them, one after the other, from the first second. The publisher still gets its "200 OK", because that was the answer to writing in the book.

### How long does a line stay open?

For "nobody opens", the patience depends on the address. **Documented:** AWS publishes [the exact plan](https://docs.aws.amazon.com/sns/latest/dg/sns-message-delivery-retries.html).

| Address | Tries again | For how long |
| --- | --- | --- |
| SQS, Lambda, Firehose | 100,015 times | 23 days |
| Email, text message, phone app | 50 times | More than 6 hours |
| A web address, normal setting | 3 times, 20 seconds apart | **1 minute** |
| A web address, longest setting | You choose | 1 hour at most |

Now use the table. A partner's web service listens to our topic directly, over HTTPS. A release goes wrong, and the service is down for half an hour. With normal settings, each line stays open for one minute. So nearly everything that happens in those 30 minutes is lost. Even the longest setting covers only an hour.

A queue is different for two reasons. SNS tries for 23 days, and more importantly, a queue is almost never down. The program behind it can be closed for days.

**Recommendation:** for events that matter, put a **queue** between the topic and the program. Use a web address directly only if losing some news is acceptable, or if the receiver is outside your company and you have no choice.

### A box for what couldn't be delivered

Without instructions, a crossed-out line is the end. With one setting, you can name a box for these copies: a **dead-letter queue** (DLQ) for the **subscription**. It's a normal SQS queue in the [same account and Region](https://docs.aws.amazon.com/sns/latest/dg/sns-dead-letter-queues.html). (A **Region** is one of the places where AWS runs its data centres, such as Ireland.)

Now there are two such boxes in the system, and people often confuse them:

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

### The key to the door

How does the queue know that it may let the clerk in? A queue has its own list of who may do what, the **queue policy**. This is the [entry that SNS needs](https://docs.aws.amazon.com/sns/latest/dg/subscribe-sqs-queue-to-sns-topic.html):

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

The condition matters. The service SNS works for every AWS customer. Without the condition, somebody else's topic could write into your queue, too. The box for undelivered copies needs the same entry, or the copy is lost after all.

**There can be a second lock.** If a queue is encrypted with a key from AWS KMS, the Key Management Service, the clerk also needs that key. **Documented:** the key's own policy must let SNS use [`GenerateDataKey` and `Decrypt`](https://docs.aws.amazon.com/sns/latest/dg/sns-enable-encryption-for-topic-sqs-queue-subscriptions.html). So it has to be a key that you manage yourself, because the policy of the key that AWS provides for SQS [can't be changed](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-key-management.html). The box for undelivered copies needs the same. So does EventBridge: the bus with rules [under its own name](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-troubleshooting.html), and the new bus through its [role](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-target-sqs.html). This is easy to miss: the queue policy looks perfect, and nothing arrives.

**The shop now** has a box with an alarm behind every subscription. (Our simulator neither retries nor checks permissions, so this chapter rests on the documentation.) **Still open:** a clerk who tries again will sometimes deliver twice.

### Check your understanding

**Check yourself 14.** A Lambda function is subscribed directly to the topic. It starts, and then fails with an error in your code. Will SNS try again for 23 days?

**Check yourself 15.** On Friday at 18:00, somebody deletes a permission. On Monday at 9:00, it's restored. The subscription has no DLQ. What happened to the weekend's events? And if there had been a DLQ?

**Check yourself 16.** The DLQ of the queue is full of messages, and the DLQ of the subscription is empty. Which team has to act, and where do they look? ([Answers](#19-answers-to-the-check-questions))

## 8. Twice, and in the wrong order

Failures now go into a box. But experiment 2 left us with an uncomfortable promise: "maybe twice". With several listeners, repeats become more interesting than in the SQS guide.

### Experiment 6: the answer that got lost

**Objective.** See what a single repeated publish causes.

The power can also fail on the shop's side of the counter. The shop publishes order 1001, and SNS writes its lines. Then the network breaks **before the "thank you" arrives**. The shop can't know whether the letter was accepted, so it does the only sensible thing and tries again. This time, the shop has put a key of its own into the letter:

```csharp
var letter = """
    { "EventId": "order-1001-placed", "OrderId": 1001, "Total": 40 }
    """;
for (var attempt = 1; attempt <= 2; attempt++)    // the first answer got lost
{
    var answer = await sns.PublishAsync(topicArn, letter);
    Console.WriteLine($"attempt {attempt}: SNS gives ID {answer.MessageId[..4]}");
}
```

Three queues listen: email, stock and payment.

**Predict.** How many deliveries are there for this one order? And could a listener recognise the repeat by the ID that SNS gives?

**Observe.**

```text
attempt 1: SNS gives ID 0522
attempt 2: SNS gives ID 4578
email queue:   order-1001-placed, order-1001-placed
stock queue:   order-1001-placed, order-1001-placed
payment queue: order-1001-placed, order-1001-placed
one order, 6 deliveries
```

**Explain.** For the clerk, these were **two letters**. Each got its own ID and its own three lines in the book. Two letters times three cards is six deliveries. A small problem at the counter has become three problems behind it.

The ID from SNS doesn't help, because it numbers **letters**, not orders. But our own `EventId`, which the shop wrote **into** the letter, is the same in all six.

**Apply.** Put a stable key of your own into every event. Create it once, when the thing happens, and not when you publish.

### Experiment 7: one list for everybody

**Objective.** Find out where the "already handled" list belongs.

Each listener must now skip what it already knows. The usual tool is a table with a unique key. Whoever manages to insert the key does the work:

```csharp
public class Handled(SqliteConnection db)
{
    public bool IsNew(string key)
    {
        using var command = db.CreateCommand();
        command.CommandText = "INSERT OR IGNORE INTO Handled (Id) VALUES ($id)";
        command.Parameters.AddWithValue("$id", key);
        return command.ExecuteNonQuery() == 1;        // 0 means: already there
    }
}
```

The email and the stock program use the same database, so somebody lets them share the table. Then the event arrives, twice for each of them.

**Predict.** With the plain `EventId` as the key, what does each program do?

**Observe.** The first part uses the `EventId` alone. The second puts the name of the listener in front of it.

```text
[key: EventId]
  email: does its work
  stock: already handled, does nothing
  email: already handled, does nothing
  stock: already handled, does nothing
[key: listener and EventId]
  email: does its work
  stock: does its work
  email: already handled, does nothing
  stock: already handled, does nothing
```

**Explain.** In the first part, the email program came first and wrote down the event. Then the stock program looked at the list, found the key, and believed that **its own** work was done. The ring was never reserved, and nothing failed.

"Handled" isn't a property of the event. It's a property of **one line in the book**: this event, for this listener. So the key must name both, as in the second part.

**Apply.** Give each listener its own list, or its own name in the key. And save the key **in the same transaction** as the work. If the program crashes between the two, it would otherwise skip work that it never did. The [SQS guide](sqs.md) shows this step in detail.

Two cases need more thought:

- **Two workers hold the same event at the same moment.** Both try to insert the key. The second has to wait until the first has finished. If the first was successful, the key is there, and the second only deletes its message. If the first failed, its key is gone again, and the second does the work.
- **The work is an email or a payment.** It can't join your transaction. A good payment provider accepts your key, and answers a repeat with the first result. For an email, decide which mistake is better: rarely two, or rarely none.

### Where repeats come from

| Where | What happens |
| --- | --- |
| The publisher | It publishes again after a lost answer |
| The mail room | **Documented:** SNS can deliver [occasional duplicates](https://aws.amazon.com/sns/faqs/). It's the power cut before the tick. |
| The queue | A worker takes too long, or crashes before it deletes the message |
| You | A replay (chapter 12), or messages moved back from a dead-letter queue |

No setting removes all four. So **every listener must be able to handle the same event twice.** Such a listener is called **idempotent**: doing the work twice has the same result as doing it once.

### The parcel that goes backwards

Repeats have a cousin. Each line in the book has its own fate, and one that needs a second walk arrives later than a newer one. So a listener can hear *placed*, *shipped*, *packed*, in this order. The page "Where is my order?" must cope with that:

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

We ran both versions with the three events:

```text
arrived: placed,   version 1   simple page: placed    careful page: placed
arrived: shipped,  version 3   simple page: shipped   careful page: shipped
arrived: packed,   version 2   simple page: packed    careful page: shipped
```

The simple page believes the last event that it **heard**. So the parcel goes from "shipped" back to "packed", and it stays there. The careful page believes the last event that **happened**.

The version is a number that the **owner of the data** counts up, once for each change of that order. The time isn't good enough. Two changes can have the same millisecond, and two servers never have exactly the same clock.

Our event has grown. It now carries everything that a listener needs to be safe:

```json
{ "EventId": "order-1001-placed", "OrderId": 1001, "Version": 1, "Total": 40 }
```

### When you need a real order

If the steps must be handled one after the other, there are **FIFO topics** ("first in, first out"), used together with FIFO queues. **Documented:**

- The order holds within one **message group**, for example one order number.
- A repeated publish with the same **deduplication ID** isn't delivered again, for [five minutes](https://docs.aws.amazon.com/sns/latest/dg/fifo-message-dedup.html).
- A FIFO topic can have [100 subscriptions](https://aws.amazon.com/sns/faqs/). Normal queues can listen, too, but they [lose the order](https://docs.aws.amazon.com/sns/latest/dg/fifo-topic-message-ordering.html).

**Recommendation:** first try the version number. It costs one field and one comparison, and it works with every service. Use FIFO only if each step really needs the one before it.

**The shop now** publishes events with a key and a version, and repeats do no harm. **Still open:** it has one topic for each kind of news, and their number is growing.

### Check your understanding

**Check yourself 17.** A developer creates the `EventId` with `Guid.NewGuid()` inside the publishing function. The function is called again after a lost answer. What does the listener see?

**Check yourself 18.** We use a FIFO topic, and the shop repeats a publish after ten minutes. Is the listener protected?

**Check yourself 19.** The version check works because each event carries the whole status. Suppose the events said "add one ring" and "remove one ring". Would it still help? ([Answers](#19-answers-to-the-check-questions))

## 9. Meet Amazon EventBridge

### Too many counters

After a year, the company has 30 topics: `order-placed`, `order-cancelled`, `payment-failed`, `customer-moved`. The fraud team must subscribe to nine of them. The shop publishes some events, a payment provider sends others, and AWS itself has news, too, such as "a file has arrived in storage".

It would be easier to have **one** counter for all letters. But then the clerk needs a way to tell them apart, and a better rule book. That's **Amazon EventBridge**.

| | SNS | EventBridge |
| --- | --- | --- |
| Counters | One **topic** for each kind of letter | One **bus** for many kinds |
| The letter | Any text | A standard form in JSON |
| Who gets it | Everyone with a card, less the filters | Whoever has a **rule** that matches |
| Who writes to it | Your programs, some AWS services | Your programs, most AWS services, other companies |
| Addresses | Queues, functions, the web, people | Queues, functions, the web and many AWS services, but no people |

First, a word about names. In September 2026, AWS [introduced a new event bus](https://aws.amazon.com/about-aws/whats-new/2026/09/eventbridge-relaunches-custom-event-buses/) and gave the existing one the name **Custom Event Bus - Classic**. Chapters 9 to 12 are about the bus with **rules**. It has been in use for years. The new bus gets chapter 13, and nearly everything you learn here is needed there, too.

### The standard form

Every letter at this counter is a form with the same fields at the top:

| Field | Meaning | Example |
| --- | --- | --- |
| `source` | Who says it | `shop.orders` |
| `detail-type` | What has happened | `OrderPlaced` |
| `detail` | The facts, in your own shape | `{ "OrderId": 1001 }` |
| `id`, `time`, `account`, `region` | Filled in by EventBridge | `eu-west-1` |

The shop moves its `OrderPlaced` event from the topic to the bus. This is how it fills in the form. (We leave out the `EventId` and the version here, to keep the output short.)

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

### Experiment 8: three events, two rules

**Objective.** See how rules choose, and what the publisher learns about an event that nobody chooses.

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
  "id": "86f9321b...",
  "time": "2026-12-24T04:56:50Z",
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

**Order 1002 went to two places.** Every rule that matches gets its own line in the book. The rules don't know each other, and there is no "first rule wins".

**The third event is gone.** No rule matched, so there was no line. And the answer was the same as before: zero failed entries. "Failed" only means "I couldn't accept it". It doesn't mean "nobody wanted it".

(The simulator leaves out one field, `account`. The real service adds it.)

**Apply.** Test a rule together with a real event. And give your bus one extra rule that writes all events to a log for a few days. It makes the unwanted ones visible.

### When delivery fails here

The book works as in chapter 7, but the numbers differ. **Documented:**

- EventBridge tries again for [24 hours and up to 185 times](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rule-retry-policy.html). You can shorten both.
- If a permission is missing or the target is gone, there is [no second try](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rule-dlq.html).
- Each **target** can have its own dead-letter queue. Without one, the event is dropped. A message in that queue says why, in its attributes.
- In rare cases, a rule or a target runs [more than once](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-troubleshooting.html) for one event. So chapter 8 still applies.

A rule can have five targets. **Recommendation:** use one target for each rule, as [AWS advises](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rules-best-practices.html). Then each listener can change or delete its own rule without touching anyone else's.

**The shop now** has one bus for all its news, and each team owns its rule. **Still open:** a rule is only as good as its pattern, and a wrong pattern makes no noise.

### Check your understanding

**Check yourself 20.** The shop makes a typing mistake and publishes to a bus called `shpo`. Think of the book: what does the shop hear, and what happens to the event?

**Check yourself 21.** A rule for emails and a rule for large orders both match order 1002. The target of the second one is broken for an hour. Does that delay the email? ([Answers](#19-answers-to-the-check-questions))

## 10. Patterns in depth

The gift team wants all orders **without** a ring, to send them an advertisement for rings. Its pattern looks right, and it's wrong: customers who have just bought a ring get the advertisement.

AWS has published the library that does the matching. It's called [Event Ruler](https://github.com/aws/event-ruler). So we don't have to trust a simulator here: this experiment runs matching code from AWS itself.

### Experiment 9: eight patterns, one event

**Objective.** Find the rules behind patterns that look right and aren't.

This is the event. Look at the types, the capital letters and the two items in the list:

```json
{
  "source": "shop.orders",
  "detail": {
    "Total": 800,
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
B  {"Status": ["paid"]}
C  {"Country": ["DE"]}
D  {"Region": [ {"anything-but": "EU"} ]}
E  {"Customer": [ {"exists": true} ]}
F  {"Items": {"Product": [ {"anything-but": "ring"} ]}}
G  {"Items": {"Product": ["ring"], "Quantity": [5]}}
H  {"Region": [ {"exists": false} ]}
```

**Predict.** Write "match" or "no match" next to each letter before you go on. Take your time with D, E and F.

**Observe.**

```text
no match  A  {"Total": ["800"]}
no match  B  {"Status": ["paid"]}
no match  C  {"Country": ["DE"]}
no match  D  {"Region": [ {"anything-but": "EU"} ]}
no match  E  {"Customer": [ {"exists": true} ]}
match     F  {"Items": {"Product": [ {"anything-but": "ring"} ]}}
no match  G  {"Items": {"Product": ["ring"], "Quantity": [5]}}
match     H  {"Region": [ {"exists": false} ]}
```

**Explain.** The clerk doesn't think about what you mean. The clerk takes each field in the pattern, looks for a **value** in the same place in the event, and compares the two:

1. **Types and capital letters count (A, B).** `800` isn't `"800"`, and `PAID` isn't `paid`.
2. **The place counts (C).** `Country` is inside `Customer`, so the pattern needs the same two levels.
3. **"Anything but" needs a value to compare (D).** The event has no `Region`, so there is nothing that could be "anything but EU".
4. **"Exists" asks about values, not about boxes (E).** `Customer` holds other fields. It isn't a value itself. **Documented:** comparisons work [only at the lowest level](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-create-pattern-operators.html), with few exceptions.
5. **In a list, one hit is enough (F).** The order contains a ring, but it also contains a chain, and the chain is "anything but a ring". So the pattern means "contains something other than a ring", **not** "contains no ring". This was the mistake of the gift team.
6. **Fields of one item belong together (G).** There is a ring, and there is a quantity of 5, but not in the same item.

H is the partner of D. It's the way to ask for a missing field.

**Apply.** Keep one real event for each rule in your repository, together with the answer you expect, and check it in an automated test. EventBridge has a call for this, [`TestEventPattern`](https://docs.aws.amazon.com/eventbridge/latest/APIReference/API_TestEventPattern.html).

### This or that, across fields

Different fields are joined by **and**, as in SNS. If you need **or** across fields, there is `$or`:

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

**The shop now** has rules that are tested with real events. **Still open:** the best rule can't match a letter that was never accepted.

### Check your understanding

**Check yourself 22.** Help the gift team. Which pattern finds orders that contain **no** ring? If there is none, what would you change instead?

**Check yourself 23.** An event has the total as text: `"Total": "800"`. The rule asks for `numeric` and 500 or more. Does it match, and on whose side is the mistake? ([Answers](#19-answers-to-the-check-questions))

## 11. Publishing safely

So far, we looked at the listeners. Now we go back to the counter, where the shop hands in its letters. Two things go wrong here, and the first one doesn't even cause an exception.

### Experiment 10: three letters, one torn

**Objective.** See what the shop learns when a part of its request is bad.

`PutEvents` accepts up to [ten events](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-putevents.html) at once. The JSON of the second one is broken, because of the quotation marks around the name:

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

**Explain.** The clerk looks at each letter on its own. Two were fine and got their lines in the book. The torn one was pushed back over the counter, with a note. The program got a successful answer, because the **request** as a whole was understood.

A program that only waits for exceptions would log "3 events published". Order 1002 is lost, and nobody knows.

**Apply.** After every `PutEvents`, look at `FailedEntryCount`. The answers have the same order as your entries, so you can find the failed ones. Don't send the good ones again, or they arrive twice. And not every failure deserves a second try. **Documented:** AWS names [two that do](https://docs.aws.amazon.com/eventbridge/latest/APIReference/API_PutEventsResultEntry.html), `InternalFailure` and `ThrottlingException`. A torn letter stays torn, however often you bring it. (`PublishBatch` of SNS has failed entries, too.)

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

This code still **can't** see a wrong bus name, or an event that no rule wants. For both, the real service reports success. And a program that must decide whether to try again needs the error code itself, not only a message.

### Save and announce

The second danger lies one step earlier. The shop saves the order in its database, and **then** it publishes the event. If the power fails between the two steps, the order is saved, but the news is **never sent**. Nobody ships the ring.

If you swap the steps, you announce orders that were never saved. It's the clerk's problem from experiment 2: two steps, and a gap between them. The solution is also the clerk's: **a book.** Save the event in a table, in the **same transaction** as the order. Now either both exist, or neither. A second program reads the open lines, publishes them, and ticks off what the bus has accepted. This table is called an **outbox**.

```mermaid
sequenceDiagram
    participant S as Shop
    participant D as Database
    participant O as Outbox sender
    participant B as Event bus
    Note over S,D: one transaction
    S->>D: save order 1001
    S->>D: save its event, still open
    O->>D: read open events
    O->>B: PutEvents
    B-->>O: a result for each entry
    O->>D: tick what was accepted
```

*The gap has moved to the place before the tick. A crash there causes a repeat, not a loss.*

The repeat is fine, because our listeners recognise the `EventId`. But the sender must read **each result**. If it ticks every line after a "200", it loses the torn letter of experiment 10. Without any answer, or after an error that deserves a second try, the line stays open. After any other error, mark it as failed and set an alarm. Open it again when the cause is repaired. The [SQS guide](sqs.md) looks at this pattern from the side of a queue.

<!-- pending cross-reference: transactional outbox, System Design -->

**The shop now** keeps every event until the bus reports that it has accepted it. (A wrong bus name still looks like a success.) **Still open:** the loyalty team is still waiting for the orders that it missed in chapter 3.

### Check your understanding

**Check yourself 24.** With an outbox, where should the `EventId` be created: in the shop's transaction, or in the sender when it publishes?

**Check yourself 25.** The outbox sender is down for an hour. What do customers notice, and which number should trigger an alarm? ([Answers](#19-answers-to-the-check-questions))

## 12. Going back: archive and replay

In experiment 3, the loyalty team came late and missed the first orders. The delivery book can't help. It has lines only for the cards that were there.

EventBridge can put a **filing cabinet** next to the counter. It's called an **archive**. It stores a copy of every letter, or only those that match a pattern, whether anyone has a card or not:

```csharp
var archive = await events.CreateArchiveAsync(new CreateArchiveRequest
{
    ArchiveName = archiveName,
    EventSourceArn = busArn,
    RetentionDays = 30
});
```

Later, you can start a **replay**. The clerk takes the letters of a chosen time out of the cabinet and puts them **on the counter again**:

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

### Experiment 11: the loyalty team catches up

**Objective.** Find out who is affected when old events come back for one team.

Two orders are placed while only the email team listens. Then the loyalty team adds its rule, and we start the replay above.

**Predict.** What does the loyalty queue contain after the replay? And the email queue?

**Observe.**

```text
before the replay, email queue:   1001, 1002
loyalty joins, loyalty queue:     nothing
after the replay, loyalty queue:  1001 (replay), 1002 (replay)
after the replay, email queue:    1001 (replay), 1002 (replay)
```

**Explain.** The loyalty team got what it wanted. But look at the last line. The clerk doesn't know **why** the old letters are back on the counter. They are treated like new ones: one line for **every** card that matches. So the email team gets both orders a second time, and the customers get a second confirmation for a ring that they bought last month.

**Documented:** you can [name the rules](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-replay-archived-event.html) that should receive a replay. In our simulator, this choice has no effect, so we didn't test it. Use it anyway, every time. It's the difference between "one team catches up" and "everybody does everything again".

**Apply.** Before a replay, answer three questions:

1. **Who** should get the events? Name the rules.
2. Can the listener handle a **repeat**? Then an event that it already knows does no harm.
3. Does the work still make sense **today**? Points for an old order do. An email that says "your parcel arrives tomorrow" doesn't.

A replayed event has an extra field, `replay-name`. A rule can use it to leave out all replays: `"replay-name": [ { "exists": false } ]`.

### Small print

**Documented,** all on [the page about archives](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-archive.html):

- An event needs some time until it's in the archive. AWS advises waiting ten minutes before you replay.
- A replay doesn't keep the exact order. It works through the events minute by minute. The version number of chapter 8 protects you here, too.
- The archive keeps events **forever**, unless you choose a number of days. Events often contain names and addresses, so choose one, and ask whoever is responsible for data protection.

SNS has [something similar](https://docs.aws.amazon.com/sns/latest/dg/message-archiving-and-replay-topic-owner.html), but only for FIFO topics.

**The shop now** can bring back the past. **Still open:** it's a dangerous tool, because all teams share one counter.

### Check your understanding

**Check yourself 26.** A bug in the stock program has ignored all orders since Monday. The bug is fixed now, and the events are in the archive. Is a replay a good idea?

**Check yourself 27.** The email program remembers every `EventId` for 30 days. Somebody replays last week to all rules. Do the customers get a second email?

**Check yourself 28.** The archive was created today. Can the loyalty team get last month's orders from it? ([Answers](#19-answers-to-the-check-questions))

## 13. The new event bus

We have built a good mail room by now, with a book, a box for failures and a filing cabinet. But we had to add the cabinet ourselves. And a replay goes over the common counter, where it can disturb everybody.

In September 2026, AWS introduced a second generation, a stream with filters, simply called **Custom Event Bus**. The one with rules is now "Classic". The new bus started in [14 Regions](https://aws.amazon.com/about-aws/whats-new/2026/09/eventbridge-relaunches-custom-event-buses/), so check the list first.

**Please note:** the simulator that we use doesn't support this bus, and we don't use a real account. So this chapter has **no experiment**. Everything here comes from the documentation. The code compiles with the AWS library, but we never ran it.

### The clerk stops walking by the book

In the old mail room, the clerk writes a line for each card, and the letter itself is forgotten when all lines are ticked. In the new one, the clerk **files every letter in the cabinet first**. The cabinet isn't an extra. It's the counter itself.

There are no lines any more. Instead, each card has a **bookmark**: "I have read up to here."

![The bus keeps every event, and each subscriber has its own place in it](images/eventbridge-new-bus.svg)

*Each subscriber moves at its own pace. A new one can start in the past, and nobody else notices.*

Ask the questions that we asked before, and the bookmark answers them:

| Question | Bus with rules | New bus |
| --- | --- | --- |
| A new team needs the last three days | A replay from an archive, if there is one | It puts its bookmark [three days back](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-replay.html) |
| Who else notices? | All rules, unless you choose | Nobody |
| A listener must stop for an hour | Its events pile up elsewhere or are lost | Pause it, then continue where it stopped |
| How long are events kept? | Only in an archive | 1 day by default, up to [365](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-create.html) |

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

**Documented:** if the same key arrives twice within [five minutes](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-ordering.html), the bus keeps only the first. The answer to the second is still a success, with the code `DEDUPLICATED`. That solves the first row in the table of chapter 8, but only for five minutes, and only that row. **Listeners must still handle repeats.**

### Subscribing

One **subscriber** replaces a rule and its target:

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

**1. The patience is much shorter.** The old bus tries for 24 hours. The new one tries [five times or for five minutes](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-retry.html), whichever ends first. It does so even for a locked door, which the old bus never tries again. After that, a note goes into the box for failures, or the event is dropped for this subscriber. That's why the code above asks for 185 tries and 86,400 seconds, the maximum.

**2. The box doesn't contain the letter.** The old dead-letter queue holds the event itself. The new one holds only a **note**: which event, which subscriber, which error. The event is still in the cabinet, and you fetch it from there. So the note is worthless when the cabinet has already been emptied. With a retention of one day, a failure on Friday evening can't be repaired on Monday. **Recommendation:** keep events for at least a week.

**3. "FIFO" means something else.** The new bus can keep the order within an **event group**. But in SQS, a failed message blocks only its own group. Here, there is one bookmark, so a failed call [holds up all groups](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-retry.html) of that subscriber, until it succeeds or is given up. One bad order can stop everybody's orders.

If you move an existing rule, your patterns still work, [except for `wildcard`](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-migrate.html).

### The same idea, three names

| The idea | SNS | EventBridge with rules | New event bus |
| --- | --- | --- | --- |
| The counter | Topic | Event bus | Event bus |
| The card | Subscription | Rule with a target | Subscriber |
| The wish | Filter policy | Event pattern | Filter |
| Bringing a letter | `Publish` | `PutEvents` | `PutEvents` |
| The failure box | Its dead-letter queue | Its dead-letter queue | On-failure destination |

### Which one should I take?

**Recommendation:**

- **For something new,** begin with the new bus if it's in your Region and your tools support it. Built-in history and separate bookmarks remove whole groups of problems.
- **For something that runs well,** there is no hurry. AWS says that [both remain available](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus.html).
- **For news from AWS itself,** the bus with rules is still involved. The new bus takes in such events through an **event source**, and behind the scenes, AWS creates [a rule on the old kind of bus](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-event-sources.html).
- **In an interview,** know both, and say which one you mean.

**The shop now** has a choice between two buses, and knows what each one remembers. **Still open:** nothing of this has been set up properly yet. We've called functions by hand.

### Check your understanding

**Check yourself 29.** Two subscribers read the same new bus. One is ten minutes behind, because its target is slow. Does the other one get its events later?

**Check yourself 30.** A team moves to the new bus with default settings. Its target is down for 20 minutes. What happens to the events, and can they be saved?

**Check yourself 31.** You start a subscriber three days in the past for the loyalty team. Can this send old emails to customers, as in experiment 11? ([Answers](#19-answers-to-the-check-questions))

## 14. Building it, and the helpers around it

### The infrastructure as code

So far, we hung up every card by hand. The locked door of chapter 7 is a typical result: somebody forgets a permission, and nothing complains. So the shop now writes its mail room down as code, with the AWS CDK, a library that turns code into AWS resources, here in TypeScript. First the topic for large orders, with the filter of chapter 6 and the box of chapter 7:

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

A rule can call a Lambda function directly. Know who is responsible for what: EventBridge and SNS only hand the event over. Lambda **accepts** it into a waiting line of its own and says "thank you" at once. In the delivery book, that's a tick.

If your code then fails, that's Lambda's business. By default, it [tries twice more](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html), and then the event is gone, unless the **function** has its own destination for failures. So you'd need a second box, in a second place. A queue in front of the function is often easier to understand, because all waiting and all failures are in one place.

### Three relatives

The name EventBridge covers more than the bus. Three helpers solve problems for which people often write programs:

| Helper | What it does | Example |
| --- | --- | --- |
| **Scheduler** | Calls something at a certain time, once or again and again | "Remind the customer in 24 hours if the order isn't paid" |
| **Pipes** | Connects **one** source with **one** target, with a filter in between | From a queue to a workflow, without your own worker |
| **API destinations** | Calls a web address, with a login and a speed limit | Sends events to a partner |

API destinations have one trap. **Documented:** the partner must answer within [five seconds](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-api-destinations.html). If the partner is slower, the call counts as failed and is repeated, although the partner may have done the work.

**The shop now** can rebuild its whole mail room from code. **Still open:** nobody is watching it.

### Check your understanding

**Check yourself 32.** A rule calls a Lambda function directly, and the target has a dead-letter queue. The code of the function throws an error for order 1002, every time. Is the event in that dead-letter queue?

**Check yourself 33.** "Remind the customer after 24 hours if the order isn't paid." Why is this a job for the Scheduler, and not for a rule on `OrderPlaced`? ([Answers](#19-answers-to-the-check-questions))

## 15. Running it

### What to watch

With a queue, one number tells you nearly everything: the age of the oldest message. We can't look into the delivery book, so here we compare the four stages of chapter 4, with the metrics of [SNS](https://docs.aws.amazon.com/sns/latest/dg/sns-monitoring-using-cloudwatch.html) and [EventBridge](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-monitoring.html):

| Stage | SNS | EventBridge, with rules |
| --- | --- | --- |
| Accepted | `NumberOfMessagesPublished` | `PutEventsFailedEntriesCount` should be 0 |
| Matched | Only the opposite: `NumberOfNotificationsFilteredOut` | `MatchedEvents`, `TriggeredRules` |
| Delivered | `NumberOfNotificationsDelivered` | `Invocations`, less `FailedInvocations` |
| Given up | `NumberOfNotificationsFailed` | `FailedInvocations`, `InvocationsSentToDlq` |
| Handled | The age and the DLQ of each queue | The age and the DLQ of each queue |

**Recommendation:** start with these four alarms.

1. **Something is in a dead-letter queue** of a subscription or target. One message is enough.
2. **The box itself can't be reached:** `NumberOfNotificationsFailedToRedriveToDlq` in SNS, `InvocationsFailedToBeSentToDlq` in EventBridge. These events are lost.
3. **It has become too quiet.** If the shop usually has 200 orders an hour, and the rule matches none, something is wrong. No error will tell you, so only this alarm can find a wrong filter, a wrong bus name or a publisher that has stopped.
4. **The age of the oldest message** in every queue behind it.

### Following one order

An order now passes through a shop, a bus, three queues and three programs. So put a **correlation ID** into every event, copy it into every event that follows from it, and write it into every log line. When a customer calls, you search for one value and see the whole story.

### Bringing back lost events

The alarm rings, and a listener has missed 300 orders. An interviewer will ask what you do next. **Recommendation:**

1. **Repair the cause first,** and test it with one event.
2. **Find out what is missing.** If the subscription had a dead-letter queue, the copies are in it, for [14 days at most](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/quotas-messages.html). An archive (chapter 12) or the new bus (chapter 13) may have them, too. If not, compare the orders in the shop's database with the ones that the listener has handled.
3. **Send them only to the queue of this listener.** If you publish them again, every other listener hears them, too. The message must look as usual, with or without the envelope of chapter 5.
4. **Keep the old `EventId`.** Then an event that did arrive the first time does no harm. An ID like `order-1001-placed` can be built again from the order. A random one can't, unless it was saved.
5. **Go slowly,** so that new orders aren't held up. Compare again at the end.

SQS can move messages out of a dead-letter queue by itself, but **documented:** [not from one that SNS has filled](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/APIReference/API_StartMessageMoveTask.html). So keep a small program ready, and try it before you need it.

### Who may do what

There are two doors, and each has its own lock:

- **Who may publish?** The shop's **role**, its identity in AWS, needs `sns:Publish` or `events:PutEvents`, for this topic or bus only. Whoever can publish `OrderPlaced` can make your company ship jewellery. If the topic is encrypted with your own key, the shop [needs that key, too](https://docs.aws.amazon.com/sns/latest/dg/sns-key-management.html).
- **Who may deliver?** The queue must let the mail room in, and only for this topic or rule. The new bus uses a role for this instead of a queue policy.

If another account should use your bus, its owner needs a permission in the policy of the bus. And think about what's inside: **everybody who may listen can read the whole event.** A filter saves money. It isn't protection for secret data.

### What it costs

An example: 10 million orders a month, three listeners behind queues, 2 KB for each event. These are list prices from December 2026 for [SNS](https://aws.amazon.com/sns/pricing/) and [EventBridge](https://aws.amazon.com/eventbridge/pricing/) in Virginia, without the free amounts and without the queues:

| | How you pay | Price |
| --- | --- | --- |
| **SNS,** normal topic | $0.50 for a million publishes. Copies to queues are free. | $5 |
| **EventBridge,** with rules | $1.00 for a million events. Rules and targets in your account are free. | $10 |
| **EventBridge,** new bus | $0.18 for each GB in, $0.05 for each GB out to a listener | $6.60 |

The three are close. But look at **how** each one counts. **Prices change,** so check them. SNS and the old bus count events, and each 64 KB counts as one. The new bus weighs them. With 64 KB for each event instead of 2 KB, the first two cost the same as before, and the new bus costs about **32 times** as much. So keep events small.

### Limits worth knowing

**Documented** for [SNS](https://docs.aws.amazon.com/general/latest/gr/sns.html) and [EventBridge](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-quota.html). Many can be raised:

| | SNS, normal topic | EventBridge, with rules | New bus |
| --- | --- | --- | --- |
| Size of one event | 256 KB, up to 1 MB if you ask | Just under 1 MB for the whole request | 1 MB for the whole request |
| Events in one request | 10 | 10 | 100 |
| Listeners | 12.5 million for each topic | 300 rules on a bus in most Regions | 10,000 on a bus |
| Speed | 300 to 30,000 a second, depending on the Region | Depends strongly on the Region | 500,000 a second on a bus |

Look up the speed for **your** Region before a big sale. If an event is too large, put the data into storage (S3) and send only its address.

### Check your understanding

**Check yourself 34.** `PutEventsFailedEntriesCount` is 0, all dead-letter queues are empty, and the emails still don't arrive. Which stages are still possible, and what do you look at first?

**Check yourself 35.** Why does the alarm for "too quiet" need more thought than an alarm for a dead-letter queue? ([Answers](#19-answers-to-the-check-questions))

## 16. Eight problems from production

Each problem follows the same path: what you see, the code, what happens, how to confirm it, and the fix with its price.

### Problem 1: one team hears nothing, and nobody notices

**What you see.** For three days, no stock has been reserved. There are no errors in the shop and none in the stock program. Its queue is empty.

**The code.** Nothing has changed in the code. Somebody "tidied up" the policy of the stock queue. (A key policy that doesn't let SNS use the encryption key looks the same from outside.)

**What happens.** This is the locked door of chapter 7. SNS crosses out every line at once and never tries again.

**How to confirm it.** `NumberOfNotificationsFailed` has risen since the change. It counts for the whole topic, but the topic's delivery logs, if you turn them on, name the queue and the error.

**The fix.** Restore the permission, with the topic as a condition. Add a dead-letter queue to the subscription, with an alarm. Then bring back the lost orders, as in chapter 15.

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

**The fix.** The publisher class from chapter 11. Read the bus name from the settings that the infrastructure code writes, and never type it by hand.

**The trade-off.** The caller must now decide what to do when publishing fails. An outbox can try again later, but a broken entry needs a person.

### Problem 4: the bill has doubled overnight

**What you see.** Millions of `OrderChanged` events, although the shop is quiet.

**The code.** A listener that saves the order and announces the change.

**What happens.** It hears itself. The rule matches `OrderChanged`, the program corrects the address and publishes `OrderChanged`, and the rule matches again:

```csharp
foreach (var message in await ReceiveAllAsync())
{
    // ... correct the spelling of the address, save the order ...
    await PublishAsync("shop.address-check");      // "OrderChanged" again
    handled++;
}
```

**Experimentally observed:** we changed **one** order and let this run for five seconds on our simulator:

```text
the rule matches every change: one change led to 119 run(s) in 5 seconds
the rule leaves out our own events: one change led to 1 run(s) in 5 seconds
```

In an earlier run, it was 57. The number says how fast our machine is. The point is that it never stops by itself.

**How to confirm it.** Take one order and count its events. If hundreds have the same content, it's a loop.

**The fix.** First, turn off the rule. That stops the loop at once. Then leave out the program's own `source` in the pattern, as in the second line of the output: `"source": [ { "anything-but": "shop.address-check" } ]`. And publish only if something has really changed. This also ends a loop of two programs, where each one hears only the other. But if each keeps undoing the other's change, only a decision helps: who owns this field?

**The trade-off.** Somebody must compare the old and the new data. A budget alarm for the account helps against the next loop.

### Problem 5: everybody gets last month's emails

**What you see.** Thousands of customers get a confirmation for an old order.

**The code.** `StartReplay` for one new team, without a list of rules.

**What happens.** The replay went to all rules, including the one for emails. This is experiment 11.

**How to confirm it.** The events in the email queue have the field `replay-name`.

**The fix.** Cancel the replay at once with `CancelReplay`. Next time, name the rules. Let the email rule leave out replayed events, and let the email program drop orders older than a day.

**The trade-off.** The email team can't use a replay any more after its own outage, unless it changes the rule for that time.

### Problem 6: a release loses events

**What you see.** After every release of the partner service, a few orders are missing.

**The code.** A subscription with a web address, and the normal retry settings.

**What happens.** The release takes three minutes. SNS tries for one, as the table in chapter 7 shows.

**How to confirm it.** The times of the missing orders fall into the release.

**The fix.** Subscribe a queue, and let the service read from it.

**The trade-off.** The service must now ask for its messages instead of being called.

### Problem 7: a new field breaks an old listener

**What you see.** The shop releases a small improvement, and the reports are wrong.

**The code.** The shop renamed `Total` to `TotalAmount`.

**What happens.** The report program finds no `Total` and calculates with 0. No error, as in experiment 4.

**How to confirm it.** Compare events from before and after the release.

**The fix.** Publish both fields until no listener needs the old one. In general: **add** fields, but never rename or remove them while somebody uses them, and never change what they mean.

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
| One listener gets nothing, others do | The queue policy, the encryption key, then the filter |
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

There is a third party that people forget: the customer. Right after the order, the email is there, but the points aren't. The parts agree after a while, and not at once. This is called **eventual consistency**. Decide what the page shows in the meantime, for example "Your points are on the way".

### Choosing the mail room

```mermaid
flowchart TD
    A["Must exactly one program do the work?"] -->|"yes"| B["A queue: SQS"]
    A -->|"no, several want the news"| C["Is it a constant flood of data that programs read again and again?"]
    C -->|"yes"| D["A stream:<br/>Kinesis or Kafka"]
    C -->|"no"| E["Many kinds of events, other accounts, or news from AWS?"]
    E -->|"no"| F["SNS, with a queue<br/>for each listener"]
    E -->|"yes"| G["EventBridge. For something new,<br/>the new bus of chapter 13"]
```

*Start with the first question. Many "events" are really tasks for one program.*

**Kinesis** and **Kafka** are **streams**: long records of events, which each program reads at its own speed.

| | Strong at | Weak at |
| --- | --- | --- |
| **SNS** | Speed, very many listeners, messages to people, a low price | No history, except in FIFO topics. One topic for each kind of event. |
| **EventBridge, with rules** | Choosing by content, AWS events, partners | Fewer listeners, no order |
| **EventBridge, new bus** | History for each listener, order, high volume | New, not in every Region, few tools yet |
| **Kinesis, Kafka** | Strict order in each part, very high volume, your own way of reading | You manage more, and the stream itself doesn't choose by content |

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
- **Never** rename or remove a field in one step, and never change its meaning.
- For a really new shape, publish a new `detail-type`, such as `OrderPlaced.v2`, **beside** the old one until nobody uses the old one.
- Write down every event, with an owner and an example. EventBridge can collect the shapes in a **schema registry**.

An interviewer will ask, **"How do you know that nobody uses the old one any more?"** For a version, search all rules for the old `detail-type`. That's only a first step, because a broad rule matches it without naming it, and another account may listen behind a rule. For a single field, the bus can't tell you at all. So you need a list of listeners with their owners, and a date on which the old version ends.

Give both versions the same `EventId`. Then a listener that hears both does the work only once. But if the service itself removes repeats, as FIFO topics and the new bus can, the **deduplication ID** must differ. Otherwise the second version is dropped as a repeat.

### Who leads the process?

An order needs payment, stock and shipping. There are two ways to connect these steps.

**Everybody dances to the music.** Payment listens to `OrderPlaced` and announces `PaymentTaken`. Shipping listens to that. Nobody leads. This is called **choreography**.

**Somebody leads.** One program, or a service such as AWS Step Functions, says, "Now take the payment. Now send the parcel. If that fails, give the money back." This is called **orchestration**. A process in several steps, where a later failure undoes the earlier steps, is a **saga**. It can be built in both ways.

<!-- pending cross-reference: saga, System Design -->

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

### From one shop to a company

Now forty teams in many AWS accounts want to use events. The first question is how many buses there should be.

| | One bus for everybody | One bus for each area, such as orders |
| --- | --- | --- |
| Finding events | Easy, all in one place | You must know whom to ask |
| One team makes a mistake | A loop or a flood uses up the limits of all | It stays in its area, if the area has its own account |
| Who runs it | A central team | The team that owns the events |
| Costs | Hard to divide | Clear |

**Recommendation:** one bus for each area, owned by the team that publishes there. A platform team gives everybody the same templates, names and alarms. Only events that others really need leave the area. They go on one public list, with an owner and an example, so that nobody has to ask around.

**Between accounts,** a rule can have [a bus in another account](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-cross-account.html) as its target. **Documented:** the policy of the receiving bus must allow it, the rule needs a role, and the sending account pays. An event can't be passed on a second time, to a third account. So the sender owns this rule and its alarm. The receiver owns the bus policy, and its own rules and queues.

**When a whole Region fails,** its bus fails with it. For the bus with rules, **documented:** a [global endpoint](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-global-endpoints.html) sends new events to a second Region. Both need a bus with the same name, and the shop must publish to the endpoint. With the alarms that AWS recommends, switching takes about six minutes. Events that were stuck in the first Region arrive when it's back, so listeners must accept late and repeated ones. The new bus doesn't support this feature.

**Recommendation:** ask first what the business loses in an hour without events. A second Region needs all its queues, workers and data, too, and somebody has to test it.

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
| At-least-once delivery, order and idempotent listeners | 2, 8 | L3 | P1 |
| SNS, EventBridge, SQS and streams compared | 9, 17 | L3 | P1 |
| Outbox: why saving and announcing can come apart | 11 | L2 | P1 |
| Filters and patterns | 6, 10 | L2 | P1 |
| Bringing back lost events | 15 | L2 | P1 |
| Permissions and encryption | 7, 15 | L2 | P2 |
| Half-failed requests | 11 | L2 | P2 |
| Archive, replay and their dangers | 12 | L2 | P2 |
| Changing the shape of an event | 17 | L3 | P2 |
| Choreography and orchestration | 17 | L2 | P2 |
| Monitoring silence | 15 | L2 | P2 |
| Several teams, accounts and Regions | 17 | L2 | P2 |
| The new event bus | 13 | L2 | P2 |
| Prices and exact limits | 15 | L1 | P3 |

The outbox and the saga are system design topics. Here, you need to say why they matter for events.

If you have one evening, read chapters 2, 7 and 8 and predict their experiments. Then answer the four questions at the end of chapter 17 for a system that you know. On the day itself, read chapter 20.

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

### Say it in one minute

You may have built all of this, and still find it hard to explain. So practise it: read only the heading, say your own version aloud, and then compare. Cover the right side of each table, too, and answer before you look. Don't learn these by heart. They show how much fits into a minute, and which words an interviewer listens for. After each one, add your own example: "We had this when ..."

#### Publish and subscribe, with fan-out

The publisher announces that something has happened, and it doesn't know who listens. A topic copies the message to every subscriber. I put one queue behind the topic for each listener. So a listener can be down for days without losing anything, and it doesn't slow down the others. That's called fan-out. When publishing returns a 200, the service has stored the message. It doesn't mean that anybody has handled it. The price is that nobody sees the whole process in one place, and results come later. If exactly one program must do the work, that's a command, and I'd use a plain queue.

| They ask next | Your answer needs |
| --- | --- |
| Why not call the listeners directly? | A slow or broken listener stops the publisher. Each new one means a change. But for an answer that you need now, a direct call is right. |
| What if nobody has subscribed yet? | Publishing succeeds, and the message is gone. A standard SNS topic keeps no history for a later subscriber. |
| How long may a listener be down? | As long as its queue keeps messages: 4 days by default, 14 at most. |
| Two teams share one queue. What happens? | Each message goes to only one of them. Each team needs its own queue. |

#### SQS, SNS or EventBridge

I start with the question, not with the service. If one program must do the work, I use SQS. If several want to know that something happened, I need publish and subscribe. SNS is the simple, cheap choice for one kind of event and very many subscribers. EventBridge is stronger when there are many kinds of events, when I want to route by content, or when events come from AWS or another account. In both cases, I put a queue in front of each program. For a constant flood of data that several programs read again and again, I'd look at a stream such as Kinesis or Kafka.

| They ask next | Your answer needs |
| --- | --- |
| Both can filter. What is the difference? | SNS filters on attributes or the message body. EventBridge matches nearly any field, with more kinds of comparison, for events of many sources. |
| Do they keep events? | SNS doesn't, except for a FIFO topic with an archive. The older bus needs an archive. The new bus stores events for 1 to 365 days. |
| Which of the two buses would you take today? | For something new, the new one, if the Region and the tools support it. I'd raise its retry time and its storage time. The older one is fine where it runs. |
| When is EventBridge the wrong choice? | One simple event with very many subscribers, messages to people, or strict order on the bus with rules |

#### When a delivery fails

With SNS, there are two kinds of failure. If the queue has a problem of its own, SNS tries again for up to 23 days. But if a permission is missing or the queue was deleted, there is no second try. The event is lost at once, unless the subscription has a dead-letter queue. The older EventBridge bus works the same way, but it stops after 24 hours. The publisher sees none of this. So I put a dead-letter queue on each subscription and another on each queue. The first holds what never arrived, the second holds what arrived but couldn't be processed. Both have an alarm.

| They ask next | Your answer needs |
| --- | --- |
| Is the new event bus the same? | No. It tries again after every failure, even a missing permission, but by default for only five minutes. |
| How do you notice it if there is no error at all? | A wrong filter creates no error and no dead letter. Only an alarm on too few events finds it. |
| The queue policy is right, and still nothing arrives. Why? | The encryption key: SNS needs permission to use it. Then the filter, and the Region. |
| How do you bring the lost events back? | Repair and test, find the missing ones, send them only to that listener's queue, in the usual shape and with the old event ID, go slowly |

#### At-least-once delivery and idempotency

Delivering a message and recording that it was delivered are two steps. If something crashes between them, the service can't know whether the message arrived. It sends it again, because a repeat is better than a loss. That's at-least-once delivery. So every consumer must be idempotent: doing the work twice has the same result as doing it once. I put a stable event ID into each event, when the thing happens. The consumer saves that ID under a unique key, in the same transaction as its work. If the ID is already there, it does nothing.

| They ask next | Your answer needs |
| --- | --- |
| Why not use the message ID from SNS? | If the publisher repeats a call, SNS gives a new ID. Only our own ID stays the same. |
| Two workers get the same event at the same moment. What happens? | The unique key lets the second wait for the first. If the first commits, the second deletes its message. If it rolls back, the second does the work. |
| Can several consumers share the table of handled IDs? | Only if the key also contains the consumer. Otherwise one marks the event, and the others skip their work. |
| The work is a payment. What now? | It can't join the transaction. Pass the key to the provider. If the provider has no such key, check its records before you repeat. |

#### Order

Standard topics and the bus with rules don't promise an order. A retry can make an older event arrive after a newer one. Often I don't need an order. I need to ignore old news. So the owner of the data puts a version number into the event, and the consumer skips anything that isn't newer than what it has. That works when the event carries the whole state. If each step must follow the one before, I use a FIFO topic with FIFO queues, and a message group for each order. The price is less throughput in a group, and one stuck message blocks its group.

| They ask next | Your answer needs |
| --- | --- |
| Why not compare timestamps? | Two servers never have exactly the same clock, and two changes can share a millisecond. |
| When does the version number not help? | When an event holds only a difference, such as "add one". Then none may be skipped. |
| Does FIFO make duplicates impossible? | No. It recognises a repeated publish for five minutes, and a consumer can still crash after its work. |

#### Changing an event that others use

An event is a contract with readers I may not know. Adding a field is safe if consumers ignore what they don't know. Renaming or removing one breaks them, often silently, because the missing value becomes zero or empty. So I publish the old and the new field together. I tell the owners, agree on a date, and remove the old one when the last team has moved. For a really different shape, I publish a second version beside the first. That costs months of double fields, and it's cheaper than breaking eight teams on one evening.

| They ask next | Your answer needs |
| --- | --- |
| How do you know that the last team has moved? | Search the rules for the old event type, but broad rules don't name it. For a field, the bus can't tell you. So you need a list of consumers with owners, and an end date. |
| Should the event contain the whole order? | A thin event makes everybody call back. A full one spreads personal data. Send the IDs, the version and the few facts that most need. |
| Who decides on a change? | The publisher owns the event. The consumers own their rules, queues and alarms. |

#### Replay

Sometimes a new team needs old events, or a bug has skipped a week. With the older EventBridge bus, I need an archive that existed before. A replay puts the events back on the same bus, so every matching rule sees them again, unless I name the rules. That's how customers get an old email twice. The new bus stores the events itself, and each subscriber has its own position. So one can go back without disturbing the others. Before any replay, I ask who receives it, whether they are idempotent, and whether the work still makes sense today.

| They ask next | Your answer needs |
| --- | --- |
| There was no archive. What now? | The events are gone from the bus. Rebuild them from the database of the owner. |
| Does a replay keep the order? | Not exactly. The version number protects the consumer. |
| What is the danger of the new bus? | By default, it gives up after five tries or five minutes, and it stores events for only one day. |

### Questions to practise

Say your answer aloud, with the reason. Then look at [what a good answer contains](#19-answers-to-the-check-questions).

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
11. Forty teams want to use events. One bus or many?
12. The order is saved, and then the program dies before it publishes. What now? And if it publishes first?

### Scenarios for a longer conversation

Take five to ten minutes for each, and ask questions first.

1. **The silent week.** The finance team finds out on Friday that it has received no orders since Monday. Nobody saw an error. Find the cause, bring back the orders, and make sure that it's noticed within an hour next time.
2. **The eighth listener.** A shop calls seven services one after the other when an order is placed, and it takes four seconds. An eighth service is coming. Redesign it. Which calls stay as they are, and why?
3. **The big migration.** A company has 60 SNS topics and 200 subscriptions, and wants "one event bus for everything". What do you ask, what do you move first, and what do you leave alone?
4. **The angry customers.** After a replay, 8,000 customers got an old email. Explain to a manager what happened, and design the process so that it can't happen again.

### From your own work

Your own stories are worth more than any answer in this book. Write down a few words for each, and then tell it in two minutes: the situation, your decision, the reason, the result with a number if you have one, and what you would do differently today. Then name the term from this guide that it shows.

- A message or a request arrived twice. What was the damage, and how did you stop it?
- Something had stopped working, and nobody noticed for hours. What told you in the end?
- You chose between a direct call and a message. What decided it?
- You changed an interface that other teams used. How did you get everybody across?
- You removed or avoided a service, because the simpler solution was good enough.

### You are ready when you can

- Explain each of the seven topics in one minute, without the mail room.
- Draw the mail room with its delivery book, and use it to explain why a repeat can happen.
- Draw one topic, three queues and all the boxes for failures, and say what lands in each.
- Name four ways to lose an event without any error message.
- Say from memory how patiently each kind of address is treated: minutes, hours or days.
- Read an event pattern with a list in the event, and predict the result.
- Explain the difference between an event and a command with your own example.
- Describe what the new event bus changes, and one danger that it brings.

## 19. Answers to the check questions

Compare not only the result, but also your reason. The points for the interview questions are at the end.

### Chapter 1

1. **Only the second, and only partly.** The other listeners get their messages now. But the failed one is still lost, because nobody remembers it. And the shop must still know everybody.
2. **The payment is taken now, but the stock still isn't reserved.** The order of the lines decides who is hurt, not whether somebody is hurt. The customer still sees an error, although they have paid.

### Chapter 2

3. **The shop believes that the news is safe, and it's lost.** Nothing was written, so the new clerk finds an empty page. That's why the "thank you" must come after the book.
4. **No.** Each copy has its own line. An open line for stock doesn't change the line for email. With one line for each letter, everybody would wait for the slowest, or get repeats because of it.

### Chapter 3

5. **Only one of the two programs gets it.** In a queue, each message goes to one worker. One card means one line and one copy. Two teams that both need the news need two queues.
6. **Only the orders from now on.** Lines are written for the cards that hang there when the letter arrives. The old orders must come from the database.
7. **In the stock queue.** SNS handed the copies over and ticked them off. The worker being down is no failure for SNS at all, so its 23 days don't matter here. The retention time of the queue does.

### Chapter 4

8. **The second team is told to send a welcome email, too.** If its program obeys, customers get two. The mistake is in the name: a command was announced like an event. `CustomerRegistered` would have let each team decide what to do.
9. **In the email queue and its worker.** "Delivered" means that the copy is in the queue. Look at the age of the oldest message, the DLQ **of the queue**, and the worker's log.

### Chapter 5

10. **It breaks.** It still unpacks an envelope and looks for `Message`, which isn't there any more. Messages of both kinds can also be in the queue at the same time. So first teach the worker to read both, and then change the setting.
11. **The envelope wasn't removed, or the field was renamed or is missing.** Look at one raw message in the queue. If `Message` and `Type` are at the top, it's the envelope.

### Chapter 6

12. **Nothing.** Names in a filter must be written exactly as in the message.
13. **No.** The filter is checked when the letter arrives. For these 40 orders, no line was ever written, so there is nothing to try again. They must come from the database.

### Chapter 7

14. **No.** Lambda accepted the event, so the line has a tick. Now Lambda's own rules apply: by default, two more tries. Chapter 14 comes back to this.
15. **They are lost.** A locked door isn't tried again, so every line was crossed out at once. With a DLQ, provided that SNS may write into it, they would all lie there, and you could send them on after the repair.
16. **The team that owns the worker.** The copies arrived, so the way is fine. The messages failed in the program, so they look at its log and at the messages in the box.

### Chapter 8

17. **Two different events.** Each call creates a new ID, so the listener does the work twice. The key must be created once, when the order is placed, and saved with it.
18. **No.** The topic remembers the deduplication ID for five minutes only. The listener's own list is still needed.
19. **No.** Each event holds only one step, so none may be skipped, and an older one mustn't be thrown away. You need all of them, in order. Or better, publish events that carry the whole result.

### Chapter 9

20. **It hears a success, and the event is gone.** **Documented:** for a bus that doesn't exist, the answer is a [200, and the event isn't counted as failed](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-putevents.html). There are no cards at that counter, so there are no lines. (Our simulator reports an error instead. So a test on your computer finds the mistake, but production doesn't.)
21. **No.** Each rule has its own line. The one for large orders stays open for up to 24 hours, and the email is delivered at once.

### Chapter 10

22. **None that we have tried.** "Anything but ring" is true as soon as one item isn't a ring. The simplest solution is a field from the shop, such as `"ContainsRing": false`. Another is to let all orders through and check in the program.
23. **No match.** We ran this one, too. Text isn't a number, even if it looks like one. The mistake is on the publisher's side, but it's the listener who hears nothing.

### Chapter 11

24. **In the shop's transaction.** The sender may publish the same event twice after a crash. If it made a new ID each time, the listeners couldn't recognise the repeat.
25. **Orders work normally, but emails, stock and points come an hour late.** Nothing is lost, because the events are in the table. Set an alarm on the age of the oldest open event, and another on failed ones.

### Chapter 12

26. **Yes, if you name only the rule of the stock program.** It must also cope with orders that were cancelled since Monday. And orders that it did handle must not be counted twice.
27. **No, if the program uses our `EventId`.** It's inside the letter, and the letter is the same one. The keys are still in the list, so the program does nothing.
28. **No.** A cabinet holds only what was put into it. An archive must exist **before** you need it.

### Chapter 13

29. **No.** Each has its own bookmark, and neither moves the other's.
30. **This subscriber gives them up after five minutes at most.** But the bus still has them, for one day by default. Fix the target, then start a second subscriber at the time of the failure. With the old bus, the 20 minutes would only have been a delay.
31. **No.** Only the bookmark of the loyalty team is three days back. The email team's bookmark doesn't move. The loyalty program itself must still handle old events sensibly.

### Chapter 14

32. **No.** The function accepted the event, so for EventBridge the line has a tick. The error belongs to Lambda. The **function** needs its own destination for failures.
33. **A rule acts at the moment of the event.** It can't wait, and it can't look 24 hours later whether the order is paid. The Scheduler calls a program at that time, and the program checks.

### Chapter 15

34. **Not matched, or delivered but not handled.** It was accepted, and no line was given up. Look at `MatchedEvents` for the rule first. If it's zero, it's the pattern or the bus name. If not, look at the queue and the worker.
35. **Because "quiet" is sometimes right.** At night or on a holiday, no orders are normal. Compare with the usual number for that hour, or publish a test event regularly and check that it arrives.

### Questions to practise

These are points, not finished answers. If you've said most of them with a reason, your answer was good.

| Question | A good answer contains | Read again |
| --- | --- | --- |
| 1. "200 OK" | Stored, but not matched, delivered or handled. No subscriber and a wrong filter look the same. Later stages need metrics. | 3, 4 |
| 2. A queue in between | It keeps messages while the program is down, and lets it work at its own speed. Failures are in one place. Leave it out for a light function, or if a loss is acceptable. | 3, 7 |
| 3. One queue gets nothing | The others work, so the publisher is fine. Check the subscription, the queue policy, the encryption key and the filter. Failed and filtered metrics tell them apart. | 7, 15 |
| 4. Two dead-letter queues | Never arrived, or arrived and not processed. Filled by SNS, or by SQS after several tries. The causes are permission, or bug and bad data. | 7 |
| 5. The filter is correct | It looks at the attributes and not at the body. Capital letters or types differ. The change needs up to 15 minutes. Or the cause is a permission. | 6 |
| 6. EventBridge or SNS | Many kinds of events, routing by content, other accounts and AWS events, against simplicity, very many subscribers and messages to people | 9, 17 |
| 7. After `PutEvents` | Read `FailedEntryCount` and each result. Repeat only temporary errors, and only the failed entries. Set the others aside, with an alarm. | 11 |
| 8. Twice, with different IDs | The publisher repeated its call. Recognise it by our own event ID, with a unique key for each listener. | 8 |
| 9. Replay | All matching rules hear it. Side effects happen again, the order changes, and some work no longer makes sense. Name the rules. | 12 |
| 10. Renaming a field | Publish both, tell the owners, set an end date, then remove. Say how you know that everybody has moved. | 17 |
| 11. One bus or many | A bus for each area limits damage and makes the owner clear. One bus is easier to search. Name shared limits and costs. | 17 |
| 12. Save and publish | In one order, the event is lost. In the other, you announce an order that doesn't exist. The outbox saves both in one transaction. After a crash, there is a repeat, not a loss. Watch the oldest open event. | 11 |

| Scenario | A good answer contains | Read again |
| --- | --- | --- |
| 1. The silent week | Ask what changed on Monday. Follow the four stages. Compare the database with what finance has. Send only to finance, in the usual shape and with the same IDs. Add an alarm on too few events. | 7, 15 |
| 2. The eighth listener | Separate what must succeed together from what only follows. The payment check may stay a direct call. Announce the rest once, with a queue for each listener. Say what the customer sees meanwhile. | 1, 17 |
| 3. The big migration | Ask which problem it solves. Move first where routing or many sources hurt. Run both ways side by side, with the same event ID on both, so that nobody does the work twice. Compare the numbers, switch one listener at a time, and keep a way back. Leave simple topics alone. | 8, 13, 17 |
| 4. The angry customers | Say it without technical words: old messages were sent again to everybody. Name the rules for each replay, make the email program check the age and the ID, and let a second person approve it. | 12 |

## 20. Brush up

You know this already, and need it back quickly. If a topic doesn't come back to you, read its chapter again.

### The idea

**Publish and subscribe** (chapters 1, 4 and 17). The publisher announces what has happened, and doesn't know who listens. So a new listener needs no change in the publisher. The price is that nobody sees the whole process in one place. **Remember:** an event says "order placed". A command says "send the email", and it has exactly one receiver.

**Fan-out** (chapters 3 and 7). One topic, and behind it one queue for each listener. The topic spreads the message. The queue keeps it while the program is down, for up to 14 days. **Remember:** if two teams share one queue, each message reaches only one of them.

**What "200 OK" means** (chapters 3, 4 and 9). An event is accepted, matched, delivered and handled. The publisher hears only about the first stage. **Remember:** with no subscriber or a filter that doesn't match, there is no error, and nobody gets the event. On the bus with rules, a wrong bus name is just as silent.

**The envelope** (chapter 5). By default, SNS puts your message inside its own JSON. A worker that doesn't expect this finds no order number, and .NET quietly gives it a 0. Raw delivery removes the envelope. **Remember:** teach a running worker both forms before you change the setting.

**Filters** (chapters 6 and 10). An SNS filter looks at the message attributes, unless you set its scope to the message body. An EventBridge pattern can look at nearly any field. Types and capital letters count. **Remember:** in a list, one hit is enough. "Anything but ring" also matches an order with a ring and a chain.

### When something goes wrong

**Failed deliveries** (chapters 7 and 9). If the queue has a problem of its own, SNS tries again for up to 23 days, and the bus with rules for 24 hours. If a permission is missing or the queue was deleted, neither tries again. **Remember:** with these two, a missing permission loses events from the first second, unless there is a dead-letter queue. The new bus does try again, but only briefly.

**Two dead-letter queues** (chapter 7). The one of the subscription holds what never arrived, usually because of a permission. The one of the queue holds what arrived but couldn't be processed, usually because of a bug. **Remember:** use both, with an alarm on each.

**Permissions and encryption** (chapters 7 and 15). For SNS and the bus with rules, the queue policy must let the service in, with your topic or rule as a condition. The new bus uses a role instead. With KMS encryption, the key must be your own, and the service or role needs permission to use it. **Remember:** if the policy looks perfect and nothing arrives, check the key.

**Repeats** (chapters 2 and 8). Delivering a message and recording it are two steps. After a crash in between, it's sent again. So the consumer saves the event's ID under a unique key, in the same transaction as its work. **Remember:** use your own event ID, because SNS gives every publish a new one. Put the consumer's name into the key.

**Order** (chapter 8). A retry can make an older event arrive after a newer one. Put a version number into the event, and let the consumer skip what isn't newer. If each step needs the one before it, use a FIFO topic with FIFO queues. **Remember:** the version number helps only if the event carries the whole state.

**Publishing safely** (chapter 11). `PutEvents` can answer with a 200 and still contain failed entries, so read `FailedEntryCount`. Saving the order and announcing it are two steps, too. An outbox saves both in one transaction, and a second program publishes. **Remember:** after a crash, the outbox causes a repeat and not a loss.

**Noticing silence, and repairing it** (chapters 15 and 16). Set alarms on dead-letter queues, on the age of the oldest message and on too few events. To bring events back, repair the cause, find what is missing, and send it only to the queue of that listener, with the old event ID. If a listener hears its own events, turn off the rule first, and then leave out its own `source`. **Remember:** a wrong filter causes no error and no dead letter.

### More about EventBridge

**Archive and replay** (chapter 12). The bus with rules needs an archive that existed before the events. A replay puts them on the same bus again, and every matching rule sees them. **Remember:** name the rules, or customers get last month's emails.

**The new bus** (chapter 13). It stores every event itself, for 1 day by default and up to 365. Each subscriber has its own position, so one can go back without disturbing the others. **Remember:** by default, it gives up after five tries or five minutes. Its failure box holds only a note, and not the event.

**Lambda and the helpers** (chapter 14). When SNS or a rule calls a function, Lambda accepts the event first and runs your code afterwards. If the code fails, Lambda tries twice more, and then the function needs its own destination for failures. Scheduler calls something at a certain time, and Pipes connects one source with one target. **Remember:** the target's dead-letter queue doesn't see an error in your code.

### Design

**Choosing the service** (chapter 17). One program must do the work: SQS. Several want simple news: SNS. Many kinds of events, other accounts or news from AWS: EventBridge. A constant flood that is read again and again: a stream such as Kinesis or Kafka. **Remember:** if you need the answer now, make a direct call.

**Changing an event** (chapter 17). Adding a field is safe if consumers ignore what they don't know. To rename one, publish both, agree on an end date, and then remove the old one. **Remember:** the bus can't tell you who reads a field. Keep a list of consumers and owners.

**Who leads the process** (chapter 17). In choreography, each service reacts to events. In orchestration, one service tells the others what to do. **Remember:** lead what must succeed together, such as payment and stock. Announce what only follows, such as emails.

**Several teams, accounts and Regions** (chapter 17). Give each area its own bus, owned by the team that publishes there. A rule can send events to a bus in another account. **Remember:** a global endpoint for a second Region works only with the bus with rules.

### The services side by side

| | SNS | EventBridge, with rules | New event bus |
| --- | --- | --- | --- |
| Remembers | Open copies. An archive only for FIFO topics | Open copies, and an archive if you add one | Every event, 1 to 365 days, and a bookmark for each subscriber |
| Chooses by | Labels, or fields of the message | Nearly any field, with more comparisons | The same, without `wildcard` |
| Retries for | 23 days | 24 hours | 5 tries or 5 minutes, if you change nothing |
| Order | Only FIFO topics | No | Per group, if you ask for it |
| Priced by | Publishes | Events | GB in and out |
| To people | Yes | No | No |

### The exact terms for the interview

| Term | Say it like this |
| --- | --- |
| Publish and subscribe | One program announces an event, and any number of others receive it. |
| Fan-out | One message is copied to several queues, one for each consumer. |
| At-least-once delivery | The service repeats a delivery until it's confirmed, or until it gives up. So one message can arrive more than once. |
| Idempotent | Doing it twice has the same result as doing it once. |
| Deduplication | Recognising a repeated message by its ID, and ignoring it. |
| Dead-letter queue | A separate queue for messages that couldn't be delivered or processed. |
| Eventual consistency | The parts of a system agree after a while, and not at once. |
| Outbox | The event is saved in the same transaction as the data, and published afterwards. |
| Choreography | Each service reacts to events, and nobody leads. |
| Orchestration | One service leads, and tells the others what to do. |
| Saga | A process in several steps, in which a later failure undoes the earlier ones. |
| Correlation ID | One value that follows a request through all services and logs. |

## 21. Sources

These are the main pages behind the links in the text.

- SNS: [retries](https://docs.aws.amazon.com/sns/latest/dg/sns-message-delivery-retries.html), [dead-letter queues](https://docs.aws.amazon.com/sns/latest/dg/sns-dead-letter-queues.html), [raw delivery](https://docs.aws.amazon.com/sns/latest/dg/sns-large-payload-raw-message-delivery.html) and [questions and answers](https://aws.amazon.com/sns/faqs/)
- SNS filters: [where they look](https://docs.aws.amazon.com/sns/latest/dg/sns-message-filtering-scope.html) and [their limits](https://docs.aws.amazon.com/sns/latest/dg/subscription-filter-policy-constraints.html)
- SNS: [FIFO topics](https://docs.aws.amazon.com/sns/latest/dg/sns-fifo-topics.html), [metrics](https://docs.aws.amazon.com/sns/latest/dg/sns-monitoring-using-cloudwatch.html) and [limits](https://docs.aws.amazon.com/general/latest/gr/sns.html)
- EventBridge: [publishing](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-putevents.html), [patterns](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-event-patterns.html) and [good patterns](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-patterns-best-practices.html)
- EventBridge: [retries](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rule-retry-policy.html), [dead-letter queues](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-rule-dlq.html), [archive](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-archive.html), [metrics](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-monitoring.html) and [limits](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-quota.html)
- The new bus: [overview](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus.html), [differences from Classic](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-migrate.html), [retries and records](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-retry.html), [order and repeats](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-ordering.html) and [starting in the past](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-custom-bus-replay.html)
- Lambda: [failed events](https://docs.aws.amazon.com/lambda/latest/dg/invocation-async-error-handling.html)
- Prices: [SNS](https://aws.amazon.com/sns/pricing/) and [EventBridge](https://aws.amazon.com/eventbridge/pricing/). Library: [Event Ruler](https://github.com/aws/event-ruler)

**How the experiments were run.** In December 2026, on .NET 10 under Windows, with the AWS SDK for .NET, version 4, against **moto** 5.2.7, a simulator on our machine. A script copied code and output into this guide. Experiment 2 is our own small mail room and needs no AWS. It shows the idea, not the code of SNS. Experiment 7 used SQLite, and the page with the parcel is plain C#. Experiment 9 ran AWS's own library, Event Ruler 2.3.0, on Java 17. The infrastructure code was built with the AWS CDK 2.279 and checked with cfn-lint.

**What was not run.** Nothing ran in a real AWS account. The simulator delivers each event once and in order. It never tries again, has no dead-letter queues for deliveries and doesn't check permissions. So the failures in chapter 7 come from the documentation, as do the rare duplicates, the 15 minutes for a changed filter, FIFO topics and the choice of rules in a replay. **The new event bus in chapter 13 wasn't run at all.** Its code was only compiled. The delivery book is our picture. AWS doesn't publish how it stores open deliveries, only what it promises.

**What is opinion.** Chapter 17, the interview answers, and everything marked "Recommendation". This guide was written with the help of Claude, an AI assistant.
