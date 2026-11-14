# Ember 0.25.4 消费接入与有限复测

2026-11-13。接续用户“项目已经更新新版框架，继续”，在 Windward 对应 Unity MCP 上执行。**0.25.4 接入与本轮有限复测已完成：原资格查询持续热点已消除；窗口标题每5秒同步Git查询仍导致约149—171ms停顿，整体性能问题继续开放。** 后续使用[标题刷新修复提示词](../framework-title-refresh-prompt.md)，保持由框架对话实现、消费端更新的分工。

## 接入与授权

实际 manifest、lock、UPM 运行信息均为 Ember 0.25.4，Git 提交 `c5a2fe90b45ea5343a66f086c2663d35c6f6eac6`，实际包路径 `Library/PackageCache/com.ember@aa6bf4cbaf1b`。仍为 Unity 6000.5.4f1、consumer 身份 platformer-2d 0.13.2。用户已自行升级，本轮没有改 manifest/lock、部署模板或修改 PackageCache。

升级后的旧 hash 使制作／试玩门禁安全拒绝。先通过项目中心使用的 `PreviewExtensionSkills(CreateConfiguration(old.enabled))` 生成[实际预览](binding-preview.json)，用户明确回复“确认，按预览保存并继续复测”。保存前重新核对旧配置、新目标和预览差异均未变化，再调用正式 `EmberExtensionProject.Save`。启用根仍为 authoring/trial；core、authoring、trial 三项内容 hash 更新，level.runtime 未变；恢复四项关卡模板技能发现副本及对应安装状态。预览 Errors=[]、NeedsBackupConfirmation=false。旧[配置](EmberExtensions.before.json)、[安装记录](ember-ai-skills.before.json)与前后技能目录清单保留。

[保存回执](binding-saved.json)：Resolve problems=0，core、level.runtime、level.authoring、level.trial 全部启用；未伪造资格或用内存配置替代正式启用态。

通过 Windward MCP 主动请求刷新／编译，记录 compilationFinished 为 `2026-11-13T06:06:17.787617Z`（上海 14:06:17），域重载后非编译／非更新、scriptCompilationFailed=false，运行程序集包含新版缓存类型和 BeginCheckBatch。Core Editor MVID 为 `86392999-7582-4d6e-8cf1-c47735f8a88e`；确定性编译保持同一 MVID，完成事件和重载后的状态共同证明本轮完成，不靠 MVID 改变推断。[请求](compile-request.json)、[加载证据](compile-loaded.json)、[Console](compile-console.json)。编译后的初始查询未响应，等待 30 秒后第 1 次正式恢复查询成功；未重放编译请求。

## 当前已完成的功能回归

普通入口通过新建隔离库、FrameworkScene→真实主菜单重新开始／确认按钮进入当前正式 PrologueChapter，trialActive=false。[功能回归](functional-ordinary.json)27 项断言通过、failure=null：

- 正式 Profile／一跳冻结图、初始当前房与检查点物理邻域闭包、镜头所有权。
- PrologueA↔PrologueB 各一次真实 portal 触发、Crossings 准确增量、邻域加载与镜头所有权、能力 Profile 保留。测试从接口附近通过既有 Motor API 受控安置，再由真实 Physics2D trigger 提交；不代表房内自然走法或通关验收。
- 公共 RequestEnvironmentalDeath 请求进入真实生命 FSM，一次死亡计数、原位恢复、宿主与检查点保持、镜头所有权恢复；不代表实际陷阱接触覆盖。
- schema4 实际隔离保存，正常保存返回菜单、内容与玩家会话释放；点击实际主菜单 Continue，从同一隔离库恢复同轮次、死亡数、检查点和位置，再次正常保存返回并释放。

隔离库存储于 `Library/PlayerFormalAcceptance/9b51709d8d2e41a1977aa7b8efcafb2b`。未读写用户正式存档。测试后通过框架 Shutdown 所有者退出普通 Play。

已启用态 6 类 API 各 20 次预热计时见[微基准](api-timing.json)：IsEnabled p95 约 0.0149ms，adapter IsAvailable p95 约 0.0177ms。整个区间 JsonReads=9、TemplateScans=1、ResolutionBuilds=1、ContentHashBuilds=4 均未增加。该证据说明重复资格查询复用缓存；不能把 API 耗时相加换算 FPS。

## 四条件性能复测

仍使用当前正式 PrologueChapter／Profile，入口、房间、位置与原基线一致，未调用旧 Ready 诊断预设。试玩 trialActive=true，使用隔离库 `Library/PlayerFormalAcceptance/8d8d48f50264485f9a0021b5dfdab96f`。Game 渲染3840×2160，targetFrameRate=-1、vSyncCount=0、timeScale=1，Deep Profile 关闭。每条件约12秒不录制，再约12秒用ProfilerDriver、profileEditor和CPU区域采样；没有在录制期间调用MCP。所有条件的所有观察点均记录Application.isFocused=true、内部focusedWindow=Game，CPU有效帧各1236—1403，补齐了此前前台和有效帧数不足。

|入口／项目中心|CPU帧数|整帧p95 ms|整帧p99 ms|未录制游戏帧计数率|录制时游戏帧计数率|
|---|---:|---:|---:|---:|---:|
|普通／关闭|1354|10.34|12.30|126.04|113.59|
|普通／打开|1236|15.95|19.12|119.10|103.33|
|正式试玩／关闭|1403|10.08|12.60|113.53|117.26|
|正式试玩／打开|1336|14.57|16.82|127.82|111.76|

数据是约12秒窗口内的帧计数率，不是长期稳定FPS保证。与原样本的[对照](comparison.json)保留旧试玩的混合／后台焦点限制，不据此签署严格FPS提升倍数。当前四条件窗口内达到60FPS工作目标，但仍有少量>50ms帧，不能以均值／p95掩盖周期停顿。没有GPU计时，不能据CPU样本认定GPU无问题。

直接相关结果：

- Trial Tick：关闭中心p50/p95/max为0.1190/0.1773/0.5038ms；打开中心0.1188/0.1682/0.3274ms，所有录制帧均无>1ms Tick。旧关闭中心p95为217.29ms，但旧焦点混合；比较支持热点消除，不用于精确比率。
- 条件菜单：四条件最大分别0.3467、0.1974、0.1879、0.2726ms。旧普通关闭中心单次427.60ms；新四条件均无菜单>1ms。
- 项目中心：普通打开p95约7.97ms、max46.74ms；试玩打开p95约7.20ms、max12.78ms。普通的46.74ms窗口Render/OnGUI链中有GC.Collect 21.76ms；这些为嵌套inclusive时间，不相加。仍保留GUI／分配尾帧问题。
- PlayerLoop四条件p95约2.53—2.88ms；未发现证据要求实施玩家碰撞层／房间驻留P2候选，本轮未改。

原始CPU记录：[普通关闭](ordinary-closed.json)、[普通打开](ordinary-open.json)、[试玩关闭](trial-closed.json)、[试玩打开](trial-open.json)。[统计](baseline-summary.json)由上级 `analyze-baseline.py post-upgrade` 生成，[对照脚本](compare.py)生成comparison.json。所有新记录的long_mcp_frames=[]，没有把MCP命令开销偷偷剔除后宣称改善。采样方式与原基线相同，仅额外保留新版MetadataCache marker；CPU JSON保留>=1ms与指定marker，未声称保存所有微小样本的完整调用树。

## 新定位的残余框架热点

[最慢帧分析](slowest-frame-diagnostics.json)、[周期命中](title-refresh-hotspot.json)显示，每个约12秒录制窗口都有2或3次 `EditorMainWindowTitle.RefreshTitlePeriodically` 长任务，149—171ms，整帧最大165—188ms。该方法是框架 Basic.Editor 的标题显示功能，静态周期5秒；在主线程启动git并ReadToEnd。ApplyTitle先BuildCurrentTitle，然后内部标题descriptor回调再BuildCurrentTitle，正常路径重复查询分支。ReadToEnd在WaitForExit(2000)之前，后置Wait不能限制前面的读取阻塞。

这是CPU直接采样与当前源码相互印证的残余瓶颈，不归因于项目物理／GPU／杀毒或硬件。[回查旧样本](title-preexisting-check.json)在0.25.3普通关闭中心数据中也找到126.32／121.26ms标题刷新，证明它不是本轮新引入的回归。嵌套BuildMainWindowTitle约74—88ms不与其外层刷新相加。没有为验证卸载标题回调、禁用安全门禁或改PackageCache；继续交给框架工程通过[后续提示词](../framework-title-refresh-prompt.md)修复。

## 试玩生命周期、恢复与最终现场

- [原试玩请求](trial-start.json)、[重试前](trial-before-retry.json)和[重试结果](trial-retry.json)：正式Start成功，实际能力资格与ExpectedAllowedAbilities一致；Retry新请求、新隔离库 `Library/PlayerFormalAcceptance/7c72f7f197074f51889ba6de9dd92f8d`，配置GUID/hash保持。对旧请求调用Stop不影响新会话，staleStopIgnored=true。
- 对新会话仅在内存中将已登记adapter的动态scope限制为false，保留其cleanup owner，检查下一次Tick失效路径。[请求](trial-invalidation-request.json)及[结果](trial-invalidation-result.json)证实Play在资格失效后退出，trial=false、cleaning=false、FrameworkScene、内容实例0，LastError=null。不是通过移除adapter或解绑Tick模拟成功。
- 退出后用原Register(adapter)接口恢复默认scope，确认adapterAvailable=true、扩展问题0；恢复原runInBackground和起始已打开的项目中心／UPM窗口。没有留下测试用禁用条件。
- [最终现场](final-state.json)：2026-11-13上海14:20:36，FrameworkScene无dirty，非Play／非试玩／非编译／非更新，cleaning=false、内容实例0；Profiler、ProfilerDriver、profileEditor、Deep Profile和CPU区域恢复起始false。最后[Console](final-console.json)0 error／0 warning，未清空Console。

本轮为诊断内存C#与文档／已授权配置、Skill发现写入，没有修改任何项目C#、程序集、关卡资源或模板。临时诊断曾遇到MainState命名空间、Unity 6.5 SceneHandle弃用隐式转换及Vector2 JSON循环引用问题，均在execute_code内存代码纠正；一次采样在玩家尚未就绪时被guard拒绝，等待原请求就绪后才启动，未重放Start。这些失败不计为项目编译错误或功能通过。

[保护输入前后](protected-inputs-after.json)确认manifest、lock和部署记录保持；唯一计划中的配置变化是获批的扩展hash。前后工作区清单与Skill清单保留供审阅。没有Git提交、推送、构建、发布或再次升级框架；未做全图、暂缓挑战、真实陷阱接触、异常保存、完整手柄或长期GPU／分配分析。方案B第一批消费复验已完成，**整体编辑器卡顿未关闭，下一步是标题周期刷新修复与后续消费复测。**
