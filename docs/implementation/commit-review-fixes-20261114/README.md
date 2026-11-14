# 提交前审查三项修复与定向验证

2026-11-14。用户授权修复项目技能兼容、性能证据 LFS 和章节入口保存三项问题，字体缓存、场景及项目设置保留本轮开始的字节；本轮没有提交、推送、发布或重新构建。

## 修复结果

1. ProjectSettings/EmberProjectSkills/catalog.json 将 windward-create-room 的最高兼容模板调整为实际已采用的 0.13.2。项目技能源正文未改，通过框架正式扩展配置保存入口恢复技能登记及发现副本。两项官方 guard 均为 null，当前技能预览无待同步变化；原扩展配置逐字不变。见 [同步证据](skill-sync.json)。
2. .gitattributes 为 ordinary-closed-valid.raw 和 ordinary-closed-valid.json 添加精确 LFS 规则，保留原始证据。两份文件分别为 485267296、120204463 字节；实际 git lfs clean 生成有效指针，.git/lfs/objects 中对象与原文件 SHA-256 一致。未暂存文件或更改 Git 永久配置。见 [指针与对象校验](lfs-validation.json)。
3. WindwardRoomChapterParticipant 的归属查询显式包含冻结 EntryCheckpointId，与存档恢复规则一致，保留旧入口兼容和未知身份拒绝。WindwardRunCommands 在设置退出阶段、退出标记和暂停之前捕获完整存档；捕获失败返回 false 并报告错误，保留运行现场和旧档，允许修正后再次返回。

## Unity 验证

仅操作 Windward@14c64878d656e2e5，Unity 6000.5.4f1，Ember 0.25.5。代码修改后主动通过 MCP 请求全资源刷新及编译；编译中曾短暂断连，恢复后确认域重载完成、Runtime MVID 从 9953f950-731b-4440-9510-203ec4a5e8e1 变为 32b8b0c7-dcd3-4951-ab42-dab342d9bea7，非编译/更新、无编译失败，再读取 Console 无错误/警告后启动验证。[编译与 guard](compile-and-guards.json)

- [三章入口映射检查](entry-mapping-validation.json)：18 项通过。直接使用三章正式资产和实际已加载的 C#，验证冻结入口归属、未知身份拒绝、旧入口兼容、schema4 捕获、原布局恢复及平移后布局恢复。只使用独立 PreviewScene 和内存副本，不保存资产。
- [隔离序章真实保存检查](runtime-entry-save.json)：8 项通过。正式入口经原试玩生命周期启动，库为 Library/PlayerFormalAcceptance/f70b81cb38004e6e901f0a6be00b650a。自然运行已触发物理检查点，因此检查器显式以正式入口快照重建入口基线，再验证实际落盘/读回；不能写成自然未触发任何检查点的玩法输入验证。随后设置一个未知检查点，验证返回 false、不抛出、阶段和 pending 标记保持、不占用退出命令、不覆写上次成功磁盘记录；恢复合法入口后真实保存并返回成功。
- 验证脚本方法体保存在 [映射脚本](entry-mapping-validation.cs.txt)、[运行脚本](runtime-entry-save.cs.txt)，通过 MCP execute_code 在内存编译调用；不加入 Player 或自动运行。

未执行全量测试、全路线通关、视觉校准、Windows 构建或正式存档迁移。已有蓝图/后处理收束边界保持。

## 保护与收尾

116 份字体、场景及项目设置资产均与本轮开始 SHA-256 相同，没有恢复或清理原有修改。[开始指纹](protected-before.json) · [结束检查](protected-after.json)。编辑器最终 FrameworkScene 未脏、非 Play、无活动试玩、无清理中状态、内容实例 0；非编译/更新、无待域重载或外部资源变化，Console 错误/警告 0。[最终现场](final-unity-state.json) · [编辑器状态](final-editor-state.json) · [Console](final-console.json)

两份 C#、技能 catalog、.gitattributes 及登记的修改前副本在 .utmp/commit-review-fixes-20261114/before。没有用全仓 restore/reset 覆盖原有工作。

## 同步失败与恢复说明

完整技能同步曾在框架事务尝试替换 Assets/Game/Documentation/TemplateSkills 目录时返回 Windows Access denied；MCP 的等待窗口先返回空结果，事后从执行历史取得真实异常。用户确认没有原生弹窗。该事务未完成并已回滚，未修改框架缓存或绕过 guard。最终改用 EmberExtensionProject.Load/Save 对原启用组合执行正式技能发现事务，配置字节不变，成功恢复项目技能。失败时暂存/备份保留在 .utmp/ember-ai-skills，不能据早期空结果宣称同步成功。

Git LFS 的初始 Access denied 来自工具进程对 .git/lfs/tmp 的写入限制；允许本地对象缓存写入后，正常 LFS 过滤器运行成功，没有关闭 LFS 或将大文件降为普通 Git blob。

更新后的完整提交分组见 [复审与显式命令建议](review-groups.md)。命令仅供后续逐组审阅，本轮均未执行。
