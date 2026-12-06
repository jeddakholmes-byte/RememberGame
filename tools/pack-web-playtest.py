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
args = parser.parse_args()
assert re.fullmatch(r"v\d+(?:\.\d+)*", args.version), args.version
build = f"Build/{args.version.replace('.', '-')}"
destination = args.output / build
destination.mkdir(parents=True, exist_ok=True)

data, = (args.input / "Build").glob("*.data.unityweb")
part_size = 8 * 1024 * 1024
digest = hashlib.sha256()
parts = []
with data.open("rb") as source:
    while block := source.read(part_size):
        part = f"{build}/{data.name}.part{len(parts) + 1:02d}"
        (args.output / part).write_bytes(block)
        parts.append(part)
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

page = (args.input / "index.html").read_text(encoding="utf-8")
page, count = re.subn(r"const buildRevision = '[^']+'", f"const buildRevision = '{args.version}-hearth'", page)
assert count == 1
page = page.replace("<h1>Remember Me — The Biggest One</h1>",
                    f"<h1>Remember Me — The Biggest One · {args.version}</h1>")
page = page.replace("Story%20Demo&amp;body=Story%20demo%20%282026-11-29%29",
                    f"{args.version}&amp;body=Remember%20Me%20{args.version}")
page = page.replace("'Build/", f"'{build}/")
page = page.replace("streamingAssetsUrl: 'StreamingAssets'", f"streamingAssetsUrl: '{build}/StreamingAssets'")
page, count = re.subn(r"dataUrl: '[^']+'", f"dataUrl: '{parts[0]}'", page)
assert count == 1
page = page.replace("  <script>", f'  <script src="{build}/{downloader}"></script>\n  <script>', 1)
start = page.index("    for (const key of ['dataUrl', 'frameworkUrl', 'codeUrl'])")
end = page.index("    canvas.addEventListener('pointerdown'", start)
loader = re.search(r"loader\.src = ('[^']+');", page)[1]
page = page[:start] + f"""    const dataParts = {json.dumps(parts)};
    const totalBytes = {data.stat().st_size};
    const partBytes = {part_size};
    // Unity requests its WASM after the data is assembled. Warm that request during the download.
    const wasmPreload = document.createElement('link');
    wasmPreload.rel = 'preload';
    wasmPreload.as = 'fetch';
    wasmPreload.crossOrigin = 'anonymous';
    wasmPreload.href = config.codeUrl;
    document.head.append(wasmPreload);
    const loader = document.createElement('script');
    loader.src = {loader};
""" + """    const loadingMessage = document.createElement('strong');
    const sessionMessage = document.createElement('small');
    loadingMessage.textContent = '正在准备在线试玩 / Preparing the browser game…';
    sessionMessage.textContent = '网页试玩无需安装。关闭标签页后，本次临时下载的游戏数据会自动清理。 / No app is installed. The temporary game download is released when you close this tab.';
    const loadingContent = document.createElement('div');
    loadingContent.className = 'loading-copy';
    loadingContent.append(loadingMessage, sessionMessage);
    loading.replaceChildren(loadingContent);
    config.cacheControl = () => 'no-store';
    function showLoadFailure(error) {
      loadingMessage.textContent = '游戏加载失败 / The game could not load';
      const retry = document.createElement('button');
      retry.type = 'button';
      retry.textContent = '重试下载 / Retry';
      retry.onclick = () => location.reload();
      loadingContent.append(retry);
      console.error(error);
    }
    loader.onerror = () => showLoadFailure(new Error('Game loader download failed'));
    loader.onload = async () => {
      let dataObjectUrl;
      try {
        const mb = bytes => (bytes / 1048576).toFixed(1);
        const payload = await downloadPlaytestData(dataParts, partBytes, totalBytes, (bytes, retrying) => {
          const percentage = Math.floor(100 * bytes / totalBytes);
          loadingMessage.textContent = `${retrying ? '正在重试 / Retrying' : '正在下载游戏 / Downloading the game'} · ${mb(bytes)} / ${mb(totalBytes)} MB (${percentage}%)`;
        });
        dataObjectUrl = URL.createObjectURL(payload);
        config.dataUrl = dataObjectUrl;
        await createUnityInstance(canvas, config, (progress) => {
          loadingMessage.textContent = `正在启动游戏 / Starting the game · ${Math.round(100 * progress)}%`;
        });
        loading.hidden = true;
        canvas.focus({ preventScroll: true });
      } catch (error) {
        showLoadFailure(error);
      } finally {
        if (dataObjectUrl) URL.revokeObjectURL(dataObjectUrl);
      }
    };
""" + page[end:]
(args.output / "index.html").write_bytes(page.encode("utf-8"))
for file in destination.iterdir():
    assert file.stat().st_size < 50 * 1024 * 1024, file
print("UNITY_WEB_DATA_SHA256", digest.hexdigest())
