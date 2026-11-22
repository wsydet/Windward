# Windward 项目接续规则

## Unity 验证规则入口

按下方 Ember 自动同步入口读取当前包内的正式验证规范。2026-10-23 用户要求统一使用框架新规则，原项目临时 3 次／60 秒重连条款已被替代；历史执行证据保留。此调整不增加升级、部署、框架修改、Git 提交、推送或发布授权。

当前内容、采用版本和验收边界先读 [当前状态](docs/implementation/current-state.md)，实际操作与版本规范见 [当前规范入口](docs/implementation/current-workflows.md)，历史阶段待办的后续结论见 [阶段对账](docs/implementation/stage-history-and-open-items.md)。

已确认的保护边界继续保留在 `docs/implementation/S4-implementation-20261022.md`；`docs/implementation/S3-manual-and-S4-handoff-20261022.md` 是S3/S4历史交接与证据来源，不再作为当前阶段或旧现场恢复指令。以上导航不扩展测试、制作、归档或发布授权。

<!-- EMBER:PROJECT-RULES:BEGIN -->
## Ember 项目公共规则（自动同步）

需要测试或进行 Unity 验证前，必须完整阅读并遵守[项目测试与 Unity 编译验证规范](<Library/PackageCache/com.ember@191e7b91833d/Documentation~/maintenance/unity-validation.md>)。
代码修改完成后必须主动通过 Unity MCP 请求重编译，确认本轮编译/域重载完成后读取 Console；不能以刷新请求成功代替编译完成。
理解简化用语先读[通用术语字典](<Library/PackageCache/com.ember@191e7b91833d/Documentation~/maintenance/glossary.md>)，再按正式活动模板读取 Assets/Game/Documentation/<template-id>/glossary.md（若存在）；字典不扩展操作授权。
新项目、较大功能及跨对话接续按[AI 分阶段开发与交接规范](<Library/PackageCache/com.ember@191e7b91833d/Documentation~/maintenance/ai-workflow.md>)执行；调用 ember-solution-design 并说明需求后按工程量推荐完整多对话或简化单对话模式，由用户选择；已有指定或接续任务沿用。完整模式由主对话统一调度阶段、收取结果和安排返工；简化模式在当前对话完成并自检。
验收地点独立于模式，消费端待验收时保留任务与证据，不标整体完成；满足所选验收条件后由主对话归档清理。未调用技能的小修复和连续调试可简化。保留已有授权，不因阶段切换重复审批；同一对话复查不记为独立验收。
规则适用于所有模板和未部署模板的项目。包路径变化后由框架重新同步；链接暂不可用时，通过 UPM 定位当前 com.ember 包中的 `Documentation~/maintenance/unity-validation.md`。
此区块由 Ember 管理，安装、升级和编辑器重载时更新。项目自定义规则请写在区块外；保留已有自定义规则，不以此区块覆盖它们。
<!-- EMBER:PROJECT-RULES:END -->


## 人工验收编译交接门槛

人工入口交付前必须遵守 [项目补充规则](docs/implementation/S4-keyboard-manual-20261023.md#人工验收交接前编译门槛2026-10-23-用户补充)：代码修改后主动触发编译，确认最新修改已导入且编译／域重载完成、无编译错误，再启动 Play；不得依赖用户切回编辑器触发编译，交付后不得继续修改会触发编译的资源。
