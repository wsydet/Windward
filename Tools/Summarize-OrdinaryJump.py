"""Summarize recorded Unity MotionTrace only; does not simulate Mountain physics."""
import csv
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / "docs/implementation/evidence"
records = []
for path in sorted((evidence / "restore-feel").glob("s2-ordinary-*.tsv")):
    if any(part in path.stem for part in ("movement", "wall", "route")):
        continue
    with path.open(encoding="utf-8-sig", newline="") as stream:
        rows = list(csv.DictReader(stream, delimiter="\t"))
    for row in rows:
        for key in ("time", "x", "y", "vx", "vy"):
            row[key] = float(row[key])
    start = next((i for i, row in enumerate(rows) if row["vy"] > 0), None)
    if start is None:
        continue
    land = next((i for i in range(start + 1, len(rows)) if rows[i]["state"] == "idle"), None)
    if land is None:
        records.append({"trace": path.name, "complete": False})
        continue
    peak = max(range(start, land + 1), key=lambda i: rows[i]["y"])
    records.append({
        "trace": path.name, "complete": True,
        "height": round(rows[peak]["y"] - rows[start]["y"], 6),
        "rise": round(rows[peak]["time"] - rows[start]["time"], 6),
        "fall": round(rows[land]["time"] - rows[peak]["time"], 6),
        "air": round(rows[land]["time"] - rows[start]["time"], 6),
        "initialVY": rows[start]["vy"],
        "peakTime": rows[peak]["time"], "landTime": rows[land]["time"],
    })
result = {
    "kind": "RECORDED_UNITY_FIXED_STEP_TRACE_NOT_SIMULATION",
    "method": "first positive submitted vy -> first maximum observed y -> first idle; position/velocity phases differ; one fixed step uncertainty",
    "records": records,
}
target = evidence / "s2-ordinary-trace-summary.json"
target.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(json.dumps(records, ensure_ascii=False, indent=2))
