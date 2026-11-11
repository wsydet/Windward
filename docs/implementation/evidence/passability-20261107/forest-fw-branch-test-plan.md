# 森林 FW 支线增量测试计划（2026-11-08）

原全图从中段启动的 Analyze 拒绝前序三间 F 房不可达；不改变原门禁或判定。为完成剩余 FW 支线，建立隔离测试专用图，节点仅引用原图内真实 FW 普通房，保留原 RoomDefinition、场景、端口、世界位置和这些节点之间的全部原连接。排除 FirstStep、BrokenRoad、JumpMushroom 三个前序 F/解锁房及其跨边。原完整森林图及采用资产均不写入。

测试资产放在 Assets/Game/Development/Windward/LevelAuthoring/Passability20261107/Forest/FwBranchContinuation。非 authoringReview，Profile，includeNeighbors=true，初始生命100，沿用既有实际 PlayerConfig。正式 Capture/Analyze 必须通过才能保存/进入；不关闭资格判定。进入前先正式返回菜单，EnterAsync 沿用原 RunId 已实获 FW/forest.unlock.wall-tech.v1，不设置能力或事件。

计划从 Crossroad 默认安全点续测，通过真实按键走向 Left/2 连接房/Falling、Travel 物理返程、Flying/Lonely 支线，再补 Mushroom Top/0。进入测试入口仅是独立测试准备，不冒充自然跨房；房内和连接仍以真实按键/事件记录为证。测试限定森林 FW 子图，不代表从起点的整图连续通关、前序 F 房或章节转场通过。

首次图/入口构造失败保留完整原因，不放宽 Analyze；成功后经 MCP 保存/刷新/重载检查。所有新测试只使用隔离进度存储，保留原完整进度归档作为回退。山顶 LegacyDiagnostic 采用不在此计划范围。

实际构造补充：MushroomForest显式依赖JumpMushroom，首次子图Validate拒绝依赖缺失，未保存资产；故增量图同时排除MushroomForest及其跨边，保留依赖规则。Top/0仍须回原完整路线补验，不能在本子图报告通过。
