---
name: "topic-guide-writer"
description: "Writes an in-depth learning guide (Markdown plus printable PDF) that teaches one technical topic from the first problem to production, with real experiments. Use whenever the user wants to learn, understand or relearn a topic, or asks to write, create or rewrite a guide, notes or a document on any technology, such as SQS, middleware, async or RAG. Not for requests to be interview ready or for an interview book: interview-ready does those."
---

# Topic guide writer

Write one complete learning guide about one topic. The reader is an engineer who needs this topic at work: for a new project, for a problem in production, or because the old knowledge has holes. They start on page one without knowing the topic, and at the end they can use it, explain it, find its faults and decide when not to use it.

**The guide has one purpose: deep understanding.** It contains no interview chapter, no answers to say aloud, no levels or priority codes, no list of things to be ready for, and no advice about interviews. The skill `interview-ready` makes a separate book for that. Both can stand side by side in the folder of the topic (section 8). Short questions called "Check yourself" stay in the guide, because they help the reader notice what isn't clear yet.

**Clear and deep at the same time.** Never make a guide easier by leaving out the difficult half, and never make it deep by packing it full of terms. Take one idea at a time, in simple words, and go on until the reader could answer "why not the simpler way?" without help.

**The length follows from the topic.** Don't plan, promise or mention a number of pages, words or minutes, in the guide or to the user. Some topics are short, and a guide may be longer or shorter than its interview book. Always deliver the complete guide, and never a sample unless the user asks for one.

**How to write** is decided by the writing standard in section 4. It applies to every new guide and every chapter that is rewritten.

**The model for the whole format** is `topics/dotnet/async-await/async-await.md` in the repository. Read its chapters 1, 4, 9 and 11 before writing anything. They show how one picture carries many rules, how an experiment is built, how deep an explanation goes, and how a chapter ends. For the clarity of the language, also look at chapters 4 and 11 of the interview book beside it.

**A model for teaching isn't a source of facts.** Check each technical claim yourself against an authoritative source, and against the code or a run where that matters (section 3). If an earlier guide is wrong or outdated, write the correct version in the new guide, leave the old one alone, and report the difference when you deliver.

The owner moved away from three earlier styles, and it helps to know why:

- **Compressed revision notes** with codes, short forms and a cheat sheet first. They only help someone who already knows the subject.
- **Broad guides that cover a whole area**, such as all of AWS in one book. They touch everything and teach little. One topic per file is what works.
- **One document for everything,** with teaching, interview preparation and revision in the same file. The parts got in each other's way.

## 1. Settle the scope

- One topic, one guide. "SQS" is a topic. "AWS" or "generative AI" is an area.
- Distinguish a **standalone topic guide** from a **book chapter**. A standalone guide must be understandable on its own. A chapter in an established book should build on concepts already taught, follow that book's learning sequence and avoid re-teaching earlier material unnecessarily. Do not impose standalone-guide structure on a chapter-based book.
- If the user names an area, suggest a short list of topics in learning order, say which one comes first and why, and write that one. Don't write a survey.
- If the topic is clear, start without questions. State your reading of it in one sentence.
- Leave neighbouring topics to their own files. Explain just enough of them to be understood here, and link to the other guide if it exists.

### Curriculum boundaries

Each guide is a book of its own inside a larger library, and each belongs to one subject, such as System Design, AWS, .NET or SQL. If the repository has a `CURRICULUM.md`, read it first. It shows the topics by subject, which ones to read first, what each one covers, and the home of shared concepts. If it's missing, or your topic isn't in it, decide with the rules below and go on.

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
2. Otherwise clone `https://github.com/devraj102/engineering-interview-guides`. It uses the SHA-256 object format, so an ordinary clone is fine, but don't re-initialise it.
3. If neither has the async and await guide or the build script, tell the user what is missing and go on with the instructions here.

Check which guides already exist, and whether the folder of this topic already holds an interview book. If it does, use the same everyday picture, the same terms and the same tested examples, so that a reader can move between the two. If you find a mistake in that book, tell the user, and correct it there as well when the task covers it.

Reuse a running example or an established term where it fits, and don't contradict an earlier guide without saying so.

**Before you change anything, run `git status` and `git diff`.** Note which files already have changes. They belong to the user: never overwrite, discard, stash or reformat them. If you must edit such a file, add your part and keep theirs. If the two can't live together, ask.

## 3. Research, then run, then write

The order matters. Prose written before the experiments tends to describe what should happen, and reality is often different in exactly the places worth teaching.

**Research.** Prefer sources in this order: official documentation, standards and specifications, official source code, your own reproducible experiments, then reputable articles as a supplement. Use the source code when internals matter. Check the current version, limits, defaults and prices, because many articles repeat old ones. Note what each page supports, so that you can link it beside the claim. Look for behaviour that changed recently.

**Check the coverage.** Before you write the outline, compare your list of concepts with at least three known sources for the topic, such as the official documentation, a well-known book or course, and the questions that people ask about it on the web. Real interview questions are useful for this too, because they show where understanding usually ends. Write down what they cover and you don't, and decide for each point: a chapter, a paragraph, or left out with a reason. **Topics that the user names are examples, and never the complete list.** The owner had to say this in December 2026, when the system design guide covered their own examples and little else.

Then look at `CURRICULUM.md`. If a missing concept has its own guide there, finished or planned, give it two or three lines at most. A comparison with other sources finds what is missing in this topic. It isn't a reason to bring in the neighbouring topics.

**Run.** Build small programs for every experiment and every example whose result you print. Save the real output, and insert code and output into the document with a script, so nothing is retyped. Watch for surprises. In the async and await guide, the best teaching moments came from results nobody expected.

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
- **Follow one example with real values** through every step. In a chapter about consistent hashing: the helmet has the number 92, it walks past 99, and it meets server B at 28.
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
- Don't interrupt an explanation with dense tables of rules. They belong in the last chapter, "The rules at a glance".
- The text goes from the first idea to decisions about a whole system without labelling sections "beginner" or "advanced".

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

Never introduce a part that nothing in the story needs yet. Keep the numbers consistent from the first chapter to the last, and calculate them with a program. Show the picture of the system again when it changes, with the new part marked. The rules come together at the end. If two planned guides are halves of one story, write one guide.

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

**Choose one everyday picture for the whole guide,** one that explains many of its rules, and stay with it. For async and await, it was a restaurant: the waiter is a thread, the kitchen is the database, the order slip is a task. For scopes, it was a notebook with two pages: "already created here" and "to clean up". Introduce it with the first problem, show in a table what stands for what, and come back to it whenever a new rule appears.

Test the picture against repetition, concurrency and failure first. Never let one thing in it stand for two opposite things: a "door" where waiters stand around and a "door" where nobody stands around confused a reader. If it suggests something false, change it, or say where it stops being true. If no good picture exists, explain the mechanism directly.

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

Use this order as a starting point. Change it when the topic teaches better another way. Parts 1 to 12 are possibilities and not mandatory chapters. Include one only when it adds to the reader's understanding or practical ability.

1. Why this exists: the problem, before the solution
2. The first small solution, by hand, where that helps
3. The real tool or concept, and what happens when you use it
4. The distinctions and terms the reader needs at this point
5. Core behaviour, demonstrated through a small number of useful experiments
6. Important failures and how to reason about them: twice, at the same time, halfway, too slow
7. Everyday use: relevant features, each with purpose, basic use and limits
8. Resources, cost, security or operations, whichever matters for this topic
9. How it works inside, when the reader has questions that only this answers
10. Testing it, when that needs its own techniques
11. Problems from production, when the topic has meaningful ones
12. Decisions about design: borders, trade-offs, moving an old system, rules for a team, and when not to use it
13. Answers to the check questions
14. The rules at a glance
15. Sources

Do not add a section merely to satisfy this list. Avoid repeating an explanation just to create another section.

At the top: `# Title`, an italic subtitle, `Last updated: <date>`, a short introduction that says what the reader needs to know already and which versions the guide describes, and `<!-- toc --><!-- /toc -->`. After it comes a short chapter "How to read this guide". It presents the picture and the running example, explains the boxes and the check questions, and says how sure the different kinds of statements are.

**A chapter** usually goes like this:

1. The problem that the last chapter left open, in the everyday picture or in the running example.
2. The smallest program that shows it, a question that asks the reader to predict the result, and the real output.
3. What happened, step by step: who does what, and when.
4. The name and the exact definition.
5. The details, the limits and the price. When is the simpler way better?
6. **Remember:** one or two sentences to keep.
7. Two or three questions under "Check your understanding".

### Navigation

The table of contents stands directly after the introduction. A reader should reach any part of the guide from it in one click.

- The build fills it from the headings: every chapter, plus the `###` headings that start with a word listed in `books.json` (section 8). Choose words that bring in the useful subsections: experiments and production problems. Leave out the ones that repeat, such as "Check your understanding".
- Two levels are enough. If the printed list becomes hard to read, move some words from `contents` to `online`.
- Name the chapters so that a reader recognises them at once: "Problems from production", "Answers", "The rules at a glance".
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

End each major teaching chapter with `### Check your understanding` and two to four questions. Chapters that only introduce the guide, list problems, or collect answers or rules don't need one.

- Test reasoning with a small scenario: "The worker crashes after charging the card and before deleting the message. What does the customer see?" Don't ask for a definition or a number.
- Aim at the mistake that a reader of this chapter is most likely to make.
- Use only what has been taught so far.
- Don't repeat a question from an experiment in the same chapter.

Write each as its own paragraph that starts with `**Check yourself 5.**`, and number them through the whole guide together with those in the experiments. The introduction links to the answers chapter. There, group the answers by chapter, keep the same numbers, and give the result first and then **why**, in terms of the mechanism. If a wrong answer is tempting, say what makes it wrong.

### Production problems

Write each as someone would meet it: **What you see** (the symptom), **The code** or setup, **What happens**, **How to confirm it**, **The fix**, **The trade-off**. End the chapter with a table from symptom to likely cause. Refer to experiments instead of repeating them.

### Answers

Answers let readers test themselves, so they stand in a chapter of their own, apart from the check questions. Give the result first and then the reason. If the question asks "which", name all of them, and check the answer by running the code where that is possible.

### The rules at a glance

The last chapter before Sources helps a reader who has read the guide and needs a rule again, perhaps in the middle of a working day. Keep it short: the map of the topic as a picture, a table with each rule, its reason and its chapter, the things that are easily mixed up, and a few cases of "What happens if ...?".

- **Every rule links to the chapter that explains it.** Name the chapter number in the link text, because paper has no links.
- **A shortened statement keeps its condition.** "Validation finds captive dependencies" is wrong without "on by default only in Development" and what it misses. If the condition doesn't fit, leave the statement out.
- **Nothing new appears here.** Every claim and every name is already explained in a chapter. When a chapter changes, change its line here too.

### Sources

Links to the pages you used, then three honest paragraphs: how the experiments were run, what wasn't run, and what is opinion. State that the guide was written with the help of Claude, an AI assistant.

## 6. Style

These are the rules for sentences and layout. The voice and the order of an explanation are in section 4.

- Write clear, natural, standard technical English, the way experienced engineers explain things to colleagues. Use normal verbs and terms (avoid awkward literal phrasing like "for ever", "rubs everything out", or "stands still"). Short and medium-length sentences, common words, active voice.
- Ask the reader a question where it makes them think. A question before every paragraph becomes a habit, and tires them.
- Avoid too many headings, and paragraphs of a single sentence one after another. Connected thoughts belong together.
- No generic openings ("In today's modern software development world") and no generic endings ("This is a very important concept").
- Be sparing with stock phrases: "Let's dive into", "It is important to note that", "In simple terms", "As we can see", "At its core", "In the world of software development".
- Explain a term where it first appears. Write the full name first, then the short form in brackets.
- Use prose for explanations and cause-and-effect. Use **bullet points** for steps, rules, pros/cons, and multi-item reasons, and **tables** for side-by-side comparisons. Never bury a list of 3+ distinct items inside a single run-on paragraph.
- Say what a comparison is for before showing the table.
- Use analogies only when they genuinely clarify a concept. Don't force a new metaphor into every chapter or make readers translate everyday props back into standard technical terms.
- Avoid dogma. Show when the usual rule is wrong. "A singleton that holds a transient service isn't always a bug" taught more than the rule.
- No em dashes, no filler, no praise of the topic. Don't explain the same thing again in other words. A short reminder at the end of a long section is fine.
- Length follows the learning objective and complexity of the topic, and there is no number of pages to reach or to stay below. Cover what the reader needs to understand the subject within its scope; do not cut necessary context or add material just to make the guide longer.
- Never copy text from other guides or books. Learn from their structure and credit them.

## 7. Diagrams

Use one wherever order, time, ownership or borders matter. Give every diagram an italic caption on the next line that says what to notice.

- **Mermaid** for sequences and flows, written directly in the Markdown. GitHub and the builder both draw it.
  - `#` starts a special code, so write `#35;1` to show `#1`.
  - Prefer `Note over X: ...` to a message from X to itself, because the text stays readable.
  - Keep flowcharts top-down with few boxes and short text, or they become too small in print.
- **SVG** in an `images` folder beside the guide for timelines and layouts Mermaid can't draw well. White background, Inter font, dark blue `#1f4e79` for the important part, red `#b3261e` for danger, grey for the rest.

## 8. Files

Each topic has one folder, and its two books stand side by side in it:

```text
topics/<area>/<topic>/
  <topic>.md                      the learning guide, from this skill
  <topic>-interview.md            the interview book, from interview-ready, if it exists
  images/                         the pictures of both
  examples/                       long programs, if there are any
  <Name>-Guide.pdf                for example Async-Await-Guide.pdf
  <Name>-Interview-Book.pdf       for example Async-Await-Interview-Book.pdf
```

The guides in an older layout were deleted in December 2026, and only Git still has them. Don't restore one or use it as a model unless the owner asks. When you move or rename a file, use `git mv`, and correct every link to it: search the whole repository for its file name.

Add the guide to `books.json`:

```json
{ "file": "topics/dotnet/async-await/async-await.md", "pdf": "topics/dotnet/async-await/Async-Await-Guide.pdf",
  "contents": ["Experiment", "Problem"], "compact": true, "layout": "interview" }
```

`contents` limits the contents list to the chapters plus the `###` headings that start with one of these words. An optional second list, `online`, adds headings only in the Markdown file. `compact` and `layout` give the guide the same look as the interview book beside it. File names must be unique across areas, because the build selects a guide by its file name.

**Let a script insert the programs and their results.** Write `@@code path@@` or `@@out path@@` on a line of its own, and run `npm run interview -- topics/<area>/<topic>/<topic>.md csharp`, with the language of the programs. It copies the files into the text. Then nothing is retyped.

Add a row to the README under the heading for its area, and create that heading if it's new. Link the guide, its PDF and, if there is one, the interview book. Don't write a number of pages. When an area has several topics, list them in learning order.

## 9. Review before the PDF

A guide is delivered only after all of these reviews. The user doesn't have to ask for them, and they are never skipped to save time. Review the finished Markdown first, and create the PDF afterwards. Otherwise, every correction means building and checking the pages again. The order matters: if a step is done too late, its corrections can undo the work of the steps before it.

1. **Coverage:** is something missing that the reader needs at work?
2. **Technical review:** is everything true, and does the code work?
3. **The learner's review:** can somebody who is new to the topic learn it from this text alone?
4. **Natural language:** does it read as if a person had written it?
5. **Grammar, and a last check of the meaning.**

Keep a short record in `review.md` beside the experiments: for each review, what was found, what was changed, and what was left as it is and why. It is a working file, not a part of the guide. If one of the five is missing in the record, the guide isn't ready.

### Coverage

Go back to the list from section 3 and compare it with the finished text. If an older version of the guide or an interview book exists, compare with it, too. Every point ends in one of two ways: the guide teaches it, or the record says why it doesn't belong. "It was forgotten" is a gap to close.

### Technical review

First read the guide yourself, as an experienced developer: Is it precise, and is the behaviour at run time correct? Does a simplification mislead? Take every number, version, default and "always": is there a source or a run behind it, and a link close to it? Is a local result presented as a general rule? Does the text still describe the output that is printed?

**Look at each explanation of a measurement with suspicion.** Does the mechanism in the text really produce these numbers? In the async guide, the first explanation of the main experiment sounded right and was only half of the truth. A reviewer calculated that the numbers didn't fit, and one more run with counters inside the server showed the missing part.

**Check the code by running it.** Build and run every program again from the saved files, and compare the output with the guide. Compile the shorter pieces, too. Code that is wrong on purpose must fail in the way the text describes. Look at it as a senior reviewer would: names, disposal, cancellation, error handling, security. Readers copy it, so an example must not break a rule that another chapter teaches.

Then let someone with fresh eyes look at it. This skill asks for these reviewers, so start them without waiting for the user:

- `technical-document-reviewer` from `.claude/agents`, for facts, code, experiments and explanations. Give it the folder with the programs and results. Tell it: "This is a pure learning guide made with `skills/topic-guide-writer/SKILL.md`. It has no interview chapter by the owner's decision, and the chapter 'The rules at a glance' takes the place of Brush up."
- A general agent for the learner's review below. Start both at the same time.

Don't use `interview-readiness-reviewer` for a learning guide. It belongs to the interview books.

The agents can't run Git. For a change to an existing guide, save the diff in `build/preview/`, which Git ignores, and give them the path. Don't tell them what you expect them to find. Check each finding yourself, at its source or by running the code, because a reviewer can be wrong. Correct what is confirmed, and close the gaps. After corrections that change what the guide teaches, ask once more about those passages only. The review is finished when no confirmed mistake is left. Suggestions of taste may stay open.

If the agents aren't available, do the reviews yourself in separate readings, and tell the user that no independent review took place.

### The learner's review

Give a general agent the role of the reader: a working developer whose first language isn't English, who doesn't know the topic and learns from the printed guide alone. It reads from start to end, changes nothing, and reports:

- a term that is used before it's explained, and a place where "why?" or "how?" stays open between two sentences
- a sentence that has to be read twice, and a place where the picture misleads
- a check question that the text so far can't answer, or an answer that doesn't explain why
- a chapter after which the reader couldn't draw the concept, explain it aloud, or answer "why not the simpler way?"
- what is missing or contradicts the interview book of the same topic, if there is one

### Natural language

Do this after the technical and the learner's review, because their corrections add new sentences that need the same care. Save a copy of the text first. Then read the whole guide from start to end, and remove the habits from section 4, "Remove what sounds machine-written". Look for explanations that can be simpler, and for things that are said twice. Don't add new facts here.

### Grammar and meaning

Read the whole guide once more, only for the language: grammar, spelling, articles, singular and plural, tense, punctuation, missing or doubled words, and one spelling of each term. Include headings, tables, texts in pictures and code comments. If agents are available, let a fresh one do this reading as well, with the task "report only mistakes in grammar and spelling, with line and correction, and no suggestions of style".

A small change of language can change the meaning. "Usually" gets lost, a condition disappears, or two joined sentences suddenly claim a cause. So compare the text with the saved copy:

```bash
npm run interview:check -- topics/<area>/<topic>/<topic>.md path/to/the/copy.md
```

The script reports changed numbers, links, code and outputs, doubled words, wide code lines and empty table cells. Explain or correct every line it reports. Read the changed sentences yourself, too, and look twice at "always", "never", "only", "because" and "can". Build the PDF only when nothing is left.

## 10. Build the PDF

Build with `npm install` once, then `npm run build -- <topic>`. The topic is the file name without `.md`.

Then run `npm run preview -- <topic>`, which saves the pages as pictures in `build/preview/<topic>`. For larger pictures, name the pages: `npm run preview -- <topic> 12-15`. **Look at every page** and fix:

- pages with only a few lines, by tightening the text before them (every `##` starts a new page)
- code lines that wrap: aim for 84 characters or fewer, comments included
- code blocks taller than about half a page, which push everything else away: split them where the explanation has a natural pause
- a label or sentence separated from its code or output
- diagrams that are too small, or with text over the lines
- a contents list that runs over by a line or two

The reviewers couldn't see the pages, so this check is yours. Fixes here should only move or shorten the text. If one changes what the guide teaches, let the technical reviewer read that part again.

Build the target guide first. Run the full repository build when the build system, shared components, metadata or other cross-guide dependencies have changed, or when the user asks for it. A full build may rewrite other PDFs: inspect the resulting diff and preserve all pre-existing user changes. Do not use unchanged page counts as a substitute for checking build success. Report only builds that you really ran.

## 11. Deliver

Before you deliver, look at `review.md`: all reviews are done, and no confirmed mistake or gap is open. If the text changed after the last build, build again.

- Read the complete diff, and run `git status` again. Only the files this guide needs may have changed: the guide, its pictures, its PDF, `books.json`, the README, its entry in `CURRICULUM.md`, and the status table in `CLAUDE.md`. A full build also rewrites the other PDFs. If their guides didn't change, don't include them, but never undo a change that was there before you started.
- Don't fix unrelated problems on the way. Report them separately.
- Write the files into the user's folder if the computer is linked. Check first that the files there haven't changed since you read them, and never overwrite the user's own edits. Send the PDF in the chat as well.
- Leave `private/` alone. It holds personal notes and must never be published.
- The user pushes to GitHub. Give the `git add`, `git commit` and `git push` commands with a fitting message, name the files in `git add` instead of using `.`, and mention that this will publish the guide.
- Keep the final message short: what the guide teaches, the surprises from the experiments, what the reviews found and corrected, what couldn't be tested, and any mistake found in an earlier guide. If there is no interview book for this topic yet, say in one sentence that it can be made with "make me interview ready for <topic>".