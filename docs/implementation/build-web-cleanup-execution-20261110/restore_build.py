"""Restore one approved archived build into a specified workspace directory, verify every byte."""
import pathlib,os,json,hashlib,shutil,sys
ROOT=pathlib.Path.cwd().resolve();O=ROOT/'docs/implementation/build-web-cleanup-execution-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8-sig'));BACK=ROOT/state['backupRoot'];name=sys.argv[1]
manifest=json.loads((BACK/'build-cas/packages'/(name+'.json')).read_text(encoding='utf-8'));assert name==manifest['name'] and '/' not in name and '\\' not in name
target=ROOT/(sys.argv[2] if len(sys.argv)>2 else str(BACK.relative_to(ROOT)/'restore-validation'/name));absolute=os.path.abspath(target);assert os.path.normcase(absolute).startswith(os.path.normcase(str(ROOT)+os.sep));target=pathlib.Path(absolute)
def ph(p):
 absolute=os.path.abspath(p);assert os.path.normcase(absolute).startswith(os.path.normcase(str(ROOT)+os.sep));return pathlib.Path('\\\\?\\'+absolute)
def safe(rel):
 p=pathlib.PurePosixPath(rel);assert not p.is_absolute() and '..' not in p.parts and ':' not in rel and '\\' not in rel;return rel
def sha(p):
 h=hashlib.sha256()
 with ph(p).open('rb') as f:
  while b:=f.read(4*1024*1024):h.update(b)
 return h.hexdigest()
for rel in manifest['directories']:ph(target/safe(rel)).mkdir(parents=True,exist_ok=True)
for x in manifest['files']:
 p=target/safe(x['path']);source=BACK/'build-cas/blobs'/x['sha256'][:2]/x['sha256'];ph(p).parent.mkdir(parents=True,exist_ok=True)
 if ph(p).exists():assert sha(p)==x['sha256'],'Refusing to overwrite unrelated file: '+str(p)
 else:shutil.copyfile(ph(source),ph(p))
 assert sha(p)==x['sha256'] and ph(p).stat().st_size==x['bytes'],str(p);os.utime(ph(p),ns=(x['modifiedNs'],x['modifiedNs']))
files=set();directories=set()
for root,dirs,names in os.walk(ph(target)):
 for d in dirs:directories.add(pathlib.Path(os.path.relpath(pathlib.Path(root)/d,ph(target))).as_posix())
 for n in names:files.add(pathlib.Path(os.path.relpath(pathlib.Path(root)/n,ph(target))).as_posix())
assert files=={x['path'] for x in manifest['files']};assert directories==set(manifest['directories'])
h=hashlib.sha256(''.join(x['path']+'\0'+x['sha256']+'\n' for x in sorted(manifest['files'],key=lambda x:x['path'])).encode()).hexdigest();assert h==manifest['packageSHA256']
result={'package':name,'restoredRoot':target.relative_to(ROOT).as_posix(),'files':len(files),'directories':len(directories),'packageSHA256':h,'allFileHashesVerified':True,'directoryShapeVerified':True,'actualCopyRestore':True,'runtimeLaunched':False};p=O/'restore-checks'/(name+'.json');p.parent.mkdir(exist_ok=True);p.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps({'package':name,'files':len(files),'verified':True}),flush=True)
