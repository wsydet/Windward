# 蘑菇教学人工试玩启动接续（2026-11-05）

用户要打开当前蘑菇教学试玩，查看右侧出口，认为直接上抬会影响前序流程；不授权先修改出口/地图。

已检查Unity技能guard为空，FrameworkScene干净；同步刷新后无编译/导入、scriptCompilationFailed=false，Console error0。本轮未修改C#。选用已有IntegerGridV6_20261102/ReviewTrials/Forest/JumpMushroom/Level.asset（真实Profile、authoringReview=true、当前关加一跳邻居、隔离存储）经现有WindwardRoomGraphWindow.Start启动。

第一次被Top/4误登记Walk拦截。仅使用Unity公开对象API与Undo将Top/4 passage改为Vertical并SaveAssetIfDirty，原资产备份before-room.asset、差异room-type-fix.diff，精确只有passage:1→2一字段变化；右侧口、出生点、Scene/地形/布局均未改。该类型错误来自之前新增顶部口时登记，不是用户右侧出口方案。

第二次正式入口进一步报告：当前小关默认出生点、Top/4、Bottom/0和Right/2到达点缺少地面支撑；Bottom/0和Right/2有实际阻挡/危险区侵入接口预留净空；试玩起点也缺少支撑。尚未进入Play。没有绕过正式校验或继续移动地图来通过。已向用户提出可选的“允许接口待修的效果排查入口”，保留能力/事件门禁、隔离存储和真实试玩起点安全检查，不修改正式试玩规则；待回复后再实施依赖工作。

后续若用户同意，建议把待修几何只降为诊断提示，真实选择的测试位置仍必须通过净空/危险/支撑检查；复用现有正式生命周期，不能直接isPlaying或改正式存档。代码修改后经MCP主动编译并确认完成/Console，再单次启动，交给用户后不继续修改资源或自动退出Play。Top/4未配对与Right/2兼容仍未解决。后续写回工具不得把上下口再默认写成Walk。


## 用户授权后的排查入口实施

用户明确允许新增排查选项并直接启动。修改3个项目自有C#（未改框架）：WindwardRoomTrial新增allowIncompleteInterfaceReview（默认false）；WindwardRoomAuthoring仅在authoringReview且显式开启时将既有默认落点与接口净空/支撑诊断降为Warning，结构/身份/能力/事件/实际测试点安全仍为Error；WindwardRoomGraphWindow增加开关、世界测试点和“从安全测试点查看待修接口”按钮及StartInterfaceReview公开入口。普通非效果预设不能启用该模式，排查启用时普通启动按钮禁用。

代码经Unity MCP主动refresh compile=request，compilationFinished 2026-11-05T04:12:20.5715452Z，新程序集MVID ab45770f-b496-4228-ba94-2016760ad5dc（旧bb486a05-b1d8-4a97-9463-1c46ce9c9ede），域重载后新字段加载、编译/导入false、scriptCompilationFailed=false，Console error/warning0，见compile.json。

原默认点(29.5,26.16)支撑检测失败；附近查询找到(29.5,25.91)通过实体净空/危险/支撑检查，仅用作本次临时测试位置，不修改默认点或布局。检查结果：普通模式10 errors，排查模式安全点0 errors/10 warnings，原不安全点仍1 error，见safe-points.json及review-validation.json。真实Profile、解锁门禁和隔离存储沿用原正式适配器。

已备份ReviewTrials/Forest/JumpMushroom/Trial.asset（before-trial.asset），使用Undo及SaveAssetIfDirty仅开启allowIncompleteInterfaceReview。之后调用StartInterfaceReview(level,(29.5,25.91))一次。该次启动请求因Play域重载返回null，未重放。后续状态查询提示ping未响应，等待30秒第1次重查仍失败；当前原生窗口列表未找到Windward，只见另一Unity2022项目。已及时询问用户当前编辑器是否仍打开、在加载、阻塞或已退出，尚不能确认Play已启动/就绪。等待用户排查期间不再提交启动、刷新或编译；不自行重启或切换工程。

当前接续：先接收用户现场状态，再查询同一Windward实例的EmberLevelTrialSession状态/请求和Player/Room是否就绪，不能重新执行Start。若有模态框待用户处理；排除后仍断连按正式30秒/最多10次流程续接（已用第1次）。本轮编译验证已经完成，尚未完成的是Play启动后的连接/运行核对，不将两者混淆。Play后没有继续改Assets/C#，只补docs接续。


## 阻塞对话框处理后已就绪

用户明确回复“有阻塞对话框，已处理”。先查询原启动请求，未再次Start；同一Windward实例恢复，Play中的原请求继续完成。最终ready.json：Play=true、paused=false、timeScale=1、TrialReady=true、玩家IsRunning=true，当前roomId=wwr-forest-ddcf6fc698203d14，玩家落在(29.5,25.88997)，Game已聚焦。game-ready.png为当前真实Game画面。保留Play给用户手动检查右侧出口，不自动走路线/解锁/停止，不再写Assets或触发编译。

运行启动额外出现两条旧贴纸WindwardStickerPickup.Awake异常“拾取身份、原位置或触发器配置无效”，来源WindwardStickerPickup.cs:60。当前加载的JumpMushroom forest-sticker-10与邻关MushroomForest forest-sticker-5原组件均为disabled（runtime-startup.json），应后续单独排查其Awake校验与现有内容绑定；本次没有热修、清Console或宣称运行无错误。玩家与本次出口查看已就绪，不能据此算整关玩法/贴纸/通关验收通过。
