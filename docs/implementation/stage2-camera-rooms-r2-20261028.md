# 镜头小关第二轮：A/B危险区、制作描述与根归属审计

后续：[第三轮记录](stage2-camera-rooms-r3-20261028.md)补齐源根对照并完成4个明确授权的原关镜头样本。以下是第二轮时点；“无Play”等表述保留本轮历史范围，正式单关/组合仍未通过。

2026-10-28，接续[首轮盘点与草稿](stage2-camera-rooms-20261028.md)，范围仍为E05-R1—R4、W19—W21。**本轮推进了可独立实施的内容与描述，正式单关/组合加载仍未接通，E05-R2不通过，E05-R3不展开，E05-R4未评级或插入X；阶段2不签收。**

保持Ember0.24.3、platformer-2d0.13.0及原正式三关。未升级、重部署、改PackageCache/模板快照、改正式路线、提交、推送或发布。本轮没有启动Play或新构建，不重复上一轮原整关A↔B、B03、字体显示、退出或历史AV调查。

## 本轮实际变更

在原两份ContentDraft中各补入一个完整原危险区。A保留`prologue/1440614194/danger-9159914072777334422`，B保留`prologue/548144460/danger-9159914072777334422`。这两条原危险带的完整横向范围位于相应源地形下方，尽管不在镜头触发框内，仍属于此次明确审查的内容，未按视口裁掉。复制的是完整原根，未重建碰撞形状；StableId、伤害10000、team2、layers=-1、interval=.5及其他payload字段、世界变换、Box尺寸/offset/trigger保持。Shape引用指向同一候选根，无跨场景Component引用。复制映射见[实际回执](evidence/stage2-camera-rooms-r2-20261028/adjacent-drafts-metadata.json)。

| 小关草稿 | roomId | 描述资产GUID | 内容场景GUID |
| --- | --- | --- | --- |
| [PrologueA_RoomDraft.asset](../../.utmp/level-cleanup-approved-20261110-195753/before/Assets/Game/Development/Windward/LevelAuthoring/CameraRoomPreflight20261028/PrologueA_RoomDraft.asset) | `wwr-prologue-e918f1e550fd598f` | `3b62e3c66be85b947aa71f3a71bff4a5` | `5fd47b09db5d9254cb54a0d8e1081fef` |
| [PrologueB_RoomDraft.asset](../../.utmp/level-cleanup-approved-20261110-195753/before/Assets/Game/Development/Windward/LevelAuthoring/CameraRoomPreflight20261028/PrologueB_RoomDraft.asset) | `wwr-prologue-80db955d83d136f9` | `df9daec72ad9a3f4ba57bb7dab3e9639` | `19f721aa3fd11e24eae4958226f3b66a` |

内容路径仍为同目录的`PrologueA_ContentDraft.unity`、`PrologueB_ContentDraft.unity`，没有换GUID。A当前12个根，B16个根；各含10个Tilemap、原秘密墙Prefab、原检查点、一个完整危险区，B另有原生成支撑体。20个地图与首轮制作前的指纹全部一致，见[增量后地图检查](evidence/stage2-camera-rooms-r2-20261028/maps-after-hazard-addition.json)。仍缺正式宿主/镜头绑定等接线，不能直接按Play验收。

新增[WindwardCameraRoomDraft.cs](../../Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardCameraRoomDraft.cs)，只位于Editor目录。它保存Windward产品的来源身份、源SceneAsset、内容SceneAsset、完整保留根清单、边界/共享归属审查、逐小关动作与失败代价依据、指向另一个草稿的原路线观察。没有运行时加载器、流送模块、第二套地图同步器或新游戏注册入口，也没有修改原WindwardLevel/存档schema。ScriptableObject是制作阶段描述，尚不是可运行小关或章节编排的正式数据。

Inspector显示尚未通过试玩的提示，锁定来源身份字段，允许维护内容引用、审查和挑战文字；校验来源镜头与预留roomId的对应及重复/缺失字段。A→B和B→A明确标记为首轮原整关观察，不冒充独立场景连接验证。没有难度等级字段，没有自动评级。

## 实际验证

- 已按适用`ember-level-add-mechanism`技能核对执行闸门（为空）、原组件、身份和完整Collider。这里是既有非Prefab危险根的内容转移，不是新机关或素材目录新增，不把它称作W18整套新增/更新重测。
- 描述资产保存、强制重导入，内容场景关闭/重开后，实际根清单与描述一致，检查点ID及危险区ID保持，描述校验0条错误。
- 实际将A描述移动到临时路径再移回：描述GUID、roomId及B指向A的引用保持；更新来源时尝试换ID被拒绝。最终A描述内容与移动前相同、B资产字节不变。详见[重导入/移动检查](evidence/stage2-camera-rooms-r2-20261028/descriptor-reopen-move-check.json)。这是资产身份验证，不能代替X插入或运行路线验证。
- 两次描述实现批次主动经MCP请求编译，取得新类型/程序集MVID和完成事件，之后才生成与验证描述资源。增加Inspector后的最终编译与状态另记本轮`compiled-inspector-final.json`。每次实际编译后读取Console；没有用刷新成功或一次idle代替完成。

## E05-R1根对象与引用审计增量

从实际三关重新读取668个根对象，GlobalObjectId全部唯一：序章61、森林443、山顶164。逐根保留源Scene/GUID、世界变换、组件、Prefab、碰撞范围和显式序列化引用。原始[根清单](evidence/stage2-camera-rooms-r2-20261028/live-root-inventory.json)、[归属审查](evidence/stage2-camera-rooms-r2-20261028/root-ownership-review.json)、[汇总](evidence/stage2-camera-rooms-r2-20261028/root-ownership-summary.json)均是审计结果，不是第二份权威地图。

| 审查类别 | 根数 | 实际意义 |
| --- | --- | --- |
| 共享宿主角色已声明 | 28 | 玩家、Scope、镜头/表现根、区域及出口等；不在每个小关中复制 |
| 原地图/秘密墙/生成支撑的来源分组建议 | 447 | 保留完整根，跨镜头接触不自动切格子；不是最终归属签收 |
| 原命名空间建议 | 32 | 来源可追溯，玩法归属仍须核对 |
| 旧目录空间归属待核 | 85 | 不把旧nearest/overlap结果自动采用成独立场景所有权 |
| A/B已审查并补入的完整危险根 | 2 | 本轮已实际实施 |
| 森林源根Grid共享建议 | 1 | 保留单独来源，未硬塞某个镜头小关 |
| 无权威依据的未定根 | 73 | 明确保留，不自动按最近镜头分配或复制 |

在上述建议归属下发现[11条宿主→载具引用](evidence/stage2-camera-rooms-r2-20261028/cross-owner-bindings-review.json)：森林5条、山顶6条，均来自WindwardLife的`_carriers`。这是比首轮315条宿主/未定引用更具体的根到根审计；11不是所有潜在空间跨边界依赖的总数。还没有全路线、载具行程、支路/回环或死亡/保存继续的组合证据，R1仍部分完成，最终小关数量不锁定。

## 组合缺口的进一步核对

实际公开契约仍未找到可直接完成本目标的正式模板接线，新增事实已写回[组合缺口文档](../design/editor/framework-camera-room-composition-gap-20261028.md)：

1. Scene文档明确静默Additive不代表流程准备/提交；该API缺场景时会记录错误后返回，不能以await返回当成功。
2. PlayerHitScene为internal，构造时只遍历指定Scene根对象收集EntityContactTrap/EntityHitActor。PlayerModule以玩家所在scene构造，没有公开的外部内容Scene命中注册方法。**危险区移入独立内容场景后，Unity物理可见不等于它已进入玩家正式命中结算。** 这是源码/API证据，本轮没有伪造一条运行失败测试。
3. WorldResetScope确有同场景检查，但三关目前其参与者数组均为空；不能拿这一条声称原载具已经实际失败。载具跨内容引用的真实绑定点是前述11条_carriers，需要正式准备、恢复及卸载契约。

不通过移动运行对象到宿主来绕开检查，不直接启动独立参与者，不复制命中/流送/场景同步系统到项目。本轮没有修改Player/Entity/SceneFlow模板业务以放宽规则，也不据继续推进的指令自动升级。

## 当前状态与下一步

| 项目 | 最新实际状态 |
| --- | --- |
| E05-R1 | 源映射进一步到668根及具体引用，A/B两个危险区归属实施；完整可玩边界与路线仍未闭合 |
| E05-R2 | 两份内容草稿更完整，已有两份可维护描述和资产身份验证；正式单关/相邻组合样板仍未通过 |
| E05-R3 / W19全覆盖 | 未开始，继续等待正式样板 |
| E05-R4 / W20 | A/B挑战依据已进描述；等级刻度、评级、X及A→X→B未实施 |
| W21 | 独立组合、连续机制、死亡/检查点继续/隔离保存仍未验证；不扩大原整关A↔B证据 |

人工复核：在Project中选A/B的RoomDraft资产，可见锁定的稳定身份、源场景/内容引用、逐小关依据和原连接观察；打开对应ContentDraft核对完整危险区与原Tilemap。**仍不是人工Play交接入口。** 需要先得到宿主/内容加载和命中收集等正式接线，再完成R2；不进入E06/W12或新玩法。

保护基线与候选原字节备份位于`.utmp/stage2-camera-rooms-r2-20261028/`。8340起始文件中8338项字节保持，预期差异仅A/B内容场景；新增资产/脚本共6份（含meta）。两份项目字体相对本轮开始未再变化，34份包字体源仍与迁移后基线一致；见[保护结果](evidence/stage2-camera-rooms-r2-20261028/protected-final.json)、[包字体比较](evidence/stage2-camera-rooms-r2-20261028/package-font-comparison.json)。首轮两项目字体变化及历史失败不抹去。

本轮最终保持原B02Candidate、非Play、无脏场景/活动Trial；最新编译、Console和现场回执在本轮新证据目录。未覆盖旧证据、未产生新构建或修改真实进度。
