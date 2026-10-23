"""Verify v0.20.4 consumption evidence without writing Mountain or template metadata."""
import argparse
import hashlib
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EV = ROOT / "docs/implementation/evidence"
BATCH = ROOT / ".utmp/ember-template-conflict-recovery/consume-0204-t03"
RECOVERY = ROOT / ".utmp/ember-template-conflict-recovery/protect-20261020-145236"


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


parser = argparse.ArgumentParser()
parser.add_argument("--cross-report", required=True)
args = parser.parse_args()
allowed = {
    "Assets/Game/Module/WindwardPlayer/WindwardFlagActor.cs",
    "Assets/Game/Module/WindwardPlayer/Editor/WindwardFlagAcceptance.cs",
    "Assets/Game/Module/WindwardPlayer/Editor/WindwardOrdinaryRegressionAcceptance.cs",
}
before = json.loads((BATCH / "before.json").read_text(encoding="utf-8"))
changes = [r["path"] for r in before if sha(ROOT / r["path"]) != r["sha256"]]
assert set(changes) == allowed, changes
candidate_checks = [
    {"path": r["path"], "sha256": sha(ROOT / r["path"]), "unchanged": True}
    for r in before if "/Config/WindwardPlayer/" in r["path"]
]
rows = [json.loads(s) for s in (RECOVERY / "recovery-plan.jsonl").read_text(encoding="utf-8").splitlines()]
unexpected = []
for row in rows:
    path = ROOT / "Assets" / row["path"]
    current = "missing" if not path.exists() else "directory:" if path.is_dir() else "file:" + sha(path)
    if current != row["expected_output"] and "Assets/" + row["path"] not in allowed:
        unexpected.append(row["path"])
assert not unexpected, unexpected

latest = {}
history = []
fps = []
for path in sorted(EV.glob("s3-t03-consume-*.txt")):
    if path.stem.endswith("-progress"):
        continue
    text = path.read_text(encoding="utf-8-sig")
    cases = re.findall(r"^CASE (PASS|FAIL) (.+)$", text, re.M)
    for status, name in cases:
        latest[name] = {"status": status, "report": path.name}
    fps += [float(v) for v in re.findall(r"actualFPS=([\d.]+)", text)]
    history.append({"file": path.name, "sha256": sha(path),
                    "status": text.splitlines()[0],
                    "passed": sum(s == "PASS" for s, _ in cases),
                    "failed": [n for s, n in cases if s == "FAIL"]})
assert len(latest) == 30 and all(r["status"] == "PASS" for r in latest.values()), latest
cross = EV / args.cross_report
cross_text = cross.read_text(encoding="utf-8-sig")
cross_cases = re.findall(r"^CASE (PASS|FAIL) (.+)$", cross_text, re.M)
assert cross_text.startswith("PASSED") and cross_cases and all(s == "PASS" for s, _ in cross_cases)

source = json.loads((EV / "s3-plan-source-validation.json").read_text(encoding="utf-8"))
assert all(sha(ROOT.parent / "Mountain" / r["path"]) == r["expected"].lower() for r in source["catalogSources"])
assert all(sha(ROOT.parent / "Mountain" / r["path"]) == r["sha256"].lower() for r in source["reviewedOldSources"])
deployment = json.loads((ROOT / "Assets/Editor/EmberDeployedTemplates.json").read_text(encoding="utf-8-sig"))
lock = json.loads((ROOT / "Packages/packages-lock.json").read_text(encoding="utf-8"))
result = {
    "stage": "Independent P02/P03 player consumption validated; no complete S2/S3 signoff",
    "deployment": deployment, "packageLock": lock["dependencies"]["com.ember"],
    "recoveryPathsChecked": len(rows), "unexpectedExistingChanges": unexpected,
    "intentionalExistingChanges": changes, "candidateChecks": candidate_checks,
    "oldSourcesUnchanged": len(source["catalogSources"]),
    "consumerReports": history, "latestConsumerCases": latest,
    "latestConsumerCaseCount": len(latest),
    "crossReport": {"file": cross.name, "sha256": sha(cross), "cases": [n for _, n in cross_cases]},
    "axisCaseObservedFpsRange": [min(fps), max(fps)], "renderTarget": 120, "fixedStep": .02,
    "fpsScope": "per axis case including entry and setup; not a benchmark or stable target claim",
    "notVerified": ["complete carrier/rider S3 integration", "S4 checkpoint recovery/save chain",
                    "complete three-level mechanism routes", "physical controller", "speaker listening",
                    "Windows player build"],
}
(EV / "s3-t03-0204-consumption-summary.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(json.dumps({"consumerCases": len(latest), "crossCases": len(cross_cases),
                  "candidateFilesUnchanged": len(candidate_checks),
                  "unexpectedExistingChanges": len(unexpected),
                  "mountainUnchanged": len(source["catalogSources"])}, ensure_ascii=False))
