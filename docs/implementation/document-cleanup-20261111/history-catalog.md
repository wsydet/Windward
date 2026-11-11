> **后续文档整理 · 2026-11-11**：当前操作及几何/接口版本区分见[规范入口](../current-workflows.md)；S阶段与stage2的历史结论、仍需保留事项见[阶段对账](../stage-history-and-open-items.md)；[第二批回执](../document-stage-cleanup-20261111/README.md)。

# 历史、专题与设计文档导航

本页用于找来源和旧版本，不作为当前执行队列。当前地图/资源/资格从[当前状态](../current-state.md)进入；后续用户决定和追加记录优先。完整原有555份Markdown路径、分类理由、替代入口和整理前入链数见[文档清单](document-inventory.csv)。日期、文件名、无入链均不是删除依据。

## S阶段历史

|范围|历史入口|阅读限制|
|---|---|---|
|初始化、基础手感/输入与风|[S1](../S1-validation.md)、[S2运行记录](../S2-flag-runtime.md)|原白盒/旧方案版本，不代表当前32房全部通过|
|机关与原房间路线|[S3证据矩阵](../S3-final-evidence-matrix-20261022.md)、[S3/S4交接](../S3-manual-and-S4-handoff-20261022.md)|保持原局部/人工边界；当前Flying/Travel暂缓由后续用户记录决定|
|死亡/保存/Loading|[S4实施](../S4-implementation-20261022.md)、[S4收束](../../archive/stages/S4-final-and-S5-handoff-20261023.md)|保护规则和历史业务证据保留；不按旧“等待编译/尚未实现”恢复任务|
|旗面/贴纸表现|[S5签收及剩余门槛](../../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)|按本页明确的键盘/表现范围，未自动扩展到当前地图回归|
|退出、历史与完成事务|[S6收束](../../archive/stages/S6-closeout-and-S7-handoff-20261024.md)|失败、重试、人工签收各保留，不重复执行旧会话|
|旧路线与构建|[S7收束](../../archive/stages/S7-closeout-and-S8-handoff-20261026.md)、[S8有限收束](../../archive/stages/S8-delta-closeout-20261026.md)|旧路线适用版本；历史构建先按档案说明还原，不能当最新游戏|

## 制作/能力/美术过程

|主题|记录入口|当前对应|
|---|---|---|
|框架编辑器消费与独立小关|[阶段2验收](../stage2-0243-acceptance-20261028.md)、[连接候选收束](../../archive/stages/stage2-connection-closure-20261031.md)|后续正式采用与目录迁移已经实施；旧候选不恢复|
|能力/门禁与创建器|[能力交接](../level-ability-progression-handoff-20261030.md)、[森林迁移记录](../forest-ability-migration-implementation-20261031.md)|区分既有F/W能力闭环与规划中的新玩法任务|
|几何/接口演变|[旧接缝方案](../room-layout-seam-standard-20261101.md)、[整数网格v6](../integer-grid-v6-20261102.md)|旧v4/v5只作历史；当前制作结合现行Skill与实际已保存版本，不重放整关位移|
|网页定稿写回|[网页写回长记录](../room-web-writeback-handoff-20261102.md)|包含逐房采用来源和失败，不从早期输入覆盖后续Unity修复|
|美术制作|[地形美术长记录](../terrain-art-progress-20261104.md)、[A/B替换证据](../../archive/historical-entries/implementation/art-replacement-plan-20261110/README.md)|新目录见当前状态；冻结catalog与原始逐Sprite证据保留|
|网页迁移|[妙搭迁移](../miaoda-migration-20261103.md)|当前本地维护源为Miaoda；旧Sites/冻结来源保留，不重新发布|
|最早源码/空间来源|implementation根的各source-resolution文档与[Migration/Mountain](../../../Migration/Mountain)|来源数据与当前可玩资产不同，不能按失效路径直接判废|

## 已执行提案与旧入口

以下已经在本轮加上角色说明，按链接进入后继续读其指定的执行记录：

- [旧地图盘点](../../archive/historical-entries/implementation/map-inventory-20261110/README.md)、[旧地图删除提案](../../archive/historical-entries/implementation/level-cleanup-manifest-20261110/README.md)。
- [美术清理提案](../../archive/historical-entries/implementation/art-cleanup-20261110/README.md)、[资源替换方案](../../archive/historical-entries/implementation/art-replacement-plan-20261110/README.md)。
- [构建/网页审计提案](../../archive/historical-entries/implementation/build-web-cleanup-audit-20261110/README.md)、[Development迁移提案](../../archive/historical-entries/implementation/development-layout-proposal-20261110/README.md)。
- [旧文件视图](../../archive/historical-entries/implementation/project-file-view-20261110/README.md)、[误开Graph诊断](../../archive/historical-entries/implementation/graph-window-current-candidate-20261103.md)、[退役提示词](../../archive/historical-entries/implementation/continuation-prompt-20261031.md)。
- [旧实施首页完整原文](../historical-progress-index-20261111.md)：从当前首页移出的所有阶段摘要和独有来源链接都在，保持相同相对目录基址。

[11份物理归档候选表](archive-candidates.csv)列出具体源/目标路径、替代文档、整理前引用数、执行条件和回退方式。它们有历史独有内容，只是候选；本轮没有移动这些原文件，也没有删除证据或关联JSON/数据表。

## 证据快照与重复

207份证据Markdown原件保护。4组完全相同内容均来自不同阶段的before/current快照或独立主题报告；保留各自时间、目录和入链语义，[重复组说明](duplicate-groups.json)不构成删除授权。

很多进度快照复制了原文，原有相对链接仍以原文目录为基址。本轮没有重写这些原件；[快照阅读地址对照](snapshot-reference-map.csv)给出基于原标题或明确链接模式找到的候选实际地址，并区分确认程度。候选路径存在只说明材料可定位，不改变旧测试范围或把旧版本资产当当前内容。[统计与限制](snapshot-reference-summary.json)
