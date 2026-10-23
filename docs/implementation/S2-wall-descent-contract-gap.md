# S2 墙跳分支与挥旗后独立下降契约交接

消费进展（2026-10-20）：Ember 0.20.3 / platformer-2d 0.8.0 已提供并实际接入 W01/V01 公共接口，独立候选和首批对比见 [S2-flight-restore-candidate.md](S2-flight-restore-candidate.md)。当前不再是接口缺失阻塞，但消费方完整专项矩阵和人工验收尚未完成，S2仍未签收。下文保留提交维护时的原始复现。

2026-10-20。用户授权使用独立候选还原墙滑、贴墙跳和挥旗后下落，同时保留当前地空移动惯性和已认可的特殊跳表现。此次使用正式 Copy/Validate/Compare/Save 创建候选，不修改模板内部实现。S2未签收，S3未启动。

实际版本：Unity6000.5.4f1 / Ember0.20.2 / platformer-2d0.7.0，模板hash `8198525b8d263ba6fb9c489571171e70`。门禁null。维护方应通过框架／模板工作流交付；Windward不改PackageCache、框架仓库或Player模板私有字段实现绕过。

## 已能通过配置落地的部分

`WindwardWallRestoreCandidate.asset` 正式复制自 `WindwardOrdinaryJumpCandidate.asset`，完整17项配置。仅修改Jump组的5项：wallSlideSpeed0.5→5、enableWallFastSlide true→false、wallReturnEnabled true→false、wallJumpX5.44→15、wallJumpY11.22→14。普通跳、共享重力、移动、地空惯性、挥旗时间线与风参数保持不变。该候选是部分还原，不能用它取代完整旧规则。

## 缺口 W01：墙跳方向分支与独立保持（T08后续能力）

旧 Mountain `Assets/Script/PlayerControl.cs:655–780`：贴墙且向墙按，首次可垂直跳（isCanWallJumpY），消耗该资格；后续可向外蹬墙；直上早段允许反向转为向外蹬墙，地面刷新。旧 jumpSpeedY=14、minJumpFrames=1/maxJumpFrames=12，沿旧按住/松键保持逻辑；无风向外速度基准15；墙滑向下限速5。

当前 `PlayerWallMotion.BeginJump` 无条件提交 `-wall*WallJumpX, WallJumpY`。配置虽能禁用折返并改速度，但没有首次直上资格、按输入选分支或墙跳按住/松开保持策略。`PlayerWallJumpState` 明确 NotifyJump(WallJump) 清理普通策略；`PlayerOrdinaryJumpSpec` 只由合法普通起跳进入，不能用开启普通跳契约冒充墙跳已经接入。把WallJumpX设为0会让所有墙跳都直上，仍不能恢复原规则。

所需通用契约：可选且默认保持现有行为的墙跳策略，支持直上／向外选择与一次性资格/地面刷新、反向转出窗口、独立起跳/保持/释放与竖直曲线；按秒处理，不绑定60Hz帧计数。策略必须进入正式Scheme配置闭包、Validate、Compare、Copy、Capture和冻结运行方案。不要求模板硬编码Mountain；项目配置规则，模板管理唯一物理提交、资格、输入、碰撞与清理。

## 缺口 V01：动作退出后的来源级下降策略（T01/T03运动契约后续能力）

Windward `WindwardFlagDefinition.cs` 在回弹时通过 `Action.SetVertical(14, Context.Feel.GravityScale, holdVelocity:false)` 提交。0.283333s释放竖直通道，0.45s结束动作。随后普通策略已被取消，`PlayerVerticalMotion.Apply` 使用所有非普通飞行共享的GravityScale/FallMultiplier/FallLimit。

`PlayerActionLease` 只在当前激活且拥有Vertical时有效；释放后不能重新取回，退出后失效。`PlayerExternalMotionRequest` 只有速度、时长、优先级、锁输入和结束停速；没有动作结束后绑定飞行来源的下降重力/限速策略。`PlayerVerticalMotion.OverrideGravity`为internal，且普通策略不能由消费方伪装为普通跳启动。

隔离复现资产 `WindwardSharedFallDiagnostic.asset` 只在墙候选之上开启共享FallGravity、倍率120/(9.81*3)、FallLimit20。它应让空中挥旗上升保持原样且下降加快，但也会改变已认可的地面旗跳下降。该诊断资产不能设默认或当作最终修复。不得通过一直占用FlagWave到落地、第二套FixedUpdate手动积分、修改Motor/刚体或给风叠加伪竖直力绕过。

所需通用契约：以本次飞行的来源/owner/epoch登记不可变的竖直策略，允许项目分别配置空中/地面挥旗回弹与地面旗跳；支持只替换下降加速度与限速并保留既有上升，必要时按项目配置支持旧版低速持键减重力。动作释放或结束不应自动把策略泄漏给下一次飞行，也不能强迫项目延长动作锁。应明确落地、碰顶/墙跳、新动作、外部弹射、受击/死亡、owner禁用/销毁、转场、暂停和旧凭证释放的优先级及清理规则。

本轮保护底线：地空移动惯性、普通长短跳、地面旗跳完整曲线，以及空中挥旗到顶的现有表现。只校准目标挥旗回弹后的下降。若维护交付有不同契约设计，须提供等效实现与这些隔离证据。

## 交付和验证

- 给出正式模板版本/内容hash、消费升级说明、公开API与配置路径；保留旧方案默认行为，不要求消费者修改私有字段或复制旧控制器。
- W01：左右、朝墙/中立/离墙，首次直上、资格耗尽后的蹬出、早期反向转换、短按/长按、贴顶、失墙、落地刷新；核对完整轨迹和原墙跳通路，不能只断言初速为正。
- V01：普通短长跳、空中挥旗、地面挥旗回弹、地面旗跳、墙跳、其他弹射互相隔离；明确同一origin内不同来源的区分，不只靠全局enum共享设置。完整记录上升/下降/落地，确认特殊跳底线未被牵动。
- 所有新配置纳入正式完整复制、差异比较、校验和运行冻结；补测保存边界、旧owner、新动作替换、暂停/恢复与死亡清理。
- 低/常规/高实际帧率记录输入与fixedDeltaTime，按真实运行结果签收。模板测试交付不等于Windward项目验收；本项目消费后仍跑正式Main→关卡入口、修正后观察器及原路线。

运行复现、失败与局部候选结果见配套 `S2-wall-restore-candidate.md`（同轮生成）；不能把诊断成功复现缺口写成玩法修复通过。

实际复现已完成：[14组定向报告](evidence/s2-ordinary-regression-20261019-175117.txt)。W01：40ms与600ms墙跳峰值均3.19093、到顶均0.46s；向墙按仍发射向外(15,14)，没有首次直上分支。V01：共享下落修正让空中挥旗回弹到地面下降0.62→0.38s，同时把地面旗跳下降0.48→0.26s（上升均0.46s），违反特殊跳保留要求，诊断方案已拒绝。墙候选原局部路线在目标120/30均通过，但不等于完整规则实现。
