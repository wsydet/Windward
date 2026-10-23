param([string]$MountainRoot = 'C:\Users\wuyu\My\Mountain')
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$cameraPath = Join-Path $projectRoot 'Migration/Mountain/camera-checkpoint-regions.json'
$flowPath = Join-Path $projectRoot 'Migration/Mountain/confiner-entry-exit.json'
$camera = Get-Content -LiteralPath $cameraPath -Raw | ConvertFrom-Json
$flow = Get-Content -LiteralPath $flowPath -Raw | ConvertFrom-Json
$checks = @()
$seen = @{}
foreach ($source in @($camera.sources) + @($flow.sources)) {
    if ($seen.ContainsKey($source.path)) {
        if ($seen[$source.path] -ne $source.sha256) { throw "Conflicting evidence hashes: $($source.path)" }
        continue
    }
    $sourcePath = [IO.Path]::GetFullPath((Join-Path $MountainRoot $source.path))
    $allowedPrefix = [IO.Path]::GetFullPath($MountainRoot).TrimEnd('\','/') + [IO.Path]::DirectorySeparatorChar
    if (-not $sourcePath.StartsWith($allowedPrefix, [StringComparison]::OrdinalIgnoreCase)) { throw 'Source outside Mountain' }
    $actual = (Get-FileHash -LiteralPath $sourcePath -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -ne $source.sha256) { throw "Source changed: $($source.path); re-resolve only changed source before consuming" }
    $seen[$source.path] = $actual
    $checks += [pscustomobject]@{path=$source.path;sha256=$actual}
}
$checkpoints = @($camera.regions | Where-Object kind -eq 'checkpoint' | ForEach-Object {
    [pscustomobject]@{
        checkpointId=$_.id;levelId=$_.levelId;recoveryPosition=$_.worldPosition
        activeInHierarchy=$_.activeInHierarchy;scriptEnabled=$_.scriptEnabled
        triggerBoxes=@($_.colliders | Select-Object worldCenter,worldAabb,activeInHierarchy,enabled,isTrigger)
        source=$_.source;productRegionId=$null;productRegionKind=$null
        baselinePolicy='validated-entry-at-original-origin-zero-velocity'
    }
})
if ($checkpoints.Count -ne 40 -or @($checkpoints.checkpointId | Sort-Object -Unique).Count -ne 40) { throw 'Expected 40 unique source checkpoints' }
$levels = @('prologue','forest','summit' | ForEach-Object {
    $id = $_
    $entry = @($flow.entries | Where-Object levelId -eq $id)
    $exit = @($flow.exits | Where-Object levelId -eq $id)
    if ($entry.Count -ne 1 -or $exit.Count -ne 1) { throw "Expected unique entry and exit: $id" }
    [pscustomobject]@{
        levelId=$id;sourceEntryId=$entry[0].id;entryPosition=$entry[0].worldPosition
        sourceExitId=$exit[0].id;exitTriggerBoxes=@($exit[0].colliders | Select-Object worldCenter,worldAabb,activeInHierarchy,enabled,isTrigger)
        sourceRoute=$exit[0].migrationRoute;runtimeScenePath=$null
        status='source-data-prepared-not-runtime-wired'
    }
})
$output = [pscustomobject]@{
    schemaVersion=1;scope='S4 static source contract preparation; no Unity acceptance'
    frameworkVersion='0.21.2';templateVersion='0.11.1';templateHash='22dd884949be5e2697a2606d5da00c46'
    sourceEvidence=@(@{path='Migration/Mountain/camera-checkpoint-regions.json';sha256=(Get-FileHash $cameraPath).Hash.ToLowerInvariant()},
        @{path='Migration/Mountain/confiner-entry-exit.json';sha256=(Get-FileHash $flowPath).Hash.ToLowerInvariant()})
    verifiedMountainSources=$checks;levels=$levels;checkpoints=$checkpoints
    regionRule='CameraCheck and Confiner are not product safe regions; null classification must fail configuration validation'
}
$outPath = Join-Path $projectRoot 'Migration/Mountain/s4-flow-source-plan.json'
$output | ConvertTo-Json -Depth 14 | Set-Content -LiteralPath $outPath -Encoding utf8
[pscustomobject]@{verifiedSources=$checks.Count;levels=$levels.Count;checkpoints=$checkpoints.Count;output=$outPath} | ConvertTo-Json
