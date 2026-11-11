param([ValidateSet('Install', 'Start', 'Status', 'Uninstall')][string]$Action = 'Install')
$ErrorActionPreference = 'Stop'
$taskName = 'Windward-RoomTerrainLab-8794'
$healthUrl = 'http://127.0.0.1:8794/__lab_health'

function Get-LabHealth {
    try {
        $health = Invoke-RestMethod -Uri $healthUrl -TimeoutSec 2
        if ($health.service -eq 'windward-terrain-lab') { return $health }
    } catch { }
    return $null
}

if ($Action -eq 'Uninstall') {
    Stop-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue
    Unregister-ScheduledTask -TaskName $taskName -Confirm:$false
    Write-Output 'Removed automatic startup. Web data and backups were retained.'
    exit
}
if ($Action -eq 'Install') {
    $pythonw = (Get-Command pythonw.exe).Source
    $scriptPath = Join-Path $PSScriptRoot 'serve_lab.py'
    $identity = [System.Security.Principal.WindowsIdentity]::GetCurrent().Name
    $taskAction = New-ScheduledTaskAction -Execute $pythonw -Argument ('"{0}"' -f $scriptPath) -WorkingDirectory $PSScriptRoot
    $trigger = New-ScheduledTaskTrigger -AtLogOn -User $identity
    # A repeating trigger also recovers externally terminated processes, for
    # which Scheduler's RestartOnFailure alone is not reliable on this machine.
    $watchdog = New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(1) -RepetitionInterval (New-TimeSpan -Minutes 1)
    $principal = New-ScheduledTaskPrincipal -UserId $identity -LogonType Interactive -RunLevel Limited
    $settings = New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit ([TimeSpan]::Zero) -RestartCount 999 -RestartInterval (New-TimeSpan -Minutes 1) -MultipleInstances IgnoreNew
    Register-ScheduledTask -TaskName $taskName -Action $taskAction -Trigger @($trigger, $watchdog) -Principal $principal -Settings $settings -Description 'Local Windward Terrain Studio on 127.0.0.1:8794. Start at user logon; every minute start if stopped. No admin rights or stored password.' -Force | Out-Null
}
if ($Action -ne 'Status') {
    Start-ScheduledTask -TaskName $taskName
    for ($attempt = 0; $attempt -lt 20; $attempt++) {
        if (Get-LabHealth) { break }
        Start-Sleep -Milliseconds 500
    }
}
$task = Get-ScheduledTask -TaskName $taskName
$info = Get-ScheduledTaskInfo -TaskName $taskName
$health = Get-LabHealth
[pscustomobject]@{Task=$task.TaskName; State=$task.State; LastTaskResult=$info.LastTaskResult; Healthy=[bool]$health; URL='http://127.0.0.1:8794/'} | Format-List
if (-not $health) { throw 'Local server is not responding. Inspect .utmp/room-terrain-lab-service/server.log and check whether port 8794 is occupied.' }
