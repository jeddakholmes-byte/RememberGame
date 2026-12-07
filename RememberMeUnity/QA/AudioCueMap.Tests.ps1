# Guard the v58 complete-intro policy and measured Part 2 repeat passages.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$timing = Get-Content -Raw (Join-Path $root 'Assets/Scripts/AudioTiming57.cs')
$expected = [ordered]@{
    NightStormLoopFade = '4f'
    TeacherLoopFade = '4f'
    CemeteryLoopFade = '3.5f'
    BakingRepeatFrom = '5.55238f'
    BakingLoopFade = '2.4f'
    MazeLoopFade = '1.8f'
    ChaseRepeatFrom = '2.76f'
    ChaseRepeatAt = '24.32f'
    ChaseLoopFade = '1.8f'
    RelaxRepeatFrom = '13.050f'
    RelaxRepeatAt = '107.606f'
    RelaxLoopFade = '2.4f'
    MusicBoxFadeIn = '1.2f'
    MusicBoxFadeOut = '2.2f'
    MusicBoxVolume = '.17f'
    OvenCueAt = '.26f'
}
foreach ($item in $expected.GetEnumerator()) {
    $pattern = 'const\s+float\s+' + [regex]::Escape($item.Key) + '\s*=\s*' + [regex]::Escape($item.Value) + '\s*;'
    if ($timing -notmatch $pattern) { throw "AudioTiming57 missing $($item.Key) = $($item.Value)" }
}
$act1 = Get-Content -Raw (Join-Path $root 'Assets/Scripts/Act1Game.cs')
if ($act1 -match 'next\s*:\s*(cemetery|album)') { throw 'Cemetery/flashback queues a different score on a timer' }
if ($act1 -notmatch 'cemetery\s*\?\s*funeralMusic\s*:\s*album\s*\?\s*argumentMusic') {
    throw 'Cemetery Part 1 and flashback Part 2 must be selected by room state'
}
if ($act1 -match 'breathingGap\s*:\s*cemetery') { throw 'Cemetery still uses a silent breathing gap' }
if ($act1 -match 'breathingGap\s*:\s*5\.5f') { throw 'A score cue still uses the removed 5.5 second rest' }
$kitchen = Get-Content -Raw (Join-Path $root 'Assets/Scripts/KitchenPrototype.cs')
if ($kitchen -match 'breathingGap') { throw 'Kitchen score must not insert a breathing gap' }
foreach ($marker in @('completeIntro: true', '5.55238', '110.648', '136.124', '5.584', '5.578')) {
    if ((Get-Content -Raw (Join-Path $root 'Docs/AudioScenes.md')) -notmatch [regex]::Escape($marker)) {
        throw "AudioScenes.md does not document $marker"
    }
}
Write-Output 'AUDIO_CUE_MAP_TESTS_PASS'
