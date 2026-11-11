"""Read-only source/candidate coverage; output is audit evidence, never a writable map."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
source_path = root / 'docs/implementation/evidence/stage2-camera-rooms-20261028/segment-candidates.json'
source = json.loads(source_path.read_text(encoding='utf-8-sig'))
graphs = {
    'prologue': 'Assets/Game/Development/Windward/LevelAuthoring/RoomCoverage20261028/Prologue_Graph.asset',
    'forest': 'Assets/Game/Development/Windward/LevelAuthoring/ForestCrownOpenings20261030/ForestOpenings_Graph.asset',
}
guid_paths = {}
for meta in (root / 'Assets/Game/Development/Windward/LevelAuthoring').rglob('*.asset.meta'):
    match = re.search(r'^guid: (\w+)', meta.read_text(encoding='utf-8-sig'), re.M)
    if match:
        guid_paths[match[1]] = Path(str(meta)[:-5])

covered = {}
graph_rows = []
for chapter, relative in graphs.items():
    graph = root / relative
    text = graph.read_text(encoding='utf-8-sig')
    nodes = re.findall(r'^  - room: \{fileID: \d+, guid: (\w+), type: \d+\}', text, re.M)
    graph_rows.append({'chapter': chapter, 'path': relative, 'nodes': len(nodes), 'sha256': hashlib.sha256(graph.read_bytes()).hexdigest()})
    for guid in nodes:
        asset = guid_paths[guid]
        data = asset.read_text(encoding='utf-8-sig')
        def field(key):
            match = re.search(r'^  ' + re.escape(key) + r':\s*(.*)$', data, re.M)
            return match[1].strip() if match else None
        room_id, scene, scene_guid = field('_roomId'), field('_contentScenePath'), field('_contentSceneGuid')
        if not scene or not scene_guid or not (root / scene).is_file():
            raise RuntimeError('Missing content: ' + str(asset))
        actual_guid = re.search(r'^guid: (\w+)', Path(str(root / scene) + '.meta').read_text(), re.M)[1]
        if actual_guid != scene_guid:
            raise RuntimeError('Scene GUID mismatch: ' + scene)
        if room_id in covered:
            raise RuntimeError('Duplicate identity across selected graphs: ' + room_id)
        covered[room_id] = {'description': asset.relative_to(root).as_posix(), 'content': scene, 'sceneGuid': scene_guid,
                            'screenPerimeter': field('_portLayout') == '1', 'defaultSpawnDefined': field('_hasDefaultSpawn') == '1',
                            'graph': relative}

rows = []
for room in source['rooms']:
    if room['roomId'] in {r['roomId'] for r in rows}:
        raise RuntimeError('Source identity repeated')
    candidate = covered.get(room['roomId'])
    rows.append({'chapter': room['chapter'], 'roomId': room['roomId'], 'sourceBlock': room['oldBlockId'],
                 'sourceName': room['oldBlockName'], 'cameraKey': room['cameraKey'],
                 'conversion': 'independent-content-candidate' if candidate else 'source-candidate-only',
                 'candidate': candidate,
                 'acceptance': 'Consult per-case receipts; conversion count does not imply runtime/route/build acceptance'})
summary = []
for chapter in ('prologue', 'forest', 'summit'):
    items = [r for r in rows if r['chapter'] == chapter]
    converted = [r for r in items if r['candidate']]
    summary.append({'chapter': chapter, 'sourceCandidateIdentities': len(items), 'independentContentCandidates': len(converted),
                    'notConverted': len(items) - len(converted),
                    'screenPerimeterCandidates': sum(r['candidate']['screenPerimeter'] for r in converted),
                    'explicitDefaultSpawns': sum(r['candidate']['defaultSpawnDefined'] for r in converted)})
target = root / 'docs/implementation/evidence/stage2-all-theme-migration-20261030/coverage-start.json'
if target.exists():
    raise RuntimeError('Preserve previous receipt: ' + str(target))
target.parent.mkdir(parents=True, exist_ok=True)
result = {'scope': 'Current 32 source candidate identities, not a final room count or acceptance percentage',
          'source': source_path.relative_to(root).as_posix(), 'graphs': graph_rows, 'summary': summary,
          'converted': len(covered), 'remaining': len(rows) - len(covered), 'rooms': rows}
target.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps({'summary': summary, 'converted': len(covered), 'remaining': len(rows) - len(covered)}, ensure_ascii=False))
