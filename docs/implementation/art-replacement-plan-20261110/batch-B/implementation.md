# MushroomForest B批实施与碰撞保持 · 2026-11-10

状态：**已执行；显示、Sprite物理轮廓、格位及整房间碰撞生成几何一致性验证通过。** 本轮明确授权执行B，不修改其他地图，不删除旧资源。本记录优先于早期B待确认记录；A历史证据保留。

## 实际处理

从新版 `Assets/GameResource/Windward/ArtAtlases/manual.froest7.wood-manual.png` 复制PNG像素到新建 `Assets/GameResource/Windward/ArtAtlases/Compatibility/MushroomForest/wood-legacy-physics.png`。两PNG字节相同；没有重画或从旧图裁切。新文件生成自己的GUID，原图及meta不改。通过正式 Sprite Editor Data Provider 配置7个切片，将旧Sprite的每条物理多边形换算到切片像素坐标写入新Importer的physicsShape，再Apply/SaveAndReimport，保证物理轮廓持久化到新meta，而非仅内存OverridePhysicsShape。

新切片保留旧切片尺寸、PPU、pivot、vertices/triangles及全部物理形状和顶点顺序。使用FullRect、Point、无mipmap/压缩的独立兼容图集，不改规范图集的全局碰撞配置。

为7个旧SourceTile各创建本房间副本，保存到 `Assets/Game/Development/Windward/CanonicalArt20261104/ArtReferenceMigration/MushroomForest/Tiles/`。副本与原件序列化文本仅 `m_Sprite` 一行不同，保留ColliderType.Sprite、矩阵、颜色、flags及其他所有属性。原7个共享Tile原件及meta保持，不影响其他地图。

场景 `Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/MushroomForest_Content.unity` 仅更新主体Tilemap（FileID1342616013）`m_TileAssetArray`内7个已验证资产GUID引用，覆盖24格。通过Unity MCP按备份SHA保护后定点更新有效引用，再同步导入并重新加载验证，没有用全Scene重保存来重写布局或旧缓存。整文件字节对比仅这7个GUID不同；所有格位索引、refCount、布局、矩阵、颜色、flags、排序、组件、机关、连接及其他字段原字节保持，Scene GUID/meta保持。

完整路径、旧新GUID与FileID见 [7份新Tile清单](created-tiles.json)，每项24格分布见 [批准清单](approved-assets.json)。没有移动、重命名或删除任何旧资源，没有修改正式路线、JSON、能力、存档、Mountain工程或PackageCache。

## 备份与新增文件

备份根 `.utmp/art-reference-approved-B-20261110/before/`：原7个Tile及meta、原Scene及meta、新图来源PNG及meta，共18个源文件；另保存修改前两份方案文档。[备份清单](backup-manifest.json)有逐文件SHA和备份路径，使用当前未提交原件，没有使用Git HEAD。

新增业务资源：1PNG、7Tile及各自meta；另5个新目录meta，共21个文件。逐路径和SHA见 [新增文件清单](new-files-manifest.json)，没有复用原资源GUID。新增Sprite的物理数据保存在PNG meta中，不另增运行脚本或组件。

## 验证结果

|项目|结果|证据|
|---|---|---|
|原切片与兼容切片|7/7的物理形状数量、每条多边形每个顶点及顺序完全一致；PPU/pivot/显示网格/triangles完全一致|[Sprite物理核对](sprite-physics-verification.json)|
|Tile参数|7/7新副本与旧件只差Sprite引用，ColliderType.Sprite等其余字段一致|[Tile属性保护](tile-property-preservation.json)|
|24格实际加载|24/24引用新副本与新图集；所有格位、矩阵、颜色、flags、碰撞类型不变|[替换前](before-cells.json)、[替换后](after-cells.json)|
|整房间碰撞|28个Collider2D组件的启用/触发/偏移/材质等状态相同，全部生成Mesh的顶点/三角索引SHA相同；其中23个有生成几何|[前碰撞](before-colliders.json)、[后碰撞](after-colliders.json)|
|显示|相同固定视角、1600×960，像素差0、最大通道差0，已查看前后图|[验证摘要](verification.json)、[前图](before.png)、[后图](after.png)、[差值](difference.png)|
|Scene范围|仅主体层7个Tile资源GUID引用不同，其余整个Scene字节相同；没有布局或组件变化|[验证摘要](verification.json)|
|其他地图及原资产|对本轮执行前17,464个资产做SHA核对，既有资源仅MushroomForest Scene改变；全部既有meta保持；原Tile、其他Scene、A批和正式路线资产保持|[完整资源保护](all-assets-preservation.json)|
|结束现场|仅FrameworkScene且无未保存改动；没有Play/Trial/清理/编译/导入|[Unity末态](unity-final-state.json)|

通过Unity MCP完成Sprite导入、AssetDatabase资源刷新（compile=none）及重新加载真实内容Scene验证。无C#或代码生成改动，按包规范无需请求脚本编译；没有把资源刷新称为编译通过。Console前后无Error，保留相同两条既有MCP传输Warning。验证只覆盖本批美术、数据和编辑态物理几何一致性，不新增通关或人工体验验收；没有试玩FlyingMantis/TravelWithMantis或代签JumpMushroom。

## “是不是所有瓦片都换新了”的准确范围

**MushroomForest主体层是：636/636格均使用新图集，旧源实际引用0，缺失Sprite 0。** 其中原本新图464格，A迁移148格，B迁移24格。早期297格是其中一个新shared.png来源的数量，并非原有新图总量。当前主体层实际纹理：shared297、forest1-29 285、forest-rock-29 26、兼容木头24、forest-body-specials4。

**整张房间和全项目还不是。** 当前房间其他Tilemap仍有以下旧图，按授权未改：

|用途|实际旧源格数|显示状态|
|---|---:|---|
|装饰主层及其重叠层|197+4=201|Renderer启用|
|背景片段|7|Renderer启用|
|刺|82|Renderer启用|
|平台|4|Renderer启用|
|tempTile语义/碰撞辅助层|636|Renderer停用，不表示可见旧美术|

[当前房间逐层覆盖](current-room-art-coverage.json) 是本轮真实加载/Refresh后的Sprite纹理来源，不使用过期Sprite缓存推断。旧Scene缓存、其他图层与其他地图依赖仍可指向旧PNG，不能因此删除旧图。C批其他图层/房间迁移和D批清理仍未执行。

## 回退

若需要回退B，先核对Scene是否又被编辑：与本记录执行后SHA一致时，恢复B备份的原Scene及原meta，通过Unity MCP重新导入并核对24格回到旧Tile；如已有后续编辑，仅逆转已记录7个Tile引用，不覆盖整Scene。不要回退A、正式路线、其他地图或存档。

原7个Tile未改，无需恢复覆盖。新增资源若要移除，先按新增清单检查无入链，再通过AssetDatabase处理本批资源及meta；没有进一步授权不自动删。目录meta仅在该目录已空且仍无新内容时处理。回退前后的SHA和路径均保存在本目录，不能递归删除未列明目录。

文档consumer审计前后均为2,445项既有问题，本轮新增0项；strict因保留的历史问题返回非零。新增及修改文档本地链接检查无缺失。
