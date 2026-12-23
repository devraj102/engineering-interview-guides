# EF Core

*Technical mastery and interview guide for senior .NET engineers*

Last updated: 23 December 2026

Use this guide in three passes. Read sections 1 to 9 for understanding, answer section 11 out loud without looking, then use only the cheat sheet on the last day. Examples use C# and SQL Server, and version differences are marked where they matter.

## Cheat sheet

| Topic | Remember |
| --- | --- |
| IQueryable | Still SQL. After `ToList` it’s memory, so filter first. |
| N+1 | Too many queries. Use a projection, or Include if you’ll edit. |
| Cartesian explosion | Too many rows. Split query costs extra round trips. |
| Paging | `Skip` reads what it skips. Keyset: unique sort + index. |
| Slow query | Count, SQL, plan, fix, measure. |
| DbContext | One per unit of work. Not thread-safe. |
| Tracking | Compares a snapshot on save. Same key = same object. |
| AsNoTracking | For reads only. Not needed on projections. |
| `Update(entity)` | Marks every column. Load and apply the DTO instead. |
| SaveChanges | One call = one transaction. |
| Retries | With your own transaction, use the execution strategy. |
| Isolation | Read committed is the default. Lost updates still happen. |
| Concurrency | `rowversion` goes to the client and back. Conflict = 409. |
| Stock or seats | One conditional update, then check rows affected. |
| ExecuteUpdate | Skips tracking, audit interceptors, concurrency checks. |
| Deleting a parent | Required: children deleted. Optional: foreign key set to null. |
| Inheritance | TPH by default. TPT is usually the slowest. |
| Migrations | Script or bundle in the pipeline. Expand, then contract. |
| Save and publish | Outbox, in the same transaction. |
| Raw SQL | `FromSql` is safe. `FromSqlRaw` with pasted values is not. |
| Pool timeouts | Find what holds connections before raising the limit. |
| Every answer | How it works, what it costs, my default, my example. |

<!-- toc -->

- [Cheat sheet](#cheat-sheet)
- [Topic map](#topic-map)
- [1. How EF Core works](#1-how-ef-core-works)
  - [What happens inside a query](#what-happens-inside-a-query)
- [2. DbContext and its lifetime](#2-dbcontext-and-its-lifetime)
- [3. Modelling and relationships](#3-modelling-and-relationships)
  - [Keys](#keys)
  - [Deleting a parent](#deleting-a-parent)
  - [Inheritance](#inheritance)
  - [Smaller mapping tools](#smaller-mapping-tools)
- [4. Change tracking](#4-change-tracking)
  - [When EF looks for changes](#when-ef-looks-for-changes)
  - [Add, Attach and Update](#add-attach-and-update)
- [5. Loading related data](#5-loading-related-data)
- [6. Query performance](#6-query-performance)
- [7. Saving, transactions and concurrency](#7-saving-transactions-and-concurrency)
  - [What SaveChanges does](#what-savechanges-does)
  - [Transactions](#transactions)
  - [Isolation levels](#isolation-levels)
  - [Two users editing the same row](#two-users-editing-the-same-row)
  - [ExecuteUpdate and ExecuteDelete](#executeupdate-and-executedelete)
- [8. Migrations, design and production](#8-migrations-design-and-production)
  - [Applying migrations](#applying-migrations)
  - [Design questions](#design-questions)
  - [Versions to know](#versions-to-know)
- [9. Troubleshooting and security](#9-troubleshooting-and-security)
  - [Production symptoms](#production-symptoms)
  - [SQL injection and raw SQL](#sql-injection-and-raw-sql)
  - [Other security points](#other-security-points)
- [10. What a senior interviewer listens for](#10-what-a-senior-interviewer-listens-for)
  - [How the answer grows with the role](#how-the-answer-grows-with-the-role)
  - [Your own examples](#your-own-examples)
- [11. Test yourself](#11-test-yourself)
  - [Mock interview scenarios](#mock-interview-scenarios)
- [Sources](#sources)

<!-- /toc -->

## Topic map

If time is short, study the P1 rows first. Depth and priority are separate: SQL injection needs only a short explanation, but you must know it.

- **Depth:** L1 = reference, L2 = working understanding, L3 = internals and failure modes.
- **Priority:** P1 = critical, P2 = important, P3 = supporting. These are judgments based on published question sets and everyday engineering work, not measured frequencies.

| Topic | Section | Depth | Priority |
| --- | --- | --- | --- |
| Query translation and execution | 1 | L3 | P1 |
| IQueryable vs IEnumerable | 1 | L2 | P1 |
| DbContext lifetime and thread safety | 2 | L2 | P1 |
| Change tracking and identity resolution | 4 | L3 | P1 |
| N+1, Include and split queries | 5 | L2 | P1 |
| Diagnosing slow queries | 6 | L3 | P1 |
| SaveChanges and transactions | 7 | L3 | P1 |
| Isolation levels | 7 | L2 | P1 |
| Optimistic concurrency | 7 | L3 | P1 |
| ExecuteUpdate and its side effects | 7 | L2 | P1 |
| Migrations without downtime | 8 | L2 | P1 |
| SQL injection and raw SQL | 9 | L1 | P1 |
| Keyset paging | 6 | L2 | P2 |
| Relationships and cascade delete | 3 | L2 | P2 |
| Inheritance mapping | 3 | L2 | P2 |
| Retries and commit failures | 7 | L3 | P2 |
| Outbox pattern | 8 | L2 | P2 |
| Repository pattern, EF Core vs Dapper | 8 | L2 | P2 |
| Query filters, soft delete, tenancy | 8 | L2 | P2 |
| Metrics, pool exhaustion, deadlocks | 9 | L2 | P2 |
| Context pooling and compiled queries | 2, 6 | L1 | P3 |
| Complex types, value converters, shadow properties | 3 | L1 | P3 |

## 1. How EF Core works

**Depth L3 · Priority P1**

EF Core does two jobs. It translates LINQ into SQL, and it remembers what it loaded so it can work out what changed.

![EF Core turns LINQ into SQL, then turns your changes into SQL](images/ef-core-read-save-path.svg)

*EF Core read and save path. The two highlighted steps are change tracking.*

- **Deferred execution.** Building a query does nothing. It runs when you call `ToListAsync`, `FirstAsync` or `CountAsync`, or loop over it.
- **IQueryable vs IEnumerable.** `IQueryable` is still a query, so a `Where` becomes SQL. After `AsEnumerable()` or `ToList()`, every later filter runs in your app’s memory.
- **Code that can’t be translated.** EF Core throws an error if a filter calls your own C# method. Only the final `Select` may run C# in memory.
- **Query cache.** EF compiles each query shape once and reuses it. Values held in variables become SQL parameters and share one entry. Constants built into dynamic queries compile again for every value.

```csharp
// Bad: loads the whole table, then filters in memory
var bad = db.Orders.AsEnumerable().Where(o => o.Total > 1000).ToList();

// Good: the filter becomes a SQL WHERE
var good = await db.Orders.Where(o => o.Total > 1000).ToListAsync();
```

### What happens inside a query

1. EF looks for a compiled version of this query shape in its cache.
2. If there isn’t one, the database provider translates the expression tree into SQL, and EF caches the result.
3. The SQL runs with your values as parameters, and raw rows come back.
4. For a tracking query, EF checks each row’s key. If that entity is already tracked, you get the existing object. If not, EF creates it and takes a snapshot.
5. EF connects navigation properties between the entities it is tracking. This is called fix-up.

**A trap in step 4:** if you query a row again on the same context, EF returns the object you already have, with its old values. Use a new context or `ReloadAsync()` to see changes made by others.

**Version difference:** `ids.Contains(x.Id)` has produced different SQL over time. Before EF Core 8 the values were written into the SQL. EF Core 8 sent them as one JSON parameter. EF Core 10 sends one parameter per value. If a `Contains` query slows down after an upgrade, check this first.

**Say this:** “While it’s IQueryable, I’m still writing SQL. Once I enumerate, I’m working in memory, so I filter, page and project before that point.”

## 2. DbContext and its lifetime

**Depth L2 · Priority P1**

A DbContext is a short-lived unit of work: load, change, save, dispose. Most lifetime bugs come from keeping it too long or sharing it.

- **Scoped by default.** `AddDbContext` gives each HTTP request its own instance.
- **Not thread-safe.** Two queries at once on one context, such as `Task.WhenAll`, can fail with “A second operation was started on this context”. Use one context per parallel task.
- **Background services are singletons.** They can’t take a scoped DbContext directly. Create a scope per job, or use `IDbContextFactory`.
- **It doesn’t hold a connection open.** EF opens a connection just before each operation and closes it after, unless you start a transaction.
- **Context pooling** (`AddDbContextPool`) reuses context objects to save setup cost. It is separate from ADO.NET connection pooling. `OnConfiguring` runs only once per pooled instance, so never set per-request state such as a tenant ID there.

```csharp
public class InvoiceWorker(IDbContextFactory<AppDbContext> factory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            // new context per run
            await using var db = await factory.CreateDbContextAsync(ct);
            // load, change, save
            await Task.Delay(TimeSpan.FromMinutes(1), ct);
        }
    }
}
```

**Say this:** “One context per unit of work. In a web API that’s the request. In a background job I create it per job, because a long-lived context keeps tracking entities, so memory grows and data goes stale.”

## 3. Modelling and relationships

**Depth L2 · Priority P2**

The model decides what SQL is possible later, so mapping mistakes are expensive to undo. EF applies conventions first, then data annotations, then the Fluent API, and the last one wins.

### Keys

- **Identity (int or long)** is small and ordered, but you don’t know the value until after the insert.
- **GUID** can be created in the app before saving, which helps with retries and offline work. It is larger, and random values fragment a clustered index. EF’s SQL Server provider generates sequential GUIDs to reduce that.

### Deleting a parent

| Relationship | Foreign key | Default when the parent is deleted |
| --- | --- | --- |
| Required | Not nullable | Children are deleted |
| Optional | Nullable | Children loaded in the context get a null foreign key |

- For an optional relationship, children you haven’t loaded can make the delete fail in the database.
- SQL Server rejects a model with several cascade paths to the same table. Make one relationship optional, or handle that delete in code.
- With soft delete, turn off database cascade. Otherwise one real delete can remove rows you meant to keep.

### Inheritance

Microsoft’s benchmark loaded 35,000 rows from a hierarchy of seven types:

| Strategy | Tables | Time | Memory | Choose it when |
| --- | --- | --- | --- | --- |
| TPH | One for the whole hierarchy | 149 ms | 40 MB | Default choice |
| TPC | One per concrete type | 158 ms | 46 MB | You mostly query one leaf type |
| TPT | One per type, joined | 313 ms | 75 MB | Rarely, when the schema is fixed |

### Smaller mapping tools

- **Complex types** hold a value with no identity, such as an address, in the parent’s table or a JSON column. Microsoft now recommends them over owned entities for this.
- **Value converters** change how a property is stored, such as an enum saved as text.
- **Shadow properties** exist in the database and model but not in your class, such as `LastModified`.

**Say this:** “I start with one table per hierarchy, because joins usually cost more than empty columns. I decide delete behaviour explicitly instead of trusting the default.”

## 4. Change tracking

**Depth L3 · Priority P1**

When EF loads an entity, it stores a snapshot of the original values. On `SaveChanges` it compares the two and updates only the columns that changed.

| State | Meaning | On SaveChanges |
| --- | --- | --- |
| Added | New entity | INSERT |
| Unchanged | Loaded, not edited | Nothing |
| Modified | A value changed | UPDATE of the changed columns |
| Deleted | Marked for removal | DELETE |
| Detached | EF doesn’t know it | Nothing |

- **Identity resolution.** One context holds one object per key. If 100 posts share a blog, they all point to the same blog object.
- **AsNoTracking** skips the snapshot, so reads are lighter. In Microsoft’s own benchmark (10 blogs, 20 posts each) it took about 30% less time and used 233 KB instead of 380 KB.
- **The catch.** Edits to untracked entities aren’t saved, and the same row can appear as several objects. `AsNoTrackingWithIdentityResolution` fixes the duplicates.
- **Projections to a DTO aren’t tracked anyway**, so `AsNoTracking` adds nothing there.

**Updating from an API request.** The entity arrives as JSON, so EF isn’t tracking it. There are two ways to save it:

```csharp
// Risky: marks every column as modified, so missing fields overwrite good data
db.Orders.Update(orderFromClient);

// Safer: load it, copy the allowed fields, save only what changed
var order = await db.Orders.FindAsync(id);
db.Entry(order!).CurrentValues.SetValues(dto);
await db.SaveChangesAsync();
```

### When EF looks for changes

Setting a property doesn’t notify EF. EF compares values when it runs `DetectChanges`, which `SaveChanges`, `ChangeTracker.Entries()` and `HasChanges()` call for you. The cost grows with the number of tracked entities, so it matters at thousands, not dozens. For large jobs, save in batches and start a new context for each batch.

### Add, Attach and Update

| Method | State it sets | SQL on save |
| --- | --- | --- |
| `Add` | Added | INSERT |
| `Attach` | Unchanged | Nothing until you change a value |
| `Update` | Modified, every property | UPDATE of all columns |

All three also apply to related objects reachable from the entity. With database-generated keys, `Attach` and `Update` treat an object with no key value as new and insert it.

**The error to recognise:** “another instance with the same key value is already being tracked”. It means you loaded a row, then attached a second object with the same key. Either change the object you loaded or attach the new one, never both.

**Say this:** “I track when I’m going to save, and use no-tracking or a projection for reads. For updates from an API, I load then apply the DTO, so I don’t overwrite columns the client never sent.”

## 5. Loading related data

**Depth L2 · Priority P1**

EF Core doesn’t query for related data by default. A navigation can still be filled in if those entities are already tracked, which can hide a missing Include in tests. The loading method you choose decides how many queries run and how many rows come back.

| Method | How | Queries | Use it when |
| --- | --- | --- | --- |
| Projection | `Select` into a DTO | Usually 1 | Read endpoints: the best default |
| Eager | `Include` | 1, or more with split | You’ll edit the parent and its children |
| Explicit | `Entry(x).Collection(...).LoadAsync()` | 1 per call | You find out later that you need it |
| Lazy | Proxies, on property access | 1 per access | Rarely; it is off by default |

**N+1** means one query for the list, then one more for each item. With 100 orders you run 101 queries. It hides well, because each query is fast on its own.

```csharp
// N+1: with lazy loading, each order runs another query
var orders = await db.Orders.ToListAsync();
foreach (var o in orders) total += o.Items.Count;

// Fixed: one query, only the data you need
var rows = await db.Orders
    .Select(o => new { o.Id, ItemCount = o.Items.Count })
    .ToListAsync();
```

**Cartesian explosion** is the opposite problem: one query, far too many rows. Include two sibling collections of 10 items each and SQL returns 10 × 10 = 100 rows for one parent.

`AsSplitQuery()` fixes that by running a separate query per collection. It has costs:

- **More round trips**, which hurts when the database is far away.
- **Possible inconsistency**, because data can change between the queries. A snapshot or serializable transaction prevents it.
- **Paging needs a unique sort before EF Core 10.** Sort by date and then ID, or the split queries may pick different rows. EF Core 10 adds the key for you.

**Say this:** “I project by default. I use Include when I need the entities, and split queries when I include more than one collection, as long as I can accept the extra round trips.”

## 6. Query performance

**Depth L3 · Priority P1**

Work from evidence to fix. This order matters, because interviewers watch whether you measure before you change anything.

1. **Find the query.** Use your monitoring tool or EF’s logs. `TagWith("GetOrders")` adds a comment to the SQL so you can trace it back to code.
2. **Count the queries.** Many small ones for one request means N+1.
3. **Read the SQL.** `ToQueryString()` shows it. Look for too many columns, too many joins, or a missing WHERE.
4. **Check the actual execution plan.** Look for scans, key lookups, and row estimates far from the real numbers.
5. **Fix the cheapest cause first,** then measure again with production-sized data.

| What you see | Likely cause | Fix |
| --- | --- | --- |
| One query, then many more | N+1 | Projection or Include |
| Far more rows than expected | Two or more collection Includes | Split query or projection |
| Page 1 fast, page 5,000 slow | `Skip` still reads the skipped rows | Keyset paging |
| Index exists but SQL scans | Function on the column, `EndsWith`, or a type mismatch | Rewrite the filter; match the column type |
| Slow only for some values | Parameter sniffing: a plan built for different data | Compare plans, update statistics, then consider a hint |
| Memory jumps on an export | `ToList` loads everything | `AsAsyncEnumerable` or batches |
| Bulk change takes minutes | Load, loop, save | `ExecuteUpdate` |

**Keyset paging** remembers the last row instead of counting from the start:

```csharp
var page = await db.Orders
    .OrderBy(o => o.CreatedAt).ThenBy(o => o.Id)          // unique order
    .Where(o => o.CreatedAt > lastDate
             || (o.CreatedAt == lastDate && o.Id > lastId))
    .Take(20)
    .ToListAsync();
```

It needs a matching index on (`CreatedAt`, `Id`), and it can’t jump to page 57. Use `Skip` and `Take` if users really need page numbers.

Compiled queries and context pooling save small amounts per call. Mention them last, for very hot paths only.

**Say this:** “I look at the query count, then the SQL, then the plan. Most fixes are a projection or an index. I reach for raw SQL or Dapper when EF can’t express the query well, not as a first reaction.”

## 7. Saving, transactions and concurrency

**Depth L3 · Priority P1**

### What SaveChanges does

1. Runs `DetectChanges` to find what is new, changed or deleted.
2. Orders the commands so parents are inserted before children.
3. Starts a transaction if one is needed and you haven’t started your own.
4. Sends commands in batches, up to 42 statements each on SQL Server by default.
5. Reads back generated keys and gives them to the child rows.
6. Checks the affected row counts, which is how it detects a concurrency conflict.
7. Commits, then marks the entities as Unchanged.

If you already have a transaction open, EF creates a savepoint first, so a failed save can be corrected and retried. It doesn’t do this when MARS (multiple active result sets) is enabled.

### Transactions

One `SaveChanges` call is already one transaction. If the third of five changes fails, none are saved.

You need your own transaction when you call `SaveChanges` more than once, or mix it with `ExecuteUpdate`. If automatic retries are on, EF rejects a manual transaction unless you run it through the execution strategy:

```csharp
var strategy = db.Database.CreateExecutionStrategy();
await strategy.ExecuteAsync(async () =>
{
    // new context on each try, because a retry replays the whole block
    await using var ctx = await factory.CreateDbContextAsync();
    await using var tx = await ctx.Database.BeginTransactionAsync();
    // load, change and save using ctx
    await ctx.SaveChangesAsync();
    await tx.CommitAsync();
});
```

If the connection drops during the commit, you can’t tell whether it succeeded. A blind retry could insert twice, so use a client-generated ID or check before retrying.

### Isolation levels

Isolation decides what your transaction can see while others are writing. Higher levels prevent more problems but cause more waiting or more retries.

| Level | Dirty read | Same row changes on re-read | New rows appear on re-read | How SQL Server does it |
| --- | --- | --- | --- | --- |
| Read uncommitted | Possible | Possible | Possible | No read locks |
| Read committed | Prevented | Possible | Possible | Short read locks, or row versions |
| Repeatable read | Prevented | Prevented | Possible | Holds read locks to the end |
| Serializable | Prevented | Prevented | Prevented | Holds range locks to the end |
| Snapshot | Prevented | Prevented | Prevented | Row versions from the start |

- **Read committed is the default.** It doesn’t prevent lost updates: two users can read the same row, then both save.
- **Row versioning for read committed** (RCSI) stops readers and writers blocking each other. It is on by default in Azure SQL Database and off in SQL Server.
- **Snapshot isn’t the same as serializable.** Two transactions can each read valid data, change different rows, and together break a rule. This is called write skew.
- **`NOLOCK` is not a performance fix.** It can return data that was never committed.

### Two users editing the same row

By default the last save wins and the first user’s change is lost. A `rowversion` column prevents that. EF adds the version it read to the WHERE clause:

```sql
UPDATE Orders SET Status = @p0 WHERE Id = @p1 AND Version = @p2;
```

Zero rows updated means someone else changed it, so EF throws `DbUpdateConcurrencyException`. In a web API, the client must send back the version it originally read:

```csharp
db.Entry(order).Property(o => o.Version).OriginalValue = dto.Version;
```

Then catch the exception and return 409 Conflict, or merge the changes if that is safe.

**When conflicts are frequent,** such as the last seat or limited stock, let the database decide in one statement:

```csharp
var rows = await db.Products
    .Where(p => p.Id == id && p.Stock >= qty)
    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - qty));

if (rows == 0) return Conflict("Out of stock");
```

### ExecuteUpdate and ExecuteDelete

These run one SQL statement without loading any entities, which makes them right for bulk changes. They skip several things you may rely on:

- They run **immediately**, not when you call `SaveChanges`.
- **Tracked entities aren’t refreshed**, so a later save can overwrite the change.
- **SaveChanges interceptors don’t run**, so audit fields and soft delete built there are skipped.
- **Concurrency tokens aren’t checked** unless you add them to the `Where`.

There is no matching bulk insert. `Add` and `SaveChanges` batch reasonably well for thousands of rows. For millions, use `SqlBulkCopy` into a staging table, then merge.

**Say this:** “Optimistic concurrency is my default, because most edits don’t collide. For stock or bookings I use a single conditional update, so there’s no gap between checking and changing.”

## 8. Migrations, design and production

**Depth L2 · Priority P1 for migrations, P2 for design**

### Applying migrations

Run migrations as a separate deployment step, not from every running copy of the app.

| Option | Good for | Watch out for |
| --- | --- | --- |
| Idempotent SQL script | DBA review; databases at different versions | Runs outside EF’s migration lock |
| Migration bundle | CI/CD, no SDK needed on the server | You can’t preview its SQL |
| `Migrate()` at startup | Local work, small single-instance apps | The app needs rights to change the schema; no review |

Many articles say `Migrate()` at startup is unsafe because several instances race. EF Core 9 added a database lock for that. The remaining problems are permissions, review and rollback.

**Renaming a column with no downtime** takes more than one release, because old and new code run side by side:

1. Add the new column, allowing nulls.
2. Deploy code that writes to both columns, then copy the old data across in batches.
3. Deploy code that reads and writes only the new column.
4. Drop the old column in a later release.

### Design questions

- **Repository over EF Core?** DbContext is already a unit of work and DbSet is already a repository. Add your own layer for complex reusable queries or a clean domain boundary, not just to wrap `Add` and `Find`.
- **EF Core or Dapper?** Many systems use both: EF for writes and business rules, Dapper or raw SQL for heavy reports.
- **Soft delete and multi-tenancy.** Use global query filters, so nobody forgets the WHERE clause. EF Core 10 lets you name filters and switch off just one. Filters don’t apply to SQL sent with `ExecuteSql` or Dapper.
- **Testing.** The in-memory provider doesn’t behave like SQL Server: no real transactions, constraints or SQL translation. Test queries against a real SQL Server in a container.
- **Saving and publishing an event.** A database transaction doesn’t cover your message queue. Save the event in an outbox table in the same transaction and publish it afterwards.

### Versions to know

| Version | Runs on | Supported until | Worth mentioning |
| --- | --- | --- | --- |
| EF Core 11 | .NET 11 | 14 Nov 2028 | Leaner split queries, `FullJoin` |
| EF Core 10 | .NET 10 | 10 Nov 2028 | `LeftJoin`, named query filters, JSON column type |
| EF Core 8 and 9 | .NET 8 | Ended 10 Nov 2026 | A good reason to upgrade |

**Say this:** “Migrations go through the pipeline as a reviewed script or a bundle. For breaking changes I expand first and contract later, so I can roll back the app without rolling back the database.”

## 9. Troubleshooting and security

**Depth L2 · Priority P1 for security, P2 for the rest**

### Production symptoms

Start from evidence, then name the cause. The metric names below are built into EF Core 9 and later, under `microsoft.entityframeworkcore`.

| Symptom | Evidence | Usual cause | Fix |
| --- | --- | --- | --- |
| Timeout getting a connection from the pool | Open connections, request duration | Slow queries, long transactions, too many parallel contexts | Fix what holds the connection before raising the pool size |
| Deadlock (error 1205) | SQL Server deadlock graph | Transactions touch rows in a different order, or scan for lack of an index | Same order everywhere, short transactions, add the index, retry the whole unit |
| Memory climbs steadily | `active_dbcontexts` | Contexts not disposed, or kept too long | One context per unit of work |
| High app CPU on simple queries | `compiled_query_cache_misses` | Constants inside dynamically built queries | Use variables so values become parameters |
| Many 409 responses | `optimistic_concurrency_failures` | Too many users editing one row | Split the row, or use a conditional update |
| App hangs under load | Thread count, queued requests | `.Result` or `.Wait()` on async calls | Async all the way through |

### SQL injection and raw SQL

LINQ sends your values as parameters. The risk returns when you build SQL text yourself.

```csharp
// Safe: each value becomes a parameter
db.Orders.FromSql($"SELECT * FROM Orders WHERE Email = {email}");

// Dangerous: the value is pasted into the SQL text
db.Orders.FromSqlRaw($"SELECT * FROM Orders WHERE Email = '{email}'");
```

Column and table names can’t be parameters. If a user picks a sort column, match it against a fixed list in code.

### Other security points

- **Least privilege.** The app’s login shouldn’t be able to change the schema. Give that right to the migration step only.
- **Overposting.** Bind requests to a DTO, so a client can’t set fields such as `IsAdmin` or `TenantId`.
- **Logs.** `EnableSensitiveDataLogging` writes parameter values, including personal data. Keep it off in production.
- **Tenant isolation.** A query filter is a good default, but raw SQL and `IgnoreQueryFilters` can bypass it. For high-risk data, add row-level security in the database.

**Say this:** “I’d look at what is holding the connections before I touch the pool size. A bigger pool often just moves the queue into the database.”

## 10. What a senior interviewer listens for

At 10+ years, the definition only gets you to the next question. A strong answer has four parts: how it works underneath, what it costs, your default choice, and a time it mattered in production.

| Topic | An average answer | What they’re waiting to hear |
| --- | --- | --- |
| Slow query | “Add AsNoTracking and an index” | You check the query count, SQL and plan before changing anything |
| N+1 | “Use Include” | How you’d catch it before production, such as a test that counts queries |
| Include | “It loads related data” | Row explosion, and what split queries cost |
| AsNoTracking | “It’s faster, use it everywhere” | When it breaks updates, and that projections don’t need it |
| DbContext | “It’s scoped” | Why it isn’t thread-safe, and what you do in a background job |
| Concurrency | “Use rowversion” | The client must send the version back, and when you’d choose a different approach |
| ExecuteUpdate | “Faster bulk update” | It skips audit logic, tracking and concurrency checks |
| Migrations | “Run update-database” | Review, rollback and zero-downtime changes |
| Repository pattern | “Best practice” | What it adds over DbContext, and what it costs |

**If you don’t know,** say what you do know and how you’d find out: “I haven’t used compiled models. I’d measure startup time first to see if it’s worth it.” That sounds more senior than a guess.

### How the answer grows with the role

Take one problem: “Saving orders is slow and sometimes fails at peak time.” Titles vary by company, so treat this as a guide to scope.

| Role | What the answer covers |
| --- | --- |
| Senior | Finds the blocking query, shortens the transaction, makes retries safe, and adds an alert so it doesn’t return |
| Staff | Sees the same pattern in other services, agrees shared rules for retries and duplicate requests, and moves slow work out of the request |
| Principal or Architect | Asks whether orders and reporting should share a database, compares a read replica with splitting the service, weighs cost and migration risk, and says what not to build yet |

Don’t jump to the principal answer first. Show you can find the fault, then widen the scope.

### Your own examples

Fill these in with real numbers where you can. One true story can answer several questions.

| Prompt | Your example |
| --- | --- |
| A slow query you fixed: before, cause, after |  |
| A data bug from two people editing at once |  |
| A migration or release that went wrong |  |
| A time you chose raw SQL, Dapper or a stored procedure over EF |  |
| A bulk job you made faster |  |
| A data access decision you’d make differently today |  |

## 11. Test yourself

Say your answer out loud, then open the question to check. The follow-ups are in the order an interviewer would usually go deeper.

<details>
<summary>An endpoint is fast in testing but times out in production. What do you do?</summary>

**Answer:** Production has more data and more users. I find the query in monitoring, count queries per request, read the SQL, then check the actual plan. Usual causes are N+1, a missing index, no paging, or stale statistics.

**Follow-up:** It’s one query and the index exists. What now? Check whether the filter can use the index, then parameter sniffing, then blocking by other transactions.

**Then:** How do you stop it happening again? Test with production-sized data, alert on slow queries, and cap page size.

**Avoid:** Raising the command timeout.

</details>

<details>
<summary>Your log shows 1 query, then 50 almost identical ones. What happened?</summary>

**Answer:** N+1. The code loads 50 parents, then touches a related property on each. I’d replace it with a projection, or an Include if I need the entities.

**Follow-up:** Can it happen with lazy loading off? Yes, when code runs a query inside a loop.

**Then:** How would you catch it early? An integration test with a command interceptor that fails above a set query count.

**Avoid:** Saying Include is always the fix.

</details>

<details>
<summary>You include three collections and the query becomes very slow. Why?</summary>

**Answer:** The joins multiply the rows. I’d project only what’s needed, or use `AsSplitQuery`.

**Follow-up:** Why not split every query? More round trips, and data can change between them.

**Then:** How do you keep split queries consistent? A snapshot transaction, if the business case needs it.

**Avoid:** Blaming EF without looking at the row count.

</details>

<details>
<summary>Can you run three EF queries in parallel to speed up a dashboard?</summary>

**Answer:** Not on one DbContext, because it isn’t thread-safe. I’d create a context per query from `IDbContextFactory`.

**Follow-up:** What does that cost? Three connections per request, which can drain the connection pool under load. The three results also aren’t one consistent snapshot.

**Then:** What else could you do? Combine them into one query, or cache the result.

**Avoid:** `Task.WhenAll` on the injected context.

</details>

<details>
<summary>How do you use EF Core inside a BackgroundService?</summary>

**Answer:** The service is a singleton and DbContext is scoped, so I create a scope or a factory context for each unit of work.

**Follow-up:** Why not keep one context for the life of the service? It tracks more and more entities, data goes stale, and one failed save can affect the next.

**Then:** Two copies of the service run. How do you avoid processing a row twice? Claim rows with one conditional update, and make the job safe to repeat.

**Avoid:** Making the DbContext a singleton.

</details>

<details>
<summary>When would you not use AsNoTracking?</summary>

**Answer:** When I’m going to change and save the entity, or when I need the same row to be the same object.

**Follow-up:** Would you make no-tracking the default? It suits read-heavy services, but then updates must opt in with `AsTracking`.

**Then:** Does it help on a DTO projection? No, nothing is tracked there.

**Avoid:** “It’s faster, so I use it everywhere.”

</details>

<details>
<summary>How does EF know which columns to update?</summary>

**Answer:** It compares current values with the snapshot taken at load, then updates only what changed.

**Follow-up:** What does `Update(entity)` do on an object from the client? It marks every property as modified, so missing fields can wipe real data.

**Then:** What about security? Binding straight to the entity lets a client set fields it shouldn’t, so I bind to a DTO.

**Avoid:** Saying EF always updates every column.

</details>

<details>
<summary>Two users edit the same record. How do you prevent a lost update?</summary>

**Answer:** A `rowversion` token. The client gets it on read and sends it back on save. If it changed, EF throws and I return 409.

**Follow-up:** What if you reload the entity just before saving? Then you compare against the latest version and miss the conflict, unless you set the original value from the client.

**Then:** What about the last item in stock? One conditional update, then check the rows affected.

**Avoid:** “Last one wins” without asking the business.

</details>

<details>
<summary>You need to deactivate 500,000 rows. How?</summary>

**Answer:** `ExecuteUpdate`, which runs as one SQL statement with nothing loaded into memory.

**Follow-up:** What could go wrong? One huge statement can hold locks and grow the transaction log, so I’d run it in batches.

**Then:** What about your audit columns? SaveChanges interceptors don’t run, so I set those columns in the same update.

**Avoid:** Loading the rows and looping.

</details>

<details>
<summary>How do you release a database change with no downtime?</summary>

**Answer:** Expand, then contract. Add the new structure, support both, move the data, and remove the old one in a later release.

**Follow-up:** Who runs the migration? A pipeline step using a reviewed script or a bundle, with its own database login.

**Then:** The release fails halfway. The old app still works because nothing was removed, so I roll back the app only.

**Avoid:** Relying on `Down` migrations in production, which can lose data.

</details>

<details>
<summary>Do you need a repository pattern over EF Core?</summary>

**Answer:** Not by default. DbContext and DbSet already do that job. I add a layer when there are complex shared queries or a domain I want to keep free of EF.

**Follow-up:** Isn’t it needed for unit testing? Mocking DbSet proves little. I test queries against a real database and unit test the business logic separately.

**Then:** What’s the downside of a generic repository? It hides useful features like projections, and often returns too much data.

**Avoid:** “It’s best practice” with no reason.

</details>

<details>
<summary>You save an order and publish an event. The save works but publishing fails. What now?</summary>

**Answer:** The two systems don’t share a transaction. I’d use an outbox: save the order and the event together, then a worker publishes the event.

**Follow-up:** Can the event be sent twice? Yes, so consumers must handle duplicates, usually by storing the message ID.

**Then:** Why not a distributed transaction? Many brokers don’t support it, and it ties the systems’ availability together.

**Avoid:** Publishing first and saving second.

</details>

### Mock interview scenarios

These have no answers on purpose. Give each one 10 minutes out loud: ask your questions first, then state your assumptions.

1. **Duplicate payments.** A service charges a card, saves the order and publishes an event. Retries are on. A few customers were charged twice last week. How did it happen, and what do you change?
2. **Tenant data leak.** In a multi-tenant app with global query filters, one customer sees another’s rows in an exported report. How do you find the cause, and how do you make it hard to repeat?
3. **Slow import.** A nightly job loads 2 million rows with EF Core. It takes six hours and memory keeps growing. Redesign it, including what happens if it stops halfway.

## Sources

Technical facts were checked against Microsoft’s EF Core documentation:

- [Efficient querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying) and [advanced performance topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Single vs split queries](https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries) and [pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- [DbContext lifetime and configuration](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Concurrency conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency), [transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions) and [connection resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Releases and support dates](https://learn.microsoft.com/en-us/ef/core/what-is-new/), [EF Core 10](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew) and [EF Core 11](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew)

* [How queries work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works) (Microsoft marks this page as out of date in places), [change detection](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection) and [identity resolution](https://learn.microsoft.com/en-us/ef/core/change-tracking/identity-resolution)
* [Efficient updating and batching](https://learn.microsoft.com/en-us/ef/core/performance/efficient-updating), [modelling for performance](https://learn.microsoft.com/en-us/ef/core/performance/modeling-for-performance) and [cascade delete](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete)
* [SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries), [EF Core metrics](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/metrics) and [SQL Server isolation levels](https://learn.microsoft.com/en-us/sql/t-sql/statements/set-transaction-isolation-level-transact-sql)

Question topics were compared with a published set of [30 EF Core interview questions](https://codewithmukesh.com/blog/efcore-interview-questions/). The follow-up chains, design advice and “Say this” lines are Claude’s own suggestions, not quotes from real interviews.

**Still to verify:** the code samples were checked by reading them against the documentation, not compiled. Points not covered by the pages above, such as write skew, sequential GUIDs, parameter sniffing and `SqlBulkCopy`, are general engineering knowledge. Benchmark figures are Microsoft’s and will differ on your data.
