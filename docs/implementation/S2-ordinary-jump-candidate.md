# S2 普通跳独立契约消费与还原候选

后续更新（2026-10-20）：下文所列新候选墙顶、边缘及表现自动回归已完成增量补验，见 [结果与保留的失败证据](S2-ordinary-regression.md)。候选配置未变；人工观感/听感及S2整体签收继续待定。

最新人工反馈与纠正：用户反馈贴墙跳、挥旗后下落仍不对；[数值和原始记录复核](S2-manual-numeric-audit.md) 确认这些路径仍使用保留候选参数，与旧版有明显差异。普通跳的独立校准没有覆盖它们。旧人工观察器按键列存在采样阶段问题，原文件保留但不作短长按依据；新观察器及专项诊断另行留证。S2继续未签收。

日期：2026-10-20。承接 [普通跳节奏交接单](S2-jump-rhythm-gap.md)。S2 仍未签收；以还原旧项目为先，手柄暂缓。

## 实际消费与边界

- Unity 6000.5.4f1，运行核对 Application.dataPath 为 Windward。
- 已消费 Ember 0.20.2 / platformer-2d 0.7.0；部署记录内容 hash `8198525b8d263ba6fb9c489571171e70`。没有重复部署或初始化。
- `GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel")` 返回 null。
- 真实契约：`PlayerOrdinaryJumpSpec`、`PlayerJumpFeel.ConfigureOrdinaryJump`、`PlayerFeelRuntime.OrdinaryJump`、`PlayerVerticalMotion.Origin/OrdinaryActive/OrdinaryElapsed`。普通起跳由模板 `PlayerJumpState` 启动独立策略；外部起跳、墙跳、动作接管由模板清理普通策略。
- 只读核对模板新增测试源码，不把维护方的测试或源码存在记为 Windward 已执行通过。

## 独立候选

正式 `PlayerSchemeWorkflow.Copy` 从 `WindwardRestoreFeelCandidate.asset` 复制到 `Assets/GameResource/Resources/Config/WindwardPlayer/WindwardOrdinaryJumpCandidate.asset`。完整复制 17 项可变配置，经 RequireWritable、Undo、公开配置方法、Validate、Save 保存。没有修改共享图、美术、原候选、默认方案或开发窗口选择。

初始参数：普通起跳速度 14 units/s，最短保持 1/30 s，最长保持 14/60 s，上升/下降加速度各 120 units/s²，下降速度上限 20 units/s。松键仅结束保持；按住且竖直速度绝对值不超过 5 时，重力乘 0.5。旧帧制边界与新固定步并不完全相同，最终数值以实际测量修订记录为准。

共享基础 gravityScale=3、移动速度10、地空惯性、旗跳项目初速度14与墙跳配置全部保留。正式 Compare 的保留方案→候选差异仅 `_ordinaryJump` 字段，见 [差异](evidence/s2-ordinary-jump-candidate-diff.json)。保留方案17项配置快照见 [配置闭包](evidence/s2-ordinary-retained-closure.json)。

## 验证方法及失败保留

项目自有 `WindwardOrdinaryJumpAcceptance.cs` 经正常 Play→Main→独立存储→正式关卡入口，用真实 Input System 队列注入键盘事件，不直接写刚体速度或调用状态 Enter。测移动、完整旗跳、墙跳、普通短/长跳及原局部路线；逐次报告和 MotionTrace 以 UTC 时间戳命名，不覆盖旧失败。

报告中 height/rise/fall 为 Update 对实际位置及 HasGroundSupport 的观察；原始 TSV 是固定步 MotionTrace，位置观察与速度提交相位不同。旧 Mountain 数字仅为 [60Hz 源规则推算](evidence/old-jump-rhythm/summary.json)，不是旧 Unity 运行实测，不能以相近数值签收手感。

首轮 [20261019-160448](evidence/s2-ordinary-20261019-160448.txt) 在保留方案的测试断言失败：测试误要求旗跳后120ms横向速度为正，实际继承挥旗向左后坐力。轨迹为 -15→-7.8→-5.4，衰减正常；修正为检查同方向非零速度衰减及两方案对比，没有改玩家参数。

运行结果、最终参数与剩余门槛继续在下方记录；编译成功、自动子集通过、人工观感分别记录，不把本次消费等同完整 S2 或完整三关通过。

## 候选实测与修订

[A/B 报告 20261019-160543](evidence/s2-ordinary-20261019-160543.txt) 中移动与惯性、旗跳完整曲线、墙跳初速及200ms上升对比均通过。该轮最终因普通40ms短跳高度1.240不满足还原范围而失败，不计整轮通过。保留地面速度10、停止距离0.460，旗跳后空中横向后坐力 -7.8→-5.4；两方案结果一致。墙跳 vx=5.44、vy=10.6314、200ms上升1.47882保持。

随后只将普通跳 MinimumHold 从 1/30 s 调到 **4/60 s**，其余初始参数不变。这是旧帧制保持结束边界向时间制契约的候选校准，不声称逐帧移植。最终正式参数差异见上面的 JSON；老失败报告保留初版配置快照。

[增量报告 20261019-160827](evidence/s2-ordinary-20261019-160827.txt) 通过短/中/长按、旗跳以及原局部路线。这里未重复整套保留方案 A/B，报告明确引用上一轮通过的隔离部分。

| 固定步完整起落（0.02s） | 高度 | 上升s | 下降s | 滞空s |
| --- | ---: | ---: | ---: | ---: |
| 保留方案40ms | 1.59743 | 0.30 | 0.34 | 0.64 |
| 新候选40ms | 1.60800 | 0.18 | 0.16 | 0.34 |
| 新候选120ms | 2.36000 | 0.22 | 0.22 | 0.44 |
| 保留方案600ms | 3.98003 | 0.52 | 0.52 | 1.04 |
| 新候选600ms | 3.99200 | 0.38 | 0.32 | 0.70 |
| 保留/新候选旗跳 | 3.19093 | 0.46 | 0.48 | 0.94 |

数字取同一种 MotionTrace 相位：首个正Y速度提交→位置首峰→首次idle落地；至少一个物理步误差。普通短/长跳接近旧源码估算的0.339/0.701秒，旧估算不冒充旧Unity实测。增量运行目标120FPS，实测约115–117FPS；输入请求到离地还有约0.04s，单独记录。解析器 [Summarize-OrdinaryJump.py](../../Tools/Summarize-OrdinaryJump.py) 和 [全部历史曲线汇总](evidence/s2-ordinary-trace-summary.json) 可复核。

原局部路线两级台阶、准备区地面资格、旗跳缺口、真实wall-slide→wall-jump→墙顶落地全部通过；未改路线几何或玩家特殊跳参数。这里只是序章抽取局部，不是S7三关原解法签收。

独立体验菜单：`Windward/Acceptance/S2 Ordinary Jump Keyboard Manual`。沿用正式入口与真实键盘只读观察器；保留旧 `S2 Restore Feel Keyboard Manual` 供对比。候选只保存，不设项目默认，也不改变玩家开发工具下次白盒选择。

## 帧率及契约回归

[帧率增量报告](evidence/s2-ordinary-20261019-160959.txt) 通过6个短/中/长按飞行用例。目标30实际29.89–30.01FPS，目标240实际161.95–174.47FPS；不记为240FPS已验证。短跳和长跳固定步曲线与120目标一致。120ms中按在30FPS下多保持一个0.02s物理步，高度2.640、滞空0.46s；高帧率为2.360、0.44s，符合当前按帧送入事件的量化差异，不能宣称所有渲染帧率逐样本相等。本轮项目用例没有修改物理步长。

在本机Windward实际执行新增模板契约 PlayMode 回归 **9/9通过**：[原始结果与轨迹](evidence/s2-ordinary-contract-tests.json)，job `e34a5ee17aa94679a12250c15c85c693`。覆盖动作中断/暂停/冻结配置/空中快照拒绝、碰顶结束保持、外部发射与旧租约隔离、普通跳→墙跳/墙顶清理、非致死受击与死亡清理、外部14/10初速和墙跳完整轨迹不变。

这些是模板隔离测试，加上上方项目正式白盒证据；不等同Windward S4检查点复活与世界复位链路，也未重跑整个Player测试集。

额外尝试 EditMode `OrdinaryJump_CopyValidateCompareSaveAndFreezeUseFormalSchemeWorkflow` 时，任务 `b867667ec2ef4699a8b119262c342018` 在初始化时限内没有开始，completed=0、result=null。见 [未启动记录](evidence/s2-ordinary-workflow-test-unstarted.json)。该项标为未执行，不能写通过；已实际执行的项目 Copy/Validate/Compare/Save 与独立闭包断言仍有上述运行证据。随后 Editor State 为 idle/ready、FrameworkScene编辑模式，Console 0错误；没有重启编辑器或用其他编译器替代。

## 阶段状态与待验

普通跳“缺少独立公开契约”的阻塞已解除，新候选自动子集通过；S2整体仍未签收。剩余包括键盘人工跑跳节奏、挥旗/旗跳动画与听感确认，候选下其余S2墙顶/边缘/表现出口的增量复核；手柄继续暂缓。完整三关、S4复活与存档业务、A01—A19完整验收及Windows构建均未在本轮执行。没有进入S3，没有提交、推送或发布。

人工入口已实际启动并核实：RawInput Keyboard观察器绑定，玩家idle，冻结速度10、共享gravityScale3、普通跳启用，launch14/minHold0.06666667/maxHold0.23333333。见 [入口证据](evidence/s2-ordinary-manual-entry.json)。这不是人工手感/听感通过。验证后恢复本轮开始的FrameworkScene编辑模式，开发选择与项目默认仍为PlayerDefaultScheme；[17项保留配置逐项比较未变](evidence/s2-ordinary-retained-verification.json)。未改Mountain、框架或PackageCache，未调用MCP截图。

人工步骤：从上述新菜单进入后，A/D分别起步、松键和反向；原地短点Space、按住约0.6秒Space，比较上升和落地节奏；移动中重复长短跳。用J挥旗，再在挥旗窄窗口内点Space体验旗跳，确认仍保留原来的特殊跳感受与一次挥旗音效。原保留候选入口供单独对比。动画/声音听感由用户确认，观察器只记录操作事件。
