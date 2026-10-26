# 进行中异步所有权的实际编译重载增量

日期：2026-10-24。沿用 Ember 0.22.0 / platformer-2d 0.11.3 / Unity 6000.5.4f1。开始为 Edit/FrameworkScene；Game MVID `34babd49-3822-450a-aa13-51bcb4899552` 与上轮已验证版本一致，Console 无错误/警告。本轮未改生产代码、资产、PackageCache，未升级部署或提交推送。

## 本轮方式

只使用已有 Boot 准备新的隔离序章现场，没有启动既有通过套件。通过 MCP execute_code 执行 [保留的探针](evidence/s6-0220-actual-reload-probe-20261024.cs.txt)：

- 用公开 CoverAsync 取得正式默认 Loading 的原 EUICurtainSession，确认 Covered。
- 使用公开 SceneCoordinator.WrapTransitionAsync 保留原 Loading 适配，在底层 operation 前加入仅本次会话有效的取消屏障。发起 Windward 正式森林 EnterAsync，确认任务未完成、FSM 转场进行中。不是修改关卡资源，也不是覆盖私有字段。
- 调用正式模板公开测试夹具 ArmReloadEvidence，分别布置提交前阻塞 IO 和提交后尚未向控制线程发布结果的独立存储服务；两者通过 RegisterStopOwner 接入同一真实 Lifetime。夹具使用临时目录，不触碰玩家存档。这里证明模板存储参与真实编译停止，不称 Windward 的所有保存 UI 分支均覆盖。
- 通过 MCP 明确请求一次 CompilationPipeline.RequestScriptCompilation；没有直接调用 ShutdownFrameworkAsync 或 RequestScriptReload 来冒充编译路径。

## 旧域实际事件

详见 [主事件记录](evidence/s6-0220-actual-reload-20261024-2010.txt)，时间为 UTC：

1. 12:10:15：Loading=Covered，转场 pending=True、FSM=True。
2. 12:10:17：两个保存夹具挂接完成，提交编译请求。
3. 12:10:22：compilationStarted，Lifetime=Stopping，StopReason=ScriptReload。
4. 12:10:24：产品观察 pass=True，原 Loading 句柄=Released，Flow 返回 false；原场景仍加载、目标未加载，产品索引字节不变，成功计数和错误状态无迟到发布，Active 已释放。
5. 12:10:28：compilationFinished 时 Lifetime=Stopped；beforeAssemblyReload 时 ownersCompleted=True、原句柄仍 Released。

观察中后续 StopTransitionsAsync 返回 null（日志 transition=none），不能把它称为取得了 Cancelled 枚举。此前明确捕获了进行中的 Flow 任务及 FSM 状态，停止后该任务返回 false；主结论依赖这些记录和真正编译事件，不依赖 null 推断。

## 保存与释放

- [提交前夹具](evidence/s6-0220-actual-reload-20261024-2010-storage-before.txt)：停止后 IO 仍阻塞时目录锁保留；放行后结果 Cancelled，所有权释放并重新取得目录。初始、停止、最终索引 SHA256 均为 `B12D190E23E357D91BE4567D2C50FDAC470699671C9A5BC91E6C0F66406BD30B`。
- [提交后夹具](evidence/s6-0220-actual-reload-20261024-2010-storage-after.txt)：结果仍为 Committed，目录释放并重新取得；索引 SHA256 始终为 `71A4EC85532D951DBB169F808840618FF02F7CA55208863D70B6C24B5AC2E962`。
- Loading 释放依据是同一公开句柄从 Covered 到 Released，并在域重载前再次记录，不再用 EUIManager.IsValid 判定。此路径不等待业务 Update 驱动揭幕。
- [82 项保护](evidence/s6-0220-actual-reload-protected-20261024.json)全部一致。此前失败、初始化超时与不充分的单例观察均保留，没有覆盖。

## 验证边界

覆盖真实编译停止、存储提交边界与转场加载前等待、原 Loading 句柄释放。未覆盖加载原生 AsyncOperation 中、提交后的旧场景卸载中、全部返回/重开/结尾分支，也未新增 IO 故障或超时重测。未将编译路径结果推广到直接强制域重载或强制退出 Play 的同步兜底。S6 整体、S7 路线与 S8 构建仍按原门槛推进。

## 新域确认

编译重载后第 2 次重连恢复。[新域状态](evidence/s6-0220-actual-reload-after-20261024.json)确认自动退出 Play、Edit/FrameworkScene、非编译/非更新、无活动 Lifetime；[最终 Console](evidence/s6-0220-actual-reload-console-20261024.json)错误和警告均为 0。没有源代码变更，因此 MVID 保持一致，本轮编译完成由明确的 compilationStarted/compilationFinished/beforeAssemblyReload 事件链证明。收尾恢复 runInBackground=false。

本次限定增量通过。没有重跑此前 3 项存储测试、2 项场景会话测试或正常停止探针；只运行了新增的真实编译重载组合取证。
