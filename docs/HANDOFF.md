**English** · [简体中文](HANDOFF.zh-CN.md)

# Contributor handoff

[Play v56.1](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v56.1.html). WebGL release data lives under a versioned `house-review/game/Build/` directory. Run the [packaging and deployment steps](DEPLOY.md), test an interrupted part and test the public link before publishing. Remove merged `publish/*` branches after checking for open pull requests. The release record links the playable page and verified Windows package.

Updated November 25, 2026. Start here, then read the [Unity project guide](../RememberMeUnity/README.md) and [interaction rules](../RememberMeUnity/Docs/Interaction.md).

Before the next upload, run node tools/check-repo.cjs and follow the [upload workflow](UPLOAD.md). release.json records the published version and its source commit.

Project documentation now provides 27 English/Chinese pairs, including the complete historical Act I reading copy and kitchen working draft. English files are the default entry. The upload preflight checks pairing and language links through tools/check-languages.cjs.

## Opening and painted artwork review

On a fresh launch the English epigraph fades into the title. E, Enter, Space or a click can shorten the hold. The memorial, family stills and dialogue portraits use Eleanor’s grey bob and drawn facial proportions. She is composed in the memorial and quick to joke while baking. The texture importer softens small variations within flat paint and reduces excess amber while retaining sprite coverage. Encoded kitchen illustrations receive the same finish on first load. UV and timing maps are excluded. The released v58 WebGL player predates these changes.

## Dining-room maze

In the shifting dining room, examine the table and steady the rocking plate with a corner of Dad’s recipe card, or listen at the west door and answer with two separate knocks. The door can be opened after either response. Captions identify the rhythm. The QA route checks both solutions and restores a save between knocks.

## Kitchen workstations

Open both tins and confirm when ready. Four slower folds lead to the shaping counter, the oven and a separate tasting interaction at the little table. The filled bowl, wooden spoon, stamp and cooling tray use existing painted art and room surfaces.

## Local v58 keepsake playtest

In Act II, try the star stamp in the kitchen, open Dad’s first spoon sketch again at his desk, and line up the bench photo beside the garden birdbath. Each discovery is optional and saves independently. The porch route also supplies the bench photo. The original main route and ending choices are available when all three are skipped.

## Uploaded work

| Material | Location or commit | Status |
| --- | --- | --- |
| November 24 kitchen, recipe and family-memory work | 63ffbf0, 563cb85, ab11d82 | Included in main and traceable through commit history |
| November 25 narrative, art and interaction fixes | 98c6c90 | Source, assets, .meta files, scenes and web output included in main |
| Bilingual READMEs, contribution workflow and screenshot organization | b81c9a7, 608e6c8 | Included in main |
| Active Unity project | RememberMeUnity/Assets, Packages, ProjectSettings | Ready to clone and open in Unity Hub |
| Published browser build | unity-v10/ | Publicly available through unity/ |
| Act II kitchen working draft v0.4 | [scene1_draft_2.md](../script/drafts/scene1_draft_2.md) | Added from the supplied local draft for implementation review |
| Side-fence proposal | [Preview](handoff/Cemetery-Side-Fence-Preview.png) | Uploaded for the user's replacement decision |
| Browser and public-entry evidence | [Full-route log](handoff/2026-11-25-browser-verification.log), [public-entry log](handoff/2026-11-25-public-verification.log) | Uploaded as concise verification records |
| Archive routing evidence | [Eight-entry check](handoff/2026-11-25-archive-verification.log) | Browser redirects preserve query parameters and fragments |

[Download v10 for Windows x64](https://github.com/jeddakholmes-byte/RememberGame/releases/download/v10-windows-x64/RememberMe-v10-Windows-x64.zip). Extract the entire ZIP and run RememberMe.exe.

## November 24–25 changes

- November 24 added the kitchen chapter, ingredients and recipes, Dad's cookie, family-memory clues, and the hallway and living-room sequence, published as v9.
- November 25 revised the cemetery's family interactions and four special headstones. The first music-box memory became an empty house, followed by a rainy walk home and the bedroom's second keepsake interaction.
- Bedroom furniture, rainy interiors and window views, ingredient illustrations and three visible recipe cards were added. Collision footprints and recovery for older saves inside furniture were corrected.
- The pause inventory and kitchen save/load were restored. The collected tray moved into inventory, and the water-door overlay was placed behind dialogue.
- Shared confirmation handling gained WASD menu navigation, recipe undo and progress retention. Scripted walking gained continuous poses and grounded soles. These changes shipped in v10.

## Verification

[Play v10](https://jeddakholmes-byte.github.io/RememberGame/unity-v10/) and use the player's Feedback link to report an issue.

Browser verification covers A/D horizontal navigation, W/S vertical navigation, both story routes, recipe undo, inventory and save/load, water-door recovery, Grandma's escort and the ending. The automated route checks successive walking poses during scripted movement. Human playtests assess the animation's visual quality.

## Next contributor tasks

### 1. Acceptance playtest and feedback

- Create a task branch from main and open Unity 6000.6.1f1 using the [contribution workflow](../CONTRIBUTING.md).
- Play from both New Game and Kitchen. Record the fireplace's foot placement, kitchen threshold, undo and reopening recipe cards, resuming after pause, Grandma's escort and living-room entry.
- For each report, record the version, reproduction steps, expected and actual behavior. Fix the relevant handler, repeat the route and include results in the PR.

### 2. Windows hardware acceptance

The desktop package uses v10 gameplay revision 98c6c90, the Unity 2022.3.20f1c1 compatibility build environment and Direct3D 11. The packaged player passed Act I, the chapter transition and the kitchen route under CrossOver on macOS. Check display, audio, WASD and recipe undo on native Windows hardware next.

### 3. Review the Act II draft and fence proposal

- Compare the kitchen v0.4 draft with triggers, dialogue and branches in KitchenPrototype.cs. List the differences and proposed changes before implementation.
- The draft includes an early pixel-art direction. Current integrated painterly assets provide the visual reference.
- The uploaded side-fence preview awaits the user's replacement decision.

## Implementation references

- Act1Game.cs and Act1Story.cs own Act I behavior. Act1Builder.cs owns layout. Builds reassemble Act I, so keep persistent layout edits in the builder.
- KitchenPrototype.cs owns Act II flow, KitchenCanvas.cs its native UI, and KitchenInventory.cs inventory and saves.
- Act1HUD.HandleMenuInput and StoryInput coordinate input. Mouse and keyboard call the same action handler.
- GraceMotor.MoveScripted preserves scripted walking. Place handles room entry and position recovery.
- Act I uses 96 PPU and Act II uses 134 PPU, with different coordinate origins. Apply the conversions in the interaction guide.
- Commit new assets with their .meta files. Historical web builds are in archive/web/, and root 404.html maintains earlier shared entry URLs.

## v56.1 · Grandma’s Room

[Play v56.1](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v56.1.html). Grandma’s bedroom, the funeral and both pursuit routes now share the revised story. Windows and Chrome completed the full route.

Future scene edits should match existing character palettes, local lighting, prop scale and floor clearance. Test connected doors in both directions against the map. Sync oven.mp3 with the tray reveal, lead pursuit with chase-part1 and loop chase-part2. Check score joins against the action and keep footsteps tied to the gait.

## v57 · Count to Two

[Play v57](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v57.html). This release implements the full v57 production script: the night and bedside counts, the bent childhood photograph, collaborative baking, the wrong doorway and its biscuit evidence, both pursuit resolutions, the garden photograph transfer and large-G prompt, and both sofa endings. Dad is a frightened caregiver; the familiar count stops his pursuit. The porch route shows his reconciliation through rain-spattered glass.

Night furniture has foreground occlusion as well as footprints. Wake poses share the gameplay foot position, scale and light; Mom and the hand-held escort use eight walk poses. Door guides point at the painted doorway. The music box uses the supplied `musicbox.mp3`; delivery begins `Maze-Part1` immediately. Pursuit resolution plays `relax-part1`, then `relax-part2`, aligned at 57.03683 seconds with a two-second repeating overlap (13.050–107.606 seconds).

Windows and Chrome verification covers both routes, both final choices, saved ending restoration, and low-frame-rate garden movement. Native audio verification covers the chase and relax intro/loop handoffs and repeated playback; the audio-controller tests cover gentle repeats, breathing gaps, ducking and filtering. Rain bridges chapter loads. New story images show Grace falling asleep, the porch reunion, copying GRACE, the floury photograph, and the warm sofa ending. Review captures and logs are retained locally under `.diag/hearth-v57/`; the published verification log records pass markers. Activity exports use `script_version: v57.0`, route, comfort and ending choices, photograph counts, optional NPC visits, and adaptive pursuit counts.

## v57.1 · Audio continuity

[Play v57.1](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v57.1.html). The complete Windows and Chrome routes passed. The supplied soundtrack now follows one documented map: the cemetery loops without a gap; The Teacher, thunder and rain, baking, maze, chase, relax and the music box use measured handoffs and long overlaps. The Act II title card and pantry completion are silent. The oven bell lands on the tray reveal.

`RememberMeUnity/Docs/AudioScenes.md` is the source of truth for every cue, loop point, fade and gain. Do not retune a join by ear: compare the shared samples, update the constants and the doc together, then run the full Windows and WebGL route.

## v58 · Scene, music and garden continuity

[Play v58](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v58.html). All paired scores finish Part 1 before looping Part 2. Music-box voices preserve the advancing score. Grace climbs onto the bed and settles into sleep; Mom uses the original walking and paired escort art. Grandma keeps her hands at rest. The bedroom doorway has a fixed frame and a gradual hinged opening. Connected daylight and storm views cover the hall glass door and all three study-window faces. The garden continues through photographs, writing GRACE, comforting Grandma, the full song, farewell and both sofa endings; intermediate saves resume beside the bench.

Windows and Chrome full routes, native soundtrack timing, score-controller regression checks, and release preflight are recorded under .diag/hearth-v58 and in the published verification log. AudioScenes.md describes the current complete-intro policy.

[Nine-point verification](../RememberMeUnity/Docs/Release58.md) · [Native audio and story checks](handoff/v58-native-verification.log)

## v60 · Rooms and independent review

[Play v60](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v60.html) · [Changes and review guide](../RememberMeUnity/Docs/Release60.md). Independent furniture images own their collision, walls follow room edges, and all house cameras use the cemetery character framing. Grandma stays in the kitchen during delivery. Latest upstream story through 9321235 and Eleanor artwork through 9ece49e are retained; approved v58 music assets and timing remain unchanged. Windows and Chrome full routes, twelve-room spatial tests, audio-policy comparisons and repository preflight are recorded with this release.
