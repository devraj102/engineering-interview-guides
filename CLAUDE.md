# Engineering interview guides

A public repository of learning guides and interview books for software engineers. Each one is a Markdown file with a matching A4 book in PDF. The learning guide teaches a topic to somebody who needs it at work. The interview book prepares for interviews: it is built from collected questions, makes the topics behind them clear, fundamentals first, and stops there. When something needs more depth, it belongs in the learning guide.

## Two kinds of documents

| The owner asks | Skill | Result |
| --- | --- | --- |
| "Create a document, notes or a guide on X", or wants to learn X | `skills/topic-guide-writer/SKILL.md` | A learning guide |
| "Make me interview ready for X", or wants an interview PDF | `skills/interview-ready/SKILL.md` | An interview book |

Both skills stay separate. For an interview book, `skills/interview-ready/SKILL.md` describes the whole workflow and names the approved model. All interview books use the language of that model, and the shape of a chapter depends on its topic. The rules under "Rules that always hold" count for both. Every book passes all the reviews of its skill before it is delivered, even if nobody asks for them.

Both books of a topic stand side by side in one folder, `topics/<area>/<topic>/`, with their pictures and PDFs. They share the terms, the tested examples and the everyday picture, if there is one, and each is complete without the other. Never plan, target or mention a number of pages. The short files in `.claude/skills/` only lead Claude Code to the skills.

The rest of this file is about learning guides.

## Read these first

Before writing or changing any guide:

1. `skills/topic-guide-writer/SKILL.md`: the full method. Follow it for every new topic. Read this file even if a skill with the same name is installed: the installed copy may be older, and the one in this repository counts.
2. The approved model, if the skill names one. It decides teaching style only, not technical facts: check every claim yourself. If the skill and the model disagree, follow the skill. While there is no model, write one chapter first and ask the owner to approve it.
3. `private/handoff.md`, if it exists on this computer: background, feedback history and where the experiment code is.

## The quality we agreed on

- **Understanding, not notes.** Every section goes: a real problem, why it hurts, the smallest step that helps, the name, how it works inside, an experiment, the limits, the next problem.
- **From beginner to architect in one flow.** Don't announce levels. Each chapter prepares the next one.
- **Enough context.** For every rule, say who starts it, when, what happens step by step, what happens twice or halfway, and who cleans up.
- **The real terms come first.** An everyday picture is only for a mechanism that is hard to see otherwise, one for the whole guide, and never in a definition or a rule.
- **Bullets to remember.** Each teaching chapter ends with its major points as a few short bullets.
- **One running example** that grows. The online shop is the default.
- **Real output only.** Experiments are run, and a script copies code and output into the guide.
- **Plain English.** Full words before short forms, short sentences, no em dashes, no filler.
- **One purpose for each book.** A learning guide has no interview chapter. It keeps the short check questions with their answers, and ends with the rules at a glance.
- **One topic per file.** "SQS" is a topic. "AWS" is an area with its own folder.
- **Complete on its own, inside clear borders.** Every guide can be understood without another one. It goes deep only where its subject is the home of a concept, as `CURRICULUM.md` shows, and doesn't repeat what another guide teaches in full.

Two styles were tried and rejected. Don't go back to them: compressed revision notes full of codes and abbreviations, and broad guides that cover a whole area and teach little. The guides in those styles were deleted in December 2026, and Git still has them. All other older guides followed on 25 December 2026, because the owner starts again with the new method. Never use them as a model.

## Feedback makes the next book better

The owner reads each book and says what is unclear. Every such remark is about more than one passage:

1. Explain it to the owner in the conversation first, until it is clear.
2. Rewrite the passage, and also the places that lead to it or sum it up.
3. Find out why it was unclear, and look for the same weakness in the rest of the book.
4. Find the principle behind the remark, and check that it also holds for a completely different topic. Then improve the skill that it concerns, or both, and the reviews if they should have found it. Make an existing rule clearer before you add one, and remove what it replaces. The skills are for any topic and any reader, so they contain no story about a remark, no names and no numbers from a single book.

## Rules that always hold

- Never publish, quote or link anything from `private/`. Git ignores it, and that must stay so.
- Don't commit unless asked. Before every push, say what will become public and wait for a yes.
- Never overwrite edits that someone else made. Check `git status` before you change a guide.
- Never print a result, number or model answer that you didn't get from a real run or a named source.
- Never use a real AWS account, a paid service or real credentials without a clear yes, including the expected cost.
- Never refer to a guide that doesn't exist yet.
- Ask before you install software on the computer. Packages inside an experiment folder are fine.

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

Follow `topic-guide-writer` from section 1 to section 11, in that order. It's the only place where the workflow is described, so change it there and not here.

The order that matters most: experiments, Markdown, coverage, technical review, learner's review, natural language, grammar and meaning, and only then the PDF.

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

Four new interview books are finished: SQL Server queries and stored procedures, in `topics/sql-server/queries/`, SQL Server indexes and query tuning, in `topics/sql-server/indexes/`, SQL Server transactions and locking, in `topics/sql-server/transactions/`, and dependency injection, in `topics/aspnet-core/dependency-injection/`. All earlier books were deleted, so that new ones can be built cleanly with the updated writing guidelines in `skills/interview-ready/SKILL.md` and `skills/topic-guide-writer/SKILL.md`. Git history still holds the earlier versions.

`CURRICULUM.md` lists all books in groups by subject, for interview books and learning guides alike. When the owner names no topic, the next one is the first book with a ⭐ that isn't finished, from top to bottom. When all of those are finished, go on group by group. When a book is finished, set its status there, link it, and add it to the README with its PDF.

More detailed points for many topics are in `private/backups/engineering-interview-preparation-roadmap.md`, if it exists on this computer. It is the owner's older plan: use its points as a checklist, but `CURRICULUM.md` decides which guides exist and in which order.
