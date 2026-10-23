请在 Ember 框架／platformer-2d 模板维护流程中核查并补齐 Windward S2 的 T01 项目动作接管契约。此提示授权相关实现、回归、项目中心正式保存及必要版本 Bump；不自动授权 Git 提交、推送或发布。不要修改或部署覆盖 Windward，也不要修改旧 Mountain。

请先完整阅读：
1. C:\Users\wuyu\My\Windward\docs\implementation\T01-action-contract-gap.md
2. C:\Users\wuyu\My\ember-unity-framework\docs\dev\mountain-rebuild\01-framework-template-assessment.md
3. C:\Users\wuyu\My\ember-unity-framework\docs\dev\mountain-rebuild\02-new-project-implementation.md（重点第 5.2、7、12 节）

遵循适用 AGENTS.md、CLAUDE.md 和模板工作流，保护已有改动，先核对活动 Assets、已保存模板及真实接口。Windward 消费基线为 Unity 6000.5.4f1、Ember 0.20.0、platformer-2d 0.5.0；准确指纹见交接单。

复现：FrameworkScene 编辑模式调用 Game.WindwardPlayer.Editor.WindwardWhiteboxAcceptance.Launch(false, true)，正式入口和独立开发存储下，通过真实 Input System 起跳，空中登记 ReplaceVelocity(Vector2.zero, priority:100, lockInput:true)。0.2 秒内 y 从 3.042539 降至 2.92482，合成速度为零但 gravityScale=3、状态 fall；ForcedRise 零 Y 被拒绝。证据在交接单同目录 evidence/s2-action-probe.txt 和 s2-public-action-contract.txt。请只读现成证据，在框架自己的隔离白盒复现，不占用 Windward 编辑器或存档。这证明能力不足，不是断言 ReplaceVelocity 违反现有语义。

所需最小公开契约（名称由维护方设计）：
- 独立消费程序集按会话／激活代数取得、部分释放和结束动作职责，覆盖水平、朝向、自动转换、墙／攀边、竖直／重力、纠正；沿唯一 Motor 写入链，旧 owner 不能释放新 owner。
- 支持零速度／零重力、反冲、旗跳和后段释放；提供宿主认可的互斥动作进入／退出接合点，使真实 FSM 与动画观察一致。不能用稳定地面 InteractionLock 替代空中动作。
- 定义弹射、死亡、转场、禁用及正常结束的取消事务。当前 PlayerLaunchTarget2D 在内部接管时先返回 Busy、后发 Accepted；仅公开 MotionControl 不足以解决打断。保留拒绝语义，避免旧回调清理新动作。
- 动作暂态参与即时快照拒绝，已提交成果继续走检查点组合保存；项目动作配置具备正式冻结、完整复制与恢复候选生命周期接合点，不运行中浅读源 Definition/SO。

若现有公共机制已满足某项，请提供独立消费程序集可编译、可运行的接线示例和证据，缩小改动。不得仅把 internal 改 public 就宣称完成，不新增第二套 FixedUpdate，不要求项目补偿重力或反射私有成员。FlagWave、16 格风规则、资格刷新、贴纸和关卡业务仍留 Windward。

验证至少覆盖：正式装配、空中悬停与恢复、部分释放、墙／顶碰撞、跳跃／墙跳交接、暂停恢复、弹射接受／拒绝／打断、死亡／禁用／销毁／转场／准备失败清理、旧 owner 延迟释放、双宿主隔离、即时快照拒绝与组合保存、源配置修改后的冻结隔离、不同固定步长。补齐必要回归，避免破坏已有运动、支撑、弹射、战斗和恢复。按 Unity 验证规则执行，如实记录未验证项，不用历史测试数替代本轮结果。

交付源码及公开 API、调用顺序／优先级／生命周期文档、最小消费示例、真实测试证据、版本及内容 hash、正式保存／Bump 状态、Windward 正式消费步骤与冲突提示。模板代码在活动 Assets 维护，经项目中心保存；禁止直接改 Templates~、ParentSnapshot~、PackageCache 或手改部署记录。保存、Bump、消费升级、发布分别说明，不替 Windward 自动消费。

Windward S1 键盘子集已通过，S2 风合成纯数据 25 项通过，完整挥旗／风场门槛未过。原实施对话继续独立素材与数据工作；模板交付不自动代表 Windward S2 验收通过。Q01—Q08 不重问；只有确需改变产品决定时集中说明理由和影响。
