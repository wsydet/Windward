"""Build paired local candidates from the approved Crossroad and Travel r2 snapshots."""
from pathlib import Path
from copy import deepcopy
from PIL import Image, ImageDraw, ImageFont
import hashlib
import json

root = Path.cwd()
out = Path(__file__).resolve().parent
evidence = out.parent
travel_dir = evidence / 'travel-with-mantis-ports-r2-20261107'
source_dir = evidence / 'travel-with-mantis-preview-20261107'
cross_dir = evidence / 'crossroad-mouth-polish-20261107'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def save(name, data):
    (out / name).write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
def layer(data, name):
    return next(m for m in data['maps'] if m['name'] == name)
def bounds(cell):
    points = cell['vertices']
    return [min(v[0] for v in points),min(v[1] for v in points),max(v[0] for v in points),max(v[1] for v in points)]
def overlaps(a,b):
    return min(a[2],b[2])>max(a[0],b[0])+1e-6 and min(a[3],b[3])>max(a[1],b[1])+1e-6
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

# Use the archived native UV crop/subtract implementation used for the parent candidates.
helpers = (source_dir/'scripts/build.py').read_text(encoding='utf-8-sig')
uv = {'copy':__import__('copy'),'box':bounds}
exec(helpers[helpers.index('def crop('):helpers.index('def cut(')],uv)
subtract = uv['subtract']
def cut(data,names,rect):
    for m in data['maps']:
        if m['name'] in names:
            m['cells']=[part for cell in m['cells'] for part in (subtract(cell,rect) if overlaps(bounds(cell),rect) else [cell])]

original_travel = read(travel_dir/'candidate-native.json')
original_cross = read(cross_dir/'candidate-native.json')
travel = deepcopy(original_travel)
cross = deepcopy(original_cross)
ports = read(out/'official-apertures.json')
frames={r['room']:r['frame'] for r in ports}
assert frames['TravelWithMantis'][0]+42 == frames['Crossroad'][0]
assert [p['range'] for p in ports[:2]] == [p['range'] for p in ports[2:]]
ceiling_top=ports[0]['range'][1]
middle_bottom=ports[1]['range'][1]
upper_floor=ports[0]['range'][0]
lower_floor=ports[1]['range'][0]
catalog = read(root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json')
entries={(g['id'],e['id']):e for g in catalog['libraries']+catalog['manualGroups'] for e in g['entries']}
sizes={}
serial=0
def add(data,name,entry,x,y,group='forest1-29',collides=False):
    global serial
    serial+=1
    art=entries[group,entry]
    path=root/art['unitySprite']
    if path not in sizes:
        with Image.open(path) as image:
            sizes[path]=image.size
    width,height=sizes[path]
    px,py,w,h=art['rectBottomLeft']
    cell=dict(id=f'{name}-pair7-{serial}',cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],
              texture=str(path),uv=[[px/width,(py+h)/height],[(px+w)/width,(py+h)/height],[px/width,py/height],[(px+w)/width,py/height]],
              sprite=art['targetSprite'],color=[1,1,1,1],candidateEntry=entry,candidateAtlasRect=art['rectBottomLeft'])
    layer(data,name)['cells'].append(cell)
    if collides:
        co=deepcopy(layer(data,'Collsion')['cells'][0])
        co.update(id=cell['id']+':collision',cell=cell['cell'],vertices=deepcopy(cell['vertices']))
        layer(data,'Collsion')['cells'].append(co)
def ground(data,entry,x,y):
    add(data,'Ground',entry,x,y,collides=True)

# Two full approach columns on either side. All target surfaces align with
# the source half-unit lattice, so both previous staircases can be removed.
for data,columns,trim in [(travel,[211,212],'Interface moss trim'),(cross,[213,214,215],'Mouth natural trim')]:
    patch=[min(columns),142.5,max(columns)+1,161.5]
    cut(data,{'Ground','Collsion','Grass1','Grass',trim},patch)
    for x in columns:
        ground(data,'forest2_'+str([8,10,11][x%3]),x,lower_floor-1)
        ground(data,'forest2_'+str([66,67,65][x%3]),x,middle_bottom)
        ground(data,'forest2_0',x,middle_bottom+1)
        ground(data,'forest2_'+str([9,11,8][x%3]),x,upper_floor-1)
        ground(data,'forest2_'+str([65,66,67][x%3]),x,ceiling_top)
        if x in [211,213,215]:
            for y in [lower_floor,upper_floor]:
                add(data,trim,'forest2_'+str([38,40,42][x%3]),x,y,'forest-moss-fragments')
        if x in [212,214]:
            for y in [middle_bottom,ceiling_top]:
                add(data,trim,'forest2_49',x,y-1,'forest-moss-grey')

# Restore the old checkpoint landing beside the straight lower approach.
cut(travel,{'Ground','Collsion','Grass1','Interface moss trim'},[210,147.5,211,151.5])
ground(travel,'forest2_66',210,150.5)
cut(travel,{'Secret'},[210,152.5,211,159.5])
for i in range(7):
    add(travel,'Secret','forest2_0' if i==0 else ['forest2_50','forest2_52','forest2_51'][i%3],210,152.5+i)
# Source solid ceiling above the fading area has a one-cell underside now exposed.
cut(travel,{'Ground','Collsion'},[210,159.5,211,160.5])
ground(travel,'forest2_5',210,159.5)

# Close the shared outer edge above and below the old map. Only the one-cell
# protection strip on this seam belongs to the paired endpoint revision.
source_co=[bounds(c) for c in layer(original_travel,'Collsion')['cells']]
fall_cols=[x for x in range(173,213) if not any(a<=x+.5<A and b<=138.75<B for a,b,A,B in source_co)]
assert fall_cols==list(range(177,186))
extension=0
for x in [212]:
    for row in range(48):
        y=127.5+row
        if y>=162.5 or y<138.5:
            ground(travel,'forest2_0',x,y)
            extension+=1

for p in ports:
    p['proposedSpawn']=[p['oldSpawn'][0],p['range'][0]+p['body'][1]/2+.035]
    p['passage']='Walk'
    p['bidirectional']=True
    p['triggerCenter']=p['anchor']
    p['slotHeight']=p['range'][1]-p['range'][0]
save('paired-endpoints.json',ports)
for data,room,src,prefix in [(travel,'TravelWithMantis',travel_dir,'travel'),(cross,'Crossroad',cross_dir,'crossroad')]:
    plan=read(src/'candidate-plan.json')
    plan['version']=prefix+'-seven-grid-review'
    plan['targetFrame']=frames[room]
    plan['targetFramePurpose']='proposed authoring boundary for batch adoption'
    plan['status']='candidate-await-review'
    plan['bodyCoverageDeltaRelativeToParent']='see checks.json'
    plan['ports']=[p for p in plan.get('ports',[]) if p.get('key') not in {q['key'] for q in ports if q['room']==room}]+[q for q in ports if q['room']==room]
    if prefix=='travel':
        plan['formalRoomFrameBefore']=plan.pop('formalRoomFrameUnchanged')
        for k in ['newPortCuts','newCollisionCells','geometryDetail','collisionPieceCount','framePairingStatus']:
            plan.pop(k,None)
        plan['bottomFallRange']=[177,186]
    plan['reviewScope']='Right/2, Right/3 and Left/5, Left/6 only; all other Crossroad endpoints inherited'
    save(prefix+'-plan.json',plan)
    save(prefix+'-native.json',data)

def intervals(boxes,x):
    pieces=sorted((b,B) for a,b,A,B in boxes if a<=x<A)
    merged=[]
    for lo,hi in pieces:
        if merged and abs(merged[-1][1]-lo)<1e-6:
            merged[-1][1]=hi
        else:
            merged.append([lo,hi])
    return merged
def body_check(data,x0,x1,port):
    boxes=[bounds(c) for c in layer(data,'Collsion')['cells']]
    floor,ceiling=port['range']
    assert ceiling-floor==7 and port['triggerSize']==[1,7]
    assert all(not overlaps(b,[x0,floor,x1,ceiling]) for b in boxes)
    for x in [x0+.01,(x0+x1)/2,x1-.01]:
        spans=intervals(boxes,x)
        assert any(i[1]==floor for i in spans) and any(i[0]==ceiling for i in spans)
    x,y=port['proposedSpawn'];w,h=port['body']
    assert not any(overlaps(b,[x-w/2,y-h/2,x+w/2,y+h/2]) for b in boxes)
    for sx in [x-w/2+.01,x+w/2-.01]:
        assert any(i[1]==floor for i in intervals(boxes,sx))
for p in ports:
    if p['room']=='Crossroad':body_check(cross,213,215,p)
    else:body_check(travel,211,213,p)
for data,baseline in [(travel,original_travel),(cross,original_cross)]:
    actual=[bounds(c) for c in layer(data,'Collsion')['cells']]
    assert not any(overlaps(b,c) for j,b in enumerate(actual) for c in actual[j+1:])
    assert data['sprites']==baseline['sprites'] and layer(data,'Tilemap')==layer(baseline,'Tilemap')
travel_boxes=[bounds(c) for c in layer(travel,'Collsion')['cells']]
assert intervals(travel_boxes,212.5)==[[127.5,143.5],[150.5,153.5],[160.5,175.5]]
assert not any(overlaps(b,[177,127.5,186,138.5]) for b in travel_boxes)
for h in read(travel_dir/'hazard-position-plan.json'):
    assert not any(overlaps(b,h['candidateBounds']) for b in travel_boxes if b not in source_co)
checkpoint=read(travel_dir/'checkpoint-recovery-plan.json')['candidateRecovery']
cx,cy=checkpoint
assert not any(overlaps(b,[cx-.5,cy-.875,cx+.5,cy+.875]) for b in travel_boxes)
for p,h in read(cross_dir/'approval.json')['files'].items():
    assert sha(cross_dir/p)==h
save('checks.json',dict(source='Unity read-only Aperture on four actual room endpoints',fourEndpoints=ports,approachDepthEachSide=2,
    rightBoundarySolidIntervals=intervals(travel_boxes,212.5),bottomFall=fall_cols,solidExtensionCells=extension,
    collisionOverlapCount=0,landingsSupported=True,checkpointClear=True,dynamicPlayTested=False,
    frozenCrossroadVerified=True,parentHashes={p.name+'/'+f:sha(p/f) for p in [travel_dir,cross_dir] for f in ['candidate-native.json','candidate-plan.json']},
    unityWritten=False,webWritten=False))

renderer={}
exec((evidence/'mountain-original-atlas-20261106/pixel-renderer.py').read_text(encoding='utf-8'),renderer)
def draw_room(data,frame,scale):
    local=deepcopy(data)
    for m in local['maps']+local['sprites']:
        m['layerValue']=0
    for s in local['sprites']:
        if 'ReBirthArea' in s['name']:s['enabled']=False
    renderer['S']=scale
    return renderer['render'](local,frame)
font=lambda n: ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def paired(a,b,fr,s):
    x,y,w,h=fr
    l=213-x
    result=Image.new('RGB',(w*s,h*s))
    result.paste(draw_room(a,[x,y,l,h],s),(0,0))
    result.paste(draw_room(b,[213,y,w-l,h],s),(l*s,0))
    return result
def panel(name,images,labels,title,foot):
    w,h=images[0].size
    canvas=Image.new('RGB',(w*2+44,h+114),'#111820')
    pen=ImageDraw.Draw(canvas)
    pen.text((12,6),title,font=font(21),fill='#e6ece3')
    for i,(im,label) in enumerate(zip(images,labels)):
        x=14+i*(w+16)
        pen.text((x,41),label,font=font(16),fill='#b9d695')
        canvas.paste(im,(x,68))
    pen.text((14,h+80),foot,font=font(14),fill='#c2cbd0')
    canvas.save(out/name)
fr=[207,141.5,12,21];s=36
ims=[paired(a,b,fr,s) for a,b in [(original_travel,original_cross),(travel,cross)]]
for im,ranges in zip(ims,[[(145,149),(155,159)],[tuple(p['range']) for p in ports[:2]]]):
    pen=ImageDraw.Draw(im)
    for low,high in ranges:
        x=6*s;y=(fr[1]+fr[3]-high)*s
        pen.line((x,y,x,y+(high-low)*s),fill='#e3ba66',width=2)
        for yy in [y,y+(high-low)*s]:pen.line((x-8,yy,x+8,yy),fill='#e3ba66',width=2)
panel('paired-mouths.png',ims,['r2　实物口各 4 格','修正后　Unity 侧口各 7 格'],'螳螂同行（左）与岔路长段（右）','每幅金线的两端分别标出拱顶和踏面。')
draw_room(travel,frames['TravelWithMantis'],20).save(out/'travel-full.png')
panel('original-new.png',[draw_room(read(source_dir/'original-native.json'),[162,126.75,44,27],20),draw_room(travel,[172,136.5,44,27],20)],['Mountain 原版','7 格双侧口候选'],'螳螂同行 · 玩法区域同尺度对照','右侧两个原通道接入同一邻关。下方保留原坠落伤害。')
s=13;canvas=Image.new('RGB',(84*s+170,72*s+80),'#111820');pen=ImageDraw.Draw(canvas)
for room,data in [('TravelWithMantis',travel),('Crossroad',cross)]:
    x,y,w,h=frames[room];dx=22+(x-171)*s;dy=48+(199.5-y-h)*s
    canvas.paste(draw_room(data,[x,y,w,h],s),(int(dx),int(dy)))
    pen.rectangle((dx,dy,dx+w*s-1,dy+h*s-1),outline='#a5aeb3',width=1)
    pen.text((dx+10,dy+8),room+'   '+str(w)+'×'+str(h),font=font(16),fill='#cbd3bf')
sx=22+42*s
for p in ports[:2]:
    yy=lambda y:48+(199.5-y)*s
    lo,hi=p['range'];y=yy(hi)
    pen.rectangle((sx-s,y,sx+s,yy(lo)),outline='#ffca6d',width=2)
    pen.text((sx+22,y+3),f"{p['key']}   Y {lo}–{hi}",font=font(15),fill='#ffde9c',stroke_width=1,stroke_fill='#152026')
for slot in range(6):
    ytop=175.5-1-(slot//3)*24-(slot%3)*7
    pen.line((sx-8,yy(ytop),sx,yy(ytop)),fill='#86baca')
    pen.text((sx-48,yy(ytop-3.5)-10),str(slot),font=font(14),fill='#9dcad6')
pen.text((14,8),'正式槽位公式 · 两关候选完整房框及真实开口',font=font(23),fill='#e4e9dd')
canvas.save(out/'frames-and-slots.png')
print('Verified four native endpoints, 7 units clear on both sides. Exterior extension:',extension)
