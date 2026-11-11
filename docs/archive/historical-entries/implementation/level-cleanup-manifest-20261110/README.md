> **文档角色校正 · 2026-11-11**：已执行的旧地图清理提案。9,274份旧资产及对应meta已删，共享依赖和Approach入口已处理；旧路径和断配状态仅作前态。 [对应后续记录](../../../../implementation/level-cleanup-execution-20261110/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

> **清理已执行（2026-11-10）：** [最终执行、验证与回退记录](../../../../implementation/level-cleanup-execution-20261110/README.md)。已按批准清单删除旧资产与缓存；当前32房及Approach保留，Approach独立查看入口已修复并实启验证。本文是清理前历史快照，不再重复执行旧清单。

# 32房＋保留Approach：完整删除提案 · 2026-11-10

**本轮只保存清单与接续记录，没有删除、移动、重命名或修改Unity资产，也没有改代码、正式路线或启动Play。全部操作等待确认。** 当前工作区是依据，早期“Legacy仍正式”“FW只候选”的记录已由[资源迁移和32房采用](../../../../implementation/art-relocation-and-route-20261110/README.md)替代；本提案取代迁移前的旧路径删除清单，不能把两份清单叠加执行。

当前内容只保留序章4＋森林18＋山顶10＝正式32房，以及不在活动图的FallingMantisApproach，共33份唯一RoomDefinition/实际内容Scene。保留Mountain33房参考索引、97图和来源记录；不是再保留一套Legacy可玩地图。旧地图删除前保全原件/证据回退包，包放Assets外。

|版本/内容|当前身份|处理|
|---|---|---|
|ConnectionClosure序章/森林/山顶的实际Room与Scene|当前正式32房；VeryClose真实Scene仍为ReturnSeamR2|保留、唯一编辑源；正式绑定不动|
|FallingMantisApproach|额外保留第33份资产，不接正式路线|保留Scene/Room/证据；独立查看入口有断配，先修复方案后才能交付可用入口|
|SummitFwCandidate的10份Room及Graph|与现用房间全部业务字段等价的重复引用层|先重绑10份保留Trial.graph，再删重复11资产|
|当前FW分支/严格检查/Review配置|使用同一批33房的检查入口，未复制地图|保留必要入口及其Config/Profile；不能当作正式通关结论|
|旧Legacy三章、历代候选/诊断布局、旧预览Scene|退出当前内容白名单|逐文件列删；先解除工具并保全证据|
|旧目录里的能力/角色/保护Graph/机关/Tile|仍被当前房间/画笔使用的共享依赖|保留；单列迁出方案，不能随父目录删|
|Mountain参考图/来源、设计/采用JSON、网页工作台源码/冻结数据、测试证据|来源与采用/失败成功依据|保留；不是可再生成缓存|
|构建dist、Python/TS缓存|可再生成产物|具体文件另表，确认后且无服务占用再清|

核查了17,472个导入资产、6,702份地图业务配置。地图/相关美术审计范围14,584个资产；保留5,310个支持资产，候选删除**9,274个资产＋同数.meta**，约188.18 MiB。其中旧Scene263、旧Room158、旧Graph27、Level2015、Trial1997、PlayerConfig2064；其余为专属美术/旧预览等，含2个需编译验证的历史观察器脚本。目录名和日期未作为有效版本判据。

另列299个确切缓存/构建输出文件，约1351.35 MiB；与Unity资产数量分开，未把`.utmp`原件/备份混进清理。全部只提案，不表示这些文件已可立即删除。

## 从哪里进入

编辑：当前三张Graph的节点→真实ContentScene；[33房路径/GUID/稳定身份表](../../../../implementation/level-cleanup-manifest-20261110/retained-33-rooms.csv)和[可读表](../../../../implementation/level-cleanup-manifest-20261110/retained-33-rooms.md)为唯一房间白名单。不要从旧Scene文件名猜当前版本。

正式运行：FrameworkScene→主菜单“重新开始”确认/当前存档“继续”→MenuCatalog.First→PrologueChapter→ForestChapter→SummitChapter。3章Graph路径、Host、Level、Trial、Config、39个启用Build场景都在[current-roots.json](../../../../implementation/level-cleanup-manifest-20261110/current-roots.json)。正式初始F/真实事件授W沿用上一轮已实现状态，不再变更。

隔离检查：使用retained-scope-assets.csv中保留的当前Trial/Review/严格测试配置，仍引用白名单33份内容。Approach现有Review的CreateEntry预检失败，见[精确引用方案](../../../../implementation/level-cleanup-manifest-20261110/reference-actions.md)，本轮未修复，不能把其Level链接当作已验证能运行。

先看[确认批次摘要](../../../../implementation/level-cleanup-manifest-20261110/approval-batches.md)，再按完整表核对。

## 具体确认材料

|文档/清单|内容|
|---|---|
|[逐套范围](../../../../implementation/level-cleanup-manifest-20261110/delete-suites.md)|每套资产/Scene/Room/Graph数量、仍需保留的邻居，不是整目录删除命令|
|[完整删除CSV](../../../../implementation/level-cleanup-manifest-20261110/delete-assets.csv)|每个路径、meta、GUID、SHA、大小、类型、批次、保留入链、工具/来源引用编号、阻塞和理由|
|[完整执行前数据](../../../../implementation/level-cleanup-manifest-20261110/delete-assets.json.gz)|与CSV同集合；保留全部原始入链、配对meta及指纹，9,274项逐一可核对|
|[共享依赖与迁出](../../../../implementation/level-cleanup-manifest-20261110/shared-dependencies.md)|保留用途、仍有依赖的旧目录、222项共享资源逐文件source→target提案|
|[精确引用变更](../../../../implementation/level-cleanup-manifest-20261110/reference-actions.md)|10份Trial.graph重绑＋Approach独立查看图修复；未实施|
|[旧工具逐文件动作](../../../../implementation/level-cleanup-manifest-20261110/old-tools.md)|109个文件、210条路径线索、菜单、当前共用API与旧入口拆分、静态类型调用方|
|[缓存/构建输出](../../../../implementation/level-cleanup-manifest-20261110/temporary-output-candidates.csv)|299个确切路径及新SHA；dist需先核服务|
|[保留/归档/待确认及回退](../../../../implementation/level-cleanup-manifest-20261110/holds-and-rollback.md)|范围外场景、来源证据保护、执行先后顺序、审批与回退细节|
|[验证结果](../../../../implementation/level-cleanup-manifest-20261110/verification-results.json)|17,472资产及meta前后指纹、GUID、白名单、虚拟引用闭包；不冒充实际删除验证|

保留支持入口比33个文件多：每房Scene还需要Room/Tile/Prefab，Level/Trial/PlayerConfig可有正式与当前隔离配置；它们不等于额外旧内容地图。项目另有47张通用/第三方/基础流程Scene，见[范围说明](../../../../implementation/level-cleanup-manifest-20261110/non-windward-scenes.csv)，没有混进当前33房或默认为旧Windward关卡。

## 本轮验证与尚未执行

通过Unity MCP只读导出GUID/直接依赖/加载后的序列化字段，补充动态场景字符串、菜单/Route/Graph节点/工作台登记根；按全部业务字段证明重复资产等价，再在内存计算未来引用闭包。实际保留资产到候选集合仍有10个引用，需要先重绑；虚拟重绑后无删除项、无额外Room或内容Scene。没有改GUID、拆meta或通过Build Settings单独判断资源无用。

17,472份资产及meta前后SHA一致，缺失0、资产GUID重复0，33房白名单与候选交集0。222项拟迁出目标无现有冲突、无重复；并未移动。纯报告不需要编译，本轮未请求编译/试玩。正式删除后仍需按包规范执行导入、编译、缺失引用、显示/必要碰撞检查，不能用本轮只读核查代替。

玩法状态沿用：FlyingMantis/TravelWithMantis不可通过并暂缓，JumpMushroom留用户自测；不代签32房全通，不重放已执行位移。Travel/Crossroad和Between专用配对等布局/连接保护不变。旧历史33/33输入与65/66方向不是全部地图已验收。

接续从本页→reference-actions→shared-dependencies→old-tools→delete-assets按指纹重新核对。用户确认前所有迁移、引用改动、旧工具改动、删除及批量归档均未执行。

本轮详细验证、文档审计与接续约束见[verification.md](../../../../implementation/level-cleanup-manifest-20261110/verification.md)。文档严格审计前后2,445项既有问题，新增0；原始大表无损gzip保存，JSON小文件指向对应.gz并带校验。
