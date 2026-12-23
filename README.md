# Engineering interview guides

Compact guides for senior, staff and principal engineering interviews, written for experienced .NET and Angular developers. They explain how things work inside, what they cost in production, and how to talk about decisions.

Each guide is one Markdown file with a matching A4 book in PDF, ready to print.

## Guides

| Guide | Covers | Read | Cheat sheet | Print |
| --- | --- | --- | --- | --- |
| C# and ASP.NET Core | Memory, async, dependency injection, APIs, security, diagnostics | [Guide](guides/csharp-aspnet-core.md) | [One page](guides/csharp-aspnet-core.md#cheat-sheet) | [PDF, 33 pages](pdf/CSharp-ASPNET-Core.pdf) |
| EF Core | Change tracking, loading, performance, concurrency, migrations | [Guide](guides/ef-core.md) | [One page](guides/ef-core.md#cheat-sheet) | [PDF, 28 pages](pdf/EF-Core.pdf) |
| SQL Server | Queries, indexes, execution plans, parameter sniffing, deadlocks | [Guide](guides/sql-server.md) | [One page](guides/sql-server.md#cheat-sheet) | [PDF, 35 pages](pdf/SQL-Server.pdf) |
| Angular | Signals, change detection, RxJS, architecture, performance, upgrades | [Guide](guides/angular.md) | [One page](guides/angular.md#cheat-sheet) | [PDF, 33 pages](pdf/Angular.pdf) |

Planned: AWS and system design.

## What is in each guide

- **Cheat sheet:** one page for the last day.
- **Topic map:** every topic marked by depth (L1 to L3) and interview priority (P1 to P3).
- **Concepts:** internals, production problems, trade-offs and common mistakes.
- **What interviewers listen for:** an average answer next to a strong one, and how the answer grows from senior to principal.
- **Self-test:** questions with follow-ups and hidden answers, plus mock scenarios.
- **Sources:** links to official documentation, and what still needs checking.

## How to study

1. Read the topic map, then the P1 sections.
2. Answer the self-test out loud before you open an answer.
3. Reread only the sections where you got stuck.
4. Add your own project story to each topic. Real examples matter more than definitions.
5. On the last day, use only the cheat sheet.

## Folders

```text
guides/          Markdown guides: edit these
guides/images/   Diagrams (SVG)
pdf/             Printable books, built from the guides
build/           Build script and page styles
books.json       List of guides, series title and author
build-pdf.cmd    One-click build for Windows
```

## Build the PDFs

You need [Node.js](https://nodejs.org) 22 or later, and Microsoft Edge or Google Chrome.

On Windows, double-click `build-pdf.cmd`. On any system, run:

```bash
npm install
npm run build
```

To build one guide, add its file name: `npm run build -- ef-core`. The build also updates the contents list inside the Markdown file.

## Print

- Use A4 paper at 100% scale ("Actual size").
- Every section starts on a new page, so you can replace one section in a ring binder without reprinting the rest.
- The cheat sheet is always page 2.

## Add or change a guide

1. Edit a file in `guides`, or copy the layout of an existing one.
2. Put pictures in `guides/images`, as SVG where possible.
3. For a new guide, add it to `books.json` and to the table above.
4. Build, check the PDF, then commit the Markdown and the PDF together.

## Accuracy

Facts were checked against official documentation, which each guide lists under Sources. Versions change, so test important details on the version you use.

The guides were drafted with help from Claude, an AI assistant. Interview priorities and "Say this" lines are suggestions, not quotes from real interviews. If you find a mistake, please open an issue.
