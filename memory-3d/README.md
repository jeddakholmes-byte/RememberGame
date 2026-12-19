**English** · [简体中文](README.zh-CN.md)

# Remember Me · Before the Rain Stops

A short, playable 3D interpretation of Grace's story. The game is in Simplified Chinese. This branch explores how memories can change the rules of a room. The v77 Unity source, browser build and public landing pages remain intact.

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

In the parlour, retrieve two photographs to reach the music box or call Dad at the door. Reaching the fork unlocks a replay entry in the title and end menus. The blue ribbon and the ticket open a small variation in the glasshouse ending. A choice of words or silence closes either route.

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
```

The first check constructs scenes with Three.js, substitutes the GPU and canvas drawing boundary and checks geometry, collision, approach paths, actors and key picking. The second generates a local walkthrough.tmp.html. Open it in the foreground and keep the window focused until the status reads PASSED or FAILED. It drives both routes through the renderer and UI with separate QA saves, including puzzle undo, wrong-door recovery, the chase, a retry, fork replay and both final choices. Manual review is still useful for timing, camera comfort, sound and legibility.

The models, procedural textures, artwork and sound in this directory were made for this adaptation. The offline renderer is the unmodified [Three.js r160 browser build](https://github.com/mrdoob/three.js/tree/r160/build) under its [MIT license](vendor/LICENSE.txt).
