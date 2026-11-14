# 透明安全墙本地实施与交接

2026-11-11。已完成两房左侧设计数据→网页编辑→明确采用→Unity保存重开→已采用基准更新。未提交、推送或发布。用户后续纠正优先：**只在左右侧无规定出入口、又无有效实体阻挡的缺口补墙；本批实际只补两房左侧，不增加顶部、底部或右侧墙。**

## 位置与原状态

| 房间 | 网页局部格（左上原点） | Unity世界范围 | 本批有效碰撞 | 原内容关系 |
|---|---|---|---|---|
| PrologueA | x=0，y=0…17，共18格 | x=[-22,-21]，y=[-14,4] | 一个1×18 BoxCollider2D | y=[-20,-14]已有6格原生实体，未重复补；新墙与其上沿衔接 |
| MoveWithCloud | x=0，y=0…23，共24格 | x=[-22,-21]，y=[-14.25,9.75] | 一个1×24 BoxCollider2D | 左侧保护带无有效实体及有效出口，补完整24格 |

单位格仍为1×1；连续同列格合并碰撞条，避免内部接缝。上下端到当前房框边界；PrologueA下端接原地面，MoveWithCloud下端接房框坠落边界。本批没有增加横向墙段，也没有扩墙到房框外。旧 Left_0_Gap0 对象、组件、GUID与停用状态均保留；MoveWithCloud旧 __RoomProtection 根仍停用，PrologueA根原状态保持。右侧原出口、原地形、机关、出生、检查点、能力、事件门禁、连接和正式路线绑定不改。

静态读取见 [readonly-audit.json](readonly-audit.json)，正式采用预览和保存见 [adoption-preview.json](adoption-preview.json)、[adoption-saved.json](adoption-saved.json)，保存重开见 [saved-reopen.json](saved-reopen.json)。原字节/指纹在 backup；不是用旧停用墙直接开关代替设计采用。

## JSON与兼容方式

保留 `windward-terrain-source/v1`、`windward-terrain-draft/v1`。`rooms.json`是冻结来源，不重导、不改fingerprint，字节终检不变。当前设计由源 current.items 与 `unity-baseline.json.rooms[roomId].patch` 物化，新增类型保存在已采用patch.added中。这是现行采用链路的设计源组成部分，不是手工场景补丁。

新增格样例：

```json
{
  "id": "new:<stable-id>",
  "roomId": "wwr-prologue-e918f1e550fd598f",
  "terrainType": "transparent-safety-wall",
  "terrainTypeVersion": 1,
  "layer": "transparent-safety-wall",
  "role": "safety-wall",
  "x": 0, "y": 3, "w": 1, "h": 1,
  "tile": -1, "sprite": -1,
  "visible": true, "gameVisible": false,
  "collisionIntent": "solid", "wallActions": false,
  "order": 900000
}
```

x/y保存局部格位置；不复用原Unity Tilemap的cell坐标，避免两种格坐标混淆。`visible`是网页标记可见性；实体语义由显式类型决定。缺少terrainType的旧数据保留原解释，旧visible=false不被迁成安全墙。未知显式类型拒绝导入。新类型不属于terrainGroup，不参与主体美术邻接或主体碰撞自动重建。

网页导出每房新增 `unitySafetyWallPlan`：version、terrainType、roomId、frame、sourceSceneSha256、cells。Unity采用器还核对row.sourceFingerprint、当前唯一Room资产、真实ContentScenePath、当前Frame、场景SHA、整数格、合法口及原有效实体碰撞；不信任JSON中的任意场景路径。旧本轮导出没有plan.frame时回读row.frame并同样严格核对，不能用MoveWithCloud冻结来源的y=-16替代已采用的y=-14.25。

当前快照：`unity-safety-c5fe3c1fa6d963e69b2a`。只改变两房采用patch/图层映射/SceneSHA及新采用回执；其他31行（含独立Approach）语义逐项不变。mechanisms.json仅刷新两房5个原生机关记录的容器场景SHA，身份/位置/行为不变。来源rooms.json和历史JSON不覆写。最终保留原紧凑JSON文本，仅替换两房值和本次savedAt/snapshotId/publicationNote；其他31房及历史顶层值逐字保留（baseline-format-preservation.json）。见 [baseline-update.json](baseline-update.json)、[final-file-verification.json](final-file-verification.json)。

## 网页改动

维护工程仍为 `docs/Tools/RoomTerrainLabMiaoda`，legacy仍是现行编辑器。

- `client/src/pages/terrain-studio/legacy/safety-walls.mjs`：类型、格创建、保护带/出口/重复校验、浅蓝编辑标记、采用计划。
- `legacy/app.js`：瓦片栏按钮、专用编辑层、笔刷/擦除/吸管、沿用撤销重做、导入导出；无新增透明PNG。
- `legacy/core.mjs`：类型校验接入；`layers.mjs`：独立显隐/编辑组；`eyedropper.mjs`：无Sprite安全墙吸取。
- `data/unity-baseline.json`、`data/mechanisms.json`：当前采用数据及源场景映射更新。
- `tools/check-safety-walls.mjs`：定向可重复检查，默认只读；`--candidate`为本轮首次候选制作入口，不要在已采用后重放生成旧候选。
- `tools/safety-wall-preview.mjs`：临时本地QA壳，实际编辑器模块，内存草稿传输，无线上写入；本轮服务已停止。

网页会阻止在保护带外、合法出入口或已有已知实体格重复铺墙；Unity采用时再按真实有效碰撞进行精确核对。网页对部分未登记实体的了解有限，不能替代Unity采用预检。层隐藏不删除数据或关闭游戏碰撞；普通地形不改变连接外观。

## Unity改动与同步

- `Assets/Game/Module/Entity/EntityWallSurface2D.cs`：独立表面动作资格，默认允许，旧地形不配置即保持原行为。
- `EntitySensors2D.cs`：LeftWall/RightWall排除不允许墙技的表面；独立SolidLeftWall/SolidRightWall保留实体侧阻挡，地面检测不改。
- `Assets/Game/Module/Player/PlayerDashMotion.cs`、`PlayerCombatDashMotion.cs`：冲刺中断/惯性停止读取Solid侧阻挡，不误用墙技资格。
- `Assets/Game/Module/Player/Tests/PlayerSafetyWallTests.cs`：沿用现有隔离物理/输入fixture，以明确安装的dash验证真实FSM中断、安全墙无墙滑/墙跳。
- `EntityLedgeProbe2D.cs`：挂边候选/候选存活排除同一表面；空间净空、路径扫掠仍检测它。
- `Assets/Game/Module/WindwardFlow/WindwardTransparentSafetyWall.cs`：持久房间归属、来源、Frame、格清单、旧停用段引用；场景根 `__TransparentSafetyWall`。
- `Editor/LevelAuthoring/WindwardSafetyWallAuthoring.cs`：官方guard、素材登记、只读预览/明确采用、来源验证、真实重叠检查、连续格碰撞合并、设计归属同步验证。
- `WindwardRoomProtectionBuilder.cs`：已采用设计安全边界的房间走独立Synchronize分支，核对格子、尺寸、透明、零摩擦与开口冲突后保留现状；不重建整个旧白盒圈。未采用此类型的房间保留原流程。另按现有资源路径兼容入口读取旧Whitebox图片，避免误生成迁移前目录。
- `WindwardSafetyWallAcceptance.cs`：显式启动、现行review Profile、正式隔离存储的2.5秒输入检查；不在载入时自动试玩。
- 两房Content.unity：各新增一个独立根、类型归属组件、动作资格组件和一个BoxCollider2D。

专用物理层经过评估未采用：现有多个动作/扫掠使用独立LayerMask，添加新层会扩大漏挡检查范围。本实现保留原实体层Default（0），物理矩阵与位移mask不变，通过表面资格区分动作。没有关闭玩家全局能力，没有改Profile/Powers。墙碰撞材质摩擦/弹性均为0，无Renderer。

运行登记目录：`Assets/GameResource/Windward/Terrain/TransparentSafetyWall/`，包含 Terrain.asset、Size.asset、Material.asset、Frictionless.physicsMaterial2D及meta。通过EmberLevelAssetService公开服务创建，稳定ID分别为 `windward.transparent-safety-wall.v1`、`windward.transparent-safety-wall.1x1`、`windward.transparent-safety-wall`。地形服务要求fallback Sprite，因此复用原已有Whitebox Sprite且颜色alpha=0；没有生成图片。该登记标注“通过设计采用”，运行场景使用采用器配置的独立碰撞和动作资格，不能只用通用画笔裸铺素材便宣称完整安全墙语义。资产清单见 [new-runtime-assets.json](new-runtime-assets.json)。

后续采用示例（先读当前AGENTS及规范、guard、备份和来源对账）：

```csharp
WindwardSafetyWallAuthoring.Adopt(exportPath, roomId, false); // 独立预览，不保存
WindwardSafetyWallAuthoring.Adopt(exportPath, roomId, true);  // 明确采用后保存
```

采用后先保存重开/短验，再更新已采用基准与SceneSHA；草稿不会直接调用Unity。Frame/接口变化与安全格冲突时同步明确拒绝，须从设计源显式修改/采用；不自动移动墙、封合法通路或重新启用旧墙。

## 实际验证与限制

| 范围 | 结果与证据 |
|---|---|
| 官方guard/现场 | 正确Windward实例；两个guard均null；所需地形API已加载；起止均干净FrameworkScene，无活动Play/Trial |
| 主动编译 | 每批代码经MCP请求编译，新API/MVID加载及非编译非更新后读取Console；最终状态见 final-unity-state.json |
| 网页编辑 | 实际本地浏览器完成铺设、擦除、撤销/重做、吸管、显隐、隔离保存、刷新回读、JSON导出及两房副本导入；web-local.png为导入后画面 |
| 网页自动检查/构建 | 定向Node检查、客户端tsc、生产Vite构建通过；锁文件未改，npm ci仅还原锁定依赖，无升级 |
| 类型位置回读 | browser-export-check.json显示18/24格、全部x=0；browser-two-room-export.json是实际浏览器导出中两房的提取副本，未回写Unity |
| 两房输入 | input-PrologueA.json：55帧，最左-20.4850254；input-MoveWithCloud.json：26帧，最左-20.4850388；均error=null，真实移动/普通跳跃，无墙滑/墙跳/挂边 |
| 高速/摩擦/普通墙 | physics-check.json：所有18/24格扫掠阻挡；50单位/秒连续碰撞未穿透；顶墙1秒仍下落约5格、vy=-9.81；安全墙无墙面/挂边候选，普通墙对照可检测/挂边 |
| 冲刺/普通墙定向回归 | PlayMode新用例1/1通过（safety-wall-dash-test.json）；普通墙冲刺中断、墙滑后背向冲刺/墙跳保护2/2通过（normal-wall-dash-tests.json），未运行整个程序集 |
| 原出口 | PrologueA→PrologueB、MoveWithCloud→WallAndJump，从原出口接近位置以真实D键短行走跨房；input-*-exit.json均error=null，房间身份确实改变 |
| 保存重开 | 18/24格持久、每房1碰撞条、0 Renderer、friction=0、旧左墙停用；saved-reopen.json |
| 同步/重复 | protection-sync.json：每房Build重复两次，类型/碰撞与全部旧保护段内容/active状态不变；实际网页导出再次预览采用仍为18/24格、每房1碰撞，无叠加 |
| 原内容保护 | Room资产、相关meta/GUID、rooms.json字节不变；Scene无旧组件删除，原瓦片占格及非Sprite缓存索引相同。Unity保存时重排主体Tilemap的序列化Sprite缓存，未改源Tile、邻接占用或美术资产；scene-original-content-comparison.json |

未覆盖：人工手感签收、完整房内路线、全图连续通关、手柄/发行构建/全部异常时序。两房review输入记录中的dashAvailability误按ability/dash查询（实际dash为Skill），其NotInstalled不能证明冲刺技能可用性，不作为发动冲刺证据。补充PlayMode隔离测试明确安装dash技能，经真实虚拟键盘和玩家FSM发动冲刺，验证透明墙以Wall原因中断且正常消耗一次资源；两房位置逐格扫掠与50单位/秒物理测试另行覆盖实际几何。未把隔离用例写成两房完整冲刺手感验收。墙顶候选对照为独立物理查询验证；完整人工挂边/翻越体验仍非本轮签收。网页本地QA传输使用独立内存fixture，图片包验证未走妙搭线上；不将它写成线上匿名保存/素材验证通过。

FlyingMantis/TravelWithMantis保持暂缓，JumpMushroom留用户自测，Approach未接入正式图。没有恢复旧测试现场，也未读/清正式存档；四个短试玩均通过正式生命周期创建新隔离库，路径保留在input-*.json。

## 失败及修正记录

保留前置MCP断连历史；本轮恢复后重新核对guard，没有复用旧null/旧MVID。采用初轮对原地面接缝误报重叠，经实际Distance测得两形状contact skin合计0.02；仅扣除配置的接触皮肤/原edgeRadius后核对真实轮廓侵入，未移动原地形。独立物理测试最初在EditMode调用SceneManager.CreateScene失败，改用NewPreviewScene并确认独立PhysicsScene2D；失败预览已关闭。旧白盒直接Build因历史originalTerrain指向已停用原层而拒绝，未保存失败现场；最终以明确设计归属Synchronize分支替代对这些房间的旧整圈重建，重复同步已通过。局部动态检查遇到C#6枚举、缺命名空间及废弃GetInstanceID诊断，修正后重跑，未作为业务编译失败或通过证据混用。网页测试壳初版草稿GET响应缺payload封装，修正壳后实际保存/刷新回读/导入通过，生产传输未改。

正式试玩/重载自动写动了3份动态字体缓存和EditorBuildSettings；定向TestRunner还临时将EditorSettings的EnterPlayModeOptions从0设为1，结果记录后恢复原0；已先保留incidental-observed，再按本轮开始Git干净状态的原字节（incidental-original）恢复并SHA终检。不是回退其他任务修改。生成登记时临时目录经官方MoveAsset移入现有GameResource根，GUID保持；只删除本轮创建且确认仅剩meta的空目录，meta原件保存在temporary-folder-metas。未删除旧资产/旧墙/历史备份。最后发现新测试文件尚未导入：首轮EditMode为0测试，随后PlayMode仅运行原2项；均未冒充新用例通过。改为MCP scope=all显式刷新/编译，确认新测试方法与新测试程序集MVID已加载后，单独运行新用例1/1通过。最终新测试方法已加载，entity MVID=`03970fc0-6411-4338-9750-5016cf28c911`、test MVID=`103e3741-5610-4a13-9338-b5f887e8d702`，guard仍null、仅FrameworkScene且干净，Play/Trial/清理均已停止。final-incidental-verification.json确认5项自动写动均恢复原SHA。最终Console无编译错误；原有WindwardPassabilityProbe.cs:162的Debug.Log规范告警2条仍在，未扩大范围修改旧探针。

## 回退和发布接续

备份：`docs/implementation/transparent-safety-wall-20261111/backup/`，manifest.json记载原文件SHA，含待改代码、legacy源、原JSON、两房Scene/Room/meta；新增内容另见本次清单。当前源与回执必须一起保留。

回退时先停Play并确认清理，保护后续改动；对照manifest逐文件恢复本轮旧Scene/已采用JSON/5个机关容器SHA及代码，保留原GUID。先撤Scene对新组件/物理材质引用，再评估移除新增类型资源；不要整目录覆盖、Git reset或删除证据/隔离库。撤C#后同样经MCP主动编译。新增字体缓存观察副本仅作证据，不覆盖当前字体。纯网页回退按对应legacy文件与JSON备份处理。

公共网页当前仍是以前发布版本。本轮本地完成≠线上更新。后续发布须另获授权：审阅并仅提交本次妙搭源码/数据，推送sprint/default，官方release-create→release-get到finished且提交一致，再核对匿名首屏、素材包、草稿保存及刷新回读。不运行会自动升级脚手架的dev同步入口，不恢复旧Sites/8794，不自动扩大访问权限。本轮未执行任何提交、推送、发布或依赖升级。
