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

非暂缓范围的已记录待办还包括Falling/Between贴纸实际收集保存回归、BrokenRoad隐藏墙证据补齐；FollowCloud辅助走法、编辑器性能问题单列。Travel贴纸1/11随房间暂缓。这些只是剩余事项导航，不是启动测试或扩大授权的指令，详细条件仍读原记录。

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
