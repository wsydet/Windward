# 风径固定镜头 · 2026-12-21

20261221-windpath-fixed，main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2，platformer-2d 0.14.10。中型任务，编辑器定向验证。

[制作规范](../../design/editor/windward-room-puzzle-authoring-spec.md#镜头固定性强制验收) · [fixed 实施](implementation.md) · [camverify 独验](acceptance.md)

移除房内预跟随。F1 与 FA、F2 四次实际交接同帧开始切镜，保留 0.5 秒混合。四种尺寸的钳制函数 128 项通过，长房未做场景实走。过界时角色有短暂离屏。1484 项保护文件一致。保留独验结束的 F1 现场，贴纸 4、5 已取。自动审批拒绝退出 Play 以防丢失运行状态，未另开空档。

本机证据包 .utmp/ember-task-archives/20261221-windpath-fixed/evidence.zip 共 1138 项逐一核对，SHA-256 为 AC20B96530DD2340AC8AF8E59296BD3BB4028E545AE66141A98539CAB4C5BE41。b 为实施记录，v 为独验，ref 为上轮参考。
归档后仅清理本次任务临时目录。
