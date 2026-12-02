"""Repack the original painted sprites and print Unity's bottom-left pixel rects."""
from pathlib import Path

from PIL import Image


source = Path(__file__).resolve().parent
project = source.parents[2]
destination = project / "Assets/StreamingAssets/Cafe63/Counter.png"
painting = Image.open(source / "Counter-master.png").convert("RGBA")
counter = Image.new("RGBA", (1152, 864))
width, height = painting.size
cells = []
for index in range(12):
    column, row = index % 4, index // 4
    original = (column * width // 4, row * height // 3,
                (column + 1) * width // 4, (row + 1) * height // 3)
    cutout = painting.crop(original)
    visible = cutout.getchannel("A").point(lambda a: 255 if a > 21 else 0)
    cutout = cutout.crop(visible.getbbox())
    cutout.thumbnail((272, 272), Image.Resampling.LANCZOS)
    x, y = column * 288, row * 288
    counter.alpha_composite(cutout, (x + (288 - cutout.width) // 2,
                                     y + (288 - cutout.height) // 2))
    alpha = counter.crop((x, y, x + 288, y + 288)).getchannel("A")
    left, top, right, bottom = alpha.point(lambda a: 255 if a > 24 else 0).getbbox()
    cells.append((x + left, counter.height - y - bottom, right - left, bottom - top))

counter.save(destination, optimize=True)
print(destination.name, *cells, sep="\n")
