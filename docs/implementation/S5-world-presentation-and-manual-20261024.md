# S5 世界拾取表现与人工入口

> 2026-10-24 最新结果：首平台移动跳跃、贴纸漂浮/拾取及旗面编辑已获用户人工签收，现场已释放。见 [S5 签收与剩余门槛](../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)。下文未签收/未修复与旧版本均属历史记录；只读结尾旗面视图仍待完成，手柄暂缓，不将 S5 全阶段无条件标为完成。

接续 [旗面表现和森林装配](S5-presentation-and-forest-20261024.md)。本轮只补世界拾取表现及人工诊断导航，不重跑未受影响业务链。S4 已签收，S5 人工结果仍待用户确认。

## 原版依据

Mountain 只读：`temp-collection.prefab` → `temp-collection.controller` → `Sticker-idle.anim`，实际使用 `Art/collection/export.png`，不是 Prefab 静态首帧 `sticker-idle.png`。36 个时间关键帧（35 个唯一 Sprite），0–1.1666666 秒，循环终点 1.1833333 秒。只驱动 Sprite，无 Transform 曲线；漂浮绘在图中，触发器不随之移动。

`StickerCollect` 成功收集后在世界原点生成 `shine_0.prefab`；`pick.anim` 使用 `shine.png` 十帧，间隔约 1/15 秒，末帧从 0.6 秒保持到 1 秒，1 秒关闭 Renderer 并调用 `AnimDestroy.DestroyThis`。音频 `se_maoudamashii_system48.mp3`，音量 0.7、非循环、二维。新实现由 Ember `PlayOwnedSFX` 持有并在原销毁时点释放，不添改旗面编辑音效。

[解析计划](../../Migration/Mountain/s5-world-presentation-plan.json) 按旧内部 Sprite ID 解析实际名称和时间，新图集保留原切片、PPU=10 与像素过滤。此处映射完整，与上一批角色 putdown/pickup 缺旧 ID 映射的限制不同。

## 实施边界

世界表现组件只替换未收集图片；原身份、坐标、2×2 碰撞器、背包与单槽提交规则不变。消散仅由成功的新提交触发一次，恢复存档、重复接触和保存重试不补播。子特效随场景销毁，停用时释放音频。11 个实例复用现有正式序章／森林拾取物，不新增拾取点、玩家候选或 EUI 页面。

修改前备份：`Library/WindwardS5/20261024-before-world-presentation`。首次专项编译失败 CS7036（ContinueAsync 缺 target 参数）保存在 [失败记录](evidence/s5-world-compile-first-failure-20261024.txt)，已修正为传入本关；后续编译和运行结果须见执行记录。

## 人工步骤

入口 `Windward > Acceptance > S5 Keyboard Manual`，使用独立存档，不污染正常存档。此窗口是诊断导航，不能当作原路线连续通关证据。

1. “到未收集贴纸附近”：观察原通用贴纸漂浮，碰撞范围不漂移。
2. “接触未收集贴纸”：观察一次闪光消散与拾取声；拾取物隐藏，等待自动保存。森林按钮可导航到其他未收集点，避免重置已收集成果。
3. 序章中“回序章安全台”，点击 Game，落稳后按 E。检查放下动作、旗面展开、背包和光标顺序，选择／放置已有贴纸；E 或无预览时 Esc 收起并恢复控制。检查姿态、脚底、节奏及 BGM 持续，编辑自身原本没有独立拿放音效。

人工结果待用户明确确认，交付后保留 Play，禁止继续改动触发编译的资源。S7 全分支／十一点物理路线、手柄、S8 构建均未覆盖。

## 执行记录

- 实际 Ember 0.21.4、platformer-2d 0.11.1、模板封存 hash 22dd884949be5e2697a2606d5da00c46、Unity 6000.5.4f1；没有升级或部署。
- 修复后的主动编译于 2026-10-24 00:58:21 +08:00 完成，0 错误，程序集 MVID `bfb499e5-40db-486d-8c24-605ff487aa41`；非编译／非更新、Console 错误和警告 0。第 2 次有界重连恢复。
- `WireExisting` 已执行一次，11 个原实例全部接线。资产刷新完成。[场景保护差异](evidence/s5-world-scene-preservation-20261024.json)：序章增加 1 个、森林增加 10 个表现组件；仅对应 GameObject 组件列表和 SpriteRenderer 改变，无删除，Transform、Collider、拾取目录等不变。
- [82 项保护核对](evidence/s5-world-protected-20261024.json) 全一致。
- 专项 `LaunchWorldSticker` 已启动一次，报告目标 `evidence/s5-world-presentation-20261024-010240-103b0f.json`。**PASSED，11 项，errors=[]**。完整循环采样到 33 张不同 Sprite，真实 OnTriggerStay 接触提交；特效帧推进、1 秒结束、重复接触与保存重试不补播、退出继续后隐藏均通过。不是十一个点的路线验证或新 Play 恢复专项。启动 Play 时第 2 次有界重连恢复，未重复启动。

- 人工入口已打开，日志 [s5-manual-20261024-010725-613225.tsv](evidence/s5-manual-20261024-010725-613225.tsv)。01:10:57 +08:00 报告 `READY prologue; visual/audio verdict pending user`；最终查询 Play=true、ManualBusy=false、非编译／非更新，Console 错误和警告 0。人工启动第 2 次重连恢复。现场保留在序章入口，未替用户收集或给出人工结论。
- 开人工入口前已经取得主动编译完成事件、新程序集和 Console 证据，之后只做场景表现接线与纯文档记录，没有继续修改会触发编译的资源。首次编译错误保留，专项运行一次通过；S3/S4、上批 26 项事务和 37 项森林业务链均未重跑。
- [本批资产哈希](evidence/s5-world-assets-20261024.json) 包含两张原版图集及拾取音频。旧贴纸小图仍保留，目录定义和存档身份未替换。
- 下一步等待用户对世界漂浮／消散听感、旗面拿放姿态与编辑流程的人工结果；收到结果并释放现场后再核对 S5 剩余门槛。未将 S5 标为整体通过。

## 人工反馈：E 无响应、帧率与跳跃异常（2026-10-24）

用户报告：按 E 无响应；游戏约 30 FPS 波动；移动时跳跃约 80% 无法起跳，感觉粘脚。此为待修复的真实人工失败，前述 11 项自动化通过不能替代实体键盘与整体运行状态验收。

已读人工 TSV：01:20:17 和 01:20:23 使用了回序章安全台导航，随后切森林再回序章。因此不能未经现场确认就归因于没有进入安全区。静态 E 绑定仍为 `<Keyboard>/e`，默认通道启用。当前 MCP HTTP 服务不可达，尚未取得当前帧率目标、VSync、角色落地／交互锁／输入计数与拒绝原因，不能定性为低帧率或参数问题。本轮尚未修改代码、资源或退出 Play。

恢复连接后优先：读取实际现场并记录物理按键到输入计数、跳跃请求、落地与交互锁的链路；区分 E 未收到与编辑门槛拒绝；测量目标帧率、实际帧耗时与编辑器焦点。不靠修改已认可 PlayerFeel、全局重力、惯性或跳跃参数掩盖故障。

### 本轮诊断进展

MCP 首次 HTTP 不可达后第 7 次重连恢复，实际已退出 Play（不是本轮退出）。读到 Application.targetFrameRate=30、VSync=0；这是当前约 30 FPS 的明确限帧设置，但不等于已经解释跳跃／E 异常。存在原生键盘 id=1 和非原生键盘 id=44，均无按住按键，未擅自移除来源未完全确认的设备。

将本次诊断目标帧率设为 120，使用新的隔离人工入口 `s5-manual-20261024-012847-f7a667`；旧人工存档与记录保留。没有修改代码／场景／玩家参数，无需本轮脚本重编译。新 Play 域重载第 2 次重连恢复。

实际就绪样本：position=(-18.25,-6.36)、region=Safe、ground=true、canEdit=true、OpenAttempts=0、LastError=null、InteractionLock=false。Jump、Direction、Edit 的动作控件均含原生键盘 id=1。targetFrameRate=120，单帧 unscaledDeltaTime=0.009369699；此单样本不代表持续稳定 120 FPS。

开启 120 秒只读输入观测：[s5-native-input-20261024-0133.tsv](evidence/s5-native-input-20261024-0133.tsv)，记录原生 Space/E 状态、JumpPressVersion、OpenAttempts、角色状态、ground、lock、region 和焦点。用户确认松开移动键后正常停下。当前尚无新的复现按键数据，E／跳跃故障未宣布修复，等待用户在新现场复测。

### 用户复测：E 已正常，跳跃仍丢失

用户明确反馈 E 正常、跳跃仍丢失，故只记录 E 恢复，不将跳跃标为修复。前次 120 秒输入记录在用户操作前结束，仅空闲样本，平均 104.5655 FPS，不覆盖跳跃负载。新读取：角色 (-13.07,-6.36)、idle、ground=true、lock=false、edit=Closed、OpenAttempts=2、JumpPressVersion=0；仍需区分实际按键和输入捕获。

已在保持 Play、不改项目代码的情况下开启 600 秒只读状态变化记录 `evidence/s5-jump-native-20261024-0141.tsv`，跟踪真实键盘 Space/A/D、跳跃计数／held／requested、CanJump、角色状态、落地、交互锁、gameplay 可用性。请用户原地三跳／移动三跳并确认所用键。当前记录未收到新的按键，不能据此推断丢失环节。手感、物理与输入配置保持不变。

### 首个平台丢跳的证据更新

用户定位为第一个台子，怀疑进出 move 禁跳。`s5-jump-native-20261024-0141.tsv` 已捕获输入请求：press 4/8 在 move 且支撑有效时直接 jump；press 18/20/25 在 accelerate 且支撑有效时直接 jump。press 7/11/12/14/15 收到请求但 ground=false、CanJump=false，随后缓冲过期；其中 11/12/15 在 idle，不能解释为 move 禁跳。22/24 先失去支撑，恢复支撑后仍在缓冲内起跳。

PlayerGroundState 的父级 Jump 条件是 Context.CanStartJump；PlayerJumpWindow.Observe 使用 grounded && verticalSpeed <= 0 建立支撑。现有日志 v 仅两位小数、没有位置和 Sensors 原始判定，尚不足以判断是接触法线／台面几何还是极小正向速度。新增 300 秒只读 `s5-first-platform-support-20261024.tsv` 记录位置、完整精度刚体速度、Sensors.IsGrounded、JumpWindow 支撑和接触法线／间距。未修改手感、状态转换、碰撞器或模板通用实现。

原记录 nativeSpace/A/D 固定读取 id=1，但玩家输入计数实际推进，故这些原生键字段不能代表全部设备输入；本轮仅用角色公开请求计数与状态作结论，不称为实体按键丢失证据。

### 根因已定位，待通用契约修复

见 [首个平台支撑契约维护接续](S5-ground-support-framework-handoff-20261024.md)。已通过真实原台面受控运动确认：Sensors=true，微小正向速度导致 JumpWindow 支撑误判。按既定边界交回框架／模板维护，未修改通用源码或已认可手感；S5 尚未修复／签收。保留无效前置探测与有效复现证据。

### 框架支撑修复后的人工复验入口（2026-10-24 11:32 +08:00）

接续 [审查增量结果](review-fixes-20261024.md)。本轮未改代码或导入资源；启动前经 MCP 确认 Edit / FrameworkScene、非编译/非更新，已加载上轮主动编译通过的 MVID `9a3a7a7c-514a-4b03-9297-127c486d148a`，Console 错误/警告 0。

通过既有 S5 Keyboard Manual 窗口和 `LaunchWorldSticker(true)` 启动一次独立人工现场；未运行自动验收。进入 Play 断连按正式 30 秒规则第 6 次重连恢复，未重复启动或操作其他 Unity 实例。

[本轮人工日志](evidence/s5-manual-20261024-112648-9c8c1e.tsv) 于 11:32:26 记录 READY prologue。最终 MCP 查询 Play=true、ManualBusy=false、非编译/非更新、实际支撑=true、交互锁=false，角色位于序章安全台 (-18.25,-6.360024)，目标帧率 120、captureDeltaTime=0，Console 错误/警告 0。目标帧率不代表实测稳定帧率。现场保留，不继续修改触发编译的资源。

复验顺序：点击 Game，从序章入口向右到原首个平台，落稳后检查原地跳和移动中空格起跳；再用人工窗口导航观察未收集贴纸漂浮、接触后的闪光与拾取声；回序章安全台落稳后按 E，检查放下、展开、选择/放置、收起和再次打开。导航不代表连续路线验收，人工结论仍待用户确认。
