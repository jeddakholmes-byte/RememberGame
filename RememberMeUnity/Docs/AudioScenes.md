# Audio cue map · v57.1

English | [简体中文](AudioScenes.zh-CN.md)

This file and `Assets/Scripts/AudioTiming57.cs` are the source of truth for the supplied soundtrack. The source MP3/WAV files stay unchanged. Do not retune a join by ear: compare the shared samples first, then update both files and the constants together.

## Rules for every cue

- No hard stop and no `breathingGap` on the cues below. `CrossfadeAudio` repeats by fading the outgoing tail under the incoming opening; the default loop is never a hard `AudioSource.loop`.
- Music stays above weather. In the opening, the score is `.36` and the rain/thunder bed is `.11`; the rain remains audible.
- All scene changes use the same persistent player, so the playhead survives a door unless the design calls for a new movement.
- The Act II title card is silent. The pantry-set completion is silent. Pair confirmations for the first two pairs are the only short pantry chimes.
- The oven cue is timed from the shader, not from the dialogue length.

## Exact score map

| Scene | Supplied file | Duration | Start / switch | Repeat and fade | Gain |
|---|---|---:|---|---|---:|
| Title | `Title.mp3` | 175.69 s | 0 | No loop on the title card | Title mix |
| Night awakening and exploration | `The Teacher - Philip Glass&Paul Leonard-Morgan_[cut_115sec].mp3` | 114.648 s | 0, fade in 2.2 s | Loop at 110.648 s; 4.0 s crossfade over the last rain tail | .36 |
| Cemetery | `FunnelPart1.mp3` | 46.488 s | 0, fade in 1.65 s | Loop at 42.988 s; 3.5 s crossfade; **no silence** | .36 |
| Family argument flashback | `FunnelPart2.mp3` | 79.56 s | 0, fade in 1.65 s | Loop at 76.06 s; 3.5 s crossfade | .22 |
| Kitchen memory and delivery | `BakingPart1.mp3` | 63.36 s | 0, fade in 1.4 s | Switch to Part 2 at 11.5165 s; 1.8 s aligned crossfade | .46 |
| Kitchen memory loop | `BakingPart2.mp3` | 75.336 s | starts at Part 1 11.5165 s | Loop at 72.936 s; 2.4 s crossfade | .46 |
| Maze after biscuit delivery | `Maze-Part1.mp3` | 75.677 s | 0, fade in 1.4 s | Switch to Part 2 at 27.433 s | .37 |
| Maze loop | `Maze-Part2.mp3` | 48.222 s | starts at Part 1 27.433 s | Loop at 46.422 s; 1.8 s crossfade | .37 |
| Chase | `chase-part1.mp3` | 62.903 s | 0, fade in 1.15 s | Switch to Part 2 at 36.7558 s; .9 s aligned fade | .20 |
| Chase loop | `chase-part2.mp3` | 26.149 s | starts at Part 1 36.7558 s | Repeat 2.76–24.32 s; 1.8 s crossfade | .20 |
| Reconciliation and first garden visit | `relax-part1.mp3` | 166.896 s | 0, fade in 2.2 s | Switch to Part 2 at 57.03683 s | .40 |
| Reconciliation loop | `relax-part2.mp3` | 109.845 s | starts at Part 1 57.03683 s | Repeat 13.050–107.606 s; 2.4 s crossfade | .40 |
| Garden music box | `musicbox.mp3` | 33.62 s | 0 | Short phrase 6.5 s; full phrase 33.62 s; 1.2 s rise, 2.2 s settle | .42 |
| Baked biscuit reveal | `oven.mp3` | 5.016 s | fired at insert t=.26 | Bell is at 3.4 s, so it lands at 5.584 s; tray slide is at 5.578 s | .42 |

`BakingPart2`, `Maze-Part2`, `chase-part2` and `relax-part2` are later passages of the same supplied master, not new arrangements. Their measured shared offsets are in the table. A future edit must re-measure the correlation before changing a number.

## Weather, rooms and thunder

- The opening storm is `thunder&rain.wav` at 140.124 s. It repeats at 136.124 s with a 4.0 s tail overlap. The large peaks are the thunder cues; they drive `PrologueFlash` and the gentle bed/lightning lift, not a new sound effect.
- Thunder onsets used by the visual pulse: 1.90, 3.90, 6.80, 10.90, 15.70, 24.50, 27.85, 68.85, 93.80, 95.75, 115.15, 117.55, 123.05 s.
- `HouseRain.wav` is the rain-only passage (33.5–63.5 s of `thunder&rain.wav`) for the house. `HouseRainIndoor.wav` and `NightRainIndoor.wav` are the WebGL-safe filtered copies. Native builds use a 1400 Hz low-pass indoors and 1600 Hz in the epilogue; outdoor rooms use 22 kHz.
- Cemetery rain is `rainfall.ogg` at .17, not the indoor rain copy. The cemetery score is continuous at .36; it never rests between phrases.
- Reality begins rainy. The flour transition deliberately enters sunny memory; connected rooms share that daylight. The return parlor clouds over, then the maze inherits the storm. The wrong study door visibly distorts. Reconciliation clears the interior slowly; the garden opens into sunlight.

## Music box envelope

The music box is never stopped at full level. A new phrase crossfades the old voice into a tail voice, then releases the new phrase over 2.2 s. The old phrase's tail fades under it. The garden's required full song is 33.62 s; the background score ducks while the box is audible so the complete song is clear.

## Verification

Run `QA/CrossfadeAudio.Tests.ps1` and the full Windows/WebGL route after any audio change. The route must log `AUDIO_CUE_MAP_PASS`, `MUSIC_LOOP_PASS` for chase and relax, `MUSICBOX_REALTIME_PASS`, `KITCHEN_BAKING_AUDIO_PASS`, `DELIVERY_MAZE_AUDIO_PASS` and `REMEMBER_WEB_VERIFIED`.
