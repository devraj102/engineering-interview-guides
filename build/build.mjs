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

const require = createRequire(import.meta.url);
const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.dirname(here);
const config = JSON.parse(fs.readFileSync(path.join(root, 'books.json'), 'utf8'));

const escape = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
// Same rule GitHub uses for heading links
const slugify = s => s.trim().toLowerCase().replace(/[^\p{L}\p{N}\s_-]/gu, '').replace(/\s/g, '-');

function findBrowser() {
  const w = [process.env['PROGRAMFILES(X86)'], process.env.PROGRAMFILES, process.env.LOCALAPPDATA].filter(Boolean);
  const candidates = [
    process.env.BROWSER_PATH,
    ...w.map(p => path.join(p, 'Microsoft/Edge/Application/msedge.exe')),
    ...w.map(p => path.join(p, 'Google/Chrome/Application/chrome.exe')),
    '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
    '/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge',
    '/usr/bin/google-chrome', '/usr/bin/chromium', '/usr/bin/microsoft-edge',
  ];
  const found = candidates.find(p => p && fs.existsSync(p));
  if (!found) throw new Error('No Edge or Chrome found. Set BROWSER_PATH to the browser program and run again.');
  return found;
}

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
  highlight: (code, lang) => (hljs.getLanguage(lang) ? hljs.highlight(code, { language: lang }).value : escape(code)),
}).use(anchor, { slugify, level: [2, 3], tabIndex: false });

function headings(source) {
  const list = [];
  let inCode = false;
  for (const line of source.split('\n')) {
    if (line.startsWith('```')) inCode = !inCode;
    const m = !inCode && line.match(/^(##|###) (.+)$/);
    if (m) list.push({ level: m[1].length, title: m[2].replace(/[`*]/g, '').trim(), slug: slugify(m[2].replace(/[`*]/g, '')) });
  }
  return list;
}

// Keeps the contents list in the Markdown file in step with its headings
function refreshToc(file, source) {
  const list = headings(source).map(h => `${h.level === 3 ? '  ' : ''}- [${h.title}](#${h.slug})`).join('\n');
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
  const intro = source.slice(0, source.indexOf('\n## ')).replace(/^# .+$|^\*.+\*$|^Last updated: .+$/gm, '').trim();
  let text = source.slice(source.indexOf('\n## ')).replace(/<!-- toc -->[\s\S]*?<!-- \/toc -->/, '');
  text = splitAnswers(text);

  let html = md.render(text)
    // A link to another guide can't be followed on paper, so keep only its words
    .replace(/<a href="[^":]+\.md(?:#[^"]*)?">([\s\S]*?)<\/a>/g, '<em>$1</em>')
    // Draw SVG files directly in the page so they use the book's fonts and stay sharp
    .replace(/<img src="([^"]+\.svg)"[^>]*>/g, (all, src) => {
      const file = path.join(root, path.dirname(book.file), src);
      if (!fs.existsSync(file)) throw new Error(`Missing picture: ${src} in ${book.file}`);
      return fs.readFileSync(file, 'utf8').replace(/<\?xml[\s\S]*?\?>/, '').replace(/\n/g, '').trim();
    })
    .replace(/<p><strong>(Depth L\d[\s\S]*?)<\/strong><\/p>/g, '<p class="level">$1</p>')
    .replace(/<p><strong>Say this:<\/strong>/g, '<p class="say"><strong>Say this:</strong>')
    .replace(/<p>((?:(?!<\/p>)[\s\S])*:(?:<\/strong>)?)<\/p>(?=\s*<(?:pre|ul|ol|table))/g, '<p class="lead-in">$1</p>')
    .replace(/<p>(<img [^>]+>|<svg[\s\S]*?<\/svg>)<\/p>\s*<p><em>([\s\S]*?)<\/em><\/p>/g, '<figure>$1<figcaption>$2</figcaption></figure>')
    .replace(/<table>([\s\S]*?)<\/table>/g, (all, inner) => {
      const rows = (inner.match(/<tr>/g) ?? []).length;
      const kind = /<td><\/td>/.test(inner) ? 'worksheet' : rows <= 11 ? 'keep' : rows > 18 ? 'long' : '';
      return `<table class="${kind}">${inner}</table>`;
    })
    // Keep the sentence before a fill-in table on the same page as the table
    .replace(/<p>((?:(?!<\/p>)[\s\S])*)<\/p>(?=\s*<table class="worksheet")/g, '<p class="lead-in">$1</p>');

  // Wrap each section so the first and last ones can have their own style
  const parts = html.split(/(?=<h2 )/).map(part => {
    const id = part.match(/^<h2 id="([^"]+)"/)?.[1] ?? '';
    if (id === 'sources') part = part.replace(/<a href="(https?:\/\/)([^"]+)"/g, '<a href="$1$2" data-url="$2"');
    return `<section class="${id === 'cheat-sheet' ? 'cheat' : id === 'sources' ? 'sources' : ''}">${part}</section>`;
  });

  const entries = headings(text).map(h =>
    `<li class="l${h.level}"><a href="#${h.slug}" data-title="${escape(h.title)}"><span class="dots"></span><span class="num">${pages[h.title] ?? ''}</span></a></li>`).join('\n');
  const contents = `<section><h2 id="contents">Contents</h2>${md.render(intro)}<ul class="toc${headings(text).length > 46 ? ' two' : ''}">${entries}</ul></section>`;
  const at = parts.findIndex(p => p.includes('id="cheat-sheet"')) + 1;
  parts.splice(at, 0, contents);

  const css = fontCss() + fs.readFileSync(path.join(here, 'book.css'), 'utf8')
    .replace('var(--running-title)', JSON.stringify(title));
  return `<!doctype html><html lang="en"><head><meta charset="utf-8"><title>${escape(title)}: ${escape(subtitle)}</title>
<meta name="author" content="${escape(config.author)}">
<base href="${pathToFileURL(path.join(root, path.dirname(book.file))).href}/"><style>${css}</style></head><body>
<div class="cover"><p class="series">${escape(config.series)}</p><h1>${escape(title)}</h1><p class="subtitle">${escape(subtitle)}</p>
<p class="foot"><strong>${escape(config.author)}</strong><br>${escape(updated)}</p></div>
${parts.join('\n')}</body></html>`;
}

async function print(page, html, work) {
  fs.writeFileSync(work, html);
  await page.goto(pathToFileURL(work).href, { waitUntil: 'load' });
  await page.evaluate(() => document.fonts.ready);
  return page.pdf({ preferCSSPageSize: true, printBackground: true, outline: true, tagged: true });
}

async function headingPages(pdf) {
  const doc = await getDocument({ data: new Uint8Array(pdf), verbosity: 0 }).promise;
  const pages = {};
  const walk = async items => {
    for (const item of items ?? []) {
      const dest = typeof item.dest === 'string' ? await doc.getDestination(item.dest) : item.dest;
      if (dest) pages[item.title.trim()] ??= (await doc.getPageIndex(dest[0])) + 1;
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
  fs.mkdirSync(path.join(root, 'pdf'), { recursive: true });
  for (const book of books) {
    const file = path.join(root, book.file);
    const source = refreshToc(file, fs.readFileSync(file, 'utf8').replace(/\r\n/g, '\n'));
    // First pass finds the page numbers, second pass prints them in the contents
    const { pages } = await headingPages(await print(page, toHtml(book, source, {}), work));
    const pdf = await print(page, toHtml(book, source, pages), work);
    const check = await headingPages(pdf);
    const wrong = Object.keys(pages).filter(t => pages[t] !== check.pages[t]);
    if (wrong.length) console.warn('Page numbers moved for:', wrong.join(', '));
    const out = path.join(root, book.pdf);
    fs.writeFileSync(out, pdf);
    console.log(`${book.pdf}: ${check.count} pages`);
  }
} finally {
  await browser.close();
  fs.rmSync(work, { force: true });
}
