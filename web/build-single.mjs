// Builds one shareable file: dist/TheLastAscent.html with the code, three.js, textures and sky all inside.
// Run from web/:  npm install && npm run build
import { build } from 'esbuild';
import { readFileSync, readdirSync, writeFileSync, mkdirSync } from 'node:fs';

const { outputFiles } = await build({ entryPoints: ['src/main.js'], bundle: true, format: 'esm', minify: true, write: false, target: 'es2022', legalComments: 'none' });
const js = outputFiles[0].text;

const mime = { jpg: 'image/jpeg', hdr: 'application/octet-stream' };
const assets = Object.fromEntries(readdirSync('assets').filter((f) => /\.(jpg|hdr)$/.test(f)).map((f) => [f, `data:${mime[f.split('.').pop()]};base64,${readFileSync('assets/' + f).toString('base64')}`]));

const safe = (s) => s.replace(/<\/script/gi, '<\\/script'); // inline scripts must never close early
let html = readFileSync('index.html', 'utf8');
html = html.replace(/<script type="importmap">[\s\S]*?<\/script>\n?/, '');
html = html.replace('<script type="module" src="src/main.js"></script>',
  () => `<script>window.__ASSETS=${safe(JSON.stringify(assets))};</script>\n<script type="module">${safe(js)}</script>`);
if (!html.includes('window.__ASSETS')) throw new Error('index.html changed shape: main.js script tag not found');

mkdirSync('dist', { recursive: true });
writeFileSync('dist/TheLastAscent.html', html);
console.log(`dist/TheLastAscent.html  ${(html.length / 1048576).toFixed(1)} MB`);
