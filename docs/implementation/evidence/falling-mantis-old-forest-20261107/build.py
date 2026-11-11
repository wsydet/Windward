"""Offline Falling Mantis candidate in original Mountain forest coordinates."""
from pathlib import Path
from copy import deepcopy
from collections import defaultdict,Counter
import hashlib,json,subprocess,runpy
from PIL import Image,ImageDraw,ImageFont

out=Path(__file__).resolve().parent
root=Path.cwd();evidence=out.parent
atlas=evidence/'mountain-original-atlas-20261106'
approved=evidence/'travel-crossroad-mouth-art-20261107'
rid='forest/608916339'; room_id='wwr-forest-27d45be2ec25626f'
read=lambda f:json.loads(f.read_bytes())
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
def save(name,data):
    (out/name).write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
def box(c):
    v=c['vertices']
    return tuple(f(p[n] for p in v) for f,n in [(min,0),(min,1),(max,0),(max,1)])
def touches(a,b):
    return min(a[2],b[2])-max(a[0],b[0])>1e-5 and min(a[3],b[3])-max(a[1],b[1])>1e-5
def layer(d,n):return next(m for m in d['maps'] if m['name']==n)
def shift(c,x,y):
    q=deepcopy(c)
    for p in q['vertices']:p[0]+=x;p[1]+=y
    return q
for f,h in read(approved/'approval.json')['files'].items():assert sha(approved/f)==h
src=read(atlas/'forest-source-geometry.json')
original=dict(maps=[m for m in src['maps'] if m['id'].startswith(rid+'/')],
              sprites=[s for s in src['sprites'] if s['name'].startswith('LevelChip-Falling Mantis/')])
candidate=deepcopy(original)
cat=read(root/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json')
entries={(g['id'],v['id']):v for g in cat['libraries']+cat['manualGroups'] for v in g['entries']}
quiet={g['id']:next(s['main'] for s in g['shapes'] if s['mask']==255) for g in cat['libraries'] if g.get('shapes')}
textures={}
def tex(path):
    if path not in textures:textures[path]=Image.open(path).convert('RGBA')
    return textures[path]
def signature(p):
    return p.size,p.convert('RGBa').tobytes()
exact=defaultdict(list)
for key,v in entries.items():
    im=tex(v['unitySprite']);x,y,w,h=v['rectBottomLeft']
    exact[signature(im.crop((x,im.height-y-h,x+w,im.height-y)))].append(key)
def bounds_uv(uv):
    return min(p[0] for p in uv),min(p[1] for p in uv),max(p[0] for p in uv),max(p[1] for p in uv)
def matches(c):
    im=tex(c['texture']);l,b,r,t=bounds_uv(c['uv'])
    return exact[signature(im.crop((round(l*im.width),round((1-t)*im.height),round(r*im.width),round((1-b)*im.height))))]
def paint(c,key,keep_uv=True):
    v=entries[key];im=tex(v['unitySprite']);x,y,w,h=v['rectBottomLeft']
    uv=c['uv'];l,b,r,t=bounds_uv(uv)
    norm=[[(u-l)/(r-l),(v-b)/(t-b)] for u,v in uv] if keep_uv else [[0,1],[1,1],[0,0],[1,0]]
    c.update(texture=v['unitySprite'],sprite=v['targetSprite'],candidateGroup=key[0],candidateEntry=key[1],
             candidateAtlasRect=v['rectBottomLeft'],uv=[[(x+u*w)/im.width,(y+z*h)/im.height] for u,z in norm])
def cell_at(x,y,ident):
    return dict(id=ident,cell=[x,y,0],vertices=[[x,y+1,0],[x+1,y+1,0],[x,y,0],[x+1,y,0]],uv=[[0,1],[1,1],[0,0],[1,0]],color=[1,1,1,1])

body='Ground';co='Collsion'
cutboxes=[(200,167.75,203,174.75),(199,167.75,200,173.75)]
removed=[]
for n in [body,co,'Grass1']:
    m=layer(candidate,n); kept=[]
    for c in m['cells']:
        if any(touches(box(c),b) for b in cutboxes):
            if n in (body,co):removed.append([n,c['id'],box(c)])
        else:kept.append(c)
    m['cells']=kept
groups={'Background1':'dark-forest-background-29','Background2':'forest-foliage-29',body:'forest1-29'}
offsets=[(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)]
def group(c,m):return 'forest-rock-29' if Path(c['texture']).name=='froest6 1.png' else groups[m]
requests=[]
for n in groups:
    cells=layer(candidate,n)['cells'];occupied={box(c)[:2] for c in cells}
    for c in cells:
        x,y=box(c)[:2]
        raw=sum(1<<b for b,(i,j) in enumerate(offsets) if (x+i,y+j) in occupied)
        virtual=sum(1<<b for b,(i,j) in enumerate(offsets) if n==body and (x+i<163 or y+j<152.75 or y+j>=175.75 or x+i>=203))
        requests.append(dict(id=c['id'],cell=c['cell'],group=group(c,n),mask=raw,virtual=virtual))
rules=json.loads(subprocess.run(['node',str(out/'select.mjs')],input=json.dumps(requests),capture_output=True,text=True,check=True).stdout)
mapping=[];moss=[]
for m in candidate['maps']:
    for c in m['cells']:
        if m['name']==co:continue
        opts=matches(c);rule=rules.get(c['id']);key=None;reason='source-piece'
        x,y=box(c)[:2];src_name=Path(c['texture']).name;original_sprite=c['sprite']
        if rule:
            g=group(c,m['name'])
            compatible=[k for k in opts if k[0]==g]
            near_port=x>=198 and 166.75<=y<=174.75 and m['name']==body
            if m['name']==body and not near_port and (original_sprite=='forest2_0' or x in (163,202) or src_name in ('froest5.png','froest7.png','forest9.png','froest6 1.png')):
                picks=compatible or opts
                if picks:key=picks[0];reason='preserve-source-continuation-or-material'
            if key is None and not rule.get('terrainUnsupportedMask') and rule['terrainVariant']:
                key=(g,rule['terrainVariant']);reason='automatic-29'
                if m['name'] in ('Background1','Background2') and rule['terrainMask']==255:
                    key=(g,quiet[g]);reason='quiet-background-interior'
            if m['name']==body:
                leafy=next((k for k in opts if k[0]=='forest-moss-bright'),None)
                if leafy:
                    q=deepcopy(c);q['id']+=':moss';paint(q,leafy);moss.append(q)
        if key is None and opts:key=opts[0];reason='exact-source-slice'
        if key:paint(c,key,keep_uv=reason!='automatic-29')
        mapping.append(dict(id=c['id'],source=original_sprite,mode=reason,target=key,
            rule=rule['unityRuleAsset'] if rule and reason=='automatic-29' else None))
    m['order']={'Ground':0,'Tilemap':-50,'Platform':10,'Background1':-298,'Background2':-299,'Grass1':100,'Secret':450}.get(m['name'],m['order'])
candidate['maps'].append(dict(id=rid+'/moss-overlay',name='Moss overlay',order=100,enabled=True,active=True,cells=moss))
def add_art(cells,x,y,g,entry,tag):
    q=cell_at(x,y,tag);paint(q,(g,entry));cells.append(q)
for x,num in [(200,6),(201,2),(202,8)]:
    grass=layer(candidate,'Grass1')['cells']
    grass[:]=[c for c in grass if box(c)[:2]!=(x,166.75)]
    add_art(grass,x,166.75,'forest-grass-overlay-29','forest-grass-overlay-29.original.'+str(num),'mouth-grass-'+str(x))
for x,entry in [(200,'forest2_42'),(202,'forest2_40')]:
    add_art(grass,x,167.75,'forest-moss-fragments',entry,'mouth-blades-'+str(x))

# A separate delta at Crossroad Left/2. Other mouths and the approved parent are immutable.
cross=read(approved/'crossroad-native.json');changes={}
for n in (co,body,'Grass','Mouth natural trim'):
    m=layer(cross,n);old=m['cells'];del_ids=[];added=[]
    zone=(213,175.5,215,185.5)
    for c in old:
        if touches(box(c),zone):
            a,b,A,B=box(c)
            assert a>=zone[0] and A<=zone[2] and b>=zone[1] and B<=zone[3],(n,box(c))
            del_ids.append(c['id'])
    if n in (body,co):
        for x in (213,214):
            for y,entry in [(175.5,'forest2_52' if x==214 else 'forest2_0'),(176.5,'forest2_4' if x==214 else 'forest2_8'),(184.5,'froest5_'+str(x%6))]:
                q=cell_at(x,y,'falling-pair-'+n+f'-{x}-{y}')
                if n==body:paint(q,('forest-body-specials' if entry.startswith('froest5') else 'forest1-29',entry))
                else:
                    q=dict(old[0],**{k:q[k] for k in ('id','cell','vertices')})
                added.append(q)
    if n=='Mouth natural trim':
        for x,i in [(213,7),(214,5)]:add_art(added,x,176.5,'forest-grass-overlay-29',f'forest-grass-overlay-29.original.{i}',f'falling-cross-grass-{x}')
    changes[n]=dict(remove=del_ids,add=added)
    m['cells']=[c for c in old if c['id'] not in del_ids]+added
save('crossroad-left2-delta.json',dict(baseHash=sha(approved/'crossroad-native.json'),coordinateSpace='authoring',layers=changes))

def rects(d,n):return [box(c) for c in layer(d,n)['cells']]
def check_open(d,floor,x0,x1):
    solids=rects(d,co)
    assert not any(touches(b,[x0,floor,x1,floor+7]) for b in solids)
    for x in [x0+.01,(x0+x1)/2,x1-.01]:
        assert any(a<=x<A and Y==floor for a,b,A,Y in solids)
        assert any(a<=x<A and b==floor+7 for a,b,A,Y in solids)
check_open(candidate,167.75,200,203)
check_open(cross,177.5,213,215)
assert sorted(rects(candidate,body))==sorted(rects(candidate,co))
assert candidate['sprites']==original['sprites']
for name in ('Platform','Tilemap'):
    assert [(c['id'],box(c)) for c in layer(candidate,name)['cells']]==[(c['id'],box(c)) for c in layer(original,name)['cells']]
data=root/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'
formal=root/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest'
refs={n:[v for v in read(data/(n+'.json'))['items'] if v.get('roomId')==room_id] for n in ('mechanisms','pickups')}
objects=[v for v in read(root/'Migration/Mountain/room-reconstruction-catalog.json')['objects'] if v.get('roomId')==rid]
hazard_prefixes={s['id'].split('/sprite-')[0] for s in original['sprites'] if '/Danger' in s['name']}
hazards=[h for h in read(root/'Migration/Mountain/s4-formal-assembly-plan.json')['hazards'] if h['id'].split('/danger-')[0] in hazard_prefixes]
assert len(hazards)==4 and all(h['isTrigger'] and h['enabled'] and h['activeInHierarchy'] for h in hazards)
for h in hazards:
    a,b=h['worldAabb']['min'],h['worldAabb']['max']
    assert not any(touches((a['x'],a['y'],b['x'],b['y']),zone) for zone in cutboxes)
# V6 side slots repeat in blocks of three across each 24-unit module.
for frame_y,height,slot in [(151.75,48,3),(117.75,72,2)]:
    top=frame_y+height-1-(slot//3)*24-(slot%3)*7
    assert [top-7,top]==[167.75,174.75]
save('object-references.json',dict(old=objects,damage=hazards,current=refs))
save('candidate-native.json',candidate);save('mapping.json',mapping)
save('plan.json',dict(status='local-review',worldSpace='Mountain forest',roomId=room_id,sourceId=rid,
    standardCandidateOffset=[10,9.75],oldWorldPhysicalMouth=[203,167.75,174.75],rightMouth='Right/3',
    proposedFrameOldWorld=[161,151.75,42,48],crossroadMouth='Left/2',directPairIsOldRouteOnly=True,
    formalGraphVia='wwr-authored-791102882cbb4a18b2ebbe42552b6f03',removed=removed,
    parentHashes={str(p.relative_to(root)):sha(p) for p in [atlas/'forest-source-geometry.json',formal/'FallingMantis.asset',formal/'FallingMantis_Content.unity',formal/'Forest_Graph.asset',approved/'approval.json']},
    collisionBefore=len(rects(original,co)),collisionAfter=len(rects(candidate,co)),damageTriggers=len(hazards),
    materials=Counter(r['mode'] for r in mapping),unityWritten=False,webWritten=False,playTested=False))

# Images are assembled from the actual candidates on both sides, retaining old shared scenery.
frame=[161,151.75,44,25]
context_box=(159,150,215,179)
filtercells=lambda cells:[c for c in cells if touches(box(c),context_box)]
own_ids={s['id'] for s in original['sprites']}
cross_ids={s['id'] for s in cross['sprites']}
world=dict(maps=[],sprites=[])
for m in src['maps']:
    if not m['id'].startswith((rid+'/','forest/1658144489/')):
        world['maps'].append(dict(m,cells=filtercells(m['cells'])))
world['maps']+=candidate['maps']
world['sprites']=[s for s in filtercells(src['sprites']) if s['id'] not in own_ids|cross_ids]+candidate['sprites']
for m in cross['maps']:
    if not m['id'].startswith('forest/tilemap-'):
        world['maps'].append(dict(m,cells=filtercells([shift(c,-10,-9.75) for c in m['cells']])))
world['sprites']+=filtercells([shift(s,-10,-9.75) for s in cross['sprites']])
world['sprites']=[s for s in world['sprites'] if 'ReBirthArea' not in s['name']]
renderer=runpy.run_path(str(atlas/'pixel-renderer.py'))['render']
renderer.__globals__['S']=20
scene=next(s for s in read(atlas/'manifest.json')['scenes'] if s['level']=='forest')
sx,sy,sw,sh=scene['frame'];old=Image.open(atlas/scene['image']).convert('RGB')
def orig(fr):
    x,y,w,h=fr;i=round((x-sx)*20);j=round((sy+sh-y-h)*20);return old.crop((i,j,i+w*20,j+h*20))
def pair(fr,title,filename,scale,caption):
    ims=[orig(fr),renderer(world,fr)];ims=[im.resize((fr[2]*scale,fr[3]*scale),Image.Resampling.NEAREST) for im in ims]
    w,h=ims[0].size;c=Image.new('RGB',(2*w+48,h+122),'#111a21');g=ImageDraw.Draw(c)
    font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
    g.text((16,8),title,font=font(25),fill='#e5edee')
    for i,im in enumerate(ims):
        x=16+i*(w+16);g.text((x,48),['Mountain 原场景','本地候选'][i],font=font(17),fill=['#a9babf','#b9dfb3'][i]);c.paste(im,(x,76))
    g.text((16,84+h),caption,font=font(16),fill='#b2c2c6');c.save(out/filename)
pair(frame,'下落的螳螂 · 同坐标整关对照','comparison.png',20,'右侧为原来唯一的通道；蘑菇、螳螂、三株蒲公英和下方贴纸均按老图坐标绘制。')
pair([195,163.75,16,13],'右口 · 下落的螳螂（左）与岔路长段（右）','right-mouth.png',30,'踏面 Y=167.75。上沿从 171.75 抬至 174.75，两侧共边 X=203。')

# Back-place just this room and the two-column neighbor patch on the approved
# forest overview, leaving all previously reviewed regions outside the patch intact.
overview=Image.open(approved/'forest-placement.png').convert('RGB')
for rect in ([163,152.75,40,23],[203,165.75,2,10]):
    x,y,w,h=rect
    img=renderer(world,rect).resize((w*10,h*10),Image.Resampling.NEAREST)
    overview.paste(img,(16+round((x-sx)*10),80+round((sy+sh-y-h)*10)))
pen=ImageDraw.Draw(overview);cx=16+round((203-sx)*10)
yt=80+round((sy+sh-174.75)*10);yb=yt+70
pen.line((cx,yt,cx,yb),fill='#ffd788',width=3)
for yy in [yt,yb]:pen.line((cx-5,yy,cx+5,yy),fill='#ffd788',width=3)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
lx=16+round((178-sx)*10);ly=80+round((sy+sh-165)*10)
pen.rectangle((lx-4,ly-2,lx+99,ly+23),fill='#101820')
pen.text((lx,ly),'下落的螳螂',font=font(18),fill='#ffd788')
pen.rectangle((0,0,overview.width,76),fill='#101820')
pen.text((16,8),'森林 18 关　｜　下落的螳螂',font=font(29),fill='#e5edee')
pen.text((16,48),'金线标出原右口与岔路的本地配对提案，青线标出此前已确认的螳螂同行侧口。',font=font(18),fill='#b2c2c6')
overview.save(out/'forest-placement.png')
