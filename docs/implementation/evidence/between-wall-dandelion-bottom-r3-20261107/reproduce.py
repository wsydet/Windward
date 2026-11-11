from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,shutil
R=Path.cwd();P=R/'docs/implementation/evidence/between-wall-dandelion-bottom-r2-20261107';BASE=R/'docs/implementation/evidence/between-wall-dandelion-preview-20261107';E=R/'docs/implementation/evidence/between-wall-dandelion-bottom-r3-20261107';E.mkdir(exist_ok=True)
A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
before=read(P/'candidate-native.json');d=copy.deepcopy(before);plan=read(P/'candidate-plan.json')
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
g=get(d,'Ground');coll=get(d,'Collsion');ext=get(d,'Bottom body visual continuation')
cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');entries={e['id']:e for lib in cat['libraries'] if lib['id']=='forest1-29' for e in lib['entries']}
def box(c):
 v=c['vertices'];return [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)]
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
def skin(c,name):
 q=copy.deepcopy(c);e=entries[name];p=R/e['unitySprite'];iw,ih=Image.open(p).size;x,y,w,h=e['rectBottomLeft']
 q.update(texture=str(p),uv=[[x/iw,(y+h)/ih],[(x+w)/iw,(y+h)/ih],[x/iw,y/ih],[(x+w)/iw,y/ih]],sprite=e['targetSprite'],candidateEntry=name,candidateAtlasRect=e['rectBottomLeft']);return q
changes=[];added=[]
# This left recess is outside the original fall hazard, which starts at x263.
# Fill the whole recess as solid ground; remove the former horizontal bottom rim.
for i,c in enumerate(g['cells']):
 x,y,_,_=box(c)
 if 256<=x<=261 and y==124.5 or x==262 and y in [123.5,124.5]:
  q=skin(c,'forest2_52' if x==262 else 'forest2_0');g['cells'][i]=q
  changes.append(dict(id=c['id'],bounds=box(c),oldEntry=c.get('candidateEntry'),newEntry=q['candidateEntry']))
for x in range(256,263):
 for y in [122.5,123.5]:
  if any(box(c)==[x,y,x+1,y+1] for c in g['cells']):continue
  existing=next((c for c in ext['cells'] if box(c)==[x,y,x+1,y+1]),None)
  if existing:ext['cells'].remove(existing)
  q=skin(dict(id=f'between-r3-fill:{x}:{y}',cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),'forest2_52' if x==262 else 'forest2_0')
  g['cells'].append(q);added.append(q)
  c=copy.deepcopy(coll['cells'][0]);c.update(id=q['id']+':collision',cell=q['cell'],vertices=copy.deepcopy(q['vertices']));coll['cells'].append(c)
plan.update(version='r3',parentCandidate='../between-wall-dandelion-bottom-r2-20261107/candidate-native.json',leftBottomFill=dict(bounds=[256,122.5,263,124.5],addedSolidCells=len(added),removedFormerBottomRim=True,hazardUnchanged=True))
plan['bottomContinuation']['cells']=len(ext['cells']);plan['bottomContinuation']['reason']='Remaining visual continuation outside the r3 solid left recess; previous r2 count was 11'
write('candidate-native.json',d);write('candidate-plan.json',plan);write('changes.json',dict(retiled=changes,addedSolid=added))
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,frame,scale):
 data=copy.deepcopy(data)
 for m in data['maps']+data['sprites']:m['layerValue']=0
 for s in data['sprites']:
  if '/ReBirthArea' in s['name']:s['enabled']=False
 ns['S']=scale;return ns['render'](data,frame)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(n,title,a,b,labels):
 w,h=a.size;im=Image.new('RGB',(w*2+60,h+110),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,10),title,font=font(24),fill='#dbe7d4')
 for x,img,label in [(20,a,labels[0]),(w+40,b,labels[1])]:dr.text((x,48),label,font=font(18),fill='#b7d596');im.paste(img,(x,80))
 im.save(E/n)
board('left-bottom-before-after.png','左下空洞填满 · 主体连续向下延伸',render(before,[255,122.5,12,9],40),render(d,[255,122.5,12,9],40),['r2：底部仍留空洞','r3：填满空洞，去掉中间底边'])
new=render(d,plan['gameplayTargetFrame'],24);new.save(E/'candidate-gameplay.png')
board('comparison.png','墙间蒲公英 · 原版 / r3候选',render(read(BASE/'original-native.json'),plan['gameplayReviewFrame'],24),new,['Mountain 原版','r3：左下主体延伸至画面底边'])
render(d,plan['targetFrame'],20).save(E/'candidate-full-frame.png')
# Local checks: bounded edits, no hazard overlaps, no changes to actors/platforms.
bs=[box(c) for c in coll['cells']]
assert sorted(box(c) for c in g['cells'])==sorted(bs)
assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
hazards=read(BASE/'hazard-position-plan.json')
assert all(not overlap(box(c),h['candidateBounds']) for c in added for h in hazards)
assert all([x,y,x+1,y+1] in bs for x in range(256,263) for y in [122.5,123.5])
assert d['sprites']==before['sprites']
for m in before['maps']:
 if m['name'] not in ['Ground','Collsion','Bottom body visual continuation']:assert next(q for q in d['maps'] if q['id']==m['id'])==m
for c in added:assert 256<=box(c)[0]<263 and 122.5<=box(c)[1]<124.5
assert len(added)==13 and len(changes)==8
for f,h in read(BASE/'protected-before.json').items():assert sha(R/f)==h,f
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106']:
 folder=E.parent/name
 for f,h in read(folder/'approval.json')['files'].items():assert sha(folder/f)==h,(name,f)
write('checks.json',dict(passed=True,addedSolidCells=13,retiledFormerRimCells=8,solidAndCollisionCells=len(bs),noCollisionOverlaps=True,filledRecessComplete=True,noAddedCollisionOverlapsOriginalHazards=True,actorsPlatformsAndPortsUnchanged=True,protectedFilesUnchanged=1385,unityWritten=False,webWritten=False,playTested=False))
write('parent-hashes.json',{str(p.relative_to(R)):sha(p) for p in [P/'candidate-native.json',P/'candidate-plan.json',BASE/'hazard-position-plan.json']})
shutil.copy2(__file__,E/'reproduce.py')
print('r3 complete: 13 solid cells added; 8 rim cells retiled; original hazards unchanged')
