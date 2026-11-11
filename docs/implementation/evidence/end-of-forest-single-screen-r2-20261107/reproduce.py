from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,copy,hashlib,re,shutil
R=Path.cwd();P=R/'docs/implementation/evidence/end-of-forest-preview-20261107';E=R/'docs/implementation/evidence/end-of-forest-single-screen-r2-20261107';E.mkdir(exist_ok=True);A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
before=read(P/'candidate-native.json');d=copy.deepcopy(before);old=read(P/'original-native.json');frame=[297,178.5,42,24]
get=lambda data,n:next(m for m in data['maps'] if m['name']==n)
def box(c):
 v=c['vertices'];return [min(p[0] for p in v),min(p[1] for p in v),max(p[0] for p in v),max(p[1] for p in v)]
def overlap(a,b):return min(a[2],b[2])-max(a[0],b[0])>1e-6 and min(a[3],b[3])-max(a[1],b[1])>1e-6
g=get(d,'Ground');co=get(d,'Collsion');removed=[c for c in co['cells'] if box(c)[0]>=339]
assert len(removed)==10
co['cells']=[c for c in co['cells'] if c not in removed]
black=next(c for c in g['cells'] if c.get('candidateEntry')=='forest2_0');ct=copy.deepcopy(co['cells'][0]);added=[]
def solid(x,y):
 b=[x,y,x+1,y+1]
 if any(overlap(box(c),b) for c in co['cells']):return
 q=copy.deepcopy(black);q.update(id=f'end-single-base:{x}:{y}',cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],candidateNew=True)
 c=copy.deepcopy(ct);c.update(id=q['id']+':collision',cell=q['cell'],vertices=copy.deepcopy(q['vertices']))
 g['cells'].append(q);co['cells'].append(c);added.append(q)
# Keep the dead fall below the jumps; room protection is below its lower edge.
for x in range(297,339):
 for y in [178.5,179.5]:solid(x,y)
# Extend only the existing exterior land masses downward; do not bridge the gap.
for x in list(range(297,305))+list(range(335,339)):
 existing=[box(c)[1] for c in get(before,'Collsion')['cells'] if box(c)[0]==x]
 if not existing:continue
 bottom=min(existing)
 for i in range(int(round(bottom-180.5))):solid(x,180.5+i)
scenePath=R/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/EndOfForest_Content.unity';scene=scenePath.read_text(encoding='utf-8-sig');blocks=re.split(r'(?m)^--- ',scene);go=next(b for b in blocks if '  m_Name: forest-exit\n' in b);ids=re.findall(r'component: \{fileID: (\d+)\}',go);components=[next(b for b in blocks if re.match(r'!u!\d+ &'+i+r'\b',b)) for i in ids]
exitPlan=dict(gameObjectId='2027144199',transformId='2027144202',colliderId='2027144201',chapterExitComponentId='2027144203',oldDisabledExitComponentId='2027144200',sourcePosition=[338.56,198.39],sourceTriggerSize=[1,15.5],candidatePosition=[338.5,198.5],candidateTriggerSize=[1,4],candidateBounds=[338,196.5,339,200.5],routeGuid='eca82783caa647d4691e213a5ec10d1a',contentFileId='1494855716',sourceYaml=go+'\n'.join(components),sourceSceneSha256=sha(scenePath),status='proposal only; preserve existing identity, route/content references, enabled/disabled component states')
write('chapter-exit-proposal.json',exitPlan)
plan=read(P/'candidate-plan.json');plan.update(version='r2-single-screen-layout-proposal',status='layout-await-review',reviewFrame=[283,168.75,42,24],targetFrame=frame,targetFramePurpose='proposed single-screen room bounds, subject to user review; formal assets unchanged',proposedAuthoringSize=[1,1],chapterExitProposal='chapter-exit-proposal.json',changes=dict(trimInvisibleRightCollisionCells=10,addedFoundationCells=len(added),movedGameplayPlatforms=0,changedJumpGaps=0,movedFinishFlag=0,movedCheckpoint=0,newRoof=False),newCollisionCells=len(added))
plan['ports'][0]['status']='original left landing and open passage kept; frame/neighbor declaration must be reconciled after layout approval'
plan['ports'][1]['status']='original high ledge front kept; right chapter trigger narrowed locally by proposal'
write('candidate-native.json',d);write('candidate-plan.json',plan);write('layout-changes.json',dict(removedInvisibleCollision=removed,addedFoundation=added,sourceFrame=read(P/'candidate-plan.json')['formalRoomFrameUnchanged'],candidateFrame=frame))
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def render(data,fr,s):
 q=copy.deepcopy(data)
 for obj in q['maps']+q['sprites']:obj['layerValue']=0
 for obj in q['sprites']:
  if 'ReBirthArea' in obj['name']:obj['enabled']=False
 ns['S']=s;return ns['render'](q,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(n,title,a,b,labels,footer):
 w,h=a.size;im=Image.new('RGB',(w*2+60,h+130),'#10171d');dr=ImageDraw.Draw(im);dr.text((20,10),title,font=font(25),fill='#dbe7d4')
 for x,img,t in [(20,a,labels[0]),(w+40,b,labels[1])]:dr.text((x,48),t,font=font(18),fill='#b7d596');im.paste(img,(x,80))
 dr.text((20,h+96),footer,font=font(16),fill='#b4c2c7');im.save(E/n)
new=render(d,frame,26);new.save(E/'single-screen-clean.png')
board('comparison.png','森林尽头 · 单屏42×24布局方案',render(old,plan['reviewFrame'],24),render(d,frame,24),['老项目（相同42×24取景）','单屏候选：三个落脚区与跳跃间距保持'],'右侧仅收回两列无贴图碰撞；底部保护层在原伤害带下方；上方不新增屋顶。')
ann=new.copy();dr=ImageDraw.Draw(ann);S=26
def rect(b,color,width=3):
 x,y,X,Y=b;dr.rectangle(((x-297)*S,(202.5-Y)*S,(X-297)*S,(202.5-y)*S),outline=color,width=width)
dr.rectangle((1,1,ann.width-2,ann.height-2),outline='#c9c8b6',width=2)
rect([338,196.5,339,200.5],'#f8c36e');dr.text((ann.width-280,60),'④ 章节出口：1×4触发区',font=font(17),fill='#f8c36e')
rect([297,186.5,298,200.5],'#91d592');dr.text((16,110),'① 原左侧接入保持',font=font(18),fill='#91d592')
dr.text((340,115),'② 中央木台、旗帜不移动',font=font(18),fill='#cbdcb9');dr.text((780,205),'③ 右台前缘不动',font=font(18),fill='#cbdcb9')
haz=read(P/'hazard-position-plan.json')[0]['candidateBounds'];rect(haz,'#dc7d8b',2);dr.text((365,ann.height-70),'原坠落伤害带保持',font=font(18),fill='#dc7d8b')
dr.text((330,10),'42×24 房框；上边界为开放天空',font=font(18),fill='#d3dfdc');ann.save(E/'single-screen-annotated.png')
rightOld=render(before,[333,188.5,9,14],38);rightNew=render(d,[333,188.5,9,14],38)
for im in [rightOld,rightNew]:ImageDraw.Draw(im).line((6*38,0,6*38,14*38),fill='#8ed6dd',width=3)
for c in removed:
 x,y,X,Y=box(c);ImageDraw.Draw(rightOld).rectangle(((x-333)*38,(202.5-Y)*38,(X-333)*38,(202.5-y)*38),outline='#e77c86',width=3)
x,y,X,Y=exitPlan['candidateBounds'];ImageDraw.Draw(rightNew).rectangle(((x-333)*38,(202.5-Y)*38,(X-333)*38,(202.5-y)*38),outline='#f8c36e',width=3)
board('right-ledge-check.png','右侧局部：两列背部碰撞收回房框内',rightOld,rightNew,['红格：待移除的无贴图碰撞','金框：单屏章节出口检测区'],'青线为单屏右边界；可见高台与起跳/落脚前缘不移动。')
# Exact preservation except listed foundation and two invisible back columns.
bs=[box(c) for c in co['cells']];assert not [(a,b) for i,a in enumerate(bs) for b in bs[i+1:] if overlap(a,b)]
assert all(297<=b[0]<b[2]<=339 and 178.5<=b[1]<b[3]<=202.5 for b in bs)
assert d['sprites']==before['sprites']
assert all(c in co['cells'] for c in get(before,'Collsion')['cells'] if c not in removed)
assert all(c in g['cells'] for c in get(before,'Ground')['cells'])
for m in before['maps']:
 if m['name'] not in ['Ground','Collsion']:assert next(q for q in d['maps'] if q['id']==m['id'])==m
assert not any(overlap(box(c),haz) for c in added)
assert not any(overlap(box(c),[297,186.5,298,200.5]) for c in co['cells'])
assert not any(overlap(box(c),exitPlan['candidateBounds']) for c in co['cells'])
for f,h in read(P/'protected-before.json').items():assert sha(R/f)==h,f
write('checks.json',dict(passed=True,scope='static layout proposal only; not approved room adoption',originalCollisionCells=246,retainedOriginalCollisionCells=236,removedInvisibleRightCells=10,addedFoundationCells=len(added),candidateCollisionCells=len(co['cells']),collisionOverlapCount=0,allOriginalVisualGeometryPreserved=True,originalSpriteObjectsUnchanged=True,damageRegionUnchanged=True,noAddedCollisionInDamageRegion=True,originalLandingFrontsAndJumpGapsUnchanged=True,chapterExitIdentityCaptured=True,chapterExitChangesProposedOnly=True,formalFilesUnchanged=1385,unityWritten=False,webWritten=False,playTested=False))
write('parent-hashes.json',{n:sha(P/n) for n in ['candidate-native.json','candidate-plan.json','hazard-position-plan.json','original-finish-flag.json']});shutil.copy2(__file__,E/'reproduce.py')
print('Single screen layout built; removed',len(removed),'invisible back cells; foundations',len(added))
