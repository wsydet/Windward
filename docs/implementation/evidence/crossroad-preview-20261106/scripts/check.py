from pathlib import Path
import json,copy,hashlib,re,shutil
from PIL import Image,ImageDraw,ImageFont
R=Path.cwd();E=R/'docs/implementation/evidence/crossroad-preview-20261106';P=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';L=R/'docs/implementation/evidence/dandelionbounce-left-seam-preview-20261106';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';RID='forest/1658144489';ROOM='wwr-forest-ace469229fdc7fa9'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
d=read(E/'candidate-native.json');old=read(E/'original-native.json');plan=read(E/'candidate-plan.json');approved=read(P/'Crossroad-bottom-candidate-native.json')
def box(c):
 v=c['vertices'];return tuple(round(z,6) for z in [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)])
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
get=lambda d,n:next(m for m in d['maps'] if m['name']==n)
g=get(d,'Ground');co=get(d,'Collsion');pl=get(d,'Platform');bs=[box(c) for c in co['cells']]
assert sorted(box(c) for c in g['cells'])==sorted(bs)
assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
# Freeze precisely the approved paired lower-mouth scope, including its adjacent tiles.
frozen=[233,127.5,245,130.5]
frozenCount=0
for m in approved['maps']:
 n=next(q for q in d['maps'] if q['id']==m['id'])
 for c in m['cells']:
  if overlap(box(c),frozen):
   assert c in n['cells'],(m['name'],c['id']);frozenCount+=1
assert not [b for b in bs if overlap(b,[240,127.5,244,129.5])]
assert not [c for c in pl['cells'] if overlap(box(c),[242,127.5,244,130.5])]
samples=[]
for p in plan['ports'][1:]:
 lo,hi=p['range'];left=p['side']=='left';mouth=[213,lo,215,hi] if left else [253,lo,255,hi]
 assert not [b for b in bs if overlap(b,mouth)],p['key']
 xs=[213.5,214.5,215.5,216.5] if left else [254.5,253.5,252.5,251.5]
 for i,x in enumerate(xs):
  foot=lo if i<2 else p['innerFloor'] if i==2 else p['oldFloor'];body=[x-.5,foot+.001,x+.5,foot+1.75]
  assert not [b for b in bs if overlap(b,body)],(p['key'],x,foot)
  supports=[b for b in bs+[box(c) for c in pl['cells']] if b[0]<=x<=b[2] and abs(b[3]-foot)<1e-6]
  assert supports,(p['key'],x,foot,'unsupported')
  samples.append(dict(port=p['key'],x=x,floor=foot,width=1,height=1.75,clear=True,supported=True))
# Compare original object and secret-wall geometry after the sole room translation.
assert len(old['sprites'])==len(d['sprites'])
for s,q in zip(old['sprites'],d['sprites']):
 assert s['id']==q['id'] and s['source']==q['source'] and s['texture']==q['texture']
 assert tuple(round(v+t,6) for v,t in zip(box(s),(11,9.75,11,9.75)))==box(q)
os=get(old,'Secret');ds=get(d,'Secret');assert len(os['cells'])==len(ds['cells'])==19
for s in os['cells']:
 q=next(q for q in ds['cells'] if q['id']==s['id']);assert tuple(round(v+t,6) for v,t in zip(box(s),(11,9.75,11,9.75)))==box(q)
for folder in (P,L):
 for n,h in read(folder/'approval.json')['files'].items():assert sha(folder/n)==h,(folder,n)
protected=read(E/'protected-before.json')
for n,h in protected.items():assert sha(R/n)==h,n
# Preserve exact current identities and behavior payloads for later batch writeback.
data=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data';refs={}
for name in ['mechanisms','pickups']:
 doc=read(data/(name+'.json'));refs[name]=[q for q in doc.get('items',[]) if q.get('roomId')==ROOM]
write('preserved-current-identities.json',refs)
root=R/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest';roomnames={}
for p in root.rglob('*.asset'):
 text=p.read_text(encoding='utf-8-sig');m=re.search(r'_roomId: (\S+)',text)
 if m:roomnames[m[1]]=p.parent.name if p.stem=='Room' else p.stem
graph=(root/'Forest_Graph.asset').read_text(encoding='utf-8');deps=[]
for block in graph.split('  - fromRoom: ')[1:]:
 lines=block.splitlines();obj={'fromRoom':lines[0].strip()}
 for line in lines[1:5]:
  k,v=line.strip().split(': ',1);obj[k]=v
 if ROOM in (obj.get('fromRoom'),obj.get('toRoom')):
  outgoing=obj['fromRoom']==ROOM;dep=dict(port=obj['fromPort'] if outgoing else obj['toPort'],neighbor=roomnames.get(obj['toRoom'] if outgoing else obj['fromRoom']),neighborRoomId=obj['toRoom'] if outgoing else obj['fromRoom'],neighborPort=obj['toPort'] if outgoing else obj['fromPort'],bidirectional=obj.get('bidirectional')=='1',status='approved-local-pair' if 'Bottom/3'==(obj['fromPort'] if outgoing else obj['toPort']) else 'neighbor-full-adaptation-pending');deps.append(dep)
write('neighbor-dependencies.json',deps)
for p in plan['ports']:
 p['neighbor']=next((q for q in deps if q['port']==p['key']),None)
plan['sidePortImplementationNote']='Local art/collision preview uses 4-cell physical mouths centered on registered side slots. Current C# v7 Aperture side span is still 7 cells; explicit port/writeback compatibility must be resolved during adoption, not silently claimed complete.'
write('candidate-plan.json',plan)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns);ns['S']=25
def render(d,fr):
 q=copy.deepcopy(d)
 for v in q['maps']+q['sprites']:v['layerValue']=0
 for s in q['sprites']:
  if 'ReBirthArea' in s['name']:s['enabled']=False
 return ns['render'](q,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
im=Image.new('RGB',(1100,1050),'#10171d');dr=ImageDraw.Draw(im)
for i,p in enumerate(plan['ports'][1:]):
 x=20+(i%2)*550;y=15+(i//2)*345;tx=213 if p['side']=='left' else 245;ty=p['center']-5
 a=render(old,[tx-11,ty-9.75,10,10]);b=render(d,[tx,ty,10,10]);dr.text((x,y),p['key']+' · 原版 / 候选',font=font(21),fill='#d2deb7');im.paste(a,(x,y+35));im.paste(b,(x+265,y+35));dr.text((x,y+295),'4格实物口；邻关 '+str(p['neighbor']['neighbor'] if p['neighbor'] else '未查到'),font=font(15),fill='#b5c6c4')
im.save(E/'side-ports-comparison.png')
checks=dict(passed=True,scope='static local candidate checks; not Play or full-route reachability',bodyCells=len(g['cells']),bodyCollisionEqual=True,duplicateCollisionOverlaps=0,sideMouths=6,sidePhysicalWidth=4,sideSlotCenters=[p['center'] for p in plan['ports'][1:]],standingSamples=samples,approvedBottomCellsUnchanged=frozenCount,originalSpriteObjectCount=len(d['sprites']),originalSecretCells=19,originalGameplayObjectPositions='uniform (+11,+9.75), no individual displacement',groundWoodDecorationCells=36,mossOverlayCells=len(get(d,'Moss overlay')['cells']),protectedFilesUnchanged=len(protected),approvedFilesUnchanged=True,unityWritten=False,webWritten=False,playTested=False,sidePortFormalImplementationPending=True)
write('checks.json',checks)
for n in ['comparison.png','sections.png','side-ports-comparison.png','candidate-full-frame.png','ports-annotated.png']:
 with Image.open(E/n) as im:im.verify()
(E/'scripts').mkdir(exist_ok=True)
for p in (R/'.utmp/crossroad-preview-20261106').glob('*'):
 if p.suffix in ['.py','.mjs']:shutil.copy2(p,E/'scripts'/p.name)
print(json.dumps({k:v for k,v in checks.items() if k!='standingSamples'},ensure_ascii=False))
