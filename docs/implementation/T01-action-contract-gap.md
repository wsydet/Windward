# T01 项目动作接管契约缺口

> 2026-10-18 升级复验：当前 Ember 0.20.1 / platformer-2d 0.6.0 已提供公共项目动作契约，Windward 内执行的 29 项 PlayMode 契约回归全部通过。详见 [升级消费复验](S2-T01-upgrade-validation.md)。以下保留 0.5.0 缺口原始复现；不再作为“当前接口未交付”的结论。FlagWave 产品接线和 S2 出口仍未完成。

2026-10-18，待框架／platformer-2d 模板维护流程处理。本文件是 Windward 本地交接单，未修改框架仓库、模板快照或 PackageCache，也未向其他对话发送消息。

## 版本及影响

Unity 6000.5.4f1；Ember 0.20.0，包指纹 1a258e762a5636f83c19cd9674e0a60ede7236c1；platformer-2d 0.5.0，部署 hash b0d2b8954453f5eefeb8f094854c24eb。

S2 已实现风合成数据层，但当前 T01 不能支撑具有独占运动、悬停、动画状态和中断所有权的 FlagWave。影响 S2 空中挥旗/旗跳/后段释放与 A03/A18/A19，S3 弹射打断挥旗及组合运动，后续 S4 死亡/换关清理和瞬时快照禁采。S5 稳定安全区 InteractionLock 是另一个现成能力，不将它误报为缺失。

## 可重放运行复现

编辑模式打开 FrameworkScene，调用 `Game.WindwardPlayer.Editor.WindwardWhiteboxAcceptance.Launch(false, true)`，保持 Game 正常运行。使用正式独立开发存储，正常进 Main，再由 EnterLevel 进入白盒，通过 Input System Space 起跳。在空中登记：

```csharp
new PlayerExternalMotionRequest("windward-action-contract-probe",
    PlayerExternalMotionMode.ReplaceVelocity, Vector2.zero,
    priority: 100, lockInput: true)
```

启用的 PlayerController 组件作为 owner，0.2 秒后得到 [真实探针报告](evidence/s2-action-probe.txt)：起点 y=3.042539，终点 y=2.92482，下移 0.117719；ComposedVelocity=(0,0)，gravityScale=3，状态 fall。ForcedRise + Vector2.zero + duration=0.2 被参数检查拒绝。释放租约后正常落地，正式返回菜单。

这不表示 ReplaceVelocity 违背当前文档，而是证明它不提供动作零重力接管。旧 PlayerControl.GracityControl 的挥旗准备段将速度衰减到零，执行段在 TempFree 前不走普通重力。Q02 允许适配时窗，不能因接口不足悄悄取消互斥阶段。

## 源码及公开 API 核对

[公开 API 反射报告](evidence/s2-public-action-contract.txt) 只读取成员元数据，未调用或写入私有成员。

1. PlayerContext.MotionControl、PlayerMotionControl、PlayerMotionChannels 为 internal。父状态和 Wall/Vertical/Correction 后处理依据这些通道避让，独立项目程序集无法合法取得同样的动作所有权。
2. PlayerVerticalMotion.OverrideGravity 为 internal。自有叶子写 Motor 重力后，Controller 的 VerticalMotion.Apply 仍会重写。不能另加 FixedUpdate 或每步补偿重力形成第二套驱动。
3. ExternalMotionRequest 无动作通道或任意重力字段。ReplaceVelocity 只替换速度；ForcedRise 只接受正 Y、正时长。InteractionLock 限稳定地面并冻结 FSM，不能代替空中挥旗。
4. PlayerLaunchTarget2D.TryLaunch 在内部动作接管时先返回 Busy，之后才发 Accepted。若仅公开 MotionControl 而不配套打断事务，“弹射优先于挥旗”仍不成立。此点来自源码审查，尚未创建 FlagWave 后动态复现，不冒充组合运行验收。
5. PlayerController 没有公开状态请求入口，ExternalMotion.md 也明确任意 FSM 打断未开放。通用 FSM 可定义节点，不代表玩家宿主已提供动作接管和清理契约。
6. PlayerSchemeCapture.CaptureDefinition 对其余 Definition 返回原资产。项目可变配置不能靠增加序列化字段就宣称冻结，需要正式捕获扩展或明确支持的项目配置捕获接合点。

## 所需最小契约

名称由模板维护方设计，需求为以下语义：

- 项目动作按会话/激活代数取得和释放水平、朝向、自动转换、墙/攀边、竖直/重力、纠正职责；旧 owner 不得释放新 owner，沿唯一 Motor 写入链。
- 零速度/零重力阶段、反冲、旗跳、部分释放的切换；Windward 业务仍留项目。
- 正式状态请求或宿主认可的动作扩展点，让 FlagWave 成为真实互斥动作，动画观察与实际状态一致。
- 弹射、死亡、转场和禁用的优先级及取消事务；接受弹射前按契约结束项目动作，保留拒绝/Busy 语义，旧回调不能清理新动作。
- 动作瞬时状态参与现有快照拒绝；检查点组合保存保留已提交成果。
- 自有动作配置的冻结、复制、恢复候选生命周期接合点，不能运行中浅读源 SO。

交付后走项目中心正式消费，再测空中悬停、正常退出、部分释放、碰顶/墙、暂停、弹射打断、死亡/转场、旧 owner 延迟释放和配置冻结隔离。仅公开几个 internal 成员不等于完整交付。

## 独立工作及出口

WindwardWindContacts 已实现 16 格规则与来源租约，Unity 编译后 [25 项纯数据回归](evidence/s2-wind-matrix.txt) 通过。原图、音频、贴纸定义/拾取来源、风规则和原序章几何已准备。碰撞触发、风场寿命、FlagWave 状态、挥旗音效及 T01 Motor 接线尚未完成，S2 出口保持未通过。
