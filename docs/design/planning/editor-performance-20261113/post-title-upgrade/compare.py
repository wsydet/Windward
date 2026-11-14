"""Compare 0.25.5 with the four foreground captures made under 0.25.4."""
import json
from pathlib import Path

root = Path(__file__).resolve().parent
old = {r["capture"]: r for r in json.loads((root.parent / "post-upgrade/baseline-summary.json").read_text())}
title_before = {r["condition"]: r for r in json.loads((root.parent / "post-upgrade/title-refresh-hotspot.json").read_text())}
new = json.loads((root / "baseline-summary.json").read_text())
rows = []
for r in new:
    raw = json.loads((root / (r["capture"] + ".json")).read_text())
    prior = old[r["capture"]]
    rows.append({"condition": r["capture"], "before_cpu": prior["cpu_frames"],
        "after_cpu": r["cpu_frames"], "before_phases": prior["phases"], "after_phases": r["phases"],
        "before_title_long_samples": title_before[r["capture"]]["long_samples"],
        "after_title_callback": r["markers"]["EditorMainWindowTitle.RefreshTitlePeriodically"],
        "background_queries_during_recording": raw["titleQueriesAfterRecording"] - raw["titleQueriesBeforeRecording"],
        "title": raw["title"], "title_query_error": raw["titleQueryError"],
        "long_mcp_frames": r["long_mcp_frames"]})
(root / "comparison.json").write_text(json.dumps(rows, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps(rows, ensure_ascii=False, indent=2))
