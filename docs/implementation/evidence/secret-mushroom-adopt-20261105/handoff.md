# JumpMushroom：主体融合隐藏墙与小石柱第二蘑菇已采用

用户已明确授权采用v2、写入Unity、同步网页，保留原触发消隐，隐藏墙遮住贴纸，Right/2暂不动。

## 已保存

Unity Scene：Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/JumpMushroom_Content.unity。基于用户第五版JSON，保存1476个活动格位（含100个遮挡格），新增一张39格背景Tilemap。原Scene/Room GUID保持，Room资产、各Portal、Graph及其他关卡不修改。

新蘑菇位于世界(49,29,0)、网页触发区(27.3,16.5,1.4,0.5)，对应小石柱x27/28、台面y17。通过正式EmberLevelObjectEditing.Duplicate保留原Prefab和覆写，经WindwardMushroom.Configure公开入口分配独立sourceId；原弹射参数和tail保持。原蘑菇(37,30,0)及其身份/行为不变，新实例完整组件身份为GlobalObjectId_V1-2-6a7df1304b7f40c29dc2b1d955083d7f-2758147557789400431-468226852。新Presentation引用不指回原蘑菇，Prefab来源仍为MushroomTailCandidate/WindwardMushroomUp.prefab。

原隐藏墙组件/Tilemap身份保持，_visual仍引用原Tilemap，_fadeTime=1，CompositeCollider2D仍为trigger，TilemapCollider仍合并到原Composite。逻辑覆盖网页(1,1,9,8)，视觉包含一格主体接缝，共100格。Sorting为WW_ForegroundOcclusion/100，高于贴纸所在WW_WorldObjects/20；揭开后原空间和贴纸仍保留。没有把遮挡加入主体实体碰撞。

遮挡每格使用9种固定Unity原生Tile，位于Assets/Game/Development/Windward/CanonicalArt20261104/SecretCamouflage/forest1-29，直接引用原10×10/PPU10图集Sprite。首次候选用Ember规则渲染缓存，保存重开有92格GetSprite为空，已纠正为持久Sprite引用；最终无需先Refresh即可读到100/100格图片。没有改框架或Unity运行C#。原不再使用的候选对齐资产保留，不清理资源。

用户第五版保留了313格旧主体指定片与82格新版规则。原生Unity连接组不同曾使7处边角与网页候选不一致，现仅为本关82格新版规则建立JoinLegacy兼容副本，使它们与本关旧主体同组，保留旧素材指定片纹理。未修改旧规则资产或其他关卡。最终新版主体Sprite映射0处不一致，遮挡区域与已确认v2 PNG逐像素一致。

## 基准与网页

当前采用快照 **unity-7e95ecc48bf1071cf0ad**，Scene SHA **687e5c2844714939dec6265e6162d9eb918c56433c4a8bc5dd5e761cd530e238**。Unity内AdoptedArt20261105/UnityProgress.json与JumpMushroomResourceMapping.json已保存并由MCP导入读取。140个原生机关登记项，原139个编辑身份全部保留，新增一蘑菇。已采用创建/覆盖命令从patch消费，默认导出不重复创建或再次扩大隐藏墙。

网页增加“与主体纹路衔接并遮住贴纸”，联合实际主体占用计算图形，独立遮挡不改主体碰撞；手动选中/平移、覆盖编辑、撤销重做、导入导出保持。主体遮挡模式在已采用墙默认勾选。既有原生九宫模式仍兼容旧稿。新背景层以unityLayers.unityPath/unityTilemapId明确映射，编辑别名不可当实际fileId新建重复层。新图片均来自已有规范图集，无需上传新的模糊缩略图或额外素材包。

网页独立仓库86b9f88已推送origin/sprint/default，发布7704555482509528305已finished，提交一致、error_logs为空；前台线上画布/7机关/两只蘑菇/融合模式控件及显示核对通过，当前验收页浏览器error0，未保存云端草稿。CDN副本HTTP200/application/json、快照及逐字节SHA与本机一致。初次加载期间平台记录过一次Failed to fetch，前台验收页随后完整加载，记录见online-check.json。未保存或清理用户云草稿、旧缓存、备份、旧素材；冻结rooms.json不重导；Unity主仓库无提交推送。

## 实际核对

- 官方guard通过、FrameworkScene干净，独立PreviewScene验证后才保存正式Scene。
- 1476格原生几何核对无错误；保存重开18张Tilemap、3个SpriteRenderer，遮挡100/100持久Sprite齐全。
- 原20个Game组件身份/序列化参数保持；新蘑菇独立完整Prefab实例身份、内部关联正确；隐藏墙视觉引用、1秒消隐参数、Trigger语义保持。
- 原23672份受保护资产中只有本关Scene发生预期变化，其他23671份保持；其他六个已采用房间JSON逐项保持。原Room资产和Right/2、所有既有Portal参数及位置不变。
- [Unity保存后真实原生像素投影](unity-saved.png)、[揭开状态静态投影](unity-revealed-static.png)、[重开身份与引用](reopened-integrity.json)、[保护核对](preservation.json)、[遮挡像素核对](cover-pixel-check.json)、[主体Sprite核对](body-sprite-check.json)。静态投影不是运行截图。
- 网页模块原生九宫/伪装模式/独立新增/非法模板拒绝/JSON往返定向检查、实际浏览器融合模式控件/真实导出100格计划、新基准7机关与两只蘑菇显示核对通过；typecheck、precommit和Vite构建通过。

## 运行验证边界

尝试通过现有效果排查正式入口从隐藏区测试点(24.5,38.91)启动，被真实起点“与实际内容实体碰撞重叠”检查拦住，**没有进入Play**，没有绕过检查或移动地图来通过。EmberLevelTrialSession最终Active=false、编辑器非Play。此轮不能声称触发消隐/蘑菇弹射/死亡复归/路线已实机验收；保留的是原行为组件、参数、引用与触发器语义。该重叠是否涉及合并触发器子Collider的静态预检，尚未确诊，后续应独立排查而非直接放宽校验。

Console两条旧WindwardStickerPickup.Awake异常与上轮记录相同，未在本轮修复；不以Console零错声称运行通过。未修改Unity C#/asmdef，无本轮脚本编译需求，Unity资源导入和保存重开均经MCP确认。

后续不要重放本轮apply-save或旧候选JSON；采用后的来源SHA和身份已变化。旧移动工具对创建/覆盖命令仍显式拒绝。Right/2出口兼容继续由用户单独处理。
