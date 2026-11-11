from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/travel-with-mantis-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';RID='forest/1128353692'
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
original=dict(maps=[copy.deepcopy(m) for m in src['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']],sprites=[copy.deepcopy(s) for s in src['sprites'] if s['name'].startswith('LevelChip-Travel with Mantis/')])
original=clipdata(original,[162,126.75,44,27]);write('original-native.json',original);candidate=copy.deepcopy(original);decor=[];moss=[]
for m in candidate['maps']:
 own=m['id'].startswith(RID+'/');out=[]
 for c in m['cells']:
  if not own:out.append(c);continue
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   leafy=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if leafy:
    trim=replace(c,leafy['record']);trim['id']=c['id']+':moss-overlay';trim['sourceBodyCell']=c['id'];moss.append(trim)
  if m['name']=='Ground' and match and (c.get('sprite')=='forest2_0' or box(c)[0] in [163,202]):
   pick=next((q for q in match if q['group']=='forest1-29'),match[0]);q=replace(c,pick['record']);records.append(dict(id=c['id'],mode='manual-original-continuation',group=pick['group'],entry=pick['entry'],reason='Keep original black continuation and flat interface rim; do not outline the crop boundary'))
  elif m['name']=='Ground' and Path(c['texture']).name in ['forest9.png','froest6 1.png'] and match:
   pick=next(q for q in match if q['group']==('forest-rock-29' if Path(c['texture']).name=='froest6 1.png' else 'forest1-29'))
   q=replace(c,pick['record']);records.append(dict(id=c['id'],mode='manual-material-boundary',group=pick['group'],entry=pick['entry'],reason='Preserve original right forest/stone seam and textured strips inside continuous collision'))
  elif rule and rule['unsupported'] is None and Path(c['texture']).name not in ['froest7.png','froest5.png','forest8.png']:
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
 for v in obj['vertices']:v[0]+=10;v[1]+=9.75

get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
occupied={(box(c)[0],box(c)[1]) for c in get(original,'Collsion')['cells']}
def intervals(values):
 out=[]
 for v in sorted(values):
  if out and abs(out[-1][1]-v)<1e-6:out[-1][1]=v+1
  else:out.append([v,v+1])
 return out
boundary=dict(left=intervals([128.75+i for i in range(24) if (163,128.75+i) not in occupied]),right=intervals([128.75+i for i in range(24) if (202,128.75+i) not in occupied]),top=intervals([x for x in range(163,203) if (x,151.75) not in occupied]),bottom=intervals([x for x in range(163,203) if (x,128.75) not in occupied]))
write('original-boundary-audit.json',dict(sourceCollisionCells=368,sourceCollisionBounds=[163,128.75,203,152.75],openIntervals=boundary,candidateOffset=[10,9.75],meaning='Actual original collision boundary openings; no inferred top/bottom doors'))
plan=dict(version='r1',status='candidate-await-review',roomId='wwr-forest-dfbe1907e814fd54',legacyRoomId=RID,sceneGuid='1025b7ed508d49348c4b6e754bd1ef7c',reviewFrame=[162,126.75,44,27],targetFrame=[172,136.5,44,27],targetFramePurpose='Full source art review including off-camera foliage and lower hazard; not a new room boundary',formalRoomFrameUnchanged=[171,125,42,48],rigidTransformFromMountain=[10,9.75],translationReason='Proposed same vertical translation as approved Crossroad candidate; original internal distances preserved. Formal current object offset is +10,+7.875; proposed delta +0,+1.875 is local candidate only.',ports=boundary,framePairingStatus='pending; original right upper and lower passages kept, compare to approved Crossroad without moving doors',newPortCuts=[],newCollisionCells=0,unityWritten=False,webWritten=False)
write('original-native.json',original);write('candidate-native.json',candidate);write('candidate-plan.json',plan);write('candidate-mapping.json',dict(records=records,pending=pending));write('geometry-changes.json',dict(originalColliderEdits=0,newCollisionCells=0,removedCollisionCells=0,uniformTranslation=[10,9.75]))
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,fr,s):
 q=copy.deepcopy(data)
 for obj in q['maps']+q['sprites']:obj['layerValue']=0
 for obj in q['sprites']:
  if 'ReBirthArea' in obj['name']:obj['enabled']=False
 ns['S']=s;return ns['render'](q,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(name,title,a,b,labels,footer):
 w,h=a.size;im=Image.new('RGB',(w*2+60,h+140),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,10),title,font=font(25),fill='#dce6da')
 for x,img,t in [(20,a,labels[0]),(w+40,b,labels[1])]:dr.text((x,50),t,font=font(18),fill='#b6d496');im.paste(img,(x,82))
 dr.text((20,h+102),footer,font=font(16),fill='#bac4c9');im.save(E/name)
old=render(original,plan['reviewFrame'],24);new=render(candidate,plan['targetFrame'],24)
old.save(E/'original-gameplay.png');new.save(E/'candidate-gameplay.png')
board('comparison.png','螳螂同行 · 老项目原版 / 新瓦片候选',old,new,['Mountain 原版','候选：原通道、机关和玩法间距保持'],'荆棘位于主体后；黑色内部和石质分界保留；隐藏墙按主体邻域衔接。仅本地候选。')
board('spike-route.png','蘑菇与螳螂路线 · 原版 / 候选',render(original,[175,130.75,22,10],35),render(candidate,[185,140.5,22,10],35),['原版','候选：伤害范围与落脚面不移动'],'荆棘只调整显示层，保留原伤害几何；不增加踏板或填平凹槽。')
board('right-passages.png','右侧双通道与隐藏区 · 原版 / 候选',render(original,[194,131.75,11,21],32),render(candidate,[204,141.5,11,21],32),['原版','候选：原上下两个通道保持'],'隐藏区的消隐行为和贴纸身份保留；接口仍需与岔路长段成对审阅。')
# Expose the hidden collectible only in a separate explanation view.
revealed=copy.deepcopy(candidate);get(revealed,'Secret')['enabled']=False
board('secret-wall.png','隐藏区 · 正常遮挡 / 消隐后的示意',render(candidate,[204,152.5,10,10],40),render(revealed,[204,152.5,10,10],40),['隐藏墙显示','仅预览隐藏墙消隐后的贴纸'],'右图只关闭预览层，不改变隐藏墙触发、贴纸或正式场景。')
neighbor=read(R/'docs/implementation/evidence/crossroad-mouth-polish-20261107/candidate-native.json')
pair={'maps':candidate['maps']+neighbor['maps'],'sprites':candidate['sprites']+neighbor['sprites']}
im=render(pair,[207,141.5,12,22],36);dr=ImageDraw.Draw(im);dr.line((6*36,0,6*36,22*36),fill='#e2c37b',width=2);im.save(E/'right-neighbor-audit.png')
print('Built',len(get(candidate,'Ground')['cells']),'ground,',len(get(candidate,'Collsion')['cells']),'collision,',len(candidate['sprites']),'sprites; boundaries',boundary,'pending',len(pending))

