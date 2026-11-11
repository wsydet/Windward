# 贴纸、叙事与进度实现

[实现目录](README.md) · 对应[贴纸](../planning/stickers.md)、[叙事](../planning/narrative.md)、[关卡流程](../planning/levels-and-flow.md)。

## 1. 当前产品数据契约

[WindwardRun](../../../Assets/Game/Module/WindwardFlow/WindwardRun.cs)中WindwardProgress当前schemaVersion=2，包含challengeSeconds、deaths、collectedPickupIds、bag、flag、lastCompleted、endingPrevious、completedRunId。Codec的DataTypeId仍为`windward.run.v1`，编码版本2，能读取版本1并迁移历史字段；不要把字符串后缀当作当前schema版本。

外层组合记录保存RunId、LevelId与Checkpoint。活动槽位为0，写入沿用CheckpointSaveSession与PlayerDataModule，不能新增第二套JSON文件分开保存解锁或贴纸。

| 已有API/文件 | 使用边界 |
| --- | --- |
| [Flow.ReadProgressSnapshot](../../../Assets/Game/Module/WindwardFlow/WindwardFlowModule.cs) | 返回RunId/Revision深拷贝，不把返回值当内部可变引用 |
| 同文件TryCommitProgress | 检查轮次/版本/会话；提交时重新构造允许的字段，统计由Clock掌握，历史保持原值 |
| 同文件SaveAsync/ReadAsync/ContinueAsync | 沿现有组合记录保存与恢复，不直接绕写槽位 |
| [WindwardCompletion](../../../Assets/Game/Module/WindwardFlow/WindwardCompletion.cs) | 完成冻结、上轮对照、新一轮保留最近完成；不是无限历史列表 |
| [WindwardRunCommands](../../../Assets/Game/Module/WindwardFlow/WindwardRunCommands.cs) | 返回失败重试/取消、重开先准备后替换旧槽 |
| [WindwardSceneParticipant](../../../Assets/Game/Module/WindwardFlow/WindwardSceneParticipant.cs) | Load恢复世界/检查点及绑定本次会话 |

新增字段不能只加到WindwardProgress：当前TryCommitProgress显式构造白名单、Copy/Validate、Codec及NewRun都会影响字段保留。还需检查Checkpoint中能力快照与新产品解锁字段的权威关系。

## 2. I05：二段跳解锁持久化

先解决D10：解锁时点、重开是否重置、死亡/Load/换关的行为。候选做法是在产品进度保存明确解锁标识，并在正式玩家准备/恢复边界统一应用；具体字段名和版本迁移未定稿。

必须完成以下链路：

1. 选择唯一权威来源，避免“产品标识已开、Checkpoint能力快照仍关闭”的相互覆盖。
2. 按实际公开能力接口改变开放状态；PlayerPowerProgress目前只提供查询，不能编写不存在的Unlock调用。
3. 区分永久/本轮解锁与即时剩余次数。稳定检查点恢复不应还原任意半空连招进度，次数基线依据批准规则构造。
4. 扩展Copy、Validate、提交白名单、编码/解码、旧版本默认值、新游戏、NewRun和完成继续流程。必要时升schema，并保留旧版本读取能力；不擅自改DataTypeId让旧槽失联。
5. 用本轮隔离存档覆盖：旧存档、未解锁新档、已解锁、解锁后死亡、新Play继续、换关、重开、保存失败后重试。

不得先改现有正式存档再决定迁移规则。异常数据明确报错，不能默默把未知版本当空新游戏。

## 3. 贴纸事务与界面

| 文件 | 现有职责 |
| --- | --- |
| [WindwardStickerCatalog](../../../Assets/Game/Module/WindwardStickers/WindwardStickerCatalog.cs) | 强校验13定义/11点、源身份和关卡分布 |
| [Content.asset](../../../Assets/GameResource/Resources/Config/WindwardStickers/Content.asset) | 当前正式11点身份与坐标 |
| [WindwardStickerPickup](../../../Assets/Game/Module/WindwardStickers/WindwardStickerPickup.cs) | 拾取业务接入 |
| [WindwardFlagTransaction](../../../Assets/Game/Module/WindwardStickers/WindwardFlagTransaction.cs) | 同轮次Revision草稿，确认后背包移除与旗面追加一次提交 |
| [WindwardFlagLayout](../../../Assets/Game/Module/WindwardStickers/WindwardFlagLayout.cs) | 完整大图矩形边界与四禁放矩形 |
| [WindwardFlagEditor](../../../Assets/Game/Module/WindwardStickers/WindwardFlagEditor.cs) | 独立输入服务、局部InteractionLock、保存重试、会话代次 |
| [WindwardFlagPresentation](../../../Assets/Game/Module/WindwardStickers/WindwardFlagPresentation.cs) | 放下/拿起帧和曲线；Closed/PuttingDown/Opening/Editing/PickingUp五阶段 |
| [WindwardFlagViewSnapshot](../../../Assets/Game/Module/WindwardStickers/WindwardFlagViewSnapshot.cs) | 只读展示快照，供完成/历史视图 |

确认放置后先在内存提交再保存；保存失败不能重扣物。事务实例ID不变、层级首5后续最大+1。新UI必须继续通过既有事务入口，不能直接操作进度数组。

如果D08确认支持移动/撤销/取回，要先定义是未保存编辑草稿还是已提交成果的反向事务，处理层级、实例唯一性、并发Revision、保存失败以及完成快照。它不是仅加一个按钮。

## 4. I08：贴纸叙事与美术

本轮只确认语义“贴上即共同经历”，没有批准新增数量、重画全部贴纸或更换底图。可在内容确定后为现有稳定ID补玩家名称/描述/经历关联；不要改变稳定拾取ID导致旧档重复收集。

若增加正式投放，必须同步Catalog硬校验、场景实例、内容表、旧档兼容、完整边界和展示，而不是直接加一条数组元素。若开场有旧旅行痕迹，优先明确它是底图美术还是可操作实例，不默认给背包发物品。

正式EUI创建/编辑/绑定/代码生成使用ember-eui-build流程，生成区不手改。更换UI前列出必需信息与行为，保留输入锁、预览取消、保存失败重试与异步回调代次隔离。

## 5. NPC与支线当前不实施

C09明确暂留空。不预建任务Manager、好感度、NPC名单、对话树、奖励发放或剧情存档字段。当前只保留策划占位；待具体内容确定后再选择最小实现。

按新增C12，原三关通过关卡编辑器按有效镜头段重现已纳入第二阶段目标，一镜头小关为独立数据/评级/编排单元；旧命名房间不是最小粒度。本次文档调整本身不执行场景重建或正式路线切换。拆分和编排插入需核对场景入口出口、相机、区域计时、检查点和存档身份，保留旧整关对照和旧LevelId/检查点/拾取映射；不得因拆分或排序使已提交成果丢失、重复奖励或静默重置进度。原保存记录仍以旧LevelId/Checkpoint组织，新增roomId代表镜头小关，路线变化须先明确兼容方案，不能以BuildIndex或小关序号替代稳定身份，也不新增第二套进度存储。NPC/支线继续不实施。

## 6. 验收重点

不修改事务时沿用旧通过证据，仅验证新增描述/资源/界面实际影响的路径。修改事务或存档时增加有意义的失败边界：版本迁移、过期副本、重复提交、磁盘失败重试、退出取消、完成记录冻结。原有数据保护与运行入口按[验证章](validation.md)执行。
