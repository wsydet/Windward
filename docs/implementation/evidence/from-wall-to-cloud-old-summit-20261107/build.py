from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'wall-and-jump-edge-r2-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'wall-and-jump-edge-r2-20261107'
rid='summit/572574749';adj='summit/1352656841';room_id='wwr-summit-99a838857297b1ad'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-From Wall to Cloud/')])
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
inherited=read(parent/'neighbor-delta.json')
assert inherited['room']==rid
candidate['maps']=unpack(original['maps'],inherited)
pinned={q['cell']['id']:q['cell'] for q in inherited['upsert']}
pin_removed=set(inherited['removeIds'])
right=deepcopy(neighbor)
def xy(c):return bounds(c)[:2]
# The first landing and the last takeoff stay at their Mountain heights.
# The old solid summit shelf is wide enough for a local three-step transition.
depth={100:1,101:2,102:3,103:3,104:1,105:1}
shifted=[];removed=[]
def shift(c,dx,dy):
    c['vertices']=[[x+dx,y+dy,z] for x,y,z in c['vertices']]
    c['cell']=[c['cell'][0]+dx,c['cell'][1]+dy,c['cell'][2]]
    shifted.append(dict(id=c['id'],dx=dx,dy=dy))
for m in right:
    kept=[]
    for c in m['cells']:
        x,y=xy(c);d=depth.get(x,0);h=18.75 if x<104 else 16.75
        if m['name']=='Background2' and c['texture'].endswith('top2.png') and 101<=x<=103 and 18.75<=y<=20.75:
            shift(c,1,-3) # Eight slices of one rock on the four-cell low landing.
        elif m['name']=='Background1' and c['texture'].endswith('top2.png') and x<=103 and y in (18.75,19.75):
            shift(c,-4,0) # Fence, as one six-cell prop on the original high shelf.
        elif d and m['name'] in ('Ground','Collsion') and h-1-d<=y<h-1:
            removed.append(c['id']);continue
        elif d and ((m['name'] in ('Ground','Collsion') and y==h-1) or (m['name'] in ('Grass1','Grass2') and h-3<=y<=h+1)):
            shift(c,0,-d)
        kept.append(c)
    m['cells']=kept
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (94<=x<=108 and (m['name'] in ('Ground','Grass1','Grass2') or (m['name'] in ('Background1','Background2') and Path(c['texture']).name=='top2.png'))):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-d9dd906c0be05107'))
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
        if matching and (name!='top1.png' or not (99<=bounds(c)[0]<=106 and 13.75<=bounds(c)[1]<=18.75)):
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
# Gray fill just under the new steps needs a summit concave accent, while the
# undisturbed cores and authored cliff edges retain their native slices.
records={q['id']:q for q in mapping}
for m in right:
    if m['name']!='Ground':continue
    for c in m['cells']:
        x,y=xy(c)
        if not (99<=x<=106 and 14.75<=y<=17.75):continue
        occ=occupied['Ground']
        if not all((x+a,y+b) in occ for a,b in offsets[:4]):continue
        notch=[dx for dx in (-1,1) if (x+dx,y+1) not in occ]
        if len(notch)!=1:continue
        grp='purple-summit-29';entry=grp+'.inner-top-'+('right' if notch[0]==1 else 'left')
        key=(grp,entry);rect=entries[key]['rectBottomLeft'];paint(c,key,rect,False)
        asset=libs[grp]['unityRoot']+'/Tiles/Manual-'+entry+'.asset';assert Path(asset).is_file()
        records[c['id']].update(mode='manual-stair-corner',target=key,rect=rect,asset=asset,requestedPolicyAsset=None)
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

# Two source-grounded candidates meet at the new frame seam. Persist the patch
# against untouched TwoCloud, plus ownership for the eventual batch transaction.
def index(maps):return {c['id']:(m['id'],c) for m in maps for c in m['cells']}
old_neighbor,new_neighbor=index(neighbor),index(right)
delta=dict(room=adj,removeIds=sorted(old_neighbor.keys()-new_neighbor.keys()),upsert=[dict(mapId=mid,cell=c) for k,(mid,c) in new_neighbor.items() if old_neighbor.get(k)!=(mid,c)])
names={m['id']:m['name'] for m in right}
rock_ids=[k for k,(_,c) in new_neighbor.items() if c.get('candidateEntry')=='top2.stones.2' and 102<=xy(c)[0]<=104 and 15.75<=xy(c)[1]<18.75]
assert len(rock_ids)==8
assert all(any(b[0]<=x<b[2] and b[3]==15.75 for b in [bounds(c) for m in right if m['name']=='Collsion' for c in m['cells']]) for x in (102.5,103.5,104.5))
delta['wholeRock']={'owner':room_id,'entry':'top2.stones.2','memberIds':rock_ids}
delta['adoptionOwnership']=[dict(id=k,originalMap=mid,toRoom=room_id,toLayer=names[mid],worldBounds=bounds(c)) for k,(mid,c) in new_neighbor.items() if xy(c)[0]<104 or k in rock_ids]
assert index(unpack(neighbor,delta))==new_neighbor
complete=index(candidate['maps'])
assert all(complete[k][1]==v for k,v in pinned.items()) and not pin_removed.intersection(complete)
assert original['sprites']==candidate['sprites']
assert layer(original,'Platform')==layer(candidate,'Platform')
assert layer(candidate,'Collsion')==layer(dict(maps=unpack(original['maps'],inherited)),'Collsion')
save('candidate-native.json',candidate);save('neighbor-delta.json',delta)
save('mapping.json',dict(inherited=parent.name+'/mapping.json',lockedIds=sorted(pinned),records=mapping))
mig=root/'Migration/Mountain';formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
assembly=read(mig/'s4-formal-assembly-plan.json');proof=read(mig/'s3-remaining-cloud-572574749.json')
for n,h in proof['sourceMapHashes'].items():assert sha(root/n)==h
objects=[o for o in read(mig/'room-reconstruction-catalog.json')['objects'] if o.get('roomId')==rid]
hazid=[s['source']['overrideLayers'][0]['instanceFileID'] for s in original['sprites'] if '/Danger' in s['name']]
hazards=[o for o in assembly['hazards'] if o['id'].startswith('summit/') and o['id'].split('/')[1] in hazid]
nearHazards=[a for a in assembly['hazards'] if a['levelId']=='summit' and a['activeInHierarchy'] and a['enabled'] and a['isTrigger']]
def hazardbox(h):
    v=h['worldAabb'];return tuple(v[g][i] for g,i in [('min','x'),('min','y'),('max','x'),('max','y')])
assert len(hazards)==3
scene=(formal/'FromWallToCloud_Content.unity').read_text(encoding='utf-8-sig')
stable=[o['id'] for o in objects+hazards+proof['platforms']]
other_scene=(formal/'TwoCloud_Content.unity').read_text(encoding='utf-8-sig')
owners={k:('FromWallToCloud' if k in scene else 'TwoCloud' if k in other_scene else None) for k in stable}
assert list(owners.values()).count('TwoCloud')==1 and all(owners.values())
cloud=next(x for x in assembly['mechanisms'] if x['id']==next(o['id'] for o in objects if o['kind']=='cloud'))
edges=[e for e in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if 25 in (e['fromNumber'],e['toNumber'])]
assert [(e['fromNumber'],e['fromPort'],e['toNumber'],e['toPort']) for e in edges]==[(27,'Right/2',25,'Left/2'),(25,'Right/0',29,'Left/2')]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
import re
for e in edges:
    assert re.search(r'fromRoom: '+e['fromId']+r'\s+fromPort: '+e['fromPort']+r'\s+toRoom: '+e['toId']+r'\s+toPort: '+e['toPort'],graph)
frames=read(parent/'plan.json')['frames'][1:]+[[104,-10.25,42,48]]
assert frames[:2]==[[20,-24.25,42,48],[62,-24.25,42,48]]
def slot(frame,side_index):return frame[1]+frame[3]-1-7*(side_index+1)
solids=[bounds(c) for m in all_maps if m['name']=='Collsion' for c in m['cells']]
old_solids=[bounds(c) for m in world['maps'] if m['name']=='Collsion' and any(own(m,k) for k in ('summit/845093209',rid,adj)) for c in m['cells']]
for X,Y,a,b,sa,sb in [(62,1.75,0,1,2,2),(104,15.75,1,2,0,2)]:
    assert frames[a][0]+42==frames[b][0]==X and slot(frames[a],sa)==slot(frames[b],sb)==Y
    clear=(X-2,Y,X+2,Y+7)
    assert not any(overlaps(r,clear) for r in solids+[hazardbox(h) for h in nearHazards])
    assert all((x,Y-1,x+1,Y) in solids for x in range(X-2,X+2))
def floor(x,cap,ss):return max(b[3] for b in ss if b[0]<=x<b[2] and b[3]<cap)
assert all(abs(floor(x+.5,22,solids)-floor(x+1.5,22,solids))<=1 for x in range(96,106))
assert all(floor(x+.5,22,old_solids)==floor(x+.5,22,solids) for x in [94,95,96,97,98,99,106])
# Use the host Player prefab and the actual rooted checkpoint in the serialized
# scene. Recovery is a world-space center, distinct from the trigger transform.
host=(formal/'SummitHost.unity').read_text(encoding='utf-8-sig')
pref=root/'Assets/GameResource/Player/Windward/WindwardPlayer.prefab'
guid=re.search(r'guid: (\w+)',Path(str(pref)+'.meta').read_text())[1]
assert 'm_SourcePrefab: {fileID: 100100000, guid: '+guid in host
assert not any(t in host for t in ('propertyPath: m_Size','propertyPath: m_Offset','propertyPath: m_LocalScale'))
player=next(q for q in pref.read_text(encoding='utf-8-sig').split('--- !u!') if q.startswith('61 '))
def numbers(doc,key):
    m=re.search(re.escape(key)+r': \{x: ([-\d.]+), y: ([-\d.]+)',doc);return [float(m[i]) for i in (1,2)]
width,height=numbers(player,'m_Size');assert (width,height)==(1,1.75) and numbers(player,'m_Offset')==[0,0]
cpid=next(o['id'] for o in objects if o['kind']=='checkpoint')
docs=scene.split('--- !u!');cp=next(d for d in docs if '_checkpointId: '+cpid in d and '_recoveryPosition:' in d)
gid=re.search(r'm_GameObject: \{fileID: (\d+)',cp)[1]
cpdocs=[d for d in docs if 'm_GameObject: {fileID: '+gid+'}' in d]
tr=next(d for d in cpdocs if d.startswith('4 '));cb=next(d for d in cpdocs if d.startswith('61 '))
assert 'm_Father: {fileID: 0}' in tr and numbers(tr,'m_LocalScale')==[1,1] and numbers(cb,'m_Offset')==[0,0] and 'm_IsTrigger: 1' in cb
cx,cy=numbers(tr,'m_LocalPosition');tw,th=numbers(cb,'m_Size');trigger=[cx-tw/2,cy-th/2,cx+tw/2,cy+th/2]
current=numbers(cp,'_recoveryPosition')
position=[63,1.75+height/2]
def box(pos):return (pos[0]-width/2,pos[1]-height/2,pos[0]+width/2,pos[1]+height/2)
body=box(position);assert all(a<=b for a,b in zip((trigger[0],trigger[1],body[2],body[3]),(body[0],body[1],trigger[2],trigger[3])))
assert not any(overlaps(body,r) for r in solids+[hazardbox(h) for h in nearHazards])
rays=[position[0]+dx*width for dx in [-.45,0,.45]]
assert all(abs(floor(x,position[1],solids)-body[1])<1e-6 for x in rays)
assert numbers(cp,'_recoveryPosition')==[64,5.159982]
save('checkpoint.json',dict(id=cpid,oldMountain=proof['spawn'],formalRecovery=current,candidateRecovery=position,activationAabb=trigger,playerPrefab=str(pref.relative_to(root)),bodySize=[width,height],bodyAabb=body,footXs=rays,supportY=body[1],formalPointOverCandidateFloors=[floor(current[0]+dx,6,solids) for dx in (-.45,0,.45)],changes={'_recoveryPosition':position},runtimeVerified=False))
cloud_doc=next(d for d in docs if d.startswith('1001 ') and cloud['id'] in d)
def override(d,field):return float(re.search(r'propertyPath: '+re.escape(field)+r'\s+value: ([-\d.]+)',d)[1])
cloud_formal=[override(cloud_doc,'m_LocalPosition.'+a) for a in ('x','y')]
cloud_old=[cloud['position'][a] for a in ('x','y')]
save('references.json',dict(cloudCenter={'serialized':cloud_formal,'candidateMountain':cloud_old},oldObjects=objects,cloud=cloud,platforms=proof['platforms'],hazards=hazards,stableSceneIds=owners,edges=edges))
files=[atlas/'summit-source-geometry.json',pref,formal/'SummitHost.unity',formal/'Summit_Graph.asset']+[formal/f for f in ('FromWallToCloud.asset','FromWallToCloud_Content.unity','TwoCloud.asset','TwoCloud_Content.unity')]
arrivals={'Left/2':[63.5,2.625],'Right/0':[102.5,16.625],'TwoCloud.Left/2':[105.5,16.625]}
for point in arrivals.values():
    b=box(point)
    assert not any(overlaps(b,r) for r in solids+[hazardbox(h) for h in nearHazards])
    assert all(abs(floor(point[0]+dx,point[1],solids)-b[1])<1e-6 for dx in (-.45,0,.45))
save('plan.json',dict(status='local-candidate-awaiting-review',room=room_id,frames=frames,leftParentSha=sha(parent/'approval.json'),sourceHashes={str(p.relative_to(root)):sha(p) for p in files},mapHashes=proof['sourceMapHashes'],lockedLeftCells=len(pinned),leftOwnership=inherited['adoptionOwnership'],oldSeams=[[60,4.75],[100,18.75]],newSeams=[[62,1.75,8.75],[104,15.75,22.75]],neighborShelfDepth=depth,removedIds=removed,shifted=shifted,portArrivals=arrivals,mappingCounts=Counter(q['mode'] for q in mapping),unityWritten=False,webWritten=False,playTested=False))

# Views use the renderer from the original Mountain atlas, with the same
# orthographic scale and camera-relative sky on both sides of each comparison.
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];render.__globals__['S']=20
current_maps={m['id']:m for m in all_maps}
baseline_maps={m['id']:m for m in left['maps']+unpack(original['maps'],inherited)}
def view(frame,maps,sky=True):
    x,y,w,h=frame;area=(x,y,x+w,y+h);tiles=[];sprites=[]
    for m in world['maps']:
        m=maps.get(m['id'],m)
        tiles.append(dict(m,cells=[c for c in m['cells'] if overlaps(bounds(c),area)]))
    for s in world['sprites']:
        if s['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if sky and s['name']=='Main Camera (1)/bg1.5':
            s=dict(s,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in s['vertices']])
        if overlaps(bounds(s),area):sprites.append(s)
    return render(dict(maps=tiles,sprites=sprites),frame)
def px(frame,x,y):return (round((x-frame[0])*20),round((frame[1]+frame[3]-y)*20))
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def bracket(im,f,X,Y):
    d=ImageDraw.Draw(im);x,y=px(f,X,Y);c='#8bffdf'
    d.line((x,y-140,x,y-1),fill=c,width=2)
    for yy in [y-140,y-1]:d.line((x-4,yy,x+4,yy),fill=c,width=2)
def body_mark(im,f,x,y):
    a,b,A,B=box((x,y));d=ImageDraw.Draw(im);x0,y0=px(f,a,B);x1,y1=px(f,A,b)
    d.rectangle((x0,y0,x1-1,y1-1),outline='#effaff',width=2)
    d.line((x0,y1-1,x1-1,y1-1),fill='#60e9ff',width=2)
def plate(name,title,f,caption,kind=None,zoom=1,sky=True):
    pics=[view(f,{},sky),view(f,current_maps,sky)]
    if kind=='left':
        for im,X,Y,point in zip(pics,[60,62],[4.75,1.75],[(62,6.5),position]):
            bracket(im,f,X,Y);body_mark(im,f,*point)
    if kind=='right':
        for im,X,Y in zip(pics,[100,104],[18.75,15.75]):bracket(im,f,X,Y)
    w,h=pics[0].width*zoom,pics[0].height*zoom
    plate=Image.new('RGB',(2*w+48,h+122),'#171b22');d=ImageDraw.Draw(plate)
    d.text((16,7),title,font=font(23),fill='#f5ecdd')
    for i,im in enumerate(pics):
        x=16+i*(w+16);d.text((x,44),['Mountain 原场景','本地候选'][i],font=font(17),fill=['#d8cbbf','#aee5d0'][i])
        plate.paste(im.resize((w,h),Image.Resampling.NEAREST),(x,70))
    d.text((16,h+82),caption,font=font(15),fill='#d5d0ca');plate.save(out/name)
plate('comparison.png','从墙到云 · 整关与两端接续',[58,-8.25,50,34],'同一世界取景。保留左侧攀跳、中央云与尖刺、右侧两格接应平台；两端都包含邻关实物。',sky=False)
plate('route.png','从墙到云 · 原玩法镜头',[60,1,40,22],'露天夕照随镜头定位。云、尖刺岩台、右边的单向平台和原着陆沿使用同一世界坐标。')
plate('left-mouth.png','左口 · 墙与跳跃接缝与复活落脚',[56,-.25,13,12],'青线为 7 格侧口，白框为恢复位置上的玩家，蓝线为脚底。右图脚底 Y=1.75。','left',2)
plate('right-mouth.png','右口 · 从墙到云接两朵云',[93,10.75,17,15],'同一取景，青线为 7 格侧口。候选在 X=104 接平，最右起跳沿仍为 Y=16.75。','right',2)
# Overlay compare the frozen left result with this candidate independently,
# including all background/decoration layers and the next two visible shelves.
f=[54,-13.25,15,23]
prev=view(f,baseline_maps);after=view(f,current_maps)
difference=ImageChops.difference(prev,after).getbbox()
assert difference is None
save('visual-check.json',dict(leftCrop=f,changedPixelBounds=difference,r2Lock=sha(parent/'approval.json')))

# Chapter layout is composed in continuous Mountain world coordinates.
f=[20,-14.25,121,63];pic=view(f,current_maps,False).resize((1452,756),Image.Resampling.NEAREST)
sheet=Image.new('RGB',(1484,847),'#171b22');d=ImageDraw.Draw(sheet)
d.text((16,6),'山顶总图局部 · 墙与跳跃 / 从墙到云 / 两朵云',font=font(23),fill='#f5ecdd')
for i,(xx,label) in enumerate([(40,'墙与跳跃'),(82,'从墙到云'),(121,'两朵云')]):
    d.text((16+round((xx-f[0])*12),45),label,font=font(16),anchor='mt',fill='#e6cfab')
sheet.paste(pic,(16,75))
for X,Y in [(62,1.75),(104,15.75)]:
    x=16+round((X-f[0])*12);y=75+round((f[1]+f[3]-Y)*12);d.line((x,y-84,x,y-1),fill='#8bffdf',width=2)
sheet.save(out/'chapter-placement.png')
