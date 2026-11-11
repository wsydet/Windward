"""Finalize documentation checks, exact asset move register, and handoff state."""
import pathlib,json,gzip,csv,collections,hashlib,subprocess,re,os,runpy,urllib.parse,datetime
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/development-layout-execution-20261110';D=R/'.utmp/ember-doc-maintenance';s=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/s['backupRoot'];moves=json.loads((O/'approved-root-moves.json').read_text(encoding='utf-8'))
def load(n):return json.loads((O/n).read_text(encoding='utf-8-sig'))
def write(n,x):(O/n).write_text(json.dumps(x,ensure_ascii=False,indent=2),encoding='utf-8')
def remap(p):
 for m in moves:
  if p==m['source'] or p.startswith(m['source']+'/'):return m['target']+p[len(m['source']):]
 return p
before=json.loads((D/'development-layout-before.json').read_text(encoding='utf-8'));after=json.loads((D/'development-layout-after.json').read_text(encoding='utf-8'));key=lambda x:(x['path'],x['target'],x['kind']);a=collections.Counter((remap(x['path']),x['target'],x['kind']) for x in before['issues']);b=collections.Counter(key(x) for x in after['issues']);new=list((b-a).elements());resolved=list((a-b).elements());result={'mode':'consumer','beforeIssues':len(before['issues']),'afterIssues':len(after['issues']),'newIssuesAfterDocumentPathMapping':new,'resolvedIssuesAfterDocumentPathMapping':resolved,'strictExitCode':1 if after['issues'] else 0,'movedSourceDocumentKnownIssues':7,'note':'Seven pre-existing missing contact-sheet/world-image links moved with the byte-identical Mountain source-handoff.md; compare baseline document paths through approved root mapping.'};write('document-verification.json',result);assert not new,repr(new[:20])
approved=json.loads(gzip.decompress((O/'approved-assets.json.gz').read_bytes()));moved=[x for x in approved if x['status']=='proposed-move'];assert len(moved)==5089
with (O/'actual-asset-moves.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=['source','target','guid','bytes','sha256','metaSHA256']);w.writeheader();w.writerows({k:x[k] for k in w.fieldnames} for x in moved)
cat=load('catalog-verification.json');rows=[]
for path in cat['missingPaths']:
 old=path
 for m in moves:
  if path.startswith(m['target']+'/'):old=m['source']+path[len(m['target']):];break
 rows.append({'currentCatalogPath':path,'beforeCatalogPath':old,'status':'pre-existing unregistered catalog entry; not a newly broken object reference','action':'independent review; no generation/deletion in this task'})
with (O/'preexisting-unregistered-catalog.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
p=O/'README.md';t=p.read_text(encoding='utf-8');t+='''
## 清单与最终文档核查

- [当前路径与稳定身份JSON](current-roots.json)：后续对话优先使用；旧提案/旧白名单继续保留为迁移前审计记录。
- [5,089份逐资产实际迁移CSV](actual-asset-moves.csv)：原路径、新路径、GUID、原件和meta指纹；目录meta随MoveAsset保留。
- [351项原有未登记catalog路径](preexisting-unregistered-catalog.csv)：具体列项，独立待审查，不在本次删除范围。
- [文档验证](document-verification.json)：consumer前后均2,445项既有问题；按本次目录迁移映射文档路径后，新增0。7条原有参考图联系表/世界图缺链随source-handoff.md搬家，来源原件保持，不把文件路径变化计成新增问题。strict因历史问题非零。
- [最终现场](final-unity-state.json)、[最终Console](final-console.json)：FrameworkScene干净编辑态，非Play/Trial/编译/更新、LastError为空；未在最终编译后继续改C#。
''';p.write_text(t,encoding='utf-8')
helper=runpy.run_path(str(R/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'));missing=[];checked=0
for p in O.glob('*.md'):
 for line,target in helper['local_links'](p.read_text(encoding='utf-8')):
  if target.startswith('#') or urllib.parse.urlsplit(target).scheme:continue
  path=os.path.abspath(p.parent/urllib.parse.unquote(target.split('#')[0]).replace('\\','/'));checked+=1
  if not pathlib.Path(path).exists():missing.append({'path':p.name,'line':line,'target':target})
result.update(finalHandoffLinksChecked=checked,finalHandoffMissingTargets=missing);write('document-verification.json',result);assert not missing,repr(missing)
for x in load('document-edits.json'):
 assert hashlib.sha256((R/x['backup']).read_bytes()).hexdigest()==x['beforeSHA256'];assert hashlib.sha256((R/x['path']).read_bytes()).hexdigest()==x['afterSHA256']
fv=load('file-verification.json');assert not(fv['missing'] or fv['changedMetas'] or fv['unexpectedChanges']);db=load('asset-database-comparison.json');assert not(db['missingGuids'] or db['extraGuids'] or db['changedGuidDependencySetsOrTypes']);assert db['buildGuidsEnabledAndOrderEqual'];scene=load('scene-comparison.json');assert not scene['sceneDifferences'] and all(x['equalPixels'] for x in scene['images']);last=load('final-unity-state.json');assert not(last['compiling'] or last['updating'] or last['scriptCompilationFailed'] or last['trialActive'] or last['trialError'])
s.update(status='complete',finishedLocal=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).isoformat(),movesStarted=True,movedRoots=18,movedAssets=5089,deletedAssets=0,editorCodeFiles=9,pathOnlyAssetFields=163,unityCompilationVerified=True,sourceGuidAndDependencySetsUnchanged=True,collisionAndDisplayUnchanged=True,documentNewIssues=0,preexistingUnregisteredCatalogPaths=351,playStarted=False);write('state.json',s)
(O/'git-status-after.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout));print(json.dumps(s,ensure_ascii=False,indent=2))
