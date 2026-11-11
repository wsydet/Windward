> **2026-11-02最新接续：** 当前采用[网页逐房制作与Unity写回交接](room-web-writeback-handoff-20261102.md)。第一关用户网页定稿已单独写回，A→B两槽宽口待第二关入口定稿后配对；用户继续原Chrome本机网页制作后续房间，逐份审查回写，最后统一验收，不回F02。其余32房未被本轮写回；早期v6批量制作不代表这些房间人工定稿。下方历史阶段与证据保留。

> **2026-11-02此前接续：** [42×24整数网格v6](integer-grid-v6-20261102.md)已完成代码与33房制作，查看入口/预览各33份；最终编译交接状态见回执。下一用户[逐房看效果](core-module-v4-manual-review-20261101.md)，反馈修正后统一验收，不回F02。下方v5重叠布局及旧阶段文字保留历史。

> **2026-11-01最新关卡定稿**：[42×23.625视界步长、保护边接缝与长期网页](room-layout-seam-standard-20261101.md)。先完成全部代码（无缝加载/镜头前置）和房间重构，再由用户逐房看效果、修正反馈，最后统一验收。旧v4尺寸/历史F02调度不再作为接续入口；新规Unity迁移尚未完成。

> **2026-11-01 保护边v3与新关白盒生成**：左/右/上各1白块、底部2白块（1白块=1 Unity单位），顶底五槽/左右三槽在扣除保护边后计算。创建器已生成实体白盒保护边、洞口及底部单向平台，后续同步仅更新已生成边框；样板保存重开26项通过，无Play/F02。32关原内容映射已完成，全量存量规范化尚未完成，不能沿用历史“已完成”作为玩法保留证明；双口回环需解决局部连接过渡。见[本批状态与证据](protected-border-20261101.md)。已验收数保持。

# S4 实施记录（2026-10-22）

> S5 后续进展：一个正式序章拾取的背包提交／单槽保存／新 Play 检查点续玩已完成，见 [S5 首个拾取记录](S5-first-pickup-20261023.md)。S4签收保持；下文 S5“未实施”描述是接续准备时状态，旗面事务及UI仍待后续。

> 当前状态（2026-10-23）：用户已确认死亡遮幕与框架 Loading 统一后的人工验收通过、现场可释放。S4 键盘范围含统一版本已收束，S5 依赖就绪；实际 Ember 0.21.4 / Unity 6000.5.4f1，模板 0.11.1/hash 不变。见[S4 最终收束与 S5 接续](../archive/stages/S4-final-and-S5-handoff-20261023.md)。下文历史状态、失败及评估保留，不代表当前阻断。

## 接续与签收

用户在本对话明确回复「人工全部通过，现场可释放」。这条确认覆盖 S3 接续清单中的新增机关表现与听感；结合 [S3 自动证据矩阵](S3-final-evidence-matrix-20261022.md)，S3 当前键盘范围已收束。手柄仍暂缓，S4 死亡/保存/正式转场、S7 全分支、S8 构建不在本次 S3 签收范围。此前文档的待验状态保留为历史，不把自动观察日志写成人工声音记录。

只读现场：Unity MCP 唯一实例 Windward@14c64878d656e2e5，6000.5.4f1，FrameworkScene，编辑模式，未编译、未运行测试；不是本对话退出 Play。实际包 package.json 为 0.21.2，部署基线 template.json 为 platformer-2d 0.11.1，contentHash/versionedContentHash 均为 22dd884949be5e2697a2606d5da00c46。

[开始保护核验](evidence/s4-start-protected-20261022.json)：82/82 一致。工作区已有改动及大量未跟踪内容，完整起始状态保存在 `.utmp/s4-start-status.txt`。Git LFS 的默认 status 在受限环境失败，禁用该次命令的 LFS 过滤器后只读 status 成功，没有改变 Git 配置或文件。未重新部署、升级、提交、推送或发布。

## 当前公开契约与消费决定

| 能力 | 实际接口 | Windward 消费约束 |
|---|---|---|
| T04 世界恢复 | WorldResetScope2D、WorldResetParticipant2D、PlayerCheckpointRecovery.RecoverAsync/SetBaseline | 显式登记风与载具策略，碎石/花不强制回滚；失败保留诊断，不宣称事务回滚 |
| 原点基线 | PlayerCheckpointRecord、PlatformerSnapshot 公共构造器 | 从合法入口基线构造零速度原点恢复；不在空中 Capture，不使用模板 Zone 采集玩家当前坐标冒充原点 |
| 死亡 | IPlayerDeathHandler；生命方案 Custom | 专属 handler 首次接受时计数，动画/恢复不再计数；复制新方案，不改认可方案 |
| T05 关卡 | PlayerEntryRequest.ForLevel、GameGameplayState.EnterLevel | 请求冻结后持有至 Completion；目标就绪后才提交续玩目标 |
| T05 保存 | CheckpointProgressCodec、CheckpointSaveSession、PlayerDataModule | 单槽、单记录、单轮次写入口；保留已提交成果，失败不报成功；独立库验证 |
| T05 区域 | EntityRegion2D、PlayerRegionTracker2D.Changed/Reevaluate | 安全/挑战单独产品分类，死亡至安置前保留原区域，安置后立即重算 |
| T06 相机 | PlayerCameraParticipant、EmberCameraRegistration | Camera 在 Player 之前，提交后绑定、恢复清历史、卸载释放；不改相机 Manager |

注意：PlayerCheckpointRecovery 的恢复事务会暂时调用 PlayerModule.Pause；RunTimer 必须区分死亡恢复事务与用户暂停，不能单凭 timeScale=0 排除死亡计时。动画等待应在世界恢复事务之外，避免载具原回位动画被长时间冻结。安全区停表完全不调用 Pause。

## 数据与验证边界

复用 camera-checkpoint-regions、checkpoint-support-audit、pickup-trigger-regions 和 confiner-entry-exit 数据。四个森林原点为 Rest (207,100.75)、Sticker behind (97.5,81.75)、Wind above Mantis (249.5,178.5)、Crossroad (226,120.75)，不挪动原点或裁剪跨房间触发盒。

首个实施闭环：独立 S4 白盒 → 合法入口/原点检查点 → 致死及去重 → 风/弹射/承载清理与原回位 → 区域计时 → 组合保存读回 → 两关转场及续玩。新验证仅覆盖这些变化及受影响生命周期，不复跑 S3 已通过完整路线。

S4 完成仍需真实运行证据；本记录创建时尚无 S4 通过结论。R 完整事务、重开、历史和失败 UI 在 S6；旗面正式 UI 按 S5 EUI 中心流程；本轮不增加非正式 UI。

## 第一批实际落盘与当前停止点

新增 `Assets/Game/Module/WindwardFlow/` 八个 C# 文件，尚未接入正式场景：

- `WindwardRun.cs`：项目 schema 1、严格外层版本、拾取/背包/旗面预留字段及显式区域/死亡计时模型。
- `WindwardCheckpoint.cs`：保留原点并以合法入口装配构造零速度检查点基线，不采集临时动作。
- `WindwardLife.cs`：自定义死亡 handler、一次计数、载具原回位请求及 T04 恢复调用；仍缺死亡/复生表现完整接线。
- `WindwardFlowModule.cs`：显式启动的产品会话、请求拥有的恢复记录、单槽组合保存、读取/续玩及最小保存离场调用。新游戏拒绝覆盖已存在或读取失败的槽位。Global 模块已声明启用，但未显式进入产品关卡时没有活动玩家/轮次。
- `WindwardLevel.cs`、`WindwardRegion.cs`、`WindwardExit.cs`、`WindwardSceneParticipant.cs`：关卡/区域配置、出口去重、准备阶段基线恢复与场景所有权。

这些是**未编译确认的候选实现，不是可验收的 S4 交付**。未创建新玩家方案、白盒场景或正式 Level 资产，没有改变认可方案、原房间或默认存储配置。未增加或运行新的 S3 用例。

Unity MCP `refresh_unity(scope=scripts, compile=request, wait_for_ready=true)` 返回：`Refresh triggered but timed out after 60s waiting for editor readiness.`。按照 [Unity 验证规则](../../../ember-unity-framework/Packages/com.ember/Documentation~/maintenance/unity-validation.md)，首次超时后停止自动编译验证；没有读取 Editor.log、重试刷新、BatchMode 或 dotnet 替代。此结果只证明触发后等待超时，既不证明编译成功，也不证明代码编译失败。最终修正后的源码未取得 Unity 编译结果。

**请在 Unity 中手动触发编译；如有报错，提供首条编译错误及完整堆栈。** 编译确认前不生成依赖新类型的场景，不启动运行验收。

静态数据准备实际通过：运行 [Prepare-WindwardS4.ps1](../../Tools/Prepare-WindwardS4.ps1)，55 份 Mountain 源文件哈希一致，三关入口/出口各一条、40 个唯一检查点；产物 [s4-flow-source-plan.json](../../Migration/Mountain/s4-flow-source-plan.json)。仅消费现有解析结果，原点、触发盒、启用状态和源ID保留，产品安全/挑战分类为 null，不能据此启用安全区。未重新执行原迁移解析或已通过运行用例。

[本轮末尾保护核验](evidence/s4-current-protected-20261022.json)：仍为 82/82 一致。新文件与验证状态见 [S4 工作证据](evidence/s4-work-status-20261022.json)。

## 编译恢复后的具体实施顺序

1. 修复首条实际编译错误（如有），取得 Unity 编译结果。用 PlayerSchemeWorkflow.Copy 从 WindwardWaveTrajectoryCandidate 创建独立 S4 方案，仅配置生命 Custom/`windward-death`；手感数值及共享图/素材不改。若需死亡/复生动画结构，使用正式结构复制与动画工作流。
2. 两个独立 S4 白盒引用既有原房间候选，保护原场景。各一名 PlayerController、GameSceneScope；Camera 在 Player 之前，WindwardSceneParticipant 在 Player 之后 Start。接 WorldResetScope、恢复组件、区域列表、原点检查点、真实 EntityContactTrap 与出口。场景就绪后再保存目标 LevelId。
3. 完成并逐项审查世界策略：自造风与旧来源/弹射/承载清理；螳螂和已启动云沿原回位表现；塌陷/蒲公英自主恢复；场景卸载清理。当前仅有调用路径草稿，不等于全表已接好。补死亡/复生声音、动画、控制释放，保留原时序证据。
4. 配独立测试库及项目 DATA_TYPE `windward.checkpoint.v1`、唯一槽0，在正式 Init/场景入口前装配 PlayerDataModule；不可让默认平台快照保存按钮写入组合槽，也不能覆盖用户现有数据。当前默认存储配置未改，不能直接在普通 S3 入口使用草稿保存。
5. A08 子集：实际陷阱致死→重复接触→一次死亡计数→原点恢复→真实落地/可控制；含四个森林原点与 S3 组合后的生命周期。无需重走已通过完整机关路线。
6. A15 子集：挑战正常/死亡累计，安全停留停表且世界更新；暂停/加载排除；死亡至安置前固定原区域，安置后立即重算。当前菜单状态接线、未知区域拒绝策略仍需完善，不能仅凭时钟类签收。
7. A10/A11 子集：出口实际触发两关切换、旧引用释放、磁盘保存读回、退出再继续、保存故障保留现场。校验未知 LevelId/CheckpointId、非法坐标和世界记录，不把结构校验代替产品身份校验。补保存并发/离场取消边界，之后供 S5 消费。

S4 尚未完成；目前没有 S4 编译/PlayMode/相机/存储通过证据，没有 Windows 构建。后续继续此处，不重新部署或重复 S3 已签收路线。

## MCP 重新连接后的核对（2026-10-22）

用户告知 MCP 已连接后，读取 Editor state 与 Console 成功：FrameworkScene、编辑模式，Console 错误数为 0。随后 execute_code 成功解析 `Game.WindwardFlow.WindwardFlowModule` 与 `WindwardLife` 类型，证明上述八个运行时脚本已加载；上一节「未编译确认」是前一次停止时的历史状态。

新增 `Editor/WindwardS4Setup.cs` 场景创建工具，尚未执行。工具计划通过正式 Copy/Save 复制独立方案，并复制螳螂/云候选为两个独立业务白盒；其中显式合成的安全台、检查点和出口只用于业务验证，不是原检查点/原出口验收。WorldResetScope 当前尚未登记完整策略，不得称为世界恢复接线完成。

再次以 `refresh_unity(scope=scripts, compile=request, wait_for_ready=false)` 请求编译成功；紧接着 Editor state 为 compiling，后续 Console 查询返回 `no_unity_session`。按首次失败停止规则，未继续重试。已向用户请求仅对正常编译/域重载的临时断线允许最多 3 次、总计不超过 60 秒的有界重连；未获答复前不执行依赖 MCP 的操作。新增 Editor 工具的编译结果仍未确认。上述八个运行时类型成功加载不代表 S4 业务通过。

## MCP 规则入口（2026-10-23 统一）

当前按项目根 [AGENTS.md](../../AGENTS.md) 自动同步入口读取实际包内验证规范，不在本实施记录重复维护规则正文。此前用户授权及旧限额只作为下列历史执行记录的背景；后续不再使用旧3次／60秒条款。

## 有界重连授权后的实际结果

Console 首次只读查询成功，返回 0 条错误。随后调用 `WindwardS4Setup.Create()` 返回 `success:false` 且无 message/data，无法判定业务异常原因；未盲目重放创建。文件系统检查未发现 `Assets/Game/Development/Windward/S4` 目录。诊断 Console 查询返回 `no_unity_session`，一次只读重连查询仍返回同一错误，调用等待已耗尽 60 秒总预算，因此停止本轮 MCP 自动查询。没有取得创建工具的成功运行证据，没有新增 S4 通过用例。下一次连接恢复后先只读确认编译和真实资产状态，再决定是否执行创建。

## 再次恢复连接后的创建异常与修复（2026-10-22）

真实只读现场：FrameworkScene，编辑模式，is_compiling=false，ready_for_tools=true；Console 错误查询为 0。execute_code 成功解析 WindwardS4Setup 类型，确认创建工具已编译加载。未发现 S4 目录后才执行 Create，并捕获完整异常。

首次失败：PlayerSchemeConversion.SelectScheme 抛出「完整方案缺少图或手感配置」，调用链为 WindwardS4Setup.Build（原行103）→ Create（原行48）。独立 `WindwardS4Scheme.asset` 与未接线的 `WindwardS4A.unity` 副本已落盘；未创建 ConfigA、LevelA、B 场景。重新 LoadAssetAtPath 加载该方案并调用 PlayerSchemeWorkflow.Validate 成功（Graph=WindwardWaveTrajectoryCandidateGraph，Feel=BaseProfile），说明持久化方案有效，异常与跨场景切换后的旧引用有关。没有删除或重新覆盖这些产物。

候选修复：Build 在 OpenScene 后重新读取并校验独立方案。增加 ResumeUnwired 恢复入口，仅允许尚未存在 Config/Level、尚未接入 WindwardLife 的副本继续接线，拒绝覆盖已有配置。该入口尚未运行。原 Create 仍拒绝已存在目录，后续不得重复 Create。

请求脚本编译后，首次状态查询报告 ping not answered；随后按项目规则进行两次只读状态重连，均返回 no_unity_session，工具等待累计超过 60 秒，因此停止。修复编译与实际创建均待复测，不宣称异常已闭合。未运行 S4 PlayMode 验收或重复 S3 路线。保护核验重新执行，82/82 一致。

下次有效连接的第一步：读取状态/Console → 确认 ResumeUnwired 已加载 → 检查部分资产与活动场景是否有未保存改动 → 执行一次恢复入口并捕获异常。仍须完成世界参与者策略、独立存储初始化、死亡/复生表现及完整业务验证，当前 S4 未完成。

## 2026-10-23 接续只读检查

用户告知重新连接后，在任何写操作、编译或恢复入口之前，首次 editor/state 查询返回 `ping not answered`；有界只读重连返回 `no_unity_session`。预算耗尽后没有追加 Unity 查询。MCP 服务仍可返回资源清单，但这不证明 Unity 编辑器会话可用。本轮未取得编译状态、场景状态或恢复入口执行结果，没有请求刷新或编译。

磁盘核对：仅独立方案与 A 场景副本（含 meta）存在；A 场景哈希仍与源螳螂场景相同。82 项保护核验一致。本轮未改代码、未创建/覆盖场景、未运行 S3/S4 用例。证据：[s4-reconnect-20261023.json](evidence/s4-reconnect-20261023.json)。阻断现为进入本轮前就存在的编辑器会话不可用，须先恢复 MCP 服务与 Windward Unity 编辑器之间的实际连接；之后仍从 ResumeUnwired 的编译与部分资产核对继续。

## 2026-10-23 恢复入口成功与业务验证准备

本次实例清单确认 Windward@14c64878d656e2e5 实际会话，FrameworkScene 编辑模式、未编译、ready_for_tools=true；Console 错误数 0。只读确认 ResumeUnwired 已加载、场景无未保存改动、部分资产仅独立方案与 A 副本，方案正式校验通过，随后执行一次 ResumeUnwired，返回 `S4 A/B created and linked.`。此前跨场景引用异常在本次恢复创建中未复现，A/B、ConfigA/B、LevelA/B 均已落盘。

PlayerSchemeWorkflow.Compare 与认可方案比较，仅生命死亡模式及 customDeathHandler（含字符串序列化元素）不同，未改手感。独立计时模型检查通过：挑战死亡计时、死亡去重、安全区域安置后停表、用户暂停排除。这是模型层验证，不是 A15 实际业务签收。证据：[s4-setup-and-clock-20261023.json](evidence/s4-setup-and-clock-20261023.json)。

新增仅 Editor 编译的 WindwardS4AcceptanceRunner 与 LaunchAcceptance 入口，拟创建独立 Boot，使用 Library/WindwardS4 下每次唯一目录和独立 DATA_TYPE/槽0。验证仅覆盖 S4：实际 EntityContactTrap 命中致死、T04 复活与落地、显式安全区/挑战区计时、磁盘读回、退出与继续、物理出口触发 A→B 和相机/场景所有权释放。位置设置仅用于业务用例布置，不声称连续键盘路线或原检查点/出口验收。此入口尚未执行。

首次请求仅脚本编译时，新 runner 未被 AssetDatabase 导入（无 meta），出现 CS0246（WindwardS4Setup.cs 49/53 找不到 WindwardS4AcceptanceRunner）。随后请求完整资源刷新与编译，meta 已生成；正在等待实际编译结果，不把导入成功当作编译/运行通过。仍未完成原四检查点、世界参与者策略、死亡复生表现、冷启动续玩和故障边界；不扩大当前证据范围。

完整刷新后的有界查询结果：editor/state 与 Console 查询返回 no_unity_session；实例清单随后出现新 session_id `acc5c27e-711a-44cc-aa9b-a035c91a8727`（此前 `0a06303b-a068-435f-9dc9-3287d1f797fa`），但最终 editor/state 仍为 ping not answered。已用完有界重连额度并停止，未启动 LaunchAcceptance。该记录表明桥接会话重新登记不等于编辑器请求已恢复，不能由新 session_id 推断编译通过。

下次接续不再执行 ResumeUnwired 或 Create：A/B 已创建成功。先检查 runner/LaunchAcceptance 编译与 Console，确认后执行一次 LaunchAcceptance，读取本次唯一报告；首次失败和后续修复必须保留。当前 82 项保护核验仍全部一致。

## 2026-10-23 首次 S4 业务运行：Boot Main 超时

确认验证入口类型与 LaunchAcceptance 已加载，Console 为 0 条错误后，只执行一次 LaunchAcceptance，报告为 [s4-business-20261023-010827-311380.json](evidence/s4-business-20261023-010827-311380.json)。结果 FAILED：等待 Boot Main 30 秒超时，checks=[]、errors=[]。未进入 A 场景，因此死亡、计时、保存、转场均没有本轮运行通过证据。隔离存储目录已创建（含写锁），不等于保存成功。验证自动退出 Play 并恢复 FrameworkScene；期间有界重连成功取得实际状态。

Console 分页读取显示：Global 模块（含 WindwardFlowModule、PlayerDataModule）初始化，背景页与 GM 页打开，MainScene 的开屏监听注册；尚未见正常 Main 转换，在关闭框架后才出现 InitState transitioning to Main 与 Stopped。这是诊断线索，尚不能确定根因，不据此认定框架缺口或通过修改框架绕过。

已补充 runner 的超时诊断与最近 80 条运行日志：FSM 当前状态/转换、已加载场景、timeScale、帧号、存储状态；首份失败报告保留不覆盖。没有修改原启动流程、手感或业务恢复逻辑，也没有盲目延长超时掩盖故障。诊断增强请求编译后连接失效，有界实例查询两次均返回 instance_count=0，因此未启动第二次验证；新诊断编译状态待确认。下一步先确认编译，再以新唯一报告重测这个失败启动点，定位真实等待环节。禁止重跑 Create/ResumeUnwired。

## 2026-10-23 Boot Main 定位、修复与首个业务闭环通过

诊断复测 [015352-9d944f](evidence/s4-business-20261023-015352-9d944f.json) 仍 FAILED，但明确记录：fsm=Init、transitioning=false、MainScene 已出现、timeScale=1、storage=Preparing，frame=2。原验证器在运行仅第2帧时就耗尽30秒墙钟预算，不能把这解释为主菜单业务死锁。

仅修正验证器启动等待：前10帧单独预热，硬上限120秒并记录耗时；之后沿用原30秒主菜单就绪等待。不修改产品流程/框架，不跳过主菜单或强行切换状态。复测 [015905-cb53cd](evidence/s4-business-20261023-015905-cb53cd.json) PASSED，22项检查、errors=[]。实时观测先到 Main，再到 Dying，最终回到 Main。此前两份失败报告完整保留。

通过范围：独立A/B业务白盒，正式进入A、入口保存、相机跟随、挑战计时、安全停留停表但世界运行、真实陷阱致死/去重/死亡计时、T04检查点恢复后落地生命与控制/暂停释放、安置后安全区重算、组合磁盘读回、保存退出释放场景/玩家/相机、同次Play续玩、真实出口触发A→B、B提交后保存和退出。检查点是显式合成业务检查点，不是四个原森林检查点；出口是白盒业务出口，不是原出口；不能扩写为完整A08/A10/A11/A15/A18或整个S4通过。

新补测入口 LaunchResume(passedReport) 只接受证据目录中的 PASSED 报告及 Library/WindwardS4 内已有隔离库，新一轮Play直接读取前轮B存档，验证无内存轮次/玩家、轮次身份和统计保留、保存点安置、落地控制与相机，再保存离场。该入口不重跑已通过的22项全链，也不覆盖原报告或新建空库冒充续玩。其脚本编译与补测结果另行记录。Editor第二次Play/domain重载不等于Windows独立进程冷启动或构建验证。

LaunchResume 增量请求编译后，有界三次查询依次得到零实例、新实例、ping not answered；达到次数上限后停止。未执行 LaunchResume，其编译结果仍待确认。最终保护核验82/82一致，见 [业务阶段摘要](evidence/s4-business-summary-20261023.json)。本次不再重跑已通过的22项链路。下一步优先确认新增入口并补新Play续玩，再完成原检查点/正式出口、世界复位策略、死亡复生表现和异常分支；S4仍未整体完成。

## 2026-10-23 新一轮 Play 续玩通过，转入原检查点专项

LaunchResume 编译与入口加载确认通过，Console 错误0。使用通过报告015905-cb53cd对应的原隔离目录启动新一轮Play，未创建空存档替代。报告 [s4-relaunch-20261023-102035-c5c39b.json](evidence/s4-relaunch-20261023-102035-c5c39b.json) 为 PASSED：9项、errors=[]。覆盖无内存轮次/玩家、读取此前B及死亡数、正式继续、轮次身份与统计保留、保存点安置、落地/生命/控制、相机、再次保存退出。此为Editor新Play/domain会话证据，不是Windows独立进程冷启动。没有重跑22项完整链或S3用例。

新增原检查点准备工具 WindwardS4OriginalSetup.Prepare 与独立 LaunchOriginalCheckpoints 专项（尚未创建资产/运行）：读取 s4-flow-source-plan.json，精确选择4个原ID，复制既有Rest、Sticker behind、Above Mantis、Crossroad候选场景，保留原点及触发盒，拒绝覆盖已存在目标目录。显式诊断挑战区不作为产品安全区决策。专项通过真实陷阱检查死亡后一次提交原点、生成平台落地、生命/控制、相机与死亡计数。源场景/方案不修改，不在本专项重复原路线。

该新增代码已请求完整导入与编译，实际结果待记录。世界恢复完整策略、死亡/复生表现、原出口及保存异常边界仍未完成，不能据新Play续玩通过宣布整个S4通过。

原检查点代码编译后的有界重连共3次：零实例→新实例→ping not answered。达到次数上限停止，未执行 Prepare 或 LaunchOriginalCheckpoints。新专项编译状态仍待确认；下一步先确认类型和Console、检查目标目录是否存在，再决定一次性准备及专项运行。现有A/B、22项链路和新Play续玩均不重复执行。末尾82项保护核验一致，见 [本轮摘要](evidence/s4-relaunch-summary-20261023.json)。

## 2026-10-23 原检查点专项首次运行及断言修正

编译确认与Console错误0后，确认OriginalCheckpoints目标目录不存在且当前场景无未保存修改，执行一次 WindwardS4OriginalSetup.Prepare，四个独立副本准备成功。随后仅启动原检查点专项。报告 [103107-080586](evidence/s4-original-checkpoints-20261023-103107-080586.json) FAILED：Rest正式进入、原触发器基线、一次准确提交原点(207,100.75)已通过；失败发生在落地检查，记录Transform位置(207,96.64)，errors=[]。后续3点未运行，不能称为4点通过。

只读打开Rest副本核对玩家实体盒：BoxCollider2D、非trigger、offset=(0,0)、bounds.extents.y≈0.88。此前断言直接拿新玩家Transform Y与原平台顶95.75比较，混淆了中心原点和脚底；96.64减实体盒半高约等于95.76，符合该支撑候选。仅将断言修正为当前附着刚体的非trigger实体盒bounds.min.y与源平台顶比较（误差阈值0.08），并记录pivot/feet/expectedTop。检查点坐标、触发范围、玩家碰撞体和手感都未改。已请求编译，修正仍待复测。

断言修正后的编译请求遇到临时断线。有界三次重连依次为零实例、新实例、ping not answered，达到次数上限停止；尚未确认修正编译和复测。82项保护核验一致。摘要：[原检查点跟进](evidence/s4-original-checkpoint-followup-20261023.json)。下一步仅确认编译并执行 LaunchOriginalCheckpoints，不再调用Prepare/Create/ResumeUnwired；保留现有首次失败报告。

## 2026-10-23 原检查点落地断言复测通过

确认断言修正编译已加载后，仅执行一次 LaunchOriginalCheckpoints。报告 [103952-d66f0f](evidence/s4-original-checkpoints-20261023-103952-d66f0f.json) PASSED：26项、errors=[]。未重新准备副本，未执行 Prepare/Create/ResumeUnwired，未重跑22项业务链、9项新Play续玩或S3用例。首次失败 [103107-080586](evidence/s4-original-checkpoints-20261023-103107-080586.json) 完整保留；失败源于验证器拿Transform中心与平台顶比较，本次没有修改检查点、碰撞体或几何。

| 原检查点 | 恢复提交位置 | 落地脚底 Y | 来源平台顶 Y |
|---|---|---|---|
| Rest | (207,100.75) | 95.765 | 95.75 |
| StickerBehind | (97.5,81.75) | 80.76298 | 80.75 |
| AboveMantis | (249.5,178.5) | 176.765 | 176.75 |
| Crossroad | (226,120.75) | 119.7649 | 119.75 |

每点分别验证正式进入、原点基线、一次准确恢复提交、生成平台支撑落地、生命/控制与一次死亡计数、相机跟随；另验证序列保存退出和无运行错误。保留4×10跨房间原触发范围。测试通过位置布置和实际陷阱验证恢复业务，不代表重新走完原解法，也不代表所有40检查点通过。副本的大范围诊断挑战区不作为正式安全区定义。

运行结束自动恢复 FrameworkScene；再次读取 editor/state 确认编辑模式、未编译、ready_for_tools=true，Console错误0。保护核验82/82一致。该次成功不扩大为完整S4签收。

### 下一项死亡／复生表现的契约核对

已读取正式动画工作流并查询执行门槛，无阻断原因。实际 PlayerDeathState 通过 Life.BeginDeath/HoldDeath 执行死亡持有；PlayerAnimationSession 仅观察已提交状态，负责每宿主动画覆盖。PlayerCheckpointRecovery.RecoverAsync 通过正式恢复事务重建玩家会话、重算区域并释放事务暂停。当前 WindwardLife 只有1.3333334秒安置前等待，恢复成功后直接进入Playing，尚没有原复生阶段及声音的完整证据。

后续先核对原death/rebirth素材、真实图动画槽与原复生行为，再按正式独立结构复制/状态接入流程实现必要阶段；不能直接抢写Animator或修改共享认可方案，也不能用全局暂停模拟复生而冻结世界。当前未新增状态、未修改动画资产；原四点专项已经通过，后续仅对确实受新行为影响的恢复用例增量验证。世界恢复策略、原正式出口/区域接线、保存非法身份/坐标及失败并发边界仍待完成。

## 2026-10-23 死亡／复生阶段实施中

原版进一步核对：death.anim 在0秒触发 AudioDead/ImpulseDie，0.53333336秒隐藏角色并触发Die遮幕，1.3333334秒Back安置原检查点，1.5333333秒Living打开遮幕；Animator以death片段1.8333334秒末尾退出（exitTime=1），随后rebirth.anim在0秒发声、0.53333336秒Rebirth恢复控制。因此安置后仍需约0.5秒隐藏和0.53333336秒复生，不能将Back当作控制释放点。来源：Mountain/Assets/Script/RebirthControl.cs、PlayerAudio.cs、Anim/temp-anim/death.anim、rebirth.anim、temp-player.controller；均只读。

新增 WindwardLifeEntryDefinition、WindwardRebirthDefinition 和 WindwardS4LifeSetup：计划正式 CopyIndependent 独立方案/图/Controller，保留26个原节点ID与布局、25个原动画槽，仅换死亡槽，增加入口路由及复生槽；仅应用到S4 ConfigA，B及四原检查点配置保持。独立候选使用已有Effects容器的Owned physical伤害保护，瞬时状态不进入存档；新测试使用新隔离存储，不改既有通过报告及其存档。原遮幕需正式EUI创建/绑定/生成，尚未实施；死亡镜头冲量也未接入，不能称完整表现完成。

第一次编译发现5条实际错误：PlayOwnedSFX需要AudioClip（2条），PlayerExternalMotion.Clear与PlayerSupportMotion.Clear不是公开消费接口（3条）。已修正声音入参为明确项目Resources AudioClip，移除内部Clear调用；复生通过公开动作凭证持有运动，项目WindwardWindReceiver在进入时Clear、正常退出时Bind。没有改模板接口或用反射绕过。正在重新请求Unity编译，尚未创建候选资产或执行增量Play验证。

第二次编译请求后，Windward editor/state 返回ping not answered。有界重连的两次instances查询均只列出 ember-unity-framework@b23e9b768e85ed30，没有Windward；第三次查询前60秒预算已耗尽，未继续查询。没有向框架编辑器发送任何编译、创建、运行命令。此时不能把MCP服务器能列实例等同于Windward已恢复。

当前Life目标目录不存在，InstallCandidate/ApplyToA/LaunchLifePresentation均未执行；仅源码准备，不代表方案、动画、音频资产已生成或运行通过。新增专项会检查真实动画、声音触发、安置后控制锁、暂停恢复、重复伤害、Owned效果释放、真实落地及复生中保存退出；它不重跑先前22/9/26项或S3用例。末尾保护核验82/82一致。证据：[死亡复生跟进](evidence/s4-life-followup-20261023.json)。

下次先确认实例确为Windward及修正编译通过；确认Life目录仍不存在后只执行一次WindwardS4LifeSetup.InstallCandidate，读取实际创建结果并校验，再ApplyToA及LaunchLifePresentation。若部分创建已经存在，先检查结果，不盲目重放。旧Prepare/Create/ResumeUnwired入口不执行。正式遮幕与死亡镜头冲量仍需接入，人工观感/听感尚未验证。

## 2026-10-23 死亡复生候选已装配，首次增量专项已启动

恢复后实例列表同时存在框架与Windward，显式set_active_instance固定到Windward@14c64878d656e2e5。真实现场FrameworkScene编辑模式、未编译、ready；Console错误0。修正后的代码已加载。

只执行一次InstallCandidate。调用返回success:false且无诊断，但磁盘出现部分资源；没有重放。后续实际查询PlayerSchemeWorkflow.Validate通过，28节点/28槽、Effects=true。音频导入仍在完成，守卫检查发现Rebirth.mp3已经存在，因此未覆盖；最终AudioClip导入查询成功。随后ApplyToA成功，仅S4 ConfigA采用Life/Scheme.asset，B及四个原检查点配置保持既有方案。完整认可方案与82项保护核验均未变化。

已执行一次LaunchLifePresentation，分配报告 `evidence/s4-life-20261023-105906-68884a.json`。进入Play后首次state返回no_unity_session；三次有界instances查询均只有框架实例，末次调用返回时累计约72秒（已超过60秒，按规则不再追加）。未向框架实例发业务操作，也没有重复启动验证。停止时该报告尚未出现，因此没有本专项通过或失败结论，不能据候选校验通过推断运行通过。

下一次先读取上述已分配报告和Windward实际Play状态：若仍运行保留现场；若报告存在读取并定位实际失败；不要重跑InstallCandidate/ApplyToA或盲目再次Launch。EUI遮幕及死亡镜头冲量仍未实现。证据：[装配与首次专项跟进](evidence/s4-life-launch-followup-20261023.json)。

## 2026-10-23 死亡专项首次失败定位，正式遮幕与冲量接入

读取首次报告 [105906-68884a](evidence/s4-life-20261023-105906-68884a.json)：FAILED，已通过正式进入、首次进入不走复生、死亡状态/声音一次3项；失败是“real Animator plays original death frames”，errors=[]。实际编辑器已自动退出Play回FrameworkScene。只读资产查询发现死亡片段实际名为Death（路径Life/Death.anim），复生片段名为Rebirth；验证器硬编码WindwardDeath/WindwardRebirth，不匹配真实资源名。已将断言改为引用方案实际动画槽资源，并输出真实clip/Sprite诊断；尚待复测，不把首份报告整体称通过。

按ember-eui-build通过EUICreationService.TryBuildPlan/Create正式创建Business Page EUIWindwardRebirthPanel（TopMost，29000，无遮罩关闭/默认渐变），追加三个原版黑色横条和Wipe Animator，EUIBindingEditorUtility登记Wipe RectTransform及WipeAnimator Animator，TryRegenerateCode返回成功。实际生成文件位于Assets/Game/UI/Runtime/Module/WindwardFlow，注册追加到GamePages.User.cs。已读取真实Binding后填写用户逻辑，未手写生成字段或修改框架UI。

使用原版Rebirth-idle/dying/Dead/living四个片段的RectTransform曲线，保留源文件只读；项目副本关闭循环以保持末帧。页面按1920×1080原参考尺寸缩放三个条带，死亡0.53333336秒开始闭合，1.2833334秒闭合保持、1.5333333秒打开，0.6666667秒完成打开。页面预先由S4候选场景Bind加载，按项目死亡时间采样，事务恢复和用户暂停不推进。页面仅表现，不承担死亡/复活业务，也不将CameraCheck/Confiner解释为安全区。

原Player.prefab核对死亡源为第二个ImpulseSource：通道1、shape3=Explosion、duration0.1、type0=Uniform；PlayerImpulse以(0.5,0.5,0)发出。项目使用CM3公开CreateAndReturnEvent接入同值，计数去重，并在生命周期结束时仅取消尚未过期的本次事件，避免操作池复用的旧句柄。仍需运行验证相机实际响应与人工观感。

新增专项检查绑定Clip、遮幕闭合/安置全遮挡/打开、冲量一次；原死亡/复生控制专项其余未通过项仍待执行。已请求完整资源导入与编译，当前没有本次修正或EUI/冲量的运行通过结论；不重新创建Life候选、不重复未受影响的S3或22/9/26项。

本轮完整刷新后的state返回no_unity_session；有界3次instances查询均只包含框架编辑器，没有Windward，末次调用返回累计约68秒，按规则停止。未再启动专项，没有重复创建候选或EUI页面。当前仅能确认Prefab/Binding已生成、业务代码已写入，编译结果及实际播放/遮挡/镜头响应均待确认。保护核验82/82一致。详细记录：[遮幕与冲量跟进](evidence/s4-life-wipe-followup-20261023.json)。

下次先确认Windward实际会话和Console编译结果，修复真实编译错误后，仅运行一次LaunchLifePresentation复测本次失败与新增遮幕/冲量。先检查是否已有新报告或正在Play，不盲目重启；不要重跑InstallCandidate、ApplyToA、EUI Create或旧Prepare/Create/ResumeUnwired。首次失败报告保留。通过前不得宣称死亡复生表现完成，更不能宣称S4整体通过。


## 2026-10-23 框架新验证规则、警告处理及第二次死亡专项

用户已在本轮前将实际解析框架更新到0.21.3（com.ember@73d5f82f56a0），本任务没有执行升级或模板部署。完整读取新包内unity-validation.md，按用户要求统一正式规则：项目AGENTS自定义临时限额移除，保留自动同步入口；实施文档只保留规则链接与历史记录。旧3次/60秒只解释历史，不再作为当前限制。文档修改前备份于.utmp/ember-doc-maintenance/before；前后审计仅有已有只读技能链接../../../platformer-2d/ProjectActions.md失效，本轮自有文档未新增坏链接。

进入前Windward编辑模式、无编译错误。Console有9条警告：4处FindObjectsByType的废弃重载各2条，及ActionContractProbe.Lease的UAC1001。已验证Unity当前提供无排序参数重载，改为同语义的无参数查询；Lease标记NonSerialized，避免误导序列化分析器。仅修改消费项目Assets，未改框架/PackageCache。S3脚本只是查找API等价替换，不重跑既有路线；本轮编译确认后检查警告是否清除。

执行一次LaunchLifePresentation生成 [111510-21dbb3](evidence/s4-life-20261023-111510-21dbb3.json)。Play重载失联后，按新规则间隔30秒重连，第1次恢复并确认仍在运行，没有重复启动。最终FAILED：9项通过、errors=[]，真实Death片段及death 1_03 Sprite、闭合遮幕、三条全部到x=0的安置遮挡、恢复提交及动作锁、死亡冲量去重通过；失败在“复生不全局暂停”。测试在RebirthEntered刚提交时就读取暂停，T04外层事务尚未释放。已将检查放到IsWorldRecovery=false且Recovery.IsBlocked=false之后，并保留时间尺度和Player状态诊断；是否闭合须以复测为准。第一份与第二份失败报告均保留。

### 2026-10-23 复生暂停中断专项修复

- `evidence/s4-life-20261023-112223-16def2.json`：16 项前置检查通过，复生控制释放超时，整份报告仍为 FAILED；运行时异常列表为空，不等于业务通过。
- 原因：恢复协程将 `!PlayerController.IsRunning` 视为会话停止；正式 Pause 也使该值为 false，因此暂停专项提前终止恢复等待。项目代码改为使用公开 `FsmStatus`，允许 Running 和 Paused，其他状态才视为终止。未改模板或框架契约。
- 本轮编译警告修复后首次 Console 核对为 0 error / 0 warning。暂停修复的编译和增量复测结果另记，不沿用之前的编译结论。

- 暂停修复后编译完成；Console 无 C# 错误/警告，曾留有 MCP WebSocket 未初始化的重连警告，未修改连接器代码。
- `evidence/s4-life-20261023-113115-fbe8d2.json` 在死亡隐藏帧断言处 FAILED，前置5项通过、errors=[]，尚未执行到暂停复生修复。原检查使用两段固定延时推断 Animator 进度，现改为等待真实片段进度达到0.6秒并在帧末断言，记录动画时间/业务时间/Sprite。保留原失败。
- 同一增量专项新增活动相机 PositionCorrection 检查，补足仅发出冲量的证据范围。场景既有监听器 ChannelMask=1、Gain=1、world space，未重新添加。
- 最新编译重连第2次恢复，Console 0 error / 0 warning；仅启动一次 `evidence/s4-life-20261023-113732-80d048.json`，结果另记。

- `evidence/s4-life-20261023-113732-80d048.json`：18 项通过，复生暂停后按时释放、Owned保护清理、恢复真实落地已验证；整份仍 FAILED 于第二次复生的保存退出。检查在 T04 提交即时发起退出，现等待 `IsWorldRecovery=false && !Recovery.IsBlocked` 后再执行，并输出 LastError。该报告没有新增镜头响应检查，说明其编译尚未包含最后补充；不能称相机响应已验证。已请求 all/force 刷新编译，下一份报告需核对新增条目。

## 2026-10-23 死亡／复生、EUI 遮幕与镜头专项收束

最新报告 [114355-e3a2b4](evidence/s4-life-20261023-114355-e3a2b4.json) 为 **PASSED，23/23，errors=[]**。包含真实 Death/Rebirth 动画、原时间隐藏与复生保护、正式 EUI 三条闭合/安置遮挡/打开、活动相机死亡冲量响应 `(0.22, 0.22, 0)`、暂停恢复、重复伤害去重、按时归还控制/Owned效果、真实落地，以及复生中保存基线退出和场景所有权清理。

首次失败及后续失败报告全部保留；仅最新报告整体通过。实际业务修复为暂停不再被误判成会话终止；测试修复为使用真实动画采样阶段，以及等待 T04 短事务完成后检查世界运行或发起退出。没有修改 PlayerFeel、重力、风公式、既有26节点的手感配置，也未重复创建候选或 EUI 页面。未重跑先前 S3 或 S4 22/9/26 项链路。

最终现场 Windward@14c64878d656e2e5，Unity 6000.5.4f1，FrameworkScene 编辑模式，未编译/未运行；Console **0 error / 0 warning**。本轮修复了9条原编译警告；中途一次 MCP WebSocket 重连警告是连接器诊断，最终 Console 已无该项，未修改连接器。实际框架0.21.3由用户更新，模板封存仍0.11.1/22dd884949be5e2697a2606d5da00c46，本任务未升级/部署。最新 Play 重载在正式规则的第2次重连恢复，无重复执行。

保护核验 [82/82一致](evidence/s4-life-protected-20261023.json)。文档审计只余原有只读技能引用 `../../../platformer-2d/ProjectActions.md` 缺失；没有新增项目文档坏链。

**未验证边界：**自动证据证明声音调用、动画和遮幕采样及镜头响应，不代替本轮死亡复生人工观感/听感签收。仅 S4 ConfigA 使用此独立复生候选，B及四原检查点方案保持既有配置。S4 整体未签收；下一步继续机关世界复位策略/生命周期、正式原关卡出口与区域接线、保存失败与并发边界。S6完整R/重开、S7三关分支及原解法、S8构建仍属后续阶段。


## 2026-10-23 生命周期与保存失败边界增量

本轮接续时真实Windward为FrameworkScene编辑模式。新增范围仅为会话释放取消、保存拒绝/重试、并发退出、死亡安置前退出后续玩及受影响复生退出；不重跑23项表现、S3或22/9/26链路。

- WindwardLife增加会话CancellationTokenSource，正式Prepared.Dispose在释放项目绑定前取消旧恢复、解除区域订阅、清理拥有的音频/冲量/EUI；OnDestroy幂等兜底。延迟页面回调检查SessionReleased，取消后的异常不得写共享Clock。
- WindwardFlowModule记录自己失败的保存请求ID，仅在同轮替代保存成功后通过公开AcknowledgeResults确认；保留LastSaveFailure诊断，避免已经处理的失败永久拦住后续Drain退出。没有全局清除其他调用者的失败。
- 新LaunchLifecycle复用既有Boot与A/B资产，独立存储；通过正式BeginDrain制造可恢复的写入拒绝，不修改存档文件、私有字段或框架。
- 原版只读核对：CloudControl在isDying且非isRebirth且isStart时触发回位；MoveMachineControl还要求isFree且非isBack。当前项目死亡handler遍历全部_carriers.RequestReturn，正式原关卡接线前仍需按启动条件核对。WorldResetScope2D目前创建但未登记参与者，不得把空表恢复称为完整世界复位。无需因此强制重置蒲公英、塌陷或隐藏墙；它们的状态策略须按来源逐项落实。

代码已请求Unity编译，增量验证结果另记。

本轮编译重载按正式规则第3次重连恢复，Console 0 error / 0 warning。仅执行一次LaunchLifecycle，Play重载第2次重连恢复，没有重放启动。报告 [115519-cca258](evidence/s4-lifecycle-20261023-115519-cca258.json) **PASSED，18/18，errors=[]**。验证了写入拒绝不退出/不丢旧检查点、暂停与转场门闩释放、替代保存成功后清理已处理失败、并发退出去重、死亡安置前保存退出、旧延迟不能影响续玩，以及受影响的复生中动作/效果/EUI/暂停清理。使用新独立存储，未触碰既有通过报告的存档。

最终Console仍0 error / 0 warning；[保护核验82/82一致](evidence/s4-lifecycle-protected-20261023.json)。本轮未执行Create、ResumeUnwired、候选复制或EUI创建，未改框架/PackageCache，没有提交/推送/发布。

本专项只覆盖可恢复的服务写入拒绝及对应重试，不代表磁盘损坏、磁盘满、进程中断、所有并发或完整S6事务已验证。世界参与者策略/原载具条件、正式关卡区域与出口仍待实施，S4整体未完成。下一步应先按原版条件补齐死亡世界复位策略，再扩大正式关卡接线；不要把空WorldResetScope或只读来源核对当作运行验收。


## 2026-10-23 原版世界复位策略与安全平台接线

世界复位增量 [13/13 通过](evidence/s4-world-policy-20261023-120823-bf60e1.json)。按旧 CloudControl 条件，未启动云不因死亡回位；已启动云在死亡且尚未复生时只安排一次0.5秒延迟，再由原动画事件回位并恢复可用。螳螂仅在可用且尚未回位阶段响应死亡，释放弹射并沿原表现回位；重复死亡通知不重复启动。塌陷平台、蒲公英保留自身倒计时／占位／风与动画生命周期，不做全场瞬间回滚。风、输入和弹射清理由既有会话释放链承担。WorldResetScope当前没有瞬态机关快照参与者，不能称全部机关状态已经序列化保存。

用户明确批准 [四处安全平台范围](S4-safe-platform-proposal-20261023.md)，继续物理核验。公开 PlayerRegionTracker2D 按玩家根物理位置选区，实体碰撞体仅用于支撑验证；不得凭碰撞体相交扩大安全区。Rest/Crossroad在既有S4原检查点候选增加显式优先级10安全区，原检查点、触发范围与地形不改。序章/山顶增加独立SafePlatforms入口探针，复用S4方案，按已解析源Tilemap网格重建静态盒；只包含入口源地形，不代表完整正式关卡、原房间所有危险或出口验收。

第一次安全专项 [失败报告](evidence/s4-safe-platforms-20261023-122005-b26c43.json) 保留：正式入口仍读取复制配置中的云房Spawn(173.55,40.65)，仅修改场景Transform不足以改变入口，导致序章落地超时。通过PlayerConfig.Configure公共接口分别改为原入口(-18.25,-7.25)、(-18.5,-6.25)，无需重建候选。接线工具同步修正。

资产接线后Unity曾报告immutable package被修改；只读时间戳定位包内DingTalk-JinBuTi SDF.asset。此次未直接编辑包，但全局SaveAssets可能保存了编辑器已变脏的动态字体。新接线工具改为仅SaveAssetIfDirty本次配置/关卡；没有回写或恢复PackageCache。此提示不作为业务测试通过证据，需保留给框架维护诊断。

安全区第二轮 [失败报告](evidence/s4-safe-platforms-20261023-122758-68a5ed.json) 同样保留。直接采用旧入口Transform仍落地超时：旧Player碰撞体offset.y=0.848868、size.y=1.67，脚底为原点+0.013868；当前认可碰撞体为居中1×1.75。源坐标直接作为新根位置会嵌地。只对两个新入口做脚底坐标换算：序章配置Spawn=(-18.25,-6.361132)，山顶=(-18.5,-5.361132)，保留旧记录与原地形。没有修改任何已验证检查点、PlayerFeel或玩家碰撞体。第三轮仅复测本安全专项。

第三轮 [安全专项报告](evidence/s4-safe-platforms-20261023-123803-a23fcd.json) 总体FAILED：序章、山顶、Rest各9项完成，共27项；Crossroad正式进入完成，随后脚底119.875与期望119.75差0.125，未满足0.08断言。传送后JumpWindow支撑采样可能先于新位置物理稳定；测试新增真实脚底接近源平台且竖直速度稳定的等待，不放宽容差、不改地形。新增LaunchSafeCrossroad仅补测最后一处，前三处不重跑。报告整体不得标为通过。


Crossroad [单项补测11/11通过](evidence/s4-safe-platforms-20261023-124603-45f8b8.json)，脚底稳定119.765，未改断言容差。与第三轮序章/山顶/Rest各9项共同覆盖四处区域，共38个不重复检查（四处各9项，加保存退出及无运行异常2项）；不是一份38/38通过报告，第三轮整体仍FAILED。验证使用受控位置安排、真实物理落地及正式区域/时钟/保存链，不是连续键盘起跳路线，也不证明S5旗面编辑空间或完整危险覆盖。

实际改动：新增SafePlatforms/Prologue、Summit源地面探针及各自Config/Level；既有Rest、Crossroad只增加批准区域与tracker登记；新增WindwardS4SafeSetup、WindwardS4SafeAcceptance与筛选启动入口。原地形、四个原检查点、认可方案不改。当前无需再次WireApproved/Create/Prepare/ResumeUnwired。82/82保护项一致，见 [保护复核](evidence/s4-safe-platforms-protected-20261023.json)；场景接线hash见 [接线证据](evidence/s4-safe-platform-wiring-20261023.json)。字体异常独立保留于 [诊断](evidence/s4-safe-font-save-diagnostic-20261023.json)，不在消费项目中修改包资源。

接下来按S4装配正式三关（复用已解析迁移数据与已验证机关），消费批准安全区及显式挑战覆盖；接入prologue→forest→summit出口和目标入口，保留原跨房触发范围。山顶终点需明确接S6结尾事务，不能用空Next冒充通过。两个入口还需在正式关卡验证未激活后续检查点的死亡/续玩；已通过安全区受控检查不替代这些业务。没有Windows构建、全A01—A19或S7全路线结论。

## 2026-10-23 正式三关装配（入口业务验证进行中）

实际框架0.21.3、Unity6000.5.4f1、模板0.11.1/hash22dd884949be5e2697a2606d5da00c46。本轮未升级、部署或提交。只读核对现有差异并保留；S3人工已由用户确认通过。

新增 `Tools/Build-WindwardS4AssemblyPlan.py` 和 `Migration/Mountain/s4-formal-assembly-plan.json`，复用源Tilemap、机关、检查点解析数据。只复制缺少的33张地形PNG及原导入metadata；源Mountain只读。正式输出为 `Assets/Game/Levels/Windward`，不是重新创建候选。

[装配报告](evidence/s4-formal-assembly-20261023.json)：三关301张普通Tilemap/51172单元、114个原生成支撑、99个复用机关、40个原检查点、75个原Danger触发器。33个隐藏墙由现有Prefab独立承担，未重复铺到普通地图。保留来源active/enabled与跨房触发范围；入口做旧脚底到新居中碰撞体坐标换算，不动原检查点或认可碰撞体。四处批准安全区登记到正式tracker，其余显式Challenge，未使用CameraCheck/Confiner判安全。

出口配置prologue→forest→summit→ending；前两关Next显式链接，WindwardExit校验来源/目标。山顶ending要求S6消费者，未安装时拒绝提交，不冒充成功结尾。正式相机沿用已验证玩家参与者/冲量监听；原房间34组相机取景策略、独立背景表现/BGM和17个未解析内嵌背景Sprite单元仍不代表完整还原。

装配调用仅执行一次；同步大量资产期间MCP未应答，第9次正式重连恢复，三关报告与资产全部已保存。没有重放装配。装配前编译0error/0warning；装配后Console错误0，连接器留下WebSocket keepalive/close警告，不改连接器。报告Vector2改为显式x/y，避免Newtonsoft递归。

新增LaunchFormalEntries，只针对新正式三关入口死亡/复生控制、保存续玩、真实出口与S6门槛，复用Boot和隔离存储。尚未启动，编译结果与执行报告待补。已通过22/9/26、表现23、生命周期18、世界13以及安全区27+11不重跑。[82项保护全部一致](evidence/s4-formal-protected-20261023.json)。S4整体未完成，S7全分支、S8构建不在本轮结论中。

### 正式入口增量结果

[132753-62e108](evidence/s4-formal-entries-20261023-132753-62e108.json) **PASSED，40/40，errors=[]**。三关分别在未触发后续检查点的入口基线：真实Danger接触致死、一次恢复计数、复生后控制与稳定落地、保存退出、读回原入口/死亡数/RunId、正式Continue再落地。序章与森林经场景内原出口触发提交下一关、释放旧玩家/场景并写目标存档；错误来源拒绝，山顶ending未安装S6事务时不提交假转场。本次续玩在同一Play内退出回菜单后进入；跨新Play续玩沿用既有独立9项证据，未重跑。

测试使用受控移动原危险触发器至入口（随后恢复运行时原位置）和放置玩家至出口，不代表三关连续键盘全路线。未更改场景原危险位置、检查点或地形。等待包含真实支撑与竖直速度稳定；没有重跑已通过S3或未受影响专项。

[正式资产只读结构核对](evidence/s4-formal-structure-20261023.json)：三关Missing Script均0，四处安全矩形实际min/max与批准值一致。区域停表规则沿用之前27+11专项，新增正式专项验证已装配数量和会话绑定，不冒充再次完整区域物理测试。

编译重连第2次恢复后Console0error/0warning；LaunchFormalEntries仅一次，Play重连第2次恢复。最终已退出Play并自动返回FrameworkScene，未编译，Console0error/0warning。装配的暂时MCP失败不是业务FAILED报告；首次失败历史均保留。

下一步：补齐原房间相机范围与切换策略、17个内嵌背景Sprite来源及背景/BGM表现，安排死亡复生人工观感/听感签收，再核对S4剩余门槛。不要重放Assemble，也不执行Create/Prepare/ResumeUnwired；只修正已生成资产。S6结尾、完整R/重开，S7全分支与原解法，S8Windows构建保持阶段边界。

## 2026-10-23 原房间相机／背景／BGM 收束

详见 [专项记录](S4-room-presentation-20261023.md)。现有三关增量接入34来源CameraCheck（32启用、2禁用）、30固定/2跟随相机及原触发范围，按公开注册/切换/场景参与者消费；三张原背景跟随输出相机，三首原BGM按0.5秒淡入、0.3源音量循环，恢复不重启，退出释放。17单元追到旧场景原生空纹理Sprite，原样迁移并补齐引用，不猜图。

限定表现42/42通过，随后审核报告发现16:9视口恰好等宽引起Confiner可移动区域退化。新增专项实际FAILED保留；只启用两处现有Confiner的OversizeWindow骨架求解，原边界/镜头不改，补测15/15通过。34来源接线核对一致、Missing Script0、82保护项一致。三关截图实际查看；最终FrameworkScene编辑态、Console0error/0warning。未重跑S3、40项入口或其他未受影响通过用例。

下一步：人工确认死亡复生和新增房间切换/音乐观感，按第7节阶段依赖与第12节Q01—Q08审计S4门槛，不能凭自动报告代替人工签收或提前宣布S7全路线/S8构建通过。不要再次Wire/Assemble/Create/Prepare/ResumeUnwired；已装配资产只做明确增量修正。

## 2026-10-23 S4 门槛审计（房间表现之后）

本次重新读取实际 Windward 会话：FrameworkScene 编辑模式，未 Play、未编译、未更新资产，Console 无 error/warning。Unity 6000.5.4f1、解析 Ember 0.21.3；未升级或部署。只读会话查询成功，无需重连。本次为源码、证据与文档审计，没有运行新用例，也不将当前空 Console 作为新代码编译证明。

按主实施文档第7节 S4 六项核对，**S4 尚有实施和增量验证缺口，不是只剩人工签收**：

| S4 门槛 | 当前依据与结论 | 尚需工作 |
| --- | --- | --- |
| 关卡表、区域归属、正式引导 | 三关装配与40项入口报告；四处批准安全区，27项保留在整体FAILED报告内、Crossroad另11项通过 | 不重跑；全路线区域设计属于S7 |
| 两白盒与准备事务 | 22项业务链、9项新Play续玩，正式三关另40项 | 不重复创建或装配 |
| 稳定检查点、原版世界策略 | 四原检查点26项；世界策略13项；生命周期18项 | 世界策略13项是独立云/螳螂死亡，不能替代组合后死亡 |
| 计时、死亡去重、复生、相机历史 | 22项业务、23项表现、42项房间表现及Confiner修复15项 | 人工确认死亡/复生、EUI遮幕、冲量、房间切换和BGM |
| 关尾与组合死亡复位 | 正式入口40项覆盖前两关出口；S3连续组合路线已过 | **尚缺“载具受风→跳离→蒲公英→挥旗”完成后接真实死亡与恢复的组合增量证据**；不得把两份独立报告拼成同一条路线通过 |
| schema和供S5调用的最小保存链 | WindwardProgress已有收集ID、背包、旗面字段；SaveAsync通过CheckpointSaveSession冻结保存 | **WindwardFlowModule._progress仍为私有，尚无公开读取副本/提交产品进度入口**。现有运行报告只证明检查点/统计；需补可供S5消费的接口和非空数据保存恢复专项 |

### 下一步实施顺序与验证边界

1. 先补 S4 产品进度接合：提供独立副本读取、校验后原子提交，约束活动轮次和转场状态；不向调用者暴露内部可变引用。统计仍由唯一 Clock 写入，不能被贴纸调用者覆盖。保存失败保留已提交成果及诊断，允许显式重试；不新增第二套存储。
2. 增量验证非空收集/背包/旗面数据经现有组合保存读回，输入与返回副本修改不污染已提交状态，无效提交不改变旧状态，旧轮次/转场提交被拒绝。使用新的隔离存储，不写之前通过报告的存档。不实现S5拾取、放置或EUI编辑器。
3. 在已验证组合的终点增加死亡/复生尾段，观察风、弹射凭证、承载、原版载具回位和控制恢复。只为这一新增生命周期边界安排受影响的组合路线，不重跑其他S3用例。不能只用受控传送或单独通知机关冒充连续组合。
4. 安排可保留现场的人工入口，逐项记录死亡复生、遮幕、冲量、房间切换、背景与音乐；自动化不能代替用户签收。目前尚未收到这些S4人工结果，S3人工全通过结论不扩展到S4。

Q01—Q08继续沿用已批准产品决定，不重新询问。完整R/重开/结尾历史属于S6，13项定义与11个拾取点实现属于S5/S7，三关所有原解法属于S7，Windows构建和完整A01—A19属于S8。当前不将这些后续阶段内容误列为S4框架阻断，也不提前宣布通过。

本次仅更新自有文档与状态索引；所有首次失败和后续修复报告保留。文档链接审计的既有问题是只读技能引用 `../../../platformer-2d/ProjectActions.md` 缺失，不在本项目修改该技能。

## 2026-10-23 产品进度与组合死亡白盒闭合

此前门槛审计指出的产品进度入口缺口已实施：`ReadProgressSnapshot`返回带RunId/Revision的深拷贝，`TryCommitProgress`校验后原子提交，Clock仍独占统计；保存继续使用既有组合记录和槽位0。无效/过期/离场提交拒绝，已收集成果不能撤销，写入失败保留已提交内容并允许重试。[产品数据23项](evidence/s4-product-progress-20261023-150122-3b4678.json)和[新Play恢复6项](evidence/s4-product-progress-20261023-150518-15d5a7.json)均PASSED、errors=[]，使用本轮隔离存储的非空合成内容，不代表S5贴纸业务已经实现。

[组合死亡14项](evidence/s4-combination-death-20261023-160014-33e273.json) PASSED、errors=[]：既有S3 Falling白盒运行时接入S4参与者，从原位置基线连续键盘受风载具→承载→跳离→蒲公英→挥旗生成风，接真实伤害死亡与恢复；验证风清理、条件回位、回位事件原位置(180.50,172.50)、原检查点落地及控制、无弹射/承载/动作残留、新输入再次挥旗、保存退出。没有新建或保存候选，未调用Prepare/Create/ResumeUnwired。诊断基线通过公开API安排，不冒充触发器验收。

正式forest尝试3份FAILED及白盒2份断言FAILED全部保留，详见[专项记录](S4-product-progress-and-combination-20261023.md)。正式危险范围未改：原白盒路线直接移入完整森林时在组合前碰危险带，仍待S7原解法核验；不能把白盒14项说成正式森林全房通过。白盒断言修正仅涉及往返净位移和回位后继续下落的判断，未改机关或手感。

实际业务修复还包括WindwardRoomPresentation释放时检查已销毁的音乐/背景/相机对象，修复退出Play销毁顺序引起的AudioSource MissingReferenceException；后续退出Console未再出现此异常。首次编译事件类型错误及运行失败完整记在专项文档。

最终FrameworkScene编辑模式，未运行/未编译，Console0error/0warning；[82项保护核验一致](evidence/s4-product-progress-protected-20261023.json)。正式重连均在上限内恢复，最后编译第2次、最后Play第1次恢复，无操作重放。没有重跑未受影响的既有通过用例。

下一步先安排S4死亡/复生、EUI遮幕、冲量、房间切换/背景/BGM人工签收；自动证据不能替用户确认。S5可消费本轮产品接口。S6完整R/重开/结尾历史、S7正式森林已发现路线问题及全部原解法、S8Windows构建仍保持阶段边界。

## 2026-10-23 S4 人工入口已打开

[人工入口及步骤](S4-keyboard-manual-20261023.md)已实现并启动一次。正式序章入口稳定落地，EUI、原房间相机与 BGM 就绪，最终 Console 无错误／警告；Play 保留。记录为 `evidence/s4-keyboard-manual-20261023-164628-697990.tsv`。未重跑自动通过用例。当前等待用户检查死亡／复生、遮幕、冲量、房间切换、背景／BGM，尚未签收 S4。测试期间不刷新脚本或退出现场。

## 2026-10-23 人工入口重开请求与编译门槛补充

用户反馈切回编辑器触发编译并在 Play 中报错，要求重新打开入口。已将主动编译及人工交接门槛写入 [人工入口开发记录](S4-keyboard-manual-20261023.md)，并由 AGENTS.md / CLAUDE.md 自定义区引用；不修改框架。具体错误和重开结果以本轮后续 MCP 核对为准，先前 READY 不代表本轮现场正常。

本轮重开结果：首次 MCP 不可用按正式规则第10次恢复。Console现存6条连接失败错误及1条桥接重载恢复警告已保留到 [原始Console](evidence/s4-manual-reopen-console-20261023.json)，未观察到用户先前现场的其他报错，不能据此断定根因。随后编辑模式显式请求刷新与脚本编译，提前注册 compilationFinished 与 assemblyCompilationFinished 记录：2026-10-23 17:11:02.8263855 编译完成、编译错误0；域重载后 isCompiling=false、isUpdating=false、scriptCompilationFailed=false，Console0错误/警告。编译重连第2次恢复。

门槛通过后仅启动一次人工入口，新记录 [s4-keyboard-manual-20261023-171433-05e639.tsv](evidence/s4-keyboard-manual-20261023-171433-05e639.tsv)。Play重载第2次重连恢复，实际 READY prologue、玩家(-18.25,-6.36)、BGM播放、未编译/未更新，Game已聚焦，Console0错误/警告。保留Play供用户验收；未修改玩法代码、未重跑自动通过用例。人工签收仍待用户。

## 2026-10-23 用户人工签收与S4收束

用户明确确认本轮死亡／复生、EUI遮幕、镜头冲量、房间切换和背景／BGM人工全部通过，现场可释放。当前真实现场已为FrameworkScene编辑态。本轮不重跑通过用例。第7节六项门槛与Q01—Q08边界已核对，S4已签收键盘基线收束、S5可继续；详见[收束与Loading评估](S4-closeout-and-loading-review-20261023.md)。用户新增的Loading统一建议有现有公开接口支持，当前仅评估未实施，保留原签收及全部失败证据。

## Loading统一实施前发现契约缺口

用户授权统一并要求尝试过渡块参数；已在现有Prefab临时contents实际试参，公开编辑器预览抛空引用，未保存正式资源。更深入核对确认非缩放过渡与恢复事务暂停/揭幕时序不能直接保留已认可行为；上一轮“现有接口足够”的判断已收窄。详见[具体参数、失败与框架契约](S4-loading-contract-gap-20261023.md)。统一实现及人工入口未交付；S4已签收基线保留。
