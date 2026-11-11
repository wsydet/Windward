> **历史用途与当前入口校正 · 2026-11-11**
> S4收束及S5准备属于当时版本。S5拾取/编辑和只读视图、S6业务已有后续收束；不再按本页“首个实施步骤”创建。原保存/安全区/手感保护和未覆盖限制继续保留。
> 当前操作见[规范与操作入口](../../implementation/current-workflows.md)，阶段结论/待办见[历史对账](../../implementation/stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# S4 最终收束与 S5 接续

> 2026-10-24 最新结果：首平台移动跳跃、贴纸漂浮/拾取及旗面编辑已获用户人工签收，现场已释放。见 [S5 签收与剩余门槛](S5-manual-signoff-and-remaining-gates-20261024.md)。下文未签收/未修复与旧版本均属历史记录；只读结尾旗面视图仍待完成，手柄暂缓，不将 S5 全阶段无条件标为完成。

> 2026-10-24 当前接续：[S5 旗面表现与森林十点装配](../../implementation/S5-presentation-and-forest-20261024.md)。本文件保留当时范围及证据；本批新增表现与十点装配已通过增量验证，S5 人工签收及原世界拾取特效仍待完成。

> 2026-10-23 后续进展：见 [S5 背包／旗面事务与安全区编辑](../../implementation/S5-flag-editor-20261023.md)。本页历史证据及范围保留。
> S5 后续进展：一个正式序章拾取的背包提交／单槽保存／新 Play 检查点续玩已完成，见 [S5 首个拾取记录](../../implementation/S5-first-pickup-20261023.md)。S4签收保持；下文 S5“未实施”描述是接续准备时状态，旗面事务及UI仍待后续。

日期：2026-10-23。**S4 键盘范围已收束，包含死亡遮幕与框架 Loading 统一后的人工签收；S5 依赖就绪，尚未实施正式贴纸／旗面业务。** 本文是当前接续入口，历史文档按各自日期与范围解释。

## 签收与真实现场

用户本轮明确确认：「死亡遮幕和 Loading 统一后的人工验收通过，现场可释放。」对应 [212112-38bcf2 人工会话](../../implementation/evidence/s4-keyboard-manual-20261023-212112-38bcf2.tsv)。此前 [171433-05e639](../../implementation/evidence/s4-keyboard-manual-20261023-171433-05e639.tsv) 已签收死亡／复生、原遮幕、冲量、房间切换和背景／BGM；本轮补齐统一后的遮幕版本，不代用户扩张验收范围。

收到授权后通过 MCP 退出一次 Play。实时查询确认 FrameworkScene、Play=false、非编译／非更新；Console 0 错误／0 警告。只维护文档和只读核对，不改代码或 Unity 资产，不触发编译、不运行或重跑测试。

实际 Unity 6000.5.4f1、Ember 0.21.4（包 `com.ember@7386190aade0`，manifest 指向 v0.21.4）；模板部署基线 platformer-2d 0.11.1，hash `22dd884949be5e2697a2606d5da00c46`。升级由用户此前完成，本轮没有升级／部署。认可方案 `WindwardWaveTrajectoryCandidate` 及移动惯性、跳跃、墙滑／墙跳、挥旗准备段、回弹、地面旗跳均保护；最新 [82 项核验](../../implementation/evidence/s4-curtain-protected-20261023.json)一致，未因收束重跑物理用例。

## S4 六项门槛核对

依据主实施文档第 7 节 S4，原始报告数量不相加为全量用例数：

| 门槛 | 证据与结论 |
|---|---|
| 关卡表、区域、入口和正式引导 | 三关装配、显式出口、四处批准安全区已接线；正式入口／出口专项 40 项。原 CameraCheck／Confiner 不作为安全区。见[实施记录](../../implementation/S4-implementation-20261022.md)与[区域核验](../../implementation/S4-safe-platform-proposal-20261023.md)。 |
| 两白盒与准备参与者 | 22 项业务链与 9 项新 Play 续玩已有通过证据；Camera／Player／世界参与者正式消费 T04/T05/T06。 |
| 稳定检查点和世界策略 | 四个原检查点 26 项、条件复位策略 13 项及生命周期专项已有证据；不移动原检查点，不将所有机关统一回滚。 |
| 计时、死亡、复生、相机 | 生命表现 23 项、房间表现 42 项、Confiner 修复 15 项；旧表现与统一后遮幕均获用户签收。挑战区死亡计时、安全区停表与世界运行规则不变。 |
| 关尾去重与组合死亡 | 前两关显式出口已有证据；连续组合后死亡白盒 14 项通过。正式森林 Falling 路线的危险带失败仍保留给 S7，不由白盒结果覆盖。 |
| 最小组合保存和 S5 接口 | 非空产品进度 23 项、独立新 Play 恢复 6 项；读取／提交／保存边界已落地，见[接口与证据](../../implementation/S4-product-progress-and-combination-20261023.md)。 |

新增 [Loading 统一专项](../../implementation/S4-loading-unification-20261023.md) 18 项通过，公开 BeginCurtain / Covered / RevealAsync 所有权接线已消费；最终黑色条带参数由用户本轮确认。死亡仍是同场景恢复，没有改成场景重载。首次预览失败、首次编译错误、两次运行失败及修复复测全部保留，不能把 FAILED 报告整体称为通过。

P01、P04、P04-D01 已闭合，旧 0.21.3 Loading 契约缺口也不再列为当前框架阻断。没有发现阻止 S5 启动的已知 S4 键盘门槛。

## S5 可直接消费的事实

1. 数据位于 `Assets/Game/Module/WindwardFlow/WindwardRun.cs`，实际 `WindwardProgress` schemaVersion=1、codec `windward.run.v1`。已包含 collectedPickupIds、带 instanceId/typeId 的 bag、带 instanceId/typeId/layer/x/y 的 flag、统计。不是另一个尚不存在的 WindwardProgress 模块。
2. `WindwardFlowModule.ReadProgressSnapshot()` 返回 RunId/Revision 深拷贝；`TryCommitProgress(snapshot, out error)` 原子替换产品数据，拒绝旧副本、死亡／复生／转场等非法会话，统计由 Clock 权威重取。成功提交后单独 `await SaveAsync()`；提交成功不等于已落盘，保存失败重试保存，不能重新提交旧副本。
3. 当前进度验证拒绝 typeId 0/2/3 进入背包与旗面，符合「0/3 只保留定义、不赠送，2 不存在」。它不验证正式拾取目录、几何放置边界或归一化坐标范围；这些是 S5 的事务职责，不能因底层 Validate 通过就认定放置合法。
4. 实际 T01 路径为 `player.Context.ExternalMotion.Register(owner, new PlayerExternalMotionRequest(sourceId, PlayerExternalMotionMode.InteractionLock, Vector2.zero))`，返回独立 `PlayerExternalMotionLease`，结束 Dispose 本次凭证。源码入口在 `Assets/Game/Module/Player/PlayerExternalMotion.cs`。S5 开工时核对当前 Player 工作流与输入清理接口，不写私有字段。编辑禁止用 `PlayerModule.Pause` 或 timeScale=0；只锁玩家，世界继续运行。
5. 已批准安全区为 prologue-safe-entry、forest-safe-rest、forest-safe-crossroad、summit-safe-entry，具体边界沿用正式配置与[原批准清单](../../implementation/S4-safe-platform-proposal-20261023.md)。实际打开编辑才锁玩家；整个安全区停留均停表，关面板不恢复计时。S5 仍需验证窄平台编辑姿态与外部运动下的局部锁。

## S5 数据准备与首个可执行步骤

优先复用 [sticker-content-catalog.json](../../../Migration/Mountain/sticker-content-catalog.json)、[sticker-definitions.json](../../../Migration/Mountain/sticker-definitions.json)、[拾取触发器解析](../../implementation/pickup-trigger-region-resolution.md)和所链来源；目录 schema12 中的「S2 remains gated」等描述是静态快照历史，不代表当前阶段。不要整体重跑迁移解析器或覆盖既有装配。

本轮[只读清点](../../implementation/evidence/s5-handoff-inventory-20261023.json)：13 定义（0、1、3—13），26 张暂存图片哈希与目录一致；11 个稳定 pickupId，序章 1／森林 10／山顶 0。初始背包、旗面为空。目录中的拾取 gameplayRegion 仍为 null，是旧静态资料未填产品归属，不能当作安全区，也不否定已装配 S4 区域。S5 应消费运行时正式区域并核对实际触发位置。现有 S4 保存探针是合成 ID，不算正式拾取点实现或可达性通过。

**首个实施步骤：** 以现有目录生成／登记正式 StickerDefinition 与 pickupId→typeId→源 scene/PrefabInstance 映射，先完成「一个合法拾取 → 背包实例提交 → 单槽保存 → 检查点续玩保留」的小闭环及新增定向验证。使用独立验证存储，保留已有用户成果；不增加 ID2、不给初始背包赠物、不创建新的 S4 候选。然后按下列顺序推进：

1. 实现拾取去重和背包／旗面单次事务；合法放置才同时新增旗面与消耗物品，失败／取消均不消耗。
2. 使用 EUI 开发中心创建、绑定、生成旗面页／背包项／悬挂贴纸／供结尾复用的旗面视图，之后写用户逻辑。禁止手写生成绑定。结尾完整业务属于 S6。
3. 依据原 bigX/bigY、布局与拿起／放下动作确定尺寸和基准空间，保存归一化旗面局部坐标与显式层序；旧坐标只作还原参考，不导入旧存档。不擅加旋转、缩放、撤销、回收或鼠标功能。
4. 接入安全区权限、局部交互锁、UI 输入与退出缓存清理；离区、死亡、卸载或区域失效取消未提交项并释放所属凭证，保留已提交成果。
5. 只新增 A09／A15／A17／对应 A18 子集：挑战区拒绝编辑；安全区面板开关均停表；风／云／碎石继续；合法／非法放置、取消、修订过期、保存失败重试、新 Play 恢复；退出不让仍按住的交互键再次触发。正式 11 点原路线可达性留 S7。

本轮仅准备 S5 接续，没有创建上述业务或 UI，没有宣称 S5 已完成。

## 后续门槛与保护边界

| 阶段／范围 | 尚未验证或实施 |
|---|---|
| S5 | 正式定义／拾取业务、旗面事务与 EUI、局部锁集成、保存重载闭环；手柄导航仍暂缓，不能记通过。 |
| S6 | 完整长按 R 保存回菜单、独立重开清本轮、失败／取消／待写事务、结尾与上次完成历史。 |
| S7 | 三关全部分支和原解法、11 拾取点可达性；正式森林 Falling 危险带失败详见[保留记录](../../implementation/S4-product-progress-and-combination-20261023.md)。 |
| S8 | Windows 64 位构建、完整 A01—A19、目标分辨率／帧率、手柄完整覆盖。 |
| 已明确未扩展的证据 | Loading 慢恢复注入、异常终止故障注入未覆盖；自动暂停探针调用公开信号而非实际设置 UI 点击。用户本轮签收不反向补造这些自动证据。 |

Q01—Q08继续沿用，无新产品问题需要重问。旧 Mountain、框架和 PackageCache 只读；不重初始化、重部署、不改 PlayerFeel、重力或风公式；不执行 Prepare/Create/ResumeUnwired，不重跑未受影响通过用例。编译与断连遵守 AGENTS.md 链接的当前正式框架规范；代码改动后主动编译并确认完成，人工交付后保留现场。Git 提交、推送、发布不在授权内。
