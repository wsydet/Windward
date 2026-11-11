> **2026-11-01 J08局部地形收口已制作并保存，统一实机验收后置**：先修用户指出四关，再扩全部32关，新增162处局部侧边/接地/接顶/边角短接，选择性收口4处旧侧通路；其余205段采样空气/坠落/危险区按原地形分类保留，没有整圈封墙。原对象/地形格/机关/恢复点不动，62声明接口槽宽保持；保存重开165项、新地形与原机关当前形状不重叠、162处图像/碰撞一致与32张最新预览指纹检查通过。见[完整制作、保留原因、前后对照与失败](terrain-mouths-20261101.md)。本批无Play/F02，不代表真实通行全通过；J已验收仍3/9，M/J与旧M3暂缓不变。下方“实体收口未完成”是本批之前的检查时点。

# 现有32关：拼图、实际开口与预览一致性检查（2026-11-01）

用户指出StandOnMantis、BounceOtherWay、StickerBehind和FlyingMantis的实景与拼图开口不一致，并要求检查全部现有关卡。本轮范围是当前序章/森林/山顶的32份独立源候选及其62个有效端点，不把历史草稿和重复档案算作新关卡。仅进行静态场景、实际碰撞和图像捕获检查；未启动Play或旧F02诊断。

## 结论与前批更正

确实存在需要修正的问题，不能仅凭前批165项通过就称实际地形已完成规范化。

1. 前批规范化更新了连接边界、触发器和局部支撑，但没有同步卡片截图。截图不具备捕获范围/内容指纹的新鲜度约束；用户指出的画面仍反映旧取景和旧地形。已通过现有WindwardRoomThumbnail.Capture按当前ConnectionBoundary和宿主背景重新捕获全部32关，保留旧图片，不覆盖历史文件。
2. 已声明62个接口的世界锚点与实际Portal坐标偏差全部为0，拼图归一位置与世界位置全部一致，所查开口预留区均无阻挡。这里没有发现62个接口的坐标算错，但坐标对齐不能证明画面上只有这些通路。
3. 补查整圈矩形边界后，32关全部检出未声明区段的实体缺口采样疑点，共209个连续采样区段。前批没有检查非接口边界是否封闭，所以“实际出入口规范化全部完成”的结论不充分，现予更正。J08应保留“声明接口已保存、实体收口未完成”的状态。

红线表示在所查边界带没有检出非Trigger实体碰撞；不表示真实玩家一定能够从这里通过。开放天空、原关外部地形、单向碰撞及危险物还需结合玩法判断，不能将209段自动全部封墙。本轮没有改场景地形或通行行为，也没有完成实体封边修复。

## 可复核结果

[全部32关交互检查图](evidence/interface-visual-20261101/all-room-review.html)：当前场景重新渲染图，绿线为已声明接口，红线为未声明边界采样疑点；可按主题/英文名筛选并展开具体世界区间。它是静态捕获与采样结果展示，非实机试玩截图、非修复完成图。

- 原始检查：all-room-boundary-audit.json。
- 拼图与世界的归一投影：puzzle-world-projection.json，62/62通过。
- 32份preview-*.json：新预览路径、取景边界、尺寸和内容依赖指纹。
- summary.json：范围和结果，明确runtimeTest=false、physicalBoundaryRepair=false。
- protection.json：32内容场景与全部WindwardFlow源码逐字节未变；32份定义只修改截图引用，原身份/连接/能力和出生字段不变。纯资产修改已通过MCP导入；本轮没有源代码改动，因此没有额外请求编译。Console无项目错误，保留前批2条WebSocket传输警告。

首批4张截图实际捕获成功后，诊断JSON导出因直接序列化Unity Rect产生循环引用错误；改为数值数组后只重新导出路径，没有重复捕获这4张图。失败发生在临时工具结果导出，未改场景。旧图片仍保留，32份描述的原字节在.utmp/interface-visual-20261101/before。

## 接续优先级

先处理用户指出的4关实体地形与接口的收口样板，再扩展其余28关。按真实通道位置同时核对边界、地形、实际触发范围和预览；不能只平移边界/触发器，也不能只更新截图冒充物理修复。保护核心玩法和原机关身份，必要的局部地形调整单列制作证据。该问题应在进入J09消费闭环前收束；后续仍然先完成功能与接口，再统一测试，不恢复F02定向诊断。M/J已验收数不增加，旧M3暂缓保持。

## 逐关覆盖

| 关卡 | 主题 | 声明接口数 | 边界采样疑点段数 | 疑点所在边 |
| --- | --- | --- | --- | --- |
| PrologueA | Prologue | 1 | 5 | 顶、底、左、右 |
| PrologueB | Prologue | 2 | 6 | 顶、底、左 |
| PrologueC | Prologue | 2 | 6 | 顶、底、左、右 |
| PrologueD | Prologue | 1 | 3 | 顶、左、右 |
| FirstStep | Forest | 1 | 6 | 顶、底、左、右 |
| BrokenRoad | Forest | 2 | 5 | 顶、底、左、右 |
| JumpMushroom | Forest | 2 | 7 | 顶、底、左、右 |
| MushroomForest | Forest | 2 | 8 | 顶、底、左、右 |
| StandOnMantis | Forest | 2 | 8 | 顶、底、左、右 |
| BounceOtherWay | Forest | 2 | 10 | 顶、底、左、右 |
| StickerBehind | Forest | 2 | 7 | 顶、底、左、右 |
| FlyingMantis | Forest | 3 | 11 | 顶、底、左、右 |
| LonelySticker | Forest | 1 | 8 | 顶、底、左、右 |
| DandelionBounce | Forest | 2 | 6 | 顶、底、左、右 |
| Rest | Forest | 2 | 5 | 顶、底、左、右 |
| Crossroad | Forest | 7 | 19 | 顶、底、左、右 |
| BetweenWallDandelion | Forest | 1 | 5 | 底、左、右 |
| PlatformlessJump | Forest | 2 | 7 | 顶、底、左、右 |
| TravelWithMantis | Forest | 2 | 6 | 顶、底、左、右 |
| FallingMantis | Forest | 1 | 6 | 顶、底、左、右 |
| WindAboveMantis | Forest | 3 | 5 | 顶、底、左、右 |
| EndOfForest | Forest | 1 | 4 | 顶、底、左、右 |
| MoveWithCloud | Summit | 1 | 3 | 顶、底、左 |
| WallAndJump | Summit | 2 | 8 | 顶、底、左、右 |
| FromWallToCloud | Summit | 2 | 4 | 顶、底、左、右 |
| TwoCloud | Summit | 2 | 6 | 顶、底、左、右 |
| FollowCloud | Summit | 2 | 5 | 顶、底、左 |
| JumpToOtherSide | Summit | 2 | 6 | 顶、底、左、右 |
| FollowCloudToOtherSide | Summit | 2 | 6 | 顶、底、左、右 |
| NearTop | Summit | 2 | 7 | 顶、底、左、右 |
| VeryClose | Summit | 2 | 6 | 顶、底、左、右 |
| Top | Summit | 1 | 5 | 顶、底、左、右 |
