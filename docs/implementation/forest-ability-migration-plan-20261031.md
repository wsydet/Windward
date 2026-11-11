# 旧森林18房间能力与解锁分区计划（历史计划；首批实现见接续）

2026-10-31接续：用户随后授权实施，首批资产接线、主动编译与46项编辑期检查已完成，详见[首批实施与待验](forest-ability-migration-implementation-20261031.md)。以下“未实施/计划值”保留为制定计划时的历史状态，不作为当前完成情况；实际接触、输入和通行仍未验收，正式路线和前序授旗未采用。

本轮仅制作计划与核对证据，不改房间/Profile/预设/场景，不采用正式路线，不迁移正式存档。性能优化按用户决定后置。既定语义沿用：指定事件成功提交后授予能力并开放对应出口；本轮死亡不撤销已提交解锁；返程按当地白名单限制但保留已获能力；新轮重置；继续恢复最后成功保存进度；旧档保留待迁移。以上不重新询问。

## 当前事实

实际消费项目仍Windward，com.ember0.25.1，业务platformer-2d0.13.0、技能源0.13.1；无升级或Apply。目标为ConnectionClosure20261031/Forest/Forest_Graph.asset，18房间、19条双向连接，含两个独立回环（其中一个是Crossroad与TravelWithMantis的两个不同接口），不是一条线性路线。图无正式abilityEntrances，18房间均无Profile，108份旧预设全部LegacyDiagnostic；保留其Locked/Ready/Spent身份，不静默转换。

18个内容场景和ForestHost均通过只读Additive打开、读取组件、finally关闭，未SaveScene或进入Play；无缺失脚本、读取后均不脏。5,092份相关资产、Skill与既有隔离库已建立本轮前指纹，上一阶段完整备份继续保留。事实文件在`evidence/forest-ability-plan-20261031/`：graph-and-presets.json、每关scene-*.json、topology-and-mechanisms.json。房间名称和ChallengeEvidence中的历史描述不充当本轮通行验收。

108份预设的Powers实际均启用wall-slide、wall-jump；air-jump、drop-through、ledge-hang/climb、head-jump及ground/air-dash未启用。挥旗独立于Powers，旧预设有Locked(false/0)、Ready(true/1)、Spent(true/0)。因此“允许某能力”和“当前轮已获资格/剩余次数”必须分别表达，不能把Ready或现有装配当正式已解锁记录。

蘑菇接触弹射与蒲公英弹射是环境机关，并非要新增的玩家能力。蒲公英在风中会关闭弹射；螳螂载具会响应风并承载玩家，不能把允许挥旗误写成总能获得风场平移帮助。秘密墙只做视觉揭示，贴纸仍沿原拾取/保存语义，不自动改成能力解锁物。Rest/Crossroad安全区在ForestHost中，保留其既有计时语义。

## 用户已选：前序已获挥旗，森林内接触训练牌授予墙技

记F={windward/flag-wave}，W={ability/wall-slide, ability/wall-jump}，FW=F∪W；基础移动/地面跳跃v1始终保留。W两项一起授予是教学建议，并非源码强制依赖。明确禁用其余受管能力，不以新Profile默认开放未启用能力。

用户已选择前两关F，JumpMushroom作为F→FW解锁关，其后15关均FW，不在岔路环内再插未定义能力差异。该分配保留后段既有墙跳/挥旗路径的能力空间，同时隔离前段能力。当前源码/历史描述不能证明前两关不用墙技可完整通过，未来必须补允许/禁止真实输入与主路验证；本计划不宣称最小能力集合已证实。

JumpMushroom的Bottom/0为before F，Right/2为after FW，授予差集恰为W，计划事件ID为`forest.unlock.wall-tech.v1`。用户已明确选择主动接触新增独立`ForestWallTrainingSign`即完成，不要求先由蘑菇弹射、不绑定检查点提交。计划对象路径为`WindwardRoomContent/Unlocks/ForestWallTrainingSign`，组件WindwardRoomUnlockZone.content指向本场景唯一RoomContent，grantId与本关冻结事件一致；独立BoxCollider2D为Trigger，不新增实体阻挡。位置候选(56.75,22.66)、触发尺寸(0.75,1.5)，仅为未写入资产的计划值。

通过现有WindwardRoomPlacement静态核对，该候选点有支撑、净空且未处于危险区；按房间声明玩家体积1×1.75与Trigger矩形比较，不与默认出生、Bottom/0与Right/2到达点、三个检查点恢复位置重叠。它位于原右侧检查点`forest/172335416/checkpoint-9025530827235013759`邻近，不移动任何旧检查点/出生/地形。此检查不能证明F能力下可实际走到，后续必须真实接触验证。训练牌提交只授予W，不补充挥旗次数或取消既有CD，不因进房/恢复检查点自动完成。

挥旗资格在此方案中须来自前序明确事件。隔离制作预设可显式声明F到达初态，但不代表正式新轮获得F。当前Graph.ValidateAbilityEntrances从空owned起算，不能拿F种子分析冒充空能力正式入口验证；正式前序授旗接线未确认前，本森林保持非正式路线候选，不能进房自动授予。FirstStep只有一个有效端口Right/1，当前解锁规则要求before和after端口，因此不能不改接口就把它直接标成解锁关。

完整18关的已启用机关数量与推荐集合见[房间矩阵](evidence/forest-ability-plan-20261031/room-matrix.md)。数量按实际组件，不把塌陷表现子块重复算成机关；不同房间是否必须使用某能力仍需真实输入。

逐关机关如何作用于能力、哪些判断只是历史风险，见[18关能力用途审阅](evidence/forest-ability-plan-20261031/room-ability-rationale.md)。以下仅表示逻辑连接，不改变图排版或任何实际世界坐标：

```mermaid
flowchart LR
  A[FirstStep F] <--> B[BrokenRoad F]
  B <-->|before Bottom/0 F| U[JumpMushroom F→FW]
  U <-->|after Right/2 FW| D[MushroomForest FW]
  D <--> E[StandOnMantis]
  E <--> F[BounceOtherWay]
  F <--> G[StickerBehind]
  G <--> H[FlyingMantis]
  H <--> I[LonelySticker]
  H <--> J[DandelionBounce]
  J <--> K[Rest]
  K <--> L[Crossroad]
  L <--> M[BetweenWallDandelion]
  L <--> N[PlatformlessJump]
  L <-->|Left/6↔Right/2| O[TravelWithMantis]
  L <-->|Left/4↔Right/0| O
  L <--> P[FallingMantis]
  L <--> Q[WindAboveMantis]
  N <--> Q
  Q <-->|两槽连续宽口| R[EndOfForest]
```

除A/B和U的before外均为FW。两项墙技在U真实事件提交前关闭；提交后U本身使用after FW，即使从before口回到U也不会撤销本轮已提交事件。再返回A/B时才按当地F屏蔽W，owned继续保留W。

## 已讨论但未采用的备选

**兼容迁移**：18关均声明FW，暂不在森林内新增授予事件。优点是能力允许范围贴近旧装配，回环不用重新分区；缺点是不形成森林内能力教学进度。正式资格仍须明确来自前序，不能默认全解锁。它只是迁移旧诊断到真实白名单的保守候选。

**森林从零**：FirstStep为明确空集合，BrokenRoad做空→F（Left/2 before，Top/0 after），JumpMushroom做F→FW，其余FW。BrokenRoad须在其Left/2进入区域、首个需要挥旗的挑战之前新增独立取旗对象；其默认出生却位于上层(26,12.66)，必须同时验证从默认出生、低口进入和返程都能实际到达该对象。FirstStep默认出生(16.25,2.66)靠近右口，旧低处入口与整段挑战不同；无旗是否通行、可选分支是否会困住玩家都未验证。不得移动旧出生、改玩家参数或把触发区盖住出生点来凑解锁。此方案改变较多，先做独立迁移预设与定向体验，不直接采用。

## 接口与回环边界

推荐分区的唯一集合升级边界为JumpMushroom内部，外部两侧分别匹配F与FW。Crossroad、PlatformlessJump、WindAboveMantis三角回环全部FW；Crossroad到TravelWithMantis两个口全部FW，不能只检查或只关闭一个口。FlyingMantis→LonelySticker是支线；BetweenWallDandelion、FallingMantis是末端支线，均不借支线拾取来隐式解锁主路。

若以后把解锁点放到WindAboveMantis，必须同时处理Crossroad直达与PlatformlessJump绕入两条入口；只锁其中一边会产生旁路。若只在TravelWithMantis某个口施加限制，另一个口仍能绕行。普通关不同集合不能直接连；任何新的分区边界都必须列出before/after端口、非空差集和事件，不用房间名称/普通连线冒充门禁。

BrokenRoad依赖FirstStep、MushroomForest依赖JumpMushroom的内容保留加载。加载依赖不是玩家通行边，不代表拥有能力，也不能绕过资格检查。EndOfForest→山顶的原章节出口保留但不采用，后续正式路线另行授权。

## 本轮已确认的产品选择

1. 用户选择“渐进候选：前序授旗，JumpMushroom解锁墙滑＋墙跳”。
2. 用户选择“主动接触训练牌即完成”。没有选择“先被原蘑菇弹射”，所以本轮计划不新增组合事件系统或把蘑菇弹射当授予前置。

方案和触发语义已明确，对象、ID、Profile与分区尚未写入资产或提交任何真实解锁。前序挥旗事件的具体位置/正式路线接线不在本次18房间图的已采用范围，保留为正式采用前置，不使用隔离初态替代。

## 本轮静态验证及边界

18内容场景的38个实际Portal均已核对唯一RoomContent归属、锚点、Trigger尺寸/启用和镜头引用，当前原图Validate无异常；宽口WindAboveMantis opening-east-passage↔EndOfForest opening-west-passage均保持两槽、14米高，不缩为普通窄口。两个加载依赖也保留。BetweenWallDandelion实际有4个启用危险区组件，历史ChallengeEvidence有“三危险区”描述，计划优先记录当前组件并保留旧说明，不按旧说明删掉第四个危险区。

使用临时未保存的Graph/Room/Profile副本绑定真实Powers中的wall-slide、wall-jump和独立挥旗，验证全部19条边集合匹配，状态分析从已获F种子遍历21个状态可达18房间；空owned起点按预期拒绝。墙技事件前Right/2关闭，提交后开放，重复提交不重复授予；返程早期房间有效集合为F、owned仍保留W。所有副本在finally销毁，无SaveAssets。这只是纯状态分析，不证明实际接触、碰撞门禁或路线可玩。

另一个重要预设边界：普通FW房间的隔离Ready可声明FW到达，但不会自动伪造`forest.unlock.wall-tech.v1`完成事件，所以不能把它的回退至JumpMushroom当完整进度返程验收。应从JumpMushroom before实际接触后走完整路线，或单独建立明确的JumpMushroom AfterUnlockDiagnostic作为解锁后诊断入口；后者不替代真实接触测试。源码已有该显式诊断模式，无需为此默认填满事件或增加新框架旁路。

## 实施分批、验证与回退

下一实施阶段按已选方案新建F/W/FW真实Profile和训练牌对象。建议在新`Forest_AbilityMigration`候选图与预设目录执行，图节点复用现有18个RoomDefinition、原世界坐标和19条边，不复制房间/地形或更换GUID。原Forest_Graph和108份旧预设文件保持原样；RoomDefinition的Profile和内容场景被多个图共享，因此未来修改会影响共享消费者的读取/画面，不能声称另建图就完全隔离了资产。须一次完整写入18关有效配置再做图校验，并复核旧LegacyDiagnostic仍不应用新能力路线、训练牌不会对旧会话误授予或误显示解锁成功。旧图与共享内容的行为保持需要相关回归，历史证据不自动升级为本轮通过。

第一代码阶段仅处理事件接线和冻结配置；按规则MCP主动编译、确认本轮重载和Console后，做边集合一致、旁路/双向/回环/多入口/分支汇合状态分析。随后实际输入确认前段禁墙技、后段允许墙技、精确挥旗初态，并实测未解锁出口、指定对象完成、返程当地限制和死亡恢复。长Play先说明范围耗时取得授权；静态图通过不等于实际通行，几何可达性不等于能力已获得。

首批迁移预设先限于FirstStep F默认点及低处原检查点诊断、JumpMushroom Bottom/0的before Ready/Spent、JumpMushroom Right/2的AfterUnlockDiagnostic，以及MushroomForest Left/3的FW Ready；精确checkpoint ID沿既有冻结入口API登记，不根据文件名手写假ID。先覆盖两项墙技确实禁止/允许、训练牌提交、出口资格与返程，再逐关增加后段预设，不一次声称108份旧诊断全部迁移验收。Spent只表达挥旗当下次数，不改变F允许集合或跳过原补充规则；后段直接启动不自动制造完成事件。

既有D10存档语义沿用；新诊断使用新隔离库，不迁移正式旧档、不修改历史证据。最终更新逐关制作回执与接续文档。回退只撤本轮迁移差异，Profile/对象先留档再移出，不删除旧预设、GUID、旧档或失败截图。当前仅文档与只读证据，回退无需改任何玩法资产。

本轮最终现场原B02Candidate不脏，图与18房间无未保存修改，无Play/试玩/清理、无编译失败。Console为0错误、两条保留的MCP WebSocket警告；本轮没有持久C#或资源变更，不要求新增编译。保护终检见同目录protection-final.json，旧预设、场景/GUID、Skill、部署/包记录和全部既有隔离库指纹不变；只有接续文档追加为预期改动。
