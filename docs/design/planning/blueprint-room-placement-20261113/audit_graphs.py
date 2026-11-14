"""Read current graph YAML without Unity. Does not execute C# validation or inspect physics."""
import collections
import hashlib
import json
from pathlib import Path
import yaml

ROOT = Path(__file__).resolve().parents[4]
SIDES = ['Top', 'Bottom', 'Left', 'Right']


def read(path):
    text = path.read_text(encoding='utf-8-sig')
    body = '\n'.join(line for line in text.splitlines() if not line.startswith(('%', '---')))
    return yaml.safe_load(body)['MonoBehaviour']


def anchor(room, key):
    b = room['_connectionBoundary']
    opening = next((o for o in room.get('_openings', []) if o['id'] == key), None)
    if opening:
        p = opening
        count = p['slotCount']
        slot = p['firstSlot']
    else:
        side, slot = key.split('/')
        slot = int(slot)
        p = next(p for p in room['_ports'] if p['side'] == SIDES.index(side) and p['slot'] == slot)
        if not p['enabled']:
            raise ValueError('disabled endpoint: ' + key)
        count = 1
    side = p['side']
    version = p.get('geometryVersion', 0) or room['_puzzleGeometryVersion']
    if opening and (version == -1 or p.get('dedicated')):
        center = (p['min'] + p['max']) / 2
    else:
        if version not in (6, 7):
            raise ValueError('unsupported geometry in this limited audit: ' + str(version))
        horizontal = side < 2
        per_unit = 5 if horizontal else 3
        length = 8 if horizontal else 7
        def pos(index, end):
            return index // per_unit * (42 if horizontal else 24) + (1 if horizontal else 1) + (index % per_unit + end) * length
        center = (pos(slot, 0) + pos(slot + count - 1, 1)) / 2
        center = b['x'] + center if horizontal else b['y'] + b['height'] - center
    a = [(center, b['y'] + b['height']), (center, b['y']), (b['x'], center), (b['x'] + b['width'], center)][side]
    return p, a


def audit(path, by_guid):
    graph = read(path)
    rooms = [by_guid[n['room']['guid']] for n in graph['nodes']]
    by_id = {r['_roomId']: r for r in rooms}
    edges = graph['connections']
    issues, pairs, used, adj = [], collections.Counter(), set(), collections.defaultdict(list)
    max_anchor_error = 0
    for e in edges:
        a, b = e['fromRoom'], e['toRoom']
        try:
            ap, aa = anchor(by_id[a], e['fromPort'])
            bp, ba = anchor(by_id[b], e['toPort'])
            error = sum((aa[i] - ba[i]) ** 2 for i in (0, 1)) ** .5
            max_anchor_error = max(max_anchor_error, error)
            if error > .01:
                issues.append({'edge': e, 'anchorError': error})
            if (ap['side'], bp['side']) not in ((0, 1), (1, 0), (2, 3), (3, 2)):
                issues.append({'edge': e, 'problem': 'non-opposite sides'})
            if not ap['exit'] or not bp['entrance'] or e['bidirectional'] and (not bp['exit'] or not ap['entrance']):
                issues.append({'edge': e, 'problem': 'direction'})
        except (KeyError, ValueError, StopIteration) as exc:
            issues.append({'edge': e, 'problem': str(exc) or 'missing endpoint'})
        for endpoint in ((a, e['fromPort']), (b, e['toPort'])):
            if endpoint in used:
                issues.append({'endpoint': endpoint, 'problem': 'occupied twice'})
            used.add(endpoint)
        pairs[tuple(sorted((a, b)))] += 1
        adj[a].append(b)
        adj[b].append(a)
    visited, components = set(), 0
    for room in by_id:
        if room in visited:
            continue
        components += 1
        queue = [room]
        while queue:
            current = queue.pop()
            if current in visited:
                continue
            visited.add(current)
            queue.extend(adj[current])
    overlaps = []
    for i, a in enumerate(rooms):
        for b in rooms[i + 1:]:
            x, y = a['_connectionBoundary'], b['_connectionBoundary']
            if min(x['x'] + x['width'], y['x'] + y['width']) - max(x['x'], y['x']) > .01 and min(x['y'] + x['height'], y['y'] + y['height']) - max(x['y'], y['y']) > .01:
                overlaps.append([a['_roomId'], b['_roomId']])
    return {'graph': str(path.relative_to(ROOT)).replace('\\', '/'), 'nodes': len(rooms), 'edges': len(edges),
            'components': components, 'independentCyclesIncludingParallelEdges': len(edges) - len(rooms) + components,
            'parallelRoomPairs': [{'rooms': pair, 'edges': count} for pair, count in pairs.items() if count > 1],
            'maxAuthoredAnchorError': max_anchor_error, 'issues': issues, 'authoredBoundaryOverlaps': overlaps,
            'inputSha256': {str(p.relative_to(ROOT)).replace('\\', '/'): hashlib.sha256(p.read_bytes()).hexdigest() for p in [path] + [Path(r['_auditPath']) for r in rooms]}}


if __name__ == '__main__':
    level_root = ROOT / 'Assets/Game/Levels/Windward'
    by_guid = {}
    for path in level_root.rglob('*.asset'):
        meta = path.with_suffix('.asset.meta')
        if not meta.exists() or '_roomId:' not in path.read_text(encoding='utf-8-sig'):
            continue
        guid = next(line.split(': ', 1)[1] for line in meta.read_text().splitlines() if line.startswith('guid: '))
        room = read(path)
        room['_auditPath'] = str(path)
        by_guid[guid] = room
    report = {'scope': 'Static YAML reference, direction, occupancy, v6/v7 or explicit-opening authored-anchor and outer-boundary check only; not Unity Graph.Validate, ability reachability, physical passage, or intended-route acceptance.',
              'graphs': [audit(path, by_guid) for path in sorted(level_root.rglob('*_Graph.asset'))]}
    out = Path(__file__).with_name('graph-audit.json')
    out.write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    for graph in report['graphs']:
        print({k: v for k, v in graph.items() if k not in ('inputSha256', 'parallelRoomPairs')})
