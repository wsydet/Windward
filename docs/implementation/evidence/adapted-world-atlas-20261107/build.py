"""Render the adopted art and frozen candidates in their chapter coordinates."""
from collections import defaultdict
from copy import deepcopy
from pathlib import Path
from math import floor, ceil
import hashlib
import json
import runpy
from PIL import Image, ImageDraw, ImageFont

OUT = Path(__file__).resolve().parent
E = OUT.parent
ROOT = E.parents[2]
S = 10
def read(p):
    return json.loads(p.read_text(encoding='utf-8-sig'))
def hash_file(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()
def folder(prefix):
    matches = list(E.glob(prefix + '-20*'))
    assert len(matches) == 1, matches
    return matches[0]
def put(file, data):
    file.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
atlas = folder('mountain-original-atlas')
render = runpy.run_path(str(atlas/'pixel-renderer.py'))['render']
render.__globals__['S'] = S
baseline = read(ROOT/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json')
frames = {r['name']:r['frame'] for r in baseline['rooms'].values()}
rooms = []
def add(ch, name, title, frame, path, delta=None):
    rooms.append(dict(chapter=ch, name=name, title=title, frame=frame, path=path, delta=delta))
for n,t in zip('ABCD', ['移动与跳跃','墙跳教学','挥旗教学','准备攀登']):
    k='Prologue'+n
    add(0,k,t,frames[k],folder('adopt-terrain')/(k+'-saved.png'))
for k,t in [('FirstStep','森林入口'),('BrokenRoad','破碎道路'),('JumpMushroom','蘑菇教学'),('MushroomForest','蘑菇森林'),('StandOnMantis','螳螂承载'),('BounceOtherWay','反向弹射'),('StickerBehind','背后的贴纸'),('FlyingMantis','飞行螳螂'),('LonelySticker','孤独的贴纸')]:
    p=folder('thorn-behind-body')/(k+'-after.png')
    if k=='BrokenRoad': p=folder('adopt-terrain')/(k+'-saved.png')
    if k=='FlyingMantis': p=folder('dandelionbounce-left-seam-preview')/'FlyingMantis-room.png'
    if k=='LonelySticker': p=folder('lonelysticker-adopt-final')/'saved-room.png'
    add(1,k,t,frames[k],p)
for k,t,f,dir,file in [
    ('DandelionBounce','蒲公英接力',[181,79.5,42,24],'rest-preview','DandelionBounce-paired-native.json'),
    ('Rest','休息处',[213,103.5,42,24],'rest-top-exit-r2','Rest-candidate-target-world.json'),
    ('Crossroad','岔路长段',[213,127.5,42,72],'travel-crossroad-mouth-art','crossroad-native.json'),
    ('BetweenWallDandelion','墙间蒲公英',[255,103.5,42,48],'between-wall-dandelion-bottom-r3','candidate-native.json'),
    ('PlatformlessJump','无平台跳跃',[255,151.5,42,24],'platformless-jump-two-left-ports-r3','candidate-native.json'),
    ('WindAboveMantis','螳螂上方的风',[255,176.5,42,24],'wind-above-mantis-mouth-polish-r2','candidate-native.json'),
    ('EndOfForest','森林尽头',[297,178.5,42,24],'end-of-forest-open-bottom-r3','candidate-native.json'),
    ('TravelWithMantis','螳螂同行',[171,127.5,42,48],'travel-crossroad-mouth-art','travel-native.json'),
    ('FallingMantis','下落的螳螂',[171,161.5,42,48],'falling-mantis-old-forest','candidate-native.json')]:
    add(1,k,t,f,folder(dir)/file,folder('falling-mantis-old-forest')/'crossroad-left2-delta.json' if k=='Crossroad' else None)
for k,t,d,f in [
    ('MoveWithCloud','随云移动','move-with-cloud-old-summit',[-22,-14.25,42,24]),
    ('WallAndJump','墙与跳跃','wall-and-jump-edge-r2',[20,-24.25,42,48]),
    ('FromWallToCloud','从墙到云','from-wall-to-cloud-old-summit',[62,-24.25,42,48]),
    ('TwoCloud','两朵云','two-cloud-old-summit',[104,-10.25,42,48]),
    ('FollowCloud','跟随云朵','follow-cloud-old-summit',[146,13.75,42,48]),
    ('JumpToOtherSide','跳向另一侧','jump-to-other-side-old-summit',[188,30.75,42,24]),
    ('FollowCloudToOtherSide','乘云到另一侧','follow-cloud-to-other-side-old-summit',[230,13.75,42,48]),
    ('NearTop','接近山顶','near-top-east-wall-r3',[272,27.75,42,48]),
    ('VeryClose','近在咫尺','very-close-east-ledge-r2',[304,75.75,42,24]),
    ('Top','山顶','top-east-edge-r2',[346,82.75,42,24])]:
    add(2,k,t,f,folder(d)/'candidate-native.json',folder('from-wall-to-cloud-flat-r2')/'candidate-deltas.json' if k in ('WallAndJump','FromWallToCloud') else None)

def apply_changes(data,room):
    d=room['delta']
    if d and room['name']=='Crossroad':
        delta=read(d)
        assert hash_file(room['path'])==delta['baseHash']
        for m in data['maps']:
            if m['name'] in delta['layers']:
                changes=delta['layers'][m['name']]
                removed=set(changes['remove'])
                m['cells']=[c for c in m['cells'] if c['id'] not in removed]+changes['add']
    elif d:
        delta=read(d)[room['name']]
        updates=defaultdict(dict)
        for q in delta['upsert']:
            updates[q['mapId']][q['cell']['id']]=q['cell']
        removed=set(delta['removeIds'])
        for m in data['maps']:
            u=updates[m['id']]
            m['cells']=[u.pop(c['id'],c) for c in m['cells'] if c['id'] not in removed]+list(u.values())
    if room['name']=='FallingMantis':
        for obj in [c for m in data['maps'] for c in m['cells']]+data['sprites']:
            if 'vertices' in obj:
                for v in obj['vertices']:
                    v[0]+=10
                    v[1]+=9.75
    return data

def area(room):
    x,y,w,h=room['frame']
    # These two authoring envelopes overlap. Their frozen gameplay extents are distinct.
    if room['name']=='FallingMantis': h=25
    if room['name']=='TravelWithMantis': h=34
    return x,y,w,h

gold='#d9a975'
green='#a9c9ab'
paper='#121b21'
ink='#edf0e8'
muted='#a4b5b7'
def font(n,bold=False):
    return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if bold else 'msyh.ttc'),n)
def rasterize(rows,ch):
    extents=[area(r) for r in rows]
    x0=floor(min(x for x,y,w,h in extents)); y0=floor(min(y for x,y,w,h in extents))
    x1=ceil(max(x+w for x,y,w,h in extents)); y1=ceil(max(y+h for x,y,w,h in extents))
    def point(x,y): return round((x-x0)*S),round((y1-y)*S)
    canvas=Image.new('RGB',((x1-x0)*S,(y1-y0)*S),paper)
    maps=[];sprites=[]; sky=None
    if ch==2:
        sky=next(s for s in read(atlas/'summit-source-geometry.json')['sprites'] if s['name']=='Main Camera (1)/bg1.5')
    native=[]
    for room in rows:
        p=room['path']; x,y,w,h=area(room)
        xy=point(x,y+h)
        if p.suffix=='.png':
            im=Image.open(p).convert('RGB')
            assert im.width*h==im.height*w,(p,im.size)
            canvas.paste(im.resize((w*S,h*S),Image.Resampling.NEAREST),xy)
        else:
            obj=apply_changes(read(p),room)
            # Do not draw duplicate context cells owned by adjacent room candidates.
            for m in obj['maps']:
                maps.append(m)
            sprites.extend(s for s in obj['sprites'] if 'ReBirthArea' not in s['name'])
            native.append(room)
            if ch==2:
                tile=deepcopy(obj.get('cameraBackgroundOverride',{}).get('sprite',sky))
                # Put the camera sky behind all static art. In tall rooms it follows the upper screen.
                tile['layerValue']=-100000
                for v in tile['vertices']:
                    v[0]+=x+w/2
                    v[1]+=y+h-12
                sprites.append(tile)
    # Shared forest scenery can appear in more than one extract. Deduplicate per layer and cell.
    merged={}
    for m in maps:
        obj,cells=merged.setdefault(m['id'],(m,{}))
        for c in m['cells']:cells[c['id']]=c
    combined={'maps':[dict(m,cells=list(c.values())) for m,c in merged.values()],
              'sprites':list({(s['id'],tuple(s['vertices'][0]) if 'vertices' in s else ()):s for s in sprites}.values())}
    if native:
        world=render(combined,[x0,y0,x1-x0,y1-y0])
        for r in native:
            x,y,w,h=area(r); px,py=point(x,y+h)
            canvas.paste(world.crop((px,py,px+w*S,py+h*S)),(px,py))
    for r in rows:
        x,y,w,h=area(r);px,py=point(x,y+h)
        # Small index at the frame corner; coordinates and doorway pixels are left intact in the data.
        dx=px+7;dy=py+6;draw=ImageDraw.Draw(canvas)
        draw.rounded_rectangle((dx,dy,dx+32,dy+22),radius=4,fill='#203037',outline='#8b9b91')
        draw.text((dx+16,dy+10),f"{rooms.index(r)+1:02}",font=font(14,True),fill=ink,anchor='mm')
    return canvas

assert [sum(r['chapter']==c for r in rooms) for c in range(3)]==[4,18,10]
assert len({r['name'] for r in rooms})==32
W=4270
parts=[]
for i in range(3):
    rows=[r for r in rooms if r['chapter']==i]
    pic=rasterize(rows,i)
    parts.append((rows,pic))
height=172+sum(110+pic.height+65*((len(rows)+7)//8)+58 for rows,pic in parts)
poster=Image.new('RGB',(W,height),paper)
d=ImageDraw.Draw(poster)
d.text((70,28),'Windward  /  关卡全景',font=font(55,True),fill=ink)
d.text((72,111),'32 关     ·     章内同一坐标与比例     ·     每格 10 像素',font=font(25),fill=muted)
d.text((W-75,77),'本地审阅   /   2026.11.07',font=font(27),anchor='rm',fill=muted)
yy=172
for i,(rows,pic) in enumerate(parts):
    accent=[green,green,gold][i]
    d.line((72,yy,W-72,yy),fill='#3b4b4d',width=2)
    d.text((72,yy+22),['序章','森林','山顶'][i],font=font(38,True),fill=accent)
    d.text((205,yy+35),f"{len(rows)} 关",font=font(23),fill=muted)
    d.text((W-72,yy+39),['准备攀登 → 森林入口','森林尽头 → 随云移动','山顶 → 结局'][i],font=font(23),fill=muted,anchor='rm')
    yy+=100
    poster.paste(pic,(int((W-pic.width)/2),yy));yy+=pic.height+20
    for j,r in enumerate(rows):
        col=j%8; row=j//8;xx=73+col*516;py=yy+row*65
        d.text((xx,py),f"{rooms.index(r)+1:02}",font=font(22,True),fill=accent)
        d.text((xx+51,py-2),r['title'],font=font(25),fill=ink)
    yy+=65*((len(rows)+7)//8)+48
poster.save(OUT/'world.png',optimize=True)
put(OUT/'sources.json',dict(snapshotId=baseline['snapshotId'],pixelsPerCell=S,size=poster.size,rooms=[
    dict(name=r['name'],title=r['title'],chapter=r['chapter'],frame=r['frame'],displayFrame=area(r),
         source=str(r['path'].relative_to(E)),sha256=hash_file(r['path']),
         delta=str(r['delta'].relative_to(E)) if r['delta'] else None,
         deltaSha256=hash_file(r['delta']) if r['delta'] else None) for r in rooms]))
