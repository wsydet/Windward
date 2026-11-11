# S7 本轮收束与唯一剩余连接（2026-10-25）

> **当前（2026-10-26）：[S7 收束与 S8 接续](../archive/stages/S7-closeout-and-S8-handoff-20261026.md)。最后一条 Flying Mantis → Lonely Sticker 已通过连续物理连接、自然检查点与落盘验证；S7当前接续清单已闭合。S8尚未执行，留待其他对话。下方保留历史阶段状态。**

**S7 尚未整体通过。** 本轮已补山顶十房至自然结尾、森林剩余主线／回环及全部原检查点死亡后继续输入证据；唯一未闭合的物理连接为 **Flying Mantis → Lonely Sticker 上方支路**。这是本轮工作收束，不是降低门槛后的阶段签收。S8 留待其他对话，本轮未构建。

## 真实版本与保护

Ember 0.22.0、platformer-2d 0.11.3、模板封存 `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。Game.Player.Runtime MVID `06612bc5-5670-4839-8956-11d3f98c2a41`，Assembly-CSharp MVID `0588b70a-ba83-481d-953f-ef7812ec8476`。

本轮没有修改生产 C#、Assets、方案、输入配置、碰撞体、PlayerFeel、重力或风公式；没有待编译实现变更，未触发多余项目编译。输入探针通过 MCP CodeDOM 动态运行，不冒充 Unity 项目编译验证。Mountain、框架及 PackageCache 只读；无重新部署、Git 提交、推送或发布。没有调用异常 MCP 截图路径。

两次独立 Play 均只启动一次：山顶 `205820-abf383`、森林 `214625-da99f5`；暂断分别按框架规则在第4／第3次重连恢复，未重复启动。细节及失败顺序见[工作记录](S7-completion-worklog-20261025.md)。

82项[开始保护](evidence/s7-completion-start-protected-20261025.json)与[结束保护](evidence/s7-completion-end-protected-20261025.json)全部一致。山顶完成存档57文件[前后逐字节哈希一致](evidence/s7-summit-completed-save-end-protected-20261025.json)。本轮没有重跑已签收 S3～S6 专项；为缺失连接使用必要物理前缀，保留其完整轨迹。

## 完成范围与证据

| 范围 | 当前结论／证据 |
| --- | --- |
| 序章四房与正式森林入口 | 沿用[既有完整路线](S7-route-gaps-20261024.md)及[第一／第四检查点复生](S7-checkpoint-and-forest-delta-20261024.md)，未重跑。 |
| 全部原检查点 | [40点对账表](S7-checkpoint-reconciliation-20261025.md)：序章4、森林26、山顶10。35点为受控真实死亡链的 READY→后续输入，5点来自自然死亡→原点恢复→继续输入。仅证明此范围，不把后续含失败的整条路线改成通过。 |
| Broken Road 下层→上层 | [215356](evidence/s7-route-20261025-215356.tsv)，经原塌陷台、左回弹、左壁墙跳自然激活上层，[独立结果](evidence/s7-broken-road-upper-natural-20261025.json)。 |
| Mushroom 内部与 Stand on Mantis 入口 | 215912、215942、220014、220055、220125、220141分段实走；新增三个 Mushroom 检查点和 Stand 点恢复专项。成功范围详见工作记录。 |
| Stand on Mantis→Bounce | [220442](evidence/s7-route-20261025-220442.tsv)→[220508](evidence/s7-route-20261025-220508.tsv)：正式危险带中风驱、真实承载、离台与原阶梯，无新增死亡。 |
| Flying Mantis 正式主线→Dandelion | [230236](evidence/s7-route-20261025-230236.tsv)→[230623](evidence/s7-route-20261025-230623.tsv)，从原入口经下绕、上弹蘑菇、挥旗和墙跳到右检查点，再到 Dandelion 原检查点，死亡保持45。[独立结果](evidence/s7-flying-formal-main-completed-20261025.json)。**不包含上方 Lonely 支路。** |
| Falling 原机关回环 | [225044](evidence/s7-route-20261025-225044.tsv)→225119→225149→225241→[225320](evidence/s7-route-20261025-225320.tsv)：正式风驱承载→下层原台→交替墙跳／挥旗→原检查点193,166.64，死亡保持38。中间高度判据失败保留，[独立结果](evidence/s7-falling-formal-loop-completed-20261025.json)。 |
| Falling→Crossroad上层→Wind above | [221323](evidence/s7-route-20261025-221323.tsv)→221347→[221423](evidence/s7-route-20261025-221423.tsv)，实际越顶棚边缘、上长廊、原单向平台。**纠正旧待办：Platformless 正上方是实体层，已证实出口为左返 Crossroad；不再把直接向上连 Wind above 当既定原路线。** |
| Wind above 正式危险带 | [222644](evidence/s7-route-20261025-222644.tsv)，原柱／蘑菇台／真实载具／上方蒲公英／挥旗越柱到右原检查点，死亡保持23。[独立结果](evidence/s7-wind-above-formal-completed-20261025.json)。不等于重新验证双花低位风专项。 |
| 森林其余已过连接及正式出口 | 沿用 Rest、Crossroad、Platformless、Travel、Between 等既有分段及[正式出口→山顶入口](S7-forest-exit-and-summit-entry-20261025.md)。没有用候选场景替代正式危险带。 |
| 山顶十房至自然结尾 | Move Cloud → Wall Jump and Cloud → From Wall to Cloud → Two Cloud → Follow Cloud → Jump to Other → Follow Other → Near Top → Very Close → Top，十个原检查点恢复后继续前进，最终自然触发正式出口与结尾。全部尝试见[54段索引](evidence/s7-summit-completion-route-index-20261025.json)，失败不删。 |
| 11个正式贴纸点 | 沿用[既有物理与保存证据](S7-remaining-stickers-20261025.md)，不要求重新全收集。本次 Falling 必要连接前缀经过贴纸9范围，隔离槽实际再次自然拾取9；如实记录，**不计新增贴纸验收**，未覆盖旧已通过存档。 |

这些证据是分段连接与独立恢复的组合，不宣称一次无重置、无死亡、同槽全收集的三关长跑，也不宣称稳定低帧率全覆盖。

## 山顶完成事务与隔离存档

[自然结尾运行证据](evidence/s7-summit-natural-ending-runtime-20261025.json)与[磁盘摘要](evidence/s7-summit-natural-ending-disk-20261025.json)：RunId `571af3b8c3f647ed91a30013688fa5bc`，末尾自然出口约(367.29,89.57)，EndingPending／Committed／PageReady成立，计时冻结，completedRunId和lastCompleted同一RunId。死亡41＝11次受控准备＋30次自然失败；计时2471.530015300028包含等待／定位，不是速通或性能基准。本槽旗面为空、无上一轮成绩，不宣称新验证非空前后旗面对比。

森林最后[运行状态](evidence/s7-completion-final-runtime-20261025.json)与[只读磁盘](evidence/s7-completion-final-disk-20261025.json)：RunId `ad9faa5d453d43c98f15a3b8424409a8`，Flying 原入口检查点，死亡49，贴纸9单实例、旗面空。它是独立诊断槽，未代替山顶完成槽。存档时间与最终观测时间可以不同；不把观察等待计时称为丢时。

## 唯一未闭合连接：Flying Mantis → Lonely Sticker

原开口 X[157,161]，原单向平台顶95.75；上行前平台顶89.75，左悬垂 X[150,151]／Y[86.75,89.75]，不是隐藏墙碰撞。Lonely 原检查点范围 X[152.64,156.64]／Y[93.5,103.5]。来源与早期失败见[原入口核对](S7-flying-upper-and-bounce-rest-20261025.md)和[定位记录](S7-flying-lonely-connection-20261025.md)。

本轮左向蘑菇→悬垂左侧、载具上弹→左缘离台→挥旗、入口高台→右向蘑菇等尝试均未完成上行。231550、231655在原危险带死亡；231747、231836、231900、231917在入口侧墙／顶棚下超时；232004目标台地未到；232032探针 `require:ground` 缺参数抛出异常但实际到入口高台(139.21,91.64)，不能算该探针通过；232058再次在X141.485侧墙回落。全部原计划和记录保留。

目前没有证据证明是框架支撑、状态转换、碰撞尺寸或风公式缺陷，也没有证明原路线不可达。不得改已签收手感来制造通过，不得将 Lonely 自身原检查点→贴纸7既有通过拼接为本连接通过。进一步推进应先取得可验证的原解法／机关时序依据，再作针对性连续验证，避免继续无依据扩大输入枚举。

## 接续与 S8 边界

下一次只需解决上述上行连接；成功必须从 Flying 已验证可达位置开始，以实际输入连续进入上方平台／Lonely原检查点，无传送、无关闭危险、无改运动参数；保留失败与修复说明，并核对82项保护。完成后再签收 S7，更新本页和实施索引。其他本轮通过范围不再重复。

S8尚未执行：Windows构建、构建后完整A01—A19及交付验收仍独立；手柄继续暂缓，不能写通过。S4/S5/S6用户签收不重新打开。

最终[编辑器状态](evidence/s7-completion-final-editor-20261025.json)：Play已释放，FrameworkScene未脏、非编译／非导入，runInBackground=false，仅1个物理键盘，Player程序集MVID未变。[Console](evidence/s7-completion-final-console-20261025.json)错误／警告0。[森林全尝试索引](evidence/s7-forest-completion-route-index-20261025.json)、[森林隔离槽哈希](evidence/s7-forest-completion-save-protected-20261025.json)和[最终输入驱动](evidence/s7-completion-rider-driver-final-20261025.cs.txt)全部保留。
