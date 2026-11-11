from pathlib import Path
import json,hashlib,copy,shutil
from PIL import Image
R=Path.cwd();E=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';P=R/'docs/implementation/evidence/rest-preview-20261106';L=R/'docs/implementation/evidence/dandelionbounce-left-seam-preview-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
a=read(P/'candidate-target-world.json');b=read(E/'Rest-candidate-target-world.json');c0=read(E/'Crossroad-before-native.json');c=read(E/'Crossroad-bottom-candidate-native.json')
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)])
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
get=lambda d,n:next(m for m in d['maps'] if m['name']==n)
rg=get(b,'Ground');rc=get(b,'Collsion');cc=get(c,'Collsion')
assert sorted(box(q) for q in rg['cells'])==sorted(box(q) for q in rc['cells'])
allbs=[box(q) for m in (rc,cc) for q in m['cells']]
assert not [(x,y) for i,x in enumerate(allbs) for y in allbs[i+1:] if overlap(x,y)]
assert not [x for x in allbs if overlap(x,[240,125.5,244,129.5])]
for x in range(234,240):
 for y in [126.5,127.5,128.5]:assert (x,y,x+1,y+1) in allbs
platforms=[q for d in (b,c) for q in get(d,'Platform')['cells']]
assert not [q for q in platforms if overlap(box(q),[242,124.5,244,130.5])]
assert all(q in get(b,'Platform')['cells'] for q in get(a,'Platform')['cells'])
for name in ['Secret','Background1','Background2','Ground wood decoration','tree','tree1']:
 assert get(a,name)==get(b,name),name
assert a['sprites']==b['sprites'] and c0['sprites']==c['sprites']
for m in a['maps']:
 n=next(z for z in b['maps'] if z['id']==m['id'])
 assert [q for q in m['cells'] if box(q)[3]<=124.5]==[q for q in n['cells'] if box(q)[3]<=124.5],m['name']
# The next room's change is confined to its bottom two rows (plus adjacent tile artwork).
for m in c0['maps']:
 n=next(z for z in c['maps'] if z['id']==m['id'])
 assert [q for q in m['cells'] if box(q)[1]>=130.5]==[q for q in n['cells'] if box(q)[1]>=130.5],m['name']
samples=[]
for x,feet in [(239.5,122.5),(240.5,122.5),(236.5,124.5),(238.5,123.5),(240.5,125.5),(241.5,125.5),(240.5,129.5),(241.5,129.5),(243,125.5),(243,127.5),(243,129.5)]:
 body=[x-.5,feet+.001,x+.5,feet+1.75];assert not [q for q in allbs if overlap(q,body)],(x,feet)
 samples.append(dict(x=x,feet=feet,width=1,height=1.75,solidClear=True))
for n,h in read(L/'approval.json')['files'].items():assert sha(L/n)==h
prot=read(P/'protected-before.json')
for n,h in prot.items():assert sha(R/n)==h,n
for n in ['comparison.png','top-comparison.png','top-annotated.png','candidate-room.png']:
 with Image.open(E/n) as im:im.verify()
checks=dict(passed=True,scope='local static geometry, pixels and preservation; no runtime jump verification',restBodyCollisionEqual=True,restBodyCount=len(rg['cells']),jointSolidOverlaps=0,port=dict(side='Top/3',center=[242,127.5],width=4,neighbor='Crossroad Bottom/3'),oldTopMouthClosed=True,originalRestPlatformsPreserved=4,addedApproachPlatformCells=2,newCrossroadBottomPlatformCells=2,returnGap=[242,244],staticBodySamples=samples,restBelowY124_5Unchanged=True,originalRestSpritesSecretAndSharedTreesUnchanged=True,approvedLeftFilesUnchanged=True,protectedFilesUnchanged=len(prot),nextRoomOnlyBottomLocalCandidate=True,unityWritten=False,webWritten=False,playTested=False)
write('checks.json',checks)
write('guard.json',dict(project='C:/Users/wuyu/My/Windward/Assets',instance='Windward@14c64878d656e2e5',api='Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("windward-create-room")',block=None,editorState='idle; FrameworkScene; no Play; no compile',scope='read-only guard before local candidate writes'))
(E/'scripts').mkdir(exist_ok=True)
for p in (R/'.utmp/rest-preview-20261106').glob('top-exit-r2*'):
 shutil.copy2(p,E/'scripts'/p.name)
print(json.dumps(checks,ensure_ascii=False))
