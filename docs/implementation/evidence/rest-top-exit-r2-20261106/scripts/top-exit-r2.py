from pathlib import Path
import copy,json,hashlib
from PIL import Image
R=Path.cwd();P=R/'docs/implementation/evidence/rest-preview-20261106';E=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';E.mkdir(exist_ok=True);A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
rest=read(P/'candidate-target-world.json');source=read(A/'forest-source-geometry.json');cross=dict(maps=[copy.deepcopy(m) for m in source['maps'] if m['id'].startswith('forest/1658144489/')],sprites=[copy.deepcopy(s) for s in source['sprites'] if s['name'].startswith('LevelChip-Crossroad/')]);changes=[]
for m in cross['maps']:
 m['order']={'Ground':0,'Background1':-298,'Background2':-299,'Platform':10,'Grass':100,'Grass1':100,'Grass2':100,'Tilemap':-50,'Secret':450}.get(m['name'],m['order'])
for obj in [c for m in cross['maps'] for c in m['cells']]+cross['sprites']:
 for v in obj['vertices']:v[0]+=11;v[1]+=9.75
write('Crossroad-before-native.json',cross)
def box(c):
 v=c['vertices'];return [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)]
def overlap(a,b):return min(a[2],b[2])>max(a[0],b[0])+1e-6 and min(a[3],b[3])>max(a[1],b[1])+1e-6
def get(d,n):return next(m for m in d['maps'] if m['name']==n)
rg=get(rest,'Ground');rc=get(rest,'Collsion');rp=get(rest,'Platform');cg=get(cross,'Ground');cc=get(cross,'Collsion');cp=get(cross,'Platform')
black=next(c for c in rg['cells'] if c.get('candidateEntry')=='forest2_0')
def cut(m,rect,room):
 out=[]
 for c in m['cells']:
  if overlap(box(c),rect):
   b=box(c);assert rect[0]<=b[0] and rect[1]<=b[1] and b[2]<=rect[2] and b[3]<=rect[3],(m['name'],b,rect)
   changes.append(dict(room=room,action='remove',map=m['name'],id=c['id'],bounds=b))
  else:out.append(c)
 m['cells']=out
counter=0
def put(m,src,x,y,room,kind):
 global counter
 counter+=1;q=copy.deepcopy(src);q['id']='rest-top-r2:'+room+':'+kind+':'+str(counter);q['vertices']=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]];q['candidateNew']=True;q['candidateSourceCell']=src['id'];q['cell']=[x,y,0];m['cells'].append(q);changes.append(dict(room=room,action='add',map=m['name'],id=q['id'],bounds=box(q)));return q
def solid(g,c,x,y,room):
 if any(box(q)[:2]==[x,y] for q in g['cells']):return
 put(g,black,x,y,room,'body');put(c,c['cells'][0],x,y,room,'collision')
# Only the uppermost two rows are changed in Rest: clear the new shaft and cap the old one.
for m in (rg,rc):cut(m,[240,125.5,244,127.5],'Rest')
for x in range(234,240):solid(rg,rc,x,126.5,'Rest')
# Two reused native platform middle slices form an approach beneath the new mouth.
# Original four platform cells, their positions and IDs remain untouched.
src=next(c for c in cp['cells'] if box(c)[:2]==[236,128.5])
for x in (240,241):put(rp,src,x,124.5,'Rest','one-way-approach')
# Paired lower rim of Crossroad only. The next room's full adaptation remains separate.
for m in (cg,cc):cut(m,[240,127.5,244,129.5],'Crossroad')
for x in range(234,240):
 for y in (127.5,128.5):solid(cg,cc,x,y,'Crossroad')
oldplatform=[c for c in cp['cells'] if box(c)[1]==128.5 and 234<=box(c)[0]<240]
assert len(oldplatform)==6
cut(cp,[234,128.5,240,129.5],'Crossroad')
for x in (240,241):put(cp,oldplatform[x-240+2],x,128.5,'Crossroad','bottom-one-way')
# Remove hanging trim only where it would obscure the newly opened rim.
for room,d in [('Rest',rest),('Crossroad',cross)]:
 for m in d['maps']:
  if m['name'].startswith('Grass'):
   rect=[240,124.5,244,127.5] if room=='Rest' else [240,127.5,244,129.5]
   cut(m,rect,room)
write('Rest-geometry-native.json',rest);write('Crossroad-geometry-native.json',cross);write('geometry-changes.json',changes)
cells=[]
for room,d in [('Rest',rest),('Crossroad',cross)]:
 for m in d['maps']:
  if m['name'] in ('Ground','Secret'):
   for c in m['cells']:
    x,y,X,Y=box(c)
    cells.append(dict(room=room,map=m['name'],id=c['id'],x=x,y=y,select=m['name']=='Ground' and 233<=x<245 and 124.5<=y<130.5))
write('joint-body-cells.json',cells)
plan=read(P/'candidate-plan.json');plan['version']='r2-top3-exit';plan['status']='candidate-await-user-review';plan['ports'][1]=dict(key='Top/3',neighbor='Crossroad Bottom/3',anchor=[242,127.5],width=4,shaftX=[240,244],oldShaftX=[234,240],approachPlatform=[240,124.5,2,1],approachPlatformTop=125.5,status='paired-local-rim-candidate; next-room-full-adaptation-pending')
plan['crossroadDependency']=dict(roomId='wwr-forest-ace469229fdc7fa9',rigidTransformFromMountain=[11,9.75],bottomPlane=127.5,proposedFrame=[213,127.5,42,72],port='Bottom/3',anchor=[242,127.5],platform=[240,128.5,2,1],returnGap=[242,244],scope='lower-rim-only; full room and its other ports not approved')
plan['restTopChangedBounds']=[234,124.5,244,127.5];plan['restBottomAndDandelionUnchanged']=True;write('candidate-plan.json',plan)
print('R2 geometry',len(changes),'changes; selection',sum(c['select'] for c in cells))
