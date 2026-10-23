# 拾取点坐标解析记录

日期：2026-10-18。阶段：S2 等待 T01 时的独立迁移数据准备，不签收 S5/S7。

## 来源与方法

只读解析 Mountain 的序章、森林、山顶场景及三个相关 Prefab 和其 meta。当前工程与模板版本沿用 [实施记录](README.md)，本次未升级模板或修改 Unity 资源。

每个拾取点从场景 PrefabInstance 的 m_TransformParent 出发，解析 stripped Transform 的 m_CorrespondingSourceObject 和 m_PrefabInstance，定位父 Prefab 根；再以对应 fileID/GUID 匹配场景覆盖字段。先读取 Prefab 原始 TRS，再覆盖相应分量，未覆盖分量保留原值。全部实际链均为场景根→关卡块根→拾取点根，旋转为单位四元数、缩放为 1，因此世界位置为两节点有效平移之和。

解析器只支持这批已核实的结构。未知 Prefab、额外父级、非单位旋转或缩放、重复覆盖和来源身份不一致均报错，不能将本脚本视为通用 Unity YAML 解析器。

森林 Mushroom Forest Prefab 根原始位置为 (80,32,0)。贴纸 5 所在实例覆盖为 (80,30,0)，贴纸 12 所在实例覆盖为 (223,129,0)；覆盖值替换原值，不与原值相加。拾取点直接挂在关卡块根，不能套用碰撞 Tilemap/Grid 子节点偏移。

## 交付与验证

- `Tools/Resolve-WindwardPickupTransforms.ps1`：可重跑解析入口，仅在 Windward 输出。
- `Migration/Mountain/pickup-world-positions.json`：11 个根坐标、完整两节点链、原始 TRS、覆盖片段、源行号、GUID/fileID 与 SHA256。
- [坐标表](evidence/pickup-world-coordinates.md)：逐点父坐标、局部坐标和世界坐标。
- `Migration/Mountain/sticker-content-catalog.json` schema 2：消费已解析坐标，关联 13 项定义、26 张图片、11 个拾取点；保留未投放 ID 0/3，不补 ID 2。
- [静态审计](evidence/content-catalog-audit.txt)：解析器实际执行通过，序章/森林/山顶源实例计数为 1/10/0；逐点检查局部索引、实例及贴纸 ID，读取前后源哈希一致。目录生成再次校验坐标来源哈希及 50 份源素材/暂存副本哈希。

原始 `pickup-source-index.json` 是未展开父链的原始索引，世界位置仍为空；它不覆盖已解析文件。更新来源后须先重跑解析器，再重跑目录生成脚本；来源哈希变化会阻止目录复用旧证据。

## 阶段门槛与下一步

本轮仅验证序列化拾取根位置，不等于触发器中心、Unity 运行位置、拾取可达性或保存验收。未执行 Unity 编译、运行或构建验证；未修改 Mountain、框架或 PackageCache，未提交、推送或发布。

S2 仍缺 T01 公共动作接管契约，完整挥旗及风生命周期未通过。后续可继续整理触发器相对偏移、区域与关卡来源数据；正式重建时按 S0→S8 依赖接入，核对根位置和触发器范围，并在 S5/S7 验证 11 点拾取、检查点恢复和保存往返。
