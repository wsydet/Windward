# B02：规则瓦片在脚本域重载后丢失显示缓存

0.24.2消费复验（2026-10-28）：已核对用户安装的Ember0.24.2及B02恢复类加载，保持platformer-2d0.13.0部署身份。原Variant与混合Tile夹具连续两次真实域重载、制作保存重开及Editor正式试玩／返回编辑通过。Windows构建成功，但Player首次加载规则Sprite为null、普通Tile正常，两次返回Menu后退出码均0xC0000005，形成B03及独立退出异常。**B02的Editor修复通过，完整消费回归未通过，阶段2仍不签收，当前不能进入第三阶段。** 最新E00—E05、证据及边界见[0.24.2复验记录](../../implementation/b02-0242-20261028.md)。以下各旧版本结果保留历史范围，不据旧文再次升级／部署。


2026-10-27 · Windward 消费端最小复现与框架修复请求。仅涉及现有地形缓存生命周期，不重做编辑器、不要求升级或重部署模板。B01 非 Prefab 解析问题已关闭，与本问题无关。

## 环境和影响

Unity 6000.5.4f1；已安装 Ember 0.24.1，UPM commit `c83ecb13a4e16f1f070c2937a3bdb1cc157d6a05`，实际包指纹 `37114f04f9247d679574a2d1283257398c966f55`；Assets 活动模板 platformer-2d 0.13.0，部署身份不变。

候选 `Assets/Game/Development/Windward/LevelAuthoring/Candidates/E05Mechanisms.unity` 的 `E05 windward.mechanism.7`，引用自有 `AuthoringSecretWall.prefab` Variant。子 Tilemap 有 12 格，局部 Grid=(1,1,1)、Tile Anchor=(0.5,0.5,0)、CompositeCollider2D 轮廓数=1。Tile 为框架 `EmberTerrainTile`，资产 `SecretWallTile.asset` 的 fallback 是持久 Sprite `walls21_11`，不是临时图。源 Prefab、原正式三关未改。

## 最小复现和已取得证据

1. 打开上述候选，刷新 Tilemap 一次并保存。读取 (0,0,0) 的 `GetSprite` 得到 `walls21_11`；返回 Sprite 是运行生成的 `HideAndDontSave` 对象，AssetDatabase 路径为空。见 [cache-before-domain.json](../../implementation/evidence/e05-closeout-20261027/cache-before-domain.json)。
2. 在场景保持打开时进行一次真实脚本编译／域重载。此次是删除验收临时 Editor helper 后通过 Unity MCP 显式请求编译，加载的 Editor MVID 从 `c5618933-7889-4415-804c-ad05cc70da24`变为 `4c5a7b0f-0950-4791-8200-f0c90c00cbf1`；不能用仅刷新资产或 Console 清空替代本步骤。
3. 编译／导入已停止，`scriptCompilationFailed=false`；不要重开场景或手动刷新瓦片，先读取同一个实例。格子仍为12、碰撞轮廓仍为1、fallback仍有效，但 `GetSprite((0,0,0)) == null`。Scene 实际显示为空，范围线仍可见。
4. 对同图执行现有公开 `EmberTerrainEditing.Refresh(map,map.cellBounds)`，Sprite立即恢复为 `walls21_11`，格子、Grid、Anchor均未变。完整前后结果见 [cache-after-domain.json](../../implementation/evidence/e05-closeout-20261027/cache-after-domain.json)，现场图见 [secret-range-before.png](../../implementation/evidence/e05-closeout-20261027/secret-range-before.png)。
5. 整个 Unity 正常退出重开后的对照：同候选12格、1轮廓和 Sprite 均恢复，实际进程从97572变为125424。见 [after-reopen.json](../../implementation/evidence/e05-closeout-20261027/after-reopen.json)。因此已证实的失败边界是脚本域重载；不能扩大声称“完整进程重开必定失败”或“Player必定失败”。

## 已核对的公开能力与最小需求

`EmberTerrainEditing.Refresh`、原生 `Tilemap.RefreshAllTiles` 和工作台“重建当前 Tilemap 接缝”可手动恢复。包内 `EmberTerrainTile.OnDisable` 销毁 `_renderSprites`，`OnEnable` 重建字典，`GetTileData` 才把新 Sprite 赋回 Tilemap；源代码检查未找到这条缓存失效后的自动 Tilemap 重新求值接线。这个因果解释属于源码推断，实测事实以上述前后回执为准。

请先确认是否已有正式支持的自动生命周期入口。若有，请给出准确 API、调用时机、消费端接线示例及适用边界；若没有，请在框架自身修复临时渲染 Sprite 缓存销毁／重建与 Tilemap 引用恢复的一致性，使正常编译域重载后已有 Tilemap 自动恢复。消费端已有手动 Refresh API，不缺再增加一个同义刷新函数；缺的是无需作者手工补救的生命周期保证。不要要求项目遍历每帧刷新、改 Grid、替换全部旧 Tile、重铺地图或修改 PackageCache，也不要要求把全部生成 Sprite 烘焙进项目来规避缓存问题。

## 回归验收

- 在已打开的消费项目场景、Prefab Variant 实例上，真实编译／域重载后立即检查：占格、TileBase引用、规则选择、颜色／矩阵、排序、Grid、Anchor、碰撞、Prefab关系不变，GetSprite非空，Scene与Game画面可见，无需手动点重建。
- 覆盖 fallback、至少一个命中规则、旋转／镜像、自定义尺寸；普通 Unity Tile 及现有图集不能被误改。连续两次域重载不能不断累积临时 Sprite。
- 保存重开场景、正常重开 Unity、正式生命周期试玩／停止、Windows构建及Player首次加载应有分别记录，不以一个路径通过推导其余路径通过。
- 原有铺设、扩展、擦除、邻域刷新、Undo／Redo仍正确；不每帧全场扫描或无差别重铺，不把大图恢复变成持续卡顿。
- 提供包内最小自动用例、消费端复现步骤及明确支持边界。修复应局限于缓存生命周期或已存在的扩展接线，不扩大为重做工作台。

Windward 本轮没有复制通用缓存系统。B02 未关闭前，第二阶段保留地形制作恢复阻断，E06／W12和第三阶段新玩法不启动。
