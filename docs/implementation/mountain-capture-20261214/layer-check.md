# 2026-12-14 关卡与物件层级复核

正式蓝图包含 32 间房。检查依据为场景和 Prefab 的序列化值、网页绑定、改动前 Unity 截图。尚需由 Windward 编辑器重新导入、渲染和实跑。隐藏墙和前景保留原遮挡语义，荆棘沿用主体后绘制规则。

序章四间房各停用一个空隐藏墙并保留历史原版记录。08 将长平台上的蘑菇移到左上红标，按下方样板增加两格地形、实体碰撞和四块装饰。11 移除右下两行共 20 个荆棘格与对应伤害对象，保留更高一阶短刺。四张遮挡图依次对应 16、18、19、22。

森林 35 个机关和 6 张贴纸统一显示顺序，其中一台螳螂已在 Unity 物件层，仅调整网页。28 个既有物件保留，1 个停用蘑菇不恢复。山顶 10 个机关暂不改动。另核对网页 94 个单向平台格和调整前 835 个危险图块。登记表按实例计数，不能把所有默认层对象都认定为实机遮挡。

## 山顶

![每组左为 Mountain，右为 Windward](summit-pairs.png)

原图按 41 × 22 取景。现版六间房高 48 格，另四间高 24 格。原镜头与现版房框不等价，不能据此直接裁掉下半间。先用运行时相机核对，再补齐美术覆盖，最后单独评估路线。

| 关卡 | Mountain | Windward | 房高 | 默认层机关 | 复核建议 |
|---|---|---|---:|---|---|
| 23_MoveWithCloud | [旧图](23_MoveWithCloud.png) | [现图](adjusted/MoveWithCloud.png) | 24 | 云载具 | 左侧起跳台与底部云海接缝，检查云载具。 |
| 24_WallAndJump | [旧图](24_WallAndJump.png) | [现图](adjusted/WallAndJump.png) | 48 | 消失平台 | 检查下半屏空白和中央柱的延伸，核对消失平台。 |
| 25_FromWallToCloud | [旧图](25_FromWallToCloud.png) | [现图](adjusted/FromWallToCloud.png) | 48 | 云载具 | 核对中间平台、云载具和旧版攀升路线，修补右下断口。 |
| 26_TwoCloud | [旧图](26_TwoCloud.png) | [现图](adjusted/TwoCloud.png) | 48 | 云载具、云载具 | 核对两朵移动云的轨迹和中段悬崖下沿。 |
| 27_FollowCloud | [旧图](27_FollowCloud.png) | [现图](adjusted/FollowCloud.png) | 48 | 云载具、消失平台、蘑菇 | 左侧柱群和下部山景分界明显，核对云、消失平台与蘑菇。 |
| 28_JumpToOtherSide | [旧图](28_JumpToOtherSide.png) | [现图](adjusted/JumpToOtherSide.png) | 24 | 消失平台 | 检查两根短柱、消失平台和画面底部的水平接缝。 |
| 29_FollowCloudToOtherSide | [旧图](29_FollowCloudToOtherSide.png) | [现图](adjusted/FollowCloudToOtherSide.png) | 48 | 云载具 | 复核云的移动高度与右半屏垂直断面。 |
| 30_NearTop | [旧图](30_NearTop.png) | [现图](adjusted/NearTop.png) | 48 | 无 | 核对中部高台下沿以及右侧上升出口附近的填充。 |
| 31_VeryClose | [旧图](31_VeryClose.png) | [现图](adjusted/VeryClose.png) | 24 | 无 | 保留特殊回程接缝，检查左下方外露山景。 |
| 32_Top | [旧图](32_Top.png) | [现图](adjusted/Top.png) | 24 | 无 | 终点坡底可见整条黑边，先核对镜头裁切和底部填充。 |

## 实例清单

| 房间 | 类型 | 实例或渲染器 | 原网页排序 | 处理 |
|---|---|---|---|---|
| PrologueD | pickup | 701193441 | 500020 | preserved |
| BrokenRoad | collapsing-platform | 981155068 | 500000 | preserved |
| BrokenRoad | collapsing-platform | 478673332 | 500000 | preserved |
| BrokenRoad | collapsing-platform | 322288937 | 500000 | preserved |
| BrokenRoad | pickup | 1789945285 | 500020 | preserved |
| JumpMushroom | mushroom | 2111317271 | 0 | aligned |
| JumpMushroom | mushroom | 468226852 | 0 | inactive |
| JumpMushroom | pickup | 1081871049 | 500020 | preserved |
| MushroomForest | mushroom | 1795732826 | 500020 | preserved |
| MushroomForest | mushroom | 1982880757 | 500020 | preserved |
| MushroomForest | mushroom | 113474867 | 500020 | preserved |
| MushroomForest | mushroom | 2058697227 | 500020 | preserved |
| MushroomForest | mushroom | 1827082504 | 500020 | preserved |
| MushroomForest | mushroom | 572365872 | 500020 | preserved |
| MushroomForest | pickup | 568498652 | 500020 | preserved |
| StandOnMantis | carrier | 307041559 | 500020 | preserved |
| StandOnMantis | collapsing-platform | 1833328222 | 500020 | preserved |
| BounceOtherWay | collapsing-platform | 1517734305 | 500200 | preserved |
| BounceOtherWay | mushroom | 818270637 | 500200 | preserved |
| BounceOtherWay | mushroom | 919442180 | 500200 | preserved |
| StickerBehind | collapsing-platform | 13821654 | 500200 | preserved |
| StickerBehind | collapsing-platform | 305340429 | 500200 | preserved |
| StickerBehind | mushroom | 2116753013 | 500200 | preserved |
| StickerBehind | mushroom | 1932149394 | 500200 | preserved |
| StickerBehind | pickup | 201457372 | 500210 | preserved |
| FlyingMantis | collapsing-platform | 199924974 | 500200 | preserved |
| FlyingMantis | carrier | 423914764 | 500200 | preserved |
| FlyingMantis | mushroom | 606400263 | 500200 | preserved |
| FlyingMantis | mushroom | 849575487 | 500200 | preserved |
| FlyingMantis | mushroom | 1941125398 | 500200 | preserved |
| LonelySticker | pickup | 747367351 | 20 | aligned |
| DandelionBounce | dandelion | 1909227028 | 0 | aligned |
| DandelionBounce | dandelion | 1879181398 | 0 | aligned |
| DandelionBounce | collapsing-platform | 600908262 | 0 | aligned |
| DandelionBounce | dandelion | 863747136 | 0 | aligned |
| DandelionBounce | dandelion | 1485421943 | 0 | aligned |
| DandelionBounce | dandelion | 2107190656 | 0 | aligned |
| DandelionBounce | dandelion | 1877688874 | 0 | aligned |
| Crossroad | collapsing-platform | 1238732573 | 0 | aligned |
| Crossroad | dandelion | 1445777875 | 0 | aligned |
| Crossroad | collapsing-platform | 2007726444 | 0 | aligned |
| Crossroad | dandelion | 1583187146 | 0 | aligned |
| Crossroad | pickup | 1931121830 | 20 | aligned |
| BetweenWallDandelion | dandelion | 572643793 | 0 | aligned |
| BetweenWallDandelion | dandelion | 1515970393 | 0 | aligned |
| BetweenWallDandelion | dandelion | 1983556506 | 0 | aligned |
| BetweenWallDandelion | collapsing-platform | 2109313656 | 0 | aligned |
| BetweenWallDandelion | dandelion | 1027172464 | 0 | aligned |
| BetweenWallDandelion | mushroom | 1499671515 | 0 | aligned |
| BetweenWallDandelion | pickup | 1897349593 | 20 | aligned |
| PlatformlessJump | dandelion | 1587946663 | 0 | aligned |
| PlatformlessJump | collapsing-platform | 377978063 | 0 | aligned |
| PlatformlessJump | collapsing-platform | 121266818 | 0 | aligned |
| PlatformlessJump | dandelion | 1480776419 | 0 | aligned |
| PlatformlessJump | mushroom | 1387056899 | 0 | aligned |
| PlatformlessJump | mushroom | 1822264649 | 0 | aligned |
| TravelWithMantis | carrier | 785273715 | 0 | aligned |
| TravelWithMantis | mushroom | 1151657073 | 0 | aligned |
| TravelWithMantis | pickup | 420865390 | 20 | aligned |
| TravelWithMantis | pickup | 1068260792 | 20 | aligned |
| FallingMantis | dandelion | 1969870583 | 0 | aligned |
| FallingMantis | dandelion | 229916451 | 0 | aligned |
| FallingMantis | dandelion | 1302732206 | 0 | aligned |
| FallingMantis | carrier | 1721823211 | 0 | aligned |
| FallingMantis | mushroom | 1758933904 | 0 | aligned |
| FallingMantis | pickup | 1443854395 | 20 | aligned |
| WindAboveMantis | carrier | 739334220 | 0 | aligned |
| WindAboveMantis | dandelion | 1283611706 | 0 | aligned |
| WindAboveMantis | dandelion | 870505198 | 0 | aligned |
| WindAboveMantis | mushroom | 1144374176 | 0 | aligned |
| MoveWithCloud | carrier | 2146680665 | 0 | summit review |
| WallAndJump | collapsing-platform | 1903609637 | 0 | summit review |
| FromWallToCloud | carrier | 1710519229 | 0 | summit review |
| TwoCloud | carrier | 1592369910 | 0 | summit review |
| TwoCloud | carrier | 722552143 | 0 | summit review |
| FollowCloud | carrier | 1742829031 | 0 | summit review |
| FollowCloud | collapsing-platform | 425787664 | 0 | summit review |
| FollowCloud | mushroom | 2049054295 | 0 | summit review |
| JumpToOtherSide | collapsing-platform | 1955366802 | 0 | summit review |
| FollowCloudToOtherSide | carrier | 1097559764 | 0 | summit review |

## 发布核验

[工作台](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3) 的 sprint/default 提交 cf83f3720d821c3db720dd89e03632d40ac87261 已由妙搭发布，release 7718926401257163724 回读 finished。独立浏览器匿名打开后取得线上数据包，18 份 JSON 解析后与本地一致，快照 unity-layers-7339775876b5bf6c8a0e。编辑器显示 Unity 基准。未修改云端草稿、应用权限、旧版 rooms.json 或山顶场景。

完成 Unity 复核后，应重拍受影响的正式房间，刷新各房间预览并重新生成比较页数据，核对后再移除旧截图提示。当前房间比较的静态截图早于此轮改动。

[15 间房线上编辑画布总览](web-layer-check.png) · [逐关截图](web-check/)。这些图取自发布后的妙搭编辑画布。
