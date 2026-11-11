from pathlib import Path
import json,hashlib,copy,shutil
from PIL import Image
R=Path.cwd();P=R/'docs/implementation/evidence/crossroad-preview-20261106';E=R/'docs/implementation/evidence/crossroad-mouth-polish-20261107'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
a=read(P/'candidate-native.json');b=read(E/'candidate-native.json');get=lambda d,n:next(m for m in d['maps'] if m['name']==n)
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in (min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)))
def cover(m):
 cells=set();area=0
 for c in m['cells']:
  x,y,X,Y=[round(v*10) for v in box(c)];area+=(X-x)*(Y-y);cells.update((i,j) for i in range(x,X) for j in range(y,Y))
 assert len(cells)==area,'overlapping visual body fragments'
 return cells
assert cover(get(a,'Ground'))==cover(get(b,'Ground'))==cover(get(b,'Collsion'))
for m in a['maps']:
 if m['name'] not in ['Ground','Grass']:assert m==next(q for q in b['maps'] if q['id']==m['id']),m['id']
assert a['sprites']==b['sprites']
assert read(P/'candidate-plan.json')['ports']==read(E/'candidate-plan.json')['ports']
ports=read(E/'candidate-plan.json')['ports'][1:]
def within(c,p):
 x,y,X,Y=box(c);u,v,U,V=p['changedRegion'];return x>=u and y>=v and X<=U and Y<=V
for name in ['Ground','Grass']:
 old=[c for c in get(a,name)['cells'] if not any(within(c,p) for p in ports)]
 new=[c for c in get(b,name)['cells'] if not any(within(c,p) for p in ports)]
 assert old==new,name
for folder in ['rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106']:
 p=R/'docs/implementation/evidence'/folder
 for n,h in read(p/'approval.json')['files'].items():assert sha(p/n)==h,(folder,n)
protected=read(P/'protected-before.json')
for n,h in protected.items():assert sha(R/n)==h,n
for n in ['comparison.png','mouths-before-after.png','candidate-full-frame.png']:
 with Image.open(E/n) as im:im.verify()
newAssets=set(c['texture'] for m in b['maps'] for c in m['cells'])-set(c['texture'] for m in a['maps'] for c in m['cells'])
assert all('ArtAtlases' in p and Path(p).exists() for p in newAssets)
write('checks.json',dict(passed=True,scope='local art-only native-pixel geometry and reference preservation',bodyCoverageUnchangedAtNativePixelResolution=True,collisionMapByteIdentical=True,platformMapByteIdentical=True,portDefinitionsByteIdentical=True,allOriginalSpritesByteIdentical=True,hiddenWallAndBackgroundMapsByteIdentical=True,outsideSixChangedRegionsUnchanged=True,approvedSeamsUnchanged=True,protectedFilesUnchanged=len(protected),newRasterTextures=0,unityWritten=False,webWritten=False,playTested=False))
write('guard.json',dict(project='Windward@14c64878d656e2e5',block=None,source='execute_code GetTemplateSkillExecutionBlockReason windward-create-room returned success, null result',editor='idle, no Play, FrameworkScene',date='2026-11-07'))
(E/'scripts').mkdir(exist_ok=True)
for n in ['polish.py','polish-check.py']:shutil.copy2(R/'.utmp/crossroad-preview-20261106'/n,E/'scripts'/n)
print('PASS: native pixel body coverage, collision/platform/sprite/port identity, 1385 protected files, approved seams')
