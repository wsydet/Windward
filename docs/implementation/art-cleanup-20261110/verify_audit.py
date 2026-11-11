"""Verify reports and protected source files; no project or asset mutations."""
from pathlib import Path
from collections import Counter
import json,gzip,hashlib,re,os
from urllib.parse import unquote
O=Path(__file__).resolve().parent;R=O.parents[2]
if not (O/'validation-results.json').exists():
 (O/'validation-results.json').write_text('{"status":"verification-running"}\n',encoding='utf-8')
def disk(p):return Path('\\\\?\\'+str(R/p)) if os.name=='nt' else R/p
def read(n):
 if n.endswith('.gz'):
  with gzip.open(O/n,'rt',encoding='utf-8') as z:return json.load(z)
 p=O/n;j=json.loads(p.read_text(encoding='utf-8-sig'))
 if isinstance(j,dict) and 'compressed' in j:
  with gzip.open(p.parent/j['compressed'],'rt',encoding='utf-8') as z:return json.load(z)
 return j
def sha(p):return hashlib.sha256(disk(p).read_bytes()).hexdigest()
b=read('baseline-assets.json.gz');changed=[];guids=[]
for a in b:
 p=a['path'];q=disk(p)
 if not q.is_file() or sha(p)!=a['sha256']:changed.append(p)
 if a['metaSha256']:
  m=disk(p+'.meta')
  if not m.is_file() or sha(p+'.meta')!=a['metaSha256']:changed.append(p+'.meta')
  if m.is_file():
   match=re.search(r'^guid: ([a-f0-9]{32})',m.read_text(encoding='utf-8-sig'),re.M)
   if match:guids.append(match[1])
entries=read('delete-manifest.json');keep=read('keep-membership.json.gz');cpaths={a['path'] for a in entries};overlap=sorted(cpaths&set(keep));badready=[];missing=[]
for a in entries:
 if not disk(a['path']).is_file() or sha(a['path'])!=a['sha256']:missing.append(a['path'])
 if a.get('metaPath') and (not disk(a['metaPath']).is_file() or sha(a['metaPath'])!=a['metaSha256']):missing.append(a['metaPath'])
 if a['status']=='isolated-candidate' and any(a.get(k) for k in ['incomingOutsideProposal','incomingWithinProposal','codeUsers','webSourceUsers','documentLinkUsers']):badready.append(a['path'])
 forbidden=[p for p in cpaths if p.startswith(('Migration/','Assets/Game/Development/Windward/OriginalRoomReferences20261109/','docs/implementation/evidence/','.utmp/','Packages/','LocalPackages/'))]
sourcebase='Assets/Game/Development/Windward/OriginalRoomReferences20261109/';idx=json.loads(disk(sourcebase+'reference-index.json').read_text(encoding='utf-8-sig'));imagechecks=0;sourcebad=[]
for r in idx['entries']:
 for v in r.get('images',{}).values():
  for p in [sourcebase+v['file'],v['source'].replace('\\','/')]:
   imagechecks+=1
   if not disk(p).is_file() or sha(p)!=v['sha256']:sourcebad.append(p)
copies=read('preview-evidence-copies.json');copybad=[];copyn=0
for r in copies:
 for p in r['preservedCopies']:
  copyn+=1
  if not disk(p).is_file() or sha(p)!=r['sha256']:copybad.append(p)
links=[];linkcount=0
for p in O.glob('*.md'):
 for target in re.findall(r'\]\(([^)]+)\)',p.read_text(encoding='utf-8')):
  t=unquote(target.strip('<>').split('#')[0])
  if not t or re.match(r'^\w+://',t):continue
  linkcount+=1;q=p.parent/t
  try:rel=q.resolve().relative_to(R).as_posix();ok=disk(rel).exists()
  except ValueError:ok=q.exists()
  if not ok:links.append({'document':p.name,'target':t})
business=read('business-assets.json');menu=next(a for a in business if a['type']=='WindwardMenuCatalog')
result={'assetChecks':len(b),'metaChecks':sum(bool(a['metaSha256']) for a in b),'changedFiles':changed,'duplicateAssetGuids':[g for g,n in Counter(guids).items() if n>1],'proposalRows':len(entries),'proposalRetainedOverlap':overlap,'invalidIsolatedCandidates':badready,'proposalMissingOrChanged':missing,'forbiddenSourceCandidates':forbidden,'originalReferenceEntries':len(idx['entries']),'originalImageAndSourceHashChecks':imagechecks,'sourceHashFailures':sourcebad,'preservedPreviewCopyHashChecks':copyn,'previewCopyHashFailures':copybad,'localMarkdownLinksChecked':linkcount,'brokenLocalLinks':links,'formalMenuFirst':menu['fields'].get('_first'),'movesOrDeletesPerformed':False,'codeOrUnityAssetWrites':False,'playOrCompileRequested':False}
(O/'validation-results.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8');print(result)
assert not any([changed,result['duplicateAssetGuids'],overlap,badready,missing,forbidden,sourcebad,copybad,links]),'Audit verification failed; see validation-results.json'
