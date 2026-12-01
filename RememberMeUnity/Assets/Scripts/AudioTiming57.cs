namespace RememberMe
{
    // Single source of truth for the supplied score. Change a timing here only
    // after checking the measured sample alignment and the AudioScenes note.
    internal static class AudioTiming57
    {
        internal const string NightScore = "The Teacher - Philip Glass&Paul Leonard-Morgan_[cut_115sec]";
        internal const string NightStorm = "thunder&rain";
        internal const string CemeteryScore = "FunnelPart1";
        internal const string FlashbackScore = "FunnelPart2";

        // The supplied storm is 140.1 seconds. A four-second overlap keeps its
        // final rain tail under the next roll instead of exposing an edit.
        internal const float NightStormLoopFade = 4f;
        // Rain and score both run in the opening; the score stays foreground.
        internal const float NightRainVolume = .11f;
        internal const float NightScoreVolume = .36f;

        // FunnelPart1 is a continuous cemetery bed. No breathing rest is allowed.
        internal const float CemeteryLoopFade = 3.5f;

        // The Teacher is 114.65 seconds. Fade the last four seconds into the
        // opening ambience rather than stopping or leaving a silence.
        internal const float TeacherLoopFade = 4f;

        // Part 2 continues the same master from 11.5165 seconds into Part 1.
        internal const float BakingHandoff = 11.5165f;
        internal const float BakingHandoffFade = 1.8f;
        internal const float BakingLoopFade = 2.4f;

        // Maze Part 2 begins at the measured shared passage.
        internal const float MazeHandoff = 27.433f;
        internal const float MazeLoopFade = 1.8f;

        // Chase Part 2 shares the master from 36.7558 seconds. Its repeat
        // passage is trimmed at both ends to keep the loud tail out of the seam.
        internal const float ChaseHandoff = 36.7558f;
        internal const float ChaseRepeatFrom = 2.76f;
        internal const float ChaseRepeatAt = 24.32f;
        internal const float ChaseLoopFade = 1.8f;

        // Relax Part 2 starts in the same recording at 57.03683 seconds. The
        // repeat passage runs from 13.050 to 107.606 seconds with a long overlap.
        internal const float RelaxHandoff = 57.03683f;
        internal const float RelaxRepeatFrom = 13.050f;
        internal const float RelaxRepeatAt = 107.606f;
        internal const float RelaxLoopFade = 2.4f;

        // Music box: rise slowly, settle slowly, and crossfade a replaced phrase
        // instead of cutting it off at full level.
        internal const float MusicBoxFadeIn = 1.2f;
        internal const float MusicBoxFadeOut = 2.2f;
        internal const float MusicBoxVolume = .42f;
        internal const float MusicBoxShortLength = 6.5f;

        // Bake insert: the tray starts sliding out at .664 of 8.4 seconds; the
        // oven bell is 3.4 seconds into its clip, so the cue starts at .26.
        internal const float BakeInsertSeconds = 8.4f;
        internal const float OvenCueAt = .26f;
        internal const float OvenBellOffset = 3.4f;
    }
}
