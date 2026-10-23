"""Rebuild original Bounce/Rest exit geometry input. Mountain is read-only."""
import hashlib, json, re, yaml
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
OLD=ROOT.parent/'Mountain'
paths=['forest-48d7957163bf8983','forest-766e3a576008b1f5','forest-1a7d09bc408e6269']
inputs=[]; platforms=[]; boxes=[]
identity={f'e{i}{j}':int(i==j) for i in range(4) for j in range(4)}
for index,name in enumerate(paths):
 p=ROOT/'Migration/Mountain/TilemapInstances'/f'{name}.json'
 d=json.loads(p.read_text(encoding='utf-8-sig'))
 inputs.append({'path':p.relative_to(ROOT).as_posix(),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
 assert all(d['worldMatrix'][i][j]==int(i==j) for i in range(3) for j in range(3))
 for cell in d['cells']:
  a=cell['worldAnchor'];x,y=a['x'],a['y']
  if index==1:
   if x<216 and y<102: boxes.append({'x':x,'y':y,'width':1,'height':1})
  elif index==0 or y<96:
   c=d['effectiveConfiguration']; ind=cell['indices']
   prefab=c['m_TileObjectToInstantiateArray'][ind['m_TileObjectToInstantiateIndex']]['m_Data']
   assert prefab['guid']=='68f00d58e3ade574786049a638e4ce6f'
   assert c['m_TileMatrixArray'][ind['m_TileMatrixIndex']]['m_Data']==identity
   assert c['m_TileOrientationMatrix']==identity
   platforms.append({'id':d['id']+'/'+str(cell['cell']),'worldOrigin':a})
assert len(platforms)==6 and len(boxes)==37
sources=[]
for name in ['Assets/Prefab/platform_5.prefab','Assets/Art/Platform/RightPlatform.asset']:
 p=OLD/name;sources.append({'path':name,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
# Confirm source collider contract rather than deriving geometry from its renderer.
text=(OLD/'Assets/Prefab/platform_5.prefab').read_text(encoding='utf-8-sig')
heads=list(re.finditer(r'^--- !u!(\d+) &(-?\d+)\r?$',text,re.M))
blocks={int(h[1]):next(iter(yaml.safe_load(text[h.end():heads[i+1].start() if i+1<len(heads) else len(text)]).values())) for i,h in enumerate(heads)}
assert blocks[61]['m_Size']=={'x':1,'y':.3}
assert blocks[61]['m_Offset']=={'x':0,'y':.35}
assert blocks[61]['m_UsedByEffector'] and not blocks[61]['m_IsTrigger']
assert blocks[251]['m_UseOneWay'] and blocks[251]['m_SurfaceArc']==179.5
assert not blocks[212]['m_Enabled'] and 50 not in blocks
result={'scope' :'Original Bounce two generated supports and Rest entrance crop; geometric connection only, not S4','inputs':inputs,'platforms':platforms,'boxes':boxes,'sources':sources}
(ROOT/'Migration/Mountain/s3-bounce-exit-extension.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('6 original one-way cells; 37 original Rest entrance cells; identity transforms and serialized prefab references verified')
