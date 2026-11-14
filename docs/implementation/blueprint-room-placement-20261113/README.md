# 蓝图驱动房间定位与一跳加载实施回执

2026-11-13。**状态：实施完成、用户验收完成、本功能已收束。** 用户确认房间定位、切房和一跳加载正常，并明确决定后续补充验证及问题暂缓，出现问题时单独修复。正式三章已接入；本功能没有待执行开发或验收步骤。未升级框架或部署模板。

[设计与确认](../../design/planning/blueprint-room-placement-20261113/README.md) · [坐标/初始化清单](coordinate-inventory.md) · [正式采用报告](formal-adoption.json) · [编译收尾状态](final-unity-state.json) · [人工现场释放状态](manual-prologue-release.json)

## 最终签收与后续边界

用户最新决定：“后面的暂缓处理，先收束文档吧，后面有问题了我单独修复，这里就视作我们验收完成了。” 此决定将本功能的最终状态确认为**验收完成**。

- 已取得的实施、定向自动验证、正式三章静态回归及序章人工验收证据继续保留。
- 森林/山顶的补充人工覆盖、全路线长测、退出警告的后续修复不再列为本功能收束门槛；均不自动启动，之后遇到具体问题再作为独立任务处理。
- 退出时的异步所有权警告保留为已知观察，暂缓处理，不阻断本功能签收；没有将它改写为已修复或异步清理全覆盖通过。
- “本功能验收完成”不改变原有暂缓挑战或其他玩法的验收状态，也不推导三章全部玩法/连续通关已经通过。
- 人工现场已释放，当前不保留待恢复试玩或自动重启任务。后续对话应从用户新提出的问题或功能开始，不重复执行本文历史接续、测试或启动步骤。

## 最终行为与改动

源Room/Scene继续使用制作坐标。Graph通过相对端口锚点约束解算目标中心，使用显式稳定空间根，所有边（包括单向边、回环、同房对多口）都参与空间约束；冲突报告中心、残差和路径，未锚定分量拒绝正式运行。AuthoredWorld模式仍可显式使用。

Trial/Plan冻结拓扑和Room→placement；运行Room是投影后的独立副本。房框、默认及端口出生、Opening/EdgeSpan绝对范围统一投影。内容加载前登记安置lease，既有RoomContent以-32000 Awake安置所有根、刚体、检查点、Portal及安全墙字段，随后载具/表现/复位组件捕获基线；Ready前核实已安置。迟激活贴纸也将位置反投影后与源目录核对。没有修改通用Entity生命周期或PackageCache。

一跳集合由同一冻结Graph的物理连接计算，不受通行方向和能力门禁影响；保留检查点房及邻域、活跃载具/移动体，再求RequiredRoomIds传递闭包，沿用休眠及延迟卸载。单房查看保持隔离。

编排手动连线和拼图按可平移接口配对，并验证候选全图；预览指纹涵盖Graph和Room几何。Arrange将解算结果投影到画布；空间配置Inspector提供草稿、中心/约束预览、失效检查和可撤销应用。源Scene预检、缩略图及网页JSON仍为制作空间；保护边制作映射邻房目标覆盖回本房源空间，运行共享覆盖核对同一会话和相对位移。

保存项目schema4明确记录checkpointRoomId及checkpointSourcePosition；正常保存、返回菜单与结尾保存都使用同一空间捕获入口。新会话恢复先核对稳定检查点归属，再映射到新布局，不复用旧全图绝对位置。旧1—3版房间记录按保留的源制作坐标映射，身份不唯一则拒绝并保留原档。空间保存与能力资格分离：旧诊断记录即使采用schema4，仍保持AbilityMigrationPending，不自动授予能力。旧代码明确不支持schema4。未改变组合保存事务、死亡计数或失败重试规则。

## 正式三章采用

仅下列三份Graph新增/更新布局模式与正式起始房当前中心的空间根：

- Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset
- Assets/Game/Levels/Windward/Forest/Forest_Graph.asset
- Assets/Game/Levels/Windward/Summit/Summit_Graph.asset

[实际C#报告](formal-adoption.json)覆盖32房/32边：全部求解中心复现源中心，Delta=0，逐边端口残差0，能力阶段配对不匹配0，房框重叠0。[正式入口冻结](formal-frozen-entry.json)确认三章仍使用Profile，入口、出生点与物理一跳集合正确。

[输入差异核对](changed-baseline-files.json)确认正式资产只有上述3份Graph变化，且剔除layoutMode/layoutRoots后旧新YAML等价。所有32房Room、内容Scene及meta输入指纹保持，包括专用口、版本、ID/GUID和32条连接/方向。不重放Travel/Falling/Between历史位移，不批量归零源场景。已有本地修改保留：[初始状态](baseline-git-status.txt)、[输入SHA](baseline-sha256.json)。

## 定向验证与证据

|验证|实际结果|
|---|---|
|实际C#基线|[baseline-csharp](baseline-csharp.json)：三章4/18/10房、3/20/9边，原Graph.Validate通过，边锚点残差0。abilityEntrances原本为空，未擅自配置或宣称完整路线能力分析通过|
|求解及驻留|[solver-tests](solver-tests.json)：25项断言，覆盖源重合、不同槽位/三章现有尺寸与专用口、节点顺序、一致回环/多口、矛盾根约束、无根分量、单向物理邻接、去重、A—B—C、检查点、活跃保留及依赖闭包、断边/改接|
|编辑器事务|[editor-transactions](editor-transactions.json)：合法源重合连接预览/提交，拓扑撤销重做，Room变化使预览失效，空间根撤销重做；在内存副本上执行|
|非零内容与休眠|[nonzero-content-play](nonzero-content-play.json)：FirstStep/FallingMantis各加载卸载2次，Delta(1000,500)；检查点、Portal、镜头正确；载具Awake原点及复位正确；休眠唤醒不重复安置，重载不累计平移；Console无业务错误|
|源重合双房|[overlapping-source-content-play](overlapping-source-content-play.json)：两份源中心均为0，目标分别(1000,500)/(1042,507)，正确包含槽位切向差；不是简单只加42/24|
|冻结数据|[freeze-sample](freeze-sample.json)：源中心0保持，运行副本中心1000/500、出生1016.25/497.91，冻结邻居为两房|
|宿主与真实保存恢复|[host-save-restore](host-save-restore.json)：6项检查通过：实际隔离落盘schema4；端口真实触发交接/镜头所有权提交；真实死亡恢复且只计一次；正常退出释放内容；同库Continue在新布局恢复同一检查点；第二次退出无内容残留。根移动(200,-50)后从(1022.5,497.91)恢复为(1222.5,447.91)，死亡数保留|
|宿主观察|[初始就绪](host-sample-ready.json)、[受控端口交接](host-crossing.json)、[死亡恢复](host-death-recovery.json)。交接从接口附近的受控位置触发，不代表FirstStep/BrokenRoad完整房内挑战或自然走法验收|
|保存兼容codec|[save-codec-tests](save-codec-tests.json)：旧版稳定身份源坐标映射、schema4组合codec往返、不重复平移、改布局后恢复通过；追加检查确认schema4旧诊断记录仍待能力迁移|
|取消清理|[cancel-result](cancel-result.txt)：隔离宿主重新进入时取消，返回OperationCanceledException；随后编辑模式FrameworkScene、内容实例0、cleaning=false。覆盖进入/读取阶段取消，不扩称所有原生加载竞态已覆盖|
|主动编译|最终通过MCP显式刷新/编译，确认最新API/程序集MVID、非编译/非导入/无待域重载，再读取Console。见[compile-evidence](compile-evidence.json)、[最终Unity状态](final-unity-state.json)。未使用dotnet、BatchMode或Editor.log替代|

实际保存库位于Library/PlayerFormalAcceptance/09407c6d2f4b43bdb7fcc2e9123afb2c；没有读写或覆盖用户正式槽。隔离样板保留在Assets/Game/Development/Windward/Reviews/BlueprintPlacement，使用真实Profile资格，源重合副本仅在此目录制作。

## 扩展修复与过程问题

用户追加授权后，已备份ProjectSettings/EmberExtensions.json和.agents至extension-backup。通过EmberExtensionProject.CreateConfiguration/Save将旧0.13.1绑定更新到当前已部署0.13.2，原enabled仍为authoring/trial；Resolve.Problems为空。[重绑定回执](extension-rebind.json)、[9份Skill发现变更](extension-skill-sync-files.json)。框架仍为0.25.3；没有改模板部署记录、依赖或PackageCache。

原生保存样板依赖确认曾阻塞主线程；用户明确确认后先查询原请求，未重放启动，随后原请求就绪。该阻断现已解除。

保留的重要失败及修正：

1. 首次scripts刷新未导入新脚本，出现缺类型编译错误；完整资源刷新/编译后解决。辅助验证中的GetInstanceID改为GetEntityId后编译通过。
2. 第一轮非零内容Play暴露贴纸固定目录仍比较放置坐标，2条Awake异常；已改为源空间比较并重跑通过。[不完整首轮](nonzero-content-play-attempt1-incomplete.json)的failure=null不是成功证据。
3. 宿主保存检查发现章节组件在Scope而不在玩家对象，空间元数据未写；已改为同宿主场景唯一章节查找。样板还曾沿用LegacyDiagnostic，暴露空间保存不应依赖Routes；现已解耦，同时保留旧能力迁移边界，样板改用真实Profile。[保存首轮失败](host-save-restore-attempt1.json)保留；最终实际落盘/Continue已通过。
4. 域重载空失败按规范等待后恢复，未重放结果不明的启动。首次正式报告JSON直接序列化Vector2导致循环引用，仅报告输出失败；三章配置当时已保存，随后只读重导出为显式坐标格式并核对成功。
5. 两次快速返回过程中观察到一次EUIGamePlayPage Showing阶段Close挂起警告；最终页面退出和内容清理均完成。保留为时序观察，不修改框架UI或扩称全时序验证通过。

## 使用与验收边界

在小关编排窗口点击“空间配置”，在Graph Inspector编辑布局模式和空间根，先预览中心及约束，再应用；连线决定空间，卡片自由排版不移动世界。改接后重新启动会话；第一版不支持Play中实时搬动已加载内容。

本轮只验证该功能直接相关范围。没有全量长测或正式三章连续通关；没有代签FlyingMantis/TravelWithMantis暂缓挑战、JumpMushroom用户自测、策划连接意图、能力实际解锁全流程或全分支原生取消竞态。三章静态合法及现有位置复现不等于玩法全部通过。

最终保持FrameworkScene编辑模式，无需用户切回编辑器触发编译。本轮没有Git提交/推送、构建、发布、网页上线或正式存档迁移写回。

## 回退

正式Graph修改前副本位于formal-graph-backup；源文件定向副本位于source-backup，扩展原配置与Skill发现位于extension-backup。它们不是全工程备份。按本轮输入差异逐文件回退，不使用全仓reset覆盖其他本地工作；不把运行Delta烘焙到源Scene。


## 正式序章人工验收与现场释放（2026-11-13）

用户明确确认：“人工验收通过，房间定位、切房和一跳加载都正常。可以释放现场，退出 Play 并更新验收回执，不要提交或发布。” 本次正式PrologueChapter、隔离存档库29d44482bad54309a9d5bdad11ba7368的房间定位、切房、一跳加载人工范围**已签收通过**。见[启动现场与签收](manual-prologue-session.json)。不扩大为三章连续通关、全部玩法、暂缓挑战或所有卸载竞态通过。

释放时初次MCP快照已显示非Play，随后仍向试玩所有者提交Stop，并查询确认：playing=false、isPlayingOrWillChangePlaymode=false、FrameworkScene、cleaning=false、内容实例0、非编译/非更新。见[释放状态](manual-prologue-release.json)。本轮只更新回执，没有改脚本或资源，没有再次启动Play、编译、提交或发布。

Console无错误，保留1条EmberCore.GameLauncher警告：“同步停止仍有异步所有权未确认；Unity 场景由退出接管，不能将此状态视为清理完成。” 该警告来自框架同步退出路径；本轮未修改框架、未清除Console、未重开现场补测。可见Play现场已经释放，**异步所有权全部清理未取得通过证据**，不能以内容实例0替代该证据。[原始Console](manual-prologue-release-console.json)。
