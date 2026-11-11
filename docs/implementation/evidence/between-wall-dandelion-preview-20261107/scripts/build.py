from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/between-wall-dandelion-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1399359012'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
src=read(A/'forest-source-geometry.json');cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');entries={(l['id'],q['id']):q for l in cat['libraries']+cat['manualGroups'] for q in l['entries']};matches=read(E/'exact-matches.json');rules={r['id']:r for r in read(E/'rule-selection.json')};records=[];pending=[];changes=[]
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
original=dict(maps=[copy.deepcopy(m) for m in src['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']],sprites=[copy.deepcopy(s) for s in src['sprites'] if s['name'].startswith('LevelChip-Between Wall and Danelion/')])
original=clipdata(original,[242,93.75,42,48]);write('original-native.json',original);candidate=copy.deepcopy(original);decor=[];moss=[]
for m in candidate['maps']:
 own=m['id'].startswith(RID+'/');out=[]
 for c in m['cells']:
  if not own:out.append(c);continue
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   leafy=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if leafy:
    trim=replace(c,leafy['record']);trim['id']=c['id']+':moss-overlay';trim['sourceBodyCell']=c['id'];moss.append(trim)
  if rule and rule['unsupported'] is None and Path(c['texture']).name not in ['froest7.png','froest5.png']:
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
 return replace(dict(id='between-r1:'+str(counter),cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),entries[(group,entry)])
def solid(entry,x,y,rect=None):
 q=tile(entry,x,y)
 if rect:q=crop(q,rect)
 g['cells'].append(q);c=copy.deepcopy(coll['cells'][0]);c.update(id=q['id']+':collision',vertices=copy.deepcopy(q['vertices']),cell=q['cell']);coll['cells'].append(c)
# Preserve the below-camera fall hazard within the existing two-screen footprint.
for x in [255,296]:
 for i in range(48):solid('forest2_0',x,103.5+i)
for x in range(256,296):
 for y in [147.5,148.5,149.5,150.5]:solid('forest2_0',x,y)
 for y in [103.5,104.5]:solid('forest2_0',x,y)
# Match Crossroad Right/8; only the first three columns receive shallow steps.
region=[255,128.5,258,136.5]
for m in [g,coll,grass]:cut(m,region,'Left/2 four-cell paired mouth')
for i,x in enumerate([255,256,257]):
 floor=[131,130.5,130][i];ceil=[135,135,134.5][i]
 y=128.5
 while y<floor-1:
  end=min(y+1,floor-1);solid('forest2_0',x,y,[x,y,x+1,end]);y=end
 solid('forest2_9',x,floor-1)
 y=ceil
 while y<136.5:
  end=min(y+1,136.5);solid('forest2_66' if y==ceil else 'forest2_0',x,y,[x,y,x+1,end]);y=end
 grass['cells'].append(tile('forest-grass-overlay-29.edge-top',x,floor-1,'forest-grass-overlay-29'))
 grass['cells'].append(tile('forest2_'+str(40+i),x,floor,'forest-moss-fragments'))
plan=dict(version='r1',status='candidate-await-review',roomId='wwr-forest-76b24395fccdde01',legacyRoomId=RID,reviewFrame=[242,93.75,42,48],targetFrame=[255,103.5,42,48],gameplayReviewFrame=[242,112.75,42,26],gameplayTargetFrame=[255,122.5,42,26],rigidTransformFromMountain=[13,9.75],ports=[dict(key='Left/2',anchor=[255,133],range=[131,135],physicalWidth=4,neighbor='Crossroad',neighborPort='Right/8',neighborCandidate='../crossroad-mouth-polish-20261107/candidate-native.json')],bodyDecorSeparated=len(decor),fallHazard='original y112.75..113.75 becomes122.5..123.5; preserved, not replaced by a floor',frameReason='Original terrain plus below-camera fall hazard exceeds the 21-high single-screen core; retain two-screen footprint',unityWritten=False,webWritten=False)
write('candidate-native.json',candidate);write('candidate-plan.json',plan);write('candidate-mapping.json',dict(records=records,pending=pending));write('geometry-changes.json',changes)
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
old=render(original,plan['gameplayReviewFrame'],24);new=render(candidate,plan['gameplayTargetFrame'],24)
old.save(E/'original-gameplay.png');new.save(E/'candidate-gameplay.png')
board('comparison.png','墙间蒲公英 · 老项目原版 / 新瓦片候选',old,new,'Mountain 原版（含镜头下方危险区）','候选：保留原机关、攀升路线与坠落危险','同倍率真实素材渲染；荆棘置于主体后方。仅本地候选，尚未写入 Unity / 网页。')
render(candidate,plan['targetFrame'],20).save(E/'candidate-full-frame.png')
board('left-mouth-comparison.png','左口局部 · 衔接岔路长段 Right/8',render(original,[242,117.75,9,10],50),render(candidate,[255,127.5,9,10],50),'原版入口','候选：4格净口，短台阶接原地面','入口保留绿色；检查点、上方塌落平台与横向蘑菇不单独移动。')
cross=read(R/'docs/implementation/evidence/crossroad-mouth-polish-20261107/candidate-native.json')
pair={'maps':cross['maps']+candidate['maps'],'sprites':cross['sprites']+candidate['sprites']}
im=render(pair,[247,127.5,17,12],48);dr=ImageDraw.Draw(im);dr.line((8*48,0,8*48,12*48),fill='#deb979',width=2);im.save(E/'paired-seam.png')
print('Built',len(g['cells']),len(coll['cells']),'decor',len(decor),'pending',len(pending))
