# Model chapter: one step at a time

This is the approved model for the size of the steps in every interview book. Each section has one new idea, a small table shows the stored rows before the rule is explained, and side facts stay out of the main text. All queries ran on SQL Server 2025, and the results are real output. The chapter comes from the book about SQL Server indexes, so it refers to other chapters and to answers that aren't in this file.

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

- 4.1 The table has an index on `(CustomerId)` and one on `(CustomerId, OrderDate)`. Which one can go?
- 4.2 Show the three newest orders of customer 1. How many pages does it read with the right index?
- 4.3 Which index is best for `WHERE Status = 'Open' AND Amount > 400 ORDER BY OrderDate`?

