"""Render the two silent Act I inserts in 4:3 with FFmpeg and libx264."""
import argparse
import subprocess
from pathlib import Path

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--ffmpeg", default="ffmpeg")
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
art = root / "art/family-films"
assets = root / "RememberMeUnity/Assets"
existing = assets / "Resources/KitchenChapter/Art"
destination = assets / "StreamingAssets/FamilyFilms"
destination.mkdir(parents=True, exist_ok=True)
fps = 24

# Each shot lists its painting, panel, frame count, and the anchor for the push in.
films = {
    "TwoCups": [(art / "two-cups.jpg", "top", 68, .72, .48),
                (art / "two-cups.jpg", "bottom", 88, .79, .38)],
    "TheFold": [(existing / "DadDoor41.bytes", None, 48, .45, .72),
                (art / "the-fold.jpg", "top", 54, .62, .26),
                (art / "the-fold.jpg", "bottom", 64, .62, .26),
                (existing / "PhotoCornerBent57.bytes", None, 44, .62, .26)],
}

for title, shots in films.items():
    inputs, filters = [], []
    for index, (image, panel, frames, x, y) in enumerate(shots):
        inputs.extend(["-i", str(image)])
        crop = {"top": "crop=iw:ih/2:0:0,", "bottom": "crop=iw:ih/2:0:ih/2,", None: ""}[panel]
        # Oversample before moving the camera so the hand and the crease stay steady.
        zoom = f"1+0.035*(1-cos(PI*on/{frames-1}))/2"
        filters.append(f"[{index}:v]{crop}scale=3072:2304,setsar=1,"
                       f"zoompan=z='{zoom}':x='(iw-iw/zoom)*{x}':y='(ih-ih/zoom)*{y}'"
                       f":d={frames}:s=960x720:fps={fps},format=yuv420p[v{index}]")
    sequence = "".join(f"[v{i}]" for i in range(len(shots)))
    end_frame = sum(shot[2] for shot in shots) - 7
    filters.append(f"{sequence}concat=n={len(shots)}:v=1:a=0,"
                   f"fade=in:s=0:n=6,fade=out:s={end_frame}:n=6[out]")
    subprocess.run([args.ffmpeg, "-y", "-hide_banner", "-loglevel", "error", *inputs,
                    "-filter_complex", ";".join(filters), "-map", "[out]", "-an",
                    "-c:v", "libx264", "-profile:v", "main", "-level", "3.1",
                    "-crf", "18", "-movflags", "+faststart", str(destination / (title + ".mp4"))],
                   check=True)
