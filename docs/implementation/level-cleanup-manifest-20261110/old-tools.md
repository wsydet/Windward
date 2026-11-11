# 旧工具逐文件处理方案

[逐行路径线索](tool-reference-actions.csv)含210项、109个文件：114项精确文件、72项目录前缀、24项宽泛根目录。宽泛枚举不是硬依赖。每项命中的完整删除资产路径见tool-reference-targets.json.gz；[逐文件动作及菜单](tool-file-actions.csv)列类名、菜单、行号。tool-type-callers.json.gz另列静态类型引用，执行前逐方法复查，不能直接删这109个文件。字符串拼接/反射等无法穷举，仍是执行前检查项。

当前共享API与现用画笔保留；旧生成、原图恢复、历史专项试玩入口停用或改只读归档。历史脚本保留来源，不保证删输入后还能无备份重放。停止旧入口不能改变当前正式路线、布局、机关或能力。

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeNormalizer.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：185
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemePreparation.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：34
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAuthoringAssets.cs

保留EnsureFolder/CreateLevel/ResolveResourcePath等当前共用API；现有Legacy隐式源已移除。旧Root枚举只作发现，并过滤33房/有效素材；不能删除整个类。新增共享迁移应走前缀转译或常量更新，冻结JSON不改。

- 路径所在行：22, 47, 120, 150, 171, 172
- 菜单：Windward/Level Authoring/Register Formal Scenes；Windward/Level Authoring/Install Project Materials

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestBranchBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：17, 44
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestCanopyBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 42, 43
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestCanopyWiring.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：90
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestCrownBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 79, 143
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestEntranceBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：17, 42
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestForkBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 43, 44, 191
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestHubBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 43, 44, 222
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestJunctionBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 43, 44, 175
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestMainRouteAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：24
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestMigrationAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：25
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestOpeningBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：14
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestRidgeBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 43, 44, 180
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 43, 44, 181
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardLevelAuthoringAdapter.cs

保留当前工作台与Discover；保留现存目录过滤，按当前Graph/Room GUID展示权威入口。移除旧地图快捷入口/恢复选项，不能把通用目录字面量当成所有旧资产的保留理由。

- 路径所在行：66
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardProgressionAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：22
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomCoverageBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：17, 51
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomSampleBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：17, 31
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomSceneGuides.cs

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：42
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSizedPortsCandidate.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardTravelUpperBuilder.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：18
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/Terrain/WindwardCanonicalArt.cs

现用新版图集入口，必须保留Catalog/Resolve/RegisterLibrary及图库；旧目录中仍登记的Tiles/Materials按保留清单留下。未登记旧Sprite候选删除不等于删除这个工具。

- 路径所在行：19
- 菜单：Windward/关卡/新版图集与图层图库

## Assets/Game/Module/WindwardFlow/Editor/Terrain/WindwardForest29.cs

保留Hash/Seed/Resolve与新版跳转；Generate在CanonicalArt.Available时走新版登记。删除旧独立Sprite前停用非Canonical回退生成及直接显示旧Sprite的窗口分支，避免从冻结旧catalog重新导入缺失图片。

- 路径所在行：15
- 菜单：Windward/关卡/森林Ⅰ·29种瓦片；Windward/关卡/森林岩石·29种瓦片

## Assets/Game/Module/WindwardFlow/Editor/Terrain/WindwardForestDecorations.cs

拆分当前采用装饰查询与旧Sprite预览/生成分支；当前Canonical窗口跳转保留，删除项涉及的旧直接路径停止提供为现用入口。

- 路径所在行：14
- 菜单：Windward/关卡/森林Ⅰ·三套装饰

## Assets/Game/Module/WindwardFlow/Editor/Terrain/WindwardLayeredDecorations.cs

保留当前图层与新版Canonical入口；旧背景/覆盖素材的直接路径按共享迁移转译，旧重建入口停用。不要整体删掉图层功能。

- 路径所在行：17
- 菜单：Windward/关卡/枝叶背景与顶层装饰

## Assets/Game/Module/WindwardFlow/Editor/Terrain/WindwardTerrainSuites.cs

保留现用库ID、当前规则瓦片路径和Canonical分支；旧独立Sprite生成/回退分支改为明确退役提示。当前库JSON与Tiles/Materials不能随旧预览整目录删。

- 路径所在行：15, 17, 18, 19, 20, 21, 36
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/WindwardFormalAssembly.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：22
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/WindwardS4OriginalSetup.cs

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：46
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/Editor/WindwardS4Setup.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：18, 195
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardReviewDelta.cs

旧输入比较/来源定位是历史诊断用途；移到只读归档模式，原Legacy已删时提示从本批备份恢复，不能自动生成另一套活动关卡。

- 路径所在行：22
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4AcceptanceRunner.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：115
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4CombinationAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：59, 62, 69
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4CurtainAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：46, 97
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4FormalAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：18
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4Manual.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：35, 57
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4RoomPresentationAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：25, 97
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS4SafeAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：23
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS5FlagAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：21
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS5PickupAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：21
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS5PresentationAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：23, 73
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardFlow/WindwardS5WorldStickerAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：17
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardAboveMantis.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：25
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardBetweenExit.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：24
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardBounceExit.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCarrierRoomLaunch.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：30
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCollapseAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：14
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCollapseAscent.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCollapseBounce.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17, 23, 28, 44
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCollapseCollection.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17, 18, 19, 28
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCollapseFlying.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardCollapseRoom.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17, 18, 19, 89
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardDandelionRoom.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：18, 19
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardFallingMantis.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：25
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardFeelAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：151
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardFlagGeometryAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：112, 113
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardFlagPreparation.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：24, 25, 241, 258
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardManualCourse.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17
- 菜单：Windward/Acceptance/S2 Original Prologue Keyboard Manual

## Assets/Game/Module/WindwardPlayer/Editor/WindwardMushroomPreparation.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：15, 16, 85
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardMushroomTailAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：27, 35
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardMushroomTailHitReentry.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：19, 21
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardProductCarrierRooms.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：15
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardProductCarriers.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：19, 23
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardS3ContractProbe.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：20, 21
- 菜单：Windward/Diagnostics/S3 T03 Contract Probes

## Assets/Game/Module/WindwardPlayer/Editor/WindwardS3MushroomAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：28, 30, 294
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardSecretAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16, 17
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardSecretCollection.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：23, 60, 61, 125, 126
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardSecretRest.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：14, 15
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardUpperFlowerProbe.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：16
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardWhiteboxAcceptance.cs

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：105, 106
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardPlayer/Editor/WindwardXboxAcceptance.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：104, 158, 160
- 菜单：Windward/Acceptance/S2 Xbox Manual；Windward/Acceptance/S2 Keyboard Manual；Windward/Acceptance/S2 Restore Feel Keyboard Manual；Windward/Acceptance/S3 Keyboard Manual/1 Mantis；Windward/Acceptance/S3 Keyboard Manual/2 Cloud；Windward/Acceptance/S3 Keyboard Manual/3 Dandelion and Hidden Wall；Windward/Acceptance/S3 Keyboard Manual/4 Mushroom and Hidden Wall；Windward/Acceptance/S3 Keyboard Manual/5 Collapse

## Assets/Game/Module/WindwardStickers/Editor/WindwardS5PresentationSetup.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：78
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Assets/Game/Module/WindwardStickers/Editor/WindwardStickerWorldSetup.cs

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：27
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Audit-WindwardDandelion.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：72, 73
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Backup-ForestJunctionHangRecovery.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：27
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Build-WindwardS4AssemblyPlan.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：63
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-AllThemeProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：31
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ConnectionClosureProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：13
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestCanopyAcceptanceProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：9
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestCrownContent.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：3, 6
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestCrownContentR2.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：3, 6
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestCrownContentR4.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：3, 6
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestCrownCrossroad.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：4, 5
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestCrownProtection.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：21
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestForkAcceptanceProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：10
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestHubProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：10
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestJunctionProtection.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：22
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestOpeningSource.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：8, 9
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestRidgeAcceptanceProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：10
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestRoutesProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：12, 13
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-ForestWestProtection.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：22
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-RoomCoverageProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：28
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-RoomRoutesProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：21, 39
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-RoomSizedPortsProtection.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：21
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-Stage2CameraProtection.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：26
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-TravelUpperContent.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：4, 5
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Check-TravelUpperProtection.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：21
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Finalize-AllThemeProgress.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：47
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/ForestHubAuthoringStatusProof.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：6
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/ForestJunctionAuthoringStatusProof.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：6
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Prepare-ClosureBuildPlan.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：4, 5
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Prepare-ConnectionClosure.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：19, 20
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Prepare-ForestForkBuilder.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：97
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Prepare-RoomSizedPorts.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：7
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Record-WindwardCollapseCoverage.py

通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。

- 路径所在行：31
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Stage2-AllThemeCoverage.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：11, 12, 15
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Stage2-SummitBatchPlan.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：33
- 菜单：无MenuItem；由类/脚本调用，见类型调用表

## Tools/Update-AllThemeProgress.py

旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。

- 路径所在行：74
- 菜单：无MenuItem；由类/脚本调用，见类型调用表
