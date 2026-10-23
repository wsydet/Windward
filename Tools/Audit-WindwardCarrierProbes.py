"""Audit isolated carrier diagnostics and unchanged source/approved assets."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EVIDENCE = ROOT / "docs/implementation/evidence"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


protected = json.loads((EVIDENCE / "s3-carrier-protected-before.json").read_text(encoding="utf-8-sig"))
changed = [row["path"] for row in protected if digest(Path(row["path"])).lower() != row["sha256"].lower()]
catalog = json.loads((ROOT / "Migration/Mountain/mechanism-source-catalog.json").read_text(encoding="utf-8-sig"))
source_changed = [
    row["path"] for row in catalog["sources"]
    if digest(ROOT.parent / "Mountain" / row["path"]) != row["sha256"].lower()
]
latest = {}
reports = []
for path in sorted(EVIDENCE.glob("s3-carrier-probe-*.txt")):
    text = path.read_text(encoding="utf-8-sig")
    reports.append({"path": path.name, "sha256": digest(path),
                    "partialProgress": path.stem.endswith("-progress"),
                    "gaps": [line for line in text.splitlines() if line.startswith("REPRODUCED GAP")]})
    for line in text.splitlines():
        if line.startswith("CASE PASS ") or line.startswith("CASE FAIL "):
            _, status, name = line.split(" ", 2)
            latest[name] = {"status": status, "report": path.name}

final_path = EVIDENCE / "s3-carrier-final-editor-20261020.json"
cleanup_verified = False
if final_path.exists():
    final = json.loads(final_path.read_text(encoding="utf-8-sig"))
    state = final["editor"]["data"]["result"]
    final_report = EVIDENCE / (state["report"] + ".txt")
    cleanup_verified = (
        not state["playing"] and not state["compiling"] and not state["dirty"]
        and not state["reportPending"] and final["console"]["data"] == []
        and final_report.exists()
        and "CLEANUP COMPLETE=True" in final_report.read_text(encoding="utf-8-sig")
    )
result = {
    "scope": "diagnostics only; GAP reproduction is not product acceptance",
    "protectedExistingFiles": len(protected), "changedProtected": changed,
    "mountainCatalogSources": len(catalog["sources"]), "changedMountainSources": source_changed,
    "reports": reports, "latestCases": latest,
    "expectedUniqueCases": 15,
    "runFooterPresent": any(not row["partialProgress"] for row in reports),
    "finalEditorCleanupVerified": cleanup_verified,
    "complete": len(latest) == 15 and all(row["status"] == "PASS" for row in latest.values()),
}
(EVIDENCE / "s3-carrier-probe-summary.json").write_text(
    json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(json.dumps({k: v for k, v in result.items() if k not in ("reports", "latestCases")}, ensure_ascii=False))
if changed or source_changed or not result["complete"]:
    raise SystemExit(1)
