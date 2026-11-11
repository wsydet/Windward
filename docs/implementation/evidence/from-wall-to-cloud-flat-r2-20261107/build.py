"""Revise the two approaches on the original world grid; output local deltas only."""
from copy import deepcopy
from collections import defaultdict
from pathlib import Path
from math import floor
import hashlib,json,runpy
from PIL import Image,ImageDraw,ImageFont
out=Path(__file__).resolve().parent; evidence=out.parent
old=evidence/'from-wall-to-cloud-old-summit-20261107';west=evidence/'wall-and-jump-edge-r2-20261107'
atlas=evidence/'mountain-original-atlas-20261106'
def read(path):return json.loads(path.read_bytes())
def save(name,v):(out/name).write_text(json.dumps(v,ensure_ascii=False,separators=(',',':')),encoding='utf8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def bounds(c):
    vs=c['vertices']
    return tuple(fn(v[i] for v in vs) for fn,i in [(min,0),(min,1),(max,0),(max,1)])
def cell_xy(c):
    x,y,_,_=bounds(c);return floor(x+1e-6),round(y,6)
def indexed(maps):return {c['id']:(m['id'],c) for m in maps for c in m['cells']}
def unpack(maps,d):
    deleted=set(d['removeIds']);updates=defaultdict(dict);result=deepcopy(maps)
    for q in d['upsert']:updates[q['mapId']][q['cell']['id']]=q['cell']
    for m in result:
        u=updates[m['id']];m['cells']=[u.pop(c['id'],c) for c in m['cells'] if c['id'] not in deleted]+list(u.values())
    return result
def make_delta(before,after):
    a=indexed(before);b=indexed(after);d=dict(removeIds=sorted(a.keys()-b.keys()),upsert=[dict(mapId=m,cell=c) for k,(m,c) in b.items() if a.get(k)!=(m,c)])
    assert indexed(unpack(before,d))==b
    return d
for n,h in read(west/'approval.json')['files'].items():assert sha(west/n)==h
world=read(atlas/'summit-source-geometry.json');old_delta=read(old/'neighbor-delta.json')
east_source=[m for m in world['maps'] if m['id'].startswith(old_delta['room']+'/')]
base_groups=[read(west/'candidate-native.json')['maps'],read(old/'candidate-native.json')['maps'],unpack(east_source,old_delta)]
groups=deepcopy(base_groups)
def occupied(groups,name):
    return {(x,y) for group in groups for m in group if m['name']==name for c in m['cells'] for x,y,X,Y in [bounds(c)] if abs(X-x-1)<1e-5 and abs(Y-y-1)<1e-5}
original=occupied(base_groups,'Collsion')
def top(occ,x,cap):return max(y+1 for X,y in occ if X==x and y+1<=cap)
levels={x:(top(original,x,8),1.75) for x in range(53,60)}
levels[106]=(top(original,106,20),15.75)
removed=[];moves=[];tiles=[]
def lower(c,amount):
    c['vertices']=[[x,y-amount,z] for x,y,z in c['vertices']]
    c['cell']=[c['cell'][0],c['cell'][1]-amount,c['cell'][2]]
    moves.append(dict(id=c['id'],dy=-amount))
for group in groups:
    for m in group:
        keep=[]
        for c in m['cells']:
            x,y=cell_xy(c);group_id=c.get('candidateGroup','')
            if x in levels:
                h,new=levels[x];d=h-new
                if m['name'] in ('Ground','Collsion') and (m['name']=='Collsion' or group_id in ('purple-summit-29','grey-earth-29')):
                    if new-1<=y<h-1:removed.append(c['id']);continue
                    if y==h-1:lower(c,d)
                elif m['name'] in ('Grass1','Grass2') or (m['name'] in ('Background1','Background2') and group_id=='stones'):
                    if h-1.01<=y<h+3.01:lower(c,d)
            elif x in (107,108) and m['name']=='Platform' and y==15.75:lower(c,1)
            keep.append(c)
        m['cells']=keep
# Re-select surface and interior by final visual occupancy, including other rooms.
occ=occupied(groups,'Ground')
lib=next(g for g in read(Path('Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json'))['libraries'] if g['id']=='purple-summit-29')
entries={e['id'].split(lib['id']+'.')[-1]:e for e in lib['entries']}
im=Image.open(lib['entries'][0]['unitySprite']);W,H=im.size
for group in groups:
    for m in group:
        if m['name']!='Ground':continue
        for c in m['cells']:
            x,y=cell_xy(c)
            if c.get('candidateGroup') not in ('grey-earth-29','purple-summit-29'):continue
            if not ((52<=x<=60 and -.25<=y<=2.75) or (104<=x<=106 and 13.75<=y<=15.75)):continue
            up,down,left,right=[(x+dx,y+dy) in occ for dx,dy in [(0,1),(0,-1),(-1,0),(1,0)]]
            if not up and not down:shape='horizontal-right' if not right else 'horizontal-left' if not left else 'horizontal-middle'
            elif not up:shape='outer-top-left' if not left else 'outer-top-right' if not right else ['variant.1','edge-top','variant.2','variant.3'][int(x)%4]
            elif not down:shape='outer-bottom-right' if not right else 'outer-bottom-left' if not left else 'edge-bottom'
            elif not right:shape='edge-right'
            elif not left:shape='edge-left'
            else:
                missing=[suffix for dx,dy,suffix in [(1,1,'top-right'),(-1,1,'top-left'),(1,-1,'bottom-right'),(-1,-1,'bottom-left')] if (x+dx,y+dy) not in occ]
                if not missing and c.get('candidateEntry','').endswith('.interior'):continue
                shape='inner-'+missing[0] if missing else 'interior'
            e=entries[shape];ax,ay,w,h=e['rectBottomLeft'];l,b,r,t=bounds(c)
            c.update(texture=e['unitySprite'],sprite=e['targetSprite'],candidateGroup=lib['id'],candidateEntry=e['id'],candidateAtlasRect=e['rectBottomLeft'],uv=[[(ax+(X-l)*w/(r-l))/W,(ay+(Y-b)*h/(t-b))/H] for X,Y,Z in c['vertices']])
            tile=lib['unityRoot']+'/Tiles/Manual-'+e['id']+'.asset';assert Path(tile).is_file()
            tiles.append(dict(id=c['id'],asset=tile))
ss=occupied(groups,'Collsion')
assert ss<=original
assert original-ss=={(x,y) for x,(h,n) in levels.items() for X,y in original if x==X and n<=y<h}
def profile(occ,lo,hi,cap):return [top(occ,x,cap) for x in range(lo,hi)]
def covering_clear(rect,obstacles):
    x,y,X,Y=rect
    return all(min(X,B)-max(x,A)<1e-6 or min(Y,D)-max(y,C)<1e-6 for A,C,B,D in obstacles)
hazards=read(Path('Migration/Mountain/s4-formal-assembly-plan.json'))['hazards']
obstacles=[(x,y,x+1,y+1) for x,y in ss]+[tuple(h['worldAabb'][p][a] for p,a in [('min','x'),('min','y'),('max','x'),('max','y')]) for h in hazards if h['levelId']=='summit' and h['enabled'] and h['activeInHierarchy']]
assert profile(ss,50,68,8)==sorted(profile(ss,50,68,8))
assert profile(ss,94,107,20)==sorted(profile(ss,94,107,20),reverse=True)
for x,y in [(62,1.75),(104,15.75)]:
    assert covering_clear((x-2,y,x+2,y+7),obstacles)
    assert profile(ss,x-2,x+2,y+7)==[y]*4
cp=read(old/'checkpoint.json')
assert covering_clear(cp['bodyAabb'],obstacles) and all(top(ss,floor(x),cp['candidateRecovery'][1])==cp['supportY'] for x in cp['footXs'])
proof=read(Path('Migration/Mountain/s3-remaining-cloud-1352656841.json'))['platforms']
formal=Path('Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Summit/TwoCloud_Content.unity')
scene=formal.read_text(encoding='utf-8-sig')
supports=[]
for p in proof:
    x=p['worldOrigin']['x'];assert p['id'] in scene and x in (107.5,108.5)
    supports.append(dict(id=p['id'],oldMountainCenter=[x,16.25],candidateMountainCenter=[x,15.25],preservePrefab=p['sourcePrefab']))
platforms=next(m['cells'] for m in groups[2] if m['name']=='Platform')
assert {(x,y) for c in platforms for x,y in [cell_xy(c)] if x in (107,108)}=={(107,14.75),(108,14.75)}
deltas={name:make_delta(a,b) for name,a,b in zip(('WallAndJump','FromWallToCloud','TwoCloud'),base_groups,groups)}
save('candidate-deltas.json',deltas)
save('plan.json',dict(status='local-candidate-awaiting-review',bases={'WallAndJump':sha(west/'candidate-native.json'),'FromWallToCloud':sha(old/'candidate-native.json'),'TwoCloudDelta':sha(old/'neighbor-delta.json'),'WallAndJumpApproval':sha(west/'approval.json'),'checkpoint':sha(old/'checkpoint.json'),'mechanisms':sha(old/'references.json')},levels=levels,removedIds=removed,moved=moves,manualTiles=tiles,platforms=supports,checkpoint=cp['candidateRecovery'],seams=[[62,1.75,8.75],[104,15.75,22.75]],leftProfile=profile(ss,50,68,8),rightProfile=profile(ss,94,107,20),unityWritten=False,webWritten=False,playTested=False))
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];render.__globals__['S']=20
def viewport(frame,data,sky):
    x,y,w,h=frame;maps={m['id']:m for group in data for m in group};layers=[];sprites=[]
    def visible(c):return not covering_clear((x,y,x+w,y+h),[bounds(c)])
    for raw in world['maps']:
        m=maps.get(raw['id'],raw);layers.append(dict(m,cells=[c for c in m['cells'] if visible(c)]))
    for v in world['sprites']:
        if v['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':continue
        if sky and v['name']=='Main Camera (1)/bg1.5':
            v=dict(v,vertices=[[X+x+w/2,Y+y+h/2,Z] for X,Y,Z in v['vertices']])
        if visible(v):sprites.append(v)
    return render(dict(maps=layers,sprites=sprites),frame)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def plate(name,title,frame,zoom=1,sky=True):
    ims=[viewport(frame,groupset,sky) for groupset in [base_groups,groups]]
    w,h=ims[0].width*zoom,ims[0].height*zoom
    sheet=Image.new('RGB',(w*2+48,h+85),'#171b22');draw=ImageDraw.Draw(sheet)
    draw.text((16,5),title,font=font(24),fill='#f4eddb')
    for i,im in enumerate(ims):
        X=16+i*(w+16);draw.text((X,42),['上版候选','整平后'][i],font=font(16),fill=['#cdbdb5','#afe7ca'][i])
        sheet.paste(im.resize((w,h),Image.Resampling.NEAREST),(X,68))
    sheet.save(out/name)
plate('left.png','左口 · 墙与跳跃至复活点',[50,-2.25,19,11],2)
plate('right.png','右口 · 着陆高台至两朵云起跳板',[93,10.75,23,12],2)
plate('comparison.png','从墙到云 · 整关与两侧落脚面',[50,-8.25,60,34],sky=False)
# Verify the adopted support faces against the serialized one-way collider,
# rather than estimating the launch from the platform sprite's pixels.
import re
docs=scene.split('--- !u!')
for row in supports:
    go=next(d for d in docs if d.startswith('1 ') and 'm_Name: '+row['id']+'\n' in d)
    gid=go.splitlines()[0].split('&')[1];parts=[d for d in docs if 'm_GameObject: {fileID: '+gid+'}' in d]
    collider=next(d for d in parts if d.startswith('61 '));tr=next(d for d in parts if d.startswith('4 '))
    assert any('m_UseOneWay: 1' in d for d in parts) and 'm_UsedByEffector: 1' in collider
    assert 'm_Father: {fileID: 0}' in tr
    def pair(d,key):
        match=re.search(re.escape(key)+r': \{x: ([-\d.]+), y: ([-\d.]+)',d)
        return [float(match[i]) for i in (1,2)]
    xy=pair(tr,'m_LocalPosition')
    row['formalSerializedCenter']=xy
    row['width'],thickness=pair(collider,'m_Size');offset=pair(collider,'m_Offset')[1]
    row['candidateSurface']=row['candidateMountainCenter'][1]+offset+thickness/2
    assert row['candidateSurface']==15.75 and row['width']==1
source=read(Path('Migration/Mountain/room-reconstruction-catalog.json'))
clouds=[o for o in source['objects'] if o.get('roomId')=='summit/1352656841' and o['kind']=='cloud']
cloud=min(clouds,key=lambda o:o['position']['x']);envelope=cloud['queries'][0]['worldAabb']
end=max(row['candidateMountainCenter'][0]+row['width']/2 for row in supports)
check=dict(platforms=supports,cloud=cloud['id'],cloudInitialCollider=envelope,launchEndX=end,gapX=envelope['min']['x']-end,
           initialRiseR1=envelope['max']['y']-16.75,initialRiseR2=envelope['max']['y']-15.75,unityRuntimeVerified=False)
assert check['gapX']==2.75 and check['initialRiseR2']==1.5
save('launch-check.json',check)
