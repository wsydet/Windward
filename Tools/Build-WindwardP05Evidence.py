"""Read-only Mountain callback evidence; NOT a Unity or physics acceptance runner."""
import hashlib
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OLD = ROOT.parent / "Mountain"
OUT = ROOT / "Migration/Mountain"
EV = ROOT / "docs/implementation/evidence"


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read_source(relative):
    data = (OLD / relative).read_bytes()
    try:
        return data.decode("utf-8-sig"), "utf-8-sig"
    except UnicodeDecodeError:
        return data.decode("gbk"), "gbk"


files = {
    "player": "Assets/Script/PlayerControl.cs",
    "machine": "Assets/Script/Machine/MoveMachineControl.cs",
    "cloud": "Assets/Script/Machine/CloudControl.cs",
}
methods = {
    "player": ["OnCollisionEnter2D", "OnCollisionStay2D", "OnCollisionExit2D"],
    "machine": ["FixedUpdate", "StateCheck", "SpeedCheck", "Jump", "Back", "ReBirth"],
    "cloud": ["Start", "FixedUpdate", "SpeedChange", "OnTriggerStay2D", "RebirthPosChange", "EndRebirth"],
}
sources, extracts = [], {}
for key, relative in files.items():
    text, encoding = read_source(relative)
    sources.append({"path": relative, "sha256": sha(OLD / relative), "encoding": encoding})
    for name in methods[key]:
        match = re.search(r"\bvoid\s+" + name + r"\s*\([^)]*\)\s*\{", text)
        if not match:
            raise ValueError((relative, name))
        begin = match.end() - 1
        depth, end = 1, begin + 1
        while depth:
            depth += (text[end] == "{") - (text[end] == "}")
            end += 1
        extracts[f"{key}.{name}"] = {
            "path": relative,
            "startLine": text[:match.start()].count("\n") + 1,
            "endLine": text[:end].count("\n") + 1,
            "text": text[match.start():end],
        }

catalog_path = OUT / "mechanism-source-catalog.json"
catalog = json.loads(catalog_path.read_text(encoding="utf-8-sig"))
for row in catalog["sources"]:
    if sha(OLD / row["path"]) != row["sha256"].lower():
        raise ValueError("stale source catalog: " + row["path"])
instances = []
for m in catalog["mechanisms"]:
    if m["kind"] not in ("wind-machine", "cloud"):
        continue
    config = m["configuration"]
    instances.append({
        "id": m["id"], "kind": m["kind"], "levelId": m["levelId"],
        "worldPosition": m["worldPosition"], "source": m["source"],
        "parentChain": [{"name": x["name"], "context": x["context"]} for x in m["transformChain"]],
        "colliders": [{"source": c["source"], "enabled": c["enabled"], "isTrigger": c["isTrigger"],
                       "usedByEffector": c["configuration"].get("m_UsedByEffector"),
                       "worldAabb": c["worldAabb"]} for c in m["colliders"]],
        "leaveThreshold": config.get("tempLeaveFrame"),
        "leaveGateFirstSourceStateCheckFromZero": config["tempLeaveFrame"] + 2
        if m["kind"] == "wind-machine" else None,
        "cloudTimerSourceSteps": config.get("maxFrame"),
        "runtimeValidated": False,
        "risks": ["enter-stay-asymmetry", "multi-collider-exit-stay", "return-step-command"]
        if m["kind"] == "wind-machine"
        else ["direction-callback-order", "equal-speed-no-reversal", "single-collider-disable", "pulse-latches"],
    })
assert len(instances) == 11
assert sum(x["kind"] == "wind-machine" for x in instances) == 5
assert all(len(x["colliders"]) == 2 for x in instances)

# Explicit source-branch deductions; do not claim a callback sequence happened in Unity.
cases = [
    ("machine-short-enter", "isLeave=true, tempLeaveCheck=false, grounded Enter then Stay",
     "Enter clears isLeave without increment; following Stay no longer enters increment branch"),
    ("machine-short-stay", "same initial state, grounded Stay without qualifying Enter",
     "Stay clears isLeave and increments sitTimes without checking tempLeaveCheck"),
    ("machine-multi-collider", "one collider Exit then other collider qualifying Stay",
     "Exit sets isLeave; Stay may increment even though physical occupancy continues; actual callback ordering unverified"),
    ("machine-return-command", "isLeave=true,sitTimes=2,windDiff=8,isJumping=false",
     "StateCheck sets isBack, Velocity=0, isFree=false and disables all boxes; subsequent SpeedCheck sets X=2 in same source step"),
    ("machine-return-launch", "same return phase with active jump hold",
     "Jump follows SpeedCheck and can overwrite X/Y although isFree=false; not equivalent to guaranteed zero return velocity"),
    ("cloud-opposite-order", "vx=0; callbacks right,left before SpeedChange vs left,right",
     "last qualifying callback leaves Dir=-1 vs +1; next speed step yields -1 vs +1"),
    ("cloud-both-flags", "one wind callback with isRight=true and isLeft=true",
     "two independent if blocks execute in order; final Dir=-1"),
    ("cloud-full-speed-reverse", "vx=+4,speedX=4,reverse callback sets Dir=-1",
     "neither abs(vx)<speedX nor >speedX branch runs; vx stays+4 while displayed X scale faces left"),
    ("cloud-wind-exit", "started cloud loses all wind",
     "no OnTriggerExit handler stops it; rFrame continues until maxFrame"),
    ("cloud-initial-pulse", "serialized initial no rider, onIt=false,offIt=false,isCanDown=false,i=0",
     "first fixed step sets Y=+10, second clears Y; source-level deduction, not an observed initial scene movement"),
    ("cloud-quick-pulse", "board then exit on consecutive steps while previous pulse i=1",
     "exit sets Y=+10 and latches, then i>=1 immediately zeros Y; immediate opposite pulse may be suppressed"),
    ("cloud-timeout", "isStart=true,rFrame=239,vx=4,maxFrame=240",
     "speed step precedes timeout; timeout disables first cached BoxCollider, vx remains4 this step, next non-start step sets0"),
]
result = {
    "schemaVersion": 1, "scope": "static source evidence and callback-order hypotheses only",
    "stage": "S2 pending; no S3 production wiring or signoff",
    "catalogSha256": sha(catalog_path), "sourceFixedStep": 1/60,
    "sourceMethods": extracts, "sources": sources, "instances": instances,
    "derivedCases": [{"id": i, "precondition": p, "sourceDeduction": r,
                      "unityExecuted": False} for i, p, r in cases],
    "runtimeRequired": ["actual multi-collider contact ordering", "old route overlap and wind callbacks",
                        "animation transition cancellation", "all collider enable state during timeout",
                        "new 0.02s step timing and restored initial pulse"],
}
for row in sources:
    assert sha(OLD / row["path"]) == row["sha256"]
(OUT / "s3-contact-rule-catalog.json").write_text(
    json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
audit = {"scope": result["scope"], "sources": sources, "catalogSourcesChecked": len(catalog["sources"]),
         "instances": len(instances), "colliders": sum(len(i["colliders"]) for i in instances),
         "derivedCases": len(cases), "unityExecuted": False,
         "outputSha256": sha(OUT / "s3-contact-rule-catalog.json")}
(EV / "s3-p05-source-audit.json").write_text(json.dumps(audit, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(json.dumps(audit, ensure_ascii=False))
