from pathlib import Path
from math import floor,ceil
from PIL import Image,ImageDraw,ImageFont
import json
out=Path(__file__).resolve().parent
E=out.parent
def read(p):return json.loads(p.read_text('utf-8-sig'))
atlas=E/'adapted-world-atlas-20261107'
r2=E/'forest-08-09-left-sill-r2-20261107'
base=E/'forest-08-09-paired-20261107'
src=read(atlas/'sources.json')['rooms'][4:22]
state=read(base/'candidate.json')
frames={i:state['frames05to10'].get(str(i),room['frame']) for i,room in enumerate(src,5)}
old={i:r['frame'] for i,r in enumerate(src,5)}
def prefix(p,marker):
    c={'__file__':str(p)};t=p.read_text('utf-8-sig');exec(compile(t[:t.index(marker)],str(p),'exec'),c);return c
atlasctx=prefix(atlas/'build.py','W=4270')
seven=prefix(E/'jumpmushroom-pillar-seam-r4-20261107/build.py','after=render(scene,frame)')['scene']
solids={}
for i,r in enumerate(src,5):
    path=E/r['source']
    if i==7:data=seven
    elif path.suffix=='.json':
        data=atlasctx['apply_changes'](read(path),atlasctx['rooms'][i-1])
    else:
        path=(E/'thorn-behind-body-20261106'/(r['name']+'-after.json'))
        if i==6:path=E/'adopt-terrain-20261105/BrokenRoad-saved.json'
        if i==12:path=E/'dandelionbounce-left-seam-preview-20261106/FlyingMantis-candidate-native.json'
        if i==13:path=E/'lonelysticker-adopt-final-20261106/LonelySticker-after.json'
        data=read(path)
    ms=[m for m in data['maps'] if m.get('active') and m.get('cells') and (m.get('name','').lower() in ['collsion','collision'] or
        (not m.get('enabled') and m['cells'][0].get('sprite')=='tempTile' and not 'secret-wall' in m.get('path','')))]
    assert ms,(i,path)
    loc=set()
    for m in ms:
        for c in m['cells']:
            w,h=[round(max(v[k] for v in c['vertices'])-min(v[k] for v in c['vertices']),4) for k in (0,1)]
            if 'path' in m and c.get('center') and (w,h)==(1,1):
                x,y=[a-.5 for a in c['center'][:2]]
            else:x,y=[min(v[k] for v in c['vertices']) for k in (0,1)]
            loc.add((round(x+frames[i][0]-old[i][0],4),round(y+frames[i][1]-old[i][1],4),w,h))
    if i==9:
        delta=next(d for d in state['room09MapDeltasInSavedFrame'] if '6271823670962273789' in d['path'])
        for x,y in delta['removeLocal']:loc.discard((frames[i][0]+x,frames[i][1]+y,1,1))
        for c in delta['upsert']:loc.add((c['center'][0]-.5,c['center'][1]+3.125-.5,1,1))
    solids[i]=loc
def edge(i,side,step=0):
    x,y,w,h=frames[i];vertical=side in ['L','R']
    plane={'L':x+step,'R':x+w-1-step,'B':y+step,'T':y+h-1-step}[side]
    cut=plane+(1 if side in ['R','T'] else 0)
    probe=cut+(-.001 if side in ['R','T'] else .001)
    intervals=[]
    for u,v,cw,ch in solids[i]:
        start,stop=(u,u+cw) if vertical else (v,v+ch)
        if start<=probe<stop:intervals.append((v,v+ch) if vertical else (u,u+cw))
    return cut,intervals
def free(filled,l,h):
    runs=[];cur=l
    for n,end in sorted(set(filled)):
        if end<=l:continue
        if n>=h:break
        if n>cur:runs.append([cur,n])
        cur=max(cur,end)
    if cur<h:runs.append([cur,h])
    return runs
# Limit to the common tangential part of both room frames.
pairs=[(5,6,'R','L',-6),(6,7,'T','B',17.5),(7,8,'R','L',18),(8,9,'T','B',59.5),(8,9,'T','B',83.5),(9,10,'R','L',66),(10,11,'T','B',101.5),(11,12,'R','L',98),(12,13,'T','B',168),(12,14,'R','L',99),(13,14,'B','T',184),(14,15,'T','B',218),(15,16,'T','B',242),(16,17,'R','L',133),(16,18,'R','L',157.5),(16,18,'R','L',171.5),(16,19,'R','L',182),(18,19,'T','B',276),(19,20,'R','L',190),(21,16,'R','L',147),(21,16,'R','L',157),(22,16,'R','L',181)]
rows=[]
for a,b,sa,sb,t in pairs:
    z=1 if sa in ['L','R'] else 0
    lo=max(frames[a][z],frames[b][z],t-8);hi=min(frames[a][z]+frames[a][z+2],frames[b][z]+frames[b][z+2],t+8)
    p,aa=edge(a,sa);q,bb=edge(b,sb)
    rows.append(dict(pair=[a,b],sides=[sa,sb],plane=[p,q],window=[lo,hi],A=free(aa,lo,hi),B=free(bb,lo,hi),both=free(aa+bb,lo,hi),xy=[(p+q)/2,t] if z==1 else [t,(p+q)/2]))
(out/'edge-measurements.json').write_text(json.dumps(rows,indent=2)+'\n',encoding='utf-8')
forest=Image.open(r2/'forest.png').convert('RGB')
areas=[atlasctx['area'](dict(r,frame=frames[i])) for i,r in enumerate(src,5)]
x0=floor(min(x for x,y,w,h in areas));x1=ceil(max(x+w for x,y,w,h in areas));top=ceil(max(y+h for x,y,w,h in areas))
def pt(x,y):return (forest.width-(x1-x0)*10)//2+round((x-x0)*10),91+round((top-y)*10)
def font(n,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('msyhbd.ttc' if b else 'msyh.ttc'),n)
def crop(x,y,w=20,h=13):
    cx,cy=pt(x,y);return forest.crop((cx-w*5,cy-h*5,cx+w*5,cy+h*5))
if __name__=='__main__':
    coll=Image.new('RGB',(4*235,ceil(len(rows)/4)*167),'#182228');d=ImageDraw.Draw(coll)
    for i,r in enumerate(rows):
        x=(i%4)*235;y=(i//4)*167
        d.text((x+4,y+3),f"{i+1:02}   {r['pair'][0]} / {r['pair'][1]}",font=font(17),fill='white')
        coll.paste(crop(*r['xy']),(x+3,y+31))
        print(i+1,r['pair'],r['plane'],r['A'],r['B'],r['both'])
    coll.save(out/'contact-review.png')

