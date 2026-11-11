from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'very-close-east-ledge-r2-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
parent=evidence/'very-close-east-ledge-r2-20261107'
rid='summit/1296493808';room_id='wwr-summit-2b668dc9eac49684'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Top/')])
candidate=deepcopy(original)
def layer(d,n):return next(m for m in d['maps'] if m['name']==n)
def bounds(c):
    v=c['vertices'];return tuple(f(p[i] for p in v) for f,i in [(min,0),(min,1),(max,0),(max,1)])
def overlaps(a,b):return min(a[2],b[2])>max(a[0],b[0])+1e-6 and min(a[3],b[3])>max(a[1],b[1])+1e-6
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
west=read(parent/'neighbor-delta.json');assert west['room']==rid and west['oldMountainToCandidate']==[18,8]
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



candidate['maps']=place(inherited,18,8)
for item in candidate['sprites']:move(item,18,8)
# Extend the old 40-cell ground to the edge of the 42-cell camera.
edge_additions=[]
for name in ('Ground','Collsion','Grass2'):
    m=layer(candidate,name)
    raw={bounds(c)[:2]:c for c in m['cells']}
    for x in (386,387):
        if name=='Grass2':
            rows=[(y,x-2,y) for y in (91.75,92.75) if (x-2,y) in raw]
        else:
            rows=[(y,385 if y!=91.75 else x-2,y) for y in (88.75,89.75,90.75,91.75)]
            if name=='Ground':
                rows.extend((y,385,88.75) for y in [82.75+i for i in range(6)])
        for y,sx,sy in rows:
            assert (x,y) not in raw
            c=deepcopy(raw[sx,sy]);c['id']+='@east-cap-'+str(x)+'-'+str(y)
            move(c,int(x-sx),int(y-sy),True)
            m['cells'].append(c);edge_additions.append(dict(id=c['id'],map=name,at=[x,y],donor=[sx,sy]))
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29','top3.png':'purple-wall-background-29','top5.png':'pink-wall-background-29'}
all_maps=candidate['maps']+left['maps']
occupied={name:{bounds(c)[:2] for m in all_maps if m['name']==name for c in m['cells']} for name in ('Ground','Background1','Background2','Background3')}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]; targets=[]
for m in candidate['maps']:
    if m['name']=='Collsion':continue
    for c in m['cells']:
        x,y=bounds(c)[:2]
        if c['id'] in pinned:continue
        targets.append(c)
        g=materials.get(Path(c['texture']).name)
        if not g:continue
        occ=occupied[m['name']]
        mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occ)
        requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=0,room=room_id))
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
# PEAK_ART
# Vary the repeated flat stone on the approach. Reuse existing summit skins;
# keep the original silhouette, collision cells, grass and flag platform.
geo={bounds(c)[:2]:c for c in layer(candidate,'Ground')['cells']}
records={r['id']:r for r in mapping}
for dest,donor in [((363,95.75),(360,95.75)),((365,96.75),(359,95.75))]:
    c=geo[dest];sample=geo[donor]
    assert c['candidateGroup']==sample['candidateGroup']=='purple-summit-29'
    assert (dest[0],dest[1]+1) not in geo and (donor[0],donor[1]+1) not in geo
    k=(sample['candidateGroup'],sample['candidateEntry']);rect=sample['candidateAtlasRect']
    assert c['candidateEntry']!=k[1]
    paint(c,k,rect,False)
    records[c['id']].update(mode='hand-picked-summit-top-variant',target=k,rect=rect,asset=records[sample['id']]['asset'])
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

for m in candidate['maps']:
    m['cells']=[p for c in m['cells'] for p in (assemble(c) if c['id'] not in pinned and c['id'] in record and Path(c['texture']).name=='top2.png' else [c])]

# VERIFY_ROOM
import re
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
mig=root/'Migration/Mountain';old_root=root.parent/'Mountain'
scene=(formal/'Top_Content.unity').read_text(encoding='utf-8-sig')
defs=(formal/'Top.asset').read_text(encoding='utf-8-sig')
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
old_seams=evidence/'mountain-world-seams-20261107/old-seams.json'
edges=[edge for edge in read(old_seams)['currentGraphCrossCheck'] if 28 in (edge['fromNumber'],edge['toNumber'])]
assert len(edges)==1 and (edges[0]['fromNumber'],edges[0]['fromPort'],edges[0]['toNumber'],edges[0]['toPort'])==(30,'Right/0',28,'Left/1')
assert re.search(r'fromRoom: '+edges[0]['fromId']+r'\s+fromPort: Right/0\s+toRoom: '+room_id+r'\s+toPort: Left/1',graph)
assert '_roomId: '+room_id in defs and 'side: 2\n    slot: 1\n    enabled: 1' in defs
frame=[346,82.75,42,24];assert frame==read(parent/'plan.json')['frames'][-1]
assert frame[1]+24-1-14==91.75
solid=lambda maps:{bounds(c) for m in maps if m['name']=='Collsion' for c in m['cells']}
old_solids=solid(original['maps']);body=solid(candidate['maps']);across=body|solid(left['maps'])
prior_body={(x+18,y+8,X+18,Y+8) for x,y,X,Y in old_solids}
edge_body={(x,y,x+1,y+1) for x in (386,387) for y in (88.75,89.75,90.75,91.75)}
assert len(old_solids)==278 and body==prior_body|edge_body
assert len(body)==len(layer(candidate,'Collsion')['cells'])
assert all((x,90.75,x+1,91.75) in across for x in range(342,351))
assert all((x,87.75,x+1,88.75) in across for x in range(339,342))
assert not any(overlaps((344,91.75,348,98.75),r) for r in across)
def surface(x):return max(b[3] for b in body if b[0]==x)
heights=[surface(x) for x in range(346,388)]
assert heights[24:26]==[101.75]*2 and heights.count(max(heights))==2
assert heights[-4:]==[92.75]*4
assert len(layer(candidate,'Ground')['cells'])==298
ground_area={bounds(c) for c in layer(candidate,'Ground')['cells']}
assert all((x,y,x+1,y+1) in ground_area for x in (386,387) for y in [82.75+i for i in range(10)])
old_scene=old_root/'Assets/Level/Level-Top.unity'
source=old_scene.read_text(encoding='utf-8-sig')
flags=[]
for s in candidate['sprites']:
    if not s['name'].startswith('LevelChip-Top/temp-flag'):continue
    orig=next(v for v in original['sprites'] if v['id']==s['id'])
    instance=s['context'].split('/')[1]
    assert '1001 &'+instance+'\n' in source
    pre=old_root/s['source']['source']
    prefab=pre.read_text(encoding='utf-8-sig')
    assert 'm_TagString: Flag' in prefab and 'm_IsTrigger: 1' in prefab
    assert 'm_Offset: {x: 0, y: -0.5}' in prefab and 'm_Size: {x: 3, y: 2}' in prefab
    X,Y,R,T=bounds(s);cx=(X+R)/2;cy=(Y+T)/2
    assert [v[:2] for v in s['vertices']]==[[x+18,y+8] for x,y,z in orig['vertices']]
    flags.append(dict(id=s['id'],instance=instance,name=s['name'],active=s['active'],sourcePrefab=s['source']['source'],prefabGuid=re.search(r'guid: (\w+)',Path(str(pre)+'.meta').read_text())[1],sprite=s['sourceSprite'],sourceCenter=[cx-18,cy-8],candidateCenter=[cx,cy],visualBase=Y,interactionBox=[cx-1.5,cy-1.5,cx+1.5,cy+.5],animatorGuid=re.search(r'm_Controller: \{fileID: 9100000, guid: (\w+)',prefab)[1]))
on,off=sorted(flags,key=lambda v:not v['active'])
assert on['active'] and not off['active'] and on['candidateCenter']==[371,103.25]
assert on['visualBase']==surface(370)==surface(371)
assert not any(overlaps((370.5,101.75,371.5,103.5),b) for b in body)
assert overlaps((370.5,101.75,371.5,103.5),on['interactionBox'])
assembly=read(mig/'s4-formal-assembly-plan.json')
exit_info=next(l for l in assembly['levels'] if l['levelId']=='summit')
box=exit_info['exitTriggerBoxes'][0]['worldAabb']
exit_box=[box['min']['x']+18,box['min']['y']+8,box['max']['x']+18,box['max']['y']+8]
assert exit_info['sourceRoute']['nextLevelId']=='ending' and 'WindwardChapterExit' in scene
assert overlaps((385.5,surface(385),386.5,surface(385)+1.75),exit_box)
objects=[o for o in read(mig/'room-reconstruction-catalog.json')['objects'] if o.get('roomId')==rid]
assert all(o['id'] in scene for o in objects)
cp=next(o for o in objects if o['kind']=='checkpoint')
cx=cp['position']['x']+18
recovery=[cx,surface(cx)+.875]
assert not any(overlaps((cx-.5,recovery[1]-.875,cx+.5,recovery[1]+.875),r) for r in body)
# Preserve the source sky pixel grid. Extend its canvas with reflected edge pixels.
import numpy as np
sky=next(s for s in world['sprites'] if s['name']=='Main Camera (1)/bg1.5')
source_sky=tex(sky['texture']);assert source_sky.size==(400,225)
padded=Image.fromarray(np.pad(np.asarray(source_sky),((8,8),(10,10),(0,0)),mode='symmetric'))
padded.save(out/'summit-sky.png')
assert padded.size==(420,241) and padded.getchannel('A').getextrema()==(255,255)
assert padded.crop((10,8,410,233)).tobytes()==source_sky.tobytes()
sky_override=deepcopy(sky)
sky_override['texture']=str((out/'summit-sky.png').relative_to(root))
sky_override['vertices']=[[x+(1 if x>0 else -1),y+(.8 if y>0 else -.8),z] for x,y,z in sky['vertices']]
candidate['cameraBackgroundOverride']=dict(scope=room_id,sourceSha256=sha(Path(sky['texture'])),ppu=10,sourceRectInCandidateTopLeft=[10,8,400,225],sprite=sky_override)
save('candidate-native.json',candidate)
save('mapping.json',dict(inherited=parent.name+'/neighbor-delta.json',records=mapping,manualTopVariants=[[363,95.75],[365,96.75]],counts=Counter(v['mode'] for v in mapping)))
save('references.json',dict(flags=flags,objects=[dict(id=o['id'],kind=o['kind'],target=[o['position']['x']+18,o['position']['y']+8]) for o in objects],checkpointRecovery=recovery,chapterExit=dict(source=exit_info['sourceExitId'],target=exit_box,destination='ending',sceneObject='summit-exit',component='WindwardChapterExit'),flagAdoption='Resolve or restore both source instances, trigger, visual animation and interaction binding. Keep inactive secondary instance disabled.'))
paths=[parent/'approval.json',parent/'neighbor-delta.json',atlas/'summit-source-geometry.json',old_seams,mig/'s4-formal-assembly-plan.json',mig/'room-reconstruction-catalog.json',formal/'Top.asset',formal/'Top_Content.unity',formal/'Summit_Graph.asset',root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json']
save('plan.json',dict(room=room_id,status='local-awaiting-review',frame=frame,roomDeltaFromMountain=[18,8],routeGroundTopFromX346=heights,sourceSolids=278,geometryDifferenceAfterTranslation=len(edge_body),edgeAdditions=edge_additions,skyTexture=sky_override['texture'],edges=edges,incoming=dict(boundaryX=346,openingY=[91.75,98.75],confirmedParent=parent.name),sourceHashes={str(p.relative_to(root)):sha(p) for p in paths},originalFlagSources={str(p):sha(p) for p in [old_scene,pre,old_root/'Assets/Script/InteractionManager.cs',Path(next(v['texture'] for v in candidate['sprites'] if v['id']==on['id']))]},playTested=False,unityWritten=False,published=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];S=20;render.__globals__['S']=S
current={m['id']:m for m in all_maps}
hazard_art=layer(left,'HazardArt');thorns=hazard_art['cells']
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
            if maps:s=sky_override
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
        x=14+i*(w+16);d.text((x,40),['Mountain 原场景','山顶 · 本地候选 r2'][i],font=font(17),fill=['#d3c5b8','#a7ebd5'][i])
        im.paste(pic.resize((w,h),Image.Resampling.NEAREST),(x,68))
    d.text((14,h+78),legend,font=font(15),fill='#e1d7c9');im.save(out/file)
plate('left-mouth.png','左口  /  近在咫尺 → 山顶',[320,77.75,16,15],[338,85.75,16,15],'右图从三格岩坎上岸，经青线进入山顶。两侧踏面齐平，侧口净高七格。',[(328,83.75,90.75),(346,91.75,98.75)],2)
prior_pixels=Image.open(parent/'right-mouth.png')
left_pixels=Image.open(out/'left-mouth.png')
# Fixed crop contains the three-cell step, fence, seam and five cells of the receiver.
roi=(670+1*40,68,670+13*40,668)
assert ImageChops.difference(prior_pixels.crop(roi),left_pixels.crop(roi)).getbbox() is None
plate('summit-flag.png','峰顶  /  登顶踏面与插旗点',[345,87.75,16,12],[363,95.75,16,12],'发光处是老项目启用的插旗点。两图按旗位对齐，旗脚落在峰顶的两格踏面上。',zoom=2)
S=24;render.__globals__['S']=S
def screen(x,top,maps):
    return view([x,top-24,42,24],maps,True).crop((0,0,1008,567))
sheet=Image.new('RGB',(2058,681),'#191d24');d=ImageDraw.Draw(sheet)
d.text((14,4),'山顶  /  从西侧岩台登顶',font=font(25),fill='#f4e9df')
for i,(pic,label) in enumerate([(screen(328,98.75,{}),'Mountain 老项目原场景'),(screen(346,106.75,current),'本地候选 r2')]):
    x=14+1022*i;d.text((x,39),label,font=font(17),fill=['#ead8c7','#a7ebd5'][i]);sheet.paste(pic,(x,70))
    if i:
        hi=70+round((106.75-98.75)*24);d.line((x,hi,x,hi+7*24),fill='#8ff9df',width=2)
d.text((14,644),'两图取景范围相对原地形一致。青线为已接平的左口，中间最高处保留原插旗点，右坡通往结局。',font=font(16),fill='#e8ded0')
sheet.save(out/'comparison.png')
save('visual-check.json',dict(approved=parent.name+'/right-mouth.png',leftMatchedCrop=roi,changedPixels=0,oldView=[328,75.125,42,23.625],candidateView=[346,83.125,42,23.625],flagMatchedRelativeBounds=True))

prior=evidence/'top-old-summit-20261107'
assert read(out/'references.json')==read(prior/'references.json')
# Show identical pieces of the actual single-screen images, including the sky edge.
crop=(1036+32*24,70,1036+42*24,70+567)
panels=[Image.open(folder/'comparison.png').crop(crop) for folder in (prior,out)]
edge=Image.new('RGB',(516,630),'#191d24');label=ImageDraw.Draw(edge)
for i,panel in enumerate(panels):
    x=12+252*i;label.text((x,8),['r1 · 右端露底','r2 · 岩台与天空延伸'][i],font=font(18),fill=['#d3c5b8','#a7ebd5'][i]);edge.paste(panel,(x,48))
edge.save(out/'right-edge.png')
