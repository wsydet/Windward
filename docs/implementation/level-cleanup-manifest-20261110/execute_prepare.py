"""Approved cleanup: verify immutable proposal and back up current workspace, never delete."""
import pathlib,json,gzip,hashlib,csv,datetime,shutil,subprocess
ROOT=pathlib.Path.cwd().resolve();P=ROOT/'docs/implementation/level-cleanup-manifest-20261110';O=ROOT/'docs/implementation/level-cleanup-execution-20261110';O.mkdir(exist_ok=True)
def load(n):
 p=P/n;v=json.loads(gzip.decompress(p.read_bytes())) if n.endswith('.gz') else json.loads(p.read_text(encoding='utf-8-sig'))
 return json.loads(gzip.decompress((P/v['gzip']).read_bytes())) if isinstance(v,dict) and 'gzip' in v else v
def ph(p):return pathlib.Path('\\\\?\\'+str((ROOT/p).resolve()))
def sha(p):return hashlib.sha256(ph(p).read_bytes()).hexdigest()
m=load('delete-assets.json.gz');moves=load('shared-extraction-plan.json.gz');actions=load('reference-actions.json');baseline=load('asset-fingerprints-before.json.gz');c=load('classification-input.json')
problems=[]
for x in m:
 for p,s in [(x['path'],x['sha256']),(x['metaPath'],x['metaSha256'])]:
  if not ph(p).is_file() or sha(p)!=s:problems.append(p)
for x in moves:
 for p,s in [(x['source'],x['sourceSha256']),(x['metaSource'],x['metaSha256'])]:
  if not ph(p).is_file() or sha(p)!=s:problems.append(p)
 if ph(x['target']).exists():problems.append('target exists:'+x['target'])
allchanges=[]
for p,x in baseline.items():
 for q,z in [(p,x['asset']),(p+'.meta',x['meta'])]:
  if not ph(q).is_file() or sha(q)!=z['sha256']:allchanges.append(q)
(O/'preflight-fingerprint-check.json').write_text(json.dumps({'proposalChanges':problems,'wholeAssetBaselineChanges':allchanges,'count':len(baseline)},ensure_ascii=False,indent=2),encoding='utf-8')
assert not problems,problems[:15]
assert not allchanges,allchanges[:15]
stamp=datetime.datetime.now().strftime('%Y%m%d-%H%M%S');back=ROOT/'.utmp'/('level-cleanup-approved-'+stamp)/'before';back.mkdir(parents=True)
paths={x['path'] for x in m}|{x['metaPath'] for x in m}|{x['source'] for x in moves}|{x['metaSource'] for x in moves}
for x in actions:paths.update([x['source'],x['source']+'.meta'])
for p in c['explicitRooms']+c['explicitScenes']:paths.update([p,p+'.meta'])
for p in (ROOT/'Assets/Game').rglob('*.cs'):paths.update([p.relative_to(ROOT).as_posix(),p.relative_to(ROOT).as_posix()+'.meta'])
for folder in ['ProjectSettings','docs/implementation/level-cleanup-manifest-20261110']:
 for p in (ROOT/folder).rglob('*'):
  if p.is_file():paths.add(p.relative_to(ROOT).as_posix())
temps=list(csv.DictReader((P/'temporary-output-candidates.csv').open(encoding='utf-8-sig')))
for x in temps:
 if not ph(x['path']).is_file() or sha(x['path'])!=x['sha256']:raise RuntimeError('cache changed:'+x['path'])
 paths.add(x['path'])
paths.update(['Packages/manifest.json','Packages/packages-lock.json'])
for p in (ROOT/'Tools').glob('*'):
 if p.is_file():paths.add(p.relative_to(ROOT).as_posix())
records=[]
for i,p in enumerate(sorted(paths)):
 src=ph(p)
 if not src.is_file():continue
 dest=pathlib.Path('\\\\?\\'+str(back/p));dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dest)
 s=sha(p);assert hashlib.sha256(dest.read_bytes()).hexdigest()==s
 records.append({'path':p,'backup':(back/p).relative_to(ROOT).as_posix(),'sha256':s,'bytes':src.stat().st_size})
 if i%2500==0:print('backed up',i,'/',len(paths),flush=True)
(O/'backup-manifest.json.gz').write_bytes(gzip.compress(json.dumps(records,ensure_ascii=False).encode(),mtime=0))
state={'backupRoot':back.relative_to(ROOT).as_posix(),'files':len(records),'bytes':sum(x['bytes'] for x in records),'deleteAssets':len(m),'sharedMoves':len(moves),'temporaryFiles':len(temps),'preflightPassed':True,'assetOperationsStarted':False}
(O/'execution-state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2),encoding='utf-8')
(O/'git-status-before.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--porcelain=v1','--untracked-files=all'],capture_output=True).stdout,mtime=0))
# MCP consumes JSON rather than reading gzip directly.
for name,value in [('approved-delete-assets.json',m),('approved-shared-moves.json',moves),('approved-reference-actions.json',actions)]:
 (O/name).write_text(json.dumps(value,ensure_ascii=False),encoding='utf-8')
print(json.dumps(state,ensure_ascii=False),flush=True)
