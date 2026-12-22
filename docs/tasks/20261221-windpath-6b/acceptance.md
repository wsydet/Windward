# Windward 6B R2 独立验收

/root/sixb_verify，AC1–3 通过，范围限于制作前准备。

- AC1 在 Windward@b79fd5655be1b8df FrameworkScene 编辑态重新调用 PreviewExtensionSkills(Load())、Resolve、EnabledScopes、GetTemplateSkillExecutionBlockReason 和 RequireExecution()。七项生效，含 authoring 和 trial，windward.level-authoring 有效，无问题或预览变动，阻塞原因 null，生产守卫未抛错。见 evidence/verify-unity.json。首次内存探针误取 Resolve.ModuleScopes，已改读 EmberExtensionDocuments.EnabledScopes。独验会话技能列表已发现 windward-create-room。项目目录仅上限变为 0.14.10，记录 project/windward、deployed 0.14.10、技能 0.1.1，目录 SHA256 e201cd09…、源和副本 dcd4ed1f… 与记录吻合。
- AC2 复读 phase6b-readiness.md 修订版及实际逻辑。全开排除 air-jump、候选和旧图差异、NotFound 才开新局与初始化前覆盖根方案明确。左右上各一底二、双向 Before 口及独立 After 口、OnTriggerStay2D 授旗、回走和隔离根冷启动检查已列入。尚未实现或运行验收。
- AC3 复算 protect.csv 1428 项及 impl-existing.json 80 项，均无哈希变化。备份 15 条旧记录逐项语义一致，现有 24 条，新增九项文件指纹吻合。原 ember-solution-design 两文件与安装记录不符，已核实本轮未改变，范围外保留。未 Play、建房、触动玩家存档、改代码、提交或执行全测。
