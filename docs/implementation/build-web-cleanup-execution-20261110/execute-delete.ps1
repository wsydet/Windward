$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path -LiteralPath '.').Path.TrimEnd('\')
$reportRoot = Join-Path $projectRoot 'docs\implementation\build-web-cleanup-execution-20261110'
& python (Join-Path $reportRoot 'delete_gate.py') preflight
if ($LASTEXITCODE -ne 0) { throw 'Deletion gate failed; originals untouched' }
$state = Get-Content -LiteralPath (Join-Path $reportRoot 'state.json') -Raw | ConvertFrom-Json
$backupRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot $state.backupRoot))
if (-not $backupRoot.StartsWith($projectRoot + '\.utmp\build-web-cleanup-approved-', [StringComparison]::OrdinalIgnoreCase)) { throw 'Unexpected backup root' }
$items = Get-Content -LiteralPath (Join-Path $reportRoot 'delete-roots.json') -Raw | ConvertFrom-Json
$journal = @()
$journalPath = Join-Path $reportRoot 'deletion-journal.json'
$state.deletionStarted = $true
$state.status = 'deleting exact approved copies after archive verification'
$state | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $reportRoot 'state.json') -Encoding utf8
foreach ($item in $items) {
    $source = [IO.Path]::GetFullPath((Join-Path $projectRoot $item.source))
    $target = [IO.Path]::GetFullPath((Join-Path $projectRoot $item.quarantine))
    $allowed = ($item.source -match '^Builds/Windows64/[^/]+$') -or ($item.source -in @('docs/Tools/RoomTerrainLab/node_modules','docs/Tools/RoomTerrainLabMiaoda/node_modules','docs/Tools/RoomTerrainLab/dist')) -or ($item.source -match '^docs/Tools/RoomTerrainLabMiaoda/logs/[^/]+$')
    if (-not $allowed -or -not $source.StartsWith($projectRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or -not $target.StartsWith($backupRoot + '\deletion-quarantine\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe source or quarantine path' }
    if (Test-Path -LiteralPath $target) { throw 'Quarantine already exists; inspect journal' }
    if ((Get-Item -LiteralPath $source -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Unexpected source link' }
    New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($target)) -Force | Out-Null
    $entry = [pscustomobject]@{ id=$item.id; source=$item.source; quarantine=$item.quarantine; files=$item.files; bytes=$item.bytes; status='moving'; utc=[DateTime]::UtcNow.ToString('o') }
    $journal += $entry
    $journal | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $journalPath -Encoding utf8
    Move-Item -LiteralPath $source -Destination $target
    $entry.status = 'quarantined'
    $journal | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $journalPath -Encoding utf8
    & python (Join-Path $reportRoot 'delete_gate.py') quarantine $item.id $item.quarantine
    if ($LASTEXITCODE -ne 0) {
        if (-not (Test-Path -LiteralPath $source)) { Move-Item -LiteralPath $target -Destination $source }
        $entry.status = 'restored-after-validation-failure'
        $journal | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $journalPath -Encoding utf8
        throw 'Quarantine validation failed; stopped'
    }
    if ((Get-Item -LiteralPath $target -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Unexpected quarantine link' }
    # Absolute source/destination scope checked above, exact contents checked after atomic move.
    Remove-Item -LiteralPath $target -Recurse -Force
    $entry.status = 'deleted-verified-copy'
    $journal | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $journalPath -Encoding utf8
    Write-Output ('Deleted verified copy: ' + $item.source)
}
# Remove only the now-empty named build parents, never recurse over them.
foreach ($relative in @('Builds\Windows64','Builds')) {
    $parent = [IO.Path]::GetFullPath((Join-Path $projectRoot $relative))
    if ($parent -notin @((Join-Path $projectRoot 'Builds\Windows64'),(Join-Path $projectRoot 'Builds'))) { throw 'Unexpected build parent' }
    if ((Test-Path -LiteralPath $parent) -and @(Get-ChildItem -LiteralPath $parent -Force).Count -eq 0) { Remove-Item -LiteralPath $parent -Force }
}
& python (Join-Path $reportRoot 'delete_gate.py') after
if ($LASTEXITCODE -ne 0) { throw 'Final source protection check failed; inspect backups' }
$state.status = 'approved copies deleted; protected sources verified; documentation pending'
$state | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $reportRoot 'state.json') -Encoding utf8
