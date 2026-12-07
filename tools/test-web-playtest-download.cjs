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

test('stalled primary switches to mirror, rejects damaged bytes and reuses completed parts after reload', async () => {
  const payload = Buffer.from('full part');
  const hashes = [require('node:crypto').createHash('sha256').update(payload).digest('hex')];
  const files = new Map();
  const storage = {open: async () => ({
    match: async key => files.get(key)?.clone(),
    put: async (key, response) => files.set(key, response),
    delete: async key => files.delete(key)
  })};
  const paths = [];
  const makeLoad = () => {
    const scope = {fetch: async (url, options) => {
      paths.push(url);
      if (paths.length === 1) return new Promise((_, reject) => options.signal.addEventListener('abort', () => reject(options.signal.reason)));
      if (paths.length === 2) return new Response('bad bytes');
      return new Response(payload);
    }, crypto: require('node:crypto').webcrypto, caches: storage, Blob, Response, ReadableStream,
    performance, navigator: {}, AbortController, setTimeout: fn => setTimeout(fn, 5), clearTimeout};
    runInNewContext(source, scope);
    return () => scope.downloadPlaytestData(['part?data=hash'], payload.length, payload.length, () => {}, false, {hashes, mirror: 'https://mirror/'});
  };
  for (let visit = 0; visit < 2; visit++) assert.deepEqual(Buffer.from(await (await makeLoad()()).arrayBuffer()), payload);
  assert.deepEqual(paths, ['part?data=hash', 'https://mirror/part', 'part?data=hash']);
});

test('Unity receives intact gzip bytes if the browser refuses a stream-backed Blob', async () => {
  const packed = gzipSync('Grandma opens the kitchen door.');
  class StreamBlobFailure extends Response {
    blob() { return Promise.reject(new TypeError('Failed to fetch')); }
  }
  const scope = {fetch: async () => new Response(packed), Blob, Response: StreamBlobFailure,
    AbortController, DecompressionStream, performance, setTimeout, clearTimeout, navigator: {}};
  runInNewContext(source, scope);
  const result = await scope.downloadPlaytestData(['part'], packed.length, packed.length, () => {}, true);
  assert.deepEqual(Buffer.from(await result.arrayBuffer()), packed);
});
