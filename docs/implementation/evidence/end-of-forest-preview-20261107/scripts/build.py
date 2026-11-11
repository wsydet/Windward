from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/end-of-forest-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1443000665'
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
original=dict(maps=[copy.deepcopy(m) for m in src['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']],sprites=[copy.deepcopy(s) for s in src['sprites'] if s['name'].startswith('LevelChip-End of Forest/')])
original=clipdata(original,[280,166.75,48,29]);write('original-native.json',original);candidate=copy.deepcopy(original);decor=[];moss=[]
for m in candidate['maps']:
 own=m['id'].startswith(RID+'/');out=[]
 for c in m['cells']:
  if not own:out.append(c);continue
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   leafy=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if leafy:
    trim=replace(c,leafy['record']);trim['id']=c['id']+':moss-overlay';trim['sourceBodyCell']=c['id'];moss.append(trim)
  if m['name']=='Ground' and match and (c.get('sprite')=='forest2_0' or (box(c)[0]==283 and box(c)[1]==175.75) or box(c)[0]>=324):
   pick=next((q for q in match if q['group']=='forest1-29'),match[0]);q=replace(c,pick['record']);records.append(dict(id=c['id'],mode='manual-original-continuation',group=pick['group'],entry=pick['entry'],reason='Keep original black continuation and flat interface rim; do not outline the crop boundary'))
  elif m['name']=='Ground' and Path(c['texture']).name in ['forest9.png','froest6 1.png'] and match:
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
 for v in obj['vertices']:v[0]+=14;v[1]+=9.75

get=lambda n:next(m for m in candidate['maps'] if m['name']==n)
g=get('Ground');coll=get('Collsion');grass=get('Grass1');counter=0
def tile(entry,x,y,group='forest1-29'):
 global counter
 counter+=1
 return replace(dict(id='end-forest-r1:'+str(counter),cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),entries[(group,entry)])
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

# No new frame walls or cuts: this room is open above the original ground.
originalCollision=next(m for m in original['maps'] if m['name']=='Collsion')
occupied={(box(c)[0],box(c)[1]) for c in originalCollision['cells']}
def intervals(vals):
 out=[]
 for v in sorted(vals):
  if out and abs(out[-1][1]-v)<1e-6:out[-1][1]=v+1
  else:out.append([v,v+1])
 return out
boundary=dict(left=intervals([172.75+i for i in range(23) if (283,172.75+i) not in occupied]),right=intervals([172.75+i for i in range(23) if (322,172.75+i) not in occupied]),top=intervals([x for x in range(283,323) if (x,194.75) not in occupied]),bottom=intervals([x for x in range(283,323) if (x,172.75) not in occupied]))
write('original-boundary-audit.json',dict(sourceCollisionCells=len(originalCollision['cells']),cameraBoundary=[283,172.75,323,195.75],openIntervals=boundary,fullSourceRetained=True,candidateOffset=[14,9.75],meaning='Camera edges include open sky and fall space, not inferred standard ports'))
# The left landing already has original top-edge tiles; preserve continuous
# grass and flowers at the seam, without inventing black extension columns.
plan=dict(version='r1',status='candidate-await-review',roomId='wwr-forest-fdaecf5e5fc11fc2',legacyRoomId=RID,sceneGuid='c6e7c3ddda3c405e926eb8c6bfee761f',reviewFrame=[280,166.75,48,29],targetFrame=[294,176.5,48,29],targetFramePurpose='full-source art/render bounds only; not a formal RoomDefinition resize',formalRoomFrameUnchanged=[297,173,84,24],rigidTransformFromMountain=[14,9.75],ports=[dict(key='original-left-open-region',originalRange=boundary['left'],targetRange=[[a+9.75,b+9.75] for a,b in boundary['left']],targetBoundaryX=297,landingHeight=186.5,status='original opening and landing kept; meets approved WindAboveMantis landing at y186.5'),dict(key='original-right-open-region',originalRange=boundary['right'],targetRange=[[a+9.75,b+9.75] for a,b in boundary['right']],status='original open area above high ledge retained')],sky='original open sky preserved; no roof added',fallArea='original lower gap and death region retained',newPortCuts=[],newCollisionCells=0,unityWritten=False,webWritten=False)
write('candidate-native.json',candidate);write('candidate-plan.json',plan);write('candidate-mapping.json',dict(records=records,pending=pending));write('geometry-changes.json',dict(originalColliderEdits=0,newCollisionCells=0,removedCollisionCells=0))
old=render(original,plan['reviewFrame'],22);new=render(candidate,plan['targetFrame'],22)
old.save(E/'original-gameplay.png');new.save(E/'candidate-gameplay.png')
board('comparison.png','森林尽头 · 老项目原版 / 新瓦片候选',old,new,'Mountain 原版（含镜头外底部内容）','候选：原出入口、终点木台与坠落区域保持','开放天空不封顶；仅整理真实素材与图层。未写入Unity / 网页。')
board('left-interface.png','左侧接入地形 · 原版 / 候选',render(original,[280,172.75,12,10],35),render(candidate,[294,182.5,12,10],35),'原版','候选：保留原踏面、草皮与枯木','原位置关系不变，接缝边缘不用黑块截断草皮。')
board('finish-platform.png','终点木台 · 原版 / 候选',render(original,[298,166.75,15,20],27),render(candidate,[312,176.5,15,20],27),'原版','候选：枝叶、木块、终点旗保持','不改原碰撞、奖励/终点身份或行为。')
neighbor=read(R/'docs/implementation/evidence/wind-above-mantis-mouth-polish-r2-20261107/candidate-native.json')
pair={'maps':neighbor['maps']+candidate['maps'],'sprites':neighbor['sprites']+candidate['sprites']}
im=render(pair,[290,181.5,16,13],40);draw=ImageDraw.Draw(im);draw.line((7*40,0,7*40,13*40),fill='#dbbb77',width=2);im.save(E/'paired-left-art.png')
print('Built EndOfForest: ground',len(g['cells']),'collision',len(coll['cells']),'wood decor',len(decor),'moss',len(moss),'pending',len(pending),'boundary',boundary)

