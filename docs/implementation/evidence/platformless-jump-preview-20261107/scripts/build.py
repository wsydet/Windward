from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/platformless-jump-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1778836078'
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
# Outer continuation: original content fills the other bottom and roof rows.
for x in [255,296]:
 for i in range(24):solid('forest2_0',x,151.5+i)
for x in range(256,296):solid('forest2_0',x,151.5)
# Left/2 meets the approved Crossroad Right/5 at y157.
region=[255,153.5,258,163.5]
for m in [g,coll,grass]:cut(m,region,'Left/2 paired 4-cell mouth')
for i,x in enumerate([255,256,257]):
 floor=[155,155.5,156][i];ceil=[159,159.5,160.5][i];y=153.5
 while y<floor-1:
  end=min(y+1,floor-1);solid('forest2_0',x,y,[x,y,x+1,end]);y=end
 solid('forest2_9',x,floor-1)
 y=ceil
 while y<163.5:
  end=min(y+1,163.5);solid('forest2_66' if y==ceil else 'forest2_0',x,y,[x,y,x+1,end]);y=end
 grass['cells'].append(tile('forest-grass-overlay-29.edge-top',x,floor-1,'forest-grass-overlay-29'))
 grass['cells'].append(tile('forest2_'+str(40+i),x,floor,'forest-moss-fragments'))
# Preserve the existing graph Top/2 connection as a local proposal; the old
# Mountain roof had no standardized aperture here. Pair with the next room later.
topRegion=[274,172.5,278,175.5]
for m in [g,coll,grass]:cut(m,topRegion,'Top/2 candidate aperture; neighbor review pending')
roofRetiles=[]
for i,c in enumerate(g['cells']):
 x,y,_,_=box(c)
 if x in [273,278] and y in [173.5,174.5]:
  name=('forest2_5' if x==273 else 'forest2_3') if y==173.5 else ('forest2_52' if x==273 else 'forest2_53')
  g['cells'][i]=replace(c,entries[('forest1-29',name)]);roofRetiles.append(dict(id=c['id'],entry=name))
plan=dict(version='r1',status='candidate-await-review',roomId='wwr-forest-f832ece3672dc63f',legacyRoomId=RID,sceneGuid='5b812c806d9d4e7a9ca18fce276da900',reviewFrame=[242,141.75,42,24],targetFrame=[255,151.5,42,24],gameplayReviewFrame=[242,141.75,42,24],gameplayTargetFrame=[255,151.5,42,24],rigidTransformFromMountain=[13,9.75],ports=[dict(key='Left/2',anchor=[255,157],range=[155,159],physicalWidth=4,neighbor='Crossroad',neighborPort='Right/5',status='paired-local-preview',neighborCandidate='../crossroad-mouth-polish-20261107/candidate-native.json'),dict(key='Top/2',anchor=[276,175.5],range=[274,278],physicalWidth=4,neighbor='WindAboveMantis',neighborPort='Bottom/2',status='local-proposal; neighbor-art-and-route-review-pending',sourceDifference='Old Mountain roof was closed; existing normalized graph has Top/2. Local candidate opens four cells, without moving gameplay actors or adding permanent platforms.')],bodyDecorSeparated=len(decor),frameReason='Original terrain including hazardous floor fits 42x24 frame without moving relative gameplay content',unityWritten=False,webWritten=False)
write('candidate-native.json',candidate);write('candidate-plan.json',plan);write('candidate-mapping.json',dict(records=records,pending=pending,roofRetiles=roofRetiles));write('geometry-changes.json',changes)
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
old=render(original,plan['reviewFrame'],24);new=render(candidate,plan['targetFrame'],24)
old.save(E/'original-gameplay.png');new.save(E/'candidate-gameplay.png')
board('comparison.png','无平台跳跃 · 老项目原版 / 新瓦片候选',old,new,'Mountain 原版','候选：保留原机关接力位置，整理地形与接口','顶部4格口为现有连接图的局部提案，待与下一关配对；只保存本地，未写Unity / 网页。')
board('left-mouth-comparison.png','左口局部 · 衔接岔路长段 Right/5',render(original,[242,143.75,10,12],36),render(candidate,[255,153.5,10,12],36),'原版入口','候选：4格口与绿色短台阶','两朵蒲公英、两组破碎平台、两只横向蘑菇及检查点不单独移动。')
board('top-mouth-comparison.png','顶部接口 · 现有图连接的局部候选',render(original,[258,159.75,10,6],42),render(candidate,[271,169.5,10,6],42),'原版：这里是封闭岩顶','候选Top/2：需随下一关确认','保留原玩法机关；没有新增可站立平台来跳过原路线。')
cross=read(R/'docs/implementation/evidence/crossroad-mouth-polish-20261107/candidate-native.json');pair={'maps':cross['maps']+candidate['maps'],'sprites':cross['sprites']+candidate['sprites']}
im=render(pair,[247,151.5,18,13],40);dr=ImageDraw.Draw(im);dr.line((8*40,0,8*40,13*40),fill='#d9bd7c',width=2);im.save(E/'paired-seam.png')
print('Built PlatformlessJump',len(g['cells']),len(coll['cells']),'pending',len(pending))
