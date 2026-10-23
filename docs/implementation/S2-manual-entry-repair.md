# S2 人工入口启动与停播排查

2026-10-19，Unity 6000.5.4f1 / Ember 0.20.1 / platformer-2d 0.6.0。还原优先，仅修改 Windward 自有编辑器人工验收入口，不改变玩法、输入绑定、模板、框架或 Mountain。

## 历史证据与结论边界

- 01:40:03—01:40:31（UTC+8）MCP 历史中人工状态为 Not started，Play=true，最后帧号为 1。
- 用户截图中 02:50:25—26 框架关闭；截取的 Editor.log 显示 MainScene 加载 Thread Wait Time=4252829ms，总计约 71 分钟，随后进入 OnApplicationQuit→ShutdownFramework 清理链。之后旧 InitState 异步续体请求 Main，被已停止状态机拒绝。
- 02:51:21 WebSocket 断开警告晚于关闭，不作为停播起因。进程身份与后续连续编辑器采样已核对，截图也确认当时不是运行中的白盒。
- 原人工入口没有设置 runInBackground，而自动套件有；等待 Main 仅 30 秒实时期限。长时间不推进帧时无法如期完成正式入场，恢复后也可能已经超过期限。此为可修复的人工入口可靠性缺陷，与日志停帧相符；不能把 Thread Wait 数字单独解释为磁盘加载耗时。
- 原 Wait 在 !isPlaying 和超时时都抛同名 TimeoutException，无法从历史错误判定是哪一种；观察器 catch 只写状态，不主动退出 Play。历史日志没有记录最初退出 Play 的调用者，**退出发起者仍未知**，不归咎用户，也不把修复观察器等同于已查明历史停播根因。

证据：[关闭日志节选](evidence/s2-manual-shutdown-log.txt)、[此前诊断](evidence/s2-manual-observer-status-20261019.txt)、[连续状态采样](evidence/s2-observer-live-diagnostic.tsv)。

## 已实施修复

`Assets/Game/Module/WindwardPlayer/Editor/WindwardXboxAcceptance.cs`：

1. 人工会话启动时暂时开启 Application.runInBackground，失败或退出恢复原值；不改项目设置、不修改 InputSystem 焦点策略，不注入按键。
2. 启动立即记录 Starting，提供清楚的 ManualStatus 公共别名，保留 XboxStatus 兼容旧查询。
3. 用会话代数阻止旧异步流程在新会话绑定观察器；退出 Play 时解除观察器、取消旧流程。等待中区分取消与真正超过 30 秒，退出不再冒充超时。
4. 为启动、Main 就绪、白盒就绪、失败和退出写独立带时间戳/帧号的生命周期记录，保留退出发起者未知的说明。

修改前备份 `.utmp/WindwardXboxAcceptance-before-lifecycle.cs`。原有被动键盘 TSV 格式、正式 Main→白盒路径、隔离开发库保持一致。

## 验证与未验证

Unity 编译结束后 Console 0 错误，ManualStatus 新接口实际可用。确认编辑器已停止后，由工具启动一次修正后的 Keyboard Manual，无需用户退出重进。03:06:37 启动（frame=1，原 background=false），03:06:39 Main 就绪，03:06:43 白盒就绪（frame=583）。后续真实读取 Play=true、frame=825、background=true，观察器识别 Keyboard (RawInput)、玩家 idle、造风/声音/旗跳均为 0。

生命周期：[本次启动记录](evidence/s2-manual-lifecycle-20261019-030637-309.txt)；键盘记录：[本次人工 TSV](evidence/s2-keyboard-manual-20261019-030643.tsv)。03:07:31 再查仍为 Play=true、frame=6807、background=true，已超过原先 30 秒等待期限且没有再次停止，见 [持续运行状态](evidence/s2-manual-entry-repair-live.txt)。

本轮不为验证退出分支而再次停止已就绪的用户现场；退出恢复与取消分支目前为代码检查，待自然退出时核对记录，不记为运行通过。用户尚未提交本次观感/听感结果，记录中的 idle 也不能替代人手操作通过。S2 未整体签收，Xbox 暂缓，未进入 S3。
