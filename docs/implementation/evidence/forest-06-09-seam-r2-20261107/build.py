"""Review the full-width 08/09 seam using the saved art and exported solid cells."""
from pathlib import Path
import json
from PIL import Image, ImageDraw, ImageFont
out=Path(__file__).resolve().parent
evidence=out.parent
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
sources=read(evidence/'adapted-world-atlas-20261107/sources.json')['rooms'][4:10]
frames={}
pics={}
for i,room in enumerate(sources,5):
    x,y,w,h=room['frame']
    dx,dy=(-8.5,-9.5) if i<=7 else (-8.5,7.5) if i==8 else (0,3.125) if i==9 else (0,0)
    frames[i]=(x+dx,y+dy,w,h)
    pics[i]=Image.open(evidence/room['source']).convert('RGB')

def center(room,side,slot):
    x,y,w,h=frames[room]
    if side in ['L','R']:
        return (x if side=='L' else x+w, y+h-4.5-(slot//3)*24-(slot%3)*7)
    return (x+5+(slot//5)*42+(slot%5)*8,y+h if side=='T' else y)

pairs=[(5,'R',1,6,'L',2),(6,'T',0,7,'B',0),(7,'R',2,8,'L',4),(8,'T',0,9,'B',0),(8,'T',3,9,'B',3),(9,'R',1,10,'L',2)]
for i,s,a,j,t,b in pairs:
    assert center(i,s,a)==center(j,t,b)
for i,(x,y,w,h) in frames.items():
    for j,(xx,yy,ww,hh) in frames.items():
        assert i==j or min(x+w,xx+ww)<=max(x,xx) or min(y+h,yy+hh)<=max(y,yy)
assert frames[8][0]==frames[9][0] and frames[8][2]==frames[9][2] and frames[8][1]+frames[8][3]==frames[9][1]

def solid_cells(directory,i,map_ids):
    source=next(evidence.glob(directory+'-20*'))/'after-native.json'
    x,y,w,h=sources[i-5]['frame']
    return {(round(c['center'][0]-x-.5),round(c['center'][1]-y-.5))
            for m in read(source)['maps'] if m['path'].endswith('/Tiles') and m['path'].split('/')[-2] in map_ids
            for c in m['cells']}
s7=solid_cells('jumpmushroom-writeback',7,{'tilemap-1911171163','tilemap-6271823670962273789'})
s8=solid_cells('mushroomforest-adopt',8,{'tilemap-4419733978450928016'})
s9=solid_cells('standonmantis-adopt',9,{'tilemap-6271823670962273789'})
assert [y for y in range(24) if (41,y) not in s7]==list(range(2,5))
assert [y for y in range(48) if (0,y) not in s8]==list(range(9,16))
top=[x for x in range(42) if (x,47) not in s8]
bottom=[x for x in range(42) if (x,0) not in s9]
assert top==[*range(3,7),*range(27,31)] and bottom==[*range(5,9),*range(27,31)]
assert [x for x in range(42) if (x,23) not in s7]==list(range(35,39))

# The underlying pictures are the adopted rooms. Mark edits separately so reviewers can see their scope.
bg='#131e25';fg='#edf0e8';muted='#bbc8c7';jade='#81e6b2';amber='#ffc174';blue='#85d6f2'
def font(n,bold=False):return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if bold else 'msyh.ttc'),n)
def render(view,scale,small=False):
    x0,y0,w,h=view
    def pt(x,y):return (round((x-x0)*scale),round((y0+h-y)*scale))
    im=Image.new('RGB',(w*scale,h*scale),'#1e2c34')
    for i,(x,y,rw,rh) in frames.items():
        im.paste(pics[i].resize((rw*scale,rh*scale),Image.Resampling.NEAREST),pt(x,y+rh))
    d=ImageDraw.Draw(im)
    for (i,s,a,j,t,b) in pairs:
        x,y=center(i,s,a)
        left,right=((x,y-3.5),(x,y+3.5)) if s=='R' else ((x-2,y),(x+2,y))
        d.line([pt(*left),pt(*right)],fill=jade,width=4)
    def rect(x,y,w,h,c):
        l,t=pt(x,y+h);r,b=pt(x+w,y);d.rectangle((l,t,r-1,b-1),outline=c,width=2)
    rect(47.5,34.5,4,2,amber)
    l,t=pt(47.5,36.5);r,b=pt(51.5,34.5);d.line((l,t,r,b),fill=amber,width=2);d.line((r,t,l,b),fill=amber,width=2)
    rect(52.5,17.5,2,4,amber)
    rect(57.5,53.5,2,2,blue);rect(61.5,53.5,2,2,amber)
    if small:
        for i in range(6,11):
            x,y,rw,rh=frames[i];px,py=pt(x+1,y+rh-1)
            d.rounded_rectangle((px,py,px+34,py+23),4,fill='#213138',outline=muted)
            d.text((px+17,py+11),f'{i:02}',font=font(14,True),fill=fg,anchor='mm')
    return im
image=Image.new('RGB',(1510,865),bg);d=ImageDraw.Draw(image)
d.text((24,13),'森林前段  /  07 单出口，08 与 09 整边对接',font=font(31,True),fill=fg)
d.text((26,65),'本地布局提案 r2     绿线标出成对门洞，色框标出待修的实物地块。',font=font(18),fill=muted)
im=render((8,-14,118,104),7,True);image.paste(im,(24,107))
right=884
d.text((right,105),'08 房顶与 09 房底',font=font(24,True),fill=fg)
seam=render((52,46,46,16),13);image.paste(seam,(right,150))
d.text((right,371),'左井四格  /  09 左底口向左修两格',font=font(18),fill=blue)
d.text((right,400),'右井四格  /  保留两格单向板和两格回落缝',font=font(18),fill=jade)
d.text((right,473),'07 低口与 08 原入口',font=font(24,True),fill=fg)
im=render((43,10,34,16),12);image.paste(im,(right,518))
d.text((right,724),'保持同一踏面。07 门口原有三格净高，',font=font(18),fill=muted)
d.text((right,754),'向上修四格，对齐 08 现有七格侧口。',font=font(18),fill=muted)
d.text((right,808),'07 原上井的橙色叉号表示封顶。',font=font(17),fill=amber)
image.save(out/'proposal.png')

