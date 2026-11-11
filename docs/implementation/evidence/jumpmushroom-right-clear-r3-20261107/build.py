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
    if 27<=x<=29 and y>=2 and y<=7:return False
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
    if 27<=x<=29 and y==1:
        cell=base[(x+6,1)]
    elif x>=33 and y>=9 and (p not in base or mask(p,target)!=mask(p,solid) or x in [34,39] and y>=15):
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
    return (x>=32 and 7<=y<=15 or x>=34 and y>=16 and (x,y) in target or 26<=x<=29 and 1<=y<=8)
grass={xy(c):c for c in decor['cells']}
decor['cells']=[c for c in decor['cells'] if not stale_decor(c)]
for x in range(27,30):
    for y in (1,2):
        if (x+5,y) in grass:decor['cells'].append(stamp(grass[x+5,y],(x,y)))
# Feather the exposed top edge of the existing foliage behind the removed ledge.
foliage=next(m for m in scene['maps'] if 'WebCanonical_canonical_forest-foliage' in m['path'])
top_leaf=next(c for c in foliage['cells'] if xy(c)==(35,9))
foliage['cells']=[stamp(top_leaf,xy(c)) if xy(c) in [(37,8),(38,8)] else c for c in foliage['cells']]
platform['cells']=[c for c in platform['cells'] if xy(c)[0]<32]
scene['sprites']=[s for s in scene['sprites'] if s['path']!='WebMushroom_7ef4e181']
assert sum('mashroom' in s['sprite'].lower() for s in scene['sprites'])==1
after=render(scene,frame)
assert not ImageChops.difference(before.crop((0,0,520,480)),after.crop((0,0,520,480))).getbbox()
after.save(out/'room.png')
theme='#121b21';ink='#eff3e9';muted='#c2cfc5';gold='#ffc479'
def font(n,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
board=Image.new('RGB',(1744,996),theme);d=ImageDraw.Draw(board)
d.text((22,10),'07  蘑菇教学',font=font(31,True),fill=ink)
for px,im,title in [(22,before,'当前保存版'),(882,after,'调整参考')]:
    d.text((px,65),title,font=font(21,True),fill=muted);board.paste(im,(px,105))
# Mark the existing pieces only on the before view.
for rect in [(537,315,591,420),(638,245,787,304),(694,2,781,30)]:
    l,t,r,b=rect;d.rounded_rectangle((22+l,105+t,22+r,105+b),radius=4,outline=gold,width=2)
d.text((22,620),'右侧低口与 08 原入口',font=font(24,True),fill=ink)
m8=Image.open(latest/'MushroomForest-after.png').convert('RGB');assert m8.size==(840,960)
# Right edge of 07 at relative y=2..9, left edge of 08 at y=9..16. Floors coincide.
seam=Image.new('RGB',(600,260))
seam.paste(after.crop((540,240,840,500)),(0,0))
seam.paste(m8.crop((0,580,300,840)),(300,0))
# Clip to recorded art on both sides.
seam=seam.crop((0,0,600,240))
board.paste(seam,(22,683))
d.line((322,663,322,680),fill='#96dec4',width=3)
d.text((647,710),'07 由荆棘右岸落到草地，沿低口进入 08。',font=font(23),fill=ink)
d.text((647,763),'右上井口封回岩顶，右侧木挑台与草台一并撤掉。',font=font(19),fill=muted)
d.text((647,805),'右侧蘑菇与小石柱收平，左侧蘑菇和中央荆棘保留。',font=font(19),fill=muted)
board.save(out/'comparison.png')

