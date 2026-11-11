# S4 收束与 Loading 统一评估（2026-10-23）

> 当前状态（2026-10-23）：用户已确认死亡遮幕与框架 Loading 统一后的人工验收通过、现场可释放。S4 键盘范围含统一版本已收束，S5 依赖就绪；实际 Ember 0.21.4 / Unity 6000.5.4f1，模板 0.11.1/hash 不变。见[S4 最终收束与 S5 接续](../archive/stages/S4-final-and-S5-handoff-20261023.md)。下文历史状态、失败及评估保留，不代表当前阻断。

## 签收与真实现场

用户明确确认：“死亡／复生、EUI 遮幕、镜头冲量、房间切换和背景／BGM 人工验收都通过，现场可释放。”该结论覆盖本轮人工键盘范围，来源为用户，不能扩展为手柄、全路线或构建通过。

对应人工会话：[操作记录](evidence/s4-keyboard-manual-20261023-171433-05e639.tsv)。本轮 MCP 核对已在 FrameworkScene 编辑模式，未 Play、未编译、未更新；不需要再次退出。实际 Unity6000.5.4f1、Ember0.21.3；模板部署基线platformer-2d0.11.1/hash22dd884949be5e2697a2606d5da00c46沿用，未升级或部署。本轮只读源码与维护文档，不运行自动用例。

## 第7节 S4 门槛收束

| 门槛 | 已有证据与边界 |
|---|---|
| 关卡表、区域、正式引导 | 三关装配、40项正式入口/出口；四处批准安全区。安全区27项位于含失败报告内，Crossroad另11项通过，不把首次FAILED整体称为通过 |
| 两白盒、准备事务 | 22项业务链、9项新Play续玩；不重复创建或部署 |
| 稳定检查点、世界策略 | 四个原检查点26项、世界策略13项、生命周期18项；保留原坐标与条件复位 |
| 计时、死亡去重、复生、相机 | 23项生命表现、42项房间表现、Confiner修复15项；本轮用户人工签收补齐 |
| 关尾、组合死亡 | 前两关显式出口已测；连续组合后死亡白盒14项通过，不能覆盖正式森林危险带失败 |
| 最小保存、S5接口 | 产品数据23项、新Play非空恢复6项；ReadProgressSnapshot/TryCommitProgress供S5使用 |

因此，**已实现并获用户签收的 S4 键盘基线已收束，可作为 S5 依赖**。各报告索引与失败链见 [实施记录](S4-implementation-20261022.md)、[产品与组合专项](S4-product-progress-and-combination-20261023.md)、[房间表现专项](S4-room-presentation-20261023.md)。首次失败、修复、复测证据全部保留。

Q01—Q08无新增待决策：手柄暂缓未验；S5仍需13定义/11拾取点及旗面事务；S6完整R保存回菜单、独立重开、结尾历史；S7正式森林Falling危险带路线及全部分支/原解法/拾取可达性；S8 Windows与完整A01—A19。上述范围不算S4新框架阻断。

## 死亡与 Loading 的实际调用链

1. WindwardLife.OnDeath计数、音效、镜头冲量并启动Recover；延迟1.3333334秒后调用PlayerCheckpointRecovery.RecoverAsync。
2. Recovery先按Death原因恢复同场景WorldResetScope，再调用PlayerModule.RestoreCheckpoint。
3. RestoreCheckpoint使用flow.RequestInPlace<GameplayState>；FromScene与ToScene相同、SkipSceneLoad=true。这是同场景原位准备/交接，不是卸载并重新加载关卡。
4. Ember EUIManager.RunSceneTransitionWithLoadingAsync明确接受TransitionType.InPlace，所以这次恢复仍会打开默认Loading。
5. 项目EUIWindwardRebirthPage另按DeathElapsed采样原遮幕动画：约0.533秒后闭合，1.283秒闭合完成，1.533秒后展开。两套表现承担了重复遮挡职责。

源码依据：Assets/Game/Module/WindwardFlow/WindwardLife.cs；Assets/Game/Module/Player/PlayerCheckpointRecovery.cs；PlayerModule.cs；当前包Core/Runtime/State/EmberStateMachine.Transitions.cs与UI/Runtime/EUIManager.cs；Assets/Game/UI/Runtime/Framework/EUILoadingPage.cs及Settings；包UIExtension/Runtime/Components/EUITransitionBlock.cs。包只读。

## 统一方向与未实施边界

**可以统一复用框架Loading，无需为死亡重载场景，也没有证据要求先补框架能力。** 已有useProgressBar/useProgressNumber同时关闭时跳过假进度展示计时，仍等待本次必要准备成功；EUITransitionBlock支持颜色、排布、方向、曲线、时长与错开间隔。RunWithLoadingAsync提供公开操作包装，已有Loading期间的场景请求可绑定同一层遮幕。

建议保留死亡动作/声音/镜头冲量/检查点与计时逻辑，仅由框架Loading承担遮幕，移除项目原遮幕的重复显示。通过正式EUI开发中心配置/生成，不修改EmberManaged块或包私有字段。不能只关进度视觉而保留第二层遮幕，也不能把死亡阶段改成不计时的普通加载阶段。

实际实施还须协调：世界复位在遮挡完成后发生；复生动画不被提前开幕/重复闭幕吞掉；CanInteract/Completion与控制恢复保持一致；死亡暂停、退出/取消、重复死亡不留下Loading所有权。当前项目遮幕用游戏时钟采样，框架过渡的时间基准和暂停行为需增量核验。不能简单用RunWithLoadingAsync包装整个Recovery并在回调里等待同一被遮幕持有的Completion，这可能形成相互等待；必须按公开请求/提交/展示完成顺序设计，或沿既有InPlace拦截链收敛。

这是用户在签收时提出的后续统一需求，**本轮仅完成源码评估，尚未改动或验证统一版本**。保留已签收基线；改动后只测受影响的死亡/复生遮幕、暂停/取消与正常转场展示，不重跑未受影响S3及保存链。若无法通过现有公开接口保持时序，再提供具体复现与所需契约交回框架维护。

后续实施核对更正：上一节现有接口足够的结论未覆盖暂停和揭幕时序。已实际尝试参数但预览失败；具体来源与所需公开契约见[实施缺口](S4-loading-contract-gap-20261023.md)，不将旧评估作为实现完成依据。
