import argparse
import hashlib
import json
import re
import shutil
from pathlib import Path

parser = argparse.ArgumentParser(description="Prepare a Unity WebGL playtest for GitHub Pages.")
parser.add_argument("input", type=Path, help="Unity WebBuild output directory")
parser.add_argument("output", type=Path, help="Directory for the prepared playtest")
parser.add_argument("version", help="Release version such as v55.1")
parser.add_argument("--revision", help="Cache identifier for a rebuild at the same public version")
args = parser.parse_args()
assert re.fullmatch(r"v\d+(?:\.\d+)*", args.version), args.version
build = f"Build/{args.version.replace('.', '-')}"
destination = args.output / build
destination.mkdir(parents=True, exist_ok=True)

data, = (args.input / "Build").glob("*.data.unityweb")
part_size = 8 * 1024 * 1024
digest = hashlib.sha256()
parts = []
part_hashes = []
with data.open("rb") as source:
    while block := source.read(part_size):
        part = f"{build}/{data.name}.part{len(parts) + 1:02d}"
        (args.output / part).write_bytes(block)
        parts.append(part)
        part_hashes.append(hashlib.sha256(block).hexdigest())
        digest.update(block)

rebuilt = hashlib.sha256()
for part in parts:
    with (args.output / part).open("rb") as source:
        while block := source.read(1024 * 1024):
            rebuilt.update(block)
assert rebuilt.digest() == digest.digest()
for file in (args.input / "Build").iterdir():
    if file.is_file() and file != data:
        shutil.copy2(file, destination / file.name)
shutil.copy2(args.input / "Tinos-LICENSE.txt", args.output / "Tinos-LICENSE.txt")
streaming = args.input / "StreamingAssets"
if streaming.is_dir():
    shutil.copytree(streaming, destination / "StreamingAssets", dirs_exist_ok=True)
downloader = "web-playtest-download.js"
shutil.copy2(Path(__file__).with_name(downloader), destination / downloader)
repo_root = Path(__file__).resolve().parent.parent
web_source = repo_root / "house-review/game"
for name in ("loading-music.js", "opening-web.mp3"):
    shutil.copy2(web_source / name, args.output / name)

page = (args.input / "index.html").read_text(encoding="utf-8")
if 'id="desktop-notice"' not in page:
    # An existing Unity export still has valid build settings and asset names.
    template = repo_root / "RememberMeUnity/Assets/WebGLTemplates/RememberMePages/index.html"
    shell = template.read_text(encoding="utf-8")
    settings, launch = "    const buildRevision =", "    document.body.append(loader);"
    page = shell[:shell.index(settings)] + page[page.index(settings):page.index(launch)] + shell[shell.index(launch):]
revision = json.dumps(args.revision or f"{args.version}-hearth")
page, count = re.subn(r"const buildRevision = '[^']+'", lambda _: f"const buildRevision = {revision}", page)
assert count == 1
page = page.replace("<h1>Remember Me — The Biggest One</h1>",
                    f"<h1>Remember Me — The Biggest One · {args.version}</h1>")
page = page.replace("Story%20Demo&amp;body=Story%20demo%20%282026-11-29%29",
                    f"{args.version}&amp;body=Remember%20Me%20{args.version}")
page = page.replace('<nav aria-label="Playtest feedback">',
                    '<nav aria-label="Project links"><a href="../../showcase/">项目介绍 / About</a>')
page = page.replace("'Build/", f"'{build}/")
page = page.replace("streamingAssetsUrl: 'StreamingAssets'", f"streamingAssetsUrl: '{build}/StreamingAssets'")
page, count = re.subn(r"dataUrl: '[^']+'", f"dataUrl: '{parts[0]}'", page)
assert count == 1
loading_query = args.revision or f"{args.version}-hearth"
start = page.index("    for (const key of ['dataUrl', 'frameworkUrl', 'codeUrl'])")
end = page.index("    canvas.addEventListener('pointerdown'", start)
loader = re.search(r"loader\.src = ('[^']+');", page)[1]
downloader_source = (destination / downloader).read_text(encoding="utf-8").rstrip()
page = page[:start] + f"""    const dataParts = {json.dumps(parts)};
    const totalBytes = {data.stat().st_size};
    const partBytes = {part_size};
    const revisionQuery = '?build=' + encodeURIComponent(buildRevision);
    const downloadParts = dataParts.map(part => part + '?data={digest.hexdigest()}');
    const partHashes = {json.dumps(part_hashes)};
    const mirror = "https://cdn.jsdelivr.net/gh/jeddakholmes-byte/RememberGame@main/house-review/game/";
    config.frameworkUrl += revisionQuery;
    config.codeUrl += revisionQuery;
    // Unity requests its WASM after the data is assembled. Warm that request during the download.
    const wasmPreload = document.createElement('link');
    wasmPreload.rel = 'preload';
    wasmPreload.as = 'fetch';
    wasmPreload.crossOrigin = 'anonymous';
    wasmPreload.href = config.codeUrl;
    const loader = document.createElement('script');
    loader.src = {loader} + revisionQuery;
{downloader_source}
    const importMusic = () => import('./loading-music.js?v={loading_query}');
""" + """    const loadingStatus = document.createElement('strong');
    loadingStatus.id = 'loading-message';
    const sessionMessage = document.createElement('small');
    const waitingNote = document.createElement('p');
    waitingNote.className = 'waiting-note';
    waitingNote.setAttribute('aria-hidden', 'true');
    const waitingLines = [
      ['一段回忆正在向你走来。', 'A memory is finding its way to you.'],
      ['雨落在窗上，屋里还亮着一盏灯。', 'Rain touches the window. A lamp is still lit inside.'],
      ['再等一小会儿，八音盒就要响了。', 'In a little while, the music box will play.'],
      ['厨房里，面团还在等我们。', 'In the kitchen, the dough is waiting for us.'],
    ];
    let waitingIndex = 0;
    function showWaitingLine() {
      const [chinese, english] = waitingLines[waitingIndex++ % waitingLines.length];
      const line = document.createElement('span');
      line.lang = 'zh-CN';
      line.textContent = chinese;
      waitingNote.replaceChildren(line, document.createElement('br'), document.createTextNode(english));
    }
    showWaitingLine();
    const waitingTimer = setInterval(showWaitingLine, 6500);
    loadingStatus.textContent = '正在准备在线试玩 / Preparing the browser game…';
    sessionMessage.textContent = '已下载的资源可由浏览器复用。 / Your browser can reuse downloaded game files on later visits.';
    const loadingContent = document.createElement('div');
    loadingContent.className = 'loading-copy';
    const headphoneTip = loading.querySelector('.headphone-tip');
    loadingContent.append(loadingStatus, waitingNote);
    if (headphoneTip) loadingContent.append(headphoneTip);
    loadingContent.append(sessionMessage);
    loading.replaceChildren(loadingContent);
    let stopLoadingMusic;
    config.cacheControl = () => 'no-store';
    function showLoadFailure(error, message, guidance) {
      stopLoadingMusic?.();
      clearInterval(waitingTimer);
      waitingNote.remove();
      loadingStatus.textContent = message;
      sessionMessage.textContent = guidance;
      const details = document.createElement('small');
      details.textContent = String(error.message || error);
      const retry = document.createElement('button');
      retry.type = 'button';
      retry.textContent = '重新加载 / Reload';
      retry.onclick = () => location.reload();
      loadingContent.append(details, retry);
      console.error(error);
    }
    function downloadFailed(error) {
      showLoadFailure(error, '游戏资源下载中断 / Game download interrupted',
        '网络恢复后可以重新加载。浏览器会尝试复用已下载的分片。 / Reload when your connection returns. Your browser can reuse completed parts.');
    }
    const graphics = document.createElement('canvas').getContext('webgl2');
    if (!graphics) {
      showLoadFailure(new Error('WebGL 2 is unavailable'), '浏览器无法启动游戏画面 / WebGL 2 is unavailable',
        '请在电脑浏览器中开启图形加速，或换一个支持 WebGL 2 的浏览器。 / Enable graphics acceleration or try a desktop browser with WebGL 2.');
      return;
    }
    graphics.getExtension('WEBGL_lose_context')?.loseContext();
    document.head.append(wasmPreload);
    importMusic().then(() => {
      if (!loading.hidden && waitingNote.isConnected)
        stopLoadingMusic = globalThis.startLoadingMusic?.(loadingContent, sessionMessage);
    }).catch(error => console.warn(error));
    loader.onerror = () => showLoadFailure(new Error('WebGL loader · ' + loader.src.split('?')[0]),
      '启动脚本下载失败 / Game loader unavailable',
      '浏览器无法读取启动脚本。请重新打开试玩页。 / Reopen the playtest to retry the startup script.');
    loader.onload = async () => {
      let dataObjectUrl;
      let starting = false;
      try {
        const mb = bytes => (bytes / 1048576).toFixed(1);
        const payload = await downloadPlaytestData(downloadParts, partBytes, totalBytes, (bytes, retrying) => {
          const percentage = Math.floor(100 * bytes / totalBytes);
          loadingStatus.textContent = `${retrying ? '正在重试 / Retrying' : '正在下载游戏 / Downloading the game'} · ${mb(bytes)} / ${mb(totalBytes)} MB (${percentage}%)`;
        }, USE_NATIVE_GZIP, {hashes: partHashes, mirror});
        dataObjectUrl = URL.createObjectURL(payload);
        config.dataUrl = dataObjectUrl;
        starting = true;
        await createUnityInstance(canvas, config, (progress) => {
          loadingStatus.textContent = `正在启动游戏 / Starting the game · ${Math.round(100 * progress)}%`;
        });
        loading.hidden = true;
        stopLoadingMusic?.();
        clearInterval(waitingTimer);
        canvas.focus({ preventScroll: true });
      } catch (error) {
        if (starting) {
          showLoadFailure(error, '游戏启动失败 / The game could not start',
            '请关闭占用内存的标签页并重新加载。反馈时请附上下面的错误信息。 / Close other tabs and reload. Include the error below if you send feedback.');
        } else {
          downloadFailed(error);
        }
      } finally {
        if (dataObjectUrl) URL.revokeObjectURL(dataObjectUrl);
      }
    };
""" + page[end:]
with data.open("rb") as payload:
    page = page.replace("USE_NATIVE_GZIP", "true" if payload.read(2) == b"\x1f\x8b" else "false")
(args.output / "index.html").write_bytes(page.encode("utf-8"))
for file in destination.iterdir():
    assert file.stat().st_size < 50 * 1024 * 1024, file
print("UNITY_WEB_DATA_SHA256", digest.hexdigest())
