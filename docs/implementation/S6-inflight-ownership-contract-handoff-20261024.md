# 进行中保存／转场所有权契约交接（2026-10-24）

> 后续：框架 0.22.0 已提供停止凭证和异步收束，项目已消费并完成限定增量，见 [0.22.0 消费记录](S6-framework-0220-consumption-20261024.md)。下文保留 0.21.6 时的源码评估与维护要求，不再作为当前公开契约缺口。

## 本轮结论与证据边界

核对 Ember 0.21.6（UPM ac46d7cd6e9f93a4bf59468a4b0de716ae0b9c66）及当前 platformer-2d 0.11.2 消费源码后，进行中业务的取消入口存在，但重载前所有权完成契约仍有缺口。本轮仅静态核对、更新文档，没有制造新运行时失败，没有修改生产代码、资产、模板或 PackageCache，没有启动编译或重跑测试。

已通过范围仍以 [0.21.6 消费记录](S6-framework-0216-consumption-20261024.md) 为准：无进行中 IO 时重载退出、13 个保存文件字节不变、锁释放和再次启动。不能据此判定正在写盘或转场的清理通过。旧失败证据全部保留。

## 存储缺口

`Assets/Game/Module/PlayerData/Storage/ProgressStorageService.cs`：PrepareCore（82 行）和 PumpAsync（106 行）在 Unity 上下文 await Task.Run 后发布结果；StopCore（134–146 行）先取消，再 await ready/pump，最后 Task.Run(store.Dispose) 才释放目录所有权。StopAsync 还要求调用线程和专用 SynchronizationContext。PlayerDataModule 的停止状态及 WhenStopped 也不能等同于纯后台终止句柄。

因此不能在 RegisterAbort 中同步等待 StopAsync，也不能把它传入 RegisterBackgroundOwner：主线程等待的任务自身需要主线程续体。把 StopAsync 搬到 Task.Run 又违反控制线程约束。传入 Lifetime.Cancellation 可以取消请求，但不能证明文件工作线程已结束、提交结果已确定或目录锁已释放。

请求框架／模板维护提供公开的所有权停止协议：先同步封闭请求和旧代结果发布，再暴露不依赖 Unity 主线程的后台终止完成信号；只有后台真正结束后才能释放独占目录资源。协议需明确提交点前后取消的结果、异常／超时状态、幂等性和正常退出兼容方式。超时必须保留所有权并报告失败，不得提前释放锁或把已提交结果报告为未提交。API 名称由维护方设计，不要求项目反射私有 store/pump。

## 转场缺口

`Core/Runtime/State/EmberStateMachine.Transitions.cs` 的 StopTransitions 撤销入口并 Cancel 当前事务，不提供所有清理已完成的同步保证。`Scene/Runtime/EmberSceneTransitionRunner.cs` finally 仍需 await AbortPreparationAsync 和候选场景 UnloadForTransitionAsync；提交开始后的失败另有保留场景策略，不能统一强卸载。

`Assets/Game/Module/SceneFlow/GameSceneSession.cs` 的 Dispose 会取消并释放已产生的结果，但 ReleaseClaims 在 preparing/disposing/replacement 存在时返回；正在准备的参与者须等 PrepareAsync finally 才完成释放。因此 IsDisposed 不代表所有参与者和场景资源均已释放。旧域同步中止并销毁 Manager 后，不能仅凭 Cancel 或 Dispose 的返回宣称迟到准备、卸载和回调已收束。

请求明确重载期间 Unity 主线程异步操作的归属与完成策略：提供公开的停止／清理完成状态，或明确由编辑器退出 Play 接管哪些资源以及如何证明完成；在管理器销毁前阻断旧事务的提交和发布。覆盖加载中、参与者准备中、提交边界、卸载中，保留仅释放本请求取得资源的规则。不能用主线程同步等待 UniTask，也不能以禁用领域重载或重建会话绕过。

## 维护端可控复现与增量验收

以下为待执行步骤，不是本轮已复现报告。使用隔离存档目录和可控屏障，不修改真实玩家存档，不跑全量用例。

1. 保存提交前阻塞后台 IO，触发会话停止／脚本重载，再放行屏障：拒绝新请求，旧回调不发布，后台停止后才能独占打开锁；原存档可恢复且字节保持。
2. 保存已经越过持久化提交点、结果尚未回主线程时停止：恢复得到完整旧版或完整新版（由提交协议确定），无半写、回滚已提交成果或虚假取消；记录提交状态、文件 hash、锁释放时间。
3. 后台取消超时／IO 异常：明确 Faulted 与未释放状态，不假报成功；保留首次失败，修复后单独复测。
4. 转场分别阻塞加载、参与者准备和卸载，触发停止：无迟到入场／业务发布、空引用或访问已销毁 Manager；候选、参与者、输入、Loading 遮幕资源最终释放；不误释放此前已有场景。提交边界按正式契约断言。
5. 再次进入 Play 正常到 Main，不自动保存、续玩或新开轮次；保存目录可重新取得所有权。

## Windward 后续消费边界

维护方补齐后，捕获每次操作所属 Lifetime，把 Cancellation 传入现有保存、读取、检查点和转场公开接口；所有 await 后的业务发布、UI 回调和 finally 状态恢复核对所捕获会话仍有效。再连接正式所有权完成协议。项目目前这些调用仍有未传取消及迟到回调门控待补，不能以框架升级替代消费代码修正。

只验证以上中止、资源释放、存档完整性；主动请求并确认编译完成后验证。保护已签收手感、S4/S5 与 S6 已通过业务链，不重建资产、不部署、不修改框架缓存、不提交推送。此门槛未关闭，S6 不整体收束。
