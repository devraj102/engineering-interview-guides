# SQL Server: Transactions and Locking

*The interview book: short explanations, queries to run, and the questions that are really asked*

Last updated: 27 December 2026

The first four chapters explain transactions, locks, isolation levels and row versioning, each building on the one before. Chapters 5 and 6 use them for two subjects that interviewers love: two users who change the same row, and deadlocks. Chapter 7 shows what changes when a .NET program is in between. The answers are in chapter 8, and chapter 10 is a summary for the evening before the interview.

<!-- toc -->

## Before you start

We work for an online shop. It has products with a stock, orders, and people who answer the phone. As long as one person at a time uses the data, nothing goes wrong. This book is about what happens when two do it at the same moment, and when something fails halfway.

**Two sessions:** many examples need two or three query windows, for example in Management Studio, because each window is its own session with its own transaction. The comments in the code say which window runs a step: `A1` is the first step of window A, `B1` the first step of window B. Run the steps in the order in which they are written. A step marked "waits" stays busy until another window releases something, so go on in that other window.

**How to practise:** try the questions at the end of a chapter first, and then click a question to see its answer. Do it again after a few days without the book. Trying to remember helps much more than reading twice.

**The data:** run [setup.sql](https://github.com/devraj102/engineering-interview-guides/blob/main/topics/sql-server/transactions/setup.sql) on a test server with SQL Server 2019 or later, for example with the free Developer or Express edition. It creates the database `InterviewShopTx` with the tables `Products`, `Orders`, `Staff` and `ActivityLog`. Run it again before each example and each answer: it drops the old database, so nothing is left over from the last one. Then open new query windows, and start each one with `USE InterviewShopTx;`. Running the script closes the old connections, and a new window also forgets settings such as the isolation level. The session numbers in your results will differ from those in the book.

These are the rows that the examples start from:

| `ProductId` | `Name` | `Price` | `Stock` |
| --- | --- | --- | --- |
| 1 | Keyboard | 49.00 | 10 |
| 2 | Mouse | 25.00 | 25 |
| 3 | Desk lamp | 35.00 | 1 |

| `OrderId` | `Customer` | `Status` |
| --- | --- | --- |
| 1 | Maria | `Paid` |
| 2 | Tom | `New` |
| 3 | Lena | `New` |
| 4 | Sam | `New` |

`Staff` has two people on duty, Asha and Ben. `ActivityLog` has 20,000 rows, numbered from 1.

## 1. Transactions: all or nothing

A customer, Noor, orders two desk lamps. We have only one. Placing an order is two changes: save the order, and reduce the stock. The table doesn't allow a stock below zero. So what happens with these two statements?

```sql
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 3, 2);
UPDATE Products SET Stock = Stock - 2 WHERE ProductId = 3;
GO
SELECT OrderId, Customer, ProductId, Quantity FROM Orders WHERE Customer = N'Noor';
```

```text
Msg 547: The UPDATE statement conflicted with the CHECK constraint
  "StockNotNegative". The conflict occurred in database "InterviewShopTx",
  table "dbo.Products", column 'Stock'.

The statement has been terminated.

OrderId  Customer  ProductId  Quantity
-------  --------  ---------  --------
5        Noor      3          2
```

The second statement was rejected, and the first one had already been saved. Now there is an order that we can't deliver, and nobody was told to remove it.

A **transaction** is a group of statements that succeed together or not at all. `BEGIN TRANSACTION` starts it, `COMMIT` saves everything, and `ROLLBACK` undoes everything. Without `BEGIN TRANSACTION`, SQL Server makes each statement a transaction of its own and saves it at once. This is called **autocommit**, and it is what happened above.

### An error doesn't roll back by itself

So we put `BEGIN TRANSACTION` and `COMMIT` around the two statements. Before you read on: is Noor's order saved now?

```sql
BEGIN TRANSACTION;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 3, 2);
UPDATE Products SET Stock = Stock - 2 WHERE ProductId = 3;
COMMIT;
GO
SELECT OrderId, Customer, ProductId, Quantity FROM Orders WHERE Customer = N'Noor';
```

```text
Msg 547: The UPDATE statement conflicted with the CHECK constraint
  "StockNotNegative". The conflict occurred in database "InterviewShopTx",
  table "dbo.Products", column 'Stock'.

The statement has been terminated.

OrderId  Customer  ProductId  Quantity
-------  --------  ---------  --------
5        Noor      3          2
```

It is. By default, an error like a broken constraint cancels only its own statement. The script goes on, and `COMMIT` saves what is left. The setting `XACT_ABORT` changes that: with `ON`, an error outside a `TRY` block rolls back the whole transaction and stops the **batch**, the statements that were sent together. In a script, `GO` ends a batch. The last query shows `@@TRANCOUNT`, the number of open transactions.

```sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 3, 2);
UPDATE Products SET Stock = Stock - 2 WHERE ProductId = 3;
COMMIT;
GO
SELECT @@TRANCOUNT AS OpenTransactions,
       (SELECT COUNT(*) FROM Orders WHERE Customer = N'Noor') AS NoorOrders;
```

```text
Msg 547: The UPDATE statement conflicted with the CHECK constraint
  "StockNotNegative". The conflict occurred in database "InterviewShopTx",
  table "dbo.Products", column 'Stock'.

OpenTransactions  NoorOrders
----------------  ----------
0                 0
```

### The shape of a safe procedure

A procedure uses both `XACT_ABORT ON` and `TRY ... CATCH`. This one is written to be called when no transaction is open:

```sql
CREATE PROCEDURE dbo.PlaceOrder
    @Customer nvarchar(40), @ProductId int, @Quantity int
AS
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT Orders (Customer, ProductId, Quantity)
    VALUES (@Customer, @ProductId, @Quantity);
    UPDATE Products SET Stock = Stock - @Quantity WHERE ProductId = @ProductId;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO
EXEC dbo.PlaceOrder N'Noor', 3, 2;
GO
SELECT @@TRANCOUNT AS OpenTransactions,
       (SELECT COUNT(*) FROM Orders WHERE Customer = N'Noor') AS NoorOrders;
```

```text
Msg 547: The UPDATE statement conflicted with the CHECK constraint
  "StockNotNegative". The conflict occurred in database "InterviewShopTx",
  table "dbo.Products", column 'Stock'.

OpenTransactions  NoorOrders
----------------  ----------
0                 0
```

Each part has its job. The `CATCH` block rolls back and passes the error on with `THROW`; without `THROW`, the caller would believe that the order was placed. `XACT_ABORT ON` covers what `CATCH` can't: when the program that called the procedure stops waiting, no `CATCH` block runs (chapter 7).

Inside `TRY`, an error with `XACT_ABORT ON` doesn't roll back at once. It leaves the transaction **uncommittable**: the function `XACT_STATE()` returns `-1`, and the only thing left to do is `ROLLBACK`. This `ROLLBACK` also removes the work of a caller that had a transaction open.

### ACID: what a transaction promises

| Property | Promise | In the shop |
| --- | --- | --- |
| **Atomic** | All changes happen, or none | No order without the stock change |
| **Consistent** | The data follows the rules of the database, before and after | The stock is never below zero |
| **Isolated** | Running transactions don't see each other's half-done work | Nobody counts an order that may still vanish |
| **Durable** | What was committed survives a crash | A confirmed order is still there after a power failure |

Two of them are often followed by "how?" and "how far?":

- **Durability comes from the transaction log.** Before `COMMIT` returns, the description of the changes is written to the log on disk. The changed data itself is written later. After a crash, SQL Server reads the log, repeats committed changes that are missing, and undoes unfinished transactions.
- **Isolation has levels,** and the default is not the strictest one. Chapter 3 shows what each level allows.

Consistency covers only the rules that you declare, such as keys and `CHECK` constraints. A rule that lives only in the program isn't protected by the database.

### Nested transactions

Procedures call other procedures, and each one wants its own changes to be all or nothing. So each one says `BEGIN TRANSACTION` and `COMMIT`. A **nested transaction** is what we get then: a `BEGIN TRANSACTION` while a transaction is already open. It looks like a small transaction inside a large one, as if it could be saved or undone by itself.

**SQL Server doesn't work that way.** A session has only one transaction. A second `BEGIN TRANSACTION` doesn't start another one; it only adds 1 to a counter, `@@TRANCOUNT`:

| Statement | `@@TRANCOUNT` after it | What it does to the data |
| --- | --- | --- |
| `BEGIN TRANSACTION` | 1 | starts the transaction |
| `BEGIN TRANSACTION` | 2 | nothing, the counter goes up |
| `COMMIT` | 1 | nothing is saved |
| `COMMIT` | 0 | saves all changes |

A plain `ROLLBACK`, without a name, undoes all changes and sets the counter to 0, whatever it was.

So there are two rules, and both surprise people.

**1. An inner `COMMIT` saves nothing.** Both price changes are undone here, including the one that was "committed":

```sql
BEGIN TRANSACTION;                              -- outer
UPDATE Products SET Price = 50 WHERE ProductId = 1;
BEGIN TRANSACTION;                              -- "inner"
UPDATE Products SET Price = 26 WHERE ProductId = 2;
SELECT @@TRANCOUNT AS AfterTwoBegins;
COMMIT;                                         -- "commits the inner one"
SELECT @@TRANCOUNT AS AfterOneCommit;
ROLLBACK;
SELECT ProductId, Price FROM Products WHERE ProductId IN (1, 2);
```

```text
AfterTwoBegins
--------------
2

AfterOneCommit
--------------
1

ProductId  Price
---------  -----
1          49.00
2          25.00
```

**2. An inner `ROLLBACK` undoes everything.** A called procedure that wants to undo only its own work ends the caller's transaction too. Before you read on: what are the two prices at the end?

```sql
CREATE PROCEDURE dbo.CheckStock AS
BEGIN
    BEGIN TRANSACTION;
    ROLLBACK;                      -- "undo only my own work"
END;
GO
BEGIN TRANSACTION;
UPDATE Products SET Price = 50 WHERE ProductId = 1;
EXEC dbo.CheckStock;
SELECT @@TRANCOUNT AS OpenTransactions;
UPDATE Products SET Price = 26 WHERE ProductId = 2;    -- the caller goes on
COMMIT;
GO
SELECT ProductId, Price FROM Products WHERE ProductId IN (1, 2);
```

```text
Msg 266: Transaction count after EXECUTE indicates a mismatching number of
  BEGIN and COMMIT statements. Previous count = 1, current count = 0.

OpenTransactions
----------------
0

Msg 3902: The COMMIT TRANSACTION request has no corresponding BEGIN
  TRANSACTION.

ProductId  Price
---------  -----
1          49.00
2          26.00
```

The keyboard is back at 49, but the mouse costs 26. The caller went on without a transaction, so its `UPDATE` was saved at once, and its `COMMIT` had nothing to commit. Error 266 says that the count after the procedure isn't the count before it.

Giving the inner transaction a name doesn't help. `ROLLBACK` knows only the name of the outermost one:

```sql
BEGIN TRANSACTION Basket;
BEGIN TRANSACTION OneItem;
ROLLBACK TRANSACTION OneItem;
GO
SELECT @@TRANCOUNT AS StillOpen;
ROLLBACK;
```

```text
Msg 6401: Cannot roll back OneItem. No transaction or savepoint of that name
  was found.

StillOpen
---------
2
```

### Savepoints: undo only a part

A **savepoint** is a mark inside the transaction. `SAVE TRANSACTION name` sets it, and `ROLLBACK TRANSACTION name` undoes what happened after it. The transaction stays open, and `@@TRANCOUNT` doesn't change.

```sql
BEGIN TRANSACTION;
UPDATE Products SET Price = 50 WHERE ProductId = 1;
SAVE TRANSACTION BeforeMouse;
UPDATE Products SET Price = 26 WHERE ProductId = 2;
ROLLBACK TRANSACTION BeforeMouse;
SELECT @@TRANCOUNT AS StillOpen;
COMMIT;
SELECT ProductId, Price FROM Products WHERE ProductId IN (1, 2);
```

```text
StillOpen
---------
1

ProductId  Price
---------  -----
1          50.00
2          25.00
```

It works only while the transaction can still be committed, so not after an error under `XACT_ABORT ON`.

### A procedure that can be called both ways

The rule that works is simple: **the code that started the transaction ends it.** A procedure looks at `@@TRANCOUNT` when it begins. If nobody has started a transaction, it starts one, and commits or rolls back itself. Otherwise it only does its work, and passes errors on with `THROW`:

```sql
CREATE PROCEDURE dbo.AddOrder
    @Customer nvarchar(40), @ProductId int, @Quantity int
AS
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @mine bit = IIF(@@TRANCOUNT = 0, 1, 0);   -- is it my job?
BEGIN TRY
    IF @mine = 1 BEGIN TRANSACTION;
    INSERT Orders (Customer, ProductId, Quantity)
    VALUES (@Customer, @ProductId, @Quantity);
    UPDATE Products SET Stock = Stock - @Quantity WHERE ProductId = @ProductId;
    IF @mine = 1 COMMIT;
END TRY
BEGIN CATCH
    IF @mine = 1 AND @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO
EXEC dbo.AddOrder N'Noor', 1, 1;          -- alone: it commits
BEGIN TRANSACTION;
EXEC dbo.AddOrder N'Omar', 2, 1;          -- inside: it only does the work
SELECT @@TRANCOUNT AS AfterTheCall;
ROLLBACK;                                 -- the caller decides
SELECT Customer FROM Orders WHERE Customer IN (N'Noor', N'Omar');
```

```text
AfterTheCall
------------
1

Customer
--------
Noor
```

Called alone, the procedure saved Noor's order. Called inside our transaction, it left the decision to us, and the `ROLLBACK` removed Omar's order. If it fails inside, `XACT_ABORT ON` makes sure that nothing can be committed: the whole transaction is rolled back, or, if the caller is inside `TRY`, it waits for the caller's `ROLLBACK`. A procedure that only wants to refuse something, without an error, can set a savepoint before its changes and roll back to it.

### What you must know about transactions

- **ACID** means atomic, consistent, isolated and durable.
- **A transaction is all or nothing, but only with the right error handling.** With `XACT_ABORT OFF`, the default in a session, many errors cancel one statement and leave the transaction open.
- **There are no real nested transactions.** An inner `COMMIT` saves nothing, and a `ROLLBACK` without a savepoint name ends the whole transaction, including the part of the caller.
- **Whoever starts a transaction ends it.** A procedure that may be called inside one checks `@@TRANCOUNT` first.
- **`@@TRANCOUNT` says whether a transaction is open,** and `XACT_STATE()` says whether it can still be committed: `1` yes, `-1` only roll back, `0` none.
- **A rollback undoes table changes, including `CREATE TABLE` and `TRUNCATE TABLE`.** It doesn't give back identity and sequence numbers, and it doesn't change variables, not even a table variable, a table that is held in a variable. Gaps in an `IDENTITY` column are normal.
- **An open transaction keeps what it has locked** until `COMMIT` or `ROLLBACK`. So it should be short, and never wait for a user or for another system.
- **Avoid implicit transactions.** With `SET IMPLICIT_TRANSACTIONS ON`, a statement starts a transaction by itself and waits for a `COMMIT` that is easy to forget.
- **A commit can be made faster and less safe.** With delayed durability, `COMMIT` returns before the log is on disk, so a crash can lose the last transactions. Use it only where that is acceptable.

**Questions to try:**

- [1.1 Saving an order also writes two notes to a log table. The notes may fail, and the order must still be saved. How do you write it?](#answer-1-1)
- [1.2 A transaction inserted an order, created a table and filled a table variable, and then rolled back. What is left?](#answer-1-2)

## 2. Locks and blocking

In a busy shop, many sessions work on the same rows at the same moment. Isolation, the I of ACID, means that they don't see each other's half-done work. SQL Server does this mainly with locks.

### What a lock is

A **lock** is a note that SQL Server keeps for a session: "session A is changing this row". Before a session reads or changes a row, it asks for a lock on it. If the request fits with the locks that others hold on that row, the session gets it. If not, it waits. This waiting is called **blocking**. You write none of this: SQL Server takes and releases the locks by itself.

### Shared, exclusive and update locks

A lock says what its owner is doing. This is its **lock mode**, and three modes matter most.

**Shared lock (S): "I am reading this."** Maria and Tom open the page of the desk lamp at the same moment. Reading changes nothing, so both can hold a shared lock on the row at once. While somebody holds one, which is usually only for the moment of the read, nobody can change the row.

**Exclusive lock (X): "I am changing this."** Maria buys the last lamp, and her transaction sets the stock from 1 to 0. Until she commits, the 0 can still be rolled back. So only one session can hold an exclusive lock on a row, and nobody else gets a shared or an exclusive lock on it meanwhile.

**Update lock (U): "I am reading this, and I may change it."** An `UPDATE` first finds its row and then changes it. Suppose that an `UPDATE` searched with a shared lock, and kept it until it had written. Two buyers' updates could both find the lamp. Each would then ask for an exclusive lock, and wait for the other one to give up its shared lock. Neither could go on: a **deadlock** (chapter 6).

So an `UPDATE` searches with update locks instead. Others can still read the row, but only one session at a time can hold an update lock on it, and the second writer waits before it holds anything there. When the first one changes the row, its update lock becomes an exclusive lock.

Which locks two sessions can hold on the same row is a common question:

| Session A holds | B asks for S | B asks for U | B asks for X |
| --- | --- | --- | --- |
| S, reading | gets it | gets it | waits |
| U, may change | gets it | waits | waits |
| X, changing | waits | waits | waits |

In short: readers share, and a writer is alone.

### How long a lock is held

This matters as much as the mode. With the default settings:

- **An exclusive lock is held until the end of the transaction,** at every isolation level.
- **A shared lock is released as soon as the row has been read** (chapter 3 shows what follows from that).
- **An update lock is taken on each row that an `UPDATE` examines.** It becomes exclusive if the row is changed, and is released if not.
- **An update lock that you ask for with `UPDLOCK` stays** until the transaction ends.
- **Rolling back to a savepoint releases the locks** that were taken after it, [except a lock that was escalated (see below) or made stronger](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/rollback-transaction-transact-sql) since then.

### Watch a reader and a writer

Session A sells the last lamp and doesn't commit yet. Session B reads the same row:

```sql
-- A1: sells the last desk lamp, and doesn't commit yet
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0 WHERE ProductId = 3;

-- B1: reads the same row   <-- B waits
SELECT Name, Stock FROM Products WHERE ProductId = 3;

-- A2
COMMIT;
```

```text
B1 (after A2):
Name       Stock
---------  -----
Desk lamp  0
```

B asked for a shared lock while A held an exclusive one, so it got no answer until A committed. It couldn't show 0, because A might still roll back.

An update lock behaves differently. We can ask for one ourselves with the hint `UPDLOCK`. A **hint** is written after the table name, and changes how this query locks:

```sql
-- A1: takes an update lock on the lamp
BEGIN TRANSACTION;
SELECT Stock FROM Products WITH (UPDLOCK) WHERE ProductId = 3;

-- B1: only reads: it asks for a shared lock
SELECT Stock FROM Products WHERE ProductId = 3;

-- C1: may want to change it: it asks for an update lock   <-- C waits
BEGIN TRANSACTION;
SELECT Stock FROM Products WITH (UPDLOCK) WHERE ProductId = 3;
COMMIT;

-- A2
COMMIT;
```

```text
A1:
Stock
-----
1

B1:
Stock
-----
1

C1 (after A2):
Stock
-----
1
```

B read at once, because a shared lock fits with an update lock. C wanted an update lock too, and had to wait until A committed.

### What gets locked

A lock can be on one row, on a page, which is the 8 KB block that rows are stored in, or on the whole table. In the list of locks below, a row appears as `KEY`, and the table as `OBJECT`.

### Intent locks

Suppose that a session wants to lock the whole table, for example to reload all its data. To have it to itself, with an exclusive lock, it must be sure that nobody holds a lock on any row of it, and looking at millions of rows to find out would be slow. So before SQL Server locks a row, it puts an **intent lock** on the page and on the table, `IS` for reading and `IX` for changing: "something below is locked". `IS` and `IX` of different sessions fit together, so two sessions can change two different rows of one table. Here are all the locks of a writer and a waiting reader:

```sql
-- A1
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0 WHERE ProductId = 3;

-- B1   <-- B waits
SELECT Name, Stock FROM Products WHERE ProductId = 3;

-- C1: looks at the locks
SELECT request_session_id AS SessionId, resource_type AS Resource,
       request_mode AS Mode, request_status AS Status
FROM sys.dm_tran_locks
WHERE resource_database_id = DB_ID() AND resource_type <> 'DATABASE'
ORDER BY request_session_id, resource_type;

-- A2
COMMIT;
```

```text
C1:
SessionId  Resource  Mode  Status
---------  --------  ----  ------
59         KEY       X     GRANT
59         OBJECT    IX    GRANT
59         PAGE      IX    GRANT
74         KEY       S     WAIT
74         OBJECT    IS    GRANT
74         PAGE      IS    GRANT

B1 (after A2):
Name       Stock
---------  -----
Desk lamp  0
```

A, session 59, holds an exclusive lock on the row and intent locks above it. B, session 74, has its intent locks and waits (`WAIT`) for a shared lock on the row.

### Find the session that blocks

A short wait is normal. A waiting request uses no processor, so a server full of blocked requests can look idle. It becomes an incident when sessions queue up: C waits for B, B waits for A, and after some minutes the whole application stands still. The one at the front, which blocks others and waits for nobody, is the **head blocker**. This is how to find it:

```sql
-- A1: changes the lamp, and then does nothing
BEGIN TRANSACTION;
UPDATE Products SET Price = 39 WHERE ProductId = 3;

-- B1: changes the keyboard, then the lamp   <-- B waits
BEGIN TRANSACTION;
UPDATE Products SET Price = 51 WHERE ProductId = 1;
UPDATE Products SET Stock = Stock + 1 WHERE ProductId = 3;
COMMIT;

-- C1: wants to read the keyboard   <-- C waits
SELECT Price FROM Products WHERE ProductId = 1;

-- D1: asks who waits for whom
SELECT s.session_id AS SessionId, r.blocking_session_id AS BlockedBy,
       s.status, r.wait_type,
       IIF(s.open_transaction_count > 0, 'yes', 'no') AS OpenTran
FROM sys.dm_exec_sessions AS s
LEFT JOIN sys.dm_exec_requests AS r ON r.session_id = s.session_id
WHERE s.database_id = DB_ID() AND s.session_id <> @@SPID
ORDER BY s.session_id;

-- A2
ROLLBACK;
```

```text
D1:
SessionId  BlockedBy  status    wait_type  OpenTran
---------  ---------  --------  ---------  --------
59         NULL       sleeping  NULL       yes
73         59         running   LCK_M_U    yes
74         73         running   LCK_M_S    no

C1 (after A2):
Price
-----
51.00
```

`BlockedBy` names the session that each one waits for. C waits for B, although it only reads the row that B changed. B waits for A. And A, session 59, waits for nobody: it is **sleeping** with an open transaction. It is the head blocker. The wait type names the lock that is wanted: `LCK_M_U` is an update lock, `LCK_M_S` a shared one. `running` means that a statement hasn't finished. A sleeping head blocker usually means that a program started a transaction and then did something else, or ignored an error and never ended it.

- **Its last statement** is in `sys.dm_exec_connections.most_recent_sql_handle`, which you read with `sys.dm_exec_sql_text`.
- **`KILL` with the session number** ends it, and rolls back its transaction. A large rollback takes time, and the locks stay until it is done.
- **Then fix the cause.** Ending the session helps only until the next time.

### Lock time-outs

By default, a request waits for a lock forever, or in practice until the program's own time limit. `SET LOCK_TIMEOUT` sets a limit in milliseconds:

```sql
-- A1
BEGIN TRANSACTION;
UPDATE Products SET Price = 39 WHERE ProductId = 3;

-- B1: waits at most one second
SET LOCK_TIMEOUT 1000;
BEGIN TRANSACTION;
UPDATE Products SET Price = 51 WHERE ProductId = 1;
SELECT Price FROM Products WHERE ProductId = 3;
GO
SELECT @@TRANCOUNT AS OpenTransactions;
ROLLBACK;

-- A2
ROLLBACK;
```

```text
B1:
Msg 1222: Lock request time out period exceeded.

OpenTransactions
----------------
1
```

With `XACT_ABORT OFF`, as here, the error cancels only the statement, and the transaction is still open: handle it, and roll back. With `XACT_ABORT ON`, the transaction is rolled back.

### Lock escalation

Each lock needs memory. So when one statement takes very many locks, SQL Server swaps them for one lock on the whole table. This is **lock escalation**. SQL Server [tries to escalate](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/resolve-blocking-problems-caused-lock-escalation) when one statement holds at least 5,000 locks on one table, and also when locks use too much memory.

```sql
BEGIN TRANSACTION;
UPDATE ActivityLog SET Note = 'seen' WHERE LogId <= 1000;
SELECT resource_type AS Resource, request_mode AS Mode, COUNT(*) AS Locks
FROM sys.dm_tran_locks
WHERE request_session_id = @@SPID AND resource_type <> 'DATABASE'
GROUP BY resource_type, request_mode;
ROLLBACK;
GO
BEGIN TRANSACTION;
UPDATE ActivityLog SET Note = 'seen' WHERE LogId <= 10000;
SELECT resource_type AS Resource, request_mode AS Mode, COUNT(*) AS Locks
FROM sys.dm_tran_locks
WHERE request_session_id = @@SPID AND resource_type <> 'DATABASE'
GROUP BY resource_type, request_mode;
ROLLBACK;
```

```text
Resource  Mode  Locks
--------  ----  -----
OBJECT    IX    1
PAGE      IX    5
KEY       X     1000

Resource  Mode  Locks
--------  ----  -----
OBJECT    X     1
```

With 1,000 rows we hold 1,000 row locks. With 10,000 rows there is one lock, `X` on the table, and with these settings nobody else can read or change anything in it. So a large change is done in small transactions. Without `BEGIN TRANSACTION`, each `DELETE` here commits by itself:

```sql
WHILE 1 = 1
BEGIN
    DELETE TOP (1000) FROM ActivityLog WHERE Note = 'old';
    IF @@ROWCOUNT = 0 BREAK;          -- no row was left
END;
```

### Optimized locking

SQL Server 2025 and Azure SQL Database have a newer way, [**optimized locking**](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optimized-locking). A row is locked only while it is being changed. Until the commit, the transaction keeps one lock for all the rows that it changed, on its own transaction number, and whoever wants a changed row waits for that lock. So it needs far less memory, and escalation is rare. Two writers of the same row still wait for each other.

In Azure SQL Database it is always on. On SQL Server you switch it on for each database, which also needs accelerated database recovery, a newer way of recovery that keeps old versions of rows in the database. With read committed snapshot (chapter 4), an `UPDATE` then takes no update locks on rows that it only examines, so the wait in question 2.2 may not happen. This chapter describes SQL Server without optimized locking.

### What you must know about locks and blocking

- **Blocking is normal; long blocking is the problem.** Ask how long, and who is at the head of the chain.
- **The cure is to hold locks for a shorter time and on fewer rows:** short transactions, no user input or web calls inside them, and small batches for large changes.
- **An index on the searched column is often the fix.** Without one, an `UPDATE` reads every row with update locks, and waits for rows that others have locked, even for rows that it doesn't change.
- **A time-out in the program doesn't end the transaction** unless `XACT_ABORT` is on (chapter 7).
- **Changing a table's structure needs a schema modification lock (Sch-M),** and every query holds a schema stability lock (Sch-S). So an `ALTER TABLE` waits for a long report, and new queries then wait behind the `ALTER TABLE`.
- **Turning escalation off is rarely right.** Smaller batches solve the same problem without the risk of running out of lock memory.

**Questions to try:**

- [2.1 Your API times out, and the database server's processor is almost idle. How do you find out whether it is blocking, and what do you do?](#answer-2-1)
- [2.2 An `UPDATE` of one order waits for a transaction that changed a different order. How is that possible?](#answer-2-2)
- [2.3 A nightly job changes two million rows, and users get time-outs. What do you change?](#answer-2-3)

## 3. Isolation levels

Tom runs a report while Maria is buying. Should Tom's query wait for Maria, or read whatever is there, right or not? No single answer fits every query. So each session chooses how careful its reads are. This choice is its **isolation level**.

With locks, a careful level gives answers that you can trust, but makes others wait longer. A careless one is faster, and can give wrong answers. Three kinds of wrong answer matter, and interviewers use their names:

| Name | In plain words | In the shop |
| --- | --- | --- |
| **Dirty read** | you see a change that isn't committed yet, and may still be cancelled | Tom sees 0 keyboards, and then Maria's order is rolled back |
| **Non-repeatable read** | you read a row twice in one transaction, and it has changed | the price is 49, and a moment later 59 |
| **Phantom** | you run a query twice in one transaction, and there are new rows | there are 3 orders with the status `New`, and then 4 |

SQL Server has five levels. We take them one at a time, starting with the least careful one.

### Read uncommitted: read whatever is there

The session asks for no shared locks. So it never waits for a writer, and it sees changes that aren't committed. The table hint `NOLOCK` does the same for one table:

```sql
-- A1: takes all keyboards, but hasn't committed
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0 WHERE ProductId = 1;

-- B1: reads with NOLOCK
SELECT Stock FROM Products WITH (NOLOCK) WHERE ProductId = 1;

-- A2: changes its mind
ROLLBACK;

-- B2
SELECT Stock FROM Products WHERE ProductId = 1;
```

```text
B1:
Stock
-----
0

B2:
Stock
-----
10
```

B read 0 keyboards. That was never true, because A rolled back: this is a dirty read.

### Read committed: only what is committed

This is the **default**. A read asks for a shared lock, so it waits while a writer holds the row (chapter 2). It never sees uncommitted data. But the lock is released as soon as the row has been read, so the row can change before you read it again:

```sql
-- B1
BEGIN TRANSACTION;
SELECT Price FROM Products WHERE ProductId = 1;

-- A1: changes the price, and commits at once
UPDATE Products SET Price = 59 WHERE ProductId = 1;

-- B2: reads the same row again
SELECT Price FROM Products WHERE ProductId = 1;
COMMIT;
```

```text
B1:
Price
-----
49.00

B2:
Price
-----
59.00
```

B saw two prices inside one transaction: a non-repeatable read. A page that only reads a row and shows it needs no more than this level.

### Repeatable read: what you have read doesn't change

At this level, the shared locks are kept until the end of the transaction:

```sql
-- B1
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
BEGIN TRANSACTION;
SELECT Price FROM Products WHERE ProductId = 1;

-- A1: tries to change the price   <-- A waits
UPDATE Products SET Price = 59 WHERE ProductId = 1;

-- B2
SELECT Price FROM Products WHERE ProductId = 1;
COMMIT;
```

```text
B1:
Price
-----
49.00

B2:
Price
-----
49.00
```

B reads the same price twice, and A has to wait until B has finished. But only the rows that were read are locked. A row that doesn't exist yet can't be locked in this way, so new rows can still appear:

```sql
-- B1: counts the orders that are still new
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
BEGIN TRANSACTION;
SELECT COUNT(*) AS NewOrders FROM Orders WHERE Status = 'New';

-- A1: adds an order
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);

-- B2
SELECT COUNT(*) AS NewOrders FROM Orders WHERE Status = 'New';
COMMIT;
```

```text
B1:
NewOrders
---------
3

B2:
NewOrders
---------
4
```

First 3 orders, then 4: a phantom.

### Serializable: as if you were alone

An index, and the table itself, keeps its rows in order. A **gap** is the place between two neighbouring rows, where a new one could go. This level locks the rows that were read **and the gaps around them**, so that nothing new can appear there. The result is as if the transactions ran one after the other:

```sql
-- B1
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
SELECT COUNT(*) AS NewOrders FROM Orders WHERE Status = 'New';

-- A1: tries to add an order   <-- A waits
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);

-- C1: looks at the locks
SELECT request_session_id AS SessionId, resource_type AS Resource,
       request_mode AS Mode, request_status AS Status, COUNT(*) AS Locks
FROM sys.dm_tran_locks
WHERE resource_database_id = DB_ID() AND resource_type = 'KEY'
GROUP BY request_session_id, resource_type, request_mode, request_status
ORDER BY request_session_id;

-- B2
SELECT COUNT(*) AS NewOrders FROM Orders WHERE Status = 'New';
COMMIT;
```

```text
B1:
NewOrders
---------
3

C1:
SessionId  Resource  Mode      Status  Locks
---------  --------  --------  ------  -----
57         KEY       RangeS-S  GRANT   5
68         KEY       RangeI-N  WAIT    1

B2:
NewOrders
---------
3
```

B, session 57, holds **key-range locks** (`RangeS-S`). Each one covers a row and the gap before it. A, session 68, wants to put a new row into such a gap. It asks for that with `RangeI-N`, and waits.

What gets locked depends on the index:

- **Without an index on `Status`,** as here, B had to read every order to find the new ones. It has five locks for four orders: the fifth covers the gap after the last one. Nobody can add any order.
- **With an index on `Status`,** the entries stand in order: first the three `New` ones, then the `Paid` one. In a test, B locked these four: the three that it read, and the next one, which closes the last gap. What would come after that stays free.

So an insert can wait although B never searched for its status (question 3.3).

### Snapshot: one picture of the data

The fifth level, `SNAPSHOT`, works in another way. It reads old copies of the rows, so that the whole transaction sees the data as it was at one moment. Its reads don't wait for writers, and don't make writers wait. The database must first allow it. Chapter 4 explains how.

### Which level to choose

| Level | Dirty | Non-repeatable | Phantom | How it reads |
| --- | --- | --- | --- | --- |
| `READ UNCOMMITTED` | yes | yes | yes | without shared locks |
| `READ COMMITTED` (default) | no | yes | yes | shared locks, released at once |
| `REPEATABLE READ` | no | no | yes | shared locks, held to the end |
| `SERIALIZABLE` | no | no | no | range locks, held to the end |
| `SNAPSHOT` | no | no | no | old versions of rows |

"Yes" means that the wrong answer can happen. `SNAPSHOT` allows none of the three, but two transactions can still break a rule together, which is write skew (chapter 4). In an interview, the next question is which level you would use:

| You need | Use |
| --- | --- |
| an ordinary request | the default, `READ COMMITTED` |
| a report whose queries must agree with each other | `SNAPSHOT`, once the database allows it |
| rows that you read again to stay as they were | `REPEATABLE READ` |
| a check that must still be true at the commit, such as "is anybody else on duty?" | `SERIALIZABLE`, kept short, with a retry for deadlocks |
| to read a row and then change it | `UPDLOCK`, or a condition such as `Stock >= 1` in the `UPDATE` (chapter 5) |
| a rough number, where money and stock don't depend on it | `READ UNCOMMITTED` is acceptable |

You set a level for your session, and it stays until you change it. A level that is set inside a stored procedure lasts only until the procedure ends.

```sql
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
```

A table hint changes the level for one table in one query. `WITH (HOLDLOCK)`, for example, reads that table as `SERIALIZABLE` does.

### What you must know about isolation levels

- **The level changes how you read.** What a transaction changes stays locked until it ends, at every level.
- **A higher level with locks means more waiting and more deadlocks.** So use the default, raise the level only for the transaction that needs it, and set it back afterwards.
- **`NOLOCK` isn't a fix for blocking.** It can return data that is rolled back a moment later, and a query that reads through a whole table can [return a row twice or miss it](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table), because rows can move to another place while it reads without locks. A `NOLOCK` query still waits for a change of the table's structure.
- **`READ COMMITTED` doesn't protect a decision.** A value that you read can change before you act on it, even inside a transaction. Chapter 5 is about that.
- **Azure SQL Database behaves differently by default:** its `READ COMMITTED` reads old versions of rows and doesn't wait for writers, because the database option `READ_COMMITTED_SNAPSHOT` is on (chapter 4).

**Questions to try:**

- [3.1 "We add `NOLOCK` to all reports, so that they never wait." What do you answer?](#answer-3-1)
- [3.2 A report reads a total and then the details in one transaction, and they don't match. Why, and how do you fix it?](#answer-3-2)
- [3.3 A `SERIALIZABLE` transaction has read the new orders. Which inserts have to wait, if `Status` has an index?](#answer-3-3)

## 4. Row versioning: reading without waiting

So far, a reader waits for a writer, and at higher levels a writer waits for a reader. SQL Server can avoid both: before a row is changed, it keeps a copy of the old one. A reader gets the last committed copy instead of waiting. This is **row versioning**, and it comes in two forms.

### Read committed snapshot

The database option `READ_COMMITTED_SNAPSHOT`, often called **RCSI**, changes what the default level does. With it on, each **statement** reads the data as it was committed when the statement started, and takes no locks on the rows:

```sql
-- A1: switches row versioning on for read committed
ALTER DATABASE CURRENT SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;

-- A2: sells the last desk lamp, and doesn't commit yet
BEGIN TRANSACTION;
UPDATE Products SET Stock = 0 WHERE ProductId = 3;

-- B1: reads the same row, and doesn't wait
SELECT Stock FROM Products WHERE ProductId = 3;

-- A3
COMMIT;

-- B2
SELECT Stock FROM Products WHERE ProductId = 3;
```

```text
B1:
Stock
-----
1

B2:
Stock
-----
0
```

B didn't wait, and saw the last committed stock, 1. After A's commit it sees 0. The queries don't change. An `UPDATE`, and a query with `UPDLOCK`, still work on the current row under a lock, and wait for other writers. So the fixes of chapter 5 work with read committed snapshot, too.

### Snapshot isolation

`SNAPSHOT` is a level that a session asks for, after the database allows it. Here the whole **transaction** sees one picture of the data, taken at its first read. It also can't change a row that somebody else has changed since then: that is an **update conflict**.

```sql
-- A1: allows snapshot isolation
ALTER DATABASE CURRENT SET ALLOW_SNAPSHOT_ISOLATION ON;

-- B1
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
BEGIN TRANSACTION;
SELECT Price FROM Products WHERE ProductId = 1;

-- A2: changes the price and commits
UPDATE Products SET Price = 59 WHERE ProductId = 1;

-- B2: still sees the old price, and then tries to change it
SELECT Price FROM Products WHERE ProductId = 1;
UPDATE Products SET Price = Price + 1 WHERE ProductId = 1;

-- B3
SELECT @@TRANCOUNT AS OpenTransactions;
```

```text
B1:
Price
-----
49.00

B2:
Price
-----
49.00

Msg 3960: Snapshot isolation transaction aborted due to update conflict. You
  cannot use snapshot isolation to access table 'dbo.Products' directly or
  indirectly in database 'InterviewShopTx' to update, delete, or insert the
  row that has been modified or deleted by another transaction. Retry the
  transaction or change the isolation level for the update/delete statement.

B3:
OpenTransactions
----------------
0
```

B kept seeing 49, although A had committed 59. Then B wanted to change that row, based on a picture that was out of date. SQL Server stopped it with an update conflict, error 3960, and rolled B's transaction back. The program has to run the whole transaction again.

| | Read committed snapshot | Snapshot isolation |
| --- | --- | --- |
| Switched on with | `READ_COMMITTED_SNAPSHOT ON` | `ALLOW_SNAPSHOT_ISOLATION ON` |
| Used by | every `READ COMMITTED` query | sessions that set `SNAPSHOT` |
| A query sees | what was committed when it started | what was committed at the first read |
| Update conflicts | no | yes, error 3960 |
| Changes in the program | none, but check code that relied on waiting | set the level, retry on conflict |

### What a snapshot doesn't protect

A snapshot watches the rows that you change, and not the rows that your decision was based on. When two transactions read the same rows, and then each changes a different one, the result can break a rule that both checked. This is called **write skew**.

For example, at least one person must be on duty. Asha and Ben both want to leave. Each one checks that two are on duty, and then changes only their own row:

```sql
-- A1
ALTER DATABASE CURRENT SET ALLOW_SNAPSHOT_ISOLATION ON;

-- A2: Asha wants to go off duty
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
BEGIN TRANSACTION;
SELECT COUNT(*) AS OnDuty FROM Staff WHERE OnDuty = 1;

-- B1: Ben wants the same
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
BEGIN TRANSACTION;
SELECT COUNT(*) AS OnDuty FROM Staff WHERE OnDuty = 1;

-- A3: two are on duty, so Asha can go
UPDATE Staff SET OnDuty = 0 WHERE StaffId = 1;
COMMIT;

-- B2: two are on duty, so Ben can go
UPDATE Staff SET OnDuty = 0 WHERE StaffId = 2;
COMMIT;

-- A4
SELECT Name, OnDuty FROM Staff;
```

```text
A2:
OnDuty
------
2

B1:
OnDuty
------
2

A4:
Name  OnDuty
----  ------
Asha  0
Ben   0
```

Now nobody is on duty. There was no conflict, because they changed different rows. Each decision was based on a row that the other one was changing. Only `SERIALIZABLE` or an explicit lock prevents it:

```sql
-- A1: Asha
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
SELECT COUNT(*) AS OnDuty FROM Staff WHERE OnDuty = 1;

-- B1: Ben
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
SELECT COUNT(*) AS OnDuty FROM Staff WHERE OnDuty = 1;

-- A2   <-- A waits
UPDATE Staff SET OnDuty = 0 WHERE StaffId = 1;

-- B2
UPDATE Staff SET OnDuty = 0 WHERE StaffId = 2;

-- A3
IF @@TRANCOUNT > 0 COMMIT;

-- B3
IF @@TRANCOUNT > 0 COMMIT;

-- A4
SELECT Name, OnDuty FROM Staff;
```

```text
A1:
OnDuty
------
2

B1:
OnDuty
------
2

B2:
Msg 1205: Transaction (Process ID 73) was deadlocked on lock resources with
  another process and has been chosen as the deadlock victim. Rerun the
  transaction.

A4:
Name  OnDuty
----  ------
Asha  0
Ben   1
```

With `SERIALIZABLE`, both hold locks on what they have read, so each update waits for the other. SQL Server ends that deadlock by cancelling Ben. It is gentler to read with `UPDLOCK, HOLDLOCK`: `UPDLOCK` lets only one session read this way, so Ben waits at the read and then sees the truth, and `HOLDLOCK` keeps new rows out:

```sql
-- A1: Asha
BEGIN TRANSACTION;
SELECT COUNT(*) AS OnDuty FROM Staff WITH (UPDLOCK, HOLDLOCK) WHERE OnDuty = 1;

-- B1: Ben   <-- B waits
BEGIN TRANSACTION;
SELECT COUNT(*) AS OnDuty FROM Staff WITH (UPDLOCK, HOLDLOCK) WHERE OnDuty = 1;

-- A2
UPDATE Staff SET OnDuty = 0 WHERE StaffId = 1;
COMMIT;

-- B2: only one is on duty now, so Ben stays
COMMIT;
```

```text
A1:
OnDuty
------
2

B1 (after A2):
OnDuty
------
1
```

### What you must know about row versioning

- **Versions have a price.** They are kept in the **version store**: in `tempdb`, or in the database itself if accelerated database recovery is on. Changed rows can carry 14 extra bytes that point to them.
- **A long transaction keeps old versions alive.** With snapshot isolation, or a long query under RCSI, the version store grows until it ends. If the space runs out, queries start to fail.
- **Switching RCSI on or off needs a quiet moment:** the `ALTER DATABASE` waits until it is alone in the database, or `WITH ROLLBACK IMMEDIATE` ends the other connections.
- **Some code relied on waiting,** and can now act on an old value (answer 4.2).
- **Writers still block and deadlock each other,** and RCSI alone doesn't prevent a lost update.

**Questions to try:**

- [4.1 Read committed snapshot or snapshot isolation: what is the difference, and which would you switch on first?](#answer-4-1)
- [4.2 After RCSI is switched on, some goods are shipped twice. What happened?](#answer-4-2)
- [4.3 How would you switch RCSI on in a database that is in use?](#answer-4-3)
- [4.4 `tempdb` has been growing since row versioning was switched on. What do you look for?](#answer-4-4)

## 5. Two users change the same row

One desk lamp is left, and two customers click "buy" at the same moment. The program reads the stock, checks that it is at least 1, and saves the new stock:

```sql
-- A1: the program reads the stock
SELECT Stock FROM Products WHERE ProductId = 3;

-- B1: another copy of the program does the same
SELECT Stock FROM Products WHERE ProductId = 3;

-- A2: it saw 1, so it saves the new stock, 0, and the order
UPDATE Products SET Stock = 0 WHERE ProductId = 3;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 3, 1);

-- B2: it also saw 1
UPDATE Products SET Stock = 0 WHERE ProductId = 3;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Omar', 3, 1);

-- A3
SELECT Customer, ProductId, Quantity FROM Orders WHERE ProductId = 3;
SELECT Stock FROM Products WHERE ProductId = 3;
```

```text
A1:
Stock
-----
1

B1:
Stock
-----
1

A3:
Customer  ProductId  Quantity
--------  ---------  --------
Noor      3          1
Omar      3          1

Stock
-----
0
```

Two orders, one lamp. Both read 1, both calculated 0, and the second write covered the first. This is a **lost update**. A transaction around each of them doesn't help at the default level, because reading takes no lasting lock. The problem is the gap between reading and writing, and there are three ways to close it. The first reads and writes in one statement. The other two follow two ideas. **Pessimistic concurrency** assumes that somebody else will come, and makes them wait. **Optimistic concurrency** assumes that nobody else will, and checks at the moment of saving.

### One statement that checks and changes

Put the condition into the `UPDATE`, and ask how many rows it changed:

```sql
-- A1
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 3 AND Stock >= 1;
SELECT @@ROWCOUNT AS Sold;

-- B1   <-- B waits
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 3 AND Stock >= 1;
SELECT @@ROWCOUNT AS Sold;

-- A2
COMMIT;
```

```text
A1:
Sold
----
1

B1 (after A2):
Sold
----
0
```

B had to wait for A's lock, then checked the new stock, and changed nothing. The program sees 0 and says "sold out". This is the first choice whenever the new value can be calculated in SQL.

### Lock when you read

If the program must read first, decide, and then write, it can ask for an update lock while reading, with the hint `UPDLOCK`:

```sql
-- A1
BEGIN TRANSACTION;
SELECT Stock FROM Products WITH (UPDLOCK) WHERE ProductId = 3;

-- B1   <-- B waits
BEGIN TRANSACTION;
SELECT Stock FROM Products WITH (UPDLOCK) WHERE ProductId = 3;

-- A2
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 3;
COMMIT;

-- B2
COMMIT;
```

```text
A1:
Stock
-----
1

B1 (after A2):
Stock
-----
0
```

B had to wait at its read, and then saw 0. This is the pessimistic way. Both steps must be in one transaction, which must be short.

### Check the version when you write

A user opens a form and saves it five minutes later. We can't keep a transaction open that long. Instead, we remember which version of the row we saw, and save only if it is still that one. A `rowversion` column gets a new value with every change of the row:

```sql
-- A1: opens the edit form, and keeps the version that it saw
SELECT Price, Version INTO #Seen FROM Products WHERE ProductId = 1;
SELECT Price, Version FROM #Seen;

-- B1: saves a new price first
UPDATE Products SET Price = 59 WHERE ProductId = 1;

-- A2: saves only if the row still has that version
UPDATE Products SET Price = 45
WHERE ProductId = 1 AND Version = (SELECT Version FROM #Seen);
SELECT @@ROWCOUNT AS RowsChanged;
SELECT Price, Version FROM Products WHERE ProductId = 1;
```

```text
A1:
Price  Version
-----  ------------------
49.00  0x00000000000007D1

A2:
RowsChanged
-----------
0

Price  Version
-----  ------------------
59.00  0x00000000000007D4
```

`#Seen` is a temporary table, in which A keeps what it saw. No row was changed, so A knows that somebody was faster, and can show the new price or try again. This is the optimistic way.

| Way | Use it when | What it costs |
| --- | --- | --- |
| Condition in the `UPDATE` | the change can be written in SQL | almost nothing |
| `UPDLOCK` | you must read, decide and write, in a short time | others wait |
| `rowversion` | a person or another system is in between | a conflict must be handled |

### Insert only if it isn't there

A customer may have at most one order with the status `New`. The program checks first:

```sql
-- A1: a customer gets one open order, so check first
BEGIN TRANSACTION;
SELECT COUNT(*) AS OpenOrders FROM Orders
WHERE Customer = N'Noor' AND Status = 'New';

-- B1: the same request, clicked twice
BEGIN TRANSACTION;
SELECT COUNT(*) AS OpenOrders FROM Orders
WHERE Customer = N'Noor' AND Status = 'New';

-- A2
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);
COMMIT;

-- B2
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);
COMMIT;

-- A3
SELECT COUNT(*) AS OpenOrders FROM Orders
WHERE Customer = N'Noor' AND Status = 'New';
```

```text
A1:
OpenOrders
----------
0

B1:
OpenOrders
----------
0

A3:
OpenOrders
----------
2
```

Both found nothing, so both inserted. There was no row to lock. `HOLDLOCK` locks the place where the row would be, and `UPDLOCK` lets only one session hold it. So the second session waits at its read, instead of deadlocking at its insert, and then finds the order:

```sql
-- A1
BEGIN TRANSACTION;
SELECT COUNT(*) AS OpenOrders FROM Orders WITH (UPDLOCK, HOLDLOCK)
WHERE Customer = N'Noor' AND Status = 'New';

-- B1   <-- B waits
BEGIN TRANSACTION;
SELECT COUNT(*) AS OpenOrders FROM Orders WITH (UPDLOCK, HOLDLOCK)
WHERE Customer = N'Noor' AND Status = 'New';

-- A2
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);
COMMIT;

-- B2: it sees the order, and inserts nothing
COMMIT;
```

```text
A1:
OpenOrders
----------
0

B1 (after A2):
OpenOrders
----------
1
```

This works, but look at the price. `Orders` has no index on `Customer`, so the locked place is every order, and every other customer waits, too. With an index on `(Customer, Status)`, only a small range around that name is locked.

Better still, make the rule part of the table. Then every program has to follow it, even a new one:

```sql
-- A1: the rule becomes part of the table
CREATE UNIQUE INDEX OneNewOrder ON Orders (Customer) WHERE Status = 'New';

-- A2
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);

-- B1: the second click
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 2, 1);
```

```text
B1:
Msg 2601: Cannot insert duplicate key row in object 'dbo.Orders' with unique
  index 'OneNewOrder'. The duplicate key value is (Noor).

The statement has been terminated.
```

### Several workers, one queue

Orders with the status `New` wait to be packed. Two packers must not take the same one, and shouldn't wait for each other. `READPAST` skips rows that others have locked:

```sql
-- A1: a packer takes the next new order
BEGIN TRANSACTION;
WITH NextOrder AS (
    SELECT TOP (1) * FROM Orders WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE Status = 'New' ORDER BY OrderId)
UPDATE NextOrder SET Status = 'Packing'
OUTPUT inserted.OrderId, inserted.Customer;

-- B1: a second packer, while the first one is still busy
BEGIN TRANSACTION;
WITH NextOrder AS (
    SELECT TOP (1) * FROM Orders WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE Status = 'New' ORDER BY OrderId)
UPDATE NextOrder SET Status = 'Packing'
OUTPUT inserted.OrderId, inserted.Customer;

-- A2
COMMIT;

-- B2
COMMIT;
```

```text
A1:
OrderId  Customer
-------  --------
2        Tom

B1:
OrderId  Customer
-------  --------
3        Lena
```

Each query picks the oldest new order that nobody has locked, changes it, and returns it with `OUTPUT`. `ROWLOCK` asks for locks on single rows. A took order 2 and hasn't committed. B didn't wait, and got order 3. If a worker fails before the commit, the rollback makes the order `New` again. But a long transaction is a bad idea. For slow work, commit the status `Packing` and the time at once. Orders that stay in that status too long go back to the queue.

### What you must know about two users and one row

- **Reading and then writing is a race.** It shows only under load, so tests with one user pass.
- **Let the database decide:** a condition in the `UPDATE`, a unique constraint or index, or a `CHECK` constraint as the last safety net.
- **`UPDLOCK` without a transaction does nothing useful,** because the lock ends with the statement.
- **`UPDLOCK, HOLDLOCK` also protects a row that doesn't exist yet.** Use it for "update or insert", with an index on the searched columns, so that little else is locked.
- **`SERIALIZABLE` alone isn't enough for read and then write:** two sessions can both read, and then block each other in a deadlock (chapter 6).
- **Optimistic fits long pauses and rare conflicts; pessimistic fits short work and frequent conflicts.** Under heavy competition for one row, retries pile up. Then change that row as late as possible in the transaction, or split the stock over several rows.
- **For a rule that isn't a row,** such as "only one import at a time", `sp_getapplock` locks a name that you choose.
- **Test it with two sessions at once,** as here, or with a load test that checks the totals afterwards.

**Questions to try:**

- [5.1 Move 3 pieces of stock from one product to another, and never go below zero.](#answer-5-1)
- [5.2 Add to a product's stock, and insert the product if it doesn't exist. Two callers may do it at once.](#answer-5-2)
- [5.3 A user edits a product in a form for five minutes. Would you keep a transaction open?](#answer-5-3)
- [5.4 Several workers take jobs from one table. A worker crashes. How do you make sure that the job is done, and only once?](#answer-5-4)

## 6. Deadlocks

A **deadlock** is a circle of waiting: each session holds a lock that the next one needs. It isn't the same as blocking. A blocked session goes on when the other one finishes, but in a circle nobody can finish.

Here two sessions move stock between the keyboard and the mouse, in opposite directions:

```sql
-- A1: moves stock: first the keyboard
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 1;

-- B1: does it the other way round: first the mouse
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 2;

-- A2: now needs the mouse   <-- A waits
UPDATE Products SET Stock = Stock + 1 WHERE ProductId = 2;

-- B2: now needs the keyboard   <-- B waits
UPDATE Products SET Stock = Stock + 1 WHERE ProductId = 1;

-- A3
IF @@TRANCOUNT > 0 COMMIT;

-- B3
SELECT @@TRANCOUNT AS OpenTransactions;
```

```text
B2 (after a wait):
Msg 1205: Transaction (Process ID 72) was deadlocked on lock resources with
  another process and has been chosen as the deadlock victim. Rerun the
  transaction.

B3:
OpenTransactions
----------------
0
```

A holds the keyboard and wants the mouse. B holds the mouse and wants the keyboard. Neither can ever go on.

```mermaid
flowchart LR
    A[Session A] -->|holds| K[Keyboard row]
    B[Session B] -->|holds| M[Mouse row]
    A -.->|waits for| M
    B -.->|waits for| K
```

SQL Server looks for such circles, every [five seconds or more often](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide). It ends one transaction, the **victim**, rolls it back, and sends it error 1205. The victim is the one with the lower `DEADLOCK_PRIORITY`, and with equal priority the one that is cheaper to roll back.

### Read the deadlock report

SQL Server records every deadlock, with no setup, in a built-in recorder, the event session `system_health` (in Azure SQL Database you set up your own session). The report reaches its files with a delay of up to two minutes. This query lists the reports:

```sql
SELECT CAST(event_data AS xml) AS Report
FROM sys.fn_xe_file_target_read_file('system_health*.xel', NULL, NULL, NULL)
WHERE object_name = 'xml_deadlock_report';
```

In Management Studio, click a report to open it. Here are the important lines of the one for the deadlock above, shortened:

```xml
<victim-list>
  <victimProcess id="process27084e08868"/>
</victim-list>
<process id="process27084e08868" lockMode="U" logused="280"
         isolationlevel="read committed (2)">
  <inputbuf>UPDATE Products SET Stock = Stock + 1 WHERE ProductId = 1;</inputbuf>
</process>
<process id="process27065e8ac58" lockMode="U" logused="280"
         isolationlevel="read committed (2)">
  <inputbuf>UPDATE Products SET Stock = Stock + 1 WHERE ProductId = 2;</inputbuf>
</process>
<keylock objectname="InterviewShopTx.dbo.Products" indexname="PK_Products">
  <owner  id="process27065e8ac58" mode="X"/>
  <waiter id="process27084e08868" mode="U"/>
</keylock>
<keylock objectname="InterviewShopTx.dbo.Products" indexname="PK_Products">
  <owner  id="process27084e08868" mode="X"/>
  <waiter id="process27065e8ac58" mode="U"/>
</keylock>
```

Read three things. Each **process** shows the batch that it sent (`inputbuf`), the lock that it wanted (`lockMode`) and how much it had written (`logused`). The full report also names the running statement, in `executionStack`. Each **keylock** names the table and the **index**, who holds the lock (`owner`) and who waits (`waiter`). And the **victim list** says which one was cancelled. Here each session holds an `X` lock on one row of the primary key, and waits for a `U` lock on the row of the other one.

### The usual causes

- **Opposite order,** as above: one code path changes products first and then orders, another one does it the other way round.
- **Read, then write, with shared locks held.** Both sessions can read, but neither can write while the other still reads. This is a **conversion deadlock**: each holds a shared lock and wants to turn it into an exclusive one.

```sql
-- A1
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
BEGIN TRANSACTION;
SELECT Stock FROM Products WHERE ProductId = 1;

-- B1
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
BEGIN TRANSACTION;
SELECT Stock FROM Products WHERE ProductId = 1;

-- A2   <-- A waits
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 1;

-- B2   <-- B waits
UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 1;

-- A3
IF @@TRANCOUNT > 0 COMMIT;

-- B3
IF @@TRANCOUNT > 0 COMMIT;
```

```text
A1:
Stock
-----
10

B1:
Stock
-----
10

B2 (after a wait):
Msg 1205: Transaction (Process ID 72) was deadlocked on lock resources with
  another process and has been chosen as the deadlock victim. Rerun the
  transaction.
```

A read with `UPDLOCK` prevents it, because the second session then waits at its read.

- **A reader and a writer on two indexes.** A nonclustered index is a separate, sorted copy of some columns, with locks of its own. A `SELECT` holds a row of a nonclustered index and wants the row in the table, while an `UPDATE` holds the row in the table and wants the index. Row versioning removes it, and so does an index that covers the `SELECT`: one with all the columns that the query needs.
- **A missing index.** A statement that reads the whole table locks and examines many rows, and meets other sessions on rows that it doesn't even change.
- **Long transactions and high isolation levels,** which give other sessions more time and more locks to run into.

### What you must know about deadlocks

- **You can't remove them completely, so the program must retry.** Run the **whole** transaction again, after a short random pause, and only a few times. Retry only work that is safe to repeat.
- **Retrying isn't the fix when they are frequent.** Then change the code that causes them.
- **Take locks in the same order everywhere,** for example always by product number.
- **Keep transactions short,** and never wait for a user inside one.
- **Read with `UPDLOCK` when you are going to change the row,** so that the second session waits at its read instead of deadlocking at its write.
- **Add the index** that lets each statement find its rows directly.
- **Row versioning removes deadlocks between readers and writers,** not between two writers.
- **`SET DEADLOCK_PRIORITY LOW`** in an unimportant job makes it the victim.

**Questions to try:**

- [6.1 Since the last release, deadlock errors appear twenty times a day. What do you do?](#answer-6-1)
- [6.2 A colleague adds a retry around the call, and the errors are gone. Are you done?](#answer-6-2)
- [6.3 Two transactions consist of one `UPDATE` statement each. Can they deadlock?](#answer-6-3)

## 7. Transactions from .NET

In a .NET program, the questions are who starts the transaction, who ends it, and what happens when something in between fails. The programs below are complete: with the .NET 10 SDK, save one as a `.cs` file, run `setup.sql`, and start it with `dotnet run name.cs`. They connect to LocalDB, so change the server name in the connection string for another edition.

### Plain ADO.NET

A transaction belongs to a connection. Begin it with an isolation level, give it to each command, and commit:

```csharp
await using var transaction = (SqlTransaction)
    await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted);
await using var command = new SqlCommand(sql, connection, transaction);
await command.ExecuteNonQueryAsync();
await transaction.CommitAsync();            // without this line, dispose rolls back
```

Dapper takes the same object as its `transaction:` argument, and EF Core can join it with `Database.UseTransaction(transaction)`, if the context uses the same connection.

### SaveChanges is one transaction

Entity Framework Core saves all changes of one `SaveChanges` call [in one transaction](https://learn.microsoft.com/en-us/ef/core/saving/transactions). Two calls are two transactions, even on the same `DbContext`. To join them, start one with `Database.BeginTransaction()`.

### A concurrency token

A **concurrency token** is a property that EF Core puts into the `WHERE` clause of an update, to find out whether the row has changed since it was read. It is [EF Core's form](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) of chapter 5's version check. Mark a `rowversion` property with `[Timestamp]`, and each `UPDATE` gets `AND Version = @p` in its `WHERE` clause. If no row matches, `SaveChanges` throws. In a web application, the reading and the saving are two requests:

```csharp
#:package Microsoft.EntityFrameworkCore.SqlServer@10.0.*
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

// Request 1 shows an edit form. The version goes to the browser with the data.
byte[] seen;
using (var db = new Shop())
    seen = (await db.Products.SingleAsync(p => p.ProductId == 1)).Version;

// Meanwhile, somebody else saves a new price.
using (var db = new Shop())
{
    var product = await db.Products.SingleAsync(p => p.ProductId == 1);
    product.Price = 59;
    await db.SaveChangesAsync();
}

// Request 2 saves the form. It loads the row again, so EF must be told
// which version the user saw.
using (var db = new Shop())
{
    var product = await db.Products.SingleAsync(p => p.ProductId == 1);
    db.Entry(product).Property(p => p.Version).OriginalValue = seen;
    product.Price = 45;
    try
    {
        await db.SaveChangesAsync();
        Console.WriteLine("Saved.");
    }
    catch (DbUpdateConcurrencyException ex)
    {
        var now = await ex.Entries.Single().GetDatabaseValuesAsync();
        Console.WriteLine($"Not saved, the price is now {now!["Price"]}.");
    }
}
```

The classes stand at the end of the same file:

```csharp
class Product
{
    public int ProductId { get; set; }
    public decimal Price { get; set; }
    [Timestamp] public byte[] Version { get; set; } = [];
}

class Shop : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;" +
            "Database=InterviewShopTx;Integrated Security=true");
}
```

```text
Not saved, the price is now 59.00.
```

The line with `OriginalValue` is the important one. Without it, EF Core compares with the version that it has just loaded, and finds no conflict: in a test without that line, the program printed `Saved.`, and the price of 59 was lost. After a conflict, show the user the current values, or repeat the change on them.

### Retries and your own transaction

`EnableRetryOnFailure()` lets EF Core repeat a command after a temporary error, such as a short loss of the connection or a deadlock. It can't repeat half of a transaction that you started, so it refuses your transaction. You give it the whole block instead:

```csharp
#:package Microsoft.EntityFrameworkCore.SqlServer@10.0.*
#:property PublishAot=false
using Microsoft.EntityFrameworkCore;

using var db = new Shop();

// 1. A transaction of our own, while EF Core is allowed to retry.
try
{
    await using var tx = await db.Database.BeginTransactionAsync();
    await db.Products.SingleAsync(p => p.ProductId == 3);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message.Split('.')[0] + ".");
}

// 2. Give EF Core the whole transaction, so that it can run all of it again.
var strategy = db.Database.CreateExecutionStrategy();
await strategy.ExecuteAsync(async () =>
{
    db.ChangeTracker.Clear();                  // forget what a failed try has read
    await using var tx = await db.Database.BeginTransactionAsync();

    // Check and change in one statement: two requests can't sell the same lamp.
    var sold = await db.Products
        .Where(p => p.ProductId == 3 && p.Stock >= 1)
        .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - 1));
    if (sold == 0)
    {
        Console.WriteLine("Sold out.");
        return;                                // the rollback happens on dispose
    }

    await db.Database.ExecuteSqlAsync(
        $"INSERT Orders (Customer, ProductId, Quantity) VALUES ('Noor', 3, 1)");
    await tx.CommitAsync();
    Console.WriteLine("Sold the last lamp.");
});
```

The classes stand at the end of the same file:

```csharp
class Product
{
    public int ProductId { get; set; }
    public int Stock { get; set; }
}

class Shop : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;" +
            "Database=InterviewShopTx;Integrated Security=true",
            sql => sql.EnableRetryOnFailure());
}
```

```text
The configured execution strategy 'SqlServerRetryingExecutionStrategy' does not
  support user-initiated transactions.
Sold the last lamp.
```

The block must be safe to run again, and must load its data inside itself. Note the `Stock >= 1` in the update: a transaction alone wouldn't stop two requests from selling the last lamp (chapter 5). One case remains: the connection breaks during `COMMIT`, and the program doesn't know whether it happened. A unique value for each request, with a unique index on it, makes a second run harmless: its insert fails, so nothing of that run is saved.

### TransactionScope

`TransactionScope` makes every connection that is opened inside it take part in one transaction. Its defaults surprise many people:

```csharp
#:package Microsoft.Data.SqlClient@6.*
#:property PublishAot=false
using System.Transactions;
using Microsoft.Data.SqlClient;

await Show("Without TransactionScope");

using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
{
    await Show("Inside TransactionScope ");
    scope.Complete();
}

await Show("Afterwards, same pool   ");

static async Task Show(string where)
{
    await using var connection = new SqlConnection(
        @"Server=(localdb)\MSSQLLocalDB;" +
        "Database=InterviewShopTx;Integrated Security=true");
    await connection.OpenAsync();
    var command = new SqlCommand("""
        SELECT CONCAT('session ', @@SPID, ', ',
            CHOOSE(transaction_isolation_level, 'read uncommitted',
                   'read committed', 'repeatable read', 'serializable', 'snapshot'))
        FROM sys.dm_exec_sessions WHERE session_id = @@SPID
        """, connection);
    Console.WriteLine($"{where}: {await command.ExecuteScalarAsync()}");
}
```

```text
Without TransactionScope: session 63, read committed
Inside TransactionScope : session 63, serializable
Afterwards, same pool   : session 63, serializable
```

Inside the scope the level was [`serializable`](https://learn.microsoft.com/en-us/dotnet/framework/data/transactions/implementing-an-implicit-transaction-using-transaction-scope), with all its locks. And in this run it **stayed** serializable afterwards: the connection went back to the **pool**, where .NET keeps open connections to use again, and the next user got the same session with the same level. So set the level yourself:

```csharp
var options = new TransactionOptions
{
    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
};
using var scope = new TransactionScope(TransactionScopeOption.Required, options,
    TransactionScopeAsyncFlowOption.Enabled);
// ... database work with await ...
scope.Complete();
```

`TransactionScopeAsyncFlowOption.Enabled` is needed with `await`. Without `Complete()`, the scope rolls back.

### A time-out doesn't end the transaction

A program stops waiting after 30 seconds by default. What happens then to the transaction? This one gives up after one second:

```csharp
#:package Microsoft.Data.SqlClient@6.*
#:property PublishAot=false
using Microsoft.Data.SqlClient;

foreach (var xactAbort in new[] { "OFF", "ON" })
{
    await using var connection = new SqlConnection(
        @"Server=(localdb)\MSSQLLocalDB;" +
        "Database=InterviewShopTx;Integrated Security=true");
    await connection.OpenAsync();
    Run($"SET XACT_ABORT {xactAbort}; BEGIN TRANSACTION; " +
        "UPDATE Products SET Price = 39 WHERE ProductId = 3;");
    try
    {
        Run("WAITFOR DELAY '00:00:05';", seconds: 1);      // a slow statement
    }
    catch (SqlException ex) when (ex.Number == -2)         // the client gave up
    {
        Console.WriteLine($"XACT_ABORT {xactAbort}: timeout, open transactions: " +
            Run("SELECT @@TRANCOUNT;"));
    }
    Run("IF @@TRANCOUNT > 0 ROLLBACK;");

    object? Run(string sql, int seconds = 30) =>
        new SqlCommand(sql, connection) { CommandTimeout = seconds }
            .ExecuteScalar();
}
```

```text
XACT_ABORT OFF: timeout, open transactions: 1
XACT_ABORT ON: timeout, open transactions: 0
```

With `XACT_ABORT OFF`, the transaction is still open, and it keeps its locks. With `ON`, it was rolled back. Closing the connection may not help at once: it only goes back to the pool, and a transaction that a SQL batch started [can stay open](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/understand-resolve-blocking) until the pool reuses or removes it. So use `await using` on the transaction object, which knows only about a transaction that .NET started, and for a transaction that was started in SQL, `XACT_ABORT ON`, or a rollback in the error handler.

### Other systems inside a transaction

"Charge the card, then commit" holds locks for as long as the payment service takes, and a rollback can't take the money back. Do it in steps: commit the order as `New`, call the service outside any transaction, with a key that makes a repeated call harmless, and commit the result.

When a database change must also send a message, write the message into an **outbox** table in the same transaction. A separate worker reads the table and sends it. The worker can send a message twice, so the receiver must recognise repeats.

### What you must know about transactions in .NET

- **One `SaveChanges` is atomic; several aren't,** even with one shared `DbContext`.
- **A `DbContext` is used for one request,** because it remembers the objects that it has loaded, and two threads can't use it at once.
- **A concurrency token turns a lost update into an exception** that you have to handle.
- **With automatic retries, wrap your transaction in `CreateExecutionStrategy().ExecuteAsync`.**
- **`new TransactionScope()` means serializable,** and a second connection open at the same time, or a second database or server, can turn it into a distributed transaction, one over several of them, which needs extra setup.
- **Keep calls to other systems outside the transaction.**

**Questions to try:**

- [7.1 A request timed out an hour ago, and its rows are still locked. How can that happen?](#answer-7-1)
- [7.2 A method saves an order, calls a payment service and saves the result, all in one transaction. What do you say in the review?](#answer-7-2)
- [7.3 Two repositories use the same `DbContext`. Are their changes in one transaction?](#answer-7-3)
- [7.4 You find `using (new TransactionScope())` in a code review. What do you ask for?](#answer-7-4)

## 8. Answers

#### <a id="answer-1-1"></a>1.1 Log entries that may fail

First ask whether the notes have to be part of the order's transaction. If not, write them after the commit, in a transaction of their own. If they have to be inside, put a savepoint before them, and roll back to it when one fails:

```sql
SET XACT_ABORT OFF;
BEGIN TRANSACTION;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 1, 1);
SAVE TRANSACTION BeforeNotes;
BEGIN TRY
    INSERT ActivityLog (LogId, Note) VALUES (20001, 'order');
    INSERT ActivityLog (LogId, Note) VALUES (1, 'stock');  -- number 1 is taken
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 1 THROW;
    ROLLBACK TRANSACTION BeforeNotes;
END CATCH;
COMMIT;
SELECT (SELECT COUNT(*) FROM Orders WHERE Customer = N'Noor') AS NoorOrders,
       (SELECT COUNT(*) FROM ActivityLog WHERE LogId > 20000) AS NewNotes;
```

```text
NoorOrders  NewNotes
----------  --------
1           0
```

The second note failed, because number 1 exists already. The rollback removed the first note too, and the order was saved. A single failed statement is undone by itself; the savepoint is for work of several statements. **The trap:** `XACT_ABORT ON`. With it, the error dooms the whole transaction, `XACT_STATE()` is `-1`, and there is nothing left to save.

#### <a id="answer-1-2"></a>1.2 What is left after a rollback

Only the changes that don't belong to the database's tables survive: the table variable and the used identity number.

```sql
BEGIN TRANSACTION;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Noor', 1, 1);
CREATE TABLE Note (Text varchar(20));
DECLARE @done table (Id int);
INSERT @done VALUES (1);
ROLLBACK;
SELECT OBJECT_ID('Note') AS NoteTable, (SELECT COUNT(*) FROM @done) AS InVariable;
INSERT Orders (Customer, ProductId, Quantity) VALUES (N'Omar', 1, 1);
SELECT OrderId, Customer FROM Orders WHERE OrderId >= 4;
```

```text
NoteTable  InVariable
---------  ----------
NULL       1

OrderId  Customer
-------  --------
4        Sam
6        Omar
```

The order and the table are gone. The table variable still has its row, because variables don't take part in the rollback, so it can carry an error message past a `ROLLBACK`. And the next order got number 6: number 5 was used up. Never count on `IDENTITY` values without gaps.

#### <a id="answer-2-1"></a>2.1 Time-outs and an idle processor

Requests that wait don't use the processor, so look for blocking:

1. Query `sys.dm_exec_requests` for rows with a `blocking_session_id`, and follow the chain to the session that waits for nobody.
2. Look at that session: is it running a statement, or sleeping with an open transaction? Read its last statement, and note its program and host.
3. To restore service, `KILL` the head blocker, after you know what its rollback will undo.
4. Then fix the cause: a shorter transaction, `XACT_ABORT ON`, a missing index, a smaller batch.

To see it the next time, keep the evidence: set the server option `blocked process threshold`, so that an Extended Events session can record who blocked whom. **The trap:** restarting the server or raising the time-out. The first destroys the evidence, and the second makes the queue longer.

#### <a id="answer-2-2"></a>2.2 Two different orders block each other

Say the other transaction changed order 2, and our `UPDATE` looks for Sam's order by the customer's name. Without an index, it has to read every order, and to ask for a lock on each one. It meets the locked row of order 2 and waits, although it would never change it. With an index on the searched column, it goes straight to its own row:

```sql
-- A1
BEGIN TRANSACTION;
UPDATE Orders SET Status = 'Paid' WHERE OrderId = 2;

-- B1: changes another order, which it finds by the customer
SET LOCK_TIMEOUT 1000;
UPDATE Orders SET Quantity = 2 WHERE Customer = N'Sam';

-- A2
ROLLBACK;

-- A3: the same again, with an index on the column that B searches
CREATE INDEX IX_Orders_Customer ON Orders (Customer);
BEGIN TRANSACTION;
UPDATE Orders SET Status = 'Paid' WHERE OrderId = 2;

-- B2
UPDATE Orders SET Quantity = 2 WHERE Customer = N'Sam';
SELECT @@ROWCOUNT AS RowsChanged;

-- A4
ROLLBACK;
```

```text
B1:
Msg 1222: Lock request time out period exceeded.

The statement has been terminated.

B2:
RowsChanged
-----------
1
```

The first `UPDATE` of B waits and gives up after a second. With the index, it is done at once.

#### <a id="answer-2-3"></a>2.3 A large nightly change

- **Change the rows in batches** of a few thousand, each in its own transaction, so that locks are released and escalation is less likely.
- **Make each batch find its rows with an index.**
- **Make the job safe to start again,** because a failure now leaves some batches done: change only rows that aren't changed yet.
- **Ask whether it must change them at all.** Removing a whole partition, a separately stored part of a table, or loading into a new table and swapping it, can avoid most of the work.

**The trap:** adding `NOLOCK` (chapter 3) to the users' queries. It doesn't help writers, and shows the users half-changed data.

#### <a id="answer-3-1"></a>3.1 NOLOCK everywhere

I would say no, and ask what blocks the reports. `NOLOCK` returns data that may be rolled back, can return rows twice or miss them, and still waits for changes of the table's structure. If reports wait for writers, shorten the writing transactions and add the missing index. Row versioning (chapter 4) lets readers not wait at all: switch on read committed snapshot and test it. `NOLOCK` is acceptable where a rough number is enough, and everyone who reads it knows that.

#### <a id="answer-3-2"></a>3.2 The total and the details don't match

At `READ COMMITTED`, another transaction can commit between the two queries. A transaction around them doesn't help at this level, and `REPEATABLE READ` still lets new rows appear. The fixes:

- **`SERIALIZABLE`:** correct, but writers wait while the report runs.
- **`SNAPSHOT`** (chapter 4): both queries see the same moment, and nobody waits. It is usually the best choice for a report.
- **One query** that returns the details and the total together, for example with `SUM(...) OVER ()`, under `SNAPSHOT` or read committed snapshot.

**The trap:** read committed snapshot alone. It gives a consistent picture per statement, not for two statements.

#### <a id="answer-3-3"></a>3.3 Which inserts wait

Those that need a place in the locked part of the index. It reaches to the neighbouring values that exist, on both sides:

```sql
-- A1
CREATE INDEX IX_Orders_Status ON Orders (Status);

-- B1: reads only the new orders
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
SELECT COUNT(*) AS NewOrders FROM Orders WHERE Status = 'New';

-- A2: sorts after every status in the index
SET LOCK_TIMEOUT 1000;
INSERT Orders (Customer, ProductId, Quantity, Status)
VALUES (N'Noor', 2, 1, 'Shipped');
SELECT @@ROWCOUNT AS Inserted;

-- A3: another status, between New and Paid
INSERT Orders (Customer, ProductId, Quantity, Status)
VALUES (N'Noor', 2, 1, 'Packing');

-- B2
COMMIT;
```

```text
B1:
NewOrders
---------
3

A2:
Inserted
--------
1

A3:
Msg 1222: Lock request time out period exceeded.

The statement has been terminated.
```

The index held the statuses `New` and `Paid`. `Shipped` sorts after both, and was inserted at once. `Packing` sorts between `New` and `Paid`, so it waited, although B never searched for it. `Cancelled`, which sorts before `New`, would wait too. Without the index, every insert would wait.

#### <a id="answer-4-1"></a>4.1 RCSI or snapshot

RCSI first. It gives each **statement** the last committed data, changes how every ordinary query reads without changing the queries, and has no update conflicts. I would switch it on after testing the code that relied on waiting (answer 4.3). Snapshot isolation gives a whole **transaction** one picture and must be asked for, and an update of a row that has changed since then fails. I would add it where several queries must agree, such as in reports.

#### <a id="answer-4-2"></a>4.2 Goods shipped twice after the switch

Code like "read the status, and ship if it isn't shipped yet" used to wait while another transaction was changing the status. Now it reads the last committed value, the old one, and ships too. The race existed before, and the waiting hid much of it. Make the check and the change one statement, `UPDATE ... SET Status = 'Shipped' WHERE OrderId = @id AND Status = 'Paid'`, and ship only if it changed a row. Or read with `UPDLOCK` inside a transaction.

#### <a id="answer-4-3"></a>4.3 Switching RCSI on in a database that is in use

- **Find the code that relied on waiting:** a read followed by a change that depends on it, a check before an insert, rules in triggers, and queues. Give each one an `UPDLOCK` or a condition in the change (chapter 5 shows both). A check before an insert needs a unique index, or `UPDLOCK, HOLDLOCK`.
- **Test under load** with the option on, and check totals, not only errors.
- **Measure before and after:** waits for shared locks, response times, and the size of the version store.
- **Switch in a quiet moment,** because the command needs the database to itself, and have the command to switch it off ready.

#### <a id="answer-4-4"></a>4.4 A growing tempdb

Look for old transactions: one forgotten open transaction keeps every version that was made after it started. `sys.dm_tran_active_snapshot_database_transactions` lists the transactions that may need versions, with how long they have run. Also check for long reports, and whether something else fills `tempdb`, such as large sorts or temporary tables. With accelerated database recovery the versions are in the database itself, so look there.

#### <a id="answer-5-1"></a>5.1 Move stock safely

Both changes go into one transaction, the condition goes into the `UPDATE`, and no changed row means stop:

```sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 3 WHERE ProductId = 3 AND Stock >= 3;
IF @@ROWCOUNT = 0
BEGIN
    ROLLBACK;
    THROW 50001, 'Not enough stock.', 1;
END;
UPDATE Products SET Stock = Stock + 3 WHERE ProductId = 1;
COMMIT;
GO
SELECT ProductId, Stock FROM Products WHERE ProductId IN (1, 3);
```

```text
Msg 50001: Not enough stock.

ProductId  Stock
---------  -----
1          10
3          1
```

The lamp had only 1 piece, so nothing moved, and both stocks are unchanged. Two transfers in opposite directions can deadlock (chapter 6): a real procedure would update the products in the order of their numbers, or retry. **The trap:** reading the stock first and then updating, which is the lost update again.

#### <a id="answer-5-2"></a>5.2 Update or insert

Update first with `UPDLOCK, HOLDLOCK`, and insert if no row was changed. The hints lock the row, or the gap where it would be, until the commit:

```sql
-- A1: adds 5 of product 4, which doesn't exist yet
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE Products WITH (UPDLOCK, HOLDLOCK) SET Stock = Stock + 5 WHERE ProductId = 4;
IF @@ROWCOUNT = 0
    INSERT Products (ProductId, Name, Price, Stock) VALUES (4, N'Cable', 9, 5);

-- B1: does the same at the same time   <-- B waits
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE Products WITH (UPDLOCK, HOLDLOCK) SET Stock = Stock + 5 WHERE ProductId = 4;
IF @@ROWCOUNT = 0
    INSERT Products (ProductId, Name, Price, Stock) VALUES (4, N'Cable', 9, 5);
COMMIT;

-- A2
COMMIT;

-- A3
SELECT ProductId, Name, Stock FROM Products WHERE ProductId = 4;
```

```text
A3:
ProductId  Name   Stock
---------  -----  -----
4          Cable  10
```

B waited, then found the row that A had inserted, and added its 5. **The trap:** `IF EXISTS ... ELSE INSERT` without the hints, which fails under load with a duplicate key. `MERGE` needs the same hint: by itself it isn't safe against this.

#### <a id="answer-5-3"></a>5.3 A form that is open for five minutes

No. The locks would block others for as long as the user thinks, or goes for lunch. Send the `rowversion` to the form with the data, and save with `WHERE ProductId = @id AND Version = @version`. If no row is changed, show the user the current values. If two people must never edit at once, store who is editing and until when in a column of the row, a **lease**. It ends when its time has passed, because whoever asks for it checks the time.

#### <a id="answer-5-4"></a>5.4 Jobs that survive a crash

For short work, take the job with `UPDLOCK, READPAST`, do the work and commit. A crash rolls back, and another worker takes it. For long work, commit at once that the job is taken, with the worker's name and a time until which it owns it. A job whose time has passed goes back to the queue. That means a job can run twice, when a slow worker isn't dead after all. So "only once" has to come from the work itself: a unique key for each job, stored with its result.

#### <a id="answer-6-1"></a>6.1 Deadlocks after a release

1. Get the reports from `system_health`, and group them: usually it is one or two pairs of statements.
2. For each pair, find which locks each side held and wanted, and on which indexes.
3. Compare with the release: a new statement, another order of changes, a longer transaction, a higher isolation level, a query that now scans.
4. Fix it: the same order, an index, `UPDLOCK` at the read, a shorter transaction.
5. Keep the retry as a safety net, and watch the count.

#### <a id="answer-6-2"></a>6.2 The retry hides the errors

No. Each deadlock still costs up to a few seconds of waiting and a rolled-back transaction, and under more load they come more often. Check that the retry runs the whole transaction, not one statement, and that the work is safe to repeat, so that nothing is sent or charged twice. Log every retry, and remove the cause.

#### <a id="answer-6-3"></a>6.3 Two single statements

Yes. A statement takes its locks one by one. Two statements that change several rows can reach them in different orders, for example through different indexes, and meet in the middle. Give both the same path to the rows, change fewer rows at once, and retry.

#### <a id="answer-7-1"></a>7.1 Rows locked after a time-out

The time-out is the program's. It cancels the running statement, and SQL Server doesn't roll back the transaction for that unless `XACT_ABORT` is on. The connection keeps the transaction, or goes back to the pool with it. Look for a sleeping session with an open transaction (answer 2.1). Then fix the program: dispose the transaction object, and for a transaction that was started in SQL, use `XACT_ABORT ON`, or a rollback in the error handler.

#### <a id="answer-7-2"></a>7.2 A payment call inside a transaction

The rows stay locked while the service answers, or doesn't. If the call succeeds and the commit fails, the customer has paid for an order that doesn't exist. And a retry may charge twice. Commit the order first, as "waiting for payment". Call the service outside, with a key that the service uses to recognise a repeat. Commit the result, and have a job that checks orders that stay in the waiting status.

#### <a id="answer-7-3"></a>7.3 One DbContext, one transaction?

Not by itself. Each `SaveChanges` is its own transaction. If both repositories only change tracked objects and `SaveChanges` is called once, at the end, then the changes are saved together. If each repository saves for itself, there are two transactions, unless the caller starts one around them.

#### <a id="answer-7-4"></a>7.4 A bare TransactionScope

- The **isolation level:** set `ReadCommitted`, unless serializable is really wanted.
- **`TransactionScopeAsyncFlowOption.Enabled`,** if there is an `await` inside.
- **What is inside:** more than one connection, a second database, or a call to another system.
- **`Complete()`** at the end, and a time-out that fits the work.

## 9. More questions, in short

**Which lock modes are there besides S, U and X?** Intent locks (`IS`, `IX`, `SIX`), schema locks (`Sch-S`, `Sch-M`), bulk update (`BU`) for bulk loads, and key-range locks under `SERIALIZABLE`.

**Can locks be de-escalated?** No. An exclusive table lock stays until the transaction ends.

**Which lock hints should I know?** `NOLOCK` reads without shared locks, `UPDLOCK` takes update locks, `HOLDLOCK` means serializable, `READPAST` skips locked rows, and `ROWLOCK` asks for row locks but doesn't prevent escalation.

**What is starvation?** A request that never gets its turn, because new ones keep getting in first. It differs from a deadlock, because the others do finish.

**How do I see who holds which lock?** `sys.dm_tran_locks`, joined to `sys.dm_exec_sessions`.

**Can deadlocks involve something other than rows?** Yes: pages, tables, application locks, worker threads, memory, and the threads of one parallel query.

**What do trace flags 1204 and 1222 do?** They write deadlock details to the error log. Today the `system_health` session already records them.

**What is a distributed deadlock?** A circle that goes partly through the application, such as a program that waits on one connection while its other connection is blocked. SQL Server sees only its part, so it can't detect it.

**What are the problems of long transactions?** Long blocking, a transaction log that can't be reused, a growing version store, and a long rollback when it fails.

**The transaction log is full. What do you do?** `log_reuse_wait_desc` in `sys.databases` says what holds it. With `LOG_BACKUP`, back up the log. With `ACTIVE_TRANSACTION`, find the oldest open transaction, for example with `DBCC OPENTRAN`, and decide whether to let it finish or to end it. Ending it rolls it back, which needs time too.

**When is `SERIALIZABLE` the right level?** When a decision depends on rows that must not change or appear until the commit, and no constraint or single statement can express the rule. Keep the transaction small, index what it reads, and be ready to retry deadlocks.

**Which rules would you set for a team?** `XACT_ABORT ON` in procedures that change data. Short transactions, with no calls to other systems inside. One order for changing tables. Unique constraints for "only once". A retry for deadlocks and update conflicts. A test with two sessions for every rule that two users can break.

**Which lock is the least and the most restrictive?** Schema stability (`Sch-S`) lets almost everything else happen. Schema modification (`Sch-M`) lets nothing else use the table.

**What is a distributed transaction?** One transaction over several databases or servers, coordinated so that all commit or none. It is slow and fragile. Between services, people use an outbox, messages that are safe to repeat, and steps that can be compensated.

**What is idempotent?** Running it twice has the same result as running it once. Retries and messages need it: store a unique request key, with a unique index.

## 10. Everything to remember

**Transactions**

- ACID: atomic, consistent, isolated, durable.
- A transaction is all or nothing; without `BEGIN TRANSACTION` each statement commits by itself.
- By default many errors cancel only one statement, so use `XACT_ABORT ON` with `TRY ... CATCH` and `THROW`.
- There are no real nested transactions: only the outermost `COMMIT` saves, and `ROLLBACK` without a savepoint name ends all.
- Whoever starts a transaction ends it: a procedure that may be called inside one checks `@@TRANCOUNT`.
- A rollback doesn't give back identity numbers and doesn't change variables.
- Durability comes from the transaction log, written before `COMMIT` returns, unless delayed durability is on.

**Locks and blocking**

- Exclusive locks last to the end of the transaction, except with optimized locking; at the default level, shared locks end once the row is read.
- Shared locks fit with each other and with one update lock; an exclusive lock on a row fits with no other lock on it.
- An update lock lets only one session prepare to change a row, which prevents a common deadlock.
- Find the head blocker, which blocks others and waits for nobody; it is often a sleeping session with an open transaction.
- From about 5,000 locks of one statement on one table, SQL Server usually tries to lock the whole table.
- Short transactions, good indexes and small batches are the cure for blocking.

**Isolation levels and row versioning**

- A dirty read sees uncommitted data, a non-repeatable read sees a row change, and a phantom is a new row.
- `READ COMMITTED` is the default and prevents only dirty reads.
- `REPEATABLE READ` also keeps read rows unchanged; `SERIALIZABLE` also blocks new rows in the range.
- `NOLOCK` can return data that never existed, and rows twice or not at all.
- RCSI gives each statement the last committed data; `SNAPSHOT` gives a whole transaction one picture.
- Snapshot isolation can fail with update conflicts, and doesn't prevent write skew: two changes to different rows that together break a rule.
- Old versions cost space, and a long transaction keeps them alive.

**Two users, one row**

- Read, then write, is a race, also inside a `READ COMMITTED` transaction.
- Pessimistic concurrency locks first; optimistic concurrency checks the version at the end.
- Prefer one `UPDATE` with a condition; use `UPDLOCK` for short decisions, and `rowversion` across long pauses.
- A unique constraint or index is the safest "only once" rule.
- Inside a transaction, `UPDLOCK, HOLDLOCK` makes "update or insert" safe, and `UPDLOCK, READPAST` builds a queue.

**Deadlocks**

- A deadlock is a circle of waits; SQL Server cancels one transaction with error 1205.
- Retry the whole transaction after a short pause, and then remove the cause.
- Lock rows and tables in the same order everywhere, keep transactions short, and add the missing index.

**From .NET**

- One `SaveChanges` is one transaction; a `rowversion` token turns a lost update into an exception.
- With automatic retries, a transaction of your own goes inside the execution strategy.
- `TransactionScope` means serializable unless you say otherwise.
- A program's time-out leaves the transaction open unless `XACT_ABORT` is on.
- Never wait for another system inside a transaction.

## Sources

### Where the questions come from

The questions were collected on 27 December 2026 from the pages below. The number is how many lines about transactions and locking could be read on each page. Several pages copy the same older list, and the largest one also covers other databases and frameworks, so the numbers show what is asked often, and not how likely a question is. No report of a real interview about this subject was found.

| Page | Questions read |
| --- | --- |
| [meetassist.io](https://meetassist.io/interview-questions/sql/transactions) | 100 |
| [udayarumilli.com](http://udayarumilli.com/sql-server-concurrency-control-interview-questions/) | 31 |
| [blog.sqlauthority.com](https://blog.sqlauthority.com/?p=200598) | 20 |
| [btechgeeks.com](https://btechgeeks.com/sql-server-interview-questions-on-transaction-and-locks/) | 20 |
| [learn.microsoft.com](https://learn.microsoft.com/en-us/archive/blogs/chadboyd/so-you-think-you-know-sql-concurrency-and-locking) | 19 |
| [bool.dev](https://bool.dev/blog/detail/part-7-sql-database-dotnet-interview-questions) | 15 |
| [techinterviewprep.netlify.app](https://techinterviewprep.netlify.app/sql-transactions-interview-questions/) | 15 |
| [dbrnd.com](https://www.dbrnd.com/2016/06/sql-server-database-lock-deadlock-block-and-isolation-interview-questions-and-answers-locking-hints-escalation-spinlock-day-3/) | 13 |
| [sqldbaiq.blogspot.com](https://sqldbaiq.blogspot.com/p/locks-iq.html) | 11 |
| [raw.githubusercontent.com](https://raw.githubusercontent.com/learning-zone/sql-interview-questions/master/README.md) | 7 |
| [adaface.com](https://www.adaface.com/blog/sql-server-interview-questions/) | 6 |
| [intellipaat.com](https://intellipaat.com/blog/interview-question/sql-server-interview-questions/) | 6 |
| [sqlshack.com](https://www.sqlshack.com/sql-interview-questions-for-the-second-round/) | 5 |
| [edureka.co](https://www.edureka.co/blog/interview-questions/sql-server-interview-questions/) | 5 |
| [codewithmukesh.com](https://codewithmukesh.com/blog/senior-dotnet-developer-interview-questions/) | 4 |
| [tpointtech.com](https://www.tpointtech.com/sql-server-interview-questions) | 4 |
| [sqlservercentral.com](https://www.sqlservercentral.com/articles/explicit-transactions) | 3 |
| [mindstick.com](https://www.mindstick.com/forum/163438/what-are-the-transaction-isolation-levels-in-sql-server) | 3 |
| [codingshuttle.com](https://www.codingshuttle.com/low-level-system-design-lld-handbook/optimistic-vs-pessimistic-locking) | 3 |
| [algomaster.io](https://algomaster.io/learn/concurrency-interview/optimistic-vs-pessimistic-locking) | 2 |
| [interviewstack.io](https://interviewstack.io/software_engineer/categories/question-bank/transactions-concurrency-control-and-isolation-levels) | 2 |
| [geeksforgeeks.org](https://www.geeksforgeeks.org/sql/sql-server-interview-questions/) | 2 |
| [blog.elmah.io](https://blog.elmah.io/3-essential-techniques-for-managing-transactions-in-ef-core/) | 2 |
| [geeksforgeeks.org, another page](https://www.geeksforgeeks.org/dbms/concurrency-control-in-dbms/) | 1 |
| [sanjeevtechblogs.blogspot.com](https://sanjeevtechblogs.blogspot.com/2011/11/interview-faq-part-2.html) | 1 |

Lists rarely contain what staff engineers and leads are asked. So Claude added questions of its own, as a hiring architect would ask them: a sold-twice incident, finding blocking and deadlocks under pressure, switching on read committed snapshot in a database that is in use, a queue with several workers, a form that stays open, a payment call inside a transaction, a full transaction log, and how to prove that a concurrency fix works.

### Technical facts

- [Transaction locking and row versioning guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide)
- [Deadlocks guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide)
- [SET TRANSACTION ISOLATION LEVEL](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-transaction-isolation-level-transact-sql) and [table hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table)
- [SET XACT_ABORT](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-xact-abort-transact-sql) and [TRY...CATCH](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/try-catch-transact-sql)
- [Understand and resolve blocking](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/understand-resolve-blocking) and [lock escalation](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/resolve-blocking-problems-caused-lock-escalation)
- [Optimized locking](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optimized-locking)
- [Control transaction durability](https://learn.microsoft.com/en-us/sql/relational-databases/logs/control-transaction-durability)
- [sp_getapplock](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql)
- EF Core: [concurrency conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency), [transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions), [connection resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
- [Implicit transactions with TransactionScope](https://learn.microsoft.com/en-us/dotnet/framework/data/transactions/implementing-an-implicit-transaction-using-transaction-scope)

### How the examples were run

All SQL ran on SQL Server 2025 (17.0.4025.3), Express edition, as LocalDB on Windows. A small program played the sessions step by step on separate connections, marked a step as waiting when it didn't finish within 1.5 seconds, and copied the results into the book. The .NET programs ran with the .NET 10 SDK, Entity Framework Core 10.0.16 and Microsoft.Data.SqlClient 6.1.8. Optimized locking wasn't run, because the Express edition can't switch on accelerated database recovery. Nothing was run on Azure SQL Database.

Left out on purpose: the details of distributed transactions and sagas, which belong to system design, memory-optimized tables, lock partitioning, the size of lock structures, and how other databases lock.

Claude, an AI assistant, helped to research and write this book.
