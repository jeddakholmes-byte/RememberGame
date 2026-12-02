**English** · [简体中文](SoundSettings61.zh-CN.md)

# Pause-menu sound settings

Both chapters use the existing paper-themed uGUI menu. **Sound settings** opens two 0–100% sliders: **Music** and **Sound effects**. Drag with the mouse, use Up/Down to select and Left/Right to adjust, then Back or Escape to return to Pause. Closing the panel saves preferences; they remain available across scenes and later launches.

Music includes the background scores and music-box melodies. Sound effects include rain, room ambience, footsteps, doors and other action sounds. Authored cue gains and crossfade levels remain independent from user gains. Muting does not stop a playhead or change the selected score. A separate latch source keeps the door cue on the effects control.

The implementation uses the existing audio sources and `AudioPreferences` to retain each source's unscaled level. No package or mixer asset is added. Verification uses separate preference keys from normal gameplay.

Validation covers both pause-menu entry points, actual slider events, visible percentages, mute/restore, score continuity, saved values, scene changes, and the full Windows/WebGL story regression. The audio controller test suite also checks independent gains, persistence and muted playback continuity.
