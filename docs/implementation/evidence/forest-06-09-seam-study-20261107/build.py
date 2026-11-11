"""Draw review overlays on original Mountain art and the latest saved room art."""
from pathlib import Path
import hashlib, json
from PIL import Image, ImageDraw, ImageFont
O=Path(__file__).resolve().parent
E=O.parent
R=E.parents[2]
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def font(n,b=False): return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
def label(d,pt,s,n=16,color='#eaf1f0'): d.text(pt,s,font=font(n),fill=color,stroke_width=2,stroke_fill='#152128')
def line(d,pts,c,w=4): d.line(pts,fill=c,width=w,joint='curve')
def segment(d,a,b,c,w=5): line(d,[a,b],c,w)
a=E/'mountain-original-atlas-20261106'
s=read(E/'mountain-world-seams-20261107/old-seams.json')
art=read(E/'adapted-world-atlas-20261107/sources.json')['rooms'][4:10]
original={5:7,6:10,7:5,8:8,9:22,10:6}
oldrooms={r['number']:r for r in s['rooms']}
source=Path(read(a/'manifest.json')['sourceRoot'])/'Assets/Level/Level-Forest/Level-Forest.unity'
assert hashlib.sha256(source.read_bytes()).hexdigest()==s['originalScenes']['Assets/Level/Level-Forest/Level-Forest.unity']
oldseams={}
for p,q in [(6,7),(7,8),(7,9),(8,9),(9,10),(6,8)]:
    edge=next(e for e in s['touchingEdges'] if e['a']==original[p] and e['b']==original[q])
    oldseams[f'{p:02}-{q:02}']=edge
present={i:tuple(r['frame']) for i,r in enumerate(art,5)}
plan={i:(x-8.5,y+7.5,w,h) if i<=8 else (x,y+3.125,w,h) if i==9 else (x,y,w,h) for i,(x,y,w,h) in present.items()}
native={i:Image.open(E/r['source']).convert('RGB') for i,r in enumerate(art,5)}
PAPER='#101a20'; BG='#17242c'; TXT='#edf2ec'; MUTE='#afc0bc'
green='#80edbb'; blue='#63ccff'; red='#ff977e'; gold='#ffcc76'
# All projections use a single scale on both axes.
def transform(x0,top,scale):return lambda x,y:(round((x-x0)*scale),round((top-y)*scale))
def scene(frames,view,S):
    x0,y0,w,h=view;pt=transform(x0,y0+h,S);im=Image.new('RGB',(w*S,h*S),BG)
    for i,(x,y,rw,rh) in frames.items():
        im.paste(native[i].resize((rw*S,rh*S),Image.Resampling.NEAREST),pt(x,y+rh))
    return im,pt
def tick(d,point,x,y,vertical,color):
    a,b=((x,y-3.5),(x,y+3.5)) if vertical else ((x-2,y),(x+2,y))
    segment(d,point(*a),point(*b),color,5)
def tag(d,point,x,y,id):
    px,py=point(x,y); d.rounded_rectangle((px,py,px+31,py+19),radius=4,fill='#263943',outline='#8eaaa3')
    d.text((px+15,py+9),f'{id:02}',font=font(13,True),anchor='mm',fill=TXT)
old_scene=next(z for z in read(a/'manifest.json')['scenes'] if z['level']=='forest')
world=Image.open(a/old_scene['image']);wx,wy,ww,wh=old_scene['frame'];ss=world.width/ww
def old_picture(view,S):
    x,y,w,h=view;pt=transform(x,y+h,S);pixel=transform(wx,wy+wh,ss)
    im=world.crop((*pixel(x,y+h),*pixel(x+w,y))).resize((w*S,h*S),Image.Resampling.NEAREST)
    d=ImageDraw.Draw(im)
    for i in range(6,11):
        l,b,r,t=oldrooms[original[i]]['solidAABB']; tag(d,pt,l+1,t-1,i)
    for k,e in oldseams.items():
        for low,high in e['both']:
            pts=[(t,e['plane']) if e['sideA']=='top' else (e['plane'],t) for t in (low,high)]
            segment(d,*[pt(*xy) for xy in pts],blue if k=='07-09' else green,5)
    return im
def current_picture(view,S):
    im,pt=scene(present,view,S);d=ImageDraw.Draw(im)
    for i in range(6,11):
        x,y,w,h=present[i];tag(d,pt,x+1,y+h-1,i)
    for x,y,v in [(58,46,0),(68,46,0),(92,46,0),(83.5,50.375,0),(63,27.5,1),(63,10.5,1),(96.5,62.875,1),(96.5,66,1)]:
        tick(d,pt,x,y,v,red)
    tick(d,pt,26,22,False,green)
    return im
def proposed(view,S,numbers=True):
    im,pt=scene(plan,view,S)
    overlay=Image.new('RGBA',im.size);dr=ImageDraw.Draw(overlay)
    def rect(x,y,w,h,color):
        l,t=pt(x,y+h);r,b=pt(x+w,y);dr.rectangle((l,t,r-1,b-1),fill=color)
    # Concept overlay: new air/support and exit cap occupy only the marked strips.
    rect(51.5,45.5,6,7,(73,188,239,110));rect(47.5,52.5,4,1,(250,186,115,205))
    rect(52.5,31.5,5,7,(86,210,154,115));rect(54.5,14.5,1,7,(250,186,115,205))
    rect(57.5,53.5,2,3,(73,188,239,95));rect(61.5,53.5,2,2,(250,186,115,170))
    im=Image.alpha_composite(im.convert('RGBA'),overlay).convert('RGB');d=ImageDraw.Draw(im)
    def path(points,c):line(d,[pt(*p) for p in points],c,max(2,round(S*.36)))
    path([(49.5,42.5),(49.5,49),(59.5,49),(59.5,56)],blue)
    path([(52,35),(60,35),(60,23)],green)
    for x,y,v,c in [(17.5,29.5,0,green),(54.5,35,1,green),(54.5,49,1,blue),(59.5,53.5,0,blue),(83.5,53.5,0,green),(96.5,66,1,green)]:
        tick(d,pt,x,y,v,c)
    if numbers:
        for i in range(6,11):
            x,y,w,h=plan[i];tag(d,pt,x+1,y+h-1,i)
    return im
def heading(d,x,y,title,subtitle):
    d.text((x,y),title,font=font(24,True),fill=TXT);d.text((x,y+38),subtitle,font=font(16),fill=MUTE)
image=Image.new('RGB',(1872,691),PAPER);d=ImageDraw.Draw(image)
d.text((24,12),'森林前段  /  两条上行路线如何汇入螳螂房',font=font(32,True),fill=TXT)
panels=[('Mountain 老场景','绿线为原门洞，蓝线为蘑菇教学直上的四格井。',old_picture((9,-11,120,98),5)),
        ('当前手改版','红线为待配对的口，09 底部与下层房顶之间有空带。',current_picture((15,-5,120,98),5)),
        ('建议布局 · 接口示意','绿线为常规路线，蓝线为借道左井的上行捷径。',proposed((8,1,120,98),5))]
for n,(t,sub,pic) in enumerate(panels):
    x=24+n*613;heading(d,x,76,t,sub);image.paste(pic,(x,152))
d.text((24,651),'06 破碎道路     07 蘑菇教学     08 蘑菇森林     09 螳螂承载     10 反向弹射',font=font(20),fill=TXT)
image.save(O/'comparison.png')
detail=Image.new('RGB',(1200,670),PAPER);d=ImageDraw.Draw(detail)
d.text((22,12),'07 → 08 → 09   /   建议接缝放大',font=font(32,True),fill=TXT)
pic=proposed((33,11,67,51),11,False);detail.paste(pic,(22,77))
for y,t,body,c in [(86,'上路  /  蓝色','从 07 原竖井起跳，井顶右转。\n穿过 08 隐藏井上段，接 09 左底口。',blue),(224,'常规路线  /  绿色','07 低口进入 08 左井中段。\n下到原入口落脚区，再走蘑菇路线。\n08 右顶口接 09 原右下单向板。',green),(401,'收口  /  琥珀色','封住 07 原顶口和 08 原低侧口的外沿。\n09 左底口移两格对齐井口。',gold)]:
    d.text((788,y),t,font=font(23,True),fill=c);d.multiline_text((788,y+46),body,font=font(17),fill=TXT,spacing=8)
d.text((788,548),'底图沿用当前关卡美术。\n色带表示拟调整的通行空间。',font=font(16),fill=MUTE,spacing=8)
detail.save(O/'junction.png')
def check(i,side,slot):
    x,y,w,h=plan[i]
    if side in ['L','R']:return (x if side=='L' else x+w,y+h-4.5-24*(slot//3)-7*(slot%3))
    return (x+5+42*(slot//5)+8*(slot%5),y if side=='B' else y+h)
pairs=[(5,'R',1,6,'L',2),(6,'T',0,7,'B',0),(7,'R',2,8,'L',2),(7,'R',0,8,'L',0),(8,'T',0,9,'B',0),(8,'T',3,9,'B',3),(9,'R',1,10,'L',2)]
for i,a1,k,j,b1,l in pairs:assert check(i,a1,k)==check(j,b1,l)
for i,(x,y,w,h) in plan.items():
    for j,(x2,y2,w2,h2) in plan.items():
        assert i==j or min(x+w,x2+w2)<=max(x,x2) or min(y+h,y2+h2)<=max(y,y2)
def fmt(p): return f'({p[0]:g}, {p[1]:g})'
out=['# 森林前段接口方案 · 本地讨论稿','', '[老项目、当前版与建议布局](comparison.png) · [拟修接缝放大](junction.png)','',
'老图来自 Mountain 的 Level-Forest.unity。已校验场景哈希，并交叉使用原场景总图及各房实体层的共同开区间。编号沿用 32 关总图。','',
'| 原关卡 | 老图共同门洞（世界坐标） |','|---|---|']
for key,e in oldseams.items():
    vertical=e['sideA']=='right'; intervals='、'.join(f'{a:g} 至 {b:g}' for a,b in e['both']) or '封闭'
    out.append(f"| {key} | {'X' if vertical else 'Y'}={e['plane']:g}，{'Y' if vertical else 'X'} {intervals} |")
out+=['','当前 06 顶口与 07 底口在 (26,22) 贴合，ConnectionClosure 的 Forest_Graph 缺少这条直接边。07 Right/2 与 08 Left/4 的中心高差 17 格。两间下层房的顶边为 Y=46，09 底边 Y=50.375。09 右口与 10 左口中心分别为 Y=62.875 和 66。Graph 仍使用 08 已闭的 Left/2、Top/2 及 09 的旧 Right/3。','',
'推荐保留 09 单屏及 10 以后世界坐标。05–08 整组平移 (−8.5,+7.5)，09 原地上移 3.125。07 原上行井在顶部右转，借用 08 现有左侧隐藏井的上段进入 09；这会把原先 07 直接进 09 的房间切换改为经 08。08 两个手改顶口均有去向。07 低口进入 08 左井中段，沿井下落到原 Left/4 的落脚区，继续原来的蘑菇攀登。保留 08 左井与主体之间的隔墙及原消隐逻辑；封 08 Left/4 最外侧，不封内侧落脚区。回程在井壁增加分段薄板，侧向让出两格，间距须按本阶段跳高验证。','',
'| 成对端口 | 建议世界中心 | 净宽或净高 |','|---|---|---|']
for i,a1,k,j,b1,l in pairs:out.append(f'| {i:02} {a1}/{k} ↔ {j:02} {b1}/{l} | {fmt(check(i,a1,k))} | {7 if a1 in "LR" else 4} 格 |')
out+=['','05–08 的默认出生、检查点世界恢复点、对象与图块跟随同一平移；05 章首进场需随锚点核对。09 现有左底实物开口相对 X=5…9，拟收成 Bottom/0 的 X=3…7；右底口继续使用两格单向板和两格回落缝。只修 07 右下口靠门短段的顶岩，保留原来上方蘑菇与踏面。07 上口改成 Right/0，原 Top/4 封顶；08 Left/2 重新启用，新增 Left/0，Left/4 关闭。09 Right/1 接 10 Left/2，替换旧 Graph 键。06 与 08 共边维持封闭。','',
'已核对七对拟定端口的中心重合、六间房的矩形无互叠。色带为建议切口和路线，未生成候选碰撞，也未运行试玩。候选阶段重点检查 07 低洞的七格净高与上方踏面、08 井内双向落脚和隐藏墙触发，以及 09 两个入口能否各自到达老路线。']
(O/'handoff.md').write_text('\n'.join(out)+'\n',encoding='utf-8')
