# 三章增强泛光正式采用与截图

> **已按用户决定收束截断 · 2026-11-14**：用户在查看三章增强截图后明确“这一项任务可以进入收束截断了”。以当前正式参数、背景开启和本目录截图为本项最终交付，不再追加校准、截图或测试，也不再保留“待视觉签收”为本项阻断。山顶左下/底部美术覆盖缺口仍是已知独立问题，本轮未修复，不作为本项继续开展的条件；后续仅在用户另行要求时处理。本决定不等同旧 Gamma 逐像素匹配或全图玩法验收，不增加构建、提交、推送或发布授权。

2026-11-14。按用户“把增强后的泛光参数正式应用，三章都校准一下，背景保持开启，重新截图”的指令，将下列数值保存到三套正式共享 VolumeProfile。它们取代首次移植时的弱泛光基线；不再只是运行时临时候选。用户后续已决定本项收束。

|章节|Intensity|Threshold|Scatter|
|---|---:|---:|---:|
|序章|1.00|0.55|0.70|
|森林|1.10|0.55|0.60|
|山顶|0.90|0.55|0.60|

序章强化明亮平台和指示牌边缘，森林保留暗部与绿色亮区的层次，山顶采用用户指认的 .9/.55/.6 候选并保持夕阳背景开启。三章仅改变 Bloom 的八个数值字段；曝光、调色、暗角、色差、dirt、迭代层数及其他参数不变。[采用数值](applied-values.json) · [序列化字段差异](asset-delta.json) · [采用前备份](backup/)

## 正式画面

截图来自 Unity 6000.5.4f1 / URP 17.5.0 / PC / Linear 的实际 3840×2160 Game 输出。拍摄前确认 Loading 揭示结束、正式 sharedProfile 已提交、背景 Renderer 开启；拍摄时不使用运行时 Profile 副本，不含验证色块。只在拍摄后的独立 A/B 对照中临时关闭 Bloom，随后释放副本。

- [序章：增强泛光、背景开启](run-120653/prologue-enhanced-background-on.png) · [拍摄状态](run-120653/prologue-capture.json)
- [森林 Rest：增强泛光、背景开启](run-120653/forest-enhanced-background-on.png) · [拍摄状态](run-120653/forest-capture.json)
- [山顶 MoveWithCloud：增强泛光、背景开启](run-120653/summit-enhanced-background-on.png) · [拍摄状态](run-120653/summit-capture.json)
- [三章缩略预览](run-120653/three-chapters-preview.jpg)（原图仅缩小并拼接，未调色或添加泛光）

## 定向验证

[最终运行记录](run-120653/report.json)：72 项所选检查通过，运行错误 0，结束读取 Console 错误/警告 0。三章都确认唯一章节 Volume、实际渲染 stack 采用正式参数、背景开启、默认项被显式中和，以及每章四个 Overlay 色块在后处理开关前后保持精确白/红/绿/蓝。测试色块和 Profile 副本均已清理。

仅关闭 Bloom、其余设置和背景保持一致，中央 80% 区域平均每 RGB 通道差（0–255）为：序章 20.52、森林 7.42、山顶 19.11。它们证明本轮增强泛光确实进入截图输出，不代表旧 Gamma 画面的严格等价或性能测试。

首轮 [run-120142](run-120142/report.json) 保留失败：森林字幕没有可供采样的 RGB=255 纯白像素（whitePixels=0，whiteChanged=0），因此不能用“必须找到纯白文字”断言判断 UI 隔离。检查器改为四个受控 Overlay 色块，后续运行通过；原失败记录未覆盖。文字采样数仅作为观察数据保留。

代码修改后主动通过 Unity MCP 请求编译，确认新程序集已加载、域重载完成、非编译/更新且 scriptCompilationFailed=false，读取 Console 无错误/警告后才启动本轮 Play。[最终编译证据](final-compile.json)，Runtime MVID `9953f950-731b-4440-9510-203ec4a5e8e1`。

截图交付时留在隔离山顶试玩，正式 SummitPostProcess / 背景开启，无实例化 Profile 和临时色块，验证驱动已销毁。[当时现场状态](final-state.json)。用户决定收束后已结束本轮隔离 Play，回到 FrameworkScene 编辑模式；未修改脚本或正式资源、未重跑测试。[收束现场](closeout-state.json)。正式资源及保护文件的结束哈希见 [最终保护复核](final-protection-check.json)。

## 保留边界

山顶左下和底部原有美术覆盖缺口仍在；本轮仅采用泛光参数，没有调整取景、地形、碰撞、透明安全墙或坠落边界。旧反馈中背景关闭图不作为本轮正式效果图。详见[缺图诊断](../feedback-20261114/README.md)。未构建、提交、推送、升级包或运行旧 Mountain 工程。
