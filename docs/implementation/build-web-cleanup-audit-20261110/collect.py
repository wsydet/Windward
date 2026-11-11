"""Read-only audit: hashes proposed scope and records immutable build identities."""
import pathlib,os,json,gzip,hashlib,csv,collections,datetime,subprocess,re
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-audit-20261110';O.mkdir(exist_ok=True)
WEB=['docs/Tools/RoomTerrainLab','docs/Tools/RoomTerrainLabMiaoda'];started=datetime.datetime.now().astimezone().isoformat();files=[];links=[];errors=[];builds=[];groups=[]
def ph(p):return pathlib.Path('\\\\?\\'+str((R/p).resolve()))
def digest(p):
 h=hashlib.sha256()
 with ph(p).open('rb') as f:
  while b:=f.read(4*1024*1024):h.update(b)
 return h.hexdigest()
def save(n,v):
 b=json.dumps(v,ensure_ascii=False,separators=(',',':')).encode();(O/n).write_bytes(gzip.compress(b,mtime=0) if n.endswith('.gz') else b)
def inventory(base,kind,group):
 out=[];absolute=ph(base)
 if not absolute.exists():return out
 for root,dirs,names in os.walk(absolute,followlinks=False):
  for name in list(dirs):
   q=pathlib.Path(root)/name
   if os.path.islink(q) or (hasattr(os.path,'isjunction') and os.path.isjunction(q)):
    dirs.remove(name);links.append({'path':str(q),'target':os.readlink(q),'followed':False})
  for n in names:
   q=pathlib.Path(root)/n
   rel=pathlib.Path(os.path.relpath(q,ph('.'))).as_posix()
   try:
    if q.is_symlink():links.append({'path':rel,'target':os.readlink(q),'followed':False});continue
    st=q.stat();sha=digest(rel);after=q.stat()
    if (st.st_size,st.st_mtime_ns)!=(after.st_size,after.st_mtime_ns):raise RuntimeError('changed while hashing')
    x={'path':rel,'relativeToGroup':pathlib.Path(os.path.relpath(q,absolute)).as_posix(),'group':group,'kind':kind,'bytes':st.st_size,'sha256':sha,'modifiedNs':st.st_mtime_ns};out.append(x);files.append(x)
   except (OSError,RuntimeError) as ex:errors.append({'path':rel,'error':str(ex)})
 return out
def identity(rows):return hashlib.sha256(''.join(x['relativeToGroup']+'\0'+x['sha256']+'\n' for x in sorted(rows,key=lambda x:x['relativeToGroup'])).encode()).hexdigest()
for p in sorted((R/'Builds').iterdir()):
 if not p.is_dir():continue
 # Group actual packages one level below Windows64; any other Builds root stays visible.
 roots=sorted(p.iterdir()) if p.name=='Windows64' else [p]
 for q in roots:
  if not q.is_dir():continue
  rel=q.relative_to(R).as_posix();rows=inventory(rel,'build',q.name);runtime=[];symbols=[];evidence=[]
  for x in rows:
   rp=x['relativeToGroup'];parts=pathlib.PurePosixPath(rp).parts
   if any('DoNotShip' in a for a in parts) or rp.endswith(('.pdb','.mdb','.map')):symbols.append(x)
   elif rp.lower().endswith(('.md','.log','.png','.jpg','.jsonl','.csv')) and len(parts)<=2:evidence.append(x)
   else:runtime.append(x)
  boot=[]
  for x in rows:
   if pathlib.PurePosixPath(x['path']).name in ['boot.config','app.info','ScriptingAssemblies.json']:
    text=ph(x['path']).read_text(encoding='utf-8-sig',errors='replace');boot.append({'path':x['relativeToGroup'],'sha256':x['sha256'],'text':text[:20000]})
  builds.append({'name':q.name,'path':rel,'files':len(rows),'bytes':sum(x['bytes'] for x in rows),'packageSHA256':identity(rows),'runtimePayloadSHA256':identity(runtime),'runtimeFiles':len(runtime),'symbolFiles':len(symbols),'evidenceFiles':evidence,'metadata':boot})
  print('build',len(builds),q.name,len(rows),flush=True)
for web in WEB:
 for leaf,kind in [('node_modules','web-dependency'),('dist','web-dist'),('logs','web-log')]:
  base=web+'/'+leaf;rows=inventory(base,kind,base);groups.append({'path':base,'exists':ph(base).exists(),'files':len(rows),'bytes':sum(x['bytes'] for x in rows),'contentSHA256':identity(rows)})
  print('web',base,len(rows),flush=True)
 # Preserve roots: authored source, lock/env/config/git/drafts outside only the selected leaves.
locks=[]
for web in WEB:
 p=R/web;pkg=json.loads((p/'package.json').read_text(encoding='utf-8-sig'));lock=json.loads((p/'package-lock.json').read_text(encoding='utf-8-sig'));packages=lock.get('packages',{});checks=[]
 for key,v in packages.items():
  if not key:continue
  if not key.startswith('node_modules/'):continue
  installed=ph(web+'/'+key+'/package.json');exists=installed.is_file();actual=None
  if exists:
   try:actual=json.loads(installed.read_text(encoding='utf-8-sig')).get('version')
   except (ValueError,OSError):pass
  checks.append({'packagePath':key,'lockedVersion':v.get('version'),'installedVersion':actual,'installed':exists,'optional':bool(v.get('optional')),'link':bool(v.get('link')),'resolvedKind':'local' if str(v.get('resolved','')).startswith(('file:','link:','workspace:')) else 'remote-or-unspecified','versionMatches':actual==v.get('version') if exists else None})
 root=packages.get('',{});rootMatches=all(pkg.get(k,{})==root.get(k,{}) for k in ['dependencies','devDependencies','optionalDependencies'])
 locks.append({'web':web,'packageSHA256':digest(web+'/package.json'),'lockSHA256':digest(web+'/package-lock.json'),'lockfileVersion':lock.get('lockfileVersion'),'rootDependenciesMatch':rootMatches,'engines':pkg.get('engines',{}),'scripts':pkg.get('scripts',{}),'installedPackageChecks':checks,'missingNonOptional':[x for x in checks if not x['installed'] and not x['optional'] and not x['link']],'versionMismatches':[x for x in checks if x['installed'] and not x['versionMatches']]})
save('scope-files.json.gz',files);save('build-packages.json',builds);save('web-groups.json',groups);save('dependency-lock-checks.json.gz',locks)
# Exact duplicate byte objects can be retained once in a content-addressed archive.
buildfiles=[x for x in files if x['kind']=='build'];blobs={};
for x in buildfiles:
 b=blobs.setdefault(x['sha256'],{'sha256':x['sha256'],'bytes':x['bytes'],'paths':[]});b['paths'].append(x['path'])
save('build-archive-blob-plan.json.gz',list(blobs.values()))
summary={'snapshot':started,'root':str(R),'buildPackages':len(builds),'buildFiles':len(buildfiles),'buildBytes':sum(x['bytes'] for x in buildfiles),'uniqueBuildBlobs':len(blobs),'uniqueBuildBytes':sum(x['bytes'] for x in blobs.values()),'webGroups':groups,'scopeFiles':len(files),'scopeBytes':sum(x['bytes'] for x in files),'linksSkipped':links,'errors':errors,'readOnlyTargets':True,'noBuildOrInstallExecuted':True}
save('summary.json',summary);print(json.dumps(summary,ensure_ascii=False),flush=True)
