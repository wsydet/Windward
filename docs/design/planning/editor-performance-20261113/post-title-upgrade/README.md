# Ember 0.25.5 标题刷新消费复测

2026-11-13。**本次编辑器持续低帧率问题已收束。** Ember 0.25.5已在Windward加载并完成有限复测：标题周期主线程回调最大0.59ms，旧149—171ms标题停顿未再复现；首批身份缓存收益保持。三项达到全程Game聚焦，正式试玩／中心打开项包含焦点切换，原验证边界保持，见下方收束决定。

## 收束决定（2026-11-13）

用户在两批框架修复、发布、消费升级和复测交付后提出“可以收束这个问题了吧”。依据现有证据，本轮将**编辑器进入关卡后的持续低帧率及两处已定位框架长任务**标记为已收束：

- 身份／扩展重复解析由0.25.4修复，消费端已获批重绑定并验证收益；正式试玩Tick p95约0.16—0.18ms，条件菜单恢复亚毫秒检查。
- 标题周期同步Git查询由0.25.5修复，消费端自然周期采样中最大主线程回调0.59ms，原149—171ms长任务未再复现，后台查询和标题功能保留。
- 普通／正式试玩入口及直接相关保存、恢复、继续、门禁和owner清理已有对应阶段证据，最后验证Console无错误／警告，现场已释放。

本决定不增加全场景、全图、GPU或长期稳定FPS的验收结论。第四项焦点切换及偶发GUI／Profiler尾帧保留原记录，**不再作为本问题的剩余必测项或收束阻断**；不继续要求用户补切窗口，不重开已通过测试，不扩大到P2玩家碰撞／房间驻留。后续出现新的实际卡顿，再按具体入口、房间和现场另立问题。

设计、两批消费回执、采样原件、失败记录与框架来源链接均保留在原目录，作为正式任务记录，无需为本次收束删除证据或另复制归档。本轮收束仅修改文档和状态导航，没有再次启动Unity测试、编译或Play，没有Git提交、推送或发布。以下正文按发生时点保留。

实际 manifest、lock、UPM PackageInfo 均为 **0.25.5**，Git提交 `f3ea76bd2e45f57d1412f7fcdf540751d55f0abf`，包目录 `Library/PackageCache/com.ember@ad7f89f5ad0c`。仍为Unity 6000.5.4f1、consumer正式部署platformer-2d 0.13.2。Load／Resolve确认 authoring、trial及依赖均已启用，problems=0；本版没有触发必要的hash重绑定，本轮未保存配置或更新技能发现。

经 Windward 对应MCP主动请求全资源刷新及脚本编译。compilationFinished记录为 `2026-11-13T07:43:06.9951799Z`（上海15:43:06），域重载后非编译／非更新、scriptCompilationFailed=false，并确认Basic.Editor已加载EmberTitleSnapshot。MVID `01dd4a3a-acfa-43d9-a9c4-58fc69a8392b`，确定性编译没有改变MVID；以完成事件、域重载和新类型共同验证。[请求](compile-request.json)、[完成和加载](compile-loaded.json)、[编译后Console](compile-console.json)。本次未发生MCP重连失败，未重复提交编译。

[起始环境与标题快照](environment-before.json)显示 `风径 | main | platformer-2d | StandaloneWindows64 | C:/Users/wuyu/My/Windward`，与实际 `.git/HEAD` 的main和正式模板一致；LastQueryError=null。通过正式菜单同一方法请求了一次手动刷新，没有切换工作分支。该记录是程序读回，不冒充原生标题视觉验收。

## 本轮范围与方法

普通入口使用全新隔离库，经FrameworkScene→实际主菜单“重新开始”及确认按钮进入现行正式序章，trialActive=false。正式试玩仍经关卡窗口同一Start路径，目标为 `Assets/Game/Levels/Windward/Chapters/PrologueChapter.asset`，Profile、authoringReview=false，另建隔离库，trialActive=true；不使用旧Ready诊断资格。

每条件约12秒不录制加12秒Editor CPU采样，3840×2160、Unity前台、Game内部聚焦、targetFrameRate=-1、vSyncCount=0、timeScale=1，Deep Profile关闭；录制期间不提交MCP请求。沿用上轮的指定marker及>=1ms样本，并额外保留所有标题刷新／BuildMainWindowTitle样本，因此可直接测量亚毫秒回调。各marker为inclusive，不叠加；背景查询计数在录制边界读回，用来证明确实触发周期查询，而非解绑标题回调。

只复核本次Basic.Editor标题改动直接相关的启停、普通保存返回／继续与正式试玩。此前0.25.4已通过的27项邻房／死亡／保存与Retry／资格失效所有权证据继续保留，本轮不重复整套或扩为全量。没有切换产品工作分支、真实模板或UPM来源；Git分支切换、取消／超时等框架夹具结果参考0.25.5发布记录，不能算成本轮消费验证。

普通入口的[本轮功能检查](functional-ordinary.json)12项断言通过、failure=null：正式普通Play、独立存储、实际能力资格、保存schema4、正常保存返回、玩家／内容释放、真实菜单Continue恢复同轮次／关卡／检查点及同库、镜头所有权、再次保存返回与内容释放。隔离库 `Library/PlayerFormalAcceptance/b76c38514c9e45cf90b159f45304e9fb`，未触及用户正式进度。通过原框架Shutdown异步所有者退出普通Play，再启动正式试玩。

普通关闭中心的最慢101.44ms录制帧，其中Profiler.CollectEditorStats／CollectUIStats约70.26ms，为嵌套的Profiler自身统计开销；EditorLoop约30.59ms。普通打开中心最慢50.55ms帧主要为GUI重绘，SceneView.Paint约26.87ms。[原始分析](slowest-ordinary-frames.json)保留这些记录，不把它们归因于标题修复失败，不相加inclusive子样本，也没有从整帧统计中静默删除。

正式试玩打开项目中心的第一次采样全程Application.isFocused=false，内部focusedWindow虽然为Game，仍不满足前台要求，已单独保留为[后台原始样本](trial-open-background.json)和[补测前统计](summary-before-foreground-retry.json)。其标题刷新最大约0.26ms、自然查询2次，能作为后台诊断，但不能冒充第四项前台通过。窗口工具没有暴露Windward的可定位主窗口，已请求用户手动切回Unity保持前台；最后一项补测使用[先等待前台再计时的采样程序](capture-trial-open-foreground.cs.txt)。

## 最终数据与结论

|入口／项目中心|CPU帧数|未录制帧计数率|CPU整帧p95 ms|标题回调最大ms|录制期间后台查询次数|
|---|---:|---:|---:|---:|---:|
|普通／关闭|1334|148.49|12.33|0.5884|3|
|普通／打开|1391|137.47|15.31|0.2713|2|
|正式试玩／关闭|1358|123.19|12.13|0.2836|2|
|正式试玩／打开，焦点切换|670|75.97|41.35|0.2893|2|

前三项所有观察点的Application.isFocused均为true、focusedWindow=Game，满足本轮全程Game聚焦对照。最后一项情况必须与表格同时读取：

- 用户明确回复将切到Unity保持前台，随后再次确认“已经是前台了”。本轮保留该用户现场确认，不用工具读数反过来否定用户所见。
- 首次补测仅2个Game聚焦点，之后focusedWindow转到EmberSetupWindow，[该次原件](trial-open-game-unfocused.json)另存。最终补测额外记录InternalEditorUtility.isApplicationActive，且等待其首次true才开始计时，见[采样文本](capture-trial-open-editor-active.cs.txt)。
- 最终未录制段有441/915观察点同时记录Game聚焦／editorActive，CPU录制段0/672；内部焦点切换到项目中心。本机窗口工具未暴露可定位的Windward主窗口，未取得独立OS前台读回。故第四项是“用户确认前台、引擎焦点切换”样本，不能算完整Game聚焦通过，也不把最初以“background”命名的文件提升为独立OS后台证明。
- 未要求用户继续反复切窗口或无限补测；没有改写false焦点字段，没有把第四项75.97FPS与此前全程Game聚焦的127.82FPS解释为框架回归或精确前后差异。录制期间帧计数率约56.11FPS同样只适用于该焦点切换样本。

所有当前录制样本的标题回调均小于1ms，最大0.5884ms；p95约0.003—0.004ms包含大量未到期的update，不能只用p95掩盖调度成本，因此另列最大值和自然查询计数。四项各自实际调度了2—3次后台查询，证明没有禁用周期功能。嵌套BuildMainWindowTitle最大0.037—0.049ms，不与外层相加。标题快照始终正确显示main、platformer-2d及工程路径，LastQueryError=null。

身份缓存保持：前三项的条件菜单最大约0.22／0.37／0.43ms，正式试玩关闭中心Tick p95约0.159ms、最大0.394ms。最后一项Tick p95约0.181ms，一次inclusive最大27.89ms仍需结合该帧GUI／GC读取，不能描述为所有Tick均小于1ms。项目中心重绘普通打开p95约8.23ms、最大20.21ms，焦点切换项p95约16.36ms、最大33.92ms；GUI／分配尾帧继续单独保留。

统计及对照：[baseline-summary](baseline-summary.json)、[comparison](comparison.json)、[对照脚本](compare.py)。原始数据：[普通关闭](ordinary-closed.json)、[普通打开](ordinary-open.json)、[试玩关闭](trial-closed.json)、[试玩打开最终样本](trial-open.json)。没有长MCP命令污染这些采样，long_mcp_frames=[]；[最慢帧分析](slowest-frame-diagnostics.json)保留Profiler自身开销和GUI尾帧，没有从整帧统计静默剔除。GPU数据仍缺失；短采样帧计数率不代表长期稳定FPS或全图性能承诺。

## 清理与交付边界

[正式试玩停止请求](trial-stop-request.json)确认试玩ready=true、实际能力与预期一致、镜头owner正确、标题诊断无错误，然后按当前requestId调用原Stop，未解绑安全回调或移除适配器。[最终现场](final-state.json)为上海15:59:07：FrameworkScene、无dirty、非Play／试玩／编译／更新，cleaning=false，内容实例0、adapter可用、扩展problems=0；Profiler、ProfilerDriver、profileEditor、Deep Profile、CPU区域恢复起始false，恢复原runInBackground及原先打开的项目中心／UPM窗口。[最终Console](final-console.json)0 error／0 warning，未清空Console。

[保护输入复核](protected-after.json)四项均一致：manifest、lock、部署记录、扩展配置。本轮没有修改项目／框架C#、程序集、关卡资源、模板、绑定或技能发现，没有提交、推送、构建、发布或再执行升级。所有新增内容为本任务诊断文本、原始记录、统计和文档。

两批已定位的框架查询热点已在消费端接入，并在本轮有限范围内消除原长任务。严格的第四项全程Game聚焦覆盖、原生标题视觉、真实切分支、GPU、长期、全图及GUI／分配尾帧的原验证边界保持；按本页收束决定，这些不再进入本问题的必测或阻断队列，有新的实际反馈再按具体现场立项。
