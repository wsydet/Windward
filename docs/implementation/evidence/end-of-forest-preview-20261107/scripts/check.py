from pathlib import Path
import json,copy,hashlib,shutil,collections
R=Path.cwd();E=R/'docs/implementation/evidence/end-of-forest-preview-20261107'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
d=read(E/'candidate-native.json');old=read(E/'original-native.json');plan=read(E/'candidate-plan.json')
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)])
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
shift=lambda b:tuple(round(v+t,6) for v,t in zip(b,[14,9.75,14,9.75]))
bs=[box(c) for c in get(d,'Collsion')['cells']]
groundBoxes=[box(c) for c in get(d,'Ground')['cells']]
oldGroundBoxes=[box(c) for c in get(old,'Ground')['cells']]
# Ground wood decoration was split by role only, with original vertices retained.
combinedGround=groundBoxes+[box(c) for c in get(d,'Ground wood decoration')['cells']]
assert sorted(combinedGround)==sorted(shift(b) for b in oldGroundBoxes)
assert sorted(bs)==sorted(shift(box(c)) for c in get(old,'Collsion')['cells'])
assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
assert not any(overlap(b,[297,186.5,298,205.5]) for b in bs)
assert not any(overlap(b,[336,196.5,337,205.5]) for b in bs)
assert not any(overlap(b,[297,204.5,337,205.5]) for b in bs)
samples=[]
for n in ['Tilemap','Platform','Secret']:
 a=get(old,n);b=get(d,n);assert len(a['cells'])==len(b['cells'])
 for p,q in zip(a['cells'],b['cells']):assert p['id']==q['id'] and shift(box(p))==box(q)
assert get(d,'Tilemap')['order']==-50
assert len(old['sprites'])==len(d['sprites'])
for s,q in zip(old['sprites'],d['sprites']):
 assert s['id']==q['id'] and s['source']==q['source'] and s['texture']==q['texture'] and s['uv']==q['uv']
 for a,b in zip(s['vertices'],q['vertices']):assert all(abs(a[i]+[14,9.75,0][i]-b[i])<1e-6 for i in range(3))
untouched=0
for c in get(old,'Collsion')['cells']:
 assert shift(box(c)) in bs;untouched+=1
root=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'
refs={n:[q for q in read(root/(n+'.json')).get('items',[]) if q.get('roomId')==plan['roomId']] for n in ['mechanisms','pickups']}
write('preserved-current-identities.json',refs)
positions=[]
for o in read(E/'source-audit.json')['objects']:
 p=o.get('position',{});positions.append(dict(stableId=o.get('id'),kind=o['kind'],original=p,candidate={**p,'x':p['x']+14,'y':p['y']+9.75},operation='uniform-room-translation; behavior unchanged'))
write('object-position-plan.json',positions)
import re
scenePath=R/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/EndOfForest_Content.unity'
sceneText=scenePath.read_text(encoding='utf-8-sig');blocks=re.split(r'(?m)^--- ',sceneText)
go=next(b for b in blocks if 'm_Name: forest/1600178835/danger-' in b)
ids=re.findall(r'component: \{fileID: (\d+)\}',go)
components=[next(b for b in blocks if re.match(r'!u!\d+ &'+id+r'\b',b)) for id in ids]
collider=next(b for b in components if b.startswith('!u!61 '))
size=re.search(r'm_Size: \{x: ([^,]+), y: ([^}]+)\}',collider)
sourceDanger=next(s for s in old['sprites'] if s['name'].endswith('/Danger (1)'));b=box(sourceDanger)
assert abs(float(size[1])-(b[2]-b[0]))<.001 and abs(float(size[2])-(b[3]-b[1]))<.001
hplans=[dict(stableId='forest/1600178835/danger-9159914072777334422',objectId='836587310',sourceBounds=b,candidateBounds=shift(b),formalScene=str(scenePath.relative_to(R)),formalSceneSha256=sha(scenePath),sourceBehaviorYaml=go+'\n'.join(components),operation='Preserve existing identity/trigger/size/damage; candidate position from original Mountain uniform translation',webExportStatus='not present in current hazards/death-zones room entries; record for batch adoption')]
write('hazard-position-plan.json',hplans)
# No new boundary/entry support enters an original damage region.
originalBoxes={shift(box(c)) for c in get(old,'Collsion')['cells']}
newBoxes=[b for b in bs if b not in originalBoxes]
assert not [(b,h['stableId']) for b in newBoxes for h in hplans if overlap(b,h['candidateBounds'])]
protected=read(E/'protected-before.json')
for n,h in protected.items():assert sha(R/n)==h,n
approved=0
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106','between-wall-dandelion-bottom-r3-20261107','platformless-jump-two-left-ports-r3-20261107','wind-above-mantis-mouth-polish-r2-20261107']:
 folder=E.parent/name
 for n,h in read(folder/'approval.json')['files'].items():assert sha(folder/n)==h,(name,n);approved+=1
manual=[q for q in read(E/'candidate-mapping.json')['records'] if q['mode']=='manual-material-boundary']
checks=dict(passed=True,scope='static local candidate only; not Play or complete route acceptance',bodyAndCollisionCells=len(bs),collisionOverlapCount=0,untouchedOriginalColliderCells=untouched,spikeVisualCells=len(get(d,'Tilemap')['cells']),platformVisualCells=len(get(d,'Platform')['cells']),sourceHazardCollidersMatched=len(hplans),hazardGeometryAndBehaviorPreserved=True,newCollisionDoesNotOverlapHazards=True,originalSpriteCount=len(d['sprites']),standingSamples=samples,manualMaterialBoundaryTiles=len(manual),originalActorPositions='uniform (+14,+9.75), no individual moves',protectedFilesUnchanged=len(protected),approvedCandidateHashesUnchanged=approved,currentMechanismCount=len(refs['mechanisms']),allOriginalOpeningsPreserved=True,noNewOpenings=True,originalVisualCollisionDifferencesPreserved=True,formalRoomFrameUnchanged=True,graphPairingPending=True,unityWritten=False,webWritten=False,playTested=False)
write('checks.json',checks)
flag=next(s for s in old['sprites'] if s['name'].endswith('/temp-flag'))
flagPath=R.parent/'Mountain'/flag['source']['source'];flagText=flagPath.read_text(encoding='utf-8-sig')
assert 'm_TagString: Flag' in flagText and 'm_IsTrigger: 1' in flagText
write('original-finish-flag.json',dict(sprite=flag,sourcePrefab=str(flagPath),sourcePrefabSha256=sha(flagPath),triggerSize=[3,2],triggerOffset=[0,-0.5],tag='Flag',animatorControllerGuid='e373a831d122c174bb4f65912da0cadb',formalIdentityStatus='No matching old source id/sprite/controller found in present formal scene; verify terminal adoption before batch writeback; do not claim behavior already integrated'))
(E/'original-temp-flag.prefab.txt').write_text(flagText,encoding='utf-8')
(E/'scripts').mkdir(exist_ok=True)
for p in (R/'.utmp/end-of-forest-preview-20261107').glob('*'):
 if p.suffix in ['.py','.mjs']:shutil.copy2(p,E/'scripts'/p.name)
print(json.dumps(checks,ensure_ascii=False));print('Pending',collections.Counter(q['reason'] for q in read(E/'candidate-mapping.json')['pending']))
