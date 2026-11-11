from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,shutil
R=Path.cwd();P=R/'docs/implementation/evidence/wind-above-mantis-preview-20261107';E=R/'docs/implementation/evidence/wind-above-mantis-mouth-polish-r2-20261107';E.mkdir(exist_ok=True);A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
old=read(P/'candidate-native.json');d=copy.deepcopy(old);plan=read(P/'candidate-plan.json');cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');entries={(lib['id'],e['id']):e for lib in cat['libraries']+cat['manualGroups'] for e in lib['entries']};changes=[]
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
def box(c):
 v=c['vertices'];return [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)]
def skin(c,group,entry):
 q=copy.deepcopy(c);e=entries[(group,entry)];p=R/e['unitySprite'];iw,ih=Image.open(p).size;x,y,w,h=e['rectBottomLeft'];assert w==h==10
 q.update(texture=str(p),uv=[[x/iw,(y+h)/ih],[(x+w)/iw,(y+h)/ih],[x/iw,y/ih],[(x+w)/iw,y/ih]],sprite=e['targetSprite'],candidateEntry=entry,candidateGroup=group,candidateAtlasRect=e['rectBottomLeft']);return q
targets={(255,179.5):'forest2_10',(255,184.5):'forest2_67',(296,185.5):'forest2_9'}
g=get(d,'Ground')
for i,c in enumerate(g['cells']):
 b=box(c);entry=targets.get((b[0],b[1]))
 if entry:
  g['cells'][i]=skin(c,'forest1-29',entry);changes.append(dict(kind='rim-continuation',id=c['id'],bounds=b,fromEntry=c.get('candidateEntry'),toEntry=entry))
assert len(changes)==3
trim=dict(id=plan['legacyRoomId']+'/mouth-art-r2',name='Original mouth natural trim',active=True,enabled=True,order=100,colliderType='None',cells=[])
for x,y,group,entry in [(255,179.5,'forest-grass-overlay-29','forest-grass-overlay-29.edge-top'),(255,180.5,'forest-moss-fragments','forest2_40'),(296,185.5,'forest-grass-overlay-29','forest-grass-overlay-29.edge-top'),(296,186.5,'forest-moss-fragments','forest2_42'),(255,183.6,'forest-moss-grey','forest2_47'),(256,183.6,'forest-moss-grey','forest2_49')]:
 q=skin(dict(id='wind-mouth-trim:'+str(len(trim['cells'])),cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),group,entry);trim['cells'].append(q);changes.append(dict(kind='separate-native-decoration',x=x,y=y,group=group,entry=entry))
d['maps'].append(trim)
plan.update(version='r2-mouth-art',parentCandidate='../wind-above-mantis-preview-20261107/candidate-native.json',polish=dict(scope='left lower rim, left upper rim, right landing rim',nativeGroundReskins=3,nativeDecorationTiles=6,geometryChanged=False,collisionChanged=False,portsChanged=False))
write('candidate-native.json',d);write('candidate-plan.json',plan);write('art-changes.json',changes)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,fr,s):
 q=copy.deepcopy(data)
 for obj in q['maps']+q['sprites']:obj['layerValue']=0
 for obj in q['sprites']:
  if 'ReBirthArea' in obj['name']:obj['enabled']=False
 ns['S']=s;return ns['render'](q,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(n,title,a,b,labels):
 w,h=a.size;im=Image.new('RGB',(w*2+60,h+115),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,10),title,font=font(24),fill='#dce7d9')
 for x,img,t in [(20,a,labels[0]),(w+40,b,labels[1])]:dr.text((x,48),t,font=font(18),fill='#b7d596');im.paste(img,(x,80))
 im.save(E/n)
board('left-before-after.png','左口：地面草皮与洞顶边缘接到画面外',render(old,[255,178.5,7,9],48),render(d,[255,178.5,7,9],48),['修整前','修整后（开口与碰撞不变）'])
board('right-before-after.png','右侧地面：补齐草皮与边缘纹理',render(old,[291,183.5,6,5],52),render(d,[291,183.5,6,5],52),['修整前','修整后（开放区域保持）'])
before=render(old,plan['targetFrame'],24);after=render(d,plan['targetFrame'],24);after.save(E/'candidate-gameplay.png')
board('candidate-before-after.png','螳螂上方的风 · 接口美术修整',before,after,['r1候选','r2：边缘与草皮连续延伸'])
board('comparison.png','螳螂上方的风 · 老项目原版 / r2候选',render(read(P/'original-native.json'),plan['reviewFrame'],24),after,['Mountain原版','r2：原通道保持，接口纹理修整'])
assert old['sprites']==d['sprites']
for m in old['maps']:
 q=next(q for q in d['maps'] if q['id']==m['id'])
 if m['name']=='Ground':
  assert [(c['id'],c['vertices']) for c in m['cells']]==[(c['id'],c['vertices']) for c in q['cells']]
 else:assert q==m
assert plan['ports']==read(P/'candidate-plan.json')['ports']
for n,h in read(P/'protected-before.json').items():assert sha(R/n)==h,n
for name in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106','between-wall-dandelion-bottom-r3-20261107','platformless-jump-two-left-ports-r3-20261107']:
 folder=E.parent/name
 for n,h in read(folder/'approval.json')['files'].items():assert sha(folder/n)==h,(name,n)
write('checks.json',dict(passed=True,groundReskins=3,decorationTiles=6,groundGeometryAndIdsUnchanged=True,collisionUnchanged=True,hazardAndPlatformMapsUnchanged=True,spriteObjectsUnchanged=True,portPlanUnchanged=True,protectedFilesUnchanged=1385,unityWritten=False,webWritten=False,playTested=False))
write('parent-hashes.json',{n:sha(P/n) for n in ['candidate-native.json','candidate-plan.json','hazard-position-plan.json','object-position-plan.json','original-boundary-audit.json']});shutil.copy2(__file__,E/'reproduce.py')
print('Art-only polish complete: 3 rim tiles, 6 separate decoration tiles; geometry unchanged')
