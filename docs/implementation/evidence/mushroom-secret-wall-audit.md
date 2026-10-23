# 方向蘑菇与隐藏墙静态来源审计

隐藏墙的精确 Tilemap/Composite 触发多边形未重建；空 Tilemap 脚本对象仍保留来源记录，不计作有效隐藏墙内容。

| 来源 ID | 世界 XY | 类型/方向 | 激活 | 配置摘要 |
| --- | --- | --- | --- | --- |
| prologue/15945071/secret-wall-6758363641896236044 | 40, 0.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| prologue/690271518/secret-wall-6758363641896236044 | 0, -0.25 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| prologue/1194812985/secret-wall-6758363641896236044 | 80, 5.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| prologue/1791416312/secret-wall-6758363641896236044 | 120, 12.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/secret-wall-1397888986 | 40, 31.75 | secret-wall | True | fadeTime=1; serializedTiles=30 |
| forest/31322592/directional-mushroom-7376168520802427316 | 184, 132.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/56593674/directional-mushroom-7376168520802427316 | 76, 24.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/61974402/directional-mushroom-9037270167134032688 | 173, 163.75 | right | True | {"player": {"x": 20, "y": 10, "frameParameter": 12}, "machine": {"x": 15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/75565365/secret-wall-6758363641896236044 | 40, 31.75 | secret-wall | False | fadeTime=1; serializedTiles=29 |
| forest/237546509/secret-wall-6758363641896236044 | 153, 82.75 | secret-wall | True | fadeTime=1; serializedTiles=40 |
| forest/279250985/directional-mushroom-4205716329157744143 | 161, 81.75 | left | True | {"player": {"x": -20, "y": 10, "frameParameter": 12}, "machine": {"x": -15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/329732681/directional-mushroom-7376168520802427316 | 116, 86.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/334394813/directional-mushroom-9037270167134032688 | 98, 63.75 | right | True | {"player": {"x": 20, "y": 10, "frameParameter": 12}, "machine": {"x": 15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/334431509/directional-mushroom-7376168520802427316 | 82, 29.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/449786399/directional-mushroom-4205716329157744143 | 126, 68.75 | left | True | {"player": {"x": -20, "y": 10, "frameParameter": 12}, "machine": {"x": -15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/518576824/secret-wall-6758363641896236044 | 40, 8.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/521500712/secret-wall-6758363641896236044 | 171, 105.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/548690551/directional-mushroom-9037270167134032688 | 251, 124.75 | right | True | {"player": {"x": 20, "y": 10, "frameParameter": 12}, "machine": {"x": 15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/572031565/secret-wall-6758363641896236044 | 223, 105.75 | secret-wall | True | fadeTime=1; serializedTiles=88 |
| forest/608916339/secret-wall-6758363641896236044 | 183, 163.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/754588450/secret-wall-6758363641896236044 | 111, 88.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/792353620/directional-mushroom-7376168520802427316 | 156, 74.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/812767135/directional-mushroom-7376168520802427316 | 86, 18.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/828152402/secret-wall-6758363641896236044 | 111, 65.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/948052429/directional-mushroom-9037270167134032688 | 143, 84.75 | right | True | {"player": {"x": 20, "y": 10, "frameParameter": 12}, "machine": {"x": 15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/1009842111/directional-mushroom-4205716329157744143 | 278, 158.75 | left | True | {"player": {"x": -20, "y": 10, "frameParameter": 12}, "machine": {"x": -15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/1128353692/secret-wall-6758363641896236044 | 183, 140.75 | secret-wall | True | fadeTime=1; serializedTiles=36 |
| forest/1215955169/directional-mushroom-7376168520802427316 | 36, 27.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/1325978952/directional-mushroom-7376168520802427316 | 110, 83.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/1368918420/directional-mushroom-7376168520802427316 | 265, 172.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/1399359012/secret-wall-6758363641896236044 | 263, 125.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/1443000665/secret-wall-6758363641896236044 | 303, 183.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/1490415776/secret-wall-6758363641896236044 | 263, 178.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/1547666139/secret-wall-6758363641896236044 | 191, 82.75 | secret-wall | True | fadeTime=1; serializedTiles=54 |
| forest/1658144489/secret-wall-4005236258291771489 | 223, 128.75 | secret-wall | True | fadeTime=1; serializedTiles=19 |
| forest/1697807787/directional-mushroom-9037270167134032688 | 251, 152.75 | right | True | {"player": {"x": 20, "y": 10, "frameParameter": 12}, "machine": {"x": 15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/1778836078/secret-wall-6758363641896236044 | 263, 153.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/1820702166/secret-wall-6758363641896236044 | 71, 54.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/1951360969/directional-mushroom-7376168520802427316 | 78, 15.75 | up | True | {"player": {"x": null, "y": 20, "frameParameter": 12}, "machine": {"x": null, "y": 20, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| forest/6271823672192556911/secret-wall-6758363641896236044 | 0, -0.25 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| forest/7665112017050687200/secret-wall-4005236258291771489 | 80, 29.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/116232857/secret-wall-6758363641896236044 | 200, 45.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/151652960/directional-mushroom-9037270167134032688 | 148, 39.75 | right | True | {"player": {"x": 20, "y": 10, "frameParameter": 12}, "machine": {"x": 15.0, "y": 10, "frameParameter": 12}, "nullXMeaning": "Up branch does not assign horizontal speed; not a zero-X command", "coordinateRule": "World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform"} |
| summit/519855983/secret-wall-6758363641896236044 | 160, 36.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/572574749/secret-wall-6758363641896236044 | 80, 11.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/811923621/secret-wall-6758363641896236044 | 240, 51.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/845093209/secret-wall-6758363641896236044 | 40, 5.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/1296493808/secret-wall-6758363641896236044 | 348, 91.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/1352656841/secret-wall-6758363641896236044 | 120, 24.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/1570297514/secret-wall-6758363641896236044 | 308, 81.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/1873305656/secret-wall-6758363641896236044 | 0, -0.25 | secret-wall | True | fadeTime=1; serializedTiles=0 |
| summit/2115303512/secret-wall-6758363641896236044 | 280, 58.75 | secret-wall | True | fadeTime=1; serializedTiles=0 |

## 动画事件

| 动画 | 事件 |
| --- | --- |
| Assets/Anim/Mashroom/mash-On.anim | 0 / Down; 0 / AudioMush |
| Assets/Anim/Mashroom/mash-idle.anim | 无 |

静态来源哈希 123 份一致。没有 Unity 编译/运行、T03 接线或 S3 验收。
