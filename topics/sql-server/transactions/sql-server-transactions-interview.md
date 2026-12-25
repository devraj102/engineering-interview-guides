# SQL Server Transactions and Locking

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

Everybody can name the isolation levels. The interview starts after that: "Then how did you sell the same item twice?", "The shop stands still. What do you do in the next five minutes?", "Which level would you choose for this system, and what does it cost?" This book is built around those questions, with two or more sessions that really ran against each other.

<!-- toc -->

- [Try these first](#try-these-first)
- [How to use this book](#how-to-use-this-book)
- [1. What a transaction promises](#1-what-a-transaction-promises)
  - [1. What is a transaction, and what is ACID?](#1-what-is-a-transaction-and-what-is-acid)
  - [2. How does SQL Server make a commit durable?](#2-how-does-sql-server-make-a-commit-durable)
- [2. What goes wrong when two work at once](#2-what-goes-wrong-when-two-work-at-once)
  - [3. Which isolation levels are there, and what does each one prevent?](#3-which-isolation-levels-are-there-and-what-does-each-one-prevent)
  - [4. You use a transaction, and stock is still wrong. How can that be?](#4-you-use-a-transaction-and-stock-is-still-wrong-how-can-that-be)
  - [5. What does READ COMMITTED really promise?](#5-what-does-read-committed-really-promise)
  - [6. Does code behave the same on another database?](#6-does-code-behave-the-same-on-another-database)
- [3. Locks](#3-locks)
  - [7. Which locks does SQL Server take, and how long do they stay?](#7-which-locks-does-sql-server-take-and-how-long-do-they-stay)
  - [8. What are key-range locks?](#8-what-are-key-range-locks)
  - [9. What does NOLOCK really do?](#9-what-does-nolock-really-do)
- [4. How many rows does a change lock?](#4-how-many-rows-does-a-change-lock)
  - [10. An update of one customer blocks another customer. Why?](#10-an-update-of-one-customer-blocks-another-customer-why)
  - [11. What is lock escalation?](#11-what-is-lock-escalation)
- [5. Row versions: read a copy instead of waiting](#5-row-versions-read-a-copy-instead-of-waiting)
  - [12. What is the difference between RCSI and SNAPSHOT?](#12-what-is-the-difference-between-rcsi-and-snapshot)
  - [13. What does row versioning cost?](#13-what-does-row-versioning-cost)
  - [14. An old system suffers from blocking. Do you switch on RCSI?](#14-an-old-system-suffers-from-blocking-do-you-switch-on-rcsi)
  - [15. What is write skew, and how do you prevent it?](#15-what-is-write-skew-and-how-do-you-prevent-it)
- [6. Protecting a change](#6-protecting-a-change)
  - [16. Two customers buy the last item. How do you prevent overselling?](#16-two-customers-buy-the-last-item-how-do-you-prevent-overselling)
  - [17. Optimistic or pessimistic locking: how do you choose?](#17-optimistic-or-pessimistic-locking-how-do-you-choose)
  - [18. What does a version column protect, and what not?](#18-what-does-a-version-column-protect-and-what-not)
  - [19. When do you use an application lock?](#19-when-do-you-use-an-application-lock)
- [7. Blocking: the shop stands still](#7-blocking-the-shop-stands-still)
  - [20. You get an alert: blocking on the production database. What do you do?](#20-you-get-an-alert-blocking-on-the-production-database-what-do-you-do)
  - [21. How can a sleeping session block everybody?](#21-how-can-a-sleeping-session-block-everybody)
  - [22. Every morning at nine, there is blocking. How do you find the cause?](#22-every-morning-at-nine-there-is-blocking-how-do-you-find-the-cause)
  - [23. You add a column, and the whole shop stands still. Why?](#23-you-add-a-column-and-the-whole-shop-stands-still-why)
- [8. Deadlocks](#8-deadlocks)
  - [24. What is a deadlock, and what does SQL Server do about it?](#24-what-is-a-deadlock-and-what-does-sql-server-do-about-it)
  - [25. The log shows deadlocks every few minutes. How do you find the cause?](#25-the-log-shows-deadlocks-every-few-minutes-how-do-you-find-the-cause)
  - [26. One session only reads, the other changes one row, and they deadlock. How?](#26-one-session-only-reads-the-other-changes-one-row-and-they-deadlock-how)
  - [27. How do you prevent deadlocks?](#27-how-do-you-prevent-deadlocks)
  - [28. How many deadlocks are acceptable?](#28-how-many-deadlocks-are-acceptable)
- [9. Long transactions](#9-long-transactions)
  - [29. What does a long transaction cost?](#29-what-does-a-long-transaction-cost)
  - [30. The code calls the payment service inside the transaction. What do you say in the review?](#30-the-code-calls-the-payment-service-inside-the-transaction-what-do-you-say-in-the-review)
  - [31. You must change 50 million rows in a live system. How?](#31-you-must-change-50-million-rows-in-a-live-system-how)
- [10. From the application](#10-from-the-application)
  - [32. What does EF Core do about concurrency?](#32-what-does-ef-core-do-about-concurrency)
  - [33. Which isolation level does your code run at, and how do you know?](#33-which-isolation-level-does-your-code-run-at-and-how-do-you-know)
  - [34. How do you repeat a transaction safely?](#34-how-do-you-repeat-a-transaction-safely)
  - [35. Who should begin and end the transaction?](#35-who-should-begin-and-end-the-transaction)
- [11. Many users at once](#11-many-users-at-once)
  - [36. Everybody wants the same row. How do you design for that?](#36-everybody-wants-the-same-row-how-do-you-design-for-that)
  - [37. Can you use a table as a queue?](#37-can-you-use-a-table-as-a-queue)
  - [38. What does optimized locking change?](#38-what-does-optimized-locking-change)
  - [39. Why not use SERIALIZABLE everywhere?](#39-why-not-use-serializable-everywhere)
- [12. Beyond one database](#12-beyond-one-database)
  - [40. An order touches three services. How do you keep them consistent?](#40-an-order-touches-three-services-how-do-you-keep-them-consistent)
  - [41. A saga has no isolation. What does that mean in practice?](#41-a-saga-has-no-isolation-what-does-that-mean-in-practice)
  - [42. You add a read replica. What changes for your transactions?](#42-you-add-a-read-replica-what-changes-for-your-transactions)
- [13. Deciding for a whole system](#13-deciding-for-a-whole-system)
  - [43. What is your concurrency strategy for a new system?](#43-what-is-your-concurrency-strategy-for-a-new-system)
  - [44. You take over a system with NOLOCK on every query. What do you do?](#44-you-take-over-a-system-with-nolock-on-every-query-what-do-you-do)
  - [45. How do you test for concurrency bugs?](#45-how-do-you-test-for-concurrency-bugs)
  - [46. What do you monitor?](#46-what-do-you-monitor)
- [14. Quick answers to rarer questions](#14-quick-answers-to-rarer-questions)
  - [47. How do a lock and a latch differ?](#47-how-do-a-lock-and-a-latch-differ)
  - [48. What is an implicit transaction?](#48-what-is-an-implicit-transaction)
  - [49. What happens with nested transactions?](#49-what-happens-with-nested-transactions)
  - [50. What does a savepoint do?](#50-what-does-a-savepoint-do)
  - [51. Can CREATE TABLE be rolled back?](#51-can-create-table-be-rolled-back)
  - [52. What is two-phase locking?](#52-what-is-two-phase-locking)
  - [53. What are livelock and starvation?](#53-what-are-livelock-and-starvation)
  - [54. Which lock hints should one know?](#54-which-lock-hints-should-one-know)
  - [55. Do memory-optimized tables solve locking?](#55-do-memory-optimized-tables-solve-locking)
  - [56. Which waits show a locking problem?](#56-which-waits-show-a-locking-problem)
  - [57. What does SET LOCK_TIMEOUT do?](#57-what-does-set-lock_timeout-do)
- [15. Practise: diagnose, predict, decide](#15-practise-diagnose-predict-decide)
- [16. The last day before the interview](#16-the-last-day-before-the-interview)
- [All the questions](#all-the-questions)
- [Sources](#sources)

<!-- /toc -->

## Try these first

These are the main questions. Answer each one aloud before you read anything, and mark how it went. Then read only where you were unsure or stuck.

<!-- main -->

- [1. What is a transaction, and what is ACID?](#1-what-is-a-transaction-and-what-is-acid) <br>☐ easy ☐ unsure ☐ stuck
- [3. Which isolation levels are there, and what does each one prevent?](#3-which-isolation-levels-are-there-and-what-does-each-one-prevent) <br>☐ easy ☐ unsure ☐ stuck
- [4. You use a transaction, and stock is still wrong. How can that be?](#4-you-use-a-transaction-and-stock-is-still-wrong-how-can-that-be) <br>☐ easy ☐ unsure ☐ stuck
- [5. What does READ COMMITTED really promise?](#5-what-does-read-committed-really-promise) <br>☐ easy ☐ unsure ☐ stuck
- [7. Which locks does SQL Server take, and how long do they stay?](#7-which-locks-does-sql-server-take-and-how-long-do-they-stay) <br>☐ easy ☐ unsure ☐ stuck
- [9. What does NOLOCK really do?](#9-what-does-nolock-really-do) <br>☐ easy ☐ unsure ☐ stuck
- [10. An update of one customer blocks another customer. Why?](#10-an-update-of-one-customer-blocks-another-customer-why) <br>☐ easy ☐ unsure ☐ stuck
- [11. What is lock escalation?](#11-what-is-lock-escalation) <br>☐ easy ☐ unsure ☐ stuck
- [12. What is the difference between RCSI and SNAPSHOT?](#12-what-is-the-difference-between-rcsi-and-snapshot) <br>☐ easy ☐ unsure ☐ stuck
- [13. What does row versioning cost?](#13-what-does-row-versioning-cost) <br>☐ easy ☐ unsure ☐ stuck
- [14. An old system suffers from blocking. Do you switch on RCSI?](#14-an-old-system-suffers-from-blocking-do-you-switch-on-rcsi) <br>☐ easy ☐ unsure ☐ stuck
- [15. What is write skew, and how do you prevent it?](#15-what-is-write-skew-and-how-do-you-prevent-it) <br>☐ easy ☐ unsure ☐ stuck
- [16. Two customers buy the last item. How do you prevent overselling?](#16-two-customers-buy-the-last-item-how-do-you-prevent-overselling) <br>☐ easy ☐ unsure ☐ stuck
- [17. Optimistic or pessimistic locking: how do you choose?](#17-optimistic-or-pessimistic-locking-how-do-you-choose) <br>☐ easy ☐ unsure ☐ stuck
- [20. You get an alert: blocking on the production database. What do you do?](#20-you-get-an-alert-blocking-on-the-production-database-what-do-you-do) <br>☐ easy ☐ unsure ☐ stuck
- [21. How can a sleeping session block everybody?](#21-how-can-a-sleeping-session-block-everybody) <br>☐ easy ☐ unsure ☐ stuck
- [23. You add a column, and the whole shop stands still. Why?](#23-you-add-a-column-and-the-whole-shop-stands-still-why) <br>☐ easy ☐ unsure ☐ stuck
- [24. What is a deadlock, and what does SQL Server do about it?](#24-what-is-a-deadlock-and-what-does-sql-server-do-about-it) <br>☐ easy ☐ unsure ☐ stuck
- [25. The log shows deadlocks every few minutes. How do you find the cause?](#25-the-log-shows-deadlocks-every-few-minutes-how-do-you-find-the-cause) <br>☐ easy ☐ unsure ☐ stuck
- [27. How do you prevent deadlocks?](#27-how-do-you-prevent-deadlocks) <br>☐ easy ☐ unsure ☐ stuck
- [28. How many deadlocks are acceptable?](#28-how-many-deadlocks-are-acceptable) <br>☐ easy ☐ unsure ☐ stuck
- [29. What does a long transaction cost?](#29-what-does-a-long-transaction-cost) <br>☐ easy ☐ unsure ☐ stuck
- [30. The code calls the payment service inside the transaction. What do you say in the review?](#30-the-code-calls-the-payment-service-inside-the-transaction-what-do-you-say-in-the-review) <br>☐ easy ☐ unsure ☐ stuck
- [32. What does EF Core do about concurrency?](#32-what-does-ef-core-do-about-concurrency) <br>☐ easy ☐ unsure ☐ stuck
- [34. How do you repeat a transaction safely?](#34-how-do-you-repeat-a-transaction-safely) <br>☐ easy ☐ unsure ☐ stuck
- [36. Everybody wants the same row. How do you design for that?](#36-everybody-wants-the-same-row-how-do-you-design-for-that) <br>☐ easy ☐ unsure ☐ stuck
- [37. Can you use a table as a queue?](#37-can-you-use-a-table-as-a-queue) <br>☐ easy ☐ unsure ☐ stuck
- [38. What does optimized locking change?](#38-what-does-optimized-locking-change) <br>☐ easy ☐ unsure ☐ stuck
- [40. An order touches three services. How do you keep them consistent?](#40-an-order-touches-three-services-how-do-you-keep-them-consistent) <br>☐ easy ☐ unsure ☐ stuck
- [43. What is your concurrency strategy for a new system?](#43-what-is-your-concurrency-strategy-for-a-new-system) <br>☐ easy ☐ unsure ☐ stuck
- [44. You take over a system with NOLOCK on every query. What do you do?](#44-you-take-over-a-system-with-nolock-on-every-query-what-do-you-do) <br>☐ easy ☐ unsure ☐ stuck

<!-- /main -->

## How to use this book

### Where the questions come from

This book started with interview questions from 54 sources: lists on websites, articles, question collections and interview reports. Together they hold 416 questions about transactions, isolation, locks and deadlocks. Many ask the same thing in other words, so they were put together by topic. The table shows in how many sources each topic appears.

| Topic | Sources out of 54 | Chapter |
| --- | --- | --- |
| Deadlocks | 36 | 8 |
| Isolation levels and what goes wrong without them | 34 | 2 |
| Optimistic and pessimistic locking, lost updates, double booking | 27 | 6 |
| Transactions and ACID | 25 | 1 |
| Kinds of locks and lock hints | 18 | 3 |
| Row versions: snapshot, RCSI, MVCC | 15 | 5 |
| Blocking | 12 | 7 |
| Many users at once, hot rows, queues | 12 | 11 |
| Transactions over several services | 11 | 12 |
| Retries, idempotency and application code | 10 | 10 |
| Lock escalation | 8 | 4 |
| `NOLOCK` | 5 | 3 |
| Long transactions | 4 | 9 |

Read these numbers with care. Websites copy from each other, and nobody can promise you which questions will come.

### Which level the book is for

The basics are here, but short. Most of the space belongs to what senior engineers, staff engineers and architects are asked: finding a fault in production, choosing between two ways, saying what a choice costs, and the effect on the whole system.

The sources are weaker here than one would like. 19 of the 54 say that they are for senior or experienced people. Only two name staff engineers or architects, and none names principal engineers. Four contain reports of real interviews. So the direction of the questions comes from these sources, and many of the deeper follow-ups were written for this book, from the documentation and the experiments.

### How a chapter works

Each chapter first explains one idea, with a small example that really ran. Then the interview starts. A numbered question comes with an answer that you can **say aloud** in about half a minute. After it come the follow-ups, and each one goes a little deeper than the last.

A star marks a main question. The three boxes below it are for your reviews: answer the question again after one day, after three days and after seven days, and tick the box when it came easily.

**If time is short,** do the main questions and then chapter 15, with the cases to diagnose and the scenarios. If you already know the basics, skim chapters 1 to 3 and start with chapter 4. On the last day, use chapter 16.

This is the last of three books about SQL Server. [Queries and stored procedures](../queries/sql-server-queries-interview.md) shows how to handle errors inside a transaction in T-SQL, and [indexes and query tuning](../indexes/sql-server-indexes-interview.md) shows how to make a query read less. This book can be read without them.

### The shop with many visitors

The examples use a small online shop. The file [shop-concurrency.sql](shop-concurrency.sql) creates it in a few seconds.

| Table | Rows | What to know |
| --- | --- | --- |
| `Products` | 1,000 | Price, a stock of 10 each, whether it is on sale, and a version column. Product 1 is a helmet, 2 a lamp, 3 a bell |
| `Orders` | 1,000,000 | Ten orders for each of 100,000 customers. Only the primary key has an index |
| `Reservations` | 4 | Customer 7 holds two. Nobody may hold more than three |
| `Jobs` | 6 | Emails that wait for a worker |
| `Requests` | 0 | Numbers of requests that are finished |

### How to read the examples

Locking can't be seen in one window. So most examples show two or three sessions side by side, and time runs from top to bottom:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Price = 15
WHERE ProductId = 1;
-> 1 row
                                           SELECT Price FROM Products
                                           WHERE ProductId = 1;
                                           -- waits
COMMIT;
                                           -> Price 15.00 (after waiting)
```

`->` marks the answer of SQL Server. `-- waits` means that the statement got no answer yet, and `(after waiting)` shows where the answer came. To try it yourself, open one query window for each session and run the pieces in this order.

Everything runs with the settings of a new database on your own server, unless the text says otherwise. Two of them matter most: `READ_COMMITTED_SNAPSHOT` and optimized locking are off. In Azure SQL Database, both are on. The shop file changes one setting: it allows `SNAPSHOT`, so that this level can be tried.

## 1. What a transaction promises

*Asked in 25 of the 54 sources*

Imagine an office with **several clerks** and one box of cards: one card for each product, one for each order. A sale changes two cards. The helmet card gets a lower stock, and a reservation card is added. If a clerk is called away after the first change, the box is wrong.

So the clerks have a rule. Whoever starts a piece of work writes in **pencil**. At the end, everything is written over in ink at once, or everything is rubbed out. In SQL Server, starting is `BEGIN TRANSACTION`, ink is `COMMIT` and rubbing out is `ROLLBACK`.

But there are many clerks, and they want the same cards. Every hard question in this book comes from there: **what may the others see and do while my work is still in pencil?**

| In the office | In SQL Server |
| --- | --- |
| A clerk | A session |
| Writing in pencil | Changes in an open transaction |
| Ink, or rubbing out | `COMMIT` or `ROLLBACK` |
| A tag on a card: "I'm reading this" or "I'm changing this" | A lock |
| One tag for the whole box | A table lock |
| The tray with copies of old cards | The version store |
| The journal beside the door | The transaction log |
| The supervisor who ends a quarrel | The deadlock monitor |

![Two clerks at one box: one has a tag on a card, and the other waits or reads a copy](images/clerks-tags.svg)

*While Anna's change is in pencil, Ben has two ways: wait for the tag, or read the old card.*

The picture has a limit. SQL Server changes the real row at once, before the commit. "Pencil" only means that the log holds enough to undo it, and that locks or row versions keep the others from taking it as final.

**Remember:** A transaction makes several changes into one. Isolation decides what the others notice in the meantime.

### 1. What is a transaction, and what is ACID?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A transaction is a piece of work that happens completely or not at all. Atomic: all changes or none. Consistent: the rules of the database, such as keys and constraints, hold afterwards. Isolated: transactions that run at the same time disturb each other only as much as the isolation level allows. Durable: after the commit, the result survives a crash. In practice, isolation is the letter with choices, because full isolation costs speed.

**"Is consistency the job of the database or of the application?"**

Both. The database guarantees the rules that I declare: keys, foreign keys, `CHECK` and `UNIQUE`. It doesn't know a rule such as "at most three reservations per customer" if it lives only in C#. Then two correct transactions can break it together. So I put a rule into the database where it can be expressed, and for the others I plan the locking on purpose.

**"Is a single UPDATE without BEGIN TRANSACTION a transaction?"**

Yes. Each statement is its own transaction by default, which is called autocommit. If an `UPDATE` of a million rows fails at the last one, all of them are undone. I need `BEGIN TRANSACTION` when several statements belong together.

**"Does BEGIN TRANSACTION protect me from other users?"**

Only from half of the problem. It makes my changes one unit. What others can do between my statements depends on the isolation level, and the default allows more than most people think. Chapter 2 sells one helmet twice inside two perfect transactions.

### 2. How does SQL Server make a commit durable?

**Say this:** By writing the log first. Each change is described in the transaction log, and a commit is confirmed only when its log records are on disk. The data pages can be written later. After a crash, SQL Server reads the log: it repeats what was committed and undoes what wasn't. So a commit costs a write to the log, and that is why many tiny transactions are slow.

**"How much does this write cost?"**

In a test, 20,000 single inserts took 14.5 to 15.4 seconds when each one was its own transaction, and 0.13 to 0.17 seconds in one transaction around all of them. The work was the same. The difference is 20,000 waits for the log, which show up as `WRITELOG`. With a fast log disk the gap is smaller, but it stays.

**"What is delayed durability, and would you use it?"**

With [delayed durability](https://learn.microsoft.com/en-us/sql/relational-databases/logs/control-transaction-durability), the commit returns before the log is on disk, and SQL Server writes many commits together. In the same test, it took 0.19 to 0.25 seconds. The price: after a crash, the last confirmed transactions can be missing. I'd use it for click tracking or for loading data that I can load again. Never for orders or payments, because we told the customer "done".

**"Then why not simply make every transaction bigger?"**

Because a big transaction holds its locks longer, and a failure throws more work away. For an import, a few thousand rows per transaction is a good start. For a user's request, the unit is the business action, no more and no less.

## 2. What goes wrong when two work at once

*Isolation levels were asked about in 34 of the 54 sources*

Two customers want a helmet. Both requests read the stock, calculate in C#, and write the new value. Both do it inside a transaction.

**Predict.** The stock is 10, and two helmets are sold. What is the stock afterwards?

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
SELECT Stock FROM Products
WHERE ProductId = 1;
-> Stock 10
                                           BEGIN TRANSACTION;
                                           SELECT Stock FROM Products
                                           WHERE ProductId = 1;
                                           -> Stock 10
-- 10 - 1 = 9
UPDATE Products SET Stock = 9
WHERE ProductId = 1;
COMMIT;
                                           -- 10 - 1 = 9
                                           UPDATE Products SET Stock = 9
                                           WHERE ProductId = 1;
                                           COMMIT;
                                           SELECT Stock FROM Products
                                           WHERE ProductId = 1;
                                           -> Stock 9
```

It says 9. Nobody got an error, both transactions were atomic, and one sale is missing from the stock. This is a **lost update**: the second write covers the first one, because it was calculated from an old value.

There are five faults of this kind, and it helps to know them as small stories:

| Fault | What happens |
| --- | --- |
| **Dirty read** | I read a value in pencil, and it is rubbed out later |
| **Non-repeatable read** | I read the same row twice, and it changed in between |
| **Phantom** | I ask the same question twice, and a new row has appeared |
| **Lost update** | Two read, both calculate, and the second write covers the first |
| **Write skew** | Two check the same rule, then change *different* rows, and together they break it |

An **isolation level** says which of them can happen to me. The next table isn't copied from a book. A script tried every fault at every level, and each cell is what happened:

| Level | Dirty read | Non-repeatable read | Phantom | Lost update | Write skew |
| --- | --- | --- | --- | --- | --- |
| `READ UNCOMMITTED` | **Possible** | **Possible** | **Possible** | **Possible** | **Possible** |
| `READ COMMITTED` | No, the reader waits | **Possible** | **Possible** | **Possible** | **Possible** |
| `READ COMMITTED` with RCSI | No | **Possible** | **Possible** | **Possible** | **Possible** |
| `REPEATABLE READ` | No, the reader waits | No, the writer waits | **Possible** | No, error 1205 | **Possible** |
| `SNAPSHOT` | No | No | No | No, error 3960 | **Possible** |
| `SERIALIZABLE` | No, the reader waits | No, the writer waits | No, the writer waits | No, error 1205 | No, error 1205 |

`READ COMMITTED` is the default. It has two forms. With the database setting `READ_COMMITTED_SNAPSHOT`, **RCSI** for short, a reader takes the last committed version instead of waiting. Chapter 5 explains it.

Two cells deserve a second look. The default allows four of the five faults, in both forms. And `SNAPSHOT`, which looks perfect in the first three columns, still allows write skew.

**Remember:** The default level protects you from pencil, and from nothing else. For read, think, write, you need more.

### 3. Which isolation levels are there, and what does each one prevent?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `READ UNCOMMITTED` prevents nothing. `READ COMMITTED`, the default, prevents dirty reads. `REPEATABLE READ` also keeps the rows that I read unchanged. `SERIALIZABLE` keeps out new rows as well, so it behaves as if we ran one after another. `SNAPSHOT` shows me the database as it was at my first read, and stops me if I change a row that somebody else has changed since. The higher levels pay with waiting, deadlocks or errors that I must retry.

**"What is the difference between a non-repeatable read and a phantom?"**

The first is about a row that I have already read: it was changed or deleted. The second is about a row that didn't exist when I read. The difference matters because of the lock. To keep a row unchanged, I put a lock on the row. To keep a new row out, I must lock a place where no row is, and only `SERIALIZABLE` does that.

**"Which one do you use normally?"**

`READ COMMITTED`, with RCSI switched on for a new system. Then I protect the few critical steps on their own: an atomic `UPDATE`, a version column, or a lock with the read. Chapter 6 compares them. I raise the level for a whole transaction only when a rule spans several rows, and then I plan the retry with it.

**"Does the level belong to the database, the session or the statement?"**

It's a setting of the session, and it stays until I change it. RCSI is a setting of the database that changes what `READ COMMITTED` means there. And a table hint such as `HOLDLOCK` changes it for one table in one statement. In .NET, the level can even travel to the next user through the connection pool. Chapter 10 shows it.

### 4. You use a transaction, and stock is still wrong. How can that be?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Because a transaction makes my changes one unit, but the default level doesn't protect the time between my read and my write. Two requests read 10, and both write 9. I fix it by moving the calculation into the write: `UPDATE ... SET Stock = Stock - 1 WHERE ProductId = @id AND Stock > 0`. If it changes no row, the item is sold out. If the decision needs C#, I check a version column when I write.

**"Would REPEATABLE READ solve it?"**

It prevents the wrong number, but in an ugly way. Both sessions keep a read lock on the row, and then each wants to change it and waits for the other. SQL Server ends the deadlock by stopping one of them with error 1205. So the data is right, and the code needs a retry. With the hint `UPDLOCK`, the read already takes the lock for the change. Then the second one waits at the beginning, and there is no deadlock.

**"And SNAPSHOT?"**

There the second writer gets error 3960, an update conflict, and must start again. Nobody waits while reading. For rare conflicts, that's pleasant. For a row that everybody wants, most of the work is thrown away. Chapter 6 has numbers.

**"How would you prove that this happens in production?"**

I compare what can be counted: the stock at the start, plus deliveries and returns, minus the sales, must be the stock now. Then I look for the pattern in the code: a read, a calculation, and an update that sets a fixed value. And I write a test that starts twenty requests for ten helmets at the same time, because one tester with one browser never sees it.

### 5. What does READ COMMITTED really promise?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Only that I don't read uncommitted data. It doesn't promise that a row stays the same until the end of my transaction, and not even that one `SELECT` shows a single moment in time. With locks, the reader takes a short lock on each row or page and moves on. While it walks through an index, a row can move behind it or in front of it. So a count can be wrong without any dirty read.

**"A single SELECT COUNT(*) can be wrong? Show me."**

This one counts through an index. There are 1,000 products, before and after. For this example, there is an index on `Price`, and product 1 costs 1, product 2 costs 2, and so on.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Price = 500.50
WHERE ProductId = 500;
-> 1 row
                                           SELECT COUNT(*) AS Products
                                           FROM Products WHERE Price > 0;
                                           -- waits
UPDATE Products SET Price = 2000
WHERE ProductId = 1;
COMMIT;
                                           -> Products 1001 (after waiting)
                                           SELECT COUNT(*) AS Products
                                           FROM Products WHERE Price > 0;
                                           -> Products 1000
```

1,001 products. Session B had already counted the cheapest one and then waited for the lock on product 500. In the meantime, the cheap product became the most expensive one, moved to the end of the index, and was counted again. In the other direction, a row would be missed.

**"How do you get a correct report, then?"**

With row versions. Under RCSI, each statement sees one moment, so this count is right. If the report has several statements that must fit together, I use `SNAPSHOT`, because it keeps the same moment for the whole transaction. Both leave the writers alone.

**"Isn't NOLOCK the same as READ COMMITTED here, if both can count wrong?"**

No. `READ COMMITTED` never shows a value that was rolled back. With `NOLOCK`, I can see those, and rows can also be missed or read twice [because pages move while I read](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table).

### 6. Does code behave the same on another database?

**Say this:** No, and the level's name hides it. SQL Server on my own machine makes readers wait by default. Azure SQL Database has RCSI on. PostgreSQL also starts with `READ COMMITTED`, but always with row versions, and MySQL's InnoDB starts with `REPEATABLE READ`. So the same code can block in one place and read an old value in another. I write down which behaviour we rely on, and test on the real engine.

**"Where does that hurt in a migration?"**

In code that needs the waiting. "Check that the product is active, then insert" works on a locking database, because the check waits for a change in progress. With row versions, the check reads the old value and goes on. Chapter 5 runs exactly this.

**"And SERIALIZABLE is the same everywhere?"**

The promise is, but not the price. SQL Server keeps it with locks, so others wait or deadlock. PostgreSQL [checks for dangerous patterns](https://www.postgresql.org/docs/current/transaction-iso.html) and cancels a transaction with a serialization failure. In both cases the application must be able to repeat the transaction.

## 3. Locks

*Kinds of locks and lock hints were asked about in 18 of the 54 sources, and `NOLOCK` in 5*

A clerk who works on a card puts a **tag** on it. A green tag means "I'm reading", and several clerks can hang a green tag on the same card. A red tag means "I'm changing this", and nobody else may touch the card.

What does one small update tag? Session A has just run this and not committed yet:

```sql
BEGIN TRANSACTION;
UPDATE Orders SET Amount = 1 WHERE OrderId BETWEEN 1 AND 3;
```

`sys.dm_tran_locks` shows what it holds:

```text
Resource  Mode  Locks
--------  ----  -----
OBJECT    IX        1
PAGE      IX        1
KEY       X         3
```

Three red tags on three rows, `X` for **exclusive**. `KEY` is a row in an index. But there is also something on the page and on the table: `IX`, an **intent lock**. It's a note on the drawer that says "somebody has a red tag on a card in here". A clerk who wants the whole table looks at this one note and doesn't have to search a million cards.

| Lock | Name | Who takes it | Until when |
| --- | --- | --- | --- |
| `S` | Shared | A reader, without row versions | Depends on the level, see below |
| `U` | Update | An `UPDATE` or `DELETE` while it looks for its rows | Until the row turns out not to match, or becomes `X` |
| `X` | Exclusive | Whoever changes a row | **Until the end of the transaction, at every level** |
| `IS`, `IX` | Intent | Everybody, on the page and table above | As long as the locks below |
| `Sch-S` | Schema stability | Every query, even with `NOLOCK` | While the query runs |
| `Sch-M` | Schema modification | `ALTER TABLE` and other changes to the table | Until the end of the transaction |

Two clerks may work on the same card only if their tags fit together:

| One holds | Another wants `S` | Another wants `U` | Another wants `X` |
| --- | --- | --- | --- |
| `S` | Yes | Yes | Waits |
| `U` | Yes | Waits | Waits |
| `X` | Waits | Waits | Waits |

So writers are nearly the same at every level. **The isolation level mostly decides what the readers do.** The same query, `SELECT Amount FROM Orders WHERE OrderId BETWEEN 1 AND 3`, left these locks behind in an open transaction:

```text
READ COMMITTED
Resource  Mode  Locks
--------  ----  -----
(no rows)

REPEATABLE READ
Resource  Mode  Locks
--------  ----  -----
OBJECT    IS        1
PAGE      IS        1
KEY       S         3

SERIALIZABLE
Resource  Mode      Locks
--------  --------  -----
OBJECT    IS            1
PAGE      IS            1
KEY       RangeS-S      4

SNAPSHOT
Resource  Mode  Locks
--------  ----  -----
(no rows)
```

At `READ COMMITTED`, the green tags are gone as soon as each row has been read. `REPEATABLE READ` keeps them. `SERIALIZABLE` holds four locks for three rows, because it also locks the gap up to the next row. `SNAPSHOT` holds none, because it reads copies.

**Remember:** An exclusive lock stays until the end of the transaction. What readers hold, and for how long, is the isolation level. Optimized locking, a newer option from chapter 11, replaces the many locks with one for the transaction, and that one stays, too.

### 7. Which locks does SQL Server take, and how long do they stay?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Readers take shared locks, writers take exclusive locks, and both put intent locks on the page and the table above. Exclusive locks stay until the commit or rollback, at every isolation level. Shared locks go away after the read at `READ COMMITTED` and stay to the end at `REPEATABLE READ` and `SERIALIZABLE`. With row versions, readers take no row locks at all. Optimized locking, which is new, releases the row locks earlier and keeps one lock for the whole transaction.

**"What is the update lock for?"**

An `UPDATE` first searches and then changes. If two sessions searched with shared locks, both would get one, and then each would wait for the other to let go: a deadlock on a single row. The update lock says "I may change this", and only one session can hold it. Others can still read. So the second writer waits at the search, and nobody gets stuck.

**"Why do intent locks exist?"**

Without them, a session that wants to lock the whole table would have to check every row for somebody else's lock. With them, it compares two locks on one object. `IX` and `IX` fit together, because the two sessions may want different rows. `IX` and `X` on the table don't.

**"Who decides whether rows, pages or the table are locked?"**

SQL Server, for each statement, from the number of rows that it expects. A lookup by key locks rows, and a large scan can lock pages. In chapter 7, the sum over all orders waits for a page. I can ask for `ROWLOCK`, but it's a wish: the locks can still escalate to the table.

### 8. What are key-range locks?

**Say this:** They are how `SERIALIZABLE` keeps phantoms out. A normal lock protects a row that exists. A key-range lock protects an entry in the index and the gap before it, so nobody can insert there until I'm finished. That needs an index on the condition. Without one, the range is the whole table.

**"How large is the gap?"**

It reaches to the next existing entries, so it's often larger than my question. In a test, a serializable transaction read the reservations of customer 7. The table held entries for customers 7, 8 and 9 only. Then others tried to insert:

| New reservation for customer | Result |
| --- | --- |
| 1 to 7 | Waits |
| 8 and higher | Works |

Customer 3 has nothing to do with customer 7, but lies in the locked gap. In a large table with many customers, the gaps are small. In a nearly empty one, they are huge, and this surprises teams in a new system.

**"So SERIALIZABLE isn't always slow?"**

Right. With a good index and short transactions, it locks a few entries. It gets expensive when the condition has no index, when the ranges are wide, or when many work at the same end of the index.

### 9. What does NOLOCK really do?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It reads at `READ UNCOMMITTED`: it takes no locks on rows and ignores the locks of others. So it can show data that is rolled back a moment later, and miss rows or read them twice while pages move. It isn't free of locks, though. Every query holds a schema stability lock, so a change to the table still blocks it. I use it for a rough look at a busy system, never for a decision about money or stock.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0
WHERE ProductId = 1;
-> 1 row
                                           SET TRANSACTION ISOLATION LEVEL
                                               READ UNCOMMITTED;
                                           SELECT Stock FROM Products
                                           WHERE ProductId = 1;
                                           -> Stock 0
ROLLBACK;
                                           SELECT Stock FROM Products
                                           WHERE ProductId = 1;
                                           -> Stock 10
```

Session B told somebody that the helmet was sold out. It never was.

**"The team says that NOLOCK has never caused a problem. What do you answer?"**

That nobody would have noticed. A wrong total looks like a right one, there is no error, and it can't be repeated. I ask what each query is used for. For a dashboard that says "about 40,000 visits", it may be fine. For everything else, RCSI gives the same freedom from waiting, and each statement sees committed data from one moment.

**"Can NOLOCK fail with an error?"**

Yes, with error 601: the scan can't continue, because data was moved while it was reading. It's rare, and a retry usually works. It shows that such a read has no firm ground.

**"Does NOLOCK work on an UPDATE?"**

Not on the table that is changed. SQL Server [ignores or refuses the hint](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table) for the target of an `UPDATE` or `DELETE`, and a writer always takes its locks.

## 4. How many rows does a change lock?

*Lock escalation was asked about in 8 of the 54 sources. The first half of this chapter is rarely on the lists, and it explains most of the blocking in real systems*

Two clerks want to mark orders as paid. One works for customer 4711, the other for customer 815. They have not a single card in common.

**Predict.** Does the second one have to wait? `Orders` has an index on `OrderId` only.

```sql
UPDATE Orders SET Status = 'Paid' WHERE CustomerId = 4711;   -- session A
UPDATE Orders SET Status = 'Paid' WHERE CustomerId = 815;    -- session B
```

In the test, this pair ran twice. Between the two runs, `CREATE INDEX IX_Orders_Customer ON Orders (CustomerId)` was added:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Orders SET Status = 'Paid'
WHERE CustomerId = 4711;
-> 10 rows
                                           UPDATE Orders SET Status = 'Paid'
                                           WHERE CustomerId = 815;
                                           -- waits
ROLLBACK;
                                           -> 10 rows (after waiting)
BEGIN TRANSACTION;
UPDATE Orders SET Status = 'Paid'
WHERE CustomerId = 4711;
-> 10 rows
                                           UPDATE Orders SET Status = 'Paid'
                                           WHERE CustomerId = 815;
                                           -> 10 rows
ROLLBACK;
```

The first time, session B waits, although it wants other rows. Without an index, it has to look at every card to find those of customer 815, and one of the first that it meets carries the red tag of session A. It can't know that this card doesn't concern it, because the content may be changing right now.

With the index, each session goes directly to its ten rows. Nobody waits.

So a missing index isn't only slow. **It turns a change of ten rows into a queue for the whole table.**

### When the tags become too many

Each lock needs memory and time. If a clerk is going to tag thousands of cards, it's cheaper to hang one tag on the box. SQL Server does this by itself, and it is called **lock escalation**.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
DELETE FROM Orders
WHERE OrderId <= 4000;
-> 4,000 rows
                                           UPDATE Orders SET Status = 'Paid'
                                           WHERE OrderId = 900000;
                                           -> 1 row
ROLLBACK;
BEGIN TRANSACTION;
DELETE FROM Orders
WHERE OrderId <= 10000;
-> 10,000 rows
                                           UPDATE Orders SET Status = 'Paid'
                                           WHERE OrderId = 900000;
                                           -- waits
ROLLBACK;
                                           -> 1 row (after waiting)
```

A delete of 4,000 rows left the others alone. A delete of 10,000 rows blocked an order at the other end of the table. This is what the two held:

```text
Resource  Mode  Locks
--------  ----  -----
OBJECT    IX        1
PAGE      IX       30
KEY       X      4000
```

```text
Resource  Mode  Locks
--------  ----  -----
OBJECT    X         1
```

**Remember:** Before you talk about isolation, ask how many rows a statement touches on its way. An index can remove blocking. A large statement can lock the table.

### 10. An update of one customer blocks another customer. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Usually the condition has no index. Then the `UPDATE` scans the table, wants a lock on each row that it checks, and stops at the first one that somebody else has changed. With an index on the condition, both go directly to their own rows. If the index is there, I look for lock escalation: a large statement may have locked the whole table.

**"How do you tell the two apart?"**

By the lock that is waited for. The wait resource in `sys.dm_exec_requests` names a key or a page if the scan met a locked row. It names the object if the whole table is locked. Then `sys.dm_tran_locks` shows an `X` or `S` on the object for the blocking session.

**"Does RCSI help here?"**

Not by itself. It frees readers, and these are two writers. In a test with RCSI alone, the second writer still waited. With optimized locking, which chapter 11 explains, it checks the last committed version first and passes.

**"You add the index, and the blocking is gone. What did it cost?"**

Every insert, delete and change of that column now maintains one more index. For a table with many writes, I weigh that. But a scan of a million rows for each update is worse in nearly every case.

### 11. What is lock escalation?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** SQL Server swaps many row or page locks of one statement for one lock on the whole table, to save memory. It tries this at about 5,000 locks on one table or index. For a writer, that means an exclusive table lock, so everybody else waits until the end of the transaction, except readers that use row versions. I avoid it by changing large amounts in portions.

**"Exactly at 5,000?"**

The documentation says [at least 5,000 locks by one statement](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide). In a test, a delete of 6,000 rows still held 6,000 row locks, and one of 6,250 held the table. The check doesn't run at every single lock. So I don't plan with 4,999. I use 2,000 to 4,000 rows per portion. The limit counts each index separately, but every entry in every index needs its own lock and its memory. With one more index in the test, 5,000 rows were already enough for the table lock.

**"And if somebody else already has a lock in this table?"**

Then the escalation fails, and the statement goes on with row locks. It [tries again after every 1,250 more locks](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide). In a test with one other changed row, the delete of 10,000 rows held 10,000 row locks. This is why the same job blocks everybody on a quiet night and nobody on a busy day.

**"Can you switch it off?"**

Yes, for one table, with `ALTER TABLE Orders SET (LOCK_ESCALATION = DISABLE)`. Then a careless statement can fill the lock memory of the whole server, so I use it only as a bridge. With `AUTO`, a partitioned table locks one partition instead of the whole table. This also brings a new kind of deadlock, between two sessions that hold different partitions and want each other's.

**"Can a lock go back from the table to rows?"**

No. There is no way down. The table lock stays until the end of the transaction.

## 5. Row versions: read a copy instead of waiting

*Asked in 15 of the 54 sources*

Go back to the first example of this book: a reader waits because somebody is changing the price of the helmet. Does the reader have to? The old price is still the valid one until the commit.

So the office gets a **copy tray**. Before a clerk changes a card, a copy of the old card goes into the tray. A reader who finds a red tag takes the copy. The general name for this is multiversion concurrency control, **MVCC** for short. In SQL Server, the tray is the **version store**, and the reader sees the last committed version:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Price = 15
WHERE ProductId = 1;
-> 1 row
                                           SELECT Price FROM Products
                                           WHERE ProductId = 1;
                                           -> Price 11.00
COMMIT;
                                           SELECT Price FROM Products
                                           WHERE ProductId = 1;
                                           -> Price 15.00
```

This is `READ_COMMITTED_SNAPSHOT`, or RCSI, a setting of the database:

```sql
ALTER DATABASE ShopLocks SET READ_COMMITTED_SNAPSHOT ON;
```

No query changes. `READ COMMITTED` simply reads copies now, and it takes a fresh look for **each statement**.

`SNAPSHOT` is the second form. The database must allow it with `ALLOW_SNAPSHOT_ISOLATION`, and a transaction must ask for it. It keeps the same moment for the **whole transaction**. And if it wants to change a row that somebody else has changed since, SQL Server refuses:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
SET TRANSACTION ISOLATION LEVEL
    SNAPSHOT;
BEGIN TRANSACTION;
SELECT Stock FROM Products
WHERE ProductId = 1;
-> Stock 10
                                           UPDATE Products SET Stock = 9
                                           WHERE ProductId = 1;
                                           -> 1 row
SELECT Stock FROM Products
WHERE ProductId = 1;
-> Stock 10
UPDATE Products SET Stock = 9
WHERE ProductId = 1;
-> Msg 3960: Snapshot isolation
   transaction aborted due to update
   conflict. (...)
SELECT @@TRANCOUNT AS OpenTransactions;
-> OpenTransactions 0
```

`OpenTransactions 0` is worth a look. The error didn't only stop the statement, because the whole transaction is gone.

**Remember:** With row versions, readers don't wait for writers, and writers don't wait for readers. Two writers of the same row still do.

### 12. What is the difference between RCSI and SNAPSHOT?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Both read row versions instead of waiting. RCSI is a switch for the database: `READ COMMITTED` then sees the last committed data at the start of each statement. `SNAPSHOT` is a level that a transaction chooses: it sees one moment for all its statements, and gets error 3960 if it changes a row that was changed since. RCSI needs no change in the queries. `SNAPSHOT` needs code that can start again.

**"When exactly does the moment of a snapshot begin?"**

With the first statement that reads data, not with `BEGIN TRANSACTION`. In a test, somebody changed the price between the two, and the snapshot saw the new price. If it matters, I read something at once.

**"When do you choose SNAPSHOT, then?"**

For a report or an export with several queries that must fit together: the sum of the orders and the list of the orders from the same moment. For changes, I prefer RCSI with a version column or an atomic update. `SNAPSHOT` makes every transaction retry when a conflict happens, and the longer it runs, the more likely that is.

**"Do writers under RCSI also work with old versions?"**

An `UPDATE` finds and changes the current rows, with locks. So `SET Stock = Stock - 1 ... AND Stock > 0` stays correct. In a test with the last helmet, the second buyer waited and then changed 0 rows, with RCSI on and off. But what I *read* into a variable first can be old, and so can a second table that the update only reads.

### 13. What does row versioning cost?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Every update and delete keeps the old version of the row, and a changed row carries 14 extra bytes that point to it. By default, the versions lie in tempdb, or in the database itself if accelerated database recovery is on, which chapter 9 explains. They can be cleaned up only when no transaction needs them any more. So the real risk is a forgotten transaction: the version store grows, and old readers must walk through long chains of versions.

**"Show me how bad a forgotten transaction can be."**

In a test, a snapshot transaction stayed open. Meanwhile, others updated all one million orders three times, and one single order 50,000 times:

| Measured | Value |
| --- | --- |
| Version store after three updates of all orders | 349 MB |
| Pages read for order 1, new reader | 3 |
| Pages read for order 1, old snapshot | 50,006 |
| Version store after the old transaction ended | Empty after about 35 seconds |

50,006 page reads for one row. The old reader had to walk back through all versions to find the one that fits its moment.

**"What happens when tempdb is full?"**

Then new versions can't be stored. SQL Server lets the writers go on, and [readers that need a missing version fail](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide). But everything else that needs tempdb suffers, too, and that is every database on the server. With versions in the database itself, a full database can [make the writes fail](https://learn.microsoft.com/en-us/sql/relational-databases/accelerated-database-recovery-concepts). So I watch the size and, even more, the age of the oldest transaction.

**"How do you find the transaction that holds the versions?"**

`sys.dm_tran_version_store_space_usage` shows the size per database, and `sys.dm_tran_active_snapshot_database_transactions` the transactions with their age. The oldest one is the suspect. Usually it's a session that sleeps with an open transaction, or a report that runs for hours.

### 14. An old system suffers from blocking. Do you switch on RCSI?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Probably yes, but as a project and not as a quick fix. First I check that the blocking is really readers against writers, because RCSI doesn't help two writers. Then I look for code that relies on waiting: checks before an insert, triggers and queues built on tables. I test under load, watch tempdb, and switch it on in a quiet minute. I can switch the setting back, but not the wrong data that was written in the meantime. So I run checks on the critical rules before and after.

**"What kind of code breaks?"**

Code that reads one row to decide about another. Here the lamp is taken off sale while somebody reserves it. This is the old behaviour:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
-- take the lamp off sale
BEGIN TRANSACTION;
UPDATE Products SET Active = 0
WHERE ProductId = 2;
-> 1 row
                                           IF EXISTS (SELECT * FROM Products
                                               WHERE ProductId = 2 AND Active = 1)
                                             INSERT INTO Reservations
                                                 (CustomerId, ProductId)
                                             VALUES (50, 2);
                                           -- waits
COMMIT;
                                           -> done (after waiting)
                                           SELECT COUNT(*) AS Reserved
                                           FROM Reservations
                                           WHERE CustomerId = 50;
                                           -> Reserved 0
```

The check waited, saw `Active = 0`, and nothing was reserved. The same code with RCSI:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
-- take the lamp off sale
BEGIN TRANSACTION;
UPDATE Products SET Active = 0
WHERE ProductId = 2;
-> 1 row
                                           IF EXISTS (SELECT * FROM Products
                                               WHERE ProductId = 2 AND Active = 1)
                                             INSERT INTO Reservations
                                                 (CustomerId, ProductId)
                                             VALUES (50, 2);
                                           -> 1 row
COMMIT;
                                           SELECT COUNT(*) AS Reserved
                                           FROM Reservations
                                           WHERE CustomerId = 50;
                                           -> Reserved 1
```

A reservation for a lamp that isn't sold any more. No error, no wait.

**"How do you repair such a place?"**

I say in the query that I need the current state and want to wait for it: `WITH (READCOMMITTEDLOCK)` on the product. Better still, a lock until the end of my transaction, `HOLDLOCK` or `UPDLOCK`, because otherwise the lamp can be taken off sale right after my check. The best repair is a rule in the database, if there is one, such as a foreign key.

**"There are 900 stored procedures. How do you find these places?"**

I can't prove it for all of them, so I sort by risk. I search for the pattern: `IF EXISTS` or a `SELECT` into a variable, followed by a write. I start with those that touch money, stock and permissions, and triggers that check a rule. I also ask which places had duplicates or wrong stock in the past. Then I test these with parallel calls. Queries that only read for a screen are fine.

**"What happens at the moment when you switch it on?"**

The command needs to be alone in the database. In a test, one idle connection was enough to make it wait. `WITH ROLLBACK IMMEDIATE` throws the others out, so I do it in a maintenance window with the application stopped or able to reconnect. It takes a moment, because existing rows aren't rewritten.

**"When would you not do it?"**

When the time is lost between writers, or in a few missing indexes. When tempdb is already the bottleneck. Or when nobody can test an old application that is full of such checks. In this last case, I'd use `SNAPSHOT` only for the reports that block the others. The other queries then behave as before. It isn't free, though: as soon as the database allows `SNAPSHOT`, [all changes write row versions](https://learn.microsoft.com/en-us/sql/t-sql/statements/alter-database-transact-sql-set-options).

### 15. What is write skew, and how do you prevent it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Two transactions check the same rule, and both find it's fine. Then each changes a different row, so there is no conflict on any row, and together they break the rule. `SNAPSHOT` doesn't see it. I need something that both transactions touch: I lock the range that I counted, I lock one parent row such as the customer, or I turn the rule into a constraint.

Here the rule is: at most three reservations for each customer.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
SET TRANSACTION ISOLATION LEVEL
    SNAPSHOT;
BEGIN TRANSACTION;
SELECT COUNT(*) AS Held
FROM Reservations
WHERE CustomerId = 7;
-> Held 2
                                           SET TRANSACTION ISOLATION LEVEL
                                               SNAPSHOT;
                                           BEGIN TRANSACTION;
                                           SELECT COUNT(*) AS Held
                                           FROM Reservations
                                           WHERE CustomerId = 7;
                                           -> Held 2
INSERT INTO Reservations
    (CustomerId, ProductId)
VALUES (7, 3);
COMMIT;
                                           INSERT INTO Reservations
                                               (CustomerId, ProductId)
                                           VALUES (7, 4);
                                           COMMIT;
                                           SELECT COUNT(*) AS Held
                                           FROM Reservations
                                           WHERE CustomerId = 7;
                                           -> Held 4
```

Customer 7 now holds four. Each transaction saw two, and each was right about its own moment.

**"SERIALIZABLE solves it?"**

Yes, but by a deadlock. In the same test at `SERIALIZABLE`, both counted, both kept a range lock, and each insert waited for the other. One got error 1205, and three reservations were left, which is correct. It's better to say from the start that I'm going to write:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
SELECT COUNT(*) AS Held
FROM Reservations WITH
    (UPDLOCK, HOLDLOCK)
WHERE CustomerId = 7;
-> Held 2
                                           BEGIN TRANSACTION;
                                           SELECT COUNT(*) AS Held
                                           FROM Reservations WITH
                                               (UPDLOCK, HOLDLOCK)
                                           WHERE CustomerId = 7;
                                           -- waits
INSERT INTO Reservations
    (CustomerId, ProductId)
VALUES (7, 3);
COMMIT;
                                           -> Held 3 (after waiting)
                                           -- 3 is the limit: stop
                                           ROLLBACK;
```

`UPDLOCK` lets only one session count with the intention to write, and `HOLDLOCK` includes the gap where a new row would go. The second one waits, counts 3 and stops.

**"Does every place in the code have to do this?"**

Yes, and that is the weak point. One forgotten method breaks the rule. So I prefer a rule that nobody can go around. Here I can give each reservation a slot number from 1 to 3, with a `CHECK` on the number and a unique index on customer and slot. Then a fourth one can't exist. The code tries to take a free slot and handles the duplicate key.

**"Which one would you choose for a busy system?"**

The constraint, if the rule can be written as one. It holds no lock while my code thinks, and it also protects against scripts and other services. Locking the customer's row is my second choice: easy to understand, and only requests of the same customer wait for each other.

## 6. Protecting a change

*Asked in 27 of the 54 sources, often as "two customers buy the last item"*

There are two attitudes. The **pessimistic** clerk expects a quarrel: hang a tag on the card first, then think, then write. The **optimistic** clerk expects none: note the version of the card, think, and before writing, check that the version is still the same. If it isn't, start again.

SQL Server has a column type for this. A `rowversion` gets a new value with every change of the row:

```sql
-- pessimistic: the lock comes with the read
BEGIN TRANSACTION;
SELECT Stock FROM Products WITH (UPDLOCK) WHERE ProductId = 1;
-- think
UPDATE Products SET Stock = @new WHERE ProductId = 1;
COMMIT;

-- optimistic: nobody waits, but the write can fail
SELECT Stock, Version FROM Products WHERE ProductId = 1;
-- think
UPDATE Products SET Stock = @new WHERE ProductId = 1 AND Version = @old;
-- 0 rows changed? Somebody was faster. Read again.
```

And there is a third way that is often forgotten: don't think in between. One `UPDATE` can check and change in the same step.

Which one is best? In a load test, 16 clients sold one piece after the other, with 2 ms of "thinking" for each sale. Once they bought from 1,000 different products, and once all of them wanted the same one:

| Protection | 1,000 products: sales per second | One product: sales per second | One product: failed tries per sale |
| --- | --- | --- | --- |
| None | 1,046 to 1,172 | 548 to 636 | 0 |
| One `UPDATE` that checks and changes | 2,372 to 2,572 | 1,130 to 1,218 | 0 |
| `UPDLOCK` with the read | 1,339 to 1,407 | 158 to 167 | 0 |
| Version column | 1,722 to 1,979 | 195 to 207 | 9.2 to 9.6 |
| `SNAPSHOT` and retry | 1,370 to 1,448 | 109 to 118 | 8.5 to 9.7 |
| `SERIALIZABLE` and retry | 132 to 212 | 0 or 1 | mostly deadlocks |

![Sales per second for one wanted product with each protection](images/protection-chart.svg)

*Everybody wants the same helmet. The way to protect it decides how many are sold.*

One part of the comparison is unfair, and it shows the main idea: the single `UPDATE` does its 2 ms of thinking before the statement, so nobody waits for it.

With many products, conflicts are rare, and most ways are fine. With one product, everything changes. The version column sells a little more than `UPDLOCK`, but it throws away about nine tries for each sale. At `SERIALIZABLE`, the clients spend nearly the whole time in deadlocks, and SQL Server needs a moment to notice each one.

Without protection, the system looks fast. At the end, 1,212 to 1,401 sales of the one product were missing from the stock.

**Remember:** First try to do it in one `UPDATE`. If you must think in between: optimistic when conflicts are rare or a person is thinking, pessimistic when they are common and the work is short.

### 16. Two customers buy the last item. How do you prevent overselling?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** With one statement that checks and changes together: `UPDATE Products SET Stock = Stock - 1 WHERE ProductId = @id AND Stock > 0`. The row lock puts the two in line. The first changes one row. The second waits, sees 0, and changes no row, so I answer "sold out". A `CHECK (Stock >= 0)` is my safety net, in case somebody writes another way.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products
SET Stock = Stock - 1
WHERE ProductId = 1 AND Stock > 0;
-> 1 row
                                           UPDATE Products
                                           SET Stock = Stock - 1
                                           WHERE ProductId = 1 AND Stock > 0;
                                           -- waits
COMMIT;
                                           -> 0 rows (after waiting)
```

**"Why does the second one see the new stock, and not the 1 it started with?"**

Because at `READ COMMITTED`, an `UPDATE` works on the current row. It waits for the lock, reads the row that is there then, and checks the condition again. That holds with RCSI and with optimized locking as well. Both were tested with this example.

**"The payment takes ten seconds. Where does it go?"**

Outside. I take the item as a reservation with an end time and commit. Then the customer pays. After the payment, a second short transaction confirms the reservation, but only if it's still open. If time runs out, a job gives the item back. That job and the payment can meet, so both use the same condition: `WHERE Status = 'Open'`. Only one of them changes the row.

**"Is overselling always wrong?"**

Not for the business. If the supplier delivers tomorrow, five pieces too many may cost less than sending customers away. For a seat in a theatre, it's unacceptable. So the limit is a decision of the product owner: "down to minus five", for example. I put this number into the condition and into the `CHECK`, and we agree who tells the customer if it goes wrong. What I don't accept is overselling by accident.

**"You have three servers and a cache with the stock in it. Does your answer change?"**

No. The cache may be used to show the stock, and it may be a little old. The decision is made in one place, where the truth is, and that's the row in the database. A lock in the memory of one server can't protect it.

### 17. Optimistic or pessimistic locking: how do you choose?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I ask how often two really meet, and how long the thinking takes. If conflicts are rare, or a person edits a form for ten minutes, I take optimistic, with a version column. If conflicts are common and the work takes milliseconds, a short lock with `UPDLOCK` is cheaper than many failed tries. For a simple counter, I need neither, because one `UPDATE` does it.

**"Why not a lock while the person edits the form?"**

Because the lock needs an open transaction, and people go to lunch. The connection is taken, the others wait, and with row versions the version store grows. So the version goes to the browser with the form and comes back with the save. If it doesn't match, I show what has changed and let the person decide.

**"What does your API answer in that case?"**

`409 Conflict`, or `412 Precondition Failed` if the client sends the version as an ETag in `If-Match`. The answer should say what to do: load the new state and try again. For a machine, a retry with fresh data can be automatic. For a person, silent retrying is dangerous, because it can cover the change of a colleague.

**"Optimistic was faster than UPDLOCK in your table, even for one product. So why not always?"**

Look at the price: about nine failed tries for each sale. Each one is a read, a calculation and a write for nothing. In this test the server had power to spare. If the thinking calls other services, or the CPU is already busy, those tries take the place of useful work. And there is no fairness: an unlucky client can lose again and again.

### 18. What does a version column protect, and what not?

**Say this:** It protects one row. Any change to the row gives it a new version, so a write with an old version changes 0 rows. It doesn't protect a rule over several rows, and it doesn't notice a change in a child table unless I also touch the parent. So for an order with lines, I change the version of the order whenever a line changes.

**"Why not use the modified date for this?"**

Two changes can fall into the same tick of the clock, clocks of several servers differ, and somebody must remember to set it. A `rowversion` is set by SQL Server on every update and grows within the database. It isn't a time, though, so I call the column `Version` and never show it as a date.

**"Why not compare the old values of all columns?"**

That works when I can't add a column. But a value can go from 10 to 9 and back to 10, and the comparison sees nothing. This is called the ABA problem. For a stock, that may be harmless. For "the approval was withdrawn and given again", it isn't. A version that only grows doesn't have this problem.

**"Two people change different fields of the same customer. Must one of them fail?"**

With one version for the row, yes. Usually I accept that, because it's simple and safe. If it happens all day, I look at the table: perhaps the address and the credit limit are two things and belong in two tables. Or the save sends only the changed field with its own condition.

### 19. When do you use an application lock?

**Say this:** When I must protect something that isn't one row: "only one import per supplier" or "only one invoice run per month". `sp_getapplock` takes a lock on a name that I choose. SQL Server handles it like any other lock, with waiting, timeouts and deadlock detection. It protects only against code that asks for the same name, so everybody must play by the rule.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
DECLARE @r int;
EXEC @r = sp_getapplock
    @Resource = N'customer:7',
    @LockMode = 'Exclusive',
    @LockTimeout = 5000;
SELECT @r AS Result;
-> Result 0
                                           BEGIN TRANSACTION;
                                           DECLARE @r int;
                                           EXEC @r = sp_getapplock
                                               @Resource = N'customer:7',
                                               @LockMode = 'Exclusive',
                                               @LockTimeout = 1000;
                                           SELECT @r AS Result;
                                           ROLLBACK;
                                           -- waits
                                           -> Result -1 (after waiting)
COMMIT;
```

0 means "granted", and -1 means "not granted in time". The result must be checked. The procedure doesn't throw an error, so code that ignores the result goes on without a lock.

**"Why not a lock in Redis?"**

If the work changes the database, the lock of the database is safer, because it lives and dies with the transaction. A lock in Redis has an end time. If my process stops for ten seconds, for example during a garbage collection, the lock runs out, another process begins, and then I wake up and write. To be safe, the database would have to check a growing number, a fencing token, with each write. I use Redis to avoid double work, and the database to guarantee correctness.

**"Transaction or session as the owner of the lock?"**

Transaction, the default, because it's released with the commit or rollback. A session lock stays until it's released or the session ends. With connection pooling, that can be long after my code has finished. But a long import in portions needs exactly this: many short transactions under one lock. Then I keep one connection open for the lock and release it in `finally`.

## 7. Blocking: the shop stands still

*Asked in 12 of the 54 sources. This is where interviews for senior roles like to start: "You get an alert. What do you do?"*

Waiting for a lock is normal. It lasts a few milliseconds, and nobody notices. It becomes an incident when one clerk holds a card and doesn't finish. Ben waits for Anna, Carla waits for Ben, and soon there is a line through the whole office. Only one person in it matters: **the one at the front who isn't waiting for anybody.** She is called the **head blocker**.

This query shows the line. It is worth knowing by heart in rough form, because you can't look things up while the shop stands still:

```sql
SELECT s.session_id AS Session, r.blocking_session_id AS BlockedBy,
       s.status AS Status, s.open_transaction_count AS OpenTran,
       r.wait_type AS Waits, r.wait_time AS WaitMs,
       SUBSTRING(t.text, 1, 24) AS LastStatement
FROM sys.dm_exec_sessions AS s
LEFT JOIN sys.dm_exec_requests AS r ON r.session_id = s.session_id
LEFT JOIN sys.dm_exec_connections AS c ON c.session_id = s.session_id
OUTER APPLY sys.dm_exec_sql_text(c.most_recent_sql_handle) AS t
WHERE r.blocking_session_id <> 0
   OR s.session_id IN (SELECT blocking_session_id FROM sys.dm_exec_requests)
ORDER BY r.blocking_session_id, s.session_id;
```

Here is the output from a test. Session numbers were made shorter, and the texts are cut off after 24 characters. `(@1 int` appears because SQL Server turned the fixed values into parameters:

```text
Session  BlockedBy  Status    OpenTran  Waits    WaitMs  LastStatement
-------  ---------  --------  --------  -------  ------  ------------------------
     51       NULL  sleeping         1  NULL       NULL  BEGIN TRANSACTION; UPDAT
     52         51  running          2  LCK_M_X    3421  (@1 int,@2 tinyint)UPDAT
     53         52  running          0  LCK_M_S    2719  (@1 tinyint)SELECT [Amou
     54         52  running          0  LCK_M_S    2017  SELECT SUM(Amount) FROM
```

![A line of four sessions, with the head blocker sleeping at the front](images/blocking-chain.svg)

*Three sessions are "running" and do nothing. The cause is the one that sleeps.*

Read it from the back: 53 and 54 wait for 52, and 52 waits for 51. But 51 waits for nobody: it's **sleeping**, with one open transaction. SQL Server isn't working for it. It is waiting for the application to send the next command, and the application never does.

**Remember:** Don't tune the ones that wait. Find the head blocker, and ask whether it is working or sleeping.

### 20. You get an alert: blocking on the production database. What do you do?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I look for the head blocker: the session that blocks others and isn't blocked itself. Then I ask if it's working or sleeping. If it's working, I look at what it runs and how long it still needs. If it's sleeping with an open transaction, the application has lost it. I save the picture first, because it's the evidence. Then I decide whether to wait or to end the session, and afterwards I repair the cause.

**"What do you save before you kill anything?"**

The chain, the text of the last statement, the start of the transaction, and the host, program and login of the head blocker. It takes ten seconds with a prepared query or `sp_WhoIsActive`. Without it, the incident is over, and we know nothing, so it comes back next week.

**"When do you kill the session, and when not?"**

I weigh two damages. A sleeping session with a forgotten transaction can usually go at once. I only look first at how much log it has written, because that shows how long the rollback may take. A large update that has run for an hour is different, because its rollback can take about as long, and the locks stay until it ends. If it's nearly finished, waiting is faster. If the business stands still and the owner can't be found, I decide, write it down and tell the people concerned. With accelerated database recovery, the rollback takes a moment, and this decision becomes easy.

**"The blocked query is a simple SELECT. Can you help it quickly?"**

RCSI would free it, but I don't switch such a thing on in the middle of an incident. It needs exclusive access to the database, and that would wait behind the same blocker. First I end the incident. Afterwards I discuss RCSI as a lasting solution.

**"Management asks: how long will it take? What do you say?"**

What I know, and when I'll know more. "One process blocks all orders. We're stopping it now. I expect that orders will work again in five minutes, and I'll write again at 10:15." I don't name a cause before I have seen it.

### 21. How can a sleeping session block everybody?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Locks belong to the transaction, not to the statement. If the application opens a transaction and then does something else, the session sleeps and the locks stay. The usual causes are a call to another service inside the transaction, an error path without a rollback, a user who is asked something in the middle, or a timeout that nobody cleaned up after.

**"A timeout? Doesn't the timeout roll back?"**

No, and this surprises many people. The timeout happens in the client. It tells the server to stop the statement, and the transaction stays open. `SET XACT_ABORT ON` changes this: SQL Server then rolls back the whole transaction when a statement fails or the client stops it. By default it's off. In a test, a batch with `BEGIN TRANSACTION` and an update ran into the timeout of the client:

| After the timeout | `XACT_ABORT OFF` | `XACT_ABORT ON` |
| --- | --- | --- |
| Open transactions | 1 | 0 |
| Others read the row, connection still open | Blocked | Works |
| Others read the row, after `Dispose()` in .NET | **Still blocked** | Works |
| Others read the row, after the pool has reused the connection | Works | Works |

`CATCH` didn't help either, because after such a stop no more code of the batch runs.

**"Still blocked after Dispose? How is that possible?"**

`Dispose` only puts the connection back into the pool. The session on the server stays, with its transaction. It's cleaned when somebody takes this connection again. In a quiet hour, that can take minutes. This is why every procedure that opens a transaction starts with `SET XACT_ABORT ON`. If .NET opens the transaction with `BeginTransaction`, disposing the transaction object rolls it back.

**"How do you find the line of code?"**

The session shows the program name and the last statement. That statement may be a harmless `SELECT` that ran after the update, so I also look at the locks it holds in `sys.dm_tran_locks`. If every service sets its own `Application Name` in the connection string, I know the service at once. EF Core can write a tag into the query with `TagWith`. Then I search the code for the place that runs this statement and look at what happens between it and the commit.

### 22. Every morning at nine, there is blocking. How do you find the cause?

**Say this:** I make sure that SQL Server records it. I set the option `blocked process threshold` to 5 seconds or more and catch the blocked process report with Extended Events. It contains both sides, the waiting and the blocking session, with their statements. Then I compare the time with jobs, reports and deployments. A fixed time is a strong hint: something is scheduled, or everybody logs in.

**"What else could you use, without having prepared anything?"**

[Query Store](https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store) keeps wait statistics per query and time window, with a category for locks. It must be switched on, which is the default only for new databases since SQL Server 2022. So I see which queries waited, though not for whom. From the application, traces show which requests were slow at nine. Together with the list of jobs, that is often enough.

**"It's a report that reads for ten minutes. What do you change?"**

A reader shouldn't block writers at all. With RCSI or `SNAPSHOT`, it doesn't. I'd also ask whether the report needs the live data, or whether a copy from last night or a read replica is enough. And I look at its plan, because a report that reads less is finished earlier.

**"And if it's a job that updates everything?"**

Portions, with a commit after each. If it can run at four instead of nine, that costs nothing. But I don't rely on the time alone, because the data grows, and one day the job runs into the morning.

### 23. You add a column, and the whole shop stands still. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `ALTER TABLE` needs a schema modification lock, and this one fits with nothing, not even with `NOLOCK`. If a long query is using the table, the `ALTER` must wait. And while it waits, everybody who comes later waits behind it. So a change of a millisecond stops all requests for as long as the oldest query runs. I set a short lock timeout and try again, instead of waiting in the line.

```text
Session A                   Session B                   Session C
--------------------------  --------------------------  --------------------------
-- a long report
SELECT COUNT(*) AS Pairs
FROM Orders AS a
JOIN Orders AS b
  ON a.Amount = b.Amount
 AND a.OrderDate < b.OrderDate
WHERE a.OrderId < 150000;
-- still running
                            -- the release script
                            ALTER TABLE Orders
                            ADD Note nvarchar(100) NULL;
                            -- waits
                                                        -- every web request
                                                        SELECT Status
                                                        FROM Orders WITH (NOLOCK)
                                                        WHERE OrderId = 1;
                                                        -- waits
-> Pairs 283086516
                            -> done (after waiting)
                                                        -> Status Shipped
```

Session C only reads one row, with `NOLOCK`. It would get along with the report. But it arrived after the `ALTER`, and the line is fair.

**"How do you release the change safely?"**

With `SET LOCK_TIMEOUT` in the script. If the lock isn't free within half a second, the script gives up, the line is free again, and it tries later:

```text
Session A                   Session B                   Session C
--------------------------  --------------------------  --------------------------
-- a long report
SELECT COUNT(*) AS Pairs
FROM Orders AS a
JOIN Orders AS b
  ON a.Amount = b.Amount
 AND a.OrderDate < b.OrderDate
WHERE a.OrderId < 150000;
-- still running
                            -- the release script
                            SET LOCK_TIMEOUT 500;
                            ALTER TABLE Orders
                            ADD Note nvarchar(100) NULL;
                            -> Msg 1222: Lock request
                               time out period
                               exceeded.
                                                        -- every web request
                                                        SELECT Status
                                                        FROM Orders WITH (NOLOCK)
                                                        WHERE OrderId = 1;
                                                        -> Status Shipped
-> Pairs 283086516
```

For some operations, such as an online index rebuild, there is an option `WAIT_AT_LOW_PRIORITY`: they let the others pass while they wait.

**"Does RCSI protect against this?"**

No. Readers with row versions still need the schema stability lock. No isolation level takes that away.

**"Which schema changes are dangerous, even when they get the lock at once?"**

Those that must touch every row, because they hold the lock all the time: many changes of a data type, or a new `NOT NULL` column whose default is different for each row, such as `NEWID()`. With a constant default, a column is usually only noted in the metadata, at least in Enterprise edition and Azure. I measure each change on a copy of the real size. For large ones, I go in steps: add a new empty column, fill it in portions, switch the code, remove the old one.

**"So how do you set the rule for all teams?"**

Every migration script starts with a lock timeout and is written so that it can run twice. Changes that touch all rows need a review. And migrations don't run when an application starts, because then ten instances want the same lock during a release.

## 8. Deadlocks

*Asked in 36 of the 54 sources, more often than anything else in this book*

Anna has the card of the helmet and wants the card of the lamp. Ben has the lamp and wants the helmet. Both are polite and wait. They would wait for ever.

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products
SET Stock = Stock - 1
WHERE ProductId = 1;
-> 1 row
                                           BEGIN TRANSACTION;
                                           UPDATE Products
                                           SET Stock = Stock - 1
                                           WHERE ProductId = 2;
                                           -> 1 row
UPDATE Products
SET Stock = Stock - 1
WHERE ProductId = 2;
-- waits
                                           UPDATE Products
                                           SET Stock = Stock - 1
                                           WHERE ProductId = 1;
                                           -- waits
                                           -> 1 row (after waiting)
-> Msg 1205: Transaction (Process ID ...)
   was deadlocked on lock resources with
   another process and has been chosen as
   the deadlock victim. Rerun the
   transaction.
```

![Two sessions, each holding one row and wanting the other one](images/deadlock.svg)

*Neither can go on, and neither will let go. That is the difference from normal blocking, which ends by itself.*

In SQL Server, a **deadlock monitor** walks through the office every few seconds. If it finds such a circle, it picks one of the sessions as the victim, rolls back that transaction, and sends error 1205. The other one goes on.

**Remember:** A deadlock is a circle of sessions that wait for each other. SQL Server breaks it by rolling back one of them completely.

### 24. What is a deadlock, and what does SQL Server do about it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Two or more sessions each hold something that another one needs, so no one can go on. Normal blocking ends when the first one commits. A deadlock never would. SQL Server looks for such circles, by default every 5 seconds, and faster after it has found one. It chooses a victim, usually the transaction that is cheapest to roll back, and gives it error 1205. The whole transaction of the victim is undone, so the application must repeat all of it.

**"How long does a user wait until then?"**

In twelve tries of a test, between 1.3 and 4.8 seconds. So even a deadlock with a perfect retry costs a user seconds. That's a reason to prevent the frequent ones, and not only to repeat them.

**"Can you decide who loses?"**

Yes, with `SET DEADLOCK_PRIORITY`. I give a nightly job `LOW`, so that the customer's order survives. It doesn't prevent anything. It only chooses the victim.

**"Can two sessions that only read get into a deadlock?"**

Not with each other over row locks, because shared locks fit together. But a single parallel query can deadlock with itself, because its threads wait for each other. The [documentation lists](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide) locks, worker threads, memory and parallel execution among the resources that can be part of a deadlock.

### 25. The log shows deadlocks every few minutes. How do you find the cause?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I get the deadlock graph. SQL Server records it by itself in the Extended Events session `system_health`. For each side, I read three things: which statement, which lock it holds, and which one it wants. Then I draw the circle on paper. The graph shows only the last statement, so I also look in the code for what the transaction did before, because that's where the held lock comes from.

This is the graph of the example, shortened from XML to text:

```text
Process A  (victim)
  isolation level: read committed (2), log used: 296
  waits for: U lock
  statement: UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 2;
Process B
  isolation level: read committed (2), log used: 304
  waits for: U lock
  statement: UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 1;
Resource 1: key lock on Products, index PK_Products
  held by B with X
  wanted by A with U
Resource 2: key lock on Products, index PK_Products
  held by A with X
  wanted by B with U
```

Both waited with one statement, but neither of these statements is wrong. The locks they *hold* come from the statement before. You see it only in the code.

**"How do you get the graph out of system_health?"**

With a query on its files or its ring buffer, or in Management Studio under Extended Events. It keeps only the newest events. On a system with many deadlocks, I create my own session for `xml_deadlock_report` that writes into a file. The old trace flags 1204 and 1222 still work, but the documentation [advises against them](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide) on a busy system.

**"You have 400 graphs from one night. Do you read them all?"**

No. I group them by the two statements and the indexes. Usually two or three patterns cause nearly all of them. I start with the most frequent one, unless a rare one hits the payments.

**"Two statements are in the graph. Which one is wrong?"**

Often neither. The mistake is the combination: a different order, a missing index, or a lock that begins weak and becomes strong. I ask what would make the circle impossible, and change the side that is easier and safer to change.

### 26. One session only reads, the other changes one row, and they deadlock. How?

**Say this:** Because they reach the same row in two ways. The reader starts in a nonclustered index and then fetches the full row from the table. The writer starts at the table and then updates the index. Each holds one and wants the other. A covering index ends it, because the reader no longer goes to the table. RCSI ends it too, because the reader takes no row locks.

The reader asked for the open orders of a customer, and the writer changed the status of one of them. The index was on `(CustomerId, Status)`. After a few seconds:

```text
Process A  (victim)
  isolation level: read committed (2), log used: 0
  waits for: S lock
  statement: SELECT OrderId, Amount FROM Orders
             WHERE CustomerId = 4711 AND Status = 'Open'
Process B
  isolation level: read committed (2), log used: 244
  waits for: X lock
  statement: UPDATE Orders SET Status = ... WHERE OrderId = 4710
Resource 1: key lock on Orders, index PK_Orders
  held by B with X
  wanted by A with S
Resource 2: key lock on Orders, index IX_Orders_Customer
  held by A with S
  wanted by B with X
```

The loop around the statements is left out. Then the same two ran again for ten seconds each, with a changed setup:

| Setup | Deadlocks |
| --- | --- |
| Index on `(CustomerId, Status)` | The first one after 2 to 5 seconds |
| The same index with `INCLUDE (Amount)` | 0 in 10 seconds |
| The first index, with RCSI | 0 in 10 seconds |

**"Which of the two would you take?"**

If this is the only place, the index: small, local and easy to undo. If I see many deadlocks between readers and writers, RCSI, because it removes the whole kind. Ten quiet seconds alone prove little. What convinces me is that the reader no longer needs its second lock.

### 27. How do you prevent deadlocks?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I make the circle impossible or short. All code touches the rows in the same order, for example sorted by product number. Indexes let each statement lock only its own rows. Transactions stay short, with nothing slow inside. If I read and then write, I take the update lock with the read. RCSI removes the deadlocks between readers and writers. What is left gets a retry.

**"An order has five products, and each request sends them in another order. What do you do?"**

I sort them by product number before the first update. Then two orders with the same products meet at the first common one, and the second simply waits. Or I change all five with one statement and a table parameter. That is better, but not a proof, because the plan decides in which order one statement takes its locks.

**"Two teams own two services that write to the same tables, each in its own order. Now what?"**

Then the order is a contract, and nobody has written it down. In the short term, we agree on one order and add retries. In the long term, I ask why two services change the same tables. If one of them owned the data and the other asked it, this deadlock couldn't exist.

**"Would you solve it with a lower isolation level?"**

I look at it first, because `SERIALIZABLE` and `REPEATABLE READ` cause many deadlocks by keeping read locks. If somebody set them without need, for example through `TransactionScope`, I lower them. If they protect a rule, I keep the rule and protect it in another way, such as `UPDLOCK` on one parent row.

### 28. How many deadlocks are acceptable?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Not zero, because in a busy system with locks they can't be ruled out. It depends on what they cost: does a retry handle them, does a user notice, is work lost? A few per day with a clean retry are fine. Even one is too many if the application shows an error or if half a business process is left over. I watch the trend. A sudden rise means that a release or a plan has changed.

**"The team wants to solve all deadlocks with retries. Do you agree?"**

As a safety net, yes, if every retry is counted. As the only answer, no. Each deadlock can cost seconds, the retry adds load at the worst moment, and without a count it hides the rise.

**"How do you explain this to a manager who reads 'deadlock' in a report?"**

"Two orders got in each other's way, and the system repeated one of them automatically. The customer waited about two seconds. That happened 12 times among 80,000 orders, and we're changing the place that causes most of them."

## 9. Long transactions

*Asked in 4 of the 54 sources, and mostly in those for experienced people*

A clerk who keeps the red tags for an hour stops the others. But the damage goes further. As long as one piece of work is in pencil, the office can't throw away the journal pages written since it began, because they may be needed to undo it. And no old copy that somebody may still read can leave the tray.

In a test, one transaction changed all one million orders, and then it was rolled back. Both were measured three times:

| Setting | Update | Rollback |
| --- | --- | --- |
| Default | 2.0 to 2.5 s | 2.0 to 2.3 s |
| Accelerated database recovery | 2.5 to 3.3 s | 1 ms |

By default, the way back takes about as long as the way forward, and the log held about 300 MB for this one transaction. A job that ran for three hours and is stopped now can block for hours more.

With **accelerated database recovery**, **ADR** for short, the old versions of the rows are kept in the database. A rollback only declares them valid again.

**Remember:** A long transaction holds locks, log and row versions. The danger isn't the number of rows alone, but the time until the commit.

### 29. What does a long transaction cost?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Four things. Its exclusive locks stay, so others wait. Without ADR, the log can't be shortened behind it, so it grows until the disk is full. Old row versions can't be cleaned up, so the version store grows. And if it fails, the rollback takes about as long as the work. After a crash, it can also make the start of the database slower. So I keep transactions short and split large changes.

**"The log disk is full. How do you find out whether a transaction is the reason?"**

`log_reuse_wait_desc` in `sys.databases` says why the log can't be shortened. In the test it showed `ACTIVE_TRANSACTION`. Then `sys.dm_tran_active_transactions` with its start time leads me to the oldest one. If it shows `LOG_BACKUP` instead, the backups of the log are missing, and killing sessions doesn't help.

**"Should you always switch on ADR?"**

It's on in Azure SQL, and on my own servers I'd test it where long transactions or slow restarts are a problem. Besides the fast rollback, a restart no longer depends on the oldest transaction, and [the log can be shortened](https://learn.microsoft.com/en-us/sql/relational-databases/accelerated-database-recovery-concepts) in spite of it. It costs space in the database and some work for each change: in the test, the update took a little longer. A long transaction also keeps its versions from being cleaned up, so ADR isn't a licence for long transactions. In SQL Server 2025, ADR is also the condition for optimized locking.

### 30. The code calls the payment service inside the transaction. What do you say in the review?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** That the locks now depend on somebody else's server. Normally the call takes 200 ms. On a bad day it takes 30 seconds, and all orders for the same product wait. A rollback also can't take the payment back. I split it: first a short transaction that saves the order as "payment pending", then the call without a transaction, then a second short one that saves the result.

**"And if the process dies between the call and the second transaction?"**

Then the order says "pending", and we don't know if money moved. That's why I send the payment with an idempotency key that was saved in the first transaction. A job looks for orders that are pending too long, asks the payment service with the same key, and finishes them. The state is visible in the table, and nothing is lost.

**"Isn't that more complicated than one transaction?"**

Yes, but the one transaction only looked simple. It had the same gap: the payment succeeds, and then the commit fails. The difference is that it left no trace. We pay for the extra state because two systems can't share one commit.

**"What about writing a message to a queue inside the transaction?"**

The same problem in another dress. If the commit fails, the message is already out. I write the message into an outbox table in the same transaction, and a worker sends it afterwards. Then both are saved, or neither.

### 31. You must change 50 million rows in a live system. How?

**Say this:** In portions of a few thousand rows, each in its own transaction, along the clustered key. So I never reach a table lock, the log can be shortened in between, and I can stop at any time. Each portion must be safe to repeat, and I save the progress in a table. I measure the first ones, watch the log, the version store and the replicas, and pause when they fall behind.

```sql
DECLARE @from int = 0, @step int = 3000, @last int;
SELECT @last = MAX(OrderId) FROM Orders;
WHILE @from < @last
BEGIN
    UPDATE Orders
    SET Status = 'Archived'
    WHERE OrderId > @from AND OrderId <= @from + @step
      AND Status = 'Shipped';               -- safe to run twice
    SET @from += @step;
    WAITFOR DELAY '00:00:00.050';           -- let the others through
END;
```

The example leaves out the saving of `@from`, so after a stop, it would begin again from the start.

**"How long will it take?"**

50 million rows in portions of 3,000 are about 17,000 rounds. The pauses of 50 ms alone take 14 minutes. I measure the first hundred rounds and calculate the rest, and I say it as a range, because the evening is quieter than the afternoon.

**"Why along the key, and not UPDATE TOP (3000) in a loop?"**

`TOP` has to search for the rows that are left, and with each round it walks over more rows that are already done. The range on the key reads each part once. It also makes the progress easy to see: we're at order 1,200,000.

**"During these hours, half of the rows are old and half are new. Is that a problem?"**

It's the main question. The application must understand both states while the change runs. So I release the code that can read both first, then change the data, and then remove the old way. If the business needs one moment at which everything changes, portions are the wrong tool. Then I prepare the new values in a second column or table and switch the reader.

**"You killed the job, and the table is still blocked. What now?"**

It's rolling back. The session shows the command `KILLED/ROLLBACK`, and `KILL 53 WITH STATUSONLY` gives an estimate. I can't speed it up. Restarting the server doesn't help, because the same work is waiting after the start, and then perhaps the whole database is unavailable. I tell everybody the estimate, and see which parts of the application can run without this table.

## 10. From the application

*Retries, idempotency and application code were asked about in 10 of the 54 sources*

Most transactions of a .NET system are not written in SQL. They're made by EF Core, by a library or by an attribute, and few people in the team can say which isolation level they run at. That's a good question to ask yourself before somebody else does.

**Predict.** A program takes a connection, runs one transaction at `SERIALIZABLE`, commits it and closes the connection. Then another part of the program opens a connection and asks for its isolation level. What is the answer?

```sql
await using (var first = new SqlConnection(cs))
{
    await first.OpenAsync();
    Console.WriteLine($"new connection:       {await Level(first)}");
    await using var t = first.BeginTransaction(IsolationLevel.Serializable);
    await t.CommitAsync();
}
await using (var second = new SqlConnection(cs))
{
    await second.OpenAsync();
    Console.WriteLine($"reused from the pool: {await Level(second)}");
}
```

```text
new connection:       READ COMMITTED
reused from the pool: SERIALIZABLE
```

The second part gets `SERIALIZABLE`, although nobody there asked for it. The connection came out of the pool, and the level of the previous user was still set. Who is affected? In the same test, `BeginTransaction()` in .NET set the level back to `READ COMMITTED`, even without naming one. But single commands and a `BEGIN TRANSACTION` written in SQL ran at `SERIALIZABLE`, and so did a plain EF Core query after an EF Core transaction at this level, and a `SaveChanges` with only one row, for which EF Core opens no transaction.

So one method that needs a high level can make others wait, at random. And the cause of such a wait can't be found in the code that shows it.

**Remember:** Know which level your code runs at, who opens the transaction, and what happens when it must run a second time.

### 32. What does EF Core do about concurrency?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `SaveChanges` runs all its changes in one transaction, normally at `READ COMMITTED`. It doesn't protect the time between my query and the save. For that, I mark a `rowversion` property with `[Timestamp]`. EF Core then adds the old version to the `WHERE`, and throws `DbUpdateConcurrencyException` if no row was changed. I open my own transaction only if several saves or raw statements belong together.

This is what EF Core sent for a changed stock, and what came back after somebody else had changed the price:

```text
UPDATE [Products] SET [Stock] = @p0
      OUTPUT INSERTED.[Version]
      WHERE [ProductId] = @p1 AND [Version] = @p2;
DbUpdateConcurrencyException: The database operation was expected to affect 1 row(s)
```

**"The form was open for ten minutes. How does EF Core know the old version?"**

It doesn't. If I load the row again and save, EF Core compares with the version of a moment ago, and the change of my colleague is lost. So the version goes to the browser and comes back, and I set it as the original value: `db.Entry(product).Property(p => p.Version).OriginalValue = form.Version`. Otherwise I only protect the milliseconds between loading and saving.

**"Does that also work with ExecuteUpdate?"**

Not by itself. `ExecuteUpdate` sends an `UPDATE` directly, without loaded entities, so there is no old version to compare. I write the condition myself, and I must look at the number of changed rows. For a stock, that's exactly what I want: `Where(p => p.ProductId == id && p.Stock > 0)`.

**"What do you do in the catch block?"**

It depends on the action. For a person who edits a form, I show both versions and let them decide. For a calculation, I load the row again, calculate again and save again, a few times at most. I never copy the new version number onto the old values just to make the error disappear, because then the last one wins again.

### 33. Which isolation level does your code run at, and how do you know?

**Say this:** I can ask the server: `sys.dm_exec_sessions` shows the level for each session. By default it's `READ COMMITTED`, but there are two traps. `TransactionScope` uses `SERIALIZABLE` if I don't say otherwise. And a connection from the pool keeps the level of its last user. So I begin transactions in .NET, with the level written down. And code that raises the level sets it back before it closes the connection, because single commands get what the last user left.

**"Is the pool behaviour still true in the newest version?"**

It was true in a test with `Microsoft.Data.SqlClient` 6.1 and 8.0 against SQL Server 2025. The documentation says that code should [set the state that it needs](https://learn.microsoft.com/en-us/sql/connect/ado-net/sql-server-connection-pooling) in its own unit of work. That's the rule I follow, because it's right in every version.

**"How do you use TransactionScope, then?"**

With both options written down: `IsolationLevel.ReadCommitted`, and `TransactionScopeAsyncFlowOption.Enabled`, because otherwise it doesn't work across an `await`. I put this into one small helper that all teams use. For new code with EF Core, I prefer `BeginTransactionAsync`, because one sees what happens.

**"What happens if two connections take part in one TransactionScope?"**

Then it may become a distributed transaction. On modern .NET, that [works only on Windows and must be allowed](https://learn.microsoft.com/en-us/dotnet/api/system.transactions.transactionmanager.implicitdistributedtransactions) explicitly. In a Linux container, it fails. It's usually an accident, because somebody opened a second connection inside the scope.

### 34. How do you repeat a transaction safely?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I repeat the whole transaction, not the last statement, because after a deadlock everything is rolled back. I read again as well, because the old values may be wrong. There are few attempts, with a random pause that grows. I repeat only errors that can pass, such as 1205 or 3960, which EF Core does by itself when retries are switched on. And I make the action idempotent, because after a lost connection I can't know whether the commit arrived.

```sql
public class ReservationService(IDbContextFactory<ShopContext> factory)
{
    public async Task<bool> ReserveAsync(
        Guid requestId, int customerId, int productId, CancellationToken ct)
    {
        await using var outer = factory.CreateDbContext();
        var strategy = outer.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async token =>
        {
            // A new context for each attempt: no old values, no old changes.
            await using var db = factory.CreateDbContext();
            await using var tx = await db.Database.BeginTransactionAsync(token);

            // The same request again? Then the work is already done.
            if (await db.Requests.AnyAsync(r => r.RequestId == requestId, token))
                return true;
            db.Requests.Add(new Request { RequestId = requestId });
            db.Reservations.Add(new Reservation
                { CustomerId = customerId, ProductId = productId });
            await db.SaveChangesAsync(token);

            // The busiest row comes last, so its lock is short.
            var taken = await db.Products
                .Where(p => p.ProductId == productId && p.Stock > 0)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(p => p.Stock, p => p.Stock - 1), token);
            if (taken == 0) return false;   // sold out: all is rolled back

            await tx.CommitAsync(token);
            return true;
        }, ct);
    }
}
```

**"Why a new DbContext for each attempt?"**

Because the old one remembers. It holds the values from the failed attempt and believes that some changes are still open. A new one starts with nothing and reads the current state.

**"Why can't you simply switch on EnableRetryOnFailure?"**

That works for single queries and single saves. If I open my own transaction, EF Core refuses with "does not support user-initiated transactions", because it doesn't know what must be repeated. With `CreateExecutionStrategy().ExecuteAsync(...)`, I give it the whole block. I need both: `EnableRetryOnFailure` in the configuration decides what is repeated and how often, and `ExecuteAsync` marks what belongs together. Without the first, the block runs only once. In a test with two transactions that deadlocked on purpose, both finished, with three attempts in total. Without the retry, one failed with 1205.

**"The connection breaks exactly during the commit. What now?"**

Then I don't know the result. It may be saved, and only the answer got lost. A blind retry could do the work twice. That's what the table `Requests` is for: the number of the request is written in the same transaction as the work. The next attempt looks for it, finds it and says "already done".

**"And if the same request comes twice at the same time?"**

Then both look, and both find nothing. But the primary key lets only one of them in. In a test, five equal requests came at once: four answered "done", one got error 2627, and the stock went down by exactly one. The caller, or a middleware, handles 2627 like "done before" and reads the result. The check at the beginning makes the normal case pleasant, and the key makes it correct.

**"Where in the system do you retry?"**

In one place only. If the browser, the gateway, the service and the data layer each try three times, one failure becomes 81 calls, and that at a moment when the database is already in trouble. I choose the layer that knows the whole action.

### 35. Who should begin and end the transaction?

**Say this:** The layer that knows the business action, usually the handler of the command or request. It begins the transaction as late as possible and ends it as early as possible. Reading, validating and calling others happen before. A repository doesn't commit by itself, because it doesn't know whether something else belongs to the action.

**"What do you think of one transaction for every web request, by middleware?"**

It's comfortable, and it holds the locks for the whole request: while the answer is built, while other services are called, even for pages that only read. For a small internal system, I can live with it. For a shop, I'd open it only for commands, inside the handler, and check in tests that nothing slow happens in it.

**"Two repositories, one DbContext. Do they share the transaction?"**

Yes, if they get the same context from the same scope. One `SaveChanges` at the end then saves both. If each repository calls `SaveChanges` itself, there are two transactions, and the second can fail after the first is final. I'd move the save out of the repositories.

## 11. Many users at once

*Asked in 12 of the 54 sources, often without the word "lock": "Design it for a flash sale"*

A thousand customers want a thousand different products: the database hardly notices. A thousand customers want the same helmet: they stand in one line, no matter how many processors the server has. **A lock on one row turns the system into a system with one worker.**

How fast is this one worker? It depends only on how long each one keeps the red tag. In a test with 16 clients, each changed the stock and then kept the transaction open for some time:

| Lock held for | One row: sales per second | Ten rows: sales per second |
| --- | --- | --- |
| Only the update and the commit | 342 to 835 | not measured |
| 5 ms | 130 to 132 | not measured |
| 20 ms | 44 | 293 to 316 |
| 100 ms | 10 | not measured |

In the first line, the lock still covers the way of the commit from the application to the server. That is why the single `UPDATE` of chapter 6, which commits by itself, came to more than 1,100.

This is simple arithmetic. If each one needs 20 ms, one second has room for 50. No index and no larger server changes that. Only two things help: **hold the lock for a shorter time, or have more than one row.**

**Remember:** The highest rate for one row is one second divided by the time the lock is held. Calculate it before you design anything.

### 36. Everybody wants the same row. How do you design for that?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** First I calculate: how long is the row locked, and how many changes per second do we need? Then I shorten the time. Everything slow leaves the transaction, and the hot row is changed last. If that isn't enough, I divide the row: ten stock rows for one product, and each buyer takes one at random. Or I only insert entries and add them up later. If the demand is far above that, a queue takes the requests, and one worker handles them in groups.

**"Why does it help to change the hot row last?"**

The lock begins with the change and ends with the commit. If the order and its lines are inserted first and the stock is changed at the end, the lock covers one statement and the commit, not the whole transaction. If an order has several products, their fixed order still counts, because it prevents deadlocks. "Last" then means that all stock updates come after the inserts. In the test, 5 ms or 20 ms made the difference between about 130 and 44 sales per second.

**"Ten stock rows: what do you do when one of them is empty?"**

I try another one. Near the end of the stock, a buyer may have to look at several, and "sold out" needs a look at all ten. So this pays off for large stock and high demand. The total for display is a sum, and it may be a little old. For the last pieces, I can move everything back into one row.

**"And the balance of an account that every booking touches?"**

There I use a ledger: each booking is a new row, and inserts of different rows don't wait for each other. The balance is calculated from the last closing plus the new entries. It gets harder when a booking needs "enough money", because that's a rule over many rows. Such an account must still stand in one line, but I'd do this only for accounts with a limit, and not for the company's own account, which nearly every booking touches.

**"Isn't the end of the table the next hot spot?"**

It can be, with a growing key and very many inserts. Then sessions wait for the last page in memory, a `PAGELATCH_EX` wait, not a lock. Since SQL Server 2019, the index option [`OPTIMIZE_FOR_SEQUENTIAL_KEY`](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-index-transact-sql) helps there. I wouldn't start with it, because few systems ever reach that point.

**"The flash sale starts at noon with 50,000 requests per second for 500 pieces. Does this design hold?"**

The database shouldn't see 50,000. 49,500 of them will get nothing, so I turn them away early: a counter in Redis or a waiting room lets perhaps 600 through. These go to the database, and there the atomic update decides. At the measured 130 or more per second, 600 take less than five seconds, so one row is enough here. If somebody doesn't pay in time, the piece goes back, and the next one is let in. If the counter in front is wrong, somebody waits for nothing, but nothing is sold twice. The fast layer is allowed to be wrong, and the slow one isn't.

### 37. Can you use a table as a queue?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Yes, for moderate amounts, and it has one great advantage: the job and the business data are saved in the same transaction. Each worker takes one row with `READPAST`, so it skips rows that others have locked. If a worker dies, its transaction is rolled back, and the job is free again. For long jobs, I don't hold the transaction. I note "taken by me until 10:15" instead.

**"What is wrong with SELECT TOP (1) ... WHERE Status = 'New', and then an UPDATE?"**

Two workers can read the same row before one of them changes it, and the email goes out twice. Reading and taking must be one step, as in `DELETE ... OUTPUT` or `UPDATE ... OUTPUT`. One more trap: `READPAST` is [only allowed](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table) at `READ COMMITTED` and `REPEATABLE READ`. A worker that gets a connection with `SERIALIZABLE` from the pool fails.

**"Show me how several workers share the table."**

```text
Session A                   Session B                   Session C
--------------------------  --------------------------  --------------------------
BEGIN TRANSACTION;
DELETE TOP (1) FROM Jobs
  WITH (ROWLOCK, READPAST)
OUTPUT deleted.JobId,
       deleted.Work;
-> JobId  Work
   -----  ------------
       1  Send email 1
                            BEGIN TRANSACTION;
                            DELETE TOP (1) FROM Jobs
                              WITH (ROWLOCK, READPAST)
                            OUTPUT deleted.JobId,
                                   deleted.Work;
                            -> JobId  Work
                               -----  ------------
                                   2  Send email 2
-- the worker crashes
ROLLBACK;
                                                        DELETE TOP (1) FROM Jobs
                                                          WITH (ROWLOCK, READPAST)
                                                        OUTPUT deleted.JobId,
                                                               deleted.Work;
                                                        -> JobId  Work
                                                           -----  ------------
                                                               1  Send email 1
```

Two workers got two different jobs, without waiting. Session A crashed, and its job went to the next one. The same delete without `READPAST` makes the second worker wait until the first is finished.

**"One job fails every time. What does your queue do?"**

With a plain rollback, it comes back for ever and keeps a worker busy. So I count the attempts, in a step that commits even if the job fails. After five, the job moves to a table for failed jobs, and somebody gets an alert. There it can be repaired and put back.

**"'Taken until 10:15.' Now it's 10:16, and the first worker is still running."**

Then another one takes the job, because nobody can tell slow from dead. Each time it's taken, the job gets a new token, and the worker finishes with `WHERE JobId = @id AND Token = @mine`. The late one changes 0 rows and knows that it has lost. What it did outside, such as sending the email, may still happen twice. So that action needs its own key.

**"Is the order guaranteed?"**

No. `READPAST` skips locked rows, and a job that comes back is done later than its neighbours. Also, `DELETE TOP (1)` without an order takes any row. If the order matters for each customer, I make sure that only one worker handles one customer at a time. If it matters for everything, there can only be one worker.

**"When do you move to a real message broker?"**

When several systems need the same message, when there are thousands per second, or when workers shouldn't have access to the database. I often keep the table anyway, as the outbox: it's filled in the transaction, and a worker carries the entries to the broker.

### 38. What does optimized locking change?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It's new in SQL Server 2025 and always on in Azure SQL Database. A transaction holds one lock on its own transaction number instead of one for each row. So there is hardly any escalation and little lock memory. With RCSI, an `UPDATE` also checks its condition on the last committed version first, and locks only rows that fit. So two updates of different rows no longer block each other just because an index is missing.

The delete of 10,000 rows from chapter 4 held this:

```text
Resource  Mode  Locks
--------  ----  -----
OBJECT    IX        1
XACT      X         1
```

`XACT` is the lock on the transaction. And the two updates for customers 4711 and 815, without an index:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Orders SET Status = 'Paid'
WHERE CustomerId = 4711;
-> 10 rows
                                           UPDATE Orders SET Status = 'Paid'
                                           WHERE CustomerId = 815;
                                           -> 10 rows
ROLLBACK;
```

**"So we don't need the index any more?"**

We do. The update still reads a million rows. It only doesn't make others wait while it does.

**"Is it on after an upgrade to 2025?"**

No. On my own server, it's [off by default](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optimized-locking) and switched on for each database. It needs accelerated database recovery first, and it has its full effect only with RCSI. Standard edition [has it, too](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025).

**"Can it change results?"**

Yes, where code relied on waiting. In this test, session B sets a new price for everything that is sold out:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0
WHERE ProductId = 1;
-> 1 row
                                           UPDATE Products SET Price = 5
                                           WHERE Stock = 0;
                                           -> 0 rows
COMMIT;
```

Without it, B waits and then finds the helmet, because it's sold out after the commit. With it, B checks the committed version, sees a stock of 10 and passes. Both are correct for `READ COMMITTED`. But "it always worked" isn't a guarantee. So I treat it like RCSI: test the places that decide about one row by looking at another.

**"What does it not solve?"**

Two changes of the same row still wait for each other, so a hot row stays hot. Long transactions, schema locks and wrong logic stay as well.

### 39. Why not use SERIALIZABLE everywhere?

**Say this:** For correctness, it would be the easiest choice, and some databases are built for it. In SQL Server, it works with locks that stay until the end. So readers block writers, ranges block inserts, and a read followed by a write leads to deadlocks. In the load test, selling one product at `SERIALIZABLE` came to about one sale per second or less. I use it for a few rules that need it, with an index and a retry.

**"So the lower level is a compromise with correctness?"**

It's a division of work. The database gives me a cheap default, and I protect the critical steps on purpose. The risk is that somebody overlooks one. That's why these steps belong in few places, with a comment and a test with parallel calls.

**"Would you give another answer for a small internal system?"**

Yes. With ten users, `SERIALIZABLE` and a retry can be the most sensible choice. Conflicts are rare, and nobody has to think about anomalies. The price depends on how often people meet over the same data, not on the size of the company.

## 12. Beyond one database

*Transactions over several services were asked about in 11 of the 54 sources*

The order is in one database, the payment in another system, the stock in a third. There is no box of cards that all of them share, and no pencil that they rub out together. This chapter stays with one question: what replaces the transaction? The design of messages and services is a subject of its own.

### 40. An order touches three services. How do you keep them consistent?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Not with one transaction. Each service has its own short, local transaction. The steps are connected by messages, and if a later step fails, the earlier ones are balanced by a counter-action: release the stock, give the money back. This is a saga. It needs an outbox, so that no message is lost, and idempotent receivers, because messages can come twice. The price is that others can see the state in between.

**"Why not a distributed transaction with two-phase commit?"**

In the first phase, everybody promises to commit, and in the second, everybody does. Between the two, all of them hold their locks and wait for the coordinator. If it fails at that moment, the locks stay. So the slowest and the weakest system decide for all. Many services, such as message brokers and web APIs, don't take part in it anyway. Between two SQL Server databases on one instance, on the other hand, a normal transaction works, and there it can be the simplest solution.

**"First ask whether they must be three services. Would you say that in an interview?"**

Yes. If two pieces of data must always change together, that's a sign that they belong together. A saga between services that always change at the same time buys the difficulties of distribution without its advantages. I'd say it as a question, and accept that the borders sometimes exist for good reasons.

### 41. A saga has no isolation. What does that mean in practice?

**Say this:** After the first step, everybody can see its result, although the whole may still fail. In one database, it would be in pencil. So I make the state in between visible and honest: the order is "pending", the stock is "reserved" and not "sold". Other parts of the system must know these states and may not treat them as final.

**"Two sagas want the last helmet. What happens?"**

The local transaction of the stock service decides, with the same atomic update as always. The second saga gets "no", and starts its counter-actions. So the rules of chapter 6 don't disappear. They work inside each service.

**"What if a counter-action fails?"**

It's repeated until it works, so it must be idempotent. If it can't work, for example because the bank account was closed, the case goes to a person, with all details. I plan for this from the beginning, because it will happen.

### 42. You add a read replica. What changes for your transactions?

**Say this:** Readers move away from the primary, so they no longer block or load it. But the replica is behind, usually a little and sometimes a lot. A user who saves and then reads from the replica may not see the change. So I read from the primary directly after a write, and in every place that decides something. The replica is for lists, search and reports.

**"The replica runs with synchronous commit. Then it's never behind, is it?"**

It is. Synchronous means that the log has [arrived safely](https://learn.microsoft.com/en-us/sql/database-engine/availability-groups/windows/availability-modes-always-on-availability-groups) on the other server before the commit is confirmed. Applying it to the data happens afterwards. So nothing is lost in a failover, as long as the replica was in step, but a read can still be old.

**"What does synchronous commit cost?"**

Each commit waits for the network and for the log of the other server. With the replica in the same region, that's about one or a few milliseconds, and between continents more than a hundred. While it waits, the transaction keeps its locks. So on a hot row, the distance to the replica directly lowers the highest rate. That connects chapter 11 with the choice of the data centre.

**"Does a long report on the replica block anything?"**

It reads row versions, so it doesn't block the data changes that arrive. But a schema change can wait for it, because the report holds a schema lock. And a long report [keeps deleted rows from being cleaned up](https://learn.microsoft.com/en-us/sql/database-engine/availability-groups/windows/active-secondaries-readable-secondary-replicas-always-on-availability-groups) on the primary. "It's only on the replica" isn't completely true.

## 13. Deciding for a whole system

*Architects are asked less "What is ...?" and more "What do you choose, what does it cost, and how do you bring it to twelve teams?"*

This table is a start for discussions. It joins the chapters before:

| Situation | First choice | Why not the others |
| --- | --- | --- |
| A counter or a stock | One `UPDATE` with its condition | A read before it opens a gap |
| A person edits a form | Version column, `409` on conflict | A lock would wait for a person |
| Read, calculate for a moment, write | `UPDLOCK` on the row | Many retries if conflicts are common |
| A rule over several rows | A constraint if possible, or a lock on the parent row | `SNAPSHOT` allows write skew |
| A report with several queries | `SNAPSHOT`, or a replica | `NOLOCK` gives numbers that never existed |
| A long business process | A state column and several short transactions | An open transaction holds locks and log |
| Two services | Local transactions, outbox, idempotency | Two-phase commit ties them together |
| One job at a time | `sp_getapplock` | A lock in memory knows only one server |

### 43. What is your concurrency strategy for a new system?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** RCSI on from the first day, because switching it on later is the expensive part. `READ COMMITTED` is the default for everybody. Business actions are short transactions in the command handlers, and nothing slow happens inside. Entities that people edit have a version column. Rules live in constraints where that's possible. Every command carries a request number, so it can be repeated. The few exceptions are written down with their reason.

**"Which questions do you ask before you decide?"**

Where do users really meet over the same data? What is the damage if a number is wrong for a second, and what if it's wrong for ever? How many changes per second hit the most wanted row? Who else writes to these tables? With the answers, I know which three or four places need care. The rest can follow the default.

**"How do you make sure that twelve teams follow it?"**

The easy way must be the right one. A shared package sets the isolation level, the retry and the application name. The project template has RCSI and `XACT_ABORT` in it. An architecture test finds a `TransactionScope` without a level. A short decision record explains why. And dashboards show lock waits per service, so each team sees its own effect.

**"A team says that the version column slows them down, and that conflicts never happen. Do you insist?"**

I ask for the number. If the column exists, conflicts are counted, and perhaps there are really none. If it doesn't exist, "never" only means that nobody noticed. The cost is eight bytes for each row and one error case. For money and contracts, I insist. For a user's display settings, the last one may win.

### 44. You take over a system with NOLOCK on every query. What do you do?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I first find out why it was added, usually because readers and writers blocked each other years ago. Removing it everywhere at once would bring the blocking back. So I switch on RCSI first, after the checks from chapter 5. Then the hint has no purpose any more, and we remove it step by step, starting with queries about money and stock. New code doesn't get it, and a rule in the build makes sure of that.

**"Does RCSI switch NOLOCK off?"**

No. The hint wins, and the query still reads uncommitted data. So RCSI alone changes nothing for these queries. That is why the second step is needed.

**"How do you convince somebody who doesn't want to pay for this?"**

With one wrong number. I look for a report that didn't match, or show the effect on a copy of their own data. Then I compare: the change costs some weeks alongside other work, and it can be done in small parts. A wrong stock or a wrong payout costs trust. If the data is really unimportant, I say so, and we leave it.

### 45. How do you test for concurrency bugs?

**Say this:** On three levels. For each critical rule, there's an integration test on a real SQL Server that starts many equal calls at once and then checks the rule: twenty buyers, eight pieces, exactly eight sold. For the order of single steps, I hold one transaction open on purpose and start the second. And a load test with realistic hot rows shows the waits. An in-memory database can't find any of this.

**"The parallel test is green. Is the code correct?"**

Not proven. It may never have hit the bad moment. So I make the gap larger in the test, for example with a delay between read and write, and check that the test fails without the protection. A test that has never been red tells me little.

**"And in production?"**

I check the rules in the data. A small job compares every night: stock at the beginning, plus deliveries and returns, minus sales, equals the stock now, and no customer has more than three reservations. It finds errors that no test has thought of, and it finds them after one day instead of one year.

### 46. What do you monitor?

**Say this:** The age of the oldest open transaction, because it's behind most of the trouble in this book. Then lock waits, sessions that are blocked for more than a few seconds, deadlocks per hour, retries and version conflicts per service, the size of the version store, and the use of the log. I set an alert on the age and on blocking. The others are trends that I look at after a release.

**"Which limit do you set for the oldest transaction?"**

It depends on the system. For a shop, I'd start with one minute as a warning, and I'd exclude known jobs by name. The exact number matters less than the talk about it: which transaction in our system is allowed to last a minute, and why?

**"Deadlocks went from 5 to 50 per hour after a release. Do you roll back?"**

I look at the effect first. If retries catch them and the response times are fine, I have time to read the graphs, and the new pattern usually points to the change. If users see errors or the number is still growing, I roll back and analyse later. We should agree on such a limit before the release, because nobody decides well in the middle of an incident.

## 14. Quick answers to rarer questions

### 47. How do a lock and a latch differ?

**Say this:** A lock protects the logic of my data, and it stays until the statement or transaction is finished. A latch protects a page in memory while somebody reads or changes it, for microseconds, and I can't control it. Waits called `LCK_...` are locks. `PAGELATCH_...` are latches, often on tempdb or on the last page of a table. `PAGEIOLATCH_...` means waiting for the disk.

### 48. What is an implicit transaction?

**Say this:** With `SET IMPLICIT_TRANSACTIONS ON`, the first statement opens a transaction by itself, and it stays open until somebody commits. Some drivers and tools use it. If a developer comes to SQL Server and forgets the `COMMIT`, the result is the sleeping head blocker of chapter 7. The default is off: each statement commits by itself.

### 49. What happens with nested transactions?

**Say this:** They only look nested. A second `BEGIN TRANSACTION` raises the counter `@@TRANCOUNT`, and the inner `COMMIT` lowers it again. Nothing is saved until the counter reaches zero. A `ROLLBACK`, on the other hand, undoes everything at once, no matter where it stands. So a procedure that rolls back also ends the transaction of its caller.

```text
Session A
------------------------------------------------------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Stock = 5 WHERE ProductId = 1;
BEGIN TRANSACTION;
UPDATE Products SET Stock = 5 WHERE ProductId = 2;
COMMIT;                               -- the inner one: only counts down
ROLLBACK;                             -- undoes both
SELECT ProductId, Stock, @@TRANCOUNT AS OpenTransactions
FROM Products WHERE ProductId <= 2;
-> ProductId  Stock  OpenTransactions
   ---------  -----  ----------------
           1     10                 0
           2     10                 0
```

### 50. What does a savepoint do?

**Say this:** `SAVE TRANSACTION` sets a mark, and I can roll back to it without losing what came before. The transaction stays open, and it keeps the locks. It doesn't help after an error that has broken the transaction, and with `XACT_ABORT ON`, most errors do. EF Core sets a savepoint by itself when I call `SaveChanges` inside my own transaction.

### 51. Can CREATE TABLE be rolled back?

**Say this:** Yes. In SQL Server, changes to tables belong to the transaction, and even `TRUNCATE` can be undone. This is useful for migration scripts: all steps or none. The price is the schema lock, which stays until the end. So a migration with several steps in one transaction blocks everybody who uses these tables. A few commands, such as `ALTER DATABASE`, aren't allowed inside.

```text
Session A
------------------------------------------------------------------------------------
BEGIN TRANSACTION;
CREATE TABLE Coupons (Code char(8));
TRUNCATE TABLE Reservations;
ROLLBACK;
SELECT OBJECT_ID('Coupons') AS Coupons,
    (SELECT COUNT(*) FROM Reservations)
        AS Reservations;
-> Coupons NULL, Reservations 4
```

### 52. What is two-phase locking?

**Say this:** The rule behind locks and serializability. In the first phase, a transaction only takes locks, and in the second it only gives them back. If everybody keeps to it, the result is as if they ran one after another. SQL Server uses the strict form for writes: all exclusive locks stay until the end. It isn't the same as two-phase *commit*, which connects several systems.

### 53. What are livelock and starvation?

**Say this:** In a livelock, everybody is busy and nobody gets ahead, for example when two clients repeat a transaction in the same rhythm and always disturb each other. A random pause solves it. Starvation means that one session never gets its turn. SQL Server's lock queue is mostly first come, first served, so a writer isn't passed for ever by new readers. The price is the long line behind a waiting `ALTER TABLE`.

### 54. Which lock hints should one know?

**Say this:** I use few, and each one with a reason in a comment. `UPDLOCK` is for reading before a change, `READPAST` for queues, and `HOLDLOCK` when the gap must be locked, too. I don't use `NOLOCK` for decisions, and `ROWLOCK` is only a wish.

| Hint | What it does |
| --- | --- |
| `UPDLOCK` | Reads with an update lock that stays: "I'm going to change this" |
| `HOLDLOCK` | `SERIALIZABLE` for this table: also covers the gaps |
| `READPAST` | Skips locked rows, for queues |
| `READCOMMITTEDLOCK` | Waits for the current value, even with RCSI |
| `ROWLOCK` | Prefers row locks. Escalation is still possible |
| `TABLOCK` | Locks the table on purpose, for example for a load at night |
| `XLOCK` | An exclusive lock already for reading. Rarely needed |

### 55. Do memory-optimized tables solve locking?

**Say this:** They work without locks and latches. Each change creates a new version, and a conflict gives an error that I must retry. So they help with very many short transactions and with latch contention. They don't help with a wrong design: two changes of the same row still conflict. There are also limits on features, and the data must fit into memory. I'd consider them for a measured hot spot, not as a default.

### 56. Which waits show a locking problem?

**Say this:** Everything that begins with `LCK_M_`. The ending names the wanted lock: `LCK_M_S` is a reader that waits, `LCK_M_U` and `LCK_M_X` are writers, `LCK_M_SCH_M` is a schema change, and `LCK_M_SCH_S` is somebody behind it. With optimized locking, there are new names with `XACT`, such as `LCK_M_S_XACT_MODIFY`, so old monitoring scripts may miss them.

### 57. What does SET LOCK_TIMEOUT do?

**Say this:** It limits how long a statement waits for a lock. Then comes error 1222. By default, SQL Server waits without end, and only the client gives up, in .NET after 30 seconds. The trap: 1222 stops the statement and not the transaction, if `XACT_ABORT` is off. Code that ignores the error can commit half of the work. Case 7 in the next chapter shows it.

## 15. Practise: diagnose, predict, decide

### What is wrong here?

Eight cases, as an interviewer would put them on the table. For each one, say aloud: what do you see, what is the cause, and what do you do now and later? The solutions come after the scenarios.

**Case 1.** It's eleven o'clock, and the shop stands still. "Session 62 blocks everybody. Should we kill it?"

```text
Session  BlockedBy  Status   OpenTran  Waits        WaitMs  LastStatement
-------  ---------  -------  --------  -----------  ------  ------------------------
     61          0  running         0  NULL              0  SELECT COUNT(*) FROM Ord
     62         61  running         1  LCK_M_SCH_M    1070  ALTER TABLE Orders ADD N
     63         62  running         0  LCK_M_SCH_S     672  SELECT Status FROM Order
     64         62  running         0  LCK_M_SCH_S     378  SELECT Status FROM Order
```

**Case 2.** "Both sessions use one table, and in it only one row. And they still deadlock. Is this a bug in SQL Server?"

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
SET TRANSACTION ISOLATION LEVEL
    REPEATABLE READ;
BEGIN TRANSACTION;
SELECT Stock FROM Products
WHERE ProductId = 1;
-> Stock 10
                                           SET TRANSACTION ISOLATION LEVEL
                                               REPEATABLE READ;
                                           BEGIN TRANSACTION;
                                           SELECT Stock FROM Products
                                           WHERE ProductId = 1;
                                           -> Stock 10
UPDATE Products SET Stock = 9
WHERE ProductId = 1;
-- waits
                                           UPDATE Products SET Stock = 9
                                           WHERE ProductId = 1;
                                           -- waits
-> 1 row (after waiting)
                                           -> Msg 1205: Transaction (Process ID ...)
                                              was deadlocked on lock resources with
                                              another process and has been chosen as
                                              the deadlock victim. Rerun the
                                              transaction.
```

**Case 3.** The disk with tempdb fills up, although nobody has loaded any data. The database uses row versions. These are the version store and the session with the oldest snapshot. The test was short. In real life, the last column would show hours:

```text
DatabaseName  VersionStoreMB
------------  --------------
ShopLocks                699

Status    OpenTran  Seconds
--------  --------  -------
sleeping         1        9
```

**Case 4.** "We wanted to be safe, so we use `SERIALIZABLE` for 'insert it if it doesn't exist'. Now we get deadlocks."

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
SET TRANSACTION ISOLATION LEVEL
    SERIALIZABLE;
BEGIN TRANSACTION;
SELECT COUNT(*) AS Found FROM Products
WHERE ProductId = 2000;
-> Found 0
                                           SET TRANSACTION ISOLATION LEVEL
                                               SERIALIZABLE;
                                           BEGIN TRANSACTION;
                                           SELECT COUNT(*) AS Found FROM Products
                                           WHERE ProductId = 2000;
                                           -> Found 0
INSERT INTO Products
    (ProductId, Name, Price, Stock)
VALUES (2000, N'Basket', 30, 10);
-- waits
                                           INSERT INTO Products
                                               (ProductId, Name, Price, Stock)
                                           VALUES (2000, N'Basket', 30, 10);
                                           -- waits
-> 1 row (after waiting)
                                           -> Msg 1205: Transaction (Process ID ...)
                                              was deadlocked on lock resources with
                                              another process and has been chosen as
                                              the deadlock victim. Rerun the
                                              transaction.
```

**Case 5.** A job deletes old orders at night. On quiet nights the shop stops for a minute, and on busy nights it doesn't. During a quiet night, the job held this:

```text
Resource  Mode  Locks
--------  ----  -----
OBJECT    X         1
```

**Case 6.** "Some customers get the same email twice. But the delete removes each job only once."

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
SELECT TOP (1) JobId, Work FROM Jobs
ORDER BY JobId;
-> JobId 1, Work Send email 1
                                           SELECT TOP (1) JobId, Work FROM Jobs
                                           ORDER BY JobId;
                                           -> JobId 1, Work Send email 1
-- sends the email, then:
DELETE FROM Jobs WHERE JobId = 1;
-> 1 row
                                           -- sends the email, then:
                                           DELETE FROM Jobs WHERE JobId = 1;
                                           -> 0 rows
```

**Case 7.** Session A changes product 2 and hasn't committed yet. Session B sets both stocks to 5, in one transaction. "It was atomic, so either both or none. Why is only one of them 5?"

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0
WHERE ProductId = 2;
                                           SET LOCK_TIMEOUT 200;
                                           BEGIN TRANSACTION;
                                           UPDATE Products SET Stock = 5
                                           WHERE ProductId = 1;
                                           -> 1 row
                                           UPDATE Products SET Stock = 5
                                           WHERE ProductId = 2;
                                           -> Msg 1222: Lock request time out period
                                              exceeded.
                                           COMMIT;
ROLLBACK;
                                           SELECT ProductId, Stock FROM Products
                                           WHERE ProductId IN (1, 2);
                                           -> ProductId  Stock
                                              ---------  -----
                                                      1      5
                                                      2     10
```

**Case 8.** The most wanted product sells 44 times per second, and no more. The team wants to buy a server with twice as many processors.

| Measured during the sale | Value |
| --- | --- |
| Sales per second | 44 |
| Time between the update of the stock and the commit | 20 ms |
| Clients that wait | 15 of 16 |
| Wait type | `LCK_M_U` |

### What do they see?

Six short stories. The price of product 1 is 11 at the beginning of each one. Answer before you read on.

1. A begins a `SNAPSHOT` transaction. B changes the price to 15. Now A reads the price for the first time. Then B changes it to 20, and A reads again. What does A see, both times?
2. The same, but A uses `READ COMMITTED` with RCSI, and reads once before B's first change. B changes the price to 15, and A reads again in the same transaction.
3. RCSI is on. A changes the price to 15 and doesn't commit. A reads it, and then B reads it. What does each one see?
4. A runs at `REPEATABLE READ` and counts the reservations of customer 7: two. B inserts one more for this customer. Does B wait? What does A count now?
5. A inserts a reservation, which gets the number 5, and rolls back. Then A inserts another one. Which number does it get?
6. A writes a line into a table variable, sets the stock of product 1 from 10 to 0, and rolls back. How many lines are in the table variable, and what is the stock?

### Find the faults

This method should sell one piece, take the money and be safe under load. A colleague asks for your review. Take five minutes. There are at least six faults.

```sql
public class CheckoutService(ShopContext db, IPayments payments)
{
    public async Task<string> BuyAsync(int customerId, int productId)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            try
            {
                using var scope = new TransactionScope(
                    TransactionScopeAsyncFlowOption.Enabled);
                var product = await db.Products
                    .SingleAsync(p => p.ProductId == productId);
                if (product.Stock == 0) return "sold out";

                await payments.ChargeAsync(customerId, product.Price);
                product.Stock--;
                db.Reservations.Add(new Reservation
                    { CustomerId = customerId, ProductId = productId });
                await db.SaveChangesAsync();
                scope.Complete();
                return "bought";
            }
            catch (Exception) { }     // try again
        }
        return "please try again later";
    }
}
```

### Scenario 1: the stock is wrong

**"The warehouse has counted. We sold 40 helmets more than we had. The code uses transactions. What do you do?"**

First, I stop the damage: is it still happening? As a quick protection, a `CHECK (Stock >= 0)` on the table turns a silent error into a loud one, if the stock is counted down. Then I compare per product: the stock at the start, plus deliveries and returns, minus the sales, against the stock now. That shows whether all products are affected or only the popular ones.

**"Only the popular ones, and only during campaigns."**

Then it's a race. I look for the code that reads the stock, calculates and writes a fixed value. I also search for every other place that writes this column: an import, a service for returns, somebody's script. One of them is enough. I prove it with a test of parallel calls that fails with today's code.

**"You find it: an import sets the stock every ten minutes from a file."**

Then the import isn't faulty as code. It writes an absolute number that was true ten minutes ago, and covers all sales since then. A lock doesn't help, because the thinking happened outside. The import must send differences, "plus 20 delivered", and not the total. Each delivery has a number with a unique key, so a file that is read twice adds nothing. Or there is one owner for the stock, and the other system asks it.

**"How do you make sure that it doesn't happen again?"**

One place in the code changes the stock, and the database permissions allow nobody else. A nightly check compares the sum of the movements with the stock. And I tell the team the story, because "read, calculate, write" surely exists in other places, too.

### Scenario 2: seats for a concert

**"Design the booking of numbered seats. A customer chooses a seat, has eight minutes to pay, and no seat may be sold twice."**

Each seat of a concert is a row with a state, and the key is concert and seat. Choosing a seat is one short statement:

```sql
UPDATE Seats
SET HeldBy = @customer, HeldUntil = DATEADD(minute, 8, SYSUTCDATETIME())
WHERE ConcertId = @concert AND SeatId = @seat
  AND SoldTo IS NULL
  AND (HeldUntil IS NULL OR HeldUntil < SYSUTCDATETIME());
```

One row changed: the seat is mine for eight minutes. No row: I look whether this customer already holds the seat, because the first answer may have got lost. If not, somebody was faster. No transaction stays open while the customer pays.

**"The payment arrives after nine minutes."**

The confirmation checks again: still held by this customer and not sold. If nobody has taken the seat in the meantime, I can still accept it. If somebody has, I give the money back and say so. It's better to only reserve the amount at the bank first and to take it after the seat is confirmed. Then the bad case costs nothing.

**"A customer wants four seats next to each other."**

All four or none. One transaction updates them, in the order of the seat number, and if fewer than four rows change, it rolls back. The fixed order matters, because two groups can want overlapping seats, and without it they could deadlock.

**"200,000 people come at ten o'clock."**

The seats aren't one hot row. They are many, so the updates spread well, except for the best ones. The seat map is the harder part, because everybody loads it again and again. It comes from a cache that may be a few seconds old. If somebody clicks a seat that has just gone, the update says no. And a waiting room in front lets in only as many people as the rest can carry.

### Scenario 3: moving money

**"Write a transfer from account A to account B."**

One transaction: take the amount from A if there is enough, add it to B, and write two entries in the ledger. The check stands in the update: `WHERE AccountId = @from AND Balance >= @amount`. If it changes no row, there isn't enough money. The second update must also change exactly one row, because account B could be closed. In both cases, everything is rolled back.

**"At the same moment, somebody sends money from B to A."**

That is the classic deadlock: one holds A and wants B, and the other way round. So both always touch the account with the smaller number first, no matter in which direction the money goes. And a retry stays as a safety net.

**"The customer presses the button twice."**

The client sends the same transfer number both times, and it has a unique key in the ledger. The second one finds it and returns the first result. I decide this on the server, because a disabled button doesn't help when a network library repeats the call.

**"Account B is at another bank."**

Then there is no common transaction. I book the money from A to an account in between, "on its way", and save a message for the other bank in the same transaction. When the confirmation comes, the money leaves this account. If a refusal comes, it goes back to A. At every moment, all the money is on some account. That is the property I'd test, and also what I'd show to an auditor.

### Scenario 4: one database, twelve teams

**"Every week there is an incident with blocking, each time caused by another team. You're responsible for the architecture. What do you do?"**

I take the last ten incidents and sort them by cause. I'd expect a few patterns: transactions with calls to other systems, schema changes in the middle of the day, jobs that change too many rows, missing indexes. Three measures against the most frequent patterns help more than one large new architecture.

**"Which three would you start with, if it is as you expect?"**

RCSI, after a check of the critical places, so that readers no longer stand in the line. A lock timeout in all migration scripts, checked by the pipeline. And a session that ends sleeping transactions after some minutes, unless they are on a known list, with a message to the team that caused it. I'd announce that one weeks before, and first let it only report.

**"The teams say: then split the database, so we no longer disturb each other."**

That can be right, but it moves the difficulty. What is one transaction today becomes a saga, and reports that join tables need another way. I look at which tables are really written by several teams. If each table has one owner, the split is easy. If many share the same tables, I first clear up the ownership inside the one database, with schemas and permissions. After that, some teams won't need the split any more, and for the others it's cheaper.

**"How do you know after six months that it was worth it?"**

I write down the starting point now: incidents per month, minutes of standstill, lock waits per service, and how long a schema change takes from idea to production. If the numbers don't move, I was wrong about the cause, and I look again. And I count the price as well: how many days the teams spent on it.

### Solutions to the cases

**Case 1: the line behind a schema change.** The blocker at the front is session 61, a long report, and it works. Session 62 wants to change the table and waits for it. Everybody else waits behind 62. I'd stop the `ALTER TABLE`: nothing has happened yet, so it costs nothing, and the shop runs again at once, while the report goes on. Later, the script gets a `LOCK_TIMEOUT` and a retry, and a time without long reports.

**Case 2: two readers that both want to write.** At `REPEATABLE READ`, each keeps its green tag, and then each wants a red one. A waits for the green tag of B. B waits behind A, which has already announced a change. One row is enough for a circle, because two sessions can hold a shared lock on it at once. The fix is `UPDLOCK` with the read, so the second one waits there, or one `UPDATE` without a read before it.

**Case 3: a forgotten transaction.** 699 MB of old versions, and one session that sleeps with an open transaction. As long as it lives, no version that is younger than it can be cleaned up. The disk is only the place where it shows. I find the program behind the session, end the session, and the store empties in the background. Then I look for the code path without a commit and add an alert for the age of the oldest transaction.

**Case 4: both hold the gap.** Each asked for product 2000 and found nothing, so each locked the gap where it would be. Range locks for reading fit together. Then each wants to insert into the gap that the other one holds. `SERIALIZABLE` kept the promise, but by deadlock. The fix is to come with the intention to write:

```text
Session A                                  Session B
-----------------------------------------  -----------------------------------------
BEGIN TRANSACTION;
SELECT COUNT(*) AS Found FROM Products
  WITH (UPDLOCK, HOLDLOCK)
WHERE ProductId = 2000;
-> Found 0
                                           BEGIN TRANSACTION;
                                           SELECT COUNT(*) AS Found FROM Products
                                             WITH (UPDLOCK, HOLDLOCK)
                                           WHERE ProductId = 2000;
                                           -- waits
-- not found, so insert it
INSERT INTO Products
    (ProductId, Name, Price, Stock)
VALUES (2000, N'Basket', 30, 10);
COMMIT;
                                           -> Found 1 (after waiting)
                                           -- found, so nothing to do
                                           COMMIT;
```

Session B waits at the beginning, then finds the row and has nothing to do. The other way is to insert and to handle the error of the duplicate key.

**Case 5: lock escalation.** `X` on the object is the lock on the whole table. On busy nights, somebody always holds a lock on some row, so the escalation fails, and the job goes on with row locks. That is why it only hurts when little is going on. The fix is portions of 2,000 to 4,000 rows, each with its own commit.

**Case 6: read first, take later.** Both workers read job 1 before one of them deleted it. The second delete changed 0 rows, but by then the email was gone. The worker must take the job in one step, with `DELETE ... OUTPUT` and `READPAST`. The transaction then stays open while the email is sent. With `READPAST`, only this one job is locked, so that's acceptable for a short call. For a slow one, the worker notes "taken until", commits, and works without a transaction. Even then, a worker can crash after sending and before it notes the end, and the email goes out twice. So the receiver, or the mail service with its own key, must be able to handle a repeated job.

**Case 7: the error didn't end the transaction.** Error 1222 stopped only the second update. The transaction stayed open, and the `COMMIT` saved the first one. "Atomic" means that everything until the commit counts together, and this program did commit. With `SET XACT_ABORT ON`, the error rolls everything back. In the application, an error must lead to a rollback, never to the commit.

**Case 8: one row, one line.** Only one client works, and 15 wait. With a lock of 20 ms, about 50 per second is the limit, and 44 are reached. More processors would make more clients wait. The time between the update and the commit must shrink: move the update to the end, and move everything slow out. If 5 ms are left, about 130 per second are possible. After that, the row must be divided.

### What they see: the answers

| Story | Answer |
| --- | --- |
| 1 | 15 both times. The snapshot begins with the first read, not with `BEGIN TRANSACTION`. |
| 2 | 11, then 15. Under RCSI, each statement takes a fresh look. |
| 3 | A sees 15, because everybody sees their own changes. B sees 11 and doesn't wait. |
| 4 | B doesn't wait, and A counts three. `REPEATABLE READ` protects the rows that were read, not the gap. |
| 5 | 6. An identity number isn't given back, so gaps are normal. |
| 6 | One line, and the stock is 10. Table variables don't take part in the rollback. |

### The faults in the method

In a test, five customers called the method at the same moment, for a product with a stock of 10. Of six runs, five ended in the same way, and one was different:

| | Five of the runs | One run |
| --- | --- | --- |
| Payments charged | **41** | **31** |
| Reservations saved | 1 | 2 |
| Stock afterwards | 9 | 8 |
| Customers with the answer "bought" | 1 | 2 |
| Customers with the answer "sold out" | 0 | 1 |
| Customers told to try again later | 4 | 2 |

The fault that costs money comes first: **the payment stands inside the loop.** The others explain why the loop runs so often.

1. The payment is called before the commit, and again with each attempt. It has no idempotency key. After a rollback, nobody gives the money back.
2. `TransactionScope` without options means `SERIALIZABLE`. All of them read the row, keep the shared lock, and then want to write: a deadlock for all but one.
3. The locks are held during the payment, so the slowest service decides how long the others wait.
4. `catch (Exception)` repeats everything, even errors that never pass, and writes no log.
5. There is no pause between the attempts, so the same clients meet again at once.
6. The same `DbContext` is used again. It still holds the changes of the failed attempt, so the stock in memory falls with each try, and more than one reservation waits to be saved. It also keeps the old version of the row, so after somebody else has bought, every further attempt fails with a `DbUpdateConcurrencyException`. In a run that recorded the errors, this happened in eight of ten attempts. In the run on the right, one customer read "sold out" while at least 8 pieces were left.
7. There is no request number, so a customer who presses the button again buys twice.
8. There is no `CancellationToken`, so the work goes on after the customer has left.

My version reserves the piece in a short transaction and saves the request number, like `ReservationService` in chapter 10. Then comes the payment, with this number as its key. A second short transaction confirms it, and a job cleans up what was left open.

## 16. The last day before the interview

*Don't learn anything new today. Try to remember first, and look things up after that.*

### Draw the map

Say each step as a sentence: "I first ask which rule must stay true." Fill in the seven gaps in pencil. The full map comes after the sentences.

![Map of the topic with seven gaps](images/locking-map-gaps.svg)

*Gaps 1 to 3: which step is missing? Gaps 4 to 7: what is the cause, or what helps?*

### Finish the sentence

Cover the right side.

| Chapter | Start | End |
| --- | --- | --- |
| 1 | A commit is confirmed when ... | the log is on disk |
| 2 | `READ COMMITTED` prevents only ... | dirty reads |
| 2 | Two read, both calculate, both write: that is ... | a lost update |
| 3 | Without optimized locking, an exclusive lock stays until ... | the end of the transaction, at every level |
| 3 | The isolation level mostly decides ... | what readers hold, and for how long |
| 3 | `SERIALIZABLE` locks ... | the gap as well, so no new row can come in |
| 4 | An update without an index ... | waits at rows that don't concern it |
| 4 | From about 5,000 locks, SQL Server ... | tries to lock the whole table |
| 5 | RCSI takes a fresh look for each ... | statement, and `SNAPSHOT` for each transaction |
| 5 | `SNAPSHOT` still allows ... | write skew |
| 5 | RCSI breaks code that ... | relies on waiting |
| 6 | Against overselling, I write ... | one `UPDATE` with `Stock > 0` in the condition |
| 6 | Optimistic is good when ... | conflicts are rare, or a person is thinking |
| 7 | The head blocker is the one that ... | blocks others and doesn't wait itself |
| 7 | A sleeping session can block, because ... | the locks belong to the transaction |
| 7 | An `ALTER TABLE` that waits ... | makes everybody behind it wait |
| 8 | A deadlock is ... | a circle of sessions that wait for each other |
| 8 | After error 1205, I repeat ... | the whole transaction |
| 9 | A long transaction holds ... | locks, log and row versions |
| 9 | I change millions of rows ... | in portions, along the key |
| 10 | `TransactionScope` without options is ... | `SERIALIZABLE` |
| 10 | After a lost connection during the commit ... | I don't know the result, so the action must be idempotent |
| 11 | The highest rate for one row is ... | one second divided by the time the lock is held |
| 11 | For a queue in a table, I use ... | `READPAST`, and take the job in one step |
| 12 | Across services, I replace the transaction with ... | local transactions, an outbox and counter-actions |
| 13 | `NOLOCK` everywhere: first ... | RCSI, then remove the hints |

### The full map

![Map of the topic: the way to a safe change, and nine signs with cause and help](images/locking-map.svg)

*The blue row is the way to a safe change. Below it are the signs of trouble, with cause and help.*

### Your half minute

Many interviews start with "How do you handle concurrency?" Here is an answer that opens the door to everything in this book. Say it in your own words, not by heart, and only as far as it's true for you.

**Say this:** I start with the rule that must stay true, for example that nothing is sold twice. If one `UPDATE` or a constraint can guard it, I use that. If there is thinking in between, I take a version column when conflicts are rare, and a short lock when they are common. Transactions stay short, without calls to other systems. Readers use row versions. And everything that changes data can be repeated safely, because deadlocks and lost connections happen.

Keep one sentence for the follow-up: "And I watch the age of the oldest transaction, because most trouble starts there."

### The same question at different levels

Everybody is asked "How do you prevent two customers from buying the last item?", and the interviewer listens for how far the answer goes.

| Level | What the answer shows |
| --- | --- |
| Basic | "I use a transaction." It isn't enough, and the next question will show it. |
| Senior | One `UPDATE` with its condition, or a version column. What happens to the loser, and a test with parallel calls. |
| Staff | The payment stands outside. Repeated requests, a hot product, the measured limit per second, and a check in production. |
| Principal | Who owns the stock, which systems may write it, what "sold out" may cost the business, and how all teams get the safe way for free. |

### From your own work

An example that you lived through is stronger than any definition. Prepare one for each of these, with numbers, and be honest about what you didn't know at first:

- An incident with blocking or deadlocks. How did you find the head blocker, what did you do at once, and what did you change afterwards?
- A place where two users disturbed each other. How did you notice it, and which protection did you choose?
- A decision about consistency that you had to defend: a higher level, a lower one, or no common transaction at all. What did it cost?

### If you don't know the answer

You will get a question that isn't in this book. Then go back to the clerks and ask yourself four things: Which cards does each one touch, and in which order? Which tags hang there, and until when? Does a reader wait or take a copy? What happens if one of them drops everything and leaves?

Then say what you know and what you'd check: "I'm not sure which lock this statement takes. I'd run it in a transaction, look into `sys.dm_tran_locks`, and start a second session against it."

## All the questions

Print these pages and use them without the book. Answer aloud, and put a mark beside each question where you got stuck. A star marks a main question. The follow-ups are under each numbered question.

<!-- questions -->

#### 1. What a transaction promises

★ **[1. What is a transaction, and what is ACID?](#1-what-is-a-transaction-and-what-is-acid)** <br>Is consistency the job of the database or of the application? · Is a single UPDATE without BEGIN TRANSACTION a transaction? · Does BEGIN TRANSACTION protect me from other users?

**[2. How does SQL Server make a commit durable?](#2-how-does-sql-server-make-a-commit-durable)** <br>How much does this write cost? · What is delayed durability, and would you use it? · Then why not simply make every transaction bigger?

#### 2. What goes wrong when two work at once

★ **[3. Which isolation levels are there, and what does each one prevent?](#3-which-isolation-levels-are-there-and-what-does-each-one-prevent)** <br>What is the difference between a non-repeatable read and a phantom? · Which one do you use normally? · Does the level belong to the database, the session or the statement?

★ **[4. You use a transaction, and stock is still wrong. How can that be?](#4-you-use-a-transaction-and-stock-is-still-wrong-how-can-that-be)** <br>Would REPEATABLE READ solve it? · And SNAPSHOT? · How would you prove that this happens in production?

★ **[5. What does READ COMMITTED really promise?](#5-what-does-read-committed-really-promise)** <br>A single SELECT COUNT(*) can be wrong? Show me. · How do you get a correct report, then? · Isn't NOLOCK the same as READ COMMITTED here, if both can count wrong?

**[6. Does code behave the same on another database?](#6-does-code-behave-the-same-on-another-database)** <br>Where does that hurt in a migration? · And SERIALIZABLE is the same everywhere?

#### 3. Locks

★ **[7. Which locks does SQL Server take, and how long do they stay?](#7-which-locks-does-sql-server-take-and-how-long-do-they-stay)** <br>What is the update lock for? · Why do intent locks exist? · Who decides whether rows, pages or the table are locked?

**[8. What are key-range locks?](#8-what-are-key-range-locks)** <br>How large is the gap? · So SERIALIZABLE isn't always slow?

★ **[9. What does NOLOCK really do?](#9-what-does-nolock-really-do)** <br>The team says that NOLOCK has never caused a problem. What do you answer? · Can NOLOCK fail with an error? · Does NOLOCK work on an UPDATE?

#### 4. How many rows does a change lock?

★ **[10. An update of one customer blocks another customer. Why?](#10-an-update-of-one-customer-blocks-another-customer-why)** <br>How do you tell the two apart? · Does RCSI help here? · You add the index, and the blocking is gone. What did it cost?

★ **[11. What is lock escalation?](#11-what-is-lock-escalation)** <br>Exactly at 5,000? · And if somebody else already has a lock in this table? · Can you switch it off? · Can a lock go back from the table to rows?

#### 5. Row versions: read a copy instead of waiting

★ **[12. What is the difference between RCSI and SNAPSHOT?](#12-what-is-the-difference-between-rcsi-and-snapshot)** <br>When exactly does the moment of a snapshot begin? · When do you choose SNAPSHOT, then? · Do writers under RCSI also work with old versions?

★ **[13. What does row versioning cost?](#13-what-does-row-versioning-cost)** <br>Show me how bad a forgotten transaction can be. · What happens when tempdb is full? · How do you find the transaction that holds the versions?

★ **[14. An old system suffers from blocking. Do you switch on RCSI?](#14-an-old-system-suffers-from-blocking-do-you-switch-on-rcsi)** <br>What kind of code breaks? · How do you repair such a place? · There are 900 stored procedures. How do you find these places? · What happens at the moment when you switch it on? · When would you not do it?

★ **[15. What is write skew, and how do you prevent it?](#15-what-is-write-skew-and-how-do-you-prevent-it)** <br>SERIALIZABLE solves it? · Does every place in the code have to do this? · Which one would you choose for a busy system?

#### 6. Protecting a change

★ **[16. Two customers buy the last item. How do you prevent overselling?](#16-two-customers-buy-the-last-item-how-do-you-prevent-overselling)** <br>Why does the second one see the new stock, and not the 1 it started with? · The payment takes ten seconds. Where does it go? · Is overselling always wrong? · You have three servers and a cache with the stock in it. Does your answer change?

★ **[17. Optimistic or pessimistic locking: how do you choose?](#17-optimistic-or-pessimistic-locking-how-do-you-choose)** <br>Why not a lock while the person edits the form? · What does your API answer in that case? · Optimistic was faster than UPDLOCK in your table, even for one product. So why not always?

**[18. What does a version column protect, and what not?](#18-what-does-a-version-column-protect-and-what-not)** <br>Why not use the modified date for this? · Why not compare the old values of all columns? · Two people change different fields of the same customer. Must one of them fail?

**[19. When do you use an application lock?](#19-when-do-you-use-an-application-lock)** <br>Why not a lock in Redis? · Transaction or session as the owner of the lock?

#### 7. Blocking: the shop stands still

★ **[20. You get an alert: blocking on the production database. What do you do?](#20-you-get-an-alert-blocking-on-the-production-database-what-do-you-do)** <br>What do you save before you kill anything? · When do you kill the session, and when not? · The blocked query is a simple SELECT. Can you help it quickly? · Management asks: how long will it take? What do you say?

★ **[21. How can a sleeping session block everybody?](#21-how-can-a-sleeping-session-block-everybody)** <br>A timeout? Doesn't the timeout roll back? · Still blocked after Dispose? How is that possible? · How do you find the line of code?

**[22. Every morning at nine, there is blocking. How do you find the cause?](#22-every-morning-at-nine-there-is-blocking-how-do-you-find-the-cause)** <br>What else could you use, without having prepared anything? · It's a report that reads for ten minutes. What do you change? · And if it's a job that updates everything?

★ **[23. You add a column, and the whole shop stands still. Why?](#23-you-add-a-column-and-the-whole-shop-stands-still-why)** <br>How do you release the change safely? · Does RCSI protect against this? · Which schema changes are dangerous, even when they get the lock at once? · So how do you set the rule for all teams?

#### 8. Deadlocks

★ **[24. What is a deadlock, and what does SQL Server do about it?](#24-what-is-a-deadlock-and-what-does-sql-server-do-about-it)** <br>How long does a user wait until then? · Can you decide who loses? · Can two sessions that only read get into a deadlock?

★ **[25. The log shows deadlocks every few minutes. How do you find the cause?](#25-the-log-shows-deadlocks-every-few-minutes-how-do-you-find-the-cause)** <br>How do you get the graph out of system_health? · You have 400 graphs from one night. Do you read them all? · Two statements are in the graph. Which one is wrong?

**[26. One session only reads, the other changes one row, and they deadlock. How?](#26-one-session-only-reads-the-other-changes-one-row-and-they-deadlock-how)** <br>Which of the two would you take?

★ **[27. How do you prevent deadlocks?](#27-how-do-you-prevent-deadlocks)** <br>An order has five products, and each request sends them in another order. What do you do? · Two teams own two services that write to the same tables, each in its own order. Now what? · Would you solve it with a lower isolation level?

★ **[28. How many deadlocks are acceptable?](#28-how-many-deadlocks-are-acceptable)** <br>The team wants to solve all deadlocks with retries. Do you agree? · How do you explain this to a manager who reads 'deadlock' in a report?

#### 9. Long transactions

★ **[29. What does a long transaction cost?](#29-what-does-a-long-transaction-cost)** <br>The log disk is full. How do you find out whether a transaction is the reason? · Should you always switch on ADR?

★ **[30. The code calls the payment service inside the transaction. What do you say in the review?](#30-the-code-calls-the-payment-service-inside-the-transaction-what-do-you-say-in-the-review)** <br>And if the process dies between the call and the second transaction? · Isn't that more complicated than one transaction? · What about writing a message to a queue inside the transaction?

**[31. You must change 50 million rows in a live system. How?](#31-you-must-change-50-million-rows-in-a-live-system-how)** <br>How long will it take? · Why along the key, and not UPDATE TOP (3000) in a loop? · During these hours, half of the rows are old and half are new. Is that a problem? · You killed the job, and the table is still blocked. What now?

#### 10. From the application

★ **[32. What does EF Core do about concurrency?](#32-what-does-ef-core-do-about-concurrency)** <br>The form was open for ten minutes. How does EF Core know the old version? · Does that also work with ExecuteUpdate? · What do you do in the catch block?

**[33. Which isolation level does your code run at, and how do you know?](#33-which-isolation-level-does-your-code-run-at-and-how-do-you-know)** <br>Is the pool behaviour still true in the newest version? · How do you use TransactionScope, then? · What happens if two connections take part in one TransactionScope?

★ **[34. How do you repeat a transaction safely?](#34-how-do-you-repeat-a-transaction-safely)** <br>Why a new DbContext for each attempt? · Why can't you simply switch on EnableRetryOnFailure? · The connection breaks exactly during the commit. What now? · And if the same request comes twice at the same time? · Where in the system do you retry?

**[35. Who should begin and end the transaction?](#35-who-should-begin-and-end-the-transaction)** <br>What do you think of one transaction for every web request, by middleware? · Two repositories, one DbContext. Do they share the transaction?

#### 11. Many users at once

★ **[36. Everybody wants the same row. How do you design for that?](#36-everybody-wants-the-same-row-how-do-you-design-for-that)** <br>Why does it help to change the hot row last? · Ten stock rows: what do you do when one of them is empty? · And the balance of an account that every booking touches? · Isn't the end of the table the next hot spot? · The flash sale starts at noon with 50,000 requests per second for 500 pieces. Does this design hold?

★ **[37. Can you use a table as a queue?](#37-can-you-use-a-table-as-a-queue)** <br>What is wrong with SELECT TOP (1) ... WHERE Status = 'New', and then an UPDATE? · Show me how several workers share the table. · One job fails every time. What does your queue do? · 'Taken until 10:15.' Now it's 10:16, and the first worker is still running. · Is the order guaranteed? · When do you move to a real message broker?

★ **[38. What does optimized locking change?](#38-what-does-optimized-locking-change)** <br>So we don't need the index any more? · Is it on after an upgrade to 2025? · Can it change results? · What does it not solve?

**[39. Why not use SERIALIZABLE everywhere?](#39-why-not-use-serializable-everywhere)** <br>So the lower level is a compromise with correctness? · Would you give another answer for a small internal system?

#### 12. Beyond one database

★ **[40. An order touches three services. How do you keep them consistent?](#40-an-order-touches-three-services-how-do-you-keep-them-consistent)** <br>Why not a distributed transaction with two-phase commit? · First ask whether they must be three services. Would you say that in an interview?

**[41. A saga has no isolation. What does that mean in practice?](#41-a-saga-has-no-isolation-what-does-that-mean-in-practice)** <br>Two sagas want the last helmet. What happens? · What if a counter-action fails?

**[42. You add a read replica. What changes for your transactions?](#42-you-add-a-read-replica-what-changes-for-your-transactions)** <br>The replica runs with synchronous commit. Then it's never behind, is it? · What does synchronous commit cost? · Does a long report on the replica block anything?

#### 13. Deciding for a whole system

★ **[43. What is your concurrency strategy for a new system?](#43-what-is-your-concurrency-strategy-for-a-new-system)** <br>Which questions do you ask before you decide? · How do you make sure that twelve teams follow it? · A team says that the version column slows them down, and that conflicts never happen. Do you insist?

★ **[44. You take over a system with NOLOCK on every query. What do you do?](#44-you-take-over-a-system-with-nolock-on-every-query-what-do-you-do)** <br>Does RCSI switch NOLOCK off? · How do you convince somebody who doesn't want to pay for this?

**[45. How do you test for concurrency bugs?](#45-how-do-you-test-for-concurrency-bugs)** <br>The parallel test is green. Is the code correct? · And in production?

**[46. What do you monitor?](#46-what-do-you-monitor)** <br>Which limit do you set for the oldest transaction? · Deadlocks went from 5 to 50 per hour after a release. Do you roll back?

#### 14. Quick answers to rarer questions

**[47. How do a lock and a latch differ?](#47-how-do-a-lock-and-a-latch-differ)**

**[48. What is an implicit transaction?](#48-what-is-an-implicit-transaction)**

**[49. What happens with nested transactions?](#49-what-happens-with-nested-transactions)**

**[50. What does a savepoint do?](#50-what-does-a-savepoint-do)**

**[51. Can CREATE TABLE be rolled back?](#51-can-create-table-be-rolled-back)**

**[52. What is two-phase locking?](#52-what-is-two-phase-locking)**

**[53. What are livelock and starvation?](#53-what-are-livelock-and-starvation)**

**[54. Which lock hints should one know?](#54-which-lock-hints-should-one-know)**

**[55. Do memory-optimized tables solve locking?](#55-do-memory-optimized-tables-solve-locking)**

**[56. Which waits show a locking problem?](#56-which-waits-show-a-locking-problem)**

**[57. What does SET LOCK_TIMEOUT do?](#57-what-does-set-lock_timeout-do)**

<!-- /questions -->

## Sources

### Where the questions come from

The number in brackets shows how many questions about this topic were read there.

red-gate.com (2), mssqltips.com (5), learn.microsoft.com (blog) (20), sqlauthority.com (19), prachub.com (interview reports) (29), techinterview.org (6), coddy.tech (13), coderlegion.com (6), glassdoor.com (interview reports) (2), sqlshack.com (3), interviewquery.com (1), brentozar.com (3), netlify.app (a course on blocking and deadlocks) (1), sqlservercentral.com (interview reports) (4), hellointerview.com (3), thelinuxcode.com (9), dev.to (2 articles) (9), mentorcruise.com (5), wecreateproblems.com (14), adaface.com (5), indeed.com (2), toptal.com (3), learnsql.com (4), viacheslavchernyshov (GitHub) (7), startup.jobs (1), udayarumilli.com (3 pages, with interview reports) (27), copilotinterview.com (5), medium.com (2 articles) (8), fullstack.cafe (7), acte.in (12), slideshare.net (22), xoraus (GitHub) (8), ryzlabs.com (3), prepstack.co.in (9), naggdba.blogspot.com (5), hyring.com (6), interviewquestions-sqlserver.blogspot.com (9), systemdesign.academy (5), plainenglish.io (5), algoroq.io (3 pages) (13), joinroundzero.com (1), senior-stack.uz (7), useshiny.com (8), meetassist.io (31), interviewstack.io (4), greglow.com (1), bool.dev (2), sqlyard.com (5), stratascratch.com (1), gitgood.dev (9), thedatamonk.com (20), notesharu.com (4), spawn08 (GitHub) (1), slotht (GitHub) (2).

Several pages of one website count as one source. The pages from acte.in, bool.dev, notesharu.com, slideshare.net and toptal.com were longer than the part that could be read, and interviewstack.io shows only a part of its questions. Four of the sources contain reports of real interviews. 19 say that they are for senior or experienced people, two of them name staff engineers or architects, and none names principal engineers. The groups and counts were made for this book.

### Technical facts

- [Locking and row versioning guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide)
- [Deadlocks guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide)
- [SET TRANSACTION ISOLATION LEVEL](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-transaction-isolation-level-transact-sql)
- [Table hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table)
- [Optimized locking](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optimized-locking)
- [Accelerated database recovery](https://learn.microsoft.com/en-us/sql/relational-databases/accelerated-database-recovery-concepts)
- [Delayed durability](https://learn.microsoft.com/en-us/sql/relational-databases/logs/control-transaction-durability)
- [Understanding and resolving blocking](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/understand-resolve-blocking)
- [Blocked process threshold](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/blocked-process-threshold-server-configuration-option)
- [Reasons why the log can't be shortened](https://learn.microsoft.com/en-us/sql/relational-databases/logs/the-transaction-log-sql-server)
- [SET XACT_ABORT](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-xact-abort-transact-sql)
- [sp_getapplock](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql)
- [Connection pooling in Microsoft.Data.SqlClient](https://learn.microsoft.com/en-us/sql/connect/ado-net/sql-server-connection-pooling)
- EF Core: [transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions), [concurrency conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) and [connection resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
- [ALTER DATABASE options](https://learn.microsoft.com/en-us/sql/t-sql/statements/alter-database-transact-sql-set-options), and [Query Store](https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store)
- [Availability modes](https://learn.microsoft.com/en-us/sql/database-engine/availability-groups/windows/availability-modes-always-on-availability-groups)
- [Readable secondary replicas](https://learn.microsoft.com/en-us/sql/database-engine/availability-groups/windows/active-secondaries-readable-secondary-replicas-always-on-availability-groups)
- [Memory-optimized tables](https://learn.microsoft.com/en-us/sql/relational-databases/in-memory-oltp/overview-and-usage-scenarios)
- [Editions of SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025)
- [Isolation in PostgreSQL](https://www.postgresql.org/docs/current/transaction-iso.html), and [in MySQL](https://dev.mysql.com/doc/refman/8.4/en/innodb-transaction-isolation-levels.html)

### How the examples were run

All results were produced on 25 December 2026 with SQL Server 2025, version 17.0.5075.4, Enterprise Developer edition, in a Linux container on a cloud machine with four processor cores. The database had compatibility level 170 and recovery model `SIMPLE`. `READ_COMMITTED_SNAPSHOT`, optimized locking and accelerated database recovery were off, except where the text says otherwise. `ALLOW_SNAPSHOT_ISOLATION` was on, so all updates also wrote row versions, and `MAXDOP` was 1.

A script opened a real connection for each session, sent the pieces in the order shown, and wrote down which one had to wait. It shortened error messages and session numbers. The deadlock graphs were turned from XML into text, and the graph in chapter 8 about the reader and the writer was shortened to the statements themselves.

The .NET parts ran on .NET 10 with EF Core 10.0.16 and `Microsoft.Data.SqlClient` 6.1.8. The behaviour of the connection pool was checked with version 8.0.0 as well.

The times and rates show the lowest and the highest of three runs. The load tests ran for 2.5 seconds with 16 clients on the same machine as the server. Your numbers will be different, and the order of the results matters more than the values.

What wasn't tested: Azure SQL, replicas, distributed transactions, memory-optimized tables, `WAIT_AT_LOW_PRIORITY`, partitioned tables, Standard edition, and a full tempdb. These parts rest on the documentation or on general experience. PostgreSQL and MySQL are mentioned only from their documentation.

Left out on purpose: error handling in T-SQL and safe inserts or updates under load, which the book about queries covers, and execution plans, which the book about indexes covers. Also left out: replication, backups, the configuration of a server, and the design of messages and services in detail.

The clerks in the office and the advice on how to answer are teaching decisions, not official rules. Claude, an AI assistant, researched and helped write this book.
