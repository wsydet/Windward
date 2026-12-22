# 6C · 序章正式样房

20261221-windpath-6c，2026-12-21，main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2，platformer-2d 0.14.10。中型任务，主控分派 pilot、rooms 实施，check 独立验收。用户指定只在 Unity 编辑器验收。

[能力和存档隔离](implementation-a.md) · [制作记录](implementation-b.md) · [双房与回执](../../design/planning/windpath/phase6c-rooms.md) · [独验](acceptance.md)

- AC1 通过。试点专属路线能力和独立存储根，旧路线在临时目录重进保持轮次与能力。试点运行后旧沙箱哈希不变。未操作真实玩家存档。
- AC2、AC3 通过。键盘三次过门、接触授旗一次、实挥落岸、死亡恢复、退出 Play 继续和新档重置。无中途存点，继续从 P1 起步，回到 P2 恢复挥旗。独验另起全新 P1 供试玩。
- 选择 FrameworkScene，从 Windward / Windpath / P1 New 开新档，同一编辑器会话退出 Play 后用 Continue 继续最近试点。旧主菜单入口不变。仅白盒视觉，art 回执记录当前状态，后续仍需人工试玩与美术验收。未构建 Player、跑全量测试、测异常签名与旧结算。菜单归属警告详见独验。
- 1026 项保护文件哈希一致。完整证据包 .utmp/ember-task-archives/20261221-windpath-6c/evidence.zip 共 59 项，SHA-256 为 80524EC284527D119BAB30E142BE822B01E92987AEC2E2A45BEBAC6057439919。报告所述 CSV、JSON 在包内 evidence 目录，a 为隔离，b 为制作，v 为独验。tools 仅为过程记录，勿重复创建。
6C 编辑器范围已完成，证据包逐项校验后仅清理本任务的 ember-workflow 临时目录，保留试点存档。
