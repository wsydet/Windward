# 切房加载优化与 Windows 测试包 · 2026-11-16

用户要求继续优化切镜加载尖峰，并制作试玩包。本轮采用业务侧优化，未修改框架、房间布局或此前两轮修复。交付 `C:/Users/wuyu/Desktop/Trial33-20261116-01`，Windows64 Development Build，正式主菜单、33房选择器和无边框全屏；包内独立 Saves，不带测试存档。

## 修改

- `WindwardTerrainBake`：在构建前解析规则地形，生成持久化原生 Tile／Sprite 和逐场景快照；场景处理回调只替换构建／试玩副本。源场景与 EmberTerrainTile 保持可编辑。构建检查来源依赖指纹，普通编辑器试玩遇到过期快照时回退原规则地形。32份有规则地形场景加4份空快照，共36场景、14,306格；416份复用的原生 Tile／Sprite 资产。
- `WindwardTerrainPreviewLifecycle`：编辑预览修复不再进入 Play，避免加载邻房时刷新所有驻留规则地形。编辑器加载源场景在场景处理前仍会启用原规则地形，因此独立构建收益与编辑器开销分别报告。
- `WindwardRoomLoadingBudget`：可交互章节持有 Low 后台加载预算，约束每帧异步资源整合开销。共享所有权支持章节重叠，最后一位释放时恢复原设置；不改一跳驻留、缓存、端口门禁和玩法。Unity 对该设置的机制说明见 [Application.backgroundLoadingPriority](https://docs.unity3d.com/cn/current/ScriptReference/Application-backgroundLoadingPriority.html)。预算不能拆开单个耗时较长的 Awake。
- 贴纸空闲／收集表现只在帧图片变化时写入 SpriteRenderer，保持原动画时间。
- 现有显式 S8 开发驱动补充临时帧率、二进制 Profiler 和轻量采样；仅命令行启用，正常启动器不带驱动参数。诊断退出还原临时设置。启动器按主显示器物理尺寸传参，避免小窗口性能测试留下的分辨率被全屏入口复用。

## 正确性与编译

[最终等价检查](bake-equivalence.json)逐格比较纹理、顶点、UV、三角形、PPU、pivot、颜色、变换、碰撞类型及 TileFlags，36场景14,306格一致；非规则格不替换。现有运行时代码未修改地形格占用；隐藏墙仅改变整体透明度，仍沿用原机制。

全部36份源场景字节未改变：[源保护](source-scenes-unchanged.json)。没有修改此前碰撞／检查点修复的 Scene、Room、配置，也无需重写关卡网页基线。三项加载预算所有权检查通过：双持有保持 Low、重复释放安全、最后释放恢复。

每批 C# 修改均通过 Unity MCP 显式请求编译；最终加载 Runtime MVID `64597b3c-6303-4e14-b30b-0ea41cdf4d2a`、Editor MVID `5fbd7ad6-0c79-4047-853f-8f09e1b042eb`，无编译失败。最终 FrameworkScene 编辑模式干净、无活动试玩／输入探针／清理中状态；优先级恢复 BelowNormal，Profiler 与记录关闭、CPU/GPU 区域还原，Console 0错误／0警告：[终检](final-editor-state.json)。未运行全测试程序集或全路线。

## 有效构建对照

两份同版本独立 Player，串行运行且没有构建任务同时进行；1280×720窗口、临时60帧、每次新存档、新进程、相同 C 入口，真实 A／D 输入 C→B→C。两份都已开启本轮低加载预算和贴纸同帧写入保护，**对照只隔离地形烘焙收益**。基线把五份序章快照临时设空，构建完成后还原原字节；最终优化包使用全部快照。两次均 clean build，避免复用另一方案的场景构建缓存。

|指标|未烘焙基线|优化包|
|---|---:|---:|
|C→B 场景 Awake 最大包含时间|3.3618ms|0.3333ms|
|C→B UpdatePreloading 最大包含时间|3.6092ms|2.4035ms|
|C→B 帧数／帧时间最大值|79／16.8635ms|80／16.7853ms|
|B→C 帧数／帧时间最大值|70／16.7780ms|70／16.7745ms|
|各段超过20ms的帧|0|0|

数据见 [统计](comparison.json)、baseline-player-final 与 optimized-player-final 下的结果／CPU JSON。Awake 与 Preloading 存在包含关系，不能相加。PlayerLoop 包含等待帧率的时间，不能把约16.8ms全算作CPU工作。

两份都完成两次真实跨房、正常落地、无游戏／房间错误，C→B 后加载总数由3到4。采样只覆盖首次新增 A 邻房及回程，未做长时间百分位或全图逐镜头检查；不能宣布所有尖峰永久消失。历史约71ms来自编辑器，不能用它和本次独立 Player 数据计算改善百分比。

初始编辑器记录仍出现约63ms加载整合和约79ms PlayerLoop，含场景处理前原规则启用、贴纸 Sprite 变更资源锁等待：[初始编辑器摘要](editor-first-profile-summary.json)。这不作为最终构建的性能结果，也没有掩盖编辑器仍存在的额外开销。

## 构建、运行与边界

[最终构建](final-build-result.json)：`build-bd3b20f161`，95.01秒，221.48MiB，**0错误／0警告**。40个场景覆盖专用引导、正式玩法页面、三章Host和33份内容，前面两轮修复和全能力／二段跳禁用安排均包含。

正式主菜单→序章→正常退出通过；实际 **3840×2160 FullScreenWindow**，退出码0：[原生全屏检查](menu-smoke-native/summary.json)。正常入口记录到1条 `EmberFileLog` 共享日志文件占用错误，0警告；没有据此宣称运行日志全零，也没有停止日志、改框架或改正式存档来掩盖。切房对照没有游戏错误，开启 Profiler 时两份都记录到 RenderTexture.active 释放警告；该警告出现在采样器开关附近，保留原件，CPU汇总剔除前后各4个开关帧。普通主菜单检查未启用 Profiler。

首轮构建因无规则格的 Host 缺少快照而失败，已修正并重新编译／构建；[失败记录](build-first-failure.json)保留。首次隐藏窗口采样未限速而溢出，数据作废；一次并发构建采样只保留功能结果；一次启动等待超时以及 Windows PowerShell 默认编码读取失败也保留，均不计作有效性能证据。最终两份对照为60帧、UTF-8读取、无并发构建的独立运行。

包文件指纹见 [清单](package-manifest.json)，桌面406文件SHA一致、无测试存档：[复制校验](desktop-copy.json)。CPU原始 `.raw` 以 SHA 校验压缩保留，见 profiler-captures.zip 与清单；需要重新导出时先按相对路径解包。构建自动写入的 InputSystem preloadedAssets 和3份动态字体缓存已恢复至本轮开始的干净版本；观察字节压缩保留于 transient-observed.zip，[还原清单](restored-transients.json)。本轮没有提交、推送、升级框架或在线发布。

FlyingMantis／TravelWithMantis 的历史完整路线暂缓、全图通关与山顶已有美术覆盖缺口继续保留。本轮不恢复这些已单列的任务。
