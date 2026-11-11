> **收尾已执行 · 2026-11-11**：[执行回执](../local-closeout-execution-20261111/README.md)记录20份正文归档、C1两份缓存及19个空目录清理；历史地址按需要保留短导航，完整正文从[归档索引](../../archive/README.md)进入。旧网页源码及Git已归档至docs/archive/web-sources，当前公共启动器位于妙搭工程；以下旧批次pending、路径状态和state文件按当时时点读取。

# 当前项目文件夹地图 · 2026-11-11

项目根：`C:/Users/wuyu/My/Windward`。依据当日目录实查、[目录迁移接续](../development-layout-execution-20261110/README.md)、[空目录清理](../empty-folder-cleanup-20261111/README.md)和[构建/网页清理](../build-web-cleanup-execution-20261110/README.md)。本页是清理后的用途导航，替代旧文件视图中已经迁移/删除的路径与目录状态；不改变历史记录的发生时点。

本次只读取目录并新增本页及快照，没有移动/删除文件、修改Unity资产或运行试玩/编译。树省略.meta、逐房子目录和多数历史记录，不表示省略项可以删除。

## 文件夹地图

```text
Windward/
├─ Assets/                                      Unity导入的项目内容
│  ├─ Game/                                    游戏实现与关卡配置
│  │  ├─ Levels/Windward/                      当前权威关卡内容
│  │  │  ├─ Prologue/                         序章4房、Graph、Host、配置与缩略图
│  │  │  ├─ Forest/                           森林18房及单独保留的Approach
│  │  │  ├─ Summit/                           山顶10房；VeryClose使用ReturnSeamR2
│  │  │  └─ Chapters/                         三章Level/Trial/Config、路线与出口配置
│  │  ├─ Scenes/                              Framework/Main/Gameplay/Settings正式流程场景
│  │  ├─ Module/                              游戏模块代码，部分模块含Editor与Tests
│  │  │  ├─ WindwardFlow/                     关卡编排、章节/存档流程及制作编辑器
│  │  │  ├─ WindwardPlayer/                   Windward玩家适配、美术/旧输入兼容与历史工具
│  │  │  ├─ WindwardWind/                     风、挥旗等Windward机制
│  │  │  ├─ WindwardStickers/                 贴纸业务
│  │  │  ├─ Player/、Entity/、GameInput/        玩家、实体、输入基础实现
│  │  │  ├─ PlayerCamera/、GlobalLight/        玩家镜头和全局光照
│  │  │  ├─ SceneFlow/、Streaming/             场景生命周期与流式加载
│  │  │  └─ PlayerData/、PlayerPrefs/、Table/等 存档、偏好、配置表及其他通用业务
│  │  ├─ State/                               菜单/游戏/设置等流程状态
│  │  ├─ UI/Editor、Runtime/                  EUI编辑支持、运行与生成/手写逻辑代码
│  │  ├─ Config/                              项目配置资产
│  │  ├─ Table/                               表类型、定义与绑定
│  │  ├─ Generated/                           自动生成的标识/配置代码
│  │  ├─ Authoring/Windward/SourceData/        制作来源；冻结内容保持
│  │  │  ├─ TerrainRules/                     地形规则JSON
│  │  │  └─ PlacementRules/                   PrologueA放置JSON和规则说明
│  │  ├─ References/Windward/MountainRooms/    老项目97张参考图、浏览页和来源记录
│  │  ├─ Development/                         开发用途内容
│  │  │  ├─ Config/                          手感/试玩实验配置
│  │  │  ├─ Scenes/                          PlayerFeelLab实验场景
│  │  │  ├─ LevelAcceptance/                 通用加载/关卡验收样本
│  │  │  ├─ LevelAuthoring/                  通用制作样板
│  │  │  └─ Windward/
│  │  │     ├─ Reviews/Visual/               当前效果查看配置；复用实际关卡Scene
│  │  │     ├─ Reviews/Passability/          通行、邻房、专用配对及FW隔离检查
│  │  │     └─ LevelAuthoring/               现行创建器预留根，当前为空
│  │  └─ Documentation/                       已部署模板文档、术语和模板Skills
│  ├─ GameResource/                            游戏运行资产及资源库
│  │  ├─ Windward/
│  │  │  ├─ Terrain/Canonical/               规范地形素材、规则、连接策略与catalog
│  │  │  ├─ Terrain/Adopted/                 最新已采用的关卡专用瓦片/背景/Prefab等
│  │  │  ├─ Terrain/Themes/                  森林、岩石、深土、枝叶、山顶等8套主题库
│  │  │  ├─ Terrain/Fragments/Top/           顶部片段素材
│  │  │  ├─ ArtAtlases/                      新版图集与兼容原碰撞的切片
│  │  │  ├─ Art/Decorations/Forest/          森林装饰素材
│  │  │  ├─ Art/Mechanisms/                  机关表现美术
│  │  │  ├─ Art/SourcePreserved/             仍需保留的迁移来源资源，部分有活依赖
│  │  │  ├─ Tiles/SharedSource/              共享原生Tile，保留其身份与碰撞属性
│  │  │  ├─ Shared/                         共享Profile、Scheme、Prefab等资源
│  │  │  └─ Stickers/                       Windward贴纸资源
│  │  ├─ Resources/Config、UI、Audio/         按Resources路径动态加载的配置/UI/音频
│  │  ├─ Player/                            玩家Prefab与表现资源
│  │  ├─ Art/WindwardStickers/               另一处贴纸美术集合，未在本轮合并
│  │  ├─ Mechanisms/Carriers/                载具相关资源，未在本轮移动
│  │  └─ TableSources/                       配置表原始CSV/TSV
│  ├─ Ember/                                 项目侧编辑器设置、UI契约/登记等
│  ├─ Editor/                                项目级编辑器工具与配置
│  ├─ Packages/                              第三方插件在项目内的配置；不等于UPM缓存
│  ├─ Plugins/                               当前保留Odin Visual Designer保存目录链
│  ├─ Resources/                             全局动态加载配置
│  ├─ Settings/                              渲染管线等Unity项目资产设置
│  └─ Scenes/、TutorialInfo/、TextMesh Pro/    模板场景、说明及TMP第三方内容
├─ Packages/                                  UPM依赖声明manifest与精确解析锁文件
├─ LocalPackages/com.coplaydev.unity-mcp/       实际被依赖的本地Unity MCP包源码
├─ ProjectSettings/                           Unity/Ember项目设置与模板比较基线
├─ UserSettings/                              本机编辑器偏好和布局
├─ Migration/Mountain/                        老项目迁移提取数据与来源分析
├─ Tools/                                     项目脚本；现用辅助与已退役历史工具混合
├─ docs/
│  ├─ design/                                设计、规划与技术方案
│  ├─ implementation/                        实施接续、当前入口、清理清单与验证回执
│  │  └─ evidence/                           成功/失败证据、测试记录和截图
│  └─ Tools/
│     ├─ RoomTerrainLabMiaoda/                当前网页工作台本地源码
│     │  ├─ client/、server/、shared/          前端、服务端与共享代码
│     │  └─ .spark/、scripts/、tools/、docs/   平台配置、辅助脚本与工具文档
│     ├─ RoomTerrainLab/                      旧Sites源码与冻结基线；保留来源
│     │  ├─ web/、app/、components/、public/  页面、组件、素材与基准数据
│     │  └─ worker/、cloud/、scripts/等       服务/云端与工程辅助代码
│     └─ RoomOverlapLab/                     几何/重叠讨论工具
├─ .utmp/                                     回退备份、冻结快照、历史原件和审计输出
├─ Library/                                   Unity缓存，以及项目测试资料混合
│  ├─ PackageCache/、Artifacts/、Bee/等        包、导入与编译缓存
│  ├─ PlayerFormalAcceptance/                 隔离正式流程验证数据
│  ├─ PlayerLevelAcceptance/                  关卡验收/截图等资料
│  └─ WindwardS4/S5/S6/S8、EmberFontSkinBackups/ 历史测试记录与专项备份
├─ Logs/                                      Unity编辑器、导入/包管理日志
├─ Temp/                                      Unity当前会话临时文件
├─ .git/                                      主工程版本历史与索引
├─ .agents/skills/                            项目Skill维护源与操作规范
├─ AGENTS.md、CLAUDE.md                       项目协作与Unity验证规则
├─ .gitignore、.gitattributes、.vsconfig       Git/LFS/换行与IDE工具链配置
└─ *.csproj、Windward.slnx                    IDE项目与解决方案入口
```

## 日常修改入口

|要做的事|入口|说明|
|---|---|---|
|编辑关卡|[Game/Levels/Windward](../../../Assets/Game/Levels/Windward)|在二维小关编排窗口选择对应Graph，再打开节点内容；32房正式路线＋单独保留Approach|
|修改现用美术/地形库|[GameResource/Windward](../../../Assets/GameResource/Windward)|规则、图集、共享Tile和专用资源分开；不凭日期/同名合并|
|修改业务代码|[Game/Module](../../../Assets/Game/Module)、[Game/State](../../../Assets/Game/State)|模块实现与流程状态；部分目录含Editor和Tests|
|修改UI|[Game/UI](../../../Assets/Game/UI)与[Resources/UI](../../../Assets/GameResource/Resources/UI)|前者主要是逻辑/编辑代码，后者存Prefab及运行资源；遵守正式EUI流程|
|启动正式流程|[FrameworkScene](../../../Assets/Game/Scenes/FrameworkScene.unity)|原主菜单进入三章，未把Approach接入正式图|
|效果查看/诊断|[Reviews](../../../Assets/Game/Development/Windward/Reviews)|与正式内容共用Scene，不是另一套已验收地图|
|看老项目对比|[MountainRooms/index.html](../../../Assets/Game/References/Windward/MountainRooms/index.html)|32个原房的参考＋Approach的ContextOnly老森林参考，完整97图|
|继续网页工作台开发|[RoomTerrainLabMiaoda](../../Tools/RoomTerrainLabMiaoda)|本地依赖已清理，开发前按备份/原锁恢复；本轮未安装、启动或发布|
|查看最新路径/GUID|[current-roots.json](../development-layout-execution-20261110/current-roots.json)|正式三章、Room、Scene和Profile的现行物理路径|

## 清理后的状态与容易误解的目录

- 根 `Builds/` 已不存在；37份历史构建在独立去重档案中保留，可按原版本还原。两套网页根node_modules与旧RoomTerrainLab/dist已清理；Miaoda/dist仍有空目录壳。8份旧网页日志工作副本清掉，原件保留。
- 当前Assets还有20个有用途的空目录：Odin目录链5、EUI模板/模块结构12、DevCenterSmoke代码输出结构2、关卡创建器根1。它们不是上轮漏删的旧关卡；详见[空目录保留理由](../empty-folder-cleanup-20261111/README.md)。网页输出目录等不属于这20个Assets目录的统计范围。
- `.utmp`不能整体当临时垃圾。当前主要回退根包括 `level-cleanup-approved-20261110-195753`、`build-web-cleanup-approved-20261110-223037`、`development-layout-approved-20261110-234443`、`empty-folder-cleanup-approved-20261111-102206`，各自对应不同批准批次，不互相覆盖。
- `Library`含缓存，也含项目主动存放的测试存档、截图和备份；不能整体清空。`LocalPackages`是manifest实际依赖的源码，不能视为缓存。
- `ProjectSettings/EmberTemplateBaseline~`是模板比较/恢复基线；`Migration/Mountain`是迁移来源；两者都不应按“旧副本”直接清理。
- 网页工程有独立 `.git`、平台配置、冻结数据与可能的本地状态。清node_modules不等于删网页源码；旧Sites工程仍保留来源价值。
- `Tools`与docs中的历史脚本/记录还未做整体分类迁移；部分入口已经退役，不能因为脚本仍在就直接执行旧生成/恢复流程。
- 源catalog中351条既有未登记路径已单列，在本轮没有生成/删除；当前实际Scene对象依赖未因此变化。不要把这些来源项与当前正式关卡数量混为一谈。

当前的分层是：Game放游戏实现与关卡配置，GameResource放运行资源，Development放实验与检查入口，Authoring放制作来源，References放对比资料。其他目录的职责与保护边界按上表单独处理。
