> **文档角色校正 · 2026-11-11**：清理前容量/目录快照。Builds、网页依赖和Development资产位置已变化，日常入口使用新文件夹地图。 [对应后续记录](../../../../implementation/project-folder-map-20261111/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

# 项目文件视图与用途 · 清理后快照

> 2026-11-11 空目录后续：已核查48个空目录，删除28个无现行依赖的目录壳，保留20个有明确Odin/EUI/制作入口用途的目录。未删除实际资源或修改玩法，详见[空目录清理接续](../../../../implementation/empty-folder-cleanup-20261111/README.md)。下文旧空壳待审状态由该记录更新。

> 2026-11-11 最新目录接续：已按确认方案完成18个目录迁移，正式内容位于 `Assets/Game/Levels/Windward`；美术、Review、参考与制作来源已按用途归类。原记录的布局/身份/资格不变，历史路径及早期待执行状态以[目录整理执行记录](../../../../implementation/development-layout-execution-20261110/README.md)和逐项迁移日志接续。


> 2026-11-10 后续执行记录：用户已确认 D1—D4（含 Builds）；已完成保真备份、37包逐一实际还原及批准副本清理（184,329文件）。当前进度、档案和恢复入口以[清理执行接续](../../../../implementation/build-web-cleanup-execution-20261110/README.md)为准。下文统计及“待确认/尚未执行”保留为审计时点，不作为最新状态。


工作目录：`C:/Users/wuyu/My/Windward`。快照时间：2026-11-10T20:47:26.345389+08:00。

本轮只读取文件/目录和既有接续，新增本目录说明和统计。**未移动、删除、重命名文件，未修改Unity资产、代码、设计JSON或配置，未启动Unity试玩或编译。** 下文用于下一步讨论，不是新的删除授权清单。当前地图状态依据[已完成清理](../../../../implementation/level-cleanup-execution-20261110/README.md)。

## 先区分四种东西

1. **当前游戏内容和依赖**：Assets内的33份Room/Scene、流程代码、Prefab、图集、规则和配置，保留。
2. **开发与制作工具**：编辑器代码、网页工作台、工具脚本、模板文档；现用与历史需要分开标识。
3. **来源和证据**：Mountain参考/提取数据、采用与失败/成功记录、回退包；与旧可玩地图不同，保留来历。
4. **再生成产物**：部分Unity缓存、网页依赖、构建输出和日志；需从混合目录拆出来分析，不能按整个Library/.utmp/docs删。

## 带用途的文件树

树为阅读视图，省略大部分.meta和同类文件；名称列举不代表每项均可移动。完整目录及大小见[带用途目录表](../../../../implementation/project-file-view-20261110/annotated-directory-catalog.csv)。

```text
Windward/
├─ Assets/                                  Unity导入内容（源代码、场景、资源）
│  ├─ Game/
│  │  ├─ Module/                            玩家、流程、关卡、存档、风、贴纸模块
│  │  ├─ State/                             主菜单/游戏/设置等流程状态
│  │  ├─ Scenes/                            4个基础流程场景，FrameworkScene为入口
│  │  ├─ UI/                                EUI界面、Prefab、生成与用户脚本
│  │  ├─ Config/                            项目扩展默认配置
│  │  ├─ Generated/                         当前生成的字体皮肤ID
│  │  ├─ Table/                             配置表类型/定义/绑定
│  │  ├─ Documentation/                     已部署模板说明与TemplateSkills
│  │  ├─ Levels/                            当前为空；原Legacy已清理
│  │  └─ Development/
│  │     ├─ LevelAcceptance/、LevelAuthoring/ 通用加载/制作工作台验收样本
│  │     ├─ Scenes/、Config/                 手感实验及玩家测试配置
│  │     └─ Windward/
│  │        ├─ LevelAuthoring/
│  │        │  ├─ ConnectionClosure20261031/ 当前正式32房＋单独Approach
│  │        │  │  ├─ Chapters/              三章正式Level/Trial/路线
│  │        │  │  ├─ Prologue/              4房与Graph、Host、内容
│  │        │  │  ├─ Forest/                18房、Approach及当前森林Graph
│  │        │  │  └─ Summit/                10房；VeryClose实际用ReturnSeamR2
│  │        │  ├─ IntegerGridV6_20261102/    当前效果查看预设＋Approach独立ReviewGraph
│  │        │  ├─ Passability20261107/      当前严格/专用配对/邻房等检查入口
│  │        │  └─ 其他残留目录               部分仅为空子目录/meta，不再含旧可玩关
│  │        ├─ CanonicalArt20261104/         现用图集登记、素材、规则和连接策略
│  │        ├─ AdoptedArt20261105/           当前已采用瓦片、规则和局部片段
│  │        ├─ Forest29等多个主题目录/       现用画笔库及来源catalog
│  │        ├─ OriginalRoomReferences20261109/ Mountain参考97图与来源
│  │        └─ TerrainRules/NewTileScenes等/ 源登记、少量残留目录；活资源已拆出
│  ├─ GameResource/
│  │  ├─ Windward/
│  │  │  ├─ ArtAtlases/                     新版图集/碰撞兼容切片
│  │  │  ├─ Art/                           机关美术及SourcePreserved来源资源
│  │  │  ├─ Tiles/SharedSource/             1,229份共享原生Tile
│  │  │  ├─ Shared/                         本轮222份共享Profile/Scheme/Prefab等
│  │  │  └─ Stickers/                       贴纸相关资源
│  │  ├─ Resources/                        动态加载的配置、UI、字体、音频
│  │  ├─ Player/                           玩家Prefab/表现
│  │  ├─ Art/、Mechanisms/                  其他源图/载具Prefab，需查引用再归类
│  │  ├─ TableSources/                     配置表原始CSV/TSV
│  │  └─ Levels/                           当前为空
│  ├─ Ember/、Editor/                      Ember项目编辑器配置与部署登记
│  ├─ Packages/、Plugins/                  Odin等项目配置，不等于UPM缓存
│  ├─ Resources/、Settings/                全局动态配置与URP/构建设置
│  ├─ TextMesh Pro/                        第三方核心资源与示例
│  └─ Scenes/、TutorialInfo/、Readme.asset  模板示例/说明，尚待独立依赖核查
├─ Packages/                               manifest.json＋packages-lock.json
├─ LocalPackages/                          实际依赖的本地Unity MCP包
├─ ProjectSettings/                        项目设置＋EmberTemplateBaseline~比较基线
├─ UserSettings/                           本机编辑器设置
├─ Migration/Mountain/                     老项目迁移来源/原始提取数据
├─ Tools/                                  项目脚本＋历史验收/补丁片段混放
├─ docs/
│  ├─ design/                             设计、规划、设计侧技术方案
│  ├─ implementation/                     实施接续、制作回执与清理记录
│  │  └─ evidence/                        成功/失败原件、截图、采用/测试证据
│  └─ Tools/
│     ├─ RoomTerrainLabMiaoda/              现行网页工作台本地源码
│     ├─ RoomTerrainLab/                    老Sites源码与冻结基线，保留来源
│     └─ RoomOverlapLab/                    几何讨论工具
├─ Builds/Windows64/                        历史专项构建/测试包，非最新版本入口
├─ .utmp/                                  回退原件、冻结快照、失败草稿与审计
├─ Library/                                Unity缓存＋项目测试存档/证据/备份混放
├─ Logs/                                   Unity日志
├─ Temp/                                   Unity会话临时文件
├─ .git/                                   主工程版本历史
├─ .agents/skills/                         项目Skills维护源
├─ AGENTS.md、CLAUDE.md                     项目执行规则
├─ .gitignore、.gitattributes               忽略、换行、合并与LFS规则
├─ .vsconfig                               IDE工具链配置
├─ *.csproj                                Unity生成的IDE项目文件
└─ Windward.slnx                           IDE解决方案入口（当前被Git跟踪）
```

## 顶层目录与实际体积

扫描共640,831个物理文件，约28.55 GiB，其中.meta 130,160份。大小为逻辑字节，不是实际磁盘分配量；不沿目录联接/符号链接，本次跳过链接0、读取错误0。统计排除本轮报告及审计输出，生成报告后数量会略有增加。

|目录|逻辑体积|物理文件（含meta）|作用|讨论建议|
|---|---:|---:|---|---|
|`Builds/`|9.27 GiB|15,406|Windows64历史专项构建、测试包和伴随产物|最大空间项；逐包查manifest/证据/复现用途后归档或删|
|`.utmp/`|7.65 GiB|249,780|备份、冻结快照、失败草稿、旧原件与审计输出|保护；先做保留期限/归档索引，不能整体删|
|`Library/`|5.29 GiB|102,143|Unity包/导入/编译缓存，以及本项目放入的测试数据/截图/备份|必须拆用途；不能整体按缓存删|
|`docs/`|5.19 GiB|196,096|设计、实施、证据和完整网页工作台工程混合|建议先分文档与工具工程，再区分当前入口与历史|
|`.git/`|742.84 MiB|53,909|主工程版本历史、对象及索引|保留原位，不手工清理|
|`Assets/`|184.54 MiB|17,165|Unity导入内容：游戏代码、场景、资源、编辑器和第三方配置|保留；按依赖讨论局部归类，不整目录清理|
|`Migration/`|157.98 MiB|3,168|Mountain迁移提取记录、原Scene/Prefab/Tilemap/检查点等来源数据|保留；与参考图互补，不是运行关卡重复品|
|`Logs/`|63.04 MiB|37|Unity编辑器/导入/包管理等日志|已关闭会话日志可列候选；有失败依据者先归档|
|`ProjectSettings/`|14.64 MiB|1,986|项目正式设置及Ember模板比较/升级基线|保留；不是全部可重建缓存|
|`LocalPackages/`|3.41 MiB|716|本地Unity MCP包维护源，manifest以file路径实际依赖|保留；不能当缓存或安装残留删除|
|`Tools/`|1.47 MiB|335|提取、构建、补丁、保护检查、历史输入驱动和证据整理脚本混合|优先拆现用/历史/来源工具；335文件不等于335个现行入口|
|`.agents/`|144.8 KiB|42|项目Skills维护源与执行规范|保留原位；不是模型缓存|
|`UserSettings/`|122.5 KiB|5|本机布局、编辑器偏好|可重建但会丢个性设置；先备份，不优先移动|
|`Packages/`|20.2 KiB|2|UPM依赖声明manifest和精确解析锁文件|保留；删除会改变项目依赖状态|
|`Temp/`|0.0 KiB|7|Unity当前会话临时状态|会话结束后再讨论清理；运行中不删|

`Assets`实际8,200个非meta文件，和上轮Unity导出的8,200导入资产文件数量吻合；含文件/目录meta后为17,165个物理文件。不是17,165份地图。当前33份Room和83张Scene的职责见清理接续，不重新以文件数量推断关卡版本。

## 当前内容重点路径

|路径|体积|具体用途|建议|
|---|---:|---|---|
|`Assets/Game/Module`|5.27 MiB|玩家、流程、关卡编排、风、贴纸、存档等模块实现；Editor/Tests也在此|保留；当前代码与历史诊断代码按调用边界区分|
|`Assets/Game/Scenes`|101.0 KiB|FrameworkScene、MainScene、GameplayScene、SettingsScene四个流程场景|保留；正式运行入口|
|`Assets/Game/UI`|230.2 KiB|EUI界面、Prefab、生成/用户脚本和一份旧.cs.bak|保留；单独复核GamePages.cs.bak|
|`Assets/Game/Documentation`|278.7 KiB|当前已部署模板的基础/玩家说明、模板Skills与文档清单|保留原组织；与项目docs区分所有权|
|`Assets/Game/Development`|121.85 MiB|开发工作台、通用验收样本和当前Windward内容的混合根|需分类；不能将Development整体归档|
|`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031`|27.41 MiB|正式序章4+森林18+山顶10、额外Approach、三章Graph/Host/路线|当前权威编辑内容；未来归类候选，迁移风险较高|
|`Assets/Game/Development/Windward/LevelAuthoring/IntegerGridV6_20261102`|116.3 KiB|当前33房效果查看入口，含已修复Approach独立ReviewGraph|现用检查配置；与正式内容共用Scene|
|`Assets/Game/Development/Windward/LevelAuthoring/Passability20261107`|174.0 KiB|当前严格/局部检查入口、FW隔离图、山顶重绑后的检查配置|现用测试用途；不等于另一套内容地图|
|`Assets/Game/Development/Windward/CanonicalArt20261104`|19.85 MiB|现用新版图集登记、规则/素材/连接策略资产与catalog|保留；美术库归类候选，不是旧版本|
|`Assets/Game/Development/Windward/AdoptedArt20261105`|62.58 MiB|当前已采用地形、特殊规则、局部片段及其配置|保留；当前Scene真实依赖|
|`Assets/Game/Development/Windward/OriginalRoomReferences20261109`|4.45 MiB|Mountain33房参考索引、97张图及来源/哈希记录|保留；不能当旧缩略图删除|
|`Assets/GameResource/Windward/ArtAtlases`|733.1 KiB|新版切片图集，含MushroomForest兼容原碰撞的B批图|保留；当前显示/碰撞依赖|
|`Assets/GameResource/Windward/Art`|17.32 MiB|已迁入的机关美术及Mountain来源保留资源|保留；SourcePreserved含活依赖，不全是静态对比图|
|`Assets/GameResource/Windward/Tiles`|1.18 MiB|SharedSource下1,229个共享原生Tile及目录meta|保留；原生Tile身份/碰撞仍有效|
|`Assets/GameResource/Windward/Shared`|5.24 MiB|本轮迁入222个Profile、Scheme、Graph、机关、Tile/素材等|保留；按类型和短GUID分组，名称可读性可再优化|
|`Assets/GameResource/Resources`|20.75 MiB|按Resources动态加载的配置、UI、字体和音频|保留；移动会改变加载键，不能只查Scene入链|
|`Assets/GameResource/Player`|1.31 MiB|玩家表现、Prefab和配套资源|保留；当前玩家/配置使用|
|`Assets/GameResource/TableSources`|0.5 KiB|配置表CSV/TSV源数据|保留；对应Game/Table的定义和生成产物|
|`ProjectSettings/EmberTemplateBaseline~`|14.56 MiB|模板部署比较/冲突恢复基线，含原文件副本|保护；不按重复文件/旧.bak删除|
|`LocalPackages`|3.41 MiB|本地Unity MCP包维护源，manifest以file路径实际依赖|保留；不能当缓存或安装残留删除|

森林29种、岩石、深土、枝叶等带日期的目录，仍有当前画笔/素材登记和场景引用。此前已删旧地图不等于这些日期目录也过期。当前美术分布于GameResource/Windward和Development/Windward的多个目录，值得归类，但移动要保持GUID/meta，并处理动态加载、catalog、代码常量、Scene/Level字符串和工作台入口。

## 四个体积大户分别是什么

**Builds：9.27 GiB。** Windows64有多个历史专项包，每包约数百MiB。它们不是Unity编辑源；上轮32房采用/清理没有重新打包，不能把其中任一exe默认当成当前最新游戏。下一步按构建manifest、验证记录、独有截图/日志逐包标“保留复现/离线归档/可再构建”，再列确切删除清单。

**.utmp：7.65 GiB。** 最大单包为刚完成的清理回退包，约1.57 GiB；另有模板冲突恢复、写回前原件、Skill生命周期及旧布局快照。现在部分历史文档已直接链接这些原件。移动/删除会影响回退和来源链接，应先索引及制定保留规则，不整体清空。

**Library：5.29 GiB。** PackageCache、Artifacts、Bee等是Unity缓存；`PlayerFormalAcceptance`存放隔离测试进度，`PlayerLevelAcceptance`含截图，`WindwardS4/S5/S6/S8`含原配置/Prefab备份和验证资料。证据应先保全并迁出后才能将剩余部分按缓存讨论；本轮不修改PackageCache。`PlayerDataCache/Win642`按平台组织，本轮初步归为Unity缓存线索；具体清理仍需核对所有者，不能仅因名字带Player就与上述测试存档混为一类。

**docs：5.19 GiB。** 其中evidence约3.43 GiB，网页工具约1.65 GiB。两套网页node_modules合计1.44 GiB；RoomTerrainLab旧站dist约21.05 MiB，Miaoda日志约63.39 MiB。因此docs的文件数/体积不能理解为“文字文档重复”。上轮删除的是批准的Miaoda dist，当前旧站dist属于另一个路径，未被那份清单覆盖。

## 我建议接下来按这个顺序讨论

|顺序|具体对象|先讨论什么|当前结论|
|---|---|---|---|
|1|两套网页node_modules、旧RoomTerrainLab/dist、网页logs|是否需要马上离线运行；锁文件/源码是否完整；服务是否占用|可再生成候选，尚未列逐文件删除表，本轮不删|
|2|Builds/Windows64各专项包|哪几包有独有复现价值，证据是否已另存|逐包归档/删除候选，不按名字或时间批删|
|3|Tools的335文件、docs/Tools三套工程|拆当前工具、历史/来源脚本、证据处理与网页工程|适合先归类；核对互相调用、相对路径、启动器和嵌套Git|
|4|docs/design/implementation与docs/implementation；evidence|规划与执行区分；建立当前入口；大证据与轻文档分层|先索引和状态标识，再决定物理迁移；不直接删除证据|
|5|.utmp各回退包及Library中的测试资料|保留哪些检查点、来源链接如何迁移、归档放哪里|保护/归档候选，不是可直接删缓存|
|6|Development/Windward当前地图与美术库|是否迁至正式Levels/资源根；如何保留身份与修字符串/入口|有整理价值，但移动影响面较大，放在工具/文档整理之后|
|7|Assets/Scenes/SampleScene、TutorialInfo/Readme、TMP示例|是否仍被设置/编辑器/演示或测试引用|待确认，不能仅因未进Build Settings删除|
|8|空目录壳及GamePages.cs.bak|目录GUID/路径仍否被工具使用；备份有何独有修改|适合小批复核；本轮不执行|

`Assets/Game/UI/GamePages.cs.bak`与当前GamePages.cs字节不相同，并且被Git跟踪，先比较差异再决定归档或删。另一份同名bak在`ProjectSettings/EmberTemplateBaseline~`内，是模板基线的一部分，保护。清单见[备份样式文件](../../../../implementation/project-file-view-20261110/backup-like-files-to-review.csv)。根Windward.slnx也被Git跟踪，不能与未跟踪的生成csproj一并视为垃圾。

若以后决定物理归类，可考虑把现行关卡统一放入`Assets/Game/Levels/Windward/`，关卡测试放独立Review/Trials根，运行美术统一至`Assets/GameResource/Windward/`，网页工程从docs/Tools分到专门工具根。**这仅是位置讨论，不是实施方案**；Unity部分必须另出逐资产旧→新路径、GUID/字符串/Build/工作台依赖和回退清单，冻结设计JSON保持原内容，正常玩法与正式路线保持。

## 当前入口和统计文件

- 正式地图/测试/来源边界：[清理执行接续](../../../../implementation/level-cleanup-execution-20261110/README.md)。
- [重点目录职责CSV](../../../../implementation/project-file-view-20261110/annotated-directory-catalog.csv)：可排序筛选路径、大小、meta数、用途和建议。
- [所有目录统计CSV](../../../../implementation/project-file-view-20261110/directory-statistics.csv)：不裁掉备份/构建/依赖目录，可继续从某个分支细分。
- [完整文件元数据](../../../../implementation/project-file-view-20261110/files.json.gz)：逐路径大小、后缀、修改时间；时间仅作快照，不作有效版本判断。
- [扫描摘要](../../../../implementation/project-file-view-20261110/scan-summary.json)：顶层大小、100个最大文件、排除与错误。

本轮仅文件系统视图，不声称重新完成Unity引用审计或玩法验证。要删除或移动任何候选，先按选定分支细化清单，不能把本页的用途分类当删除授权。

本轮文档consumer审计前后均2,445项既有问题，新增0；strict因既有问题返回非零。本轮新增链接检查通过，见[验证记录](../../../../implementation/project-file-view-20261110/verification.json)。

后续专项：[Builds及两套网页工具清理提案](../build-web-cleanup-audit-20261110/README.md)，逐文件列候选与证据保留门槛；仅核查，尚未删除。
