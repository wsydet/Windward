from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'near-top-east-wall-r3-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'near-top-east-wall-r3-20261107'
rid='summit/1570297514';adj='summit/1296493808';room_id='wwr-summit-acaa5d947858add3'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Very Close/')])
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
west=read(parent/'neighbor-delta.json');assert west['room']==rid and west['oldMountainToCandidate']==[15,5]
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



candidate['maps']=place(inherited,15,5)
for item in candidate['sprites']:move(item,15,5)
right=place(neighbor,18,8)

# The original fence bridges the old room seam. Shorten its repeated middle
# section so both end posts stand on the new level summit landing.
fence=next(m for m in right if m['name']=='Background3')
for c in fence['cells'][:]:
    x,y=bounds(c)[:2]
    if y not in (91.75,92.75):continue
    if x in (346,347):fence['cells'].remove(c)
    elif 342<=x<346:move(c,2,0,True)

# Match the shared side slot after the original final landing. The deep visual
# skirt under Top follows that room's offset. Its original owner stays VeryClose.
added=[];skirt=[]
for m in candidate['maps']:
    cells=m['cells']
    raw={bounds(c)[:2]:deepcopy(c) for c in cells}
    def add(sx,sy,x,y):
        c=deepcopy(raw[sx,sy])
        c['id']+='@east-'+str(x)+'-'+str(y)
        move(c,int(x-sx),int(y-sy),True)
        cells.append(c);added.append(c['id'])
        return c
    if m['name']=='Ground':
        for c in cells:
            if bounds(c)[0]>=343:
                move(c,3,3,True);skirt.append(c['id'])
    if m['name'] in ('Ground','Collsion'):
        for x in range(342,346):
            top=90.75
            for i in range(88 if x==342 else 75,int(top)+1):
                y=i+.75
                add(342,87.75 if y==top else 86.75,x,y)
            if x>=343 and m['name']=='Ground':
                for i in range(62,75):add(342,74.75,x,i+.75)
    if m['name']=='Grass2':
        for c in cells:
            if bounds(c)[0]==342:move(c,0,3,True)
        for x in (343,344,345):
            h=3
            for i in (87,88):
                donor=341 if (341,i+.75) in raw else 342
                add(donor,i+.75,x,i+.75+h)
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+right+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']+right:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if own(c,adj) and not (344<=x<352 and 85.75<=y<=95.75):continue
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id if own(c,rid) else 'wwr-summit-2b668dc9eac49684'))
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
# Joined faces belong to the black stone core. Only exposed edges get a rim.
faces={(341,87.75):'edge-top',(342,87.75):'inner-top-left',
       (342,88.75):'edge-left',(342,89.75):'edge-left',(342,90.75):'outer-top-left',
       (343,90.75):'edge-top',(344,90.75):'edge-top',(345,90.75):'edge-top'}
records={r['id']:r for r in mapping}
for c in layer(candidate,'Ground')['cells']:
    shape=faces.get(bounds(c)[:2])
    if not shape:continue
    g='purple-summit-29';entry=g+'.'+shape;k=(g,entry)
    rect=entries[k]['rectBottomLeft'];paint(c,k,rect,False)
    asset=libs[g]['unityRoot']+'/Tiles/Manual-'+entry+'.asset'
    assert (root/asset).is_file()
    records[c['id']].update(mode='east-stair-join',target=k,rect=rect,asset=asset,requestedPolicyAsset=None)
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

grass=layer(candidate,'Grass2')
thorns=[c for c in grass['cells'] if Path(c['texture']).name=='danger.png']
assert len(thorns)==15
thorn_ids={c['id'] for c in thorns}
grass['cells']=[c for c in grass['cells'] if c['id'] not in thorn_ids]
hazard_art=dict(grass,id=grass['id']+'@hazard-art',name='HazardArt',sourceMap=grass['id'],
                order=layer(candidate,'Ground')['order']-1,cells=thorns)
candidate['maps'].append(hazard_art)
all_maps.append(hazard_art)

import re
def index(ms):return {c['id']:(m['id'],c) for m in ms for c in m['cells']}
def make_delta(a,b):
    a,b=index(a),index(b)
    return dict(removeIds=sorted(a.keys()-b.keys()),upsert=[dict(mapId=m,cell=c) for k,(m,c) in b.items() if a.get(k)!=(m,c)])
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
mig=root/'Migration/Mountain'
seam_file=evidence/'mountain-world-seams-20261107/old-seams.json'
seams=read(seam_file)
edges=[q for q in seams['currentGraphCrossCheck'] if 30 in (q['fromNumber'],q['toNumber'])]
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
assert [(q['fromNumber'],q['fromPort'],q['toNumber'],q['toPort']) for q in edges]==[(32,'Top/4',30,'Bottom/0'),(30,'Right/0',28,'Left/1')]
for q in edges:
    assert re.search(r'fromRoom: '+q['fromId']+r'\s+fromPort: '+q['fromPort']+r'\s+toRoom: '+q['toId']+r'\s+toPort: '+q['toPort'],graph)
for name,side,slot in [('VeryClose',3,0),('Top',2,1)]:
    asset=(formal/(name+'.asset')).read_text(encoding='utf-8-sig')
    chunk=asset.split('  - side: '+str(side)+'\n    slot: '+str(slot)+'\n')[1].split('  - side:')[0]
    assert 'enabled: 1' in chunk and 'triggerSize: {x: 1, y: 7}' in chunk
frames=[[272,27.75,42,48],[304,75.75,42,24],[346,82.75,42,24]]
assert 304+42==346 and 75.75+24-1-7==82.75+24-1-14==91.75
def solids(maps):return {bounds(c) for m in maps if m['name']=='Collsion' for c in m['cells']}
before=solids(place(inherited,15,5));after=solids(candidate['maps']);both=solids(all_maps)
assert before<=after and {b for b in after-before if b[0]<342}==set()
assert len(after)==len(layer(candidate,'Collsion')['cells'])
for m in candidate['maps']:
    assert len({q['id'] for q in m['cells']})==len(m['cells'])
for x in range(326,330):
    assert (x,82.75,x+1,83.75) in solids(original['maps']+neighbor)
profile=[max(b[3] for b in both if b[0]==x) for x in range(339,350)]
assert profile==[88.75]*3+[91.75]*8
assembly=read(mig/'s4-formal-assembly-plan.json')
scene=(formal/'VeryClose_Content.unity').read_text(encoding='utf-8-sig')
objects=[o for o in read(mig/'room-reconstruction-catalog.json')['objects'] if o.get('roomId')==rid]
haz=[];boxes=[]
for prefix,dx,dy in [('Very Close',15,5),('Near top',12,1),('Top',18,8)]:
    hazard_ids={s['source']['overrideLayers'][0]['instanceFileID'] for s in world['sprites'] if s['name'].startswith('LevelChip-'+prefix+'/Danger')}
    for h in assembly['hazards']:
        if not h['id'].startswith('summit/') or h['id'].split('/')[1] not in hazard_ids:continue
        a=h['worldAabb'];rect=[a['min']['x']+dx,a['min']['y']+dy,a['max']['x']+dx,a['max']['y']+dy];boxes.append(rect)
        if prefix=='Very Close':
            assert h['id'] in scene
            haz.append(dict(id=h['id'],source=a,target=rect))
assert len(haz)==4 and all(o['id'] in scene for o in objects)
supports=read(parent/'references.json')['oneWayObjects']
platforms=[bounds(c) for m in all_maps if m['name']=='Platform' for c in m['cells']]
for s in supports:
    x,y=s['targetXY']
    assert (x-.5,y-.5,x+.5,y+.5) in platforms and s['id'] in scene
assert len(supports)==4
for area in [(344,91.75,348,98.75),(307,65.75,311,77.75)]:
    assert not any(overlaps(area,b) for b in list(both)+boxes)
assert not any(overlaps((307,65.75,309,77.75),b) for b in platforms)
recovery=re.search(r'_recoveryPosition: \{x: ([\d.]+), y: ([\d.]+)\}',scene)
rx,ry=float(recovery[1])+15,float(recovery[2])+5
assert (312,76.75,313,77.75) in both and not any(overlaps((rx-.5,77.75,rx+.5,79.5),b) for b in list(both)+boxes)
native=place(right,-18,-8);delta=make_delta(neighbor,native)
assert index(unpack(neighbor,delta))==index(native)
save('neighbor-delta.json',dict(room=adj,oldMountainToCandidate=[18,8],deltaInNativeWorld=delta))
save('candidate-native.json',candidate)
save('mapping.json',dict(inherited=parent.name+'/neighbor-delta.json',records=mapping,added=added,visualSkirtTranslatedWithTop=skirt))
save('references.json',dict(stableObjects=[dict(id=o['id'],kind=o['kind'],targetXY=[o['position']['x']+15,o['position']['y']+5]) for o in objects],checkpointRecovery=[rx,ry],hazards=haz,oneWayObjects=supports,sharedOwnersFrom=parent.name+'/references.json'))
paths=[parent/'approval.json',parent/'neighbor-delta.json',atlas/'summit-source-geometry.json',seam_file,mig/'room-reconstruction-catalog.json',mig/'s4-formal-assembly-plan.json',formal/'Summit_Graph.asset',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json']+[formal/(n+e) for n in ('NearTop','VeryClose','Top') for e in ('.asset','_Content.unity')]
save('plan.json',dict(status='local-awaiting-review',room=room_id,frames=frames,connections=edges,oldMountainToCandidate=[15,5],oldMountainToNeighbor=[18,8],incoming=dict(x=[307,311],y=75.75,returnLane=[307,309],useParentPortPlan=True),outgoing=dict(oldSurface=[328,83.75],surface=[346,91.75],clearHeight=7,heightProfileFromX339=profile),additionalSolidCells=sorted(after-before),visualOnlyUnderlayCellsMoved=len(skirt),sourceHashes={str(p.relative_to(root)):sha(p) for p in paths},playTested=False,unityWritten=False,published=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps}
locked={m['id']:m for m in left['maps']+place(inherited,15,5)}
def view(frame,maps,sky):
    x,y,w,h=frame;area=(x,y,x+w,y+h);tiles=[];sprites=[]
    for m in world['maps']:
        m=maps.get(m['id'],m)
        tiles.append(dict(m,cells=[c for c in m['cells'] if overlaps(bounds(c),area)]))
    if hazard_art['id'] in maps:
        tiles.append(dict(hazard_art,cells=[c for c in thorns if overlaps(bounds(c),area)]))
    for s in world['sprites']:
        if s['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if s['name']=='Main Camera (1)/bg1.5':
            if not sky:continue
            s=dict(s,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in s['vertices']])
        elif maps and s['name'].startswith('LevelChip-Top/'):
            s=deepcopy(s);move(s,18,8)
        elif maps and s['name'].startswith('LevelChip-Near top/'):
            s=deepcopy(s);move(s,12,1)
        elif maps and s['name'].startswith('LevelChip-Very Close/'):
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
        x=14+i*(w+16);d.text((x,40),['Mountain 原场景','近在咫尺 · 本地候选 r2'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
        im.paste(pic.resize((w,h),Image.Resampling.NEAREST),(x,68))
    d.text((14,h+78),legend,font=font(15),fill='#e1d7c9');im.save(out/file)
plate('bottom-mouth.png','底口  /  接近山顶 ↑ 近在咫尺',[286,62.75,18,18],[298,63.75,18,18],'青线是四格底口。右侧两段板相隔四格，左侧两格从岩台一直通到井口。',[('top',292,296,70.75),('top',307,311,75.75)],2)
plate('right-mouth.png','东口  /  近在咫尺 → 山顶',[320,77.75,16,15],[338,85.75,16,15],'青线为跨房位置。老图从岩台顶面走过；候选从下方岩台跃上三格高的岩坎，沿上方平地进入山顶。',[(328,83.75,90.75),(346,91.75,98.75)],2)
old_plate=Image.open(parent/'upper-mouth.png')
new_plate=Image.open(out/'bottom-mouth.png')
# Same camera, including both ends of both planks and the two-cell return lane.
roi=(14+736+8*40,68+4*40,14+736+14*40,68+12*40)
assert ImageChops.difference(old_plate.crop(roi),new_plate.crop(roi)).getbbox() is None
S=24
render.__globals__['S']=S
def screen(x,top,maps):
    return view([x,top-24,42,24],maps,True).crop((0,0,1008,567))
sheet=Image.new('RGB',(2058,681),'#191d24');d=ImageDraw.Draw(sheet)
d.text((14,4),'近在咫尺  /  从直井到山顶',font=font(25),fill='#f4e9df')
for i,(pic,label) in enumerate([(screen(288,94.75,{}),'Mountain 老项目原场景'),(screen(304,99.75,current),'本地候选 r2')]):
    x=14+1022*i
    d.text((x,39),label,font=font(17),fill=['#ead8c7','#a7ebd5'][i]);sheet.paste(pic,(x,70))
    if i:
        d.line((x+3*24,636,x+7*24,636),fill='#8ff9df',width=2)
        d.line((x+1006,94,x+1006,262),fill='#8ff9df',width=2)
d.text((14,644),'青线标出候选的左下底口与右上出口。两幅同为单屏，使用相同的世界比例。',font=font(16),fill='#e8ded0')
sheet.save(out/'comparison.png')
save('visual-check.json',dict(approved=parent.name+'/upper-mouth.png',pixelMatchedRegion=roi,changedPixels=0,oldView=[288,71.125,42,23.625],candidateView=[304,76.125,42,23.625],approachHeightsFromX339=profile))

prior=evidence/'very-close-old-summit-20261107'
prior_maps=read(prior/'candidate-native.json')['maps']
expected={(342,89.75,343,90.75),(342,90.75,343,91.75),(343,90.75,344,91.75)}
assert after-solids(prior_maps)==expected and solids(prior_maps)<=after
assert read(out/'references.json')==read(prior/'references.json') and read(out/'neighbor-delta.json')==read(prior/'neighbor-delta.json')
assert not any(overlaps((339,88.75,342,94.75),b) or overlaps((342,91.75,346,98.75),b) for b in list(both)+boxes)
# Compare the two candidate halves at identical camera coordinates.
crop=(670,68+100,1310,668)
panels=[Image.open(folder/'right-mouth.png').crop(crop) for folder in (prior,out)]
image=Image.new('RGB',(1324,580),'#191d24')
d=ImageDraw.Draw(image)
for i,panel in enumerate(panels):
    x=14+i*656
    d.text((x,10),['r1  ·  逐级抬高','r2  ·  一次跃上三格岩坎'][i],font=font(19),fill=['#d3c5b8','#a7ebd5'][i])
    image.paste(panel,(x,46))
d.text((14,551),'同一位置与比例，青线标记通往「山顶」的房间接缝。',font=font(15),fill='#e8ded0')
image.save(out/'ledge-revisions.png')
# Project a recorded summit jump onto the new ledge, through first contact.
sample_path=evidence/'two-cloud-old-summit-20261107/jump-check.json'
sample=read(sample_path)
x0,y0=339.15,88.75
path=[]
for x,y,t,*_ in sample['path']:
    point=(x0+x-sample['launchX'],y0+y-sample['launchY'],t)
    if path and path[-1][1]>91.75 and point[1]<=91.75:
        a,b,ta=path[-1]
        fraction=(b-91.75)/(b-point[1])
        path.append((a+fraction*(point[0]-a),91.75,ta+fraction*(t-ta)))
        break
    path.append(point)
assert path[-1][1]==91.75 and path[-1][0]-.5>=342
for (x1,y1,_),(x2,y2,_) in zip(path,path[1:]):
    swept=(min(x1,x2)-.5,min(y1,y2),max(x1,x2)+.5,max(y1,y2)+1.75)
    assert not any(overlaps(swept,r) for r in list(both)+boxes)
save('jump-check.json',dict(exampleSource=str(sample_path.relative_to(root)),sourceSha=sha(sample_path),launch=path[0],firstContact=path[-1],playerSize=[1,1.75],sampleApexAboveLaunch=round(max(y for x,y,t in path)-y0,3),sweptClear=True,playTested=False))
