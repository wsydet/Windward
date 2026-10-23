# Narrow, fail-closed resolver for the verified pickup/root-prefab chains.
# Mountain is read-only. Unsupported nesting/rotation/scale is rejected, never silently flattened.
param([string]$SourceRoot = 'C:/Users/wuyu/My/Mountain')
$ErrorActionPreference = 'Stop'
$project = Split-Path $PSScriptRoot -Parent
$migration = Join-Path $project 'Migration/Mountain'
$index = Get-Content (Join-Path $migration 'pickup-source-index.json') -Raw | ConvertFrom-Json
$documents = @{}
$sourceHashes = @{}
$prefabs = @{
    '96cc037d65a993d49b767b687e792a84' = @{path='Assets/Prefab/LevelChip-.prefab';root='6271823672180501265'}
    '1792b3577b201634dbb3d6a1e2ceb310' = @{path='Assets/Prefab/Temp/LevelChip-Mushroom Forest.prefab';root='4419733977203046268'}
    'f53ec849d91c4694a82e45256eaa3169' = @{path='Assets/Prefab/Temp/temp-collection.prefab';root='2671575898444952199'}
}
function Read-Document([string]$relative) {
    if ($documents.ContainsKey($relative)) { return $documents[$relative] }
    $path = Join-Path $SourceRoot $relative
    $sourceHashes[$relative] = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()
    $text = [IO.File]::ReadAllText($path)
    $headers = [regex]::Matches($text, '(?m)^--- !u!(\d+) &(-?\d+)( stripped)?\r?$')
    $blocks = @{}
    $line=1; $previousStart=0
    for ($n=0; $n -lt $headers.Count; $n++) {
        $h=$headers[$n]; $end=if($n+1 -lt $headers.Count){$headers[$n+1].Index}else{$text.Length}
        $id=$h.Groups[2].Value
        if($blocks.ContainsKey($id)){throw "Duplicate fileID in $relative : $id"}
        $line+=([regex]::Matches($text.Substring($previousStart,$h.Index-$previousStart),"`n")).Count
        $previousStart=$h.Index
        $blocks[$id]=@{type=$h.Groups[1].Value;stripped=$h.Groups[3].Success;text=$text.Substring($h.Index,$end-$h.Index);line=$line}
    }
    $documents[$relative]=$blocks
    return $blocks
}
function Match-Required([string]$text,[string]$pattern) {
    $match=[regex]::Match($text,$pattern)
    if(!$match.Success){throw "Missing required serialization: $pattern"}
    return $match
}
function Read-Vector([string]$text,[string]$field,[string[]]$axes) {
    $line=(Match-Required $text "(?m)^  $field`: \{([^}]+)\}").Groups[1].Value
    $vector=[ordered]@{}
    foreach($axis in $axes){$v=(Match-Required $line "(?:^|, )$axis`: ([^,}]+)").Groups[1].Value;$vector[$axis]=[double]::Parse($v,[Globalization.CultureInfo]::InvariantCulture)}
    return $vector
}
function Resolve-Instance([hashtable]$scene,[string]$instanceId,[string]$guid,[string]$expectedParent) {
    if(!$prefabs.ContainsKey($guid)){throw "Unreviewed prefab $guid"}
    $spec=$prefabs[$guid]
    $metaPath=Join-Path $SourceRoot ($spec.path+'.meta')
    if([IO.File]::ReadAllText($metaPath) -notmatch "(?m)^guid: $guid\r?$"){throw 'Prefab GUID mismatch'}
    $sourceHashes[$spec.path+'.meta']=(Get-FileHash -LiteralPath $metaPath -Algorithm SHA256).Hash.ToLowerInvariant()
    $base=(Read-Document $spec.path)[$spec.root]
    if(!$base -or $base.type -ne '4' -or $base.stripped){throw 'Prefab root is not a concrete Transform'}
    if($base.text -notmatch 'm_Father: \{fileID: 0\}'){throw 'Nested base root requires hierarchy expansion'}
    $instance=$scene[$instanceId]
    if(!$instance -or $instance.type -ne '1001'){throw "Missing PrefabInstance $instanceId"}
    if($instance.text -notmatch "m_SourcePrefab: \{fileID: 100100000, guid: $guid,"){throw 'Instance source mismatch'}
    $parent=(Match-Required $instance.text 'm_TransformParent: \{fileID: (-?\d+)\}').Groups[1].Value
    if($parent -ne $expectedParent){throw "Unexpected parent $parent for $instanceId"}
    $position=Read-Vector $base.text 'm_LocalPosition' @('x','y','z')
    $rotation=Read-Vector $base.text 'm_LocalRotation' @('x','y','z','w')
    $scale=Read-Vector $base.text 'm_LocalScale' @('x','y','z')
    $baseValues=@{position=(Read-Vector $base.text 'm_LocalPosition' @('x','y','z'));rotation=(Read-Vector $base.text 'm_LocalRotation' @('x','y','z','w'));scale=(Read-Vector $base.text 'm_LocalScale' @('x','y','z'))}
    $overrides=@(); $seenProperties=@{}
    $pattern='- target: \{fileID: (-?\d+), guid: ([a-f0-9]+), type: 3\}\r?\n\s+propertyPath: ([^\r\n]+)\r?\n\s+value: ([^\r\n]*)\r?\n\s+objectReference: ([^\r\n]+)'
    foreach($m in [regex]::Matches($instance.text,$pattern)) {
        if($m.Groups[1].Value -ne $spec.root -or $m.Groups[2].Value -ne $guid){continue}
        $property=$m.Groups[3].Value
        if($property -match '^m_Local(Position|Rotation|Scale)\.([xyzw])$') {
            if($seenProperties.ContainsKey($property)){throw "Duplicate transform override: $property"}
            $seenProperties[$property]=$true
            $kind=$Matches[1].ToLowerInvariant();$axis=$Matches[2]
            $value=[double]::Parse($m.Groups[4].Value,[Globalization.CultureInfo]::InvariantCulture)
            switch($kind){position{$position[$axis]=$value} rotation{$rotation[$axis]=$value} scale{$scale[$axis]=$value}}
            $overrides+=@{property=$property;value=$value;sourceTransform=$spec.root;serialization=$m.Value}
        }
        elseif($property -eq 'm_Father'){throw 'Unexpected m_Father override'}
    }
    if($rotation.x -ne 0 -or $rotation.y -ne 0 -or $rotation.z -ne 0 -or $rotation.w -ne 1){throw 'Nonidentity rotation requires full matrix resolver'}
    if($scale.x -ne 1 -or $scale.y -ne 1 -or $scale.z -ne 1){throw 'Nonunit scale requires full matrix resolver'}
    return [ordered]@{sourcePrefab=$spec.path;guid=$guid;rootTransform=$spec.root;sourceTransformLine=$base.line;sourceTransformSerialization=$base.text;sceneInstance=$instanceId;sceneInstanceLine=$instance.line;parentTransform=$parent;base=$baseValues;overrides=$overrides;position=$position;rotation=$rotation;scale=$scale}
}
$resolved=@()
foreach($pickup in $index.pickups){
    $scene=Read-Document $pickup.sourceScene
    $parentBlock=$scene[$pickup.sourceParentTransform]
    if(!$parentBlock -or !$parentBlock.stripped -or $parentBlock.type -ne '4'){throw 'Expected a stripped parent Transform'}
    $source=Match-Required $parentBlock.text 'm_CorrespondingSourceObject: \{fileID: (-?\d+), guid: ([a-f0-9]+), type: 3\}'
    $parentGuid=$source.Groups[2].Value
    if(!$prefabs.ContainsKey($parentGuid) -or $source.Groups[1].Value -ne $prefabs[$parentGuid].root){throw 'Parent is not the reviewed prefab root'}
    $parentInstance=(Match-Required $parentBlock.text 'm_PrefabInstance: \{fileID: (\d+)\}').Groups[1].Value
    $parent=Resolve-Instance $scene $parentInstance $parentGuid '0'
    $child=Resolve-Instance $scene $pickup.sourcePrefabInstance 'f53ec849d91c4694a82e45256eaa3169' $pickup.sourceParentTransform
    $currentSticker=(Match-Required $scene[$pickup.sourcePrefabInstance].text 'propertyPath: stickerId\r?\n\s+value: (\d+)').Groups[1].Value
    if([int]$currentSticker -ne $pickup.stickerTypeId){throw 'Stale sticker ID in raw index'}
    $world=[ordered]@{}
    foreach($axis in @('x','y','z')) {
        if($child.position[$axis] -ne $pickup.localPosition.$axis){throw "Stale local coordinate: $($pickup.pickupId)"}
        $world[$axis]=$parent.position[$axis]+$child.position[$axis]
    }
    $resolved += [ordered]@{pickupId=$pickup.pickupId;stickerTypeId=$pickup.stickerTypeId;levelId=$pickup.levelId;sourceScene=$pickup.sourceScene;worldPosition=$world;chainRootToLeaf=@($parent,$child);strippedParent=@{fileId=$pickup.sourceParentTransform;line=$parentBlock.line;serialization=$parentBlock.text};validation='Static serialized root position resolved; all chain rotations identity and scales unit. Not Unity placement, trigger-center, reachability or save acceptance.'}
}
if($resolved.Count -ne 11 -or (@($resolved.pickupId|Sort-Object -Unique)).Count -ne 11){throw 'Expected 11 unique pickup roots'}
foreach($level in @(@{path='Assets/Level/Level-Prologue.unity';count=1},@{path='Assets/Level/Level-Forest/Level-Forest.unity';count=10},@{path='Assets/Level/Level-Top.unity';count=0})){
    $scene=Read-Document $level.path
    $actual=@($scene.Values|Where-Object {$_.type -eq '1001' -and $_.text.Contains('m_SourcePrefab: {fileID: 100100000, guid: f53ec849d91c4694a82e45256eaa3169,')}).Count
    if($actual -ne $level.count){throw "Source pickup count drift: $($level.path)"}
}
$sources=@()
foreach($key in ($sourceHashes.Keys|Sort-Object)){
    $after=(Get-FileHash -LiteralPath (Join-Path $SourceRoot $key) -Algorithm SHA256).Hash.ToLowerInvariant()
    if($after -ne $sourceHashes[$key]){throw "Source changed during read: $key"}
    $sources+=@{path=$key;sha256=$after}
}
[ordered]@{schemaVersion=1;method='Verified two-node translation chains; base TRS plus per-target scene overrides; reject other transforms';sourceRoot=$SourceRoot;sources=$sources;pickups=$resolved} | ConvertTo-Json -Depth 15 | Set-Content -Encoding utf8 (Join-Path $migration 'pickup-world-positions.json')
$table=@('# 贴纸拾取根世界坐标（静态解析）','','所有点 Z=0。以下不是碰撞中心、运行位置或可达性验收。完整字段来源、行号、覆盖值和 SHA256 见 pickup-world-positions.json。','','| 拾取点 | 父根位置 X,Y | 局部 X,Y | 世界 X,Y |','| --- | --- | --- | --- |')
foreach($r in $resolved){$a=$r.chainRootToLeaf[0].position;$b=$r.chainRootToLeaf[1].position;$w=$r.worldPosition;$table+="| $($r.pickupId) | $($a.x), $($a.y) | $($b.x), $($b.y) | $($w.x), $($w.y) |"}
$table | Set-Content -Encoding utf8 (Join-Path $project 'docs/implementation/evidence/pickup-world-coordinates.md')
$table
