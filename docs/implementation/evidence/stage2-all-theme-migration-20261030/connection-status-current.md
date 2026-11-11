# 三主题连接验收当前矩阵

每行是一组声明的双向接口。通过仅指本组真实输入的局部往返、落脚、玩家/会话/镜头和期望加载集合；不代替完整内部路线。原始失败保留，最新结果必须同时有正常清理回执。

| 用例 | 两端小关 | 接口 | 最新结果 | 回执 |
| --- | --- | --- | --- | --- |
| Edge-Prologue-00 | PrologueA ↔ PrologueB | Right/1 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Prologue-00.json) |
| Edge-Prologue-01 | PrologueB ↔ PrologueC | Right/0 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Prologue-01.json) |
| Edge-Prologue-02 | PrologueC ↔ PrologueD | Right/1 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Prologue-02.json) |
| Edge-Forest-00 | FirstStep ↔ BrokenRoad | Right/1 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-00.json) |
| Edge-Forest-01 | BrokenRoad ↔ JumpMushroom | Top/0 ↔ Bottom/0 | 通过 | [原始JSON](editor-batch-008149eb5295496cb75087c5baea21ef/Edge-Forest-01.json) |
| Edge-Forest-02 | JumpMushroom ↔ MushroomForest | Right/2 ↔ Left/3 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-02.json) |
| Edge-Forest-03 | MushroomForest ↔ StandOnMantis | Top/1 ↔ Bottom/1 | 通过 | [原始JSON](editor-batch-10be769674de40d5933da18f87400c58/Edge-Forest-03.json) |
| Edge-Forest-04 | StandOnMantis ↔ BounceOtherWay | Right/1 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-04.json) |
| Edge-Forest-05 | BounceOtherWay ↔ StickerBehind | Top/1 ↔ Bottom/1 | 通过 | [原始JSON](editor-batch-10be769674de40d5933da18f87400c58/Edge-Forest-05.json) |
| Edge-Forest-06 | StickerBehind ↔ FlyingMantis | Right/1 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-06.json) |
| Edge-Forest-07 | FlyingMantis ↔ LonelySticker | Top/1 ↔ Bottom/1 | 通过 | [原始JSON](editor-batch-10be769674de40d5933da18f87400c58/Edge-Forest-07.json) |
| Edge-Forest-08 | FlyingMantis ↔ DandelionBounce | Right/1 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-08.json) |
| Edge-Forest-09 | DandelionBounce ↔ Rest | Top/1 ↔ Bottom/1 | 通过 | [原始JSON](editor-batch-10be769674de40d5933da18f87400c58/Edge-Forest-09.json) |
| Edge-Forest-10 | Rest ↔ Crossroad | Top/1 ↔ Bottom/1 | 通过 | [原始JSON](editor-batch-10be769674de40d5933da18f87400c58/Edge-Forest-10.json) |
| Edge-Forest-11 | Crossroad ↔ BetweenWallDandelion | Right/6 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-11.json) |
| Edge-Forest-12 | Crossroad ↔ PlatformlessJump | Right/3 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-12.json) |
| Edge-Forest-13 | Crossroad ↔ TravelWithMantis | Left/6 ↔ Right/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-13.json) |
| Edge-Forest-14 | Crossroad ↔ FallingMantis | Left/0 ↔ Right/1 | 通过 | [原始JSON](editor-batch-10be769674de40d5933da18f87400c58/Edge-Forest-14.json) |
| Edge-Forest-15 | Crossroad ↔ TravelWithMantis | Left/4 ↔ Right/0 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-15.json) |
| Edge-Forest-16 | Crossroad ↔ WindAboveMantis | Right/1 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-16.json) |
| Edge-Forest-17 | WindAboveMantis ↔ EndOfForest | opening-east-passage ↔ opening-west-passage | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Forest-17.json) |
| Edge-Summit-00 | MoveWithCloud ↔ WallAndJump | Right/1 ↔ Left/1 | 通过 | [原始JSON](editor-batch-ac4d7a8ce1aa4b77ae0bfccf5ea03c64/Edge-Summit-00.json) |
| Edge-Summit-01 | WallAndJump ↔ FromWallToCloud | Right/1 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Summit-01.json) |
| Edge-Summit-02 | FromWallToCloud ↔ TwoCloud | Right/0 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Summit-02.json) |
| Edge-Summit-03 | TwoCloud ↔ FollowCloud | Right/0 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Summit-03.json) |
| Edge-Summit-04 | FollowCloud ↔ JumpToOtherSide | Right/0 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Summit-04.json) |
| Edge-Summit-05 | JumpToOtherSide ↔ FollowCloudToOtherSide | Right/1 ↔ Left/1 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Summit-05.json) |
| Edge-Summit-06 | FollowCloudToOtherSide ↔ NearTop | Right/1 ↔ Left/2 | 通过 | [原始JSON](editor-batch-0f1c6c322b5d4441ace3578604f4f84a/Edge-Summit-06.json) |
| Edge-Summit-07 | NearTop ↔ VeryClose | Top/2 ↔ Bottom/0 | 通过 | [原始JSON](editor-batch-99d3b38aa4c9450eb2ce27c46ecafb47/Edge-Summit-07.json) |
| Edge-Summit-08 | VeryClose ↔ Top | Right/1 ↔ Left/2 | 通过 | [原始JSON](editor-batch-c1252180d22c42c2a4dd40319ffd9801/Edge-Summit-08.json) |

山顶首组普通跳往返通过，但平齐地形的步行卡边单列保留，见[接口运行观测](../../stage2-all-theme-interface-observations-20261030.md)。未声明的Platformless↔Wind及章节转换不进入这30组，评级/X和新能力不在本组范围。
