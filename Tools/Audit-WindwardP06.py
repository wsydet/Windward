"""Read-only source checks and P06 candidate evidence. Never mutates Mountain or template assets."""
import hashlib
import csv
import json
import pathlib
import re

ROOT = pathlib.Path(__file__).resolve().parents[1]
EVIDENCE = ROOT / "docs/implementation/evidence"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def main():
    backup = ROOT / ".utmp/p06-consume-0205-before"
    before = read(backup / "inventory.json")
    intended = {
        "Assets/Game/Module/WindwardPlayer/WindwardMushroom.cs",
        "Assets/Game/Module/WindwardPlayer/WindwardMechanismLaunch.cs",
        "Assets/Game/Module/WindwardPlayer/Editor/WindwardS3MushroomAcceptance.cs",
        # Optional airborne diagnostic entry; default grounded entry is unchanged.
        "Assets/Game/Module/WindwardPlayer/Editor/WindwardFlagAcceptance.cs",
    }
    changed = []
    for entry in before:
        rel = entry["path"].replace("\\", "/")
        p = ROOT / rel
        if not p.exists() or digest(p) != entry["sha256"]:
            changed.append(rel)
            assert rel in intended, f"Unexpected protected change: {rel}"
    media = read(EVIDENCE / "s3-mushroom-presentation-sources.json")
    for entry in media:
        assert digest(ROOT / entry["target"]) == entry["sha256"]
        assert digest(ROOT.parent / "Mountain" / entry["source"]) == entry["sha256"]
    catalog = read(ROOT / "Migration/Mountain/mushroom-secret-wall-catalog.json")
    sources = catalog["sources"]
    # Source inventory structure is maintained by the original migration builder.
    for entry in sources:
        p = pathlib.Path(entry["path"])
        if not p.is_absolute():
            p = ROOT.parent / "Mountain" / p
        assert digest(p) == entry["sha256"]
    latest = {}
    for report in sorted(EVIDENCE.glob("s3-mushroom-*.txt")):
        if not re.fullmatch(r"s3-mushroom-\d{8}-\d{6}\.txt", report.name):
            continue
        text = report.read_text(encoding="utf-8-sig")
        for status, name in re.findall(r"^CASE (PASS|FAIL) (tail-\S+)$", text, re.M):
            latest[name] = {"status": status, "report": report.name,
                            "cleanupComplete": "CLEANUP COMPLETE=True" in text}
    bindings = read(ROOT / "Migration/Mountain/s3-mushroom-player-bindings.json")
    for item in bindings["items"]:
        prototype = item["prototype"]
        prototype["path"] = prototype["path"].replace("/Mushrooms/", "/MushroomTailCandidate/")
        p = ROOT / prototype["path"]
        prototype["sha256"] = digest(p)
        prototype["guid"] = re.search(r"^guid: (\w+)", p.with_suffix(p.suffix + ".meta").read_text(),
                                      re.M)[1]
        item["request"]["tail"] = dict(enabled=True, riseAcceleration=120, fallAcceleration=120,
                                      fallLimit=20, slowBand=True, slowSpeed=5, slowAcceleration=60,
                                      latchSlowUntilDescending=True)
    bindings.update(schemaVersion=3, scope="P06 independent player mushroom candidate; not promoted to default or full S3",
                    runtimeCases=latest,
                    pending=["P01 carrier collision", "P04 rider expiry order", "full three-level routes",
                             "dandelion player partition/wind gate and carrier adaptation",
                             "T07 collapse countdown/early departure/occupied recovery and visual-only hidden walls",
                             "S4 checkpoint/death reset", "human mushroom hearing", "physical controller",
                             "P06 carrier support/departure combinations"] +
                            [key for key, case in latest.items()
                             if case["status"] != "PASS" or not case["cleanupComplete"]])
    dest = ROOT / "Migration/Mountain/s3-mushroom-tail-candidate-bindings.json"
    dest.write_text(json.dumps(bindings, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    traces = {}
    for p in sorted(EVIDENCE.glob("s3-mushroom-*-p06-*.tsv")):
        match = re.fullmatch(r"s3-mushroom-\d{8}-\d{6}-(p06-(?:True|False)-.*)\.tsv", p.name)
        if not match:
            continue
        with p.open(encoding="utf-8-sig") as f:
            rows = list(csv.DictReader(f, delimiter="\t"))
        tail = [row for row in rows if row["tail"] == "True"]
        if not tail:
            continue
        traces[match[1]] = dict(path=p.name, sha256=digest(p), samples=len(rows),
            handoff=[{key: row[key] for key in ("time", "selfY", "gravity")} for row in tail[:3]],
            minimumSelfY=min(float(row["selfY"]) for row in rows),
            finalTail=rows[-1]["tail"], finalSelfY=rows[-1]["selfY"])
    combinations = {}
    for p in sorted(EVIDENCE.glob("s3-mushroom-*-p06-combo-*.tsv")):
        with p.open(encoding="utf-8-sig") as f:
            rows = list(csv.DictReader(f, delimiter="\t"))
        if not rows:
            continue
        key = p.name[p.name.index("p06-combo-"):-4]
        combinations[key] = dict(path=p.name, sha256=digest(p), samples=len(rows),
            windValues=sorted({float(row["wind"]) for row in rows}),
            maxCompositionResidual=max(abs(float(row["worldVX"])-float(row["selfX"])-float(row["wind"])) for row in rows))
    result = dict(protectedFiles=len(before), unchanged=len(before)-len(changed), intentionalChanges=changed,
                  mountainSourceHashesUnchanged=len(sources), mediaPairsUnchanged=len(media),
                  candidateInstances=len(bindings["items"]), latestCases=latest,
                  trajectories=traces,
                  windCombinations=combinations,
                  candidateBindingSha256=digest(dest), note="Unique case results, not accumulated assertions. No full S3 signoff.")
    (EVIDENCE / "p06-consumption-audit.json").write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
