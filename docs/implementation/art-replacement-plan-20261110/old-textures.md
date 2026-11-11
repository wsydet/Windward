# 旧图片逐项核查（待确认，未替换）

范围为最新采用32个内容Scene中实际铺设的旧源Tile引用。总计505个Tile资产、16,860格位引用；其中tempTile辅助图11,844格，不能将总数解读为可见旧美术格数。图层启用和renderer信息另见 [前轮图层记录](../art-cleanup-20261110/old-texture-layer-usage.json)。本表不扩展为机关Prefab、UI、动画等全工程美术迁移。

“精确”指当前已登记新图集Sprite同尺寸完整RGBA像素相同；“裁边”仅透明边裁切后相同，不允许直接重绑；“未找到”仅指本次新图集登记集合中没有直接对应切片，不等于原图无用。新图集来自CanonicalArt目录catalog，记录sourceArtUnchanged=true，因此很多是重打包而非重画。

|旧图完整路径|实际引用格数|Tile数|被引用Sprite数|完整像素匹配|仅裁边匹配|逐项处理建议|
|---|---:|---:|---:|---:|---:|---|
|`Assets/GameResource/Levels/Mountain/Art/Danger/ci.png`|774|30|10|0|0|暂保留：未找到登记的新版等价切片；危险/平台不以外观相似资源替换。|
|`Assets/GameResource/Levels/Mountain/Art/Platform/platform.png`|104|15|5|0|0|暂保留：未找到登记的新版等价切片；危险/平台不以外观相似资源替换。|
|`Assets/GameResource/Levels/Mountain/Art/tile/grass22.png`|182|29|29|15|6|分开处理：完整匹配项可准备精确迁移；裁边项需保持旧透明边/原点；其余保留并补资源。|
|`Assets/GameResource/Levels/Mountain/Level/Level-Forest/bg2-Sheet-2.png`|362|26|26|23|0|分开处理：完整匹配项可准备精确迁移；裁边项需保持旧透明边/原点；其余保留并补资源。|
|`Assets/GameResource/Levels/Mountain/Level/Level-Forest/froest8 1.png`|645|23|20|20|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/bg2-Sheet.png`|51|1|1|1|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/danger.png`|36|2|2|0|0|暂保留：未找到登记的新版等价切片；危险/平台不以外观相似资源替换。|
|`Assets/GameResource/Levels/Mountain/Tile/forest10.png`|486|49|24|0|7|分开处理：完整匹配项可准备精确迁移；裁边项需保持旧透明边/原点；其余保留并补资源。|
|`Assets/GameResource/Levels/Mountain/Tile/forest11.png`|425|13|9|3|0|分开处理：完整匹配项可准备精确迁移；裁边项需保持旧透明边/原点；其余保留并补资源。|
|`Assets/GameResource/Levels/Mountain/Tile/forest12.png`|199|79|48|0|3|分开处理：完整匹配项可准备精确迁移；裁边项需保持旧透明边/原点；其余保留并补资源。|
|`Assets/GameResource/Levels/Mountain/Tile/froest4.png`|167|30|20|20|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/froest6 1.png`|40|9|19|19|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/froest7.png`|100|17|13|13|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/froest8.png`|81|3|2|2|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/grass 1.png`|210|27|27|15|7|分开处理：完整匹配项可准备精确迁移；裁边项需保持旧透明边/原点；其余保留并补资源。|
|`Assets/GameResource/Levels/Mountain/Tile/sigh.png`|52|52|52|0|0|暂保留：旧10×10切片不能直接用新版完整sign-family招牌替换；需核对拼装位置后补等尺寸分片方案。|
|`Assets/GameResource/Levels/Mountain/Tile/sign2.png`|4|1|1|1|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Levels/Mountain/Tile/walls21.png`|375|12|12|12|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Mechanisms/Windward/Secret/forest2.png`|602|62|35|35|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Mechanisms/Windward/Secret/forest9.png`|108|16|9|9|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Mechanisms/Windward/Secret/froest5.png`|13|7|6|6|0|可准备精确美术迁移；Sprite碰撞差异与共享Tile入链逐项隔离，不能直接换整块Tile。|
|`Assets/GameResource/Mechanisms/Windward/Secret/tempTile.png`|11844|2|1|0|0|保留：碰撞/语义辅助图；不为消除图片引用改碰撞或停用层。|

## 全部505个Tile的可执行定位

[asset-replacement-plan.json](asset-replacement-plan.json) 每条含完整Tile路径、当前32房间引用方、全部已导入直接入链、格数、物理声明和映射键；[sprite-replacements.json](sprite-replacements.json) 按GUID:FileID给出原Sprite与目标Sprite完整路径、GUID:FileID、名称、像素区域及几何/物理差异。目标为空项没有获准替换。

|状态|资产数|含义|
|---|---:|---|
|EXACT_ART_ONLY|102|所有切片均像素/几何等价；仍须按入链隔离并保留规则。|
|PARTIAL_OR_MISSING|264|混合匹配或无完整匹配，不能整资产替换。|
|HELPER_KEEP|2|辅助语义/碰撞图保持。|
|EXACT_PHYSICS_HOLD|137|像素/几何等价，但Sprite物理轮廓不同，须先保留碰撞。|

所有格数为序列化赋值数量，包含停用图层，不冒充运行截图验收。Ember规则资产遍历整个fallback+rules列表，因此统计Sprite包括当前邻域未选中的可用规则；不能把它们误当成全部同时显示。
