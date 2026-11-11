# Windward 镜头小关接线：安装版约束与最小复现

**归属修订（2026-10-28，用户明确）**：二维编排、邻接加载、分级展示、十二槽出入口及存量接口微调、到达状态单关试玩，都是Windward专用产品功能，已记入[后续项目方案](windward-room-graph-and-trials.md)，本轮只改文档，不要求Ember交付整套能力。本文保留原文件名以维持历史链接；下方接口限制、失败和源码事实不删除，但它们是后续项目接线依据，不能直接作为“框架必须先提供整个房间系统”的结论。真正的公共API缺陷需要另行证实、单独反馈。

2026-10-28。Windward消费端，Ember **0.24.3**，platformer-2d **0.13.0**，Unity6000.5.4f1。本记录不授权升级、重部署或修改框架缓存。关联[实施记录](../../implementation/stage2-camera-rooms-20261028.md)、[原需求1.3](windward-level-authoring-adaptation.md#11-原三关的房间化重现)。

实际目标是一镜头小关一独立内容场景，单关试玩和章节组合共用合法宿主，保持唯一玩家、进度、镜头和表现所有权。不能每跨小关都创建新Gameplay会话；不能把旧整关试玩或已有Streaming类型当成完成证据。

## 第二轮核对补充（2026-10-28）

继续阅读Scene正式文档、GameSceneSession、PlayerSession与实际源场景后，确认以下更具体的边界，见[第二轮实际记录](../../implementation/stage2-camera-rooms-r2-20261028.md)：

- 静默Additive API文档明确不代表流程准备/提交，缺场景时还可能只记录错误后返回；不能把await返回作为组合就绪。
- `PlayerHitScene`是internal类型，构造时只枚举传入Scene的根对象收集EntityHitActor/EntityContactTrap；`PlayerModule`只以`Controller.gameObject.scene`创建它，没有公开的外部内容场景命中登记入口。这是独立场景危险区的具体接线缺口，不能靠Unity碰撞体已加载就视为正式致死有效。本轮是源码/API核对，没有把它写成运行负例已通过。
- WorldResetScope的同场景限制仍真实存在，但**原正式三关当前WorldReset参与者数组均为空**，不能宣称原载具已经被这个限制直接挡住。实际11条宿主→载具引用在WindwardLife的`_carriers`表中，三关根审计已逐条列出；需明确内容加载后的绑定、原位恢复及卸载顺序。
- 继续利用可用部分：A/B内容草稿各补齐原完整危险条带，并创建两个Editor制作描述资产；都不属于可运行小关，也没有绕开校验或启动内容参与者。

## 已核对的接口和约束

| 安装版入口 | 实际约束 | 本轮结论 |
| --- | --- | --- |
| `EmberLevelDescriptor`、`EmberLevelTrialRequest` | 一个sceneGuid、一个configuration；配置hash冻结由当前适配器处理 | 可以扩展业务适配器，但当前公开描述没有随宿主冻结/恢复的内容场景闭包及组合示例 |
| `WindwardLevel.CreateEntry` / `PlayerEntryRequest.ForLevel` | 单个ScenePath；现有Config.Scene、快照Scene和LevelId共同约束正式准备 | 不能仅把小关ScenePath替换进去，宣称已保持旧检查点语义 |
| `GameSceneScope.Collect/PrepareAsync` | 必要参与者必须启用并属于Scope所在场景；包括OwnedParticipants递归收集 | 单宿主直接声明另一个场景中的参与者被拒绝，见下方实际负例 |
| `WindwardLevelAuthoringAdapter.Validate` | 同一目标场景唯一玩家、Scope、产品参与者和生命组件 | 两份不含宿主的内容草稿均被正式校验拒绝；没有降低规则来让它们通过 |
| `WindwardObjectAdapter` | 放置要求目标场景唯一WindwardLife；关联表按instance.scene更新；跨场景Component引用报错 | 现有同场景制作适配仍有效；尚无已验证的独立内容场景→宿主绑定路径 |
| `WindwardRoomPresentation` | 持有整章rooms、背景和BGM；Committed只接受自身scene内玩家 | 不把每份内容场景都装上一个表现所有者；需明确组合后镜头登记和玩家绑定的所有者 |
| `StreamingModule` | Gameplay模块默认Enabled=false，静默加载/卸载及根激活 | 没有Windward合法入口、世界恢复、内容绑定、检查点兼容和工作台组合接线；本轮未启用 |

实时字段、程序集包身份和有效场景列表在[public-contracts.json](../../implementation/evidence/stage2-camera-rooms-20261028/public-contracts.json)。以上证明具体路径尚不成立，**不声称Unity Additive本身不可用，也不声称所有自定义适配器都不能实现组合**。

## 可重放的负例

1. 在空闲编辑模式，通过MCP `execute_code(action=execute)` 执行[预检方法体](../../../Tools/Stage2-CrossSceneScopeProbe.cs.txt)。只创建两份临时PreviewScene，finally关闭；不保存资产、不进入Play。
2. 宿主Scene中有GameSceneScope，内容Scene中有启用的WindwardSceneParticipant；用SerializedObject设置Scope的参与者声明。
3. 调用公开`scope.PrepareAsync(1, new object(), CancellationToken.None)`。不手动调用参与者Start、Tick或依赖私有反射。
4. 实际结果：`referenceAssigned=true`、`participantActive=true`、`sameScene=false`，返回Faulted；错误为“必要参与者缺失、未启用或不属于本场景。”，栈定位GameSceneScope.cs:43、60。

原始结果：[cross-scene-scope-preflight.json](../../implementation/evidence/stage2-camera-rooms-20261028/cross-scene-scope-preflight.json)。这是同场景契约的预检复现，**不是章节流送、卸载取消或Player构建的运行测试**。

两份真实内容草稿的另一条复现：执行正式Windward适配器Validate，临时配置只存在内存中，不保存或登记第二份prologue身份；均返回`windward.scope`和`windward.participant`。原始结果及省略清单见[content-drafts.json](../../implementation/evidence/stage2-camera-rooms-20261028/content-drafts.json)。

## 后续Windward项目接线需明确的最小契约

1. 在Windward中设计并验证“一个会话宿主＋多个独立内容场景”的加载/准备/提交/释放流程。明确现有API调用、内容参与者归属以及取消/停止/迟到加载的清理，不重写通用工作台或新增泛化Manager。
2. 项目二维编排引用十二槽入口/出口，按显式邻接加载；单关测试冻结内容/编排依赖和到达状态预设，停止后恢复编辑组合。稳定roomId、分级与路线由Windward维护，不转交框架。
3. 项目接线需明确玩家命中收集、相机、世界恢复及产品引用的范围与绑定，避免跨场景序列化悬空或重复所有者；不能仅删除同场景检查就宣称支持组合。若某公共API确有通用缺陷，再独立给出最小反馈，不把整个产品计划挂为外部框架前置。
4. 在A/B候选中先微调实际接口，再完成单关预设、邻接组合、停止恢复与构建例证；之后覆盖其余存量出入口，验证旧身份/进度、分支回环及A→X→B。以上为后续项目实施，本轮不执行。

在路径明确前，消费端继续保留源映射、跨边界依赖清单和两份内容草稿，不批量复制成看似完成的小关，不用MoveGameObjectToScene挪运行对象来绕开Scope所属约束，不直接启动独立参与者，也不修改PackageCache或模板快照。
