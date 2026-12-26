## 5. Review before the PDF

A book is delivered only after all of these reviews. The user doesn't have to ask for them, and they are never skipped to save time. Do them on the finished Markdown and in this order, because each one can undo the work of a later one:

1. **Coverage:** is a topic missing?
2. **Technical and interview review:** is everything true, does the code work, and do the answers survive "why?"
3. **Natural language:** does it read as if a person had written it?
4. **Grammar, and a last check of the meaning:** is every sentence correct, and has nothing changed by accident?

Keep a short record in `review.md` beside the experiments: for each review, what was found, what was changed, and what was left as it is and why. It is a working file, not a part of the book. If one of the four is missing in the record, the book isn't ready.

### Coverage

Go through every group of collected questions, and not only the frequent ones. Write down for each group which numbered question or chapter answers it. Then compare the book with a second list that doesn't come from the questions: the contents of the official documentation, and what is new in the current version. Interview lists copy each other, so they can all miss the same thing.

Every group and every main part of the documentation ends in one of two ways: the book answers it, or the record says why it doesn't belong. "It was forgotten" is a gap to close. Say in the book's Sources what was left out on purpose.

### Technical and interview review

First read the text yourself, from three sides:

- **The interviewer:** for each question, ask "why?" once more after the last answer. Would the reader survive it? If the concept is too thin for that, add to the explanation in the chapter.
- **The expert:** is every claim true, with its condition? Does each number in the text match the saved output or a source? Do the short answers say the same as the chapters?
- **The reader:** can I explain the concept without the book after this chapter? Is any term used before it was explained?

**Check the code by running it.** Build and run every program again from the saved files, and compare the output with the book. Compile the shorter pieces too where that is possible, including the corrected code in the code review. Code that is wrong on purpose must fail in the way the text describes. Look at the code as a senior reviewer would: names, disposal, cancellation, error handling, security, and habits that an interviewer would criticise. If a piece leaves something out to stay short, say so beside it.

Then let someone with fresh eyes look at it. This skill asks for these reviewers, so start them without waiting for the user. In the repository, they are two agents in `.claude/agents`. Start both at the same time:

- `technical-document-reviewer` for facts, code and explanations. Give it the folder with the programs and their results, too.
- `interview-readiness-reviewer` for the questions, the answers and the follow-ups.

They were written for the learning guides, so tell both:

> This is an interview book, made with `skills/interview-ready/SKILL.md`. Read its section 4 for the intended parts. The chapters contain the teaching and the interview questions together. "The last day before the interview" takes the place of Brush up. A finished answer to say aloud is wanted here, and a missing Brush up, answer chapter or teaching pattern of the guides is not a finding.

Check each finding yourself, at its source or by running the code, because a reviewer can be wrong. Correct what is confirmed, and close the gaps. After corrections that change what the book teaches, ask once more about those passages only. This review is finished when no confirmed mistake and no gap is left. Suggestions of taste may stay open.

If the two agents aren't available, give the same two tasks to general agents. If there are no agents at all, do both reviews yourself in a separate reading, and tell the user that no independent review took place.

### Natural language

Save a copy of the text first, so that you can compare it later. Then read the whole book from start to end, best sentence by sentence as if you read it aloud, and remove the habits that make a text sound like a machine. The list is adapted from [humanizer](https://github.com/blader/humanizer):

| Habit | What to do |
| --- | --- |
| Many very short sentences in a row | Join those that belong together with "because", "when" or "although" |
| "X, and not Y", when nobody would think Y | Say only X |
| A sentence that only announces the next one | Start with the point |
| A last sentence that repeats the paragraph | Remove it |
| Three items because three sounds complete | Keep those that say something different |
| Drama, praise and big words | Say what happens, in simple words |

One case is fine, and a habit is the problem. An answer to say aloud must sound like a person talking to a colleague, so test it by speaking it. Don't add new facts, jokes or personal stories here, and don't make a sentence so long that it must be read twice.

### Grammar and meaning

Read the whole book once more, only for the language: grammar, spelling, articles, singular and plural, tense, punctuation, missing or doubled words, and one spelling of each term. Read the headings, tables, picture texts, code comments and the question list, too. If agents are available, let a fresh one do this reading as well, with the task "report only mistakes in grammar and spelling, with line and correction, and no suggestions of style". Repeat the reading for the passages you correct, until it finds nothing.

Then compare with the saved copy:

```bash
npm run interview:check -- topics/<area>/<topic>/<topic>-interview.md path/to/the/copy.md
```

The script reports changed numbers, links, code and outputs, and also marks doubled words, wide code lines, empty table cells and questions without an answer to say aloud. Explain or correct every line it reports. Read the changed sentences yourself, too: "usually" gets lost easily, and two joined sentences can suddenly claim a cause.

## 6. Build the PDF

Use the builder of the repository `https://github.com/devraj102/engineering-interview-guides`. It turns Markdown into an A4 book with cover, contents and page numbers.

- **In the user's own folder,** for example in VS Code: write the book into the folder as described below, and don't commit it. Run `git status` first, and never overwrite changes that are already there. Keep the programs, their outputs and the question counts in `private/experiments/<topic>-interview/`, which Git ignores.
- **Anywhere else:** work in a temporary clone.

The build needs Node.js 22 or later, and Microsoft Edge or Google Chrome. It works on Windows, macOS and Linux. If Node.js or a tool for the examples is missing on the user's computer, ask before you install it. If you can't reach the repository, build the same layout as HTML, print it with a headless browser, and say so.

The first lines of the Markdown file look like this, with today's date:

```markdown
# Topic Name

*The interview book: the questions that are really asked, and the "why?" that comes after them*

Last updated: 25 December 2026

A short introduction.

<!-- toc -->

<!-- /toc -->
```

What the builder knows:

| In the Markdown | In print |
| --- | --- |
| `## Chapter` | Starts on a new page |
| `**Say this:** ...` and `**Remember:** ...` | A coloured box |
| `**"A follow-up?"**` alone in its paragraph | A follow-up heading |
| `**Predict.** ...` | A dashed box |
| An output in a `text` code block | Shown as program output |
| A picture, then an italic line | A figure with its caption |
| `##` heading `Sources` | Prints the address of each link |

Keep a follow-up question alone in its paragraph, and the answer in the next one. Write `&lt;` for `<` in a question. Keep code lines within 84 characters, and don't leave a table cell empty. Draw pictures as SVG with a white background and the Inter font, with dark blue `#1f4e79` for the important part and red `#b3261e` for danger. In two SVG files of one book, never use the same marker `id`.

Save the book as `topics/<area>/<topic>/<topic>-interview.md`, with its pictures in `images/` beside it. The learning guide of the same topic, from `topic-guide-writer`, has its place in the same folder. Give the pictures names that no other guide uses. If the repository has a `CURRICULUM.md`, read what the topic covers there and which concepts have their home in another book. When the book is finished, set its status in that file, link it there, and add it to the README.

**Numbers and the question list come from a script,** so that they always match. Write these lines, each on its own:

| Line | What the script makes of it |
| --- | --- |
| `?? A question?` | A numbered question heading |
| `??* A question?` | The same for a main question, with a star and boxes for the reviews after 1, 3 and 7 days |
| `?> A follow-up?` | A follow-up of the question above |
| `@@code path@@` | The program in this file |
| `@@out path@@` | The saved output in this file |
| `<!-- questions -->` and `<!-- /questions -->` | The list of all questions, between the two markers. If the book has main questions, each one links to its answer, and the PDF shows its page |
| `<!-- main -->` and `<!-- /main -->` | The main questions only, each with boxes for easy, unsure and stuck |

Then run it with the language of the programs:

```bash
npm run interview -- topics/<area>/<topic>/<topic>-interview.md csharp
```

It changes the file itself. After a later change, run it again: it renumbers the questions and refreshes the list.

Add an entry like this one to the `books` list in `books.json`. The digits bring the numbered questions into the contents list, and `layout` gives the book its approved look:

```json
{ "file": "topics/dotnet/async-await/async-await-interview.md", "pdf": "topics/dotnet/async-await/Async-Await-Interview-Book.pdf", "contents": ["1", "2", "3", "4", "5", "6", "7", "8", "9"], "compact": true, "layout": "interview" }
```

Then run `npm install` once, `npm run build -- <topic>-interview` and `npm run preview -- <topic>-interview`. The pictures of the pages are in `build/preview/`. **Look at every page** and correct:

- a page with only a few lines, and a code block that pushes a large gap in front of it
- code that wraps, or is separated from the sentence that introduces it
- text that is suddenly bold over several paragraphs, which means that a follow-up question isn't alone in its paragraph
- pictures with text over lines, or too small to read
- a contents list that runs over by a line or two

**Compare the pages with the approved book** `topics/dotnet/async-await/Async-Await-Interview-Book.pdf`: the cover and contents, the boxes, the question and follow-up headings, the pictures, the last-day part, the question list and the sources. The new book must look and read as if it belonged to the same series.

Tighten the wording to fix the layout. Don't drop an explanation that the reader needs for a follow-up.

## 7. Deliver

Before you deliver, look at `review.md`: all four reviews are done, and no confirmed mistake or gap is open. If the text changed after the last build, build again.

- Give the user the PDF, or its path when you work in their folder. Outside their folder, keep the Markdown, the pictures, the programs, their outputs and the question counts beside it, so that the book can be updated later. In a project, that is a folder of its own among the project files.
- In the repository, add a row to "Interview books" in the README.
- Don't commit or push unless the user asks. The repository is public, so say what would become public, and wait for a yes. Never use or quote anything from its `private/` folder.
- Keep the message short: the book is ready, how many sources and questions were read, what came up most, what the reviews found and corrected, what couldn't be tested, and where to start if time is short.
