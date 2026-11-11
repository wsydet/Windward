"""Approved cleanup preparation: backup/archive/hash only. Never deletes original files."""
import os,pathlib,json,gzip,hashlib,zipfile,collections,shutil,datetime,ctypes,sys
ROOT=pathlib.Path.cwd().resolve();P=ROOT/'docs/implementation/build-web-cleanup-audit-20261110';O=ROOT/'docs/implementation/build-web-cleanup-execution-20261110';STATE=O/'state.json';state=json.loads(STATE.read_text(encoding='utf-8'));BACK=ROOT/state['backupRoot']
def load(n):
 p=P/n;return json.loads(gzip.decompress(p.read_bytes())) if n.endswith('.gz') else json.loads(p.read_text(encoding='utf-8-sig'))
def ph(p):
 absolute=os.path.abspath(os.path.join(str(ROOT),os.fspath(p)))
 if not os.path.normcase(absolute).startswith(os.path.normcase(str(ROOT)+os.sep)):raise RuntimeError('Outside project: '+absolute)
 return pathlib.Path('\\\\?\\'+absolute)
def write(p,value):ph(p).parent.mkdir(parents=True,exist_ok=True);ph(p).write_text(json.dumps(value,ensure_ascii=False,indent=2),encoding='utf-8')
def sha(p):
 h=hashlib.sha256()
 with ph(p).open('rb') as f:
  while b:=f.read(4*1024*1024):h.update(b)
 return h.hexdigest()
def progress(message):print(message,flush=True)
rows=load('scope-files.json.gz');by={x['path']:x for x in rows};builds=load('build-packages.json');layouts={x['package']:x['directories'] for x in load('build-directory-layouts.json')};groups=collections.defaultdict(list)
for x in rows:groups[x['group']].append(x)
roots=['Builds','docs/Tools/RoomTerrainLab/node_modules','docs/Tools/RoomTerrainLab/dist','docs/Tools/RoomTerrainLab/logs','docs/Tools/RoomTerrainLabMiaoda/node_modules','docs/Tools/RoomTerrainLabMiaoda/dist','docs/Tools/RoomTerrainLabMiaoda/logs'];actual={};directories=collections.defaultdict(list);links=[]
def walk(path,rel,base):
 with os.scandir(path) as entries:
  for e in entries:
   p=rel+'/'+e.name
   if e.is_symlink() or (e.is_dir(follow_symlinks=False) and hasattr(e,'is_junction') and e.is_junction()):links.append(p);continue
   if e.is_dir(follow_symlinks=False):directories[base].append(p);walk(e.path,p,base)
   elif e.is_file(follow_symlinks=False):
    st=e.stat(follow_symlinks=False);actual[p]=(st.st_size,st.st_mtime_ns)
for p in roots:
 if ph(p).is_dir():walk(str(ph(p)),p,p)
missing=sorted(set(by)-set(actual));extra=sorted(set(actual)-set(by));changed=[p for p in by if p in actual and actual[p]!=(by[p]['bytes'],by[p]['modifiedNs'])]
write(O/'preflight.json',{'scopeFiles':len(by),'missing':missing,'extra':extra,'sizeOrMtimeChanges':changed,'links':links});assert not(missing or extra or changed or links),'Scope changed; no deletion allowed'
progress('Preflight file set and metadata match: '+str(len(by)))
# Snapshot protected source/Git/config bytes; no values are printed.
protected=load('protected-web-files.json.gz');source=[]
for i,x in enumerate(protected):
 p=x['path'];assert p not in by;source.append({'path':p,'bytes':ph(p).stat().st_size,'sha256':sha(p)})
 if i and i%2000==0:progress('Protected source fingerprints '+str(i))
write(O/'protected-source-before.json',source)
for p in ['Packages/manifest.json','Packages/packages-lock.json','ProjectSettings/EditorBuildSettings.asset']:
 source.append({'path':p,'bytes':ph(p).stat().st_size,'sha256':sha(p)})
# Also protect the prior room whitelist and exact Room/Scene/meta bytes without Editor operations.
current=json.loads((ROOT/'docs/implementation/level-cleanup-manifest-20261110/current-roots.json').read_text(encoding='utf-8'));paths=[]
for c in current['chapters']:
 paths += [c['level'],c['graph']]
 for room in c['rooms']:paths += [room['room'],room['scene']]
paths += [current['route'],current['menu'],current['approach']['room'],current['approach']['scene']]
for p in paths:
 for q in [p,p+'.meta']:
  source.append({'path':q,'bytes':ph(q).stat().st_size,'sha256':sha(q)})
write(O/'protected-source-before.json',source)
# Occupancy probe requires no destructive action: exclusive read handles on exe/native modules/logs.
kernel=ctypes.WinDLL('kernel32',use_last_error=True);kernel.CreateFileW.argtypes=[ctypes.c_wchar_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p];kernel.CreateFileW.restype=ctypes.c_void_p;kernel.CloseHandle.argtypes=[ctypes.c_void_p]
locked=[];tested=0
for x in rows:
 p=x['path']
 if not(p.lower().endswith(('.exe','.dll','.node')) or x['kind']=='web-log'):continue
 h=kernel.CreateFileW(str(ph(p)),0x80000000,0,None,3,0x80,None);tested+=1
 if h==ctypes.c_void_p(-1).value:locked.append({'path':p,'win32Error':ctypes.get_last_error()})
 else:kernel.CloseHandle(h)
write(O/'occupancy-probes.json',{'testedNativeExecutablesAndLogs':tested,'locked':locked});assert not locked,'Files currently in use; no deletion allowed'
progress('Occupancy probes passed: '+str(tested))
# Keep the exact reviewed plan with this execution batch.
for name in ['scope-files.json.gz','delete-manifest.json.gz','build-packages.json','build-directory-layouts.json','build-archive-blob-plan.json.gz','approval-batches.json']:
 target=BACK/'approved-plan'/name;ph(target).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ph(P/name),ph(target))
backupinfo=[]
for group in ['docs/Tools/RoomTerrainLab/node_modules','docs/Tools/RoomTerrainLabMiaoda/node_modules','docs/Tools/RoomTerrainLab/dist']:
 xs=groups[group];name=group.split('/')[-2]+'-'+group.split('/')[-1]+'.zip';target=BACK/'web-backups'/name;ph(target).parent.mkdir(parents=True,exist_ok=True);archive_rows=[]
 with zipfile.ZipFile(ph(target),'w',compression=zipfile.ZIP_DEFLATED,compresslevel=1,allowZip64=True) as z:
  for directory in directories[group]:
   z.writestr(directory[len(group)+1:]+'/',b'')
  for i,x in enumerate(xs):
   p=x['path'];info=zipfile.ZipInfo(x['relativeToGroup']);info.compress_type=zipfile.ZIP_DEFLATED;h=hashlib.sha256();count=0
   with ph(p).open('rb') as src,z.open(info,'w',force_zip64=True) as dest:
    while b:=src.read(1024*1024):h.update(b);count+=len(b);dest.write(b)
   assert h.hexdigest()==x['sha256'] and count==x['bytes'],p
   archive_rows.append({'path':p,'entry':x['relativeToGroup'],'bytes':x['bytes'],'sha256':x['sha256'],'modifiedNs':x['modifiedNs']})
   if i and i%10000==0:progress(group+' backed up '+str(i)+'/'+str(len(xs)))
 with zipfile.ZipFile(ph(target)) as z:
  assert len([x for x in z.infolist() if not x.is_dir()])==len(xs)
  for i,x in enumerate(archive_rows):
   h=hashlib.sha256()
   with z.open(x['entry']) as f:
    while b:=f.read(1024*1024):h.update(b)
   assert h.hexdigest()==x['sha256'],x['path']
   if i and i%20000==0:progress(group+' ZIP verified '+str(i))
 write(target.with_suffix('.manifest.json'),archive_rows);backupinfo.append({'group':group,'archive':str(target.relative_to(ROOT)).replace('\\','/'),'files':len(xs),'originalBytes':sum(x['bytes'] for x in xs),'archiveBytes':ph(target).stat().st_size,'archiveSHA256':sha(target),'verified':True});write(O/'web-backup-progress.json',backupinfo);progress('Verified ZIP: '+group)
# Preserve all eight original logs; they are evidence, not discarded cache.
loginfo=[]
for x in rows:
 if x['kind']!='web-log':continue
 dest=BACK/'log-originals'/x['path'];ph(dest).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ph(x['path']),ph(dest));assert sha(dest)==sha(x['path'])==x['sha256'];loginfo.append({'source':x['path'],'backup':dest.relative_to(ROOT).as_posix(),'sha256':x['sha256'],'bytes':x['bytes']})
write(O/'log-backups.json',loginfo)
# All originals are checked against the reviewed hashes, including repeated DLL copies.
buildfiles=[x for x in rows if x['kind']=='build']
for i,x in enumerate(buildfiles):
 assert sha(x['path'])==x['sha256'],x['path']
 if i and i%3000==0:progress('Build source hashes checked '+str(i)+'/'+str(len(buildfiles)))
cas=BACK/'build-cas';blobinfo=[]
for i,x in enumerate(load('build-archive-blob-plan.json.gz')):
 dest=cas/'blobs'/x['sha256'][:2]/x['sha256'];ph(dest).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ph(x['paths'][0]),ph(dest));assert sha(dest)==x['sha256'] and ph(dest).stat().st_size==x['bytes'];blobinfo.append({'sha256':x['sha256'],'bytes':x['bytes'],'object':'blobs/'+x['sha256'][:2]+'/'+x['sha256']})
 if i and i%300==0:progress('Build CAS objects copied/verified '+str(i))
packageinfo=[]
for b in builds:
 xs=groups[b['name']];payload={'name':b['name'],'originalRoot':b['path'],'packageSHA256':b['packageSHA256'],'directories':layouts[b['name']],'files':[{'path':x['relativeToGroup'],'sha256':x['sha256'],'bytes':x['bytes'],'modifiedNs':x['modifiedNs'],'object':'blobs/'+x['sha256'][:2]+'/'+x['sha256']} for x in xs]};target=cas/'packages'/(b['name']+'.json');write(target,payload);packageinfo.append({'name':b['name'],'manifest':'packages/'+b['name']+'.json','packageSHA256':b['packageSHA256'],'files':len(xs)})
write(cas/'catalog.json',{'packages':packageinfo,'objects':blobinfo,'sourcePlan':'docs/implementation/build-web-cleanup-audit-20261110','createdUtc':datetime.datetime.now(datetime.timezone.utc).isoformat()});write(O/'archive-stage-results.json',{'webBackups':backupinfo,'logs':loginfo,'buildObjects':len(blobinfo),'buildObjectBytes':sum(x['bytes'] for x in blobinfo),'packages':packageinfo,'allSourceHashesMatch':True,'deletionPerformed':False})
state.update(status='archive staged; actual restore validation pending',backupRoot=BACK.relative_to(ROOT).as_posix(),buildObjects=len(blobinfo),webBackupGroups=len(backupinfo),logBackups=len(loginfo));write(STATE,state)
progress('ALL ARCHIVES STAGED; 37 actual package restore checks still required; no originals deleted')
