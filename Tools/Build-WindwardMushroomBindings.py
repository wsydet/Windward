"""Map read-only Mountain instances to Windward's player-only mushroom prototypes."""
import hashlib
import json
import re
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT.parent / "Mountain"
CATALOG = ROOT / "Migration/Mountain/mushroom-secret-wall-catalog.json"


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    catalog = json.loads(CATALOG.read_text(encoding="utf-8-sig"))
    for source in catalog["sources"]:
        assert sha(SOURCE / source["path"]) == source["sha256"].lower(), source["path"]
    items = []
    for old in catalog["items"]:
        if old["kind"] != "directional-mushroom":
            continue
        c = old["configuration"]
        up, direction = bool(c["isUp"]), c["dirX"]
        variant = "Up" if up else "Right" if direction == 1 else "Left"
        prefab = f"Assets/Game/Development/Windward/Mushrooms/WindwardMushroom{variant}.prefab"
        text = (ROOT / prefab).read_text(encoding="utf-8-sig")
        guid = re.search(r"^guid: (\w+)$",
                         (ROOT / (prefab + ".meta")).read_text(), re.M)[1]
        # Verify serialized prototype defaults against every source instance.
        fields = {"_up": int(up), "_direction": direction,
                  "_upSpeed": c["mashSpeedY"], "_sideSpeedX": c["xMashSpeedX"],
                  "_sideSpeedY": c["xMashSpeedY"], "_sourceHoldFrames": c["mashJumpFrame"]}
        for key, value in fields.items():
            assert float(re.search(r"^\s+" + key + r": (.+)$", text, re.M)[1]) == value, (old["id"], key)
        boxes = [b for b in old["components"] if b["unityClassId"] == 61]
        assert len(boxes) == 1
        box = boxes[0]
        assert box["configuration"]["m_Size"] == {"x": 1.4, "y": .5}
        assert box["configuration"]["m_Offset"] == {"x": 0, "y": .25}
        assert box["configuration"]["m_IsTrigger"] == 1
        items.append({
            "sourceId": old["id"], "levelId": old["levelId"], "source": old["source"],
            "prototype": {"path": prefab, "guid": guid, "sha256": sha(ROOT / prefab)},
            "configure": {"sourceId": old["id"], "up": up, "direction": direction,
                          "upSpeed": c["mashSpeedY"], "sideSpeedX": c["xMashSpeedX"],
                          "sideSpeedY": c["xMashSpeedY"], "sourceHoldFrames": c["mashJumpFrame"]},
            "request": {"worldVelocity": [0, c["mashSpeedY"]] if up else
                        [direction * c["xMashSpeedX"], c["xMashSpeedY"]],
                        "duration": (c["mashJumpFrame"] + 1) / 60,
                        "mode": "ConstantRise", "end": "ContinueVelocity",
                        "horizontal": "PreserveControl" if up else "HoldRequestVelocity",
                        "wallQualification": "RefreshFirstVertical"},
            "transformChain": old["transformChain"], "worldMatrixXY": old["worldMatrixXY"],
            "worldPosition": old["worldPosition"], "activeInHierarchy": old["activeInHierarchy"],
            "scriptEnabled": old["scriptEnabled"], "trigger": box,
            "presentation": {"sourceClip": c["mushClip"], "sourceAnimators":
                             [b for b in old["components"] if b["unityClassId"] == 95],
                             "unityController": "Assets/GameResource/Windward/Art/Mechanisms/Mushroom/mashroom_0.controller",
                             "unitySound": "Assets/GameResource/Windward/Art/Mechanisms/Mushroom/Mushroom1.wav",
                             "volume": .5, "events": ["Down@0", "AudioMush@0"]},
        })
    assert len(items) == 19
    protected = json.loads((ROOT / "docs/implementation/evidence/s3-carrier-protected-before.json")
                           .read_text(encoding="utf-8-sig"))
    for entry in protected:
        assert sha(Path(entry["path"])) == entry["sha256"].lower(), entry["path"]
    runtime_cases = {}
    for report in sorted((ROOT / "docs/implementation/evidence").glob("s3-mushroom-*.txt")):
        if not re.fullmatch(r"s3-mushroom-\d{8}-\d{6}\.txt", report.name):
            continue
        text = report.read_text(encoding="utf-8-sig")
        for status, name in re.findall(r"^CASE (PASS|FAIL) (detail-\S+)$", text, re.M):
            runtime_cases[name] = {"status": status, "report": report.name,
                                   "cleanupComplete": "CLEANUP COMPLETE=True" in text}
    output = {
        "schemaVersion": 2, "scope": "player-only presented prototypes; one original local route, not full levels",
        "placementRule": "Restore source parent chain/local transforms. Do not apply world position AND local parent offset; do not rotate world launch velocity with visual root.",
        "runtimeCases": runtime_cases,
        "pending": ["P06 launch-tail legacy rhythm", "carrier branch", "original full routes", "S4 death/reset chain",
                    "human mushroom hearing", "physical controller"] +
                   [name for name, case in runtime_cases.items()
                    if case["status"] != "PASS" or not case["cleanupComplete"]],
        "catalog": {"path": str(CATALOG.relative_to(ROOT)).replace("\\", "/"), "sha256": sha(CATALOG)},
        "counts": dict(Counter(x["levelId"] for x in items)), "items": items,
    }
    destination = ROOT / "Migration/Mountain/s3-mushroom-player-bindings.json"
    destination.write_text(json.dumps(output, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    audit = {"instances": len(items), "levels": output["counts"], "prototypes": 3,
             "sourceHashesUnchanged": len(catalog["sources"]),
             "protectedHashesUnchanged": len(protected),
             "outputSha256": sha(destination),
             "scope": output["scope"], "runtimeCases": runtime_cases, "pending": output["pending"]}
    (ROOT / "docs/implementation/evidence/s3-mushroom-binding-audit.json").write_text(
        json.dumps(audit, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(audit, ensure_ascii=False))


if __name__ == "__main__":
    main()
