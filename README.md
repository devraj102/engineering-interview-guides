# Engineering interview guides

Interview guides for software engineers. They explain how things work, what goes wrong in production, and how to talk about decisions in an interview.

Each guide is one Markdown file with a matching A4 book in PDF, ready to print.

A topic can have two books. The **learning guide** teaches it from the first problem to production. The **interview book** prepares you for the questions about it. New topics get one folder in which both stand side by side, as in [`topics/dotnet/async-await`](topics/dotnet/async-await). The older guides hold both parts in one file, and move later.

## Guides

Each guide teaches a single topic completely, from the first idea to architecture decisions, with experiments you can run. Each area has its own folder in `topics`.

### .NET

| Topic | Covers | Learn | Interview | Quick recap | Print |
| --- | --- | --- | --- | --- | --- |
| Dependency injection in ASP.NET Core | Lifetimes, scopes, captive dependencies, disposal, how the container works, ten production problems, architecture, interview preparation | [Guide](topics/dotnet/dependency-injection.md) | [Questions](topics/dotnet/dependency-injection.md#14-preparing-for-the-interview) | [Brush up](topics/dotnet/dependency-injection.md#16-brush-up) | [PDF](pdf/Dependency-Injection.pdf) |
| Async and await in ASP.NET Core | What runs first, tasks and threads, blocking and starvation, several calls, errors, `DbContext`, cancellation, time limits and retries, background work, race conditions, limits, streams, how it works inside, deadlocks, testing, six production problems, design decisions | [Guide](topics/dotnet/async-await/async-await.md) | [Interview book](topics/dotnet/async-await/async-await-interview.md) | [Rules](topics/dotnet/async-await/async-await.md#21-the-rules-at-a-glance) | [Guide](topics/dotnet/async-await/Async-Await-Guide.pdf), [interview book](topics/dotnet/async-await/Async-Await-Interview-Book.pdf) |
| Object-oriented programming in C# | Small lessons: classes, structs and records, encapsulation, constructors, equality and dictionary keys, immutability, inheritance, polymorphism, interfaces and abstract classes, composition, five production problems, design decisions, interview preparation | [Guide](topics/dotnet/oop.md) | [Questions](topics/dotnet/oop.md#23-preparing-for-the-interview) | [Brush up](topics/dotnet/oop.md#25-brush-up) | [PDF](pdf/Object-Oriented-Programming.pdf) |
| Advanced C# language features | Small lessons: delegates, lambdas and closures, events and memory leaks, expression trees, generics and variance, extension methods, nullability, pattern matching, exceptions, reflection, iterators, disposal, spans, six production problems, design decisions, interview preparation | [Guide](topics/dotnet/csharp-language-features.md) | [Questions](topics/dotnet/csharp-language-features.md#26-preparing-for-the-interview) | [Brush up](topics/dotnet/csharp-language-features.md#28-brush-up) | [PDF](pdf/CSharp-Language-Features.pdf) |

### System Design

| Topic | Covers | Learn | Interview | Quick recap | Print |
| --- | --- | --- | --- | --- | --- |
| System design | One story: a shop grows from one server to ten million visitors a day. At every step: what is full, what do we change, and did it help? Capacity, latency, finding the real cause, vertical and horizontal scaling, reverse and forward proxies, load balancers, health checks, failover, CDN, replication, consistency, caching, consistent hashing, queues, sharding, SQL or NoSQL, rate limits, API gateway, regions, eight cases to diagnose, interview preparation | [Guide](topics/system-design/system-design.md) | [Questions](topics/system-design/system-design.md#38-preparing-for-the-interview) | [Brush up](topics/system-design/system-design.md#40-brush-up) | [PDF](pdf/System-Design.pdf) |

### AWS

| Topic | Covers | Learn | Interview | Quick recap | Print |
| --- | --- | --- | --- | --- | --- |
| AWS Lambda and API Gateway | Environments and reuse, concurrency and throttling, cold starts, timeouts, HTTP and REST APIs, sync and async calls, repeated orders, permissions, releases, monitoring, cost, seven production problems, architecture, interview preparation | [Guide](topics/aws/lambda-api-gateway.md) | [Questions](topics/aws/lambda-api-gateway.md#17-preparing-for-the-interview) | [Brush up](topics/aws/lambda-api-gateway.md#19-brush-up) | [PDF](pdf/AWS-Lambda-API-Gateway.pdf) |

### TypeScript

| Topic | Covers | Learn | Interview | Quick recap | Print |
| --- | --- | --- | --- | --- | --- |
| TypeScript and the JavaScript basics | Small lessons: values, equality, closures, `this`, prototypes, the event loop, promises, modules, then types: structural typing, inference, narrowing, unions, generics, utility types, strictness, data from outside, five production problems, interview preparation | [Guide](topics/typescript/typescript-fundamentals.md) | [Questions](topics/typescript/typescript-fundamentals.md#23-preparing-for-the-interview) | [Brush up](topics/typescript/typescript-fundamentals.md#25-brush-up) | [PDF](pdf/TypeScript-Fundamentals.pdf) |

### Angular

| Topic | Covers | Learn | Interview | Quick recap | Print |
| --- | --- | --- | --- | --- | --- |
| Angular fundamentals | Small lessons for Angular 22: components, templates, lists, when the page changes, lifecycle, services and injectors, routes, guards, lazy loading, HTTP, late answers, interceptors, forms, tests, older code, five production problems, design decisions, interview preparation | [Guide](topics/angular/angular-fundamentals.md) | [Questions](topics/angular/angular-fundamentals.md#21-preparing-for-the-interview) | [Brush up](topics/angular/angular-fundamentals.md#23-brush-up) | [PDF](pdf/Angular-Fundamentals.pdf) |

### Interview books

A guide teaches a topic. An interview book prepares you for the questions about it. It is built from questions collected on many websites, with answers to say aloud and the "why?" questions that come after them.

| Topic | Covers | Read | Print |
| --- | --- | --- | --- |
| Async and await in ASP.NET Core | 44 questions with 119 follow-ups: blocking and starvation, deadlocks, tasks and threads, exceptions, cancellation, race conditions, background work, code to read, scenarios, and a chapter for the last day | [Book](topics/dotnet/async-await/async-await-interview.md) | [PDF](topics/dotnet/async-await/Async-Await-Interview-Book.pdf) |

More topics follow, one at a time. [`CURRICULUM.md`](CURRICULUM.md) shows everything that is finished and planned, and what comes next.

## What is in each guide

- **Teaching chapters:** each starts with a real problem, and most have an experiment whose result you predict first.
- **Problems from production:** what you see, what happens, how to confirm it, the fix and its price.
- **Architecture and design:** trade-offs, ownership, and when not to use it.
- **Questions to check yourself,** with answers that give the reason.
- **The rules at the end:** a short chapter for a quick look. In the older guides, it's called "Brush up".
- **Interview preparation:** in a book of its own for async and await, and in a chapter near the end of the older guides.
- **Sources:** links to official documentation, and what wasn't tested.

## How to study

**Choose your way in:**

| You want to | Start with |
| --- | --- |
| Learn or relearn a topic | The guide, from page one |
| Practise for an interview | The interview book or the interview chapter, then the parts where you got stuck |
| Refresh a topic you know | The rules or the Brush up near the end |

**To learn a topic well:**

1. Read the guide from start to finish once, and predict each result before you look.
2. Answer the check questions before you look at the answers.
3. Reread only the chapters where you got stuck.
4. For an interview, say the answers aloud, and add your own project story to each topic.

## Folders

```text
topics/<area>/<topic>/  New topics: guide, interview book, pictures and both PDFs
topics/<area>/   The older guides, such as topics/aws: edit these
pdf/             Printable books of the older guides
build/           Build script and page styles
books.json       List of guides, series title and author
skills/          Writing instructions for Claude: one skill for guides, one for interview books
.claude/skills/  Short files that lead Claude Code to these skills
.claude/agents/  Two reviewers that Claude Code can start
CURRICULUM.md    Which guide teaches what, and what is planned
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

To build one guide, add its file name: `npm run build -- lambda-api-gateway`. To check its pages as pictures, run `npm run preview -- lambda-api-gateway`. The build also updates the contents list inside the Markdown file.

## Print

- Use A4 paper at 100% scale ("Actual size").
- Every chapter starts on a new page, so you can print only the revision chapter, or replace one chapter in a ring binder.

## Add or change a guide

You don't own this repository, but want to help? Read [`CONTRIBUTING.md`](CONTRIBUTING.md) first. These are the steps for the owner:

1. Edit an existing file, or copy the layout of `topics/dotnet/async-await/async-await.md` for a new topic.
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
Make me interview ready for SQL indexes.
```

Claude then follows [`skills/interview-ready/SKILL.md`](skills/interview-ready/SKILL.md): it collects interview questions from many websites, finds the concepts behind them, and explains them with their follow-up questions. To choose a skill yourself, type `/interview-ready` or `/topic-guide-writer`, and then the topic.

You can also read both files as style guides and write a topic yourself. Check every fact and run every example before you publish.

### Review a guide before merging

Two Claude Code agents can check a new or changed guide. They only report, and never edit files. Both skills start the ones that they need. For the older guides, open this repository in Claude Code and ask:

```text
Review the guide changes on this branch with both review agents.
Give me one list of findings, and don't change anything.
```

For a pull request, name its number instead of the branch. One agent checks the [technical content](.claude/agents/technical-document-reviewer.md), the other checks [interview readiness](.claude/agents/interview-readiness-reviewer.md). Fix confirmed mistakes, decide about the recommendations, look at the final changes, then merge yourself. [`CURRICULUM.md`](CURRICULUM.md) shows what belongs in which guide.

## Accuracy

Facts were checked against official documentation, which each guide lists under Sources. Versions change, so test important details on the version you use.

The guides were drafted with help from Claude, an AI assistant. Interview priorities and spoken answers are suggestions, not quotes from real interviews. The questions in the interview books were collected from public websites, which each book names. If you find a mistake, please open an issue.
