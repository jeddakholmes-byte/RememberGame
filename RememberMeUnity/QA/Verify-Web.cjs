const assert = require('node:assert/strict');
const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const { chromium } = require(process.env.REMEMBER_PLAYWRIGHT || 'playwright');
const captures = path.resolve(__dirname, '../Build/Review/Web');
fs.mkdirSync(captures, {recursive: true});

const output = path.resolve(process.env.REMEMBER_WEB_ROOT || path.resolve(__dirname, '../Build/GitHubPages/docs'));
const mimeTypes = { '.html': 'text/html; charset=utf-8', '.js': 'application/javascript', '.txt': 'text/plain' };

function startServer() {
  const prefix = '/RememberGame/';
  // Serve from a repository subpath and leave compressed files unencoded, as on Pages.
  const server = http.createServer((request, response) => {
    const url = new URL(request.url, 'http://localhost');
    if (!url.pathname.startsWith(prefix)) {
      response.writeHead(404).end();
      return;
    }
    const file = path.resolve(output, url.pathname.slice(prefix.length) || 'index.html');
    if (!file.startsWith(output + path.sep) || !fs.existsSync(file) || !fs.statSync(file).isFile()) {
      response.writeHead(404).end();
      return;
    }
    response.writeHead(200, { 'Content-Type': mimeTypes[path.extname(file)] || 'application/octet-stream' });
    fs.createReadStream(file).pipe(response);
  });
  return new Promise((resolve, reject) => {
    server.once('error', reject);
    server.listen(0, '127.0.0.1', () => resolve({ server, url: `http://127.0.0.1:${server.address().port}${prefix}` }));
  });
}

async function main() {
  assert(fs.existsSync(path.join(output, '.nojekyll')), 'GitHub Pages marker is missing');
  const { server, url } = process.env.REMEMBER_WEB_URL
    ? { server: null, url: process.env.REMEMBER_WEB_URL } : await startServer();
  let browser;
  try {
    browser = await chromium.launch({
      executablePath: process.env.REMEMBER_BROWSER,
      headless: true,
      proxy: process.env.REMEMBER_PROXY ? {server: process.env.REMEMBER_PROXY} : undefined,
      args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'],
    });
    const context = await browser.newContext({ viewport: { width: 1280, height: 820 } });
    const page = await context.newPage();
    const errors = [];
    let stop;
    const failed = new Promise((_, reject) => { stop = reject; });
    failed.catch(() => {});
    const fail = message => {
      errors.push(message);
      stop(new Error(message));
    };
    page.on('crash', () => fail('WebGL renderer crashed'));
    page.on('pageerror', error => fail(error.message));
    page.on('response', response => {
      if (response.status() >= 400 && response.url().startsWith(url)) errors.push(`${response.status()} ${response.url()}`);
    });
    page.on('dialog', dialog => {
      fail(dialog.message());
      void dialog.dismiss();
    });
    page.on('console', message => {
      const line = message.text().trim();
      if (/REMEMBER_|KITCHEN_|V63_|V65_COMPLETE_PASS|V77_|V69_CREDITS|V66_CREDITS|V72_POST_CREDIT/.test(line))
        console.log(line);
      if (/^(?:RuntimeError|Uncaught|(?:[\w.]+)?Exception:|Assertion failed|[Aa]bort\()/.test(line)) fail(line);
    });

    function notice(pattern, timeout = 120000) {
      const event = Promise.race([
        page.waitForEvent('console', {predicate: message => pattern.test(message.text()), timeout}),
        failed,
      ]);
      event.catch(() => {});
      return event;
    }
    const start = async (suffix = '') => {
      const title = notice(/REMEMBER_TITLE_READY/);
      await page.goto(url + suffix, { waitUntil: 'domcontentloaded', timeout: 120000 });
      await page.locator('#loading').waitFor({ state: 'hidden', timeout: 120000 });
      await title;
      assert(await page.locator('#unity-canvas').evaluate(canvas => canvas === document.activeElement),
        'Game did not receive keyboard focus');
    };

    await start();
    await page.screenshot({path: path.join(captures, 'Web-Title.png')});
    const slots = notice(/REMEMBER_TITLE_LOAD_SLOTS/);
    await page.keyboard.press('ArrowDown', {delay: 160});
    await page.keyboard.press('Enter', {delay: 160});
    await slots;
    await page.screenshot({path: path.join(captures, 'Web-Load-Game.png')});
    if (process.env.REMEMBER_WEB_QUICK === '1') {
      assert.deepEqual(errors, [], 'Browser runtime errors');
      console.log('V63_WEB_STARTUP_PASS: ordinary title, keyboard focus and Load Game');
      return;
    }
    const firstAct = notice(/REMEMBER_SMOKE_PASS/, 600000);
    const ending = notice(/V65_COMPLETE_PASS:.*ending count_to_two/, 1200000);
    await start('?remember-smoke=1');
    await Promise.all([firstAct, ending]);
    await page.screenshot({path: path.join(captures, 'Web-Care-Card.png')});
    const reopened = notice(/V63_WEB_CAFE_SLOT_REOPENED: count_to_two/);
    await page.goto('about:blank');
    await start('?remember-smoke=1#reopen');
    await reopened;
    assert.deepEqual(errors, [], 'Browser runtime errors');
    console.log('V63_WEB_ROUTE_PASS: New Game through the family café, sofa and title-slot reload.');
  } finally {
    if (browser) await browser.close();
    server?.close();
  }
}

main().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
