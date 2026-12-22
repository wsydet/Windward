# 20261221-forest-tail 森林后段

2026-12-21，Windward main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2。中型任务，编辑器独验完成，保留 F6 Play，未提交。

[路线及限制](../../design/planning/windpath/forest-tail.md) · [授权与调度](handoff.md) · [建房](implementation.md) · [运行机制](implementation-play.md) · [绑定](interface.md) · [独验](acceptance.md) · [交付](delivery.md)

19 房 18 对连接。tailworld 完成积木拼接，tailplay 实现机制。tailcheck 首轮发现 T03-1，修复 F6、F7 下层返程后复验通过。向左回 F5 及 F8 回 F7 需跳过门槛。F9 测试低路和续读，未测死亡，未构建 Player。

本地证据 .utmp/ember-task-archives/20261221-forest-tail/evidence.zip 逐项核验 148 文件，SHA256 CD2551244FBFE9EFBACB1A8EC8190A1223AF90955AF19A76F65F029A773CDE18。包内 evidence/01join、01verify、0104ready 覆盖拼接、回读及试玩，tools/03 下按独验记录编号查输入和镜头轨迹。
归档后仅清理本任务临时目录。
