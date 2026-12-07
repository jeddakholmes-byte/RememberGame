const assert = require('node:assert/strict');
const { chromium, devices } = require(process.env.REMEMBER_PLAYWRIGHT || 'playwright');

async function main() {
  const url = new URL(process.argv[2]);
  const browser = await chromium.launch({
    executablePath: process.env.REMEMBER_BROWSER,
    args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'],
    proxy: process.env.REMEMBER_PROXY ? { server: process.env.REMEMBER_PROXY } : undefined
  });
  const cases = [
    { name: 'iPhone', device: devices['iPhone 13'], platform: 'iPhone' },
    { name: 'Android phone', device: devices['Pixel 7'], platform: 'Linux armv8l', embedded: true },
    { name: 'Android tablet', userAgent: 'Mozilla/5.0 (Linux; Android 13; SM-X700) AppleWebKit/537.36 Chrome/130.0 Safari/537.36', platform: 'Linux armv8l' },
    { name: 'iPad requesting desktop site', device: devices['Desktop Safari'], platform: 'MacIntel', embedded: true },
    { name: 'Windows touch laptop in a narrow window', device: devices['Desktop Chrome'], platform: 'Win32', computer: true }
  ];
  try {
    for (const test of cases) {
      const page = await browser.newPage({
        userAgent: test.userAgent || test.device.userAgent,
        viewport: { width: 390, height: 680 }, hasTouch: true
      });
      try {
        await page.addInitScript(platform => {
          Object.defineProperties(navigator, {
            userAgentData: { value: undefined }, platform: { value: platform }, maxTouchPoints: { value: 5 }
          });
        }, test.platform);
        const assets = [];
        page.on('request', request => {
          if (request.resourceType() !== 'document' && /^https?:/.test(request.url())) assets.push(request.url());
        });
        if (test.computer) await page.route('**/Build/**', route => route.abort());
        const entry = new URL(url);
        if (test.embedded) entry.searchParams.set('embedded', '1');
        await page.goto(entry.href, { waitUntil: 'networkidle' });
        if (test.computer) {
          assert(await page.locator('#game').isVisible());
          assert(assets.some(asset => asset.includes('/Build/')));
        } else {
          await page.locator('#desktop-notice').waitFor();
          assert(await page.locator('#unity-canvas').isHidden());
          assert.deepEqual(assets, []);
        }
        console.log(test.name, test.computer ? 'game startup requested' : 'desktop notice, zero asset requests');
      } finally {
        await page.context().close();
      }
    }
  } finally {
    await browser.close();
  }
}
main().catch(error => { console.error(error); process.exitCode = 1; });
