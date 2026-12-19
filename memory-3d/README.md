**English** · [简体中文](README.zh-CN.md)

# Remember Me · Before the Rain Stops

A playable 3D interpretation of Grace's story. The game is in Simplified Chinese. This branch explores how memories can change the rules of a room. The v77 Unity source, browser build and public landing pages remain intact.

## Play offline

Keep this folder together and open [index.html](index.html) in a desktop browser with WebGL 2 enabled. A local checkout needs no server or package installation. GitHub's file viewer displays source. To fetch just this directory from GitHub, use Git with sparse checkout.

```sh
git clone --depth 1 --filter=blob:none --sparse --branch feature/remember-me-3d https://github.com/jeddakholmes-byte/RememberGame.git RememberGame-3D
cd RememberGame-3D
git sparse-checkout set memory-3d
```

Open the file in the new folder. Keyboard or pointer input starts audio. Saves stay in the browser profile. Keep the file at the same path when playing from disk. Browser storage restrictions can prevent persistence.

| Action | Controls |
| --- | --- |
| Walk, run, crouch | WASD or arrows, hold Shift, hold C. Click the floor or a glint to walk there. |
| Interact, advance, select | E, Enter, Space or click. Navigate choices with arrows or WASD. |
| Look around | Drag with the right mouse button or use [ and ]. Scroll to zoom. |
| Pause, save, access settings | Esc. I opens the pocket and M shows the room and known doors. |
| Fit the dough | Move and rotate with arrows and R. Q cycles, E stamps, Z undoes, T resets. H progressively reveals a hint. Dragging and clicking also work. |
| Record a walk | Q to start, Q again to finish, R to replay. Numbered plates also respond to clicks. |
| Distract Dad | Q leaves footsteps behind. Crouch out of sight behind the sofa to hide. |
| Play the box | 1–6 or click the ivory keys. R plays the phrase with a visual cue. |

## What carries over

Grace and Eleanor share the last sheet of dough. The icing on Dad's biscuit changes the order of the doors and the music. Each found phrase moves the rooms. On the first plate, record a pause. For the next puzzle, record a walk from gold 1 to gold 2. In the last room, Grace must answer on blue 3 while the recording plays. Easy mode lets the echo wait longer and slows the pursuit.

## From the counter to the closing scene

Serve three untimed orders. Pick from racks 1–3, retrieve the spare biscuit with Q, change ribbon with R and hand over with E. Z undoes, T restarts an order and H offers help.

In the parlour, collect two photographs and play the box to water the pear tree, or call Dad to catch the last tram. Each route has two boards. Select with arrows, rotate with E or Q, reset with R and ask for help with H. Esc saves and closes the board.

The route and reply at home determine four album inscriptions. The blue ribbon and cinema tickets unlock an extra scene. Reopen the shop in the morning, wrap the first bag, set the camera and run to the ring. Download the JPG, retake or keep it for the credits. Revisit unlocked chapters from the title. This replaces the autosave and preserves the manual slot.

## Extend the game

| File | Responsibility |
| --- | --- |
| [story.js](story.js) | Serializable progress, door order, melody, interaction anchors, echo circuits and navigation |
| [game.js](game.js) | Story actions, saves, UI, camera cues, recordings and pursuit |
| [stage.js](stage.js), [house.js](house.js) | Lighting, camera, picking, procedural sets, batching and disposal |
| [garden.js](garden.js), [furniture.js](furniture.js), [actors.js](actors.js), [relic.js](relic.js) | Outdoor sets, furniture, articulated figures and playable music box |
| [baking.js](baking.js), [audio.js](audio.js) | Packing puzzle and original Web Audio score |

Positions are metres, Y up and +Z towards the audience. Match an object's anchor in story.js with its mesh and collision footprint. Add an approach from each doorway to [test-rooms.cjs](test-rooms.cjs). Saves use the remember.vance.3d.1 namespace. They restore story progress, position, discoveries and dough placement. A live echo and pursuit restart in their current room.

## Verify

Run these in this directory with Node.js.

```sh
node test-rooms.cjs
node test-route.cjs
node test-playthrough.cjs
```

The first check constructs scenes with Three.js, substitutes the GPU and canvas drawing boundary and checks geometry, collision, approach paths, actors and key picking. The second generates a local walkthrough.tmp.html. Open it in the foreground and keep the window focused until the status reads PASSED or FAILED. It drives both routes through the renderer and UI with separate QA saves, including puzzle undo, wrong-door recovery, the chase, a retry, fork replay and both final choices. Manual review is still useful for timing, camera comfort, sound and legibility.

The models, procedural textures, artwork and sound in this directory were made for this adaptation. The offline renderer is the unmodified [Three.js r160 browser build](https://github.com/mrdoob/three.js/tree/r160/build) under its [MIT license](vendor/LICENSE.txt).

## Next playtest

[chapters.js](chapters.js) handles the new rooms. [shop.js](shop.js) and [station.js](station.js) build the sets. [counter.js](counter.js) and [switchboard.js](switchboard.js) own the interactive puzzles. [album.js](album.js) prints the rendered family portrait and keeps one thumbnail per inscription.

The third command, [test-playthrough.cjs](test-playthrough.cjs), drives both routes with a simulated DOM, audio and renderer. Revisit each branch with the opposite reply in a real browser to check all four pages. Verify photo download, the extra scene, mute, easy mode, resize and visibility changes. Keep the changes on feature/remember-me-3d and leave main and v77 intact.
