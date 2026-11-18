"""Sync adopted collision/entry repairs into local editor metadata; no publication."""
from pathlib import Path
import json, hashlib, datetime

ROOT=Path.cwd()
OUT=ROOT/'docs/implementation/later-room-defects-20261116'
DATA=ROOT/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'
read=lambda p: json.loads(Path(p).read_text(encoding='utf-8-sig'))
sha=lambda p: hashlib.sha256(Path(p).read_bytes()).hexdigest()
dump=lambda x:json.dumps(x,ensure_ascii=False,separators=(',',':'))
digest=lambda x:hashlib.sha256(x.encode()).hexdigest()
plan=read(OUT/'repair-plan.json')
inventory={x['name']:x for x in read(OUT/'room-inventory.json')}
base=read(DATA/'unity-baseline.json')
changed={inventory[x['name']]['id']:x for x in plan}
receipt='docs/implementation/later-room-defects-20261116/README.md'
for rid,p in changed.items():
    room=base['rooms'][rid]
    room['unitySceneSha256Current']=sha(ROOT/p['scene'])
    room['unityRoomAssetSha256Current']=sha(ROOT/p['asset'])
    room['localCollisionRepairs20261116']=p['boxes']
    room['localEntryRepairs20261116']=p['points']
    room['localAdoptionReceipt']=receipt
    room['localAdoptionScope']='2026-11-16 visible-solid collision clipping and entry/recovery repair; local checks only, full route not certified'
    for point in p['points']:
        if point['kind']=='default':room['safeDefaultSpawn']=point['new']

# Preserve unrelated room snapshots and all native visual patch data exactly.
raw=(DATA/'unity-baseline.json').read_text(encoding='utf-8-sig')
decoder=json.JSONDecoder()
for rid in changed:
    token=json.dumps(rid)+':';start=raw.index(token)+len(token)
    _,end=decoder.raw_decode(raw,start)
    raw=raw[:start]+dump(base['rooms'][rid])+raw[end:]
(DATA/'unity-baseline.json').write_text(raw,encoding='utf-8')

cps={c['id']:c for c in read(OUT/'checkpoints-after.json')}
mechanisms=read(DATA/'mechanisms.json');count=0
for entry in mechanisms['items']:
    rid=entry['roomId']
    if rid not in changed:continue
    p=changed[rid];entry['sourceSceneSha256']=sha(ROOT/p['scene']);entry['localAdoptionReceipt']=receipt
    point=next((q for q in p['points'] if q['kind']=='checkpoint' and q['id']==entry.get('checkpointId')),None)
    if point is None:continue
    cp=cps[point['id']];entry['sourceBehaviorJson']=cp['json'];entry['sourceBehaviorSha256']=digest(cp['json'])
    entry['recoveryPosition']=cp['position']
    entry['recoveryMarker']=[cp['position'][0]-entry['sourceWorldPosition'][0]+entry['w']/2,entry['sourceWorldPosition'][1]-cp['position'][1]+entry['h']/2]
    for member in entry.get('sourceComponents',[]):
        if member['globalId']==entry['globalComponentId']:member['sha256']=entry['sourceBehaviorSha256']
    count+=1
assert count==3
(DATA/'mechanisms.json').write_text(dump(mechanisms),encoding='utf-8')
for filename in ['hazards.json','pickups.json','death-zones.json']:
    data=read(DATA/filename)
    values=data.get('items',data.get('rooms'))
    pairs=values.items() if isinstance(values,dict) else ((v['roomId'],v) for v in values)
    for rid,entry in pairs:
        if rid in changed:
            entry['sourceSceneSha256']=sha(ROOT/changed[rid]['scene'])
            entry['localAdoptionReceipt']=receipt
    (DATA/filename).write_text(dump(data),encoding='utf-8')

before=read(OUT/'backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json')
after=read(DATA/'unity-baseline.json')
assert all(before['rooms'][rid]==value for rid,value in after['rooms'].items() if rid not in changed)
assert all(before['rooms'][rid]['patch']==after['rooms'][rid]['patch'] for rid in changed)
assert all(before[k]==after[k] for k in before if k!='rooms')
(OUT/'local-data-sync-check.json').write_text(json.dumps({'affectedRooms':list(changed),'checkpoints':count,'unrelatedRoomsUnchanged':True,'allVisualPatchesUnchanged':True,'publication':False},indent=2),encoding='utf-8')
print('Synced metadata for',len(changed),'rooms and',count,'checkpoint behaviors; visuals unchanged.')
