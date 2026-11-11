# Development 目录归类：执行与接续

> 2026-11-11 空目录后续：已核查48个空目录，删除28个无现行依赖的目录壳，保留20个有明确Odin/EUI/制作入口用途的目录。未删除实际资源或修改玩法，详见[空目录清理接续](../empty-folder-cleanup-20261111/README.md)。下文旧空壳待审状态由该记录更新。


2026-11-10 启动，2026-11-11 完成记录。用户已确认[目录归类提案](../../archive/historical-entries/implementation/development-layout-proposal-20261110/README.md)，本页及实际迁移日志优先于早期“待执行”和旧路径。

已通过 Unity MCP / AssetDatabase 完成 **18个目录、5,089份资产** 的迁移，GUID保持；没有删除资产、生成新关卡或改玩法。原提案统计5,087份，执行前用Windows长路径与完整备份补查出同一批准目录内2份长文件名MushroomForest瓦片，均原样迁移；完整实际清单在 approved-assets.json.gz，目录日志见[root-move-journal.json](root-move-journal.json)。

## 现在从哪里进入

|用途|当前入口|状态|
|---|---|---|
|正式序章4房|[Prologue_Graph](../../../Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset)|4节点、3连接|
|正式森林18房|[Forest_Graph](../../../Assets/Game/Levels/Windward/Forest/Forest_Graph.asset)|18节点、20连接；专用配对与已实施位移不变|
|正式山顶10房|[Summit_Graph](../../../Assets/Game/Levels/Windward/Summit/Summit_Graph.asset)|10节点、9连接；VeryClose仍为ReturnSeamR2内容|
|正式流程|[FrameworkScene](../../../Assets/Game/Scenes/FrameworkScene.unity) → 原主菜单 → [ThreeThemeRoute](../../../Assets/Game/Levels/Windward/Chapters/ThreeThemeRoute.asset)|路线、菜单、Level/Graph等绑定对象及GUID不变|
|保留Approach|[Room](../../../Assets/Game/Levels/Windward/Forest/FallingMantisApproach/Room.asset)、[Content](../../../Assets/Game/Levels/Windward/Forest/FallingMantisApproach/Content.unity)|仍为第33份内容，未进入正式活动图|
|Approach独立效果查看|[Review Level](../../../Assets/Game/Development/Windward/Reviews/Visual/ReviewTrials/Forest/FallingMantisApproach/Level.asset)|原单节点ReviewGraph、0连接、authoringReview=true；CreateEntry通过|
|其他效果查看|[Reviews/Visual](../../../Assets/Game/Development/Windward/Reviews/Visual)|原100份配置整体迁移，复用当前Scene|
|通行/邻房/专用配对与FW隔离|[Reviews/Passability](../../../Assets/Game/Development/Windward/Reviews/Passability)|原147份检查资产整体迁移；不是另一套正式地图|
|老项目对比|[MountainRooms/index.html](../../../Assets/Game/References/Windward/MountainRooms/index.html)|97图及全部来源/索引原样保留；Approach仅有ContextOnly老森林参考|

编辑仍使用 `Windward/Level Authoring/二维小关编排`，选择上表原Graph，再从节点进入对应内容Scene。当前130份可发现Level和33份Room的GUID集合保持；配置数量不是额外关卡数量。

## 目录归属

```text
Assets/Game/
  Levels/Windward/                         正式三章内容、保留Approach、配置与缩略图
  Authoring/Windward/SourceData/
    TerrainRules/                         冻结地形规则JSON
    PlacementRules/                       PrologueA放置规则及说明
  References/Windward/MountainRooms/       老项目参考图和来源
  Development/
    Config/ Scenes/ LevelAcceptance/ LevelAuthoring/ 通用实验/验收样本保留
    Windward/Reviews/Visual/               当前效果查看
    Windward/Reviews/Passability/          当前限定检查与诊断
Assets/GameResource/Windward/
  Terrain/Canonical/                      规范素材、规则、连接策略
  Terrain/Adopted/                        当前已采用资源
  Terrain/Themes/                         8套主题画笔库
  Terrain/Fragments/Top/                  顶部片段素材
  Art/Decorations/Forest/                 森林装饰素材
  ArtAtlases/ Art/ Tiles/ Shared/ Stickers/ 原先已归类部分保持
```

12组美术4,283份、正式内容451份、Review/参考/来源5组355份，共5,089份。整体移动保留内部相对结构，不合并同名规则/Manual目录。66份通用Development样本未移动。8个待确认空壳及其目录meta原位保留，本轮没有递归清空旧父目录。

## 引用处理与保护

- 通过AssetDatabase移动文件夹，原资产及目录meta一起迁移。修复33个Room的 `_contentScenePath` 和130个Level的 `_scenePath`，共163个路径字段；其他原始字段字节保持。正式路线、房间/来源/奖励/检查点身份、空间位置、连接、碰撞、美术规则和机关参数不变。
- Unity首次保存这些字段时补写了既有类型的默认字段。为落实“只改路径”，保全中间版本后，通过MCP按备份原字节仅替换获准路径行并重新导入；最终163份资产的差异均只限该字段。中间副本在本批备份 serialized-intermediate 下。
- 仅修改9份编辑器C#：历史路径转译继续解析旧别名后再映射本轮根路径；6份现用美术/规则读取器更新目录；目录发现覆盖新正式根；catalog仅在内存转译资源路径字段，不改磁盘JSON。装饰材料身份判断兼容新位置，旧生成器的退役guard保持。
- `WindwardAuthoringAssets.Root` 保留历史制作根，避免把旧生成器的输出重定向进正式关卡。2份Closure历史Python仍退役，工具原字节保持。网页工具中3处旧逻辑资源路径继续由Unity兼容读取，网页源码/冻结导出未修改，也未安装依赖、重建或发布。
- 原备份集合17,530文件全部保留或可在实际新路径找到，meta字节变化0。除9份批准编辑器源码和163个路径字段之外，非预期文件变化0；46份JSON、83张Scene、全部工具脚本原字节保持。[文件验证](file-verification.json)、[代码动作](code-edits.json)、[字段动作](serialized-path-edits.json)。源码导入时Unity补回UTF-8 BOM，已单独核对仅BOM差异并记录实际编译SHA。

## Unity MCP 验证结果

- 迁移前后AssetDatabase均8,200份文件资产，GUID集合、类型及逐项对象GUID依赖集合完全一致，重复GUID0。[数据库比较](asset-database-comparison.json)
- 本轮显式请求脚本编译；加载到新Editor程序集MVID `abfc3d69-385d-4004-a737-ce4de82debd4`、辅助类程序集 `3cf3da9a-79ff-466c-b876-687ce0af8b4b`，`CurrentLayoutRevision=development-layout-20261110`、新catalog API已加载、编译失败标记false，非编译/更新后读取Console。错误0；2条既有警告为WindwardPassabilityProbe.cs:162的Debug.LogException规范提示，不改包或扩大修复。
- 5,089份旧资源路径经兼容层均解析到原GUID；三章Graph.Validate及正式CreateEntry通过；Approach独立Review CreateEntry通过、仍不在三章活动图。原130份Level、33份Room身份保持。[入口与兼容读取](formal-review-lookup-verification.json)
- 有效构建场景39个，原GUID、启用状态与顺序保持，全部可解析；框架正式 `EmberBuildSceneRegistry.GetEffectiveScenes/ValidateEffectiveScenes` 同样39项、错误0。[有效构建来源](build-scene-source-verification.json)、[场景逐项](effective-build-scenes.json)。此处以正式API实际集合为准，不用旧磁盘快照推断发行绑定。
- 重新加载全部33房检查，1,566个Collider、47,265个瓦片格及碰撞明细一致，缺失脚本0。MushroomForest与Approach固定1280×720渲染均0像素差异，已查看；原Scene文件也逐字节保持。[场景比较](scene-comparison.json)
- 现用主题库可发现，目录发现能找到全部33房，参考图97张。catalog检查1,452个资源路径，其中351个未登记路径经迁移前备份/旧转译核对均为既有缺项，**新增缺项0**。这些来源目录项不代表当前Scene缺引用；本轮不生成资产、不删除或改写冻结catalog。[原有缺项对照](catalog-baseline-comparison.json)、[详细检查](catalog-verification.json)

这些结果验证目录迁移、原内容保护和入口构造，不是32房端到端玩法验收。本轮未启动Play或旧Trial。FlyingMantis、TravelWithMantis仍不可通过并暂缓；JumpMushroom仍留用户自测。

## 执行异常与接续

初次创建父目录放在StartAssetEditing期间，Unity尚未登记父目录，首项MoveAsset拒绝；没有覆盖原件。改为先登记全部目标父目录，再批量移动，三组迁移及所有GUID验证通过。

163字段更新请求曾返回空失败并短暂ping不通；未重发原操作。等待至少30秒后的第一次重连恢复，原请求已完整写出163项回执。编译期间状态查询也短暂不可达，随后实际代码执行确认新MVID/API已加载。没有耗尽恢复次数或要求用户恢复旧档。[恢复记录](recovery-record.json)

首次沿用历史截图代码时，销毁RenderTexture前未清空临时Camera.targetTexture，产生2条释放诊断；已修正临时捕获代码，并保留初次文件，以before-r2和after作最终比较。未改游戏相机/Scene，后续Console错误0。

## 备份与回退

本批原件根：`.utmp/development-layout-approved-20261110-234443/before/`，17,530文件、195,135,832字节，复制后全部SHA读回验证。不是Git HEAD；此前地图清理和构建清理备份均未改动。完整指纹见 backup-manifest.json.gz；本批文档原件在同批 document-before，记录在[文档动作](document-edits.json)。

回退先核对无Play/Trial/编译及后续用户改动，通过Unity MCP按root-move-journal逆序MoveAsset回原目录；仅恢复163个路径字段及9份源码的本批前字节，正式Build场景仍按原GUID/顺序解析，不重置路线或真实存档。新建父目录只有在确认空且无引用后才考虑移除，不递归删父目录。随后按包规范显式编译并重新检查引用、场景、碰撞和显示；不整仓回滚。

本轮未执行删除、Gameplay改造、依赖升级、框架/PackageCache/Mountain修改、构建、提交、推送或发布。余项为上述351个既有未登记catalog路径和8个空壳的独立审查，不影响本次迁移已保持的对象依赖；没有将它们冒充本轮已修复或已删除。

## 清单与最终文档核查

- [当前路径与稳定身份JSON](current-roots.json)：后续对话优先使用；旧提案/旧白名单继续保留为迁移前审计记录。
- [5,089份逐资产实际迁移CSV](actual-asset-moves.csv)：原路径、新路径、GUID、原件和meta指纹；目录meta随MoveAsset保留。
- [351项原有未登记catalog路径](preexisting-unregistered-catalog.csv)：具体列项，独立待审查，不在本次删除范围。
- [文档验证](document-verification.json)：consumer前后均2,445项既有问题；按本次目录迁移映射文档路径后，新增0。7条原有参考图联系表/世界图缺链随source-handoff.md搬家，来源原件保持，不把文件路径变化计成新增问题。strict因历史问题非零。
- [最终现场](final-unity-state.json)、[最终Console](final-console.json)：FrameworkScene干净编辑态，非Play/Trial/编译/更新、LastError为空；未在最终编译后继续改C#。
