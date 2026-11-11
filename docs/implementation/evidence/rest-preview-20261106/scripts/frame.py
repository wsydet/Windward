from pathlib import Path
import json,copy,hashlib
from PIL import Image,ImageDraw,ImageFont
R=Path.cwd();E=R/'docs/implementation/evidence/rest-preview-20261106';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';L=R/'docs/implementation/evidence/dandelionbounce-left-seam-preview-20261106';RID='forest/572031565'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
original=read(E/'original-native.json');candidate=read(E/'candidate-native.json');dandelion=read(L/'DandelionBounce-candidate-native.json');changes=[]
sourcecells={c['id']:c for m in original['maps'] for c in m['cells']}
def box(c):
 v=c['vertices'];return [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)]
def clip(c):
 x,y,X,Y=box(c);xx=max(x,202);yy=max(y,93.75);XX=min(X,244);YY=min(Y,117.75)
 if xx>=XX or yy>=YY:
  changes.append(dict(id=c['id'],action='outside-review-frame',bounds=[x,y,X,Y]));return None
 if [x,y,X,Y]==[xx,yy,XX,YY]:return c
 q=copy.deepcopy(c)
 for i,v in enumerate(q['vertices']):
  vx,vy=v[:2];nx=max(xx,min(XX,vx));ny=max(yy,min(YY,vy));u,w=c['uv'][i]
  j=next(j for j,p in enumerate(c['vertices']) if p[0]!=vx and p[1]==vy);k=next(j for j,p in enumerate(c['vertices']) if p[1]!=vy and p[0]==vx)
  q['uv'][i]=[u+(nx-vx)*(c['uv'][j][0]-u)/(c['vertices'][j][0]-vx)+(ny-vy)*(c['uv'][k][0]-u)/(c['vertices'][k][1]-vy),w+(nx-vx)*(c['uv'][j][1]-w)/(c['vertices'][j][0]-vx)+(ny-vy)*(c['uv'][k][1]-w)/(c['vertices'][k][1]-vy)];v[0]=nx;v[1]=ny
 changes.append(dict(id=c['id'],action='boundary-uv-clip',before=[x,y,X,Y],after=box(q)));return q
candidate['maps']=[m for m in candidate['maps'] if m['id'].startswith(RID+'/') or m['name'] in ['tree','tree1']]
for m in candidate['maps']:
 if m['name'] in ['tree','tree1']:m['order']=-305 if m['name']=='tree' else -304
candidate['sprites']=[s for s in candidate['sprites'] if s['name'].startswith('LevelChip-Rest/')]
for m in candidate['maps']:m['cells']=[q for c in m['cells'] if (q:=clip(c)) is not None]
ground=next(m for m in candidate['maps'] if m['name']=='Ground');collision=next(m for m in candidate['maps'] if m['name']=='Collsion');platform=next(m for m in candidate['maps'] if m['name']=='Platform')
decor=[c for c in ground['cells'] if Path(sourcecells[c['id']]['texture']).name=='forest10.png']
ground['cells']=[c for c in ground['cells'] if c not in decor]
candidate['maps'].append(dict(id=RID+'/ground-wood-decoration',name='Ground wood decoration',active=True,enabled=True,order=100,cells=decor))
assert len(decor)==16
removed=[c for c in platform['cells'] if box(c)[1]==94.75 and box(c)[0]<207]
assert len(removed)==2
platform['cells']=[c for c in platform['cells'] if c not in removed]
changes.extend(dict(id=c['id'],action='remove-left-two-platform-cells-for-return-gap',bounds=box(c)) for c in removed)
black=next(c for c in ground['cells'] if c.get('candidateEntry')=='forest2_0');col=collision['cells'][0]
side={204:next(c for c in ground['cells'] if box(c)[:2]==[204,94.75]),209:next(c for c in ground['cells'] if box(c)[:2]==[209,94.75])}
rects=[]
for x in range(202,244):
 if 205<=x<209:continue
 rects.append([x,93.75,1,1])
for x in (202,243):
 for y in range(23):rects.append([x,94.75+y,1,1])
for i,(x,y,w,h) in enumerate(rects):
 for m,src,tag in [(ground,black,'body'),(collision,col,'collision')]:
  q=copy.deepcopy(side[x] if tag=='body' and y==93.75 and x in side else src);q['id']=RID+'/perimeter-'+tag+':'+str(i);q['vertices']=[[x,y+h,0],[x+w,y+h,0],[x,y,0],[x+w,y,0]];q['cell']=[x-223,y-106,0];q['candidateNew']=True;m['cells'].append(q)
 changes.append(dict(action='outer-black-perimeter',rect=[x,y,w,h],collision=True))
write('candidate-framed-native.json',candidate)
target=copy.deepcopy(candidate)
for obj in [c for m in target['maps'] for c in m['cells']]+target['sprites']:
 for v in obj['vertices']:v[0]+=11;v[1]+=9.75
write('candidate-target-world.json',target);write('DandelionBounce-paired-native.json',dandelion);write('geometry-changes.json',changes)
plan=dict(version='r1-rest-bottom-pair',status='candidate-await-user-review',roomId='wwr-forest-d25d19083cfa2aee',legacyRoomId=RID,reviewFrame=[202,93.75,42,24],targetFrame=[213,103.5,42,24],rigidTransformFromMountain=[11,9.75],route='Original bottom entrance -> stepped central tree rest area -> upper passage; secret space and flag retained',ports=[dict(key='Bottom/0',neighbor='DandelionBounce Top/4',anchor=[218,103.5],width=4,shaftX=[216,220],platformX=[218,220],platformTop=105.5,returnGapX=[216,218],status='paired-local-candidate'),dict(key='Top/3',neighbor='Crossroad Bottom/3',status='deferred-paired-review; original six-wide physical passage retained',originalPassageTargetX=[234,240],targetTop=127.5)],approvedLeftScopeUnchanged=True,removedPlatformCells=[c['id'] for c in removed],groundDecorationSeparated=len(decor),outerPerimeterRects=len(rects),unityWritten=False,webWritten=False)
write('candidate-plan.json',plan)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,frame,scale=24):
 d=copy.deepcopy(data)
 for m in d['maps']:m['layerValue']=0
 for s in d['sprites']:s['layerValue']=0
 ns['S']=scale;return ns['render'](d,frame)
old=render(original,plan['reviewFrame']);new=render(target,plan['targetFrame']);old.save(E/'original-room.png');new.save(E/'candidate-room.png')
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(name,title,left,right,labels,footer):
 w,h=left.size;b=Image.new('RGB',(w*2+60,h+150),'#10171d');g=ImageDraw.Draw(b);g.text((20,10),title,font=font(25),fill='#e5eeeb')
 for x,im,label in [(20,left,labels[0]),(w+40,right,labels[1])]:g.text((x,54),label,font=font(20),fill='#c6dda1');b.paste(im,(x,88))
 g.text((20,h+102),footer,font=font(17),fill='#b8c8cb');b.save(E/name)
board('comparison.png','休息处 · 老项目原版 / 新瓦片与接口候选',old,new,['Mountain 原版 · 原始玩法位置','候选 r1 · 外围补齐，入口保留上行与回落'],'树干、旗帜、检查点与右侧隐藏空间保留；只保存本地，未写入 Unity / 网页。')
pair=dict(maps=dandelion['maps']+target['maps'],sprites=dandelion['sprites']+target['sprites'])
oldpair=read(A/'forest-source-geometry.json')
for s in oldpair['sprites']:
 if s.get('source',{}).get('source')=='Assets/Prefab/Temp/ReBirthArea.prefab':s['enabled']=False
before=render(oldpair,[202,90.75,10,10],50);after=render(pair,[213,100.5,10,10],50)
before.save(E/'seam-before.png');after.save(E/'seam-after.png')
board('seam-comparison.png','蒲公英接力右上口 ↔ 休息处左下口',before,after,['原版 · 4 格平台铺满通道','候选 · 右 2 格平台 + 左 2 格回落缝'],'绿色侧壁连续，4 格实物口对齐；原上行路线保留。静态几何检查，尚未试玩。')
ann=after.copy();g=ImageDraw.Draw(ann);xy=lambda x,y:((x-213)*50,(110.5-y)*50)
g.line([xy(213,103.5),xy(225,103.5)],fill='#84a69f',width=2);g.line([xy(216,103.5),xy(220,103.5)],fill='#f3ce85',width=4)
g.text(xy(216,107),'2格回落    2格落脚',font=font(18),fill='#f3ce85');g.text(xy(213.2,104),'休息处',font=font(16),fill='#e4edda');g.text(xy(213.2,103.2),'蒲公英接力',font=font(16),fill='#e4edda');ann.save(E/'seam-annotated.png')
revealed=copy.deepcopy(target)
for m in revealed['maps']:
 if m['name']=='Secret':m['enabled']=False
render(revealed,plan['targetFrame']).save(E/'hidden-wall-revealed.png')
print('Rest candidate complete',len(ground['cells']),len(collision['cells']),len(platform['cells']))
