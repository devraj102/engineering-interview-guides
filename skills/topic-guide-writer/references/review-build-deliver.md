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
