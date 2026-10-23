"""Prepare S3 design evidence only. Mountain is read-only; no Unity runtime assets."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT.parent / "Mountain"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


catalog_path = ROOT / "Migration/Mountain/mechanism-source-catalog.json"
catalog = json.loads(catalog_path.read_text(encoding="utf-8-sig"))
source_checks = [
    {"path": entry["path"], "expected": entry["sha256"],
     "actual": digest(SOURCE / entry["path"])}
    for entry in catalog["sources"]
]
for entry in source_checks:
    entry["matches"] = entry["expected"].lower() == entry["actual"]

source_names = [
    "Assets/Script/PlayerControl.cs", "Assets/Script/WindArea.cs",
    *["Assets/Script/Machine/" + name + ".cs" for name in (
        "MoveMachineControl", "CloudControl", "DandelionControl",
        "DandelionCollsion", "MashroomControl", "BrokenStone", "BrokenAnim")]
]
contracts = [
    "Assets/Game/Module/Entity/EntityTranslationSupport2D.cs",
    "Assets/Game/Module/Entity/TranslationSupportLaunchTarget2D.cs",
    "Assets/Game/Module/Entity/TranslationSupportReset2D.cs",
    "Assets/Game/Module/Entity/LaunchRequest2D.cs",
    "Assets/Game/Module/Entity/LaunchZone2D.cs",
    "Assets/Game/Module/Entity/CollapsingPlatform2D.cs",
    "Assets/Game/Module/Player/PlayerSupportMotion.cs",
    "Assets/Game/Module/Player/PlayerLaunchTarget2D.cs",
    "Assets/Game/Module/Player/PlayerWallMotion.cs",
    "Assets/Game/Module/Player/PlayerExternalMotion.cs",
    "Assets/Game/Module/WindwardWind/WindwardWindContacts.cs",
    "Assets/Game/Module/WindwardWind/WindwardWindField.cs",
]
audit = {
    "scope": "read-only source/configuration validation; no S3 runtime acceptance",
    "catalogSha256": digest(catalog_path),
    "catalogSources": source_checks,
    "reviewedOldSources": [{"path": p, "sha256": digest(SOURCE / p)} for p in source_names],
    "reviewedCurrentContracts": [{"path": p, "sha256": digest(ROOT / p)} for p in contracts],
}
evidence = ROOT / "docs/implementation/evidence/s3-plan-source-validation.json"
evidence.write_text(json.dumps(audit, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
if not all(e["matches"] for e in source_checks):
    raise SystemExit("Source catalog is stale; refresh affected extraction before planning.")

parameters = {
    "wind-machine": ("normalAccX", "normalAccY", "windAccY", "windSpeedY",
                     "normalSpeedY", "weakDiffSpeedX", "strongDiffSpeedX", "tempLeaveFrame"),
    "cloud": ("speedX", "acc", "tempSpeedY", "maxFrame", "isCanDown"),
}
instances = []
for item in catalog["mechanisms"]:
    if item["kind"] not in parameters:
        continue
    instances.append({
        "id": item["id"], "levelId": item["levelId"], "kind": item["kind"],
        "name": item["name"], "source": item["source"],
        "worldPosition": item["worldPosition"], "worldScale": item["worldScale"],
        "transformChain": item["transformChain"],
        "parameters": {k: item["configuration"][k] for k in parameters[item["kind"]]},
        "runtimeImplemented": False, "runtimeValidated": False,
    })
assert len(instances) == 11 and len({i["id"] for i in instances}) == 11
machines = [i for i in instances if i["kind"] == "wind-machine"]
assert len(machines) == 5
assert sorted(i["parameters"]["tempLeaveFrame"] for i in machines) == [10, 10, 10, 10, 20]
plan = {
    "schemaVersion": 1, "stage": "S3 planning only; S2 gate remains open",
    "sourceCatalog": "mechanism-source-catalog.json",
    "sourceFixedStep": 1 / 60, "currentFixedStep": .02,
    "movingInstances": instances,
    "machineWindMatrix": [[0, -4, 4, 0], [-8, -8, -4, -8],
                          [8, 4, 8, 8], [0, -4, 4, 0]],
    "matrixAxes": "row strong bitmask, column weak bitmask; left=1,right=2",
    "timingCaveat": "Inclusive source counters and 20ms physics quantization require live validation; nominal durations are not acceptance.",
    "integrationRisks": [
        "Carrier rider wind cancellation and no default departure inheritance",
        "Kinematic carrier self collision/ceiling stops need contract probe",
        "Vertical-only launch must retain horizontal control rather than freeze initial X",
        "Accepted launcher must refresh first vertical wall-jump qualification",
        "Cloud conflicting directions follow callback order in old source; no new priority invented",
        "Machine Enter/Stay boarding count differences need route validation",
    ],
}
out = ROOT / "Migration/Mountain/s3-moving-platform-plan.json"
out.write_text(json.dumps(plan, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
# Detect an edit during the read pass; never write Mountain.
assert all(digest(SOURCE / e["path"]) == e["actual"] for e in source_checks)
assert all(digest(SOURCE / e["path"]) == e["sha256"] for e in audit["reviewedOldSources"])
print(json.dumps({"checkedSources": len(source_checks), "movingInstances": len(instances),
                  "machineOverrides": [i["id"] for i in machines if i["parameters"]["tempLeaveFrame"] == 20],
                  "output": str(out), "runtimeValidated": False}, ensure_ascii=False))
