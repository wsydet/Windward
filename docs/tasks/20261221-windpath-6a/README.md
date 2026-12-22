# 风径 6A · D 阶段问题收尾
2026-12-21，Windward main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2，platformer-2d 0.14.10。按 ember-dev-workflow 中型执行，主控调度 six_impl 实施，six_verify 独验及复验。

[D 阶段原问题](../20261221-windpath-d/README.md) · [实施记录](implementation.md) · [独立验收](acceptance.md) · [正式资产化方案](../../design/planning/windpath/phase6-production.md)

|问题|结果|
|---|---|
|D01|P5 按本局背包隐藏已收 13 号并禁止再次触发。R、重入和新局实收通过|
|D02|S10 分开显示首次成绩和当前背包，Enter 回访本局，N 后 Y 确认新局，Esc 取消。实测首次 0、回访补收、重登保持首次成绩，另开新局可结算 2 枚|
|D03|F7 加下落及左转标记。空袋进入 FE 再返回，取 9、R、进入 F8 通过。原边界保留，持续右走仍可能越界|
|D04|S3 两段按云相位提示登乘、等候、离云与落岸。R1 实测云起步有短暂提示闪回，R2 仅延续 0.1 秒显示，复验无闪回|

范围为四问题定向虚拟输入与运行时状态检查。未重跑整个 D 阶段，未做人类误失率、满袋小屏裁切或正式存档验证。项目编译通过，R2 Console 保留中断时两条 MCP ExecuteCode 工具错误。时间与输入已恢复，Unity 已退回编辑态。保护指纹在验收前后相同，验收后另更新设计目录导航。未修改正式地图、技能或框架。
本机证据包 .utmp/ember-task-archives/20261221-windpath-6a/evidence.zip 包含任务、原件及验收采样。
SHA-256 B998E77DE8D1D78601103B67101D5E4EDD84F325FF5D66F5D03B22ED4EEC6D98
