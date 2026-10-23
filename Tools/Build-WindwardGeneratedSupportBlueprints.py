"""Static collider blueprints for RuleTile-spawned supports in carrier room inputs.
Requires PyYAML. Does not import old prefabs, run Unity or alter product configuration.
"""
import hashlib
import json
import re
from collections import Counter
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[1]
OLD = ROOT.parent / "Mountain"
BASE = ROOT / "Migration/Mountain"
EV = ROOT / "docs/implementation/evidence"
inputs, sources = {}, {}


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


def load(relative):
    p = ROOT / relative
    inputs[relative] = sha(p)
    return json.loads(p.read_text(encoding="utf-8-sig"))


def source(relative):
    p = OLD / relative
    sources[relative] = sha(p)
    data = p.read_bytes()
    try:
        return data.decode("utf-8-sig")
    except UnicodeDecodeError:
        return data.decode("gbk")


def unity(relative):
    text = source(relative)
    heads = list(re.finditer(r"^--- !u!(\d+) &(-?\d+)\r?$", text, re.M))
    return [{"classID": int(h[1]), "fileID": str(h[2]),
             "line": text[:h.start()].count("\n") + 1,
             "configuration": next(iter(yaml.safe_load(
                 text[h.end():heads[i + 1].start() if i + 1 < len(heads) else len(text)]
             ).values()))} for i, h in enumerate(heads)]


def write(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2,
                               allow_nan=False) + "\n", encoding="utf-8")


index = load("Migration/Mountain/s3-carrier-room-index.json")
visual = load("Migration/Mountain/visual-source-catalog.json")
baseline = load("Migration/Mountain/checkpoint-support-audit.json")
protected = load("docs/implementation/evidence/s3-carrier-protected-before.json")
for x in protected:
    assert sha(Path(x["path"])) == x["sha256"].lower()
for x in baseline["sources"]:
    assert sha(OLD / x["path"]) == x["sha256"]
tiles = {t["source"]: t for t in visual["tileAssets"]}
prefab_path = baseline["platformPrefab"]["path"]
prefab = unity(prefab_path)
source(prefab_path + ".meta")
by_class = {x["classID"]: x["configuration"] for x in prefab}
assert set(by_class) == {1, 4, 61, 212, 251}
go, transform, box, renderer, effector = [by_class[i] for i in (1, 4, 61, 212, 251)]
assert box == baseline["platformPrefab"]["box"]
assert effector == baseline["platformPrefab"]["effector"]
assert not transform["m_Children"] and transform["m_Father"]["fileID"] == 0
assert go["m_IsActive"] and go["m_Layer"] == 0 and go["m_TagString"] == "Platform"
assert box["m_Enabled"] and not box["m_IsTrigger"] and box["m_UsedByEffector"]
assert effector["m_Enabled"] and effector["m_UseOneWay"]
assert not renderer["m_Enabled"]

rule_path = "Library/PackageCache/com.unity.2d.tilemap.extras@2.2.5/Runtime/Tiles/RuleTile/RuleTile.cs"
rule = source(rule_path)
assert "instantiatedGameObject.transform.localPosition = gameObjectTranslation + tmpMap.CellToLocalInterpolated(position + tmpMap.tileAnchor);" in rule
assert "instantiatedGameObject.transform.localRotation = gameObjectRotation;" in rule
assert "instantiatedGameObject.transform.localScale = gameObjectScale;" in rule
source(rule_path + ".meta")
identity = {f"e{i}{j}": int(i == j) for i in range(4) for j in range(4)}
maps, spawns, carriers = {}, {}, {}
for item in index["packets"]:
    assert sha(ROOT / item["path"]) == item["sha256"]
    packet = load(item["path"])
    for m in packet["fullMapReferences"]:
        meta = m["reference"]
        if meta["id"] in maps:
            continue
        assert sha(ROOT / meta["path"]) == meta["sha256"]
        maps[meta["id"]] = load(meta["path"])
    for c in packet["carriers"]:
        carriers[c["object"]["id"]] = c["object"]
    for s in packet["serializedTileSpawnCells"]:
        key = s["mapId"] + "/spawn-" + ",".join(map(str, s["cell"]))
        if key not in spawns:
            spawns[key] = {"source": s, "includedByRooms": [],
                           "inOwnCarrierRoom": s["inSourceRoom"]}
        else:
            prior = dict(spawns[key]["source"])
            current = dict(s)
            prior.pop("inSourceRoom")
            current.pop("inSourceRoom")
            assert prior == current, key
            spawns[key]["inOwnCarrierRoom"] |= s["inSourceRoom"]
        spawns[key]["includedByRooms"].append(packet["roomId"])

resolved = []
for key, entry in sorted(spawns.items()):
    s = entry["source"]
    assert s["serializedPrefabReference"]["guid"] == "68f00d58e3ade574786049a638e4ce6f"
    data = maps[s["mapId"]]
    config = data["effectiveConfiguration"]
    tile = tiles[s["tileSource"]]
    tile_blocks = unity(s["tileSource"])
    source(s["tileSource"] + ".meta")
    actual_tile = next(x["configuration"] for x in tile_blocks if x["classID"] == 114)
    assert actual_tile == tile["configuration"], s["tileSource"]
    assert actual_tile["m_DefaultGameObject"] == s["serializedPrefabReference"]
    assert all(r["m_GameObject"] == s["serializedPrefabReference"] and r["m_RuleTransform"] == 0
               for r in actual_tile["m_TilingRules"])
    assert config["m_TileOrientationMatrix"] == identity and s["tileMatrix"] == identity
    assert all(abs(data["worldMatrix"][i][j] - int(i == j)) < 1e-7
               for i in range(3) for j in range(3)), "needs transformed geometry: " + key
    assert data["rigidbody"] is None, "unexpected map-local body: " + key
    origin = s["worldAnchor"]
    offset, size = box["m_Offset"], box["m_Size"]
    bounds = {side: {a: origin[a] + offset[a] + sign * size[a] / 2 for a in "xy"}
              for side, sign in (("min", -1), ("max", 1))}
    resolved.append({
        "id": key, "mapId": s["mapId"], "cell": s["cell"],
        "sourceRoomId": s["sourceRoomId"], "includedByRooms": sorted(entry["includedByRooms"]),
        "inOwnCarrierRoom": entry["inOwnCarrierRoom"],
        "tileSource": s["tileSource"], "worldOrigin": origin,
        "predictedColliderAabb": bounds, "predictedTopY": bounds["max"]["y"],
        "activeInHierarchy": data["activeInHierarchy"] and bool(go["m_IsActive"]),
        "tilemapEnabled": data["tilemapEnabled"], "colliderEnabled": bool(box["m_Enabled"]),
        "sourceTag": go["m_TagString"], "sourceLayer": go["m_Layer"],
        "sourceMapRole": data["roleFromEnabledComponents"],
        "rendererEnabled": bool(renderer["m_Enabled"]),
        "prefabAndMapLocalRigidbodyAbsent": True,
        "geometryBasis": "Fixed RuleTile transform + identity world linear transform + resolved cell anchor",
        "runtimeVerified": False,
    })

# Group only co-linear touching support tops within the same level, not across levels.
# Keep individual colliders; a row is an evidence view, never a merged replacement.
groups = {}
for s in resolved:
    key = (s["mapId"].split("/")[0], round(s["predictedTopY"], 7))
    groups.setdefault(key, []).append(s)
rows = []
for (level, top), group in sorted(groups.items()):
    segments = []
    for s in sorted(group, key=lambda x: x["predictedColliderAabb"]["min"]["x"]):
        a = s["predictedColliderAabb"]
        if segments and a["min"]["x"] <= segments[-1]["right"] + 1e-7:
            segments[-1]["right"] = max(segments[-1]["right"], a["max"]["x"])
            segments[-1]["supportIds"].append(s["id"])
        else:
            segments.append({"left": a["min"]["x"], "right": a["max"]["x"],
                             "supportIds": [s["id"]]})
    rows.extend({"levelId": level, "topY": top, **s, "mergeColliders": False} for s in segments)

snippets = []
for path, ranges in [
    (rule_path, [(343,385)]),
    ("Assets/Script/PlayerControl.cs", [(929,942), (995,1022), (1125,1139)]),
    ("Assets/Script/Machine/MoveMachineControl.cs", [(333,345), (367,385), (390,405)]),
]:
    text = source(path)
    lines = text.splitlines()
    snippets.append({"path": path, "sha256": sources[path],
                     "ranges": [{"startLine": a, "endLine": b,
                                 "text": "\n".join(lines[a-1:b])} for a, b in ranges]})
physics = unity("ProjectSettings/Physics2DSettings.asset")
physics_config = physics[0]["configuration"]
body = baseline["sourcePlayerBody"]["configuration"]
foot_offset = body["m_Offset"]["y"] - body["m_Size"]["y"] / 2
platform_top_offset = box["m_Offset"]["y"] + box["m_Size"]["y"] / 2
result = {
    "schemaVersion": 1, "scope": "Deduplicated serialized RuleTile supports referenced by ten carrier room inputs",
    "stage": "S2 pending; static S3 preparation only", "unityExecuted": False,
    "sourcePrefab": {"path": prefab_path, "components": prefab},
    "supports": resolved, "continuousTopRows": rows, "codeEvidence": snippets,
    "conditionalSourcePlayerStayCheck": {
        "sourceBody": baseline["sourcePlayerBody"],
        "assumption": "Serialized source body at Y scale 1, exact bottom/top contact, no solver separation",
        "footOffsetFromPlayerOrigin": foot_offset,
        "platformTopOffsetFromPlatformOrigin": platform_top_offset,
        "playerOriginAbovePlatformOrigin": platform_top_offset - foot_offset,
        "strictStayThreshold": 0.5,
        "nominalMargin": platform_top_offset - foot_offset - 0.5,
        "nominalConditionSatisfied": platform_top_offset - foot_offset > 0.5,
        "runtimeVerified": False,
        "limit": "Solver separation, body pose and callback timing may change the result; not proof of lost grounding",
    },
    "sourcePhysicsEvidence": {
        "path": "ProjectSettings/Physics2DSettings.asset",
        "layerCollisionMatrixRaw": physics_config["m_LayerCollisionMatrix"],
        "callbacksOnDisable": physics_config["m_CallbacksOnDisable"],
        "autoSyncTransforms": physics_config["m_AutoSyncTransforms"],
        "defaultContactOffset": physics_config["m_DefaultContactOffset"],
        "note": "Read-only evidence, not a request to copy old ProjectSettings or assume all layers collide",
    },
    "rebuildContract": {
        "rootPlacement": "RuleTile anchor replaces saved prefab root position/rotation/scale",
        "visual": "Tilemap draws the platform; generated support SpriteRenderer remains disabled",
        "collider": box, "effector": effector,
        "identity": "One stable mapId/cell identity; do not instantiate once per referencing room",
        "grouping": "Retain individual boxes and source useOneWayGrouping=false; rows do not merge colliders",
    },
    "runtimeRequired": [
        "Verify generated instance count and transforms in Windward after formal reconstruction",
        "Upward passage, downward landing, side contact and 179.5-degree surface arc",
        "Player and machine cross-cell Enter/Stay/Exit order; no inferred permanent grounded state",
        "Reconcile destination layers with player probes and platform collision through formal configuration",
        "Do not introduce drop-through input or copy the legacy player/controller",
    ],
    "inputs": [{"path": p, "sha256": h} for p, h in sorted(inputs.items())],
    "sources": [{"path": p, "sha256": h} for p, h in sorted(sources.items())],
}
assert len(resolved) == 60 and sum(s["inOwnCarrierRoom"] for s in resolved) == 36
previous = {s["id"]: s for s in baseline["generatedPlatforms"]}
overlap_ids = [s["id"] for s in resolved if s["id"] in previous]
for s in resolved:
    if s["id"] in previous:
        assert all(abs(s["predictedColliderAabb"][side][axis] -
                       previous[s["id"]]["predictedColliderAabb"][side][axis]) < 1e-7
                   for side in ("min", "max") for axis in "xy"), s["id"]
assert len(overlap_ids) == 24
for p, h in sources.items():
    assert sha(OLD / p) == h
for p, h in inputs.items():
    assert sha(ROOT / p) == h
output = BASE / "s3-generated-support-blueprints.json"
write(output, result)
audit = {
    "uniqueSupportCells": len(resolved), "ownCarrierRoomSupportCells": 36,
    "neighborOnlySupportCells": sum(not s["inOwnCarrierRoom"] for s in resolved),
    "uniqueSpawnMaps": len({s["mapId"] for s in resolved}),
    "continuousTopRows": len(rows), "levels": dict(Counter(s["mapId"].split("/")[0] for s in resolved)),
    "allSourceRenderersDisabled": all(not s["rendererEnabled"] for s in resolved),
    "allSourceMapRoles": sorted({s["sourceMapRole"] for s in resolved}),
    "protectedFilesHashVerified": len(protected),
    "baselineSourceHashesVerified": len(baseline["sources"]),
    "newSourceHashesVerified": len(sources), "inputHashesVerified": len(inputs),
    "previousCheckpointGeometryMatches": len(overlap_ids),
    "outputSha256": sha(output), "unityExecuted": False,
}
write(EV / "s3-generated-support-audit.json", audit)
print(json.dumps(audit, ensure_ascii=False))
