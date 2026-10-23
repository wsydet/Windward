"""Cross-check partition and relationships against independent earlier migration inventories."""
import hashlib
import json
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT/'Migration/Mountain'

def read(name):
    return json.loads((BASE/name).read_text(encoding='utf-8-sig'))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

p = read('room-reconstruction-catalog.json')
idx = read('tilemap-instance-catalog.json')
mechanisms = read('mechanism-source-catalog.json')
prior = read('camera-checkpoint-regions.json')
objects = {o['id']: o for o in p['objects']}
partition = [m['id'] for r in p['rooms'] for m in r['maps']]
assert Counter(partition)==Counter(m['id'] for m in idx['maps'])
assert sum(r['counts']['cells'] for r in p['rooms'])==sum(v['cells'] for v in idx['counts'].values())
assert Counter(i for r in p['rooms'] for i in r['objectIds'])==Counter(objects.keys())
support = [i for m in mechanisms['mechanisms'] for i in m['supportComponentIds']]
assert Counter(support)==Counter(s['id'] for s in mechanisms['supportComponents'])
for m in mechanisms['mechanisms']:
    for sid in m['supportComponentIds']:
        assert objects[sid]['roomId']==objects[m['id']]['roomId'], (sid,m['id'])
old_pickup_checkpoint_pairs = {(p['pickupId'],r['regionId']) for p in prior['pickupRelations']
                               for r in p['relations'] if r['kind']=='checkpoint' and r['overlapsPickupBox']}
new_pickup_checkpoint_pairs = {(x['pickupId'],x['objectId']) for x in p['pickupObjectContacts']
                               if objects[x['objectId']]['kind']=='checkpoint'}
assert old_pickup_checkpoint_pairs==new_pickup_checkpoint_pairs
for item in p['inputs']:
    assert sha(ROOT/item['path'])==item['sha256'], item['path']
for r in p['rooms']:
    for m in r['maps']:
        assert sha(ROOT/m['path'])==m['sha256'], m['path']
for item in p['sources']:
    assert sha(Path('C:/Users/wuyu/My/Mountain')/item['path'])==item['sha256'], item['path']
for o in p['objects']:
    for q in o['queries']:
        for c in q['gridRelations']:
            assert c['mapId'] in partition
    assert o['roomId'] in {r['id'] for r in p['rooms']}
checks = {'scope':'Static cross-checks only. No Unity physics, reachability or S2 acceptance.',
          'tilemapPartition':len(partition), 'objectPartition':len(objects),
          'supportOwnershipChecks':len(support), 'priorPickupCheckpointRelationsMatch':True,
          'pickupCheckpointPairs':sorted(old_pickup_checkpoint_pairs),
          'verifiedInputCatalogHashes':len(p['inputs']), 'verifiedSourceHashes':len(p['sources']),
          'catalogSha256':sha(BASE/'room-reconstruction-catalog.json')}
(ROOT/'docs/implementation/evidence/room-reconstruction-integrity.json').write_text(json.dumps(checks,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(checks,ensure_ascii=False))
