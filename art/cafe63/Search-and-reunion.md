# Finding Eleanor and reopening the café

[简体中文](Search-and-reunion.zh-CN.md)

The two full-resolution PNGs alongside this note are the generation masters. The transparent, editable game exports are in `RememberMeUnity/Assets/StreamingAssets/Cafe63`. Ship the PNGs with their Unity metadata. The scene loads them at runtime on Windows and in the browser.

## Search props

The 1536 × 1024 source is a three-column, two-row arrangement. The 768 × 512 straight-alpha export retains this grid. Every runtime tile measures 256 × 256 px, with bilinear filtering and pivot (0.5, 0.12). The surrounding pixels are transparent. To update a single prop, use that cell in the exported sheet as its alignment reference.

| Top row | Middle column | Right column |
|---|---|---|
| Blue knitted tea cosy, dining windowsill | Folded child's green coat, Eleanor's lap | Kraft biscuit parcel with twine, separate from Dad's plate |
| Wooden doorstop, parlor jamb | Mom's white ceramic teapot | The same white pot with the blue cosy fitted over it |

Use the existing game room paintings and stove, table and chair silhouettes as references. Match gently painted, tactile household objects in cool evening light, viewed from slightly overhead, clear at 30–50 px. The handle and spout must protrude from the cosy on the covered pot. Keep each object isolated and aligned to its own cell, with no letterforms, scenery or cast shadow across cell boundaries. The edited alpha in the game export is authoritative, including the isolated tea-cosy knitting.

`CafeHouse63.PropTile63` reads rows from the top. The doorstop and tea things inherit house weather using `BindRoomLayer`; door seam light is emissive. Objects rest on already accessible furniture or floors. Their investigation standing marks are declared separately in `CafeFold63` and `CafeSearch63`.

## Dad at the café table

Reference `RememberMeUnity/Assets/Resources/KitchenChapter/Art/FatherV3.png` and the character's normal forward stride. The 1024 × 1536 generated source retains the family game's painted face, tousled short brown hair, charcoal suit, cream shirt and subdued tie. Dad sits in three-quarter view on a small armless wooden chair and holds Grace's little crooked biscuit. His bent knees, visible shoes and the chair under his hips distinguish this pose at room scale.

The game export trims transparent margins around the head, feet and chair and scales proportionally to a maximum height of 480 px. Export as RGBA PNG with bilinear filtering and center-bottom pivot. The complete figure and chair are one layer so his feet and bent legs stay attached. His blue-rimmed plate is a separate existing prop, drawn empty after he sits to eat. See `CafeReopen63.SetReunionRoom63` for the restoration flags, family seating and depth. Reopening persists when Grace returns to the same room.

In the playable room, the table spans 182 scene pixels. The prop baseline is 71 scene pixels above the table's feet. Cloth, sign, biscuit tray, plate and teapot then receive their individual offsets. The new table and chairs have floor collision only along their feet.
