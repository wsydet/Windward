# S2 W01/V01 新契约候选实施

后续：双侧矩阵、生命周期、帧率、表现及观察器补验见 [专项记录](S2-flight-matrix-validation.md)。该轮31个标签取得通过结果并打开人工入口；下文保留首次接入的范围和当时欠项，当前剩余门槛以后续记录为准。

2026-10-20。当前仍在 S2，未签收，S3 未启动。先还原旧项目，优化拓展后置。用户键盘观感/听感尚待确认，实机手柄暂缓。

## 版本、接口与配置

Unity 6000.5.4f1 / Ember 0.20.3 / platformer-2d 0.8.0，模板 hash `003c4429f265bbcd8d377bf375c2c15c`。实际连接 Windward，技能执行阻断为 null，正式模板身份有效。使用 `ember-platformer-tune-feel` 工作流。

已实际接入交接单 [W01/V01](S2-wall-descent-contract-gap.md) 对应新接口：

- `PlayerJumpFeel.ConfigureWallJump(PlayerWallJumpSpec)`：首次向墙直跳、资格消耗、早期反向转出，以及独立保持/竖直曲线。
- `PlayerActionLease.LaunchVertical(velocity, gravityScale, owner, sourceId, PlayerFlightSpec)`：仅挥旗自动回弹携带下降策略。策略随飞行延续到动作释放和结束之后；未延长动作锁。
- `WindwardFlagSettings` 新增默认关闭的 `PlayerFlightSpec`，经项目根 `IPlayerConfigurationCapture` 和不可变 Tuning 冻结；旧方案仍默认关闭。

正式 `Copy` 自 `WindwardWallRestoreCandidate`，新资产为 `Assets/GameResource/Resources/Config/WindwardPlayer/WindwardFlightRestoreCandidate.asset`。完整方案配置闭包17项。项目挥旗配置原来属于共享图的 Session Definition，因此另建 `WindwardFlightRestoreCandidateGraph/Session/Settings.asset` 隔离这项业务配置；所有节点 ID、父子关系、绑定及其余 Definition 保持不变，没有新增动作或改转换拓扑。未改模板实现、PackageCache、框架或 Mountain。

W01 配置：起跳14，最短保持2/60s、最长13/60s（旧计数0..1和0..12含首步），上/下加速度120、终速20；按住低速顶点阈值5、倍率0.5。首次向墙直上；转出窗口3/60s且转出恢复资格；向外15、水平超速收敛目标10、减速30。墙滑5、关闭额外快滑和提前折返沿用上轮候选。

V01 配置：下降120、终速20；按住跳且下降速度不超过5时用60。自动回弹 sourceId 为动作节点 ID + `/rebound`，owner 为当前 FlagActor。地面旗跳仍通过原 `InitialVelocity` 出口，不携带这项策略；时间线、上升重力、风参数、动画、声音与冲量不变。

[完整配置及正式差异](evidence/s2-flight-candidate-configuration.txt)。候选未设默认，未改变下一次白盒选择。

## 实际验证及失败记录

真实 Main→关卡入口、Unity 物理、合成键盘 InputAction 输入；固定步约0.02s。不是物理键盘人工验收。没有 MCP 截图。

1. [首批报告](evidence/s2-ordinary-regression-20261020-032705.txt)：7组通过，0失败。
2. [回归首轮](evidence/s2-ordinary-regression-20261020-032917.txt)：7组通过，1组原路线失败，保留原始报告。
3. [仅失败路线复验](evidence/s2-ordinary-regression-20261020-033236.txt)：1组通过，0失败。

共15个不同用例标签取得最新通过结果，不能称为15项完整产品验收，也不能与恢复阶段116个断言相加冒充完整S2。

| 项目 | 实测 |
| --- | --- |
| 移动惯性 A/B | 速度10，地面刹车距离0.460；空中实际40ms减速7.8→5.4，减速度60，前后相同 |
| 普通短跳40ms | 高1.608，上升0.18s/下降0.16s/全程0.34s，与保留候选一致 |
| 普通长跳600ms | 高3.992，上升0.38s/下降0.32s/全程0.70s，与保留候选一致 |
| 空中挥旗自动回弹 | 高3.19093、上升0.46s保持；到地面下降0.62→0.38s，下降终速20 |
| 地面旗跳 | 高3.19093、上升0.46s、下降0.48s均保持；单次造风、声音和旗跳计数正确 |
| 首次向左墙直跳 | 初速(0,14)，消耗直上资格；40ms高1.52/到顶0.16s，600ms高3.776/到顶0.36s |
| 早期反向 | 从直上转向外+15，恢复直上资格，长按高度/时间维持 |
| 两侧墙角挥旗 | 无穿顶/穿墙，单次造风/声音，动作释放后恢复移动 |
| 边缘负例 | 0.18s窗口内实际失去支撑，正确拒绝地面旗跳，恢复输入 |
| 原局部路线 | 两级台阶→旗跳缺口→墙跳上墙顶通过；不是完整三关 |

墙跳完整物理样本在 `evidence/s2-ordinary-regression-20261020-032705-wall-*.tsv`。空气挥旗起点高于地面，下降到地面的时间不能当成回到起跳高度的时间。

路线首轮轨迹 [失败](evidence/restore-feel/s2-ordinary-regression-20261020-032917-flight-route.tsv) 显示应在x>-8.5松键，实际到x=-7.17才开始刹车，落在x=-6.434，第一阶检查失败。项目自动输入脚本原先等待渲染协程后才排队松键，现改为在下一次 Dynamic 输入更新前按位置排队，记录触发位置与物理时间；未改运动或关卡，也未放宽落点断言。复验第一阶排队x=-8.37、第二阶x=-4.394，均通过。[成功轨迹](evidence/restore-feel/s2-ordinary-regression-20261020-033236-flight-route.tsv)。

首次仅请求脚本编译时新脚本尚未导入，出现 `CS0103 VerifyFlightRestoreCandidate`；随后全资源 Refresh 导入新文件并成功编译，最终 Console 0 error。一次上一轮测试仍在 Main/Play 时启动下一轮，被 `Regression needs edit mode` 保护拒绝；确认测试已完成后退出该测试会话再启动，没有重初始化工程。

目标帧率120；普通跳样本约104–108FPS，墙角约91–101FPS。本轮不能记为稳定120或高帧率通过。停止自动测试后恢复 FrameworkScene 编辑态，场景无脏标记，候选保存后配置dirty=0，项目默认及开发选择仍为 PlayerDefaultScheme，见 [收尾状态](evidence/s2-flight-final-state.json)。

## S2 尚未完成的门槛与下一步

- 新 W01 候选补双侧朝墙/中立/离墙、资格耗尽后再次蹬出、落地刷新、失墙与贴顶的完整矩阵；本轮只实测左墙首次直上和早期转出。
- 新 V01 项目策略补地面自动回弹、按住低速下降、替换/旧凭证/owner失效、死亡/暂停恢复、保存禁采的针对性验证。先前核心链及模板测试不能直接当成此次新策略通过。
- 新候选补低/高实际帧率、表现和观察器回归；以前候选证据保留但不冒充新候选结果。
- 最后做物理键盘手感、动画观感、扬声器听感确认。新人工菜单已编译为 `Windward/Acceptance/S2 Flight Restore Keyboard Manual`，本轮未实际启动该人工入口，不能声称观察器已就绪。

S4完整复活/存档链、S7整关原解法和S8构建均未签收。未提交、推送或发布。
