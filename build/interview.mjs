// Numbers the questions of an interview book and rebuilds its list of all questions.
// Usage: npm run interview -- topics/dotnet/async-await/async-await-interview.md
//        npm run interview -- <book.md> csharp      (language of the inserted programs)
//
// In the Markdown file, a line can start with
//   ??  a new question, which becomes a numbered heading
//   ?>  a follow-up of the question above it
// A line of its own can hold
//   @@code path@@   a program, copied from the file
//   @@out path@@    the saved output of a program
// The list is written between <!-- questions --> and <!-- /questions -->.
// Running it again is safe: it renumbers the questions and refreshes the list.
import fs from 'node:fs';

const [file, language = 'text'] = process.argv.slice(2);
if (!file) {
  console.error('Which book? Example: npm run interview -- topics/dotnet/async-await/async-await-interview.md');
  process.exit(1);
}

const read = path => fs.readFileSync(path, 'utf8').replace(/\r\n/g, '\n');
const chapters = [];
let question = null;
let count = 0;
let inCode = false;

const lines = read(file).split('\n').map(line => {
  if (line.startsWith('```')) inCode = !inCode;
  if (inCode) return line;

  const insert = line.match(/^@@(code|out) (.+)@@$/);
  if (insert) {
    const text = read(insert[2]).replace(/^\n+|\s+$/g, '');
    return `\`\`\`${insert[1] === 'code' ? language : 'text'}\n${text}\n\`\`\``;
  }
  if (line.startsWith('## ')) {
    chapters.push({ title: line.slice(3), questions: [] });
    question = null;
    return line;
  }
  const asked = line.match(/^(?:\?\? |### \d+\. )(.+)$/);
  if (asked) {
    if (!chapters.length) throw new Error(`A question stands before the first chapter: ${asked[1]}`);
    question = { number: ++count, text: asked[1], next: [] };
    chapters.at(-1).questions.push(question);
    return `### ${question.number}. ${question.text}`;
  }
  if (line.startsWith('### ')) question = null;
  const next = line.match(/^\?> (.+)$/) ?? line.match(/^\*\*"(.+)"\*\*$/);
  if (next) {
    if (question) question.next.push(next[1]);
    else if (line.startsWith('?> ')) throw new Error(`A follow-up has no question: ${next[1]}`);
    return `**"${next[1]}"**`;
  }
  return line;
});

const list = chapters.filter(c => c.questions.length).map(c => [
  `#### ${c.title}`,
  ...c.questions.map(q => `**${q.number}. ${q.text}**${q.next.length ? ` <br>${q.next.join(' · ')}` : ''}`),
].join('\n\n')).join('\n\n');

const place = /<!-- questions -->[\s\S]*?<!-- \/questions -->/;
const text = lines.join('\n');
// A learning guide has no numbered questions, and only uses the inserted programs.
if (count && !place.test(text)) throw new Error('The markers <!-- questions --> and <!-- /questions --> are missing.');
fs.writeFileSync(file, count ? text.replace(place, () => `<!-- questions -->\n\n${list}\n\n<!-- /questions -->`) : text);

const nexts = chapters.flatMap(c => c.questions).reduce((sum, q) => sum + q.next.length, 0);
console.log(`${file}: ${count} questions, ${nexts} follow-ups`);
