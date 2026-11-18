param([string]$BuildName='Trial33-20261116-01',[string]$RunName='baked-player')
$ErrorActionPreference='Stop'
$projectRoot=(Get-Location).Path
$buildRoot=Join-Path $projectRoot ('Builds/Windows64/'+$BuildName)
$resultRoot=Join-Path $projectRoot ('docs/implementation/transition-loading-20261116/'+$RunName)
if(Test-Path -LiteralPath $resultRoot){throw 'Use a fresh isolated run directory'}
New-Item -ItemType Directory -Path $resultRoot | Out-Null
[IO.File]::WriteAllText((Join-Path $resultRoot 'delta-command.json'),'{"id":"boot-pacing","performanceOnly":true,"steps":[{"action":"frame-rate","value":60,"seconds":0.1}]}')
$launchArgs=@('-windward-s8-root',('"{0}"' -f $resultRoot),'-windward-s8-driver','-windward-authoring-probe','-windward-authoring-level','windward-preserved-ebea5339d09d4c6782746720ba0cf155','-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',('"{0}"' -f (Join-Path $resultRoot 'Player.log')))
$proc=Start-Process -FilePath (Join-Path $buildRoot 'Windward.exe') -WorkingDirectory $buildRoot -ArgumentList $launchArgs -WindowStyle Hidden -PassThru
function Wait-Result([string]$Name,[int]$Seconds){
    $timer=[Diagnostics.Stopwatch]::StartNew()
    do {
        Start-Sleep -Milliseconds 250
        $proc.Refresh()
        if($proc.HasExited){throw ('Player exited: '+$proc.ExitCode)}
        if(Test-Path -LiteralPath (Join-Path $resultRoot $Name)){return}
    }while($timer.Elapsed.TotalSeconds -lt $Seconds)
    throw ('Timeout: '+$Name)
}
function Command([string]$Id,$Steps){
    $request=@{id=$Id;performanceOnly=$true;steps=$Steps}|ConvertTo-Json -Depth 6 -Compress
    $tempPath=Join-Path $resultRoot 'pending-command.tmp'
    [IO.File]::WriteAllText($tempPath,$request)
    Move-Item -LiteralPath $tempPath -Destination (Join-Path $resultRoot 'delta-command.json')
    Wait-Result ($Id+'.result.json') 30
    $result=Get-Content -LiteralPath (Join-Path $resultRoot ($Id+'.result.json')) -Raw|ConvertFrom-Json
    if(!$result.driverCompleted){throw $result.failure}
    return $result
}
try {
    Wait-Result 'authoring-entry.json' 90
    Wait-Result 'boot-pacing.result.json' 10
    $entry=Get-Content -LiteralPath (Join-Path $resultRoot 'authoring-entry.json') -Raw|ConvertFrom-Json
    if($entry.result -ne 'READY'){throw $entry.failure}
    $null=Command 'settle' @(@{action='frame-rate';value=60;seconds=.2},@{action='keys';keys=@();seconds=.4})
    $forward=Command 'c-b' @(@{action='profile-start';seconds=.05},@{action='keys';keys=@('A');seconds=.7},@{action='keys';keys=@();seconds=.6},@{action='profile-stop';seconds=.05})
    $state=$forward.trace[-1].sample
    if($state.room -ne 'wwr-prologue-80db955d83d136f9' -or $state.crossings -lt 1 -or !$state.ground -or $state.error -or $state.roomError){throw 'C to B did not complete normally'}
    $back=Command 'b-c' @(@{action='profile-start';seconds=.05},@{action='keys';keys=@('D');seconds=.75},@{action='keys';keys=@();seconds=.4},@{action='profile-stop';seconds=.05})
    $state=$back.trace[-1].sample
    if($state.room -ne 'wwr-prologue-4731e58e3d55a12c' -or $state.crossings -lt 2 -or $state.error -or $state.roomError){throw 'B to C did not complete normally'}
    $messages=@()
    if(Test-Path (Join-Path $resultRoot 'runtime-messages.jsonl')){$messages=@(Get-Content (Join-Path $resultRoot 'runtime-messages.jsonl')|ForEach-Object {$_|ConvertFrom-Json})}
    $summary=[pscustomobject]@{pid=$proc.Id;entry=$entry.result;forward=$forward.trace[-1].sample;back=$back.trace[-1].sample;errors=@($messages|Where-Object {$_.type -in @('Error','Exception','Assert')});warnings=@($messages|Where-Object {$_.type -eq 'Warning'})}
    $summary|ConvertTo-Json -Depth 6|Set-Content (Join-Path $resultRoot 'summary.json') -Encoding utf8
    [IO.File]::WriteAllText((Join-Path $resultRoot 'delta-command.json'),'{"id":"exit","steps":[{"action":"quit"}]}')
    if(!$proc.WaitForExit(15000)){throw 'Player quit timed out'}
    $summary|ConvertTo-Json -Depth 6
} finally {
    $proc.Refresh()
    if(!$proc.HasExited){$proc.CloseMainWindow()|Out-Null;$proc.WaitForExit(5000)|Out-Null}
}
