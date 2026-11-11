> **清理已执行（2026-11-10）：** [最终执行、验证与回退记录](../level-cleanup-execution-20261110/README.md)。已按批准清单删除旧资产与缓存；当前32房及Approach保留，Approach独立查看入口已修复并实启验证。本文是清理前历史快照，不再重复执行旧清单。

> **最新清理提案（尚未执行）：** [32房＋FallingMantisApproach完整删除清单](../../archive/historical-entries/implementation/level-cleanup-manifest-20261110/README.md)。按当前GUID/实际引用重新列出旧地图、共享依赖及旧工具处理项，等待确认后统一执行。本页历史清单不能按旧路径叠加执行；Approach现有Review入口已查出Graph断配，修复方案已另列，尚未修复。

# 当前资源入口与32房正式采用 · 2026-11-10

**本轮已完成资源迁移及正式流程接入；未删除旧关卡或历史证据。** 用户在澄清33/32后确认按现行32房接入，同时保留FallingMantisApproach。活动序章4＋森林18＋山顶10，Approach资产/场景/查看入口继续保留，不补回活动图，也不为凑33房新增连接。

本页和后续证据优先于早期“菜单仍Legacy”“正式路线不动”“山顶FW仅候选”的状态。此前验收记录保持原范围，正式采用不等于32房已端到端验收。

## 现在从哪里进入

正式运行：[FrameworkScene](../../../Assets/Game/Scenes/FrameworkScene.unity) → 主菜单“重新开始”→ 确认 → 当前序章A。主菜单 [MenuCatalog](../../../Assets/GameResource/Resources/Config/WindwardFlow/MenuCatalog.asset) 的first现为 [PrologueChapter](../../../Assets/Game/Levels/Windward/Chapters/PrologueChapter.asset)，按 [ThreeThemeRoute](../../../Assets/Game/Levels/Windward/Chapters/ThreeThemeRoute.asset) 进入森林、山顶及结局。

|章节|正式Graph及编辑入口|活动房数|正式资格|
|---|---|---:|---|
|序章|[Prologue_Graph](../../../Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset)|4|已确认F；正式Profile模式|
|森林|[Forest_Graph](../../../Assets/Game/Levels/Windward/Forest/Forest_Graph.asset)|18|FirstStep/BrokenRoad为F，JumpMushroom真实事件授予W，后续FW；正式Profile模式|
|山顶|[Summit_Graph](../../../Assets/Game/Levels/Windward/Summit/Summit_Graph.asset)|10|既有FW配置现明确采用到当前RoomDefinition；正式Profile模式|

编辑仍从这些Graph节点打开其真实ContentScene；VeryClose继续指向ReturnSeamR2。没有复制另一套地图、没有改变RoomId、Scene GUID、端口、房间位置、碰撞或机关。14个原Profile空白的序章/山顶Room仅补明确F/FW引用，森林原能力、解锁事件和连接声明保持。三个ChapterTrial只增加abilityMode=Profile；没有启用authoringReview或after-unlock诊断捷径。

Build Settings现为39个启用场景：4个基础流程场景＋3个章节Host＋32个真实ContentScene。原3个整章Legacy Scene退出运行场景列表，但资产还在。Build登记不等于已完成发布构建，本轮未构建。

[保留Approach房间](../../../Assets/Game/Levels/Windward/Forest/FallingMantisApproach/Room.asset)、[保留Approach场景](../../../Assets/Game/Levels/Windward/Forest/FallingMantisApproach/Content.unity)、[独立效果查看入口](../../../Assets/Game/Development/Windward/Reviews/Visual/ReviewTrials/Forest/FallingMantisApproach/Level.asset)；该房相关18个文件/元文件已核对保持，见 [保护清单](approach-protection.json)。33房来源对比索引和97张图/来源记录保持，Mountain原工程与Migration来源未改。

## 显式初始F及正式存档边界

真实菜单新游戏不会自动获得隔离试玩准备的能力。此次在ChapterRoute明确登记 `startingProfile=F`，仅路线first的Level.CreateEntry将它捕获为不可变RoomPlan.InitialAbilities。正式新轮没有已保存能力进度时，PrepareRoomAbilities从这一明确初始装配创建拥有集合；不从当前房间白名单推导永久解锁。中途章节没有InitialAbilities，继续游戏优先恢复已保存能力进度；JumpMushroom的W仍由既有真实事件提交，未添加或伪造事件。

该实现覆盖主菜单确认重开和StartNew两条产品事务，未把StartAuthoringAsync或IsolatedAuthoring资格带入正式菜单。正式测试实际初始owned只有windward/flag-wave、events为空；保存继续保持相同结果，未提前授予W。

旧Legacy真实存档原文件未读写/清空/自动迁移。旧LevelId或旧能力记录不被默认为当前路线；旧档若需迁移仍须单独方案，当前新路线从主菜单确认新一轮进入。用户主动确认重开会按既有产品语义替换所选真实槽位，本轮测试全部在独立Library/PlayerFormalAcceptance库，不代表已替用户确认真实槽位重开。

## 美术与共享资源的新位置

|迁移前根|迁移后根|资源文件数|
|---|---|---:|
|Assets/GameResource/Levels/Mountain|Assets/GameResource/Windward/Art/SourcePreserved/Mountain|36|
|Assets/GameResource/Mechanisms/Windward|Assets/GameResource/Windward/Art/Mechanisms|53|
|Assets/Game/Levels/Windward/Tiles|Assets/GameResource/Windward/Tiles/SharedSource|1,229|

总计1,318个资源，均通过Unity AssetDatabase.MoveAsset迁移，文件与原meta字节保持、GUID保持。包括图片、音频、动画、控制器，以及仍被隐藏墙/新地图使用的共享瓦片；它们是活跃共享依赖，不是可以随旧地图删除的垃圾。图片内容未重画、动画/碰撞/机关参数未变。新版规范图集继续位于Assets/GameResource/Windward/ArtAtlases，MushroomForest A/B完成状态保持。

[89份美术逐项迁移表](move-manifest.json)、[1,229份共享瓦片逐项迁移表](shared-tile-move-manifest.json)、[迁移文件检查](move-file-verification.json)、[共享瓦片检查](shared-tile-file-verification.json)。1,652个美术主资产/子资源的GUID、FileID、名称及类型逐项相同，89份和1,229份文件/meta逐项SHA相同。新增的是3个父目录meta，迁移的文件/目录沿用原meta，不重新生成切片身份。

5处C#和7处Python旧美术直接路径已修正。历史设计JSON、采用回执及来源说明不改内容；WindwardAuthoringAssets.ResolveResourcePath为三个旧资源前缀提供编辑器路径转译，修复读取冻结历史目录的原背景/BGM/Sprite及两套碰撞画笔入口。1,229个历史Tile路径均实际解析到相同GUID的迁移资源。旧路径只在历史资料/转译表中出现不表示旧目录还在被运行时读取。

## 实际验证及边界

- 每批C#经Unity MCP主动请求编译，确认域重载时间更新及新程序集MVID/新方法加载后读Console；最终无编译错误。中间编译触发了未修改的WindwardPassabilityProbe.cs既有Debug.LogException规范警告，没有扩展修改。最后Play及清理后Console Error为0。
- 32个Level内容引用、三章CreateEntry、三章连接/Next/结局声明、Profile资格及39个运行Scene登记通过。[最终正式路线与现场](final-formal-route-and-state.json)。当前三章资源闭包不再含上述三个旧目录；[依赖与路径验证](final-unity-verification.json)。
- MushroomForest固定视角1600×960，迁移前后0像素差异：[显示验证](display-verification.json)、[前图](display-before.png)、[后图](display-after.png)。
- 初次短测通过正式关卡事务的隔离试玩验证唯一玩家/邻房/F，但不用于代替菜单测试；见 [该次记录](prologue-runtime-smoke.json)。
- 后续从实际主菜单“重新开始→确认”进入，Trial=false，使用独立测试库，唯一运行玩家、序章A及B邻居加载、F匹配且events为空：[实际菜单新游戏](formal-menu-newgame-smoke.json)、[截图](formal-prologue.png)。
- 实际保存返回成功，再点击实际菜单继续：同RunId、同正式Level、唯一玩家、F与空events保持：[保存返回](formal-save-return.json)、[菜单继续](formal-menu-continue-smoke.json)、[截图](formal-continue.png)。这些检查未使用真实存档。
- 正常ShutdownFramework后退出Play，无活动Trial/清理/编译，恢复干净FrameworkScene：[正式测试清理](formal-smoke-cleanup.json)。后续仅文档/审计，无代码或资源继续修改。

没有做32房从起点到结局的全量连续通关；FlyingMantis/TravelWithMantis仍不可通过并暂缓，JumpMushroom仍留用户自测；没有重放整房位移或修改任何接口。隔离FW候选的历史通过仍只覆盖其原测试范围，不代签正式全路线。没有提交、推送、发布、依赖升级或框架修改。

## 旧关卡删除条件与尚未执行项

旧美术根和旧共享Tile根已经迁出；正式菜单和运行Build场景已不再使用原3张整章Legacy场景。旧Assets/Game/Levels/Windward目前剩9个资产（3 Scene、3 Config、3 Level），详细路径、GUID和SHA见 [9项候选清单](legacy-delete-candidates.json)。**本轮未删除它们，也不能将整个Development或所有历史地图一并删除。**

运行依赖已经解除，但29个工具/生成/验收调用文件仍会读取这些原图；通用复制入口的Legacy隐式默认源已移除（无明确来源时提示使用WindwardRoomProduction），发现入口只搜索现存目录，删除旧根后不会向AssetDatabase提交不存在的搜索目录；这两个当前入口已解除硬依赖。其余旧原图生成/验收复现调用保留记录，重放必须先恢复其历史输入。具体源码和旧路径见 [剩余历史工具调用方](remaining-legacy-tool-callers.json)，初盘入链见 [原始阻塞表](legacy-deletion-blockers.json)；后者为正式切换前快照，菜单入链和共享Tiles已由本轮解除。若要保留旧工具可直接重放，就必须保留或按原GUID回档其输入；若决定删除，按清单明确这些历史入口不再保证无备份重放，再确认删除9项；本轮已完成当前默认工具依赖修复。不能一面承诺旧工具原样可执行，一面承诺其输入已经全部可删。

本轮不扩大删除到Approach、来源图片、历史JSON、成功/失败证据、隔离测试记录、原Mountain工程或存档。其他中间地图/预览/缓存继续沿用前轮逐文件清单，但须先按本轮迁移定位GUID并重新审计，旧删除清单不可按旧路径直接运行。

## 备份和回退

备份根 `.utmp/art-relocation-and-route-20261110/before/`，全部取自当前未提交工作区。89份资源及目录meta原件192文件；共享Tile及目录meta2,459文件；正式配置/Build Settings37文件；显式初始能力4个源码及ThreeThemeRoute含meta另10文件；相关工具和文档原件另保留。

[美术备份](backup-manifest.json)、[正式绑定备份](route-backup-manifest.json)、[初始能力源码/配置备份](initial-ability-backup-manifest.json)、[正式字段变化检查](route-fields-preservation.json)。共享Tile原件按迁移表的old路径存于备份根。回退时先比对执行后SHA/MVID与后续编辑，不覆盖用户后来修改；停止本轮会话后通过AssetDatabase按迁移表逆向MoveAsset，保持原GUID和meta，再恢复本批明确源码/正式配置/Build Settings，并按包规范主动编译、读Console、复核引用。不要恢复整个仓库、旧存档或无关Scene；不能删除新父目录中后来新增的内容。

早期设计/采用JSON继续保留原来源路径语义；定位当前资源使用GUID和本页两张迁移表，不将旧JSON覆盖回当前地图。

最后的编辑器默认源修复已再次主动编译并确认新代码加载；无来源复制调用被明确拒绝且未生成任何测试资产，正式入口仍能被工作台发现，见 [最终工具核对](final-editor-tool-verification.json)。运行时程序集与实际菜单测试一致，编辑器程序集另记录最新MVID。

最终文档consumer审计：前后均2,445项既有问题，新增0项；strict因保留历史问题返回非零。旧共享Tile的7条Markdown目标已更新，其他历史来源文字与JSON保留原义，见document-link-fixes.json。
