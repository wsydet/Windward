"""Preserve existing document bytes, add archive entries, keep historical claims and tool code."""
import pathlib,json,gzip,collections,os,hashlib,shutil
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-execution-20261110';A=R/'docs/implementation/build-web-cleanup-audit-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8-sig'));B=R/state['backupRoot'];records=[]
def rel(p,fromdir=O):return os.path.relpath(p,fromdir).replace('\\','/')
def edit(p,transform):
 old=p.read_bytes();new=transform(old.decode('utf-8-sig')).encode('utf-8');dest=B/'document-before'/p.relative_to(R);assert not dest.exists(),'Document already backed up';dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(old);p.write_bytes(new);records.append({'path':p.relative_to(R).as_posix(),'backup':dest.relative_to(R).as_posix(),'beforeSHA256':hashlib.sha256(old).hexdigest(),'afterSHA256':hashlib.sha256(new).hexdigest()})
notice='> 2026-11-10 后续执行记录：用户已确认 D1—D4（含 Builds）；正在按完整备份及逐包实际还原门槛执行。当前进度、档案和恢复入口以[清理执行接续](../build-web-cleanup-execution-20261110/README.md)为准。下文统计及“待确认/尚未执行”保留为审计时点，不作为最新状态。\n\n'
for p in [A/'README.md',R/'docs/implementation/project-file-view-20261110/README.md']:
 edit(p,lambda t:t.split('\n',1)[0]+'\n\n'+notice+t.split('\n',1)[1].lstrip('\n'))
p=R/'docs/implementation/stage2-forest-branch-20261029.md';old='[Windward.exe](../../Builds/Windows64/Stage2-ForestBranch-20261029/Windward.exe)';new='[历史构建档案清单]('+rel(B/'build-cas/packages/Stage2-ForestBranch-20261029.json',p.parent)+')（[按原路径还原说明](build-web-cleanup-execution-20261110/README.md)，还原后为原 Windward.exe）';edit(p,lambda t:t.replace(old,new))
(O/'document-edits.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
refs=json.loads(gzip.decompress((A/'build-references.json.gz').read_bytes()));tools=collections.defaultdict(set);docs=collections.defaultdict(set)
for x in refs:
 if x['file'].startswith('Tools/'):tools[x['file']].add(x['targetBuild'])
 elif x['sourceKind']=='document':docs[x['file']].add(x['targetBuild'])
text=['# 历史工具与文档的构建引用接续','','原工具源码与历史测试证据保持原字节；本表登记清理后的使用条件，不重新运行历史脚本。构建包名保留独立身份，不能改指其他 exe。使用前先按[恢复说明](README.md)还原指定包到原 Builds/Windows64/<包名>；许多脚本还依赖上轮已归档的旧候选 Scene/Room，因此仅还原二进制不代表整套旧测试可直接重跑。','','## 33 个代码/工具文件','','|原工具|引用的历史构建|清理后处理|','|---|---|---|']
for f,names in sorted(tools.items()):
 action='历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。' if '/Run-' in f or '/Start-' in f else '历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。'
 text.append('|['+f+']('+rel(R/f)+')|'+', '.join(sorted(names))+'|'+action+'|')
text+=['','## 文档中的版本提及','','历史构建结果、失败和成功证据仍保留原义。下列提及不都代表当前硬依赖；逐行原记录见[原引用表](../build-web-cleanup-audit-20261110/build-reference-actions.csv)。唯一指向被删 exe 的 Markdown 目标已转到该包档案清单及还原说明。','','|文档|所述版本|','|---|---|']
for f,names in sorted(docs.items()):text.append('|['+f+']('+rel(R/f)+')|'+', '.join(sorted(names))+'|')
text+=['','## 网页工具','','- 原 Sites 的 serve_lab.py 静态服务根为旧 dist；清理后若要复现旧站须先还原 RoomTerrainLab-dist。Start-Lab.cmd 的现行妙搭入口保持；未启停服务或修改计划任务。最终宿主只读查询没有发现该命名计划任务。','- 两套前端本地开发/构建需要 node_modules：可恢复本批 ZIP 原安装目录；本轮没有执行 npm ci/install、重建或发布。','- Miaoda 新日志由后续运行时再生成；需要读取本轮前原件时使用 log-originals。8 份历史日志均保留，.git/logs 原位保留。','- 云端/浏览器数据、冻结 JSON、环境配置与根锁文件保留。']
(O/'reference-continuity.md').write_text('\n'.join(text)+'\n',encoding='utf-8')
packages=json.loads((A/'build-packages.json').read_text(encoding='utf-8-sig'));text=['# 37 个历史构建档案入口','','每项均保留原文件字节及原目录形状；实际还原验证结果见[逐包验证](build-restore-results.json)。这是历史二进制档案，不是当前32房正式路线的新构建。','','|原目录名|文件数|逻辑 MiB|档案清单|','|---|---:|---:|---|']
for x in packages:text.append('|'+x['name']+'|'+str(x['files'])+'|'+f"{x['bytes']/1024**2:.2f}"+'|[manifest]('+rel(B/'build-cas/packages'/(x['name']+'.json'))+')|')
(O/'build-archive-index.md').write_text('\n'.join(text)+'\n',encoding='utf-8')
readme='''# Builds 与网页产物清理执行接续 · 2026-11-10

用户已确认 D1—D4，含 Builds。当前为执行中，最终结果以 state.json 和 deletion-journal.json 为准。原计划的早期“待确认/未归档”状态由本记录接续；不会将归档校验称为玩法验收。

## 档案与恢复

独立回退根：`BACKUP_ROOT`。保留整个根，尤其 build-cas/blobs 和 packages 必须一起保存；不要按缓存删除 .utmp。

- [37 个历史构建入口](build-archive-index.md)：包身份、完整数据、符号和目录结构全部保留在 SHA 去重档案。
- [旧工具/文档引用处理](reference-continuity.md)：历史启动器仍指原版本，须先还原；未改指其他构建。
- [网页备份记录](web-backup-progress.json)：两套安装目录与旧站 dist 的完整 ZIP，各文件读回 SHA 已验证。
- [日志原件备份](log-backups.json)：8 个原件，包含失败与迁移证据。
- [执行前源保护指纹](protected-source-before.json)、[原始逐文件批准清单](../build-web-cleanup-audit-20261110/delete-manifest.csv.gz)。

在项目根 PowerShell 中恢复指定旧包（示例；不会启动 exe）：

```powershell
python docs/implementation/build-web-cleanup-execution-20261110/restore_build.py S8-20261026-07-DeltaFixed Builds/Windows64/S8-20261026-07-DeltaFixed
```

该脚本复制并逐文件核对原 SHA/大小、完整路径集合、空目录形状和包指纹。若原位置已有不同文件会停止，不以当前源码重新构建代替旧二进制。需恢复全部时对 build-archive-index 的37个原包名逐个执行，各自传入原路径；本轮已在专用临时目录真实复制还原全部37包。

恢复网页原安装/输出（每次选择一项，目标目录必须不存在；不执行安装或发布）：

```powershell
python docs/implementation/build-web-cleanup-execution-20261110/restore_web.py RoomTerrainLab-node_modules
python docs/implementation/build-web-cleanup-execution-20261110/restore_web.py RoomTerrainLabMiaoda-node_modules
python docs/implementation/build-web-cleanup-execution-20261110/restore_web.py RoomTerrainLab-dist
python docs/implementation/build-web-cleanup-execution-20261110/restore_web.py logs
```

日志恢复拒绝覆盖后续新日志；若已生成新记录，先另存再恢复。修改文档的本轮前原件在回退根 document-before 下，路径和 SHA 见 document-edits.json。恢复后按需复核历史阶段其他依赖，不自动运行旧测试。

## 操作与保护边界

实际操作为先备份及 SHA 读回、37包逐一实际还原，再把每个批准根移至本批 quarantine，重新核对完整文件集合/大小/时间/逐文件 SHA 后用 PowerShell 删除已验证副本。删除日志逐项写入，遇变更或占用停止；不递归扫除未列文件。

Unity Assets、Packages、ProjectSettings、正式路线、当前32房与 Approach、Mountain 参考和来源、其他备份、网页源码/冻结数据/嵌套 Git/环境/根锁文件保持。仅本轮文档入口修订，原证据不覆盖。本轮不需要启动 Unity 或编译，也未运行 exe、安装/升级依赖、重建、提交、推送或发布。

进程只读核查未发现指向目标 Builds/网页工程的 Node/Windward 服务；未结束其他 Node/Python 进程。可见性/相对入口存在限制，另用排他只读文件探针及最终原件指纹门槛补充，不宣称证明所有会话无服务。
'''.replace('BACKUP_ROOT',state['backupRoot'])
(O/'README.md').write_text(readme,encoding='utf-8');print('Backed up and updated 3 existing docs; created archive/recovery/reference entries')
