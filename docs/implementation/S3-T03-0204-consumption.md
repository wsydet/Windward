# Ember 0.20.4 / platformer-2d 0.9.0 消费与独立接线

2026-10-20。承接 [P02/P03 交接单](S3-T03-axis-wall-qualification-gap.md)。本轮开始时包升级和模板跨 minor 部署、定制恢复已由此前操作完成；本轮核验实际现场后继续消费，不重复部署，不把既有操作说成本轮重新执行。

## 实际版本、恢复与保护

- Unity6000.5.4f1，实际加载 `Library/PackageCache/com.ember@6f7118b6060f` 的 Ember0.20.4。manifest 指向 `v0.20.4`，lock 提交 `30af3012bcb1dba7e881d7c52dee5bd1dcdb072a`。
- 部署记录 platformer-2d0.9.0，内容 hash `f640fe07081a1958665c2ed9194196ea`；实际包模板同版本/hash。父 base0.8.3/hash `1270ce6dfcae3c01d050c09ecfd60337`，兼容声明0.20.0，不能将其误当安装版本。
- 已有完整 O/N/L/D 保护批次 `.utmp/ember-template-conflict-recovery/protect-20261020-145236/`。此次重新执行其快照验证，返回 verified=true；不使用部署后的 Assets 伪造旧 L。
- 恢复清单1780条全部与当前字节/存在性匹配。既有恢复记录为220文件、12目录、120资源单元、未决0；54条仅版本头的路径保留新部署头。[本轮核验](evidence/s3-t03-0204-recovery-audit.json)。
- 本轮另备份96份将涉及的项目脚本、完整候选及版本记录至 `.utmp/ember-template-conflict-recovery/consume-0204-t03/before/`，清单 `before.json`。
- 正式门禁null；`WindwardWallRestoreCandidate`、`WindwardWaveTrajectoryCandidate` 均通过 `PlayerSchemeWorkflow.Validate`，完整闭包均17项。窗口下次选择和项目默认仍为 PlayerDefaultScheme；独立白盒通过自有 PlayerConfig 冻结认可的 WaveTrajectoryCandidate。
- 既有 DefaultVolumeProfile 的4个未解析脚本GUID在旧/新/本地/部署后证据中一致。本轮未改这些配置，不把它们归因于本次契约消费。

## 项目专属接线

新增 `Assets/Game/Module/WindwardPlayer/WindwardMechanismLaunch.cs`。`ForPlayer(sourceId, velocity, holdDuration, verticalOnly, end)` 把机关配置映射为正式 T03 请求：

| 项目规则 | 映射 |
| --- | --- |
| 竖直上弹 | ConstantRise + PreserveControl，请求X归零；保持自身Y，原水平控制与惯性继续执行 |
| 侧向弹射 | ConstantRise + HoldRequestVelocity，使用实例配置XY |
| 两类成功弹射 | RefreshFirstVertical，由模板在 Accepted 前授予资格；项目不重复写资格 |
| 保持时长与结束 | 由调用方实例配置传入，不硬改玩家或全局物理 |

数值使用已迁移的旧规则：上蘑菇Y20、13/60秒；蒲公英中央Y15、11/60秒；侧蘑菇X±20/Y10、13/60秒。持续时间来自旧 inclusive 计数的名义换算，真实触发相位/量化仍须原房间验收。

当前仅独立接入场景 `WindwardS3ContractProbe.unity` 消费这个映射；没有把正式三关机关/Prefab批量改成新策略。无需新调参候选，因为请求策略不属于 PlayerFeel；场景独立、运行方案冻结，认可资产不修改。

诊断入口 `WindwardFlagAcceptance.LaunchS3Consumption(filter)`；真实 Play→Main→独立场景、真实 Input System 合成键盘与唯一玩家固定步。无手动 FixedTick、物理模拟、刚体赋速或私有字段写入。

## 实测报告与首次失败

首轮报告 `evidence/s3-t03-consume-20261020-071448.txt`，逐用例 TSV 和 `short-edge/` 物理指令轨迹均保留。报告中每步 PASS 是断言，不是独立验收用例数。

首轮观察器问题：

1. 部分反向用例在队列中的键盘事件尚未被 Dynamic Input 更新消费时就按“已经反向”计算期望速度。原 TSV 显示第一步仍是旧按键/旧 adapterX，实际X正确保持原方向；这不是契约锁住水平控制。
2. StopVertical 应断言已提交自身Y=0，然后由恢复的重力产生首个下落速度。原观察器要求物理积分后仍精确Y=0，实际为-0.5886（9.81×3×0.02），指令轨迹清楚记录停速0。保留原失败，不用改重力迎合测试。

定向报告：

- `s3-t03-consume-20261020-072307.txt`：前6个观察时点失败全部补验通过，新增死亡/原位恢复、顶棚中断通过；输入/暂停组合与owner收尾各保留一次失败。
- 输入组合除 D+W 归一化阈值问题外，发现真实产品遗漏：独立 Flag 按钮绕过模板 PlayerInputAdapter 抑制，轨迹在3.44秒进入 `windward-flag-air`。项目 `WindwardFlagActor.CanWave` 现显式检查公共 `PlayerLaunchTarget2D.IsLaunching`；Step仍消费阻塞期间的按键，结束后不重放。没有改模板内部或动作参数。
- owner失败是把发射起点尚未离地的瞬间当作“已经落地稳定”；收尾改为实体接触、Y近零、Idle、无弹射/飞行策略，才允许即时快照。
- `s3-t03-consume-20261020-072705.txt`：修复后上述2项均通过。**合计30个唯一消费用例最新结果通过**，不是把26+10+2次执行累加成38个独立用例。首次失败、工具编译枚举命名错误和修复说明在 [修复记录](evidence/s3-t03-0204-harness-repairs.txt)。

当前覆盖：左右初速、松键/反向/同向、Y15/Y20、真实单风/反向抵消/多来源风、保持时长、继续/停速；左右墙的上/侧弹各3轮不落地刷新且同步回调可见；默认策略仍不刷新/保持请求X；拒绝路径、输入不补发、暂停、同帧替换、旧owner隔离/当前owner销毁、死亡后原位恢复、顶棚和合法地面即时快照。载具侧尚未据此签收。

升级后的产品交叉回归：[072806 报告](evidence/s2-ordinary-regression-20261020-072806.txt)，**22个选定用例全部通过**。覆盖当前移动、普通40/600ms短长跳、地面旗跳，左右空中完整准备/自动回弹/落台进入自有风场（目标30/120），原局部路线、挥旗动画/声音播放链、目标240边缘旗跳三分支、持续按键/暂停、左右顶棚、死亡和弹射对挥旗的中断。

| 项目 | 本次实测 |
| --- | --- |
| 移动 | 速度10，地面刹停距离0.46，空中刹车约60 |
| 普通短跳 | 高1.608，上升约0.143秒、下降约0.182秒 |
| 普通长跳 | 高3.992，上升约0.341秒、下降约0.335秒 |
| 地面旗跳 | 高3.19093，上升0.46秒、落地下降0.48秒 |
| 自动回弹 | 相对起点升高1.88，上升0.22秒；落台辅助返回后接触自有弱风±5 |
| 30目标的完整挥旗组 | 实际平均约28.41～30.02 FPS |
| 120目标的完整挥旗组 | 实际平均约105.11～111.95 FPS |

普通短跳试次曾出现131.04ms单帧间隔、平均54.06 FPS；边缘240目标只记录了触发帧5.260/6.110/6.364ms，不宣称稳定240 FPS。物理步约20ms。P02轴向用例的平均FPS包含入口/设置，详见原报告，不能作性能基准。完整键盘事件/物理轨迹仍保留，测试均为合成输入；声音链通过不等于用户已确认听感。

最终 [消费证据汇总](evidence/s3-t03-0204-consumption-summary.json)：30个消费用例、22个交叉用例；36份既有候选/配置文件字节未变，1780条恢复清单除本轮3个有意修改文件外无意外变化，113份Mountain来源与基线一致。两个新增脚本是项目请求映射与Editor验收工具；3个既有修改文件是Flag入口及2个Editor调度器，没有改通用Player/Entity实现。

最后Unity已结束测试，恢复FrameworkScene编辑态，场景未脏、编译结束、Console错误/警告查询0条；窗口选择和项目默认仍是PlayerDefaultScheme。见 [最终编辑器状态](evidence/s3-t03-0204-final-editor.json)。所有备份保留，未提交/推送/发布。

## 阶段边界

S2 听感待用户确认，手柄暂缓。P02/P03 只在独立候选接线中验证，不提前签收 S3。承载载具、自有风/离台/顶棚组合、真实机关触发与复位、检查点恢复及三关整条原解法仍按 S3/S4/S7 阶段推进。未执行发行构建，不提交、不推送、不发布。
