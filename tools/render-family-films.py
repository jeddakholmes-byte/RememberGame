"""Render the two silent Act I inserts in 4:3 with FFmpeg and libx264."""
import argparse
import json
import subprocess
from pathlib import Path

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--ffmpeg", default="ffmpeg")
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
assets = root / "RememberMeUnity/Assets"
existing = assets / "Resources/KitchenChapter/Art"
destination = assets / "StreamingAssets/FamilyFilms"
destination.mkdir(parents=True, exist_ok=True)
fps = 24

timeline = json.loads((destination / "FamilyFilms.json").read_text())["films"]
for film in timeline:
    title = film["title"]
    shots = film["shots"]
    inputs, filters = [], []
    for index, shot in enumerate(shots):
        source = shot["source"]
        image = destination / source if source.endswith(".jpg") else existing / (source + ".bytes")
        panel, frames, x, y = (shot[key] for key in ("panel", "frames", "x", "y"))
        inputs.extend(["-i", str(image)])
        crop = {"top": "crop=iw:ih/2:0:0,", "bottom": "crop=iw:ih/2:0:ih/2,", "full": ""}[panel]
        # Oversample before moving the camera so the hand and the crease stay steady.
        zoom = f"1+0.035*(1-cos(PI*on/{frames-1}))/2"
        filters.append(f"[{index}:v]{crop}scale=3072:2304,setsar=1,"
                       f"zoompan=z='{zoom}':x='(iw-iw/zoom)*{x}':y='(ih-ih/zoom)*{y}'"
                       f":d={frames}:s=960x720:fps={fps},format=yuv420p[v{index}]")
    sequence = "".join(f"[v{i}]" for i in range(len(shots)))
    end_frame = sum(shot["frames"] for shot in shots) - 7
    filters.append(f"{sequence}concat=n={len(shots)}:v=1:a=0,"
                   f"fade=in:s=0:n=6,fade=out:s={end_frame}:n=6[out]")
    subprocess.run([args.ffmpeg, "-y", "-hide_banner", "-loglevel", "error", *inputs,
                    "-filter_complex", ";".join(filters), "-map", "[out]", "-an",
                    "-c:v", "libx264", "-profile:v", "main", "-level", "3.1",
                    "-crf", "18", "-movflags", "+faststart", str(destination / (title + ".mp4"))],
                   check=True)
