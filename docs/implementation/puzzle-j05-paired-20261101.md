# J05 成对实际接口规范化回执（2026-11-01）

按用户最新授权继续J05，已在原候选上完成普通接缝与连续两槽宽口两对样板的实际制作和保存，共4房、3张共享图。没有重建房间、A/B草稿或整关，没有启动Play、F02定向诊断、连续路线或恢复长测。**本批完成制作，不把构造检查记成统一通行、恢复、镜头或人工验收通过。** J05状态为“实物样板已制作，统一验收待完成”，J已验收仍3/9，M0 6/6、M1 8/8、M2 1/6及原M3暂缓保持。

## 本批实际样板

全部路径位于 `Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/`，沿用原roomId、内容Scene GUID、端口ID、检查点ID与原显式连接方向。

| 样板 | 原接口 | 已保存的新接口与格框 | 其他影响 |
|---|---|---|---|
| PrologueA ↔ PrologueB | Right/1 ↔ Left/1；锚点(20,-1.25)，触发沿边长4 | 仍使用原端口ID，采用1槽Walk；共同锚点(20,-0.75)，固定槽长23/3≈7.667。两房格框40×22改40×23，左下角不变 | B的Right/0保留旧区段和原锚点(60,6.083333)，不把未迁移口冒称标准；B默认出生和原检查点恢复点随局部支撑调整 |
| WindAboveMantis ↔ EndOfForest | opening-east-passage ↔ opening-west-passage；共同范围176.75—190.75，长14 | 原Opening ID及两槽身份保留；共同范围174.416667—189.75，长46/3≈15.333；锚点(283,182.08334)，通行类型Walk，每端仍一个触发器/跨口所有者 | Wind格框40×24改40×23，左下角不变；End由44×23改80×23（2×1），连接格框下边从167.75改166.75以对齐固定槽。原内部地形/机关不平移、不裁掉右侧44米内容；新增格框空余区域待后续制作与镜头处理 |

End连接格框基准变化是本批明确列出的边界方案，**图节点authoredWorldOrigin没有改变，原地形和机关根Transform没有搬动**。旧R4接缝辅助对象保留FileID，改用零原点局部表示并重建世界轮廓；样板出口触发区和镜头触发边界的位置变化属于本批授权范围，不能把它们写成“所有Transform完全不变”。原检查点触发对象及其Transform保留，只修改需要落在新支撑上的RecoveryPosition。

## 实际地形与引用落地

- 两侧各选定8米接缝制作区域，保留Grid、Tile Anchor、源Tile资产和原材质。共清理272个选定原生Tile单元（28/51/79/114），包括对应可见地形层；秘密墙层和其他机关对象未删除。源地形是原生Unity Tile，未强行转换成EmberTerrainTile；沿用既有候选生成器的原生格编辑/Undo方式，使用正式GetWorldCellSize/Refresh处理网格与碰撞刷新。未调用不能适配原生Tile的样式Stamp/Paint，也未更改Grid来凑尺寸。
- 接口内侧2米为同高连续平段，外侧以斜面接回原支撑；补入4份可见白盒支撑网格，使用原Sprite-Unlit-Default材质和原物理层。Mesh资产位于 `Assets/Game/Development/Windward/LevelAuthoring/NormalizationJ05Paired20261101/`。End复用原R4接缝对象，其余新增局部支撑对象；没有增加玩法机关或修改玩家速度、碰撞体、能力、次数、CD。
- 已同步所选入口到达点、受影响默认出生与检查点恢复位置，以及实际Portal、完整开口范围、镜头触发格框。原检查点ID/触发对象保留。既有RoomTrial正式入口由描述的StartSpawn捕获新位置，未批量覆盖旧PlayerConfig、正式入口或正式存档。
- 3张共享图实际引用相同描述，已一并列入改动和回退：`ConnectionClosure20261031/Prologue/Prologue_Graph.asset`、`ConnectionClosure20261031/Forest/Forest_Graph.asset`、`ForestAbilityMigration20261031/Forest_AbilityMigration_Graph.asset`。图上调整样板块位置使接缝直观对齐，连接、方向、能力入口资格与authoredWorldOrigin保持。森林共享影响不是隔离副本。
- 房间当前验收状态已失效更新为待统一验收，并明确列出标准端口；未迁移的B Right/0及Wind Bottom/1、Left/2保持原锚点与旧口状态。旧证据保留，但受影响接口不继续沿用旧几何通行结论。

## 支持增量规范化的功能修正

原v1固定几何仍为40×23基础块及每边每块3槽。本批增加端口/Opening的显式`geometryVersion`，`WindwardRoomPuzzleStandard.VersionFor(room,port)`提供有效版本；Opening生成Endpoint时保留该字段。

- 房间版本1仍表示全房标准，端口0继承房间版本，不能借旧区段规避标准约束。
- 迁移中房间版本0可仅将实际完成的端口标为1；未迁移口仍是0，不自动获得标准资格。旧区段只能服务未迁移口，标准口仍强制固定边界、槽位、开口、触发覆盖与通行类型。
- 标准1只能与标准1匹配；1与0混接仍拒绝。旧0/旧0保持原历史兼容。Board按实际候选端口判定，支持迁移中房间的标准口，并继续拒绝其旧口拼接。
- 静态出生支撑检查补为脚底左/中/右射线，并要求向上接触法线，避免仅中心射线漏掉斜面边缘支撑；这是编辑预检修正，没有更改运行时运动或支撑算法。

## 编译、保存与构造核对

已按当前包规范主动MCP编译、确认域重载与新API加载，再读Console。显式编译后首先确认运行程序集 `c8a3b9ee-7835-432c-9571-040b0a197747`、编辑器程序集 `08bdd877-9909-4c60-b6b9-e11846120520`；资产刷新再次重载后的最终MVID分别为 `5adff9ef-a749-48a9-b4db-41d95de989cb`、`788d3eea-b646-47ea-afb6-689c6dcebb95`；本批运行时代码变更仅为接口元数据/标准验证，不能再写“Runtime MVID未变”。最终状态和Console见[编译与清理记录](evidence/puzzle-j05-paired-20261101/final-state.json)。

制作前先在临时描述/共享图副本校验并保存[完整旧新计划](evidence/puzzle-j05-paired-20261101/plan.json)，随后应用，见[实际修改/格子/支撑/恢复点记录](evidence/puzzle-j05-paired-20261101/applied.json)。落盘后重新加载四个内容场景，只做[保存后构造核对](evidence/puzzle-j05-paired-20261101/saved-construction.json)：

- 4个所选入口静态安全，4个默认出生静态安全，全部5个现有检查点恢复位置静态安全；所选白色预留区冲突为0。
- 每个所选口恰有一个实际Portal，锚点和完整触发尺寸与声明一致；4个白盒Mesh及材质可重新加载。
- 3张共享图静态校验通过，未迁移三个接口的实际锚点保持。连接与能力入口语义未变；原未序列化的空abilityEntrances字段在保存后显式写成[]，不是新增资格。
- [身份与Transform审计](evidence/puzzle-j05-paired-20261101/identity-and-transform-audit.json)确认4场景全部原有FileID保留，原房间/场景meta哈希不变。除明确的Portal、镜头边界和重建接缝辅助对象外，没有原对象Transform改变。

以上是制作完整性、数据和静态碰撞核对，不是角色真实输入/通行、危险区恢复、镜头体验或统一测试。没有运行旧M3 25项，未追加F02或任意Play。

## 失败保留、保护与回退

首次内存实施脚本误从Tilemap读取sharedMaterial，在执行前编译拒绝，已改为读取CompositeCollider2D；准备副本首次保留End旧区段也被标准校验拒绝，移除的只是已全房规范化End的旧区段。两者均未写原资产，源和错误分别保留。

首次实际应用遇到Unity MissingComponent对象不适用`??`，事务回退；第二次失败因Unity将新Mesh名称规范为文件名，归属检查拒绝复用。两次失败记录均保留；11个原资产/场景/图字节核对恢复一致后，核对新网格在批前不存在、失败清单及GUID，再复用本批网格并完成应用，没有删掉失败资产或改写用户原网格。见[回退核对](evidence/puzzle-j05-paired-20261101/apply-r1-rollback.json)、[新网格归属](evidence/puzzle-j05-paired-20261101/failed-mesh-ownership.json)及原始failed文件。

保护核对曾发现ProjectSettings的runInBackground由批前0保存成1；已通过PlayerSettings恢复为false，并按精确批前字节复核SHA256，preloadedAssets保持原有空集合。差异与恢复见[项目设置恢复](evidence/puzzle-j05-paired-20261101/project-settings-restored.json)，不把这项偶发保存留作本批改动。

本批40791路径保护包括全部既有隔离库与历史失败；最终[保护清单](evidence/puzzle-j05-paired-20261101/protection-final.json)区分有意修改的样板资产与意外差异。原76冻结集合不重写，受本次样板影响的文件列为新版本；其旧哈希和原证据保留。106字体、未选房间和正式存档不变。共享能力图的原始备份通过完整文件SHA256确认，见[共享图备份证明](evidence/puzzle-j05-paired-20261101/shared-graph-backup-proof.json)。

逐文件回退源在 `.utmp/j05-paired-20261101/before/`。按计划列出的5份代码、4份房间描述、4份场景、3份共享图和本批文档恢复；新增Mesh与meta单独审阅，保留失败证据，不用git reset/restore或目录删除覆盖其他工作。源码回退同样须主动MCP编译。没有框架升级/部署、正式路线采用、正式存档迁移、构建、提交、推送或发布。

## 下一执行点

J05两种宽度的实际样板已经落盘，统一验收待完成。下一推进J06一跳邻接/延迟复用和J07按宽高的镜头行为，再据成对方案扩J08存量规范化及J09收束。End的2×1格框尤其需要J07长轴镜头配置，白盒支撑还需后续美术整理。功能与受影响接口完成后统一冻结测试矩阵；只复测变更依赖，不回头追旧F02定向诊断。最终完整候选试玩M6.05仍未交付。
