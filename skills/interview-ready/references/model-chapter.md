# Model chapter

This is the approved model for the language and the amount of explanation in every interview book. Its structure, a problem that grows step by step, fits only topics of the same kind: section 4 of the skill lists the other shapes. The headings name the topic or the task, and the requests are normal sentences of one story. In a book, the answers are in their own chapter at the back. All queries ran on SQL Server 2025, and the results are real output.

## GROUP BY, ROW_NUMBER, RANK and DENSE_RANK

Run this once in an empty test database. All queries below use these tables. They are printed only because this file stands alone: a book puts them into its setup file and links to it.

```sql
CREATE TABLE Orders (OrderId int PRIMARY KEY, CustomerId int NOT NULL,
                     OrderDate date NOT NULL, Amount int NOT NULL);
CREATE TABLE Employees (EmployeeId int PRIMARY KEY, Name varchar(20) NOT NULL,
                        Department varchar(20) NOT NULL, Salary int NOT NULL);
CREATE TABLE Subscribers (SubscriberId int PRIMARY KEY, Email varchar(50) NOT NULL);

INSERT INTO Orders VALUES
    (101, 1, '2026-01-05', 120), (102, 2, '2026-01-05', 80),
    (103, 1, '2026-01-06', 40),  (104, 3, '2026-01-08', 190),
    (105, 2, '2026-01-09', 80),  (106, 1, '2026-01-12', 60);
INSERT INTO Employees VALUES
    (1, 'Ivy', 'IT', 9000),    (2, 'Jon', 'IT', 9000),    (3, 'Kim', 'IT', 6000),
    (4, 'Leo', 'Sales', 5000), (5, 'Mia', 'Sales', 4000), (6, 'Ned', 'Sales', 3000);
INSERT INTO Subscribers VALUES
    (1, 'ann@shop.test'), (2, 'bob@shop.test'), (3, 'ann@shop.test');
```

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

### Answers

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

Compare it with the top two from before. IT now has three people, because Ivy and Jon share the highest salary, and Kim earns the second highest.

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

If all salaries are equal, this returns `NULL`, and a solution with `OFFSET` returns no row.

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
