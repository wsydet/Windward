# Confiner、关卡出生与出口迁移记录

日期：2026-10-18。沿用 Ember 0.20.0 / platformer-2d 0.5.0；本轮是 S2 等待 T01 时的静态来源整理，没有升级模板。

## Confiner 边界

递归扫描三关及引用 Prefab，发现 2 个旧 CinemachineConfiner，均在森林，均启用；序章/山顶没有发现该 Confiner 配置。旧实现依据只读的 Cinemachine 2.8.9 源码核对：m_ConfineMode=0 为 Confine2D；m_ConfineScreenEdges=1 在正交相机下约束屏幕边缘；m_Damping=0。每个边界为一个四顶点 PolygonCollider2D，已应用碰撞 offset、父级缩放、嵌套实例与外层场景覆盖。

| 所属森林块实例 | 多边形世界 min XY | 多边形世界 max XY |
| --- | --- | --- |
| 1658144489 | (203,117.74992) | (243,177.75008) |
| 7665112017050687200 | (60,9.7512225) | (100,43.7487775) |

完整数据保存逐路径世界顶点，不能仅保留 AABB 来替代未来可能非矩形的边界。本批实际多边形为轴对齐矩形；相机镜头 OrthographicSize=11.25，ModeOverride=0 保留来源配置，不据此断言运行时主相机投影状态。

**这些坐标是边界多边形，不是最终相机中心可移动范围，也不是安全区。** 屏幕尺寸、宽高比、投影与运行时镜头状态会参与实际约束求解，本轮 `runtimeCameraCenterRange` 明确保留 null。未自动把旧 Confiner 数据转换成新项目 CM3 资源。

每个 Confiner 已关联两个引用同一虚拟相机的 CameraCheck 来源，其中一个为前轮发现的禁用子检查对象。关联键用于追溯，不把禁用项算作有效运行切换入口。源相机和边界的层级状态、组件配置、GUID/fileID、行号、属性覆盖全部保留。

## 关卡起始位置

按三关实际 PlayerControl 实例定位玩家，确认 Player 标签，解析完整父链。下表为序列化初始位置，尚未在 Unity 首帧验证：

| 关卡 | 起始世界 XYZ | 初始 rebirthPos | 初始玩家碰撞盒与检查点 |
| --- | --- | --- | --- |
| prologue | (-18.25,-7.25,0) | (0,0) | 与一个检查点重叠 |
| forest | (-16.69,-7.2599983,0) | (0,0) | 与一个检查点重叠 |
| summit | (-18.5,-6.25,0) | (0,0) | 未与检查点盒重叠 |

同时归档出生中心包含关系和旧玩家序列化碰撞盒的重叠关系，二者不混用。旧 RebirthControl 通过 OnTriggerStay2D 在接触 BirthArea 后更新复活位置；Start 未将该值设为玩家初始位置。因此不能把 (0,0) 当作新工程默认出生或已验证的初始检查点。

S4 必须通过正式关卡入口配置初始检查点/恢复记录，验证尚未接触后续检查点便死亡或保存退出的行为，尤其是山顶入口。此项属于既有检查点续玩要求的实施验证，不新增产品决定，也不据静态重叠结果声称旧游戏首帧必然出错。

## 出口与路由

三关各一个启用的 TpControl 出口，触发器为 BoxCollider2D，局部 size=(1,1)、offset=(0,0)，累计 scale=(1,15.5,1)，所以世界触发范围宽 1、高 15.5。

| 关卡 | 出口世界 XY | 世界 min XY | 世界 max XY | 显式来源路由 |
| --- | --- | --- | --- | --- |
| prologue | (142.00748,21.68597) | (141.50748,13.93597) | (142.50748,29.43597) | forest |
| forest | (324.56,190.14) | (324.06,182.39) | (325.06,197.89) | summit |
| summit | (368.14514,91.329124) | (367.64514,83.579124) | (368.64514,99.079124) | ending |

只读核对 EditorBuildSettings 的 enabled 场景顺序：Main menu→Prologue→Forest→Top→End；禁用 SampleScene 不占运行 buildIndex。旧 TpControl 接受 Player 标签，启动遮罩并禁止玩家控制，WaitForSeconds(1) 后 LoadSceneAsync(buildIndex+1)；来源没有显式的重复进入/并发转场保护。

本次生成显式 nextLevelId 来源映射，仍是迁移数据，未连接正式 LevelDefinition/过关事务。新实现依照 S4/S6 接入保存、失败保留现场、一次性转场及结尾历史，不复制旧 buildIndex 推进逻辑。

## 文件与复跑

- `Tools/Resolve-WindwardConfinerEntries.py`：调用已有相机/检查点解析器，复用完整嵌套层级解析后输出本轮记录；Python 3.14 / PyYAML 6.0.3。
- [完整迁移数据](../../Migration/Mountain/confiner-entry-exit.json)：边界路径、父链、起始位置、初始复活字段、出口配置、来源路由、构建场景清单和 55 份来源哈希。
- [静态范围表](evidence/confiner-entry-exit-audit.md)：便于人工核对的边界、出生、出口数据。
- `sticker-content-catalog.json` schema 5：在已有贴纸/区域关系之外新增三个关卡的入口、出口、路由及 Confiner 来源引用，不加入安全/挑战分类。

完整准备顺序：先 `./Tools/Resolve-WindwardPickupTriggers.ps1`，再 `python ./Tools/Resolve-WindwardConfinerEntries.py`（内部也重跑 CameraCheck/检查点解析），最后 `./Tools/Build-WindwardContentCatalog.ps1`。目录检查来源哈希及所消费的相机/检查点数据哈希，来源改变后需按顺序复跑。

## 实际验证与阶段边界

脚本实际执行通过：2 个 Confiner、3 个唯一玩家起点、3 个唯一出口，三关各一个起点/出口；世界边界和配置解析成功，55 份来源哈希读取前后一致。原有 34 个 CameraCheck、40 个检查点和 11 个拾取根独立重算检查仍通过；内容目录生成成功，50 组源素材/暂存副本哈希一致。

Mountain 始终只读。只读核对其 Library 中已安装的 Confiner 源码含义，没有复制 Library、ProjectSettings、旧玩家或控制器到新工程。框架及 PackageCache 未修改，未执行 Git 提交、推送或发布。

未执行 Unity 编译、首帧出生、Confiner 求解、相机切换、出口触发、保存/转场失败或 Windows 构建验证。S2 完整挥旗仍依赖 T01，不能据这些静态数据签收 S2/S4/S7。后续正式接入优先验证初始检查点、Confiner 屏幕边缘与不同宽高比、一次性出口事务及三关连贯流程。

后续更新：当前内容目录 schema 6 增加机关来源引用，见 [机关来源记录](mechanism-source-resolution.md)。完整复跑在本记录的 Confiner 解析之后、目录生成之前增加 `python Tools/Resolve-WindwardMechanisms.py`。上文 schema 5 对应本记录当时交付范围。