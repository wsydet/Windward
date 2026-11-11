"""Report-only classification and approval manifests. Does not archive or delete targets."""
import pathlib,json,gzip,csv,collections,hashlib,os,datetime
O=pathlib.Path('docs/implementation/build-web-cleanup-audit-20261110')
def load(n):
 p=O/n;return json.loads(gzip.decompress(p.read_bytes())) if n.endswith('.gz') else json.loads(p.read_text(encoding='utf-8-sig'))
def save(n,v):
 b=json.dumps(v,ensure_ascii=False,indent=None if n.endswith('.gz') else 2).encode();(O/n).write_bytes(gzip.compress(b,mtime=0) if n.endswith('.gz') else b)
def table(n,rows,keys=None):
 rows=list(rows);keys=keys or list(rows[0])
 with (O/n).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=keys,extrasaction='ignore');w.writeheader()
  for x in rows:w.writerow({k:json.dumps(x.get(k),ensure_ascii=False) if isinstance(x.get(k),(list,dict)) else x.get(k,'') for k in keys})
 if n=='delete-manifest.csv':
  p=O/n;(O/(n+'.gz')).write_bytes(gzip.compress(p.read_bytes(),mtime=0));p.unlink()
def md(n,s):(O/n).write_text(s,encoding='utf-8')
def size(n):return f'{n/1073741824:.2f} GiB' if n>=1073741824 else f'{n/1048576:.2f} MiB'
scope=load('scope-files.json.gz');builds=load('build-packages.json');summary=load('summary.json');groups=load('web-groups.json');locks=load('dependency-lock-checks.json.gz');logs=load('web-log-review.json');dist=load('dist-source-copy-check.json.gz');blobs=load('build-archive-blob-plan.json.gz');layouts=load('build-directory-layouts.json')
refs=load('build-references.json.gz') if (O/'build-references.json.gz').exists() else [];bybuild=collections.defaultdict(list)
for i,x in enumerate(refs,1):x['id']=f'BREF{i:05}';bybuild[x['targetBuild']].append(x)
table('build-reference-actions.csv',[{**x,'action':'历史描述/报告保留原义；若删除展开包，先留完整归档与还原指引。启动/复现脚本须先还原原路径，不冒用当前源码重建。'} for x in refs],['id','targetBuild','file','line','sourceKind','pathExplicit','action'])
bygroup=collections.defaultdict(list)
for x in scope:bygroup[x['group']].append(x)
buildtable=[];packages=[]
for x in builds:
 paths={p['relativeToGroup'] for p in bygroup[x['name']]};required=['Windward.exe','UnityPlayer.dll','Windward_Data/Managed/Assembly-CSharp.dll'];missing=[p for p in required if p not in paths];rs=bybuild[x['name']];docs=sorted({r['file'] for r in rs if r['sourceKind']=='document'});tools=sorted({r['file'] for r in rs if r['sourceKind']=='code-or-tool'});evidence=sorted({r['file'] for r in rs if r['sourceKind']=='evidence-record'})
 dataLayout='data.unity3d压缩容器（未展开，不判损坏）' if 'Windward_Data/data.unity3d' in paths else '展开数据目录' if 'Windward_Data/globalgamemanagers' in paths else '数据布局待确认'
 titles=[]
 for doc in docs:
  p=pathlib.Path(doc)
  if p.exists():
   for line in p.read_text(encoding='utf-8-sig').splitlines():
    if line.startswith('# '):titles.append(line[2:].strip());break
 role='；'.join(titles[:3]) or ('包内S8准备交接README＋构建/运行记录，非发行验收' if x['evidenceFiles'] else '历史专项包，依据对应工具/构建记录；无运行资格推定' if rs else '本轮当前源码/文档扫描未找到具体引用，独有版本用途待确认')
 row={**x,'referenceRows':len(rs),'documents':docs,'toolCallers':tools,'evidenceRecords':evidence,'requiredRuntimeFilesMissing':missing,'dataLayout':dataLayout,'role':role,'decision':'保留完整版本；可在去重归档并实还原校验后删除展开目录','directDeleteApproved':False,'archiveFirst':True,'refIds':[r['id'] for r in rs]};packages.append(row)
 buildtable.append({k:row[k] for k in ['name','path','files','bytes','packageSHA256','runtimePayloadSHA256','symbolFiles','referenceRows','documents','toolCallers','requiredRuntimeFilesMissing','dataLayout','role','decision']})
table('build-decisions.csv',buildtable);save('build-decisions.json.gz',packages)
labels={'web-dependency':('D1-web-dependencies','锁文件与根声明匹配、已安装版本匹配的依赖安装目录；自有源码/配置/环境/锁文件另处保护','确认后停止相关进程、备份当前安装目录、复核指纹；重装仅按原锁，不升级；不能证明全部包从未手工补丁'),
 'web-dist':('D2-old-site-dist','旧站打包输出；1929项有保留源码同SHA副本，其余53项编译/打包产物','确认后备份dist；保留web/public/.openai/脚本/锁及云草稿；确认无本机服务使用；不重新导出rooms.json'),
 'web-log':('D3-logs-after-evidence-archive','历史迁移/预览错误日志，含EBUSY等；未找到同SHA现存副本','先逐文件原样归档、校验SHA、保存索引，再删工作目录副本；只删所列8文件，不碰.git/logs'),
 'build':('D4-builds-after-verified-archive','37份完整包及运行载荷指纹均不同；保留历史版本、符号和原件，去重后移除展开副本','先建立完整CAS归档及目录布局、实际还原验证37包后，才可删除所列展开文件；启动脚本与文档入口同步处理')}
manifest=[]
for x in scope:
 batch,reason,prereq=labels[x['kind']];manifest.append({**x,'batch':batch,'reason':reason,'status':'待确认；归档和还原门槛未完成，不可单独删' if x['kind'] in ['build','web-log'] else '待确认；备份/服务检查/指纹复核后执行','archiveRequired':x['kind'] in ['build','web-log'],'prerequisites':prereq,'referenceIDs': [r['id'] for r in bybuild[x['group']]] if x['kind']=='build' else [],'executed':False})
save('delete-manifest.json.gz',manifest)
table('delete-manifest.csv',manifest,['path','group','batch','kind','bytes','sha256','modifiedNs','status','archiveRequired','reason','prerequisites','executed'])
batches=[]
for batch in sorted({x['batch'] for x in manifest}):
 xs=[x for x in manifest if x['batch']==batch];batches.append({'batch':batch,'files':len(xs),'bytes':sum(x['bytes'] for x in xs),'roots':sorted({x['group'] for x in xs}),'archiveFirst':any(x['archiveRequired'] for x in xs),'executed':False})
save('approval-batches.json',batches);table('approval-batches.csv',batches)
# Pure manifest closure simulation: no archive object is created and no runtime launched.
blobmap={x['sha256']:x for x in blobs};closure=[]
for x in builds:
 xs=bygroup[x['name']];rebuilt=[]
 for f in xs:
  assert f['sha256'] in blobmap and blobmap[f['sha256']]['bytes']==f['bytes'];rebuilt.append(f['relativeToGroup']+'\0'+f['sha256']+'\n')
 h=hashlib.sha256(''.join(sorted(rebuilt)).encode()).hexdigest();assert h==x['packageSHA256'];closure.append({'package':x['name'],'manifestClosureMatches':True,'files':len(xs),'packageSHA256':h,'actualArchiveCreated':False,'actualRestoreTested':False})
save('archive-manifest-closure-check.json',closure)
archiveplans=[]
for x in builds:archiveplans.append({'package':x['name'],'originalRoot':x['path'],'manifestTarget':'.utmp/build-web-cleanup-approved-<执行时间>/build-cas/packages/'+x['name']+'.json','files':len(bygroup[x['name']]),'packageSHA256':x['packageSHA256'],'directoryLayoutFrom':'build-directory-layouts.json','action':'保留所有相对路径/文件SHA/大小/目录形状；从1311个SHA对象还原，不丢符号/README/失败状态','executed':False})
table('build-archive-plan.csv',archiveplans)
sources=load('protected-web-files.json.gz');keepRoots=[]
for w in ['docs/Tools/RoomTerrainLab','docs/Tools/RoomTerrainLabMiaoda']:
 for p in sorted(pathlib.Path(w).iterdir()):
  if p.name in ['node_modules','dist','logs']:continue
  rel=p.as_posix();count=sum(x['path']==rel or x['path'].startswith(rel+'/') for x in sources);keepRoots.append({'path':rel,'files':count,'role':'独立Git历史' if p.name=='.git' else '环境/平台配置（不输出内容）' if p.name.startswith(('.env','.npmrc','.spark')) else '源码/数据/锁/构建脚本/历史或草稿来源','action':'保留，不在删除清单；不改配置或云端/浏览器数据'})
table('protected-web-roots.csv',keepRoots);table('log-decisions.csv',logs,['path','bytes','sha256','lines','eventKeywordCounts','timestampRange','existingIdenticalCopies','decision'])
summary['buildPackageDuplicateGroups']=[v for v in (lambda d:list(d.values()))(__import__('functools').reduce(lambda d,x:(d[x['packageSHA256']].append(x['name']) or d),builds,collections.defaultdict(list))) if len(v)>1];summary['batches']=batches;summary['buildReferenceRows']=len(refs);summary['referenceScanComplete']=(O/'reference-scan-summary.json').exists();summary['protectedWebFiles']=len(sources);summary['archivePotentialSavingsBytes']=summary['buildBytes']-summary['uniqueBuildBytes'];save('decision-summary.json',summary)
md('builds.md','# 37份历史构建的逐包决定\n\n37份完整包和剔除符号/顶层说明后的运行载荷均无相同指纹组；字节不同不等于37套不同玩法，但不能据此认定其中一包可无损替代另一包。当前源码/依赖/关卡已变化，重建不保证复现旧包。**本轮不提出直接丢弃任何独有版本**。建议保留完整去重归档后再清除展开目录；全部未执行。\n\n完整用途/引用/指纹/符号/必要文件检查见[CSV](build-decisions.csv)及build-decisions.json.gz。下面缺项是静态完整性线索，不是运行测试；缺项版本也作为可能的失败原件保留。\n\n|构建目录|MiB|文件|符号文件|引用行|必要文件缺项|决定|\n|---|---:|---:|---:|---:|---|---|\n'+'\n'.join(f"|{x['path']}|{x['bytes']/1048576:.2f}|{x['files']}|{x['symbolFiles']}|{x['referenceRows']}|{', '.join(x['requiredRuntimeFilesMissing']) or '无'}|先保留完整档案，再删展开副本|" for x in packages)+'\n\n引用类型包括说明、构建生产代码、启动/复现脚本和历史记录，不把每条提及都等同现行运行依赖。完整行号/文件见[引用动作表](build-reference-actions.csv)。当前Tools/Start-WindwardS8Prepared.ps1等脚本若输入被归档，必须先还原原包路径；不能擅自将它改指另一个exe。目录里的DoNotShip符号也纳入归档，不单独作为垃圾删除。\n')
md('archive-plan.md',f'''# 构建与日志的保留方案（尚未实施）

37个构建展开合计{size(summary['buildBytes'])}，15,406个文件。按全文件SHA去重，仅1,311个不同字节对象，合计{size(summary['uniqueBuildBytes'])}；重复存储字节约{size(summary['archivePotentialSavingsBytes'])}。这是未压缩对象数据量，不含索引/备份开销，也不是已释放空间。

建议在`.utmp/build-web-cleanup-approved-<执行时间>/build-cas/`建立原件档案：`blobs/<SHA前2位>/<SHA>`保存一份原字节；`packages/<原构建名>.json`保留每个文件的相对路径、SHA/大小/时间和原目录布局。保留37个版本的独立包身份，不把不同版本合并成一份游戏。[逐包目标](build-archive-plan.csv)、build-archive-blob-plan.json.gz列每个对象及所有原路径，build-directory-layouts.json保留空目录等形状。

本轮只校验了“清单引用的全部对象齐全，重排清单可算回原包指纹”，见archive-manifest-closure-check.json。**没有创建实际归档、没有做实际还原、没有运行exe。** 它不能代替执行时的完整读回与还原校验。

确认D4后先复制全部唯一对象，逐项SHA核对，再将37包逐一还原到验证目录核对完整相对路径/文件SHA/目录形状/包指纹。确认失败原件和调试符号没有丢、修正文档/复现入口指引后，才删除delete-manifest.csv中Builds的15,406个展开文件。不可只复制Windward.exe，不可单独删重复DLL或DoNotShip。任何一包不能完整还原即不删该包。

日志的8份原件另存同批`log-originals/<原相对路径>`并核对SHA，记录EBUSY等迁移失败证据；现未发现同SHA现存副本，不会以“轮转/体积大”判废。归档后才可清理工作目录中的8个副本。

归档根和此前清理回退包分开，保护新旧所有原件。若选择不建立完整档案，则D3日志和D4构建保持原处，不能只确认“删缓存”就顺带删除。源码、网页草稿与云端发布数据始终不在本方案操作范围。
''')
locktable='\n'.join(f"|{x['web']}|{x['lockfileVersion']}|{len(x['installedPackageChecks'])}|{len(x['missingNonOptional'])}|{len(x['versionMismatches'])}|{'一致' if x['rootDependenciesMatch'] else '不一致'}|" for x in locks)
md('web.md',f'''# 两套网页工具：源码、依赖、产物与日志

当前本地维护源为RoomTerrainLabMiaoda；RoomTerrainLab保留旧Sites源码和冻结基线，其Start-Lab.cmd现只打开妙搭网址。依据两仓package/build脚本、Miaoda/MIGRATION.md及docs/implementation/miaoda-migration-20261103.md的后续发布闭环，未访问线上、未安装/构建/启动服务。

|工程|lockfileVersion|锁内包检查|缺少非optional包|版本不符|根依赖声明|
|---|---:|---:|---:|---:|---|
{locktable}

版本匹配只证明包元数据一致，未与远端registry逐文件校验，不能据此保证node_modules从未手工补丁。完整目录SHA/逐文件SHA已记录；D1确认后先备份当前安装目录。恢复使用原package-lock及原环境，不升级依赖；旧站有npm run install:ci脚本，Miaoda按原锁安装。未实际验证重装成功，不保证无网络/私有依赖凭据时可立即恢复。

旧RoomTerrainLab/dist共1,982文件：1,929项在web/public等保留区有同SHA原件（含部署标识副本），其余53项是框架编译/打包输出。未发现local-progress/draft数据库路径线索；未查询、清理云端或浏览器草稿。dist-source-copy-check.json.gz逐项列源副本。D2只删输出，保留web、public、app、worker、cloud、脚本、锁和所有平台身份。

Miaoda/dist当前无文件，仅有空目录；上轮已删除批准产物，本次不重复列为待删文件。旧站logs目录不存在，.git/logs是版本历史，排除。Miaoda/logs有8份、{size(sum(x['bytes'] for x in logs))}，关键词统计含EBUSY/连接失败/错误，不导出日志正文。migration-server.log含EBUSY，与迁移记录中Windows SDK日志轮转限制对应；所有8份尚无已知同SHA副本，按原始证据先归档。

[保护根表](protected-web-roots.csv)及protected-web-files.json.gz列7,297个范围外文件：自有源码、frozen rooms/unity-baseline、规则/素材与资产包、package/lock、.env/.env.local/.npmrc等环境配置、嵌套.git、.openai/.spark/.sites-runtime、.wrangler/草稿存储、部署来源全部保留。只读统计未输出环境值或日志正文，不执行任何发布、数据库或草稿操作。

本次进程采样见process-snapshot.json；采样未发现可识别的目标进程不能保证未来无服务使用。确认执行前还须核查本机/WSL等实际使用者、活动构建、打开的exe/日志。文件变化或占用时停止相应项，不强制结束用户会话。
''')
batchrows='\n'.join(f"|{x['batch']}|{x['files']:,}|{size(x['bytes'])}|{'先归档并验证后才删' if x['archiveFirst'] else '确认、备份及占用检查后可执行'}|" for x in batches)
md('README.md',f'''# Builds与网页依赖/产物/日志清理提案 · 2026-11-10

**本轮只读核查并保存具体清单，未删除、移动、归档原件或修改任何目标文件。全部等待用户确认。** 不改Unity资产/玩法/正式路线、其他资源、已有备份、网页源码/基准/环境/云草稿，不运行exe、Unity Play、npm install/build或发布。

范围仅Builds的37个Windows64包，以及RoomTerrainLab、RoomTerrainLabMiaoda的根node_modules/dist/logs。核查184,329文件、{size(summary['scopeBytes'])}，逐文件SHA、大小、时间均保存。无符号链接/目录联接跳转、读取错误0。此前批准的Miaoda dist已空，本轮不重复算入。

## 可确认的具体批次

|批次|文件数|体积|执行资格|
|---|---:|---:|---|
{batchrows}

**建议先确认D1/D2；D3/D4单独决定是否做保真归档。** D4并不是直接丢弃37份历史构建。37份整包和运行载荷均无完全相同组，含失败/准备/专项版本，当前源码已改变，不能许诺随时重建旧二进制。推荐将全部版本无损去重归档后，再清除散放的展开目录；原字节去重后约1.63 GiB，重复存储约7.63 GiB，但未含临时回退备份和索引，不承诺即时净释放。

|材料|内容|
|---|---|
|[逐文件删除CSV](delete-manifest.csv.gz)|184,329个确切路径、SHA/大小/批次、理由和门槛；不是目录通配删除命令|
|[完整删除数据](delete-manifest.json.gz)|同一集合，包含原包相对路径/引用编号/时间/执行状态|
|[逐包构建决定](builds.md)|37个包逐项大小、符号、指纹及引用用途；独有版本保留|
|[构建CSV](build-decisions.csv)|每包文件数、完整与运行载荷SHA、文档/工具调用及静态缺项|
|[去重档案与回退方案](archive-plan.md)|每个原目录到包manifest、1,311个共享SHA对象、实际还原前置条件|
|[网页核查](web.md)|两套锁文件检查、dist源副本、日志证据、保护源码/配置/草稿边界|
|[日志逐项表](log-decisions.csv)|8份原件的SHA、大小、事件统计及保留理由，不输出正文|
|[引用处理表](build-reference-actions.csv)|构建说明、代码/启动/复现及证据记录的文件/行号和下一步动作|
|[保留的网页根](protected-web-roots.csv)|源码、锁、环境、Git及草稿/部署来源，不在删除清单|

## 处理依据

- D1：两套package-lock与根依赖匹配，893/1,585条安装包元数据检查，无缺少非optional项或版本不符。可按原锁重装，仍先备份以保护潜在手工补丁，未实际联网验证恢复。
- D2：旧站输出中1,929项有保留源副本同SHA；余53编译/打包文件可按当前保留源码重建。原冻结数据不重导出，不删除旧站源工程、嵌套Git或任何草稿。
- D3：8个日志均含历史迁移/预览记录，未找到同SHA原件副本，保留证据后才能清工作副本，不将.git/logs纳入。
- D4：不同指纹只证明字节版本不同，不自动证明玩法差异或验收等级。保留37个原包身份和全部数据/符号/README，SHA去重降低重复字节。清单闭包模拟通过，实际归档/还原尚未执行。

## 确认后的执行和回退

1. 按本批指纹重新确认目录边界、源/锁/环境和进程/文件占用；不依据修改时间认定过期。任何新增/改变文件先退出本批重审，不递归扫掉未列项。
2. 独立备份当前安装/输出/日志及所有将改的文档/入口；不使用Git HEAD替代当前工作区，不覆盖已有回退包。D1/D2还原可直接恢复原目录，重建或重装须另核原锁/环境。
3. D3先保留8日志原件，D4先建立完整去重档案并逐包实际还原核对；未满足门槛就保留原处。目录/证据/调试符号一个都不能因去重丢失。
4. 仅处理CSV列出的文件与验证为空的目录。构建启动脚本如需复现，先还原原包，不改指别的exe；文档历史结论保留，实际入口改指档案还原说明或原件副本。
5. 留执行日志、指纹、还原/源保护/链接检查。回退只恢复本批原路径文件，不改Unity/源码/配置/真实存档，不执行发布/依赖升级。

本轮不需要Unity编译；所有结论是只读文件/锁/来源核查，不声称运行包、重装或归档还原验证已经通过。其他资源保持原位。来源接续见[整体文件视图](../project-file-view-20261110/README.md)与[已完成地图清理](../level-cleanup-execution-20261110/README.md)。
''')
print(json.dumps({'files':len(manifest),'batches':batches,'buildRefs':len(refs),'referenceScanComplete':summary['referenceScanComplete']},ensure_ascii=False),flush=True)
