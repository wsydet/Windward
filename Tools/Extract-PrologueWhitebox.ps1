# Read-only, deliberately narrow extractor for the verified empty-base LevelChip collision map.
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$source='C:/Users/wuyu/My/Mountain'
$scene=Join-Path $source 'Assets/Level/Level-Prologue.unity'
$text=[IO.File]::ReadAllText($scene)
$rooms=@()
foreach($block in [regex]::Matches($text,'(?ms)^--- !u!1001 &(\d+)\r?\n(.*?)(?=^--- !u!|\z)')) {
    $body=$block.Groups[2].Value
    if($body -notmatch 'm_SourcePrefab: \{fileID: 100100000, guid: 96cc037d65a993d49b767b687e792a84,') {continue}
    if($body -notmatch 'm_TransformParent: \{fileID: 0\}') {throw 'Non-root chip needs hierarchy resolution.'}
    $props=@{}
    foreach($m in [regex]::Matches($body,'- target: \{fileID: (\d+),[^\r\n]+\r?\n\s+propertyPath: ([^\r\n]+)\r?\n\s+value: ([^\r\n]*)\r?\n\s+objectReference: ([^\r\n]+)')) {
        $props[$m.Groups[1].Value+':'+$m.Groups[2].Value]=@{value=$m.Groups[3].Value;reference=$m.Groups[4].Value}
    }
    function Number($id,$field,$fallback) {
        $key="$id`:$field"
        if($props.ContainsKey($key)){return [double]::Parse($props[$key].value,[Globalization.CultureInfo]::InvariantCulture)}
        return [double]$fallback
    }
    $offset=@{x=0.0;y=0.0}
    foreach($transform in @('6271823672180501265','6271823672125988805','6271823670962273762')) {
        foreach($axis in @('x','y','z')) {
            if((Number $transform "m_LocalScale.$axis" 1) -ne 1){throw 'Scaled chip needs matrix conversion.'}
            if((Number $transform "m_LocalRotation.$axis" 0) -ne 0){throw 'Rotated chip needs matrix conversion.'}
        }
        if((Number $transform 'm_LocalRotation.w' 1) -ne 1){throw 'Non-identity rotation.'}
        $offset.x+=Number $transform 'm_LocalPosition.x' 0
        $defaultY=if($transform -eq '6271823672125988805') {-.25} else {0}
        $offset.y+=Number $transform 'm_LocalPosition.y' $defaultY
    }
    $map='6271823670962273789'
    $asset=$props["$map`:m_TileAssetArray.Array.data[0].m_Data"].reference
    if($asset -notmatch 'guid: bcd28ce2e856fd040a8679354598e5a3'){throw 'Unknown collision tile.'}
    $count=[int](Number $map 'm_Tiles.Array.size' 0)
    $cells=@()
    for($i=0;$i -lt $count;$i++) {
        if((Number $map "m_Tiles.Array.data[$i].second.m_TileIndex" 0) -ne 0){throw 'Additional collision tile requires inspection.'}
        $x=Number $map "m_Tiles.Array.data[$i].first.x" 0
        $y=Number $map "m_Tiles.Array.data[$i].first.y" 0
        $cells+=@{x=$x+$offset.x+.5;y=$y+$offset.y+.5}
    }
    $rooms+=@{sourceInstance=$block.Groups[1].Value;offset=$offset;cells=$cells;count=$count}
}
if($rooms.Count -ne 4){throw 'Expected four prologue chips.'}
@{sourceScene='Assets/Level/Level-Prologue.unity';sourceSha256=(Get-FileHash $scene -Algorithm SHA256).Hash.ToLowerInvariant();cellSize=1;rooms=$rooms;scope='Collision-map geometry only. No hazards, secrets, pickups, camera zones or reachability sign-off.'} |
    ConvertTo-Json -Depth 8 | Set-Content -Encoding utf8 (Join-Path $root 'Migration/Mountain/prologue-whitebox.json')
$rooms | ForEach-Object {[pscustomobject]@{instance=$_.sourceInstance;cells=$_.count;x=$_.offset.x;y=$_.offset.y}}
