# Builds 与网页产物清理执行接续 · 2026-11-10

用户已确认 D1—D4，含 Builds。已完成批准的四批清理，删除与保护核验均通过。原计划的早期“待确认/未归档”状态由本记录接续；不会将归档校验称为玩法验收。

## 实际完成结果

|批次|清理的工作目录副本|文件数|原逻辑体积|保留方式|
|---|---|---:|---:|---|
|D1|两套网页根 node_modules|166,933|1.44 GiB|完整 ZIP + 逐文件 SHA/时间清单；已全部读回|
|D2|RoomTerrainLab/dist|1,982|21.05 MiB|完整 ZIP + 原输出指纹；源码/冻结数据保留|
|D3|Miaoda/logs 的8个确切文件|8|63.39 MiB|8份原字节独立保全；不删除 .git/logs|
|D4|Builds/Windows64 下37个历史构建|15,406|9.27 GiB|1,311个 SHA 对象（1.63 GiB）+37份完整包清单；37包实际复制还原均通过|

合计删除 **184,329 个原位置文件，10.79 GiB**。40个批准目录根和8个日志文件逐项完成；空 Builds/Windows64 与 Builds 父目录已移除。Miaoda 空 dist、旧站不存在的 logs 未纳入重复清理。

本批保真备份在统计时约 **2.22 GiB**（含审核清单、压缩包、日志、构建对象及文档原件），因此按逻辑字节计算净缩减约 **8.57 GiB**。这不是测得的磁盘可用空间增量，不包含执行文档/系统分配开销和其他并行进程变化。

最终核对 7,448 个保护文件 SHA 未变化，覆盖网页源码/配置/锁/环境/嵌套 Git，以及当前33份 Room/Scene、三章 Level/Graph、正式路线/菜单与 .meta、Unity包锁和Build Settings。当前32房＋FallingMantisApproach、老项目参考和来源继续保留；未改玩法或正式路线。

证据入口：[删除逐项日志](deletion-journal.json)、[删除前最终门槛](final-delete-preflight.json)、[删除后文件/源保护验证](file-verification.json)、[37包实际还原](build-restore-results.json)、[汇总](summary.json)。本轮3份既有文档已备份原件并更新入口；历史文档指向原 exe 的链接改为原包档案清单及还原说明。

## 档案与恢复

独立回退根：`.utmp/build-web-cleanup-approved-20261110-223037`。保留整个根，尤其 build-cas/blobs 和 packages 必须一起保存；不要按缓存删除 .utmp。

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

## 文档最终核查

按 ember-doc-maintenance 的 consumer 流程完成前后本地链接核查：原有 2445 项，完成后 2445 项，新增0。strict 因既有问题返回非零，未扩大范围清理这些历史问题；见[文档验证](document-verification.json)。本轮只改3份既有文档，均保留原字节备份；新建本目录的索引、恢复脚本和执行证据。
