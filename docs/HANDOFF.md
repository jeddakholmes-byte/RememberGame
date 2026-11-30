**English** · [简体中文](HANDOFF.zh-CN.md)

# Contributor handoff

The v53 and v54 playtest releases include an editable Unity project ZIP alongside the Windows build. Unzip it and select the folder containing Assets, Packages and ProjectSettings in Unity Hub. The playtest packages use Unity 2022.3.20f1c1. The source branch is demo/nov29-story-v3. In v54, calling Dad at the porch lets Grace wait for him or go back inside. Walking to the garden with Grandma leads to the bench, the music box and the photograph at home. Resources open from the end screen after the scene on the sofa.

The three-photo pursuit uses the sofa as cover, the music box to draw Dad off the hall door, the bedroom rug to quiet Grace’s steps and a hand-to-hand return in the inner room.

The [garden finale handoff](handoff/Garden-Finale.md) links to the integrated preview and records the transition from the three-photo reunion to the garden and back to Dad.

Open the [photo memory](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/?scene=album) to rehearse the family scene and Dad’s direct handoff. The three prints that fall here reappear during the chase. Walk to the end of each doorway before pressing E.

Updated November 25, 2026. Start here, then read the [Unity project guide](../RememberMeUnity/README.md) and [interaction rules](../RememberMeUnity/Docs/Interaction.md).

Before the next upload, run node tools/check-repo.cjs and follow the [upload workflow](UPLOAD.md). release.json records the published version and its source commit.

Project documentation now provides 27 English/Chinese pairs, including the complete historical Act I reading copy and kitchen working draft. English files are the default entry. The upload preflight checks pairing and language links through tools/check-languages.cjs.


Act II scene 2 now has a physical maze with limited sight. Wrong rooms shake and darken, then close after Grace walks out. Loading a save preserves closed rooms. Open the game with `?scene=maze` to play from the kitchen, through the unchanged hall, the handoff to Dad and back to the same kitchen door.

The recorded [scene playthrough](../house-review/scene2.mp4) includes the delivery, wrong turns on the return route and the exit to the parlor. Full browser and Windows route checks reached the ending. The [previous playtest](../house-review/game/v41.html) is also available.

To test just the baking scene, open the game with `?scene=bake` and stir the dough, place the biscuits on the tray, then select **Press the star**. The stamp lifts, the biscuits brown and Grace tops Dad’s cake. The tasting choice follows on both cooperation routes.

Open the [kitchen choice scene](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/?scene=choices) and advance Grandma’s line. The gold arrow and E badge move together when Grace switches responses. A single action such as **Press the star** has a shorter panel. [In-game screenshot](../house-review/choices.jpg) · [Previous baking build](../house-review/game/v44.html)

## Inventory

New Game opens directly on the funeral. Press I during exploration or click the four-slot symbol on the right. A new game starts with empty slots. Grace carries her collected ribbon across chapters, adds the stamp when she lifts it, and gives up the cake when Dad receives it. Save and Continue restore the story items. Open the [pursuit checkpoint](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/?scene=chase) to see Dad in his suit throughout the pursuit. His face stays visible in the side light, which softens with each photograph.

## November 29 · Eleanor’s story, v4.1

The second transition pass runs in the playable route. The star stamp dissolves into the kitchen, the camera follows Dad as he stops, and the name is traced from the pen marks on the parcel. At the garden gate, staying and looking back keep control in the garden. Walking home dissolves the last view of Eleanor into the bedroom. Grace can approach Grandma as soon as the third photograph is in hand, including after two catches. [Watch the four moments in the game](../art/previsualization/RememberMe-transitions-02-gameplay.mp4). The local revision uses port 8782.

The stand-alone v4.1 demo builds on the November 29 v11-derived branch. The [performance script](../script/REMEMBER_ME_V41.md) covers the stamp, separate kitchen responses, sound maze, Dad’s notes, photograph chase, reunion, garden and sofa. The [24-second transition study](../art/previsualization/RememberMe-v41-transitions-01.mp4) explores cuts on the star stamp, Dad’s silhouette and Grandma’s parcel. It is an edit for review with its own pacing.

The local browser build uses port 8781. Use `?scene=chase` to start the photograph chase in the parlor. Web and Windows archives are under `RememberMeUnity/Build`. The anonymous local JSON export is optional. Assign an HTTPS study URL to the Kitchen component’s posttest field before enabling the questionnaire. The 12–15 minute target needs a timed human pilot.

## November 29 local story demo

The Biggest One branches from the published unity-v11 source at 6aad5aef on demo/nov29-story-v3. The public v11 remains the team's comparison build. For dialogue and blocking, read the [performance script](../script/THE_BIGGEST_ONE.md). The local Web build is in RememberMeUnity/Build/StoryDemoWeb. The kitchen shortcut (?kitchen=1) begins in Grace's bedroom.

The route goes from the funeral to the pantry pairs, the listening room, Dad's desk, the search, the inscription, the garden and the sofa. Chromium and the Windows x64 build under CrossOver completed the route, including a mismatched pair, restored board, missed door and the garden's look-back. These local binaries were built with Unity 2022.3.20f1c1 using a compatibility copy. The team's source project retains its Unity 6 version.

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

The [house map editor](../house-review/index.html) previews four proposed Act II layouts. It shares edits by link and opens the playable Unity build. The game still follows the existing chase route.

## Implementation references

- Act1Game.cs and Act1Story.cs own Act I behavior. Act1Builder.cs owns layout. Builds reassemble Act I, so keep persistent layout edits in the builder.
- KitchenPrototype.cs owns Act II flow, KitchenCanvas.cs its native UI, and KitchenInventory.cs inventory and saves.
- Act1HUD.HandleMenuInput and StoryInput coordinate input. Mouse and keyboard call the same action handler.
- GraceMotor.MoveScripted preserves scripted walking. Place handles room entry and position recovery.
- Act I uses 96 PPU and Act II uses 134 PPU, with different coordinate origins. Apply the conversions in the interaction guide.
- Commit new assets with their .meta files. Historical web builds are in archive/web/, and root 404.html maintains earlier shared entry URLs.
