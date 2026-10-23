# S3 普通方向蘑菇：玩家入口首轮接线

后续更新：旧尺寸触发、动画音效/CM3、自有风刷新和原房间局部路线已补验；暂停首帧问题修复，但新增P06尾段节奏缺口。见[后续实施与验证](S3-mushroom-detail-validation.md)。以下保留首轮范围与原始待办。

2026-10-20。用户确认上一项键盘听感通过；结合已有键盘体验、动作及边界证据，S2 **键盘出口通过**，实机手柄继续暂缓。本轮进入 S3 的独立玩家机关工作，不等同完整 S2 输入平台或 S3 签收。Mountain 只读，现有移动惯性、普通跳及特殊跳方案不变。

## 版本与阶段边界

- 实际 Ember 0.20.4（v0.20.4，`30af3012bcb1dba7e881d7c52dee5bd1dcdb072a`），platformer-2d 0.9.0，hash `f640fe07081a1958665c2ed9194196ea`；父 base 0.8.3，hash `1270ce6dfcae3c01d050c09ecfd60337`。本轮未重新升级或部署。
- P02/P03 已交付，使用公开 `PlayerLaunchTarget2D.TryLaunch` 和 `LaunchRequest2D`。不写玩家内部资格、Motor、输入锁。
- [P01 载具碰撞缺口](S3-T02-carrier-collision-gap.md)、[P04 StopVertical 到期承载次序](S3-T03-carrier-expiry-order-gap.md)仍待维护交付；本轮不绕过。
- [S2 听感确认原始记录](evidence/s2-listening-accepted-20261020.json)依据用户确认，不以声音计数代替听感。人工记录没有新增地面旗跳覆盖，不重复计为新通过。

## 实际实现

`Assets/Game/Module/WindwardPlayer/WindwardMushroom.cs` 提供玩家进入触发。旧 `MashroomControl` 使用 OnTriggerEnter，因此不直接套用有 Stay 重试的通用 LaunchZone。多个玩家碰撞体共用占位，完全退出才重新允许弹射；禁用或销毁碰撞体可被清理。拒绝请求不会发送成功表现通知，也不会在同一占位内自动重试。

向上请求 Y20、PreserveControl；侧向请求世界速度 (±20,10)、HoldRequestVelocity。旧保持参数 12 按既有映射换算为 13/60 秒，再由固定步量化。两种均为 ConstantRise、ContinueVelocity、RefreshFirstVertical，保留默认 ReplaceExternalMotion。接受后参数冻结；旧来源禁用不能清理替换后的请求。原型根旋转只决定触发形状，不能再次旋转世界速度。

Unity API 已创建并重新加载验证三个开发用逻辑 Prefab：

- `Assets/Game/Development/Windward/Mushrooms/WindwardMushroomUp.prefab`
- `Assets/Game/Development/Windward/Mushrooms/WindwardMushroomRight.prefab`
- `Assets/Game/Development/Windward/Mushrooms/WindwardMushroomLeft.prefab`

触发盒局部 size=(1.4,0.5)、offset=(0,0.25)，根旋转 0/−90/+90 度。没有复制旧脚本或旧控制器。构建工具 `BuildMushroomPrototypes()` 对已有资产只校验、不覆盖。

[19 实例绑定清单](../../Migration/Mountain/s3-mushroom-player-bindings.json)包含森林18、山顶1，保留父链、世界矩阵、完整触发范围、实例启用状态、源覆盖和待接表现引用。它是重建输入，尚未向完整三关批量实例化。重建时恢复父链及局部变换，不能叠加世界坐标和父级位移。

## 验证结果与限制

[首轮完整报告](evidence/s3-mushroom-20261020-085815.txt)：**7/7 用例通过**，清理 `CLEANUP COMPLETE=True`。

| 覆盖 | 证据含义 |
| --- | --- |
| 上弹左右各1、侧弹左右各1 | 合成键盘移动，真实 Unity OnTriggerEnter；验证保持速度、单次接受、到期及没有误触挥旗 |
| 占位边界1组 | 直接调用项目入口，验证多个碰撞体、部分退出、失效碰撞体清理、来源禁用/启用 |
| owner/冻结1组 | 直接调用项目入口，验证配置变更不改已接受请求、替换后旧 owner 隔离、新 owner 禁用恢复水平输入 |
| inactive1组 | 目标禁用时拒绝且不发送成功表现；重新启用后须完全退出再进入 |

运动用例目标120FPS，实际均值分别 **115.38、116.32、116.82、117.02 FPS**；固定步0.02秒，四例均采得9个保持断言步骤。这不是稳定120/240FPS证据，也不代表只保持9步：测试避开接受后的首步。完整轨迹见同前缀四份 TSV。

这四例使用隔离的宽触发盒，不是旧版尺寸和完整房间路线。原型旧尺寸本轮只完成资产加载验证；不得把两组证据合并成“原触发形状运行通过”。P03 此轮核对请求策略，真实消耗→弹射恢复资格的运行证据仍来自此前 P02/P03 消费专项，不新增冒领。

原始报告首行由共享工具写了 `WindwardOrdinaryJumpCandidate`，专项进入前实际覆盖为 `WindwardWaveTrajectoryCandidate`，并由 Enter 验证会话冻结方案。原报告保持原样；工具已修正 mushroom 分支标题并增加实际候选路径记录。此次只修证据标识，未重跑已通过用例或修改玩家配置。

首次新脚本尚未导入导致缺少方法的编译错误，以及 CodeValidator 拒绝 Debug.Log 的问题，保存在[首次导入记录](evidence/s3-mushroom-import-first-failure.txt)。已完整 Refresh 并改用 EmberDebug；旧上蘑菇未使用的方向/侧向速度为0，配置校验已允许该合法源数据。后续编译和原型构建成功，最终 Console 查询0错误、0警告。

[最终编辑器现场](evidence/s3-mushroom-final-editor.json)：Edit，未编译中，仅 FrameworkScene，运行玩家0。未留下测试 Play 或合成输入锁。

[绑定与保护审计](evidence/s3-mushroom-binding-audit.json)：123份 Mountain 来源哈希一致，111份既有受保护配置/运行文件哈希一致。新组件、验收工具、三个开发原型和证据属于本轮新增；未提交、推送或发布。

## 剩余工作

1. 补真实旧尺寸触发和原房间局部路线；当前7例不能替代原解法。
2. 接入成功后的旧动画、蘑菇声音和 CM3 冲量，保留动画事件时机；补旧弹射刷新自有风的效果。
3. 载具分支等待 P01/P04，使用已整理的原房间支撑与机关数据，不用项目私有 Motor 填坑。
4. 后续风驱机关、蒲公英、塌陷平台及完整 S3 验收继续逐项执行；死亡复位链留给 S4 依赖，实机手柄仍未验。
