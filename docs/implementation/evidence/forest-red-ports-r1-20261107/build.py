"""Build the local red-port candidate from frozen rooms and Mountain's serialized collision."""
import json, hashlib, runpy
from copy import deepcopy
from math import ceil,floor
from pathlib import Path
from collections import defaultdict
from PIL import Image, ImageDraw, ImageFont, ImageChops
out=Path(__file__).resolve().parent
E=out.parent
def read(p): return json.loads(p.read_text('utf-8-sig'))
def save(name,obj): (out/name).write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def rect(c):
    vs=c['vertices']
    return min(v[0] for v in vs),min(v[1] for v in vs),max(v[0] for v in vs),max(v[1] for v in vs)
def layer(obj,name):return next(m for m in obj['maps'] if m.get('name')==name)
def intersects(r,x,y):return r[0]<=x<r[2] and r[1]<=y<r[3]
oldAtlas=E/'mountain-original-atlas-20261106'
old=read(oldAtlas/'forest-source-geometry.json')
manifest=read(oldAtlas/'manifest.json')
forestScene=next(s for s in manifest['sceneInventory'] if s['path'].lower().endswith('/level-forest.unity'))
assert sha(Path(manifest['sourceRoot'])/forestScene['path'])==forestScene['sha256']
oldIds={11:'754588450',12:'237546509',16:'1658144489',18:'1778836078',19:'1490415776'}
def collision_raw(i):
    return [rect(c) for m in old['maps'] if m['id'].startswith('forest/'+oldIds[i]+'/') and m['name'].lower() in ('collsion','collision') for c in m['cells']]
raw={i:collision_raw(i) for i in oldIds}
def occupied(rs,x,y):return any(intersects(r,x,y) for r in rs)
original={}
for code,i,j,x,lo,hi in [('A',11,12,131,87.75,91.75),('B',16,18,243,146.75,149.75),('C',16,18,243,159.75,163.75),('D',16,19,243,170.75,174.75)]:
    for y in [lo+k+.5 for k in range(int(hi-lo))]:
        assert not occupied(raw[i],x-.01,y) and not occupied(raw[j],x+.01,y)
    assert all(any(occupied(raw[t],x+off,y) for t,off in [(i,-.01),(j,.01)]) for y in [lo-.1,hi+.1])
    original[code]=[x,lo,hi]
# Inspect the entire old roof and floor at the two physically occupied outer rows.
for i,y in [(18,164.85),(19,167.85)]:
    assert all(occupied(raw[i],x+.5,y) for x in range(243,283)),(i,y)
src=read(E/'adapted-world-atlas-20261107/sources.json')['rooms']
paired=read(E/'forest-08-09-paired-20261107/candidate.json')
frames={i:list(paired['frames05to10'].get(str(i),src[i-1]['frame'])) for i in range(5,23)}
off={i:(0,0) if i<=11 else (-.5,-3 if i in (19,20) else -2) for i in frames}
def frame(i):
    x,y,w,h=frames[i];dx,dy=off[i];return [x+dx,y+dy,w,h]
crossdelta=E/src[15]['delta']
def source(i):
    native=read(E/src[i-1]['source'])
    if i==16:
        delta=read(crossdelta)
        assert sha(E/src[15]['source'])==delta['baseHash']
        for m in native['maps']:
            if m['name'] in delta['layers']:
                p=delta['layers'][m['name']];rm=set(p['remove'])
                m['cells']=[c for c in m['cells'] if c['id'] not in rm]+p['add']
    return native
rooms={i:source(i) for i in [16,18,19]}
initial=deepcopy(rooms)
# Column profiles in each room's previously frozen frame. A face gets two full
# cells of flat landing before a one-cell stair returns to the old floor.
profiles={
16:{251:[(155.5,160.5),(168.5,173.5),(179.5,184.5)],252:[(154.5,160.5),(168.5,174.5),(178.5,184.5)],
    253:[(153.5,160.5),(167.5,174.5),(177.5,184.5)],254:[(153.5,160.5),(167.5,174.5),(177.5,184.5)]},
18:{255:[(153.5,160.5),(167.5,174.5)],256:[(153.5,160.5),(167.5,174.5)],257:[(154.5,161.5),(168.5,174.5)],258:[(155.5,162.5),(169.5,173.5)]},
19:{255:[(178.5,185.5)],256:[(178.5,185.5)],257:[(179.5,185.5)],258:[(180.5,185.5)]}}
bands={16:[(151.5,188.5)],18:[(152.5,164.5),(166.5,175.5)],19:[(177.5,187.5)]}
regions={}
targets={}
palette={}
for i,room in rooms.items():
    for c in layer(room,'Ground')['cells']:
        if c['sprite'].startswith(('forest1-29.','shared.forest2_0.')):
            palette.setdefault(c['candidateEntry'],c)
    cr=[rect(c) for c in layer(room,'Collsion')['cells']]
    regions[i]={};targets[i]=set()
    for x,opens in profiles[i].items():
        rr=[r for r in cr if r[0]<=x+.5<r[2]]
        windows=[]
        for lo,hi in bands[i]:
            # Expand whole standard cells only if an old half-grid step crosses a bound.
            while any(r[1]<lo<r[3] for r in rr):lo-=1
            while any(r[1]<hi<r[3] for r in rr):hi+=1
            windows.append((lo,hi))
            for k in range(int(hi-lo)):
                y=lo+k
                if any(a<=y+.5<b for a,b in bands[i]):
                    solid=not any(a<=y+.5<b for a,b in opens)
                else:solid=occupied(rr,x+.5,y+.5)
                if solid:targets[i].add((x,y))
        regions[i][x]=windows
def in_zone(i,x,y):return any(a<=y<b for a,b in regions[i].get(floor(x),[]))
def replacing(i,c):
    l,b,r,t=rect(c)
    return in_zone(i,(l+r)/2,(b+t)/2)
def translated(c,dx,dy):
    c=deepcopy(c)
    for v in c['vertices']:v[0]+=dx;v[1]+=dy
    return c
def add_cell(i,m,template,x,y):
    l,b,r,t=rect(template); assert abs(r-l-1)<1e-5 and abs(t-b-1)<1e-5
    v=translated(template,x-l,y-b)
    ref=next(c for c in initial[i]['maps'] if c.get('name')==m['name'])['cells'][0]
    ax,ay,*_=rect(ref)
    v['cell']=[int(round(ref['cell'][0]+x-ax)),int(round(ref['cell'][1]+y-ay)),0]
    v['id']=m['id']+':red-ports:'+str(x)+','+str(y)
    return v
for i,room in rooms.items():
    m=layer(room,'Collsion')
    template=next(c for c in m['cells'] if rect(c)[3]-rect(c)[1]==1)
    m['cells']=[c for c in m['cells'] if not replacing(i,c)]+[add_cell(i,m,template,x,y) for x,y in sorted(targets[i])]
def columns(m):
    cols=defaultdict(list)
    for c in m['cells']:
        r=rect(c)
        for x in range(floor(r[0]),ceil(r[2])):cols[x].append(r)
    return cols
cols={i:columns(layer(room,'Collsion')) for i,room in rooms.items()}
def final_solid(i,x,y):
    if i==16 and x>=255:
        j=18 if y<175.5 else 19
    elif i!=16 and x<255:j=16
    else:j=i
    y+=off[i][1]-off[j][1]
    return occupied(cols[j][floor(x)],x,y)
shapes={s['mask']:s['main'] for s in read(E.parents[2]/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/forest1-29.json')['shapes']}
import re
sample=palette['forest2_52']
asset=Path(sample['texture'])
meta=Path(str(asset)+'.meta').read_text('utf-8-sig')
tw,th=Image.open(asset).size
for key in set(shapes.values())-set(palette):
    name='forest1-29.'+key+'.p5000_5000'
    entry=meta.split('      name: '+name+'\n',1)[1].split('      vertices:',1)[0]
    x,y,w,h=[int(re.search(r'^        '+field+r': (\d+)',entry,re.M)[1]) for field in ('x','y','width','height')]
    v=deepcopy(sample);v.update(sprite=name,candidateEntry=key,candidateAtlasRect=[x,y,w,h],
        uv=[[x/tw,(y+h)/th],[(x+w)/tw,(y+h)/th],[x/tw,y/th],[(x+w)/tw,y/th]])
    v['sourceSprite']['fileID']=int(re.search(r'internalID: (-?\d+)',entry)[1]);palette[key]=v
def sprite_at(i,x,y):
    def has(a,b):return final_solid(i,x+.5+a,y+.5+b)
    e,n,w,s=[has(a,b) for a,b in [(1,0),(0,1),(-1,0),(0,-1)]]
    mask=sum(1<<k for k,f in enumerate([e,n,w,s,e and n and has(1,1),w and n and has(-1,1),w and s and has(-1,-1),e and s and has(1,-1)]) if f)
    return shapes[mask]
for i,room in rooms.items():
    m=layer(room,'Ground')
    m['cells']=[c for c in m['cells'] if not replacing(i,c)]
    for x,y in sorted(targets[i]):
        entry=sprite_at(i,x,y)
        m['cells'].append(add_cell(i,m,palette[entry],x,y))
    # Move existing decorative lips with their supporting surface. Drop old
    # duplicate hand-polish pieces in rebuilt columns. Keep backgrounds and gameplay.
    before=columns(layer(initial[i],'Collsion'))
    def surface(col,y,d):
        return occupied(col,col[0][0]+.5,y-.05*d) and not occupied(col,col[0][0]+.5,y+.05*d)
    for m in room['maps']:
        if m['order']!=100:continue
        keep=[]
        for c in m['cells']:
            l,b,r,t=rect(c);x=floor((l+r)/2);cy=(b+t)/2
            if not in_zone(i,x,cy):keep.append(c);continue
            if 'trim' in m['name'].lower():continue
            if 'wood' in m['name'].lower():keep.append(c);continue
            prev=before[x];new=cols[i][x]
            edges=[(v,d) for rr in prev for v,d in [(rr[1],-1),(rr[3],1)] if abs(v-cy)<=1.6 and surface(prev,v,d)]
            if not edges:continue
            v,d=min(edges,key=lambda q:abs(q[0]-cy))
            options=[u for rr in new for u in [rr[3] if d==1 else rr[1]] if surface(new,u,d) and abs(u-v)<=4]
            if options:
                dy=min(options,key=lambda u:abs(u-v))-v
                moved=translated(c,0,dy)
                if 'cell' in moved:moved['cell'][1]+=dy
                keep.append(moved)
        m['cells']=keep
    # The two sides share a palette, with individual grass fragments on the walking lip.
    trim=layer(initial[16],'Mouth natural trim')['cells']
    blades=[next(c for c in trim if '.original.'+str(k)+'.' in c['sprite']) for k in (5,9)]
    dest=layer(room,'Mouth natural trim' if i==16 else 'Grass1')
    for x,openings in profiles[i].items():
        for idx,(foot,_) in enumerate(openings):
            pieces=[c for m in room['maps'] if m['order']==100 for c in m['cells']
                    if abs(rect(c)[0]-x)<.05 and abs(rect(c)[3]-foot)<.12]
            if pieces:continue
            template=blades[(x+idx*3)%2]
            blade=add_cell(i,dest,template,x,foot-1)
            dest['cells'].append(blade)


# Persist replayable, per-layer diffs on top of the exact frozen source lineage.
patches={}
for i in rooms:
    mm=[]
    for prev,new in zip(initial[i]['maps'],rooms[i]['maps']):
        if prev==new:continue
        a={c['id']:c for c in prev['cells']}; b={c['id']:c for c in new['cells']}
        assert len(a)==len(prev['cells']) and len(b)==len(new['cells'])
        diff=dict(mapId=prev['id'],remove=sorted(a.keys()-b.keys()),upsert=[c for k,c in b.items() if a.get(k)!=c])
        replay=dict(a)
        for k in diff['remove']:del replay[k]
        replay.update({c['id']:c for c in diff['upsert']});assert replay==b
        mm.append(diff)
    assert rooms[i]['sprites']==initial[i]['sprites']
    patches[i]=mm
save('tile-deltas.json',patches)
# Re-measure both faces and the two-cell approach in the target world frame.
# 11 and 12 use the persisted Unity capture's collision cell centers.
def capture_solid(path):
    d=read(E/path);m=next(m for m in d['maps'] if m['active'] and not m['enabled'] and m['cells'] and m['cells'][0]['sprite']=='tempTile' and 'secret-wall' not in m['path'])
    return [(c['center'][0]-.5,c['center'][1]-.5,c['center'][0]+.5,c['center'][1]+.5) if c.get('center') and abs(rect(c)[2]-rect(c)[0]-1)<1e-6 and abs(rect(c)[3]-rect(c)[1]-1)<1e-6 else rect(c) for c in m['cells']]
checks={};snapPaths={11:'thorn-behind-body-20261106/StickerBehind-after.json',12:'dandelionbounce-left-seam-preview-20261106/FlyingMantis-candidate-native.json'}
physical={i:capture_solid(p) for i,p in snapPaths.items()}
physical.update({i:[rect(c) for c in layer(obj,'Collsion')['cells']] for i,obj in rooms.items()})
connections=[('A',11,'Right/1',12,'Left/0',93.5),('B',16,'Right/5',18,'Left/2',151.5),('C',16,'Right/3',18,'Left/0',165.5),('D',16,'Right/2',19,'Left/2',175.5)]
def body(i,x,y):return occupied(physical[i],x-off[i][0],y-off[i][1])
def anchor(i,key):
    x,y,w,h=frame(i);side,k=key.split('/');k=int(k)
    return [x+(w if side=='Right' else 0),y+h-4.5-(k//3)*24-(k%3)*7]
for code,a,ka,b,kb,low in connections:
    x=frame(a)[0]+frame(a)[2];high=low+7
    assert x==frame(b)[0] and anchor(a,ka)==anchor(b,kb)==[x,low+3.5]
    for i,sign in [(a,-1),(b,1)]:
        for dist in [.01,.5,1.01,1.5]:
            t=x+sign*dist
            assert body(i,t,low-.01) and body(i,t,high+.01),(code,i,t,low)
            assert not any(body(i,t,low+(j+.5)/4) for j in range(28)),(code,i,t)
    checks[code]=dict(rooms=[a,b],ports=[ka,kb],x=x,yOpen=[low,high],anchor=[x,low+3.5],headroom=7,flatDepthPerSide=2)
assert frame(18)[1]+24==frame(19)[1]
for xx in range(42):
    x=frame(18)[0]+xx+.5;y=frame(19)[1]
    assert body(18,x,y-.01) and body(19,x,y+.01),(xx,y)
checks['E']=dict(rooms=[18,19],horizontalBoundaryY=frame(19)[1],closedCellsPerSide=42,verticalConnection=False)
save('candidate.json',dict(status='local-awaiting-review',coordinateRule='Apply tile-deltas to composed parent coordinates, then apply each room offset ONCE to full room including triggers, arrivals, camera frames and world-space respawn fields.',oldScene=forestScene,originalOpenIntervals=original,
    latestForestSource='../forest-08-09-left-sill-r2-20261107/approval.json',baseWorld='../adapted-world-atlas-20261107/sources.json',
    frames=[dict(index=i,name=src[i-1]['name'],before=frames[i],after=frame(i),translate=off[i]) for i in frames],
    parents={i:{'path':src[i-1]['source'],'sha256':sha(E/src[i-1]['source'])} for i in rooms},
    crossroadParentOverlay=dict(path=src[15]['delta'],sha256=sha(crossdelta)),tileDeltaSha256=sha(out/'tile-deltas.json'),targetPorts=checks,
    graphActions=['A retain 11 Right/1 <-> 12 Left/0','B retain 16 Right/5 <-> 18 Left/2','C add 16 Right/3 <-> 18 Left/0 with original side traversal abilities','D remap 19 Left/5 to Left/2; retain 16 Right/2 and original capabilities','E retire 18 Top/2 <-> 19 Bottom/2 including the two obsolete entrance triggers. Preserve non-port gameplay triggers.'],
    runtimeTested=False))
# Use the frozen chapter as context, derived room data for edits; retain the old
# shared scenery behind transparent foreground cells and proof every changed pixel.
forest=Image.open(E/'forest-08-09-left-sill-r2-20261107/forest.png').convert('RGB')
def area(i):
    x,y,w,h=frames[i];return x,y,w,25 if i==22 else 34 if i==21 else h
xmin=floor(min(area(i)[0] for i in frames));xmax=ceil(max(area(i)[0]+42 for i in frames));ymax=ceil(max(area(i)[1]+area(i)[3] for i in frames))
def pixel(x,y):return (forest.width-(xmax-xmin)*10)//2+round((x-xmin)*10),91+round((ymax-y)*10)
def crop_world(im,cx,cy,w,h):
    x,y=pixel(cx-w/2,cy+h/2);return im.crop((x,y,x+w*10,y+h*10))
render=runpy.run_path(str(oldAtlas/'pixel-renderer.py'))['render'];render.__globals__['S']=10
# Remove corner number badges that overlap the mouths in both detail views.
# The original native render supplies the pixels underneath each label.
for i in (12,17,18,19):
    x,y,w,h=area(i);px,py=pixel(x,y+h)
    if i==12:clean=Image.open(E/src[11]['source']).convert('RGB').resize((w*10,h*10),Image.Resampling.NEAREST)
    else:clean=render(initial[i] if i in initial else read(E/src[i-1]['source']),frames[i])
    forest.paste(clean.crop((6,5,41,31)),(px+6,py+5))
after=forest.copy();draw=ImageDraw.Draw(after);pictures={}
for i in range(12,23):
    x,y,w,h=area(i);px,py=pixel(x,y+h); im=forest.crop((px,py,px+w*10,py+h*10))
    if i in rooms:
        # Use the same original textures, UV transforms and sort order on both sides.
        ref=render(initial[i],frames[i]);changed=render(rooms[i],frames[i])
        mask=ImageChops.difference(ref,changed).convert('RGB')
        rr,gg,bb=mask.split();mask=ImageChops.lighter(ImageChops.lighter(rr,gg),bb).point(lambda v:255 if v else 0)
        im.paste(changed,(0,0),mask)
    pictures[i]=im
    draw.rectangle((px,py,px+w*10-1,py+h*10-1),fill='#121b21')
for i,im in pictures.items():
    x,y,w,h=area(i); dx,dy=off[i];after.paste(im,pixel(x+dx,y+dy+h))
after.save(out/'forest.png')
oldWorld=Image.open(oldAtlas/'forest-world.png').convert('RGB')
ox,oy,ow,oh=next(s['frame'] for s in manifest['scenes'] if s['level']=='forest')
def original_crop(cx,cy,w,h):
    l=round((cx-w/2-ox)*20);t=round((oy+oh-cy-h/2)*20)
    return oldWorld.crop((l,t,l+w*20,t+h*20)).resize((w*10,h*10),Image.Resampling.NEAREST)
font=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
details=[
('A   11 背后的贴纸 ／ 12 飞行螳螂',(131,89.75),(138.75,97),(138.5,97),'两端踏面与洞顶齐平，共用七格侧口。'),
('B   16 岔路长段 ／ 18 无平台跳跃 · 下口',(243,148.25),(255,157),(254.5,155),'下通道有独立踏面，边界两侧各有两格平地。'),
('C   16 岔路长段 ／ 18 无平台跳跃 · 上口',(243,161.75),(255,171.5),(254.5,169),'恢复第二条横向通路，保留上下口中间的实体。'),
('D   16 岔路长段 ／ 19 螳螂上方的风',(243,172.75),(255,182),(254.5,179),'岩台接入原有左侧路线，向内逐格接回原地面。'),
('E   18 洞顶 ／ 19 底部',(263,166.25),(276,176),(275.5,173.5),'原版上下无通路。两房封边相贴，候选连接图撤去竖向边。')]
for name,subset in [('a',details[:1]),('b-e',details[1:])]:
    W=1200;rowH=308;pic=Image.new('RGB',(W,76+rowH*len(subset)),'#162127');dd=ImageDraw.Draw(pic)
    for j,head in enumerate(['Mountain 原版','修正前','本地候选 r1']):dd.text((20+j*395,18),head,font=font(23,True),fill='#d5e6d9')
    for n,(label,op,bp,np,legend) in enumerate(subset):
        y=75+n*rowH;dd.text((20,y),label,font=font(20,True),fill='#dbe7e0')
        for j,thumb in enumerate([original_crop(*op,24,14),crop_world(forest,*bp,24,14),crop_world(after,*np,24,14)]):
            locx=20+j*395;locy=y+37
            pic.paste(thumb.resize((360,210),Image.Resampling.NEAREST),(locx,locy))
            if label.startswith('E'):
                dd.line((locx-4,locy+105,locx-1,locy+105),fill='#f6ca89',width=2)
            else:
                dd.line((locx+180,locy-4,locx+180,locy-1),fill='#f6ca89',width=2);dd.line((locx+180,locy+211,locx+180,locy+215),fill='#f6ca89',width=2)
        dd.text((20,y+259),legend,font=font(17),fill='#afc6b9')
    pic.save(out/('ports-'+name+'.png'))

# Keep the clean crops legible; room labels on the overview sit away from these portals.
overview=after.copy()
dd=ImageDraw.Draw(overview)
for i in (12,17,18,19):
    x,y,w,h=frame(i);px,py=pixel(x+w,y+h)
    dd.rounded_rectangle((px-40,py+6,px-8,py+28),4,fill='#203037',outline='#8b9b91')
    dd.text((px-24,py+16),str(i),anchor='mm',font=font(14,True),fill='#edf1e9')
overview.save(out/'forest.png')
for (code,check),(label,_,__,loc,___) in zip(checks.items(),details):
    cx,cy=pixel(*loc);offset={'A':(-38,-40),'B':(-48,15),'C':(49,10),'D':(-52,-24),'E':(47,29)}[code]
    dx,dy=offset;color='#99dfb6' if code!='E' else '#edc980'
    dd.ellipse((cx-16,cy-38,cx+16,cy+38) if code!='E' else (cx-36,cy-13,cx+36,cy+13),outline=color,width=3)
    dd.line((cx+int(dx/3),cy+int(dy/3),cx+dx,cy+dy),fill=color,width=2)
    dd.ellipse((cx+dx-12,cy+dy-12,cx+dx+12,cy+dy+12),fill='#17242b',outline=color,width=2)
    dd.text((cx+dx,cy+dy-1),code,font=font(15,True),anchor='mm',fill=color)
overview.save(out/'forest-located.png')
# Compare the actual emitted solid rectangles against the emitted body tiles
# within the rebuilt strips; every solid square has exactly one matching face.
for i in rooms:
    for name in ('Ground','Collsion'):
        cells=[c for c in layer(rooms[i],name)['cells'] if replacing(i,c)]
        bounds=[rect(c) for c in cells]
        assert len(bounds)==len(set(bounds)) and set(bounds)=={(x,y,x+1,y+1) for x,y in targets[i]},(i,name)
    for oldm,m in zip(initial[i]['maps'],rooms[i]['maps']):
        if m.get('order') not in (0,1,100):assert m==oldm
for a,b in [(5,6),(6,7),(7,8),(8,9),(9,10),(10,11),(12,13),(12,14),(14,15),(15,16),(16,17),(19,20),(21,16),(22,16)]:
    assert off[a]==off[b]
save('checks.json',dict(status='offline-measured',actualPorts=checks,otherListedSeamsRetainRelativePlacement=True,
    stageActorsAndPlatformsUneditedInLocalCoordinates=True,bodyMatchesCollisionInRebuiltStrips=True,
    originalClosedRowsCheckedOver40Cells=True,noNewHazardsOrGameplayObjects=True,
    files={f:sha(out/f) for f in ['candidate.json','tile-deltas.json','forest.png','forest-located.png','ports-a.png','ports-b-e.png']}))
