"""Local visual-only revision of the left seam. Run from the Windward checkout."""
from pathlib import Path
from copy import deepcopy
import hashlib,json
from PIL import Image,ImageDraw,ImageFont,ImageChops
out=Path(__file__).resolve().parent
e=out.parent
parent=e/'forest-08-09-paired-20261107'
script=parent/'build.py'
text=script.read_text('utf-8-sig')
ctx={'__file__':str(script)}
exec(compile(text[:text.index('img8=render(eight,')],str(script),'exec'),ctx)
eight,nine,render=ctx['eight'],ctx['nine'],ctx['render']
ox={8:63,9:54.5};oy={8:-2,9:50.375}
def key(c,i):return round(c['center'][0]-ox[i]-.5),round(c['center'][1]-oy[i]-.5)
def keyed(m,i):return {key(c,i):c for c in m['cells']}
def put(p,v):p.write_text(json.dumps(v,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
patch=[]
def change(m,i,edits):
    old=keyed(m,i);new=old.copy();ref=m['cells'][0];rx,ry=key(ref,i)
    for (x,y),c in edits.items():
        if c is None:new.pop((x,y),None);continue
        c=deepcopy(c)
        dx=ox[i]+x+.5-c['center'][0];dy=oy[i]+y+.5-c['center'][1]
        for v in [c['center'],*c['vertices']]:v[0]+=dx;v[1]+=dy
        c['cell']=[ref['cell'][0]+x-rx,ref['cell'][1]+y-ry,ref['cell'][2]]
        new[x,y]=c
    m['cells']=list(new.values())
    patch.append(dict(room=i,path=m['path'],remove=[p for p in old if p not in new],upsert=[v for p,v in new.items() if v!=old.get(p)]))
def bg(maps,suffix):return next(m for m in maps if m['path'].endswith(suffix))
moss8=bg(eight['maps'],'/WebCanonical_LowerFoliage')
moss9=bg(nine['maps'],'MantisArt_canonical_forest-foliage-29_Background_decoration_-300')
rock9=bg(nine['maps'],'MantisArt_canonical_dark-forest-background-29_Background_decoration_-301')
secret=next(m for m in eight['maps'] if 'secret-wall-4005236258291771489/OriginalSecretVisual' in m['path'])
body8=next(m for m in eight['maps'] if m['path'].endswith('6488386598775256825/Tiles'))
def render8():return render(eight,[63,-2,42,48])
def render9():return render(nine,[54.5,50.375,42,24])
def exposed():
    enabled=secret['enabled']
    try:
        secret['enabled']=False;return render8()
    finally:secret['enabled']=enabled
prior8,prior9=render8(),render9()
for im,name in [(prior8,'MushroomForest'),(prior9,'StandOnMantis')]:
    assert not ImageChops.difference(im,Image.open(parent/(name+'.png')).convert('RGB')).getbbox()

# Let a single foliage tip cross the old horizontal frame line and break up below it.
variant=ctx['shared']['variant']
greens={k:variant(moss8,k) for k in ['interior','inner-bottom-right','outer-bottom-right','edge-right','edge-bottom']}
# The first backing used a 0.75 pivot, leaving a quarter-cell strip at the
# viewport edge. Reuse the same rock forms from 09's centered, native tiles.
back8=ctx['shadow8']
centered={p:variant(rock9,c['sprite'].split('.p5000')[0].split('.')[-1]) for p,c in keyed(back8,8).items()}
change(back8,8,centered)
change(rock9,9,{(x,0):variant(rock9,'interior') for x in range(3,7)})
change(moss9,9,{(3,0):greens['interior'],(4,0):greens['interior'],(5,0):greens['inner-bottom-right'],(6,0):greens['outer-bottom-right']})
change(moss8,8,{(3,47):greens['interior'],(4,47):greens['inner-bottom-right'],(5,47):greens['outer-bottom-right'],
                 (3,46):greens['inner-bottom-right'],(4,46):greens['outer-bottom-right'],(3,45):greens['outer-bottom-right']})

# Dress the secret facade as a continuous recess. The lip and its rounded inside
# corners belong to the original fading visual, so none survives the reveal.
tops={3:46,4:45,5:44,6:44}
def filled(x,y):return x not in tops or y<=tops[x]
spec=ctx['read'](e.parents[2]/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/forest1-29.json')
shapes={row['mask']:row['main'] for row in spec['shapes']}
palette={c['sprite'].removeprefix('forest1-29.').removesuffix('.p5000_5000'):c for c in body8['cells'] if c['sprite'].startswith('forest1-29.')}
fill=next(c for c in body8['cells'] if c['sprite']=='shared.forest2_0.p5000_5000')
def contour(x,y):
    east,north,west,south=[filled(x+dx,y+dy) for dx,dy in [(1,0),(0,1),(-1,0),(0,-1)]]
    bits=[east,north,west,south,north and east and filled(x+1,y+1),north and west and filled(x-1,y+1),
          south and west and filled(x-1,y-1),south and east and filled(x+1,y-1)]
    return sum(1<<k for k,b in enumerate(bits) if b)
edits={}
for x in range(2,8):
    for y in range(43,48):
        if not filled(x,y):
            edits[x,y]=None
        else:
            mask=contour(x,y)
            if mask==255:edits[x,y]=fill
            else:edits[x,y]=palette[shapes[mask]]
change(secret,8,edits)
closed=render8();upper=render9();opened=exposed()
closed.save(out/'MushroomForest.png');upper.save(out/'StandOnMantis.png')
for im,prior,region in [(upper,prior9,(60,460,140,480)),(closed,prior8,(40,0,160,100))]:
    diff=ImageChops.difference(im,prior); bb=diff.getbbox(); l,t,r,b=region
    assert bb and bb[0]>=l and bb[1]>=t and bb[2]<=r and bb[3]<=b,bb
# At full resolution the four-column recess spans the camera join without the
# uncovered five-pixel stripe seen in the original backing. Sample away from the textured rim.
assert all(closed.getpixel((x,y))!=(25,31,37) for x in range(115,135) for y in range(5))
assert ImageChops.difference(closed,opened).crop((60,100,140,400)).getbbox()
def joined(top,bottom):
    im=Image.new('RGB',(380,350))
    im.paste(top.crop((0,280,380,480)),(0,0))
    im.paste(bottom.crop((0,0,380,150)),(0,200))
    return im
dark='#131c22';ink='#edf1e9';muted='#bed0c6'
def font(n,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
sheet=Image.new('RGB',(1216,478),dark);d=ImageDraw.Draw(sheet)
d.text((18,10),'08 与 09   /   左井接缝',font=font(27,True),fill=ink)
for i,(title,pic) in enumerate([('调整前 · 隐藏墙遮住',joined(prior9,prior8)),('调整后 · 隐藏墙遮住',joined(upper,closed)),('调整后 · 消隐',joined(upper,opened))]):
    x=18+i*400;d.text((x,65),title,font=font(19,True),fill=muted);sheet.paste(pic,(x,103))
    d.line((x-7,303,x-2,303),fill='#99d6b9',width=2)
sheet.save(out/'comparison.png')
put(out/'visual-delta.json',dict(parentCandidateSha256=sha(parent/'candidate.json'),status='local-awaiting-review',layers=patch,
                                 secretVisualPath=secret['path'],privateArtOnly=True))
# Rebuild both chapter views with exactly the same placements as the prior proposal.
geometry=ctx['load_prefix'](e/'forest-06-09-seam-r2-20261107/build.py','# The underlying pictures')
frames=geometry['frames'];atlas=ctx['atlas'];r4=ctx['r4'];load_prefix=ctx['load_prefix']
tail=text[text.index("catalog=load_prefix(atlas/"):];ns=dict(ctx, out=out,frames=frames,dark=dark,ink=ink,muted=muted)
exec(compile(tail,str(script),'exec'),ns)

# On the atlas the number used to cover the sill. Put it in the adjacent gutter.
from math import floor,ceil
for file,rows in [('route.png',ns['allrooms'][4:10]),('forest.png',ns['allrooms'][4:22])]:
    plan=Image.open(out/file).convert('RGB')
    ext=[ns['catalog']['area'](r) for r in rows]
    x0=floor(min(x for x,y,w,h in ext));x1=ceil(max(x+w for x,y,w,h in ext))
    top=ceil(max(y+h for x,y,w,h in ext))
    x,y,w,h=frames[8]
    px=(plan.width-(x1-x0)*10)//2+round((x-x0)*10);py=91+round((top-y-h)*10)
    clean=closed.resize((420,480),Image.Resampling.NEAREST)
    tag=plan.crop((px+7,py+6,px+40,py+29))
    plan.paste(clean.crop((7,6,40,29)),(px+7,py+6))
    drawer=ImageDraw.Draw(plan)
    drawer.rounded_rectangle((px-41,py+6,px-9,py+28),4,fill='#203037',outline='#8b9b91')
    drawer.text((px-25,py+16),'08',font=font(14,True),fill=ink,anchor='mm')
    plan.save(out/file)
