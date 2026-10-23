# S1 键盘白盒与基础动作验收

日期：2026-10-18。Unity 6000.5.4f1、Ember 0.20.0、platformer-2d 0.5.0。没有重新初始化工程或修改旧 Mountain。

## 本阶段结论

S1 键盘白盒实施门槛通过：自有方案、基础动作重切、基础实验场、固定输入轨迹以及原序章首屏阶梯/缺口/墙跳顶部落点均具备运行证据。合成手柄仅覆盖摇杆移动/South 跳跃；Xbox 实机仍待验。这里签收的是 A01/A02/A18 当前白盒子集，不是整关、全动画或完整 A01—A19。

- [基础动作和输入 26 项](evidence/s1-basic-animation-26-passed.txt)
- [原几何路线 9 项](evidence/s1-original-wall-route-9-passed.txt)
- [无碰顶跳跃完整边界](evidence/s1-horizontal-flight.json)
- [基础 Clip 静态审计](evidence/s1-clip-audit.txt)
- [最新切片 GUID/fileID/轴心](evidence/s1-sprite-map.tsv)

## 方案与轨迹

正式独立复制 WindwardScheme；正式完整 Copy 建立 WindwardRouteCandidate，Validate/Save 均已执行。基础起跳速度 10→14，其余手感保持基准；无空跳、冲刺、攀边、攻击或翻滚。模板默认方案没有修改。

固定步约 0.02 秒。长跳上升约 3.190927、短跳约 0.757472；完整长跳从起跳到顶点约 0.46 秒、落地约 0.94 秒，空中水平位移约 4.700018。边界观测有一个固定步左右的误差。26 项原始报告的 5.000014 是一秒输入区间位移，包含落地后约 0.30 单位移动；其中“最多一个固定步”的旧描述不准确，以独立轨迹 JSON 为准，测试脚本的说明已更正。

原几何来自序章 Prefab 实例 690271518，217 格碰撞格合并为 32 个水平段。两级台阶、首个缺口、x=6 处三单位高墙均未改尺寸；经贴墙、墙跳、转向后落在顶部 x=7.632198、脚底 y=-0.2350001。这个局部不需要 T08；并未证明后续三关所有通路都不需要 T08，也未声称逐帧复刻旧纵向墙跳。

## 基础动作

| 动作 | 映射 | 检查 |
| --- | --- | --- |
| 待机 | idle-wind 1 的 9 帧 | 原色、脚底、循环资源和实际状态 |
| 左右跑动 | run-5 的前 7 帧 | 两侧画面、原色、脚底、运行 Sprite 引用 |
| 起跳 | jump6 的 0—3 | 上升状态、实际 Sprite、无碰撞根动画 |
| 下落 | jump6 的 4—7 | 下落状态、实际 Sprite、非循环设置 |
| 墙滑/墙跳 | grab-face2wall / jump6 | 两侧贴墙、离墙向上速度、原墙顶部落点 |
| 正式暂停/恢复 | PlayerModule.Pause | 位置和 Animator 时钟冻结，释放后动画时钟继续 |

只修改自有 Prefab 表现层：Sprite local y=0.425、颜色恢复白色；墙切片 pivot x=29/42，y=0.5，SpriteID 保持原值。墙图每帧有色像素 x=20…40，旧居中 pivot=21 导致贴墙约 0.8 单位空隙；修正后两侧画面已复验。碰撞体仍为 1×1.75。

![左跑](evidence/s1-run-left.png)
![右侧原墙](evidence/s1-route-wall.png)
![顶部落点](evidence/s1-route-wall-landing.png)

挥旗、拿放贴纸、死亡、复生的其余切片尚未接入对应玩法，不记为 A18 完成。完整多实例、恢复重载、后续动作中断和构建验收仍由后续阶段覆盖。

## 可重放入口与运行限制

从 FrameworkScene 编辑模式调用 `Game.WindwardPlayer.Editor.WindwardWhiteboxAcceptance.Launch()`；原路线使用 `Launch(true)`。工具沿正式入口加载独立开发存储，临时绑定测试设备并在结束时恢复。测试设备输入经过真实 Input System 和唯一玩家驱动，未直接调用状态 Enter 或写刚体来制造通过。

此前失焦停在 frame=2，恢复前台后旧等待已超时，失败报告保存为 `s1-artwork-background-timeout.txt`。本次重新启动后实际完成 21 项、修正轴心后 26 项和路线 9 项，旧超时不再是当前阻塞。运行结束已退出 Play 并恢复 runInBackground=false。
