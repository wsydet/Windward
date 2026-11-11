from pathlib import Path
import json,copy,hashlib,collections
from PIL import Image
R=Path.cwd();E=R/'docs/implementation/evidence/rest-preview-20261106';L=R/'docs/implementation/evidence/dandelionbounce-left-seam-preview-20261106';RID='forest/572031565';room='wwr-forest-d25d19083cfa2aee'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
rest=read(E/'candidate-target-world.json');old=read(E/'original-native.json');dand=read(E/'DandelionBounce-paired-native.json')
def box(c):
 v=c['vertices'];return tuple(round(a,6) for a in (min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)))
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
ground=next(m for m in rest['maps'] if m['name']=='Ground');coll=next(m for m in rest['maps'] if m['name']=='Collsion');platform=next(m for m in rest['maps'] if m['name']=='Platform')
assert sorted(box(c) for c in ground['cells'])==sorted(box(c) for c in coll['cells'])
bs=[box(c) for c in coll['cells']];assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
db=[box(c) for m in dand['maps'] if m.get('name')=='Collsion' for c in m['cells']];allbs=bs+db
assert not [b for b in allbs if overlap(b,[216,102,220,105.5])]
assert not [box(c) for c in platform['cells'] if overlap(box(c),[216,103.5,218,106.5])]
assert sorted(box(c) for c in platform['cells'] if box(c)[1]<107)==[(218,104.5,219,105.5),(219,104.5,220,105.5)]
clear=[]
for x,foot in [(217,102),(217,103.5),(217,105),(219,105.5),(220.5,106.5),(222,106.5),(224.5,109.5)]:
 body=[x-.5,foot+.001,x+.5,foot+1.75];assert not [b for b in allbs if overlap(b,body)],(x,foot)
 clear.append(dict(centerX=x,feetY=foot,width=1,height=1.75,clear=True))
for name in ['Secret']:
 a=next(m for m in old['maps'] if m['id'].startswith(RID+'/') and m['name']==name);b=next(m for m in rest['maps'] if m['name']==name)
 assert len(a['cells'])==len(b['cells'])==88
 for c,q in zip(a['cells'],b['cells']):assert tuple(round(v+t,6) for v,t in zip(box(c),(11,9.75,11,9.75)))==box(q)
originalsprites=[s for s in old['sprites'] if s['name'].startswith('LevelChip-Rest/')]
shiftedsprites=copy.deepcopy(originalsprites)
for s in shiftedsprites:
 for v in s['vertices']:v[0]+=11;v[1]+=9.75
assert shiftedsprites==rest['sprites']
for n,h in read(L/'approval.json')['files'].items():assert sha(L/n)==h,n
assert dand==read(L/'DandelionBounce-candidate-native.json')
protected=read(E/'protected-before.json')
for p,h in protected.items():assert sha(R/p)==h,p
refs={}
data=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'
for name in ['mechanisms','pickups']:
 d=read(data/(name+'.json'));refs[name]=[v for v in d.get('items',[]) if v.get('roomId')==room]
for v in refs['mechanisms']:assert v.get('globalObjectId') and v.get('sourceBehaviorSha256')
refs['instructions']='Retain original object/component/global IDs, linked references and behavior hashes; only apply approved room transform + candidate visual range. No object creation, no save performed.'
write('preserved-current-identities.json',refs)
for name in ['comparison.png','seam-comparison.png','seam-annotated.png','hidden-wall-revealed.png']:
 with Image.open(E/name) as im:im.verify()
pending=read(E/'candidate-mapping.json')['pending'];unmappedtrees=[dict(map=m['name'],id=c['id'],sprite=c['sprite'],texture=c['texture'],uv=c['uv']) for m in rest['maps'] if m['name'] in ['tree','tree1'] for c in m['cells']]
write('remaining-original-detail-references.json',dict(ruleAndDetailFallbacks=pending,sharedTreeSlices=unmappedtrees,note='Original pixels retained to preserve tree and assembled decoration. These details need canonical whole-object/crop mapping before batch adoption; not discarded or falsely replaced by a 29-shape approximation.'))
checks=dict(passed=True,scope='local static geometry/reference checks; no physics Play test',restBodyCells=len(bs),bodyAndCollisionRectsEqual=True,bodyDuplicateOverlaps=0,shaft=[216,220],pairedAnchor=[218,103.5],returnGap=[216,218],platform=[218,220],clearanceSamples=clear,originalSecretCellsPreserved=88,groundDecorWithoutCollision=16,currentMechanismIdentities=len(refs['mechanisms']),sourceSpritesPreserved=True,approvedLeftFilesUnchanged=True,entireDandelionCandidateUnchanged=True,protectedFilesUnchanged=len(protected),remainingOldDetailSlices=len(pending)+len(unmappedtrees),unityWritten=False,webWritten=False,playTested=False)
write('checks.json',checks)
print(json.dumps(checks,ensure_ascii=False))
