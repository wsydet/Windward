"""Verify approved deletions and all retained original asset fingerprints."""
import pathlib,json,gzip,hashlib,collections,csv
ROOT=pathlib.Path.cwd().resolve();O=ROOT/'docs/implementation/level-cleanup-execution-20261110';P=ROOT/'docs/implementation/level-cleanup-manifest-20261110'
def load(p):return json.loads(gzip.decompress(p.read_bytes())) if p.suffix=='.gz' else json.loads(p.read_text(encoding='utf-8-sig'))
def ph(p):return pathlib.Path('\\\\?\\'+str((ROOT/p).resolve()))
def sha(p):return hashlib.sha256(ph(p).read_bytes()).hexdigest()
base=load(P/'asset-fingerprints-before.json.gz');deletes=load(O/'approved-delete-assets.json');moves=load(O/'approved-shared-moves.json');actions=load(O/'approved-reference-actions.json');plan=load(O/'tool-code-edit-plan.json');roots=load(P/'current-roots.json');d={x['path'] for x in deletes};renames={x['source']:x['target'] for x in moves};allowed={x['path'] for x in plan['csharp']}|{x['source'] for x in actions};missing=[];changed=[];metachanges=[];unexpected=[]
for p,x in base.items():
 if p in d:continue
 q=renames.get(p,p)
 if not ph(q).is_file():missing.append({'old':p,'current':q});continue
 if sha(q)!=x['asset']['sha256']:
  changed.append(p)
  if p not in allowed:unexpected.append(p)
 if not ph(q+'.meta').is_file() or sha(q+'.meta')!=x['meta']['sha256']:metachanges.append(p)
still=[x['path'] for x in deletes if ph(x['path']).exists() or ph(x['metaPath']).exists()]
currentrooms=[x['room'] for c in roots['chapters'] for x in c['rooms']]+[roots['approach']['room']];currentscenes=[x['scene'] for c in roots['chapters'] for x in c['rooms']]+[roots['approach']['scene']]
roomchanges=[p for p in currentrooms+currentscenes if sha(p)!=base[p]['asset']['sha256'] or sha(p+'.meta')!=base[p]['meta']['sha256']]
sourcechanges=[p for p in base if '/OriginalRoomReferences20261109/' in p and (not ph(p).is_file() or sha(p)!=base[p]['asset']['sha256'])]
protected=['Packages/manifest.json','Packages/packages-lock.json','ProjectSettings/EditorBuildSettings.asset','Assets/GameResource/Resources/Config/WindwardFlow/MenuCatalog.asset',roots['route']]+[x['level'] for x in roots['chapters']]+[x['graph'] for x in roots['chapters']]
backup=ROOT/load(O/'execution-state.json')['backupRoot'];routechanges=[]
for p in protected:
 original=base.get(p,{}).get('asset',{}).get('sha256')
 if not original and (backup/p).is_file():original=hashlib.sha256((backup/p).read_bytes()).hexdigest()
 if not original or sha(p)!=original:routechanges.append(p)
temps=list(csv.DictReader((P/'temporary-output-candidates.csv').open(encoding='utf-8-sig')));remainingtemps=[x['path'] for x in temps if ph(x['path']).exists()]
v={'originalAssets':len(base),'approvedDeletedAssets':len(d),'remainingApprovedAssetOrMetaPaths':still,'originalRetainedAssetsChecked':len(base)-len(d),'retainedMissing':missing,'retainedAssetChanges':changed,'unexpectedRetainedAssetChanges':unexpected,'retainedMetaChanges':metachanges,'roomOrContentSceneChanges':roomchanges,'mountainReferenceChanges':sourcechanges,'formalRouteBuildOrPackageChanges':routechanges,'cacheFilesApproved':len(temps),'remainingCacheFiles':remainingtemps,'sharedAssetsMoved':len(renames),'expectedSourceChanges':len(allowed),'passed':not any([still,missing,unexpected,metachanges,roomchanges,sourcechanges,routechanges,remainingtemps])}
(O/'final-file-verification.json').write_text(json.dumps(v,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps({k:v for k,v in v.items() if k!='retainedAssetChanges'},ensure_ascii=False,indent=2));assert v['passed']
