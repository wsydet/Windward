"""Clean current navigation, preserve old index body, and label verified superseded entries."""
import pathlib,json,hashlib,os,csv,collections,re,urllib.parse
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/document-cleanup-20261111';state=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/state['backupRoot'];rows=json.loads((O/'document-inventory.json').read_text(encoding='utf-8'));edits=[]
def relative(target,source):return os.path.relpath(R/target,(R/source).parent).replace('\\','/')
def apply(name,text,reason):
 p=R/name;backup=B/name;assert backup.is_file();assert p.read_bytes()==backup.read_bytes(),'Concurrent document change: '+name
 data=text.encode('utf-8');p.write_bytes(data);edits.append({'path':name,'backup':backup.relative_to(R).as_posix(),'beforeSHA256':hashlib.sha256(backup.read_bytes()).hexdigest(),'afterSHA256':hashlib.sha256(data).hexdigest(),'reason':reason})
old=(B/'docs/implementation/README.md').read_bytes();history=R/'docs/implementation/historical-progress-index-20261111.md';assert not history.exists();banner=('> **历史进度索引（2026-11-11从旧实施首页保留）**：下面是旧首页完整内容，含各日期的“当前/最新/pending”，仅代表当时版本。现行入口见[实施索引](README.md)和[当前状态](current-state.md)。不得按本页恢复旧Play、候选、位移或删除白名单。\n\n').encode('utf-8');history.write_bytes(banner+old);(O/'historical-index-source.json').write_text(json.dumps({'source':'docs/implementation/README.md','history':history.relative_to(R).as_posix(),'originalBytes':len(old),'originalSHA256':hashlib.sha256(old).hexdigest(),'historyPrefixBytes':len(banner),'entireOriginalBodyPreserved':history.read_bytes()[len(banner):]==old},ensure_ascii=False,indent=2),encoding='utf-8')
main='''# Windward 实施与接续索引

更新：2026-11-11。本页只放当前阅读入口，旧首页逐次叠加的进度已完整保留在[历史进度索引](historical-progress-index-20261111.md)。旧S阶段/候选通过率、早期pending和旧路径不能覆盖最新采用、清理与用户决定。

## 当前先读

|需要回答的问题|当前入口|
|---|---|
|现在是什么版本，哪些事仍未完成|[当前状态与验收边界](current-state.md)|
|文件与资源在哪里|[当前文件夹地图](project-folder-map-20261111/README.md)|
|当前Room、Scene、Graph、Profile路径/GUID|[现行稳定身份清单](development-layout-execution-20261110/current-roots.json)|
|从哪里编辑、运行和查看关卡|[目录迁移执行及入口](development-layout-execution-20261110/README.md)|
|Flying/Travel及其他剩余验证|[两房不可通过且暂缓](evidence/passability-20261107/two-room-deferred-closeout-20261110.md)、[剩余盘点](evidence/passability-20261107/remaining-verification-20261110.md)|
|下一段对话怎么接续|[当前提示词](continuation-prompt-20261111.md)|

正式内容为32房（4＋18＋10），另保留Approach，后者不接活动图；森林18房20边。旧Legacy和中间候选已经按确认清单清理，不再作为可直接运行的另一套内容。目录迁移及资源验证不是整关/全流程通关验收。

## 已完成整理的事实来源

|事项|执行记录|早期材料的角色|
|---|---|---|
|美术迁移、32房正式采用|[正式采用记录](art-relocation-and-route-20261110/README.md)|A/B替换、旧图盘点保留各自范围，不重复套用旧剩余数|
|旧地图/资源清理、共享依赖与Approach修复|[地图清理执行](level-cleanup-execution-20261110/README.md)|旧删除提案与逐文件白名单是审计原件，不能再次照单执行|
|构建、网页依赖/dist/日志副本|[构建网页清理执行](build-web-cleanup-execution-20261110/README.md)|37份历史构建已保真归档并实际还原验证，复现先恢复原版本|
|Development与资源归类|[目录迁移执行](development-layout-execution-20261110/README.md)|以实际18目录/5,089资产迁移日志为准，旧目录表保留为前态|
|空目录|[28项删除、20项保留](empty-folder-cleanup-20261111/README.md)|Odin/EUI模板与创建器目录有用途，不把空目录总数当漏删数|
|文档整理|[本批回执与具体分类](document-cleanup-20261111/README.md)|历史原件保护，批量物理归档另列文件/引用/回退清单|

## 设计规则与专题记录

- [设计总入口](../design/README.md)：产品方向、决定、待定事项与来源快照。
- [设计侧实施规划](../design/implementation/README.md)：阶段依赖和I系列任务，不是最新工程进度。
- [拼图/小关规范](../design/editor/windward-room-puzzle-authoring-spec.md)、[整数网格v6](integer-grid-v6-20261102.md)：制作时结合现行Skill和实际源码读取；迁移目录不改变这些玩法/几何规则。
- [历史与专题导航](document-cleanup-20261111/history-catalog.md)：S阶段、早期候选、来源分析、旧接续与已执行提案。
- [完整555份原有Markdown分类表](document-cleanup-20261111/document-inventory.csv)：包含用途、入链、替代记录和待确认状态；不是555份都可删。

## 使用边界

根[AGENTS.md](../../AGENTS.md)仍是规则入口，旧S4/S3记录中的已确认保护规则保留；本页不改项目规则。需要Unity操作时，读取当前包内正式验证规范并先核对现场。历史“正在Play/等待重连/请手动编译”只表示原时点，不构成恢复旧会话的指令。

当前用户指令和后续追加记录优先。Flying/Travel继续暂缓，Jump留用户自测；未获得新的范围，不开始长测、玩法改造、升级/部署、构建、路线替换、旧档迁移或提交发布。
'''
apply('docs/implementation/README.md',main,'replace mixed historical status front page with current navigation; preserve full old body')
messages={
'docs/implementation/continuation-prompt-20261031.md':'历史接续提示词已退役。原森林迁移图、旧预设与旧恢复步骤不能继续复制执行，使用新版提示词；原文保留作阶段来源。',
'docs/implementation/graph-window-current-candidate-20261103.md':'历史误开图诊断。原RoomCoverage等旧候选已清理；这页保留识别错误Graph的教训，不再作为当前窗口选图指令。',
'docs/implementation/map-inventory-20261110/README.md':'清理前版本/引用盘点。旧Legacy、候选套系、Profile所在目录和采用状态已被后续执行改变；不得把旧表当当前保留清单。',
'docs/implementation/project-file-view-20261110/README.md':'清理前容量/目录快照。Builds、网页依赖和Development资产位置已变化，日常入口使用新文件夹地图。',
'docs/implementation/development-layout-proposal-20261110/README.md':'已执行的目录方案。实际18目录/5,089份资产已保GUID迁移，含补齐的2份长路径资产；不得再按旧路径迁移。',
'docs/implementation/build-web-cleanup-audit-20261110/README.md':'已执行提案与原始审计清单。184,329份展开副本已清理，37包保真档案可还原；不能再次把原路径清单当待删任务。',
'docs/implementation/level-cleanup-manifest-20261110/README.md':'已执行的旧地图清理提案。9,274份旧资产及对应meta已删，共享依赖和Approach入口已处理；旧路径和断配状态仅作前态。',
'docs/implementation/art-cleanup-20261110/README.md':'历史美术/中间版本盘点。后续正式采用、共享迁出和旧资产清理已执行；本页原Legacy保留、未删等表述不代表现在。',
'docs/implementation/art-replacement-plan-20261110/README.md':'保留A/B已完成的精确替换和碰撞证据；资源位置、旧图依赖与清理状态由后续记录更新。原C/D候选不因本页自动获准执行。',
'docs/implementation/S3-flying-mantis-route.md':'旧独立原房/旧版本路线证据。当前FlyingMantis仍标记不可通过、暂缓；旧局部成功不能覆盖当前状态，不恢复旧试玩。',
'docs/implementation/S3-travel-mantis-checkpoint-exit.md':'旧原房/旧版本路线证据。当前TravelWithMantis仍标记不可通过、暂缓；原局部通过和回程诊断不代表现版本完整挑战通过。'}
for x in rows:
 if x['category']!='superseded-entry-or-plan':continue
 name=x['path'];text=(B/name).read_bytes().decode('utf-8-sig');target=relative(x['replacement'],name);current=relative('docs/implementation/current-state.md',name)
 note='> **文档角色校正 · 2026-11-11**：'+messages[name]+' [对应后续记录]('+target+')；[当前状态]('+current+')。下方旧日期的“最新/未执行/通过”保留原发生时点。\n\n'
 if name.endswith('continuation-prompt-20261031.md'):text=text.replace('以下正文可直接复制到新对话：','以下为当时使用的退役提示词原文，仅供查证，不再直接复制执行：',1)
 apply(name,note+text,'add scoped superseded entry and authority; keep historical body')
for name in ['docs/design/README.md','docs/design/implementation/README.md']:
 text=(B/name).read_bytes().decode('utf-8-sig');link=relative('docs/implementation/current-state.md',name)
 note='> **目录用途与状态 · 2026-11-11**：本目录保存设计方向、未定规则和分阶段规划；当前32房正式采用、旧图清理和目录迁移等实际结果见[当前实施状态]('+link+')。下方旧E/W、版本和“下一步”按原时点保留，不能据此重复升级、恢复旧候选或自动启动新玩法。设计决定与任务约束本身不因状态索引整理而撤销。\n\n'
 if name=='docs/design/README.md':text=text.replace('当前下一步是框架更新。','这条“先框架更新”的推进位置属于2026-10-26规划时点，当前推进事项以上方实施状态为准。',1)
 apply(name,note+text,'separate product planning from actual execution status')
(O/'document-edits.json').write_text(json.dumps(edits,ensure_ascii=False,indent=2),encoding='utf-8')
archive=[]
for x in rows:
 if x['category']=='superseded-entry-or-plan':archive.append({'source':x['path'],'proposedArchivePath':'docs/archive/historical-entries/'+x['path'].removeprefix('docs/'),'currentReplacement':x['replacement'],'inboundDocuments':x['inboundDocuments'],'keepUniqueContent':'Historical diagnosis, pre-state, approvals, exact mappings or test scope must remain','prerequisite':'Inspect unique todos and update all document/tool references; preserve SHA and source-relative link base','rollback':'Restore byte backup and original path; revert only this batch links','status':'review-only; no physical archive or deletion approved/executed'})
with (O/'archive-candidates.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=list(archive[0]));w.writeheader();w.writerows(archive)
(O/'delete-candidates.json').write_text(json.dumps({'eligibleOrdinaryDocumentDeletes':[],'reason':'No exact duplicate group outside protected evidence; no proof that unique design/todos/lessons have all been migrated. Date, filename and inbound count are not deletion grounds.','protectedDuplicateGroups':'duplicate-groups.json'},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'existingDocsEdited':len(edits),'oldIndexBytes':len(old),'newIndexBytes':(R/'docs/implementation/README.md').stat().st_size,'historicalBodyPreserved':True,'archiveCandidates':len(archive),'physicalMoves':0,'deletes':0},ensure_ascii=False))
