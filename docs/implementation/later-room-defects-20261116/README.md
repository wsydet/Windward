# 后续关卡同类问题排查与修复 · 2026-11-16

用户授权：“看看除了我说的前面几个关卡，后面的关卡有没有类似的问题，一起修复了”。本轮覆盖当前32份正式房间以及额外保留的 FallingMantisApproach，共33份内容场景。已采用10关的局部碰撞／出生恢复修复，本地编辑器数据同步完成。

## 已修复

### 可见地形外的旧碰撞框

旧 `__BatchSolidGeometry_20261107` 合并碰撞未完全跟随现行美术边界，角色会被可见地形外的实体框挡住。按实际 Sprite 顶点变换后的矩形并集裁剪，关闭完全没有可见实体支撑的框；两处需要拆分的框新增组件。保留保护边、单向平台、机关与伤害区域。

|房间|修正的旧框数量|
|---|---:|
|BetweenWallDandelion|2|
|Crossroad|4|
|TravelWithMantis|3|
|WallAndJump|3|
|EndOfForest|1|
|合计|13|

保存并重新打开后，全33场景的480个启用旧合并框均处于可见实体范围内，未发现剩余超出面积：[全量精确覆盖检查](exact-final-coverage.json)。WallAndJump 代表路段使用真实 D 键输入，从 (34.5,18.64) 行走至 (38.58,18.64)，生命100、保持落地，原错误实体占据的空间已可正常通过：[前](wall-before.json)、[后](wall-after.json)。这是局部行走检查。

### 出生与恢复坐标

|房间|原默认位置|修正默认位置|同步同位置检查点|
|---|---|---|---|
|JumpMushroom|(21,16.66)|(21,16.40997)|无|
|MushroomForest|(90.5,43.66)，嵌入实体|(90.5,46.40999)|无|
|StandOnMantis|(63.96,71.91)，嵌入实体|(63.96,72.40999)|1处|
|FromWallToCloud|(62,5.65998)，缺少就近支撑|(62,2.66)|1处|
|TwoCloud|(106,17.66001)，缺少就近支撑|(106,16.66)|1处|

合计5处默认点、3处匹配恢复点。匹配的现行 Config 资源同步，检查点触发范围、稳定身份保持。所有修正默认点均通过实际玩家尺寸的编辑器支撑、阻挡、伤害区检查；运行证据包括 JumpMushroom、MushroomForest、StandOnMantis、FromWallToCloud 独立入口，以及 TwoCloud 在已加载相邻房中的真实恢复。TwoCloud 未单独追加冷启动。

另有6个原本悬空的恢复点（JumpMushroom 3个、MushroomForest 2个、StickerBehind 1个）经实际恢复均自然落到安全地面，原坐标保留。静态“缺少就近支撑”提示本身不能认定为空气墙或错误复活点。JumpMushroom 最高点恢复后落到下层，并正常激活下层检查点；没有据此更改原玩法。

9组恢复检查全部得到生命100、落地、非死亡／非复活中状态：[汇总](runtime-check-summary.json)。诊断明确调用现有公开的检查点激活和生命归零接口，随后让游戏正常执行恢复与物理落地；不将此记作自然触发检查点、自然受伤或整条路线通过。运行逐帧和输入原件位于 [本轮隔离证据](../evidence/passability-20261107/later-room-defects-20261116/)。

## 全量扫描与保护

- 33份实际场景审计含13,512个可见实体格、37段原生板／单向平台显示。未发现新增的低占比花草实体格、丢失源贴图、压缩板显示、孤立 RetainedPhysics 或“有物理格但无可见实体中心”的候选。
- 格心比较产生过分数网格误报；最终碰撞判断使用真实 Sprite 顶点和精确矩形并集。FlyingMantis 等无实际超出者保留。
- 背景黑条没有在本轮实际运行中重现为对应的旧共享遮罩实例；未依据旧 Host 数据批量删除遮罩，也不宣称所有镜头的背景覆盖已完成视觉验收。
- 保存引起的 MushroomForest Sprite 缓存重排／刷新未采用；MushroomForest、JumpMushroom 的场景整份恢复至本轮原字节，仅 Room 默认点保留修改。最终所有地形显示、平台、背景、机关及伤害行为均保持原内容；场景语义差异仅为计划内碰撞框和3处恢复坐标：[语义比较](serialized-integrity.json)、[稳定身份](stable-identity-check.json)。
- 本地 `unity-baseline.json`、mechanisms、hazards、pickups、death-zones 仅同步相关场景哈希、修复元数据与3处检查点恢复数据；视觉 patch、无关房间、历史 originalSource 均保留。[同步检查](local-data-sync-check.json)。未发布线上编辑器。

## 验证与交接

> 2026-11-23：本批 39 份修改前备份已纳入[历史快照归档](../history-backups-20261123/README.md)，逐项 SHA 与原 backup-manifest 一致。新检出可按归档说明隔离解压及定向恢复，本地展开原件保留。下文“本轮”仍指 2026-11-16 的历史执行。

本轮仅修改资源和文档，未新增 C# 修改。通过 Unity MCP 请求资源刷新并完成导入，继续使用前轮已主动编译确认的3个程序集 MVID；没有把资源刷新记作新一轮 C# 编译，也未重复前轮10项测试或启动全项目测试。

7份试玩 Trial 文件已与本轮原始备份逐字节一致。JumpMushroom 的 `allowIncompleteInterfaceReview` 原本为 true，保留；另外6份还原为 false。输入绑定、虚拟键盘、临时 SessionState 均释放。试玩退出时框架仍出现历史“Play 中提前恢复”的状态提示；在确认编辑模式后用现有恢复入口完成清理，保留提示原文于 [恢复历史](restore-history.json)，确认实际现场恢复后才清除过时状态提示，未修改框架或隐藏 Console 报错。

最终为 FrameworkScene 编辑模式、场景干净、试玩未激活、适配器不在清理、无编译／刷新进行中、Console 0错误／0警告：[最终状态](final-editor-state.json)。Git 文本检查在忽略 Unity 空字符串字段自动生成的行尾空格后通过；原始检查报告的空格未通过手改 YAML 清理。备份清单见 [backup-manifest.json](backup-manifest.json)。保留此前未提交工作，未提交、推送、构建或发布。

全量扫描加局部运行检查覆盖了本次同类缺陷，不构成全图逐镜头或起点到结局连续通关验收。FlyingMantis、TravelWithMantis 的历史整路暂缓状态继续保留；本轮对 Travel 的3处碰撞框修复不改签路线。前轮实测的切镜加载约71ms尖峰仍是已知性能限制，未在本轮宣布消除。
