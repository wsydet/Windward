"""Read-only source audit. Writes only evidence.json next to this script."""
from pathlib import Path
import hashlib
import json
import os
import re

PROJECT = Path(__file__).resolve().parents[4]
OLD = PROJECT.parent / "Mountain"
OUT = Path(__file__).resolve().parent


def read(path):
    return path.read_text(encoding="utf-8-sig", errors="replace")


def record(path):
    return {
        "path": str(path.resolve()),
        "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
    }


def blocks(path):
    return [b for b in re.split(r"(?=^--- !u!)", read(path), flags=re.M)
            if b.startswith("--- !u!")]


def components(path):
    result = {}
    for block in blocks(path):
        name = re.search(r"^  m_Name: (.+)$", block, re.M)
        if not name or "\n  active:" not in block:
            continue
        values = {}
        for match in re.finditer(
            r"^  (\w+):\n    m_OverrideState: (\d+)\n    m_Value: (.*)$", block, re.M
        ):
            values[match[1]] = {"override": match[2] == "1", "serializedValue": match[3]}
        result[name[1]] = {
            "active": re.search(r"^  active: (\d+)", block, re.M)[1] == "1",
            "parameters": values,
        }
    return result


def scene_record(path):
    result = record(path)
    result["renderComponents"] = []
    all_blocks = blocks(path)
    by_id = {re.match(r"--- !u!\d+ &(-?\d+)", b)[1]: b for b in all_blocks}
    for block in all_blocks:
        if not re.search(r"^  (sharedProfile:|m_RenderPostProcessing:)", block, re.M):
            continue
        game_object_id = re.search(r"m_GameObject: \{fileID: (\d+)\}", block)[1]
        game_object = by_id.get(game_object_id, "")
        name = re.search(r"^  m_Name: (.*)$", game_object, re.M)
        result["renderComponents"].append({
            "gameObject": name[1] if name else None,
            "gameObjectId": game_object_id,
            "componentYaml": block.strip(),
            "gameObjectYaml": game_object.strip(),
        })
    return result


profile_paths = [
    OLD / "Assets/Level/Level-Prologue/Global Volume (1) Profile.asset",
    OLD / "Assets/Level/Level-Forest/Level-Forest/Global Volume Profile.asset",
    OLD / "Assets/Level/Level-Forest/Level-Forest/Global Volume Profile 1.asset",
    OLD / "Assets/Level/Level-Top/Global Volume Profile.asset",
]
profiles = []
for path in profile_paths:
    item = record(path)
    item["guid"] = re.search(r"guid: (\w+)", read(Path(str(path) + ".meta")))[1]
    item["components"] = components(path)
    profiles.append(item)

scenes = [OLD / p for p in [
    "Assets/Level/Main menu.unity", "Assets/Level/Level-Prologue.unity",
    "Assets/Level/Level-Forest/Level-Forest.unity", "Assets/Level/Level-Top.unity",
    "Assets/Level/End.unity",
]]
scenes += [PROJECT / "Assets/Game/Scenes/FrameworkScene.unity"]
reference_guids = {p["guid"] for p in profiles}
texture_guids = {"221039e3cf12c8d4eb6b372910d7c6a0", "a80618658d24e0344a31059bc4afd2d7"}
references = []
current_texture_paths = []
for root in [OLD / "Assets", PROJECT / "Assets"]:
    for folder, directories, files in os.walk(root):
        for filename in files:
            path = Path(folder) / filename
            if root == PROJECT / "Assets" and path.suffix == ".meta":
                text = read(path)
                if any(g in text for g in texture_guids):
                    current_texture_paths.append(str(path.resolve()))
            if root == OLD / "Assets" and path.suffix in {".unity", ".prefab", ".asset", ".cs", ".playable"}:
                text = read(path)
                matches = [g for g in reference_guids if g in text]
                if matches:
                    references.append({"path": str(path.resolve()), "profileGuids": matches})

source_paths = [OLD / p for p in [
    "ProjectSettings/ProjectVersion.txt", "Packages/manifest.json", "Packages/packages-lock.json",
    "ProjectSettings/ProjectSettings.asset", "ProjectSettings/QualitySettings.asset",
    "ProjectSettings/GraphicsSettings.asset", "ProjectSettings/EditorBuildSettings.asset",
    "Assets/render/New Universal Render Pipeline Asset.asset",
    "Assets/render/New Universal Render Pipeline Asset_Renderer.asset",
    "Assets/render/lensDirt7.png", "Assets/render/lensDirt7.png.meta",
    "Assets/render/lensDirt8.png", "Assets/render/lensDirt8.png.meta",
]]
source_paths += [PROJECT / p for p in [
    "ProjectSettings/ProjectVersion.txt", "Packages/manifest.json", "Packages/packages-lock.json",
    "ProjectSettings/GraphicsSettings.asset", "ProjectSettings/QualitySettings.asset",
    "ProjectSettings/ProjectSettings.asset", "Assets/Settings/PC_RPAsset.asset",
    "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_RPAsset.asset",
    "Assets/Settings/SampleSceneProfile.asset", "Assets/Settings/DefaultVolumeProfile.asset",
    "Assets/Settings/UniversalRenderPipelineGlobalSettings.asset",
    "Assets/Game/Module/WindwardFlow/WindwardRoomPresentation.cs",
    "Assets/Game/Module/WindwardFlow/WindwardRoomChapterParticipant.cs",
    "Assets/Game/Module/SceneFlow/GameSceneScope.cs",
    "Assets/Game/Module/SceneFlow/GameSceneSession.cs",
    "Assets/Game/Levels/Windward/Prologue/PrologueHost.unity",
    "Assets/Game/Levels/Windward/Forest/ForestHost.unity",
    "Assets/Game/Levels/Windward/Summit/SummitHost.unity",
]]
urp = next((PROJECT / "Library/PackageCache").glob("com.unity.render-pipelines.universal@*"))
source_paths += [urp / p for p in [
    "package.json", "Runtime/Overrides/Bloom.cs", "Runtime/Overrides/Tonemapping.cs",
    "Runtime/Passes/PostProcess/BloomPostProcessPass.cs", "Runtime/UniversalRendererRenderGraph.cs",
    "Runtime/UniversalRenderPipeline.cs",
]]

evidence = {
    "date": "2026-11-14", "mode": "static-source-audit-only",
    "oldRoot": str(OLD), "currentRoot": str(PROJECT),
    "profiles": profiles,
    "forestDuplicateHasIdenticalComponents": profiles[1]["components"] == profiles[2]["components"],
    "oldProfileReferences": references,
    "currentImportedLensDirtGuidMatches": current_texture_paths,
    "scenes": [scene_record(p) for p in scenes],
    "currentProfiles": {p: components(PROJECT / p) for p in [
        "Assets/Settings/SampleSceneProfile.asset", "Assets/Settings/DefaultVolumeProfile.asset"]},
    "sources": [record(p) for p in source_paths if p.exists()],
    "limitations": [
        "No Unity compile, Play, frame capture, GPU measurement or old-project launch.",
        "Serialized configuration establishes intended wiring, not runtime visual equivalence.",
        "Parameter values preserve source YAML spelling and override flags; not a migration program.",
    ],
}
(OUT / "evidence.json").write_text(json.dumps(evidence, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(json.dumps({"profiles": len(profiles), "forestDuplicateEqual": evidence["forestDuplicateHasIdenticalComponents"],
                  "references": references, "currentLensDirtMatches": current_texture_paths,
                  "sources": len(evidence["sources"])}, ensure_ascii=False))
