# 20261220-trial1x1 · 候选五房 1×1 调整

2026-12-20，Windward main 8df7aa24，原本地未跟踪候选五房，Unity 6000.5.4f1，Ember 0.35.2，平台模板 0.14.10。按 ember-dev-workflow 中型接续，用户授权直接实施与调度，/root 主控，/root/trial1x1_impl 实施，/root/trial1x1_verify 独验。原五房入口见[操作和旧版回执](../../design/planning/windpath/phase5a-implementation.md)，新版以本页为准。

[实施记录与复现串](implementation.md) · [独立验收](acceptance.md)。R1 仅调整 WindpathTrial.cs、WindpathTrial.Layout.cs、WindpathTrial.json。AC1 统一房框、核心和镜头。AC2 P3 坑深 9.5 格，左侧回阶。AC3 F2 异侧墙跳开启蓝门。AC4 F3 蓝旗左墙 5.5 格，短台接近和抬高踏板。AC5 离台撤销 Enter。AC6 旧关和六房保护 993/993。AC7 主动编译和定向复验已通过，P3 Play 供人工体验。F3 同串有时机差异，极限反冲仍可能退回左台，未穷举路线。未做全量回归或真人签收。

FrameworkScene → Windward → 风径候选 → 序章 P3–P5。1–5 选房，R 重试，站在目标上按 Enter。原始记录、指纹与备份在项目本机 .utmp/ember-task-archives/20261220-trial1x1/evidence.zip，SHA-256 3D6D98867E0BCE86926269180F258FB038D3F7B11F6DD28117806562EB62750B 。未创建临时 Unity 工具。保留用户已有升级差异，不提交。
本轮定向验证与试玩交付完成。已清理仅本轮临时工作目录，保留完整归档与原项目任务。
