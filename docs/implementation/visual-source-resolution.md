# 三关背景、装饰及 Tile 来源与子资源映射

2026-10-19。普通跳隔离契约等待维护期间的静态迁移工作。保留当前移动惯性与特殊跳方案；没有修改Assets、玩家运行代码、场景或Unity Play现场。Mountain及两端PackageCache只读。版本基线沿用Unity 6000.5.4f1 / Ember 0.20.1 / platformer-2d 0.6.0，本轮未进行升级或Unity版本现场复验。S2仍未通过，手柄暂缓。

## 数据交付与覆盖范围

- [解析脚本](../../Tools/Resolve-WindwardVisualSources.py)：从正式序章、森林、山顶出发，递归追踪显式序列化引用的Prefab、Animator Controller、AnimationClip、Material和资产，解析Tile与Sprite身份。不会遍历整个美术目录后全部导入。
- [完整目录](../../Migration/Mountain/visual-source-catalog.json)：保留来源路径/GUID/fileID、哈希、引用对象及行号、切片声明、材质/颜色/排序、Tile配置与实例覆盖声明、暂存路径及未解析项。
- [紧凑Sprite映射表](../../Migration/Mountain/visual-sprite-map.tsv)：每个源GUID＋子fileID一行，含名称、rect、alignment、pivot、PPU和引用位置，可独立检索。
- [证据汇总](evidence/visual-source-audit.md)、[计数JSON](evidence/visual-source-audit.json)；主内容目录schema 9已关联这些数据。

| 静态项目 | 数量 | 计数含义 |
| --- | ---: | --- |
| 引用图片 | 87 | 含背景、Tile原图、装饰、机关/效果、玩家等共享依赖；不是纯装饰数量 |
| Tile来源资产 | 1,235 | 其中3个Rule Tile；包含序列化数组及缓存引用，不能当作场景格子数 |
| 图片引用 | 6,513 | 来源序列化引用，不等于实际可见次数 |
| Tile资产引用 | 4,580 | 已核对目标资产本体fileID |
| Sprite身份已解析 | 1,418 | Assets图片中的明确切片或单Sprite；未做新工程导入验收 |
| Texture2D本体引用 | 2 | 明确区分于Sprite，不当切片使用 |
| 旧玩家Sprite未解析 | 72 | 全在11张既有重切玩家图中，详见下节 |
| 包内Sprite | 1个身份／13处引用 | Unity 2D Sprite包的Square，另行记录，不复制PackageCache |
| Renderer／Tilemap来源声明 | 90／36 | 不合成所有实例，不等于最终渲染或活动地图数量 |
| 含视觉覆盖的Prefab块 | 32 | 保留原覆盖，尚未应用到完整世界实例 |

分关卡依赖图片/Tile资产：序章50/209、森林61/796、山顶43/238。共享资源会在多个关卡依赖中出现，不将这些数字相加作为唯一数量。未假定所有依赖都启用或实际可达；字符串加载、Resources动态查找和代码生成的引用不在此显式闭包完整性承诺内。

## 背景与装饰来源

| 关卡 | 背景图片 | 来源GUID |
| --- | --- | --- |
| 序章 | Assets/Art/bg1.5.png | 55d0e89d97e088f46af168d3a753991a |
| 森林 | Assets/Art/bg2-3.png | 245dec83a9c40984b928880a4b6e0ab6 |
| 山顶 | Assets/Art/bg3-1.png | 506d318bf5701314c99c83c5a0a05c08 |

三张原图均400×225、单Sprite fileID=21300000、PPU=10。三关背景源对象都命名为bg1.5，但引用的图片不同，因此目录按GUID和场景定位，不能按对象名重绑。来源SpriteRenderer为白色、无翻转、sortingOrder=-10，序列化size为40×22.5。以上不是最终世界尺寸／位置或视差验收，仍需后续实例变换和相机运行核对。

装饰、效果和机关图片按真实Renderer/动画/Tile引用分类，保留颜色、材质、sortingLayerID、sortingOrder、flip和drawMode等来源字段；不把所有SpriteRenderer都自行判定为“装饰”，也不由美术或相机名称推断安全区。

3个显式依赖Rule Tile为InsidePlatform、LeftPlatform、RightPlatform，分别保留3/4/4条规则；规则的邻接条件、Sprite列表、ColliderType、随机/动画设置和矩阵保留在来源配置中。普通Tile保留Sprite、颜色、变换、flags和ColliderType。重建时需使用新项目正式Tile工具和新资源身份，不直接把旧YAML导入为运行资产。

## 子资源解析与边界

多Sprite通过源meta中的internalID、nameFileIdTable、internalIDToNameTable核对切片，负数fileID按有符号原值保留；检查同ID歧义、非空矩形和PNG边界。单Sprite只在单图模式、21300000及已读原图尺寸一致时建立静态映射。alignment和pivot原值分别记录，不能忽略alignment就把pivot数值直接解释为最终轴心。

72个未解析源ID均属于 `Assets/Art/temp/` 下的11张玩家图，旧meta没有这些引用所需切片，与既有S1重切背景一致。目录关联并校验 `evidence/s1-sprite-map.tsv`，但**不凭文件名或顺序猜造旧fileID→新fileID对应**，也不冒称78个新候选切片等于72个旧引用逐项恢复。现有已验收动作仍使用当前绑定，本轮不重切、不替换。

初扫13条Assets内无法解析的视觉GUID最终全部定位到：

`Library/PackageCache/com.unity.2d.sprite@1.0.0/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/Square.png`

GUID为311925a002f4447b3a28927169b83ea6，Sprite fileID为7482667652216324306。已只读核对Windward当前对应包资源，GUID和子fileID一致，记录两端证据与当前文件哈希。没有复制旧Library内容；这仅证明包资源身份可解析，不证明Unity场景重绑已通过。此范围内剩余未解析视觉GUID引用为0，不能扩展为整个旧项目零缺失。

## 暂存保护与验证

87张引用图片暂存到 `Migration/Mountain/Sources/`，原meta以 `.source-meta.txt` 保存。1,235份Tile YAML以 `.source-yaml.txt` 保存，meta仅作为证据；未暂存或导入旧Controller/Prefab到Assets，没有复制Library、ProjectSettings或旧控制器。

主目录当前核验129个唯一图片/音频素材（原56项基础上新增纳入73张图片）；Tile YAML和meta证据另计，不能将这些配置文件当作新增图片数量。再次执行时，已有暂存不同则停止，不覆盖。

已完成静态验证：

- 2,894份来源证据扫描末尾重新核对SHA256，避免扫描中来源变化。
- 4,580条Tile引用的fileID与对应资产本体一致；Sprite映射和图片边界校验执行通过。
- 内容构建器核对来源、暂存图片、meta、Tile文本、S1切片证据及当前包内Square的哈希，并继续校验既有13项贴纸定义、11拾取点、相机/检查点/机关数据。
- 全部写入只在Windward的Tools、Migration和docs内；未进行Git提交或推送。

未执行Unity导入、编译、画面预览、材质/排序表现、完整Tilemap世界格与Composite碰撞重建、原路线可达性或Windows构建验证。目录中的targetGuid/targetFileID仍为空，不伪装成已完成新工程资源绑定；不新增A18/A19或S7/S8通过项，不越过S2。

2026-10-19 后续已完成 [Tilemap 实例静态展开](tilemap-instance-resolution.md)：334 图、51,468 格，含完整数组覆盖、父链、组件角色及独立交叉证据。另补出无 GUID 的场景内嵌 Tile/Sprite；山顶 17 格所引用内嵌 Sprite 的纹理为空，保留原值待核实，未猜测替换。前述未验证边界仍适用于 Unity 导入、碰撞生成和运行表现；实例格位的静态解析已由新报告补齐。
