# S3 独立载具契约诊断：P01、载具P02与P04

后续更新：连接恢复后已找到输入设备视图恢复异常，修正项目验收工具并取得完整收尾证据；新增乘员顶棚/到期4例，StopVertical到期存在P04同一步Y不一致。见[后续修正与验证](S3-carrier-followup-20261020.md)。下方11标签及收尾未确认是此前历史记录，不代表当前最终状态。

2026-10-20。当前仍在 **S2出口待验、S3前置契约核对**。听感待用户确认，实机手柄暂缓。本轮未接正式机器/云/蘑菇Prefab，未签收S3，不修改当前认可手感。

## 版本、范围和保护

- 实际连接 Windward@14c64878d656e2e5；Application.dataPath核对为Windward，正式执行门禁null。
- 已安装Ember0.20.4、模板platformer-2d0.9.0；沿用[上一轮已核验发布版本和hash](S3-T03-0204-consumption.md)，本轮没有升级/部署。
- 项目默认和下次白盒选择未主动修改；独立会话继续冻结WindwardWaveTrajectoryCandidate。物理步0.02秒，目标120FPS。
- 开始时FrameworkScene处于Edit且dirty=false。修改前备份两份验收分发脚本到 `.utmp/s3-carrier-probe-20261020/`。
- 保护清单覆盖111份既有玩家/风Runtime、完整方案目录及Entity源码/meta，结束字节核对全部相同；113份Mountain来源目录哈希全部一致。只新增Editor验收工具及`UNITY_EDITOR`限定的诊断宿主，没有修改产品Runtime行为。

## 实际结果

| 范围 | 结果与限制 |
| --- | --- |
| P01空载碰撞：地面、侧墙、顶棚、斜向，分别纯速度/公开扫掠 | 8个诊断标签取得有效结果。纯速度4项复现穿透；公开扫掠3个单轴能停止，斜向接地时X也停止。属于确认缺口，不是机关验收通过 |
| 载具P02左右初速 | 2个标签通过：请求X被忽略、宿主水平反向保留Y20、替换/旧owner隔离、新owner禁用StopVertical、到期停止、失效水平写入拒绝。仅接口组合，不等于真实风场接收器/载具机关已实现 |
| Y净空后保护 | 通过公开SetVelocity把Y置0模拟约束结果，再用TrySetHorizontalVelocity；Y不会被恢复为原弹射Y，下一步结束弹射。这仅证明API保持约束结果，**不是带乘员撞顶几何验收** |
| P04固定步顺序 | 定向复验通过。真实合成键盘跳上12米平台，宿主声明DefaultExecutionOrder(-1000)，每步在±2之间反向；平台提交、玩家Support.Velocity和Motor.CommandVelocity同一步一致，26个交替步无水平相对漂移 |
| 离台 | 真实键盘跳离，独立测试平台的SupportDepartureVelocity.None不产生继承速度 |

承载记录示例：fixedTime6.12/6.14/6.16对应平台X速度-2/+2/-2，玩家支撑X与提交X逐步相同。玩家仍由唯一PlayerModule固定步驱动，测试没有自行调用FixedTick或Physics2D.Simulate。

碰撞样本实测平均FPS约97–115（各例准确值见原始记录），不宣称稳定120FPS，更没有240FPS实测。载具弹射和P04此轮没有另记渲染FPS平均值，仅保留真实fixedTime/物理步；后续产品帧率验收必须补齐。

## 失败、修正与证据边界

1. [074237首轮](evidence/s3-carrier-probe-20261020-074237-progress.txt)：临时MonoBehaviour放在Editor程序集，AddComponent返回空；诊断物理尚未执行。移到项目Runtime程序集但用`UNITY_EDITOR`限定，保留原meta GUID，不进入发行构建。
2. [074513第二轮](evidence/s3-carrier-probe-20261020-074513-progress.txt)：8个碰撞和2个弹射诊断完成。P04误把MonoImporter返回的0当作最终顺序，尚未对实际逐步速度断言就失败。改为同时记录importer值与声明属性，并以实际每步提交为判断依据。
3. [074959定向复验](evidence/s3-carrier-probe-20261020-074959-progress.txt)：仅复验support-order，完成CASE PASS及正式回Main、释放会话断言。实际物理轨迹在[该TSV](evidence/s3-carrier-probe-20261020-074959-support-order.tsv)和`evidence/short-edge/*carrier-support-order*`。
4. 074513期间一次execute_code状态请求返回success=false且无message；随后正常editor/state及Stop成功。074959用例落盘后，read_console发生HTTP传输失败，地址`http://127.0.0.1:8080/mcp`。之后没有继续轮询Unity、重启工程或用外部编译替代。
5. 本轮脚本在每次启动前已经由Unity成功编译，Console为0错误/0警告；**最终Console、完整报告页脚、最终Play/Edit状态及开发设置恢复未确认**。不能把已有CASE PASS拼成一次正常结束的完整测试运行。

[审计脚本](../../Tools/Audit-WindwardCarrierProbes.py)归并11个唯一标签的最后有效逐例记录（包含明确标记的partial progress），与[汇总](evidence/s3-carrier-probe-summary.json)一起保留。`complete`仅表示11个诊断标签都有最后PASS，不表示框架缺口关闭、完整运行收尾通过或S3签收。首轮、第二轮失败与[修正记录](evidence/s3-carrier-harness-repairs.txt)保留。

## 下一步和门槛

- P01交回维护：[自身碰撞与贴地横移交接单](S3-T02-carrier-collision-gap.md)，附可直接转发提示词；不私改Entity/PackageCache或在Windward复制通用碰撞Motor。
- P04只确认了平面小平台起步/反向顺序。载具弹射到期、平台自身碰撞及乘员净空同时发生、风贡献与离台组合仍待完整验证。
- P05上下车计数/云反向多风回调、正式机关的触发/返程/复生与原房间组合未实现。
- S2听感仍待确认，手柄继续暂缓。正式S3接线遵守既有方案的S2出口门槛，S4完整复活/存档与S7整关原解法不提前签收。
- MCP恢复后先核对实例、当前Play状态和既有报告收尾，再安排后续验证；不重新初始化、不重复升级、不要求用户重复已认可的手感测试。
