# 6B R2 实施自查

AC1、AC3 实施自查通过。主控确认重签已声明的四项扩展及联动恢复八项模板发现副本属于必要范围。维持 R1 项目 catalog 上限 0.14.10，技能修订 0.1.1 与正文不变。以下 R1 为此前阻塞记录。

Windward@b79fd5655be1b8df 编辑态复核 R1 拟签收清单完全一致，无备份提示或错误。经面板同款 CreateConfiguration、ValidateTemplatePreview 和 EmberProjectOperationGate 写入检查调用 EmberExtensionProject.Save，正式事务重签 ProjectSettings/EmberExtensions.json 并维护 .agents/ember-ai-skills.json 与九个缺失的发现副本。无独立模板升级。未改 Assets、包、代码、存档、路线。未编译、Play、建房或实操菜单。

- evidence/impl-backup 保存事务前原始配置与安装记录，impl-existing.json 保存原发现文件和模板源指纹。impl-check.json 证明 15 条既有记录语义不变，原文件 SHA256 全部一致，安装后共 24 条，enabled 不变，项目源与副本、目录与记录指纹一致。归属 project/windward，部署 0.14.10。
- evidence/impl-verified.json 为重读结果。七项扩展生效，无配置问题，模块有效，组合预览九项一致、HasChanges=false。GetTemplateSkillExecutionBlockReason 返回 null，RequireExecution() 无异常。仅证明正式门禁通过。独立模板升级的换行差异未处理。磁盘已安装，当前会话初始技能列表未列出，重新加载会话后再确认发现。
- 回退应先停止执行，保存新增修改，按正式项目中心流程撤回绑定和发现副本，参考备份核对原始状态，仅恢复本次 catalog 上限。不单独手改安装记录或覆盖其他工作区成果。
# 6B R1 实施自查

AC1 受阻。Windward@b79fd5655be1b8df 编辑态调用 PreviewCurrentTemplateSkills，见 evidence/impl-preview.json。g 为 GetTemplateSkillExecutionBlockReason 返回，result 为 RequireExecution() 异常，两者均报缺少有效所有权。磁盘无安装目录、记录无目标 ID，本会话也未发现该技能。

项目 windward 技能 0.1.1 要求 platformer-2d 0.13.0–0.13.5，部署 0.14.10 超上限，当前包 0.35.2 满足最低 0.25.1。实际生产入口包含 Options、CreatePlan、GenerateContent、CreateDefaultTrials、CreateTrialPreset、WriteReceipt、旧关专用入口及 guard，几何版本 7，二维小关编排菜单已声明。EmberExtensions.json 声明 authoring、trial，契约均为 1。windward.level-authoring 注册条件为 WindwardFlow、Player，源码均 Enabled。以上不证明安装后绑定通过。已将上限从 0.13.5 改为 0.14.10，保持项目 ID 与依赖。

Core/Editor/EmberProjectSetup.AISkills.cs 的 SyncCurrentTemplateSkills 复核整个计划，未见项目单项同步。原始预览涉及另外 11 个 Assets 文件和技能基线，逐文件 SHA256 不同，换行归一后正文一致，见 evidence/impl-diff.json。按仅目标限制停止。未经允许不得重写这些文件。该独立更新路径未执行同步或安装后复验。

AC3 本阶段仅改项目 catalog 上限及任务记录与证据。未改资产、代码、包、技能正文或安装记录，未 Play、建房、编译或测试。evidence/impl-hashes.json 为上限修改前 SHA256，impl-after.json 为修改后。需要回退时仅将上限恢复至 0.13.5，保留既有工作区。后续若获授权应重新预览，先保存工作区原始字节和安装记录，失败保留事务备份，不手改归属。


## 扩展面板组合预览

经主控指示改用部署本地来源。反射调用 EmberProjectSetup.PreviewExtensionSkills(EmberExtensionProject.Load())，未改计划。实际上限修改后无差异，Resolve 仅 ember.core 有效，模块 windward.level-authoring 有效。ProjectSettings/EmberExtensions.json 仍绑定 0.14.6，导致扩展失效，详见 evidence/impl-resolution.json。

沿用面板 CreateConfiguration(Load().enabled) 只读拟签收，PreviewExtensionSkills 与 ValidateTemplatePreview 成功。evidence/impl-proposed.json 列出拟生效的七项契约和九项安装，包括另外八项已从工作区删除的模板发现副本。该路径无需更新 Assets，仍超过仅目标范围。未保存扩展配置，未安装。继续须授权重签原扩展组合及恢复八项发现副本，再复核配置、来源和门禁。

