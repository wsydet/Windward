# S3 P04补充：载具StopVertical到期与玩家承载结算顺序

2026-10-20，Ember0.20.4 / platformer-2d0.9.0 / Unity6000.5.4f1。独立最小白盒复现，未修改模板/PackageCache。

## 复现与真实输出

入口 `WindwardFlagAcceptance.LaunchS3CarrierProbes("rider-")`，FrameworkScene Edit→正式Play→Main→独立白盒。运行冻结WindwardWaveTrajectoryCandidate；真实合成键盘跳上Kinematic平台，配置Departure=None，唯一PlayerModule驱动物理。宿主DefaultExecutionOrder(-1000)，弹射保持期间只调用TrySetHorizontalVelocity(±2)，不回写请求Y。

请求为ConstantRise、Y20、13/60秒、PreserveControl、StopVertical。物理步0.02秒；左右初速独立场景均复现：

| 相对步骤 | 平台最终Y | 玩家Support.Y | 玩家Command.Y | 玩家位置Y | 平台位置Y |
| --- | ---: | ---: | ---: | ---: | ---: |
| 到期前一步 | 20 | 20 | 20 | 5.65500 | 4.51500 |
| 第11步，约0.22秒，到期 | 0 | 20 | 20 | 6.04323 | 4.51500 |
| 后一步 | 0 | 0 | -0.58860 | 6.01968 | 4.51500 |

到期步平台停止上升，玩家仍被提交旧支撑Y20，实际多上升约0.38823。下一步玩家失去支撑，随后下落。`None`离台配置不能防止这一帧旧承载贡献，因为问题发生时Source仍指向平台。

证据：[完整诊断报告](evidence/s3-carrier-probe-20261020-080108.txt)、[向左轨迹](evidence/s3-carrier-probe-20261020-080108-rider--1-False.tsv)、[向右轨迹](evidence/s3-carrier-probe-20261020-080108-rider-1-False.tsv)。实际FPS106.34/109.79，目标120；不是固定120FPS证明。诊断CASE PASS表示成功完成观察，报告已明确`REPRODUCED GAP P04`，不是该行为符合验收。

同批左右乘员顶棚用例使用ContinueVelocity：实际净空在约0.08秒使平台Y归零，宿主水平更新不恢复Y，乘员未穿顶，最终支撑Y没有上述不一致。这不能证明所有撞顶/弹射到期组合都通过。

## 原因定位和边界

项目宿主在-1000阶段先提交X，GameLauncher经PlayerModule调用PlayerSupportMotion.Observe读取平台Y；TranslationSupportLaunchTarget2D另有自己的FixedUpdate，默认未声明相对GameLauncher的执行顺序。此次实际调用次序中，目标组件在玩家读完支撑后才执行到期StopVertical。只要求“项目宿主早于玩家”不足以保证最终平台Y先结算。

当前Windward项目请求映射默认ContinueVelocity；本问题不能归因于或用来调整当前认可的普通跳、旗跳、墙跳、空中挥旗轨迹。它影响需要StopVertical的载具组合及通用契约完整性；P01平台自身碰撞仍是正式Mantis接入的另一个独立缺口。

## 所需维护契约与验收

请明确载具弹射计时/结束、产品水平驱动、平台自身碰撞、乘员净空与玩家支撑观察的阶段顺序，保证**玩家最终提交使用本物理步平台最终允许速度**。可提供已有正式配置方式，或在模板统一安排；不要让消费项目反射计时字段、手动调用组件私有FixedUpdate、再次驱动Player或覆写玩家刚体。

- 同步验证ContinueVelocity和StopVertical的到期步，记录平台目标/允许/最终速度、玩家Support与Motor提交，不仅检查下一个步的最终值。
- 覆盖左右水平、无乘员/有乘员、同时撞顶、替换和owner失效、暂停/恢复、离台None/Horizontal/Full。
- 保留P02水平输入/环境一次合成和P03成功刷新资格；保持旧调用默认兼容及既有玩家方案数值。
- 说明开始时长与物理步量化，交付公开示例、正式版本/hash、默认迁移策略与原始失败/复测证据。

可与[P01自身碰撞交接](S3-T02-carrier-collision-gap.md)一并处理。维护验证不能替代Windward的正式机关和原路线验收；S2听感待验、手柄暂缓、S3未签收。

## 可直接转发

请补查Windward载具P04到期顺序，交接单为 `C:\Users\wuyu\My\Windward\docs\implementation\S3-T03-carrier-expiry-order-gap.md`。在Ember0.20.4/platformer-2d0.9.0真实Play中，ConstantRise Y20、13/60秒、PreserveControl、StopVertical载具带乘员上升，第11个0.02秒物理步平台Y已归零，但玩家Support/Command仍是20，左右均使玩家额外上升约0.38823。项目宿主已声明-1000且仅写水平，问题在载具弹射组件自身到期发生于玩家观察支撑之后。请提供确保本步最终平台速度先于玩家提交的正式契约/配置和回归证据，涵盖结束策略、撞顶、替换、owner、暂停及离台。当前Windward默认ContinueVelocity和认可手感不改；不要修改Windward或绕过框架接口。可与P01碰撞问题一并交付。


## 2026-10-22 消费进展（保留上述历史复现）

Ember0.21.1 / platformer-2d0.11.0已实际消费。新增独立行为验收三批28个不同用例通过，包含原碰撞切向、原第11步到期同步、原单向平台、生命周期及到期/净空同一步。见 [项目验证](S3-carrier-0211-behavior.md)。实际载具与原房间路线等门槛仍保留，本单暂不关闭；历史REPRODUCED不转换为行为PASS。
