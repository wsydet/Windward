# 森林候选低帧定向诊断

2026-10-31用户明确授权相邻Ready、单关Ready及必要编辑器窗口对照，预计8–15分钟、域重载可能延长。本轮完成两次静止默认出生试玩及一次同会话Game最大化对照；没有发送自动输入、修改玩家参数、改场景或PackageCache、构建、升级、迁移正式存档。本轮没有代码变更，无需新增编译；启动前沿用已验证MVID及无编译失败/Console检查。

## 实测结果

所有录制均开启CPU/GPU及编辑器数据，Deep Profile和分配调用栈关闭。每段从原始文件末尾选14个主线程帧（排除最后两帧）提取；下表是这些帧的均值，**不是整段平均FPS，也不是无Profiler的最终性能验收**。完整原始文件、SHA、逐帧数据、样本索引见[摘要](evidence/forest-performance-20261031/summary.json)。嵌套标记耗时不能相加。

| 条件 | 整帧均值 ms | SceneView.Paint ms | 试玩Tick ms | PlayerLoop ms | Physics2D.Simulate ms |
|---|---:|---:|---:|---:|---:|
| 相邻Ready，原布局 | 127.81 | 59.03 | 32.83 | 6.33 | 0.027 |
| 同会话，Game最大化 | 53.91 | 未出现 | 32.13 | 4.72 | 0.016 |
| 单关Ready，原布局 | 78.72 | 38.89 | 19.00 | 5.30 | 0.019 |

相邻录制前单点unscaledDeltaTime约382ms，复现低帧；实际渲染分辨率2560×1440，targetFrameRate60、VSync0。仅最大化Game窗口，不关闭窗口、不改渲染分辨率或内容；对照表明Scene视图/布局开销是显著贡献项，不能把全部问题归于新关地形或GPU。最大化段仍有约54ms均值，**没有恢复到稳定60FPS**。单关与相邻是不同会话，编辑器状态和时序存在波动，不能将49ms差值全归因于多载一间房；共同明显热点仍是Scene重绘和框架资格查询。

对应GPU帧均值为41.66/4.52/23.58ms，存在波动；一次FrameTimingManager快照为CPUframe93.63ms、CPUmain4.99ms、render1.05ms、GPU0.82ms，单点不能与整段均值等同。主要下一步应针对编辑器开销，而不是据此降低美术质量。没有独立构建或GPU专门采样，不能排除所有GPU问题。

GC.Alloc标记每个样本帧均值约43,673/16,567/40,344次，标记时间约1.65/0.63/1.47ms。这是含编辑器的分配事件数，未提取分配字节，不能等同产品运行分配。Physics2D.Simulate在本次静止样本很小；不代表移动/挥旗/死亡场景的物理开销均已验收。先前可疑的WindwardPlayerOccupancyLayer全局查找在一帧约1.55ms（多次固定步），是后续局部优化候选，当前证据不支持把它当主因。

## 框架最小缺口与复现

实际包com.ember0.25.1，解析目录`com.ember@5fe4a59b381e`；正式业务模板仍platformer-2d0.13.0，未Apply升级。Profiler明确标记`EditorApplication.update: Ember.LevelAuthoring.Editor.EmberLevelTrialSession.Tick`，相邻两段均约32ms、单关约19ms。

源码链：`LevelAuthoring/Editor/EmberLevelTrialSession.cs`的Tick，在Play状态早退之前逐次调用`EmberExtensionProject.IsEnabled(LevelTrial)`与`EmberLevelAdapters.IsAvailable(adapterId)`；后者经scope、活动模板及适配器可用性反复查询。Windward适配器UnavailableReason仅查询活动platformer-2d，并未在此扫描关卡。`Core/Editor/EmberExtensionProject.cs`的IsEnabled重新Resolve，Resolve/Load/ResolveConfiguration进行身份、配置和绑定解析；不能把已缓存文件正文等同整条查询已低成本缓存。

停止录制后，5次只读调用计时的均值：扩展IsEnabled8.54ms，适配器IsAvailable9.82ms，IsTemplateActive1.92ms；每个原始值见[资格查询计时](evidence/forest-performance-20261031/qualification-query-timing.json)。它们是当前机器的微测数据，不与Profiler Tick均值精确相加，也未证明每个内部步骤的占比。

复现步骤：在该消费项目保持当前包与扩展/模块配置，原正式Start进入相邻Ready，开启CPU编辑器采样、Deep Profile关闭，静止出生点；检查上述Tick及SceneView.Paint。最大化Game再录制可剔除Scene视图重绘，但保留Tick热点；单关同样存在。原始三段`.raw`及逐帧JSON均在`evidence/forest-performance-20261031/`，最初直接查询缓冲区为空后通过LoadProfile读原始文件；提取器遇到无名marker已保留为`<unnamed>`。未删改原始录制。

建议框架提供/内部复用**按配置与身份修订失效的低成本资格快照**，供每帧试玩Tick、窗口和Scene提示读取；配置Save、模块/扩展变化、包/部署身份变化、域重载、外部文件变更均须可靠失效，失败继续拒绝执行。现有启动、重试、写入入口仍完整校验；模块关闭或失去资格后仍按原契约停止并清理。不能简单删除Tick检查、缓存永不失效、解绑回调或让项目伪造允许结果。建议给资格解析与Scene提示的细分阶段加Profiler标记，并在框架仓库验证资格失效及热路径分配/IO。以上是需求建议，**没有声称现有API已实现，也没有在消费项目修改框架**。

## 收束与后续

两轮隔离库`ffaea205a6754371b5836a5fa3f42fae`和`f9a86cf3c90c4b0cb60f2fd53979eb63`原处保留，另逐文件备份并核对SHA，见[存档清单](evidence/forest-performance-20261031/storage-manifest.json)。三份原始Profiler文件均保留，不默认提交二进制证据。

已正式Stop，原B02Candidate恢复且不脏；Play/changing/trial/两种清理false、LastError=null；Game最大化恢复false，Profiler录制/profileEditor/Deep Profile/GPU恢复false，CPU/GPU区域恢复原false，其他区域保留。没有关闭窗口、覆盖草稿或改业务资源。[现场](evidence/forest-performance-20261031/final-editor-state.json)、最终Console记录在同目录。所有旧存档、Skill、失败轨迹和先前修改保留。

后续优先：框架资格查询热路径修复与Scene视图细分定位→在相同条件复验性能→再做主路/捷径/返程人工签收及控测稳定性→美术引导和评级。Game最大化是已验证可减轻编辑器开销的临时操作建议，不当作完整修复，不自动改用户窗口偏好。当前不继续扩展长测或移除必要门禁。正式包变更只能通过Ember/UPM Manager且须有明确授权；本轮未发起升级。文档修改前快照见`.utmp/forest-performance-20261031/before-docs/`。
