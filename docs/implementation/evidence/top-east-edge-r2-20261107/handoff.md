# 山顶 r2 · 结局出口右缘（已确认，待集中写回）

2026-11-07 已确认本版。[冻结清单](approval.json) · [32 关总图](../adapted-world-atlas-20261107/world.png)

[右缘 r1 / r2](right-edge.png) · [老项目与 r2 单屏整关](comparison.png) · [左口](left-mouth.png) · [峰顶插旗点](summit-flag.png)

章节顺序为序章、森林、山顶、结局。山顶房间 Top 的侧口只与近在咫尺配对，右下岩台的章节触发转到 ending。

r1 镜头最右边界 X=388，主体终止于 X=386，天空贴图显示到 X=387。r2 在 X=386、387 两列接平原踏面 Y=92.75，沿用草沿、紫色顶面与内部深色填充。新增八格实体碰撞，下方十二格为纯视觉底衬。原有 278 个碰撞格及结局触发区均保留，玩家平走可与原触发盒重叠。单屏天空使用本关专用的[补边候选](summit-sky.png)，以原生 10 PPU 从 400×225 对称续边到 420×241；中心原始像素逐字节一致。集中采用时用 candidate-native.json 中的 cameraBackgroundOverride 绑定本关的相机背景。

峰顶旗位、左口和登顶路线见 [r1 记录](../top-old-summit-20261107/handoff.md)。本轮已对比两版机关引用、地形与单屏边缘。结局切换及旗子交互留待集中写回后试玩。 [地图](candidate-native.json) · [映射](mapping.json) · [机关与出口](references.json) · [写回参数](plan.json) · [重建与核对](build.py)
