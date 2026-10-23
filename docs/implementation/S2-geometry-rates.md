# S2 墙顶、多帧率与原序章局部路线

日期：2026-10-18。沿用 Unity 6000.5.4f1、Ember 0.20.1 和 platformer-2d 0.6.0。本轮未重新初始化，没有修改 Mountain、框架仓库、PackageCache、S1 方案或玩家运行参数。仍处于 S2，未签收 S3/S4。

## 实施与可重复入口

新增 `Assets/Game/Module/WindwardPlayer/Editor/WindwardFlagGeometryAcceptance.cs`，复用正式输入服务和 Main→关卡→Main 流程，合成键盘驱动实际项目 FSM 与 Unity 物理。临时墙顶只在当前测试场景实例中创建，场景卸载即清理；不写玩家位置或速度。测试临时设置 targetFrameRate 和关闭 VSync，在 finally 恢复；fixedDeltaTime 保持约 0.02 秒。

新增独立 `WindwardFlagRoute.unity` 和 `WindwardFlagRouteConfig.asset`，由 Windward 自有 S1 原序章白盒复制，接同一 S2 Scheme、FlagActor 和 CM3 Listener。碰撞来源仍为 `Migration/Mountain/prologue-whitebox.json` 中序章实例 690271518 的 217 格、32 个合并段；没有迁移旧控制器或修改来源几何。

编辑模式打开 FrameworkScene 后可调用：

- `WindwardFlagAcceptance.LaunchGeometry()`：地面挥旗/旗跳墙顶矩阵及原序章路线。
- `WindwardFlagAcceptance.LaunchGeometry(true)`：空中墙顶矩阵及原序章路线。
- `WindwardFlagAcceptance.LaunchRouteRates()`：仅复验三组目标帧率下的原序章连续路线。

## 实际通过结果

1. [地面墙顶与帧率报告](evidence/s2-geometry-rates.txt)：139 项断言通过。30/60/120 FPS 目标 × 左右朝向 × 普通挥旗/旗跳，共 12 组。反冲侧墙距玩家盒 0.05，顶板距头顶 0.20；全部未穿墙穿顶，造风/声音各一次，旗跳计数正确，动作释放且后续输入有效。顶隙最小约 0.015，观测墙侵入量为 0。
2. [空中墙顶子集](evidence/s2-air-corners-subset.txt)：60 项断言通过。三组目标 × 左右朝向，共 6 组，实际进入空中 FlagWave；顶隙设为起跳前头顶上方 0.80，覆盖空中回弹碰顶、反冲碰墙、正常退出与稳定落地。该摘录来自一次随后在原缺口失败的组合运行，原始失败报告仍保留；不是把整个失败运行改为成功。
3. [修正后原路线报告](evidence/s2-original-route-rates.txt)：27 项断言通过。三组均走完原两级台阶→向左挥旗向右旗跳跨缺口→贴墙→墙跳转向→原三单位墙顶部落地。对岸 x=3.25～3.35、脚底约 -3.235；墙顶 x=7.53～7.93、脚底约 -0.235。能力资格与动作连续性正常。

这些报告含重复的入口、清理与路线检查，不相加作为独立验收用例总数。初轮地面报告的路线部分只走到缺口；后续 27 项报告补齐连续墙通路。

| 设置的目标上限 | 地面矩阵实际平均 FPS 范围 |
| --- | --- |
| 30 | 28.10～30.04 |
| 60 | 54.72～59.51 |
| 120 | 102.55～112.44 |

高帧率组并未达到恒定 120 FPS，不宣称 120 FPS 精确锁帧通过。每组约一秒动作采样，报告保留帧间隔范围，存在约 100 毫秒的偶发长帧；这不是长时间压力测试。原路线报告记录目标上限及落点，没有单独计算整段实测平均 FPS。

## 暴露的问题与修正

- 固定持右 700 毫秒后松键的输入脚本不可靠：首轮仅边缘落地，复跑 x=2.35 停在缺口中坠落。已改为持续持右到 x≥3.2 的明确落点，然后松键；未改玩家速度、跳高、反冲或地形。
- 前移起跳点的尝试在 30 FPS 组失败。来源平台右缘 x=-1；起跳中心约 -0.85 时，反冲先移出地面支撑，随后输入不能触发地面旗跳。这是正确的支撑边界，未放宽空中旗跳资格。恢复有支撑余量的接近阈值 -1.4，实际向左转身后的起跳中心 -1.45～-1.65。
- [首次缺口失败](evidence/s2-air-corners-route-first-gap-failed.txt)、[边缘支撑失败](evidence/s2-route-edge-support-failed.txt) 与 [失败物理步轨迹](evidence/s2-route-edge-support-failed-motion.tsv) 保留。轨迹来自公开 PlayerMotionTrace，只读取而不驱动玩家。`s2-original-route-motion.tsv` 也是该失败运行的记录，不是成功路线轨迹。

## 图像与验收边界

[旗跳后对岸](evidence/s2-original-flag-gap.png)、[旗跳接原墙跳后的墙顶](evidence/s2-original-wall-after-flag.png) 已实际查看。截图中的模板存档 UI 不代表 Windward S4/S6 已实现。

本轮只证明原序章局部来源几何上的可达性与动作连续性，没有证明旧工程每处挑战都必须按此次旗跳方式求解，也没有完成森林/山顶整关原解法、S3 机关组合、S4 检查点/复活世界链、实机 Xbox、逐帧美术与听感总验收。S2 尚未整体签收。前轮公共生命归零/Recover 测试仍只是 S2 动作中断边界，不能算 S4 完整复活链完成。

本轮脚本通过 Unity 编译并真实运行；最终 Console 错误查询为 0，已退出 Play。无 Git 提交、推送或构建发布。
