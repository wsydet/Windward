# Ember 0.22.0 异步所有权消费（2026-10-24）

> 后续已补 [真实编译重载与原 Loading 句柄取证](S6-actual-compile-reload-20261024.md)：提交前/后隔离存储夹具与正式转场加载前等待参与同一次实际编译停止，原句柄 Released，旧域所有者完成，新域自动退出，Console 无错误/警告。下文“未覆盖实际编译路径与句柄”的描述保留为前轮边界；原生加载中/提交后卸载中仍未覆盖。

## 实际基线与接线

本轮开始 manifest/lock 已是 Ember 0.22.0，Git hash `5119adc2c142295f0367fde05c4b01d25b672c91`，缓存 `2a56db9026f0`。部署记录已是 platformer-2d 0.11.3/hash `638e948a428eaa1d1f256e67d414776a`，部署时间 2026-10-24T10:47:58Z；本轮没有升级、部署或改动该记录。Unity 6000.5.4f1；初始为 Edit/FrameworkScene。

完整读取当前 `maintenance/inflight-ownership.md` 与 Unity 验证规则。项目内 PlayerDataModule 已登记后台独立 StopOwner，ProgressStorageService 已具备 BeginStopOwnership 三段凭证，GameSceneSession 已登记 StopOwner/WhenReleased。没有复制模板或修改 PackageCache。

产品改动限定 WindwardFlowModule、WindwardRunCommands、WindwardEnding：操作开始捕获 Lifetime，向存储、轮次排空及转场传递 Cancellation；await 后及异常/finally 发布前核对捕获会话仍 Ready 且属于当前 Flow。停止后不发布保存成功、恢复旧轮状态或打开错误页。EUI 异步打开回调捕获原管理器并拒绝旧会话发布，不解析新会话单例。模板承担底层 IO/转场资源收束，产品不重复注册同一底层所有者。

## 编译与已取得证据

主动 refresh_unity compile=request 后观察到 compiling；域重载断连后第 3 次重连恢复。新 Game MVID `34babd49-3822-450a-aa13-51bcb4899552`，OwnsSession 已加载，非编译/非更新，随后 Console error/warning=0。修改前 Game MVID 为 `da87677b-b64c-4474-80d9-bf533f55cef9`，Core 为 `3587c2cb-5305-4cb4-8a13-50a39fa96451`。

- [首次测试任务](evidence/s6-0220-ownership-tests-20261024.json)：默认 15 秒初始化超时，无可判定用例结果，保留失败。确认任务已结束后，只对相同过滤项改用 120 秒初始化窗口。
- [存储专项](evidence/s6-0220-storage-retest-20261024.json)：EditMode 3/3 通过。提交前取消保持旧索引、阻塞期间锁仍持有；提交后停止保留 Committed 与提交字节；IO 失败仍释放所有权。该模式未选中另两项场景测试，不称 5/5。
- [场景会话专项](evidence/s6-0220-scene-stop-20261024.json)：PlayMode 2/2 通过。等待迟到准备释放且不启动；清理异常使停止任务失败。
- [产品保存中止](evidence/s6-0220-product-save-stop-20261024.json)：现有 Boot 准备隔离序章后，SaveAsync 尚未完成时调用 ShutdownFrameworkAsync。任务返回 false，成功计数保持 1，LastError 不变，Active 释放，Lifetime=Stopped。重新取得同一目录并读取合法、同轮次/同关卡的检查点，服务停止完成。Console 无错误/警告。这里不把 bool false 当作底层“未提交”判断，提交边界由前述存储专项证明。
- [82 项保护](evidence/s6-0220-protected-20261024.json)：全部一致。

## 范围

存储专项为隔离目录的确定性屏障测试；产品保存探针为真实 Flow 调用。没有重跑 S3、S4/S5 已签收路线或完整业务套件，没有变更手感和资产。正常异步停止不等同于直接强制域重载的同步兜底；新版明确后者可能报告 Faulted。S6 整体收束、S7 全路线、S8 构建仍不由本专项替代。

## 产品转场中止与最终边界

[产品转场探针](evidence/s6-0220-product-transition-stop-20261024.json)通过：第二个隔离 Boot 准备序章，发起正式 forest EnterAsync，确认任务未完成且 FSM.IsTransitioning=true 后调用 ShutdownFrameworkAsync。真实转场 Completion=Cancelled，Flow 返回 false；目标场景未加载残留，原场景仍在；存档索引字节相同、锁可独占重取，成功计数及 LastError 未迟到发布，Active 释放，Lifetime=Stopped。随后 Console error/warning=0。

第二个 Boot 同时证明前次完整停止后能重新进入并启动正常新会话，但使用显式隔离入口，不等同于自动续玩。两个 Boot 只准备现场，没有运行既有验收套件。[资源观察](evidence/s6-0220-shutdown-resources-20261024.json)中的 uiManagerReleased=false 来自 !EUIManager.IsValid，该单例标志不是会话释放凭证：源码 IEmberManager.Destroy 清理会话而不清单例引用。本观察不能证明泄漏，也不能作为 Loading 句柄释放通过；该句柄未单独取证，明确保留此项边界。

本轮验证合计为存储 3 项、场景会话 2 项和产品保存／转场各 1 次探针。未单独覆盖真实场景加载、提交后卸载的每个时间窗口、每个返回/重开/结尾 UI 分支，以及进行中业务触发实际 compilationStarted 的集成重载路径；不能称全部重载场景通过。现有正常异步停止消费已接通，上述边界留作后续针对性验证，不恢复旧框架缺口为阻断。

最终现场已退出 Play，恢复 Edit/Assets/Game/Scenes/FrameworkScene.unity，非编译/非更新，runInBackground=false。没有 Git 提交、推送或发布。
