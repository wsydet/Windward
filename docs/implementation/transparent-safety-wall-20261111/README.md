# 透明安全墙闭环接续（2026-11-11）

> **后续已实施：** 最新状态、具体字段/路径、18格＋24格左侧位置、实际验证、限制和回退均见 [本地实施与交接](implementation.md)。下文完整保留断连前的只读计划，不再代表当前未实施状态。公共网页尚未发布。

> 用户后续补充（同日）：继续完成原闭环，但预计只有 PrologueA、MoveWithCloud 左侧需要保护墙，两房左侧无出入口。**执行范围收窄为只补两房左侧，右侧保持现状**；下文早期左右保护带的核查计划不再是右侧制作授权。左侧最终格子仍须扣除有效原碰撞并核对上下接边，不能因旧左墙停用就启用整套旧保护根。授权继续有效，不提交、不推送、不发布。

状态：**前置只读核查；业务实现尚未开始，不能视为已采用或修复。** 用户已授权本地完成 JSON、网页、Unity 及直接相关短验证，不授权提交、推送、发布、升级或修改框架包。当前阻断为 Unity MCP 传输不可用，未取得两个官方 guard 的返回值。恢复连接后继续原授权实施，不需要重新审批方案。

## 本轮规则与现场

已读取根 AGENTS.md、CLAUDE.md、当前状态/规范入口/阶段对账、windward-create-room、ember-level-add-terrain、lark-apps 及本地开发 reference、unity-mcp-orchestrator、实际包内 unity-validation.md、通用/平台术语、平台 LevelAuthoring 文档，并核对关卡产品规范及能力制作历史追加记录、妙搭迁移与维护边界。历史段落中的旧路线、版本、待采用和旧测试现场不能重放。

MCP 初次 instances 返回 Windward@14c64878d656e2e5 与 ember-unity-framework@b23e9b768e85ed30；set_active_instance 已成功选择 Windward。随后 editor/state 请求发生 HTTP 传输错误，目标为 http://127.0.0.1:8080/mcp。此前的 state 仅返回要求选择实例，未提供 Play/Trial/编译现场。因此当前 Play、Trial、dirty、编译状态均**未知**，不能写成 idle 或已恢复。

两个 guard 计划通过 execute_code 调用：

```csharp
Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("windward-create-room")
Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-terrain")
```

调用在传输层失败，未取得 null/拒绝理由；也未确认 EmberTerrainEditing / EmberLevelAssetService 已加载。windward-create-room 明确要求“非空、抛错或连接不可用时只读分析并保留计划”，因此本轮仅新增本目录文档/只读证据，未改业务源码、JSON、场景、资产、物理层或安装记录。

恢复结论：首次传输失败后，按每次至少间隔30秒进行了10次重连，全部在同一HTTP传输层失败；最后一次为2026-11-11 16:44:37（Asia/Shanghai），已停止依赖MCP的操作。没有重复启动、刷新或编译请求。当前无本轮待编译业务修改。请确认 Unity MCP 服务状态；本次未完成 Unity 编译验证。请在 Unity 中手动触发编译以协助恢复连接；如果仍有报错，请将首条编译错误及其完整堆栈发回当前对话。恢复后仍须通过MCP取得现场/guard并在实际改码后完成主动编译验证，手动编译不替代该证据。

## 已核实事实

原始指纹与保护对象序列化片段见 [readonly-audit.json](readonly-audit.json)。这是读取证据，**不是完整场景备份**，不能拿它覆盖 Unity YAML。

| 项目 | PrologueA | MoveWithCloud |
|---|---|---|
| roomId | wwr-prologue-e918f1e550fd598f | wwr-summit-395565921bbd0ba2 |
| 当前 Scene | Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity | Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity |
| 当前 Room 外框 | (-22,-20,42,24) | (-22,-14.25,42,24) |
| 左旧墙 GameObject fileID | 389055016 | 1144335216 |
| 左墙 activeSelf | false | false |
| 左墙 BoxCollider 尺寸 | 1×24，enabled=true | 1×24，enabled=true |
| __RoomProtection 根 activeSelf | true | false |

两份当前 Scene 的 SHA 均与 unity-baseline.json 对应 unitySceneSha256Current 一致，基准 snapshotId 为 unity-fbcc8fc1af7a91eedc8b。Room 资产因后续迁移/修改不能假定仍匹配旧基准 Room SHA；接续需重新比对并解释差异。

当前 JSON 采用 windward-terrain-source/v1 与 windward-terrain-draft/v1，坐标是房间左上原点、X右/Y下、1单位=1 Unity单位。rooms.json 属冻结来源；当前状态由 unity-baseline.json 的 patch、worldFrame、unityLayers 等叠加。MoveWithCloud 冻结 source frame 的 y=-16，已采用 frame 为 y=-14.25，不能直接按 source frame 铺墙。嵌套工程 app_id=app_17hb7jtcyk3；本轮嵌套 Git 只读 status 显示原有未跟踪 Start-Lab.cmd，不能顺手提交/删除。

PrologueA 当前 Room 使用专用 opening `web-prologue-a-right-0-2`，世界 y 范围 [-11,3]、双向、连续两槽；不是冻结网页 source 的单 Right/0 口。MoveWithCloud 当前 Right/0 启用且双向。两房左侧 Room 资产均未声明有效接口。**这仅是静态声明，不证明左右边没有原生合法通路或其他有效实体碰撞。**

旧保护边的右侧墙段也停用。不能整根启用 __RoomProtection，不能依据这些停用对象直接断言两侧整列都需要补墙。MoveWithCloud 旧保护根自身有 y=0.5 平移，旧墙子局部位置也不等于当前房框坐标。

## 待实施的最小兼容设计

以下为候选设计，尚未写入协议或代码。先在正确 Unity 实例取得 guard、实时现场与有效碰撞证据后定稿。

- 使用明确 `terrainType: "transparent-safety-wall"` 与固定类型版本表达语义；每格 w=h=1，稳定 itemId、roomId、房间局部格位置、专用层和实体意图。缺少 terrainType 时继续原解释，不能把旧 visible=false 的碰撞层迁成安全墙。sprite/tile 可为 -1；无需透明 PNG。
- 新类型独立于主体连接组、body collision 自动重建和旧白框开关。网页编辑标记使用浅蓝斜线/虚线，运行无 Renderer。图层显隐只控制编辑辅助，不能变更实体语义。
- 优先在当前采用 patch 中增加设计格与 unityLayers 映射，保留 rooms.json 原始/历史快照及 sourceFingerprint；采用成功前不先更新已采用基准。若实现选择新增 current 层/类型目录，必须保留旧 fingerprint 的来源解释与回读兼容，不能重导全库。
- Unity 端持久保存类型、版本、房间归属、格子及来源采用指纹，使用独立管理根/组件；同步只更新自己拥有的对象。实体无摩擦；专用物理层需要同时确认玩家碰撞矩阵、所有位移/扫掠和空间净空检查包含该层，墙技与挂边候选排除该层。不能直接从所有 ledge Layers 中剔除，否则可能使翻越路径扫掠也漏掉安全墙。
- 新安全墙不能放在会被旧 builder 清理的普通子段中；应明确将其有效占用纳入旧保护边去重/生成事务，保留旧对象停用状态及原片段。重复采用/接口同步须幂等；保存重开仍透明且只有一份碰撞。

已核对的修改入口：

| 范围 | 具体源码与要点 |
|---|---|
| 网页绘制/工具/导入导出 | client/src/pages/terrain-studio/legacy/app.js；drawItem 当前会跳过不可见对象，export/import 使用 patch；复用 checkpoint/undo/redo，需贯通新类型 |
| 草稿校验/物化 | legacy/core.mjs、cloud-drafts.mjs、unity-progress.mjs、saved-unity.mjs；校验语义和位置，显式解析新类型 |
| 吸管/显隐 | legacy/eyedropper.mjs、layers.mjs、protection-view.mjs；现吸管只取可见且有图的 terrain/decoration，新类型需独立分支 |
| 地形连接 | legacy/terrain-rules.mjs、terrain-placement.mjs、canonical-art.mjs；独立层/连接组，不能进入主体邻接或自动复制碰撞 |
| 当前采用数据 | client/src/pages/terrain-studio/data/unity-baseline.json；源 rooms.json 保留，采用事务完成后才更新两房的已采用基准 |
| 墙技 | Assets/Game/Module/Entity/EntitySensors2D.cs 的独立 _wallLayers/ConfigureWalls；PlayerContext.cs 使用 Sensors.LeftWall/RightWall |
| 挂边/翻越 | Assets/Game/Module/Entity/EntityLedgeProbe2D.cs、Assets/Game/Module/Player/PlayerLedgeMotion.cs；候选探测和阻挡扫掠不能混为同一排除规则 |
| 位移 | Assets/Game/Module/Entity/EntityMotor2D.cs；SetSweptDisplacement 使用传入 layers，TryCorrectPosition另查碰撞矩阵 |
| 后续保护边同步 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProtectionBuilder.cs 会重设 renderer.enabled/物理层并清理管理子段；WindwardRoomProtectionPiece.cs 共享覆盖刷新同时切换 shape/renderer，均需兼容新类型 |

网页路径均相对 docs/Tools/RoomTerrainLabMiaoda。legacy 为现行编辑器，保留。现有 tools 下写回样例主要处理原生机关位移，不能当作完整安全墙采用器直接执行。

## 精确位置与执行队列

本轮**选定格子为空、Unity新增安全墙数量为0**，不把候选保护带当已采用位置。恢复后先查询 Play/Trial/编译/dirty 和场景组合，保留现场；禁止恢复历史试玩或正式存档。

1. 重新读取现场与最新追加记录，取得两个 guard 和实际 API 加载证据。
2. 在两房当前房框内检查 x局部[0,1]与[41,42]的左右保护带，逐格核对真实有效 Collider、普通地形、合法口、危险区、上下有效边界与接缝。记录“已覆盖/真实出口/应补缺口”，只批准本次必要格。PrologueA 的连续宽口按实际 Opening 保留。
3. 业务写入前复制本次将改的全部源码、两房 Scene/Room/meta、网页采用JSON与映射，逐文件 SHA核对，保存清单与原对象状态；不得用本只读证据代替备份。当前没有业务改动，所以尚无业务回退备份。
4. 实现协议、网页、Unity采用器和独立持久对象；先预览核对再采用；完成后经 MCP 主动请求编译，确认本轮编译/域重载、新 API或MVID与非编译/非更新状态，再读 Console。
5. 用隔离存储做两房短验证：铺设/擦除/吸管/撤销重做/显隐/保存/导入导出回读；移动/跳跃/冲刺不能穿墙或从上下/接缝绕出；无滑墙/蹬墙/挂边/翻越或摩擦悬停；普通墙技不变；原出口及直接相邻连接可通行；透明且不影响主体邻接；保存重开/重复采用/接口同步不丢失、不重复、不显白墙。
6. 保存重开核对后更新两房已采用基准、SceneSHA和映射，记录已消费差异，保留旧稿来源。禁止批量覆写历史JSON，禁止自动铺其他房间。

上述验证均**未运行**，当前无根因实测、编译通过、人工体验或通行通过结论。没有创建隔离库，也未读/清正式存档。FlyingMantis/TravelWithMantis继续暂缓，JumpMushroom留用户自测，Approach不接活动图。

## 本地与公共网页

本轮只新增文档和只读证据，网页功能及两房修复尚未完成；线上未更新。完成本地闭环后，公共网页仍需另行授权将本次相关妙搭源码提交、推送 sprint/default，再用官方 release-create/release-get 取得同一提交的 finished，并核对匿名加载、素材与草稿回读。只看 is_published 不证明最新版本上线。不得自动发布，也不得恢复旧 Sites/8794 服务。

当前回退无需恢复业务文件；保留本目录记录即可。后续业务回退必须按新备份清单逐文件审阅，仅撤本次改动，保留其他任务修改、旧墙/历史证据/存档/GUID；撤 C# 后仍经 MCP 编译验证。
