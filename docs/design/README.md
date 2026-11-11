> **目录用途与状态 · 2026-11-11**：本目录保存设计方向、未定规则和分阶段规划；当前32房正式采用、旧图清理和目录迁移等实际结果见[当前实施状态](../implementation/current-state.md)。下方旧E/W、版本和“下一步”按原时点保留，不能据此重复升级、恢复旧候选或自动启动新玩法。设计决定与任务约束本身不因状态索引整理而撤销。

> **地图与关卡当前入口（2026-11-10）：** [地图版本与文件分类索引](../archive/historical-entries/implementation/map-inventory-20261110/README.md)按GUID、Graph/Level/Trial及采用记录说明现用/历史/候选关系。当前网页维护源为RoomTerrainLabMiaoda；本页下方制作顺序与旧阶段文字保留原设计上下文，不覆盖最新实施与用户决定。

# 《风径》策划与程序实现文档

收束版本1.0 · 2026-10-26。两套文档分别面向人和后续开发对话；新增玩法尚未编码，具体待定规则集中记录。

**当前执行顺序（2026-10-26用户确认）：框架完成关卡编辑器 → Windward完成编辑器适配与验收 → 新跳跃、新交互与新玩法关卡。** 前两阶段使用已有玩法验证制作工具，不提前实施二段跳、场景风、恢复点或造风机关。阶段完成条件见[程序接续入口](implementation/README.md)；这条“先框架更新”的推进位置属于2026-10-26规划时点，当前推进事项以上方实施状态为准。

## 给人阅读：游戏策划

从[游戏策划总览](planning/README.md)开始。

| 文档 | 内容 |
| --- | --- |
| [玩家状态与能力](planning/player-states.md) | 全部玩家行为、环境影响与控制阶段，现行/未启用/计划能力、转换与数值基线 |
| [风与机关系统](planning/wind-and-mechanisms.md) | 现有机关、三类确认扩展、补充候选、风规则与组合目标 |
| [贴纸与旗面系统](planning/stickers.md) | 收集、背包、旗面底图、编辑状态、保存及共同旅行的意义 |
| [关卡、流程与表现](planning/levels-and-flow.md) | 功能验证关卡定位、计时、死亡、保存、完成与叙事节奏 |
| [故事与叙事](planning/narrative.md) | 故人的旗、旅行与贴纸，NPC/支线明确留空 |
| [设计决定与待定项](planning/decisions.md) | C01—C11确认方向与执行顺序、D01—D12待定项及决策时机 |

## 给后续对话使用：程序实现

从[实现与对话接续入口](implementation/README.md)开始，按用户指定的任务ID推进。

| 文档 | 内容 |
| --- | --- |
| [玩家实现](implementation/player.md) | 正式28节点映射、真实接口、二段跳/恢复资源接入与边界 |
| [风与机关实现](implementation/wind-mechanisms.md) | 来源所有权、输入输出、消耗再生、世界复位与组合接入 |
| [贴纸、叙事与进度实现](implementation/content-and-save.md) | 事务、schema、解锁持久化、UI与内容扩展范围 |
| [验证、证据与交接](implementation/validation.md) | 编译规范入口、任务验收矩阵、证据与下一对话交接模板 |

这两套文档是后续维护入口。确认方向不等于所有参数已定稿，补充候选不等于全部制作；不要把讨论建议自动写成正式规则。既有工程执行历史仍在[docs/implementation](../implementation/README.md)，与本页的程序规划目录不同。

## 关卡制作工具：框架先行与项目适配

2026-10-26新增两份详细方案。推荐在Unity内以Scene视图、原生Tilemap和Prefab素材库构成关卡制作工作台，并通过正式生命周期快速试玩。形式仍为建议，尚未实施；本轮没有升级框架或改动游戏资产。

两份方案已补充至1.1：首版包括0.5×0.5、1×1、0.5×10、10×0.5等基础白盒尺寸及消费端自定义尺寸、连接规则驱动的瓦片自动拼接、背景/装饰编辑，以及模板提供的地形/机关/背景/装饰四类制作skill。新增框架F13—F20、本地W13—W18验收要求；基础拼接不再只是后续候选。1.1修改前备份位于`.utmp/ember-doc-maintenance/before/level-authoring-v1.1/docs/design/`。

当前两份方案为1.2，进一步固定上述三阶段顺序与交接条件。相关文档修改前备份位于`.utmp/ember-doc-maintenance/before/level-authoring-sequence/docs/design/`。

| 文档 | 使用对象与内容 |
| --- | --- |
| [框架需求与交付契约](editor/framework-level-authoring-request.md) | 可独立发给框架维护者：形式比较、包/模板/项目分层、扩展契约、试玩与隔离、场景登记修复、交付验收 |
| [Windward本地适配方案](editor/windward-level-authoring-adaptation.md) | 给后续项目对话：现有地形/机关接入、素材目录、稳定身份、迁移、E00—E07任务与验证 |

## 保留的现状快照与讨论来源

下列文档保留原始来源、数值、坐标与讨论过程，作为参考；新增需求和任务状态以后更新到上方两套文档。

| 原文档 | 保留价值 |
| --- | --- |
| [01 游戏概览](01-overview.md) | 复刻时的体验与规模概览 |
| [02 玩家与风](02-player-and-wind.md) | 原数值与动作时序依据 |
| [03 地图与机关](03-world-and-mechanisms.md) | 房间清单、安全矩形与来源统计 |
| [04 贴纸与底图](04-stickers-and-flag.md) | 11点坐标、禁放矩形与原资源说明 |
| [05 流程与表现](05-flow-and-presentation.md) | 原流程、声音与表现来源 |
| [06 依据与议题](06-evidence-and-discussion.md) | 初次静态核对与历史讨论入口 |
| [07 扩展讨论记录](07-expansion-candidates.md) | 本次收束之前的想法沿革及备选解释 |

前一轮收束新增7份策划、5份程序文档，更新本索引与07状态说明；备份位于`.utmp/ember-doc-maintenance/before/planning-consolidation/docs/design/`。本轮另新增2份关卡制作工具方案并更新索引，索引修改前的工作区版本保存在`.utmp/ember-doc-maintenance/before/level-authoring/docs/design/`。两轮均未删除历史资料或修改游戏代码/资产。
