# 普通跳节奏：诊断候选拒收与模板契约交接

2026-10-20 消费更新：Ember 0.20.2 / platformer-2d 0.7.0 已提供独立普通跳契约，Windward 已实际接入新独立候选；普通短/长跳节奏校准、移动/特殊跳隔离和原局部路线通过，详见 [消费与实测](S2-ordinary-jump-candidate.md)。本单旧诊断失败与交接要求继续保留；“缺接口”已解除，人工手感和完整S2门槛尚未签收。

2026-10-19。Unity 6000.5.4f1 / Ember 0.20.1 / platformer-2d 0.6.0。ember-platformer-tune-feel 门禁返回null。Mountain、框架、PackageCache只读。S2未通过，手柄暂缓。

## 实际工作与结果

正式Copy从RestoreFeelCandidate派生完整独立方案 `Assets/GameResource/Resources/Config/WindwardPlayer/WindwardJumpRhythmDiagnostic.asset`，通过SerializedObject/Undo修改和Validate/Compare/Save保存。移动配置序列化完全一致、Jump不共享；[差异仅7个跳跃字段](evidence/s2-jump-rhythm-diff.txt)。未设项目默认、未修改原候选或特殊跳代码。

诊断值：初速度22、基础重力60u/s²、松键限速12、下降倍率2、下降限速20。目的为测试普通跳加快后的隔离能力，**不满足特殊跳保持要求，拒收，不作为体验默认**。

真实Play→Main→白盒，Input System合成键盘，fixedDeltaTime=0.02；两方案各测40ms、600ms及旗跳，再跑诊断候选原序章局部路线。编译后及运行后Console均0错误，无截图。见[运行报告](evidence/s2-jump-rhythm.txt)、[物理步汇总](evidence/s2-jump-rhythm-trace-summary.json)及 `evidence/restore-feel/rhythm-*.tsv`。

| 方案/输入 | 高度 | 上升秒 | 下落秒 | 全程秒 |
| --- | ---: | ---: | ---: | ---: |
| 保留候选/40ms | 1.597 | 0.30 | 0.34 | 0.64 |
| 诊断候选/40ms | 1.888 | 0.22 | 0.20 | 0.42 |
| 保留候选/600ms | 3.980 | 0.52 | 0.52 | 1.04 |
| 诊断候选/600ms | 3.816 | 0.36 | 0.28 | 0.64 |
| 保留候选/旗跳 | 3.191 | 0.46 | 0.48 | 0.94 |
| 诊断候选/旗跳 | 1.496 | 0.22 | 0.18 | 0.40 |

表取MotionTrace首个正Y速度提交样本→位置首个峰值→首次idle落地样本，误差至少一个0.02物理步。位置观察和速度提交不是同一求解相位。运行报告另保留Update/HasGroundSupport观察时刻，包含输入到离地延迟，不与表混用。未把Jump状态片段冒充完整滞空。

两种旗跳均只生成一次风/音效，但轨迹保持断言明确FAIL。原路线同键序通过两级台阶，在 `candidate gap flag supported` 失败：缺口准备处不再满足地面支撑，未完成缺口和墙顶。**不能据此断言缺口不可达，也不能称路线通过。**独立失败轨迹 `rhythm-diagnostic-route.tsv` 未覆盖上轮通过的candidate-route.tsv。已因特殊跳退化拒收，不改场景或特殊跳来通过。

## 旧版节奏依据

只读Mountain的PlayerControl.cs、Player.prefab及TimeManager.asset。旧固定步0.016666668，顺序StateCheck→GracityControl→MoveControl→JumpControl，刚体重力0。

- 初速度14，minJumpFrames=1、maxJumpFrames=12；保持期内恒速，松键/超时当步重力已执行过，仍保留速度一拍。
- 非挥旗/蘑菇时 `isSlowDown=inputJump`（源码344附近），不是固定false。按住时±5速度内每步减1，其他自由飞行每步减2，下降限速-20。
- 旧长跳不是单抛物线，短跳也不是瞬时松键限速。

[规则推算脚本](../../Tools/Measure-OldOrdinaryJump.ps1)直接读取Prefab参数并记录源码/Prefab SHA256，输出[估算与边界](evidence/old-jump-rhythm/summary.json)。40ms估算高度1.633、上升0.167/下降0.172；600ms高度4.033、上升0.367/下降0.334。假设首次物理步输入、无遮挡、即时离地、无土狼重复触发/风/墙/平台，最后过零插值。**不是旧Unity运行实测**，不能签收手感；没有导入旧控制器。

## 给框架／模板维护的交接

这是普通跳竖直策略的新需求。[历史T01动作接管单](T01-action-contract-gap.md)已在0.6.0交付，本单不撤销结论，也不认为现有API违反原契约。

源码证据：`PlayerJumpFeel.Resolve`两种模式最终都产生共享GravityScale；Apex/FallGravity/FallLimit也共享。`PlayerVerticalMotion.Apply`使用这组配置，OverrideGravity为internal且每次Observe清零。sealed的`PlayerJumpState`无恒速保持期或按住限定的顶点策略。T01 `PlayerActionLease.SetVertical`只在动作/竖直通道存活时控制重力；旗跳Action.End后提交ExternalMotion.InitialVelocity，随后回到共享重力；公开ExternalMotion请求无重力字段。

所需契约由维护方设计正式API：

1. 一次合法普通起跳可配置保持期/松键策略及其完整上升、下降的独立竖直参数；现有方案缺省行为兼容。或提供等价公开扩展，使项目配置旧规则，模板仍是唯一速度/重力提交者。
2. 明确区分普通起跳、旗跳/回弹等外部起跳、墙跳和自然下落，不能只按 `jump` 状态ID识别。
3. 定义被挥旗/墙跳/发射/死亡/受击/落地/暂停恢复/关卡退出打断时的清理与恢复；旧owner不影响新会话，瞬态策略禁入快照。
4. 接入正式Scheme Copy/Validate/Compare/Save和运行冻结捕获，通过模板正式消费升级交付，不让项目改模板私有字段补洞。

复现：FrameworkScene编辑模式调用 `Game.WindwardPlayer.Editor.WindwardFlagAcceptance.LaunchJumpRhythm()`。维护方在框架隔离白盒复现，不占用Windward编辑器和存档；可只读两方案/轨迹。复现器状态DIAGNOSTIC COMPLETE只表示采样结束，报告中的FAIL仍是失败，不是验收通过。

交付验证：短/中/长按各测恒速期、峰值、完整下降和同高落地；按住/松开顶点差异；普通策略变化时旗跳/挥旗回弹/墙跳轨迹保持；缓冲已松键、不同固定步/渲染帧率、碰顶/墙顶、动作中断/旧owner、冻结A/编辑B、死亡及快照边界。提供真实版本、源码和运行证据后，由Windward正式消费再跑键盘及原路线。不能以公式/编译代替。

影响S2普通跳还原和原路线复验；S7三关原解法尚未到阶段。当前移动与特殊跳候选保留，普通跳节奏校准未完成，不跳过S2。未执行多帧率矩阵、实机手柄、完整三关、构建、提交或推送。本交接单仅本地落盘，未发送其他对话。

结束现场已恢复保留候选人工入口：Play=true、frame=6265、冻结speed=10/launch=15.6/gravity=3，真实键盘观察器就绪。见 [恢复证据](evidence/s2-jump-rhythm-restored.txt)。最终Console 0错误。
