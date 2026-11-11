import pathlib,os,json,gzip,hashlib,csv,collections,ast,urllib.parse,re,subprocess,io
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-audit-20261110'
def load(n):
 p=O/n;return json.loads(gzip.decompress(p.read_bytes())) if n.endswith('.gz') else json.loads(p.read_text(encoding='utf-8-sig'))
scope=load('scope-files.json.gz');manifest=load('delete-manifest.json.gz');old={x['path']:x for x in scope};current={};errors=[]
roots=['Builds','docs/Tools/RoomTerrainLab/node_modules','docs/Tools/RoomTerrainLab/dist','docs/Tools/RoomTerrainLab/logs','docs/Tools/RoomTerrainLabMiaoda/node_modules','docs/Tools/RoomTerrainLabMiaoda/dist','docs/Tools/RoomTerrainLabMiaoda/logs']
def walk(absolute,rel):
 try:
  with os.scandir(absolute) as entries:
   for e in entries:
    q=rel+'/'+e.name
    if e.is_symlink() or (hasattr(os.path,'isjunction') and os.path.isjunction(e.path)):errors.append({'path':q,'reason':'link'});continue
    if e.is_dir(follow_symlinks=False):walk(e.path,q)
    elif e.is_file(follow_symlinks=False):
     st=e.stat(follow_symlinks=False);current[q]=(st.st_size,st.st_mtime_ns)
 except OSError as ex:errors.append({'path':rel,'error':str(ex)})
for p in roots:
 absolute='\\\\?\\'+os.path.join(str(R),*p.split('/'))
 if os.path.isdir(absolute):walk(absolute,p)
missing=sorted(set(old)-set(current));added=sorted(set(current)-set(old));changed=[p for p in old if p in current and current[p]!=(old[p]['bytes'],old[p]['modifiedNs'])]
assert len(manifest)==len(scope)==184329 and {x['path'] for x in manifest}==set(old)
csvfile=O/'delete-manifest.csv'
csvstream=csvfile.open(encoding='utf-8-sig') if csvfile.exists() else gzip.open(O/'delete-manifest.csv.gz','rt',encoding='utf-8-sig',newline='')
rows=list(csv.DictReader(csvstream));assert {x['path'] for x in rows}==set(old) and len(rows)==len(scope)
protected=load('protected-web-files.json.gz');assert not ({x['path'] for x in protected}&set(old))
critical=[]
for web in ['docs/Tools/RoomTerrainLab','docs/Tools/RoomTerrainLabMiaoda']:
 for name in ['package.json','package-lock.json']:
  p=web+'/'+name;sha=hashlib.sha256((R/p).read_bytes()).hexdigest();lock=next(x for x in load('dependency-lock-checks.json.gz') if x['web']==web);expected=lock['packageSHA256' if name=='package.json' else 'lockSHA256'];critical.append({'path':p,'matchesAudit':sha==expected})
missinglinks=[]
for p in O.glob('*.md'):
 for m in re.finditer(r'\[[^\]]*\]\(([^)]+)\)',p.read_text(encoding='utf-8')):
  z=m.group(1).strip('<>').split('#')[0]
  if z and '://' not in z and not (p.parent/urllib.parse.unquote(z)).exists():missinglinks.append({'file':p.name,'target':z})
for p in O.glob('*.py'):ast.parse(p.read_text(encoding='utf-8'))
result={'scopeFilesCompared':len(old),'missingTargets':missing,'addedTargets':added,'targetSizeOrMtimeChanges':changed,'scanErrors':errors,'csvMatchesGzipManifest':True,'protectedWebFileIntersection':[],'criticalPackageLocks':critical,'newMarkdownMissingTargets':missinglinks,'pythonSyntaxValid':True,'actualArchiveCreated':False,'actualDeletionPerformed':False,'actualInstallBuildOrRuntimeTested':False}
(O/'verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps({k:(len(v) if isinstance(v,list) else v) for k,v in result.items()},ensure_ascii=False));assert not missing and not added and not changed and not errors and not missinglinks and all(x['matchesAudit'] for x in critical)
(O/'git-status-final.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--porcelain=v1','--untracked-files=all'],capture_output=True).stdout,mtime=0))
