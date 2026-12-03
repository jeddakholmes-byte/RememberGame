# Audio cue map · v61

English | [简体中文](AudioScenes.zh-CN.md)

`Assets/Scripts/AudioTiming57.cs` records gains and repeat passages. The supplied recordings remain unchanged. Cemetery loops FunnelPart1 throughout exploration and resumes it on return. Entering the family flashback selects FunnelPart2. Baking, maze, pursuit and reconciliation finish their entire Part 1 once, then repeat Part 2.

## Score order

| Scene | Complete introduction | Repeating score | Gain |
|---|---|---|---:|
| Cemetery, including return from flashback | FunnelPart1, 46.488 s | FunnelPart1 | .36 |
| Family flashback | FunnelPart2 | FunnelPart2 | .36, .22 during the argument |
| Baking and biscuit delivery | BakingPart1, 63.360 s | BakingPart2, 75.336 s | .46 |
| Maze when Grace calls for Grandma after stirring | Maze-Part1, 75.677 s | Maze-Part2, 48.222 s | .37 |
| Pursuit | chase-part1, 62.903 s | chase-part2, 26.149 s | .20 |
| Reconciliation and garden | relax-part1, 166.896 s | relax-part2, 109.845 s | .40 |

For baking, maze, pursuit and reconciliation, `CrossfadeAudio.Play(..., completeIntro: true)` preloads Part 2 and waits for Part 1's natural end. Cemetery and flashback use separate room cues with no queued next clip. Opening an interaction or requesting the same cue preserves the playhead.

Score repeats use overlapping tail voices. Baking repeats from 5.55238 s with a 2.4 s overlap. Maze overlaps 1.8 s; each Funnel room cue overlaps its own tail by 3.5 s. Chase repeats 2.76–24.32 s with a 1.8 s overlap; relax repeats 13.050–107.606 s with a 2.4 s overlap. Baking, chase and relax repeat passages affect only Part 2.

## Independent music box

Music-box phrases use separate voices from the background score, including the night-door memory, winding interactions, directional hall cue and the garden's last song. The score keeps advancing throughout. Illustrations can lower it to .82 of its current gain; the box itself never mutes or filters it. The box rises over 1.2 s, releases over 2.2 s and plays once. Short phrases last 6.5 s; the garden song lasts 33.62 s. Farewell41 follows the completed garden song.

## Weather and action cues

The night score is The Teacher, 114.648 s, at .36, with a four-second repeat overlap (110.648 s). The 140.124 s thunder/rain bed is .11, repeats with a four-second overlap (136.124 s), and continues between rooms. Indoor rain uses 1400 Hz filtering, 1600 Hz in the epilogue; WebGL uses the filtered copies. Cemetery uses rainfall.ogg at .17.

Connected dream rooms share daylight until the maze storm. The hall's glazed door and all three study-window faces use the same weather state. The oven starts at .26 of the 8.4 s insert: its bell at 3.4 s lands at 5.584 s, alongside the tray reveal at 5.578 s. Pantry completion and the Act II title card keep their existing quiet timing.

## Verification

Run QA/CrossfadeAudio.Tests.ps1 and QA/AudioCueMap.Tests.ps1. Build Windows and WebGL, complete both pursuit routes and both endings. Wait beyond a full FunnelPart1 cycle in the cemetery; verify Part 2 only in the flashback, then Part 1 on return. Also verify music-box/BGM overlap, night bed return, connected weather and garden save/load continuation. Keep v61 logs and captures under .diag/hearth-v61.
