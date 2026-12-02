param([switch]$SpatialOnly,[switch]$SofaOnly,[switch]$PresentationOnly,[switch]$ChaseOnly,[string]$GameFolder='windows-delivery')
$ErrorActionPreference='Stop'
$task61=$PSScriptRoot
if([IO.Path]::IsPathRooted($GameFolder)){$GameFolder=[IO.Path]::GetRelativePath($task61,$GameFolder)}
function Play61($arguments61,$name61,$marker61) {
    $log61=Join-Path $task61 ($name61+'.log')
    if(Test-Path -LiteralPath $log61){Move-Item -LiteralPath $log61 -Destination ($log61+'.'+[DateTime]::UtcNow.Ticks+'.previous')}
    $run61=Start-Process (Join-Path $task61 ($GameFolder+'/RememberMe.exe')) -WindowStyle Hidden -PassThru -ArgumentList (
        $arguments61+@('-screen-width','1152','-screen-height','800','-logFile',$log61,'-kitchen-capture',(Join-Path $task61 $name61)))
    $deadline61=[DateTime]::UtcNow.AddMinutes(25)
    try {
        while(!$run61.HasExited) {
            if((Test-Path $log61) -and (Select-String -LiteralPath $log61 -Pattern '^\w*Exception:|^V59_SPATIAL_FAILURE:|d3d11: failed' -Quiet)) {
                Get-Content $log61 -Tail 25
                throw "Player failed: $name61"
            }
            if([DateTime]::UtcNow -gt $deadline61){throw "Timed out: $name61"}
            Start-Sleep -Milliseconds 1000
        }
        if($run61.ExitCode -ne 0 -or !(Select-String -LiteralPath $log61 -SimpleMatch $marker61 -Quiet)) {
            Get-Content $log61 -Tail 25
            throw "Verification failed: $name61"
        }
        Write-Output $marker61
    } finally {if(!$run61.HasExited){Stop-Process -Id $run61.Id}}
}
if($SofaOnly){Play61 @('-kitchen-check','-sofa-check') 'sofa' 'SOFA_COVER_PASS';exit}
if($PresentationOnly){Play61 @('-remember-smoke','-presentation-check') 'presentation' 'V61_PRESENTATION_PASS';exit}
if($ChaseOnly){Play61 @('-kitchen-check','-chase-check') 'chase' 'KITCHEN_ROUTE_PASS';exit}
Play61 @('-kitchen-check','-spatial-check') 'spatial' 'V59_SPATIAL_PASS'
if(!$SpatialOnly){Play61 @('-remember-smoke','-with-kitchen') 'playthrough' 'KITCHEN_ROUTE_PASS'}
