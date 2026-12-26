# SQL Server Queries and T-SQL

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

Most developers can write a join. The interview gets difficult one step later: "Why is this row missing?", "What happens with ties?", "And if two people run it at the same time?" This book is built around those follow-ups.

<!-- toc -->

- [Try these first](#try-these-first)
- [How to use this book](#how-to-use-this-book)
- [1. How SQL Server reads a query](#1-how-sql-server-reads-a-query)
  - [1. In which order is a SELECT processed?](#1-in-which-order-is-a-select-processed)
  - [2. Are the rows sorted without ORDER BY?](#2-are-the-rows-sorted-without-order-by)
  - [3. How do you return one page of a long list?](#3-how-do-you-return-one-page-of-a-long-list)
- [2. Joins](#2-joins)
  - [4. Which types of joins do you know?](#4-which-types-of-joins-do-you-know)
  - [5. What is the difference between a condition in ON and a condition in WHERE?](#5-what-is-the-difference-between-a-condition-in-on-and-a-condition-in-where)
  - [6. The total is too high after a join. Why?](#6-the-total-is-too-high-after-a-join-why)
  - [7. How do you find employees who earn more than their manager?](#7-how-do-you-find-employees-who-earn-more-than-their-manager)
- [3. NULL](#3-null)
  - [8. How does SQL Server compare NULL?](#8-how-does-sql-server-compare-null)
  - [9. How do you find customers without orders?](#9-how-do-you-find-customers-without-orders)
  - [10. How do ISNULL and COALESCE differ?](#10-how-do-isnull-and-coalesce-differ)
- [4. Grouping and counting](#4-grouping-and-counting)
  - [11. What is the difference between WHERE and HAVING?](#11-what-is-the-difference-between-where-and-having)
  - [12. What do COUNT(*), COUNT(1) and COUNT(column) count?](#12-what-do-count-count1-and-countcolumn-count)
  - [13. What is the difference between DISTINCT and GROUP BY?](#13-what-is-the-difference-between-distinct-and-group-by)
  - [14. How do you turn rows into columns?](#14-how-do-you-turn-rows-into-columns)
- [5. Subqueries, EXISTS and APPLY](#5-subqueries-exists-and-apply)
  - [15. What is a correlated subquery?](#15-what-is-a-correlated-subquery)
  - [16. When do you use EXISTS, IN or a JOIN?](#16-when-do-you-use-exists-in-or-a-join)
  - [17. What do CROSS and OUTER APPLY do?](#17-what-do-cross-and-outer-apply-do)
  - [18. What is the difference between UNION and UNION ALL?](#18-what-is-the-difference-between-union-and-union-all)
- [6. Common table expressions](#6-common-table-expressions)
  - [19. What is a CTE, and when do you use one instead of a subquery?](#19-what-is-a-cte-and-when-do-you-use-one-instead-of-a-subquery)
  - [20. How does a recursive CTE work?](#20-how-does-a-recursive-cte-work)
- [7. Window functions: ranking](#7-window-functions-ranking)
  - [21. What is the difference between ROW_NUMBER, RANK and DENSE_RANK?](#21-what-is-the-difference-between-row_number-rank-and-dense_rank)
  - [22. How do you find the second highest salary?](#22-how-do-you-find-the-second-highest-salary)
  - [23. How do you get the top two salaries in each department?](#23-how-do-you-get-the-top-two-salaries-in-each-department)
  - [24. Why can't you use a window function in WHERE?](#24-why-cant-you-use-a-window-function-in-where)
- [8. Window functions: totals and neighbours](#8-window-functions-totals-and-neighbours)
  - [25. How do you calculate a running total?](#25-how-do-you-calculate-a-running-total)
  - [26. How do ROWS and RANGE differ?](#26-how-do-rows-and-range-differ)
  - [27. What do LAG and LEAD do?](#27-what-do-lag-and-lead-do)
- [9. Gaps and islands](#9-gaps-and-islands)
  - [28. How do you find the longest streak?](#28-how-do-you-find-the-longest-streak)
  - [29. How do you group visits into sessions with a limit of 30 minutes?](#29-how-do-you-group-visits-into-sessions-with-a-limit-of-30-minutes)
  - [30. How do you find missing days or overlapping bookings?](#30-how-do-you-find-missing-days-or-overlapping-bookings)
- [10. Changing data safely](#10-changing-data-safely)
  - [31. How do you find and delete duplicate rows?](#31-how-do-you-find-and-delete-duplicate-rows)
  - [32. How do you update one table from another?](#32-how-do-you-update-one-table-from-another)
  - [33. How do you write an "insert or update"?](#33-how-do-you-write-an-insert-or-update)
  - [34. What is the difference between DELETE, TRUNCATE and DROP?](#34-what-is-the-difference-between-delete-truncate-and-drop)
  - [35. How do you get the ID of a new row?](#35-how-do-you-get-the-id-of-a-new-row)
- [11. Temp tables and table variables](#11-temp-tables-and-table-variables)
  - [36. What is the difference between a temp table and a table variable?](#36-what-is-the-difference-between-a-temp-table-and-a-table-variable)
  - [37. How do you choose between a CTE, a temp table and a view?](#37-how-do-you-choose-between-a-cte-a-temp-table-and-a-view)
- [12. Stored procedures](#12-stored-procedures)
  - [38. What is the difference between a stored procedure and a function?](#38-what-is-the-difference-between-a-stored-procedure-and-a-function)
  - [39. Should business logic live in stored procedures?](#39-should-business-logic-live-in-stored-procedures)
  - [40. How do you keep dynamic SQL safe?](#40-how-do-you-keep-dynamic-sql-safe)
  - [41. How do you write a search with many optional filters?](#41-how-do-you-write-a-search-with-many-optional-filters)
  - [42. How do you pass a list of IDs?](#42-how-do-you-pass-a-list-of-ids)
- [13. Functions and views](#13-functions-and-views)
  - [43. Which types of functions are there, and which one do you prefer?](#43-which-types-of-functions-are-there-and-which-one-do-you-prefer)
  - [44. What is a view, and is it faster than the query inside it?](#44-what-is-a-view-and-is-it-faster-than-the-query-inside-it)
- [14. Errors and transactions in T-SQL](#14-errors-and-transactions-in-t-sql)
  - [45. How do you handle errors in a stored procedure?](#45-how-do-you-handle-errors-in-a-stored-procedure)
  - [46. Which errors does CATCH miss?](#46-which-errors-does-catch-miss)
  - [47. What happens with nested transactions?](#47-what-happens-with-nested-transactions)
- [15. Triggers](#15-triggers)
  - [48. What is a trigger, and what are the inserted and deleted tables?](#48-what-is-a-trigger-and-what-are-the-inserted-and-deleted-tables)
  - [49. When would you use a trigger?](#49-when-would-you-use-a-trigger)
- [16. Quick answers to rarer questions](#16-quick-answers-to-rarer-questions)
  - [50. What is a cursor, and when is it acceptable?](#50-what-is-a-cursor-and-when-is-it-acceptable)
  - [51. What is the difference between SET and SELECT for variables?](#51-what-is-the-difference-between-set-and-select-for-variables)
  - [52. Why not BETWEEN with dates and times?](#52-why-not-between-with-dates-and-times)
  - [53. Which types for text, money and time?](#53-which-types-for-text-money-and-time)
  - [54. How do a primary key and a unique constraint differ?](#54-how-do-a-primary-key-and-a-unique-constraint-differ)
  - [55. Can SQL Server work with JSON?](#55-can-sql-server-work-with-json)
  - [56. What does WITH (NOLOCK) do?](#56-what-does-with-nolock-do)
  - [57. What is new in T-SQL that you would use?](#57-what-is-new-in-t-sql-that-you-would-use)
- [17. Practise: write queries, read code, decide](#17-practise-write-queries-read-code-decide)
- [18. The last day before the interview](#18-the-last-day-before-the-interview)
- [All the questions](#all-the-questions)
- [Sources](#sources)

<!-- /toc -->

## Try these first

These are the main questions. Answer each one aloud before you read anything, and mark how it went. Then read only where you were unsure or stuck.

<!-- main -->

- [1. In which order is a SELECT processed?](#1-in-which-order-is-a-select-processed) <br>☐ easy ☐ unsure ☐ stuck
- [5. What is the difference between a condition in ON and a condition in WHERE?](#5-what-is-the-difference-between-a-condition-in-on-and-a-condition-in-where) <br>☐ easy ☐ unsure ☐ stuck
- [6. The total is too high after a join. Why?](#6-the-total-is-too-high-after-a-join-why) <br>☐ easy ☐ unsure ☐ stuck
- [8. How does SQL Server compare NULL?](#8-how-does-sql-server-compare-null) <br>☐ easy ☐ unsure ☐ stuck
- [9. How do you find customers without orders?](#9-how-do-you-find-customers-without-orders) <br>☐ easy ☐ unsure ☐ stuck
- [16. When do you use EXISTS, IN or a JOIN?](#16-when-do-you-use-exists-in-or-a-join) <br>☐ easy ☐ unsure ☐ stuck
- [19. What is a CTE, and when do you use one instead of a subquery?](#19-what-is-a-cte-and-when-do-you-use-one-instead-of-a-subquery) <br>☐ easy ☐ unsure ☐ stuck
- [21. What is the difference between ROW_NUMBER, RANK and DENSE_RANK?](#21-what-is-the-difference-between-row_number-rank-and-dense_rank) <br>☐ easy ☐ unsure ☐ stuck
- [22. How do you find the second highest salary?](#22-how-do-you-find-the-second-highest-salary) <br>☐ easy ☐ unsure ☐ stuck
- [23. How do you get the top two salaries in each department?](#23-how-do-you-get-the-top-two-salaries-in-each-department) <br>☐ easy ☐ unsure ☐ stuck
- [25. How do you calculate a running total?](#25-how-do-you-calculate-a-running-total) <br>☐ easy ☐ unsure ☐ stuck
- [31. How do you find and delete duplicate rows?](#31-how-do-you-find-and-delete-duplicate-rows) <br>☐ easy ☐ unsure ☐ stuck
- [33. How do you write an "insert or update"?](#33-how-do-you-write-an-insert-or-update) <br>☐ easy ☐ unsure ☐ stuck
- [36. What is the difference between a temp table and a table variable?](#36-what-is-the-difference-between-a-temp-table-and-a-table-variable) <br>☐ easy ☐ unsure ☐ stuck
- [38. What is the difference between a stored procedure and a function?](#38-what-is-the-difference-between-a-stored-procedure-and-a-function) <br>☐ easy ☐ unsure ☐ stuck
- [40. How do you keep dynamic SQL safe?](#40-how-do-you-keep-dynamic-sql-safe) <br>☐ easy ☐ unsure ☐ stuck
- [45. How do you handle errors in a stored procedure?](#45-how-do-you-handle-errors-in-a-stored-procedure) <br>☐ easy ☐ unsure ☐ stuck

<!-- /main -->

## How to use this book

### Where the questions come from

This book started with interview questions from 32 sources: lists on websites, articles, question collections on GitHub and a few public interview reports. Together they hold 614 questions about writing queries and T-SQL. Many ask the same thing in other words, so they were put together by topic. The table shows in how many sources each topic appears.

| Topic | Sources out of 32 | Chapter |
| --- | --- | --- |
| Ranking: second highest, top three per group, `ROW_NUMBER` | 21 | 7 |
| Joins | 21 | 2 |
| Grouping and counting | 19 | 4 |
| Stored procedures | 14 | 12 |
| Common table expressions and recursion | 14 | 6 |
| NULL | 13 | 3 |
| Finding and removing duplicates | 13 | 10 |
| Functions | 12 | 13 |
| Subqueries | 12 | 5 |
| Running totals and moving averages | 10 | 8 |
| Temp tables and table variables | 9 | 11 |
| Triggers | 9 | 15 |
| Gaps, streaks and sessions | 9 | 9 |
| Error handling | 7 | 14 |

Read these numbers with care. Websites copy from each other, and nobody can promise you which questions will come. Only three of the sources contain reports of real interviews, and they are short. What you can prepare is the understanding, because there are far fewer ideas than questions.

### How a chapter works

Each chapter first explains one idea, with a small query and its real result. Then the interview starts. A numbered question comes with an answer that you can **say aloud** in about half a minute. After it come the follow-ups, and each one goes a little deeper than the last.

A star marks a main question. The three boxes below it are for your reviews: answer the question again after one day, after three days and after seven days, and tick the box when it came easily.

**If time is short,** do the main questions, and then write the queries of chapter 17 by hand. Interviewers often watch you write, and reading alone doesn't prepare you for that. On the last day, use chapter 18.

The results come from SQL Server 2025. Execution plans, the choice of indexes and isolation levels are large subjects of their own, so this book explains only what its answers need.

### The shop database

All examples use one small online shop. The file [shop.sql](shop.sql) creates it, and it stands beside this book. Run it again whenever you want the original data back. The tables are small enough to check every result by eye:

| Customers: CustomerId | Name | City | ReferredBy |
| --- | --- | --- | --- |
| 1 | Asha | Delhi | NULL |
| 2 | Ben | London | 1 |
| 3 | Chen | NULL | 1 |
| 4 | Dana | Delhi | 2 |
| 5 | Elif | Izmir | NULL |

| Orders: OrderId | CustomerId | OrderDate | Amount |
| --- | --- | --- | --- |
| 101 | 1 | 2026-01-05 | 120 |
| 102 | 2 | 2026-01-05 | 80 |
| 103 | 1 | 2026-01-06 | 40 |
| 104 | 3 | 2026-01-08 | 190 |
| 105 | 2 | 2026-01-09 | 80 |
| 106 | 1 | 2026-01-12 | 60 |
| 107 | 4 | 2026-01-13 | 150 |
| 108 | NULL | 2026-01-13 | 30 |

Notice two rows, because they cause most of the surprises: Elif has never ordered, and order 108 belongs to a guest without an account.

| Employees: EmployeeId | Name | Department | Salary | ManagerId |
| --- | --- | --- | --- | --- |
| 1 | Ivy | Office | 9000 | NULL |
| 2 | Jon | Sales | 5000 | 1 |
| 3 | Kim | Sales | 6000 | 1 |
| 4 | Leo | Sales | 6000 | 3 |
| 5 | Mia | Warehouse | 4000 | 1 |
| 6 | Nils | Warehouse | 4500 | 5 |
| 7 | Omar | Warehouse | 3500 | 5 |

`OrderLines` holds the products of each order, with quantity and price. `Products` holds a helmet, a lamp, a lock, a bell and a pump, with their stock. `Logins`, `Visits` and `Bookings` appear in chapters 9 and 17.

Some examples contain `GO`. It isn't T-SQL: the tool sends everything before it as one **batch**, and then starts the next one.

## 1. How SQL Server reads a query

*The order of processing, sorting or paging was asked in 14 of the 32 sources*

Imagine an office with a **clerk** and boxes full of cards. Each box is a table, and each card is a row. You don't fetch cards yourself. You write an order slip that says what you want to have, and the clerk decides how to get it.

This picture stays with us through the whole book:

| In the office | In SQL Server |
| --- | --- |
| A box of cards | A table |
| A card, and a field on it | A row, and a column |
| A field that nobody filled in | `NULL` |
| The order slip | A query |
| The clerk's plan for the work | The execution plan |
| Putting cards into piles | `GROUP BY` |
| Writing a number in the corner of each card | A window function |
| A tray on the desk for later | A temp table |
| Working in pencil until everything is right | A transaction |

The slip is read in a fixed order, and it isn't the order in which you write it:

![The seven steps of a query: FROM comes first and ORDER BY comes almost last](images/query-steps.svg)

*You write SELECT first, but it's read almost at the end. Each step sees only what the steps before it left on the desk.*

Here is a query that uses nearly all of them:

```sql
SELECT   c.City, COUNT(*) AS Orders, SUM(o.Amount) AS Total
FROM     Orders AS o
JOIN     Customers AS c ON c.CustomerId = o.CustomerId
WHERE    o.Amount >= 50
GROUP BY c.City
HAVING   COUNT(*) > 1
ORDER BY Total DESC;
```

**Predict.** Three cities are in the table, and Chen has no city. Which rows survive?

```text
City    Orders   Total
------  ------  ------
Delhi        3  330.00
London       2  160.00
```

1. `FROM` and `JOIN` lay the cards on the desk and put each order beside its customer. The guest's order has no partner, so it leaves here.
2. `WHERE` takes away single rows: order 103 with 40 euros.
3. `GROUP BY` makes a pile for each city. Chen's order gets a pile for "no city".
4. `HAVING` takes away whole piles: Chen's pile has only one order.
5. `SELECT` writes one result row for each pile.
6. `ORDER BY` sorts the result.

This is the **logical** order. It defines which result is correct. The clerk may work in a different order, for example with an index, as long as the result is the same. Here the picture has its limit: a real clerk handles one card at a time, while SQL Server can use several processors and reads whole pages of rows.

**Remember:** Write `SELECT` first, but think from `FROM`. Each step sees only what the earlier steps have left.

### 1. In which order is a SELECT processed?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Logically, first `FROM` with its joins, then `WHERE`, `GROUP BY`, `HAVING`, `SELECT`, `DISTINCT`, `ORDER BY`, and `TOP` at the end. It explains many rules. For example, I can't use a column alias in `WHERE`, because `SELECT` hasn't run yet, but I can use it in `ORDER BY`. It's the logical order, and the optimizer may do the work differently as long as the result is the same.

**"Show me a query that fails because of this order."**

```sql
SELECT OrderId, Amount * 0.19 AS Tax
FROM   Orders
WHERE  Tax > 20;
```

```text
Msg 207, Level 16, State 1, Line 1
Invalid column name 'Tax'.
```

`Tax` gets its name only in `SELECT`, and `WHERE` is read before that.

**"How do you fix it without writing the calculation twice?"**

I give the calculation its name earlier, in the `FROM` part. A subquery or a CTE does that, and so does `CROSS APPLY` with `VALUES`:

```sql
SELECT o.OrderId, t.Tax
FROM   Orders AS o
CROSS APPLY (VALUES (o.Amount * 0.19)) AS t (Tax)
WHERE  t.Tax > 20;
```

It's short to write, and it doesn't make the query slower: the optimizer, the part of SQL Server that chooses the plan, calculates the value just as if I had repeated it.

**"If WHERE is read before SELECT, does SQL Server really filter first?"**

It must return the same rows as if it had. But the documentation warns that there are [uncommon cases where the sequence differs](https://learn.microsoft.com/sql/t-sql/queries/select-transact-sql). A well-known trap is a conversion: `WHERE IsNumber = 1 AND CAST(Code AS int) > 5` can fail with a conversion error, because nothing promises that the first condition is checked first. I use `TRY_CAST`, which returns NULL instead of an error.

**"Why is SELECT * a bad idea in production code?"**

It returns columns that nobody needs, so more data is read and sent, and an index that holds the needed columns can't answer the query alone. It also ties the code to the table: when somebody adds a column, the result changes. Inside `EXISTS (SELECT * ...)` it's harmless, because there no column is read.

### 2. Are the rows sorted without ORDER BY?

**Say this:** No. A table is a set, and without `ORDER BY` SQL Server may return the rows in any order. It often looks sorted, because the clerk happened to read an index from start to end. That can change with a new index, more data, a parallel plan or a new version. If the order matters, I write `ORDER BY`, and I make it unique.

**"We have a clustered index on OrderId. Isn't the table sorted then?"**

A clustered index holds the rows of the table themselves, in a logical order, but the query doesn't promise to read them that way. The server may choose another index, or several processors may read different parts. The documentation says that the order [isn't guaranteed without ORDER BY](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql).

**"What do you mean by 'make it unique'?"**

If I sort by salary, and Kim and Leo both earn 6000, their order is still open. `TOP (1)` can return Kim today and Leo tomorrow:

```sql
SELECT TOP (1) WITH TIES Name, Salary
FROM   Employees
WHERE  Department <> N'Office'
ORDER BY Salary DESC;
```

```text
Name  Salary
----  ------
Kim     6000
Leo     6000
```

`WITH TIES` returns everybody who shares the last place, so here it shows both. If I need exactly one row, I add a column that decides, for example `ORDER BY Salary DESC, EmployeeId`.

**"Can I put ORDER BY into a view, so that everybody gets sorted rows?"**

No. SQL Server refuses it with error 1033, unless there is a `TOP` or `OFFSET` as well. And even then, the `ORDER BY` only decides *which* rows the view returns. The order of the result is decided by the outermost query.

### 3. How do you return one page of a long list?

**Say this:** With `ORDER BY`, `OFFSET` and `FETCH NEXT`. The sort must be unique, or a row can appear on two pages. `OFFSET` gets slower on later pages, because the server still reads all the rows that it skips. For long lists, I continue after the last row that the user saw, which is called keyset paging.

```sql
SELECT OrderId, OrderDate, Amount
FROM   Orders
ORDER BY OrderDate, OrderId
OFFSET 3 ROWS FETCH NEXT 3 ROWS ONLY;

-- The same page, but continuing after the last row that was seen
SELECT TOP (3) OrderId, OrderDate, Amount
FROM   Orders
WHERE  OrderDate > '2026-01-06'
   OR (OrderDate = '2026-01-06' AND OrderId > 103)
ORDER BY OrderDate, OrderId;
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    104  2026-01-08  190.00
    105  2026-01-09   80.00
    106  2026-01-12   60.00

OrderId  OrderDate   Amount
-------  ----------  ------
    104  2026-01-08  190.00
    105  2026-01-09   80.00
    106  2026-01-12   60.00
```

**"How much slower is OFFSET really?"**

In a test with a million orders, 20 rows after an offset of 900,000 needed 2,683 page reads. The version with `WHERE OrderId > 900000` needed 3. The first number grows with every page, but the second stays small if an index supports the sort.

**"Then why does anybody still use OFFSET?"**

Because keyset paging can't jump to page 37. It knows only "the next rows after this one". For a list where people page a few times, `OFFSET` is simple and good enough. For an endless list, an export or an API with millions of rows, I use the keyset version.

**"A new order arrives while the user is on page 1. What happens?"**

With `OFFSET`, all rows can shift by one, so page 2 repeats a row or, after a deletion, skips one. With the keyset version, the next page starts after a fixed value, so this doesn't happen.

## 2. Joins

*Asked in 21 of the 32 sources*

An order card holds only the number of its customer. To see the name, the clerk lays the two boxes side by side and pairs the cards that belong together. This is a **join**.

The question that matters is what happens to a card **without a partner**. Elif has no order, and order 108 has no customer.

```sql
SELECT c.Name, o.OrderId, o.Amount
FROM   Customers AS c
LEFT JOIN Orders AS o ON o.CustomerId = c.CustomerId
ORDER BY c.Name, o.OrderId;
```

**Predict.** There are five customers and eight orders. How many rows come back?

```text
Name  OrderId  Amount
----  -------  ------
Asha      101  120.00
Asha      103   40.00
Asha      106   60.00
Ben       102   80.00
Ben       105   80.00
Chen      104  190.00
Dana      107  150.00
Elif     NULL    NULL
```

Eight rows, but not because there are eight orders. Seven orders found their customer, and Elif's card stayed with empty fields beside it. Asha appears three times, because a join returns **one row for each pair**.

The type of join only decides who may stay without a partner:

| Join | Keeps | Rows here |
| --- | --- | --- |
| `INNER JOIN` | Only pairs | 7 |
| `LEFT JOIN` | Pairs, and customers without an order | 8 |
| `RIGHT JOIN` | Pairs, and orders without a customer | 8 |
| `FULL JOIN` | Pairs, and both kinds of lonely cards | 9 |
| `CROSS JOIN` | Each customer with each order, without a condition | 40 |

**Remember:** A join returns one row for each pair. The join type decides what happens to cards without a partner.

### 4. Which types of joins do you know?

**Say this:** An inner join returns only matching pairs. A left join also keeps the rows of the left table that have no match, and fills the other side with NULL. I use it for "all customers, with their orders if they have any". A full join keeps both sides, which is useful for comparing two lists. A cross join returns every combination, for example each product with each day.

**"When would you use a RIGHT JOIN?"**

Almost never. `A RIGHT JOIN B` is the same as `B LEFT JOIN A`, and people read a query more easily if the table that is kept always comes first.

**"Can a LEFT JOIN return more rows than the left table has?"**

Yes. Asha is one row in `Customers`, and three rows in the result. A left join promises *at least* one row for each row on the left. Only if the right side has at most one match does the number stay the same.

**"Give me a real use for a CROSS JOIN."**

A report that must show every product for every day, even on days without a sale. I create all combinations first and then attach the sales with a left join. Without the cross join, the empty days would simply be missing.

**"What happens if I forget the join condition?"**

With the old style, `FROM Customers, Orders`, I get all 40 combinations without a warning. With the word `JOIN`, SQL Server demands an `ON`, so the mistake can't stay hidden.

### 5. What is the difference between a condition in ON and a condition in WHERE?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** For an inner join, the result is the same. For a left join, it isn't. A condition in `ON` decides which rows find a partner, and customers without one still stay. A comparison in `WHERE` is checked after the join, so it removes the rows in which the right side is NULL. Then the left join behaves like an inner join. Only `IS NULL` keeps them.

```sql
-- A: the condition is in ON
SELECT c.Name, o.OrderId
FROM   Customers AS c
LEFT JOIN Orders AS o
       ON o.CustomerId = c.CustomerId AND o.Amount >= 100
ORDER BY c.Name;

-- B: the condition is in WHERE
SELECT c.Name, o.OrderId
FROM   Customers AS c
LEFT JOIN Orders AS o ON o.CustomerId = c.CustomerId
WHERE  o.Amount >= 100
ORDER BY c.Name;
```

**Predict.** Which customers are missing in B?

```text
Name  OrderId
----  -------
Asha      101
Ben      NULL
Chen      104
Dana      107
Elif     NULL

Name  OrderId
----  -------
Asha      101
Chen      104
Dana      107
```

A shows all five customers. B lost Ben, whose orders are small, and Elif, who has none: her `Amount` is NULL, and `NULL >= 100` isn't true.

**"You want customers with a large order or no order at all. How?"**

I say both: `WHERE o.Amount >= 100 OR o.OrderId IS NULL`. For the second part, I test a column that can't be NULL in a real row, such as the primary key. This returns Asha, Chen, Dana and Elif, but not Ben. If he should appear as well, the condition belongs in `ON`. So the business question decides, not the style.

**"Where do you put a condition on the left table?"**

In `WHERE`. In the `ON` of a left join, it wouldn't remove any customer. `ON ... AND c.City = N'Delhi'` returns all customers, and only those from Delhi get their orders shown.

### 6. The total is too high after a join. Why?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The new join has more than one match for each row, so rows are repeated before `SUM` adds them. If an order has two order lines, its amount is counted twice. I bring each table to one row per order first, in a subquery or CTE, and join after that.

```sql
SELECT c.Name, SUM(o.Amount) AS Total
FROM   Customers  AS c
JOIN   Orders     AS o ON o.CustomerId = c.CustomerId
JOIN   OrderLines AS l ON l.OrderId = o.OrderId
GROUP BY c.Name
ORDER BY c.Name;
```

```text
Name   Total
----  ------
Asha  340.00
Ben   160.00
Chen  570.00
Dana  300.00
```

Asha's three orders are worth 220 euros, and the report says 340. Order 101 has two lines, so its 120 euros count twice. Chen's single order has three lines, and 190 became 570. Ben's total is right only by luck.

**"Could you repair it with SUM(DISTINCT o.Amount)?"**

No. `DISTINCT` compares *values*, not orders. Ben has two orders of 80 euros each, and they'd count only once. The total would look better and still be wrong.

**"Show me the right way."**

```sql
SELECT c.Name, SUM(o.Amount) AS Total, SUM(l.Items) AS Items
FROM   Customers AS c
JOIN   Orders    AS o ON o.CustomerId = c.CustomerId
JOIN  (SELECT OrderId, SUM(Quantity) AS Items
       FROM   OrderLines
       GROUP BY OrderId) AS l ON l.OrderId = o.OrderId
GROUP BY c.Name
ORDER BY c.Name;
```

```text
Name   Total  Items
----  ------  -----
Asha  220.00      5
Ben   160.00      4
Chen  190.00      3
Dana  150.00      2
```

**"How do you notice such a mistake before the customer does?"**

I ask one question at each join: how many rows on this side can match one row on the other? And I compare a total with the simplest query I know, here `SELECT SUM(Amount) FROM Orders`. A `DISTINCT` that somebody added "because there were duplicates" often hides this problem.

**"Your report says 720 and the simple query says 750. Which one is right?"**

Both, but they answer different questions. The missing 30 euros are the guest order, which has no customer to join. So I compare with the same filter, `WHERE CustomerId IS NOT NULL`, or I add a line for guests. The join to the order lines has the same risk: an order without lines would disappear.

### 7. How do you find employees who earn more than their manager?

**Say this:** With a self join. The manager is also a row in `Employees`, so I join the table with itself and give it two names, `e` for the employee and `m` for the manager. Then I compare the salaries.

```sql
SELECT e.Name, e.Salary, m.Name AS Manager, m.Salary AS ManagerSalary
FROM   Employees AS e
JOIN   Employees AS m ON m.EmployeeId = e.ManagerId
WHERE  e.Salary > m.Salary;
```

```text
Name  Salary  Manager  ManagerSalary
----  ------  -------  -------------
Nils    4500  Mia               4000
```

**"Ivy has no manager. What happens to her?"**

The inner join drops her, which is right for this question. For a list of all employees with their managers, I'd use a left join, so that Ivy stays with an empty manager.

**"Can a join use something other than 'equals'?"**

Yes, any condition. The usual examples are ranges: a price that was valid from one day to another, or two bookings that overlap, as in chapter 9. Without a suitable index, the server may have to compare a lot of pairs.

## 3. NULL

*Asked in 13 of the 32 sources*

On Chen's card, the field "City" is empty. That doesn't mean "no city". It means that **nobody wrote it down**.

Now ask the clerk: "Is Chen from Delhi?" The honest answer is neither yes nor no. It's **unknown**. SQL has this third answer, and `WHERE` keeps a row only if the answer is *true*.

```sql
SELECT Name, City FROM Customers WHERE City <> N'Delhi';

SELECT Name, City FROM Customers WHERE City IS DISTINCT FROM N'Delhi';
```

**Predict.** Chen's city isn't known. In which of the two lists does Chen appear?

```text
Name  City
----  ------
Ben   London
Elif  Izmir

Name  City
----  ------
Ben   London
Chen  NULL
Elif  Izmir
```

`NULL <> 'Delhi'` is unknown, so the first query leaves Chen out. Nobody gets an error, and the report is one customer short. `IS DISTINCT FROM`, available [since SQL Server 2022](https://learn.microsoft.com/en-us/sql/t-sql/queries/is-distinct-from-transact-sql), treats NULL as something that can be compared: "not known" is different from "Delhi".

| Expression | Result |
| --- | --- |
| `NULL = NULL` | Unknown |
| `NULL <> 5` | Unknown |
| `NULL + 5` | NULL |
| `NULL IS NULL` | True |
| Unknown `AND` false | False |
| Unknown `OR` true | True |
| `NOT` unknown | Unknown |

**Remember:** A comparison with NULL is neither true nor false. `WHERE` keeps only what is true.

### 8. How does SQL Server compare NULL?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** NULL means that the value is missing or unknown. A comparison with it returns unknown, even `NULL = NULL`. `WHERE` keeps only rows where the condition is true, so such rows disappear silently. That's why I test with `IS NULL`, and since SQL Server 2022 I can use `IS DISTINCT FROM` when NULL should count as a value.

**"WHERE keeps only true. Is it the same for a CHECK constraint?"**

No, and that surprises people. A `CHECK` rejects a row only if the condition is *false*. So `CHECK (Price > 0)` accepts a NULL price. If the price is required, the column also needs `NOT NULL`.

**"Two NULLs aren't equal. Why does GROUP BY put them into one group?"**

Because grouping doesn't ask "are they equal?" but "are they distinguishable?" `GROUP BY`, `DISTINCT` and `UNION` treat NULLs as not distinct from each other. The same goes for `EXCEPT` and `INTERSECT`. So the rule depends on the operation: comparisons say unknown, and set operations put NULLs together.

**"May a column with a UNIQUE constraint hold several NULLs?"**

In SQL Server, only one. The second one fails:

```text
Msg 2627, Level 14, State 1, Line 3
Violation of UNIQUE KEY constraint 'UQ__#Users____A9D10534CDA7CAAD'. Cannot insert
duplicate key in object 'dbo.#Users'. The duplicate key value is (<NULL>).
The statement has been terminated.
```

If many users may have no email address, I create a unique index with a filter: `CREATE UNIQUE INDEX ... WHERE Email IS NOT NULL`. In PostgreSQL, a unique column accepts many NULLs by default, so this matters when a system moves.

**"Would you allow NULL in your tables?"**

Yes, where "unknown" or "not yet" is a real state, for example the delivery date of an open order. I make a column `NOT NULL` by default and need a reason for the opposite. Replacing NULL with 0 or 1900-01-01 only hides the problem, because those values take part in sums and comparisons.

### 9. How do you find customers without orders?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** With `NOT EXISTS`. For each customer, it asks whether an order exists, and it isn't disturbed by NULL. A left join with `WHERE o.OrderId IS NULL` gives the same result. I avoid `NOT IN` with a subquery, because a single NULL in the subquery makes the whole result empty.

```sql
SELECT Name
FROM   Customers
WHERE  CustomerId NOT IN (SELECT CustomerId FROM Orders);
```

**Predict.** Elif has never ordered. What does this query return?

```text
Name
----
(no rows)
```

Nothing at all, and no error. The version with `NOT EXISTS` finds her:

```sql
SELECT c.Name
FROM   Customers AS c
WHERE  NOT EXISTS (SELECT 1 FROM Orders AS o
                   WHERE  o.CustomerId = c.CustomerId);
```

```text
Name
----
Elif
```

**"Why does one NULL empty the whole result?"**

`5 NOT IN (1, 2, NULL)` means `5 <> 1 AND 5 <> 2 AND 5 <> NULL`. The last part is unknown. True and unknown gives unknown, so the row isn't kept. This happens for every customer. The NULL comes from order 108, the guest.

**"Then I add WHERE CustomerId IS NOT NULL to the subquery. Is NOT IN fine now?"**

The result is correct then. But it depends on everybody remembering it. Often the column is `NOT NULL` today, and somebody allows NULL a year later for guest orders. The query then breaks far away from the change. `NOT EXISTS` stays right.

**"Is IN dangerous, too?"**

Not in this way. `1 IN (1, NULL)` is true, because one match is enough. For a value that isn't in the list, the answer is unknown instead of false, and `WHERE` drops the row in both cases.

**"Which of the versions is fastest?"**

`NOT EXISTS` and the left join usually need similar work. SQL Server can turn `NOT EXISTS` directly into an *anti join*, which stops at the first match. `NOT IN` on a column that allows NULL needs extra checks, so it can be slower as well. I choose `NOT EXISTS` because it says what I mean, and I look at the plan if the tables are large.

### 10. How do ISNULL and COALESCE differ?

**Say this:** Both replace NULL. `COALESCE` is standard SQL and takes any number of values, and it returns the first one that isn't NULL. `ISNULL` belongs to SQL Server, takes two, and gives the result the type of the first one. So `ISNULL` can cut off a text.

```sql
DECLARE @code varchar(3) = NULL;
SELECT ISNULL(@code, 'unknown')   AS WithIsNull,
       COALESCE(@code, 'unknown') AS WithCoalesce;
```

```text
WithIsNull  WithCoalesce
----------  ------------
unk         unknown
```

`@code` holds three characters, so `ISNULL` returns three.

**"Is there a trap in COALESCE as well?"**

Its type comes from the value with the [highest type precedence](https://learn.microsoft.com/sql/t-sql/language-elements/coalesce-transact-sql). `COALESCE(Name, 0)` tries to turn the name into a number and fails, because `int` ranks above text. It's also only a short form of `CASE`, so a subquery inside it can be run twice.

**"Would you write WHERE COALESCE(City, '') = @city?"**

No. A function around the column usually prevents an index on `City` from being used to find the rows, because the index is sorted by `City` and not by the result of the function. I write `WHERE City IS NOT DISTINCT FROM @city` on SQL Server 2022 or later. Before that, I write `City = @city OR (City IS NULL AND @city IS NULL)`.

**"How do you avoid a division by zero?"**

With `NULLIF`: `Total / NULLIF(Quantity, 0)`. `NULLIF` turns 0 into NULL, and dividing by NULL gives NULL instead of an error. Then the report can decide how to show "no value".

## 4. Grouping and counting

*Asked in 19 of the 32 sources*

`GROUP BY` puts the cards into piles, and only **one summary card per pile** goes on. That explains the most common error:

```sql
SELECT Department, Name, MAX(Salary) AS Highest
FROM   Employees
GROUP BY Department;
```

```text
Msg 8120, Level 16, State 1, Line 1
Column 'Employees.Name' is invalid in the select list because it is not contained in
either an aggregate function or the GROUP BY clause.
```

The Sales pile holds three names. Which one should stand on the summary card? SQL Server doesn't guess. Each column in `SELECT` must either be in `GROUP BY` or be summarised by a function such as `MAX`, `SUM` or `COUNT`.

Counting deserves a closer look, because there are several things to count:

```sql
SELECT COUNT(*)                   AS AllRows,
       COUNT(City)                AS WithCity,
       COUNT(DISTINCT City)       AS Cities
FROM   Customers;

SELECT COUNT(*) AS Orders, SUM(Amount) AS Total
FROM   Orders
WHERE  CustomerId = 5;
```

**Predict.** Five customers, one of them without a city, two from Delhi. And what is the sum of no orders at all?

```text
AllRows  WithCity  Cities
-------  --------  ------
      5         4       3

Orders  Total
------  -----
     0   NULL
```

`COUNT(*)` counts cards. `COUNT(City)` counts cards on which the field is filled in. `COUNT(DISTINCT City)` counts different values. Elif has no orders, so the count is 0, but the **sum is NULL**.

**Remember:** `COUNT(*)` counts rows, `COUNT(column)` counts values. `SUM` of nothing is NULL, not 0.

### 11. What is the difference between WHERE and HAVING?

**Say this:** `WHERE` removes single rows before they are grouped. `HAVING` removes whole groups afterwards, so it can use `COUNT` or `SUM`. If a condition doesn't need the group, I put it in `WHERE`, because then fewer rows have to be grouped.

**"Can you use HAVING without GROUP BY?"**

Yes. Then all rows form one group. `SELECT COUNT(*) FROM Orders HAVING COUNT(*) > 5` returns one row or none.

**"Find the customers with at least two orders of 60 euros or more. Which condition goes where?"**

The amount belongs to a single order, so it goes into `WHERE Amount >= 60`. "At least two" belongs to the group, so it goes into `HAVING COUNT(*) >= 2`. If I mixed them up, I'd answer a different question.

**"Is it really faster in WHERE?"**

It can be. An index can help to find only the matching rows, and the server groups less. For a simple condition on a grouping column, the optimizer often moves it from `HAVING` to `WHERE` by itself. I still write it where it belongs, because it's clearer.

### 12. What do COUNT(*), COUNT(1) and COUNT(column) count?

**Say this:** `COUNT(*)` and `COUNT(1)` both count rows, and there is no difference in speed. `COUNT(column)` counts only the rows in which this column isn't NULL. This matters after a left join: `COUNT(*)` says 1 for a customer without orders, and `COUNT(o.OrderId)` says 0.

```sql
SELECT c.Name,
       COUNT(o.OrderId)                                  AS Orders,
       COUNT(CASE WHEN o.Amount >= 100 THEN 1 END)       AS BigOrders,
       COALESCE(SUM(o.Amount), 0)                        AS Total
FROM   Customers AS c
LEFT JOIN Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY c.Name;
```

```text
Name  Orders  BigOrders   Total
----  ------  ---------  ------
Asha       3          1  220.00
Ben        2          0  160.00
Chen       1          1  190.00
Dana       1          1  150.00
Elif       0          0     .00
```

**"Why did you write COALESCE around the SUM?"**

Because Elif's sum would be NULL. For a report, 0 is what people expect. `COUNT` never returns NULL, so it needs no help.

**"What does the CASE inside COUNT do?"**

`CASE` returns 1 for a large order and, without an `ELSE`, NULL for all others. `COUNT` skips the NULLs. So several counts with different conditions fit into one pass over the table.

**"Why do you group by CustomerId as well as Name?"**

Two customers can have the same name. If I grouped by name only, they'd be merged into one person. I group by the key and add the name because I want to show it.

**"What is AVG if some values are NULL?"**

`AVG` ignores them, in the sum and in the count. For the ratings 4, NULL and 2, the average is 3 and not 2. If a missing rating should count as 0, I must say so with `COALESCE`. A second trap is the type: the average of the whole numbers 1 and 2 is 1 in SQL Server, because `AVG` of `int` returns `int`. I multiply by 1.0 or convert first.

### 13. What is the difference between DISTINCT and GROUP BY?

**Say this:** `DISTINCT` removes repeated rows from the result. `GROUP BY` makes groups so that I can calculate something for each one. Without an aggregate, both can return the same rows, usually with the same plan. I use `DISTINCT` for "each value once" and `GROUP BY` when I need a count or a sum.

**"Does SELECT DISTINCT Name, City apply to the name only?"**

No, to the whole row. The combination of name and city must be different. People who want "one row per name" need a rule for *which* row, and that's a job for `ROW_NUMBER` in chapter 7.

**"A colleague adds DISTINCT to every report. What do you say?"**

I ask which duplicates it removes, and where they come from. Usually, a join multiplies the rows, as in chapter 2. Then `DISTINCT` hides the cause, costs a sort or a hash table, and doesn't repair the sums.

### 14. How do you turn rows into columns?

**Say this:** With conditional aggregation: one `SUM(CASE WHEN ... THEN ... END)` for each column. `PIVOT` does the same in a shorter form, but it's less flexible. In both cases, the columns must be known when I write the query. If they aren't, I need dynamic SQL, or I leave the layout to the application.

```sql
SELECT p.Name,
       SUM(CASE WHEN o.OrderDate <  '2026-01-08' THEN l.Quantity ELSE 0 END) AS Early,
       SUM(CASE WHEN o.OrderDate >= '2026-01-08' THEN l.Quantity ELSE 0 END) AS Late
FROM   Products   AS p
JOIN   OrderLines AS l ON l.ProductId = p.ProductId
JOIN   Orders     AS o ON o.OrderId = l.OrderId
GROUP BY p.Name
ORDER BY p.Name;
```

```text
Name    Early  Late
------  -----  ----
Bell        2     2
Helmet      1     2
Lamp        3     3
Lock        0     3
```

**"New months appear by themselves. How do you handle that?"**

First I ask whether the database has to do it. Rows with month, product and amount are easy to turn into columns in the application or in Excel. If the database must do it, I build the column list from the data, protect each name with `QUOTENAME`, and run the text with `sp_executesql`. Chapter 12 explains why the protection matters.

**"How do you add a total row to a report?"**

```sql
SELECT CASE WHEN GROUPING(Department) = 1 THEN N'All' ELSE Department END
           AS Department,
       COUNT(*)    AS People,
       SUM(Salary) AS Salaries
FROM   Employees
GROUP BY ROLLUP (Department)
ORDER BY GROUPING(Department), Department;
```

```text
Department  People  Salaries
----------  ------  --------
Office           1      9000
Sales            3     17000
Warehouse        3     12000
All              7     38000
```

`ROLLUP` adds the total in the same query. In the total row, `Department` is NULL, and `GROUPING` returns 1 there, so it can't be confused with a department that is really NULL. `GROUPING SETS` lets me choose exactly which subtotals I want.

**"And the other way round: several rows into one text?"**

```sql
SELECT o.OrderId,
       STRING_AGG(p.Name, ', ') WITHIN GROUP (ORDER BY p.Name) AS Items
FROM   Orders     AS o
JOIN   OrderLines AS l ON l.OrderId = o.OrderId
JOIN   Products   AS p ON p.ProductId = l.ProductId
WHERE  o.OrderId <= 104
GROUP BY o.OrderId
ORDER BY o.OrderId;
```

```text
OrderId  Items
-------  ------------------
    101  Bell, Helmet
    102  Lamp
    103  Lamp
    104  Helmet, Lamp, Lock
```

`STRING_AGG` has existed since SQL Server 2017. In older code, the same is done with `FOR XML PATH('')`. `STRING_SPLIT` goes the other way and turns a text into rows.

## 5. Subqueries, EXISTS and APPLY

*Asked in 18 of the 32 sources*

Sometimes the clerk must answer a small question before the big one: "Who earns more than the average of their department?" The small question depends on the card in the clerk's hand, because each department has its own average. This is a **correlated subquery**:

```sql
SELECT e.Name, e.Department, e.Salary
FROM   Employees AS e
WHERE  e.Salary > (SELECT AVG(x.Salary * 1.0)
                   FROM   Employees AS x
                   WHERE  x.Department = e.Department)
ORDER BY e.Department, e.Name;
```

```text
Name  Department  Salary
----  ----------  ------
Kim   Sales         6000
Leo   Sales         6000
Nils  Warehouse     4500
```

The inner query uses `e.Department` from the outer one. Logically, it's answered again for each employee.

A subquery can also hide a mistake. `Products` has no column `CustomerId`:

```sql
-- Products has no column CustomerId. What happens?
SELECT Name
FROM   Customers
WHERE  CustomerId IN (SELECT CustomerId FROM Products);
```

**Predict.** Does this fail, return nothing, or return something?

```text
Name
----
Asha
Ben
Chen
Dana
Elif
```

It returns **all** customers. SQL Server doesn't find `CustomerId` in `Products`, so it looks in the outer query and finds it there. The condition becomes "is this customer's number equal to itself?" With a `DELETE` in front, the whole table would be gone.

**Remember:** Give each column its table alias, `p.CustomerId`. Then this mistake becomes an error instead of a wrong result.

### 15. What is a correlated subquery?

**Say this:** A subquery that uses a column of the outer query. A normal subquery can be run by itself, and a correlated one can't. Logically, it runs once for each outer row, for example "the average salary of this employee's department". The optimizer often turns it into a join, so it isn't slow by definition.

**"So when is it slow?"**

When the server really has to repeat it for each row and has no index that helps. Then 100,000 outer rows mean 100,000 searches. I see it in the plan as a loop with a high number of executions on the inner side.

**"Can you write the same query without a correlated subquery?"**

Yes, with a window function: `AVG(Salary * 1.0) OVER (PARTITION BY Department)` in a CTE, and the comparison outside. Chapter 7 shows the pattern. It reads the table once.

**"What if a subquery after '=' returns two rows?"**

Then the query fails while it's running, here because two orders have the amount 80:

```sql
SELECT Name
FROM   Customers
WHERE  CustomerId = (SELECT CustomerId FROM Orders WHERE Amount = 80);
```

```text
Msg 512, Level 16, State 1, Line 1
Subquery returned more than 1 value. This is not permitted when the subquery follows
=, !=, <, <= , >, >= or when the subquery is used as an expression.
```

It's a dangerous kind of error, because it depends on the data. The query works for months, until a second order with the same amount exists. If several rows are possible, I use `IN` or `EXISTS`. If I need one of them, I say which one, with `TOP (1)` and a unique `ORDER BY`.

### 16. When do you use EXISTS, IN or a JOIN?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** `EXISTS` answers "is there at least one?" and never multiplies my rows. `IN` is easy to read for a short list or a simple subquery. A `JOIN` is right when I also need columns from the other table. For "is there none?", I use `NOT EXISTS`, because of the NULL problem with `NOT IN`.

**"Is EXISTS faster than IN?"**

People say so, but for the positive form SQL Server usually creates the same plan for both, called a *semi join*. It stops at the first match for each row. So I choose what reads better.

**"Why not always use a JOIN and add DISTINCT?"**

"Customers who have ordered" with a join returns Asha three times. `DISTINCT` removes the copies again, but the server has created and compared them for nothing. `EXISTS` never creates them.

**"To check whether rows exist, is COUNT(*) > 0 bad?"**

In a test with a million rows, `IF (SELECT COUNT(*) ...) > 0` read 3 pages, exactly like `IF EXISTS`. The optimizer recognised what was meant. But when the count was first stored in a variable, the server had to count everything and read 2,610 pages. So `EXISTS` is the safe habit, because it doesn't rely on the optimizer.

### 17. What do CROSS and OUTER APPLY do?

**Say this:** `APPLY` runs the right side once for each row of the left side, and the right side can use the columns of that row. A normal join can't do that. I use it for "the newest order of each customer" and for calling a table-valued function. `CROSS APPLY` drops rows without a result, and `OUTER APPLY` keeps them with NULL, like inner and left join.

```sql
SELECT c.Name, last.OrderId, last.OrderDate, last.Amount
FROM   Customers AS c
OUTER APPLY (SELECT TOP (1) o.OrderId, o.OrderDate, o.Amount
             FROM   Orders AS o
             WHERE  o.CustomerId = c.CustomerId
             ORDER BY o.OrderDate DESC, o.OrderId DESC) AS last
ORDER BY c.Name;
```

```text
Name  OrderId  OrderDate   Amount
----  -------  ----------  ------
Asha      106  2026-01-12   60.00
Ben       105  2026-01-09   80.00
Chen      104  2026-01-08  190.00
Dana      107  2026-01-13  150.00
Elif     NULL  NULL          NULL
```

**"Couldn't ROW_NUMBER do the same?"**

Yes, and chapter 7 does it. The two read the data differently. `APPLY` makes one search in the index per customer. `ROW_NUMBER` reads all orders once and numbers them.

**"Which one is faster?"**

It depends on how many orders each customer has. In a test with a million orders and a fitting index, 1,000 customers had 1,000 orders each, and the two were close: 3,228 page reads with `APPLY` and 2,610 with `ROW_NUMBER`. With fewer customers and more orders each, `APPLY` wins, because it skips more. With many customers and few orders each, one pass over the table wins. Without an index on customer and date, `APPLY` can be very slow.

**"What does 'the right side can use the columns of that row' mean? Isn't that the same as ON?"**

`ON` compares two finished tables. In `APPLY`, the right side doesn't exist until there is a left row. `TOP (1) ... WHERE o.CustomerId = c.CustomerId` has a different answer for each customer, and a join can't say that.

### 18. What is the difference between UNION and UNION ALL?

**Say this:** Both put two results under each other. `UNION` removes duplicates, and `UNION ALL` keeps every row. Removing duplicates costs extra work, so I use `UNION ALL` unless I really want them removed.

```sql
SELECT
    (SELECT COUNT(*) FROM (SELECT City FROM Customers
         UNION ALL SELECT N'Delhi') AS x)              AS UnionAll,
    (SELECT COUNT(*) FROM (SELECT City FROM Customers
         UNION     SELECT N'Delhi') AS x)              AS UnionOnly;

SELECT CustomerId FROM Orders
EXCEPT
SELECT CustomerId FROM Customers;
```

```text
UnionAll  UnionOnly
--------  ---------
       6          4

CustomerId
----------
      NULL
```

**"UNION removed two rows here, but we added only one duplicate. Why?"**

`UNION` makes the *whole* result distinct, not only the overlap. Asha and Dana both live in Delhi, so Delhi was already there twice. Together with the added row, that makes three, and one remains.

**"What do EXCEPT and INTERSECT do?"**

`EXCEPT` returns the rows of the first query that aren't in the second. `INTERSECT` returns the rows that are in both. Both compare whole rows and treat two NULLs as the same. In the example, `EXCEPT` finds the NULL of the guest order.

**"How do you check that two tables hold the same data?"**

I run `A EXCEPT B` and `B EXCEPT A`. That compares only distinct rows. If both tables have a primary key, it's enough, because no row can be there twice. Without a key, I group by all columns first, add `COUNT(*)`, and compare those results. The same number of rows isn't proof: 1, 1, 2 and 1, 2, 2 have three rows each and the same distinct values.

## 6. Common table expressions

*Asked in 14 of the 32 sources*

Long order slips are hard to read. A **common table expression**, or **CTE**, gives a step a name, so that you can read the query from top to bottom:

```sql
WITH CustomerTotals AS (
    SELECT CustomerId, SUM(Amount) AS Total
    FROM   Orders
    WHERE  CustomerId IS NOT NULL
    GROUP BY CustomerId
),
Average AS (
    SELECT AVG(Total) AS AverageTotal FROM CustomerTotals
)
SELECT c.Name, t.Total
FROM   CustomerTotals AS t
CROSS JOIN Average    AS a
JOIN   Customers      AS c ON c.CustomerId = t.CustomerId
WHERE  t.Total > a.AverageTotal
ORDER BY t.Total DESC;
```

```text
Name   Total
----  ------
Asha  220.00
Chen  190.00
```

"First the total of each customer, then the average of these totals, then the customers above it." You can say the query aloud in the order in which it's written.

It looks as if the clerk calculated `CustomerTotals` and kept the result on a tray. Let's test it with `NEWID()`, which creates a new random value each time:

```sql
WITH Ticket AS (SELECT NEWID() AS Id)
SELECT CASE WHEN a.Id = b.Id THEN 'the same' ELSE 'different' END AS Result
FROM   Ticket AS a CROSS JOIN Ticket AS b;
```

**Predict.** `Ticket` has one row and is used twice. Are the two values the same?

```text
Result
---------
different
```

They are different, so the step ran twice. A CTE is **a name for a query**, not a stored result. SQL Server puts the text of the CTE in each place where the name is used.

**Remember:** A CTE makes a query readable. It stores nothing, and if you use it twice, it can run twice.

### 19. What is a CTE, and when do you use one instead of a subquery?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A CTE is a named query that exists only for the next statement. I use it to divide a long query into steps, to filter on a window function, and for recursion. For performance, it's normally the same as a subquery, because SQL Server doesn't store its result. If I need the result several times, a temp table can be better.

**"A colleague says CTEs are faster, because the result is kept in memory. Is that right?"**

No, although many people think so. In a test, a CTE that adds up a million orders read 2,610 pages. When the query joined this CTE with itself, it read 5,220, twice as many. Some other databases can store a CTE, for example PostgreSQL with `MATERIALIZED`. SQL Server has no such option.

**"When would you use a temp table instead?"**

When I use the result more than once, when it's expensive to calculate, or when the plan is bad because the optimizer guesses the number of rows wrongly in a long query. A temp table has a real number of rows and statistics, so the second part gets a better estimate. Chapter 11 goes deeper.

**"Can you change data through a CTE?"**

Yes. `DELETE` and `UPDATE` on a CTE change the table behind it, as long as SQL Server can tell which row is meant. That's the usual way to delete duplicates, in chapter 10.

**"Why do some people write ;WITH?"**

If something stands before `WITH` in the same batch, the statement before it must end with a semicolon. People put it in front of `WITH` so that it can't be forgotten. The clean way is to end every statement with one.

### 20. How does a recursive CTE work?

**Say this:** It's a CTE that uses its own name. The first part finds the start, for example the employee without a manager. The second part joins the table with the rows found in the last round, and `UNION ALL` connects the two. It repeats until a round finds nothing. I use it for hierarchies, such as an organisation, categories or parts lists.

```sql
WITH Team AS (
    SELECT EmployeeId, Name, 0 AS Level,
           CAST(Name AS nvarchar(200)) AS Line
    FROM   Employees
    WHERE  ManagerId IS NULL                       -- 1. the start

    UNION ALL

    SELECT e.EmployeeId, e.Name, t.Level + 1,
           CAST(t.Line + N' > ' + e.Name AS nvarchar(200))
    FROM   Employees AS e
    JOIN   Team      AS t ON t.EmployeeId = e.ManagerId   -- 2. the next level
)
SELECT Level, Line
FROM   Team
ORDER BY Line;
```

```text
Level  Line
-----  ----------------
    0  Ivy
    1  Ivy > Jon
    1  Ivy > Kim
    2  Ivy > Kim > Leo
    1  Ivy > Mia
    2  Ivy > Mia > Nils
    2  Ivy > Mia > Omar
```

Round 1 finds Ivy. Round 2 finds everybody who reports to Ivy. Round 3 finds everybody who reports to the people of round 2, and round 4 finds nobody, so it ends.

**"Does the second part see all rows found so far?"**

No, only the rows of the **last round**. That's why Ivy's direct reports aren't found again in round 3. SQL Server also doesn't allow `SUM` or `GROUP BY` there.

**"What happens if the data contains a circle?"**

Then a round always finds somebody. Here, Ivy reports to Leo, who is below her:

```sql
UPDATE Employees SET ManagerId = 4 WHERE EmployeeId = 1;  -- Ivy now reports to Leo

WITH Team AS (
    SELECT EmployeeId, ManagerId FROM Employees WHERE EmployeeId = 1
    UNION ALL
    SELECT e.EmployeeId, e.ManagerId
    FROM   Employees AS e
    JOIN   Team      AS t ON t.EmployeeId = e.ManagerId
)
SELECT COUNT(*) AS People FROM Team;
```

```text
Msg 530, Level 16, State 1, Line 3
The statement terminated. The maximum recursion 100 has been exhausted before
statement completion.
```

The default limit is 100 rounds. `OPTION (MAXRECURSION n)` changes it, and 0 removes it.

**"So you'd set MAXRECURSION to 0 for a deep hierarchy?"**

Not without another protection, because a circle would then run until something is full. I set a limit that fits the data. To find circles, I carry the path along, as in the column `Line` above but with IDs and separators, and stop when a person already appears in it.

**"The hierarchy has a million rows and is read all the time. Is recursion still right?"**

I'd think about storing the path. The type `hierarchyid`, a path column or a table with all pairs of ancestor and descendant makes reading fast. The price is more work when somebody moves in the tree. For data that changes rarely and is read often, that's a good trade.

**"Would you use recursion to create a list of numbers or dates?"**

No, `GENERATE_SERIES` is simpler and faster. It has existed since SQL Server 2022.

## 7. Window functions: ranking

*Asked in 21 of the 32 sources, more than almost anything else*

"Who has the highest salary in each department?" `GROUP BY` answers with 6000 for Sales, but the names are gone, because each pile became one summary card.

A **window function** works differently. The cards stay on the desk. The clerk looks at a group of cards and writes a number **in the corner of each one**.

![GROUP BY returns one card per pile. A window function keeps every card and adds a number](images/group-or-window.svg)

*GROUP BY answers with piles. A window function answers on each card.*

The words after `OVER` say which cards the clerk looks at:

- `PARTITION BY Department`: only the cards of the same department.
- `ORDER BY Salary DESC`: in this order.

Three functions give out places, and they differ only when there is a tie:

```sql
SELECT Name, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC, EmployeeId) AS RowNo,
       RANK()       OVER (ORDER BY Salary DESC)             AS Rnk,
       DENSE_RANK() OVER (ORDER BY Salary DESC)             AS DenseRnk
FROM   Employees
WHERE  Department <> N'Warehouse'
ORDER BY RowNo;
```

**Predict.** Kim and Leo both earn 6000. Which place does Jon get in each column?

```text
Name  Salary  RowNo  Rnk  DenseRnk
----  ------  -----  ---  --------
Ivy     9000      1    1         1
Kim     6000      2    2         2
Leo     6000      3    2         2
Jon     5000      4    4         3
```

| Function | What it does with a tie | After the tie |
| --- | --- | --- |
| `ROW_NUMBER` | Gives different numbers anyway | Goes on counting |
| `RANK` | Same place | Leaves a gap, as in sport |
| `DENSE_RANK` | Same place | Leaves no gap |

**Remember:** `GROUP BY` reduces the rows. A window function keeps them and adds something to each.

### 21. What is the difference between ROW_NUMBER, RANK and DENSE_RANK?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** All three number rows in the order I give. `ROW_NUMBER` gives each row its own number, even in a tie. `RANK` gives the same place to equal values and then leaves a gap. `DENSE_RANK` gives the same place and leaves no gap. I use `ROW_NUMBER` when I need exactly one row, and `DENSE_RANK` for "the three highest salaries".

**"Two rows are equal. Which one gets ROW_NUMBER 1?"**

Either of them, and it can change from one run to the next. So I add a unique column to the `ORDER BY` inside `OVER`, such as the ID. Then the result is the same every time. This matters most when the number decides what gets deleted.

**"When would you choose RANK?"**

When the gap means something. If two people are first, the next one is third, because two people are better. That's how sport results and "top 10 percent" lists work.

**"What does NTILE do?"**

`NTILE(4)` divides the rows into four groups that are as equal as possible. If the rows don't divide evenly, the first groups get one row more. Seven employees in three groups give 3, 2 and 2. It cuts by position, so two people with the same salary can land in different groups.

### 22. How do you find the second highest salary?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** First I ask what should happen with ties. Usually, "second highest" means the second highest *value*. Then I use `DENSE_RANK` in descending order and keep place 2. For exactly this question, `MAX` below the `MAX` is also fine, but `DENSE_RANK` works for any place and for each department.

```sql
SELECT MAX(Salary) AS SecondHighest
FROM   Employees
WHERE  Salary < (SELECT MAX(Salary) FROM Employees);

SELECT DISTINCT Salary AS SecondHighest
FROM  (SELECT Salary, DENSE_RANK() OVER (ORDER BY Salary DESC) AS Place
       FROM   Employees) AS ranked
WHERE  Place = 2;
```

```text
SecondHighest
-------------
         6000

SecondHighest
-------------
         6000
```

**"Why not ORDER BY Salary DESC with OFFSET 1 ROW?"**

Because it counts rows and not values. If two people shared the highest salary, the second row would show the highest salary again. It's right only with `SELECT DISTINCT Salary`.

**"What do your two queries return if there is no second salary?"**

They behave differently. The first one returns a row with NULL, because `MAX` of nothing is NULL. The second one returns no row at all. I ask which one the caller expects, because code that reads one value can stumble over an empty result.

**"Make it work for the Nth highest salary."**

I replace the 2 with a parameter. With `MAX` around it, the answer is NULL when there is no Nth salary. Task 4 in chapter 17 does exactly that.

### 23. How do you get the top two salaries in each department?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I number the rows within each department with a window function, in a CTE, and filter on the number outside. `PARTITION BY` starts again for each department. With `DENSE_RANK`, I get everybody who has one of the two highest salaries. With `ROW_NUMBER`, I get exactly two people.

```sql
WITH Ranked AS (
    SELECT Department, Name, Salary,
           DENSE_RANK() OVER (PARTITION BY Department
                              ORDER BY Salary DESC) AS Place
    FROM   Employees
)
SELECT Department, Name, Salary, Place
FROM   Ranked
WHERE  Place <= 2
ORDER BY Department, Place, Name;
```

```text
Department  Name  Salary  Place
----------  ----  ------  -----
Office      Ivy     9000      1
Sales       Kim     6000      1
Sales       Leo     6000      1
Sales       Jon     5000      2
Warehouse   Nils    4500      1
Warehouse   Mia     4000      2
```

**"The product owner says: 'But Sales has three people now.'"**

Then the words weren't clear, and it's better to notice it in the interview than in production. "The two highest salaries" gives three people. "Two people" needs `ROW_NUMBER` and a rule for who wins a tie, for example the longer time in the company. I ask before I write.

**"How do you get the newest order of each customer?"**

It's the same pattern: `ROW_NUMBER() OVER (PARTITION BY CustomerId ORDER BY OrderDate DESC, OrderId DESC)`, and keep number 1. `MAX(OrderDate)` with `GROUP BY` returns only the date. To get the rest of the row, I'd have to join again, and two orders on the same day would both match.

**"What index helps this query?"**

One that already holds the rows in the needed order: first the columns of `PARTITION BY`, then those of `ORDER BY`, and the other needed columns included. Then the server doesn't have to sort. The [documentation](https://learn.microsoft.com/sql/t-sql/queries/select-over-clause-transact-sql) recommends the same order of key columns.

### 24. Why can't you use a window function in WHERE?

**Say this:** Because of the logical order. `WHERE` decides which cards stay on the desk, and window functions are calculated afterwards, in `SELECT`. The number doesn't exist yet. So I calculate it in a CTE or subquery and filter outside.

```text
Msg 4108, Level 15, State 1, Line 3
Windowed functions can only appear in the SELECT or ORDER BY clauses.
```

**"What would go wrong if it were allowed?"**

It would be unclear what is numbered. If the filter removes rows, the numbers change, and then the filter would have to run again. The fixed order avoids this circle.

**"Does a filter in the outer query or in the inner query make a difference?"**

A big one. A `WHERE` inside removes rows *before* numbering, so places are given among the remaining rows. A filter outside removes them *after* numbering, so the places come from all rows. "Kim's place in the company" needs the filter outside.

**"Other databases have QUALIFY. Does SQL Server?"**

No. `QUALIFY` filters on window functions directly, for example in Snowflake and BigQuery. In SQL Server 2025, I still need the CTE.

## 8. Window functions: totals and neighbours

*Running totals, moving averages or frames were asked in 10 of the 32 sources*

The clerk walks along the cards with a finger and writes on each one how much has come in **up to here**. This is a **running total**. `SUM` with `OVER (ORDER BY ...)` does it, but look closely:

```sql
SELECT OrderId, OrderDate, Amount,
       SUM(Amount) OVER (ORDER BY OrderDate)              AS ByDefault,
       SUM(Amount) OVER (ORDER BY OrderDate, OrderId
                         ROWS UNBOUNDED PRECEDING)        AS WithRows
FROM   Orders
ORDER BY OrderDate, OrderId;
```

**Predict.** Orders 101 and 102 are from the same day. Do both columns show the same numbers?

```text
OrderId  OrderDate   Amount  ByDefault  WithRows
-------  ----------  ------  ---------  --------
    101  2026-01-05  120.00     200.00    120.00
    102  2026-01-05   80.00     200.00    200.00
    103  2026-01-06   40.00     240.00    240.00
    104  2026-01-08  190.00     430.00    430.00
    105  2026-01-09   80.00     510.00    510.00
    106  2026-01-12   60.00     570.00    570.00
    107  2026-01-13  150.00     750.00    720.00
    108  2026-01-13   30.00     750.00    750.00
```

In the first column, order 101 already shows 200, although only 120 had come in. The reason is the **frame**: the part of the cards that the clerk adds up.

- If you write only `ORDER BY`, the frame is `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`. `RANGE` means "up to this *value*", so all orders of the same day count together.
- `ROWS UNBOUNDED PRECEDING` means "up to this *card*".

Neither is wrong. The first says "sales until the end of this day", the second "sales until this order". Trouble starts when you get one and believe you have the other.

**Remember:** With `ORDER BY` in `OVER`, the default frame takes all equal values together. Write `ROWS` when you mean row by row.

### 25. How do you calculate a running total?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** With `SUM(Amount) OVER (ORDER BY OrderDate, OrderId ROWS UNBOUNDED PRECEDING)`. I write `ROWS` myself, because the default frame, `RANGE`, takes rows with the same sort value together. For a separate total for each customer, I add `PARTITION BY CustomerId`.

**"How would you start again each month?"**

I put the month into `PARTITION BY`, with the year, for example `PARTITION BY DATETRUNC(month, OrderDate)`. `DATETRUNC` has existed since SQL Server 2022. `YEAR(...)` and `MONTH(...)` do the same in older versions. With the month alone, January 2025 and January 2026 would be added together.

**"How was this done before window functions?"**

With a correlated subquery that adds up everything until the current row, or with a cursor. The subquery reads more and more rows for each row, so its work grows with the square of the number of rows. In a test with 100,000 rows, a cursor needed 1.8 to 2.2 seconds, and the window function 0.13 to 0.15 seconds.

**"A running total is needed for ten million rows on every page view. Still a window function?"**

It depends on what the page shows. If it's only the current balance, I store one number and change it in the same transaction as the booking. If it's the whole curve, I store the total of each day and calculate the running total over a few hundred days. In both cases, a check compares the stored numbers with the real sum from time to time.

**"Why not store the running total of each row?"**

Because one late order would change every row after it. With totals for each day, it changes one day. The price is that many sales update the same row for today. If that becomes a queue, I store only finished days and calculate today from the orders.

### 26. How do ROWS and RANGE differ?

**Say this:** `ROWS` counts single rows. `RANGE` works with values, so rows with the same sort value belong together. `RANGE` is the default when I write `ORDER BY` without a frame. It can give surprising totals with ties, and it can be slower, so I normally write `ROWS`.

**"How much slower?"**

In a test with a million rows, the default frame needed 8.8 to 13.6 seconds and `ROWS` needed 0.9 to 1.1 seconds, with the older way of working, *row mode*. With *batch mode*, which SQL Server chose by itself for the same query, both took about 0.1 seconds. So the difference may not show, but for normal tables batch mode needs compatibility level 150 and [Enterprise edition](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025?view=sql-server-ver17). The different results with ties always show.

**"Why is RANGE slower at all?"**

In row mode, SQL Server handles one row at a time and must find out where the equal values end. It keeps the rows in a work table in `tempdb` for that. In a test with 60,000 rows, `RANGE` read 361,141 pages from the work table, and `ROWS` read none. Batch mode handles hundreds of rows in one step and has its own operator for windows.

**"Can I write RANGE BETWEEN 7 PRECEDING for the last seven days?"**

Not in SQL Server. [`RANGE` accepts no number](https://learn.microsoft.com/sql/t-sql/queries/select-over-clause-transact-sql). I first create one row for each day, with 0 for days without orders, and then use `ROWS BETWEEN 6 PRECEDING AND CURRENT ROW`. Without the empty days, "seven rows" could cover three weeks. This query does it for three days:

```sql
WITH Calendar AS (
    SELECT DATEADD(day, value, CAST('2026-01-05' AS date)) AS Day
    FROM   GENERATE_SERIES(0, 8)
),
Days AS (
    SELECT c.Day, COALESCE(SUM(o.Amount), 0) AS Total
    FROM   Calendar AS c
    LEFT JOIN Orders AS o ON o.OrderDate = c.Day
    GROUP BY c.Day
)
SELECT Day, Total,
       CAST(AVG(Total) OVER (ORDER BY Day ROWS BETWEEN 2 PRECEDING
                             AND CURRENT ROW) AS decimal(10, 2)) AS ThreeDays
FROM   Days
ORDER BY Day;
```

```text
Day          Total  ThreeDays
----------  ------  ---------
2026-01-05  200.00     200.00
2026-01-06   40.00     120.00
2026-01-07     .00      80.00
2026-01-08  190.00      76.67
2026-01-09   80.00      90.00
2026-01-10     .00      90.00
2026-01-11     .00      26.67
2026-01-12   60.00      20.00
2026-01-13  180.00      80.00
```

**"Why is the first average 200 and not empty?"**

At the start, the frame holds only one row, and `AVG` divides by what is there. If a report should show only full windows, I also count the rows in the same frame and return NULL until there are three.

**"LAST_VALUE returns the current row. Is that a bug?"**

No, it's the default frame again. It ends at the current row, so the last value up to here is the row itself:

```sql
SELECT Name, Salary,
       LAST_VALUE(Name) OVER (ORDER BY Salary, EmployeeId)  AS Surprise,
       LAST_VALUE(Name) OVER (ORDER BY Salary, EmployeeId
           ROWS BETWEEN UNBOUNDED PRECEDING
                    AND UNBOUNDED FOLLOWING)                AS HighestPaid
FROM   Employees
WHERE  Department = N'Warehouse'
ORDER BY Salary;
```

```text
Name  Salary  Surprise  HighestPaid
----  ------  --------  -----------
Omar    3500  Omar      Nils
Mia     4000  Mia       Nils
Nils    4500  Nils      Nils
```

I either write the full frame, or I turn the sort around and use `FIRST_VALUE`.

### 27. What do LAG and LEAD do?

**Say this:** `LAG` gets a value from a **previous row**, and `LEAD` gets a value from a **next row**, based on the `ORDER BY` inside `OVER (...)`. I use them to compare adjacent rows, such as day-over-day change or the time until the next event, without writing a self join.

```sql
LAG (column, offset, default)  OVER (PARTITION BY ... ORDER BY ...)
LEAD(column, offset, default)  OVER (PARTITION BY ... ORDER BY ...)
```

- `offset` defaults to `1` (rows back/forward); `default` defaults to `NULL` (when no neighbor exists).
- `PARTITION BY` is optional and restarts the lookup per group (e.g., per customer).

| Function | Reads | First row | Last row | Common use |
| --- | --- | --- | --- | --- |
| `LAG` | Previous row | `NULL` | Prior row | Day-over-day change, previous event |
| `LEAD` | Next row | Next row | `NULL` | Gap until next order or event |

Comparing each day's total sales with the previous row in `Days`:

```sql
WITH Days AS (
    SELECT OrderDate, SUM(Amount) AS Total
    FROM   Orders
    GROUP BY OrderDate
)
SELECT OrderDate, Total,
       LAG(Total) OVER (ORDER BY OrderDate)         AS DayBefore,
       Total - LAG(Total) OVER (ORDER BY OrderDate) AS Change
FROM   Days
ORDER BY OrderDate;
```

```text
OrderDate    Total  DayBefore   Change
----------  ------  ---------  -------
2026-01-05  200.00       NULL     NULL
2026-01-06   40.00     200.00  -160.00
2026-01-08  190.00      40.00   150.00
2026-01-09   80.00     190.00  -110.00
2026-01-12   60.00      80.00   -20.00
2026-01-13  180.00      60.00   120.00
```

`LEAD` works in the opposite direction on the same syntax. Replacing `LAG(Total)` with `LEAD(Total)` would read the **next** row's `Total` instead (for `2026-01-05`, that is `40.00` from `2026-01-06`; for the last row `2026-01-13`, there is no next row, so it returns `NULL`). Question 30 shows a full `LEAD` query with its SQL Server output to find missing order dates.

**"The first value from LAG is NULL. How do you change that?"**

Pass the third argument as the default, for example `LAG(Total, 1, 0)`. Before doing that, check whether `0` makes business sense: if day 1 shows `0` as the previous day's total, `Total - 0` looks like a growth of `200`, even though there is nothing to compare against. For percentage or change reports, keeping `NULL` is usually more accurate.

**"January 7 has no orders. What does LAG return for January 8?"**

It returns `2026-01-06` (`40.00`), not `0`, because `LAG` moves by **row count**, not by calendar date. If the requirement means "the previous calendar day", you first need one row per calendar day (with `0` for days that have no orders), just like the moving average example in Question 26. Always clarify this in an interview, because the query runs without error while answering the wrong question.

**"Can you use a frame like ROWS BETWEEN with LAG or LEAD?"**

No. `LAG` and `LEAD` always read a single row at the given `offset`. They do not accept a `ROWS` or `RANGE` frame clause.

**"Why does ORDER BY still need to be unique with LAG and LEAD?"**

If two rows tie on the `ORDER BY` column, SQL Server can put them in either order, so which row counts as "previous" or "next" becomes unpredictable. Adding a tie-breaker column such as `OrderId` makes the result deterministic.

### Extra pattern: percentage of the total

Another common window-function interview question is showing each group's share of the overall total in a single query. It does not use `LAG` or `LEAD`, but uses `OVER ()` with empty parentheses:

```sql
SELECT p.Name, SUM(l.Quantity * l.Price) AS Sales,
       CAST(100.0 * SUM(l.Quantity * l.Price)
            / SUM(SUM(l.Quantity * l.Price)) OVER () AS decimal(5, 1)) AS Pct
FROM   OrderLines AS l
JOIN   Products   AS p ON p.ProductId = l.ProductId
GROUP BY p.Name
ORDER BY Sales DESC;
```

```text
Name     Sales   Pct
------  ------  ----
Helmet  270.00  36.0
Lamp    240.00  32.0
Lock    180.00  24.0
Bell     60.00   8.0
```

- The inner `SUM(l.Quantity * l.Price)` runs during `GROUP BY` and produces one total per product.
- The outer `SUM(...) OVER ()` runs after grouping and adds all product totals together, without collapsing the rows.

## 9. Gaps and islands

*Asked in 9 of the 32 sources*

"On how many days in a row did the customer log in?" An island is a run of days without a break, and a gap lies between two islands. The trick for finding islands looks like magic until you see the numbers:

```sql
SELECT LoginDay,
       ROW_NUMBER() OVER (ORDER BY LoginDay) AS RowNo,
       DATEADD(day, -ROW_NUMBER() OVER (ORDER BY LoginDay), LoginDay) AS DayMinusRow
FROM   Logins
WHERE  CustomerId = 1
ORDER BY LoginDay;
```

**Predict.** What happens to the last column when a day is missing?

```text
LoginDay    RowNo  DayMinusRow
----------  -----  -----------
2026-01-05      1  2026-01-04
2026-01-06      2  2026-01-04
2026-01-07      3  2026-01-04
2026-01-09      4  2026-01-05
2026-01-10      5  2026-01-05
```

As long as the days follow each other, the date and the row number both grow by one, so their **difference stays the same**. When a day is missing, the date jumps and the row number doesn't. So the difference is a name for the island, and we can group by it:

```sql
WITH Marked AS (
    SELECT CustomerId, LoginDay,
           DATEADD(day, -ROW_NUMBER() OVER (PARTITION BY CustomerId
                                            ORDER BY LoginDay), LoginDay) AS Island
    FROM   Logins
)
SELECT CustomerId, MIN(LoginDay) AS FirstDay, MAX(LoginDay) AS LastDay,
       COUNT(*) AS Days
FROM   Marked
GROUP BY CustomerId, Island
ORDER BY CustomerId, FirstDay;
```

```text
CustomerId  FirstDay    LastDay     Days
----------  ----------  ----------  ----
         1  2026-01-05  2026-01-07     3
         1  2026-01-09  2026-01-10     2
         2  2026-01-05  2026-01-05     1
         2  2026-01-07  2026-01-07     1
```

**Remember:** In a run without a break, date minus row number stays the same. Group by that difference.

### 28. How do you find the longest streak?

**Say this:** I number the days of each customer with `ROW_NUMBER`, and subtract this number from the date. Within a streak, the result is the same, so I group by it and count. Then I take the largest count for each customer.

**"What if a customer logs in twice on one day?"**

Then the row number grows and the date doesn't, and the island breaks. I remove the duplicates first with `DISTINCT`, or I use `DENSE_RANK` instead of `ROW_NUMBER`, because it gives the same number to the same day. Then I must also count with `COUNT(DISTINCT LoginDay)`, or the double login makes the streak a day too long.

**"Is there a more general way?"**

Yes, with two steps. `LAG` compares each row with the one before, and a flag says whether a new island starts here. A running sum of the flags numbers the islands. It's longer, but it works with every rule that needs only the row before, as the next question shows.

### 29. How do you group visits into sessions with a limit of 30 minutes?

**Say this:** For each visit, I look at the visit before with `LAG`. If there is none, or if more than 30 minutes have passed, a new session starts, and I set a flag to 1. A running sum of the flags gives each session its number. Then I group by customer and session.

```sql
WITH Flagged AS (
    SELECT CustomerId, VisitedAt,
           CASE WHEN VisitedAt <= DATEADD(minute, 30,
                     LAG(VisitedAt) OVER (PARTITION BY CustomerId
                                          ORDER BY VisitedAt))
                THEN 0 ELSE 1 END AS IsNew              -- 1. does a session start?
    FROM   Visits
),
Numbered AS (
    SELECT CustomerId, VisitedAt,
           SUM(IsNew) OVER (PARTITION BY CustomerId ORDER BY VisitedAt
                            ROWS UNBOUNDED PRECEDING) AS SessionNo   -- 2. count
    FROM   Flagged
)
SELECT CustomerId, SessionNo, COUNT(*) AS Visits,
       DATEDIFF(minute, MIN(VisitedAt), MAX(VisitedAt)) AS Minutes
FROM   Numbered
GROUP BY CustomerId, SessionNo                          -- 3. one row per session
ORDER BY CustomerId, SessionNo;
```

```text
CustomerId  SessionNo  Visits  Minutes
----------  ---------  ------  -------
         1          1       3       25
         1          2       2       20
         2          1       1        0
         2          2       1        0
```

**"A session of 0 minutes? Is that right?"**

It's what the data says: one visit, so the first and the last are the same. How long the person stayed after the last click is unknown. For an average session length, I'd ask whether such sessions count, because they pull the number down.

**"Why did you compare with DATEADD and not with DATEDIFF?"**

`DATEDIFF(minute, a, b)` counts how often the clock passes a full minute, not how much time lies between. From 10:00:59 to 10:01:00 it says 1. With `DATEADD`, I compare exact points in time.

**"Late events arrive an hour later. What happens to your session numbers?"**

They can change. One late visit can connect two sessions into one. So I don't use the session number as a lasting key. I calculate the sessions of an open period again, for example the last two days, and treat older ones as closed. The first visit of a session makes a better key, but it can move, too.

### 30. How do you find missing days or overlapping bookings?

**Say this:** For gaps, `LEAD` gives me the next day, and if it's more than one day later, there is a gap in between. For overlaps, I join the table with itself: two periods overlap if each one starts before the other one ends.

```sql
WITH Pairs AS (
    SELECT OrderDate AS Day,
           LEAD(OrderDate) OVER (ORDER BY OrderDate) AS NextDay
    FROM  (SELECT DISTINCT OrderDate FROM Orders) AS days
)
SELECT DATEADD(day, 1, Day)      AS GapStarts,
       DATEADD(day, -1, NextDay) AS GapEnds
FROM   Pairs
WHERE  NextDay > DATEADD(day, 1, Day)
ORDER BY GapStarts;
```

```text
GapStarts   GapEnds
----------  ----------
2026-01-07  2026-01-07
2026-01-10  2026-01-11
```

```sql
SELECT a.BookingId AS First, b.BookingId AS Second, a.Room
FROM   Bookings AS a
JOIN   Bookings AS b
       ON  b.Room = a.Room
       AND b.BookingId > a.BookingId       -- each pair once
       AND a.StartsAt < b.EndsAt
       AND b.StartsAt < a.EndsAt;
```

```text
First  Second  Room
-----  ------  ----
    1       2  Blue
```

**"Bookings 2 and 3 meet at 11:00. Why isn't that an overlap?"**

Because I treat the end as not included. A period from 9:30 *until* 11:00 leaves 11:00 free. With `<=`, meetings that follow each other would count as a conflict. I use this "start included, end excluded" rule for all periods, because then they fit together without gaps.

**"Would this query prevent double bookings?"**

No. It finds them afterwards. If two people book at the same moment, both can check, both find the room free, and both insert.

**"Then how do you prevent them?"**

A unique constraint compares equal values, and two overlapping periods aren't equal. So everybody who wants this room must stand in one line. I lock the row of the room first, and only then look and insert. This needs a table `Rooms` with one row for each room:

```sql
CREATE OR ALTER PROCEDURE BookRoom
    @BookingId int, @Room nvarchar(20), @From datetime2(0), @To datetime2(0)
AS
BEGIN
    SET NOCOUNT, XACT_ABORT ON;
    DECLARE @locked nvarchar(20);
    BEGIN TRANSACTION;

    SELECT @locked = Room FROM Rooms WITH (UPDLOCK) WHERE Room = @Room;
    IF @locked IS NULL THROW 50021, 'This room does not exist.', 1;

    INSERT INTO Bookings (BookingId, Room, StartsAt, EndsAt)
    SELECT @BookingId, @Room, @From, @To
    WHERE  NOT EXISTS (SELECT 1 FROM Bookings AS b
                       WHERE  b.Room = @Room
                         AND  b.StartsAt < @To AND @From < b.EndsAt);
    IF @@ROWCOUNT = 0 THROW 50020, 'The room is taken.', 1;

    COMMIT;
END;
```

In a test, eight sessions tried to book the same 2,000 time slots. Without the first `SELECT`, there were 488 to 1,114 overlapping pairs. With it, there were none. It works under `READ COMMITTED`, the default, and only if every program books in this way. If the rooms have fixed slots of an hour, a unique constraint on room and slot is simpler and safer.

**"Merge the bookings of a room into blocks of busy time."**

It's the pattern with the flag again, but the row before isn't enough, because a long booking can cover several short ones. I compare the start with the latest end of *all* earlier rows:

```sql
WITH AllBookings AS (
    SELECT Room, StartsAt, EndsAt FROM Bookings
    UNION ALL                                      -- a short one inside a long one
    SELECT N'Blue', '2026-01-05 09:10', '2026-01-05 09:20'
),
Flagged AS (
    SELECT *, CASE WHEN StartsAt <= MAX(EndsAt) OVER (PARTITION BY Room
                        ORDER BY StartsAt, EndsAt
                        ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING)
                   THEN 0 ELSE 1 END AS IsNew
    FROM   AllBookings
),
Numbered AS (
    SELECT *, SUM(IsNew) OVER (PARTITION BY Room ORDER BY StartsAt, EndsAt
                               ROWS UNBOUNDED PRECEDING) AS Block
    FROM   Flagged
)
SELECT Room, MIN(StartsAt) AS BusyFrom, MAX(EndsAt) AS BusyUntil
FROM   Numbered
GROUP BY Room, Block
ORDER BY Room, BusyFrom;
```

```text
Room  BusyFrom             BusyUntil
----  -------------------  -------------------
Blue  2026-01-05 09:00:00  2026-01-05 12:00:00
Red   2026-01-05 09:00:00  2026-01-05 12:00:00
```

## 10. Changing data safely

*Duplicates, `MERGE`, `DELETE` or identity values were asked in 21 of the 32 sources*

Reading the wrong cards is annoying. Changing the wrong cards is worse. Two habits help: let SQL Server **show what it changed**, and put the check **into the change itself**.

```sql
UPDATE Products
SET    Stock = Stock - 1
OUTPUT inserted.Name, deleted.Stock AS Before, inserted.Stock AS After
WHERE  ProductId = 1 AND Stock > 0;
```

```text
Name    Before  After
------  ------  -----
Helmet       5      4
```

In an `UPDATE`, `deleted` is the card before the change and `inserted` is the card after it. `OUTPUT` returns both. And `AND Stock > 0` means that the last helmet can't be sold twice: looking and taking are one statement.

If two sessions run it at the same time for the last helmet, the second one waits for the first. Then it looks at the new stock, finds 0 and changes nothing. The application checks how many rows were changed.

**Remember:** Don't read, decide and then write. Put the condition into the `UPDATE`, and check how many rows it changed.

### 31. How do you find and delete duplicate rows?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** To find them, I group by the columns that should be unique and use `HAVING COUNT(*) > 1`. To delete them, I number the rows of each group with `ROW_NUMBER` in a CTE and delete all numbers above 1. The `ORDER BY` decides which row stays. Afterwards, I add a unique constraint, so that they can't come back.

```sql
CREATE TABLE #Signups (Email varchar(50), SignedUp date);
INSERT INTO #Signups VALUES
    ('asha@shop.test', '2026-01-01'), ('ben@shop.test',  '2026-01-02'),
    ('asha@shop.test', '2026-01-03'), ('asha@shop.test', '2026-01-03');

WITH Numbered AS (
    SELECT *, ROW_NUMBER() OVER (PARTITION BY Email
                                 ORDER BY SignedUp DESC) AS RowNo
    FROM   #Signups
)
DELETE FROM Numbered
OUTPUT deleted.Email, deleted.SignedUp
WHERE  RowNo > 1;

SELECT Email, SignedUp FROM #Signups ORDER BY Email;
```

```text
Email           SignedUp
--------------  ----------
asha@shop.test  2026-01-03
asha@shop.test  2026-01-01

Email           SignedUp
--------------  ----------
asha@shop.test  2026-01-03
ben@shop.test   2026-01-02
```

The first list shows what was deleted, and the second what stayed.

**"The two rows from January 3 are completely identical. Which one was deleted?"**

It doesn't matter here, because nobody can tell them apart. So this way works even without a primary key. If the rows differ in another column, I need a rule, for example "keep the newest and then the highest ID".

**"The table is in production, and other tables point to it. Just run it?"**

No. First I look at what would be deleted, with `SELECT` instead of `DELETE`. Rows in other tables may point to the duplicates, so I move those to the row that stays. I keep a copy of the deleted rows with `OUTPUT ... INTO`, and I do it all in a transaction, tested on a copy beforehand.

**"There are 50 million duplicates. What changes?"**

One huge `DELETE` fills the transaction log and can lock the whole table for a long time. I'd write the keys of the wrong rows into a temp table once, because numbering 50 million rows again in each round is slow. Then I delete by key in portions. The loop looks the same as for old log entries:

```sql
DECLARE @limit datetime2 = DATEADD(year, -2, SYSUTCDATETIME());
DECLARE @rows int = 1;
WHILE @rows > 0
BEGIN
    DELETE TOP (4000) FROM Logs WHERE CreatedAt < @limit;
    SET @rows = @@ROWCOUNT;
END;
```

Each round is its own short transaction. The loop needs an index that starts with `CreatedAt`, or it searches the whole table each time.

**"Why 4,000 and not 100,000?"**

SQL Server first locks single rows. At [about 5,000 locks in one statement](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide), it can swap them for one lock on the whole table, which is called *lock escalation*. In a test, deleting 4,000 rows held 4,000 row locks, and deleting 20,000 held one lock on the table. Then everybody else waits.

**"Where did the duplicates come from?"**

I have to know that, because otherwise I clean up again next month. Often it's a retry after a timeout, or a check like "does it exist?" before the insert, which fails when two run at once. The unique constraint is the only protection that always holds.

### 32. How do you update one table from another?

**Say this:** In SQL Server, with `UPDATE ... FROM` and a join. I must make sure that each row finds at most one partner. If it finds several, SQL Server uses one of them without an error, and I can't say which one.

```sql
ALTER TABLE Products ADD LastOrder int NULL;
GO
UPDATE p
SET    p.LastOrder = l.OrderId
FROM   Products   AS p
JOIN   OrderLines AS l ON l.ProductId = p.ProductId;

SELECT Name, LastOrder FROM Products WHERE ProductId = 1;
```

```text
Name    LastOrder
------  ---------
Helmet        101
```

Orders 101, 104 and 107 all contain a helmet. "Last order" should be 107, and the table says 101.

**"How do you make it safe?"**

I bring the source to one row per product first, here with `MAX(OrderId)` and `GROUP BY ProductId`. Then there is nothing to choose.

**"Would MERGE have warned you?"**

Yes, and that's a real advantage of it. `MERGE` compares a source with a target, and says what to do with a row that matches and with one that doesn't:

```sql
MERGE Products AS p
USING OrderLines AS l ON l.ProductId = p.ProductId
WHEN MATCHED THEN
    UPDATE SET LastOrder = l.OrderId;
```

```text
Msg 8672, Level 16, State 1, Line 1
The MERGE statement attempted to UPDATE or DELETE the same row more than once. This
happens when a target row matches more than one source row. A MERGE statement cannot
UPDATE/DELETE the same row of the target table multiple times. Refine the ON clause
to ensure a target row matches at most one source row, or use the GROUP BY clause to
group the source rows.
```

So here the mistake becomes an error and not a random value.

### 33. How do you write an "insert or update"?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The simple way, "if it exists, update, else insert", is wrong when two sessions run at once. Both see nothing, and both insert. I first try the `UPDATE` with a lock that also covers a missing row, and insert if no row was changed, all in one transaction. A unique constraint protects the table in any case.

```sql
BEGIN TRANSACTION;
UPDATE Counters WITH (UPDLOCK, SERIALIZABLE)
SET    Hits += 1
WHERE  Id = @id;
IF @@ROWCOUNT = 0
    INSERT INTO Counters (Id, Hits) VALUES (@id, 1);
COMMIT;
```

Error handling is left out here. Task 11 in chapter 17 has the complete procedure.

**"MERGE does it in one statement. Isn't that safe by itself?"**

No. One statement is atomic, which means that it happens completely or not at all. But it still looks first and writes later, and another session can get in between. In a test, eight sessions counted up the same 3,000 IDs at the same time. The table had a primary key, and each version ran three times:

| Method | Duplicate key errors in 24,000 calls |
| --- | --- |
| `IF EXISTS ... UPDATE ELSE INSERT` | 2 to 4 |
| `MERGE` | 8 to 27 |
| `MERGE` with `HOLDLOCK` | 0 |
| `UPDATE` with `UPDLOCK, SERIALIZABLE`, then `INSERT` | 0 |

The plain `MERGE` wasn't better than the simple version. In this test, it was worse. The [documentation](https://learn.microsoft.com/sql/t-sql/statements/merge-transact-sql) recommends `HOLDLOCK` where keys are both inserted and updated.

**"What do the two hints do?"**

`SERIALIZABLE`, or `HOLDLOCK`, which means the same, also locks the *place* where the row would be, so nobody can insert it meanwhile. `UPDLOCK` makes sure that only one session at a time holds this lock with the intention to write. An `UPDATE` takes such a lock by itself, so here the hint only makes the intention clear. If I began with a `SELECT`, I'd need it: two sessions could both read and then wait for each other, which is a deadlock.

**"Then why not use the locks everywhere?"**

They make others wait. For one row and a short transaction, that's fine. If nearly all calls find the row, a plain `UPDATE` first and an `INSERT` only when needed is enough, if I catch the duplicate key error and try the update once more. Without a primary key or unique index on the ID, the locks cover far more than one place, and everything gets slow.

**"Can you catch the duplicate key and update in the same transaction?"**

Not with `XACT_ABORT ON`. The error breaks the transaction, and in a test the second `UPDATE` failed with error 3930. I must roll back and start again. So I use this version only for a single step with its own short transaction.

**"Do you use MERGE at all?"**

For loading a table from a staging table, with inserts, updates and deletes in one go and nobody else writing, it's convenient. For a simple insert or update in a busy system, I prefer two clear statements. The documentation itself says that at scale, `MERGE` might bring complicated concurrency issues.

### 34. What is the difference between DELETE, TRUNCATE and DROP?

**Say this:** `DELETE` removes rows, with a `WHERE` if I want, and writes each row to the log. `TRUNCATE` empties the whole table quickly, because it gives back whole pages and logs only that. `DROP` removes the table itself. `TRUNCATE` also resets the identity counter, and it doesn't start triggers.

**"Can you roll back a TRUNCATE?"**

Yes, in SQL Server you can, inside a transaction. Many lists say the opposite. In a test, the rows were back after `ROLLBACK`. It logs less, but it does log which pages were given back.

**"When does TRUNCATE not work?"**

When [a foreign key of another table points to it](https://learn.microsoft.com/en-us/sql/t-sql/statements/truncate-table-transact-sql), even if that table is empty. It also needs the right to alter the table, which a normal application user shouldn't have.

### 35. How do you get the ID of a new row?

**Say this:** With `SCOPE_IDENTITY()` for one row, or with the `OUTPUT` clause, which also works for several rows. I avoid `@@IDENTITY`, because it returns the last value of my session from *any* table, for example from a table that a trigger has filled.

```sql
CREATE TABLE Notes (NoteId int IDENTITY(1, 1) PRIMARY KEY, Text nvarchar(50));
CREATE TABLE NotesLog (LogId int IDENTITY(500, 1) PRIMARY KEY, NoteId int);
GO
CREATE TRIGGER LogNote ON Notes AFTER INSERT AS
    INSERT INTO NotesLog (NoteId) SELECT NoteId FROM inserted;
GO
INSERT INTO Notes (Text) VALUES (N'Hello');
SELECT SCOPE_IDENTITY() AS ScopeIdentity, @@IDENTITY AS LastIdentity;
```

```text
ScopeIdentity  LastIdentity
-------------  ------------
            1           500
```

The note has the ID 1. `@@IDENTITY` returned the 500 of the log table.

**"And for several rows?"**

```sql
CREATE TABLE #New (NewId int IDENTITY(1, 1) PRIMARY KEY, City nvarchar(50));

INSERT INTO #New (City)
OUTPUT inserted.NewId, inserted.City
SELECT DISTINCT City FROM Customers WHERE City IS NOT NULL;
```

```text
NewId  City
-----  ------
    1  Delhi
    2  Izmir
    3  London
```

I return a column that identifies the row together with its ID. I don't rely on the order of the rows.

**"Sequence or identity?"**

An identity belongs to one table, and the number is created during the insert. A sequence is an object of its own: with `NEXT VALUE FOR`, I can get the number before the insert and share it between tables. Both can leave gaps.

**"And MAX(Id)?"**

That's a race. Another session can insert between my insert and my `MAX`, and I'd get its ID.

**"Are identity values always without gaps?"**

No. If an insert is rolled back, its number is lost, and after a restart of the server, numbers can be skipped. [Even uniqueness needs a primary key or a unique index](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql-identity-property). For invoice numbers that must have no gaps, I need a counter table that is locked and increased in the same transaction. The price is that invoices are then created one after another.

## 11. Temp tables and table variables

*Asked in 9 of the 32 sources*

Some results are needed more than once, so the clerk puts them on a **tray**. SQL Server has two kinds. A **temp table**, `#Name`, is almost a real table. A **table variable**, `@Name`, is a variable that holds rows.

Before the clerk plans the work, somebody must estimate how many cards each step will bring. For that, SQL Server keeps **statistics**: a small summary of the values in a column, with how many rows there are and how they are spread. If few rows are expected, it searches one by one. If many are expected, it reads the whole table once.

Many people say: "The table variable is in memory, and the temp table is on disk." Both are kept in the system database `tempdb`, and both can stay in memory if there's room. The real differences lie elsewhere. Here is one of them:

```sql
CREATE TABLE #Temp (Id int);
DECLARE @Variable TABLE (Id int);

BEGIN TRANSACTION;
INSERT INTO #Temp     VALUES (1);
INSERT INTO @Variable VALUES (1);
ROLLBACK;

SELECT (SELECT COUNT(*) FROM #Temp)     AS InTempTable,
       (SELECT COUNT(*) FROM @Variable) AS InTableVariable;
```

**Predict.** What is left in each one after the `ROLLBACK`?

```text
InTempTable  InTableVariable
-----------  ---------------
          0                1
```

The table variable kept its row, because a rollback doesn't touch variables.

| | Temp table `#T` | Table variable `@T` |
| --- | --- | --- |
| Statistics about the values | Yes | No |
| Rows expected by the optimizer | From statistics | One below compatibility level 150, then the real number at the first compilation |
| Indexes | Any, also later | Only in the declaration |
| After `ROLLBACK` | Undone | Kept |
| Visible in called procedures | Yes | No, only as a parameter |
| Lives until | The procedure or connection ends | The batch or procedure ends |

**Remember:** For a few rows, take either. For many rows or a complicated query afterwards, take a temp table, because the optimizer knows what's in it.

### 36. What is the difference between a temp table and a table variable?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** The most important difference is that a temp table has statistics and a table variable doesn't. So the optimizer can estimate how many rows match, and choose a better plan. I use a table variable for a few rows, and a temp table for larger sets or when I join it with other tables. And a rollback undoes a temp table, but not a table variable.

**"What goes wrong when the optimizer doesn't know the number of rows?"**

It chooses the wrong tool. In a test, a table variable with 50,000 rows was joined with a million orders. With the behaviour of SQL Server 2017, the optimizer expected **one** row, so it planned one search in the big table, and did 50,000 of them. With the temp table, it expected 50,000 and read both tables once, side by side.

**"Hasn't Microsoft fixed that?"**

Partly. Since [SQL Server 2019, at compatibility level 150](https://learn.microsoft.com/en-us/sql/t-sql/data-types/table-transact-sql), the statement is compiled only when the table variable is already filled. In the same test on SQL Server 2025, the estimate was the correct 50,000. But it knows only the *number* of rows and nothing about the values, so a filter such as `WHERE Status = 'open'` is still a guess. And the plan is kept: if the first call has 10 rows and the next one 100,000, the plan for 10 is used again.

**"Can statistics be wrong?"**

Yes. They are often made from a sample, and they get old when the data changes. Then the estimate is far from the real number, and I can see both in the actual plan.

**"When is the table variable the better choice?"**

For a handful of rows, as a parameter for a list, and when something must survive a rollback, such as error details that I want to write to a log afterwards. In a procedure that runs thousands of times per second, it can also help that a table variable causes no recompiles.

**"What are ## tables?"**

Global temp tables. Every session can see them, and they disappear when the session that created them has ended and nobody uses them any more. Two users who run the same code get in each other's way, because the name exists only once. I hardly ever use them.

**"Two users run the same procedure with #Work. Do they share it?"**

No. Each session gets its own. SQL Server adds a hidden ending to the name.

**"Can a called procedure see my temp table?"**

Yes, a procedure can read the `#` tables of its caller. The other direction doesn't work: what is created inside disappears when that procedure ends.

```sql
CREATE OR ALTER PROCEDURE ReadShared AS SELECT Id AS SeenInside FROM #Shared;
GO
CREATE OR ALTER PROCEDURE MakeShared AS
BEGIN
    CREATE TABLE #Shared (Id int);
    INSERT INTO #Shared VALUES (7);
    EXEC ReadShared;
END;
GO
EXEC MakeShared;
SELECT Id FROM #Shared;
```

```text
SeenInside
----------
         7

Msg 208, Level 16, State 1, Line 2
Invalid object name '#Shared'.
```

It's practical, but it's also a hidden dependency: `ReadShared` works only if somebody has created `#Shared` before. A table-valued parameter makes the same thing visible.

### 37. How do you choose between a CTE, a temp table and a view?

**Say this:** A CTE is for one statement and only makes it readable. A temp table stores a result, so I use it when I need the result several times or want to divide a query that the optimizer handles badly. A view is a saved query with a name that many queries and people share.

**"You have a report with eight CTEs that runs for two minutes. What do you try first?"**

I look at the actual plan and search for the place where the estimated and the real number of rows are far apart. I store the result up to that point in a temp table. From there on, the optimizer works with real numbers. Before I do that, I check whether a join multiplies rows, or whether a filter can be applied earlier.

**"Isn't everything faster with temp tables then?"**

No. Filling them costs writing and reading, and the optimizer can no longer push a filter from the outer query into the first step. For a small, simple query, one statement is better. I measure both.

## 12. Stored procedures

*Stored procedures or dynamic SQL came up in 16 of the 32 sources*

A **stored procedure** is a named batch of SQL statements saved inside the database. Instead of sending the same five queries from the application every time, you call the procedure by name and pass its parameters.

```sql
CREATE OR ALTER PROCEDURE AddOrder
    @CustomerId int,
    @Amount     decimal(10, 2),
    @OrderId    int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerId = @CustomerId)
        RETURN 1;                                  -- 1: unknown customer

    SELECT @OrderId = MAX(OrderId) + 1 FROM Orders;    -- only for this example
    INSERT INTO Orders (OrderId, CustomerId, OrderDate, Amount)
    VALUES (@OrderId, @CustomerId, '2026-01-14', @Amount);
    RETURN 0;
END;
GO
DECLARE @id int, @status int;
EXEC @status = AddOrder @CustomerId = 5, @Amount = 75, @OrderId = @id OUTPUT;
SELECT @status AS Status, @id AS OrderId;
```

```text
Status  OrderId
------  -------
     0      109
```

A stored procedure can return data in three ways:

| Way | Used for |
| --- | --- |
| Result set (`SELECT`) | Returning one or more tables of rows to the caller |
| `OUTPUT` parameter | Returning single values, such as a newly created ID |
| `RETURN` code | Returning one integer status code (by convention, `0` means success) |

`SET NOCOUNT ON` stops SQL Server from sending the `"1 row affected"` message after each statement. Those extra messages add network traffic and can confuse older data-access libraries.

**Remember:** A stored procedure is a saved routine that can modify data, manage transactions, and handle errors. A function is a calculation meant to be used inside a query and cannot modify table data.

### 38. What is the difference between a stored procedure and a function?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** A stored procedure is called with `EXEC` and is meant for a unit of work: it can modify data, manage transactions, handle errors, and return multiple result sets. A function is called inside a query, returns a single value or a table, and cannot modify persistent tables.

| Feature | Stored procedure | Function (UDF) |
| --- | --- | --- |
| How it is called | `EXEC MyProc` | Inside `SELECT`, `WHERE`, `FROM`, or `APPLY` |
| Return value | Zero, one, or many result sets, plus `OUTPUT` parameters and integer `RETURN` | Always returns a value or a table |
| Can modify table data (`INSERT`/`UPDATE`/`DELETE`) | Yes | No (only local table variables inside the function) |
| Transactions & `TRY ... CATCH` | Supported | Not supported |
| Can call the other | Can call functions and other procedures | Cannot call regular stored procedures |

**"Why can't a function modify table data?"**

Because a function runs inside a query, and the query optimizer decides how many times and in what order it executes. If the function changed table data, the outcome would depend on the execution plan. SQL Server rejects `INSERT`, `UPDATE`, or `DELETE` on a regular table inside a function with error 443. Only a local table variable declared inside the function can be modified.

**"Can a function call a stored procedure?"**

No. A function can only call other functions and certain extended stored procedures. A stored procedure can call both functions and other procedures.

**"Can you join the result of a stored procedure in a query?"**

Not directly, because a stored procedure cannot sit in a `FROM` clause. If you need to join its output, you can capture it into a temp table using `INSERT INTO #T EXEC MyProcedure`, then join `#T`. If you need that often, an inline table-valued function is cleaner because you can join it directly.

**"Are stored procedures faster than queries from the application?"**

Not automatically. Parameterized queries from EF Core or `SqlCommand` also reuse cached execution plans. Where a stored procedure can be faster is **fewer network round trips**: five statements run in one database call instead of five separate calls.

### 39. Should business logic live in stored procedures?

**Say this:** I keep most business logic in the application because it is easier to version, unit test, and scale. I move logic into stored procedures when it processes large sets of data close to the database, when several steps must stay atomic inside the database, or when multiple applications share the exact same database contract. Data integrity constraints always belong in the database.

**"What are the arguments for stored procedures?"**

- Less data crosses the network when heavy filtering and aggregation happen on the database server.
- Permissions are easier to lock down: the application can get `EXECUTE` permission without direct rights on the base tables.
- A database engineer can tune a query inside the procedure without redeploying the application.
- A set-based SQL statement beats loading thousands of rows into C# to loop over them.

**"And what are the arguments against them?"**

- Business logic gets split across two places (application code and SQL), so changes must stay in sync.
- Unit testing, debugging, and code reviews are harder than in C#.
- The database server is usually the hardest tier to scale horizontally, so CPU-heavy logic there is expensive.
- Logic written in T-SQL locks you more tightly to SQL Server.

**"You inherit 800 stored procedures. Do you move them all into C#?"**

No. I start by putting all of them under version control and adding tests around the critical paths. New business logic goes into the application. Existing procedures only migrate when they change often, cause production problems, or block scaling. A stable procedure that rarely changes costs very little to leave alone.

**"How do you deploy a procedure change without downtime?"**

- Use `CREATE OR ALTER PROCEDURE` so it updates in one step while keeping existing permissions.
- Keep it backward-compatible while old and new application instances run side by side: add new parameters with default values first, and remove old parameters only in a later release.

### 40. How do you keep dynamic SQL safe?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** Dynamic SQL is a query that I build as text and then run. I need it when the *structure* changes, for example the sort column or the filters. Values go in as parameters with `sp_executesql`, never by joining strings. Names of columns or tables can't be parameters, so I check them against a fixed list and wrap them with `QUOTENAME`.

```sql
CREATE OR ALTER PROCEDURE FindUnsafe @name nvarchar(100) AS
BEGIN
    DECLARE @sql nvarchar(max) =
        N'SELECT Name, City FROM Customers WHERE Name = N''' + @name + N'''';
    EXEC (@sql);
END;
GO
CREATE OR ALTER PROCEDURE FindSafe @name nvarchar(100) AS
    EXEC sp_executesql
        N'SELECT Name, City FROM Customers WHERE Name = @n',
        N'@n nvarchar(100)', @n = @name;
GO
EXEC FindUnsafe @name = N'x'' OR 1 = 1 --';
EXEC FindSafe   @name = N'x'' OR 1 = 1 --';
```

**Predict.** Somebody types `x' OR 1 = 1 --` as a name. What does each procedure return?

```text
Name  City
----  ------
Asha  Delhi
Ben   London
Chen  NULL
Dana  Delhi
Elif  Izmir

Name  City
----  ----
(no rows)
```

The first procedure returned all customers. The input closed the text with its quote, added its own condition, and turned the rest into a comment. This is **SQL injection**. In the second procedure, the same input is only a strange name that nobody has.

**"A stored procedure protects against SQL injection. True?"**

Only if it doesn't build SQL from text itself. `FindUnsafe` *is* a stored procedure. The protection comes from parameters, not from the procedure.

**"Then replacing one quote with two is enough?"**

It works for values if everybody does it everywhere, and one forgotten place is enough for an attack. It doesn't help at all for numbers or column names, because there is no quote to break out of. Parameters solve it for all values at once.

**"Does sp_executesql have another advantage?"**

Yes, the plan can be used again. The text stays the same and only the parameters change, so SQL Server finds the stored plan. With joined strings, every name creates a new text and a new plan, which costs processor time and fills the plan cache.

**"Which rights does the dynamic part run with?"**

With the rights of the caller, not those of the procedure. With normal SQL in a procedure, the right to execute is enough, if the tables have the same owner. In dynamic SQL, the user suddenly needs rights on the tables themselves. That surprises many people. Signing the procedure or `EXECUTE AS` can solve it.

### 41. How do you write a search with many optional filters?

**Say this:** The short version is `WHERE (@CustomerId IS NULL OR CustomerId = @CustomerId)` for each filter. It's correct, but one plan has to fit all combinations, so it's often slow on large tables. I'd rather build the text from only the filters that are used, with parameters, or add `OPTION (RECOMPILE)` if the search doesn't run very often.

```sql
CREATE OR ALTER PROCEDURE SearchOrders
    @CustomerId int  = NULL,
    @From       date = NULL,
    @SortBy     sysname = N'OrderDate'
AS
BEGIN
    SET NOCOUNT ON;
    IF @SortBy IS NULL OR @SortBy NOT IN (N'OrderDate', N'Amount')
        THROW 50001, 'This column cannot be used for sorting.', 1;

    DECLARE @sql nvarchar(max) =
        N'SELECT OrderId, OrderDate, Amount FROM dbo.Orders WHERE 1 = 1';
    IF @CustomerId IS NOT NULL SET @sql += N' AND CustomerId = @CustomerId';
    IF @From       IS NOT NULL SET @sql += N' AND OrderDate >= @From';
    SET @sql += N' ORDER BY ' + QUOTENAME(@SortBy) + N', OrderId;';

    EXEC sp_executesql @sql,
        N'@CustomerId int, @From date',
        @CustomerId = @CustomerId, @From = @From;
END;
GO
EXEC SearchOrders @CustomerId = 1, @SortBy = N'Amount';
```

```text
OrderId  OrderDate   Amount
-------  ----------  ------
    103  2026-01-06   40.00
    106  2026-01-12   60.00
    101  2026-01-05  120.00
```

**"You pass @From although the text may not contain it. Is that allowed?"**

Yes. A parameter that is declared and not used does no harm, so the call can stay the same for every combination.

**"What is parameter sniffing?"**

When SQL Server compiles a procedure, it looks at the parameter values of this first call and creates a plan that fits them. The plan is kept for later calls. If the first customer has 3 orders and the next one a million, the plan can be bad for the second. The typical sign is "the same procedure is sometimes fast and sometimes slow".

**"Is sniffing bad then?"**

No, usually it's a help, because the plan fits real values. It hurts when the data is very uneven. Then I can use `OPTION (RECOMPILE)` for that statement, or an index that makes one plan good for both. SQL Server 2022 (compatibility level 160) can keep [several plans for one statement](https://learn.microsoft.com/sql/relational-databases/performance/parameter-sensitive-plan-optimization). SQL Server 2025 (level 170) does something similar for the pattern `@p IS NULL OR ...`, with [optional parameter plan optimization](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optional-parameter-optimization).

**"What does RECOMPILE cost?"**

A new compilation for each call, which needs processor time. For a report that runs once a minute, nobody notices. For a query that runs a thousand times per second, it can be the bigger problem.

**"The user wants to search for a part of a name. What changes?"**

`LIKE N'lock%'` can use an index, because the start is known. `LIKE N'%lock%'` can't jump anywhere and reads everything. For large texts, I'd use full-text search. And if the user may type `%`, `_` or `[`, I put each one in brackets, such as `[%]`, or it counts as a wildcard.

### 42. How do you pass a list of IDs?

**Say this:** With a table-valued parameter. I define a table type once, and the procedure takes it as a read-only parameter that I can join. From .NET, I pass a `DataTable` or a stream of records. For a simple list, a JSON array with `OPENJSON` also works and needs no extra type.

```sql
CREATE TYPE OrderIds AS TABLE (OrderId int PRIMARY KEY);
GO
CREATE OR ALTER PROCEDURE GetOrders @Ids OrderIds READONLY AS
    SELECT o.OrderId, o.Amount
    FROM   Orders AS o
    JOIN   @Ids   AS i ON i.OrderId = o.OrderId;
GO
DECLARE @wanted OrderIds;
INSERT INTO @wanted VALUES (101), (104);
EXEC GetOrders @Ids = @wanted;
```

```text
OrderId  Amount
-------  ------
    101  120.00
    104  190.00
```

**"Why not a text like '101,104'?"**

It works with `STRING_SPLIT`, but the types get lost, and somebody will build the query by joining strings. With a type, SQL Server checks that each value is a number, and the primary key in the type removes the question of duplicates.

**"Any limits?"**

The parameter must be `READONLY`, so the procedure can't change it. And like a table variable, it has no statistics. For thousands of rows, I copy it into a temp table first.

**"How does EF Core do it, for a Contains with a list?"**

It depends on the version, and I'd look at the SQL that is really sent. EF Core 8 began to send the list as one JSON parameter and to read it with `OPENJSON`. Before that, it wrote the values into the text, so each list created a new plan. [EF Core 10 sends one parameter for each value](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew) and fills the list up to certain lengths, so that there are fewer different texts. This also tells the optimizer how many values there are.

## 13. Functions and views

*Asked in 14 of the 32 sources*

A user-defined function (UDF) makes a query cleaner to read, such as `WithTax(Amount)`, but the hidden performance cost can be severe if SQL Server cannot inline it and has to execute it row by row.

In a test adding `Amount * 1.19` across a million orders (five runs per version):

| Version | Time |
| --- | --- |
| Inline expression written directly in the query | 0.30 to 0.39 seconds |
| Scalar UDF that SQL Server could inline | 0.35 to 0.38 seconds |
| Scalar UDF that SQL Server could **not** inline | 5.8 to 6.3 seconds |

Since SQL Server 2019, the engine can automatically **inline** many scalar UDFs directly into the main query. When a function violates one of the inlining rules, it quietly falls back to slow row-by-row execution.

**Remember:** A scalar UDF can fall back to running once per row. An inline table-valued function is always expanded into the query like a view.

### 43. Which types of functions are there, and which one do you prefer?

**Say this:** SQL Server has three types of user-defined functions: scalar functions, inline table-valued functions, and multi-statement table-valued functions. I prefer inline table-valued functions because the optimizer expands them directly into the main query and optimizes everything together.

| Type | What it returns | How the body works | Optimizer behavior | Typical performance |
| --- | --- | --- | --- | --- |
| **Scalar UDF** | A single value | `BEGIN ... END` block | Inlined when eligible (SQL Server 2019+); otherwise executed row by row | Fast if inlined; very slow if not |
| **Inline TVF** | A table | One single `RETURN (SELECT ...)` statement | Expanded into the outer query like a view | Usually best; supports predicate pushdown and parallelism |
| **Multi-statement TVF** | A table | Fills a table variable step by step in `BEGIN ... END` | Black box: optimizer cannot push filters inside | Often slower on large datasets |

Example of an inline table-valued function used with `CROSS APPLY`:

```sql
CREATE OR ALTER FUNCTION OrdersOf (@CustomerId int)
RETURNS TABLE
AS RETURN
    SELECT OrderId, OrderDate, Amount
    FROM   dbo.Orders
    WHERE  CustomerId = @CustomerId;
GO
SELECT c.Name, o.OrderId, o.Amount
FROM   Customers AS c
CROSS APPLY OrdersOf(c.CustomerId) AS o
WHERE  c.City = N'Delhi'
ORDER BY o.OrderId;
```

```text
Name  OrderId  Amount
----  -------  ------
Asha      101  120.00
Asha      103   40.00
Asha      106   60.00
Dana      107  150.00
```

Here are small examples of all three types. Each function answers the same shop question in a different shape.

**Scalar UDF: one value for one input.** This returns an order amount with 19 percent tax:

```sql
CREATE OR ALTER FUNCTION dbo.AmountWithTax (@Amount decimal(10, 2))
RETURNS decimal(12, 2)
AS
BEGIN
    RETURN @Amount * 1.19;
END;
GO

SELECT OrderId, dbo.AmountWithTax(Amount) AS TotalWithTax
FROM   dbo.Orders;
```

**Inline table-valued function: a table from one query.** It returns a customer's orders:

```sql
CREATE OR ALTER FUNCTION dbo.OrdersOf (@CustomerId int)
RETURNS TABLE
AS
RETURN
(
    SELECT OrderId, OrderDate, Amount
    FROM   dbo.Orders
    WHERE  CustomerId = @CustomerId
);
GO
```

Use it in `FROM` or `APPLY`, where the optimizer can expand its query into the caller:

```sql
SELECT c.Name, o.OrderId, o.Amount
FROM   dbo.Customers AS c
CROSS APPLY dbo.OrdersOf(c.CustomerId) AS o
WHERE  c.City = N'Delhi';
```

**Multi-statement table-valued function: a table filled in steps.** It declares a return table variable and inserts rows into it:

```sql
CREATE OR ALTER FUNCTION dbo.OrdersOfMulti (@CustomerId int)
RETURNS @Orders TABLE (
    OrderId   int           NOT NULL,
    OrderDate date          NOT NULL,
    Amount    decimal(10,2) NOT NULL
)
AS
BEGIN
    INSERT @Orders (OrderId, OrderDate, Amount)
    SELECT OrderId, OrderDate, Amount
    FROM   dbo.Orders
    WHERE  CustomerId = @CustomerId;

    RETURN;
END;
GO
```

It can be called with the same `CROSS APPLY` shape as `OrdersOf`, but the optimizer has less information about its contents. Use it only when the function really needs multiple statements; otherwise, the inline form usually gives the optimizer more room to choose a plan.

**"Why are scalar functions slow when they are not inlined?"**

According to the [Microsoft documentation](https://learn.microsoft.com/sql/relational-databases/user-defined-functions/scalar-udf-inlining), there are four reasons:

- The function is invoked once per row instead of set-based.
- The query optimizer has no accurate cost estimate for the function's internal work.
- Each statement inside the function executes separately without cross-statement optimization.
- The outer query is prevented from running in parallel across multiple CPU cores.

**"Didn't SQL Server 2019 solve this with scalar UDF inlining?"**

It helps many simple functions, but not all of them:

- The database needs compatibility level 150 or higher.
- Common constructs block inlining, such as `GETDATE()`, table variables, CTEs, and `STRING_AGG`.
- Checking `is_inlineable` in `sys.sql_modules` only tells you whether the function is **eligible**, not whether SQL Server actually inlined it. Always verify in the execution plan.

**"What is the problem with multi-statement table-valued functions?"**

- The optimizer cannot see inside the function body, so it cannot push `WHERE` filters down into it.
- Historically, it guessed a fixed row count (such as 100 rows), which caused bad join choices.
- Since SQL Server 2017, [interleaved execution](https://learn.microsoft.com/sql/relational-databases/performance/intelligent-query-processing-details) lets SQL Server run the function first in many `SELECT` queries to get the actual row count, though filters still cannot be pushed inside.

### Extra note: wrapping a column in a built-in function in WHERE

Even fast built-in functions can hurt performance when wrapped around an indexed column, such as `WHERE YEAR(OrderDate) = 2026`. That is a different issue from UDF overhead: it stops SQL Server from seeking an index on `OrderDate`. Rewrite it as a range check (`OrderDate >= '2026-01-01' AND OrderDate < '2027-01-01'`), which is called a **SARGable** predicate.

### 44. What is a view, and is it faster than the query inside it?

**Say this:** A view is a saved `SELECT` query with a name. A regular view stores no data and simply expands into the query that uses it, so it is not faster. I use views to simplify complex joins, keep a stable shape for reports when base tables change, and restrict which columns or rows certain users can see.

**"What about an indexed view?"**

An indexed view (one with a unique clustered index) physically stores its result, and SQL Server keeps it updated whenever the base tables change:

- **Benefit:** Reads and aggregations across millions of rows can be very fast.
- **Standard edition gotcha:** You must add `WITH (NOEXPAND)` in the query, or the optimizer may still read the base tables.
- **Trade-offs:** Writes become slower, hot summary rows can create lock contention, and strict rules apply (for example, no `LEFT JOIN` and no `MAX`).

**"Can you modify data through a view?"**

Yes, as long as the change affects columns in only one base table and SQL Server can unambiguously identify the rows. Adding `WITH CHECK OPTION` stops an `INSERT` or `UPDATE` that would make the row disappear from the view (for example, updating a customer's city from `Delhi` to `Paris` inside a Delhi-only view).

**"Our views are nested five levels deep. Is that a problem?"**

Usually yes. A query asking for two columns can end up scanning twelve tables because lower views joined them unnecessarily. The optimizer only drops unused joins when keys and constraints prove they cannot change the row count. For performance-critical queries, check the execution plan and query the base tables directly.

## 14. Errors and transactions in T-SQL

*Asked in 7 of the 32 sources*

A sale needs two changes: take three locks from the stock, and file the order. Either both must happen or neither. So the clerk works in **pencil** (`BEGIN TRANSACTION`) and goes over it in ink at the end (`COMMIT`), or rubs everything out (`ROLLBACK`).

What happens if the second step fails?

```sql
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 3 WHERE ProductId = 3;
INSERT INTO Orders VALUES (101, 1, '2026-01-14', 180);   -- 101 already exists
COMMIT;
GO
SELECT Stock FROM Products WHERE ProductId = 3;          -- it was 3
```

**Predict.** The `INSERT` breaks a primary key. What is the stock afterwards: 3 or 0?

```text
Msg 2627, Level 14, State 1, Line 3
Violation of PRIMARY KEY constraint 'PK_Orders'. Cannot insert duplicate key in
object 'dbo.Orders'. The duplicate key value is (101).
The statement has been terminated.
Stock
-----
    0
```

The stock is **0**, and there's no order. After this error, only the *statement* was undone. The batch went on, reached `COMMIT`, and wrote half of the work in ink. Now with one more line at the top:

```sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE Products SET Stock = Stock - 3 WHERE ProductId = 3;
INSERT INTO Orders VALUES (101, 1, '2026-01-14', 180);   -- 101 already exists
COMMIT;
GO
SELECT Stock FROM Products WHERE ProductId = 3;          -- it was 3
```

```text
Msg 2627, Level 14, State 1, Line 4
Violation of PRIMARY KEY constraint 'PK_Orders'. Cannot insert duplicate key in
object 'dbo.Orders'. The duplicate key value is (101).
Stock
-----
    3
```

`XACT_ABORT ON` tells SQL Server to roll back the whole transaction and stop when an error occurs. The default for normal code is `OFF`.

**Remember:** A transaction alone doesn't undo everything after an error. Use `SET XACT_ABORT ON` and `TRY ... CATCH` together.

### 45. How do you handle errors in a stored procedure?

*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*

**Say this:** I start with `SET NOCOUNT, XACT_ABORT ON`, and put the transaction inside `BEGIN TRY`. In `CATCH`, I first roll back if a transaction is open, then log the error, and then throw it again with `THROW`, so that the caller knows. I never swallow an error silently.

```sql
CREATE OR ALTER PROCEDURE SellLock @OrderId int, @CustomerId int AS
BEGIN
    SET NOCOUNT, XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 3 AND Stock > 0;
        IF @@ROWCOUNT = 0 THROW 50002, 'The lock is sold out.', 1;
        INSERT INTO Orders VALUES (@OrderId, @CustomerId, '2026-01-14', 60);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;             -- first undo
        INSERT INTO ErrorLog (Number, Message)     -- then write the log
        VALUES (ERROR_NUMBER(), ERROR_MESSAGE());
        THROW;                                     -- and tell the caller
    END CATCH;
END;
GO
EXEC SellLock @OrderId = 101, @CustomerId = 1;     -- 101 already exists
GO
SELECT (SELECT Stock FROM Products WHERE ProductId = 3) AS Stock,
       (SELECT COUNT(*) FROM ErrorLog)                  AS LoggedErrors,
       @@TRANCOUNT                                      AS OpenTransactions;
```

```text
Msg 2627, Level 14, State 1, Procedure SellLock, Line 8
Violation of PRIMARY KEY constraint 'PK_Orders'. Cannot insert duplicate key in
object 'dbo.Orders'. The duplicate key value is (101).
Stock  LoggedErrors  OpenTransactions
-----  ------------  ----------------
    3             1                 0
```

The table `ErrorLog` was created beforehand. The stock is still 3, the error is in the log, no transaction is open, and the caller got the message.

**"Why roll back before writing the log?"**

Because the log entry would otherwise belong to the transaction and be rubbed out with the rest. After some errors, the transaction also can't write any more, so the `INSERT` into the log would fail itself.

**"If XACT_ABORT rolls back anyway, why do you need CATCH?"**

For the log and for a clean end. With `TRY ... CATCH`, an error sends the code to `CATCH` with the transaction still open but broken, so I do the rollback there. And why `XACT_ABORT` when there's a `CATCH`? Because some errors never reach it. If the application stops waiting after a timeout, `CATCH` doesn't run. With `XACT_ABORT ON`, the transaction is rolled back then, too. Without it, it can stay open with its locks.

**"What does XACT_STATE tell you?"**

1 means that there is an open transaction that could still be committed. -1 means that it's broken and can only be rolled back. 0 means that there is none. In a test with `XACT_ABORT OFF`, a duplicate key left it at 1, and a failed conversion at -1. With `XACT_ABORT ON`, it's -1 after such errors.

**"THROW or RAISERROR?"**

`THROW`, for new code. Without arguments, it passes the original error on, with its number and line. A `THROW` ends the batch, while the code after a `RAISERROR` goes on. And `RAISERROR` [doesn't respect XACT_ABORT](https://learn.microsoft.com/sql/t-sql/statements/set-xact-abort-transact-sql). I still use `RAISERROR` with a low severity and `WITH NOWAIT` to show the progress of a long script at once.

**"Is there a trap with THROW?"**

The statement before it must end with a semicolon. After `ROLLBACK TRANSACTION` without a semicolon, SQL Server takes `THROW` for the name of a transaction. In my test, the answer was "Cannot roll back THROW", and the transaction stayed open.

### 46. Which errors does CATCH miss?

**Say this:** Compile errors and missing objects in the same procedure or batch, a client that disconnects or times out, very severe errors that close the connection, and warnings with severity 10 or lower. An error in a procedure that I call *is* caught, because then it happens one level deeper.

```sql
BEGIN TRY
    SELECT * FROM NoSuchTable;
END TRY
BEGIN CATCH
    PRINT 'Caught in the same place';
END CATCH;
GO
BEGIN TRY
    EXEC (N'SELECT * FROM NoSuchTable');
END TRY
BEGIN CATCH
    PRINT 'Caught one level higher: ' + ERROR_MESSAGE();
END CATCH;
```

```text
Msg 208, Level 16, State 1, Line 2
Invalid object name 'NoSuchTable'.
Caught one level higher: Invalid object name 'NoSuchTable'.
```

In the first batch, the missing table is noticed when the statement is compiled, on the same level, so `CATCH` never gets a chance. In the second, `EXEC` creates a level of its own.

**"What does that mean for your application?"**

That the application needs its own error handling and shouldn't rely on the procedure. It must also expect a timeout, after which it doesn't know whether the work was done. So an order gets a unique request number, and a repeat with the same number returns the first order. Scenario 4 in chapter 17 shows how.

**"Which errors would you try again?"**

Those that pass by themselves: a deadlock, error 1205, or a lost connection. For a deadlock, the whole transaction has been rolled back, so I repeat all of it, not only the last statement. A broken rule fails again each time.

### 47. What happens with nested transactions?

**Say this:** SQL Server doesn't really have them. A second `BEGIN TRANSACTION` only raises a counter, `@@TRANCOUNT`. An inner `COMMIT` lowers it, and only the last one really commits. But a `ROLLBACK` at any level undoes everything, back to the first `BEGIN`.

```sql
BEGIN TRANSACTION;
    BEGIN TRANSACTION;
    PRINT CONCAT('After two BEGINs:   ', @@TRANCOUNT);
    COMMIT;
    PRINT CONCAT('After the COMMIT:   ', @@TRANCOUNT);
    BEGIN TRANSACTION;
ROLLBACK;
PRINT CONCAT('After the ROLLBACK: ', @@TRANCOUNT);
```

```text
After two BEGINs:   2
After the COMMIT:   1
After the ROLLBACK: 0
```

**"A procedure with its own transaction is called inside another one. What can go wrong?"**

If the inner procedure rolls back, the outer one suddenly has no transaction, although it believes it has one. SQL Server reports error 266, "Transaction count after EXECUTE indicates a mismatching number of BEGIN and COMMIT statements". If the outer code ignores it and goes on, the following statements are committed one by one.

**"How do you design for that?"**

I decide who owns the transaction. Usually it's the outermost layer, and in .NET that's often the application. The inner procedure throws its error, and the owner rolls back. If only a part should be undone, there is `SAVE TRANSACTION`, which sets a mark to roll back to. It doesn't work any more once the transaction is broken, and with `XACT_ABORT ON` most errors break it.

**"Then how would you change SellLock?"**

It should begin a transaction only if there is none:

```sql
CREATE OR ALTER PROCEDURE SellLock @OrderId int, @CustomerId int AS
BEGIN
    SET NOCOUNT, XACT_ABORT ON;
    DECLARE @owner bit = IIF(@@TRANCOUNT = 0, 1, 0);
    BEGIN TRY
        IF @owner = 1 BEGIN TRANSACTION;
        UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 3 AND Stock > 0;
        IF @@ROWCOUNT = 0 THROW 50002, 'The lock is sold out.', 1;
        INSERT INTO Orders VALUES (@OrderId, @CustomerId, '2026-01-14', 60);
        IF @owner = 1 COMMIT;
    END TRY
    BEGIN CATCH
        IF @owner = 1 AND XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH;
END;
```

If the caller owns the transaction, `SellLock` only throws its error, and the caller rolls back. It also leaves out the log entry, because the rollback of the caller would remove it. So the caller writes the log, after its rollback. When `SellLock` is the owner, it can write the log itself, as before.

**"What shouldn't happen inside a transaction?"**

Anything slow that isn't database work: calling a payment service, sending an email or waiting for a user. The locks stay until the end, and others wait. An email can't be rolled back either. I save the intention in the same transaction, in an outbox table, and a separate worker sends it after the commit.

## 15. Triggers

*Asked in 9 of the 32 sources*

A trigger is a **standing rule in the office**: "Whenever somebody changes a price, write it in the log." Nobody has to remember it, and nobody who changes a price sees it.

This one looks right. The table `PriceLog` already exists, with three columns:

```sql
CREATE OR ALTER TRIGGER LogPrice ON Products AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id int, @old decimal(10, 2), @new decimal(10, 2);
    SELECT @id = ProductId, @new = Price FROM inserted;
    SELECT @old = Price FROM deleted WHERE ProductId = @id;
    INSERT INTO PriceLog VALUES (@id, @old, @new);
END;
GO
UPDATE Products SET Price = Price * 1.1 WHERE Category = N'Safety';
SELECT COUNT(*) AS LoggedChanges FROM PriceLog;
```

**Predict.** Two products are in the category Safety. How many changes are logged?

```text
LoggedChanges
-------------
            1
```

One. The trigger runs **once per statement**, not once per row. `inserted` and `deleted` are small tables with *all* changed rows, and the variables can hold only one of them. In testing, where people change one row at a time, nobody notices.

```sql
CREATE OR ALTER TRIGGER LogPrice ON Products AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO PriceLog (ProductId, OldPrice, NewPrice)
    SELECT i.ProductId, d.Price, i.Price
    FROM   inserted AS i
    JOIN   deleted  AS d ON d.ProductId = i.ProductId
    WHERE  i.Price <> d.Price;
END;
GO
UPDATE Products SET Price = Price * 1.1 WHERE Category = N'Safety';
SELECT ProductId, OldPrice, NewPrice FROM PriceLog ORDER BY ProductId;
```

```text
ProductId  OldPrice  NewPrice
---------  --------  --------
        1     90.00     99.00
        3     60.00     66.00
```

**Remember:** A trigger runs once for each statement, with all its rows, or even with none.

### 48. What is a trigger, and what are the inserted and deleted tables?

**Say this:** A trigger is code that runs by itself when data changes. An `AFTER` trigger runs after the change, and an `INSTEAD OF` trigger replaces it. `inserted` holds the new rows and `deleted` the old ones, and an update fills both. A trigger runs once per statement, so it must be written for many rows.

**"Is the trigger part of my transaction?"**

Yes. If it fails or rolls back, my change is undone as well. In a test, a `ROLLBACK` in the trigger ended the batch with error 3609. A slow trigger also makes every change slow and holds the locks longer.

**"Does it run if no row was changed?"**

Yes. `UPDATE ... WHERE 1 = 0` starts it with two empty tables. In a test, the first trigger above then wrote a row full of NULLs. The corrected trigger is harmless there, because joining two empty tables inserts nothing.

**"When is an INSTEAD OF trigger useful?"**

Mostly for views. A view over two tables can't be inserted into directly, and the trigger can divide the row between them. It's rare in new systems.

**"Which changes does a trigger not see?"**

`TRUNCATE TABLE`, and by default a bulk import, unless it's told to fire triggers. A user with enough rights can also switch the trigger off. So a trigger alone isn't proof for an audit.

### 49. When would you use a trigger?

**Say this:** For a rule that must hold no matter which application writes, and that a constraint can't express, or for a simple history in an old system that I can't change. I avoid it for business processes, because it's invisible to the people who write the code, it slows down every change, and chains of triggers are hard to follow.

**"You need a history of all changes. What would you use?"**

First I'd look at **temporal tables**, which have existed since SQL Server 2016. SQL Server itself keeps the old versions, with the times from and until which each one was valid, and I can ask for the state of any moment with `FOR SYSTEM_TIME AS OF`. It doesn't record *who* made the change. For that, the application writes the user into a column.

**"Can a trigger send a message to another system?"**

I wouldn't. The change isn't committed yet, so the message could tell of something that is rolled back later. And if the other system is slow, my table waits. I'd write a row into an outbox table instead, and a worker sends it.

**"We added a trigger, and now EF Core fails on SaveChanges. Why?"**

Since version 7, EF Core uses the `OUTPUT` clause to read back generated values. SQL Server refuses `OUTPUT` without `INTO` on a table with a trigger, with error 334. So I set [`UseSqlOutputClause(false)`](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/misc) for that table, which is a little slower.

## 16. Quick answers to rarer questions

*Each of these came up in only a few sources. A short answer is usually enough.*

### 50. What is a cursor, and when is it acceptable?

**Say this:** A cursor goes through a result row by row. SQL Server is built for working on whole sets, so a cursor is usually much slower. In a test, a running total for 100,000 rows took 1.8 to 2.2 seconds with a cursor and 0.13 to 0.15 seconds with a window function. I use one when each row really needs its own action, such as running a command for each database.

**"Is a WHILE loop better than a cursor?"**

Not in principle. Both work row by row, and a badly written loop with `SELECT TOP (1)` can be worse. A loop over *portions* of a few thousand rows is something else, and it's a good way to delete or update a huge table.

### 51. What is the difference between SET and SELECT for variables?

**Say this:** `SET` assigns one variable, and `SELECT` can assign several. The important difference shows with an unexpected number of rows. If no row is found, `SET` with a subquery gives NULL, and `SELECT` leaves the old value. If several rows are found, `SET` fails, and `SELECT` silently keeps one of them.

```sql
DECLARE @a int = 1, @b int = 1, @c int = 1;
SELECT @a = OrderId FROM Orders WHERE OrderId = 999;           -- no row
SET    @b = (SELECT OrderId FROM Orders WHERE OrderId = 999);  -- no row
SELECT @c = OrderId FROM Orders WHERE Amount = 80;             -- two rows
SELECT @a AS SelectNoRow, @b AS SetNoRow, @c AS SelectTwoRows;
```

```text
SelectNoRow  SetNoRow  SelectTwoRows
-----------  --------  -------------
          1      NULL            105
```

**"Which one is safer?"**

`SET`, because a wrong assumption becomes visible. In a loop, an old value that `SELECT` left behind can be used for the wrong customer.

### 52. Why not BETWEEN with dates and times?

**Say this:** Because `BETWEEN` includes both ends, and a date without a time means midnight. `BETWEEN '2026-01-01' AND '2026-01-05'` misses everything that happened on January 5 after midnight. I write "from the start, and before the next day".

```sql
SELECT
    (SELECT COUNT(*) FROM Visits
     WHERE  VisitedAt BETWEEN '2026-01-01' AND '2026-01-05')         AS WithBetween,
    (SELECT COUNT(*) FROM Visits
     WHERE  VisitedAt >= '2026-01-01' AND VisitedAt < '2026-01-06')  AS HalfOpen;
```

```text
WithBetween  HalfOpen
-----------  --------
          0         7
```

All seven visits were on January 5, and `BETWEEN` found none of them.

**"Can't I use '2026-01-05 23:59:59'?"**

Then the last second is missing, or, with the old type `datetime`, `23:59:59.999` is rounded up to the next day. "Before the next day" is right for every type.

### 53. Which types for text, money and time?

**Say this:** `nvarchar` for names and free text, because it holds all languages, and `varchar` for codes. `decimal` for money, because `float` can't store 0.1 exactly. `datetime2` for a point in time, stored as UTC, or `datetimeoffset` if the local offset matters.

**"Does it matter if a parameter is nvarchar and the column is varchar?"**

Yes, it can be expensive. `nvarchar` ranks higher, so SQL Server converts the *column*. Depending on the collation, an index on it can then no longer be used to find the row directly. .NET sends strings as `nvarchar` by default, so this happens easily. I set the type of the parameter.

**"Why not the type money?"**

It always has four decimal places, and each step of a calculation is cut to four. In a test, `1 / 3 * 3` gave 0.9999. With `decimal`, it gave 0.999999: I can choose more digits, but a division still rounds, so I round once, at the end. And `float` stores binary fractions, so 0.1 + 0.2 isn't equal to 0.3.

**"What is LEN('a  ')?"**

1, because `LEN` ignores spaces at the end. `DATALENGTH` returns the bytes, including the spaces. And `'a' = 'a  '` is true in SQL Server, because the shorter text is filled up with spaces for the comparison.

### 54. How do a primary key and a unique constraint differ?

**Say this:** Both keep values unique. A table has one primary key, and it can't be NULL. It says what identifies the row. There can be several unique constraints, and in SQL Server each accepts one NULL. By default, the primary key also becomes the clustered index, but I can choose another one.

**"Would you use the email address as the primary key?"**

No. It can change, and then every table that points to it must change as well. I use a number without a meaning as the key and put a unique constraint on the email address.

**"Does a foreign key create an index?"**

No, only the primary key and the unique constraint do. Without an index on `Orders.CustomerId`, deleting one customer reads all orders to check that none is left. A foreign key also accepts NULL, as in the guest order.

### 55. Can SQL Server work with JSON?

**Say this:** Yes. `JSON_VALUE` reads one value, `OPENJSON` turns an array into rows, and `FOR JSON` creates JSON from a query. SQL Server 2025 also has its own `json` data type. I use JSON for data whose structure varies. What I filter, join or check regularly belongs in normal columns.

**"How do you make a search inside the JSON fast?"**

In older versions, I create a computed column with `JSON_VALUE` and put an index on it. SQL Server 2025 has [its own JSON index](https://learn.microsoft.com/sql/t-sql/statements/create-json-index-transact-sql) for a `json` column, if the table has a clustered primary key. But if I search in the third field already, it's a sign that these fields should be columns.

### 56. What does WITH (NOLOCK) do?

**Say this:** It reads without waiting for locks, and it accepts data that isn't committed yet. So I can see an order that is rolled back a moment later. While the data is moving, a row can also be missed or read twice. It doesn't make a query faster in general. I don't use it for anything that has to be right.

**"Reports block our orders. What would you do instead?"**

I'd look at `READ_COMMITTED_SNAPSHOT`. With this database setting, readers see the last committed version and don't wait for writers, and writers don't wait for readers. It needs space for the old versions, and code that relied on waiting must be checked.

### 57. What is new in T-SQL that you would use?

**Say this:** The one I'd use most is `GENERATE_SERIES`, because a report with empty days needed a calendar table or recursion before. `IS DISTINCT FROM` replaces a long comparison with NULL, and `DATETRUNC` makes grouping by month simple. In SQL Server 2025, I'd look at regular expressions for checking input. I'd use vectors only if the product needs a search by similarity.

**"What is a compatibility level?"**

A setting of each database that says which version's behaviour the queries get. After an upgrade of the server, a database keeps its old level until somebody changes it. `GENERATE_SERIES` and the `WINDOW` clause need 160, and `REGEXP_LIKE` needs 170. The level also decides which improvements the optimizer may use, so I raise it on purpose, with measurements before and after.

**"What does the WINDOW clause do?"**

It gives a window a name, so I don't have to write the same `OVER (...)` five times: `SELECT RANK() OVER w ... WINDOW w AS (PARTITION BY Department ORDER BY Salary DESC)`.

## 17. Practise: write queries, read code, decide

### Write it yourself

Take paper, or an empty query window with the shop database. Say aloud what you assume, especially about ties, empty results and guests, and then write. The solutions come after the tasks.

1. Which products were never sold?
2. For each customer with an order: the first order, the last order, and the days between them.
3. Which customers have bought both a helmet and a lock, no matter in which order?
4. Write a procedure that returns the Nth highest salary, or NULL if there is none.
5. List the products by sales. Beside each one, show what percentage of all sales it reaches together with the products above it.
6. What is the median salary?
7. How many people work below each manager, directly or indirectly?
8. What is the longest run of login days for each customer?
9. `Bookings` holds rooms with a start and an end. What is the highest number of bookings at the same time, and when is it first reached?
10. Which orders have an amount that differs from the sum of their lines? Before you start, run `UPDATE Orders SET Amount = 200 WHERE OrderId = 104;`
11. A table `Counters` has an ID as its key and a number of hits. Write the procedure that adds a hit, or creates the row, safely for two sessions.
12. Delete all visits before 10:30 on January 5, in portions of two rows.

### What does it return?

**Query 1.** What are A, B and C?

```sql
SELECT c.Name, COUNT(*) AS A, COUNT(o.OrderId) AS B, SUM(o.Amount) AS C
FROM   Customers AS c
LEFT JOIN Orders AS o ON o.CustomerId = c.CustomerId
WHERE  c.Name = N'Elif'
GROUP BY c.Name;
```

**Query 2.** No order is larger than 1000. How many rows does each query return?

```sql
SELECT COUNT(*) AS A FROM Orders WHERE Amount > 1000;

SELECT COUNT(*) AS B FROM Orders WHERE Amount > 1000 GROUP BY CustomerId;
```

**Query 3.** Yes or no?

```sql
SELECT CASE WHEN 1 NOT IN (2, 3)    THEN 'yes' ELSE 'no' END AS A,
       CASE WHEN 1 NOT IN (2, NULL) THEN 'yes' ELSE 'no' END AS B,
       CASE WHEN 1     IN (1, NULL) THEN 'yes' ELSE 'no' END AS C;
```

**Query 4.** Does this swap the two values?

```sql
CREATE TABLE #Pair (A int, B int);
INSERT INTO #Pair VALUES (1, 2);
UPDATE #Pair SET A = B, B = A;
SELECT A, B FROM #Pair;
```

**Query 5.** Which letters are printed?

```sql
BEGIN TRY
    PRINT 'A';
    RAISERROR ('Only a message', 10, 1);
    PRINT 'B';
    THROW 50001, 'A real error', 1;
    PRINT 'C';
END TRY
BEGIN CATCH
    PRINT 'D';
END CATCH;
PRINT 'E';
```

### Scenario 1: the report that has been wrong since Monday

**"The sales report has shown 20 percent more than the accounting system since Monday. What do you do?"**

I first ask what changed on Monday: a release, a new column in the report, or new data. Then I reduce the problem. I take one day and one customer where the numbers differ, and compare the single orders.

If an order appears twice, I look for a join that multiplies rows, for example a second address or a second discount per order. If orders are in the report and not in accounting, I look at the filter: cancelled orders, test orders or the edge of the day in UTC.

**"It was a join with a new table for discounts. How do you repair it?"**

I bring the discounts to one row per order before the join. Then I add a check that runs every night: the total of the report against the plain sum of the orders, with the same filter. If they differ, somebody gets a message the next morning, not three weeks later from the accountant.

**"Somebody already sent the wrong numbers to a customer. Whose problem is that?"**

Mine too, at least the technical part. I say clearly which days and customers are affected, with a corrected list, so that the business can decide whom to inform. After that, I look for the reason why no test noticed it. A test with an order that has *two* discounts would have.

**"Four teams each have their own sales report, and the numbers differ. What do you do?"**

First I find out whether they are wrong or only mean different things by "sale": with or without tax, by order date or payment date, with cancelled orders or without. The business must choose the meaning, and one team must own it. Then I put it in one place, for example a view or a table that is filled each night, and compare the old reports with it for a while. The teams move one after another. The price is that they now depend on the owner, so a change of that view must be announced.

### Scenario 2: two people buy the last helmet

**"Our shop sells more helmets than we have. The code reads the stock, checks it in C# and writes the new value. What's wrong?"**

Two requests can read the stock 1 at the same moment. Both find it's enough, and both write 0. We sold two helmets, and the database looks fine. I move the check into the change: `UPDATE Products SET Stock = Stock - 1 WHERE ProductId = 1 AND Stock > 0`. If no row was changed, it's sold out.

**"Wouldn't a transaction around the old code be enough?"**

Not with the default isolation level, `READ COMMITTED`, because it doesn't hold a read lock until the end of the transaction. Both may read the 1 before one of them writes. I'd need a lock while reading, with `UPDLOCK`, or a version column that is checked when writing: `UPDATE ... WHERE ProductId = @id AND RowVersion = @old`. If that changes no row, somebody else was faster. For a simple counter, the single `UPDATE` is shorter and holds the lock for the shortest time.

**"A thousand people want the same helmet in the same second."**

All of them want the same row, so they stand in one line. If the transaction takes 5 milliseconds, that's at most 200 sales per second. So I keep the transaction very short and do everything else outside. If that isn't enough, I'd divide the stock into several rows, or put the requests into a queue and answer "we are processing your order". Before I build that, I'd measure whether the crowd is real.

**"What if the payment fails after that?"**

I don't take the helmet for good at first. I create a reservation with an end time, in the same transaction as the lower stock. After the payment, it's confirmed. If the time is over, a job gives the helmet back. The job must be safe to run twice, so it changes only reservations that are still open.

### Scenario 3: delete ten years of old logs

**"The table has two billion rows. Ninety percent are older than two years and must go. The shop must stay online."**

One large `DELETE` is out of the question: it would fill the log, hold locks for hours, and if it's cancelled, the rollback would take long as well. I see two ways:

1. **Delete in portions** of a few thousand rows, each in its own transaction, with short pauses. It's simple and can be stopped at any time. For 1.8 billion rows, it can take days or weeks.
2. **Keep the good part.** Create a new table, copy the ten percent that stay, catch up with the changes since then, and swap the names in a short moment. It's faster, but it needs space and a careful plan for the last rows.

**"How exactly do you catch up with the changes?"**

Logs are only added, so I remember the highest ID that I've copied, and copy the rest in rounds until only a few rows are missing. Then I lock the old table for a moment, copy the last ones, swap the names and let go. An open transaction can hold a lower ID than the last one I've copied, so under this lock I also copy the rows of the last rounds that are still missing, with `NOT EXISTS`. If rows can also be changed or deleted, I need a trigger or change tracking to notice it. Before the swap, I check indexes, permissions and foreign keys, because the new table doesn't get them by itself.

**"How do you make sure that you don't have the same problem in two years?"**

With a table that is partitioned by month. Then an old month can be removed with `TRUNCATE TABLE ... WITH (PARTITIONS (...))`, in seconds. If I build a new table anyway, that's the right moment to partition it. And I'd ask whether logs belong in this database at all.

**"Which one would you choose?"**

I'd first ask about the deadline, the free space and whether other tables point to it. With enough time, the portions, because each step is small and can be undone or stopped. If the space is needed this week, the new table, and I'd rehearse it on a restored copy.

### Scenario 4: a code review

**"What do you say about this procedure?"**

```sql
CREATE OR ALTER PROCEDURE BuyProduct
    @Name varchar(50), @ProductId int, @Quantity int
AS
DECLARE @stock int, @customer int, @sql nvarchar(500);
SET @sql = 'SELECT @c = CustomerId FROM Customers WITH (NOLOCK)
            WHERE Name = ''' + @Name + '''';
EXEC sp_executesql @sql, N'@c int OUTPUT', @c = @customer OUTPUT;

SELECT @stock = Stock FROM Products WHERE ProductId = @ProductId;
IF @stock >= @Quantity
BEGIN
    UPDATE Products SET Stock = @stock - @Quantity
    WHERE  ProductId = @ProductId;
    INSERT INTO Orders
    SELECT MAX(o.OrderId) + 1, @customer, GETDATE(), @Quantity * MAX(p.Price)
    FROM   Orders AS o CROSS JOIN Products AS p
    WHERE  p.ProductId = @ProductId;
END;
```

Try to find at least seven problems before you read on.

1. The name is joined into the SQL text. `sp_executesql` doesn't help if the text already contains the attack. In a test, a "name" set the price of all products to 1.
2. The customer is searched by name. Two customers can have the same name, and `varchar` can lose letters that `nvarchar` would keep. If nobody is found, the order belongs to nobody.
3. `NOLOCK` can read a customer that was never committed.
4. Between reading the stock and writing it, somebody else can buy. Both write their own old value minus their quantity.
5. A negative quantity passes the check. In the test, "buying" -5 helmets raised the stock and created an order with -450 euros.
6. `MAX(OrderId) + 1` gives two sessions the same number.
7. There's no transaction and no error handling. If the `INSERT` fails, the stock is already lower.
8. No order line is written, so nobody knows what was bought.
9. If there isn't enough stock, the procedure ends silently, and the caller believes that everything went well.

**"Which one do you fix first?"**

The injection, because it lets a stranger change everything. Then the negative quantity and the lost stock, because they cost money every day. The order by damage matters more than a complete list.

**"Show me your version."**

```sql
CREATE SEQUENCE OrderNumbers AS int START WITH 1000;
GO
CREATE OR ALTER PROCEDURE BuyProduct
    @CustomerId int, @ProductId int, @Quantity int, @OrderId int OUTPUT
AS
BEGIN
    SET NOCOUNT, XACT_ABORT ON;
    IF @CustomerId IS NULL OR @Quantity IS NULL OR @Quantity < 1
        THROW 50010, 'A customer and a quantity of at least 1 are needed.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Sold TABLE (Price decimal(10, 2));
        UPDATE Products
        SET    Stock = Stock - @Quantity
        OUTPUT inserted.Price INTO @Sold
        WHERE  ProductId = @ProductId AND Stock >= @Quantity;
        IF @@ROWCOUNT = 0
            THROW 50011, 'Unknown product, or not enough in stock.', 1;

        SET @OrderId = NEXT VALUE FOR OrderNumbers;
        INSERT INTO Orders (OrderId, CustomerId, OrderDate, Amount)
        SELECT @OrderId, @CustomerId, SYSUTCDATETIME(), @Quantity * Price
        FROM   @Sold;
        INSERT INTO OrderLines (OrderId, ProductId, Quantity, Price)
        SELECT @OrderId, @ProductId, @Quantity, Price
        FROM   @Sold;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH;
END;
```

The application passes the ID of the customer. The check is inside the `UPDATE`, and `OUTPUT` returns the price from the same moment. The sequence gives each session its own number. In the test, a normal purchase worked. A negative quantity, too large a quantity, a missing customer and an unknown one were each refused with an error, and the stock stayed as it was.

**"The application calls it twice, because the first answer got lost. What happens?"**

Then the customer buys twice, so this version isn't finished. I'd add a request number that the application creates once per click, and store it with the order in a unique column. A repeat with the same number then returns the first order.

**"The two calls arrive at the same moment. Does it still work?"**

Not if I only look first, because both can look and find nothing. The unique constraint must decide. So I insert the order with its request number as the *first* step of the transaction, before I touch the stock. The second call waits there. If the first one commits, the second gets a duplicate key error, rolls back, reads the order with this number and returns it. If the first one rolls back, the second goes on and buys.

If I took the stock first, the repeat for the last helmet would hear "sold out", although the customer has it. I tested the right order with eight sessions that sent the same 2,000 requests: 2,000 orders were created, and all eight got the same answer.

### The answers to the five queries

1. **A is 1, B is 0, C is NULL.** The left join keeps one row for Elif. `COUNT(*)` counts this row, `COUNT(o.OrderId)` counts no value, and `SUM` of nothing is NULL.
2. **One row, and no row.** Without `GROUP BY`, the whole result is one group, even if it's empty, so the count is 0. With `GROUP BY`, no rows mean no groups.
3. **Yes, no, yes.** B asks whether 1 is different from an unknown value. The answer is unknown, so `CASE` goes to `ELSE`.
4. **Yes.** A becomes 2 and B becomes 1. All expressions in an `UPDATE` read the old values, so no helper variable is needed.
5. **A, B, D, E,** and between A and B the text "Only a message". A severity of 10 is only information, so `CATCH` doesn't react. `THROW` jumps to `CATCH`, and C is never reached. After `CATCH`, the code goes on.

### Solutions to the tasks

**Task 1.** "Never" calls for `NOT EXISTS`.

```sql
SELECT p.Name
FROM   Products AS p
WHERE  NOT EXISTS (SELECT 1 FROM OrderLines AS l
                   WHERE  l.ProductId = p.ProductId);
```

```text
Name
----
Pump
```

**Task 2.** `MIN` and `MAX` are enough, because only the dates are needed.

```sql
SELECT c.Name, MIN(o.OrderDate) AS FirstOrder, MAX(o.OrderDate) AS LastOrder,
       DATEDIFF(day, MIN(o.OrderDate), MAX(o.OrderDate)) AS DaysBetween
FROM   Customers AS c
JOIN   Orders    AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY c.Name;
```

```text
Name  FirstOrder  LastOrder   DaysBetween
----  ----------  ----------  -----------
Asha  2026-01-05  2026-01-12            7
Ben   2026-01-05  2026-01-09            4
Chen  2026-01-08  2026-01-08            0
Dana  2026-01-13  2026-01-13            0
```

**Task 3.** Keep the rows with one of the two products, and then demand that both are there. `DISTINCT` matters, because two helmets must not count as "both".

```sql
SELECT c.Name
FROM   Customers  AS c
JOIN   Orders     AS o ON o.CustomerId = c.CustomerId
JOIN   OrderLines AS l ON l.OrderId = o.OrderId
JOIN   Products   AS p ON p.ProductId = l.ProductId
WHERE  p.Name IN (N'Helmet', N'Lock')
GROUP BY c.CustomerId, c.Name
HAVING COUNT(DISTINCT p.ProductId) = 2
ORDER BY c.Name;
```

```text
Name
----
Asha
Chen
Dana
```

"In the same order" would need `o.OrderId` in the `GROUP BY`. Then Asha disappears, because she bought them in two orders.

**Task 4.** `MAX` makes one row with NULL out of an empty result.

```sql
CREATE OR ALTER PROCEDURE NthSalary @N int AS
    SELECT MAX(Salary) AS Salary
    FROM  (SELECT Salary, DENSE_RANK() OVER (ORDER BY Salary DESC) AS Place
           FROM   Employees) AS ranked
    WHERE  Place = @N;
GO
EXEC NthSalary @N = 3;
EXEC NthSalary @N = 20;
```

```text
Salary
------
  5000

Salary
------
  NULL
```

**Task 5.** A running total, divided by the total of all.

```sql
WITH Totals AS (
    SELECT p.Name, SUM(l.Quantity * l.Price) AS Sales
    FROM   Products   AS p
    JOIN   OrderLines AS l ON l.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Name
)
SELECT Name, Sales,
       CAST(100.0 * SUM(Sales) OVER (ORDER BY Sales DESC, Name
                                     ROWS UNBOUNDED PRECEDING)
            / SUM(Sales) OVER () AS decimal(5, 1)) AS RunningPct
FROM   Totals
ORDER BY Sales DESC, Name;
```

```text
Name     Sales  RunningPct
------  ------  ----------
Helmet  270.00        36.0
Lamp    240.00        68.0
Lock    180.00        92.0
Bell     60.00       100.0
```

**Task 6.** The median is the value in the middle. With an even number of people, it's the average of the two in the middle. SQL Server has a function for it, and the second query shows how to do it by hand.

```sql
SELECT DISTINCT PERCENTILE_CONT(0.5) WITHIN GROUP (ORDER BY Salary)
                OVER () AS Median
FROM   Employees;

WITH Numbered AS (
    SELECT Salary, ROW_NUMBER() OVER (ORDER BY Salary) AS RowNo,
           COUNT(*) OVER () AS People
    FROM   Employees
)
SELECT AVG(Salary * 1.0) AS Median
FROM   Numbered
WHERE  RowNo IN ((People + 1) / 2, (People + 2) / 2);
```

```text
Median
------
5000.0

     Median
-----------
5000.000000
```

**Task 7.** This recursion starts with every pair of manager and employee and carries the boss along.

```sql
WITH Below AS (
    SELECT ManagerId AS BossId, EmployeeId
    FROM   Employees
    WHERE  ManagerId IS NOT NULL
    UNION ALL
    SELECT b.BossId, e.EmployeeId
    FROM   Below     AS b
    JOIN   Employees AS e ON e.ManagerId = b.EmployeeId
)
SELECT m.Name, COUNT(*) AS PeopleBelow
FROM   Below     AS b
JOIN   Employees AS m ON m.EmployeeId = b.BossId
GROUP BY m.EmployeeId, m.Name
ORDER BY PeopleBelow DESC, m.Name;
```

```text
Name  PeopleBelow
----  -----------
Ivy             6
Mia             2
Kim             1
```

**Task 8.** The islands of chapter 9, and then the largest one.

```sql
WITH Marked AS (
    SELECT CustomerId, LoginDay,
           DATEADD(day, -ROW_NUMBER() OVER (PARTITION BY CustomerId
                                            ORDER BY LoginDay), LoginDay) AS Island
    FROM   Logins
),
Streaks AS (
    SELECT CustomerId, COUNT(*) AS Days
    FROM   Marked
    GROUP BY CustomerId, Island
)
SELECT CustomerId, MAX(Days) AS LongestStreak
FROM   Streaks
GROUP BY CustomerId
ORDER BY CustomerId;
```

```text
CustomerId  LongestStreak
----------  -------------
         1              3
         2              1
```

**Task 9.** Turn each booking into two events, plus one and minus one, and add them up in the order of time. `ORDER BY At, Change` puts the ends first, so that a room that becomes free at 11:00 isn't counted twice.

```sql
WITH Events AS (
    SELECT StartsAt AS At, 1 AS Change FROM Bookings
    UNION ALL
    SELECT EndsAt, -1 FROM Bookings
),
Counted AS (
    SELECT At, SUM(Change) OVER (ORDER BY At, Change
                                 ROWS UNBOUNDED PRECEDING) AS InUse
    FROM   Events
)
SELECT TOP (1) At, InUse FROM Counted ORDER BY InUse DESC, At;
```

```text
At                   InUse
-------------------  -----
2026-01-05 09:30:00      3
```

The number counts bookings. Two of the three are in the same room, Blue, so if somebody asks for rooms in use, the answer is 2. If you noticed that, say it: the data contains a double booking.

**Task 10.** The left join also finds an order without any lines.

```sql
SELECT o.OrderId, o.Amount, SUM(l.Quantity * l.Price) AS LinesTotal
FROM   Orders AS o
LEFT JOIN OrderLines AS l ON l.OrderId = o.OrderId
GROUP BY o.OrderId, o.Amount
HAVING o.Amount <> COALESCE(SUM(l.Quantity * l.Price), 0);
```

```text
OrderId  Amount  LinesTotal
-------  ------  ----------
    104  200.00      190.00
```

**Task 11.** Here is the pattern of question 33 with error handling.

```sql
CREATE OR ALTER PROCEDURE CountHit @Id int AS
BEGIN
    SET NOCOUNT, XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE Counters WITH (UPDLOCK, SERIALIZABLE)
        SET    Hits += 1
        WHERE  Id = @Id;
        IF @@ROWCOUNT = 0
            INSERT INTO Counters (Id, Hits) VALUES (@Id, 1);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO
EXEC CountHit @Id = 7;
EXEC CountHit @Id = 7;
SELECT Id, Hits FROM Counters;
```

```text
Id  Hits
--  ----
 7     2
```

**Task 12.** Fix the limit first, and end when a round finds nothing.

```sql
SET NOCOUNT ON;
DECLARE @limit datetime2 = '2026-01-05 10:30', @rows int = 1, @rounds int = 0;
WHILE @rows > 0
BEGIN
    DELETE TOP (2) FROM Visits WHERE VisitedAt < @limit;
    SET @rows = @@ROWCOUNT;
    SET @rounds += 1;
END;
SELECT @rounds AS Rounds, COUNT(*) AS StillThere FROM Visits;
```

```text
Rounds  StillThere
------  ----------
     3           3
```

## 18. The last day before the interview

*Don't learn anything new today. Try to remember first, and look things up after that.*

### Draw the map

Say each step as a sentence: "`FROM` lays the cards on the desk." Fill in the six gaps in pencil. The full map is on the next page.

![Map of the topic with six gaps](images/sql-map-gaps.svg)

*Gaps 1 to 3: which step is missing? Gaps 4 to 6: which tool fits the task?*

### Finish the sentence

Cover the right side.

| Chapter | Start | End |
| --- | --- | --- |
| 1 | An alias from `SELECT` can be used in ... | `ORDER BY`, but not in `WHERE` |
| 1 | Without `ORDER BY`, the rows come ... | in any order |
| 2 | A condition on the right table in `WHERE` turns a left join ... | into an inner join, except `IS NULL` |
| 2 | A total that is too high after a join means ... | that rows were repeated |
| 3 | A comparison with NULL is ... | unknown, and `WHERE` drops the row |
| 3 | `NOT IN` with a NULL in the list returns ... | nothing |
| 4 | `COUNT(column)` skips ... | rows where the column is NULL |
| 6 | A CTE that is used twice ... | can run twice |
| 7 | After a tie, `RANK` ... and `DENSE_RANK` ... | leaves a gap, leaves none |
| 8 | The default frame with `ORDER BY` is ... | `RANGE`, which takes ties together |
| 9 | Date minus row number is the same ... | within one island |
| 10 | `MERGE` without `HOLDLOCK` ... | can fail when two sessions insert the same key |
| 11 | A table variable has no ... | statistics, and ignores a rollback |
| 12 | Values go into dynamic SQL ... | as parameters, and names through a fixed list |
| 14 | A transaction without `XACT_ABORT` ... | can commit half of the work |
| 15 | A trigger runs once per ... | statement, not per row |

### The full map

![Map of the topic: the steps of a query and the tools for common tasks](images/sql-map.svg)

*The blue row is the order in which a query is read. The boxes below show which tool answers which question.*

### Your half minute

Many interviews start with "How good is your SQL?" Here is an answer that opens the door to everything in this book. Say it in your own words, not by heart, and only as far as it's true for you.

**Say this:** I think in sets and not in loops. I start with the question of what one row of the result should be, then I join, and check that no join multiplies my rows. For "top per group", running totals and comparing with the row before, I use window functions. I'm careful with NULL, with ties and with two sessions at once, because that's where queries are wrong without an error. In procedures, I keep transactions short, use `XACT_ABORT` and `TRY ... CATCH`, and pass values only as parameters.

### The same question at different levels

Everybody is asked "How do you delete duplicates?", and the interviewer listens for how far the answer goes.

| Level | What the answer shows |
| --- | --- |
| Basic | A query with `GROUP BY` and `HAVING` that finds them. |
| Senior | `ROW_NUMBER` in a CTE, a clear rule for which row stays, and a look before the delete. |
| Staff | Why they appeared, a unique constraint, rows in other tables, and a way that doesn't stop the shop. |
| Principal | Which other tables have the same weakness, and which rule for retries all teams follow from now on. |

### From your own work

An example that you lived through is stronger than any definition. Prepare one for each of these, and be honest about what you didn't know at first:

- A report or query that was wrong without an error. How was it noticed, and what did you change so that it can't happen again?
- Logic that you moved into the database, or out of it. What was the reason, and what did it cost?
- Two users or jobs that got in each other's way. How did you prove it?

### While you write a query in front of somebody

1. Repeat the question, and ask what one row of the result stands for.
2. Ask about ties, NULL and empty results.
3. Write `FROM` and the joins first, then the filter, then the groups or windows, and `SELECT` last.
4. Take one small example, and go through your query with a finger.
5. Say what you would check in production: the index, the number of rows, and what happens when two run at once.

### If you don't know the answer

You will get a question that isn't in this book. Then go back to the clerk and ask yourself four things: Which cards are on the desk at this step? What happens to a card with an empty field? What happens with two equal cards? What if a second clerk does the same at this moment?

Then say what you know and what you'd check: "I'm not sure about that detail. I would expect this, because `WHERE` is read before `SELECT`, and I'd test it with three rows."

## All the questions

Print these pages and use them without the book. Answer aloud, and put a mark beside each question where you got stuck. A star marks a main question. The follow-ups are under each numbered question.

<!-- questions -->

#### 1. How SQL Server reads a query

★ **[1. In which order is a SELECT processed?](#1-in-which-order-is-a-select-processed)** <br>Show me a query that fails because of this order. · How do you fix it without writing the calculation twice? · If WHERE is read before SELECT, does SQL Server really filter first? · Why is SELECT * a bad idea in production code?

**[2. Are the rows sorted without ORDER BY?](#2-are-the-rows-sorted-without-order-by)** <br>We have a clustered index on OrderId. Isn't the table sorted then? · What do you mean by 'make it unique'? · Can I put ORDER BY into a view, so that everybody gets sorted rows?

**[3. How do you return one page of a long list?](#3-how-do-you-return-one-page-of-a-long-list)** <br>How much slower is OFFSET really? · Then why does anybody still use OFFSET? · A new order arrives while the user is on page 1. What happens?

#### 2. Joins

**[4. Which types of joins do you know?](#4-which-types-of-joins-do-you-know)** <br>When would you use a RIGHT JOIN? · Can a LEFT JOIN return more rows than the left table has? · Give me a real use for a CROSS JOIN. · What happens if I forget the join condition?

★ **[5. What is the difference between a condition in ON and a condition in WHERE?](#5-what-is-the-difference-between-a-condition-in-on-and-a-condition-in-where)** <br>You want customers with a large order or no order at all. How? · Where do you put a condition on the left table?

★ **[6. The total is too high after a join. Why?](#6-the-total-is-too-high-after-a-join-why)** <br>Could you repair it with SUM(DISTINCT o.Amount)? · Show me the right way. · How do you notice such a mistake before the customer does? · Your report says 720 and the simple query says 750. Which one is right?

**[7. How do you find employees who earn more than their manager?](#7-how-do-you-find-employees-who-earn-more-than-their-manager)** <br>Ivy has no manager. What happens to her? · Can a join use something other than 'equals'?

#### 3. NULL

★ **[8. How does SQL Server compare NULL?](#8-how-does-sql-server-compare-null)** <br>WHERE keeps only true. Is it the same for a CHECK constraint? · Two NULLs aren't equal. Why does GROUP BY put them into one group? · May a column with a UNIQUE constraint hold several NULLs? · Would you allow NULL in your tables?

★ **[9. How do you find customers without orders?](#9-how-do-you-find-customers-without-orders)** <br>Why does one NULL empty the whole result? · Then I add WHERE CustomerId IS NOT NULL to the subquery. Is NOT IN fine now? · Is IN dangerous, too? · Which of the versions is fastest?

**[10. How do ISNULL and COALESCE differ?](#10-how-do-isnull-and-coalesce-differ)** <br>Is there a trap in COALESCE as well? · Would you write WHERE COALESCE(City, '') = @city? · How do you avoid a division by zero?

#### 4. Grouping and counting

**[11. What is the difference between WHERE and HAVING?](#11-what-is-the-difference-between-where-and-having)** <br>Can you use HAVING without GROUP BY? · Find the customers with at least two orders of 60 euros or more. Which condition goes where? · Is it really faster in WHERE?

**[12. What do COUNT(*), COUNT(1) and COUNT(column) count?](#12-what-do-count-count1-and-countcolumn-count)** <br>Why did you write COALESCE around the SUM? · What does the CASE inside COUNT do? · Why do you group by CustomerId as well as Name? · What is AVG if some values are NULL?

**[13. What is the difference between DISTINCT and GROUP BY?](#13-what-is-the-difference-between-distinct-and-group-by)** <br>Does SELECT DISTINCT Name, City apply to the name only? · A colleague adds DISTINCT to every report. What do you say?

**[14. How do you turn rows into columns?](#14-how-do-you-turn-rows-into-columns)** <br>New months appear by themselves. How do you handle that? · How do you add a total row to a report? · And the other way round: several rows into one text?

#### 5. Subqueries, EXISTS and APPLY

**[15. What is a correlated subquery?](#15-what-is-a-correlated-subquery)** <br>So when is it slow? · Can you write the same query without a correlated subquery? · What if a subquery after '=' returns two rows?

★ **[16. When do you use EXISTS, IN or a JOIN?](#16-when-do-you-use-exists-in-or-a-join)** <br>Is EXISTS faster than IN? · Why not always use a JOIN and add DISTINCT? · To check whether rows exist, is COUNT(*) > 0 bad?

**[17. What do CROSS and OUTER APPLY do?](#17-what-do-cross-and-outer-apply-do)** <br>Couldn't ROW_NUMBER do the same? · Which one is faster? · What does 'the right side can use the columns of that row' mean? Isn't that the same as ON?

**[18. What is the difference between UNION and UNION ALL?](#18-what-is-the-difference-between-union-and-union-all)** <br>UNION removed two rows here, but we added only one duplicate. Why? · What do EXCEPT and INTERSECT do? · How do you check that two tables hold the same data?

#### 6. Common table expressions

★ **[19. What is a CTE, and when do you use one instead of a subquery?](#19-what-is-a-cte-and-when-do-you-use-one-instead-of-a-subquery)** <br>A colleague says CTEs are faster, because the result is kept in memory. Is that right? · When would you use a temp table instead? · Can you change data through a CTE? · Why do some people write ;WITH?

**[20. How does a recursive CTE work?](#20-how-does-a-recursive-cte-work)** <br>Does the second part see all rows found so far? · What happens if the data contains a circle? · So you'd set MAXRECURSION to 0 for a deep hierarchy? · The hierarchy has a million rows and is read all the time. Is recursion still right? · Would you use recursion to create a list of numbers or dates?

#### 7. Window functions: ranking

★ **[21. What is the difference between ROW_NUMBER, RANK and DENSE_RANK?](#21-what-is-the-difference-between-row_number-rank-and-dense_rank)** <br>Two rows are equal. Which one gets ROW_NUMBER 1? · When would you choose RANK? · What does NTILE do?

★ **[22. How do you find the second highest salary?](#22-how-do-you-find-the-second-highest-salary)** <br>Why not ORDER BY Salary DESC with OFFSET 1 ROW? · What do your two queries return if there is no second salary? · Make it work for the Nth highest salary.

★ **[23. How do you get the top two salaries in each department?](#23-how-do-you-get-the-top-two-salaries-in-each-department)** <br>The product owner says: 'But Sales has three people now.' · How do you get the newest order of each customer? · What index helps this query?

**[24. Why can't you use a window function in WHERE?](#24-why-cant-you-use-a-window-function-in-where)** <br>What would go wrong if it were allowed? · Does a filter in the outer query or in the inner query make a difference? · Other databases have QUALIFY. Does SQL Server?

#### 8. Window functions: totals and neighbours

★ **[25. How do you calculate a running total?](#25-how-do-you-calculate-a-running-total)** <br>How would you start again each month? · How was this done before window functions? · A running total is needed for ten million rows on every page view. Still a window function? · Why not store the running total of each row?

**[26. How do ROWS and RANGE differ?](#26-how-do-rows-and-range-differ)** <br>How much slower? · Why is RANGE slower at all? · Can I write RANGE BETWEEN 7 PRECEDING for the last seven days? · Why is the first average 200 and not empty? · LAST_VALUE returns the current row. Is that a bug?

**[27. What do LAG and LEAD do?](#27-what-do-lag-and-lead-do)** <br>The first value from LAG is NULL. How do you change that? · January 7 has no orders. What does LAG return for January 8? · Can you use a frame like ROWS BETWEEN with LAG or LEAD? · Why does ORDER BY still need to be unique with LAG and LEAD?

#### 9. Gaps and islands

**[28. How do you find the longest streak?](#28-how-do-you-find-the-longest-streak)** <br>What if a customer logs in twice on one day? · Is there a more general way?

**[29. How do you group visits into sessions with a limit of 30 minutes?](#29-how-do-you-group-visits-into-sessions-with-a-limit-of-30-minutes)** <br>A session of 0 minutes? Is that right? · Why did you compare with DATEADD and not with DATEDIFF? · Late events arrive an hour later. What happens to your session numbers?

**[30. How do you find missing days or overlapping bookings?](#30-how-do-you-find-missing-days-or-overlapping-bookings)** <br>Bookings 2 and 3 meet at 11:00. Why isn't that an overlap? · Would this query prevent double bookings? · Then how do you prevent them? · Merge the bookings of a room into blocks of busy time.

#### 10. Changing data safely

★ **[31. How do you find and delete duplicate rows?](#31-how-do-you-find-and-delete-duplicate-rows)** <br>The two rows from January 3 are completely identical. Which one was deleted? · The table is in production, and other tables point to it. Just run it? · There are 50 million duplicates. What changes? · Why 4,000 and not 100,000? · Where did the duplicates come from?

**[32. How do you update one table from another?](#32-how-do-you-update-one-table-from-another)** <br>How do you make it safe? · Would MERGE have warned you?

★ **[33. How do you write an "insert or update"?](#33-how-do-you-write-an-insert-or-update)** <br>MERGE does it in one statement. Isn't that safe by itself? · What do the two hints do? · Then why not use the locks everywhere? · Can you catch the duplicate key and update in the same transaction? · Do you use MERGE at all?

**[34. What is the difference between DELETE, TRUNCATE and DROP?](#34-what-is-the-difference-between-delete-truncate-and-drop)** <br>Can you roll back a TRUNCATE? · When does TRUNCATE not work?

**[35. How do you get the ID of a new row?](#35-how-do-you-get-the-id-of-a-new-row)** <br>And for several rows? · Sequence or identity? · And MAX(Id)? · Are identity values always without gaps?

#### 11. Temp tables and table variables

★ **[36. What is the difference between a temp table and a table variable?](#36-what-is-the-difference-between-a-temp-table-and-a-table-variable)** <br>What goes wrong when the optimizer doesn't know the number of rows? · Hasn't Microsoft fixed that? · Can statistics be wrong? · When is the table variable the better choice? · What are ## tables? · Two users run the same procedure with #Work. Do they share it? · Can a called procedure see my temp table?

**[37. How do you choose between a CTE, a temp table and a view?](#37-how-do-you-choose-between-a-cte-a-temp-table-and-a-view)** <br>You have a report with eight CTEs that runs for two minutes. What do you try first? · Isn't everything faster with temp tables then?

#### 12. Stored procedures

★ **[38. What is the difference between a stored procedure and a function?](#38-what-is-the-difference-between-a-stored-procedure-and-a-function)** <br>Why can't a function modify table data? · Can a function call a stored procedure? · Can you join the result of a stored procedure in a query? · Are stored procedures faster than queries from the application?

**[39. Should business logic live in stored procedures?](#39-should-business-logic-live-in-stored-procedures)** <br>What are the arguments for stored procedures? · And what are the arguments against them? · You inherit 800 stored procedures. Do you move them all into C#? · How do you deploy a procedure change without downtime?

★ **[40. How do you keep dynamic SQL safe?](#40-how-do-you-keep-dynamic-sql-safe)** <br>A stored procedure protects against SQL injection. True? · Then replacing one quote with two is enough? · Does sp_executesql have another advantage? · Which rights does the dynamic part run with?

**[41. How do you write a search with many optional filters?](#41-how-do-you-write-a-search-with-many-optional-filters)** <br>You pass @From although the text may not contain it. Is that allowed? · What is parameter sniffing? · Is sniffing bad then? · What does RECOMPILE cost? · The user wants to search for a part of a name. What changes?

**[42. How do you pass a list of IDs?](#42-how-do-you-pass-a-list-of-ids)** <br>Why not a text like '101,104'? · Any limits? · How does EF Core do it, for a Contains with a list?

#### 13. Functions and views

**[43. Which types of functions are there, and which one do you prefer?](#43-which-types-of-functions-are-there-and-which-one-do-you-prefer)** <br>Why are scalar functions slow when they are not inlined? · Didn't SQL Server 2019 solve this with scalar UDF inlining? · What is the problem with multi-statement table-valued functions?

**[44. What is a view, and is it faster than the query inside it?](#44-what-is-a-view-and-is-it-faster-than-the-query-inside-it)** <br>What about an indexed view? · Can you modify data through a view? · Our views are nested five levels deep. Is that a problem?

#### 14. Errors and transactions in T-SQL

★ **[45. How do you handle errors in a stored procedure?](#45-how-do-you-handle-errors-in-a-stored-procedure)** <br>Why roll back before writing the log? · If XACT_ABORT rolls back anyway, why do you need CATCH? · What does XACT_STATE tell you? · THROW or RAISERROR? · Is there a trap with THROW?

**[46. Which errors does CATCH miss?](#46-which-errors-does-catch-miss)** <br>What does that mean for your application? · Which errors would you try again?

**[47. What happens with nested transactions?](#47-what-happens-with-nested-transactions)** <br>A procedure with its own transaction is called inside another one. What can go wrong? · How do you design for that? · Then how would you change SellLock? · What shouldn't happen inside a transaction?

#### 15. Triggers

**[48. What is a trigger, and what are the inserted and deleted tables?](#48-what-is-a-trigger-and-what-are-the-inserted-and-deleted-tables)** <br>Is the trigger part of my transaction? · Does it run if no row was changed? · When is an INSTEAD OF trigger useful? · Which changes does a trigger not see?

**[49. When would you use a trigger?](#49-when-would-you-use-a-trigger)** <br>You need a history of all changes. What would you use? · Can a trigger send a message to another system? · We added a trigger, and now EF Core fails on SaveChanges. Why?

#### 16. Quick answers to rarer questions

**[50. What is a cursor, and when is it acceptable?](#50-what-is-a-cursor-and-when-is-it-acceptable)** <br>Is a WHILE loop better than a cursor?

**[51. What is the difference between SET and SELECT for variables?](#51-what-is-the-difference-between-set-and-select-for-variables)** <br>Which one is safer?

**[52. Why not BETWEEN with dates and times?](#52-why-not-between-with-dates-and-times)** <br>Can't I use '2026-01-05 23:59:59'?

**[53. Which types for text, money and time?](#53-which-types-for-text-money-and-time)** <br>Does it matter if a parameter is nvarchar and the column is varchar? · Why not the type money? · What is LEN('a  ')?

**[54. How do a primary key and a unique constraint differ?](#54-how-do-a-primary-key-and-a-unique-constraint-differ)** <br>Would you use the email address as the primary key? · Does a foreign key create an index?

**[55. Can SQL Server work with JSON?](#55-can-sql-server-work-with-json)** <br>How do you make a search inside the JSON fast?

**[56. What does WITH (NOLOCK) do?](#56-what-does-with-nolock-do)** <br>Reports block our orders. What would you do instead?

**[57. What is new in T-SQL that you would use?](#57-what-is-new-in-t-sql-that-you-would-use)** <br>What is a compatibility level? · What does the WINDOW clause do?

<!-- /questions -->

## Sources

### Where the questions come from

The number in brackets shows how many questions about this topic were read there.

red-gate.com (7); mssqltips.com (2 lists) (27); toptal.com (33); wecreateproblems.com (53); guru99.com (27); devinterview-io (GitHub) (12); datacamp.com (6); adaface.com (24); learnsql.com (3 lists) (41); hyring.com (27); techinterview.org (19); mygreatlearning.com (24); atypicalesper (dev atlas) (30); prachub.com (2 interview reports) (2); glassdoor.com (4 pages of reports) (2); algomaster.io (15); coddy.tech (3 lists) (32); codemag.com (2 articles) (16); brentozar.com (2 lists) (6); dev.to/gowthampotureddi (2 articles) (12); dev.to/de_clerke (22); papersadda.com (28); interviewquery.com (interview report) (3); dice.com (1); Mercer Mettl (21); golinuxcloud.com (36); techrepublic.com (4); indeed.com (15); sqlservercentral.com (25); datadriven.io (4); im-rajat (GitHub) (25); softwaretestinghelp.com (15).

Two of these pages, from toptal.com and dev.to, were longer than the part that could be read. Several collections of one website count as one source. The groups and counts were made for this book.

### Technical facts

- [SELECT and its logical processing order](https://learn.microsoft.com/sql/t-sql/queries/select-transact-sql)
- [ORDER BY, OFFSET and FETCH](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql)
- [IS DISTINCT FROM](https://learn.microsoft.com/en-us/sql/t-sql/queries/is-distinct-from-transact-sql)
- [COALESCE](https://learn.microsoft.com/sql/t-sql/language-elements/coalesce-transact-sql)
- [The OVER clause](https://learn.microsoft.com/sql/t-sql/queries/select-over-clause-transact-sql)
- [The WINDOW clause](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-window-transact-sql)
- [Common table expressions](https://learn.microsoft.com/sql/t-sql/queries/with-common-table-expression-transact-sql)
- [Recursive common table expressions](https://learn.microsoft.com/en-us/sql/t-sql/queries/recursive-common-table-expression-transact-sql)
- [UPDATE](https://learn.microsoft.com/sql/t-sql/queries/update-transact-sql)
- [MERGE](https://learn.microsoft.com/sql/t-sql/statements/merge-transact-sql)
- [TRUNCATE TABLE](https://learn.microsoft.com/en-us/sql/t-sql/statements/truncate-table-transact-sql)
- [IDENTITY](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql-identity-property)
- [Table variables](https://learn.microsoft.com/en-us/sql/t-sql/data-types/table-transact-sql)
- [sp_executesql](https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/sp-executesql-transact-sql)
- [SQL injection](https://learn.microsoft.com/sql/relational-databases/security/sql-injection)
- [Parameter sensitive plan optimization](https://learn.microsoft.com/sql/relational-databases/performance/parameter-sensitive-plan-optimization)
- [Optional parameter plan optimization](https://learn.microsoft.com/en-us/sql/relational-databases/performance/optional-parameter-optimization)
- [Limits of user-defined functions](https://learn.microsoft.com/en-us/sql/relational-databases/user-defined-functions/create-user-defined-functions-database-engine)
- [Scalar function inlining](https://learn.microsoft.com/sql/relational-databases/user-defined-functions/scalar-udf-inlining)
- [Intelligent query processing](https://learn.microsoft.com/sql/relational-databases/performance/intelligent-query-processing-details)
- [TRY ... CATCH](https://learn.microsoft.com/sql/t-sql/language-elements/try-catch-transact-sql)
- [SET XACT_ABORT](https://learn.microsoft.com/sql/t-sql/statements/set-xact-abort-transact-sql)
- [THROW](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/throw-transact-sql?view=sql-server-2017)
- [CREATE TRIGGER](https://learn.microsoft.com/sql/t-sql/statements/create-trigger-transact-sql)
- [EF Core, triggers and the OUTPUT clause](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/misc)
- [EF Core and lists as parameters](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew)
- [REGEXP_LIKE](https://learn.microsoft.com/en-us/sql/t-sql/functions/regexp-like-transact-sql)
- [What is new in SQL Server 2025](https://learn.microsoft.com/sql/sql-server/what-s-new-in-sql-server-2025)

### How the queries were run

All results were produced on 25 December 2026 with SQL Server 2025, version 17.0.5075.4, Enterprise Developer edition, in a Linux container on a cloud machine with four processor cores. The database had compatibility level 170. For the comparison with SQL Server 2017 in chapter 11, the same server ran at level 140, which gives the optimizer the behaviour of that version.

Each query with a result beside it was run on a fresh copy of the shop database. A script copied the code and the output, removed the "rows affected" lines and the name of the server, and lined up the columns. The error log table, the price log table and one helper table in chapters 10, 14 and 15 were created before the shown code.

The speed tests used a table with a million orders and ran five times. The text shows the lowest and the highest time. The tests with eight sessions ran three times for each method. Your numbers will be different. The difference between the versions is what counts.

What wasn't tested: older versions of SQL Server, Azure SQL, EF Core, other database systems, the search and paging procedures under load, and the scenarios with billions of rows. These parts rest on the documentation or on general experience.

Left out on purpose: how to design indexes and read execution plans, isolation levels and deadlocks in detail, backups, replication and administration, and database design with normal forms. They are asked in the same interviews, but each is a subject of its own.

The clerk in the office and the advice on how to answer are teaching decisions, not official rules. Claude, an AI assistant, researched and helped write this book.
