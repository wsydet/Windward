from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib
R=Path.cwd();P=R/'docs/implementation/evidence/crossroad-preview-20261106';E=R/'docs/implementation/evidence/crossroad-mouth-polish-20261107';E.mkdir(exist_ok=True);A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
old=read(P/'candidate-native.json');d=copy.deepcopy(old);plan=read(P/'candidate-plan.json');ports=plan['ports'][1:];cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');entries={(g['id'],e['id']):e for g in cat['libraries']+cat['manualGroups'] for e in g['entries']};changes=[];counter=0
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)])
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
def crop(c,b):
 q=copy.deepcopy(c);xx,yy,XX,YY=b
 for i,v in enumerate(q['vertices']):
  vx,vy=v[:2];nx=max(xx,min(XX,vx));ny=max(yy,min(YY,vy));u,w=c['uv'][i];j=next(j for j,p in enumerate(c['vertices']) if p[0]!=vx and p[1]==vy);k=next(j for j,p in enumerate(c['vertices']) if p[1]!=vy and p[0]==vx)
  q['uv'][i]=[u+(nx-vx)*(c['uv'][j][0]-u)/(c['vertices'][j][0]-vx)+(ny-vy)*(c['uv'][k][0]-u)/(c['vertices'][k][1]-vy),w+(nx-vx)*(c['uv'][j][1]-w)/(c['vertices'][j][0]-vx)+(ny-vy)*(c['uv'][k][1]-w)/(c['vertices'][k][1]-vy)];v[0]=nx;v[1]=ny
 return q
def tex(c,group,entry):
 q=copy.deepcopy(c);e=entries[(group,entry)];p=R/e['unitySprite'];iw,ih=Image.open(p).size;x,y,w,h=e['rectBottomLeft'];assert (w,h)==(10,10)
 q['texture']=str(p);q['uv']=[[x/iw,(y+h)/ih],[(x+w)/iw,(y+h)/ih],[x/iw,y/ih],[(x+w)/iw,y/ih]];q['sprite']=e['targetSprite'];q['candidateEntry']=e['id'];q['candidateAtlasRect']=e['rectBottomLeft'];q['candidateGroup']=group;return q
def tile(group,entry,x,y):
 global counter
 counter+=1;return tex(dict(id='crossroad-mouth-polish:'+str(counter),cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1],candidateNew=True),group,entry)
bs=[box(c) for n in ['Ground','Secret'] for c in get(d,n)['cells']]
def occupied(x,y):
 # Exterior is a continuation, not a freestanding block to outline.
 if x<213 or x>=255:return True
 return any(a<=x<A and b<=y<B for a,b,A,B in bs)
def near(c,p):
 x,y,X,Y=box(c);a,b,A,B=p['changedRegion'];return x>=a and X<=A and y>=b and Y<=B
# Re-skin native unit rectangles by pixel rows, so half-cell risers receive only
# the exposed part of the original corner sprite. No scaling, new palette or physics.
out=[]
for c in get(d,'Ground')['cells']:
 p=next((p for p in ports if near(c,p)),None);x,y,X,Y=box(c)
 if not p or abs(X-x-1)>1e-6 or abs(Y-y-1)>1e-6:out.append(c);continue
 upper=not occupied(x+.5,Y+.01);lower=not occupied(x+.5,y-.01)
 idx=ports.index(p)+int(x)
 base=('forest2_'+str([9,10,11,8][idx%4])) if upper else ('forest2_'+str([65,66,67][idx%3])) if lower else 'forest2_0'
 choices=[]
 for row in range(10):
  cy=Y-(row+.5)/10;left=not occupied(x-.01,cy);right=not occupied(X+.01,cy)
  entry=base
  if left or right:
   if upper:entry='forest2_7' if left else 'forest2_4'
   elif lower:entry='forest2_3' if left else 'forest2_5'
   else:entry='forest2_'+str([53,54,55][idx%3] if left else [52,50,51][idx%3])
  choices.append(entry)
 if len(set(choices))==1:
  q=tex(c,'forest1-29',choices[0]);out.append(q)
 else:
  start=0
  while start<10:
   end=start+1
   while end<10 and choices[end]==choices[start]:end+=1
   q=tex(c,'forest1-29',choices[start]);q=crop(q,[x,round(Y-end/10,6),X,round(Y-start/10,6)]);q['id']=c['id']+':skin-'+str(start)+'-'+str(end);q['sourceBodyCell']=c['id'];out.append(q);start=end
 if c.get('candidateEntry')!=base or len(set(choices))>1:changes.append(dict(kind='native-edge-reskin',source=c['id'],bounds=box(c),pixelRowEntries=choices))
get(d,'Ground')['cells']=out
# Replace only the grass decorations added by the previous three-column patch.
grass=get(d,'Grass');removed=[c for c in grass['cells'] if c.get('candidateNew') and any(near(c,p) or (p['changedRegion'][0]<=box(c)[0]<p['changedRegion'][2] and abs(box(c)[1]-(p['range'][0] if box(c)[0] in ([213,214] if p['side']=='left' else [253,254]) else p['innerFloor']))<1e-5) for p in ports)]
grass['cells']=[c for c in grass['cells'] if c not in removed]
trim=dict(id='forest/1658144489/mouth-natural-trim-r2',name='Mouth natural trim',active=True,enabled=True,order=100,cells=[]);d['maps'].append(trim)
for pi,p in enumerate(ports):
 xs=[213,214,215] if p['side']=='left' else [254,253,252];lo,hi=p['range']
 for i,x in enumerate(xs):
  floor=lo if i<2 else p['innerFloor'];ceil=hi if i<2 else max(hi,p['oldFloor']+4)
  leftAir=not occupied(x-.01,floor-.05);rightAir=not occupied(x+1.01,floor-.05)
  edge='outer-top-left' if leftAir else 'outer-top-right' if rightAir else 'edge-top'
  trim['cells'].append(tile('forest-grass-overlay-29','forest-grass-overlay-29.'+edge,x,floor-1))
  # Sparse native fragments: avoid the former repeated three identical clumps.
  fragment=[40,42,41,39,42,40][(pi*2+i)%6]
  trim['cells'].append(tile('forest-moss-fragments','forest2_'+str(fragment),x,floor))
  # Overlap into the cliff by one pixel to anchor native hanging moss to its rim.
  if i>0 or pi%2==0:
   entry=[47,44,49,43,48][(pi+i*2)%5]
   trim['cells'].append(tile('forest-moss-grey','forest2_'+str(entry),x,ceil-.9))
  changes.append(dict(kind='independent-trim',port=p['key'],x=x,floor=floor,ceiling=ceil,grassShape=edge,fragment=fragment))
# Preserve hard geometry and gameplay; new native crop mapping is explicit for adoption.
plan['version']='r2-mouth-natural-polish';plan['status']='candidate-await-review';plan['polish']=dict(date='2026-11-07',geometryChanged=False,collisionChanged=False,portPositionsChanged=False,scope='six modified three-column side-mouth patches',method='reuse original edge/corner variants, native pixel-row clipping, separate moss trim',generatedTextures=0)
write('candidate-native.json',d);write('candidate-plan.json',plan);write('art-changes.json',changes)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,fr,s):
 q=copy.deepcopy(data)
 for obj in q['maps']+q['sprites']:obj['layerValue']=0
 for obj in q['sprites']:
  if 'ReBirthArea' in obj['name']:obj['enabled']=False
 ns['S']=s;return ns['render'](q,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
im=Image.new('RGB',(1340,1260),'#10171d');draw=ImageDraw.Draw(im)
for i,p in enumerate(ports):
 px=20+(i%2)*670;py=16+(i//2)*415;tx=213 if p['side']=='left' else 245;ty=p['center']-5
 draw.text((px,py),p['key']+' · 修整前 / 修整后',font=font(23),fill='#d0dfb9')
 im.paste(render(old,[tx,ty,10,10],30),(px,py+40));im.paste(render(d,[tx,ty,10,10],30),(px+320,py+40));draw.text((px,py+355),'原入口、台阶碰撞与净空保持；仅修整边角与苔藓',font=font(17),fill='#b9c8c4')
im.save(E/'mouths-before-after.png')
oldim=render(old,plan['gameplayTargetFrame'],20);newim=render(d,plan['gameplayTargetFrame'],20);newim.save(E/'candidate-gameplay.png')
b=Image.new('RGB',(1740,1350),'#10171d');dr=ImageDraw.Draw(b);dr.text((20,12),'岔路长段 · 出入口美术修整前 / 后',font=font(27),fill='#e0e9e2')
for x,p,label in [(20,oldim,'上一版候选'),(880,newim,'自然边角与苔藓修整')]:dr.text((x,54),label,font=font(21),fill='#c0d89f');b.paste(p,(x,88))
dr.text((20,1310),'仅本地候选，机关与碰撞不变。底口已确认接缝未修改。',font=font(19),fill='#b9c8c4');b.save(E/'comparison.png')
render(d,plan['targetFrame'],20).save(E/'candidate-full-frame.png')
write('source-fingerprints.json',{str((P/n).relative_to(R)):hashlib.sha256((P/n).read_bytes()).hexdigest() for n in ['candidate-native.json','candidate-plan.json','checks.json']})
print('art changes',len(changes),'old trims removed',len(removed),'new trim pieces',len(trim['cells']))
