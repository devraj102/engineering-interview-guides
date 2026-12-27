# SQL Server: Indexes and Query Tuning

*The interview book: short explanations, queries to run, and the questions that are really asked*

Last updated: 27 December 2026

Each chapter explains one topic briefly, shows it with queries that you can run, and ends with a few questions to try. The answers are in chapter 15.

<!-- toc -->

- [Before you start](#before-you-start)
- [1. How an index works](#1-how-an-index-works)
  - [The steps of a seek](#the-steps-of-a-seek)
  - [What you must know about indexes](#what-you-must-know-about-indexes)
- [2. Clustered and nonclustered indexes](#2-clustered-and-nonclustered-indexes)
  - [Key lookup: from the index to the row](#key-lookup-from-the-index-to-the-row)
  - [A good clustered key](#a-good-clustered-key)
  - [What you must know about clustered indexes](#what-you-must-know-about-clustered-indexes)
- [3. Covering indexes](#3-covering-indexes)
  - [INCLUDE: no more lookups](#include-no-more-lookups)
  - [What you must know about covering indexes](#what-you-must-know-about-covering-indexes)
- [4. Composite indexes](#4-composite-indexes)
  - [Two columns in the key](#two-columns-in-the-key)
  - [Which column comes first?](#which-column-comes-first)
  - [Which queries can use the index?](#which-queries-can-use-the-index)
  - [What you must know about composite indexes](#what-you-must-know-about-composite-indexes)
- [5. When SQL Server can't use an index](#5-when-sql-server-cant-use-an-index)
  - [Leave the column alone](#leave-the-column-alone)
  - [LIKE: the beginning must be known](#like-the-beginning-must-be-known)
  - [What you must know about unused indexes](#what-you-must-know-about-unused-indexes)
- [6. Implicit conversion](#6-implicit-conversion)
  - [What the letter N changes](#what-the-letter-n-changes)
  - [Where it comes from](#where-it-comes-from)
  - [What you must know about implicit conversion](#what-you-must-know-about-implicit-conversion)
- [7. Filtered indexes](#7-filtered-indexes)
  - [Unique, but only for some rows](#unique-but-only-for-some-rows)
  - [What you must know about filtered indexes](#what-you-must-know-about-filtered-indexes)
- [8. Execution plans](#8-execution-plans)
  - [The three kinds of joins in a plan](#the-three-kinds-of-joins-in-a-plan)
  - [Estimated or actual plan](#estimated-or-actual-plan)
  - [What you must know about plans](#what-you-must-know-about-plans)
- [9. Statistics](#9-statistics)
  - [Where the estimate comes from](#where-the-estimate-comes-from)
  - [When statistics are updated](#when-statistics-are-updated)
  - [What you must know about statistics](#what-you-must-know-about-statistics)
- [10. Parameter sniffing](#10-parameter-sniffing)
  - [Five ways to fix parameter sniffing](#five-ways-to-fix-parameter-sniffing)
  - [What newer versions do](#what-newer-versions-do)
  - [What you must know about parameter sniffing](#what-you-must-know-about-parameter-sniffing)
- [11. What indexes cost](#11-what-indexes-cost)
  - [Which indexes does nobody use?](#which-indexes-does-nobody-use)
  - [Which indexes are missing?](#which-indexes-are-missing)
  - [What you must know about the cost of indexes](#what-you-must-know-about-the-cost-of-indexes)
- [12. Fragmentation and maintenance](#12-fragmentation-and-maintenance)
  - [Reorganize or rebuild](#reorganize-or-rebuild)
  - [What you must know about index maintenance](#what-you-must-know-about-index-maintenance)
- [13. Reports on millions of rows](#13-reports-on-millions-of-rows)
  - [Columnstore indexes](#columnstore-indexes)
  - [Other ways for large tables](#other-ways-for-large-tables)
  - [What you must know about reports](#what-you-must-know-about-reports)
- [14. Tuning a slow query, step by step](#14-tuning-a-slow-query-step-by-step)
  - [Step 1: ask, and find the query](#step-1-ask-and-find-the-query)
  - [Step 2: is it running or waiting?](#step-2-is-it-running-or-waiting)
  - [Step 3: measure and read the plan](#step-3-measure-and-read-the-plan)
  - [Step 4: change one thing at a time](#step-4-change-one-thing-at-a-time)
  - [Step 5: check and watch](#step-5-check-and-watch)
  - [Which cause, which fix?](#which-cause-which-fix)
  - [What you must know about tuning](#what-you-must-know-about-tuning)
- [15. Answers](#15-answers)
- [16. More questions, in short](#16-more-questions-in-short)
- [17. Everything to remember](#17-everything-to-remember)
- [Sources](#sources)
  - [Where the questions come from](#where-the-questions-come-from)
  - [Technical facts](#technical-facts)
  - [How the queries were run](#how-the-queries-were-run)

<!-- /toc -->

## Before you start

We work for an online shop. It has grown to a million orders, and queries that were always fast are slow now. The support team, accounting and the sales manager come to us with one slow query after another, and each one needs a little more than the one before.

**How to practise:** at the end of a chapter, try the questions yourself first. Then click the question to see the answer. Come back after a few days, and do it again without the book. Trying to remember helps much more than reading twice.

**The data:** run [setup.sql](https://github.com/devraj102/engineering-interview-guides/blob/main/topics/sql-server/indexes/setup.sql) on a test server with SQL Server 2022 or later, for example with the free Developer or Express edition. Only question 10.1 needs version 2025. It creates the database `InterviewShopLarge` and these tables with their data. It needs less than a minute on a normal computer, and about 300 MB on the disk. Run it again before each chapter: it drops the old database, and you have fresh data without the indexes of the last chapter. Run your queries in `InterviewShopLarge`, too. The word `GO` in the examples isn't SQL. It tells Management Studio to send everything above it first, and the part between two of them is called a **batch**.

| Table | Columns | Good to know |
| --- | --- | --- |
| `Customers` | `CustomerId`, `Name`, `City` | 50,000 customers in 10 cities |
| `Orders` | `OrderId`, `OrderNumber`, `CustomerId`, `OrderDate`, `Status`, `Amount`, `Address` | A million orders, from January 2025 to 26 November 2026, which is "today" in this book. Customer 1 is a big dealer with 125,000 orders. Customer 50,000 is new and has one, and customer 49,999 has none yet. All others have 17 or 18. The newest 2,000 orders are `Open`, and the rest are `Shipped`. |

`OrderId` and `CustomerId` are the primary keys: the columns that identify a row of `Orders` and of `Customers`. There are no other indexes yet.

**How we measure:** seconds change from run to run and from computer to computer. So we count how much SQL Server has to read. In SQL Server Management Studio, do two things before you run a query:

- Run `SET STATISTICS IO ON;`. The tab "Messages" then shows the **logical reads**, which is the number of pages that were read. A page is a block of 8 KB, and SQL Server always reads whole pages.
- Press Ctrl+M. The tab "Execution plan" then shows the **plan**: the steps by which SQL Server got the rows.

This book prints both as text, in the same form each time. It leaves out steps that only calculate a value, and tables that SQL Server creates for a moment. The plans can look a little different on your server, because they depend on its version and edition.

## 1. How an index works

The support team has a page that shows all orders of one customer. It was fast in the first year, and now it takes longer every week. This is its query:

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

The query returns 18 rows, but SQL Server read all 1,000,000 rows of the table, in 15,178 pages. It has no choice: the orders are stored in the order of their `OrderId`, so the orders of customer 4711 can be anywhere. Reading everything is called a **scan**. With each new order, the scan gets a little slower.

An **index** solves this. The usual kind is a separate, sorted copy of some columns, and SQL Server keeps it up to date. We create one that is sorted by customer:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
```

This is a **nonclustered index**: it stands next to the table, and `CREATE INDEX` creates this kind if we don't say anything else. `PK_Orders` in the plan above is the other kind, the clustered index, and chapter 2 compares the two.

Then we run the same query again:

```sql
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

Now SQL Server reads 57 pages instead of 15,178. It went directly to the first entry of customer 4711 in the index, and read the 18 entries, which are next to each other there. This is called a **seek**. The key lookup then gets the date and the amount of each order from the table, and chapter 2 explains it. The line Nested Loops connects the two: it does the lookup for each entry that the seek finds.

### The steps of a seek

An index is stored as a tree of pages. It is called a **B-tree**, and it is balanced: the way from the top to any row has the same length. Our index has three levels:

![An index as a tree with three levels](images/index-tree.svg)

*SQL Server reads one page on each level, and then the entries of customer 4711 are next to each other.*

1. SQL Server starts at the only page of the top level, the **root**. It says which page of the next level contains customer 4711.
2. The page in the middle says which page of the lowest level to read.
3. The pages of the lowest level, the **leaf** pages, contain the entries themselves: each `CustomerId` with its `OrderId`, in sorted order.

This is why an index stays fast when the table grows. One page of the upper levels points to hundreds of pages below it, so even a table with hundreds of millions of rows usually needs only four or five levels.

### What you must know about indexes

- **A seek goes directly to the first matching entry, and a scan reads all entries.** A seek is better for a few rows. If you need most of the table, a scan is the right choice.
- **An index helps `WHERE`, `JOIN` and `ORDER BY`.** It finds the rows of a condition and the partner rows of a join, and it delivers rows that are already sorted.
- **It also helps with ranges.** The leaf pages are linked with each other. For `CustomerId BETWEEN 100 AND 150`, SQL Server finds the first entry and reads on from there.
- **An index has a price.** It needs space, and every `INSERT` and `DELETE` and many `UPDATE` statements must change it, too. Chapter 11 shows how much.
- **The optimizer decides.** This is the part of SQL Server that makes the plan. It compares the estimated cost of several plans and takes a cheap one, so an index that exists isn't always used.
- **SQL Server creates some indexes itself,** for each primary key and each `UNIQUE` constraint. A foreign key, which is a column that points to a row of another table, doesn't get one, although joins often need it. Without this index, each delete of a customer must also scan `Orders` to check that no order is left.

**Remember:**

- An index is a sorted structure, stored as a balanced tree of 8 KB pages. The usual kind is a copy of some columns.
- A seek goes through the levels of the tree directly to the matching entries. A scan usually reads the whole index or table.
- An index makes many reads faster, needs space, and makes changes slower.
- A primary key and a `UNIQUE` constraint create an index. A foreign key doesn't.

**Questions to try:**

- [1.1 Support also searches by the order number, such as SO-0500000. Make this fast.](#answer-1-1)
- [1.2 Would you create an index on a table with 50 rows?](#answer-1-2)
- [1.3 How can an index help `SELECT MAX(Amount) FROM Orders`?](#answer-1-3)

## 2. Clustered and nonclustered indexes

In chapter 1, the plan had a second step, the key lookup, on something called `PK_Orders`. We never created an index with this name. SQL Server did, when the table got its primary key:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);

SELECT name, type_desc
FROM   sys.indexes
WHERE  object_id = OBJECT_ID('Orders');
```

```text
name                  type_desc
--------------------  ------------
PK_Orders             CLUSTERED
IX_Orders_CustomerId  NONCLUSTERED
```

There are two kinds of index here, and "What is the difference?" is one of the most common SQL questions of all:

- **The clustered index is the table itself.** Its leaf pages contain the complete rows, in the order of the key. The rows can have only one order, so a table can have only one clustered index.
- **A nonclustered index is a separate copy.** Its leaf pages contain only the columns of the index, and for each entry the key of the clustered index. With this key, SQL Server finds the complete row. It stores the key and not the address, because a row can move to another page, and then the other indexes don't have to change. A table can have up to 999 nonclustered indexes.

### Key lookup: from the index to the row

Here again is how our query gets its rows. The index on `CustomerId` knows the 18 orders of customer 4711, but it doesn't contain their date and amount. So SQL Server takes each `OrderId` and gets the row from the clustered index:

![The way from a nonclustered index to the complete row](images/key-lookup.svg)

*The nonclustered index finds the keys, and a key lookup gets each complete row.*

Each lookup goes through the three levels of the clustered index. So the 57 pages of chapter 1 are 3 for the seek, and 18 times 3 for the lookups. For 18 rows, this is cheap. Chapter 3 shows what happens with 125,000 rows.

| Question | Clustered index | Nonclustered index |
| --- | --- | --- |
| What is in the leaf pages? | The complete rows | The index columns and the clustered key |
| How many can a table have? | One | Up to 999 |
| Is it a copy? | No, it is the table | Yes, and it needs extra space |
| What is it best for? | Finding rows by the key, and ranges of the key | Finding a few rows by other columns |

### A good clustered key

The key of the clustered index is copied into every nonclustered index, so it matters for all of them. A good key has four properties:

- **It is narrow.** Its bytes are repeated in every index. An `int` needs 4 bytes, and a `datetime2` needs up to 8.
- **It is unique.** Otherwise, SQL Server adds a hidden number, the **uniqueifier**, to rows with the same key.
- **It always grows,** like an `IDENTITY` column, for which SQL Server counts the numbers itself. New rows then go to the end of the table. If a new row belongs in a full page in the middle, SQL Server must move about half of this page to a new one. This is a **page split**, and chapter 12 shows what it does. A **GUID** (`uniqueidentifier`) is the usual bad example: its values are random, so new rows belong everywhere in the table. It also needs 16 bytes, but this is the smaller problem. Question 2.2 measures both.
- **It never changes.** If it changes, the row must move, and every nonclustered index must be updated.

An `int` or `bigint` with `IDENTITY` has all four.

### What you must know about clustered indexes

- **The primary key and the clustered index are two different things.** The primary key is a rule: the value is unique and never `NULL`. The clustered index is the way in which the rows are stored. SQL Server creates the primary key as the clustered index by default, if the table has none yet, but you can write `PRIMARY KEY NONCLUSTERED` and cluster by another column.
- **A clustered index can have duplicate values.** It doesn't have to be unique, but SQL Server then adds the hidden number.
- **A table without a clustered index is a heap.** The rows have no order. A nonclustered index on a heap contains the physical address of the row (the row ID, or RID), and the step in the plan is a RID Lookup. A heap is good for loading many rows into a temporary table. Most other tables should have a clustered index.
- **"The clustered index sorts the rows on the disk" isn't quite right.** The pages are linked in the order of the key, but a page can be anywhere in the file.
- **A sorted table doesn't sort your result.** Only `ORDER BY` guarantees the order, because next time, SQL Server can choose another index.

**Remember:**

- The clustered index is the table: its leaf pages contain the complete rows. There can be only one.
- A nonclustered index contains its columns and the clustered key. If the query needs more columns, a key lookup gets each row from the clustered index.
- A good clustered key is narrow, unique and always growing, and it never changes. A random GUID is a bad one, mainly because of page splits.
- The primary key is clustered by default, but it doesn't have to be.
- A table without a clustered index is a heap.

**Questions to try:**

- [2.1 Should the primary key always be the clustered index?](#answer-2-1)
- [2.2 Why is a random GUID a bad key for the clustered index?](#answer-2-2)
- [2.3 A table has no clustered index. How do you see it, and what does the plan look like?](#answer-2-3)

## 3. Covering indexes

The support page is fast again. But then an employee opens it for customer 1, the big dealer with 125,000 orders, and it is as slow as before. The index is there, and the query is the same:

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

SQL Server ignores our index and reads the whole table. Is this a mistake? We can force it to use the index with a hint, and compare:

```sql
SELECT OrderId, OrderDate, Amount
FROM   Orders WITH (INDEX (IX_Orders_CustomerId))
WHERE  CustomerId = 1;
```

```text
Plan                                          Rows read     Rows
--------------------------------------------  ---------  -------
Nested Loops                                          -  125,000
  Index Seek  IX_Orders_CustomerId              125,000  125,000
  Key Lookup  PK_Orders                         125,000  125,000

Logical reads: 383,041
```

No, SQL Server was right. With the index, it must do 125,000 key lookups, and it reads 383,041 pages instead of 15,178. A lookup is cheap for one row, but it is done again for each row. From some number of rows on, reading the whole table costs less. This change is called the **tipping point**, and it often comes much earlier than people expect. We tried it with ranges, such as `CustomerId BETWEEN 100 AND 350`. SQL Server still used the index for 4,392 rows, and for 5,267 rows it already chose the scan. That is about half a percent of the table. The reason: each lookup reads three pages, so 5,000 lookups already read about as many pages as the whole table has.

**Before you read on:** how can the query become fast for customer 1, too? The seek itself isn't the problem. Only the lookups are.

### INCLUDE: no more lookups

The lookups are there because two columns are missing from the index. It is nonclustered, so its leaf pages don't contain the complete rows. For customer 1, they begin like this:

| CustomerId | OrderId |
| --- | --- |
| 1 | 8 |
| 1 | 16 |
| 1 | 24 |

SQL Server must take each `OrderId` to the clustered index `PK_Orders`, only to get the date and the amount. So we add these two columns to our index with `INCLUDE`. `DROP_EXISTING = ON` replaces the old index in one step:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount)
WITH (DROP_EXISTING = ON);
```

Now the same leaf pages contain all four columns:

| CustomerId | OrderId | OrderDate | Amount |
| --- | --- | --- | --- |
| 1 | 8 | 2025-01-01 00:08 | 306.00 |
| 1 | 16 | 2025-01-01 00:16 | 112.00 |
| 1 | 24 | 2025-01-01 00:24 | 408.00 |

The query for customer 1, without a hint:

```sql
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

The seek does all the work now, with 422 pages for 125,000 rows. The index contains everything that this query needs, so SQL Server doesn't have to read the table. This is a **covering index**: it covers the query. For customer 4711, it needs only 3 pages.

We didn't have to include `OrderId`. It is the clustered key, so it is in every nonclustered index already.

### What you must know about covering indexes

- **"Covering" belongs to an index and a query together.** The same index covers one query and not another. If somebody adds `Status` to the query, the lookups come back.
- **Covering and composite aren't the same.** A **composite index** has several key columns, such as `(CustomerId, OrderDate)`, and is sorted by all of them. A covering index contains every column that the query needs, in the key or in `INCLUDE`. Ours is covering, but its key is only `CustomerId`.
- **Key column or included column?** Key columns are sorted and stored on all levels of the tree, so you can search and sort by them. Included columns are stored only in the leaf pages. They only avoid the lookup.
- **Columns for `WHERE`, `JOIN` and `ORDER BY` go into the key.** Columns that you only show go into `INCLUDE`.
- **`SELECT *` can almost never be covered.** This is one more reason to name the columns.
- **Don't include everything.** Each included column makes the index larger, and a change of this column must update the index, too. An index with all columns is a second copy of the table.
- **A lookup isn't always bad.** For a few rows, it is cheaper than one more large index.
- **There are limits.** The key of a nonclustered index can have up to 32 columns and 1,700 bytes. Included columns don't count for this.

**Remember:**

- A key lookup is done once for each row. For many rows, SQL Server prefers to scan the table.
- A covering index contains all columns that a query needs, so there are no lookups.
- Key columns are for searching and sorting. `INCLUDE` is for columns that are only shown.
- The clustered key is in every nonclustered index already.
- Cover the important queries, and not all of them.

**Questions to try:**

- [3.1 The support team also wants to see the status. What do you change?](#answer-3-1)
- [3.2 Why not put all columns into the key instead of `INCLUDE`?](#answer-3-2)

## 4. Composite indexes

The support page is fast now, even for the big dealer. Then the sales manager comes with a new request: "I'm meeting this customer tomorrow. Please show me its large orders, all above 490, with the largest first."

The index of chapter 3 already contains everything that this query needs, so we try it:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount);
GO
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

There is no lookup, but SQL Server read all 125,000 orders of this customer to find 2,041. To see why, we look into the leaf pages of the index:

| CustomerId | OrderId | Amount (included) |
| --- | --- | --- |
| 1 | 8 | 306 |
| 1 | 16 | 112 |
| 1 | 24 | 408 |
| 1 | 32 | 214 |

The amounts are there, but they aren't sorted. An amount above 490 can be anywhere in this list. So SQL Server has to check every order of the customer.

**Before you read on:** how should this list be sorted, so that SQL Server can go directly to the large orders?

### Two columns in the key

We put `Amount` into the key, after `CustomerId`:

```sql
CREATE INDEX IX_Customer_Amount ON Orders (CustomerId, Amount)
INCLUDE (OrderDate);
```

An index with two or more key columns is called a **composite index**. It is sorted by the first column. Rows with the same value there are sorted by the second one:

| CustomerId | Amount | OrderId |
| --- | --- | --- |
| 1 | 490 | 999560 |
| **1** | **492** | **1536** |
| **1** | **492** | **3496** |
| **...** | **...** | **...** |
| **1** | **498** | **999984** |
| 2 | 62 | 899946 |

Now all large orders of customer 1 are next to each other. SQL Server goes to the first one and stops after the last one. We run the same query again:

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

It read 2,041 rows and returned 2,041. The Sort step is gone, too. The entries are already sorted by amount, so SQL Server only has to read them backwards.

### Which column comes first?

What happens if we write the same two columns the other way round? We create this index, too, and use a hint, so that SQL Server takes it:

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

This is a seek, too, but it read 18,368 rows. The index is now sorted by the amount first:

| Amount | CustomerId | OrderId |
| --- | --- | --- |
| 491 | 3 | 755593 |
| ... | ... | ... |
| **492** | **1** | **1536** |
| ... | ... | ... |
| 492 | 15 | 873246 |
| ... | ... | ... |
| **494** | **1** | **1152** |

SQL Server goes to the first amount above 490. From there, it reads the large orders of **all** customers, and keeps only those of customer 1.

This gives us the rule: **first the column with `=`, then the column with a range.** A range is a condition such as `>`, `<` or `BETWEEN`.

- `CustomerId = 1` leaves one block of entries, and inside it, the amounts are sorted.
- `Amount > 490` leaves many different amounts, and the customers are sorted only inside each of them.

### Which queries can use the index?

A phone book is sorted in the same way: by last name, and then by first name. You find everybody called Miller quickly. To find everybody called Anna, you have to read the whole book.

This is what our index on `(CustomerId, Amount)` can do:

| Condition | Can it seek? | In the phone book |
| --- | --- | --- |
| `CustomerId = 1` | Yes | All Millers |
| `CustomerId = 1 AND Amount > 490` | Yes, by both columns | All Millers with a first name after M |
| `Amount > 490` | No | All first names after M |

### What you must know about composite indexes

- **The order in the `WHERE` doesn't matter.** You can write `Amount > 490 AND CustomerId = 1`, too. Only the order in the index counts.
- **One index can serve several queries.** An index on `(CustomerId, Amount)` also helps queries with only `CustomerId`. So you usually don't need a second index on `CustomerId` alone.
- **A seek isn't always good.** Our last plan was a seek, and it read nine times as many rows as it returned. So compare "Number of Rows Read" with "Actual Number of Rows" in the properties of the step.
- **"The most selective column first" is a common answer, but it isn't the rule.** Selective means that a value returns few rows. If both columns are used with `=`, the query reads the same rows in either order. Then put the column first that other queries use alone.

**Remember:**

- A composite index has several key columns. It is sorted by the first one, then by the second.
- Without a condition on the first column, there is no seek.
- First the columns with `=`, then the column with a range or the column for the sort.
- If the index has the order that the query asks for, no Sort is needed.
- A seek can still read far too many rows. Compare the rows read with the rows returned.

**Questions to try:**

- [4.1 The table has an index on `(CustomerId)` and one on `(CustomerId, OrderDate)`. Which one can go?](#answer-4-1)
- [4.2 Show the three newest orders of customer 1. How many pages does it read with the right index?](#answer-4-2)
- [4.3 Which index is best for `WHERE Status = 'Open' AND Amount > 400 ORDER BY OrderDate`?](#answer-4-3)

## 5. When SQL Server can't use an index

Accounting wants the total of all orders in November 2026. The query needs the date and the amount, so we create an index that covers it. Then we write the condition in the way that seems natural:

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

The Stream Aggregate only adds up the amounts. The important line is the one below it: SQL Server uses our index, but with a scan. It read all one million entries to find 36,641.

The leaf pages show why. The index contains only the first column of this table. The month isn't stored anywhere:

| OrderDate (in the index) | MONTH(OrderDate) (not in the index) |
| --- | --- |
| 2025-01-31 23:59 | 1 |
| 2025-02-01 00:00 | 2 |
| ... | ... |
| 2025-11-01 00:00 | 11 |
| ... | ... |
| 2026-11-01 00:00 | 11 |

We ask for a month, but the index is sorted by the date. So SQL Server takes every entry, calculates its year and its month, and compares them.

**Before you read on:** how can you ask for November 2026 without a function on `OrderDate`?

### Leave the column alone

November 2026 is also a range of dates: from 1 November up to 1 December, but without 1 December itself:

```sql
SELECT SUM(Amount) AS Total
FROM   Orders
WHERE  OrderDate >= '2026-11-01' AND OrderDate < '2026-12-01';
```

```text
Plan                                          Rows read    Rows
--------------------------------------------  ---------  ------
Stream Aggregate                                      -       1
  Index Seek  IX_Orders_OrderDate                36,641  36,641

Logical reads: 108
```

The total is the same. But now we ask for dates, and the index is sorted by dates. SQL Server goes directly to 1 November, and reads only the 36,641 entries that it needs.

A condition that SQL Server can use for a seek is called **sargable**. The word comes from "search argument". The rule is: **leave the column alone, and do the calculation on the other side.**

| Not sargable | Sargable |
| --- | --- |
| `YEAR(OrderDate) = 2026` | `OrderDate >= '2026-01-01' AND OrderDate < '2027-01-01'` |
| `DATEADD(day, 7, OrderDate) >= @Today` | `OrderDate >= DATEADD(day, -7, @Today)` |
| `Amount * 1.2 > 100` | `Amount > 100 / 1.2` |

A function on the other side is no problem. SQL Server calculates `DATEADD(day, -7, @Today)` once, and then seeks to the result.

### LIKE: the beginning must be known

Text in an index is sorted from the first letter on, as in the phone book. You quickly find all names that begin with "Mil". To find all names that end with "ler", you have to read the whole book.

| Condition | Can it seek? |
| --- | --- |
| `OrderNumber LIKE 'SO-05%'` | Yes, the beginning is known |
| `OrderNumber LIKE '%0000'` | No, the beginning is unknown |
| `LEFT(OrderNumber, 5) = 'SO-05'` | No, there is a function on the column. Write `LIKE 'SO-05%'` |

### What you must know about unused indexes

- **"There is an index, but SQL Server doesn't use it. Why?"** First look for a function or a calculation on the column. Then check these causes: the first column of the index isn't in the condition (chapter 4), there are too many lookups (chapter 3), the types are different (chapter 6), or SQL Server expects a wrong number of rows (chapter 9).
- **Sometimes a scan is right.** If the query needs a large part of the table, or if the table is small, a scan costs less than a seek with many lookups.
- **`CAST(OrderDate AS date)` is an exception.** SQL Server knows this case and turns it into a range, so it can seek. A range that you write yourself is still the safer way.

**Remember:**

- A condition is sargable if SQL Server can use it for a seek. A function or a calculation on the column prevents this.
- Leave the column alone, and move the calculation to the other side.
- For a month or a year, write a range with `>=` and `<`.
- `LIKE 'abc%'` can seek, and `LIKE '%abc'` can't.
- Other reasons for an unused index: no condition on its first column, too many lookups, different types, a wrong estimate of the number of rows, or a small table.

**Questions to try:**

- [5.1 Rewrite `DATEADD(day, 7, OrderDate) >= '2026-11-26'`, and compare the reads.](#answer-5-1)
- [5.2 Support wants to search by the last digits of the order number. Could a column of its own help?](#answer-5-2)

## 6. Implicit conversion

The support team uses two applications to find an order by its number. The first one shows the order at once. The second one needs a long time, although it runs the same query on the same table. There is an index on the order number, and nobody has written a function around the column.

This is the query of the fast application:

```sql
CREATE UNIQUE INDEX UX_Orders_OrderNumber ON Orders (OrderNumber);
GO
SELECT OrderId, Amount FROM Orders WHERE OrderNumber = 'SO-0500000';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -     1
  Index Seek  UX_Orders_OrderNumber                   1     1
  Key Lookup  PK_Orders                               1     1

Logical reads: 6
```

And this is the slow one:

```sql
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

The only difference is the letter `N`. With it, SQL Server reads all one million entries of the index to find one order.

### What the letter N changes

There are two types for text in SQL Server. `varchar` needs less space, and `nvarchar` can store the characters of all languages. The `N` makes our value an `nvarchar`:

| Side | Text | Type |
| --- | --- | --- |
| The column | `OrderNumber` | `varchar` |
| The value | `N'SO-0500000'` | `nvarchar` |

This is what happens then:

1. SQL Server can compare two values only if they have the same type. So it must convert one side.
2. The rule is that `varchar` becomes `nvarchar`. In the other direction, characters could be lost.
3. The `varchar` side is our **column**. So SQL Server converts the order number of every row.

This is called an **implicit conversion**, because nobody wrote it. For the index, it is the same problem as in chapter 5. SQL Server runs the query as if we had written a function around the column:

```sql
WHERE CONVERT(nvarchar(20), OrderNumber) = N'SO-0500000'
```

The solution is simple: **use the same type as the column.** Here, this means the value without `N`.

### Where it comes from

Few developers write `N` by mistake. These are the usual places:

- **An application in .NET.** A string is sent as `nvarchar` if you don't set the type of the parameter. Question 6.1 shows how to set it.
- **A parameter of a procedure** that has another type than the column.
- **A join** between two tables that store the same value in different types.

### What you must know about implicit conversion

- **How do you find it?** The actual plan shows a yellow warning sign, and its details contain the word `CONVERT_IMPLICIT`.
- **It is only a problem if the column is converted.** If SQL Server converts the value, it does so once, and the seek still works. Question 6.2 shows an example.
- **`varchar` and `nvarchar` don't always end in a scan.** This depends on the **collation**, the rules by which the column compares text. With the older ones, whose names begin with `SQL_`, you get a scan, as here. With a newer Windows collation, SQL Server can still seek, only more slowly.

**Remember:**

- If two sides of a comparison have different types, SQL Server converts one of them. This is an implicit conversion.
- If it converts the column, it often has to scan the index.
- A `varchar` column compared with an `nvarchar` value is the usual case. In .NET, set the type of the parameter.
- Use the same type for the column, the parameter and the columns of a join.

**Questions to try:**

- [6.1 The slow search comes from a .NET application. How do you fix it?](#answer-6-1)
- [6.2 `CustomerId` is an `int`. Is `WHERE CustomerId = '4711'` slow?](#answer-6-2)

## 7. Filtered indexes

The warehouse has heard about the fast pages, too. Its screen shows all open orders and refreshes every few seconds. There are 2,000 open orders among a million. An index on `Status` would help, but it would contain all one million orders, although nobody searches for the shipped ones. We can index only the rows that we need, with a `WHERE` in the index:

```sql
CREATE INDEX IX_Orders_Status ON Orders (Status)
INCLUDE (CustomerId, OrderDate);

CREATE INDEX IX_Orders_Open ON Orders (OrderDate)
INCLUDE (CustomerId, Status)
WHERE Status = 'Open';
```

This is a **filtered index**. It includes `Status`, so that it also covers a query that shows the status. We compare the size of the two:

```sql
SELECT i.name, p.row_count AS RowsInIndex, p.used_page_count AS Pages
FROM   sys.dm_db_partition_stats AS p
JOIN   sys.indexes AS i ON i.object_id = p.object_id AND i.index_id = p.index_id
WHERE  p.object_id = OBJECT_ID('Orders');
```

```text
name              RowsInIndex  Pages
----------------  -----------  -----
PK_Orders             1000000  15178
IX_Orders_Status      1000000   4096
IX_Orders_Open           2000     10
```

And this is the query of the warehouse:

```sql
SELECT   OrderId, CustomerId, OrderDate
FROM     Orders
WHERE    Status = 'Open'
ORDER BY OrderDate;
```

```text
Plan                                          Rows read   Rows
--------------------------------------------  ---------  -----
Index Scan  IX_Orders_Open                        2,000  2,000

Logical reads: 10
```

SQL Server chose the small index. It scans it, and this is fine, because the index contains only the open orders. They are also sorted by date already, so there is no Sort step. When an order is shipped, its entry disappears from the index.

### Unique, but only for some rows

A filtered index can also be unique. Then it is a rule for a part of the table. For example, "a customer can have only one open basket" can't be written as a `UNIQUE` constraint, because old baskets stay in the table. A unique index on `CustomerId` with `WHERE Status = 'Open'` says exactly this. Another typical use is a column that must be unique, but may be `NULL` in many rows: `WHERE Email IS NOT NULL`.

### What you must know about filtered indexes

- **When is it a good choice?** If queries always ask for the same small part of the table: open orders, active users, rows that aren't processed yet.
- **The condition of the query must match the filter.** SQL Server uses the index only if it is sure that the filter contains all rows that the query needs.
- **A parameter is a trap.** SQL Server saves a plan and uses it again for the next value, as chapter 10 shows. So with `WHERE Status = @Status`, the plan must also be right for `Shipped`, and these orders aren't in the index. Question 7.1 shows this.
- **Add the filter column to the index,** as a key or included column. Then a query that shows it is covered, too.
- **Only simple conditions are allowed,** such as `=`, `<`, `IN` and `IS NOT NULL`. Functions, `OR` and `LIKE` aren't allowed.
- **It costs less for changes,** because shipped orders don't touch it.

**Remember:**

- A filtered index contains only the rows of its `WHERE`. It is small, and cheap to keep up to date.
- It fits when queries always ask for the same small part of a table.
- If a query compares the filter column with a parameter, such as `Status = @Status`, SQL Server usually can't use the filtered index.
- A unique filtered index is a rule for a part of the rows, such as "only one open basket for each customer".

**Questions to try:**

- [7.1 The application sends `WHERE Status = @Status` with the value `Open`, and the filtered index isn't used. Why?](#answer-7-1)
- [7.2 Which index would you create for "all open orders with an amount above 480"?](#answer-7-2)

## 8. Execution plans

So far, our plans had only a few steps. Now the sales manager asks for a list: the revenue of each city since 1 November. This needs both tables, groups and a sort:

```sql
SELECT   c.City, COUNT(*) AS Orders, SUM(o.Amount) AS Revenue
FROM     Orders    AS o
JOIN     Customers AS c ON c.CustomerId = o.CustomerId
WHERE    o.OrderDate >= '2026-11-01'
GROUP BY c.City
ORDER BY Revenue DESC;
```

```text
City    Orders     Revenue
------  ------  ----------
Paris     7785  1977519.00
Berlin    3209   818910.00
Vienna    3208   818653.00
Prague    3204   817293.00
Athens    3205   816953.00
Oslo      3209   816626.00
Lisbon    3203   815894.00
Dublin    3209   814781.00
Madrid    3204   814543.00
Rome      3205   814188.00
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

An **execution plan** is the list of steps by which SQL Server gets the result. The optimizer from chapter 1 makes it. Each step is called an **operator**.

**How to read it:** the rows come from the innermost steps. In our text form, start with the lines that are furthest to the right, and follow the rows upwards. In Management Studio, read from right to left, and follow the arrows. A thick arrow means many rows. Here is our plan:

1. Two scans read the orders and the customers. From a million orders, 36,641 are left after the date condition.
2. A Hash Match joins each order to its customer.
3. A second Hash Match makes the groups for the cities and adds up the amounts.
4. The Sort puts the ten cities in order.

The expensive part is easy to see: the scan reads 1,000,000 rows and passes on 36,641. We know the remedy from chapter 3, an index that covers the query:

```sql
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate)
INCLUDE (CustomerId, Amount);
GO
SELECT   c.City, COUNT(*) AS Orders, SUM(o.Amount) AS Revenue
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
      Index Seek  IX_Orders_OrderDate            36,641  36,641
      Clustered Index Scan  PK_Customers         50,000  50,000

Logical reads: Customers 239, Orders 127
```

The rest of the plan is the same, but the orders now come from a seek.

### The three kinds of joins in a plan

The sales manager also wants to see the orders of the last few minutes, with the names of the customers. It is 10:40 now, so we ask for the orders since 10:00. It is the same join between the same tables, but the plan is different:

```sql
SELECT o.OrderId, c.Name, o.Amount
FROM   Orders    AS o
JOIN   Customers AS c ON c.CustomerId = o.CustomerId
WHERE  o.OrderDate >= '2026-11-26 10:00';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -    41
  Index Seek  IX_Orders_OrderDate                    41    41
  Clustered Index Seek  PK_Customers                 41    41

Logical reads: Customers 93, Orders 3
```

`JOIN` says which rows belong together. How SQL Server finds them is its own decision, and it has three ways:

| Operator | How it works | When it is chosen |
| --- | --- | --- |
| **Nested Loops** | For each row of the first input, it looks up the partner rows in the second one, usually with a seek | Few rows in the first input, and an index on the second |
| **Hash Match** | It builds a table in memory from the smaller input, in which each value can be found directly (a hash table). Then it looks up each row of the other input in it | Many rows, and no useful order |
| **Merge Join** | It reads two sorted inputs side by side, like a zip | Both inputs are already sorted by the join column, for example by indexes |

For 41 orders, 41 seeks into `Customers` are cheap. For 36,641 orders, it is cheaper to read all customers once and build a hash table. No join is better than the others. It depends on the number of rows. The same technique can also make groups, and the plan then says `Hash Match (Aggregate)`.

### Estimated or actual plan

- **The estimated plan** (Ctrl+L) is made without running the query. It shows the steps and the expected numbers of rows. Use it for a query that takes too long, or that changes data.
- **The actual plan** (Ctrl+M, then run the query) is recorded while the query runs. It also contains the real numbers of rows, the waits and the warnings.

A third way is the **live plan**, which shows a query while it runs. And Query Store, which chapter 14 explains, saves the plans of earlier runs.

The steps are usually the same in all of them. The actual plan adds the measured numbers, and they are what you need for finding a problem.

### What you must know about plans

What do you look at first in the plan of a slow query?

- **Many rows read, few rows returned.** An index is missing, or the condition isn't sargable.
- **The estimated rows are far from the actual rows.** SQL Server planned for the wrong amount of data. Chapter 9 shows why.
- **A Key Lookup with many executions.** A covering index may help.
- **A Sort or a Hash Match with many rows.** Both need memory. If they get too little, they write to tempdb, the database for temporary data, and this is called a **spill**. The plan shows a warning for it, and the usual cause is a wrong estimate.
- **Yellow warning signs,** for example for an implicit conversion.

And some points that are often misunderstood:

- **The cost in percent is an estimate,** even in the actual plan. The step with 90 percent isn't always the slow one. Look at the time and the rows of each step.
- **A scan isn't always bad, and a seek isn't always good.** A scan of a small table is fine, and chapter 4 had a seek that read 18,368 rows and returned 2,041.
- **The green text "Missing Index" is a suggestion for this one query.** Chapter 11 shows what to check before you follow it.

**Remember:**

- A plan shows the operators by which SQL Server gets the rows. In Management Studio, read it from right to left.
- The estimated plan is made without running the query. The actual plan also has the real numbers of rows.
- Nested Loops is good for few rows with an index, Hash Match for many unsorted rows, and Merge Join for two sorted inputs.
- Look for many rows read but few returned, wrong estimates, many lookups, large sorts, and warnings.

**Questions to try:**

- [8.1 A query runs for an hour in production. How do you get its plan?](#answer-8-1)
- [8.2 Why did SQL Server choose a Hash Match for one of our queries and Nested Loops for the other?](#answer-8-2)
- [8.3 The plan contains a Sort. How can you get rid of it?](#answer-8-3)

## 9. Statistics

The optimizer chooses a plan by the number of rows that it expects. But how can it know this number before it runs the query? The next problem shows it. The shop has introduced a new status. This morning, a job marked 20,000 old orders as `Returned`:

```sql
CREATE INDEX IX_Orders_Status ON Orders (Status);
GO
UPDATE Orders SET Status = 'Returned' WHERE OrderId <= 20000;
```

Since then, the page with the returned orders is slow. This time, we print the estimated rows next to the actual rows:

```sql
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

SQL Server expected 1 row and got 20,000. For one row, a seek with one lookup is perfect. For 20,000 rows, it did 20,000 lookups and read 60,059 pages. The whole table has only about 15,000. The plan is bad, because the estimate was wrong.

### Where the estimate comes from

SQL Server keeps **statistics** for each index, and also for other columns that appear in conditions. The main part is the **histogram**: a small table with up to 200 steps that says how often the values appear. It describes only the first column of an index. This is the histogram of our index:

```sql
DBCC SHOW_STATISTICS ('Orders', IX_Orders_Status) WITH HISTOGRAM;
```

```text
RANGE_HI_KEY  RANGE_ROWS  EQ_ROWS  DISTINCT_RANGE_ROWS  AVG_RANGE_ROWS
------------  ----------  -------  -------------------  --------------
Open                   0     2000                    0               1
Shipped                0   998000                    0               1
```

`RANGE_HI_KEY` is a value, and `EQ_ROWS` is the number of rows with exactly this value. The other columns describe the values between two steps, and here there are none. There is no step for `Returned`, because the statistics are older than the new status. So SQL Server expects almost nothing. We update them, and run the query again:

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

Now the estimate is right, and SQL Server chooses the scan, which reads much less. Nothing else has changed: the same query, the same index and the same data. (The table has a few more pages than before, because `Returned` is one letter longer than `Shipped`, and the rows of some full pages had to move.)

### When statistics are updated

SQL Server updates statistics automatically when a query needs them and enough rows have changed. In version 2016 and later, with compatibility level 130 or higher, "enough" for a large table is calculated like this: multiply the number of rows by 1,000, and take the square root. For our million orders, this is 31,623 changes. We changed only 20,000, so nothing happened. The **compatibility level** is a setting of the database. It says which version's behavior it uses, for example after a move to a new server.

- **A new value or a new date is the typical case.** The histogram ends with the newest order that it knows, and "today" is missing. So SQL Server expects almost no rows for today.
- **After a large import, update the statistics yourself.** Many teams also do it every night with a job.
- **`FULLSCAN` reads all rows,** and the automatic update reads only a sample. A sample is faster, but it can be wrong if the values are distributed unevenly.

### What you must know about statistics

- **Statistics describe the data, and don't contain it.** They are small, and only the optimizer uses them.
- **Wrong estimates lead to wrong choices:** lookups instead of a scan, Nested Loops instead of a Hash Match, or too little memory for a sort.
- **Outdated statistics aren't the only reason.** For a local variable, SQL Server makes the plan before it knows the value, and uses an average (question 9.1). Table variables, a function around a column, and conditions on several columns that depend on each other, such as city and country, also give bad estimates.
- **Rebuilding an index, which means creating it again (chapter 12), also updates its statistics,** with all rows. Reorganizing it doesn't. So a rebuild often helps because of the statistics, and not because of the index.
- **An update of statistics makes new plans.** SQL Server saves plans and uses them again, as chapter 10 shows. After the update, it makes new plans for this table the next time they are needed. This is called compiling. It costs a little processor time, so don't do it every few minutes.
- **Leave the automatic options on.** `AUTO_CREATE_STATISTICS` and `AUTO_UPDATE_STATISTICS` are on by default.

**Remember:**

- The optimizer estimates the number of rows from statistics, and chooses the plan by this estimate.
- A histogram has up to 200 steps, and describes the first column of the index.
- If the estimated and the actual rows are far apart, check the statistics first.
- The automatic update needs many changes, about 32,000 for a table with a million rows. After a large import, update the statistics yourself.

**Questions to try:**

- [9.1 The same query is fast with a fixed value and slow with a local variable. Why?](#answer-9-1)
- [9.2 How do you see when statistics were last updated?](#answer-9-2)

## 10. Parameter sniffing

The application doesn't send fixed values. It calls a stored procedure, which is a query with parameters that is saved in the database. The page of the support team now uses the procedure below. To see the problem, we go back to the simple index of chapter 1:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
CREATE OR ALTER PROCEDURE dbo.GetOrdersOfCustomer @CustomerId int
AS
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  CustomerId = @CustomerId;
```

Since then, support calls every few days: "The page is terribly slow today, but only for some customers." The next day, it is fast again. To see the reason, we first switch off a feature that newer versions of SQL Server have for this problem:

```sql
ALTER DATABASE SCOPED CONFIGURATION
SET PARAMETER_SENSITIVE_PLAN_OPTIMIZATION = OFF;
```

Somebody opens customer 4711, and then the big dealer:

```sql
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

For customer 1, SQL Server also expected 18 rows, although the statistics know that there are 125,000. (With the hint in chapter 3, there were slightly more reads, because SQL Server expected many lookups and read pages ahead.) The reason is the **plan cache**. Making a plan costs processor time, so SQL Server saves it and uses it again. It made the plan for the first call, with the value 4711. This is **parameter sniffing**: SQL Server looks at the parameter values of the first call, makes the plan for them, and reuses it for all other values.

Now the other way round. `sp_recompile` removes the saved plan, and this time the big dealer comes first:

```sql
EXEC sys.sp_recompile 'dbo.GetOrdersOfCustomer';
EXEC dbo.GetOrdersOfCustomer @CustomerId = 1;
```

Then somebody opens customer 4711 again:

```sql
EXEC dbo.GetOrdersOfCustomer @CustomerId = 4711;
```

```text
Plan                                          Estimated  Actual
--------------------------------------------  ---------  ------
Clustered Index Scan  PK_Orders                 125,000      18

Logical reads: 15,178
```

Now every small customer gets the scan. This explains the calls: the speed depends on who opened the page first after the plan had disappeared from the cache, for example after a restart or an update of the statistics.

**Parameter sniffing isn't a mistake.** Usually it is good, because most values return a similar number of rows. It becomes a problem only if the values are distributed very unevenly, which is called **data skew**.

### Five ways to fix parameter sniffing

| Fix | What it does | The price |
| --- | --- | --- |
| A covering index | One plan is good for all values, because there are no lookups | A larger index |
| `OPTION (RECOMPILE)` | A new plan for each call | Processor time for every call, so not for a query that runs very often |
| `OPTION (OPTIMIZE FOR (@CustomerId = 4711))` | Always the plan for this value | Bad for the big dealer, but the same every day |
| `OPTION (OPTIMIZE FOR UNKNOWN)` | A plan for the average value | Bad for customers far from the average, such as the big dealer, but the same every day |
| Two procedures, one for big dealers | Each has its own plan | More code |

The best fix is often the first one. If one plan is good for all values, it doesn't matter who comes first. The procedure and the application stay as they are:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount)
WITH (DROP_EXISTING = ON);
GO
EXEC dbo.GetOrdersOfCustomer @CustomerId = 4711;
GO
EXEC dbo.GetOrdersOfCustomer @CustomerId = 1;
```

```text
Plan                                          Estimated   Actual
--------------------------------------------  ---------  -------
Index Seek  IX_Orders_CustomerId                     18  125,000

Logical reads: 422
```

The estimate for customer 1 is still wrong, but it does no harm anymore, because the plan is right for both.

### What newer versions do

Since SQL Server 2022, the feature that we switched off has been on by default, if the database has compatibility level 160 or higher. It is called **parameter sensitive plan optimization**. SQL Server sees in the histogram that the values are very uneven, and keeps up to three plans for the condition: for few rows, for a medium number and for many. We go back to the first index and switch the feature on again:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
WITH (DROP_EXISTING = ON);

ALTER DATABASE SCOPED CONFIGURATION
SET PARAMETER_SENSITIVE_PLAN_OPTIMIZATION = ON;
GO
EXEC dbo.GetOrdersOfCustomer @CustomerId = 4711;
GO
EXEC dbo.GetOrdersOfCustomer @CustomerId = 1;
```

```text
Plan                                          Estimated   Actual
--------------------------------------------  ---------  -------
Clustered Index Scan  PK_Orders                 125,000  125,000

Logical reads: 15,178
```

Customer 1 gets a scan now, although customer 4711 came first. This doesn't solve every case: the feature works only for conditions with `=`, and only if SQL Server finds the skew large enough. SQL Server 2025 adds the same idea for optional parameters, which question 10.1 shows.

### What you must know about parameter sniffing

- **How do you recognize it?** The same query is sometimes fast and sometimes slow, and the actual plan shows a large difference between estimated and actual rows. In the properties of the plan, compare the "compiled value" with the "runtime value" of the parameter.
- **What do you do in an emergency?** For a procedure, remove the bad plan with `sp_recompile`. For a query of the application, force a good plan in Query Store (chapter 14). Don't clear the whole plan cache in production, because then SQL Server must compile every query again.
- **Query Store helps to see it.** It keeps the plans of a query with their speed, and you can force the good one for the time being.
- **Local variables avoid sniffing, and are rarely the right fix.** SQL Server then plans for an average value, as in question 9.1.
- **It isn't only for procedures.** The same happens with parameterized queries from .NET, for example from EF Core, the library that writes the SQL for you.

**Remember:**

- SQL Server makes the plan for the values of the first call, saves it, and reuses it for other values. This is parameter sniffing.
- It is a problem only if the values are very uneven, so that one plan isn't good for all of them. The sign: the same query is sometimes fast and sometimes slow.
- Fixes: a covering index, `OPTION (RECOMPILE)` for rare queries, or `OPTIMIZE FOR` a typical value.
- SQL Server 2022 and later can keep several plans for one query with an `=` condition.

**Questions to try:**

- [10.1 A search page has optional filters. How do you write the query so that it is fast?](#answer-10-1)
- [10.2 A procedure is slow in the application and fast in Management Studio. Why?](#answer-10-2)

## 11. What indexes cost

The other teams have noticed how much faster the support page is, and now everybody asks for an index. Why don't we simply create one for every column? A partner sends us new orders every hour, so we test it with an import of 1,000 orders. First, the table has only its clustered index:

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

Each new order must also be added to every nonclustered index, in the right place. For the import, this means about six times as many page reads. So an index is a trade: some reads become faster, and every insert becomes slower.

- **`INSERT` and `DELETE` change every index,** except filtered indexes that don't contain the row.
- **`UPDATE` changes only the indexes that contain a changed column.** A new address costs nothing extra here, because no index contains it.
- **Indexes also need space,** on the disk, in memory and in every backup.

### Which indexes does nobody use?

SQL Server counts how often each index is used. We run one search:

```sql
SELECT OrderId, Amount FROM Orders WHERE CustomerId = 4711;
```

Then we look at the numbers:

```sql
SELECT i.name, u.user_seeks, u.user_scans, u.user_lookups, u.user_updates
FROM   sys.indexes AS i
LEFT JOIN sys.dm_db_index_usage_stats AS u
       ON u.object_id = i.object_id AND u.index_id = i.index_id
      AND u.database_id = DB_ID()
WHERE  i.object_id = OBJECT_ID('Orders');
```

```text
name       user_seeks  user_scans  user_lookups  user_updates
---------  ----------  ----------  ------------  ------------
PK_Orders           2           0             1             2
IX_1                1           0             0             1
IX_2                0           0             0             1
IX_3                0           0             0             1
IX_4                0           0             0             1
IX_5                0           0             0             1
```

`IX_2` to `IX_5` were never read, but the import had to update them. (The two seeks of `PK_Orders` come from the imports, which copied old orders.) In a real system, these are candidates for deletion. First check three things: the counters start at zero when the server restarts, a report may run only once a quarter, and an index may enforce a `UNIQUE` rule.

### Which indexes are missing?

SQL Server also remembers which indexes it would have liked. We delete our index on the customer and search again:

```sql
DROP INDEX IX_1 ON Orders;
GO
SELECT OrderId, Amount FROM Orders WHERE CustomerId = 4711;
```

```sql
SELECT d.equality_columns, d.inequality_columns, d.included_columns, s.user_seeks
FROM   sys.dm_db_missing_index_details AS d
JOIN   sys.dm_db_missing_index_groups AS g ON g.index_handle = d.index_handle
JOIN   sys.dm_db_missing_index_group_stats AS s
       ON s.group_handle = g.index_group_handle
WHERE  d.database_id = DB_ID();
```

```text
equality_columns  inequality_columns  included_columns  user_seeks
----------------  ------------------  ----------------  ----------
[CustomerId]                    NULL              NULL           1
```

The first two columns say which columns are searched with `=` and which with a range. SQL Server doesn't suggest including `Amount` here, because lookups for 18 rows are cheap. This is the same suggestion as the green text in a plan. It is a hint and not an order: it looks at one query, doesn't say the best column order, ignores the cost for writes, and may suggest five similar indexes. Often it is better to extend an index that exists.

### What you must know about the cost of indexes

- **How many indexes are too many?** There is no fixed number. Each one must earn its place: an important query needs it, and no other index does the job. Tables with many writes should have few.
- **How do you decide which columns to index?** Start with an important query, and not with a column. Columns with `=` go first, then the range or the sort. Columns that are only shown go into `INCLUDE`. Check if you can extend an existing index, and compare the gain with the cost for writes.
- **Look for duplicates.** An index on `(CustomerId)` next to one on `(CustomerId, OrderDate)` only costs time and space.
- **More indexes also give the optimizer more to compare,** so making a plan takes a little longer.
- **For a very large load,** it can be faster to disable the nonclustered indexes first and rebuild them afterwards. While they are disabled, queries can't use them.
- **Creating an index on a large table blocks changes.** With `ONLINE = ON`, the table stays usable, and with `RESUMABLE = ON`, you can pause the work and go on later. This needs the Enterprise or Enterprise Developer edition, or Azure SQL.

**Remember:**

- Every insert and delete must update all indexes, except filtered ones that don't contain the row. An update changes only the indexes with a changed column.
- Create an index for an important query: first the columns with `=`, then the range or the sort, and the rest in `INCLUDE`.
- `sys.dm_db_index_usage_stats` shows which indexes were read since the last restart.
- A missing index suggestion looks at only one query. First try to extend an existing index.

**Questions to try:**

- [11.1 SQL Server suggests an index on `(CustomerId)` with four included columns. Do you create it?](#answer-11-1)
- [11.2 A table has 15 indexes and slow inserts. How do you decide which ones to drop?](#answer-11-2)

## 12. Fragmentation and maintenance

Every Sunday, a job rebuilds all indexes of the shop, and it now runs for hours. The administrator asks if we really need it. To answer this, we have to see what happens to an index over time. We create one, and then the partner sends 50,000 orders of all customers:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
INSERT INTO Orders
SELECT OrderId + 1000000, CONCAT('SO-', OrderId + 1000000), CustomerId,
       '2026-11-26 11:00', 'Open', Amount, Address
FROM   Orders WHERE OrderId <= 50000;
GO
SELECT i.name, s.page_count AS Pages,
       CAST(s.avg_page_space_used_in_percent AS int) AS PercentFull,
       CAST(s.avg_fragmentation_in_percent AS int) AS PercentFragmented
FROM   sys.dm_db_index_physical_stats
           (DB_ID(), OBJECT_ID('Orders'), NULL, NULL, 'SAMPLED') AS s
JOIN   sys.indexes AS i ON i.object_id = s.object_id AND i.index_id = s.index_id;
```

```text
name                  Pages  PercentFull  PercentFragmented
--------------------  -----  -----------  -----------------
PK_Orders             15895           99                  0
IX_Orders_CustomerId   3261           55                 92
```

The table itself is fine. The new orders have the highest IDs, so they were added at the end. The index on the customer looks bad, and this is why: it was full, and the new entries belong everywhere in the middle. When an entry doesn't fit into its page, SQL Server moves about half of the page to a new one. This is a **page split**, and it has two effects:

- **The pages are only partly full.** The same data needs more pages, in memory and on the disk, so a scan reads more.
- **The pages are in the wrong physical order.** This is **fragmentation**: the next page in the order of the index isn't the next page in the file. It mattered a lot for old hard disks, which had to move to each place, and matters much less for SSDs.

### Reorganize or rebuild

There are two ways to repair it. `REORGANIZE` tidies up the existing index:

```sql
ALTER INDEX IX_Orders_CustomerId ON Orders REORGANIZE;
```

`REBUILD` creates it again. We take this one, and measure again:

```sql
ALTER INDEX IX_Orders_CustomerId ON Orders REBUILD;
GO
SELECT page_count AS Pages,
       CAST(avg_page_space_used_in_percent AS int) AS PercentFull,
       CAST(avg_fragmentation_in_percent AS int) AS PercentFragmented
FROM   sys.dm_db_index_physical_stats
           (DB_ID(), OBJECT_ID('Orders'),
            INDEXPROPERTY(OBJECT_ID('Orders'), 'IX_Orders_CustomerId', 'IndexID'),
            NULL, 'SAMPLED');
```

```text
Pages  PercentFull  PercentFragmented
-----  -----------  -----------------
 1817           99                  0
```

| Question | `REORGANIZE` | `REBUILD` |
| --- | --- | --- |
| What does it do? | It puts the leaf pages in order and fills them, step by step | It builds the index again from the beginning |
| Can others work with the table? | Yes, always | Only with `ONLINE = ON`, in the Enterprise or Enterprise Developer edition |
| Can you stop it? | Yes, the work so far is kept | The work so far is lost, unless it was started as resumable |
| Are the statistics updated? | No | Yes, with all rows. If the index is partitioned (chapter 13) or the rebuild is resumable, only with a sample |

### What you must know about index maintenance

- **"Reorganize above 5 percent, rebuild above 30 percent" is an old rule.** Many people still give it as the answer. Microsoft's current guide has no such numbers. It says: measure if maintenance makes your queries faster, and look at how full the pages are, which often matters more than the fragmentation.
- **Often, only the statistics helped.** A rebuild also updates them. So first try `UPDATE STATISTICS`, which is much cheaper.
- **Small indexes don't matter.** An old rule of thumb is to ignore the fragmentation below a thousand pages.
- **The fill factor** leaves free space in the leaf pages when the index is built. `FILLFACTOR = 80` fills them to 80 percent, so new entries in the middle cause fewer page splits. The price is a larger index, so scans and long ranges read more pages.
- **Leave the fill factor at 100 percent, which is the default,** except for an index with many page splits, such as one on random GUIDs. For a key that always grows, a lower one only wastes space.
- **What do we tell the administrator?** Update the statistics every night, and rebuild only the few large indexes for which a measurement shows that it helps.

**Remember:**

- New entries in the middle of a full index cause page splits. Its pages are then partly empty and out of order.
- `REORGANIZE` tidies up the pages while others work, and doesn't update statistics. `REBUILD` builds the index again and updates them.
- Don't rebuild everything out of habit. Update the statistics first, and measure.
- A fill factor below 100 percent means fewer page splits, but scans read more pages.

**Questions to try:**

- [12.1 After the weekly rebuild, a query is fast. By Thursday, it is slow again. Is fragmentation the reason?](#answer-12-1)
- [12.2 For which index would you choose a fill factor of 80?](#answer-12-2)

## 13. Reports on millions of rows

So far, every request needed only a part of the rows. Now the manager wants to see the number of orders and the revenue of each year. This query needs every order, so a seek can't help. All it can do is read the whole table:

```sql
SELECT   YEAR(OrderDate) AS OrderYear, COUNT(*) AS Orders, SUM(Amount) AS Revenue
FROM     Orders
GROUP BY YEAR(OrderDate)
ORDER BY OrderYear;
```

```text
OrderYear  Orders       Revenue
---------  ------  ------------
     2025  525599  133764390.00
     2026  474401  120735280.00
```

```text
Plan                                          Rows read       Rows
--------------------------------------------  ---------  ---------
Sort                                                  -          2
  Hash Match (Aggregate)                              -          2
    Clustered Index Scan  PK_Orders           1,000,000  1,000,000

Logical reads: 15,178
```

We need only two columns, but SQL Server reads complete rows, with the address and all the rest. For such reports, there is another kind of index.

### Columnstore indexes

All indexes so far store the data row by row, and this is called **rowstore**. A **columnstore index** stores it column by column:

```sql
CREATE NONCLUSTERED COLUMNSTORE INDEX CS_Orders
ON Orders (OrderDate, CustomerId, Status, Amount);
GO
SELECT   YEAR(OrderDate) AS OrderYear, COUNT(*) AS Orders, SUM(Amount) AS Revenue
FROM     Orders
GROUP BY YEAR(OrderDate)
ORDER BY OrderYear;
```

```text
Plan                                          Rows read       Rows
--------------------------------------------  ---------  ---------
Sort                                                  -          2
  Hash Match (Aggregate)                              -          2
    Columnstore Index Scan  CS_Orders                 -  1,000,000

Logical reads: 2,684
```

It is faster for three reasons, and the first one saves most of the page reads:

- **It reads only the columns that the query needs,** here two of seven.
- **The values of one column are similar, so they can be compressed well.** For example, `Shipped` appears 998,000 times.
- **SQL Server processes the rows in batches** of up to 900, instead of one after the other. This is called **batch mode**, and it saves processor time, because the work around each row is done only once for the whole batch.

| Question | Rowstore (B-tree) | Columnstore |
| --- | --- | --- |
| Good for | Finding a few rows, and changing single rows | Reading millions of rows, with `SUM`, `COUNT` and `GROUP BY` |
| Bad for | Totals over the whole table | Finding one row, and many small changes |
| Typical system | OLTP (online transaction processing): the daily work of a shop, with many short queries | OLAP (online analytical processing): reports and data warehouses |

A **clustered columnstore index** is the table itself, and fits a large table for reports. A **nonclustered columnstore index** is a copy, like ours. The shop goes on working with the normal table, and the reports use the copy. But every new or changed order must change this copy, too, so on a busy table, measure the writes first.

**Why not simply a covering index?** For this one report, an index on `OrderDate` that includes `Amount` would read nearly as few pages: the scan in chapter 5 read 2,851. But it helps only this query. One columnstore index serves many different reports, and batch mode saves processor time.

### Other ways for large tables

- **An indexed view:** a normal view is only a saved query that you read like a table. An indexed view also stores the finished result, for example the revenue of each day. Reading it is very fast, but every change of an order must update it, too. Question 13.1 shows one.
- **Partitioning** divides a large table into parts, for example one for each month. The table still looks like one table. Its main advantage is maintenance: you can empty the part of an old month with `TRUNCATE TABLE`, or move it to another table with `SWITCH`. Both need only a moment, because the rows aren't deleted one by one. Partitioning isn't a replacement for an index.

### What you must know about reports

- **When is a columnstore index the right choice?** For large tables, from about a million rows, whose queries read many rows and few columns. It works in groups of up to 1,048,576 rows, so a small table gains little.
- **Changes are more expensive.** New rows first go into a small rowstore part, and are compressed later. Deleted rows are only marked. So it is a bad fit for tables with very many updates.
- **OLTP or OLAP?** For the daily work, use a few narrow rowstore indexes. For reports, use columnstore.
- **When do the reports leave the main database?** When they disturb the daily work, although their queries are tuned. The next step is a readable copy of the database, and after it a separate database for reports. The price is data that is a few seconds or hours old, and one more system to take care of.
- **Partitioning helps a query only if the condition contains the partition column.** Then SQL Server skips the other parts.

**Remember:**

- A columnstore index stores and compresses each column separately, for totals over many rows.
- A rowstore index is made for finding and changing a few rows.
- An indexed view stores a finished result, and every change must update it.
- Partitioning is mainly for maintenance, such as removing old data quickly.

**Questions to try:**

- [13.1 The start page of the manager shows the revenue of each day. How can it be fast without a columnstore index?](#answer-13-1)
- [13.2 "The table is slow, so let's partition it." What do you answer?](#answer-13-2)

## 14. Tuning a slow query, step by step

It is Monday morning, and the message is: "The shop is slow." Nobody knows which page or which query. This is also the most common question on this topic in interviews: "A query is slow. What do you do?" The answer should be a method, and not "I add an index". We go through it once with our shop.

### Step 1: ask, and find the query

First we ask: since when has it been slow? For everybody or for some? Always or sometimes? What was changed? The answers often lead directly to the cause. Here, all we learn is that it has been slow for everybody since last week, and that nobody knows of a change. So we have to find the query ourselves.

**Query Store** is a part of SQL Server that saves queries with their plans, times and reads. By default, it leaves out rare and very small queries, but our setup script tells it to save all of them. It has been on by default for new databases since version 2022, and you can switch it on in version 2016 and later. To have something to find, we run three queries of the shop. The one in the middle is a list of the three largest orders from Berlin in November. Nobody told us that, since last week, it has been on the start page of all employees:

```sql
SELECT Name, City FROM Customers WHERE CustomerId IN (1, 4711);
GO
SELECT TOP (3) o.OrderId, c.Name, o.OrderDate, o.Amount
FROM   Orders AS o
JOIN   Customers AS c ON c.CustomerId = o.CustomerId
WHERE  c.City = 'Berlin'
AND    YEAR(o.OrderDate) = 2026 AND MONTH(o.OrderDate) = 11
ORDER BY o.Amount DESC, o.OrderId;
GO
SELECT Status, Amount FROM Orders WHERE OrderId IN (500000, 500001);
```

Then we ask which queries read the most pages in total:

```sql
EXEC sys.sp_query_store_flush_db;

SELECT TOP (3) LEFT(t.query_sql_text, 40) AS QueryText,
       SUM(s.count_executions) AS Runs,
       SUM(s.count_executions * s.avg_logical_io_reads) AS TotalReads
FROM   sys.query_store_query_text AS t
JOIN   sys.query_store_query AS q ON q.query_text_id = t.query_text_id
JOIN   sys.query_store_plan AS p ON p.query_id = q.query_id
JOIN   sys.query_store_runtime_stats AS s ON s.plan_id = p.plan_id
WHERE  q.is_internal_query = 0
GROUP BY t.query_sql_text
ORDER BY TotalReads DESC;
```

```text
QueryText                                 Runs  TotalReads
----------------------------------------  ----  ----------
SELECT TOP (3) o.OrderId, c.Name, o.Orde     1       15417
SELECT Status, Amount FROM Orders WHERE      1           6
SELECT Name, City FROM Customers WHERE C     1           4
```

Sort by the **total**, and not by the slowest single run. A query with 50 reads that runs a million times a day can cost more than a slow report at night. Here, we ran each query only once. In Management Studio, the report "Top Resource Consuming Queries" shows the same list.

### Step 2: is it running or waiting?

A query can be slow for two reasons. Compare the processor time with the total time, which `SET STATISTICS TIME ON` shows:

- **It is working:** both times are similar. It reads or calculates too much. Look at the plan.
- **It is waiting:** the total time is much longer than the processor time. Look at what it is waiting for. A better index for this query doesn't help if it waits for the lock of another one.

| Wait type | It waits for | Usual cause |
| --- | --- | --- |
| `LCK_M_...` | A lock, which protects a row while somebody else changes it | A long transaction, or an update without an index |
| `PAGEIOLATCH_...` | Pages from the disk | Scans of large tables, or too little memory |
| `CXPACKET` | Other threads of the same query | A large query runs on several processors at once |
| `ASYNC_NETWORK_IO` | The application, which takes the rows slowly | Too many rows, or a slow loop in the application |

A **transaction** is a group of changes that are saved together or not at all. Its locks stay until it ends.

`sys.dm_exec_requests` shows what each running query is waiting for at this moment, and which session blocks it.

### Step 3: measure and read the plan

With `SET STATISTICS TIME ON`, our query shows 375 milliseconds of processor time and 374 in total. So it isn't waiting. It simply does too much work. We look at the actual plan:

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

A million orders are read, and 36,641 are used. Two causes come together: there is no index on the date, and the condition isn't sargable.

### Step 4: change one thing at a time

First the condition, because it changes nothing for other queries. We write a range instead of the two functions:

```sql
SELECT TOP (3) o.OrderId, c.Name, o.OrderDate, o.Amount
FROM   Orders AS o
JOIN   Customers AS c ON c.CustomerId = o.CustomerId
WHERE  c.City = 'Berlin'
AND    o.OrderDate >= '2026-11-01' AND o.OrderDate < '2026-12-01'
ORDER BY o.Amount DESC, o.OrderId;
```

```text
Logical reads: Orders 15,178, Customers 239
```

This alone saves nothing, because there is no index that could use the range. We check if we can extend an existing one, but the table has only its primary key. So we create the index that covers the query:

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
Plan                                          Rows read    Rows
--------------------------------------------  ---------  ------
Sort                                                  -       3
  Hash Match                                          -   3,209
    Clustered Index Scan  PK_Customers           50,000   5,000
    Index Seek  IX_Orders_OrderDate              36,641  36,641

Logical reads: Orders 127, Customers 239
```

The reads of `Orders` fell from 15,178 to 127, and the result is the same.

### Step 5: check and watch

- **Compare the results** of the old and the new query. A fast query with a wrong result is worse than a slow one.
- **Test with real amounts of data,** and with a big and a small value, because of parameter sniffing.
- **Look at the writes,** and at other queries on this table.
- **Look at Query Store again some days later.** Is the query gone from the top of the list?

### Which cause, which fix?

| What you see | Likely cause | What helps |
| --- | --- | --- |
| Many rows read, few returned | Missing index, or wrong column order | An index for this condition (chapters 1 and 4) |
| A scan, although the index exists | The condition isn't sargable | Rewrite the condition (chapter 5), or use the right type (chapter 6) |
| A Key Lookup for many rows | The index doesn't cover the query | `INCLUDE` (chapter 3) |
| Estimated and actual rows far apart | Old statistics, or a variable | `UPDATE STATISTICS` (chapter 9) |
| Sometimes fast, sometimes slow | Parameter sniffing, or blocking | Chapter 10, or shorter transactions |
| Little work, but a long time | It is waiting | Find the wait type |
| Fast query, slow page | The application runs it hundreds of times | One query for all rows, instead of one for each row (the N+1 problem) |

### What you must know about tuning

- **How do you find the query without Query Store?** `sys.dm_exec_query_stats` shows the total reads and times of all queries whose plans are still in the cache. To record what happens from now on, use Extended Events, which has replaced the old Profiler.
- **It was slow last night at three. How do you investigate it now?** With Query Store. It keeps its numbers for each hour, and in version 2017 and later, also what the queries waited for.
- **Reduce the work first, and buy hardware last.** More memory hides a scan for some months.
- **Return less.** Only the needed columns, only the needed rows, and pages instead of long lists.
- **`WITH (NOLOCK)` isn't a way of tuning.** The query doesn't wait for the changes of others, but it can return rows that are later rolled back, miss rows, or read them twice. If readers and writers block each other, consider the option `READ_COMMITTED_SNAPSHOT` of the database. With it, readers see the last saved version of a row and don't wait.
- **Hints are the last choice.** They fix the plan, although the data goes on changing. If you need one, write down why.
- **In an emergency, a quick step is fine:** force the last good plan in Query Store, or remove the bad one. Then look for the cause.

**Remember:**

- Ask what changed and who is affected, find the query, check if it is running or waiting, read the actual plan, change one thing, and compare.
- Query Store shows which queries cost the most in total, and keeps their old plans.
- If the processor time is much shorter than the total time, the query is waiting, and an index may not help.
- Test the result, the writes, and values with few and with many rows.

**Questions to try:**

- [14.1 A query was fast yesterday and is slow today, and nobody changed the code. What do you check?](#answer-14-1)
- [14.2 All users say that everything has been slow for ten minutes. What do you do first?](#answer-14-2)
- [14.3 An `UPDATE` of one order needs 30 seconds. The plan shows a seek for one row. What is going on?](#answer-14-3)

## 15. Answers

Try each question before you read its answer. Every answer was run on fresh data, so run `setup.sql` again before each one.

#### <a id="answer-1-1"></a>1.1 Find an order by its number

We create an index on the column of the condition. The number is unique, so we make the index unique, too. It then also stops duplicates:

```sql
CREATE UNIQUE INDEX UX_Orders_OrderNumber ON Orders (OrderNumber);
GO
SELECT OrderId, CustomerId, Amount FROM Orders WHERE OrderNumber = 'SO-0500000';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -     1
  Index Seek  UX_Orders_OrderNumber                   1     1
  Key Lookup  PK_Orders                               1     1

Logical reads: 6
```

Without the index, this is a scan of the whole table, as in chapter 1.

#### <a id="answer-1-2"></a>1.2 An index on a table with 50 rows?

Not for speed. All 50 rows probably fit on one page, and SQL Server can't read less than one page. An index that is needed for a rule, such as the primary key or a `UNIQUE` constraint, is still right. The clustered index on the primary key is enough here.

#### <a id="answer-1-3"></a>1.3 How can an index help MAX?

The index is sorted, so the highest amount is at its end:

```sql
CREATE INDEX IX_Orders_Amount ON Orders (Amount);
GO
SELECT MAX(Amount) AS HighestAmount FROM Orders;
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Stream Aggregate                                      -     1
  Top                                                 -     1
    Index Scan  IX_Orders_Amount                      1     1

Logical reads: 3
```

The other two steps only pass on this one row. The word "scan" is misleading here. SQL Server starts at the end of the index and stops after the first row. It works in the same way for `MIN` and for `TOP (1) ... ORDER BY Amount`.

#### <a id="answer-2-1"></a>2.1 Should the primary key always be the clustered index?

Usually yes, and it is the default. An `IDENTITY` key is narrow and unique, always grows, and never changes. There are two typical exceptions:

- **The key is a random GUID.** Then make the primary key nonclustered, and cluster by a column that grows, such as a number or the date of creation.
- **Nearly all queries read ranges of another column,** for example the readings of a sensor by time. Then clustering by the time avoids many lookups.

In both cases, the primary key stays as the rule for unique rows.

#### <a id="answer-2-2"></a>2.2 Why is a random GUID a bad clustered key?

Mainly because its values are random. Its size is the smaller reason.

The clustered index is the table, and its rows are stored in the order of the key. So the key of a new row decides which page it belongs to. An `IDENTITY` number is always the highest one. The row goes to the last page, and full pages stay as they are. But a random GUID can belong anywhere. Here, letters stand for the GUIDs, four rows fit on a page, and `C` arrives:

```text
Before   Page 1: A B D E     Page 2: K M P T

After    Page 1: A B C _     Page 3: D E _ _     Page 2: K M P T
```

`C` belongs between `B` and `D`, but page 1 is full. SQL Server must create page 3 and move half of the rows there. This is a page split, and with random values, it happens again and again:

- **Inserts are slower,** because each split moves rows and writes more to the log.
- **The pages are partly empty,** so the same data needs more of them, on the disk and in memory.
- **The new rows are spread over the whole table.** With `IDENTITY`, inserts need only the last page in memory. With random values, they can need any page.

We insert 20,000 rows into two tables, to see how much this costs:

```sql
CREATE TABLE OrdersById   (Id int IDENTITY PRIMARY KEY, Address char(100));
CREATE TABLE OrdersByGuid (Id uniqueidentifier PRIMARY KEY, Address char(100));
SET NOCOUNT ON;
DECLARE @i int = 1;
WHILE @i <= 20000
BEGIN
    INSERT INTO OrdersById (Address) VALUES ('Street 1');
    INSERT INTO OrdersByGuid (Id, Address) VALUES (NEWID(), 'Street 1');
    SET @i += 1;
END;

SELECT OBJECT_NAME(object_id) AS TableName, page_count AS Pages,
       CAST(avg_page_space_used_in_percent AS int) AS PercentFull,
       CAST(avg_fragmentation_in_percent AS int) AS PercentFragmented
FROM   sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'SAMPLED')
WHERE  object_id IN (OBJECT_ID('OrdersById'), OBJECT_ID('OrdersByGuid'))
ORDER BY TableName DESC;
```

```text
TableName     Pages  PercentFull  PercentFragmented
------------  -----  -----------  -----------------
OrdersById      282           98                  0
OrdersByGuid    461           66                 98
```

The table with the GUID needs many more pages. (Your numbers differ a little, because the values are random.) But is this the size of the key, or the page splits? A rebuild creates the index again with full pages, so after it, only the size makes a difference:

```sql
ALTER INDEX ALL ON OrdersByGuid REBUILD;

SELECT OBJECT_NAME(object_id) AS TableName, page_count AS Pages,
       CAST(avg_page_space_used_in_percent AS int) AS PercentFull,
       CAST(avg_fragmentation_in_percent AS int) AS PercentFragmented
FROM   sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'SAMPLED')
WHERE  object_id IN (OBJECT_ID('OrdersById'), OBJECT_ID('OrdersByGuid'))
ORDER BY TableName DESC;
```

```text
TableName     Pages  PercentFull  PercentFragmented
------------  -----  -----------  -----------------
OrdersById      282           98                  0
OrdersByGuid    313           98                  0
```

The larger key costs only about 30 pages. The page splits cost more than four times as many, and they start again with the next inserts. Chapter 12 explains the last two columns.

The size matters more in the other indexes, because the 16 bytes are copied into every nonclustered index.

**What if the application needs GUIDs?** Make the GUID a nonclustered primary key, and cluster by a column that grows. The small index on the GUID still has page splits, but the table doesn't. `NEWSEQUENTIALID()` creates GUIDs that grow. `Guid.CreateVersion7()` in .NET 9 and later also creates values that grow with time, but SQL Server compares the bytes of a GUID in an unusual order, so they don't arrive in sorted order there.

#### <a id="answer-2-3"></a>2.3 A table without a clustered index

It is a heap. In `sys.indexes`, it appears with the type `HEAP` and no name:

```sql
SELECT OrderId, Amount INTO OrdersById FROM Orders;
CREATE INDEX IX_OrdersById_OrderId ON OrdersById (OrderId);

SELECT name, type_desc FROM sys.indexes WHERE object_id = OBJECT_ID('OrdersById');
```

```text
name                   type_desc
---------------------  ------------
NULL                   HEAP
IX_OrdersById_OrderId  NONCLUSTERED
```

```sql
SELECT OrderId, Amount FROM OrdersById WHERE OrderId = 500000;
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -     1
  Index Seek  IX_OrdersById_OrderId                   1     1
  RID Lookup  OrdersById                              1     1

Logical reads: 4
```

Without a clustered key, the index stores the physical address of the row, and the lookup is called RID Lookup. Without any index, the plan would show a Table Scan.

#### <a id="answer-3-1"></a>3.1 Show the status, too

Add `Status` to the included columns of the existing index. Don't create a second one:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount);

CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount, Status)
WITH (DROP_EXISTING = ON);
GO
SELECT OrderId, OrderDate, Amount, Status FROM Orders WHERE CustomerId = 1;
```

```text
Plan                                          Rows read     Rows
--------------------------------------------  ---------  -------
Index Seek  IX_Orders_CustomerId                125,000  125,000

Logical reads: 591
```

There is still no lookup. The price: when the status of an order changes, the index changes, too. So ask first if this query is important enough.

#### <a id="answer-3-2"></a>3.2 Why not put all columns into the key?

Mainly because changes become more expensive. The queries would be just as fast, but there are three disadvantages, with the most important one first:

- **Every change of such a column moves the entry** to another place, because the index is sorted by it. A change of an included column stays in the same place.
- **It says something wrong to the next developer:** that we search or sort by these columns.
- **The upper levels of the tree get larger,** because key columns are stored on all levels. This is often a small effect. With the date and the amount in the key of our index, they grow from 9 to 14 pages, and the leaf level has 3,345 in both cases.

The key also has limits: 32 columns and 1,700 bytes.

#### <a id="answer-4-1"></a>4.1 Which of the two indexes can go?

Usually the one on `(CustomerId)`. The other one starts with the same column, so it can do everything that the small one does. The small one is only a little better for reads, because it has fewer pages, and it costs time for every insert. Before you drop it, check that it isn't unique, that it has no other included columns, and that no query names it in a hint.

#### <a id="answer-4-2"></a>4.2 The three newest orders of customer 1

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
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Top                                                   -     3
  Index Seek  IX_Orders_Customer_Date                 3     3

Logical reads: 3
```

It reads one page on each of the three levels. SQL Server goes to the last entry of customer 1, reads three entries backwards and stops. The customer has 125,000 orders, and this makes no difference.

#### <a id="answer-4-3"></a>4.3 The best index for a range and a sort

`Status` comes first, because it is used with `=`. After it, there are two possible columns, and an index can serve only one of them completely:

- **`(Status, Amount) INCLUDE (OrderDate)`** reads only the orders above 400, but then SQL Server has to sort them.
- **`(Status, OrderDate) INCLUDE (Amount)`** reads all open orders in the right order, and needs no sort.

```sql
CREATE INDEX IX_Status_Amount ON Orders (Status, Amount) INCLUDE (OrderDate);
CREATE INDEX IX_Status_Date ON Orders (Status, OrderDate) INCLUDE (Amount);
GO
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  Status = 'Open' AND Amount > 400
ORDER BY OrderDate;
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Index Seek  IX_Status_Date                        2,000   404

Logical reads: 11
```

With both indexes, SQL Server chose the second one here. It depends on the data. If the range keeps only a few rows, sorting them is cheap, and the first one wins. If the range keeps many rows, or the query has a `TOP`, avoid the sort: SQL Server can then stop after the first rows.

#### <a id="answer-5-1"></a>5.1 Move the calculation to the other side

"Seven days after the order date is 26 November or later" means that the order date is 19 November or later:

```sql
CREATE INDEX IX_Orders_OrderDate ON Orders (OrderDate) INCLUDE (Amount);
GO
SELECT SUM(Amount) AS Total FROM Orders
WHERE  DATEADD(day, 7, OrderDate) >= '2026-11-26';
```

```text
Logical reads: 2,851
```

```sql
SELECT SUM(Amount) AS Total FROM Orders
WHERE  OrderDate >= DATEADD(day, -7, '2026-11-26');
```

```text
Logical reads: 34
```

Both return the same total. The second function is calculated only once, because it doesn't contain a column.

#### <a id="answer-5-2"></a>5.2 Search by the last digits

An index is sorted from the first letter on, so `LIKE '%4711'` can't seek. We store what we search for in a column of its own. A **computed column** is calculated from other columns, and it can have an index:

```sql
ALTER TABLE Orders ADD LastDigits AS RIGHT(OrderNumber, 4);
CREATE INDEX IX_Orders_LastDigits ON Orders (LastDigits);
GO
SELECT OrderId, OrderNumber FROM Orders WHERE LastDigits = '4711';
```

```text
Logical reads: 318
```

It returns 100 orders, and most of the reads are their lookups. This works for exactly four digits. For any number of digits, store `REVERSE(OrderNumber)`, and search for the reversed digits with `LIKE '1174%'`. For words inside long strings, SQL Server has a different tool, the full-text index.

#### <a id="answer-6-1"></a>6.1 The .NET application sends nvarchar

Send the parameter as `varchar`, the type of the column. In .NET, a string becomes an `nvarchar` parameter if you don't set the type, for example with `AddWithValue`. SQL Server then converts the column in every row. This is what the application sends now:

```sql
CREATE UNIQUE INDEX UX_Orders_OrderNumber ON Orders (OrderNumber);
GO
EXEC sys.sp_executesql N'SELECT OrderId FROM Orders WHERE OrderNumber = @No',
                       N'@No nvarchar(20)', @No = N'SO-0500000';
```

```text
Logical reads: 2,979
```

```sql
EXEC sys.sp_executesql N'SELECT OrderId FROM Orders WHERE OrderNumber = @No',
                       N'@No varchar(20)', @No = 'SO-0500000';
```

```text
Logical reads: 3
```

This is how you set the type in the code:

```csharp
command.Parameters.Add("@No", SqlDbType.VarChar, 20).Value = orderNumber;

// EF Core, in OnModelCreating
modelBuilder.Entity<Order>().Property(o => o.OrderNumber)
            .HasMaxLength(20).IsUnicode(false);
```

#### <a id="answer-6-2"></a>6.2 An int column and a value in quotes

No, it is just as fast. The types are different, so SQL Server converts one side. But a string is converted to a number, and not the other way round. So here, it converts the **value**, and only once:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId);
GO
SELECT OrderId, Amount FROM Orders WHERE CustomerId = '4711';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -    18
  Index Seek  IX_Orders_CustomerId                   18    18
  Key Lookup  PK_Orders                              18    18

Logical reads: 57
```

The same rule is bad for a `varchar` column that is compared with a number. Then the column is converted, and our order numbers can't even become numbers:

```sql
SELECT OrderId, Amount FROM Orders WHERE OrderNumber = 500000;
```

```text
Msg 245, Level 16, State 1
Conversion failed when converting the varchar value 'SO-0000001' to data type int.

OrderId  Amount
-------  ------
(no rows)
```

#### <a id="answer-7-1"></a>7.1 The filtered index and the parameter

The saved plan must be right for every value of `@Status`. For `Shipped`, the filtered index would return nothing, so SQL Server can't use it:

```sql
CREATE INDEX IX_Orders_Open ON Orders (OrderDate)
INCLUDE (CustomerId, Status)
WHERE Status = 'Open';
GO
DECLARE @Status varchar(10) = 'Open';
SELECT OrderId, CustomerId, OrderDate FROM Orders WHERE Status = @Status;
```

```text
Plan                                          Rows read   Rows
--------------------------------------------  ---------  -----
Clustered Index Scan  PK_Orders               1,000,000  2,000

Logical reads: 15,178
```

```sql
DECLARE @Status varchar(10) = 'Open';
SELECT OrderId, CustomerId, OrderDate FROM Orders WHERE Status = @Status
OPTION (RECOMPILE);
```

```text
Plan                                          Rows read   Rows
--------------------------------------------  ---------  -----
Index Scan  IX_Orders_Open                        2,000  2,000

Logical reads: 10
```

With `OPTION (RECOMPILE)`, SQL Server makes a plan for this one value, and can use the index. If the page always shows the open orders, write `Status = 'Open'` directly into the query. This is simpler, and needs no recompile.

#### <a id="answer-7-2"></a>7.2 Open orders above 480

Only the open orders matter, so we filter by the status. Inside the index, we sort by the amount, because we search a range of it:

```sql
CREATE INDEX IX_Orders_OpenAmount ON Orders (Amount)
INCLUDE (Status)
WHERE Status = 'Open';
GO
SELECT OrderId, Amount FROM Orders WHERE Status = 'Open' AND Amount > 480;
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Index Seek  IX_Orders_OpenAmount                     78    78

Logical reads: 2
```

We could also put the 480 into the filter. But then the index helps only this one question, and not "above 400".

#### <a id="answer-8-1"></a>8.1 The plan of a query that runs for an hour

- **The estimated plan** (Ctrl+L) needs no run at all, and often shows the problem already.
- **Query Store** has the plans of earlier runs, with their real times and reads.
- **While it is running,** open the Activity Monitor in Management Studio, right-click the query, and show its live execution plan. It shows how many rows each step has processed so far.

Don't start it a second time in production only to get the actual plan.

#### <a id="answer-8-2"></a>8.2 Hash Match or Nested Loops?

Because of the expected number of rows. For the orders of the last 40 minutes, SQL Server expected about 40 rows. One seek into `Customers` for each of them is cheap. For all orders since 1 November, it expected 36,642 rows. Each seek reads two pages, so this would be more than 70,000, and all customers together are only 239 pages. So it read them once and built a hash table.

If SQL Server expects a wrong number of rows, it can choose the wrong join. This is one of the most common reasons why a query is suddenly slow.

#### <a id="answer-8-3"></a>8.3 Get rid of the Sort

Use an index whose entries are already in the right order. The key contains first the columns with `=`, and then the columns of the `ORDER BY`:

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId)
INCLUDE (OrderDate, Amount);
GO
SELECT   OrderId, OrderDate, Amount
FROM     Orders
WHERE    CustomerId = 1
ORDER BY OrderDate DESC;
```

```text
Plan                                          Rows read     Rows
--------------------------------------------  ---------  -------
Sort                                                  -  125,000
  Index Seek  IX_Orders_CustomerId              125,000  125,000

Logical reads: 422
```

```sql
CREATE INDEX IX_Orders_CustomerId ON Orders (CustomerId, OrderDate)
INCLUDE (Amount)
WITH (DROP_EXISTING = ON);
GO
SELECT   OrderId, OrderDate, Amount
FROM     Orders
WHERE    CustomerId = 1
ORDER BY OrderDate DESC;
```

```text
Plan                                          Rows read     Rows
--------------------------------------------  ---------  -------
Index Seek  IX_Orders_CustomerId                125,000  125,000

Logical reads: 423
```

The reads are nearly the same, but SQL Server no longer needs memory and processor time for sorting 125,000 rows. Also ask if the sort is needed at all. Sometimes the application sorts the rows again.

#### <a id="answer-9-1"></a>9.1 A fixed value is fast, and a variable is slow

SQL Server makes the plan for the whole batch before it runs. At this time, the variable has no value yet. So SQL Server uses the average number of orders for each customer:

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

A million orders divided by about 50,000 customers is 20, and customer 1 has 125,000. With `OPTION (RECOMPILE)`, SQL Server knows the value and chooses the scan:

```sql
DECLARE @CustomerId int = 1;
SELECT OrderId, Amount FROM Orders WHERE CustomerId = @CustomerId
OPTION (RECOMPILE);
```

```text
Plan                                          Estimated   Actual
--------------------------------------------  ---------  -------
Clustered Index Scan  PK_Orders                 125,000  125,000

Logical reads: 15,178
```

A parameter of a procedure is different. SQL Server knows its value at the first call, as chapter 10 shows.

#### <a id="answer-9-2"></a>9.2 When were the statistics updated?

`sys.dm_db_stats_properties` shows the date, the number of rows at that time, and the number of changes since then:

```sql
CREATE INDEX IX_Orders_Status ON Orders (Status);
UPDATE Orders SET Status = 'Returned' WHERE OrderId <= 20000;

SELECT s.name, p.last_updated, p.rows, p.modification_counter
FROM   sys.stats AS s
CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) AS p
WHERE  s.object_id = OBJECT_ID('Orders') AND s.name LIKE 'IX%';
```

```text
name              last_updated            rows  modification_counter
----------------  -------------------  -------  --------------------
IX_Orders_Status  2026-12-27 11:56:01  1000000                 20000
```

The last column is as interesting as the date: 20,000 changes that the statistics don't know about.

#### <a id="answer-10-1"></a>10.1 A search page with optional filters

Use one query with `OPTION (RECOMPILE)`, or build the query text only with the filters that are used. To see why, look at the simple form, with one query for all combinations. Before SQL Server 2025, one saved plan had to fit all of them. We switch the new feature off to see it:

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
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -    18
  Index Scan  IX_Orders_CustomerId            1,000,000    18
  Key Lookup  PK_Orders                              18    18

Logical reads: 1,791
```

```sql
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

The first search reads the whole index on the customer, because a saved plan must also work when `@CustomerId` is `NULL`. The second search is much worse. It uses the same plan, does a lookup for each of the million orders, and returns one. The simplest fix is `OPTION (RECOMPILE)`. SQL Server then makes a plan for each search, and leaves out the filters that are `NULL`:

```sql
CREATE OR ALTER PROCEDURE dbo.SearchOrders
    @CustomerId int = NULL, @OrderDate datetime2 = NULL
AS
SELECT OrderId, OrderDate, Amount
FROM   Orders
WHERE  (@CustomerId IS NULL OR CustomerId = @CustomerId)
AND    (@OrderDate  IS NULL OR OrderDate  = @OrderDate)
OPTION (RECOMPILE);
GO
EXEC dbo.SearchOrders @OrderDate = '2026-11-20 10:00';
```

```text
Plan                                          Rows read  Rows
--------------------------------------------  ---------  ----
Nested Loops                                          -     1
  Index Seek  IX_Orders_OrderDate                     1     1
  Key Lookup  PK_Orders                               1     1

Logical reads: 6
```

A new plan for each search costs some processor time. For a page that is called hundreds of times a second, build the query text only with the filters that are used, and run it with `sp_executesql` and parameters. Then each combination has its own saved plan. SQL Server 2025 with compatibility level 170 can by itself keep separate plans for `NULL` and for a value. It helps in many cases, but test your query.

#### <a id="answer-10-2"></a>10.2 Slow in the application, fast in Management Studio

They probably use two different plans. Management Studio sets the option `ARITHABORT` to `ON`, and .NET doesn't. Plans are saved separately for different settings, so your test gets a new plan for your value, and the application goes on using the old one. So it is parameter sniffing. To see the slow plan, get it from Query Store, or run `SET ARITHABORT OFF` before your test.

Also check that you test with the same parameter types and values, and that the application isn't just waiting for a lock.

#### <a id="answer-11-1"></a>11.1 The suggested index

Not directly. First check four things:

- **Is there already a similar index?** If one on `(CustomerId)` exists, extend it with `INCLUDE`.
- **How important is the query?** A report that runs once a month doesn't need its own index.
- **How many writes does the table have?** Each included column is one more reason to update the index.
- **Is the order of the key columns right?** The suggestion lists the columns, but it doesn't choose their order.

Then create it, measure the query again, and look at the use of the index after some weeks.

#### <a id="answer-11-2"></a>11.2 A table with 15 indexes

1. Read `sys.dm_db_index_usage_stats` after a long time without a restart, so that monthly reports are included. If reports run on a readable copy of the database, look there, too, because each server counts only its own reads. An index with many updates and no reads is a candidate.
2. Look for duplicates, where one index begins with the same columns as another one, and combine them.
3. Keep the indexes that enforce a rule: the primary key and unique ones.
4. Save the script of an index before you remove it. Drop one or two at a time, and watch the slow queries for some days.

`ALTER INDEX ... DISABLE` is a careful first step: the definition stays, and a `REBUILD` brings the index back.

#### <a id="answer-12-1"></a>12.1 Fast after the rebuild, slow on Thursday

Probably not. The rebuild also updates the statistics with all rows, and removes the old plans. By Thursday, many new orders have arrived, and the statistics don't know about them, or a bad plan was saved. Test it: on Thursday, run only `UPDATE STATISTICS ... WITH FULLSCAN`. If the query is fast again, you need no rebuild, but a daily update of the statistics.

#### <a id="answer-12-2"></a>12.2 A fill factor of 80

For an index with many new entries in the middle, and only if page splits are a measured problem. An example is an index on a random GUID. For `PK_Orders`, it would be wrong: the new orders are always added at the end, so the free space would never be used, and each scan would read a quarter more pages.

#### <a id="answer-13-1"></a>13.1 The revenue of each day

An **indexed view** stores the result. It must be created with `SCHEMABINDING`, which forbids changes to the table that would break the view. With `GROUP BY`, it also needs a `COUNT_BIG(*)`. The unique clustered index stores the rows:

```sql
CREATE OR ALTER VIEW dbo.SalesByDay WITH SCHEMABINDING
AS
SELECT CONVERT(date, OrderDate) AS SalesDay,
       SUM(Amount) AS Revenue, COUNT_BIG(*) AS Orders
FROM   dbo.Orders
GROUP BY CONVERT(date, OrderDate);
GO
CREATE UNIQUE CLUSTERED INDEX CIX_SalesByDay ON dbo.SalesByDay (SalesDay);
GO
SELECT SalesDay, Revenue, Orders
FROM   dbo.SalesByDay WITH (NOEXPAND)
WHERE  SalesDay >= '2026-11-24';
```

```text
SalesDay      Revenue  Orders
----------  ---------  ------
2026-11-24  366890.00    1440
2026-11-25  366380.00    1440
2026-11-26  163290.00     641
```

```text
Logical reads: 2
```

`NOEXPAND` tells SQL Server to read the stored rows. In editions below Enterprise, it is needed for this. The price: every new order must also update the row of its day. If many orders arrive at the same moment, they wait for each other at this one row. If the numbers may be an hour old, a small table that a job fills is often the better choice.

#### <a id="answer-13-2"></a>13.2 "Let's partition the table"

I ask first which problem we want to solve:

- **Slow queries for a few rows?** Then an index is the answer. A seek for one row needs only three to five pages, even in a very large table.
- **Slow reports over many rows?** Then a columnstore index.
- **Deleting old data takes hours and blocks others?** This is the case for partitioning. `TRUNCATE TABLE` or `SWITCH` removes the part of a whole old month in a moment.

Partitioning can even make a query slower. If the condition doesn't contain the partition column, SQL Server must search in every part.

#### <a id="answer-14-1"></a>14.1 Fast yesterday, slow today

If the code is the same, something else has changed. I check in this order:

1. **The plan.** Query Store shows if the query has a new plan since yesterday. If the old one was better, I force it as first aid.
2. **The parameters.** Perhaps a customer with very many orders was the first after the plan was removed.
3. **The data and the statistics.** A large import, or a new value that the statistics don't know about.
4. **Waiting.** Perhaps the query does the same work, but waits for a lock of a new job.
5. **The environment.** A deployment, a dropped index, or a changed setting.

Then I look for the cause, because a forced plan isn't a repair.

#### <a id="answer-14-2"></a>14.2 Everything is slow

If all users are affected, I don't start with a single query. I look at what the server is doing at this moment. `sys.dm_exec_requests` shows all running queries, their wait types and, in `blocking_session_id`, who blocks them:

```sql
SELECT r.session_id, r.status, r.wait_type, r.blocking_session_id,
       r.cpu_time, r.logical_reads
FROM   sys.dm_exec_requests AS r
JOIN   sys.dm_exec_sessions AS s ON s.session_id = r.session_id
WHERE  s.is_user_process = 1;
```

- **Many sessions wait for the same one:** a long transaction blocks them. Find out what it does, and end it only after asking its owner. If the session isn't in this list, it does nothing at the moment, but its transaction is still open. `sys.dm_exec_sessions` shows its program and `open_transaction_count`.
- **The processor is at 100 percent:** look for the query that uses most of it. Often it is one new plan.
- **Many wait for the disk:** probably large scans, or a backup or a maintenance job at the wrong time.
- **Nothing is running:** then the problem is in front of the database, for example in the application or in the network.

#### <a id="answer-14-3"></a>14.3 An update of one row needs 30 seconds

The plan is good, so the query is probably waiting. The usual reason is a lock: another transaction has changed the same row, and hasn't finished yet. The wait type begins with `LCK_M_`. An index for this query doesn't help. But if the blocking statement scans the table, an index for that one makes it shorter, and it locks fewer rows. Find the blocking session, and make its transaction shorter. For example, the application shouldn't call a web service between `BEGIN TRANSACTION` and `COMMIT`.

A slow trigger on the table is another possible reason. Its statements appear in the actual plan.

## 16. More questions, in short

#### Indexes

- **What is the difference between a key and an index?** A key is a rule about the data, such as "this value is unique". An index is a structure for finding rows quickly. SQL Server uses a unique index to enforce a primary key or a `UNIQUE` constraint, so you get both together.
- **Do two indexes with one column each replace a composite index?** Usually not. SQL Server can combine them, but it usually uses one, and checks the other condition in the table.
- **Can a condition with `OR` use an index?** If it has two columns, each of them needs an index. If one is missing, SQL Server scans the table, because the rows of this condition can be anywhere.
- **Unique constraint or unique index?** For queries, they are the same. The constraint says clearly that this is a rule. The index can do more: it can have included columns and a filter.
- **What does "selectivity" mean?** The part of the rows that a condition returns. `OrderNumber` is very selective: one row for each value. `Status` isn't, because `Shipped` returns nearly everything. An index for finding rows is most useful for selective conditions.
- **What is a forwarded record?** In a heap, a row that has grown and no longer fits moves to another page, and leaves a pointer behind. Each read through this pointer costs one more page. `ALTER TABLE ... REBUILD` cleans it up.
- **How do you delete or change a million rows?** In parts, for example with `DELETE TOP (5000)` in a loop until no row is left. Each part is a short transaction, so others don't wait long, and the log file can stay small. If the database uses the full recovery model, which keeps all changes in the log, this also needs backups of the log between the parts. The condition needs an index, or each part scans the table again.
- **Can a table variable have an index?** Yes, if you write it in the declaration, for example `DECLARE @t table (Id int PRIMARY KEY, City varchar(50), INDEX IX_City (City))`.
- **What is an IAM page?** The Index Allocation Map lists which parts of the file belong to a table or index. For a heap, it is the only way to find all pages, because they aren't linked with each other.
- **Which other kinds of indexes are there?** Full-text, XML and spatial indexes for special data, and hash indexes for tables in memory. SQL Server 2025 adds vector indexes for AI searches, as a preview.
- **Does SQL Server have bitmap indexes?** No, they belong to Oracle. For columns with few different values in reports, SQL Server has columnstore indexes.
- **What does it mean to disable an index?** The definition of a nonclustered index stays, its data is removed, and `REBUILD` brings it back. Never disable the clustered index by mistake: the rows stay, but nobody can read the table until you rebuild it.
- **Many inserts at the same moment wait for each other at the last page. What helps?** The option `OPTIMIZE_FOR_SEQUENTIAL_KEY` for the index, since SQL Server 2019. Check first that this is really the reason: the sessions wait with `PAGELATCH_EX`.

#### Plans and the optimizer

- **What happens to a query before it runs?** SQL Server checks the text, finds the tables and columns, and looks for a saved plan. If there is none, the optimizer compares several plans and takes one with a low estimated cost. Then the plan is run.
- **Is the chosen plan always the best one?** No. The optimizer stops when it has a good enough plan, and it works with estimates.
- **Why does one query take a lot of space in the plan cache?** If the application puts the values into the text of the query, each value makes a new text and a new plan. Use parameters. If you can't change the application, the server setting `optimize for ad hoc workloads` saves the full plan only at the second run.
- **What is parallelism?** SQL Server divides a large query among several processors. The wait type `CXPACKET` belongs to it and isn't an error. If small queries run in parallel all the time, raise the setting `cost threshold for parallelism`. `MAXDOP` limits the number of processors for one query.
- **Temporary table or table variable for many rows?** A temporary table, because it has statistics. For a table variable, SQL Server assumed one row before version 2019. From version 2019 on, with compatibility level 150 or higher, it knows the real number of rows at the first run, but still not how the values are distributed.
- **What is batch mode on rowstore?** In SQL Server 2019 and later, with compatibility level 150 or higher, large reports can use batch mode without a columnstore index. This needs the Enterprise or Enterprise Developer edition.

#### Hints and settings

- **What is wrong with forcing an index with a hint?** It stays, even if a better index comes later. If somebody drops the index, the query fails.
- **How do you fix a plan if you can't change the query?** With Query Store: force a good plan, or add a hint for the query with `sys.sp_query_store_set_hints`, since SQL Server 2022.
- **What is automatic tuning?** With `FORCE_LAST_GOOD_PLAN`, SQL Server notices that a new plan is worse, and goes back to the old one. This needs the Enterprise or Enterprise Developer edition.

#### Design

- **Normalize or denormalize?** Start normalized: each fact is stored once. If a report is too slow, first try indexes. A stored total or an indexed view is the next step, and then you must keep it correct.
- **Does a `varchar(8000)` cost anything if the values are short?** The stored size is the same. But for sorting, SQL Server reserves memory for half of the possible length, so the query may get far too much. And a value with more than 1,700 bytes doesn't fit into the key of an index.
- **What makes a page of the application fast besides indexes?** Fewer and smaller queries: only the needed columns, paging, one query instead of one for each row, and a cache for values that change rarely.

#### What is new

- **SQL Server 2022:** several plans for one query with uneven values, Query Store on by default for new databases, and Query Store hints.
- **SQL Server 2025:** the same idea for optional parameters, and Query Store on readable copies of the database. With optimized locking, a large update holds far fewer locks. The hint `ABORT_QUERY_EXECUTION` blocks a query that must not run anymore.

#### Questions about your way of working

- **Tell me about a slow query that you fixed.** Prepare one real story with numbers: what the users noticed, how you found the query, what the plan showed, what you changed, why you chose this fix and not another one, and the reads before and after. Also say what you did so that it doesn't happen again.
- **A developer wants to add an index in production. What do you ask?** Which query is it for, and how often does it run? Is there a similar index already? How many writes does the table have? How long will the creation block others, and how do we go back? A table that is always in use needs `ONLINE = ON`, or a quiet time.
- **How do you stop slow queries before they reach production?** Test with a realistic amount of data, look at the plan and the reads in the code review, and compare Query Store before and after each release.

## 17. Everything to remember

These are the bullets of all chapters, for the evening before the interview. If one of them surprises you, go back to its chapter.

#### How an index works

- An index is a sorted structure, stored as a balanced tree of 8 KB pages. The usual kind is a copy of some columns.
- A seek goes through the levels of the tree directly to the matching entries. A scan usually reads the whole index or table.
- An index makes many reads faster, needs space, and makes changes slower.
- A primary key and a `UNIQUE` constraint create an index. A foreign key doesn't.

#### Clustered and nonclustered indexes

- The clustered index is the table: its leaf pages contain the complete rows. There can be only one.
- A nonclustered index contains its columns and the clustered key. If the query needs more columns, a key lookup gets each row from the clustered index.
- A good clustered key is narrow, unique and always growing, and it never changes. A random GUID is a bad one, mainly because of page splits.
- The primary key is clustered by default, but it doesn't have to be.
- A table without a clustered index is a heap.

#### Covering indexes

- A key lookup is done once for each row. For many rows, SQL Server prefers to scan the table.
- A covering index contains all columns that a query needs, so there are no lookups.
- Key columns are for searching and sorting. `INCLUDE` is for columns that are only shown.
- The clustered key is in every nonclustered index already.
- Cover the important queries, and not all of them.

#### Composite indexes

- A composite index has several key columns. It is sorted by the first one, then by the second.
- Without a condition on the first column, there is no seek.
- First the columns with `=`, then the column with a range or the column for the sort.
- If the index has the order that the query asks for, no Sort is needed.
- A seek can still read far too many rows. Compare the rows read with the rows returned.

#### When SQL Server can't use an index

- A condition is sargable if SQL Server can use it for a seek. A function or a calculation on the column prevents this.
- Leave the column alone, and move the calculation to the other side.
- For a month or a year, write a range with `>=` and `<`.
- `LIKE 'abc%'` can seek, and `LIKE '%abc'` can't.
- Other reasons for an unused index: no condition on its first column, too many lookups, different types, a wrong estimate of the number of rows, or a small table.

#### Implicit conversion

- If two sides of a comparison have different types, SQL Server converts one of them. This is an implicit conversion.
- If it converts the column, it often has to scan the index.
- A `varchar` column compared with an `nvarchar` value is the usual case. In .NET, set the type of the parameter.
- Use the same type for the column, the parameter and the columns of a join.

#### Filtered indexes

- A filtered index contains only the rows of its `WHERE`. It is small, and cheap to keep up to date.
- It fits when queries always ask for the same small part of a table.
- If a query compares the filter column with a parameter, such as `Status = @Status`, SQL Server usually can't use the filtered index.
- A unique filtered index is a rule for a part of the rows, such as "only one open basket for each customer".

#### Execution plans

- A plan shows the operators by which SQL Server gets the rows. In Management Studio, read it from right to left.
- The estimated plan is made without running the query. The actual plan also has the real numbers of rows.
- Nested Loops is good for few rows with an index, Hash Match for many unsorted rows, and Merge Join for two sorted inputs.
- Look for many rows read but few returned, wrong estimates, many lookups, large sorts, and warnings.

#### Statistics

- The optimizer estimates the number of rows from statistics, and chooses the plan by this estimate.
- A histogram has up to 200 steps, and describes the first column of the index.
- If the estimated and the actual rows are far apart, check the statistics first.
- The automatic update needs many changes, about 32,000 for a table with a million rows. After a large import, update the statistics yourself.

#### Parameter sniffing

- SQL Server makes the plan for the values of the first call, saves it, and reuses it for other values. This is parameter sniffing.
- It is a problem only if the values are very uneven, so that one plan isn't good for all of them. The sign: the same query is sometimes fast and sometimes slow.
- Fixes: a covering index, `OPTION (RECOMPILE)` for rare queries, or `OPTIMIZE FOR` a typical value.
- SQL Server 2022 and later can keep several plans for one query with an `=` condition.

#### What indexes cost

- Every insert and delete must update all indexes, except filtered ones that don't contain the row. An update changes only the indexes with a changed column.
- Create an index for an important query: first the columns with `=`, then the range or the sort, and the rest in `INCLUDE`.
- `sys.dm_db_index_usage_stats` shows which indexes were read since the last restart.
- A missing index suggestion looks at only one query. First try to extend an existing index.

#### Fragmentation and maintenance

- New entries in the middle of a full index cause page splits. Its pages are then partly empty and out of order.
- `REORGANIZE` tidies up the pages while others work, and doesn't update statistics. `REBUILD` builds the index again and updates them.
- Don't rebuild everything out of habit. Update the statistics first, and measure.
- A fill factor below 100 percent means fewer page splits, but scans read more pages.

#### Reports on millions of rows

- A columnstore index stores and compresses each column separately, for totals over many rows.
- A rowstore index is made for finding and changing a few rows.
- An indexed view stores a finished result, and every change must update it.
- Partitioning is mainly for maintenance, such as removing old data quickly.

#### Tuning a slow query, step by step

- Ask what changed and who is affected, find the query, check if it is running or waiting, read the actual plan, change one thing, and compare.
- Query Store shows which queries cost the most in total, and keeps their old plans.
- If the processor time is much shorter than the total time, the query is waiting, and an index may not help.
- Test the result, the writes, and values with few and with many rows.

## Sources

### Where the questions come from

We read 44 pages, and 398 of their questions are about the topics of this book. These groups appeared on the most pages:

| Group | Pages | Chapter |
| --- | --- | --- |
| What an index is and how it works | 26 | 1 |
| Diagnosing and tuning a slow query | 25 | 14 |
| Clustered and nonclustered indexes, heaps | 25 | 2 |
| Execution plans and their operators | 20 | 8 |
| Statistics and row estimates | 15 | 9 |
| Fragmentation, rebuild, fill factor, page splits | 13 | 12 |
| Parameter sniffing | 13 | 10 |
| Cost of indexes, unused and missing indexes | 11 | 11 |
| Covering indexes and INCLUDE | 10 | 3 |
| Why an index is not used, sargable conditions | 9 | 5 and 6 |
| Column order and composite indexes | 8 | 4 |
| Hints and NOLOCK | 8 | 14 |
| Query Store, DMVs and wait statistics | 7 | 14 |
| Indexing large tables, online builds | 6 | 11 |
| Partitioned tables | 5 | 13 |
| Filtered indexes | 4 | 7 |

The pages: [Adaface](https://www.adaface.com/blog/sql-server-interview-questions/), [AlgoMaster](https://algomaster.io/learn/sql-interview/exists-not-exists-in), [Brent Ozar](https://www.brentozar.com/archive/2015/03/five-interview-questions-to-ask-sql-server-developers/), [Built In](https://builtin.com/data-science/sql-interview-questions), [CodeWithHarry](https://www.codewithharry.com/tutorial/sql-interview-questions), [DataCamp](https://www.datacamp.com/blog/sql-server-interview-questions), [DEV, SQL Server 2025](https://dev.to/gowthampotureddi/sql-server-2025-interview-questions-whats-new-in-t-sql-performance-ai-features-3e87), [Edureka](https://www.edureka.co/blog/interview-questions/sql-server-interview-questions/), [GeeksforGeeks, SQL](https://www.geeksforgeeks.org/sql/sql-interview-questions/), [GeeksforGeeks, SQL Server](https://www.geeksforgeeks.org/sql/sql-server-interview-questions/), [Intellipaat](https://intellipaat.com/blog/interview-question/sql-server-interview-questions/), [InterviewBit](https://www.interviewbit.com/sql-server-interview-questions/), [jopr.org, .NET developers](https://jopr.org/blog/detail/part-7-sql-database-dotnet-interview-questions), [LearnSQL, SQL Server](https://learnsql.com/blog/sql-server-interview-questions/), [MSSQLTips, developers](https://www.mssqltips.com/sqlservertip/11486/sql-developer-interview-questions/), [PassDotNet](https://passdotnet.netlify.app/sql-interview-questions-for-dotnet-developers), [Red Gate](https://www.red-gate.com/simple-talk/opinion/career/sql-server-interview-questions-for-experienced-developers/), [roadmap.sh](https://roadmap.sh/questions/sql-queries), [Software Testing Help](https://www.softwaretestinghelp.com/sql-server-interview-question-for-testers/), [Toptal](https://www.toptal.com/sql/interview-questions), [WeCreateProblems](https://www.wecreateproblems.com/interview-questions/t-sql-interview-questions), [Data and AI Knowledge, indexes](https://dataandaiknowledge.blogspot.com/2015/08/sql-server-indexes-ques-ans.html), [Climb the Ladder, query performance](https://climbtheladder.com/sql-query-performance-tuning-interview-questions/), [Climb the Ladder, SQL Server performance](https://climbtheladder.com/sql-server-performance-tuning-interview-questions/), [Climb the Ladder, SQL tuning](https://climbtheladder.com/sql-tuning-interview-questions/), [Coddy, advanced](https://coddy.tech/interview-questions/sql/advanced), [CodeSignal](https://codesignal.com/learn/courses/ai-interviews-network-and-data-management/lessons/key-considerations-for-database-indexing), [Dataford](https://dataford.io/questions/explain-the-impact-on-performance-when-adding-multiple-indexes-to-a-database-table), [DbVisualizer](https://www.dbvis.com/thetable/top-sql-performance-tuning-interview-questions-and-answers/), [DEV, performance killers](https://dev.to/mashrulhaque/why-was-your-query-fast-yesterday-10-sql-server-performance-killers-4n0f), [InterviewPal](https://www.interviewpal.com/question/optimize-slow-sql), [MSSQLTips, performance tuning](https://www.mssqltips.com/sqlservertip/1429/sql-server-dba-performance-tuning-interview-questions/), [Red Gate, 14 indexing questions](https://www.red-gate.com/simple-talk/sql/performance/14-sql-server-indexing-questions-you-were-too-shy-to-ask/), [Red Gate, statistics](https://www.red-gate.com/simple-talk/?p=1583), [SolarWinds](https://www.solarwinds.com/blog/how-to-prepare-for-a-sql-server-dba-interview-and-questions), [SQLShack, 10 questions on indexes](https://www.sqlshack.com/top-10-questions-answers-sql-server-indexes/), [SQLShack, 25 questions on indexes](https://www.sqlshack.com/top-25-interview-questions-and-answers-about-sql-server-indexes/), [SQLShack, execution plans](https://www.sqlshack.com/sql-server-execution-plans-interview-questions/), [SQLServerCentral, covering index](https://www.sqlservercentral.com/editorials/interviews-covering-index), [SQLServerCentral, questions](https://www.sqlservercentral.com/blogs/interview-questions), [.NET and SQL Learning, common questions](https://taylorbobaylor.github.io/dotnet-sql-learning/interview-prep/common-questions), [techinterview.org, indexing](https://www.techinterview.org/post/3233463536/database-indexing-query-optimization/), [techinterview.org, query plans](https://www.techinterview.org/post/3233476166/reading-query-plans-slow-sql/), [WeCreateProblems, MS SQL](https://www.wecreateproblems.com/interview-questions/ms-sql-interview-questions).

Most of these pages are lists for all levels, and some of them were written for administrators. Pages that needed a login or refused the request are not included. The counts show what is asked often on such pages, and they don't promise what you will be asked. The answers were written for this book and not copied.

### Technical facts

- [Index architecture and design guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-index-design-guide)
- [CREATE INDEX, with all limits](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-index-transact-sql)
- [Included columns](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-indexes-with-included-columns)
- [Filtered indexes](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-filtered-indexes)
- [Indexed views](https://learn.microsoft.com/en-us/sql/relational-databases/views/create-indexed-views)
- [Indexes on computed columns](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/indexes-on-computed-columns)
- [Heaps](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/heaps-tables-without-clustered-indexes)
- [Disabling an index](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/disable-indexes-and-constraints)
- [Primary and foreign keys](https://learn.microsoft.com/en-us/sql/relational-databases/tables/primary-and-foreign-key-constraints)
- [Missing index suggestions](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/tune-nonclustered-missing-index-suggestions)
- [How often an index is used](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-db-index-usage-stats-transact-sql)
- [How queries are processed, and the plan cache](https://learn.microsoft.com/en-us/sql/relational-databases/query-processing-architecture-guide)
- [Showing the actual execution plan](https://learn.microsoft.com/en-us/sql/relational-databases/performance/display-an-actual-execution-plan)
- [SET STATISTICS IO](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-statistics-io-transact-sql)
- [How joins are executed](https://learn.microsoft.com/en-us/sql/relational-databases/performance/joins)
- [Statistics](https://learn.microsoft.com/en-us/sql/relational-databases/statistics/statistics)
- [Several plans for one query](https://learn.microsoft.com/en-us/sql/relational-databases/performance/parameter-sensitive-plan-optimization)
- [Several plans for optional parameters](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optional-parameter-optimization)
- [Query Store](https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store)
- [Query Store hints](https://learn.microsoft.com/en-us/sql/relational-databases/performance/query-store-hints)
- [Automatic tuning](https://learn.microsoft.com/en-us/sql/relational-databases/automatic-tuning/automatic-tuning)
- [Intelligent query processing](https://learn.microsoft.com/en-us/sql/relational-databases/performance/intelligent-query-processing)
- [Wait types](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-os-wait-stats-transact-sql)
- [Slow queries: running or waiting](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/troubleshoot-slow-running-queries)
- [Index maintenance](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/reorganize-and-rebuild-indexes)
- [Fill factor](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/specify-fill-factor-for-an-index)
- [Online index operations](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/perform-index-operations-online)
- [Columnstore indexes](https://learn.microsoft.com/en-us/sql/relational-databases/indexes/columnstore-indexes-overview)
- [Partitioned tables](https://learn.microsoft.com/en-us/sql/relational-databases/partitions/partitioned-tables-and-indexes)
- [Table hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table)
- [Which data type is converted](https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-type-precedence-transact-sql)
- [Parallelism](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/configure-the-max-degree-of-parallelism-server-configuration-option)
- [Optimize for ad hoc workloads](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/optimize-for-ad-hoc-workloads-server-configuration-option)
- [Editions of SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025)
- [What is new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025)

### How the queries were run

All queries ran on 27 December 2026 with SQL Server 2025 Express LocalDB (version 17.0.4025.3) on Windows, each chapter and each answer on fresh data. A script copied the queries, their results and their plans into the book. It printed the plans as text, and left out steps that only calculate a value. Each chapter had a test database of its own, which appears here under the name `InterviewShopLarge`.

SQL Server 2025 has two developer editions. The Enterprise Developer edition has all features, and before 2025 it was simply called Developer edition.

The script `setup.sql` limits the database to one processor for each query, so that the plans are easy to read and the same everywhere.

Not tested: older versions, SQL Server under the load of many users, online index operations, automatic tuning, optimized locking, partitioning, full-text indexes, waits and blocking, and the code for .NET and EF Core. These parts rest on the documentation above and on common experience.

Left out on purpose: isolation levels, blocking and deadlocks in detail, backups and other administration, and memory-optimized tables. They are subjects of their own.

Claude, an AI assistant, helped research and write this book.
