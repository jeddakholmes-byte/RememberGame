# v58 verification

English | [简体中文](Release58.zh-CN.md)

Unity 6000.6.1f1; Windows x64 with Direct3D 11, and Chrome WebGL. The release uses the existing Act I and Kitchen scenes, package lock and builder entry points. Windows and WebGL builds completed successfully. Both pursuit routes and both sofa endings completed in the final Windows player and Chrome route.

## Requested corrections

| Request | v58 behavior and evidence |
|---|---|
| 1. Night music box stops BGM | Independent one-shot voice; night score remains audible and advancing. `V58_NIGHT_MUSICBOX_BGM_PASS`. |
| 2. Grace appears on the bed | Continuous registered climb, sit and lie-down poses. `V58_BED_RETURN_PASS` and capture `00a-v58-getting-into-bed`. |
| 3. Abrupt, overlapping Grandma door | Fixed casing, gradual hinged panel, a small first crack and a wider entry opening; repaired wallpaper behind it. Reviewed night-door capture. |
| 4. Mom movement, color and escort | Original MomStride and FamilyEscort art share the existing character material and palette. `FAMILY_ESCORT_HANDHOLD_PASS`; offer, reach, clasp and walk captures reviewed. |
| 5. Baking sequence and repeats | Complete 63.360-second Part 1; Part 2 retains its playhead across station requests and repeats with an overlapping matching piano phrase. Complete-intro and actual repeat checks passed. |
| 6. Grandma peace gesture | Kitchen farewell uses her resting pose; garden look-back also keeps her hands resting. Generated peace-sign frames are no longer selected. |
| 7. Hall window and glazed door disagree | Both follow the shared story weather. `hall-glazed-door-day` capture reviewed. |
| 8. Study panes, maze and music box | All three window faces use shared weather. Funnel, baking, maze, chase and relax finish their introductions before Part 2. Separate box voices preserve the score. Study daylight and storm captures reviewed. |
| 9. Story after sitting with Grandma | Photos, writing GRACE, comfort, complete song, optional look-back/stay, home photograph and both sofa endings remain connected. Reloading the intermediate garden checkpoint exposes a continuation target. `V58_GARDEN_CONTINUATION_AND_BGM_PASS`, `V57_ENDINGS_PASS`, `KITCHEN_ROUTE_PASS`. |

## Checks

- `QA/CrossfadeAudio.Tests.ps1`: 11 passing cases, including complete introductions, retained station playback, separate one-shot box and asynchronous browser decoding.
- `QA/AudioCueMap.Tests.ps1`: passed.
- Windows builder: `RememberMe.Editor.Act1Builder.Build`; final full player route with `-remember-smoke -with-kitchen -slow-song-check` passed.
- Native soundtrack route with `-kitchen-check -verify-soundtrack`: actual full baking, maze, chase and relax intros and subsequent Part 2 repeats passed. The output mix was non-silent and below the clipping threshold.
- Web builder: `RememberMe.Editor.WebBuild.Build`; packaged Chrome route reported `REMEMBER_WEB_VERIFIED` with no captured JavaScript or gameplay exceptions.
- Independent source review found no actionable correctness issues. Captures were inspected for the affected environments and character poses. Audio joins were checked through playback state and output measurements; subjective listening remains a playtest judgment.

Evidence is retained locally in `.diag/hearth-v58/` (Windows, WebGL and soundtrack logs, captures, build output and archive hashes). Published verification is in `docs/handoff/v58-browser-verification.log`; audio behavior is specified in AudioScenes.md. Source records both regression checks and art-repair provenance.
