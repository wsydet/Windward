"""Local art revision, replayed over forest-red-ports r1."""
from pathlib import Path
import json,hashlib,runpy
from collections import defaultdict
from copy import deepcopy
from math import floor,ceil
from PIL import Image,ImageDraw,ImageFont,ImageChops

out=Path(__file__).resolve().parent
E=out.parent
r1=E/'forest-red-ports-r1-20261107'
def read(p):return json.loads(p.read_text('utf-8-sig'))
def save(p,d):p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n','utf-8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def bounds(c):
    return tuple(fn(v[a] for v in c['vertices']) for fn in (min,max) for a in (0,1))
def shift(c,dx,dy):
    c=deepcopy(c)
    for p in c['vertices']+([c['center']] if 'center' in c else []):p[0]+=dx;p[1]+=dy
    return c
def apply(m,delta):
    by={c['id']:c for c in m['cells']}
    for k in delta['remove']:del by[k]
    by.update({c['id']:c for c in delta['upsert']})
    m['cells']=list(by.values())
plan=read(r1/'candidate.json')
assert sha(r1/'tile-deltas.json')==plan['tileDeltaSha256']
base={}
ids=[12,16,18,19]
path12=E/'dandelionbounce-left-seam-preview-20261106/FlyingMantis-candidate-native.json'
for i in ids:
    if i==12:
        base[i]=read(path12)
        continue
    parent=plan['parents'][str(i)]
    assert sha(E/parent['path'])==parent['sha256']
    obj=read(E/parent['path'])
    if i==16:
        previous=read(E/plan['crossroadParentOverlay']['path'])
        for m in obj['maps']:
            if m['name'] in previous['layers']:
                p=previous['layers'][m['name']];apply(m,dict(remove=p['remove'],upsert=p['add']))
    for p in read(r1/'tile-deltas.json')[str(i)]:
        apply(next(m for m in obj['maps'] if m['id']==p['mapId']),p)
    base[i]=obj
rooms=deepcopy(base)
def layer(i,order):
    return next(m for m in rooms[i]['maps'] if m['order']==order and m['active'] and m['cells'] and 'secret-wall' not in m.get('path',''))
def at(c):
    x,y,_,_=bounds(c);return (round(x,4),round(y,4))
def coord(c):
    if 'id' in c:return c['id']
    return tuple(c['cell'])
def layer_key(m):return m.get('path') or m.get('id')
# A is in saved Unity coordinates. Extend its fully solid top row only up to the
# old hanging pier. Keep the original top exit farther east open.
changes={i:{} for i in ids}
for x in range(139,155):changes[12][x,102.5]=True
for x in range(143,151):changes[12][x,101.5]=False
# B begins descending at the inner end of the left ledge. C's shelf meets the
# existing wooden board at its original height. D continues its west promontory.
floors={16:{'B':{249:155.5,250:155.5,251:154.5,252:153.5},'D':{248:177.5,249:177.5,250:177.5,251:177.5,252:177.5}},
        18:{'C':{257:167.5,258:167.5}},19:{}}
old_heights={16:{'B':156.5,'D':180.5},18:{'C':169.5},19:{}}
for i,ports in floors.items():
    for key,cols in ports.items():
        for x,h in cols.items():
            for k in range(int(old_heights[i][key]-h)):
                changes[i][x,h+k]=False
def cell_at(i,m,ref,x,y):
    l,b,_,_=bounds(ref);v=shift(ref,x-l,y-b)
    if i==12:
        orig=next(c for c in m['cells'] if c.get('center') and 'cell' in c)
        ax,ay=at(orig)
        v['cell']=[orig['cell'][0]+round(x-ax),orig['cell'][1]+round(y-ay),0]
        if 'id' in v:del v['id']
        return v
    known=next(c for c in m['cells'] if 'cell' in c)
    ax,ay=at(known);v['cell']=[known['cell'][0]+round(x-ax),known['cell'][1]+round(y-ay),0]
    v['id']=m['id']+':r2:'+str(x)+','+str(y)
    return v
def standard(c):l,b,r,t=bounds(c);return abs(r-l-1)<.0001 and abs(t-b-1)<.0001
for i in ids:
    m=layer(i,1);cs={at(c):c for c in m['cells']};ref=next(c for c in m['cells'] if standard(c) and (i!=12 or c.get('center')))
    for p,on in changes[i].items():
        if on and p not in cs:cs[p]=cell_at(i,m,ref,*p)
        elif not on:cs.pop(p,None)
    m['cells']=list(cs.values())
frames={r['index']:r for r in plan['frames']}
def active_rects(i):
    return [bounds(c) for c in layer(i,1)['cells']]
solid={i:active_rects(i) for i in ids}
def has(i,x,y):
    return any(l<=x<r and b<=y<t for l,b,r,t in solid[i])
def neighbor(i,x,y):
    if i==12:
        if x<139:return y>=102.5 or y<95.5
        if y>=103.5:return True # continue opaque roof in its own top row
    if i in (16,18,19):
        j=16 if x<255 else (18 if y+frames[i]['translate'][1]<173.5 else 19)
        if j!=i:
            y+=frames[i]['translate'][1]-frames[j]['translate'][1];i=j
    return has(i,x,y)
def mask(i,x,y):
    f=lambda a,b:neighbor(i,x+.5+a,y+.5+b)
    e,n,w,s=[f(a,b) for a,b in [(1,0),(0,1),(-1,0),(0,-1)]]
    return sum(1<<k for k,b in enumerate([e,n,w,s,e and n and f(1,1),n and w and f(-1,1),w and s and f(-1,-1),s and e and f(1,-1)]) if b)
rules=read(E.parents[2]/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/forest1-29.json')
shapes={s['mask']:s['main'] for s in rules['shapes']}
shore={}
for i in ids:
    m=layer(i,0);pal={}
    for c in m['cells']:
        if standard(c) and c['sprite'].startswith(('forest1-29.','shared.forest2_0.')):
            pal[c['sprite'].split('.',1)[1].removesuffix('.p5000_5000')]=c
    used={at(c):c for c in m['cells']}
    work={ (x+dx,y+dy) for x,y in changes[i] for dx in (-1,0,1) for dy in (-1,0,1)}
    for x,y in sorted(work):
        if not (frames[i]['before'][0]<=x<frames[i]['before'][0]+42 and frames[i]['before'][1]<=y<sum(frames[i]['before'][1::2])):continue
        p=(x,y)
        if not has(i,x+.5,y+.5):
            if p in changes[i]:used.pop(p,None)
            continue
        old=used.get(p)
        if old and not standard(old):continue
        k=mask(i,x,y);key=shapes.get(k)
        if key is None and p not in changes[i]:continue
        if k==205:key=['forest2_8','forest2_9','forest2_10','forest2_11'][(int(x)*7+int(y))%4]
        if k==55:key=['forest2_65','forest2_67','forest2_66'][(int(x)//2)%3]
        if key not in pal:
            if old and p not in changes[i]:continue
            raise ValueError((i,p,k,key))
        c=cell_at(i,m,pal[key],x,y)
        if old:
            for field in ('id','cell'):
                if field in old:c[field]=old[field]
        used[p]=c
    m['cells']=list(used.values())
# Native transparent grass strips, small upright shoots and gray hanging moss.
# Snap each to the surface it depicts. Source sprites and their pivots are retained.
palette={}
for i in ids:
    for m in base[i]['maps']:
        if m['order']==100:
            for c in m['cells']:
                if standard(c):palette.setdefault(c['sprite'],c)
def tile(term):return next(c for k,c in palette.items() if term in k)
def decor(i):
    if i==12:return next(m for m in rooms[i]['maps'] if m.get('name')=='Left seam green grass')
    return next(m for m in rooms[i]['maps'] if m.get('name')=={16:'Mouth natural trim',18:'Grass1',19:'Original mouth natural trim'}[i])
# Floor paths in pre-placement coordinates; irregular clumps leave negative space.
paths=[
(16,248,[156.5,155.5,155.5,154.5,153.5,153.5,153.5],{0:40,2:42,5:41}),
(18,255,[153.5,153.5,154.5,155.5],{1:40,3:42}),
(16,248,[170.5,170.5,169.5,168.5,168.5,167.5,167.5],{0:41,2:42,5:40}),
(18,255,[167.5,167.5,167.5,167.5,167.5],{2:42,4:40}),
(16,248,[177.5]*7,{1:42,2:41,5:40}),
(19,255,[178.5,178.5,179.5,180.5],{2:42})]
for i,start,heights,clumps in paths:
    for j,foot in enumerate(heights):
        x=start+j
        assert has(i,x+.5,foot-.03) and not has(i,x+.5,foot+.03),(i,x,foot)
        # Remove the old grass from its old contour, including blades left in midair.
        for m in rooms[i]['maps']:
            if m['order']!=100 or 'wood' in m.get('name','').lower():continue
            m['cells']=[c for c in m['cells'] if not (abs(at(c)[0]-x)<.05 and foot-1.05<=at(c)[1]<foot+3.05)]
        m=decor(i)
        for y,ref in [(foot-1,tile('.original.'+str([1,7,3,5,9,2,4,8][(x+j//2)%8])+'.'))]+([(foot,tile('.forest2_'+str(clumps[j])+'.'))] if j in clumps else []):
            c=cell_at(i,m,ref,x,y);c['id']+=':grass';m['cells'].append(c)
# Low-contrast rear rock below the ceiling, with a different silhouette at
# each mouth. The shared world grid lets one lobe cross a room boundary.
def canopy(order,start,depths,roof,owners):
    grid={(start+j,roof-d) for j,length in enumerate(depths) for d in range(length+1) if length}
    for wx,wy in sorted(grid):
        i=owners(wx)
        x=wx
        y=wy+(1 if i==19 else 0)
        m=layer(i,order)
        if any(at(c)==(x,y) for c in m['cells']):continue
        def inside(dx,dy):return (wx+dx,wy+dy) in grid or wy+dy>roof and (wx+dx,roof) in grid
        e,n,w,s=[inside(a,b) for a,b in [(1,0),(0,1),(-1,0),(0,-1)]]
        bits=sum(1<<k for k,v in enumerate([e,n,w,s,e and n and inside(1,1),w and n and inside(-1,1),w and s and inside(-1,-1),e and s and inside(1,-1)]) if v)
        shape=next((a['shapeId'] for a in pattern if a['mask']==bits),None)
        if shape is None:raise ValueError((wx,wy,bits))
        refs=[c for c in m['cells'] if c['sprite'].endswith('.'+shape+'.p5000_5000') and standard(c)]
        if not refs:
            refs=[c for mp in base[i]['maps'] if mp['order']==order for c in mp['cells'] if c['sprite'].endswith('.'+shape+'.p5000_5000') and standard(c)]
        if not refs and i!=12:
            refs=[c for j in [16,18,19] for mp in base[j]['maps'] if mp['order']==order for c in mp['cells'] if c['sprite'].endswith('.'+shape+'.p5000_5000') and standard(c)]
        if not refs and i==12:
            refs=[c for c in native_palette.get(order,[]) if c['sprite'].endswith('.'+shape+'.p5000_5000') and standard(c)]
        if not refs:raise ValueError((i,shape))
        m['cells'].append(cell_at(i,m,refs[0],x,y))
pattern=[dict(mask=s['mask'],shapeId=s['shapeId'] if 'shapeId' in s else s['id']) for s in rules['shapes']]
native_palette=defaultdict(list)
for name in ('StickerBehind','StandOnMantis','MushroomForest','JumpMushroom'):
    for mp in read(E/'thorn-behind-body-20261106'/(name+'-after.json'))['maps']:
        if mp['order'] in (-298,-299,100):
            native_palette[mp['order']].extend(c for c in mp['cells'] if 'tile' in c)
canopy(-298,140,[1,1,2,3,3,2,2,1,1],102.5,lambda x:12)
canopy(-298,248,[1,1,2,3,4,4,3,2,2,1,1],161.5,lambda x:16 if x<255 else 18)
canopy(-298,250,[1,2,2,3,3,3,2,1,1],175.5,lambda x:16 if x<255 else 18)
canopy(-299,247,[1,1,2,2,3,4,4,3,3,2,1,1],185.5,lambda x:16 if x<255 else 19)
# A uses genuine Unity capture records (cell address, Tile asset and matrix intact).
m=layer(12,100)
for x,y,suffix in [(140,95.5,'forest2_40'),(142,95.5,'forest2_42'),(145,95.5,'forest2_41'),
                     (142,101.5,'forest2_48'),(147,101.5,'forest2_49')]:
    if any(at(c)==(x,y) for c in m['cells']):continue
    ref=next(c for c in m['cells']+native_palette[100] if c['sprite'].endswith('.'+suffix+'.p5000_5000') and standard(c))
    m['cells'].append(cell_at(12,m,ref,x,y))

# These four slices are the tiny white flowers kept on the old mixed wood
# layer. Their bases follow the first terrace along with the moss.
wood=next(m for m in rooms[16]['maps'] if m['name']=='Ground wood decoration')
for j,c in enumerate(wood['cells']):
    x,y=at(c)
    if y==156.5 and 248<=x<=251 and c['sprite'] in ['forest10_'+str(k) for k in range(4)]:
        dy={248:0,249:-1,250:-1,251:-2}[x]
        v=shift(c,0,dy);v['cell'][1]+=dy;wood['cells'][j]=v
# Store the address form used by each parent; replay and validate before drawing.
diffs=[]
for i in ids:
    for orig,new in zip(base[i]['maps'],rooms[i]['maps']):
        if orig==new:continue
        a={coord(c):c for c in orig['cells']};b={coord(c):c for c in new['cells']}
        assert len(a)==len(orig['cells']) and len(b)==len(new['cells']),(i,layer_key(new))
        up=[c for k,c in b.items() if a.get(k)!=c];rm=sorted(a.keys()-b.keys())
        compare=dict(a)
        for k in rm:del compare[k]
        compare.update({coord(c):c for c in up});assert compare==b
        diffs.append(dict(room=i,map=layer_key(new),address='id' if 'id' in new['cells'][0] else 'cell',remove=rm,upsert=up))
    assert rooms[i]['sprites']==base[i]['sprites']
assert base[12]['components']==rooms[12]['components']
receipt=read(r1/'checks.json')['actualPorts']
for code in 'ABCD':
    row=receipt[code]
    for idx,i in enumerate(row['rooms']):
        if i==11:continue # bit-identical parent
        dx,dy=frames[i]['translate'];lo,hi=row['yOpen']
        for dist in (.01,.5,1.01,1.5):
            x=row['x']+(-1 if idx==0 else 1)*dist-dx
            assert has(i,x,lo-dy-.01) and has(i,x,hi-dy+.01)
            assert all(not has(i,x,lo-dy+(k+.5)/4) for k in range(28))
assert all(has(12,x+.5,103) and not has(12,x+.5,102) for x in range(139,151))
assert all(not has(12,x+.5,103) for x in range(166,170))
for i in ids:
    ground=[bounds(c) for c in layer(i,0)['cells']]
    for (x,y),on in changes[i].items():
        assert has(i,x+.5,y+.5)==on==any(l<=x+.5<r and b<=y+.5<t for l,b,r,t in ground)
save(out/'art-and-terrain-delta.json',diffs)
save(out/'candidate.json',dict(status='local-awaiting-review',parent='../'+r1.name+'/candidate.json',parentSHA256=sha(r1/'candidate.json'),
    inheritedTileDeltaSHA256=plan['tileDeltaSha256'],room12Parent=str(path12.relative_to(E)),room12ParentSHA256=sha(path12),
    delta='art-and-terrain-delta.json',deltaSHA256=sha(out/'art-and-terrain-delta.json'),apply='Replay r1 in parent coordinates first, then r2 by stable map and cell address, then apply r1 whole-room placement once.',
    inheritedPorts=receipt,checkedRoofs=dict(A={'savedY':102.5,'flatColumns':[139,151],'topExit':[166,170]},E='unchanged'),
    spritesAndGameplayComponentsUnmoved=True,unityWritten=False,webWritten=False,playTested=False))
# Render the actual saved candidate tile data and paste the pixel difference onto the frozen chapter.
render=runpy.run_path(str(E/'mountain-original-atlas-20261106/pixel-renderer.py'))['render']
render.__globals__['S']=10
before=Image.open(r1/'forest.png').convert('RGB');after=before.copy()
def height(i):return {21:34,22:25}.get(i,frames[i]['before'][3])
xm=floor(min(r['before'][0] for r in frames.values()));xmax=ceil(max(r['before'][0]+42 for r in frames.values()))
yt=ceil(max(r['before'][1]+height(i) for i,r in frames.items()))
def px(x,y):return (before.width-(xmax-xm)*10)//2+round((x-xm)*10),91+round((yt-y)*10)
for i in ids:
    fr=frames[i]['before']; art=render(rooms[i],fr);old=render(base[i],fr)
    rr,gg,bb=ImageChops.difference(art,old).split()
    mask=ImageChops.lighter(ImageChops.lighter(rr,gg),bb).point(lambda n:255 if n else 0)
    x,y,w,h=frames[i]['after'];after.paste(art,px(x,y+h),mask)
after.save(out/'forest.png')
def crop(image,cx,cy,w,h):
    l,t=px(cx-w/2,cy+h/2);return image.crop((l,t,l+w*10,t+h*10))
font=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
paper='#152127';ink='#e5ede5';muted='#afc6ba'
def sheet(name,rows,w,h,scale):
    pw,ph=int(w*10*scale),int(h*10*scale)
    sheet=Image.new('RGB',(2*pw+60,64+len(rows)*(ph+66)),paper);dr=ImageDraw.Draw(sheet)
    for j,label in enumerate(['r1','r2']):dr.text((18+j*(pw+24),12),label,font=font(25,True),fill=ink)
    for k,(label,x,y) in enumerate(rows):
        top=65+k*(ph+66)
        dr.text((18,top),label,font=font(18,True),fill=muted)
        for j,img in enumerate([before,after]):
            im=crop(img,x,y,w,h).resize((pw,ph),Image.Resampling.NEAREST)
            sheet.paste(im,(18+j*(pw+24),top+33))
    sheet.save(out/name)
sheet('a-comparison.png',[('A   左房 11 ／ 右房 12',140.5,98.5)],27,14,2)
sheet('branches.png',[('B   通往 18 下口',254.5,155),('C   通往 18 上口',254.5,169),('D   通往 19 左口',254.5,179)],26,14,1.5)
# Art comparison uses the same black matte on both images outside the two
# room rectangles. Keep the technical overview in its original atlas colors.
def a_view(image,technical=False):
    w,h=27,14;l,t=px(140.5-w/2,98.5+h/2)
    view=image.crop((l,t,l+w*10,t+h*10))
    occupied=Image.new('1',view.size);md=ImageDraw.Draw(occupied)
    for i in (11,12):
        x,y,ww,hh=frames[i]['after'];left,top=px(x,y+hh)
        box=(left-l,top-t,left-l+ww*10-1,top-t+hh*10-1)
        md.rectangle(box,fill=1)
    if technical:
        dd=ImageDraw.Draw(view)
        bx,by=px(138.5,101.5)
        dd.line((bx-l,by-t,bx-l+w*10,by-t),fill='#d4ad80',width=1)
        for py in range(by-t,h*10,5):dd.line((bx-l,py,bx-l,py+1),fill='#a4c4be')
    else:view=Image.composite(view,Image.new('RGB',view.size,'black'),occupied)
    return view.resize((540,280),Image.Resampling.NEAREST)
pic=Image.new('RGB',(1140,360),paper);dr=ImageDraw.Draw(pic)
for j,(im,title) in enumerate([(before,'r1'),(after,'r2')]):
    dr.text((18+564*j,12),title,font=font(24,True),fill=ink);pic.paste(a_view(im),(18+564*j,55))
pic.save(out/'a-art.png')
pic=Image.new('RGB',(1140,367),paper);dr=ImageDraw.Draw(pic)
for j,(im,title) in enumerate([(before,'r1 · 房框与通道'),(after,'r2 · 房框与通道')]):
    dr.text((18+564*j,12),title,font=font(22,True),fill=ink);pic.paste(a_view(im,True),(18+564*j,55))
dr.text((18,337),'金线为 12 房框顶，虚线为两房共边。',font=font(16),fill=muted)
pic.save(out/'a-frame.png')
