# 视觉反馈复核：Bloom 偏弱、山顶边缘缺块

> 后续已收束：三章增强泛光已正式采用，背景开启的新截图与验证已交付；用户明确本项可以收束截断，不再追加校准或测试。当前参数与决定见[最终回执](../calibration-v2/README.md)。下文保留诊断当时的候选/未采用状态；山顶边缘缺图仍未修复，单独保留为已知问题，不作为本项后续必做，后续仅在用户另行要求时处理。

2026-11-14。用户反馈原版泛光未体现，并指明山顶 MoveWithCloud 的左下/底部缺块。本轮只做短时运行诊断与临时独立 Profile 候选，不修改脚本、共享 Profile、场景、地图、碰撞或旧工程，不宣称反馈已修复。

## 山顶结论

这是标准化取景与原地形美术覆盖范围不一致的适配/验收遗漏，**不是输出镜头越过 1×1 外框**。不能以上一轮后处理 stack 和生命周期检查通过代签此项视觉完整性。

- 实际房间 MoveWithCloud：1×1，外框 x=[-22,20]、y=[-14.25,9.75]，42×24。
- 实际相机：中心 (-1,-2.0625)，半高 11.8125，16:9；视口 x=[-22,20]、y=[-13.875,9.75]。四边越界量均为 0，Brain 不在 blending，Loading 不持有。[测量](summit-camera.json)
- 原主体地形的整齐左边/底边在约 x=-20、y=-12.25 结束；当前取景多显示左侧约 2 格、底部约 1.625 格。原画面以外没有相应的地形美术延伸，于是后面的山景露出，底部还能看到前后景的裁断线。[当前画面](summit-observed.png)
- 关闭 OriginalBackground 后，下方整条山景露出区消失，主体截断边仍在；这是美术覆盖问题的隔离证据，不是后处理生成了新的几何。[背景关闭对照](summit-background-off.png)
- 左侧缺图处存在已采用的透明安全墙，x=[-22,-21]、y=[-14.25,9.75]，无 Renderer；两个点测均有有效碰撞。底部点测无实体，与 2026-11-11 保留底部坠落边界、不新增底墙的决定一致，不能因为补画面就擅自新增底板或重新启用旧白盒墙。[点测](summit-edge-collision.json) · [原采用约束](../../transparent-safety-wall-20261111/implementation.md)

修正应区分可玩边界与可见边缘：以现行 1×1 外框/取景为准，延伸地形/装饰美术或处理原素材截边，保持现有透明安全墙、底部坠落、出口及碰撞。不能用整体缩小镜头掩盖覆盖缺口，也不应把底部整片填成新增可落脚实体。本轮未实施这项制作，等待用户对修正范围的后续指令。

## Bloom 结论

Bloom 通道确实被最终输出消费，但原数值在当前 Linear 画面中偏弱。上一轮“整套后处理开关有大量像素差”不能独立证明原版泛光观感达标。

保持其余滤镜和构图不变，暂停后单独比较 Bloom：原森林 .45/.72/.32 对 Bloom=0，取样区域平均通道变化约 0.94/255；临时强诊断 3/.45/.7 对 Bloom=0 为约 21.74/255，有明确亮部外扩。[数据](bloom-only-comparison.json) · [原值](forest-bloom-baseline.png) · [关闭](forest-bloom-off.png) · [强诊断](forest-bloom-diagnostic.png)

山顶另保存 .9/.55/.6 的临时较温和候选以检查亮部扩散；它不是已采用的美术定稿，未覆盖正式共享资产。[原值](summit-bloom-baseline.png) · [候选](summit-bloom-candidate.png)

### 用户再次指认截图差异

用户随后附图 `codex-clipboard-90067e7a-4990-4d2b-b5ba-4947c649d7b3.png` 指出其中泛光明显，而此前代表图没有。将附件与本轮图片解码为 RGB 后逐像素比较，确认它与 `summit-background-off.png` 完全一致；PNG 文件编码哈希不同，像素相同。[比较记录](attachment-comparison.json)

该图实际为 **临时 Bloom 候选 intensity=.9 / threshold=.55 / scatter=.6，并关闭 OriginalBackground** 的诊断态；此前交付的山顶代表图为 **正式基线 .37 / .74 / .31，背景开启**。其他章节滤镜仍启用。二者不是同参数、同背景的开关对照，也不存在证据表明 ScreenCapture 把后处理漏掉。

上一轮传达没有清楚区分这两种拍摄状态，导致“图中能看到明显泛光”与“正式基线效果偏弱”被混在一起。用户指出的观感差异成立，正式 Profile 尚未采用该临时候选；组件/通道生效不能替代预期泛光观感交付。`summit-bloom-candidate.png` 是同组候选参数、背景仍开启时的对照，可用于继续校准，而不是沿用背景关闭图作为正式效果图。

临时 Profile 由 Volume.profile 克隆独立组件，诊断结束后解除并销毁，玩家暂停句柄释放，OriginalBackground 恢复。当前隔离现场停在山顶 MoveWithCloud，使用原共享 SummitPostProcess，timeScale=1，非编译/更新，Console 无错误/警告。[现场](final-diagnostic-state.json)。原森林隔离路径与检查点在[preserved-forest-state.json](preserved-forest-state.json)保留。没有代码/资产修改，本轮无需新编译。
