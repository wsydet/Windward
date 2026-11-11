from pathlib import Path
import json,copy,hashlib,shutil
from PIL import Image,ImageDraw,ImageFont
R=Path.cwd();base=R/'.utmp/travel-with-mantis-preview-20261107/build.py'
exec(base.read_text(encoding='utf-8').split('original=dict(')[0])
P=R/'docs/implementation/evidence/travel-with-mantis-preview-20261107'
E=R/'docs/implementation/evidence/travel-with-mantis-ports-r2-20261107';E.mkdir(exist_ok=True)
before=read(P/'candidate-native.json');d=copy.deepcopy(before);old=read(P/'original-native.json');neighbor=read(R/'docs/implementation/evidence/crossroad-mouth-polish-20261107/candidate-native.json')
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
ground=get(d,'Ground');collision=get(d,'Collsion');secret=get(d,'Secret');grass=get(d,'Grass1')
changes=[];newcells=[];serial=0
def clear(m,b,reason):cut(m,b,reason)
def tile(entry,x,y,w=1,h=1,group='forest1-29'):
 global serial
 serial+=1
 q=replace(dict(id=f'travel-r2:{serial}',cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],color=[1,1,1,1]),entries[(group,entry)])
 if w!=1 or h!=1:q=crop(q,[x,y,x+w,y+h])
 return q
def visual(m,entry,x,y,w=1,h=1,group='forest1-29'):
 q=tile(entry,x,y,w,h,group);m['cells'].append(q);newcells.append(dict(map=m['name'],id=q['id'],bounds=box(q),entry=entry,group=group));return q
def solid(entry,x,y,w=1,h=1):
 q=visual(ground,entry,x,y,w,h);c=copy.deepcopy(get(before,'Collsion')['cells'][0]);c.update(id=q['id']+':collision',cell=q['cell'],vertices=copy.deepcopy(q['vertices']));collision['cells'].append(c)
def filledColumn(x,w,y0,y1,edge,top=True):
 # Exact native pixel UV cropping; never stretch a tile into fractional height.
 edgeStart=y1-1 if top else y0
 chunks=[];y=y0
 while y<y1-1e-6:
  end=min(y1,y+1,edgeStart if y<edgeStart else y1)
  if end<=y+1e-6:end=min(y1,y+1)
  if y>=edgeStart and top:q=tile(edge,x,edgeStart,w,1);q=crop(q,[x,y,x+w,end])
  elif not top and y<y0+1:q=tile(edge,x,y0,w,1);q=crop(q,[x,y,x+w,end])
  else:q=tile('forest2_0',x,y,w,end-y)
  ground['cells'].append(q);c=copy.deepcopy(get(before,'Collsion')['cells'][0]);c.update(id=q['id']+':collision',vertices=copy.deepcopy(q['vertices']),cell=q['cell']);collision['cells'].append(c)
  newcells.append(dict(map='Ground',id=q['id'],bounds=box(q),entry=q['candidateEntry']));y=end

# Right upper passage: unchanged inside landing, then one half-cell step at the mouth.
# Both halves terminate at the approved neighbor's floor155 / ceiling159.
upper=[211,153.5,213,160.5]
for m in [ground,collision,grass]:clear(m,upper,'upper mouth floor/ceiling matched to Crossroad')
for x,floor in [(211,154.5),(212,155)]:
 filledColumn(x,1,153.5,floor,'forest2_10' if x==211 else 'forest2_9')
 filledColumn(x,1,159,160.5,'forest2_65' if x==211 else 'forest2_66',False)
# Lower passage: keep checkpoint's original landing to x211.5; three short half-cell steps.
lower=[211.5,142.5,213,150.5]
for m in [ground,collision,grass]:clear(m,lower,'lower mouth short steps and four-cell clearance')
for x,floor,edge in [(211.5,144,'forest2_9'),(212,144.5,'forest2_10'),(212.5,145,'forest2_8')]:
 filledColumn(x,.5,142.5,floor,edge)
 filledColumn(x,.5,149,150.5,'forest2_67',False)
# Ease the lower ceiling into its new height without touching the landing/checkpoint.
for m in [ground,collision,grass]:clear(m,[210,147.5,211.5,150.5],'lower ceiling head clearance')
for x,w,ceil in [(210,1,148.5),(211,.5,149)]:filledColumn(x,w,ceil,150.5,'forest2_65',False)
orphanTrim=[c for c in grass['cells'] if c.get('candidateEntry') in ['forest2_43','forest2_44','forest2_47','forest2_48','forest2_49'] and overlap(box(c),[210,145,213,149])]
grass['cells']=[c for c in grass['cells'] if c not in orphanTrim]
changes.extend(dict(map='Grass1',id=c['id'],before=box(c),after=[],reason='old ceiling trim moved to new ceiling, remove detached remainder') for c in orphanTrim)

# Reuse native grass / grey hanging fragments at the true exposed surfaces.
trim=dict(id=RID+'/r2-interface-trim',name='Interface moss trim',active=True,enabled=True,order=100,cells=[]);d['maps'].append(trim)
for x,floor in [(211,154.5),(212,155),(211.5,144),(212,144.5),(212.5,145)]:
 w=.5 if floor<150 else 1
 visual(trim,'forest2_40' if floor<150 else 'forest2_42',x,floor,w,1,'forest-moss-fragments')
for x,ceil in [(211,159),(212,159),(210,148.5),(211,149),(212,149)]:
 visual(trim,'forest2_44' if x%2 else 'forest2_49',x,ceil-1,1,1,'forest-moss-grey')

# Conceal interior seams on the same fading tilemap, preserving the art underneath.
# Extra one-column/one-row cover overlaps existing solid wall; trigger/behavior unchanged.
secret['cells']=[]
for x in range(204,211):
 for i in range(7):visual(secret,'forest2_0',x,152.5+i)
clear(secret,[210,153.5,211,159.5],'align secret visible right contour with raised upper passage')
visual(secret,'forest1.generated.v5.inner-top-right',210,153.5)
for i in range(5):visual(secret,['forest2_52','forest2_51','forest2_50'][i%3],210,154.5+i,1,.5 if i==4 else 1)
visual(secret,'forest1.generated.v5.inner-bottom-right',210,159,1,.5)
# The cover must hide the top grass strip along the interior floor too.
assert secret['order']==450

plan=read(P/'candidate-plan.json');plan.update(version='r2-paired-right-passages-and-secret-art',parentCandidate='../travel-with-mantis-preview-20261107/candidate-native.json',ports=[dict(key='Right/2',neighbor='Crossroad',neighborPort='Left/5',anchor=[213,157],range=[155,159],width=4,approach=[211,153.5,213,160.5]),dict(key='Right/3',neighbor='Crossroad',neighborPort='Left/6',anchor=[213,147],range=[145,149],width=4,approach=[210,142.5,213,150.5])],framePairingStatus='paired local geometry checks; formal interface contract/runtime pending',secretVisualBounds=[204,152.5,211,159.5],secretTriggerChanged=False)
plan.update(collisionGeometryChanged=True,newCollisionCells=None,collisionPieceCount=len(collision['cells']),newPortCuts=[upper,lower,[210,147.5,211.5,150.5]],geometryDetail='geometry-and-art-changes.json',localCheckpointRecoveryShift=0)
write('candidate-native.json',d);write('candidate-plan.json',plan);write('geometry-and-art-changes.json',dict(cuts=changes,newCells=newcells,secretOriginalCellCount=36,secretNewBounds=[204,152.5,211,159.5],secretBehaviorUnchanged=True))
for name in ['object-position-plan.json','hazard-position-plan.json','preserved-current-identities.json']:shutil.copy2(P/name,E/name)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,fr,s):
 q=copy.deepcopy(data)
 for obj in q['maps']+q['sprites']:obj['layerValue']=0
 for obj in q['sprites']:
  if 'ReBirthArea' in obj['name']:obj['enabled']=False
 ns['S']=s;return ns['render'](q,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(name,title,a,b,labels,footer):
 w,h=a.size;im=Image.new('RGB',(w*2+60,h+140),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,10),title,font=font(24),fill='#dce6da')
 for x,img,t in [(20,a,labels[0]),(w+40,b,labels[1])]:dr.text((x,50),t,font=font(18),fill='#b6d496');im.paste(img,(x,82))
 dr.text((20,h+102),footer,font=font(16),fill='#bac4c9');im.save(E/name)
render(d,plan['targetFrame'],26).save(E/'candidate-gameplay.png')
board('comparison.png','螳螂同行 · 原版 / 接口与隐藏墙修整',render(old,plan['reviewFrame'],24),render(d,plan['targetFrame'],24),['Mountain 原版','r2：右侧两口对齐，隐藏区接续主体'],'关内玩法路线、螳螂/蘑菇/贴纸及伤害保持；仅候选接口局部地形和碰撞调整。')
board('upper-before-after.png','右上角 · 上一版 / 修整后',render(before,[202,150.5,13,12],38),render(d,[202,150.5,13,12],38),['r1：残留竖线和内部草边','r2：隐藏墙覆盖内部接缝，门口自然收边'],'隐藏墙扩展的视觉覆盖与原墙一起消隐；没有增加实体或修改触发范围。')
revealed=copy.deepcopy(d);get(revealed,'Secret')['enabled']=False
board('secret-wall.png','隐藏墙 · 正常遮挡 / 消隐示意',render(d,[202,150.5,13,12],38),render(revealed,[202,150.5,13,12],38),['正常：主体连续，贴纸被遮住','消隐后：原墙面、草皮和贴纸保留'],'右图仅供说明；不改变机关的运行状态或触发行为。')
pair={'maps':d['maps']+neighbor['maps'],'sprites':d['sprites']+neighbor['sprites']};oldPair={'maps':before['maps']+neighbor['maps'],'sprites':before['sprites']+neighbor['sprites']}
for label,fr in [('upper',[208,152.5,10,10]),('lower',[208,141.5,10,10])]:
 a=render(oldPair,fr,44);b=render(pair,fr,44)
 for im in [a,b]:ImageDraw.Draw(im).line(((213-fr[0])*44,0,(213-fr[0])*44,fr[3]*44),fill='#e2c37b',width=2)
 floor,ceil=(155,159) if label=='upper' else (145,149)
 dr=ImageDraw.Draw(b);dr.rectangle(((212.5-fr[0])*44,(fr[1]+fr[3]-ceil)*44,(213.5-fr[0])*44,(fr[1]+fr[3]-floor)*44),outline='#89d3dc',width=2)
 board('paired-'+label+'.png','上口接缝' if label=='upper' else '下口接缝',a,b,['r1：踏面与净空错位','r2：两侧净口4格，踏面对齐'],'金线是两关边界，蓝框是通道；岔路长段已确认候选保持不动。')

bs=[box(c) for c in collision['cells']];assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
assert sorted(bs)==sorted(box(c) for c in ground['cells'])
nb=[box(c) for c in get(neighbor,'Collsion')['cells']]
for floor,ceil in [(155,159),(145,149)]:
 assert not any(overlap(b,[212.5,floor,213,ceil]) for b in bs)
 assert not any(overlap(b,[213,floor,213.5,ceil]) for b in nb)
 for x,blocks in [(212.75,bs),(213.25,nb)]:
  assert any(b[0]<=x<b[2] and abs(b[3]-floor)<1e-6 for b in blocks)
  assert any(b[0]<=x<b[2] and abs(b[1]-ceil)<1e-6 for b in blocks)
assert d['sprites']==before['sprites']
assert get(d,'Tilemap')==get(before,'Tilemap')
haz=read(E/'hazard-position-plan.json')
assert not any(overlap(c,h['candidateBounds']) for c in bs for h in haz if c not in [box(p) for p in get(before,'Collsion')['cells']])
# Existing recovery point, with the already-proposed whole-room translation applied.
cp=next(q for q in read(E/'preserved-current-identities.json')['mechanisms'] if q['kind']=='checkpoint')
recovery=[cp['recoveryPosition'][0],cp['recoveryPosition'][1]+1.875]
assert not any(overlap(b,[recovery[0]-.45,recovery[1]-.9,recovery[0]+.45,recovery[1]+.9]) for b in bs)
write('checkpoint-recovery-plan.json',dict(stableId=cp['stableId'],originalCurrentRecovery=cp['recoveryPosition'],candidateRecovery=recovery,localPortAdjustment=0,originalLandingPreservedToX=211.5,bodyEnvelopeUsed=[.9,1.8],runtimePending=True))
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
for n,h in read(P/'protected-before.json').items():assert sha(R/n)==h,n
approved=0
for folder in E.parent.iterdir():
 p=folder/'approval.json'
 if not p.exists():continue
 if folder.name not in ['crossroad-mouth-polish-20261107','rest-top-exit-r2-20261106','dandelionbounce-left-seam-preview-20261106','between-wall-dandelion-bottom-r3-20261107','platformless-jump-two-left-ports-r3-20261107','wind-above-mantis-mouth-polish-r2-20261107','end-of-forest-open-bottom-r3-20261107']:continue
 for n,h in read(p)['files'].items():assert sha(folder/n)==h;approved+=1
write('checks.json',dict(passed=True,scope='static local interface geometry and art candidate, no runtime validation',bothMouths4Cells=True,pairedFloors=[155,145],pairedCeilings=[159,149],neighborUnmodified=True,collisionOverlapCount=0,bodyMatchesCollision=True,originalSpritesUnchanged=True,originalHazardsUnchanged=True,checkpointLocalPositionUnchanged=True,checkpointEnvelopeClear=True,secretVisualOverlapExpanded=True,secretTriggerBehaviorUnchanged=True,formalFilesUnchanged=1385,approvedCandidateHashesUnchanged=approved,unityWritten=False,webWritten=False,playTested=False))
write('parent-hashes.json',{str(p.relative_to(E.parent)):sha(p) for p in [P/'candidate-native.json',P/'candidate-plan.json',E.parent/'crossroad-mouth-polish-20261107/candidate-native.json']})
shutil.copy2(__file__,E/'reproduce.py');print('r2 rendered and checked',len(bs),'collision pieces; mouths 4/4')
