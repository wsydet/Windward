$ErrorActionPreference='Stop'
$projectRoot=(Get-Location).Path
$buildRoot=Join-Path $projectRoot 'Builds/Windows64/Trial33-20261116-01'
$smokeRoot=Join-Path $projectRoot 'docs/implementation/transition-loading-20261116/menu-smoke-native'
if(Test-Path -LiteralPath $smokeRoot){throw 'Smoke root already exists'}
New-Item -ItemType Directory -Path $smokeRoot | Out-Null
[IO.File]::WriteAllText((Join-Path $smokeRoot 'delta-command.json'),'{"id":"boot-pacing","performanceOnly":true,"steps":[{"action":"frame-rate","value":60,"seconds":0.1}]}')
$launchArgs=@('-windward-s8-root',('"{0}"' -f $smokeRoot),'-windward-s8-driver','-logFile',('"{0}"' -f (Join-Path $smokeRoot 'Player.log')),'-screen-fullscreen','1','-window-mode','borderless','-screen-width','3840','-screen-height','2160')
$proc=Start-Process -FilePath (Join-Path $buildRoot 'Windward.exe') -WorkingDirectory $buildRoot -ArgumentList $launchArgs -WindowStyle Hidden -PassThru
function Wait-File([string]$Name,[int]$Seconds){
    $timer=[Diagnostics.Stopwatch]::StartNew()
    do {
        Start-Sleep -Milliseconds 500
        $proc.Refresh()
        if($proc.HasExited){throw ('Player exited: '+$proc.ExitCode)}
        if(Test-Path -LiteralPath (Join-Path $smokeRoot $Name)){return}
    }while($timer.Elapsed.TotalSeconds -lt $Seconds)
    throw ('Timeout: '+$Name)
}
try {
    Wait-File 'runtime-current.json' 90
    Start-Sleep -Seconds 3
    Copy-Item (Join-Path $smokeRoot 'runtime-current.json') (Join-Path $smokeRoot 'menu.json')
    $menu=Get-Content -Encoding utf8 (Join-Path $smokeRoot 'menu.json') -Raw|ConvertFrom-Json
    if($menu.fullscreen -ne 'FullScreenWindow'){throw ('Unexpected screen mode: '+$menu.fullscreen)}
    '{"id":"entry","steps":[{"action":"start"},{"action":"wait","seconds":3},{"action":"pause"},{"action":"wait","seconds":1}]}' | Set-Content (Join-Path $smokeRoot 'delta-command.json') -Encoding utf8
    Wait-File 'entry.result.json' 35
    $entry=Get-Content -Encoding utf8 (Join-Path $smokeRoot 'entry.result.json') -Raw|ConvertFrom-Json
    if(!$entry.driverCompleted){throw $entry.failure}
    Start-Sleep -Seconds 2
    Copy-Item (Join-Path $smokeRoot 'runtime-current.json') (Join-Path $smokeRoot 'ready.json')
    $ready=Get-Content -Encoding utf8 (Join-Path $smokeRoot 'ready.json') -Raw|ConvertFrom-Json
    if($ready.fullscreen -ne 'FullScreenWindow' -or [string]::IsNullOrWhiteSpace($ready.level) -or $ready.error){throw 'Fullscreen chapter entry did not settle'}
    '{"id":"exit","steps":[{"action":"quit"}]}' | Set-Content (Join-Path $smokeRoot 'delta-command.json') -Encoding utf8
    if(!$proc.WaitForExit(15000)){throw 'Player quit timed out'}
    $messages=@()
    if(Test-Path (Join-Path $smokeRoot 'runtime-messages.jsonl')){$messages=@(Get-Content -Encoding utf8 (Join-Path $smokeRoot 'runtime-messages.jsonl')|ForEach-Object {$_|ConvertFrom-Json})}
    $summary=[pscustomobject]@{exitCode=$proc.ExitCode;fullscreen=$ready.fullscreen;width=$ready.width;height=$ready.height;level=$ready.level;errors=@($messages|Where-Object {$_.type -in @('Error','Exception','Assert')});warnings=@($messages|Where-Object {$_.type -eq 'Warning'})}
    $summary|ConvertTo-Json -Depth 5|Set-Content (Join-Path $smokeRoot 'summary.json') -Encoding utf8
    $summary|ConvertTo-Json -Depth 5
} finally {
    $proc.Refresh()
    if(!$proc.HasExited){$proc.CloseMainWindow()|Out-Null;$proc.WaitForExit(5000)|Out-Null}
}




