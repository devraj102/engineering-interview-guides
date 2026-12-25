---
name: "topic-guide-writer"
description: "Writes an in-depth learning guide (Markdown plus printable PDF) for the engineering-interview-guides repo, with interview preparation and a quick revision chapter inside. Use whenever the user asks to write, create or rewrite a topic, guide or notes on any technology, such as SQS, middleware, async or RAG."
---

# Topic guide writer

Write one complete learning guide about one topic. A reader who has never met the topic can start on page one, and an experienced engineer can use the same document to prepare for a senior, staff, principal or architect interview. The goal is understanding, not notes to memorise.

**Every guide serves three purposes,** and all three are in the same file:

| Purpose | Where | The reader can afterwards |
| --- | --- | --- |
| Deep learning | The teaching chapters, by far the largest part | Understand the topic from the first problem to production and design |
| Interview preparation | A chapter near the end, with answer guidance | Explain it aloud, survive follow-up questions and defend a decision |
| Quick revision | "Brush up", the last chapter before Sources | Bring the topic back in about 10 to 20 minutes, without rereading the guide |

The purposes are fixed. Their form isn't: the topic decides which elements each part needs and how long it is. Section 5 describes them. Never shorten the teaching chapters to make room for the other two. Don't create a separate interview or revision document unless the user asks for one.

**How to write** is decided by the writing standard in section 4. It applies to every new guide and every chapter that is rewritten.

**A model for depth and layout** is `topics/dotnet/dependency-injection.md` in the repository. Read chapters 5, 6 and 8 before writing anything. They show how deep an explanation goes, and how an experiment is built. The guide is older than the writing standard, the chapter checkpoints, the label **Experimentally observed**, and the rule about sources beside the claim. Where it differs from this file, follow this file.

**That guide is a model for teaching, not a source of facts.** The same is true of every other guide in the repository. Check each technical claim yourself against an authoritative source, and against the code or a run where that matters (section 3). If an earlier guide is wrong or outdated, write the correct version in the new guide, leave the old one alone, and report the difference when you deliver.

The owner rejected two earlier styles, and it helps to know why:

- **Compressed revision notes** with codes, short forms and a cheat sheet first. They only help someone who already knows the subject.
- **Broad guides that cover a whole area**, such as all of AWS in one book. They touch everything and teach little. One topic per file is what works.

## 1. Settle the scope

- One topic, one guide. "SQS" is a topic. "AWS" or "generative AI" is an area.
- Distinguish a **standalone topic guide** from a **book chapter**. A standalone guide must be understandable on its own. A chapter in an established book should build on concepts already taught, follow that book's learning sequence and avoid re-teaching earlier material unnecessarily. Do not impose standalone-guide structure on a chapter-based book: there, interview preparation and revision belong to the book as a whole, and not to every chapter.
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

**When a concept has its home in another subject,** explain the problem and the main idea in your own running example, then cover fully what is special about it in this subject. Don't repeat the other guide's whole treatment. For example, a guide about SNS and EventBridge shows why saving and announcing can come apart, gives the outbox a diagram and one paragraph, and goes on with publishing.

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

**Check the coverage.** Before you write the outline, compare your list of concepts with at least three known sources for the topic, such as the official documentation, a well-known book or course, and a list of interview topics. Write down what they cover and you don't, and decide for each point: a chapter, a paragraph, or left out with a reason. **Topics that the user names are examples, and never the complete list.** The owner had to say this in December 2026, when the system design guide covered their own examples and little else.

Then look at `CURRICULUM.md`. If a missing concept has its own guide there, finished or planned, give it two or three lines at most. A comparison with other sources finds what is missing in this topic. It isn't a reason to bring in the neighbouring topics.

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

**Fallback only: AWS with .NET when NuGet is blocked.** Skip this if `dotnet restore` works, or if the topic doesn't need SDK calls. It worked in December 2026. Before you use it, compare the target framework, the constants and the package versions below with the current SDK project files, because they change.

1. Clone `aws/aws-sdk-net` from GitHub with a sparse checkout of `sdk/src/Core`, `sdk/src/Services/<Service>` and `extensions/src/AWSSDK.Extensions.Numerics`.
2. The core also needs `System.IO.Hashing`. Take its source from `dotnet/runtime`, in the same major version that the SDK project file names.
3. Write one small project file for each part, with the current target framework (`net10.0` at that time), the constants `NETSTANDARD` and `AWS_ASYNC_ENUMERABLES_API`, the `_bcl` folders left out, and analyzers turned off.
4. Lambda event classes can be compiled from `aws/aws-lambda-dotnet` in the same way.

The simulator is the same with or without NuGet: install `moto[server]` with pip in the experiment folder, start `moto_server` on a local port, and point `ServiceURL` at it with made-up credentials. If there is a proxy, exclude 127.0.0.1 from it.

Never invent a benchmark or say something was run when it wasn't. For measurements, give the machine, the version and the method, and repeat them. If a number looks odd, find out why before using it. A local run shows what happened in that environment. It doesn't prove what happens everywhere, so don't write it as a universal rule.

## 4. The writing standard

The reader should understand how the technology works, and not only find correct statements about it. This section describes the voice, the order of an explanation and the care for facts. It asks for judgment: nothing here is a list of headings to fill in.

### The voice

Write like an experienced engineer who explains something to a colleague: natural, clear and confident. Be simple without being childish, and engaging without drama. If a paragraph could stand in an API reference, a textbook or generated documentation, write it again.

### Plain language

Many readers use English as a second language. A sentence must be clear the first time. The owner couldn't follow a guide whose sentences were short, but clever. Test every paragraph:

- **Say it literally.** Write "the balancer still sends requests to the stopped server", and not "the balancer is loyal to a dead server". No idioms, wordplay or jokes.
- **One new term in a paragraph.** Explain it at once, in everyday words. Never use a term that is explained later.
- **Don't leave out steps.** If the reader must think "why?" or "how?" between two sentences, a sentence is missing. Being short isn't the same as being clear.
- **Follow one example with real values** through every step: the helmet has the number 92, it walks past 99, and it meets server B at 28.
- **A hard concept gets a chapter of its own,** with a picture, and not a paragraph inside another chapter.

**The test for depth:** could the reader now draw the concept, explain it aloud, and answer "why not the simpler way?" from this text alone?

### Remove what sounds machine-written

Short, simple sentences can still sound like a machine when they all have the same shape. Section 9 has a step of its own for this, after the technical review. Read the whole text, aloud if possible, and look for these habits. The list is adapted from [humanizer](https://github.com/blader/humanizer), which has more examples:

| Habit | What to do |
| --- | --- |
| Three or more very short sentences in a row, often with "So" or "But" at the start | Join those that belong together with "because", "and", "when" or "although". This also shows the reason, which helps a reader with less English |
| "X, and not Y", when nobody would think Y | Say only X. Keep the contrast when readers really mix up the two |
| A sentence that only announces the next one: "Now an important change", "But be careful", "This question decides everything" | Start with the point |
| A last sentence that repeats the paragraph: "That's the whole calculation" | Remove it |
| A question that the text answers at once: "Why? Because ..." | Give the reason directly. Keep a question that the reader should think about |
| Three items because three sounds complete | Keep only the items that say something different |
| Drama: "the shop stands still", "please don't buy a third machine" | Say what happens |

A single case is fine. A habit is the problem. Don't replace simple words with elegant ones, don't add jokes or personal stories, and don't make a sentence so long that the reader must read it twice. Never change a number, a condition, a quotation or a printed result in this step: compare the numbers and links before and after with a script. Fixed parts such as "Remember", the status box and "Is it solved?" stay, because readers use them to find their way.

### The problem comes before the solution

This is the most important rule. Don't start with "`Task.WhenAll` is a method that returns a task that completes when all supplied tasks have completed". The reader doesn't know yet why anyone would want that. Start where the need appears:

> Imagine that your API needs information from three independent services. Why should it wait for the first answer before it calls the second service?
>
> ```csharp
> var stock = await StockAsync(id);        // 0.3 s
> var courier = await CourierAsync(id);    // 0.5 s
> var reviews = await ReviewsAsync(id);    // 0.4 s
> ```
>
> No thread is blocked here, and still the customer waits 1.2 seconds. Each call starts only when the one before it has finished. What if we start all three first, and wait afterwards?
>
> ```csharp
> var stock = StockAsync(id);
> var courier = CourierAsync(id);
> var reviews = ReviewsAsync(id);
> await Task.WhenAll(stock, courier, reviews);
> ```
>
> Now the waiting times overlap, and the page needs about 0.5 seconds, as long as the slowest answer. Notice what did the work: the three calls started the operations. `Task.WhenAll` started nothing. It returns a task that completes when all the given tasks have completed.
>
> That raises the next question. What happens to the other two calls when one of them fails?

The definition is still there, and it's exact. It comes when the reader can use it.

**This passage is the approved reference for the voice.** Compare your own text with it: the problem first, short transitions, a question that makes the reader think, and an exact definition at the end. Take the approach from it, not the wording.

A problem can be one sentence. Don't force a story into a section that is clear without one, such as a list of settings.

### The order of an explanation

Where it fits, go through these steps:

1. **A real problem,** and whom it hurts: users, data, money or the next change.
2. **A question** that lets the reader think before the answer comes.
3. **A practical example,** the smallest one that helps.
4. **What happens when it runs:** who does what, in which order.
5. **The formal definition,** with the proper term in bold.
6. **The details that matter,** such as an important part of the implementation.
7. **What it means in practice:** limits, cost, common mistakes, when not to use it.
8. **What to remember,** in a sentence or two, only if the section was long enough to need it.

Few sections need all eight. Leave out a step that adds nothing, and never print the steps as headings.

### Each section answers a question that the last one raised

- Introduce a concept when the reader needs it. Don't put several unrelated definitions together.
- Explain one important idea at a time, and lead from it to the next.
- Keep each chapter focused on its question. Advanced details can go into a later chapter, such as "How it works inside".
- Keep the teaching chapters focused on building understanding. Don't interrupt them with dense revision tables, spoken answers or compact interview notes. Those belong in the interview chapter and in Brush up, near the end of the same guide.
- The text can progress from foundations to architect-level understanding without labelling sections "beginner" or "advanced". Level and priority codes belong in the interview chapter.

### The chapter name says what the reader will learn

A reader who sees only the contents list must know what each chapter teaches. Put the proper term first, then what it does or which problem it solves:

| Weak | Good |
| --- | --- |
| The last helmet | Race conditions: two customers buy the last item |
| Distances inside a computer | Latency: how long memory, disk and network take |
| Why put something in front | Load balancer: spread traffic over several servers |

Mysteries, jokes and quotes belong in the text, not in the heading. The test: could someone find the chapter by searching for the term?

### One story that grows

For a topic where parts build on each other, such as system design, don't write a list of concepts that each use the same example. **Let one system grow, and let every chapter begin where the last one broke.** Each chapter goes round the same circle:

1. Where the system is now, with its numbers.
2. What breaks or gets slow, and how we find out which part it is.
3. The options, with the simplest first, and why it isn't enough any more.
4. **One** new part, how it works, and what it costs.
5. The new problem that this part brings. It opens the next chapter.

Never introduce a part that nothing in the story needs yet. Keep the numbers consistent from the first chapter to the last, and calculate them with a program. Show the picture of the system again when it changes, with the new part marked. Definitions come together at the end, in Brush up. If two planned guides are halves of one story, write one guide.

The owner rejected two system design guides in December 2026 because they were correct lists of concepts without this thread.

### Build the mental model before the rules

A correct definition isn't an explanation. "Transient services are created every time they are requested" is true, and it still misleads people, because they think *requested* means *used*. The reader should be able to **see the mechanism run** before you ask them to remember a rule about it.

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

The text needs only the answers that a careful reader would ask for here. Work them into the explanation, and don't print the list. If you can't answer one that matters, go back to the research.

**Choose the form that shows the mechanism best:** a sequence diagram for who calls whom, a timeline for overlap and expiry, numbered objects (`OrderDb #2`) for identity, a small table for state before and after, an experiment for anything the reader might doubt. Use one when it explains more than a sentence would.

**A simple picture can help** if it explains several rules. For scopes, it was a notebook with two pages: "already created here" and "to clean up". Test it against repetition, concurrency and failure first. If it suggests something false, change it, or say where it stops being true. If no good picture exists, explain the mechanism directly.

**Separate words that sound alike.** Much confusion comes from one word used for several moments. Name each moment when the reader first needs the difference, then use the words consistently. For a queue: sent, received, hidden, deleted. For RAG: indexed, retrieved, ranked, generated.

### Code examples

Use code that a reader could meet at work: ASP.NET Core APIs, database access, HTTP calls, background work, concurrent requests, faults in production. For another subject, choose its own everyday cases.

**No loose code.** A reader who is new must see where each line lives and where the program starts. Code outside a class makes them guess, and a wrong guess gives a wrong prediction.

- An example that prints output is a complete program: `class Program` with `static Main`, and the methods and fields inside the class. Run exactly that file and print it whole.
- A shorter snippet stands inside a named class and method.
- ASP.NET Core lines such as `app.MapGet` are the exception, because they live in `Program.cs`. Say this where the guide first shows one.

For every substantial example:

- Say what problem it solves, then show it.
- Walk through the steps that matter. For asynchronous code, say what runs before the `await`, what the caller gets back, and what runs after it.
- Name the misconception that a reader is likely to have.
- Say what happens when it fails, if that matters here.

Verification should match the kind of content:

- A conceptual explanation must be checked against relevant authoritative documentation or specifications.
- A runnable code example should be compiled and run when the required toolchain and dependencies are available and doing so is proportionate. If it is not run, do not imply that it was.
- An experiment that prints or reports output must actually be run. Preserve the real output; never reconstruct or invent it.

Don't explain obvious lines. Explain the ones that teach something.

**Keep to one small application** where possible, so that the reader doesn't learn a new situation in every chapter. The online shop of the other guides is the default. A help desk that answers from company documents suits RAG better. Let the application grow: a chapter adds something or shows where the system breaks, and that break is a natural reason for the next concept. For a queue, a worker fails halfway, the message comes back, and the customer is charged twice. So the worker must learn to recognise repeated work. A side example is fine when the main one can't show the point.

### Precision comes before readability

If the simple sentence is wrong, it isn't simpler. Find another simple sentence that is true. Typical traps in .NET:

- A `Task` is not a thread.
- `async` doesn't create a thread.
- `await` doesn't always suspend the method. If the operation has already completed, the method continues.
- Asynchronous doesn't automatically mean parallel.
- `Task.WhenAll` doesn't cancel the other operations when one fails.
- `Task.Run` uses the thread pool. It doesn't promise a new or dedicated thread.

**For every promise, say who enforces it, and when.** Look twice at words such as "can't", "always", "guaranteed", "safe" and "together". Is it the compiler, a check at start, the running program, the database, or only a habit of the team? And does it still hold in the next chapter? "You can't forget a dependency, because the code won't compile" was true for a constructor that the reader calls, and false as soon as a container calls it. "They share one database context, so they are saved together" mixes up sharing an object with one transaction. Both sentences passed several reviews. The test is to break the promise in a small program, and to look at when it fails, and how.

**For a cloud service, name the condition with the claim.** The same sentence can be true for one setup and false for another, so say which kind of API, way of calling, runtime and package it is about. For a number, say whether it's a default, a quota that can be raised or a fixed limit. Describe retries separately for each way of calling: who tries again, how often, and where a failed event ends. Before you describe a failure, check whether the service prevents it by now. "A function that writes into its own bucket runs forever" was true for years, until Lambda began to stop such loops.

Every topic has such traps. Collect them during the research. Check subtle claims about the runtime in the official documentation or the source code. If you're not sure, investigate. If it stays open, say so or leave it out, and never invent an explanation.

## 5. Structure

Use this order as a starting point for the learning guide. Change it when the topic teaches better another way. The teaching components, 1 to 11, are possibilities and not mandatory chapters. Include one only when it contributes to the reader's understanding or practical ability. Interview preparation, Brush up and Sources are in every guide, in the form that suits the topic.

1. Why this exists: the problem, before the solution
2. The first small solution, by hand, where that helps
3. The real tool or concept, and what happens when you use it
4. The distinctions and terms the reader needs at this point
5. Core behaviour, demonstrated through a small number of useful experiments
6. Important failure modes and how to reason about them
7. How it works inside, when implementation details matter
8. Everyday use: relevant features, each with purpose, basic use and limits
9. Resources, cost, security or operations, whichever matters for this topic
10. Production problems, when the topic has meaningful production failure modes
11. Architecture and design: boundaries, trade-offs, when not to use it, and how a team keeps it healthy
12. Preparing for the interview
13. Answers, to the check questions and, where it helps, to the interview questions
14. Brush up
15. Sources

Do not add a section merely to satisfy this list. Not every topic needs production case studies, an internals chapter, architecture guidance or multiple experiments. Avoid repeating an explanation just to create another section.

At the top: `# Title`, an italic subtitle, `Last updated: <date>`, a short introduction that names the versions the guide describes, the note about how sure each statement is, and `<!-- toc --><!-- /toc -->`. The introduction also tells a returning reader where Brush up is.

### Navigation

The table of contents stands directly after the introduction. A reader should reach any part of the guide from it in one click.

- The build fills it from the headings: every chapter, plus the `###` headings that start with a word listed in `books.json` (section 8). Choose words that bring in the useful subsections: experiments, production problems, and the parts of the interview chapter and Brush up. Leave out the ones that repeat, such as "Check your understanding".
- Two levels are enough, and the printed list must fit on one page. If it doesn't, move some words from `contents` to `online`.
- Name the chapters so that a reader recognises them at once: "Preparing for the interview", "Answers", "Brush up".
- Give each heading that you link to a text of its own. If two are the same, GitHub adds `-1` to the second link, and the contents list leads to the first one.
- Before you deliver, check every `#` link in the file against the real headings, with a small script.

**How sure is a statement?** There are four labels. Explain the ones you use in the introduction, and mark a statement where the reader could otherwise mistake one kind for another. Don't label every sentence.

- **Documented:** explicitly stated by official documentation, a specification or another authoritative source. Do not imply that descriptive documentation is a formal guarantee unless it says so.
- **Implementation detail:** verified in the source code or behaviour of a named version. It may change.
- **Experimentally observed:** observed in the experiment shown here, in the environment that Sources describes. It may differ elsewhere.
- **Recommendation:** engineering judgment, with its reasoning, assumptions and trade-offs. Good engineers may disagree.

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

Use these labels, because the PDF builder styles them. They are for experiments only. An ordinary example is explained in normal prose. In a guide that tells one growing story, the full set of labels interrupts it: keep **Predict.** and the real output, and explain the rest in prose. Long programs go into an `examples` folder beside the guide, with a link:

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

### Interview preparation

One chapter that turns understanding into a conversation. It uses only what the guide has taught, and refers to it instead of explaining it again. Questions test reasoning: predict, diagnose, compare, decide. A question that a memorised definition answers is worth little.

**Aim at the levels that the topic really reaches,** and don't invent a question to fill a level:

- **Senior:** implementation, debugging, performance, concurrency, handling failures.
- **Staff:** borders between services, reliability, operational risk, integrations and their trade-offs.
- **Principal and architect:** decisions for the whole system, growth, how the architecture changes over years, cost, reliability, and what it means for the organisation.

The levels differ in the size of the decision, and not in the length of the answer. A topic such as a language feature may stop at senior. Then say so.

**For each important question, give:**

- what the interviewer is evaluating, in a sentence
- the points of a strong answer, as an outline and not as a script to learn by heart
- what matters in production, where that changes the answer
- one to three follow-up questions that go deeper, with the points they need
- a link to the chapter that explains it

**Choose from these elements** what suits the topic. Few guides need all of them:

- **Topic map:** topic, chapter, depth (L1 look it up, L2 explain and use, L3 know the inside and find errors) and priority (P1 critical, P2 important, P3 bonus). Explain the codes. Rate a topic no deeper than the guide teaches it. If a concept has its home in another guide, it's rarely more than L2.
- **What separates the levels:** what a basic, a senior, and a staff or principal answer shows for the same question.
- **Say it in one minute:** for the main concepts, a spoken example or its points, with the problem, the mechanism, the failure and the price. Use the exact terms, not the picture from the teaching chapters.
- **Scenarios:** a situation that needs a diagnosis or a decision.
- **From your own work:** prompts that lead the reader to a system they built, ran or repaired.
- **Readiness check:** things the reader can explain, diagnose or decide, not facts to know.

### Answers

Answers let readers test themselves, so they stand apart from the check questions. The answers to interview questions can go into the same chapter, or directly below each question with a note to answer first. Use one place for each question, not both.

### Brush up

The last chapter before Sources. A reader who studied the guide months ago opens only this chapter, and has the topic back in about 10 to 20 minutes. That's a guideline and not a limit: a small concept may need one page, a distributed system several.

**It must work on its own.** Each item is complete enough to be understood without scrolling up. **It must not be a second guide.** State the result and the reason in a few sentences, and leave out the story, the experiment and the derivation. Don't copy paragraphs from the chapters.

Cover what matters for this topic:

- the core concepts, each with an exact definition
- important behaviour: who does what, when, and who cleans up
- comparisons and distinctions that people mix up
- common misconceptions, with what is true instead
- defaults, limits and rules of lifetime or order, if the topic has any
- production pitfalls, and the trade-offs behind the main decisions
- a few short scenarios: "What happens if ...?"

Merge or leave out what the topic doesn't need. Short paragraphs, tables, a small example or a decision tree are all fine. Choose what is quickest to revise.

Three rules keep it correct:

- **Every item links to its detailed explanation,** as close to it as possible: the subsection or the experiment, and not only the chapter. Name the chapter number in the link text, because paper has no links.
- **A shortened statement keeps its condition.** "Validation finds captive dependencies" is wrong without "on by default only in Development" and what it misses. If the condition doesn't fit, leave the statement out.
- **Nothing new appears here.** Every claim and number is already in the guide. When a chapter changes, change its item too.

### Sources

Links to the pages you used, then three honest paragraphs: how the experiments were run, what wasn't run, and what is opinion. State that the guide was written with the help of Claude, an AI assistant.

## 6. Style

These are the rules for sentences and layout. The voice and the order of an explanation are in section 4.

- Write clear, natural English for readers whose first language may not be English. Short and medium-length sentences, common words, active voice.
- Ask the reader a question where it makes them think. A question before every paragraph becomes a habit, and tires them.
- Avoid too many headings, and paragraphs of a single sentence one after another. Connected thoughts belong together.
- No generic openings ("In today's modern software development world") and no generic endings ("This is a very important concept").
- Be sparing with stock phrases: "Let's dive into", "It is important to note that", "In simple terms", "As we can see", "At its core", "In the world of software development".
- Explain a term where it first appears. Write the full name first, then the short form in brackets.
- Prose explains. Lists are for steps and for things to scan. If a section is mostly bullets, it probably isn't teaching.
- Say what a comparison is for before showing the table.
- Avoid dogma. Show when the usual rule is wrong. "A singleton that holds a transient service isn't always a bug" taught more than the rule.
- No em dashes, no filler, no praise of the topic. Don't explain the same thing again in other words. A short reminder at the end of a long section is fine.
- Length follows the learning objective and complexity of the topic. Do not target a page count. Cover what the reader needs to understand the subject within its scope; do not cut necessary context or add material just to make the guide longer.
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
topics/<area>/<topic>.md        for example topics/aws/lambda-api-gateway.md, topics/ai/rag.md
topics/<area>/images/           SVG pictures for that area
pdf/<Name>.pdf                  one flat folder, for example pdf/AWS-Lambda-API-Gateway.pdf
```

Add the guide to `books.json`:

```json
{ "file": "topics/aws/lambda-api-gateway.md", "pdf": "pdf/AWS-Lambda-API-Gateway.pdf", "contents": ["Experiment", "Problem"], "compact": true }
```

`contents` limits the contents list to the chapters plus the `###` headings that start with one of these words. An optional second list, `online`, adds headings only in the Markdown file, where there is room for the parts of the interview chapter and Brush up (section 5, Navigation). `compact` tightens the code blocks. File names must be unique across areas, because the build selects a guide by its file name.

Add a row to the README under the heading for its area, and create that heading if it's new. When an area has several topics, list them in learning order.

## 9. Review the text before the PDF

Review the finished Markdown first, and create the PDF afterwards. Otherwise, every correction means building and checking the pages again. The steps always come in this order, and none is left out for a new guide:

1. **Technical authoring:** the complete Markdown guide (sections 3 to 8).
2. **Technical review:** your own readings and the two independent reviewers check facts, code, examples and explanations.
3. **Humanisation and readability review:** natural language, simpler explanations, less repetition.
4. **Final technical verification:** no technical meaning or fact has changed in step 3.
5. **PDF generation and inspection** (section 10).

### Your own readings

Filling every heading doesn't make a guide complete. Read the guide from four perspectives before you call it finished.

**As the learner:** Is it easy to follow? Do I see why the concept exists before I get its definition? Is every term explained before it's used? Did I see the mechanism before I was given its rules? Does each section make me want the next one?

**As the experienced developer:** Is it precise, and is the behaviour at run time correct? Are the examples realistic? Does a simplification mislead? Take every number, version, default and "always": is there a source or a run behind it, and a link close to it? Is a local result presented as a general rule, or a habit as a fact? Does the text still describe the output that is printed? Could an experiment, a question or a paragraph go without loss? Is every label that the introduction defines really used?

**As the interviewer:** Can this reader explain each main concept in their own words, in one minute, with the right terms? Would they survive my third follow-up question? Can they solve a practical scenario, and diagnose a problem from its symptom? Can they defend a decision and say what it costs? Can they say what happens on repetition, at the same time and after a failure? Are the common misconceptions addressed? Do the check questions and their answers match?

**As the returning reader:** Read only Brush up, as if the rest didn't exist. Does it bring the whole topic back in 10 to 20 minutes? Can I understand each item without the chapter? Does each statement still say the same as the chapter, with its condition? Does every link lead to the right place?

### Independent review

After your own readings, two agents in `.claude/agents` look at the guide with fresh eyes. They can read, but they can't change files:

- `technical-document-reviewer`: is it true, complete within its scope and clear?
- `interview-readiness-reviewer`: would it prepare the reader for the interview levels it aims at, and does Brush up work for revision?

Use them for a new guide and for a change in what a guide teaches. A typing mistake or a new page count doesn't need them.

1. **Find what changed** with `git status` and `git diff`, or `gh pr diff <number>` for a pull request. For a new guide, that's the whole file. Untracked files don't appear in `git diff`.
2. **Start both agents at the same time.** Tell each one the guide, whether it's new or changed, the changed parts, and the pictures that belong to it. They can't run Git, so for a change, save the diff in `build/preview/`, which Git ignores, and give them the path. They read the Markdown and the pictures, so no PDF is needed yet. Give the technical reviewer the folder with the experiment code and results, too. Don't tell them what you expect them to find.
3. **Bring the findings together** in one list: correctness issues first, then gaps, then recommendations. Merge repeats. If the two disagree, show both.
4. **Check each finding yourself before you act.** A reviewer can be wrong. Look at its source, or run the code.
5. **The author decides.** While you're writing the guide, that's you: fix the confirmed correctness issues, use the recommendations that help the reader, and say which ones you left out and why. If you were only asked for a review, report and change nothing.
6. **Look at the final change once more.** Ask a reviewer again only about corrections that changed what the guide teaches. One full review and one short second look are normally enough.

**The technical review is finished when no confirmed correctness issue is left.** It doesn't mean that the reviewers have nothing more to suggest, because they nearly always do.

Only a confirmed correctness issue is a reason to wait with a merge. Style and taste never are. Don't merge, and don't post findings on a pull request unless the user asks. Findings from `private/` must never get there.

Claude Code finds the agents when a session starts in this repository. If it doesn't know them, start a new session there. If they still aren't available, for example outside this repository, do both reviews yourself with the questions above, and say that no independent review took place.

### Humanisation and readability review

Do this only after the technical review, because its corrections add new sentences that need the same care.

1. Save a copy of the text, so that you can compare it later.
2. Read the whole guide from start to end, and not only the parts that changed.
3. Remove the habits from section 4, "Remove what sounds machine-written".
4. Look for explanations that can be simpler, and for things that are said twice. Follow "Plain language" in section 4.

Don't add new facts here. If you find a technical mistake, correct it separately, and check it like every other correction.

### Final technical verification

A small change of language can change the meaning. "Usually" gets lost, a condition disappears, or two joined sentences suddenly claim a cause. So compare the text with the saved copy:

1. **With a script:** numbers, links, headings, code, printed results, questions and answers. Explain every difference.
2. **By reading the diff:** does each changed sentence still say the same, with the same condition, limit and degree of certainty? Look twice at "always", "never", "only", "because" and "can".
3. **With fresh eyes:** give the diff to `technical-document-reviewer`, and ask only for changes of meaning. This is the short second look from the independent review.

Correct what changed by accident. Build the PDF only when nothing is left.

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

Build the target guide first. Run the full repository build when the build system, shared components, metadata or other cross-guide dependencies have changed, or when the user asks for it. A full build may rewrite other PDFs: inspect the resulting diff and preserve all pre-existing user changes. Do not use unchanged page counts as a substitute for checking build success. Report only builds that you really ran.

## 11. Deliver

- Read the complete diff, and run `git status` again. Only the files this guide needs may have changed: the guide, its pictures, its PDF, `books.json`, the README, its entry in `CURRICULUM.md`, and the status table in `CLAUDE.md`. A full build also rewrites the other PDFs. If their guides didn't change, don't include them, but never undo a change that was there before you started.
- Don't fix unrelated problems on the way. Report them separately.
- Write the files into the user's folder if the computer is linked. Check first that the files there haven't changed since you read them, and never overwrite the user's own edits. Send the PDF in the chat as well.
- Leave `private/` alone. It holds personal notes and must never be published.
- The user pushes to GitHub. Give the `git add`, `git commit` and `git push` commands with a fitting message, name the files in `git add` instead of using `.`, and mention that this will publish the guide.
- Keep the final message short: what the guide teaches and how, the surprises from the experiments, what couldn't be tested, any mistake found in an earlier guide, and one suggestion for the next topic.