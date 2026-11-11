# S6 正常退出保存增量（2026-10-24）

## 当前接线

Ember 0.22.0，platformer-2d 0.11.3，Unity 6000.5.4f1。沿用前轮异步停止与真实编译重载证据，不重复测试。结尾已取得用户授权代理交互验收，见 S6-ending-manual-20261024.md；旧文档的“结尾人工待完成”不能覆盖后续记录。

新增 WindwardQuit 产品 partial：Application.wantsToQuit 只处理正常应用退出，首次请求先拒绝退出并进入 RequestQuitAsync。活动玩法沿用现有检查点冻结候选、玩家暂停和保存重试事务；保存成功后才调用正式 GameLauncher.Quit。失败保持框架 Ready、角色及旧存档，取消恢复原阶段。重复请求不重复提交。没有新增 Quit 键、菜单 Prefab 或关闭编辑器的代码。

已有完成且已保存的结尾、无活动轮次的菜单可直接进入框架 Quit；未完成的结尾保存或进行中的转场/重开拒绝另起退出事务，沿用当前事务的重试/取消。操作系统强制终止、强制退出 Play 和脚本重载不走自动保存；它们不享有正常退出的保存保证。

WindwardRunCommands 新增退出意图，返回菜单行为默认参数保持不变；EUIWindwardRunDialogPage 仅修改用户逻辑，复用真实生成字段 Confirm/Cancel/ConfirmLabel/CancelLabel/Message，显示“重试保存并退出／取消退出”。没有编辑 Binding、Prefab、布局或重复创建页面。

## 编译

显式 refresh_unity compile=request，观察到 compiling。第 3 次重连登记但工具未就绪，第 4 次确认新 Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 与 RequestQuitAsync 已加载，Edit、非编译/非更新。无编译错误，保留两条 MCP WebSocket 连接警告，不描述为零警告。随后仅启动一次现有 LaunchManual 准备隔离序章。

## 增量结果

[退出专项记录](evidence/s6-normal-quit-delta-20261024.txt)通过；[失败/取消探针](evidence/s6-normal-quit-probe-20261024.cs.txt)和[实际 EUI 重试探针](evidence/s6-normal-quit-retry-probe-20261024.cs.txt)保留。

- 文件占用导致真实索引替换失败：没有退出 Play，原角色、原索引字节保持。
- 既有正式 EUI 显示退出专用按钮文案；重复退出请求拒绝，取消恢复原计时阶段、清除待退出并保持框架 Ready。
- 再次制造失败作为重试前置，解除占用后调用真实重试按钮 onClick：成功保存计数只增加 1，随后 Lifetime=Stopped、Play=False。
- [新服务恢复](evidence/s6-normal-quit-restored-20261024.json)：退出后重新取得同一目录，读取合法同轮次的 prologue 检查点。没有自动开始下一轮或删除存档。
- [保护核验](evidence/s6-normal-quit-protected-20261024.json)：82/82 一致。使用独立 Library/WindwardS4/20261024-210200-ef41ce，未访问正式用户存档。

## 现场与剩余门槛

最终退出 Play 回到 Edit/FrameworkScene，runInBackground=false。本轮实现及验证的是产品退出入口到框架编辑器 Quit 分支，没有使用 Application.Quit 关闭当前 Unity 编辑器。

尚待：正常退出新文案/交互的人工签收（自动按钮交互结果不能冒充用户确认）；Windows 构建中的窗口关闭 wantsToQuit 事件、进程退出和重新启动续玩由 S8 验证。没有运行 Windows 构建、S7 全路线或完整 A01—A19，手柄继续暂缓。S6 不无条件整体签收；下一步可准备本新增退出人工入口，并按现有门槛接续 S7。没有 Git 提交、推送、升级、部署或框架修改。


## 后续签收（2026-10-24）

正常退出新增交互已获用户人工全部通过，现场可释放，前述人工待办已关闭。Windows 实际退出／重启边界保持不变；见 [人工签收](S6-normal-quit-manual-20261024.md)和 [S6 收束与 S7 接续](../archive/stages/S6-closeout-and-S7-handoff-20261024.md)。
