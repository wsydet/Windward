from pathlib import Path
from PIL import Image
import json,hashlib,collections,copy
R=Path.cwd();E=R/'docs/implementation/evidence/between-wall-dandelion-preview-20261107';A=R/'docs/implementation/evidence/mountain-original-atlas-20261106';OLD=R.parent/'Mountain';RID='forest/1399359012'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
cat=read(R/'Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json');source=read(A/'forest-source-geometry.json');rc=read(R/'Migration/Mountain/room-reconstruction-catalog.json');room=next(r for r in rc['rooms'] if r['id']==RID)
# Freeze actual project state before preparing this independent image candidate.
D=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data';paths=list((R/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031').rglob('*.unity'))+list((R/'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031').rglob('*.asset'))+list(D.glob('*.json'))+list((R/'Assets/GameResource/Windward/ArtAtlases').glob('*'))
(E/'protected-before.json').write_text(json.dumps({str(p.relative_to(R)).replace('\\','/'):sha(p) for p in paths if p.is_file()},indent=2),encoding='utf-8')
audit=read(A/'source-audit.json');verified={}
for p,h in audit['sourceFiles'].items():
 if p.startswith('Library/'):continue
 assert sha(OLD/p)==h,p;verified[p]=h
cache={}
def image(p):
 if str(p) not in cache:cache[str(p)]=Image.open(p).convert('RGBA')
 return cache[str(p)]
def sig(im):return (im.size,im.convert('RGBa').tobytes())
exact=collections.defaultdict(list)
for lib in cat['libraries']+cat['manualGroups']:
 for e in lib['entries']:
  im=image(R/e['unitySprite']);x,y,w,h=e['rectBottomLeft'];crop=im.crop((x,im.height-y-h,x+w,im.height-y))
  exact[sig(crop)].append(dict(group=lib['id'],entry=e['id'],record=e,category=lib.get('category'),visualRole=e.get('visualRole')))
own=[m for m in source['maps'] if m['id'].startswith(RID+'/')];materials=collections.Counter();matches={};records=[]
for m in own:
 for c in m['cells']:
  im=image(c['texture']);uv=c['uv'];box=(round(min(q[0] for q in uv)*im.width),round((1-max(q[1] for q in uv))*im.height),round(max(q[0] for q in uv)*im.width),round((1-min(q[1] for q in uv))*im.height));crop=im.crop(box)
  matches[c['id']]=exact.get(sig(crop),[])
  if m['name']=='Ground':materials[Path(c['texture']).stem]+=1
  vs=c['vertices'];x=min(v[0] for v in vs);y=min(v[1] for v in vs)
  records.append(dict(id=c['id'],map=m['name'],cell=c['cell'],x=x,y=y,w=max(v[0] for v in vs)-x,h=max(v[1] for v in vs)-y,sourceTexture=Path(c['texture']).name,sourceSprite=c['sprite'],exact=[{'group':e['group'],'entry':e['entry']} for e in matches[c['id']]]))
# Other source rooms are context only, and must not drive new candidate edits.
objects=[o for o in rc['objects'] if o.get('roomId')==RID]
evidence=dict(sourceRoom=RID,sourceRoomRoot=room['sourceRoot'],maps=room['maps'],objects=objects,materials=dict(materials),frame=[242,93.75,42,48],originalFramePurpose='same-scale image crop, not an adopted RoomDefinition',sourceVerified=verified)
for name,d in [('source-audit.json',evidence),('source-cells.json',records),('exact-matches.json',matches)]:
 (E/name).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
print('source',dict(materials),'objects',[(o['kind'],o.get('position')) for o in objects],flush=True)
