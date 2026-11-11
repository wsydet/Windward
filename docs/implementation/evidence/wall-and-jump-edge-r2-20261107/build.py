"""Local art revision on the confirmed world grid. Run from the Windward root."""
from collections import Counter,defaultdict
from copy import deepcopy
import hashlib,json,runpy
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont

out=Path(__file__).resolve().parent
base=out.parent/'wall-and-jump-old-summit-20261107'
atlas=out.parent/'mountain-original-atlas-20261106'
prior=out.parent/'move-with-cloud-old-summit-20261107'
def read(p):return json.loads(p.read_bytes())
def write(name,data):(out/name).write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def xy(c):return tuple(round(min(v[i] for v in c['vertices']),6) for i in (0,1))
def bounds(c):return (*xy(c),*(max(v[i] for v in c['vertices']) for i in (0,1)))
def byid(maps):return {c['id']:(m['id'],c) for m in maps for c in m['cells']}
def layer(maps,name):return next(m for m in maps if m['name']==name)
world=read(atlas/'summit-source-geometry.json');left=read(prior/'candidate-native.json')
room=read(base/'candidate-native.json');delta=read(base/'neighbor-delta.json');plan=read(base/'plan.json')
mapping=read(base/'mapping.json');records={q['id']:q for q in mapping};locked=set(plan['lockedLeftIds'])
for name,h in read(prior/'approval.json')['files'].items():assert sha(prior/name)==h
oldright=[m for m in world['maps'] if m['id'].startswith(delta['room']+'/')]
def unpack(maps,d):
    result=deepcopy(maps);updates=defaultdict(dict);removed=set(d['removeIds'])
    for q in d['upsert']:updates[q['mapId']][q['cell']['id']]=deepcopy(q['cell'])
    for m in result:
        u=updates[m['id']]
        m['cells']=[u.pop(c['id'],c) for c in m['cells'] if c['id'] not in removed]+list(u.values())
    return result
right=unpack(oldright,delta)
r1maps=deepcopy(room['maps']+right)
raw={c['id']:c for m in world['maps'] if m['name']=='Ground' for c in m['cells']}
catalog=read(Path('Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json'))
lib=next(g for g in catalog['libraries'] if g['id']=='purple-summit-29')
def tex(p):
    if p not in cache:cache[p]=Image.open(p).convert('RGBA')
    return cache[p]
cache={};entries={e['id']:e for e in lib['entries']};identical=defaultdict(list)
def native_pixels(c):
    im=tex(c['texture']);u,v=zip(*c['uv'])
    return im.crop((round(min(u)*im.width),round((1-max(v))*im.height),round(max(u)*im.width),round((1-min(v))*im.height))).convert('RGBa').tobytes()
for e in entries.values():
    im=tex(e['unitySprite']);x,y,w,h=e['rectBottomLeft']
    identical[im.crop((x,im.height-y-h,x+w,im.height-y)).convert('RGBa').tobytes()].append(e)
def apply(c,e,source=None):
    im=tex(e['unitySprite']);x,y,w,h=e['rectBottomLeft']
    if source:
        uu,vv=zip(*source['uv'])
        uv=[((u-min(uu))/(max(uu)-min(uu)),(v-min(vv))/(max(vv)-min(vv))) for u,v in source['uv']]
    else:
        l,b,r,t=bounds(c);uv=[((X-l)/(r-l),(Y-b)/(t-b)) for X,Y,Z in c['vertices']]
    c.update(texture=e['unitySprite'],sprite=e['targetSprite'],candidateGroup=lib['id'],candidateEntry=e['id'],candidateAtlasRect=e['rectBottomLeft'],uv=[[(x+w*u)/im.width,(y+h*v)/im.height] for u,v in uv])
def set_art(c,e,reason,donor=None):
    prev=deepcopy(c);apply(c,e,donor)
    if c==prev:return
    path=lib['unityRoot']+'/Tiles/Manual-'+e['id']+'.asset'
    assert Path(path).is_file()
    row=records[c['id']]
    row.update(mode=reason,target=[lib['id'],e['id']],rect=e['rectBottomLeft'],asset=path,requestedPolicyAsset=None)
    edits.append(dict(id=c['id'],xy=xy(c),before=prev['candidateEntry'],after=e['id'],mode=reason))
all_after=left['maps']+room['maps']+right
ground={xy(c) for m in all_after if m['name']=='Ground' for c in m['cells']}
oldground={xy(c) for c in raw.values()}
adjacent=[(0,1),(1,0),(0,-1),(-1,0),(1,1),(-1,1),(1,-1),(-1,-1)]
def neighbors(pt,occ):return tuple((pt[0]+dx,pt[1]+dy) in occ for dx,dy in adjacent)
edits=[]
for m in room['maps']+right:
    if m['name']!='Ground':continue
    for c in m['cells']:
        pos=xy(c);x,y=pos;id=c['id']
        if id in locked or id not in records:continue
        mask=neighbors(pos,ground)
        if all(mask):continue
        above,east,below,west,ne,nw,se,sw=mask
        if (x,y)==(52,-13.25):
            set_art(c,entries[lib['id']+'.outer-bottom-left'],'exposed-cliff-return')
        elif x>=50 and y<0 and (x>=58 or (x>=52 and y<-9)) and c.get('candidateGroup')=='grey-earth-29':
            # Exposed lower flank used the black fill. Match the silhouette
            # strip above it without extending a contour into touching rock.
            if not below and not east:shape='outer-bottom-right'
            elif not below and not west:shape='outer-bottom-left'
            elif not below:shape='edge-bottom'
            elif not east:shape='edge-right'
            elif not west:shape='edge-left'
            elif not se:shape='inner-bottom-right'
            elif not sw:shape='inner-bottom-left'
            else:continue
            if shape=='edge-bottom':
                shape={53:'variant.9',54:'edge-bottom',55:'variant.10',56:'variant.8',57:'edge-bottom'}.get(x,shape)
            set_art(c,entries[lib['id']+'.'+shape],'exposed-cliff-return')
        elif 56<=x<=68 and 0<=y<=4.75 and above and below and east and west and (not ne or not nw):
            shape='inner-top-right' if not ne else 'inner-top-left'
            set_art(c,entries[lib['id']+'.'+shape],'stair-reentrant-corner')
        elif c.get('candidateGroup')==lib['id'] and xy(raw[id])==pos and neighbors(pos,oldground)==mask:
            # Authored variants keep the chipped left/right wall and the old
            # cliff-to-cliff joint. Preserve their source UV orientation.
            source=raw[id];matches=identical.get(native_pixels(source),[])
            if matches:set_art(c,matches[0],'authored-edge-variant',source)
# Place the paired 17-pixel stone on the two-cell intermediate shelf. Rehome
# both source parts in the wall room, with the same artwork and draw order.
m=layer(right,'Background1');dst=layer(room['maps'],'Background1')
pieces=[c for c in m['cells'] if c.get('candidateEntry')=='top2.stones.0' and 62<=xy(c)[0]<64 and abs(xy(c)[1]-1.75)<.001]
assert len(pieces)==2 and m['order']==dst['order']
def cell_origin(m):
    c=next(c for c in m['cells'] if not c.get('sourceCellId') and abs(bounds(c)[2]-xy(c)[0]-1)<1e-5)
    return tuple(xy(c)[i]-c['cell'][i] for i in (0,1))
a,b=cell_origin(m),cell_origin(dst)
for c in pieces:
    m['cells'].remove(c);c['vertices']=[[x-9,y+1,z] for x,y,z in c['vertices']]
    c['cell']=[round(c['cell'][0]+a[0]-9-b[0]),round(c['cell'][1]+a[1]+1-b[1]),c['cell'][2]]
    dst['cells'].append(c)
    row=records[c['sourceCellId']]
    row.update(destinationMap=dst['id'],r2ArtTranslation=[-9,1])
assert min(xy(c)[0] for c in pieces)>=53 and max(bounds(c)[2] for c in pieces)<=55
assert all(abs(xy(c)[1]-2.75)<1e-6 for c in pieces)
solids={xy(c) for m in all_after if m['name']=='Collsion' for c in m['cells']}
assert {(53,1.75),(54,1.75)}<=solids
# Existing summit stone splinters hang below three real exposed ledges.
grass=layer(room['maps'],'Grass1');ox,oy=cell_origin(grass)
props=next(g for g in catalog['manualGroups'] if g['id']=='other-hanging')
for n,(X,Y,variant) in enumerate([(54.4,-13.25,3),(59.2,-12.25,16),(61.2,-8.25,7)]):
    entry=next(e for e in props['entries'] if e['id']==f'top2.other-hanging.{variant}')
    ax,ay,w,h=entry['rectBottomLeft'];W,H=tex(entry['unitySprite']).size
    assert (int(X),Y) in ground and (int(X),Y-1) not in ground
    ident=f"{grass['id']}:r2-cliff-detail-{n}"
    c=dict(id=ident,cell=[int((X-ox)//1),int((Y-h/10-oy)//1),0],color=[1,1,1,1],
           vertices=[[X,Y,0],[X+w/10,Y,0],[X,Y-h/10,0],[X+w/10,Y-h/10,0]],
           uv=[[(ax+u*w)/W,(ay+v*h)/H] for u,v in [(0,1),(1,1),(0,0),(1,0)]],
           candidateGroup=props['id'],candidateEntry=entry['id'],candidateAtlasRect=entry['rectBottomLeft'],
           sprite=entry['targetSprite'],texture=entry['unitySprite'])
    assert Path(entry['unityTile']).is_file()
    grass['cells'].append(c)
    mapping.append(dict(id=ident,source=None,mode='manual-cliff-detail',target=[props['id'],entry['id']],rect=entry['rectBottomLeft'],asset=entry['unityTile'],worldAnchor=[X,Y],anchor='upper-left'))
# Turn the cropped lower edge of the neighboring backdrop into shallow layered
# shelves. The added sprites stay on the original non-physical background maps.
for name,family,profile in [
    ('Background1','purple-wall-background-29',{57:1,58:3,59:4,60:5,61:5,62:4,63:4,64:3,65:2,66:2,67:1,68:1,69:1}),
    ('Background3','pink-wall-background-29',{57:2,58:4,59:5,60:6,61:6,62:5,63:5,64:4,65:4,66:3,67:3,68:2,69:2,70:2,71:1,72:1})]:
    m=layer(right,name);ox,oy=cell_origin(m)
    bg=next(g for g in catalog['libraries'] if g['id']==family)
    choices={e['id'].split('.')[-1]:e for e in bg['entries'] if e['id'].startswith(family+'.') and '.variant.' not in e['id'] and '.special.' not in e['id']}
    additions={(X,-6.25-depth) for X,h in profile.items() for depth in range(1,h+1)}
    wall_layer=layer(room['maps'],name)
    existing={xy(c) for mm in (m,wall_layer) for c in mm['cells']}
    additions-=existing
    occ=existing|additions
    for X,Y in sorted(additions):
        top,east,bottom,west,ne,nw,se,sw=neighbors((X,Y),occ)
        if not bottom:shape='outer-bottom-right' if not east else 'outer-bottom-left' if not west else 'edge-bottom'
        elif not east:shape='edge-right'
        elif not west:shape='edge-left'
        elif not se:shape='inner-bottom-right'
        elif not sw:shape='inner-bottom-left'
        else:shape='interior'
        entry=choices[shape];ax,ay,w,h=entry['rectBottomLeft'];W,H=tex(entry['unitySprite']).size
        target_map=wall_layer if X<62 else m
        ox,oy=cell_origin(target_map)
        ident=f"{target_map['id']}:r2-background-{X}-{Y}"
        c=dict(id=ident,cell=[round(X-ox),round(Y-oy),0],color=[1,1,1,1],
            vertices=[[X,Y+1,0],[X+1,Y+1,0],[X,Y,0],[X+1,Y,0]],
            uv=[[(ax+u*w)/W,(ay+v*h)/H] for u,v in [(0,1),(1,1),(0,0),(1,0)]],
            candidateGroup=family,candidateEntry=entry['id'],candidateAtlasRect=entry['rectBottomLeft'],
            sprite=entry['targetSprite'],texture=entry['unitySprite'])
        path=bg['unityRoot']+'/Tiles/Manual-'+entry['id']+'.asset';assert Path(path).is_file()
        target_map['cells'].append(c);mapping.append(dict(id=ident,source=None,mode='background-cliff-return',target=[family,entry['id']],rect=entry['rectBottomLeft'],asset=path))
old=byid(oldright);new=byid(right)
r2delta=dict(room=delta['room'],removeIds=sorted(old.keys()-new.keys()),upsert=[dict(mapId=m,cell=c) for id,(m,c) in new.items() if id not in old or old[id]!=(m,c)])
r2delta['adoptionOwnership']=[r for r in delta['adoptionOwnership'] if r['id'] in new]
assert byid(unpack(oldright,r2delta))==new
for m in room['maps']+right:
    before=next(a for a in r1maps if a['id']==m['id'])
    if m['name']=='Ground':
        assert [(c['id'],c['cell'],c['vertices']) for c in m['cells']]==[(c['id'],c['cell'],c['vertices']) for c in before['cells']]
    if m['name']=='Collsion':assert m==before
assert all(byid(room['maps'])[id]==byid(r1maps)[id] for id in locked)
write('candidate-native.json',room);write('neighbor-delta.json',r2delta);write('mapping.json',mapping)
plan.update(revision=2,parent=base.name,artEdits=edits,relocatedStoneParts=[c['id'] for c in pieces],r2CollisionChanges=0,mappingModes=Counter(q['mode'] for q in mapping),r1Hashes={n:sha(base/n) for n in ('candidate-native.json','neighbor-delta.json','references.json','plan.json','mapping.json')})
write('plan.json',plan)

render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];render.__globals__['S']=20
overrides=[{m['id']:m for m in left['maps']+maps} for maps in (r1maps,room['maps']+right)]
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def view(frame,rev,sky):
    x,y,w,h=frame
    def visible(c):
        l,b,r,t=bounds(c)
        return x<r and x+w>l and y<t and y+h>b
    maps=[]
    for src in world['maps']:
        m=overrides[rev].get(src['id'],src) if rev is not None else src
        maps.append(dict(m,cells=[c for c in m['cells'] if visible(c)]))
    sprites=[]
    for v in world['sprites']:
        if v['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if sky and v['name']=='Main Camera (1)/bg1.5':v=dict(v,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in v['vertices']])
        if visible(v):sprites.append(v)
    return render(dict(maps=maps,sprites=sprites),frame)
def compare(name,title,frame,scale=1,first=0,sky=True):
    w,h=frame[2]*20*scale,frame[3]*20*scale
    s=Image.new('RGB',(w*2+48,h+85),'#161a22');d=ImageDraw.Draw(s)
    d.text((16,5),title,font=font(23),fill='#f5ecdd')
    for i,v in enumerate((first,1)):
        x=16+i*(w+16);d.text((x,41),('上版候选 r1' if first==0 else 'Mountain 原场景') if i==0 else '本地候选 r2',font=font(16),fill=('#d4c8bc','#b4ead3')[i])
        s.paste(view(frame,v,sky).resize((w,h),Image.Resampling.NEAREST),(x,68))
    s.save(out/name)
compare('right-mouth.png','右侧岩台 · 草沿、凹角与邻关踏面',[52,-1.25,18,10],2)
compare('cliff-return.png','右侧岩台下缘 · 与从墙到云的岩壁接合',[51,-14.25,18,13],2,sky=False)
compare('jump-route.png','墙与跳跃 · 玩法镜头',[20,-5.25,40,22])
compare('comparison.png','墙与跳跃 · 全貌与右邻共边',[19,-14.25,50,36],first=None,sky=False)
