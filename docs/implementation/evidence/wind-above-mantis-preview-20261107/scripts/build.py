from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/wind-above-mantis-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1490415776'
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
original=dict(maps=[copy.deepcopy(m) for m in src['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']],sprites=[copy.deepcopy(s) for s in src['sprites'] if s['name'].startswith('LevelChip-Wind above Mantis/')])
original=clipdata(original,[242,166.75,42,24]);write('original-native.json',original);candidate=copy.deepcopy(original);decor=[];moss=[]
for m in candidate['maps']:
 own=m['id'].startswith(RID+'/');out=[]
 for c in m['cells']:
  if not own:out.append(c);continue
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   leafy=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if leafy:
    trim=replace(c,leafy['record']);trim['id']=c['id']+':moss-overlay';trim['sourceBodyCell']=c['id'];moss.append(trim)
  if m['name']=='Ground' and Path(c['texture']).name in ['forest9.png','froest6 1.png'] and match:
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
 return replace(dict(id='wind-above-r1:'+str(counter),cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),entries[(group,entry)])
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

# Extend only occupied edge rows; all open intervals come from original collision.
originalCollision=next(m for m in original['maps'] if m['name']=='Collsion')
occupied={(box(c)[0],box(c)[1]) for c in originalCollision['cells']}
for x,sx in [(255,243),(296,282)]:
 for i in range(23):
  sy=167.75+i
  if (sx,sy) in occupied:solid('forest2_0',x,sy+9.75)
for x in range(255,297):solid('forest2_0',x,176.5)
def intervals(values,step=1):
 out=[]
 for v in sorted(values):
  if out and abs(out[-1][1]-v)<1e-6:out[-1][1]=v+step
  else:out.append([v,v+step])
 return out
boundary=dict(left=intervals([167.75+i for i in range(23) if (243,167.75+i) not in occupied]),right=intervals([167.75+i for i in range(23) if (282,167.75+i) not in occupied]),top=intervals([x for x in range(243,283) if (x,189.75) not in occupied]),bottom=intervals([x for x in range(243,283) if (x,167.75) not in occupied]))
write('original-boundary-audit.json',dict(sourceCollisionCells=len(originalCollision['cells']),bounds=[243,167.75,283,190.75],openIntervals=boundary,meaning='Actual geometric openings; do not infer a registered connection for every opening',candidateOffset=[13,9.75]))
plan=dict(version='r1',status='candidate-await-review',roomId='wwr-forest-ed582e94a0975415',legacyRoomId=RID,sceneGuid='b1281aa96bc14b789d365062c472baa8',reviewFrame=[242,166.75,42,24],targetFrame=[255,176.5,42,24],targetFramePurpose='local art/render bounds only; not a change to the formal two-screen RoomDefinition',formalRoomFrameUnchanged=[255,173,42,48],rigidTransformFromMountain=[13,9.75],ports=[dict(key='original-left',sourceRange=boundary['left'][0],range=[180.5,184.5],status='preserved original 4-cell passage'),dict(key='original-right-open-region',sourceRange=boundary['right'][0],range=[186.5,200.5],status='preserved original continuous open region; not split or reduced to a fixed port'),dict(key='original-top-right-open-region',sourceRange=boundary['top'][0],range=[293,296],status='original open upper-right geometry preserved; no new roof')],bottomOpening=False,newPortCuts=[],unityWritten=False,webWritten=False,connectionPairing='not altered; discrepancies with current normalized graph require separate review')
write('candidate-native.json',candidate);write('candidate-plan.json',plan);write('candidate-mapping.json',dict(records=records,pending=pending));write('geometry-changes.json',dict(originalCellEdits=0,outerContinuation='occupied side rows and lower row only'))
old=render(original,plan['reviewFrame'],24);new=render(candidate,plan['targetFrame'],24)
old.save(E/'original-gameplay.png');new.save(E/'candidate-gameplay.png')
board('comparison.png','螳螂上方的风 · 老项目原版 / 新瓦片候选',old,new,'Mountain 原版','候选：原开口、机关和通行路线保持','只优化材质、背景连接与图层；按原边界保留左口及右上开放空间。仅本地候选。')
board('left-opening.png','左侧原通道 · 原版 / 候选',render(original,[242,168.75,10,12],32),render(candidate,[255,178.5,10,12],32),'原版：左口4格','候选：位置与净空保持','未切标准口、未移动原平台或检查点。')
board('right-opening.png','右上原开放空间 · 原版 / 候选',render(original,[274,175.75,10,15],30),render(candidate,[287,185.5,10,15],30),'原版：右侧向上连续开放','候选：不补封墙、不另开顶部口','这里按原碰撞逐段保留，不将开放区域强制收成四格。')
print('Built WindAboveMantis',len(g['cells']),len(coll['cells']),'pending',len(pending),'openings',boundary)
