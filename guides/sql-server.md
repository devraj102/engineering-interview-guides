# SQL Server

*Query, performance and concurrency guide for senior .NET engineers*

Last updated: 23 December 2026

Use this guide in three passes. Read sections 1 to 10 for understanding, answer section 12 out loud without looking, then use only the cheat sheet on the last day. Examples use T-SQL, and version differences are marked where they matter.

## Cheat sheet

| Topic | Remember |
| --- | --- |
| Logical order | FROM, WHERE, GROUP BY, HAVING, SELECT, ORDER BY |
| NULL | Not equal to anything. One NULL breaks `NOT IN`. |
| Existence check | `EXISTS`, not `COUNT(*) > 0` |
| Outer join | A WHERE filter on the right table makes it an inner join |
| Ranking | ROW_NUMBER unique, RANK gaps, DENSE_RANK no gaps |
| Running total | Write `ROWS UNBOUNDED PRECEDING`. The default is RANGE. |
| Clustered key | Narrow, unique, stable, increasing |
| Index column order | Equality columns first, then one range column |
| Covering index | INCLUDE the selected columns to remove key lookups |
| SARGable | Leave the column alone: no function, no type mismatch |
| Slow query | Plan, estimated vs actual rows, reads, then fix |
| Bad estimates | Stale statistics, table variables, local variables |
| Parameter sniffing | A plan built for one value is reused for another |
| Joins | Nested loops small, hash large, merge sorted |
| Blocking | Waiting. It ends when the other transaction ends. |
| Deadlock | A cycle. One victim gets error 1205, so retry it. |
| Lock escalation | Around 5,000 locks. Change rows in batches. |
| Transactions | `XACT_ABORT ON`, TRY/CATCH, short, retry the whole unit |
| Upsert | Two steps race. Lock the key or rely on a unique index. |
| Temp storage | `#temp` for larger sets, `@table` for small ones |
| Dynamic SQL | `sp_executesql` with parameters, never pasted values |
| Every answer | How it works, what it costs, my default, my example |

<!-- toc -->

- [Cheat sheet](#cheat-sheet)
- [Topic map](#topic-map)
- [1. How SQL Server runs a query](#1-how-sql-server-runs-a-query)
  - [Logical order](#logical-order)
- [2. Writing correct queries](#2-writing-correct-queries)
  - [NULL](#null)
  - [Joins](#joins)
  - [Small choices that matter](#small-choices-that-matter)
- [3. Window functions and query patterns](#3-window-functions-and-query-patterns)
  - [Ranking](#ranking)
  - [Latest row per group](#latest-row-per-group)
  - [Nth highest value](#nth-highest-value)
  - [Remove duplicates and keep one](#remove-duplicates-and-keep-one)
  - [Running total and previous row](#running-total-and-previous-row)
  - [Gaps and islands](#gaps-and-islands)
- [4. Table design](#4-table-design)
  - [Normalization](#normalization)
  - [Choosing types](#choosing-types)
  - [Keys and constraints](#keys-and-constraints)
- [5. Indexes](#5-indexes)
  - [Clustered and nonclustered](#clustered-and-nonclustered)
  - [Key lookups and covering indexes](#key-lookups-and-covering-indexes)
  - [Column order](#column-order)
  - [SARGable filters](#sargable-filters)
  - [Special indexes](#special-indexes)
  - [Looking after indexes](#looking-after-indexes)
- [6. Reading execution plans](#6-reading-execution-plans)
  - [What to check first](#what-to-check-first)
  - [How joins run](#how-joins-run)
  - [Memory grants](#memory-grants)
  - [Spools](#spools)
- [7. Statistics and parameter sniffing](#7-statistics-and-parameter-sniffing)
  - [Statistics](#statistics)
  - [Parameter sniffing](#parameter-sniffing)
  - [Optional search filters](#optional-search-filters)
- [8. Transactions, locking and deadlocks](#8-transactions-locking-and-deadlocks)
  - [Locks](#locks)
  - [Isolation in practice](#isolation-in-practice)
  - [Blocking and deadlocks](#blocking-and-deadlocks)
  - [Race conditions](#race-conditions)
- [9. Procedures, errors and temporary data](#9-procedures-errors-and-temporary-data)
  - [Error handling](#error-handling)
  - [Temporary data](#temporary-data)
  - [Functions and dynamic SQL](#functions-and-dynamic-sql)
- [10. Production and troubleshooting](#10-production-and-troubleshooting)
  - [The database is slow right now](#the-database-is-slow-right-now)
  - [Query Store](#query-store)
  - [Changing many rows](#changing-many-rows)
  - [Availability and recovery](#availability-and-recovery)
  - [Security](#security)
- [11. What a senior interviewer listens for](#11-what-a-senior-interviewer-listens-for)
  - [How the answer grows with the role](#how-the-answer-grows-with-the-role)
  - [Your own examples](#your-own-examples)
- [12. Test yourself](#12-test-yourself)
  - [Mock interview scenarios](#mock-interview-scenarios)
- [Sources](#sources)

<!-- /toc -->

## Topic map

If time is short, study the P1 rows first. Depth and priority are separate: SQL injection needs only a short explanation, but you must know it.

- **Depth:** L1 = reference, L2 = working understanding, L3 = internals and failure modes.
- **Priority:** P1 = critical, P2 = important, P3 = supporting. These are judgments based on published question sets and everyday engineering work, not measured frequencies.

| Topic | Section | Depth | Priority |
| --- | --- | --- | --- |
| Plan cache and optimizer | 1 | L3 | P1 |
| NULLs, joins and existence checks | 2 | L2 | P1 |
| Window functions | 3 | L2 | P1 |
| Clustered and nonclustered indexes | 5 | L3 | P1 |
| Covering indexes and column order | 5 | L3 | P1 |
| SARGable filters | 5 | L2 | P1 |
| Reading execution plans | 6 | L3 | P1 |
| Statistics and row estimates | 7 | L3 | P1 |
| Parameter sniffing | 7 | L3 | P1 |
| Locking and blocking | 8 | L3 | P1 |
| Deadlocks | 8 | L3 | P1 |
| Error handling in transactions | 9 | L2 | P1 |
| SQL injection in dynamic SQL | 9 | L1 | P1 |
| Data types, keys and constraints | 4 | L2 | P2 |
| Normalization | 4 | L2 | P2 |
| Temp tables, table variables and CTEs | 9 | L2 | P2 |
| Upserts and race conditions | 8 | L2 | P2 |
| Query Store and wait statistics | 10 | L2 | P2 |
| Large deletes and imports | 10 | L2 | P2 |
| Availability and recovery | 10 | L1 | P2 |
| Columnstore and partitioning | 5 | L1 | P2 |
| Spools and Halloween protection | 6 | L1 | P3 |

## 1. How SQL Server runs a query

**Depth L3 · Priority P1**

You say what you want, and the optimizer decides how to get it. Most performance work is about giving it better information or a better access path.

![SQL Server reuses a cached plan, or asks the optimizer for one](images/sql-query-life.svg)

*A query reuses a cached plan when it can. Otherwise SQL Server compiles a new one.*

- **Plan reuse.** SQL Server matches the exact text of a statement. If the values are pasted into the text, every value needs a new plan. Parameters keep the text the same, so one plan serves all of them.
- **Cost-based choice.** The optimizer estimates how many rows each step returns, then picks a plan with a low estimated cost. It looks for a good plan quickly, not for the perfect one.
- **Memory first.** Data is read in 8 KB pages. A page already in memory is a logical read only. A page that must come from disk is far slower.
- **Recompiling.** A plan is rebuilt after a schema change, an index change or a statistics update.

### Logical order

SQL is written in one order and understood in another:

1. `FROM` and `JOIN`
2. `WHERE`
3. `GROUP BY`
4. `HAVING`
5. `SELECT`, including window functions
6. `DISTINCT`
7. `ORDER BY`
8. `TOP` or `OFFSET ... FETCH`

This explains common errors. You can't use a column alias in `WHERE`, because `SELECT` hasn't happened yet. You can use it in `ORDER BY`. You also can't filter on `ROW_NUMBER()` in the same query, so you wrap it in a CTE.

This is the order of meaning, not of execution. The optimizer may run the steps differently if the result is the same.

**Say this:** "The optimizer works from estimates, so when a plan is bad I ask what it believed about the data, and why that was wrong."

## 2. Writing correct queries

**Depth L2 · Priority P1**

A wrong result is worse than a slow one. Most wrong results come from NULLs, join filters and unexpected duplicates.

### NULL

NULL means unknown, so comparing anything with it gives unknown, and `WHERE` keeps only rows that are true. Use `IS NULL`, not `= NULL`.

The classic trap is `NOT IN`:

```sql
-- Returns no rows at all if any order has a NULL CustomerId
SELECT c.Name
FROM Customers AS c
WHERE c.CustomerId NOT IN (SELECT o.CustomerId FROM Orders AS o);

-- Correct with or without NULLs
SELECT c.Name
FROM Customers AS c
WHERE NOT EXISTS (SELECT 1 FROM Orders AS o WHERE o.CustomerId = c.CustomerId);
```

Aggregates also skip NULLs. `COUNT(*)` counts rows, while `COUNT(ShippedAt)` counts only rows where it has a value.

### Joins

| Join | Returns |
| --- | --- |
| INNER | Rows that match on both sides |
| LEFT | All left rows, with NULLs where nothing matches |
| FULL | All rows from both sides |
| CROSS | Every combination |
| CROSS APPLY | Runs the right side once for each left row |

**The most common join bug** is filtering the right table of a left join in `WHERE`:

```sql
-- Becomes an inner join: customers with no 2026 orders disappear
SELECT c.Name, o.OrderId
FROM Customers AS c
LEFT JOIN Orders AS o ON o.CustomerId = c.CustomerId
WHERE o.OrderDate >= '20260101';

-- Keeps every customer
SELECT c.Name, o.OrderId
FROM Customers AS c
LEFT JOIN Orders AS o
    ON o.CustomerId = c.CustomerId AND o.OrderDate >= '20260101';
```

**The second most common** is joining two child tables to one parent, then summing. Each child multiplies the other's rows, so totals are too high. Aggregate each child first, then join. Adding `DISTINCT` hides the problem and can still give a wrong total.

### Small choices that matter

- **`EXISTS` or `COUNT(*)`?** `EXISTS` can stop at the first match.
- **`UNION` or `UNION ALL`?** `UNION` removes duplicates, which costs extra work. Use `UNION ALL` when duplicates can't occur or don't matter.
- **`WHERE` or `HAVING`?** `WHERE` filters rows before grouping. `HAVING` filters groups after it.
- **`TOP` without `ORDER BY`** returns any rows it likes. There is no default order, even with a clustered index.
- **Date ranges:** use `>= start AND < next day`. `BETWEEN` includes both ends and misses or doubles times at midnight.

**Say this:** "I use NOT EXISTS instead of NOT IN, because one NULL in the subquery makes NOT IN return nothing."

## 3. Window functions and query patterns

**Depth L2 · Priority P1**

A window function calculates across related rows without collapsing them. `GROUP BY` gives one row per group. A window function keeps every row.

### Ranking

For salaries 90, 90, 80 and 70 in one department:

| Function | Result | Use it for |
| --- | --- | --- |
| `ROW_NUMBER()` | 1, 2, 3, 4 | Exactly one row per group, removing duplicates |
| `RANK()` | 1, 1, 3, 4 | Competition ranking |
| `DENSE_RANK()` | 1, 1, 2, 3 | Nth highest value |
| `NTILE(3)` | 1, 1, 2, 3 | Roughly equal buckets; extra rows go to the first ones |

`ROW_NUMBER()` breaks ties in any order it likes. Add a unique column to `ORDER BY` so the result is the same every time.

### Latest row per group

```sql
WITH Ranked AS (
    SELECT o.CustomerId, o.OrderId, o.OrderDate,
           ROW_NUMBER() OVER (PARTITION BY o.CustomerId
                              ORDER BY o.OrderDate DESC, o.OrderId DESC) AS rn
    FROM Orders AS o
)
SELECT CustomerId, OrderId, OrderDate
FROM Ranked
WHERE rn = 1;
```

An index on (`CustomerId`, `OrderDate DESC`, `OrderId DESC`) avoids the sort. If there are few customers with many orders each, `CROSS APPLY (SELECT TOP (1) ...)` with that index is often faster, because it seeks once per customer.

### Nth highest value

```sql
WITH Ranked AS (
    SELECT DepartmentId, Name, Salary,
           DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS dr
    FROM Employees
)
SELECT DepartmentId, Name, Salary
FROM Ranked
WHERE dr = 2;
```

Ask first: "If two people share the top salary, who is second?" `DENSE_RANK` gives the second distinct salary. Asking the question is part of a senior answer.

### Remove duplicates and keep one

```sql
WITH Copies AS (
    SELECT ROW_NUMBER() OVER (PARTITION BY Email ORDER BY CustomerId) AS rn
    FROM Customers
)
DELETE FROM Copies
WHERE rn > 1;
```

Then add a unique constraint, or the duplicates will come back.

### Running total and previous row

```sql
SELECT AccountId, TranId, Amount,
       SUM(Amount) OVER (PARTITION BY AccountId
                         ORDER BY TranDate, TranId
                         ROWS UNBOUNDED PRECEDING) AS Balance,
       LAG(Amount) OVER (PARTITION BY AccountId
                         ORDER BY TranDate, TranId) AS PreviousAmount
FROM Transactions;
```

**The trap:** with `ORDER BY` and no frame, the default is `RANGE`, which treats tied rows as one group. Two payments on the same date would show the same balance. `ROWS` counts each row separately and is usually faster.

### Gaps and islands

To find runs of consecutive days, subtract a row number from the date. The answer stays the same within one run:

```sql
WITH Numbered AS (
    SELECT UserId, LoginDate,
           ROW_NUMBER() OVER (PARTITION BY UserId ORDER BY LoginDate) AS rn
    FROM Logins
)
SELECT UserId,
       MIN(LoginDate) AS StartDate,
       MAX(LoginDate) AS EndDate,
       COUNT(*) AS Days
FROM Numbered
GROUP BY UserId, DATEADD(DAY, -CAST(rn AS int), LoginDate);
```

This expects one row per user per day, so remove duplicates first.

**Say this:** "Before I write a ranking query, I ask how ties should be handled, because that decides which function is correct."

## 4. Table design

**Depth L2 · Priority P2**

Good constraints and types prevent bugs that no application code will catch every time.

### Normalization

Store each fact once. Third normal form means every column depends on the key and on nothing else. If a customer's city is stored on every order, changing it means changing many rows, and one missed row makes the data disagree.

Copy data on purpose when you have a reason:

- **History.** The price on an order line is a fact about that sale. It must not change when the product price changes.
- **Read speed.** A stored total can be worth it, as long as you know what keeps it correct.

### Choosing types

| Data | Use | Avoid, and why |
| --- | --- | --- |
| Money | `decimal(19, 4)` | `float`, which can't store many decimals exactly |
| Date and time | `datetime2` or `datetimeoffset` | `datetime`, which is less precise |
| Text in many languages | `nvarchar(n)` | `varchar`, unless its collation supports UTF-8 |
| Codes in plain English letters | `varchar(n)` | `nvarchar`, which takes twice the space |
| Yes or no | `bit` | `char(1)`, which needs a check constraint |

The type in your C# parameter should match the column. If .NET sends `nvarchar` and the column is `varchar`, SQL Server may convert every row, and the index can't be used properly.

### Keys and constraints

- **Identity** is small and increasing, which suits a clustered key. Numbers can have gaps after a rollback or restart, so never use them as gap-free invoice numbers.
- **GUID** can be created anywhere, but random values spread inserts across the whole index. Use sequential values, or make the GUID a nonclustered key and cluster on something else.
- **Foreign keys** protect the data. SQL Server doesn't index them for you, and you usually want that index for joins and deletes.
- **Unique constraints** are the only reliable way to stop duplicates. A check in application code can always lose a race.
- **`SCOPE_IDENTITY()`** returns the last identity from your own scope. `@@IDENTITY` can return one from a trigger.

**Say this:** "I put the rule in the database when breaking it would corrupt data, because the application isn't the only thing that writes."

## 5. Indexes

**Depth L3 · Priority P1**

An index is a sorted copy of some columns, stored as a tree. It makes reads faster and every write slower, so each one has to earn its place.

### Clustered and nonclustered

| | Clustered | Nonclustered |
| --- | --- | --- |
| What the lowest level holds | The whole row | Index columns plus the clustered key |
| How many | One per table | Many |
| Best for | Ranges and the main access path | Specific queries |

The clustered key is copied into every nonclustered index, so a wide key makes all of them bigger. A good clustered key is **narrow, unique, stable and increasing**. A table with no clustered index is a heap.

A primary key creates a clustered index by default, but they are different things. The primary key is a rule. The clustered index is a storage choice.

### Key lookups and covering indexes

![A covering index removes the key lookup](images/sql-key-lookup.svg)

*The lookup is cheap for 10 rows and expensive for 100,000.*

```sql
CREATE INDEX IX_Orders_Customer_Date
ON Orders (CustomerId, OrderDate DESC)
INCLUDE (Status, Total);
```

Key columns are for finding and sorting. Included columns are only for returning, so they sit at the lowest level and keep the rest of the index small.

**The tipping point.** When too many rows need a lookup, SQL Server scans the whole table instead, because one scan costs less than thousands of separate trips. This is why a query may ignore your new index.

### Column order

Put columns used with `=` first, then one range column. An index on (`CustomerId`, `OrderDate`) works like a phone book sorted by surname, then first name:

| Filter | Can it seek? |
| --- | --- |
| `CustomerId = 5` | Yes |
| `CustomerId = 5 AND OrderDate >= '20260101'` | Yes, on both columns |
| `OrderDate >= '20260101'` | No, it must scan |

"Most selective column first" is common advice, but it matters less than matching the way you filter.

### SARGable filters

A filter is SARGable when SQL Server can use it to seek. Wrapping the column in a function stops that:

| Slow | Fast |
| --- | --- |
| `YEAR(OrderDate) = 2026` | `OrderDate >= '20260101' AND OrderDate < '20270101'` |
| `Phone LIKE '%4567'` | `Phone LIKE '9876%'` |
| `ISNULL(Status, '') = 'Paid'` | `Status = 'Paid'` |
| `Price * 1.18 > 500` | `Price > 500 / 1.18` |
| `Code = @p`, where types differ | Give `@p` the same type as `Code` |

### Special indexes

- **Filtered index** covers only some rows, such as `WHERE Status = 'Pending'`. It is small and cheap when most rows are finished. A parameterized query may not use it, because the plan has to work for every value.
- **Columnstore** stores data by column and compresses it well. It suits reports that scan millions of rows, not single-row lookups.
- **Partitioning** splits a large table, usually by date. Its main benefit is managing data, such as removing an old month in seconds. It isn't a general speed fix.

### Looking after indexes

Remove indexes that nobody reads but every write maintains. `sys.dm_db_index_usage_stats` shows this, but it resets on restart, so check a full business cycle, including month end. Treat the "missing index" hint in a plan as a clue. It ignores your other indexes and often suggests near copies of them.

**Say this:** "I design an index for a query pattern, not for a column. Then I check whether an existing index can be extended before I add another."

## 6. Reading execution plans

**Depth L3 · Priority P1**

Use the actual plan, not only the estimated one, because it shows what really happened. Data flows from right to left, and thicker arrows mean more rows.

### What to check first

1. **Estimated rows against actual rows.** A large gap, such as 1 against 500,000, explains most bad plans. Find the first operator, from the right, where they separate.
2. **Logical reads.** Run `SET STATISTICS IO, TIME ON`. Reads are steadier than time for comparing two versions.
3. **Warnings,** such as an implicit conversion or a spill to tempdb.
4. **Expensive operators,** using the table below.

Cost percentages are estimates, even in an actual plan. Don't rely on them alone.

| Operator | What it means | What to ask |
| --- | --- | --- |
| Index Seek | Goes straight to a range | Is the range still huge? |
| Index or Table Scan | Reads everything | Is the table small, or is an index missing? |
| Key Lookup | Fetches missing columns | How many times did it run? |
| Sort | Orders rows in memory | Could an index give this order? |
| Hash Match | Builds a hash table | Large inputs, or a missing index? |
| Spool | Saves rows in tempdb to reuse | Is an index missing, or is it protecting an update? |
| Parallelism | Splits work across CPUs | Is the query doing more work than it should? |

A seek isn't always good and a scan isn't always bad. Scanning a 50-row table is fine.

### How joins run

| Join | How it works | Best when | Goes wrong when |
| --- | --- | --- | --- |
| Nested loops | For each outer row, look up the inner table | Few outer rows, inner side indexed | The estimate said 10 rows and there were 100,000 |
| Hash | Builds a hash table from one side, then checks the other | Large, unsorted inputs | It gets too little memory and spills to tempdb |
| Merge | Walks two sorted inputs together | Both sides already sorted | It has to add large sorts |

### Memory grants

Sorts and hash joins reserve memory before they start, based on estimated rows. Too little means a spill to tempdb, which is slow. Too much makes other queries wait for memory. Recent versions adjust the grant after earlier runs, but correct estimates are still the real fix.

### Spools

A spool stores rows in tempdb so they can be used again. An index spool often means SQL Server is building the index you didn't create, every time the query runs. An eager spool in an `UPDATE` can be protection: it stops a row being updated twice when the change moves it within the index. This is called Halloween protection.

**Say this:** "I start with estimated against actual rows. If the estimate is wrong, I fix why it's wrong before I add hints."

## 7. Statistics and parameter sniffing

**Depth L3 · Priority P1**

Statistics tell the optimizer how data is spread. Parameter sniffing is what happens when a plan built for one value is reused for a very different one.

### Statistics

A statistics object holds a histogram of its first column, with up to 200 steps, and the average number of rows per value.

- **Automatic updates** happen after enough rows change. In SQL Server 2016 and later, with compatibility level 130 or higher, a table of 1 million rows needs about 31,600 changes. Older behaviour needed about 200,000.
- **Newest data is the weak spot.** After you load today's orders, the histogram may still end at yesterday. The estimate for today can be close to one row. Update statistics after large loads.
- **Things with no useful histogram:** table variables, local variables and most expressions. SQL Server falls back to an average or a fixed guess.
- **Rebuilding an index updates its statistics.** Reorganizing it doesn't.

### Parameter sniffing

When SQL Server compiles a procedure, it looks at the values from that first call and builds a plan for them. This is normally helpful. It goes wrong when data is uneven.

```sql
CREATE PROCEDURE GetOrders @CustomerId int
AS
SELECT OrderId, OrderDate, Total
FROM Orders
WHERE CustomerId = @CustomerId;
```

If the first call is for a customer with 5 orders, the plan uses a seek and key lookups. Then a customer with 2 million orders gets the same plan, and it runs for minutes. The signs are:

- It is fast for some values and slow for others.
- It became slow after a restart, deployment or statistics update, with no code change.
- It is fast in Management Studio but slow from the app. Different session settings, such as `ARITHABORT`, give them separate cached plans.

| Fix | Good for | Cost |
| --- | --- | --- |
| A covering index | Both values can use one good plan | More work on writes |
| `OPTION (RECOMPILE)` | Queries that run rarely, very uneven data | Compiles on every run |
| `OPTIMIZE FOR (@p = value)` | One typical value matters most | Other values may suffer |
| `OPTIMIZE FOR UNKNOWN` | A steady, average plan | Never the best plan |
| Forcing a plan in Query Store | An urgent production fix | Someone has to review it later |

**Version difference:** SQL Server 2022, at compatibility level 160, can keep several plans for one query and choose by value. It works for `=` filters only. SQL Server 2025 adds a similar feature for optional parameters.

### Optional search filters

`WHERE (@Name IS NULL OR Name = @Name)` needs one plan that works for every combination, so it often scans. For a search screen, use `OPTION (RECOMPILE)`, or build the SQL from only the filters in use, with parameters.

**Say this:** "Sniffing itself is usually good. The problem is reusing one plan for uneven data, so I look for an index that suits both cases before I use a hint."

## 8. Transactions, locking and deadlocks

**Depth L3 · Priority P1**

Locks keep data correct when several users work at once. The aim isn't to remove them, but to hold fewer of them for less time.

### Locks

| Lock | Taken for | Blocks |
| --- | --- | --- |
| Shared (S) | Reading | Writers |
| Update (U) | Finding a row you're about to change | Other updaters, not readers |
| Exclusive (X) | Changing a row, held until the transaction ends | Everyone, except row-versioned reads |
| Schema modification | Changing a table | Every query on it |

**Lock escalation.** When one statement takes about 5,000 locks on a table, SQL Server may replace them with one table lock. A large update can then block everybody. Change rows in smaller batches.

### Isolation in practice

The [EF Core guide](ef-core.md#isolation-levels) compares all the levels. For SQL Server work, remember these points:

- **Read committed** is the default. In SQL Server, readers and writers block each other. In Azure SQL Database, row versioning (RCSI) is on, so readers see the last committed version instead of waiting.
- **Turning on RCSI** is often the best fix for readers blocked by writers. The cost is extra tempdb work. Check any code that relied on readers waiting.
- **Snapshot** gives one consistent view for a whole transaction. If two transactions change the same row, the second fails with error 3960 and must retry.
- **`NOLOCK`** can return uncommitted rows, miss rows or read them twice. It is not a safe speed fix.

### Blocking and deadlocks

**Blocking** is a queue: B waits for A, and it ends when A finishes. **A deadlock** is a circle: A waits for B while B waits for A, so neither can finish. SQL Server looks for deadlocks every few seconds and cancels the transaction that is cheapest to undo, with error 1205.

| Time | Session A | Session B |
| --- | --- | --- |
| 1 | Updates order 1 | Updates order 2 |
| 2 | Wants order 2, waits | Wants order 1, deadlock |

**To investigate,** open the deadlock graph. The `system_health` session records it by default. Find the two statements and the locks each one held and wanted.

**To fix it,** in this order:

1. Touch tables and rows in the same order everywhere.
2. Add an index, so statements lock only the rows they need.
3. Shorten the transaction. Never wait for a user or an HTTP call inside it.
4. Use row versioning if readers are part of the circle.
5. Retry the whole transaction on 1205, after a short random wait.

Retrying is needed, but it isn't the fix. If deadlocks are frequent, the design still has a problem.

### Race conditions

Checking and then changing in two steps can fail, even inside a transaction:

```sql
-- Two sessions can both see Stock = 1
SELECT @Stock = Stock FROM Products WHERE ProductId = @Id;
IF @Stock > 0
    UPDATE Products SET Stock = Stock - 1 WHERE ProductId = @Id;

-- One statement: only one session can win
UPDATE Products
SET Stock = Stock - 1
WHERE ProductId = @Id AND Stock > 0;

IF @@ROWCOUNT = 0
    THROW 50001, 'Out of stock', 1;
```

An upsert has the same problem. Two sessions can both find no row, then both insert:

```sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;

UPDATE Settings WITH (UPDLOCK, SERIALIZABLE)
SET Value = @Value
WHERE UserId = @UserId AND Name = @Name;

IF @@ROWCOUNT = 0
    INSERT INTO Settings (UserId, Name, Value)
    VALUES (@UserId, @Name, @Value);

COMMIT TRANSACTION;
```

The hints lock the key even when the row doesn't exist yet. `MERGE` isn't safe from this race by itself either. Keep a unique constraint as the final protection.

**Say this:** "For a deadlock I read the graph first. It is usually two code paths touching the same rows in a different order, or a missing index that makes a statement lock far more than it needs."

## 9. Procedures, errors and temporary data

**Depth L2 · Priority P1 for errors and injection, P2 for the rest**

### Error handling

```sql
CREATE PROCEDURE PlaceOrder @CustomerId int, @ProductId int, @Qty int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Products
        SET Stock = Stock - @Qty
        WHERE ProductId = @ProductId AND Stock >= @Qty;

        IF @@ROWCOUNT = 0
            THROW 50001, 'Not enough stock', 1;

        INSERT INTO Orders (CustomerId, ProductId, Qty)
        VALUES (@CustomerId, @ProductId, @Qty);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
```

- **`XACT_ABORT ON`** rolls back the whole transaction on a run-time error. Without it, some errors cancel only one statement, and the rest can still commit.
- **`THROW`** with no arguments passes the original error to the caller. Don't swallow it.
- **Nested transactions aren't real.** An inner `COMMIT` only lowers a counter, and any `ROLLBACK` undoes everything.
- **A client timeout doesn't always roll back.** The app stops waiting, but the transaction can stay open and keep its locks. `XACT_ABORT ON` protects you here too.

### Temporary data

| | `#temp` table | `@table` variable | CTE |
| --- | --- | --- | --- |
| Stored in tempdb | Yes | Yes | No, it is only part of the query |
| Has statistics | Yes | No | Uses the base tables |
| Undone by a rollback | Yes | No | Does not apply |
| Use it for | Larger sets, or sets used several times | Small sets, or keeping log rows after a rollback | Readable queries and recursion |

Two corrections to common beliefs. A table variable isn't kept only in memory. A CTE isn't stored, so using it twice can run it twice.

From compatibility level 150, SQL Server uses the real row count of a table variable when it first compiles the statement. It still has no histogram.

### Functions and dynamic SQL

- **Scalar functions** can run once per row and stop parallel plans. From compatibility level 150, SQL Server can fold many of them into the query. An inline table-valued function is still the safer choice.
- **Stored procedures or SQL in the app?** Both reuse plans when they use parameters. Procedures help with permissions and work that needs several round trips. SQL in the app is easier to version and test with the code.
- **Triggers** run inside your transaction and must handle many rows at once. Keep them small, because they surprise people.

Dynamic SQL must use parameters for values:

```sql
-- Dangerous: the value becomes part of the code
EXEC ('SELECT * FROM Customers WHERE Email = ''' + @Email + '''');

-- Safe: the value stays a value, and the plan can be reused
EXEC sp_executesql
    N'SELECT CustomerId, Name FROM Customers WHERE Email = @Email',
    N'@Email nvarchar(256)',
    @Email = @Email;
```

Table and column names can't be parameters. Check them against a fixed list and wrap them with `QUOTENAME`.

**Say this:** "Every procedure that opens a transaction gets XACT_ABORT, TRY/CATCH and a THROW, so a failure never leaves half the work or a lock behind."

## 10. Production and troubleshooting

**Depth L2 · Priority P2**

### The database is slow right now

1. **Scope it.** Is it one query, one app or everything? When did it start, and what changed?
2. **Look for blocking.** Find the session at the head of the chain, not its victims.
3. **Check what sessions are waiting for.** The waits point to the resource that is short.
4. **Find the top queries** by CPU, reads and duration in Query Store, and compare with a normal day.
5. **Do the smallest safe fix,** then find the cause. Restarting the server destroys your evidence.

| Wait type | It usually means |
| --- | --- |
| `LCK_M_*` | Blocked by another transaction |
| `PAGEIOLATCH_*` | Reading data from disk: missing indexes, or too little memory |
| `WRITELOG` | Waiting for the log to be written: slow disk, or many tiny commits |
| `RESOURCE_SEMAPHORE` | Waiting for a memory grant |
| `SOS_SCHEDULER_YIELD` | Busy CPU |
| `CXPACKET` | Parallel queries, often a sign of heavy scans |
| `ASYNC_NETWORK_IO` | The app reads results slowly, often because it asks for too many rows |

### Query Store

Query Store keeps a history of queries, plans and their performance, and it survives a restart. It answers "what changed?" and lets you force an earlier plan without changing code. It is on by default for new databases from SQL Server 2022. In earlier versions you turn it on for each database.

### Changing many rows

One huge `DELETE` holds locks, fills the transaction log and takes as long to undo. Work in batches:

```sql
DECLARE @Rows int = 1;

WHILE @Rows > 0
BEGIN
    DELETE TOP (2000)
    FROM AuditLog
    WHERE CreatedAt < '20250101';

    SET @Rows = @@ROWCOUNT;
END;
```

This needs an index on `CreatedAt`, or every batch scans the table. If you remove a month at a time, partitioning is better. `TRUNCATE TABLE` is much faster for a whole table. It can be rolled back inside a transaction, but it resets the identity and fails if a foreign key points to the table.

### Availability and recovery

- **RPO** is how much data you can afford to lose. **RTO** is how long you can be down. Ask the business for both before you choose a technology.
- **Backups:** full, differential and log. Log backups let you restore to a point in time. A backup is only proven once you have restored it.
- **Availability groups:** synchronous copies protect against data loss but add time to each commit. Asynchronous copies are faster but can lose recent data.
- **Read replicas** can be slightly behind. After a user saves, read from the primary if they must see their change.
- **A replica isn't a backup.** It copies a wrong `DELETE` too.

### Security

- Give the app's login only the rights it needs, never `db_owner`.
- **Row-level security** filters rows inside the database, which suits multi-tenant data. Test its effect on plans.
- Encryption at rest protects files and backups. It doesn't hide data from someone who can run queries. **Always Encrypted** does, at the cost of limited searching.

**Say this:** "First I find out what changed and what sessions are waiting for. I collect evidence before I restart or kill anything."

## 11. What a senior interviewer listens for

At 10+ years, the definition only gets you to the next question. A strong answer says how it works, what it costs, what you'd choose by default, and when it mattered in production.

| Topic | An average answer | What they're waiting to hear |
| --- | --- | --- |
| Slow query | "Add an index" | You compare estimated with actual rows before changing anything |
| Clustered index | "It sorts the table" | The key is copied into every other index, so its size matters |
| Index not used | "Force it with a hint" | Lookups, SARGability, type mismatch, or old statistics |
| Parameter sniffing | "Use RECOMPILE" | Why one plan can't suit uneven data, and the cost of each fix |
| Deadlock | "Add a retry" | You read the graph, fix the order or index, and also retry |
| NOLOCK | "It makes reads faster" | Missing and repeated rows, and RCSI as the better answer |
| Temp storage | "Table variables are in memory" | Both use tempdb; the real difference is statistics |
| Big delete | "DELETE with a WHERE" | Batches, log growth, lock escalation and an index |
| Scaling | "Add a read replica" | Fix queries first, then caching, replicas and splitting data |

**If you don't know,** say what you do know and how you'd find out. That sounds more senior than a guess.

### How the answer grows with the role

Take one problem: "Reports slow down the order system every morning." Titles vary by company, so treat this as a guide to scope.

| Role | What the answer covers |
| --- | --- |
| Senior | Finds the report queries, fixes the scans and blocking, turns on RCSI after testing, and measures the result |
| Staff | Moves reporting to a replica or its own store, agrees how old the data may be, and sets query standards for all teams |
| Principal or Architect | Asks which decisions really need live data, compares the cost of each option over years, and plans the change in stages |

### Your own examples

Fill these in with real numbers where you can. One true story can answer several questions.

| Prompt | Your example |
| --- | --- |
| A slow query you fixed: reads before, cause, reads after | |
| A deadlock or blocking problem you solved | |
| An index you removed or redesigned, and why | |
| A production incident in the database, and what you changed afterwards | |
| A schema decision you'd make differently today | |
| A time you moved work out of the database, or into it | |

## 12. Test yourself

Say your answer out loud, then open the question to check. Write the SQL ones on paper first. They use these tables: `Customers (CustomerId, Name, Email)`, `Orders (OrderId, CustomerId, OrderDate, Total)` and `Employees (EmployeeId, DepartmentId, Name, Salary, ManagerId)`.

<details>
<summary>A query was fast yesterday and is slow today. No code changed. What do you do?</summary>

**Answer:** Something else changed: the plan, the data or the load. I compare today's plan with yesterday's in Query Store. If the plan changed, I look at statistics and parameter sniffing. If it didn't, I look at blocking, waits and data growth.

**Follow-up:** You're losing money every minute. What first? Force the last good plan, or update statistics on that table. Then find the cause.

**Then:** How do you hear about it earlier next time? Alert on queries whose duration or reads jump against their own history.

**Avoid:** Restarting the server or clearing the whole plan cache.

</details>

<details>
<summary>You added an index but SQL Server doesn't use it. Why?</summary>

**Answer:** Either it can't or it thinks it's not worth it. It can't if the filter wraps the column in a function, the types differ, or the leading column isn't in the filter. It isn't worth it if the query returns many rows and each needs a lookup.

**Follow-up:** How do you find out which? Force the index in a test and compare logical reads. If reads go up, the optimizer was right.

**Then:** Would you keep the hint? No. I'd make the index cover the query or fix the filter.

**Avoid:** Assuming a scan is always wrong.

</details>

<details>
<summary>A procedure is slow from the app but fast in Management Studio. Explain.</summary>

**Answer:** They probably have different cached plans, because their session settings differ. The app is using a plan built for another parameter value.

**Follow-up:** How do you prove it? Compare both plans, and look at the parameter values each was compiled for.

**Then:** What is the lasting fix? An index that suits both values, or recompiling that one statement if it runs rarely.

**Avoid:** Changing `ARITHABORT` and calling it solved. That only gives you a new plan for a while.

</details>

<details>
<summary>Two sessions deadlock every day. How do you handle it?</summary>

**Answer:** I read the deadlock graph to see the statements and locks. Then I make both paths use the same order, add an index if one is scanning, and shorten the transaction.

**Follow-up:** One side is only a SELECT. Can it still deadlock? Yes. Its shared locks can be part of the circle. Row versioning removes that.

**Then:** What does the app do? Retry the whole transaction on error 1205, and only if the work is safe to repeat.

**Avoid:** Using `NOLOCK` to make it go away.

</details>

<details>
<summary>How do you choose a clustered index key?</summary>

**Answer:** Narrow, unique, stable and increasing. The key is stored in every nonclustered index, so its size is multiplied.

**Follow-up:** What about GUIDs? Random ones split pages and use more memory. I'd use sequential values, or keep the GUID as a nonclustered key.

**Then:** Is an increasing key ever a problem? With very high insert rates, everyone writes to the last page. `OPTIMIZE_FOR_SEQUENTIAL_KEY` or partitioning can help.

**Avoid:** "It's always the primary key."

</details>

<details>
<summary>You must delete 200 million old rows from a busy table. Walk me through it.</summary>

**Answer:** Small batches using an index on the date, with a short pause between them, while I watch log size and blocking. It has to be safe to stop and start again.

**Follow-up:** What if you're keeping only 10%? Copy the rows you want into a new table, build the indexes, and swap the names in a planned window.

**Then:** It happens every month. What now? Partition by month and remove a partition.

**Avoid:** One big `DELETE`.

</details>

<details>
<summary>When would you choose a temp table over a table variable?</summary>

**Answer:** When there are more than about 100 rows, or I join it to other tables. It has statistics, so the plan is better.

**Follow-up:** When is a table variable better? Small sets, or when I need the rows to survive a rollback.

**Then:** And a CTE? It's for readability. It isn't stored, so I don't use it as a cache.

**Avoid:** "Table variables are faster because they're in memory."

</details>

<details>
<summary>Would you put business logic in stored procedures?</summary>

**Answer:** Set-based work close to the data, yes. Rules that change often or call other services stay in the application, where they are easier to test.

**Follow-up:** A legacy system has 500 procedures. What do you do? Leave the stable ones. Put tests around the ones that change, and move them when there is a business reason.

**Then:** What about performance? Both reuse plans if they use parameters, so that isn't the deciding point.

**Avoid:** An absolute yes or no.

</details>

<details>
<summary>Write a query: customers who have never placed an order.</summary>

**Answer:**

```sql
SELECT c.CustomerId, c.Name
FROM Customers AS c
WHERE NOT EXISTS (
    SELECT 1 FROM Orders AS o WHERE o.CustomerId = c.CustomerId
);
```

**Follow-up:** Why not `NOT IN`? One order with a NULL `CustomerId` makes it return nothing.

**Then:** Which index helps? One on `Orders (CustomerId)`.

</details>

<details>
<summary>Write a query: each customer's three most recent orders.</summary>

**Answer:**

```sql
WITH Ranked AS (
    SELECT CustomerId, OrderId, OrderDate, Total,
           ROW_NUMBER() OVER (PARTITION BY CustomerId
                              ORDER BY OrderDate DESC, OrderId DESC) AS rn
    FROM Orders
)
SELECT CustomerId, OrderId, OrderDate, Total
FROM Ranked
WHERE rn <= 3;
```

**Follow-up:** Why is `OrderId` in the sort? It breaks ties, so the result is always the same.

**Then:** You need this for one customer only. What changes? Filter by that customer and use `TOP (3)`. No window function is needed.

</details>

<details>
<summary>Write a query: total sales per month, with the change from the previous month.</summary>

**Answer:**

```sql
WITH Monthly AS (
    SELECT DATEFROMPARTS(YEAR(OrderDate), MONTH(OrderDate), 1) AS SalesMonth,
           SUM(Total) AS Sales
    FROM Orders
    GROUP BY DATEFROMPARTS(YEAR(OrderDate), MONTH(OrderDate), 1)
)
SELECT SalesMonth, Sales,
       Sales - LAG(Sales) OVER (ORDER BY SalesMonth) AS ChangeFromPrevious
FROM Monthly
ORDER BY SalesMonth;
```

**Follow-up:** What if a month has no sales? It is missing, so `LAG` compares with the wrong month. Join to a calendar table first.

**Then:** The first row shows NULL. Is that right? Yes. There is no earlier month, and zero would be misleading.

</details>

<details>
<summary>Write a query: every employee under one manager, at all levels.</summary>

**Answer:**

```sql
WITH Team AS (
    SELECT EmployeeId, Name, ManagerId, 1 AS Depth
    FROM Employees
    WHERE ManagerId = @ManagerId

    UNION ALL

    SELECT e.EmployeeId, e.Name, e.ManagerId, t.Depth + 1
    FROM Employees AS e
    INNER JOIN Team AS t ON e.ManagerId = t.EmployeeId
)
SELECT EmployeeId, Name, Depth
FROM Team;
```

**Follow-up:** What if the data has a loop? It stops with an error after 100 levels by default. `MAXRECURSION` changes that limit.

**Then:** Which index helps? One on `Employees (ManagerId)`.

</details>

### Mock interview scenarios

These have no answers on purpose. Give each one 10 minutes out loud: ask your questions first, then state your assumptions.

1. **Month-end freeze.** At month end the finance report runs for 40 minutes and orders start timing out. How do you find the link, what do you do today, and what do you change this quarter?
2. **Search screen.** Users can filter 50 million orders by any mix of eight fields, sort by three of them, and page through results. Design the query and the indexes.
3. **Oversold tickets.** A booking system sold 12 more seats than it had. Each step runs in a transaction. How did it happen, and how do you prove your fix works?

## Sources

Most engine facts were checked against Microsoft's SQL Server documentation:

- [Query processing architecture](https://learn.microsoft.com/en-us/sql/relational-databases/query-processing-architecture-guide)
- [Index design guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-index-design-guide)
- [Statistics](https://learn.microsoft.com/en-us/sql/relational-databases/statistics/statistics)
- [Parameter Sensitive Plan optimization](https://learn.microsoft.com/en-us/sql/relational-databases/performance/parameter-sensitive-plan-optimization)
- [Locking and row versioning](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide)
- [Deadlocks guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide)
- [Query Store](https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store)
- [OVER clause](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-over-clause-transact-sql)
- [Table variables](https://learn.microsoft.com/en-us/sql/t-sql/data-types/table-transact-sql)
- [What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025)

**Still to verify:** the query patterns were run on sample data in a different database engine, and the T-SQL was checked with a parser, not on SQL Server itself. Points not covered by the pages above, such as wait types, the upsert pattern, `XACT_ABORT` after a timeout and backup advice, are general engineering knowledge. Test on your own version before you rely on a detail.

Question topics were compared with published lists from [MSSQLTips](https://www.mssqltips.com/sqlservertip/11486/sql-developer-interview-questions/) and [Brent Ozar](https://www.brentozar.com/archive/2015/03/five-interview-questions-to-ask-sql-server-developers/). The follow-up chains, design advice and "Say this" lines are Claude's own suggestions, not quotes from real interviews.
