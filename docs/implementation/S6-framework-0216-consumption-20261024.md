# Ember 0.21.6 消费与 Play 重载增量（2026-10-24）

进行中保存／转场的后续公开契约核对见 [所有权契约交接](S6-inflight-ownership-contract-handoff-20261024.md)。当前存在主线程续体与同步中止、异步转场清理完成的契约缺口，已整理交回维护；尚未完成进行中业务消费及增量验收。

实际 manifest、lock、包内 package.json 均为0.21.6，UPM git hash ac46d7cd6e9f93a4bf59468a4b0de716ae0b9c66，缓存46c773273fe2。Unity6000.5.4f1；模板仍platformer-2d0.11.2/hash986ceff5bf74695b8c82a33347a48d7d。用户已更新包，本轮未升级、部署、修改框架或PackageCache，未提交推送。

完整读取当前包 unity-validation.md 和 core/play-script-reload.md，核对 EmberLifetime 与 EmberPlayReloadGuard 源码。新契约不支持保持业务会话的热重载：旧域撤销Ready、停止转场、通知/取消/同步中止、清理；新域退出Play，不自动保存或恢复轮次。

## 实际消费

WindwardFlowModule捕获当前Lifetime并RegisterAbort，同步关闭旗面输入、释放WindwardLife复生会话和结尾/返回弹窗，清空活动对象与待入场引用；OnDestroy幂等释放并注销。FrameworkReady门控产品编辑及Flow Update，旗面入口同时检查此状态。未接入自动保存，未改变手感或业务参数。

显式编译确认：core MVID fadd7d5a-5508-4715-8da0-5f674748b6d9，game MVID cf6bbc47-fb9b-43fa-80d3-fadaa26e9620，非编译/非更新，新API加载；无编译错误，MCP连接警告保留。

## 受控增量

使用现有人工Boot一次，隔离root ending-view-20261024-164137，非自动验收套件。READY后在产品副本提交未保存标记reload-unsaved-probe，打开旗面至ContentReady；未调用Save。记录文件hash后仅请求一次RequestScriptReload。

- [中止观察](evidence/s6-0216-stop-observed-20261024.json)：Stopping/ScriptReload，Cancellation=true、FrameworkReady=false。
- [重载结果](evidence/s6-0216-reload-result-20261024.json)：自动退出Edit/FrameworkScene，非编译/非更新，无空引用；一条预期Ember重载退出警告、两条MCP警告，不称零警告。
- [磁盘核对](evidence/s6-0216-after-files-20261024.json)：13个可读取保存文件hash一致，.writer.lock在运行时拒绝读取（独占所有权），退出后可FileShare.None独占打开。初始记录中的锁hash为null，未将它纳入内容一致性统计。
- 旧0.21.5失败证据保留于S6-lifecycle-diagnostics-20261024.md及其链接，不用本次通过覆盖。

重新进入正常FrameworkScene Play的结果待本轮实测追加。

## 范围限制与剩余门槛

本轮只证明无进行中IO、旗面已打开且有未保存产品修改时的重载退出。未证明正在写盘/转场/复生中的全部异步所有权已适配。新版包明确说明PlayerData.StopAsync需要主线程续体，不能同步等待，也不能直接传入RegisterBackgroundOwner。当前模板存储仍没有独立后台终止/同步中止公开接口；没有修改通用模板存储或用私有字段绕过。该项需要继续明确存储所有权契约并针对进行中IO单独消费验证，不能把空闲锁释放结果扩大为全覆盖。S6正常退出保存链、S7路线、S8构建均未完成。

## 再次启动结果
正常FrameworkScene Play已确认：IsInitialized=true、Lifetime=Ready、FSM=Main、FrameworkReady=true、PlayerData=Ready，Console error/warning=0，见 [重新进入记录](evidence/s6-0216-reentry-20261024.json)。没有自动继续或新开游戏，随后主动退出检查现场。82项保护核验一致，见 [保护证据](evidence/s6-0216-protected-20261024.json)。

