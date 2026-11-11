# 序章C能力入口纠正及编辑器低帧率（2026-11-09）

用户确认 C 此处应具有挥旗能力。此前自动测试及人工交接错误地选择 Single_Locked 派生预设，waveUnlocked=0、waveUses=0，实际 ArrivalUnlocked/WaveUnlocked 均为false。这些无F失败只说明锁定能力诊断结果，不能用于判断正常能力下长缺口不可达，更不能据此改布局。

已在同一人工 Play 内通过正式 SaveAsync → RequestReturnAsync → EnterAsync 切到已有 `ConnectionClosure20261031/Prologue/Trials/PrologueC/Single_Ready_Level.asset`。没有热改玩家资格、补发事件或修改场景/JSON。实际 WaveUnlocked=true、RemainingUses=1，键盘 J 挥旗，原 W 仍保留。该历史预设仍为 LegacyDiagnostic；正确能力下是否实际通关，等待用户人工测试，不伪报正式 Profile 或全路线通过。

## 帧率诊断

初次运行样本约14FPS：targetFrameRate=-1、vSyncCount=0、captureFramerate=0、timeScale=1；并非测试残留锁15FPS或慢速时间。

FrameTiming 初样本整帧68.8122ms，游戏主线程3.6164ms、渲染线程1.5526ms、GPU0.829952ms。单凭该样本无法将全部差额归因于后台等待，因此随后使用实际编辑器 CPU 时间线进一步确认。

`prologue-c-low-fps-profile-20261109.json` 包含6帧编辑器原始 CPU 样本：

- EmberLevelTrialSession.Tick 每帧约24.6–33.4ms，是主要持续开销。
- EmberSetupWindow 项目中心重绘在较慢帧约21.9–27.5ms；Scene/Game视图另有数毫秒重绘。
- 只读源码确认 Tick 在 Play 状态早退之前，每次检查扩展启用及适配器可用性；IsEnabled 进入完整 Resolve，包含配置/模板/扩展身份解析。应优化检查频率/缓存失效机制，而非关闭安全门禁。

首次仅调用运行时 Profiler 开关没有记录到编辑器帧，空结果不作为诊断证据；随后使用 ProfilerDriver 的编辑器采样获得上述有效样本。采样结束已关闭 Profiler，并还原 profileEditor/CPU区域设置。

已关闭 Ember 项目中心窗口以去掉其重绘，但持续帧率没有稳定恢复：关闭时约25.7FPS，随后后台样本约10FPS，整帧73.2ms。**低帧率尚未根治，不能声称关闭窗口后已流畅。** 当前证据指向编辑器试玩框架检查与窗口开销；前台游玩帧率仍须对照。GPU样本不足1ms，不支持把这次卡顿归因于关卡图像过重。

框架包源码只读，未修改 PackageCache，也未移除试玩检查回调。后续修复应在框架正式源码中缓存扩展解析结果，在配置/模板/资源变化时失效，并保留资格失效时停止试玩的行为，再按规范编译与前后性能复测。

## 人工现场

Ready 试玩保持运行、未暂停，生命100，Game视图聚焦。无自动测试按键接管，Console错误0。能力证据：`prologue-c-ready-manual-20261109.json`；关闭窗口后状态：`prologue-c-ready-fps-after-20261109.json`。本次没有产品C#/asmdef改动，无新编译/域重载声明。
