# 普通方向蘑菇与隐藏墙来源迁移记录

日期：2026-10-18。当前 Ember 0.20.0 / platformer-2d 0.5.0。本次仅补充 S2 等待 T01 时的静态数据，不接入或签收 S3。

## 范围与数量

按 MashroomControl / WallSecret 的真实脚本 GUID 遍历三关及引用 Prefab，保留场景直接对象、嵌套实例、空对象和禁用对象。

| 关卡 | 向上蘑菇 | 向左蘑菇 | 向右蘑菇 | WallSecret 脚本对象 | 含序列化格条目 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 序章 | 0 | 0 | 0 | 4 | 0 |
| 森林 | 10 | 3 | 5 | 19 | 7（其中 1 个禁用） |
| 山顶 | 0 | 0 | 1 | 10 | 0 |
| 合计 | 10 | 3 | 6 | 33 | 7 |

19 个蘑菇全部层级激活且脚本启用。33 个隐藏墙脚本对象中，26 个没有序列化格条目；剩余 7 个仅表示存在格数据，不等同于全部可见、可触发或已验证内容。6 个含格对象层级激活，1 个禁用。

## 父链与世界几何

[完整目录](../../Migration/Mountain/mushroom-secret-wall-catalog.json) 保存逐对象世界位置、二维仿射矩阵、父链位置/旋转/缩放、源 fileID/行号、基础配置、有效配置及内外层覆盖。

侧向蘑菇的 Transform 带平面旋转，本轮用矩阵逐级组合旋转、缩放和平移，不能沿用仅平移求和。BoxCollider2D offset/size 转换为四个世界顶点，并单独给出 AABB；后者仅为包围盒。非平面旋转或不支持的 Box 配置会停止解析。

隐藏墙额外记录 Tilemap 的色彩、Origin/Size、TileAnchor、序列化格数量，以及 Renderer、TilemapCollider2D、CompositeCollider2D 的配置和字段覆盖。**没有展开格图形、Tile 碰撞类型及 Composite 生成后的精确路径**，`exactWorldTriggerGeometry` 保持 null；Tilemap 的 Origin/Size 或格数不能冒充实际触发多边形。本轮已完成对象世界位置和触发配置来源，不代表隐藏墙几何重建通过。

## 普通蘑菇规则与参数

所有实例未发现 MashroomControl 业务参数覆盖，最终值与各方向来源 Prefab 一致：

| 方向 | 玩家输出 | 机器输出 | 帧参数 |
| --- | --- | --- | ---: |
| 上 | Y=20，isUP=true，不赋新 X | Y=20，isUP=true，不赋新 X | 12 |
| 左 | X=-20、Y=10 | X=-15、Y=10 | 12 |
| 右 | X=20、Y=10 | X=15、Y=10 | 12 |

侧向机器水平倍率为 0.75；这与蒲公英的机器左右倍率不同，不能共用一个未经区分的默认值。源码依据 isUp/dirX 向玩家或机器写入世界 X/Y 速度参数，不将速度向量随图片 Transform 再旋转一次。上方分支没有赋 X，不记为强制清零 X。

OnTriggerEnter2D 只接受 Player/Machine 标签。玩家分支重置弹射帧计数、开放墙跳 Y 资格，并在已有 tempWind 时设置 isRefresh；机器分支写自身弹射字段。isOn 用于 Animator 参数，没有作为触发重入保护。消费者的帧计数条件仍需沿用此前记录核对，12 帧只是参数，不宣称端到端恰好 0.2 秒。

关联一个 `mashroom_0.controller` 和两个 Clip：`mash-On.anim` 长 0.81666666、loopTime=1，在 0 秒分别调用 Down 与 AudioMush；`mash-idle.anim` 长 0.71666664、loopTime=1。AudioMush 播放已有音频，上方冲量 (0,0.5,0)，侧向冲量 (dirX,0,0)。这些为序列化事件事实，未在 Unity 播放验收。

未来通过 T03 提交弹射，项目处理接受成功后的挥旗刷新、资格更新和表现，补一次性触发/事件中断验证；本轮未写玩家或模板私有字段。

## 隐藏墙规则与有效内容候选

所有 WallSecret fadeTime=1，无实例业务参数覆盖。Player 进入时开启 FadeOut 协程，每帧执行 `alpha -= Time.deltaTime / fadeTime`，最终钳为 0；RGB 保留启动协程时的值。初始 alpha 有 1 和 0.8784314，因此 fadeTime=1 不意味着所有实例都从完全不透明开始、都准确消失于一秒。重复进入没有协程去重，实际耗时仍需新实现验证。

脚本只修改同对象 Tilemap.color，不关闭/删除任何碰撞体，不修改格数据；没有 OnTriggerExit 淡入、直接死亡复位或显式存档逻辑。来源 TilemapCollider2D 为 enabled=1、isTrigger=0、usedByComposite=1；同对象 CompositeCollider2D 为 enabled=1、isTrigger=1。最终生成路径未重建，不将该组合写成“可碰撞实体墙消失”。视觉隐藏与其他地形的实体碰撞需要分别核对。

| 森林来源对象 | 世界 XY | 格条目 | 层级激活 |
| --- | --- | ---: | --- |
| 直接场景对象 / 1397888986 | (40,31.75) | 30 | 是 |
| 父实例 75565365 / 6758363641896236044 | (40,31.75) | 29 | 否 |
| 父实例 237546509 / 6758363641896236044 | (153,82.75) | 40 | 是 |
| 父实例 572031565 / 6758363641896236044 | (223,105.75) | 88 | 是 |
| 父实例 1128353692 / 6758363641896236044 | (183,140.75) | 36 | 是 |
| 父实例 1547666139 / 6758363641896236044 | (191,82.75) | 54 | 是 |
| 父实例 1658144489 / 4005236258291771489 | (223,128.75) | 19 | 是 |

(40,31.75) 的两个对象身份不同，其中一个禁用，不能按坐标去重或同时当作活动墙重建。只保留来源事实；本轮没有删除旧对象，也没有替新关卡决定具体隐藏墙触发形状。

## 交付、验证与复跑

- `Tools/Resolve-WindwardMushroomsWalls.py`：调用机关解析入口，复用来源索引，追加平面矩阵和隐藏墙关键字段投影。
- [逐实例世界位置、触发规则参数与事件表](evidence/mushroom-secret-wall-audit.md)。
- 内容目录 schema 7 新增每关 sourceDirectionalMushroomIds/sourceSecretWallIds；隐藏墙引用明确包含空/禁用来源对象，不将全部 33 个视为有效关卡内容。

完整复跑：`Resolve-WindwardPickupTriggers.ps1` → `python Tools/Resolve-WindwardConfinerEntries.py` → `python Tools/Resolve-WindwardMushroomsWalls.py`（内部也重跑机关与相机基础）→ `Build-WindwardContentCatalog.ps1`。Python 3.14 / PyYAML 6.0.3；只向 Windward 写结果。

实际静态检查：19 个蘑菇、33 个隐藏墙来源身份唯一；参数与方向输出一致；123 份来源文件哈希读取前后一致；目录生成和来源引用校验通过，既有 50 组源素材/暂存副本哈希一致。

Mountain、框架及 PackageCache 保持只读，没有 Git 提交、推送或发布。没有 Unity 编译、运行、动画播放、精确隐藏墙触发几何、弹射/挥旗组合或构建验证。S2 仍等待 T01，S3 未接入/未验收；后续正式阶段需验证 T03 接受/拒绝、连续接触、原路线弹射、视觉隐藏与碰撞独立、重复进入及死亡/换关生命周期。
