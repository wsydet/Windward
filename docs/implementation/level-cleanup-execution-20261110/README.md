# 32房＋保留Approach：清理执行与接续 · 2026-11-10

> 2026-11-11 最新目录接续：已按确认方案完成18个目录迁移，正式内容位于 `Assets/Game/Levels/Windward`；美术、Review、参考与制作来源已按用途归类。原记录的布局/身份/资格不变，历史路径及早期待执行状态以[目录整理执行记录](../development-layout-execution-20261110/README.md)和逐项迁移日志接续。


**已完成用户确认清单中的9,274个Unity资产及配对.meta、299个缓存/构建文件的删除。** 当前正式32房、额外保留的FallingMantisApproach、Mountain参考图与来源记录保留。没有修改玩法、房间布局/碰撞/机关/能力/事件/稳定身份/连接，没有修改正式菜单、路线或Build Settings绑定。没有提交、推送、发布、升级、修改框架包或外部Mountain工程。

本页优先于[清理前提案](../../archive/historical-entries/implementation/level-cleanup-manifest-20261110/README.md)及早期pending/失败状态。旧提案保留审计语义，**不得再次按旧路径执行**。

## 实际处理

|内容|结果|逐项证据|
|---|---|---|
|旧Scene|263项已删，含Legacy三章及历代样板/预览|asset-deletion-journal.jsonl|
|旧RoomDefinition / Graph|158 / 27项已删；山顶先解除10个Trial.graph入链|actual-reference-actions.json|
|旧Level / Trial / PlayerConfig|2,015 / 1,997 / 2,064项已删|asset-deletion-journal.jsonl|
|旧专属美术、瓦片、预览等|2,748项已删，当前登记画笔库及共享依赖保留|final-reference-verification.json|
|历史观察器源码|B02/B03两项已删，编译后类型退出程序集|final-compilation-state.json|
|缓存/构建输出|299个具体文件已删，约1,351.35 MiB；未递归删除源码目录|actual-cache-deletions.json|
|清单内空目录|210项确认真正为空后经AssetDatabase移除；2项保留|actual-empty-folder-deletions.json|
|共享资源迁出|222项迁至GameResource/Windward/Shared，GUID及文件/meta字节保持|actual-shared-moves.json、shared-move-file-verification.json|
|旧工具与路径|119份编辑器C#仅作读取转译/历史入口防护；新增1份共用辅助类；35份历史Python直接执行入口退役|tool-code-edit-plan.json|
|旧菜单|12项历史菜单通过验证器禁用，新版图集和现行编排API保留|disabled-historical-menus.json|

Unity资产及meta约188.18 MiB，与缓存合计约1.50 GiB原工作目录文件。备份在同盘保留，**不声称磁盘净释放同量空间**。

导入资产从17,472变为8,200：删除9,274，新增独立ReviewGraph和编辑器辅助类2项。RoomDefinition恰为33份，没有另一套可玩旧地图。Scene总数83＝33内容Scene＋3章节Host＋47基础流程/通用验收/第三方等范围外Scene，不能理解成83个Windward关卡。

## 当前权威入口与版本关系

|内容|身份与入口|保留理由|
|---|---|---|
|序章4房|[Prologue_Graph](../../../Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset)|当前正式源，4房/3边|
|森林18房|[Forest_Graph](../../../Assets/Game/Levels/Windward/Forest/Forest_Graph.asset)|当前正式源，18房/20边，专用配对和已实施位移不变|
|山顶10房|[Summit_Graph](../../../Assets/Game/Levels/Windward/Summit/Summit_Graph.asset)|当前正式源，10房/9边；VeryClose仍指ReturnSeamR2|
|Approach|[Room](../../../Assets/Game/Levels/Windward/Forest/FallingMantisApproach/Room.asset)、[Content](../../../Assets/Game/Levels/Windward/Forest/FallingMantisApproach/Content.unity)|第33份单独保留内容，不进正式活动图，原白盒不扩建|
|Approach独立查看|[Level](../../../Assets/Game/Development/Windward/Reviews/Visual/ReviewTrials/Forest/FallingMantisApproach/Level.asset)、[ReviewGraph](../../../Assets/Game/Development/Windward/Reviews/Visual/ReviewTrials/Forest/FallingMantisApproach/ReviewGraph.asset)|已经修复并实际启动/停止成功|
|当前严格/效果配置|保留130份可发现Level及必要Trial/Config，使用相同33份内容Scene|配置入口不是额外旧地图；资格仍按原记录|
|FW隔离Graph、Approach保护Graph|前者引用当前Room供检查，后者随共享迁出保留原GUID|不是另一条正式路线，不清空保护组件引用|
|Mountain参考及来源|OriginalRoomReferences20261109的33房索引/97图、Migration/Mountain及来源证据|原图和来源不替换、不删除；外部Mountain未改|

正式运行仍从[FrameworkScene](../../../Assets/Game/Scenes/FrameworkScene.unity)→主菜单→当前三章。MenuCatalog、ThreeThemeRoute、三个Chapter Level/Graph和39个Build场景与执行前一致。编辑从上述Graph节点打开实际Scene。唯一33房路径/GUID/身份见[白名单](../level-cleanup-manifest-20261110/retained-33-rooms.csv)，其原Approach待修说明由本页覆盖。

## 共享依赖与旧工具

222项source→target见[批准迁移表](approved-shared-moves.json)及[实际迁移](actual-shared-moves.json)。包含F/W/FW Profile、当前角色Scheme及必要子资源、Approach保护组件所用旧Graph、59份NewTileScenes原生Tile、仍使用的机关Prefab和地形素材。此前已经迁移的1,318份资源未重复搬动。

冻结设计/采用JSON保持原内容，旧路径由编辑器读取层解析到相同GUID的新位置。转译包括本次222项、11个已证明业务字段等价的山顶别名，以及此前三个资源根前缀。`WindwardAuthoringAssets.ResolveResourcePath`继续保留，实施辅助位于[项目编辑器类](../../../Assets/Game/Module/WindwardPlayer/Editor/WindwardArchivedMapInputs.cs)，由现有Game.WindwardPlayer.Editor和预定义编辑器程序集共用，未新增程序集依赖。

122个历史制作/生成/恢复/验收入口在操作前拒绝，35份旧Python保留代码供考证、直接运行时说明归档原因。12个旧菜单禁用，避免旧Register Formal Scenes等重新绑定Legacy或重建样板。当前图集图库、Graph/Room编排、制作API保留；旧输入不再承诺无备份可重放。没有把静态扫描的109个文件整体删除。

首次编译发现跨程序集引用错误，当时未继续删除；辅助类改至现有Game.WindwardPlayer.Editor并修正调用后，主动编译通过。未改asmdef/框架/包。失败状态见tool-compilation-state.json，修正后证据见tool-compilation-r2-state.json，最终状态见下。

## Approach入口修复

原Review Trial指向不含Approach的Forest主图，CreateEntry失败。本轮新增单节点ReviewGraph，仅引用原Room、无连接；排版(60,60)、authoredWorldOrigin取`room.ConnectionBoundary.min`，沿用RoomGraphWindow.AddExisting规则。只改Trial.graph，原Profile、authoringReview、生命、起点/端口等字段保留，原Room/Scene及保护组件sharedGraph保持。

10份山顶Trial.graph改指业务字段等价的正式Summit_Graph，之后删除重复Graph及10份重复RoomDefinition。[引用动作](actual-reference-actions.json)列旧/新路径和GUID。正式路线没有接入Approach或新增边。

Approach通过当前工作台Start启动隔离效果查看：试玩就绪、唯一玩家1、仅加载本房内容、LastError为空；没有自动输入或通关。截图落盘后正式Stop，恢复FrameworkScene干净编辑态，Trial/清理/编译/更新均false、LastError为空。[运行核对](approach-runtime-check.json)、[画面](approach-runtime.png)、[清理](approach-runtime-cleanup.json)。未操作真实存档槽位、未恢复旧会话。

## 验证及限制

- 待删文件/meta逐项核对原SHA和GUID，经AssetDatabase删除，没有手工拆meta、凭名字判废或递归清空Assets父目录。9,274项日志与批准集合一致，资产/meta残留0，299项缓存残留0。
- 原17,472资产执行前指纹一致。保留的原8,198资产无缺失、meta变化0、非预期变化0，仅119份编辑器C#及11份Trial发生批准内变化。33 Room＋33内容Scene文件/meta逐字节保持，Mountain参考、正式路线/Build/包清单变化0。[文件检查](final-file-verification.json)。
- MCP重导8,200资产依赖，保留引用指向已删路径0；另查6,869份YAML，实际对象GUID指向已删资产0，重复GUID0。[引用检查](final-reference-verification.json)。来源字符串的旧Scene GUID仍保留来历含义，不改稳定身份。
- MCP前后加载全部33房，采集结果一致：1,566 Collider、47,265瓦片格、缺失脚本0。MushroomForest和Approach固定1280×720画面各0像素差异。[碰撞/显示比较](scene-display-collision-comparison.json)。
- 三章Graph.Validate/CreateEntry、Approach.CreateEntry通过，4/18/10房、3/20/9边、正式非Review的Profile资格、39 Build场景保持；工作台可发现130入口。[正式与查看入口](final-formal-and-review-check.json)。不是全路线实操验收。
- 各源码批次均经MCP主动编译，确认新MVID/辅助类/菜单验证器加载、非编译/更新、scriptCompilationFailed=false后读Console。最终编译错误0；2条Console警告来自既有WindwardPassabilityProbe.cs:162的Debug.LogException规范提示，未扩大修复。[编译](final-compilation-state.json)、[Console](final-console.json)、[最终现场](final-unity-state.json)。交付后未再改触发编译的资源。
- 文档实际文件链接转向同批原件备份或当前共享位置，JSON/历史结论不改。13份链接文档、5份索引另有原件和SHA。212份较长路径资产另建短路径文档镜像（含2份原路径超MAX_PATH的资产），asset/meta成对；原件仍完整保留。consumer严格审计及新增链接检查见document-audit-comparison.json。

FlyingMantis/TravelWithMantis仍不可通过、暂缓，未试玩或修补；JumpMushroom仍留用户自测。没有代签32房端到端通关，历史33/33输入和65/66方向仍仅对应原覆盖范围。

## 备份、未执行边界与回退

原件根`.utmp/level-cleanup-approved-20261110-195753/before/`。初批23,387文件、1,689,211,658字节，另补212目录meta；包含资产/meta、共享原件、相关源码、ProjectSettings、包清单、缓存及批准清单，复制后逐项SHA核对。[初批备份](backup-manifest.json.gz)、[目录meta备份](folder-meta-backup.json)。这是当前未提交工作区，不是Git HEAD。

链接原件在`.utmp/level-cleanup-execution-20261110/document-before/`，索引原件在同根`index-before/`，见historical-document-link-edits.json、index-updates.json。失败/成功证据、设计输入、来源及所有既有.utmp备份继续保留，不能因本轮完成而再清空。

**未扩张执行**：CoreModuleV4_20261101及ForestPair两个候选父目录仍有未列空子目录/目录meta，依“真正为空才删”规则保留，没有递归清理；其中已无旧Room/Scene等候选资产。47张范围外Scene、历史文档/脚本源码、旧存档、框架/PackageCache、外部Mountain和现用画笔库没有额外删除。

回退先确认无Play/Trial/清理及后来修改；按actual-shared-moves逆向MoveAsset，恢复删文件与原meta，恢复本批119编辑器源码/35脚本/11 Trial原件，移除本批新增ReviewGraph和辅助类，恢复目录meta与本批文档差异。先核对现状/SHA，不覆盖后续用户修改，不整仓回滚、不恢复真实旧档。刷新后按包规范主动编译，复核原GUID、工作台/路线、显示/碰撞；历史复现同时恢复输入和工具。备份未经确认不要删除。

下一对话先读本页、execution-state.json及最终验证文件；不要重跑清理前提案、旧生成器、位移或失败诊断。继续从上方现行Graph及已修复Approach Level进入。

项目整体文件视图、目录用途与下一步归类讨论见[清理后文件视图](../../archive/historical-entries/implementation/project-file-view-20261110/README.md)；该视图只读盘点，没有继续移动或删除。
