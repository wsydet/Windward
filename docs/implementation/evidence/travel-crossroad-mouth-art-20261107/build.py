"""Build visual-only local candidates against the reviewed forest placement."""
from copy import deepcopy
from pathlib import Path
import hashlib
import json
import runpy
from PIL import Image, ImageChops, ImageDraw, ImageFont

out=Path(__file__).resolve().parent
root=Path.cwd()
previous=out.parent/'travel-crossroad-forest-pair-20261107'
def read(p): return json.loads(p.read_bytes())
def save(p,obj):
    (out/p).write_text(json.dumps(obj,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
rooms={}
plans={}
for key in ('travel','crossroad'):
    plans[key]=read(previous/(key+'-plan.json'))
    rooms[key]=read(previous/plans[key]['nativeSource'])
before=deepcopy(rooms)
catalog=read(root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json')
groups={g['id']:g for g in catalog['libraries']+catalog['manualGroups']}
entries={e['id']:e for g in groups.values() for e in g['entries']}
shapes={s['mask']:s for s in groups['forest1-29']['shapes']}

def layer(room,name): return next(m for m in room['maps'] if m['name']==name)
def box(c):
    v=c['vertices']
    return tuple(fn(p[k] for p in v) for fn,k in [(min,0),(min,1),(max,0),(max,1)])
def grid(c):
    x,y,X,Y=box(c)
    return (int(x),int(y-.5)) if x==int(x) and y-.5==int(y-.5) and X==x+1 and Y==y+1 else None
def make_cell(pos,identity):
    x,y=pos;y+=.5
    return dict(id=identity,cell=[x,y,0],color=[1,1,1,1],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]])
atlases={}
def texture(e):
    p=e['unitySprite']
    if p not in atlases: atlases[p]=Image.open(root/p).convert('RGBA')
    return atlases[p]
def pixels(e):
    tex=texture(e);x,y,w,h=e['rectBottomLeft']
    return tex.crop((x,tex.height-y-h,x+w,tex.height-y))
def paint(c,entry):
    e=entries[entry];x,y,w,h=e['rectBottomLeft'];W,H=texture(e).size
    c.update(texture=e['unitySprite'],uv=[[x/W,(y+h)/H],[(x+w)/W,(y+h)/H],[x/W,y/H],[(x+w)/W,y/H]],
             sprite=e['targetSprite'],candidateEntry=entry,candidateAtlasRect=e['rectBottomLeft'],candidateGroup=e['group'])
    return c

# Small opaque variants use the same black body pixels and already-authored dark
# weathering stamps. Baking keeps each visual cell on its own fading renderer.
sheet=Image.new('RGBA',(40,10));recipes=[]
for i,stamp in enumerate(['froest7_1','froest7_2','froest7_3','froest7_4']):
    tile=pixels(entries['forest2_0'])
    tile.alpha_composite(pixels(entries[stamp]));sheet.paste(tile,(10*i,0))
    entry='mouth-weather-'+str(i)
    entries[entry]=dict(unitySprite=(out/'weather.png').relative_to(root).as_posix(),
                        rectBottomLeft=[10*i,0,10,10],targetSprite=entry,group='local-forest-weather')
    recipes.append(dict(id=entry,base='forest2_0',stamp=stamp,rect=entries[entry]['rectBottomLeft']))
sheet.save(out/'weather.png');save('weather-slices.json',recipes)
flecks={(205,158):0,(207,156):3,(208,156):1,(210,155):2,(205,154):1,
        (207,160):2,(209,151):0,(216,160):2,(216,155):3,(214,151):1,(211,141):0,(214,141):2}

base={};secrets={}
for key,room in rooms.items():
    for c in layer(room,'Ground')['cells']:
        if grid(c): base[grid(c)]=c
    secrets[key]={grid(c):c for c in layer(room,'Secret')['cells']}
    assert None not in secrets[key]
solid=set(base)
diags=[(1,1,16,1,2),(-1,1,32,4,2),(-1,-1,64,4,8),(1,-1,128,1,8)]
def mask(pos,occupied):
    x,y=pos
    a=sum(bit for dx,dy,bit in [(1,0,1),(0,1,2),(-1,0,4),(0,-1,8)] if (x+dx,y+dy) in occupied)
    return a+sum(bit for dx,dy,bit,h,v in diags if a&h and a&v and (x+dx,y+dy) in occupied)
def choice(pos,occupied,existing):
    m=mask(pos,occupied);x,y=pos
    if m==255:
        return 'mouth-weather-'+str(flecks[pos]) if pos in flecks else 'forest2_0'
    if m==55:
        return 'froest5_'+str((x+2*y)%6)
    shape=shapes.get(m)
    if not shape: return existing
    variants=shape['variants']
    return existing if existing in variants else variants[((x*31+y*7)^(x//3))%len(variants)]
def near(pos,region):
    return any((pos[0]+i,pos[1]+j) in region for i in (-1,0,1) for j in (-1,0,1))

for pos,c in base.items():
    x,y=pos
    # Stop before the top row belonging to the chapter continuation and the
    # split-height underlay below the lower landing.
    if (203<=x<=218 and 150<=y<=160) or (208<=x<=217 and 142<=y<=145):
        original=c.get('candidateEntry')
        entry=choice(pos,solid,original)
        if entry and entry!=original: paint(c,entry)

for key,room in rooms.items():
    cover=secrets[key];closed=solid|set(cover)
    sec=layer(room,'Secret')
    for pos,c in cover.items():
        entry=choice(pos,closed,c['candidateEntry'])
        paint(c,entry)
    # Change the adjacent rock skin with the original wall. Otherwise the open
    # room's top and bottom would outline the secret compartment while closed.
    for pos,c in base.items():
        if pos in cover or not near(pos,cover):continue
        opened=c.get('candidateEntry')
        target=choice(pos,closed,opened)
        if target and target!=opened:
            q=make_cell(pos,f"{sec['id']}:rim:{pos[0]},{pos[1]}")
            sec['cells'].append(paint(q,target))

# Sparse grass caps on actual top faces; taper at a step or upturned wall.
# Remove the bright flat strips from the vertical and buried parts of both rooms.
floor_caps={142:{209:6,210:2,211:8,212:5,213:9,214:7,215:4},
            152:{205:9,206:7,207:5,208:8,209:2,210:4,211:1,212:8,213:3,214:5},
            153:{215:9,216:5}}
blades={(210,143):40,(212,143):42,(215,143):38,
        (206,153):40,(209,153):42,(211,153):38,(214,153):40}
hang={(208,158):49,(205,158):44,(212,159):49,(214,159):48,
      (210,149):48,(213,149):44,(216,148):49}
for key,room in rooms.items():
    grass=layer(room,'Grass1' if key=='travel' else 'Grass')
    trim=layer(room,'Interface moss trim' if key=='travel' else 'Mouth natural trim')
    def owns(x):return (x<213)==(key=='travel')
    for m in (grass,trim):
        def keep(c):
            pos=grid(c)
            if not pos:return True
            x,y=pos;e=c.get('candidateEntry','')
            selected=((205<=x<=217 and 149<=y<=160) or (209<=x<=215 and 142<=y<=144))
            return not (selected and (e.startswith('forest-grass-overlay-29') or
                e in {f'forest2_{n}' for n in range(37,50)}))
        m['cells']=[c for c in m['cells'] if keep(c)]
    def place(pos,entry):
        trim['cells'].append(paint(make_cell(pos,f"{trim['id']}:art:{pos[0]},{pos[1]}"),entry))
    for y,row in floor_caps.items():
        for x,n in row.items():
            if owns(x) and (x,y) in solid and (x,y+1) not in solid:
                place((x,y),'forest-grass-overlay-29.original.'+str(n))
    for (x,y),n in blades.items():
        if owns(x) and (x,y-1) in solid and (x,y) not in solid:place((x,y),'forest2_'+str(n))
    for (x,y),n in hang.items():
        if owns(x) and (x,y+1) in solid and (x,y) not in solid:place((x,y),'forest2_'+str(n))

for k,room in rooms.items():
    allowed={'Ground','Secret','Grass','Grass1','Interface moss trim','Mouth natural trim'}
    prior=before[k]
    assert room['sprites']==prior['sprites']
    for a,b in zip(prior['maps'],room['maps'],strict=True):
        if a['name'] not in allowed:assert a==b
    assert [box(c) for c in layer(prior,'Ground')['cells']]==[box(c) for c in layer(room,'Ground')['cells']]
    save(k+'-native.json',room)
    save(k+'-plan.json',dict(plans[k],version='forest-world-pair-art-r2',nativeSource=k+'-native.json',
         artScope='two shared side mouths and their fading visual skins',localSliceRecipe='weather-slices.json'))

render=runpy.run_path(str(out.parent/'mountain-original-atlas-20261106/pixel-renderer.py'))['render']
source_atlas=out.parent/'mountain-original-atlas-20261106'
full=read(source_atlas/'forest-source-geometry.json')
room_prefixes=tuple(p['legacyRoomId']+'/' for p in plans.values())
room_sprites={s['id'] for r in rooms.values() for s in r['sprites']}
def in_view(c):
    x,y,X,Y=box(c)
    return x<214 and X>188 and y<156 and Y>129
def source_to_candidate(c):
    q=dict(c,vertices=[[v[0]+10,v[1]+9.75,v[2]] for v in c['vertices']])
    return q
surrounding_maps=[dict(m,cells=[source_to_candidate(c) for c in m['cells'] if in_view(c)])
                  for m in full['maps'] if not m['id'].startswith(room_prefixes)]
surrounding_sprites=[source_to_candidate(s) for s in full['sprites']
        if s['id'] not in room_sprites and 'ReBirthArea' not in s['name'] and in_view(s)]
def picture(data,frame,open_wall=None,no_sticker=False):
    world={'maps':list(surrounding_maps),'sprites':list(surrounding_sprites)}
    for key,room in data.items():
        for m in room['maps']:
            if m['id'].startswith('forest/tilemap-'):continue
            elif m['name']!='Secret' or key!=open_wall:world['maps'].append(m)
        for s in room['sprites']:
            if 'ReBirthArea' in s['name']:continue
            if no_sticker and s['id'].startswith('forest/1897040223/'):continue
            world['sprites'].append(s)
    render.__globals__['S']=10
    return render(world,frame)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def compare(filename,title,rows,labels):
    w,h=rows[0][0].size;z=3
    canvas=Image.new('RGB',(w*z*2+54,(h*z+49)*len(rows)+74),'#121b22')
    d=ImageDraw.Draw(canvas);d.text((16,9),title,font=font(24),fill='#e9efed')
    for i,pair in enumerate(rows):
        for j,img in enumerate(pair):
            x=16+j*(w*z+22);y=54+i*(h*z+49)
            d.text((x,y),labels[i][j],font=font(17),fill=['#c0cbd0','#a6dfbb'][j])
            canvas.paste(img.resize((w*z,h*z),Image.Resampling.NEAREST),(x,y+31))
    canvas.save(out/filename)
frames=[[201,150.5,20,13],[201,140.5,20,13]]
compare('mouths.png','森林双侧口 · 上口与下口',[[picture(d,f) for d in (before,rooms)] for f in frames],
        [('上口 · 上版','上口 · 修整后'),('下口 · 上版','下口 · 修整后')])
fr=[200,150.5,23,13]
views=lambda d:[picture(d,fr),picture(d,fr,'travel')]
compare('hidden-wall.png','上口隐藏区 · 相同取景',list(zip(views(before),views(rooms))),
        [('上版 · 遮住贴纸','修整后 · 遮住贴纸'),('上版 · 消隐后','修整后 · 消隐后')])
closed=picture(rooms,fr)
assert not ImageChops.difference(closed,picture(rooms,fr,no_sticker=True)).getbbox()
revealed=ImageChops.difference(picture(rooms,fr,'travel'),picture(rooms,fr,'travel',True))
assert revealed.getbbox()
# The parent overview already carries all 18 room names and the pit marker.
# Replace the entire edited region from native tiles, then restore the two rulers.
overview=Image.open(previous/'forest-placement.png').convert('RGB')
sx,sy,sw,sh=next(s['frame'] for s in read(source_atlas/'manifest.json')['scenes'] if s['level']=='forest')
def sheet_point(x,y):return 16+round((x-sx)*10),80+round((sy+sh-y)*10)
frame=[201,140.5,20,23]
overview.paste(picture(rooms,frame),sheet_point(frame[0]-10,frame[1]+frame[3]-9.75))
pen=ImageDraw.Draw(overview)
for endpoint in read(previous/'checks.json')['verified']:
    lo,hi=endpoint['oldWorldRange'];x,t=sheet_point(203,hi);_,b=sheet_point(203,lo)
    pen.line((x,t,x,b),fill='#72e6db',width=2)
    for y in (t,b):pen.line((x-5,y,x+5,y),fill='#72e6db',width=3)
overview.save(out/'forest-placement.png')
def digest(data):return hashlib.sha256(json.dumps(data,sort_keys=True).encode()).hexdigest()
save('checks.json',dict(collisionHash={k:digest(layer(r,'Collsion')) for k,r in rooms.items()},
    hiddenMaps={k:dict(old=len(layer(before[k],'Secret')['cells']),new=len(layer(r,'Secret')['cells'])) for k,r in rooms.items()},
    parentPlacement='../'+previous.name+'/checks.json',triggerChanges=0,spriteChanges=0,
    stickerVisiblePixelsAfterFade=sum(1 for p in revealed.get_flattened_data() if any(p)),
    stickerVisiblePixelsWhenClosed=0,playTested=False))
