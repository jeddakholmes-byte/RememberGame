namespace RememberMe
{
    // Cue gains and repeat passages. Every two-part score finishes its whole intro.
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

        // Cemetery loops Part 1. Part 2 belongs only to the family flashback.
        internal const float CemeteryLoopFade = 3.5f;

        // The Teacher is 114.65 seconds. Fade the last four seconds into the
        // opening ambience rather than stopping or leaving a silence.
        internal const float TeacherLoopFade = 4f;

        // Match the last 2.4 seconds against the recurring piano phrase, rather than
        // superimposing unrelated beats at the file's opening.
        internal const float BakingRepeatFrom = 5.55238f;
        internal const float BakingLoopFade = 2.4f;

        internal const float MazeLoopFade = 1.8f;

        // Trim only the repeated passage, after the full intro and first Part 2 play.
        internal const float ChaseRepeatFrom = 2.76f;
        internal const float ChaseRepeatAt = 24.32f;
        internal const float ChaseLoopFade = 1.8f;

        // The relax repeat passage has a long overlap; Part 1 always finishes first.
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
