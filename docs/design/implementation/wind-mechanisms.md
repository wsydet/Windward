# 风与机关实现方案

[实现目录](README.md) · 对应[机关策划](../planning/wind-and-mechanisms.md)。本章提出接入边界，不宣称新增组件已经存在。

## 1. 当前代码与资产入口

| 文件/目录 | 现有职责 |
| --- | --- |
| [WindwardWindField](../../../Assets/Game/Module/WindwardWind/WindwardWindField.cs) | Box触发接触、来源ID、左右方向、强弱状态；Initialize、Weaken、Expire；Strong不倒计时 |
| [WindwardWindContacts](../../../Assets/Game/Module/WindwardWind/WindwardWindContacts.cs) | 按来源登记并按方向强弱合成；重复来源替换，旧Contact不能删除新登记 |
| [WindwardWindReceiver](../../../Assets/Game/Module/WindwardWind/WindwardWindReceiver.cs) | Refresh提交唯一AddVelocity来源；承载策略可抵消玩家风；Clear清理并解除Context |
| [WindwardCarrierMotion](../../../Assets/Game/Module/WindwardPlayer/WindwardCarrierMotion.cs) | 螳螂/云的运动、风接触、启动与过期 |
| [WindwardCarrierPresentation](../../../Assets/Game/Module/WindwardPlayer/WindwardCarrierPresentation.cs) | 原载具表现、死亡观察及回位过程 |
| [WindwardMushroom](../../../Assets/Game/Module/WindwardPlayer/WindwardMushroom.cs) | 玩家/载具弹射、目标多Collider占位去重 |
| [WindwardDandelion](../../../Assets/Game/Module/WindwardPlayer/WindwardDandelion.cs) | 独立风探头、弹射区域、风中禁用与无人占位恢复 |
| [WindwardSceneParticipant](../../../Assets/Game/Module/WindwardFlow/WindwardSceneParticipant.cs) | 正式场景准备、世界恢复与会话绑定/释放 |
| [Windward检查点](../../../Assets/Game/Module/WindwardFlow/WindwardCheckpoint.cs) | 稳定基线构造，不保存临时动作 |

当前接收方不只玩家：蒲公英、云、螳螂有自己的探测与政策。新风若只兼容PlayerReceiver，会出现“玩家受风但机关不响应”的半实现。

## 2. 共同约束

每个运行风源具有独立身份、有效性和清理责任；个人风、场景风、机关输出风按归属区分。配置身份与每次运行来源身份不要混用。任何来源退出/禁用/销毁要同步撤销影响，场景卸载清理旧引用，不能等待下一次玩家碰撞才纠正。

默认优先复用水平风合成。若改变为竖直或矢量风，需作为D04明确选中的扩展，审计玩家、载具、蒲公英及表现，不用强转旧direction整数或修改共享公式掩盖差异。

源配置、接触登记、玩家/机关受力、视觉状态分别负责，不由粒子数量或动画回调决定是否有风。新机关属于Windward产品，不新增无关全局Manager。

## 3. I02：场景风

前置：D04明确方向与合成；D05明确世界恢复行为。

建议在现有风场基础上增加明确的来源/生命周期装配，或提供产品层拥有者管理现有Field。不要仅把玩家Prefab放场景后假设它会自动Initialize；也不要利用“Strong永不倒计时”的实现细节代替完整场景生命周期。

需配置：稳定编辑身份、风范围、方向/强度、初始启用、来源类别、死亡/Load/重新进入策略。间歇周期只在选中该变体后加入，不预建大量无用字段。

完成判据：玩家、蒲公英、螳螂/云按选中规则响应；与个人风重叠正确；个人风替换不删除场景风；离区、暂停、禁用、死亡恢复与卸载无残留。

## 4. I03：空中恢复点

产品组件持有自己的碰撞与消耗状态，通过[玩家章](player.md)定义的恢复边界发起补充；不要直接写地面传感器或Checkpoint。

建议状态模型（非现有类名）：可用 → 本次进入接受 → 已消耗 → 满足D03恢复条件 → 可用。若采用定时模式，用明确游戏时钟决定暂停是否冻结；若采用落地恢复，记录本次相关玩家/会话并避免重复订阅。

同一玩家多个Collider归为同次接触；保持重叠时不反复执行。发生触点与死亡同帧时优先检查会话与存活有效性，不能通过补充绕过死亡。补充完成、拒绝与资源未解锁要可诊断。

D02尚未选择旧风处理，不能把助手偏好的“只刷新”写死成批准需求。若保留旧强风，后续新挥旗仍沿用替换旧个人风基线，除非用户另改。

## 5. I04：风触发造风机关

前置：D06确定输入来源、方向/合成、输出模式；D07确定环路；D05确定复位。

建议结构：输入探头登记有效外部风 → 计算机关激活状态 → 由本机关持有一个输出风源 → 状态变化时更新/关闭该来源。持续输入不要每FixedUpdate Instantiate一个风场。

输入输出用不同身份。来源过滤应明确排除自身输出；若支持机关相互触发，需要确定传播顺序、去重和环路政策，不能借Update顺序偶然形成锁存。首批无环是候选策略，不是擅自限制以后关卡。

建议状态模型按选定模式最小化：

- 持续输入：待机/输出中；输入失效关闭。
- 定时输出：待机/输出中/重触发资格；时长与再入策略由D06定义。
- 蓄风：待机/充能/输出/恢复；未选该变体不实现。

输出风不属于玩家的SelfField。玩家第二次挥旗替换旧个人风后，机关应重新评估输入，不能误删自己输出之外的来源。

验收包含输入离区、输入强弱改变、输入被替换、多个来源、反向风、自激排除、链式关闭、循环边界、暂停、死亡、加载和卸载。输出表现必须与实际有效状态同步。

## 6. I07：补充机关

风帆滑台先核对当前Entity承载/碰撞公开能力，采用支持运动接入，不靠每帧改玩家Transform跟随。摆臂涉及旋转支撑，不能假定现有平移载具契约已经覆盖，应先做能力审计。

蓄风与导风优先共用I04的输入/输出所有权，再按选中的变体新增状态。若公共契约不足，记录具体缺口与复现；不直接修改PackageCache，也不因“做机关”自动升级框架。

## 7. 世界复位与持久化

为每类机关列出Death、Load、退出重进的策略：回初始值、重新从输入求值或恢复已提交进度。按照现有WorldResetScope参与者模式接入，不能把所有对象统一Teleport回原点。

稳定世界状态可以随检查点保存；临时输出凭证、对象引用、碰撞集合、计时协程句柄不持久化。D05未决时仅在明确的隔离原型内运行，不发布含糊的正式继续行为。

## 8. 最小组合与回退

单机关通过后，只组合本轮新增交互：场景风＋二段跳、恢复点＋个人风替换、造风输入被替换＋下游路线。利用独立场景/配置保持现行三关可继续使用；回退关闭新候选入口，不清空已有用户存档或删除历史证据。
