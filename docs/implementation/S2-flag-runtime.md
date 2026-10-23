# S2 挥旗与自有风实施记录

2026-10-18。S2 已进入实际实现与键盘白盒阶段，尚未签收完整出口；S3 未启动。Mountain、框架仓库及 PackageCache 均未修改，没有重新初始化或 Git 提交。

## 真实版本与接线

- Unity 6000.5.4f1；实际安装 Ember 0.20.1，缓存指纹 `3ad29ca2ba8f79e4a4374bbfcb6bfc2167acf881`，packages-lock Git revision `edcdc4e85fd8bb288a616ed5b5cee458bd897856`。
- 消费模板 platformer-2d 0.6.0，部署内容哈希 `3c18689d3f9099062436d8eb107b2c7e`。历史部署记录 frameworkVersion=0.20.0 不等于当前包版本，不改写该记录。
- 通过正式 `PlayerSchemeStructureWorkflow.CopyIndependent` 创建 `WindwardFlagScheme.asset`，独立图、控制器和动画槽；`PlayerSchemeWorkflow.Validate/Save` 已执行。S1 方案及白盒保留。
- `WindwardSessionDefinition` 管理项目会话，`WindwardLocomotionDefinition` 复用模板 locomotion 并声明地面/空中入口，`WindwardFlagState : PlayerActionState` 是真实互斥叶状态。
- 使用 T01 `PlayerActionLease` 控制并逐步释放水平、垂直、朝向及自动转换等通道；旗跳通过 `InitialVelocity`，风合成通过 `AddVelocity` 外部来源提交。没有旁路写刚体或访问模板私有运行字段。
- Flag 输入接正式 Gameplay map：键盘 J、手柄 buttonWest（Xbox X）。手柄绑定完成不等于实机验收。

## 已实现行为

`WindwardWindField` 以 Collider 为键记录接触，重复接触不叠速，一个碰撞体退出不误清同一接收者的其他接触。强风持续存在；落地或接受弹射后弱化，弱风 1.5 秒失效，重复弱化不重置寿命。生成新的自有风时同步使旧实例失效，禁用/销毁/会话结束清理外部来源。

风场为 14×6，中心位于玩家脚底向前 7.6、向上 3。玩家合成保留弱 5/强 8 和原 16 格规则，左右冲突按原表；载具消费尚属 S3 工作，不能由玩家结果替代。

动作配置使用秒：准备期间短暂允许改向，9/60 造风和水平反冲 15，10/60 挥旗音效，13/60 回弹 14，17/60 释放操控通道，27/60 退出。窄窗内新的地面跳跃输入可转旗跳，消耗模板跳跃资格。动作参数通过配置捕获生成会话值。

已绑定地面 7 帧、空中 3 帧重新切片的原图；动画不承载玩法事件。挥旗图相对基础图的身体锚点使用 (-0.9, 0.625)，基础图恢复 (-0.4, 0.425)。扩展测试发现基础动画缺少位置曲线，导致退出后残留挥旗偏移；已为 S2 独立复制基础动画并补位置恢复曲线，没有修改 S1 动画。

已有 `旗ばさばさ.mp3` 复制到 `Resources/Audio/WindwardPlayer/FlagWave.mp3`，音量 0.5，通过受拥有者管理的音效句柄播放、暂停和释放。正常动作退出允许尾音结束，打断或会话退出停止。没有附加风场声音。运行测试计数证明调用一次，不替代听感验收。

## 验证与证据

脚本经 Unity 导入、编译并实际运行；首次仅请求 scripts 刷新没有导入全部新文件，之后使用完整强制刷新确认类型可用，修复编译错误后才创建资产。没有用静态检查代替运行。

- [首轮 38 项通过](evidence/s2-flag-keyboard-first-38.txt)：正式入口往返、真实地面/空中状态、悬停、风生成/弱化/失效、重叠来源、暂停、可操控后段、旗跳、替换、弹射打断和会话清理。
- [轴心失败记录](evidence/s2-flag-anchor-failed.txt)：扩展运行暴露的动画恢复问题，保留失败现场报告。
- [最新完整运行报告](evidence/s2-flag-keyboard.txt)：以报告首行状态为准，额外覆盖 16 格真实物理接触与 Motor 外部合成、左向挥旗、超窗输入、动画恢复及宿主禁用。
- [地面](evidence/s2-ground-flag.png)、[空中](evidence/s2-air-flag.png)、[左向](evidence/s2-left-flag.png) 为实际 Game 截图。画面中的模板保存按钮不代表 Windward S4/S6 业务已实现。

可重复入口：编辑模式打开 FrameworkScene 后执行 `Game.WindwardPlayer.Editor.WindwardFlagAcceptance.Launch()`；测试使用正式流程进入 `WindwardFlagWhiteboxConfig`，临时合成键盘，恢复输入设备和后台设置。`WindwardFlagPreparation.Prepare()` 仅供首次准备，已有资产时会拒绝执行，不应重跑。

## 当前出口与阶段边界

S2 尚未整体签收。已完成 CM3 监听器与朝向、生命中断/正式原位 Recover、旧 owner 隔离、动作尾段与受风快照禁采，以及墙顶/多帧率/序章关键路线的键盘子集，详见下方后续实测记录。以下历史段落保留当时失败与修复过程，不代表当前仍缺接线。

本轮剩余：地空挥旗逐帧呈现与音频真实播放/暂停/释放验收、声音听感、Xbox 实机输入。A03/A04/A18/A19 仅签收本阶段子集。S3 载具与机关、S4 完整检查点复活链及死亡复生美术、S5 贴纸动作、S7 全关原解法、S8 Windows 构建和完整 A01—A19 仍按阶段执行，不能计入 S2 已完成。
## 2026-10-18 后续：冲量与生命边界代码已写，验证阻塞

本次代码新增 CM3 冲量：13/60 秒回弹点调用 `CinemachineImpulseDefinition.CreateAndReturnEvent`，世界 X 方向采用本次动作朝向，强度 0.5（旧 Player.prefab 的 impulseX），持续 0.2 秒 Bump 为当前 CM3 候选表现，不声称逐帧复制旧 CM2 波形。幅度/时长加入 `WindwardFlagSettings` 并随配置捕获。清理仅取消仍在其寿命内的事件，避免 CM3 池化引用过期后误取消新事件。

`WindwardFlagPreparation.UpgradeLifeAndCamera()` 已编写但**尚未执行**：将为 S2 图配置生命根声明、模板生命转换及 hit/dead 节点，启用生命、保持受击反应关闭，给 S2 CinemachineCamera 加世界方向 Channel 1 的 ImpulseListener。自定义根不使用会覆盖根声明的通用生命结构工具；节点仍通过公开 Graph.Configure、动画槽和 PlayerSchemeWorkflow.Validate/Save 接线。生命声明开关默认关闭，未执行工具前不改变已有图绑定需求。死亡与受击槽明确暂用 idle 占位，死亡/复生专属表现仍待后续动作验收。

新增 `WindwardFlagBoundaryAcceptance.cs`，串接原 64 项白盒后继续验证：左右冲量请求与 CM3 实际信号、Camera PositionCorrection、动作及可操控尾段禁采、旧动作 lease 不能写入/释放新动作、生命归零进入模板死亡状态且只通知一次、正式 Recover 原位恢复、恢复不续接旧风与动作、旧会话清理不影响新 owner、受风禁采和退出后恢复采集。致死输入使用公共 EntityHealth.Restore(0) 模拟致死结果，不能替代危险区伤害接收链验收。

本轮刷新请求返回成功，但随后的 Console 查询返回 `Unity session not ready for 'read_console' (ping not answered)`。依据 Unity 验证规则立即停止自动验证；**本轮新增代码未完成编译确认、资产接线和运行验证**，没有生成通过报告。上一轮结果独立保留为 [64 项历史报告](evidence/s2-flag-keyboard-64-passed.txt)。扩展运行以后输出到 `evidence/s2-flag-boundaries.txt`，不覆盖旧结果。

恢复入口：先手动确认 Unity 编译结果；MCP 恢复可用后读取错误，确认无编译错误再执行 `UpgradeLifeAndCamera()`，验证真实图/方案和场景保存结果，然后从 FrameworkScene 执行 `WindwardFlagAcceptance.Launch()`。工具未执行前不得把代码存在写成死亡/冲量已接通。S2 未签收，S3 未进入。

## 2026-10-18 手动编译后接线尝试

首次 MCP 状态和 Console 查询成功，Console 0 错误。执行 UpgradeLifeAndCamera 后返回 success=false、无具体返回消息；诊断 Console 明确报告两次 `'.' is not allowed in State name`。这次为资产操作失败，不是连接失败。磁盘已有 life.hit/life.dead、生命 enabled=1，但 CM3 Listener 未落盘，属于部分接线，不可启动验收。

进一步检查已加载类型只有 `_settings`，证实当时仍为旧程序集，缺少磁盘源码的 `_enableLife`。已修改 AddSlot：节点 ID 保持 life.hit/life.dead，Animator 名称改为 life-hit/life-dead；UpgradeLifeAndCamera 增加部分结果补齐逻辑，包括生命开关、内层 locomotion 的模板生命声明和绑定、已有动画槽修复。原部分资产备份在 `.utmp/s2-life-partial/`。

强制完整刷新后，editor/state 返回 `ping not answered`。同批随后 Console 返回 0 错误，类型反射确认 `_settings,_enableLife` 已载入；这些成功结果不能代替真实图校验或运行通过。按首次查询失败即停止的规范，不再启动后续接线/测试。当前没有新的 PlayMode 通过证据，历史 64 项不更新。

下一步仍是确认 Unity 当前编译与连接状态后，执行已修正的 UpgradeLifeAndCamera（补齐现有资产，不重建），确认正式 Validate/Save 成功与 CM3 Listener 保存，再运行 WindwardFlagAcceptance.Launch。S2 未签收。

## 2026-10-18 接线完成与扩展运行通过（当前状态）

用户手动编译后，本轮 MCP Console 0 错误、反射确认 `_enableLife` 已加载。修正后的 `UpgradeLifeAndCamera()` 实际执行成功，完成既有生命图补齐、PlayerSchemeWorkflow.Validate/Save、CM3 Listener 场景保存；没有重新初始化。磁盘确认 `_enableLife: 1`、内层 `_lifeDefinition` 已引用，Listener ChannelMask=1、UseCameraSpace=0。

正式 FrameworkScene→Main→S2 白盒→Main 流程实际运行结束，**116 项断言通过，另有 2 条 OBS**。原报告将 118 条记录都称为断言，现已校正统计；[原始 118 条记录](evidence/s2-flag-boundaries-raw-118-entries.txt) 保留，结果内容未改。当前证据：[116 项报告](evidence/s2-flag-boundaries.txt)。它包含原 64 项回归以及新增 52 项边界检查，不能再把两个报告相加计算覆盖量。

左右 CM3 请求为 (+0.5,0,0)/(-0.5,0,0)。实际 Bump 初始反冲采样分别为 (-0.02,0,0)/(+0.04,0,0)，对应 Camera PositionCorrection 与信号相同；采样时刻不同，幅度不用于对称性定量比较。验证了相机确实收到水平冲量和朝向反转，不只是调用次数。

两次方向用例均通过：动作本体与可操控尾段拒绝瞬时快照；旧 lease 无法写入/释放新动作；生命归零后 FlagWave 以 Death 原因退出，风与接触清理；重复零生命不重复通知；PlayerModule.Recover 正式原位事务成功，生命与独立会话恢复，不续接旧风/动作；旧会话及旧 lease 的再次 Dispose 不影响恢复后的新动作；受风时快照拒绝，移除最后来源后重新允许采集。

此次致死通过公开 EntityHealth.Restore(0) 模拟生命归零，不能代替危险区伤害链、检查点世界复位或 S4 全流程。生命/受击槽仍为明确 idle 占位，死亡/复生美术与声音未签收。测试结束 Console 0 错误，已退出 Play。没有完成实机 Xbox、墙顶/多帧率与完整原解法、声音听感及 S2 其他未覆盖出口，故 **S2 仍未整体签收，S3 未启动**。前文“CM3 未接线/死亡恢复未运行”的历史阻塞已由本节结果解除。

## 2026-10-18 墙顶、帧率与原序章补验
已新增并运行地面墙顶矩阵（139 项）、空中墙顶子集（60 项）和修正后原序章连续路线三目标帧率复验（27 项）。统计有重复，不能相加作为独立覆盖数。两次输入脚本失败及公开物理步轨迹均保留；运行玩法参数与来源几何未修改。实际 FPS 范围、失败原因和当前限制见 [专项记录](S2-geometry-rates.md)。只签收当前键盘子集，不代表 S2 全部或 S4 复活链完成。

## 2026-10-18 地空挥旗表现复验与 Xbox 待实测

真实版本仍为 Unity 6000.5.4f1 / Ember 0.20.1 / platformer-2d 0.6.0。本轮使用正式 PlayerSchemeWorkflow.Validate 校验通过；新增表现验收经 Unity 编译确认，并通过正式入口运行 **46 项断言**，结束 Console 0 错误。报告：[s2-presentation.txt](evidence/s2-presentation.txt)。统计包含入口/退出检查，不能与历史报告相加当独立用例数。

实测发现地面动画最后一帧位于 27/60 秒，左向挥旗会在显示 flag_06 前切回下落。已将 WindwardGroundFlag.anim 的最后一帧前移到 23/60 秒，并同步首次准备工具中的帧表；未重新执行准备/初始化，没有改变图、碰撞、动作 27/60 退出或其他玩法时窗。失败证据保留为 [末帧失败](evidence/s2-presentation-last-frame-failed.txt)。复验左右地面均完整出现 flag_00→06，左右空中均出现 flag-sky_00→02，随后回到模板下落表现。帧采样为实际 SpriteRenderer 在 LastPostLateUpdate 的引用，不是静态资源列表；整体脚底/像素观感仍结合已有截图及本次实机观看。

四组均验证实际 AudioSource.isPlaying、非循环、2D、非零音量、每动作 SoundCount=1，以及自然播放结束后源释放。另验证正式 PlayerModule.Pause 冻结音频采样位置与动作/Sprite、恢复继续播放、死亡中断释放本动作声音，且无声生命周期探针源不被误停。第一次死亡观察在同步停声后过早检查状态机，已改为等待下一步 FSM 退出，保留 [观察时序失败](evidence/s2-presentation-death-observation-race.txt)。这不是新死亡玩法修复，也不代替 S4 危险区与检查点完整链。

原 Mountain 音频、Migration 副本与运行 FlagWave.mp3 的 SHA256 均为 `9C497E7F4E2C9AA5BF54CEBF69799E7F1138AA4FB822AFCC313528A98C355366`。播放状态不能证明扬声器实际听感，听感保持待验；额外风场声音仍按 Q08 不播放。

新增 `Windward/Acceptance/S2 Xbox Manual` 正式流程入口与只读输入观察器，按会话时间生成 TSV，不注入手柄或筛选设备。完整操作与预期见 [Xbox 实机流程](S2-xbox-manual.md)。本轮初查 Input System 只有键盘/鼠标/触屏，尚未检测到 Xbox；用户连接和实际操作前不标为实机通过。

当前 S2 待完成的是实机观看/操控和声音听感等人工子集；S2 尚未整体签收，S3 未启动，Windows 构建与全 A01—A19 未验收。

本轮结束时正式实机入口已实际启动，Unity 保持 Play，玩家 idle；被动记录为 `evidence/s2-xbox-20261018-200333.tsv`，设备栏 NONE（尚无 Gamepad），造风/声音/旗跳均为 0。这是待操作会话，不是实机通过证据。

后续用户无手柄，当前优先键盘；按原版参考调整两处 S2 场景镜头并重新确认运行输出，见 [镜头与键盘记录](S2-camera-keyboard.md)。Xbox 未验证，S2 未整体签收。

镜头调整后的无截图复验：完整键盘 134 PASS + 2 OBS、原序章三目标帧率连续路线 39 PASS、地空挥旗表现 61 PASS，各组末 Console 0 错误。保留三份路线脚本失败和状态驱动修正证据，详见 [复验与人工步骤](S2-camera-retest.md)。键盘人工观感/听感待确认，Xbox 暂缓，S2 未签收。

2026-10-19 高帧率短按/边缘专项：14 个场景、186 项断言通过，Console 0 错误。实际约 114～172 FPS，严格稳定 240 未验证；窗口内离地负例有逐物理步输入缓冲证据。失败布置记录保留，未改产品玩法参数。见 [专项与出口表](S2-short-wall-edge.md)。S2 未整体签收，人工观感/听感待确认、手柄暂缓。

2026-10-19 剩余出口增量：69 项断言通过，结束 Console 0 错误；覆盖长按不连发、暂停输入不补发、弱风暂停、多 Collider 清理及弹射/禁用/离场音效中断。未更改产品玩法，未重复整组历史套件；见 [增量与最新出口](S2-gate-delta.md)。还原优先，S2 未签收，人工观感/听感待稍后确认，手柄暂缓。
