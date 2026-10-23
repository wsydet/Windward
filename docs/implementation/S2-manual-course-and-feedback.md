# S2 键盘反馈与扩大测试场景（2026-10-20）

用户反馈：“测试了，目前看不到明显的问题了，你可以继续后续方案了，只是下次这个测试白盒地图给我弄大一点，或者直接用老项目的关卡来测试。”

记录为当前 `WindwardWaveTrajectoryCandidate` 的键盘体验认可，保留移动惯性、普通跳、墙面规则、地面旗跳和完整挥旗轨迹。此后没有新的手感调整需求，不继续主动调参。候选保持独立，项目默认与玩家开发窗口选择不替换。

版本沿用 Unity 6000.5.4f1 / Ember 0.20.3 / platformer-2d 0.8.0。执行前实际连接 Windward、FrameworkScene 已保存，技能入口返回 null/READY。Mountain、框架和 PackageCache 只读；未重新初始化、部署、提交或推送，未使用 MCP 截图。

## 人工反馈与观察覆盖

[反馈及日志摘要](evidence/s2-user-feedback-20261020.json) 对应此前 12:26:38 的人工入口。112 条变化记录包含 RawInput 移动、普通跳、墙滑/墙跳和空中挥旗；最多 2 次造风/2 次声音事件，地面旗跳计数为 0。用户总体认可与日志实际覆盖分别保留。地面旗跳沿用此前用户认可及自动保护证据，本份记录不伪称又完成了一次地面旗跳人工测试。

声音事件计数不能证明扬声器实际听感；本次反馈没有单独说明声音，因此不新增独立听感签收。Xbox 继续暂缓。观察器在退出时显示“manual acceptance not completed”是自动状态文本，不会推翻用户在对话中提供的体验反馈。

## 已实施的新入口

- `Windward/Acceptance/S2 Wave Trajectory Keyboard Manual`：现在进入独立的 `WindwardManualCourse.unity`，中央 80 米连续跑道，整体约 160 米宽；两侧对称设置低位入风平台、台阶、墙跳区与底部地面。出生点仍为 (-8, 1)，镜头保留已调整的 11.25 半高和居中跟随。
- `Windward/Acceptance/S2 Original Prologue Keyboard Manual`：进入既有 `WindwardFlagRoute.unity`，使用当前认可候选，包含按旧序章碰撞格重建的局部台阶、缺口和墙顶路线。这是局部原路线，不是完整旧序章，也未复制旧控制器或运行旧工程。
- 两者沿用正式 Play → Main → 关卡事务及同一被动输入、运动、风接触观察器。生命周期日志新增实际 Scene/Config，防止把不同场地的记录混为一谈。
- 原自动白盒 `WindwardFlagWhitebox.unity` 与原路线场景没有改动。新增场景只供开发验证，不加入发行关卡。

场景创建工具为 `WindwardManualCourse.cs`；复制 Windward 现有白盒保留玩家、相机与 scope，然后只替换新场景内的几何。已有场景/配置拒绝覆盖；仅允许在配置尚未创建且场景与源文件字节完全一致时继续本工具中断的初始复制。

准备期间发生过新脚本未先导入导致的 CS0103，以及初始工具误认为表面根对象有 SpriteRenderer 的 MissingComponentException。已分别通过正式导入和引用项目已有白色 Sprite 修正；[失败记录](evidence/s2-manual-course-preparation-failures.txt) 保留，没有因此改玩法或模板。

## 阶段出口

S2 当前候选已取得本次键盘体验认可。T01、生命周期、owner 隔离、快照禁采、左右入风、局部原路线的自动证据沿用[完整轨迹候选报告](S2-wave-trajectory-candidate.md)，不重复整套测试。

本轮补验范围为新场景的实际入场/长距离跑跳/镜头，以及当前完整轨迹候选的动画和音源表现。实际结果见下方续记。

实际运行结果：

- [首轮报告](evidence/s2-ordinary-regression-20261020-043348.txt)：扩大场地通过正式入场、唯一玩家、正确冻结候选、左右长跑、普通跳落地、相机跟随/11.25半高与正式离场。右向地面挥旗7帧、音源播放和释放通过。左向地面挥旗遇到96.411ms渲染间隔，漏观察到 `flag_03`，严格帧覆盖断言失败；该次动作完成和音源播放仍通过。
- [定向复验报告](evidence/s2-ordinary-regression-20261020-043530.txt)：仅补左向地面、左右空中、暂停/死亡声音生命周期。全部通过；左地面最大帧间隔20.465ms，记录到完整7帧，空中两侧完整3帧。没有改播放速度、动作时窗或放宽帧覆盖断言，不重复已通过的大场地和右向地面动作。
- [保护清单](evidence/s2-manual-course-protected-assets.json)：此前8份候选关联资产仍与上一轮证据哈希一致。

这两份报告合起来覆盖本次新增场地和受影响表现；没有补跑三关完整解法、Windows构建或实机手柄。后一次顺畅采样不表示编辑器以后不会发生渲染卡顿，首次失败继续保留。

扩大版人工入口也已实际启动：[生命周期](evidence/s2-manual-lifecycle-20261020-123712-122.txt) 记录12:37:18完成入场；[被动记录](evidence/s2-keyboard-manual-20261020-123718.tsv) 已识别 RawInput 键盘。随后实际读取 Play=true、frame=3304，玩家场景为 `WindwardManualCourse.unity`，冻结 Trajectory.Enabled=true；开发选择和项目默认仍为 PlayerDefaultScheme。最终 Console 为0错误/0警告。保留该人工Play供下次体验，本轮没有把无操作的idle记录记作用户再次通过。

S2 全部出口仍保留未单独确认的扬声器听感，以及用户暂缓的实机手柄项；不把子集通过改成 A01—A19 全通过。S3 的下一实际步骤已按主文档确定为：先以无美术移动平台验证 `EntityTranslationSupport2D.SetVelocity/Teleport` 承载及离台行为，再接 Mantis 项目受风、上下车与回家策略。T02/T03 源码接口存在，但此报告不代表已运行 S3 或签收机关。
