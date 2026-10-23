"""Build static original-room inputs for future carrier acceptance.

No Unity scene is created. Spatial queries are AABB broad phase, not reachability.
All source files remain read-only; existing map exports are referenced by hash.
"""
import hashlib
import json
import math
import csv
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT / "Migration/Mountain"
OLD = ROOT.parent / "Mountain"
DEST = BASE / "CarrierRooms"
EV = ROOT / "docs/implementation/evidence"
inputs = {}


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


def read(relative):
    path = ROOT / relative
    inputs[relative] = sha(path)
    return json.loads(path.read_text(encoding="utf-8-sig"))


def write(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2,
                               allow_nan=False) + "\n", encoding="utf-8")


def relation(a, b):
    spans = [min(a["max"][k], b["max"][k]) - max(a["min"][k], b["min"][k])
             for k in "xy"]
    if min(spans) < -1e-7:
        return None
    return "area-overlap" if min(spans) > 1e-7 else "boundary-touch"


def inside(p, b):
    return all(b["min"][k] <= p[k] <= b["max"][k] for k in "xy")


def union(boxes):
    return {side: {k: fn(b[side][k] for b in boxes) for k in "xy"}
            for side, fn in (("min", min), ("max", max))}


rooms = read("Migration/Mountain/room-reconstruction-catalog.json")
mechanisms = read("Migration/Mountain/mechanism-source-catalog.json")
regions = read("Migration/Mountain/camera-checkpoint-regions.json")
animations = read("Migration/Mountain/s3-platform-animation-catalog.json")
support = read("Migration/Mountain/checkpoint-support-audit.json")
protected = read("docs/implementation/evidence/s3-carrier-protected-before.json")
for p in protected:
    assert sha(Path(p["path"])) == p["sha256"].lower(), p["path"]

source_hashes = {}
for catalog in (rooms, mechanisms, regions, animations, support):
    for s in catalog["sources"]:
        digest = s["sha256"].lower()
        assert source_hashes.setdefault(s["path"], digest) == digest
for path, digest in source_hashes.items():
    assert sha(OLD / path) == digest, "changed Mountain source: " + path

objects = rooms["objects"]
mechanism_by_id = {x["id"]: x for x in mechanisms["mechanisms"]}
region_by_id = {x["id"]: x for x in regions["regions"]}
animation_by_id = {x["instanceId"]: x for x in animations["instances"]}
carriers = [x for x in objects if x["kind"] in ("cloud", "wind-machine")]
room_by_id = {x["id"]: x for x in rooms["rooms"]}
map_owner = {m["id"]: room["id"] for room in rooms["rooms"] for m in room["maps"]}
all_maps = {m["id"]: m for room in rooms["rooms"] for m in room["maps"]}
map_data = {}


def load_map(meta):
    if meta["id"] not in map_data:
        assert sha(ROOT / meta["path"]) == meta["sha256"]
        data = read(meta["path"])
        assert data["id"] == meta["id"] and len(data["cells"]) == meta["cellCount"]
        map_data[meta["id"]] = data
    return map_data[meta["id"]]


DEST.mkdir(parents=True, exist_ok=True)
packets = []
pair_rows = []
for room_id in sorted({c["roomId"] for c in carriers}):
    room = room_by_id[room_id]
    envelope = room["worldGridEnvelope"]
    own_carriers = [c for c in carriers if c["roomId"] == room_id]
    own_objects = [o for o in objects if o.get("roomId") == room_id]
    cross = []
    for obj in objects:
        if obj["levelId"] != room["levelId"] or obj.get("roomId") == room_id:
            continue
        matches = [{"queryId": q["id"], "relation": relation(q["worldAabb"], envelope)}
                   for q in obj["queries"] if q.get("worldAabb")
                   and relation(q["worldAabb"], envelope)]
        if matches or inside(obj["position"], envelope):
            cross.append({"object": obj, "envelopeRelations": matches,
                          "referencePointInsideEnvelope": inside(obj["position"], envelope)})
    # Keep complete adjacent map files even when only one boundary touches.
    maps = []
    spawn_cells = []
    for meta in all_maps.values():
        same = map_owner[meta["id"]] == room_id
        contact = relation(meta["worldGridAabb"], envelope) if meta["worldGridAabb"] else None
        if meta["levelId"] != room["levelId"] or not (same or contact):
            continue
        data = load_map(meta)
        maps.append({"reference": meta, "sourceRoomId": map_owner[meta["id"]],
                     "inSourceRoom": same, "envelopeRelation": contact,
                     "preserveAllCells": True})
        table = data["effectiveConfiguration"].get("m_TileObjectToInstantiateArray", [])
        matrices = data["effectiveConfiguration"].get("m_TileMatrixArray", [])
        for cell in data["cells"]:
            index = cell["indices"]["m_TileObjectToInstantiateIndex"]
            if index == 65535:
                continue
            if index < 0 or index >= len(table):
                raise ValueError("unresolved non-sentinel spawn slot: " + meta["id"])
            prefab = table[index]["m_Data"]
            if not prefab.get("fileID"):
                continue
            mi = cell["indices"]["m_TileMatrixIndex"]
            spawn_cells.append({
                "mapId": meta["id"], "sourceRoomId": map_owner[meta["id"]],
                "inSourceRoom": same, "cell": cell["cell"], "tileSource": cell["tileSource"],
                "worldAnchor": cell["worldAnchor"], "worldGridQuad": cell["worldGridQuad"],
                "serializedPrefabReference": prefab, "spawnArrayIndex": index,
                "tileMatrix": matrices[mi]["m_Data"], "worldMatrix": data["worldMatrix"],
                "grid": data["grid"], "roleFromEnabledComponents": data["roleFromEnabledComponents"],
                "meaning": "Serialized spawn obligation; runtime prefab generation/collision unverified",
            })
    # Camera boxes describe source camera behavior only, never safe zones.
    cameras = []
    for reg in regions["regions"]:
        if reg["kind"] != "camera" or reg["levelId"] != room["levelId"]:
            continue
        if reg["id"] in room["cameraIds"] or any(
                relation(c["worldAabb"], envelope) for c in reg["colliders"]):
            cameras.append(reg)
    checkpoints = [o for o in own_objects + [x["object"] for x in cross]
                   if o["kind"] == "checkpoint"]
    pairs = []
    targets = [o for o in objects if o["levelId"] == room["levelId"]
               and o["kind"] in ("checkpoint", "sticker-pickup", "dandelion", "directional-mushroom")]
    for carrier in own_carriers:
        cb = union([q["worldAabb"] for q in carrier["queries"]])
        for target in targets:
            delta = {k: target["position"][k] - carrier["position"][k] for k in "xy"}
            overlaps = [{"queryId": q["id"], "relation": relation(cb, q["worldAabb"])}
                        for q in target["queries"] if relation(cb, q["worldAabb"])]
            if target.get("roomId") == room_id or overlaps:
                pairs.append({"carrierId": carrier["id"], "targetId": target["id"],
                              "targetKind": target["kind"], "targetRoomId": target.get("roomId"),
                              "sameSourceRoom": target.get("roomId") == room_id,
                              "deltaFromCarrierOrigin": delta,
                              "originDistance": math.hypot(delta["x"], delta["y"]),
                              "initialCarrierAabbContacts": overlaps,
                              "reachabilityOrFuturePathInferred": False})
    packet = {
        "schemaVersion": 1, "status": "static-build-input; not a Unity scene or S3 acceptance",
        "roomId": room_id, "levelId": room["levelId"], "sourceName": room["sourceName"],
        "sourceRoot": room["sourceRoot"], "sourceEnvelope": envelope,
        "gameplayRegionId": None, "safeChallengeClassification": None,
        "placement": "Preserve world coordinates and parent transforms; do not clip cross-room triggers",
        "carriers": [{"object": c, "mechanism": mechanism_by_id[c["id"]],
                      "animationBinding": animation_by_id[c["id"]]} for c in own_carriers],
        "fullMapReferences": maps, "sourceObjects": own_objects,
        "crossRoomObjects": cross, "cameraRegions": cameras,
        "serializedTileSpawnCells": spawn_cells,
        "checkpoints": [{"object": c, "region": region_by_id[c["id"]],
                         "codeRespawnOrigin": c["position"],
                         "meaning": "Source callback stores collider Transform position; not settled landing",
                         "detailedSupportAudit": next((a for a in support["checkpoints"]
                                                      if a["checkpointId"] == c["id"]), None)}
                        for c in checkpoints],
        "spatialPairs": pairs,
        "validationGroups": [
            {"id": "contact-and-return", "carrierIds": [c["id"] for c in own_carriers],
             "steps": "Board, short exit/reboard, edge contact, then complete expiry/return",
             "record": ["both collider states", "contact IDs/normals", "leave counter",
                        "return/expiry state", "animation events", "player/support world position"],
             "status": "not run"},
            {"id": "source-room-interactions",
             "objectIds": [o["id"] for o in own_objects
                           if o["kind"] in ("sticker-pickup", "dandelion", "directional-mushroom")],
             "steps": "Use actual source positions; verify interactions without assuming an unobserved route",
             "record": ["input and actual FPS", "wind source IDs", "launch owner/result",
                        "player trajectory", "pickup contacts"], "status": "not run"},
            {"id": "cross-room-contact-boundaries",
             "objectIds": [x["object"]["id"] for x in cross],
             "steps": "Approach included boundary triggers from both sides; retain full trigger extent",
             "record": ["trigger enter/stay/exit", "checkpoint selected", "camera region selected"],
             "status": "not run"},
        ],
        "runtimeRequired": [
            "P01 carrier collision and P04 expiry order contract fixes as applicable",
            "Two colliders, real contact ordering, short exits and return/reset events",
            "Source Tilemap colliders/composites plus RuleTile-generated support",
            "Original positions/routes, one-way support, wind overlap and checkpoint callback order",
            "No path/reachability inference from source room names or nearest points",
        ],
    }
    file = DEST / (room_id.replace("/", "-") + ".json")
    write(file, packet)
    pair_rows.extend({"roomId": room_id, "sourceName": room["sourceName"],
                      "carrierId": p["carrierId"], "targetId": p["targetId"],
                      "targetKind": p["targetKind"], "sameSourceRoom": p["sameSourceRoom"],
                      "deltaX": p["deltaFromCarrierOrigin"]["x"],
                      "deltaY": p["deltaFromCarrierOrigin"]["y"],
                      "initialAabbContactCount": len(p["initialCarrierAabbContacts"]),
                      "runtimeVerified": False} for p in pairs)
    packets.append({"roomId": room_id, "sourceName": room["sourceName"],
                    "carrierIds": [c["id"] for c in own_carriers],
                    "path": file.relative_to(ROOT).as_posix(), "sha256": sha(file),
                    "ownMaps": sum(m["inSourceRoom"] for m in maps),
                    "crossRoomMapReferences": sum(not m["inSourceRoom"] for m in maps),
                    "sourceObjects": len(own_objects), "crossRoomObjects": len(cross),
                    "checkpoints": len(checkpoints),
                    "sourceRoomPickups": [o["id"] for o in own_objects if o["kind"] == "sticker-pickup"],
                    "sourceRoomSpawnCells": sum(s["inSourceRoom"] for s in spawn_cells),
                    "crossRoomSpawnCellReferences": sum(not s["inSourceRoom"] for s in spawn_cells)})

assert len(carriers) == 11 and len(packets) == 10
assert Counter(i for p in packets for i in p["carrierIds"]) == Counter(c["id"] for c in carriers)
pair_path = BASE / "s3-carrier-room-spatial-pairs.tsv"
with pair_path.open("w", encoding="utf-8", newline="") as stream:
    writer = csv.DictWriter(stream, fieldnames=list(pair_rows[0]), delimiter="\t")
    writer.writeheader()
    writer.writerows(pair_rows)
for rel, digest in inputs.items():
    assert sha(ROOT / rel) == digest, "input changed during extraction: " + rel
index = {
    "schemaVersion": 1, "scope": "Ten original source-room bundles for eleven moving instances",
    "stage": "S2 pending; S3 preparation only",
    "unityExecuted": False, "packets": packets,
    "spatialPairTable": {"path": pair_path.relative_to(ROOT).as_posix(),
                        "sha256": sha(pair_path), "rows": len(pair_rows)},
    "uniqueMapFilesHashVerified": len(map_data),
    "protectedFilesHashVerified": len(protected),
    "sources": [{"path": p, "sha256": h} for p, h in sorted(source_hashes.items())],
    "inputs": [{"path": p, "sha256": h} for p, h in sorted(inputs.items())],
    "limits": [
        "AABB envelope overlap is an inclusion rule, not proof of contact or route dependency.",
        "Full cross-room map references may repeat between bundles; do not instantiate them twice.",
        "Visual-only map component classification does not exclude generated collider prefabs.",
        "Camera regions are not safe/challenge zones. No source coordinates are moved.",
        "Cloud/return motion paths and gameplay reachability require future actual execution.",
    ],
}
write(BASE / "s3-carrier-room-index.json", index)
audit = {"rooms": len(packets), "carriers": len(carriers),
         "uniqueMapFilesHashVerified": len(map_data),
         "mountainSourcesHashVerified": len(source_hashes),
         "protectedFilesHashVerified": len(protected),
         "sourceRoomSpawnCells": sum(p["sourceRoomSpawnCells"] for p in packets),
         "sourceRoomPickups": sorted({i for p in packets for i in p["sourceRoomPickups"]}),
         "crossRoomObjectReferences": sum(p["crossRoomObjects"] for p in packets),
         "unityExecuted": False, "indexSha256": sha(BASE / "s3-carrier-room-index.json")}
write(EV / "s3-carrier-room-audit.json", audit)
print(json.dumps(audit, ensure_ascii=False))
