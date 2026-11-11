# 玩家实现映射与扩展

[实现目录](README.md) · 对应[玩家策划](../planning/player-states.md)。以下现有类型已静态核对；“建议接口”均未实现。

## 1. 正式图28节点全量映射

来源：[Life/Graph](../../../Assets/GameResource/Windward/Shared/EmberFsmGraph/cb688248/Graph.asset)与[Life/Scheme](../../../Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset)。是否存在节点、能力是否启用、动画是否有槽是不同事实。

| 节点ID | 父节点 | 职责 | 当前产品状态 |
| --- | --- | --- | --- |
| windward-session | 根 | 项目会话、挥旗资源与死亡优先入口 | 生效，非独立玩家动作 |
| windward-life-entry | windward-session | 预检路由到normal或rebirth | 生效，只路由不进入常驻状态 |
| basic-drive | windward-session | 公共移动与项目动作容器 | 生效，默认子air |
| ground | basic-drive | 地面分支 | 生效，默认子idle |
| idle | ground | 待机 | 生效 |
| move | ground | 移动 | 生效 |
| accelerate | ground | 加速 | 生效 |
| decelerate | ground | 制动 | 生效 |
| air | basic-drive | 空中分支 | 生效，默认子fall |
| jump | air | 普通跳 | 生效 |
| fall | air | 下落 | 生效 |
| wall-slide | air | 墙滑 | 生效 |
| wall-jump | air | 墙跳 | 生效 |
| air-jump | air | 二段跳 | 节点存在，正式能力关闭；I01复用候选 |
| head-jump | air | 蹬头跳 | 能力关闭 |
| drop-through | basic-drive | 主动下穿 | 能力关闭 |
| ledge-hang | basic-drive | 挂边 | 能力关闭 |
| ledge-climb | basic-drive | 翻上边缘 | 能力关闭 |
| rolling | basic-drive | 翻滚 | 关闭 |
| land | basic-drive | 普通落地停顿 | 关闭；真实落地与声音并未关闭 |
| hard-land | basic-drive | 重落地停顿 | 关闭 |
| ground-dash | basic-drive | 地面冲刺 | 技能关闭 |
| air-dash | basic-drive | 空中冲刺 | 技能关闭 |
| windward-flag-ground | basic-drive | 地面挥旗 | 生效 |
| windward-flag-air | basic-drive | 空中挥旗 | 生效，与地面挥旗共用Definition |
| life.hit | windward-session | 非致死受击反应 | 反应关闭 |
| life.dead | windward-session | 死亡等待恢复 | 生效 |
| windward-rebirth | windward-session | 复生控制阶段 | 生效，只在恢复请求满足条件时进入 |

地面旗跳是挥旗动作成功结束后的InitialVelocity出口；受风、承载、机关弹射与InteractionLock属于外部运动/控制，不能为了凑状态表另造平行FSM。编辑页面具有自己的五阶段，见内容章。WindwardRunPhase为产品流程，不等于这里的动作叶子。

## 2. 已有代码入口

| 入口 | 当前作用与注意点 |
| --- | --- |
| [WindwardSessionDefinition](../../../Assets/Game/Module/WindwardPlayer/WindwardSessionDefinition.cs) | 创建会话资源，死亡先中断子动作；唯一宿主推进，不另加Update重复Tick |
| [WindwardLocomotionDefinition](../../../Assets/Game/Module/WindwardPlayer/WindwardLocomotionDefinition.cs) | 在基础转换之外添加地面/空中挥旗入口 |
| [WindwardFlagDefinition](../../../Assets/Game/Module/WindwardPlayer/WindwardFlagDefinition.cs) | PlayerActionState拥有挥旗时间线；动作完成、旗跳与中断分别处理 |
| [WindwardFlagActor](../../../Assets/Game/Module/WindwardPlayer/WindwardFlagActor.cs) | Session中的_spent、SelfField、CanWave；没有现成公开“恢复点刷新挥旗”方法 |
| [PlayerAirState](../../../Assets/Game/Module/Player/States/PlayerAirState.cs) | 当前判定顺序含普通跳20、墙跳40、二段跳50；同帧优先级不能忽略 |
| [PlayerAirJumpState](../../../Assets/Game/Module/Player/States/PlayerAirJumpState.cs) | 实际Enter才消费能力尝试与输入；按模式保留自身水平速度或设朝向速度 |
| [PlayerJumpState](../../../Assets/Game/Module/Player/States/PlayerJumpState.cs) | **有效普通起跳会RefillUses二段跳**；恢复上升的早退路径不补充 |
| [PlayerPowerSession](../../../Assets/Game/Module/Player/Powers/PlayerPowerSession.cs) | 配置RefillOnGroundSupport决定落地补充；正式关闭的二段跳定义当前该项为false |
| [PlayerPowerContracts](../../../Assets/Game/Module/Player/Powers/PlayerPowerContracts.cs) | PlayerPowerProgress只有IsAbilityUnlocked/IsSkillUnlocked查询，不是写入或存档服务 |
| [PlayerContext](../../../Assets/Game/Module/Player/PlayerContext.cs) | CanStartAirJump检查空中资格、输入与能力可用性；需同时遵守动作通道 |
| [WindwardLifeEntryDefinition](../../../Assets/Game/Module/WindwardFlow/WindwardLifeEntryDefinition.cs) | 首次/继续走normal，死亡恢复走rebirth |
| [WindwardRebirthDefinition](../../../Assets/Game/Module/WindwardFlow/WindwardRebirthDefinition.cs) | 隐藏0.5秒＋动画0.53333336秒，持有保护与动作控制，到期释放 |

## 3. I01：二段跳实现步骤

1. 落实D01的候选范围；复制完整方案并确认共享Graph/设置引用，不能仅复制外壳后改到正式共享子资源。遵循适用玩家技能工作流。
2. 优先复用air-jump节点、已有能力消耗与输入入口，配置是否启用/开放/限制次数；不要直接新增第二套按键监听或写刚体速度。
3. 梳理所有补充来源：有效普通跳、真实地面支撑、墙跳、旗跳、机关弹射、空中恢复点、出生/继续/复生。区分代码已有行为与这次批准的新规则，不能只测一次跳跃就声称“每次离地一次”。
4. 验证挥旗0.2833秒后与0.45秒结束前的控制差异；若允许缓冲或取消挥旗，要明确定义中断、风是否已生成、声音与后坐如何处理。禁止自动把二段跳插进任意动作中。
5. 检查专用飞行来源与普通/墙跳/挥旗尾段的隔离，二段跳不得继承上一弹射的错误保持期或重力。
6. 独立样段测试进入自造风是否可行；保留正式手感，以明确候选数据比较水平保留或修正，不擅自扩大全部风力。
7. I01完成不等于解锁持久化完成；I05按内容章单独接入。

## 4. I03：恢复点如何刷新玩家

建议在Windward产品层提供一次恢复操作，协调两种资源，但本轮没有实现或命名该API。它需要返回实际接受/拒绝结果和原因，识别当前玩家会话，并依据D02处理旧风。

二段跳应经当前能力宿主公开资源接口补充；实施时核对Entity依赖的实际公开签名，不虚构PlayerPowerProgress.Unlock方法。挥旗应由拥有Session的产品接口处理，不能反射_spent或模拟一次假的落地/弹射事件。

若资源刷新后当前动作仍禁止进入，显示资源已恢复与实际动作入口必须一致解释；旧输入不应在稍后自动重放。能力未开放时不能因触点被解锁。多碰撞体/同次进入只算一次。

## 5. 特别容易漏掉的边界

- 空中恢复点补充不能顺带制造地面支撑、落地声音、安全区或检查点。
- 受控弹射已会弱化自造风，不能再调用它来冒充纯资源恢复。
- 本次动作资源与持久化能力解锁是不同数据；不要保存FSM时间或动作Lease。
- 旧Session回调不能刷新/清理新玩家资源，取消与释放必须由当前owner负责。
- 当前28动画槽含未启用能力；二段跳启用需要确认实际动画/声音和朝向，不能仅凭槽存在宣称表现齐全。

## 6. 最小验收

I01：未解锁拒绝不扣次数；有效一次消耗；资源耗尽拒绝；同帧普通/墙/空中跳优先级；挥旗前中后的请求；触顶、落地、弹射与死亡清理；实际进入自造风的连续路线。

I03：双资源刷新、未解锁不授予、重复碰撞去重、保留/修改旧风符合D02、当前动作不中途错乱、恢复点再生符合D03、两点往返边界、暂停/禁用/死亡/卸载清理。执行范围与证据格式见[验证章](validation.md)。
