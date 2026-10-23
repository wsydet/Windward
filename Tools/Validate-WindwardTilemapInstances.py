"""Validate static reconstruction and compare independent earlier inventories; no Unity calls."""
import hashlib
import json
import re
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SOURCE = Path('C:/Users/wuyu/My/Mountain')
INDEX = 'Migration/Mountain/tilemap-instance-catalog.json'
WALLS = 'Migration/Mountain/mushroom-secret-wall-catalog.json'

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def read(path):
    def reject(value):
        raise ValueError('Non-standard JSON numeric constant: ' + value)
    return json.loads(path.read_text(encoding='utf-8-sig'), parse_constant=reject)

idx = read(ROOT / INDEX)
maps = {}
roles = Counter()
nonempty_roles = Counter()
counts = defaultdict(lambda: Counter(maps=0, nonempty=0, cells=0))
embedded_cells = []
for entry in idx['maps']:
    path = ROOT / entry['path']
    assert digest(path) == entry['sha256'], path
    data = read(path)
    assert data['id'] == entry['id'] and data['id'] not in maps
    assert len(data['cells']) == data['cellCount'] == entry['cellCount']
    assert len({tuple(c['cell']) for c in data['cells']}) == data['cellCount']
    maps[data['id']] = data
    roles[data['roleFromEnabledComponents']] += 1
    if data['cellCount']:
        nonempty_roles[data['roleFromEnabledComponents']] += 1
    c = counts[data['levelId']]
    c.update(maps=1, nonempty=int(data['cellCount'] > 0), cells=data['cellCount'])
    for cell in data['cells']:
        if cell['spriteStatus'].startswith('embedded-'):
            embedded_cells.append({'mapId': data['id'], **cell})
assert dict(counts) == idx['counts']
for source in idx['sources']:
    assert digest(SOURCE / source['path']) == source['sha256'], source['path']
for source in idx['projectEvidence']:
    assert digest(ROOT / source['path']) == source['sha256'], source['path']

anomalies = {}
for item in idx['nonFiniteSourceOverrides']:
    context, file_id = item['object'].rsplit('/', 1)
    map_id = context + '/tilemap-' + file_id
    match = re.fullmatch(r'm_TileColorArray.Array.data\[(\d+)\].m_Data.[rgba]', item['property'])
    assert match, item
    slot = int(match[1])
    key = (map_id, slot)
    if key not in anomalies:
        data = maps[map_id]
        anomalies[key] = {'mapId': map_id, 'colorSlot': slot, 'cellCount': data['cellCount'],
                          'affectedCells': [c['cell'] for c in data['cells'] if c['indices']['m_TileColorIndex'] == slot],
                          'sourceOverrides': []}
    anomalies[key]['sourceOverrides'].append(item)

wall_checks = []
for wall in read(ROOT / WALLS)['items']:
    if wall['kind'] != 'secret-wall':
        continue
    component = next(c for c in wall['components'] if c['unityClassId'] == 1839735485)
    map_id = wall['id'].rsplit('/', 1)[0] + '/tilemap-' + component['source']['fileID']
    data = maps[map_id]
    assert data['cellCount'] == component['effective']['m_TilesCount'], map_id
    assert data['activeInHierarchy'] == wall['activeInHierarchy'], map_id
    for axis, key in enumerate('xyz'):
        assert abs(data['worldMatrix'][axis][3] - wall['worldPosition'][key]) < 1e-6, map_id
    wall_checks.append({'mapId': map_id, 'cells': data['cellCount'], 'countOriginActiveMatch': True})

report = {'scope': 'Static integrity only; no Unity import/runtime/collider verification or S2 acceptance.',
          'counts': counts, 'configuredRoles': roles, 'nonemptyConfiguredRoles': nonempty_roles,
          'verifiedMapHashes': len(maps), 'verifiedMountainSourceHashes': len(idx['sources']),
          'inactiveNonemptyMaps': [e for e in idx['maps'] if e['cellCount'] and not e['activeInHierarchy']],
          'nonfiniteColorSlots': list(anomalies.values()),
          'effectiveCellsUsingNonfiniteColors': sum(len(a['affectedCells']) for a in anomalies.values()),
          'embeddedSpriteCells': embedded_cells, 'secretWallCrossChecks': wall_checks,
          'independentPrologueChecks': idx['independentPrologueChecks'],
          'inputs': [{'path': p, 'sha256': digest(ROOT / p)} for p in (INDEX, WALLS)]}
out = ROOT / 'docs/implementation/evidence/tilemap-instance-integrity.json'
out.write_text(json.dumps(report, ensure_ascii=False, indent=2, allow_nan=False) + '\n', encoding='utf-8')
print(json.dumps({'verifiedMaps': len(maps), 'cells': sum(d['cellCount'] for d in maps.values()),
                  'secretWallCrossChecks': len(wall_checks), 'nonfiniteAffectedCells': report['effectiveCellsUsingNonfiniteColors'],
                  'embeddedSpriteCells': len(embedded_cells), 'report': str(out)}, ensure_ascii=False))
