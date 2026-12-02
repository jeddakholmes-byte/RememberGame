**English** · [简体中文](HANDOFF.zh-CN.md)

# v62 contributor handoff

[Play v62](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v62.html) · [Downloads](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-hearth-v62)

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
