// Turns every guide listed in books.json into a printable A4 book.
// Usage: npm run build            (all guides)
//        npm run build -- ef-core (one guide)
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath, pathToFileURL } from 'node:url';
import MarkdownIt from 'markdown-it';
import anchor from 'markdown-it-anchor';
import hljs from 'highlight.js';
import puppeteer from 'puppeteer-core';
import { getDocument } from 'pdfjs-dist/legacy/build/pdf.mjs';
import { findBrowser } from './browser.mjs';

const require = createRequire(import.meta.url);
const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.dirname(here);
const config = JSON.parse(fs.readFileSync(path.join(root, 'books.json'), 'utf8'));

const escape = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
// Same rule GitHub uses for heading links
const slugify = s => s.trim().toLowerCase().replace(/[^\p{L}\p{N}\s_-]/gu, '').replace(/\s/g, '-');

function fontCss() {
  const faces = [
    ['Source Serif 4', 'source-serif-4', ['400-normal', '400-italic', '600-normal']],
    ['Inter', 'inter', ['400-normal', '500-normal', '600-normal', '700-normal']],
    ['JetBrains Mono', 'jetbrains-mono', ['400-normal', '600-normal']],
  ];
  return faces.flatMap(([name, pkg, styles]) => styles.map(style => {
    const [weight, slope] = style.split('-');
    const file = require.resolve(`@fontsource/${pkg}/files/${pkg}-latin-${style}.woff2`);
    const data = fs.readFileSync(file).toString('base64');
    return `@font-face{font-family:"${name}";font-weight:${weight};font-style:${slope};src:url(data:font/woff2;base64,${data}) format("woff2")}`;
  })).join('\n');
}

const md = new MarkdownIt({
  html: true,
  highlight: (code, lang) => (lang === 'mermaid' ? `<pre class="mermaid">${escape(code)}</pre>` : hljs.getLanguage(lang) ? hljs.highlight(code, { language: lang }).value : escape(code)),
}).use(anchor, { slugify, level: [2, 3], tabIndex: false });

// A long heading breaks over two lines in print, so titles are compared without spaces
const key = title => title.replace(/\s+/g, '');

function headings(source) {
  const list = [];
  let inCode = false;
  for (const line of source.split('\n')) {
    if (line.startsWith('```')) inCode = !inCode;
    const m = !inCode && line.match(/^(##|###) (.+)$/);
    if (m) list.push({ level: m[1].length, title: m[2].replace(/\(\*\)|[`*]/g, s => (s === '(*)' ? s : '')).trim(), slug: slugify(m[2].replace(/[`*]/g, '')) });
  }
  return list;
}

// A long guide can list only its chapters, plus the headings that start with the given words
function tocEntries(source, book) {
  const all = headings(source);
  if (!book.contents) return all;
  return all.filter(h => h.level === 2 || book.contents.some(word => h.title.startsWith(word)));
}

// Keeps the contents list in the Markdown file in step with its headings.
// The words under "online" add headings here that the printed list has no room for.
function refreshToc(file, source, book) {
  const words = book.contents && [...book.contents, ...(book.online ?? [])];
  const list = tocEntries(source, { ...book, contents: words }).map(h => `${h.level === 3 ? '  ' : ''}- [${h.title}](#${h.slug})`).join('\n');
  const next = source.replace(/<!-- toc -->[\s\S]*?<!-- \/toc -->/, `<!-- toc -->\n\n${list}\n\n<!-- /toc -->`);
  if (next !== source) fs.writeFileSync(file, next);
  return next;
}

// GitHub hides answers behind a click. Paper can't, so answers move to their own pages.
function splitAnswers(source) {
  const questions = [];
  const pattern = /<details>\s*<summary>([\s\S]*?)<\/summary>([\s\S]*?)<\/details>\s*/g;
  let first = -1;
  let body = source.replace(pattern, (all, q, a, at) => {
    if (first < 0) first = at;
    questions.push([q.trim(), a.trim()]);
    return questions.length === 1 ? '@@QUESTIONS@@\n\n' : '';
  });
  if (!questions.length) return source;
  const ask = `<ol class="questions">\n${questions.map(([q]) => `<li>${md.renderInline(q)}</li>`).join('\n')}\n</ol>`;
  const reply = `<div class="answers">\n\n### Answers\n\n${questions.map(([q, a], i) =>
    `<div class="qa">\n<p class="q">${i + 1}. ${md.renderInline(q)}</p>\n\n${a}\n\n</div>`).join('\n\n')}\n\n</div>\n\n`;
  body = body.replace('@@QUESTIONS@@', () => ask).replace('then open the question to check', 'then check it on the Answers pages');
  const after = body.indexOf('\n## ', body.indexOf('class="questions"'));
  return after < 0 ? `${body}\n\n${reply}` : `${body.slice(0, after)}\n\n${reply}${body.slice(after)}`;
}

function toHtml(book, source, pages) {
  const title = source.match(/^# (.+)$/m)[1];
  const subtitle = source.match(/^\*(.+)\*$/m)?.[1] ?? '';
  const updated = source.match(/^Last updated: (.+)$/m)?.[1] ?? '';
  const intro = source.slice(0, source.indexOf('\n## ')).replace(/<!-- toc -->[\s\S]*?<!-- \/toc -->/, '').replace(/^# .+$|^\*.+\*$|^Last updated: .+$/gm, '').trim();
  let text = source.slice(source.indexOf('\n## ')).replace(/<!-- toc -->[\s\S]*?<!-- \/toc -->/, '');
  // A result that follows its question stays on the same page in print
  text = text.replace(/<details>\s*<summary>See what happened<\/summary>([\s\S]*?)<\/details>/g, '<p class="label">What happened</p>\n$1');
  text = splitAnswers(text);

  // A link to another guide or program can't be followed on paper, so keep only its words
  const render = markdown => md.render(markdown).replace(/<a href="[^":]+\.(?:md|cs)(?:#[^"]*)?">([\s\S]*?)<\/a>/g, '<em>$1</em>');

  let html = render(text)
    // The box with the facts at the start of a chapter
    .replace(/<blockquote>\s*<p><strong>Traffic:/g, '<blockquote class="facts"><p><strong>Traffic:')
    // Draw SVG files directly in the page so they use the book's fonts and stay sharp
    .replace(/<img src="([^"]+\.svg)"[^>]*>/g, (all, src) => {
      const file = path.join(root, path.dirname(book.file), src);
      if (!fs.existsSync(file)) throw new Error(`Missing picture: ${src} in ${book.file}`);
      return fs.readFileSync(file, 'utf8').replace(/<\?xml[\s\S]*?\?>/, '').replace(/\n/g, '').trim();
    })
    .replace(/<p><strong>((?:Depth L\d|Level:)[\s\S]*?)<\/strong><\/p>/g, '<p class="level">$1</p>')
    .replace(/<p><strong>(&quot;[\s\S]*?&quot;)<\/strong><\/p>/g, '<p class="ask">$1</p>')
    .replace(/<p><strong>Remember:<\/strong><\/p>\s*(<ul>[\s\S]*?<\/ul>)/g, '<div class="say"><p><strong>Remember:</strong></p>$1</div>')
    .replace(/<p><strong>Questions to try:<\/strong><\/p>\s*(<ul>[\s\S]*?<\/ul>)/g, '<div class="try"><p><strong>Questions to try:</strong></p>$1</div>')
    .replace(/<p><strong>(Say this|Remember):<\/strong>(?!<\/p>)/g, '<p class="say"><strong>$1:</strong>')
    .replace(/<p><strong>(Predict\.)<\/strong>/g, '<p class="guess"><strong>$1</strong>')
    .replace(/<p><strong>Observe\.<\/strong>/g, '<p class="lead-in"><strong>Observe.</strong>')
    // A short label stays with the code or table that follows it
    .replace(/<p>(<strong>[^<]*<\/strong>(?:(?!<\/p>)[\s\S]){0,160})<\/p>(?=\s*<(?:pre|table))/g, '<p class="lead-in">$1</p>')
    .replace(/<p><strong>(Check yourself \d+\.)<\/strong>/g, '<p class="say"><strong>$1</strong>')
    .replace(/(<pre class="mermaid">[\s\S]*?<\/pre>)\s*<p><em>([\s\S]*?)<\/em><\/p>/g, '<figure>$1<figcaption>$2</figcaption></figure>')
    .replace(/<p><strong>Your guess:<\/strong>/g, '<p class="guess"><strong>Your guess:</strong>')
    .replace(/<p>((?:(?!<\/p>)[\s\S])*:(?:<\/strong>)?)<\/p>(?=\s*<(?:pre|ul|ol|table))/g, '<p class="lead-in">$1</p>')
    .replace(/<p>(<img [^>]+>|<svg[\s\S]*?<\/svg>)<\/p>\s*<p><em>([\s\S]*?)<\/em><\/p>/g, '<figure>$1<figcaption>$2</figcaption></figure>')
    .replace(/<table>([\s\S]*?)<\/table>/g, (all, inner) => {
      const rows = (inner.match(/<tr>/g) ?? []).length;
      const kind = /<td><\/td>/.test(inner) ? 'worksheet' : rows <= 11 ? 'keep' : rows > 18 ? 'long' : '';
      return `<table class="${kind}">${inner}</table>`;
    })
    // Keep the sentence before a fill-in table on the same page as the table
    .replace(/<p>((?:(?!<\/p>)[\s\S])*)<\/p>(?=\s*<table class="worksheet")/g, '<p class="lead-in">$1</p>');

  // Review boxes, stars and page numbers of an interview book. Drawn here, because the book's fonts lack the signs.
  const pageOf = Object.fromEntries(headings(text).map(h => [h.slug, pages[key(h.title)]]));
  html = html.replace(/<p><em>Main question\.([\s\S]*?)<\/em><\/p>/g, '<p class="main-question"><strong>★ Main question</strong>$1</p>')
    .replace(/☐ ([\w]+(?: \d)?)/g, '<span class="tick"><i></i>$1</span>')
    .replace(/★/g, '<svg class="star" viewBox="0 0 24 24"><path d="M12 1l3.4 7.3 7.9.9-5.9 5.4 1.6 7.9L12 18.6 5 22.5l1.6-7.9L.7 9.2l7.9-.9z"/></svg>');
  const withPages = part => part.replace(/(<a href="#([^"]+)">[\s\S]*?<\/a>)/g, (all, a, slug) => `${a}<span class="page-no">page ${pageOf[slug] ?? ''}</span>`);

  // Wrap each section so the first and last ones can have their own style
  const parts = html.split(/(?=<h2 )/).map(part => {
    const id = part.match(/^<h2 id="([^"]+)"/)?.[1] ?? '';
    if (id === 'try-these-first' || id === 'all-the-questions') part = withPages(part);
    if (/(^|-)sources$/.test(id)) part = part.replace(/<a href="(https?:\/\/)([^"]+)"/g, '<a href="$1$2" data-url="$2"');
    return `<section class="${id === 'cheat-sheet' ? 'cheat' : id === 'words-and-short-forms' ? 'words' : id === 'try-these-first' ? 'first-try' : /(^|-)sources$/.test(id) ? 'sources' : ''}">${part}</section>`;
  });

  const entries = tocEntries(text, book).map(h =>
    `<li class="l${h.level}"><a href="#${h.slug}" data-title="${escape(h.title)}"><span class="dots"></span><span class="num">${pages[key(h.title)] ?? ''}</span></a></li>`).join('\n');
  const contents = `<section><h2 id="contents">Contents</h2>${render(intro)}<ul class="toc${tocEntries(text, book).length > 46 || book.contents || /^\|/m.test(intro) ? ' two' : ''}">${entries}</ul></section>`;
  // The contents page follows the cheat sheet when that comes first. Otherwise it opens the book.
  const first = parts.findIndex(p => p.startsWith('<section') && p.includes('<h2'));
  const at = parts[first].includes('id="cheat-sheet"') ? first + 1 : first;
  parts.splice(at, 0, contents);

  const css = fontCss() + fs.readFileSync(path.join(here, 'book.css'), 'utf8')
    .replace('var(--running-title)', JSON.stringify(title))
    + (book.layout ? fs.readFileSync(path.join(here, `${book.layout}.css`), 'utf8') : '');
  return `<!doctype html><html lang="en"><head><meta charset="utf-8"><title>${escape(title)}: ${escape(subtitle)}</title>
<meta name="author" content="${escape(config.author)}">
<base href="${pathToFileURL(path.join(root, path.dirname(book.file))).href}/"><style>${css}</style></head><body class="${book.compact ? 'compact' : ''}">
<div class="cover"><p class="series">${escape(config.series)}</p><h1>${escape(title)}</h1><p class="subtitle">${escape(subtitle)}</p>
<p class="foot"><strong>${escape(config.author)}</strong><br>${escape(updated)}</p></div>
${parts.join('\n')}${html.includes('class="mermaid"') ? diagramScript() : ''}</body></html>`;
}

// Mermaid diagrams are drawn in the page before it is printed. GitHub draws them by itself.
function diagramScript() {
  const file = path.join(root, 'node_modules/mermaid/dist/mermaid.min.js');
  return `<script src="${pathToFileURL(file).href}"></script><script>
mermaid.initialize({ startOnLoad: false, theme: 'base', fontFamily: 'Inter, sans-serif', securityLevel: 'loose',
  themeVariables: { fontSize: '15px', primaryColor: '#e3edf8', primaryBorderColor: '#1f4e79', primaryTextColor: '#111827',
    lineColor: '#6b7280', textColor: '#111827', noteBkgColor: '#f8fafc', noteBorderColor: '#9aa1a9', clusterBkg: '#f8fafc',
    clusterBorder: '#9aa1a9', edgeLabelBackground: '#ffffff', activationBkgColor: '#ffffff' },
  sequence: { useMaxWidth: true, mirrorActors: false }, flowchart: { useMaxWidth: true, htmlLabels: true, wrappingWidth: 330, nodeSpacing: 28, rankSpacing: 34 } });
window.diagrams = document.fonts.ready.then(() => mermaid.run({ querySelector: '.mermaid' }));
</script>`;
}

async function print(page, html, work) {
  fs.writeFileSync(work, html);
  await page.goto(pathToFileURL(work).href, { waitUntil: 'load' });
  await page.evaluate(() => document.fonts.ready);
  await page.evaluate(() => window.diagrams);
  return page.pdf({ preferCSSPageSize: true, printBackground: true, outline: true, tagged: true });
}

async function headingPages(pdf) {
  const doc = await getDocument({ data: new Uint8Array(pdf), verbosity: 0 }).promise;
  const pages = {};
  const walk = async items => {
    for (const item of items ?? []) {
      const dest = typeof item.dest === 'string' ? await doc.getDestination(item.dest) : item.dest;
      if (dest) pages[key(item.title)] ??= (await doc.getPageIndex(dest[0])) + 1;
      await walk(item.items);
    }
  };
  await walk(await doc.getOutline());
  return { pages, count: doc.numPages };
}

const only = process.argv[2];
const books = config.books.filter(b => !only || path.basename(b.file, '.md') === only);
if (!books.length) throw new Error(`No guide called "${only}" in books.json`);

const browser = await puppeteer.launch({ executablePath: findBrowser(), headless: true });
const work = path.join(here, '.book.html');
try {
  const page = await browser.newPage();
  for (const book of books) {
    const file = path.join(root, book.file);
    const source = refreshToc(file, fs.readFileSync(file, 'utf8').replace(/\r\n/g, '\n'), book);
    // First pass finds the page numbers, second pass prints them in the contents
    const { pages } = await headingPages(await print(page, toHtml(book, source, {}), work));
    const pdf = await print(page, toHtml(book, source, pages), work);
    const check = await headingPages(pdf);
    const wrong = Object.keys(pages).filter(t => pages[t] !== check.pages[t]);
    if (wrong.length) console.warn('Page numbers moved for:', wrong.join(', '));
    const out = path.join(root, book.pdf);
    fs.mkdirSync(path.dirname(out), { recursive: true });
    fs.writeFileSync(out, pdf);
    console.log(`${book.pdf}: ${check.count} pages`);
  }
} finally {
  await browser.close();
  fs.rmSync(work, { force: true });
}
