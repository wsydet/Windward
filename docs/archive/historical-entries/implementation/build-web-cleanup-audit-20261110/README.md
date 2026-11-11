> **文档角色校正 · 2026-11-11**：已执行提案与原始审计清单。184,329份展开副本已清理，37包保真档案可还原；不能再次把原路径清单当待删任务。 [对应后续记录](../../../../implementation/build-web-cleanup-execution-20261110/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

# Builds与网页依赖/产物/日志清理提案 · 2026-11-10

> 2026-11-10 后续执行记录：用户已确认 D1—D4（含 Builds）；已完成保真备份、37包逐一实际还原及批准副本清理（184,329文件）。当前进度、档案和恢复入口以[清理执行接续](../../../../implementation/build-web-cleanup-execution-20261110/README.md)为准。下文统计及“待确认/尚未执行”保留为审计时点，不作为最新状态。


**本轮只读核查并保存具体清单，未删除、移动、归档原件或修改任何目标文件。全部等待用户确认。** 不改Unity资产/玩法/正式路线、其他资源、已有备份、网页源码/基准/环境/云草稿，不运行exe、Unity Play、npm install/build或发布。

范围仅Builds的37个Windows64包，以及RoomTerrainLab、RoomTerrainLabMiaoda的根node_modules/dist/logs。核查184,329文件、10.79 GiB，逐文件SHA、大小、时间均保存。无符号链接/目录联接跳转、读取错误0。此前批准的Miaoda dist已空，本轮不重复算入。

## 可确认的具体批次

|批次|文件数|体积|执行资格|
|---|---:|---:|---|
|D1-web-dependencies|166,933|1.44 GiB|确认、备份及占用检查后可执行|
|D2-old-site-dist|1,982|21.05 MiB|确认、备份及占用检查后可执行|
|D3-logs-after-evidence-archive|8|63.39 MiB|先归档并验证后才删|
|D4-builds-after-verified-archive|15,406|9.27 GiB|先归档并验证后才删|

**建议先确认D1/D2；D3/D4单独决定是否做保真归档。** D4并不是直接丢弃37份历史构建。37份整包和运行载荷均无完全相同组，含失败/准备/专项版本，当前源码已改变，不能许诺随时重建旧二进制。推荐将全部版本无损去重归档后，再清除散放的展开目录；原字节去重后约1.63 GiB，重复存储约7.63 GiB，但未含临时回退备份和索引，不承诺即时净释放。

|材料|内容|
|---|---|
|[逐文件删除CSV](../../../../implementation/build-web-cleanup-audit-20261110/delete-manifest.csv.gz)|184,329个确切路径、SHA/大小/批次、理由和门槛；不是目录通配删除命令|
|[完整删除数据](../../../../implementation/build-web-cleanup-audit-20261110/delete-manifest.json.gz)|同一集合，包含原包相对路径/引用编号/时间/执行状态|
|[逐包构建决定](../../../../implementation/build-web-cleanup-audit-20261110/builds.md)|37个包逐项大小、符号、指纹及引用用途；独有版本保留|
|[构建CSV](../../../../implementation/build-web-cleanup-audit-20261110/build-decisions.csv)|每包文件数、完整与运行载荷SHA、文档/工具调用及静态缺项|
|[去重档案与回退方案](../../../../implementation/build-web-cleanup-audit-20261110/archive-plan.md)|每个原目录到包manifest、1,311个共享SHA对象、实际还原前置条件|
|[网页核查](../../../../implementation/build-web-cleanup-audit-20261110/web.md)|两套锁文件检查、dist源副本、日志证据、保护源码/配置/草稿边界|
|[日志逐项表](../../../../implementation/build-web-cleanup-audit-20261110/log-decisions.csv)|8份原件的SHA、大小、事件统计及保留理由，不输出正文|
|[引用处理表](../../../../implementation/build-web-cleanup-audit-20261110/build-reference-actions.csv)|构建说明、代码/启动/复现及证据记录的文件/行号和下一步动作|
|[保留的网页根](../../../../implementation/build-web-cleanup-audit-20261110/protected-web-roots.csv)|源码、锁、环境、Git及草稿/部署来源，不在删除清单|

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

本轮不需要Unity编译；所有结论是只读文件/锁/来源核查，不声称运行包、重装或归档还原验证已经通过。其他资源保持原位。来源接续见[整体文件视图](../project-file-view-20261110/README.md)与[已完成地图清理](../../../../implementation/level-cleanup-execution-20261110/README.md)。

逐版本用途见[用途登记](../../../../implementation/build-web-cleanup-audit-20261110/build-purpose-register.md)；无具体引用的06-Scenes、压缩布局、恢复/服务等边界见[待确认项](../../../../implementation/build-web-cleanup-audit-20261110/uncertain-items.md)。扫描记录7,165条构建提及，涉及33个代码/工具文件；提及不是全部现行硬依赖。

逐文件CSV原始约104.76 MiB，已无损gzip压缩保存，解压即可用表格软件筛选；不保留重复展开文件。完整JSON与CSV集合相同。核查结束时184,329项的大小/修改时间均未变化，缺失/新增0；源码与锁文件保护集合没有进入删除清单。文档consumer审计前后2,445项既有问题，新增0，strict因历史问题非零，见verification.json与document-verification.json。
