# Windward 项目接续规则

## Unity 验证规则入口

按下方 Ember 自动同步入口读取当前包内的正式验证规范。2026-10-23 用户要求统一使用框架新规则，原项目临时 3 次／60 秒重连条款已被替代；历史执行证据保留。此调整不增加升级、部署、框架修改、Git 提交、推送或发布授权。

当前阶段与保护边界见 `docs/implementation/S4-implementation-20261022.md`，S3 接续入口见 `docs/implementation/S3-manual-and-S4-handoff-20261022.md`。

<!-- EMBER:PROJECT-RULES:BEGIN -->
## Ember 项目公共规则（自动同步）

需要测试或进行 Unity 验证前，必须完整阅读并遵守[项目测试与 Unity 编译验证规范](<Library/PackageCache/com.ember@2a56db9026f0/Documentation~/maintenance/unity-validation.md>)。
代码修改完成后必须主动通过 Unity MCP 请求重编译，确认本轮编译/域重载完成后读取 Console；不能以刷新请求成功代替编译完成。
理解简化用语先读[通用术语字典](<Library/PackageCache/com.ember@2a56db9026f0/Documentation~/maintenance/glossary.md>)，再按正式活动模板读取 Assets/Game/Documentation/<template-id>/glossary.md（若存在）；字典不扩展操作授权。
规则适用于所有模板和未部署模板的项目。包路径变化后由框架重新同步；链接暂不可用时，通过 UPM 定位当前 com.ember 包中的 `Documentation~/maintenance/unity-validation.md`。
此区块由 Ember 管理，安装、升级和编辑器重载时更新。项目自定义规则请写在区块外；保留已有自定义规则，不以此区块覆盖它们。
<!-- EMBER:PROJECT-RULES:END -->


## 人工验收编译交接门槛

人工入口交付前必须遵守 [项目补充规则](docs/implementation/S4-keyboard-manual-20261023.md#人工验收交接前编译门槛2026-10-23-用户补充)：代码修改后主动触发编译，确认最新修改已导入且编译／域重载完成、无编译错误，再启动 Play；不得依赖用户切回编辑器触发编译，交付后不得继续修改会触发编译的资源。
