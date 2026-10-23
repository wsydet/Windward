"""Resolve source platform animation bindings without importing or running Mountain.

Requires PyYAML (system Python). Outputs are static evidence, not Play acceptance.
Only the Windward Migration and evidence directories are written.
"""
import hashlib
import json
import math
import re
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[1]
OLD = ROOT.parent / "Mountain"
OUT = ROOT / "Migration/Mountain"
EV = ROOT / "docs/implementation/evidence"
HEADER = re.compile(r"^--- !u!(\d+) &(-?\d+)( stripped)?\r?$", re.M)
sources = {}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def track(path):
    relative = path.relative_to(OLD).as_posix()
    sources.setdefault(relative, sha(path))
    if sources[relative] != sha(path):
        raise ValueError("source changed while reading: " + relative)
    return relative


def blocks(path):
    text = path.read_text(encoding="utf-8-sig")
    track(path)
    heads = list(HEADER.finditer(text))
    result = {}
    for i, head in enumerate(heads):
        raw = text[head.end():heads[i + 1].start() if i + 1 < len(heads) else len(text)]
        wrapper = yaml.safe_load(raw)
        result[int(head[2])] = {
            "fileID": str(head[2]), "classID": int(head[1]),
            "line": text[:head.start()].count("\n") + 1,
            "data": next(iter(wrapper.values())),
        }
    return result


def clean(value):
    # Preserve Unity stepped-tangent infinities while emitting strict JSON.
    if isinstance(value, float) and not math.isfinite(value):
        return "Infinity" if value > 0 else "-Infinity" if value < 0 else "NaN"
    if isinstance(value, dict):
        return {k: clean(v) for k, v in value.items()}
    if isinstance(value, list):
        return [clean(v) for v in value]
    return value


def write(path, value):
    path.write_text(json.dumps(clean(value), ensure_ascii=False, indent=2,
                               allow_nan=False) + "\n", encoding="utf-8")


catalog_path = OUT / "mechanism-source-catalog.json"
catalog = json.loads(catalog_path.read_text(encoding="utf-8-sig"))
for entry in catalog["sources"]:
    if sha(OLD / entry["path"]) != entry["sha256"].lower():
        raise ValueError("stale mechanism catalog: " + entry["path"])
manifest = json.loads((OUT / "source-manifest.json").read_text(encoding="utf-8-sig"))
staged = {x["source"]: x for x in manifest["assets"]}
visual_path = OUT / "visual-source-catalog.json"
visual = json.loads(visual_path.read_text(encoding="utf-8-sig"))
staged.update({x["source"]: x for x in visual["textures"]})
protected = json.loads((EV / "s3-carrier-protected-before.json").read_text(encoding="utf-8-sig"))
for row in protected:
    assert sha(Path(row["path"])) == row["sha256"].lower(), row["path"]
guid_paths = {}
for meta in sorted((OLD / "Assets").rglob("*.meta")):
    match = re.search(r"^guid: ([0-9a-f]+)$", meta.read_text(encoding="utf-8-sig"), re.M)
    if match:
        guid_paths[match[1]] = Path(str(meta)[:-5])


def resolve(ref):
    path = guid_paths[ref["guid"]]
    track(Path(str(path) + ".meta"))
    return path


instances, controllers, clips, sprites = [], {}, {}, {}
for m in catalog["mechanisms"]:
    if m["kind"] not in ("wind-machine", "cloud"):
        continue
    for animator in m["animators"]:
        config = animator["configuration"]
        ref = config["m_Controller"]
        instances.append({
            "instanceId": m["id"], "kind": m["kind"], "levelId": m["levelId"],
            "worldPosition": m["worldPosition"], "animatorSource": animator["source"],
            "controllerGuid": ref["guid"], "animatorConfiguration": config,
            "colliderSources": [c["source"] for c in m["colliders"]],
        })
        if ref["guid"] in controllers:
            continue
        path = resolve(ref)
        graph = blocks(path)
        controllers[ref["guid"]] = {
            "path": path.relative_to(OLD).as_posix(), "guid": ref["guid"],
            # Preserve full serialized graph, including Write Defaults, interruption
            # flags, parameters, nested state machines and AnyState transitions.
            "objects": list(graph.values()),
        }
        for obj in graph.values():
            if obj["classID"] != 1102:
                continue
            motion = obj["data"]["m_Motion"]
            if not motion.get("fileID"):
                continue
            clip_path = resolve(motion)
            clip_objects = blocks(clip_path)
            block = clip_objects[motion["fileID"]]
            if block["classID"] != 74:
                raise ValueError("motion requires separate blend-tree handling: " + str(clip_path))
            clip = block["data"]
            clips[motion["guid"]] = {
                "path": clip_path.relative_to(OLD).as_posix(), "guid": motion["guid"],
                "fileID": str(motion["fileID"]), "line": block["line"],
                "name": clip["m_Name"], "sampleRate": clip["m_SampleRate"],
                "settings": clip["m_AnimationClipSettings"],
                "events": clip["m_Events"],
                "curves": {k: v for k, v in clip.items()
                           if k.endswith("Curves") and isinstance(v, list)},
                "hasMotionFloatCurves": clip["m_HasMotionFloatCurves"],
                "bindingConstant": clip["m_ClipBindingConstant"],
            }
            for curve in clip["m_PPtrCurves"]:
                for key in curve["curve"]:
                    value = key["value"]
                    if not value.get("fileID"):
                        continue
                    identity = f'{value["guid"]}:{value["fileID"]}'
                    if identity in sprites:
                        continue
                    texture = resolve(value)
                    texture_path = track(texture)
                    meta = yaml.safe_load(Path(str(texture) + ".meta").read_text(encoding="utf-8-sig"))
                    importer = meta["TextureImporter"]
                    matches = [s for s in importer["spriteSheet"]["sprites"]
                               if s["internalID"] == value["fileID"]]
                    if len(matches) != 1:
                        raise ValueError("ambiguous/unresolved sprite identity: " + identity)
                    row = staged.get(texture_path)
                    if row and sha(ROOT / row["stagedPath"]) != sha(texture):
                        raise ValueError("staged texture differs: " + texture_path)
                    meta_evidence = row.get("metaEvidence") if row else None
                    if meta_evidence:
                        assert sha(ROOT / meta_evidence["stagedPath"]) == sha(Path(str(texture) + ".meta"))
                    sprites[identity] = {
                        "identity": identity, "texturePath": texture_path,
                        "sprite": matches[0],
                        "pixelsPerUnit": importer["spritePixelsToUnits"],
                        "filterMode": importer["textureSettings"]["filterMode"],
                        "stagedPath": row["stagedPath"] if row else None,
                        "stagedHashVerified": bool(row),
                        "stagedMetaEvidence": meta_evidence,
                    }

assert len(instances) == 11 and len(controllers) == 2 and len(clips) == 9
runtime_bindings = [
    {"clip": c["path"], "kind": name, "path": curve.get("path"),
     "classID": curve.get("classID"), "attribute": curve.get("attribute")}
    for c in clips.values()
    for name, curves in c["curves"].items()
    if name not in ("m_EditorCurves", "m_EulerEditorCurves")
    for curve in curves
]
assert all(x["classID"] == 212 for x in runtime_bindings), runtime_bindings
events = [{"clip": c["path"], **e} for c in clips.values() for e in c["events"]]
assert sorted(e["functionName"] for e in events) == [
    "Back", "EndRebirth", "ReBirth", "RebirthPosChange"]
assert all(not i["animatorConfiguration"]["m_ApplyRootMotion"] for i in instances)
for path, digest in sources.items():
    assert sha(OLD / path) == digest, path
result = {
    "schemaVersion": 1,
    "scope": "Actual serialized animator references of five forest machines and six summit clouds",
    "stage": "S2 exit pending; static S3 preparation only; no production wiring or signoff",
    "unityExecuted": False,
    "inputCatalogSha256": sha(catalog_path),
    "visualCatalogSha256": sha(visual_path),
    "callbackCatalogSha256": sha(OUT / "s3-contact-rule-catalog.json"),
    "instances": instances,
    "controllers": list(controllers.values()), "clips": list(clips.values()),
    "spriteMappings": list(sprites.values()), "runtimeCurveBindings": runtime_bindings,
    "events": events,
    "sources": [{"path": p, "sha256": h} for p, h in sorted(sources.items())],
    "limits": [
        "Source serialization only; no legacy Unity execution or actual callback-order observation.",
        "Clip event time is local animation time, not guaranteed wall-clock or fixed-step time.",
        "SpriteRenderer bindings cannot establish collider shutdown or rigidbody stop.",
        "Write Defaults, repeated events, interruptions and all collider states require runtime verification.",
        "Unreferenced same-name/*2 variants are excluded from this actual-reference closure.",
    ],
}
output = OUT / "s3-platform-animation-catalog.json"
write(output, result)
audit = {
    "scope": result["scope"], "unityExecuted": False,
    "mechanismCatalogSourcesVerified": len(catalog["sources"]),
    "animationSourcesVerified": len(sources),
    "protectedExistingFilesHashVerified": len(protected),
    "instances": len(instances), "controllers": len(controllers), "clips": len(clips),
    "spriteIdentities": len(sprites),
    "stagedSpriteIdentitiesHashVerified": sum(s["stagedHashVerified"] for s in sprites.values()),
    "textureCount": len({s["texturePath"] for s in sprites.values()}),
    "runtimeCurveBindings": len(runtime_bindings),
    "runtimeBindingClassIDs": sorted({x["classID"] for x in runtime_bindings}),
    "events": events, "outputSha256": sha(output),
    "runtimeAcceptance": "not executed",
}
write(EV / "s3-platform-animation-audit.json", audit)
print(json.dumps(audit, ensure_ascii=False))
