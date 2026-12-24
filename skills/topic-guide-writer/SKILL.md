---
name: "topic-guide-writer"
description: "Writes an in-depth learning guide (Markdown plus printable PDF) for the engineering-interview-guides repo. Use whenever the user asks to write, create or rewrite a topic, guide or notes on any technology, such as SQS, middleware, async or RAG."
---

# Topic guide writer

Write one complete learning guide about one topic. A reader who has never met the topic can start on page one, and an experienced engineer can use the same document to prepare for a senior, staff, principal or architect interview. The goal is understanding, not notes to memorise.

**The standard to match** is `topics/dotnet/dependency-injection.md` in the repository. Read chapters 5, 6 and 8 of it before writing anything. They show the depth, the tone and the rhythm better than any rule here. If this file and that guide seem to disagree, follow the guide.

The owner rejected two earlier styles, and it helps to know why:

- **Compressed revision notes** with codes, short forms and a cheat sheet first. They only help someone who already knows the subject.
- **Broad guides that cover a whole area**, such as all of AWS in one book. They touch everything and teach little. One topic per file is what works.

## 1. Settle the scope

- One topic, one file. "SQS" is a topic. "AWS" or "generative AI" is an area.
- If the user names an area, suggest a short list of topics in learning order, say which one comes first and why, and write that one. Don't write a survey.
- If the topic is clear, start without questions. State your reading of it in one sentence.
- Leave neighbouring topics to their own files. Explain just enough of them to be understood here, and link to the other guide if it exists.

## 2. Find the repository

1. The user's computer: `D:\engineering-interview-guides`, if a computer is linked. Take the current files from there, because it may be newer than GitHub.
2. Otherwise clone `https://github.com/devraj102/engineering-interview-guides`. It uses SHA-256 object format, so an ordinary clone is fine but don't re-initialise it.
3. If neither has the dependency injection guide or the build script, tell the user what is missing and go on with the instructions here.

Check which guides already exist. Reuse a running example or an established term where it fits, and don't contradict an earlier guide without saying so.

## 3. Research, then run, then write

The order matters. Prose written before the experiments tends to describe what should happen, and reality is often different in exactly the places worth teaching.

**Research.** Use the official documentation first, then the source code when internals matter. Check the current version, limits, defaults and prices, because many articles repeat old ones. Note what each page supports. Look for behaviour that changed recently.

**Run.** Build small programs for every experiment and every example whose result you print. Save the real output, and insert code and output into the document with a script, so nothing is retyped. Watch for surprises. In the dependency injection guide, the best teaching moments came from results nobody expected.

Ways to run things in a sandbox with limited network:

| Area | How to get real results |
| --- | --- |
| .NET | The .NET SDK. NuGet is often blocked, so use the shared framework and small stand-in classes, and say so. |
| SQL | A local engine such as SQLite, PostgreSQL or DuckDB. Say which claims are SQL Server only and weren't run. |
| AWS | The real AWS SDK for .NET against a local simulator, plus CDK and cfn-lint. Never claim it ran in a real account. See the recipe below. |
| JavaScript, Angular | Node, a real build and its tests. |
| Generative AI, RAG | Real chunking, embeddings, search and scoring on a small set of documents, with a small local model if one is available. If no model can be called, show the pipeline with a clearly labelled stand-in. Never write a model's answer yourself and present it as output. |
| Architecture topics | A small simulation of the mechanism: a queue that delivers twice, a cache that expires, a retry storm. |

**Recipe for AWS with .NET when NuGet is blocked.** This worked for the SQS guide:

1. Clone `aws/aws-sdk-net` from GitHub with a sparse checkout of `sdk/src/Core`, `sdk/src/Services/<Service>` and `extensions/src/AWSSDK.Extensions.Numerics`.
2. The core also needs `System.IO.Hashing`. Take its source from `dotnet/runtime`, in the same major version that the SDK project file names.
3. Write one small project file for each part, with `net10.0`, the constants `NETSTANDARD` and `AWS_ASYNC_ENUMERABLES_API`, the `_bcl` folders left out, and analyzers turned off.
4. Install `moto[server]` with pip, start `moto_server` on a local port, and point `ServiceURL` at it with made-up credentials. Exclude 127.0.0.1 from the proxy.
5. Lambda event classes can be compiled from `aws/aws-lambda-dotnet` in the same way.

Read the simulator's source for the behaviour you are about to teach, and list in Sources what it can't show.

Never invent a benchmark or say something was run when it wasn't. For measurements, give the machine, the version and the method, and repeat them. If a number looks odd, find out why before using it.

## 4. The teaching pattern

This is the heart of the style, and it repeats at every scale: the whole guide, each chapter, often a single section.

1. **A concrete problem.** Something real goes wrong, or can't be done, in the running example.
2. **The consequences.** Why it hurts, in terms of users, data, money or the next change.
3. **The smallest step that helps.** Shown in code or a picture, before it has a name.
4. **The name.** Now give the concept its proper term, in bold, with a plain definition.
5. **The mechanism.** Who does what, when, and what happens next.
6. **Proof.** An experiment the reader predicts first.
7. **The limits.** When it fails, what it costs, when not to use it.
8. **The next problem,** which this solution creates. It leads to the next section.

### Give enough context

A correct definition isn't an explanation. "Transient services are created every time they are requested" is true, and it still misleads people, because they think *requested* means *used*. Before you state a rule, answer the questions a careful reader would ask:

- Who starts this, and at which moment?
- What exactly happens, step by step?
- Is something new created, or is something reused?
- What if two of them do it at the same time? What if it happens twice? What if it fails halfway?
- Who holds on to it, and who cleans up?
- How can I see this for myself?

### Build one clear mental model

Find one simple picture that explains many rules, and use it through the whole guide. For scopes, it was a notebook with two pages: "already created here" and "to clean up". Test it before you rely on it. If it suggests something false, change it.

### Separate words that sound alike

Most confusion comes from one word used for several moments. Name each moment in a small table early on, then use the words consistently. For a queue: sent, received, hidden, deleted. For RAG: indexed, retrieved, ranked, generated.

### Use one running example

Choose one small, realistic application and let it grow through the whole guide. Each example builds on the last. Prefer the online shop used in the other guides when it fits, and choose something more natural when it doesn't, such as a help desk that answers from company documents for RAG.

### Move forward without announcing levels

The text goes from beginner to architect, but it doesn't say "beginner section". The reader just finds that each chapter is ready for them because of the one before. Level and priority codes appear only in the interview chapter.

## 5. Structure

Use this order as a starting point, and change it when the topic teaches better another way.

1. Why this exists: the problem, before the solution
2. The first small solution, by hand
3. The real tool or concept, and what happens when you use it
4. Words that sound alike
5. The core behaviour, seen through experiments (often two or three chapters)
6. The main thing that goes wrong, in depth
7. How it works inside
8. Everyday use: the features you meet in real projects, each with purpose, basic use and limits
9. Resources, cost, security or operations, whichever matters for this topic
10. Problems from production: usually six to ten
11. Architecture and design: borders, trade-offs, when not to use it, how a team keeps it healthy
12. Preparing for the interview
13. Answers to the check questions
14. Quick revision
15. Sources

At the top: `# Title`, an italic subtitle, `Last updated: <date>`, a short introduction, the note about how sure each statement is, and `<!-- toc --><!-- /toc -->`.

**How sure is a statement?** Mark it where it matters: **Documented** (you can build on it), **Implementation detail** (true today, may change), **Recommendation** (judgment, and good engineers may disagree).

### Experiments

Include as many as the topic needs, often eight to twelve, each inside the chapter where it teaches something. Keep each one small. Use these labels, because the PDF builder styles them:

```markdown
### Experiment 4: two consumers, two scopes

**Objective.** One sentence.

(code)

**Predict.** A specific question that has a tempting wrong answer.

**Observe.**

(real output in a ```text block)

**Explain.** Walk through the output line by line, using the mental model.

**Apply.** What this changes in real work.

**Check yourself 4.** A question that needs the idea, not the memory. The answer goes in the answers chapter.
```

Make the output easy to follow. Short numbers such as `OrderDb #2` are easier to compare than GUIDs.

### Production problems

Write each as someone would meet it: **What you see** (the symptom), **The code** or setup, **What happens**, **How to confirm it**, **The fix**, **The trade-off**. End the chapter with a table from symptom to likely cause. Refer to experiments instead of repeating them.

### The interview chapter

- One table of topics with chapter, depth (L1 look it up, L2 explain and use, L3 know the inside and find errors) and priority (P1 critical, P2 important, P3 bonus). Explain the codes. Say what to study with only one evening.
- For four or five key topics: what the interviewer is testing, and what a basic, a senior and a staff or principal answer shows.
- About ten questions without answers, and three or four longer scenarios that test reasoning. The user practises these in mock interviews, so don't write model answers.
- A short list, "You are ready when you can", with things to do and not things to know.

### Quick revision

The few ideas that explain the rest, the main comparison on one page, and a table "If you want to / Use". Full words, no unexplained short forms. It comes at the end because it only makes sense after the teaching.

### Sources

Links to the pages you used, then three honest paragraphs: how the experiments were run, what wasn't run, and what is opinion. State that the guide was written with the help of Claude, an AI assistant.

## 6. Style

- Write clear, natural English for readers whose first language may not be English. Short sentences, common words, active voice.
- Explain a term where it first appears. Write the full name first, then the short form in brackets.
- Prose explains. Lists are for steps and for things to scan. If a section is mostly bullets, it probably isn't teaching.
- Say what a comparison is for before showing the table.
- Avoid dogma. Show when the usual rule is wrong. "A singleton that holds a transient service isn't always a bug" taught more than the rule.
- No em dashes, no filler, no praise of the topic, no repeated summaries.
- Length follows the topic. A large one may take 50 to 70 printed pages, a small one 20 to 35. Don't cut the context a reader needs, and don't pad.
- Never copy text from other guides or books. Learn from their structure and credit them.

## 7. Diagrams

Use one wherever order, time, ownership or borders matter. Give every diagram an italic caption on the next line that says what to notice.

- **Mermaid** for sequences and flows, written directly in the Markdown. GitHub and the builder both draw it.
  - `#` starts a special code, so write `#35;1` to show `#1`.
  - Prefer `Note over X: ...` to a message from X to itself, because the text stays readable.
  - Keep flowcharts top-down with few boxes and short text, or they become too small in print.
- **SVG** in an `images` folder beside the guide for timelines and layouts Mermaid can't draw well. White background, Inter font, dark blue `#1f4e79` for the important part, red `#b3261e` for danger, grey for the rest.

## 8. Files and build

```text
topics/<area>/<topic>.md        for example topics/aws/sqs.md, topics/ai/rag.md
topics/<area>/images/           SVG pictures for that area
pdf/<Name>.pdf                  one flat folder, for example pdf/AWS-SQS.pdf
```

Add the guide to `books.json`:

```json
{ "file": "topics/aws/sqs.md", "pdf": "pdf/AWS-SQS.pdf", "contents": ["Experiment", "Problem"], "compact": true }
```

`contents` keeps the contents list to chapters plus headings that start with those words. `compact` tightens the code blocks. File names must be unique across areas, because the build selects a guide by its file name.

Add a row to the README under the heading for its area, and create that heading if it's new. When an area has several topics, list them in learning order.

Build with `npm install` once, then `npm run build -- <topic>`. Then **look at every page** as an image and fix:

- pages with only a few lines, by tightening the text before them (every `##` starts a new page)
- code lines that wrap: aim for 84 characters or fewer, comments included
- code blocks taller than about half a page, which push everything else away: split them where the explanation has a natural pause
- a label or sentence separated from its code or output
- diagrams that are too small, or with text over the lines
- a contents list longer than one page

Make sure the other guides still build with the same page counts.

## 9. Review before delivering

Filling every heading doesn't make a guide complete. Read it twice.

**As a learner who is new to this:** Is every term explained before it's used? Can I predict what the next code will do? Does each section make me want the next one? Could I explain the main idea to a colleague?

**As an experienced interviewer:** Would this reader survive my third follow-up question? Can they diagnose a problem from its symptom? Can they defend a decision and say what it costs? Is anything stated as fact that is only habit?

**As a sceptic:** Take every number, version, default and "always". Is there a source or a run behind it? Do the check questions and their answers match? Does the text still describe the output that is printed? Is every label that the introduction defines really used in the text?

## 10. Deliver

- Write the files into the user's folder if the computer is linked. Check first that the files there haven't changed since you read them, and never overwrite the user's own edits. Send the PDF in the chat as well.
- Leave `private/` alone. It holds personal notes and must never be published.
- The user pushes to GitHub. Give the `git add .`, `git commit`, `git push` commands with a fitting message, and mention that this will publish the guide.
- Keep the final message short: what the guide teaches and how, the surprises from the experiments, what couldn't be tested, any mistake found in an earlier guide, and one suggestion for the next topic.