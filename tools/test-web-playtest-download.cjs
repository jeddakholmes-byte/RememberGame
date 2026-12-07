const assert = require('node:assert/strict');
const {test} = require('node:test');
const {gzipSync} = require('node:zlib');
const {runInNewContext} = require('node:vm');
const fs = require('node:fs');
const path = require('node:path');
const source = fs.readFileSync(path.join(__dirname, 'web-playtest-download.js'), 'utf8');

function downloader(fetch, nativeGzip = true) {
  const scope = {fetch, Blob, ReadableStream, Response, AbortController, performance,
    setTimeout, clearTimeout, navigator: {}, DecompressionStream: nativeGzip ? DecompressionStream : undefined};
  runInNewContext(source, scope);
  return scope.downloadPlaytestData;
}

test('out-of-order parts preserve gzip bytes or decode to the original payload', async () => {
  const plain = Buffer.from('Reading the family recipe together.'.repeat(2048));
  const gzip = gzipSync(plain);
  const size = 29;
  const parts = Array.from({length: Math.ceil(gzip.length / size)}, (_, i) => i);
  for (const native of [true, false]) {
    const load = downloader(async (i, options) => {
      assert.equal(options.cache, 'force-cache');
      if (!i) await new Promise(done => setTimeout(done, 25));
      return new Response(gzip.subarray(i * size, (i + 1) * size));
    }, native);
    const output = await load(parts, size, gzip.length, () => {}, true);
    assert.deepEqual(Buffer.from(await output.arrayBuffer()), native ? plain : gzip);
  }
});

test('a truncated part resumes from a validated range without caching the partial response', async () => {
  const data = Buffer.from('beginning and ending');
  for (const acceptRange of [true, false]) {
    let calls = 0;
    const load = downloader(async (_, options) => {
      if (++calls === 1) return new Response(data.subarray(0, 7));
      assert.equal(options.headers.Range, 'bytes=7-');
      assert.equal(options.cache, 'no-store');
      return acceptRange ? new Response(data.subarray(7), {status: 206,
        headers: {'Content-Range': 'bytes 7-' + (data.length - 1) + '/' + data.length}}) : new Response(data);
    });
    const output = await load(['test'], data.length, data.length, () => {});
    assert.deepEqual(Buffer.from(await output.arrayBuffer()), data);
    assert.equal(calls, 2);
  }
});

test('a rejected or mismatched range restarts the part from byte zero', async () => {
  const data = Buffer.from('beginning and ending');
  for (const status of [416, 206]) {
    let calls = 0;
    const load = downloader(async (_, options) => {
      if (++calls === 1) return new Response(data.subarray(0, 7));
      if (calls === 2) {
        assert.equal(options.headers.Range, 'bytes=7-');
        return new Response(data.subarray(8), {status, headers: {'Content-Range': 'bytes 8-19/20'}});
      }
      assert.equal(options.headers, undefined);
      assert.equal(options.cache, 'no-store');
      return new Response(data);
    });
    const output = await load(['test'], data.length, data.length, () => {});
    assert.deepEqual(Buffer.from(await output.arrayBuffer()), data);
    assert.equal(calls, 3);
  }
});
