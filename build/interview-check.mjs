// Looks for mistakes in an interview book that a script can find, and compares it with an earlier copy.
//   npm run interview:check -- topics/<area>/<topic>-interview.md [earlier-copy.md]
import { readFile } from 'node:fs/promises';

const [file, earlier] = process.argv.slice(2);
if (!file) {
  console.error('Usage: npm run interview:check -- <book.md> [earlier-copy.md]');
  process.exit(1);
}

const read = async path => (await readFile(path, 'utf8')).replace(/\r\n/g, '\n');
const findings = [];

const split = text => {
  const prose = [], code = [];
  let block = null;
  text.split('\n').forEach((line, index) => {
    if (line.startsWith('```')) {
      if (block) code.push(block.join('\n'));
      block = block ? null : [];
    } else if (block) block.push(line);
    else prose.push({ line, number: index + 1 });
    if (block && line.length > 88) findings.push(`line ${index + 1}: code is ${line.length} characters wide, and 88 fit`);
  });
  return { prose, code };
};

const text = await read(file);
const { prose, code } = split(text);

let question = null;
const closeQuestion = () => {
  if (question && !question.answered) findings.push(`line ${question.number}: no answer to say aloud for "${question.title}"`);
  question = null;
};
for (const [index, { line, number }] of prose.entries()) {
  if (/^#{1,3} /.test(line)) {
    closeQuestion();
    const title = line.match(/^### (\d+\. .*)/)?.[1];
    if (title) question = { title, number, answered: false };
  }
  if (question && line.startsWith('**Say this')) question.answered = true;
  const plain = line.replace(/`[^`]*`/g, '`');
  const doubled = plain.match(/\b([a-z]+) \1\b/i);
  if (doubled) findings.push(`line ${number}: doubled word "${doubled[0]}"`);
  if (plain.includes('—')) findings.push(`line ${number}: em dash`);
  const header = /^\|[ :|-]+\|$/.test(prose[index + 1]?.line ?? '');   // a table may have an empty corner
  if (!header && /^\|.*\|\s*$/.test(line) && /\|\s*\|/.test(line)) findings.push(`line ${number}: empty table cell`);
  if (/^(\?\?|\?>) |^@@(code|out) /.test(line)) findings.push(`line ${number}: run "npm run interview" first`);
}
closeQuestion();

if (earlier) {
  const saved = findings.length;
  const old = split(await read(earlier));
  findings.length = saved;
  const facts = part => {
    const words = part.prose.map(p => p.line).join('\n');
    return {
      number: words.match(/\d+(?:[.,:]\d+)*/g) ?? [],
      link: words.match(/\]\([^)\s]+\)/g) ?? [],
      heading: words.match(/^#{1,6} .*$/gm) ?? [],
      'code or output': part.code,
    };
  };
  const before = facts(old), after = facts({ prose, code });
  const missing = (from, other) => {
    const rest = [...other];
    return from.filter(item => {
      const at = rest.indexOf(item);
      if (at >= 0) rest.splice(at, 1);
      return at < 0;
    });
  };
  const short = item => JSON.stringify(item.length > 90 ? `${item.slice(0, 90)}...` : item);
  for (const kind of Object.keys(before)) {
    for (const item of missing(before[kind], after[kind])) findings.push(`${kind} removed: ${short(item)}`);
    for (const item of missing(after[kind], before[kind])) findings.push(`${kind} added: ${short(item)}`);
  }
}

console.log(findings.length ? findings.join('\n') : 'Nothing found');
console.log(`${file}: ${findings.length} to look at`);
