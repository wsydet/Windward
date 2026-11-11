from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'move-with-cloud-old-summit-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'move-with-cloud-old-summit-20261107'
rid='summit/845093209';adj='summit/572574749';room_id='wwr-summit-b2effd177463261a'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Wall and Jump/')])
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


right=deepcopy(neighbor)
left=read(parent/'candidate-native.json')
locked={c['id']:c for c in read(parent/'neighbor-art-delta.json')['replaceById']}
inherited={r['id']:r for r in read(parent/'mapping.json') if r['id'] in locked}
assert set(locked)==set(inherited)
# Local seven-cell aperture on the plateau. Keep the base and the original cliff underside.
depth={58:1,59:2,60:3,61:3,62:3,63:3,64:2,65:2,66:1}
original_top={x:(4.75 if x<65 else 5.75) for x in depth}
removed=[]; shifts=[]
def grade(m):
    kept=[]
    for c in m['cells']:
        x,y=bounds(c)[:2];d=depth.get(x,0)
        # Keep multipart rocks rigid, including two sprites serialized in Background1.
        anchor=None
        if m['name']=='Grass1' and own(c,rid) and x in (57,58) and y in (4.75,5.75):
            anchor=(-1,0)
        if m['name']=='Background1' and own(c,adj):
            if x in (61,62) and y==4.75:anchor=(-1,-3)
            if x in (65,66) and y==5.75:anchor=(-3,-4)
        if anchor:
            dx,dy=anchor
            c['vertices']=[[X+dx,Y+dy,Z] for X,Y,Z in c['vertices']]
            c['cell']=[c['cell'][0]+dx,c['cell'][1]+dy,c['cell'][2]]
            shifts.append(dict(id=c['id'],dx=dx,dy=dy))
            kept.append(c);continue
        if d and m['name'] in ('Ground','Collsion','Grass1','Grass2'):
            top=original_top[x]
            if m['name'] in ('Ground','Collsion') and top-1-d<=y<top-1:
                removed.append(c['id']);continue
            if (m['name'] in ('Grass1','Grass2') and top-3<=y<top+4) or (m['name'] in ('Ground','Collsion') and y==top-1):
                c['vertices']=[[X,Y-d,Z] for X,Y,Z in c['vertices']]
                c['cell']=list(c['cell']);c['cell'][1]-=d
                shifts.append(dict(id=c['id'],dy=-d))
        kept.append(c)
    m['cells']=kept
for m in candidate['maps']+right:grade(m)
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (60<=x<=67 and (m['name'] in ('Ground','Grass1','Grass2') or (m['name']=='Background1' and Path(c['texture']).name=='top2.png'))):continue
        if c['id'] in locked:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-99a838857297b1ad'))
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
        if (name in ('rocktile1.png','top3.png','top4.png','top5.png')) and matching:
            k,rect=matching[0];reason='original-slice-new-atlas'
        elif rule['terrainVariant'] and rule.get('terrainUnsupportedMask') is None:
            k=(g,rule['terrainVariant']);rect=entries[k]['rectBottomLeft'];reason='automatic-29';path=rule['unityRuleAsset']
        elif matching:k,rect=matching[0];reason='manual-special'
    elif opts:
        choices=[o for o in opts if o[0][0] in ('stones','weeds','other-hanging','other-edge','other-fence','other-flags','top6')]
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
for m in candidate['maps']:
    m['cells']=[deepcopy(locked.get(c['id'],c)) for c in m['cells']]
mapping.extend(inherited.values())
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
    m['cells']=[p for c in m['cells'] for p in (assemble(c) if c['id'] in record and Path(c['texture']).name=='top2.png' else [c])]
save('candidate-native.json',candidate);save('mapping.json',mapping)

# Store the neighbor as an ID-based patch, including deletions and split decorations.
def keyed(maps):
    return {c['id']:(m['id'],c) for m in maps for c in m['cells']}
before,after=keyed(neighbor),keyed(right)
delta=dict(room=adj,removeIds=sorted(before.keys()-after.keys()),upsert=[dict(mapId=mid,cell=c) for id,(mid,c) in after.items() if id not in before or c!=before[id][1]])
rebuilt=dict(before)
for id in delta['removeIds']:del rebuilt[id]
for q in delta['upsert']:rebuilt[q['cell']['id']]=(q['mapId'],q['cell'])
assert rebuilt==after
# Original neighbor's first two columns fall inside the future WallAndJump frame.
# Transfer ownership on adoption, once, without moving world-space geometry.
delta['adoptionOwnership']=[dict(id=id,originalMap=mid,toRoom=room_id,toLayer=next(m['name'] for m in right if m['id']==mid),worldBounds=bounds(c)) for id,(mid,c) in after.items() if 60<=bounds(c)[0]<62]
save('neighbor-delta.json',delta)
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
edges=[a for a in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if a['toNumber']==27 or a['fromNumber']==27]
assert [(a['fromNumber'],a['fromPort'],a['toNumber'],a['toPort']) for a in edges]==[(31,'Right/0',27,'Left/2'),(27,'Right/2',25,'Left/2')]
mig=root/'Migration/Mountain'; report=read(mig/'s3-collapse-room-summit-845093209.json'); assembly=read(mig/'s4-formal-assembly-plan.json')
objects=[o for o in read(mig/'room-reconstruction-catalog.json')['objects'] if o.get('roomId')==rid]
hazards=[h for h in assembly['hazards'] if h['id'].split('/')[1] in ('496011392','1162460003') and h['id'].startswith('summit/')]
assert len(hazards)==2
sceneText=(formal/'WallAndJump_Content.unity').read_text(encoding='utf-8-sig')
assert all(i in sceneText for i in report['collapseIds']+[h['id'] for h in hazards])
assert original['sprites']==candidate['sprites']
missing=[q for q in read(atlas/'source-audit.json')['missing'] if q['id'].startswith(rid+'/')]
assert len(missing)==17
save('references.json',dict(objects=objects,hazards=hazards,sourceSupport=report,unrenderedPreserve=missing,graph=edges,
    checkpoints=[k for k in assembly['checkpoints'] if k['checkpointId'].startswith((adj+'/',rid+'/'))]))
def squares(maps):return {bounds(c) for m in maps if m['name']=='Collsion' for c in m['cells']}
base=squares(original['maps']+neighbor+left['maps']); solids=squares(candidate['maps']+right+left['maps'])
assert all(b[0] in depth for b in base^solids)
for ref in [20,62]:
    assert not any(overlaps(b,(ref-2,1.75,ref+2,8.75)) for b in solids)
    for x in range(ref-2,ref+2):assert (x,.75,x+1,1.75) in solids
for x in depth:
    assert (x,original_top[x]-depth[x]-1,x+1,original_top[x]-depth[x]) in solids
    assert all((x,y,x+1,y+1) not in solids for y in [original_top[x]-i for i in range(1,depth[x]+1)])
for x in range(57,68):
    surfaces=[max(b[3] for b in solids if b[0]==X and b[3]<9) for X in (x,x+1)]
    assert abs(surfaces[0]-surfaces[1])<=1
assert all(keyed(candidate['maps'])[id][1]==c for id,c in locked.items())
assert len(squares(original['maps']))==243
frames=[[-22,-14.25,42,24],[20,-24.25,42,48],[62,-24.25,42,48]]
for i,(frame,slot) in enumerate(zip(frames,[0,2,2])):
    assert frame[1]+frame[3]-1-slot*7==8.75
    if i:assert frames[i-1][0]+frames[i-1][2]==frame[0]
files=[atlas/'summit-source-geometry.json',atlas/'source-audit.json',formal/'Summit_Graph.asset']+[formal/f for f in ('MoveWithCloud.asset','WallAndJump.asset','WallAndJump_Content.unity','FromWallToCloud.asset','FromWallToCloud_Content.unity')]
save('plan.json',dict(status='local-candidate-awaiting-review',room=room_id,space='Mountain summit world',frames=frames,oldSeams=[[20,1.75],[60,4.75]],proposedSeams=[[20,1.75,8.75],[62,1.75,8.75]],sourceColumnsLowered=depth,removedIds=removed,translatedCells=shifts,changedCollisionSquares=len(base^solids),lockedLeftIds=sorted(locked),mappingModes=Counter(r['mode'] for r in mapping),sourceHashes={str(p.relative_to(root)):sha(p) for p in files},unityWritten=False,webWritten=False,playTested=False))
# Render both versions on the same Mountain camera with the original camera-child panorama.
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];render.__globals__['S']=20
updated={m['id']:m for m in left['maps']+candidate['maps']+right}
def viewport(frame,new):
    x,y,w,h=frame;box=(x,y,x+w,y+h)
    def visible(c):return overlaps(bounds(c),box)
    maps=[]
    for m in world['maps']:
        m=updated.get(m['id'],m) if new else m
        maps.append(dict(m,cells=[c for c in m['cells'] if visible(c)]))
    sprites=[]
    for v in world['sprites']:
        if v['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if v['name']=='Main Camera (1)/bg1.5' and w<=40:
            v=dict(v,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in v['vertices']])
        if visible(v):sprites.append(v)
    return render(dict(maps=maps,sprites=sprites),frame)
font=lambda size:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',size)
def plate(filename,title,frame,caption,pair=None):
    pics=[]
    for new in (False,True):
        im=viewport(frame,new)
        if pair:
            X,Y=pair[int(new)];px=round((X-frame[0])*20);py=round((frame[1]+frame[3]-Y)*20)
            d=ImageDraw.Draw(im);col='#94ffe4'
            d.line((px,py-140,px,py-1),fill=col,width=2)
            for yy in [py-140,py-1]:d.line((px-5,yy,px+5,yy),fill=col,width=2)
            im=im.resize((im.width*2,im.height*2),Image.Resampling.NEAREST)
        pics.append(im)
    w,h=pics[0].size
    sheet=Image.new('RGB',(w*2+48,h+130),'#161a22');d=ImageDraw.Draw(sheet)
    d.text((16,7),title,fill='#f5ecdd',font=font(24))
    for i,im in enumerate(pics):
        X=16+i*(w+16);d.text((X,45),['Mountain 原场景','本地候选'][i],fill=['#d2c9be','#b0edd6'][i],font=font(18));sheet.paste(im,(X,73))
    d.text((16,h+84),caption,fill='#d4d1c8',font=font(16));sheet.save(out/filename)
plate('comparison.png','墙与跳跃 · 山顶整关',[19,-14.25,45,36],'同一取景。中央墙、三格破碎平台和两处危险保留原位；右侧岩台末段接入标准侧口。')
plate('left-mouth.png','左口 · 随云移动 → 墙与跳跃',[13,-2.25,15,13],'青线从原踏面起量 7 格。两房在 X=20、Y=1.75 接平；上方继续露天。',[(20,1.75),(20,1.75)])
plate('right-mouth.png','右口 · 墙与跳跃 → 从墙到云',[54,-2.25,16,15],'同一世界取景。左图为旧接缝 X=60；右图为标准接缝 X=62，门内两边各留两格平地。',[(60,4.75),(62,1.75)])
plate('jump-route.png','墙与跳跃 · 原跳跃路线',[20,-5.25,40,22],'按原房间镜头尺寸取景，露天夕照随镜头定位。左侧起跳台、三格破碎平台、中央墙与对岸着陆台同位。')
frame=[-20,-14.25,120,41]
preview=viewport(frame,True).resize((1440,492),Image.Resampling.NEAREST)
chapter=Image.new('RGB',(1472,590),'#161a22');d=ImageDraw.Draw(chapter)
d.text((16,8),'山顶总图局部 · 三关原位拼接',font=font(24),fill='#f5ecdd')
for x,label in [(0,'随云移动'),(40,'墙与跳跃'),(80,'从墙到云')]:
    d.text((16+(x+20)*12,44),label,font=font(17),fill='#d2c9be',anchor='mt')
chapter.paste(preview,(16,77))
for X in (20,62):
    x=16+(X+20)*12;y=77+round((frame[1]+frame[3]-8.75)*12)
    d.line((x,y,x,y+84),fill='#94ffe4',width=2)
chapter.save(out/'paired-placement.png')
