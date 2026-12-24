# Engineering interview guides

Interview guides for .NET and Angular developers. They explain how things work, what goes wrong in production, and how to talk about decisions in an interview.

Each guide is one Markdown file with a matching A4 book in PDF, ready to print.

## Guides

| Guide | Covers | Read | Cheat sheet | Print |
| --- | --- | --- | --- | --- |
| C# and ASP.NET Core | Memory, async, dependency injection, APIs, security, diagnostics | [Guide](guides/csharp-aspnet-core.md) | [One page](guides/csharp-aspnet-core.md#cheat-sheet) | [PDF, 33 pages](pdf/CSharp-ASPNET-Core.pdf) |
| EF Core | Change tracking, loading, performance, concurrency, migrations | [Guide](guides/ef-core.md) | [One page](guides/ef-core.md#cheat-sheet) | [PDF, 28 pages](pdf/EF-Core.pdf) |
| SQL Server | Queries, indexes, execution plans, parameter sniffing, deadlocks | [Guide](guides/sql-server.md) | [One page](guides/sql-server.md#cheat-sheet) | [PDF, 35 pages](pdf/SQL-Server.pdf) |
| Angular | Signals, change detection, RxJS, architecture, performance, upgrades | [Guide](guides/angular.md) | [One page](guides/angular.md#cheat-sheet) | [PDF, 33 pages](pdf/Angular.pdf) |
| AWS | One online shop from its first server to a full system: servers, networks, access, storage, databases, Lambda, queues, releases, recovery and cost | [Guide](guides/aws.md) | [One page](guides/aws.md#cheat-sheet) | [PDF, 46 pages](pdf/AWS.pdf) |

The AWS guide starts from the basics and needs no earlier AWS knowledge. The other four are shorter revision guides for people who already use the technology.

## One topic in depth

These teach a single topic completely, from the first idea to architecture decisions, with experiments you can run. Each area has its own folder in `topics`.

### .NET

| Topic | Covers | Read | Print |
| --- | --- | --- | --- |
| Dependency injection in ASP.NET Core | Lifetimes, scopes, captive dependencies, disposal, how the container works, ten production problems, architecture, interview preparation | [Guide](topics/dotnet/dependency-injection.md) | [PDF, 64 pages](pdf/Dependency-Injection.pdf) |

### AWS

| Topic | Covers | Read | Print |
| --- | --- | --- | --- |
| Amazon SQS | Queues from first principles, visibility timeout, duplicates, dead-letter queues, FIFO, a production worker in .NET, Lambda, nine production problems, architecture, interview preparation | [Guide](topics/aws/sqs.md) | [PDF, 53 pages](pdf/AWS-SQS.pdf) |
| Amazon SNS and EventBridge | Publish and subscribe from first principles, fan-out, filters and event patterns, failed deliveries, duplicates and order, archive and replay, the new event bus, eight production problems, architecture, interview preparation | [Guide](topics/aws/sns-eventbridge.md) | [PDF, 68 pages](pdf/AWS-SNS-EventBridge.pdf) |

Planned: system design.

## What is in each guide

- **Cheat sheet:** one page for the last day.
- **Topic map** (all except AWS): every topic marked by depth (L1 to L3) and interview priority (P1 to P3).
- **Concepts:** internals, production problems, trade-offs and common mistakes.
- **What interviewers listen for:** an average answer next to a strong one, and how the answer grows from senior to principal.
- **Self-test:** questions with follow-ups and hidden answers, plus mock scenarios.
- **Sources:** links to official documentation, and what still needs checking.

## How to study

1. Read AWS from start to finish. In the other guides, read the topic map, then the P1 sections.
2. Answer the self-test out loud before you open an answer.
3. Reread only the sections where you got stuck.
4. Add your own project story to each topic. Real examples matter more than definitions.
5. On the last day, use only the cheat sheet.

## Folders

```text
guides/          Markdown guides: edit these
guides/images/   Diagrams (SVG)
topics/<area>/   One topic in depth, such as topics/dotnet or topics/aws
pdf/             Printable books, built from the guides
build/           Build script and page styles
books.json       List of guides, series title and author
skills/          Writing instructions for Claude
.claude/agents/  Two reviewers that Claude Code can start
CURRICULUM.md    Which guide teaches what, and what is planned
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

To build one guide, add its file name: `npm run build -- ef-core`. To check its pages as pictures, run `npm run preview -- ef-core`. The build also updates the contents list inside the Markdown file.

## Print

- Use A4 paper at 100% scale ("Actual size").
- Every section starts on a new page, so you can replace one section in a ring binder without reprinting the rest.
- The cheat sheet is page 2, or near the back in the AWS guide.

## Add or change a guide

1. Edit an existing file, or copy the layout of `topics/dotnet/dependency-injection.md` for a new topic.
2. Put pictures in the `images` folder beside the file, or draw them in the Markdown with Mermaid.
3. For a new guide, add it to `books.json` and to the table above.
4. Build, check the PDF, then commit the Markdown and the PDF together.

### Write a topic with Claude

The in-depth topics all follow the same teaching pattern, which is written down in [`skills/topic-guide-writer/SKILL.md`](skills/topic-guide-writer/SKILL.md). [`CLAUDE.md`](CLAUDE.md) points Claude Code to it, so open this repository there and ask for one topic, for example:

```text
Create the RAG guide.
```

You can also read the file as a style guide and write a topic yourself. Check every fact and run every example before you publish.

### Review a guide before merging

Two Claude Code agents check a new or changed guide. They only report, and never edit files. Nothing starts them automatically, so open this repository in Claude Code and ask:

```text
Review the guide changes on this branch with both review agents.
Give me one list of findings, and don't change anything.
```

For a pull request, name its number instead of the branch. One agent checks the [technical content](.claude/agents/technical-document-reviewer.md), the other checks [interview readiness](.claude/agents/interview-readiness-reviewer.md). Fix confirmed mistakes, decide about the recommendations, look at the final changes, then merge yourself. [`CURRICULUM.md`](CURRICULUM.md) shows what belongs in which guide.

## Accuracy

Facts were checked against official documentation, which each guide lists under Sources. Versions change, so test important details on the version you use.

The guides were drafted with help from Claude, an AI assistant. Interview priorities and "Say this" lines are suggestions, not quotes from real interviews. If you find a mistake, please open an issue.
