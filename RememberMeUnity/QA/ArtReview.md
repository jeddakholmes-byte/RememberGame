**English** · [简体中文](ArtReview.zh-CN.md)

# Remember Me · Artwork and playtest notes

Branch `feature/remember-me-art` starts at [8c133d2](https://github.com/jeddakholmes-byte/RememberGame/commit/8c133d2659b971cc1e72c2a4603a689339bc4661). The story follows Eleanor and Grace from the keepsake box to the glasshouse and back to the sofa. The older pursuit is available through a separate test entry.

## Runtime gallery

The frames below come from the macOS test player at 1280 × 800. Each link opens a complete game frame.

| Beginning | Bakery | Home |
| --- | --- | --- |
| [![Cover](Reference/ArtReview/Cover.jpg)](Reference/ArtReview/Cover.jpg) | [![Tins](Reference/ArtReview/Pantry.jpg)](Reference/ArtReview/Pantry.jpg) | [![Music box](Reference/ArtReview/Listen.jpg)](Reference/ArtReview/Listen.jpg) |
| [![Cemetery](Reference/ArtReview/Cemetery.jpg)](Reference/ArtReview/Cemetery.jpg) | [![Orders](Reference/ArtReview/Orders.jpg)](Reference/ArtReview/Orders.jpg) | [![Map](Reference/ArtReview/Map.jpg)](Reference/ArtReview/Map.jpg) |
| [![Family memory](Reference/ArtReview/Flashback.jpg)](Reference/ArtReview/Flashback.jpg) | [![Mixing](Reference/ArtReview/Mix.jpg)](Reference/ArtReview/Mix.jpg) | [![Glasshouse](Reference/ArtReview/Greenhouse.jpg)](Reference/ArtReview/Greenhouse.jpg) |

## What changed

- Seven transparent illustrations have new artwork. The journal, ribbon, parcel, daisies, lilies, lantern and butterfly share the existing pivots and IDs. Each PNG has twice its former width and height, with 192 pixels per unit in place of 96. [Reference paths and painting prompts](Paint-prompts.json) identify the originals at the base commit.
- The other 557 images keep their drawings. The import and playback paths use ten palettes for skin, paper, wood, night scenes and other surfaces. Import processing limits sharpening near strong outlines. Streamed plates get a single color pass and release their CPU pixel buffers.
- Grace and the family have contact shadows at their feet. The kitchen figure retains its own shadow. Window light follows the room, including across furniture. The title, dialogue, item panel and bakery use dark green, warm paper and blue accents.
- In the maze, **R** briefly lights a butterfly along an open passage. **M** or a click toggles the explored route. Gold marks Grace, blue marks discovered memories. Unvisited paths stay hidden.

## Reproduction

Use an isolated editor project for [VerifyPaint.cs](VerifyPaint.cs). Place it under `Assets/Editor`, copy [PaintedArtwork.cs](../Assets/Scripts/PaintedArtwork.cs) to `Assets`, and pass `-executeMethod VerifyPaint.Run -auditSource /absolute/path/to/RememberMeUnity/Assets` to the editor in batch mode.

The audit decoded 572 images and checked 276,907,116 pixels across 535 imported and 29 streamed images. The ten groups contain 311 character sheets or frames, 21 portraits, 103 objects, 26 rooms, 23 night images, 8 garden images, 14 bakery images, 44 story illustrations, 7 photos and 7 dawn images. The template, two references, shadow, door mask, handwriting timing, inventory grid and floor plan retain their original values. The audit checks the paint pass against its input, including alpha and invisible pixels. The seven repaints have new contours.

For the browser test, point `REMEMBER_WEB_ROOT` at the directory containing the playtest index, set `REMEMBER_PLAYWRIGHT` and `REMEMBER_BROWSER` if needed, and run `node RememberMeUnity/QA/Verify-Web.cjs` from the repository root. The full check uses an isolated local server and an empty browser profile.

## Regression coverage

| Area | What to verify |
| --- | --- |
| Story | Three title lighting variants in two languages, prologue, cemetery, family flashback, handoff and return to the sofa. Check both sofa choices, natural credits and skip. |
| Bakery | Complete all five trays, five orders and stirring. Early timeouts offer only available actions. Waiting for Eleanor disables stirring. Reading a story card pauses timing and returns focus to the ingredient. |
| Saves | Restart the process for each of eight slots. An older empty kitchen checkpoint stays in the room. A mid-pair checkpoint restores its tin state. |
| House | Walk 24 door directions in 12 rooms. Restore the maze, listen for the butterfly, toggle the route and complete six memories. |
| Older pursuit | Start the preview with storm and distortion. Test both the porch and three-photo rescue. Rain continues when Dad calms down and distortion stops. |

## Test results

Local Chrome completed a fresh WebGL game, all five family orders, six memories, the glasshouse and the sofa. It played the 131.11-second credits to the [end card](Reference/ArtReview/Web-End.png), navigated away and reopened the completed slot through Load Game. The final markers were `V63_WEB_CAFE_SLOT_REOPENED: count_to_two` and `V63_WEB_ROUTE_PASS`. The Mac and WebGL input inventories matched on all 46 changed Unity asset and source files.

Across the builds, 24 build and regression checks passed. The 287 captures passed PNG integrity and resolution checks. The two legacy pursuit checks and the music loop check were retained from the preceding test builds. The final local WebGL route ran separately.

The local Apple silicon player finished the full route and the `count_to_two` ending in 353 seconds. The 131.11-second credits completed naturally. The `quiet_sit` run took 130 seconds including the bakery and the skip button. A separate run skipped orders and used Escape during the credits. All eight save slots reopened in separate processes. The 1920 × 1080 run verified 12 rooms, 24 door directions and six title views. Two older chase routes passed separate native checks.

The local download tests passed all five scenarios, including an interrupted part, a corrupt response, a fallback download and reuse of finished parts. A separate routing check resolved 52 historical and current entries to the existing public v77 version. These checks do not measure public network speed.

## Test environment and remaining scope

The test machine ran Apple silicon macOS with Unity 2022.3.20f1c1. Disposable copies used matching engine packages and the older `Rigidbody2D.velocity` API. The branch retains Unity 6000.6.1f1 and the original package settings. Test saves were isolated. The public build, release manifests and archived players remain unchanged.

A narrow portrait stress layout clipped four long Chinese strings. Three have no identified active call site and the fourth fits its actual bakery panel. Retest these lines if moving them into the portrait layout. The Unity 6 editor, Windows, public CDN and other browsers still need release testing.
