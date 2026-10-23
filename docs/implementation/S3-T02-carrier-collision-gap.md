# S3 P01：空载载具自身碰撞与贴地横移契约交接

2026-10-20。实际 Ember **0.20.4**（发布提交 `30af3012bcb1dba7e881d7c52dee5bd1dcdb072a`），platformer-2d **0.9.0**（hash `f640fe07081a1958665c2ed9194196ea`），Unity6000.5.4f1。仅独立诊断；S2听感待确认、手柄暂缓，未部署正式机关、未签收S3。

## 原规则与实际影响

Mountain `Assets/Prefab/Temp/Mantis.prefab:120–139` 使用 Dynamic Rigidbody2D（m_BodyType=0）、重力0、冻结旋转及实体碰撞体；项目逻辑自行计算向下速度及水平风驱，仍依赖物理解算挡住实体地面和墙。森林5台机器有受风贴地/贴墙运动以及被蘑菇和蒲公英弹射的组合。来源数据保持在 `Migration/Mountain/s3-moving-platform-plan.json`，没有移动实例或修改旧工程。

新 `EntityTranslationSupport2D.IsAvailable` 要求 Kinematic；`SetVelocity` 直接提交刚体速度。`ConstrainForRider` 仅扫乘员头顶，不能处理无乘员机器自己的地面、侧墙、顶棚。因此这不是调整 PlayerFeel 或改旧机关参数能解决的问题。

## 最小实测复现

项目入口：`Game.WindwardPlayer.Editor.WindwardFlagAcceptance.LaunchS3CarrierProbes("collision-")`，从 Edit / FrameworkScene 正式 Play→Main→独立白盒。只创建会话内测试物体，不生成正式Prefab或改模板组件。

- 平台：Kinematic，1×1实体盒，位置(25,25)，显式开启 `useFullKinematicContacts=true`。
- 障碍：与平台同层、碰撞未忽略、非Trigger，朝运动方向距离2，厚0.5；接触前理论允许中心位移1.25。
- 物理步0.02秒，每步持续提交速度：向下(0,-4)、横向(4,0)、向上(0,4)、斜向(4,-4)，采样约0.8秒。
- 主线程唯一物理循环；不手动Simulate，不移动玩家，不用反射写模板状态。

原始证据：[第二轮逐例记录](evidence/s3-carrier-probe-20261020-074513-progress.txt)，配套 `s3-carrier-probe-20261020-074513-collision-*.tsv`。

| 实际路径 | 结果 | 解释 |
| --- | --- | --- |
| 只调用支撑SetVelocity | 地面、侧墙、顶棚均穿过，采样中心沿法线移动约3.28，明显超过1.25 | 完整Kinematic接触不能替代平台自身的碰撞响应 |
| 每步使用现有EntityMotor2D.SetSweptDisplacement + ExecuteStep | 三个单轴约在1.225处停止 | 已有公开能力确实能阻止单轴穿透，不能描述为完全没有扫掠能力 |
| (4,-4)使用同一公开扫掠接口 | 位移约(1.23086,-1.23086)，接地后X也归零 | 整向量被一起裁短，不满足旧机器继续贴地横移的规则 |

诊断标签PASS表示预期现象已被可靠观察，**REPRODUCED GAP不是产品通过**。首轮Editor程序集组件创建返回空；保留首轮失败，未作为物理证据。第二轮10个碰撞/载具弹射标签完成，承载顺序元数据断言失败另行定向补验，不把整轮写成全部通过。

## 希望维护方提供的契约

优先确认模板是否已有适合Kinematic承载载具的正式组合方法。如有，请提供使用约束与验证示例；如无，请交付通用载具自身运动/碰撞接口：

1. 对平台自身全部有效实体形状进行约束，地面阻止向下而保留水平，侧墙阻止法向运动而保留允许的竖向运动；支持斜向、角落、薄障碍、高速弹射。忽略Trigger、正确遵守Layer和忽略碰撞关系。
2. 统一得到本步允许速度，再由T02提供承载；玩家读取最终允许速度，不能读取未经碰撞收窄的旧目标。保留唯一玩家FixedTick。
3. 与 `TranslationSupportLaunchTarget2D` 的 `PreserveControl`、`TrySetHorizontalVelocity`、结束策略兼容；碰顶归零/收窄后的Y不能被宿主重发原上升速度。说明执行阶段、接触状态以及开始/到期同一步语义。
4. 保留 `SupportDepartureVelocity.None`、瞬移revision、禁用/销毁清理；暂停/恢复、复位与离台不能残留旧速度。不得为了平台能力改变现有玩家移动惯性、普通跳、旗跳、墙跳或全局物理步。
5. 若现有整向量扫掠是设计内的动作位移接口，请保持默认兼容，不为载具滑动悄悄改写原动作语义。

Windward不会在消费项目复制通用碰撞Motor、换掉模板Kinematic要求或私改PackageCache来填补此缺口。受影响：S3机器/弹射组合、后续S4复位与S7原解法；不影响已认可S2核心轨迹。

## 交付与验证

- 提供真实公开接口、示例和执行顺序、默认兼容策略、模板正式保存/发布版本及hash、消费迁移说明。
- 无乘员分别测地面/左右墙/顶棚，带乘员测横移、上升、乘员净空与平台自身碰撞同时发生；必须包括贴地横移与沿墙升降。
- 组合上弹Y20、侧弹(±15,10)、机器蒲公英(+7.5,8)/(-10.5,5)，以及反向/多来源风；环境与支撑贡献只能合成一次。
- 生命周期涵盖替换、旧owner清理、新owner失效、暂停、禁用/销毁、瞬移/转场及复位；保持输入门禁、快照边界和既有P02/P03回归。
- 记录目标和实际FPS、物理步、逐步目标/允许/实际速度及位移。保留首败、修复和复测。维护侧测试不能代替Windward产品路线验收。

## 可直接转发

2026-10-20来源输入补充：[原Tile生成支撑规格](S3-generated-support-blueprints.md)已核对。旧平台Box大小(1,0.3)、offset(0,0.35)，PlatformEffector2D单向、SurfaceArc=179.5、Grouping=false，Prefab及相关Tilemap本地无Rigidbody。请将载具从下方上弹穿过、从上方下降落稳、站在平台上受风横移和跨格接缝纳入P01回归，并与Layer/忽略碰撞规则兼容。这是新增来源验收输入，尚无新单向平台缺口实测，不把源码推断标为已复现问题。

请处理 Windward 的 S3 P01 载具自身碰撞缺口，交接单位于 `C:\Users\wuyu\My\Windward\docs\implementation\S3-T02-carrier-collision-gap.md`。当前正式环境 Ember0.20.4 / platformer-2d0.9.0。真实Play最小白盒已复现：Kinematic平移支撑仅SetVelocity会穿过地面、侧墙和顶棚；开启完整Kinematic接触也一样。现有EntityMotor2D整向量扫掠能阻止单轴穿透，但(4,-4)落到地面后把X也停止，无法还原旧Dynamic Mantis继续贴地受风横移。请先确认现有正式组合是否可满足；否则交付通用载具自身碰撞及切向运动契约，并明确其与T02乘员承载、T03竖直弹射水平控制、撞顶终止和固定步顺序的关系。验证和兼容要求以交接单为准。不要改Windward或当前认可的移动惯性、普通跳、旗跳、墙跳，不直接改消费项目/PackageCache。交付真实版本/hash、公开示例、回归证据与正式迁移步骤。Windward保持S2听感待验及手柄暂缓，不提前签收S3。


## 2026-10-22 消费进展（保留上述历史复现）

Ember0.21.1 / platformer-2d0.11.0已实际消费。新增独立行为验收三批28个不同用例通过，包含原碰撞切向、原第11步到期同步、原单向平台、生命周期及到期/净空同一步。见 [项目验证](S3-carrier-0211-behavior.md)。实际载具与原房间路线等门槛仍保留，本单暂不关闭；历史REPRODUCED不转换为行为PASS。
