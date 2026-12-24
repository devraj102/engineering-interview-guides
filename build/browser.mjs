// Finds an installed Edge or Chrome. Both build scripts use it.
import fs from 'node:fs';
import path from 'node:path';

export function findBrowser() {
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
