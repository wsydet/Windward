"""Audit isolated T03 diagnostics. Reads Mountain only; outputs under Windward."""
import csv
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EVIDENCE = ROOT / "docs/implementation/evidence"
RUN1 = "s3-t03-probe-20261020-050003"
RUN2 = "s3-t03-probe-20261020-050219"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


before = json.loads((EVIDENCE / "s3-contract-protected-before.json").read_text(encoding="utf-8-sig"))
protection = [
    {"path": item["path"], "before": item["sha256"].lower(),
     "after": digest(Path(item["path"]))}
    for item in before
]
for item in protection:
    item["unchanged"] = item["before"] == item["after"]
assert all(item["unchanged"] for item in protection)
(EVIDENCE / "s3-contract-protected-after.json").write_text(
    json.dumps(protection, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

old_audit = json.loads((EVIDENCE / "s3-plan-source-validation.json").read_text(encoding="utf-8"))
source_checks = []
for item in old_audit["catalogSources"]:
    actual = digest(ROOT.parent / "Mountain" / item["path"])
    source_checks.append({"path": item["path"], "sha256": actual,
                          "matchesCatalog": actual == item["expected"].lower()})
for item in old_audit["reviewedOldSources"]:
    actual = digest(ROOT.parent / "Mountain" / item["path"])
    assert actual == item["sha256"].lower()
assert all(item["matchesCatalog"] for item in source_checks)

reports = {}
for run in (RUN1, RUN2):
    path = EVIDENCE / (run + ".txt")
    text = path.read_text(encoding="utf-8-sig")
    reports[run] = {
        "sha256": digest(path), "status": text.splitlines()[0],
        "executed": [line.removeprefix("PROBE EXECUTED ") for line in text.splitlines()
                     if line.startswith("PROBE EXECUTED ")],
        "errors": [line for line in text.splitlines() if line.startswith("PROBE ERROR ")],
        "reproduced": [line for line in text.splitlines() if line.startswith("REPRODUCED ")],
    }
assert reports[RUN1]["errors"] == ["PROBE ERROR P02--1-baseline"]
assert not reports[RUN2]["errors"]
assert reports[RUN2]["status"].startswith("DIAGNOSTIC COMPLETE")
latest = {name: run for run in (RUN1, RUN2) for name in reports[run]["executed"]}
assert len(latest) == 8
deployment = json.loads((ROOT / "Assets/Editor/EmberDeployedTemplates.json").read_text(encoding="utf-8-sig"))
template = next(r for r in deployment["records"] if r["templateId"] == deployment["activeTemplateId"])
package = json.loads((ROOT / "Library/PackageCache/com.ember@53bd7552e43f/package.json").read_text(encoding="utf-8"))
assert template["version"] == "0.8.0" and package["version"] == "0.20.3"
cases = []
for name, run in sorted(latest.items()):
    path = EVIDENCE / (run + "-" + name + ".tsv")
    rows = list(csv.DictReader(path.read_text(encoding="utf-8-sig").splitlines(), delimiter="\t"))
    record = {"case": name, "report": run + ".txt", "trace": path.name,
              "sha256": digest(path), "samples": len(rows)}
    if name.startswith("P03"):
        assert all(r["ground"] == "False" for r in rows)
        assert all(r["verticalAvailable"] == "False" for r in rows)
        times = sorted(set(float(r["t"]) for r in rows))
        record.update({
            "interveningGround": False,
            "qualificationStayedConsumed": True,
            "minPlayerY": min(float(r["y"]) for r in rows),
            "maxPhysicsSampleGap": max(b-a for a, b in zip(times, times[1:])),
        })
        assert record["maxPhysicsSampleGap"] < .0201
    cases.append(record)

summary = {
    "date": "2026-10-20",
    "scope": "Isolated player T03 contract diagnostic; NOT S3 integration or acceptance",
    "versions": {"unity": "6000.5.4f1", "ember": "0.20.3", "platformer2d": "0.8.0",
                 "templateContentHash": template["contentHash"],
                 "deploymentRecordFrameworkVersion": template["frameworkVersion"]},
    "input": "synthetic Keyboard through real InputSystem; not physical-device acceptance",
    "fixedStep": .02, "renderTarget": 120, "stable120Claimed": False,
    "scheme": "WindwardWaveTrajectoryCandidate",
    "reports": reports, "latestCases": cases,
    "confirmedGaps": ["P02 vertical sustain cannot preserve horizontal control",
                      "P03 accepted launch cannot opt into first vertical wall-jump refresh"],
    "protectedFileCount": len(protection), "allProtectedUnchanged": True,
    "mountainCatalogSourceCount": len(source_checks), "mountainSourceChecks": source_checks,
    "reviewedOldSources": old_audit["reviewedOldSources"],
    "unverified": ["Carrier-side runtime axis behavior", "actual S3 mechanisms and original route",
                   "physical controller", "speaker listening", "Windows build"],
    "stage": "S2 exit pending; S3 integration not started",
}
(EVIDENCE / "s3-t03-contract-summary.json").write_text(
    json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(json.dumps({"latestDiagnosticCases": len(cases), "protectedUnchanged": len(protection),
                  "mountainSourcesUnchanged": len(source_checks),
                  "P03": [c for c in cases if c["case"].startswith("P03")]}, ensure_ascii=False))
