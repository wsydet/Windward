# 阶段历史与剩余事项对账

核对：2026-11-11。用于接续时判断旧pending是否仍有效；不是新运行队列或阶段3开工授权。[当前状态](current-state.md)、最新用户决定与追加证据优先。[170份阶段文档清单](document-stage-cleanup-20261111/stage-document-catalog.csv)区分本批重点正文复核与仅目录/引用核查；不是170份均过期或均已完成业务复验。

## 旧阶段的已关闭事项

|旧描述|后续依据|现在如何使用|
|---|---|---|
|编辑器进入关卡后持续低帧率|[2026-11-13收束决定](../design/planning/editor-performance-20261113/post-title-upgrade/README.md#收束决定2026-11-13)：两批框架修复已接入Ember 0.25.5并完成有限消费复测|本问题已收束；焦点、GUI／Profiler尾帧与长期覆盖限制保留为边界，不按历史pending重开补采或长测|
|S3机关表现/听感待人工|[S3/S4交接末尾用户确认](S3-manual-and-S4-handoff-20261022.md)|历史键盘范围已签收；不重开旧五房入口，不推导当前32房通过|
|S4死亡/Loading、S5尚未实施|[S4收束](../archive/stages/S4-final-and-S5-handoff-20261023.md)、[S5签收](../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)|保留已接受手感、死亡、保存、编辑及世界运行边界；旧“开始S5”不再作为任务|
|S5只读结尾旗面尚未编译/实现|[恢复后17项通过及收束](../archive/stages/S5-readonly-flag-view-20261024.md)|该交付缺口当时已闭合；前面的断线/请求用户手动编译是历史，不继续执行|
|S6保存失败、重试/取消、正常退出待人工|[S6收束](../archive/stages/S6-closeout-and-S7-handoff-20261024.md)|当时键盘/编辑器范围已收束；不当作当前Windows全分支通过|
|S7 Flying→Lonely及全部旧原路线|[S7收束](../archive/stages/S7-closeout-and-S8-handoff-20261026.md)|属于旧原图分段物理路线/转场/结尾组合证据，非当前房内路线签收；当前Flying/Travel按11月10日用户决定暂缓|
|S8没有可用构建|[S8有限收束](../archive/stages/S8-delta-closeout-20261026.md)、[构建档案](build-web-cleanup-execution-20261110/build-archive-index.md)|当时07包有限增量完成；旧展开exe已归档，不是最新32房运行包，也没有完整A01—A19签收|
|阶段2 B01/B02/B03仍阻断|[0.24.3接续](../archive/stages/stage2-0243-handoff-20261028.md)、[后续复验](../archive/stages/stage2-0243-followup-20261028.md)|B01、B02 Editor及B03 Player修复按各自后续证据保留，不用初轮表格重新列为未修复；不因此代签整个阶段|
|四字体迁移后不稳定、本地正常退出超时|[阶段2字体/退出收尾](../archive/stages/stage2-0243-followup-20261028.md)|迁移后的34文件保护及三次退出0有历史证据；迁移前源变更负例、UIA原生AV另保留|
|候选未正式采用、旧资源/目录待清理|[正式采用](art-relocation-and-route-20261110/README.md)、[地图删除执行](level-cleanup-execution-20261110/README.md)、[目录迁移执行](development-layout-execution-20261110/README.md)|32房已进入现行流程，Approach保留；旧候选与路线不能重建，已批准删除清单不能重复执行|

## 仍需保留，不能凭整理关闭

|事项|状态与来源|接续限制|
|---|---|---|
|FlyingMantis、TravelWithMantis完整挑战及Travel贴纸1/11|[两房暂缓](evidence/passability-20261107/two-room-deferred-closeout-20261110.md)：当前不可通过，暂缓|不继续走法或修补，保留局部成功和失败|
|JumpMushroom删板后双向与相关回归|同上及[剩余盘点](evidence/passability-20261107/remaining-verification-20261110.md)|用户自测，不代签|
|Falling贴纸9、Between贴纸8；BrokenRoad隐藏墙两态|剩余盘点：当前实际收集保存/继续及墙证据缺口|贴纸坐标核对不等于实收，缺墙关闭证据不等于已确认产品缺陷|
|最终正式起点到结局连续闭环|当前版本仍未签收|旧S7/S8、局部章际/结局成功不能相加成为新全流程通过|
|FollowCloud辅助走法|当前剩余盘点单列|辅助路线不升级为已过主线故障|
|历史UIA/无障碍原生0xC0000005|0.24.3 followup明确独立开放；本批没有新的独立销项证据|列历史问题待证据，不宣称0.25.1仍必现，也不把本地退出门闩修复当成原生AV修复|
|字体迁移安全、旧打包/生命周期契约反馈|阶段2收尾与S6/S8原文保留的未覆盖边界|迁移后稳定不抹掉迁移前负例；需专题核查现行包/源码后才能判定是否仍待修，不自动改包|
|手柄、完整A01—A19、分辨率/性能及异常时序全覆盖|S5/S6/S7/S8均明确范围限制|没有新签收；不是本轮待执行命令，旧长测授权不复用|
|评级刻度、逐关评级、X及A→X→B、D10、新玩法/E06/W12|[旧连接候选记录](../archive/stages/stage2-connection-closure-20261031.md)及设计侧规划|本批没有重新验证实现状态，保持规划待专题对账，不承诺全部仍未实现，更不自动开发|

## 不随归档丢失的规则

- 保留已确认移动惯性、跳跃/墙跳、旗跳和风公式；CameraCheck/Confiner不等于安全区，安全区停表但世界继续运行。
- 正式保存的提交、落盘、失败重试和历史完成事务分别取证；编辑器停止Play不等于Windows进程正常退出。旧空writer-lock基线不证明已填充旧档迁移。
- EUI沿用正式创建/绑定/生成，业务代码与生成绑定分工按适用规则；当前规则以实际Skill/源码为准。
- 输入覆盖、几何/引用预检、局部接口通过、效果查看、房内路线与最终连续流程不能相互替代；保留所有原失败和成功证据。
- 旧“下一阶段”“恢复现场”“请手动编译”和固定重连条款不构成当前指令。Unity操作前先读AGENTS及当前包规范，查真实Play/Trial/编译状态。

本页是保留事项的导航，不替代各原始记录的精确范围。物理归档尚未执行；本批已复核的候选与其入链见[候选清单](document-stage-cleanup-20261111/archive-candidates.csv)，其余阶段正文保留原位继续分批审查。
