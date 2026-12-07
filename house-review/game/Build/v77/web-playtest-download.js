/* Only complete, versioned parts are eligible for browser cache reuse. */
globalThis.downloadPlaytestData = async function (parts, partSize, total, progress, gzip = false, delivery = {}) {
  const sizes = parts.map((_, i) => Math.min(partSize, total - i * partSize));
  const received = parts.map(() => 0);
  const buffers = parts.map(() => []);
  const download = new AbortController();
  const attempts = 5;
  const fingerprint = delivery.hashes && globalThis.crypto?.subtle;
  let preferMirror = false;
  let cache;
  try { cache = await globalThis.caches?.open('remember-me-complete-parts-v1'); }
  catch { /* Private browsing can disable storage. */ }
  let nextPart = 0;
  let nextOutput = 0;
  const complete = new Set();
  let lastReport = -Infinity;
  let partError;

  function report(retrying = false, immediate = false) {
    const now = performance.now();
    if (!retrying && !immediate && now - lastReport < 100) return;
    lastReport = now;
    progress(received.reduce((sum, bytes) => sum + bytes, 0), retrying);
  }

  async function verified(index, blob) {
    if (blob.size !== sizes[index]) return false;
    if (!fingerprint) return true;
    const bytes = await fingerprint.digest('SHA-256', await blob.arrayBuffer());
    const hash = Array.from(new Uint8Array(bytes), b => b.toString(16).padStart(2, '0')).join('');
    return hash === delivery.hashes[index];
  }

  async function readPart(index) {
    const key = parts[index];
    if (cache) {
      try {
        const saved = await cache.match(key);
        if (saved) {
          const blob = await saved.blob();
          if (await verified(index, blob)) {
            buffers[index] = [new Uint8Array(await blob.arrayBuffer())];
            received[index] = blob.size;
            report();
            return;
          }
          await cache.delete(key);
        }
      } catch { /* Continue over the network if a stored part is unreadable. */ }
    }
    let useMirror = preferMirror;
    for (let attempt = 0; attempt < attempts; attempt++) {
      const request = new AbortController();
      const abort = () => request.abort(download.signal.reason);
      download.signal.addEventListener('abort', abort, {once: true});
      let timeout;
      const resetTimeout = () => {
        clearTimeout(timeout);
        timeout = setTimeout(() => request.abort(new Error('连接长时间没有收到数据')), 45000);
      };
      try {
        const offset = received[index];
        resetTimeout();
        const url = useMirror ? delivery.mirror + key.split('?')[0] : key;
        // The mirror may not expose Content-Range to the browser. Request a full part there.
        const options = offset && !useMirror ? {headers: {Range: `bytes=${offset}-`}} : {};
        const response = await fetch(url, {...options, cache: offset || attempt > 0 ? 'no-store' : 'force-cache', signal: request.signal});
        if (offset && response.status === 416) {
          buffers[index] = [];
          received[index] = 0;
        }
        if (!response.ok) throw new Error(`HTTP ${response.status}`);
        if (offset && response.status === 206) {
          const expectedRange = `bytes ${offset}-${sizes[index] - 1}/${sizes[index]}`;
          if (response.headers.get('Content-Range') !== expectedRange) {
            buffers[index] = [];
            received[index] = 0;
            throw new Error('续传范围不匹配');
          }
        } else if (response.status === 200) {
          // A server may ignore Range. Use its full response from byte zero in that case.
          buffers[index] = [];
          received[index] = 0;
        } else {
          throw new Error(`意外的下载状态 ${response.status}`);
        }

        const reader = response.body.getReader();
        while (true) {
          resetTimeout();
          const {done, value} = await reader.read();
          if (done) {
            if (received[index] !== sizes[index]) throw new Error('分片提前结束');
            clearTimeout(timeout);
            const blob = new Blob(buffers[index]);
            if (!await verified(index, blob)) throw new Error('分片校验失败');
            if (cache) {
              try { await cache.put(key, new Response(blob)); }
              catch { /* The current session can continue when storage is full. */ }
            }
            return;
          }
          const size = received[index] + value.byteLength;
          if (size > sizes[index]) {
            buffers[index] = [];
            received[index] = 0;
            throw new Error('分片长度超过清单大小');
          }
          buffers[index].push(value);
          received[index] = size;
          report();
        }
      } catch (error) {
        request.abort();
        if (download.signal.aborted) throw download.signal.reason;
        if (received[index] === sizes[index]) {
          // No clean EOF. Retry the whole part instead of requesting a range past its end.
          buffers[index] = [];
          received[index] = 0;
        }
        if (attempt + 1 === attempts) throw new Error(`分片 ${index + 1}/${parts.length} 下载失败（${error.message}）`);
        if (delivery.mirror && fingerprint) {
          useMirror = !useMirror;
          preferMirror = useMirror;
        }
        report(true);
      } finally {
        clearTimeout(timeout);
        download.signal.removeEventListener('abort', abort);
      }
      await new Promise(resolve => setTimeout(resolve, 750 * 2 ** attempt));
      if (download.signal.aborted) throw download.signal.reason;
    }
  }

  // Hand off only complete parts, in file order. A failed range never reaches the inflater.
  async function worker(controller) {
    while (!download.signal.aborted && nextPart < parts.length) {
      const index = nextPart++;
      await readPart(index);
      complete.add(index);
      while (complete.delete(nextOutput)) {
        for (const chunk of buffers[nextOutput]) controller.enqueue(chunk);
        buffers[nextOutput++] = [];
      }
    }
  }

  const source = new ReadableStream({
    async start(controller) {
      try {
        report(false, true);
        const connections = navigator.connection?.saveData ? 1 : 3;
        await Promise.all(Array.from({length: Math.min(connections, parts.length)}, () => worker(controller)));
        report(false, true);
        controller.close();
      } catch (error) {
        partError = error;
        download.abort(error);
        controller.error(error);
      }
    },
    cancel(reason) { download.abort(reason); }
  });
  const stream = gzip && typeof DecompressionStream === 'function'
    ? source.pipeThrough(new DecompressionStream('gzip')) : source;
  try {
    return await new Response(stream, {headers: {'Content-Type': 'application/octet-stream'}}).blob();
  } catch (error) {
    // Browsers may replace the original stream error when building the Blob.
    throw partError || error;
  }
};
