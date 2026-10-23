"""Read-only evidence join. Spatial relations use serialized grid footprints, not physics."""
import hashlib
import json
import math
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OLD = Path('C:/Users/wuyu/My/Mountain')
BASE = ROOT / 'Migration/Mountain'
EPS = 1e-7
INPUTS = {}

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def read(name):
    path = BASE / name
    INPUTS[path.relative_to(ROOT).as_posix()] = sha(path)
    return json.loads(path.read_text(encoding='utf-8-sig'))

def bounds(points):
    return {side: {a: fn(p[a] for p in points) for a in 'xy'}
            for side, fn in [('min', min), ('max', max)]}

def union(boxes):
    return bounds([b[s] for b in boxes for s in ('min', 'max')]) if boxes else None

def contact(a, b):
    spans = [min(a['max'][k], b['max'][k])-max(a['min'][k], b['min'][k]) for k in 'xy']
    if min(spans) < -EPS:
        return None
    return 'area-overlap' if min(spans) > EPS else 'boundary-touch'

def point_distance(p, box):
    return math.hypot(*(max(box['min'][a]-p[a], 0, p[a]-box['max'][a]) for a in 'xy'))

def transform_key(node):
    source = node.get('transform', node.get('source'))
    return node['context'], source['fileID']

def ref(cell):
    return {k: cell[k] for k in ('mapId', 'cell', 'roomId', 'activeTerrainCandidate')}

def dump(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2, allow_nan=False)+'\n', encoding='utf-8')

idx = read('tilemap-instance-catalog.json')
mech = read('mechanism-source-catalog.json')
other = read('mushroom-secret-wall-catalog.json')
regions = read('camera-checkpoint-regions.json')
pickups = read('pickup-trigger-regions.json')
sources = {}
for catalog in (idx, mech, other, regions, pickups):
    for s in catalog['sources']:
        assert s['path'] not in sources or sources[s['path']] == s['sha256']
        sources[s['path']] = s['sha256']
for path, expected in sources.items():
    assert sha(OLD / path) == expected, path

rooms = {}
room_keys = {}
maps = {}
terrain = defaultdict(list)
for entry in idx['maps']:
    path = ROOT / entry['path']
    assert sha(path) == entry['sha256'], path
    data = json.loads(path.read_text(encoding='utf-8'))
    top = data['transformChain'][0]
    key = transform_key(top)
    room_id = top['context'] if '/' in top['context'] else top['context']+'/scene-root-'+key[1]
    room_keys[key] = room_id
    if room_id not in rooms:
        rooms[room_id] = {'id': room_id, 'levelId': data['levelId'], 'sourceName': top['name'],
                         'groupKind': 'source-room-block' if '/' in top['context'] else 'scene-root-grid',
                         'sourceRoot': top, 'gameplayRegionId': None, 'safeChallengeClassification': None,
                         'maps': [], 'objectIds': [], 'cameraIds': []}
    data['roomId'] = room_id
    maps[data['id']] = data
    solid = 'solid' in data['roleFromEnabledComponents']
    body = data.get('rigidbody')
    active = bool(data['activeInHierarchy'] and data['tilemapEnabled'] and
                  (not body or body['configuration'].get('m_Simulated', 1)))
    rooms[room_id]['maps'].append({**entry, 'solidConfigured': solid, 'activeTerrainCandidate': solid and active})
    if not solid:
        continue
    for cell in data['cells']:
        quad = cell['worldGridQuad']
        # The current serialized footprints are axis-aligned. Do not silently substitute a rotated polygon's AABB.
        for a, b in zip(quad, quad[1:]+quad[:1]):
            assert abs(a['x']-b['x']) < EPS or abs(a['y']-b['y']) < EPS, data['id']
        terrain[data['levelId']].append({'mapId': data['id'], 'roomId': room_id,
            'cell': cell['cell'], 'bounds': bounds(quad), 'activeTerrainCandidate': active})

def owner(chain):
    matches = [room_keys[transform_key(n)] for n in chain if transform_key(n) in room_keys]
    assert len(set(matches)) <= 1, matches
    return matches[0] if matches else None

objects = []
for catalog, items, category in [(mech, mech['mechanisms'], 'mechanism'),
                                (mech, mech['supportComponents'], 'support-component'),
                                (other, other['items'], 'mushroom-or-wall'),
                                (regions, [x for x in regions['regions'] if x['kind']=='checkpoint'], 'checkpoint')]:
    catalog_name = {id(mech): 'mechanism-source-catalog.json', id(other): 'mushroom-secret-wall-catalog.json',
                    id(regions): 'camera-checkpoint-regions.json'}[id(catalog)]
    for item in items:
        queries = []
        colliders = item.get('colliders', [c for c in item.get('components', []) if 'worldAabb' in c])
        for i, c in enumerate(colliders):
            if 'worldAabb' not in c:
                continue
            config = c.get('configuration', {})
            queries.append({'id': 'collider-'+str(i), 'worldAabb': c['worldAabb'],
                            'shapeType': c.get('type', 'CircleCollider2D' if 'worldRadius' in c else 'serialized-collider-aabb'),
                            'enabled': bool(c.get('enabled', config.get('m_Enabled', 1))),
                            'isTrigger': bool(c.get('isTrigger', config.get('m_IsTrigger', 0))),
                            'activeInHierarchy': c.get('activeInHierarchy', item['activeInHierarchy']),
                            'geometryScope': 'AABB broad phase; not exact collider shape'})
        associated_map = None
        if item['kind']=='secret-wall':
            component = next(c for c in item['components'] if c['unityClassId']==1839735485)
            associated_map = item['id'].rsplit('/', 1)[0]+'/tilemap-'+component['source']['fileID']
            tm = maps[associated_map]
            if tm['cells']:
                queries.append({'id': 'secret-grid-envelope', 'worldAabb': bounds([p for c in tm['cells'] for p in c['worldGridQuad']]),
                                'shapeType': 'tilemap-envelope', 'enabled': tm['tilemapEnabled'],
                                'activeInHierarchy': tm['activeInHierarchy'], 'isTrigger': True,
                                'geometryScope': 'Envelope includes holes; not generated trigger polygon'})
        objects.append({'id': item['id'], 'levelId': item['levelId'], 'kind': item['kind'], 'category': category,
                        'sourceName': item['name'], 'sourceCatalog': catalog_name, 'sourceObjectId': item['id'],
                        'roomId': owner(item['transformChain']), 'position': item.get('checkpointPosition', item['worldPosition']),
                        'activeInHierarchy': item['activeInHierarchy'], 'scriptEnabled': item.get('scriptEnabled'),
                        'queries': queries, 'associatedTilemapId': associated_map,
                        'supportComponentIds': item.get('supportComponentIds', []),
                        'resetRuleId': item.get('resetRuleId'), 'migrationResetPolicy': item.get('migrationResetPolicy')})
for item in pickups['pickups']:
    room_id = item['levelId']+'/'+item['sourceRegion']['parentInstance']
    assert room_id in rooms
    t = item['trigger']
    # All eleven source pickup parent chains and root colliders were independently resolved earlier.
    objects.append({'id': item['pickupId'], 'levelId': item['levelId'], 'kind': 'sticker-pickup', 'category': 'pickup',
                    'sourceName': item['pickupId'], 'sourceCatalog': 'pickup-trigger-regions.json', 'sourceObjectId': item['pickupId'],
                    'roomId': room_id, 'position': item['rootPosition'], 'activeInHierarchy': None,
                    'activeStatusNote': 'Pickup catalog does not establish hierarchy activation; do not assume active.',
                    'queries': [{'id': 'pickup-trigger', 'worldAabb': t['worldAabb'], 'shapeType': 'BoxCollider2D',
                                 'enabled': bool(t['flags']['m_Enabled']), 'isTrigger': bool(t['flags']['m_IsTrigger']),
                                 'geometryScope': 'Previously resolved box AABB'}]})
for camera in (x for x in regions['regions'] if x['kind']=='camera'):
    room_id = owner(camera['transformChain'])
    assert room_id in rooms
    rooms[room_id]['cameraIds'].append(camera['id'])

assert len({x['id'] for x in objects}) == len(objects)
unassigned = []
for obj in objects:
    if obj['roomId']:
        rooms[obj['roomId']]['objectIds'].append(obj['id'])
    else:
        unassigned.append(obj['id'])
    candidates = terrain[obj['levelId']]
    active = [c for c in candidates if c['activeTerrainCandidate']]
    if active:
        nearest = min(point_distance(obj['position'], c['bounds']) for c in active)
        obj['nearestActiveGrid'] = {'distanceFromReferencePoint': nearest,
            'cells': [ref(c) for c in active if abs(point_distance(obj['position'], c['bounds'])-nearest)<EPS],
            'meaning': 'Distance to grid footprint union, not walkability or player-body clearance'}
    for query in obj['queries']:
        matches = []
        for c in candidates:
            relation = contact(query['worldAabb'], c['bounds'])
            if relation:
                matches.append({**ref(c), 'relation': relation, 'sameSourceRoom': c['roomId']==obj['roomId']})
        query['gridRelations'] = matches
    if obj['kind']=='checkpoint':
        p = obj['position']
        below = [c for c in active if c['bounds']['min']['x']-EPS <= p['x'] <= c['bounds']['max']['x']+EPS
                 and c['bounds']['max']['y'] <= p['y']+EPS]
        gap = min((p['y']-c['bounds']['max']['y'] for c in below), default=None)
        obj['gridDirectlyBelowReferencePoint'] = {'verticalGap': gap,
            'cells': [ref(c) for c in below if abs(p['y']-c['bounds']['max']['y']-gap)<EPS] if gap is not None else [],
            'meaning': 'Vertical line at checkpoint reference X; no player dimensions or dynamic platforms considered'}

# Pickup/checkpoint and pickup/mechanism envelope contacts supplement grid relations without assigning ownership.
pickup_contacts = []
for p in (x for x in objects if x['kind']=='sticker-pickup'):
    for o in objects:
        if o['levelId']!=p['levelId'] or o['category'] not in ('mechanism', 'mushroom-or-wall', 'checkpoint'):
            continue
        for q in o['queries']:
            relation = contact(p['queries'][0]['worldAabb'], q['worldAabb'])
            if relation:
                pickup_contacts.append({'pickupId': p['id'], 'objectId': o['id'], 'queryId': q['id'], 'relation': relation,
                    'sameSourceRoom': p['roomId']==o['roomId'], 'otherEnabled': q['enabled'],
                    'otherActiveInHierarchy': o['activeInHierarchy'], 'geometryScope': q['geometryScope']})

by_id = {o['id']: o for o in objects}
for room in rooms.values():
    room['worldGridEnvelope'] = union([m['worldGridAabb'] for m in room['maps'] if m['worldGridAabb']])
    room['solidGridEnvelope'] = union([m['worldGridAabb'] for m in room['maps'] if m['solidConfigured'] and m['worldGridAabb']])
    room['counts'] = {'maps': len(room['maps']), 'cells': sum(m['cellCount'] for m in room['maps']),
                      'solidConfiguredCells': sum(m['cellCount'] for m in room['maps'] if m['solidConfigured']),
                      'activeSolidCandidateCells': sum(m['cellCount'] for m in room['maps'] if m['activeTerrainCandidate']),
                      'objectsByKind': dict(Counter(by_id[i]['kind'] for i in room['objectIds']))}
    room['rebuildChecklist'] = [
        {'step': 'root-and-grid', 'status': 'static-evidence-ready', 'runtimeVerified': False},
        {'step': 'visual-and-solid-layers-preserve-enabled-state', 'status': 'static-evidence-ready', 'runtimeVerified': False},
        {'step': 'regenerate-composite-and-compare-grid-boundaries', 'status': 'pending-Unity-reconstruction'},
        {'step': 'place-owned-objects-and-support-components-from-source-catalogs', 'status': 'static-placement-evidence-ready'},
        {'step': 'check-checkpoint-body-clearance-pickup-trigger-and-original-solution', 'status': 'pending-runtime'},
        {'step': 'assign-explicit-product-region-save-and-reset-policy', 'status': 'pending-S4-S7'}]

for path, expected in sources.items():
    assert sha(OLD / path)==expected, 'Source drift: '+path
for path, expected in INPUTS.items():
    assert sha(ROOT / path)==expected, 'Input drift: '+path
summary = {'groups': len(rooms), 'sourceRooms': sum(r['groupKind']=='source-room-block' for r in rooms.values()),
           'sceneRootGroups': sum(r['groupKind']=='scene-root-grid' for r in rooms.values()),
           'maps': len(maps), 'cells': sum(d['cellCount'] for d in maps.values()),
           'objects': len(objects), 'objectsByKind': dict(Counter(o['kind'] for o in objects)),
           'unassignedObjects': unassigned, 'sourceHashes': len(sources),
           'solidConfiguredCells': sum(len(c) for c in terrain.values()),
           'activeSolidCandidateCells': sum(c['activeTerrainCandidate'] for cc in terrain.values() for c in cc),
           'objectsWithActiveGridAreaOverlap': sum(any(r['activeTerrainCandidate'] and r['relation']=='area-overlap' for q in o['queries'] for r in q['gridRelations']) for o in objects),
           'objectsWithCrossRoomGridContact': sum(any(not r['sameSourceRoom'] for q in o['queries'] for r in q['gridRelations']) for o in objects)}
result = {'schemaVersion': 1, 'scope': 'Static reconstruction checklist. Source parent blocks are not product regions or safe zones. Grid footprints and collider AABBs are not generated collision geometry. S2 remains gated.',
          'summary': summary, 'rooms': list(rooms.values()), 'objects': objects, 'pickupObjectContacts': pickup_contacts,
          'inputs': [{'path': p, 'sha256': h} for p,h in INPUTS.items()],
          'sources': [{'path': p, 'sha256': h} for p,h in sorted(sources.items())]}
dump(BASE/'room-reconstruction-catalog.json', result)
dump(ROOT/'docs/implementation/evidence/room-reconstruction-audit.json', {'summary': summary, 'pickupObjectContacts': pickup_contacts,
     'catalogSha256': sha(BASE/'room-reconstruction-catalog.json')})
lines = ['# 分房间静态重建清单', '', '房间来自父级所有权；排序仅供索引，不是原路线顺序。世界范围不是安全区或碰撞多边形。', '',
         '| 来源组 | 名称 | 图/格 | 实体配置格/启用候选格 | 检查点 | 贴纸 | 主机关（含蘑菇） |',
         '| --- | --- | ---: | ---: | ---: | ---: | ---: |']
for r in rooms.values():
    c=r['counts'];k=c['objectsByKind'];n=sum(k.get(t,0) for t in ['wind-machine','cloud','dandelion','collapsing-platform','directional-mushroom'])
    lines.append(f"| {r['id']} | {r['sourceName']} | {c['maps']}/{c['cells']} | {c['solidConfiguredCells']}/{c['activeSolidCandidateCells']} | {k.get('checkpoint',0)} | {k.get('sticker-pickup',0)} | {n} |")
lines += ['', '## 逐组重建对象与范围', '']
for r in rooms.values():
    lines += ['### '+r['id']+' — '+r['sourceName'], '',
              '- 世界格位包围范围：`'+json.dumps(r['worldGridEnvelope'],ensure_ascii=False)+'`',
              '- 实体配置格位包围范围：`'+json.dumps(r['solidGridEnvelope'],ensure_ascii=False)+'`',
              '- 相机来源对象：'+(', '.join(r['cameraIds']) or '无'),
              '- 步骤：重建根/Grid → 分视觉/实体/触发层并保留禁用状态 → Unity 生成 Composite → 放置下列对象并接回辅助组件 → 核验检查点/拾取/原解法 → 明确区域与保存规则。当前均未运行签收。', '']
    for oid in r['objectIds']:
        o=by_id[oid];count=Counter(x['relation'] for q in o['queries'] for x in q['gridRelations'] if x['activeTerrainCandidate'])
        nearest=o.get('nearestActiveGrid',{}).get('distanceFromReferencePoint')
        lines.append(f"- `{oid}` ({o['kind']})：位置 {o['position']}；查询-格配对面积交叠 {count['area-overlap']}、边界接触 {count['boundary-touch']}；参考点最近格距 {None if nearest is None else round(nearest,6)}。")
    lines.append('')
(ROOT/'docs/implementation/evidence/room-reconstruction-checklist.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False))
