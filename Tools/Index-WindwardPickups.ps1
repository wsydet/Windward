param([string]$SourceRoot = 'C:\Users\wuyu\My\Mountain')
$ErrorActionPreference = 'Stop'
$project = Split-Path $PSScriptRoot -Parent
$scenes = @(
    @{ id='prologue'; path='Assets/Level/Level-Prologue.unity'; count=1 },
    @{ id='forest'; path='Assets/Level/Level-Forest/Level-Forest.unity'; count=10 },
    @{ id='summit'; path='Assets/Level/Level-Top.unity'; count=0 }
)
$result = @()
foreach ($scene in $scenes) {
    $path = Join-Path $SourceRoot $scene.path
    $text = [IO.File]::ReadAllText($path)
    $items = @()
    foreach ($block in [regex]::Matches($text, '(?ms)^--- !u!1001 &(\d+)\r?\n(.*?)(?=^--- !u!|\z)')) {
        $body = $block.Groups[2].Value
        if ($body -notmatch 'm_SourcePrefab: \{fileID: 100100000, guid: f53ec849d91c4694a82e45256eaa3169,') { continue }
        $id = [regex]::Match($body, 'propertyPath: stickerId\r?\n\s+value: (\d+)')
        if (!$id.Success) { throw "Missing sticker ID override: $($scene.path) $($block.Groups[1].Value)" }
        $position = [ordered]@{}
        foreach ($axis in @('x','y','z')) {
            $value = [regex]::Match($body, "propertyPath: m_LocalPosition\.$axis\r?\n\s+value: ([^\r\n]+)")
            if (!$value.Success) { throw "Missing coordinate $axis" }
            $position[$axis] = [double]::Parse($value.Groups[1].Value, [Globalization.CultureInfo]::InvariantCulture)
        }
        $parent = [regex]::Match($body, 'm_TransformParent: \{fileID: (\d+)\}').Groups[1].Value
        $parentBlock = [regex]::Match($text, "(?ms)^--- !u!4 &$parent(?: stripped)?\r?\n.*?(?=^--- !u!|\z)").Value
        $typeId = [int]$id.Groups[1].Value
        $items += [ordered]@{
            pickupId = "$($scene.id)-sticker-$typeId"
            levelId = $scene.id
            sourceScene = $scene.path
            sourcePrefabInstance = $block.Groups[1].Value
            stickerTypeId = $typeId
            localPosition = $position
            sourceParentTransform = $parent
            sourceParentSerialization = $parentBlock
            worldPosition = $null
            validation = 'Source instance indexed; parent hierarchy must be resolved before placement. Reachability and save persistence unverified.'
        }
    }
    if ($items.Count -ne $scene.count) { throw "Pickup count changed in $($scene.id): $($items.Count)" }
    $result += $items
}
if (($result.stickerTypeId | Sort-Object) -join ',' -ne '1,4,5,6,7,8,9,10,11,12,13') { throw 'Pickup IDs changed.' }
[ordered]@{ schemaVersion=1; collectibleTarget=11; pickups=$result } | ConvertTo-Json -Depth 8 |
    Set-Content -Encoding utf8 (Join-Path $project 'Migration/Mountain/pickup-source-index.json')
Write-Output "Indexed $($result.Count) pickups; no world coordinates or reachability inferred."
