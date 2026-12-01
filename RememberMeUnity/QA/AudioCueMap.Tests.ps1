# Guard the exact supplied-score map. These values are deliberately not rediscovered
# by ear during a visual polish pass.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$timing = Get-Content -Raw (Join-Path $root 'Assets/Scripts/AudioTiming57.cs')
$expected = [ordered]@{
    NightStormLoopFade = '4f'
    TeacherLoopFade = '4f'
    CemeteryLoopFade = '3.5f'
    BakingHandoff = '11.5165f'
    BakingHandoffFade = '1.8f'
    BakingLoopFade = '2.4f'
    MazeHandoff = '27.433f'
    MazeLoopFade = '1.8f'
    ChaseHandoff = '36.7558f'
    ChaseRepeatFrom = '2.76f'
    ChaseRepeatAt = '24.32f'
    ChaseLoopFade = '1.8f'
    RelaxHandoff = '57.03683f'
    RelaxRepeatFrom = '13.050f'
    RelaxRepeatAt = '107.606f'
    RelaxLoopFade = '2.4f'
    MusicBoxFadeIn = '1.2f'
    MusicBoxFadeOut = '2.2f'
    MusicBoxVolume = '.42f'
    OvenCueAt = '.26f'
}
foreach ($item in $expected.GetEnumerator()) {
    $pattern = 'const\s+float\s+' + [regex]::Escape($item.Key) + '\s*=\s*' + [regex]::Escape($item.Value) + '\s*;'
    if ($timing -notmatch $pattern) { throw "AudioTiming57 missing $($item.Key) = $($item.Value)" }
}
$act1 = Get-Content -Raw (Join-Path $root 'Assets/Scripts/Act1Game.cs')
if ($act1 -match 'breathingGap\s*:\s*cemetery') { throw 'Cemetery still uses a silent breathing gap' }
if ($act1 -match 'breathingGap\s*:\s*5\.5f') { throw 'A score cue still uses the removed 5.5 second rest' }
$kitchen = Get-Content -Raw (Join-Path $root 'Assets/Scripts/KitchenPrototype.cs')
if ($kitchen -match 'breathingGap') { throw 'Kitchen score must not insert a breathing gap' }
foreach ($marker in @('110.648', '136.124', '11.5165', '27.433', '36.7558', '57.03683', '5.584', '5.578')) {
    if ((Get-Content -Raw (Join-Path $root 'Docs/AudioScenes.md')) -notmatch [regex]::Escape($marker)) {
        throw "AudioScenes.md does not document $marker"
    }
}
Write-Output 'AUDIO_CUE_MAP_TESTS_PASS'
