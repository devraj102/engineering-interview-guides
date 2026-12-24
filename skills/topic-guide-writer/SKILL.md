---
name: "topic-guide-writer"
description: "Writes an in-depth learning guide (Markdown plus printable PDF) for the engineering-interview-guides repo. Use whenever the user asks to write, create or rewrite a topic, guide or notes on any technology, such as SQS, middleware, async or RAG."
---

# Topic guide writer

Write one complete learning guide about one topic. A reader who has never met the topic can start on page one, and an experienced engineer can use the same document to prepare for a senior, staff, principal or architect interview. The goal is understanding, not notes to memorise.

**The standard to match** is `topics/dotnet/dependency-injection.md` in the repository. Read chapters 5, 6 and 8 of it before writing anything. They show the depth, the tone, the rhythm of an explanation and the structure better than any rule here. If this file and that guide disagree on one of those, follow the guide. There are three exceptions, because the guide is older than these rules: the chapter checkpoints, the label **Experimentally observed**, and sources beside the claim. For those, follow this file.

**It is a model for teaching, not a source of facts.** The same is true of every other guide in the repository. Check each technical claim yourself against an authoritative source, and against the code or a run where that matters (section 3). If an earlier guide is wrong or outdated, write the correct version in the new guide, leave the old one alone, and report the difference when you deliver.

The owner rejected two earlier styles, and it helps to know why:

- **Compressed revision notes** with codes, short forms and a cheat sheet first. They only help someone who already knows the subject.
- **Broad guides that cover a whole area**, such as all of AWS in one book. They touch everything and teach little. One topic per file is what works.

## 1. Settle the scope

- One topic, one file. "SQS" is a topic. "AWS" or "generative AI" is an area.
- If the user names an area, suggest a short list of topics in learning order, say which one comes first and why, and write that one. Don't write a survey.
- If the topic is clear, start without questions. State your reading of it in one sentence.
- Leave neighbouring topics to their own files. Explain just enough of them to be understood here, and link to the other guide if it exists.

### Curriculum boundaries

Each guide is a book of its own inside a larger library, and each belongs to one subject, such as System Design, AWS, .NET or SQL. If the repository has a `CURRICULUM.md`, read it first. It shows the borders of the subjects, the home of shared concepts and the planned guides. If it's missing, or your topic isn't in it, decide with the rules below and go on.

**Decide the subject, then the question it asks.** Explaining a concept and implementing it are different jobs. The transactional outbox shows the difference:

| Subject | What its guide covers |
| --- | --- |
| System Design | The dual-write problem, outbox and inbox, delivery guarantees, failure scenarios, trade-offs, the decision |
| AWS | Using an outbox when publishing to SNS, EventBridge and other services |
| .NET | Building one with EF Core, PostgreSQL, a background worker, transactions and concurrency handling |
| SQL | Transactions, locking, isolation, indexing and how the rows are stored |

**Every concept has one home.** That's where it gets its full treatment: the outbox and idempotency in System Design, event filtering in AWS, dependency injection in .NET, isolation in SQL. This says where the depth goes. It never forbids explaining the concept elsewhere.

**Sort everything you want to include into three groups:**

1. **Required:** without it, the reader can't follow this topic. Teach it here, whoever owns it.
2. **Useful:** it helps, but the topic works without it. A sentence or a short paragraph is enough.
3. **Deep treatment that belongs elsewhere:** leave it out, and refer to the other guide.

Be complete inside your scope, and not across all of engineering.

**When a concept has its home in another subject,** explain the problem and the main idea in your own running example, then cover fully what is special about it in this subject. Don't repeat the other guide's whole treatment. The SNS and EventBridge guide does it like this: chapter 11 shows why saving and announcing can come apart, gives the outbox a diagram and one paragraph, and goes on with publishing.

**Every guide must be understandable on its own.** This rule wins over avoiding repetition. A link offers more depth, and is never needed to follow the text. If a reader really must know something first, say so in the introduction.

**Link only to guides that exist.** Check the file. If the home of a concept isn't written yet, explain what is needed here, promise nothing to the reader, and leave a comment that doesn't appear in print. Put it on a line of its own, with empty lines around it:

```markdown
<!-- pending cross-reference: transactional outbox, System Design -->
```

When you write a guide, search for such comments about its concepts. List the places in your report, so that the owner can decide to add the links.

## 2. Find the repository

1. The user's computer: `D:\engineering-interview-guides`, if a computer is linked. Take the current files from there, because it may be newer than GitHub.
2. Otherwise clone `https://github.com/devraj102/engineering-interview-guides`. It uses SHA-256 object format, so an ordinary clone is fine but don't re-initialise it.
3. If neither has the dependency injection guide or the build script, tell the user what is missing and go on with the instructions here.

Check which guides already exist. Reuse a running example or an established term where it fits, and don't contradict an earlier guide without saying so.

**Before you change anything, run `git status` and `git diff`.** Note which files already have changes. They belong to the user: never overwrite, discard, stash or reformat them. If you must edit such a file, add your part and keep theirs. If the two can't live together, ask.

## 3. Research, then run, then write

The order matters. Prose written before the experiments tends to describe what should happen, and reality is often different in exactly the places worth teaching.

**Research.** Prefer sources in this order: official documentation, standards and specifications, official source code, your own reproducible experiments, then reputable articles as a supplement. Use the source code when internals matter. Check the current version, limits, defaults and prices, because many articles repeat old ones. Note what each page supports, so that you can link it beside the claim. Look for behaviour that changed recently.

**Run.** Build small programs for every experiment and every example whose result you print. Save the real output, and insert code and output into the document with a script, so nothing is retyped. Watch for surprises. In the dependency injection guide, the best teaching moments came from results nobody expected.

Check what is installed, and prefer the real tool with its normal packages. Ask before you install software on the user's computer. When something can't be run that way, use the closest honest substitute and name it in Sources:

| Area | How to get real results |
| --- | --- |
| .NET | The .NET SDK with real NuGet packages. If NuGet is blocked, use the shared framework and small stand-in classes, and say so. |
| SQL | The engine that the guide is about, locally or in a container. If only another one is available, such as SQLite, PostgreSQL or DuckDB, say which claims weren't run. |
| AWS | The real AWS SDK for .NET against a local simulator, plus CDK and cfn-lint. Never claim it ran in a real account. |
| JavaScript, Angular | Node, a real build and its tests. |
| Generative AI, RAG | Real chunking, embeddings, search and scoring on a small set of documents, with a small local model if one is available. If no model can be called, show the pipeline with a clearly labelled stand-in. Never write a model's answer yourself and present it as output. |
| Architecture topics | A small simulation of the mechanism: a queue that delivers twice, a cache that expires, a retry storm. |

**With any simulator,** read its source for the behaviour you are about to teach. Say beside the experiment, and again in Sources, what it can't show. For AWS, that is often retries, permissions, duplicate deliveries, timing and scale.

**Fallback only: AWS with .NET when NuGet is blocked.** Skip this if `dotnet restore` works, or if the topic doesn't need SDK calls. It worked for the SQS guide in December 2026. Before you use it, compare the target framework, the constants and the package versions below with the current SDK project files, because they change.

1. Clone `aws/aws-sdk-net` from GitHub with a sparse checkout of `sdk/src/Core`, `sdk/src/Services/<Service>` and `extensions/src/AWSSDK.Extensions.Numerics`.
2. The core also needs `System.IO.Hashing`. Take its source from `dotnet/runtime`, in the same major version that the SDK project file names.
3. Write one small project file for each part, with the current target framework (`net10.0` at that time), the constants `NETSTANDARD` and `AWS_ASYNC_ENUMERABLES_API`, the `_bcl` folders left out, and analyzers turned off.
4. Lambda event classes can be compiled from `aws/aws-lambda-dotnet` in the same way.

The simulator is the same with or without NuGet: install `moto[server]` with pip in the experiment folder, start `moto_server` on a local port, and point `ServiceURL` at it with made-up credentials. If there is a proxy, exclude 127.0.0.1 from it.

Never invent a benchmark or say something was run when it wasn't. For measurements, give the machine, the version and the method, and repeat them. If a number looks odd, find out why before using it. A local run shows what happened in that environment. It doesn't prove what happens everywhere, so don't write it as a universal rule.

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

### Build the mental model before the rules

This is the most important part of the method. A correct definition isn't an explanation. "Transient services are created every time they are requested" is true, and it still misleads people, because they think *requested* means *used*. The reader should be able to **see the mechanism run** before you ask them to remember a rule about it. The rule then feels like something they already knew.

For every major concept, work out the answers to these questions before you write:

1. What problem does it solve?
2. Who are the actors, and what is each one responsible for?
3. Who starts it, and at which moment?
4. What exactly happens, in which order?
5. What is created, reused, changed or destroyed?
6. Who owns the object, the data or the resource, and who cleans up?
7. What if it happens twice?
8. What if several happen at the same time?
9. What if it fails, or stops halfway?
10. How can the reader see this for themselves?

Go through all of them, although some won't apply to every concept. The text needs only the answers that a careful reader would ask for here. Work them into the explanation, and don't print the list or turn it into headings. If you can't answer one that matters, go back to the research.

**Choose the form that shows the mechanism best:** a sequence diagram for who calls whom, a timeline for overlap and expiry, numbered objects (`OrderDb #2`) for identity, a small table for state before and after, an experiment for anything the reader might doubt. Use one when it explains more than a sentence would.

**Find one simple picture** that explains many rules, and use it through the whole guide. For scopes, it was a notebook with two pages: "already created here" and "to clean up". Test it against repetition, concurrency and failure before you rely on it. If it suggests something false, change it, or say where it stops being true.

### Separate words that sound alike

Most confusion comes from one word used for several moments. Name each moment in a small table early on, then use the words consistently. For a queue: sent, received, hidden, deleted. For RAG: indexed, retrieved, ranked, generated.

### Let one running example grow

Choose one small, realistic application for the whole guide. Prefer the online shop used in the other guides when it fits, and choose something more natural when it doesn't, such as a help desk that answers from company documents for RAG.

Using the same shop in every snippet isn't enough. **The system itself must change.** Each chapter either adds to what the last one built, or shows where it breaks, and that break is the reason for the next concept. For a queue:

1. The shop places an order and sends a message.
2. A worker receives it, and fails halfway.
3. The message comes back, so the customer is charged twice.
4. The worker learns to recognise repeated work.
5. One broken message comes back forever, so it needs a place of its own.
6. Nobody notices that place filling up, so it needs an alarm.

Sketch this chain before you write: one line for each chapter, with what the system can do now and what still goes wrong. If a chapter could move elsewhere without changing its example, the example isn't growing. A side example is fine when the main one can't show the point. Say that it is one, and return.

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
14. Brush up
15. Sources

At the top: `# Title`, an italic subtitle, `Last updated: <date>`, a short introduction, the note about how sure each statement is, and `<!-- toc --><!-- /toc -->`.

**How sure is a statement?** There are four labels. Explain the ones you use in the introduction, and mark a statement where the reader could otherwise mistake one kind for another. Don't label every sentence.

- **Documented:** official documentation, a specification or another authoritative source promises it. You can build on it.
- **Implementation detail:** verified in the source code or behaviour of a named version. It may change.
- **Experimentally observed:** we saw it in the experiment shown here, in the environment that Sources describes. It may differ elsewhere.
- **Recommendation:** judgment, with its reasons and its price. Good engineers may disagree.

Printed output under **Observe** is already marked by its place. Use the third label when you rely on a result somewhere else, or when no document confirms it.

**Put the source beside the claim.** Limits, defaults, guarantees, prices, version changes and anything surprising get a link in the same paragraph or directly under the table. The list at the end collects the links. It doesn't replace them.

### Experiments

The topic decides how many. There is no target, and a few that change how the reader thinks are better than many that repeat a point. Put each one inside the chapter where it teaches something, and keep it small. Each must:

- answer one specific question that prose alone would leave in doubt
- run on its own, with everything needed to repeat it shown or named
- print real output, saved from the run
- be explained with the mental model that the reader already has
- say what its environment can't show, if that affects the conclusion

If you can't say what the reader would believe wrongly without it, leave it out. When something can't be run, explain it from the documentation and say so. Don't dress it up as an experiment.

Use these labels, because the PDF builder styles them:

```markdown
### Experiment 4: two consumers, two scopes

**Objective.** One sentence.

(code)

**Predict.** A specific question that has a tempting wrong answer.

**Observe.**

(real output in a ```text block)

**Explain.** Walk through the output line by line, using the mental model.

**Apply.** What this changes in real work.

**Check yourself 4.** Optional: one question about this result, if it opens a new thought.
```

Make the output easy to follow. Short numbers such as `OrderDb #2` are easier to compare than GUIDs.

### Chapter checkpoints

End each major teaching chapter with `### Check your understanding` and two to four questions. Chapters that only introduce, list problems, prepare for the interview or revise don't need one.

- Test reasoning with a small scenario: "The worker crashes after charging the card and before deleting the message. What does the customer see?" Don't ask for a definition or a number.
- Aim at the mistake that a reader of this chapter is most likely to make.
- Use only what has been taught so far.
- Don't repeat a question from an experiment in the same chapter.

Write each as its own paragraph that starts with `**Check yourself 5.**`, and number them through the whole guide together with those in the experiments. End the section with a link to the answers chapter. There, group the answers by chapter, keep the same numbers, and give the result first and then **why**, in terms of the mechanism. If a wrong answer is tempting, say what makes it wrong.

### Production problems

Write each as someone would meet it: **What you see** (the symptom), **The code** or setup, **What happens**, **How to confirm it**, **The fix**, **The trade-off**. End the chapter with a table from symptom to likely cause. Refer to experiments instead of repeating them.

### The interview chapter

Many readers have years of practice. They can build the system, and still find it hard to explain. So this chapter trains them to **say** what the guide has taught: why it is so, what it's called, and what happens when it fails.

- One table of topics with chapter, depth (L1 look it up, L2 explain and use, L3 know the inside and find errors) and priority (P1 critical, P2 important, P3 bonus). Explain the codes. Rate each topic by how deeply **this** guide teaches it. If a concept has its home in another guide, it's rarely more than L2 here. Say what to study with only one evening.
- For four or five key topics: what the interviewer is testing, and what a basic, a senior and a staff or principal answer shows.
- **Say it in one minute:** for each main concept, usually five to seven, one spoken example of about 100 words. It names the problem, how it works, when it fails and what it costs. Use plain spoken sentences and the exact terms, without the picture from the guide. Give each a `####` heading and write it as a normal paragraph, because a quote is printed in bold. Tell the reader to say their own version first, and not to learn this one by heart.
- **The follow-up questions:** under each example, a small table with the two or three questions that an interviewer asks next, each deeper than the last, and the points that an answer needs.
- **Questions and scenarios:** about ten questions, and three or four longer scenarios that test reasoning. Print only the questions here. In the answers chapter, give **what a good answer contains** for each: three to five points, and the chapter to read again. Points, not a finished answer, because a memorised answer breaks at the second follow-up.
- **From your own work:** about five prompts that connect the topic to a system the reader has built or repaired. Ask for the situation, the decision, the reason and what they would do differently.
- A short list, "You are ready when you can", with things to do and not things to know.

### Brush up

Three or four pages, never more, for a reader who knows the topic and needs it back before an interview. It's a chapter of the guide and not a second file, so each fact is corrected in one place.

- **The topics,** about 15 to 20 in the order of the guide, under a few headings. Each has its name in bold, its chapter, and a few full sentences: what it is, how it works and how it fails. It ends with **Remember:** and the one point that people forget. No abbreviations or codes, and nothing that the guide hasn't taught.
- **The main comparison** in one table.
- **The exact terms:** each term, and its meaning in one sentence that can be said aloud. Every term must already be named and explained where its idea is taught. A picture such as the mail room helps to understand, but an interviewer uses the real word.

A short sentence easily becomes a wrong one. Compare each with its chapter, and keep the conditions that make it true.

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

## 8. Files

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

## 9. Review the text before the PDF

Review the finished Markdown first, and create the PDF afterwards. Otherwise, every correction means building and checking the pages again.

Filling every heading doesn't make a guide complete. Read it three times.

**As a learner who is new to this:** Is every term explained before it's used? Can I predict what the next code will do? Does each section make me want the next one? Did I see the mechanism before I was given its rules? Could I explain the main idea to a colleague, without searching elsewhere?

**As an experienced interviewer:** Can this reader explain each main concept aloud in one minute, with the right terms? Would they survive my third follow-up question? Can they diagnose a problem from its symptom? Can they defend a decision and say what it costs? Can they say what happens on repetition, at the same time and after a failure? Is anything stated as fact that is only habit?

**As a sceptic:** Take every number, version, default and "always". Is there a source or a run behind it, and a link close to it? Is a local result presented as a general rule? Could an experiment, a question or a paragraph go without loss? Do the check questions and their answers match? Does the text still describe the output that is printed? Is every label that the introduction defines really used in the text?

### Independent review

After your own three readings, two agents in `.claude/agents` look at the guide with fresh eyes. They can read, but they can't change files:

- `technical-document-reviewer`: is it true, complete within its scope and clear?
- `interview-readiness-reviewer`: would it prepare the reader for a senior, staff or principal interview?

Use them for a new guide and for a change in what a guide teaches. A typing mistake or a new page count doesn't need them.

1. **Find what changed** with `git status` and `git diff`, or `gh pr diff <number>` for a pull request. For a new guide, that's the whole file. Untracked files don't appear in `git diff`.
2. **Start both agents at the same time.** Tell each one the guide, whether it's new or changed, the changed parts, and the pictures that belong to it. They can't run Git, so for a change, save the diff in `build/preview/`, which Git ignores, and give them the path. They read the Markdown and the pictures, so no PDF is needed yet. Give the technical reviewer the folder with the experiment code and results, too. Don't tell them what you expect them to find.
3. **Bring the findings together** in one list: correctness issues first, then gaps, then recommendations. Merge repeats. If the two disagree, show both.
4. **Check each finding yourself before you act.** A reviewer can be wrong. Look at its source, or run the code.
5. **The author decides.** While you're writing the guide, that's you: fix the confirmed correctness issues, use the recommendations that help the reader, and say which ones you left out and why. If you were only asked for a review, report and change nothing.
6. **Look at the final change once more.** Ask a reviewer again only about corrections that changed what the guide teaches. One full review and one short second look are normally enough.

**The text is ready for the PDF when no confirmed correctness issue is left.** It doesn't mean that the reviewers have nothing more to suggest, because they nearly always do.

Only a confirmed correctness issue is a reason to wait with a merge. Style and taste never are. Don't merge, and don't post findings on a pull request unless the user asks. Findings from `private/` must never get there.

Claude Code finds the agents when a session starts in this repository. If it doesn't know them, start a new session there. If they still aren't available, for example outside this repository, do both reviews yourself with the questions above, and say that no independent review took place.

## 10. Build the PDF

Build with `npm install` once, then `npm run build -- <topic>`. The topic is the file name without `.md`.

Then run `npm run preview -- <topic>`, which saves the pages as pictures in `build/preview/<topic>`. For larger pictures, name the pages: `npm run preview -- <topic> 12-15`. **Look at every page** and fix:

- pages with only a few lines, by tightening the text before them (every `##` starts a new page)
- code lines that wrap: aim for 84 characters or fewer, comments included
- code blocks taller than about half a page, which push everything else away: split them where the explanation has a natural pause
- a label or sentence separated from its code or output
- diagrams that are too small, or with text over the lines
- a contents list longer than one page

The reviewers couldn't see the pages, so this check is yours. Fixes here should only move or shorten the text. If one changes what the guide teaches, let the technical reviewer read that part again.

Then run `npm run build` for all guides. The others must keep their page counts. Report only builds that you really ran.

## 11. Deliver

- Read the complete diff, and run `git status` again. Only the files this guide needs may have changed: the guide, its pictures, its PDF, `books.json`, the README, its entry in `CURRICULUM.md`, and the status table in `CLAUDE.md`. A full build also rewrites the other PDFs. If their guides didn't change, don't include them, but never undo a change that was there before you started.
- Don't fix unrelated problems on the way. Report them separately.
- Write the files into the user's folder if the computer is linked. Check first that the files there haven't changed since you read them, and never overwrite the user's own edits. Send the PDF in the chat as well.
- Leave `private/` alone. It holds personal notes and must never be published.
- The user pushes to GitHub. Give the `git add`, `git commit` and `git push` commands with a fitting message, name the files in `git add` instead of using `.`, and mention that this will publish the guide.
- Keep the final message short: what the guide teaches and how, the surprises from the experiments, what couldn't be tested, any mistake found in an earlier guide, and one suggestion for the next topic.