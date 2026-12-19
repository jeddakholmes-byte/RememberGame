**English** · [简体中文](HANDOFF.zh-CN.md)

The v77 game title uses the illustrated foldout of Grace entering the house and Eleanor in the glasshouse. Its three lighting variants share the native menu, music box and winding-key animation. The showcase opens with the rainy walk home.

## Art review branch · feature/remember-me-art

[Game frames, reference paths and test plan](../RememberMeUnity/QA/ArtReview.md) cover the branch based on `8c133d2`. Seven props have new 2× art. Ten palettes cover the 564 gameplay images. The illustrated title, dialogue, foot shadows, window light, bakery and maze have matching in-game UI changes. The public build stays at v77.

Fixes include the empty kitchen checkpoint opening a new tray, unavailable skip prompts on the first two trays, stirring during Eleanor’s turn, ingredient focus after a story card, autosave placement, missing weather in the legacy chase preview and audio length checks during asynchronous decoding. The post-reconciliation check expects rain without distortion.

The Mac and local WebGL builds used matching temporary Unity 2022.3.20f1c1 projects. Keep the source settings at 6000.6.1f1. Rebuild with that editor before a public release. See [test scope](../RememberMeUnity/QA/ArtReview.md) for reproduction and remaining platform checks.

## v77 playtest feedback patch

Grace overhears her parents talk about Grandma’s Alzheimer’s diagnosis, her memory near the end of her life and the music box she kept close. At the grave, Grace reads Eleanor Vance’s full name. In the flashback, Eleanor identifies the person waiting at the door as her own mother.

Pantry pairs has five trays (rows × columns): 2 × 2, 2 × 3, 3 × 4, 3 × 4 and 4 × 4. The five family orders start with two untimed recipes and end with three timed recipes of three, four and five ingredients. Eleanor uses her market buttons, asks for company and a bowl she can reach, mixes up a customer’s card and loses her place among the ingredient pictures. Grace can help during these scenes while the clock pauses. A save from the old order sequence resumes at the corresponding stage or at the start of the next matching recipe.

## Game showcase

The chapter notes label Eleanor’s kitchen as Act II · Scene 1 and The house out of place as Act II · Scene 2.

The showcase link `#trailer` opens *One More Round?*, a 46-second film. Game footage carries Grace from the funeral to the kitchen. Game illustrations and an animated insert show a matching pair, then Eleanor’s mistaken hint and two different ingredients. The bilingual captions adapt the dialogue for the film. Grace introduces the tray in the figure caption. The first story card continues from the open tins. After admitting her mistake, Eleanor wonders how she forgot. The open tins fade into the centered Remember Me lettering.

The approved kitchen and glasshouse paintings are stored in `art/showcase/`. The showcase uses three WebP sizes for each. Its title and animated winding key use the game artwork and Great Vibes. Its optional opening music pauses during the short film. The storm introduction follows the shared song.

The [English edition](https://jeddakholmes-byte.github.io/RememberGame/showcase/en.html) and [Chinese edition](https://jeddakholmes-byte.github.io/RememberGame/showcase/) include the three-step playtest. The first and last steps open the same 15-question Chinese Wenjuanxing form. The middle step opens the desktop v77 game. Share either edition with `#visit` to go directly to the instructions.

The [showcase](https://jeddakholmes-byte.github.io/RememberGame/showcase/) presents the v77 artwork, four chapter selections, the in-game film *The Fold*, and a two-tap web interaction. It introduces the story and the five-round activities and links directly to the existing desktop v77 entry. Phones can browse the showcase and copy that link.

## v77 browser startup

The page includes the part downloader. Verified parts are assembled before native decompression. If the browser rejects stream-to-Blob conversion, Unity receives the original gzip payload.

v77 downloads 48 compressed parts (395,297,986 bytes) with up to three connections, or one with Data Saver. After a stall it retries on a separate CDN pinned to the same build. On HTTPS, each part is checked against its SHA-256 before saving or decoding. Where browser storage permits, reloading reuses the verified parts. Run `node --test tools/test-web-playtest-download.cjs` for outage, integrity, cache and range regressions.

The play link supports desktop browsers. Phones and tablets see a bilingual notice before the browser requests any game files. The same rule applies to the embedded entry and to iPads requesting a desktop site. Run `node tools/check-web-desktop-entry.cjs <play-url>` with Playwright and Chromium to verify mobile and touch-laptop access.

The opening team credit clears its fade before the title menu can restore a save. Test this path by saving in the night bedroom, reopening the page and choosing the autosave from Load Game.

# v77 bakery and localization

The browser loading screen recommends headphones in English and Simplified Chinese. The title plays eight painted poses of the original music box's brass key before each automatic cover change. The painted box stays fixed and the title score continues. ImageGen used the title cutout and the bedroom winding sequence as references.

- Eleanor’s tin suggestions have a 10% chance of naming a pair whenever multiple pairs remain. Following a mismatched hint on the first three trays keeps the lids open and pauses the clock for short exchanges about paying twice, getting help with anxiety and misplacing sugar.
- The shop keeps Dad’s pie-day recollection, visible order cards and one-step cues. New exchanges show Eleanor putting her old market system to work, measuring from a chair after a near fall, and asking for company on a day when she struggles to enjoy baking. Players can also turn a card toward her and set the completed pictures aside. The clock pauses and ingredients stay selected. The kitchen covers the short questionnaire’s six knowledge items (ADKS 5, 6, 15, 22, 24 and 30). The near fall and the radio scene also draw on ADKS 14 and 1.
- Eleanor wins the practice heat, then Grace wins three scored rounds. Eleanor’s two slips in the last round lead into steadying the bowl together. Item 9 concerns psychotherapy for anxiety or depression, and item 19 scores common tremor as false. [ADKS answer key](https://dornsife.usc.edu/cesr/wp-content/uploads/sites/54/2024/04/ADKS_Answer_Key.pdf)
- The tin game uses Eleanor’s story expression sheet. Dad’s warm Act II portrait was generated in ImageGen from the existing Dad expression sheet, matching his hair, clothes and crop with a closed-mouth smile. The credits opening uses the title’s Great Vibes face.

# v76 story and questionnaire design

Use the original ADKS items and answer key when writing Eleanor’s lines and designing the bakery activities. Use the original DAS items to design what the parents recall and what Grace can do with a memory in the displaced house or maze. Check the team’s *Remember Me – Attitudes and Knowledge 15 Items* questionnaire alongside the v71 design mapping before revising a scene. Item numbers below refer to the original scales. [ADKS answer key](https://dornsife.usc.edu/cesr/wp-content/uploads/sites/54/2024/04/ADKS_Answer_Key.pdf) · [DAS development and items](https://pmc.ncbi.nlm.nih.gov/articles/PMC2911590/)

| Scene | What the player hears and does | Original items |
| --- | --- | --- |
| Pantry | After two missed pairs, Eleanor talks about paying twice, searching for a word and talking to a counselor, or thinking the sugar had been taken. Grace suggests looking together. The lids stay up during the story and pointers show a pair afterward. If a player clears an early tray quickly, the first two stories can play over the completed tray. | ADKS 9, 15, 22, 23 |
| Orders | Read each new card before touching ingredients. Dad responds to Eleanor’s memory of pie day and offers to share his scone. Grace leaves the card in sight, offers one step at a time and shares the work Eleanor asks to do. When Eleanor recalls pacing with an injured heel, Grace offers to bring her a chair. | ADKS 4, 5, 6, 15, 24, 30. Eleanor choosing how to help illustrates the agency behind item 16. |
| Stirring | Eleanor invites Grace to race after recalling the doctor’s suggestion about daytime activity. She wins the demonstration heat. Grace wins three rounds, then helps steady the bowl after Eleanor’s two late slips. Eleanor explains what her doctor told her about her hand. | ADKS 6, 7, 17, 19 |
| Displaced house and maze | Two spoon taps, a chair, a knot, a recipe drawing, a lamp and a cup turn the family’s memories into actions. Grace observes the result of each choice and carries the lessons home to Dad. | DAS 1–20 mapped across the recollections in the v71 handoff. New lines make Eleanor’s creativity, enjoyment and coping strategies, and the family’s changing confidence and care, visible in the actions. |

Review the Chinese and English versions together when changing dialogue. Keep family names consistent in each language and retain the lettering shown on illustrated props when the player is reading it. Reuse the original paintings and compare proportions and emotional continuity whenever a new asset is needed. [Visual continuity](../RememberMeUnity/Docs/VisualContinuity.md)

# v75 collaboration handoff

The browser opens in Simplified Chinese and remembers the chosen language. Switch languages on the title screen, in Pause, or from the dialogue menu. Esc opens the menu during conversations and bakery activities. Return to title is available from both menus.

The night, cemetery and sofa conversations use new English and Chinese lines. Grace wakes and settles under the same blue night light, and Dad answers her count at the bedside. The cemetery begins beside Mom. The wind-up music box leads from the bedroom into Grace's dream. The end screen returns players to the title after Dad's conversation and the credits.

The pantry shows Eleanor from the waist up and animates two pointers toward her suggested tins. Following either of the practice hints reveals a different story. Other incorrect pairs leave the player free to try again. The baking music continues during dialogue and pause. The v71 orders, stirring race and six care memories remain part of the route. The maze plays Part 1 through to Part 2, and the score fades to silence under the illustrated care scenes. The [v71 scale notes](#v71-collaboration-handoff) explain the original ADKS and DAS mappings. Items 9 and 19 use the scale's original scoring: talking through anxiety and distinguishing tremor from a common Alzheimer’s symptom.

The title uses Great Vibes and a new transparent ImageGen illustration. The illustration is an open walnut box with a sepia family photograph, brass cylinder and left winding key, rendered for a painted 2D game with clean transparent edges. Both languages use the title *Remember Me*.

# v72 collaboration handoff

The game uses a lullaby in the night and farewell, places the home winding animation between the keepsake box and the bakery, and opens a dedicated resources screen after the credits. Review the [v72 gameplay and artwork changes](handoff/v72-changes.md).

# v71 collaboration handoff

In the cemetery memory, walk around Eleanor’s feet to reach the latch. After Mom takes Grace away, Dad lifts the fallen print, looks down at it in a frontal close-up, presses the bent corner, and takes his hand away. The cut back to the cemetery follows the last image.

The bakery gives Eleanor visible, timed-to-the-action dialogue. In the two practice trays she asks again which tin holds flour and searches for the word “butter.” The two tins stay open while Grace answers. In the order game, James’s picture card stays beside the plate and Eleanor resumes Grandpa’s second order one picture at a time. The clock pauses during these exchanges. The scenes draw on ADKS 5, 6, 7, 9, 15, 17, 19, 22, 24 and 30. Repeated questions, word-finding difficulty and losing one’s place while following a recipe also informed the actions. [Alzheimer’s Association signs and symptoms](https://www.alz.org/alzheimers-dementia/10_signs)

| Scene | Family recollection | DAS items |
| --- | --- | --- |
| Bell card | Dad joins the race and laughs with Eleanor. | 1, 12, 14 |
| Spoon card | Dad finds a role beside Eleanor and remembers her two taps. Grace taps and hears a reply. | 1, 4, 12, 14 |
| Offered hand | Mom describes her fear after the diagnosis, her first instinct to leave, and learning to sit and let Eleanor initiate contact. Grace sits and offers her hand. | 2, 5, 6, 8, 9, 13, 15 |
| Blue-ribbon tin | Mom recalls the market stall and the marking system that works for Eleanor. Grace follows her knot. | 7, 10, 11, 18 |
| Recipe sketches | Dad recalls reading steps too quickly and following Eleanor’s pencil drawings. Grace leaves the spoon picture open at the right step. | 3, 4, 18, 19 |
| Glasshouse lamp | Dad recalls his frustration and finally hearing Eleanor’s concern about the step. Grace leaves the light on. | 10, 15, 16, 19, 20 |
| Glass of water and slippers | Mom describes Dad checking what Eleanor needs and the family sharing the night shift. Grace leaves the glass within reach, and Dad remembers when Eleanor wanted to put on her own slippers. | 7, 15, 17, 19, 20 |

The six maze landmarks use the music-box route and appear along the original shortest path. Each choice gives Grace a concrete way to respond. An unsuccessful choice returns to the relevant line and can be retried. A saved three-landmark maze from v70 retains its original route, and a new maze starts the six-landmark version.

The built-in ImageGen tool made four 4:3 panels and revised the pickup background. [Dad with the photo](../RememberMeUnity/Assets/StreamingAssets/FamilyFilms/DadWithPhoto71.jpg) uses the existing Dad portraits, PhotoPickup68 and The Fold as references. The prompt places his downcast face and the bent print between the pickup and the thumb shot, with a closed door and rainy light from the sidelight. [The pickup](../RememberMeUnity/Assets/StreamingAssets/FamilyFilms/PhotoPickup68.jpg) keeps the floor-height composition, hand and three photographs. The edit prompt shuts the same door behind him. [Offered hand](../RememberMeUnity/Assets/Resources/KitchenChapter/Art/CareHand71.png) uses CareWater68 and CareSlippers69 as references, with Eleanor’s fingertips resting on Mom’s open palm beside the blue-flowered cup. [Recipe sketches](../RememberMeUnity/Assets/Resources/KitchenChapter/Art/CareRecipe71.png) uses the bell’s pencil drawing and the blue cloth as references for the three graphite cooking steps. [Glass of water](../RememberMeUnity/Assets/Resources/KitchenChapter/Art/CareGlass71.png) uses the earlier water and lamp scenes as references for glass size, seated hand positions and amber light.

Windows completed both sofa endings. Chrome completed the story and full credits. Checks covered save recovery at Eleanor’s feet, the six stops and a restored three-stop save, 12 rooms, 24 doorway ends, and the baking, maze, pursuit and relief music transitions. A long browser frame could skip the first ending photograph, so the ending clock now limits how far it advances on one frame. The earlier chase paths are documented in the v62 walkthrough and verification record.

[Play v71 online](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v71.html) · [Downloads](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v71) · [Verification](handoff/v71-verification.log) · [Maze](handoff/v71-maze-final.jpg) · [Flashback](handoff/v71-flashback-final.jpg) · [Bakery](handoff/v71-bakery-delivery.jpg) · [Room review](handoff/v71-room-final.jpg)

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
