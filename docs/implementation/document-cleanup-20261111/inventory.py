"""Audit owned Markdown; protect evidence, source data and Unity bytes. No document deletion."""
import pathlib,json,hashlib,collections,csv,gzip,datetime,os,re,subprocess,runpy
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/document-cleanup-20261111';O.mkdir(exist_ok=True)
stamp=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).strftime('%Y%m%d-%H%M%S');B=R/'.utmp/ember-doc-maintenance/before'/('document-cleanup-20261111-'+stamp);assert not B.exists();B.mkdir(parents=True)
files=sorted(p for base in [R/'docs/design',R/'docs/implementation'] for p in base.rglob('*.md') if O not in p.parents);helper=runpy.run_path(str(R/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'));rows=[];contents={};groups=collections.defaultdict(list);links=[]
current={'docs/implementation/project-folder-map-20261111/README.md','docs/implementation/empty-folder-cleanup-20261111/README.md','docs/implementation/development-layout-execution-20261110/README.md','docs/implementation/level-cleanup-execution-20261110/README.md','docs/implementation/build-web-cleanup-execution-20261110/README.md','docs/implementation/art-relocation-and-route-20261110/README.md','docs/implementation/evidence/passability-20261107/two-room-deferred-closeout-20261110.md','docs/implementation/evidence/passability-20261107/remaining-verification-20261110.md'}
superseded={'docs/implementation/continuation-prompt-20261031.md':'docs/implementation/continuation-prompt-20261111.md','docs/implementation/graph-window-current-candidate-20261103.md':'docs/implementation/current-state.md','docs/implementation/map-inventory-20261110/README.md':'docs/implementation/development-layout-execution-20261110/README.md','docs/implementation/project-file-view-20261110/README.md':'docs/implementation/project-folder-map-20261111/README.md','docs/implementation/development-layout-proposal-20261110/README.md':'docs/implementation/development-layout-execution-20261110/README.md','docs/implementation/build-web-cleanup-audit-20261110/README.md':'docs/implementation/build-web-cleanup-execution-20261110/README.md','docs/implementation/level-cleanup-manifest-20261110/README.md':'docs/implementation/level-cleanup-execution-20261110/README.md','docs/implementation/art-cleanup-20261110/README.md':'docs/implementation/level-cleanup-execution-20261110/README.md','docs/implementation/art-replacement-plan-20261110/README.md':'docs/implementation/art-relocation-and-route-20261110/README.md','docs/implementation/S3-flying-mantis-route.md':'docs/implementation/evidence/passability-20261107/two-room-deferred-closeout-20261110.md','docs/implementation/S3-travel-mantis-checkpoint-exit.md':'docs/implementation/evidence/passability-20261107/two-room-deferred-closeout-20261110.md'}
for p in files:
 name=p.relative_to(R).as_posix();raw=p.read_bytes();text=raw.decode('utf-8-sig');contents[name]=text;h=hashlib.sha256(raw).hexdigest();groups[h].append(name)
 if name in current:kind='current-fact-or-status';action='keep as current scoped authority';reason='Latest execution/status record; qualification remains limited to recorded scope'
 elif '/evidence/' in name:kind='protected-evidence';action='preserve original bytes';reason='Execution provenance, before/after snapshot or failure/success evidence; identical bytes do not erase distinct context'
 elif name in superseded:kind='superseded-entry-or-plan';action='add precise superseded scope and current entry; preserve body';reason='Replacement execution/adoption record explicitly identified'
 elif name.startswith('docs/design/'):kind='design-rule-or-discussion';action='keep; implementation status from current execution index';reason='Contains design constraints, product decisions, undecided tasks or source discussion; not judged obsolete by date'
 elif name=='docs/implementation/README.md':kind='mixed-progress-index';action='replace navigation; preserve entire original as same-directory historical index';reason='Conflicting dated current/pending entries and obsolete route/asset state'
 else:kind='topic-record-needs-scoped-review';action='keep; index as topic/history, not automatic execution instruction';reason='No proof that unique design/todo/evidence has been fully replaced; metadata audit is not a full semantic acceptance review'
 titles=re.findall(r'^#{1,3}\s+(.+)$',text,re.M)
 rows.append({'path':name,'bytes':len(raw),'sha256':h,'title':titles[0] if titles else '', 'category':kind,'action':action,'reason':reason,'replacement':superseded.get(name,''),'inboundDocuments':0})
 for line,target in helper['local_links'](text):
  if target.startswith('#') or '://' in target:continue
  bare=target.split('#',1)[0].split('?',1)[0]
  try:dest=pathlib.Path(os.path.abspath(p.parent/bare.replace('\\','/'))).relative_to(R).as_posix()
  except ValueError:continue
  links.append({'source':name,'line':line,'target':target,'resolvedPath':dest})
incoming=collections.defaultdict(set)
for x in links:incoming[x['resolvedPath']].add(x['source'])
for x in rows:x['inboundDocuments']=len(incoming[x['path']])
(O/'document-inventory.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
for n,xs in [('document-inventory.csv',rows),('document-links.csv',links)]:
 with (O/n).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=list(xs[0]));w.writeheader();w.writerows(xs)
dups=[{'sha256':h,'paths':ps,'allEvidence':all('/evidence/' in p for p in ps),'decision':'preserve originals; same bytes have separate before/after provenance'} for h,ps in groups.items() if len(ps)>1];(O/'duplicate-groups.json').write_text(json.dumps(dups,ensure_ascii=False,indent=2),encoding='utf-8')
# Copy all source Markdown being edited, never evidence originals or HEAD.
targets=set(superseded)|{'docs/implementation/README.md','docs/design/README.md','docs/design/implementation/README.md'}
for name in targets:
 dest=B/name;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((R/name).read_bytes())
# Preserve existing evidence Markdown and all owned Markdown checksums; content is never removed blindly.
(O/'before-markdown.json').write_text(json.dumps([{'path':x['path'],'sha256':x['sha256'],'bytes':x['bytes']} for x in rows],ensure_ascii=False,indent=2),encoding='utf-8')
protected=[]
for root in ['Assets','Packages','Tools','ProjectSettings']:
 for p in pathlib.Path('\\\\?\\'+str(R/root)).rglob('*'):
  if p.is_file():protected.append({'path':pathlib.Path(os.path.relpath(p,'\\\\?\\'+str(R))).as_posix(),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(O/'protected-project-files.json.gz').write_bytes(gzip.compress(json.dumps(protected,ensure_ascii=False).encode()));(O/'git-status-before.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout))
env={'unity':(R/'ProjectSettings/ProjectVersion.txt').read_text(encoding='utf-8'),'manifestSHA256':hashlib.sha256((R/'Packages/manifest.json').read_bytes()).hexdigest(),'lockSHA256':hashlib.sha256((R/'Packages/packages-lock.json').read_bytes()).hexdigest(),'emberDeclared':json.loads((R/'Packages/manifest.json').read_text(encoding='utf-8'))['dependencies']['com.ember'],'emberResolved':json.loads((R/'Library/PackageCache/com.ember@5fe4a59b381e/package.json').read_text(encoding='utf-8'))['version'],'mode':'consumer; no Unity or web operation'};(O/'environment.json').write_text(json.dumps(env,ensure_ascii=False,indent=2),encoding='utf-8')
state={'status':'inventory and backups complete; documentation changes pending','backupRoot':B.relative_to(R).as_posix(),'ownedMarkdown':len(rows),'evidenceMarkdown':sum('/evidence/' in x['path'] for x in rows),'exactDuplicateGroups':len(dups),'targetedExistingDocs':len(targets),'protectedProjectFiles':len(protected),'actualDeletes':0,'bulkArchiveExecuted':False};(O/'state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(state,ensure_ascii=False,indent=2))
