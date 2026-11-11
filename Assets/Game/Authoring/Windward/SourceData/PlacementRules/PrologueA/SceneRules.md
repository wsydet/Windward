> 最新纠正：左右原生过渡已显式保留，不能把所有材质交界当成应删除的边线。PrologueA_AutoPolicyV2纯自动图已被用户否定；改看PrologueA_TransitionPreserved（199自动＋49过渡指定）。精修Scene的受影响过渡也已补回，实际计数见PlacementRules.json。详见docs/implementation/evidence/terrain-transition-preserve-20261105/handoff.md。

> 2026-11-05 最新：本Scene已应用主体连接策略v2。自动45格／手动203格保持，主体Tile统一连接族但图片各自归材质；默认内部主图，左右与底部继续画外。策略入口：新版图集与图层图库 → 目标主体Tilemap → 画外延伸设置 → 应用策略（保留手动图形）。修改设置或将格子移动跨越画框后需重新应用，原生邻域增删会按已编译规则刷新。另存PrologueA_AutoPolicyV2.unity，248主体格全自动，仅作规则效果对照，不加入正式Room图。完整说明见docs/design/editor/windward-terrain-connection-policy-v2.md；以下保留此前制作记录，旧“同材质连接／无需运行代码修改”属于v1历史。

# 第一关新版瓦片独立Scene（2026-11-05）

场景：PrologueA_NewTiles.unity。来源是已确认微调方向的v2候选。原正式Scene和v2候选文件均保持不动。本Scene是同一关卡的独立美术迁移版本，保留原roomId、出生／CP、门口和机关身份，未加入正式Room图；不得将其与原版同时当作两个正式房间加载。

## 本Scene的制作规则

- 地形、装饰、保留裁片只引用新版ArtAtlases；123个实际使用Tile定义与8个停用裁片Sprite整理到本目录。
- 自动：同材质／同视觉层按29形连接，稳定种子选择变体，保留45格。
- 手动：同一图库固定形状和变体，覆盖自动结果；203主体格，包括黑色填充、跨材质过渡、29形之外的转角与画外延伸。122格普通装饰固定放置。
- 黑色内部：固定安静的原生黑填充，不因随机池重新增加纹理。
- 材质交界：保留各自材质，手动取消不需要的内部边线；真实空气侧仍有正常外缘。
- 屏幕外延伸：左右及底部朝画外的侧面手动不收口；不增加虚假占格或碰撞。重新自动铺设前必须尊重这些指定。
- 碰撞：独立隐藏层248格。Collision-Solid Tile保持原Sprite碰撞类型，复制原Sprite物理多边形；使用新版共享黑图。TilemapCollider与Composite实际轮廓一致，不以修改视觉代替物理。
- 视觉角色：主体Terrain，普通覆盖TerrainDecor，告示牌WorldObjects；玩家前遮挡需要显式指定，沿用已登记图层原则。

PlacementRules.json是逐格美术意图与引用回执，不是第二份运行关卡占用数据，也不会自动回写Scene。运行仍以Unity Scene和Tile为准；当前无需新运行代码或新的自动规则算法。

## 旧资源依赖结论

本Scene的直接旧SourceTile／TerrainRules20261102／旧地形图／旧裁片引用0；本目录实际使用Tile与Sprite的递归旧地形引用0。已清除Tilemap未使用的旧缓存，将8个停用裁片重绑新版图集。不是只将旧对象隐藏后宣称换源。

外部共享引用仍保留：URP默认Sprite材质、Whitebox工具图、原秘密墙机关Prefab、原Prologue_Graph。原图会连到其他未迁移关卡，机关Prefab也有原用途素材；因此对整个Scene调用全递归依赖查询仍会见到其他关卡和机关旧资源，不能据本关整理完成删除整个项目旧图。没有修改或断开共享图／机关功能来制造全递归0依赖。

## 验证与边界

Unity资源刷新、保存重开后：370可见格UV与世界几何同v2完全一致；618层格占用、每格矩阵、碰撞类型保持；实际CompositeCollider多边形轮廓相同；514项原场景、冻结来源、v2候选与新版图集保护指纹变化0。未Play、未全量长测试。无C#/asmdef修改，不涉及脚本重编译；未改网页、正式图／关卡、旧素材或框架，没有提交／推送。

证据：docs/implementation/evidence/first-room-new-art-20261105/new-scene/verification.json、dependency-audit.json、physics-and-placement.json、asset-mapping.json。
