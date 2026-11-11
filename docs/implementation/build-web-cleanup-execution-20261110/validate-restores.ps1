$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path -LiteralPath '.').Path.TrimEnd('\')
$reportRoot = Join-Path $projectRoot 'docs\implementation\build-web-cleanup-execution-20261110'
$state = Get-Content -LiteralPath (Join-Path $reportRoot 'state.json') -Raw | ConvertFrom-Json
$backupRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot $state.backupRoot))
if (-not $backupRoot.StartsWith($projectRoot + '\.utmp\build-web-cleanup-approved-', [StringComparison]::OrdinalIgnoreCase)) { throw 'Unexpected archive root' }
$catalog = Get-Content -LiteralPath (Join-Path $backupRoot 'build-cas\catalog.json') -Raw | ConvertFrom-Json
$checks = @()
foreach ($package in $catalog.packages) {
    $name = [string]$package.name
    if ($name -match '[\\/:]' -or $name -eq '..') { throw 'Invalid build name' }
    $target = [IO.Path]::GetFullPath((Join-Path $backupRoot ('restore-validation\' + $name)))
    $validationRoot = [IO.Path]::GetFullPath((Join-Path $backupRoot 'restore-validation'))
    if (-not $target.StartsWith($validationRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Restore path outside validation root' }
    & python (Join-Path $reportRoot 'restore_build.py') $name
    if ($LASTEXITCODE -ne 0) { throw "Actual restore verification failed: $name" }
    $record = Get-Content -LiteralPath (Join-Path $reportRoot ('restore-checks\' + $name + '.json')) -Raw | ConvertFrom-Json
    if (-not $record.allFileHashesVerified -or -not $record.directoryShapeVerified -or $record.packageSHA256 -ne $package.packageSHA256) { throw 'Restore proof mismatch' }
    $checks += $record
    $checks | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $reportRoot 'build-restore-results.json') -Encoding utf8
    # Only this newly created, verified temporary copy is removed; originals are untouched here.
    if ((Get-Item -LiteralPath $target).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Unexpected restore link' }
    Remove-Item -LiteralPath $target -Recurse -Force
    Write-Output "Restored, verified and removed temporary copy: $name"
}
if ($checks.Count -ne 37) { throw 'Expected all 37 packages' }
$state.archiveComplete = $true
$state.status = 'all archives verified; 37 packages actually restored; ready for final deletion preflight'
$state | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $reportRoot 'state.json') -Encoding utf8
