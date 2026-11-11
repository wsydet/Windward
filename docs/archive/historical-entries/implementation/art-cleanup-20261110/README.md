> **文档角色校正 · 2026-11-11**：历史美术/中间版本盘点。后续正式采用、共享迁出和旧资产清理已执行；本页原Legacy保留、未删等表述不代表现在。 [对应后续记录](../../../../implementation/level-cleanup-execution-20261110/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

> **清理已执行（2026-11-10）：** [最终执行、验证与回退记录](../../../../implementation/level-cleanup-execution-20261110/README.md)。已按批准清单删除旧资产与缓存；当前32房及Approach保留，Approach独立查看入口已修复并实启验证。本文是清理前历史快照，不再重复执行旧清单。

> **最新清理提案（尚未执行）：** [32房＋FallingMantisApproach完整删除清单](../level-cleanup-manifest-20261110/README.md)。按当前GUID/实际引用重新列出旧地图、共享依赖及旧工具处理项，等待确认后统一执行。本页历史清单不能按旧路径叠加执行；Approach现有Review入口已查出Graph断配，修复方案已另列，尚未修复。

> **后续实施：** [资源迁移、正式路线与旧图删除条件](../../../../implementation/art-relocation-and-route-20261110/README.md)。89份美术和1,229份共享瓦片已迁至新资源根，菜单已接当前32房；Approach保留，旧地图未删。本文和JSON为迁移前审计依据，不能按旧路径直接执行清理，须先用迁移清单定位GUID并重查入链。

# 以最新采用关卡为准的美术引用核查与删除提案

日期：2026-11-10。用户授权本轮核查并列清单，**等确认后再删**。本轮只写docs；未删除、移动、重命名资产或临时文件，未改正式路线绑定，未改设计JSON/关卡内容，未启动Play或恢复旧档。此专项接续[地图版本总索引](../map-inventory-20261110/README.md)，不重新采用或重放任何地图版本。

## 核查基准与结论

关于“新版规则瓦片为什么仍有旧图引用”，另见[旧路径、新图集与实际原纹理残留的逐层澄清](../../../../implementation/art-cleanup-20261110/old-texture-clarification.md)。该补充核对了实际格子的Tile来源，区分背景/装饰/平台/辅助碰撞与主体层残留；没有修改或扩大删除批次。

以 `ConnectionClosure20261031` 的序章4房、森林18房/20边、山顶10房，共32份当前节点资产和实际内容Scene为主基准；VeryClose读取Room实际指向的ReturnSeamR2版本。Flying/Travel虽暂缓、Jump留用户自测，均在保留范围。Approach退出活动图但按先前决定单独保护；山顶FW候选及最新严格测试入口仍保留，不更改验收资格。

已经更新瓦片美术，不等于旧日期目录已经整体失效。当前关卡仍有到 `Levels/Windward/Tiles`、`TerrainRules20261102`、`Forest29_20261104` 以及 `NewTileScenes20261105` 内资源的真实引用。当前Canonical素材目录的library.unityRoot也仍指向Forest29等日期目录，部分同路径资产已是图集更新后的版本。**不按“旧名字/预览目录”删除这些仍在使用的文件。**具体引用链见[保留美术与逐房结果](../../../../implementation/art-cleanup-20261110/preserved-art.md)。

正式MenuCatalog仍进入原Legacy三章。用户已要求绑定不动，因此三章场景、配置和所需资源都作为另一组保留根，而不是因不属于最新逐房编辑源就列删。素材画笔/登记目录、Resources动态加载、当前隔离测试、来源对照分别补充保留根。

## 阅读具体清单

建议先看[四个可优先审阅批次](../../../../implementation/art-cleanup-20261110/approval-batches.md)及其[逐文件确认数据](../../../../implementation/art-cleanup-20261110/approval-batches.json)：R1为274份未使用派生Tile（含meta约0.56 MiB），R2为218张旧预览（含meta约15.98 MiB），R3为10份缓存（约0.31 MiB），R4为289份妙搭dist输出（约1351.04 MiB，执行前仍须检查服务占用）。这些都是未执行的确认范围，不把确认R1/R2扩大到整目录。

完整提案另有62项仅可成组处理、5147项有引用/工具目录线索而暂不能直接删；1718项因证据/采用记录而保留。特定目录的代码线索保持保守状态，不能等同于每个文件都有确定调用；泛用Assets/Development目录枚举已排除这种误判，精确路径与线索分开登记。

| 文件 | 内容 |
|---|---|
| [删除候选逐文件表](../../../../implementation/art-cleanup-20261110/deletion-candidates.md) | 按D1旧美术、D2中间地图、D3旧预览、D4缓存、D5构建输出分组，逐行完整路径、GUID、meta与引用阻塞 |
| [delete-manifest.json](../../../../implementation/art-cleanup-20261110/delete-manifest.json) | 上表的完整执行前核对数据：文件SHA256/大小、meta路径/SHA、提案内外资产入链、代码/网页/记录引用、资格状态 |
| [保留美术与逐房结果](../../../../implementation/art-cleanup-20261110/preserved-art.md) | 32房各自用到的资源，以及看似旧资源仍在使用的实例链 |
| [kept-art.json.gz](../../../../implementation/art-cleanup-20261110/kept-art.json.gz) | 每份保留美术的GUID、SHA、保留原因和一条从保留入口出发的引用链 |
| [证据引用保留表](../../../../implementation/art-cleanup-20261110/evidence-holds.md) | 未用于保留运行/编辑入口，但仍被证据直接链接的文件，不在可删提案内 |
| [中间地图套系与阻塞](../../../../implementation/art-cleanup-20261110/intermediate-maps.md) | 逐套中间地图的资产/Scene数量及应先复核的旧工具调用线索；目录本身不是递归删除目标 |
| [summary.json](../../../../implementation/art-cleanup-20261110/summary.json) | 各组数量、体积、状态及核查边界 |
| [roots.json](../../../../implementation/art-cleanup-20261110/roots.json) | 本轮全部保留根、编辑器目录和代码字面路径 |
| [scene-art-usage.json](../../../../implementation/art-cleanup-20261110/scene-art-usage.json) | 每个当前内容Scene的全部美术依赖路径和类型统计 |
| [verification.md](../../../../implementation/art-cleanup-20261110/verification.md) | 指纹、来源、链接、Unity状态与无资产修改结果 |

状态必须分开阅读：

- **isolated-candidate / 独立候选**：未落入保留集合，未发现当前Unity入链及本轮识别的代码/网页/记录路径引用；可提交用户确认。本轮并未实际删除后重开验证，不冒充“删除验证通过”。
- **batch-only / 成组候选**：仍有提案内其他旧资产引用；必须与那些入链一起处理。删除一张旧Scene后可能释放一组专属Tile/纹理，不能先单删叶资源。
- **conditional-not-ready / 暂不能删**：仍有提案外资产、代码路径或网页源引用。清单给出具体引用方；需先退役旧入口/修正引用并另列变更范围，再复核删除资格。不是确认整个D组就能直接执行。
- **conditional-service-check**：可再生成的网页dist，但删除前需确认没有本地服务使用并完成整包备份。
- **evidence-linked-hold**：现有文档/验证记录直接引用原文件，移到独立保留表；需先保全证据再重新讨论清理。

目录本身的.meta、未列的源图集、原始设计/批准文件、失败与成功证据、`.utmp`历史回退与用户存档没有被隐式纳入删除范围。也没有把“无场景引用的材质库备选图形”当垃圾：现用画笔仍可动态选择的Tiles/Materials库已保护。

## 方法与证据强度

1. Unity MCP只读导出全部17464个Assets导入文件的类型、GUID与直接依赖，并重新读取4516份地图业务资产字段。未打开/保存关卡内容场景。
2. 从32个实际内容Scene和Graph/Room出发计算完整依赖链，追到Tile/规则、Sprite/Texture、Prefab、材质/动画。切片按其所属真实资产文件处理，不删除仍有任意切片被使用的整张图集。
3. `GetDependencies`不会自动追踪场景字符串，另补Level._scenePath、Room._contentScenePath、序列化路径及.meta导入引用，保护正式Legacy和动态Scene加载。
4. 检查WindwardCanonicalArt、RuleTerrainAuthoring、TerrainSuites、LayeredDecorations等当前画笔源码及JSON目录；按登记材质的完整种子/变体库保留，不把尚未摆入地图的有效素材判废。Assets代码字面路径/GUID、Tools脚本、网页和文档路径另行交叉核对。
5. 美术文件、中间地图及旧缩略图都检查删除提案之外的入链；源图/对照/批准记录不因“看起来重复”列删。静态分析不能穷举任意反射、字符串拼接或未知外部调用，疑点保持条件项。

本轮“旧版/替换”来自已采用Graph与目录/脚本责任及实际引用差异，不声称通过文件名就证明图像像素等价。当前Scene可能仍保存停用或旧序列化引用；只要引用仍在，就保留，未为了扩大删除清单清洗Scene。

当前导入的RoomPreviews实际323张，34张在保留依赖内、289张在保留集合外。上轮1958张统计覆盖了备份路径，不能理解成Assets里1958张当前预览。289张均找到现存同SHA证据副本；其中218张无保留入链列入R2，61张须随旧资产成组处理，10张有Markdown/HTML直接链接仍保留。对应表见 [preview-evidence-copies.json](../../../../implementation/art-cleanup-20261110/preview-evidence-copies.json)；这些副本现被明确列为证据保留项，未来清理.utmp时也不能顺手删掉它们。

较大的原始导出和完整入链已用gzip保存；同名.json若为小型指针，会给出实际.gz文件名和校验信息，数据没有丢弃。审计脚本能够读取这类指针。人读入口优先用本页、approval-batches和deletion-candidates，无需展开所有原始导出。

## 确认后的执行顺序与回退

本次所有项都未执行。建议先审阅独立候选和缓存；中间地图及其专属资源按依赖成组审阅；有阻塞引用的项先不删。前一轮C1相当于本轮D4 Python缓存，C2相当于D5妙搭dist，两轮清单不得重复执行。

真正执行前必须重新核对Play/Trial/清理/编译/未保存场景，核对本轮清单的源文件和.meta SHA；任一文件变化就暂停该项并重新审阅，不能凭本清单覆盖用户后来的修改。无此轮删除授权时不进行后续动作。

确认范围后，先将将删文件与.meta按原相对路径备份到 `.utmp/art-cleanup-approved-<批次>/` 并生成逐项SHA清单，保护当前未提交版本，不依赖Git HEAD。Unity资产通过MCP调用正式AssetDatabase删除入口处理配对，不手工拆meta；普通构建缓存才按具体文件路径删除。不得递归清空未逐项列入的父目录。

若需同时移除旧工具硬编码/预设，先另列精确源码与引用修改并确认范围，再按正式MCP编译规范验证；本轮没有这样的代码变更授权或实施。纯资产删除后的导入/缺失引用检查和相关入口核对也属于下一轮执行验证，不在本轮预先签通过。

回退时恢复同批文件和原meta到原路径，再通过Unity MCP刷新核对GUID/引用；恢复本批明确源码/文档差异，不恢复整仓或旧进度。备份若与源同盘，工作目录变干净不等于已释放相同磁盘空间，备份保留/外移须另确认。

本轮“无入链”针对当前Assets及已识别的代码/网页/记录调用，不表示所有历史.utmp场景从未引用该文件。以后若恢复历史地图，要同时从本次清理备份取回它所需的派生资产与原meta；不能只恢复历史Scene而遗漏清理后的配套资源。

## 明确保留的来源与边界

`Assets/Game/Development/Windward/OriginalRoomReferences20261109` 的33房索引、97图、哈希及来源说明保留；`Migration/Mountain`、`docs/implementation/evidence/mountain-original-atlas-20261106` 与Mountain原工程只读保留。批准设计JSON、原失败与成功证据、真实存档、浏览器/云端草稿及大型性能采样不列为本轮临时文件删除目标。网页冻结rooms.json和当前采用unity-baseline.json不被覆盖或重导出。

首轮Unity核对为Edit/FrameworkScene、无活动Trial和清理；仍保留旧“编辑现场恢复失败”文本，本轮没有清除/重启它。纯报告不需Unity重编译；本次没有编译、试玩、构建、提交、推送、发布或升级。继续工作先读本页和最新剩余验证记录，不恢复旧会话、不重放整房位移。
