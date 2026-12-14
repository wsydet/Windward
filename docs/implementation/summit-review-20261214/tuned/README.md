# 山顶通关优化 · 2026-12-14

## 08 → 09 接缝后续调整

在下方十关试玩之后，09 的 Bottom/0 四格单向木台和入口落点下移 0.75 格。台面 Y=80，出生中心 Y=80.91。四格共用宽 4、高 0.3 的单向碰撞体，避免脚跨两格时只下穿一格。编辑器仅为本房这个入口的登记平台识别新高度，运行时整身越界判定保持不变。旧场景已归档至项目同级 Windward-Archives/review-20261214 下原相对路径的 BeforeLowering.unity.bak，下方 plan.json 和十关记录保留调整前状态。

最终基准 unity-layers-22fc9319f933b9987ba2，妙搭 4a3228c，发布单 7718993919477124101。[08 接缝对照](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3?v=4a3228c&summitReview=08#wwr-summit-b1897687dc8b0c8f)

Unity 编译重载完成，Console 无错误。使用 NearTop 相邻房间试玩，从竖井底部开始。三次上行和两次主动下穿共五次切房，无额外回切。[上跳](play/seamFull.jsonl) → [跨格下穿](play/seamDown.jsonl) → [再次上跳](play/seamRetest.jsonl) → [右侧下穿](play/seamDownRight.jsonl) → [短跳落稳](play/seamShort.jsonl) → [进入右岸](play/seamExit.jsonl)。原型 lowerSeam 中过早松开跳跃仍可能回落。调整后没有重跑其余房间。

## 前一版十关连续试玩

Unity 独立 SummitChapter 从 01 入口连续跑到第 10 房旗台结算。使用 Input System 虚拟键盘分段操作，暂停取样后继续，未传送、跳关或改角色能力。九处连接均通过，包含竖井往返共 11 次切房。重生共 5 次，02 一次、03 两次、05 和 06 各一次。上轮 49 次包含探索、刻意落坑和多次尝试，本轮复用已知路线，两次数字不能单独证明难度降幅。

| 房间 | 已采用改动和复测 | 轨迹 |
|---|---|---|
| 04 | 上云右移一格。首次从下云借墙换乘成功，上云载人且接地，随后出关 | [换乘](play/four.jsonl) / [出关](play/up4.jsonl) |
| 05 | 第一柱和刺下移一格。低位弹射可过刺，第一次错过高台，重生后贴墙再跳成功 | [复测](play/fiveB.jsonl) |
| 06 | 第二柱和刺下移一格，右岸左伸两格，岸边木板同步。首次右岸接触偏低，第二次经消失平台起跳挥旗直接落稳，未借第二柱蹬墙 | [落点](play/sixB.jsonl) |
| 07 | 本房云 240 → 270 帧。越第一柱后重新落云，云心到 x=256.82 时仍载人，超过旧末端 256.42，随后越第二柱上岸 | [行程](play/sevenB.jsonl) |
| 08 → 09 | 在 09 接缝补齐左两格单向平台。初次上跳最高点不足，仍切回 08 一次。再次跳起落在新增平台 x=308.02，停稳后继续前进 | [回落](play/shaft.jsonl) / [落脚](play/shaftLeft.jsonl) / [停稳](play/nine.jsonl) |
| 10 | 旗台 3×2 和右出口共用同一 WindwardChapterExit。角色在 x=370.75 触旗，随后结算页打开、记录匹配本局、接受次数为 1。右端原碰撞保留，本轮未绕开旗帜单测备用出口 | [触旗](play/atFlag.json) / [结算](play/verified.json) |

结算暂停角色后试玩适配器显示“试玩已中断”，最终流程 LastError 为空。Console 中两条 MCP 连接错误，未见玩法报错。退出 Play 后 FrameworkScene 无脏标记，测试键盘已移除。

重开检查十房地块和矩阵 9,400 项、实体碰撞盒 158 个、检查点和接口锚点。原场景 .unity.bak 已按上述路径归档。[计划](plan.json) 继承上轮布局，edits 记录本次地块变动，原哈希用于历史追溯。[机关读数](readback.json) 及最新场景指纹以实际保存版本为准。

基准 unity-layers-90195e168dadb548edda。妙搭独立仓库 d357f0c 同步采用状态，8c6f64a 更新静态截图与绘制矩阵，发布单 7718982120868219931。[线上对照](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3?v=8c6f64a&summitReview=04#wwr-summit-d9dd906c0be05107)
