# Windward 6B · 正式建房准备

20261221-windpath-6b，2026-12-21。Windward main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2，platformer-2d 0.14.10。中型任务，主控负责能力与存档核对及清单，sixb_impl 实施，sixb_verify 独验。

[实施与早期阻塞](implementation.md) · [独立验收](acceptance.md) · [核对结论与样房工单](../../design/planning/windpath/phase6b-readiness.md)

- AC1 通过。修正项目兼容上限并按原扩展选择重签，恢复项目归属，联动恢复八项模板技能。新会话已发现，Unity 编辑态两项门禁通过。未升级或执行通用模板更新。
- AC2 通过。完成入口、授旗、存档边界和双房清单的静态核对。6C 先解决全开覆盖和独立根，再实测双向过门与冷启动。未实现运行时隔离。
- AC3 通过。1428 项保护文件和既有技能未改，保留 ember-solution-design 两项原有指纹差异。未创建关卡、启动 Play、修改代码、读写玩家存档或提交。

本机完整证据包位于 .utmp/ember-task-archives/20261221-windpath-6b/evidence.zip，24 个文件逐项复核。SHA-256 为 B0977A6F4C8789197C83FE8C44EB24755B82E5E46ADBF778F7D112C1C3144D9B。报告内 evidence/ 指包内同名目录。impl-backup 为事务前记录，impl-proposed 和 impl-verified 为重签前后结果，impl-check 为指纹核对，verify-unity 为独立复查，protect.csv 为保护清单。
6B 已完成，归档校验后仅清理本任务的 ember-workflow 临时目录。
