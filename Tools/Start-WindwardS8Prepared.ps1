param([string]$StorageRoot)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$buildRoot = Join-Path $projectRoot 'Builds/Windows64/S8-20261026-07-DeltaFixed'
$executable = Join-Path $buildRoot 'Windward.exe'
if (-not (Test-Path -LiteralPath $executable)) { throw "Prepared build missing: $executable" }
$allowedRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot 'Library/WindwardS8'))
if ([string]::IsNullOrWhiteSpace($StorageRoot)) {
    $sessionName = 'Prepared-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0, 6)
    $StorageRoot = Join-Path $allowedRoot $sessionName
}
if (-not [IO.Path]::IsPathFullyQualified($StorageRoot)) { throw 'StorageRoot must be absolute.' }
$StorageRoot = [IO.Path]::GetFullPath($StorageRoot)
if (-not $StorageRoot.StartsWith($allowedRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Use a dedicated child directory under Library/WindwardS8; existing acceptance saves are protected.'
}
New-Item -ItemType Directory -Path $StorageRoot -Force | Out-Null
Write-Output "Isolated progress and observation: $StorageRoot"
Write-Output 'Build 07: formal entry and bounded core delta checks completed; full acceptance remains deferred.'
Write-Output 'Starts at the normal main menu; no acceptance cases or gameplay inputs run automatically.'
$arguments = @('-windward-s8-root', ('"' + $StorageRoot + '"'), '-logFile',
    ('"' + (Join-Path $StorageRoot 'Player.log') + '"'),
    '-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '720')
$playerProcess = Start-Process -FilePath $executable -WorkingDirectory $buildRoot -ArgumentList $arguments -PassThru
$playerProcess.WaitForExit()
Write-Output "Player exit code: $($playerProcess.ExitCode)"


