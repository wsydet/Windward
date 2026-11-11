from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'follow-cloud-old-summit-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'follow-cloud-old-summit-20261107'
rid='summit/116232857';adj='summit/811923621';room_id='wwr-summit-b2b87e53eee85c50'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Jump to other side/')])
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
west=read(parent/'neighbor-delta.json');assert west['room']==rid and west['oldMountainToCandidate']==[8,-1]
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
right=deepcopy(neighbor)
old_ledge=[c for c in layer(original,'Ground')['cells'] if bounds(c)[0]==220]
assert len(old_ledge)==12
m=layer(candidate,'Ground')
m['cells']=[c for c in m['cells'] if bounds(c)[0]!=220]
cliff={bounds(c)[:2]:c for c in old_ledge};edge_transfer=[]
for m in right:
    if m['name']!='Ground':continue
    for c in m['cells']:
        src=cliff.get(bounds(c)[:2])
        if src:
            assert c['sprite']=='rocktile1_11'
            edge_transfer.append(dict(sourceId=src['id'],neighborCellId=c['id'],targetOwner=adj))
            for key in ('sprite','texture','uv'):c[key]=deepcopy(src[key])
assert len(edge_transfer)==12
added=[]
for m in candidate['maps']:
    if m['name'] not in ('Ground','Collsion','Grass2','Background2','Background3'):continue
    source=list(m['cells'])
    for nx,donor in [(220,218),(221,219)]:
        for c in source:
            x,y,*_=bounds(c)
            if x!=donor:continue
            if m['name']=='Grass2' and (Path(c['texture']).name=='top6.png' or y<46.75):continue
            q=deepcopy(c);q['id']+='@ridge-'+str(nx);move(q,nx-donor,0,True)
            added.append(q['id']);m['cells'].append(q)
board_map=next(m for m in right if m['name']=='Platform')
board=next(c for c in board_map['cells'] if bounds(c)[0]==213);board_map['cells'].remove(board)
board=deepcopy(board);plate_id=board['id'];original_local=board['cell'][:]
board['cell']=[board['cell'][0]+40,board['cell'][1]+6,board['cell'][2]]
layer(candidate,'Platform')['cells'].append(board)
candidate['maps']=place(candidate['maps'],8,-1)
for s in candidate['sprites']:move(s,8,-1)
right=place(right,10,-1)
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (228<=x<=234):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-b331ec1fdb078ccf'))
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
native_right=place(right,-10,1)
delta=make_delta(neighbor,native_right)
assert index(unpack(neighbor,delta))==index(native_right)
save('neighbor-delta.json',dict(room=adj,oldMountainToCandidate=[10,-1],deltaInNativeWorld=delta,exceptTransferredObjects=[dict(id=adj+'/tilemap-6271823671007955331/spawn--27,-5,0',visualCellId=plate_id,targetRoom=rid,targetMap=layer(candidate,'Platform')['id'],oldMountainToCandidate=[8,-1])],cliffVisualTransfers=edge_transfer))
save('candidate-native.json',candidate)
save('mapping.json',dict(inherited=parent.name+'/neighbor-delta.json',added=added,cliffTransfer=edge_transfer,records=mapping))
mig=root/'Migration/Mountain';formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
src=mig/'s3-collapse-room-summit-116232857.json';proof=read(src)
assembly=read(mig/'s4-formal-assembly-plan.json')
allobjs=read(mig/'room-reconstruction-catalog.json')['objects']
objects=[o for o in allobjs if o.get('roomId')==rid]
supports=[o for o in assembly['supports'] if own(o,rid)]
mechs=[o for o in assembly['mechanisms'] if o['id'] in {z['id'] for z in objects}]
assert not supports
assert {o['id'] for o in proof['platforms']}=={o['id'] for o in supports}

def cells(ms,n):return next(m for m in ms if m['name']==n)['cells']
core=cells(place(original['maps'],8,-1),'Collsion')
assert [q for q in cells(candidate['maps'],'Collsion') if q['id'] not in added]==core
barriers=[bounds(c) for m in all_maps if m['name']=='Collsion' for c in m['cells']]
def hb(h,dx,dy):
    a=h['worldAabb'];return [a['min']['x']+dx,a['min']['y']+dy,a['max']['x']+dx,a['max']['y']+dy]
danger=[];haz=[]
for prefix,dx,dy in [('Follow Cloud',6,0),('Jump to other side',8,-1),('Follow Cloud to other side',10,-1)]:
    ids={s['source']['overrideLayers'][0]['instanceFileID'] for s in world['sprites'] if s['name'].startswith('LevelChip-'+prefix+'/Danger')}
    for h in assembly['hazards']:
        if h['id'].startswith('summit/') and h['id'].split('/')[1] in ids:
            danger.append(hb(h,dx,dy))
            if prefix=='Jump to other side':haz.append(dict(source=h,candidateBounds=hb(h,dx,dy)))
assert len(haz)==3
frames=[[146,13.75,42,48],[188,30.75,42,24],[230,13.75,42,48]]
edges=[q for q in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if 23 in (q['fromNumber'],q['toNumber'])]
assert [(q['fromNumber'],q['fromPort'],q['toNumber'],q['toPort']) for q in edges]==[(24,'Right/2',23,'Left/1'),(23,'Right/0',26,'Left/1')]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
def slot(f,k):return f[1]+f[3]-1-24*(k//3)-7*(k%3+1)
for i,(X,Y,a,b) in enumerate([(188,39.75,2,1),(230,46.75,0,1)]):
    q=edges[i]
    assert re.search(r'fromRoom: '+q['fromId']+r'\s+fromPort: '+q['fromPort']+r'\s+toRoom: '+q['toId']+r'\s+toPort: '+q['toPort'],graph)
    assert frames[i][0]+42==frames[i+1][0]==X and slot(frames[i],a)==slot(frames[i+1],b)==Y
    assert not any(overlaps((X-2,Y,X+2,Y+7),r) for r in barriers+danger)
    assert all((x,Y-1,x+1,Y) in barriers for x in range(X-2,X+2))
scene=(formal/'JumpToOtherSide_Content.unity').read_text(encoding='utf-8-sig')
occupants=[o for o in objects if o['kind']=='collapse-occupancy']
assert len(occupants)==2
stable=[o['id'] for o in objects+supports if o not in occupants]+[h['source']['id'] for h in haz]
assert all(k in scene for k in stable)
def pos(o):return [o['position']['x']+8,o['position']['y']-1]
def prefab_proof(m):
    prefab=root/m['prefab'];guid=re.search(r'guid: (\w+)',Path(str(prefab)+'.meta').read_text())[1]
    doc=next(d for d in scene.split('--- !u!') if d.startswith('1001 ') and m['id'] in d)
    assert 'm_SourcePrefab: {fileID: 100100000, guid: '+guid in doc
    return dict(id=m['id'],prefab=m['prefab'],guid=guid,sha256=sha(prefab),serializedXY=[float(re.search(r'propertyPath: m_LocalPosition\.'+a+r'\s+value: ([-\d.]+)',doc)[1]) for a in ('x','y')],candidateXY=pos(m))
prefabs=[prefab_proof(m) for m in mechs if m['kind'] in ('cloud','collapsing-platform','directional-mushroom')]
assert len(prefabs)==1
collapse=next(m for m in mechs if m['kind']=='collapsing-platform')
pf=(root/collapse['prefab']).read_text(encoding='utf-8-sig')
assert '  m_Name: SourceTile0' in pf and '  m_Name: SourceTile1' in pf and '_occupants:' in pf
checkpoint=next(o for o in objects if o['kind']=='checkpoint')
spawn=[190,40.625];assert pos(checkpoint)==[190,42.25] and '_recoveryPosition: {x: 190, y: 41.53498}' in scene
assert all((x,38.75,x+1,39.75) in barriers for x in (189,190))
assert not any(overlaps((189.5,39.75,190.5,41.5),b) for b in barriers+danger)
support=next(o for o in assembly['supports'] if o['id']==adj+'/tilemap-6271823671007955331/spawn--27,-5,0')
other=(formal/'FollowCloudToOtherSide_Content.unity').read_text(encoding='utf-8-sig').split('--- !u!')
go=next(d for d in other if '  m_Name: '+support['id']+'\n' in d)
gid=go.split('&')[1].split()[0];components=[d for d in other if 'm_GameObject: {fileID: '+gid+'}' in d]
box=next(d for d in components if d.startswith('61 '));tr=next(d for d in components if d.startswith('4 '))
def xy_value(d,k):
    v=re.search(re.escape(k)+r': \{x: ([-\d.]+), y: ([-\d.]+)',d)
    return [float(v[1]),float(v[2])]
w,h=xy_value(box,'m_Size');ox,oy=xy_value(box,'m_Offset')
assert xy_value(tr,'m_LocalScale')==[1,1] and 'm_Father: {fileID: 0}' in tr
assert any('m_UseOneWay: 1' in d for d in components) and 'm_UsedByEffector: 1' in box
bx,by=pos(support);surface=by+oy+h/2;assert [bx,by]==[221.5,46.25] and abs(surface-46.75)<.00001 and w==1
assert sum(c['id']==plate_id for m in all_maps for c in m['cells'])==1 and plate_id in delta['removeIds']
assert abs(bounds(cells(candidate['maps'],'Platform')[0])[0]-(bx-.5))<1e-6
transfer=dict(stableId=support['id'],sourceScene='FollowCloudToOtherSide_Content',targetScene='JumpToOtherSide_Content',sourceRoom=adj,targetRoom=rid,oldSourceCell=original_local,targetCell=board['cell'],visualId=plate_id,serializedPosition=xy_value(tr,'m_LocalPosition'),candidatePosition=pos(support),oneWay=True,colliderSize=[w,h],colliderOffset=[ox,oy],surfaceY=surface,objectFileId=gid,components=[d.splitlines()[0] for d in components])
assert pos(collapse)==[209,41.25]
oldpts=[[189,41.75],[201,42.25],[213.5,47.25],[214,47.75]]
newpts=[[197,40.75],pos(collapse),pos(support),[222,46.75]]
assert newpts==[[x+8,y-1] for x,y in oldpts]
assert (196,39.75,197,40.75) in barriers and (222,45.75,223,46.75) in barriers
save('references.json',dict(positions=[dict(id=o['id'],kind=o['kind'],target=pos(o)) for o in objects],prefabs=prefabs,mechanisms=mechs,collapseOccupants=[o['id'] for o in occupants],stableSceneIds=stable,oneWayTransfer=transfer,hazards=haz,checkpoint=dict(id=checkpoint['id'],center=pos(checkpoint),targetRecovery=spawn),route=dict(points=['takeoff edge','collapsing platform center','one-way center','east landing edge'],old=oldpts,candidate=newpts)))
paths=[src,mig/'s4-formal-assembly-plan.json',mig/'room-reconstruction-catalog.json',atlas/'summit-source-geometry.json',evidence/'mountain-world-seams-20261107/old-seams.json',parent/'approval.json',parent/'candidate-native.json',parent/'neighbor-delta.json',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json',formal/'Summit_Graph.asset',root/collapse['prefab']]+[formal/(name+suffix) for name in ('FollowCloud','JumpToOtherSide','FollowCloudToOtherSide') for suffix in ('.asset','_Content.unity')]
for m in proof['maps']:
    assert sha(root/m['path'])==m['sha256'];paths.append(root/m['path'])
save('plan.json',dict(status='local-awaiting-review',room=room_id,frames=frames,edges=edges,oldWalkSurfaces=[[180,40.75],[220,47.75]],newWalkSurfaces=[[188,39.75],[230,46.75]],sourceRoomTranslation=[8,-1],nextRoomTranslation=[10,-1],coordinatePolicy='Transforms are from old Mountain; candidate vertices already in final world. Neighbor cell delta is in original world; transfer the one-way object only once using references.json.',coreSolidCount=len(core),eastRidgeWidthsAdded=2,newCells=added,cliffOwnership=edge_transfer,westBase=sha(parent/'approval.json'),sourceHashes={str(p.relative_to(root)):sha(p) for p in paths},mappingCounts=Counter(q['mode'] for q in mapping),playTested=False,unityWritten=False,published=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps}
locked={m['id']:m for m in left['maps']+place(inherited,8,-1)}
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
        elif maps is current and s['name'].startswith('LevelChip-Follow Cloud to other side/'):
            s=deepcopy(s);move(s,10,-1)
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
        x=14+i*(w+16);d.text((x,40),['Mountain 原场景','跳向另一侧 · 本地候选 r1'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
        im.paste(pic.resize((w,h),Image.Resampling.NEAREST),(x,68))
    d.text((14,h+78),legend,font=font(15),fill='#e1d7c9');im.save(out/file)
plate('comparison.png','跳向另一侧  /  整关与相邻岩台',[176,28.75,50,30],[184,27.75,50,30],'按左口对齐。两座尖刺岩柱之间的双格破碎平台、右崖前的单向短板与原着陆点沿用同一组相对坐标。',sky=False)
plate('route.png','跳向另一侧  /  跳跃路线',[180,34.75,40,23],[188,33.75,40,23],'实际玩法视野，从左侧起跳沿至右侧落地岩台。两幅图使用相同的像素比例与相机相对夕照。')
plate('left-mouth.png','西口  /  跟随云朵 → 跳向另一侧',[171,33.75,18,15],[177,32.75,18,15],'青线为七格侧口，右图接入已确认的连续岩台。',[(180,40.75,47.75),(188,39.75,46.75)],2)
plate('right-mouth.png','东口  /  跳向另一侧 → 乘云到另一侧',[211,39.75,18,15],[219,38.75,18,15],'单向短板在落地崖左缘；右图从落地后接长两格，青线两侧的草沿与踏面同高。',[(220,47.75,54.75),(230,46.75,53.75)],2)
# Compare both with the assembled locked cells and the actual approved right-mouth PNG.
f=[182,32.75,10,15]
assert not ImageChops.difference(view(f,current,True),view(f,locked,True)).getbbox()
approved=Image.open(parent/'right-mouth.png').convert('RGB');now=Image.open(out/'left-mouth.png').convert('RGB')
box=(750,68,750+14*40,68+15*40)
assert not ImageChops.difference(approved.crop(box),now.crop(box)).getbbox()
save('visual-check.json',dict(lockedWest=f,approvedPng=parent.name+'/right-mouth.png',approvedPngCrop=box,changedPixels=0,preservedAllSourceCollisionCells=True,preservedJumpDistances=True,routeTest='offline only'))
