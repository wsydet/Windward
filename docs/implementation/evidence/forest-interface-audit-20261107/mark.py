from pathlib import Path
import runpy
from PIL import Image,ImageDraw
d=runpy.run_path(str(Path(__file__).with_name('measure.py')))
out=d['out'];rows=d['rows'];forest=d['forest'];pt=d['pt'];font=d['font'];crop=d['crop']
red='#ff8274';gold='#ffcb76';blue='#83c7ef';paper='#121b21';ink='#eaf0e9'; muted='#b9c9c6'
# Code, locator, color, ellipse radii in game cells, and map callout offset in pixels.
items=[
('A',8,red,(3.1,4.8),(-68,15),'11／12','房框差 0.5 格，踏面差 2 格；净口投影只重合 5 格。'),
('B',15,red,(3.2,4.6),(62,38),'16／18 下口','四格口对六格口，实际只重合 2.5 格。'),
('C',16,red,(3.1,3.1),(72,24),'16／18 上口','18 的四格通道对着 16 的实墙。'),
('D',17,red,(3.0,3.4),(-63,-35),'16／19','两个四格侧口上下错开 1.5 格，重合 2.5 格。'),
('E',18,red,(4.3,2.4),(60,10),'18／19','房框相隔 1 格，Graph 登记的上下口两端都没有实物孔。'),
('F',9,gold,(3.7,3.4),(-60,-25),'12／13','四格井口已对齐；12 隐藏墙的黑色矩形让井口像被封住。'),
('G',13,gold,(3.7,3.4),(70,-14),'15／16','四格口已对齐；边界两边的树干和暗底在口内突然换层。'),
('H',1,gold,(3.1,5.1),(65,-35),'05／06','踏面齐平，共同净高 7 格；05 一侧多出 2 格顶空。'),
('I',6,gold,(3.1,5.5),(60,-36),'09／10','踏面齐平，共同净高 7 格；09 一侧顶空更高，岩顶有台阶。'),
('J',11,blue,(3,3),(60,-30),'13／14 预留口','13 右下四格口对着 14 的实墙；按已确认方案保留待配对。'),
('K',0,blue,(12,6),(-143,17),'21／22 房框','实际候选框重叠 42 × 14 格；总图取景裁掉了重叠空带。'),
('L',10,blue,(2.8,3.1),(50,34),'12／14','已确认的旧四格侧口两边齐平，集中采用时核对七格侧槽契约。'),
('M',14,blue,(3,3),(69,20),'16／17','已确认的旧四格侧口两边齐平，集中采用时核对七格侧槽契约。'),
]
xy=lambda n:rows[n-1]['xy'] if n else [191,168.5]
annotated=forest.copy();draw=ImageDraw.Draw(annotated)
for code,n,color,(rw,rh),(dx,dy),label,note in items:
    x,y=xy(n);cx,cy=pt(x,y);rx,ry=round(rw*10),round(rh*10)
    draw.ellipse((cx-rx,cy-ry,cx+rx,cy+ry),outline=color,width=5)
    bx,by=cx+dx,cy+dy
    draw.line((cx+int(rx*.78)*(1 if dx>0 else -1),cy+int(ry*.55)*(1 if dy>0 else -1),bx,by),fill=color,width=3)
    draw.ellipse((bx-18,by-18,bx+18,by+18),fill=paper,outline=color,width=3)
    draw.text((bx,by-1),code,font=font(23,True),fill=color,anchor='mm')
draw.text((55,150),'森林接口复核  /  22 处',font=font(43,True),fill=ink)
for i,(color,label) in enumerate([(red,'A–E  实物错位或封闭'),(gold,'F–I  外观与岩顶收口'),(blue,'J–M  预留口、房框与规格')]):
    y=235+i*78;draw.ellipse((57,y+6,84,y+33),outline=color,width=4);draw.text((105,y),label,font=font(29),fill=color)
annotated.save(out/'forest-marked.png')
for group,ids in [('geometry','ABCDE'),('visual','FGHI'),('layout','JKLM')]:
    selection=[q for q in items if q[0] in ids]
    sheet=Image.new('RGB',(1320,78+((len(selection)+1)//2)*302),paper);dd=ImageDraw.Draw(sheet)
    dd.text((22,13),{'geometry':'实物错位与封闭','visual':'接口美术与岩顶','layout':'摆放与配对待办'}[group],font=font(31,True),fill=ink)
    for i,(code,n,color,radii,_,label,note) in enumerate(selection):
        xx=23+i%2*652;yy=83+i//2*302;cx,cy=xy(n)
        dd.text((xx,yy),code+'  '+label,font=font(21,True),fill=color)
        scale=1.5;w,h=(40,12) if n==0 else (36,13)
        pic=crop(cx,cy,w,h).resize((int(w*10*scale),int(h*10*scale)),Image.Resampling.NEAREST)
        pd=ImageDraw.Draw(pic);rx=radii[0]*10*scale;ry=radii[1]*10*scale;xmid,ymid=pic.width/2,pic.height/2
        pd.ellipse((xmid-rx,ymid-ry,xmid+rx,ymid+ry),outline=color,width=3)
        sheet.paste(pic,(xx,yy+35))
        dd.text((xx,yy+245),note,font=font(16),fill=muted)
    sheet.save(out/(group+'-details.png'))
