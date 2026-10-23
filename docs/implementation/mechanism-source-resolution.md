# 风驱机关、蒲公英与塌陷平台来源迁移记录

日期：2026-10-18。沿用 Ember 0.20.0 / platformer-2d 0.5.0。本轮仅整理 S2 等待 T01 时的静态资料，不接入或签收 S3。

## 实例覆盖范围

按真实脚本 GUID 扫描三关与引用 Prefab，不按 Mantis/Pugy 等名称猜行为。

| 关卡 | 云 CloudControl | 移动机器 MoveMachineControl | 蒲公英 DandelionControl | 塌陷平台 BrokenStone |
| --- | ---: | ---: | ---: | ---: |
| 序章 | 0 | 0 | 0 | 0 |
| 森林 | 0 | 5 | 19 | 14 |
| 山顶 | 6 | 0 | 0 | 3 |
| 合计 | 6 | 5 | 19 | 17 |

47 个主机关均为序列化启用状态。另解析 19 个 DandelionCollsion 风传感器和 48 个 BrokenAnim 表现/占位组件，67 个辅助组件全部关联到明确主机关；17 个塌陷平台分别关联 2、3 或 7 个此类子组件，不能误认为 48 个独立平台。扫描 MovePlatformTemp 未发现三关实例。

本批范围不包含普通上/左/右蘑菇及隐藏墙，未声称完成全部 S3 机关来源清单。主机关和辅助组件均保存世界位置、累计缩放、完整父链、源 GUID/fileID/行号、原始配置、最终配置和逐层覆盖。记录 58 个启用 BoxCollider2D，以及蒲公英的 19 个禁用 CircleCollider2D；禁用圆形组件没有被算作启用触发器。

## 参数与覆盖

| 类型 | 实际参数 |
| --- | --- |
| 移动机器 | normalAccX=2、normalAccY=2、windAccY=0；windSpeedY=-1.5、normalSpeedY=-4；弱风 X=4、强风 X=8；tempLeaveFrame 通常为 10 |
| 云 | speedX=4、acc=1、tempSpeedY=10、maxFrame=240；isCanDown 初始为 0 |
| 蒲公英 | speedX=15、speedY=10、mashJumpFrame=5 |
| 塌陷平台 | maxFrames=40、reFrames=120、isCanRe 初始为 1 |

森林实例 `forest/105719513/wind-machine-7338410049439587099` 世界位置为 **(254.5,180.5,0)**，将 tempLeaveFrame 从 10 覆盖为 **20**。另有数值相同的 normalAccX=2 显式覆盖、rc=null 引用覆盖及云 isCanDown=0 覆盖，原样留存，不能把“存在覆盖”都当作数值差异。rc 在 Start 查找玩家；isCanDown 也会被 PlayerControl 按挥旗状态更新，这些是来源状态字段，不应机械转换为设计开关。

来源 Fixed Timestep=0.016666668，按规格 60Hz 解释；云 240 帧名义约 4 秒、塌陷 40 帧约 0.667 秒、恢复 120 帧约 2 秒。加速度原逻辑按固定步直接加减，不能直接当每秒加速度。计数器比较符、同一步执行顺序、动画转换均另保留，名义时长不等于已验证端到端时间。

## 蒲公英接收对象差异

玩家相对 X：右侧 dx≥0.6 输出 (+15,10)；左侧 dx<-0.6 输出 (-15,10)；中间 -0.6≤dx<0.6 设竖直速度 15、isUP=true，帧参数从 5 增至 10。中间分支没有赋新的水平速度，不能误记成强制 X=0。

机器相对 X：dx≥0 输出 (+7.5,8)，dx<0 输出 (-10.5,5)，帧参数均为 5，没有套用玩家的中央分区。上述非对称按 Q05 保留。消费者使用 <= 计数条件，后续转换为时长时必须核对边界；本轮只输出每实例派生参数，不提交弹射请求。

## 复位规则：来源与迁移意图区分

| 类型 | 已确认来源行为 | 新工程待接规则 |
| --- | --- | --- |
| 云 | Start 捕获世界初始位置；启动后累计 rFrame，达到 maxFrame 停止并禁用碰撞。死亡中且未复生、云已启动时，Update 启动 0.5 秒延迟后进入消失流程。动画事件恢复位置及运动/碰撞 | T02 承载；项目管理风启动与寿命；按 T04 在 S4 接死亡复位，避免每帧重复排协程，补事件中断/超时兜底 |
| 移动机器 | Start 捕获 startPos；玩家上下车驱动计数，isLeave 且 sitTimes≥2 进入返程，清速度并关闭碰撞。满足 isDying/isFree/非返程/未复生条件时将 sitTimes=2，进入同一返程 | T02 支撑、T03 弹射；按拥有者清理运动/风源，T04/S4 验证回初始点和碰撞恢复 |
| 蒲公英 | 无直接死亡复位钩子；受风禁用弹射盒，无风且无玩家/机器占位时恢复；Down 清除发射方向状态 | 按自身恢复规则；按来源登记风和占位，T03 接受成功后清理动作，不回滚到检查点瞬间 |
| 塌陷平台 | 玩家站立且 isOnGround 时开始计数；达到阈值或接触后提前离开都会塌陷。隐藏时累计恢复计数，达到阈值且 isCanRe 才恢复。子组件在玩家/机器占位时禁止恢复 | T07 倒计时、提前离开、占位恢复；项目提供表现和参数，不能照搬任意退出便清空占位的单布尔实现；不臆定死亡一律回滚 |

云/机器的原始复位点逐实例记录为已解析的世界初始位置。换关重建和新流程采用初始状态；不持久化机关瞬时位置、风接触、塌陷剩余帧等。本表的新工程部分仅为既定规格的待接意图，不代表已有 T04 参与者或 S3 实现。

## 动画事件证据

关联扫描 4 个 AnimatorController、20 个 AnimationClip，共 24 份资产：

- 云 `Cloud-disapear.anim`：0.5 秒 RebirthPosChange；`Cloud-rebirth.anim`：0.33333334 秒 EndRebirth。
- 机器 `Assets/Art/Machine/FadeOut.anim`：0.51666665 秒 Back；`Assets/Anim/MachineOne/FadeIn.anim`：0.46666667 秒 ReBirth。两个来源 Clip 的 loopTime=1，不能默认事件只会发生一次。
- 蒲公英四个相关片段在 0 秒调用 Down；塌陷表现 drop.anim 在 0 秒 AudioPlay。

精确片段时长、循环设置和全部事件参数见数据及证据表。这是序列化事件事实，没有在 Unity 播放验证，也没有复制控制器或旧脚本。世界继续运行、安全区编辑不回滚机关的既定规则仍适用。

## 交付、复跑与验收边界

- [完整机关来源目录](../../Migration/Mountain/mechanism-source-catalog.json)：47 个主机关、67 个辅助组件、关联、原始/有效参数、父链、复位意图和动画证据。
- [逐实例坐标、参数及动画事件表](evidence/mechanism-source-audit.md)。
- `Tools/Resolve-WindwardMechanisms.py`：复用相机/检查点层级解析器；遇到不支持的变换或碰撞形状停止，避免猜值。
- 内容目录 schema 6 为每关关联 sourceMechanismIds，并检查机关证据来源哈希。

当前完整复跑顺序：`Resolve-WindwardPickupTriggers.ps1` → `python Tools/Resolve-WindwardConfinerEntries.py` → `python Tools/Resolve-WindwardMechanisms.py` → `Build-WindwardContentCatalog.ps1`。两个 Python 入口都会重算相机/检查点静态基础；来源未变时结果一致。使用 Python 3.14 / PyYAML 6.0.3。

实际静态检查：47 个主机关身份唯一，67 个辅助组件都有主对象，113 份来源哈希读取前后一致；目录生成通过，既有 50 组源素材/暂存副本哈希一致。Mountain、框架和 PackageCache 未修改；未提交、推送或发布。

S2 仍等待 T01。S3 云/机器需 T02，弹射需 T03，塌陷需 T07；组合死亡复位在 S4 接 T04 后验证。本轮未创建新机关 Prefab、接运行接口或迁移旧控制器，未执行 Unity 编译、运行、构建或 A05/A06/A07/A08 验收，不签收 S3。后续可独立补普通蘑菇/隐藏墙来源；正式接线仍按 S0→S8 门槛。

后续更新：普通方向蘑菇和隐藏墙静态来源已另行归档，见 [补充记录](mushroom-secret-wall-resolution.md)。当前目录 schema 7 的完整复跑，在 Confiner 入口之后运行 `python Tools/Resolve-WindwardMushroomsWalls.py`（包含本记录机关解析），最后生成目录。本记录中“不含蘑菇/隐藏墙”仍指 47 个主机关这一批统计范围。