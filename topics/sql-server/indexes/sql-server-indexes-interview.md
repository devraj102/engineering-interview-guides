# SQL Server Indexes and Query Tuning

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

Everybody knows that an index makes a query faster. The interview gets difficult one step later: "Then why isn't it used?", "Which column comes first?", "It was fast yesterday. What do you check now?" This book is built around those follow-ups, with real execution plans and measured numbers.

<!-- toc -->

- [Try these first](#try-these-first)
- [How to use this book](#how-to-use-this-book)
- [1. How SQL Server finds a row](#1-how-sql-server-finds-a-row)
  - [1. What is an index, and why does it make a query faster?](#1-what-is-an-index-and-why-does-it-make-a-query-faster)
  - [2. What is the difference between a scan and a seek?](#2-what-is-the-difference-between-a-scan-and-a-seek)
  - [3. How do you measure whether a query got better?](#3-how-do-you-measure-whether-a-query-got-better)
  - [4. What does SQL Server do when a table has no index at all?](#4-what-does-sql-server-do-when-a-table-has-no-index-at-all)
- [2. The clustered index](#2-the-clustered-index)
  - [5. What is the difference between a clustered and a nonclustered index?](#5-what-is-the-difference-between-a-clustered-and-a-nonclustered-index)
  - [6. How do you choose the clustered key?](#6-how-do-you-choose-the-clustered-key)
  - [7. Is the primary key the same as the clustered index?](#7-is-the-primary-key-the-same-as-the-clustered-index)
- [3. Lookups and covering indexes](#3-lookups-and-covering-indexes)
  - [8. Why doesn't SQL Server use my index?](#8-why-doesnt-sql-server-use-my-index)
  - [9. What is a covering index?](#9-what-is-a-covering-index)
  - [10. What is a key lookup, and when is it a problem?](#10-what-is-a-key-lookup-and-when-is-it-a-problem)
- [4. The order of the columns](#4-the-order-of-the-columns)
  - [11. In which order do you put the columns of an index?](#11-in-which-order-do-you-put-the-columns-of-an-index)
  - [12. How does an index help ORDER BY?](#12-how-does-an-index-help-order-by)
  - [13. Should every foreign key have an index?](#13-should-every-foreign-key-have-an-index)
- [5. Conditions that can't use an index](#5-conditions-that-cant-use-an-index)
  - [14. What makes a condition sargable?](#14-what-makes-a-condition-sargable)
  - [15. A search by email address scans the index, although the column is indexed. Why?](#15-a-search-by-email-address-scans-the-index-although-the-column-is-indexed-why)
  - [16. Why can OR be a problem?](#16-why-can-or-be-a-problem)
- [6. Unique, filtered and view indexes](#6-unique-filtered-and-view-indexes)
  - [17. Which kinds of indexes does SQL Server have?](#17-which-kinds-of-indexes-does-sql-server-have)
  - [18. What is a filtered index, and when do you use one?](#18-what-is-a-filtered-index-and-when-do-you-use-one)
  - [19. What does a unique index give you besides the rule?](#19-what-does-a-unique-index-give-you-besides-the-rule)
  - [20. What is an indexed view?](#20-what-is-an-indexed-view)
- [7. Reading an execution plan](#7-reading-an-execution-plan)
  - [21. How do you read an execution plan?](#21-how-do-you-read-an-execution-plan)
  - [22. What are nested loops, hash join and merge join?](#22-what-are-nested-loops-hash-join-and-merge-join)
  - [23. What is a spill to tempdb?](#23-what-is-a-spill-to-tempdb)
  - [24. What does a parallel plan tell you?](#24-what-does-a-parallel-plan-tell-you)
- [8. Statistics and estimates](#8-statistics-and-estimates)
  - [25. What are statistics, and what does the optimizer do with them?](#25-what-are-statistics-and-what-does-the-optimizer-do-with-them)
  - [26. The query asks for today's orders, and the estimate is 1 row. Why?](#26-the-query-asks-for-todays-orders-and-the-estimate-is-1-row-why)
  - [27. The estimate is wrong, although the statistics are fresh. What else can it be?](#27-the-estimate-is-wrong-although-the-statistics-are-fresh-what-else-can-it-be)
- [9. Parameter sniffing](#9-parameter-sniffing)
  - [28. What is parameter sniffing?](#28-what-is-parameter-sniffing)
  - [29. How do you fix parameter sniffing?](#29-how-do-you-fix-parameter-sniffing)
  - [30. How do you make a search with optional filters fast?](#30-how-do-you-make-a-search-with-optional-filters-fast)
- [10. What an index costs](#10-what-an-index-costs)
  - [31. Why not put an index on every column?](#31-why-not-put-an-index-on-every-column)
  - [32. How do you find indexes that you can remove?](#32-how-do-you-find-indexes-that-you-can-remove)
  - [33. The plan suggests a missing index. Do you create it?](#33-the-plan-suggests-a-missing-index-do-you-create-it)
  - [34. What is fragmentation, and what do you do about it?](#34-what-is-fragmentation-and-what-do-you-do-about-it)
- [11. Finding the slow query](#11-finding-the-slow-query)
  - [35. Users say that the application is slow. What do you do first?](#35-users-say-that-the-application-is-slow-what-do-you-do-first)
  - [36. What do wait statistics tell you?](#36-what-do-wait-statistics-tell-you)
  - [37. What is Query Store, and how do you use it?](#37-what-is-query-store-and-how-do-you-use-it)
  - [38. The query is fast in Management Studio and slow in the application. Why?](#38-the-query-is-fast-in-management-studio-and-slow-in-the-application-why)
- [12. Tuning a query step by step](#12-tuning-a-query-step-by-step)
  - [39. How do you tune a slow query?](#39-how-do-you-tune-a-slow-query)
  - [40. How do you create an index on a huge table without stopping the shop?](#40-how-do-you-create-an-index-on-a-huge-table-without-stopping-the-shop)
- [13. Large tables: columnstore, partitions, compression](#13-large-tables-columnstore-partitions-compression)
  - [41. When do you use a columnstore index?](#41-when-do-you-use-a-columnstore-index)
  - [42. Does partitioning make queries faster?](#42-does-partitioning-make-queries-faster)
  - [43. What does data compression do?](#43-what-does-data-compression-do)
- [14. Quick answers to rarer questions](#14-quick-answers-to-rarer-questions)
  - [44. What are index hints, and when do you use them?](#44-what-are-index-hints-and-when-do-you-use-them)
  - [45. Why does the plan cache fill with plans that are used once?](#45-why-does-the-plan-cache-fill-with-plans-that-are-used-once)
  - [46. Which tools do you use to find and tune slow queries?](#46-which-tools-do-you-use-to-find-and-tune-slow-queries)
  - [47. What does NOLOCK have to do with tuning?](#47-what-does-nolock-have-to-do-with-tuning)
  - [48. How many files should tempdb have?](#48-how-many-files-should-tempdb-have)
  - [49. Which typical EF Core problems do you find by tuning SQL?](#49-which-typical-ef-core-problems-do-you-find-by-tuning-sql)
  - [50. Is Standard edition enough for good performance?](#50-is-standard-edition-enough-for-good-performance)
  - [51. What is new in SQL Server 2025 for tuning?](#51-what-is-new-in-sql-server-2025-for-tuning)
- [15. Practise: diagnose, design, decide](#15-practise-diagnose-design-decide)
- [16. The last day before the interview](#16-the-last-day-before-the-interview)
- [All the questions](#all-the-questions)
- [Sources](#sources)

<!-- /toc -->

## Try these first

These are the main questions. Answer each one aloud before you read anything, and mark how it went. Then read only where you were unsure or stuck.

<!-- main -->

- [1. What is an index, and why does it make a query faster?](#1-what-is-an-index-and-why-does-it-make-a-query-faster) <br>☐ easy ☐ unsure ☐ stuck
- [2. What is the difference between a scan and a seek?](#2-what-is-the-difference-between-a-scan-and-a-seek) <br>☐ easy ☐ unsure ☐ stuck
- [3. How do you measure whether a query got better?](#3-how-do-you-measure-whether-a-query-got-better) <br>☐ easy ☐ unsure ☐ stuck
- [5. What is the difference between a clustered and a nonclustered index?](#5-what-is-the-difference-between-a-clustered-and-a-nonclustered-index) <br>☐ easy ☐ unsure ☐ stuck
- [6. How do you choose the clustered key?](#6-how-do-you-choose-the-clustered-key) <br>☐ easy ☐ unsure ☐ stuck
- [8. Why doesn't SQL Server use my index?](#8-why-doesnt-sql-server-use-my-index) <br>☐ easy ☐ unsure ☐ stuck
- [9. What is a covering index?](#9-what-is-a-covering-index) <br>☐ easy ☐ unsure ☐ stuck
- [11. In which order do you put the columns of an index?](#11-in-which-order-do-you-put-the-columns-of-an-index) <br>☐ easy ☐ unsure ☐ stuck
- [12. How does an index help ORDER BY?](#12-how-does-an-index-help-order-by) <br>☐ easy ☐ unsure ☐ stuck
- [14. What makes a condition sargable?](#14-what-makes-a-condition-sargable) <br>☐ easy ☐ unsure ☐ stuck
- [15. A search by email address scans the index, although the column is indexed. Why?](#15-a-search-by-email-address-scans-the-index-although-the-column-is-indexed-why) <br>☐ easy ☐ unsure ☐ stuck
- [18. What is a filtered index, and when do you use one?](#18-what-is-a-filtered-index-and-when-do-you-use-one) <br>☐ easy ☐ unsure ☐ stuck
- [21. How do you read an execution plan?](#21-how-do-you-read-an-execution-plan) <br>☐ easy ☐ unsure ☐ stuck
- [22. What are nested loops, hash join and merge join?](#22-what-are-nested-loops-hash-join-and-merge-join) <br>☐ easy ☐ unsure ☐ stuck
- [25. What are statistics, and what does the optimizer do with them?](#25-what-are-statistics-and-what-does-the-optimizer-do-with-them) <br>☐ easy ☐ unsure ☐ stuck
- [26. The query asks for today's orders, and the estimate is 1 row. Why?](#26-the-query-asks-for-todays-orders-and-the-estimate-is-1-row-why) <br>☐ easy ☐ unsure ☐ stuck
- [28. What is parameter sniffing?](#28-what-is-parameter-sniffing) <br>☐ easy ☐ unsure ☐ stuck
- [29. How do you fix parameter sniffing?](#29-how-do-you-fix-parameter-sniffing) <br>☐ easy ☐ unsure ☐ stuck
- [30. How do you make a search with optional filters fast?](#30-how-do-you-make-a-search-with-optional-filters-fast) <br>☐ easy ☐ unsure ☐ stuck
- [31. Why not put an index on every column?](#31-why-not-put-an-index-on-every-column) <br>☐ easy ☐ unsure ☐ stuck
- [32. How do you find indexes that you can remove?](#32-how-do-you-find-indexes-that-you-can-remove) <br>☐ easy ☐ unsure ☐ stuck
- [33. The plan suggests a missing index. Do you create it?](#33-the-plan-suggests-a-missing-index-do-you-create-it) <br>☐ easy ☐ unsure ☐ stuck
- [34. What is fragmentation, and what do you do about it?](#34-what-is-fragmentation-and-what-do-you-do-about-it) <br>☐ easy ☐ unsure ☐ stuck
- [35. Users say that the application is slow. What do you do first?](#35-users-say-that-the-application-is-slow-what-do-you-do-first) <br>☐ easy ☐ unsure ☐ stuck
- [36. What do wait statistics tell you?](#36-what-do-wait-statistics-tell-you) <br>☐ easy ☐ unsure ☐ stuck
- [37. What is Query Store, and how do you use it?](#37-what-is-query-store-and-how-do-you-use-it) <br>☐ easy ☐ unsure ☐ stuck
- [38. The query is fast in Management Studio and slow in the application. Why?](#38-the-query-is-fast-in-management-studio-and-slow-in-the-application-why) <br>☐ easy ☐ unsure ☐ stuck
- [39. How do you tune a slow query?](#39-how-do-you-tune-a-slow-query) <br>☐ easy ☐ unsure ☐ stuck
- [42. Does partitioning make queries faster?](#42-does-partitioning-make-queries-faster) <br>☐ easy ☐ unsure ☐ stuck

<!-- /main -->

## How to use this book

### Where the questions come from

This book started with interview questions from 31 sources: lists on websites, articles, question collections on GitHub and public interview reports. Together they hold 451 questions about indexes, execution plans and slow queries. Many ask the same thing in other words, so they were put together by topic. The table shows in how many sources each topic appears.

| Topic | Sources out of 31 | Chapter |
| --- | --- | --- |
| "This query is slow. What do you do?" | 24 | 11, 12 |
| Execution plans, estimates and joins | 22 | 7 |
| Costs: writes, unused indexes, fragmentation, fill factor | 21 | 10 |
| Clustered indexes, primary keys and heaps | 15 | 2 |
| Statistics and selectivity | 14 | 8 |
| Nonclustered and covering indexes, lookups | 12 | 3 |
| Indexes on several columns, and their order | 11 | 4 |
| Parameter sniffing | 9 | 9 |
| Filtered, unique and view indexes | 8 | 6 |
| Waits, Query Store and other tools | 8 | 11 |
| Conditions that prevent a seek | 7 | 5 |
| Columnstore and partitions | 4 | 13 |

Read these numbers with care. Websites copy from each other, and nobody can promise you which questions will come. Two of the sources contain reports of real interviews. In those, the open question is typical: "How would you tune this query?" or "What would you do if users report slow queries?"

### How a chapter works

Each chapter first explains one idea, with a small query and its real plan. Then the interview starts. A numbered question comes with an answer that you can **say aloud** in about half a minute. After it come the follow-ups, and each one goes a little deeper than the last.

A star marks a main question. The three boxes below it are for your reviews: answer the question again after one day, after three days and after seven days, and tick the box when it came easily.

**If time is short,** do the main questions and then the cases in chapter 15. There you see a plan and say what is wrong before you read the solution, which is how interviewers like to test this subject. On the last day, use chapter 16.

This is the second of three books about SQL Server. The first one, [queries and stored procedures](../queries/sql-server-queries-interview.md), explains how to write the query. This one can be read without it. Locks and isolation levels appear here only where a slow query is really a waiting query.

### The large shop

The examples use an online shop with enough data to be slow. The file [shop-large.sql](shop-large.sql) creates it in about a minute, and it stands beside this book.

| Table | Rows | What to know |
| --- | --- | --- |
| `Customers` | 100,000 | Name, email address, city, country |
| `Products` | 1,000 | Name, category, price |
| `Orders` | 1,000,000 | Three years, 2023 to 2025: customer, date, status, amount, address |
| `OrderLines` | 2,500,000 | One to four lines for each order |

The data is uneven on purpose, because real data is. **Customer 1 is a wholesaler with 100,000 orders.** Customers 2 to 11 have 1,000 orders each. Everybody else has eight or nine. And of a million orders, only the newest 1,500 are still open.

At the start, each table has only the index of its primary key. Every example begins with this state, and the indexes that it needs are shown or named.

### How to read the plans

Management Studio draws a plan as a picture. In this book, a script prints the same information from the **actual plan** as text, because text is easier to compare:

```text
Operator                          Rows  Estimate  Pages
-------------------------------------------------------
Nested Loops (Inner Join)            8         9
  Index Seek  IX_Orders_Customer     8         9      3
            seek: CustomerId = 4711
  Key Lookup  PK_Orders              8         9     24
            executed 8 times
```

- Each line is an **operator**, one step of the work. The steps below it, moved to the right, deliver rows to it.
- **Rows** is what really came out, and **Estimate** is what the optimizer expected. Where an operator runs many times, both are totals.
- **Pages** counts the 8 KB pages that the operator read. It is the most important number in this book, and chapter 1 explains it.
- `seek` shows what was searched for directly. `filter` shows what was checked row by row, and `rows read` how many rows that took.

All queries run on one processor, so that the plans stay short.

## 1. How SQL Server finds a row

*Asked in 15 of the 31 sources*

Imagine an office with a **clerk** and a box with a million order cards. You don't fetch cards yourself. You write a slip that says what you want, and the clerk decides how to get it.

The clerk never takes a single card out of the box. The cards lie in **bundles** of about 90, and the clerk always lifts a whole bundle onto the desk. In SQL Server, the bundle is a **page** of 8 KB, and one lift is a **logical read**.

Now you ask for the orders of customer 4711. The box is sorted by order number, which doesn't help at all:

```sql
SELECT OrderId, OrderDate, Amount
FROM Orders
WHERE CustomerId = 4711;
```

**Predict.** The customer has eight orders. How many bundles does the clerk lift?

```text
Operator                         Rows  Estimate   Pages
-------------------------------------------------------
Clustered Index Scan  PK_Orders     8         9  10,983
        filter: CustomerId=@1
        rows read: 1,000,000
missing index (100%): Orders (CustomerId)
```

All of them. The clerk read a million cards to find eight. This is a **scan**.

So we give the clerk a small **register**: a list of all orders, sorted by customer, with the order number beside each entry. That is an index.

```sql
CREATE INDEX IX_Orders_Customer ON Orders (CustomerId);
```

```text
Operator                          Rows  Estimate  Pages
-------------------------------------------------------
Nested Loops (Inner Join)            8         9
  Index Seek  IX_Orders_Customer     8         9      3
            seek: CustomerId = 4711
  Key Lookup  PK_Orders              8         9     24
            executed 8 times
```

27 pages instead of 10,983. The clerk opened the register at customer 4711 with 3 lifts, which is called a **seek**. The register gave eight order numbers, and for each one the clerk fetched the full card from the box, with 3 lifts each.

This picture stays with us through the whole book:

| In the office | In SQL Server |
| --- | --- |
| A bundle of cards | A page of 8 KB |
| Lifting a bundle onto the desk | A logical read |
| The box, sorted by order number | The clustered index, which is the table itself |
| A register, sorted by something else | A nonclustered index |
| Going from the register to the box | A key lookup |
| The note on the lid: "about 9 orders per customer" | Statistics |
| The clerk's plan for the work | The execution plan |
| The drawer with old plans | The plan cache |

### Why three lifts are enough

An index is a **B-tree**. At the top is one page that says which page to open next, and it leads to the next level, until the **leaf level** at the bottom, where the entries are. This is what the two indexes look like inside:

```text
name                Level  Pages  Records
------------------  -----  -----  -------
PK_Orders               2      1       18
PK_Orders               1     18    10963
PK_Orders               0  10963  1000000
IX_Orders_Customer      2      1        4
IX_Orders_Customer      1      4     1731
IX_Orders_Customer      0   1731  1000000
```

![The register as a tree of three levels, and the way from its lowest level to the box](images/index-tree.svg)

*From the top of the tree to a leaf, the clerk opens three pages. It doesn't matter whether customer 5 or customer 99,000 is wanted.*

Each page of the upper levels points to several hundred pages below it. So a fourth level is needed only when this table becomes dozens of times larger, and a seek in a table with a billion rows often costs only four or five reads.

The picture has a limit. A clerk who lifts 10,000 bundles needs a day, but SQL Server reads them from memory in a moment. In a test, the scan took 57 to 62 ms and the seek less than 5 ms. A slow query is often a scan that is harmless once and terrible a hundred times per second.

**Remember:** SQL Server reads whole pages. An index is worth its price when it lets a query read fewer of them.

### 1. What is an index, and why does it make a query faster?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** An index is a sorted copy of some columns, built as a B-tree, and each entry leads to the full row. Without one, SQL Server has to read the whole table to find a few rows. With one, it goes from the root to the right leaf page in a few reads. The price is extra space, and extra work for every insert, update and delete.

**"Why a tree, and not a sorted list?"**

In a sorted list of 1,731 pages, a search by halves needs about eleven reads. The tree needs three, because one page holds hundreds of signposts instead of one comparison. It also grows well: when a page is full, it's split, and the rest of the index stays where it is.

**"And why not a hash table? That finds a key with one step."**

For "equal to", a hash is fine. But it has no order, so it can't answer "all orders since Monday", "the newest ten" or "names that start with A". A B-tree can do all of these. SQL Server offers hash indexes only for memory-optimized tables.

**"What do the leaf pages know about each other?"**

Each leaf page points to the one before and the one after it. So after a seek to the first match, the clerk just turns the page until the condition is no longer true. This is a **range scan**, and the plan still calls it a seek:

```sql
SELECT * FROM Orders WHERE OrderId BETWEEN 500001 AND 501000;
```

```text
Operator                          Rows  Estimate  Pages
-------------------------------------------------------
Clustered Index Seek  PK_Orders  1,000     1,000     15
        seek: OrderId >= @1 and OrderId <= @2
```

A thousand rows with 15 reads, because they lie side by side.

### 2. What is the difference between a scan and a seek?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A scan reads an index or a table from one end, and checks the rows one by one. A seek goes through the tree directly to a start point and reads only from there. A seek is usually better for a few rows. But a scan isn't an error: if a query needs a large part of the table, one scan is cheaper than many seeks.

**"So your goal is a plan without scans?"**

No. My goal is few reads for the rows that the query really needs. A scan of a table with ten pages is perfect. And a seek can be terrible, if it runs 100,000 times, or if it reads half of the index and throws most of it away.

**"How can a seek read half of the index?"**

The seek uses only the part of the condition that fits the sort order. The rest is checked row by row. The plan shows it as a second condition, called **predicate**, beside the **seek predicate**. Chapter 4 has an example that reads 328,103 rows and keeps 6,522.

**"Does a scan always read everything?"**

No. With `TOP (10)` or `EXISTS`, it stops as soon as it has enough rows. So I look at how many rows were really read, whatever the operator is called.

### 3. How do you measure whether a query got better?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I compare logical reads first, because they stay nearly the same on every run and every machine, if the data and the plan are the same. `SET STATISTICS IO` and the actual plan show them. Then I look at CPU time and duration, over several runs. Time alone misleads, because it depends on the cache, on other users and on waiting.

**"Why logical and not physical reads?"**

A physical read happens only when the page isn't in memory yet. The first run after a restart has many, and the second has none, although nothing got better. Logical reads count each access to a page, no matter where it was.

**"Can a query have few reads and still be slow?"**

Yes. It can use a lot of CPU for sorting, for text functions or for parsing JSON. It can wait for a lock. Or the application takes the rows too slowly. So reads tell me a lot about access to data, and the waits in chapter 11 tell me the rest.

**"Is a query with 30 times fewer reads also 30 times faster?"**

Not necessarily. In a test, a query with 300,000 reads took 140 to 145 ms, and another plan with 10,983 reads took 66 to 71 ms for the same rows. The many reads hit the same pages in memory again and again. But they cost CPU, and on a busy server or with a table that doesn't fit into memory, the difference grows. So I report both numbers.

### 4. What does SQL Server do when a table has no index at all?

**Say this:** Then the table is a heap: the rows lie where there was space, in no order. Every search is a table scan. Updates that make a row longer can move it, and the old place keeps a pointer to the new one, a forwarded record. A heap can be fine for loading data that is read once, but a table that people search should have a clustered index.

**"How bad are forwarded records?"**

In a test, 50,000 short notes were updated to a longer text. The table then had 2,146 pages, but reading it took 50,379 page reads, because 48,233 rows were reached through a pointer. After `ALTER TABLE ... REBUILD`, it was 2,000.

**"When would you choose a heap on purpose?"**

For a staging table: I load millions of rows, read them all once, and empty the table. Nothing has to be sorted while loading. As soon as somebody searches, updates or deletes single rows, I want a clustered index.

## 2. The clustered index

*Clustered indexes, keys or heaps were asked about in 15 of the 31 sources*

The box of order cards is sorted by order number. This isn't a list *about* the cards. The cards themselves stand in this order. That is the **clustered index**: its leaf level *is* the table.

A box can be sorted in only one way, so a table has at most one clustered index. All other indexes are registers beside it.

There is a second effect that many people miss. How does a register say where the card is? It holds the **clustered key**, here the order number. So whatever you choose as the clustered key is copied into every other index of the table.

In a test, two tables held the same million rows. One had an `int` as its clustered key and the other a GUID, a `uniqueidentifier` of 16 bytes:

| Clustered key | Table, in pages | Index on one `int` column, in pages |
| --- | --- | --- |
| `int`, 4 bytes | 3,600 | 1,738 |
| GUID, 16 bytes | 5,112 | 3,231 |

The second index is on the same column in both tables. It is nearly twice as large, only because each entry carries the longer key.

**Remember:** The clustered index is the table. Its key is repeated in every nonclustered index, so keep it short, unique and unchanging.

### 5. What is the difference between a clustered and a nonclustered index?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A clustered index decides the order of the table, and its leaf pages hold the complete rows. So there can be only one. A nonclustered index is a separate structure with some columns, and each entry holds the clustered key, which leads to the row. If the query needs a column that isn't in the nonclustered index, SQL Server does a key lookup in the clustered index.

**"Are the rows really stored in this order on the disk?"**

In logical order, yes: the pages are linked one after the other. Their place in the file can differ, because a split page gets a new page wherever there is space. And inside a page, a small table at the end of the page keeps the order, so the rows themselves can lie in any position. That's why a query without `ORDER BY` has no guaranteed order.

**"What does a nonclustered index hold if the table is a heap?"**

A row identifier: file, page and slot. Then the lookup is called RID Lookup. It needs only one read instead of three, but a row that moved leaves a forwarded record behind.

**"Which one is faster?"**

It depends on the question. For whole rows in the order of its key, the clustered index is best, because nothing has to be looked up. For a few narrow columns, a nonclustered index is faster, because far more entries fit on a page. Here, a page of the table holds about 90 orders, and a page of the index on `CustomerId` about 580.

### 6. How do you choose the clustered key?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I want a key that is narrow, unique, never changes and grows with each new row. Narrow, because it's copied into all other indexes. Unique, because otherwise SQL Server adds a hidden number to duplicates. Unchanging, because a change moves the row and touches every index. Growing, so that new rows go to the end and don't split pages in the middle. An `int` or `bigint` from an identity or a sequence has all four.

**"What exactly happens with a random GUID as the key?"**

Each new row belongs somewhere in the middle. If the page there is full, SQL Server moves half of its rows to a new page. This is a **page split**. In a test, 200,000 rows were inserted one by one:

```text
TableName  Pages  PercentFull  Fragmentation
---------  -----  -----------  -------------
ByNumber    2817         99.1            0.4
BySeqGuid   3125         98.8            0.6
ByGuid      4534         68.1           99.3
```

The random GUID left the pages only two thirds full. So the table is 45 percent larger than with a sequential GUID, and every scan reads that much more. `Fragmentation` says how many pages no longer follow each other in the file.

**"Our architecture needs GUIDs, because the application creates the IDs. What do you do?"**

I separate the two jobs. The GUID can stay the primary key, as a *nonclustered* one, and the clustered key is a growing `bigint`. Or the application creates GUIDs that grow with time. Then I check that they also grow in SQL Server's order, because `uniqueidentifier` compares the last six bytes first. Version 7 of the standard puts the time at the beginning, so it doesn't sort by time there.

**"You inherit a table of 500 GB that is clustered on a random GUID. Do you change it?"**

Not only because the rule says so. I measure first: the page density, the waits, and how much memory the table takes. Often it's enough that the application creates growing GUIDs from now on, or that one rebuild with a lower fill factor gives the pages some space. If I really change the key, it's a project. All other indexes are rebuilt, it needs a lot of free space and log, and I need a way back. I'd build the new table beside the old one, copy in portions, keep both equal, and then switch.

**"Is a growing key always best?"**

There's a case where it hurts: many sessions insert at the same moment, and all of them want the last page. They then wait with `PAGELATCH_EX`. Since SQL Server 2019, the option `OPTIMIZE_FOR_SEQUENTIAL_KEY` has helped with this. I'd use it only after I've seen this wait.

### 7. Is the primary key the same as the clustered index?

**Say this:** No. The primary key is a rule: unique and not NULL. The clustered index is a way to store the table. SQL Server makes the primary key clustered by default, and that's why people mix them up. I can declare it `NONCLUSTERED` and cluster the table by another column.

**"When would you do that?"**

When nearly all queries read a range of something else. Order lines are the classic example: they're always read together with their order. So the key `(OrderId, LineNumber)` keeps the lines of one order side by side, and three or four reads bring all of them. A separate `OrderLineId` as the clustered key would scatter them.

**"Could you cluster the orders by date?"**

Yes, and reports for a month would then read neighbouring pages. But the date isn't unique, so SQL Server adds four hidden bytes to repeated values. I'd rather use `(OrderDate, OrderId)`. The key becomes wider, and every other index pays for it. So I'd do it only if ranges of dates really dominate, and I'd compare it with a covering index first.

**"What happens to the other indexes if you change the clustered index?"**

All of them must be rebuilt, because each entry holds the old key. On a large table that means hours of work, a full log and a lot of space. That's why this decision deserves thought when the table is created.

## 3. Lookups and covering indexes

*Nonclustered and covering indexes were asked about in 12 of the 31 sources*

The register for customers is ready. With it, the clerk needed 27 lifts for the eight orders of customer 4711. What about a customer with more orders?

```sql
SELECT OrderId, OrderDate, Amount FROM Orders WHERE CustomerId = 2;
```

```text
Operator                           Rows  Estimate  Pages
--------------------------------------------------------
Nested Loops (Inner Join)         1,000     1,000
  Index Seek  IX_Orders_Customer  1,000     1,000      5
            seek: CustomerId = 2
  Key Lookup  PK_Orders           1,000     1,000  2,858
            executed 1,000 times
```

A thousand orders mean a thousand walks to the box. The register itself cost 5 reads, and the **key lookups** cost 2,858. Now customer 1, the wholesaler with 100,000 orders:

```sql
SELECT OrderId, OrderDate, Amount FROM Orders WHERE CustomerId = 1;
```

**Predict.** The index is still there. Does the clerk use it?

```text
Operator                            Rows  Estimate   Pages
----------------------------------------------------------
Clustered Index Scan  PK_Orders  100,000   100,000  10,983
        filter: CustomerId=1
        rows read: 1,000,000
```

No. The optimizer ignored the index and read the whole table. Was that right? We can force it to use the index and see:

```sql
SELECT OrderId, OrderDate, Amount
FROM Orders WITH (INDEX (IX_Orders_Customer))
WHERE CustomerId = 1;
```

```text
Operator                             Rows  Estimate    Pages
------------------------------------------------------------
Nested Loops (Inner Join)         100,000   100,000
  Index Seek  IX_Orders_Customer  100,000   100,000      177
            seek: CustomerId = 1
  Key Lookup  PK_Orders           100,000   100,000  287,482
            executed 100,000 times
```

287,482 reads instead of 10,983. The optimizer was right. If you need every tenth card, it's better to go through the box once than to walk there 100,000 times.

The point where the plan changes is called the **tipping point**, and it comes much earlier than most people expect. With a range of dates, the optimizer changed from lookups to a scan at about 1,600 orders. That is less than 0.2 percent of the table.

### Save the walk

The query needs three columns: `OrderId`, `OrderDate` and `Amount`. What if they stand in the register?

```sql
CREATE INDEX IX_Orders_Customer ON Orders (CustomerId)
    INCLUDE (OrderDate, Amount);
```

```text
Operator                           Rows  Estimate  Pages
--------------------------------------------------------
Index Seek  IX_Orders_Customer  100,000   100,000    387
        seek: CustomerId = @1
```

387 reads for the 100,000 orders of the wholesaler, and no lookup at all. Here, this took 12 to 16 ms, while the scan took 66 to 71 ms. An index that holds everything a query needs is a **covering index** for this query. `OrderId` needs no mention, because the clustered key is always there.

**Remember:** The seek is cheap and the lookups are expensive. Either the query finds few rows, or the index should cover it.

### 8. Why doesn't SQL Server use my index?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The most common reason is that it's more expensive. If the index doesn't cover the query, each row costs a lookup of about three reads, and beyond a small part of the table a scan is cheaper. The other reasons are a condition that can't be used for a seek, for example a function around the column, a first column of the index that isn't in the condition, and wrong estimates. The plan tells me which one it is.

**"How do you find out which one?"**

I force the index once with a hint, only for the test, and compare the reads. If they go up, the optimizer was right, and I should cover the query or accept the scan. If they go down, I look for the wrong estimate. If the hint gives a scan of the index instead of a seek, the condition doesn't fit the index.

**"Then why not leave the hint in?"**

It freezes today's decision. For customer 4711 it's perfect, and for customer 1 it's a disaster. When the data changes, or somebody drops the index, the hint gives a bad plan or an error. I use it as a tool for diagnosis.

**"Why does the tipping point come so early?"**

Each lookup is its own way through the tree, about three reads, and it goes to pages all over the table. A scan reads each page once, in order, and brings about 90 rows with it. Here, 1,600 lookups cost about 4,800 reads, but the optimizer also weighs that random reads are slower than reading in sequence. Its model still assumes a disk, even if everything is in memory.

### 9. What is a covering index?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It's an index that contains all the columns a certain query needs, so SQL Server doesn't have to go to the table. It isn't a type of its own, because an index covers one query and not another. The columns that I search and sort by go into the key, and those that are only returned go into `INCLUDE`.

**"What is the difference between a key column and an included column?"**

Key columns are sorted and stand on all levels of the tree. Included columns stand only on the leaf pages, without any order. So I can't seek or sort by an included column. In exchange, the upper levels stay small, and included columns don't count towards the limits of the key: 32 columns, and [1,700 bytes for a nonclustered index](https://learn.microsoft.com/en-us/sql/sql-server/maximum-capacity-specifications-for-sql-server).

**"Then I include all columns, and every query is covered. Good idea?"**

No. That's a second copy of the table. Every change is written twice, the index fills the memory, and fewer entries fit on a page. I include a few narrow columns for a query that runs often. For one that runs twice a day, a lookup or a scan is fine.

**"And what does SELECT * do to a covering index?"**

It makes it useless, because no sensible index holds all columns. When a developer adds one column to the `SELECT` list, the plan for the wholesaler changes from 387 reads to a full scan. So I ask for the columns that I need, also in EF Core, with a projection by `Select`.

### 10. What is a key lookup, and when is it a problem?

**Say this:** SQL Server found the row in a nonclustered index and needs a column that isn't there, so it goes through the clustered index to fetch it. For ten rows, that's nothing. It becomes a problem when it runs thousands of times, and especially when the optimizer expected only a few.

**"You see a lookup that takes 95 percent of the cost. What do you do?"**

I look at the real number of executions first, because the percentage is an estimate. If it runs often, I see which columns it fetches: the plan lists them as the output list. If they are few and narrow, I include them. If the lookup only checks a condition, I put that column into the index, and most lookups disappear.

**"Can a lookup cause a deadlock?"**

Yes. A reader holds the row in the nonclustered index and wants the row in the clustered index. A writer changes the row in the clustered index first and then wants the nonclustered index. Each waits for the other. A covering index removes the second step of the reader, so it can also solve such a deadlock.

## 4. The order of the columns

*Asked in 11 of the 31 sources*

A phone book is sorted by last name, and then by first name. You find "Smith, John" at once. But try to find everybody called John: the phone book is no help, because the Johns stand on every page.

An index on several columns works the same way. It's sorted by the first column, and only *within* equal values by the second.

```sql
CREATE INDEX IX_Orders_Customer_Date ON Orders (CustomerId, OrderDate);
```

```sql
SELECT OrderId FROM Orders
WHERE CustomerId = 2 AND OrderDate >= '2025-12-01';
```

```text
Operator                             Rows  Estimate  Pages
----------------------------------------------------------
Index Seek  IX_Orders_Customer_Date    21       144      3
        seek: CustomerId = @1 and OrderDate >= @2
```

```sql
SELECT OrderId FROM Orders
WHERE OrderDate >= '2025-12-20';
```

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Index Scan  IX_Orders_Customer_Date  3,643     3,388  2,729
        filter: OrderDate>=@1
        rows read: 1,000,000
```

The first query seeks: open the register at customer 2, and go to December 2025. The second query has no customer, so the clerk reads the whole register, a million rows. That's still less than the table, because the register is thinner.

### Equality first, then the range

Now both columns are in the condition: cancelled orders since January 2025. Which one should come first?

![Two registers with the same entries: sorted by status and date, the wanted rows lie together. Sorted by date and status, they are scattered](images/column-order.svg)

*The same entries in two orders. On the left, the wanted entries form one block. On the right, the clerk must check all entries of the period.*

**Predict.** One year is a third of the orders. How many reads does each index need?

`(OrderDate, Status)`, the date first:

```text
Operator                               Rows  Estimate  Pages
------------------------------------------------------------
Index Seek  IX_Date_Status on Orders  6,522    11,433  1,189
        seek: OrderDate >= '2025-01-01' and Status >= 'Cancelled'
        filter: Status='Cancelled'
        rows read: 328,103
```

`(Status, OrderDate)`, the status first:

```text
Operator                               Rows  Estimate  Pages
------------------------------------------------------------
Index Seek  IX_Status_Date on Orders  6,522    11,433     29
        seek: Status = 'Cancelled' and OrderDate >= '2025-01-01'
```

Both plans say "Index Seek", and one reads forty times more pages. With the date first, the seek finds the start of the year, and then the statuses are mixed. So the clerk reads 328,103 entries and keeps 6,522.

**Remember:** First the columns that are compared with `=`, then the one for the range or the sort. After a range, the order of the next column is lost.

### 11. In which order do you put the columns of an index?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** First the columns that are compared for equality, then the column for the range or for `ORDER BY`, and everything that is only returned goes into `INCLUDE`. Among the equality columns, I start with the one that other queries use alone, because the index also serves them. The order follows from the queries, not from the table.

**"I learned that the most selective column must come first. Is that wrong?"**

For two equality conditions, it makes no difference to the seek. In a test, `CustomerId = 4711 AND Status = 'Shipped'` needed 3 reads with either order, although one column has a hundred thousand values and the other only three. The seek goes to the combination of both. Microsoft's guide still recommends ordering by distinctness after the columns with `=` and ranges. That's sensible when it serves other queries, and the histogram exists only for the first column. But "selective first" is harmful when it puts a range in front of an equality.

**"The condition is WHERE OrderDate >= @from AND Amount >= @min. Two ranges. What now?"**

Only one of them can limit the seek, and the other is checked row by row. I put the column first that leaves fewer rows. In a test with orders since December and amounts from 490, both orders were similar: 75 and 66 reads. If neither is good enough, I ask whether one of them can become an equality, for example a filtered index for a fixed limit.

**"Which queries does an index on (A, B, C) serve?"**

Seeks on A, on A and B, and on all three. Also A with a sort by B. For A and C, it seeks on A and checks C on the rows it finds. For B alone or C alone, there's only a scan. So an index on `(A)` is usually unnecessary beside `(A, B, C)`.

### 12. How does an index help ORDER BY?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The entries are already sorted. If the index starts with the columns that are fixed by `=`, followed by the sort columns, SQL Server reads the rows in the right order and doesn't need a sort. With `TOP`, the gain is huge, because it can stop after the first rows. A sort needs all rows before it can return the first one.

The ten newest orders of the wholesaler, with an index only on `CustomerId`:

```text
Operator                              Rows  Estimate   Pages
------------------------------------------------------------
Sort (TopN Sort)                        10        10       0
  Clustered Index Scan  PK_Orders  100,000   100,000  10,983
            filter: CustomerId=1
            rows read: 1,000,000
```

And with an index on `(CustomerId, OrderDate DESC) INCLUDE (Amount)`:

```text
Operator                               Rows  Estimate  Pages
------------------------------------------------------------
Top                                      10        10
  Index Seek  IX_Orders_Customer_Date    10        10      3
            seek: CustomerId = 1
```

3 reads instead of 10,983.

**"You wrote DESC in the index. Is that necessary?"**

Not here. SQL Server can read an index in both directions, so for one sort column, ascending is just as good. It matters when a query sorts by two columns in different directions, such as `ORDER BY OrderDate DESC, Amount ASC`. Then the index must have the same pattern or exactly the opposite one.

**"What if I ask for two customers, with IN (1, 2)?"**

Then the sorted order is gone. The orders of each customer are sorted, but the newest ten of both together must be found by a sort:

```text
Operator                                  Rows  Estimate  Pages
---------------------------------------------------------------
Sort (TopN Sort)                            10        10      0
  Index Seek  IX_Orders_Customer_Date  101,000   101,000    395
            seek: CustomerId = 1
            seek: CustomerId = 2
```

It read all 101,000 entries for ten rows. If this query is important, I ask for the ten newest of *each* customer with `CROSS APPLY`, and sort those twenty.

**"And after a range? WHERE CustomerId = 1 AND Amount > 400 ORDER BY OrderDate?"**

An index on `(CustomerId, Amount, OrderDate)` finds the rows, but they're sorted by amount, so a sort is needed. With `(CustomerId, OrderDate) INCLUDE (Amount)`, there's no sort, and the amount is checked on the way. For the first ten rows, the second one is usually better, because it can stop early. For the full list, it depends on how many rows the amount removes, so I test both.

**"How do you make paging fast, when page 500 is slow?"**

`OFFSET` reads and throws away all rows before the page. In a test, 20 orders after the first 900,000 cost 9,888 reads. If the application remembers the last key and asks for `WHERE OrderId > @last ORDER BY OrderId`, the seek starts at the right place, and the same 20 orders cost 4. The price is that a user can only go to the next page and not jump to page 500.

**"The list is sorted by date, and several orders can have the same date. Does it still work?"**

Only with a second, unique column. I sort by `OrderDate DESC, OrderId DESC` and remember both values of the last row. The condition is `OrderDate < @date OR (OrderDate = @date AND OrderId < @id)`, and the index has the same two columns. For 20 orders in the middle of the table, that was a seek with 6 reads. Without the second column, orders at the border of two pages are skipped or shown twice.

### 13. Should every foreign key have an index?

**Say this:** Nearly always. SQL Server doesn't create one by itself. It helps joins from the parent to its children, such as all lines of a product. And when a parent row is deleted, SQL Server must check that no child is left, which without an index means a scan of the child table for each delete. In a test, deleting one customer read 10,983 pages of orders, and with an index only 3.

The open orders that contain product 77, without an index on `OrderLines.ProductId`:

```text
Operator                                Rows  Estimate   Pages
--------------------------------------------------------------
Nested Loops (Inner Join)                  4         5
  Clustered Index Scan  PK_OrderLines  2,000     1,832  10,530
            filter: l.ProductId=77
            rows read: 2,500,000
  Clustered Index Seek  PK_Orders          4     1,832   5,732
            seek: OrderId = l.OrderId
            filter: o.Status='Open'
            rows read: 2,000
            executed 2,000 times
missing index (68%): OrderLines (ProductId)
```

The scan of 2.5 million lines goes away with the index:

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Nested Loops (Inner Join)                4         7
  Index Seek  IX_OrderLines_Product  2,000     2,429      8
            seek: ProductId = 77
  Clustered Index Seek  PK_Orders        4     2,429  5,732
            seek: OrderId = l.OrderId
            filter: o.Status='Open'
            rows read: 2,000
            executed 2,000 times
```

**"When would you leave it out?"**

If the child table is tiny, or if parents are never deleted and nobody asks from the parent's side. A column like `StatusId` with four values is a typical example. Then the index would only cost something.

**"The second plan still reads 5,732 pages of orders to find four open ones. Can you do better?"**

Yes, with an index for the other side as well. The database has only 1,500 open orders. With a filtered index on them, SQL Server read two small indexes and compared the order numbers, 15 reads altogether:

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Hash Match (Inner Join)                  4         4      0
  Index Scan  IX_Orders_Open         1,500     1,500      7
  Index Seek  IX_OrderLines_Product  2,000     2,429      8
            seek: ProductId = 77
```

Both indexes contain the order number, because it's the key of the orders and a part of the clustered key of the lines. So the clerk doesn't need the box at all.

## 5. Conditions that can't use an index

*Asked in 7 of the 31 sources*

The register is sorted by order date. Your slip says: "All orders whose date, after you've calculated the year and the month, gives 2025 and 12." The clerk has no choice. For each of a million entries, the year must be calculated first.

```sql
CREATE INDEX IX_Orders_Date ON Orders (OrderDate);
```

```sql
SELECT COUNT(*) FROM Orders
WHERE YEAR(OrderDate) = 2025 AND MONTH(OrderDate) = 12;
```

```text
Operator                          Rows  Estimate  Pages
-------------------------------------------------------
Compute Scalar                       -         1
  Stream Aggregate                   1         1
    Index Scan  IX_Orders_Date  21,107    41,667  2,236
                filter: datepart(year,OrderDate)=2025 and
          datepart(month,OrderDate)=12
                rows read: 1,000,000
```

```sql
SELECT COUNT(*) FROM Orders
WHERE OrderDate >= '2025-12-01' AND OrderDate < '2026-01-01';
```

```text
Operator                          Rows  Estimate  Pages
-------------------------------------------------------
Compute Scalar                       -         1
  Stream Aggregate                   1         1
    Index Seek  IX_Orders_Date  21,107    21,108     51
                seek: OrderDate >= @1 and OrderDate < @2
```

The same question and the same index, but 51 reads instead of 2,236. The second version compares the **column itself** with fixed values, and the register is sorted by exactly that.

A condition that can be used for a seek is called **sargable**, from "search argument". Notice the estimate as well. With the functions, the optimizer guessed 41,667 rows. With the range, it expected 21,108, and 21,107 came.

| Instead of | Write |
| --- | --- |
| `YEAR(OrderDate) = 2025` | `OrderDate >= '2025-01-01' AND OrderDate < '2026-01-01'` |
| `DATEADD(day, 30, OrderDate) > @now` | `OrderDate > DATEADD(day, -30, @now)` |
| `Amount * 1.2 > 100` | `Amount > 100 / 1.2` |
| `ISNULL(Status, '') = 'Open'` | `Status = 'Open'` |
| `LEFT(Email, 4) = 'user'` | `Email LIKE 'user%'` |
| `Email LIKE '%@example.com'` | A computed column with the domain, and an index on it |

**Remember:** Leave the column alone, and do the calculation on the other side.

### 14. What makes a condition sargable?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It compares the bare column with a value: `=`, a range, `IN`, or `LIKE` with a fixed beginning. A function, a calculation or a conversion around the column prevents the seek, because the index isn't sorted by the result. So I move the calculation to the value. If that isn't possible, I store the result in a computed column and index it.

**"Are there exceptions?"**

One is useful: `CAST(OrderDate AS date) = '2025-12-05'`. SQL Server knows that the time doesn't change the order of the days, so it turns the condition into a range and seeks. But in a test it expected 1 row where 919 came. So I still write the range, because the estimate is better.

**"Is LIKE sargable?"**

With a fixed beginning, yes. `LIKE 'user471%'` needed 4 reads, because it's a range from "user471" up to "user472". `LIKE '%4711@example.com'` needed 436, the whole index. For real searches inside a text, I use full-text search or a search engine.

**"We need a search by the end of the text, for example by the last digits of a phone number. Any trick?"**

Store the text reversed in a computed column, index it, and search with the reversed value. Then "ends with" becomes "starts with".

### 15. A search by email address scans the index, although the column is indexed. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Probably an implicit conversion. The column is `varchar`, and .NET sends strings as `nvarchar`. `nvarchar` has the higher precedence, so SQL Server converts the column, not the parameter, and that works like a function around the column. The plan shows `CONVERT_IMPLICIT` and a warning. The fix is to send the right type.

```sql
EXEC sp_executesql N'SELECT CustomerId FROM Customers WHERE Email = @email',
     N'@email nvarchar(60)', @email = N'user4711@example.com';
```

```text
Operator                        Rows  Estimate  Pages
-----------------------------------------------------
Index Scan  IX_Customers_Email     1         1    436
        filter: CONVERT_IMPLICIT(nvarchar60,Email,0)=@email
        rows read: 100,000
warning: PlanAffectingConvert CONVERT_IMPLICIT(nvarchar60,Email,0)=@email
```

With `varchar(60)`, the type of the column:

```sql
EXEC sp_executesql N'SELECT CustomerId FROM Customers WHERE Email = @email',
     N'@email varchar(60)', @email = 'user4711@example.com';
```

```text
Operator                        Rows  Estimate  Pages
-----------------------------------------------------
Index Seek  IX_Customers_Email     1         1      3
        seek: Email = @email
```

**"How do you fix that in EF Core?"**

I tell the model the real type, with `IsUnicode(false)` or `HasColumnType("varchar(60)")`. Then EF Core sends the parameter as `varchar`. With plain ADO.NET, I set `SqlDbType.VarChar` and the size, and I avoid `AddWithValue`, because it guesses the type from the .NET value.

**"Does this always cause a scan?"**

It depends on the collation. With an old SQL collation, such as the `SQL_Latin1_General_CP1_CI_AS` of this test, it was a scan. With a Windows collation such as `Latin1_General_CI_AS`, the same query became a seek on a range, with 3 reads. I still fix the type, because the conversion remains and the estimate can suffer.

**"The other way round: the column is nvarchar and the parameter varchar. Is that bad?"**

No. Now the parameter is converted, once, and the seek works. In general, I look at which side of the comparison has the conversion.

### 16. Why can OR be a problem?

**Say this:** For `A = 1 OR B = 2` on one table, SQL Server can use two indexes and join the results, if both columns are indexed. If the two conditions belong to different tables, it often can't, because it must join everything first and check afterwards. Then I split the query into two parts with `UNION`, and each part gets its own seek.

"Order 77, or all orders of this email address" with `OR` between two tables. `Orders (CustomerId)` and `Customers (Email)` are both indexed:

```sql
SELECT o.OrderId
FROM Orders AS o JOIN Customers AS c ON c.CustomerId = o.CustomerId
WHERE o.OrderId = 77 OR c.Email = 'user4711@example.com';
```

```text
Operator                                   Rows   Estimate  Pages
-----------------------------------------------------------------
Merge Join (Inner Join)                       9  1,000,000      0
  Clustered Index Scan  PK_Customers    100,000    100,000  1,021
  Index Scan  IX_Orders_Customer      1,000,000  1,000,000  1,737
```

The same question with `UNION`. Every order has a customer, so the first part doesn't need the join:

```sql
SELECT OrderId FROM Orders WHERE OrderId = 77
UNION
SELECT o.OrderId
FROM Orders AS o JOIN Customers AS c ON c.CustomerId = o.CustomerId
WHERE c.Email = 'user4711@example.com';
```

```text
Operator                            Rows  Estimate  Pages
---------------------------------------------------------
Merge Join (Union)                     9        11      0
  Clustered Index Seek  PK_Orders      1         1      3
            seek: OrderId = 77
  Nested Loops (Inner Join)            8        10
    Index Seek  IX_Customers_Email     1         1      3
                seek: Email = 'user4711@example.com'
    Index Seek  IX_Orders_Customer     8        10      3
                seek: CustomerId = c.CustomerId
```

9 reads instead of 2,758.

**"Why UNION and not UNION ALL?"**

An order can fulfil both conditions, and then `UNION ALL` returns it twice. `UNION` removes the repetition. That's safe here, because `OrderId` is unique. Without a unique column in the list, `UNION` would also remove equal rows that belong in the result. If I use `UNION ALL` to save this step, I must exclude the rows of the first part in the second, and think about NULL while I do so.

**"What about a search with many optional filters, WHERE @x IS NULL OR Column = @x?"**

That's the same problem in another form, and chapter 9 treats it, because the parameter decides everything there.

## 6. Unique, filtered and view indexes

*Special indexes were asked about in 8 of the 31 sources*

Only 1,500 of a million orders are open. The warehouse asks for them all day, and nobody asks for shipped orders by date. Why should the register hold all million?

```sql
CREATE INDEX IX_Orders_Open ON Orders (OrderDate)
    INCLUDE (CustomerId, Amount)
    WHERE Status = 'Open';
```

The size of this **filtered index**, beside a normal one on `(Status, OrderDate)` with the same included columns:

```text
name              Pages  Records
----------------  -----  -------
PK_Orders         10983  1000000
IX_Orders_Status   5236  1000000
IX_Orders_Open        8     1500
```

8 pages against 5,236. And an order leaves this small register when it's shipped, so it stays small for ever.

```sql
SELECT OrderId, OrderDate, Amount
FROM Orders WHERE Status = 'Open' ORDER BY OrderDate;
```

```text
Operator                         Rows  Estimate  Pages
------------------------------------------------------
Index Scan  IX_Orders_Open      1,500     1,500      8
```

It's a scan, and a perfect one: the index holds exactly the rows we want, already sorted by date. Now the same query, as an application sends it:

```sql
EXEC sp_executesql
    N'SELECT OrderId, OrderDate, Amount
      FROM Orders WHERE Status = @status ORDER BY OrderDate',
    N'@status varchar(10)', @status = 'Open';
```

**Predict.** The parameter holds `'Open'`. Is the index used?

```text
Operator                            Rows  Estimate   Pages
----------------------------------------------------------
Sort                               1,500     1,500       0
  Clustered Index Scan  PK_Orders  1,500     1,500  10,983
            filter: Status=@status
            rows read: 1,000,000
missing index (85%): Orders (Status) INCLUDE (OrderDate, Amount)
```

No. The plan is stored and used again for other values. If somebody called it with `'Shipped'`, the small register would give a wrong result. So SQL Server can't use it for a parameter.

**Remember:** A filtered index is used only if the text of the query proves that its filter is fulfilled.

### 17. Which kinds of indexes does SQL Server have?

**Say this:** For normal tables, there are two basic forms: the B-tree and the columnstore. Both can be clustered, which means that they are the table, or nonclustered, which means that they stand beside it. Everything else is a property: an index can be unique, filtered or covering, and it can have included columns. Then there are special ones for special data, such as full-text, XML, JSON and spatial indexes, vector indexes, which are still a preview in SQL Server 2025, and hash indexes for memory-optimized tables.

**"How many can one table have?"**

One clustered index and up to 999 nonclustered ones. That's a limit of the product, not a goal. In chapter 10, eight indexes already make the inserts about ten times slower.

### 18. What is a filtered index, and when do you use one?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It's an index with a `WHERE` clause, so it holds only some of the rows. I use it when queries always look at a small, fixed part: open orders, messages that aren't sent yet, rows that aren't deleted. It's small, quick to read and cheap to maintain. The condition must be in the query as a fixed value.

**"The application always sends parameters. How do you make it work?"**

I write the fixed part as a literal: `WHERE Status = 'Open' AND CustomerId = @id`. The status isn't input from a user, so there's no risk of injection. In EF Core, a constant in the LINQ expression becomes a literal, and a variable becomes a parameter. `OPTION (RECOMPILE)` also works, because the plan is then made for this one value. In the test, it read 8 pages again.

**"What is the classic use for an outbox table?"**

`CREATE INDEX ... ON Outbox (Id) WHERE SentAt IS NULL`. The table may hold millions of sent messages, and the worker still finds the next ones with a few reads.

**"Which trap comes with it?"**

Certain session settings must be on, such as `QUOTED_IDENTIFIER` and `ANSI_NULLS`. If an old procedure or a job was created with the wrong setting, its `UPDATE` on this table [fails with an error](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-index-transact-sql). So before I add the first filtered index to an old system, I check the settings of the modules that write to the table.

### 19. What does a unique index give you besides the rule?

**Say this:** The optimizer learns that there is at most one row for a value. So it can leave out work: a `DISTINCT` that has nothing to remove, or a join that can't add rows. The estimate is right, too. If the data is unique, I say so in the database.

**"Unique constraint or unique index, what do you choose?"**

Both create the same index. I use the constraint for a business rule, because it shows the intention. I use the index when I need something the constraint can't do: a filter, such as "unique among rows that aren't deleted", or included columns.

### 20. What is an indexed view?

**Say this:** A view whose result is stored and kept up to date by SQL Server. It gets a unique clustered index. It helps when the same sum over many rows is asked again and again, because the sum is already there. The price is paid by every write to the tables, and it can cause blocking, because many writers change the same sum.

```sql
CREATE VIEW ProductSales WITH SCHEMABINDING AS
SELECT ProductId, SUM(Quantity) AS Pieces, COUNT_BIG(*) AS Lines
FROM dbo.OrderLines
GROUP BY ProductId;
```

The view is stored only when it gets its index:

```sql
CREATE UNIQUE CLUSTERED INDEX IX_ProductSales ON ProductSales (ProductId);
```

```sql
SELECT ProductId, Pieces FROM ProductSales WITH (NOEXPAND) WHERE ProductId = 77;
```

```text
Operator                               Rows  Estimate  Pages
------------------------------------------------------------
Clustered Index Seek  IX_ProductSales     1         1      2
        seek: ProductId = @1
```

**"Must I change my queries to use it?"**

In Enterprise edition, not necessarily. The optimizer can recognise that a query on the table can be answered by the view. In a test, `SELECT ProductId, SUM(Quantity) FROM OrderLines WHERE ProductId = 77 GROUP BY ProductId` read only 2 pages, from the view. In Standard edition, I name the view and write `WITH (NOEXPAND)`.

**"What are the limits?"**

The view needs `SCHEMABINDING`, and `COUNT_BIG(*)` if it groups. It can't contain outer joins, `MIN`, `MAX`, subqueries or `DISTINCT`. If I need more, I build a summary table that a job fills, and I accept that it's a few minutes old.

**"A column is calculated from another one. Can I index the result?"**

Yes, with a computed column, if the calculation always gives the same result for the same input. A nice detail: the query doesn't even have to name the new column. When I tried it, a condition with exactly the same expression as the computed column became a seek with 3 reads. That can save a system whose queries I can't change.

## 7. Reading an execution plan

*Execution plans were asked about in 22 of the 31 sources*

Before the clerk starts, a second person in the office, the **optimizer**, writes a plan: which box or register to open, in which order, and how to put the cards together. It knows many ways to the same result and chooses the one that *looks* cheapest. It hasn't opened a single box at that moment. It only knows the notes on the lids.

So a plan is a decision based on expectations. Reading it means looking for the place where reality differs from the expectation.

Here is the report "shipped orders of customer 2, with their totals":

```sql
SELECT c.Name, o.OrderId, SUM(l.Quantity * l.Price) AS Total
FROM Customers AS c
JOIN Orders AS o ON o.CustomerId = c.CustomerId
JOIN OrderLines AS l ON l.OrderId = o.OrderId
WHERE c.CustomerId = 2 AND o.Status = 'Shipped'
GROUP BY c.Name, o.OrderId
ORDER BY Total DESC;
```

![The plan as Management Studio draws it, from right to left, with thick arrows for many rows](images/plan.svg)

*The actual plan of this query, simplified. The numbers show the order in which rows begin to flow. The thickness of an arrow stands for the number of rows.*

Read it like this:

1. **Start at the right**, where the data comes from. Each operator delivers its rows to the one on its left.
2. **Follow the thick arrows.** Where many rows come in and few go out, work is wasted.
3. **Compare estimate and reality.** A difference of ten times or more, at the first place where it appears, usually explains the rest.
4. **Look at the numbers of executions.** Here, the key lookup ran 1,000 times.
5. **Look for yellow warning signs:** conversions, missing statistics, a sort that didn't fit into memory.

In this plan, all estimates are close, so the optimizer knew what it was doing. The work is in two places: 2,858 pages for the lookup, which could be saved by adding `Status` to the index, and 3,010 pages for the lines of 998 orders. Those are needed.

**Remember:** Read from the right, follow the rows, and look for the first big difference between estimate and reality.

### 21. How do you read an execution plan?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I take the actual plan and start at the right, where the data is read. I look for thick arrows, for operators that read far more rows than they return, and for lookups with many executions. The most important check is the estimated against the actual number of rows. Where they first differ widely, the optimizer planned for a different situation, and that's where I look for the cause.

**"Don't you start with the operator that has the highest cost percentage?"**

It's a hint, but these percentages are estimates, even in the actual plan. If the optimizer expected 1 row and 100,000 came, the expensive operator shows a low cost. So I trust the actual rows, the reads and the time of each operator.

**"What is the difference between the estimated and the actual plan?"**

The estimated plan is made without running the query. The actual plan is the same plan with the real numbers added: rows, executions, reads, time, memory and waits. I use the estimated one for a statement that I may not run, such as a large `DELETE` in production.

**"Can the two plans have a different shape?"**

Usually it's the same plan. It can differ when the statement is compiled again at run time, for example because statistics changed or a temp table was filled in between. In Enterprise edition, an *adaptive join* decides during the run whether it becomes a hash join or nested loops, and only the actual plan shows the choice.

**"The query runs for an hour in production. How do you get its plan?"**

I don't have to wait. `sys.dm_exec_query_statistics_xml` or the live statistics in Activity Monitor show the running query with the rows so far, since SQL Server 2019 by default. For the past, Query Store has the plan. It's the plan without the actual rows, but it has the average reads and times.

### 22. What are nested loops, hash join and merge join?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Nested loops take each row of one input and search for its partner in the other. That's best for a few rows with an index on the inner side. A hash join builds a table in memory from the smaller input and checks the larger one against it, which is good for large, unsorted inputs. A merge join walks through two inputs that are sorted in the same way. The optimizer chooses by size, indexes and order.

Ten orders with their customers become nested loops:

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Nested Loops (Inner Join)               10        10
  Clustered Index Seek  PK_Orders       10        10      3
            seek: OrderId >= 1000 and OrderId <= 1009
  Clustered Index Seek  PK_Customers    10        10     30
            seek: CustomerId = o.CustomerId
            executed 10 times
```

All orders with their customers become a hash join:

```text
Operator                                   Rows   Estimate   Pages
------------------------------------------------------------------
Hash Match (Inner Join)               1,000,000  1,000,000       0
  Clustered Index Scan  PK_Customers    100,000    100,000   1,021
  Clustered Index Scan  PK_Orders     1,000,000  1,000,000  10,983
missing index (94%): Orders (CustomerId)
```

All orders with their lines become a merge join, because both tables are already sorted by `OrderId`:

```text
Operator                                    Rows   Estimate   Pages
-------------------------------------------------------------------
Merge Join (Inner Join)                2,500,000  2,500,000       0
  Clustered Index Scan  PK_Orders      1,000,000  1,000,000  10,983
  Clustered Index Scan  PK_OrderLines  2,500,000  2,500,000  10,530
```

**"What happens if it takes nested loops for a million rows?"**

In a test, both joins were forced with a hint, for a million orders with their customers. The hash join took 66 to 70 ms, and nested loops took 1.1 to 1.3 seconds, because a million searches through the tree cost 2,874,982 reads. In real life, nobody forces this. It happens when the estimate is far too low, for example ten rows instead of a million.

**"And a hash join for ten rows?"**

It works, but it reads a whole table to build or check the hash table, and it needs memory before it starts. For one user, that's hardly visible. With a hundred users per second, it's a problem.

**"Which one needs no memory grant?"**

Nested loops and, if the inputs are sorted by an index, the merge join. Hash joins and sorts ask for memory in advance, and its size comes from the estimates. If the server has no memory left, the query waits before it even starts, with `RESOURCE_SEMAPHORE`.

### 23. What is a spill to tempdb?

**Say this:** A sort or a hash join gets its memory before it starts, based on the estimated number of rows. If more rows come, the memory isn't enough, and the rest is written to tempdb. That's much slower. The plan shows a warning on the operator. I look for the reason for the low estimate, and I check whether the sort is necessary at all.

The query sorts nearly the whole table. The optimizer couldn't know the value of a local variable, so it guessed 30 percent:

```text
Operator                              Rows  Estimate   Pages
------------------------------------------------------------
Sort                               999,000   300,000       0
        warning: SpillToTempDb level 1
  Clustered Index Scan  PK_Orders  999,000   300,000  10,983
            filter: OrderId%1000>=@from
            rows read: 1,000,000
memory granted: 49,400 KB, used: 49,400 KB
```

With the value in the text of the query, the estimate is right, and there's no spill:

```text
Operator                              Rows  Estimate   Pages
------------------------------------------------------------
Sort                               999,000   999,000       0
  Clustered Index Scan  PK_Orders  999,000   999,000  10,983
            filter: OrderId%1000>=1
            rows read: 1,000,000
memory granted: 157,816 KB, used: 91,200 KB
```

**"Is too much memory also a problem?"**

Yes. The second query got 158 MB and used 91. If a hundred queries do that, others wait for memory although it isn't used. **Memory grant feedback** corrects this over several runs: too little is raised, too much is lowered. In Enterprise edition, it has existed for normal row mode since SQL Server 2019, at compatibility level 150. Since 2022, Query Store can keep the result.

**"The spill goes away if I add more memory to the server?"**

Perhaps not, because the size of the grant follows from the estimate. First I repair the estimate or remove the sort with an index.

### 24. What does a parallel plan tell you?

**Say this:** The optimizer thought that the query was expensive enough to divide it among several processors. That's normal for reports. If a short query of an application runs in parallel, it usually reads too much, and an index is a better fix than a limit on processors.

**"The waits show a lot of CXPACKET. What do you do?"**

It means that threads of a parallel query wait for each other, so by itself it isn't an error. I look at which queries run in parallel and tune those. Then I check two settings: the cost threshold for parallelism, whose default of 5 is very low for today's machines, and the maximum degree of parallelism. Setting `MAXDOP 1` for the whole server hides the problem and makes the reports slow.

## 8. Statistics and estimates

*Asked in 14 of the 31 sources*

On the lid of the box is a note: "One million cards. Customer 1 has 100,000, customer 4 has 1,000, and the customers from 12 to 966 have about nine each." This note is a **statistics** object. The optimizer reads the note, not the cards.

This is the beginning of the real note for `CustomerId`:

```sql
SELECT TOP (6) h.step_number AS Step, CAST(h.range_high_key AS int) AS UpTo,
       h.equal_rows AS EqualRows, h.range_rows AS RowsBetween,
       CAST(h.average_range_rows AS decimal(9, 1)) AS PerValueBetween
FROM sys.stats AS s
CROSS APPLY sys.dm_db_stats_histogram(s.object_id, s.stats_id) AS h
WHERE s.name = 'IX_Orders_Customer'
ORDER BY h.step_number;
```

```text
Step  UpTo  EqualRows  RowsBetween  PerValueBetween
----  ----  ---------  -----------  ---------------
   1     1     100000            0              1.0
   2     4       1000         2000           1000.0
   3    11       1000         6000           1000.0
   4   967         10         8499              8.9
   5  1922         10         8492              8.9
   6  2970         10         9317              8.9
```

It's called a **histogram**, and it has at most 200 steps. Each step describes one value exactly, in `EqualRows`, and the values before it only as an average. So the optimizer knows that customer 1 has 100,000 orders. For customer 500, it reads step 4 and expects 8.9.

A second part of the note is the **density**: how many different values there are. One million orders divided by 100,000 different values makes 10 for "any customer". The optimizer uses this average when it doesn't know the value.

```sql
DECLARE @id int = 1;
SELECT OrderId, Amount FROM Orders WHERE CustomerId = @id;
```

```text
Operator                             Rows  Estimate    Pages
------------------------------------------------------------
Nested Loops (Inner Join)         100,000        10
  Index Seek  IX_Orders_Customer  100,000        10      177
            seek: CustomerId = @id
  Key Lookup  PK_Orders           100,000        10  300,000
            executed 100,000 times
```

The variable holds 1, the wholesaler. But the batch is compiled before the variable gets its value. So the optimizer took the average, 10 rows, planned for lookups, and 100,000 came. With the number 1 in the text, it expected 100,000 and scanned the table.

**Remember:** The optimizer doesn't see the data. It sees a short summary, and every plan is only as good as this summary.

### 25. What are statistics, and what does the optimizer do with them?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Statistics describe how the values of a column are distributed: a histogram with up to 200 steps for the first column, and the density for the combination. The optimizer uses them to estimate how many rows each step returns. From that follow the choice between seek and scan, the join type, the join order and the memory. Wrong statistics lead to a wrong plan, even with perfect indexes.

**"When are they created and updated?"**

An index brings its own statistics. For other columns in a condition, SQL Server creates them by itself, with names that start with `_WA_Sys`. They're updated when a query needs them and enough rows have changed since the last time. The limit is the smaller of `500 + 20 percent` and [the square root of 1,000 times the number of rows](https://learn.microsoft.com/en-us/sql/relational-databases/statistics/statistics), at compatibility level 130 or higher. For a million rows, that's about 31,600 changes.

**"So the updates are automatic. Why would you still do it yourself?"**

In three cases. After a large load, because the change may be below the limit but concern exactly the rows I ask for. For columns with an uneven distribution, because the automatic update reads only a sample. And for a large table where the limit is reached too rarely. Then a job updates the important statistics, with `FULLSCAN` where a sample isn't good enough.

**"Does an update of statistics have a disadvantage?"**

Cached plans that use them are compiled again. So a good plan can disappear in the middle of the day. And by default the query that notices the old statistics waits until the update is done. On very large tables, I'd look at the asynchronous option: the query starts with the old numbers, and the next one gets the new ones.

### 26. The query asks for today's orders, and the estimate is 1 row. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The statistics are older than the rows. The histogram ends yesterday, so for today it has nothing. This is the *ascending key* problem: dates and identity values always grow beyond the last step. The old estimation model expects 1 row. Models since SQL Server 2014 assume that some rows are there. I update the statistics after the load, or more often.

In a test, a table had statistics for 900,000 orders. Then 20,000 newer ones were added. That's below the limit, so nothing was updated:

```text
name              rows  Changes
--------------  ------  -------
IX_Recent_Date  900000    20000
```

The query asks only for the new days. With the old estimation model:

```text
Operator                          Rows  Estimate   Pages
--------------------------------------------------------
Nested Loops (Inner Join)       18,315         1
  Index Seek  IX_Recent_Date    18,315         1      44
            seek: OrderDate >= '2025-09-08'
  Key Lookup  PK_Recent         18,315         1  54,945
            executed 18,315 times
```

With the current model, the guess is 6,000, and that's enough for the right decision:

```text
Operator                           Rows  Estimate   Pages
---------------------------------------------------------
Clustered Index Scan  PK_Recent  18,315     6,000  13,007
        filter: OrderDate>='2025-09-08'
        rows read: 920,000
missing index (92%): Recent (OrderDate) INCLUDE (Amount)
```

After an update of the statistics, the estimate is 18,317.

**"Would you switch the database to the old model or to the new one?"**

I keep the current one and correct single queries. The model comes with the compatibility level, and most queries profit from it. If one query gets worse, there's the hint `FORCE_LEGACY_CARDINALITY_ESTIMATION` for just this query, and since SQL Server 2022 I can attach it with Query Store and don't have to change the code.

**"How would you raise the compatibility level of a large system without surprises?"**

With Query Store as the safety net. I upgrade the server and keep the old level. Query Store collects the plans and times of a normal week. Then I raise the level and compare. If a query gets worse, I force its old plan and repair it calmly.

### 27. The estimate is wrong, although the statistics are fresh. What else can it be?

**Say this:** Often it's two columns that belong together. The optimizer has a note for the city and a note for the country, but none for both. So it has to guess how they are connected. Other reasons are local variables, table variables, functions around a column, values from JSON, and joins with uneven data.

Every customer in Delhi lives in India. The optimizer doesn't know that:

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Clustered Index Scan  PK_Customers  10,000     5,477  1,021
        filter: City=@1 and Country=@2
        rows read: 100,000
```

```sql
CREATE STATISTICS ST_City_Country ON Customers (City, Country)
    WITH FULLSCAN;
```

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Clustered Index Scan  PK_Customers  10,000    10,000  1,021
        filter: City=@1 and Country=@2
        rows read: 100,000
```

**"How did it get to 5,477?"**

Delhi has 10 percent of the customers, and India 30 percent. If they had nothing to do with each other, 3 percent would match, 3,000 rows. If one followed completely from the other, it would be 10,000. The current model goes a middle way: it takes the strongest condition fully and the next one with its square root, so 0.1 times the root of 0.3.

**"Do you create such statistics for all pairs of columns?"**

No. Only where a bad plan proves the need. An index on both columns brings the same information, and often I need that index anyway.

**"And table variables?"**

They have no statistics. Before SQL Server 2019, the optimizer assumed one row. From that version on, at compatibility level 150 or higher, it waits until the table variable is filled and uses the real number of rows, but it still knows nothing about the values. The [book on queries](../queries/sql-server-queries-interview.md) compares them with temp tables, in its chapter 11. For more than a few hundred rows, I take a temp table.

## 9. Parameter sniffing

*Asked in 9 of the 31 sources*

Writing a plan takes time. So the clerk keeps it in a drawer and uses it again when the same slip comes with another customer number.

```sql
CREATE PROCEDURE CustomerOrders @CustomerId int AS
SELECT OrderId, OrderDate, Amount
FROM Orders
WHERE CustomerId = @CustomerId;
```

The first call after a restart is for customer 4711, with eight orders. The optimizer looks at the value, "sniffs" it, and makes the perfect plan for eight orders: the index and the lookups.

**Predict.** Now somebody opens the page of customer 1. What happens?

```text
Operator                             Rows  Estimate    Pages
------------------------------------------------------------
Nested Loops (Inner Join)         100,000         9
  Index Seek  IX_Orders_Customer  100,000         9      177
            seek: CustomerId = @CustomerId
  Key Lookup  PK_Orders           100,000         9  300,000
            executed 100,000 times
```

300,000 reads instead of 10,983. The plan from the drawer was made for 9 rows, and 100,000 came. If customer 1 comes first instead, the plan is a scan. Then all the small customers get it:

```text
Operator                         Rows  Estimate   Pages
-------------------------------------------------------
Clustered Index Scan  PK_Orders     8   100,000  10,983
        filter: CustomerId=@CustomerId
        rows read: 1,000,000
```

10,983 reads for eight orders. That looks harmless, but this page is opened a hundred times per second.

So the same procedure is fast on Monday and slow on Tuesday, although nobody changed anything. The only difference is who came first after the plan was removed from the drawer.

**Remember:** The plan is made for the first value and used for all others. That's good for even data and dangerous for uneven data.

### 28. What is parameter sniffing?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** When SQL Server compiles a procedure or a parameterized query, it looks at the current parameter values and makes the best plan for them. The plan is cached and used again for other values. Usually that's good, because it saves compiling, and most values are similar. It becomes a problem when the data is uneven, so that one value has eight rows and another has 100,000.

**"So would you switch sniffing off?"**

No. Without it, the optimizer uses the average for everybody. In the test, `OPTIMIZE FOR UNKNOWN` planned for 10 rows, and customer 1 again needed 300,000 reads. Sniffing is a good default. I repair the few queries whose data is really uneven.

**"How do you prove that it's sniffing?"**

In the actual plan, I compare two things: the value for which the plan was compiled and the value of this run. Both are in the properties of the plan, as the parameter list. If the values differ, and the actual rows are far from the estimate, I run the query with `OPTION (RECOMPILE)`. If it's fast then, the reused plan was the problem.

**"Which event can suddenly bring another plan?"**

Anything that removes the plan from the cache or marks it as old: a restart, updated statistics, a changed index, memory pressure, a deployment. That's why "we restarted, and then it was fast" is no proof of a repair. The restart only gave another customer the chance to be first.

### 29. How do you fix parameter sniffing?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The best fix is an index that makes one plan good for everybody, usually a covering one. If that isn't possible, `OPTION (RECOMPILE)` on the single statement gives each call its own plan, as long as it doesn't run too often. Since SQL Server 2022, the engine can keep several plans for one query. In an emergency, I force the good plan with Query Store and look for the lasting fix afterwards.

| Fix | Good when | The price |
| --- | --- | --- |
| Covering index | The columns are few | More work for writes |
| `OPTION (RECOMPILE)` | Few calls per second, or long queries | CPU for compiling at each call |
| `OPTIMIZE FOR (@id = ...)` | One kind of value matters most | The others get a plan that doesn't fit |
| `OPTIMIZE FOR UNKNOWN` | The average suits everybody | Nobody gets the best plan |
| Two procedures or two queries | Two clearly different groups | More code |
| Forcing a plan or a hint in Query Store | An emergency, or code you can't change | Somebody must check it later |

**"Why does the covering index solve it?"**

Because the two best plans become the same plan. In chapter 3, the index with `OrderDate` and `Amount` needed 7 reads for 1,000 orders and 387 for 100,000. There's no tipping point any more, so it doesn't matter who comes first.

**"What does RECOMPILE cost?"**

A compilation at every call, usually a few milliseconds of CPU, and more for a query with many joins. For a report that runs for ten seconds, that's nothing. For a query that runs 500 times per second, it can cost more than the query itself. The statement also doesn't collect numbers for a cached plan, so I look at it in Query Store.

**"The query returns twenty columns and runs 300 times per second. A covering index and RECOMPILE are both too expensive. What now?"**

I separate the groups. The procedure checks whether this is one of the few large customers and calls a second procedure for them, so each has its own plan. If I can't change the code, I optimize for a typical value, because nearly all calls are for small customers, and I say openly that the large one stays slow. I also ask whether anybody needs 100,000 rows at once. With `TOP (50)` and an index in the right order, fifty lookups are enough for everybody.

**"What does SQL Server 2022 do by itself?"**

It's called [parameter sensitive plan optimization](https://learn.microsoft.com/en-us/sql/relational-databases/performance/parameter-sensitive-plan-optimization). If the histogram shows a very uneven column, SQL Server makes up to three plans for a condition: for few, medium and many rows. A small dispatcher chooses by the value. It needs compatibility level 160.

**"Then the problem is solved, isn't it?"**

Not completely. In the test with 8 and 100,000 orders, on SQL Server 2025, it didn't start, and an event of the server gave the reason: the values weren't uneven enough. With one shop of a million sales and others with a single one, it did, and each got its own plan. It also works only for equality conditions. So I must still be able to find and repair the problem by hand.

### 30. How do you make a search with optional filters fast?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The pattern is `WHERE @CustomerId IS NULL OR CustomerId = @CustomerId`. One plan must be right for both cases, so it can't simply seek. Classic fixes are `OPTION (RECOMPILE)` or dynamic SQL that contains only the filters in use, with real parameters. SQL Server 2025 can make separate plans for "NULL" and "not NULL".

The behaviour up to compatibility level 160, for customer 4711:

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Compute Scalar                           -         1
  Stream Aggregate                       1         1
    Nested Loops (Inner Join)            8         9
      Index Scan  IX_Orders_Customer     8         9  1,737
                    filter: @CustomerId IS NULL or CustomerId=@CustomerId
                    rows read: 1,000,000
      Key Lookup  PK_Orders              8         9     24
                    executed 8 times
```

It read the whole index to be safe. The same procedure at level 170, the level of SQL Server 2025:

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Compute Scalar                           -         1
  Stream Aggregate                       1         1
    Nested Loops (Inner Join)            8         9
      Index Seek  IX_Orders_Customer     8         9      3
                    seek: CustomerId = @CustomerId
      Key Lookup  PK_Orders              8         9     24
                    executed 8 times
```

**"When do you choose dynamic SQL instead?"**

If there are many filters and the search runs often. Then each combination of filters gets its own cached plan, and each plan sees only the conditions that matter. The values stay parameters, so it's safe against injection. The [first book](../queries/sql-server-queries-interview.md) has the code, in its chapter 12.

**"Does EF Core have this problem?"**

EF Core lets me add each `Where` only if the filter is set. So the SQL contains only the used filters, which is dynamic SQL in a comfortable form. What remains is the normal sniffing: the values are parameters, and one plan serves all of them.

## 10. What an index costs

*Costs, unused indexes or fragmentation were asked about in 21 of the 31 sources*

Every register must be kept up to date. A new order goes into the box, and then somebody writes a line in the register for customers, one in the register for dates, and so on.

In a test, 10,000 orders were inserted one by one, in one transaction. Each version ran four times:

| Nonclustered indexes on `Orders` | Time | Written to the log |
| --- | --- | --- |
| None | 0.07 to 0.14 seconds | 2 MB |
| 3 | 0.44 to 0.63 seconds | 5 to 13 MB |
| 8 | 1.1 to 1.5 seconds | 12 to 52 MB |

The new orders go to the end of the table, but to random places in most of the indexes. So each insert touches many different pages, and some of them must be split. The eight indexes together also take four times the space of the table itself.

**Remember:** Every index makes some reads faster and every insert and delete slower. It has to earn its place.

### 31. Why not put an index on every column?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Each index is a copy that every insert and delete must maintain, and every update of its columns, too. It takes space on disk, in memory and in backups, writes more log and holds more locks. And single indexes on each column help less than people think: for a condition on two columns, one index on both is much better than two separate ones. So I start from the queries that matter.

**"How many indexes are too many?"**

There's no fixed number. A table for reports that is filled once a night can have many. A table with a thousand inserts per second should have few. As a signal, more than about five to ten on a busy table makes me look at each one: does it have readers, and do two of them say nearly the same?

**"Another team wants an index on your busiest table for its dashboard. How do you decide?"**

I put both sides into numbers. The gain is the reads saved per run, times the runs per day, from Query Store. The price is the extra time and log for each insert, measured on a copy, times the inserts per day, plus the space in memory and in backups. First I check whether an existing index can be extended. If the dashboard runs twenty times a day and the table takes a thousand inserts per second, I say no and offer a summary table or a readable secondary server. If I say yes, the index gets an owner and a date when we check whether it's still read.

**"Which columns do you usually not index?"**

A column with few different values, if they are spread evenly, such as a yes/no flag with half of the rows each. A seek would find half of the table, and then the lookups cost more than a scan. There are two exceptions: if one value is rare and that's the one I look for, a filtered index is perfect. And as a second or third key column, such a column can still be useful. I also leave out small tables, and long text columns.

**"Can SQL Server combine two single indexes?"**

Yes, it's called index intersection. With one index on `Status` and one on `Amount`, it read both and joined the results: 16 reads for 4 rows. But an index on both columns needs 3, and the optimizer rarely chooses the combination, especially when lookups follow.

**"Does an update of Amount touch all indexes?"**

Only those that contain `Amount`, as a key or an included column. This is a hidden price of covering indexes: a column that changes often, such as the stock or a "last seen" time, is a bad guest in an index.

### 32. How do you find indexes that you can remove?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `sys.dm_db_index_usage_stats` counts how often each index was used for seeks, scans and lookups, and how often it was maintained. An index with many updates and no reads is a candidate. I check how long the server has been running, because the numbers start at zero after a restart. Then I look for duplicates, and before I drop one, I save its definition.

```sql
SELECT i.name AS IndexName, u.user_seeks AS Seeks, u.user_scans AS Scans,
       u.user_lookups AS Lookups, u.user_updates AS Updates
FROM sys.indexes AS i
LEFT JOIN sys.dm_db_index_usage_stats AS u
       ON u.object_id = i.object_id AND u.index_id = i.index_id
      AND u.database_id = DB_ID()
WHERE i.object_id = OBJECT_ID('Orders')
  AND i.index_id > 1
ORDER BY i.index_id;
```

```text
IndexName                Seeks  Scans  Lookups  Updates
-----------------------  -----  -----  -------  -------
IX_Orders_Customer           0      0        0        0
IX_Orders_Customer_Date    540      0        0      600
IX_Orders_Amount             0      0        0      600
```

`IX_Orders_Amount` was maintained 600 times and never read. `IX_Orders_Customer` has no numbers at all, which means that nobody has touched it since the start of the server. The other index begins with the same column, so it can answer the same searches.

**"The amount index has no reads in three weeks. Do you drop it?"**

Not yet. Perhaps the yearly report needs it, or a job at the end of the quarter. I also check that it isn't unique, because then it enforces a rule and influences plans without a single read. On a system with readable secondary servers, I look there as well, because each server counts only its own reads. Then I drop it with a script ready to create it again.

**"Can't you just disable it first?"**

`ALTER INDEX ... DISABLE` keeps the definition and removes the data. To get it back, it must be rebuilt, so it saves only the script. One warning: if you disable the *clustered* index, the whole table can't be read any more.

### 33. The plan suggests a missing index. Do you create it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I take it as a hint, not as an order. The suggestion looks at one query only. It doesn't know my other indexes or how much the table is written. It says which columns are needed, but the order of the key isn't a recommendation, and it often includes far too many columns. So I check whether I can extend an existing index, choose the order myself, and measure.

**"Show me a suggestion that is wrong."**

In a test, the query asked for `Status`, `OrderDate` and `CustomerId`. The suggestion was `(CustomerId, Status, OrderDate)`, which is good. But for the report of chapter 7 it suggested `(CustomerId, Status)`, beside the existing index on `CustomerId`. If I create it blindly, I have two indexes that do the same work. The right step is to replace the old one.

**"And if there's no suggestion, no index is missing?"**

No, unfortunately. For very simple plans, there's none, and also when SQL Server builds a temporary index itself during the query, an **Eager Index Spool**. Case 6 in chapter 15 shows one that cost 7.5 million page reads, without any suggestion. The list is also [limited to 600 groups](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/tune-nonclustered-missing-index-suggestions) and is lost at a restart.

### 34. What is fragmentation, and what do you do about it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** There are two kinds. Pages can be out of order in the file, and pages can be half empty. The first matters mainly for reading large ranges from slow disks. The second matters always, because half-empty pages mean more reads and wasted memory. I don't rebuild by a fixed rule. I measure whether it helps, and I often find that updated statistics were the real gain.

**"What is the difference between REORGANIZE and REBUILD?"**

`REORGANIZE` puts the leaf pages in order and fills them better, in small steps, always online, and it can be stopped without losing the work. `REBUILD` creates the index again. It also updates the statistics with all rows, which `REORGANIZE` doesn't do. Without the online option, it blocks the table.

**"Isn't the rule 5 percent for reorganize and 30 percent for rebuild?"**

That was the advice for many years. Today's documentation [says that fixed thresholds alone shouldn't decide](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/reorganize-and-rebuild-indexes), and that maintenance should prove its use. In the cloud and on SSDs, the order of the pages hardly matters. I look at the page density, and I care more about the reason, for example a random key.

**"What does the fill factor do?"**

It leaves free space on the leaf pages when the index is created or rebuilt, for example 20 percent with `FILLFACTOR = 80`. New rows then find a place, and fewer pages are split. SQL Server doesn't keep this space free later. The price is that every scan reads 25 percent more pages.

**"So when do you change it from the default?"**

For an index with inserts in random places, and only there. In this test, a table with a random GUID as its key was rebuilt, and then 5 percent more rows were inserted:

| State | Pages | Page density |
| --- | --- | --- |
| After 200,000 random inserts | 4,509 | 68% |
| After `REBUILD`, full pages | 3,125 | 99% |
| Then 10,000 more rows | 6,112 | 53% |
| After `REBUILD` with `FILLFACTOR = 80` | 4,039 | 80% |
| Then 10,000 more rows | 4,039 | 84% |

The full rebuild made things *worse* than before, because every page was full, and nearly every page had to be split. A weekly rebuild of such a table causes the problem that it wants to solve.

## 11. Finding the slow query

*"What do you do with a slow query?" was asked in 24 of the 31 sources, and tools and waits were asked about in 8*

"The shop is slow." That's all you get. A thousand slips lie on the clerk's desk, and you can't look at each one.

There are two very different reasons why an answer takes long. Either the clerk is **working** the whole time, or the clerk is **waiting**: for a colleague who has the card, for a bundle from the cellar, or for the customer who doesn't collect the result. If the clerk is working, a better index for this query can help. If the clerk is waiting, the plan of *this* query is often innocent. The cause can still be a missing index, but in another query, one that scans and holds too many locks.

In a test, one session changed an order and kept its transaction open for three seconds. Another session wanted to read this order:

| What was measured | Value |
| --- | --- |
| Duration | 2,999 ms |
| CPU time | 0.1 ms |
| Page reads | 6 |
| Wait | `LCK_M_S`, 2,999 ms |

Three seconds for a handful of reads. The plan of this query is perfect. Whoever tunes it wastes a day.

**Remember:** Duration is work plus waiting. Compare the CPU time with the duration before you open a plan.

### 35. Users say that the application is slow. What do you do first?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I narrow it down before I touch anything: what exactly is slow, since when, for everybody or for some, always or at certain times? Then I look at whether the time is spent in the database at all. In the database, I check what is running now, whether something is blocked, and what it waits for. If it's a problem of the past, I open Query Store and look for the queries with the highest total time, and for those whose plan has changed.

**"The server is slow at this very moment. Which query do you run?"**

`sys.dm_exec_requests` shows each running request with its wait type, its CPU time, its reads and, most important, the `blocking_session_id`. If many sessions wait for one, I look at what that one is doing. I use a ready-made tool such as `sp_WhoIsActive` if the team has it, because it joins this information with the text and the plan.

**"You find a session that blocks fifty others. Do you kill it?"**

I first look at what it is. If it's a forgotten window in Management Studio with an open transaction, yes. If it's a large update that has run for an hour, the rollback can take just as long, and the locks stay until it's finished. So I ask the owner if there is one, and I weigh the damage of waiting against the damage of stopping.

**"The database shows 20 ms, but the user waits 3 seconds. Who is right?"**

Both. The time is lost elsewhere: in the network, in the application, or in a hundred small queries one after the other. I compare the time of the web request with the sum of its database calls. A trace, for example with OpenTelemetry, shows this in one picture.

### 36. What do wait statistics tell you?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Whenever a task can't continue, SQL Server notes the reason and the time. So the waits say what the server or a query is short of: locks, disk, memory, processors, or a client that reads slowly. They show the direction, and then I look for the queries behind them. I always look at the difference over a period, because the totals count from the start of the server.

| Wait | The clerk ... | I look at |
| --- | --- | --- |
| `LCK_M_...` | waits for a colleague who has the card | Long transactions, missing indexes, isolation |
| `PAGEIOLATCH_...` | waits for a bundle from the cellar, the disk | Queries that read too much, too little memory |
| `WRITELOG` | waits until the log is written | Many tiny transactions, a slow log disk |
| `ASYNC_NETWORK_IO` | waits for the customer to take the result | An application that reads slowly or too many rows |
| `RESOURCE_SEMAPHORE` | waits for space on the desk | Memory grants that are too large |
| `SOS_SCHEDULER_YIELD` | gives up the seat after a turn, and queues again | Queries with a lot of CPU, often scans in memory |
| `CXPACKET` | waits for the helpers in a parallel plan | Large queries that should be small |

**"The top wait is PAGEIOLATCH_SH. Do you ask for a faster disk?"**

Not first. It means that pages are read from disk, and the usual reason is a few queries that read far too much. A missing index often causes most of it. If the queries are good and the data is simply larger than the memory, more memory helps, and then a faster disk.

**"And ASYNC_NETWORK_IO? Is that the network?"**

Rarely. Usually the application processes each row while the reader is open, or it loads 100,000 rows and shows fifty. The SQL is innocent. I look at the code that reads the result.

### 37. What is Query Store, and how do you use it?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** It's a flight recorder in the database. It keeps the queries, their plans and their numbers over time, even after a restart. So I can see what was slow last night, and whether a query got a new plan when it became slow. I can force the old plan or attach a hint without changing the code. New databases have had it switched on since SQL Server 2022.

```sql
SELECT TOP (3)
       SUM(r.count_executions) AS Runs,
       CAST(SUM(r.avg_duration * r.count_executions)
            / SUM(r.count_executions) / 1000 AS decimal(9, 1)) AS AvgMs,
       CAST(SUM(r.avg_duration * r.count_executions)
            / 1000 AS int) AS TotalMs,
       SUBSTRING(t.query_sql_text,
                 CHARINDEX('SELECT', t.query_sql_text), 52) AS Query
FROM sys.query_store_query_text AS t
JOIN sys.query_store_query AS q ON q.query_text_id = t.query_text_id
JOIN sys.query_store_plan AS p ON p.query_id = q.query_id
JOIN sys.query_store_runtime_stats AS r ON r.plan_id = p.plan_id
WHERE r.last_execution_time > DATEADD(hour, -1, SYSDATETIMEOFFSET())
GROUP BY t.query_sql_text
ORDER BY TotalMs DESC;
```

```text
Runs  AvgMs  TotalMs  Query
----  -----  -------  ----------------------------------------------------
 300   60.4    18134  SELECT @x = COUNT(*) FROM Orders WHERE CustomerId =
   3  406.9     1220  SELECT @x = COUNT(DISTINCT Address) FROM Orders
 300    0.0       12  SELECT @x = COUNT(*) FROM OrderLines WHERE OrderId =
```

**"Which list do you start with, the slowest or the most frequent?"**

The highest total: runs times duration. In the example, the first query takes only 60.4 ms, but it runs all the time, and it costs the server more than the report. A report of two minutes that runs once at night is often less important than a query of 60 ms that runs a million times.

**"How do you see that the plan has changed?"**

In the report "Regressed Queries", or by asking for queries with several plans. In a test, the procedure from chapter 9 ran with both plans:

```text
query_id  plan_id  Runs  AvgPages  MaxPages
--------  -------  ----  --------  --------
       2        2    21     10983     10983
       2        3   202      1512    300177
```

One query, two plans. The second one has the better average and by far the worse maximum. That's the signature of parameter sniffing.

**"So you force the first plan?"**

Not blindly. Forcing one of them means that either the small customers or the wholesaler suffers. If the procedure runs a few times per second, I attach the hint `RECOMPILE` with `sp_query_store_set_hints`. In the test, both customers then got their own plan, without a change in the code. If it runs a hundred times per second, compiling costs too much. Then I force the plan with the index, because nearly all calls are for small customers, and the wholesaler has to wait until the covering index is there.

**"Does forcing a plan always work?"**

No. If somebody drops the index that the plan needs, the forcing fails, and the optimizer makes a new plan. The query still runs. So a forced plan is a debt with a date: I write down why it's there and check it regularly.

**"Can SQL Server force the last good plan by itself?"**

Yes, with [automatic tuning](https://learn.microsoft.com/en-us/sql/relational-databases/automatic-tuning/automatic-tuning). I switch on `FORCE_LAST_GOOD_PLAN` for the database. When a plan change makes a query clearly worse, SQL Server returns to the old plan, checks whether that helped, and takes it back if it didn't. It needs Query Store and, on my own server, Enterprise edition. It's a safety net for the night, and the cause must still be found.

### 38. The query is fast in Management Studio and slow in the application. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Most likely the two use different plans. Management Studio connects with `ARITHABORT ON`, and .NET with `OFF`. The setting belongs to the key of the plan cache, so my test compiles its own plan, with my value, and the application keeps the old one. So it's usually parameter sniffing in disguise. Other reasons are different parameter types, a local variable instead of a parameter, blocking, and the time to transfer the rows.

**"Then you set ARITHABORT ON in the application, and it's solved?"**

It seems so, because the new setting forces a new plan. The next unlucky first value brings the problem back. I do it the other way round: I run `SET ARITHABORT OFF` in Management Studio, so that I see the plan of the application, and then I repair the cause.

**"How do you run exactly the same query as the application?"**

I copy it from Query Store or Extended Events, with `sp_executesql`, the same parameter types and the same values. If I paste the values into the text or use `DECLARE`, I test another query: a literal uses the histogram, and a variable the average.

## 12. Tuning a query step by step

*This chapter follows one query from the complaint to the proof. The numbers come from a test.*

Customer service says: "The order list of a customer is slow. It takes longer every month." The list belongs to this procedure:

```sql
CREATE OR ALTER PROCEDURE CustomerOrderList
    @Email nvarchar(60), @Year int
AS
SELECT o.OrderId, o.OrderDate, o.Status,
       SUM(l.Quantity * l.Price) AS Total
FROM Customers AS c
JOIN Orders AS o ON o.CustomerId = c.CustomerId
JOIN OrderLines AS l ON l.OrderId = o.OrderId
WHERE c.Email = @Email
  AND YEAR(o.OrderDate) = @Year
GROUP BY o.OrderId, o.OrderDate, o.Status
ORDER BY o.OrderDate DESC;
```

It looks harmless. Before you read on, try to find what's wrong with it. There are at least three points.

### Step 1: agree on the goal

"Slow" isn't a number. We ask: how often does it run, how long does it take, and how fast must it be? The answers here: up to 40 calls per second in the morning, and a goal of 10 ms for a normal customer. There's also a complaint about one special customer, the wholesaler.

### Step 2: measure before you change anything

We take two customers, a normal one and the wholesaler, and save their results. Later, each version must return the same rows. Each version ran 16 times for each customer, after a recompilation:

| Measured | Normal customer | Wholesaler |
| --- | --- | --- |
| Rows | 3 | 32,811 |
| Page reads | 12,028 | 121,146 |
| Duration | 68 to 72 ms | 183 to 212 ms |

70 ms doesn't sound bad. But CPU does nearly all of this work, so 40 calls per second need about three processors for this one procedure.

### Step 3: find where the pages are read

```text
Operator                                       Rows  Estimate   Pages
---------------------------------------------------------------------
Sort                                              3         3       0
  Hash Match (Inner Join)                         3         3       0
    Clustered Index Scan  PK_Customers            1         1   1,021
                filter: CONVERT_IMPLICIT(nvarchar60,c.Email,0)=@Email
                rows read: 100,000
    Stream Aggregate                              3         3
      Compute Scalar                              -         8
        Nested Loops (Inner Join)                 6         8
          Clustered Index Scan  PK_Orders         3         3  10,983
                            filter: datepart(year,o.OrderDate)=@Year
                            rows read: 1,000,000
          Clustered Index Seek  PK_OrderLines     6         8       9
                            seek: OrderId = o.OrderId
                            executed 3 times
```

Two operators read nearly everything for the normal customer: the scan of `Orders` with 10,983 pages and the scan of `Customers` with 1,021. For this customer, the estimates are right. So the optimizer isn't mistaken. It just has no better way.

### Step 4: one change at a time

**Change 1: an index for the orders of a customer.** The key follows the rule of chapter 4: the join column with equality first, then the date.

```sql
CREATE INDEX IX_Orders_Customer_Date
    ON Orders (CustomerId, OrderDate) INCLUDE (Status);
```

12,028 reads become 1,033, and 70 ms become about 15.

**Change 2: an index for the email address.** Customers are found by their address, so it should be unique anyway.

```sql
CREATE UNIQUE INDEX IX_Customers_Email ON Customers (Email);
```

**Predict.** How many reads are left?

There are 448 left, although we expected about 15. The plan shows why:

```text
Operator                                       Rows  Estimate  Pages
--------------------------------------------------------------------
Sort                                              3         3      0
  Stream Aggregate                                3         3
    Compute Scalar                                -         8
      Nested Loops (Inner Join)                   6         8
        Nested Loops (Inner Join)                 3         3
          Index Scan  IX_Customers_Email          1         1    436
                            filter: CONVERT_IMPLICIT(nvarchar60,c.Email,0)=@Email
                            rows read: 100,000
          Index Seek  IX_Orders_Customer_Date     3         3      3
                            seek: CustomerId = c.CustomerId
                            filter: datepart(year,o.OrderDate)=@Year
                            rows read: 8
        Clustered Index Seek  PK_OrderLines       6         8      9
                        seek: OrderId = o.OrderId
                        executed 3 times
```

The new index is *scanned*. The parameter is `nvarchar`, the column is `varchar`, and `CONVERT_IMPLICIT` stands around the column. Without a look at the plan, we would have been satisfied with a small gain and left the real fault in the code.

**Change 3: the type of the parameter.** `@Email varchar(60)`. Now it's 15 reads and about 1 ms.

**Change 4: a range instead of `YEAR(o.OrderDate)`.** For the normal customer, hardly anything changes, because the clerk only had to check eight orders to find three. For the wholesaler, the seek reads one year instead of all three, 139 pages instead of 413.

```sql
CREATE OR ALTER PROCEDURE CustomerOrderList
    @Email varchar(60), @Year int
AS
SELECT o.OrderId, o.OrderDate, o.Status,
       SUM(l.Quantity * l.Price) AS Total
FROM Customers AS c
JOIN Orders AS o ON o.CustomerId = c.CustomerId
JOIN OrderLines AS l ON l.OrderId = o.OrderId
WHERE c.Email = @Email
  AND o.OrderDate >= DATEFROMPARTS(@Year, 1, 1)
  AND o.OrderDate < DATEFROMPARTS(@Year + 1, 1, 1)
GROUP BY o.OrderId, o.OrderDate, o.Status
ORDER BY o.OrderDate DESC;
```

### Step 5: look at the second customer

| After change | Normal: reads | Normal: ms | Wholesaler: reads | Wholesaler: ms |
| --- | --- | --- | --- | --- |
| Start | 12,028 | 68 to 72 | 121,146 | 183 to 212 |
| 1, index on orders | 1,033 | 14 to 16 | 100,281 | 170 to 177 |
| 2, index on email | 448 | 13 to 16 | 99,696 | 169 to 181 |
| 3, parameter type | 15 | about 1 | 99,263 | 159 to 169 |
| 4, range of dates | 15 | about 1 | 98,989 | 126 to 138 |
| 5, only 50 orders | 15 | below 1 | 158 | below 1 |

After four good changes, the wholesaler still waits. The plan shows 32,811 searches in `OrderLines`, one for each order of the year, and an estimate of 3 orders. This plan was compiled for the wholesaler, so it isn't an old plan. But the optimizer knows only the email address. It can't know which customer number belongs to it, so it takes the average number of orders.

Can we help it? In a test, the procedure first read the customer number into a variable and then ran the list with `OPTION (RECOMPILE)`. Now the optimizer saw customer 1 in the histogram, expected 57,006 orders and read `OrderLines` once with a hash join. The reads fell from 98,989 to 10,672. But the duration was 167 to 254 ms, no better than before. The many small seeks hit pages in memory, and the scan had to look at all 2.5 million lines.

So this version was thrown away. Even with a perfect plan, the lines of 32,811 orders must be added up.

So the question is no longer technical: who reads 32,811 orders on a screen? Nobody does. The list shows 50 and a button for more. The procedure now finds the 50 newest orders first and adds up only their lines:

```sql
CREATE OR ALTER PROCEDURE CustomerOrderList
    @Email varchar(60), @Year int
AS
WITH Newest AS (
    SELECT TOP (50) o.OrderId, o.OrderDate, o.Status
    FROM Customers AS c
    JOIN Orders AS o ON o.CustomerId = c.CustomerId
    WHERE c.Email = @Email
      AND o.OrderDate >= DATEFROMPARTS(@Year, 1, 1)
      AND o.OrderDate < DATEFROMPARTS(@Year + 1, 1, 1)
    ORDER BY o.OrderDate DESC, o.OrderId DESC
)
SELECT n.OrderId, n.OrderDate, n.Status, t.Total
FROM Newest AS n
CROSS APPLY (SELECT SUM(l.Quantity * l.Price) AS Total
             FROM OrderLines AS l WHERE l.OrderId = n.OrderId) AS t
ORDER BY n.OrderDate DESC, n.OrderId DESC;
```

This is change 5 in the table. The sort is gone as well, because the index delivers the newest orders first. It changes the contract of the procedure, so the team of the application must agree.

### Step 6: prove it

1. **The same result.** The saved rows from the start and the rows after each change were compared, and they were equal. For change 5, the first 50 were equal.
2. **Several runs and several customers,** not one lucky value.
3. **The price.** Two new indexes make each new order and each new customer a little more expensive, and take space. For this table, the readers win clearly.
4. **After the release,** we compare Query Store before and after, on the real server: duration, reads and number of plans. A test on a laptop proves that it can be faster. Only production proves that it is.

**Remember:** Goal, measurement, plan, one change, measurement again. And the largest gain is often in the question, not in the index.

### 39. How do you tune a slow query?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I first ask how fast it must be and how often it runs. Then I measure reads, CPU and duration with real parameter values, and I save the result. In the actual plan, I look for the operator with the most reads and for the first wrong estimate. I change one thing, for example a condition, an index or the statistics, and measure again. At the end, I check that the result is the same and what the change costs for writes, and I watch it in production.

**"Why only one change at a time?"**

Because otherwise I don't know which one helped. In this example, the index on the email address seemed useful and still had a fault in front of it. With five changes at once, we would keep indexes that do nothing, and nobody would dare to remove them later.

**"A plan was just compiled for this value, and the estimate is still wrong. How can that be?"**

The value doesn't tell the optimizer what it needs. In this example, the parameter is an email address, and the number of orders depends on the customer number behind it. The same happens with a local variable, or with a type column that is joined by its name. I can read the number first and run the main query with it and `RECOMPILE`. In the test, this repaired the plan and the reads, but not the duration, so measuring decides.

**"You may change neither the query nor the application. What is left?"**

More than people think: an index, updated statistics, a hint or a forced plan through Query Store, and a computed column that matches the expression. If the parameter has the wrong type, I can even change the column to `nvarchar`, but that's a larger change with its own risks.

**"When do you stop?"**

When the goal is reached. This query now takes less than a millisecond. I could still save two reads, but the next query in the list costs the server more.

**"How do you test an index before it goes to production?"**

On a copy with similar size and distribution, never on ten rows. I compare the plans of the important queries of this table, not only of the slow one, because a new index can change others as well. I also measure the inserts. Then I create it at a quiet time, with `ONLINE = ON` if the edition allows it.

### 40. How do you create an index on a huge table without stopping the shop?

**Say this:** With `ONLINE = ON`, readers and writers can continue. It needs short locks at the beginning and the end, extra space and a lot of log. With `RESUMABLE = ON`, I can pause it and continue later. Both need Enterprise edition, or Azure SQL. In Standard edition, I need a maintenance window, because creating the index blocks the writers.

**"Online, and still the shop stood still for a minute. How is that possible?"**

The short lock at the end has to wait for a long transaction that uses the table. And while it waits, every writer who comes later waits behind it, and when an index is rebuilt, the readers as well. The option `WAIT_AT_LOW_PRIORITY`, which `CREATE INDEX` has had since SQL Server 2022, solves this: the index operation lets the others pass, and after a time that I choose, it gives up or stops the blockers.

**"The build has run for three hours and must stop. What happens?"**

A normal build is rolled back, and the work is lost. A resumable one can be paused and continued later, but until then the unfinished index takes space, and every write must maintain it. Before I start, I check the free space, the log and the delay of the secondary servers, because they must write the same log. I decide in advance at which value I pause. And the index is created before the release that needs it, never while the application starts.

## 13. Large tables: columnstore, partitions, compression

*Asked in 4 of the 31 sources*

The report asks for the revenue of each product, over all 2.5 million lines. No seek can help, because every line is needed. But only three of the columns are.

A **columnstore index** cuts the cards into strips: all products on one pile, all quantities on another, all prices on a third. Equal and similar values lie together, so they can be compressed very well. The report takes only the three piles that it needs.

```sql
CREATE NONCLUSTERED COLUMNSTORE INDEX CS_OrderLines
    ON OrderLines (ProductId, Quantity, Price);
```

| Source | Page reads | Duration |
| --- | --- | --- |
| Table, as before | 10,530 | 214 to 220 ms |
| Columnstore index | 2,601 | 8 to 12 ms |

The index takes 1,257 pages on disk, an eighth of the table. The reads are counted differently for columnstore, so they don't match this number. The rest of the gain comes from **batch mode**: operators work on about 900 rows at once instead of one. The time for the table already contains batch mode, because this server is an Enterprise edition. Without it, the same query took 732 to 737 ms.

**Remember:** Rowstore for "find this order", columnstore for "add up this column".

### 41. When do you use a columnstore index?

**Say this:** For reports that read a few columns of very many rows: sums, averages, groups. A clustered columnstore index is a good form for a large fact table. A nonclustered one can stand on a normal table, so that reports and orders share it. For searching single rows, the B-tree stays better.

**"How do you get a rowgroup, and why does it matter?"**

SQL Server cuts the table into groups of up to 1,048,576 rows and stores each column of a group as a segment. For each segment, it knows the smallest and the largest value. If I ask for December, it can skip all segments that end before. That works well only if the data was loaded roughly in the order of the date.

**"What happens with single inserts and updates?"**

They go into the **deltastore**, a normal B-tree, until enough rows are there to compress. An update in a compressed group is a deletion and an insert, and the old row is only marked. With many updates, the index slowly gets worse and needs maintenance. So I use it for data that is mostly added.

### 42. Does partitioning make queries faster?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Mostly no, and that's not its purpose. Partitioning divides a table, for example by month, so that I can remove or load a whole month in a moment. A query gets faster only if its condition contains the partition column, so that the other partitions are skipped. A search without it can even get slower, because it must look into every partition.

In a test, the orders were divided by year. The sum for 2025 read 3,609 pages instead of 10,983, because two partitions were skipped. But the search for one order by its number needed 9 reads instead of 3, because the clerk had to look into three boxes.

**"An index on the date would also help the sum. Why partition at all?"**

For the sum, I'd take the index. I partition because of the life of the data: deleting ten million old rows takes hours and fills the log, while `TRUNCATE TABLE ... WITH (PARTITIONS (...))` takes a moment. Maintenance and compression can also be done for single partitions.

**"What is the trap with unique keys?"**

A unique index can only be divided like the table if the partition column is part of its key. So the key becomes `(OrderId, OrderDate)`, and the database no longer guarantees that `OrderId` alone is unique. Without the date in the key, the index isn't *aligned*, and then the quick removal of a partition isn't possible.

### 43. What does data compression do?

**Say this:** Row compression stores numbers and texts in as few bytes as possible. Page compression also stores repeated values of a page only once. Fewer pages mean fewer reads and more data in memory, and the price is CPU for writing and reading. All editions have had it since SQL Server 2016 SP1.

**"How much does it bring?"**

It depends on the data, and `sp_estimate_data_compression_savings` estimates it for a table. In the test, the orders with page compression needed 5,113 pages instead of 10,983. I'd use it for large tables and old partitions, and I'd be careful with a table that is updated all the time.

## 14. Quick answers to rarer questions

*Each of these came up in only a few sources. A short answer is usually enough.*

### 44. What are index hints, and when do you use them?

**Say this:** `WITH (INDEX (...))` forces an index, `FORCESEEK` forces a seek, and `OPTION (HASH JOIN)` a join type. They take away the optimizer's choice, for all values and for the future. I use them to test an idea. In production, a hint is my last step, and I prefer Query Store for it, because there it's visible and easy to remove.

**"What happens to the query if somebody renames the index?"**

It fails with error 308, because the index in the hint doesn't exist. That's worse than a slow query.

### 45. Why does the plan cache fill with plans that are used once?

**Say this:** Because an application builds the values into the text of the query. Then each text gets its own plan, and compiling costs CPU. Parameters solve it and protect against injection. If I can't change the application, the setting `optimize for ad hoc workloads` stores only a small stub at the first call.

**"Would forced parameterization help?"**

Yes, it replaces literals with parameters for the whole database. But then parameter sniffing can appear where each value had its own plan before, and filtered indexes stop working for these queries. So I'd test it first.

### 46. Which tools do you use to find and tune slow queries?

**Say this:** Query Store for the history, the `sys.dm_` views for the present, the actual plan for a single query, and Extended Events when I need every call of something, for example all statements longer than two seconds or all deadlocks. SQL Server Profiler is the old tool for that. It's [deprecated](https://learn.microsoft.com/en-us/sql/tools/sql-server-profiler/sql-server-profiler) and can slow down a server.

**"And the Database Engine Tuning Advisor?"**

It suggests indexes for a list of queries, but it often suggests too many, with many included columns. I treat it as a source of ideas, like the missing-index hints.

### 47. What does NOLOCK have to do with tuning?

**Say this:** People use it as a tuning tool, but it doesn't make a query read less. It only avoids waiting for locks, and it can return data that is rolled back later, miss rows or read them twice. If readers and writers block each other, I look at the indexes and the length of the transactions first, and then at `READ_COMMITTED_SNAPSHOT`.

**"How can a missing index cause blocking?"**

An `UPDATE` without a fitting index scans the table and takes locks on many rows on its way. So two updates of different orders can wait for each other. With an index, each touches only its own row.

### 48. How many files should tempdb have?

**Say this:** The usual advice is one data file per processor core, [up to eight, all of the same size](https://learn.microsoft.com/en-us/sql/relational-databases/databases/tempdb-database). Many sessions that create temp tables at the same time would otherwise wait for the same pages. The setup program has suggested this since SQL Server 2016. If I see `PAGELATCH` waits on tempdb with eight files, I add more in groups of four.

**"What uses tempdb, apart from temp tables?"**

Spills of sorts and hash joins, table variables, row versions for snapshot isolation, online index operations and spools. So a full tempdb can have its cause in one bad estimate.

### 49. Which typical EF Core problems do you find by tuning SQL?

**Say this:** The N+1 problem: one query for the orders, and then one for the lines of each order. Whole entities where three columns are needed. String parameters of the wrong type. And several `Include` calls that multiply rows. I log the SQL of a page, count the statements, and look at the plan of the largest one.

**"How do you find N+1 if each query is fast?"**

By the number of executions. In Query Store, a query with 3 reads and 5,000 runs stands beside a page that was opened a hundred times. No plan shows it, because each single plan is perfect. Case 8 in chapter 15 is such a list.

### 50. Is Standard edition enough for good performance?

**Say this:** For most applications, yes. Partitions, compression, Query Store and columnstore have been in every edition since SQL Server 2016 SP1, although columnstore is limited in Standard: at most two processors for a query and a smaller cache. Missing are online index operations, batch mode for normal tables, memory grant feedback, automatic tuning and the automatic use of indexed views. In SQL Server 2025, Standard uses [up to 32 cores and 256 GB of memory for its data cache](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025). Before I ask for Enterprise, I look for bad queries.

### 51. What is new in SQL Server 2025 for tuning?

**Say this:** For me, the most useful are separate plans for optional parameters, which repair the typical search procedure, and *optimized locking*, which holds fewer locks during large changes. It needs accelerated database recovery and must be [switched on for each database](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optimized-locking). The hint `ABORT_QUERY_EXECUTION` blocks a known bad query without touching the application. In Enterprise edition, DOP feedback finds a better number of processors for a query by default.

**"Do you get all this by installing the new version?"**

Not all of it. Many improvements need compatibility level 170, and a database from an older server keeps its old level. I raise it as a separate step, with Query Store before and after.

## 15. Practise: diagnose, design, decide

### What is wrong here?

Eight cases, as an interviewer would put them on the table. For each one, say aloud: what do you see, what is the cause, and what do you check or change next? The solutions come after the cases.

**Case 1.** The table has an index on `(OrderDate, CustomerId) INCLUDE (Amount)`. "It's an index seek, so the query is fine, isn't it?"

```sql
SELECT OrderId, Amount
FROM Orders
WHERE CustomerId = 4711 AND OrderDate >= '2025-01-01';
```

```text
Operator                             Rows  Estimate  Pages
----------------------------------------------------------
Index Seek  IX_Orders_Date_Customer     3         5  1,265
        seek: OrderDate >= @2 and CustomerId >= @1
        filter: CustomerId=@1
        rows read: 328,103
```

**Case 2.** The index is on `(Status, OrderDate) INCLUDE (CustomerId, Amount)`, and 1,500 orders are open.

```sql
EXEC sp_executesql
    N'SELECT TOP (20) OrderId, OrderDate, Amount FROM Orders
      WHERE Status = @status ORDER BY OrderDate',
    N'@status nvarchar(4000)', @status = N'Open';
```

```text
Operator                              Rows  Estimate  Pages
-----------------------------------------------------------
Sort (TopN Sort)                        20        20      0
  Index Scan  IX_Orders_Status_Date  1,500     1,500  5,236
            filter: CONVERT_IMPLICIT(nvarchar10,Status,0)=@status
            rows read: 1,000,000
warning: PlanAffectingConvert CONVERT_IMPLICIT(nvarchar10,Status,0)=@status
```

**Case 3.** "This procedure usually takes a few milliseconds. For cancelled orders, it's slow." The index is on `Status`.

```sql
CREATE PROCEDURE OrdersByStatus @Status varchar(10) AS
SELECT OrderId, CustomerId, Amount FROM Orders WHERE Status = @Status;
```

```text
Operator                          Rows  Estimate   Pages
--------------------------------------------------------
Nested Loops (Inner Join)       19,960     1,500
  Index Seek  IX_Orders_Status  19,960     1,500      60
            seek: Status = @Status
  Key Lookup  PK_Orders         19,960     1,500  57,368
            executed 19,960 times
missing index (73%): Orders (Status) INCLUDE (CustomerId, Amount)
```

**Case 4.** The application sends 20,000 order numbers as a JSON array.

```sql
DECLARE @ids nvarchar(max) = (SELECT J FROM Param);   -- 20,000 IDs as JSON
SELECT o.OrderId, o.Amount
FROM OPENJSON(@ids) WITH (Id int '$') AS i
JOIN Orders AS o ON o.OrderId = i.Id;
```

```text
Operator                                      Rows  Estimate   Pages
--------------------------------------------------------------------
Nested Loops (Inner Join)                   20,000        50
  Table-valued function  OPENJSON_EXPLICIT  20,000        50
  Clustered Index Seek  PK_Orders           20,000        50  57,482
            seek: OrderId = OPENJSON_EXPLICIT.Id
            executed 20,000 times
```

**Case 5.** The index is on `CustomerId`.

```sql
SELECT OrderId, Amount
FROM Orders
WHERE CustomerId = 3 AND Amount > 480;
```

```text
Operator                           Rows  Estimate  Pages
--------------------------------------------------------
Nested Loops (Inner Join)            41       201
  Index Seek  IX_Orders_Customer  1,000     1,000      6
            seek: CustomerId = 3
  Key Lookup  PK_Orders              41       201  2,858
            filter: Amount>480.00
            rows read: 1,000
            executed 1,000 times
missing index (100%): Orders (CustomerId, Amount)
```

**Case 6.** "The product page shows the best sale of each product. It takes seconds, and SQL Server suggests no index."

```sql
SELECT p.Name, x.OrderId
FROM Products AS p
OUTER APPLY (SELECT TOP (1) l.OrderId FROM OrderLines AS l
             WHERE l.ProductId = p.ProductId
             ORDER BY l.Price DESC, l.OrderId DESC) AS x;
```

```text
Operator                                          Rows   Estimate      Pages
----------------------------------------------------------------------------
Nested Loops (Left Outer Join)                   1,000      1,000
  Clustered Index Scan  PK_Products              1,000      1,000         10
  Sort (TopN Sort)                               1,000      1,000          0
    Index Spool (Eager Spool)                2,500,000  2,500,000  7,527,084
      Compute Scalar                                 -  2,500,000
        Clustered Index Scan  PK_OrderLines  2,500,000  2,500,000     10,530
```

**Case 7.** No plan this time. "This export is slow. Should we add an index?"

| Rows | Duration | CPU time | Page reads | Top wait of the session |
| --- | --- | --- | --- | --- |
| 200,000 | 2,187 ms | 126 ms | 2,207 | `ASYNC_NETWORK_IO`, 2,060 ms |

**Case 8.** The list from `sys.dm_exec_query_stats`, sorted by reads. In the same time, the page with the orders was opened 100 times. "The report at the bottom needs an index, right?"

```text
Runs  Pages  PagesPerRun  Query
----  -----  -----------  ------------------------------------------------------------
5000  15072            3  SELECT @x = COUNT(*) FROM OrderLines WHERE OrderId = @id
   1  10530        10530  SELECT @x = SUM(Quantity) FROM OrderLines WHERE ProductId =
```

### What can this index do?

There is one index: `(CustomerId, Status, OrderDate)`. For each query, say what happens: a seek, a scan or an additional step?

```sql
/* 1 */ SELECT OrderId FROM Orders
        WHERE CustomerId = 4711 AND OrderDate >= '2025-01-01';
/* 2 */ SELECT OrderId FROM Orders
        WHERE Status = 'Open' AND CustomerId = 4711;
/* 3 */ SELECT OrderId FROM Orders WHERE Status = 'Open';
/* 4 */ SELECT OrderId FROM Orders
        WHERE CustomerId = 4711 ORDER BY Status, OrderDate;
/* 5 */ SELECT OrderId FROM Orders
        WHERE CustomerId = 4711 ORDER BY OrderDate;
/* 6 */ SELECT OrderId, Amount FROM Orders WHERE CustomerId = 4711;
/* 7 */ SELECT OrderId FROM Orders WHERE CustomerId + 0 = 4711;
/* 8 */ SELECT MAX(OrderDate) FROM Orders
        WHERE CustomerId = 1 AND Status = 'Shipped';
```

### Design the index

Write the `CREATE INDEX` statement on paper, and explain each column.

1. The page of a customer shows the five newest *open* orders, with date and amount.
2. The warehouse always takes the ten oldest open orders of all customers.
3. A report shows the revenue per month of a year.
4. The 20 largest orders since 20 December from customers in Leeds. Leeds has 10,000 of the 100,000 customers, only 3,643 orders are that new, and `Customers` has an index on `City` that includes `Name`. Which index on `Orders` do you create?
5. Which products were never sold?

### Scenario 1: it was fast yesterday

**"The page with the orders has needed ten seconds since this morning. Nobody deployed anything. What do you do?"**

First I check whether it's still slow and for whom. Then I look at the running requests. If they're blocked, it's a matter of locks. If they're working, I open Query Store and compare the query today and yesterday. If the plan is a different one, I have a strong suspect. If the plan is the same, I compare the number of rows, the number of runs and the waits.

**"The plan is new since 2 a.m."**

At night, a job probably updated the statistics or rebuilt indexes, and the plans were compiled again. The first call after that decided the new plan. I compare the compiled value with a typical one, and the estimates with the actual rows. In Query Store, I check that the plan of yesterday was good on average *and* in its maximum. If it was, I force it, so that the shop runs again. That takes a minute and can be undone.

**"You force it, and the shop is fast. Done?"**

The incident is over, but the cause isn't gone. I look for why two plans are possible: usually uneven data and an index that doesn't cover. I repair that, remove the forced plan, and check for a week that it stays good. And I add an alert for queries whose plan changes and whose duration rises at the same time.

**"What if there had been no Query Store?"**

Then I'd have only the current plan in the cache. I'd save it, remove just this plan, with `sp_recompile` for a procedure or `DBCC FREEPROCCACHE` and the plan handle for a query of the application, and see whether the next one is better. That's a gamble, because I don't control who comes first. After that, I'd switch on Query Store, so that the next case isn't a guess.

### Scenario 2: seven indexes

**"This is our table `Orders`. Inserts have become slow. Which indexes would you remove?"**

```text
1  clustered, primary key (OrderId)
2  (CustomerId)
3  (CustomerId, OrderDate)
4  (CustomerId, OrderDate) INCLUDE (Amount)
5  (OrderDate, CustomerId)
6  (Status)
7  UNIQUE (InvoiceNumber)        no reads since the last restart
```

Numbers 2 and 3 are contained in number 4, so they are the first candidates. Number 5 has the same columns in another order, but it serves a different question, all orders of a period. It stays if somebody asks this.

Number 6 is probably hardly useful, because most orders have the same status. If only the open ones matter, a small filtered index replaces it. Number 7 has no reads and still stays, because it guarantees that no invoice number exists twice.

**"You removed number 2, and one query got slower. How can that be?"**

Number 2 is narrower, so more entries fit on a page. A query that only counts orders per customer reads fewer pages with it. Usually the difference is small. I look at how often this query runs, and then I decide whether it deserves its own index. Another reason can be a hint in the code that names the index. Then the query fails completely, so I search the code for the name before I drop anything.

**"And what if the inserts are still slow afterwards?"**

Then I measure an insert like any other statement: its waits, its log and its plan. Triggers, foreign keys without a supporting index on the other table, a log on a slow disk or many tiny transactions are the usual reasons. The indexes were only the first suspicion.

### Scenario 3: the slow report

**"The sales report reads two years of orders and takes four minutes. It runs at noon and slows down the shop. Which index do you add?"**

For today, I move the report to the evening, so that the shop can breathe. Then I look for the lasting solution, and that's perhaps no index at all. The report needs a large part of the table, so a seek doesn't help. I first ask who reads it and how fresh the numbers must be. If yesterday's numbers are enough, a table with sums per day, filled at night, makes the report fast and frees the shop.

**"They want the numbers of today."**

Then I see three ways. A nonclustered columnstore index makes such sums much faster, and it stays in the same database. A readable secondary server takes the work away from the shop, usually with a delay of a few seconds. Or I combine: finished days come from the table with sums, and only today is calculated from the orders.

**"Which one do you choose?"**

The combination, if the definition of the sums is stable, because it needs no new hardware and little extra work for each order. If the users want to group by anything they like, the columnstore index. I'd test it with the inserts of a busy hour, because it's one more index that they must maintain. The second server costs the most, so I choose it when several reports have the same problem.

**"The numbers of a past day change, because orders are cancelled later."**

Then the sum of that day must be calculated again. I collect the days that were touched, and the job rebuilds only those. And the business must say what it wants to see: the revenue as it was reported, or as it is known today. No index can answer that.

### Scenario 4: thirty teams, one problem

**"You're responsible for the platform. Every month, another team brings a slow query to production. What do you change?"**

I look at the last ten incidents first, because I want to know what they have in common. Usually, it's a small number of patterns: tests with too little data, wrong parameter types, missing indexes for new queries, and lists without a limit.

Then I make the right way the easy way. A test database with realistic size and uneven data. The SQL of each page visible during development. A check in the pipeline that counts the statements of a request and warns about conversions and lists without a limit. And a dashboard per team with its own ten most expensive queries.

**"Would you review every query yourself?"**

No, I'd become the bottleneck. I review the design of large tables and the indexes on them, because those are hard to change later. For everything else, the teams get tools, a short guide and somebody they can ask. After some months, I check with the numbers whether the incidents have become fewer. If not, my measure was wrong, and I change it.

**"A team wants to leave SQL Server, because it's too slow."**

I ask to see the slowest query first. Often the problem moves with them, because a missing index is also missing in the new database. If their need is really different, such as full-text search or billions of events, another store can be right. Then I talk about the price: a second system to run, and data that must be kept equal in two places.

### Solutions to the cases

**Case 1: a seek that reads a third of the table's entries.** Only the date limits the seek, and the customer is checked in 328,103 rows. The equality column must come first: `(CustomerId, OrderDate) INCLUDE (Amount)`. Then the query needs 3 reads:

```text
Operator                             Rows  Estimate  Pages
----------------------------------------------------------
Index Seek  IX_Orders_Customer_Date     3         5      3
        seek: CustomerId = @1 and OrderDate >= @2
```

**Case 2: an implicit conversion.** The parameter is `nvarchar`, the column `varchar`. So SQL Server converts a million entries, and because it scans, the order of the index is lost as well, and it must sort. With `@status varchar(10)`, it's 3 reads:

```text
Operator                             Rows  Estimate  Pages
----------------------------------------------------------
Top                                    20        20
  Index Seek  IX_Orders_Status_Date    20        20      3
            seek: Status = @status
```

**Case 3: parameter sniffing.** The plan was compiled for a status with 1,500 rows, the open orders. Cancelled ones are 19,960. The signs are the wrong estimate and the complaint that it's slow only for some values. Old statistics would look the same, so I compare the two values in the properties of the plan: it was compiled for `Open` and runs for `Cancelled`. A new plan reads 10,983 pages instead of 57,428. The lasting fix is an index on `Status` that includes `CustomerId` and `Amount`.

**Case 4: an estimate from nowhere.** SQL Server knows nothing about the content of the JSON and assumes 50 rows. 20,000 came, so nested loops made 20,000 searches. I put the values into a temp table with a primary key first. Now it has statistics, and the plan is a merge join with about 11,000 reads. The table for the values could also be a table-valued parameter, but that has no statistics either.

```sql
DECLARE @ids nvarchar(max) = (SELECT J FROM Param);
CREATE TABLE #Ids (Id int PRIMARY KEY);
INSERT INTO #Ids SELECT Id FROM OPENJSON(@ids) WITH (Id int '$');
SELECT o.OrderId, o.Amount
FROM #Ids AS i JOIN Orders AS o ON o.OrderId = i.Id;
```

**Case 5: a lookup that only filters.** The clerk walks to the box 1,000 times to look at the amount, and throws most of the cards away. With `Amount` in the index, as a second key column, no lookup is left:

```text
Operator                               Rows  Estimate  Pages
------------------------------------------------------------
Index Seek  IX_Orders_Customer_Amount    41       201      3
        seek: CustomerId = @1 and Amount > @2
```

**Case 6: an Eager Index Spool.** SQL Server builds its own index on 2.5 million lines in tempdb, uses it for this one query and throws it away. The next call builds it again. The spool tells you exactly which index is missing: the search column `ProductId`, then the sort. With an index on `(ProductId, Price, OrderId)`, the 7.5 million reads become 3,000:

```text
Operator                                  Rows  Estimate  Pages
---------------------------------------------------------------
Nested Loops (Left Outer Join)           1,000     1,000
  Clustered Index Scan  PK_Products      1,000     1,000     10
  Top                                    1,000     1,000
    Compute Scalar                           -     1,000
      Index Seek  IX_OrderLines_Product  1,000     1,000  3,000
                    seek: ProductId = p.ProductId
                    executed 1,000 times
```

**Case 7: the client is slow.** The query used the processor for only a small part of the time, and it waited until the client took the rows. No index helps. I look at the code that reads the export: does it write each row to a remote file, or call a service for each one? And I ask whether the export needs all 200,000 rows.

**Case 8: N+1.** The report reads 10,530 pages once. That may deserve an index on `ProductId`. But the first line is the bigger problem: 5,000 runs of a query with 3 reads. For 100 page views, that's 50 runs per page, one for each order in the list. Each is perfect, and together they cost more than the report, plus 5,000 round trips through the network. The fix is in the application: one query that loads the lines of all orders of the page.

### What the index can do: the answers

| Query | What happens | Reads |
| --- | --- | --- |
| 1 | A seek on the customer. The date is only checked, because `Status` is missing between them. | 3 |
| 2 | A seek on both columns. The order of the conditions in the text doesn't matter. | 3 |
| 3 | A scan of the whole index, because the first column is missing. | 4,109 |
| 4 | A seek without a sort. The entries of one customer are sorted exactly like this. | 3 |
| 5 | A seek and a sort. Within a customer, the entries are sorted by status first. | 3 |
| 6 | A seek and eight lookups, because `Amount` isn't in the index. | 27 |
| 7 | A scan, because of the calculation on the column. | 4,109 |
| 8 | A seek to the last entry, and it reads only this one. | 3 |

### Design the index: the answers

**Task 1.** Two equality columns, then the sort, and the amount is only shown:

```sql
CREATE INDEX IX_Orders_Customer_Status_Date ON Orders (CustomerId, Status, OrderDate)
    INCLUDE (Amount);
```

```text
Operator                                      Rows  Estimate  Pages
-------------------------------------------------------------------
Top                                              5         5
  Index Seek  IX_Orders_Customer_Status_Date     5         5      3
            seek: CustomerId = 1 and Status = 'Open'
```

A filtered index is just as right: `(CustomerId, OrderDate) INCLUDE (Amount, Status) WHERE Status = 'Open'`. It took 10 pages for the whole table and needed 2 reads. I choose the full one if the page also shows other orders, or if the application sends the status as a parameter.

**Task 2.** Open orders are a small, fixed part, so a filtered index is enough. It's sorted by the date and read from the beginning. The filter column is included, which the documentation [recommends when the query also returns it](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-filtered-indexes) or a tool might compare it differently:

```sql
CREATE INDEX IX_Orders_Open_Date ON Orders (OrderDate, OrderId)
    INCLUDE (CustomerId, Status)
    WHERE Status = 'Open';
```

```text
Operator                           Rows  Estimate  Pages
--------------------------------------------------------
Top                                  10        10
  Index Scan  IX_Orders_Open_Date    10        10      2
```

**Task 3.** The range of dates is the key, and the amount is included. The query still reads a third of a million entries, but from a narrow index: 1,104 pages instead of 10,983. If the report runs often, a columnstore index or a table with sums is better.

```sql
CREATE INDEX IX_Orders_Date ON Orders (OrderDate) INCLUDE (Amount);
```

```sql
SELECT DATETRUNC(month, OrderDate) AS Month, SUM(Amount) AS Total
FROM Orders
WHERE OrderDate >= '2025-01-01' AND OrderDate < '2026-01-01'
GROUP BY DATETRUNC(month, OrderDate);
```

**Task 4.** This one has two good answers, and only the numbers decide:

```sql
SELECT TOP (20) c.Name, o.OrderDate, o.Amount
FROM Customers AS c
JOIN Orders AS o ON o.CustomerId = c.CustomerId
WHERE c.City = N'Leeds' AND o.OrderDate >= '2025-12-20'
ORDER BY o.Amount DESC;
```

With `(CustomerId, OrderDate) INCLUDE (Amount)`, the optimizer would have to do 10,000 seeks, one for each customer in Leeds. It preferred to scan the whole index, 3,846 reads. With `(OrderDate) INCLUDE (CustomerId, Amount)`, the last days are only 3,643 entries, 18 reads:

```text
Operator                            Rows  Estimate  Pages
---------------------------------------------------------
Sort (TopN Sort)                      20        20      0
  Merge Join (Inner Join)            325       399      0
    Index Seek  IX_Customers_City  9,999    10,000     72
                seek: City = N'Leeds'
    Sort                           3,643     3,645      0
      Index Seek  IX_Orders_Date   3,643     3,645     18
                    seek: OrderDate >= '2025-12-20'
```

If the question were "all orders of the customers in one *small* place in the last three years", the first index would win. The better start is the condition that leaves fewer rows.

**Task 5.** `NOT EXISTS` with an index on `OrderLines (ProductId)`. It looks for one line per product and stops at the first:

```sql
CREATE INDEX IX_OrderLines_Product ON OrderLines (ProductId);
```

```sql
SELECT p.ProductId, p.Name FROM Products AS p
WHERE NOT EXISTS (SELECT * FROM OrderLines AS l WHERE l.ProductId = p.ProductId);
```

It needed 3,002 reads for the lines, instead of a scan of 10,530 pages.

## 16. The last day before the interview

*Don't learn anything new today. Try to remember first, and look things up after that.*

### Draw the map

Say each step as a sentence: "I measure reads before I change anything." Fill in the seven gaps in pencil. The full map is on the next page.

![Map of the topic with seven gaps](images/tuning-map-gaps.svg)

*Gaps 1 to 3: which step is missing? Gaps 4 to 7: what is the cause, or the fix?*

### Finish the sentence

Cover the right side.

| Chapter | Start | End |
| --- | --- | --- |
| 1 | I compare logical reads, because ... | they don't depend on the cache or on other users |
| 1 | A scan is fine when ... | the query needs a large part of the table |
| 2 | The clustered key should be ... | narrow, unique, unchanging and growing |
| 2 | Every nonclustered index also holds ... | the clustered key |
| 3 | An index that finds many rows but doesn't cover ... | is usually ignored, because lookups are expensive |
| 4 | First the columns with `=`, then ... | the range or the sort |
| 4 | `TOP (10)` with `ORDER BY` is fast when ... | the index already has this order, so no sort is needed |
| 5 | A function around the column ... | prevents the seek |
| 5 | An `nvarchar` parameter and a `varchar` column mean ... | the column is converted |
| 6 | A filtered index isn't used for ... | a parameter |
| 7 | In a plan, I look for the first ... | big difference between estimate and reality |
| 7 | Nested loops are good for few rows, and a hash join for ... | large inputs without a useful order |
| 8 | A histogram has at most ... | 200 steps, for the first column only |
| 8 | Today's rows get a low estimate, because ... | the histogram ends before them |
| 9 | The plan is made for ... | the first value, and used for all others |
| 9 | A covering index helps against sniffing, because ... | one plan is then good for all values |
| 10 | Every index makes each insert and delete ... | slower, and it takes space and log |
| 10 | A missing-index suggestion doesn't know ... | my other indexes or the price for writes |
| 10 | After a full rebuild, random inserts ... | split nearly every page |
| 11 | Long duration and little CPU means ... | waiting |
| 11 | In Query Store, I start with ... | the highest total time, runs times duration |
| 11 | Fast in Management Studio and slow in the application usually means ... | two different plans |
| 13 | Partitioning is for ... | loading and removing data, not for speed |

### The full map

![Map of the topic: the way from the complaint to the proof, the usual causes and their fixes](images/tuning-map.svg)

*The blue row is the way from the complaint to the proof. Below it are the signs in a plan, with cause and fix.*

### Your half minute

Many interviews start with "How do you handle a slow query?" Here is an answer that opens the door to everything in this book. Say it in your own words, not by heart, and only as far as it's true for you.

**Say this:** I ask how fast it must be, and I measure first: duration, CPU and page reads. If it's mostly waiting, I look for the blocker. If it's working, I open the actual plan and look for the operator that reads the most and for the first wrong estimate. Usually it's an index, a condition, old statistics or a plan made for another value. I change one thing, compare the result, and measure again.

Keep one sentence for the follow-up: "And I ask whether the query needs all these rows at all."

### The same question at different levels

Everybody is asked "How do you make this query faster?", and the interviewer listens for how far the answer goes.

| Level | What the answer shows |
| --- | --- |
| Basic | "I add an index on the column in the `WHERE`." |
| Senior | The plan, the order of the columns, a covering index, and a measurement before and after. |
| Staff | Which values are slow, what the writes pay, how it's released without risk, and why the team didn't notice earlier. |
| Principal | Which rule, tool or test prevents this kind of query in all teams, and when another way of storing the data is right. |

### From your own work

An example that you lived through is stronger than any definition. Prepare one for each of these, with numbers, and be honest about what you didn't know at first:

- A query that you made faster. What was the goal, what did you measure, and what was the real cause?
- An index that you removed, or decided not to create. What was the reason?
- A slow system where the database was innocent. How did you prove it?

### When somebody shows you a plan

1. Ask what the query should do, and how often it runs.
2. Say what you see before you say what you'd do: "This scan reads a million rows and returns eight."
3. Compare the estimate and the actual rows, from right to left.
4. Name two possible causes, and how you'd find out which one it is.
5. Suggest one change, and say what it costs and how you'd prove it.

### If you don't know the answer

You will get a question that isn't in this book. Then go back to the clerk and ask yourself four things: How is this box or register sorted? How many bundles must be lifted? What does the note on the lid say, and is it still true? Is the clerk working or waiting?

Then say what you know and what you'd check: "I'm not sure how this operator works inside. I see that it runs 1,000 times, so I'd look at what it reads each time and whether an index makes it unnecessary."

## All the questions

Print these pages and use them without the book. Answer aloud, and put a mark beside each question where you got stuck. A star marks a main question. The follow-ups are under each numbered question.

<!-- questions -->

#### 1. How SQL Server finds a row

★ **[1. What is an index, and why does it make a query faster?](#1-what-is-an-index-and-why-does-it-make-a-query-faster)** <br>Why a tree, and not a sorted list? · And why not a hash table? That finds a key with one step. · What do the leaf pages know about each other?

★ **[2. What is the difference between a scan and a seek?](#2-what-is-the-difference-between-a-scan-and-a-seek)** <br>So your goal is a plan without scans? · How can a seek read half of the index? · Does a scan always read everything?

★ **[3. How do you measure whether a query got better?](#3-how-do-you-measure-whether-a-query-got-better)** <br>Why logical and not physical reads? · Can a query have few reads and still be slow? · Is a query with 30 times fewer reads also 30 times faster?

**[4. What does SQL Server do when a table has no index at all?](#4-what-does-sql-server-do-when-a-table-has-no-index-at-all)** <br>How bad are forwarded records? · When would you choose a heap on purpose?

#### 2. The clustered index

★ **[5. What is the difference between a clustered and a nonclustered index?](#5-what-is-the-difference-between-a-clustered-and-a-nonclustered-index)** <br>Are the rows really stored in this order on the disk? · What does a nonclustered index hold if the table is a heap? · Which one is faster?

★ **[6. How do you choose the clustered key?](#6-how-do-you-choose-the-clustered-key)** <br>What exactly happens with a random GUID as the key? · Our architecture needs GUIDs, because the application creates the IDs. What do you do? · You inherit a table of 500 GB that is clustered on a random GUID. Do you change it? · Is a growing key always best?

**[7. Is the primary key the same as the clustered index?](#7-is-the-primary-key-the-same-as-the-clustered-index)** <br>When would you do that? · Could you cluster the orders by date? · What happens to the other indexes if you change the clustered index?

#### 3. Lookups and covering indexes

★ **[8. Why doesn't SQL Server use my index?](#8-why-doesnt-sql-server-use-my-index)** <br>How do you find out which one? · Then why not leave the hint in? · Why does the tipping point come so early?

★ **[9. What is a covering index?](#9-what-is-a-covering-index)** <br>What is the difference between a key column and an included column? · Then I include all columns, and every query is covered. Good idea? · And what does SELECT * do to a covering index?

**[10. What is a key lookup, and when is it a problem?](#10-what-is-a-key-lookup-and-when-is-it-a-problem)** <br>You see a lookup that takes 95 percent of the cost. What do you do? · Can a lookup cause a deadlock?

#### 4. The order of the columns

★ **[11. In which order do you put the columns of an index?](#11-in-which-order-do-you-put-the-columns-of-an-index)** <br>I learned that the most selective column must come first. Is that wrong? · The condition is WHERE OrderDate >= @from AND Amount >= @min. Two ranges. What now? · Which queries does an index on (A, B, C) serve?

★ **[12. How does an index help ORDER BY?](#12-how-does-an-index-help-order-by)** <br>You wrote DESC in the index. Is that necessary? · What if I ask for two customers, with IN (1, 2)? · And after a range? WHERE CustomerId = 1 AND Amount > 400 ORDER BY OrderDate? · How do you make paging fast, when page 500 is slow? · The list is sorted by date, and several orders can have the same date. Does it still work?

**[13. Should every foreign key have an index?](#13-should-every-foreign-key-have-an-index)** <br>When would you leave it out? · The second plan still reads 5,732 pages of orders to find four open ones. Can you do better?

#### 5. Conditions that can't use an index

★ **[14. What makes a condition sargable?](#14-what-makes-a-condition-sargable)** <br>Are there exceptions? · Is LIKE sargable? · We need a search by the end of the text, for example by the last digits of a phone number. Any trick?

★ **[15. A search by email address scans the index, although the column is indexed. Why?](#15-a-search-by-email-address-scans-the-index-although-the-column-is-indexed-why)** <br>How do you fix that in EF Core? · Does this always cause a scan? · The other way round: the column is nvarchar and the parameter varchar. Is that bad?

**[16. Why can OR be a problem?](#16-why-can-or-be-a-problem)** <br>Why UNION and not UNION ALL? · What about a search with many optional filters, WHERE @x IS NULL OR Column = @x?

#### 6. Unique, filtered and view indexes

**[17. Which kinds of indexes does SQL Server have?](#17-which-kinds-of-indexes-does-sql-server-have)** <br>How many can one table have?

★ **[18. What is a filtered index, and when do you use one?](#18-what-is-a-filtered-index-and-when-do-you-use-one)** <br>The application always sends parameters. How do you make it work? · What is the classic use for an outbox table? · Which trap comes with it?

**[19. What does a unique index give you besides the rule?](#19-what-does-a-unique-index-give-you-besides-the-rule)** <br>Unique constraint or unique index, what do you choose?

**[20. What is an indexed view?](#20-what-is-an-indexed-view)** <br>Must I change my queries to use it? · What are the limits? · A column is calculated from another one. Can I index the result?

#### 7. Reading an execution plan

★ **[21. How do you read an execution plan?](#21-how-do-you-read-an-execution-plan)** <br>Don't you start with the operator that has the highest cost percentage? · What is the difference between the estimated and the actual plan? · Can the two plans have a different shape? · The query runs for an hour in production. How do you get its plan?

★ **[22. What are nested loops, hash join and merge join?](#22-what-are-nested-loops-hash-join-and-merge-join)** <br>What happens if it takes nested loops for a million rows? · And a hash join for ten rows? · Which one needs no memory grant?

**[23. What is a spill to tempdb?](#23-what-is-a-spill-to-tempdb)** <br>Is too much memory also a problem? · The spill goes away if I add more memory to the server?

**[24. What does a parallel plan tell you?](#24-what-does-a-parallel-plan-tell-you)** <br>The waits show a lot of CXPACKET. What do you do?

#### 8. Statistics and estimates

★ **[25. What are statistics, and what does the optimizer do with them?](#25-what-are-statistics-and-what-does-the-optimizer-do-with-them)** <br>When are they created and updated? · So the updates are automatic. Why would you still do it yourself? · Does an update of statistics have a disadvantage?

★ **[26. The query asks for today's orders, and the estimate is 1 row. Why?](#26-the-query-asks-for-todays-orders-and-the-estimate-is-1-row-why)** <br>Would you switch the database to the old model or to the new one? · How would you raise the compatibility level of a large system without surprises?

**[27. The estimate is wrong, although the statistics are fresh. What else can it be?](#27-the-estimate-is-wrong-although-the-statistics-are-fresh-what-else-can-it-be)** <br>How did it get to 5,477? · Do you create such statistics for all pairs of columns? · And table variables?

#### 9. Parameter sniffing

★ **[28. What is parameter sniffing?](#28-what-is-parameter-sniffing)** <br>So would you switch sniffing off? · How do you prove that it's sniffing? · Which event can suddenly bring another plan?

★ **[29. How do you fix parameter sniffing?](#29-how-do-you-fix-parameter-sniffing)** <br>Why does the covering index solve it? · What does RECOMPILE cost? · The query returns twenty columns and runs 300 times per second. A covering index and RECOMPILE are both too expensive. What now? · What does SQL Server 2022 do by itself? · Then the problem is solved, isn't it?

★ **[30. How do you make a search with optional filters fast?](#30-how-do-you-make-a-search-with-optional-filters-fast)** <br>When do you choose dynamic SQL instead? · Does EF Core have this problem?

#### 10. What an index costs

★ **[31. Why not put an index on every column?](#31-why-not-put-an-index-on-every-column)** <br>How many indexes are too many? · Another team wants an index on your busiest table for its dashboard. How do you decide? · Which columns do you usually not index? · Can SQL Server combine two single indexes? · Does an update of Amount touch all indexes?

★ **[32. How do you find indexes that you can remove?](#32-how-do-you-find-indexes-that-you-can-remove)** <br>The amount index has no reads in three weeks. Do you drop it? · Can't you just disable it first?

★ **[33. The plan suggests a missing index. Do you create it?](#33-the-plan-suggests-a-missing-index-do-you-create-it)** <br>Show me a suggestion that is wrong. · And if there's no suggestion, no index is missing?

★ **[34. What is fragmentation, and what do you do about it?](#34-what-is-fragmentation-and-what-do-you-do-about-it)** <br>What is the difference between REORGANIZE and REBUILD? · Isn't the rule 5 percent for reorganize and 30 percent for rebuild? · What does the fill factor do? · So when do you change it from the default?

#### 11. Finding the slow query

★ **[35. Users say that the application is slow. What do you do first?](#35-users-say-that-the-application-is-slow-what-do-you-do-first)** <br>The server is slow at this very moment. Which query do you run? · You find a session that blocks fifty others. Do you kill it? · The database shows 20 ms, but the user waits 3 seconds. Who is right?

★ **[36. What do wait statistics tell you?](#36-what-do-wait-statistics-tell-you)** <br>The top wait is PAGEIOLATCH_SH. Do you ask for a faster disk? · And ASYNC_NETWORK_IO? Is that the network?

★ **[37. What is Query Store, and how do you use it?](#37-what-is-query-store-and-how-do-you-use-it)** <br>Which list do you start with, the slowest or the most frequent? · How do you see that the plan has changed? · So you force the first plan? · Does forcing a plan always work? · Can SQL Server force the last good plan by itself?

★ **[38. The query is fast in Management Studio and slow in the application. Why?](#38-the-query-is-fast-in-management-studio-and-slow-in-the-application-why)** <br>Then you set ARITHABORT ON in the application, and it's solved? · How do you run exactly the same query as the application?

#### 12. Tuning a query step by step

★ **[39. How do you tune a slow query?](#39-how-do-you-tune-a-slow-query)** <br>Why only one change at a time? · A plan was just compiled for this value, and the estimate is still wrong. How can that be? · You may change neither the query nor the application. What is left? · When do you stop? · How do you test an index before it goes to production?

**[40. How do you create an index on a huge table without stopping the shop?](#40-how-do-you-create-an-index-on-a-huge-table-without-stopping-the-shop)** <br>Online, and still the shop stood still for a minute. How is that possible? · The build has run for three hours and must stop. What happens?

#### 13. Large tables: columnstore, partitions, compression

**[41. When do you use a columnstore index?](#41-when-do-you-use-a-columnstore-index)** <br>How do you get a rowgroup, and why does it matter? · What happens with single inserts and updates?

★ **[42. Does partitioning make queries faster?](#42-does-partitioning-make-queries-faster)** <br>An index on the date would also help the sum. Why partition at all? · What is the trap with unique keys?

**[43. What does data compression do?](#43-what-does-data-compression-do)** <br>How much does it bring?

#### 14. Quick answers to rarer questions

**[44. What are index hints, and when do you use them?](#44-what-are-index-hints-and-when-do-you-use-them)** <br>What happens to the query if somebody renames the index?

**[45. Why does the plan cache fill with plans that are used once?](#45-why-does-the-plan-cache-fill-with-plans-that-are-used-once)** <br>Would forced parameterization help?

**[46. Which tools do you use to find and tune slow queries?](#46-which-tools-do-you-use-to-find-and-tune-slow-queries)** <br>And the Database Engine Tuning Advisor?

**[47. What does NOLOCK have to do with tuning?](#47-what-does-nolock-have-to-do-with-tuning)** <br>How can a missing index cause blocking?

**[48. How many files should tempdb have?](#48-how-many-files-should-tempdb-have)** <br>What uses tempdb, apart from temp tables?

**[49. Which typical EF Core problems do you find by tuning SQL?](#49-which-typical-ef-core-problems-do-you-find-by-tuning-sql)** <br>How do you find N+1 if each query is fast?

**[50. Is Standard edition enough for good performance?](#50-is-standard-edition-enough-for-good-performance)**

**[51. What is new in SQL Server 2025 for tuning?](#51-what-is-new-in-sql-server-2025-for-tuning)** <br>Do you get all this by installing the new version?

<!-- /questions -->

## Sources

### Where the questions come from

The number in brackets shows how many questions about this topic were read there.

sqlshack.com (3 lists) (57), red-gate.com (2 articles) (16), mssqltips.com (2 lists) (16), climbtheladder.com (2 lists) (22), dbvis.com (6), dotnettutorials.net (29), dataandaiknowledge.blogspot.com (17), brentozar.com (3 articles) (11), sqlservercentral.com (forum, blog, editorial) (5), glassdoor.com (9 pages of reports) (11), prachub.com (interview reports) (14), taylorbobaylor (GitHub) (6), techinterview.org (3 pages) (20), papersadda.com (26), coddy.tech (2 lists) (15), datadriven.io (5), interviewkickstart.com (15), medium.com (3), letscracktheinterviews.blogspot.com (4), sqlauthority.com (2 articles) (6), wecreateproblems.com (26), toptal.com (14), dice.com (1), startup.jobs (2), softwaretestinghelp.com (8), adaface.com (35), solarwinds.com (forum) (3), singhsidhukuldeep (GitHub) (15), indeed.com (4), plainenglish.io (38), kodekloud.com (1).

The page from toptal.com was longer than the part that could be read. Several pages of one website count as one source. The groups and counts were made for this book.

### Technical facts

- [Index architecture and design guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-index-design-guide)
- [Maximum sizes of keys and indexes](https://learn.microsoft.com/en-us/sql/sql-server/maximum-capacity-specifications-for-sql-server)
- [CREATE INDEX](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-index-transact-sql)
- [Filtered indexes](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-filtered-indexes)
- [Statistics](https://learn.microsoft.com/en-us/sql/relational-databases/statistics/statistics)
- [Cardinality estimation](https://learn.microsoft.com/en-us/sql/relational-databases/performance/cardinality-estimation-sql-server)
- [Intelligent query processing](https://learn.microsoft.com/en-us/sql/relational-databases/performance/intelligent-query-processing)
- [Parameter sensitive plan optimization](https://learn.microsoft.com/en-us/sql/relational-databases/performance/parameter-sensitive-plan-optimization)
- [Optional parameter plan optimization](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optional-parameter-optimization)
- [Query hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-query)
- [Query Store](https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store)
- [Query Store hints](https://learn.microsoft.com/en-us/sql/relational-databases/performance/query-store-hints)
- [Missing index suggestions and their limits](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/tune-nonclustered-missing-index-suggestions)
- [Index usage statistics](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-db-index-usage-stats-transact-sql)
- [Index maintenance](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/reorganize-and-rebuild-indexes)
- [Online index operations](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/guidelines-for-online-index-operations)
- [Wait statistics](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-os-wait-stats-transact-sql)
- [Fast in Management Studio, slow in the application](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/troubleshoot-application-slow-ssms-fast), and [the detailed article by Erland Sommarskog](https://sommarskog.se/query-plan-mysteries.html)
- [Columnstore indexes](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/columnstore-indexes-overview)
- [Partitioned tables](https://learn.microsoft.com/en-us/sql/relational-databases/partitions/partitioned-tables-and-indexes)
- [Files of tempdb](https://learn.microsoft.com/en-us/sql/relational-databases/databases/tempdb-database)
- [EF Core and indexes in SQL Server](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/indexes), and [efficient queries in EF Core](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Editions of SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025), and [what is new](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025)
- [Optimized locking](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optimized-locking)

### How the queries were run

All results were produced on 25 December 2026 with SQL Server 2025, version 17.0.5075.4, Enterprise Developer edition, in a Linux container on a cloud machine with four processor cores. The database had compatibility level 170 and the collation `SQL_Latin1_General_CP1_CI_AS`. Each query was limited to one processor.

Before each example, a script removed all additional indexes and statistics and emptied the plan cache. It turned the actual plan, which SQL Server delivers as XML, into the text form of this book. It shortened names and expressions, and left out the internal bitmap filter in the first plan of chapter 12. Where SQL Server reads lookups ahead, `SET STATISTICS IO` shows up to about 10 percent more pages than the plan.

All data was in memory. The times show the lowest and the highest of several runs after a warm-up: seven for most, four for the joins, the inserts and the sum in row mode. In chapter 12, all sixteen runs count. Your times will be different. The page reads should be the same or very close.

What wasn't tested: tables that don't fit into memory, parallel plans, many users at the same time, online and resumable index operations, Standard edition, Azure SQL and EF Core. These parts rest on the documentation or on general experience.

Left out on purpose: isolation levels, deadlocks in detail and row versioning, which belong to a book about transactions. Also left out: vector, XML, JSON, spatial and full-text indexes, memory-optimized tables, backups and the configuration of a server.

The clerk in the office and the advice on how to answer are teaching decisions, not official rules. Claude, an AI assistant, researched and helped write this book.
