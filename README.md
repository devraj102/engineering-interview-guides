# Engineering interview guides

Books for software engineers. They explain how things work, what goes wrong in production, and how to talk about decisions in an interview.

Each book is one Markdown file with a matching A4 book in PDF, ready to print.

A topic can have two books. The **learning guide** teaches it from the first problem to production. The **interview book** prepares you for the questions about it: it explains each topic briefly, with one or two examples to run, the usual questions with short answers, and a few bullets to remember. Both stand side by side in the topic's folder (for example, `topics/sql-server/queries`).

## Topics

| Topic | Interview book |
| --- | --- |
| SQL Server: queries and stored procedures | [Read](topics/sql-server/queries/sql-server-queries-interview.md), [PDF](topics/sql-server/queries/SQL-Server-Queries-Interview-Book.pdf) |
| SQL Server: indexes and query tuning | [Read](topics/sql-server/indexes/sql-server-indexes-interview.md), [PDF](topics/sql-server/indexes/SQL-Server-Indexes-Interview-Book.pdf) |
| SQL Server: transactions and locking | [Read](topics/sql-server/transactions/sql-server-transactions-interview.md), [PDF](topics/sql-server/transactions/SQL-Server-Transactions-Interview-Book.pdf) |
| ASP.NET Core: dependency injection | [Read](topics/aspnet-core/dependency-injection/dependency-injection-interview.md), [PDF](topics/aspnet-core/dependency-injection/Dependency-Injection-Interview-Book.pdf) |
[`CURRICULUM.md`](CURRICULUM.md) groups all planned topics by subject and marks the ones to read first with a ⭐.

An interview book is built from questions collected on many websites, with short explanations and brief answers.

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
topics/<area>/<topic>/  Guide, interview book, pictures, both PDFs, and a setup file if the examples need data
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

1. Edit an existing file, or follow the layout that [the skill for guides](skills/topic-guide-writer/SKILL.md) or [the skill for interview books](skills/interview-ready/SKILL.md) describes.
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

Claude then follows [`skills/interview-ready/SKILL.md`](skills/interview-ready/SKILL.md): it collects interview questions from many websites, finds the concepts behind them, and explains each one briefly with an example and the usual questions. To choose a skill yourself, type `/interview-ready` or `/topic-guide-writer`, and then the topic.

You can also read both files as style guides and write a topic yourself. Check every fact and run every example before you publish.

### Review a guide before merging

Two Claude Code agents can check a new or changed book. They only report, and never edit files. Both skills start the ones that they need. To start them yourself, open this repository in Claude Code and ask:

```text
Review the changes on this branch with both review agents.
Give me one list of findings, and don't change anything.
```

For a pull request, name its number instead of the branch. One agent checks the [technical content](.claude/agents/technical-document-reviewer.md), the other checks [interview readiness](.claude/agents/interview-readiness-reviewer.md) and is only for interview books. Fix confirmed mistakes, decide about the recommendations, look at the final changes, then merge yourself. [`CURRICULUM.md`](CURRICULUM.md) shows which topics there are, and where shared concepts have their home.

## Accuracy

Facts were checked against official documentation, which each guide lists under Sources. Versions change, so test important details on the version you use.

The guides were drafted with help from Claude, an AI assistant. Spoken answers are suggestions, not quotes from real interviews. The questions in the interview books were collected from public websites, which each book names. If you find a mistake, please open an issue.
