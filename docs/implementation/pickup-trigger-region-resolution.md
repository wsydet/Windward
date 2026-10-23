# 拾取触发器与区域归属迁移记录

日期：2026-10-18。沿用实施记录的 Ember 0.20.0 / platformer-2d 0.5.0；本次为 S2 等待 T01 期间的静态资料工作。

## 已确认事实

11 个实例均引用 `Assets/Prefab/Temp/temp-collection.prefab`，碰撞组件 fileID 为 `2671575898444952193`，类型 BoxCollider2D，与拾取根共用 Transform。偏移 (0,0)，尺寸 (2,2)，Enabled=1、IsTrigger=1、AutoTiling=0、UsedByComposite=0、EdgeRadius=0。逐点未发现碰撞组件属性覆盖或增删组件覆盖；其他实例覆盖仅为 stickerId、名称和根 Transform 字段。

已解析的两级父链均为单位旋转、单位缩放，因此触发器中心等于拾取根世界位置，世界 AABB 的 min/max 分别为中心 XY 减/加 (1,1)。这些边界不包含玩家碰撞体，不等于玩家中心可触发的范围，更不证明可以穿过墙壁或走到拾取点。

旧 `StickerCollect.cs` 的 OnTriggerEnter2D 要求碰撞对象 Transform 标签为 Player 且 isCollect=false；随后先设 isCollect=true，再调用 GetSticker(stickerId)，生成效果并销毁拾取对象。此次仅保留行为来源证据，不迁移旧控制器或单例。正式实现仍需项目拾取事务和 S4 最小保存链路。

旧拾取 Animator 默认状态为 Sticker-idle，引用 `Assets/Anim/Collection/Sticker-idle.anim`。该动画仅替换 Sprite，位置、旋转、缩放和 float 曲线为空；此次没有据动画臆加浮动范围。来源控制器、动画及相关脚本纳入哈希记录；运行表现仍待新工程复验。

## 区域归属边界

11 个点已明确所属 LevelId 和父关卡块实例，共 10 个来源块；森林贴纸 1/11 同属实例 1128353692。每条记录提供 `sourceRegion.id = <level>-source-block-<instance>`、父 Prefab、父实例、Transform、位置和源行号，作为迁移分组键。

该键表达序列化父级归属，不代表几何包含判定，也不是正式产品 RegionId。旧 CameraCheck 只提升相机优先级，RebirthArea 只记录出生位置；拾取脚本没有安全/挑战规则。按主实施文档第 3、5.5 节，不得把整关、相机优先级或旗杆范围直接当安全区。故各点 `gameplayRegion.regionId/classification` 明确保留 null，待 S4/S7 为重建关卡配置稳定 RegionId、真实边界及安全/挑战分类，不能将 null 作为默认安全区。

此处未完成旧 CameraCheck 空间包含计算；来源父块与相机触发区也不视为一一对应。正式区域绑定需验证边界重叠、跨边拾取、读档归属和安全区无挑战卡点。

## 文件与复跑

- `Tools/Resolve-WindwardPickupTriggers.ps1`：只读 Mountain，调用坐标解析器重建基础证据，生成触发器记录。
- `Migration/Mountain/pickup-trigger-regions.json`：11 条触发器、世界 AABB、来源归属、待定产品区域、完整覆盖片段和 17 份源文件哈希。
- [逐点范围表](evidence/pickup-trigger-regions.md)：可人工核对的 11 点范围与父实例。
- `Tools/Build-WindwardContentCatalog.ps1`：校验来源哈希、身份和根坐标后汇入 `sticker-content-catalog.json` schema 3。
- [目录审计](evidence/content-catalog-audit.txt)：13 定义、26 图、11 点，源素材与暂存副本共 50 组哈希一致。

在 Windward 根目录依次执行 `./Tools/Resolve-WindwardPickupTriggers.ps1`、`./Tools/Build-WindwardContentCatalog.ps1`。源内容变化需重新解析，不能只改输出 JSON。解析器遇到未支持的碰撞覆盖、额外组件或变换会停止；此脚本专用于已核实来源结构，不是通用场景导入器。

## 验证与后续

本次两脚本实际执行成功；11 条目录记录与触发器证据身份/坐标一致，17 份证据源哈希复核一致。序章/森林/山顶仍为 1/10/0。未修改 Mountain、框架或 PackageCache，未进行 Git 提交、推送或发布。

未执行 Unity 编译、物理接触、可达性、区域切换、保存或 Windows 构建验证。S2 完整挥旗仍受 T01 契约缺口阻塞，不签收 S2/S4/S5/S7。后续独立资料可展开旧 CameraCheck 和检查点边界；正式拾取与区域业务按阶段依赖接入，再逐点验证 A09/A15/A17。

后续更新：旧相机/检查点空间解析已完成本轮静态范围，见 [后续记录](camera-checkpoint-resolution.md)。当前目录为 schema 4，完整复跑需在触发器解析与目录生成之间运行 `python ./Tools/Resolve-WindwardCameraCheckpoints.py`；上文 schema 3 与未展开空间关系描述保留为本记录当时范围。正式安全/挑战分类仍待 S4/S7。