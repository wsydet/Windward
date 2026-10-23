"""Independent global spawn-reference coverage and unchanged-checkpoint cross-check."""
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1];OLD=Path('C:/Users/wuyu/My/Mountain');BASE=ROOT/'Migration/Mountain'
def load(name):return json.loads((BASE/name).read_text(encoding='utf-8-sig'))
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
p=load('checkpoint-support-audit.json');idx=load('tilemap-instance-catalog.json')
old={o['id']:o for o in load('room-reconstruction-catalog.json')['objects']}
regions={c['id']:c for c in load('camera-checkpoint-regions.json')['regions']}
for s in p['sources']:assert sha(OLD/s['path'])==s['sha256'],s['path']
for s in p['inputs']:assert sha(ROOT/s['path'])==s['sha256'],s['path']
assert sha(ROOT/p['serializedBoxEvidence']['path'])==p['serializedBoxEvidence']['sha256']
all_platforms=[]
for entry in idx['maps']:
    assert sha(ROOT/entry['path'])==entry['sha256']
    data=json.loads((ROOT/entry['path']).read_text(encoding='utf-8'))
    config=data['effectiveConfiguration']
    for c in data['cells']:
        i=c['indices']['m_TileObjectToInstantiateIndex']
        if i==65535:continue
        pref=config['m_TileObjectToInstantiateArray'][i]['m_Data']
        if not pref.get('fileID'):continue
        assert pref['guid']=='68f00d58e3ade574786049a638e4ce6f'
        # Cross-check geometry only where a four-point query could depend on it.
        if entry['levelId']!='forest':continue
        w=data['worldMatrix'];mat=config['m_TileMatrixArray'][c['indices']['m_TileMatrixIndex']]['m_Data']
        assert all(abs(w[a][b]-int(a==b))<1e-7 for a in range(3) for b in range(3))
        assert all(mat[f'e{a}{b}']==int(a==b) for a in range(4) for b in range(4))
        anchor=c['worldAnchor'];box=p['platformPrefab']['box'];offset=box['m_Offset'];size=box['m_Size']
        all_platforms.append({'mapId':data['id'],'cell':c['cell'],'active':data['activeInHierarchy'],
                              'left':anchor['x']+offset['x']-size['x']/2,'right':anchor['x']+offset['x']+size['x']/2,
                              'top':anchor['y']+offset['y']+size['y']/2})
results=[]
for cp in p['checkpoints']:
    pos=cp['codeRespawnOrigin'];source=regions[cp['checkpointId']];prior=old[cp['checkpointId']]
    assert cp['triggerColliders']==source['colliders']
    assert cp['triggerTransformWorldPosition']==source['worldPosition']
    assert pos==source['checkpointPosition']==prior['position']
    assert cp['preservedCrossRoomGridRelations']==[r for q in prior['queries'] for r in q['gridRelations'] if not r['sameSourceRoom']]
    below=[s for s in all_platforms if s['active'] and s['left']-1e-7<=pos['x']<=s['right']+1e-7 and s['top']<=pos['y']+cp['bodyFootOffset']]
    assert abs(max(s['top'] for s in below)-cp['predictedPlatformTopY'])<1e-7
    row=sorted((s['left'],s['right']) for s in all_platforms if s['active'] and abs(s['top']-cp['predictedPlatformTopY'])<1e-7)
    for body in cp['bodyVariants']:
        a=body['bodyAabbAtTeleport'];covered=a['min']['x']
        for left,right in row:
            if left<=covered+1e-7 and right>covered:covered=right
        assert covered>=a['max']['x']-1e-7,(cp['checkpointId'],body['facing'])
    assert not cp['serializedSolidBoxesCloserUnderOrigin']
    competing=[]
    for other in regions.values():
        if other['id']==cp['checkpointId'] or other['levelId']!='forest' or other['kind']!='checkpoint' or not other['activeInHierarchy']:continue
        for c in other['colliders']:
            if c['enabled'] and all(c['worldAabb']['min'][a]<=pos[a]<=c['worldAabb']['max'][a] for a in 'xy'):
                competing.append(other['id'])
    results.append({'checkpointId':cp['checkpointId'],'triggerAndOriginUnchanged':True,'crossRoomQueriesPreserved':True,
                    'allForestSpawnCellsChecked':len(all_platforms),'closestGeneratedTopMatches':True,
                    'bothSourceFacingFootprintsCovered':True,'otherCheckpointBoxesContainingOrigin':competing,'runtimeVerified':False})
report={'scope':'Static source consistency and global reference coverage. Landing unverified in Unity.',
        'checks':results,'verifiedSourceHashes':len(p['sources']),'verifiedTilemapHashes':len(idx['maps']),
        'catalogSha256':sha(BASE/'checkpoint-support-audit.json')}
(ROOT/'docs/implementation/evidence/checkpoint-support-integrity.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(report))
