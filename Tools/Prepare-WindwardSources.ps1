param(
    [string]$SourceRoot = 'C:\Users\wuyu\My\Mountain',
    [string]$ProjectRoot = (Split-Path $PSScriptRoot -Parent)
)
$ErrorActionPreference = 'Stop'
$source = (Resolve-Path -LiteralPath $SourceRoot).Path
$project = (Resolve-Path -LiteralPath $ProjectRoot).Path
if ($source -eq $project) { throw 'Source and destination must differ.' }
$output = Join-Path $project 'Migration/Mountain'
New-Item -ItemType Directory -Force $output | Out-Null

# Read-only source indexing. Source metadata is evidence, never a new Unity import setting.
$guidPaths = @{}
Get-ChildItem (Join-Path $source 'Assets') -Recurse -File -Filter '*.meta' | ForEach-Object {
    $match = [regex]::Match([IO.File]::ReadAllText($_.FullName), '(?m)^guid: ([a-f0-9]{32})')
    if ($match.Success) { $guidPaths[$match.Groups[1].Value] = $_.FullName.Substring($source.Length + 1).Replace('\','/').Replace('.meta','') }
}
$requests = [Collections.Generic.List[object]]::new()
$sheets = @('idle-wind 1.png','run-5.png','jump6.png','flag.png','flag-sky.png','grab-face2wall.png','grab.png','putdown.png','pickup.png','death 1.png','rebirth.png')
foreach ($name in $sheets) { $requests.Add(@{ path = "Assets/Art/temp/$name"; role = 'player-reslice'; status = 'Awaiting visual slicing and action verification' }) }
foreach ($name in @('bg1.5.png','bg2-3.png','bg3-1.png')) { $requests.Add(@{ path = "Assets/Art/$name"; role = 'background'; status = 'Awaiting Unity import' }) }
foreach ($name in @('Jump.wav','Mushroom1.wav','旗ばさばさ.mp3','死亡音效 1.mp3','重生音效_缩混.mp3','18360_1464637141.1mp3.mp3','se_maoudamashii_system48.mp3','wmh_event001-on-the-path-1.ogg','wmh_event006-Contrail-in-a-clear-sky.ogg','wmh_inst032_d_mysterious.ogg')) {
    $requests.Add(@{ path = "Assets/Audio/$name"; role = 'audio'; status = 'Awaiting binding and listening verification' })
}
$definitionPath = Join-Path $source 'Assets/Resources/Inventory/StickerItem.asset'
$definitions = @()
$definitionText = [IO.File]::ReadAllText($definitionPath)
foreach ($block in [regex]::Matches($definitionText, '(?ms)^  - id: (\d+)\r?\n(.*?)(?=^  - id: |\z)')) {
    $id = [int]$block.Groups[1].Value
    $body = $block.Groups[2].Value
    $entry = [ordered]@{ id = $id; deployed = $id -notin @(0,3) }
    foreach ($kind in @('little','big')) {
        $sprite = [regex]::Match($body, "$($kind)Sprite: \{fileID: (\d+), guid: ([a-f0-9]{32})")
        if (!$sprite.Success -or !$guidPaths.ContainsKey($sprite.Groups[2].Value)) { throw "Unresolved sticker $id $kind" }
        $path = $guidPaths[$sprite.Groups[2].Value]
        $entry[$kind + 'Source'] = $path
        $entry[$kind + 'SourceFileId'] = $sprite.Groups[1].Value
        $entry[$kind + 'SourceGuid'] = $sprite.Groups[2].Value
        foreach ($axis in @('X','Y')) { $entry[$kind + $axis] = [int][regex]::Match($body, "$kind$axis`: (\d+)").Groups[1].Value }
        $requests.Add(@{ path = $path; role = 'sticker'; status = 'Awaiting EUI asset binding' })
    }
    $definitions += $entry
}
if (($definitions.id -join ',') -ne '0,1,3,4,5,6,7,8,9,10,11,12,13') { throw 'Sticker definition IDs drifted.' }

$manifest = @()
foreach ($request in ($requests | Sort-Object { $_.path } -Unique)) {
    $inputFile = Join-Path $source $request.path
    $target = Join-Path $output ('Sources/' + $request.path)
    New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null
    $hash = (Get-FileHash -LiteralPath $inputFile -Algorithm SHA256).Hash.ToLowerInvariant()
    if (Test-Path -LiteralPath $target) {
        if ((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLowerInvariant() -ne $hash) { throw "Existing target differs: $target" }
    } else { Copy-Item -LiteralPath $inputFile -Destination $target }
    $meta = [IO.File]::ReadAllText($inputFile + '.meta')
    $evidence = $target + '.source-meta.txt'
    if (!(Test-Path -LiteralPath $evidence)) { [IO.File]::WriteAllText($evidence, $meta) }
    $entry = [ordered]@{ source = $request.path; sha256 = $hash; sourceGuid = [regex]::Match($meta,'(?m)^guid: ([a-f0-9]{32})').Groups[1].Value; role = $request.role; stagedPath = $target.Substring($project.Length+1).Replace('\','/'); unityTarget = $null; validation = $request.status }
    if ($request.role -eq 'player-reslice') {
        $unityPath = 'Assets/GameResource/Player/Windward/Sheets/' + [IO.Path]::GetFileName($request.path)
        $unityFile = Join-Path $project $unityPath
        if ((Test-Path -LiteralPath $unityFile) -and (Test-Path -LiteralPath ($unityFile + '.meta'))) {
            if ((Get-FileHash -LiteralPath $unityFile -Algorithm SHA256).Hash.ToLowerInvariant() -ne $hash) { throw "Imported source bytes differ: $unityPath" }
            $entry.unityTarget = $unityPath
            $entry.targetGuid = [regex]::Match([IO.File]::ReadAllText($unityFile + '.meta'), '(?m)^guid: ([a-f0-9]{32})').Groups[1].Value
            $entry.validation = 'Source bytes verified; candidate slices imported; A18 visual/runtime sign-off pending. See docs/implementation/evidence/s1-sprite-map.tsv for target sub-fileIDs.'
        }
    }
    if ([IO.Path]::GetExtension($inputFile) -eq '.png') {
        $bytes = [IO.File]::ReadAllBytes($inputFile)
        $entry.width = [int]($bytes[16]*16777216 + $bytes[17]*65536 + $bytes[18]*256 + $bytes[19])
        $entry.height = [int]($bytes[20]*16777216 + $bytes[21]*65536 + $bytes[22]*256 + $bytes[23])
    }
    $manifest += $entry
}
$baseline = [ordered]@{
    'Assets/Script/PlayerControl.cs' = '30f30133cfe0e4fba01a4634ec5211b045b66a4512e022b871bc479e47b8fbc1'
    'Assets/Prefab/Player.prefab' = '1682983fe92544d85fb16ecd74179604921f98ad262c0355cc1bbb2118938172'
    'ProjectSettings/EditorBuildSettings.asset' = '5a79acf43a30dbd52fe3646d1d0ac689289210247b862a2c1e7e79c358767f33'
    'Assets/Level/Level-Prologue.unity' = '82800e40eb14d3e1728d3abcdc1f7c9ccda10364af6b43c632b6a4657d14e45a'
    'Assets/Level/Level-Forest/Level-Forest.unity' = '4f3d981d5f681ff778f5a82094bc5a80d8a78fe45e6dcdd7ece466444daa80e9'
    'Assets/Level/Level-Top.unity' = '11e553f63e981d1a397e1d31628cad3ec8b6ae7ae11a2f518a7b00615a507445'
}
$checks = foreach ($path in $baseline.Keys) {
    $actual = (Get-FileHash -LiteralPath (Join-Path $source $path) -Algorithm SHA256).Hash.ToLowerInvariant()
    [ordered]@{ source=$path; expected=$baseline[$path]; actual=$actual; matches=($actual -eq $baseline[$path]) }
}
[ordered]@{ schemaVersion=1; sourceRoot=$source; assets=$manifest; excludedAudioGuid='fbc9534f630b414458503889e9c636b5'; audioDecision='Q08: additional wind audio remains silent; retain flag-wave sound'; baseline=$checks } | ConvertTo-Json -Depth 8 | Set-Content -Encoding utf8 (Join-Path $output 'source-manifest.json')
[ordered]@{ schemaVersion=1; initialBag=@(); initialFlag=@(); collectibleTarget=11; definitions=$definitions } | ConvertTo-Json -Depth 8 | Set-Content -Encoding utf8 (Join-Path $output 'sticker-definitions.json')
[pscustomobject]@{ assetCount=$manifest.Count; playerSheets=$sheets.Count; stickerDefinitions=$definitions.Count; baselineMatches=@($checks | Where-Object { $_.matches }).Count; output=$output }
