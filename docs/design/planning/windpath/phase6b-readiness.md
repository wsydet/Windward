# 风径 6B · 建房准备与 P1、P2 制作清单

6B 只维护工具并核对设计。以下勾选均留给 6C，未建房、接线或读写玩家存档。

## 工具维护

[项目技能登记](../../../../ProjectSettings/EmberProjectSkills/catalog.json)将 windward-create-room 0.1.1 的模板上限从 0.13.5 调到 0.14.10。Ember 0.35.2 和部署版未变。[扩展配置](../../../../ProjectSettings/EmberExtensions.json)原绑定 0.14.6，经项目中心同一事务按原四项选择重新绑定，七项契约生效。生成项目技能与八项缺失模板技能的发现副本，保留原有 15 项。归属 project/windward。组合复查无变更，GetTemplateSkillExecutionBlockReason 为空，RequireExecution 通过。主控启动时未列出该技能，安装后的独验会话已发现。见 [6B 验收记录](../../../tasks/20261221-windpath-6b/README.md)。未执行通用模板更新。

## 能力核对

|入口|实际行为|对样房的影响|
|---|---|---|
|旧 [ThreeThemeRoute](../../../../Assets/Game/Levels/Windward/Chapters/ThreeThemeRoute.asset)|三图 4＋18＋10 节点，另保留独立 FallingMantisApproach。路线起始和旧 PrologueA、B 均引用 F，只有挥旗，旧序章图 abilityEntrances 为空。|保持原图、配置和入口。|
|旧正式与单房试玩|[WindwardPlaytestAbilities](../../../../Assets/Game/Module/WindwardFlow/WindwardPlaytestAbilities.cs) 恒开。WindwardLevel.CreateEntry 和 WindwardRoomTrial.CaptureRoutes 优先开放所有已装配能力与技能，仅排除空中二跳。|单选 Profile 仍可能提前拿旗。两条入口都要按路线区分，旧试玩保持原样。|
|候选 [WindpathTrial](../../../../Assets/Game/State/Development/WindpathTrial.cs)|编辑器内按房开放墙技，F8、F9 和山顶开滑翔，山顶开冲刺，无二跳。旗未显式限制时默认可用。贴纸和结算留在会话内。|白盒未证明 P1 禁旗、P2 首授或跨进程恢复。|
|拟建样房|独立 Graph、Level、玩家配置与启动入口，关闭该路线的全开覆盖，初始拥有集合由路线给出，实际可用为已拥有与房间当前许可的交集。|F8 滑翔、S1 冲刺后续另设授予与运行组件核验。保留冲刺与挥旗先按优先的互斥规则。|

## 存档边界

[默认配置](../../../../Assets/GameResource/Resources/Config/PlayerData/PlayerDataConfig.asset) 只声明槽 0 和 windward.checkpoint.v1。[流程](../../../../Assets/Game/Module/WindwardFlow/WindwardFlowModule.cs) 的开局检查、继续、保存以及 WindwardEnding 都使用槽 0，开局只接受 NotFound。PlayerDataConfig.CreateOptions 默认落在 Application.persistentDataPath/EmberProgress/Windward，ProgressFileStore 在同一目录维护 index.json、备份和版本数据。**复用默认配置会撞档**。改图名、RoomId、runId 或签名无法分离索引。

- [ ] 先做样房独立启动。调用 [PlayerDataModule](../../../../Assets/Game/Module/PlayerData/PlayerDataModule.cs) 的 UseDefaultConfigurationForNextInit，在 OnInit 前传入独立绝对根，实际目录形如 独立沙箱/WindpathPilot/EmberProgress/Windward。规范化后与旧目录互不包含，沿用槽 0 和原编解码。根无效时拒绝启动，禁止回退旧档。
- [ ] 每次冷启动明确选择根，停机等待读写排空并恢复下次初始化配置，防止静态覆盖残留。正式发行另定持久目录，独立于旧路线和试点。记录路线版本、RoomId、存点 ID 和签名，不兼容时拒绝载入，禁止自动迁移。
- [ ] 仅用两个临时根模拟旧 A、新 B。各自空档开局，非空拒绝覆盖，分别做保存、退出重进、取消和异常签名检查。B 覆盖授旗前后及回走，A 覆盖结算写回。每次对比另一根索引、备份和数据文件哈希，双向无变化才通过。真实玩家目录不参与。

## 样房工单

- [ ] 复查建房门禁和菜单 Windward / Level Authoring / 二维小关编排。按 [工具根目录](../../../../Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAuthoringAssets.cs) 在 Assets/Game/Development/Windward/LevelAuthoring/Windpath/Prologue/ 下分别使用全新 P1、P2 目录。原方案的 Levels 路径不适用于直接创建。CreatePlan、GenerateContent、试跑预设逐步复核路径与冲突。
- [ ] 两房均为 1×1，外框 42×24，核心 40×21，左右上各留 1、底留 2。16∶9 顶对齐视野 42×23.625。两房都先参考旧 PrologueA 相机和 Adjacent_Ready_Level 的玩家参数，核对 Powers 和角色占地，不照搬旧 PrologueB 的双屏尺寸。只读参考，禁止把旧节点加入新图或对其 BindGraph。
- [ ] 逐房登记生成的 Room.asset、稳定 RoomId、Content.unity 与 GUID、入口键、试跑预设、相机和图引用。新图 abilityEntrances 显式填 P1 实际 ID 及空能力集。基础控制版本 1，允许移动、地面跳。两房无贴纸、无中途存点，检验出生与过门恢复位置。

[候选数据](../../../../Assets/Game/State/Development/WindpathTrial.json) 按脚底坐标加 (21,7) 转房内坐标，再叠加图原点。以下地形是原型基准，接缝过渡单独记录偏差。

|房间|地形与节奏|能力和失败检查|
|---|---|---|
|P1 溪阶，原点 (0,0)|出生 (7,7)，左端封闭。x1–13 高 7，13–21 高 8，21–27 溪底高 6，27–39 高 8。先走上阶，再跳过溪，落水后向左走回岸上重试。|普通房，许可为空，无事件。首进和授旗后回走均不能挥旗。|
|P2 旗坡，原点 (42,0)|出生 (9,7)，x1–39 高 7，x25–38 单向台面高 11.6、厚 0.18。建议 x12–14 平地可见授旗，先平地按 A＋J 观察向右反冲，靠岸长跳、向左挥旗，再按 D 落上高台。|左口 Before 为空。只授 windward/flag-wave，After 仅含此项。验站立、跳过触发区、落回低路再试和回访。低路不能绕过教学直接出房。|

- [ ] 按 [v7 几何](../../../../Assets/Game/Module/WindwardFlow/WindwardRoomPuzzleStandard.cs) 在全图 x42 对接双向步行口，左右均取从 0 起算的槽 1，y9–16。P1 末端从 8 接到 9，P2 入岸在出生点前从 9 回到 7。验证双向可走、无卡头、无回弹、相机平稳，保留起跳距离。
- [ ] 依 [能力路由](../../../../Assets/Game/Module/WindwardFlow/WindwardRoomAbilityRoute.cs) 配对口集合必须相等。P2 左口保留 Before，右口为有效的普通 After 端口并写入 afterAbilityPorts，未接 P3 时设安全止步区，检查图校验和实际边界，不伪造配对。以后 P3 左口承接挥旗。
- [ ] 根据 UnlockTriggerPlan 显式创建 WindwardRoomUnlockZone，内容归属、房间 ID 与唯一事件 windpath.p2.flag 一致，BoxCollider2D 触发器覆盖正常路径。通过 OnTriggerStay2D 请求，提交成功才授予并切换待领取和完成外观，出生和过门不自动发放。验证回 P1 保留拥有记录，再进 P2 恢复可用且不重发，不能靠往返补充资源。
- [ ] 用 CreateDefaultTrials 生成 Ready、Spent 预设，分别试跑空集和明确指定的授旗后诊断预设，再从真实入口验证 P1 → P2 → P1 → P2、复活和冷启动。检查逐帧输入、授权事件次数、相机、存档和旧路线回归。独立 Player 复核，禁用开发跳房。本轮死亡保留已解锁项，新轮重置，继续只恢复最后成功保存的进度。用 WriteReceipt 追加 plan、empty-content、trial-presets、whitebox、runtime、art、handoff 回执，后四项引用 docs 实证，未完成项不签收。
