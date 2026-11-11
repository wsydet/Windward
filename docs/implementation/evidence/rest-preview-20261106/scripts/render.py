from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageChops
import json,copy,hashlib,collections
R=Path.cwd();E=R/'docs/implementation/evidence/rest-preview-20261106';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';RID='forest/572031565'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
source=read(A/'forest-source-geometry.json');cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');matches=read(E/'exact-matches.json');rules={r['id']:r for r in read(E/'rule-selection.json')};audit=read(E/'source-audit.json')
entries={(l['id'],e['id']):e for l in cat['libraries']+cat['manualGroups'] for e in l['entries']};cache={};records=[];pending=[]
def replace(c,e):
 old=copy.deepcopy(c);p=R/e['unitySprite']
 if str(p) not in cache:cache[str(p)]=Image.open(p).size
 w,h=cache[str(p)];x,y,sw,sh=e['rectBottomLeft'];old['texture']=str(p);old['uv']=[[x/w,(y+sh)/h],[(x+sw)/w,(y+sh)/h],[x/w,y/h],[(x+sw)/w,y/h]];old['sprite']=e['targetSprite'];old['candidateAtlas']=e['atlas'];old['candidateEntry']=e['id'];old['candidateRect']=e['rectBottomLeft'];return old
candidate=copy.deepcopy(source);moss=[]
for m in candidate['maps']:
 if not m['id'].startswith(RID+'/'):continue
 out=[]
 for c in m['cells']:
  rule=rules.get(c['id']);match=matches.get(c['id'],[])
  if m['name']=='Ground':
   decor=next((q for q in match if q['group']=='forest-moss-bright'),None)
   if decor:
    v=replace(c,decor['record']);v['id']=c['id']+':moss-overlay';v['sourceBodyCell']=c['id'];moss.append(v)
    records.append(dict(id=v['id'],mode='body-moss-separated-overlay',group=decor['group'],entry=decor['entry'],sourceBodyCell=c['id']))
  if rule and rule['unsupported'] is None:
   e=entries[(rule['group'],rule['entry'])];out.append(replace(c,e));records.append({**rule,'mode':'rule-suite','atlas':e['unitySprite'],'atlasRect':e['rectBottomLeft']})
  elif m['name']=='Collsion':out.append(c)
  elif match:
   pick=next((q for q in match if q['group']==(rule or {}).get('group')),match[0]);out.append(replace(c,pick['record']));records.append(dict(id=c['id'],mode='pixel-identical-atlas',group=pick['group'],entry=pick['entry']))
   if rule:pending.append(dict(id=c['id'],reason='29-shape-unsupported-preserved-original-pixels',mask=rule['unsupported']))
  else:
   out.append(c);pending.append(dict(id=c['id'],reason='original-slice-preserved',source=c['texture'],sprite=c['sprite']))
 m['cells']=out
 if m['name']=='Ground':m['order']=0
 elif m['name']=='Background1':m['order']=-298
 elif m['name']=='Background2':m['order']=-299
 elif m['name']=='Tilemap':m['order']=-50
 elif m['name'].startswith('Grass'):m['order']=100
 elif m['name']=='Platform':m['order']=10
 elif m['name']=='Secret':m['order']=450
candidate['maps'].append(dict(id=RID+'/candidate-moss-overlay',name='Moss overlay',active=True,enabled=True,order=100,cells=moss))
# The source pickup's prefab context is separate, but its Transform chain places it in this room.
for s in candidate['sprites']:
 if s['name'].startswith('LevelChip-Rest/'):
  if s['source']['source'].endswith('/Pugy.prefab') or s['source']['source'].endswith('/BrokenStone.prefab'):s['order']=200
# Render only nearby geometry, retain all owned cells (including original out-of-view background).
def nearby(v):
 vs=v.get('vertices',[])
 return bool(vs) and max(p[0] for p in vs)>201 and min(p[0] for p in vs)<245 and max(p[1] for p in vs)>92 and min(p[1] for p in vs)<121
def reduce(d):
 q=copy.deepcopy(d)
 q['maps']=[{**m,'cells':m['cells'] if m['id'].startswith(RID+'/') else [c for c in m['cells'] if nearby(c)]} for m in q['maps']]
 q['maps']=[m for m in q['maps'] if m['cells'] or m['id'].startswith(RID+'/')]
 q['sprites']=[s for s in q['sprites'] if nearby(s)]
 for s in q['sprites']:
  if s['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':s['enabled']=False
 return q
source=reduce(source);candidate=reduce(candidate)
ns={};exec((A/'pixel-renderer.py').read_text(encoding='utf-8'),ns);ns['S']=24;frame=audit['frame']
original=ns['render'](source,frame);im=ns['render'](candidate,frame)
original.save(E/'original.png');im.save(E/'candidate.png')
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
b=Image.new('RGB',(2064,720),'#10171d');g=ImageDraw.Draw(b)
g.text((20,12),'休息处 · Mountain 原版 / 新瓦片候选',font=font(27),fill='#e4eceb')
g.text((20,58),'老项目原始场景 · 静态复原',font=font(21),fill='#bdcbd1');g.text((1052,58),'新瓦片候选 · 玩法布局保持',font=font(21),fill='#c6dda1')
b.paste(original,(20,94));b.paste(im,(1052,94));g.text((20,683),'同尺度、同世界取景；原路线、树干、隐藏墙与休息区保持。仅本地候选。',font=font(18),fill='#b6c3ca');b.save(E/'comparison.png')
# Large crop of the reward pillar and lower approach, without painting annotations onto the candidate.
detail=Image.new('RGB',(1480,660),'#10171d');g=ImageDraw.Draw(detail)
for x,pic,label in [(20,original,'原版'),(750,im,'候选')]:
 crop=pic.crop((2*24,5*24,20*24,21*24)).resize((702,624),Image.Resampling.NEAREST);detail.paste(crop,(x,34));g.text((x,2),label,font=font(22),fill='#c6dda1')
detail.save(E/'detail.png')
for name,d in [('original-native.json',source),('candidate-native.json',candidate),('candidate-mapping.json',dict(records=records,pending=pending))]:(E/name).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
print('mapped',len(records),'pending',collections.Counter(x['reason'] for x in pending),'diffBounds',ImageChops.difference(original,im).getbbox())

cutaway=copy.deepcopy(candidate)
for m in cutaway['maps']:
 if m['id'].startswith(RID+'/') and m['name']=='Secret':m['enabled']=False
ns['render'](cutaway,frame).save(E/'candidate-hidden-wall-revealed.png')
