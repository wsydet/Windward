# 三关 Tilemap 实例级静态重建依据

2026-10-19。本轮承接背景、装饰与 Tile 子资源目录，展开实际场景中的 Tilemap 实例。Mountain 只读，输出仅位于 Windward 的 Tools、Migration、docs；不改变玩家方案、场景、Unity Play 现场或普通跳契约。S2 尚未完成，手柄暂缓；不计为 S3/S7/S8 接入或验收。

## 产物与范围

- [实例总目录](../../Migration/Mountain/tilemap-instance-catalog.json)：来源哈希、逐实例路径/哈希、数组覆盖异常、场景内嵌资产和独立序章对照。
- [逐实例清单](evidence/tilemap-instance-audit.md)：334 个实例的来源身份、启用状态、组件角色和格子数。每个实例单独存于 `Migration/Mountain/TilemapInstances/`。
- [完整性和交叉验证](evidence/tilemap-instance-integrity.json)：334 份文件哈希、44 份 Mountain 来源哈希、33 个隐藏墙对照、异常槽位的实际使用情况及 17 个内嵌 Sprite 格子的坐标。
- 提取器：[Resolve-WindwardTilemapInstances.py](../../Tools/Resolve-WindwardTilemapInstances.py)；独立复核：[Validate-WindwardTilemapInstances.py](../../Tools/Validate-WindwardTilemapInstances.py)。主内容目录升级为 schema 10 并关联本批数据。

| 关卡 | Tilemap 实例 | 非空实例 | 有效格子 |
| --- | ---: | ---: | ---: |
| 序章 | 40 | 22 | 3,071 |
| 森林 | 194 | 135 | 37,229 |
| 山顶 | 100 | 73 | 11,168 |
| 合计 | 334 | 230 | 51,468 |

统计包含层级禁用对象。森林父实例 `75565365` 下 Secret 29 格、Collsion 332 格、Platform 8 格非空但禁用；应保留禁用状态，不自动激活。

## 数组与父级变换

逐层应用 Prefab 基值、嵌套实例及场景覆盖，解析 stripped 对象别名。每层先应用最终 `Array.size`，保留未覆盖前缀；新增原生值类型槽位按明确的零值结构展开。未知字段、数组类型、未支持的新增对象或非平面变换等直接报错，不猜测。

旧序列化包含最终长度之外的历史元素覆盖。本轮保留 7,141 条此类覆盖于 `truncatedArrayOverrides`，不扩充数组、不恢复已截断格子。该处理及开发失败留证见 [解析失败记录](evidence/tilemap-parser-initial-failure.txt)。新增槽位语义属于静态解释，仍需未来 Unity 重建验证；不能以静态检查代替引擎反序列化验收。

每格记录 XYZ 整数坐标、Tile/Sprite/矩阵/颜色/实例化对象索引、Flags、Tile 来源、Sprite 解析状态、世界锚点和世界格子四边形。索引表、Tilemap 整体颜色/锚点/朝向矩阵、Grid 配置、Renderer、Collider、Rigidbody 配置和层号均另存。父链逐节点保留源行号、局部位移/旋转/缩放、覆盖记录、激活状态，并输出世界 4×4 矩阵。

本批支持并检查到的是矩形 Grid、无 gap、默认 swizzle、XY Tilemap。世界格子四边形用于重建格位，未计算 Sprite 实际轮廓或最终碰撞路径；不能将它当作 Sprite 网格或碰撞多边形。

## 视觉层与碰撞层

按实际启用 Renderer、TilemapCollider、所属 Rigidbody/Composite 配置分类，未按 Ground、Platform、Secret 等名称推断功能。

| 配置角色 | 全部实例 | 非空实例 |
| --- | ---: | ---: |
| 仅视觉 visual-only | 267 | 189 |
| 仅实体碰撞 solid | 32 | 32 |
| 视觉与触发 visual+trigger | 32 | 6 |
| 仅触发 trigger | 1 | 1 |
| 无上述启用组件 neither | 1 | 1 |
| 视觉与实体碰撞 visual+solid | 1 | 1 |

此表是组件配置分类；实际是否渲染/参与物理还须结合 `activeInHierarchy`、`tilemapEnabled`、Rigidbody 模拟配置及每格 ColliderType。比如 Platform 名称不意味着平台碰撞。隐藏墙触发层也不等于实体墙。

2026-10-19 后续补充：已在 [检查点支撑专项](checkpoint-support-resolution.md) 确认 23 个图、114 格通过 Tile 的 GameObject 引用生成 `platform_5`，其自身有单向 Collider。因此本表的 `visual-only` 只描述 Tilemap 本体；不可据此忽略生成物的碰撞。四个目标房间的 34 格生成物已展开为静态候选，其余仍待完整迁移与 Unity 验证。

旧 Composite 生成缓存含 21,965 条覆盖，保存在 `excludedGeneratedCompositeCacheOverrides`，未当作可直接使用的生成结果。真正重建时应在 Windward 通过 Unity 正式生成并核验 Composite 连通性、触发范围和原路线。格子和相机数据均不用于推断安全区。

## 保留的源异常

16 条 `NaN` 颜色通道覆盖分布在 4 个槽位、3 个 Tilemap：

- 森林 `518576824` 和 `1820702166` 的 Secret 各有颜色槽 0 的 4 通道 NaN，但两图均为 0 格。
- 山顶 `845093209` 的 Background3 颜色槽 1、2 各有 4 通道 NaN。该图 81 格实际只使用槽 0（17 格）和槽 3（64 格）。

因此有效格子使用这些 NaN 槽位的数量为 **0**。保留原始字符串及覆盖证据，没有擅自转换为透明/不透明，也不将其报告为已证实的画面故障。

山顶 Background3 另有 **17 格**引用场景内嵌 Tile `106383120` 和 Sprite `1124555655`，分别位于 `Assets/Level/Level-Top.unity` 的第 183、140629 行。Sprite 有序列化网格数据，但 `m_RD.texture.fileID=0`。总目录保留两资产的完整配置与原始 YAML，复核报告列出 17 格坐标。未猜测替换为 Square，也未证明其在旧 Unity 中的实际显示结果。

这些无 GUID 的场景内嵌资产补充了上一轮外部 GUID 图的范围，不改变上一轮“已扫描外部视觉 GUID 无未解析项”的限定结论。目标 GUID/fileID 绑定、材质显示和内嵌 Sprite 的实际表现留待后续正式重建核验。

## 已执行验证与边界

- 334 个实例身份唯一、JSON 严格解析通过、有效格子无重复；总数与分关计数一致。
- 334 份实例输出、44 份旧场景/Prefab 来源及依赖的项目证据 SHA256 校验通过。
- 有效格子各索引边界、Tile/Sprite 来源解析通过；使用中的索引槽 `m_RefCount` 与实际使用次数差异为 0。
- 先前独立序章提取的 4 个碰撞图共 988 格，坐标及世界锚点对照通过（世界坐标比较到小数点后 5 位）。
- 先前独立解析的全部 33 个隐藏墙，格子数、世界原点和激活状态一致；非有限颜色槽实际使用数为 0。

复跑顺序：`python Tools/Resolve-WindwardTilemapInstances.py` → `python Tools/Validate-WindwardTilemapInstances.py` → `pwsh -NoProfile -File Tools/Build-WindwardContentCatalog.ps1`。使用 PowerShell 7（pwsh）读取 UTF-8 目录；本轮 Windows PowerShell 5 启动曾遭执行策略拒绝，放行进程后又在含中文的音频来源路径哈希处失败，切换既有 pwsh 后全目录审计通过。失败未写出新目录，没有改变系统执行策略。这只是静态数据流程。

尚未执行本批 Unity 导入、资源重绑定、Composite 重新生成、渲染/触发/碰撞运行验证、原路线可达性或 Windows 构建。当前移动惯性、旗跳和墙跳方案保持原状；普通跳节奏仍沿用 [维护交接单](S2-jump-rhythm-gap.md) 的接口边界。下一步可在本数据上准备分房间重建计划与格子/机关空间对照，运行实施仍按 S2→S8 门槛推进。

后续已完成 [分房间清单与空间对照](room-reconstruction-resolution.md)：32 个房间块加 1 个独立 Grid 组，217 个对象，保留跨房间格位关系。此项不改变上面的 Unity 验证欠项与 S2 门槛。
