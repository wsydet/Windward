# 06 依据与策划讨论清单

[返回目录](README.md)

## 1. 证据使用原则

本次是静态整理，没有运行新的Unity用例或进行新人工试玩。实现规则优先核对正式资源引用和业务源码；签收范围使用较新的收束记录；源迁移表只用于解释来源和内容目录。旧过程文档中的“尚未实现”须结合后续收束判断。

正式序章Config的方案GUID已解析到`Assets/Game/Development/Windward/S4/Life/Scheme.asset`。该路径虽然含Development，却被正式配置引用，不能因目录名把它排除；同样不能把目录中所有Candidate/Diagnostic资产都当作正式玩家配置。

## 2. 核心来源映射

| 主题 | 直接依据 | 辅助记录 |
| --- | --- | --- |
| 玩家正式能力与手感 | [Life/Scheme](../../Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset)、[Life/Graph](../../Assets/GameResource/Windward/Shared/EmberFsmGraph/cb688248/Graph.asset)、[序章Config](../../.utmp/level-cleanup-approved-20261110-195753/before/Assets/Game/Levels/Windward/prologueConfig.asset) | S2既有手感与后续S7路线记录 |
| 挥旗/风 | [动作](../../Assets/Game/Module/WindwardPlayer/WindwardFlagDefinition.cs)、[资源与次数](../../Assets/Game/Module/WindwardPlayer/WindwardFlagActor.cs)、[风规则](../../Assets/Game/Module/WindwardWind/WindwardWindContacts.cs) | 已认可挥旗参数与S8有限增量 |
| 地图/房间 | [源目录](../../Migration/Mountain/room-reconstruction-catalog.json)、[三关正式目录](../../.utmp/level-cleanup-approved-20261110-195753/before/Assets/Game/Levels/Windward) | [S7收束](../archive/stages/S7-closeout-and-S8-handoff-20261026.md) |
| 安全区 | [批准范围与消费](../implementation/S4-safe-platform-proposal-20261023.md) | S4区域/恢复验证 |
| 贴纸 | [Content](../../Assets/GameResource/Resources/Config/WindwardStickers/Content.asset)、[Layout](../../Assets/GameResource/Resources/Config/WindwardStickers/FlagLayout.asset)、[编辑业务](../../Assets/Game/Module/WindwardStickers/WindwardFlagEditor.cs) | [S5签收](../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)、[11点证据](../implementation/S7-remaining-stickers-20261025.md) |
| 计时/死亡/保存 | [Run](../../Assets/Game/Module/WindwardFlow/WindwardRun.cs)、[Life](../../Assets/Game/Module/WindwardFlow/WindwardLife.cs)、[Commands](../../Assets/Game/Module/WindwardFlow/WindwardRunCommands.cs) | [S6收束](../archive/stages/S6-closeout-and-S7-handoff-20261024.md) |
| 完成记录 | [Completion](../../Assets/Game/Module/WindwardFlow/WindwardCompletion.cs)、[Ending](../../Assets/Game/Module/WindwardFlow/WindwardEnding.cs) | [S6结尾](../implementation/S6-ending-20261024.md) |
| 当前可运行交付 | [S8收束](../archive/stages/S8-delta-closeout-20261026.md) | 07号Windows64开发包及九项有限断言 |

## 3. 已实现与验证范围

| 范围 | 可以采用的结论 | 不能扩大的结论 |
| --- | --- | --- |
| 核心玩家/机关 | 当前键盘复刻规则及既有通过路线有效 | 不代表手柄或所有输入变体通过 |
| S4—S6业务 | 沿用死亡/计时/保存/旗面/返回/结尾的各自签收与证据 | 不等于新Windows包全部重新验证 |
| S7 | 登记路线清单闭合，40检查点和11贴纸点有对应证据 | 不是同槽全收集、全程无准备长跑 |
| S8 | 07号Windows64开发包构建成功、0错误0警告，有限核心九项断言通过 | 不等于完整A01—A19、性能长测、所有系统运行包验收 |
| UI | 当前功能入口存在，后续有替换意向 | 不把临时排版和诊断展示写成最终美术规范 |

## 4. 下一轮策划讨论议题

以下是由现状规则引出的议题，不是确认缺陷或实施清单。本轮先建立事实基线；下一轮可以逐项比较优化方案，再决定是否修改游戏。

| 议题 | 现状依据 | 需要回答的问题 | 后续可观察的信号 |
| --- | --- | --- | --- |
| 游戏体验优先级 | 精细动作与自由装饰共存 | 更重视挑战掌握、探索发现，还是轻松表达？ | 玩家愿意重复哪类行为、在哪类段落退出 |
| 挥旗学习成本 | 造风、后坐、回弹、资格恢复同时存在 | 初次玩家能否理解完整因果？先教哪一层？ | 第一次自主成功、误用方向/时机、按键无响应困惑 |
| 风与机关可读性 | 蒲公英受风禁用、载具规则不同 | 如何让玩家预判风的正负作用？ | 是否靠观察调整，还是只能盲试 |
| 房间目标与支路识别 | 森林有多分支及回环 | 玩家能否区分推进路线、收藏路线和回返路线？ | 迷路时长、反复走同段、拿到贴纸后找不到出口 |
| 安全区表达 | 仅4个小矩形，检查点不等于安全区 | 玩家怎样知道已停表、能编辑，为什么此处不能打开？ | 无效E请求、边缘误出区、是否愿意停留 |
| 收藏价值 | 贴纸是装饰，无通关门槛 | 玩家为什么愿意承担支路风险？ | 发现率、主动绕路、收集后实际放置比例 |
| 旗面编辑自由度 | 确认后无现成移动/撤销入口，可层叠 | 一次性选择是否符合希望传达的装饰体验？ | 放置后悔、遮挡满意度、编辑耗时与弃用 |
| 收集节奏 | 11点集中在序章/森林，山顶无新点 | 山顶应专注收束挑战还是继续给探索回报？ | 进入山顶后的动机变化、对结尾旗面的关注 |
| 成绩含义 | 只计挑战时间，安全区停表；展示死亡 | 是个人成长记录、速通比较，还是单纯纪念？ | 玩家是否误读计时、成绩是否推动下一轮 |
| 历史保留 | 只保留最近完成与当前结尾对照 | 玩家需要比较上轮、最好成绩，还是作品收藏？ | 对失去旧作品/旧成绩的反馈 |
| 失败与复生节奏 | 遮幕、回位、复生共同组成等待 | 重试是否足够清楚和流畅？ | 失败后的实际等待、连续死亡后退出率 |
| 正式UI信息 | 当前UI准备替换 | 哪些信息常驻，哪些只在需要时出现？ | 关键状态漏看、提示过载、操作入口发现率 |

观察项是建议收集的证据类型，尚未部署埋点，尚无统计结果或通过阈值。

## 5. 现阶段仍缺少的产品定义

- 目标玩家、目标难度和预期单轮时长；不能用自动化路线等待时间代替玩家通关时长。
- 叙事背景、角色动机、关卡中文命名及贴纸玩家名称；不从源文件名编造故事。
- 正式HUD、帮助/教程呈现和最终UI视觉规范；现有页面并非完整设计稿。
- 无障碍选项、按键重映射与最终手柄体验目标；存在输入映射不代表已交付完整体验。
- 恢复故障的玩家可操作出口；源码中仍保留Faulted路径接入提示的待办。
- 是否需要全收集目标、最佳成绩、永久作品册；当前实现不包含这些规则，不应在介绍中承诺。

## 6. 建议的讨论顺序

先确认游戏希望玩家获得的主要体验；再讨论玩家动作与风的理解成本；随后讨论地图引导、挑战/休息节奏；然后讨论贴纸价值和旗面自由度；最后把确定的信息需求落实到新UI。

每个议题按“现状 → 玩家问题假设 → 备选方案 → 预期收益与代价 → 验证办法”记录。问题未有证据时保持为假设。这样可以在保留已认可手感的前提下讨论改进，不把复刻过程中的技术困难自动等同为玩家体验问题。

## 7. 本次整理记录

新增本目录7份Markdown文档，未修改运行代码或Unity资产。开始时Git已有`ProjectSettings/ProjectSettings.asset`修改，本次保留。未升级、部署、提交、推送或发布。

文档维护审计前后均只有1项既有问题：技能参考文件指向不存在的`../../../platformer-2d/ProjectActions.md`，属于本轮范围外。因此全仓strict审计不算全部通过；新增7份文档没有新增本地目标坏链。三关正式方案引用及正式Graph内嵌挥旗参数已核对；本次没有增加Unity编译或运行验收结论。
