from pathlib import Path
import copy,json,hashlib
from PIL import Image,ImageDraw,ImageFont
R=Path.cwd();E=R/'docs/implementation/evidence/rest-top-exit-r2-20261106';P=R/'docs/implementation/evidence/rest-preview-20261106';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
write=lambda n,d:(E/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
rest=read(E/'Rest-geometry-native.json');cross=read(E/'Crossroad-geometry-native.json');before=read(P/'candidate-target-world.json');crossbefore=read(E/'Crossroad-before-native.json');catalog=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');entries={e['id']:e for l in catalog['libraries'] if l['id']=='forest1-29' for e in l['entries']};sel={v['id']:v for v in read(E/'joint-rule-selection.json')};mappings=[]
for d in [rest,cross]:
 for m in d['maps']:
  for c in m['cells']:
   if c['id'] not in sel:continue
   s=sel[c['id']];assert s['unsupported'] is None;e=entries[s['entry']];p=R/e['unitySprite'];iw,ih=Image.open(p).size;x,y,w,h=e['rectBottomLeft'];assert [w,h]==[10,10]
   c['texture']=str(p);c['uv']=[[x/iw,(y+h)/ih],[(x+w)/iw,(y+h)/ih],[x/iw,y/ih],[(x+w)/iw,y/ih]];c['sprite']=e['targetSprite'];c['candidateEntry']=e['id'];c['candidateRect']=e['rectBottomLeft'];c['candidateGroup']='forest1-29';mappings.append(dict(id=c['id'],mask=s['mask'],entry=e['id'],unityTile=e.get('unityTile')))
write('Rest-candidate-target-world.json',rest);write('Crossroad-bottom-candidate-native.json',cross);write('new-tile-mapping.json',mappings)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns)
def pair(*ds):return dict(maps=sum([copy.deepcopy(d['maps']) for d in ds],[]),sprites=sum([copy.deepcopy(d['sprites']) for d in ds],[]))
def render(d,fr,s=24):
 d=copy.deepcopy(d)
 for obj in d['maps']+d['sprites']:obj['layerValue']=0
 for obj in d['sprites']:
  if obj.get('source',{}).get('source')=='Assets/Prefab/Temp/ReBirthArea.prefab':obj['enabled']=False
 ns['S']=s;return ns['render'](d,fr)
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
def board(n,title,a,b,labels,footer):
 w,h=a.size;im=Image.new('RGB',(2*w+60,h+155),'#10171d');g=ImageDraw.Draw(im);g.text((20,12),title,font=font(25),fill='#e5ece7')
 for x,p,l in [(20,a,labels[0]),(w+40,b,labels[1])]:g.text((x,53),l,font=font(19),fill='#c3d8a8');im.paste(p,(x,88))
 g.text((20,h+104),footer,font=font(17),fill='#bac9c7');im.save(E/n)
new=render(rest,[213,103.5,42,24]);new.save(E/'candidate-room.png');old=Image.open(P/'original-room.png');board('comparison.png','休息处 · 老项目原版 / 出口修正候选 r2',old,new,['Mountain 原版','候选 r2 · 上方第4槽，4格出口'],'中央树干、隐藏空间与原上行主线保留；上下接口均为4格。仅本地候选，未写入 Unity / 网页。')
fr=[231,120.5,17,12];oldlocal=render(pair(before,crossbefore),fr,40);local=render(pair(rest,cross),fr,40);oldlocal.save(E/'top-before.png');local.save(E/'top-after.png')
board('top-comparison.png','休息处 Top/3 ↔ 岔路长段 Bottom/3 · 出口修正',oldlocal,local,['修正前 · 旧6格口偏左5格','候选 r2 · 新4格口，补单向踏板'],'上：下一关底部局部候选；下：休息处。其余岔路长段尚未适配，未宣称试玩通过。')
ann=local.copy();g=ImageDraw.Draw(ann);xy=lambda x,y:((x-fr[0])*40,(fr[1]+fr[3]-y)*40)
g.line([xy(231,127.5),xy(248,127.5)],fill='#9dab9c',width=2);g.line([xy(240,127.5),xy(244,127.5)],fill='#f2cf80',width=4);g.text(xy(240.1,127.3),'4格口',font=font(17),fill='#f2cf80');g.text(xy(231.3,128.4),'下一关底口候选',font=font(16),fill='#dfe9d8');g.text(xy(231.3,127.3),'休息处',font=font(16),fill='#dfe9d8');g.text(xy(239,124.1),'原平台保留',font=font(15),fill='#b6d596');ann.save(E/'top-annotated.png')
write('source-fingerprints.json',{str(p.relative_to(R)):hashlib.sha256(p.read_bytes()).hexdigest() for p in [P/'candidate-target-world.json',P/'candidate-plan.json',A/'forest-source-geometry.json']})
print('R2 rendered',len(mappings),'native 10x10 rule tiles')
