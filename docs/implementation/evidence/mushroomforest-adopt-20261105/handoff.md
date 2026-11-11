# MushroomForest：第九版草稿与确认v2已采用（2026-11-05）

用户授权“按这版写入Unity，核对隐藏墙、蘑菇和单向平台；原有权限飞书配置重新二维码，授权后再同步网页”。本轮已完成Unity保存/重开及采用JSON，本机网页同步数据准备完成，尚未推送或发布。

## 保存范围

Scene：Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/MushroomForest_Content.unity。
Room：同目录MushroomForest.asset。原roomId/Scene GUID保持，42×48世界框[63,-2,42,48]保持。Scene SHA **d249d33fa0c2e72e7496cdbf9df859edd6d9b15f796f609598cb41920b078463**。

本轮采用完整(9)草稿与v2图，包括原四蘑菇下移14.25格、两检查点平移并联动恢复坐标，原身份/行为/Prefab保持。两个原有伤害对象保留Entity/ContactTrap身份和伤害参数，Box触发范围随编辑后的上、下荆棘床调整（上网页x9/y17.1/w11/h.8；下x13/y46/w26/h1）。原贴纸平移按草稿，未修改奖励身份或目录。旧保护边/接缝Collider已由本关完整主体碰撞替代，原素材/Prefab没有删除。

## 隐藏墙

复用原WindwardSecretWall及Tilemap，逻辑网页(1,0,6,29)，包含主体接缝236格固定原生Tile；排序WW_ForegroundOcclusion/100。通过公开Configure绑定原Tilemap，_fadeTime=1；保存重开_visual正确、236/236 Sprite、Composite trigger=true/pathCount=1，TilemapCollider Merge，不加入主体实体碰撞。墙根随原用户patch平移，视觉覆盖按确认矩形写入，框外不另留定位格。旧_source视觉引用为null，此轮已实际补齐。

## 蘑菇与单向平台

关内共6只原生蘑菇。新增两只根世界(93,38,0)/(85,28,0)，sourceId分别web-mushroom-03de284f-f9c5-4512-a65e-8f5253ad516c、web-mushroom-abdaaf58-5db7-4713-a25c-74a3f261f28b；通过正式Duplicate与公开Configure分配独立身份，原Prefab/尾段/弹射参数保持，除sourceId外逐字段与模板相等。6只渲染已置于WW_WorldObjects/20，避免新增背景覆盖。原4只的新坐标在reopened-integrity.json。

新增平台网页x13～15/y9，左端Sprite435原小支撑/SourceTile-225，右端原平梁。两格各有真实BoxCollider2D(1×.3)、usedByEffector=true、PlatformEffector2D.useOneWay=true；顶面世界y37。原两格平台随草稿位于y25，顶面世界y21，原对象与物理配置保持。视觉Tilemap不叠加实体碰撞。

## 美术与引用

已采用下部背景、安静黑填充和顶部4个口侧向画外延伸。原PNG/切片未改，不恢复旧蘑菇背景。保存重开16张Tilemap、7个SpriteRenderer、3329格实际几何核对0错误，Sprite缺失0。

草稿有4处装饰叠放（含一处0.25格错位重叠），单张Tilemap原本会后写覆盖；已用独立叠放图层保留，不删其中一片。上下枝叶按明确排序分图层：上枝叶-302、深背景-301、下枝叶-300。每格实际unityTilemapId/路径/矩阵写入ResourceMapping，不可只按编辑别名回写覆盖。

首次重开下部308格规则临时Sprite缓存丢失，现下部310格全部改为直接引用原图集Sprite的持久Tile，位于AdoptedArt20261105/FixedBackground。主体规则仍引用本关锚点/连接组兼容副本，不改共享旧样式。236格秘密墙亦是持久原Sprite Tile。

[保存重开真实像素投影](unity-saved-review.png)、[揭开静态投影](unity-revealed-static.png)、[原生引用核对](reopened-integrity.json)、[保护核对](preservation.json)。这不是Play截图。与已确认候选对照806400像素，仅68像素差异位于顶部两石头叠放区域；不声称逐像素完全一致，其他区域一致。

## 出入口与路线边界

按草稿登记启用Left/4、Top/0、Top/3，顶部使用Vertical和geometryVersion7；旧Left/2、Top/2停用但原Portal对象保留。其他关、Graph与JumpMushroom Right/2均不改。既有关卡间连线未自动重接，需要后续路线验收；DefaultSpawn/能力/解锁方案不更改，不声称接口可通行。

## JSON和网页待发布

新快照 **unity-6ca45d3436238e68bf26**，8关采用；UnityProgress.json及MushroomForestResourceMapping.json已经MCP导入读取。142个原生机关登记，原140个editorId保留，两新增源ID唯一。创建/覆盖/位移命令均已消费，默认导出不再创建或移动；原(9)/v2候选不能直接重放。

本机网页mechanisms.json、unity-baseline.json、README、空墙定向测试已更新；模块校验、采用副本全房格式检查、precommit、Vite构建通过。网页独立仓库HEAD仍2bbe74d，本轮4个文件尚未提交推送；线上仍86b9f88。用户要求先原配置授权再同步，待windward-miaoda新二维码授权完成后：用该profile --device-code完成登录，再credential-init/提交/推送sprint/default/release-create，确认release finished与commit一致并线上核对。不要使用无本应用访问权限的cli_aacd99f2eff81bd8，不更改remote/应用权限，不重用过期OAuth链接。

## 验证与保护

独立PreviewScene完成后保存正式，再重开核对。23670份其他既有受保护资产保持，只有本关Scene和Room资产发生预期变化；其他7关采用JSON逐项相同。旧贴图/切片、云草稿、冻结rooms.json、备份和Unity主仓库提交/推送均未触动。

本轮没有Unity C#/asmdef变化，无脚本编译需求；资源导入及保存重开通过MCP。首次候选请求因资源导入超时，用户确认仍在处理后等待，最多4次间隔30秒状态重试恢复，没有重启/重复该请求。候选再修正与正式保存均有独立回执。

没有进入Play，未实机验证触发渐隐、弹射、平台由下穿越、死亡恢复或整条路线。Console仍为上轮两条拾取身份/原位置/触发器配置异常，未在本轮修复或清空。静态/引用核对不代替运行验收。


## 网页已同步发布并线上验收（2026-11-05）

用户完成windward-miaoda原配置扫码后，本轮亲自执行--device-code完成登录；Git credential刷新成功。独立网页提交462cbd4已推送origin sprint/default，发布7704668036581985579已finished，commit_id精确匹配462cbd4b39aeb45fb6e18375c0cc1e451a616e38，error_logs为空。当前线上已取代86b9f88，原“尚未发布”是本轮早期历史状态。

新页面实际载入Unity基准unity-6ca45d3436238e68bf26（8关）。JumpMushroom线上7机关/2蘑菇/100隐藏墙Sprite，MushroomForest线上9机关/6蘑菇/236隐藏墙Sprite；新增两格平台导出带实际Unity GlobalObjectId与WebOneWay_13/14路径，已消费platformCreation。两关真实显示、机关列表与位置已检查，浏览器error0。

实际线上下载(10).json已保存online-export.json，逐项比对两关16个原生绑定的完整GameObject/组件身份、稳定ID、来源Scene与SHA、行为SHA、世界位置、逻辑矩形和Tilemap引用，均与本机已保存Unity来源一致；默认导出无待执行机关位移/创建/覆盖命令。cloudDraftId=null，未写云端草稿。不会把浏览器导出时显示“草稿未写回”的通用状态文字当作Unity未采用；导出调用save(false)只整理本机导出行。

HTTP直探CDN因本机Python SSL代理错误/curl超时未完成字节对比，没有禁用TLS或绕过安全；以实际线上页面加载、版本脚本URL和真实浏览器导出核对完成验收，不声称CDN逐字节一致。来源独立检查见publication-reference-check.json，线上核对见online-check.json，发布回执release.json，两关实图online-jumpmushroom.jpg / online-mushroomforest.jpg。

本轮未再次改Unity关卡/资源、未重连Graph、未动JumpMushroom Right/2；无运行弹射/消隐/单向通行验收，既有运行限制与旧拾取异常仍见上文。
