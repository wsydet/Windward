> **文档角色校正 · 2026-11-11**：保留A/B已完成的精确替换和碰撞证据；资源位置、旧图依赖与清理状态由后续记录更新。原C/D候选不因本页自动获准执行。 [对应后续记录](../../../../implementation/art-relocation-and-route-20261110/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

# 美术引用替换方案与接续记录 · 2026-11-10

最新状态：**A和B均已执行，MushroomForest主体层636/636格全部使用新版图集，旧源实际引用0、缺失Sprite 0**。A迁移148格，B迁移24格；此前已是新版的464格保持。B碰撞/布局/显示验证通过，见 [B批实施与回退记录](../../../../implementation/art-replacement-plan-20261110/batch-B/implementation.md)；[A批记录](../../../../implementation/art-replacement-plan-20261110/batch-A/implementation.md)保留。C/D均未执行，旧资源未删除。设计JSON、布局、碰撞、机关、能力、稳定身份、连接及正式路线绑定保持。下方原始统计与JSON导出为A执行前的盘点快照，不能当成当前残留数。

## 结论与优先批次

实施前，MushroomForest 主体层实际有172格、39个Tile引用旧PNG；这39个Tile的全部fallback/规则所需Sprite均在现有新图集中找到了完整像素和显示几何相同的切片。早期13格只是实例，此处172格是逐格解析结果。当前新atlas catalog标明sourceArtUnchanged=true，新版包含原像素重新打包，并非所有资源重画。

|批次|精确范围|建议|授权状态|
|---|---|---|---|
|A|MushroomForest主体层32个EmberTerrainTile、148格|只替换fallback和规则Sprite引用；保留原规则、身份、group、anchor、尺寸和physics；不套用整块新规则Tile|已执行并通过本批引用/显示验证|
|B|同层7个原生SourceTile、24格|像素/几何已匹配，但旧Sprite有物理轮廓、新Sprite没有；新建本房间兼容切片及Tile副本，保留物理轮廓和全部Tile属性，仅切换列出的格位引用|已执行，显示及碰撞一致性验证通过|
|C|其他最新采用内容Scene旧图引用|已有逐Sprite目标和逐Tile入链清单；匹配不完整、危险/平台/招牌分片、辅助碰撞图暂保留，不能整图替换|本轮仅核查，待逐项确认|
|D|旧源图与历史Tile删除|A/B执行后仍有Legacy、历史地图、其他房间、工具和来源依赖，必须重新走清理依赖审阅|没有删除授权|

优先审阅 [MushroomForest主体层39项清单](../../../../implementation/art-replacement-plan-20261110/mushroom-main.md)。其他旧图片共22张的逐项结果见 [旧图对应与缺口](../../../../implementation/art-replacement-plan-20261110/old-textures.md)。这22张仅是当前32个内容Scene实际Tile赋值链中的旧纹理，不表示全项目所有旧美术都应迁移。

## 可复用的精确数据入口

- [逐资产替换方案](../../../../implementation/art-replacement-plan-20261110/asset-replacement-plan.json)：505个Tile完整路径、当前场景引用、全部已导入直接入链、分类、Mushroom主体实际格坐标。不是删除清单。
- [逐Sprite映射](../../../../implementation/art-replacement-plan-20261110/sprite-replacements.json)：371个旧Sprite的GUID:FileID、旧/新路径与名称、UV像素区域、像素等价目标、pivot/PPU/几何一致性、物理轮廓差异。空目标表示未找到登记等价资源；裁边匹配不允许直接重绑。
- [实际旧Tile格位](../../../../implementation/art-replacement-plan-20261110/old-tile-cell-uses.json)：逐格Scene、Tilemap FileID、坐标、Tile路径和旧Texture。来自真实Tile索引，不用m_TileSpriteArray缓存替代。
- [Unity Sprite元数据](../../../../implementation/art-replacement-plan-20261110/sprites.json)、[Unity网格](../../../../implementation/art-replacement-plan-20261110/sprite-meshes.json)、[逐Tile原始分析](../../../../implementation/art-replacement-plan-20261110/tile-replacement-analysis.json)、[查询路径](../../../../implementation/art-replacement-plan-20261110/sprite-input-paths.json)：只读MCP导出与离线像素比较依据。
- [源文件与meta保持检查](../../../../implementation/art-replacement-plan-20261110/source-unchanged.json)：619份相关资产及其meta，与前轮完整清理盘点SHA基线比对均一致（1238项文件哈希）；说明本轮未修改这些源资产，不代替未来实施后的验证。

新图集来自 `Assets/GameResource/Windward/ArtAtlases`，规范目录为 `Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json`。旧图同像素映射按真实GUID与Sprite FileID定位，不能用名称近似、时间或目录名称推断。完整RGBA区域尺寸和哈希一致，且本地vertices/triangles、pivot、PPU一致；全部选定精确目标的UV相对区域方向也一致。透明边裁切后相等单独标记；未登记的子区域拼装不签为直接对应。

最初只读盘点没有打开/保存关卡Scene或运行动态规则；后续A/B实际加载与迁移验证见各批记录。原始盘点的Sprite覆盖全部规则表包括当前邻域未选项；格数包含停用图层，不代表全部可见像素。505个Tile中102个可准备精确美术重绑，137个有精确切片但Sprite物理轮廓差异，264个匹配不全或无匹配，2个为保留辅助图。当前实际碰撞行为仍取决于TilemapCollider、独立碰撞层等；为了守住不改碰撞边界，不因Renderer停用或肉眼看不见而忽略Sprite物理差异。

## 确认后的实施约束、验证与回退

实施前重查Unity Play/Trial/清理/编译/域重载状态与未保存场景，重新比对清单文件和meta哈希。若用户继续编辑过任何目标，则重新核查，不覆盖后来的工作。最初盘点MCP读图时处于Edit、没有编译，未启动Play/Trial、未恢复旧档；现存恢复失败状态文本没有清除。

A只改32个既有资产的Sprite引用；32项的导入资产直接入链当前只指向该采用Scene。B不能原地修改共享SourceTile：其历史及其他房间入链已列入JSON，使用新的本房间副本。B所列新增路径现已完成创建，具体文件与GUID见B批记录。新增资源必须生成新GUID，原GUID/meta保持；不把已有规范图集的导入物理配置全局修改。保持所有格坐标、cell矩阵/颜色/flags、Tilemap及父链Transform、anchor、sorting和GameObject状态；不改变碰撞/机关组件及参数，不重新执行规则生成/关卡规范化/整房位移。

执行前按当前相对路径备份32个规则资产及meta、MushroomForest Scene及meta到 `.utmp/art-reference-approved-<批次>/before/`，生成SHA清单；B另记录所有新增文件/GUID。仅在确认B后备份和改该Scene。原失败/成功证据、批准JSON、工作台入口、Legacy路线资产均不覆盖。

实施验证应通过Unity MCP进行：导入后核对全部目标Sprite可解析、缺失引用为0、整个规则表除Sprite引用外无差异；A的physics不变；B兼容Sprite的每条物理多边形、PPU/pivot/mesh与原件一致、Tile collider/transform/color/flags不变；所有格坐标、排序、父链和非美术序列化字段不变。固定编辑态渲染对比只验证图像效果；不把历史通关证据用于本轮签收。若需要任何C#改动，必须另纳入明确范围并按包内正式编译规范主动请求重编译，确认完成/域重载后读Console；纯文档本轮无需编译。不得为视觉核对重启FlyingMantis/TravelWithMantis试玩，不代签JumpMushroom自测。

回退仅恢复该批准批次的原资产与原meta、原Scene；B先确认无新入链再移除本批新增资源及meta，通过MCP刷新检查GUID及引用。禁止整仓回滚、恢复旧进度、删除原图或重写正式路线。任何碰撞/几何不等价或范围外差异都停止该项并回退。

## 接续顺序

先读本页，再读主体层清单和逐Sprite映射。前轮 [清理盘点](../art-cleanup-20261110/README.md)、[旧图说明](../../../../implementation/art-cleanup-20261110/old-texture-clarification.md) 继续有效；本轮172格全量与对应关系补充其早期举例，不把旧清理候选自动升级为已授权删除。最新实际完成记录：A批32份规则Tile已迁移；B批新增1张独立兼容图集和7个本房间Tile副本，Scene仅主体Tilemap的7个Tile资产GUID引用变化（覆盖24格），其他所有Scene内容保持，所有既有meta保持。主体层636格均来自新版图集。其他图层仍有294格旧图与636格Renderer停用的辅助图；C/D未执行，旧资源未删。详见B批记录；没有新增玩法或通关验收结论。
