# SQL Server: Queries and Stored Procedures

*The interview book: short explanations, queries to run, and the questions that are really asked*

Last updated: 26 December 2026

Each chapter explains one topic briefly, shows it with queries that you can run, and ends with a few questions to try. The answers are in chapter 18.

<!-- toc -->

- [Before you start](#before-you-start)
- [1. How SQL Server executes a query](#1-how-sql-server-executes-a-query)
  - [Where you can use an alias](#where-you-can-use-an-alias)
  - [What you must know about the execution order](#what-you-must-know-about-the-execution-order)
- [2. Paging with OFFSET and FETCH](#2-paging-with-offset-and-fetch)
  - [What you must know about paging](#what-you-must-know-about-paging)
- [3. Joins](#3-joins)
  - [LEFT JOIN: all customers](#left-join-all-customers)
  - [Self join: employees and their managers](#self-join-employees-and-their-managers)
  - [CROSS JOIN: every combination](#cross-join-every-combination)
  - [What you must know about joins](#what-you-must-know-about-joins)
- [4. NULL](#4-null)
  - [COUNT(*) or COUNT(City)?](#count-or-countcity)
  - [NOT IN returns nothing](#not-in-returns-nothing)
  - [What you must know about NULL](#what-you-must-know-about-null)
- [5. GROUP BY, ROW_NUMBER, RANK and DENSE_RANK](#5-group-by-row_number-rank-and-dense_rank)
  - [GROUP BY: the newest order of each customer](#group-by-the-newest-order-of-each-customer)
  - [GROUP BY can't show the amount](#group-by-cant-show-the-amount)
  - [ROW_NUMBER: a number for each row](#row_number-a-number-for-each-row)
  - [What you must know about ROW_NUMBER](#what-you-must-know-about-row_number)
  - [The Nth highest salary](#the-nth-highest-salary)
  - [Delete duplicate rows](#delete-duplicate-rows)
  - [The top two of each department](#the-top-two-of-each-department)
  - [RANK and DENSE_RANK: equal salaries](#rank-and-dense_rank-equal-salaries)
  - [What you must know about DENSE_RANK](#what-you-must-know-about-dense_rank)
- [6. Running totals, LAG and LEAD](#6-running-totals-lag-and-lead)
  - [A running total](#a-running-total)
  - [LAG and LEAD: the row before and after](#lag-and-lead-the-row-before-and-after)
  - [What you must know about frames](#what-you-must-know-about-frames)
- [7. Subqueries, EXISTS and APPLY](#7-subqueries-exists-and-apply)
  - [A correlated subquery: their own department](#a-correlated-subquery-their-own-department)
  - [EXISTS: is there a matching row?](#exists-is-there-a-matching-row)
  - [APPLY: a query for each row](#apply-a-query-for-each-row)
  - [What you must know about subqueries](#what-you-must-know-about-subqueries)
- [8. Common table expressions](#8-common-table-expressions)
  - [A recursive CTE: a whole team](#a-recursive-cte-a-whole-team)
  - [What you must know about CTEs](#what-you-must-know-about-ctes)
- [9. UNION, INTERSECT and EXCEPT](#9-union-intersect-and-except)
  - [UNION or UNION ALL?](#union-or-union-all)
  - [What you must know about UNION](#what-you-must-know-about-union)
- [10. CASE and PIVOT](#10-case-and-pivot)
  - [CASE inside SUM](#case-inside-sum)
  - [PIVOT](#pivot)
  - [What you must know about CASE and PIVOT](#what-you-must-know-about-case-and-pivot)
- [11. INSERT, UPDATE, DELETE and MERGE](#11-insert-update-delete-and-merge)
  - [DELETE, TRUNCATE or DROP?](#delete-truncate-or-drop)
  - [MERGE: insert or update](#merge-insert-or-update)
  - [What you must know about changing data](#what-you-must-know-about-changing-data)
- [12. Temp tables and table variables](#12-temp-tables-and-table-variables)
  - [Temp table or table variable?](#temp-table-or-table-variable)
  - [What you must know about temp tables](#what-you-must-know-about-temp-tables)
- [13. Stored procedures](#13-stored-procedures)
  - [Dynamic SQL and SQL injection](#dynamic-sql-and-sql-injection)
  - [What you must know about procedures](#what-you-must-know-about-procedures)
- [14. Functions and views](#14-functions-and-views)
  - [A function that returns a table](#a-function-that-returns-a-table)
  - [Views](#views)
  - [Procedure or function?](#procedure-or-function)
  - [What you must know about functions](#what-you-must-know-about-functions)
- [15. Errors and transactions](#15-errors-and-transactions)
  - [All or nothing: transactions and TRY ... CATCH](#all-or-nothing-transactions-and-try--catch)
  - [What you must know about errors](#what-you-must-know-about-errors)
- [16. Triggers](#16-triggers)
  - [A trigger runs once for each statement](#a-trigger-runs-once-for-each-statement)
  - [What you must know about triggers](#what-you-must-know-about-triggers)
- [17. Cursors and loops](#17-cursors-and-loops)
  - [One statement instead of a loop](#one-statement-instead-of-a-loop)
  - [What you must know about cursors](#what-you-must-know-about-cursors)
- [18. Answers](#18-answers)
- [19. More questions, in short](#19-more-questions-in-short)
- [20. Everything to remember](#20-everything-to-remember)
- [Sources](#sources)
  - [Where the questions come from](#where-the-questions-come-from)
  - [Technical facts](#technical-facts)
  - [How the queries were run](#how-the-queries-were-run)

<!-- /toc -->

## Before you start

We work for a small online shop. The support team, the marketing team and the manager ask us for data, and each request needs a little more than the one before. So every chapter builds on the earlier ones, but you can also read each one alone.

**How much room a topic gets** depends on how often interviewers ask for it. Topics that appear in many question lists have their own chapter. Rare ones get a line or two, or a short answer in chapter 19.

**How to practise:** at the end of a chapter, write the queries yourself first. Then click the question to see the answer. Come back after a few days, and do it again without the book. Trying to remember helps much more than reading twice.

**The data:** `Customers` have `Orders`, and each order has one or more `OrderLines` with `Products`. Dan has no orders, and we don't know Cara's city, so it is `NULL`. `ReferredBy` is the customer who recommended the shop. `Employees` have a `ManagerId`, which is the ID of another employee. `Subscribers` and `Logins` are small lists. A `PRIMARY KEY` is the column, or the columns, that identify a row, so it can't repeat. A `CHECK` is a rule that every row must follow.

Create an empty test database, for example with the free SQL Server Developer or Express edition, and run this script in it. First it creates the tables. **It deletes its own tables if they exist,** so you can run it again in a new connection whenever you want fresh data. Do this before each chapter:

```sql
DROP TABLE IF EXISTS OrderLines, Orders, Products, Customers;
DROP TABLE IF EXISTS Employees, Subscribers, Logins, PriceLog;
DROP PROCEDURE IF EXISTS dbo.GetOrdersByIds;
DROP TYPE IF EXISTS dbo.IdList;

CREATE TABLE Customers (CustomerId int PRIMARY KEY, Name varchar(20) NOT NULL,
                        City varchar(20) NULL, ReferredBy int NULL);
CREATE TABLE Products (ProductId int PRIMARY KEY, Name varchar(20) NOT NULL,
                       Price int NOT NULL, Stock int NOT NULL,
                       CONSTRAINT StockNotNegative CHECK (Stock >= 0));
CREATE TABLE Orders (OrderId int PRIMARY KEY, CustomerId int NOT NULL,
                     OrderDate date NOT NULL, Amount int NOT NULL);
CREATE TABLE OrderLines (OrderId int NOT NULL, ProductId int NOT NULL,
                         Quantity int NOT NULL, PRIMARY KEY (OrderId, ProductId));
CREATE TABLE Employees (EmployeeId int PRIMARY KEY, Name varchar(20) NOT NULL,
                        Department varchar(20) NOT NULL, Salary int NOT NULL,
                        ManagerId int NULL);
CREATE TABLE Subscribers (SubscriberId int PRIMARY KEY, Email varchar(50) NOT NULL);
CREATE TABLE Logins (CustomerId int NOT NULL, LoginDate date NOT NULL);
```

Then it adds the rows:

```sql
INSERT INTO Customers VALUES
    (1, 'Ann', 'Berlin', NULL), (2, 'Bob', 'Paris', 1),
    (3, 'Cara', NULL, 1),       (4, 'Dan', 'Berlin', 2);
INSERT INTO Products VALUES
    (1, 'Keyboard', 40, 10), (2, 'Mouse', 20, 5),
    (3, 'Monitor', 150, 2),  (4, 'Cable', 10, 50);
INSERT INTO Orders VALUES
    (101, 1, '2026-01-05', 120), (102, 2, '2026-01-05', 80),
    (103, 1, '2026-01-06', 40),  (104, 3, '2026-01-08', 190),
    (105, 2, '2026-01-09', 80),  (106, 1, '2026-01-12', 60);
INSERT INTO OrderLines VALUES
    (101, 1, 2), (101, 2, 2), (102, 1, 2), (103, 2, 2), (104, 1, 1),
    (104, 3, 1), (105, 2, 4), (106, 1, 1), (106, 2, 1);
INSERT INTO Employees VALUES
    (1, 'Ivy', 'IT', 9000, NULL),   (2, 'Jon', 'IT', 9000, 1),
    (3, 'Kim', 'IT', 6000, 2),      (4, 'Leo', 'Sales', 5000, 1),
    (5, 'Mia', 'Sales', 4000, 6),   (6, 'Ned', 'Sales', 3000, 4);
INSERT INTO Subscribers VALUES
    (1, 'ann@shop.test'), (2, 'bob@shop.test'), (3, 'ann@shop.test');
INSERT INTO Logins VALUES
    (1, '2026-01-01'), (1, '2026-01-02'), (1, '2026-01-03'), (1, '2026-01-05'),
    (1, '2026-01-06'), (2, '2026-01-02'), (2, '2026-01-04');
```

The word `GO` in some examples ends a **batch**, which is a group of statements that is sent to the server together. A variable doesn't live longer than its batch. If a query has no `ORDER BY`, your rows can come in a different order than in the book.

## 1. How SQL Server executes a query

The manager asks: "Which customers have spent at least 100 since 6 January? Please show the highest total first." This query gives the answer:

```sql
SELECT   c.Name, SUM(o.Amount) AS Total
FROM     Customers AS c
JOIN     Orders    AS o ON o.CustomerId = c.CustomerId
WHERE    o.OrderDate >= '2026-01-06'
GROUP BY c.CustomerId, c.Name
HAVING   SUM(o.Amount) >= 100
ORDER BY Total DESC;
```

```text
Name  Total
----  -----
Cara    190
Ann     100
```

We write `SELECT` first, but SQL Server doesn't start there. It starts with the tables, and `SELECT` comes fifth:

![The seven steps in which SQL Server executes a query, with the rows after each step](images/query-order.svg)

*Each step works with the rows that the step before it left over.*

1. **`FROM` and `JOIN`** get the rows of the tables and put them together.
2. **`WHERE`** filters the rows.
3. **`GROUP BY`** puts the rows with the same values into one group. We group by the ID, too, because two customers can have the same name.
4. **`HAVING`** filters the groups.
5. **`SELECT`** calculates the columns and gives them their names. `SUM` adds up the amounts of each group, `COUNT(*)` counts its rows, and `MAX` returns the highest value. If there is a `DISTINCT`, it removes equal rows now.
6. **`ORDER BY`** sorts the result.
7. **`TOP`**, or `OFFSET` and `FETCH`, keeps only a part of the sorted rows.

### Where you can use an alias

A name that we give to a column, such as `Total`, is called an **alias**. It exists only after step 5. So `ORDER BY` knows it, and `WHERE` doesn't:

```sql
SELECT OrderId, Amount * 1.2 AS WithTax
FROM   Orders
WHERE  WithTax > 100;
```

```text
Msg 207, Level 16, State 1
Invalid column name 'WithTax'.
```

When `WHERE` runs, nobody has calculated `WithTax` yet. So we repeat the calculation:

```sql
SELECT OrderId, Amount * 1.2 AS WithTax
FROM   Orders
WHERE  Amount * 1.2 > 100;
```

```text
OrderId  WithTax
-------  -------
    101    144.0
    104    228.0
```

### What you must know about the execution order

- **An alias from `SELECT` works only in `ORDER BY`,** because `WHERE`, `GROUP BY` and `HAVING` run earlier. Use it there on its own: `ORDER BY Total * 2` fails.
- **`WHERE` filters rows, and `HAVING` filters groups.** `WHERE COUNT(*) > 1` fails, because there are no groups yet. A condition on a normal column belongs in `WHERE`, so that fewer rows have to be grouped.
- **Without `ORDER BY`, the order of the result isn't guaranteed.** It often looks sorted, but it can change after an update or with more data.
- **This is the logical order.** It explains which result you get. Internally, SQL Server may work in another order if the result stays the same, for example to use an index, which is a sorted copy of some columns.

**Remember:**

- The order is `FROM` and `JOIN`, `WHERE`, `GROUP BY`, `HAVING`, `SELECT`, `DISTINCT`, `ORDER BY`, `TOP` or `OFFSET`.
- An alias from `SELECT` can be used in `ORDER BY`, but not in `WHERE`, `GROUP BY` or `HAVING`.
- Only `ORDER BY` guarantees an order.

**Questions to try:**

- [1.1 Which customers have more than one order, how many, and what is the highest amount?](#answer-1-1)
- [1.2 Which customers have at least two orders of 60 or more?](#answer-1-2)
- [1.3 `OrderYear` is an alias for `YEAR(OrderDate)`. Why does `GROUP BY OrderYear` fail?](#answer-1-3)

## 2. Paging with OFFSET and FETCH

The last step of a query keeps only a part of the rows. The support team needs this now, because their screen shows the newest orders, two on each page. For the first page, `TOP` is enough:

```sql
SELECT   TOP (2) OrderId, OrderDate, Amount
FROM     Orders
ORDER BY OrderDate DESC, OrderId DESC;
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    106  2026-01-12      60
    105  2026-01-09      80
```

For the second page, we have to skip these two rows and take the next two. `TOP` can't skip rows, but `OFFSET` and `FETCH` can:

```sql
SELECT   OrderId, OrderDate, Amount
FROM     Orders
ORDER BY OrderDate DESC, OrderId DESC
OFFSET   2 ROWS
FETCH    NEXT 2 ROWS ONLY;
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    104  2026-01-08     190
    103  2026-01-06      40
```

- **`OFFSET 2 ROWS`** skips the first two rows.
- **`FETCH NEXT 2 ROWS ONLY`** returns the two rows after them.

The rule for every page is: skip `(page - 1) * page size` rows. Page 3 with two rows on each page skips 4 rows. Both numbers can also be variables, such as `DECLARE @Page int = 3;`.

### What you must know about paging

- **`OFFSET` needs an `ORDER BY`.** Without a sort, "the next two rows" has no meaning, and SQL Server returns an error.
- **`FETCH` needs an `OFFSET`.** For the first page, write `OFFSET 0 ROWS`. `OFFSET` can be used alone, and then it returns all rows after the skipped ones.
- **`TOP` and `OFFSET` can't be used in the same query.** Use `TOP` for "the first ten", and `OFFSET` with `FETCH` for pages.
- **Sort by something unique.** Two orders can have the same date. If nothing else decides, one of them can appear on two pages, and the other on none. That is why we added `OrderId`.
- **A page after the end returns no rows,** and there is no error.
- **`TOP` without `ORDER BY` returns any rows,** and not the newest or the highest ones.
- **`TOP (1) WITH TIES`** also returns the rows that have the same value as the last one.

**Advantages:** it is easy to write, it works with every sort, and the user can jump to any page.

**Disadvantages:** late pages are slow, because SQL Server reads all skipped rows, too. For a list with many pages, it is better to remember the last row of the page and to ask for the rows after it, as question 2.4 shows. And if somebody adds an order while the user turns the page, a row can appear twice.

**Remember:**

- `OFFSET` skips rows, and `FETCH` returns the next ones. Skip `(page - 1) * page size` rows.
- `OFFSET` needs an `ORDER BY`, and the sort must be unique.
- Late pages are slow, because all skipped rows are read.

**Questions to try:**

- [2.1 Write a query that returns any page, with the page number and the page size as variables.](#answer-2-1)
- [2.2 What is the second highest salary? Use `OFFSET`.](#answer-2-2)
- [2.3 Who earns the highest salary? Show everybody, even if several people share it.](#answer-2-3)
- [2.4 Users say that page 10,000 is very slow. What do you do?](#answer-2-4)

## 3. Joins

In chapter 1, we put the name of the customer next to the order. This is called a **join**: it combines the rows of two tables that belong together. The condition after `ON` says which rows match:

```sql
SELECT   c.Name, o.OrderId, o.Amount
FROM     Customers AS c
JOIN     Orders    AS o ON o.CustomerId = c.CustomerId
ORDER BY c.Name, o.OrderId;
```

```text
Name  OrderId  Amount
----  -------  ------
Ann       101     120
Ann       103      40
Ann       106      60
Bob       102      80
Bob       105      80
Cara      104     190
```

`JOIN` is the short form of `INNER JOIN`. It returns only the rows that have a partner in the other table. Dan has no order, so he isn't in the list.

The joins differ in what they do with the rows that have no partner. Here are two very small tables:

![The rows that INNER, LEFT, RIGHT and FULL JOIN return for the same two tables](images/joins.svg)

*The same two tables with four joins. `Customers` is the left table, because it comes first.*

- **`INNER JOIN`** returns only the pairs.
- **`LEFT JOIN`** returns all rows of the left table. Where no partner exists, the columns of the right table are `NULL`.
- **`RIGHT JOIN`** returns all rows of the right table. It is rare, because most people swap the tables and write `LEFT JOIN`.
- **`FULL JOIN`** returns all rows of both tables, for example to compare two lists.

### LEFT JOIN: all customers

Now the support team wants a list of **all** customers, with their orders if they have any. That is a `LEFT JOIN`:

```sql
SELECT    c.Name, o.OrderId, o.Amount
FROM      Customers AS c
LEFT JOIN Orders    AS o ON o.CustomerId = c.CustomerId
ORDER BY  c.Name, o.OrderId;
```

```text
Name  OrderId  Amount
----  -------  ------
Ann       101     120
Ann       103      40
Ann       106      60
Bob       102      80
Bob       105      80
Cara      104     190
Dan      NULL    NULL
```

Dan is there now. Then they want the same list, but only with the orders since 8 January. Most people add the condition to `WHERE`:

```sql
SELECT    c.Name, o.OrderId, o.OrderDate
FROM      Customers AS c
LEFT JOIN Orders    AS o ON o.CustomerId = c.CustomerId
WHERE     o.OrderDate >= '2026-01-08'
ORDER BY  c.Name, o.OrderId;
```

```text
Name  OrderId  OrderDate
----  -------  ----------
Ann       106  2026-01-12
Bob       105  2026-01-09
Cara      104  2026-01-08
```

Dan is gone again. The join runs first and keeps him with a `NULL` date. Then `WHERE` removes him, because `NULL` isn't later than any date. The condition belongs in `ON`, where it only decides which orders match:

```sql
SELECT    c.Name, o.OrderId, o.OrderDate
FROM      Customers AS c
LEFT JOIN Orders    AS o ON  o.CustomerId = c.CustomerId
                         AND o.OrderDate >= '2026-01-08'
ORDER BY  c.Name, o.OrderId;
```

```text
Name  OrderId  OrderDate
----  -------  ----------
Ann       106  2026-01-12
Bob       105  2026-01-09
Cara      104  2026-01-08
Dan      NULL  NULL
```

### Self join: employees and their managers

The manager wants a list of the employees with the name of their manager. Both names are in the same table. So we use the table twice, with two aliases, as if there were two tables. This is called a **self join**:

```sql
SELECT    e.Name, m.Name AS Manager
FROM      Employees AS e
LEFT JOIN Employees AS m ON m.EmployeeId = e.ManagerId
ORDER BY  e.EmployeeId;
```

```text
Name  Manager
----  -------
Ivy   NULL
Jon   Ivy
Kim   Jon
Leo   Ivy
Mia   Ned
Ned   Leo
```

Ivy is the boss and has no manager. With an `INNER JOIN`, she would be missing.

### CROSS JOIN: every combination

The shop will sell a T-shirt in two sizes and three colours, and we need one row for each combination. A `CROSS JOIN` combines every row of one table with every row of the other, so it has no `ON`:

```sql
SELECT     s.Size, c.Colour
FROM       (VALUES ('M'), ('L'))                 AS s (Size)
CROSS JOIN (VALUES ('red'), ('blue'), ('black')) AS c (Colour)
ORDER BY   s.Size, c.Colour;
```

```text
Size  Colour
----  ------
L     black
L     blue
L     red
M     black
M     blue
M     red
```

Two sizes and three colours give six rows. With 1,000 rows on each side, it is already a million, so use it only for small lists.

### What you must know about joins

- **A join can multiply rows.** A customer with three orders appears three times. That is right for a list, and wrong for a sum, as question 3.3 shows.
- **With `LEFT JOIN`, a condition on the right table belongs in `ON`.** In `WHERE`, it turns the join into an `INNER JOIN`. The exception is `IS NULL`, which finds the rows without a partner.
- **`NULL` never matches `NULL` in a join,** because `NULL = NULL` isn't true.
- **`DISTINCT` doesn't fix a wrong join.** If a join returns too many rows, first find out which table multiplies them.

**Remember:**

- `INNER JOIN` keeps only the pairs. `LEFT JOIN` keeps all rows of the left table, with `NULL` where nothing matches.
- `RIGHT JOIN` keeps all rows of the right table, `FULL JOIN` all rows of both, and `CROSS JOIN` returns every combination.
- In a `LEFT JOIN`, a condition on the right table belongs in `ON`, or the rows without a partner disappear. Only `IS NULL`, which looks for these rows, belongs in `WHERE`.
- A self join uses the same table twice, with two aliases.
- A join to a table with several matching rows multiplies the rows, and a `SUM` can be too high.

**Questions to try:**

- [3.1 Which customers have never ordered anything?](#answer-3-1)
- [3.2 Which employees earn more than their manager?](#answer-3-2)
- [3.3 Join `Orders` with `OrderLines`, and add up the amounts. Why is the total too high?](#answer-3-3)

## 4. NULL

A `LEFT JOIN` fills the gaps with `NULL`, and many columns contain it, too. It often causes wrong results without any error, so it is worth its own chapter.

The marketing team wants all customers who don't live in Berlin. Bob lives in Paris, and we don't know Cara's city:

```sql
SELECT Name, City
FROM   Customers
WHERE  City <> 'Berlin';
```

```text
Name  City
----  -----
Bob   Paris
```

Cara is missing. `NULL` means "we don't know the value". Is an unknown city different from Berlin? SQL Server can't say yes or no, so the comparison is neither true nor false, but **unknown**. `WHERE` keeps a row only if the condition is true.

If customers without a city should appear, we have to say so:

```sql
SELECT Name, City
FROM   Customers
WHERE  City <> 'Berlin' OR City IS NULL;
```

```text
Name  City
----  -----
Bob   Paris
Cara  NULL
```

Since SQL Server 2022, there is a shorter form that treats `NULL` like a normal value: `WHERE City IS DISTINCT FROM 'Berlin'`. It returns the same two rows.

### COUNT(*) or COUNT(City)?

Next, marketing wants to know for how many customers we know the city. `COUNT(*)` counts rows. `COUNT(City)` counts the rows in which the city isn't `NULL`. `COUNT(DISTINCT City)` counts the different cities:

```sql
SELECT COUNT(*) AS AllRows, COUNT(City) AS WithCity,
       COUNT(DISTINCT City) AS DifferentCities
FROM   Customers;
```

```text
AllRows  WithCity  DifferentCities
-------  --------  ---------------
      4         3                2
```

### NOT IN returns nothing

Marketing has one more request: customers who never referred anybody should get a voucher for a friend. Ann referred two people and Bob referred one, so Cara and Dan should appear. The query in brackets returns all IDs in `ReferredBy`:

```sql
SELECT Name
FROM   Customers
WHERE  CustomerId NOT IN (SELECT ReferredBy FROM Customers);
```

```text
Name
----
(no rows)
```

There is no row and no error. Nobody referred Ann, so the list contains a `NULL`. For Cara, SQL Server asks: "Is 3 different from `NULL`, from 1 and from 2?" The first answer is unknown, so the whole answer can never be true. **One `NULL` in the list is enough to lose all rows.** `NOT EXISTS` doesn't have this problem, because it only asks whether a matching row exists. The `1` after `SELECT` has no meaning here:

```sql
SELECT c.Name
FROM   Customers AS c
WHERE  NOT EXISTS (SELECT 1 FROM Customers AS r
                   WHERE  r.ReferredBy = c.CustomerId);
```

```text
Name
----
Cara
Dan
```

### What you must know about NULL

- **`City = NULL` finds nothing.** The result of the comparison is unknown, even if the city is `NULL`. Use `IS NULL` and `IS NOT NULL`.
- **`NULL` isn't zero, and it isn't an empty string.** `Amount + NULL` is `NULL`, because the sum with an unknown number is unknown.
- **`SUM`, `AVG`, `MIN` and `MAX` skip `NULL`.** So an average contains only the known values. If a missing value should count as zero, use `COALESCE(x, 0)`, which returns 0 if `x` is `NULL`.
- **`GROUP BY` puts all `NULL` values into one group,** and `DISTINCT` and `UNION` also treat them as equal.
- **A `CHECK` constraint accepts `NULL`.** It rejects a row only if the condition is false, and unknown isn't false. Add `NOT NULL` if a value is required.
- **A `UNIQUE` constraint in SQL Server allows only one `NULL`.** This constraint refuses the same value twice. If many rows may have no value, use a unique index with `WHERE Email IS NOT NULL`.
- **`COALESCE` or `ISNULL`?** Both replace `NULL`. `COALESCE` is standard SQL and takes several values. `ISNULL` takes two and uses the type of the first one, so it can cut off text. Here a variable for three characters contains `NULL`:

```sql
DECLARE @Code varchar(3) = NULL;
SELECT ISNULL(@Code, 'unknown')   AS WithIsNull,
       COALESCE(@Code, 'unknown') AS WithCoalesce;
```

```text
WithIsNull  WithCoalesce
----------  ------------
unk         unknown
```

**Remember:**

- `NULL` means unknown. A comparison with it is never true, so use `IS NULL`.
- `WHERE` keeps only rows for which the condition is true. Unknown isn't enough.
- `COUNT(*)` counts rows, and `COUNT(column)` counts values that aren't `NULL`. `SUM` and `AVG` skip `NULL`.
- `NOT IN` returns nothing if the list contains a `NULL`. Use `NOT EXISTS`.
- `COALESCE` takes several values, and `ISNULL` can cut off text, because it uses the type of the first value.

**Questions to try:**

- [4.1 How many orders does each customer have? Dan should appear with 0.](#answer-4-1)
- [4.2 What is the average of 10, 20 and `NULL`? And how do you count `NULL` as zero?](#answer-4-2)

## 5. GROUP BY, ROW_NUMBER, RANK and DENSE_RANK

### GROUP BY: the newest order of each customer

The support team asks for the date of the newest order of each customer. The first idea is to group the orders by customer, and to take the highest date of each group:

```sql
SELECT   CustomerId, MAX(OrderDate) AS NewestDate
FROM     Orders
GROUP BY CustomerId;
```

```text
CustomerId  NewestDate
----------  ----------
         1  2026-01-12
         2  2026-01-09
         3  2026-01-08
```

This is the list that they asked for. `GROUP BY` works like this:

- **It puts the rows with the same value into one group,** and returns one row for each group.
- **An aggregate function,** such as `MAX`, `SUM` or `COUNT`, calculates one value from all rows of a group.
- **A column in `SELECT` must be in the `GROUP BY` or inside an aggregate function.**
- **`WHERE` filters rows before they are grouped, and `HAVING` filters the groups.** For example, `HAVING COUNT(*) > 1` keeps only customers with more than one order.

### GROUP BY can't show the amount

The support team likes the list, and now they say: "Please show the amount of that order, too." It sounds like a small change, so we add the column:

```sql
SELECT   CustomerId, MAX(OrderDate) AS NewestDate, Amount
FROM     Orders
GROUP BY CustomerId;
```

```text
Msg 8120, Level 16, State 1
Column 'Orders.Amount' is invalid in the select list because it is not contained
in either an aggregate function or the GROUP BY clause.
```

Customer 1 has three orders with three amounts, but gets only one row. SQL Server can't know which amount we want.

**Before you read on:** how would you solve it? Two ideas come up often:

- **`MAX(Amount)`** removes the error, but the answer is wrong. For customer 1 it returns 120, the highest amount, and the newest order has the amount 60.
- **Join the result back to `Orders`** by customer and date. This works, until a customer has two orders on the newest date. Then both come back.

`GROUP BY` merges the rows, but we need one complete row from each group. So we need something that keeps every order and tells us which one is the newest. `ROW_NUMBER` does that.

### ROW_NUMBER: a number for each row

`ROW_NUMBER()` is a function that gives each row a number: 1, 2, 3 and so on. The syntax is:

`ROW_NUMBER() OVER (PARTITION BY columns ORDER BY columns)`

- **`OVER`** says which rows are counted, and in which order.
- **`PARTITION BY`** divides the rows into groups, and the numbers start again at 1 in each group.
- **`ORDER BY`** decides which row of the group gets number 1.

Here the numbers start again for each customer, and the newest order gets number 1. `DESC` means the highest value first, and `OrderId` decides if two orders have the same date:

```sql
SELECT OrderId, CustomerId, OrderDate, Amount,
       ROW_NUMBER() OVER (PARTITION BY CustomerId
                          ORDER BY OrderDate DESC, OrderId DESC) AS RowNo
FROM   Orders;
```

```text
OrderId  CustomerId  OrderDate   Amount  RowNo
-------  ----------  ----------  ------  -----
    106           1  2026-01-12      60      1
    103           1  2026-01-06      40      2
    101           1  2026-01-05     120      3
    105           2  2026-01-09      80      1
    102           2  2026-01-05      80      2
    104           3  2026-01-08     190      1
```

Look at the last column. Customer 1 has 1, 2, 3, then customer 2 starts again at 1. The newest order of every customer has the number 1, so we only have to keep those rows.

To filter by the number, we put the query into a CTE (common table expression), which is a query with a name. Outside it, `RowNo` is a normal column:

```sql
WITH Numbered AS (
    SELECT OrderId, CustomerId, OrderDate, Amount,
           ROW_NUMBER() OVER (PARTITION BY CustomerId
                              ORDER BY OrderDate DESC, OrderId DESC) AS RowNo
    FROM   Orders
)
SELECT CustomerId, OrderId, OrderDate, Amount
FROM   Numbered
WHERE  RowNo = 1;
```

```text
CustomerId  OrderId  OrderDate   Amount
----------  -------  ----------  ------
         1      106  2026-01-12      60
         2      105  2026-01-09      80
         3      104  2026-01-08     190
```

### What you must know about ROW_NUMBER

- **It keeps all rows.** `GROUP BY` turns each group into one row, and `ROW_NUMBER` only adds a number to each row. A function that works like this is called a **window function**.
- **`ORDER BY` inside `OVER` is required.** Without it, SQL Server returns an error, because it doesn't know how to count.
- **`PARTITION BY` is optional.** Without it, all rows are one group and are numbered from 1 to the end.
- **You can't filter by the number in the same query.** `WHERE` runs before the number is calculated, so `WHERE RowNo = 1` fails with "Invalid column name 'RowNo'". Use a CTE or a subquery (a query inside another query), and filter outside.
- **Equal rows still get different numbers.** If two orders have the same date, either one can get number 1, and the next run can choose the other. Add a unique column, such as `OrderId`, at the end of the `ORDER BY`.
- **It doesn't sort the result.** The `ORDER BY` inside `OVER` only decides the numbers. If the result must be sorted, add an `ORDER BY` at the end of the query, too.
- **The number isn't stored.** SQL Server calculates it each time the query runs, so it isn't an ID that you can save and use later.
- **It usually has to sort the rows,** which is slow on a large table. An index is a sorted copy of some columns. With the `PARTITION BY` columns first, and then the `ORDER BY` columns in the same direction (`DESC`), the rows are already in the right order.

### The Nth highest salary

The numbers also help with the next request. The manager wants to know the second highest salary in the company. We could number the employees by salary and take number 2. But look at the data: Ivy and Jon both earn 9000, so number 2 is again 9000, and not the second highest salary. We must number the **salaries**, and not the employees. `GROUP BY Salary` leaves each salary once, and then `ROW_NUMBER` counts them:

```sql
WITH Numbered AS (
    SELECT Salary, ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNo
    FROM   Employees
    GROUP BY Salary
)
SELECT Salary
FROM   Numbered
WHERE  RowNo = 2;
```

```text
Salary
------
  6000
```

For the Nth highest salary, change the 2 to N. A usual follow-up is "Now do it without a window function", and question 5.2 asks for it.

### Delete duplicate rows

`ROW_NUMBER` can also clean up a table. The marketing team sees that Ann subscribed twice with the same email. We want to keep her first row and delete the other. We put the columns that define a duplicate into `PARTITION BY`, so every number above 1 is a repeated row:

```sql
WITH Numbered AS (
    SELECT SubscriberId, Email,
           ROW_NUMBER() OVER (PARTITION BY Email
                              ORDER BY SubscriberId) AS RowNo
    FROM   Subscribers
)
DELETE FROM Numbered
WHERE  RowNo > 1;

SELECT SubscriberId, Email FROM Subscribers;
```

```text
SubscriberId  Email
------------  -------------
           1  ann@shop.test
           2  bob@shop.test
```

The `DELETE` names the CTE, but the rows are deleted from the table `Subscribers`. Run the CTE with a `SELECT` first, to see what will be deleted. A unique constraint on `Email`, which is a rule that refuses the same value twice, then stops new duplicates.

### The top two of each department

The manager comes back and wants the two employees with the highest salaries in each department. This is called "top N per group". It is the query of the newest order again, with `RowNo <= 2` instead of `RowNo = 1`:

```sql
WITH Numbered AS (
    SELECT Department, Name, Salary,
           ROW_NUMBER() OVER (PARTITION BY Department
                              ORDER BY Salary DESC, EmployeeId) AS RowNo
    FROM   Employees
)
SELECT Department, Name, Salary
FROM   Numbered
WHERE  RowNo <= 2;
```

```text
Department  Name  Salary
----------  ----  ------
IT          Ivy     9000
IT          Jon     9000
Sales       Leo     5000
Sales       Mia     4000
```

In an interview, ask what should happen with equal salaries. `ROW_NUMBER` returns at most two people for each department. If everybody with one of the two highest salaries should appear, `ROW_NUMBER` is the wrong tool. The next section shows the right one.

### RANK and DENSE_RANK: equal salaries

Equal salaries matter for the next request, too. We found the second highest salary, 6000, and now the manager wants the names of everybody who earns it. `ROW_NUMBER` can't tell us directly, because it gives different numbers to people with the same salary. We need a function that gives them the **same** number. SQL Server has two of them, and here they are next to `ROW_NUMBER`:

```sql
SELECT Name, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC, EmployeeId) AS RowNo,
       RANK()       OVER (ORDER BY Salary DESC)             AS RankNo,
       DENSE_RANK() OVER (ORDER BY Salary DESC)             AS DenseRankNo
FROM   Employees;
```

```text
Name  Salary  RowNo  RankNo  DenseRankNo
----  ------  -----  ------  -----------
Ivy     9000      1       1            1
Jon     9000      2       1            1
Kim     6000      3       3            2
Leo     5000      4       4            3
Mia     4000      5       5            4
Ned     3000      6       6            5
```

Look at Ivy, Jon and Kim. Two rows with the same value are called a **tie**, and the functions differ only in what they do with it:

- **`ROW_NUMBER`** gives Ivy and Jon different numbers, 1 and 2.
- **`RANK`** gives both number 1, and then leaves a gap. Kim gets 3, because two people are ahead of her.
- **`DENSE_RANK`** gives both number 1, and leaves no gap. Kim gets 2, because she has the second highest salary.

So `DENSE_RANK` answers the manager's question:

```sql
WITH Ranked AS (
    SELECT Name, Salary,
           DENSE_RANK() OVER (ORDER BY Salary DESC) AS SalaryRank
    FROM   Employees
)
SELECT Name, Salary
FROM   Ranked
WHERE  SalaryRank = 2;
```

```text
Name  Salary
----  ------
Kim     6000
```

### What you must know about DENSE_RANK

- **The rules of `ROW_NUMBER` apply here, too.** `ORDER BY` inside `OVER` is required, and `PARTITION BY` is optional.
- **`RANK` can skip the number that you ask for.** In our data nobody has rank 2, so `WHERE RankNo = 2` returns no rows, and there is no error.
- **Don't add a unique column to the `ORDER BY` here.** With `ORDER BY Salary DESC, EmployeeId` no two rows are equal, so there are no ties, and all three functions return the same numbers. For `ROW_NUMBER`, the unique column is right.
- **You can get more rows than you expect.** `DENSE_RANK` with `<= 2` keeps two salaries, and any number of people can earn them.
- **Which one should you choose?** `ROW_NUMBER` for exactly one row, such as the newest order. `DENSE_RANK` for everybody with the Nth highest value. If you need only the value, add `DISTINCT`, or number each salary once, as before. `RANK` for places in a competition, where nobody is second after two winners.

**Remember:**

- `GROUP BY` returns one row for each group. A column in `SELECT` must be in the `GROUP BY` or inside an aggregate function.
- `WHERE` filters rows before they are grouped, and `HAVING` filters the groups.
- `ROW_NUMBER`, `RANK` and `DENSE_RANK` keep all rows and add a number. `PARTITION BY` says where the numbers start again, and `ORDER BY` says which row is number 1.
- For equal values, `ROW_NUMBER` gives different numbers, `RANK` the same number and then a gap, and `DENSE_RANK` the same number without a gap.
- Use `ROW_NUMBER` for exactly one row of each group and for deleting duplicates, and `DENSE_RANK` for the Nth highest value.
- Calculate the number in a CTE or a subquery, and filter by it in the outer query, because `WHERE` runs before the number exists.
- With `ROW_NUMBER`, end the `ORDER BY` with a unique column, or the result can change from run to run. With `RANK` and `DENSE_RANK`, don't, because it removes the ties.

**Questions to try:**

- [5.1 Show everybody who earns one of the two highest salaries of the department.](#answer-5-1)
- [5.2 What is the second highest salary? Solve it without a window function.](#answer-5-2)
- [5.3 Show the first order of each customer, with its amount.](#answer-5-3)

## 6. Running totals, LAG and LEAD

The questions about salaries are answered, and the manager turns to the orders. A new report should show every order, the total of its customer, and the share of the order in this total. `GROUP BY` gives the total, but it merges the orders into one row. `ROW_NUMBER` is a window function, and it keeps all rows. `SUM` becomes a window function, too, as soon as `OVER` follows it:

```sql
SELECT CustomerId, OrderId, Amount,
       SUM(Amount) OVER (PARTITION BY CustomerId) AS CustomerTotal,
       CAST(100.0 * Amount / SUM(Amount) OVER (PARTITION BY CustomerId)
            AS decimal(4, 1)) AS PercentOfTotal
FROM   Orders;
```

```text
CustomerId  OrderId  Amount  CustomerTotal  PercentOfTotal
----------  -------  ------  -------------  --------------
         1      101     120            220            54.5
         1      103      40            220            18.2
         1      106      60            220            27.3
         2      105      80            160            50.0
         2      102      80            160            50.0
         3      104     190            190           100.0
```

We write `100.0` and not `100`, because SQL Server cuts off the decimals when it divides two whole numbers.

### A running total

The report is useful, and now the manager wants to see how the total grew from order to order. That is a **running total**: each row shows the sum of all rows up to this one. We add an `ORDER BY` inside `OVER`, and say which rows count:

```sql
SELECT CustomerId, OrderDate, Amount,
       SUM(Amount) OVER (PARTITION BY CustomerId
                         ORDER BY OrderDate, OrderId
                         ROWS UNBOUNDED PRECEDING) AS RunningTotal
FROM   Orders;
```

```text
CustomerId  OrderDate   Amount  RunningTotal
----------  ----------  ------  ------------
         1  2026-01-05     120           120
         1  2026-01-06      40           160
         1  2026-01-12      60           220
         2  2026-01-05      80            80
         2  2026-01-09      80           160
         3  2026-01-08     190           190
```

The last line inside `OVER` is the **frame**. It says which rows of the group are used for the current row. `ROWS UNBOUNDED PRECEDING` means "from the first row up to this one".

**Before you read on:** what happens if we leave out the frame? Orders 101 and 102 have the same date, and here both versions are side by side:

```sql
SELECT OrderId, OrderDate, Amount,
       SUM(Amount) OVER (ORDER BY OrderDate) AS WithoutFrame,
       SUM(Amount) OVER (ORDER BY OrderDate, OrderId
                         ROWS UNBOUNDED PRECEDING) AS WithRows
FROM   Orders;
```

```text
OrderId  OrderDate   Amount  WithoutFrame  WithRows
-------  ----------  ------  ------------  --------
    101  2026-01-05     120           200       120
    102  2026-01-05      80           200       200
    103  2026-01-06      40           240       240
    104  2026-01-08     190           430       430
    105  2026-01-09      80           510       510
    106  2026-01-12      60           570       570
```

Without a frame, SQL Server uses `RANGE`, and `RANGE` takes all rows with the same date together. So both orders of 5 January already show 200. There is no error, and with unique dates you never notice it.

### LAG and LEAD: the row before and after

The next column of the report shows how long a customer waited before ordering again. For this, a row needs a value from another row. `LAG` returns a value from the row before, and `LEAD` from the row after. Without them, we would need a self join. `DATEDIFF(day, a, b)` counts the days from a to b:

```sql
SELECT CustomerId, OrderDate,
       LAG(OrderDate) OVER (PARTITION BY CustomerId
                            ORDER BY OrderDate, OrderId) AS PreviousDate,
       DATEDIFF(day, LAG(OrderDate) OVER (PARTITION BY CustomerId
                                          ORDER BY OrderDate, OrderId),
                OrderDate) AS DaysBetween
FROM   Orders;
```

```text
CustomerId  OrderDate   PreviousDate  DaysBetween
----------  ----------  ------------  -----------
         1  2026-01-05  NULL                 NULL
         1  2026-01-06  2026-01-05              1
         1  2026-01-12  2026-01-06              6
         2  2026-01-05  NULL                 NULL
         2  2026-01-09  2026-01-05              4
         3  2026-01-08  NULL                 NULL
```

The first order of each customer has no row before it, so the result is `NULL`. `LAG(Amount, 1, 0)` looks one row back and returns 0 if there is none.

### What you must know about frames

- **With `ORDER BY`, a `SUM` inside `OVER` becomes a running total.** Without it, every row gets the total of the whole group.
- **Write the frame yourself.** The default is `RANGE`, which adds rows with equal values together. `ROWS` counts single rows, and is usually faster. `ROWS BETWEEN 2 PRECEDING AND CURRENT ROW` takes three rows.
- **`LAST_VALUE` surprises most people.** The default frame ends at the current row, so `LAST_VALUE` usually returns the value of the current row, and not the last one of the group. Add `ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING`, or use `FIRST_VALUE` with the opposite order.
- **`WHERE` runs before the window functions.** If you filter for January, the running total starts in January. If it should contain the earlier orders, calculate it in a CTE and filter outside.

**Remember:**

- `SUM(...) OVER (PARTITION BY ...)` shows the total of the group on every row. With `ORDER BY` inside `OVER`, it becomes a running total.
- Write `ROWS UNBOUNDED PRECEDING` for a running total. The default is `RANGE`, which adds rows with equal values together.
- `LAG` returns a value from the previous row, and `LEAD` from the next one. At the edge, the result is `NULL`.

**Questions to try:**

- [6.1 Show the average of the last three orders next to each order.](#answer-6-1)
- [6.2 How many days in a row did a customer log in? (Hint: subtract the row number from the date.)](#answer-6-2)
- [6.3 Which orders were larger than the previous order of the same customer?](#answer-6-3)

## 7. Subqueries, EXISTS and APPLY

The report is finished, and the manager has another question about salaries: who earns more than the average? The first idea is to compare each salary with `AVG(Salary)` in `WHERE`:

```sql
SELECT Name, Salary
FROM   Employees
WHERE  Salary > AVG(Salary);
```

```text
Msg 147, Level 15, State 1
An aggregate may not appear in the WHERE clause unless it is in a subquery
contained in a HAVING clause or a select list, and the column being aggregated is
an outer reference.
```

`WHERE` looks at one row at a time, and the average needs all rows. So we calculate it in a query of its own. A query inside another query is a **subquery**:

```sql
SELECT Name, Salary
FROM   Employees
WHERE  Salary > (SELECT AVG(Salary) FROM Employees);
```

```text
Name  Salary
----  ------
Ivy     9000
Jon     9000
```

### A correlated subquery: their own department

The average of the company is 6000, so nobody in Sales appears. "That isn't fair", says the manager. Each employee should be compared with the average of their own department. The subquery needs the department of the outer row:

```sql
SELECT e.Name, e.Department, e.Salary
FROM   Employees AS e
WHERE  e.Salary > (SELECT AVG(d.Salary)
                   FROM   Employees AS d
                   WHERE  d.Department = e.Department);
```

```text
Name  Department  Salary
----  ----------  ------
Ivy   IT            9000
Jon   IT            9000
Leo   Sales         5000
```

A subquery that uses a column of the outer query is called a **correlated subquery**. You can read it as if it ran once for each employee. SQL Server often turns it into a join, so it isn't always slow.

### EXISTS: is there a matching row?

The marketing team wants to write to all customers who have ordered something. With a join, Ann would appear three times. We don't need her orders. We only want to know whether there is one. `EXISTS` asks exactly this:

```sql
SELECT c.Name
FROM   Customers AS c
WHERE  EXISTS (SELECT 1 FROM Orders AS o
               WHERE  o.CustomerId = c.CustomerId);
```

```text
Name
----
Ann
Bob
Cara
```

`EXISTS` is true as soon as the subquery finds one row. What comes after its `SELECT` doesn't matter, so many people write `SELECT 1`. `NOT EXISTS` finds the opposite: customers without an order.

### APPLY: a query for each row

The support team now wants the two newest orders of each customer, with date and amount. We could number the orders with `ROW_NUMBER`, as in chapter 5. `CROSS APPLY` is a second way, and it is often easier to read. It runs the query on its right side for each row of the left side, and this query may return several rows and columns:

```sql
SELECT      c.Name, n.OrderId, n.OrderDate, n.Amount
FROM        Customers AS c
CROSS APPLY (SELECT   TOP (2) o.OrderId, o.OrderDate, o.Amount
             FROM     Orders AS o
             WHERE    o.CustomerId = c.CustomerId
             ORDER BY o.OrderDate DESC, o.OrderId DESC) AS n;
```

```text
Name  OrderId  OrderDate   Amount
----  -------  ----------  ------
Ann       106  2026-01-12      60
Ann       103  2026-01-06      40
Bob       105  2026-01-09      80
Bob       102  2026-01-05      80
Cara      104  2026-01-08     190
```

Dan is missing, because `CROSS APPLY` drops rows for which nothing is found, like an `INNER JOIN`. `OUTER APPLY` keeps them with `NULL`, like a `LEFT JOIN`.

### What you must know about subqueries

- **After `=`, `<` or `>`, a subquery may return only one value.** With two rows, the query fails while it runs: "Subquery returned more than 1 value". It often works in the test and fails later, when a second row appears.
- **`IN` or `EXISTS`?** Both find matching rows, and SQL Server usually runs them in the same way. The important difference is in the negative form: `NOT IN` returns nothing if the list contains a `NULL`, and `NOT EXISTS` works.
- **`JOIN` or `EXISTS`?** Use a join if you need columns of the second table, and `EXISTS` if you only check that a row is there. A join can multiply the rows, and `EXISTS` can't.
- **`JOIN` or `APPLY`?** A subquery inside a join can't use columns of the other table. The right side of `APPLY` can. It is also the way to call a table-valued function (chapter 14) for each row.
- **Give every column its table name in a subquery.** If the inner table doesn't have the column, SQL Server silently takes it from the outer query. Question 7.3 shows what happens then.

**Remember:**

- An aggregate can't be used in `WHERE`. Calculate it in a subquery.
- A correlated subquery uses a column of the outer query.
- Use `EXISTS` to check that a row is there, and a join if you need its columns.
- Prefer `NOT EXISTS` to `NOT IN`, because `NOT IN` returns nothing if the list contains a `NULL`.
- `CROSS APPLY` runs a query for each row, for example the newest orders of each customer. `OUTER APPLY` also keeps rows without a result.

**Questions to try:**

- [7.1 Does customer 1 have any orders? Why is `COUNT(*) > 0` not the best answer?](#answer-7-1)
- [7.2 Which orders contain both a keyboard and a mouse?](#answer-7-2)
- [7.3 Why does `SELECT Name FROM Customers WHERE CustomerId IN (SELECT CustomerId FROM Products)` return all customers?](#answer-7-3)

## 8. Common table expressions

In chapter 5, we used a CTE to filter by a number. Now we look at what else it can do. The manager wants the customers whose total is above the average total. Customers without orders don't count. First we need the total of each customer, then the average of these totals, and then the comparison. With subqueries, the same calculation appears twice, and you have to read from the inside out. A **common table expression (CTE)** gives a query a name, so that we can write the steps one after the other:

```sql
WITH Totals AS (
    SELECT   CustomerId, SUM(Amount) AS Total
    FROM     Orders
    GROUP BY CustomerId
),
Average AS (
    SELECT AVG(Total) AS AverageTotal
    FROM   Totals
)
SELECT c.Name, t.Total, a.AverageTotal
FROM   Totals    AS t
JOIN   Customers AS c ON c.CustomerId = t.CustomerId
CROSS JOIN Average AS a
WHERE  t.Total > a.AverageTotal;
```

```text
Name  Total  AverageTotal
----  -----  ------------
Ann     220           190
```

The second CTE uses the first one, and the query at the end uses both.

### A recursive CTE: a whole team

The next request is about the employees: "Please show me Ivy and everybody who works under her, at all levels." A self join finds the direct employees. A second join finds the level below, and so on, but we don't know how many levels there are. A **recursive CTE** solves this, because it can use its own result. `UNION ALL` puts the rows of its two parts below each other:

```sql
WITH Team AS (
    SELECT EmployeeId, Name, 0 AS TeamLevel
    FROM   Employees
    WHERE  Name = 'Ivy'

    UNION ALL

    SELECT e.EmployeeId, e.Name, t.TeamLevel + 1
    FROM   Employees AS e
    JOIN   Team      AS t ON e.ManagerId = t.EmployeeId
)
SELECT   Name, TeamLevel
FROM     Team
ORDER BY TeamLevel, Name;
```

```text
Name  TeamLevel
----  ---------
Ivy           0
Jon           1
Leo           1
Kim           2
Ned           2
Mia           3
```

1. The first part, before `UNION ALL`, runs once and finds Ivy.
2. The second part finds everybody whose manager was found in the step before: Jon and Leo.
3. It runs again with Jon and Leo, and finds Kim and Ned. The next run finds Mia.
4. When a step finds no new row, the recursion ends.

### What you must know about CTEs

- **A CTE lives for one statement only.** The next query doesn't know it any more. If several statements need the result, use a temp table (chapter 12).
- **A CTE doesn't store anything.** It is a name for a query. If you use it twice, SQL Server usually runs it twice. It makes a query easier to read, and not faster.
- **CTE or subquery?** The result is the same, and usually the speed, too. Use a CTE if there are several steps, or for recursion. If you need an expensive result twice, use a temp table.
- **You can change data through a CTE.** `DELETE FROM` a CTE deletes the rows in the table behind it, as chapter 5 showed for duplicates.
- **The recursion stops with an error after 100 steps.** That protects you from an endless loop, for example when two employees are each other's manager. `OPTION (MAXRECURSION 1000)` sets another limit, and 0 removes it.
- **To find missing days or numbers, make the complete list first,** and then use a `LEFT JOIN`. A day without orders has no row in `Orders`, so no query on this table alone can show it. Since SQL Server 2022, `GENERATE_SERIES(0, 4)` returns the numbers from 0 to 4 for such a list.
- **The statement before `WITH` must end with a semicolon.** That is why some people write `;WITH`.

**Remember:**

- A CTE gives a query a name. It lives for one statement and stores nothing.
- A recursive CTE has a first part that runs once, `UNION ALL`, and a second part that uses the CTE itself. Use it for hierarchies.
- The recursion stops with an error after 100 steps, unless you set `MAXRECURSION`.
- To find missing days or numbers, make the complete list first, and then use a `LEFT JOIN`.

**Questions to try:**

- [8.1 How many orders did we have on each day from 5 to 9 January? Days without orders should appear, too.](#answer-8-1)
- [8.2 Who are all the managers above Mia?](#answer-8-2)

## 9. UNION, INTERSECT and EXCEPT

A join puts the columns of two tables next to each other. Sometimes we want the rows of two queries **below** each other. The marketing team wants one list of all active customers. We have a list of customers who ordered, and a list of customers who logged in:

```sql
SELECT CustomerId FROM Orders
UNION
SELECT CustomerId FROM Logins;
```

```text
CustomerId
----------
         1
         2
         3
```

| Operator | What it returns | For our two lists |
| --- | --- | --- |
| `UNION` | The rows of both results, each only once | 1, 2 and 3 |
| `UNION ALL` | All rows of both results, with repeats | 13 rows |
| `INTERSECT` | The rows that are in both results | 1 and 2 |
| `EXCEPT` | The rows of the first result that aren't in the second | 3 |

### UNION or UNION ALL?

Each customer appears once, because `UNION` removes equal rows. To do this, it has to compare the rows, which costs time. More importantly, it can remove rows that you need. Bob has two orders of 80, one on 5 January and one on 9 January. The manager asks how much he spent on these two days, so we put the two amounts together and add them:

```sql
SELECT 'UNION' AS Version, SUM(Amount) AS Total
FROM  (SELECT Amount FROM Orders WHERE OrderId = 102
       UNION
       SELECT Amount FROM Orders WHERE OrderId = 105) AS u
UNION ALL
SELECT 'UNION ALL', SUM(Amount)
FROM  (SELECT Amount FROM Orders WHERE OrderId = 102
       UNION ALL
       SELECT Amount FROM Orders WHERE OrderId = 105) AS a;
```

```text
Version    Total
---------  -----
UNION         80
UNION ALL    160
```

`UNION` saw two equal rows and kept one, so 80 is missing. Use `UNION ALL`, unless you really want to remove duplicates.

### What you must know about UNION

- **Both queries need the same number of columns, with types that fit together.** The names come from the first query.
- **Columns are matched by position, and not by name.** If you swap two columns of the same type in the second query, there is no error, and the result is wrong.
- **There is one `ORDER BY`, at the very end.** It sorts the whole result.
- **`INTERSECT` and `EXCEPT` treat two `NULL` values as equal,** and they remove duplicates.

**Remember:**

- `UNION` removes equal rows, and `UNION ALL` keeps all. Use `UNION ALL`, unless you want to remove duplicates.
- `INTERSECT` returns the rows in both results, and `EXCEPT` those that are only in the first.
- Columns are matched by position. The names come from the first query.

**Questions to try:**

- [9.1 Two tables should contain the same rows. How do you find the differences?](#answer-9-1)
- [9.2 Which customers have ordered, but never logged in?](#answer-9-2)

## 10. CASE and PIVOT

The manager wants to see how many keyboards, mice and monitors each customer bought. We group by both columns:

```sql
SELECT   o.CustomerId, p.Name, SUM(ol.Quantity) AS Quantity
FROM     Orders     AS o
JOIN     OrderLines AS ol ON ol.OrderId = o.OrderId
JOIN     Products   AS p  ON p.ProductId = ol.ProductId
GROUP BY o.CustomerId, p.Name
ORDER BY o.CustomerId, p.Name;
```

```text
CustomerId  Name      Quantity
----------  --------  --------
         1  Keyboard         3
         1  Mouse            5
         2  Keyboard         2
         2  Mouse            4
         3  Keyboard         1
         3  Monitor          1
```

The numbers are right, but the manager wants one row for each customer, with the products as columns.

### CASE inside SUM

We use a `CASE` expression, which returns a value depending on a condition. Inside `SUM`, it adds up the quantity of only one product:

```sql
SELECT   o.CustomerId,
    SUM(CASE WHEN p.Name = 'Keyboard' THEN ol.Quantity ELSE 0 END) AS Keyboards,
    SUM(CASE WHEN p.Name = 'Mouse'    THEN ol.Quantity ELSE 0 END) AS Mice,
    SUM(CASE WHEN p.Name = 'Monitor'  THEN ol.Quantity ELSE 0 END) AS Monitors
FROM     Orders     AS o
JOIN     OrderLines AS ol ON ol.OrderId = o.OrderId
JOIN     Products   AS p  ON p.ProductId = ol.ProductId
GROUP BY o.CustomerId;
```

```text
CustomerId  Keyboards  Mice  Monitors
----------  ---------  ----  --------
         1          3     5         0
         2          2     4         0
         3          1     0         1
```

This is called **conditional aggregation**.

### PIVOT

`PIVOT` is a shorter form for the same task:

```sql
SELECT CustomerId, Keyboard, Mouse, Monitor
FROM  (SELECT o.CustomerId, p.Name, ol.Quantity
       FROM   Orders     AS o
       JOIN   OrderLines AS ol ON ol.OrderId = o.OrderId
       JOIN   Products   AS p  ON p.ProductId = ol.ProductId) AS s
PIVOT (SUM(Quantity) FOR Name IN (Keyboard, Mouse, Monitor)) AS t;
```

```text
CustomerId  Keyboard  Mouse  Monitor
----------  --------  -----  -------
         1         3      5     NULL
         2         2      4     NULL
         3         1   NULL        1
```

Where a customer didn't buy a product, `PIVOT` returns `NULL`, and our `CASE` returned 0.

### What you must know about CASE and PIVOT

- **`CASE` takes the first condition that is true.** Put the special cases first.
- **`CASE` without `ELSE` returns `NULL`** if no condition is true.
- **`STRING_AGG` joins the strings of a group,** for example `STRING_AGG(Name, ', ')`. It is another way to show several rows as one.
- **`CASE` is an expression, so it returns one value.** You can use it in `SELECT`, `WHERE`, `ORDER BY` and inside `SUM`. For "do this or do that" in a procedure, use `IF`.
- **`PIVOT` groups by every column that you don't name in it.** That is why we first select only the three columns that we need. If `OrderId` were there, too, we would get one row for each order.
- **`PIVOT` or `CASE`?** `PIVOT` is shorter for one calculation. `CASE` can calculate several things in one query, and most people find it easier to read.
- **The columns must be known in advance** in both forms. For unknown columns, a procedure has to build the query as text. That is dynamic SQL, and chapter 13 shows how to do it safely.

**Remember:**

- `SUM(CASE WHEN ... THEN ... ELSE 0 END)` turns rows into columns, and counts several things in one query.
- `CASE` takes the first condition that is true, and returns `NULL` without `ELSE`.
- `PIVOT` groups by every column that you don't name in it, so select only the needed columns first.

**Questions to try:**

- [10.1 Show for each customer the number of all orders and of the orders above 100, in one query.](#answer-10-1)
- [10.2 Show all products of an order in one line.](#answer-10-2)

## 11. INSERT, UPDATE, DELETE and MERGE

So far, we have mostly read data. Today the shop sends order 101, so the stock has to change. The order contains two keyboards and two mice. The quantity is in `OrderLines`, and the stock is in `Products`. An `UPDATE` can use a join, and `OUTPUT` returns the changed rows:

```sql
UPDATE p
SET    p.Stock = p.Stock - ol.Quantity
OUTPUT inserted.Name, deleted.Stock AS OldStock, inserted.Stock AS NewStock
FROM   Products   AS p
JOIN   OrderLines AS ol ON ol.ProductId = p.ProductId
WHERE  ol.OrderId = 101;
```

```text
Name      OldStock  NewStock
--------  --------  --------
Keyboard        10         8
Mouse            5         3
```

`deleted` contains the values before the change, and `inserted` the values after it. `OUTPUT` also works with `INSERT`, `DELETE` and `MERGE`. So you don't need a second query to see what was changed.

**A trap:** if several lines match one product, SQL Server uses only one of them, and there is no error. For the stock of many orders, add up the quantities for each product first, and then join.

### DELETE, TRUNCATE or DROP?

The table `Logins` keeps growing, and we want to clean it up. SQL Server has three commands that remove something. To compare them, we need three terms. An **identity column** gives each new row the next number. A **foreign key** is a rule that a value must exist in another table, such as the customer of an order. A **trigger** is code that runs automatically after a change, and chapter 16 explains it.

| Question | `DELETE` | `TRUNCATE TABLE` | `DROP TABLE` |
| --- | --- | --- | --- |
| What does it remove? | The rows that match `WHERE` | All rows | The rows and the table itself |
| How fast is it? | Slow for many rows, because each row is written to the transaction log, the file that records every change | Fast, because only the released pages (blocks of 8 KB) are logged | Fast |
| Does the identity counter start again? | No | Yes | The table is gone |
| Do `DELETE` triggers run? | Yes | No | No |
| Is it possible if a foreign key points to the table? | Yes, if no other row refers to a deleted one | No, unless the table refers to itself | No |

### MERGE: insert or update

A delivery arrives. If we know the product, the stock should go up. If not, it is a new product. This is called an **upsert**. `MERGE` compares two tables, and does both in one statement. `#Delivery` is a temp table, which only our connection sees (chapter 12), and `$action` says what happened to the row:

```sql
CREATE TABLE #Delivery (ProductId int PRIMARY KEY, Name varchar(20), Quantity int);
INSERT INTO #Delivery VALUES (4, 'Cable', 100), (5, 'Webcam', 8);

MERGE Products WITH (HOLDLOCK) AS p
USING #Delivery AS d ON d.ProductId = p.ProductId
WHEN MATCHED THEN
    UPDATE SET Stock = p.Stock + d.Quantity
WHEN NOT MATCHED THEN
    INSERT (ProductId, Name, Price, Stock)
    VALUES (d.ProductId, d.Name, 0, d.Quantity)
OUTPUT $action AS Action, inserted.Name, inserted.Stock;
```

```text
Action  Name    Stock
------  ------  -----
UPDATE  Cable     150
INSERT  Webcam      8
```

**`HOLDLOCK` is important.** Without it, two users can both find at the same moment that product 5 doesn't exist, and both try to insert it. One of them gets a primary key error. A **lock** makes others wait until our change is finished. `HOLDLOCK` locks even the place of a row that doesn't exist yet. A check with `IF EXISTS` before the `INSERT` has the same weakness: another user can insert the row between the two steps.

Many teams avoid `MERGE`, because it is hard to read and has a history of bugs. For one row, an `UPDATE` and then an `INSERT` are easier, as question 11.2 shows.

### What you must know about changing data

- **"`TRUNCATE` can't be rolled back" is a common wrong answer.** In SQL Server it can, inside a transaction, which is a group of statements that you save or undo together (chapter 15).
- **Run a `SELECT` with the same `WHERE` first.** An `UPDATE` or `DELETE` without `WHERE` changes all rows.
- **An identity column numbers new rows.** It can have gaps: a rolled-back `INSERT` uses up its number, and after a restart SQL Server can skip some. Never use it for invoice numbers without gaps.
- **`SCOPE_IDENTITY()` returns the last ID that your own code created.** `@@IDENTITY` can return the ID that a trigger created in another table. If you insert several rows, use `OUTPUT inserted.Id`. If the table has a trigger for this change, it must be `OUTPUT ... INTO` a table variable, or the statement fails.
- **`INSERT INTO ... SELECT` copies rows into an existing table,** and `SELECT ... INTO` creates a new table without its keys and indexes.
- **Delete large amounts in small groups.** One large `DELETE` keeps the rows locked for a long time, and other users wait. `DELETE TOP (1000)` deletes at most 1,000 rows, `@@ROWCOUNT` says how many rows were deleted, and a `WHILE` loop repeats it (question 11.1).
- **One statement is always complete or not done at all.** If an `UPDATE` fails at the last row, all its changes are undone. For several statements, you need a transaction.

**Remember:**

- `OUTPUT` returns the changed rows: `deleted` has the old values, and `inserted` the new ones.
- `DELETE` removes chosen rows, `TRUNCATE` empties the table and restarts the identity counter, and `DROP` removes the table. All three can be rolled back.
- An upsert needs a lock between the check and the insert, such as `HOLDLOCK` in a `MERGE`.
- Use `SCOPE_IDENTITY()` for one new ID and `OUTPUT` for several. `@@IDENTITY` can return an ID from a trigger.
- Delete large amounts in small groups.

**Questions to try:**

- [11.1 How do you delete ten million old rows from a table that is in use?](#answer-11-1)
- [11.2 Insert a product, or update its stock if it exists, without `MERGE`.](#answer-11-2)
- [11.3 Show that a `TRUNCATE` can be rolled back.](#answer-11-3)
- [11.4 The departments 'IT' and 'Sales' were mixed up. Swap them with one `UPDATE`.](#answer-11-4)

## 12. Temp tables and table variables

The manager needs the total of each customer for several reports. A CTE lives for one statement only, so the second query doesn't know it any more. A **temp table** keeps the result until we are done. Its name starts with `#`:

```sql
CREATE TABLE #Totals (CustomerId int PRIMARY KEY, Total int NOT NULL);

INSERT INTO #Totals (CustomerId, Total)
SELECT   CustomerId, SUM(Amount)
FROM     Orders
GROUP BY CustomerId;

SELECT COUNT(*) AS Customers, MAX(Total) AS Highest FROM #Totals;
SELECT CustomerId FROM #Totals WHERE Total < 200 ORDER BY CustomerId;
```

```text
Customers  Highest
---------  -------
        3      220

CustomerId
----------
         2
         3
```

A **table variable** looks similar. It is declared like a variable, with `@`:

```sql
DECLARE @Totals table (CustomerId int PRIMARY KEY, Total int NOT NULL);

INSERT INTO @Totals (CustomerId, Total)
SELECT   CustomerId, SUM(Amount)
FROM     Orders
GROUP BY CustomerId;

SELECT CustomerId, Total FROM @Totals WHERE Total > 200;
```

```text
CustomerId  Total
----------  -----
         1    220
```

### Temp table or table variable?

| Question | Temp table `#Totals` | Table variable `@Totals` |
| --- | --- | --- |
| How long does it live? | Until the procedure or the connection ends | Until the batch or the procedure ends |
| Who can see it? | The connection, and also the procedures that it calls | Only the same batch or procedure |
| Does SQL Server know its data? | Yes, it creates statistics about the values | It knows the number of rows since version 2019, but not the values |
| Can you change it later? | Yes, with new columns and indexes | No, everything must be in the declaration |
| Does a rollback undo its changes? | Yes | No |
| Can a function use it? | No | Yes |

The third row of the table decides in most cases. Before SQL Server runs a query, it makes a **plan**: the steps by which it gets the rows, for example through an index or by reading the whole table. For a good plan, it must know roughly how many rows match.

### What you must know about temp tables

- **Both are stored in `tempdb`.** "A table variable lives only in memory" is a common wrong answer.
- **Which one should you choose?** A temp table for many rows, or if you join it with large tables. A table variable for a few rows, inside functions, or for data that must survive a rollback.
- **Before SQL Server 2019, the plan assumed one row in a table variable,** even if it had a million. Then `OPTION (RECOMPILE)`, which makes a new plan on each run, was the usual fix.
- **Two users can create `#Totals` at the same time.** Each connection has its own table. A table with `##` is a global temp table, and all connections see the same one. It is rarely a good idea.
- **CTE or temp table?** A CTE for steps inside one statement. A temp table if the result is used several times, or if it is large and an index helps the next step.

**Remember:**

- A temp table lives until the procedure or the connection ends. A table variable lives until the batch or the procedure ends. Both are stored in `tempdb`.
- SQL Server creates statistics for a temp table, and not for a table variable. For many rows, use a temp table.
- A rollback undoes changes in a temp table, but not in a table variable.
- A CTE stores nothing. If you need a result in several statements, use a temp table.

**Questions to try:**

- [12.1 A temp table and a table variable are filled in a transaction, and then it is rolled back. What is left?](#answer-12-1)
- [12.2 Which customers spent more than the average customer? Store the totals in a temp table first.](#answer-12-2)

## 13. Stored procedures

Our queries are used in more and more places. The website, the app and the support tool all show the orders of a customer. Each has its own copy of the query, and after a change, one copy is forgotten. A **stored procedure** is a piece of T-SQL (the SQL dialect of SQL Server) with a name and parameters, which is saved in the database. All applications call the same one. `dbo` is the default schema, and a schema is a named group of tables and procedures:

```sql
CREATE OR ALTER PROCEDURE dbo.GetOrders
    @CustomerId int,
    @From       date = '2000-01-01',
    @Total      int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT OrderId, OrderDate, Amount
    FROM   Orders
    WHERE  CustomerId = @CustomerId AND OrderDate >= @From;

    SELECT @Total = SUM(Amount)
    FROM   Orders
    WHERE  CustomerId = @CustomerId AND OrderDate >= @From;
END;
GO

DECLARE @Sum int;
EXEC dbo.GetOrders @CustomerId = 1, @From = '2026-01-06', @Total = @Sum OUTPUT;
SELECT @Sum AS Total;
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    103  2026-01-06      40
    106  2026-01-12      60

Total
-----
  100
```

In the call, the left side of `@Total = @Sum` is the parameter of the procedure, and the right side is our variable. Write `OUTPUT` here, too, or `@Sum` stays `NULL`.

A procedure can give something back in three ways:

- **Result sets:** every `SELECT` in it.
- **`OUTPUT` parameters:** single values, such as a total or a new ID.
- **`RETURN`:** one whole number. By convention, 0 means success. Don't use it for data.

`SET NOCOUNT ON` stops the message "3 rows affected" after each statement. The client doesn't need it, and some clients take it for a result.

### Dynamic SQL and SQL injection

The support team wants to search for customers by name, by city, or by both. Many developers build such a query as text. Here is a first version, only for the city. **Before you read on:** what is dangerous here?

```sql
CREATE OR ALTER PROCEDURE dbo.SearchUnsafe @City varchar(100)
AS
BEGIN
    DECLARE @Sql nvarchar(max) =
        N'SELECT Name, City FROM Customers WHERE City = ''' + @City + '''';
    EXEC (@Sql);
END;
GO

EXEC dbo.SearchUnsafe @City = 'nowhere'' OR 1 = 1 --';
```

```text
Name  City
----  ------
Ann   Berlin
Bob   Paris
Cara  NULL
Dan   Berlin
```

The user typed `nowhere' OR 1 = 1 --` and got all customers. (Inside a string, two quotes stand for one.) This is the query that SQL Server received:

```sql
SELECT Name, City FROM Customers WHERE City = 'nowhere' OR 1 = 1 --'
```

The quote in the input ended the string, `1 = 1` is always true, and `--` turned the rest into a comment. The input became a part of the command. This is **SQL injection**, and the attacker could also read other tables or delete data. The rule is: **never add input to the text of a query, always pass it as a parameter.** Then it stays a value, whatever it contains.

If the text of a query really must change, use `sp_executesql`, which takes parameters. We add only fixed text that we wrote ourselves. The condition starts with `1 = 1`, so that every filter can begin with `AND`. The second argument declares the parameters, and the last ones give their values:

```sql
CREATE OR ALTER PROCEDURE dbo.SearchCustomers
    @Name varchar(20) = NULL,
    @City varchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Sql nvarchar(max) = N'SELECT Name, City FROM Customers WHERE 1 = 1';

    IF @Name IS NOT NULL SET @Sql += N' AND Name = @Name';
    IF @City IS NOT NULL SET @Sql += N' AND City = @City';

    EXEC sys.sp_executesql @Sql, N'@Name varchar(20), @City varchar(20)',
                           @Name = @Name, @City = @City;
END;
GO

EXEC dbo.SearchCustomers @City = 'Berlin';
EXEC dbo.SearchCustomers @City = 'nowhere'' OR 1 = 1 --';
```

```text
Name  City
----  ------
Ann   Berlin
Dan   Berlin

Name  City
----  ----
(no rows)
```

The attack finds nothing now, because no city has this strange name. A table or column name can't be a parameter. Compare it with a list of allowed names, and put it in brackets with `QUOTENAME`.

There is a simpler way without dynamic SQL: `WHERE (@City IS NULL OR City = @City)`. It is easy to read, but before SQL Server 2025, one saved plan had to fit every combination of filters. Since then, SQL Server can keep separate plans for `NULL` and for other values. In older versions, `OPTION (RECOMPILE)` helps, because SQL Server then makes a new plan for each call. The price is some processor time for every call, so don't use it for a query that runs hundreds of times a second.

### What you must know about procedures

- **What are the advantages?** One place for the query, fewer calls over the network if there are several steps, and security: a user may run the procedure without having rights on the tables. This doesn't hold for dynamic SQL inside it.
- **What are the disadvantages?** The logic is split between application and database, and it is harder to test and to debug. Many teams use EF Core, a .NET library that creates the SQL, for normal reads and writes, and procedures for reports and large batch jobs.
- **"Procedures are faster, because they are compiled" is only half true.** The plan is made on the first call and then reused. The same happens with parameterized queries from an application.
- **Parameter sniffing** means that SQL Server makes the plan for the values of the first call, and reuses it for all others. Question 13.2 shows when this makes a procedure slow, and what helps.
- **A list of values is passed as a table-valued parameter,** which is a parameter that is a table. First create a table type with `CREATE TYPE`, and then use it for a `READONLY` parameter.
- **Don't start the name with `sp_`.** SQL Server then looks in the `master` database first.
- **A procedure can call other procedures,** up to 32 levels deep, and it can call itself.

**Remember:**

- A stored procedure is saved T-SQL with parameters. It returns result sets, `OUTPUT` parameters and one `RETURN` number.
- Never add input to the text of a query. Use parameters, and `sp_executesql` for dynamic SQL.
- Parameter sniffing means that the plan of the first call is reused for other values. If the values differ a lot, the procedure can be slow for some of them.
- Write `SET NOCOUNT ON` at the beginning, and don't use the prefix `sp_`, because SQL Server then looks in `master` first.
- Pass a list of values as a table-valued parameter.

**Questions to try:**

- [13.1 How do you pass a list of order IDs to a procedure?](#answer-13-1)
- [13.2 A procedure is usually fast, but sometimes it is very slow. Why?](#answer-13-2)

## 14. Functions and views

A procedure can't be used inside a `SELECT`, and sometimes we need exactly that. Ten of our queries add 20 percent tax and round the result. When the tax changes, somebody has to find all ten. A **function** gives the calculation a name:

```sql
CREATE OR ALTER FUNCTION dbo.WithTax (@Amount int)
RETURNS decimal(9, 2)
AS
BEGIN
    RETURN ROUND(@Amount * 1.2, 2);
END;
GO

SELECT OrderId, Amount, dbo.WithTax(Amount) AS WithTax
FROM   Orders
WHERE  CustomerId = 1;
```

```text
OrderId  Amount  WithTax
-------  ------  -------
    101     120   144.00
    103      40    48.00
    106      60    72.00
```

This is a **scalar function**: it returns one value.

### A function that returns a table

Now the support team wants the newest orders of each customer in several reports. The result of a procedure can't be joined. A **table-valued function** returns a table, and we can use it like one:

```sql
CREATE OR ALTER FUNCTION dbo.NewestOrders (@CustomerId int, @Count int)
RETURNS TABLE
AS
RETURN
    SELECT   TOP (@Count) OrderId, OrderDate, Amount
    FROM     Orders
    WHERE    CustomerId = @CustomerId
    ORDER BY OrderDate DESC, OrderId DESC;
GO

SELECT      c.Name, n.OrderId, n.Amount
FROM        Customers AS c
CROSS APPLY dbo.NewestOrders(c.CustomerId, 1) AS n;
```

```text
Name  OrderId  Amount
----  -------  ------
Ann       106      60
Bob       105      80
Cara      104     190
```

| Kind of function | What it is | Speed |
| --- | --- | --- |
| Scalar | Returns one value | Often slow, because it runs once for each row. Since version 2019, SQL Server can build many of them into the query |
| Inline table-valued | One `SELECT` that returns a table | Good: SQL Server puts the `SELECT` into your query, as with a view |
| Multi-statement table-valued | Fills a table variable in several steps, and returns it | Often slow, because SQL Server knows little about the result |

So prefer the inline form, like `NewestOrders`. `WithTax` can be written in this way, too: it returns a table with one column, and you call it with `CROSS APPLY`.

### Views

The marketing team should see only the customers in Berlin. A **view** is a saved `SELECT` with a name. It stores no rows: each time you read it, SQL Server runs the query behind it. Use it to hide a complicated join, or to show a user only some columns and rows. Unlike a function, it can't take parameters. Here somebody tries to move Ann to Paris through the view:

```sql
CREATE OR ALTER VIEW dbo.BerlinCustomers
AS
SELECT CustomerId, Name, City
FROM   dbo.Customers
WHERE  City = 'Berlin'
WITH CHECK OPTION;
GO

UPDATE dbo.BerlinCustomers SET City = 'Paris' WHERE Name = 'Ann';
```

```text
Msg 550, Level 16, State 1
The attempted insert or update failed because the target view either specifies
WITH CHECK OPTION or spans a view that specifies WITH CHECK OPTION and one or more
rows resulting from the operation did not qualify under the CHECK OPTION
constraint.
The statement has been terminated.
```

You can change data through a view if the change concerns the columns of one table, and if the view has no `GROUP BY` or `DISTINCT`. `WITH CHECK OPTION` refuses a change that would make the row disappear from the view.

### Procedure or function?

| Question | Stored procedure | Function |
| --- | --- | --- |
| How do you call it? | `EXEC` | Inside a query |
| Can it change data? | Yes | No |
| What does it return? | Any number of result sets, `OUTPUT` parameters, one number | One value or one table |
| Can it use transactions and `TRY ... CATCH`? | Yes | No |
| Can it call the other one? | Yes, it can use functions | No, it can't run procedures |

In short: a procedure **does** something, such as placing an order. A function **calculates** something that you use in a query.

### What you must know about functions

- **A function can't change data.** `INSERT`, `UPDATE` and `DELETE` work only on its own table variables. SQL Server refuses even to create such a function. A function also can't use temp tables, `TRY ... CATCH` or dynamic SQL, and it can't call a procedure.
- **A function in `WHERE` can make a query slow.** With `WHERE dbo.WithTax(Amount) > 100`, SQL Server has to calculate the value for every row and can't search in an index.
- **A normal view stores no rows, and an indexed view stores its result.** An indexed view needs `WITH SCHEMABINDING`, which forbids changes to the tables that would break it, and a unique clustered index, which stores its rows.
- **`ORDER BY` isn't allowed in a view** without `TOP`, `OFFSET` or similar. Sort in the query that reads the view.
- **Views on views on views** are hard to understand and to tune. One level is usually enough.

**Remember:**

- A scalar function returns one value and is often slow. An inline table-valued function returns a table and is usually as good as a normal query.
- A function can't change data, and a procedure can. A function is used inside a query, and a procedure is called with `EXEC`.
- A view is a saved query and stores no rows. Only an indexed view stores its result.
- `WITH CHECK OPTION` refuses a change that would make the row disappear from the view.

**Questions to try:**

- [14.1 The function `WithTax` is slow for many rows. Write it as an inline function.](#answer-14-1)
- [14.2 Does a view make a query faster?](#answer-14-2)

## 15. Errors and transactions

Now we write the most important code of the shop: it places an order. It has two steps: insert the order, and reduce the stock. Cara orders five monitors, but only two are in stock. The table has a rule that the stock can't be negative, so the second step fails:

```sql
INSERT INTO Orders (OrderId, CustomerId, OrderDate, Amount)
VALUES (107, 3, '2026-01-13', 750);
UPDATE Products SET Stock = Stock - 5 WHERE Name = 'Monitor';
GO
SELECT COUNT(*) AS OrderExists FROM Orders WHERE OrderId = 107;
```

```text
Msg 547, Level 16, State 1
The UPDATE statement conflicted with the CHECK constraint "StockNotNegative". The
conflict occurred in database "Shop", table "dbo.Products", column 'Stock'.
The statement has been terminated.

OrderExists
-----------
          1
```

The update was refused, but the order is there. Each statement is saved on its own, and SQL Server even goes on after many errors. We need both steps, or none.

### All or nothing: transactions and TRY ... CATCH

A **transaction** groups several statements: `COMMIT` saves all of them, and `ROLLBACK` undoes all. `TRY ... CATCH` takes care of the error. This is the usual pattern:

```sql
CREATE OR ALTER PROCEDURE dbo.PlaceOrder
    @OrderId int, @CustomerId int, @ProductId int, @Quantity int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO Orders (OrderId, CustomerId, OrderDate, Amount)
        SELECT @OrderId, @CustomerId, '2026-01-13', Price * @Quantity
        FROM   Products
        WHERE  ProductId = @ProductId;

        UPDATE Products
        SET    Stock = Stock - @Quantity
        WHERE  ProductId = @ProductId;

        IF @@ROWCOUNT = 0
            THROW 50001, 'Product not found.', 1;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
```

Cara tries it again with this procedure:

```sql
EXEC dbo.PlaceOrder @OrderId = 108, @CustomerId = 3, @ProductId = 3, @Quantity = 5;
GO
SELECT COUNT(*) AS OrderExists FROM Orders WHERE OrderId = 108;
```

```text
Msg 547, Level 16, State 1, Procedure dbo.PlaceOrder
The UPDATE statement conflicted with the CHECK constraint "StockNotNegative". The
conflict occurred in database "Shop", table "dbo.Products", column 'Stock'.

OrderExists
-----------
          0
```

1. If all goes well, `COMMIT` saves both steps.
2. An unknown product isn't an error for SQL Server: both statements change 0 rows, and the caller would see success. So we check `@@ROWCOUNT` and throw an error ourselves.
3. After an error, SQL Server jumps to `CATCH`, and the rest of the `TRY` block is skipped. The transaction is still open. `@@TRANCOUNT` is the number of open transactions, and `ROLLBACK` undoes everything.
4. `THROW` sends the same error on to the caller. Without it, the application believes that the order was placed.

### What you must know about errors

- **Why `SET XACT_ABORT ON` if `CATCH` rolls back, too?** Because `CATCH` doesn't always run. If the application stops waiting after a timeout, the code simply ends, and the transaction would stay open and keep its locks. With `XACT_ABORT`, SQL Server rolls it back. Without `TRY ... CATCH`, it also rolls back after nearly every error. Inside `TRY`, the error doesn't roll back at once. The transaction can't be committed any more, so `CATCH` must run `ROLLBACK`.
- **`THROW` or `RAISERROR`?** `THROW` is newer. Without parameters, it sends the original error with its number. `RAISERROR` creates a new message, and `XACT_ABORT` ignores it. The statement before `THROW` must end with a semicolon.
- **In `CATCH`, functions describe the error:** `ERROR_MESSAGE()`, `ERROR_NUMBER()`, `ERROR_LINE()` and `ERROR_PROCEDURE()`. The old `@@ERROR` must be read directly after each statement, because the next one resets it.
- **`CATCH` doesn't see everything.** It misses syntax errors. It also misses the error for a table that doesn't exist, if that statement is in the same procedure as the `CATCH`. It also doesn't run if the connection is broken or the client gives up waiting.
- **Write to the error log after `ROLLBACK`.** If you do it before, the entry is undone with the rest.
- **SQL Server has no real nested transactions.** The inner `COMMIT` saves nothing, and a `ROLLBACK` undoes everything, also the work of the caller. To undo only a part, set a savepoint with `SAVE TRANSACTION`.
- **Keep transactions short.** The rows stay locked until the end, so don't call a web service and don't wait for a user inside a transaction.
- **What does ACID mean?** **Atomic:** all steps or none. **Consistent:** the rules of the tables hold before and after. **Isolated:** transactions that run at the same time don't disturb each other. How strict this is depends on a setting, the isolation level. **Durable:** after `COMMIT`, the data survives a crash.

**Remember:**

- A transaction makes several statements one unit: all are saved, or none.
- The pattern is `SET XACT_ABORT ON`, `BEGIN TRY`, `BEGIN TRANSACTION`, the work, `COMMIT`. In `CATCH`: `ROLLBACK` if `@@TRANCOUNT > 0`, then `THROW`.
- Without `THROW`, the caller doesn't learn about the error.
- `CATCH` doesn't run after a client timeout. `XACT_ABORT` makes sure that the transaction is rolled back.
- If transactions are nested, the inner `COMMIT` saves nothing, and a `ROLLBACK` without a savepoint undoes everything.

**Questions to try:**

- [15.1 A procedure with a transaction calls another one with its own transaction. What does the inner `COMMIT` save?](#answer-15-1)
- [15.2 An order is missing, but the application saw no error. What is probably wrong?](#answer-15-2)

## 16. Triggers

The manager asks: "Who changed the price of the keyboard?" Nobody knows. Prices change through the website, an import job, and sometimes by hand. We want to record every change, whoever makes it. A **trigger** is code that SQL Server runs automatically when a table is changed. Inside it, `deleted` contains the old rows and `inserted` the new ones. Some lists call them "magic tables".

### A trigger runs once for each statement

This first version reads the new values into variables. **Before you read on:** what happens if one `UPDATE` changes two products?

```sql
CREATE TABLE PriceLog (ProductId int, OldPrice int, NewPrice int,
                       ChangedBy sysname DEFAULT ORIGINAL_LOGIN(),
                       ChangedAt datetime2(0) DEFAULT SYSUTCDATETIME());
GO
CREATE OR ALTER TRIGGER dbo.LogPrice ON Products AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Id int, @Old int, @New int;

    SELECT @Id = i.ProductId, @Old = d.Price, @New = i.Price
    FROM   inserted AS i JOIN deleted AS d ON d.ProductId = i.ProductId;

    INSERT INTO PriceLog (ProductId, OldPrice, NewPrice) VALUES (@Id, @Old, @New);
END;
GO

UPDATE Products SET Price = Price + 5 WHERE ProductId IN (1, 2);
SELECT ProductId, OldPrice, NewPrice FROM PriceLog;
```

```text
ProductId  OldPrice  NewPrice
---------  --------  --------
        1        40        45
```

Two prices changed, and only one is in the log. **A trigger runs once for each statement, and not once for each row.** `inserted` contains both products, but a variable holds only one value. So we work with all rows at once:

```sql
CREATE OR ALTER TRIGGER dbo.LogPrice ON Products AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO PriceLog (ProductId, OldPrice, NewPrice)
    SELECT i.ProductId, d.Price, i.Price
    FROM   inserted AS i
    JOIN   deleted  AS d ON d.ProductId = i.ProductId
    WHERE  i.Price <> d.Price;
END;
GO

DELETE FROM PriceLog;
UPDATE Products SET Price = Price + 5 WHERE ProductId IN (1, 2);
SELECT ProductId, OldPrice, NewPrice FROM PriceLog ORDER BY ProductId;
```

```text
ProductId  OldPrice  NewPrice
---------  --------  --------
        1        45        50
        2        25        30
```

The old price is 45 now, because the first `UPDATE` really changed it. Only the log was incomplete.

The `WHERE` line of the trigger leaves out updates that didn't change the price, for example a change of the stock. The user and the time come from the default values of the table `PriceLog`. If the whole website uses one login, the application can store the real user with `sp_set_session_context`, and the trigger reads the name with `SESSION_CONTEXT`.

### What you must know about triggers

- **`AFTER` or `INSTEAD OF`?** An `AFTER` trigger runs after the change, when the constraints have already been checked. An `INSTEAD OF` trigger replaces the change: your code decides what happens. It is also possible on a view.
- **A trigger is a part of the transaction.** If it fails or runs `ROLLBACK`, the original change is undone, too. If it is slow, every change to the table is slow.
- **A trigger runs even if no row was changed.** Then `inserted` and `deleted` are empty. It also runs when a `MERGE` changes the table.
- **`TRUNCATE TABLE` doesn't run a `DELETE` trigger,** and a bulk import skips triggers unless you ask for them.
- **EF Core must know about triggers.** Since EF Core 7, saving fails on a table with a trigger, because EF Core uses `OUTPUT`. Tell it with `ToTable(t => t.HasTrigger("LogPrice"))`.
- **When should you avoid them?** Triggers are easy to forget: you read the `UPDATE`, and something else happens as well. Don't put business logic or calls to other systems into them.
- **What are the alternatives?** A constraint for simple rules, `OUTPUT` if all changes go through one procedure, and a temporal table if you want the full history. SQL Server then keeps all old versions of the rows itself.

**Remember:**

- A trigger runs once for each statement. `inserted` and `deleted` can contain many rows, or none.
- It is a part of the transaction. An error in the trigger undoes the change.
- `AFTER` runs after the change, and `INSTEAD OF` replaces it.
- Use triggers rarely, because nobody sees them in the code. For a history of changes, a temporal table is often better.

**Questions to try:**

- [16.1 How do you stop somebody from deleting customers?](#answer-16-1)
- [16.2 The trigger should also record deleted products. What do you have to write?](#answer-16-2)

## 17. Cursors and loops

The last request of the manager is a pleasant one: everybody who earns less than 5000 gets 10 percent more. A developer who knows C# thinks of a loop: read an employee, calculate, save, next one. A **cursor** does this in T-SQL. `@@FETCH_STATUS` is 0 as long as `FETCH` finds a row:

```sql
DECLARE @Id int;
DECLARE LowSalaries CURSOR LOCAL FAST_FORWARD FOR
    SELECT EmployeeId FROM Employees WHERE Salary < 5000;

OPEN LowSalaries;
FETCH NEXT FROM LowSalaries INTO @Id;

WHILE @@FETCH_STATUS = 0
BEGIN
    UPDATE Employees SET Salary = Salary * 1.1 WHERE EmployeeId = @Id;
    FETCH NEXT FROM LowSalaries INTO @Id;
END;

CLOSE LowSalaries;
DEALLOCATE LowSalaries;

SELECT Name, Salary FROM Employees WHERE Salary < 5000;
```

```text
Name  Salary
----  ------
Mia     4400
Ned     3300
```

### One statement instead of a loop

The cursor works, but it needs one `UPDATE` for each employee. SQL is made for sets of rows, so one statement does the same:

```sql
UPDATE Employees
SET    Salary = Salary * 1.1
WHERE  Salary < 5000;

SELECT Name, Salary FROM Employees WHERE Salary < 5000;
```

```text
Name  Salary
----  ------
Mia     4840
Ned     3630
```

The salaries grew again, because we ran both versions. This is called **set-based** thinking: describe which rows should change and how, and let SQL Server do the rest. It is shorter and, for many rows, usually much faster.

### What you must know about cursors

- **When is a cursor right?** When the work can only be done one row at a time, such as calling a procedure for each customer, or running a maintenance command for each database.
- **What replaces a cursor?** An `UPDATE` with `CASE` or a join for changes, window functions for running totals and comparisons with the previous row, and a recursive CTE for hierarchies.
- **`LOCAL FAST_FORWARD` is the usual choice.** `FAST_FORWARD` only reads forward and is faster than the default. `LOCAL` means that only this procedure sees the cursor.
- **A `WHILE` loop isn't better by itself.** If it handles one row at a time, it has the same problem. A loop that handles thousands of rows in each step is something else, such as the `DELETE` in question 11.1.
- **Always `CLOSE` and `DEALLOCATE`.** `CLOSE` ends the reading, and `DEALLOCATE` removes the cursor.

**Remember:**

- A cursor handles one row at a time. One statement for all rows is shorter and usually much faster.
- Use a cursor only if something must run for each single row, such as a procedure.
- A `WHILE` loop with one row in each step is just as slow as a cursor.
- The steps are `DECLARE`, `OPEN`, `FETCH`, `CLOSE` and `DEALLOCATE`.

**Questions to try:**

- [17.1 A slow report uses a cursor for running totals. What do you do?](#answer-17-1)

## 18. Answers

Try each question before you read its answer. Every answer was run on fresh data, so run the script from "Before you start" again after an answer that changes something.

#### <a id="answer-1-1"></a>1.1 Which customers have more than one order?

`HAVING` filters the groups, because the number of orders is known only after `GROUP BY`:

```sql
SELECT   CustomerId, COUNT(*) AS Orders, MAX(Amount) AS HighestAmount
FROM     Orders
GROUP BY CustomerId
HAVING   COUNT(*) > 1;
```

```text
CustomerId  Orders  HighestAmount
----------  ------  -------------
         1       3            120
         2       2             80
```

#### <a id="answer-1-2"></a>1.2 Which customers have at least two orders of 60 or more?

We need both filters. `WHERE` keeps the orders of 60 or more, and `HAVING` counts what is left:

```sql
SELECT   CustomerId, COUNT(*) AS LargeOrders
FROM     Orders
WHERE    Amount >= 60
GROUP BY CustomerId
HAVING   COUNT(*) >= 2;
```

```text
CustomerId  LargeOrders
----------  -----------
         1            2
         2            2
```

Ann has three orders, but the one of 40 doesn't count.

#### <a id="answer-1-3"></a>1.3 Why does GROUP BY OrderYear fail?

`GROUP BY` runs before `SELECT`, so it doesn't know the alias: "Invalid column name 'OrderYear'". Repeat the calculation. `ORDER BY` may use the alias:

```sql
SELECT   YEAR(OrderDate) AS OrderYear, COUNT(*) AS Orders
FROM     Orders
GROUP BY YEAR(OrderDate)
ORDER BY OrderYear;
```

```text
OrderYear  Orders
---------  ------
     2026       6
```

#### <a id="answer-2-1"></a>2.1 Write a query that returns any page

`OFFSET` and `FETCH` accept variables and calculations:

```sql
DECLARE @Page int = 3, @PageSize int = 2;

SELECT   OrderId, OrderDate, Amount
FROM     Orders
ORDER BY OrderDate DESC, OrderId DESC
OFFSET   (@Page - 1) * @PageSize ROWS
FETCH    NEXT @PageSize ROWS ONLY;
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    102  2026-01-05      80
    101  2026-01-05     120
```

#### <a id="answer-2-2"></a>2.2 What is the second highest salary?

Skip one salary and take the next. Ivy and Jon both earn 9000, so we need `DISTINCT`, or the second row is 9000 again:

```sql
SELECT   DISTINCT Salary
FROM     Employees
ORDER BY Salary DESC
OFFSET   1 ROWS FETCH NEXT 1 ROWS ONLY;
```

```text
Salary
------
  6000
```

For the Nth highest, skip N minus 1 rows. If there is no such salary, the query returns no row. Chapter 5 solves it with `ROW_NUMBER` and `DENSE_RANK`.

#### <a id="answer-2-3"></a>2.3 Who earns the highest salary?

`TOP (1)` returns only one person. With `WITH TIES`, it also returns the rows that have the same value as the last one:

```sql
SELECT   TOP (1) WITH TIES Name, Salary
FROM     Employees
ORDER BY Salary DESC;
```

```text
Name  Salary
----  ------
Ivy     9000
Jon     9000
```

#### <a id="answer-2-4"></a>2.4 Page 10,000 is very slow. What do you do?

SQL Server reads and skips all rows before that page. The alternative is **keyset paging**: the application remembers the last row of the page, and asks for the rows after it. Page 1 ended with order 105 of 9 January:

```sql
SELECT   TOP (2) OrderId, OrderDate, Amount
FROM     Orders
WHERE    OrderDate < '2026-01-09'
   OR    (OrderDate = '2026-01-09' AND OrderId < 105)
ORDER BY OrderDate DESC, OrderId DESC;
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    104  2026-01-08     190
    103  2026-01-06      40
```

With an index on the sort columns, every page is equally fast. In a test with 500,000 orders and such an index, `OFFSET 400000 ROWS` read 846 pages of 8 KB, and this query read 6 for the same rows. The price is that the user can only go to the next or the previous page, and not jump to page 50.

#### <a id="answer-3-1"></a>3.1 Which customers have never ordered anything?

Keep all customers with a `LEFT JOIN`, and then take those without a partner:

```sql
SELECT    c.Name
FROM      Customers AS c
LEFT JOIN Orders    AS o ON o.CustomerId = c.CustomerId
WHERE     o.OrderId IS NULL;
```

```text
Name
----
Dan
```

Check a column that is never `NULL` in a real order, such as the primary key. `NOT EXISTS` from chapter 7 gives the same result.

#### <a id="answer-3-2"></a>3.2 Which employees earn more than their manager?

A self join puts each employee next to the manager, and `WHERE` compares the two salaries:

```sql
SELECT e.Name, e.Salary, m.Name AS Manager, m.Salary AS ManagerSalary
FROM   Employees AS e
JOIN   Employees AS m ON m.EmployeeId = e.ManagerId
WHERE  e.Salary > m.Salary;
```

```text
Name  Salary  Manager  ManagerSalary
----  ------  -------  -------------
Mia     4000  Ned               3000
```

#### <a id="answer-3-3"></a>3.3 Why is the total too high?

The orders add up to 570, but the query says something else:

```sql
SELECT SUM(o.Amount) AS Total, SUM(ol.Quantity) AS Products
FROM   Orders     AS o
JOIN   OrderLines AS ol ON ol.OrderId = o.OrderId;
```

```text
Total  Products
-----  --------
  940        16
```

An order with two lines appears twice after the join, so its amount is added twice. Add up the lines of each order first, and then join one row with one row:

```sql
SELECT SUM(o.Amount) AS Total, SUM(l.Products) AS Products
FROM   Orders AS o
JOIN   (SELECT   OrderId, SUM(Quantity) AS Products
        FROM     OrderLines
        GROUP BY OrderId) AS l ON l.OrderId = o.OrderId;
```

```text
Total  Products
-----  --------
  570        16
```

#### <a id="answer-4-1"></a>4.1 How many orders does each customer have?

Dan should appear with 0, so we need a `LEFT JOIN`, and `COUNT` of a column of the order. `COUNT(*)` would return 1 for Dan, because his row exists, even without an order:

```sql
SELECT    c.Name, COUNT(o.OrderId) AS Orders
FROM      Customers AS c
LEFT JOIN Orders    AS o ON o.CustomerId = c.CustomerId
GROUP BY  c.CustomerId, c.Name;
```

```text
Name  Orders
----  ------
Ann        3
Bob        2
Cara       1
Dan        0
```

#### <a id="answer-4-2"></a>4.2 What is the average of 10, 20 and NULL?

`AVG` skips the `NULL` and divides by 2. If a missing value should count as zero, replace it first:

```sql
SELECT AVG(Points)              AS SkipsNull,
       AVG(COALESCE(Points, 0)) AS NullAsZero
FROM   (VALUES (10), (20), (NULL)) AS v (Points);
```

```text
SkipsNull  NullAsZero
---------  ----------
       15          10
```

#### <a id="answer-5-1"></a>5.1 The two highest salaries of each department

Equal salaries must share a number, so we need `DENSE_RANK`, and `PARTITION BY` starts again for each department:

```sql
WITH Ranked AS (
    SELECT Department, Name, Salary,
           DENSE_RANK() OVER (PARTITION BY Department
                              ORDER BY Salary DESC) AS SalaryRank
    FROM   Employees
)
SELECT Department, Name, Salary
FROM   Ranked
WHERE  SalaryRank <= 2;
```

```text
Department  Name  Salary
----------  ----  ------
IT          Ivy     9000
IT          Jon     9000
IT          Kim     6000
Sales       Leo     5000
Sales       Mia     4000
```

Compare it with the top two from chapter 5. IT now has three people, because Ivy and Jon share the highest salary, and Kim earns the second highest.

#### <a id="answer-5-2"></a>5.2 The second highest salary without a window function

Take the highest salary below the maximum:

```sql
SELECT MAX(Salary) AS SecondHighest
FROM   Employees
WHERE  Salary < (SELECT MAX(Salary) FROM Employees);
```

```text
SecondHighest
-------------
         6000
```

If all salaries are equal, this returns `NULL`, and the solution with `OFFSET` (2.2) returns no row.

#### <a id="answer-5-3"></a>5.3 The first order of each customer, with its amount

It is the query for the newest order, with the opposite sort:

```sql
WITH Numbered AS (
    SELECT CustomerId, OrderId, OrderDate, Amount,
           ROW_NUMBER() OVER (PARTITION BY CustomerId
                              ORDER BY OrderDate, OrderId) AS RowNo
    FROM   Orders
)
SELECT CustomerId, OrderId, OrderDate, Amount
FROM   Numbered
WHERE  RowNo = 1;
```

```text
CustomerId  OrderId  OrderDate   Amount
----------  -------  ----------  ------
         1      101  2026-01-05     120
         2      102  2026-01-05      80
         3      104  2026-01-08     190
```

#### <a id="answer-6-1"></a>6.1 The average of the last three orders

The frame starts two rows before the current one. This is called a **moving average**:

```sql
SELECT OrderId, Amount,
       CAST(AVG(1.0 * Amount) OVER (ORDER BY OrderDate, OrderId
                 ROWS BETWEEN 2 PRECEDING AND CURRENT ROW)
            AS decimal(5, 1)) AS LastThree
FROM   Orders;
```

```text
OrderId  Amount  LastThree
-------  ------  ---------
    101     120      120.0
    102      80      100.0
    103      40       80.0
    104     190      103.3
    105      80      103.3
    106      60      110.0
```

The first two rows have fewer than three orders, so they show the average of what is there. "The last seven days" is a different question: a day without an order has no row, so seven rows aren't seven days. First make a list with every day, as answer 8.1 shows.

#### <a id="answer-6-2"></a>6.2 How many days in a row did a customer log in?

This is called "gaps and islands": an island is a series without a gap. The trick is to number the days of each customer, and to subtract the number from the date. As long as the days follow each other, both grow by one, and the difference stays the same:

```sql
SELECT CustomerId, LoginDate,
       ROW_NUMBER() OVER (PARTITION BY CustomerId ORDER BY LoginDate) AS RowNo,
       DATEADD(day, -ROW_NUMBER() OVER (PARTITION BY CustomerId
                                        ORDER BY LoginDate),
               LoginDate) AS Island
FROM   Logins;
```

```text
CustomerId  LoginDate   RowNo  Island
----------  ----------  -----  ----------
         1  2026-01-01      1  2025-12-31
         1  2026-01-02      2  2025-12-31
         1  2026-01-03      3  2025-12-31
         1  2026-01-05      4  2026-01-01
         1  2026-01-06      5  2026-01-01
         2  2026-01-02      1  2026-01-01
         2  2026-01-04      2  2026-01-02
```

After the gap on 4 January, the last column changes. The date in it has no meaning of its own. It only marks a series. So we group by the customer and this date, and each group is one series:

```sql
WITH Numbered AS (
    SELECT CustomerId, LoginDate,
           DATEADD(day, -ROW_NUMBER() OVER (PARTITION BY CustomerId
                                            ORDER BY LoginDate),
                   LoginDate) AS Island
    FROM   Logins
)
SELECT   CustomerId, MIN(LoginDate) AS FirstDay, MAX(LoginDate) AS LastDay,
         COUNT(*) AS Days
FROM     Numbered
GROUP BY CustomerId, Island
ORDER BY CustomerId, FirstDay;
```

```text
CustomerId  FirstDay    LastDay     Days
----------  ----------  ----------  ----
         1  2026-01-01  2026-01-03     3
         1  2026-01-05  2026-01-06     2
         2  2026-01-02  2026-01-02     1
         2  2026-01-04  2026-01-04     1
```

Add `HAVING COUNT(*) >= 3` for "at least three days in a row". If a customer can log in several times on one day, remove the duplicates first.

#### <a id="answer-6-3"></a>6.3 Which orders were larger than the previous one of the same customer?

`LAG` can't be used in `WHERE`, because it is calculated later, in `SELECT`. So we calculate it in a CTE and filter outside:

```sql
WITH WithPrevious AS (
    SELECT CustomerId, OrderId, Amount,
           LAG(Amount) OVER (PARTITION BY CustomerId
                             ORDER BY OrderDate, OrderId) AS PreviousAmount
    FROM   Orders
)
SELECT CustomerId, OrderId, Amount, PreviousAmount
FROM   WithPrevious
WHERE  Amount > PreviousAmount;
```

```text
CustomerId  OrderId  Amount  PreviousAmount
----------  -------  ------  --------------
         1      106      60              40
```

#### <a id="answer-7-1"></a>7.1 Does customer 1 have any orders?

A common first idea is `IF (SELECT COUNT(*) ...) > 0`. It may count a million rows, only to find out that there is one. `EXISTS` can stop at the first:

```sql
IF EXISTS (SELECT 1 FROM Orders WHERE CustomerId = 1)
    PRINT 'Customer 1 has orders';
ELSE
    PRINT 'Customer 1 has no orders';
```

```text
Customer 1 has orders
```

#### <a id="answer-7-2"></a>7.2 Which orders contain both a keyboard and a mouse?

`WHERE Name = 'Keyboard' AND Name = 'Mouse'` finds nothing, because one line can't be both. We keep the lines with one of the two products, and then the orders that have both:

```sql
SELECT   ol.OrderId
FROM     OrderLines AS ol
JOIN     Products   AS p ON p.ProductId = ol.ProductId
WHERE    p.Name IN ('Keyboard', 'Mouse')
GROUP BY ol.OrderId
HAVING   COUNT(DISTINCT p.ProductId) = 2;
```

```text
OrderId
-------
    101
    106
```

"Customers who bought **all** products" works in the same way: group by the customer, and compare the number of different products with `(SELECT COUNT(*) FROM Products)`.

#### <a id="answer-7-3"></a>7.3 Why does this query return all customers?

The table `Products` has no column `CustomerId`, and still there is no error:

```sql
SELECT Name
FROM   Customers
WHERE  CustomerId IN (SELECT CustomerId FROM Products);
```

```text
Name
----
Ann
Bob
Cara
Dan
```

SQL Server doesn't find `CustomerId` in `Products`, so it takes the one from the outer query. Then every customer is compared with their own ID, and that is always equal. Give every column in a subquery the name of its table. With `SELECT p.CustomerId FROM Products AS p`, you would get an error instead of a wrong result.

#### <a id="answer-8-1"></a>8.1 How many orders did we have on each day from 5 to 9 January?

`GROUP BY OrderDate` can't show a day without orders, because there is no row for it. First we need a list of all days, and then a `LEFT JOIN`. Since SQL Server 2022, `GENERATE_SERIES` returns the numbers for such a list:

```sql
WITH Days AS (
    SELECT DATEADD(day, value, CAST('2026-01-05' AS date)) AS OneDay
    FROM   GENERATE_SERIES(0, 4)
)
SELECT    d.OneDay, COUNT(o.OrderId) AS Orders
FROM      Days   AS d
LEFT JOIN Orders AS o ON o.OrderDate = d.OneDay
GROUP BY  d.OneDay
ORDER BY  d.OneDay;
```

```text
OneDay      Orders
----------  ------
2026-01-05       2
2026-01-06       1
2026-01-07       0
2026-01-08       1
2026-01-09       1
```

For only the missing days, add `HAVING COUNT(o.OrderId) = 0`. In older versions, a recursive CTE makes the list: start with the first day, and add one day until the last one is reached. Large systems often keep a table with all days, called a calendar table.

#### <a id="answer-8-2"></a>8.2 Who are all the managers above Mia?

Start with Mia, and go up. The join is the opposite of the one in chapter 8: the next row is the employee whose ID is the `ManagerId` of the row before:

```sql
WITH Managers AS (
    SELECT EmployeeId, Name, ManagerId, 0 AS StepsUp
    FROM   Employees
    WHERE  Name = 'Mia'

    UNION ALL

    SELECT e.EmployeeId, e.Name, e.ManagerId, m.StepsUp + 1
    FROM   Employees AS e
    JOIN   Managers  AS m ON e.EmployeeId = m.ManagerId
)
SELECT   Name, StepsUp
FROM     Managers
WHERE    StepsUp > 0
ORDER BY StepsUp;
```

```text
Name  StepsUp
----  -------
Ned         1
Leo         2
Ivy         3
```

#### <a id="answer-9-1"></a>9.1 Do two tables contain the same rows?

After copying data, we compare both directions with `EXCEPT`. The copy is a temp table, a table that exists only for our connection. One price in it is wrong:

```sql
SELECT ProductId, Price INTO #Copy FROM Products;
UPDATE #Copy SET Price = 25 WHERE ProductId = 2;

(SELECT 'only in Products' AS Found, ProductId, Price FROM Products
 EXCEPT
 SELECT 'only in Products', ProductId, Price FROM #Copy)
UNION ALL
(SELECT 'only in the copy', ProductId, Price FROM #Copy
 EXCEPT
 SELECT 'only in the copy', ProductId, Price FROM Products);
```

```text
Found             ProductId  Price
----------------  ---------  -----
only in Products          2     20
only in the copy          2     25
```

If the result is empty, the compared columns are the same. `EXCEPT` ignores repeats, so if rows can repeat, group by all columns and compare the `COUNT(*)` of each group.

#### <a id="answer-9-2"></a>9.2 Which customers have ordered, but never logged in?

`EXCEPT` finds the IDs, and a join adds the names:

```sql
SELECT c.Name
FROM   Customers AS c
JOIN  (SELECT CustomerId FROM Orders
       EXCEPT
       SELECT CustomerId FROM Logins) AS x ON x.CustomerId = c.CustomerId;
```

```text
Name
----
Cara
```

#### <a id="answer-10-1"></a>10.1 All orders and the large orders, in one query

A `CASE` inside `COUNT` counts only the rows for which it returns a value. Without `ELSE`, the other rows are `NULL`, and `COUNT` skips them:

```sql
SELECT   CustomerId, COUNT(*) AS Orders,
         COUNT(CASE WHEN Amount > 100 THEN 1 END) AS LargeOrders
FROM     Orders
GROUP BY CustomerId;
```

```text
CustomerId  Orders  LargeOrders
----------  ------  -----------
         1       3            1
         2       2            0
         3       1            1
```

#### <a id="answer-10-2"></a>10.2 Show all products of an order in one line

`STRING_AGG` joins the strings of a group. It is available since SQL Server 2017:

```sql
SELECT   ol.OrderId,
         STRING_AGG(p.Name, ', ') WITHIN GROUP (ORDER BY p.Name) AS Products
FROM     OrderLines AS ol
JOIN     Products   AS p ON p.ProductId = ol.ProductId
GROUP BY ol.OrderId;
```

```text
OrderId  Products
-------  -----------------
    101  Keyboard, Mouse
    102  Keyboard
    103  Mouse
    104  Keyboard, Monitor
    105  Mouse
    106  Keyboard, Mouse
```

Without `WITHIN GROUP`, the order of the names isn't guaranteed. In older code you will find `FOR XML PATH('')` for the same task. The opposite is `STRING_SPLIT`, which turns a string such as `'1,2,3'` into rows.

#### <a id="answer-11-1"></a>11.1 How do you delete ten million old rows from a table that is in use?

One large `DELETE` holds its locks for a long time, other users wait, and the transaction log grows. Delete small groups instead, and give the others a chance in between:

```sql
DECLARE @Rows int = 1;

WHILE @Rows > 0
BEGIN
    DELETE TOP (2) FROM Logins WHERE LoginDate < '2026-01-05';
    SET @Rows = @@ROWCOUNT;
    PRINT CONCAT(@Rows, ' rows deleted');
END;
```

```text
2 rows deleted
2 rows deleted
1 rows deleted
0 rows deleted
```

Each `DELETE` is saved on its own, so the others can work in between. If you put the whole loop into one transaction, you gain nothing. In production, the number is a few thousand, and an index on the date helps to find the rows. If you keep only a small part of the table, it can be faster to copy these rows into a new table. For tables that lose their old rows every month, partitions are the best plan, because a whole partition can be emptied at once.

#### <a id="answer-11-2"></a>11.2 Insert or update one row without MERGE

Update first. If no row was changed, insert it. `UPDLOCK` lets only one user at a time prepare a change of this row, and `SERIALIZABLE`, which is another name for `HOLDLOCK`, keeps the place locked until the transaction ends. `@@ROWCOUNT` is the number of rows that the last statement changed:

```sql
BEGIN TRANSACTION;
UPDATE Products WITH (UPDLOCK, SERIALIZABLE)
SET    Stock = Stock + 8
WHERE  ProductId = 6;

IF @@ROWCOUNT = 0
    INSERT INTO Products (ProductId, Name, Price, Stock)
    VALUES (6, 'Headset', 0, 8);
COMMIT;

SELECT Name, Stock FROM Products WHERE ProductId = 6;
```

```text
Name     Stock
-------  -----
Headset      8
```

#### <a id="answer-11-3"></a>11.3 Show that a TRUNCATE can be rolled back

We need a **transaction**, which is a group of statements that you save together with `COMMIT` or undo together with `ROLLBACK`:

```sql
BEGIN TRANSACTION;
TRUNCATE TABLE Logins;
SELECT COUNT(*) AS InsideTransaction FROM Logins;
ROLLBACK;
SELECT COUNT(*) AS AfterRollback FROM Logins;
```

```text
InsideTransaction
-----------------
                0

AfterRollback
-------------
            7
```

#### <a id="answer-11-4"></a>11.4 Swap two values in a column

A column contains only 'IT' and 'Sales', and they were mixed up. With two updates, everybody would end up in the same department. One update with `CASE` changes both at once:

```sql
UPDATE Employees
SET    Department = CASE Department WHEN 'IT' THEN 'Sales' ELSE 'IT' END;

SELECT Name, Department FROM Employees;
```

```text
Name  Department
----  ----------
Ivy   Sales
Jon   Sales
Kim   Sales
Leo   IT
Mia   IT
Ned   IT
```

#### <a id="answer-12-1"></a>12.1 What survives a rollback?

The change of the temp table is undone, and the row in the table variable stays:

```sql
CREATE TABLE #Log (Note varchar(20));
DECLARE @Log table (Note varchar(20));

BEGIN TRANSACTION;
INSERT INTO #Log VALUES ('temp table');
INSERT INTO @Log VALUES ('table variable');
ROLLBACK;

SELECT (SELECT COUNT(*) FROM #Log) AS TempTable,
       (SELECT COUNT(*) FROM @Log) AS TableVariable;
```

```text
TempTable  TableVariable
---------  -------------
        0              1
```

This is useful for error messages: collect them in a table variable, roll back, and then write them to the log.

#### <a id="answer-12-2"></a>12.2 Which customers spent more than the average customer?

The first statement calculates the totals and stores them. The second one reads them twice, once for the rows and once for the average:

```sql
SELECT   CustomerId, SUM(Amount) AS Total
INTO     #CustomerTotals
FROM     Orders
GROUP BY CustomerId;

SELECT CustomerId, Total
FROM   #CustomerTotals
WHERE  Total > (SELECT AVG(Total) FROM #CustomerTotals);
```

```text
CustomerId  Total
----------  -----
         1    220
```

In chapter 8, a CTE solved the same task in one statement. The temp table is better if the calculation is expensive, because it runs only once, or if more statements need the totals.

#### <a id="answer-13-1"></a>13.1 How do you pass a list of values to a procedure?

A string such as `'101,104'` works with `STRING_SPLIT`. For larger lists or several columns, use a **table-valued parameter**: a parameter that is a table. In .NET, you pass a `DataTable` or a list of `SqlDataRecord` objects:

```sql
CREATE TYPE dbo.IdList AS TABLE (Id int PRIMARY KEY);
GO
CREATE OR ALTER PROCEDURE dbo.GetOrdersByIds @Ids dbo.IdList READONLY
AS
    SELECT o.OrderId, o.Amount
    FROM   Orders AS o
    JOIN   @Ids   AS i ON i.Id = o.OrderId;
GO

DECLARE @Ids dbo.IdList;
INSERT INTO @Ids VALUES (101), (104);
EXEC dbo.GetOrdersByIds @Ids = @Ids;
```

```text
OrderId  Amount
-------  ------
    101     120
    104     190
```

`READONLY` is required: the procedure can read the list, but not change it.

#### <a id="answer-13-2"></a>13.2 A procedure is slow, but only sometimes. Why?

The usual reason is **parameter sniffing**. SQL Server makes the plan for the values of the first call, and reuses it. For a customer with 3 orders, it is fast to look up each one through an index. For a customer with 3 million, it is faster to read the whole table. So the plan of the first can be bad for the second.

Another typical sign is "it is fast in Management Studio". That program often uses other connection settings and therefore gets a plan of its own.

Common fixes are `OPTION (RECOMPILE)`, which makes a new plan for each call, or `OPTIMIZE FOR`, which names the value to plan for. Since version 2022, SQL Server can keep several plans for one query.

#### <a id="answer-14-1"></a>14.1 Write WithTax as an inline function

It returns a table with one row and one column, and `CROSS APPLY` calls it for each order:

```sql
CREATE OR ALTER FUNCTION dbo.WithTaxInline (@Amount int)
RETURNS TABLE
AS
RETURN SELECT CAST(@Amount * 1.2 AS decimal(9, 2)) AS WithTax;
GO

SELECT      o.OrderId, o.Amount, t.WithTax
FROM        Orders AS o
CROSS APPLY dbo.WithTaxInline(o.Amount) AS t
WHERE       o.CustomerId = 1;
```

```text
OrderId  Amount  WithTax
-------  ------  -------
    101     120   144.00
    103      40    48.00
    106      60    72.00
```

#### <a id="answer-14-2"></a>14.2 Does a view make a query faster?

A normal view doesn't. It is only a name for the query, and SQL Server runs this query each time. An **indexed view** stores its result, so reading becomes fast, but every change to the tables must update it, too. In editions below Enterprise, read it with `WITH (NOEXPAND)`, or the stored result may not be used.

#### <a id="answer-15-1"></a>15.1 What does COMMIT do inside a nested transaction?

Many people expect that an inner `COMMIT` already saves something. We count the open transactions:

```sql
BEGIN TRANSACTION;
    UPDATE Products SET Price = 1 WHERE ProductId = 1;
    BEGIN TRANSACTION;
        SELECT @@TRANCOUNT AS OpenTransactions;
    COMMIT;
    SELECT @@TRANCOUNT AS AfterInnerCommit;
ROLLBACK;
SELECT @@TRANCOUNT AS AfterRollback, Price FROM Products WHERE ProductId = 1;
```

```text
OpenTransactions
----------------
               2

AfterInnerCommit
----------------
               1

AfterRollback  Price
-------------  -----
            0     40
```

SQL Server has no real nested transactions. The inner `COMMIT` only reduces the counter and saves nothing. A `ROLLBACK` undoes everything back to the outermost `BEGIN`, wherever it is, and also the transaction of the caller. To undo only a part, set a savepoint with `SAVE TRANSACTION Mark1` and go back with `ROLLBACK TRANSACTION Mark1`.

#### <a id="answer-15-2"></a>15.2 The order is missing, but the application saw no error

Look at the `CATCH` block. Probably it rolls back and then ends without `THROW`. For the caller, the procedure ended normally. `CATCH` has to roll back and then send the error on:

```sql
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
```

#### <a id="answer-16-1"></a>16.1 How do you stop somebody from deleting customers?

An `INSTEAD OF` trigger can refuse the change:

```sql
CREATE OR ALTER TRIGGER dbo.KeepCustomers ON Customers INSTEAD OF DELETE
AS
    THROW 50001, 'Customers are never deleted.', 1;
GO

DELETE FROM Customers WHERE Name = 'Dan';
GO
SELECT COUNT(*) AS Customers FROM Customers;
```

```text
Msg 50001, Level 16, State 1, Procedure KeepCustomers
Customers are never deleted.

Customers
---------
        4
```

In a real system, first take away the right to delete with `DENY DELETE`, because a permission is easier to find than a trigger.

#### <a id="answer-16-2"></a>16.2 Record deleted products

A trigger can react to several kinds of changes: `AFTER UPDATE, DELETE`. After a `DELETE`, the old rows are in `deleted`, and `inserted` is empty. So we start with `deleted` and use a `LEFT JOIN`. The new price of a deleted product is `NULL`:

```sql
CREATE TABLE PriceLog (ProductId int, OldPrice int, NewPrice int);
GO
CREATE OR ALTER TRIGGER dbo.LogPrice ON Products AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO PriceLog (ProductId, OldPrice, NewPrice)
    SELECT    d.ProductId, d.Price, i.Price
    FROM      deleted  AS d
    LEFT JOIN inserted AS i ON i.ProductId = d.ProductId
    WHERE     i.Price <> d.Price OR i.ProductId IS NULL;
END;
GO

UPDATE Products SET Price = 45 WHERE ProductId = 1;
DELETE FROM Products WHERE ProductId = 4;
SELECT ProductId, OldPrice, NewPrice FROM PriceLog;
```

```text
ProductId  OldPrice  NewPrice
---------  --------  --------
        1        40        45
        4        10      NULL
```

#### <a id="answer-17-1"></a>17.1 A slow report uses a cursor for running totals. What do you do?

First I would check that the result can be expressed for all rows at once. A running total is a window function, so `SUM(Amount) OVER (ORDER BY OrderDate, OrderId ROWS UNBOUNDED PRECEDING)` replaces the whole loop. Then I would run both versions on the same data and compare the results with `EXCEPT`, because the old code may contain a special case that nobody remembers.

## 19. More questions, in short

#### Queries

- **How do you find duplicates?** Group by the columns that must be unique, and keep the groups with more than one row: `GROUP BY Email HAVING COUNT(*) > 1`.
- **How do you get the total for each month?** `GROUP BY DATETRUNC(month, OrderDate)`, which turns each date into the first day of its month. Before SQL Server 2022, use `GROUP BY YEAR(OrderDate), MONTH(OrderDate)`. Never group by the month alone, or January of all years is added together.
- **`DISTINCT` or `GROUP BY`?** Without an aggregate, both return the same rows. Use `DISTINCT` to remove repeats, and `GROUP BY` if you calculate something for each group.
- **Why shouldn't you write `SELECT *` in production code?** It reads and sends columns that nobody needs, often can't be answered from an index alone, and can break code when somebody adds a column.
- **What is a sargable condition?** One that can search in an index. `WHERE YEAR(OrderDate) = 2026` isn't sargable, because the function must run for every row. Write `OrderDate >= '2026-01-01' AND OrderDate < '2027-01-01'`.
- **What is wrong with `BETWEEN` for dates with a time?** `BETWEEN '2026-01-01' AND '2026-01-31'` ends at midnight at the beginning of 31 January, so most of the last day is missing. Use `>=` and `<` with the next day.
- **What does `WITH (NOLOCK)` do?** The query doesn't wait for other users' changes, but it can read data that is later rolled back, and it can miss rows or read them twice. It isn't a general cure for slow queries.
- **How do you calculate the median?** With `PERCENTILE_CONT(0.5) WITHIN GROUP (ORDER BY Salary) OVER ()`. It returns the middle value on every row, so add `DISTINCT` or `TOP (1)`.
- **What does `NTILE(4)` do?** It divides the rows into four groups of nearly equal size, for example to find the top quarter.

#### Data types and values

- **`char`, `varchar` or `nvarchar`?** `char(10)` always uses ten characters and fills up with spaces. `varchar` uses only what it needs. `nvarchar` stores Unicode, so it can hold all languages.
- **What is an implicit conversion, and why is it dangerous?** SQL Server compares two types by converting one of them. If a `varchar` column is compared with an `nvarchar` parameter, which .NET sends by default, the column may be converted, and an index can become useless. Use the type of the column for the parameter.
- **Why is `7 / 2` equal to 3?** Two whole numbers give a whole number. Write `7 / 2.0` or `CAST` one of them.
- **How do you convert text that may be wrong?** `TRY_CONVERT` or `TRY_CAST` returns `NULL` instead of an error.
- **`SET` or `SELECT` for a variable?** If the query finds no row, `SET @x = (SELECT ...)` sets the variable to `NULL`, and `SELECT @x = ...` keeps the old value. With several rows, `SET` fails, and `SELECT` keeps one of the values without an error.
- **`GETDATE()` or `SYSUTCDATETIME()`?** `GETDATE()` returns the local time of the server. For a system used in several countries, store UTC with `SYSUTCDATETIME()`.
- **Which type do you use for money?** `decimal` with fixed decimals. `float` stores approximate values, so sums can be slightly wrong.

#### Tables and rules

- **Primary key or unique constraint?** Both forbid repeated values. A table has one primary key, and it can't be `NULL`. It can have several unique constraints, and each allows one `NULL`.
- **Can a foreign key be `NULL`?** Yes, if the column allows it. Then there is no check for this row.
- **How do you store "only one active subscription for each user"?** With a unique index that covers only the active rows: `CREATE UNIQUE INDEX ... ON Subscriptions (UserId) WHERE IsActive = 1`. It also works when two requests arrive at the same moment, and a check in the application doesn't.
- **What is a temporal table?** A table for which SQL Server keeps the old versions of each row. With `FOR SYSTEM_TIME AS OF`, you can read the data as it was at an earlier time.
- **What is a sequence?** An object that gives out numbers, like an identity column, but not tied to one table. You can get the number before the insert.

#### What is new

- **What came with SQL Server 2022 for queries?** `GENERATE_SERIES`, `GREATEST` and `LEAST`, `DATETRUNC`, `IS DISTINCT FROM`, a `WINDOW` clause to define a window once, and `IGNORE NULLS` for `LAG`, `LEAD`, `FIRST_VALUE` and `LAST_VALUE`.
- **What came with SQL Server 2025 for queries?** Regular expressions, such as `REGEXP_LIKE`, a `json` data type, the aggregate `PRODUCT`, `||` to join strings, and `CURRENT_DATE`. For AI applications, there is a `vector` type. Some of the new functions also need the matching compatibility level of the database, 160 for 2022 and 170 for 2025.

#### Questions about your way of working

- **A query is slow. What do you do first?** I look at the actual execution plan and at how many rows are read compared with how many are returned. Then I check for a missing index, a condition that can't use an index, wrong row estimates, and joins that multiply rows. I change one thing at a time and measure again.
- **Would you put business logic into the database?** Rules that protect the data, such as keys and constraints, belong there. Logic that changes often is easier to test and to version in the application. For large batch jobs, the database is often better, because the data doesn't have to travel.
- **How do you review a query of a colleague?** I ask what one row of the result means, whether a join can multiply rows, what happens with `NULL`, whether the sort is unique, whether input is passed as parameters, and what happens with a hundred times more data.

## 20. Everything to remember

These are the bullets of all chapters, for the evening before the interview. If one of them surprises you, go back to its chapter.

#### How SQL Server executes a query

- The order is `FROM` and `JOIN`, `WHERE`, `GROUP BY`, `HAVING`, `SELECT`, `DISTINCT`, `ORDER BY`, `TOP` or `OFFSET`.
- An alias from `SELECT` can be used in `ORDER BY`, but not in `WHERE`, `GROUP BY` or `HAVING`.
- Only `ORDER BY` guarantees an order.

#### Paging with OFFSET and FETCH

- `OFFSET` skips rows, and `FETCH` returns the next ones. Skip `(page - 1) * page size` rows.
- `OFFSET` needs an `ORDER BY`, and the sort must be unique.
- Late pages are slow, because all skipped rows are read.

#### Joins

- `INNER JOIN` keeps only the pairs. `LEFT JOIN` keeps all rows of the left table, with `NULL` where nothing matches.
- `RIGHT JOIN` keeps all rows of the right table, `FULL JOIN` all rows of both, and `CROSS JOIN` returns every combination.
- In a `LEFT JOIN`, a condition on the right table belongs in `ON`, or the rows without a partner disappear. Only `IS NULL`, which looks for these rows, belongs in `WHERE`.
- A self join uses the same table twice, with two aliases.
- A join to a table with several matching rows multiplies the rows, and a `SUM` can be too high.

#### NULL

- `NULL` means unknown. A comparison with it is never true, so use `IS NULL`.
- `WHERE` keeps only rows for which the condition is true. Unknown isn't enough.
- `COUNT(*)` counts rows, and `COUNT(column)` counts values that aren't `NULL`. `SUM` and `AVG` skip `NULL`.
- `NOT IN` returns nothing if the list contains a `NULL`. Use `NOT EXISTS`.
- `COALESCE` takes several values, and `ISNULL` can cut off text, because it uses the type of the first value.

#### GROUP BY, ROW_NUMBER, RANK and DENSE_RANK

- `GROUP BY` returns one row for each group. A column in `SELECT` must be in the `GROUP BY` or inside an aggregate function.
- `WHERE` filters rows before they are grouped, and `HAVING` filters the groups.
- `ROW_NUMBER`, `RANK` and `DENSE_RANK` keep all rows and add a number. `PARTITION BY` says where the numbers start again, and `ORDER BY` says which row is number 1.
- For equal values, `ROW_NUMBER` gives different numbers, `RANK` the same number and then a gap, and `DENSE_RANK` the same number without a gap.
- Use `ROW_NUMBER` for exactly one row of each group and for deleting duplicates, and `DENSE_RANK` for the Nth highest value.
- Calculate the number in a CTE or a subquery, and filter by it in the outer query, because `WHERE` runs before the number exists.
- With `ROW_NUMBER`, end the `ORDER BY` with a unique column, or the result can change from run to run. With `RANK` and `DENSE_RANK`, don't, because it removes the ties.

#### Running totals, LAG and LEAD

- `SUM(...) OVER (PARTITION BY ...)` shows the total of the group on every row. With `ORDER BY` inside `OVER`, it becomes a running total.
- Write `ROWS UNBOUNDED PRECEDING` for a running total. The default is `RANGE`, which adds rows with equal values together.
- `LAG` returns a value from the previous row, and `LEAD` from the next one. At the edge, the result is `NULL`.

#### Subqueries, EXISTS and APPLY

- An aggregate can't be used in `WHERE`. Calculate it in a subquery.
- A correlated subquery uses a column of the outer query.
- Use `EXISTS` to check that a row is there, and a join if you need its columns.
- Prefer `NOT EXISTS` to `NOT IN`, because `NOT IN` returns nothing if the list contains a `NULL`.
- `CROSS APPLY` runs a query for each row, for example the newest orders of each customer. `OUTER APPLY` also keeps rows without a result.

#### Common table expressions

- A CTE gives a query a name. It lives for one statement and stores nothing.
- A recursive CTE has a first part that runs once, `UNION ALL`, and a second part that uses the CTE itself. Use it for hierarchies.
- The recursion stops with an error after 100 steps, unless you set `MAXRECURSION`.
- To find missing days or numbers, make the complete list first, and then use a `LEFT JOIN`.

#### UNION, INTERSECT and EXCEPT

- `UNION` removes equal rows, and `UNION ALL` keeps all. Use `UNION ALL`, unless you want to remove duplicates.
- `INTERSECT` returns the rows in both results, and `EXCEPT` those that are only in the first.
- Columns are matched by position. The names come from the first query.

#### CASE and PIVOT

- `SUM(CASE WHEN ... THEN ... ELSE 0 END)` turns rows into columns, and counts several things in one query.
- `CASE` takes the first condition that is true, and returns `NULL` without `ELSE`.
- `PIVOT` groups by every column that you don't name in it, so select only the needed columns first.

#### INSERT, UPDATE, DELETE and MERGE

- `OUTPUT` returns the changed rows: `deleted` has the old values, and `inserted` the new ones.
- `DELETE` removes chosen rows, `TRUNCATE` empties the table and restarts the identity counter, and `DROP` removes the table. All three can be rolled back.
- An upsert needs a lock between the check and the insert, such as `HOLDLOCK` in a `MERGE`.
- Use `SCOPE_IDENTITY()` for one new ID and `OUTPUT` for several. `@@IDENTITY` can return an ID from a trigger.
- Delete large amounts in small groups.

#### Temp tables and table variables

- A temp table lives until the procedure or the connection ends. A table variable lives until the batch or the procedure ends. Both are stored in `tempdb`.
- SQL Server creates statistics for a temp table, and not for a table variable. For many rows, use a temp table.
- A rollback undoes changes in a temp table, but not in a table variable.
- A CTE stores nothing. If you need a result in several statements, use a temp table.

#### Stored procedures

- A stored procedure is saved T-SQL with parameters. It returns result sets, `OUTPUT` parameters and one `RETURN` number.
- Never add input to the text of a query. Use parameters, and `sp_executesql` for dynamic SQL.
- Parameter sniffing means that the plan of the first call is reused for other values. If the values differ a lot, the procedure can be slow for some of them.
- Write `SET NOCOUNT ON` at the beginning, and don't use the prefix `sp_`, because SQL Server then looks in `master` first.
- Pass a list of values as a table-valued parameter.

#### Functions and views

- A scalar function returns one value and is often slow. An inline table-valued function returns a table and is usually as good as a normal query.
- A function can't change data, and a procedure can. A function is used inside a query, and a procedure is called with `EXEC`.
- A view is a saved query and stores no rows. Only an indexed view stores its result.
- `WITH CHECK OPTION` refuses a change that would make the row disappear from the view.

#### Errors and transactions

- A transaction makes several statements one unit: all are saved, or none.
- The pattern is `SET XACT_ABORT ON`, `BEGIN TRY`, `BEGIN TRANSACTION`, the work, `COMMIT`. In `CATCH`: `ROLLBACK` if `@@TRANCOUNT > 0`, then `THROW`.
- Without `THROW`, the caller doesn't learn about the error.
- `CATCH` doesn't run after a client timeout. `XACT_ABORT` makes sure that the transaction is rolled back.
- If transactions are nested, the inner `COMMIT` saves nothing, and a `ROLLBACK` without a savepoint undoes everything.

#### Triggers

- A trigger runs once for each statement. `inserted` and `deleted` can contain many rows, or none.
- It is a part of the transaction. An error in the trigger undoes the change.
- `AFTER` runs after the change, and `INSTEAD OF` replaces it.
- Use triggers rarely, because nobody sees them in the code. For a history of changes, a temporal table is often better.

#### Cursors and loops

- A cursor handles one row at a time. One statement for all rows is shorter and usually much faster.
- Use a cursor only if something must run for each single row, such as a procedure.
- A `WHILE` loop with one row in each step is just as slow as a cursor.
- The steps are `DECLARE`, `OPEN`, `FETCH`, `CLOSE` and `DEALLOCATE`.

## Sources

### Where the questions come from

31 pages with 1,129 questions were read, and 425 of these questions are about the topics of this book. These groups appeared on the most pages:

| Group | Pages | Chapter |
| --- | --- | --- |
| Ranking, Nth highest, top N per group | 20 | 5 |
| Joins | 19 | 3 |
| EXISTS, IN and subqueries | 17 | 7 |
| NULL, COALESCE, COUNT | 17 | 4 |
| Views | 15 | 14 |
| Stored procedures | 14 | 13 |
| Errors and transactions | 14 | 15 |
| CTE and hierarchies | 13 | 8 |
| Running totals, LAG, LEAD, frames | 12 | 6 |

The pages: [Adaface](https://www.adaface.com/blog/sql-server-interview-questions/), [AlgoMaster](https://algomaster.io/learn/sql-interview/exists-not-exists-in), [Brent Ozar](https://www.brentozar.com/archive/2015/03/five-interview-questions-to-ask-sql-server-developers/), [Built In](https://builtin.com/data-science/sql-interview-questions), [Coddy](https://coddy.tech/interview-questions/sql/query-questions), [CodeWithHarry](https://www.codewithharry.com/tutorial/sql-interview-questions), [C# Corner](https://www.c-sharpcorner.com/article/sql-server-interview-questions-and-answers/), [DataCamp](https://www.datacamp.com/blog/sql-server-interview-questions), [DataDriven](https://datadriven.io/learn/sql_pattern_anti_join_intermediate), [DEV, SQL Server 2025](https://dev.to/gowthampotureddi/sql-server-2025-interview-questions-whats-new-in-t-sql-performance-ai-features-3e87), [DEV, interview problems](https://dev.to/de_clerke/sql-interview-problems-for-data-engineers-30-patterns-that-actually-get-asked-4npk), [DEV, window functions](https://dev.to/gowthampotureddi/sql-window-functions-for-data-engineering-interviews-rownumber-rank-laglead-and-running-totals-moa), [Devinterview-io on GitHub](https://github.com/Devinterview-io/t-sql-interview-questions), [Edureka](https://www.edureka.co/blog/interview-questions/sql-server-interview-questions/), [GeeksforGeeks, SQL](https://www.geeksforgeeks.org/sql/sql-interview-questions/), [GeeksforGeeks, SQL Server](https://www.geeksforgeeks.org/sql/sql-server-interview-questions/), [Great Learning](https://www.mygreatlearning.com/blog/sql-query-interview-questions), [Intellipaat](https://intellipaat.com/blog/interview-question/sql-server-interview-questions/), [InterviewBit](https://www.interviewbit.com/sql-server-interview-questions/), [jopr.org, .NET developers](https://jopr.org/blog/detail/part-7-sql-database-dotnet-interview-questions), [LearnSQL, SQL Server](https://learnsql.com/blog/sql-server-interview-questions/), [LearnSQL, window functions](https://learnsql.com/blog/sql-window-functions-interview-questions/), [MSSQLTips, developers](https://www.mssqltips.com/sqlservertip/11486/sql-developer-interview-questions/), [MSSQLTips, senior developers](https://www.mssqltips.com/sqlservertip/4533/tsql-interview-questions-for-senior-developers/), [PassDotNet](https://passdotnet.netlify.app/sql-interview-questions-for-dotnet-developers), [Red Gate](https://www.red-gate.com/simple-talk/opinion/career/sql-server-interview-questions-for-experienced-developers/), [roadmap.sh](https://roadmap.sh/questions/sql-queries), [Simplilearn](https://www.simplilearn.com/tutorials/sql-tutorial/sql-server-interview-questions), [Software Testing Help](https://www.softwaretestinghelp.com/sql-server-interview-question-for-testers/), [Toptal](https://www.toptal.com/sql/interview-questions), [WeCreateProblems](https://www.wecreateproblems.com/interview-questions/t-sql-interview-questions).

Most of these pages are lists for all levels. Only a few name senior developers: Red Gate, one of the MSSQLTips lists, the last part of WeCreateProblems and Brent Ozar. Pages with reports of real interviews needed a login, so none of them is included. The counts show what is asked often on such pages, and they don't promise what you will be asked. The answers were written for this book and not copied.

### Technical facts

- [SELECT and its logical order](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-transact-sql)
- [ORDER BY, OFFSET and FETCH](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-order-by-clause-transact-sql)
- [Joins](https://learn.microsoft.com/en-us/sql/relational-databases/performance/joins)
- [NULL and unknown](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/null-and-unknown-transact-sql)
- [IS DISTINCT FROM](https://learn.microsoft.com/en-us/sql/t-sql/queries/is-distinct-from-transact-sql)
- [OVER and the default frame](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-over-clause-transact-sql)
- [Common table expressions](https://learn.microsoft.com/en-us/sql/t-sql/queries/with-common-table-expression-transact-sql)
- [OUTPUT](https://learn.microsoft.com/en-us/sql/t-sql/queries/output-clause-transact-sql)
- [MERGE](https://learn.microsoft.com/en-us/sql/t-sql/statements/merge-transact-sql)
- [TRUNCATE TABLE](https://learn.microsoft.com/en-us/sql/t-sql/statements/truncate-table-transact-sql)
- [Table variables](https://learn.microsoft.com/en-us/sql/t-sql/data-types/table-transact-sql)
- [sp_executesql](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-executesql-transact-sql)
- [SQL injection](https://learn.microsoft.com/en-us/sql/relational-databases/security/sql-injection)
- [Several plans for one query](https://learn.microsoft.com/en-us/sql/relational-databases/performance/parameter-sensitive-plan-optimization)
- [Limits of user-defined functions](https://learn.microsoft.com/en-us/sql/relational-databases/user-defined-functions/create-user-defined-functions-database-engine)
- [Scalar functions built into the query](https://learn.microsoft.com/en-us/sql/relational-databases/user-defined-functions/scalar-udf-inlining)
- [CREATE VIEW](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-view-transact-sql)
- [TRY ... CATCH](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/try-catch-transact-sql)
- [XACT_ABORT](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-xact-abort-transact-sql)
- [CREATE TRIGGER](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-trigger-transact-sql)
- [EF Core and tables with triggers](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-7.0/breaking-changes)
- [DECLARE CURSOR](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/declare-cursor-transact-sql)
- [What is new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025)

### How the queries were run

All queries ran on 26 December 2026 with SQL Server 2025 Express (version 17.0.4025.3) on Windows, each chapter and each answer on fresh data. A script copied the queries and their results into the book. It lined up the columns, broke long messages into lines, and removed the name of the server and the line numbers from the error messages. The test database appears under the name `Shop`.

Not tested: older versions, SQL Server under the load of many users, the speed statements except the paging in answer 2.4, the client timeout, and EF Core. These parts rest on the documentation above and on common experience.

Left out on purpose: indexes and execution plans in detail, isolation levels, blocking and deadlocks, administration, and database design. They are subjects of their own.

Claude, an AI assistant, helped research and write this book.
