// Saves pictures of the printed pages, so that every page can be checked by eye.
// Usage: npm run preview -- lambda-api-gateway          (all pages, six to a picture)
//        npm run preview -- lambda-api-gateway 12-15    (these pages only, one large picture each)
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import puppeteer from 'puppeteer-core';
import { findBrowser } from './browser.mjs';

const require = createRequire(import.meta.url);
const root = path.dirname(path.dirname(fileURLToPath(import.meta.url)));
const { books } = JSON.parse(fs.readFileSync(path.join(root, 'books.json'), 'utf8'));
const [name, range] = process.argv.slice(2);
const book = books.find(b => path.basename(b.file, '.md') === name);
if (!book) {
  console.error(`Which guide? Use one of: ${books.map(b => path.basename(b.file, '.md')).join(', ')}`);
  process.exit(1);
}
if (range && !/^\d+(-\d+)?$/.test(range)) {
  console.error('Write the pages as 12 or 12-15.');
  process.exit(1);
}

const out = path.join(root, 'build', 'preview', name);
fs.rmSync(out, { recursive: true, force: true });
fs.mkdirSync(out, { recursive: true });
const library = file => fs.readFileSync(require.resolve(`pdfjs-dist/legacy/build/${file}`), 'utf8');
const data = fs.readFileSync(path.join(root, book.pdf)).toString('base64');

const browser = await puppeteer.launch({ executablePath: findBrowser(), headless: true });
try {
  const page = await browser.newPage();
  await page.setContent('<style>body{margin:0;background:#888}#sheet{display:inline-grid;gap:10px;padding:10px}</style><div id="sheet"></div>');
  const words = await page.evaluate(async (lib, worker, base64) => {
    const url = text => URL.createObjectURL(new Blob([text], { type: 'text/javascript' }));
    const pdfjs = await import(url(lib));
    pdfjs.GlobalWorkerOptions.workerSrc = url(worker);
    window.pdf = await pdfjs.getDocument({ data: Uint8Array.from(atob(base64), c => c.charCodeAt(0)) }).promise;
    const counts = [];
    for (let i = 1; i <= window.pdf.numPages; i++) {
      const text = await (await window.pdf.getPage(i)).getTextContent();
      counts.push(text.items.map(x => x.str).join(' ').split(/\s+/).filter(Boolean).length);
    }
    return counts;
  }, library('pdf.mjs'), library('pdf.worker.mjs'), data);

  const [from, to] = range ? [range.split('-')[0], range.split('-').at(-1)].map(Number) : [1, words.length];
  const perSheet = range ? 1 : 6;
  for (let first = from; first <= Math.min(to, words.length); first += perSheet) {
    const last = Math.min(first + perSheet - 1, to, words.length);
    await page.evaluate(async (first, last, scale) => {
      const sheet = document.getElementById('sheet');
      sheet.replaceChildren();
      sheet.style.gridTemplateColumns = `repeat(${Math.min(3, last - first + 1)}, auto)`;
      for (let i = first; i <= last; i++) {
        const p = await window.pdf.getPage(i);
        const viewport = p.getViewport({ scale });
        const canvas = Object.assign(document.createElement('canvas'), { width: viewport.width, height: viewport.height });
        sheet.append(canvas);
        await p.render({ canvas, canvasContext: canvas.getContext('2d'), viewport }).promise;
      }
    }, first, last, range ? 1.6 : 1);
    const label = [first, last].map(n => String(n).padStart(3, '0'));
    await (await page.$('#sheet')).screenshot({ path: path.join(out, `pages-${first === last ? label[0] : label.join('-')}.png`) });
  }
  const short = words.map((n, i) => ({ n, page: i + 1 })).filter(x => x.n < 120 && x.page > 1);
  console.log(`${book.pdf}: ${words.length} pages, pictures in ${path.relative(root, out)}`);
  console.log(short.length ? `Nearly empty: ${short.map(x => `page ${x.page} (${x.n} words)`).join(', ')}` : 'No nearly empty pages.');
} finally {
  await browser.close();
}
