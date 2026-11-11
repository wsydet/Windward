from pathlib import Path
import json,hashlib,copy,collections,shutil
R=Path.cwd();E=R/'docs/implementation/evidence/between-wall-dandelion-preview-20261107'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,o:(E/n).write_text(json.dumps(o,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
d=read(E/'candidate-native.json');old=read(E/'original-native.json');plan=read(E/'candidate-plan.json')
get=lambda d,n:next(m for m in d['maps'] if m['name']==n)
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)])
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
shift=lambda b:tuple(round(v+t,6) for v,t in zip(b,[13,9.75,13,9.75]))
g=get(d,'Ground');co=get(d,'Collsion');bs=[box(c) for c in co['cells']]
assert sorted(box(c) for c in g['cells'])==sorted(bs)
assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)],'collision overlap'
assert not [b for b in bs if overlap(b,[255,131,256,135])]
samples=[]
for x,f in [(255.5,131),(256.5,130.5),(257.5,130),(258.5,129.5)]:
 assert not [b for b in bs if overlap(b,[x-.49,f+.001,x+.49,f+1.75])],(x,f,'blocked')
 assert any(b[0]<=x<=b[2] and abs(b[3]-f)<1e-6 for b in bs),(x,f,'no support')
 samples.append(dict(x=x,floor=f,headroom=1.75,clear=True))
for n in ['Tilemap','Platform','Secret']:
 a=get(old,n);b=get(d,n);assert len(a['cells'])==len(b['cells'])
 for s,q in zip(a['cells'],b['cells']):
  assert s['id']==q['id'] and shift(box(s))==box(q),(n,s['id'])
assert get(d,'Tilemap')['order']==-50
for s,q in zip(old['sprites'],d['sprites']):
 assert s['id']==q['id'] and s['source']==q['source'] and s['texture']==q['texture'] and s['uv']==q['uv']
 assert shift(box(s))==box(q),s['name']
 # Includes rotated mushroom geometry; compare each vertex, not just its AABB.
 for a,b in zip(s['vertices'],q['vertices']):assert all(abs(a[i]+[13,9.75,0][i]-b[i])<1e-6 for i in range(3))
# Every old collider outside the explicit mouth region survives unchanged.
region=[255,128.5,258,136.5];untouched=0
for c in get(old,'Collsion')['cells']:
 b=shift(box(c))
 if not overlap(b,region):assert b in bs;untouched+=1
danger=next(s for s in d['sprites'] if s['name'].endswith('/Danger (1)'))
assert not any(overlap(b,box(danger)) for b in bs),'new floor overlaps original fall hazard'
protected=read(E/'protected-before.json')
for p,h in protected.items():assert sha(R/p)==h,p
approved=0
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106']:
 folder=E.parent/name
 for p,h in read(folder/'approval.json')['files'].items():assert sha(folder/p)==h,(name,p);approved+=1
root=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data';refs={}
for n in ['mechanisms','pickups']:
 refs[n]=[q for q in read(root/(n+'.json')).get('items',[]) if q.get('roomId')==plan['roomId']]
write('preserved-current-identities.json',refs)
hazards=read(root/'hazards.json')['rooms'][plan['roomId']]
hazardPlan=[]
for h in hazards['regions']:
 instance=h['stableId'].split('/')[1]
 s=next(s for s in old['sprites'] if any(str(o.get('instanceFileID'))==instance for o in s['source'].get('overrideLayers',[])))
 b=box(s);q=shift(b);c=h['colliders'][0]
 assert abs(c['size']['x']-(b[2]-b[0]))<.001 and abs(c['size']['y']-(b[3]-b[1]))<.001
 hazardPlan.append(dict(stableId=h['stableId'],objectId=h['objectId'],sourceBounds=b,candidateBounds=q,sourceBehavior=h,operation='uniform translation; preserve collider size/offset, trigger, damage, interval'))
write('hazard-position-plan.json',hazardPlan)
checks_hazard_count=len(hazardPlan)
objs=read(E/'source-audit.json')['objects'];positions=[]
for o in objs:
 p=o.get('position',{});positions.append(dict(stableId=o.get('id'),kind=o['kind'],original=p,candidate={**p,'x':p['x']+13,'y':p['y']+9.75},operation='uniform-room-translation; behavior unchanged'))
write('object-position-plan.json',positions)
checks=dict(passed=True,scope='local static candidate; no Unity write / Play verification',groundAndCollisionCells=len(bs),bodyCollisionEqual=True,collisionOverlapCount=0,untouchedOriginalColliderCells=untouched,spikeVisualCells=48,spikeGeometryPreserved=True,originalFallHazardPreserved=True,platformCells=6,spriteObjects=len(d['sprites']),sourceObjectPositions='uniform (+13,+9.75), no individual displacement',standingSamples=samples,protectedFilesUnchanged=len(protected),approvedCandidateHashesUnchanged=approved,currentMechanismCount=len(refs['mechanisms']),currentPickupCount=len(refs['pickups']),sidePhysicalOpening4=True,formalSideSlotContractUpdatePending=True,unityWritten=False,webWritten=False,playTested=False)
write('checks.json',checks)
checks['sourceHazardCollidersMatched']=checks_hazard_count
write('checks.json',checks)
(E/'scripts').mkdir(exist_ok=True)
for p in (R/'.utmp/between-wall-dandelion-preview-20261107').glob('*'):
 if p.suffix in ['.py','.mjs']:shutil.copy2(p,E/'scripts'/p.name)
print(json.dumps(checks,ensure_ascii=False))
print('pending',collections.Counter((q.get('reason'),Path(q.get('source','')).name) for q in read(E/'candidate-mapping.json')['pending']))
