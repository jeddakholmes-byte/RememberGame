English | [简体中文](Release60.zh-CN.md)

# v60 review build

This release combines upstream story revision `9321235` and Eleanor painted-art revision `9ece49e` with the room collision and camera repairs. The music policy remains the approved v58 policy.

## Changes to review

- Room furniture now uses independent transparent images. Each physical object owns its ground-contact collider; flat rugs and floor decoration do not block walking. The bedroom desk/wardrobe opening respects Grace's body width and permits backing away.
- Room walls follow the visible floor junctions, including the sloping study and courtyard sides. Old saves embedded in furniture recover to nearby clear floor.
- All house exploration cameras follow Grace at the cemetery's projected character size. Room changes no longer shrink Grace or Dad. Oversized foyer objects and the front door have been rescaled.
- Grandma remains in the kitchen during biscuit delivery. Visiting the inner room does not summon her there.
- Latest story additions are retained: the English opening, contextual guidance, player-paced pantry comparisons, physical baking tools, cooling and tasting at the table, optional keepsake memories, the dining-room listening/plate alternatives, and independent photo checkpoints.
- The current audio assets, BGM requests, complete Part 1 playback, Part 2 repeat passages, gains and fades are unchanged. The music box keeps its independent voice above the advancing BGM. Narrative taps and latch cues support the newer story interactions.

## Play independently

[Web player](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v60.html) · [Windows and editable project](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-hearth-v60)

For Windows, extract the complete ZIP and open `RememberMe.exe`; keep its neighboring files and `RememberMe_Data` folder together. Choose **New Game** for a complete review. Save and load remain available in the pause menu.

WASD or arrow keys move, Shift runs, C toggles crouching, E/Enter interacts or continues, I opens items, and Esc opens the menu. Use the displayed controls for each baking station. The review package starts normal gameplay and does not run automated QA.

## Verification record

The release verification log records the Windows and Chrome routes, room spatial checks, audio-policy comparison, and repository preflight. The spatial route covers twelve connected rooms, outward wall sweeps, clear-floor samples, the bedroom furniture gap and retreat, object/image ownership, character framing, and Grandma's delivery presence. Story checks exercise the new dining alternatives and baking sequence together with the existing pursuit, garden continuation, saves, and both endings.

The audio-policy comparison checks 36 audio assets and 75 soundtrack/import files against the released v58 project and compares seven music/box functions plus both audio controllers to the pre-merge version. The existing eleven crossfade regression cases and audio cue-map check are retained.
