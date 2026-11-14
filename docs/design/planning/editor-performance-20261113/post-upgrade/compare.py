"""Compare original and upgraded captures without treating mixed focus as a controlled pair."""
import json
from pathlib import Path

root = Path(__file__).resolve().parent
before = {r["capture"].replace("ordinary-closed-valid", "ordinary-closed"): r
          for r in json.loads((root.parent / "baseline-summary.json").read_text(encoding="utf-8"))}
after = json.loads((root / "baseline-summary.json").read_text(encoding="utf-8"))
rows = []
for row in after:
    old = before[row["capture"]]
    rows.append({"condition": row["capture"],
        "before_cpu": old["cpu_frames_excluding_long_mcp"],
        "after_cpu": row["cpu_frames_excluding_long_mcp"],
        "before_markers": old["markers"], "after_markers": row["markers"],
        "before_phases": old["phases"], "after_phases": row["phases"],
        "comparison_limit": "Old trial CPU contains mixed/background focus; do not infer an exact FPS multiplier. Same scene and position; historical hardware load was not frozen."})
(root / "comparison.json").write_text(json.dumps(rows, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps([{"condition": r["condition"], "after_cpu": r["after_cpu"],
                   "after_phases": r["after_phases"]} for r in rows], indent=2))
