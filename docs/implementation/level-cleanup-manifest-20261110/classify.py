import pathlib,json,re,collections
O=pathlib.Path('docs/implementation/level-cleanup-manifest-20261110');
def read(p):
 v=json.loads(p.read_text(encoding='utf-8'));return json.loads(__import__('gzip').decompress((p.parent/v['gzip']).read_bytes())) if isinstance(v,dict) and 'gzip' in v else v
assets=read(O/'dependencies.json');biz=read(O/'business-assets.json');by={x['path']:x for x in assets};bs={x['path']:x for x in biz};r=json.loads((O/'current-roots.json').read_text(encoding='utf-8'));old=json.loads(pathlib.Path('docs/implementation/art-cleanup-20261110/roots.json').read_text(encoding='utf-8'));rooms={x['room'] for c in r['chapters'] for x in c['rooms']}|{r['approach']['room']};scenes={x['scene'] for c in r['chapters'] for x in c['rooms']}|{r['approach']['scene']};idmap={bs[p]['fields']['_roomId']:p for p in rooms};alias={};equiv=[]
for p,x in bs.items():
 if x['type']!='WindwardRoomDefinition' or p in rooms:continue
 q=idmap.get(x['fields'].get('_roomId'))
 if q and bs[q]['fields']==x['fields']:alias[p]=q;equiv.append({'old':p,'new':q,'reason':'loaded serialized fields identical'})
for p,x in bs.items():
 if x['type']!='WindwardRoomGraph' or p in {c['graph'] for c in r['chapters']}:continue
 f={k:alias.get(v,v) if isinstance(v,str) else v for k,v in x['fields'].items()}
 for c in r['chapters']:
  if f==bs[c['graph']]['fields']:alias[p]=c['graph'];equiv.append({'old':p,'new':c['graph'],'reason':'all serialized fields identical after canonical room references'})
def deps(p):
 out=set(by.get(p,{}).get('dependencies',[]))-{p}
 for k,v in bs.get(p,{}).get('fields',{}).items():
  if k in ['_scenePath','_contentScenePath'] and v in by:out.add(v)
 return {alias.get(x,x) for x in out}
def closure(roots):
 seen=set();todo=list(roots)
 while todo:
  p=todo.pop();p=alias.get(p,p)
  if p in seen:continue
  seen.add(p);todo.extend(deps(p)-seen)
 return seen
scope={p for p in by if p.startswith(('Assets/Game/Development/Windward/','Assets/Game/Levels/Windward/'))};baseRoots=set(by)-scope
roots=baseRoots|rooms|scenes|{r['menu'],r['route'],r['approach']['review']}|{x['path'] for x in r['buildScenes'] if x['enabled']};rejected=[]
for p in old['retainedTestRoots']:
 if p not in by:continue
 s=closure({p});extra=[q for q in s if bs.get(q,{}).get('type')=='WindwardRoomDefinition' and q not in rooms]
 extraS=[q for q in s if by.get(q,{}).get('type')=='UnityEditor.SceneAsset' and q in scope and q not in scenes and q not in {c['host'] for c in r['chapters']}]
 if extra or extraS:rejected.append({'path':p,'extraRooms':extra,'extraScenes':extraS})
 else:roots.add(alias.get(p,p))
# protect source/provenance, editor palettes, current immutable design inputs
sourceRoots={p for p in scope if pathlib.PurePosixPath(p).suffix.lower() in {'.json','.md','.txt','.csv','.yaml','.yml','.py','.html','.js','.ts','.zip'} or p.startswith('Assets/Game/Development/Windward/OriginalRoomReferences20261109/')}
palettes={p for p in scope if any(p.startswith(d+'/') for d in old['editorPaletteDirectories'])}|set(old['editorCatalogs'])
roots|=sourceRoots|palettes
seen=closure(roots)
extraR=[p for p in seen if bs.get(p,{}).get('type')=='WindwardRoomDefinition' and p not in rooms];extraS=[p for p in seen if by.get(p,{}).get('type')=='UnityEditor.SceneAsset' and p in scope and p not in scenes and p not in {c['host'] for c in r['chapters']}]
print('alias',len(alias),'keepers',len(seen),'candidates',len(scope-seen),'extraRooms',len(extraR),'extraScenes',len(extraS),'rejectedRoot',len(rejected));print('extraR',extraR[:8]);print('extraS',extraS[:8]);print('candidatetypes',collections.Counter(bs.get(p,{}).get('type',by[p]['type']) for p in scope-seen).most_common(15))
config={'scope':sorted(scope),'explicitRooms':sorted(rooms),'explicitScenes':sorted(scenes),'roots':sorted(roots),'sourceRoots':sorted(sourceRoots),'paletteRoots':sorted(palettes),'keep':sorted(seen),'aliases':alias,'equivalence':equiv,'rejectedTestRoots':rejected,'extraRooms':extraR,'extraScenes':extraS};(O/'classification-input.json').write_text(json.dumps(config,ensure_ascii=False,indent=2),encoding='utf-8')
