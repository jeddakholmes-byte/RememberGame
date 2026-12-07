const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const assert = require('node:assert/strict');
const {chromium} = require(process.env.REMEMBER_PLAYWRIGHT || '../RememberMeUnity/QA/node_modules/playwright');
const root = path.resolve(__dirname, '..');
const prefix = '/RememberGame/';
const release = JSON.parse(fs.readFileSync(path.join(root, 'release.json'), 'utf8'));
const server = http.createServer((req, res) => {
  const requested = new URL(req.url, 'http://localhost').pathname;
  let file = path.resolve(root, requested.slice(prefix.length));
  if (!requested.startsWith(prefix) || (file !== root && !file.startsWith(root + path.sep))) {
    res.writeHead(400).end(); return;
  }
  if (fs.existsSync(file) && fs.statSync(file).isDirectory()) file = path.join(file, 'index.html');
  let code = 200;
  if (!fs.existsSync(file)) {file = path.join(root, '404.html'); code = 404;}
  const types = {'.html': 'text/html; charset=utf-8', '.png': 'image/png', '.js': 'application/javascript'};
  res.writeHead(code, {'Content-Type': types[path.extname(file)] || 'application/octet-stream'});
  fs.createReadStream(file).pipe(res);
});
(async () => {
  await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
  const browser = await chromium.launch({headless: true, executablePath: process.env.REMEMBER_BROWSER});
  try {
    const page = await browser.newPage();
    await page.route('**/Build/**', route => route.abort());
    const releaseRedirects = fs.readdirSync(path.join(root, release.webRoot))
      .filter(name => /^v[\d.]+\.html$/.test(name) && name !== release.webEntry);
    const entries=new Set(['','unity/','unity-v10/','unity-v11/','game/','house-review/game/',
      ...Array.from({length:8},(_,i)=>`unity-v${i+2}/`),
      ...Array.from({length:8},(_,i)=>`archive/web/unity-v${i+2}/`),
      ...[...releaseRedirects, 'v55.1.html'].map(name => `${release.webRoot}/${name}`)]);
    for(const entry of entries){
      await page.goto(`http://127.0.0.1:${server.address().port}${prefix}${entry}?embedded=1#handoff`);
      await page.waitForURL(url=>url.pathname+url.search+url.hash===`${prefix}${release.webRoot}/${release.webEntry}?embedded=1#handoff`);
      assert((await page.locator('#game h1').innerText()).endsWith(release.version));
    }
    console.log(`ARCHIVE_ROUTES_PASS: ${entries.size} historical/current entries preserve query and hash and reach ${release.version}.`);
  } finally {await browser.close(); server.close();}
})().catch(error => {console.error(error);server.close();process.exitCode = 1;});
