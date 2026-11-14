"""Summarize bounded Editor CPU captures; never add inclusive nested timings."""
import json
import sys
from pathlib import Path

ROOT = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else Path(__file__).resolve().parent


def stats(values):
    values = sorted(values)
    if not values:
        return {"count": 0}
    def percentile(p):
        return values[round((len(values) - 1) * p)]
    return {"count": len(values), "p50_ms": percentile(.5),
            "p95_ms": percentile(.95), "p99_ms": percentile(.99),
            "max_ms": values[-1], "over_33ms": sum(v > 33 for v in values),
            "over_50ms": sum(v > 50 for v in values)}


results = []
capture_names = ("ordinary-closed-valid" if ROOT == Path(__file__).resolve().parent else "ordinary-closed", "ordinary-open", "trial-closed", "trial-open")
for name in capture_names:
    path = ROOT / (name + ".json")
    if not path.exists():
        continue
    data = json.loads(path.read_text(encoding="utf-8-sig"))
    frames = data["frames"]
    row = {"capture": name, "trial": data["trial"], "room": data["room"],
           "level": data["level"], "position": data["position"],
           "storage": data["storage"], "elapsed_seconds": data["ended"] - data["started"],
           "cpu_frames": stats([f["ms"] for f in frames]), "phases": [], "markers": {}}
    for phase in (0, 1):
        observations = [o for o in data["observations"] if o["phase"] == phase]
        duration = observations[-1]["at"] - observations[0]["at"] if len(observations) > 1 else 0
        row["phases"].append({"phase": "unrecorded" if phase == 0 else "recorded",
            # The first delta begins before this phase, often including MCP code compilation.
            "sampled_game_deltas": stats([o["dt"] for o in observations[1:]]),
            "duration_seconds": duration,
            "game_frame_counter_rate": (observations[-1]["frame"] - observations[0]["frame"]) / duration if duration else None,
            "application_focused_samples": sum(o["focused"] for o in observations),
            "editor_active_samples": sum(o.get("editorActive", False) for o in observations) if any("editorActive" in o for o in observations) else None,
            "game_window_focused_samples": sum(o["window"] == "UnityEditor.GameView" for o in observations)})
    for marker in ("EditorLoop", "PlayerLoop", "EmberLevelTrialSession.Tick", "EmberConditionalMenu.Update", "EmberSetupWindow", "Physics2D", "GC.Collect", "EditorMainWindowTitle.RefreshTitlePeriodically", "BuildMainWindowTitle"):
        # Retain the largest inclusive occurrence per frame, with absent frames excluded.
        per_frame = [max([s["ms"] for s in f["samples"] if (s["name"] == marker if marker in ("EditorLoop", "PlayerLoop") else marker in s["name"])], default=None) for f in frames]
        row["markers"][marker] = stats([v for v in per_frame if v is not None])
    row["gpu"] = stats([f["gpu"] for f in frames if f["gpu"] > 0])
    # Keep original statistics and explicitly identify long MCP commands as observer overhead.
    intrusive = {f["frame"]: max([s["ms"] for s in f["samples"]
        if "TransportCommandDispatcher.ProcessQueue" in s["name"]], default=0)
        for f in frames}
    row["long_mcp_frames"] = [{"frame": f, "dispatcher_ms": ms}
        for f, ms in intrusive.items() if ms > 10]
    row["cpu_frames_excluding_long_mcp"] = stats([f["ms"] for f in frames if intrusive[f["frame"]] <= 10])
    results.append(row)
(ROOT / "baseline-summary.json").write_text(json.dumps(results, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps([{k: r[k] for k in ("capture", "elapsed_seconds", "cpu_frames", "markers", "phases", "gpu")} for r in results], ensure_ascii=False, indent=2))
