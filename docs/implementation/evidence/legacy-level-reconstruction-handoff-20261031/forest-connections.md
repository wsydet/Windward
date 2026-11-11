# 当前磁盘森林连接表

2026-10-31从迁移图实际序列化连接读取。只证明声明，不证明真实通行。全部19条声明为双向；内容依赖不在此表。

| 边 | 来源房间 | 来源端口 | 目标房间 | 目标端口 |
| --- | --- | --- | --- | --- |
| F01 | FirstStep | Right/1 | BrokenRoad | Left/2 |
| F02 | BrokenRoad | Top/0 | JumpMushroom | Bottom/0 |
| F03 | JumpMushroom | Right/2 | MushroomForest | Left/3 |
| F04 | MushroomForest | Top/1 | StandOnMantis | Bottom/1 |
| F05 | StandOnMantis | Right/1 | BounceOtherWay | Left/1 |
| F06 | BounceOtherWay | Top/1 | StickerBehind | Bottom/1 |
| F07 | StickerBehind | Right/1 | FlyingMantis | Left/1 |
| F08 | FlyingMantis | Top/1 | LonelySticker | Bottom/1 |
| F09 | FlyingMantis | Right/1 | DandelionBounce | Left/1 |
| F10 | DandelionBounce | Top/1 | Rest | Bottom/1 |
| F11 | Rest | Top/1 | Crossroad | Bottom/1 |
| F12 | Crossroad | Right/6 | BetweenWallDandelion | Left/1 |
| F13 | Crossroad | Right/3 | PlatformlessJump | Left/1 |
| F14 | Crossroad | Left/6 | TravelWithMantis | Right/2 |
| F15 | Crossroad | Left/0 | FallingMantis | Right/1 |
| F16 | Crossroad | Left/4 | TravelWithMantis | Right/0 |
| F17 | Crossroad | Right/1 | WindAboveMantis | Left/2 |
| F18 | WindAboveMantis | opening-east-passage | EndOfForest | opening-west-passage |
| F19 | PlatformlessJump | Top/1 | WindAboveMantis | Bottom/1 |
