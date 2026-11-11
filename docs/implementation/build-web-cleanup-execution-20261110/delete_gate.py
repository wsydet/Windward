"""Read-only deletion gates, exact approved scope and protected-source verification."""
import os,pathlib,json,gzip,hashlib,sys,ctypes,zipfile
ROOT=pathlib.Path.cwd().resolve();O=ROOT/'docs/implementation/build-web-cleanup-execution-20261110';P=ROOT/'docs/implementation/build-web-cleanup-audit-20261110'
state=json.loads((O/'state.json').read_text(encoding='utf-8-sig'));BACK=ROOT/state['backupRoot']
def ph(p):
 a=os.path.abspath(ROOT/p);assert os.path.normcase(a).startswith(os.path.normcase(str(ROOT)+os.sep));return pathlib.Path('\\\\?\\'+a)
def write(n,x):(O/n).write_text(json.dumps(x,ensure_ascii=False,indent=2),encoding='utf-8')
def sha(p):
 h=hashlib.sha256()
 with ph(p).open('rb') as f:
  while b:=f.read(4*1024*1024):h.update(b)
 return h.hexdigest()
def scan(root):
 files={};dirs=set()
 def walk(p,rel):
  with os.scandir(ph(p)) as it:
   for e in it:
    q=rel+'/'+e.name if rel else e.name
    assert not e.is_symlink() and not(e.is_dir(follow_symlinks=False) and hasattr(e,'is_junction') and e.is_junction()),'Unexpected link: '+q
    if e.is_dir(follow_symlinks=False):dirs.add(q);walk(p/e.name,q)
    else:
     s=e.stat(follow_symlinks=False);files[q]=(s.st_size,s.st_mtime_ns)
 walk(pathlib.Path(root),'');return files,dirs
def protected():
 xs=json.loads((O/'protected-source-before.json').read_text(encoding='utf-8'));bad=[x['path'] for x in xs if not ph(x['path']).is_file() or ph(x['path']).stat().st_size!=x['bytes'] or sha(x['path'])!=x['sha256']]
 assert not bad,'Protected source changed: '+repr(bad[:10]);return len(xs)
rows=json.loads(gzip.decompress((P/'scope-files.json.gz').read_bytes()));builds=json.loads((P/'build-packages.json').read_text(encoding='utf-8-sig'))
roots=[x['path'] for x in builds]+['docs/Tools/RoomTerrainLab/node_modules','docs/Tools/RoomTerrainLabMiaoda/node_modules','docs/Tools/RoomTerrainLab/dist']
logs=[x['path'] for x in rows if x['kind']=='web-log'];items=[]
for i,r in enumerate(roots+logs):
 xs=[x for x in rows if x['path']==r or x['path'].startswith(r+'/')];assert xs
 items.append({'id':f'{i:02d}','source':r,'isDirectory':r in roots,'files':len(xs),'bytes':sum(x['bytes'] for x in xs),'quarantine':(BACK.relative_to(ROOT)/'deletion-quarantine'/f'{i:02d}').as_posix()})
def check(item,location,full_hash):
 r=item['source'];xs=[x for x in rows if x['path']==r or x['path'].startswith(r+'/')]
 if item['isDirectory']:
  got,dirs=scan(location);want={x['path'][len(r)+1:]:(x['bytes'],x['modifiedNs']) for x in xs};assert got==want,'File set/metadata changed: '+r
 else:
  s=ph(location).stat();assert len(xs)==1 and (s.st_size,s.st_mtime_ns)==(xs[0]['bytes'],xs[0]['modifiedNs'])
 if full_hash:
  for x in xs:
   p=pathlib.Path(location)/(x['path'][len(r)+1:]) if item['isDirectory'] else pathlib.Path(location)
   assert sha(p)==x['sha256'],'SHA changed: '+x['path']
 return {'id':item['id'],'source':r,'files':len(xs),'bytes':item['bytes'],'metadataVerified':True,'allHashesVerified':full_hash}
mode=sys.argv[1]
if mode=='preflight':
 assert state['archiveComplete'] and len(json.loads((O/'build-restore-results.json').read_text(encoding='utf-8-sig')))==37
 assert not state['deletionStarted'],'Use journal recovery instead of restarting'
 checks=[check(x,x['source'],False) for x in items]
 # Native executables/modules and logs must allow exclusive reads immediately before mutation.
 k=ctypes.WinDLL('kernel32',use_last_error=True);k.CreateFileW.argtypes=[ctypes.c_wchar_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p];k.CreateFileW.restype=ctypes.c_void_p;k.CloseHandle.argtypes=[ctypes.c_void_p];count=0
 for x in rows:
  if x['kind']!='web-log' and not x['path'].lower().endswith(('.exe','.dll','.node')):continue
  h=k.CreateFileW(str(ph(x['path'])),0x80000000,0,None,3,0x80,None);assert h!=ctypes.c_void_p(-1).value,'Locked: '+x['path'];k.CloseHandle(h);count+=1
 write('delete-roots.json',items);write('final-delete-preflight.json',{'items':checks,'protectedFilesUnchanged':protected(),'exclusiveReadProbes':count,'archiveComplete':True});print('Final deletion preflight passed',flush=True)
elif mode=='quarantine':
 item=items[int(sys.argv[2])];assert sys.argv[3]==item['quarantine'];result=check(item,sys.argv[3],True);q=O/'deletion-checks';q.mkdir(exist_ok=True);(q/(item['id']+'.json')).write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print('Verified quarantined originals: '+item['source'],flush=True)
elif mode=='after':
 # Every manifest file is enclosed by one of these exact 40 roots or is one of
 # the eight named logs. Proving all 48 containers absent proves file absence
 # without 184,329 redundant filesystem lookups under missing parent roots.
 assert sum(x['files'] for x in items)==len(rows)
 remain=[x['source'] for x in items if ph(x['source']).exists()];assert not remain,repr(remain)
 n=protected();write('file-verification.json',{'approvedFiles':len(rows),'approvedOriginalBytes':sum(x['bytes'] for x in rows),'remainingApprovedOriginalFiles':[],'allApprovedContainersAbsent':True,'containerAbsenceChecks':len(items),'protectedFilesUnchanged':n,'unityContentAndRouteUnchanged':True,'runtimeLaunched':False});print('All approved originals removed; protected sources unchanged',flush=True)
else:raise ValueError(mode)
