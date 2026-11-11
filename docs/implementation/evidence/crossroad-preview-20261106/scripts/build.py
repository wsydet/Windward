from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/crossroad-preview-20261106';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1658144489'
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
original=dict(maps=[copy.deepcopy(m) for m in src['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']],sprites=[copy.deepcopy(s) for s in src['sprites'] if s['name'].startswith('LevelChip-Crossroad/')])
original=clipdata(original,[202,117.75,42,72]);write('original-native.json',original);candidate=copy.deepcopy(original);decor=[];moss=[]
for m in candidate['maps']:
 own=m['id'].startswith(RID+'/');out=[]
 for c in m['cells']:
  if not own:out.append(c);continue
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   leafy=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if leafy:
    trim=replace(c,leafy['record']);trim['id']=c['id']+':moss-overlay';trim['sourceBodyCell']=c['id'];moss.append(trim)
  if rule and rule['unsupported'] is None:
   e=entries[(rule['group'],rule['entry'])];q=replace(c,e);records.append({**rule,'mode':'29-shape'})
  elif match:
   pick=next((q for q in match if q['group']==(rule or {}).get('group')),match[0]);q=replace(c,pick['record']);records.append(dict(id=c['id'],mode='original-pixels-canonical',group=pick['group'],entry=pick['entry']))
   if rule:pending.append(dict(id=c['id'],mask=rule['unsupported'],reason='unsupported-preserved-exact'))
  else:
   q=c
   if m['name']!='Collsion':pending.append(dict(id=c['id'],source=c['texture'],sprite=c['sprite'],reason='original-assembled-detail-preserved'))
  if m['name']=='Ground' and Path(c['texture']).name=='forest10.png':decor.append(q)
  else:out.append(q)
 m['cells']=out
 m['order']={'Ground':0,'Background1':-298,'Background2':-299,'Platform':10,'Grass':100,'Secret':450,'tree':-305,'tree1':-304}.get(m['name'],m['order'])
candidate['maps'].append(dict(id=RID+'/body-wood-decoration',name='Ground wood decoration',active=True,enabled=True,order=100,cells=decor))
candidate['maps'].append(dict(id=RID+'/body-moss-overlay',name='Moss overlay',active=True,enabled=True,order=100,cells=moss))
for s in candidate['sprites']:
 if '/ReBirthArea' in s['name']:s['enabled']=False
 elif any(t in s['source']['source'] for t in ['Pugy','BrokenStone']):s['order']=200
for obj in [c for m in candidate['maps'] for c in m['cells']]+candidate['sprites']:
 for v in obj['vertices']:v[0]+=11;v[1]+=9.75
# Exact confirmed seam scope: restore approved source geometry and artwork below y130.5.
approved=read(P/'Crossroad-bottom-candidate-native.json')
for m in candidate['maps']:
 if not m['id'].startswith(RID+'/') or m['name']=='Ground wood decoration':continue
 prior=next((q for q in approved['maps'] if q['id']==m['id']),None)
 if prior:
  m['cells']=[c for c in m['cells'] if box(c)[1]>=130.5]+[copy.deepcopy(c) for c in prior['cells'] if box(c)[1]<130.5 and not (m['name']=='Ground' and Path(c['texture']).name=='forest10.png')]
get=lambda n:next(m for m in candidate['maps'] if m['name']==n)
g=get('Ground');coll=get('Collsion');plat=get('Platform');grass=get('Grass');counter=0
def tile(entry,x,y,group='forest1-29'):
 global counter
 counter+=1;q=replace(dict(vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],id='crossroad-r1:'+str(counter),cell=[x,y,0],color=[1,1,1,1]),entries[(group,entry)]);q['candidateNew']=True;return q
def addsolid(entry,x,y,rect=None):
 q=tile(entry,x,y)
 if rect:q=crop(q,rect)
 g['cells'].append(q);c=copy.deepcopy(coll['cells'][0]);c['id']=q['id']+':collision';c['vertices']=copy.deepcopy(q['vertices']);c['cell']=q['cell'];coll['cells'].append(c)
# Outer side columns and top solid continuation. Existing gameplay is not moved.
for x in [213,254]:
 for n in range(72):addsolid('forest2_0',x,127.5+n)
for x in range(214,254):
 for n in range(12):addsolid('forest2_0',x,187.5+n)
# The old map has varying-height floors at its six side exits. Three-column microsteps
# preserve the inner approach while bringing the outer floor to a centered 4-cell mouth.
ports=[dict(key='Left/2',side='left',center=181,oldFloor=177.5,innerFloor=178),dict(key='Left/5',side='left',center=157,oldFloor=154.5,innerFloor=154.5),dict(key='Left/6',side='left',center=147,oldFloor=143.5,innerFloor=144),dict(key='Right/2',side='right',center=181,oldFloor=180.5,innerFloor=180),dict(key='Right/5',side='right',center=157,oldFloor=156.5,innerFloor=156),dict(key='Right/8',side='right',center=133,oldFloor=130.5,innerFloor=130.5)]
for p in ports:
 lo=p['center']-2;hi=p['center']+2;left=p['side']=='left';xs=[213,214,215] if left else [254,253,252];bottom=min(lo,p['oldFloor'])-1.5;top=max(hi,p['oldFloor']+4)+1.5
 region=[min(xs),bottom,max(xs)+1,top];p.update(anchor=[213 if left else 255,p['center']],width=4,range=[lo,hi],changedRegion=region,status='local-candidate; neighbor-pairing-pending')
 for m in [g,coll,plat,grass]:cut(m,region,p['key'])
 for i,x in enumerate(xs):
  floor=lo if i<2 else p['innerFloor'];ceil=hi if i<2 else max(hi,p['oldFloor']+4)
  y=bottom
  while y<floor-1:
   end=min(floor-1,y+1);addsolid('forest2_0',x,y, [x,y,x+1,end]);y=end
  addsolid('forest2_9',x,floor-1)
  addsolid('forest2_66',x,ceil)
  y=ceil+1
  while y<top:
   end=min(top,y+1);addsolid('forest2_0',x,y,[x,y,x+1,end]);y=end
  # Grass is separate, native pixels, beneath players.
  grass['cells'].append(tile('forest-grass-overlay-29.original.'+str(1+i%3),x,floor-1,'forest-grass-overlay-29'))
  grass['cells'].append(tile('forest2_'+str(40+i%3),x,floor,'forest-moss-fragments'))
write('candidate-native.json',candidate);write('candidate-mapping.json',dict(records=records,pending=pending));write('geometry-changes.json',changes)
plan=dict(version='r1',status='candidate-await-review',roomId='wwr-forest-ace469229fdc7fa9',legacyRoomId=RID,reviewFrame=[202,117.75,42,72],targetFrame=[213,127.5,42,72],gameplayReviewFrame=[202,117.75,42,60],gameplayTargetFrame=[213,127.5,42,60],rigidTransformFromMountain=[11,9.75],bodyDecorSeparated=len(decor),ports=[dict(key='Bottom/3',anchor=[242,127.5],width=4,approvedDependency='../rest-top-exit-r2-20261106/approval.json',status='approved-local-candidate')]+ports,topPort=None,topPadding='Original 60-high route retained within 72-high frame; 12-row upper black continuation, not new playable space',unityWritten=False,webWritten=False)
write('candidate-plan.json',plan)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(d,fr,s):
 d=copy.deepcopy(d)
 for q in d['maps']+d['sprites']:q['layerValue']=0
 for q in d['sprites']:
  if 'ReBirthArea' in q['name']:q['enabled']=False
 ns['S']=s;return ns['render'](d,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(n,title,a,b,la,lb,footer):
 w,h=a.size;im=Image.new('RGB',(2*w+60,h+150),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,12),title,font=font(25),fill='#e2ebe4')
 for x,p,t in [(20,a,la),(w+40,b,lb)]:dr.text((x,54),t,font=font(19),fill='#bed69d');im.paste(p,(x,88))
 dr.text((20,h+108),footer,font=font(16),fill='#b6c5c9');im.save(E/n)
old=render(original,plan['gameplayReviewFrame'],20);new=render(candidate,plan['gameplayTargetFrame'],20);old.save(E/'original-gameplay.png');new.save(E/'candidate-gameplay.png')
board('comparison.png','岔路长段 · Mountain 原版 / 新瓦片候选','' if False else old,new,'原版 · 原60格纵向路线','候选 · 保留机关与路线，侧口局部适配','显示原玩法区域；完整三屏房框另图。底口沿用已确认版本；未写入 Unity / 网页。')
render(candidate,plan['targetFrame'],20).save(E/'candidate-full-frame.png')
full=Image.new('RGB',(1500,3*(480+100)+60),'#10171d');dr=ImageDraw.Draw(full)
for i,(label,oy,ny) in enumerate([('上段',153.75,163.5),('中段',137.75,147.5),('下段',117.75,127.5)]):
 y=20+i*580;dr.text((20,y),label+' · 原版 / 候选',font=font(23),fill='#d1e0bc');a=render(original,[202,oy,42,28],17);b=render(candidate,[213,ny,42,28],17);full.paste(a,(20,y+45));full.paste(b,(760,y+45))
full.save(E/'sections.png')
annot=render(candidate,plan['targetFrame'],20);dr=ImageDraw.Draw(annot)
for p in ports:
 x=0 if p['side']=='left' else 820;y=(199.5-p['range'][1])*20;dr.rectangle((x,y,x+20,y+80),outline='#f1cc7c',width=3);dr.text((28 if x==0 else 670,y+4),p['key'],font=font(16),fill='#f1cc7c')
dr.rectangle(((240-213)*20,1400,(244-213)*20,1440),outline='#9bdd95',width=3);annot.save(E/'ports-annotated.png')
print('Built Crossroad',len(g['cells']),len(coll['cells']),'decor',len(decor),'source mappings',len(records),'pending',len(pending))
