> **框架与模板升级 · 2026-11-23**：已采用 Ember 0.28.1 / platformer-2d 0.14.1，完成全量部署后的本地业务恢复，保留 GPU Resident Drawer 禁用修复。主动编译及域重载完成、编译错误 0，Loading 定向 PlayMode 测试 6/6 通过，主要 EUI 绑定与字体引用有效。原有弃用警告、历史外部引用和玩法验收边界保留；[升级、保护范围及验证回执](ember-upgrade-20261123.md)。

> **切房优化与试玩包 · 2026-11-16**：地形构建预烘焙、交互期间低预算异步加载、编辑预览与Play隔离、贴纸同帧写入保护已采用。36场景14,306格显示／碰撞等价；同版本独立Player局部对照 C→B Awake约3.36→0.33ms、Preloading约3.61→2.40ms，60帧条件两方向均无超过20ms的采样帧。Windows全屏测试包 Trial33-20261116-01 最终构建0错误／0警告，原生3840×2160进入与退出正常；框架日志文件占用报错与Profiler开关警告保留。编辑器原规则启用额外开销、全图／长期尖峰范围未签收。[结果、证据及范围](transition-loading-20261116/README.md)。

> **后续关卡同类问题 · 2026-11-16**：按用户追加授权扫描全部33份内容场景；修正5关13处超出可见地形的旧碰撞框，另5关5个默认点和3个匹配恢复点，共涉及10关。保存后全33场景480个旧合并框精确覆盖检查无剩余超出，9组真实恢复／落地检查通过，WallAndJump 局部真实输入行走通过；6个正常悬空恢复点保留。资源与本地编辑器数据同步、临时试玩还原、FrameworkScene 编辑模式干净、Console零错误／警告。[实施、证据与范围](later-room-defects-20261116/README.md)。未追加 C# 修改或全路线通关签收，切镜加载尖峰及历史路线暂缓状态保留。

> **九图问题修复 · 2026-11-15 最终续验**：限帧设置及局部几何/接触修复已写入；C# 主动编译完成、10 项定向测试通过。补完 BrokenRoad 三组花格/单向平台接触、上层安全恢复点 (18.5,4.41)、A 旧残片运行查询与 A→B、B↔C（含全新启动回程）、森林接口往返。约定短切镜与 Profiler 已完成，主循环仍有约 71ms 场景激活帧、其中 Tilemap 启用约 43ms，不能宣布性能尖峰消除。临时配置与试玩/输入/Profiler 已还原，FrameworkScene 编辑模式干净、Console 零错误/警告；[最终结果及范围](screenshot-issues-20261115/final/README.md)。不扩展为全图或构建性能验收。

> **三章后处理与增强泛光已收束截断 · 2026-11-14**：方案 A、三套正式增强 Profile、背景开启和三章新截图已交付，72 项定向检查通过。用户明确本项可以收束，不再追加校准、截图或测试，不再保留视觉待签收阻断；[最终数值、截图与收束边界](post-processing-replication-20261114/calibration-v2/README.md)。山顶左下/底部美术覆盖缺口保留为独立已知问题，未修复且不作为本项继续开展的条件；不代表老 Gamma 严格等价或全图验收。隔离试玩已结束，回到 FrameworkScene 编辑模式。首次移植及历史检查见[实施回执](post-processing-replication-20261114/README.md)。

> **全能力临时试玩规则 · 2026-11-13**：按用户要求，当前入口统一开放全部已装配能力，二段跳禁用；不再受原房间能力白名单与训练牌事件限制。源Profile/事件/地图保留。桌面`Trial33-20261113-02`已交付，33入口定向检查、第二关资格短运行及Windows构建通过（0错误/0警告），完整玩法由用户测试，不代表渐进解锁或全图通关验收。[修改、验证与回退边界](trial33-all-abilities-20261113/README.md)。

> **编辑器持续低帧率已收束 · 2026-11-13**：用户要求按现有证据结束本问题。Windward已采用Ember 0.25.5；身份／扩展重复解析与标题周期同步Git查询两处热点已完成消费验证，标题最大约0.59ms，旧149—171ms长任务未再复现。第四项焦点切换、偶发GUI／Profiler尾帧及GPU／长期／全图覆盖限制保留，不再作为本问题的剩余必测或阻断项；有新实际反馈再单独处理。[收束决定与完整回执](../design/planning/editor-performance-20261113/post-title-upgrade/README.md#收束决定2026-11-13)。最后验证为FrameworkScene编辑模式、无内容残留、Profiler恢复、Console无错误／警告；未改玩法或执行P2候选。

> **蓝图定位与一跳加载已验收收束 · 2026-11-13**：用户确认本功能验收完成。正式三章已采用蓝图约束定位与冻结一跳加载；32房/32边及源内容保持，定向自动验证、隔离保存恢复和序章人工验收通过，现场已释放。森林/山顶补充人工覆盖、退出警告等后续问题按用户决定暂缓，出现问题再单独修复，不再作为本功能阻断或待办。此结论不扩大为全部玩法或全路线通关；[最终回执与边界](blueprint-room-placement-20261113/README.md)。

> **透明安全墙本地采用 · 2026-11-11**：PrologueA左侧18格、MoveWithCloud左侧24格已完成设计JSON、现行妙搭编辑器及Unity采用闭环；只补无出口且无有效实体的侧边缺口，未新增上下或右侧墙。短验证、明确类型/坐标、备份及线上尚未发布状态见[实施接续记录](transparent-safety-wall-20261111/implementation.md)。

> **收尾已执行 · 2026-11-11**：[执行回执](local-closeout-execution-20261111/README.md)记录20份正文归档、C1两份缓存及19个空目录清理；历史地址按需要保留短导航，完整正文从[归档索引](../archive/README.md)进入。旧网页源码及Git已归档至docs/archive/web-sources，当前公共启动器位于妙搭工程；以下旧批次pending、路径状态和state文件按当时时点读取。

> **后续文档整理 · 2026-11-11**：当前操作及几何/接口版本区分见[规范入口](./current-workflows.md)；S阶段与stage2的历史结论、仍需保留事项见[阶段对账](./stage-history-and-open-items.md)；[第二批回执](./document-stage-cleanup-20261111/README.md)。

# 当前状态与未完成事项

核对日期：2026-11-11。依据已经完成的执行回执和稳定身份清单汇总，不是本轮重新试玩的结果。后续用户决定与追加证据优先；历史文档中的版本、资格、通过率和pending必须结合发生时点读取。

## 当前内容和入口

|对象|当前事实|权威记录|
|---|---|---|
|正式地图|序章4房、森林18房、山顶10房，共32房|[目录迁移执行](development-layout-execution-20261110/README.md)、[当前路径/GUID](development-layout-execution-20261110/current-roots.json)|
|FallingMantisApproach|额外保留第33份Room/Scene，不进入正式活动图；独立效果查看入口已修复|[清理执行](level-cleanup-execution-20261110/README.md)、[独立查看及迁移验证](development-layout-execution-20261110/formal-review-lookup-verification.json)|
|正式运行|FrameworkScene→主菜单→现行三章；原Legacy和隔离FW候选不能作为当前正式路线并列入口|[正式采用与资源迁移](art-relocation-and-route-20261110/README.md)、[现行入口](development-layout-execution-20261110/README.md)|
|关卡编辑源|Assets/Game/Levels/Windward；三章Graph仍引用原Room和内容Scene|[文件夹地图](project-folder-map-20261111/README.md)|
|效果/隔离检查|Assets/Game/Development/Windward/Reviews下Visual、Passability；与当前内容共用Scene，资格不混同正式流程|[目录归类回执](development-layout-execution-20261110/README.md)|
|素材|GameResource/Windward的Terrain、ArtAtlases、Art、Tiles、Shared等；冻结JSON保持，旧路径兼容读取|[迁移与兼容读取](development-layout-execution-20261110/README.md)|
|来源参考|MountainRooms内97图与完整来源记录；Migration/Mountain保留迁移来源|[参考浏览页](../../Assets/Game/References/Windward/MountainRooms/index.html)|

森林主图仍为18房、20条连接。Travel/Crossroad、Between E口使用已确认专用配对；B口不重放位移。Falling、Between已恢复1×1，Travel下移1、Falling右移42、Between上移4已经实施，不能按旧提案重复执行。

## 当前验收边界

- FlyingMantis、TravelWithMantis：当前版本**不可通过，暂缓处理**，退出主动试玩/修补队列；保留布局、局部成功和全部失败原件。[用户决定与精确范围](evidence/passability-20261107/two-room-deferred-closeout-20261110.md)
- JumpMushroom：删板后的双向通行及相关回归留给用户自测，不代签通过。
- Rest、PlatformlessJump、WindAboveMantis本轮主路线及列出的六条连接十二方向已有通过记录；不因早期失败重新列为未过。[最新剩余验证盘点](evidence/passability-20261107/remaining-verification-20261110.md)
- 最终正式起点到结局的连续闭环仍未签收；历史“33/33输入覆盖”“65/66方向通过”不能作为当前全部地图通过结论。

非暂缓范围的已记录待办还包括Falling/Between贴纸实际收集保存回归、BrokenRoad隐藏墙证据补齐；FollowCloud辅助走法单列。编辑器持续低帧率问题已按2026-11-13收束决定移出待办，见本页顶部记录。Travel贴纸1/11随房间暂缓。这些只是剩余事项导航，不是启动测试或扩大授权的指令，详细条件仍读原记录。

## 文件整理已完成的范围

|事项|完成内容|回退/验证入口|
|---|---|---|
|旧地图与专属资源清理|9,274个旧Unity资产及对应meta、299个已批准缓存文件已删；共享依赖保留|[地图清理执行](level-cleanup-execution-20261110/README.md)|
|构建与网页产物|37个历史构建已无损去重归档并逐包实际还原验证；清理184,329个展开构建/依赖/dist/日志副本|[构建与网页清理](build-web-cleanup-execution-20261110/README.md)|
|Development归类|18个目录、5,089份资产保GUID迁移；9份编辑器源码及163个场景路径字段按批准范围处理|[目录迁移执行](development-layout-execution-20261110/README.md)|
|空目录|48项核查，28个目录及meta已删，20个Odin/EUI/创建器目录保留|[空目录执行](empty-folder-cleanup-20261111/README.md)|
|仍需独立审查|351条原有未登记catalog路径；未借目录整理生成/删除资源|[具体路径](development-layout-execution-20261110/preexisting-unregistered-catalog.csv)|

本轮文档整理没有改玩法或资产，也没有启动Unity操作、编译、Play、恢复旧档、构建、安装依赖或发布。以前的Unity现场只属于以前的观察；后续操作前重新查询，不把旧“正在Play/等待重连”当当前现场。

## 文档使用次序

1. 根AGENTS.md、当前用户指令及实际包内适用规则。
2. 本页和[实施索引](README.md)，找到本次任务对应的最新执行记录。
3. 涉及的设计规则、当前源码/资产与实际采用记录。
4. 需要查来源、失败原因或旧版本时再读历史索引和证据，不能按旧生成器或删除白名单重新执行。

[设计规划](../design/README.md)仍保存需求和待定项；[设计侧实施任务](../design/implementation/README.md)保留阶段约束，不代表其旧版状态摘要是当前实际实现。正式规范入口与历史方案分别使用，文档整理不改变执行授权。
