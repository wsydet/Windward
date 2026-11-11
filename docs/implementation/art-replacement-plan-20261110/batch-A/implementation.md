# MushroomForest A批美术引用迁移 · 2026-11-10

状态：**已执行；本批引用、字段保持及编辑态显示验证通过。** 用户明确授权仅执行A，B与其他资源不动、不删除旧资源。本记录追加于原盘点之后，优先于原“待确认/未执行”状态；不改变历史原始证据。

## 实际修改与保护范围

通过 Unity MCP `SerializedObject` 将32个既有 EmberTerrainTile 的 `_fallback` 和256条规则各自的 `sprite` 重绑到已核实的新图集切片，合计8,224处属性引用、58个唯一旧Sprite、主体层148格。未套用新Tile模板，没有改变原Tile GUID和身份。

[批准资产完整32项](approved-assets.json)、[旧新Sprite对应58项](approved-sprite-map.json)、[实际属性变更8,224项](applied-reference-changes.json) 可直接定位路径、GUID/FileID及规则索引。全部既有资产仍位于 `Assets/Game/Development/Windward/TerrainRules20261102`，没有移动/改名。

场景是 `Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/MushroomForest_Content.unity`，主体Tilemap FileID `1342616013`。该Scene仅在Edit中临时附加打开做显示检查，未保存；验证后已关闭，原FrameworkScene保持唯一打开场景且无未保存改动。没有启动Play、Trial或恢复旧档，也没有创建玩家会话。

32项每个文件去除允许变化的Sprite引用后，与备份文本逐字相同：规则required/forbidden/priority/quarterTurns/mirrorX、规则顺序、fallback责任、`_id`、`_connectionGroup`、version、cellSize、anchor、physics、color及其余所有序列化内容保持。它们的physics仍为Decoration，框架输出ColliderType.None；没有修改任何碰撞组件。

B批7个原生Tile/24格、其他图层、机关/关卡布局、正式路线绑定、所有旧资源及meta保持。主体层**实际Tile源引用**中的旧图残留由实施前172格降至B批24格；不能把这个结论扩展为全房间或全项目没有旧图。Scene未保存，旧 `m_TileSpriteArray` 缓存、B和其他层仍可使Scene依赖表出现旧PNG；不能以此判A未迁移，也不能据此删除旧图。

## 备份与回退

备份根：`.utmp/art-reference-approved-A-20261110/before/`。包含32个Tile资产与原meta，以及Scene与meta保护副本，共66个源文件；另备份本次修改前的方案README与主体层文档。[备份清单](backup-manifest.json) 逐项记录当前未提交原件的完整相对路径、备份位置和SHA256，没有使用Git HEAD覆盖现场。

需回退时，先核对本批资产是否又被编辑；仅恢复清单中的32个Tile原件及原meta，通过Unity MCP刷新并重新检查引用。Scene本轮未修改，不应无条件用备份覆盖后续用户工作；其副本仅作保护对照。32项执行后SHA记录在字段检查中，可用于发现后续改动。不要整仓回滚，不回退用户存档或关卡位置，不删除新旧图集。

## Unity MCP 验证结果

|检查|结果|证据|
|---|---|---|
|目标与环境|Windward@14c64878d656e2e5，Unity6000.5.4f1；执行前Edit、无Trial/清理/编译、FrameworkScene无未保存改动；官方guard返回空阻断原因|本记录及末态JSON|
|来源未漂移与备份|执行前619份相关资产及meta与盘点SHA一致；66份源文件备份完成|[backup-manifest.json](backup-manifest.json)|
|持久化修改范围|仅32个既有Tile改变，且仅允许的Sprite引用行变化；meta和Scene原字节保持|[field-preservation.json](field-preservation.json)|
|当前Unity引用|8,224/8,224个对象引用可解析且GUID/FileID符合批准目标；缺失/错误0；32项256规则、Decoration保持|[unity-reference-verification.json](unity-reference-verification.json)|
|实际148格|Tile路径、格坐标、矩阵、颜色、flags、ColliderType均与前一致；148/148格ColliderType.None；实际选中Sprite纹理均来自新ArtAtlases|[before-cells.json](before-cells.json)、[after-cells.json](after-cells.json)|
|编辑态显示|相同视角、1600×960，前后像素差异0，最大通道差0；已查看前后图|[render-comparison.json](render-comparison.json)|
|完整原导入资源保护|17,464个基线文件全量SHA：仅32个批准Tile变化，其他17,432项保持；全部17,464份meta保持，缺失0|[all-assets-preservation.json](all-assets-preservation.json)|
|结束现场|验证内容Scene已关闭；仅FrameworkScene、dirty=false；无Play/Trial/清理/编译/导入|[unity-final-state.json](unity-final-state.json)|

本批为资源引用变更，无C#、程序集定义或代码生成改动。已通过MCP请求资源刷新 `scope=assets, compile=none` 并确认导入完成、非编译/更新、无待域重载；按包规范此处不额外请求脚本编译，不把资源刷新描述成“本轮编译通过”。Console前后均无Error，只保留相同两条既有MCP WebSocket连接Warning，没有清空Console。

显示检查使用实际附加加载内容的Tilemap渲染、临时Camera与RenderTexture；临时相机/纹理已释放，内容Scene未保存。初次后图自动按Renderer保守bounds取景导致缩放不一致，已改为锁定前图取景再做最终对比；`before.png`与最终`after.png`采用相同中心、正交尺寸和分辨率。新atlas运行时包装Sprite可能扩大Renderer保守bounds，但实际格位、网格和最终图像保持。前图取景中心(75.5,29.75)，orthographicSize=25，图像为5:3整房总览，非正式游戏镜头设置；没有修改产品相机。

本批没有玩法、通关、端口或人工体验新增验收；没有重测FlyingMantis/TravelWithMantis，没有代签JumpMushroom。本批未提交、推送、发布、升级依赖，未改PackageCache或Mountain来源工程。

文档consumer审计前后均为2,445项既有问题，本轮新增问题0；strict因既有问题返回非零，未扩大修改历史文档。新增/修改文档的本地链接单独检查无缺失。

## 显示证据

替换前：

![A批替换前](before.png)

替换后（与前图逐像素一致）：

![A批替换后](after.png)

[差异图](difference.png) 为全零差值图。完整校验摘要见 [verification.json](verification.json)。B批及其他替换/删除动作仍未执行，继续沿用原方案等待用户明确授权。
