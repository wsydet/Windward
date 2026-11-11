"""Join resolved source data for formal S4 authoring; never edits Mountain or existing candidates."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib, json, math, pathlib, re, shutil
ROOT=pathlib.Path(__file__).resolve().parents[1]
OLD=pathlib.Path('C:/Users/wuyu/My/Mountain')
B=ROOT/'Migration/Mountain'
def read(name): return json.loads((B/name).read_text(encoding='utf-8-sig'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
visual=read('visual-source-catalog.json'); index=read('tilemap-instance-catalog.json')
tiles={t['source']:t['configuration'] for t in visual['tileAssets']}
objects=read('room-reconstruction-catalog.json')['objects']
secret_maps={o['associatedTilemapId'] for o in objects if o['kind']=='secret-wall'}
plan={'schemaVersion':1,'scope':'Formal S4 assembly input; runtime acceptance separate','levels':read('s4-flow-source-plan.json')['levels'],
      'checkpoints':read('s4-flow-source-plan.json')['checkpoints'],'maps':[],'supports':[],'mechanisms':[], 'unresolvedVisualCells':[], 'textures':[]}
guids={}
for p in (ROOT/'Assets').rglob('*.meta'):
 m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig',errors='replace'),re.M)
 if m: guids[m[1]]=p.with_suffix('')
needed=set()
for e in index['maps']:
 p=ROOT/e['path']; assert sha(p)==e['sha256'],p
 d=json.loads(p.read_text(encoding='utf-8-sig'))
 if d['id'] in secret_maps: continue # Reuse the already-authored fading prefab once.
 cfg=d['effectiveConfiguration']; cells=[]
 for c in d['cells']:
  ix=c['indices']; ref=cfg['m_TileSpriteArray'][ix['m_TileSpriteIndex']]['m_Data']; tc=tiles.get(c['tileSource'],{})
  sprite=ref.get('guid',''); fid=str(ref.get('fileID',0))
  if not sprite and fid!='0': plan['unresolvedVisualCells'].append({'map':d['id'],'cell':c['cell'],'spriteFileId':fid})
  if sprite: needed.add(sprite)
  cells.append({'cell':c['cell'],'spriteGuid':sprite,'spriteFileId':fid,
    'matrix':cfg['m_TileMatrixArray'][ix['m_TileMatrixIndex']]['m_Data'],
    'color':cfg['m_TileColorArray'][ix['m_TileColorIndex']]['m_Data'],
    'colliderType':tc.get('m_ColliderType',tc.get('m_DefaultColliderType',0))})
  prefab=tc.get('m_DefaultGameObject',{}).get('guid')
  if prefab:
   assert prefab=='68f00d58e3ade574786049a638e4ce6f',prefab
   # Existing blueprint proved identity rule transforms and source platform geometry.
   assert all(abs(d['worldMatrix'][r][k]-(1 if r==k else 0))<1e-6 for r in range(3) for k in range(3))
   plan['supports'].append({'id':d['id']+'/spawn-'+','.join(map(str,c['cell'])),'levelId':d['levelId'],
      'position':c['worldAnchor'],'active':d['activeInHierarchy'] and d['tilemapEnabled']})
 render=d['renderers'][0]['configuration'] if d['renderers'] else {}
 cols=[x['configuration'] for x in d['tilemapColliders'] if x['configuration'].get('m_Enabled',1)]
 plan['maps'].append({'id':d['id'],'levelId':d['levelId'],'matrix':d['worldMatrix'],
   'active':d['activeInHierarchy'] and d['tilemapEnabled'],'renderer':bool(render.get('m_Enabled',0)),
   'sortingOrder':render.get('m_SortingOrder',0),'color':cfg['m_Color'],'anchor':cfg['m_TileAnchor'],
   'solid':'solid' in d['roleFromEnabledComponents'],'trigger':'trigger' in d['roleFromEnabledComponents'],
   'collider':cols[0] if cols else None,'cells':cells})
for t in visual['textures']:
 if t['sourceGuid'] not in needed: continue
 src=OLD/t['source']; assert sha(src)==t['sha256']
 existing=guids.get(t['sourceGuid'])
 if existing:
  assert sha(existing)==sha(src),('GUID collision with different bytes',str(existing))
  target=existing
 else:
  target=ROOT/'Assets/GameResource/Windward/Art/SourcePreserved/Mountain'/t['source'].removeprefix('Assets/')
  target.parent.mkdir(parents=True,exist_ok=True)
  if target.exists(): assert sha(target)==sha(src)
  else: shutil.copyfile(src,target)
  meta=target.with_name(target.name+'.meta')
  if not meta.exists(): shutil.copyfile(src.with_name(src.name+'.meta'),meta)
 plan['textures'].append({'source':t['source'],'path':target.relative_to(ROOT).as_posix(),'guid':t['sourceGuid'],'sha256':sha(src)})
mech=read('mechanism-source-catalog.json')['mechanisms']+read('mushroom-secret-wall-catalog.json')['items']
base='Assets/Game/Development/Windward/'
for x in mech:
 kind=x['kind']; name=x['id'].replace('/','_')+'.prefab'
 if kind=='collapsing-platform': prefab=base+'CollapseSources/'+name
 elif kind=='secret-wall': prefab=base+'SecretWalls/'+name
 elif kind=='dandelion': prefab=base+'WindwardDandelionCandidate.prefab'
 elif kind in ('cloud','wind-machine'): prefab=base+'Carriers/Windward'+('Cloud' if kind=='cloud' else 'Mantis')+'OriginalPresentation.prefab'
 elif kind=='directional-mushroom': prefab=base+'MushroomTailCandidate/WindwardMushroom'+x['direction'].title()+'.prefab'
 else: raise ValueError(kind)
 assert (ROOT/prefab).exists(),prefab
 # Resolved chain is applied as a complete matrix, retaining rotation and negative scales.
 plan['mechanisms'].append({'id':x['id'],'levelId':x['levelId'],'kind':kind,'prefab':prefab,
   'active':x['activeInHierarchy'],'enabled':x['scriptEnabled'],'chain':[{k:n[k] for k in ('position','rotation','scale')} for n in x['transformChain']],
   'configuration':x['configuration'],'position':x['worldPosition']})
assert len({x['id'] for x in plan['mechanisms']})==len(plan['mechanisms'])
# Reuse only resolver definitions, not its historical report-writing main routine.
resolver=ROOT/'Tools/Resolve-WindwardCameraCheckpoints.py'
api={'__file__':str(resolver)}
exec(compile(resolver.read_text(encoding='utf-8').split('records=[];counts={}')[0],str(resolver),'exec'),api)
plan['hazards']=[]
for level,path in api['scenes'].items():
 for ctx in api['walk'](api['Context'](path,level)):
  for ident,block in ctx.blocks.items():
   if block['type']!=1 or block['stripped']:continue
   go=ctx.obj(ident)
   if go[2].get('m_TagString')!='Danger':continue
   tr=api['transform'](go)
   for comp in api['components'](go):
    if comp[0].blocks[comp[1]]['type']==61:
     shape=api['box'](comp,tr)
     plan['hazards'].append({'id':ctx.key+'/danger-'+str(comp[1]),'levelId':level,**shape})
plan['hazardSources']=[{'path':p,'sha256':h} for p,h in sorted(api['HASHES'].items())]
out=B/'s4-formal-assembly-plan.json'; out.write_text(json.dumps(plan,ensure_ascii=False,allow_nan=False,separators=(',',':')),encoding='utf-8')
print(json.dumps({'maps':len(plan['maps']),'cells':sum(len(m['cells']) for m in plan['maps']),'supports':len(plan['supports']),'mechanisms':len(plan['mechanisms']),'hazards':len(plan['hazards']),'textures':len(plan['textures']),'unresolvedVisualCells':len(plan['unresolvedVisualCells'])}))
