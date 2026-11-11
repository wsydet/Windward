# 存量非 Prefab 对象适配器解析：最小框架修复请求

接续更新（2026-10-27）：框架已在 0.24.1 公开交付对象解析器及工作台统一接线。Windward 已完成登记、主动编译与实际消费回归：原非 Prefab 检查点/区域真实按钮、身份/关联 Undo/Redo、范围绘制、保存重开及正式试玩通过，**B01 销项**。见[0.24.1 接续记录](../../implementation/level-object-resolution-0241-20261027.md)。以下仅保留原 0.24.0 最小复现和修复请求，不是新的开放框架任务。

2026-10-27，Windward消费适配。安装组合 Ember 0.24.0（UPM commit `b47fe03be500db38dafd5156fdeef8a810b55758`）/ platformer-2d 0.13.0。框架交付已安装，本请求不是重新设计工作台或要求本轮消费端升级包。

## 阻断与现有公开接口核对

Windward已注册 `IEmberLevelObjectAdapter`，新登记Prefab的放置、复制、删除、Undo及身份/引用事务可用。存量三关中的检查点等仍是原有场景对象，没有Prefab源；不能为接工具而批量更改它们的Prefab关系。

`EmberLevelWorkbench.cs:238` 的 `AdapterFor` 仅按 `PrefabUtility.GetCorrespondingObjectFromOriginalSource(instance)` 查素材表。非Prefab对象得不到adapter，工作台复制/删除将null传给公开服务；`OnCreated / BeforeDelete / DrawScene` 不会调用。已核对 `IEmberLevelAdapter`、`IEmberLevelObjectAdapter`、`EmberLevelAdapters`，本版没有公开的场景对象解析扩展点。

## 最小复现

1. 消费项目注册一个对象适配器，`OnCreated` 给检查点分配新ID。
2. 在场景中放一个合法的非Prefab检查点，其ID为A。Windward存量数据即为此形态。
3. 选择它，在工作台点击复制。等价公开调用为工作台当前解析结果 `EmberLevelObjectEditing.Duplicate(checkpoint.gameObject, null)`。
4. 新副本仍为A，项目校验报重复并阻止试玩。源对象和副本均存在，项目回调未执行。

实际[复现回执](../../implementation/evidence/level-authoring-20261027/framework-raw-object-repro.json)：`adapterResolved=false`，源/副本均为 `wa-864ee1861aae427ab03d140825807cf9`，`duplicateDetected=true`。测试副本已Undo，未改正式场景。

## 所需最小改动与回归

- 提供公开的对象解析接点，让消费项目按场景对象/组件返回项目 `IEmberLevelObjectAdapter`，不要求该对象有Prefab源或属于目录素材。
- 工作台的复制、删除、范围展示统一走该接点，并保留已有Prefab素材解析行为；不能只让脚本调用服务时手工传adapter。
- 不把Windward类型写入框架，不重做工作台，不要求消费端另建通用UI，不批量转Prefab。
- 回归：非Prefab检查点复制后唯一ID；同一事务维护引用并支持Undo/Redo；删除/撤销恢复关联；范围来自真实组件；登记Prefab行为保持。优先级/多个项目解析器的冲突应明确诊断。

在修复进入正式公开交付前，Windward只继续新Prefab和候选制作验证，不签收完整存量工作流。修复后按项目实际授权完成必要接入和定向复测，不能由本请求自动扩大为再次升级、全量部署、提交或发布。

## 其他发现，非本阻断的替代修复

- `ForLevelTrial` 产生IsTrial会话，而 `PlayerModule.RestoreCheckpoint` 拒绝IsTrial。Windward已复用模板检查点使用的公开 `ForLevel(..., PlatformerSnapshot)`，保持正式恢复/隔离，不需要本地改Player通用系统；建议文档明确该支持矩阵。
- 构建中Unity报告包内动态字体缓存变化，见[构建报告](../../implementation/evidence/level-authoring-20261027/build-final.json)。未对缓存补丁；请框架维护者处理共享动态字体持久化边界，不通过消费端手改PackageCache消警。

完整本地实现和验收：[Windward实施记录](../../implementation/level-authoring-20261027.md)。
