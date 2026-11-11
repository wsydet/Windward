# M2.01：森林18房19边差项与范围冻结

本项承接M1 8/8的限定实际证据，复用既有18房19边，不生成内容、不重建A/B、不重放历史108矩阵或M3的25项。此项完成的是静态范围冻结，M2.02—M2.06未运行。

从当前Unity资产读取的[source-snapshot.json](evidence/forest-m2-preparation-20261031/source-snapshot.json)与原F01—F19连接表逐项一致，节点18、边19、身份/端口不重排。完整路径、内容/Profile依赖、宽×高、检查点/显式依赖与SHA256见[frozen-gap-matrix.json](evidence/forest-m2-preparation-20261031/frozen-gap-matrix.json)。不是重新盘点整关代替实施。

| 边 | 真实声明 | 当前可复用范围 | 后续固定编号 |
|---|---|---|---|
| F01 | FirstStep Right/1 ↔ BrokenRoad Left/2 | R3同解锁会话反向真实通行；正向F完整路线仍待补 | M2.02 |
| F02 | BrokenRoad Top/0 ↔ JumpMushroom Bottom/0 | R3同解锁会话反向真实通行；正向F完整路线仍待补 | M2.02 |
| F03 | JumpMushroom Right/2 ↔ MushroomForest Left/3 | R2/R3真实解锁后的双向物理通行；整体后续路线另验 | M2.02 |
| F04 | MushroomForest Top/1 ↔ StandOnMantis Bottom/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.02 |
| F05 | StandOnMantis Right/1 ↔ BounceOtherWay Left/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.02 |
| F06 | BounceOtherWay Top/1 ↔ StickerBehind Bottom/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.02 |
| F07 | StickerBehind Right/1 ↔ FlyingMantis Left/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.02 |
| F08 | FlyingMantis Top/1 ↔ LonelySticker Bottom/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.03 |
| F09 | FlyingMantis Right/1 ↔ DandelionBounce Left/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.02 |
| F10 | DandelionBounce Top/1 ↔ Rest Bottom/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.02 |
| F11 | Rest Top/1 ↔ Crossroad Bottom/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.04 |
| F12 | Crossroad Right/6 ↔ BetweenWallDandelion Left/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.04 |
| F13 | Crossroad Right/3 ↔ PlatformlessJump Left/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.05 |
| F14 | Crossroad Left/6 ↔ TravelWithMantis Right/2 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.04 |
| F15 | Crossroad Left/0 ↔ FallingMantis Right/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.04 |
| F16 | Crossroad Left/4 ↔ TravelWithMantis Right/0 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.04 |
| F17 | Crossroad Right/1 ↔ WindAboveMantis Left/2 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.05 |
| F18 | WindAboveMantis opening-east-passage ↔ EndOfForest opening-west-passage | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.05 |
| F19 | PlatformlessJump Top/1 ↔ WindAboveMantis Bottom/1 | 历史旧几何/旧Legacy状态证据保留；不能自动覆盖当前FW白名单/完整路线 | M2.05 |

当前18房均为geometryVersion=0的旧接口，不能据物理通行把J05标准样板或J08存量规范化记完成。F18仍是一组两槽Opening/一条连接，固定长度迁移先做样板；Crossroad保持1×3身份，Travel双口单独记录。M/J接口与运行差项继续使用[共用矩阵](reconstruction-runtime-gap-matrix-20261031.md)。

正式能力入口列表为空，M4.03的前序授旗及章节能力衔接未接线。本批隔离F到真实训练牌的功能通过不证明正式取得F资格；后续M2入口仍须明确隔离/诊断范围，不自动填正式路线入口或采用候选。

M2.02前段主路、M2.03支线、M2.04分支、M2.05回环/竖井/宽口、M2.06保存继续/新轮与释放的具体检查已冻结。旧AllThemes的限定Editor/Windows/Player及原几何证据保留，必须核对内容/程序集/初态/输入/断言依赖一致才可复用，不自动套给新FW状态、完整路线或人工体验。F19现有资产声明不等于验收通过。

下一编号M2.02：先准备对应真实入口、输入与断言并主动MCP编译预检，再按新具体运行范围和耗时取得本批长测授权。当前没有发起M2长运行授权，也没有启动Play、构建、正式路线采用或存档迁移；旧M3暂缓保持。J线下一J04/J05，J05先于J08，新增J08-a—c、M4.04、M6.05保持。

本项只新增本回执和证据、更新计划及主文档台账。回退时将这些新增文件归档，对照R3的before原字节只撤本项台账差异，保留M1 R3结果和全部失败；不回到Git HEAD，不恢复旧场景/存档。
