param([switch]$SpatialOnly,[switch]$SofaOnly,[switch]$PresentationOnly,[switch]$ChaseOnly,[string]$GameFolder='windows-delivery')
$ErrorActionPreference='Stop'
$task61=$PSScriptRoot
$executable63 = if ([IO.Path]::IsPathRooted($GameFolder)) { Join-Path $GameFolder 'RememberMe.exe' } else { Join-Path (Join-Path $task61 $GameFolder) 'RememberMe.exe' }
function Play61($arguments61,$name61,$marker61) {
    $log61=Join-Path $task61 ($name61+'.log')
    if(Test-Path -LiteralPath $log61){Move-Item -LiteralPath $log61 -Destination ($log61+'.'+[DateTime]::UtcNow.Ticks+'.previous')}
    $capture63 = Join-Path $task61 $name61
    $command63 = ($arguments61 + @('-screen-width','1152','-screen-height','800','-logFile',('"'+$log61+'"'),'-kitchen-capture',('"'+$capture63+'"'))) -join ' '
    $run61=Start-Process -FilePath $executable63 -WindowStyle Hidden -PassThru -ArgumentList $command63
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
if($PresentationOnly){Play61 @('-remember-smoke','-presentation-check') 'presentation' 'V61_PRESENTATION_PASS';exit}
if($SofaOnly){Play61 @('-kitchen-check','-cafe-report') 'sofa-with-dad' 'ending=quiet_sit';exit}
if($ChaseOnly){Play61 @('-kitchen-check','-cafe-glasshouse') 'glasshouse-search' 'ending=count_to_two';exit}
Play61 @('-kitchen-check','-spatial-check') 'spatial' 'V59_SPATIAL_PASS'
if(!$SpatialOnly){
    Play61 @('-remember-smoke','-cafe-walk','-with-kitchen') 'family-cafe-story' 'KITCHEN_ROUTE_PASS'
    Play61 @('-kitchen-check','-cafe-report') 'porch-report' 'location=Porch report=True'
    Play61 @('-kitchen-check','-cafe-glasshouse') 'glasshouse-independent' 'location=DeepRoom report=False'
    Play61 @('-kitchen-check','-cafe-glasshouse','-cafe-report') 'glasshouse-report' 'location=DeepRoom report=True'
}
