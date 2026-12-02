**English** · [简体中文](HANDOFF.zh-CN.md)

# v62 contributor handoff

[Play v62](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v62.html) · [Downloads](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-hearth-v62)

## Family story preview

[Full story, playable beats and design rationale](../script/FamilyStory.md). The two silent film inserts are triggered at the transition to the funeral morning and after Mom escorts Grace away from the argument. Masters and shot anchors are in art/family-films and tools/render-family-films.py. The first painting for The Fold comes from DadDoor41, and its last painting is the existing funeral photograph. The new paintings use two-panel locked-camera compositions. One shows a hand leaving a second cup at an empty place. The other shows a thumb releasing the bent top-right corner of the same print. Frame the hands and the objects, retain the muted house light and keep the cut on the same side of each object.

The preview also revises the funeral family, the purpose of the recipe cards, the biscuit delivery and wrong room, two ways to ask for help, the copied name and the sofa conversation. The release links and verification record below describe the published v62 build. The preview requires a fresh full Unity playthrough on both targets.

Verification for this branch covered C# compilation with both Windows and WebGL defines against the v62 managed assemblies, standalone Chrome playback of both H.264 files (156 and 210 frames), film completion/skip/timeout/error paths in a simulated playback harness, versioned Pages packaging, and CRC/content checks of the Windows preview. A native Unity playthrough and a rebuilt WebGL playthrough remain pending.

## Active material

- Project: RememberMeUnity/, Unity 6000.6.1f1.
- [Complete story and walkthrough](../RememberMeUnity/Docs/CompleteStory.md), including optional discoveries, both pursuit routes and both epilogues.
- [Art and proportion acceptance](../RememberMeUnity/Docs/VisualContinuity.md); [changes and checks](../RememberMeUnity/Docs/Release62.md).
- Separate Windows, WebGL and Unity artwork/source archives. The source archive includes active assets without caches or obsolete players.

## Completed checks

Windows and Chrome full routes, normal browser startup, twelve-room framing, 24 doorway ends, both pursuit resolutions, both epilogues, save/load, sound controls and low-frame-rate garden movement passed. Matching day/night parlor paintings were compared with runtime characters, wall geometry, door scale, light/weather and story context. ZIP CRC, source-asset hashes and delivery SHA-256 passed.

Source: `c268b78ef1d00f8165657c14d0359d0eef9945c9`.

[Browser log](handoff/v62-browser-verification.log) · [Windows log](handoff/v62-native-verification.log) · [Door/spatial log](handoff/v62-spatial-verification.log) · [GitHub cleanup manifest](handoff/v62-remote-cleanup-plan.json) · [Local cleanup receipt](handoff/v62-local-cleanup-delivery.json)

Obsolete payloads are removed from the current branch; historical play entries redirect. Published history remains in commits and Releases. Uncommitted old-checkout changes and unique garden materials were archived in the workspace .workbuddy/backup/2026-12-02/game-cleanup. For subsequent art changes, apply VisualContinuity, repeat affected routes and rebuild before publication under the owner’s instruction.
