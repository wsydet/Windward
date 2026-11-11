import pathlib,json,gzip,csv,collections,datetime
O=pathlib.Path('docs/implementation/project-file-view-20261110');S=json.loads((O/'scan-summary.json').read_text(encoding='utf-8'));D=json.loads(gzip.decompress((O/'directory-statistics.json.gz').read_bytes()))
def size(n):return f'{n/1073741824:.2f} GiB' if n>=1073741824 else f'{n/1048576:.2f} MiB' if n>=1048576 else f'{n/1024:.1f} KiB'
def st(p):return D.get(p,{'files':0,'metaFiles':0,'bytes':0})
roles={
'Assets':('Unity导入内容：游戏代码、场景、资源、编辑器和第三方配置','保留；按依赖讨论局部归类，不整目录清理'),
'Assets/Game':('项目自有代码、关卡内容、开发入口和模板文档','保留；主要归类讨论区'),
'Assets/Game/Module':('玩家、流程、关卡编排、风、贴纸、存档等模块实现；Editor/Tests也在此','保留；当前代码与历史诊断代码按调用边界区分'),
'Assets/Game/State':('初始化、主菜单、游戏、设置状态及开发辅助','保留；流程基础设施'),
'Assets/Game/Scenes':('FrameworkScene、MainScene、GameplayScene、SettingsScene四个流程场景','保留；正式运行入口'),
'Assets/Game/UI':('EUI界面、Prefab、生成/用户脚本和一份旧.cs.bak','保留；单独复核GamePages.cs.bak'),
'Assets/Game/Config':('Ember扩展/模块默认配置','保留；不是临时JSON'),
'Assets/Game/Generated':('当前生成的字体皮肤ID等C#','保留；运行依赖，不能按Generated整删'),
'Assets/Game/Table':('配置表Row/Definition/生成绑定，配套正式表工具','保留；按README使用配置表中心'),
'Assets/Game/Documentation':('当前已部署模板的基础/玩家说明、模板Skills与文档清单','保留原组织；与项目docs区分所有权'),
'Assets/Game/Levels':('Legacy退出及迁出后留下的空目录','空目录候选；先核目录GUID/工具路径，不在本轮删除'),
'Assets/Game/Development':('开发工作台、通用验收样本和当前Windward内容的混合根','需分类；不能将Development整体归档'),
'Assets/Game/Development/LevelAcceptance':('通用关卡加载、冷启动、恢复验收样本','范围外样本；复核测试调用后再决定'),
'Assets/Game/Development/LevelAuthoring':('通用关卡制作工作台契约/复制/资源回写验收样本','范围外样本；框架消费验证可能仍用'),
'Assets/Game/Development/Config':('Landing/Rolling等玩家试验配置','待确认；先查当前测试与开发入口'),
'Assets/Game/Development/Scenes':('PlayerFeelLab等手感实验场景','待确认；不是正式33房，也不能仅据此删除'),
'Assets/Game/Development/Windward':('当前关卡、现用瓦片/素材库、来源图和历史空壳混放','高优先级归类区；GUID/字符串/工作台入口须一起处理'),
'Assets/Game/Development/Windward/LevelAuthoring':('当前32房、Approach及正式/隔离检查配置','保留；目录日期不表示过期'),
'Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031':('正式序章4+森林18+山顶10、额外Approach、三章Graph/Host/路线','当前权威编辑内容；未来归类候选，迁移风险较高'),
'Assets/Game/Development/Windward/LevelAuthoring/IntegerGridV6_20261102':('当前33房效果查看入口，含已修复Approach独立ReviewGraph','现用检查配置；与正式内容共用Scene'),
'Assets/Game/Development/Windward/LevelAuthoring/Passability20261107':('当前严格/局部检查入口、FW隔离图、山顶重绑后的检查配置','现用测试用途；不等于另一套内容地图'),
'Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031':('F/W/FW及保护Graph迁出后剩余目录/meta壳','空壳候选；不再包含现用Profile本体'),
'Assets/Game/Development/Windward/LevelAuthoring/CoreModuleV4_20261101':('旧资产已删，剩未列空子目录/meta','空壳候选；上轮有意保留，未递归扩大删除'),
'Assets/Game/Development/Windward/OriginalRoomReferences20261109':('Mountain33房参考索引、97张图及来源/哈希记录','保留；不能当旧缩略图删除'),
'Assets/Game/Development/Windward/CanonicalArt20261104':('现用新版图集登记、规则/素材/连接策略资产与catalog','保留；美术库归类候选，不是旧版本'),
'Assets/Game/Development/Windward/AdoptedArt20261105':('当前已采用地形、特殊规则、局部片段及其配置','保留；当前Scene真实依赖'),
'Assets/Game/Development/Windward/TerrainRules20261102':('旧目录中的冻结地形登记/来源数据；活资源已有共享迁出','保留来源；不能按目录日期删JSON'),
'Assets/Game/Development/Windward/NewTileScenes20261105':('原预览Scene已清理；59个活Tile已迁出，保留源登记数据','保留来源记录；不是又一份可玩地图'),
'Assets/GameResource':('运行Prefab、贴图、音频、字体、配置、表源等资源','保留；资源归类讨论区'),
'Assets/GameResource/Windward':('当前Windward美术、图集、共享依赖、贴纸和瓦片','建议作为资源归类的主要落点，但仍须逐项计划'),
'Assets/GameResource/Windward/ArtAtlases':('新版切片图集，含MushroomForest兼容原碰撞的B批图','保留；当前显示/碰撞依赖'),
'Assets/GameResource/Windward/Art':('已迁入的机关美术及Mountain来源保留资源','保留；SourcePreserved含活依赖，不全是静态对比图'),
'Assets/GameResource/Windward/Tiles':('SharedSource下1,229个共享原生Tile及目录meta','保留；原生Tile身份/碰撞仍有效'),
'Assets/GameResource/Windward/Shared':('本轮迁入222个Profile、Scheme、Graph、机关、Tile/素材等','保留；按类型和短GUID分组，名称可读性可再优化'),
'Assets/GameResource/Windward/Stickers':('当前Windward贴纸相关资源','保留；与拾取、图鉴及UI引用核对'),
'Assets/GameResource/Resources':('按Resources动态加载的配置、UI、字体和音频','保留；移动会改变加载键，不能只查Scene入链'),
'Assets/GameResource/Player':('玩家表现、Prefab和配套资源','保留；当前玩家/配置使用'),
'Assets/GameResource/Art':('WindwardStickers等贴纸原图/表现素材','保留；可讨论与Windward/Stickers统一，先区分源图与运行数据'),
'Assets/GameResource/Mechanisms':('Carriers/Original等机关载具来源Prefab','待逐项查依赖；不能因Original删除'),
'Assets/GameResource/TableSources':('配置表CSV/TSV源数据','保留；对应Game/Table的定义和生成产物'),
'Assets/GameResource/Levels':('原资源迁出后的空目录','空目录候选；本轮不删'),
'Assets/Editor':('Ember已部署模板登记','保留；官方身份/部署记录'),
'Assets/Ember':('Ember编辑器本地配置：本地化、UI库/契约等','保留；不是PackageCache的复制品'),
'Assets/Packages':('Odin Inspector的项目内Config目录','保留；不是根Packages的重复包目录'),
'Assets/Plugins':('Odin Visual Designer等项目配置','保留；不能与UPM包仅按名称判重复'),
'Assets/Resources':('Ember调试/性能配置等动态资源','保留；按加载键使用'),
'Assets/Settings':('URP渲染管线/Renderer、Volume与Build Profiles','保留；项目设置/场景依赖，非纯缓存'),
'Assets/TextMesh Pro':('第三方TMP资源、示例与文档','示例可单独讨论；核心资源/许可证保留，先查引用'),
'Assets/Scenes':('SampleScene等模板示例Scene','待确认候选；非Windward正式内容，尚未完成依赖审计'),
'Assets/TutorialInfo':('Unity模板介绍脚本、图标、样式和布局','待确认候选；先查Readme及编辑器引用'),
'Packages':('UPM依赖声明manifest和精确解析锁文件','保留；删除会改变项目依赖状态'),
'LocalPackages':('本地Unity MCP包维护源，manifest以file路径实际依赖','保留；不能当缓存或安装残留删除'),
'ProjectSettings':('项目正式设置及Ember模板比较/升级基线','保留；不是全部可重建缓存'),
'ProjectSettings/EmberTemplateBaseline~':('模板部署比较/冲突恢复基线，含原文件副本','保护；不按重复文件/旧.bak删除'),
'UserSettings':('本机布局、编辑器偏好','可重建但会丢个性设置；先备份，不优先移动'),
'Migration':('Mountain迁移提取记录、原Scene/Prefab/Tilemap/检查点等来源数据','保留；与参考图互补，不是运行关卡重复品'),
'Tools':('提取、构建、补丁、保护检查、历史输入驱动和证据整理脚本混合','优先拆现用/历史/来源工具；335文件不等于335个现行入口'),
'docs':('设计、实施、证据和完整网页工作台工程混合','建议先分文档与工具工程，再区分当前入口与历史'),
'docs/design':('现行设计/规划入口及历史设计依据','保留；通过索引标状态，不以日期批删'),
'docs/design/implementation':('设计侧技术实施规划/接口与未来任务','保留；与实施流水目录docs/implementation不同职责'),
'docs/implementation':('项目实施接续、清理审计、制作回执和测试证据','保留；可建立当前入口+按专题历史索引'),
'docs/implementation/evidence':('成功/失败原件、截图、原始JSON、采用与编译/输入证据','保护；体积大不构成删除依据，可规划离线证据归档'),
'docs/implementation/room-production':('逐房制作计划、阶段回执与稳定身份记录','保留；不是重复关卡资产'),
'docs/Tools':('网页工具源码、冻结数据、独立Git历史、依赖和产物','适合归类至专门网页工具根；迁移要修启动与文档链接'),
'docs/Tools/RoomTerrainLabMiaoda':('现行网页工作台本地源码；Node依赖与日志另分','源码/冻结数据/锁文件保留；node_modules/logs另审'),
'docs/Tools/RoomTerrainLab':('旧Sites源码与冻结基线；Start-Lab.cmd实际打开现行妙搭页面','保留来源；node_modules、dist可单独列再生成候选'),
'docs/Tools/RoomOverlapLab':('几何/重叠讨论工具','辅助设计用途；保留或专题归档'),
'Builds':('Windows64历史专项构建、测试包和伴随产物','最大空间项；逐包查manifest/证据/复现用途后归档或删'),
'.utmp':('备份、冻结快照、失败草稿、旧原件与审计输出','保护；先做保留期限/归档索引，不能整体删'),
'.utmp/level-cleanup-approved-20261110-195753':('刚执行清理的原件/meta/源码/设置及短路径证据镜像','当前回退包；明确保留，不能再当临时文件清理'),
'Library':('Unity包/导入/编译缓存，以及本项目放入的测试数据/截图/备份','必须拆用途；不能整体按缓存删'),
'Library/PackageCache':('UPM已解析包缓存，含正式框架规范','当前只读；不修改、不在打开Unity时直接清理'),
'Library/Artifacts':('Unity导入产物','再生成缓存候选；关闭Unity后按明确范围讨论'),
'Library/Bee':('Unity构建/编译中间缓存','再生成缓存候选；不与Build历史证据混同'),
'Library/ShaderCache':('Shader编译缓存','可重建缓存候选；清理会重新编译'),
'Library/PlayerFormalAcceptance':('正式流程的隔离测试存档/运行目录','保护测试进度与来源；不并入普通缓存'),
'Library/PlayerLevelAcceptance':('关卡加载/死亡/续玩截图等证据','保护证据；可另列迁出Library方案'),
'Library/WindwardS4':('S4隔离测试记录/备份','保护来源，归档候选'),
'Library/WindwardS5':('表现更新前备份','保护来源，归档候选'),
'Library/WindwardS6':('结局/UI/PlayerDataConfig原件与历史','保护来源，归档候选'),
'Library/WindwardS8':('构建/差量验证证据','保护证据，归档候选'),
'Logs':('Unity编辑器/导入/包管理等日志','已关闭会话日志可列候选；有失败依据者先归档'),
'Temp':('Unity当前会话临时状态','会话结束后再讨论清理；运行中不删'),
'.git':('主工程版本历史、对象及索引','保留原位，不手工清理'),
'.agents':('项目Skills维护源与执行规范','保留原位；不是模型缓存')}
def role(p):
 if p in roles:return roles[p]
 if '/node_modules' in p:return ('网页npm依赖安装目录；按锁文件重装','再生成候选；服务停止后再列具体清单，不升级锁文件')
 for root in sorted(roles,key=len,reverse=True):
  if p.startswith(root+'/'):return roles[root]
 return ('需按所属目录及引用进一步确认','用途待确认，不据名称删除')
rows=[]
selected=set(roles)|{k for k in D if k.count('/')<=1}|{k for k in D if k.startswith('Assets/Game/Module/') and k.count('/')==3}|{k for k in D if k.startswith('Assets/Game/Development/Windward/') and k.count('/')==4}|{k for k in D if k.startswith('docs/Tools/') and k.count('/')==3}
for p in sorted(selected&set(D)):
 x=D[p];purpose,action=role(p);rows.append({'path':p,'physicalFilesIncludingMeta':x['files'],'metaFiles':x['metaFiles'],'nonMetaFiles':x['files']-x['metaFiles'],'logicalBytes':x['bytes'],'displaySize':size(x['bytes']),'purpose':purpose,'discussionSuggestion':action})
with (O/'annotated-directory-catalog.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
rootrows=[]
for x in S['topDirectories']:
 p=x['path'];purpose,action=role(p);rootrows.append(f'|`{p}/`|{size(x["bytes"])}|{x["files"]:,}|{purpose}|{action}|')
important=['Assets/Game/Module','Assets/Game/Scenes','Assets/Game/UI','Assets/Game/Documentation','Assets/Game/Development','Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031','Assets/Game/Development/Windward/LevelAuthoring/IntegerGridV6_20261102','Assets/Game/Development/Windward/LevelAuthoring/Passability20261107','Assets/Game/Development/Windward/CanonicalArt20261104','Assets/Game/Development/Windward/AdoptedArt20261105','Assets/Game/Development/Windward/OriginalRoomReferences20261109','Assets/GameResource/Windward/ArtAtlases','Assets/GameResource/Windward/Art','Assets/GameResource/Windward/Tiles','Assets/GameResource/Windward/Shared','Assets/GameResource/Resources','Assets/GameResource/Player','Assets/GameResource/TableSources','ProjectSettings/EmberTemplateBaseline~','LocalPackages']
details='\n'.join(f'|`{p}`|{size(st(p)["bytes"])}|{role(p)[0]}|{role(p)[1]}|' for p in important)
tree='''Windward/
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
'''
text=f'''# 项目文件视图与用途 · 清理后快照

工作目录：`C:/Users/wuyu/My/Windward`。快照时间：{S['snapshot']}。

本轮只读取文件/目录和既有接续，新增本目录说明和统计。**未移动、删除、重命名文件，未修改Unity资产、代码、设计JSON或配置，未启动Unity试玩或编译。** 下文用于下一步讨论，不是新的删除授权清单。当前地图状态依据[已完成清理](../level-cleanup-execution-20261110/README.md)。

## 先区分四种东西

1. **当前游戏内容和依赖**：Assets内的33份Room/Scene、流程代码、Prefab、图集、规则和配置，保留。
2. **开发与制作工具**：编辑器代码、网页工作台、工具脚本、模板文档；现用与历史需要分开标识。
3. **来源和证据**：Mountain参考/提取数据、采用与失败/成功记录、回退包；与旧可玩地图不同，保留来历。
4. **再生成产物**：部分Unity缓存、网页依赖、构建输出和日志；需从混合目录拆出来分析，不能按整个Library/.utmp/docs删。

## 带用途的文件树

树为阅读视图，省略大部分.meta和同类文件；名称列举不代表每项均可移动。完整目录及大小见[带用途目录表](annotated-directory-catalog.csv)。

```text
{tree}```

## 顶层目录与实际体积

扫描共{S['total']['files']:,}个物理文件，约{size(S['total']['bytes'])}，其中.meta {S['total']['metaFiles']:,}份。大小为逻辑字节，不是实际磁盘分配量；不沿目录联接/符号链接，本次跳过链接{len(S['linksSkipped'])}、读取错误{len(S['errors'])}。统计排除本轮报告及审计输出，生成报告后数量会略有增加。

|目录|逻辑体积|物理文件（含meta）|作用|讨论建议|
|---|---:|---:|---|---|
'''+ '\n'.join(rootrows)+f'''

`Assets`实际8,200个非meta文件，和上轮Unity导出的8,200导入资产文件数量吻合；含文件/目录meta后为17,165个物理文件。不是17,165份地图。当前33份Room和83张Scene的职责见清理接续，不重新以文件数量推断关卡版本。

## 当前内容重点路径

|路径|体积|具体用途|建议|
|---|---:|---|---|
{details}

森林29种、岩石、深土、枝叶等带日期的目录，仍有当前画笔/素材登记和场景引用。此前已删旧地图不等于这些日期目录也过期。当前美术分布于GameResource/Windward和Development/Windward的多个目录，值得归类，但移动要保持GUID/meta，并处理动态加载、catalog、代码常量、Scene/Level字符串和工作台入口。

## 四个体积大户分别是什么

**Builds：{size(st('Builds')['bytes'])}。** Windows64有多个历史专项包，每包约数百MiB。它们不是Unity编辑源；上轮32房采用/清理没有重新打包，不能把其中任一exe默认当成当前最新游戏。下一步按构建manifest、验证记录、独有截图/日志逐包标“保留复现/离线归档/可再构建”，再列确切删除清单。

**.utmp：{size(st('.utmp')['bytes'])}。** 最大单包为刚完成的清理回退包，约{size(st('.utmp/level-cleanup-approved-20261110-195753')['bytes'])}；另有模板冲突恢复、写回前原件、Skill生命周期及旧布局快照。现在部分历史文档已直接链接这些原件。移动/删除会影响回退和来源链接，应先索引及制定保留规则，不整体清空。

**Library：{size(st('Library')['bytes'])}。** PackageCache、Artifacts、Bee等是Unity缓存；`PlayerFormalAcceptance`存放隔离测试进度，`PlayerLevelAcceptance`含截图，`WindwardS4/S5/S6/S8`含原配置/Prefab备份和验证资料。证据应先保全并迁出后才能将剩余部分按缓存讨论；本轮不修改PackageCache。`PlayerDataCache/Win642`是Unity按平台组织的缓存目录，不能仅因名字带Player就与上述存档混为一类。

**docs：{size(st('docs')['bytes'])}。** 其中evidence约{size(st('docs/implementation/evidence')['bytes'])}，网页工具约{size(st('docs/Tools')['bytes'])}。两套网页node_modules合计{size(st('docs/Tools/RoomTerrainLab/node_modules')['bytes']+st('docs/Tools/RoomTerrainLabMiaoda/node_modules')['bytes'])}；RoomTerrainLab旧站dist约{size(st('docs/Tools/RoomTerrainLab/dist')['bytes'])}，Miaoda日志约{size(st('docs/Tools/RoomTerrainLabMiaoda/logs')['bytes'])}。因此docs的文件数/体积不能理解为“文字文档重复”。上轮删除的是批准的Miaoda dist，当前旧站dist属于另一个路径，未被那份清单覆盖。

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

`Assets/Game/UI/GamePages.cs.bak`与当前GamePages.cs字节不相同，并且被Git跟踪，先比较差异再决定归档或删。另一份同名bak在`ProjectSettings/EmberTemplateBaseline~`内，是模板基线的一部分，保护。清单见[备份样式文件](backup-like-files-to-review.csv)。根Windward.slnx也被Git跟踪，不能与未跟踪的生成csproj一并视为垃圾。

若以后决定物理归类，可考虑把现行关卡统一放入`Assets/Game/Levels/Windward/`，关卡测试放独立Review/Trials根，运行美术统一至`Assets/GameResource/Windward/`，网页工程从docs/Tools分到专门工具根。**这仅是位置讨论，不是实施方案**；Unity部分必须另出逐资产旧→新路径、GUID/字符串/Build/工作台依赖和回退清单，冻结设计JSON保持原内容，正常玩法与正式路线保持。

## 当前入口和统计文件

- 正式地图/测试/来源边界：[清理执行接续](../level-cleanup-execution-20261110/README.md)。
- [重点目录职责CSV](annotated-directory-catalog.csv)：可排序筛选路径、大小、meta数、用途和建议。
- [所有目录统计CSV](directory-statistics.csv)：不裁掉备份/构建/依赖目录，可继续从某个分支细分。
- [完整文件元数据](files.json.gz)：逐路径大小、后缀、修改时间；时间仅作快照，不作有效版本判断。
- [扫描摘要](scan-summary.json)：顶层大小、100个最大文件、排除与错误。

本轮仅文件系统视图，不声称重新完成Unity引用审计或玩法验证。要删除或移动任何候选，先按选定分支细化清单，不能把本页的用途分类当删除授权。
'''
(O/'README.md').write_text(text,encoding='utf-8')
# Standalone annotated tree for quick viewing.
(O/'file-tree.txt').write_text(tree,encoding='utf-8')
print(json.dumps({'annotatedDirectories':len(rows),'view':'README.md','tree':'file-tree.txt','totalGiB':S['total']['bytes']/1073741824},ensure_ascii=False))
