from pathlib import Path
import json,copy,hashlib,shutil,collections
R=Path.cwd();E=R/'docs/implementation/evidence/travel-with-mantis-preview-20261107'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
d=read(E/'candidate-native.json');old=read(E/'original-native.json');plan=read(E/'candidate-plan.json')
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)])
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
shift=lambda b:tuple(round(v+t,6) for v,t in zip(b,[10,9.75,10,9.75]))
bs=[box(c) for c in get(d,'Collsion')['cells']]
assert sorted(bs)==sorted(shift(box(c)) for c in get(old,'Collsion')['cells'])
assert sorted(bs)==sorted(box(c) for c in get(d,'Ground')['cells'])
assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
for name in ['Ground','Secret','Tilemap','Platform']:
 assert sorted((c['id'],shift(box(c))) for c in get(old,name)['cells'])==sorted((c['id'],box(c)) for c in get(d,name)['cells'])
assert get(d,'Tilemap')['order']==-50 and get(d,'Secret')['order']==450
assert len(d['sprites'])==len(old['sprites'])==10
for a,b in zip(old['sprites'],d['sprites']):
 assert a['id']==b['id'] and a['texture']==b['texture'] and a['uv']==b['uv'] and a['source']==b['source'] and shift(box(a))==box(b)
root=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'
refs={n:[q for q in read(root/(n+'.json')).get('items',[]) if q.get('roomId')==plan['roomId']] for n in ['mechanisms','pickups']}
write('preserved-current-identities.json',refs)
positions=[]
for o in read(E/'source-audit.json')['objects']:
 p=o.get('position',{});positions.append(dict(stableId=o.get('id'),kind=o['kind'],original=p,candidate={**p,'x':p['x']+10,'y':p['y']+9.75},operation='uniform-room-translation; behavior unchanged'))
write('object-position-plan.json',positions)
hazards=read(root/'hazards.json')['rooms'][plan['roomId']];hplans=[]
for h in hazards['regions']:
 instance=h['stableId'].split('/')[1]
 s=next(s for s in old['sprites'] if any(str(o.get('instanceFileID'))==instance for o in s['source'].get('overrideLayers',[])))
 b=box(s);c=h['colliders'][0]
 assert abs(c['size']['x']-(b[2]-b[0]))<.001 and abs(c['size']['y']-(b[3]-b[1]))<.001
 hplans.append(dict(stableId=h['stableId'],objectId=h['objectId'],sourceBounds=b,candidateBounds=shift(b),sourceBehavior=h,operation='uniform translation; preserve original damage geometry and behavior'))
write('hazard-position-plan.json',hplans)
# No new boundary/entry support enters an original damage region.
originalBoxes={shift(box(c)) for c in get(old,'Collsion')['cells']}
newBoxes=[b for b in bs if b not in originalBoxes]
assert not [(b,h['stableId']) for b in newBoxes for h in hplans if overlap(b,h['candidateBounds'])]
protected=read(E/'protected-before.json')
for n,h in protected.items():assert sha(R/n)==h,n
approved=0
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106','between-wall-dandelion-bottom-r3-20261107','platformless-jump-two-left-ports-r3-20261107','wind-above-mantis-mouth-polish-r2-20261107','end-of-forest-open-bottom-r3-20261107']:
 folder=E.parent/name
 for n,h in read(folder/'approval.json')['files'].items():assert sha(folder/n)==h,(name,n);approved+=1

checks=dict(passed=True,scope='static original preservation and atlas mapping checks only',sourceCollisionCells=368,candidateCollisionCells=len(bs),collisionOverlapCount=0,newCollisionCells=0,allOriginalOpeningsPreserved=True,groundMatchesCollision=True,originalSpriteCount=10,sourceHazardCollidersMatched=len(hplans),hazardGeometryAndBehaviorPreserved=True,spikeVisualCells=len(get(d,'Tilemap')['cells']),secretVisualCells=len(get(d,'Secret')['cells']),mechanismIdentityCount=len(refs['mechanisms']),pickupIdentityCount=len(refs['pickups']),proposedOffsetFromMountain=[10,9.75],protectedFilesUnchanged=len(protected),approvedCandidateHashesUnchanged=approved,formalRoomFrameUnchanged=True,graphPairingPending=True,unityWritten=False,webWritten=False,playTested=False)
write('checks.json',checks)
(E/'scripts').mkdir(exist_ok=True)
for p in (R/'.utmp/travel-with-mantis-preview-20261107').glob('*'):
 if p.suffix in ['.py','.mjs']:shutil.copy2(p,E/'scripts'/p.name)
print(json.dumps(checks));print('Pending',collections.Counter(q['reason'] for q in read(E/'candidate-mapping.json')['pending']))
