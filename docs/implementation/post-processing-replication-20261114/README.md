# 三章后处理实施回执

> **已按用户决定收束截断 · 2026-11-14**：三套正式 Profile 已采用增强 Bloom，背景全部保持开启，三章新截图与 72 项定向检查已交付；用户明确本项可以收束，不再追加校准、截图或测试，不再以视觉待签收阻断本项。[最终参数、截图与收束决定](calibration-v2/README.md)。山顶 MoveWithCloud 左下/底部美术覆盖缺口保留为独立已知问题，本轮未修复、不作为本项后续必做；[反馈诊断](feedback-20261114/README.md)保留。隔离试玩已结束，回到 FrameworkScene 编辑模式。下方原始数值、编译和交接按首版历史证据读取。

日期：2026-11-14。采用[方案 A](../../design/planning/post-processing-replication-20261114/README.md)。**资源、三章接线、有限运行验证及后续增强泛光校准已完成，用户决定本项收束。** 当前 Linear / URP 17 复刻效果构成与章节观感，不宣称逐像素匹配 Mountain。

## 实际改动

- `Assets/GameResource/Windward/Rendering/PostProcessing/`：三套当前 API 创建的 Volume Profile；Textures 下两张原始 lensDirt PNG 及有效导入设置。没有同尺寸同内容候选，完整 Assets meta 扫描没有来源 GUID 冲突，采用来源纹理 GUID。[复制记录](texture-copy.json)
- `WindwardPostProcessingParticipant.cs`：Windward 专用 Host 参与者。Prepare 校验 Profile、真实 Ember Base 相机及 Default Volume mask，创建 **inactive / disabled** 的独立 Volume；Start 在正式提交时启用；Dispose 先同步禁用再回收。所有权由本次准备结果持有，不改 sharedProfile，不修改相机、全局 Volume 或管线状态。遇到仍启用的 priority≥100 Volume 时在激活前失败，不夺取其他所有者资源。
- PrologueHost、ForestHost、SummitHost：各新增一个组件和 Scope 引用，放在章节准备参与者之后、相机/玩家提交之前。每处最终仅新增 15 行接线。Unity 保存时额外写出的既有默认字段已剔除；原缓存、一跳加载和表现配置保持。
- `Editor/WindwardPostProcessingSetup.cs`：明确调用的一次性基线创建/单章接线工具；拒绝覆盖已有 Profile 或重复接线，不提供自动启动或升级入口。
- `WindwardPostProcessingValidation.cs`：仅 Editor 编译、显式调用的短验证驱动。通过现有隔离 authoring trial 和产品 API 工作，不进入 Player 构建，不改房间资产或正式存档。

FrameworkScene、PC/Mobile RPAsset、SampleSceneProfile、DefaultVolumeProfile、Renderer、TagManager、包、模板、玩家/房间/存档代码均未修改。菜单/结尾未新增章节滤镜。Content 不加 Volume。未启动 Mountain。

## 来源、继承和参数差异

[来源复核](source-recheck.json)包含设计 evidence 的全部来源和旧 Profile。实施前哈希全部一致。[最终资产审计](asset-audit.json)记录三套序列化参数、Host 与 35 项保护来源，保护来源全部不变；[起始状态](start-git-status.txt)和[结束状态](end-git-status.txt)保留原有大量修改，不执行 reset/clean/提交。

首次移植时所有源通用数值保持不变：Bloom threshold/intensity/scatter/clamp/tint/dirtIntensity、曝光、对比度、色相、饱和度、暗角颜色/强度/平滑度、序章/森林色差均按设计 evidence 原始浮点值赋值，没有机械 Gamma→Linear 二次颜色转换。后续用户授权的增强 Bloom 数值以页首最新回执为准。

|差异|采用值/理由|
|---|---|
|旧 Bloom skipIterations=2|当前实际渲染控制使用 Gaussian / Half / maxIterations=6，不进行 2→2 换算。当前 API 新建资产仍会序列化兼容字段 skipIterations=1；不是本轮复制的旧参数，也不作为当前生效控制。|
|colorFilter 原 override=false|显式 white、override=true，阻断样例/管线默认的颜色滤镜继承。|
|序章原无 Tonemapping|显式 mode=None、override=true，避免继承 Neutral。|
|山顶原无色差|显式 intensity=0、override=true。森林/山顶显式 Neutral。|
|非目标效果|18 个 active 组件的全部参数 override；景深 Off，动态模糊/颗粒/畸变/全屏耀斑等强度 0，其余调色项中性。active=false 不被当成清除下层。|

有限校准只比较森林 Rest 同构图、3840×2160 下 maxIterations=6 与 7。使用 Volume 自建的独立 Profile/组件副本，试验结束释放副本，共享资产未变。7 层相对 6 层改变约 1.98% 像素，平均每 RGB 通道差约 0.0086/255；未见足以支持增加层数的观感收益，本版保留 6 层候选。此结果只适用于该分辨率与构图，不是旧版半径的精确换算，也不是性能测量。[比较数据](ui-111848/image-comparison.json) · [6 层](ui-111848/forest-baseline-max6.png) · [7 层](ui-111848/forest-candidate-max7.png)

没有可靠旧版 Game 运行截图。项目内 MountainRooms 的 97 图明确为静态复原，未用它们冒充后处理运行参照。本轮不为追求未经用户确认的颜色去调整曝光、强度或素材。最终美术观感仍由用户签收；若需要旧工程运行补采，先另行说明实际所需范围。

## 有限验证及证据

实际环境：Unity 6000.5.4f1，Ember 0.25.5，URP 17.5.0，PC / Linear，3840×2160 Game 输出。仅 Windward 实例 `14c64878d656e2e5`。每轮先 MCP 主动编译并核对加载的新程序集及域重载，再读 Console，之后才启动必要 Play。最后代码/Host 导入的[编译证据](final-compile.json)：Runtime MVID `40ccd33c-f7b3-4c17-9100-3c8e88cee5fb`，Editor MVID `777d50c6-f3be-4434-afdc-6d3193daeac1`；非编译、非更新、无 pending reload、scriptCompilationFailed=false，Console 0 错误/警告。

|范围|实际结果/证据|
|---|---|
|森林真实输出与默认继承|[forest-111023](forest-111023/report.json) 前 35 项检查通过。真实 Ember MainCamera 的 endCameraRendering 采样得到 Bloom=.45、threshold=.72、dirt=lensDirt8、曝光=.59、暗角=.38、Neutral、色差=.03；关闭章节后回落至原样例 Bloom=.25。开/关实际画面改变 5,955,063 / 8,294,400 像素。|
|UI 隔离|同轮临时 Overlay 四色色块在开/关时分别保持精确白/红/绿/蓝。色块在 finally 中销毁，不属于产品 UI。[开](forest-111023/forest-on-ui-swatches.png) · [关](forest-111023/forest-off-ui-swatches.png)|
|准备、取消、失败、迟到释放|用独立 SceneScope 准备候选，确认禁用；取消后不能 Start，释放不改变正式森林；与当前滤镜竞争的 Start 在启用前失败；旧结果重复 Dispose 不销毁新候选。同轮记录。|
|邻房|森林正式入口实际加载起房及一跳邻房，Content 中无额外 Volume、同章只存在一个启用的章节 Volume。未改一跳契约，也未走房间解法。|
|死亡恢复|通过公开 Health 输入使真实死亡状态/产品 handler 执行；死亡/Loading/原位恢复 109 个实际渲染帧中保持同一个森林 Volume 和 Bloom=.45，无样例闪回。[覆盖态](forest-111023/forest-death-covered.png) · [恢复](forest-111023/forest-recovered.png)|
|旗面、设置、返回|[ui-111848](ui-111848/report.json) 10 项全部通过：使用现有 Rest 安全区入口，实际打开/关闭旗面编辑页；设置状态暂停实际玩家，Pop 后恢复；滤镜持有不变；产品保存返回成功，Volume 无残留并恢复样例 Bloom=.25。Console/采样无错误。[旗面](ui-111848/forest-flag-on.png) · [设置](ui-111848/forest-settings-paused.png)|
|三章与换章|[three-113300](three-113300/report.json) 29 项所选渲染/释放检查通过。现有 TransferExitAsync 执行序章→森林→山顶；每章唯一启用，旧对象释放；序章 None、山顶色差 0 均进入真实 stack；山顶保存返回成功且恢复原默认。截图显式等待 EntryLoadingHeld=false、没有活动过渡块并再等稳定帧。[序章](three-113300/prologue-baseline.png) · [森林](three-113300/forest-baseline.png) · [山顶](three-113300/summit-baseline.png)|

旗面开/关整图的变化包含其后方世界及尚在呈现的界面几何，不能用整图差值声称旗面每个像素完全相同；隔离的确定性颜色依据是四色色块。旗面操作、设置页和 Loading 覆盖均有真实截图，未改任何 UI 颜色/透明度/遮幕逻辑。

### 保留的失败及诊断

- [forest-110717](forest-110717/report.json)：首轮取证代码错误，使用 C# `?.name` 访问 Unity fake-null 纹理，回调异常造成画面未更新、开关截图一致；已修正 Unity null 判断，产品代码未因此变更。失败和原图保留。
- [forest-111023](forest-111023/report.json)：渲染、继承、UI 色块、候选清理、死亡等前 35 项通过；末项旗面被挑战区资格正确拒绝，整轮仍保留 failed。没有把此 report 改成整体 passed；后续只补 UI 剩余范围。
- [ui-111430](ui-111430/report.json)：取证临时暂停整个 Player 导致旗面按原有 Eligible 规则自动关闭；取证方式改为使用旗面自身交互锁，[ui-111848](ui-111848/report.json)补验通过。
- [three-112211](three-112211/report.json)：首版两帧后截图没有等待独立 Loading 揭幕，因此最终代表图采用后续 three-113300，不以请求 Completion 代替揭幕完成。
- 三章报告中的章际调用标签保留 `检查点不属于冻结房图；禁止猜测保存位置` 的内部 SaveAsync 诊断；该诊断不写 Console，章节切换返回 true。原 `CheckpointOwner` 规则不识别章节 `.entry` 身份，源文件哈希未变；在真实检查点触发后可恢复成功保存。[序章稳定后记录](settled-entry-save.json)为 LastSaveSucceeded=true / LastError=null，最终山顶保存返回也成功。这不是本轮新增后处理逻辑的保存写入，不在此修改、隐藏或代签存档全流程；今后若用户反馈入口保存问题应单独处理。
- 两次 Play 域重载查询出现 no_unity_session，各按正式规则等待 30 秒并在第 1 次重试恢复；无待触发编译，不重复启动。其他编译/Play 等待均恢复，未耗尽重连，也未使用外部编译替代 MCP。

验证驱动使用 `Library/PlayerFormalAcceptance/<独立ID>`；正式存档、原试玩成果和原目录保持。各 report 有精确 storage 路径。失败后先停止自己创建的隔离 trial、在编辑模式修正/主动编译，未在损坏 Play 中热修。

## 未覆盖、人工交接与回退

未执行全图通关、暂缓房间解法、存档/全部失败时序回归、Mobile/WebGL/Windows 运行包验收、GPU/长期性能测量、构建、依赖升级、模板部署、提交、推送或发布。未运行老项目，无法宣称老 Gamma 与当前 Linear 的严格视觉等价。每章一张代表图不代表每个房间都已人工签收。

交接选择现有森林 Rest 相邻入口的隔离 Play，便于看森林观感、按 E 查看旗面和打开设置；不创建新的产品验收 UI。2026-11-14 11:38（上海）观察到 Safe / Playing、玩家约 (218,104.39)、三份一跳内容、ForestPostProcess 唯一启用、Bloom=.45、真实 Base 后处理开 / Overlay 关、Loading 未持有、无验证驱动、LastSaveSucceeded=true / LastError=null。状态见[manual-handoff.json](manual-handoff.json)，画面见[manual-forest-rest.png](manual-forest-rest.png)。[人工入口前核验](manual-preflight.json)确认最后已加载程序集与最后编译证据一致，FrameworkScene 无未保存改动，无待编译/更新，Console 0 错误/警告；启动后再次 Console 0 错误/警告。交接之后只补文档证据，不再修改代码或需要导入的资源。

回退只移除三处 Host 新参与者组件和 Scope 引用，可恢复原样例后处理。再确认无引用才移除本次新增脚本、Profile、纹理；不碰任何同期改动、不做 Git reset/clean。没有存档 schema 变化或数据迁移。
