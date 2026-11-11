# MushroomForest 主体层逐项方案（A/B已完成）

最新结果：[B批实施记录](batch-B/implementation.md)。A的148格和B的24格均完成迁移并验证；主体层全部636格实际使用新版图集（旧源引用0、缺失Sprite 0）。以下39项与172格是实施前需迁移的部分，另外464格原本已用新版。其他图层旧图不属于A/B，不代表全房间/全项目已全部换新。

场景：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/MushroomForest_Content.unity`。Tilemap FileID `1342616013`，层路径 `forest/7665112017050687200/tilemap-6488386598775256825/Tiles`。

以下为实施前实际 `m_Tiles` → `m_TileIndex` → Tile GUID 的39个资产、172格，非旧Sprite缓存计数。此前13格仅为举例，不是全量。完整旧/新Sprite的GUID、FileID、UV区域、PPU、pivot、网格和物理轮廓见 [逐Sprite映射](sprite-replacements.json)；所有格坐标及入链见 [逐资产执行提案](asset-replacement-plan.json)。

|现有瓦片（完整路径见链接）|本层格数|旧源图|建议|
|---|---:|---|---|
|[2afb2f61-Source-255-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/0256c3a2/2afb2f61-Source-255-MushroomAdopt-A5000_7500.asset)|1|froest5.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2afb2f61-Source-258-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/3ef66ab8/2afb2f61-Source-258-MushroomAdopt-A5000_7500.asset)|2|froest5.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2afb2f61-Source-259-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/6a8e854e/2afb2f61-Source-259-MushroomAdopt-A5000_7500.asset)|1|froest5.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-353-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/ad038cae/2f13c1aa-Source-353-MushroomAdopt-A5000_7500.asset)|12|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-354-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/a5c42b76/2f13c1aa-Source-354-MushroomAdopt-A5000_7500.asset)|13|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-355-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/a771ca45/2f13c1aa-Source-355-MushroomAdopt-A5000_7500.asset)|14|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-357-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/7d28b2fc/2f13c1aa-Source-357-MushroomAdopt-A5000_7500.asset)|6|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-359-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/23f1dbb2/2f13c1aa-Source-359-MushroomAdopt-A5000_7500.asset)|11|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-360-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/29d5ace3/2f13c1aa-Source-360-MushroomAdopt-A5000_7500.asset)|11|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-362-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/b709c111/2f13c1aa-Source-362-MushroomAdopt-A5000_7500.asset)|1|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-384-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/871518e6/2f13c1aa-Source-384-MushroomAdopt-A5000_7500.asset)|1|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[2f13c1aa-Source-885-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/e32cbde9/2f13c1aa-Source-885-MushroomAdopt-A5000_7500.asset)|1|forest9.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-211-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/6f762be2/39da0e60-Source-211-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-212-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/1e109845/39da0e60-Source-212-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-213-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/d72b2ffe/39da0e60-Source-213-MushroomAdopt-A5000_7500.asset)|3|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-214-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/492f3ab7/39da0e60-Source-214-MushroomAdopt-A5000_7500.asset)|6|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-215-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/637c10b3/39da0e60-Source-215-MushroomAdopt-A5000_7500.asset)|4|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-223-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/f75513d3/39da0e60-Source-223-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-224-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/aa5b25e3/39da0e60-Source-224-MushroomAdopt-A5000_7500.asset)|4|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-226-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/c060d429/39da0e60-Source-226-MushroomAdopt-A5000_7500.asset)|6|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-234-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/86fa0b76/39da0e60-Source-234-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-247-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/3ad93678/39da0e60-Source-247-MushroomAdopt-A5000_7500.asset)|3|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-248-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/1fa033dc/39da0e60-Source-248-MushroomAdopt-A5000_7500.asset)|1|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-249-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/a8ea038e/39da0e60-Source-249-MushroomAdopt-A5000_7500.asset)|3|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-251-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/4b571575/39da0e60-Source-251-MushroomAdopt-A5000_7500.asset)|3|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-254-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/9e3eb5ef/39da0e60-Source-254-MushroomAdopt-A5000_7500.asset)|1|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-256-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/33d55ef3/39da0e60-Source-256-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-257-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/a3ad0853/39da0e60-Source-257-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[39da0e60-Source-361-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/b9b73bd4/39da0e60-Source-361-MushroomAdopt-A5000_7500.asset)|2|forest2.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[5259c224-Source-390-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/f0a6f14c/5259c224-Source-390-MushroomAdopt-A5000_7500.asset)|1|froest6 1.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[5259c224-Source-391-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/2a34a0a6/5259c224-Source-391-MushroomAdopt-A5000_7500.asset)|1|froest6 1.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[5259c224-Source-880-MushroomAdopt-A5000_7500.asset](../../../Assets/GameResource/Windward/Shared/EmberTerrainTile/bb0e00aa/5259c224-Source-880-MushroomAdopt-A5000_7500.asset)|24|froest6 1.png|A：仅重绑fallback/规则Sprite，保留全部其他字段|
|[SourceTile-1002.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-1002.asset)|3|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|
|[SourceTile-848.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-848.asset)|2|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|
|[SourceTile-893.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-893.asset)|1|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|
|[SourceTile-964.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-964.asset)|5|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|
|[SourceTile-965.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-965.asset)|4|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|
|[SourceTile-972.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-972.asset)|4|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|
|[SourceTile-983.asset](../../../Assets/GameResource/Windward/Tiles/SharedSource/SourceTile-983.asset)|5|froest7.png|B：新建本房间美术副本并保留旧Sprite物理轮廓；本格位只换Tile引用|

A组32个规则资产、148格。当前 `_physics=2` 为 Decoration，框架返回 ColliderType.None；保持 `_id/_connectionGroup/_version/_cellSize/_anchor/_physics/_color` 及所有 required/forbidden/priority/quarterTurns/mirrorX 不变，仅换 `_fallback` 与每条规则Sprite。通过整个规则表映射，不仅替换当前邻域选出的切片。32个规则资产的当前导入资产直接入链仅此已采用场景；不调用重新生成/规范化器。

B组7个Unity Tile、24格：`SourceTile-848/893/964/965/972/983/1002.asset`。这些共享Tile还被历史/其他房间引用，不原地改共享原件。现有ColliderType=1（Sprite），旧Sprite各有1条物理轮廓，对应新切片为0条。推荐在 `Assets/GameResource/Windward/ArtAtlases/Compatibility/MushroomForest/wood-legacy-physics.png` 建立7个与新版切片同像素、与旧Sprite同PPU/pivot/网格/物理轮廓的兼容切片；Tile副本建议放 `Assets/Game/Development/Windward/CanonicalArt20261104/ArtReferenceMigration/MushroomForest/Tiles/SourceTile-<原编号>.asset`，保留原Tile矩阵、颜色、flags与ColliderType，只让列出的24格指向副本。原件、原GUID、旧Scene和正式路线不动。上述B方案现已实施；新切片导入后物理轮廓逐顶点相同，完整验证见B批记录。不得通过删Collider或改Grid碰撞绕过。

|旧图|本层实际格数|新版对应（一个源图可对应多张新图集）|
|---|---:|---|---|
|Assets/GameResource/Levels/Mountain/Tile/froest6 1.png|26|forest-rock-29.png, shared.png|
|Assets/GameResource/Levels/Mountain/Tile/froest7.png|24|manual.froest7.wood-manual.png|
|Assets/GameResource/Mechanisms/Windward/Secret/forest2.png|48|forest1-29.png, manual.forest-moss-bright.png, shared.png|
|Assets/GameResource/Mechanisms/Windward/Secret/forest9.png|70|forest1-29.png|
|Assets/GameResource/Mechanisms/Windward/Secret/froest5.png|4|manual.forest-body-specials.png|

每个fallback和规则切片均已找到完整RGBA同尺寸像素匹配，且本地vertices/triangles、pivot与PPU一致；目标图集坐标变化是正常重打包。像素相等不等于已经完成Unity替换验收；最初盘点未改资产；随后A已完成32个Tile的Sprite引用迁移，B已创建7个兼容Tile副本并定点切换Scene内7个Tile GUID引用，既有meta保持，未运行试玩。
