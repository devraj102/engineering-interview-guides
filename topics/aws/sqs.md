# Amazon SQS

*A complete guide to queues: understand them, run them in production, and explain them*

Last updated: 24 December 2026

This guide teaches Amazon Simple Queue Service (SQS) from the first problem to the decisions an architect makes. It follows one online shop that must send an email, reserve stock and take a payment for every order. Each chapter solves a problem that the previous one left open.

You don't need to know AWS. You should be able to read C#. New words are explained where they first appear. Before each result you are asked to predict it, and the output printed here is real. The programs use the real AWS library for .NET against a simulator on our own machine, not a real AWS account. The last page says exactly what that means and what we couldn't test.

**How sure can you be of a statement?** Where it matters, the text says which kind it is:

- **Documented:** described by AWS. You can build on it.
- **Recommendation:** engineering judgment. Good engineers may disagree.

<!-- toc -->

- [1. Why queues exist](#1-why-queues-exist)
  - [Experiment 1: a slow helper](#experiment-1-a-slow-helper)
- [2. A first queue, made by hand](#2-a-first-queue-made-by-hand)
  - [Experiment 2: the server restarts](#experiment-2-the-server-restarts)
- [3. Meet SQS](#3-meet-sqs)
  - [Experiment 3: look, look again, delete](#experiment-3-look-look-again-delete)
- [4. Words that sound alike](#4-words-that-sound-alike)
- [5. The clock that is always running](#5-the-clock-that-is-always-running)
  - [Experiment 4: the work is slower than the clock](#experiment-4-the-work-is-slower-than-the-clock)
  - [Experiment 5: "I'm still here"](#experiment-5-im-still-here)
- [6. The same message, twice](#6-the-same-message-twice)
  - [Experiment 6: the worst possible moment](#experiment-6-the-worst-possible-moment)
  - [Experiment 7: remember, but in the right way](#experiment-7-remember-but-in-the-right-way)
- [7. Messages that never succeed](#7-messages-that-never-succeed)
  - [Experiment 8: three tries, then aside](#experiment-8-three-tries-then-aside)
- [8. When order matters](#8-when-order-matters)
  - [Experiment 9: does a queue keep the order?](#experiment-9-does-a-queue-keep-the-order)
  - [Experiment 10: one line for each order](#experiment-10-one-line-for-each-order)
  - [Experiment 11: "exactly once", but of what?](#experiment-11-exactly-once-but-of-what)
- [9. What happens inside](#9-what-happens-inside)
  - [Experiment 12: the price of asking](#experiment-12-the-price-of-asking)
- [10. A worker for production](#10-a-worker-for-production)
- [11. SQS with AWS Lambda](#11-sqs-with-aws-lambda)
  - [Experiment 13: one bad apple](#experiment-13-one-bad-apple)
- [12. Running it](#12-running-it)
  - [Experiment 14: how many workers?](#experiment-14-how-many-workers)
- [13. Nine problems from production](#13-nine-problems-from-production)
  - [Problem 1: customers get the same email twice](#problem-1-customers-get-the-same-email-twice)
  - [Problem 2: orders that vanish without an error](#problem-2-orders-that-vanish-without-an-error)
  - [Problem 3: the order exists, but nobody heard about it](#problem-3-the-order-exists-but-nobody-heard-about-it)
  - [Problem 4: a wave takes the database down](#problem-4-a-wave-takes-the-database-down)
  - [Problem 5: healthy messages in the dead-letter queue](#problem-5-healthy-messages-in-the-dead-letter-queue)
  - [Problem 6: one customer blocks everything](#problem-6-one-customer-blocks-everything)
  - [Problem 7: the dead-letter queue is empty when you finally look](#problem-7-the-dead-letter-queue-is-empty-when-you-finally-look)
  - [Problem 8: a deleted worker that still works](#problem-8-a-deleted-worker-that-still-works)
  - [Problem 9: "the queue is slow"](#problem-9-the-queue-is-slow)
- [14. Architecture and design](#14-architecture-and-design)
- [15. Preparing for the interview](#15-preparing-for-the-interview)
- [16. Answers to the check questions](#16-answers-to-the-check-questions)
- [17. Quick revision](#17-quick-revision)
- [18. Sources](#18-sources)

<!-- /toc -->

## 1. Why queues exist

### A shop that does everything at once

When a customer presses "Buy", our shop saves the order, reserves the stock and sends a confirmation email. The first version does all three, one after the other, before it answers:

```csharp
static async Task PlaceOrderAsync(int id)
{
    await SaveOrderAsync(id);          // 50 ms
    await ReserveStockAsync(id);       // 50 ms
    await SendEmailAsync(id);          // usually 200 ms, today 3 seconds
}
```

This is the natural way to write it, and on most days it works. Then the email service has a bad afternoon.

### Experiment 1: a slow helper

**Objective.** See what the customer feels when one step is slow, and when it fails.

We run the code above twice. For the first customer, the email service needs three seconds. For the second, it doesn't answer at all.

**Predict.** Both orders were saved in the first 50 milliseconds. What does each customer see, and after how long?

**Observe.**

```text
  3.1 s  customer 1 sees: Thank you for your order
  3.1 s  customer 2 sees: Sorry, something went wrong
```

**Explain.** The first customer waited three seconds for something they didn't ask for. They wanted to buy a ring, not to watch an email being sent. The second customer has a bigger problem. Their order **was** saved and the stock **was** reserved, but the page says that something went wrong. So they press "Buy" again, and now there are two orders.

**Apply.** The code treats three different things as if they were one. Saving the order is urgent, because without it there is no sale. The email is important, but nobody minds if it arrives a minute later. By doing both in the same moment, we made the sale depend on the least important step.

**Check yourself 1.** Would it help to send the email first and save the order afterwards?

### What we really want

We want to say: "The order is saved. Somebody must send an email for it. It doesn't have to be now, and it doesn't have to be me." Then we answer the customer.

For that, we need a place to leave the task, and somebody who picks it up. That place is called a **queue**. The one who leaves a task is the **producer**, the one who picks it up is the **consumer** or **worker**, and the task itself, written down as text, is a **message**.

The two no longer need to be ready at the same moment. If the email service is slow, tasks wait. If a hundred customers arrive together, tasks wait. The customer doesn't.

## 2. A first queue, made by hand

### A list in memory

A queue sounds like something you can build in five minutes, so let's try. .NET has a ready-made list for exactly this, called a `Channel`. The website puts order numbers in, and a loop beside it takes them out:

```csharp
static readonly Channel<int> Waiting = Channel.CreateUnbounded<int>();

static async Task SendEmailsAsync()                  // runs beside the website
{
    await foreach (var orderId in Waiting.Reader.ReadAllAsync())
    {
        await Task.Delay(1000);                      // sending takes a second
        Log($"email sent for order {orderId}");
    }
}
```

Customers now get their answer at once, and a slow email no longer hurts anybody. This is a real improvement, and for small tasks that may be lost, it can be enough. But try one more thing before you trust it.

### Experiment 2: the server restarts

**Objective.** Find out what happens to tasks that are waiting when the program ends.

Five customers order. Sending one email takes a second. After two and a half seconds, the server restarts because of an update, as servers do every week.

**Predict.** How many of the five customers get their email?

**Observe.** The first run:

```text
  0.0 s  5 customers have ordered and got their answer
  1.0 s  email sent for order 1001
  2.0 s  email sent for order 1002
  2.5 s  the server restarts for an update
```

And after the restart:

```text
  0.0 s  the server is running again
  1.5 s  emails waiting: 0
```

**Explain.** Two customers got their email. The third email was half sent, and the last two were never started. All three are gone. The list lived in the memory of the program, and when the program ended, the memory went with it. There is no error in any log, because nothing failed. The program just forgot.

**Apply.** The shop told five customers "Thank you for your order", and that was a promise. A promise shouldn't live in a place that is emptied at every restart.

**Check yourself 2.** The shop runs on three servers, each with its own list. One is very busy, and two have nothing to do. Can the idle ones help?

### What a real queue must do

Our experiment gives us a list of wishes. The place where tasks wait should:

1. **survive** when any of our programs stop,
2. be **outside** our programs, so that all servers can use the same one,
3. notice when a worker **dies in the middle** of a task, and give the task to somebody else, and
4. hold **many** tasks when it is busy, without asking us to buy a bigger machine.

You could build this with a database table, and many systems do. Points one and two are easy. Point three is where it becomes difficult, and it is the point that explains almost everything about SQS.

## 3. Meet SQS

### The order rail in a kitchen

Think of a restaurant kitchen. The waiter writes each order on a ticket and hangs it on a rail. A cook takes the next ticket and prepares the meal.

Now, what if a cook takes a ticket, puts it in a pocket, and then goes home sick? The meal is never made, and nobody knows. So this kitchen has a clever rule. **A cook never takes a ticket away. The cook only turns it face down.** Face down means, "Somebody is working on this." When the meal is ready, the cook throws the ticket away. And if a ticket has been face down for too long, it **turns itself face up again**, so that another cook can take it.

This is exactly how SQS works. Keep this rail in mind, because nearly every rule in this guide follows from it.

| In the kitchen | In SQS |
| --- | --- |
| Hanging up a ticket | **Send** a message |
| Turning it face down to work on it | **Receive** a message |
| Throwing it away when the meal is ready | **Delete** the message |
| The time until it turns itself face up again | The **visibility timeout** |
| A mark on the ticket each time a cook picks it up | The **receive count** |

SQS keeps the rail for you. You create a queue, and AWS stores its messages on several machines at once. There is no server for you to manage and no size to choose.

### Hanging up a ticket

A message is only text, usually JSON. This is the producer's whole job:

```csharp
await sqs.SendMessageAsync(new SendMessageRequest
{
    QueueUrl = queueUrl,
    MessageBody = JsonSerializer.Serialize(order)
});
```

When this call returns without an error, the message is safely stored. From now on, it no longer matters whether our website is running.

### Nobody calls the worker

Here is the first surprise for many developers. **SQS never delivers anything by itself.** It doesn't call your worker, and it doesn't know that you have one. Your worker must ask, "Is there something for me?", again and again. This is called **polling**.

That sounds old-fashioned, but it has a great advantage: the worker decides how much it takes. When it is busy, it simply doesn't ask. So a queue can't flood a worker, no matter how many messages are waiting.

### Experiment 3: look, look again, delete

**Objective.** See the life of one message, and find out what "receive" really does.

We create a queue whose tickets stay face down for only two seconds. (The normal value is 30.) Then we send one message and write a small function that looks at the queue:

```csharp
var created = await sqs.CreateQueueAsync(new CreateQueueRequest
{
    QueueName = "emails",
    Attributes = new() { ["VisibilityTimeout"] = "2" }     // seconds
});
var queueUrl = created.QueueUrl;

await sqs.SendMessageAsync(queueUrl, "order 1001");

async Task<Message?> LookAsync()
{
    var response = await sqs.ReceiveMessageAsync(new ReceiveMessageRequest
    {
        QueueUrl = queueUrl,
        MessageSystemAttributeNames = ["ApproximateReceiveCount"]
    });
    var message = response.Messages?.SingleOrDefault();
    Log(message is null
        ? "looked: nothing there"
        : $"looked: {message.Body}, received " +
          $"{message.Attributes["ApproximateReceiveCount"]} time(s)");
    return message;
}
```

Now we look four times:

```csharp
await LookAsync();                                          // look 1
await LookAsync();                                          // look 2, at once
await Task.Delay(2500);
var message = await LookAsync();                            // look 3
await sqs.DeleteMessageAsync(queueUrl, message!.ReceiptHandle);
Log("deleted");
await Task.Delay(2500);
await LookAsync();                                          // look 4
```

**Predict.** There is only one message. What does each look find?

**Observe.**

```text
  0.0 s  looked: order 1001, received 1 time(s)
  0.0 s  looked: nothing there
  2.5 s  looked: order 1001, received 2 time(s)
  2.5 s  deleted
  5.0 s  looked: nothing there
```

**Explain.** Follow the ticket.

- **Look 1** found it and turned it face down. The message is still in the queue. We only have a copy.
- **Look 2** came right after and found nothing. The queue wasn't empty. The ticket was face down.
- After two seconds, the ticket turned itself face up, because nobody had thrown it away. **Look 3** found the same message again. The receive count says 2.
- Then we deleted it. **Look 4** found nothing, and this time there really was nothing.

```mermaid
sequenceDiagram
    participant P as Shop
    participant Q as SQS queue
    participant W as Worker
    P->>Q: SendMessage
    Q-->>P: stored safely
    W->>Q: ReceiveMessage
    Q-->>W: a copy and a receipt handle
    Note over Q: message is hidden,<br/>the clock is running
    Note over W: does the work
    W->>Q: DeleteMessage with the receipt handle
    Note over Q: message is gone
```

*Between receive and delete, the message is hidden, not removed. Everything interesting in SQS happens in that gap.*

**Apply.** Receiving isn't taking. A message leaves the queue only when somebody deletes it, or when it gets too old. So the last step of every worker is a delete, and it must come **after** the work.

**Check yourself 3.** A colleague deletes the message first and then does the work, "to make sure nobody else gets it". What did they lose?

## 4. Words that sound alike

Before we go further, let's fix the words. People say "the message was processed" and may mean four different things.

### The states of a message

| Word | What it means | On the rail |
| --- | --- | --- |
| **Visible** | It is waiting, and any worker can receive it | Face up |
| **In flight** | A worker has received it and hasn't deleted it | Face down |
| **Delayed** | It was sent with a waiting time and can't be received yet | Written, but not hung up yet |
| **Deleted** | Gone for good | Thrown away |

A message can go from visible to in flight and back many times. It can be deleted only once.

### Three identifiers

| Identifier | Who makes it | What it is for |
| --- | --- | --- |
| **Message ID** | SQS, when the message is sent | Finding a message in your logs |
| **Receipt handle** | SQS, at every receive | Proof that **you** picked it up **this time**. You need it to delete or to extend. |
| **Your own business key**, such as `order-1001` | You | Recognising the same task when it arrives twice |

The receipt handle is new at every receive. We received the same message twice and compared: the message ID was the same, and the receipt handle was different. Always use the one from your latest receive.

The third row is the one people forget, and it will become the most important. It's tempting to use the message ID to recognise a repeated task. Chapter 6 shows why that fails.

### Two clocks

Every message has two clocks, and they have nothing to do with each other.

- The **visibility timeout** starts at each receive. When it runs out, the message becomes visible again. The default is 30 seconds, and the maximum is 12 hours.
- The **retention period** starts when the message is sent. When it runs out, SQS throws the message away, processed or not. The default is **4 days**, and the maximum is 14.

The second clock is dangerous because it's silent. If your workers are down over a long holiday, messages older than four days disappear without an error.

## 5. The clock that is always running

You receive a message, and the clock starts. SQS knows nothing about your work. It can't see whether you are busy, finished or dead. It only watches the clock. So what happens when the work takes longer than expected?

### Experiment 4: the work is slower than the clock

**Objective.** See what a second worker does when the first is still busy.

Two workers run the same code. A message stays hidden for **two** seconds, but today sending an email takes **three**:

```csharp
async Task WorkerAsync(string name)
{
    while (await NextAsync() is { } message)
    {
        Log($"{name} takes {message.Body}");
        await Task.Delay(3000);                // slow today
        Log($"{name} has sent the email for {message.Body}");
        await sqs.DeleteMessageAsync(queueUrl, message.ReceiptHandle);
    }
}
```

**Predict.** There is one message and there are two workers. How many emails are sent?

**Observe.**

```text
  0.0 s  Worker A takes order 1001
  2.1 s  Worker B takes order 1001
  3.0 s  Worker A has sent the email for order 1001
  5.1 s  Worker B has sent the email for order 1001
  6.1 s  the queue is empty: True
```

**Explain.** Worker A took the ticket and began. After two seconds, the ticket turned face up, although Worker A was still working. Worker B saw a ticket that nobody seemed to be handling and did exactly the right thing: it took it. The customer got two emails.

![The message comes back while Worker A is still busy](images/sqs-visibility.svg)

*No worker crashed, and no code is wrong. The clock was shorter than the work.*

Nothing in the logs says "error". Every worker reports success. You see it only if you count.

**Apply.** The visibility timeout must be longer than the work normally takes, **including the slow days**. Measure how long your slowest normal messages take, and leave clear room above that.

**Check yourself 4.** Your worker receives ten messages in one call and handles them one after the other. Each takes 5 seconds, and the timeout is 30. What happens to the last ones?

### Why not simply choose twelve hours?

If a short clock is risky, take a very long one? Then think about the cook who went home. The ticket is face down, and it stays face down for twelve hours. If a worker crashes, nobody tries that message again until the next morning.

So the timeout is a balance between two mistakes:

| Too short | Too long |
| --- | --- |
| The same work is done twice while everything is healthy | After a crash, the message waits a long time before anyone tries again |

**Recommendation:** when the time is predictable, set the timeout to several times the normal duration. When it isn't, choose a short clock and extend it while you work. That is the next experiment.

### Experiment 5: "I'm still here"

**Objective.** Keep a message hidden for as long as the work really takes.

Worker A can reset the clock with `ChangeMessageVisibility`. While it works, a small loop says every second, "Hide it for two more seconds from now":

```csharp
async Task KeepHiddenAsync(Message message, CancellationToken stop)
{
    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
    while (await timer.WaitForNextTickAsync(stop))
    {
        await sqs.ChangeMessageVisibilityAsync(queueUrl, message.ReceiptHandle, 2, stop);
        Log("Worker A is still busy: hide it for 2 more seconds");
    }
}
```

The worker starts this loop, does its work, stops the loop and then deletes the message:

```csharp
using var done = new CancellationTokenSource();
var hiding = KeepHiddenAsync(message, done.Token);

await Task.Delay(3500);                                 // the slow work
Log("Worker A has sent the email");

await done.CancelAsync();
await hiding.ContinueWith(_ => { });                    // it ends with a cancellation
await sqs.DeleteMessageAsync(queueUrl, message.ReceiptHandle);
```

**Predict.** The clock is still only two seconds, and the work takes three and a half. Does Worker B get the message?

**Observe.**

```text
  0.0 s  Worker A takes order 1001
  1.0 s  Worker A is still busy: hide it for 2 more seconds
  2.0 s  Worker A is still busy: hide it for 2 more seconds
  3.0 s  Worker A is still busy: hide it for 2 more seconds
  3.5 s  Worker A has sent the email
  6.2 s  Worker B found nothing in 6 seconds
```

**Explain.** Each call set the clock back to two seconds, so it never reached zero. After a crash, the calls would stop, and the message would come back within two seconds. This is called a **heartbeat**.

**Apply.** Use a heartbeat when the duration varies a lot. The same call with **0** seconds makes a message visible at once. From the first receive, a message can be hidden for **12 hours** in total. For longer work, split it into steps.

**Check yourself 5.** What happens if the work hangs forever, but the heartbeat keeps going?

## 6. The same message, twice

So far, a second delivery looked like a setting we got wrong. It isn't. Even with a perfect timeout, some messages will arrive twice, and this chapter shows why nothing can prevent it. It is the most important chapter in the guide.

### Experiment 6: the worst possible moment

**Objective.** Find the gap that no setting can close.

A worker takes a payment message, charges the card and deletes the message. This time, it loses power between the two steps:

```csharp
await ChargeAsync(message.Body);
if (crash) { Log($"{name} loses power"); return; }      // before the delete
await sqs.DeleteMessageAsync(queueUrl, message.ReceiptHandle);
```

**Predict.** The charge succeeded. What will the next worker do?

**Observe.**

```text
  0.0 s  Worker A takes order 1001
  0.0 s  the card is charged for order 1001
  0.0 s  Worker A loses power
  2.0 s  Worker B takes order 1001
  2.0 s  the card is charged for order 1001
  2.1 s  Worker B deletes the message
  2.1 s  charges for order 1001: 2
```

**Explain.** Worker A did the work but died before it could say so. From the outside, "charged, then died" and "died before charging" look exactly the same: a ticket that is still on the rail. SQS can't tell them apart, so it does the safe thing and hands the message out again.

```mermaid
sequenceDiagram
    participant Q as Queue
    participant A as Worker A
    participant C as Card provider
    participant B as Worker B
    Q->>A: charge order 1001
    A->>C: charge
    C-->>A: done
    Note over A: power lost, no delete
    Note over Q: the clock runs out
    Q->>B: charge order 1001
    B->>C: charge
    C-->>B: done, a second time
```

*The work and the delete are two steps in two systems. Something can always happen between them.*

Could we swap the steps and delete first? Then a crash after the delete means the card is **never** charged. We only choose which mistake we get:

| Order of the steps | If the worker dies in between | Name |
| --- | --- | --- |
| Work, then delete | The work is done **again** | At least once |
| Delete, then work | The work is **never** done | At most once |

For a payment, a lost task is worse than a repeated one, because we can protect ourselves against a repeat. So SQS is built for the first: it promises to deliver a message **at least once**.

**Apply.** Always delete last. Then a crash can only cause a repeat, never a loss.

**Check yourself 6.** The worker deletes the message, but the answer from SQS gets lost on the way. Is that a problem?

### Four ways to get a duplicate

A crash is only one of them. In a real system, the same task reaches a worker twice for four reasons:

1. **The worker died** after the work and before the delete.
2. **The clock was too short,** and a second worker started.
3. **The producer sent it twice.** The shop called `SendMessage`, the network broke before the answer came back, and the shop tried again. Now there are two messages.
4. **SQS itself delivered it twice.** The queue keeps copies on several machines. **Documented:** on rare occasions, one of them can't be reached during a receive or delete, and you get that copy again later.

Look at the third one. These are two **different messages**, so they have two different message IDs. The same is true when failed messages are moved back into the queue for another try: they get a new ID. If you compare message IDs, you'll think that these are new tasks. That's why you need your own business key.

### Make a repeat harmless

We can't prevent the second delivery. But we can make sure that it does no damage. Doing something twice should have the same result as doing it once. The word for this is **idempotent**.

Some work is idempotent by nature. "Set the status to shipped" can run ten times. Other work isn't: "reduce the stock by one", "charge the card", "send an email". For those, the worker must remember what it has already done.

### Experiment 7: remember, but in the right way

**Objective.** Compare two ways of remembering, when two workers get the same task at the same moment.

The first looks in its list, does the work and then writes it down. The second writes first, in one single step that fails if somebody else was faster:

```csharp
static async Task CheckThenChargeAsync(string order)
{
    if (Seen.Contains(order)) return;            // look first
    await CallCardProviderAsync(order);          // takes a moment
    Seen.Add(order);                             // write it down afterwards
}

static async Task ClaimThenChargeAsync(string order)
{
    if (!Claimed.TryAdd(order, true)) return;    // look and write in one step
    await CallCardProviderAsync(order);
}
```

(The lists stand in for a database table that all workers share.)

**Predict.** Two workers run each version at the same time, for the same order. How many charges do you expect from each?

**Observe.**

```text
check, then charge:  2 charge(s)
claim, then charge:  1 charge(s)
```

**Explain.** In the first version, both workers looked at the list before either had written anything. Both saw nothing, so both charged. The check was correct, but it was too early to mean anything.

In the second, looking and writing are **one** step. Only one worker can win. In a database, a **unique key** does this for you: both workers try to insert `order-1001`, and the database accepts only the first.

**Apply.** Never write "if not done, then do it" as two separate steps. Let the database decide, with a unique key.

**Check yourself 7.** The second version has a weakness, too. A worker claims the order and then crashes before it charges. What happens to the message when it comes back?

### The two cases you'll meet

That last question matters, so let's answer it properly. There are two situations, and they need different solutions.

**Case 1: the work is in your own database.** Then put the claim and the work into **one transaction**. A transaction means that either everything is saved or nothing is:

```sql
BEGIN TRANSACTION;

INSERT INTO Handled (MessageKey) VALUES ('stock:order-1001');   -- unique
UPDATE Stock SET Quantity = Quantity - 1 WHERE Product = 'ring';

COMMIT;
```

We tried three deliveries of the same task. The first worker crashed in the middle, the second did the work, and the third came too late:

```text
first try:    crashed, nothing saved   stock 10
second try:   reserved                 stock  9
third try:    already handled          stock  9
```

The crash left nothing behind, not even the claim, so the next worker could do the job. The repeated delivery failed on the unique key and changed nothing. If the key already exists, the worker knows the work is done and simply deletes the message.

**Case 2: the work is in somebody else's system,** such as a card provider. You can't put their system into your transaction. Here, they must help. Good payment providers accept an **idempotency key**: you send `order-1001` with the charge, and if they see the same key again, they return the first result instead of charging again. Always use a key that comes from the business, never a random one that is new at each try.

If the other system offers nothing of the kind, as many email services do, you must decide which mistake you prefer. For a confirmation email, one duplicate now and then is fine. For a bank transfer, find another provider, or check their records before you try again.

**A detail that matters:** in the key above, there is more than the order number. `stock:order-1001` and `email:order-1001` are two different tasks for the same order. If both used only `order-1001`, the second one would be skipped as "already done".

## 7. Messages that never succeed

A failed message comes back and is tried again. That is a gift when the problem is short: the email service was down for a minute, or the database was restarting. But some messages will **never** succeed. The address is missing, or the text isn't valid JSON. Trying again won't help.

Without a limit, such a message comes back forever. Each time, a worker spends time on it, fails and writes the same error. This is called a **poison message**.

### Experiment 8: three tries, then aside

**Objective.** Stop a bad message from coming back forever, without losing it.

We create a second queue for the messages we give up on. Then we tell the main queue, "After three tries, move it there":

```csharp
var parkedUrl = (await sqs.CreateQueueAsync("emails-dead-letters")).QueueUrl;
var parkedArn = (await sqs.GetQueueAttributesAsync(parkedUrl, ["QueueArn"])).QueueARN;

var queueUrl = (await sqs.CreateQueueAsync(new CreateQueueRequest
{
    QueueName = "emails-with-limit",
    Attributes = new()
    {
        ["VisibilityTimeout"] = "1",
        ["RedrivePolicy"] =
            $$"""{"deadLetterTargetArn":"{{parkedArn}}","maxReceiveCount":"3"}"""
    }
})).QueueUrl;
```

The second queue is called a **dead-letter queue**. It is an ordinary queue. Only its role is special. The setting that connects the two is the **redrive policy**, and `maxReceiveCount` is the number of tries.

**Predict.** Three orders arrive, and the second has no address. Do the others have to wait for it?

**Observe.**

```text
  0.0 s  order 1001: sent
  0.0 s  order 1002, no address: failed, attempt 1
  0.0 s  order 1003: sent
  1.0 s  order 1002, no address: failed, attempt 2
  2.1 s  order 1002, no address: failed, attempt 3
  4.1 s  in the main queue: nothing
  4.1 s  in the dead-letter queue: order 1002, no address
```

**Explain.** Orders 1001 and 1003 were handled at once. While the bad message was hidden after its first failure, the workers went on with the next one. It came back twice more. When somebody asked for it a fourth time, SQS saw the count and moved it aside.

Our code didn't move anything. It only failed and didn't delete. SQS did the counting.

**Apply.** Give every queue a dead-letter queue. Without one, a single bad message can keep your workers busy for days, until its retention period ends and it silently disappears.

**Check yourself 8.** The count goes up at every **receive**, not at every failure. What does that mean if your workers are often restarted while they hold messages?

### How many tries?

- **One** is almost never right. A short network problem would send good messages to the dead-letter queue.
- **Three to five** suits many workers. For a queue that is read by AWS Lambda, AWS recommends **at least five**, because throttling can use up tries.
- **Many** makes sense only if each try waits longer than the one before.

### Wait longer each time

If the email service has been down for ten minutes, trying every 30 seconds uses up all tries in two and a half. It also hits a struggling service again and again. It's better to wait longer after each failure. The receive count tells us which try this is, and the call from experiment 5 sets the waiting time:

```csharp
public static async Task RetryLaterAsync(IAmazonSQS sqs, string queueUrl, Message message)
{
    var attempt = int.Parse(message.Attributes["ApproximateReceiveCount"]);
    var delay = Math.Min(900, 30 * Math.Pow(2, attempt - 1));      // 30, 60, 120 ... 900 s
    var seconds = (int)(delay * (0.8 + Random.Shared.NextDouble() * 0.4));   // +/- 20%

    await sqs.ChangeMessageVisibilityAsync(queueUrl, message.ReceiptHandle, seconds);
}
```

The worker calls this in its error handling, instead of just letting the clock run out. The waits are 30 seconds, then 60, then 120, up to 15 minutes. This is called **exponential backoff**. The random part is there because a thousand messages that failed together shouldn't all come back in the same second. It's called **jitter**.

### Two kinds of failure

A good worker knows the difference between "not now" and "never":

- **Not now:** timeouts, a busy database, a service that is down. Let it come back.
- **Never:** broken JSON, an order that doesn't exist, a rule that says no. More tries are a waste. Some teams send these to the dead-letter queue themselves at once, together with the reason, and delete the original.

### Then what?

A dead-letter queue isn't a solution. It's a waiting room, and somebody must look into it. So you need three things:

1. **An alarm** as soon as it holds one message. Otherwise nobody will know.
2. **A way to see why.** The message itself doesn't contain the error. Write the message ID and the business key to your log with each failure.
3. **A way back.** After you have fixed the cause, SQS can move the messages back to the original queue. This is called a **redrive**. They return as new messages with new IDs, which is one more reason for your own business key. Start slowly, because it can move many messages at once.

**A trap with the second clock.** **Documented:** in a standard queue, the retention clock doesn't start again when a message moves to the dead-letter queue. If it spent three days in the main queue and the dead-letter queue keeps messages for four, you have **one** day to look at it. So give the dead-letter queue the maximum of 14 days.

## 8. When order matters

Until now, every message was a task of its own. But some belong together. Order 1001 is placed, then the address is changed, then it is shipped. If "shipped" is handled before "address changed", the parcel goes to the old address.

### Experiment 9: does a queue keep the order?

**Objective.** See what a failed message does to the order.

We send three messages about order 1001, one after the other. A single worker handles them. The second message fails once and is then fine, as often happens.

**Predict.** In which order is the work done?

**Observe.**

```text
  0.0 s  1001 placed: done
  0.0 s  1001 address changed: failed, will come back
  0.0 s  1001 shipped: done
  1.0 s  1001 address changed: done
```

**Explain.** The failed message was hidden, and the worker went on with the next one. That's exactly what we praised in experiment 8. Here it does harm: "shipped" was done a second before "address changed".

And this was the friendly case, with one worker and one failure. With several workers, two messages are handled at the same time, and the faster one finishes first. In addition, a normal SQS queue doesn't promise order at all. **Documented:** it only tries to keep it.

**Apply.** This kind of queue is called a **standard queue**. Use it when messages don't depend on each other, or when your worker can notice that a message is old. For example, give each change a version number, and ignore a change that is older than the one you have.

**Check yourself 9.** Would it help to use exactly one worker that handles exactly one message at a time?

### The idea: only some things need an order

Must **all** messages stay in order? The address change of order 1001 has nothing to do with order 1002. If everything had to wait in one line, a problem with one customer would stop the whole shop.

What we need is order **within one order**, and freedom between different orders. SQS has a second type of queue for that, called a **FIFO queue**. FIFO means "first in, first out". When you send a message, you say which line it belongs to:

```csharp
async Task SendAsync(int orderId, string what) =>
    await sqs.SendMessageAsync(new SendMessageRequest
    {
        QueueUrl = queueUrl,
        MessageBody = $"{orderId} {what}",
        MessageGroupId = $"order-{orderId}",             // keep these in order
        MessageDeduplicationId = $"{orderId}-{what}"     // only once
    });

await SendAsync(1001, "placed");
await SendAsync(1001, "address changed");
await SendAsync(1001, "shipped");
await SendAsync(1002, "placed");
await SendAsync(1002, "shipped");
```

The line is called a **message group**. On our kitchen rail, think of the table number: the dessert for table 5 must wait until the main course for table 5 is done, but table 6 doesn't care.

### Experiment 10: one line for each order

**Objective.** Repeat experiment 9 with a FIFO queue, together with a second order.

The code above sends three messages for order 1001 and two for order 1002. "1001 address changed" fails once, as before.

**Predict.** What happens to "1001 shipped" while "address changed" is waiting for its second try? And to order 1002?

**Observe.**

```text
  0.0 s  1001 placed: done
  0.0 s  1001 address changed: failed, will come back
  0.0 s  1002 placed: done
  0.0 s  1002 shipped: done
  1.0 s  1001 address changed: done
  1.0 s  1001 shipped: done
```

**Explain.** When "1001 address changed" failed, the whole group `order-1001` was **blocked**. As long as one message of a group is in flight, SQS doesn't hand out the next one of that group. So "1001 shipped" had to wait, and it was done in the right order a second later.

Order 1002 is another group, so it wasn't affected.

**Apply.** The message group is a design decision, and it has a price in both directions:

- **Groups that are too big** stop too much. If all messages use the group `orders`, one bad message stops the whole shop, and only one worker can work at a time.
- **Groups that are too small** don't protect the order you need.

The right group is the smallest thing whose steps depend on each other: one order, one customer, one bank account. The number of groups is also the limit for working in parallel. With six active groups, more than six workers have nothing to do.

**Check yourself 10.** A message in a FIFO queue is poisoned and there is no dead-letter queue. What happens to its group?

### Poison and order don't go together

Suppose the second of three messages can never succeed. After its last try, it goes to the dead-letter queue, and the third message is handled. The order is now broken, because the second is missing. **Documented:** AWS advises against a dead-letter queue when the exact order must never be broken.

So ask the business: is it worse to **stop** this order until a person looks at it, or to **continue** without one step? For a list of bank bookings, stop. For status emails, continue.

### Experiment 11: "exactly once", but of what?

**Objective.** Find out what FIFO queues really promise about duplicates.

In the code above, each message also has a **deduplication ID**. We send the same payment task twice with the same ID, as a producer does after a lost answer. Then we send it twice more, each time with a new random ID.

**Predict.** How many messages are in the queue after each step?

**Observe.**

```text
same ID sent twice:       1 message in the queue
plus two with new IDs:    3 messages in the queue
```

**Explain.** SQS recognised the second message by its ID and dropped it. **Documented:** it does this for **five minutes**, even if the first message has already been handled and deleted. With random IDs, SQS had no chance. It doesn't compare the meaning of messages, only their IDs.

**Apply.** AWS calls this "exactly-once processing", and the name leads many people to a wrong conclusion. It covers the third reason for duplicates, a producer that sends twice, and only within five minutes. It doesn't cover the first. If your worker charges the card and dies before the delete, the message comes back in a FIFO queue too.

So the rule from chapter 6 stays: **your worker must be safe to repeat, also with FIFO.**

**Check yourself 11.** Which deduplication ID would you choose for "charge order 1001", and what is wrong with the current time?

### Standard or FIFO?

| | Standard queue | FIFO queue |
| --- | --- | --- |
| Order | Tries, but doesn't promise | Kept within each message group |
| Repeated sends | Both are delivered | Dropped for five minutes, if the ID is the same |
| Delivered twice after a crash | Possible | Possible |
| Speed | Practically unlimited | Limited, but high if you turn on high throughput |
| Price | Lower | A little higher |
| One failing message | The others go on | Its group waits |

**Recommendation:** start with a standard queue and make your worker safe to repeat. Choose FIFO when you can name the thing that must stay in order. "It sounds safer" isn't a reason, because it adds a new way to get stuck.

### When one customer floods the queue

Here is a different problem that also uses groups. Our shop now serves many small companies, and they share one standard queue. One of them uploads 100,000 orders. The messages of all the others end up behind that mountain, and small companies wait for hours.

A FIFO queue would help, but we don't need an order. Since 2025, a **standard** queue can do this by itself. You add a `MessageGroupId`, for example the company's number, and change nothing else. SQS then notices that one group has far more messages in flight than the rest, and it prefers to hand out messages of the others. This is called a **fair queue**.

Note that the same field means two different things. In a FIFO queue, `MessageGroupId` **keeps an order**. In a standard queue, it only **shares fairly** and promises no order. We didn't test fair queues, because our simulator doesn't support them.

## 9. What happens inside

You can use SQS without this chapter. But a few strange effects only make sense when you know what is behind the simple picture.

### Many rails, not one

A single rail would be a single point of failure. So SQS stores several copies of every message on different machines. That's why your messages survive when a machine breaks. It also explains two things you may see:

- **A rare second delivery.** If one machine can't be reached while a message is deleted, its copy survives and may appear again.
- **An empty answer from a queue that isn't empty.** That one needs a closer look.

### Two ways to ask

When a worker asks for messages, SQS can do it in two ways.

**Short polling** asks only some of the machines and answers at once. If your three messages happen to be on the others, the answer is "nothing", although something is there. It's the default.

**Long polling** asks all machines. If nothing is there, it **waits** for up to 20 seconds, and answers as soon as a message arrives. You turn it on with one number:

```csharp
var response = await sqs.ReceiveMessageAsync(new ReceiveMessageRequest
{
    QueueUrl = queueUrl,
    WaitTimeSeconds = wait      // 0 = answer at once, up to 20 = wait for a message
});
```

### Experiment 12: the price of asking

**Objective.** Count how often a worker asks while the queue is empty.

We watch an empty queue for ten seconds in three ways: asking again at once, asking once a second, and asking with a wait of ten seconds.

**Predict.** Roughly how many requests does each one make?

**Observe.**

```text
ask again at once          3,566 requests in 10 seconds
ask once a second             10 requests in 10 seconds
ask and wait 10 seconds        1 requests in 10 seconds
```

**Explain.** The first worker did nothing useful 3,566 times. Our simulator runs on the same machine, so it answers very fast. In AWS, each answer takes longer, but the picture is the same. The third worker asked once and simply waited.

It isn't slower, either. If a message had arrived after four seconds, it would have been handed over at that moment. The worker that asks once a second would have found it up to a second later.

**Apply.** Use long polling with 20 seconds, always. You pay for every request, also for the ones that find nothing. The only thing to watch is that your HTTP timeout must be longer than the wait.

**Check yourself 12.** Your worker reads from three queues in one loop, one after the other, each with a 20-second wait. What goes wrong?

### Limits worth knowing

You don't need to learn all limits. These change how you design. All are **documented** values from December 2026:

| Limit | Value | Why it matters |
| --- | --- | --- |
| Size of a message | 1 MiB. It was 256 KiB until August 2025. | Larger content goes to S3 file storage, and the message holds its address |
| Messages in one request | 10 | Sending and deleting in groups of ten saves time and money |
| Retention | 60 seconds to 14 days, normally 4 days | It is a waiting room, not an archive |
| Delay before a message can be received | Up to 15 minutes | For longer delays, use a scheduler |
| Messages in flight, standard queue | About 120,000 | With slow workers, you can reach it |
| FIFO queue without high throughput | 300 calls a second for each action, or 3,000 messages in groups of ten | Turn on high throughput for more |

The number of **waiting** messages has no limit. A queue can hold millions.

The in-flight limit deserves a thought. If each message takes ten minutes, and you start 200 a second, you have 120,000 in flight at once. Then SQS stops handing out more. It isn't a common problem, but it is a hard one to recognise if you've never heard of it.

## 10. A worker for production

You know all the pieces. Now we put them together in .NET, in the way you would really run them.

### The complete worker

A `BackgroundService` is a class that runs beside or instead of a website for as long as the program lives:

```csharp
public class EmailWorker(
    IAmazonSQS sqs, IServiceScopeFactory scopes,
    IOptions<QueueOptions> options, ILogger<EmailWorker> log) : BackgroundService
{
    private readonly string _queueUrl = options.Value.EmailQueueUrl;

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                var response = await sqs.ReceiveMessageAsync(new ReceiveMessageRequest
                {
                    QueueUrl = _queueUrl,
                    MaxNumberOfMessages = 10,
                    WaitTimeSeconds = 20
                }, stop);

                await Task.WhenAll((response.Messages ?? []).Select(HandleAsync));
            }
            catch (Exception ex) when (!stop.IsCancellationRequested)
            {
                log.LogError(ex, "Receiving failed. Trying again soon");
                await Task.Delay(TimeSpan.FromSeconds(5), stop);
            }
        }
    }
```

That was the asking. The second half of the same class handles one message:

```csharp
private async Task HandleAsync(Message message)
{
    try
    {
        await using var scope = scopes.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<EmailHandler>();
        var order = JsonSerializer.Deserialize<OrderPlaced>(message.Body)!;

        await handler.HandleAsync(order);
        await sqs.DeleteMessageAsync(_queueUrl, message.ReceiptHandle);
    }
    catch (Exception ex)
    {
        // Not deleted, so it comes back after the visibility timeout
        log.LogError(ex, "Message {MessageId} failed", message.MessageId);
    }
}
```

Every part answers a question from an earlier chapter:

- **`WaitTimeSeconds = 20`** is long polling (chapter 9).
- **`response.Messages ?? []`** protects against a trap. In version 4 of the AWS library for .NET, an empty result is `null`, not an empty list. Without this, your worker crashes the first time the queue is empty. We tried it and got a `NullReferenceException`.
- **The delete comes after the work,** and only if the work succeeded (chapter 3).
- **An error in one message is caught inside `HandleAsync`,** so it doesn't stop the other nine. The failed message isn't deleted, so it comes back (chapter 7).
- **An error while receiving** leads to a short pause. Without it, a wrong setting would make the loop spin thousands of times a second.
- **Each message gets its own scope.** The worker lives as long as the program, but things such as a database context must live only for one message. The guide on [dependency injection](../dotnet/dependency-injection.md) explains why.

### Stopping without losing work

Servers restart all the time, so stopping is a normal event, not an emergency. When .NET asks the worker to stop, it should finish what it has and take nothing new. We ran the worker with three messages, two good and one that fails, and stopped it after 0.8 seconds:

```text
  0.0 s  order 1001: sending
  0.0 s  order 1002: sending
  0.0 s  order 1003: sending
  0.8 s  the host is told to stop
  2.0 s  order 1002: sent
  2.0 s  order 1001: sent
  2.0 s  the host has stopped
  2.1 s  visible 0, hidden 1
```

The two emails were finished and deleted, although the stop came in the middle. That works because `stop` is given to `ReceiveMessageAsync` and **not** to the handler. Passing it to the handler would cancel an email halfway.

The failed message is still hidden and will come back later. Nothing was lost.

By default, .NET waits 30 seconds and then ends the program anyway. The platform has its own limit, too. If your work takes longer, raise both. A message that was cut off will simply come back.

### Ten at a time

Our worker receives up to ten messages and handles them together. Two details are easy to miss.

**All ten clocks start at the same moment.** If you handle them one after the other, the last one has waited for the first nine. With 5 seconds each, the tenth finishes after 50 seconds. A timeout of 30 is then too short, although no single message is slow.

**The slowest one sets the pace.** `Task.WhenAll` waits for all ten before the loop asks for more. If one takes a minute, nine places are empty for almost a minute. For very uneven work, use a design that starts a new message as soon as a place is free.

### Do I have to write all this myself?

No. Libraries such as `AWS.Messaging` from AWS, MassTransit and NServiceBus do much of it. **Recommendation:** use one in a real project, but only after you could have written the worker above. When something goes wrong at night, you need to know what it does for you.

### A batch can half succeed

When you send or delete several messages in one call, SQS decides for each one separately. Here, the second entry asks for a delay that isn't allowed:

```csharp
var response = await sqs.SendMessageBatchAsync(new SendMessageBatchRequest
{
    QueueUrl = queueUrl,
    Entries =
    [
        new("a", "order 1001"),
        new("b", "order 1002") { DelaySeconds = 3600 },    // the maximum is 900
        new("c", "order 1003")
    ]
});

Console.WriteLine($"HTTP {(int)response.HttpStatusCode}, " +
    $"sent: {response.Successful?.Count ?? 0}, failed: {response.Failed?.Count ?? 0}");
```

```text
HTTP 200, sent: 2, failed: 1
b: InvalidParameterValue
```

The call returned a normal HTTP 200, and **no exception was thrown**. If you don't look at `Failed`, order 1002 is lost without a trace. This is one of the quietest ways to lose data with SQS. Always check `Failed`, and send those entries again.

### What belongs in a message?

A message is a contract between two programs that may be released at different times. Some habits save a lot of trouble:

- **Say what happened, with IDs.** `{"OrderId": 1001}` is often enough, and the worker reads the rest. Then it always sees the latest data.
- **Or include what the worker needs,** if it shouldn't have to ask back. Then the data is a picture of that moment and may be old. Both are valid. Choose on purpose.
- **Only add fields.** Old messages may still be in the queue when the new worker starts, and new messages may arrive before the old worker stops. If you rename a field, both will fail.
- **Include a business key and a correlation ID.** The first makes repeats harmless. The second is a number that follows one customer action through all systems, so that you can find everything that belongs to it in the logs.
- **Keep personal data out if you can.** Messages end up in dead-letter queues, logs and screenshots.

## 11. SQS with AWS Lambda

Our worker runs all day, even when there is nothing to do. **AWS Lambda** runs your code only when it is needed. You upload a function, and AWS starts copies of it and stops them again. SQS and Lambda are used together so often that you should know the pair well.

### Who asks the queue now?

SQS still doesn't call anyone. Instead, Lambda runs the asking for you. AWS calls this connection an **event source mapping**. It polls the queue, hands your function a group of messages and, if your function ends without an error, **deletes them for you**.

So your code contains no receive and no delete. This is convenient, and it leads straight to the next trap.

### Experiment 13: one bad apple

**Objective.** See what happens to a whole group when one message fails.

Five payments arrive together. The third one can't succeed. In the first version, our function just throws an error at that point. In the second, it handles every message and reports which ones failed:

```csharp
public class PaymentFunction(IPayments payments)
{
    public async Task<SQSBatchResponse> Handle(SQSEvent batch, ILambdaContext context)
    {
        var failed = new List<SQSBatchResponse.BatchItemFailure>();

        foreach (var record in batch.Records)
        {
            try
            {
                await payments.ProcessAsync(record.Body);
            }
            catch (Exception ex)
            {
                context.Logger.LogError(ex, "Message {MessageId} failed", record.MessageId);
                failed.Add(new() { ItemIdentifier = record.MessageId });
            }
        }

        return new SQSBatchResponse(failed);     // these come back, the others are deleted
    }
}
```

**Predict.** In the first version, which messages will come back? What happens to orders 1001 and 1002, which were fine?

**Observe.** We run each version for two rounds. (Our small test program plays the part of Lambda.)

```text
[throws when one fails]
  batch 1: 5 received, 2 processed, 5 will come back
  batch 2: 5 received, 2 processed, 5 will come back
  processed more than once: order 1001, order 1002
[reports failed messages]
  batch 1: 5 received, 4 processed, 1 will come back
  batch 2: 1 received, 0 processed, 1 will come back
  processed more than once: none
```

**Explain.** Without a report, Lambda knows only "it worked" or "it didn't". One error means that **all five** come back. Orders 1001 and 1002 were processed in both rounds, so customers were charged twice. And something else is hidden in these numbers: only two were processed each time. Orders 1004 and 1005 came after the bad one, so they were **never reached**. In the end, all five would land in the dead-letter queue, four of them without having done anything wrong.

In the second version, four were processed and only the bad one came back.

**Apply.** Turn on this feature, called **partial batch responses**, for every function that reads from SQS. It needs two things: the setting, and a function that returns the list. If you turn on the setting but catch and forget the errors, Lambda believes that everything was fine and **deletes the failed messages**.

For a FIFO queue, stop at the first failure and report that message and all the ones after it. Otherwise you break the order.

**Check yourself 13.** The function runs out of time after three of five messages. It never returns a list. What comes back?

### The settings that belong together

```ts
paymentFunction.addEventSource(new SqsEventSource(payments, {
  batchSize: 10,
  maxConcurrency: 20,               // at most 20 copies, to protect the database
  reportBatchItemFailures: true,    // only the failed messages come back
}));
```

(This is the AWS Cloud Development Kit, which describes cloud resources in code.)

Three numbers depend on each other:

- **The visibility timeout of the queue** should be at least **six times** the time limit of the function. **Documented:** this leaves room for Lambda to try again when it is throttled.
- **`maxReceiveCount`** should be at least 5.
- **`maxConcurrency`** limits how many copies run for this queue.

The last one protects everything behind your function. Lambda starts with five copies and can add 300 more each minute, up to 1,250. Your database can't grow like that. A sudden wave of messages becomes a sudden wave of database connections. With a limit of 20, the messages just wait a little longer, and waiting is what a queue is good at.

You may see an older way: giving the function a small **reserved concurrency**. It limits the copies, too, but the polling part doesn't know about it. It keeps taking messages that can't be processed. They are throttled, their receive count goes up, and healthy messages can end in the dead-letter queue. `maxConcurrency` doesn't have this problem, because it takes fewer messages in the first place.

### Lambda or your own worker?

| | Lambda | Your own worker |
| --- | --- | --- |
| Good for | Uneven traffic, short work | Steady traffic, long work |
| Time limit for one run | 30 minutes | None |
| Nothing to do | Costs almost nothing | Still costs money |
| Control over parallel work | A number to set | Full control |
| You look after | Only your code | The program and where it runs |

## 12. Running it

A queue is very good at hiding problems. When a worker is broken, the website looks perfect and customers see no error. Messages simply wait. So a queue without monitoring is like a kitchen with the door closed.

### The one number to watch

Is a queue with 10,000 waiting messages in trouble? You can't know. If the workers handle 5,000 a second, it's two seconds of work. With 10 messages in the queue, the first of which has waited since yesterday, you **are** in trouble.

So don't look first at how many are waiting. Look at **how long the oldest one has waited**. That is what the customer feels.

| Metric | What it tells you | Alarm |
| --- | --- | --- |
| `ApproximateAgeOfOldestMessage` | How far behind you are | Yes, when it's longer than the business accepts |
| Messages visible in the **dead-letter queue** | Something failed for good | Yes, at 1 |
| `ApproximateNumberOfMessagesVisible` | How much is waiting | Useful for adding workers |
| `ApproximateNumberOfMessagesNotVisible` | How much is in flight | If it grows without end, workers don't delete |
| `NumberOfMessagesReceived` compared with `NumberOfMessagesDeleted` | Many more received than deleted means many failures | Helpful when you investigate |

**One detail for experts.** **Documented:** in a standard queue, a message that has been received three times or more without being deleted no longer counts for the age of the oldest message. So a poison message can hide from exactly the alarm that you trust. The alarm on the dead-letter queue covers this gap, so you need both.

### Experiment 14: how many workers?

**Objective.** See what more workers do to a pile of messages.

200 messages are waiting, and each takes about 0.1 seconds. We empty the queue with 1, 4 and 16 workers.

**Predict.** One worker needs about 20 seconds. How long do 4 and 16 need?

**Observe.**

```text
 1 worker(s): empty after 22.4 s
 4 worker(s): empty after  5.6 s
16 worker(s): empty after  2.0 s
```

**Explain.** Four workers were four times as fast. Sixteen were eleven times as fast, not sixteen, because asking for messages and deleting them also takes time, and at the end some workers find nothing.

Behind this is a formula that is worth remembering:

> Workers needed = messages per second × seconds for each message

If 50 orders arrive each second and each takes 0.4 seconds, you need 20 workers just to keep up. With 19, the queue grows forever. With 25, you have some reserve to catch up after a busy hour:

> Time to catch up = messages waiting ÷ (messages handled per second − messages arriving per second)

With 25 workers, you handle 62.5 a second. That's 12.5 more than arrive. A pile of 45,000 messages is gone after one hour.

**Apply.** To add workers automatically, decide how long a message may wait, and work out how many each worker can handle in that time. If one minute is acceptable and each message takes 0.4 seconds, one worker can have 150 messages waiting. Add workers when there are more than 150 for each.

And ask what is **behind** the workers. If all of them use one database, sixteen workers may only move the traffic jam from the queue to the database.

**Check yourself 14.** The queue grows every day between 9 and 11 and is empty by noon. Do you need more workers?

### What it costs

You pay for **requests**, not for messages. One message needs at least three: send, receive and delete. Take ten million orders a month, at a price of about 0.40 US dollars for a million requests:

| How you do it | Requests | About |
| --- | --- | --- |
| One message in each call | 30 million | 12 dollars |
| Ten messages in each call | 3 million | 1.20 dollars |

Two things can change this a lot. First, a request larger than 64 KiB counts as several, one for each 64 KiB that begins. Second, there are empty requests. A worker with short polling that asks 100 times a second makes about 259 million requests a month, which is around 100 dollars for finding nothing. With long polling, it is a few cents.

The price is an assumption from December 2026. FIFO queues cost a little more, and fair queues add a small amount. Check the current price for your Region.

### Who may do what

Three simple rules cover most needs:

1. **The producer may only send. The worker may only receive, delete and extend.** If somebody breaks into the website, they can't read or empty the queue.
2. **No access keys in the code.** Programs get a role that gives them short-lived access.
3. **Only encrypted connections.** New queues encrypt stored messages by default. For the connection, a rule in the queue can refuse everything that isn't HTTPS.

Here is our email queue with its dead-letter queue, its alarms and its permissions:

```ts
const orders = new sns.Topic(this, 'OrderPlaced');

const deadLetters = new sqs.Queue(this, 'EmailDeadLetters', {
  retentionPeriod: Duration.days(14),
  enforceSSL: true,
});

const emails = new sqs.Queue(this, 'Emails', {
  visibilityTimeout: Duration.minutes(2),
  retentionPeriod: Duration.days(4),
  receiveMessageWaitTime: Duration.seconds(20),        // long polling for everyone
  deadLetterQueue: { queue: deadLetters, maxReceiveCount: 5 },
  enforceSSL: true,
});

orders.addSubscription(new SqsSubscription(emails, { rawMessageDelivery: true }));
emails.grantConsumeMessages(worker);                   // receive, delete, change visibility

new cw.Alarm(this, 'EmailsAreLate', {
  metric: emails.metricApproximateAgeOfOldestMessage({ period: Duration.minutes(1) }),
  threshold: 600,                                      // seconds
  evaluationPeriods: 3,
});

new cw.Alarm(this, 'EmailsFailed', {
  metric: deadLetters.metricApproximateNumberOfMessagesVisible({
    period: Duration.minutes(1),
  }),
  threshold: 1,
  evaluationPeriods: 1,
});
```

`grantConsumeMessages` writes the worker's permissions for you, and `enforceSSL` adds the rule for encrypted connections. The first line, the **topic**, belongs to the next question: what if several parts of the shop want to know about the same order?

## 13. Nine problems from production

Each of these happens in real systems. They are described the way you would meet them: first what you see, and then what is behind it. The mechanism of most of them was in an experiment. Here you learn to recognise them from the outside.

### Problem 1: customers get the same email twice

**What you see.** A few customers complain about double emails, mostly in the afternoon, when traffic is high. The logs show only successful work.

**What happens.** In the afternoon, the email service is slower, and some messages take longer than the visibility timeout. A second worker takes them (experiment 4).

**How to confirm it.** Log the message ID and the receive count at the start and the end of each message. If the same ID starts twice and both finish, this is it. Compare the slowest processing times with the timeout.

**The fix.** Raise the timeout, or use a heartbeat. Then make the worker safe to repeat, because the timeout was only one of four reasons for duplicates.

**The trade-off.** With a longer timeout, a message waits longer after a real crash.

### Problem 2: orders that vanish without an error

**What you see.** Every few days, one order has no confirmation email. There is no error, no failed message, nothing in the dead-letter queue.

**The code.** The shop sends messages in groups of ten with `SendMessageBatch`.

**What happens.** Sometimes one entry of a group is refused. The call still returns normally, and nobody looks at the `Failed` list (chapter 10).

**How to confirm it.** Search for every use of a batch call, and check whether the result is used. Compare the number of orders with the metric `NumberOfMessagesSent`.

**The fix.** Check `Failed` after every batch, and send those entries again with a short pause. Add an alarm for entries that still fail.

**The trade-off.** A little more code. A small helper method, used everywhere, keeps it in one place.

### Problem 3: the order exists, but nobody heard about it

**What you see.** An order is in the database, but no stock was reserved, no email was sent, and there never was a message.

**The code.** The shop saves the order and then sends the message.

**What happens.** The program stopped, or the network failed, exactly between the two. It's the same gap as in experiment 6, but on the producer's side. Sending first and saving second only turns the problem around: then there may be a message for an order that doesn't exist.

**The fix.** The **outbox pattern**. Chapter 14 explains it.

**The trade-off.** One more table and one more small program.

### Problem 4: a wave takes the database down

**What you see.** After a marketing email, the database reaches its maximum number of connections. The website fails, too, although the website itself is not very busy.

**What happens.** Thousands of messages arrived. Lambda did its job and started more and more copies. Each opened a connection. The queue should have protected the database, but nobody limited the number of workers.

**How to confirm it.** Put three lines in one graph: messages waiting, copies running, and database connections. They rise together.

**The fix.** Set `maxConcurrency`. Choose the number from what the database can take, not from how fast you'd like to be.

**The trade-off.** The messages wait longer. That's the purpose of a queue, but check that the longest wait is still acceptable.

### Problem 5: healthy messages in the dead-letter queue

**What you see.** Dozens of messages arrive in the dead-letter queue. You try some by hand, and they work without any problem.

**What happens.** There are three usual reasons. The first is a function without partial batch responses: one bad message pulls nine good ones down with it (experiment 13). The second is a service that was down longer than all tries together. The third is that messages were received but never handled, because workers were restarted or throttled. The receive count goes up at every receive, not at every failure.

**How to confirm it.** Look at the time. If many arrived within a few minutes, something **outside** was broken. If they arrive in groups with one bad message among them, it's the batch.

**The fix.** Turn on partial batch responses, wait longer between tries, and allow at least five. Then move the messages back with a redrive.

**The trade-off.** More tries mean that a truly bad message uses your workers a little longer.

### Problem 6: one customer blocks everything

**What you see.** Since this morning, nothing has been processed. The workers are healthy and have nothing to do, but the queue is long.

**The code.** A FIFO queue in which every message has the same message group, for example `orders`.

**What happens.** One message fails again and again. Its group is blocked, and the group contains everything (chapter 8).

**How to confirm it.** Look at which group IDs are waiting. A single one explains it.

**The fix.** For now, fix or remove the bad message. Then use a smaller group, such as one for each order. Messages that are already in the queue keep their old group, so plan the change.

**The trade-off.** Order between different customers is no longer kept. Usually, nobody needed it.

### Problem 7: the dead-letter queue is empty when you finally look

**What you see.** On Monday, the alarm says that a message failed on Friday. You open the dead-letter queue, and there is nothing in it.

**What happens.** The dead-letter queue had the normal retention of four days. The message had already spent more than a day in the main queue, and the clock didn't start again (chapter 7).

**How to confirm it.** Compare the time when the message was **first sent** with the retention of the dead-letter queue.

**The fix.** Give every dead-letter queue 14 days. If failed messages must never be lost, copy them to storage as soon as they arrive.

**The trade-off.** None worth mentioning. Fourteen days cost almost nothing.

### Problem 8: a deleted worker that still works

**What you see.** After a release, some messages are handled in the old way. Customers get the old email text.

**What happens.** An old version of the worker is still running somewhere: on a forgotten server, in a test environment, or on a developer's laptop that is connected to the real queue. SQS gives each message to whoever asks first. It doesn't know which worker is the right one.

**How to confirm it.** Write the version and the machine name to the log. Or stop all known workers for a moment. If messages still disappear, somebody else is taking them.

**The fix.** Separate accounts for testing and production, and a permission to receive that only the production role has.

**The trade-off.** Developers can't quickly try something on the real queue. That is a benefit.

### Problem 9: "the queue is slow"

**What you see.** A message is handled ten seconds after it was sent, although the workers have nothing to do.

**What happens.** SQS itself needs only milliseconds. Look for a pause in the loop (`Task.Delay(10000)`), for a delay setting on the queue, for short polling with long pauses, or for one loop that reads several queues one after the other.

**How to confirm it.** Compare three times: when the message was sent, when it was first received, and when the work was finished. SQS gives you the first two as `SentTimestamp` and `ApproximateFirstReceiveTimestamp`. Then you know which part is slow.

**The fix.** Long polling with 20 seconds, no pause, and one loop for each queue.

**The trade-off.** None.

### From symptom to cause

| What you see | Think of first |
| --- | --- |
| The same work is done twice | Timeout too short (1), a crash, or a producer that sends again |
| A task never happens, no error | An ignored `Failed` list (2), a crash before sending (3), or retention |
| Many good messages in the dead-letter queue | A batch that fails as a whole, or an outage (5) |
| Long queue, workers with nothing to do | One blocked FIFO group (6) |
| Long queue, busy workers | Too few workers, or something slow behind them |
| Messages in flight keep growing | Workers that don't delete |
| The oldest message gets older, the count stays small | A message that keeps failing, or very few workers |
| Empty answers although messages exist | Short polling, or they are in flight |
| The database fails when the queue is long | No limit on workers (4) |

## 14. Architecture and design

So far we asked, "How do I use a queue correctly?" An architect asks two other things: "Should there be a queue here at all?" and "What does the whole system look like when parts of it are late, repeated or down?"

### What a queue gives, and what it takes

A queue gives you three things. The producer doesn't wait for the consumer. A wave of work becomes a steady stream. And when the consumer is down, nothing is lost.

It takes something in return, and that part is often forgotten:

- **The answer comes later.** You can't tell the customer "Your payment was accepted" if the payment is still in a queue. You can only say, "We're working on it." The screens, the emails and the support team must be ready for that.
- **The system is sometimes between two states.** The order exists, and the stock isn't reserved yet. This is called **eventual consistency**. Somebody must decide what customers see during that time.
- **Errors move.** Without a queue, an error appears on the customer's screen. With a queue, it appears in a dead-letter queue at three in the morning.
- **It's harder to follow.** One click becomes five programs. Without a correlation ID, you can't put the story together.

### When not to use one

**Recommendation:** ask, "Does the caller need the result to continue?" If yes, a direct call is simpler and more honest. A login, a price or a search result doesn't belong in a queue. Building an answer channel through a second queue is possible, but it's usually a sign that the call should have been direct.

Also stay away from a queue when the work is fast and reliable and belongs in the same database transaction. Reserving the stock may be such a case. If orders and stock are in one database, one transaction is better than any queue. A queue is for borders: between systems, between teams, and between fast and slow.

### Save and send: the outbox

Problem 3 showed a gap: the order is saved, and the program dies before it sends the message. A database and a queue can't share a transaction. So we use a trick. We write the message **into the database**, together with the order:

```mermaid
sequenceDiagram
    participant S as Shop
    participant D as Database
    participant P as Outbox sender
    participant Q as SQS
    Note over S,D: one transaction
    S->>D: insert the order
    S->>D: insert the message into the Outbox table
    Note over S: answers the customer
    loop every second
        P->>D: read messages that aren't sent yet
        P->>Q: send
        P->>D: mark as sent
    end
```

*The order and the promise to tell others are saved together, or not at all.*

The table is called an **outbox**, like a tray for letters that somebody will take to the post. A small program reads it and sends the messages.

Look closely, and you'll see that this program has the same gap: it can send and then die before it marks the message as sent. Then it sends again. But that's fine, because we know what to do with a repeated message. We turned "maybe never" into "maybe twice", and "maybe twice" is the problem we have already solved.

This is a good example of how these designs work in general. You don't remove uncertainty. You move it to a place where you can handle it.

### One event, several listeners

Every order must reach the email, the stock and the payment. The shop could send three messages to three queues. But then the shop must know all of them, and each new listener means a change in the shop.

It's better to announce once: "Order 1001 was placed." **Amazon SNS** (Simple Notification Service) does that. You publish to a **topic**, and every subscriber gets a copy. Give each subscriber its **own queue**:

```mermaid
flowchart TD
    S["Shop: order 1001 was placed"] --> T["Topic (SNS)"]
    T --> Q1["Email queue"] --> W1["Email worker"]
    T --> Q2["Stock queue"] --> W2["Stock worker"]
    T --> Q3["Payment queue"] --> W3["Payment worker"]
```

*One queue for each listener. If the email worker is down, only the email queue grows.*

Why the queues in between? A topic doesn't keep messages. If a subscriber is down, SNS tries for a while and then gives up. A queue waits. And why not one common queue for all three? Because each message is handled by **one** worker. The email worker would take messages that the payment worker needs.

**A small trap.** By default, SNS puts your message into an envelope with extra fields. We published `{"OrderId":1001}`, and the queue received this (long values shortened):

```text
{
  "Type": "Notification",
  "MessageId": "f341044f-...",
  "TopicArn": "...",
  "Message": "{\"OrderId\":1001}",
  "Timestamp": "2026-12-23T18:35:47.193Z",
  "Signature": "..."
}
```

A worker that expects `OrderId` at the top finds nothing. Turn on **raw message delivery**, as in our infrastructure code, or unpack the envelope.

### SQS and its neighbours

| | What it is | Messages are kept | Choose it when |
| --- | --- | --- | --- |
| **SQS** | A rail of tasks. Each is done by one worker. | Until deleted, 14 days at most | Work must be done |
| **SNS** | A loudspeaker. Everyone who listens gets a copy. | No | Several systems want the same news, fast |
| **EventBridge** | A mail room with rules. It looks inside and decides who gets it. | With an archive, or on the new event bus of 2026 (1 to 365 days) | Many kinds of events, other accounts, outside services |
| **Kinesis, Kafka** | A diary. Everyone reads it at their own page. | For days or longer, also after reading | You need the history, a strict order at high volume, or several readers who can go back |

The last row is the one people confuse with a queue. In a queue, a message disappears when it is done. In a **stream**, reading changes nothing. A new system can start reading last week's events. If you need to replay old events, a queue is the wrong tool.

### Who owns the queue?

**Recommendation:** the **consumer** owns its queue, its dead-letter queue and its alarms, because the consumer is the one who must act when something is stuck. The **producer** owns the topic and the shape of the message, and promises not to break it.

So a team that wants to listen creates its own queue and subscribes. The producer's team doesn't have to do anything.

### Plan for the day it goes wrong

Before a queue goes live, three questions should have an answer:

1. **How long may a message wait?** This number decides the alarm, the number of workers and the retention.
2. **What happens after an outage of four hours?** All the messages arrive at once. Can the workers catch up, and can the systems behind them take it? Use the formula from chapter 12.
3. **Is old work still useful?** After a day, a "your parcel arrives today" message is worse than none. Let the worker check the age and drop what is too old, on purpose and with a log entry.

### Good habits that keep themselves

Rules in a document are soon forgotten. Use a shared template that creates every queue **together** with its dead-letter queue and both alarms. And in your automated tests, deliver every message **twice** and check that the result is the same. It finds the most expensive bug in this guide.

## 15. Preparing for the interview

### What to study, and how deeply

This table sorts the topics in two ways. **Depth:** **L1** means you can look it up, **L2** means you can explain and use it, and **L3** means you know what happens inside and can find errors. **Priority:** **P1** is critical in an interview, **P2** is important, and **P3** is a bonus.

| Topic | Chapter | Depth | Priority |
| --- | --- | --- | --- |
| Why and when to use a queue | 1, 14 | L3 | P1 |
| Receive, hide, delete | 3, 4 | L3 | P1 |
| Visibility timeout and heartbeat | 5 | L3 | P1 |
| At-least-once delivery and idempotency | 6 | L3 | P1 |
| Retries, backoff and dead-letter queues | 7 | L3 | P1 |
| Standard and FIFO, message groups | 8 | L3 | P1 |
| Outbox pattern | 14 | L3 | P1 |
| SQS with Lambda, partial batches | 11 | L3 | P1 |
| SQS, SNS, EventBridge and streams compared | 14 | L2 | P1 |
| Monitoring, and how many workers | 12 | L2 | P2 |
| Batches and what can half fail | 10 | L2 | P2 |
| Long polling and cost | 9, 12 | L2 | P2 |
| Permissions and encryption | 12 | L2 | P2 |
| Fair queues | 8 | L1 | P3 |
| Exact limits | 9 | L1 | P3 |

If you have one evening, read chapters 5, 6 and 7 and do their experiments. Most hard questions about queues are really questions about these three.

### What interviewers are really testing

**Duplicates.** They want to know whether you have understood that no setting makes them go away.

| Answer | What it shows |
| --- | --- |
| Basic | "SQS can deliver twice, so I use FIFO" |
| Senior | Names several reasons for duplicates, explains why FIFO doesn't cover a crash, and uses a business key with a unique constraint or an idempotency key |
| Staff or principal | Decides for each task which mistake is cheaper, tests repeats automatically, and makes it a standard for all teams |

**The visibility timeout.** They want to know whether you can think in time, and not only in steps.

| Answer | What it shows |
| --- | --- |
| Basic | "The message is hidden for 30 seconds" |
| Senior | Weighs too short against too long, includes batches and slow days, and knows the heartbeat |
| Staff or principal | Connects it to retries, the Lambda time limit and how long the business can wait after a crash |

**Failure.** They want to know whether you have run such a system.

| Answer | What it shows |
| --- | --- |
| Basic | "Failed messages go to a dead-letter queue" |
| Senior | Separates "not now" from "never", waits longer each time, sets an alarm, and knows how messages get back |
| Staff or principal | Asks who owns the failed messages, what an outage of hours does to the systems behind the queue, and whether old work is still useful |

**Design.** They want to know whether you use a queue for a reason.

| Answer | What it shows |
| --- | --- |
| Basic | "Queues decouple services" |
| Senior | Says what it costs: later answers, unclear states and harder debugging. Knows the outbox. |
| Staff or principal | Says when a direct call or one transaction is better, and who owns queue, topic and message |

### Questions to practise

These have no answers here on purpose. Say yours aloud, then compare it with the chapter.

1. What exactly happens between `ReceiveMessage` and `DeleteMessage`?
2. How do you choose a visibility timeout for work that takes between two seconds and ten minutes?
3. Your worker is safe to repeat because it stores the message ID. Is it?
4. A FIFO queue promises "exactly once". Can a customer still be charged twice?
5. How do you choose a message group? What goes wrong if it's too large?
6. Why is the age of the oldest message a better alarm than the number of messages? When does it lie to you?
7. One message in a batch of ten fails in Lambda. What happens to the other nine?
8. Your database and your queue must both be updated. How do you do it?
9. When would you choose a stream such as Kafka instead of SQS?
10. A colleague wants a queue between the login page and the user database. What do you say?

### Scenarios for a longer conversation

Take five to ten minutes for each, and ask questions first.

1. **The sale.** Next Friday, the shop expects 50 times its normal traffic for one hour. Orders go through SQS to a database that is already 60% busy. What do you check, change and measure before Friday?
2. **The double charge.** On Monday, 40 customers report that they were charged twice on Saturday evening. You have the logs, the metrics and a FIFO queue that "can't do that". Find the cause and stop it.
3. **The slow partner.** A delivery company's system accepts only five requests a second and is down for an hour each night. Design the connection. What does the shop show the customer in the meantime?
4. **The old system.** A ten-year-old application sends emails directly from 60 places in the code. You want to bring in a queue without stopping development. Where do you begin, and how do you know that nothing is lost?

### You are ready when you can

- Draw the life of a message and mark the two places where a crash causes a repeat.
- Name four reasons for duplicates, and say which of them FIFO prevents.
- Work out the number of workers and the time to catch up, on paper.
- Write a worker loop from memory, with the delete in the right place.
- Say what you would look at first when a queue is long, and why.
- Tell one true story about a message that was lost or handled twice. If you have none, run experiment 6 yourself first.

## 16. Answers to the check questions

1. **No.** The customer would still wait three seconds. And if saving fails, they'd have a confirmation for an order that doesn't exist.
2. **No.** Each list lives in the memory of one server. The others can't see it.
3. **Safety after a crash.** If the worker dies during the work, the message is already gone, and nobody will ever do it.
4. **They come back too early.** All ten clocks start together. After 30 seconds, six are done at best. The others become visible while your worker is still going to handle them, so they're done twice.
5. **The message stays hidden** for up to 12 hours, although nothing is happening. So give the work its own time limit, and stop the heartbeat with it.
6. **No.** The worker can simply delete again. Deleting a message that is already gone does no harm. If it doesn't try again, the message comes back once, and the unique key catches it.
7. The next worker finds the claim, thinks the work is done and deletes the message. **The customer is never charged.** That's why the claim must be in the same transaction as the work, or the other system must recognise the key.
8. **Good messages can reach the limit** without ever having failed. So don't set it too low, and let workers finish what they have before they stop.
9. **It helps, but it isn't enough.** A failed message is hidden and is overtaken by the next one, as in the experiment. And a standard queue doesn't promise the order in the first place.
10. **It is blocked** until the message is deleted or its retention period ends. Everything behind it in the same group waits. The other groups continue.
11. Something that is the same at every try, such as `charge-1001`. **The current time is different at each try,** so SQS can't recognise the repeat.
12. **Messages in the second and third queue wait** while the loop waits for the first, for up to 40 seconds. Use one loop for each queue.
13. **All five.** Without an answer, Lambda treats the whole batch as failed. The three that were done will be done again.
14. **Not necessarily.** If the work may wait until noon, everything is fine, and the queue is doing its job. Add workers only if the wait is longer than the business accepts.

## 17. Quick revision

### The ideas that explain the rest

1. **Receiving hides a message. Only deleting removes it.**
2. **SQS never calls you.** Your worker asks, so it decides how much it takes.
3. **The clock knows nothing about your work.** Make it longer than the work, or keep resetting it.
4. **Work and delete are two steps.** Something can always happen between them, so every message can arrive twice.
5. **Recognise a task by its business key,** never by the message ID.
6. **The claim and the work belong in one transaction.**
7. **Order costs freedom.** A blocked group waits, so keep groups small.
8. **Watch the age, not the number.** And put an alarm on the dead-letter queue.
9. **A queue moves problems in time.** It doesn't remove them, and it hides them well.

### Settings to start with

These are **recommendations** for a first version. Measure and adjust.

| Setting | Start with | Because |
| --- | --- | --- |
| Visibility timeout, own worker | Several times the normal duration | Slow days happen |
| Visibility timeout, Lambda | Six times the function's time limit | AWS recommends it |
| Waiting time for a receive | 20 seconds | Fewer empty requests, faster pick-up |
| Tries before the dead-letter queue | 5 | Short outages shouldn't lose good messages |
| Retention, main queue | 4 to 14 days | Longer than a long holiday |
| Retention, dead-letter queue | 14 days | The clock isn't restarted |
| Alarm on the dead-letter queue | 1 message | Nobody looks by chance |

### If you want to

| Goal | Use |
| --- | --- |
| Handle work that takes very different times | A short timeout with a heartbeat |
| Try again later, not at once | `ChangeMessageVisibility` with a growing delay |
| Keep steps in order | A FIFO queue with a small message group |
| Stop one customer from blocking others | A fair queue: a standard queue with a message group ID |
| Tell several systems about one event | A topic (SNS) with one queue for each listener |
| Save data and send a message safely | The outbox pattern |
| Protect the database behind Lambda | `maxConcurrency` |
| Keep nine good messages when one fails | Partial batch responses |
| Send something larger than 1 MiB | Put it in S3 and send its address |
| Replay old events | A stream, not a queue |

## 18. Sources

**AWS documentation**

- [Visibility timeout](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-visibility-timeout.html)
- [At-least-once delivery](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/standard-queues-at-least-once-delivery.html)
- [Dead-letter queues](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-dead-letter-queues.html) and [moving messages back](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-configure-dead-letter-queue-redrive.html)
- [How FIFO queues deliver](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/FIFO-queues-understanding-logic.html) and [the deduplication ID](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/using-messagededuplicationid-property.html)
- [Fair queues](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-fair-queues.html)
- [Short and long polling](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-short-and-long-polling.html)
- [Message limits](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/quotas-messages.html) and [queue limits](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/quotas-queues.html)
- [Metrics](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-available-cloudwatch-metrics.html)
- [Security](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-security-best-practices.html)
- [Lambda: settings](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-configure.html), [scaling](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-scaling.html) and [errors](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-errorhandling.html)
- [Prices](https://aws.amazon.com/sqs/pricing/)

**How the experiments were run.** The programs use the real AWS SDK for .NET, version 4, built from its public source code in December 2026, on .NET 10. They talked to **moto**, a simulator that runs on our own machine. The output was copied by a script. The settings of experiments 9 to 11 and the test program that plays Lambda in experiment 13 aren't shown in full. The database example ran in SQLite, and the lists in experiment 7 stand in for a table. The infrastructure code was built with the AWS CDK, and its result passed a check with cfn-lint, with one warning about generated code.

**What was not run.** Nothing ran in a real AWS account. The simulator keeps every message once and in order, so it can't show the rare duplicates, the loose order of a standard queue or the incomplete answers of short polling. It also doesn't support fair queues or moving messages back, and it stops tracking a deduplication ID when the message is deleted. All of these come from the documentation. The timings in experiments 12 and 14 describe our machine, not AWS.

**What is opinion.** Chapter 14, the starting values and everything marked "Recommendation" are engineering judgment. The prices are an assumption from public price lists, so check them. This guide was written with the help of Claude, an AI assistant. The interview advice isn't a quote from any company.
