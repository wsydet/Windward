> **文档角色校正 · 2026-11-11**：清理前版本/引用盘点。旧Legacy、候选套系、Profile所在目录和采用状态已被后续执行改变；不得把旧表当当前保留清单。 [对应后续记录](../../../../implementation/development-layout-execution-20261110/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

> **清理已执行（2026-11-10）：** [最终执行、验证与回退记录](../../../../implementation/level-cleanup-execution-20261110/README.md)。已按批准清单删除旧资产与缓存；当前32房及Approach保留，Approach独立查看入口已修复并实启验证。本文是清理前历史快照，不再重复执行旧清单。

> **最新清理提案（尚未执行）：** [32房＋FallingMantisApproach完整删除清单](../level-cleanup-manifest-20261110/README.md)。按当前GUID/实际引用重新列出旧地图、共享依赖及旧工具处理项，等待确认后统一执行。本页历史清单不能按旧路径叠加执行；Approach现有Review入口已查出Graph断配，修复方案已另列，尚未修复。

> **后续正式采用已实施：** [资源迁移与正式32房入口](../../../../implementation/art-relocation-and-route-20261110/README.md)。菜单现已接ConnectionClosure三章，起始F及森林真实解锁、山顶FW配置正式登记；不表示全关通关验收。Approach资产和查看入口保留。以下为迁移前盘点快照，旧目录/旧菜单状态须结合新记录读取。

> **本轮后续专项（2026-11-10）：** [美术资源引用与具体删除提案](../art-cleanup-20261110/README.md)已完成，按最新32房及正式Legacy/编辑器/测试依赖划分候选与保留项。下方为第一阶段盘点快照；其中1958张预览包含备份路径，本轮Unity导入范围实际323张。尚未删除或改绑定。

# 地图、关卡与相关文件权威索引

盘点日期：2026-11-10。用途是回答“工程里是什么、从哪里编辑/运行/测试、什么能清理”。本次未改玩法、JSON、Scene、资产绑定或GUID，未启动Play、恢复存档、提交或发布。以下“当前采用”指用户采用的内容源，不等于已接入主菜单或整体验收通过。

## 先看结论

工程存在三条必须分别保留的线：**主菜单仍运行原整章Legacy；当前逐房采用源是ConnectionClosure；Passability保存严格测试入口和山顶FW候选。** 另有大量渐进制作样板、来源材料、美术资源和测试证据。目录日期和同名房间不能决定权威性。

引用核对以 Unity AssetDatabase 导出的 [4516份业务资产](../../../../implementation/map-inventory-20261110/unity-assets.json)、[全部Graph/Room/Profile关系表](../../../../implementation/map-inventory-20261110/asset-catalog.md)、[全部Level/Trial绑定](../../../../implementation/map-inventory-20261110/trial-bindings.md)为基础，再与磁盘 `.meta` GUID、动态加载源码、章节路线、采用记录交叉核对。[共享内容Scene表](../../../../implementation/map-inventory-20261110/shared-scenes.json)明确列出12个被多份RoomDefinition共享的Scene；FW副本不是完全独立场景副本。

## 地图版本关系表

本表 `LA/` = `Assets/Game/Development/Windward/LevelAuthoring/`，`DEV/` = `Assets/Game/Development/Windward/`；完整路径、GUID和引用方见上方两张逐资产表。

| 套系/实际路径 | 用途与当前引用 | 权威程度/当前资格 | 保留及整理建议 |
|---|---|---|---|
| `Assets/Game/Levels/Windward/{prologue,forest,summit}.unity` 及同名Config/Level | `Resources/Config/WindwardFlow/MenuCatalog.asset._first` → prologueLevel → forestLevel → summitLevel；场景字符串动态加载，7个启用Build场景包含三整章 | **正式主菜单当前运行线/原Legacy**，保留其历史验收范围 | 必须保留；不是逐房候选的重复资产，不能因新图存在而替换 |
| `LA/ConnectionClosure20261031/Prologue` | 当前4房/3边；房间、内容、预览、原检查点、逐房预设 | 当前采用逐房序章源，Profile为空，相关Trial仍有Legacy诊断资格；正确F下C用户确认通过 | 保留，编辑时核对完整Graph路径，旧RoomCoverage不是本套 |
| `LA/ConnectionClosure20261031/Forest` | 当前18房/20边；FirstStep/BrokenRoad为F、Jump before F/after FW与真实解锁事件、其余FW；主图和隔离子图共享Room/Scene | **当前采用森林源**；尚未从主菜单切换采用 | 必须保留；改源场景会影响引用它的所有Graph/Trial |
| `LA/ConnectionClosure20261031/Summit` | 当前10房/9边，原Room Profile为空；VeryClose实际引用 `ReturnSeamR2/VeryClose_Content.unity` | 逐房Legacy山顶基线；不能混同FW候选 | 保留；旧 `VeryClose_Content.unity` 仍须按引用检查，不能只看同名判断 |
| `LA/ConnectionClosure20261031/Chapters` | ThreeThemeRoute → PrologueChapter → ForestChapter → SummitChapter；三组ExitLocal是显式localTestSources | 已接线的**逐房章节候选路线**，不是MenuCatalog当前路线 | 保留，不把“有ChapterRoute”当正式菜单采用或完整端到端验收 |
| `LA/Passability20261107/Forest/FirstStep` | Level → Trial → 当前18房主森林Graph；Profile、邻接true、Review=false | 森林严格起点测试入口；不是主菜单新游戏 | 保留，后续测试先核实状态，不能重复启动 |
| `LA/Passability20261107/Forest/FwBranchContinuation` | 当前14房/15边，引用当前森林Room；排除F/解锁前序和Mushroom依赖组，Approach已退出 | 严格FW隔离支线测试；历史15房/16边是旧图统计 | 保留，不把局部入口当完整能力获取流程 |
| `LA/Passability20261107/SpecialPair20261110`、`NeighborPreflight20261110` | 12组专用配对入口、11组邻房预检入口；均以Level/Trial绑定到共享图 | 最新局部接口和主路复测入口，详细资格逐文件列出 | 保留；Flying/Travel暂停，不因入口可用而主动重测 |
| `LA/Passability20261107/SummitFwCandidate` | 10份FW RoomDefinition → 原山顶内容Scene（VeryClose为ReturnSeamR2）；独立10房/9边Graph和反向预设 | **隔离FW候选，未正式路线采用**；已有主线/局部正反向证据 | 保留；不能用本候选通过给原Legacy/正式路线代签 |
| `LA/Passability20261107/ThreeRoomRetest20261109` | 三房人工/诊断入口；TravelLeftReturnDiagnostic独立Graph也共享现行Room | 隔离历史诊断，部分入口被预检拒绝 | 保留失败及拒绝记录，不能绕过后当作有效测试入口 |
| `LA/IntegerGridV6_20261102/ReviewTrials` | 33房效果查看预设，引用ConnectionClosure，authoringReview=true | 查看效果，不承担严格全图可达性验收 | 保留为查看入口；Approach查看预设仍在，但房间已退出主图 |
| `LA/ForestAbilityMigration20261031` | 旧迁移Graph目前18房/19边、共享现行Room，已记有基线错误；F/W/FW Profile被当前Room和FW候选依赖 | **图是历史，Profiles仍是活动依赖** | 不能整目录归档/删除；图与Profile用途分别标记 |
| `LA/AllThemes20261030` | 历史三主题独立内容与预设；森林18/18、序章4/3、山顶10/9 | 前一轮全主题制作/验收快照 | 逻辑归档，保留脚本/预设/来源依赖；不覆盖成当前Scene |
| `LA/RoomProduct20261028`、`RoomCoverage20261028` | 早期序章两房/四房样板；RoomCoverage图GUID `f300571edd69dc84f9157b86ff2de0c6` 曾误开 | 已被当前序章编辑入口取代，历史专项保留 | 标历史入口，拟归档但不搬动；旧builder和预设仍依赖 |
| `LA/ForestEntrance`、`Branch`、`Canopy`、`Ridge`、`Fork`、`Hub`、`Junction`、`West`、`WestPorts`、`TravelUpper`、`Crown`、`CrownOpenings`各日期目录 | 从2房到18房逐步扩展的样板、配置、入口矩阵；32份Graph表列出每份真实节点来源 | 历史阶段快照，不是现行全图 | 归档候选；存在跨目录共享Room，不能按整目录隔离理解 |
| `LA/Ability20261031`、`AbilityProgression20261031`、`AuthoringContract20261030`、`SkillProduction20261031`、`CoreModuleV4_20261101`、`OriginalPortPair20261101`、`ProtectedBorderSample20261101`、`Candidates`及通用`Assets/Game/Development/LevelAuthoring` | 能力、创建器、接口、复制与框架消费专项样本 | 诊断/工具契约验证；不是已采用正式地图 | 保留测试复现链；删除须同时处理调用脚本和证据引用 |
| `DEV/Carriers`、根目录Windward*场景、`S4`、SecretWalls/CollapseSources/Mushrooms等 | S2—S4机关与表现样板、方案/Prefab；部分Scheme被当前Profile引用 | 早期专项 + **部分当前共享依赖** | 不能将Development整体当临时文件清理 |
| `DEV/ArtMigrationPreview20261105`、`NewTileScenes20261105` | 新美术/新瓦片对照场景；与采用状态文件关联核对 | 候选/预览，不自动等于当前地图源 | 保留确认过程，未逐一证明废弃的项目单列待确认 |
| `DEV/OriginalRoomReferences20261109` | 97张图、33房索引：32原房三种静态复原图 + Approach上下文图，来源SHA可追溯 | Mountain来源参考，**不是运行截图/当前缩略图** | 永久保留来源；原Mountain工程不改 |
| `Migration/Mountain` | source-manifest、原scene/Prefab摘录、TilemapInstances、机关/检查点/拾取/恢复来源目录 | 迁移来源证据，不是当前Unity可玩资产 | 保留；与老项目像素图及来源文件建立对应 |

## 现在从哪里进入、修改和测试

### 编辑当前采用内容

Unity菜单工作台 `Windward > Level Authoring` 的小关编排窗口必须选完整路径：

- [序章Graph](../../../../../Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset)
- [森林Graph](../../../../../Assets/Game/Levels/Windward/Forest/Forest_Graph.asset)
- [山顶Legacy Graph](../../../../../Assets/Game/Levels/Windward/Summit/Summit_Graph.asset)

从Graph节点追RoomDefinition的 `_contentScenePath`/`_contentSceneGuid`，再编辑它所指向的Scene；不要按文件名搜同名房直接改。当前字段和GUID见 [asset-catalog](../../../../implementation/map-inventory-20261110/asset-catalog.md)。需规范化才调用windward-create-room并通过官方guard；本次没有业务写入或规范化。

网页当前维护源是 [RoomTerrainLabMiaoda](../../../../Tools/RoomTerrainLabMiaoda)，入口由旧目录的 [Start-Lab.cmd](../../../web-sources/RoomTerrainLab/Start-Lab.cmd) 指向妙搭。发布历史与源码责任见 [迁移记录](../../../../implementation/miaoda-migration-20261103.md)。本次只核对本地源码/发布记录，没有重新访问线上或改变服务状态。线上当前可用性不作本轮保证。

旧 [RoomTerrainLab](../../../web-sources/RoomTerrainLab) 是保留的Sites源码和冻结导出基线，旧8794启动建议已被迁移追加记录取代；[RoomOverlapLab](../../../web-sources/RoomOverlapLab)是几何讨论工具。网页草稿、冻结rooms.json、unity-baseline.json、已采用Unity Scene是不同层次。浏览器/云端未交付草稿未枚举，不清缓存，不以磁盘旧JSON覆盖草稿。33份采用/批准记录路径见 [adoption-record-paths.json](../../../../implementation/map-inventory-20261110/adoption-record-paths.json)，采用记录必须与后续Unity修复记录串联；旧批准SHA不能要求当前Scene退回旧版。

### 正式运行

启动 [FrameworkScene](../../../../../Assets/Game/Scenes/FrameworkScene.unity) → Main正式菜单 → 新游戏/继续，当前读取 [MenuCatalog](../../../../../Assets/GameResource/Resources/Config/WindwardFlow/MenuCatalog.asset)；GUID `c25e14132de3a9d45a734c8612271531`。它的 `_first` 仍是原 `prologueLevel.asset`（GUID `2399d6ddacc58e544b47d84b70b91522`），不是ConnectionClosure的PrologueChapter。

逐房 [ThreeThemeRoute](../../../../../Assets/Game/Levels/Windward/Chapters/ThreeThemeRoute.asset) GUID `eca82783caa647d4691e213a5ec10d1a`，其入口PrologueChapter GUID `0415f282685e7e0468cfe63aa6d9b92e`。此路线是独立候选；本轮不替换菜单、Next、LevelId或存档绑定。

### 隔离测试

- 森林起点：[Passability FirstStep Level](../../../../../Assets/Game/Development/Windward/Reviews/Passability/Forest/FirstStep/Level.asset)。严格Profile、非Review、带邻居，Graph仍为当前主森林图。
- 解锁后支线：[FwBranchContinuation](../../../../../Assets/Game/Development/Windward/Reviews/Passability/Forest/FwBranchContinuation)。真实FW资格与事件条件仍由正式流程处理，不能靠测试预设名称推断自动有事件。
- 最新接口入口：[SpecialPair](../../../../../Assets/Game/Development/Windward/Reviews/Passability/SpecialPair20261110) 与 [NeighborPreflight](../../../../../Assets/Game/Development/Windward/Reviews/Passability/NeighborPreflight20261110)。完整每份Level/Trial/Graph绑定见 [trial-bindings](../../../../implementation/map-inventory-20261110/trial-bindings.md)。
- 山顶FW：[SummitFwCandidate Level](../../../../../Assets/Game/Development/Windward/Reviews/Passability/SummitFwCandidate/Level.asset)，不冒充正式路线资格。

上述入口只说明资产身份，不表示本次已启动或重新预检。先查询Play/Trial/清理/编译状态，再由正式工作台试玩生命周期进入，不直接开内容Scene按Play。本轮观察为编辑态、FrameworkScene、Trial=false、cleaning=false、ready=false、非编译/更新；Trial状态栏还保留“编辑现场恢复失败；已保存内容保留：This cannot be used during play mode.”，后续启动前需复核/处理，不能当已经恢复成功。本轮未修改或清除此历史状态。

## 当前验收状态与禁止重放

以 [两房暂缓决定](../../../../implementation/evidence/passability-20261107/two-room-deferred-closeout-20261110.md)、[剩余验证](../../../../implementation/evidence/passability-20261107/remaining-verification-20261110.md) 和 [progress后续追加](../../../../implementation/evidence/passability-20261107/progress.md) 为准：

- 森林18房/20边；Approach退出图、保留资产。Falling/Between均1×1；Travel↓1、Falling→42、Between↑4已实施一次，不重复位移。
- Travel/Crossroad A/B为明确专用配对，B原位；Between/Crossroad E也是专用位置。最新实施见 [专用配对](../../../../implementation/evidence/passability-20261107/special-pair-implementation-20261110/implementation.md)。不要重放被否决的下移11、B下移4、2×3外扩、长阶梯或大范围联动方案。
- Rest/PlatformlessJump/WindAboveMantis配置预检、所列主路与六边十二方向已通过，见 [邻房收束](../../../../implementation/evidence/passability-20261107/neighbor-preflight-20261110/implementation.md)。不再把旧预检失败当未修。
- Flying/Travel当前“不可通过，暂缓处理”；保留布局和全部失败/成功证据，不继续试玩或修补。Travel未测回程仍写未覆盖，不伪记为实测失败。
- Jump删板后留用户自测。四张移位贴纸的当前版实收保存、BrokenRoad隐藏墙证据及最终正式起点到结局连续验收仍有独立待办；Travel两张贴纸随房暂缓。
- 历史33/33为输入覆盖，65/66为旧图局部方向统计；都不是当前全部地图通过结论。原Legacy、候选FW、正式菜单和章节候选各自保留资格边界。

## 文件类型与四类处理清单

| 类别 | 已发现内容/路径 | 本轮处理 |
|---|---|---|
| 保留 | 正式Legacy、当前采用Graph/Room/Scene、真实Profiles、现用缩略图、9套拾取目录、检查点来源、批准JSON、Mountain来源、失败与成功证据、原存档备份 | 建索引和引用关系，原处保留 |
| 归档候选 | 早期分批Graph/入口矩阵、RoomCoverage/RoomProduct、已被否决的接口方案、旧Sites与预览场景 | **仅逻辑标历史**；具体文件包及入链见 [整理方案](../../../../implementation/map-inventory-20261110/cleanup-plan.md)，本次未移动 |
| 候选删除 | 已有对应源码的Python字节码等可再生成缓存 | 逐文件列路径、哈希、源码、回退；等待确认，无Unity资产列入直接删除 |
| 待确认 | 未绑定旧缩略图、浏览器/云端未交付草稿、旧Build/Library内隔离存档、未获明确弃用的艺术候选、非活动预设是否需继续保留可执行性 | 不凭无引用或名字TEMP判废；疑点见 [整理方案](../../../../implementation/map-inventory-20261110/cleanup-plan.md) |

`Assets/GameResource` 是运行资源；`DEV/AdoptedArt20261105`、TerrainRules、各主题瓦片目录并非天然临时资源。Theme资源需追Scene→Tile/Prefab→Sprite/Texture、规则/素材目录与网页素材包引用；本轮提供静态依赖索引，但没有逐张判定美术废弃。旧图仍有用途不等于应继续当编辑默认入口。

`docs/design`保留设计决定/现行规范与历史讨论，`docs/implementation`保存每次实施与接续，`docs/implementation/evidence`保存成功、失败、截图、源JSON和采用回执；`docs/implementation/room-production`是制作阶段回执。`Tools`为可复现提取/审计/生成脚本，`.utmp`含源备份、冻结基线、失败草稿、历史快照，不是可整体删除的临时目录。`ProjectSettings/EmberTemplateBaseline~` 是模板部署基线，不能当重复业务地图；`LocalPackages`与`PackageCache`只读，不作清理目标。

## 证据、范围与接续

静态扫描覆盖301931个文件路径/大小（其中.utmp 218431，Assets 35656，docs 26180，Builds 15406；不等于业务地图数量），已压缩保存完整清单 [files.json](../../../../implementation/map-inventory-20261110/files.json)。排除Library、Temp、node_modules、.next、.git等重建/内部目录；排除表见 [scan-summary.json](../../../../implementation/map-inventory-20261110/scan-summary.json)。磁盘Asset GUID未发现重复；同roomId副本与同GUID是不同问题。

原始静态引用索引 [references.json](../../../../implementation/map-inventory-20261110/references.json)、资产哈希 [assets.json](../../../../implementation/map-inventory-20261110/assets.json)和Unity实时导出共同使用。静态GUID为零不能证明无动态/编辑器依赖；来源字符串中的Mountain旧路径也不能误判为当前丢失运行资产。文件清单是盘点快照，新增本报告不反向列入旧快照；大量备份/图像不重复复制为“新权威源”。

本轮实际整理：新增这套关系索引、全部预设绑定、分包清理方案与接续记录；在项目实现/设计索引及易误读旧入口添加本页链接和历史用途说明；修复明确过期的规范链接。纯文档无需Unity编译/Play，不声称本次编译通过或重测通过。最终验证结果见 [verification.md](../../../../implementation/map-inventory-20261110/verification.md)。下一对话先读本页和最新两房/剩余记录，再按具体清单申请所需动作；不要重新猜选图、重放采用或恢复历史档。

设计JSON与网页基准的实路径、批准文件SHA与采用层次见 [设计数据登记](../../../../implementation/map-inventory-20261110/design-data-register.md)。
