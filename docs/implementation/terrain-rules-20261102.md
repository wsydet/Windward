# 规则地形接入与原地形迁移（2026-11-02）

用户明确授权先完成Unity与网页规则地形，再继续网页逐房适配；补充确认前两关也迁移并尽量保留视觉效果。官方ember-level-add-terrain与windward-create-room guard均为null。复用现有EmberTerrainTile/EmberLevelAssetService/EmberTerrainEditing，无安装包、框架升级或PackageCache修改。

## 实际范围

32个原内容Scene中主体排序2的10824格改为EmberTerrainTile规则资产，10套真实贴图材质及兼容变体，另外为前两关建立显式对齐资产，总287份资产。只改变主体Tilemap组件序列化，其他组件、对象身份、Transform、Grid、TileAnchor、碰撞、Effector、机关、平台、草皮细节/背景/装饰、Room/Graph/能力/出生/恢复均不变。见[逐Scene保护](evidence/terrain-rules-20261102/scene-protection.json)，32/32均仅主体Tilemap改变。

两关也是规则瓦片，不冻结成旧普通Tile。为保留原外观，相同原材质/图块在已知邻域下保留原视觉变体，邻域变化后匹配新规则；手工装饰不自动重画。每材质覆盖256种输入，优先使用原地形观察到的同材质邻域图片，未具备原图样本的组合按四向边优先、对角次之复用最近现有图，确定性回退，不擅自镜像/旋转或生成新美术。稀疏材质的孤立/细条组合仍受原图完整性限制，可用手工瓦片覆盖；不宣称所有任意新组合都经过美术签收。

权威目录：Assets/Game/Development/Windward/TerrainRules20261102/terrain-rules.json，网页dist/terrain-rules.json为相同字节副本。邻域位序右/上/左/下/右上/左上/左下/右下；网页Y向下时上对应y-1。材质按真实Sprite纹理区分，共用windward.ground几何连接组，避免相邻不同地形产生物理缝。木饰与藤草等非地形保持手工。

## 前两关偏移问题与修正

第一次重开检查发现576格顶点偏移：EmberTerrainTile刷新锁定矩阵，不能沿用普通Tile每格矩阵。失败证据在.utmp/terrain-rules-20261102中执行脚本与过程；已修正为前两关显式unityAlignment=(0,-0.125)材质顶点对齐，Grid/Transform/TileAnchor不变，Tile矩阵单位化。不能把root的0.375移位误当作Tilemap实际偏移。最终保存重开32Scene，10824格、43296渲染顶点与迁移前逐个匹配，errors=[]，见[重开核对](evidence/terrain-rules-20261102/reopened.json)。图形和碰撞没有靠移动场景补偿。

A→B唯一宽口、方向与Y[-11,3]保持；B→C仍待第三关定稿。A/B accepted-draft-state保留旧sceneSha256After作为历史，新增sceneSha256Current和迁移证据。后续先以sceneSha256Current核对当前Scene，再对照原冻结sourceFingerprint；正常规则迁移改变Scene SHA不意味着来源丢失，不能重放旧(3)/(4)稿恢复普通Tile。

## 使用与写回契约

网页仍http://127.0.0.1:8794/，原Chrome缓存主键/校准备份/rooms.json全部不变。本轮原本服务已停止，按原8794恢复；当前保留服务。刷新页面，选“规则地形（自动拼接边角）”与材质，直接使用铺地块/擦除；自动按1格画主体并同步原实体碰撞层。移动/删除刷新受影响邻域，Undo/Redo保留完整草稿。手工瓦片按钮切换为固定外观，装饰/草皮/原生平台保持手工。

Unity入口Windward/关卡/规则地形画笔，选主体Tilemap后“从所选主体自动绑定”，绑定原碰撞层/实体Tile与材质。左键绘制、Shift擦除；服务Paint将视觉和原实体碰撞放入同一个Undo事务，原碰撞Tilemap保持权威。视觉材质Physics=Decoration是因为碰撞由既有独立层承载，不可仅用普通Tile Palette画视觉层后假称碰撞已同步。

网页patch新增terrainRuleCells，记录显式编辑过的邻域；未触碰旧稿不重画。新增项保存terrainGroup/ruleSourceTile/terrainMask/unityRuleAsset。导出还含terrainRulesRevision和resolvedRuleTerrain。回写准备必须先configureTerrainRules读取目录，再materialize(shapedRoom(source,patch),patch)，用resolvedRuleTerrain核对结果。禁止沿用旧prepare脚本未加载规则目录就写普通Tile。

Unity回写对带terrainGroup的主体项调用WindwardRuleTerrainAuthoring.ResolveDraftTile(map,item)，根据已登记group/source选择资产并处理当前map的对齐配置，不直接信任JSON传入任意路径。不对规则瓦片继续设置旧Sprite Pivot矩阵；前两关使用Aligned资产+单位矩阵。新房/其他旧房仍核对实际world cell origin再写。保留原生单向平台独立流程，不能纳入此主体规则替换。rooms.json继续冻结，旧export_rooms.py仍不能用于忽略矩阵/规则缓存Sprite回读。

## 验证与边界

主动MCP编译/域重载完成，最新Editor MVID 10651c50-115f-4a48-b208-4278797ff70a，ResolveDraftTile新API已加载；非编译/更新，Console error/warning=0，B02Candidate dirty=false。中途有查询脚本类型/作用域失败及一次项目代码Debug.Log规范警告，已修正，未隐去历史；不是项目编译通过的替代证据。

Unity增量检查2560条材质邻域与网页表逐项一致；临时场景5种图形（矩形、L、内洞、孤立、窄条）、实际TilemapCollider2D覆盖、擦除、Undo/Redo通过，[增量结果](evidence/terrain-rules-20261102/incremental.json)。27项Node相关检查通过，最后网页导出改动语法检查通过。独立IAB实测L形3格+3碰撞和撤销，无浏览器error；未触碰原Chrome。未Play/全路线/长试玩/构建/提交/推送/发布；性能和任意新图形美术仍待后续逐房体验及统一验收。

回退：.utmp/terrain-rules-20261102/before保留32原Scene及两份采用状态；先保护后续新增草稿，再逐文件审阅恢复，保持新的规则资产与代码引用一致，不删除旧证据或整库reset。生成、迁移、对齐与验证脚本在同级；不得直接重复migrate.cs.txt，存在SHA防重放。主要结果见[应用回执](evidence/terrain-rules-20261102/applied.json)。


独立浏览器导出核对：本轮自动下载的Downloads/Windward-地形草稿-2026-11-02 (5).json是工具测试稿，不是用户定稿，不得自动采用；已复制到.utmp/terrain-rules-20261102/browser-test-export.json。验证包含terrainRulesRevision、2个resolvedRuleTerrain和Aligned资产引用，浏览器error为空。后续只采用用户明确交付的新文件。正式制作handoff回执32份路径见evidence/terrain-rules-20261102/production-receipts.json。
