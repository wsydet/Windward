# 后续框架修复提示词：窗口标题周期刷新

> 2026-11-13接续：本提示词对应实现已发布为0.25.5并接入Windward；[消费复测](post-title-upgrade/README.md)已记录结果与限制。下文保留为历史启动文本，不重复执行已完成的框架修复。

复制正文到 `C:\Users\wuyu\My\ember-unity-framework` 的对话。用户已明确由框架对话修改、消费端随后更新；本提示词不授权提交、推送、发布或消费升级。

---

请接续 Windward 编辑器性能问题，实施第二批框架 Editor 修复：消除窗口标题周期刷新同步 Git 查询导致的长停顿。先读当前 AGENTS.md、CLAUDE.md 和实际适用规范，核对当前仓库差异及 Unity 实例，保护已有修改。复用本地工程，不自动创建 worktree、子代理或新对话。

首批身份／扩展缓存已发布为 Ember 0.25.4，Windward 已实际更新并按独立授权完成内容 hash 重绑定。两种正式入口、项目中心开／关的四项复测均为 3840×2160、Unity 前台、timeScale=1、无 VSync／限帧，每项约12秒未录制加12秒CPU采样，超过1200个CPU帧。首批 Trial Tick p95 已降至约0.17ms，条件菜单最大约0.35ms，原逐帧热点已经消除。不要重写首批方案或削弱门禁。

但四项样本都仍记录到约每5秒一次的长停顿；回查旧0.25.3样本也有121—126ms标题刷新，因此这是本轮新定位的既有热点，不是已经证实的0.25.4回归：

- `EditorApplication.update: Ember.Basic.Editor.EditorMainWindowTitle.RefreshTitlePeriodically` 每次约148.95—170.79ms；四项分别命中2、2、2、3个长样本。
- 对应最慢整帧约165—188ms。`EditorApplication.BuildMainWindowTitle` 的约74—88ms是嵌套样本，不能与外层相加。
- 原始证据目录：`C:\Users\wuyu\My\Windward\docs\design\planning\editor-performance-20261113\post-upgrade`。必读 `README.md`、`baseline-summary.json`、`title-refresh-hotspot.json`、`slowest-frame-diagnostics.json`；四份 `ordinary-closed.json`／`ordinary-open.json`／`trial-closed.json`／`trial-open.json` 可重查完整记录。无长MCP命令污染这些采样。GPU数据缺失，不把结果解释为GPU瓶颈。

已只读核对消费包的 `Basic/Editor/EditorMainWindowTitle.cs`：RefreshIntervalSeconds=5；ApplyTitle 首先 BuildCurrentTitle，然后反射触发 Unity UpdateMainWindowTitle，其 descriptor 回调又 BuildCurrentTitle。每次 Build 都 GetGitBranch，主线程启动 `git branch --show-current`，同步 `StandardOutput.ReadToEnd()`，随后才 `WaitForExit(2000)`；后置 Wait 不能为前面的 ReadToEnd 提供有效超时。GetCurrentTemplateId 同样每次读取身份记录。请以框架当前源码重新核对行号与是否已有等价修复。

实现要求：

1. 主线程的周期刷新与 Unity 标题 descriptor 回调只读取快照，不启动 Git 进程或同步等待输出；同一次刷新只构建一次标题，不在正常内部回调路径与原生 fallback 路径重复查询。
2. 分支查询可做受控后台缓存／合并请求，保持单次在途请求与真实超时、stdout/stderr排空、进程及资源释放。失败时保留可诊断的降级显示，不刷屏、不留下进程或忙循环。不能简单删除标题功能或解绑所有更新回调。
3. 正确覆盖当前工程根、Git根、子目录工程、worktree `.git` 文件、detached HEAD、无Git／查询失败、分支切换、项目切换、域重载及退出。迟到后台结果不得更新另一工程或已释放的编辑器会话。
4. 保留项目名／子路径／分支／当前模板／构建目标／Git根目录格式及既有手动刷新、Play、项目变化和内部API失败时的原生fallback。模板显示仍区分正式 embedded 编辑身份与 consumer 活动部署身份；不能把显示缓存当资格门禁。
5. 核对 Basic.Editor 与 Core.Editor 的实际程序集依赖方向，复用适当层已有设施；不要引入反向依赖。先解决已命中的标题同步阻塞，不混入 Windward Runtime 或房间驻留优化。
6. 为重复回调不重复查询、后台单次在途、失败／超时、迟到代次和以上身份边界增加直接相关的少量测试。明确过滤范围，只跑相关增量；全量／长测另取授权。代码每批后主动经对应框架 Unity MCP 请求编译，确认本轮编译／域重载完成并已加载新代码，再读Console和测试；断线按实际包规范有界恢复，不用BatchMode、dotnet或Editor.log替代。

另外，Windward 普通入口打开项目中心时仍有一个46.74ms窗口重绘样本，其中GC.Collect约21.76ms。它与标题刷新是不同问题，完整证据见同目录原始CPU记录。可以在本任务记录为残余GUI／分配问题；只有进一步定向证据足够时才纳入独立实现，不能把inclusive重绘与GC耗时相加或借此扩大重构。

完成后交付实际差异、编译和定向测试证据，以及周期主线程刷新不再出现同步Git长任务的证据。回写／链接到 Windward 原性能任务回执，给出消费接续说明。未获授权不提交／推送／发布，不修改模板快照／hash，不升级Windward、不改其PackageCache／manifest／lock或复制产品侧补丁。正式新版本发布后，消费端经Ember/UPM Manager接入；若扩展内容hash有变化，先展示预览并独立授权绑定，再按同一有限范围复测。整体性能问题继续保持未完全关闭。
