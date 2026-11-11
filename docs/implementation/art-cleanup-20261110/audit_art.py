"""Static planning only. Never changes/deletes Assets, maps, drafts, packages or bindings.
Inputs are read-only Unity MCP exports. All outputs remain in this docs folder.
"""
from pathlib import Path
from collections import defaultdict, Counter, deque
import json,gzip,re,hashlib,os,subprocess
from urllib.parse import unquote

ROOT=Path(__file__).resolve().parents[3];OUT=Path(__file__).resolve().parent
LA='Assets/Game/Development/Windward/LevelAuthoring/'
DEV='Assets/Game/Development/Windward/'
OLD_NAMES={'RoomProduct20261028','RoomCoverage20261028','ForestEntrance20261028','ForestBranch20261029','ForestCanopy20261029','ForestRidge20261029','ForestFork20261029','ForestHub20261029','ForestJunction20261029','ForestWest20261030','ForestWestPorts20261030','ForestTravelUpper20261030','ForestCrown20261030','ForestCrownOpenings20261030','AllThemes20261030','CoreModuleV4_20261101','ViewportSeamsV5_20261101','OriginalPortPair20261101','CameraRoomPreflight20261028','ForestAbilityMigration20261031'}
ART_TYPES={'UnityEngine.Texture2D','UnityEngine.Sprite','UnityEngine.Tilemaps.Tile','Ember.LevelAuthoring.EmberTerrainTile','Ember.LevelAuthoring.Editor.EmberLevelMaterial','UnityEngine.Material','UnityEngine.GameObject','UnityEngine.AnimationClip','UnityEditor.Animations.AnimatorController'}
def load(p):
 q=ROOT/p;j=json.loads(q.read_text(encoding='utf-8-sig'))
 if isinstance(j,dict) and 'compressed' in j:
  with gzip.open(q.parent/j['compressed'],'rt',encoding='utf-8') as z:return json.load(z)
 return j
def save(n,v):
 p=OUT/n
 if n.endswith('.gz'):
  with gzip.open(p,'wt',encoding='utf-8') as z:json.dump(v,z,ensure_ascii=False)
 else:p.write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def asset_file(p):
 q=ROOT/p
 return Path('\\\\?\\'+str(q)) if os.name=='nt' else q
def sha(p):return hashlib.sha256(asset_file(p).read_bytes()).hexdigest()
rows=[]
for p in sorted(OUT.glob('dependencies-*.json')):rows+=load(p.relative_to(ROOT))
by={r['path']:r for r in rows};guid={r['guid']:r['path'] for r in rows};business=load(OUT.relative_to(ROOT)/'business-assets.json');biz={r['path']:r for r in business}
assert len(by)==17464 and len(rows)==len(by),'Incomplete/duplicate dependency export'
deps={p:set(r['dependencies'])-{p} for p,r in by.items()};semantic=[]
for r in business:
 for k in ['_scenePath','_contentScenePath']:
  v=r['fields'].get(k)
  if v in by:deps[r['path']].add(v);semantic.append({'source':r['path'],'field':k,'target':v})

print('Hashing assets and scanning serialized paths',flush=True)
baseline=[];serialized_paths=[];guid_users=defaultdict(set)
for p,r in by.items():
 q=asset_file(p)
 if not q.is_file():continue
 b=q.read_bytes();mp=asset_file(p+'.meta');mb=mp.read_bytes() if mp.exists() else b''
 baseline.append({'path':p,'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b),'metaSha256':hashlib.sha256(mb).hexdigest() if mb else None,'metaBytes':len(mb)})
 if q.suffix.lower() in {'.asset','.prefab','.unity'}:
  s=b.decode('utf-8-sig',errors='replace')
  for value in re.findall(r'^\s+\w+:\s*[\"\']?(Assets/[^\r\n\"\']+)',s,re.M):
   value=value.strip()
   if value in by and value!=p:deps[p].add(value);serialized_paths.append({'source':p,'target':value})
  for g in set(re.findall(r'guid:\s*([a-f0-9]{32})',s)):
   if g in guid:deps[p].add(guid[g]);guid_users[guid[g]].add(p)
 # Importer secondary references can be missed by textual asset scans.
 for g in set(re.findall(rb'guid:\s*([a-f0-9]{32})',mb)):
  target=guid.get(g.decode())
  if target and target!=p:deps[p].add(target)
 deps[p].discard(p)
baseline_by={r['path']:r for r in baseline};save('baseline-assets.json.gz',baseline)

def closure(roots):
 parent={};q=deque()
 for r in sorted(set(roots)):
  if r in by:parent[r]=None;q.append(r)
 while q:
  p=q.popleft()
  for v in sorted(deps.get(p,())):
   if v in by and v not in parent:parent[v]=p;q.append(v)
 return parent
def chain(p,parent):
 result=[p]
 while parent.get(result[-1]) is not None:result.append(parent[result[-1]])
 return list(reversed(result))
graphs=[LA+'ConnectionClosure20261031/'+t+'/'+t+'_Graph.asset' for t in ['Prologue','Forest','Summit']]
rooms={v for p in graphs for k,v in biz[p]['fields'].items() if re.fullmatch(r'nodes.Array.data\[\d+\].room',k)}
scenes={biz[p]['fields']['_contentScenePath'] for p in rooms}
assert len(rooms)==32 and len(scenes)==32
latest_scene=closure(scenes);latest_edit=closure(set(graphs)|rooms)
formal_roots={p for p in by if p.startswith('Assets/Game/Levels/Windward/') and p.endswith('Level.asset')}
formal_roots.update(p for p in by if '/Resources/' in p)
build=ROOT/'ProjectSettings/EditorBuildSettings.asset'
formal_roots.update(re.findall(r'^\s+path: (Assets/[^\r\n]+)',build.read_text(encoding='utf-8-sig'),re.M))
formal=closure(formal_roots)
testing_roots={p for p in biz if p.startswith((LA+'Passability20261107/',LA+'IntegerGridV6_20261102/',LA+'ConnectionClosure20261031/Chapters/'))}
testing_roots.update(p for p in biz if p.startswith(LA+'ConnectionClosure20261031/Forest/FallingMantisApproach/'))
testing=closure(testing_roots)

# Literal code paths are evidence of editor/dynamic use, not proof of current runtime use.
code_exact=defaultdict(set);code_prefix=defaultdict(set);code_literals=[]
for p in ROOT.joinpath('Assets/Game').rglob('*.cs'):
 s=p.read_text(encoding='utf-8-sig',errors='replace');rel=p.relative_to(ROOT).as_posix()
 for value in set(re.findall(r'"(Assets/[^"\r\n]+)"',s)):
  value=value.replace('\\','/').rstrip('/')
  code_literals.append({'source':rel,'literal':value})
  if value in by:code_exact[value].add(rel)
  elif (ROOT/value).is_dir():
   for x in by:
    if x.startswith(value+'/'):code_prefix[x].add(rel)
 # Hard-coded GUIDs are occasionally used for editor source resolution.
 for g in set(re.findall(r'\b[a-f0-9]{32}\b',s)):
  if g in guid:code_exact[guid[g]].add(rel)

print('Resolving live authoring catalogs',flush=True)
catalog_roots=set();catalog_users=defaultdict(set);palette_dirs=set();catalogs=[]
catpaths=list(ROOT.joinpath(DEV).glob('*/catalog.json'))+[ROOT/(DEV+'TerrainRules20261102/terrain-rules.json')]
def visit(v,src,key=''):
 if isinstance(v,dict):
  for k,x in v.items():visit(x,src,k)
 elif isinstance(v,list):
  for x in v:visit(x,src,key)
 elif isinstance(v,str):
  if v in by:catalog_roots.add(v);catalog_users[v].add(src)
  elif v.startswith('Assets/') and (ROOT/v).is_dir() and key=='unityRoot':palette_dirs.add(v+'/Tiles');palette_dirs.add(v+'/Materials')
  m=re.match(r'^([a-f0-9]{32}):[-0-9]+$',v)
  if m and m[1] in guid:catalog_roots.add(guid[m[1]]);catalog_users[guid[m[1]]].add(src)
for p in catpaths:
 if not p.is_file():continue
 rel=p.relative_to(ROOT).as_posix();catalogs.append(rel);catalog_roots.add(rel);visit(json.loads(p.read_text(encoding='utf-8-sig')),rel)
 # Legacy palettes support parameterized seed/manual paths even when not in current scenes.
 if p.name=='catalog.json':palette_dirs.update([p.parent.relative_to(ROOT).as_posix()+'/Tiles',p.parent.relative_to(ROOT).as_posix()+'/Materials'])
for d in palette_dirs:catalog_roots.update(p for p in by if p.startswith(d+'/') and '/ConnectionPolicyV2/' not in p)
catalog=closure(catalog_roots|set(code_exact))
source_roots={p for p in by if p.startswith(DEV+'OriginalRoomReferences20261109/')}
source=closure(source_roots)
keep_sets={'latest-scene':latest_scene,'latest-edit':latest_edit,'formal-and-resources':formal,'retained-test-and-approach':testing,'editor-catalog-and-literal':catalog,'original-reference':source}
keep=set().union(*(set(v) for v in keep_sets.values()))
incoming=defaultdict(set)
for p,ds in deps.items():
 for d in ds:incoming[d].add(p)

oldmap={p for p in by if p.startswith(LA) and p[len(LA):].split('/')[0] in OLD_NAMES and p not in keep and not p.endswith('.json') and '/RoomPreviews/' not in p}
oldpreviewscenes={p for p in by if p.endswith('.unity') and p.startswith((DEV+'NewTileScenes20261105/',DEV+'ArtMigrationPreview20261105/')) and p not in keep}
oldmap|=oldpreviewscenes
previews={p for p in by if '/RoomPreviews/' in p and p.endswith('.png') and p not in keep}
art={p for p,r in by.items() if r['type'] in ART_TYPES and p.startswith((DEV,'Assets/Game/Levels/Windward/Tiles/','Assets/GameResource/Levels/Mountain/','Assets/GameResource/Windward/ArtAtlases/')) and p not in keep and p not in oldmap and p not in previews and not p.endswith('.unity')}
# Never nominate source catalogs/mapping records, code, or original comparison materials.
candidates=oldmap|previews|art
candidate_groups={p:'D2-intermediate-map' for p in oldmap};candidate_groups.update({p:'D3-obsolete-preview' for p in previews});candidate_groups.update({p:'D1-unused-art' for p in art})

# Scan explicit paths and resolvable relative links. Avoid a huge alternation of
# thousands of basenames: duplicate names aren't evidence of the same file.
print('Checking documentary and web source links',flush=True)
doc_users=defaultdict(set);web_users=defaultdict(set)
path_pattern=re.compile(r"Assets/[^\"'\r\n<>]*?\.(?:asset|png|prefab|unity|mat|anim|controller|psd|jpg|jpeg|tga|spriteatlas)\b")
docscan=0
for top in ['docs','Tools']:
 for dp,ds,fs in os.walk(ROOT/top):
  ds[:]=[d for d in ds if d not in {'.git','node_modules','.next','dist','map-inventory-20261110','art-cleanup-20261110'} and not Path(dp,d).is_junction()]
  for fn in fs:
   q=Path(dp,fn)
   if q.suffix.lower() not in {'.md','.html','.json','.js','.mjs','.ts','.tsx','.py','.ps1','.txt'}:continue
   text=q.read_text(encoding='utf-8-sig',errors='replace');rel=q.relative_to(ROOT).as_posix();docscan+=1
   normalized=unquote(text.replace('\\\\','/').replace('\\','/'))
   found=set(path_pattern.findall(normalized))&candidates
   if q.suffix.lower() in {'.md','.html'}:
    for t in re.findall(r'\]\(([^)]+)\)|(?:src|href)=[\"\']([^\"\']+)',normalized):
     value=(t[0] or t[1]).split('#')[0].strip('<>')
     if not value or '://' in value:continue
     try:p=(q.parent/value).resolve().relative_to(ROOT).as_posix()
     except (ValueError,OSError):continue
     if p in candidates:found.add(p)
   for p in found:
    if rel.startswith('Tools/'):code_exact[p].add(rel)
    else:(web_users if rel.startswith('docs/Tools/') else doc_users)[p].add(rel)
print('Documentary sources checked',docscan,flush=True)

def payload(p):
 b=baseline_by[p];return {'path':p,'guid':by[p]['guid'],'type':by[p]['type'],'sha256':b['sha256'],'bytes':b['bytes'],'metaPath':p+'.meta' if b['metaSha256'] else None,'metaSha256':b['metaSha256'],'metaBytes':b['metaBytes']}
deletes=[];holds=[]
for p in sorted(candidates):
 external=sorted(incoming[p]-candidates);internal=sorted(incoming[p]&candidates)
 # Generic authoring root enumerations can tolerate removal of unused previews.
 # Retain specific old-builder prefix evidence for map/art retirement plans.
 prefixes=set(code_prefix[p]) if p not in previews else set()
 prefixes={x for x in prefixes if not x.endswith('/WindwardAuthoringAssets.cs')}
 code=sorted(code_exact[p]|prefixes);docs=sorted(doc_users[p]);web=sorted(web_users[p]);r=payload(p)
 r.update({'group':candidate_groups[p],'incomingAssetReferences':sorted(incoming[p]),'incomingOutsideProposal':external,'incomingWithinProposal':internal,'codeUsers':code,'documentRecordUsers':docs,'webSourceUsers':web,'latestSceneUsed':False,'formalUsed':False})
 if external or web or code:r['status']='conditional-not-ready';r['reason']='旧调用/保留资产/网页引用尚在，需成组退役和引用修复后另行验证'
 elif docs:r['status']='evidence-linked-hold';r['reason']='现有证据直接引用该文件；先保全或重定向证据，不能直接删除'
 elif internal:r['status']='batch-only';r['reason']='仅提案内其他旧资产引用；须按整包一起处理，不能单删叶资源'
 else:r['status']='isolated-candidate';r['reason']='不在保留运行/编辑/测试/来源集合内，无当前Unity入链或已识别代码/文档/网页路径引用'
 (holds if r['status']=='evidence-linked-hold' else deletes).append(r)

kept_art=[]
for p,r in sorted(by.items()):
 if r['type'] not in ART_TYPES or not p.startswith((DEV,'Assets/Game/Levels/Windward/','Assets/GameResource/Levels/Mountain/','Assets/GameResource/Windward/ArtAtlases/')):continue
 if p not in keep:continue
 cats=[k for k,v in keep_sets.items() if p in v];first=cats[0]
 kept_art.append(dict(payload(p),keepReasons=cats,exampleChain=chain(p,keep_sets[first]),catalogUsers=sorted(catalog_users[p])))

scene_report=[]
for p in sorted(scenes):
 c=closure([p]);arts=[x for x in c if by[x]['type'] in ART_TYPES]
 scene_report.append({'scene':p,'rooms':[r for r in rooms if biz[r]['fields'].get('_contentScenePath')==p],'assetDependencies':len(c),'artAssets':sorted(arts),'typeCounts':dict(Counter(by[x]['type'] for x in arts)),'artDirectories':dict(Counter('/'.join(x.split('/')[:5]) for x in arts))})

# Reuse only explicit regenerable temporary outputs; never walk/delete .utmp or storage.
temp=[]
for p in ROOT.joinpath('Tools/__pycache__').glob('*.pyc'):
 src=p.parent.parent/(p.name.split('.cpython-')[0]+'.py')
 if src.exists():temp.append({'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p.relative_to(ROOT)),'bytes':p.stat().st_size,'group':'D4-python-cache','status':'isolated-candidate','source':src.relative_to(ROOT).as_posix(),'sourceSha256':sha(src.relative_to(ROOT))})
for base in ['docs/Tools/RoomTerrainLabMiaoda/dist']:
 for p in ROOT.joinpath(base).rglob('*'):
  if p.is_file():temp.append({'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p.relative_to(ROOT)),'bytes':p.stat().st_size,'group':'D5-web-build-output','status':'conditional-service-check','reason':'源码构建输出；删除前确认没有本地服务使用并保全整包备份'})
for p in ROOT.joinpath('docs/Tools/RoomTerrainLabMiaoda').glob('*.tsbuildinfo'):
 temp.append({'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p.relative_to(ROOT)),'bytes':p.stat().st_size,'group':'D4-typescript-cache','status':'isolated-candidate','reason':'TypeScript增量构建缓存；源码/tsconfig/lock均保留'})

save('semantic-scene-edges.json',semantic);save('serialized-path-edges.json.gz',serialized_paths)
save('dependencies.json.gz',[dict(r,dependencies=sorted(deps[r['path']])) for r in rows])
save('roots.json',{'latestGraphs':graphs,'latestRooms':sorted(rooms),'latestScenes':sorted(scenes),'formalAndResourcesRoots':sorted(formal_roots),'retainedTestRoots':sorted(testing_roots),'editorCatalogs':catalogs,'editorPaletteDirectories':sorted(palette_dirs),'literalCodePaths':code_literals,'sourceRoot':DEV+'OriginalRoomReferences20261109/'})
save('kept-art.json.gz',kept_art);save('scene-art-usage.json',scene_report);save('delete-manifest.json',deletes+temp);save('evidence-linked-hold.json',holds)
save('keep-membership.json.gz',{p:[k for k,v in keep_sets.items() if p in v] for p in sorted(keep)})
save('source-reference-files.json',[dict(path=p,sha256=baseline_by[p]['sha256'],metaSha256=baseline_by[p]['metaSha256']) for p in sorted(source_roots) if p in baseline_by])
summary={'importedAssets':len(by),'businessAssets':len(business),'latestRooms':len(rooms),'latestScenes':len(scenes),'keepClosure':{k:len(v) for k,v in keep_sets.items()},'keptArtAssets':len(kept_art),'candidateAssetGroups':dict(Counter(r['group'] for r in deletes)),'candidateStatuses':dict(Counter(r['status'] for r in deletes)),'evidenceLinkedHolds':len(holds),'temporaryOutputs':dict(Counter(r['group'] for r in temp)),'proposedAssets':len(deletes),'assetMetaPairs':sum(r['metaPath'] is not None for r in deletes),'proposalBytesIncludingMeta':sum(r['bytes']+r.get('metaBytes',0) for r in deletes+temp),'groupStats':{},'limitations':['No runtime tests, no visual equivalence inference, no deletion','All Resources and enabled Build scenes are retained because formal binding is unchanged','Importer dependencies, string scene paths, authoring catalogs and literal code paths supplement AssetDatabase','No exhaustive reflection/addressable/custom arbitrary-string dynamic loading proof; ambiguous items remain conditional','Historical .utmp, user saves, browser drafts and source evidence are not nominated']}
for g in sorted({r['group'] for r in deletes+temp}):
 rs=[r for r in deletes+temp if r['group']==g];summary['groupStats'][g]={'files':len(rs),'metaFiles':sum(bool(r.get('metaPath')) for r in rs),'bytesIncludingMeta':sum(r['bytes']+r.get('metaBytes',0) for r in rs),'statuses':dict(Counter(r['status'] for r in rs))}
save('summary.json',summary)
status=subprocess.check_output(['git','status','--short','--untracked-files=all'],cwd=ROOT)
with gzip.open(OUT/'git-status-before-doc-edits.txt.gz','wb') as z:z.write(status)
print(json.dumps(summary,ensure_ascii=True),flush=True)
