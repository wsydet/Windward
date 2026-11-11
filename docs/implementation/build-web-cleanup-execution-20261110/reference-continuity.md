# 历史工具与文档的构建引用接续

原工具源码与历史测试证据保持原字节；本表登记清理后的使用条件，不重新运行历史脚本。构建包名保留独立身份，不能改指其他 exe。使用前先按[恢复说明](README.md)还原指定包到原 Builds/Windows64/<包名>；许多脚本还依赖上轮已归档的旧候选 Scene/Room，因此仅还原二进制不代表整套旧测试可直接重跑。

## 33 个代码/工具文件

|原工具|引用的历史构建|清理后处理|
|---|---|---|
|[Tools/Check-ForestBranchProtection.py](../../../Tools/Check-ForestBranchProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestCanopyProtection.py](../../../Tools/Check-ForestCanopyProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestForkAcceptanceProtection.py](../../../Tools/Check-ForestForkAcceptanceProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestHubProtection.py](../../../Tools/Check-ForestHubProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestJunctionProtection.py](../../../Tools/Check-ForestJunctionProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestRidgeAcceptanceProtection.py](../../../Tools/Check-ForestRidgeAcceptanceProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestRoutesProtection.py](../../../Tools/Check-ForestRoutesProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestStartupProtection.py](../../../Tools/Check-ForestStartupProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-ForestWestProtection.py](../../../Tools/Check-ForestWestProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-RoomCoverageProtection.py](../../../Tools/Check-RoomCoverageProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-RoomProductProtection.py](../../../Tools/Check-RoomProductProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-RoomRoutesProtection.py](../../../Tools/Check-RoomRoutesProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Check-Stage2CameraProtection.py](../../../Tools/Check-Stage2CameraProtection.py)|Stage2-0243-followup-20261028|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Finalize-AllThemeProgress.py](../../../Tools/Finalize-AllThemeProgress.py)|Stage2-AllThemes-R2-20261030|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Finalize-ForestHubDocs.py](../../../Tools/Finalize-ForestHubDocs.py)|Stage2-ForestHub-R2-20261029|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Finalize-ForestJunctionCurrentDocs.py](../../../Tools/Finalize-ForestJunctionCurrentDocs.py)|Stage2-ForestJunction-R1-20261029|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Prepare-ForestJunctionBuildTools.py](../../../Tools/Prepare-ForestJunctionBuildTools.py)|Stage2-ForestFork-R1-20261029, Stage2-ForestJunction-R1-20261029|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Prepare-RoomSizedPortsBuild.py](../../../Tools/Prepare-RoomSizedPortsBuild.py)|Stage2-ForestWest-R2-20261030, Stage2-RoomSizedPorts-R1-20261030|历史保护/文档生成/构建准备脚本：原路径字符串保留，执行前按原阶段核查依赖；不作为当前地图入口。|
|[Tools/Run-ForestBranchPlayer.py](../../../Tools/Run-ForestBranchPlayer.py)|Stage2-ForestBranch-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestCanopyPlayer.py](../../../Tools/Run-ForestCanopyPlayer.py)|Stage2-ForestCanopy-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestEntrancePlayer.py](../../../Tools/Run-ForestEntrancePlayer.py)|Stage2-ForestEntrance-20261028|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestForkPlayer.py](../../../Tools/Run-ForestForkPlayer.py)|Stage2-ForestFork-R1-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestJunctionPlayer.py](../../../Tools/Run-ForestJunctionPlayer.py)|Stage2-ForestJunction-R1-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestRidgePlayer.py](../../../Tools/Run-ForestRidgePlayer.py)|Stage2-ForestRidge-R2-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestRidgePlayerR3.py](../../../Tools/Run-ForestRidgePlayerR3.py)|Stage2-ForestRidge-R3-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestStartupPlayer.py](../../../Tools/Run-ForestStartupPlayer.py)|Stage2-ForestStartup-R2-20261029|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestWestPlayer.py](../../../Tools/Run-ForestWestPlayer.py)|Stage2-ForestWest-R1-20261030|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-ForestWestR2Player.py](../../../Tools/Run-ForestWestR2Player.py)|Stage2-ForestWest-R2-20261030|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-RoomCoveragePlayer.py](../../../Tools/Run-RoomCoveragePlayer.py)|Stage2-RoomCoverage-20261028-r2|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-RoomProductPlayer.py](../../../Tools/Run-RoomProductPlayer.py)|Stage2-RoomProduct-20261028-r2|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-RoomSizedPortsPlayer.py](../../../Tools/Run-RoomSizedPortsPlayer.py)|Stage2-RoomSizedPorts-R1-20261030|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Run-TravelUpperPlayer.py](../../../Tools/Run-TravelUpperPlayer.py)|Stage2-TravelUpper-R1-20261030|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|
|[Tools/Start-WindwardS8Prepared.ps1](../../../Tools/Start-WindwardS8Prepared.ps1)|S8-20261026-07-DeltaFixed|历史 Player 启动入口：先还原精确原包，保留隔离存档参数；未代为启动。|

## 文档中的版本提及

历史构建结果、失败和成功证据仍保留原义。下列提及不都代表当前硬依赖；逐行原记录见[原引用表](../build-web-cleanup-audit-20261110/build-reference-actions.csv)。唯一指向被删 exe 的 Markdown 目标已转到该包档案清单及还原说明。

|文档|所述版本|
|---|---|
|[docs/design/editor/framework-0243-consumer-followup-20261028.md](../../design/editor/framework-0243-consumer-followup-20261028.md)|Stage2-0243-20261028, Stage2-0243-20261028-r2, Stage2-0243-followup-20261028|
|[docs/design/editor/framework-level-authoring-request.md](../../design/editor/framework-level-authoring-request.md)|Stage2-0243-followup-20261028|
|[docs/design/editor/framework-terrain-player-cache-gap-20261028.md](../../design/editor/framework-terrain-player-cache-gap-20261028.md)|B02-0242|
|[docs/design/editor/windward-level-authoring-adaptation.md](../../design/editor/windward-level-authoring-adaptation.md)|Stage2-0243-followup-20261028|
|[docs/design/implementation/README.md](../../design/implementation/README.md)|Stage2-0243-followup-20261028|
|[docs/implementation/S8-build-font-framework-handoff-20261026.md](../S8-build-font-framework-handoff-20261026.md)|S8-20261026-01|
|[docs/implementation/S8-delta-closeout-20261026.md](../../archive/stages/S8-delta-closeout-20261026.md)|S8-20261026-07-DeltaFixed|
|[docs/implementation/b02-0242-20261028.md](../b02-0242-20261028.md)|B02-0242|
|[docs/implementation/e05-closeout-20261027.md](../e05-closeout-20261027.md)|E05-Closeout|
|[docs/implementation/level-authoring-20261027.md](../level-authoring-20261027.md)|E05-20261027-Final|
|[docs/implementation/level-object-resolution-0241-20261027.md](../level-object-resolution-0241-20261027.md)|E05-0241|
|[docs/implementation/stage2-0243-acceptance-20261028.md](../stage2-0243-acceptance-20261028.md)|Stage2-0243-20261028, Stage2-0243-20261028-r2, Stage2-0243-followup-20261028|
|[docs/implementation/stage2-0243-followup-20261028.md](../../archive/stages/stage2-0243-followup-20261028.md)|Stage2-0243-followup-20261028, Stage2-0243-followup-20261028-r2|
|[docs/implementation/stage2-0243-handoff-20261028.md](../../archive/stages/stage2-0243-handoff-20261028.md)|B02-0242, Stage2-0243-followup-20261028|
|[docs/implementation/stage2-all-theme-migration-20261030.md](../stage2-all-theme-migration-20261030.md)|Stage2-AllThemes-R2-20261030|
|[docs/implementation/stage2-camera-rooms-20261028.md](../stage2-camera-rooms-20261028.md)|Stage2-0243-followup-20261028|
|[docs/implementation/stage2-forest-branch-20261029.md](../stage2-forest-branch-20261029.md)|Stage2-ForestBranch-20261029|
|[docs/implementation/stage2-forest-canopy-20261029.md](../stage2-forest-canopy-20261029.md)|Stage2-ForestCanopy-20261029|
|[docs/implementation/stage2-forest-crown-20261030.md](../stage2-forest-crown-20261030.md)|Stage2-ForestCrown-R1-20261030|
|[docs/implementation/stage2-forest-entrance-20261028.md](../stage2-forest-entrance-20261028.md)|Stage2-ForestEntrance-20261028|
|[docs/implementation/stage2-forest-fork-20261029.md](../stage2-forest-fork-20261029.md)|Stage2-ForestFork-R1-20261029|
|[docs/implementation/stage2-forest-hub-20261029.md](../stage2-forest-hub-20261029.md)|Stage2-ForestHub-R1-20261029, Stage2-ForestHub-R2-20261029|
|[docs/implementation/stage2-forest-junction-20261029.md](../stage2-forest-junction-20261029.md)|Stage2-ForestJunction-R1-20261029, Stage2-ForestJunction-R2-20261030|
|[docs/implementation/stage2-forest-startup-20261029.md](../stage2-forest-startup-20261029.md)|Stage2-ForestStartup-R2-20261029|
|[docs/implementation/stage2-room-coverage-20261028.md](../stage2-room-coverage-20261028.md)|Stage2-RoomCoverage-20261028-r2|
|[docs/implementation/stage2-room-product-20261028.md](../stage2-room-product-20261028.md)|Stage2-RoomProduct-20261028-r2|
|[docs/implementation/stage2-room-sized-ports-20261030.md](../stage2-room-sized-ports-20261030.md)|Stage2-RoomSizedPorts-R1-20261030|
|[docs/implementation/stage2-travel-upper-20261030.md](../stage2-travel-upper-20261030.md)|Stage2-TravelUpper-R1-20261030|

## 网页工具

- 原 Sites 的 serve_lab.py 静态服务根为旧 dist；清理后若要复现旧站须先还原 RoomTerrainLab-dist。Start-Lab.cmd 的现行妙搭入口保持；未启停服务或修改计划任务。最终宿主只读查询没有发现该命名计划任务。
- 两套前端本地开发/构建需要 node_modules：可恢复本批 ZIP 原安装目录；本轮没有执行 npm ci/install、重建或发布。
- Miaoda 新日志由后续运行时再生成；需要读取本轮前原件时使用 log-originals。8 份历史日志均保留，.git/logs 原位保留。
- 云端/浏览器数据、冻结 JSON、环境配置与根锁文件保留。
