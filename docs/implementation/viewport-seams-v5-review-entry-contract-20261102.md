# v5 逐房效果查看入口

该入口服务于“先完成代码与房间制作，再由用户逐房看效果，最后统一验收”的阶段顺序。

`WindwardRoomTrial.authoringReview` 是显式效果查看标记。它仍捕获真实 Profile、端口阶段和整张实际图，保留门禁资格检查；只不要求从任意中段出生点完成整张图的能力进度可达分析。`WindwardRoomPlan.AuthoringReview` 冻结该标记，Flow 在创建正式写入会话前拒绝非 IsolatedAuthoring 启动，并在房间准备时再次检查冻结标记。隔离来源只绑定当前 GameLifetime，并在模块重置时清除；检查点、死亡恢复和同会话重进会把来源继续传给新入口，不写入产品存档。普通 Profile/AfterUnlockDiagnostic 预设默认 false，保留既有整图 Analyze。

从 FW 中段开始的查看基线只带该房间已有允许集合，不种入前序解锁事件。返回 JumpMushroom 的 after 口仍被真实事件门禁关闭；完整解锁和返程路线留到最终从 FirstStep 起点验收。无缝加载仍使用当前房间、一跳邻居以及原有显式依赖/活跃载具保留规则。检查点、能力规则和原机制不因查看标记而修改。

工作台优先显示带标记的“效果查看”入口。当前序章/山顶保留 LegacyDiagnostic 原装配，不将其改成统一的 FW；森林查看使用已迁移的真实 F/FW Profile。所有入口都经正式隔离制作通道启动；不得直接接入菜单、正式路线或存档入口，不作为父任务验收结果。

[构造检查](evidence/viewport-seams-v5-20261101/review-capability-check.json)确认：普通 FW 中段相邻预设仍被原整图规则拒绝；显式效果查看可冻结原 19 房实际图，允许集合仍为既有 FW，事件数为 0，前序解锁门仍关闭。这里只执行内存构造，没有启动 Play 或执行 F02。
