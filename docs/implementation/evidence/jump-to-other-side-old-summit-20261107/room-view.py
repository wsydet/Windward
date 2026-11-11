from pathlib import Path
import json,runpy
from PIL import Image,ImageDraw,ImageFont
out=Path(__file__).resolve().parent
read=lambda p:json.loads(p.read_bytes())
parent=out.parent/'follow-cloud-old-summit-20261107'
atlas=out.parent/'mountain-original-atlas-20261106'
plan=read(out/'plan.json');room=read(out/'candidate-native.json')
x,y,w,h=plan['frames'][1];S=24
assert (x,y,w,h)==(188,30.75,42,24)
frame=(x,y,w,h); mouth=plan['newWalkSurfaces']
assert mouth==[[188,39.75],[230,46.75]]
world=read(atlas/'summit-source-geometry.json')
maps=read(parent/'candidate-native.json')['maps']+room['maps']
# The adjacent room has one decoration crossing the east boundary.
delta=read(out/'neighbor-delta.json');rid=delta['room'];dx,dy=delta['oldMountainToCandidate']
def shift(q):
    return dict(q,vertices=[[a+dx,b+dy,c] for a,b,c in q['vertices']])
changes=delta['deltaInNativeWorld']
for m in world['maps']:
    if not m['id'].startswith(rid+'/'):continue
    cells={q['id']:q for q in m['cells'] if q['id'] not in changes['removeIds']}
    cells.update({q['cell']['id']:q['cell'] for q in changes['upsert'] if q['mapId']==m['id']})
    maps.append(dict(m,cells=[shift(q) for q in cells.values()]))
sky=next(s for s in world['sprites'] if s['name']=='Main Camera (1)/bg1.5')
cx,cy=x+w/2,y+h-23.625/2
sky=dict(sky,vertices=[[a+cx,b+cy,c] for a,b,c in sky['vertices']])
sprites=[s for s in room['sprites'] if s['source']['source']!='Assets/Prefab/Temp/ReBirthArea.prefab']
render=runpy.run_path(str(atlas/'pixel-renderer.py'))['render'];render.__globals__['S']=S
img=render(dict(maps=maps,sprites=sprites+[sky]),frame).crop((0,0,w*S,567))
assert img.size==(1008,567)
font=lambda k:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',k)
sheet=Image.new('RGB',(1220,675),'#191d24');d=ImageDraw.Draw(sheet);L,T=106,60
d.text((L,12),'跳向另一侧  /  单屏镜头内的攀登高差',font=font(25),fill='#f5eee4')
sheet.paste(img,(L,T));d.rectangle((L-1,T-1,L+1008,T+567),outline='#77808a')
for i,(X,Y) in enumerate(mouth):
    xx=L+i*1008+(-4 if not i else 4); yy=T+round((y+h-Y)*S);yt=yy-7*S
    d.line((xx,yt,xx,yy),fill='#8cf0d2',width=3)
    for a in (yt,yy):d.line((xx-4,a,xx+4,a),fill='#8cf0d2',width=2)
    labx=10 if i==0 else xx+10
    d.text((labx,(yy+yt)//2-24),['左中入口','右上出口'][i],font=font(18),fill='#a1efd7')
    d.text((labx,(yy+yt)//2+4),['Left/1','Right/0'][i],font=font(15),fill='#d8e1dc')
d.text((L,638),'左侧踏面 Y=39.75     →     中央双格破碎平台     →     右侧短板与岩台 Y=46.75     ·     上升 7 格',font=font(18),fill='#e8dcc8')
sheet.save(out/'single-screen-ports.png')
