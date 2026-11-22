# Ember 0.28.1 与 platformer-2d 0.14.1 升级回执

2026-11-23，用户完成正式全量部署后，按授权恢复本地业务内容并保留 GPU Resident Drawer 修复。本回执记录采用结果和验证范围；不改变既有玩法、性能及人工验收边界。

## 正式采用

|对象|升级前|升级后|
|---|---|---|
|Ember|0.26.0|0.28.1|
|platformer-2d|0.13.5|0.14.1|

正式部署记录时间为 `2026-11-22T16:14:42.8921838Z`，模板 contentHash 为 `c2db6d0f51b94bbb078821186232b5f1`。Packages 清单与 lock、部署记录及 `ProjectSettings/EmberTemplateBaseline~` 一起采用；基线保留新模板原始内容，不以恢复后的产品资源重建基线。提交前核对的 170 份变更基线文件均与新版模板快照一致。

## 业务保护和合并

- 原有 Windward 关卡、玩家方案、业务模块、存档与流程、产品 UI、布局及字体身份按原路径与 GUID 保留。旧模板、新模板、本地内容三方复核共 9,356 个资源单元，最终全部 verified；22 项复核均有明确决定，未决及最终失败均为 0。
- 接入新版红点模块适配、视口生命周期和 GM/UI 更新。GameMainState 保留退出主菜单时 ClearBackground 的本地行为，同时采用新版视口进入和句柄释放。
- 保留四套既有字体皮肤及其产品字体身份，新增模板的 AlibabaPuHuiTi3 皮肤；新版配置引用映射到保留的本地 GUID。
- `Assets/Settings/PC_RPAsset.asset` 保留 `m_GPUResidentDrawerMode: 0`。此前启用 GPU Resident Drawer 时，SoftGlass UI 使用的渲染路径导致反复警告；本轮未改变渲染器路径。
- AI 技能发现入口采用当前框架正式状态；项目自有 `ProjectSettings/EmberProjectSkills` 源文件保留，不用历史发现副本绕过执行资格。

原始备份和逐项恢复记录保留于本机忽略目录 `.utmp/ecr/1122a`，包括 O/N/L、部署后快照、候选投影、journal、review-decisions、recovery-result 和 unity-validation；这些大体积恢复材料不纳入版本库。恢复后 17,972 个文件校验通过，重复 GUID、已替换字体 GUID 残留及字体子资源 fileID 错误均为 0。

## 已完成验证

- Unity MCP 执行普通资源刷新，再显式请求编译。UTC 2026-11-22 17:15:58 开始、17:16:24 完成编译，17:16:26 观察域重载；Assembly-CSharp MVID 已变化，编译错误 0，随后 Console 错误 0。仍有 Unity 6.5 CS0618 弃用 API 警告，未扩大范围迁移。
- 正式 EUI ValidateBinding/GetBindingSnapshot 检查 Main、Loading、Gameplay、Settings、Background、PlayerHealth 六个 Prefab：绑定问题 0、缺失脚本 0；五套字体皮肤共 15 个引用均有效。
- 仅执行 GameLoadingProgressTests 的三个指定方法，参数展开为 6 个 PlayMode 用例：6 通过、0 失败、0 跳过。覆盖快速路径、完成门槛及进度条/数字独立显隐。作业 ID 为 `1c7f3a211a254efb8567a958cd26d891`，没有运行整个测试程序集。
- 正式模板技能预览为 platformer-2d 0.14.1，hasChanges=false，无需补充同步。
- 验证结束回到 FrameworkScene 编辑模式，场景不脏、没有运行 Play、编译或资源更新。

## 保留事项和提交范围

外部引用复核发现四份历史资源共 15 个不可解析 GUID，均已存在于部署前本地内容，目标未出现在旧受管资源中：temp-wind1 动画 1 个、旧 Windows Validated 构建配置 3 个、DefaultVolumeProfile 旧组件 4 个、PC_Renderer 旧 ProbeVolume 调试资源 7 个。保留原样，本轮没有修复这些历史引用，也不代表全图、构建或视觉验收。

三份升级前字体动态字形草稿（DefaultLightSans、NovelSerif、DingTalk-JinBuTi）、119 份历史资料以及独立的 EditorSettings Play 设置变化不属于本次升级提交，继续保留在工作区。后续恢复应以当前资产和已有 journal 为准，不重放已完成的整树恢复覆盖新工作。
