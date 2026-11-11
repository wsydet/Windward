"""Offline recovery of the exact installed dependencies, old dist, or original logs. No npm commands."""
import pathlib,json,zipfile,hashlib,os,shutil,sys
ROOT=pathlib.Path.cwd().resolve();O=ROOT/'docs/implementation/build-web-cleanup-execution-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8-sig'));BACK=ROOT/state['backupRoot'];results=json.loads((O/'archive-stage-results.json').read_text(encoding='utf-8'));name=sys.argv[1]
def ph(p):
 a=os.path.abspath(ROOT/p);assert os.path.normcase(a).startswith(os.path.normcase(str(ROOT)+os.sep));return pathlib.Path('\\\\?\\'+a)
def safe(rel):
 p=pathlib.PurePosixPath(rel);assert not p.is_absolute() and '..' not in p.parts and ':' not in rel and '\\' not in rel;return rel
def recovery_target(group):
 value=safe(group);old_root='docs/Tools/RoomTerrainLab';archived_root='docs/archive/web-sources/RoomTerrainLab'
 return archived_root+value[len(old_root):] if value==old_root or value.startswith(old_root+'/') else value
def digest(p):
 h=hashlib.sha256()
 with ph(p).open('rb') as f:
  while b:=f.read(4*1024*1024):h.update(b)
 return h.hexdigest()
if name=='logs':
 for x in results['logs']:
  dst=pathlib.Path(safe(x['source']));assert digest(x['backup'])==x['sha256'];assert not ph(dst).exists(),'Refusing to overwrite: '+str(dst);ph(dst).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ph(x['backup']),ph(dst));assert digest(dst)==x['sha256']
 print('Recovered all eight original log files; no service started')
else:
 choices={pathlib.Path(x['archive']).stem:x for x in results['webBackups']};assert name in choices,'Choose: '+', '.join(choices)+', logs';x=choices[name];assert digest(x['archive'])==x['archiveSHA256'];target=pathlib.Path(recovery_target(x['group']));assert not ph(target).exists(),'Refusing to overwrite existing target: '+str(target)
 manifest=json.loads(ph(pathlib.Path(x['archive']).with_suffix('.manifest.json')).read_text(encoding='utf-8'));ph(target).mkdir(parents=True)
 with zipfile.ZipFile(ph(x['archive'])) as z:
  for info in z.infolist():
   dst=target/safe(info.filename)
   if info.is_dir():ph(dst).mkdir(parents=True,exist_ok=True);continue
   ph(dst).parent.mkdir(parents=True,exist_ok=True)
   with z.open(info) as src,ph(dst).open('xb') as out:shutil.copyfileobj(src,out)
 for row in manifest:
  dst=target/safe(row['entry']);assert ph(dst).stat().st_size==row['bytes'] and digest(dst)==row['sha256'];os.utime(ph(dst),ns=(row['modifiedNs'],row['modifiedNs']))
 print('Recovered and verified '+str(len(manifest))+' files at '+str(target)+'; no install/build/service started')
