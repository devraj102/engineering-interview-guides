// Numbers the questions of an interview book and rebuilds its list of all questions.
// Usage: npm run interview -- topics/dotnet/async-await/async-await-interview.md
//        npm run interview -- <book.md> csharp      (language of the inserted programs)
//
// In the Markdown file, a line can start with
//   ??  a new question, which becomes a numbered heading
//   ??* the same for a main question, which also gets boxes for the reviews
//   ?>  a follow-up of the question above it
// A line of its own can hold
//   @@code path@@   a program, copied from the file
//   @@out path@@    the saved output of a program
// The list is written between <!-- questions --> and <!-- /questions -->.
// The main questions alone can stand between <!-- main --> and <!-- /main -->, for a page to try first.
// Each question links to its answer, and the build adds the page number in print.
// Running it again is safe: it renumbers the questions and refreshes the list.
import fs from 'node:fs';

const [file, language = 'text'] = process.argv.slice(2);
if (!file) {
  console.error('Which book? Example: npm run interview -- topics/dotnet/async-await/async-await-interview.md');
  process.exit(1);
}

const read = path => fs.readFileSync(path, 'utf8').replace(/\r\n/g, '\n');
const mark = '*Main question. Reviewed: ☐ day 1 ☐ day 3 ☐ day 7*';
// Same rule GitHub uses for heading links
const slugify = s => s.replace(/&lt;/g, '').replace(/[`*]/g, '').trim().toLowerCase().replace(/[^\p{L}\p{N}\s_-]/gu, '').replace(/\s/g, '-');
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
  const asked = line.match(/^(?:\?\?\*? |### \d+\. )(.+)$/);
  if (asked) {
    if (!chapters.length) throw new Error(`A question stands before the first chapter: ${asked[1]}`);
    question = { number: ++count, text: asked[1], next: [], main: line.startsWith('??*') };
    chapters.at(-1).questions.push(question);
    return `### ${question.number}. ${question.text}${question.main ? `\n\n${mark}` : ''}`;
  }
  if (question && line.startsWith('*Main question')) question.main = true;
  if (line.startsWith('### ')) question = null;
  const next = line.match(/^\?> (.+)$/) ?? line.match(/^\*\*"(.+)"\*\*$/);
  if (next) {
    if (question) question.next.push(next[1]);
    else if (line.startsWith('?> ')) throw new Error(`A follow-up has no question: ${next[1]}`);
    return `**"${next[1]}"**`;
  }
  return line;
});

const all = chapters.flatMap(c => c.questions);
const anyMain = all.some(q => q.main);
const link = q => `[${q.number}. ${q.text}](#${slugify(`${q.number}. ${q.text}`)})`;
const list = chapters.filter(c => c.questions.length).map(c => [
  `#### ${c.title}`,
  ...c.questions.map(q => `${q.main ? '★ ' : ''}**${anyMain ? link(q) : `${q.number}. ${q.text}`}**${q.next.length ? ` <br>${q.next.join(' · ')}` : ''}`),
].join('\n\n')).join('\n\n');
const mainList = all.filter(q => q.main).map(q => `- ${link(q)} <br>☐ easy ☐ unsure ☐ stuck`).join('\n');

const fill = (text, name, body) => {
  const place = new RegExp(`<!-- ${name} -->[\\s\\S]*?<!-- /${name} -->`);
  return place.test(text) ? text.replace(place, () => `<!-- ${name} -->\n\n${body}\n\n<!-- /${name} -->`) : null;
};
let text = lines.join('\n');
// A learning guide has no numbered questions, and only uses the inserted programs.
if (count) {
  text = fill(text, 'questions', list);
  if (text === null) throw new Error('The markers <!-- questions --> and <!-- /questions --> are missing.');
  text = fill(text, 'main', mainList) ?? text;
}
fs.writeFileSync(file, text);

const nexts = all.reduce((sum, q) => sum + q.next.length, 0);
console.log(`${file}: ${count} questions, ${nexts} follow-ups${anyMain ? `, ${all.filter(q => q.main).length} main questions` : ''}`);
