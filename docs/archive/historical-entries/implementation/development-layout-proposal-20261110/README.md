> **文档角色校正 · 2026-11-11**：已执行的目录方案。实际18目录/5,089份资产已保GUID迁移，含补齐的2份长路径资产；不得再按旧路径迁移。 [对应后续记录](../../../../implementation/development-layout-execution-20261110/README.md)；[当前状态](../../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

# Development 内容归属与迁移提案 · 2026-11-10

> 2026-11-11 最新目录接续：已按确认方案完成18个目录迁移，正式内容位于 `Assets/Game/Levels/Windward`；美术、Review、参考与制作来源已按用途归类。原记录的布局/身份/资格不变，历史路径及早期待执行状态以[目录整理执行记录](../../../../implementation/development-layout-execution-20261110/README.md)和逐项迁移日志接续。

状态：只读盘点与具体位置提案。Unity 资产、代码、设计 JSON、GUID、场景和正式绑定均未修改，没有移动或删除，也没有启动 Unity/试玩/编译。本文不构成迁移已经完成的回执。

依据当前文件，以及[已完成地图清理](../../../../implementation/level-cleanup-execution-20261110/README.md)与[构建/网页清理](../../../../implementation/build-web-cleanup-execution-20261110/README.md)。旧 current-roots.json 中部分 Profile 原路径已经迁出，不能直接作为当前路径执行；本提案重新从现存文件和 .meta 取证。

## 判断

Development 目前混有正式地图、已采用美术、制作来源、参考图、现用隔离配置和通用实验样本。值得按用途拆开。把整个 Development 改名或整体搬到正式关卡目录，会把实验样本和隔离配置也带入，不能清楚表达版本关系。

当前正式内容仍是序章4＋森林18＋山顶10，另保留 FallingMantisApproach。将正式源放到稳定目录后，不再用制作日期命名权威入口；保留资产内部相对布局、原名称和稳定身份。Approach 仍随内容保留且不接活动图，是否正式采用与目录位置是不同决定。

## 建议位置

下表为目录级提案；完整旧→新路径见[根目录表](../../../../implementation/development-layout-proposal-20261110/root-plan.csv)、[逐资产表](../../../../implementation/development-layout-proposal-20261110/asset-move-proposal.csv)和[目录 meta 表](../../../../implementation/development-layout-proposal-20261110/folder-meta-proposal.csv)。路径从项目根起算。

|现在的内容|建议位置|处理依据|
|---|---|---|
|Development/Windward/LevelAuthoring/ConnectionClosure20261031|Assets/Game/Levels/Windward|451份非meta文件；32房＋Approach、三章Graph/Host/路线/正式配置和缩略图，整体保留内部结构|
|Development/Windward/LevelAuthoring/IntegerGridV6_20261102|Assets/Game/Development/Windward/Reviews/Visual|100份查看配置；复用当前内容Scene，含Approach独立ReviewGraph，不是额外地图版本|
|Development/Windward/LevelAuthoring/Passability20261107|Assets/Game/Development/Windward/Reviews/Passability|147份检查资产；保留专用配对、邻房、FW隔离和原资格，不变正式路线|
|Development/Windward/CanonicalArt20261104|Assets/GameResource/Windward/Terrain/Canonical|现用规范素材、规则、连接策略及catalog，不按日期判废|
|Development/Windward/AdoptedArt20261105|Assets/GameResource/Windward/Terrain/Adopted|已采用的瓦片/背景/Prefab等；本轮按资源集合保留，不再按文件后缀打散其内部依赖|
|Forest29、ForestRock29、CoolForestRock29、DarkEarth29、EarthStone29、GreyEarth29、Foliage29、PurpleSummit29 对应的20261104目录|Assets/GameResource/Windward/Terrain/Themes/对应主题|8套现用主题画笔、Tile、素材和catalog，保持整套相对结构；八组确切路径已列CSV|
|Development/Windward/ForestDecorations_20261104|Assets/GameResource/Windward/Art/Decorations/Forest|现用森林装饰与catalog|
|Development/Windward/TopFragments_20261104|Assets/GameResource/Windward/Terrain/Fragments/Top|现用顶部片段素材|
|Development/Windward/OriginalRoomReferences20261109|Assets/Game/References/Windward/MountainRooms|97图＋HTML/来源索引等105份文件整组保留，继续可在Unity内查看；不改图和来源记录内容|
|Development/Windward/TerrainRules20261102|Assets/Game/Authoring/Windward/SourceData/TerrainRules|现剩冻结地形规则JSON，不是待删除旧Tile|
|Development/Windward/NewTileScenes20261105|Assets/Game/Authoring/Windward/SourceData/PlacementRules|现剩PrologueA的PlacementRules.json和SceneRules.md，没有旧可玩Scene；保留来源含义|
|Development/Config、Scenes、LevelAcceptance、LevelAuthoring|原位保留|合计66份通用实验/验收/制作样本，职责仍符合Development；不在本轮改模板内容|

建议最后形成：

```text
Assets/Game/
  Levels/Windward/                 正式三章内容＋保留Approach
  Authoring/Windward/SourceData/   制作来源数据，原内容保护
  References/Windward/MountainRooms/ 老项目参考及来源
  Development/
    Config、Scenes、LevelAcceptance、LevelAuthoring/ 通用开发样本
    Windward/Reviews/
      Visual/                    当前效果查看
      Passability/               当前限定通行/诊断
Assets/GameResource/Windward/
  Terrain/Canonical、Adopted、Themes、Fragments/
  Art/Decorations/Forest/
  ArtAtlases、Tiles、Shared、Stickers/ 已在合适资源根的内容保留
```

这套划分优先表达正式内容、制作资料、参考和开发检查的归属。若先降低一次性影响，可先只迁美术资源，正式关卡和Review目录作为下一批；最终位置不必因此改变。

## 已核对到的依赖与实施要求

本轮计划移动5,087份非meta文件，保留66份通用样本；逐项记录GUID、源文件/meta SHA和建议目标。静态扫描 Assets 与 Tools 的7,934份文本文件，记录6,395条对象GUID引用边和22,544行具体目录字符串提及。后者包含冻结来源与历史脚本，不是22,544处都要替换。详见[GUID边表](../../../../implementation/development-layout-proposal-20261110/guid-reference-edges.csv)、[路径引用表](../../../../implementation/development-layout-proposal-20261110/path-reference-actions.csv)、[33份Room场景路径](../../../../implementation/development-layout-proposal-20261110/room-scene-paths.csv)。

1. **场景有真实路径字段。** WindwardRoomDefinition 同时保存 `_contentScenePath`、`_contentSceneGuid` 和 Scene 对象引用，33份现存Room均有场景路径。只通过AssetDatabase移动而不复核字符串不能视为完成。正式Level、Trial/宿主、Build Settings中的实际场景路径也须按原GUID更新，保持所绑定对象、顺序、32房/边/玩法不变；不能承诺这些路径字段字节不变。
2. **编辑器有按目录发现的入口。** WindwardRoomSceneGuides.cs:42 的 FindAssets 搜索范围限制在旧 Development/Windward，迁出正式Room后需要覆盖新正式根。WindwardAuthoringAssets.Root 仍是旧 LevelAuthoring 根；不可全局改成正式目录而让历史生成器在那里重新生成资产。WindwardRoomGraphWindow 当前是全局按类型发现Graph，应保留选择原Graph的能力，并复核默认发现结果，不通过新目录排序假定权威版本。
3. **美术工具依赖具体路径。** 具体根字符串扫描命中7份编辑器C#及2份Tools脚本：CanonicalArt、Forest29、ForestDecorations、LayeredDecorations、RuleTerrainAuthoring、TerrainSuites、ArchivedMapInputs，以及两份Closure准备脚本。另有上条更宽的目录/常量依赖，故“9份命中”不是全部待改源码的上限。历史已退役生成器继续退役，不恢复其生成权限。
4. **冻结设计/采用JSON及来源不批量改字串。** WindwardAuthoringAssets.ResolveResourcePath 与 WindwardArchivedMapInputs 已承担历史输入转译。实施时延续这层能力，并检查“旧别名→已迁路径→本轮新路径”的链，不能仅新增前缀后漏掉字典映射返回值。运行时实际加载路径字段可以按原GUID迁移；roomId/sourceId/来源Scene GUID等稳定或历史身份不能跟着目录改名。
5. **美术保持原始对象身份。** AssetDatabase.MoveAsset 成对迁资产与meta，不改规则、精灵选择、碰撞轮廓、Tilemap布局、动画、材质参数或机关绑定。不将同名规则、主题或 Manual / Manual 1 仅凭名字合并。
6. **老图整组保留。** 图片、index.html、source-manifest、reference-index及复核记录一起迁；检查HTML相对图链和读取根。Approach只有老森林ContextOnly参考，不伪造原版对应图。

## 未确认项

- 8个父目录现无非meta文件，见[空壳待核表](../../../../implementation/development-layout-proposal-20261110/empty-or-unclassified.csv)。Carriers、CollapseSources、MushroomTailCandidate、S4、SecretWalls，以及LevelAuthoring下CoreModuleV4、ForestAbilityMigration、ProtectionResources。可能含空子目录和目录meta；本轮没有核准删除。执行前查目录GUID、工具字符串与历史转译，不递归清空父目录。
- 这是静态文本边表，不是Unity MCP的完整AssetDatabase依赖结果。网页工作台、冻结导出、动态/反射加载和包内消费端的发现路径仍需在执行清单中补齐。不得把本提案直接当成全依赖已通过。
- 资源集合内的JSON有运行登记和来源两种语义；实施前按读取方逐类判定路径处理方式，未明确字段不改原内容。

## 执行批次、验证与回退

建议先资源库，再正式内容，再Review/参考/来源目录；每批都要把本CSV定为已审核白名单，补充实际引用动作，确认后实施。当前不删除任何资产，空壳清理单独最后处理。

实施前完整读取包内正式Unity验证规范与适用制作规则；核对Play/Trial/编译状态，不恢复旧会话。先备份本批资产/meta、目录meta、待改源码、场景路径字段、Build Settings和文档当前字节，保存GUID/哈希与33房边界、Tilemap/碰撞基线。只用Unity MCP/AssetDatabase移动；源码改动后主动请求编译，确认编译/域重载完成再读Console。

每批通过MCP核对：GUID唯一且对象引用无缺失；33Room→原SceneGUID；三章4/18/10房及3/20/9边；Approach仍不接主图且独立Review可创建入口；原130份可发现Level的身份及使用资格；原39个Build场景的GUID与顺序；工作台素材/画笔可加载；冻结JSON和来源原字节不变。选取受影响场景显示/瓦片/碰撞对比，必要时仅做授权的隔离入口启动/停止。FlyingMantis、TravelWithMantis不继续试玩或修补；JumpMushroom不代签。不能把目录迁移验收当32房通关验收。

回退按实际MoveAsset日志逆序还原原路径/GUID，恢复本批明确修改的路径字段、源码、Build Settings及文档备份，再走正式编译与引用检查。保留后续用户改动，不整仓回滚、不改真实存档。具体备份根和实际日志在获确认执行时创建；本轮没有创建迁移备份或移动日志，因为没有执行迁移。

本提案使用 ember-solution-design 做归属与影响分析。只有本目录的盘点与方案文件新增，其他文件保持；未运行Unity验证。数字与扫描限制见[inventory.json](../../../../implementation/development-layout-proposal-20261110/inventory.json)。
