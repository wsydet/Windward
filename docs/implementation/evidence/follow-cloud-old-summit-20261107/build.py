from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'two-cloud-old-summit-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'two-cloud-old-summit-20261107'
rid='summit/519855983';adj='summit/116232857';room_id='wwr-summit-926e0f0c9931741e'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Follow Cloud/')])
candidate=deepcopy(original)
def layer(d,n):return next(m for m in d['maps'] if m['name']==n)
def bounds(c):
    v=c['vertices'];return tuple(f(p[i] for p in v) for f,i in [(min,0),(min,1),(max,0),(max,1)])
def overlaps(a,b):return min(a[2],b[2])>max(a[0],b[0])+1e-6 and min(a[3],b[3])>max(a[1],b[1])+1e-6
neighbor=[m for m in world['maps'] if own(m,adj)]
catalog=read(root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json')
libs={g['id']:g for g in catalog['libraries']+catalog['manualGroups']}
entries={(g['id'],v['id']):v for g in libs.values() for v in g['entries']}
def tex(p):
    if p not in images:images[p]=Image.open(p).convert('RGBA')
    return images[p]
images={};exact=defaultdict(list);fragments=defaultdict(list)
def sig(im):return im.size,im.convert('RGBa').tobytes()
def slice_image(e):
    im=tex(e['unitySprite']);x,y,w,h=e['rectBottomLeft']
    return im.crop((x,im.height-y-h,x+w,im.height-y))
for k,e in entries.items():
    im=slice_image(e);exact[sig(im)].append((k,e['rectBottomLeft']))
    if k[0] in ('stones','weeds','other-hanging','other-edge','other-fence','other-flags'):
        # Preserve tile-sized pieces of originally assembled props in the new atlas.
        X,Y,_,_=e['rectBottomLeft']
        for y in range(im.height-9):
            for x in range(im.width-9):
                chip=im.crop((x,y,x+10,y+10))
                if chip.getbbox():fragments[sig(chip)].append((k,[X+x,Y+im.height-y-10,10,10]))
def uvbox(c):
    uv=c['uv'];return tuple(f(p[i] for p in uv) for f,i in [(min,0),(min,1),(max,0),(max,1)])
def find(c):
    im=tex(c['texture']);l,b,r,t=uvbox(c)
    key=sig(im.crop((round(l*im.width),round((1-t)*im.height),round(r*im.width),round((1-b)*im.height))))
    return exact[key]+fragments.get(key,[])
def paint(c,k,rect,orient):
    e=entries[k];W,H=tex(e['unitySprite']).size;x,y,w,h=rect
    l,b,r,t=uvbox(c)
    normalized=[[(u-l)/(r-l),(v-b)/(t-b)] for u,v in c['uv']] if orient else [
        [(p[0]-bounds(c)[0])/(bounds(c)[2]-bounds(c)[0]),(p[1]-bounds(c)[1])/(bounds(c)[3]-bounds(c)[1])] for p in c['vertices']]
    c.update(texture=e['unitySprite'],sprite=e['targetSprite'],candidateGroup=k[0],candidateEntry=k[1],
        candidateAtlasRect=rect,uv=[[(x+u*w)/W,(y+v*h)/H] for u,v in normalized])


def unpack(maps,d):
    result=deepcopy(maps);updates=defaultdict(dict);removed=set(d['removeIds'])
    for q in d['upsert']:updates[q['mapId']][q['cell']['id']]=deepcopy(q['cell'])
    for m in result:
        u=updates[m['id']]
        m['cells']=[u.pop(c['id'],c) for c in m['cells'] if c['id'] not in removed]+list(u.values())
    return result



left=read(parent/'candidate-native.json')
west=read(parent/'neighbor-delta.json');assert west['room']==rid and west['oldMountainToCandidate']==[6,0]
inherited=unpack(original['maps'],west['deltaInNativeWorld'])
pinned={q['cell']['id'] for q in west['deltaInNativeWorld']['upsert']}
def move(c,dx,dy,local=False):
    c['vertices']=[[x+dx,y+dy,z] for x,y,z in c['vertices']]
    if local:c['cell'][0]+=dx;c['cell'][1]+=dy
def place(maps,dx,dy):
    result=deepcopy(maps)
    for m in result:
        for c in m['cells']:move(c,dx,dy)
    return result
candidate['maps']=deepcopy(inherited)
edit=[]
for m in candidate['maps']:
    old=deepcopy(m['cells']);result=[]
    for c in m['cells']:
        x,y,*_=bounds(c)
        if 176<=x<180:
            if m['name'] in ('Collsion','Ground') and y==38.75 or m['name']=='Grass2' and y==38.75:
                edit.append([c['id'],'remove superseded lip']);continue
            if (m['name'] in ('Collsion','Ground') and y==39.75 or
                m['name'] in ('Grass2','Grass1') and y>=38.75 or
                m['name']=='Background3' and Path(c['texture']).name=='top2.png' and y>=40.75):
                dx=2 if m['name']=='Background3' else 0
                move(c,dx,-1,True);edit.append([c['id'],dx,-1])
        if m['name'] in ('Ground','Grass2') and x==176 and y==39.75:
            donor=next(o for o in old if bounds(o)[:2]==(174,38.75))
            for key in ('texture','sprite','uv'):c[key]=deepcopy(donor[key])
        result.append(c)
    # Span the two extra columns required by the 42-wide frame, keeping the old cliff base.
    for x,d in [(180,178),(181,179)]:
        for c in old:
            xx,y,*_=bounds(c)
            if xx!=d or m['name'] not in ('Ground','Collsion','Grass2') or y==38.75:continue
            q=deepcopy(c);q['id']+='@east-'+str(x);dy=-1 if y>=39.75 else 0
            if m['name'] in ('Ground','Collsion') and y<33.75:continue
            if m['name']=='Ground' and y==33.75:
                # Continue the adjacent overhang's native bottom edge, keeping the original cliff silhouette intact.
                donor=next(o for m2 in neighbor if m2['name']=='Ground' for o in m2['cells'] if bounds(o)[:2]==(x,34.75))
                for key in ('texture','sprite','uv'):q[key]=deepcopy(donor[key])
            move(q,x-d,dy,True);result.append(q);edit.append([q['id'],'extend',x])
    m['cells']=result
candidate['maps']=place(candidate['maps'],6,0)
for s in candidate['sprites']:move(s,6,0)
right=place(neighbor,8,-1)
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (186<=x<=191):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-b2b87e53eee85c50'))
module=(root/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest29.mjs').as_uri()
js="""import fs from 'node:fs';
const {installForest29,forest29Result,forest29Seed}=await import(process.argv[1]);
const {requests,libraries}=JSON.parse(fs.readFileSync(0,'utf8'));
for(const lib of libraries) installForest29({sprites:[],tiles:[]},{sprites:[],tiles:[],tileGroups:{},groups:{}},lib);
process.stdout.write(JSON.stringify(Object.fromEntries(requests.map(q=>[q.id,forest29Result(q.mask,forest29Seed(q.room,...q.cell.slice(0,2)),q.group,{version:2,interior:'quiet',virtualMask:q.virtual})]))));"""
inp={'requests':requests,'libraries':[libs[n] for n in materials.values()]}
rules=json.loads(subprocess.run(['node','--input-type=module','-e',js,module],input=json.dumps(inp),text=True,capture_output=True,check=True).stdout)
mapping=[]
def adapt(c):
    name=Path(c['texture']).name;old=c['sprite'];opts=find(c);g=materials.get(name);rule=rules.get(c['id'])
    k=rect=None;reason='preserve-original-reference';path=None
    if rule:
        matching=[o for o in opts if o[0][0]==g]
        # Old black interior and cliff/base material seam carry authored detail.
        if matching:
            k,rect=matching[0];reason='original-slice-new-atlas'
        elif rule['terrainVariant'] and rule.get('terrainUnsupportedMask') is None:
            k=(g,rule['terrainVariant']);rect=entries[k]['rectBottomLeft'];reason='automatic-29';path=rule['unityRuleAsset']
        elif matching:k,rect=matching[0];reason='manual-special'
    elif opts:
        choices=[o for o in opts if o[0][0] in ('stones','weeds','other-hanging','other-edge','other-fence','other-flags','top6')]
        if choices:k,rect=choices[0];reason='original-slice-new-atlas'
        elif name=='rocktile2.png':
            choices=[o for o in opts if o[0][0]=='grey-earth-29']
            if choices:k,rect=choices[0];reason='original-slice-new-atlas'
    if k:
        paint(c,k,rect,reason!='automatic-29')
        if not path:path=libs[k[0]].get('unityRoot','')+'/Tiles/Manual-'+k[1]+'.asset' if libs[k[0]].get('shapes') else None
    policy_path=path if reason=='automatic-29' else None
    if k and (not path or not (root/path).is_file()):
        path=entries[k].get('unityTile') or libs[k[0]]['unityRoot']+'/Tiles/Manual-'+k[1]+'.asset'
    assert not path or (root/path).is_file()
    mapping.append(dict(id=c['id'],source=old,mode=reason,target=k,rect=rect,asset=path,requestedPolicyAsset=policy_path,
        sourceUnsupportedMask=rule.get('terrainUnsupportedMask') if rule else None))


for c in targets:adapt(c)
# Reassemble trimmed decoration sprites at their native sub-cell offsets.
production=evidence/'remaining-material-production-v1-20261104'
objects20=[q for q in read(production/'manual-objects.json')['objects'] if q['id'].startswith('top2.')]
record={r['id']:r for r in mapping}
def assemble(c):
    source=tex(c['texture']);l,b,r,t=uvbox(c)
    L,B,R,T=round(l*source.width),round((1-t)*source.height),round(r*source.width),round((1-b)*source.height)
    chip=source.crop((L,B,R,T));proof_img=Image.new('RGBA',chip.size);parts=[]
    for o in objects20:
        origin_x,origin_y=o['sourceTopLeft'];w,h=o['nativePixels']
        i,j=max(L,origin_x),max(B,origin_y);I,J=min(R,origin_x+w),min(T,origin_y+h)
        if I<=i or J<=j:continue
        key=(o['family'],o['asset'])
        if key not in entries:continue
        e=entries[key];p=slice_image(e).crop((i-origin_x,j-origin_y,I-origin_x,J-origin_y))
        if not p.getbbox():continue
        proof_img.alpha_composite(p,(i-L,j-B))
        q=deepcopy(c);q['id']=c['id']+'@'+o['id'];q['sourceCellId']=c['id']
        vert=c['vertices'];uv=c['uv']
        for index,(u,v) in enumerate(uv):
            nu=(i if abs(u-l)<1e-6 else I)/source.width
            nv=1-(j if abs(v-t)<1e-6 else J)/source.height
            a=next(n for n,(U,V) in enumerate(uv) if U!=u and V==v)
            d=next(n for n,(U,V) in enumerate(uv) if U==u and V!=v)
            q['vertices'][index]=[vert[index][k]+(nu-u)/(uv[a][0]-u)*(vert[a][k]-vert[index][k])+(nv-v)/(uv[d][1]-v)*(vert[d][k]-vert[index][k]) for k in range(3)]
        ax,ay,aw,ah=e['rectBottomLeft'];rect=[ax+i-origin_x,ay+ah-(J-origin_y),I-i,J-j]
        paint(q,key,rect,True);parts.append(q)
    if not parts or sig(proof_img)!=sig(chip):return [c]
    record[c['id']].update(mode='verified-manual-object-parts',parts=[dict(id=q['id'],group=q['candidateGroup'],entry=q['candidateEntry'],rect=q['candidateAtlasRect'],asset=entries[(q['candidateGroup'],q['candidateEntry'])]['unityTile']) for q in parts])
    return parts

for m in candidate['maps']+right:
    m['cells']=[p for c in m['cells'] for p in (assemble(c) if c['id'] not in pinned and c['id'] in record and Path(c['texture']).name=='top2.png' else [c])]

import re
def index(ms):return {c['id']:(m['id'],c) for m in ms for c in m['cells']}
def make_delta(a,b):
    a,b=index(a),index(b)
    return dict(removeIds=sorted(a.keys()-b.keys()),upsert=[dict(mapId=m,cell=c) for k,(m,c) in b.items() if a.get(k)!=(m,c)])
native_right=place(right,-8,1)
delta=make_delta(neighbor,native_right)
assert index(unpack(neighbor,delta))==index(native_right)
save('neighbor-delta.json',dict(room=adj,oldMountainToCandidate=[8,-1],deltaInNativeWorld=delta,applyToAllRoomObjects=True))
save('candidate-native.json',candidate)
save('mapping.json',dict(inherited=parent.name+'/neighbor-delta.json',edited=edit,records=mapping))
mig=root/'Migration/Mountain';formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
src=mig/'s3-collapse-room-summit-519855983.json';proof=read(src)
assembly=read(mig/'s4-formal-assembly-plan.json')
allobjs=read(mig/'room-reconstruction-catalog.json')['objects']
objects=[o for o in allobjs if o.get('roomId')==rid]
supports=[o for o in assembly['supports'] if own(o,rid)]
mechs=[o for o in assembly['mechanisms'] if o['id'] in {z['id'] for z in objects}]
assert len(supports)==2
assert {o['id'] for o in proof['platforms']}=={o['id'] for o in supports}
shiftedOld=place(original['maps'],6,0)
def cells(ms,n):return next(m for m in ms if m['name']==n)['cells']
assert [q for q in cells(shiftedOld,'Collsion') if bounds(q)[0]<182]==[q for q in cells(candidate['maps'],'Collsion') if bounds(q)[0]<182]
assert cells(shiftedOld,'Platform')==cells(candidate['maps'],'Platform')
barriers=[bounds(c) for m in all_maps if m['name']=='Collsion' for c in m['cells']]
assert all((x,38.75,x+1,39.75) in barriers for x in range(179,192))
def hb(h,dx,dy):
    a=h['worldAabb'];return [a['min']['x']+dx,a['min']['y']+dy,a['max']['x']+dx,a['max']['y']+dy]
danger=[];haz=[]
for prefix,dx,dy in [('Two Cloud',0,0),('Follow Cloud',6,0),('Jump to other side',8,-1)]:
    ids={s['source']['overrideLayers'][0]['instanceFileID'] for s in world['sprites'] if s['name'].startswith('LevelChip-'+prefix+'/Danger')}
    for h in assembly['hazards']:
        if h['id'].startswith('summit/') and h['id'].split('/')[1] in ids:
            danger.append(hb(h,dx,dy))
            if prefix=='Follow Cloud':haz.append(dict(source=h,candidateBounds=hb(h,dx,dy)))
assert len(haz)==2
frames=[[104,-10.25,42,48],[146,13.75,42,48],[188,30.75,42,24]]
edges=[q for q in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if 24 in (q['fromNumber'],q['toNumber'])]
assert [(q['fromNumber'],q['fromPort'],q['toNumber'],q['toPort']) for q in edges]==[(29,'Right/0',24,'Left/3'),(24,'Right/2',23,'Left/1')]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
def slot(f,k):return f[1]+f[3]-1-24*(k//3)-7*(k%3+1)
for i,(X,Y,a,b) in enumerate([(146,29.75,0,3),(188,39.75,2,1)]):
    q=edges[i]
    assert re.search(r'fromRoom: '+q['fromId']+r'\s+fromPort: '+q['fromPort']+r'\s+toRoom: '+q['toId']+r'\s+toPort: '+q['toPort'],graph)
    assert frames[i][0]+42==frames[i+1][0]==X and slot(frames[i],a)==slot(frames[i+1],b)==Y
    assert not any(overlaps((X-2,Y,X+2,Y+7),r) for r in barriers+danger)
    assert all((x,Y-1,x+1,Y) in barriers for x in range(X-2,X+2))
scene=(formal/'FollowCloud_Content.unity').read_text(encoding='utf-8-sig')
occupants=[o for o in objects if o['kind']=='collapse-occupancy']
assert len(occupants)==2
stable=[o['id'] for o in objects+supports if o not in occupants]+[h['source']['id'] for h in haz]
assert all(k in scene for k in stable)
def pos(o):return [o['position']['x']+6,o['position']['y']]
def prefab_proof(m):
    prefab=root/m['prefab'];guid=re.search(r'guid: (\w+)',Path(str(prefab)+'.meta').read_text())[1]
    doc=next(d for d in scene.split('--- !u!') if d.startswith('1001 ') and m['id'] in d)
    assert 'm_SourcePrefab: {fileID: 100100000, guid: '+guid in doc
    return dict(id=m['id'],prefab=m['prefab'],guid=guid,sha256=sha(prefab),serializedXY=[float(re.search(r'propertyPath: m_LocalPosition\.'+a+r'\s+value: ([-\d.]+)',doc)[1]) for a in ('x','y')],candidateXY=pos(m))
prefabs=[prefab_proof(m) for m in mechs if m['kind'] in ('cloud','collapsing-platform','directional-mushroom')]
assert len(prefabs)==3
collapse=next(m for m in mechs if m['kind']=='collapsing-platform')
pf=(root/collapse['prefab']).read_text(encoding='utf-8-sig')
assert '  m_Name: SourceTile0' in pf and '  m_Name: SourceTile1' in pf and '_occupants:' in pf
checkpoint=next(o for o in objects if o['kind']=='checkpoint')
assert pos(checkpoint)==[148,31] and '_recoveryPosition: {x: 148, y: 30.534985}' in scene
spawn=[148,30.625]
assert all((x,28.75,x+1,29.75) in barriers for x in (147,148)) and not any(overlaps((147.5,29.75,148.5,31.5),b) for b in barriers+danger)
save('references.json',dict(positionsFromMountain=[dict(id=q['id'],kind=q.get('kind','support'),candidate=pos(q),source=q['position']) for q in objects+supports],prefabs=prefabs,assembly=mechs,originalPlatformSupports=supports,mushrooms=proof['mushrooms'],stableSceneIds=stable,hazards=haz,checkpoint=dict(id=checkpoint['id'],targetRecovery=spawn),collapseOccupancy=dict(sourceIds=[o['id'] for o in occupants],owner=collapse['id'],children=['SourceTile0','SourceTile1'])))
paths=[src,mig/'s4-formal-assembly-plan.json',mig/'room-reconstruction-catalog.json',atlas/'summit-source-geometry.json',evidence/'mountain-world-seams-20261107/old-seams.json',parent/'approval.json',parent/'candidate-native.json',parent/'neighbor-delta.json',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json',formal/'Summit_Graph.asset']+[formal/(name+suffix) for name in ('FollowCloud','JumpToOtherSide','TwoCloud') for suffix in ('.asset','_Content.unity')]
for m in proof['maps']:
    assert sha(root/m['path'])==m['sha256'];paths.append(root/m['path'])
save('plan.json',dict(status='local-awaiting-review',room=room_id,frames=frames,edges=edges,oldSeams=[[140,29.75],[180,40.75]],candidateSeams=[[146,29.75,36.75],[188,39.75,46.75]],sourceRoomTranslation=[6,0],nextRoomTranslation=[8,-1],coordinates='candidate-native vertices and object targets already in target world; deltaInNativeWorld is in original neighbor world; never reapply to previously placed objects.',leftParent=parent.name,sourceHashes={str(p.relative_to(root)):sha(p) for p in paths},mappingCounts=Counter(q['mode'] for q in mapping),untouchedCoreCollisionX=[146,182],oldRideLanding=[173,39.75],candidateRideLanding=[179,39.75],editCount=len(edit),unityWritten=False,published=False,playTested=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps}
locked={m['id']:m for m in left['maps']+place(inherited,6,0)}
def view(frame,maps,sky):
    x,y,w,h=frame;area=(x,y,x+w,y+h);tiles=[];sprites=[]
    for m in world['maps']:
        m=maps.get(m['id'],m)
        tiles.append(dict(m,cells=[c for c in m['cells'] if overlaps(bounds(c),area)]))
    for s in world['sprites']:
        if s['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if s['name']=='Main Camera (1)/bg1.5':
            if not sky:continue
            s=dict(s,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in s['vertices']])
        elif maps and s['name'].startswith('LevelChip-Follow Cloud/'):
            s=deepcopy(s);move(s,6,0)
        elif maps is current and s['name'].startswith('LevelChip-Jump to other side/'):
            s=deepcopy(s);move(s,8,-1)
        if overlaps(bounds(s),area):sprites.append(s)
    return render(dict(maps=tiles,sprites=sprites),frame)
def bracket(im,f,x,y0,y1):
    d=ImageDraw.Draw(im);X=round((x-f[0])*S)
    a,b=[round((f[1]+f[3]-y)*S) for y in (y1,y0)]
    d.line((X,a,X,b-1),fill='#9bffea',width=2)
    for y in (a,b-1):d.line((X-5,y,X+5,y),fill='#9bffea',width=2)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def plate(file,title,old,new,legend,markers=None,zoom=1,sky=True):
    pics=[view(old,{},sky),view(new,current,sky)]
    if markers:
        for im,f,m in zip(pics,[old,new],markers):bracket(im,f,*m)
    w,h=pics[0].width*zoom,pics[0].height*zoom
    im=Image.new('RGB',(2*w+44,h+111),'#191d24');d=ImageDraw.Draw(im)
    d.text((14,5),title,font=font(23),fill='#f5eee4')
    for i,pic in enumerate(pics):
        x=14+i*(w+16);d.text((x,40),['Mountain 原场景','跟随云朵 · 本地候选 r1'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
        im.paste(pic.resize((w,h),Image.Resampling.NEAREST),(x,68))
    d.text((14,h+78),legend,font=font(15),fill='#e1d7c9');im.save(out/file)
plate('comparison.png','跟随云朵  /  全关实物',[136,9.75,52,42],[142,9.75,52,42],'按左口对齐，相同比例。云、侧向蘑菇、双格破碎平台与右崖第一落脚点保持原来的相对位置。',sky=False)
plate('route.png','跟随云朵  /  乘云路线',[140,25.75,40,23],[146,25.75,40,23],'同一段玩法视野，保留原夕照、云起点、尖刺岩柱和离云后的落脚台。')
plate('left-mouth.png','西口  /  两朵云 → 跟随云朵',[134,24.75,16,13],[140,24.75,16,13],'左图短横线标出老总图接缝的地面位置，右图竖线标出候选七格净口。',[(140,29.75,29.75),(146,29.75,36.75)],2)
plate('right-mouth.png','东口  /  跟随云朵 → 跳向另一侧',[171,33.75,18,15],[177,32.75,18,15],'青线为七格侧口。原落脚崖顶接平后延长两格，前景草沿和后方围栏在同一踏面连续铺设。',[(180,40.75,47.75),(188,39.75,46.75)],2)
f=[140,24.75,10,13];assert not ImageChops.difference(view(f,current,True),view(f,locked,True)).getbbox()
save('visual-check.json',dict(lockedWestCrop=f,changedPixels=0,westBase=sha(parent/'approval.json'),unchangedCollisionThroughLanding=True,routeTest='offline geometry only'))
