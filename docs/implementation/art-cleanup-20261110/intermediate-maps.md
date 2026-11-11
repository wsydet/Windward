# 中间地图按套系列出的阻塞清单

这些是最新采用版本之外的中间地图资产。当前共5091项均为conditional-not-ready，尚不能直接删除：保留了特定旧工具目录线索、提案外资产入链、网页引用等具体条件。目录线索只表示该旧工具需要复核，不等同每份资产都被代码直接加载。每份资产及meta的全路径、SHA、GUID、引用方在 [删除候选逐文件表](deletion-candidates.md) 与 [完整清单数据](delete-manifest.json)。本轮没有删除或修改这些工具。

| 套系（相对Windward开发目录） | 待退役资产数 | 其中Scene数 | 含meta MiB | 代码/目录线索示例 |
|---|---:|---:|---:|---|
| `LevelAuthoring/AllThemes20261030` | 3 | 3 | 1.40 | Tools/Stage2-AllThemeDeathGapSurvey.cs.txt |
| `LevelAuthoring/CameraRoomPreflight20261028` | 2 | 2 | 0.58 | Tools/Stage2-EditCameraDraft.cs.txt |
| `LevelAuthoring/ForestAbilityMigration20261031` | 18 | 0 | 0.02 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestMigrationAcceptance.cs |
| `LevelAuthoring/ForestBranch20261029` | 119 | 6 | 2.61 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestBranchBuilder.cs<br>Tools/Check-ForestRoutesProtection.py |
| `LevelAuthoring/ForestCanopy20261029` | 195 | 8 | 3.67 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestCanopyBuilder.cs |
| `LevelAuthoring/ForestCrown20261030` | 657 | 5 | 2.52 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestCrownBuilder.cs |
| `LevelAuthoring/ForestCrownOpenings20261030` | 655 | 4 | 1.57 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestOpeningBuilder.cs<br>Tools/Stage2-AllThemeBuildSetup.cs.txt<br>Tools/Stage2-AllThemeCoverage.py |
| `LevelAuthoring/ForestEntrance20261028` | 43 | 4 | 0.99 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestEntranceBuilder.cs |
| `LevelAuthoring/ForestFork20261029` | 347 | 12 | 5.68 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestForkBuilder.cs |
| `LevelAuthoring/ForestHub20261029` | 423 | 14 | 7.17 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestHubBuilder.cs |
| `LevelAuthoring/ForestJunction20261029` | 499 | 16 | 8.15 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestJunctionBuilder.cs |
| `LevelAuthoring/ForestRidge20261029` | 271 | 10 | 4.76 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestRidgeBuilder.cs |
| `LevelAuthoring/ForestTravelUpper20261030` | 583 | 4 | 2.07 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardTravelUpperBuilder.cs |
| `LevelAuthoring/ForestWest20261030` | 575 | 18 | 9.16 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestBuilder.cs |
| `LevelAuthoring/ForestWestPorts20261030` | 575 | 18 | 9.16 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSizedPortsCandidate.cs |
| `LevelAuthoring/RoomCoverage20261028` | 83 | 6 | 1.36 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomCoverageBuilder.cs<br>Tools/Check-RoomRoutesProtection.py<br>Tools/Stage2-AllThemeCoverage.py |
| `LevelAuthoring/RoomProduct20261028` | 43 | 4 | 0.74 | Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomSampleBuilder.cs |

不能整目录删除：同日期旧目录中可能有仍被现行关卡使用的Profile、Tile/素材和来源文件；这些保护项已从上述清单排除。表中套系目录不是递归删除目标，只能按逐文件清单审阅。

旧小关窗口还存在默认优先RoomCoverage的历史选择逻辑（WindwardRoomGraphWindow.OnEnable中的OrderByDescending），清理后必须核对工作台仍指向本轮保留的完整Graph路径；不以当前窗口显示名判断版本。正式菜单绑定不参与此次退役。
