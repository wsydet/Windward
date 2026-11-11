> **收尾已执行 · 2026-11-11**：[执行回执](local-closeout-execution-20261111/README.md)记录20份正文归档、C1两份缓存及19个空目录清理；历史地址按需要保留短导航，完整正文从[归档索引](../archive/README.md)进入。旧网页源码及Git已归档至docs/archive/web-sources，当前公共启动器位于妙搭工程；以下旧批次pending、路径状态和state文件按当时时点读取。

> **用户最新维护决定 · 2026-11-11**：只维护[飞书妙搭公共网页及其源码](web-maintenance-scope.md)。旧Sites/几何网页停止维护，按收尾清单处理依赖和归档；不恢复8794服务、不据历史记录重新发布旧站。

# 当前操作与规范入口

核对：2026-11-11。本页整理现有入口与版本关系，不新增制作、运行测试或发布授权。工程内容及验收状态见[当前状态](current-state.md)；先读根[AGENTS](../../AGENTS.md)，涉及Unity时完整读取它指向的实际包内验证规范。

## 按任务选择入口

|任务|先读与实际入口|适用边界|
|---|---|---|
|编辑现有关卡|[目录迁移及入口](development-layout-execution-20261110/README.md)、[当前路径/GUID](development-layout-execution-20261110/current-roots.json)；Unity菜单 `Windward/Level Authoring/二维小关编排`，选择现行三章Graph|编辑源在Assets/Game/Levels/Windward；旧阶段候选路径不能作为默认编辑源|
|查看房间效果|同一迁移记录中的Reviews/Visual；Approach有独立Review Level|效果查看复用当前Scene，authoringReview不授予正式路线或通关资格；不要恢复旧108/192/198套预设|
|正式运行|FrameworkScene→主菜单→ThreeThemeRoute|正式32房，Approach独立保留；本轮未启动Play，运行前重新核对现场|
|通行或邻房诊断|Reviews/Passability及[当前待验边界](current-state.md)|Flying/Travel暂缓，Jump留用户自测；不按旧S7成功或旧全图通过率代签|
|新增/规范化小关|[windward-create-room](../../.agents/skills/windward-create-room/SKILL.md)、[产品规范](../design/editor/windward-room-puzzle-authoring-spec.md)、[能力及制作计划](level-ability-progression-handoff-20261030.md)|必须先查实际模块guard和API；本页未调用创建器、迁移或写回资产。旧计划中的“正式采用尚未实施”须结合后续采用记录读取|
|关卡网页维护|[妙搭迁移及发布闭环](miaoda-migration-20261103.md)，源码docs/Tools/RoomTerrainLabMiaoda；[现有启动器](../Tools/RoomTerrainLabMiaoda/Start-Lab.cmd)|启动器指向当时交付的妙搭地址；本轮仅核对本地文件，未确认线上实时状态，也未登录、安装、构建或发布|
|历史构建/网页产物复现|[构建档案及恢复说明](build-web-cleanup-execution-20261110/README.md)|Builds原展开副本、两套node_modules、旧站dist已清理；复现先核对档案和版本，不能直接重跑旧命令或用新源码冒充旧包|

## 几何、接口与版本不能混为一谈

- 房间整数外框采用[整数网格v6](integer-grid-v6-20261102.md)：步长42×24，外框42W×24H，核心(42W−2)×(24H−3)。镜头42×23.625只用于取景。旧v5的0.375保护区重叠不作为新默认。
- 当前[WindwardRoomPuzzleStandard源码](../../Assets/Game/Module/WindwardFlow/WindwardRoomPuzzleStandard.cs)的默认Version为7。v7继续使用整数外框；顶底每模块5个8格槽，实际单口在槽内两端各收2格，即4格开口；连续宽口按总跨度两端收口，左右槽仍为7格。v6说明的槽位尺寸不应被当作所有现有口的实际净开口。
- 实际端口按自身geometryVersion／房间继承版本计算；源码还支持RetainedOpeningVersion=-1及专用Opening范围。不能因为当前默认为7就批量重解释或迁移既有接口。
- Travel/Crossroad和Between E口的专用配对以[已实施记录](evidence/passability-20261107/special-pair-implementation-20261110/implementation.md)为准；B口位置、Falling/Between的1×1、Travel下移1/Falling右移42/Between上移4均不重放。
- 产品规范包含历次v3/v4/v5/v6和后续专用配对记录，遇到历史“当前制作规则”先看版本与后续追加。本文只消除入口歧义，不修改任何布局、碰撞、连接或规则资产。

## 源码核对与限制

已静态核对[编排菜单](../../Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs)、[制作编排及guard](../../Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProduction.cs)、[资源路径兼容读取](../../Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAuthoringAssets.cs)。历史AuthoringAssets.Root仍是保留的制作根，不是把所有现行地图移回该目录的指令。

源码存在、静态路径和历史执行回执分别是不同证据。本页不宣称本轮已加载这些程序集、调用guard、编译、运行或验收。旧文档的版本号、MVID、Play状态、存档和重连次数只属于原时点；现在的编译/恢复规则只取AGENTS指向的当前包内正式规范。
