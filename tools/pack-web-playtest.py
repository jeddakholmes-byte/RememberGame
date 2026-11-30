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
digest = hashlib.sha256()
parts = []
with data.open("rb") as source:
    while block := source.read(46 * 1024 * 1024):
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

page = (args.input / "index.html").read_text(encoding="utf-8")
page, count = re.subn(r"const buildRevision = '[^']+'", f"const buildRevision = '{args.version}-hearth'", page)
assert count == 1
page = page.replace("<h1>Remember Me — The Biggest One</h1>",
                    f"<h1>Remember Me — The Biggest One · {args.version}</h1>")
page = page.replace("Story%20Demo&amp;body=Story%20demo%20%282026-11-29%29",
                    f"{args.version}&amp;body=Remember%20Me%20{args.version}")
page = page.replace("'Build/", f"'{build}/")
page, count = re.subn(r"dataUrl: '[^']+'", f"dataUrl: '{parts[0]}'", page)
assert count == 1
start = page.index("    loader.onload = () => {")
end = page.index("    canvas.addEventListener('pointerdown'", start)
page = page[:start] + f"    const dataParts = {json.dumps(parts)};\n" + """    loader.onload = async () => {
      let dataObjectUrl;
      try {
        let downloaded = 0;
        loading.textContent = `Downloading game data… 0/${dataParts.length}`;
        const chunks = await Promise.all(dataParts.map(async (part) => {
          const response = await fetch(`${part}?build=${encodeURIComponent(buildRevision)}`);
          if (!response.ok) throw new Error(`Game data download failed (${response.status}).`);
          const chunk = await response.blob();
          loading.textContent = `Downloading game data… ${++downloaded}/${dataParts.length}`;
          return chunk;
        }));
        dataObjectUrl = URL.createObjectURL(new Blob(chunks, {type: 'application/octet-stream'}));
        config.dataUrl = dataObjectUrl;
        await createUnityInstance(canvas, config, (progress) => {
          loading.textContent = `Loading Remember Me… ${Math.round(100 * progress)}%`;
        });
        loading.hidden = true;
        canvas.focus({ preventScroll: true });
      } catch (error) {
        loading.style.whiteSpace = 'pre-wrap';
        loading.textContent = `The game could not start.\\n${String(error)}\\nBuild: ${buildRevision}`;
        console.error(error);
      } finally {
        if (dataObjectUrl) URL.revokeObjectURL(dataObjectUrl);
      }
    };
""" + page[end:]
(args.output / "index.html").write_text(page, encoding="utf-8", newline="\n")
for file in destination.iterdir():
    assert file.stat().st_size < 50 * 1024 * 1024, file
print("UNITY_WEB_DATA_SHA256", digest.hexdigest())
