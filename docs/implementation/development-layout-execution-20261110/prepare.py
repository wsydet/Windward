"""Back up the live approved workspace before Unity MCP directory moves."""
import pathlib,os,json,csv,hashlib,shutil,gzip,subprocess,datetime,re
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/development-layout-execution-20261110';P=R/'docs/implementation/development-layout-proposal-20261110';O.mkdir(exist_ok=True)
def ph(p):return pathlib.Path('\\\\?\\'+os.path.abspath(p))
stamp=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).strftime('%Y%m%d-%H%M%S');B=R/'.utmp'/('development-layout-approved-'+stamp);assert not B.exists();B.mkdir(parents=True)
plans=list(csv.DictReader((P/'root-plan.csv').open(encoding='utf-8-sig')));moves=[x for x in plans if x['status']=='proposed-move'];xs=list(csv.DictReader((P/'asset-move-proposal.csv').open(encoding='utf-8-sig')))
for x in xs:
 p=ph(R/x['source']);assert hashlib.sha256(p.read_bytes()).hexdigest()==x['sha256'],x['source'];meta=pathlib.Path(str(p)+'.meta');h=hashlib.sha256(meta.read_bytes()).hexdigest()
 if x['metaSHA256']:assert h==x['metaSHA256']
 x['metaSHA256']=h;x['guid']=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)[1]
(O/'approved-assets.json.gz').write_bytes(gzip.compress(json.dumps(xs,ensure_ascii=False).encode()))
for x in moves:assert not(R/x['target']).exists(),x['target']
(O/'state.json').write_text(json.dumps({'status':'backing up','backupRoot':B.relative_to(R).as_posix(),'movesStarted':False},indent=2),encoding='utf-8');records=[]
paths=[p for base in [R/'Assets',R/'Tools'] for p in ph(base).rglob('*') if p.is_file()]+[ph(R/'Packages/manifest.json'),ph(R/'Packages/packages-lock.json')]+[p for p in ph(R/'ProjectSettings').glob('*') if p.is_file()]
for i,p in enumerate(paths):
 rel=pathlib.Path(os.path.relpath(p,ph(R)));dest=ph(B/'before'/rel);dest.parent.mkdir(parents=True,exist_ok=True);data=p.read_bytes();shutil.copy2(p,dest);h=hashlib.sha256(data).hexdigest();assert hashlib.sha256(dest.read_bytes()).hexdigest()==h;records.append({'path':rel.as_posix(),'bytes':len(data),'sha256':h})
 if i and i%4000==0:print('Backed up and verified '+str(i)+'/'+str(len(paths)),flush=True)
(O/'backup-manifest.json.gz').write_bytes(gzip.compress(json.dumps(records,ensure_ascii=False).encode()));(O/'approved-root-moves.json').write_text(json.dumps(moves,ensure_ascii=False,indent=2),encoding='utf-8');(B/'approved-root-moves.json').write_text(json.dumps(moves,ensure_ascii=False,indent=2),encoding='utf-8')
roots=json.loads((R/'docs/implementation/level-cleanup-manifest-20261110/current-roots.json').read_text(encoding='utf-8'))
for room in [q for ch in roots['chapters'] for q in ch['rooms']]+[roots['approach']]:room['roomGuid']=re.search(r'^guid: (\w+)',(R/(room['room']+'.meta')).read_text(encoding='utf-8'),re.M)[1]
(O/'current-roots-before.json').write_text(json.dumps(roots,ensure_ascii=False,indent=2),encoding='utf-8')
(O/'git-status-before.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout));s=json.loads((O/'state.json').read_text());s.update(status='backup complete; MCP baseline and moves pending',backupFiles=len(records),backupBytes=sum(x['bytes'] for x in records));(O/'state.json').write_text(json.dumps(s,indent=2),encoding='utf-8');print(json.dumps(s),flush=True)
