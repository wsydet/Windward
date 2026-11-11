> **文档角色校正 · 2026-11-11**：历史接续提示词已退役。原森林迁移图、旧预设与旧恢复步骤不能继续复制执行，使用新版提示词；原文保留作阶段来源。 [对应后续记录](../../../implementation/continuation-prompt-20261111.md)；[当前状态](../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

# 新对话接续提示词

以下为当时使用的退役提示词原文，仅供查证，不再直接复制执行：

```text
工作目录：C:\Users\wuyu\My\Windward。

请先读AGENTS.md、CLAUDE.md、当前实际Ember包内适用规则，以及：
docs/implementation/progress-closeout-20261031.md
docs/implementation/level-ability-progression-handoff-20261030.md（最新第22节；其余为分阶段历史）
docs/implementation/forest-ability-migration-implementation-20261031.md
并按需读取其中真实证据，以当前源码/资产为准，不把历史方案或测试当作当前全量验收。

目前：P1/P2真实能力/门禁、P4隔离持久化限定闭环、P3项目Skill安装/guard/创建器闭环及模块关闭恢复专项均已有分范围实现/验证。新候选“森林·风旗折径”仍有低帧、自动重复稳定性和人工体验待办；性能已明确后置。

当前主线为旧森林18房能力迁移。首批已经实施，不要重建：新增ForestAbilityMigration20261031图、F/W/FW Profile和五组独立预设，复用原18房/19边。FirstStep、BrokenRoad为F（挥旗）；JumpMushroom before F/Bottom/0→主动接触独立ForestWallTrainingSign，事件forest.unlock.wall-tech.v1授予墙滑+墙跳→after FW/Right/2；余15房FW。其他受管能力禁用，基础移动/地面跳跃保留。不以进房或检查点自动解锁，不要求先蘑菇弹射，不补挥旗次数或改CD。

最新一批已主动MCP编译完成，46项编辑期检查通过，五Position+一个原Checkpoint预检无诊断、五冻结入口成功；没有进入Play。真实禁用/允许、F主路到训练牌、物理接触、出口通行、返程和死亡恢复仍未验。AfterUnlockDiagnostic有显式事件种子，普通FW Single没有完成事件；两者都不能冒充真实完整进度。相邻/正式分析及运行资格保持严格。

请先只读核对实际包/模板/部署与冲突状态、所有本地修改、Unity现场和证据，保护已跟踪/未跟踪代码、场景、资源、meta、Skill、存档及未保存草稿。最后记录现场为干净B02Candidate、无Play、Console0，恢复时需重新查询。旧108预设文件、原图文件、meta/GUID及既有隔离库保留；共享18房声明已变更，不能称新图完全隔离，旧Legacy只抽查三份冻结入口。不要重放.utmp中的build-assets.txt或覆盖已有身份。

下一阶段先准备旧森林定向真实输入/接触/门禁/返程/死亡验证，说明测试范围和预计耗时，取得本批长试玩授权后再启动；旧P4/新候选授权不自动覆盖。本次先核对与准备，不默认跑旧25项/108预设矩阵。使用新隔离库，保留全部失败帧、截图与结果，结束后恢复原场景。代码阶段经MCP主动编译，确认本轮完成/加载后读Console，再做相关增量验证；静态配置、纯状态Grant和资格谓词不能代替实际输入/通行或人工签收。

既定存档语义：事件成功提交才授予；本轮死亡不撤销；返程按当地白名单屏蔽但保留owned；新轮重置；继续恢复最后成功保存进度；旧档保留待迁移。正式前序授旗仍未接线，隔离F到达初态不能当正式已解锁。性能继续后置。

职责留在Windward，增强原RoomGraphWindow/Board、Definition/Graph/Trial和创建器，不接入ember.level.room-graph替换。保留槽网/连续宽口/出生/主题/截图/运行修复，图排版不改变世界坐标，不重建旧房间或换GUID。

实际包此前为com.ember0.25.1；业务platformer-2d仍部署0.13.0，包内0.13.1及Skill同步不代表业务Apply完成。原五项GUID冲突已有KeepChild审阅，但业务Apply未执行。不要重复部署、改PackageCache/旧基线或推进部署版本；包升级只能经Ember/UPM Manager另行授权。

不自动采用正式路线、正式旧档迁移、升级/全量部署、长测、构建、提交或发布。关键产品选择集中提出，不重复询问已定方案。完成本阶段后更新接续文档，分清实现/编辑期/实际输入/通行/人工体验证据，列未完项及逐文件回退步骤，保留全部原修改与证据。
```
