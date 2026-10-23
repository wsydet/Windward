# 载具契约续验、输入清理修正与P05来源数据

本轮承接[上轮诊断](S3-carrier-contract-probes.md)。阶段仍为S2出口待验、S3前置诊断；听感待确认，手柄暂缓，没有正式机关接线或S3签收。

## 已定位并修复上轮收尾问题

用户恢复MCP连接后，现场为FrameworkScene Edit，场景未脏，项目默认和下次白盒选择均为PlayerDefaultScheme。上轮状态虽然已到DIAGNOSTIC COMPLETE，但reportPending仍为true，完整报告未写出。

[保留的原始错误](evidence/s3-carrier-cleanup-original-errors.json)证明异常发生在WindwardFlagAcceptance.Run的finally中恢复`actions.devices`。InputActionAsset.devices返回ReadOnlyArray视图；InputActionMap.DeviceArray.Set会清空并复用内部数组。原工具保存视图后切换合成设备，原列表已经被改写；恢复时绑定解析访问空设备，抛出NullReferenceException，后续清理与报告写入被跳过。

仅修正项目Editor验收工具：

- 在注入合成键盘前将设备列表复制到独立数组。
- 独立执行设备恢复、合成键盘移除、后台输入设置恢复；任何清理异常明确写成FAILED并保留到报告，不再阻断其他清理和报告写入。
- 核对恢复列表与快照相同、测试键盘已移除。

备份位于 `.utmp/s3-carrier-cleanup-20261020/`。未修改Input System包或框架代码，不将此工具错误描述为产品输入手感缺陷。

## 四个新增真实乘员用例

[080108完整报告](evidence/s3-carrier-probe-20261020-080108.txt)和四份TSV记录左右水平各一组到期/顶棚。正式Main→白盒→Main、真实合成键盘跳上平台，仍为唯一PlayerModule固定步，没有第二套物理模拟。

| 用例 | 结果 |
| --- | --- |
| 左/右、ContinueVelocity、真实乘员顶棚 | 约0.08秒实际头顶净空收窄平台Y至0；宿主只更新X，没有复写上升Y，乘员不穿顶；本批当前步支撑Y一致 |
| 左/右、StopVertical、无顶棚到期 | 约0.22秒平台Y0，玩家Support/Command仍20，玩家额外上升约0.38823；下一步才丢失支撑并下落。确认P04剩余顺序缺口，已建[独立维护交接单](S3-T03-carrier-expiry-order-gap.md) |

四个诊断标签均正常完成，其中两例是缺口复现，不能称为四个产品验收通过。实测平均FPS分别106.34、112.21、109.79、106.80，目标120、物理步0.02；不宣称稳定120/240FPS。

完整报告含`CLEANUP COMPLETE=True`，当前reportPending=false；最后已正常停止此次自动Play，回到未脏的FrameworkScene Edit，Console零错误/零警告。[最终现场](evidence/s3-carrier-final-editor-20261020.json)。此次验证解决了此前“收尾未确认”的后续问题，但不会补写或改成上轮当时已正常结束。

[归并审计](evidence/s3-carrier-probe-summary.json)现在含15个唯一诊断标签，已有完整新运行报告及最终清理验证。111份既有受保护文件、113份Mountain来源字节仍一致。运行玩法与候选数值未改，因此本轮不重复已通过的全部S2手感/动画用例。

## 独立完成的P05静态工作

[P05来源核对](S3-P05-contact-source-audit.md)及[结构化目录](../../Migration/Mountain/s3-contact-rule-catalog.json)补齐11个实例、22个碰撞盒、12条带前提源码推导：

- 机器Enter/Stay计数条件不同，离台阈值10/20实际在从0开始的第12/22次StateCheck才开放。
- 返程StateCheck清零之后，SpeedCheck/Jump仍可能写回速度。
- 云满速反向风不一定反转速度，反向多风依赖回调次序；初始化/相邻步上下车脉冲需分别观察。
- 云只禁用GetComponent缓存的一个BoxCollider，不能据此声称两个实体盒都已关闭。

这些推导全部`unityExecuted=false`，没有运行或修改Mountain，没有擅自决定修复潜在旧逻辑问题。

## 继续执行所需条件

P01自身碰撞/贴地切向运动仍交维护；P04新增到期顺序交接独立保留，不与已通过的平面平台X顺序混淆。正式S3仍遵守S2出口，后续结合正式契约验证风、承载、离台、触发与原房间组合。S4死亡复位/存档、S7完整原解法不提前签收。未提交、推送或发布。
