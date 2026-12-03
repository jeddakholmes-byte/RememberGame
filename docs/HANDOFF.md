**English** · [简体中文](HANDOFF.zh-CN.md)

# v70 collaboration handoff

The Unity project on this branch updates all three bakery games and the route through the displaced house. Pairing and orders restore the original tray and recipe-card layouts. Lid lifts, matched pairs, ingredient selection and plated dishes have short motion cues. The pantry turns and order dialogue pause their clocks. Grandma races from the right bowl and wins the opening heat. The player controls Grace at the left bowl and wins each of the three rounds to move on. The public play links and downloads are recorded in [release.json](../release.json).

The bakery scenes draw on ADKS items 6, 7, 9, 15, 17, 19, 22, 24 and 30. Grandma mentions the doctor's suggestion to talk through her worries. She identifies the shaking as a separate issue when her spoon slips. Dad responds to her childhood memory by offering to share his scone. Grace leaves the picture card visible while she and Grandma finish the order.

In the displaced house, Dad recalls the fun of the stirring race and Mom tells Grace about Grandma’s market stall. The maze uses these memories as directions. Grace listens for a reply to two taps, follows the blue ribbon and turns up the familiar glasshouse lamp. These scenes use DAS items 1, 10, 11, 12 and 15 and reuse the project’s paintings and character art.

The foyer prompt uses the painted door sill. The argument memory positions Grace during the fade and moves her away from the latch with her walking animation. Ordinary travel uses the same painted-floor speed in both acts. Maze movement keeps its faster pace.

# v69 release

The Windows and browser editions share the v69 story and scene updates. Historical play entries lead to v69.

[Release notes and painting references](../RememberMeUnity/Docs/Release69.md) · [Windows QA](handoff/v69-native-verification.log) · [Browser QA](handoff/v69-browser-verification.log)

# v68 Windows release

The Windows release adds illustrated care memories, adaptive bakery timers and a skippable photo montage. GitHub Pages continues to serve v67.

[v68](../RememberMeUnity/Docs/Release68.md) · [Windows QA](handoff/v68-native-verification.log)

# v67 contributor handoff

The active Unity project is RememberMeUnity. v67 repairs the night and cemetery transitions, bakery activities, maze guidance and sofa ending. [Changes and painting references](../RememberMeUnity/Docs/Release67.md) · [Play](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v67.html) · [Release](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v67)

[Windows QA](handoff/v67-native-verification.log) · [Web QA](handoff/v67-browser-verification.log)

## v63 family café source

Start with [the family café walkthrough](../RememberMeUnity/Docs/FamilyCafe63.md) for the current Unity source. The Windows playtest was packaged from game commit `d998493bcb15124c692107ead0d5828e6a35d211` and run on Apple Silicon using Wine and DXMT. Test runs reached both sofa endings and the care card, exercised each packing choice and both places to find Eleanor, and reopened eight save states across processes. At the time of that build, the public browser version was v62. Unity WebGL export and browser gameplay testing for v63 are pending.

The family story preview and its recording below document an earlier revision.

## Family story preview

At the funeral breakfast, Mom leaves a cream cup at the empty chair. Her hand comes to rest on bare wood beside her own blue mug. Later, after Mom leads Grace away from the argument, Dad smooths the bent corner of a photograph. Both films are skippable. Their painted panels, shot order and timing live in `RememberMeUnity/Assets/StreamingAssets/FamilyFilms`. The rendering script also produces their H.264 versions. [Story and design notes](../script/FamilyStory.md) · [Film renderer](../tools/render-family-films.py)

The crooked star biscuit carries a clue between visits. Grace gives it to Dad, who promises to save half for Eleanor. Coming back through the kitchen door, she finds his empty study and the biscuit still whole. The player can compare the rain tapping at the window with the knock at the door, listen again, then answer on wood and brass. A missed reply leaves a longer pause before the pattern repeats. Grace describes the rain in dialogue, and each tap at the door has a text cue. [Interaction guide](../RememberMeUnity/Docs/Interaction.md)

### Recorded Windows playthrough

The local Windows x64 preview uses the v62 Unity Mono player with the branch’s managed game code and story assets. A recording driver walked Grace through normal collision and interaction points on an Apple Silicon Mac running Wine and DXMT. One continuous run went from launch through the cemetery, kitchen, wrong study, porch, garden and sofa ending. Both films ran in the game’s painted-panel fallback mode. The recording preserves the original game audio. Its 20,486 captured frames produced a 12:46.23 MP4 at 960 × 720 and 30 fps with 14 chapters. The full H.264 picture and stereo AAC soundtrack decoded to the end. Chrome playback checks covered startup, a seek to the wrong study and the ending. [Chapter times, chosen route and MP4 checksum](handoff/family-story-preview-route.json)

To inspect the repaired hand, jump to the breakfast film at 01:22 in the recording. The wrong room appears at 08:26, the door reply begins at 08:40 and Grace sits beside Dad at 12:21.

### Platform and opening-screen checks

The source preview compiled with Windows and WebGL defines against the v62 managed assemblies. Standalone Chrome decoding covered all 156 frames of *Two Cups* and 210 of *The Fold*. A playback harness exercised completion, keyboard and mouse skip, timeout and decoder-error recovery. End-to-end evidence for this revision covers the Windows player and the recorded route. A new Unity WebGL build and browser playthrough are still pending. The public play link and release downloads at the top of this page point to v62.

The full recording predates two opening-screen changes. The first gives “Remembering is God’s punishment for humanity.” its own black screen before the menu and protects its reading time during slow startup. The new 1448 × 1086 cover picks up the name-writing scene. In cool window light, the tied wooden box bears GRACE, a handwritten Grace lies on the slip in front, and the blue checked cloth sits at the right. The artist used the existing `WriteGrace57` and `NamedParcel41` panels as references. A separate 14.25-second capture (423 source frames) followed the revised title sequence through New Game to Grace’s first line, “…Grandma?” Of the 691,200 pixels in the epigraph frame, 687,679 were pure black. The remaining pixels were confined to the line of text. The menu screenshot matched the screenshot from the local Windows distribution byte for byte. The route record includes SHA-256 checksums for the cover, title clip and Windows ZIP.

## Published v62 material

- Project: RememberMeUnity/, Unity 6000.6.1f1.
- [Complete story and walkthrough](../RememberMeUnity/Docs/CompleteStory.md), including optional discoveries, both pursuit routes and both epilogues.
- [Art and proportion acceptance](../RememberMeUnity/Docs/VisualContinuity.md); [changes and checks](../RememberMeUnity/Docs/Release62.md).
- Separate Windows, WebGL and Unity artwork/source archives. The source archive includes active assets without caches or obsolete players.

## Published v62 verification

Windows and Chrome full routes, normal browser startup, twelve-room framing, 24 doorway ends, both pursuit resolutions, both epilogues, save/load, sound controls and low-frame-rate garden movement passed. Matching day/night parlor paintings were compared with runtime characters, wall geometry, door scale, light/weather and story context. ZIP CRC, source-asset hashes and delivery SHA-256 passed.

Source: `c268b78ef1d00f8165657c14d0359d0eef9945c9`.

[Browser log](handoff/v62-browser-verification.log) · [Windows log](handoff/v62-native-verification.log) · [Door/spatial log](handoff/v62-spatial-verification.log) · [GitHub cleanup manifest](handoff/v62-remote-cleanup-plan.json) · [Local cleanup receipt](handoff/v62-local-cleanup-delivery.json)

Obsolete payloads are removed from the current branch; historical play entries redirect. Published history remains in commits and Releases. Uncommitted old-checkout changes and unique garden materials were archived in the workspace .workbuddy/backup/2026-12-02/game-cleanup. For subsequent art changes, apply VisualContinuity, repeat affected routes and rebuild before publication under the owner’s instruction.
