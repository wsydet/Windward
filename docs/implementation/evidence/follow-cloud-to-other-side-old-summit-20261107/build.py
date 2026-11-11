from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'jump-to-other-side-old-summit-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'jump-to-other-side-old-summit-20261107'
rid='summit/811923621';adj='summit/2115303512';room_id='wwr-summit-b331ec1fdb078ccf'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Follow Cloud to other side/')])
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
west=read(parent/'neighbor-delta.json');assert west['room']==rid and west['oldMountainToCandidate']==[10,-1]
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
# Two post-landing steps lead to the east aperture. Continue the existing underside without duplicating cliff corners.
changes=[]
for m in candidate['maps']:
    old=m['cells'][:]
    def source(x,y):
        return next(c for c in old if bounds(c)[:2]==(x,y))
    def add(x,y,sx,sy):
        q=deepcopy(source(sx,sy));q['id']+='@east-'+str(x)+'-'+str(y)
        move(q,x-sx,y-sy,True);m['cells'].append(q);changes.append(q['id'])
    if m['name'] in ('Ground','Collsion'):
        for c in old:
            if bounds(c)[:2]==(259,51.75):
                move(c,0,1,True);changes.append(c['id'])
        # Use an interior donor, not one of the raised lip records.
        add(259,51.75,259,48.75)
        for x in [260,261]:
            for iy in range(41,54):
                y=iy+.75
                donor=next(o for m2 in neighbor if m2['name']==m['name'] for o in m2['cells'] if bounds(o)[:2]==(260,40.75)) if iy==41 else None
                if donor:
                    q=deepcopy(source(259,48.75));q['id']+='@base-'+str(x)
                    move(q,x-259,y-48.75,True)
                    for k in ['texture','sprite','uv']:q[k]=deepcopy(donor[k])
                    m['cells'].append(q);changes.append(q['id'])
                else:add(x,y,258 if iy==53 else 259,51.75 if iy==53 else 48.75)
    elif m['name'] in ('Grass1','Grass2'):
        for c in old:
            if bounds(c)[0]==259 and bounds(c)[1]>=51.75:
                move(c,0,1,True);changes.append(c['id'])
        if m['name']=='Grass2':
            for x in [260,261]:
                add(x,53.75,258,51.75);add(x,54.75,258,52.75)
candidate['maps']=place(candidate['maps'],10,-1)
for s in candidate['sprites']:move(s,10,-1)
right=place(neighbor,12,1)
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (269<=x<=276):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-b1897687dc8b0c8f'))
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
corners={(268,50.75):None,(269,51.75):'outer-top-left',(269,50.75):'inner-top-left',(270,52.75):'outer-top-left',(270,51.75):'inner-top-left'}
records={q['id']:q for q in mapping}
for c in layer(candidate,'Ground')['cells']:
    shape=corners.get(bounds(c)[:2])
    if shape:
        g='purple-summit-29';k=(g,g+'.'+shape);rect=entries[k]['rectBottomLeft'];paint(c,k,rect,False)
        asset=libs[g]['unityRoot']+'/Tiles/Manual-'+k[1]+'.asset'
        assert Path(asset).is_file()
        records[c['id']].update(mode='manual-exit-corner',target=k,asset=asset,rect=rect,requestedPolicyAsset=None)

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
import csv
native=place(right,-12,-1);delta=make_delta(neighbor,native)
assert index(unpack(neighbor,delta))==index(native)
save('neighbor-delta.json',dict(room=adj,oldMountainToCandidate=[12,1],deltaInNativeWorld=delta,applyToAllRoomObjects=True))
save('candidate-native.json',candidate);save('mapping.json',dict(inherited=parent.name+'/neighbor-delta.json',edited=changes,records=mapping))
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit';mig=root/'Migration/Mountain'
source=mig/'s3-remaining-cloud-811923621.json';proof=read(source);assembly=read(mig/'s4-formal-assembly-plan.json')
for n,h in proof['sourceMapHashes'].items():assert sha(root/n)==h
scene=(formal/'FollowCloudToOtherSide_Content.unity').read_text(encoding='utf-8-sig')
objects=[q for q in read(mig/'room-reconstruction-catalog.json')['objects'] if q.get('roomId')==rid]
cloud=next(q for q in assembly['mechanisms'] if q['id']==next(o['id'] for o in objects if o['kind']=='cloud'))
def pos(o):return [o['position']['x']+10,o['position']['y']-1]
assert pos(cloud)==[240.5,45.75]
pref=root/cloud['prefab'];guid=re.search('guid: (\\w+)',Path(str(pref)+'.meta').read_text())[1]
doc=next(d for d in scene.split('--- !u!') if d.startswith('1001 ') and cloud['id'] in d)
assert 'm_SourcePrefab: {fileID: 100100000, guid: '+guid in doc
oldCloudPose=[float(re.search(r'propertyPath: m_LocalPosition\.'+a+r'\s+value: ([-\d.]+)',doc)[1]) for a in ('x','y')]
exceptions=west['exceptTransferredObjects'];assert len(exceptions)==1
foreign=exceptions[0];assert foreign['targetRoom']=='summit/116232857'
supports=[o for o in assembly['supports'] if own(o,rid) and o['id']!=foreign['id']]
assert len(supports)==4 and len(layer(candidate,'Platform')['cells'])==4
assert foreign['visualCellId'] not in index(candidate['maps']) and foreign['visualCellId'] in index(left['maps'])
assert all(q['id'] in scene for q in objects+supports)
haz=[];hazBoxes=[]
for prefix,dx,dy in [('Jump to other side',8,-1),('Follow Cloud to other side',10,-1),('Near top',12,1)]:
    ids={s['source']['overrideLayers'][0]['instanceFileID'] for s in world['sprites'] if s['name'].startswith('LevelChip-'+prefix+'/Danger')}
    for q in assembly['hazards']:
        if not q['id'].startswith('summit/') or q['id'].split('/')[1] not in ids:continue
        a=q['worldAabb'];box=[a['min']['x']+dx,a['min']['y']+dy,a['max']['x']+dx,a['max']['y']+dy];hazBoxes.append(box)
        if prefix=='Follow Cloud to other side':haz.append(dict(source=q,candidate=box));assert q['id'] in scene
assert len(haz)==3
solids=[bounds(c) for m in all_maps if m['name']=='Collsion' for c in m['cells']]
before=place(original['maps'],10,-1)
def solid_set(maps):return {bounds(c) for m in maps if m['name']=='Collsion' for c in m['cells']}
assert {b for b in solid_set(before) if b[0]<269}=={b for b in solid_set(candidate['maps']) if b[0]<269}
frames=[[188,30.75,42,24],[230,13.75,42,48],[272,27.75,42,48]]
def slot(f,i):return f[1]+f[3]-1-24*(i//3)-7*(i%3+1)
edges=[q for q in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if 26 in [q['fromNumber'],q['toNumber']]]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
assert [(q['fromNumber'],q['fromPort'],q['toNumber'],q['toPort']) for q in edges]==[(23,'Right/0',26,'Left/1'),(26,'Right/0',32,'Left/2')]
for i,(x,y,a,b) in enumerate([(230,46.75,0,1),(272,53.75,0,2)]):
    q=edges[i];assert re.search(r'fromRoom: '+q['fromId']+r'\s+fromPort: '+q['fromPort']+r'\s+toRoom: '+q['toId']+r'\s+toPort: '+q['toPort'],graph)
    assert frames[i][0]+42==frames[i+1][0]==x and slot(frames[i],a)==slot(frames[i+1],b)==y
    assert not any(overlaps((x-2,y,x+2,y+7),r) for r in solids+hazBoxes)
    assert all((xx,y-1,xx+1,y) in solids for xx in range(x-2,x+2))
profile=[max(b[3] for b in solids if b[0]==x) for x in range(267,274)]
assert profile==[51.75,51.75,52.75,53.75,53.75,53.75,53.75]
trace=evidence/'s3-carrier-probe-20261022-125531-follow-other-cloud-route.tsv';rows=list(csv.DictReader(trace.open(),delimiter='\t'))
phases=list(dict.fromkeys(q['state'].split(':')[0] for q in rows))
assert phases==['approach','wave','cloud drive','first pillar','second pillar','right bank','original exit']
bank=[q for q in rows if q['state'].startswith('right bank')]
assert abs(float(bank[-1]['vy']))<.001 and float(bank[-1]['x'])+.5<259 and any(q['rider']=='True' for q in rows)
save('references.json',dict(cloud=cloud,cloudPrefabGuid=guid,serializedCloudXY=oldCloudPose,targetCloudXY=pos(cloud),objects=[dict(id=q['id'],kind=q['kind'],target=pos(q)) for q in objects],platforms=[dict(source=q,target=pos(q)) for q in supports],previousRoomPlatform=foreign,hazards=haz,checkpointRecovery=[236,45.625],historicalRoute=dict(file=trace.name,phases=phases,oldSettledOnRight=[float(bank[-1]['x']),float(bank[-1]['y'])],candidateSettledOnRight=[float(bank[-1]['x'])+10,float(bank[-1]['y'])-1],currentPlayTested=False)))
assert (235,43.75,236,44.75) in solids and [236.5,44.25] in [pos(o) for o in supports]
assert not any(overlaps((235.5,44.75,236.5,46.5),b) for b in solids+hazBoxes)
paths=[source,trace,mig/'s4-formal-assembly-plan.json',mig/'room-reconstruction-catalog.json',pref,atlas/'summit-source-geometry.json',evidence/'mountain-world-seams-20261107/old-seams.json',parent/'approval.json',parent/'candidate-native.json',parent/'neighbor-delta.json',formal/'Summit_Graph.asset',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json']+[formal/(n+ext) for n in ('JumpToOtherSide','FollowCloudToOtherSide','NearTop') for ext in ('.asset','_Content.unity')]
save('plan.json',dict(status='local-awaiting-review',room=room_id,frames=frames,edges=edges,newWalkSurfaces=[[230,46.75],[272,53.75]],oldWalkSurfaces=[[220,47.75],[260,52.75]],sourceRoomTranslation=[10,-1],nextRoomTranslation=[12,1],eastSurfaceFromX267=profile,previousRoomPlatform=foreign,posesAreFinalWorld=True,sourceHashes={str(p.relative_to(root)):sha(p) for p in paths},mappingCounts=Counter(q['mode'] for q in mapping),formalSceneWritten=False,published=False,playTested=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps}
locked={m['id']:m for m in left['maps']+place(inherited,10,-1)}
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
        elif maps and s['name'].startswith('LevelChip-Follow Cloud to other side/'):
            s=deepcopy(s);move(s,10,-1)
        elif maps is current and s['name'].startswith('LevelChip-Near top/'):
            s=deepcopy(s);move(s,12,1)
        elif maps and s['name'].startswith('LevelChip-Jump to other side/'):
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
        x=14+i*(w+16);d.text((x,40),['Mountain 原场景','乘云到另一侧 · 本地候选 r1'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
        im.paste(pic.resize((w,h),Image.Resampling.NEAREST),(x,68))
    d.text((14,h+78),legend,font=font(15),fill='#e1d7c9');im.save(out/file)
plate('extent.png','乘云到另一侧  /  完整地形',[216,28.75,50,36],[226,27.75,50,36],'含镜头外的岩体、背景和邻关实物，按相同世界比例展开。',sky=False)
plate('left-mouth.png','西口  /  跳向另一侧 → 乘云到另一侧',[211,39.75,18,15],[219,38.75,18,15],'左图为老项目；右图沿用已确认的七格侧口、草沿和右上岩台。',[(220,47.75,54.75),(230,46.75,53.75)],2)
plate('right-mouth.png','东口  /  乘云到另一侧 → 接近山顶',[253,45.75,15,17],[263,44.75,15,17],'短板与第一段落脚地保持原高度；右图落地后分两步各升一格，在青线处与邻关接平。',[(260,52.75,59.75),(272,53.75,60.75)],2)
f=[225,38.75,9,14]
assert ImageChops.difference(view(f,locked,True),view(f,current,True)).getbbox() is None
a=Image.open(parent/'right-mouth.png');b=Image.open(out/'left-mouth.png')
roi=(750,68,750+15*40,68+15*40)
assert ImageChops.difference(a.crop(roi),b.crop(roi)).getbbox() is None
save('visual-check.json',dict(approvedPng=parent.name+'/right-mouth.png',comparedCrop=roi,pixelsChanged=0,singleScreenWorldSize=[42,23.625],candidateFrame=[230,38.125,42,23.625],oldEquivalentFrame=[220,39.125,42,23.625]))
S=24;render.__globals__['S']=S
def screen(x,top,maps):
    # Crop the bottom protection strip after rendering the top-aligned view.
    f=[x,top-24,42,24]
    return view(f,maps,True).crop((0,0,1008,567))
pics=[screen(220,62.75,{}),screen(230,61.75,current)]
sheet=Image.new('RGB',(2058,684),'#191d24');d=ImageDraw.Draw(sheet)
d.text((14,4),'乘云到另一侧  /  单屏对照',font=font(25),fill='#f4e9df')
for i,im in enumerate(pics):
    x=14+1022*i;d.text((x,41),['Mountain 原场景 · 按左口对齐','本地候选 r1 · 左中进、右上出'][i],font=font(17),fill=['#ebd8c6','#a7ebd5'][i]);sheet.paste(im,(x,72))
    if i:
        for xx,Y in [(x,46.75),(x+1007,53.75)]:
            bot=72+round((61.75-Y)*24);t=bot-168;d.line((xx,t,xx,bot),fill='#88edd2',width=3)
            for y0 in [bot,t]:d.line((xx-3,y0,xx+3,y0),fill='#88edd2',width=2)
d.text((14,647),'相同像素比例与 16:9 取景。首云、两座岩柱、右岸短板与首次落脚位置对齐。',font=font(17),fill='#e7dcd1');sheet.save(out/'comparison.png')
