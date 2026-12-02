**English** · [简体中文](README.zh-CN.md)

# Family café props

`Counter-master.png` is the original transparent 4 × 3 artwork generated for the café. The art direction called for isolated household objects in muted window light, with distinct outlines, a five-point indentation, one crooked point, an empty blue-rimmed plate and a blank wooden sign. The game adds the chosen shop name to the sign. The same biscuit crops appear on the worktop, the serving tray and Dad’s plate.

The cells read across each row.

| Row | 1 | 2 | 3 | 4 |
| --- | --- | --- | --- | --- |
| 1 | Raw dough | Centred star | Crooked star | Baking tray |
| 2 | Blue-rimmed plate | Paper bag | Open tin | Wrapped halves |
| 3 | Wooden sign | Blue cloth | Button dish | Scissors |

Run `python3 pack-counter.py` with Pillow from any working directory. It writes `Assets/StreamingAssets/Cafe63/Counter.png` and prints the twelve pixel rectangles used by `counterPieces63` in `CafeObjects63.cs`. If you change the silhouettes, update those rectangles. The original standing poses in `Assets/Art/Actors/Grandpa/0.png` and `Assets/Art/Actors/Mom/0.png` are copied unchanged into the same streaming folder. Keep the entire folder when packaging Windows or WebGL.
