from copy import deepcopy
from pathlib import Path
import hashlib
import json
import re
import runpy
from PIL import Image, ImageDraw, ImageFont, ImageChops

out=Path(__file__).resolve().parent
e=out.parent
root=e.parents[2]
r4=e/'jumpmushroom-pillar-seam-r4-20261107'
saved=e/'thorn-behind-body-20261106'
atlas=e/'adapted-world-atlas-20261107'
def read(p): return json.loads(p.read_text('utf-8-sig'))
def put(p,v): p.write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def load_prefix(p,stop):
    text=p.read_text('utf-8-sig')
    assert text.count(stop)==1
    context={'__file__':str(p)}
    exec(compile(text[:text.index(stop)],str(p),'exec'),context)
    return context
def font(n,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)

# Reconstruct the approved adjoining art without rerunning either evidence writer.
for k,v in read(r4/'approval.json')['files'].items():assert sha(r4/k)==v
shared=load_prefix(r4/'build.py','after=render(scene,frame)')
render=shared['render']; eight=shared['room8']
seven=render(shared['scene'],shared['frame'])
assert ImageChops.difference(seven,Image.open(r4/'room.png').convert('RGB')).getbbox() is None
nine=read(saved/'StandOnMantis-after.json')
original=deepcopy(nine)
frame9=[54.5,50.375,42,24]
before9=render(nine,frame9)
assert ImageChops.difference(before9,Image.open(saved/'StandOnMantis-after.png').convert('RGB')).getbbox() is None
def getmap(n):return next(m for m in nine['maps'] if m['path'].endswith('tilemap-'+n+'/Tiles'))
body=getmap('9201271789905852344');collision=getmap('6271823670962273789')
grass=getmap('6514720500152962715');platform=getmap('6271823671007955331')
def key(c):return (round(c['center'][0]-55),round(c['center'][1]-50.875))
def indexed(m):return {key(c):c for c in m['cells']}
def place(c,p):
    c=deepcopy(c);cx,cy=key(c); dx=p[0]-cx;dy=p[1]-cy
    for v in [c['cell'],c['center'],*c['vertices']]:v[0]+=dx;v[1]+=dy
    return c
deltas=[]
def edit(m,edits):
    old=indexed(m);new=old.copy()
    for p,donor in edits.items():
        if donor is None:new.pop(p,None)
        else:new[p]=place(old[donor],p)
    m['cells']=list(new.values())
    deltas.append(dict(path=m['path'],removeLocal=[p for p in old if p not in new],upsert=[c for p,c in new.items() if old.get(p)!=c]))
edits={}
for y in range(4):
    for x in [3,4]:edits[x,y]=None
    edits[2,y]=(2,4)
for y in range(3):
    for x in [7,8,9]:
        edits[x,y]=(9,y) if x==7 else (10+(x-8),y)
edit(body,edits);edit(collision,edits)
decor_edits={p:None for p in indexed(grass) if p[0] in [2,3,4] and 2<=p[1]<=4}
for y in [2,3]:
    for x in [7,8]:decor_edits[x,y]=(x+2,y)
edit(grass,decor_edits)
edit(platform,{(7,2):None,(8,2):None,(5,2):(7,2),(6,2):(8,2)})
assert set(indexed(body))==set(indexed(collision))
for y in range(48-2,48):
    ground8=next(m for m in eight['maps'] if m['path'].endswith('4419733978450928016/Tiles'))
    occupied={(round(c['center'][0]-63.5),round(c['center'][1]+1.5)) for c in ground8['cells']}
    assert [x for x in range(42) if (x,y) not in occupied]==[3,4,5,6,27,28,29,30]
assert [x for x in range(42) if (x,0) not in indexed(collision)]==[3,4,5,6,27,28,29,30]
for y in range(3):
    assert all((x,y) not in indexed(collision) for x in [3,4,5,6,27,28,29,30])
# Verify the active scene bodies, not disabled source objects retained in the native dump.
formal=root/nine['scene']
active={}
for block in formal.read_text('utf-8-sig').split('--- !u!1 &')[1:]:
    obj=block.split('--- !u!')[0];name=re.search(r'  m_Name: (.+)',obj)
    if name:active[name[1]]=bool(int(re.search(r'm_IsActive: (.)',obj)[1]))
components={}
for c in nine['components']:components.setdefault(c['path'],{})[c['type'].split('.')[-1]]=c
boards=[]
for x,y,spawn,dx in [(7,2,'-14,-10',-2),(8,2,'-13,-10',-2),(27,0,'5,-11',0),(28,0,'6,-11',0)]:
    path=platform['path'].rsplit('/',1)[0]+'/spawn-'+spawn+',0'
    group=components[path]; assert active[path]
    tr=group['Transform'];trdata=json.loads(tr['json'])['Transform']
    pos=trdata['m_LocalPosition']
    assert (pos['x'],pos['y'])==(55+x,50.875+y)
    collider=group['BoxCollider2D'];effector=group['PlatformEffector2D']
    cd=json.loads(collider['json'])['BoxCollider2D']
    ed=json.loads(effector['json'])['PlatformEffector2D']
    assert cd['m_Enabled'] and ed['m_Enabled'] and ed['m_UseOneWay'] and cd['m_Size']['x']==1
    assert (x+dx,y) in indexed(platform)
    boards.append(dict(path=path,transform=tr['id'],collider=collider['id'],effector=effector['id'],
                       roomLocalDelta=[dx,0],targetWorldCenter=[pos['x']+dx,pos['y']+3.125],colliderSize=cd['m_Size'],colliderOffset=cd['m_Offset']))
assert [x for x in range(3,7) if (x,2) not in indexed(platform)]==[3,4]
assert [x for x in range(27,31) if (x,0) not in indexed(platform)]==[29,30]
# Continue the dim recess below the left landing behind the existing foliage.
# The same sorted backing is used on both sides and stays behind the secret visual.
def backing(room,refmap,origin,cells):
    m=deepcopy(refmap)
    m.update(path=refmap['path']+'/CandidateLeftRecess',fileId=None,order=-320,cells=[])
    palette=shared['rock8']
    reference=refmap['cells'][0]
    for (x,y),name in cells.items():
        c=deepcopy(shared['variant'](palette,name))
        wx,wy=origin[0]+x+.5,origin[1]+y+.5
        dx,dy=wx-c['center'][0],wy-c['center'][1]
        for v in [c['center'],*c['vertices']]:v[0]+=dx;v[1]+=dy
        c['cell']=[round(reference['cell'][0]+wx-reference['center'][0]),round(reference['cell'][1]+wy-reference['center'][1]),0]
        m['cells'].append(c)
    room['maps'].append(m)
    return m
shadow9=backing(nine,next(m for m in nine['maps'] if 'canonical_dark-forest-background' in m['path']),frame9,{(x,y):'interior' for x in range(3,7) for y in range(2)})
depth=[6,5,4,3]
shadow8=backing(eight,shared['rock8'],[63,-2],{(3+i,47-row):('outer-bottom-right' if row==d-1 else 'interior') for i,d in enumerate(depth) for row in range(d)})
img8=render(eight,[63,-2,42,48]);img8.save(out/'MushroomForest.png')
eight_open=deepcopy(eight)
secret=next(m for m in eight_open['maps'] if 'secret-wall-4005236258291771489/OriginalSecretVisual' in m['path'])
secret['enabled']=False
open8=render(eight_open,[63,-2,42,48])
img9=render(nine,frame9);img9.save(out/'StandOnMantis.png')
assert ImageChops.difference(img9.crop((210,0,840,480)),before9.crop((210,0,840,480))) .getbbox() is None
assert nine['sprites']==original['sprites']
geometry=load_prefix(e/'forest-06-09-seam-r2-20261107/build.py','# The underlying pictures')
frames=geometry['frames']
assert frames[8][1]+48==frames[9][1]==53.5 and frames[8][0]==frames[9][0]==54.5
put(out/'candidate.json',dict(status='local-awaiting-review',approved07=sha(r4/'approval.json'),frames05to10=frames,
    sources={n:sha(saved/(n+'-after.json')) for n in ('JumpMushroom','MushroomForest','StandOnMantis')},
    originalSceneSha256=sha(formal),room08='07 r4 paired background changes; original left secret trigger and both top mouths retained',
    backgroundAdditions={'08':shadow8,'09':shadow9},room09MapDeltasInSavedFrame=deltas,platformInstances=boards,portPairs=[
        dict(fromKey='08 Top/0',toKey='09 Bottom/0',worldX=[57.5,61.5],worldY=53.5,freeX=[57.5,59.5]),
        dict(fromKey='08 Top/3',toKey='09 Bottom/3',worldX=[81.5,85.5],worldY=53.5,freeX=[83.5,85.5])],
    note='Apply room-local edits before room translation. Room 09 rigid delta (0,+3.125) applies to all room contents. Preserve both Effector settings, identities and trigger. Left plate sits two rows above seam. Graph keys and spawn recovery to update only on batch adoption.',playTested=False))
dark='#121b21';ink='#ecf1e7';muted='#bac9bf';accent='#9ad2b0'
def precrop(top,bottom,center):
    px=center*20
    # Include a slice outside the left frame as neutral atlas background.
    im=Image.new('RGB',(300,300),dark);l=max(0,px-150);r=min(840,px+150)
    im.paste(top.crop((l,320,r,480)),(l-px+150,0))
    im.paste(bottom.crop((l,0,r,140)),(l-px+150,160))
    return im
sheet=Image.new('RGB',(1052,490),dark);draw=ImageDraw.Draw(sheet)
draw.text((22,10),'08 蘑菇森林   /   09 螳螂承载',font=font(28,True),fill=ink)
for i,(title,sub,pic) in enumerate([
    ('左井 · 隐藏墙遮住','09 左底口对齐 08 原隐藏井',precrop(img9,img8,5)),
    ('左井 · 消隐后','右侧两格承接，左侧两格回落',precrop(img9,open8,5)),
    ('右井 · 常规入口','左侧两格承接，右侧两格回落',precrop(img9,img8,29))]):
    x=26+i*344
    draw.text((x,73),title,font=font(21,True),fill=ink);sheet.paste(pic,(x,114))
    for xx in (x-5,x+300):draw.line((xx,274,xx+4,274),fill=accent,width=2)
    draw.text((x,432),sub,font=font(16),fill=muted)
sheet.save(out/'mouths.png')

catalog=load_prefix(atlas/'build.py','W=4270')
allrooms=catalog['rooms']
for i,(x,y,w,h) in frames.items():
    allrooms[i-1]['frame']=[x,y,w,h]
for i,p in [(7,r4/'room.png'),(8,out/'MushroomForest.png'),(9,out/'StandOnMantis.png')]:
    allrooms[i-1]['path']=p
def board(rows,title,scale,path):
    catalog['rasterize'].__globals__['S']=scale
    catalog['render'].__globals__['S']=scale
    pic=catalog['rasterize'](rows,1)
    W=max(1052,pic.width+64);H=pic.height+126+64*((len(rows)+5)//6)
    result=Image.new('RGB',(W,H),dark);d=ImageDraw.Draw(result)
    d.text((30,17),title,font=font(32,True),fill=ink);result.paste(pic,((W-pic.width)//2,91))
    for j,r in enumerate(rows):
        x=30+(j%6)*((W-60)//6);y=pic.height+110+(j//6)*64
        d.text((x,y),f"{allrooms.index(r)+1:02}  {r['title']}",font=font(20),fill=muted)
    result.save(path)
board(allrooms[4:10],'森林前段   /   从森林入口到反向弹射',10,out/'route.png')
board(allrooms[4:22],'森林   /   18 关相对位置',10,out/'forest.png')
