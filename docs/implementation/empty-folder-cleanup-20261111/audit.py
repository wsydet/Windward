"""Inventory genuinely resource-empty Asset folders and read their inbound text references."""
import pathlib,os,json,re,collections,csv,gzip,subprocess
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/empty-folder-cleanup-20261111';O.mkdir(exist_ok=True)
def ph(p):return pathlib.Path('\\\\?\\'+os.path.abspath(p))
records=[];links=[]
def walk(path,rel):
 files=[];children=[];count=0
 with os.scandir(path) as entries:
  for e in entries:
   if e.is_symlink() or (e.is_dir(follow_symlinks=False) and hasattr(e,'is_junction') and e.is_junction()):links.append(rel+'/'+e.name);continue
   if e.is_dir(follow_symlinks=False):children.append(e)
   elif e.is_file(follow_symlinks=False):files.append(e.name)
 count=sum(not n.endswith('.meta') for n in files)
 for e in children:count+=walk(e.path,rel+'/'+e.name)
 if count==0:
  meta=ph(R/(rel+'.meta'));text=meta.read_text(encoding='utf-8-sig') if meta.exists() else '';m=re.search(r'^guid: ([a-f0-9]{32})',text,re.M);records.append({'path':rel,'guid':m[1] if m else None,'trulyEmptyLeaf':not children and not files,'childFolders':len(children),'files':files})
 return count
walk(str(ph(R/'Assets')),'Assets');assert not links,repr(links);guids={x['guid']:x['path'] for x in records if x['guid']};refs=[];scanned=0
# Current assets, project settings, tools and actual package source are read; packages never modified.
bases=['Assets','ProjectSettings','Tools','Library/PackageCache/com.ember@5fe4a59b381e'];suffix={'.cs','.asset','.prefab','.unity','.meta','.json','.py','.ps1','.cmd','.uss','.uxml'}
for base in bases:
 for p in ph(R/base).rglob('*'):
  if not p.is_file() or p.suffix.lower() not in suffix or p.stat().st_size>12*1024*1024:continue
  rel=pathlib.Path(os.path.relpath(p,ph(R))).as_posix()
  try:text=p.read_text(encoding='utf-8-sig')
  except UnicodeError:continue
  scanned+=1
  # Find GUID substrings and exact directory strings, without exporting source/env contents.
  found={g for g in guids if g in text and rel!=guids[g]+'.meta'}
  for i,line in enumerate(text.splitlines(),1):
   for g in found:
    if g in line:refs.append({'target':guids[g],'source':rel,'line':i,'kind':'guid','value':g})
   for x in records:
    path=x['path']
    if path in line:refs.append({'target':path,'source':rel,'line':i,'kind':'path','value':path})
groups=[]
for x in sorted(records,key=lambda x:len(x['path'])):
 if not any(x['path'].startswith(g['path']+'/') for g in groups):groups.append({'path':x['path'],'folders':sum(y['path']==x['path'] or y['path'].startswith(x['path']+'/') for y in records)})
data={'folders':records,'groups':groups,'references':refs,'textFilesRead':scanned,'linksSkipped':links}
(O/'audit.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
for name,rows in [('folder-inventory.csv',records),('current-references.csv',refs)]:
 with (O/name).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=list(rows[0]) if rows else ['none']);w.writeheader();w.writerows(rows)
(O/'git-status-before.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout))
print(json.dumps({'emptyDirectories':len(records),'topGroups':len(groups),'guidReferences':sum(x['kind']=='guid' for x in refs),'pathReferences':sum(x['kind']=='path' for x in refs),'referenced':dict(collections.Counter(x['target'] for x in refs))},ensure_ascii=False,indent=2))
