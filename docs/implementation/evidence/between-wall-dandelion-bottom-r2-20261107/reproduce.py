from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,shutil
R=Path.cwd();P=R/'docs/implementation/evidence/between-wall-dandelion-preview-20261107';E=R/'docs/implementation/evidence/between-wall-dandelion-bottom-r2-20261107';E.mkdir(exist_ok=True)
A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
before=read(P/'candidate-native.json');d=copy.deepcopy(before);plan=read(P/'candidate-plan.json')
g=next(m for m in d['maps'] if m['name']=='Ground');added=[]
def box(c):
 v=c['vertices'];return [min(q[0] for q in v),min(q[1] for q in v),max(q[0] for q in v),max(q[1] for q in v)]
# Continue the ground that reaches the row immediately above the empty strip.
# This strip lies within the original fall-death band: visual continuation only,
# never a new landing floor or collision surface covering the fall route.
for c in g['cells']:
 b=box(c)
 if b[1]!=123.5 or b[0] in [255,296]:continue
 q=copy.deepcopy(c);q['id']=c['id']+':bottom-continuation-r2';q['sourceCell']=c['id'];q['cell']=[b[0],122.5,0]
 for v in q['vertices']:v[1]-=1
 q['candidateVisualOnly']=True;added.append(q)
d['maps'].append(dict(id=plan['legacyRoomId']+'/bottom-continuation-r2',name='Bottom body visual continuation',active=True,enabled=True,order=0,colliderType='None',cells=added))
plan.update(version='r2',parentCandidate='../between-wall-dandelion-preview-20261107/candidate-native.json',bottomContinuation=dict(yRange=[122.5,123.5],cells=len(added),visualOnly=True,reason='Complete the missing bottom row under existing ground; original fall hazard and collision remain unchanged'))
write('candidate-native.json',d);write('candidate-plan.json',plan);write('bottom-changes.json',added)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,frame,scale):
 data=copy.deepcopy(data)
 for m in data['maps']+data['sprites']:m['layerValue']=0
 for s in data['sprites']:
  if '/ReBirthArea' in s['name']:s['enabled']=False
 ns['S']=scale;return ns['render'](data,frame)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(n,title,left,right,labels):
 w,h=left.size;im=Image.new('RGB',(w*2+60,h+120),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,10),title,font=font(24),fill='#dbe7d4')
 for x,img,label in [(20,left,labels[0]),(w+40,right,labels[1])]:dr.text((x,48),label,font=font(18),fill='#b7d596');im.paste(img,(x,80))
 im.save(E/n)
new=render(d,plan['gameplayTargetFrame'],24);new.save(E/'candidate-gameplay.png')
board('comparison.png','墙间蒲公英 · 原版 / 底部补齐候选',render(read(P/'original-native.json'),plan['gameplayReviewFrame'],24),new,['Mountain 原版','r2：底部主体向下延伸一格'])
board('bottom-before-after.png','底部一行补齐 · 局部对照',render(before,[255,122.5,42,7],24),render(d,[255,122.5,42,7],24),['调整前','补齐后（原坠落通道保留）'])
render(d,plan['targetFrame'],20).save(E/'candidate-full-frame.png')
assert d['maps'][:-1]==before['maps'] and d['sprites']==before['sprites']
assert len(added)==11
for c in added:
 p=next(c0 for c0 in g['cells'] if c0['id']==c['sourceCell']);assert c['uv']==p['uv'] and c['texture']==p['texture']
 assert box(c)==[box(p)[0],122.5,box(p)[2],123.5]
for f,h in read(P/'protected-before.json').items():assert sha(R/f)==h,f
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106']:
 folder=E.parent/name
 for f,h in read(folder/'approval.json')['files'].items():assert sha(folder/f)==h,(name,f)
write('checks.json',dict(passed=True,addedVisualContinuationCells=11,sourcePixelUVsReused=True,bodyCollisionUnchanged=True,hazardsUnchanged=True,platformsAndActorsUnchanged=True,portsUnchanged=True,r1MapsUnchanged=True,protectedFilesUnchanged=1385,unityWritten=False,webWritten=False,playTested=False))
write('parent-hashes.json',{n:sha(P/n) for n in ['candidate-native.json','candidate-plan.json','hazard-position-plan.json','object-position-plan.json']})
shutil.copy2(__file__,E/'reproduce.py')
print('r2 saved: 11 bottom continuation tiles, original collision / hazards unchanged')
