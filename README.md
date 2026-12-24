# Engineering interview guides

Interview guides for software engineers. They explain how things work, what goes wrong in production, and how to talk about decisions in an interview.

Each guide is one Markdown file with a matching A4 book in PDF, ready to print.

## Guides

Each guide teaches a single topic completely, from the first idea to architecture decisions, with experiments you can run. Each area has its own folder in `topics`.

### .NET

| Topic | Covers | Read | Print |
| --- | --- | --- | --- |
| Dependency injection in ASP.NET Core | Lifetimes, scopes, captive dependencies, disposal, how the container works, ten production problems, architecture, interview preparation | [Guide](topics/dotnet/dependency-injection.md) | [PDF, 84 pages](pdf/Dependency-Injection.pdf) |
| Async, await and threads | Tasks and the thread pool, several calls at once, exceptions, cancellation and timeouts, deadlocks and starvation, the state machine, shared data, eight production problems, architecture, interview preparation | [Guide](topics/dotnet/async-await.md) | [PDF, 77 pages](pdf/Async-Await.pdf) |

### AWS

| Topic | Covers | Read | Print |
| --- | --- | --- | --- |
| Amazon SQS | Queues from first principles, visibility timeout, duplicates, dead-letter queues, FIFO, a production worker in .NET, Lambda, nine production problems, architecture, interview preparation | [Guide](topics/aws/sqs.md) | [PDF, 53 pages](pdf/AWS-SQS.pdf) |
| Amazon SNS and EventBridge | Publish and subscribe from first principles, fan-out, filters and event patterns, failed deliveries, duplicates and order, archive and replay, the new event bus, eight production problems, architecture, interview preparation | [Guide](topics/aws/sns-eventbridge.md) | [PDF, 68 pages](pdf/AWS-SNS-EventBridge.pdf) |
| AWS Lambda and API Gateway | Environments and reuse, concurrency and throttling, cold starts, timeouts, HTTP and REST APIs, sync and async calls, repeated orders, permissions, releases, monitoring, cost, seven production problems, architecture, interview preparation | [Guide](topics/aws/lambda-api-gateway.md) | [PDF, 65 pages](pdf/AWS-Lambda-API-Gateway.pdf) |

More topics follow, one at a time. [`CURRICULUM.md`](CURRICULUM.md) shows what is planned.

## What is in each guide

- **Teaching chapters:** each starts with a real problem, and most have an experiment whose result you predict first.
- **Problems from production:** what you see, what happens, how to confirm it, the fix and its price.
- **Architecture and design:** trade-offs, ownership, and when not to use it.
- **Interview preparation:** what interviewers listen for, with questions and scenarios to practise. The newer guides also have spoken examples with follow-up questions, and the points of a good answer.
- **A short revision chapter:** in the newer guides, a few pages called "Brush up", for 10 to 20 minutes.
- **Sources:** links to official documentation, and what wasn't tested.

## How to study

1. Read the guide from start to finish once, and predict each result before you look.
2. Say the interview answers aloud before you compare them.
3. Reread only the chapters where you got stuck.
4. Add your own project story to each topic. Real examples matter more than definitions.
5. On the last day, read only the revision chapter near the end.

## Folders

```text
topics/<area>/   Markdown guides, such as topics/dotnet or topics/aws: edit these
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

To build one guide, add its file name: `npm run build -- sqs`. To check its pages as pictures, run `npm run preview -- sqs`. The build also updates the contents list inside the Markdown file.

## Print

- Use A4 paper at 100% scale ("Actual size").
- Every chapter starts on a new page, so you can print only the revision chapter, or replace one chapter in a ring binder.

## Add or change a guide

1. Edit an existing file, or copy the layout of `topics/dotnet/dependency-injection.md` for a new topic.
2. Put pictures in the `images` folder beside the file, or draw them in the Markdown with Mermaid.
3. For a new guide, add it to `books.json` and to the table above.
4. Build, check the PDF, then commit the Markdown and the PDF together.

### Write a topic with Claude

The guides all follow the same teaching pattern, which is written down in [`skills/topic-guide-writer/SKILL.md`](skills/topic-guide-writer/SKILL.md). [`CLAUDE.md`](CLAUDE.md) points Claude Code to it, so open this repository there and ask for one topic, for example:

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

The guides were drafted with help from Claude, an AI assistant. Interview priorities and spoken answers are suggestions, not quotes from real interviews. If you find a mistake, please open an issue.
