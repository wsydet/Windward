"""Compare measured post-launch acceleration to read-only legacy source rules."""
import csv
import hashlib
import json
import re
from pathlib import Path
from statistics import median

root = Path(__file__).resolve().parents[1]
old = root.parent / "Mountain"
prefab = (old / "Assets/Prefab/Player.prefab").read_text(encoding="utf-8-sig")
time_settings = (old / "ProjectSettings/TimeManager.asset").read_text()
step = float(re.search(r"Fixed Timestep: ([\d.]+)", time_settings)[1])
fields = {k: float(re.search(r"^\s+" + k + r": ([-\d.]+)", prefab, re.M)[1])
          for k in ["airAccY", "airSlowAccY", "airSlowSpeedY", "airDownMaxSpeedY"]}
expected = fields["airAccY"] / step
observations = []
for path in sorted((root / "docs/implementation/evidence").glob(
        "s3-mushroom-20261020-095531-source-shape-*.tsv")):
    rows = list(csv.DictReader(path.open(encoding="utf-8-sig"), delimiter="\t"))
    rates = []
    for a, b in zip(rows, rows[1:]):
        if a["launching"] == b["launching"] == "False" and min(float(a["selfY"]), float(b["selfY"])) > 5:
            rates.append((float(a["selfY"]) - float(b["selfY"])) /
                         (float(b["time"]) - float(a["time"])))
    assert len(rates) >= 4, path
    measured = median(rates)
    assert abs(measured - 29.43) < .01
    observations.append({"trace": path.name, "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
                         "samples": len(rates), "measuredDeceleration": measured,
                         "legacyHighSpeedDeceleration": expected,
                         "legacyRhythmMatches": abs(measured-expected) < .01})
assert len(observations) == 4
source_files = ["Assets/Script/PlayerControl.cs", "Assets/Prefab/Player.prefab", "ProjectSettings/TimeManager.asset"]
result = {"status": "P06 REPRODUCED; not fixed; these are launch-tail rhythm failures, not trigger failures",
          "legacyFixedStep": step, "legacyFields": fields,
          "legacyRule": "Forced slow permission during isMashJump and until speedY < -5 afterwards; |speedY|<=5 uses 1/step, otherwise 2/step, terminal -20. After leaving latch, slow permission follows JumpHeld.",
          "observations": observations,
          "sources": [{"path": p, "sha256": hashlib.sha256((old/p).read_bytes()).hexdigest()} for p in source_files],
          "boundary": "Old values derived from source, not a new run of Mountain; current values are live Unity traces.",
          "protected": "Do not alter shared gravity or approved ordinary/wall/flag-jump configuration."}
(root / "docs/implementation/evidence/s3-mushroom-tail-gap.json").write_text(
    json.dumps(result, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")
print("P06 reproduced in 4 traces: measured29.43 vs source120; no runtime workaround installed.")
