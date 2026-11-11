# 当前采用：MushroomForest第九版与确认v2

Unity已保存MushroomForest，快照unity-6ca45d3436238e68bf26（8关）。本关6只蘑菇、左侧236格融合隐藏墙、两格带左端支撑的真实单向平台、背景/黑填充/顶部边角已采用。原4只蘑菇和2检查点按用户草稿平移；创建与覆盖命令已消费，不能重放旧稿。142个原生机关登记保留原140个编辑身份。

16张Tilemap内包含4处重叠装饰的独立映射及上下分序枝叶；unityTilemapId/资源映射必须按每格实际引用读取，不能以编辑图层别名覆盖实际Tilemap。下部310格用持久原Sprite Tile，避免规则临时缓存保存重开丢图。隐藏墙原对象Configure绑定原Tilemap/1秒消隐，仍为Composite trigger。新增2格平台有真实Collider+Effector，Tilemap自身不增加实体碰撞。

Left/4、Top/0、Top/3按草稿启用，旧Left/2、Top/2停用保留原对象；Graph未重连，路线/运行触发待验。当前网页未发布，等待windward-miaoda原认证扫码。原Unity对象/来源SceneSHA已更新，本机JSON可校验；不把静态图当Play验收。主项目完整接续见docs/implementation/evidence/mushroomforest-adopt-20261105/handoff.md。

# 本轮更新：空视觉隐藏墙可用主体融合

空原生墙可在机关覆盖编辑器选择主体融合模式；原生九宫仍要求真实来源切片。覆盖、整体移动、撤销与导出保留原生身份。MushroomForest的原视觉引用为空，正式采用必须绑定原Tilemap并验证触发消隐，网页静态预览不代表Unity运行通过。

当前仅采用JumpMushroom第八版4个原生机关平移，快照unity-32752c786775c679d73f。MushroomForest第九版及新增机关/平台为用户待确认候选，不在采用副本里。详见主项目docs/implementation/evidence/two-room-edit-20261105/handoff.md。

# 原生机关草稿写回

## 当前采用：主体融合隐藏墙与小石柱第二蘑菇

JumpMushroom已采用用户第五版草稿及确认v2：原隐藏墙9×8逻辑范围，联合主体计算接缝、100格固定原生Tile覆盖，排序WW_ForegroundOcclusion/100以遮住贴纸；原对象、Tilemap、Composite触发语义及WindwardSecretWall消隐配置保持。独立固定Tile位于CanonicalArt20261104/SecretCamouflage，直接引用真实10×10图集Sprite，避免把临时规则渲染缓存作为保存引用。网页机关页增加“与主体纹路衔接并遮住贴纸”，与原生九宫模式兼容；已采用墙默认启用主体融合模式。

新增向上蘑菇位于世界(49,29,0)，源Prefab与原行为参数保持，独立sourceId和Unity Prefab实例身份已登记。140个登记实例中保留原139个编辑身份。采用快照unity-7e95ecc48bf1071cf0ad，已消费创建/覆盖计划，默认导出不会重复创建；完整证据见主项目docs/implementation/evidence/secret-mushroom-adopt-20261105。

保存重开、100格持久Sprite引用、主体与遮挡像素映射及原20个游戏组件身份/参数通过核对，Right/2和Room资产不改。短试玩从隐藏区启动被真实实体重叠检查拦住，未进入Play，不能称实机渐隐/路线验证通过；不为通过测试改动几何或绕过起点检查。旧贴纸Awake问题保留待查。

新建的网页背景图层使用unityLayers内的unityPath/unityTilemapId映射实际Unity Tilemap，不能把canonical编辑别名当作Unity fileId再次新建图层。旧移动写回工具继续拒绝新的创建/覆盖命令；实际采用需核对来源SHA、备份和逐关预览。历史段落中的“未采用”和旧高台位置不再代表当前状态。

## 新增蘑菇与隐藏墙覆盖编辑（2026-11-05）

网页机关页增加“新增蘑菇 · 点击台面”：从登记的真实蘑菇选择模板，点击位置是触发区底部中心。新实例使用独立临时稳定身份，复制模板原行为、原图及透明边；可选择、整体移动、删除、撤销、重做和导出。草稿只保存模板ID、独立ID和位置，不接受草稿覆盖原行为或原对象绑定。Unity正式创建时须通过公开Configure入口分配此独立来源ID，并保留原模板组件、关联和Prefab覆写，不能复制旧_sourceId。

选中具有原生图形的隐藏墙，可编辑左/上/宽/高。以原生整格九宫切片扩展，保留角、重复边与黑色内部，不拉伸PNG。宽高3～100整数格，偏移相对来源按0.1格像素对齐。覆盖编辑保存在patch.secretWallEdits，普通整体移动仍在patch.changes；材质、消隐参数与原对象身份保持。空图隐藏墙暂不支持凭空补图，页面会明确拒绝。

导出增加unityMechanismCreates和unitySecretWallEdits，已有平移计划保持。旧move-only写回工具遇到这两种命令或其patch来源会拒绝，避免静默丢失。当前交付阶段为网页和候选预览；**尚未正式写入Unity，也未验证新建/覆盖编辑的Unity保存重开及运行触发**。下一步在用户确认候选后，实施独立Unity预览事务，保留原隐藏墙Tilemap/Composite触发语义、原身份和消隐关联，新增蘑菇独立身份；先验证后保存。不能用覆盖区建立实体墙，不能把静态预览当实机验证。

定向校验：node tools/check-mechanism-authoring.mjs。已有机关仍禁止直接复制/删除，新增候选蘑菇允许删除；原生参数修改不在本轮范围。

## 当前入口：全部已登记原生机关

使用 `unity-native-mechanism-writeback.cs.txt`，默认 `saveToScene=false`。本轮目录共139个活动对象：蘑菇19、蒲公英19、消失平台17、螳螂/云载具11、秘密墙32、检查点40、解锁区1。旧 `unity-mechanism-writeback.cs.txt` 仅保留为上轮单蘑菇历史工具；同Prefab多实例登记后，不再用其按源objectId查找的方式写回。

新工具接受完整网页导出或 `{ "moves": [...] }`。先对整个清单核对来源SceneSHA、行为SHA、完整GlobalObjectId/组件身份、StableId、来源世界位置、有限XY位移和目标值，去重并拒绝重叠的父子根对象。然后按关卡打开独立预览，在任何平移前核对所有原生子组件指纹与真实关联。修改同一个原根对象后比较组件身份、引用、子对象局部位置、旋转缩放和全部非Transform配置；不重建Collider、探头、视觉、动画或事件。

检查点是明确的坐标例外：平移触发根对象时，公开保存的恢复位置 `_recoveryPosition` 必须加上同一世界位移，其他参数仍逐项保持。导出显式包含来源/目标恢复位置，工具按本地登记值推导并校验，不能用草稿替换恢复参数。蒲公英根对象包括风探头与视觉子物体；载具复归原点由运行时Awake读取移动后的根位置；秘密墙连同原视觉Tilemap及触发器平移；解锁区子展示一起移动，外部content/事件和grantId保持。

BrokenRoad原3组平台继续沿用旧editorId和旧选择坐标，已采用patch中的1.5格补偿通过 `sourcePatchOffset` 明确表示。导出写回位移为“当前patch位移减已消费的来源补偿”，原图/探头也抵消该补偿后随对象绘制。默认基准无待写回位移；旧稿坐标不重复叠加，不清除旧稿或修改布局。

30个真实Sprite原切片以独立素材包追加上传，不改源PNG；绘图保留每片的世界仿射变换、PPU和透明边。检查点无美术Sprite，显示触发参考框及恢复十字；26个秘密墙当前视觉Tilemap为空，明确标为“空视觉”，其小定位框不是新增碰撞；解锁区的Mesh/Text展示受运行条件控制，静态编辑只显示真实触发范围，不模拟解锁。框与标签只用于网页编辑，不写入Unity。

当前仅验证了预览分支（各类代表实例、原生身份/关联/参数保护），没有采用任何新增布局。正式保存须先取得具体关卡位移采用授权，保护已打开/未保存现场，先备份，按关卡保存重开后更新机关来源位置/SceneSHA、Unity采用JSON/映射并清除已消费位移。多场景保存可能有部分文件已保存后发生磁盘故障，不能承诺文件系统原子性，应按本轮备份和逐场景回执恢复。未进行运行时触发/复生/路线验收，不能将静态预览视为运行通过。

## 上轮单蘑菇历史说明

网页的机关登记位于 `client/src/pages/terrain-studio/data/mechanisms.json`。目前保留原三组消失平台，并增加 JumpMushroom 的一个原生弹射蘑菇；其他遗漏清单位于主项目 `docs/implementation/evidence/mushroom-web-20261105/mechanism-audit.md`。未登记的原生对象仍属于 Unity 内容，不能因网页 items 中缺失就删除。

蘑菇按原生 Sprite/PPU 显示，选择范围采用实际触发器矩形，透明边通过 `visual` 偏移保持。只允许平移原对象，禁止复制或删除。导出保留 `resolvedMechanisms`，并增加 `unityMechanismMoves`：原 Scene、原 GameObject/组件/完整 GlobalObjectId（含 Prefab 实例）/StableId、来源 Scene 和行为指纹、原世界位置、XY 位移。网页 Y 向下，Unity Y 向上。

`unity-mechanism-writeback.cs.txt` 是供 Unity MCP 执行的项目操作脚本，不是 Unity 自动导入的 C# 资源。先读取主项目 AGENTS、机关 Skill、当前 Unity 验证规范与官方执行 guard；保护未保存现场。设置实际输入/回执路径，输入可以是完整网页导出 JSON，也可以是 `{ "moves": [...] }`。只接受已登记蘑菇及原生身份，来源或行为参数变化即拒绝，不信任草稿提供的替代对象、图片或保存授权。

脚本默认 `saveToScene=false`，在独立 PreviewScene 中移动同一个原生对象，比较五个非 Transform 组件的序列化内容及身份，验证动画、Collider、Sprite、弹射与表现参数保持，关闭预览后不保存。只有用户明确采用候选位置后，才能把保存常量改为 true；JSON 本身不能决定是否保存。保存分支对已打开的目标场景拒绝操作，避免破坏用户编辑现场，应改走该编辑现场的正常保存流程。

采用后必须保存重开核对，更新 Unity 采用 JSON 与资源映射、Scene SHA、登记中的来源世界位置和触发矩形，清除已经消费的该机关位移，再同步网页；不能在新来源位置上重复叠加旧 dx/dy。旧草稿保留，来源指纹不同须先审查/重基，不盲目重放。运行体验验收按用户指定阶段执行，预览通过不代表弹射/死亡恢复/路线通过。
