# Audio cue map · v58

English | [简体中文](AudioScenes.zh-CN.md)

`Assets/Scripts/AudioTiming57.cs` records gains and repeat passages. The supplied recordings remain unchanged. v58 follows the requested order: finish the entire Part 1 once, start Part 2 at zero, then repeat Part 2. Shared samples inside Part 1 are not transition points.

## Score order

| Scene | Complete introduction | Repeating score | Gain |
|---|---|---|---:|
| Cemetery and family flashback | FunnelPart1, 46.488 s | FunnelPart2 | .36, .22 during the argument |
| Baking and biscuit delivery | BakingPart1, 63.360 s | BakingPart2, 75.336 s | .46 |
| Maze after delivery | Maze-Part1, 75.677 s | Maze-Part2, 48.222 s | .37 |
| Pursuit | chase-part1, 62.903 s | chase-part2, 26.149 s | .20 |
| Reconciliation and garden | relax-part1, 166.896 s | relax-part2, 109.845 s | .40 |

`CrossfadeAudio.Play(..., completeIntro: true)` preloads Part 2 and waits for Part 1's natural end. Opening a baking station, crossing a door or repeating the same cue preserves the playhead. Loading a scene starts Part 1 if that cue is not already playing.

Part 2 repeats use overlapping tail voices. Baking repeats from the matching piano phrase at 5.55238 s with a 2.4 s overlap; the match was measured against the final 2.4 s of the supplied recording. Maze overlaps 1.8 s, Funnel 3.5 s, chase repeats 2.76–24.32 s with a 1.8 s overlap, and relax repeats 13.050–107.606 s with a 2.4 s overlap. Repeat passages affect only Part 2.

## Independent music box

Music-box phrases use separate voices from the background score, including the night-door memory, winding interactions, directional hall cue and the garden's last song. The score keeps advancing throughout. Illustrations can lower it to .82 of its current gain; the box itself never mutes or filters it. The box rises over 1.2 s, releases over 2.2 s and plays once. Short phrases last 6.5 s; the garden song lasts 33.62 s. Farewell41 follows the completed garden song.

## Weather and action cues

The night score is The Teacher, 114.648 s, at .36, with a four-second repeat overlap (110.648 s). The 140.124 s thunder/rain bed is .11, repeats with a four-second overlap (136.124 s), and continues between rooms. Indoor rain uses 1400 Hz filtering, 1600 Hz in the epilogue; WebGL uses the filtered copies. Cemetery uses rainfall.ogg at .17.

Connected dream rooms share daylight until the maze storm. The hall's glazed door and all three study-window faces use the same weather state. The oven starts at .26 of the 8.4 s insert: its bell at 3.4 s lands at 5.584 s, alongside the tray reveal at 5.578 s. Pantry completion and the Act II title card keep their existing quiet timing.

## Verification

Run QA/CrossfadeAudio.Tests.ps1 and QA/AudioCueMap.Tests.ps1. Build Windows and WebGL, complete both pursuit routes and both endings, and run the native soundtrack checks. Verify complete-intro timing, continuing BGM during music-box phrases, Part 2 repeats, the night bed return, connected weather and the garden continuation after save/load. Keep logs and captures under .diag/hearth-v58.
