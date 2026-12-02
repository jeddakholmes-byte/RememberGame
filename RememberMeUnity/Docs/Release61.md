**English** · [简体中文](Release61.zh-CN.md)

# v61 local review candidate

Windows, WebGL and the editable Unity project are packaged separately. Earlier releases remain available. Publication awaits the owner's review and subsequent instruction.

Later changes follow the [character and scene acceptance standard](VisualContinuity.md), covering identity, art style, relative scale, physical contact, portrait emotions and spatial continuity.

## 1. Night parlor and return door

Use aligned night backgrounds for the parlor, dining room and kitchen, removing painted daylight from the floor. Restore the parlor's upper-right return door, align its interaction/arrival points with the floor and move the cabinet clear of the entrance.

## 2. Window rain

Correct the rain's downward motion, cadence and column phase. Retain trees, clouds and glass detail already painted into the night backgrounds.

## 3. Grandma's door

Reuse the existing wooden door, keep its frame fixed and pivot the leaf from the left hinge. Correct its size relative to Grace and apply the same artwork in later house scenes.

## 4. Waking and returning to bed

Keep each action frame on its own anatomical mark, align lying poses with the mattress length, sit on the right edge, maintain scale between gameplay and action poses, add the standing-to-climbing transition and shorten overlapping silhouettes. Save consecutive action keyframes for inspection.

## 5. Dad's bedside count

Reuse the existing Dad, Grace and bed artwork. Dad approaches and leans to meet Grace's hand while his feet remain beside the bed. The close-up moves the camera within the same scene. The rejected realistic Dad sprite and standalone bedside illustration are outside game resources. The final count uses the existing quiet, downcast expression.

## 6. Framing, characters and furniture

Retain cemetery exploration framing. Use consistent, closer framing for the other rooms and consistent child/adult proportions across Grace, Grandma, Dad and the flashback mother. Inspect the bedroom, kitchen, dining room, parlor, foyer, hall, study, inner room, court, porch, Grandma's room, garden and passage maze. Assign absolute scales at room entry to avoid cumulative resizing.

## 7. Departure rain alignment

Measure all four glass panes on the independent foyer painting and align the rain masks with those panes. Capture a close doorway view to inspect coverage and frame edges.

## 8. Cemetery and memory scores

Cemetery exploration repeats FunnelPart1. The family flashback selects FunnelPart2; returning selects FunnelPart1. Remove the timed cemetery handoff to Part 2. Verification waits beyond one full Part 1 cycle in the cemetery.

## 9. Door impact and falling photos

Switch the door, play its impact sound, start Grandma's startled reaction and release the photographs on the same frame, before Dad walks back.

## 10. Later scenes and regression verification

Apply shared doorway, arrival and character fixes to the dream house, maze and pursuit. Verify baking, biscuit delivery, house changes, both pursuit routes, photo recovery, both endings and save/load. The delivered `Verification/` logs and captures record the checks; `checksums.json` records ZIP integrity and SHA-256 values.

After reloading pursuit from an ending, the verification route retreats around the sofa arm and waits for Dad to pass before collecting the photo. Gameplay sight/cover rules remain intact. Night Grace uses a fixed baseline scale on cross-scene loads, avoiding cumulative resizing.

## 11. Pause-menu sound controls

Both chapter pause menus include **Sound settings**, with separate **Music** and **Sound effects** sliders from 0–100%. Drag or use keyboard navigation; closing the panel saves preferences. Music includes music-box melodies; rain, footsteps and doors belong to effects. Muting preserves playback and visual thunder timing. See [sound settings](SoundSettings61.md).

## Playing and editing

Extract the complete Windows ZIP and run `RememberMe.exe`. Choose **New Game** to review the full sequence. WASD/arrows move, Shift runs, C crouches, E/Enter interacts, I opens items and Esc opens the menu. Normal startup has no verification switches.

Open the Unity project with 6000.6.1f1. Test the WebGL package over local HTTP. This delivery remains local.
