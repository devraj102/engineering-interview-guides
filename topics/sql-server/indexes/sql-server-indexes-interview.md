# SQL Server: Indexes and Query Tuning

*The interview book: short explanations, queries to run, and the questions that are really asked*

Last updated: 27 December 2026

The first eight chapters explain indexes, execution plans and statistics, each building on the one before. Chapter 9 uses all of it to tune a slow query, and chapter 10 is about the decisions in a large system that staff engineers and leads are asked about. The answers are in chapter 11, and chapter 13 is a summary for the evening before the interview.

<!-- toc -->

- [Before you start](#before-you-start)
- [1. How an index works](#1-how-an-index-works)
  - [The tree](#the-tree)
  - [Clustered and nonclustered](#clustered-and-nonclustered)
  - [A good clustered key](#a-good-clustered-key)
  - [What you must know about indexes](#what-you-must-know-about-indexes)
- [2. Covering and composite indexes](#2-covering-and-composite-indexes)
  - [INCLUDE: no more lookups](#include-no-more-lookups)
  - [Composite: more than one key column](#composite-more-than-one-key-column)
  - [Which column comes first?](#which-column-comes-first)
  - [What you must know about these indexes](#what-you-must-know-about-these-indexes)
- [3. Why an index isn't used](#3-why-an-index-isnt-used)
  - [Implicit conversion: a function that nobody wrote](#implicit-conversion-a-function-that-nobody-wrote)
  - [All the reasons in one list](#all-the-reasons-in-one-list)
  - [What you must know about unused indexes](#what-you-must-know-about-unused-indexes)
- [4. Execution plans](#4-execution-plans)
  - [Find the expensive step](#find-the-expensive-step)
  - [Three ways to join](#three-ways-to-join)
  - [Estimated or actual plan?](#estimated-or-actual-plan)
  - [What you must know about plans](#what-you-must-know-about-plans)
- [5. Statistics](#5-statistics)
  - [Old statistics, wrong plan](#old-statistics-wrong-plan)
  - [What you must know about statistics](#what-you-must-know-about-statistics)
- [6. Parameter sniffing](#6-parameter-sniffing)
  - [How to fix it](#how-to-fix-it)
  - [What you must know about parameter sniffing](#what-you-must-know-about-parameter-sniffing)
- [7. What indexes cost](#7-what-indexes-cost)
  - [Unused and missing indexes](#unused-and-missing-indexes)
  - [Page splits and fragmentation](#page-splits-and-fragmentation)
  - [What you must know about the cost of indexes](#what-you-must-know-about-the-cost-of-indexes)
- [8. Filtered and columnstore indexes](#8-filtered-and-columnstore-indexes)
  - [A filtered index: only some of the rows](#a-filtered-index-only-some-of-the-rows)
  - [A columnstore index: for reports over many rows](#a-columnstore-index-for-reports-over-many-rows)
  - [An indexed view: a stored result](#an-indexed-view-a-stored-result)
- [9. Tuning a slow query, step by step](#9-tuning-a-slow-query-step-by-step)
  - [Step 1: find the query](#step-1-find-the-query)
  - [Step 2: is it working or waiting?](#step-2-is-it-working-or-waiting)
  - [Step 3: read the actual plan](#step-3-read-the-actual-plan)
  - [Step 4: change one thing at a time](#step-4-change-one-thing-at-a-time)
  - [Step 5: check the result](#step-5-check-the-result)
  - [What you must know about tuning](#what-you-must-know-about-tuning)
- [10. Decisions in a large system](#10-decisions-in-a-large-system)
  - [A new index on a very large table](#a-new-index-on-a-very-large-table)
  - [A table that grows every day](#a-table-that-grows-every-day)
  - [Reports and orders in one database](#reports-and-orders-in-one-database)
  - [An upgrade without slow queries](#an-upgrade-without-slow-queries)
  - [Many companies in one table](#many-companies-in-one-table)
  - [What you must know about decisions](#what-you-must-know-about-decisions)
- [11. Answers](#11-answers)
- [12. More questions, in short](#12-more-questions-in-short)
- [13. Everything to remember](#13-everything-to-remember)
- [Sources](#sources)
  - [Where the questions come from](#where-the-questions-come-from)
  - [Technical facts](#technical-facts)
  - [How the queries were run](#how-the-queries-were-run)

<!-- /toc -->

## Before you start

We work for an online shop. It has grown to a million orders, and queries that were always fast are slow now. The support team, accounting and the sales manager come to us with one slow query after another.

**How to practise:** try the questions at the end of a chapter first, and then click them to see the answer. Do it again after a few days without the book. Trying to remember helps much more than reading twice.

**The data:** run [setup.sql](https://github.com/devraj102/engineering-interview-guides/blob/main/topics/sql-server/indexes/setup.sql) on a test server with SQL Server 2022 or later, for example with the free Developer or Express edition. Only question 6.1 needs version 2025. The script creates the database `InterviewShopLarge`, needs less than a minute on a normal computer, and about 300 MB on the disk. Run it again before each chapter and each answer: it drops the old database, so you start without the indexes of the last chapter.

| Table | Columns | Good to know |
| --- | --- | --- |
| `Customers` | `CustomerId`, `Name`, `City` | 50,000 customers in 10 cities |
| `Orders` | `OrderId`, `OrderNumber`, `CustomerId`, `OrderDate`, `Status`, `Amount`, `Address` | A million orders, up to 26 November 2026, which is "today" in this book. Customer 1 is a big dealer with 125,000 orders, and nearly all others have 17 or 18. The newest 2,000 orders are `Open`, and the rest are `Shipped` |

`OrderId` and `CustomerId` are the primary keys: the columns that identify a row of `Orders` and of `Customers`. There are no other indexes yet.

**How we measure:** seconds change from run to run, so we count how much SQL Server has to read. Do two things in Management Studio before you run a query:

- Run `SET STATISTICS IO ON;`. The tab "Messages" then shows the **logical reads**, the number of pages that were read. A page is a block of 8 KB, and SQL Server always reads whole pages.
- Press Ctrl+M. The tab "Execution plan" then shows the **plan**: the steps by which SQL Server got the rows.

This book prints both as text, and leaves out steps that only calculate a value. Your plans can look a little different, because they depend on the version and edition. The word `GO` in the examples isn't SQL: it tells Management Studio to send everything above it first.

## 1. How an index works

The support team has a page that shows all orders of one customer. It gets slower every week. This is its query:

```sql
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = 4711;
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Clustered Index Scan  PK_Orders               1,000,000    18

Logical reads: 15,178
```

The query returns 18 rows, but SQL Server read all 1,000,000 rows of the table. The orders are stored in the order of their `OrderId`, so the orders of customer 4711 can be anywhere. Reading everything is called a **scan**.

An **index** solves this. The usual kind is a sorted copy of some columns, and SQL Server keeps it up to date:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = 4711;
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -    18
  Index Seek  IX_Orders_CustomerId                   18    18
  Key Lookup  PK_Orders                              18    18

Logical reads: 57
```

Now SQL Server reads 57 pages instead of 15,178. It goes directly to the first entry of customer 4711, and reads the 18 entries that are next to each other there. This is called a **seek**.

### The tree

An index is stored as a tree of pages, called a **B-tree**. The way from the top to the bottom is equally long for every entry:

![An index as a tree with three levels](images/index-tree.svg)

*SQL Server reads one page on each level, and then the entries of customer 4711 are next to each other.*

The top page is the **root**. It says which page to read on the next level. The pages of the lowest level, the **leaf** pages, contain the entries themselves. An index stays fast when the table grows, because each page points to hundreds of pages below it. Even hundreds of millions of rows usually need only four or five levels.

### Clustered and nonclustered

The plan above has a second step, the Key Lookup on `PK_Orders`. This is the other kind of index, and SQL Server created it for the primary key:

| Question | Clustered index, here `PK_Orders` | Nonclustered index, here `IX_Orders_CustomerId` |
| --- | --- | --- |
| What is it? | The table itself | A separate copy |
| What is in the leaf pages? | The complete rows, in the order of the key | The index columns and the clustered key |
| How many can a table have? | One, because the rows can have only one order | Up to 999 |
| What is it best for? | Finding rows by the key, and ranges of the key | Finding a few rows by other columns |

Our nonclustered index contains only `CustomerId` and `OrderId`. The query also needs the date and the amount. So SQL Server takes each `OrderId` and gets the complete row from the clustered index. This is a **key lookup**:

![The way from a nonclustered index to the complete row](images/key-lookup.svg)

*The nonclustered index finds the keys, and a key lookup gets each complete row.*

Each lookup goes through the three levels of the clustered index. So the 57 pages are 3 for the seek, and 18 times 3 for the lookups. The line Nested Loops in the plan means that the lookup is repeated for each entry.

### A good clustered key

- **It always grows,** like an `IDENTITY` number, which SQL Server counts up itself. New rows then go to the end of the table. If a new row belongs on a full page in the middle, SQL Server must first divide this page (a page split, chapter 7).
- **It is narrow,** because it is copied into every nonclustered index.
- **It is unique.** Otherwise, SQL Server adds a hidden number, the **uniqueifier**, to rows with the same key.
- **It never changes.** Otherwise, the row must move, and every nonclustered index must be updated.

### What you must know about indexes

- **A scan isn't always bad.** A seek is better for a few rows. If you need most of the table, or if the table is small, a scan is right.
- **An index helps `WHERE`, `JOIN` and `ORDER BY`.** Its price is space, and more work for each insert, update and delete.
- **The primary key and the clustered index are two different things.** The primary key is a rule: unique, and never `NULL`. The clustered index is the way in which the rows are stored. SQL Server combines them by default, but you can write `PRIMARY KEY NONCLUSTERED`.
- **A table without a clustered index is a heap.** Its rows have no order, and `sys.indexes` shows it with the type `HEAP`. A nonclustered index then stores the address of the row (row ID, or RID), and the plan shows a RID Lookup. A heap is good for loading many rows into a temporary table, because nothing has to be sorted.
- **SQL Server creates an index for a primary key and a `UNIQUE` constraint, but not for a foreign key.** You usually need one there for joins. It also helps when you delete a customer, because SQL Server must first check that there are no orders of this customer.
- **An index doesn't sort your result.** Only `ORDER BY` guarantees the order.

**Questions to try:**

- [1.1 Should the primary key always be the clustered index?](#answer-1-1)
- [1.2 The application creates a GUID for each order, an ID of 16 bytes. Is it a good key for the clustered index?](#answer-1-2)
- [1.3 How can an index help `SELECT MAX(Amount) FROM Orders`?](#answer-1-3)

## 2. Covering and composite indexes

The support page is fast again. But then an employee opens it for customer 1, the big dealer with 125,000 orders:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = 1;
```

```text
Plan                                          Rows read     Rows
--------------------------------------------  ---------  -------
Clustered Index Scan  PK_Orders               1,000,000  125,000

Logical reads: 15,178
```

SQL Server ignores our index, and it is right. A lookup is done once for each row, and reads three pages here. For 125,000 rows, these would be about 375,000 pages. Reading the whole table needs only 15,178.

### INCLUDE: no more lookups

The lookups are the problem, and they are needed only because the date and the amount aren't in the index. So we add them with `INCLUDE`. `DROP_EXISTING = ON` replaces the old index:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount)
WITH (DROP_EXISTING = ON);
GO
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = 1;
```

```text
Plan                                          Rows read     Rows
--------------------------------------------  ---------  -------
Index Seek  IX_Orders_CustomerId                125,000  125,000

Logical reads: 422
```

This is a **covering index**: it contains every column that the query needs, so there are no lookups. We didn't have to include `OrderId`. It is the clustered key, so it is in every nonclustered index already.

### Composite: more than one key column

Now the sales manager wants to see only the large orders of this customer, the largest first:

```sql
SELECT   OrderId, OrderDate, Amount
FROM     Orders
WHERE    CustomerId = 1 AND Amount > 490
ORDER BY Amount DESC;
```

```text
Plan                                          Rows read   Rows
--------------------------------------------  ---------  -----
Sort                                                  -  2,041
  Index Seek  IX_Orders_CustomerId              125,000  2,041

Logical reads: 422
```

There is no lookup, but SQL Server read all 125,000 orders of the customer to find 2,041. The amounts are in the index, but they aren't sorted, because `INCLUDE` only stores a column:

| CustomerId | OrderId | Amount (included) |
| --- | --- | --- |
| 1 | 8 | 306 |
| 1 | 16 | 112 |
| 1 | 24 | 408 |

**Before you read on:** how should this list be sorted, so that SQL Server can go directly to the large orders?

We put `Amount` into the key, after `CustomerId`. An index with two or more key columns is a **composite index**:

```sql
CREATE INDEX IX_Customer_Amount ON Orders (CustomerId, Amount)
INCLUDE (OrderDate);
```

It is sorted by the customer first, and then by the amount. So the large orders of customer 1 are next to each other:

| CustomerId | Amount | OrderId |
| --- | --- | --- |
| 1 | 490 | 999560 |
| **1** | **492** | **1536** |
| **...** | **...** | **...** |
| **1** | **498** | **999984** |
| 2 | 62 | 899946 |

The same query again:

```sql
SELECT   OrderId, OrderDate, Amount
FROM     Orders
WHERE    CustomerId = 1 AND Amount > 490
ORDER BY Amount DESC;
```

```text
Plan                                          Rows read   Rows
--------------------------------------------  ---------  -----
Index Seek  IX_Customer_Amount                    2,041  2,041

Logical reads: 11
```

It read 2,041 rows and returned 2,041. The Sort is gone, too: the amounts are already sorted, and SQL Server reads them backwards.

### Which column comes first?

With `(Amount, CustomerId)`, the index would be sorted by the amount first. We try it with a **hint**, an instruction in the query, so that SQL Server must take this index:

```sql
CREATE INDEX IX_Amount_Customer ON Orders (Amount, CustomerId)
INCLUDE (OrderDate);
GO
SELECT   OrderId, OrderDate, Amount
FROM     Orders WITH (INDEX (IX_Amount_Customer))
WHERE    CustomerId = 1 AND Amount > 490
ORDER BY Amount DESC;
```

```text
Plan                                          Rows read   Rows
--------------------------------------------  ---------  -----
Index Seek  IX_Amount_Customer                   18,368  2,041

Logical reads: 66
```

This is a seek, too, but it read the large orders of **all** customers, 18,368 rows, and kept only those of customer 1. So the rule is: **first the columns with `=`, then the column with a range** (`>`, `<`, `BETWEEN`) **or the sort.**

The sorted order also shows which other conditions can use an index on `(CustomerId, Amount)`:

| Condition | Seek? | Why? |
| --- | --- | --- |
| `CustomerId = 1` | Yes | The entries of a customer are next to each other |
| `CustomerId = 1 AND Amount > 490` | Yes, by both columns | Inside a customer, the amounts are sorted |
| `Amount > 490` | No | The large amounts are spread over all customers |

### What you must know about these indexes

- **Key or `INCLUDE`?** Columns for `WHERE`, `JOIN` and `ORDER BY` go into the key. Columns that you only show go into `INCLUDE`. They are stored only in the leaf pages, and they don't change the order.
- **Covering or composite?** Composite means several key columns. Covering means that the index has everything that one query needs. An index can be both.
- **When does SQL Server change from lookups to a scan?** At the **tipping point**, which comes early. In our table, it is at about 5,000 rows, because 5,000 lookups with 3 pages each are about as much as the whole table.
- **The order in the `WHERE` doesn't matter.** Only the order in the index counts.
- **"The most selective column first" isn't the rule.** Selective means that a value returns few rows. If both columns are used with `=`, the matching entries are next to each other in either order. Then put the column first that other queries use alone.
- **Don't cover everything.** Each included column makes the index larger, and its changes must update the index. `SELECT *` can almost never be covered.

**Questions to try:**

- [2.1 A table has an index on `(CustomerId)` and one on `(CustomerId, OrderDate)`. Which one can go?](#answer-2-1)
- [2.2 Show the three newest orders of customer 1. How many pages does it read with the right index?](#answer-2-2)
- [2.3 Which index is best for `WHERE Status = 'Open' AND Amount > 400 ORDER BY OrderDate`?](#answer-2-3)
- [2.4 The list of all orders gets a later page with `ORDER BY OrderId DESC OFFSET 200000 ROWS FETCH NEXT 20 ROWS ONLY`. Why is it slower than the first page?](#answer-2-4)

## 3. Why an index isn't used

Accounting wants the total of all orders in November 2026. We create an index that covers the query, and write the condition in the way that seems natural:

```sql
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate) INCLUDE (Amount);
GO
SELECT SUM(Amount) AS Total
FROM   Orders
WHERE  YEAR(OrderDate) = 2026 AND MONTH(OrderDate) = 11;
```

```text
Plan                                          Rows read    Rows
--------------------------------------------  ---------  ------
Stream Aggregate                                      -       1
  Index Scan  IX_Orders_OrderDate             1,000,000  36,641

Logical reads: 2,851
```

SQL Server uses the index, but with a scan. (The Stream Aggregate only calculates the sum.) The index is sorted by the date, and the month isn't stored anywhere. So SQL Server must calculate the year and the month for each of the million entries.

November is also a range of dates, and for a range, the index is sorted in the right way:

```sql
SELECT SUM(Amount) AS Total
FROM   Orders
WHERE  OrderDate >= '2026-11-01' AND OrderDate < '2026-12-01';
```

```text
Logical reads: 108
```

Now it is a seek, and it reads only the 36,641 orders of November.

A condition that SQL Server can use for a seek is called **sargable**, from "search argument". The rule is: **leave the column alone, and do the calculation on the other side.**

| Not sargable | Sargable |
| --- | --- |
| `YEAR(OrderDate) = 2026` | `OrderDate >= '2026-01-01' AND OrderDate < '2027-01-01'` |
| `DATEADD(day, 7, OrderDate) >= @Today` | `OrderDate >= DATEADD(day, -7, @Today)` |
| `Amount * 1.2 > 100` | `Amount > 100 / 1.2` |
| `LEFT(OrderNumber, 5) = 'SO-05'` | `OrderNumber LIKE 'SO-05%'` |
| `OrderNumber LIKE '%0000'` | None: the beginning is unknown, so the sorted order doesn't help |

### Implicit conversion: a function that nobody wrote

Two applications search for an order by its number. One is fast, and the other one is slow. This is the slow query:

```sql
CREATE UNIQUE INDEX UX_Orders_OrderNumber ON Orders (OrderNumber);
GO
SELECT OrderId, Amount FROM Orders WHERE OrderNumber = N'SO-0500000';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -     1
  Index Scan  UX_Orders_OrderNumber           1,000,000     1
  Key Lookup  PK_Orders                               1     1

Logical reads: 2,982
```

The fast one is the same without the letter `N`:

```sql
SELECT OrderId, Amount FROM Orders WHERE OrderNumber = 'SO-0500000';
```

```text
Logical reads: 6
```

The `N` makes the value an `nvarchar`, the type for the characters of all languages. The column is a `varchar`. SQL Server can compare two values only if they have the same type, and its rule is that `varchar` becomes `nvarchar`. So it converts the **column**, in every row. This is an **implicit conversion**, and it has the same effect as a function around the column.

The solution is to **use the same type as the column.** The usual places to look are parameters from .NET, where a string is sent as `nvarchar` by default, parameters of procedures, and joins between columns of different types. In the plan, look for `CONVERT_IMPLICIT`.

### All the reasons in one list

| Reason | What helps |
| --- | --- |
| A function or a calculation on the column | Write a range, or move the calculation to the other side |
| Different types | Use the type of the column |
| No condition on the first column of the index | Another order of the columns, or another index (chapter 2) |
| Too many key lookups | A covering index (chapter 2) |
| SQL Server expects a wrong number of rows | Update the statistics (chapter 5) |
| The query needs most of the table, or the table is small | Nothing: the scan is right |

### What you must know about unused indexes

- **One day is a range, too:** `OrderDate >= '2026-11-20' AND OrderDate < '2026-11-21'`. With `BETWEEN`, you would also get an order at exactly midnight of the next day. `CAST(OrderDate AS date) = '2026-11-20'` is an exception: SQL Server turns it into a range, and can seek.
- **An implicit conversion is only a problem if the column is converted.** If SQL Server converts the value, it does so once, and the seek still works. A string becomes a number, so an `int` column compared with `'4711'` is fine, and a `varchar` column compared with `4711` is slow.
- **`OR` between two columns needs an index for each of them.** If one is missing, SQL Server scans the table, because a row can match by the other column alone.
- **What if you can't rewrite the condition?** Add a **computed column**, such as `OrderMonth AS MONTH(OrderDate)`, and create an index on it.
- **`varchar` with `nvarchar` doesn't always end in a scan.** It depends on the **collation**, the rules by which a column compares text. With the older ones, whose names begin with `SQL_`, you get a scan, as here. With a Windows collation, SQL Server can still seek, only more slowly.

**Questions to try:**

- [3.1 The slow search by order number comes from a .NET application. How do you fix it?](#answer-3-1)

## 4. Execution plans

In a query, you say which result you want. The **optimizer** is the part of SQL Server that decides how to get it, and its decision is the **execution plan**. The sales manager asks for the revenue of each city since 1 November:

```sql
SELECT   c.City, SUM(o.Amount) AS Revenue
FROM     Orders    AS o
JOIN     Customers AS c ON c.CustomerId = o.CustomerId
WHERE    o.OrderDate >= '2026-11-01'
GROUP BY c.City
ORDER BY Revenue DESC;
```

```text
Plan                                          Rows read    Rows
--------------------------------------------  ---------  ------
Sort                                                  -      10
  Hash Match (Aggregate)                              -      10
    Hash Match                                        -  36,641
      Clustered Index Scan  PK_Orders         1,000,000  36,641
      Clustered Index Scan  PK_Customers         50,000  50,000

Logical reads: Customers 239, Orders 15,178
```

Each step is an **operator**, and it gives its rows to the step above it. So begin with the lines that are indented the most: SQL Server scans both tables, joins them, makes a group for each city, and sorts the groups. In Management Studio, the plan is a picture. Read it from right to left. A thick arrow means many rows.

### Find the expensive step

**Look for the step that reads many rows and passes on only a few.** Here, it is the scan of the orders: it reads 1,000,000 rows and passes on 36,641. An index on the date that covers the query helps. It is the one of chapter 3 with one more column:

```sql
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate)
INCLUDE (CustomerId, Amount);
GO
SELECT   c.City, SUM(o.Amount) AS Revenue
FROM     Orders    AS o
JOIN     Customers AS c ON c.CustomerId = o.CustomerId
WHERE    o.OrderDate >= '2026-11-01'
GROUP BY c.City
ORDER BY Revenue DESC;
```

```text
Logical reads: Customers 239, Orders 127
```

These are the other signs in the plan of a slow query:

| What you see | What it often means |
| --- | --- |
| A Key Lookup with many rows | The index doesn't cover the query (chapter 2) |
| The estimated rows are far from the actual rows | SQL Server planned for a wrong number of rows (chapter 5) |
| A Sort with many rows | An index in the right order could replace it |
| A yellow warning sign | For example, an implicit conversion, or a **spill**: a sort or a hash table got too little memory and wrote to the disk. Often SQL Server expected fewer rows |

### Three ways to join

`JOIN` says which rows belong together. SQL Server decides how it finds them. The plan above has a Hash Match. For the orders of the last 20 minutes, it chooses another way:

```sql
SELECT o.OrderId, c.Name, o.Amount
FROM   Orders    AS o
JOIN   Customers AS c ON c.CustomerId = o.CustomerId
WHERE  o.OrderDate >= '2026-11-26 10:20';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -    21
  Index Seek  IX_Orders_OrderDate                    21    21
  Clustered Index Seek  PK_Customers                 21    21

Logical reads: Customers 42, Orders 3
```

| Operator | How it works | Good for |
| --- | --- | --- |
| **Nested Loops** | Takes each row of the first input, and searches the matching rows in the second one | A few rows, and an index on the second table |
| **Hash Match** | Puts the first input into a hash table in memory, and then reads the second input once | Many rows in any order |
| **Merge Join** | Reads two sorted inputs side by side | Many rows that are already sorted by the join column |

None of them is the best. For 21 orders, 21 seeks are cheap: this smaller tree has two levels, so they read 42 pages. For 36,641 orders, it is cheaper to read all customers once.

### Estimated or actual plan?

| Question | Estimated plan (Ctrl+L) | Actual plan (Ctrl+M) |
| --- | --- | --- |
| Does the query run? | No | Yes |
| What does it show? | The steps and the expected rows | Also the real rows, the times and the warnings of the run |
| When do you use it? | The query takes too long, or it changes data | You want to find out why a query is slow |

### What you must know about plans

- **Don't trust the cost in percent** that the picture shows for each step. It is an estimate, even in the actual plan. Look at the rows and the times.
- **A seek isn't always good.** In chapter 2, a seek read 18,368 rows and returned 2,041. So compare "Number of Rows Read" with "Actual Number of Rows".
- **"Hash Match (Aggregate)" isn't a join.** It makes the groups for a `GROUP BY`. If the rows are already sorted, SQL Server can use a Stream Aggregate, which needs less memory.
- **The Adaptive Join** counts the rows first, and then chooses Nested Loops or a Hash Match. It exists since version 2017, in the Enterprise edition.

**Questions to try:**

- [4.1 A query runs for an hour in production. How do you see its plan without waiting for the end?](#answer-4-1)

## 5. Statistics

In chapter 4, SQL Server chose Nested Loops for 21 orders and a Hash Match for 36,641. It had to choose before it ran the query. So how did it know the number of rows?

It looks into its **statistics**, a small summary of the values in a column. The main part is the **histogram**, which says how often the values appear:

```sql
CREATE INDEX IX_Orders_Status ON Orders (Status);
GO
DBCC SHOW_STATISTICS ('Orders', IX_Orders_Status) WITH HISTOGRAM;
```

```text
RANGE_HI_KEY  RANGE_ROWS  EQ_ROWS  DISTINCT_RANGE_ROWS  AVG_RANGE_ROWS
------------  ----------  -------  -------------------  --------------
Open                   0     2000                    0               1
Shipped                0   998000                    0               1
```

`RANGE_HI_KEY` is the value, and `EQ_ROWS` is its number of rows. The other columns describe values between two lines, and here there are none. A histogram has at most 200 lines, and describes only the first column of an index.

### Old statistics, wrong plan

This morning, a job gave 20,000 old orders the new status `Returned`. Since then, the page with the returned orders is slow. We print the rows that SQL Server expected next to the rows that it really got:

```sql
UPDATE Orders SET Status = 'Returned' WHERE OrderId <= 20000;
GO
SELECT OrderId, Amount
FROM   Orders
WHERE  Status = 'Returned';
```

```text
Plan                                          Estimated  Actual
--------------------------------------------  ---------  ------
Nested Loops                                          1  20,000
  Index Seek  IX_Orders_Status                        1  20,000
  Key Lookup  PK_Orders                               1  20,000

Logical reads: 60,059
```

The statistics don't know the new status, so SQL Server expected 1 row. For one row, a seek with a key lookup is the best plan. For 20,000 rows, it reads 60,059 pages, and the whole table has only about 15,000. We update the statistics, and run the same query again:

```sql
UPDATE STATISTICS Orders IX_Orders_Status WITH FULLSCAN;
GO
SELECT OrderId, Amount
FROM   Orders
WHERE  Status = 'Returned';
```

```text
Plan                                          Estimated  Actual
--------------------------------------------  ---------  ------
Clustered Index Scan  PK_Orders                  20,000  20,000

Logical reads: 15,441
```

Now SQL Server expects the right number, and chooses the scan. (It reads a few more pages than before, because `Returned` is longer than `Shipped`.) The query, the index and the data are the same. Only the **estimate** has changed.

### What you must know about statistics

- **When does SQL Server update them itself?** After enough changes, and only when a query needs them. For a large table, the limit is √(1,000 × rows). For a million rows, these are about 32,000 changes, so our 20,000 weren't enough. This is the rule since version 2016, if the **compatibility level** of the database, which says whose version's rules it uses, is 130 or higher.
- **When do you update them yourself?** After a large import, and every night for tables that grow each day. The histogram ends with the newest value that it knows, so SQL Server often expects too few rows for "today".
- **What does `FULLSCAN` do?** It reads all rows. By default, SQL Server reads only a sample of a large table. This is faster, but less exact if the values are very uneven.
- **Which statistics exist?** One for each index, and others that SQL Server creates itself for columns in conditions. Both kinds are updated automatically.
- **Estimates can also be wrong with new statistics:** for a function around the column, a local variable or a table variable (a variable that contains rows), which has no statistics.

**Questions to try:**

- [5.1 The same query is fast with a fixed value and slow with a local variable. Why?](#answer-5-1)
- [5.2 You think that the statistics are old. How do you check it?](#answer-5-2)
- [5.3 A plan has Nested Loops, and the seek into the second table ran 500,000 times. What do you check first?](#answer-5-3)

## 6. Parameter sniffing

Support calls every few days: "The page with the orders is terribly slow today." The next day, it is fast again, and nobody has changed anything. The page uses a stored procedure. To see the problem, we go back to the index of chapter 1, without included columns:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
CREATE OR ALTER PROCEDURE dbo.GetOrdersOfCustomer @CustomerId int
AS
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = @CustomerId;
```

We also switch off a feature of SQL Server 2022 that can hide the problem. Then somebody opens customer 4711, who has 18 orders:

```sql
ALTER DATABASE SCOPED CONFIGURATION
SET PARAMETER_SENSITIVE_PLAN_OPTIMIZATION = OFF;
GO
EXEC dbo.GetOrdersOfCustomer @CustomerId = 4711;
```

```text
Plan                                          Estimated  Actual
--------------------------------------------  ---------  ------
Nested Loops                                         18      18
  Index Seek  IX_Orders_CustomerId                   18      18
  Key Lookup  PK_Orders                              18      18

Logical reads: 57
```

After that, somebody opens customer 1, the big dealer with 125,000 orders:

```sql
EXEC dbo.GetOrdersOfCustomer @CustomerId = 1;
```

```text
Plan                                          Estimated   Actual
--------------------------------------------  ---------  -------
Nested Loops                                         18  125,000
  Index Seek  IX_Orders_CustomerId                   18  125,000
  Key Lookup  PK_Orders                              18  125,000

Logical reads: 375,220
```

SQL Server expected 18 rows again, and did 125,000 key lookups. This is what happened:

1. **The first call, with 4711.** SQL Server looks at the value, expects 18 rows, and chooses the seek with lookups. For 18 rows, this is right.
2. **It saves the plan** in the **plan cache**, because making a plan costs processor time.
3. **The second call, with 1.** There is a saved plan, so SQL Server uses it, and doesn't look at the new value.

This is **parameter sniffing**: SQL Server makes the plan for the parameter values of the first call, and uses it for all other values, too. So the first call decides how fast the page is for everybody, until the plan is removed, for example by a restart or new statistics:

| Who comes first? | Saved plan | Pages for customer 4711 | Pages for customer 1 |
| --- | --- | --- | --- |
| Customer 4711 | Seek with lookups | 57 | 375,220 |
| Customer 1 | Scan | 15,178 | 15,178 |

This also explains the calls. In the night, the plan was removed, and in the morning, a small customer came first again.

### How to fix it

**The best fix is one plan that is good for everybody.** A covering index removes the lookups:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount)
WITH (DROP_EXISTING = ON);
GO
EXEC dbo.GetOrdersOfCustomer @CustomerId = 4711;
EXEC dbo.GetOrdersOfCustomer @CustomerId = 1;
```

```text
Logical reads: 425
```

These are the pages of both calls together. If such an index isn't possible, there are other ways:

| Fix | What it does | The price |
| --- | --- | --- |
| `OPTION (RECOMPILE)` | Makes a new plan for each call | Processor time for every call |
| `OPTION (OPTIMIZE FOR (@CustomerId = 4711))` | Always makes the plan for this value. `FOR UNKNOWN` means an average value | Slow for the big dealer, but the same every day |

### What you must know about parameter sniffing

- **Is it a mistake in SQL Server?** No. Usually it is good, because most values return a similar number of rows. It is a problem only if the values are very uneven, which is called **data skew**.
- **What do you do in an emergency?** Remove the plan with `sp_recompile`, or force a good one in Query Store (chapter 9). Then look for a real fix.
- **It isn't only for procedures.** Queries with parameters from .NET or EF Core are saved in the same way. Connections with different settings get separate plans.
- **What do newer versions do?** SQL Server 2022, with compatibility level 160 or higher, can keep several plans for one query, for example one for few and one for many rows (**parameter sensitive plan optimization**). It works only for conditions with `=` and very uneven values.

**Questions to try:**

- [6.1 A search page has optional filters, and its procedure uses `(@CustomerId IS NULL OR CustomerId = @CustomerId)`. What can go wrong?](#answer-6-1)
- [6.2 A procedure is slow in the application and fast in Management Studio. Why?](#answer-6-2)

## 7. What indexes cost

The other teams have noticed how fast the support page is now, and everybody asks for an index. Why don't we create one for every column?

We test how much work an import of 1,000 orders is. First, the table has only its clustered index:

```sql
INSERT INTO Orders
SELECT OrderId + 1000000, CONCAT('SO-', OrderId + 1000000), CustomerId,
       '2026-11-26 11:00', 'Open', Amount, Address
FROM   Orders WHERE OrderId BETWEEN 1 AND 1000;
```

```text
Logical reads: 3,495
```

Then we create five more indexes, and import the next 1,000 orders:

```sql
CREATE INDEX IX_1 ON Orders (CustomerId);
CREATE INDEX IX_2 ON Orders (OrderDate);
CREATE INDEX IX_3 ON Orders (Status);
CREATE INDEX IX_4 ON Orders (Amount);
CREATE INDEX IX_5 ON Orders (OrderNumber);
GO
INSERT INTO Orders
SELECT OrderId + 1001000, CONCAT('SO-', OrderId + 1001000), CustomerId,
       '2026-11-26 11:00', 'Open', Amount, Address
FROM   Orders WHERE OrderId BETWEEN 1 AND 1000;
```

```text
Logical reads: 20,587
```

The same import needs about six times as many page reads, because every index needs an entry for each new order. A delete must also change all of them. An update changes only the indexes that contain a changed column.

### Unused and missing indexes

SQL Server counts how often each index is read and changed, in the view `sys.dm_db_index_usage_stats`. An index with many changes and no reads only costs. Before you delete it, check three things:

- **Since when does SQL Server count?** The numbers start at zero again when the server restarts.
- **Is there a rare report?** An index can be important once every three months.
- **Does the index enforce a rule?** A `UNIQUE` index protects the data, even if no query reads it.

SQL Server also suggests **missing indexes**: as green text in the plan, and in `sys.dm_db_missing_index_details`. Each suggestion looks at one query only, and ignores the writes and your other indexes. So first try to extend an index that you have.

### Page splits and fragmentation

The second cost appears later, when the pages are full. A new entry must go to its place in the sorted order. In this small example, four entries fit on a page, and an order of customer 5 arrives:

```text
Before   Page 1: 3 4 6 7     Page 2: 8 9 9 12

After    Page 1: 3 4 5 _     Page 3: 6 7 _ _     Page 2: 8 9 9 12
```

Page 1 was full, so SQL Server moved half of its entries to a new page. This is a **page split**. Afterwards, the pages are partly empty, and they are no longer in order, which is called **fragmentation**. In a test, 50,000 new orders made the index on the customer grow from 1,731 to 3,261 pages, although the table had only 5 percent more orders: they belonged to all customers, so nearly every page was divided. A scan must then read more pages, but a seek for a few rows hardly notices it.

Two commands repair this:

| Question | `ALTER INDEX ... REORGANIZE` | `ALTER INDEX ... REBUILD` |
| --- | --- | --- |
| What does it do? | Tidies up the pages that are there | Creates the index again |
| Can others work with the table? | Yes | Only with `ONLINE = ON` |
| Can you stop it? | Yes, and the finished work is kept | Usually, the work is lost |
| Are the statistics updated? | No | Yes |

Don't rebuild all indexes every week out of habit. Rebuild only the indexes for which a measurement shows that queries get faster.

### What you must know about the cost of indexes

- **How many indexes are too many?** There is no fixed number. Each one needs an important query as its reason, and a table with many writes should have few.
- **"Reorganize above 5 percent, rebuild above 30 percent" is an old rule** about fragmentation. Microsoft's current guide has no such numbers. It says that you should measure, and look at how full the pages are. `sys.dm_db_index_physical_stats` shows the fragmentation and how full they are.
- **What is the fill factor?** With `FILLFACTOR = 80`, a rebuild leaves 20 percent of each leaf page empty. This helps if many rows are inserted in the middle, because there are fewer page splits. But the index is larger. The default is 100 percent, and it is right for most indexes.
- **Can a growing key become a problem, too?** Yes, with very many inserts at the same moment. They all need the last page, and wait for each other (the wait type `PAGELATCH_EX`, see chapter 9). Since version 2019, the index option `OPTIMIZE_FOR_SEQUENTIAL_KEY` helps.

**Questions to try:**

- [7.1 A table has 15 indexes and slow inserts. How do you decide which ones to drop?](#answer-7-1)
- [7.2 After the weekly rebuild, a query is fast. By Thursday, it is slow again. Is fragmentation the reason?](#answer-7-2)

## 8. Filtered and columnstore indexes

The indexes so far contain all rows, and store them row by row. The next two kinds change one of these points. At the end, we look at an index that stores a finished result.

### A filtered index: only some of the rows

The warehouse has a screen with all open orders. Only 2,000 of the million orders are open, and nobody searches for the others here. So we create an index with a `WHERE`, a **filtered index**. For comparison, we also create the normal one:

```sql
CREATE INDEX IX_Orders_Status ON Orders (Status, OrderDate)
INCLUDE (CustomerId);

CREATE INDEX IX_Orders_Open ON Orders (OrderDate)
INCLUDE (CustomerId)
WHERE Status = 'Open';
GO
SELECT i.name, p.row_count AS RowsInIndex, p.used_page_count AS Pages
FROM   sys.dm_db_partition_stats AS p
JOIN   sys.indexes AS i ON i.object_id = p.object_id AND i.index_id = p.index_id
WHERE  p.object_id = OBJECT_ID('Orders') AND i.name LIKE 'IX%';
```

```text
name              RowsInIndex  Pages
----------------  -----------  -----
IX_Orders_Status      1000000   4100
IX_Orders_Open           2000      8
```

Both answer the query of the warehouse, but the filtered index is much smaller. When an order is shipped, SQL Server removes its entry, and changes to all other orders don't touch this index. A filtered index fits when queries always ask for the same small part of a table, such as active users or open orders.

SQL Server uses it only if it is sure that the index contains all rows that the query needs. So it works for `Status = 'Open'`, but usually not for `Status = @Status`, because the saved plan must also be right for `Shipped` (chapter 6).

A **unique** filtered index is a rule for some of the rows. For example, a customer can have many baskets, but only one with the status `Open`.

### A columnstore index: for reports over many rows

The manager wants the revenue of each year. This report needs every order, so a seek can't help:

```sql
SELECT   YEAR(OrderDate) AS OrderYear, SUM(Amount) AS Revenue
FROM     Orders
GROUP BY YEAR(OrderDate);
```

```text
Logical reads: 15,178
```

It needs only the date and the amount. But the table stores complete rows, which is called **rowstore**, so SQL Server also reads the long addresses. A **columnstore index** stores the values of each column together:

| Rowstore, one row after the other | Columnstore, one column after the other |
| --- | --- |
| 1, 2025-01-01, Shipped, 47, Street 1 ... | 2025-01-01, 2025-01-01, 2025-01-01, ... |
| 2, 2025-01-01, Shipped, 84, Street 2 ... | Shipped, Shipped, Shipped, ... |
| 3, 2025-01-01, Shipped, 121, Street 3 ... | 47, 84, 121, ... |

```sql
CREATE NONCLUSTERED COLUMNSTORE INDEX CS_Orders
ON Orders (OrderDate, CustomerId, Status, Amount);
GO
SELECT   YEAR(OrderDate) AS OrderYear, SUM(Amount) AS Revenue
FROM     Orders
GROUP BY YEAR(OrderDate);
```

```text
Logical reads: 2,684
```

It is faster for three reasons: it reads only the needed columns, it compresses similar values very well, and it processes up to 900 rows at once (**batch mode**).

| Question | Rowstore | Columnstore |
| --- | --- | --- |
| Good for | Finding and changing a few rows | Totals over millions of rows |
| Bad for | Totals over the whole table | Finding one row, and many small changes |
| Typical use | The daily work of a shop, OLTP (online transaction processing), with a few narrow indexes | Reports, OLAP (online analytical processing) |

A **nonclustered** columnstore index is a copy next to the table, so the shop and the reports can both work well. A **clustered** one is the table itself, and fits tables that are used only for reports.

### An indexed view: a stored result

A normal view is only a saved query. An **indexed view** stores the result, such as the revenue of each day. You create the view with `SCHEMABINDING`, which forbids changes to the table that would break it, and then a unique clustered index on the view. Reading is very fast (below the Enterprise edition, only with the hint `NOEXPAND`). But every new order must also change the total of its day. All orders of today change the same row, so with many inserts at the same moment, they wait for each other.

**Questions to try:**

- [8.1 The application sends `WHERE Status = @Status` with the value `Open`, and the filtered index isn't used. How do you solve it?](#answer-8-1)
- [8.2 A dashboard shows the revenue of today, and asks for it every few seconds. Is this a case for a columnstore index?](#answer-8-2)

## 9. Tuning a slow query, step by step

"A query is slow. What do you do?" is the most common question on this topic. A good answer isn't "I add an index". It is a method with five steps.

### Step 1: find the query

First ask since when it is slow, if it is slow for everybody and always, and what has changed.

If nobody knows the query, look into **Query Store**. This part of SQL Server saves which queries ran, how often, how long and with which plan. It is on by default for new databases since version 2022. In Management Studio, open the report "Top Resource Consuming Queries". Look at the **total**: a query with 50 reads that runs a million times a day costs more than one slow report at night.

In our shop, Query Store shows this query of the sales team, the three largest orders from Berlin in November:

```sql
SELECT TOP (3) o.OrderId, c.Name, o.OrderDate, o.Amount
FROM   Orders AS o
JOIN   Customers AS c ON c.CustomerId = o.CustomerId
WHERE  c.City = 'Berlin'
AND    YEAR(o.OrderDate) = 2026 AND MONTH(o.OrderDate) = 11
ORDER BY o.Amount DESC, o.OrderId;
```

```text
Plan                                          Rows read    Rows
--------------------------------------------  ---------  ------
Sort                                                  -       3
  Hash Match                                          -   3,209
    Clustered Index Scan  PK_Customers           50,000   5,000
    Clustered Index Scan  PK_Orders           1,000,000  36,641

Logical reads: Orders 15,178, Customers 239
```

### Step 2: is it working or waiting?

`SET STATISTICS TIME ON` prints the processor time and the total time:

- **The total time is not longer than the processor time:** the query is working. It reads or calculates too much, so look at its plan.
- **The total time is much longer:** the query is waiting, and `sys.dm_exec_requests` shows for what.

Often it waits for a lock. A **transaction** is a group of changes that are saved together or not at all. Until it ends, SQL Server keeps a **lock** on each changed row, and others who need this row wait:

| Wait type | It waits for | Usual cause |
| --- | --- | --- |
| `LCK_M_...` | A lock on a row | A long transaction, or a missing index |
| `PAGEIOLATCH_...` | Pages from the disk | Scans of large tables, or too little memory |
| `ASYNC_NETWORK_IO` | The application | It takes too many rows, or takes them slowly |

### Step 3: read the actual plan

Our query isn't waiting, so we look at its plan. The scan of `Orders` reads a million rows and passes on 36,641. There are two causes: functions on the column, and no index on the date.

### Step 4: change one thing at a time

Otherwise, you don't know which change helped. First we write the condition as a range, because this changes nothing for other queries. Then we create an index that it can use:

```sql
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate)
INCLUDE (CustomerId, Amount);
GO
SELECT TOP (3) o.OrderId, c.Name, o.OrderDate, o.Amount
FROM   Orders AS o
JOIN   Customers AS c ON c.CustomerId = o.CustomerId
WHERE  c.City = 'Berlin'
AND    o.OrderDate >= '2026-11-01' AND o.OrderDate < '2026-12-01'
ORDER BY o.Amount DESC, o.OrderId;
```

```text
Logical reads: Orders 127, Customers 239
```

### Step 5: check the result

The result is the same, and the query reads 366 pages instead of 15,417. Test it also with other cities, and check that the writes are still fast. After some days, look into Query Store again.

### What you must know about tuning

- **Reads, processor time or duration?** The users feel the duration, but it changes from run to run. So compare your changes by the reads and the processor time.
- **The query is fast, but the page is slow. Why?** Often the application runs the query hundreds of times, once for each row of a list. This is the **N+1 problem**. One query for all rows solves it.
- **It was slow last night at three. How do you investigate it now?** With Query Store. It keeps its numbers for each hour, and since version 2017 also what the queries waited for.
- **What does "force a plan" mean?** Query Store keeps the old plans of a query. You can choose one of them, and SQL Server uses it again. This is first aid, and not a repair, because the data goes on changing.
- **Is `WITH (NOLOCK)` a way of tuning?** No. The query doesn't wait for the changes of others, but its result can be wrong: rows can be missing, appear twice, or never have been saved.
- **What helps if reads and writes block each other?** The database option `READ_COMMITTED_SNAPSHOT`. A query then reads the last saved version of a row, and doesn't wait.

**Questions to try:**

- [9.1 A query was fast yesterday and is slow today, with the same code. What do you check?](#answer-9-1)
- [9.2 All users say that everything has been slow for ten minutes. What do you do first?](#answer-9-2)
- [9.3 An `UPDATE` needs 30 seconds, but its plan is a seek for one row. Why?](#answer-9-3)
- [9.4 Two employees change different orders, and one waits for the other. Why?](#answer-9-4)

## 10. Decisions in a large system

The shop goes on growing. Now the questions are no longer about one query, but about changes that everybody feels. Interviewers ask them for staff and lead positions, and there is rarely only one right answer. A good one names the options, the price of each, and the way back.

### A new index on a very large table

A developer needs an index on a table with 500 million rows, and the shop can't stop:

1. **Ask if it is needed.** Which query is it for, and how often does it run? Can we extend an index that we have?
2. **Try it on a copy** with a realistic amount of data. Measure the reads before and after, how long the creation takes, and how much space it needs, also in the **transaction log**, the file in which SQL Server first writes every change.
3. **Create it with `ONLINE = ON`.** A normal `CREATE INDEX` stops all changes to the table until it is finished. With this option, the others go on working. It needs only short locks at the start and at the end.
4. **Compare in Query Store,** and keep the script that drops the index again.

The short locks are the risk. If a long transaction has changed the table, `CREATE INDEX` waits for it, and new changes can then wait behind `CREATE INDEX`. Since version 2022, the option `WAIT_AT_LOW_PRIORITY` lets the new changes go first. Since version 2019, you can also pause a long creation and continue it later, with `RESUMABLE = ON`. All this needs the Enterprise edition or Azure SQL. With the Standard edition, choose the quietest hour.

### A table that grows every day

"The table is too large" isn't a problem yet. First find out what hurts:

| What is slow? | What helps |
| --- | --- |
| Finding a few rows | An index. The tree gets a new level only rarely, so the size hardly matters |
| Reports over many rows | A columnstore index |
| Deleting old data | Partitioning |
| Backups and maintenance | Moving old data to an archive |

**Partitioning** divides a table into parts, for example one for each month. To your queries, it still looks like one table:

- **How do you create it?** A **partition function** defines the borders, and a **partition scheme** says where each part is stored. Then you create the table on this scheme.
- **What is it good for?** You can empty a whole old month in a moment with `TRUNCATE TABLE ... WITH (PARTITIONS (1))`, or move it to another table with `SWITCH`. For this, all indexes must be divided in the same way, so that each month has its own piece of every index. The primary key must then contain the date, too. And `TRUNCATE` isn't possible if a foreign key of another table refers to this table.
- **Does it make queries faster?** Only if the condition contains the partition column. Without it, SQL Server must search in every part, which can even be slower.

### Reports and orders in one database

At the end of the month, large reports run, and the shop becomes slow for its customers. These are the options, from the smallest change to the largest:

| Option | The price |
| --- | --- |
| An index for the reports | Changes become slower, and the server still does all the work |
| Totals that are calculated every night | The numbers aren't up to date |
| A read-only copy, called a read replica | A second server, and data that is a little older |
| A separate database for reports | Somebody must build and maintain the transfer |

Start with the first one that is good enough. First ask how old the numbers may be.

### An upgrade without slow queries

The compatibility level of a database says from which version of SQL Server the optimizer takes its rules. New rules make most plans better, and a few worse. So we go step by step:

1. Upgrade the server, and keep the old compatibility level.
2. Switch on Query Store if it is off, and let it collect the normal work, including rare reports.
3. Raise the compatibility level.
4. Look at the report "Regressed Queries". Force the old plan of a slower query, and look for the reason.

You can set the compatibility level back in a second. You can't undo the upgrade of a database.

### Many companies in one table

Now other companies use our shop, too, and all orders are in one table with a column `TenantId`. Nearly every query contains `TenantId = ...`, so it usually comes first in the indexes. The problem is the size: one company has ten million orders, and most have a few hundred. This leads to parameter sniffing (chapter 6), so test with a large and a small one. A very large company can get a database of its own.

### What you must know about decisions

- **When is an index the wrong answer?** When the application asks for too much or too often. Then fewer columns, paging, one query instead of hundreds, or a cache help more.
- **Does more hardware help?** More memory hides a scan only until the table has grown again. It is right when the queries are tuned, and the data in daily use no longer fits into the memory.
- **How do you stop slow queries before production?** Test with realistic data, look at the plan in the code review, and compare Query Store before and after each release.
- **Several teams use one table. Who decides about its indexes?** One team should own the table. Each index has a query as its reason, and its script is under version control.

**Questions to try:**

- [10.1 How do you delete all orders of January 2025 without blocking the shop?](#answer-10-1)
- [10.2 After an upgrade, the most important query is slow. What do you do?](#answer-10-2)
- [10.3 You are the new lead, and the team shows you a list of 40 slow queries. Where do you start?](#answer-10-3)

## 11. Answers

Try each question before you read its answer. The queries were run on fresh data, so run `setup.sql` again before each one.

#### <a id="answer-1-1"></a>1.1 Should the primary key always be the clustered index?

Usually yes, and it is the default. An `IDENTITY` key grows, is narrow and unique, and never changes. There are two typical exceptions:

- **The key is a random GUID.** Then make the primary key nonclustered, and cluster by a column that grows.
- **Nearly all queries read ranges of another column,** for example the readings of a sensor by time. Then cluster by the time.

#### <a id="answer-1-2"></a>1.2 A GUID as the clustered key

Usually not, mainly because its values are random. A new row can belong to any place in the table. If the page there is full, SQL Server must move half of its rows to a new page. With random values, this page split happens again and again. Inserts become slower, and the pages are partly empty.

The size is the smaller reason: a GUID needs 16 bytes, and it is copied into every nonclustered index. In a test with 20,000 rows, a table with a GUID needed about 60 percent more pages than one with an `IDENTITY` key, and most of this came from the splits.

If the application needs GUIDs, make them a nonclustered primary key, or let SQL Server create growing ones with `NEWSEQUENTIALID()`.

#### <a id="answer-1-3"></a>1.3 How can an index help MAX?

With an index on `Amount`, the highest value is at the end of the index. SQL Server goes there, reads one entry and stops, instead of reading the whole table. It works in the same way for `MIN` and for `TOP (1) ... ORDER BY Amount`.

#### <a id="answer-2-1"></a>2.1 Which of the two indexes can go?

Usually the one on `(CustomerId)`. The other one starts with the same column, so it can do everything that the small one does. First check that the small one isn't unique, that it has no other included columns, and that no query names it in a hint.

#### <a id="answer-2-2"></a>2.2 The three newest orders of customer 1

```sql
CREATE INDEX IX_Orders_Customer_Date ON Orders (CustomerId, OrderDate)
INCLUDE (Amount);
GO
SELECT TOP (3) OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = 1
ORDER BY OrderDate DESC;
```

```text
Logical reads: 3
```

One page on each level of the tree. SQL Server goes to the last entry of customer 1, reads three entries backwards and stops. It doesn't matter that the customer has 125,000 orders.

#### <a id="answer-2-3"></a>2.3 The best index for a range and a sort

`Status` comes first, because it is used with `=`. After it, an index can serve only one of the two:

- **`(Status, Amount) INCLUDE (OrderDate)`** reads only the orders above 400, and then has to sort them. This is better if the range keeps only a few rows.
- **`(Status, OrderDate) INCLUDE (Amount)`** reads all open orders in the right order, and needs no sort. This is better if the range keeps many rows, or if the query has a `TOP`, because SQL Server can then stop early.

In our shop, 404 of the 2,000 open orders are above 400. The first index reads 6 pages and sorts, and the second one reads 12 pages without a sort. Both are fast, so take the one that other queries can use, too.

#### <a id="answer-2-4"></a>2.4 Page 10,001 is slow

`OFFSET` skips rows, and `FETCH` returns the next ones. But SQL Server can't jump: it must read all the rows that it skips.

```sql
SELECT OrderId, OrderDate, Amount
FROM   Orders
ORDER BY OrderId DESC
OFFSET 200000 ROWS FETCH NEXT 20 ROWS ONLY;
```

```text
Logical reads: 3,047
```

So remember the last order of the page before, and continue after it. This is **keyset pagination**. If the last order was number 800,001, an index on the sort column can seek to this place:

```sql
SELECT TOP (20) OrderId, OrderDate, Amount
FROM   Orders
WHERE  OrderId < 800001
ORDER BY OrderId DESC;
```

```text
Logical reads: 4
```

The price: the user can go to the next page, but can't jump to page 500. The sort columns must also be unique together, or orders get lost between two pages.

#### <a id="answer-3-1"></a>3.1 The .NET application sends nvarchar

Set the type of the parameter to the type of the column. With `AddWithValue`, a string is sent as `nvarchar`, and SQL Server converts the column in every row:

```csharp
command.Parameters.Add("@No", SqlDbType.VarChar, 20).Value = orderNumber;

// EF Core, in OnModelCreating
modelBuilder.Entity<Order>().Property(o => o.OrderNumber)
            .HasMaxLength(20).IsUnicode(false);
```

#### <a id="answer-4-1"></a>4.1 The plan of a query that runs for an hour

- **The estimated plan** (Ctrl+L) needs no run, and often shows the problem already.
- **Query Store** (chapter 9) has the plans of earlier runs, with their times and reads.
- **While it is running,** open the Activity Monitor in Management Studio, and show the live execution plan of the query. It shows how many rows each step has processed so far.

#### <a id="answer-5-1"></a>5.1 A fixed value is fast, and a variable is slow

SQL Server makes the plan for the whole batch, which is everything up to `GO`, before it runs. At this time, the variable has no value yet, so SQL Server uses an average:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
DECLARE @CustomerId int = 1;
SELECT OrderId, Amount FROM Orders WHERE CustomerId = @CustomerId;
```

```text
Plan                                          Estimated   Actual
--------------------------------------------  ---------  -------
Nested Loops                                         20  125,000
  Index Seek  IX_Orders_CustomerId                   20  125,000
  Key Lookup  PK_Orders                              20  125,000

Logical reads: 375,220
```

A million orders divided by about 50,000 customers is 20, but customer 1 has 125,000. With `OPTION (RECOMPILE)`, SQL Server knows the value and chooses the scan. A parameter of a procedure is different: SQL Server knows its value at the first call (chapter 6).

#### <a id="answer-5-2"></a>5.2 Are the statistics old?

Compare the estimated with the actual rows in the plan. This query then shows the date of the last update, and the number of changes since then:

```sql
SELECT s.name, p.last_updated, p.rows, p.modification_counter
FROM   sys.stats AS s
CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) AS p
WHERE  s.object_id = OBJECT_ID('Orders');
```

#### <a id="answer-5-3"></a>5.3 Nested Loops with 500,000 seeks

The estimated and the actual number of rows. If SQL Server expected 40 rows and got 500,000, the estimate is the problem, and Nested Loops only follows from it. The usual causes are old statistics, a saved plan that was made for another value (chapter 6), or a function, a local variable or a table variable, for which SQL Server can only guess. Don't force a Hash Match with a hint before you have checked this.

#### <a id="answer-6-1"></a>6.1 A search page with optional filters

The saved plan must fit all combinations, so it is bad for most of them. If the user leaves a field empty, its parameter is `NULL`, and the condition is then true for every row. The plan must be right in this case, too, so it can't seek by the customer, even if the first caller has filled in one. SQL Server 2025 has a feature that helps here, so we first switch it off:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate);
ALTER DATABASE SCOPED CONFIGURATION SET OPTIONAL_PARAMETER_OPTIMIZATION = OFF;
GO
CREATE OR ALTER PROCEDURE dbo.SearchOrders
    @CustomerId int = NULL, @OrderDate datetime2 = NULL
AS
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  (@CustomerId IS NULL OR CustomerId = @CustomerId)
AND    (@OrderDate  IS NULL OR OrderDate  = @OrderDate);
GO
EXEC dbo.SearchOrders @CustomerId = 4711;
GO
EXEC dbo.SearchOrders @OrderDate = '2026-11-20 10:00';
```

```text
Plan                                          Rows read       Rows
--------------------------------------------  ---------  ---------
Nested Loops                                          -          1
  Index Scan  IX_Orders_CustomerId            1,000,000  1,000,000
  Key Lookup  PK_Orders                       1,000,000          1

Logical reads: 3,001,737
```

The second search uses the plan of the first one. It does a key lookup for each of the million orders, and returns one. There are two good fixes:

- **`OPTION (RECOMPILE)`** at the end of the query. SQL Server makes a plan for each search, and leaves out the filters that are `NULL`. This costs some processor time.
- **For a page that is called very often,** build the query text only with the filters that are used, and run it with `sp_executesql` and parameters. Then each combination has its own saved plan.

Create indexes for the one or two filters that nearly every search uses, and not for every combination.

SQL Server 2025, with compatibility level 170, can by itself keep separate plans for `NULL` and for a value.

#### <a id="answer-6-2"></a>6.2 Slow in the application, fast in Management Studio

They probably use two different plans. Management Studio sets the option `ARITHABORT` to `ON`, and .NET doesn't. Plans are saved separately for different settings, so your test gets a new plan for your value, and the application goes on using the old one. So it is parameter sniffing. To see the slow plan, use Query Store, or run `SET ARITHABORT OFF` before your test. Also check that the application isn't just waiting for a lock.

#### <a id="answer-7-1"></a>7.1 A table with 15 indexes

1. **Find the candidates** in `sys.dm_db_index_usage_stats`: many updates and no reads. Check the three points of the chapter for each one.
2. **Combine the duplicates,** where one index begins with the same columns as another one.
3. **Drop one or two at a time,** keep their scripts, and watch the slow queries in Query Store for some days.

#### <a id="answer-7-2"></a>7.2 Fast after the rebuild, slow on Thursday

Probably not. The rebuild also updates the statistics, and removes the old plans. By Thursday, many new orders have arrived that the statistics don't know, or a bad plan was saved. Test it: on Thursday, run only `UPDATE STATISTICS ... WITH FULLSCAN`. If the query is fast again, you need a daily update of the statistics, and no rebuild.

#### <a id="answer-8-1"></a>8.1 The filtered index and the parameter

If this page always shows the open orders, write the value directly into the query: `WHERE Status = 'Open'`. If the value really changes from call to call, add `OPTION (RECOMPILE)`. SQL Server then makes a new plan for each call, and can use the filtered index for `Open`.

#### <a id="answer-8-2"></a>8.2 The revenue of today

No. A columnstore index is for totals over many rows, and the orders of one day are a small range. A covering index on the date is enough, and it can seek:

```sql
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate) INCLUDE (Amount);
GO
SELECT SUM(Amount) AS Revenue
FROM   Orders
WHERE  OrderDate >= '2026-11-26' AND OrderDate < '2026-11-27';
```

```text
Logical reads: 5
```

If many users watch the dashboard, the application should also keep the result for a few seconds, instead of asking once for each user.

#### <a id="answer-9-1"></a>9.1 Fast yesterday, slow today

If the code is the same, something else has changed. I check in this order:

1. **The plan.** Query Store shows if the query has a new one since yesterday. If the old one was better, I force it as first aid.
2. **The parameters.** Perhaps the plan was made for a customer with very many orders.
3. **The data and the statistics.** A large import, or a new value.
4. **Waiting.** Perhaps the query does the same work, but waits for a lock of a new job.
5. **The environment.** An update of the server, a dropped index, or a changed setting.

#### <a id="answer-9-2"></a>9.2 Everything is slow

I don't start with a single query. I look at what the server is doing at this moment. `sys.dm_exec_requests` shows all running queries, their wait types and, in `blocking_session_id`, who blocks them.

- **Many sessions wait for the same one:** a long transaction blocks them. Often this session runs nothing now and has only left its transaction open. `sys.dm_exec_sessions` shows who it is. End it only after asking its owner.
- **The processor is at 100 percent:** Query Store and `sys.dm_exec_query_stats` show the queries that use most of it. Often it is one new plan.
- **Many wait for the disk:** probably large scans, or a backup or a maintenance job at the wrong time.
- **Nothing is running:** then the problem is in front of the database, for example in the application or in the network.

#### <a id="answer-9-3"></a>9.3 An update of one row needs 30 seconds

The plan is good, so the query is probably waiting. Usually another transaction has changed the same row, and hasn't finished yet. The wait type begins with `LCK_M_`. Find the blocking session, and make its transaction shorter. For example, the application shouldn't call a web service between `BEGIN TRANSACTION` and `COMMIT`. A slow trigger on the table is another possible reason.

#### <a id="answer-9-4"></a>9.4 Two updates of different orders

We tried it with two connections. The first one changes an order and leaves its transaction open. The second one changes another order:

```sql
UPDATE Orders SET Status = 'Shipped' WHERE OrderNumber = 'SO-0500000';
```

Without an index on `OrderNumber`, the second update waited until we stopped it. It has to look at every row to find its order, and so it also comes to the row that the first one has locked. With the index, it goes directly to its own row, and it was finished in a few milliseconds.

So a missing index doesn't only make a query slow, it also makes others wait. It is a common cause of **deadlocks**, too, where two transactions wait for each other and SQL Server ends one of them.

#### <a id="answer-10-1"></a>10.1 Delete many rows in small parts

One `DELETE` for all rows is one long transaction. It keeps its locks until the end, and others wait. It also makes the **transaction log** very large, the file in which SQL Server first writes every change. So we delete 2,000 rows at a time, until nothing is left:

```sql
SET NOCOUNT ON;
WHILE 1 = 1
BEGIN
    DELETE TOP (2000) FROM Orders WHERE OrderDate < '2025-02-01';
    IF @@ROWCOUNT = 0 BREAK;
END;
```

Each round is a short transaction of its own, so others can work between two rounds. Keep the parts small, because from about 5,000 locks on, SQL Server may lock the whole table. Create an index on the date if the condition doesn't find the old rows quickly. If you delete old months regularly, partitioning is better.

#### <a id="answer-10-2"></a>10.2 One slow query after the upgrade

First the users, and then the cause:

1. **First aid for this one query.** If Query Store has its old plan, force it. If not, a hint in Query Store can give this query the rules of the old version: `USE HINT('QUERY_OPTIMIZER_COMPATIBILITY_LEVEL_150')`. The other queries keep the advantages of the upgrade.
2. **Find the cause.** Compare the two plans. Usually, the new version expects a different number of rows for one step.
3. **Repair it** with a better index, new statistics or another way to write the query. Then remove the first aid.

Setting the compatibility level back for the whole database is the last way out, if many queries are slow.

#### <a id="answer-10-3"></a>10.3 A list of 40 slow queries

I don't start at the top of the list. I sort it by what matters:

- **What hurts the business?** A slow payment comes before a slow report for three people.
- **What costs the most in total?** Query Store shows it. A few queries usually cause most of the work.
- **What do they have in common?** One missing index or one habit of the application can be the cause of ten queries.

Then I fix two or three, with numbers before and after, so that the team sees the method. And I make sure that no new ones arrive.

## 12. More questions, in short

#### Indexes

- **What is the difference between a key and an index?** A key is a rule about the data, such as "this value is unique". An index is a structure for finding rows quickly.
- **What kinds of indexes are there?** Clustered and nonclustered. A nonclustered index can also be unique, composite, covering or filtered. Columnstore indexes are for reports, and there are special kinds, such as full-text, XML and spatial indexes, and hash indexes for tables in memory.
- **Is a clustered index stored on the disk in strict order?** No. The pages are linked in the order of the key, but a page can be anywhere in the file.
- **What do selectivity, density and depth mean?** Selectivity says how few of the rows a condition returns. An order number is very selective, and there an index helps most. Density is 1 divided by the number of different values. SQL Server estimates with it if it doesn't know the value (answer 5.1). Depth is the number of levels of the tree.
- **What happens if you disable an index?** For a nonclustered index, the definition stays, the data is removed, and `REBUILD` brings it back. If you disable the clustered index, the rows stay, but nobody can read them until you rebuild it.
- **What helps before a very large import?** Disable the nonclustered indexes, and rebuild them afterwards. This can be faster than updating them for every row.

#### Plans and statistics

- **What happens to a query before it runs?** SQL Server checks the text, finds the tables and columns, and looks for a saved plan. If there is none, the optimizer compares several plans and takes one with a low estimated cost.
- **How long does a plan stay in the cache?** Until the server restarts, the memory is needed, or the structure of a table, its indexes or its statistics change. `ALTER DATABASE SCOPED CONFIGURATION CLEAR PROCEDURE_CACHE` removes the plans of one database.
- **Why is the plan cache full of plans that were used only once?** The application puts the values into the text of the query, so each value makes a new plan. Use parameters. If you can't, the server setting `optimize for ad hoc workloads` saves the full plan only at the second run.
- **What is parallelism?** SQL Server divides a large query among several processors. The wait type `CXPACKET` belongs to it and isn't an error. `MAXDOP` limits the number of processors for one query, and `cost threshold for parallelism` says how expensive a query must be.
- **What does "Auto Update Statistics Asynchronously" do?** The query doesn't wait for the update of the statistics. It runs with the old ones, and the next queries get the new ones.
- **Temporary table or table variable for many rows?** A temporary table, because it has statistics. For a table variable, SQL Server often plans for only one row. Since version 2019, it knows the number of rows of the first run, but still nothing about the values.

#### Tools and hints

- **Which system views do you use?** `sys.dm_exec_requests` for what is running now, `sys.dm_exec_query_stats` for the queries in the plan cache, `sys.dm_os_wait_stats` for what the server waited for, and `sys.dm_db_index_usage_stats` for the indexes. They are called DMVs, dynamic management views.
- **Which other tools are there?** Extended Events records chosen events, such as slow queries, with little load. It replaces the old Profiler.
- **What is wrong with forcing an index with a hint?** It stays, even if a better index comes later. If somebody drops the index, the query fails.
- **How do you fix a plan if you can't change the query?** In Query Store: force an old plan, or since SQL Server 2022, add a hint with `sys.sp_query_store_set_hints`.
- **What is new in SQL Server 2025?** Several plans for a query with optional parameters (answer 6.1), and optimized locking: if you switch it on, large updates hold far fewer locks.
- **Tell me about a slow query that you fixed.** Prepare one real story with numbers: what the users noticed, how you found the query, what you changed and what you decided against, and the reads before and after. For a staff or lead position, add what you did so that it doesn't happen again.

## 13. Everything to remember

This is for the evening before the interview. If a point surprises you, go back to its chapter.

#### Indexes (chapters 1 to 3, 7 and 8)

- An index is a sorted structure, stored as a tree of 8 KB pages. A seek goes directly to the matching entries. A scan reads everything, which is right if the query needs a large part of the table.
- The clustered index is the table: its leaf pages contain the complete rows. There can be only one. A table without it is a heap.
- A nonclustered index contains its columns and the clustered key. If the query needs more, a key lookup gets each row from the clustered index. For many rows, a scan is cheaper than the lookups.
- A good clustered key always grows, is narrow and unique, and never changes. A random GUID is a bad one, mainly because of page splits.
- A covering index contains all columns that a query needs, so there are no lookups.
- A composite index is sorted by its first column, then by the second. First the columns with `=`, then the range or the sort, and the rest into `INCLUDE`.
- A condition is sargable if SQL Server can use it for a seek. Leave the column alone, and use the same type as the column.
- A filtered index contains only some of the rows. A columnstore index stores each column separately, for totals over many rows.
- Each index makes inserts, deletes and updates of its columns slower. `sys.dm_db_index_usage_stats` shows which ones are read.
- A rebuild creates the index again and updates its statistics. A reorganize only tidies up the pages. Before you rebuild, update only the statistics and measure, because often this is enough.

#### Plans and statistics (chapters 4 to 6)

- In a plan, look for the step that reads many rows and passes on only a few. Then compare the estimated with the actual rows.
- Nested Loops is for few rows and an index, Hash Match for many rows, and Merge Join for two sorted inputs.
- The optimizer estimates the number of rows from statistics. Old statistics can lead to bad plans, so update them after a large import.
- Parameter sniffing: SQL Server makes the plan for the values of the first call, and uses it for all others. It is a problem only if the values are very uneven.
- Against parameter sniffing: a covering index, `OPTION (RECOMPILE)`, or `OPTIMIZE FOR` a typical value.

#### Tuning (chapter 9)

- The method: find the query, check if it is working or waiting, read the actual plan, change one thing, and compare.
- Query Store shows which queries cost the most in total, and keeps their old plans.
- `NOLOCK` isn't tuning, because the result can be wrong.
- A missing index can also make others wait, because an update that reads every row meets the locks of the others.

#### Decisions (chapter 10)

- For each decision, name the options, the price and the way back.
- `ONLINE = ON` (Enterprise edition or Azure SQL) creates an index while others work, with short locks at the start and at the end.
- Partitioning is mainly for removing old data quickly, and not for faster queries.
- After an upgrade, keep the old compatibility level until Query Store has seen the normal work. Then raise it and compare.
- For reports next to the daily work, ask how old the numbers may be. Then choose between an index, stored totals, a read replica and a separate database.
- With several companies in one table, `TenantId` usually comes first in the indexes.

## Sources

### Where the questions come from

We read 44 pages, and 398 of their questions are about the topics of this book. These groups appeared on the most pages:

| Group | Pages | Chapter |
| --- | --- | --- |
| What an index is and how it works | 26 | 1 |
| Diagnosing and tuning a slow query | 25 | 9 |
| Clustered and nonclustered indexes, heaps | 25 | 1 |
| Execution plans and their operators | 20 | 4 |
| Statistics and row estimates | 15 | 5 |
| Fragmentation, rebuild, fill factor, page splits | 13 | 7 |
| Parameter sniffing | 13 | 6 |
| Cost of indexes, unused and missing indexes | 11 | 7 |
| Covering indexes and INCLUDE | 10 | 2 |
| Why an index is not used, sargable conditions | 9 | 3 |
| Column order and composite indexes | 8 | 2 |
| Hints and NOLOCK | 8 | 9 and 12 |
| Query Store, DMVs and wait statistics | 7 | 9 and 12 |
| Indexing large tables, online builds | 6 | 10 |
| Partitioned tables | 5 | 10 |
| Filtered indexes | 4 | 8 |
| Plan cache | 4 | 6 and 12 |
| Indexed views | 3 | 8 |
| Columnstore indexes | 3 | 8 |

The pages: [Adaface](https://www.adaface.com/blog/sql-server-interview-questions/), [AlgoMaster](https://algomaster.io/learn/sql-interview/exists-not-exists-in), [Brent Ozar](https://www.brentozar.com/archive/2015/03/five-interview-questions-to-ask-sql-server-developers/), [Built In](https://builtin.com/data-science/sql-interview-questions), [CodeWithHarry](https://www.codewithharry.com/tutorial/sql-interview-questions), [DataCamp](https://www.datacamp.com/blog/sql-server-interview-questions), [DEV, SQL Server 2025](https://dev.to/gowthampotureddi/sql-server-2025-interview-questions-whats-new-in-t-sql-performance-ai-features-3e87), [Edureka](https://www.edureka.co/blog/interview-questions/sql-server-interview-questions/), [GeeksforGeeks, SQL](https://www.geeksforgeeks.org/sql/sql-interview-questions/), [GeeksforGeeks, SQL Server](https://www.geeksforgeeks.org/sql/sql-server-interview-questions/), [Intellipaat](https://intellipaat.com/blog/interview-question/sql-server-interview-questions/), [InterviewBit](https://www.interviewbit.com/sql-server-interview-questions/), [jopr.org, .NET developers](https://jopr.org/blog/detail/part-7-sql-database-dotnet-interview-questions), [LearnSQL, SQL Server](https://learnsql.com/blog/sql-server-interview-questions/), [MSSQLTips, developers](https://www.mssqltips.com/sqlservertip/11486/sql-developer-interview-questions/), [PassDotNet](https://passdotnet.netlify.app/sql-interview-questions-for-dotnet-developers), [Red Gate](https://www.red-gate.com/simple-talk/opinion/career/sql-server-interview-questions-for-experienced-developers/), [roadmap.sh](https://roadmap.sh/questions/sql-queries), [Software Testing Help](https://www.softwaretestinghelp.com/sql-server-interview-question-for-testers/), [Toptal](https://www.toptal.com/sql/interview-questions), [WeCreateProblems](https://www.wecreateproblems.com/interview-questions/t-sql-interview-questions), [Data and AI Knowledge, indexes](https://dataandaiknowledge.blogspot.com/2015/08/sql-server-indexes-ques-ans.html), [Climb the Ladder, query performance](https://climbtheladder.com/sql-query-performance-tuning-interview-questions/), [Climb the Ladder, SQL Server performance](https://climbtheladder.com/sql-server-performance-tuning-interview-questions/), [Climb the Ladder, SQL tuning](https://climbtheladder.com/sql-tuning-interview-questions/), [Coddy, advanced](https://coddy.tech/interview-questions/sql/advanced), [CodeSignal](https://codesignal.com/learn/courses/ai-interviews-network-and-data-management/lessons/key-considerations-for-database-indexing), [Dataford](https://dataford.io/questions/explain-the-impact-on-performance-when-adding-multiple-indexes-to-a-database-table), [DbVisualizer](https://www.dbvis.com/thetable/top-sql-performance-tuning-interview-questions-and-answers/), [DEV, performance killers](https://dev.to/mashrulhaque/why-was-your-query-fast-yesterday-10-sql-server-performance-killers-4n0f), [InterviewPal](https://www.interviewpal.com/question/optimize-slow-sql), [MSSQLTips, performance tuning](https://www.mssqltips.com/sqlservertip/1429/sql-server-dba-performance-tuning-interview-questions/), [Red Gate, 14 indexing questions](https://www.red-gate.com/simple-talk/sql/performance/14-sql-server-indexing-questions-you-were-too-shy-to-ask/), [Red Gate, statistics](https://www.red-gate.com/simple-talk/?p=1583), [SolarWinds](https://www.solarwinds.com/blog/how-to-prepare-for-a-sql-server-dba-interview-and-questions), [SQLShack, 10 questions on indexes](https://www.sqlshack.com/top-10-questions-answers-sql-server-indexes/), [SQLShack, 25 questions on indexes](https://www.sqlshack.com/top-25-interview-questions-and-answers-about-sql-server-indexes/), [SQLShack, execution plans](https://www.sqlshack.com/sql-server-execution-plans-interview-questions/), [SQLServerCentral, covering index](https://www.sqlservercentral.com/editorials/interviews-covering-index), [SQLServerCentral, questions](https://www.sqlservercentral.com/blogs/interview-questions), [.NET and SQL Learning, common questions](https://taylorbobaylor.github.io/dotnet-sql-learning/interview-prep/common-questions), [techinterview.org, indexing](https://www.techinterview.org/post/3233463536/database-indexing-query-optimization/), [techinterview.org, query plans](https://www.techinterview.org/post/3233476166/reading-query-plans-slow-sql/), [WeCreateProblems, MS SQL](https://www.wecreateproblems.com/interview-questions/ms-sql-interview-questions).

Most of these pages are lists for all levels, and some of them were written for administrators. Pages that needed a login or refused the request are not included. The counts show what is asked often on such pages, and they don't promise what you will be asked. The answers were written for this book and not copied. Such lists rarely contain the questions for staff engineers and leads. The questions about an upgrade, about many companies in one table, and 10.2 and 10.3 were added without a source.

### Technical facts

[Index architecture and design guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-index-design-guide), [CREATE INDEX, with all limits](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-index-transact-sql), [Included columns](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-indexes-with-included-columns), [Filtered indexes](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-filtered-indexes), [Indexed views](https://learn.microsoft.com/en-us/sql/relational-databases/views/create-indexed-views), [Indexes on computed columns](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/indexes-on-computed-columns), [Heaps](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/heaps-tables-without-clustered-indexes), [Disabling an index](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/disable-indexes-and-constraints), [Primary and foreign keys](https://learn.microsoft.com/en-us/sql/relational-databases/tables/primary-and-foreign-key-constraints), [Missing index suggestions](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/tune-nonclustered-missing-index-suggestions), [How often an index is used](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-db-index-usage-stats-transact-sql), [How queries are processed, and the plan cache](https://learn.microsoft.com/en-us/sql/relational-databases/query-processing-architecture-guide), [Showing the actual execution plan](https://learn.microsoft.com/en-us/sql/relational-databases/performance/display-an-actual-execution-plan), [SET STATISTICS IO](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-statistics-io-transact-sql), [How joins are executed](https://learn.microsoft.com/en-us/sql/relational-databases/performance/joins), [Statistics](https://learn.microsoft.com/en-us/sql/relational-databases/statistics/statistics), [Several plans for one query](https://learn.microsoft.com/en-us/sql/relational-databases/performance/parameter-sensitive-plan-optimization), [Several plans for optional parameters](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optional-parameter-optimization), [Query Store](https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store), [Query Store hints](https://learn.microsoft.com/en-us/sql/relational-databases/performance/query-store-hints), [Intelligent query processing](https://learn.microsoft.com/en-us/sql/relational-databases/performance/intelligent-query-processing), [Wait types](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-os-wait-stats-transact-sql), [Slow queries: running or waiting](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/troubleshoot-slow-running-queries), [Index maintenance](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/reorganize-and-rebuild-indexes), [Fill factor](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/specify-fill-factor-for-an-index), [Online index operations](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/perform-index-operations-online), [Locks of online index operations](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/how-online-index-operations-work), [Compatibility level and Query Store](https://learn.microsoft.com/en-us/sql/database-engine/install-windows/change-the-database-compatibility-mode-and-use-the-query-store), [Query Store when you upgrade](https://learn.microsoft.com/en-us/sql/relational-databases/performance/query-store-usage-scenarios), [Many inserts into the last page](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/resolve-pagelatch-ex-contention), [Locks and row versions](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide), [Table variables](https://learn.microsoft.com/en-us/sql/t-sql/data-types/table-transact-sql), [Columnstore indexes](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/columnstore-indexes-overview), [Partitioned tables](https://learn.microsoft.com/en-us/sql/relational-databases/partitions/partitioned-tables-and-indexes), [Table hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table), [Which data type is converted](https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-type-precedence-transact-sql), [Parallelism](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/configure-the-max-degree-of-parallelism-server-configuration-option), [Optimize for ad hoc workloads](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/optimize-for-ad-hoc-workloads-server-configuration-option), [Editions of SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025), [What is new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025).

### How the queries were run

All queries ran on 27 December 2026 with SQL Server 2025 Express LocalDB (version 17.0.4025.3) on Windows, each chapter and each answer on fresh data. A script copied the queries, their results and their plans into the book. It printed the plans as text, and left out steps that only calculate a value. Each chapter had a test database of its own, which appears here under the name `InterviewShopLarge`.

The script `setup.sql` limits the database to one processor for each query, so that the plans are easy to read and the same everywhere.

The two updates of answer 9.4 ran in two connections, once without and once with the index.

Not tested: older versions, an upgrade, SQL Server under the load of many users, online index operations, optimized locking, partitioning, full-text indexes, and the code for .NET and EF Core. These parts rest on the documentation above and on common experience.

Left out on purpose: isolation levels, blocking and deadlocks in detail, backups and other administration, and memory-optimized tables, because they are subjects of their own. Also some details that lists for administrators ask for, such as `PAD_INDEX` and IAM pages.

Claude, an AI assistant, helped research and write this book.
