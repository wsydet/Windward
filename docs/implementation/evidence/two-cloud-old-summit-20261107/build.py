from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'from-wall-to-cloud-flat-r2-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'from-wall-to-cloud-flat-r2-20261107'
rid='summit/1352656841';adj='summit/519855983';room_id='wwr-summit-d9dd906c0be05107'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Two Cloud/')])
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


prior=evidence/'from-wall-to-cloud-old-summit-20261107'
r2=read(parent/'candidate-deltas.json')
left=read(prior/'candidate-native.json')
left['maps']=unpack(left['maps'],r2['FromWallToCloud'])
d1=read(prior/'neighbor-delta.json')
candidate['maps']=unpack(unpack(original['maps'],d1),r2['TwoCloud'])
inherited=deepcopy(candidate['maps'])
pinned={q['cell']['id'] for d in (d1,r2['TwoCloud']) for q in d['upsert']}
def move(c,dx,local=False):
    c['vertices']=[[x+dx,y,z] for x,y,z in c['vertices']]
    if local:c['cell'][0]+=dx
right=deepcopy(neighbor)
for m in right:
    for c in m['cells']:move(c,6)
added=[]
for m in candidate['maps']:
    if m['name'] not in ('Ground','Collsion','Grass2'):continue
    old=m['cells'][:]
    for x in range(140,146):
        for c in old:
            xx,y,*_=bounds(c)
            source=[137,138,139,138,137,139][x-140] if m['name']=='Grass2' or (m['name']=='Ground' and y==28.75) else 139
            if xx!=source:continue
            if m['name']=='Ground' and source!=139 and y!=28.75:continue
            q=deepcopy(c);q['id']=c['id']+'@east-'+str(x)
            move(q,x-source,True);added.append(q['id']);m['cells'].append(q)
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (143<=x<=150):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-926e0f0c9931741e'))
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

import csv,re
def index(maps):return {c['id']:(m['id'],c) for m in maps for c in m['cells']}
old,new=index(neighbor),index(right)
def delta(old,new):
    return dict(removeIds=sorted(old.keys()-new.keys()),upsert=[dict(mapId=m,cell=c) for k,(m,c) in new.items() if old.get(k)!=(m,c)])
# Serialize the neighbor art in its native coordinates, plus ONE placement transform.
native_right=deepcopy(right)
for m in native_right:
    for c in m['cells']:move(c,-6)
right_delta=delta(old,index(native_right))
assert index(unpack(neighbor,right_delta))==index(native_right)
save('neighbor-delta.json',dict(room=adj,oldMountainToCandidate=[6,0],applyToAllRoomObjects=True,deltaInNativeWorld=right_delta))
save('candidate-native.json',candidate)
save('mapping.json',dict(inherited=[str(prior.name),str(parent.name)],records=mapping))
ci=index(candidate['maps']);ii=index(inherited)
assert all(ci[k]==ii[k] for k in pinned if k in ii)
for name in ['Collsion','Platform','Secret']:
    assert [c for c in layer(candidate,name)['cells'] if c['id'] not in added]==layer(dict(maps=inherited),name)['cells']
assert original['sprites']==candidate['sprites']
mig=root/'Migration/Mountain';formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
proof=read(mig/'s3-remaining-cloud-1352656841.json')
for n,h in proof['sourceMapHashes'].items():assert sha(root/n)==h
objs=read(mig/'room-reconstruction-catalog.json')['objects']
assembly=read(mig/'s4-formal-assembly-plan.json')
mechanisms=[o for o in objs if o.get('roomId')==rid]
clouds=[q for q in assembly['mechanisms'] if q['id'] in {o['id'] for o in mechanisms if o['kind']=='cloud'}]
assert len(clouds)==2
hazids={s['source']['overrideLayers'][0]['instanceFileID'] for s in original['sprites'] if '/Danger' in s['name']}
hazards=[q for q in assembly['hazards'] if q['id'].startswith('summit/') and q['id'].split('/')[1] in hazids]
assert hazards
def hb(h):
    a=h['worldAabb'];return (a['min']['x'],a['min']['y'],a['max']['x'],a['max']['y'])
barriers=[bounds(c) for m in all_maps if m['name']=='Collsion' for c in m['cells']]
danger=[hb(q) for q in hazards]
for s in world['sprites']:
    if s['name'].startswith('LevelChip-Follow Cloud/Danger'):
        i=s['source']['overrideLayers'][0]['instanceFileID']
        for q in assembly['hazards']:
            if q['id'].startswith('summit/'+i+'/'):
                x,y,X,Y=hb(q);danger.append((x+6,y,X+6,Y))
frames=[[62,-24.25,42,48],[104,-10.25,42,48],[146,13.75,42,48]]
edges=[q for q in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if 29 in (q['fromNumber'],q['toNumber'])]
assert [(q['fromNumber'],q['fromPort'],q['toNumber'],q['toPort']) for q in edges]==[(25,'Right/0',29,'Left/2'),(29,'Right/0',24,'Left/3')]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
for q in edges:assert re.search(r'fromRoom: '+q['fromId']+r'\s+fromPort: '+q['fromPort']+r'\s+toRoom: '+q['toId']+r'\s+toPort: '+q['toPort'],graph)
def floor_slot(frame,slot):return frame[1]+frame[3]-1-24*(slot//3)-7*(slot%3+1)
for i,(x,y,a,b) in enumerate([(104,15.75,0,2),(146,29.75,0,3)]):
    assert frames[i][0]+42==frames[i+1][0]==x and floor_slot(frames[i],a)==floor_slot(frames[i+1],b)==y
    assert not any(overlaps(r,(x-2,y,x+2,y+7)) for r in barriers+danger)
    assert all((u,y-1,u+1,y) in barriers for u in range(x-2,x+2))
scene=(formal/'TwoCloud_Content.unity').read_text(encoding='utf-8-sig')
objects=mechanisms+hazards+proof['platforms']
ids=[o['id'] for o in objects]
assert all(i in scene for i in ids)
checkpoint=next(o for o in mechanisms if o['kind']=='checkpoint')
def size(doc,field):
    q=re.search(re.escape(field)+r': \{x: ([-\d.]+), y: ([-\d.]+)',doc)
    return [float(q[1]),float(q[2])]
docs=scene.split('--- !u!')
cp=next(d for d in docs if '_checkpointId: '+checkpoint['id'] in d)
ref=re.search(r'm_GameObject: \{fileID: (\d+)\}',cp)[1]
same=[d for d in docs if 'm_GameObject: {fileID: '+ref+'}' in d]
tr=next(d for d in same if d.startswith('4 '));cb=next(d for d in same if d.startswith('61 '))
w,h=size(cb,'m_Size')
assert size(cb,'m_Offset')==[0,0] and size(tr,'m_LocalScale')==[1,1]
assert w>=1 and 18-h/2<=15.75 and 18+h/2>=17.5
assert (106,14.75,107,15.75) in barriers and (105,14.75,106,15.75) in barriers
assert not any(overlaps((105.5,15.75,106.5,17.5),b) for b in barriers+danger)
refs=dict(identities=ids,oldObjects=mechanisms,cloudParameters=clouds,hazards=hazards,platforms=read(parent/'launch-check.json')['platforms'],
 checkpoint=dict(id=checkpoint['id'],serializedCenter=size(tr,'m_LocalPosition'),serializedRecovery=size(cp,'_recoveryPosition'),candidateTriggerCenter=[106,18],triggerSize=[w,h],candidateRecovery=[106,16.625]))
save('references.json',refs)
trace=evidence/'s3-carrier-probe-20261022-123928-two-cloud-route.tsv'
rows=list(csv.DictReader(trace.open(),delimiter='\t'))
start=next(i-1 for i,r in enumerate(rows) if r['state']=='approach:jump')
assert any(r['upperRider']=='True' for r in rows) and rows[-1]['state']=='original exit:idle'
oldScheme=root/'Assets/GameResource/Resources/Config/WindwardPlayer/WindwardWaveTrajectoryCandidate.asset'
newScheme=root/'Assets/Game/Development/Windward/S4/Life/Scheme.asset'
def guid(p):return re.search('guid: (\\w+)',Path(str(p)+'.meta').read_text())[1]
oldCfg=root/'Assets/Game/Development/Windward/Carriers/WindwardCloud1352656841Config.asset'
configs=list((formal/'Trials/TwoCloud').glob('*Config.asset'))
assert len(configs)==6 and guid(oldScheme) in oldCfg.read_text() and all(guid(newScheme) in c.read_text() for c in configs)
for a,b in [('  _ordinaryJump:','  _wallJump:'),('  _speed: 10\n','  _enableJumpResponse:')]:
    assert oldScheme.read_text().split(a)[1].split(b)[0]==newScheme.read_text().split(a)[1].split(b)[0]
launch=rows[start];path=[];contacts=[];cross=None
for r in rows[start:]:
    t=float(r['time'])-float(launch['time']);x=float(r['x'])
    y=15.75+float(r['y'])-float(launch['y']);cx=float(r['cx']);top=float(r['cy'])+.5
    if path and y<=top<path[-1][1] and float(r['vy'])<0:
        last=path[-1];f=(last[1]-last[3])/((last[1]-last[3])-(y-top))
        cross=[last[i]+f*(v-last[i]) for i,v in enumerate((x,y,t,top,cx))]
        path.append(cross);break
    path.append([x,y,t,top,cx])
assert cross and 108.5<=path[0][0]<109
for a,b in zip(path,path[1:]):
    swept=(min(a[0],b[0])-.5,min(a[1],b[1]),max(a[0],b[0])+.5,max(a[1],b[1])+1.75)
    assert not any(overlaps(swept,r) for r in barriers+danger)
x,y,t,top,cx=cross; margin=min(x-.5-(cx-1.5),cx+1.5-(x+.5));assert margin>0
save('jump-check.json',dict(method='Translate recorded pre-contact foot travel to r2 support, intersect descending segment with time-sampled cloud top; swept player 1 x 1.75 checked against candidate solid and damage rectangles.',sample=trace.name,sourceSha=sha(trace),control='running jump with held jump input, with recorded horizontal braking',cloudInitial=read(parent/'launch-check.json')['cloudInitialCollider'],launchX=path[0][0],launchY=15.75,contactX=x,contactFootY=y,flightSeconds=t,fullBodyNarrowestMargin=margin,apexFootY=max(p[1] for p in path),sweptClear=True,path=path,schemes=[str(q.relative_to(root)) for q in [oldScheme,newScheme]],newCandidatePlayTested=False))
basis=[atlas/'summit-source-geometry.json',prior/'candidate-native.json',prior/'neighbor-delta.json',parent/'approval.json',parent/'launch-check.json',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json',mig/'s3-remaining-cloud-1352656841.json',mig/'s4-formal-assembly-plan.json',mig/'room-reconstruction-catalog.json',formal/'Summit_Graph.asset',trace,oldCfg,oldScheme,newScheme,*configs]+[formal/n for n in ('TwoCloud.asset','TwoCloud_Content.unity','FollowCloud.asset','FollowCloud_Content.unity')]
save('plan.json',dict(status='local-awaiting-review',roomId=room_id,frames=frames,edges=edges,portals=[[104,15.75,22.75],[146,29.75,36.75]],newEastColumns=list(range(140,146)),oldEastSeamX=140,addedIds=added,ownership='Apply inherited FromWallToCloud ownership once before batch import; candidate stored with Mountain source-map IDs.',westOwnership=[dict(q,worldBounds=bounds(ci[q['id']][1])) for q in d1['adoptionOwnership'] if q['id'] in ci],neighborPlacementFromOldMountain=[6,0],sourceHashes={str(p.relative_to(root)):sha(p) for p in basis},mappingCounts=Counter(r['mode'] for r in mapping),formalSceneWritten=False,published=False,playTested=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps};locked={m['id']:m for m in left['maps']+inherited}
def view(frame,maps,sky=True):
    x,y,w,h=frame;area=(x,y,x+w,y+h);tiles=[];sprites=[]
    for m in world['maps']:
        m=maps.get(m['id'],m)
        tiles.append(dict(m,cells=[c for c in m['cells'] if overlaps(bounds(c),area)]))
    for s in world['sprites']:
        if s['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if s['name']=='Main Camera (1)/bg1.5':
            if not sky:continue
            s=dict(s,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in s['vertices']])
        elif maps is current and s['name'].startswith('LevelChip-Follow Cloud/'):
            s=deepcopy(s);move(s,6)
        if overlaps(bounds(s),area):sprites.append(s)
    return render(dict(maps=tiles,sprites=sprites),frame)
def px(f,x,y):return round((x-f[0])*S),round((f[1]+f[3]-y)*S)
def bracket(pic,f,x,y):
    d=ImageDraw.Draw(pic);X,Y=px(f,x,y);_,T=px(f,x,y+7)
    d.line((X,T,X,Y-1),fill='#76f3e2',width=2)
    for v in [T,Y-1]:d.line((X-5,v,X+5,v),fill='#76f3e2',width=2)
def jump(pic,f):
    d=ImageDraw.Draw(pic);points=[px(f,*p[:2]) for p in path];d.line(points,fill='#644646',width=4);d.line(points,fill='#fff1a4',width=2)
    for point in (points[0],points[-1]):
        x,y=point;d.ellipse((x-3,y-3,x+3,y+3),fill='#ffec8c',outline='#493734')
    x,y=points[-1];d.rectangle((x-10,y-35,x+9,y-1),outline='#fff5da',width=1)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def sheet(n,title,frame,legend,mark=None,zoom=1,sky=True):
    pics=[view(frame,{},sky),view(frame,current,sky)]
    if mark=='west':
        bracket(pics[0],frame,100,18.75);bracket(pics[1],frame,104,15.75);jump(pics[1],frame)
    if mark=='east':
        bracket(pics[0],frame,140,29.75);bracket(pics[1],frame,146,29.75)
    w,h=pics[0].width*zoom,pics[0].height*zoom
    sheet=Image.new('RGB',(2*w+44,h+112),'#191d24');d=ImageDraw.Draw(sheet)
    d.text((14,6),title,font=font(23),fill='#f9ecd9')
    for i,im in enumerate(pics):
        x=14+i*(w+16);d.text((x,42),['老项目 Mountain','本地候选 · 两朵云 r1'][i],font=font(16),fill=['#d3c5b8','#a7ebd5'][i])
        sheet.paste(im.resize((w,h),Image.Resampling.NEAREST),(x,69))
    d.text((14,h+79),legend,font=font(15),fill='#dbd4ca');sheet.save(out/n)
sheet('comparison.png','两朵云  /  整关与相邻落脚台',[97,-.25,56,42],'同一世界坐标和比例。由左至右依次为首云、中央攀跳处、第二朵云与右侧山脊；宽幅图展开原场景全高。',sky=False)
sheet('left-mouth.png','西侧  /  从墙到云 → 两朵云',[97,12.75,20,13],'青线为接缝。右图黄色为脚底轨迹，白框为按历史助跑长跳样本推算的落脚位置。',mark='west',zoom=2)
sheet('right-mouth.png','东侧  /  两朵云 → 跟随云朵',[134,24.75,20,14],'青线为两关共边。右图在原出口前方接长六格山脊，通道两边共用同一踏面，围栏随邻关定位。',mark='east',zoom=2)
sheet('route.png','两朵云  /  原乘云路线',[103,13.75,40,22],'玩法视野内使用相同的夕照背景、云初始位置和机关图层。')
checks=[]
for f in ([97,11.75,11,12],[107,15.75,2,7]):
    assert ImageChops.difference(view(f,locked),view(f,current)).getbbox() is None
    checks.append(dict(frame=f,changedPixels=0))
save('visual-check.json',dict(unchangedWestAndTakeoff=checks,reference=parent.name,actualMeshesAndUv=True,underBoardBackground='Two background slices at x=108 below deck mapped to pink-wall-background-29.'))
