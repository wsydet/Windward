# 当前关卡中“旧资源”的准确区分

2026-11-10，接用户追问补充。只读当前保存Scene、实际格子的Tile索引、Tile资产与源Texture依赖，未启动Play，未修改关卡、资源、规则或删除清单。这里的实例来自当前ConnectionClosure采用内容，不是拿正式Legacy三章的依赖代替当前关卡。

## 新规则瓦片不必然使用新纹理

规则Tile的.asset文件、它所引用的Sprite、Sprite所属PNG是三层。新建规则Tile可以继续引用原Sprite；反过来，旧日期目录中的Tile也可以已经改用新图集。不能把目录日期当作像素版本。

两个已核实的“旧路径、新图集”实例：

- `Forest29_20261104/Tiles/Manual-forest1.generated.v5.compound-open-left-notch-bottom-right-BounceAdopt-A5000_5000-JoinLegacy.asset` 实际依赖 `Assets/GameResource/Windward/ArtAtlases/forest1-29.png`。它是新图集链，不因Forest29目录日期就算未替换的老图。
- `NewTileScenes20261105/PrologueA/Tiles/Manual-000.asset` 实际依赖 `Assets/GameResource/Windward/ArtAtlases/manual.sign-family.png`；同目录Collision-Solid使用新shared.png。预览目录内的这类资产已被正式采用的内容Scene引用，目录名称不再代表其当前责任。

## 确实仍引用原纹理的实例

以下核对了实际格子引用的Tile资产及Tile纹理依赖，不仅检查Scene依赖表或旧Sprite缓存。数量是保存场景中的格子，不冒充本轮运行截图观察。

| 当前房间/层 | 实际旧纹理 | 已核实内容 |
|---|---|---|
| PrologueB，`tilemap-98832796526581223/Tiles`，WW_Background/order−3，保存状态启用 | `Assets/GameResource/Levels/Mountain/Tile/walls21.png` | 321格背景；例SourceTile-12本身有269格，Sprite仍来自该原图 |
| PrologueB，`tilemap-9106720002206319597/Tiles`，WW_WorldObjects/order−2，保存状态启用 | `Assets/GameResource/Levels/Mountain/Tile/sigh.png` | 12格物件；SourceTile-0/1等仍引用原Sprite |
| PrologueB，`tilemap-6514720500152962715/Tiles`，WW_TerrainDecor/order3，保存状态启用 | `Assets/GameResource/Levels/Mountain/Art/tile/grass22.png`、`Assets/GameResource/Levels/Mountain/Tile/grass 1.png` | 63＋21格草皮/装饰，未等同于主体地形 |
| MushroomForest，`tilemap-7013575665861214512/Tiles`，WW_TerrainDecor/order3，保存状态启用 | `froest7.png`、`froest4.png`、Secret/forest2.png、forest10.png | 197格装饰层；例SourceTile-763/787/785仍依赖原froest7.png |
| BetweenWallDandelion危险/平台层，保存状态启用 | `Assets/GameResource/Levels/Mountain/Art/Danger/ci.png`、`Assets/GameResource/Levels/Mountain/Art/Platform/platform.png` | 48格原刺与6格原平台的保存Sprite/Tile链；新版主体材质不代表这些原生对象已换图 |
| 原碰撞辅助Tilemap，例PrologueB和MushroomForest | `Assets/GameResource/Mechanisms/Windward/Secret/tempTile.png` | Renderer停用仍有辅助Tile引用；不能将其当成屏幕上正在显示旧图，也不能直接删除其依赖 |

此外，**主体层也不是全部只剩新图集**。MushroomForest 的 `tilemap-6488386598775256825/Tiles` 位于 WW_Terrain/order2，保存状态启用，实际格子至少包括以下三个原纹理规则资产：

| 实际规则Tile，均位于TerrainRules20261102 | 原Texture | 格子数 |
|---|---|---:|
| `2f13c1aa-Source-359-MushroomAdopt-A5000_7500.asset` | `Assets/GameResource/Mechanisms/Windward/Secret/forest9.png` | 11 |
| `5259c224-Source-390-MushroomAdopt-A5000_7500.asset` | `Assets/GameResource/Levels/Mountain/Tile/froest6 1.png` | 1 |
| `2afb2f61-Source-255-MushroomAdopt-A5000_7500.asset` | `Assets/GameResource/Mechanisms/Windward/Secret/froest5.png` | 1 |

同一主体层也有297格引用新版ConnectionPolicyV2的Manual-forest2_0派生资产，源为新shared.png；新旧链确实并存。这三个旧规则资产到底属于刻意保留的原过渡/隐藏区域效果，还是还应迁移的遗漏，不能单凭引用归为已确认缺陷，本次未下设计结论或替换它们。

## 对清理计划的影响

“已完成一轮新主体瓦片美术采用”与“全场景所有背景、装饰、物件、平台、危险、隐藏区和辅助Tile都彻底切到新图集”是不同的完成范围。前者有既有采用证据，后者当前引用并不支持。

原PNG及meta只要有上述保留链，就继续保留；R1的274份是已无保留依赖的派生Tile，不是274张源纹理。若以后决定统一残留外观，应先逐层决定哪些原像素要保留、哪些要替换，再改变Sprite/规则绑定并做对应验证，不能用删除来强迫替换。

`old-texture-layer-usage.json`另保留129个含原Sprite缓存的层记录，明确只作保存缓存盘点。规则Tile的Sprite缓存可能与当前规则源不同，所以不能把那个缓存表直接当作所有当前画面都在使用旧图的清单。本文实例额外检查了当前实际Tile和Texture来源，以免混淆。

## 2026-11-10 后续：完整逐项新版对应核查

[美术引用替换方案](../../archive/historical-entries/implementation/art-replacement-plan-20261110/README.md) 已补齐逐格和逐Sprite证据。MushroomForest主体层全量为39个Tile、172格旧图引用，本文三个资产13格只作早期举例；172格的所有fallback/规则切片均找到新图集同像素、同显示几何资源。其中32个规则Tile/148格可准备仅换Sprite引用，7个原生Tile/24格因Sprite物理轮廓差异单列兼容方案。其他旧图逐项匹配、缺口及所有现存入链均在新报告中。仅报告已完成，替换和清理未执行，待用户确认；不改正式路线或玩法。
