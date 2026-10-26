param([Parameter(Mandatory)][string]$StorageRoot, [Parameter(Mandatory)][string]$Plan)
$ErrorActionPreference = 'Stop'
$command = Get-Content -Raw -LiteralPath $Plan | ConvertFrom-Json
if ($command.id -notmatch '^[A-Za-z0-9-]+$') { throw 'Invalid command id.' }
$result = Join-Path $StorageRoot ($command.id + '.result.json')
$accepted = Join-Path $StorageRoot ($command.id + '.command.json')
$queue = Join-Path $StorageRoot 'delta-command.json'
if ((Test-Path -LiteralPath $result) -or (Test-Path -LiteralPath $accepted) -or (Test-Path -LiteralPath $queue)) {
    throw 'Command already accepted/completed, or queue occupied; inspect existing outcome instead of repeating.'
}
Copy-Item -LiteralPath $Plan -Destination (Join-Path $StorageRoot 'delta-command.pending')
Move-Item -LiteralPath (Join-Path $StorageRoot 'delta-command.pending') -Destination $queue
$deadline = [DateTime]::UtcNow.AddSeconds(60)
while (-not (Test-Path -LiteralPath $result)) {
    if ([DateTime]::UtcNow -gt $deadline) { throw "Command result not ready; do not repeat. Inspect $StorageRoot" }
    Start-Sleep -Milliseconds 200
}
$data = Get-Content -Raw -LiteralPath $result | ConvertFrom-Json
[pscustomobject]@{result=$result;driverCompleted=$data.driverCompleted;failure=$data.failure;samples=$data.trace.Count;audioClips=($data.audio.clip -join ', ')} | ConvertTo-Json
