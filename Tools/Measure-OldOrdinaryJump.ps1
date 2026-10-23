# Source-rule estimate only. Does not launch or change Mountain, and does not model collisions/sensor latency.
param([string]$Mountain = 'C:\Users\wuyu\My\Mountain')
$prefab = Join-Path $Mountain 'Assets/Prefab/Player.prefab'
$controller = Join-Path $Mountain 'Assets/Script/PlayerControl.cs'
$yaml = Get-Content -Raw -LiteralPath $prefab
function Field([string]$name) {
    $m = [regex]::Match($yaml, '(?m)^  ' + [regex]::Escape($name) + ': ([-0-9.]+)\s*$')
    if (!$m.Success) { throw "Missing $name" }
    [double]::Parse($m.Groups[1].Value, [Globalization.CultureInfo]::InvariantCulture)
}
$dt = 1.0 / 60
$launch = Field 'jumpSpeedY'
$min = Field 'minJumpFrames'; $max = Field 'maxJumpFrames'
$acc = Field 'airAccY'; $slow = Field 'airSlowAccY'; $over = Field 'airOverAccY'
$limit = Field 'airDownMaxSpeedY'; $threshold = Field 'airSlowSpeedY'
$out = 'docs/implementation/evidence/old-jump-rhythm'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$results = foreach ($hold in @(0.04, 0.6)) {
    $y = 0.0; $v = 0.0; $jumping = $true; $frames = 0; $peak = 0.0; $apex = 0.0
    $trace = [Collections.Generic.List[string]]::new()
    $trace.Add("time`ty`tvy`theld`tjumping")
    for ($n = 0; $n -lt 180; $n++) {
        $held = $n * $dt -lt $hold
        # StateCheck: non-wind, non-mushroom isSlowDown = inputJump.
        # GracityControl precedes JumpControl; release/timeout step still integrates retained speed.
        if (!$jumping) {
            if ($v -ge -$threshold -and $v -le $threshold -and $held) { $v -= $slow }
            elseif ($v -gt $limit) { $v -= $acc }
            elseif ($v -lt $limit) { $v += $over }
            if ($v -ge $limit-$over -and $v -le $limit+$acc) { $v = $limit }
        }
        if ($jumping) {
            if ($frames -le $min) { $v = $launch; $frames++ }
            elseif ($frames -le $max) { if ($held) { $frames++ } else { $jumping = $false } }
            else { $jumping = $false }
        }
        $previous = $y; $y += $v*$dt
        if ($y -gt $peak) { $peak = $y; $apex = ($n+1)*$dt }
        $trace.Add("$(($n+1)*$dt)`t$y`t$v`t$held`t$jumping")
        if ($n -gt 0 -and $y -le 0) {
            $land = $n*$dt + $previous / (-$v)
            [pscustomobject]@{ holdSeconds=$hold; height=$peak; riseToFirstPeak=$apex; fall=$land-$apex; airtime=$land }
            break
        }
    }
    $trace | Set-Content -LiteralPath "$out/hold-$hold.tsv" -Encoding utf8
}
[ordered]@{
    kind='SOURCE_RULE_ESTIMATE_NOT_UNITY_MEASUREMENT'
    assumptions='60Hz; input sampled at first step; unblocked normal jump; instant air sensor; no horizontal, coyote retrigger, wind, platform, wall or collision; linear final crossing interpolation; first equal-height peak used'
    controllerSHA256=(Get-FileHash -LiteralPath $controller).Hash
    prefabSHA256=(Get-FileHash -LiteralPath $prefab).Hash
    parameters=@{ launch=$launch; min=$min; max=$max; gravityPerStep=$acc; slowPerStep=$slow; downLimit=$limit; slowThreshold=$threshold }
    results=@($results)
} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$out/summary.json" -Encoding utf8
Get-Content -LiteralPath "$out/summary.json"
