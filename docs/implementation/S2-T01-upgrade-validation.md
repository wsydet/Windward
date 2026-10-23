# S2：T01 升级消费复验

2026-10-18。恢复 S2 接入前的公共契约复验已通过；本记录不签收 FlagWave 或 S2 出口。

## 当前版本

- Unity 6000.5.4f1；连接实例 `Windward@14c64878d656e2e5`。
- manifest 为 Ember `v0.20.1`；packages-lock Git hash `edcdc4e85fd8bb288a616ed5b5cee458bd897856`。
- 实际加载包 package.json 版本 `0.20.1`，包指纹 `3ad29ca2ba8f79e4a4374bbfcb6bfc2167acf881`。Git hash 与包指纹是不同字段。
- 正式部署记录 platformer-2d `0.6.0`，内容 hash `3c18689d3f9099062436d8eb107b2c7e`，deployedAt `2026-10-17T20:01:16.0006767Z`；记录的 frameworkVersion 仍为 `0.20.0`，原样保留，不手改为包版本。
- 用户已在本地升级，本轮未重新初始化或执行模板覆盖部署。技能 `ember-platformer-add-state` 的正式执行检查未返回阻断原因。

## 实测证据

通过 Unity MCP 在 Windward 运行 `PlayMode`、组过滤 `.*ActionContract_.*`。任务 `154b91675a0c497782697a19c53b6212`：**29/29 通过，0 失败、0 跳过**，测试计时 48.0657001 秒。完整结果见 [原始 JSON](evidence/s2-t01-upgrade-playmode.json)。

初次误用 EditMode 命中 0 项，任务 `e2dce37a0f9f40aca27197d8130e3564`；其 Passed 标记不计作任何验收。

| 交接单契约 | 本轮实测 |
| --- | --- |
| 零速零重力真实动作 | 0.01、0.02、0.03333333 秒步长，跳起后 y 均保持 1.144684；gravity=0；真实状态 project-probe |
| 原 ReplaceVelocity 语义 | y 1.144684→1.026964，gravity=3；速度替换仍不是重力接管，历史复现继续成立 |
| 分段释放 | 水平、朝向与竖直释放分别恢复；动作尚活动时快照仍拒绝 |
| 外部风合成 | AddVelocity / ReplaceVelocity / ForcedRise 只在释放的轴恢复 |
| 弹射事务 | Busy/guard 拒绝保留动作；接受前退出；退出回调禁用宿主不登记到旧会话 |
| 生命周期 | 死亡/受击优先、owner 和宿主禁用/销毁、准备异常、旧代租约、双宿主及暂停隔离 |
| 物理边界 | 碰墙、碰顶、墙跳保护交接和重新墙跳 |
| 冻结和正式流程 | 正式 Scope 恢复、准备取消/非法配置保留现有动作、已提交进度保存退出；独立方案复制/重载及真实 FSM 动画观察（普通/战斗两种根） |

现有 Windward 风规则纯数据回归同时复跑 **25/25 通过**，见 [报告](evidence/s2-wind-matrix.txt)。没有用这些纯数据结果替代碰撞场景验收。

## 项目接入约束

真实来源为 `Assets/Game/Documentation/platformer-2d/ProjectActions.md` 与当前 `PlayerActionState.cs`。

1. FlagWave 继承 `PlayerActionState`，通过项目根的 `project-action` 请求组进入真实叶子。水平、朝向、竖直、自动转换等由每次激活的 `PlayerActionLease` 管理。
2. 悬停用 `SetVertical(0, 0)`；弹道用一次速度和真实重力，不能另加玩家 FixedUpdate 补偿。后段释放相应轴，但保留真实动作直到声明出口。
3. 可变参数通过 `IPlayerConfigurationCapture` 递归冻结；状态构造复制标量。独立图、方案与动画通过正式复制/保存流程配置，不修改内置默认图或模板私有字段。
4. Launch 退出回调只清理本次动作资源；不再依赖 Accepted 通知解除动作锁。风场弱化、资格刷新仍是 Windward 产品规则。
5. 源码复核：旧 PlayerControl 252—263 行在落地且非挥旗/非起跳，或 isRefresh 时将自有风弱化并启动寿命；266—269 行弱风且非挥旗时恢复资格。WindArea 只在 isStart 后计时。不得把正常 FlagWave 退出直接等同于风场销毁或从生成时开始 1.5 秒倒计时。

## 阶段结论与下一步

T01 原公共能力缺口已在当前消费版本提供，且本项目内执行的模板契约回归通过，可以继续 S2 项目接入。原缺口单保留为 0.5.0 历史证据。

尚未完成：FlagWave 项目状态/独立图和动画接线、资格刷新、旗跳与反冲、风场触发和寿命、挥旗音效、正式白盒组合验证、实机 Xbox。下一步先落实风场强→弱→失效和单自有风替换，再将上述生命周期接入 FlagWave 与唯一玩家运动链。**S2 门槛仍未通过；S3 未接入、未签收。**
