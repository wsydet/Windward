"""Read-only Mountain source audit and pending player dandelion instance mapping."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib
import json
import pathlib
import re

root = pathlib.Path(__file__).resolve().parents[1]
catalog = json.loads((root / "Migration/Mountain/mechanism-source-catalog.json").read_text(encoding="utf-8-sig"))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
for source in catalog["sources"]:
    path = pathlib.Path(source["path"])
    if not path.is_absolute():
        path = root.parent / "Mountain" / path
    assert sha(path) == source["sha256"], str(path)
latest = {}
for report in sorted((root / "docs/implementation/evidence").glob("s3-mushroom-*.txt")):
    if not re.fullmatch(r"s3-mushroom-\d{8}-\d{6}\.txt", report.name):
        continue
    text = report.read_text(encoding="utf-8-sig")
    for status, name in re.findall(r"^CASE (PASS|FAIL) (dandelion-\S+)$", text, re.M):
        latest[name] = dict(status=status, report=report.name, cleanupComplete="CLEANUP COMPLETE=True" in text)
items = []
room_path = root / "Migration/Mountain/s3-dandelion-original-room.json"
room = json.loads(room_path.read_text(encoding="utf-8")) if room_path.exists() else None
placed_ids = {f["id"] for f in room["flowers"]} if room else set()
other_rooms=[]
for path in sorted((root / "Migration/Mountain").glob("s3-dandelion-room-*.json")):
    data=json.loads(path.read_text(encoding="utf-8"))
    key=data["sourceRoom"].split("/")[1]
    assets=[root / ("Assets/Game/Development/Windward/WindwardDandelionRoom"+key+suffix) for suffix in [".unity","Config.asset"]]
    assert all(p.exists() for p in assets)
    for entry in data["maps"]: assert sha(root/entry["path"])==entry["sha256"]
    for relative,expected in data["sourceFiles"].items(): assert sha(root.parent/"Mountain"/relative)==expected
    placed_ids.update(f["id"] for f in data["flowers"])
    other_rooms.append(dict(room=data["sourceRoom"], inputSha256=sha(path), excluded=data["excludedMechanisms"],
        assets={str(p.relative_to(root)):sha(p) for p in assets}, scope=data["scope"]))
for m in catalog["mechanisms"]:
    if m["kind"] != "dandelion":
        continue
    items.append(dict(id=m["id"], worldPosition=m["worldPosition"], worldScale=m["worldScale"],
                      configuration=m["parameters"], colliders=m["colliders"],
                      supportComponentIds=m["supportComponentIds"],
                      derivedLaunchOutputs=m["derivedLaunchOutputs"],
                      status=("placed in independent original-room whitebox; see runtimeCases" if m["id"] in placed_ids
                              else "player component only; not yet placed in original room"),
                      runtimeComponent="Game.WindwardPlayer.WindwardDandelion"))
result = dict(schemaVersion=1, sourceHashesUnchanged=len(catalog["sources"]), instances=items,
              additionalOriginalRooms=other_rooms,
              latestCases=latest, runtimeSha256=sha(root / "Assets/Game/Module/WindwardPlayer/WindwardDandelion.cs"),
              pending=["remaining original rooms and complete routes", "carrier collision semantics P01/P04",
                       "manual visual comparison and remaining full-room presentation", "additional carrier lifecycle combinations",
                       "carrier adaptation P01/P04", "S4 full reset", "physical controller"],
              scope="Independent player candidate. No S3 or full A06 signoff.")
art = json.loads((root / "docs/implementation/evidence/dandelion-art-sources.json").read_text(encoding="utf-8"))
for item in art:
    source = root.parent / "Mountain" / item["source"]
    target = root / item["target"]
    assert sha(source) == sha(target) == item["sha256"], str(target)
    assert sha(pathlib.Path(str(source)+".meta")) == item["metaSha256"]
    assert "guid: " + item["guid"] in pathlib.Path(str(target)+".meta").read_text(encoding="utf-8-sig")
result["originalArt"] = dict(files=len(art), sourceAndTargetBytesEqual=True, targetGuidsPreserved=True,
    presentationSha256=sha(root / "Assets/Game/Module/WindwardPlayer/WindwardDandelionPresentation.cs"))
if room:
    for relative, expected in room["sourceFiles"].items():
        assert sha(root.parent / "Mountain" / relative) == expected
    assert sha(root.parent / "Mountain/ProjectSettings/Physics2DSettings.asset") == room["sourcePhysics"]["sha256"]
    result["originalRoom"] = dict(path=str(room_path.relative_to(root)), sha256=sha(room_path),
                                 placedIds=sorted(placed_ids), sourcePhysics=room["sourcePhysics"])
    result["independentAssets"] = {
        str(p.relative_to(root)): sha(p) for p in [
            root / "Assets/Game/Development/Windward/WindwardDandelionCandidate.prefab",
            root / "Assets/Game/Development/Windward/WindwardDandelionRoom.unity",
            root / "Assets/Game/Development/Windward/WindwardDandelionRoomConfig.asset"] if p.exists()}
(root / "Migration/Mountain/s3-dandelion-player-bindings.json").write_text(
    json.dumps(result, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")
print(json.dumps(dict(sources=result["sourceHashesUnchanged"], instances=len(items), cases=latest), ensure_ascii=False))
