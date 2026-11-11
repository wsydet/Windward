"""Local, original-world Move With Cloud art candidate. Run from the Windward root."""
from collections import Counter, defaultdict
from copy import deepcopy
import hashlib, json, runpy, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops

root=Path.cwd();out=Path(__file__).resolve().parent;evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106';parent=evidence/'falling-mantis-old-forest-20261107'
read=lambda p:json.loads(p.read_bytes())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,j): (out/n).write_text(json.dumps(j,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
rid='summit/1873305656';adj='summit/845093209';room_id='wwr-summit-395565921bbd0ba2'
for n,h in read(parent/'approval.json')['files'].items():assert sha(parent/n)==h
world=read(atlas/'summit-source-geometry.json')
def own(m,id):return m['id'].startswith(id+'/')
original=dict(maps=[m for m in world['maps'] if own(m,rid)],sprites=[s for s in world['sprites'] if s['name'].startswith('LevelChip-Move with Cloud/')])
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

adjground=next(m for m in neighbor if m['name']=='Ground')
adjpatch=deepcopy([c for c in adjground['cells'] if 20<=bounds(c)[0]<22 and -1.25<=bounds(c)[1]<=1])
materials={'top1.png':'purple-summit-29','rocktile1.png':'grey-earth-29','top4.png':'warm-weathered-background-29'}
ground=layer(candidate,'Ground')['cells']
body_occupied={bounds(c)[:2] for c in ground+adjground['cells']}
bg_occupied={bounds(c)[:2] for m in candidate['maps']+neighbor if m['name']=='Background2' for c in m['cells']}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
requests=[]
for c in ground+adjpatch+layer(candidate,'Background2')['cells']:
    src=Path(c['texture']).name;g=materials[src];x,y=bounds(c)[:2]
    occupied=bg_occupied if src=='top4.png' else body_occupied
    mask=sum(1<<i for i,(a,b) in enumerate(offsets) if (x+a,y+b) in occupied)
    virtual=sum(1<<i for i,(a,b) in enumerate(offsets) if src!='top4.png' and (x+a < -20 or y+b < -12.25))
    requests.append(dict(id=c['id'],group=g,cell=c['cell'],mask=mask,virtual=virtual,room=room_id if own(c,rid) else 'wwr-summit-b2effd177463261a'))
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
    k=rect=None;reason='original-assembled-fragment';path=None
    if rule:
        matching=[o for o in opts if o[0][0]==g]
        # Old black interior and cliff/base material seam carry authored detail.
        if (name=='rocktile1.png' or name=='top4.png') and matching:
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
for m in candidate['maps']:
    if m['name']!='Collsion':
        for c in m['cells']:adapt(c)
for c in adjpatch:adapt(c)
save('neighbor-art-delta.json',dict(room=adj,base='summit-source-geometry.json',replaceById=adjpatch))
save('candidate-native.json',candidate);save('mapping.json',mapping)
assert candidate['sprites']==original['sprites']
assert layer(candidate,'Collsion')==layer(original,'Collsion')
assert {bounds(c) for c in ground}=={bounds(c) for c in layer(original,'Collsion')['cells']}
for a,b in zip(original['maps'],candidate['maps'],strict=True):
    assert [(c['id'],bounds(c)) for c in a['cells']]==[(c['id'],bounds(c)) for c in b['cells']]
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
    m['cells']=[p for c in m['cells'] for p in (assemble(c) if Path(c['texture']).name=='top2.png' else [c])]
save('candidate-native.json',candidate);save('mapping.json',mapping)
solids=[bounds(c) for m in original['maps']+neighbor if m['name']=='Collsion' for c in m['cells']]
assert not any(overlaps(b,(18,1.75,22,8.75)) for b in solids)
assert all(any(a<=x<A and Y==1.75 for a,b,A,Y in solids) for x in (18.01,19.99,20.01,21.99))
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit'
graph=(formal/'Summit_Graph.asset').read_text(encoding='utf-8-sig')
assert 'fromRoom: '+room_id in graph
edge=next(e for e in read(evidence/'mountain-world-seams-20261107/old-seams.json')['currentGraphCrossCheck'] if e['fromNumber']==31 and e['toNumber']==27)
assert edge['fromPort']=='Right/0' and edge['toPort']=='Left/2'
frames=[[-22,-14.25,42,24],[20,-24.25,42,48]]
assert frames[0][0]+42==frames[1][0]==20
for f,slot in zip(frames,[0,2]):
    top=f[1]+f[3]-1-7*slot;assert top==8.75 and top-7==1.75
mig=root/'Migration/Mountain'
objects=[o for o in read(mig/'room-reconstruction-catalog.json')['objects'] if o.get('roomId')==rid]
hazard=next(h for h in read(mig/'s4-formal-assembly-plan.json')['hazards'] if h['id']=='summit/2135680845/danger-9159914072777334422')
assert hazard['enabled'] and hazard['isTrigger'] and hazard['activeInHierarchy']
proof=read(mig/'s3-remaining-cloud-1873305656.json')
for n,h in proof['sourceMapHashes'].items():assert sha(root/n).lower()==h.lower()
mechanisms=read(root/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/mechanisms.json')
current=[r for r in mechanisms['items'] if r.get('roomId')==room_id]
unity=(formal/'MoveWithCloud_Content.unity').read_text(encoding='utf-8-sig')
stable=[o['id'] for o in objects if o['kind'] in ('cloud','checkpoint')]+[hazard['id']]
assert all(i in unity for i in stable)
for row in mapping:
    for q in row.get('parts',[]):assert (root/q['asset']).is_file()
save('references.json',dict(sourceRoom=rid,stableRoom=room_id,oldObjects=objects,pit=hazard,oldSpawn=proof['spawn'],graphEdge=edge,webMechanisms=current,unityStableIdsChecked=stable))
save('plan.json',dict(status='local-candidate-awaiting-review',space='Mountain summit world coordinates',room=room_id,
    oldFrame=[-22,-16,42,24],neighborOldFrame=[20,-26,42,48],proposedFrames=frames,aperture=[20,1.75,8.75],
    arrival='chapter spawn / checkpoint on left ledge',neighborScope='only left mouth preview and isolated art delta; whole room pending',
    bodyCells=len(ground),collisionEdits=0,countByMode=Counter(i['mode'] for i in mapping),sourceHashes=proof['sourceMapHashes'],
    baseHashes={p.relative_to(root).as_posix():sha(p) for p in [atlas/'summit-source-geometry.json',formal/'MoveWithCloud.asset',formal/'WallAndJump.asset',formal/'MoveWithCloud_Content.unity',formal/'Summit_Graph.asset']},
    unityWritten=False,webWritten=False,playTested=False))

render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];render.__globals__['S']=20
crop=[-20,-12.25,40,24]
def visible(c):
    return overlaps(bounds(c),(-23,-15,29,13))
modified={m['id']:m for m in candidate['maps']}
patch={c['id']:c for c in adjpatch}
composed=dict(maps=[],sprites=[])
for src in world['maps']:
    m=modified.get(src['id'],src)
    composed['maps'].append(dict(m,cells=[patch.get(c['id'],c) for c in m['cells'] if visible(c)]))
composed['sprites']=[s for s in world['sprites'] if visible(s) and s['source']['source']!='Assets/Prefab/Temp/ReBirthArea.prefab']
scene=next(s for s in read(atlas/'manifest.json')['scenes'] if s['level']=='summit')
sx,sy,sw,sh=scene['frame'];im=Image.open(atlas/scene['image']).convert('RGB')
def origin(f):
    x,y,w,h=f;return round((x-sx)*20),round((sy+sh-y-h)*20)
def oldview(f):
    x,y=origin(f);return im.crop((x,y,x+20*f[2],y+20*f[3]))
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def plate(f,n,title,caption,port=False):
    pics=[oldview(f),render(composed,f)]
    if port:
        # The panorama is a child of the old camera. Show both sides from the
        # same camera centered over the seam; the chapter overview stays static.
        prior=dict(maps=[dict(m,cells=[c for c in m['cells'] if visible(c)]) for m in world['maps']],
                   sprites=composed['sprites'])
        def camera_view(doc):
            sprites=[]
            for s in doc['sprites']:
                if s['name']=='Main Camera (1)/bg1.5':
                    s=dict(s,vertices=[[x+f[0]+f[2]/2,y+f[1]+f[3]/2,z] for x,y,z in s['vertices']])
                sprites.append(s)
            return render(dict(doc,sprites=sprites),f)
        pics=[camera_view(prior),camera_view(composed)]
        for pic in pics:
            d=ImageDraw.Draw(pic);x=round((20-f[0])*20);y=round((f[1]+f[3]-8.75)*20)
            d.line((x,y,x,y+140),fill='#95e9e1',width=2)
            for t in [y,y+140]:d.line((x-5,t,x+5,t),fill='#95e9e1',width=2)
        pics=[pic.resize((pic.width*2,pic.height*2),Image.Resampling.NEAREST) for pic in pics]
    w,h=pics[0].size;c=Image.new('RGB',(w*2+48,h+122),'#171921');g=ImageDraw.Draw(c)
    g.text((16,8),title,font=font(25),fill='#f5e9d9')
    for i,img in enumerate(pics):
        x=16+i*(w+16);g.text((x,46),['Mountain 原场景','本地候选'][i],font=font(17),fill=['#c6c1bd','#e7c891'][i]);c.paste(img,(x,72))
    g.text((16,h+81),caption,font=font(16),fill='#c6c1bd');c.save(out/n)
plate(crop,'comparison.png','随云移动 · 山顶章节入口','同一取景。左侧云台、中央浮岩、右侧阶地与原项目共享世界坐标。')
plate([14,-1.25,13,12],'right-mouth.png','右侧露天通道 · 随云移动与墙与跳跃','两栏均把随镜头的夕照移到接口取景。青线为 7 格量尺，下端是踏面，上端是拟定触发区顶端。',True)
base=im.resize((sw*8,sh*8),Image.Resampling.NEAREST);x,y=origin(crop)
base.paste(render(composed,crop).resize((crop[2]*8,crop[3]*8),Image.Resampling.NEAREST),(round(x*.4),round(y*.4)))
d=ImageDraw.Draw(base);cx=round((20-sx)*8);yy=round((sy+sh-8.75)*8)
d.line((cx,yy,cx,yy+56),fill='#7fe4e4',width=4)
for room in read(atlas/'manifest.json')['rooms']:
    if room['level']!='summit':continue
    x,y,w,h=room['frame'];px=round((x+w/2-sx)*8);py=round((sy+sh-y-h/2)*8)
    label=room['title'];f=font(17);ww=d.textlength(label,font=f);d.rectangle((px-ww/2-3,py-2,px+ww/2+3,py+22),fill='#20202a');d.text((px-ww/2,py),label,font=f,fill='#f8e9d3')
base.save(out/'summit-placement.png')
