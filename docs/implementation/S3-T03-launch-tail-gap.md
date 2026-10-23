# P06：普通蘑菇弹射结束后的原版飞行节奏缺口

**2026-10-20 消费更新**：已核验 Ember0.20.5 / platformer-2d0.10.0 并在独立蘑菇候选启用正式尾段契约。核心120/60/20节奏、原房间局部路线、生命周期与保护动作共25个唯一标签的最新结果通过；首次观察器失败和定向复测保留。见 [实际接线与验证边界](S3-P06-tail-consumption.md)。本单下文保留0.20.4原始复现，不能再据此判断当前没有接口；P06完整产品组合与S3整体仍未签收，P01/P04独立保留。

2026-10-20，实际 Ember 0.20.4 / platformer-2d 0.9.0。这是本轮原路线轨迹复核发现的新缺口，与载具 P01/P04 分开。当前普通蘑菇触发、保持段、表现和局部路线通过，**不等于尾段节奏还原通过**。S3 不签收。

## 复现与实际差异

1. 保持完整 `WindwardWaveTrajectoryCandidate`，不要改共享重力、普通跳或旗跳配置。
2. 在 Windward 调用 `WindwardFlagAcceptance.LaunchS3Mushrooms("detail-up-,detail-side-")`。场景使用公开正式玩家入口，合成键盘经过真实旧尺寸 Collider。
3. 上蘑菇 Y20，侧蘑菇 (±20,10)，ConstantRise，duration=13/60，ContinueVelocity。上弹启用 PreserveControl；均启用 RefreshFirstVertical。
4. 观察弹射保持结束后的自身速度。四份[运行原始报告](evidence/s3-mushroom-20261020-095531.txt)对应 TSV 的时间0.22→0.24秒，向上请求从20降至19.4114，此后每0.02秒减0.5886，实际减速度 **29.43**。侧弹同样如此；这段没有碰顶、风或载具。

[自动提取的四组失败证据](evidence/s3-mushroom-tail-gap.json)记录每份轨迹哈希与尾段采样。程序把它标记为 **P06 REPRODUCED / legacyRhythmMatches=false**，不能把对应触发用例的 PASS 当成节奏通过。

旧来源：

- `Mountain/Assets/Script/PlayerControl.cs:335`：蘑菇期间设置 `isInMash=true`、`isSlowDown=true`；结束后速度低于−5或落地才退出蘑菇标记。退出后慢速许可重新跟随 JumpHeld。
- 同文件`:442`：自由飞行时，±5速度范围且慢速许可开启，每步减 `airSlowAccY`；其他阶段每步减 `airAccY`，下降限制−20。
- 同文件`:776`：蘑菇恒速保持计数0..12，之后结束 `isJumping/isMashJump`。
- `Mountain/Assets/Prefab/Player.prefab:278`：airAccY=2、airSlowAccY=1、airDownMaxSpeedY=−20、airSlowSpeedY=5。
- `Mountain/ProjectSettings/TimeManager.asset:6`：固定步0.016666668。因此一般减速度约120、低速区约60。这里是旧源码/参数推导，不冒称重新运行了旧 Unity。

原房间白盒确实能从蘑菇到右侧台阶，但尾段偏慢还造成轨迹触碰上方静态格后落下；该路线通过不能证明与旧节奏一致，保留原始轨迹。

## 已核对的接口边界

`LaunchRequest2D` 只有来源、速度、模式、时长、结束、替换、水平和墙跳资格策略，没有完整尾段配置。`PlayerLaunchTarget2D.TryLaunch` 接受后以 ForcedRise 登记，结束自然回到共享竖直策略。

`PlayerExternalMotionRequest` 虽有 `flight` 参数，但只支持 InitialVelocity；[实际编辑器构造器探针](evidence/s3-mushroom-tail-contract.json)确认 ForcedRise 携带 flight 时抛出“单次飞行策略仅适用于 InitialVelocity 发射”。现有 `PlayerFlightSpec` 又仅覆盖下降，不能表达此次上升剩余段及无需按键的蘑菇低速标记。

不能在 Windward 修改共享 GravityScale，也不能靠轮询 IsLaunching=false、下一帧重发 InitialVelocity 或私写资格/速度进行补缝。这会引入结束相位竞争、重发速度和影响当前已认可手感的风险。

## 所需契约与交付要求

请通过框架／模板正式流程提供**可选且默认保持兼容**的弹射尾段策略，具体 API 形式由维护方设计：

- 支持 ConstantRise 成功接受时冻结实例配置，保持结束后由玩家唯一固定步无缝接管当前真实自身Y速度，不重新发射Y20/Y10。
- 能表达尾段上升/下降120、终速20、±5区间60，以及“蘑菇标记保持低速许可，首次低于−5或落地后恢复正常输入规则”的来源独立策略。
- P02 水平规则、P03 资格刷新时点和旧默认值不变；尾段不能延长行动输入锁、再次刷新资格，或把风/支撑贡献折入自身速度。
- 到期、碰顶、落地、暂停恢复、同一步替换、新旧 owner 失效、受击/死亡/转场均需明确释放与优先级。碰顶后使用物理结果，不向顶棚重新发上升速度。
- 配置应进入正式 Validate/Copy/Capture/Freeze/模板保存发布流程；来源生命周期与快照策略有明确支持或拒绝，不能留下不完整即时快照。

验收请覆盖上/侧弹、左右方向、按住/松开跳键、先从普通跳或墙跳进入弹射、无风/多风、支撑/离台、顶棚、替换、暂停和 owner 清理。对比完整Y轨迹及首次结束步骤；保留移动惯性、普通长短跳、墙跳、已认可地面旗跳和空中挥旗全轨迹。模板测试通过后仍由 Windward 复验产品接线、原路线和节奏。

本交接只整理在 Windward 中，没有修改框架、PackageCache 或已认可候选，没有自动发送给维护对话。
