$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path -LiteralPath '.').Path.TrimEnd('\')
$reportRoot = Join-Path $projectRoot 'docs\implementation\level-cleanup-execution-20261110'
$state = Get-Content -LiteralPath (Join-Path $reportRoot 'execution-state.json') -Raw | ConvertFrom-Json
$backupRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot $state.backupRoot))
$workers = @(Get-Process -Name node,python,python3,deno,bun -ErrorAction SilentlyContinue)
if ($workers.Count -ne 0) { throw 'A possible web/runtime worker is active; inspect service usage before deleting dist.' }
$rows = @(Import-Csv -LiteralPath (Join-Path $projectRoot 'docs\implementation\level-cleanup-manifest-20261110\temporary-output-candidates.csv'))
foreach ($row in $rows) {
    $target = [IO.Path]::GetFullPath((Join-Path $projectRoot $row.path))
    if (-not $target.StartsWith($projectRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw "Target outside project: $target" }
    if (-not (Test-Path -LiteralPath $target -PathType Leaf)) { throw "Missing exact file: $target" }
    if ((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLowerInvariant() -ne $row.sha256) { throw "Fingerprint changed: $target" }
    $backup = [IO.Path]::GetFullPath((Join-Path $backupRoot $row.path))
    if (-not $backup.StartsWith($backupRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Invalid backup target' }
    if ((Get-FileHash -LiteralPath $backup -Algorithm SHA256).Hash.ToLowerInvariant() -ne $row.sha256) { throw "Backup mismatch: $backup" }
}
$done = @()
foreach ($row in $rows) {
    $target = [IO.Path]::GetFullPath((Join-Path $projectRoot $row.path))
    Remove-Item -LiteralPath $target
    $done += [pscustomobject]@{ path=$row.path; sha256=$row.sha256; bytes=[long]$row.bytes; deleted=$true }
}
$done | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $reportRoot 'actual-cache-deletions.json') -Encoding utf8
[pscustomobject]@{ knownRuntimeWorkers=$workers.Count; deletedFiles=$done.Count; bytes=($done | Measure-Object -Property bytes -Sum).Sum; recursiveDelete=$false } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $reportRoot 'cache-service-check.json') -Encoding utf8
Write-Output "Deleted $($done.Count) approved cache/build files; source and backups retained."
