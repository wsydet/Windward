# 九图问题：最终局部复测与清理

状态：**本次约定的局部复测、短段采样和现场清理完成。推荐修改保留；切镜加载长帧已取得归因证据，尚未消除，不签收完整路线或构建性能。** 用户处理原生弹窗后，重新查询确认上一启动已结束，才开始新的独立诊断；没有重复叠加启动。

## 验证结果

|范围|实际结果|证据|
|---|---|---|
|BrokenRoad 下层花格|从 (14,-8.61) 真实向右走到 (18.2800,-8.6100)，Ground=true，Left/RightWall 均空；原来的 x13.984973 阻挡未再出现|[行走与接触](broken-low-walk.json)|
|BrokenRoad 中层花格|从下层真实跳上中层，在 (21.9770,-6.6100) 落地，再走到 (24.2570,-6.6100)，无侧墙命中|[落地](broken-mid-land.json)、[行走](broken-mid-walk.json)|
|BrokenRoad 上层花格|修正安全恢复点后，真实行走从 (18.5,4.3900) 到 (21.5800,4.3900)，无侧墙命中；四个装饰格已不再把角色抬高一格|[行走](broken-upper-walk.json)|
|上层检查点补正|第一次请求 (17.5,4.41) 被正式安全校验拒绝，实际仍与左侧实体相交。逐点检查确认 x18.5 / 19.5 安全，最终默认点/检查点恢复坐标/匹配试玩配置统一为 **(18.5,4.41)**；触发区和稳定 ID 保留。随后实际出生及一次公开生命输入后的真实恢复均回到该安全点，Health=100、有支撑|[安全检查](upper-point-safety.json)、[补正清单](upper-point-correction.json)、upper-safe 试玩输入原件|
|单向平台侧面资格|从上层地面真实跳起并向右擦过 FRouteStep_3。采到 9 帧包围盒接近/相交样本，left/right 均空、无 wall-slide；保留上穿语义。图中五块木板均按原比例显示|[接触轨迹](upper-platform-trace.json)、[之后状态](upper-platform-after.json)、[运行画面](brokenroad-upper.png)|
|墙滑物理与像素|实际墙滑命中普通主地形，物理边界已贴靠；`grab-face2wall_00` 的不透明像素起列为 20、pivot.x=29、PPU=10，结合现场变换与双重翻转，最靠墙不透明边约为 x21.515，与角色盒左边缘相同（现场位置字符串有 0.01 精度舍入）。该帧无需额外移 Sprite|[现场精灵与碰撞](live-wall-sprite.json)、[像素边界计算](wall-sprite-pixels.json)、[普通墙接触](upper-jump-wall.json)|
|序章 A 三残片|运行中三对象均 inactive；在旧残片高度以 0.8×1.6 的盒从 (16,-3.7) 向右扫 3 单位，无实体命中。该证据是实际加载场景的查询，不冒称角色自然跳到了全部旧碎片范围|[实际碰撞查询](a-old-airwall-live-query.json)|
|A→B|从 A 右侧合法落脚点真实按 D 跨房，到 B 的 (23.485,-10.1100)，Ground=true、Crossings=1、无错误/门禁拒绝。随后右墙是 B 原有实体台阶|[跨房后接触](a-to-b.json)|
|全新 C 首次回程|全新正式 Adjacent_Ready 启动，先空输入 0.3 秒确认落地，再按 A 0.7 秒到 B 的 (57.81998,-3.110014)，Ground=true、Crossings=1、Recoveries=0。与上一接续已完成的 C→B→C→B 合计四次跨房|[落地](c-fresh-settled.json)、[第一次回程](c-fresh-to-b.json)|
|森林接口|从 BrokenRoad 中层真实向左走、下到下层，穿过接口到 FirstStep 的 (9.72898,-8.6100)；再真实返回 BrokenRoad 的 (15.85697,-8.6100)，两次 crossing 均正常落地。采用明确标记的效果诊断配置，不签收 JumpMushroom 或整个森林图|[返回 FirstStep](broken-to-first.json)、[回到 BrokenRoad](first-to-broken.json)|

这些运行均使用已有正式启动/诊断入口和独立存储。没有移动运行中的玩家去伪造通过，没有关闭碰撞、门禁或伤害。上层返回检查点使用公开 `Health.Restore(0)`，属于显式生命输入，不能记作自然碰刺死亡证明；FirstStep 的自然碰刺死亡恢复已经在前一批完成。原始命令、就绪与结果在 `docs/implementation/evidence/passability-20261107/screenshot-issues-20261115/final/`。诊断出生点本身经过原有安全校验；拒绝记录也保留。

左右墙贴靠、单向平台上下穿越/落地/下穿恢复、普通墙跳与安全墙语义仍以先前 **10/10** 定向 PlayMode 测试为回归证据。本次没有修改 C# 或扩大测试程序集，也没有重复运行这些已通过测试。实际像素检查只覆盖记录到的墙滑帧，不代签全部动画帧。

## 帧耗时与 Profiler 结论

沿用上一接续的内存采样方式，在真实跨房前后取短窗口，排除每次恢复运行后的前两帧；目标 60、vSync=0 是探针临时设置。周期 JSON 文件采样被临时关闭，暂停后一次写出。Profiler 只对本次指定短段打开 CPU，暂停时自动停采，结束后恢复原先的 CPU=false/GPU=false/Profiler disabled 状态。

|短段|窗口帧数|中位 ms|P95 ms|P99 / 最大 ms|
|---|---:|---:|---:|---:|
|A→B|29|15.93|53.91|61.44|
|全新 C→B|29|16.99|80.85|84.15|
|BrokenRoad→FirstStep|27|16.76|26.21|26.30|
|FirstStep→BrokenRoad|31|17.13|25.28|39.24|

详见 [帧统计](frame-summary.json)及相应 `*-frames.json`。小窗口 P99 接近最大值，不是长期百分位；Profiler 开销、编辑器和暂停步进条件均保留。森林往返包含驻留/缓存刷新，未独立记录缓存命中，不能简单称为“完全热缓存”。本轮没有 Windows 构建基准。

实际 CPU 原始采样确认：

- A→B 后新增 C 邻房时，最大 PlayerLoop 约 **43.49ms**；其中场景异步整合约 **30.55ms**，AwakeFromLoad 约 **26.89ms**。
- 全新 C→B 后新增 A 邻房时，最大 PlayerLoop 约 **71.04ms**；UpdatePreloading 约 **58.81ms**，场景异步整合约 **55.50ms**，AwakeFromLoad 约 **44.81ms**，其中 `ITilemap.HandleAllTilesOnEnable` 约 **43.20ms**。这些是包含关系，不能相加。
- 森林回程有检查点触发约 **16.48ms**；返回 BrokenRoad 时另有邻房加载整合约 **21.00ms**。还记录到贴纸 Sprite 变更/资源锁等待约 **12.9ms**，仅作该帧观察，不扩展为唯一瓶颈。
- 另有 1.3 秒左右的 Editor MCP 命令执行帧和约 46ms 的 SceneView 编辑器资源加载重绘；这些必须与游戏 PlayerLoop 分开，不拿自动化工具开销证明产品渲染性能。

原始证据见 [CPU 采样汇总](profile-summary.json)及四份 `*-profile.json`。最初读取实时 Driver 发现是旧缓冲数据，已作废，改成停止录制后显式加载本次 `.raw` 再导出；嵌套同名 PlayerLoop 取最大包含时间，不取最后一个子样本。四份原始 `.raw` 已以 SHA 校验打包为 [profiler-captures.zip](profiler-captures.zip)，[大小与 SHA 清单](profiler-captures-manifest.json)保留，解包后可在 Unity Profiler 查看。

**结论：产品限帧与设置接线完成；切镜仍有已测到的场景/Tilemap 激活长帧，不能宣布消除。** 当前固定一跳驻留和玩法保持，没有凭编辑器短测改成多跳预载、重写缓存或批量烘焙全图。这是性能限制及后续优化依据，不是 MCP 仍阻塞，也不是本次局部几何复测尚未执行。

## 最终来源与现场

- 上层安全恢复点的补正通过 Unity 原有序列化/Undo 和保存完成；没有手改场景 YAML。最终本地 JSON 同步了 (18.5,4.41) 的检查点行为、当前 Scene/Room SHA、12 个无碰撞细节格和 15 段木板显示。仅四房基线有变化，其余 29 份不变；没有发布网页。
- [离线一致性检查](static-consistency.json)确认：主显示/实体各 290 格、细节 12 格且无 Collider、检查点稳定身份不变；默认/试玩配置与最终安全恢复点一致。
- A 和 BrokenRoad 两份临时 review 放宽标记均通过编辑器还原，并定向恢复原字节；动态 TMP 缓存也恢复，观察版本保留。[还原清单](restored-transients.json)。没有改正式进度。
- 探针超时日志曾被 Debug 的 autoCollect 自动登记为 `WindwardPassabilityProbe` 用户分类；终检发现仅此三行自动增量，已通过 Unity 序列化移除，原用户日志配置恢复，观察版本保留在 transient-observed。未关闭日志、autoCollect 或改变其他分类。
- 正常停止全部试玩；在确认非 Play/非 changing 后完成现有 TrialSession 的编辑现场恢复。解绑所有临时采样回调；虚拟 passability 键盘、探针 SessionState、活动 Trial 均已释放。
- 框架退出时再次出现历史恢复时序提示 `This cannot be used during play mode`；实际退出 Play 后调用现有 TryRestore 完成恢复，Active 已为 false，但 LastError 字符串仍保留。先保存[未确认状态原件](trial-final-status.json)，再检查唯一 FrameworkScene 已恢复且干净后，通过现有公开 `ReportFailure(null)` 确认该陈旧提示，状态回到“编辑”，见[确认回执](trial-status-acknowledged.json)。没有隐藏未完成恢复，也没有修改框架代码；时序问题本身仍是框架回流候选，不宣称已修复。
- 最终为 **FrameworkScene 编辑模式，场景干净，非编译/非更新；Console 零错误/警告**。Profiler disabled / recording=false，CPU/GPU 区域恢复原值，日志路径为空。见 [现场证据](editor-clean.json)、[最终状态](editor-final.json)。编辑器恢复到进入试玩前的 vSync=0、target=-1；产品偏好仍为 VSync 开、关闭后上限 120，正式模块启动时统一应用。
- 前面三批 C# 的显式编译证据仍有效；本次哈希核对没有后续 C# 变更，已加载 Entity MVID `8fc5cb29-b65d-4b69-ab33-f59be6040e63`、UI/产品运行程序集 MVID `9f2c969d-ae6f-403d-b7f2-8fc8c7ac5b9d`、Editor MVID `281e0bd0-1438-4f0b-b1a7-499efeef9ead`。最终资源已通过 MCP 刷新并核对。

没有留下人工验收 Play 现场；没有构建、提交、推送、发布、框架改动或升级。Flying/Travel、JumpMushroom 删板通行和整条起点到结局闭环继续遵守既有边界。本轮局部通过不改变这些结论。
