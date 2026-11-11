"""Local composition of the right-hand removals using native render geometry."""
from copy import deepcopy
from pathlib import Path
import json
import runpy
from PIL import Image, ImageDraw, ImageFont, ImageChops
out=Path(__file__).resolve().parent
e=out.parent
latest=e/'thorn-behind-body-20261106'
scene=json.loads((latest/'JumpMushroom-after.json').read_text(encoding='utf-8-sig'))
render=runpy.run_path(str(e/'mountain-original-atlas-20261106/pixel-renderer.py'))['render']
render.__globals__['S']=20
frame=[21,22,42,24]
before=render(scene,frame)
assert not ImageChops.difference(before,Image.open(latest/'JumpMushroom-after.png').convert('RGB')).getbbox()
def xy(c):return round(c['center'][0]-21.5),round(c['center'][1]-22.5)
def stamp(c,p):
    a,b=xy(c);dx,dy=p[0]-a,p[1]-b
    c=deepcopy(c)
    for row in [c['center'],c['cell'],*c['vertices']]:
        row[0]+=dx;row[1]+=dy
    return c
def layer(number):
    return next(m for m in scene['maps'] if m['active'] and m['path']==f'forest/tilemap-{number}/Tiles')
body=layer(1992773471)
coll=layer(1911171163)
decor=layer(1083743546)
platform=layer(199283987)
base={xy(c):c for c in body['cells']}
solid=set(base)
assert solid=={xy(c) for c in coll['cells']}
def geometry(x,y):
    if x>=34 and y>=9:return y>=[15,16,17,17,16,9,9,9][x-34]
    return (x,y) in solid
target={(x,y) for x in range(42) for y in range(24) if geometry(x,y)}
def mask(p,points):
    x,y=p
    # The frame's outer rock continues offscreen.
    return tuple((x+a,y+b) in points or (x+a>=42 or y+b>=24) for a,b in
                 [(0,1),(-1,0),(1,0),(0,-1),(-1,1),(1,1),(-1,-1),(1,-1)])
pool=[p for p,c in base.items() if p[1]>=12 and not any(t in c['sprite'] for t in ['froest7','froest6'])]
body_new=[]
for p in sorted(target):
    x,y=p
    if x>=33 and y>=9 and (p not in base or mask(p,target)!=mask(p,solid) or x in [34,39] and y>=15):
        pattern=mask(p,target)
        def score(q):
            other=mask(q,solid)
            return (sum(a!=b for a,b in zip(pattern[:4],other[:4])),
                    sum(a!=b for a,b in zip(pattern[4:],other[4:])),
                    (17*q[0]+13*q[1]+x*5+y*3)%19,abs(x-q[0]))
        if all(pattern):cell=base[(24,23)]
        elif x==39 and 10<=y<=14:cell=base[(39,12+(y%3))]
        elif x==39 and y==9:cell=base[(35,9)]
        elif x>=40 and y==9:cell=base[(x,9)]
        else:cell=base[min(pool,key=score)]
    else:cell=base[p]
    body_new.append(stamp(cell,p))
body['cells']=body_new
collref=coll['cells'][0];coll['cells']=[stamp(collref,p) for p in sorted(target)]
assert {xy(c) for c in coll['cells']}=={xy(c) for c in body['cells']}
assert {y for y in range(24) if (41,y) not in target}==set(range(2,9))
assert all((x,23) in target for x in range(42))
def stale_decor(c):
    x,y=xy(c)
    return (x>=32 and 7<=y<=15 or x>=34 and y>=16 and (x,y) in target)
grass={xy(c):c for c in decor['cells']}
decor['cells']=[c for c in decor['cells'] if not stale_decor(c)]
# Feather the exposed top edge of the existing foliage behind the removed ledge.
foliage=next(m for m in scene['maps'] if 'WebCanonical_canonical_forest-foliage' in m['path'])
top_leaf=next(c for c in foliage['cells'] if xy(c)==(35,9))
foliage['cells']=[stamp(top_leaf,xy(c)) if xy(c) in [(37,8),(38,8)] else c for c in foliage['cells']]
platform['cells']=[c for c in platform['cells'] if xy(c)[0]<32]
scene['sprites']=[s for s in scene['sprites'] if s['path']!='WebMushroom_7ef4e181']
assert sum('mashroom' in s['sprite'].lower() for s in scene['sprites'])==1

# Art uses a shared local working grid, with 08 row 9 immediately right of 07 row 2.
room8=json.loads((latest/'MushroomForest-after.json').read_text(encoding='utf-8-sig'))
old8=render(room8,[63,-2,42,48])
assert not ImageChops.difference(old8,Image.open(latest/'MushroomForest-after.png').convert('RGB')).getbbox()
def map_named(room,suffix):
    return next(m for m in room['maps'] if m['path'].endswith(suffix))
green8=map_named(room8,'/WebCanonical_LowerFoliage')
rock8=map_named(room8,'/WebCanonical_canonical_dark-forest-background-29_Background')
def variant(source,name):
    return next(c for c in source['cells'] if c['sprite'].endswith('.'+name+'.p5000_5000'))
def local(c,i):
    x,y=c['center'][:2]
    return (round(x-21.5),round(y-22.5)) if i==7 else (42+round(x-63.5),round(y+1.5)-7)
patches=[]
def replace_region(m,source,i,area,replacements):
    old={local(c,i):c for c in m['cells']}
    m['cells']=[c for p,c in old.items() if p not in area]
    for p,name in replacements.items():
        donor=variant(source,name)
        # stamp into the destination world, then use its native cell index.
        x,y=p
        world=(21+x,22+y) if i==7 else (63+x-42,-2+y+7)
        new=stamp(donor,(world[0]-21,world[1]-22))
        reference=next(iter(old.values())) if old else next(c for c in body['cells'])
        a,b=local(reference,i)
        new['cell']=[reference['cell'][0]+x-a,reference['cell'][1]+y-b,0]
        m['cells'].append(new)
    patches.append({'room':i,'layer':m['path'],'cells':[[x,y,replacements.get((x,y))] for x,y in sorted(area)]})

# One foliage silhouette runs through both rooms. Top and inward corners follow the same contour.
foliage_heights=dict(zip(range(36,48),[9,8,7,6,5,5,5,6,7,7,8,9]))
for i,m,cols in [(7,foliage,range(36,42)),(8,green8,range(42,48))]:
    area={(x,y) for x in cols for y in range(2,10)}
    repl={}
    for x,y in area:
        h=foliage_heights[x]; left=foliage_heights.get(x-1,h);right=foliage_heights.get(x+1,h)
        if y>h:continue
        if y==h:
            name='outer-top-left' if left<h else 'outer-top-right' if right<h else ('variant.23' if x%3 else 'edge-top')
        elif y==left and left<h:name='inner-top-left'
        elif y==right and right<h:name='inner-top-right'
        else:name='interior'
        repl[x,y]=name
    replace_region(m,green8,i,area,repl)

# Connect the secondary cave wall behind the leaves to 08's existing dark rock.
rock7=deepcopy(rock8)
rock7.update(path='forest/tilemap-1992773471/ProposedSeamDarkRock',cells=[])
scene['maps'].append(rock7)
lows={35:14,36:12,37:11,38:9,39:8,40:7,41:6}
area={(x,y) for x in lows for y in range(lows[x],18)}
repl={}
for x,y in area:
    l=lows[x]
    if y==l:name='outer-bottom-left' if lows.get(x-1,18)>l else 'edge-bottom'
    elif y<lows.get(x-1,18):name='edge-left'
    elif y==lows.get(x-1,18):name='inner-bottom-left'
    else:name='interior'
    repl[x,y]=name
replace_region(rock7,rock8,7,area,repl)
area={(42,y) for y in range(6,12)}
replace_region(rock8,rock8,8,area,{p:'interior' for p in area})
# Hand-pick grass already drawn in this room to break the repeated strip at the doorway.
grass_cols={39:31,41:35}
dc={xy(c):c for c in decor['cells']}
for (x,y),c in dc.items():
    if x in grass_cols and y in (1,2) and (grass_cols[x],y) in dc:
        decor['cells'][decor['cells'].index(c)]=stamp(dc[grass_cols[x],y],(x,y))
after=render(scene,frame)
after8=render(room8,[63,-2,42,48])
old7=Image.open(e/'jumpmushroom-right-clear-r3-20261107/room.png').convert('RGB')
assert all((p in target)==(p in solid) for p in [(x,y) for x in range(26,31) for y in range(8)])
assert not ImageChops.difference(before.crop((530,340,600,440)),after.crop((530,340,600,440))).getbbox()
assert ImageChops.difference(after8,old8).getbbox() and ImageChops.difference(after,old7).getbbox()
after.save(out/'room.png')
def join(a,b):
    result=Image.new('RGB',(640,380))
    result.paste(a.crop((460,100,840,480)),(0,0))
    result.paste(b.crop((0,440,260,820)),(380,0))
    return result
previous=join(old7,old8)
current=join(after,after8)
current.save(out/'seam.png')
def font(n,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
image=Image.new('RGB',(1352,1012),'#121c21');d=ImageDraw.Draw(image)
d.text((24,12),'07 蘑菇教学   /   右岸落脚与森林入口',font=font(31,True),fill='#edf1e9')
image.paste(after,(24,70));d.text((905,165),'荆棘右岸',font=font(23,True),fill='#b9d6a6')
d.multiline_text((905,222),'小石台恢复原高与两格宽的草面。\n右侧蘑菇、高处木台及上井仍已撤除。',font=font(18),fill='#e4eadc',spacing=12)
d.multiline_text((905,352),'低口与 08 的原落脚台齐平。\n两侧共用一条枝叶轮廓，\n岩顶下的暗部在门内逐渐显出。',font=font(18),fill='#b8c8c7',spacing=10)
for x,im,name in [(24,previous,'上一版'),(688,current,'本版')]:
    d.text((x,574),name+'   /   07 与 08 实拼',font=font(20,True),fill='#e5ecdf')
    d.line((x+380,604,x+380,613),fill='#a3ceba',width=2)
    image.paste(im,(x,616))
image.save(out/'comparison.png')
(out/'seam-mapping.json').write_text(json.dumps({'coordinates':'07 local; 08 first column x=42, row 9 aligned with y=2','restoredPillarCells':sorted([p for p in solid if 27<=p[0]<=29 and 2<=p[1]<=7]),'background':patches,'floorGrassSourceColumns':grass_cols,'unityWritten':False},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
