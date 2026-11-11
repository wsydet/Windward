"""Local candidate in one chapter coordinate system. Run from the project root."""
from copy import deepcopy
from pathlib import Path
import hashlib
import json
import runpy
from PIL import Image, ImageDraw, ImageFont

out = Path(__file__).resolve().parent
evidence = out.parent
parent = evidence / 'travel-crossroad-seven-20261107'
atlas = evidence / 'mountain-original-atlas-20261106'
audit = evidence / 'mountain-world-seams-20261107'
read = lambda p: json.loads(p.read_bytes())
def save(name, value):
    (out/name).write_text(json.dumps(value, ensure_ascii=False, separators=(',', ':')), encoding='utf-8')
def box(cell):
    v=cell['vertices']
    return tuple(round(f(p[k] for p in v),6) for f,k in [(min,0),(min,1),(max,0),(max,1)])
def overlap(a,b):
    return min(a[2],b[2])>max(a[0],b[0])+1e-6 and min(a[3],b[3])>max(a[1],b[1])+1e-6
def move(cell,dx,dy):
    q=deepcopy(cell)
    for p in q['vertices']:
        p[0]+=dx
        p[1]+=dy
    if 'cell' in q and (q['id'].startswith(('crossroad-mouth','Mouth natural','Ground-pair','Collsion-pair')) or q.get('candidateNew')):
        # Historical source grid addresses are local IDs; newly painted world-grid keys move.
        if list(box(cell)[:2])==q['cell'][:2]:
            q['cell'][0]+=dx
            q['cell'][1]+=dy
    return q
def layer(room,name):
    return next(m for m in room['maps'] if m['name']==name)
def spans(rects,x):
    result=[]
    for lo,hi in sorted((y,Y) for a,y,A,Y in rects if a<=x<A):
        if result and lo<=result[-1][1]: result[-1][1]=max(result[-1][1],hi)
        else: result.append([lo,hi])
    return result

travel=read(parent/'travel-native.json')
prior=read(parent/'crossroad-native.json')
cross=deepcopy(prior)
dx,dy=10,9.75
# Keep the already agreed Rest throat in authoring coordinates. The first three
# tile rows contain its platform, two-cell return gap and adjacent ground.
# For the rest of Crossroad move the original gameplay grid one unit west,
# drop the redundant outside column and prolong the right protection by one.
for old,new in zip(prior['maps'],cross['maps']):
    new['cells']=[]
    for c in old['cells']:
        x,y,X,Y=box(c)
        if old['id'].startswith('forest/tilemap-') or old['name']=='Secret':
            new['cells'].append(move(c,-1,0))
        elif y<130.5:
            new['cells'].append(deepcopy(c))
        else:
            if X>214:
                assert x>=214
                new['cells'].append(move(c,-1,0))
            if x==254 and X==255 and old['name'] in {'Ground','Collsion','Grass','Mouth natural trim'}:
                q=deepcopy(c)
                q['id']+=':outer-extension'
                new['cells'].append(q)
cross['sprites']=[move(s,-1,0) for s in prior['sprites']]

ledger=read(audit/'old-seams.json')
seam=next(s for s in ledger['touchingEdges'] if s['a']==16 and s['b']==9)
assert seam['plane']==203 and seam['both']==[[133.75,137.75],[144.75,147.75]]
ports=read(parent/'paired-endpoints.json')
verified=[]
for left,right in zip(ports[:2],ports[2:]):
    assert left['room']=='TravelWithMantis' and right['room']=='Crossroad'
    assert left['range']==right['range'] and left['anchor']==right['anchor']
    floor,ceiling=left['range']
    assert ceiling-floor==7 and left['anchor'][0]-dx==seam['plane']
    for room,p,approach in [(travel,left,(211,213)),(cross,right,(213,215))]:
        f=p['frame']; i=int(p['key'].split('/')[1])
        top=f[1]+f[3]-1-(i//3)*24-(i%3)*7
        assert [top-7,top]==p['range'] and p['triggerSize']==[1,7]
        rects=[box(c) for c in layer(room,'Collsion')['cells']]
        assert not any(overlap(b,[approach[0],floor,approach[1],ceiling]) for b in rects)
        for x in [approach[0]+.01,sum(approach)/2,approach[1]-.01]:
            s=spans(rects,x)
            assert any(hi==floor for lo,hi in s) and any(lo==ceiling for lo,hi in s),(p['key'],x,s)
        x,y=p['proposedSpawn']
        assert not any(overlap(b,[x-.5,y-.875,x+.5,y+.875]) for b in rects)
    verified.append(dict(travel=left['key'],crossroad=right['key'],oldWorldX=203,
                         oldWorldRange=[floor-dy,ceiling-dy],candidateRange=left['range'],
                         candidateX=213,eachApproachDepth=2,anchorError=0))

rest=evidence/'rest-top-exit-r2-20261106'
approved=read(rest/'Crossroad-bottom-candidate-native.json')
count=0
for m in approved['maps']:
    target=next(q for q in cross['maps'] if q['id']==m['id'])
    for c in m['cells']:
        if overlap(box(c),[233,127.5,245,130.5]):
            assert c in target['cells']
            count+=1
co=[box(c) for c in layer(cross,'Collsion')['cells']]
assert not any(overlap(b,[240,127.5,244,129.5]) for b in co)
assert all(any(a<=x<A and y<=127.6<Y for a,y,A,Y in co) for x in [239.5,244.5])
pl=[box(c) for c in layer(cross,'Platform')['cells']]
assert all(any(a<=x<A and y<129.5 and Y>128.5 for a,y,A,Y in pl) for x in [240.5,241.5])
assert not any(overlap(b,[242,127.5,244,130.5]) for b in pl)
assert not any(overlap(b,c) for i,b in enumerate(co) for c in co[i+1:])
original=read(evidence/'crossroad-preview-20261106/original-native.json')
for s,c in zip(original['sprites'],cross['sprites'],strict=True):
    assert s['id']==c['id'] and s['source']==c['source']
    assert box(move(s,dx,dy))==box(c)
hazards=read(evidence/'travel-with-mantis-ports-r2-20261107/hazard-position-plan.json')
pit=next(h for h in hazards if h['stableId']==ledger['pit']['hazardId'])
assert pit['sourceBehavior']['colliders'][0]['isTrigger'] and pit['sourceBehavior']['colliders'][0]['enabled']
assert all(abs(a-b)<.001 for a,b in zip(pit['candidateBounds'],[177,137.5,186,138.5]))
assert not any(overlap(box(c),[177,127.5,186,138.5]) for c in layer(travel,'Collsion')['cells'])
save('crossroad-native.json',cross)
items={'travel':travel,'crossroad':cross}
for key in items:
    plan=read(parent/(key+'-plan.json'))
    plan.update(version='forest-world-pair',rigidTransformFromMountain=[dx,dy],
                reviewScope='Two paired side mouths; old forest coordinates = native world minus [10,9.75].',
                nativeSource=('../'+parent.name+'/travel-native.json' if key=='travel' else 'crossroad-native.json'))
    if key=='crossroad':
        plan['reviewFrame']=[203,117.75,42,72]
        plan['gameplayReviewFrame']=[203,117.75,42,60]
        plan.pop('polish',None)
        plan['sidePortImplementationNote']='Left/5 and Left/6 paired at 7. Other side mouths inherit the four-high parent, pending neighbor-specific review.'
    save(key+'-plan.json',plan)
save('checks.json',dict(standardToOldOffset=[-dx,-dy],verified=verified,bottomSupportCells=[240,241],
    clearBottomCells=[242,243],approvedBottomRecordsPreserved=count,pit=pit,
    crossroadSpritesInOriginalRelativePositions=len(cross['sprites']),crossroadCollisionOverlaps=0,
    travelSourceSHA256=hashlib.sha256((parent/'travel-native.json').read_bytes()).hexdigest(),
    unityWritten=False,webWritten=False,playTested=False))

# Reassemble by map/sprite identity in the original forest scene so extra
# neighboring rooms and their layers remain visible even inside review frames.
world=read(atlas/'forest-source-geometry.json')
old_rooms={k:read(parent/(k+'-plan.json'))['legacyRoomId'] for k in items}
sprite_ids={s['id'] for room in items.values() for s in room['sprites']}
world['maps']=[m for m in world['maps'] if not any(m['id'].startswith(r+'/') for r in old_rooms.values())]
world['sprites']=[s for s in world['sprites'] if s['id'] not in sprite_ids]
for room in items.values():
    for m in room['maps']:
        if m['id'].startswith('forest/tilemap-'): continue  # Original shared trees already present.
        n=dict(m,cells=[move(c,-dx,-dy) for c in m['cells']])
        world['maps'].append(n)
    world['sprites'] += [move(s,-dx,-dy) for s in room['sprites']]
for s in world['sprites']:
    if 'ReBirthArea' in s['name']: s['enabled']=False
other_solids=[box(c) for m in world['maps'] if m['active'] and m['name']=='Collsion' and
              not any(m['id'].startswith(r+'/') for r in old_rooms.values()) for c in m['cells']]
for p in verified:
    lo,hi=p['oldWorldRange']
    assert not any(overlap(b,[201,lo,205,hi]) for b in other_solids)
assert not any(overlap(b,[167,127.75,176,129.75]) for b in other_solids)
renderer=runpy.run_path(str(atlas/'pixel-renderer.py'))
def render(frame,scale):
    renderer['render'].__globals__['S']=scale
    return renderer['render'](world,frame)
scene=next(s for s in read(atlas/'manifest.json')['scenes'] if s['level']=='forest')
sx,sy,sw,sh=scene['frame']
old=Image.open(atlas/scene['image']).convert('RGB')
def pixel(fr,x,y,s):
    return (round((x-fr[0])*s),round((fr[1]+fr[3]-y)*s))
def old_crop(fr,s):
    x,y,w,h=fr
    return old.crop((*pixel(scene['frame'],x,y+h,20),*pixel(scene['frame'],x+w,y,20))).resize((w*s,h*s),Image.Resampling.NEAREST)

fr=[160,116.75,86,74]
forest=old.copy()
forest.paste(render(fr,20),pixel(scene['frame'],fr[0],fr[1]+fr[3],20))
forest=forest.resize((sw*10,sh*10),Image.Resampling.NEAREST)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
ink='#e5edf1';muted='#b0c1c7';aqua='#72e6db';rose='#ff86a3';gold='#f2cc85';bg='#101820'
def badge(d,x,y,s,sz,color):
    f=font(sz);w=d.textlength(s,font=f)
    d.rounded_rectangle((x-4,y-2,x+w+4,y+sz+5),radius=3,fill=bg)
    d.text((x,y),s,font=f,fill=color)
def bar(img,fr,s,x,lo,hi,color):
    d=ImageDraw.Draw(img);xx,top=pixel(fr,x,hi,s);_,bottom=pixel(fr,x,lo,s)
    d.line((xx,top,xx,bottom),fill=color,width=2)
    for yy in [top,bottom]: d.line((xx-5,yy,xx+5,yy),fill=color,width=3)
d=ImageDraw.Draw(forest)
for room in read(atlas/'manifest.json')['rooms']:
    if room['level']!='forest': continue
    x,y,w,h=room['frame'];u,v=pixel(scene['frame'],x+w/2,y+h/2,10)
    n=room['number'];title=next(r['name'] for r in ledger['rooms'] if r['number']==n)
    badge(d,u-35,v,title,18,aqua if n in (16,9) else muted)
for p in verified: bar(forest,scene['frame'],10,203,*p['oldWorldRange'],aqua)
d.rectangle([pixel(scene['frame'],167,128.75,10),pixel(scene['frame'],176,127.75,10)],outline=rose,width=3)
canvas=Image.new('RGB',(forest.width+32,forest.height+95),bg)
d=ImageDraw.Draw(canvas);d.text((16,8),'森林 18 关　｜　螳螂同行与岔路长段成对候选',font=font(29),fill=ink)
d.text((16,51),'青线为两个 7 格侧口，粉框为原坠落伤害。两关的瓦片和机关均以同一坐标变换放回原图。',font=font(18),fill=muted)
canvas.paste(forest,(16,80));canvas.save(out/'forest-placement.png')
canvas=Image.new('RGB',(1220,865),bg);d=ImageDraw.Draw(canvas)
d.text((20,8),'螳螂同行（左） × 岔路长段（右）　｜　同位置、同比例',font=font(26),fill=ink)
for row,(p,oldrange,base) in enumerate(zip(verified,reversed(seam['both']),[141.75,131.75])):
    fr=[194,base,18,11];scale=32
    before,after=old_crop(fr,scale),render(fr,scale)
    for col,(img,it,tag,color) in enumerate([(before,oldrange,'原版',gold),(after,p['oldWorldRange'],'候选',aqua)]):
        bar(img,fr,scale,203,*it,color)
        x=18+col*608;y=55+row*401
        d.text((x,y),f"{['上口','下口'][row]} · {tag}　{it[1]-it[0]:g} 格　Y {it[0]:g} ～ {it[1]:g}",font=font(19),fill=color)
        canvas.paste(img,(x,y+34))
canvas.save(out/'both-mouths.png')
