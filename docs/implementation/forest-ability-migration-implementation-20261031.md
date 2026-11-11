# 旧森林18房间能力迁移：首批实现与待验（2026-10-31）

本批根据用户“按照这个继续”实施已选方案。资产与事件接线已保存，编译及编辑期增量检查完成；没有进入 Play，实际输入、接触、门禁通行和人工体验尚未验收。性能优化继续后置。原计划及失败证据保留，不将旧测试升级为本轮结果。

## 当前实现

新增目录 `Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031`，包含 F/W/FW 三份真实 Profile、新迁移图、训练牌材质和五组独立 Level/Config/Trial。新图复用原18个 RoomDefinition 与19条连接，不重建房间、地形或 GUID，不采用正式路线。

F 仅含 `windward/flag-wave`；W 含真实 Powers 的 `ability/wall-slide`、`ability/wall-jump`；FW 为并集，其他受管能力关闭，基础移动/地面跳跃保留。FirstStep、BrokenRoad 为 F；JumpMushroom before F（Bottom/0）、after FW（Right/2），事件 `forest.unlock.wall-tech.v1` 只授予差集 W；其余15房间为 FW。

18份共享房间声明原位更新。原 Forest_Graph 文件和108份旧 Level 及其配套预设文件保持原样，但共享 RoomDefinition/场景会被旧图读取，因此新图不代表资产完全隔离。旧 LegacyDiagnostic 不应用新路线；本轮只抽查三份旧预设的真实冻结入口，未运行108份旧试玩矩阵。

JumpMushroom 新对象 `WindwardRoomContent/Unlocks/ForestWallTrainingSign` 位于 (56.75,22.66)，独立 BoxCollider2D Trigger 为 0.75×1.5，绑定该场景 RoomContent 及上述事件。只在当前 Profile 房间且事件匹配时显示待完成/已完成提示；LegacyDiagnostic 隐藏并拒绝授予。没有挪动旧检查点、出生或机关，不补挥旗次数或改变 CD。中文 TextMesh 借用现有钉钉字体源文件，只新增本项目材质，不修改字体或包文件；运行中的字体表现、美术和实际接触尚待验。

## 新预设与入口

各预设位于新增目录 `Trials/<名称>/Level.asset`，Next/ChapterRoute 均为空。挥旗到达资格是明确的隔离初态，不能视为正式前序取旗事件。

| 名称 | 入口实际位置 | 含义 |
| --- | --- | --- |
| FirstStep_Default_Ready | 默认 (16.25,2.66) | F，挥旗 Ready |
| JumpMushroom_Bottom_Ready | Bottom/0 (25.5,23.66) | before F，挥旗 Ready |
| JumpMushroom_Bottom_Spent | Bottom/0 (25.5,23.66) | before F，挥旗 Spent |
| JumpMushroom_Right_AfterDiagnostic | Right/2 (58.25,22.66) | 显式诊断种入本关完成事件，不能替代接触验收 |
| MushroomForest_Left_Ready | Left/3 (64.5,19.66) | FW 单关，不伪造完成事件，不作为整段返程验收入口 |

FirstStep 低处原检查点复用同一 Level 与既有 `WindwardRoomGraphWindow.Start(level, checkpointId)`，ID 为 `forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759`，位置 (-16.5,-6.34)。没有另造 checkpoint Level 或替换原 ID。端口冻结基线新增声明 ID `<roomId>.arrival.<port>`，默认基线仍为 `<roomId>.default`，原内容检查点 ID 保留。

## 代码范围

本批仅修改 WindwardFlow 中七个既有文件：WindwardRoomUnlockZone、WindwardRoomDefinition、WindwardRoomChapterParticipant、WindwardRoomTrial，以及 Editor/LevelAuthoring 下 WindwardRoomCreator、WindwardRoomProduction、WindwardRoomGraphWindow。

增加训练牌状态呈现、端口入口声明及恢复归属识别，增加经过官方 Skill guard 的明确入口预设创建 API，并阻止界面覆写已冻结 Profile 的入口/阶段。创建器先 Capture 验证，再创建目录，拒绝覆盖旧预设、before 使用 after 端口及无事件的不可达相邻试玩。

修正 Single 对完整进度 Analyze 的误用：单关仍冻结并验证声明、连接及当前资格，但不承诺整图可达；相邻试玩及正式完整状态分析继续严格执行。没有删除运行时资格检查，也没有给普通 FW Ready 自动补完成事件。

## 本轮实际验证

MCP 主动编译 R1/R2/R3 均保留证据。最终 R3 完成事件 UTC `2026-10-31T07:46:32.9804247Z`；Runtime MVID `7657cdf9-185e-4023-865f-8dd7f64e2dec`，Editor MVID `b37ddbe5-cdfa-4b20-88ad-afdfbdb6464a`。重连一次后确认非编译、非更新、无编译失败，再读 Console 为0条日志，然后执行增量检查。

`evidence/forest-ability-migration-20261031/incremental-checks.json`：46项通过，使用临时未保存场景、真实冻结入口与资格谓词。包括五预设精确 Powers/挥旗次数/出生与基线归属；事件前后出口资格、幂等、返程当地屏蔽但 owned 保留；训练牌待完成/完成/Legacy 隐藏；三旧预设兼容；创建器拒绝无效/覆盖请求；冻结入口覆写拒绝；F种子完整21状态与空 owned 拒绝。纯状态 fixture 中的 Grant 不是实际接触或存档提交。

`preflight-final.json`：五个 Position 及一个真实 Checkpoint 请求共六项无诊断。`resource-final-checks.json`：五预设最终资源再次预检并实际 CreateEntry 成功。这些仍是编辑期检查。

保留 `frozen-entry-r1.json` 中 MushroomForest 单关失败，R2 修复后通过；保留 R2 的45项结果 `incremental-checks-r2.json`，R3 增加写入前拒绝无种子相邻预设用例。`scene-preservation.json` 与 `scene-final-colliders-labels.json` 核对原20个 Mono 组件与34个 Collider2D 保留，仅新增训练组件和一个触发器，原场景 GUID `6a7df1304b7f40c29dc2b1d955083d7f` 不变。

## 剩余工作与边界

下一批应从 JumpMushroom Bottom before 实际操控：确认墙滑/墙跳禁止、Ready/Spent 挥旗行为、高阶段出口拒绝；走到并主动接触独立训练牌，确认事件成功提交后墙技与 Right 出口开放；进入 MushroomForest 再返程到早期 F 房间，确认当地屏蔽墙技但保留 owned，死亡恢复不撤销成功解锁。并核验 FirstStep 默认/低检查点的真实输入、路线与训练牌提示。长试玩须先说明范围、耗时并取得授权；本批不启动。

实际 F 主路是否可达训练牌仍未知，不通过移动旧出生、重建场景或改玩家参数绕过。完成本批后再逐关扩展预设、回环/支路体验与美术；前序正式授旗事件和正式入口仍未接线，新图 abilityEntrances 保持空，不自动切换路线。正式旧档迁移、升级/部署、构建、提交发布均未执行。

## 保护与回退

本批前备份 `.utmp/forest-ability-migration-20261031/before/` 共1151文件，`before.json` 为5373份指纹，含4222份既有隔离库文件。最终对照见 `protection-final.json`；原108预设、原图文件、受保护 meta 与全部既有隔离库存档应保持不变。

需要回退时先停止试玩并保存当前新增草稿，按 `protection-final.json` 审阅本批差异，逐文件从本批 before 备份恢复18房间声明、JumpMushroom 场景及七个源码文件，再经 MCP 主动编译、核对 Console。新增目录可先移至工作区内归档并核对引用，保留本轮证据、回执与存档；不要 Git reset、整目录覆盖、删除隔离库或覆盖 Skill/安装记录。备份之后的后续修改须手工合并，不能盲目恢复。
