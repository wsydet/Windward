"""Reconstruct a single sheet of old scene worlds and audit their touching collision boundaries."""
from pathlib import Path
from itertools import combinations
import json, re, hashlib
from PIL import Image, ImageDraw, ImageFont

ROOT=Path.cwd()
OUT=Path(__file__).resolve().parent
ATLAS=OUT.parent/'mountain-original-atlas-20261106'
MIG=ROOT/'Migration/Mountain'
get=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def save(name,value):
    (OUT/name).write_text(json.dumps(value,ensure_ascii=False,indent=2),encoding='utf-8')
def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()
def rect(v):
    return [v['min']['x'],v['min']['y'],v['max']['x'],v['max']['y']]
def segments(values):
    result=[]
    for a,b in sorted(values):
        if result and a<=result[-1][1]:
            result[-1][1]=max(b,result[-1][1])
        else: result.append([a,b])
    return result
def gaps(a,b,blocked):
    available=[]
    for l,h in segments(blocked):
        if h<=a or l>=b:continue
        if l>a:available.append([a,l])
        a=max(a,h)
    if b>a:available.append([a,b])
    return available
manifest=get(ATLAS/'manifest.json')
old=Path(manifest['sourceRoot'])
scene_sha={v['path']:v['sha256'].lower() for v in manifest['sceneInventory'] if v.get('inMainAtlas') and 'sha256' in v}
assert len(scene_sha)==3 and all(sha(old/p)==h for p,h in scene_sha.items())
catalog=get(MIG/'room-reconstruction-catalog.json')
physics=get(MIG/'s4-formal-assembly-plan.json')
rooms={v['id']:dict(v) for v in manifest['rooms']}
nums={r['number']:r for r in rooms.values()}
names={7:'森林入口',9:'岔路长段',12:'孤独的贴纸',16:'螳螂同行',18:'森林尽头',20:'蒲公英接力'}
for i,n in names.items():nums[i]['title']=n
solids={}
raw_refs={}
for r in catalog['rooms']:
    if r['id'] not in rooms:continue
    current=rooms[r['id']]
    current['bounds']=rect(r['solidGridEnvelope'])
    current['origin']=[r['sourceRoot']['position'][a] for a in 'xy']
    boxes=[]
    for m in r['maps']:
        if not m['activeTerrainCandidate']:continue
        p=ROOT/m['path']
        assert sha(p)==m['sha256']
        raw_refs[m['path']]=m['sha256']
        for c in get(p)['cells']:
            q=c['worldGridQuad'];xs=[v['x'] for v in q];ys=[v['y'] for v in q]
            boxes.append([min(xs),min(ys),max(xs),max(ys)])
    solids[current['number']]=boxes

def edge(r,side):
    b=r['bounds'];axis=0 if side in ('left','right') else 1
    plane=b[axis+(2 if side in ('right','top') else 0)]
    tang=1-axis
    blocked=[(c[tang],c[tang+2]) for c in solids[r['number']] if abs(c[axis+(2 if side in ('right','top') else 0)]-plane)<.00001]
    return plane,gaps(b[tang],b[tang+2],blocked)
edges={n:{side:edge(r,side) for side in ('left','right','top','bottom')} for n,r in nums.items()}
shared=[]
for first,second in combinations(rooms.values(),2):
    if first['level']!=second['level']:continue
    for a,b in [(first,second),(second,first)]:
        for s,t in [('right','left'),('top','bottom')]:
            p,ar=edges[a['number']][s];q,br=edges[b['number']][t]
            if abs(p-q)>1e-5:continue
            axis=1 if s=='right' else 0
            lo=max(a['bounds'][axis],b['bounds'][axis]);hi=min(a['bounds'][axis+2],b['bounds'][axis+2])
            if hi<=lo:continue
            both=[[max(x,u),min(y,v)] for x,y in ar for u,v in br if min(y,v)>max(x,u)]
            shared.append(dict(level=a['level'],a=a['number'],b=b['number'],sideA=s,sideB=t,plane=p,commonEdge=[lo,hi],
                               openA=[[max(x,lo),min(y,hi)] for x,y in ar if y>lo and x<hi],
                               openB=[[max(x,lo),min(y,hi)] for x,y in br if y>lo and x<hi],both=both))
# Match only identities/directions from the current graph. It never supplies image placement.
asset_root=ROOT/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031'
lookup={}
for f in asset_root.rglob('*.asset'):
    text=f.read_text(encoding='utf-8-sig')
    key=re.search(r'(?m)^  _roomId: (\S+)',text);camera=re.search(r'(?m)^  _sourceCameraKey: (\S+)',text)
    if key and camera:
        rid='/'.join(camera[1].split('/')[:2])
        if rid in rooms and key[1].startswith('wwr-'+rooms[rid]['level']+'-'):lookup[key[1]]=rooms[rid]['number']
graph=[]
def direction(port):
    key=port.lower()
    for word,cardinal in [('left','west'),('right','east'),('top','north'),('bottom','south')]:
        if word in re.split(r'[-/]',key) or cardinal in re.split(r'[-/]',key):return word
    return None
for stage in manifest['scenes']:
    name=stage['level'].title()
    graphtext=(asset_root/name/(name+'_Graph.asset')).read_text(encoding='utf-8-sig')
    for a,ap,b,bp in re.findall(r'- fromRoom: (\S+)\s+fromPort: (\S+)\s+toRoom: (\S+)\s+toPort: (\S+)',graphtext):
        n,m=lookup.get(a),lookup.get(b)
        matches=[j for j in shared if (j['a'],j['b'],j['sideA'],j['sideB']) in [(n,m,direction(ap),direction(bp)),(m,n,direction(bp),direction(ap))]]
        graph.append(dict(level=stage['level'],fromId=a,fromNumber=n,fromPort=ap,toId=b,toNumber=m,toPort=bp,
                          oldSharedIntervals=[v for j in matches for v in j['both']],status='shared boundary measured' if matches and any(j['both'] for j in matches) else 'separate review'))
        for j in matches:j['graphPairExists']=True

haz=next(h for h in physics['hazards'] if h['id']=='forest/1706781410/danger-9159914072777334422')
pit_plane,pit_open=edges[16]['bottom'];assert pit_open==[[167,176]] and pit_plane==128.75
hbox=rect(haz['worldAabb'])
assert haz['activeInHierarchy'] and haz['enabled'] and haz['isTrigger'] and abs(hbox[0]-167)<.001 and abs(hbox[2]-176)<.001 and abs(hbox[3]-pit_plane)<.001
assert not any(j['both'] and ((j['a']==16 and j['sideA']=='bottom') or (j['b']==16 and j['sideB']=='bottom')) for j in shared)
below=sorted([(r['bounds'][3],r['number']) for r in rooms.values() if r['level']=='forest' and r['bounds'][3]<pit_plane and r['bounds'][0]<176 and r['bounds'][2]>167],reverse=True)
nearest=below[0]
focus=next(j for j in shared if j['a']==16 and j['b']==9)
assert focus['both']==[[133.75,137.75],[144.75,147.75]]
save('old-seams.json',dict(originalScenes=scene_sha,collisionSources=raw_refs,rooms=[dict(number=n,roomId=r['id'],name=r['title'],scene=r['level'],oldOrigin=r['origin'],solidAABB=r['bounds'],edges=edges[n]) for n,r in nums.items()],
                           touchingEdges=shared,currentGraphCrossCheck=graph,pit=dict(hazardId=haz['id'],bounds=hbox,nextLowerRoom=nearest[1],distanceToNextRoom=pit_plane-nearest[0],solidBottom=pit_plane)))

font=lambda size:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',size)
back='#101820';ink='#e0ebed';muted='#b2c3ca';side='#77dcdf';long='#ffcf78';danger='#ff7891'
scene_names={'forest':'森林','prologue':'序章','summit':'山顶'}
def context(level,scale,frame=None):
    scene=next(s for s in manifest['scenes'] if s['level']==level)
    x,y,w,h=scene['frame'];frame=frame or scene['frame'];fx,fy,fw,fh=frame
    with Image.open(ATLAS/scene['image']) as src:
        assert src.size==(w*20,h*20)
        region=(round((fx-x)*20),round((y+h-fy-fh)*20),round((fx+fw-x)*20),round((y+h-fy)*20))
        im=src.crop(region).resize((round(fw*scale),round(fh*scale)),Image.Resampling.NEAREST)
    return im,lambda a,b: (round((a-fx)*scale),round((fy+fh-b)*scale))
def text_badge(g,xy,label,size,fg=ink):
    f=font(size);x,y=xy;w=round(g.textlength(label,font=f))
    g.rounded_rectangle((x-3,y-2,x+w+4,y+size+6),radius=3,fill='#14222c')
    g.text((x,y),label,font=f,fill=fg)
def mark_range(g,xy,s,p,span,color,width):
    coords=(xy(p,span[0]),xy(p,span[1])) if s=='right' else (xy(span[0],p),xy(span[1],p))
    g.line(coords,fill=color,width=width)
    for x,y in coords:
        dx,dy=(4,0) if s=='right' else (0,4)
        g.line([(x-dx,y-dy),(x+dx,y+dy)],fill=color,width=max(2,width//2))
def scene_image(lv,s):
    im,xy=context(lv,s);g=ImageDraw.Draw(im)
    for r in rooms.values():
        if r['level']!=lv:continue
        x,y,w,h=r['frame'];xx,yy=xy(x+w/2,y+h/2)
        title=f"{r['number']:02d}  {r['title']}"
        width=g.textlength(title,font=font(18))
        text_badge(g,(int(xx-width/2),yy-10),title,18)
    for j in shared:
        if j['level']!=lv:continue
        for span in j['both']:
            mark_range(g,xy,j['sideA'],j['plane'],span,side if j['sideA']=='right' else long,4)
    if lv=='forest':
        g.rectangle([xy(hbox[0],hbox[3]),xy(hbox[2],hbox[1])],outline=danger,width=4)
    return im

scale=10;panels=[(s,scene_image(s['level'],scale)) for s in manifest['scenes']]
width=max(im.width for s,im in panels)+60
height=sum(im.height+76 for s,im in panels)+100
sheet=Image.new('RGB',(width,height),back);g=ImageDraw.Draw(sheet)
g.text((28,12),'Mountain 原场景拼接总图　·　32 关',font=font(37),fill=ink)
g.text((30,65),'同一比例尺，每格 10 像素。青线为左右共边净空，金线为上下共边净空，红框为螳螂同行左下坠落伤害。',font=font(20),fill=muted)
y=108
for scene,pic in panels:
    g.text((30,y),f"{scene_names[scene['level']]}　{scene['roomCount']} 关　｜　独立场景坐标",font=font(24),fill=ink)
    y+=40;sheet.paste(pic,(30,y));y+=pic.height+36
sheet.save(OUT/'all-32-old-worlds.png')
forest=next(im for s,im in panels if s['level']=='forest')
forest.save(OUT/'forest-all-18.png')
fr=[151,110.75,94,68];s=16
im,xy=context('forest',s,fr);g=ImageDraw.Draw(im)
for j in shared:
    if j['level']=='forest':
        for interval in j['both']:
            mark_range(g,xy,j['sideA'],j['plane'],interval,side if j['sideA']=='right' else long,4)
for n,px,py in [(16,175,149),(9,215,145),(14,168,171),(12,152,115)]:
    text_badge(g,xy(px,py),nums[n]['title'],21)
g.rectangle([xy(hbox[0],hbox[3]),xy(hbox[2],hbox[1])],outline=danger,width=4)
g.line([xy(171.5,127.75),xy(171.5,118)],fill=danger,width=2)
text_badge(g,xy(172.4,124.5),'下方伤害带',18,danger)
for label,yy in [('上口共同净高 3 格',146.0),('下口共同净高 4 格',135.3)]:
    text_badge(g,xy(204,yy),label,17,side)
sheet=Image.new('RGB',(im.width+32,im.height+102),back);g=ImageDraw.Draw(sheet)
g.text((16,8),'螳螂同行　·　按原世界坐标看四周',font=font(28),fill=ink);sheet.paste(im,(16,50))
g.text((16,im.height+60),'红框覆盖左下九格缺口下沿。再往下才到孤独的贴纸，两关主体碰撞边界相距 11 格。',font=font(19),fill=muted)
sheet.save(OUT/'travel-original-neighbors.png')

# Compare each candidate anchor in its own source coordinate system.
pair=OUT.parent/'travel-crossroad-seven-20261107'
projected=[]
for filename,side_name in [('travel-plan.json','Right'),('crossroad-plan.json','Left')]:
    plan=get(pair/filename);dx,dy=plan['rigidTransformFromMountain']
    ports=[p for p in plan['ports'] if p.get('slotHeight')==7 and p['key'].startswith(side_name+'/')]
    projected.append(sorted([(p['anchor'][0]-dx,[v-dy for v in p['range']]) for p in ports],key=lambda v:v[1][0]))
canvas=Image.new('RGB',(1300,540),back);d=ImageDraw.Draw(canvas)
d.text((20,10),'同一对侧口放回老图　｜　上下两口共用同一条接缝',font=font(25),fill=ink)
for col,(label,rows,color) in enumerate([
        ('原版两侧共同净空',[(focus['plane'],p) for p in focus['both']],side),
        ('上一版螳螂同行回投',projected[0],long),
        ('上一版岔路长段回投',projected[1],'#fd9abc')]):
    pic,coords=context('forest',18,[192,131.75,22,21]);draw=ImageDraw.Draw(pic)
    px,_=coords(focus['plane'],131.75);draw.line((px,0,px,pic.height),fill='#8b9a9e',width=1)
    for p,it in rows:mark_range(draw,coords,'right',p,it,color,5)
    x=18+col*430;canvas.paste(pic,(x,92));d.text((x,58),label,font=font(20),fill=color)
    d.text((x,480),f"X = {rows[0][0]:g}　下口 {rows[0][1][1]-rows[0][1][0]:g} 格　上口 {rows[1][1][1]-rows[1][1][0]:g} 格",font=font(18),fill=color)
d.text((18,511),'三栏使用同一个原图裁区，灰线均为原碰撞共边 X=203。',font=font(16),fill=muted)
canvas.save(OUT/'travel-pair-reprojection.png')

example=next(j for j in shared if j['a']==11 and j['b']==12 and j['sideA']=='top')
assert example['both']==[[157,161]]
pic,coords=context('forest',18,[140,86.75,37,16]);draw=ImageDraw.Draw(pic)
mark_range(draw,coords,'top',example['plane'],example['both'][0],long,5)
canvas=Image.new('RGB',(980,590),back);d=ImageDraw.Draw(canvas)
d.text((20,15),'长边 4 格示例　｜　飞行螳螂顶口 × 孤独的贴纸底口',font=font(27),fill=ink)
canvas.paste(pic,(22,65))
d.text((710,144),'上　孤独的贴纸',font=font(20),fill=ink)
d.text((710,183),'原口  X=157 至 161',font=font(19),fill=long)
d.text((710,222),'下　飞行螳螂',font=font(20),fill=ink)
d.text((22,370),'已采用的贴纸房底边　·　单模块 40 格分五槽，每槽 8 格，槽内实际开口 4 格',font=font(20),fill=ink)
for i in range(40):
    x=40+i*22;idx=i//8
    color=long if idx in (1,3) and i%8 in (2,3,4,5) else '#354854'
    d.rectangle((x,420,x+20,458),fill=color)
for i,c in enumerate([160,168,176,184,192]):
    x=40+(8*i+4)*22
    d.text((x,478),f'槽 {i+1}　X={c}',anchor='mm',font=font(17),fill=long if i in (1,3) else muted)
d.text((22,521),'第二槽对接飞行螳螂，X=166 至 170。第四槽 X=182 至 186 留有实物口，尚无登记邻关。',font=font(19),fill=ink)
d.text((22,554),'上图为老世界坐标，下图为标准房框坐标。',font=font(17),fill=muted)
canvas.save(OUT/'long-edge-four.png')

def room_label(n):
    return f"{n:02d} {nums[n]['title']}"
def spans(ranges):
    return '、'.join(f'{lo:g}～{hi:g}（{hi-lo:g} 格）' for lo,hi in ranges) or '无'
lines=['# Mountain 原场景共边核对 · 2026-11-07','',
       '[32 关拼图](all-32-old-worlds.png) · [森林放大](forest-all-18.png) · [螳螂同行四周](travel-original-neighbors.png) · [候选反投影](travel-pair-reprojection.png) · [长边五槽示例](long-edge-four.png)','',
       '三个老场景各用自己的世界坐标，章内保留原位置。图来自老项目原图集的像素还原，净空区间由两房边界上启用的主体碰撞格求交。表中区间为可见共边条件，玩法机关、传送、伤害和跨空移动还需分别判断。','',
       '## 螳螂同行','',
       '左下缺口 X=167～176，底沿 Y=128.75。原启用伤害触发器恰覆盖这 9 格，下方最近的孤独的贴纸碰撞上沿相隔 11 格。左下保留坠落伤害；右侧两个真实接口通岔路长段。上一版候选各自反投到原世界后，共边分别为 X=203、202，暂缓采用。','',
       '## 转为标准接口的顺序','',
       '以实物共边、原玩法及正式邻接关系确认房间对。对每一组相关房间统一选标准框与槽，记录同一世界平面、两端槽号、端点区间、平台和通路，再画局部。顶部和底部长边的单口为槽内居中的 4 格，左右侧口按已确认的单槽净高 7 格。原连续通道、章节出口和坠落区分别保留用途。','',
       '## 各章共边','']
for stage in manifest['scenes']:
    lv=stage['level'];lines += ['### '+scene_names[lv],'','| 房间 A | 房间 B | 共边 | A 侧净空 | B 侧净空 | 共同净空 |','| --- | --- | --- | --- | --- | --- |']
    for j in shared:
        if j['level']!=lv: continue
        orientation=('右↔左 X=' if j['sideA']=='right' else '顶↔底 Y=')
        lines.append(f"| {room_label(j['a'])} | {room_label(j['b'])} | {orientation}{j['plane']:g} | {spans(j['openA'])} | {spans(j['openB'])} | {spans(j['both'])} |")
    lines.append('')
lines+=['## 现行连接图中须另查的边','','下列登记边无法由两间原房的相应共边直接确认，包括后增房间、房框错开或未见共同净空的情形。','',
        '| 起点 | 终点 |','| --- | --- |']
for e in graph:
    if e['status']=='separate review':
        src=room_label(e['fromNumber']) if e['fromNumber'] else e['fromId']
        dst=room_label(e['toNumber']) if e['toNumber'] else e['toId']
        lines.append(f"| {src} · {e['fromPort']} | {dst} · {e['toPort']} |")
lines+=['','[原坐标、原碰撞文件哈希及逐房边界明细](old-seams.json)。同一房间对有多个口时，JSON 中的共同区间属于整条共边，逐槽配对须再核对。']
(OUT/'review.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print('Bounds, closest lower room:',nearest,'focus:',focus)
print('Touching rectangles:',len(shared),'shared open intervals:',sum(len(s['both']) for s in shared),'graph links:',len(graph))
