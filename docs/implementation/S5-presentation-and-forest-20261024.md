# S5 旗面进入表现与森林拾取装配

> 2026-10-24 最新结果：首平台移动跳跃、贴纸漂浮/拾取及旗面编辑已获用户人工签收，现场已释放。见 [S5 签收与剩余门槛](../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)。下文未签收/未修复与旧版本均属历史记录；只读结尾旗面视图仍待完成，手柄暂缓，不将 S5 全阶段无条件标为完成。

最新接续：[世界拾取表现与人工入口](S5-world-presentation-and-manual-20261024.md)。下文为上一批证据；世界表现实施及当前验证状态以后续文档为准。

状态：**本批表现接线和十个森林拾取点已实施，增量自动化验证已完成；原角色切片顺序／听感仍待人工确认，S5 尚未整体签收。**接续 [S5 事务与 EUI](S5-flag-editor-20261023.md)。

## 范围与保护

实际 Ember 0.21.4、platformer-2d 0.11.1、Unity 6000.5.4f1。只改项目旗面表现、专用增量验证入口与森林十个拾取点。已认可玩家方案、运动参数、全局重力、风公式和原输入保持。S4 已签收；S5 尚未整体签收。无升级、部署、框架／PackageCache／Mountain 修改，无 Git 提交、推送、发布。

## 原版依据与已知局限

只读来源：Mountain 的 InteractionManager.cs、FlagManager.cs、FlagUI/FlagControl.cs、FlagUI 事务脚本及 Level-Prologue.unity。putdown/pickup 的 AnimDown/AnimUp 在 0.6666667 秒；FlagIn 的 CanControl=0.75、CanCursor=1.3333334、CanBag=1.8333334 秒。

**按真实序列化对象接线，不能只读字段名**：FlagManager.cursor 引用 fileID 1520590371（名称 Bag），bag 引用 564360367（名称 Cursor）。因此 1.333 秒显示背包，1.833 秒显示光标和提示。FlagIn/Out 的位移 Hermite 曲线、BackIn/Out 的 alpha 曲线按来源关键帧值和切线迁移。正常关闭保留 0.667 秒拾起控制阶段；死亡／离区／宿主停止仍立即取消并释放本会话资源。

听感审计：上述脚本没有编辑专用 AudioSource/PlayOneShot 调用，六份相关动画没有音效事件。PlayerAudio 只有既有移动、落地、跳跃、挥旗、死亡、复生声音。保持原编辑静默与场景 BGM，不新增臆造的拿放声。

放下／拾起的旧动画引用各有 8 个唯一 Sprite ID，但旧图片 meta 已丢失切片表。S1 已有各 9 格的重切片。本轮使用现有顺序切片和原事件时长作为表现候选，**不声称已还原旧 fileID 到新 fileID 的逐项映射**，具体姿态与过渡仍需人工确认。不重切或修改已认可玩家图集。

产品表现仅在本会话 InteractionLock 有效时输出 Sprite，不更换玩家 Animator/controller/方案，不驱动 FSM 或刚体；死亡优先且在迟更新前再次校验所有权。EUI 复用原 Prefab，追加 Background/Cursor 真实绑定并正式生成，原基础淡入淡出设为零，避免与原旗面／背景曲线叠加。

## 资产与计划

- [来源／装配计划](../../Migration/Mountain/s5-presentation-assembly-plan.json)：十个 forest ID、类型、原世界坐标、2×2 触发器、来源小图 SHA256。
- [前置检查首次失败](evidence/s5-presentation-assembly-first-failure-20261024.txt)：检查误设八格，实际九格，已在创建资产前失败；修正守卫为九格，不覆盖或重建已有资产。
- 修改前资产和用户代码备份：Library/WindwardS5/20261024-before-presentation。
- [保护核验](evidence/s5-presentation-protected-20261024.json)：82 项全一致。

## 增量验证范围

LaunchS5Presentation(false)：放下前置门槛、原展开曲线和实际显隐时点、拾起期间持续局部锁、结束释放、停用取消及死亡中断、BGM 保持。只覆盖受影响表现生命周期，不重跑上批 26 项事务链。

LaunchS5Presentation(true)：正式森林十个唯一实例、每点原坐标／触发范围／图像引用、白盒调用正式拾取 API、每点准确身份落盘、恢复后十点隐藏且不重复授予。**不代表原路线连续键盘可达性**。

S7 全分支原解法、手柄、S8 Windows 构建与 S5 人工签收仍未覆盖。

## 执行记录

- 首批主动编译完成：2026-10-24 00:07:07 +08:00，0 错误，MVID ad1fe8d5-549c-44d1-91fe-c4fb279e80f2；同 Windward 实例第 2 次有界重连恢复。Console 仅两条 MCP WebSocket 关闭警告。
- 后续执行结果见下方记录。

- 第二批编译 00:14:43 完成，0 错误，MVID b51b7186-d103-4925-b84d-10f38c030c37；第 3 次重连恢复。测试中四条 Unity 6.5 弃用查询警告已改为 FindObjectsByType<T>()。
- 正式 EUI 追加绑定并生成成功。第三批编译 00:20:34 完成，0 错误，MVID 25e7e7c9-16a5-4c91-a9e8-72f237ec89ee，Console 0；第 3 次重连恢复。
- [首轮表现报告](evidence/s5-presentation-20261024-002454-b63b48.json) **FAILED**：6 条完成断言、errors=[]，在 Bag 显隐断言失败。测试在逻辑跨过门槛后、EUI 当帧更新前读取可见性；修正为 LastPostLateUpdate 观测并增加实际时间／显隐诊断，产品表现逻辑未因此改动。后续 tail 入口跳过这 6 条已通过前段断言，只以必要开场动作准备失败边界。

- 第四批（观测时点修正）主动编译完成：00:30:14 +08:00，0 错误，MVID `92fc4dfb-8b20-48a8-bfb1-76b2b66c33b1`，Console 0，第 2 次重连恢复。
- [表现接续报告](evidence/s5-presentation-20261024-003425-c33303.json) **PASSED，13 条完成断言，errors=[]**。观测 time=1.375584，Bag 逻辑／实际均 true，Cursor 逻辑／实际均 false。末端曲线及显隐、拾起阶段锁持有与释放、BGM 持续、停用取消、拾起途中死亡优先和清理均通过。前 6 条原通过断言未重跑；原失败报告仍为 FAILED。
- [表现截图](evidence/s5-presentation-20261024-003425-c33303.png) 已读取检查：原旗面／背景、新光标和中文提示可见，空背包没有赠送物品。底层已有诊断 HUD 不计为正式 HUD。
- `AssembleForest` 已实际执行一次并保存正式 forest.unity；资产刷新完成、Console 0。[场景保留证据](evidence/s5-forest-scene-preservation-20261024.json)：原有 2346 个序列化对象没有删除，已有组件内容不变，仅 SceneRoots 列表改变；新增 50 块对应十个拾取物。没有改原关卡、相机、区域、出口或机关配置。
- [森林增量报告](evidence/s5-forest-pickups-20261024-004003-faa279.json) **PASSED，37 条完成断言，errors=[]**。10 个独立 ID 的原位置／触发器／Sprite、每点准确授予和自动保存、单槽十件非空数据、退出再继续后十点隐藏且 Commits=0 均通过。此报告使用正式拾取 API 白盒调用，不代表连续路线可达性或新 Play 域重载专项。
- 正式三关组件数：序章 1、森林 10、山顶 0，合计 11；保留 13 项定义，未赠送 0/3。[资产／绑定证据](evidence/s5-presentation-assets-20261024.json) 保存本批资源哈希与 7 个正式页面绑定。
- 最终保护核验 82/82 全一致。最终 Unity 为 FrameworkScene，Play=false，无待编译／更新、无编译失败、场景无脏修改，Console 错误／警告 0。运行过程中各次 MCP 暂断均按框架规则等待后查询同一实例，最多使用 3 次重试；未重发未确认的编译、装配或测试调用。

## 接续门槛

1. 由用户人工检查放下／拾起候选切片的姿态、脚底和节奏，旗面进入／退出、BGM 持续与静默听感。当前自动化通过不代替签收。正式安全区稳定站立按 E，等待展开；E 或无预览时 Esc 正常收起。过渡早段输入不会提前释放角色。
2. 世界拾取沿用首个最小闭环的静态贴纸图。只读核对旧 `StickerCollect` 与 `temp-collection.prefab` 后确认原版还包含通用漂浮动画和拾取消散 effect；这项表现迁移尚未实施，不能把十一点装配称为原版世界拾取表现全通过。
3. 旧 putdown/pickup 子 Sprite ID 缺映射的限制保持公开；现有顺序切片是候选，若人工发现姿态差异，应只调整本产品表现映射，不重切或修改已认可方案／手感。
4. S7 的十一点物理路线、全部关卡分支和原解法，手柄，以及 S8 Windows 构建仍待后续。S5 不整体收束为通过。下一轮先完成上述表现人工核对／原世界拾取表现，再按主实施文档推进剩余 S5 门槛。
