from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'follow-cloud-to-other-side-old-summit-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'follow-cloud-to-other-side-old-summit-20261107'
rid='summit/2115303512';adj='summit/1570297514';room_id='wwr-summit-b1897687dc8b0c8f'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Near top/')])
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
west=read(parent/'neighbor-delta.json');assert west['room']==rid and west['oldMountainToCandidate']==[12,1]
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



candidate['maps']=place(inherited,12,1)
for item in candidate['sprites']:move(item,12,1)
right=place(neighbor,15,5)

# Maintain a four-cell-wide vertical passage below the already-paired top opening.
openings=[(307,311)]*4
added=[];shifted=[];removed=[]
for m in candidate['maps']:
    raw={bounds(c)[:2]:deepcopy(c) for c in m['cells']}
    def copy_at(sx,sy,x,y):
        c=deepcopy(raw[sx,sy]);c['id']+='@straight-'+str(x)+'-'+str(y)
        move(c,x-sx,y-sy,True);m['cells'].append(c);added.append(c['id']);return c
    def slide(c,dx):
        if dx:
            move(c,dx,0,True);shifted.append([c['id'],dx])
    for c in m['cells'][:]:
        x,y,*_=bounds(c)
        if m['name'] in ('Ground','Collsion'):
            if y>=65.75 and x>=300:
                if x==310:
                    m['cells'].remove(c);removed.append(c['id'])
                else:slide(c,2 if x==311 else 3)
            elif 61.75<=y<=64.75 and x==311:slide(c,1 if y==61.75 else 2)
            elif (x,y)==(308,64.75):slide(c,3)
        if m['name'] in ('Background1','Background3','Grass2') and y>=65.75 and x>=300:slide(c,3)
        if m['name']=='Grass1' and (x,y)==(308,64.75):slide(c,3)
    if m['name'] in ('Ground','Collsion'):
        for y in (61.75,62.75,63.75,64.75):
            for x in range(311,312 if y==61.75 else 313):
                if (x,y)!=(311,64.75):copy_at(310,y,x,y)
        for x in (308,309,310):
            if x!=308 and m['name']=='Ground':
                q=next(c for c in m['cells'] if bounds(c)[:2]==(x,64.75))
                for k in ['sprite','texture','uv']:q[k]=deepcopy(raw[307,64.75][k])
            if x==308:copy_at(307,64.75,x,64.75)
        for i in range(4):
            for x in [303,304,305,306,311,312,313]:
                donor={303:300,306:303,311:308,313:311}.get(x,301)
                copy_at(donor,68.75 if i%2 and (donor,68.75) in raw else 70.75,x,71.75+i)
    if m['name']=='Grass1':
        for x in (308,309,310):
            copy_at(307,64.75,x,64.75);copy_at(307,65.75,x,65.75)
    if m['name'] in ('Background1','Background2','Background3'):
        for (x,y),c in raw.items():
            if y!=70.75 or not 292<=x<=309:continue
            for row in range(4):
                dx=row if m['name']=='Background2' else 3
                q=copy_at(x,y,x+dx,71.75+row)
                if m['name']=='Background1':
                    for k in ['sprite','texture','uv']:q[k]=deepcopy(raw[303,70.75][k])
# Two planks receive the climber at the old lip. Two retain an upper landing beside a two-cell return gap.
platform=next(m for m in right if m['name']=='Platform');transfer=[]
for c in list(platform['cells']):
    x,y,*_=bounds(c)
    if x not in (307,308):continue
    platform['cells'].remove(c);q=deepcopy(c);move(q,2,-4)
    donor=next(o for o in platform['cells'] if bounds(o)[0]==x+2)
    for key in ('texture','sprite','uv'):q[key]=deepcopy(donor[key])
    # Grid origins differ by (28,23), plus five horizontal cells relative to NearTop.
    q['cell']=[c['cell'][0]+33,c['cell'][1]+23,c['cell'][2]]
    layer(candidate,'Platform')['cells'].append(q)
    transfer.append(dict(visualId=c['id'],sourceRoom=adj,targetRoom=rid,targetMap=layer(candidate,'Platform')['id'],candidateXY=[x+2.5,y-3.5],oldMountainToCandidate=[17,1],nativeSourceCell=c['cell'],targetCell=q['cell']))
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (302<=x<=316 and 72.75<=y<=80.75):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-acaa5d947858add3'))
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
# Paint the exposed steps and overhangs using the actual mountain corner shapes.
records={v['id']:v for v in mapping}
occ=occupied['Ground']
for c in layer(candidate,'Ground')['cells']:
    if c['id'] not in added:continue
    x,y,*_=bounds(c);shape=None
    for dx,side in [(-1,'left'),(1,'right')]:
        for dy,edge in [(-1,'bottom'),(1,'top')]:
            h=(x+dx,y) in occ;v=(x,y+dy) in occ
            if not h and not v:shape='outer-'+edge+'-'+side
            elif h and v and (x+dx,y+dy) not in occ and not shape:shape='inner-'+edge+'-'+side
    if shape is None and y>=71.75 and x in (303,306,311,313):
        if (x-1,y) not in occ:shape='edge-left'
        elif (x+1,y) not in occ:shape='edge-right'
    if shape:
        g='purple-summit-29';k=(g,g+'.'+shape);rect=entries[k]['rectBottomLeft'];paint(c,k,rect,False)
        asset=libs[g]['unityRoot']+'/Tiles/Manual-'+k[1]+'.asset';assert Path(asset).is_file()
        records[c['id']].update(mode='manual-shaft-corner',target=k,asset=asset,rect=rect,requestedPolicyAsset=None)

# Continue the existing east face through the six missing grid cells.
fill_rows=[56.75+i for i in range(6)]
for name in ('Ground','Collsion'):
    cells=layer(candidate,name)['cells']
    grid={bounds(c)[:2]:c for c in cells}
    for i,y in enumerate(fill_rows):
        assert (313,y) not in grid and (312,y) in grid
        donor_y=52.75+i%4 if i%4<3 else 51.75
        donor=grid[313,donor_y]
        c=deepcopy(donor)
        c['id']+='@east-wall-'+str(y)
        move(c,0,int(y-donor_y),True)
        cells.append(c)
        added.append(c['id'])
        if name=='Ground':
            item=dict(records[donor['id']],id=c['id'],mode='manual-continuous-right-edge')
            mapping.append(item)
    if name=='Ground':
        group='purple-summit-29'
        for xy in [(311,60.75)]+[(312,y) for y in [55.75,*fill_rows,62.75]]+[(313,55.75)]:
            c=grid[xy]
            entry=group+('.edge-right' if xy[0]==313 else '.interior')
            k=(group,entry)
            rect=entries[k]['rectBottomLeft']
            paint(c,k,rect,False)
            asset=libs[group]['unityRoot']+'/Tiles/Manual-'+entry+'.asset'
            assert (root/asset).is_file()
            records[c['id']].update(mode='manual-continuous-east-wall',target=k,asset=asset,rect=rect,requestedPolicyAsset=None)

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
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit';mig=root/'Migration/Mountain'
assembly=read(mig/'s4-formal-assembly-plan.json');objects=[o for o in read(mig/'room-reconstruction-catalog.json')['objects'] if o.get('roomId')==rid]
currentScene=(formal/'NearTop_Content.unity').read_text(encoding='utf-8-sig')
upperScene=(formal/'VeryClose_Content.unity').read_text(encoding='utf-8-sig')
haz=[];hazBoxes=[]
for prefix,dx,dy in [('Follow Cloud to other side',10,-1),('Near top',12,1),('Very Close',15,5)]:
    ids={s['source']['overrideLayers'][0]['instanceFileID'] for s in world['sprites'] if s['name'].startswith('LevelChip-'+prefix+'/Danger')}
    for h in assembly['hazards']:
        if not h['id'].startswith('summit/') or h['id'].split('/')[1] not in ids:continue
        a=h['worldAabb'];b=[a['min']['x']+dx,a['min']['y']+dy,a['max']['x']+dx,a['max']['y']+dy];hazBoxes.append(b)
        if prefix=='Near top':haz.append(dict(id=h['id'],source=h,candidate=b));assert h['id'] in currentScene
assert len(haz)==1 and all(o['id'] in currentScene for o in objects)
frames=[[230,13.75,42,48],[272,27.75,42,48],[304,75.75,42,24]]
edges=[q for q in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if 32 in [q['fromNumber'],q['toNumber']]]
assert [(q['fromNumber'],q['fromPort'],q['toNumber'],q['toPort']) for q in edges]==[(26,'Right/0',32,'Left/2'),(32,'Top/4',30,'Bottom/0')]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
for q in edges:assert re.search(r'fromRoom: '+q['fromId']+r'\s+fromPort: '+q['fromPort']+r'\s+toRoom: '+q['toId']+r'\s+toPort: '+q['toPort'],graph)
assert frames[0][0]+42==272 and frames[1][1]+48==frames[2][1]==75.75 and 272+1+4*8+2==304+1+2==307
for name,side,slot in [('NearTop',0,4),('VeryClose',1,0)]:
    asset=(formal/(name+'.asset')).read_text(encoding='utf-8-sig')
    assert re.search(r'  - side: '+str(side)+r'\s+slot: '+str(slot)+r'\s+enabled: 1(?:(?!  - side:).)*?geometryVersion: 6(?:(?!  - side:).)*?triggerSize: \{x: 8, y: 1\}',asset,re.S)
solid=lambda ms:[bounds(c) for m in ms if m['name']=='Collsion' for c in m['cells']]
ss=solid(all_maps)
before=set(solid(place(original['maps'],12,1)));after=set(solid(candidate['maps']))
assert all((x>=300 and y>=61.75) or (x==313 and 56.75<=y<=61.75) for x,y,_,_ in before^after)
assert len(after)==len(layer(candidate,'Collsion')['cells'])
for m in candidate['maps']:
    assert len({c['id'] for c in m['cells']})==len(m['cells'])
assert not any(overlaps((307,65.75,311,77.75),b) for b in ss+hazBoxes)
assert all((311,y,312,y+1) in ss for y in [65.75+i for i in range(10)])
assert all((306,y,307,y+1) in ss for y in [67.75+i for i in range(8)])
assert all((x,64.75,x+1,65.75) in ss for x in range(307,311))
assert not any(overlaps((270,53.75,274,60.75),b) for b in ss+hazBoxes) and all((x,52.75,x+1,53.75) in ss for x in range(270,274))
for i,(l,r) in enumerate(openings):
    y=71.75+i
    assert not any(overlaps((l,y,r,y+1),b) for b in ss+hazBoxes)
    assert (l-1,y,l,y+1) in ss and (r,y,r+1,y+1) in ss
assert not any(overlaps((307,74.75,311,77.75),b) for b in ss+hazBoxes)
supports=[]
for o in assembly['supports']:
    if not own(o,adj):continue
    i=o['id'];assert i in upperScene
    g=next(b for b in upperScene.split('--- !u!') if 'm_Name: '+i+'\n' in b)
    gid=g.split('&')[1].split()[0]
    comps=[b for b in upperScene.split('--- !u!') if 'm_GameObject: {fileID: '+gid+'}' in b]
    box=next(b for b in comps if b.startswith('61 '));assert 'm_UsedByEffector: 1' in box and any('m_UseOneWay: 1' in b for b in comps)
    get=lambda key:tuple(map(float,re.search(key+r': \{x: ([-\d.]+), y: ([-\d.]+)',box).groups()))
    w,h=get('m_Size');ox,oy=get('m_Offset');assert w==1 and abs(oy+h/2-.5)<1e-5
    x,y=o['position']['x'],o['position']['y'];shift=(17,1) if x<294 else (15,5)
    dest=[x+shift[0],y+shift[1]];matches=[t for t in transfer if t['candidateXY']==dest]
    for t in matches:t['id']=i
    supports.append(dict(id=i,sourceXY=[x,y],targetXY=dest,owner=rid if matches else adj,surface=dest[1]+oy+h/2,sourceGameObjectFileID=gid,colliderSize=[w,h]))
assert len(supports)==4 and all('id' in t for t in transfer)
assert sorted(s['targetXY'] for s in supports)==sorted([[309.5,72.25],[310.5,72.25],[309.5,76.25],[310.5,76.25]])
assert not any(overlaps((307,65.75,309,77.75),bounds(c)) for m in all_maps if m['name']=='Platform' for c in m['cells'])
# Checkpoint: original solid surface under both feet in the approved west entry.
cp=next(o for o in objects if o['kind']=='checkpoint');assert cp['position']['x']==262
spawn=[274,54.625];assert all((x,52.75,x+1,53.75) in ss for x in [273,274]) and not any(overlaps((273.5,53.75,274.5,55.5),b) for b in ss+hazBoxes)
native=place(right,-15,-5);delta=make_delta(neighbor,native);assert index(unpack(neighbor,delta))==index(native)
save('neighbor-delta.json',dict(room=adj,oldMountainToCandidate=[15,5],deltaInNativeWorld=delta,exceptTransferredObjects=transfer))
save('candidate-native.json',candidate);save('mapping.json',dict(inherited=parent.name+'/neighbor-delta.json',records=mapping,added=added))
save('references.json',dict(stableObjects=[dict(id=o['id'],kind=o['kind'],candidate=[o['position']['x']+12,o['position']['y']+1]) for o in objects],checkpointRecovery=spawn,hazards=haz,oneWayObjects=supports,transfer=transfer))
paths=[atlas/'summit-source-geometry.json',parent/'approval.json',parent/'candidate-native.json',parent/'neighbor-delta.json',mig/'s4-formal-assembly-plan.json',mig/'room-reconstruction-catalog.json',evidence/'mountain-world-seams-20261107/old-seams.json',formal/'Summit_Graph.asset',root/'Assets/Game/Module/WindwardFlow/WindwardRoomPuzzleStandard.cs',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json']+[formal/(n+s) for n in ['FollowCloudToOtherSide','NearTop','VeryClose'] for s in ['.asset','_Content.unity']]
save('plan.json',dict(status='local-awaiting-review',room=room_id,frames=frames,edges=edges,entrance=[272,53.75,60.75],exit=[307,311,75.75],oldExit=[292,296,70.75],sourceRoomTranslation=[12,1],nextRoomTranslation=[15,5],shaftOpenIntervalsBottomToTop=openings,retainedSourceWorldSolidCells=len(before & after),shiftedCells=shifted,removedCells=removed,verticalClearance=[307,65.75,311,77.75],addedIds=added,portChanges=[dict(room=n,port=k,geometryVersionFrom=6,geometryVersionTo=7,triggerSize=[4,1],opening=[307,311],boundaryY=75.75) for n,k in [(rid,'Top/4'),(adj,'Bottom/0')]],adoption='Use final world positions once. Rebuild paired openings, triggers and arrivals; move two identified supports to NearTop once, keep upper two on the right half of VeryClose Bottom/0.',sourceHashes={str(p.relative_to(root)):sha(p) for p in paths},playTested=False,unityWritten=False,published=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps}
locked={m['id']:m for m in left['maps']+place(inherited,12,1)}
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
        elif maps and s['name'].startswith('LevelChip-Near top/'):
            s=deepcopy(s);move(s,12,1)
        elif maps is current and s['name'].startswith('LevelChip-Very Close/'):
            s=deepcopy(s);move(s,15,5)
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
        for im,f,m in zip(pics,[old,new],markers):
            if m[0]=='top':
                _,l,r,y=m;d=ImageDraw.Draw(im);x0,x1=[round((x-f[0])*S) for x in (l,r)];yy=round((f[1]+f[3]-y)*S)
                d.line((x0,yy,x1,yy),fill='#9bffea',width=2)
                for xx in (x0,x1):d.line((xx,yy-5,xx,yy+5),fill='#9bffea',width=2)
            else:bracket(im,f,*m)
    w,h=pics[0].width*zoom,pics[0].height*zoom
    im=Image.new('RGB',(2*w+44,h+111),'#191d24');d=ImageDraw.Draw(im)
    d.text((14,5),title,font=font(23),fill='#f5eee4')
    for i,pic in enumerate(pics):
        x=14+i*(w+16);d.text((x,40),['Mountain 原场景','接近山顶 · 本地候选 r3'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
        im.paste(pic.resize((w,h),Image.Resampling.NEAREST),(x,68))
    d.text((14,h+78),legend,font=font(15),fill='#e1d7c9');im.save(out/file)
plate('extent.png','接近山顶  /  整关地形与上方邻关',[257,39.75,50,42],[269,40.75,50,42],'按西口对齐，两幅使用相同取景比例。最右侧原井道上方接「近在咫尺」。',sky=False)
plate('left-mouth.png','西口  /  乘云到另一侧 → 接近山顶',[253,45.75,15,17],[263,44.75,15,17],'已确认的两级台阶与入口草沿连成实物。青线为七格侧口。',[(260,52.75,59.75),(272,53.75,60.75)],2)
plate('upper-mouth.png','右上出口  /  接近山顶 ↑ 近在咫尺',[286,62.75,18,18],[298,63.75,18,18],'青横线为两房共边上的四格井口。上下板沿右壁对齐，井口左半留作回落。',[('top',292,296,70.75),('top',307,311,75.75)],2)
f=[266,45.75,10,14]
assert not ImageChops.difference(view(f,current,True),view(f,locked,True)).getbbox()
old=Image.open(parent/'right-mouth.png');new=Image.open(out/'left-mouth.png')
box=(630,68,630+12*40,68+17*40)
assert not ImageChops.difference(old.crop(box),new.crop(box)).getbbox()
S=24;render.__globals__['S']=S
def screen(x,y,maps):return view([x,y-24,42,24],maps,True).crop((0,0,1008,567))
# The candidate camera is clamped at the top of the 42x48 frame. Match the old view around the same geography.
pictures=[screen(260,74.75,{}),screen(272,75.75,current)]
sheet=Image.new('RGB',(2058,682),'#191d24');d=ImageDraw.Draw(sheet)
d.text((14,4),'接近山顶  /  单屏攀登路线',font=font(25),fill='#f4e9df')
for i,im in enumerate(pictures):
    x=14+1022*i;d.text((x,39),['Mountain 原场景 · 按西口对齐','本地候选 r3 · 右上井口向上接邻关'][i],font=font(17),fill=['#ead8c7','#a7ebd5'][i]);sheet.paste(im,(x,70))
    if i:
        bot=70+round((75.75-53.75)*24);d.line((x,bot-168,x,bot),fill='#8ff9df',width=3)
        xx=x+35*24;d.line((xx,71,xx+96,71),fill='#8ff9df',width=3)
        for xx0 in [xx,xx+96]:d.line((xx0,68,xx0,77),fill='#8ff9df',width=2)
d.text((14,645),'相同像素比例。右图青线标记西侧入口与顶部出口；井口上方的单向板见局部对照。',font=font(17),fill='#e8ded0');sheet.save(out/'comparison.png')
save('visual-check.json',dict(approvedPng=parent.name+'/right-mouth.png',westMatchedCrop=box,changedPixels=0,candidateCamera=[272,52.125,42,23.625],sourceCameraForComparison=[260,51.125,42,23.625],upperPairGeometryOnly=True))

# Compare the two candidate revisions at an identical camera position.
prior=evidence/'near-top-straight-r2-20261107'
previous=dict(current);previous.update({m['id']:m for m in read(prior/'candidate-native.json')['maps']})
old_solid=set(solid(read(prior/'candidate-native.json')['maps']))
assert old_solid<=after and after-old_solid=={(313,y,314,y+1) for y in fill_rows}
for name in ('references.json','neighbor-delta.json'):
    assert read(prior/name)==read(out/name)
for name in ('Ground','Collsion'):
    cells=layer(candidate,name)['cells']
    positions=[bounds(c)[:2] for c in cells]
    for y in [55.75,*fill_rows,62.75]:
        assert positions.count((313,y))==1 and (314,y) not in positions
# Both maps use the same transformations for adjoining room sprites.
S=20;render.__globals__['S']=S
frame=[308,53.75,8,11]
def revision_picture(maps):
    saved=current.copy()
    current.update(maps)
    try:return view(frame,current,False)
    finally:current.clear();current.update(saved)
pics=[revision_picture(previous),revision_picture(current)]

panel=Image.new('RGB',(684,548),'#191d24')
d=ImageDraw.Draw(panel)
d.text((14,5),'接近山顶  /  右侧岩壁外沿',font=font(23),fill='#f5eee4')
for i,pic in enumerate(pics):
    x=14+336*i
    d.text((x,40),['r2  ·  原凹槽','r3  ·  补齐后的外沿'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
    panel.paste(pic.resize((320,440),Image.Resampling.NEAREST),(x,68))
d.text((14,517),'同一位置与比例。右侧六格缺口补齐，旧接角收进岩壁内部。',font=font(15),fill='#e1d7c9')
panel.save(out/'east-wall.png')
