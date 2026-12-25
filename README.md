# Engineering interview guides

Books for software engineers. They explain how things work, what goes wrong in production, and how to talk about decisions in an interview.

Each book is one Markdown file with a matching A4 book in PDF, ready to print.

A topic can have two books. The **learning guide** teaches it from the first problem to production. The **interview book** prepares you for the questions about it. Both stand side by side in the folder of the topic, as in [`topics/dotnet/async-await`](topics/dotnet/async-await).

## Topics

### Async and await in ASP.NET Core

| Book | Covers | Read | Print |
| --- | --- | --- | --- |
| Learning guide | What runs first, tasks and threads, blocking and starvation, several calls, errors, `DbContext`, cancellation, time limits and retries, background work, race conditions, limits, streams, how it works inside, deadlocks, testing, six production problems, design decisions | [Guide](topics/dotnet/async-await/async-await.md), [rules at a glance](topics/dotnet/async-await/async-await.md#21-the-rules-at-a-glance) | [PDF](topics/dotnet/async-await/Async-Await-Guide.pdf) |
| Interview book | 44 questions with 119 follow-ups: blocking and starvation, deadlocks, tasks and threads, exceptions, cancellation, race conditions, background work, code to read, scenarios, and a chapter for the last day | [Book](topics/dotnet/async-await/async-await-interview.md) | [PDF](topics/dotnet/async-await/Async-Await-Interview-Book.pdf) |

### Dependency injection in ASP.NET Core

| Book | Covers | Read | Print |
| --- | --- | --- | --- |
| Interview book | 63 questions with 150 follow-ups: why injection exists, lifetimes, scopes, singletons that hold a `DbContext`, background work, disposal and memory leaks, several implementations and keyed services, options, middleware and `HttpClient`, the service locator, testing, design for many teams, code to read, scenarios, and a chapter for the last day | [Book](topics/dotnet/dependency-injection/dependency-injection-interview.md) | [PDF](topics/dotnet/dependency-injection/Dependency-Injection-Interview-Book.pdf) |

### The ASP.NET Core pipeline: middleware and filters

| Book | Covers | Read | Print |
| --- | --- | --- | --- |
| Interview book | 65 questions with 117 follow-ups, mostly for senior engineers and architects: how the pipeline works, the order and what appears without being written, routing, middleware of your own, a response that has started, bodies, errors in one place, MVC and endpoint filters, what belongs where, traces and metrics, proxies, rate limits, timeouts, CORS, testing and cost, decisions for many teams, cases to diagnose, scenarios, and a chapter for the last day. The programs use [a small helper](topics/dotnet/middleware/Try.cs) | [Book](topics/dotnet/middleware/middleware-interview.md) | [PDF](topics/dotnet/middleware/Middleware-Interview-Book.pdf) |

### SQL Server: queries and stored procedures

| Book | Covers | Read | Print |
| --- | --- | --- | --- |
| Interview book | 57 questions with 183 follow-ups: joins, NULL, grouping, subqueries, common table expressions, window functions, gaps and islands, changing data safely, temp tables, stored procedures, functions, errors and transactions, triggers, queries to write yourself, scenarios, and a chapter for the last day. All examples run on a [small shop database](topics/sql-server/queries/shop.sql) | [Book](topics/sql-server/queries/sql-server-queries-interview.md) | [PDF](topics/sql-server/queries/SQL-Server-Queries-Interview-Book.pdf) |

### SQL Server: indexes and query tuning

| Book | Covers | Read | Print |
| --- | --- | --- | --- |
| Interview book | 51 questions with 127 follow-ups: how an index works, clustered indexes and keys, covering indexes, column order, conditions that can't use an index, filtered indexes, execution plans, statistics, parameter sniffing, the cost of an index, finding and tuning a slow query step by step, plans to diagnose, scenarios, and a chapter for the last day. All plans come from a [shop with a million orders](topics/sql-server/indexes/shop-large.sql) | [Book](topics/sql-server/indexes/sql-server-indexes-interview.md) | [PDF](topics/sql-server/indexes/SQL-Server-Indexes-Interview-Book.pdf) |

### SQL Server: transactions and locking

| Book | Covers | Read | Print |
| --- | --- | --- | --- |
| Interview book | 57 questions with 139 follow-ups, mostly for senior engineers and architects: isolation levels and what goes wrong without them, locks and escalation, row versions, optimistic and pessimistic locking, blocking, deadlocks, long transactions, EF Core and retries, hot rows and queues, optimized locking, consistency over several services, decisions for a whole system, cases to diagnose, scenarios, and a chapter for the last day. The examples show several sessions side by side, in a [shop with many visitors](topics/sql-server/transactions/shop-concurrency.sql) | [Book](topics/sql-server/transactions/sql-server-transactions-interview.md) | [PDF](topics/sql-server/transactions/SQL-Server-Transactions-Interview-Book.pdf) |

An interview book is built from questions collected on many websites, with answers to say aloud and the "why?" questions that come after them.

More topics follow, one at a time. [`CURRICULUM.md`](CURRICULUM.md) groups all topics by subject, marks the ones to read first with a ⭐, and shows which ones are finished.

## What is in a learning guide

- **Teaching chapters:** each starts with a real problem, and most have an experiment whose result you predict first.
- **Problems from production:** what you see, what happens, how to confirm it, the fix and its price.
- **Architecture and design:** trade-offs, ownership, and when not to use it.
- **Questions to check yourself,** with answers that give the reason.
- **The rules at the end:** a short chapter for a quick look.
- **Sources:** links to official documentation, and what wasn't tested.

## How to study

**Choose your way in:**

| You want to | Start with |
| --- | --- |
| Learn or relearn a topic | The guide, from page one |
| Practise for an interview | The interview book, then the parts where you got stuck |
| Refresh a topic you know | The rules at the end of the guide |

**To learn a topic well:**

1. Read the guide from start to finish once, and predict each result before you look.
2. Answer the check questions before you look at the answers.
3. Reread only the chapters where you got stuck.
4. For an interview, say the answers aloud, and add your own project story to each topic.

## Folders

```text
topics/<area>/<topic>/  Guide, interview book, pictures and both PDFs
build/           Build script and page styles
books.json       List of books, series title and author
skills/          Writing instructions for Claude: one skill for guides, one for interview books
.claude/skills/  Short files that lead Claude Code to these skills
.claude/agents/  Two reviewers that Claude Code can start
CURRICULUM.md    All topics by subject, with the ones to read first
CONTRIBUTING.md  How to suggest or send a change
CLAUDE.md        Project rules and status for Claude Code
build-pdf.cmd    One-click build for Windows
```

## Build the PDFs

You need [Node.js](https://nodejs.org) 22 or later, and Microsoft Edge or Google Chrome.

On Windows, double-click `build-pdf.cmd`. On any system, run:

```bash
npm install
npm run build
```

To build one book, add its file name: `npm run build -- async-await`. To check its pages as pictures, run `npm run preview -- async-await`. The build also updates the contents list inside the Markdown file.

## Print

- Use A4 paper at 100% scale ("Actual size").
- Every chapter starts on a new page, so you can print only the rules at the end, or replace one chapter in a ring binder.

## Add or change a guide

You don't own this repository, but want to help? Read [`CONTRIBUTING.md`](CONTRIBUTING.md) first. These are the steps for the owner:

1. Edit an existing file, or follow the layout of `topics/dotnet/async-await/async-await.md` for a new topic.
2. Put pictures in the `images` folder beside the file, or draw them in the Markdown with Mermaid.
3. For a new guide, add it to `books.json` and to the table above.
4. Build, check the PDF, then commit the Markdown and the PDF together.

### Write a topic with Claude

The guides all follow the same teaching pattern, which is written down in [`skills/topic-guide-writer/SKILL.md`](skills/topic-guide-writer/SKILL.md). [`CLAUDE.md`](CLAUDE.md) points Claude Code to it, so open this repository there and ask for one topic, for example:

```text
Create the RAG guide.
```

### Make an interview book with Claude

For an interview book, open this repository in Claude Code, for example in VS Code, and ask:

```text
Make me interview ready for EF Core.
```

Claude then follows [`skills/interview-ready/SKILL.md`](skills/interview-ready/SKILL.md): it collects interview questions from many websites, finds the concepts behind them, and explains them with their follow-up questions. To choose a skill yourself, type `/interview-ready` or `/topic-guide-writer`, and then the topic.

You can also read both files as style guides and write a topic yourself. Check every fact and run every example before you publish.

### Review a guide before merging

Two Claude Code agents can check a new or changed guide. They only report, and never edit files. Both skills start the ones that they need. To start them yourself, open this repository in Claude Code and ask:

```text
Review the changes on this branch with both review agents.
Give me one list of findings, and don't change anything.
```

For a pull request, name its number instead of the branch. One agent checks the [technical content](.claude/agents/technical-document-reviewer.md), the other checks [interview readiness](.claude/agents/interview-readiness-reviewer.md). Fix confirmed mistakes, decide about the recommendations, look at the final changes, then merge yourself. [`CURRICULUM.md`](CURRICULUM.md) shows which topics there are, and where shared concepts have their home.

## Accuracy

Facts were checked against official documentation, which each guide lists under Sources. Versions change, so test important details on the version you use.

The guides were drafted with help from Claude, an AI assistant. Spoken answers are suggestions, not quotes from real interviews. The questions in the interview books were collected from public websites, which each book names. If you find a mistake, please open an issue.
