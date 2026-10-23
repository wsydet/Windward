# Static pickup trigger/source-region audit. No Unity or Mountain writes.
param([string]$SourceRoot='C:/Users/wuyu/My/Mountain')
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Resolve-WindwardPickupTransforms.ps1') -SourceRoot $SourceRoot | Out-Null
$worldData=Get-Content (Join-Path $migration 'pickup-world-positions.json') -Raw | ConvertFrom-Json
$prefabPath='Assets/Prefab/Temp/temp-collection.prefab'
$prefab=Read-Document $prefabPath
$colliderId='2671575898444952193'
$collider=$prefab[$colliderId]
if($collider.type -ne '61'){throw 'Expected BoxCollider2D'}
$scalarFields=@('m_Enabled','m_IsTrigger','m_UsedByComposite','m_AutoTiling','m_EdgeRadius')
$extraPaths=@('Assets/Script/StickerCollect.cs','Assets/Script/StickerCollect.cs.meta','Assets/Script/CameraCheck.cs','Assets/Script/RebirthArea.cs','Assets/Anim/Collection/temp-collection.controller','Assets/Anim/Collection/temp-collection.controller.meta','Assets/Anim/Collection/Sticker-idle.anim','Assets/Anim/Collection/Sticker-idle.anim.meta')
foreach($path in $extraPaths){$sourceHashes[$path]=(Get-FileHash -LiteralPath (Join-Path $SourceRoot $path) -Algorithm SHA256).Hash.ToLowerInvariant()}
$clip=[IO.File]::ReadAllText((Join-Path $SourceRoot 'Assets/Anim/Collection/Sticker-idle.anim'))
foreach($field in 'm_PositionCurves','m_ScaleCurves','m_RotationCurves','m_EulerCurves','m_FloatCurves'){if($clip -notmatch "(?m)^  $field`: \[\]\r?$"){throw "Review animated trigger: $field"}}
$records=@()
foreach($pickup in $worldData.pickups){
    $scene=Read-Document $pickup.sourceScene
    $instance=$scene[$pickup.chainRootToLeaf[1].sceneInstance]
    foreach($field in 'm_RemovedComponents','m_AddedComponents','m_AddedGameObjects'){
        if($instance.text -match "(?m)^    $field`:" -and $instance.text -notmatch "(?m)^    $field`: \[\]\r?$"){throw "Review instance structural override $field"}
    }
    $offset=Read-Vector $collider.text 'm_Offset' @('x','y')
    $size=Read-Vector $collider.text 'm_Size' @('x','y')
    $flags=@{}
    foreach($field in $scalarFields){$flags[$field]=[double](Match-Required $collider.text "(?m)^  $field`: ([^\r\n]+)").Groups[1].Value}
    $overrides=@();$otherOverrides=@()
    $pattern='- target: \{fileID: (-?\d+), guid: ([a-f0-9]+), type: 3\}\r?\n\s+propertyPath: ([^\r\n]+)\r?\n\s+value: ([^\r\n]*)\r?\n\s+objectReference: ([^\r\n]+)'
    foreach($match in [regex]::Matches($instance.text,$pattern)){
        $target=$match.Groups[1].Value;$property=$match.Groups[3].Value;$value=$match.Groups[4].Value
        $record=@{target=$target;property=$property;value=$value;objectReference=$match.Groups[5].Value;serialization=$match.Value}
        if($target -eq $colliderId){
            if($match.Groups[2].Value -ne 'f53ec849d91c4694a82e45256eaa3169'){throw 'Collider GUID mismatch'}
            if($property -match '^m_(Offset|Size)\.([xy])$'){
                $kind=$Matches[1];$axis=$Matches[2];$number=[double]::Parse($value,[Globalization.CultureInfo]::InvariantCulture)
                if($kind -eq 'Offset'){$offset[$axis]=$number}else{$size[$axis]=$number}
            }elseif($property -in $scalarFields){$flags[$property]=[double]::Parse($value,[Globalization.CultureInfo]::InvariantCulture)}else{throw "Unsupported collider override $property"}
            $overrides+=$record
        }else{$otherOverrides+=$record}
    }
    if($flags.m_IsTrigger -ne 1 -or $flags.m_Enabled -ne 1 -or $flags.m_AutoTiling -ne 0 -or $flags.m_UsedByComposite -ne 0 -or $flags.m_EdgeRadius -ne 0){throw 'Review nonstandard trigger configuration'}
    if($size.x -le 0 -or $size.y -le 0){throw 'Invalid trigger size'}
    $center=@{x=$pickup.worldPosition.x+$offset.x;y=$pickup.worldPosition.y+$offset.y;z=$pickup.worldPosition.z}
    $bounds=@{min=@{x=$center.x-$size.x/2;y=$center.y-$size.y/2};max=@{x=$center.x+$size.x/2;y=$center.y+$size.y/2}}
    $parent=$pickup.chainRootToLeaf[0]
    $regionId="$($pickup.levelId)-source-block-$($parent.sceneInstance)"
    $records+=[ordered]@{
        pickupId=$pickup.pickupId;stickerTypeId=$pickup.stickerTypeId;levelId=$pickup.levelId;sourceScene=$pickup.sourceScene
        rootPosition=$pickup.worldPosition
        trigger=@{type='BoxCollider2D';componentFileId=$colliderId;sourceLine=$collider.line;sourceSerialization=$collider.text;relativeOffset=$offset;size=$size;flags=$flags;sceneOverrides=$overrides;worldCenter=$center;worldAabb=$bounds}
        sourceRegion=@{id=$regionId;basis='Serialized parent ownership, not geometric containment or gameplay policy';parentPrefab=$parent.sourcePrefab;parentInstance=$parent.sceneInstance;parentTransform=$pickup.strippedParent.fileId;parentPosition=$parent.position;sourceLine=$parent.sceneInstanceLine}
        gameplayRegion=@{regionId=$null;classification=$null;status='Pending explicit S4/S7 boundary and challenge/safe configuration; camera/checkpoint/parent ownership does not imply safety'}
        otherInstanceOverrides=$otherOverrides
    }
}
if($records.Count -ne 11){throw 'Expected 11 triggers'}
$sources=@()
foreach($key in ($sourceHashes.Keys|Sort-Object)){
    $hash=(Get-FileHash -LiteralPath (Join-Path $SourceRoot $key) -Algorithm SHA256).Hash.ToLowerInvariant()
    if($hash -ne $sourceHashes[$key]){throw "Source changed: $key"}
    $sources+=@{path=$key;sha256=$hash}
}
[ordered]@{schemaVersion=1;scope='Static serialized trigger AABB and source parent ownership; not runtime overlap, reachability or gameplay-region acceptance';sourceRoot=$SourceRoot;sources=$sources;pickups=$records} | ConvertTo-Json -Depth 16 | Set-Content -Encoding utf8 (Join-Path $migration 'pickup-trigger-regions.json')
$table=@('# 拾取触发器与来源区域静态审计','','所有坐标均为世界 XY；单位旋转/缩放。来源区域为父关卡块归属，不是安全/挑战分类。','','| 拾取点 | 偏移 | 尺寸 | AABB min | AABB max | 来源父实例 |','| --- | --- | --- | --- | --- | --- |')
foreach($r in $records){$t=$r.trigger;$table+="| $($r.pickupId) | $($t.relativeOffset.x), $($t.relativeOffset.y) | $($t.size.x), $($t.size.y) | $($t.worldAabb.min.x), $($t.worldAabb.min.y) | $($t.worldAabb.max.x), $($t.worldAabb.max.y) | $($r.sourceRegion.parentInstance) |"}
$table+=@('',"已核对 11 个触发器、$(@($records.sourceRegion.id|Sort-Object -Unique).Count) 个来源父块和 $($sources.Count) 份来源哈希。",'每点覆盖字段及原始组件序列化见 Migration/Mountain/pickup-trigger-regions.json。','运行时接触、玩家碰撞体膨胀后的可触及范围、遮挡、可达性及安全/挑战区域边界未验证；S2 未通过。')
$table | Set-Content -Encoding utf8 (Join-Path $project 'docs/implementation/evidence/pickup-trigger-regions.md')
$table
