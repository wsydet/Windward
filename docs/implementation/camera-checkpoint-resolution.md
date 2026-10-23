# CameraCheck / 检查点空间迁移记录

日期：2026-10-18。当前工程版本仍为 Ember 0.20.0 / platformer-2d 0.5.0。本次是 S2 等待 T01 的独立来源数据工作，未消费模板升级。

## 扫描范围与数量

递归展开三关及实际引用的 Prefab 实例，不局限于贴纸所在父块。序章 CameraCheck 4、检查点 4；森林 CameraCheck 20、检查点 26；山顶 CameraCheck 10、检查点 10。共 34 个 CameraCheck、40 个检查点，其中森林两个 CameraCheck 所在层级禁用，保留为非活动来源记录。40 个 BirthArea 标签对象均与检查点记录对应。

[完整数据](../../Migration/Mountain/camera-checkpoint-regions.json) 保存 74 项配置、触发器局部 offset/size、世界中心/AABB、根世界位置、完整父链、激活状态、源 fileID/行号、内外层属性覆盖及 47 份来源 SHA256。CameraCheck 还保存 isFollow/isOther、实际绑定虚拟相机配置（包括镜头/优先级字段）与世界变换。此清单不是 Confiner 边界、相机内部算法或动画动态范围的完整迁移。

## 变换与行为契约

逐层读取 Prefab 基值，然后应用内层实例覆盖、外层 Prefab/场景覆盖；通过 stripped Transform 别名追溯嵌套来源，不能只处理最内层 GUID。每级位置乘父级累计缩放后相加，碰撞 offset 和 size 也应用累计缩放。本次所有相关链均为轴对齐；脚本遇到非单位旋转、非 BoxCollider2D 或不支持的被查询字段覆盖会停止，不用轴对齐近似冒充实际形状。

旧 CameraCheck：isOther=false 时在父级寻找虚拟相机，否则使用显式 vCamera；isFollow=true 时在 Start 绑定 Player。玩家进入触发器后，将相机 Priority 设为 LevelManager.cameraOrder，再递增 cameraOrder。因此静态范围包含不证明实际活动相机，也不能根据序列化初始 Priority 推断游玩中的最终优先级。

旧 RebirthControl.OnTriggerStay2D 以碰撞对象的 BirthArea 标签判断并将其 Transform.position 写入 rebirthPos。旧 RebirthArea.Start 同样记录自身位置；保存的 reBirthPos 初值不能替代运行落点。触发器偏移中心与复活落点分别归档，不相互覆盖。该旧行为仅是来源说明，新项目须按 T04/T05 接入正式检查点和保存事务。

## 与 11 个拾取点的关系

全部 11 个贴纸触发器完整落在各自一个启用 CameraCheck 的 XY 范围内；没有据此创建安全区或正式 RegionId。最终世界范围计算后，禁用的两个 CameraCheck 均未与这 11 个拾取触发器重叠。

仅森林贴纸 5 与启用检查点范围重叠，且整个拾取盒均被包含：

- 拾取范围 min=(94.75,33.25)，max=(96.75,35.25)。
- 检查点来源 `forest/315962002/checkpoint-9025530827235013759`。
- 检查点 Transform 落点=(95,34.25)，offset=(-0.3127098,-0.4299736)，size=(4.6254196,7.6546783)。
- 检查点范围 min≈(92.3745804,29.99268725)，max≈(97,37.64736555)。触发中心与落点不同。

森林贴纸 6 是嵌套覆盖的重要复核样本。父块世界位置 (111,89)，场景经 stripped Transform 3046929316714612047 将检查点局部位置覆盖为 (-13.5,-7.25)，所以落点为 (97.5,81.75)，范围为 (95.5,76.75)～(99.5,86.75)。贴纸盒为 (96.5,87.75)～(98.5,89.75)，两盒 Y 方向相隔 1，不重叠。不得用 Prefab 默认位置推定它们重叠。

其余 9 个贴纸盒也不与任何启用检查点盒重叠。这不代表没有可用检查点，也不能据欧氏距离给拾取点指定“最近激活检查点”。实际激活先后由路线和玩家触发决定。

空间关系仅用同关 XY 静态盒计算，边界接触计入 overlap；未扩张玩家碰撞体，未考虑运行中对象移动、接触顺序、遮挡与可达性。逐点记录区分中心包含、整盒包含、盒重叠及启用状态，见 [74 项范围和 11 点关系表](evidence/camera-checkpoint-spatial-audit.md)。

## 执行、证据与门槛

解析入口 `Tools/Resolve-WindwardCameraCheckpoints.py` 使用当前可用 Python 3.14 / PyYAML 6.0.3，仅向 Windward 写数据和报告。完整数据准备顺序：

1. `./Tools/Resolve-WindwardPickupTriggers.ps1`（包含拾取根坐标解析）。
2. `python ./Tools/Resolve-WindwardCameraCheckpoints.py`。
3. `./Tools/Build-WindwardContentCatalog.ps1`。

目录已更新为 schema 4，为每个拾取点关联 spatialRelations/spatialEvidence；生成前验证空间来源哈希及所消费的拾取证据哈希。输入变化后须按顺序复跑，不能直接复用旧关系。

实际静态检查通过：74 项记录、40 个 BirthArea 标签覆盖、11 个拾取根由新层级解析器独立重算并与既有结果一致；47 份来源哈希读取前后未变化。目录生成成功，50 组源素材/暂存副本哈希一致。数据没有写入安全/挑战分类。

Mountain、框架和 PackageCache 保持只读；没有 Git 提交、推送或发布。本轮未执行 Unity 编译、运行、实际相机切换、检查点触发、读档恢复或构建验证。S2 仍等待 T01 动作接管契约，不能由静态数据工作签收 S2，也不能提前签收 S4/S7。

下一步可独立整理 Camera Confiner/出生出口来源；正式阶段仍需明确安全/挑战边界并验证相机竞争、检查点激活顺序、死亡恢复和各点原路线可达性。

后续更新：Confiner/出生/出口来源已展开，见 [后续记录](confiner-entry-exit-resolution.md)。当前目录 schema 5 的完整复跑使用 `Resolve-WindwardPickupTriggers.ps1`→`python Tools/Resolve-WindwardConfinerEntries.py`（包含本记录解析）→`Build-WindwardContentCatalog.ps1`。本记录的 schema 4/后续待办描述对应当时范围，不代表当前缺少该静态资料。