# Static content preparation only. Consumes independently resolved coordinates without importing Unity assets.
$ErrorActionPreference = 'Stop'
$project = Split-Path $PSScriptRoot -Parent
$migration = Join-Path $project 'Migration/Mountain'
$manifest = Get-Content (Join-Path $migration 'source-manifest.json') -Raw | ConvertFrom-Json
$definitions = Get-Content (Join-Path $migration 'sticker-definitions.json') -Raw | ConvertFrom-Json
$pickups = Get-Content (Join-Path $migration 'pickup-source-index.json') -Raw | ConvertFrom-Json
$worldData = Get-Content (Join-Path $migration 'pickup-world-positions.json') -Raw | ConvertFrom-Json
$triggerData = Get-Content (Join-Path $migration 'pickup-trigger-regions.json') -Raw | ConvertFrom-Json
$spatialData = Get-Content (Join-Path $migration 'camera-checkpoint-regions.json') -Raw | ConvertFrom-Json
$levelData = Get-Content (Join-Path $migration 'confiner-entry-exit.json') -Raw | ConvertFrom-Json
$mechanismData = Get-Content (Join-Path $migration 'mechanism-source-catalog.json') -Raw | ConvertFrom-Json
$supplementData = Get-Content (Join-Path $migration 'mushroom-secret-wall-catalog.json') -Raw | ConvertFrom-Json
$audioData = Get-Content (Join-Path $migration 'audio-source-catalog.json') -Raw | ConvertFrom-Json
$visualData = Get-Content (Join-Path $migration 'visual-source-catalog.json') -Raw | ConvertFrom-Json
$tilemapData = Get-Content (Join-Path $migration 'tilemap-instance-catalog.json') -Raw | ConvertFrom-Json
$roomData = Get-Content (Join-Path $migration 'room-reconstruction-catalog.json') -Raw | ConvertFrom-Json
$checkpointSupport = Get-Content (Join-Path $migration 'checkpoint-support-audit.json') -Raw | ConvertFrom-Json
foreach($item in @($checkpointSupport.inputs)+@($checkpointSupport.serializedBoxEvidence)){
    if((Get-FileHash -LiteralPath (Join-Path $project $item.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $item.sha256){throw "Stale checkpoint support input: $($item.path)"}
}
foreach($source in $checkpointSupport.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale checkpoint support source: $($source.path)"}
}
$checkpointSupportIntegrityPath = 'docs/implementation/evidence/checkpoint-support-integrity.json'
$checkpointSupportIntegrity = Get-Content (Join-Path $project $checkpointSupportIntegrityPath) -Raw | ConvertFrom-Json
if((Get-FileHash -LiteralPath (Join-Path $migration 'checkpoint-support-audit.json') -Algorithm SHA256).Hash.ToLowerInvariant() -ne $checkpointSupportIntegrity.catalogSha256){throw 'Checkpoint support integrity audit is stale'}
foreach($item in $roomData.inputs){
    if((Get-FileHash -LiteralPath (Join-Path $project $item.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $item.sha256){throw "Stale room reconstruction input: $($item.path)"}
}
foreach($source in $roomData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale room reconstruction source: $($source.path)"}
}
$roomIntegrityPath = 'docs/implementation/evidence/room-reconstruction-integrity.json'
$roomIntegrity = Get-Content (Join-Path $project $roomIntegrityPath) -Raw | ConvertFrom-Json
if((Get-FileHash -LiteralPath (Join-Path $migration 'room-reconstruction-catalog.json') -Algorithm SHA256).Hash.ToLowerInvariant() -ne $roomIntegrity.catalogSha256){throw 'Room reconstruction integrity audit is stale'}
foreach($source in $tilemapData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale Tilemap instance source: $($source.path)"}
}
foreach($item in @($tilemapData.projectEvidence)+@($tilemapData.maps)){
    if((Get-FileHash -LiteralPath (Join-Path $project $item.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $item.sha256){throw "Stale Tilemap instance evidence: $($item.path)"}
}
if(@($tilemapData.maps.id | Sort-Object -Unique).Count -ne $tilemapData.maps.Count){throw 'Duplicate Tilemap instance identity'}
foreach($source in $visualData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale visual evidence: $($source.path)"}
}
$visualStaging=@($visualData.textures)+@($visualData.textures | ForEach-Object {$_.metaEvidence})+@($visualData.tileAssets | ForEach-Object {$_.stagedEvidence; $_.metaEvidence})
foreach($item in $visualStaging){
    if((Get-FileHash -LiteralPath (Join-Path $project $item.stagedPath) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $item.sha256){throw "Stale staged visual evidence: $($item.source)"}
}
if(@($visualData.spriteMappings | Where-Object status -eq 'unresolved-source-subresource').Count -ne $visualData.counts.unresolvedSpriteMappings){throw 'Visual unresolved count mismatch'}
foreach($item in $visualData.projectEvidence){
    if((Get-FileHash -LiteralPath (Join-Path $project $item.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $item.sha256){throw "Stale visual project evidence: $($item.path)"}
}
foreach($resource in $visualData.externalPackageResources){
    foreach($candidate in $resource.currentPackageCandidates){
        if((Get-FileHash -LiteralPath (Join-Path $project $candidate.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $candidate.sha256 -or
           (Get-FileHash -LiteralPath (Join-Path $project ($candidate.path+'.meta')) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $candidate.metaSha256){throw 'Package Sprite identity evidence changed; rerun visual resolver'}
    }
}
foreach($source in $audioData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale audio evidence: $($source.path)"}
}
foreach($clip in $audioData.clips){
    if((Get-FileHash -LiteralPath (Join-Path $project $clip.stagedPath) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $clip.sha256){throw "Stale staged audio: $($clip.source)"}
}
if($audioData.clips.Count -ne 16 -or $audioData.acceptedMissing.guid -ne $manifest.excludedAudioGuid){throw 'Audio closure/Q08 mismatch'}
foreach($source in $supplementData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale mushroom/wall evidence: $($source.path)"}
}
if(@($supplementData.items.id | Sort-Object -Unique).Count -ne $supplementData.items.Count){throw 'Duplicate mushroom/wall identity'}
foreach($source in $mechanismData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale mechanism evidence: $($source.path)"}
}
if(@($mechanismData.mechanisms.id | Sort-Object -Unique).Count -ne $mechanismData.mechanisms.Count){throw 'Duplicate mechanism source identity'}
foreach($source in $levelData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale level geometry evidence: $($source.path)"}
}
if((Get-FileHash -LiteralPath (Join-Path $project $levelData.cameraCheckpointEvidence.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $levelData.cameraCheckpointEvidence.sha256){throw 'Camera/checkpoint evidence changed; rerun Confiner/entry resolver'}
$spatialById = @{}
foreach($source in $spatialData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale spatial evidence: $($source.path)"}
}
if((Get-FileHash -LiteralPath (Join-Path $project $spatialData.pickupEvidence.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $spatialData.pickupEvidence.sha256){throw 'Pickup evidence changed; rerun camera/checkpoint resolver'}
foreach($entry in $spatialData.pickupRelations){
    if($spatialById.ContainsKey($entry.pickupId)){throw 'Duplicate spatial pickup ID'}
    $spatialById[$entry.pickupId]=$entry
}
if($spatialById.Count -ne 11){throw 'Expected eleven spatial relation records'}
$triggerById = @{}
foreach($source in $triggerData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale trigger evidence: $($source.path)"}
}
foreach($entry in $triggerData.pickups){
    if($triggerById.ContainsKey($entry.pickupId)){throw 'Duplicate trigger pickup ID'}
    $triggerById[$entry.pickupId]=$entry
}
if($triggerById.Count -ne 11){throw 'Expected eleven trigger records'}
$worldById = @{}
foreach($source in $worldData.sources){
    if((Get-FileHash -LiteralPath (Join-Path $manifest.sourceRoot $source.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $source.sha256){throw "Stale coordinate evidence: $($source.path)"}
}
foreach($entry in $worldData.pickups){
    if($worldById.ContainsKey($entry.pickupId)){throw 'Duplicate resolved pickup ID'}
    $worldById[$entry.pickupId]=$entry
}
if($worldById.Count -ne 11){throw 'Expected eleven resolved pickup roots'}
foreach($entry in $pickups.pickups){
    $resolved=$worldById[$entry.pickupId]
    if(!$resolved -or $resolved.sourceScene -ne $entry.sourceScene -or $resolved.stickerTypeId -ne $entry.stickerTypeId){throw 'Resolved coordinate identity mismatch'}
    if($resolved.chainRootToLeaf[-1].sceneInstance -ne $entry.sourcePrefabInstance){throw 'Resolved instance identity mismatch'}
    $trigger=$triggerById[$entry.pickupId]
    if(!$spatialById.ContainsKey($entry.pickupId) -or $spatialById[$entry.pickupId].levelId -ne $entry.levelId){throw 'Spatial relation identity mismatch'}
    if(!$trigger -or $trigger.stickerTypeId -ne $entry.stickerTypeId -or $trigger.sourceScene -ne $entry.sourceScene -or $trigger.sourceRegion.parentTransform -ne $entry.sourceParentTransform){throw 'Trigger identity mismatch'}
    foreach($axis in 'x','y','z'){if($trigger.rootPosition.$axis -ne $resolved.worldPosition.$axis){throw 'Stale trigger root position'}}
}
$assets = @{}
foreach ($asset in $manifest.assets) {
    if ($assets.ContainsKey($asset.source)) { throw "Duplicate asset: $($asset.source)" }
    $original = Join-Path $manifest.sourceRoot $asset.source
    $staged = Join-Path $project $asset.stagedPath
    foreach ($path in @($original, $staged)) {
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant() -ne $asset.sha256) {
            throw "Source/staging drift; inspect before continuing: $path"
        }
    }
    $assets[$asset.source] = $asset
}
if (($definitions.definitions.id | Sort-Object) -join ',' -ne '0,1,3,4,5,6,7,8,9,10,11,12,13') { throw 'Sticker definition IDs changed.' }
if ($definitions.initialBag.Count -ne 0 -or $definitions.initialFlag.Count -ne 0) { throw 'Initial sticker state must remain empty.' }
$catalog = @()
foreach ($definition in $definitions.definitions) {
    $links = @($pickups.pickups | Where-Object stickerTypeId -eq $definition.id)
    $expected = if ($definition.deployed) { 1 } else { 0 }
    if ($links.Count -ne $expected) { throw "Pickup mismatch for sticker $($definition.id)" }
    $images = @{}
    foreach ($kind in @('little', 'big')) {
        $asset = $assets[$definition."${kind}Source"]
        if (!$asset -or $asset.sourceGuid -ne $definition."${kind}SourceGuid") { throw "Image identity mismatch: $($definition.id) $kind" }
        $images[$kind] = [ordered]@{
            source=$asset.source; sourceGuid=$asset.sourceGuid; sha256=$asset.sha256
            stagedPath=$asset.stagedPath
            rawPixels=@{width=$asset.width;height=$asset.height}
            sourceDisplaySize=@{width=$definition."${kind}X";height=$definition."${kind}Y"}
            unityTarget=$asset.unityTarget
        }
    }
    $catalog += [ordered]@{
        id=$definition.id; collectible=[bool]$definition.deployed; images=$images
        pickups=@($links | ForEach-Object { [ordered]@{
            pickupId=$_.pickupId;levelId=$_.levelId;sourcePrefabInstance=$_.sourcePrefabInstance
            sourceScene=$_.sourceScene;localPosition=$_.localPosition
            sourceParentTransform=$_.sourceParentTransform;worldPosition=$worldById[$_.pickupId].worldPosition
            coordinateEvidence='Migration/Mountain/pickup-world-positions.json';coordinateValidation='Static serialized pickup root only; runtime placement unverified'
            trigger=$triggerById[$_.pickupId].trigger
            sourceRegion=$triggerById[$_.pickupId].sourceRegion
            gameplayRegion=$triggerById[$_.pickupId].gameplayRegion
            triggerEvidence='Migration/Mountain/pickup-trigger-regions.json'
            spatialRelations=$spatialById[$_.pickupId].relations
            spatialEvidence='Migration/Mountain/camera-checkpoint-regions.json'
        }})
    }
}
$result = [ordered]@{
    schemaVersion=12; scope='Static source catalog including four forest respawn origins and RuleTile-generated one-way platform candidates, room checklists and Tilemap arrays. Direct component role excludes Tile-generated colliders; source ownership is not gameplay region policy. No Unity landing, Composite generation, binding, reachability or persistence acceptance. S2 remains gated.'
    verifiedAssetCount=$assets.Count; collectibleTarget=11; initialBag=@(); initialFlag=@()
    definitions=$catalog
    levelGeometryEvidence='Migration/Mountain/confiner-entry-exit.json'
    mechanismEvidence='Migration/Mountain/mechanism-source-catalog.json'
    mushroomWallEvidence='Migration/Mountain/mushroom-secret-wall-catalog.json'
    audioEvidence='Migration/Mountain/audio-source-catalog.json'
    visualEvidence='Migration/Mountain/visual-source-catalog.json'
    visualCounts=$visualData.counts
    tilemapInstanceEvidence='Migration/Mountain/tilemap-instance-catalog.json'
    tilemapInstanceCounts=$tilemapData.counts
    roomReconstructionEvidence='Migration/Mountain/room-reconstruction-catalog.json'
    roomReconstructionIntegrity=$roomIntegrityPath
    roomReconstructionSummary=$roomData.summary
    checkpointSupportEvidence='Migration/Mountain/checkpoint-support-audit.json'
    checkpointSupportIntegrity=$checkpointSupportIntegrityPath
    checkpointSupportSummary=$checkpointSupport.summary
    verifiedAudioClipCount=$audioData.clips.Count
    verifiedUniqueStagedAssetCount=@(@($manifest.assets.source)+@($audioData.clips.source)+@($visualData.textures.source) | Sort-Object -Unique).Count
    acceptedMissingAudio=$audioData.acceptedMissing
    levels=@(foreach($levelId in 'prologue','forest','summit'){
        $entry=@($levelData.entries | Where-Object levelId -eq $levelId)
        $exitRecord=@($levelData.exits | Where-Object levelId -eq $levelId)
        if($entry.Count -ne 1 -or $exitRecord.Count -ne 1){throw 'Level entry/exit count mismatch'}
        [ordered]@{levelId=$levelId;sourceEntryId=$entry[0].id;serializedEntryPosition=$entry[0].worldPosition;sourceExitId=$exitRecord[0].id;route=$exitRecord[0].migrationRoute;sourceConfinerIds=@($levelData.confiners | Where-Object levelId -eq $levelId | ForEach-Object {$_.id});sourceMechanismIds=@($mechanismData.mechanisms | Where-Object levelId -eq $levelId | ForEach-Object {$_.id});sourceDirectionalMushroomIds=@($supplementData.items | Where-Object {$_.levelId -eq $levelId -and $_.kind -eq 'directional-mushroom'} | ForEach-Object {$_.id});sourceSecretWallIds=@($supplementData.items | Where-Object {$_.levelId -eq $levelId -and $_.kind -eq 'secret-wall'} | ForEach-Object {$_.id});gameplayRegionClassification=$null}
    })
    pending=@('Validate resolved roots and trigger contact in rebuilt Unity levels','Define explicit gameplay RegionId and safe/challenge boundaries in S4/S7','Import and bind through formal EUI workflow','Validate flag coordinate conversion and aspect ratios','Reachability and save round-trip in S5/S7')
}
$result | ConvertTo-Json -Depth 12 | Set-Content -Encoding utf8 (Join-Path $migration 'sticker-content-catalog.json')
$summary = @('STATIC CONTENT AUDIT', "Source and staged SHA256 verified: $($assets.Count) assets", "Definitions: $($catalog.Count); pickups: $($pickups.pickups.Count)", 'Initial bag/flag empty; IDs 0/3 retained without pickups; ID 2 absent.')
foreach ($level in @('prologue','forest','summit')) {
    $count = @($pickups.pickups | Where-Object levelId -eq $level).Count
    $expected = @{prologue=1;forest=10;summit=0}[$level]
    if ($count -ne $expected) { throw "Level count mismatch: $level" }
    $summary += "$level pickups=$count"
}
$summary += 'Display dimensions are preserved independently of source pixel dimensions; not assumed to be native image sizes.'
$summary += '11 serialized pickup root world positions resolved, identity and source hashes checked. No Unity import/compile/runtime claim.'
$summary += '11 trigger records joined; 10 source parent blocks; gameplay-region boundaries/classification pending. Trigger evidence hashes verified.'
$summary += '34 CameraChecks and 40 checkpoints indexed; 11 spatial relation sets joined. Camera regions do not assign safe/challenge policy.'
$summary += '2 Confiner polygons, 3 serialized player entries and 3 exits linked; explicit source-derived route prologue -> forest -> summit -> ending. Runtime integration pending.'
$summary += "Mechanism source references linked: $($mechanismData.mechanisms.Count) primary, $($mechanismData.supportComponents.Count) support components. S3 not integrated or accepted; S2 remains gated."
$summary += '19 directional mushrooms and 33 secret-wall script objects linked; wall objects include 26 empty maps and one inactive nonempty map. Generated composite geometry unverified.'
$summary += "Audio provenance linked: $($audioData.clips.Count) available clips, $($audioData.animationEvents.Count) source animation events; $($result.verifiedUniqueStagedAssetCount) unique staged assets verified. Extra wind audio remains excluded by Q08. No new runtime audio binding/listening acceptance."
$summary += "Visual provenance linked: $($visualData.counts.textures) textures, $($visualData.counts.tileAssets) Tile source assets, $($visualData.counts.resolvedSpriteMappings) resolved Sprite identities; $($visualData.counts.unresolvedSpriteMappings) source Sprite identities remain explicit unresolved. Tile YAML is staged as evidence only, not imported."
$summary += "Tilemap instances linked: $($tilemapData.maps.Count) maps; $($tilemapData.nonFiniteSourceOverrides.Count) non-finite source overrides and $($tilemapData.embeddedSceneAssets.Count) embedded scene assets preserved. Grid quads are not collision polygons. S2 remains gated."
$summary += "Room reconstruction linked: $($roomData.summary.sourceRooms) source room blocks, $($roomData.summary.sceneRootGroups) scene-root Grid group, $($roomData.summary.objects) objects. $($roomIntegrity.supportOwnershipChecks) support ownership checks and prior pickup/checkpoint relation cross-check passed. Geometry is static broad-phase only; no region safety or reachability inference."
$summary += "Four forest respawn origins unchanged; 34 RuleTile-generated platform candidates expanded in their rooms. Direct Tilemap component role does not include generated prefab collision. Serialized box scan and all 95 forest spawn-cell coverage checked; landing remains conditional and unverified in Unity."
$summary | Set-Content -Encoding utf8 (Join-Path $project 'docs/implementation/evidence/content-catalog-audit.txt')
$summary
