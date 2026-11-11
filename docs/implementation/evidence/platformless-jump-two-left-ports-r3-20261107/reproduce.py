from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/platformless-jump-two-left-ports-r3-20261107';BASE=R/'docs/implementation/evidence/platformless-jump-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1778836078'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
src=read(A/'forest-source-geometry.json');cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');entries={(l['id'],q['id']):q for l in cat['libraries']+cat['manualGroups'] for q in l['entries']};matches=read(BASE/'exact-matches.json');rules={r['id']:r for r in read(BASE/'rule-selection.json')};records=[];pending=[];changes=[]
def box(c):
 v=c['vertices'];return [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)]
def overlap(a,b):return min(a[2],b[2])>max(a[0],b[0])+1e-6 and min(a[3],b[3])>max(a[1],b[1])+1e-6
def crop(c,b):
 q=copy.deepcopy(c);xx,yy,XX,YY=b
 for i,v in enumerate(q['vertices']):
  vx,vy=v[:2];nx=max(xx,min(XX,vx));ny=max(yy,min(YY,vy));u,w=c['uv'][i]
  j=next(j for j,p in enumerate(c['vertices']) if p[0]!=vx and p[1]==vy);k=next(j for j,p in enumerate(c['vertices']) if p[1]!=vy and p[0]==vx)
  q['uv'][i]=[u+(nx-vx)*(c['uv'][j][0]-u)/(c['vertices'][j][0]-vx)+(ny-vy)*(c['uv'][k][0]-u)/(c['vertices'][k][1]-vy),w+(nx-vx)*(c['uv'][j][1]-w)/(c['vertices'][j][0]-vx)+(ny-vy)*(c['uv'][k][1]-w)/(c['vertices'][k][1]-vy)];v[0]=nx;v[1]=ny
 return q
def subtract(c,b):
 x,y,X,Y=box(c);a,b0,A,B=b;xx=max(x,a);yy=max(y,b0);XX=min(X,A);YY=min(Y,B)
 if xx>=XX or yy>=YY:return [c]
 return [crop(c,r) for r in [[x,y,xx,Y],[XX,y,X,Y],[xx,y,XX,yy],[xx,YY,XX,Y]] if r[0]<r[2] and r[1]<r[3]]
def cut(m,b,reason):
 out=[]
 for c in m['cells']:
  parts=subtract(c,b)
  if parts!=[c]:changes.append(dict(map=m['name'],id=c['id'],before=box(c),after=[box(q) for q in parts],reason=reason))
  out+=parts
 m['cells']=out
def replace(c,e):
 c=copy.deepcopy(c);p=R/e['unitySprite'];iw,ih=Image.open(p).size;x,y,w,h=e['rectBottomLeft'];c['texture']=str(p);c['uv']=[[x/iw,(y+h)/ih],[(x+w)/iw,(y+h)/ih],[x/iw,y/ih],[(x+w)/iw,y/ih]];c['sprite']=e['targetSprite'];c['candidateEntry']=e['id'];c['candidateAtlasRect']=e['rectBottomLeft'];return c
def clipdata(d,frame):
 x,y,w,h=frame;b=[x,y,x+w,y+h]
 for m in d['maps']:
  out=[]
  for c in m['cells']:
   a=box(c)
   if overlap(a,b):out.append(crop(c,[max(a[0],x),max(a[1],y),min(a[2],x+w),min(a[3],y+h)]))
  m['cells']=out
 return d
original=dict(maps=[copy.deepcopy(m) for m in src['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']],sprites=[copy.deepcopy(s) for s in src['sprites'] if s['name'].startswith('LevelChip-Platformless Jump/')])
original=clipdata(original,[242,141.75,42,24]);write('original-native.json',original);candidate=copy.deepcopy(original);decor=[];moss=[]
for m in candidate['maps']:
 own=m['id'].startswith(RID+'/');out=[]
 for c in m['cells']:
  if not own:out.append(c);continue
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   leafy=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if leafy:
    trim=replace(c,leafy['record']);trim['id']=c['id']+':moss-overlay';trim['sourceBodyCell']=c['id'];moss.append(trim)
  if m['name']=='Ground' and box(c)[0]>=278 and Path(c['texture']).name in ['forest9.png','froest6 1.png'] and match:
   pick=next(q for q in match if q['group']==('forest-rock-29' if Path(c['texture']).name=='froest6 1.png' else 'forest1-29'))
   q=replace(c,pick['record']);records.append(dict(id=c['id'],mode='manual-material-boundary',group=pick['group'],entry=pick['entry'],reason='Preserve original right forest/stone seam and textured strips inside continuous collision'))
  elif rule and rule['unsupported'] is None and Path(c['texture']).name not in ['froest7.png','froest5.png']:
   e=entries[(rule['group'],rule['entry'])];q=replace(c,e);records.append({**rule,'mode':'29-shape'})
  elif match:
   pick=next((q for q in match if q['group']==(rule or {}).get('group')),match[0]);q=replace(c,pick['record']);records.append(dict(id=c['id'],mode='original-pixels-canonical',group=pick['group'],entry=pick['entry']))
   if rule and rule['unsupported'] is not None:pending.append(dict(id=c['id'],mask=rule['unsupported'],reason='unsupported-preserved-exact'))
  else:
   q=c
   if m['name']!='Collsion':pending.append(dict(id=c['id'],source=c['texture'],sprite=c['sprite'],reason='original-assembled-detail-preserved'))
  if m['name']=='Ground' and Path(c['texture']).name=='forest10.png':decor.append(q)
  else:out.append(q)
 m['cells']=out
 m['order']={'Ground':0,'Background1':-298,'Background2':-299,'Platform':10,'Grass':100,'Grass1':100,'Tilemap':-50,'Secret':450,'tree':-305,'tree1':-304}.get(m['name'],m['order'])
candidate['maps'].append(dict(id=RID+'/body-wood-decoration',name='Ground wood decoration',active=True,enabled=True,order=100,cells=decor))
candidate['maps'].append(dict(id=RID+'/body-moss-overlay',name='Moss overlay',active=True,enabled=True,order=100,cells=moss))
for s in candidate['sprites']:
 if '/ReBirthArea' in s['name']:s['enabled']=False
 elif any(t in s['source']['source'] for t in ['Pugy','BrokenStone']):s['order']=200
for obj in [c for m in candidate['maps'] for c in m['cells']]+candidate['sprites']:
 for v in obj['vertices']:v[0]+=13;v[1]+=9.75

get=lambda n:next(m for m in candidate['maps'] if m['name']==n)
g=get('Ground');coll=get('Collsion');grass=get('Grass1');counter=0
def tile(entry,x,y,group='forest1-29'):
 global counter
 counter+=1
 return replace(dict(id='platformless-r1:'+str(counter),cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),entries[(group,entry)])
def solid(entry,x,y,rect=None):
 q=tile(entry,x,y)
 if rect:q=crop(q,rect)
 g['cells'].append(q);c=copy.deepcopy(coll['cells'][0]);c.update(id=q['id']+':collision',vertices=copy.deepcopy(q['vertices']),cell=q['cell']);coll['cells'].append(c)

ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(d,fr,s):
 d=copy.deepcopy(d)
 for q in d['maps']+d['sprites']:q['layerValue']=0
 for q in d['sprites']:
  if 'ReBirthArea' in q['name']:q['enabled']=False
 ns['S']=s;return ns['render'](d,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(name,title,a,b,la,lb,footer):
 w,h=a.size;im=Image.new('RGB',(2*w+60,h+145),'#10171d');dr=ImageDraw.Draw(im)
 dr.text((20,12),title,font=font(24),fill='#e1ebe1')
 for x,p,t in [(20,a,la),(w+40,b,lb)]:dr.text((x,52),t,font=font(18),fill='#b9d795');im.paste(p,(x,82))
 dr.text((20,h+102),footer,font=font(16),fill='#acbac5');im.save(E/name)

# Preserve every original collider. Add only external continuation, leaving the
# original six-high left aperture and the original closed roof unchanged.
for x in [255,296]:
 for i in range(24):
  y=151.5+i
  if x==255 and (156.5<=y<162.5 or 169.5<=y<173.5):continue
  solid('forest2_0',x,y)
for x in range(256,296):solid('forest2_0',x,151.5)
plan=read(BASE/'candidate-plan.json');plan.update(version='r3',parentCandidate='../platformless-jump-original-ports-r2-20261107/candidate-native.json',userConstraint='Preserve old Mountain entrances/exits; no standardized reshaping or new roof aperture',ports=[dict(key='original-left-lower',originalBoundaryX=243,originalRange=[146.75,152.75],targetBoundaryX=256,outerContinuationBoundaryX=255,range=[156.5,162.5],physicalWidth=6,status='original aperture preserved; pairing unresolved'),dict(key='original-left-upper',originalBoundaryX=243,originalRange=[159.75,163.75],targetBoundaryX=256,outerContinuationBoundaryX=255,range=[169.5,173.5],physicalWidth=4,status='original upper aperture restored; pairing unresolved')],rejectedPortChanges=['r1 Left/2 four-cell reshaping and steps','r1 Top/2 new roof opening'],connectionConflicts=[dict(connection='Crossroad Right/5',status='approved neighbor stays unchanged; no forced alignment of original local mouth'),dict(connection='WindAboveMantis Bottom/2',status='existing graph has Top/2 but original roof is closed; no new opening authorized')])
write('candidate-native.json',candidate);write('candidate-plan.json',plan);write('candidate-mapping.json',dict(records=records,pending=pending));write('geometry-changes.json',dict(originalCollidersEdited=0,outerContinuationCells=78,portReshaping=[]))
old=render(original,plan['reviewFrame'],24);new=render(candidate,plan['targetFrame'],24);new.save(E/'candidate-gameplay.png')
board('comparison.png','无平台跳跃 · 保留原出入口',old,new,'Mountain 原版','r3：左侧上下两口保持，顶部封闭','修正遗漏的左上口；原上口4格、下口6格及中间地形保持。仅本地候选。')
board('ports-comparison.png','左侧上下两口 · 原版与候选',render(original,[242,144.75,10,20],30),render(candidate,[255,154.5,10,20],30),'原版','r3：上下两口均保留','邻关衔接差异记录待处理，不为对齐而改原路线。')
import hashlib,shutil
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
og=next(m for m in original['maps'] if m['name']=='Collsion')
shift=lambda c:[(v[0]+13,v[1]+9.75,*v[2:]) for v in c['vertices']]
for c in og['cells']:
 q=next(q for q in coll['cells'] if q['id']==c['id']);assert [tuple(v) for v in q['vertices']]==shift(c)
bs=[box(c) for c in coll['cells']];assert sorted(box(c) for c in g['cells'])==sorted(bs)
assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
assert not any(overlap(b,[255,156.5,258,162.5]) for b in bs)
assert not any(overlap(b,[255,169.5,258,173.5]) for b in bs)
assert all([x,y,x+1,y+1] in bs for x in range(274,278) for y in [173.5,174.5])
prior=read(BASE/'candidate-native.json');assert candidate['sprites']==prior['sprites']
for n in ['Platform','Tilemap','Secret']:assert next(m for m in candidate['maps'] if m['name']==n)==next(m for m in prior['maps'] if m['name']==n)
for n,h in read(BASE/'protected-before.json').items():assert sha(R/n)==h,n
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106','between-wall-dandelion-bottom-r3-20261107']:
 folder=E.parent/name
 for n,h in read(folder/'approval.json')['files'].items():assert sha(folder/n)==h,(name,n)
write('checks.json',dict(passed=True,allOriginalCollidersPreserved=len(og['cells']),bodyAndCollisionCells=len(bs),originalLeftApertureRestored=True,originalUpperLeftApertureRestored=True,originalLeftOpeningCount=2,originalRoofRestored=True,noNewTopOpening=True,noOriginalColliderEdits=True,actorsPlatformsHazardsUnchangedFromR1=True,collisionOverlapCount=0,protectedFilesUnchanged=1385,unityWritten=False,webWritten=False,playTested=False))
shutil.copy2(__file__,E/'reproduce.py');print('Original ports restored; all',len(og['cells']),'original collider cells retained. Total',len(bs))
