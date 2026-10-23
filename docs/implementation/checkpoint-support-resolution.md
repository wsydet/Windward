# 四个森林检查点：复活原点、落地位置与平台支撑

2026-10-19。核对 Rest、Sticker behind、Wind above Mantis、Crossroad 四个检查点。此前 23、13、7.75、7 单位的数值只查询了带实体碰撞组件的 Tilemap 格位，遗漏了 RuleTile 生成物自带的碰撞。它们不是“完整地面距离”，不能据此移动检查点或判定悬空。

结论：四处下方均有由 Platform RuleTile 生成的单向平台候选；三个点的近处支撑此前被遗漏，Rest 仍有 5 单位的原点至平台顶间距。已有源代码和序列化支持这些结论，实际落地/控制恢复尚未运行验收。当前移动惯性、旗跳和墙跳未改；Mountain 只读，S2 未通过。

## 证据入口

- [逐点来源、生成平台与原代码证据](../../Migration/Mountain/checkpoint-support-audit.json)：4 点、34 个房间内生成平台候选、代码行号/片段、动画事件和哈希。
- [森林场景 BoxCollider 初始配置](../../Migration/Mountain/checkpoint-support-boxes.json)：242 个已序列化盒碰撞器，含父链、世界范围、所属 Rigidbody 与脚本。它们与 Tile 生成物分开统计。
- [结果摘要](evidence/checkpoint-support-summary.json) 和 [独立复核](evidence/checkpoint-support-integrity.json)。
- [解析脚本](../../Tools/Resolve-WindwardCheckpointSupport.py) 与 [复核脚本](../../Tools/Validate-WindwardCheckpointSupport.py)。

## 原复活代码的准确含义

1. `RebirthArea.Start()` 第 14–18 行把自己的 `reBirthPos` 写为 Transform 世界位置，但玩家并不读取这个字段。四个 Prefab 序列化的 `(0,0)` 不能解释为实际出生坐标。
2. `RebirthControl.OnTriggerStay2D()` 第 106–111 行遇到 `BirthArea` 后，直接执行 `rebirthPos = collision.transform.position`。记录的是触发器所在物体原点，不是玩家进入位置、碰撞点或平台顶。四处 Collider offset 都为零，因此本例触发器中心和该原点恰好一致。
3. `Back()` 第 66–70 行直接 `ts.position = rebirthPos`。下面表中的“传送原点”是该检查点最后写入且没有后来覆盖时，代码将玩家 Transform 送到的位置。
4. `Rebirth()` 第 73–95 行恢复控制，设置 `isInAir=true`、`isOnGround=false`，清零 `speedX/speedY` 等状态。它不是贴地投影，也不保证恢复瞬间已经站地。`PlayerControl.FixedUpdate()` 第 162–177 行仍把 `controlVelocity + platformVeloctiy` 写给 Rigidbody；该复活函数没有显式清除 `platformVeloctiy`，因此不把“清零 speedX/Y”扩写成总速度一定为零。
5. 原玩家 Animator 引用的 death Clip 在局部时间 1.3333334 声明 `Back`，rebirth Clip 在 0.53333336 声明 `Rebirth`。这只是 Clip 内事件时刻，未模拟状态转换/速度，不能相加当成真实死亡等待时间。

`OnTriggerStay2D` 没有死亡状态过滤或检查点优先级；后续回调仍可能覆盖记录。保留原跨房间触发范围，不为迁移擅自裁剪。本轮四个传送原点都不在另一个启用检查点盒内；这不替代移动中的触发器回调竞争验证。

源码位置：[RebirthControl.cs](../../../Mountain/Assets/Script/RebirthControl.cs)、[RebirthArea.cs](../../../Mountain/Assets/Script/RebirthArea.cs)、[PlayerControl.cs](../../../Mountain/Assets/Script/PlayerControl.cs)。原代码不迁入新工程。

## 遗漏支撑的来源

Platform 图的 `m_TileObjectToInstantiateArray` 指向 `Assets/Prefab/platform_5.prefab`（GUID `68f00d58e3ade574786049a638e4ce6f`），相关格子的实例化索引有效。Left/Inside/RightPlatform RuleTile 的默认项和全部规则也指向同一 Prefab。

`platform_5` 是 **Tile 生成的静态单向支撑，不是随风移动的机关**：Tag=Platform；BoxCollider2D enabled、非 trigger、usedByEffector，offset=(0,0.35)、size=(1,0.3)；PlatformEffector2D enabled、one-way=true、surfaceArc=179.5°，没有移动脚本或 Rigidbody。SpriteRenderer 关闭，由 Tilemap 提供图像。

只读核对旧 `com.unity.2d.tilemap.extras@2.2.5` 的 RuleTile.cs，脚本 GUID 与 Tile 资源一致。`StartUp()` 第 380–382 行把生成物局部位置设为 `CellToLocalInterpolated(cell + tileAnchor)` 加规则位移，并覆盖旋转、缩放。本批规则/格矩阵和朝向矩阵为 identity；因此生成盒顶是世界锚点 Y+0.5。**Prefab 文件原先保存的根 X=-1.25 被 StartUp 覆盖，不能重复加到格位上。** 仅阅读了旧 PackageCache 源码及哈希，没有修改或复制其目录。

全三关还有 23 个图、114 个格子引用此生成 Prefab（序章 4、森林 95、山顶 15）。本次完整展开四个目标房间的 34 格，并对森林全部 95 个生成引用独立复核下方支撑，避免漏掉跨房间更近的平台。其余房间仍需后续完整生成物迁移与物理验证。

此前 `visual-only` 是 Tilemap 本体的组件分类，不包含生成 Prefab 的 Collider；迁移时必须把这条来源链一并消费，不能把这些 Platform 图当纯装饰删除。

## 逐点结论

以下坐标均为旧世界坐标。平台顶为静态预测；最后一列是使用旧实体碰撞盒、无水平移动且正常落在该平台时的条件落地 Transform Y，不是已观察到的运行结果。

| 来源房间 | 传送原点 XY | 原格顶间距 | 生成平台顶 Y | 原点至平台顶 | 条件落地原点 Y |
| --- | --- | ---: | ---: | ---: | ---: |
| Rest / 572031565 | (207, 100.75) | 23 | 95.75 | 5 | 95.736132 |
| Sticker behind / 754588450 | (97.5, 81.75) | 13 | 80.75 | 1 | 80.736132 |
| Wind above Mantis / 1490415776 | (249.5, 178.5) | 7.75 | 176.75 | 1.75 | 176.736132 |
| Crossroad / 1658144489 | (226, 120.75) | 7 | 119.75 | 1 | 119.736132 |

旧玩家实体盒 offsetY=0.848868、height=1.67，脚底比 Transform 原点高 0.013868；脚底至平台间距分别为 5.013868、1.013868、1.763868、1.013868。两种朝向下实体盒的水平投影都被对应平台行覆盖。这里只用旧盒解释原行为，没有据此修改 Windward 碰撞体或手感。

### Rest

检查点 `forest/572031565/6271823670815076622/checkpoint-9025530827235013759`；触发盒 X=205..209、Y=95.75..105.75，传送原点在盒中间。Platform 图格 `[-18..-15,-11,0]` 生成 X=205..209 的平台行，顶 Y=95.75；本点 X=207 位于两格接缝，两种玩家朝向宽度均有覆盖。

该房间无已登记的移动机器、云或塌陷主机关，不需要假设动态平台从远处赶来才能解释支撑。原复活逻辑将玩家恢复为空中状态，因此静态证据允许从原点下落到这排单向平台；**是否完整下落约 5 单位、控制恢复观感是否合理仍待原版/重建运行对照**。不是已证明站地，也不据此降低检查点。

### Sticker behind

检查点 `forest/754588450/6271823670815076622/checkpoint-9025530827235013759`；触发盒 X=95.5..99.5、Y=76.75..86.75。Platform 图格 `[-17..-14,-9,0]` 生成 X=94..98、顶 Y=80.75 的平台行；复活点 X=97.5 对应最右格，旧实体盒两朝向都仍在行内。

同房间塌陷平台初始位置 (97.5,86.25)，其盒范围 X=96..99、Y=85.75..86.75，在复活点上方；另一个位于 (109.5,92.25)。它们不是此处下方近支撑。BrokenStone 按计数和占用自行恢复，没有直接的玩家死亡复位分支，不能把其可用时刻与复活动画同步。原检查点仍保留对其他房间格位的 4 条边界/范围关系。

### Wind above Mantis

检查点 `forest/1490415776/6271823670815076622/checkpoint-9025530827235013759`；触发盒 X=247.5..251.5、Y=173.5..183.5。Platform 图格 `[-16..-13,-3,0]` 生成 X=247..251、顶 Y=176.75 的平台行，是复活原点下方的近支撑候选。

Mantis 初始/复位原点 (254.5,180.5)，两个盒的 X 范围约 253.15..255.85 和 253.1..255.9，都不覆盖复活点 X=249.5，且顶面高于复活原点。蒲公英位于 X=270.5，碰撞是触发用途。**不需要把 Mantis 当成复活点脚下初始支撑，也不能因房名推定复活必须站在它上面。**

MoveMachineControl 在玩家 dying 且满足条件时启动回程；自身循环会禁用碰撞，动画 Back 才回到 Start 捕获的位置，ReBirth 再开碰撞。它不跟随玩家 checkpoint 坐标重定位，也不保证与玩家 Back 同一帧就绪。保留这些独立生命周期，S4/T04 接线时再验证。

### Crossroad

检查点 `forest/1658144489/4419733978027437411/checkpoint-9025530827235013759`；触发盒 X=224..228、Y=115.75..125.75。Platform 图格 `[0..5,-10,0]` 生成 X=223..229、顶 Y=119.75 的平台行；复活点 X=226 位于两格接缝，实体盒宽度覆盖通过。

同房间的两块塌陷平台初始位置 (231.5,144.25)、(237,158.25)，蒲公英 (210.25,151.25)、(225,143.75)，均不构成该点初始下方承托。之前 7 单位格顶间距主要是没有计入该单向平台行。房间还有其他检查点，工具已按这一个来源实例 ID 精确选择，不能只按房间名称合并或替换。

## 验证与欠项

本次静态验证通过：154 份旧来源哈希、334 份 Tilemap 实例哈希、242 个场景盒配置；森林全 95 个生成引用的近支撑交叉检查；四处原点、触发盒、跨房间格位关系与既有证据完全一致；旧玩家左右朝向的水平支撑覆盖一致。没有发现位于预测平台与复活脚底之间、更近的已序列化实体 Box 支撑。

复跑：`python Tools/Resolve-WindwardCheckpointSupport.py` → `python Tools/Validate-WindwardCheckpointSupport.py` → `pwsh -NoProfile -File Tools/Build-WindwardContentCatalog.ps1`。主目录 schema 12。解析开发时一次按房间选中多个检查点的断言失败已保留在 [失败记录](evidence/checkpoint-support-parser-notes.txt)，未作为产品故障。

尚未验证 Unity 生成实例的实际生命周期、单向碰撞/Layer 矩阵、死亡回调先后、残留平台速度、横向输入下落、原版与 Windward 的最终停稳姿态，以及 S4 完整复活链。条件落地坐标不能用于替换保存点；迁移应保留原触发范围与复活原点，再通过正式框架能力重建这些支撑。手柄暂缓，不新增阶段验收，不跳过 S2。
