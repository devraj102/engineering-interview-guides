# Engineering interview guides

A public repository of learning guides for software engineers. Each guide is one Markdown file with a matching A4 book in PDF. A reader who is new to a topic starts on page one, and an experienced engineer uses the same guide to prepare for a senior, staff, principal or architect interview.

## Read these first

Before writing or changing any guide:

1. `skills/topic-guide-writer/SKILL.md`: the full method. Follow it for every new topic.
2. `topics/dotnet/dependency-injection.md`, chapters 5, 6 and 8: the approved standard for depth, tone and rhythm. If the skill and this guide disagree, follow the guide.
3. `topics/aws/sqs.md`, chapters 3, 5 and 6: the same method on a different kind of topic.
4. `private/handoff.md`, if it exists on this computer: background, feedback history and where the experiment code is.

## The quality we agreed on

- **Understanding, not notes.** Every section goes: a real problem, why it hurts, the smallest step that helps, the name, how it works inside, an experiment, the limits, the next problem.
- **From beginner to architect in one flow.** Don't announce levels. Each chapter prepares the next one.
- **Enough context.** For every rule, say who starts it, when, what happens step by step, what happens twice or halfway, and who cleans up.
- **One clear picture** that explains many rules, used through the whole guide. For SQS, it's the order rail in a restaurant kitchen.
- **One running example** that grows. The online shop is the default.
- **Real output only.** Experiments are run, and a script copies code and output into the guide.
- **Plain English.** Full words before short forms, short sentences, no em dashes, no filler.
- **One topic per file.** "SQS" is a topic. "AWS" is an area with its own folder.

Two styles were tried and rejected. Don't go back to them: compressed revision notes full of codes and abbreviations, and broad guides that cover a whole area and teach little. The files in `guides/` are in those older styles. Never use them as a model.

## Rules that always hold

- Never publish, quote or link anything from `private/`. Git ignores it, and that must stay so.
- Don't commit unless asked. Before every push, say what will become public and wait for a yes.
- Never overwrite edits that someone else made. Check `git status` before you change a guide.
- Never print a result, number or model answer that you didn't get from a real run or a named source.
- Never use a real AWS account, a paid service or real credentials without a clear yes, including the expected cost.
- Ask before you install software on the computer. Packages inside an experiment folder are fine.
- Leave the old guides in `guides/` in place until their topics are replaced and the owner agrees.

## Working on a normal computer

The skill was first written for a locked-down workspace, so parts of its section 3 are workarounds. Check what is installed, then prefer the real thing:

| Area | First choice |
| --- | --- |
| .NET | The .NET SDK with real NuGet packages |
| SQL Server | A local SQL Server, LocalDB or a container |
| AWS | The real AWS SDK against a local simulator, such as moto. No real account. |
| Angular | The real Angular CLI, a build and tests |
| Generative AI, RAG | A small local model, for example through Ollama |

If a tool is missing, offer to install it or name a fallback. State in Sources how it was really run.

Keep experiment code in `private/experiments/<topic>/`, with the output in a `results` folder.

## Steps for a new topic

1. Say in one sentence how you read the topic, then start.
2. Research: official documentation first, and note what each page supports.
3. Build and run the experiments. Save the output. Look for surprises.
4. Write to `topics/<area>/<topic>.md`, with pictures in `topics/<area>/images/`.
5. Add the guide to `books.json` and to the README table for its area.
6. Build: `npm install` once, then `npm run build -- <topic>`. The topic is the file name without `.md`.
7. Look at the pages: `npm run preview -- <topic>`, then open **every** picture in `build/preview/<topic>`. Use `npm run preview -- <topic> 12-15` for large pictures. Fix nearly empty pages, wrapped code, small diagrams and labels cut off from their code.
8. Review three times: as a learner, as an interviewer and as a sceptic (section 9 of the skill).
9. Run `npm run build` for all guides. The page counts of the others must not change.
10. Update the status below, then report briefly: what it teaches, surprises, what wasn't tested, mistakes found in earlier guides, and one suggestion for the next topic.

## Lessons from the first two guides

- Write after the experiments. The best teaching moments were results that nobody expected.
- Read the simulator's source for the behaviour you teach. moto doesn't show duplicate deliveries, fair queues or moving messages back.
- In version 4 of the AWS SDK for .NET, an empty list comes back as `null`.
- In Mermaid, write `#35;1` to show `#1`, and use `Note over X` instead of a message from X to itself.
- Code lines longer than 84 characters wrap in print. Split code blocks taller than half a page.
- An empty cell turns a table into a worksheet with tall rows. Fill every cell, or use a code block.
- .NET projects inside this repository need `<EnableSourceLink>false</EnableSourceLink>` and `<EnableSourceControlManagerQueries>false</EnableSourceControlManagerQueries>`, because the repository uses SHA-256 commit IDs.
- moto doesn't retry deliveries, check permissions or support the new EventBridge bus. For event patterns, use AWS's own library, Event Ruler, on Java.
- Check AWS news before you write. EventBridge changed completely in September 2026.
- Every `##` starts a new page. If a chapter runs a few lines over, shorten the text. Don't change the styles.

## Status

Page counts from December 2026:

| Guide | Pages | Style |
| --- | --- | --- |
| `topics/dotnet/dependency-injection.md` | 64 | Approved |
| `topics/aws/sqs.md` | 53 | Same method |
| `topics/aws/sns-eventbridge.md` | 54 | Same method |
| `guides/aws.md` | 46 | Older, broad |
| `guides/sql-server.md` | 35 | Older, compressed |
| `guides/csharp-aspnet-core.md` | 33 | Older, compressed |
| `guides/angular.md` | 33 | Older, compressed |
| `guides/ef-core.md` | 28 | Older, compressed |

Suggested next topics, one at a time and in learning order for each area:

- **AWS:** Lambda, IAM, VPC, DynamoDB
- **.NET:** middleware, async and await, authentication, EF Core tracking and performance
- **SQL:** indexes, execution plans, locking
- **Angular:** change detection and signals, RxJS
- **Architecture:** caching, outbox and saga, designing for failure
- **AI:** language models, embeddings, RAG, agents
