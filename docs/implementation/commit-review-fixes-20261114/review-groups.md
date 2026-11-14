# 修复后的提交分组复审

2026-11-14。三项问题均已修复并完成定向验证，未发现本轮范围内仍需阻断提交的新增问题；没有执行任何暂存、提交、推送或发布。实现和验证边界见 [修复回执](README.md)。

## 工作区事实

- 主仓库：C:/Users/wuyu/My/Windward；分支 main；77 修改 / 144 删除 / 649 未跟踪，共 870 项。暂存区为空。221 files changed, 1359 insertions(+), 11580 deletions(-)。
- 妙搭嵌套仓库：docs/Tools/RoomTerrainLabMiaoda；分支 sprint/default；6 修改 / 4 未跟踪，暂存区为空；与主仓库重叠的文件不能混淆两个提交历史。Start-Lab.cmd 在主仓库已跟踪、嵌套仓库未跟踪。
- 使用正常 Git LFS 过滤器、关闭 untrackedCache/fsmonitor 复核；上一轮 12 项过滤器假差异不再计入。两份大证据现有 filter/diff/merge=lfs、text unset，真实 clean 指针及本地对象哈希核对通过；未写入 index。

## 对三项问题的复审结论

1. 技能最高模板兼容版本为 0.13.2，官方组合保存事务已恢复登记和发现副本；guard=null、预览无待同步差异，扩展配置字节不变。源技能正文与初始维护源一致；原删除已从 Git 变更集合消失。完整技能同步因目录 Access denied 回滚的失败证据仍保留，最终采用正式扩展发现事务。
2. 两份性能原始证据完整保留并采用精确 LFS 规则；规则与证据归入同一提交建议组。LFS 过滤器不再需要禁用；本工具运行 Git 时需允许写本地 .git/lfs 缓存。
3. 正式章节入口身份已映射到冻结起房，旧入口及未知身份校验保留。返回操作先完成捕获，再取得退出所有权；真实负例确认失败后不改变退出阶段/pending/命令计数，不覆写旧磁盘记录，恢复合法入口后可重试返回。

源码改动已通过 Unity MCP 主动编译/域重载及新 MVID 确认；三章映射18项和隔离序章存档8项检查通过，最终Console无错误/警告。这是本轮定向结论，不代表全量/全路线/全部中间提交均已独立编译。

## 保留和排除项

用户指定的三份字体缓存、FrameworkScene、EditorBuildSettings、ProjectSettings 均保留开始时字节，不暂存/恢复/清理。116份保护文件最终哈希一致。未忽略的 audit_graphs.cpython-314.pyc 仍保留本地，排除提交。Library、Temp、.utmp及根Builds是现有已忽略产物。

54项Assets迁移的GUID及meta配对结论保持；没有新增缺失meta或GUID变更。原始失败采样、回退备份和诊断截图是有归属的证据，不按文件名自动删除。已跟踪的EmberTemplateBaseline~仍与模板采用一起保留。

## 分组统计

统计采用当前新增/修改/删除视角，迁移尚未暂存，不预先合并为rename。

|组|内容|新增|修改|删除|
|---|---|---:|---:|---:|
|01|框架、模板采用及基础 UI 规范|91|21|80|
|02|性能调研与消费验证证据|89|1|0|
|03|方案设计技能|0|2|0|
|04|资源长路径缩短|16|1|8|
|05|透明安全墙闭环|115|12|0|
|06|蓝图定位与一跳加载|132|21|0|
|07|全能力临时试玩|9|3|0|
|08|三章后处理与增强泛光|120|3|0|
|09|贴纸图片分类迁移|60|2|56|
|10|Windows 试玩构建证据与引导场景|16|0|0|
|11|当前状态与实施导航|0|3|0|
|12|需要按差异块拆分的共享源码|0|2|0|
|13|保留不动且排除暂存的字体缓存与场景/项目设置|0|6|0|
|14|应排除的 Python 缓存|1|0|0|

## 提交依赖及共享差异块

建议顺序：01/02/03/04 → 05安全墙 → 06蓝图与存档（含本轮修复/证据）→ 07全能力 → 08后处理；09贴纸分类可独立，10构建交付证据与11导航放最后。01须包含项目技能catalog和正式安装记录；02必须同时包含.gitattributes及两份原始证据。

- WindwardRoomProtectionBuilder.cs 在05选择安全墙及Whitebox路径差异，在06选择SharedCovers蓝图投影差异。
- WindwardRoomTrial.cs 在06选择StartSpawn/Capture/Plan Layout差异，在07选择CaptureAbilities全能力分支。

两份共享源码列在12组，按以上差异块分配，不能整文件重复暂存。13/14保持排除。下列PowerShell命令仅为具体建议，不是已经执行的操作；后续实际使用前核对工作区和已暂存内容。


## 01 框架、模板采用及基础 UI 规范

- M .agents/ember-ai-skills.json
- M AGENTS.md
- M Assets/Editor/EmberDeployedTemplates.json
- M Assets/Game/Documentation/base/DefaultUILibrary.md
- M Assets/Game/UI/Editor/UIFoundation/DefaultUILibraryBuilder.cs
- M Assets/Game/UI/Editor/UIFoundation/DynamicUIBuilder.cs
- M Assets/Game/UI/Editor/UIFoundation/ExpandedUILibraryBuilder.cs
- D Assets/Game/UI/Runtime/UIFoundation/Item.meta
- D Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs
- D Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta
- D Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs
- D Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta
- D Assets/Game/UI/Runtime/UIFoundation/Page.meta
- D Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs
- D Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta
- D Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs
- D Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png
- D Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png.meta
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png
- D Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png.meta
- D Assets/GameResource/Resources/UI/Common/Textures.meta
- D Assets/GameResource/Resources/UI/Common/Textures/DefaultLight.meta
- D Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png
- D Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png.meta
- D Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png
- D Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png.meta
- D Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png
- D Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png.meta
- M Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipExamplePage.prefab
- M Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipLeafItem.prefab
- M CLAUDE.md
- M Packages/manifest.json
- M Packages/packages-lock.json
- M ProjectSettings/EmberExtensions.json
- M ProjectSettings/EmberProjectSkills/catalog.json
- M ProjectSettings/EmberTemplateBaseline~/Assets/Game/Documentation/base/DefaultUILibrary.md
- M ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Editor/UIFoundation/DefaultUILibraryBuilder.cs
- M ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Editor/UIFoundation/DynamicUIBuilder.cs
- M ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Editor/UIFoundation/ExpandedUILibraryBuilder.cs
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs
- D ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures/DefaultLight.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png.meta
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png
- D ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png.meta
- M ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipExamplePage.prefab
- M ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipLeafItem.prefab
- M ProjectSettings/EmberTemplateBaseline~/template.json
- A .agents/skills/ember-ui-normalize/SKILL.md
- A Assets/Game/UI/Runtime/Module/UIFoundation/Item.meta
- A Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs
- A Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta
- A Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs
- A Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta
- A Assets/Game/UI/Runtime/Module/UIFoundation/Page.meta
- A Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs
- A Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta
- A Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs
- A Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png.meta
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png
- A Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png.meta
- A Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture.meta
- A Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot.meta
- A Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png
- A Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png.meta
- A Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png
- A Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png.meta
- A Assets/GameResource/Resources/UI/Module/模板/DynamicTexture.meta
- A Assets/GameResource/Resources/UI/Module/模板/StaticTexture.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs
- A ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/模板/DynamicTexture.meta
- A ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/模板/StaticTexture.meta

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  '.agents/ember-ai-skills.json'
  'AGENTS.md'
  'Assets/Editor/EmberDeployedTemplates.json'
  'Assets/Game/Documentation/base/DefaultUILibrary.md'
  'Assets/Game/UI/Editor/UIFoundation/DefaultUILibraryBuilder.cs'
  'Assets/Game/UI/Editor/UIFoundation/DynamicUIBuilder.cs'
  'Assets/Game/UI/Editor/UIFoundation/ExpandedUILibraryBuilder.cs'
  'Assets/Game/UI/Runtime/UIFoundation/Item.meta'
  'Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs'
  'Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta'
  'Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs'
  'Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta'
  'Assets/Game/UI/Runtime/UIFoundation/Page.meta'
  'Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs'
  'Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta'
  'Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs'
  'Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png.meta'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png'
  'Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png.meta'
  'Assets/GameResource/Resources/UI/Common/Textures.meta'
  'Assets/GameResource/Resources/UI/Common/Textures/DefaultLight.meta'
  'Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png'
  'Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipExamplePage.prefab'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipLeafItem.prefab'
  'CLAUDE.md'
  'Packages/manifest.json'
  'Packages/packages-lock.json'
  'ProjectSettings/EmberExtensions.json'
  'ProjectSettings/EmberProjectSkills/catalog.json'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/Documentation/base/DefaultUILibrary.md'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Editor/UIFoundation/DefaultUILibraryBuilder.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Editor/UIFoundation/DynamicUIBuilder.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Editor/UIFoundation/ExpandedUILibraryBuilder.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta'
)
git add -- @(
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/BuiPilot/Background.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Back.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Checkmark.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Chevron.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Close.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/EmptyState.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Help.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Lock.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Minus.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Plus.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Atlas/DefaultLight/Search.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures/DefaultLight.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/Textures/DefaultLight/Background.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/RowBackground.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Atlas/BuiPilot/Track.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipExamplePage.prefab'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/Prefabs/EUIOwnershipLeafItem.prefab'
  'ProjectSettings/EmberTemplateBaseline~/template.json'
  '.agents/skills/ember-ui-normalize/SKILL.md'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Item.meta'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Page.meta'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs'
  'Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png'
)
git add -- @(
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png.meta'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png'
  'Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png.meta'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png'
  'Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png.meta'
  'Assets/GameResource/Resources/UI/Module/模板/DynamicTexture.meta'
  'Assets/GameResource/Resources/UI/Module/模板/StaticTexture.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.Binding.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Item/EUIOwnershipLeafItem.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.Binding.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs'
  'ProjectSettings/EmberTemplateBaseline~/Assets/Game/UI/Runtime/Module/UIFoundation/Page/EUIOwnershipExamplePage.cs.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/BuiPilot/Background.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Back.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Background.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Checkmark.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Chevron.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Close.png.meta'
)
git add -- @(
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/EmptyState.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Help.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Lock.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Minus.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Plus.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Common/StaticTexture/DefaultLight/Search.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/RowBackground.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/UIFoundation/StaticTexture/BuiPilot/Track.png.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/模板/DynamicTexture.meta'
  'ProjectSettings/EmberTemplateBaseline~/Assets/GameResource/Resources/UI/Module/模板/StaticTexture.meta'
)
git diff --cached --stat
git commit -m 'chore(ember): 采用新框架并同步模板与基础 UI 规范'
```

## 02 性能调研与消费验证证据

- M .gitattributes
- A docs/design/planning/editor-performance-20261113/README.md
- A docs/design/planning/editor-performance-20261113/analyze-baseline.py
- A docs/design/planning/editor-performance-20261113/baseline-summary.json
- A docs/design/planning/editor-performance-20261113/capture-bounded.cs.txt
- A docs/design/planning/editor-performance-20261113/consumer-input-fingerprints.json
- A docs/design/planning/editor-performance-20261113/consumer-inputs-unchanged.json
- A docs/design/planning/editor-performance-20261113/editor-api-timing.json
- A docs/design/planning/editor-performance-20261113/final-console.json
- A docs/design/planning/editor-performance-20261113/final-state.json
- A docs/design/planning/editor-performance-20261113/framework-fix-prompt.md
- A docs/design/planning/editor-performance-20261113/framework-title-refresh-prompt.md
- A docs/design/planning/editor-performance-20261113/framework-workspace-status.txt
- A docs/design/planning/editor-performance-20261113/implementation.md
- A docs/design/planning/editor-performance-20261113/ordinary-closed-valid.json
- A docs/design/planning/editor-performance-20261113/ordinary-closed-valid.raw
- A docs/design/planning/editor-performance-20261113/ordinary-closed.json
- A docs/design/planning/editor-performance-20261113/ordinary-closed.raw
- A docs/design/planning/editor-performance-20261113/ordinary-open.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/README.md
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/baseline-summary.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/capture-bounded.cs.txt
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/capture-trial-open-editor-active.cs.txt
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/capture-trial-open-foreground.cs.txt
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/compare.py
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/comparison.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/compile-console.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/compile-loaded.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/compile-request.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/environment-before.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/final-console.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/final-state.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/functional-ordinary.cs.txt
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/functional-ordinary.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/loaded-before-compile.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/ordinary-closed.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/ordinary-open.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/protected-after.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/protected-before.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/slowest-frame-diagnostics.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/slowest-ordinary-frames.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/summary-before-foreground-retry.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-closed.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-open-background.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-open-game-unfocused.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-open.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-start.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-stop-request.json
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/workspace-after.txt
- A docs/design/planning/editor-performance-20261113/post-title-upgrade/workspace-before.txt
- A docs/design/planning/editor-performance-20261113/post-upgrade/EmberExtensions.before.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/README.md
- A docs/design/planning/editor-performance-20261113/post-upgrade/api-timing.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/baseline-summary.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/binding-preview.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/binding-saved.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/capture-bounded.cs.txt
- A docs/design/planning/editor-performance-20261113/post-upgrade/compare.py
- A docs/design/planning/editor-performance-20261113/post-upgrade/comparison.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/compile-console.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/compile-loaded.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/compile-request.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/ember-ai-skills.before.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/environment-before-play.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/final-console.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/final-state.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/functional-ordinary.cs.txt
- A docs/design/planning/editor-performance-20261113/post-upgrade/functional-ordinary.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/ordinary-closed.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/ordinary-open.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/protected-inputs-after.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/protected-inputs-before.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/skill-directories-after.txt
- A docs/design/planning/editor-performance-20261113/post-upgrade/skill-directories-before.txt
- A docs/design/planning/editor-performance-20261113/post-upgrade/slowest-frame-diagnostics.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/title-preexisting-check.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/title-refresh-hotspot.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-before-retry.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-closed.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-invalidation-request.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-invalidation-result.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-open.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-retry.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/trial-start.json
- A docs/design/planning/editor-performance-20261113/post-upgrade/workspace-after.txt
- A docs/design/planning/editor-performance-20261113/post-upgrade/workspace-before.txt
- A docs/design/planning/editor-performance-20261113/sampling-environment.json
- A docs/design/planning/editor-performance-20261113/trial-closed.json
- A docs/design/planning/editor-performance-20261113/trial-open.json
- A docs/design/planning/editor-performance-20261113/windward-workspace-status.txt

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  '.gitattributes'
  'docs/design/planning/editor-performance-20261113/README.md'
  'docs/design/planning/editor-performance-20261113/analyze-baseline.py'
  'docs/design/planning/editor-performance-20261113/baseline-summary.json'
  'docs/design/planning/editor-performance-20261113/capture-bounded.cs.txt'
  'docs/design/planning/editor-performance-20261113/consumer-input-fingerprints.json'
  'docs/design/planning/editor-performance-20261113/consumer-inputs-unchanged.json'
  'docs/design/planning/editor-performance-20261113/editor-api-timing.json'
  'docs/design/planning/editor-performance-20261113/final-console.json'
  'docs/design/planning/editor-performance-20261113/final-state.json'
  'docs/design/planning/editor-performance-20261113/framework-fix-prompt.md'
  'docs/design/planning/editor-performance-20261113/framework-title-refresh-prompt.md'
  'docs/design/planning/editor-performance-20261113/framework-workspace-status.txt'
  'docs/design/planning/editor-performance-20261113/implementation.md'
  'docs/design/planning/editor-performance-20261113/ordinary-closed-valid.json'
  'docs/design/planning/editor-performance-20261113/ordinary-closed-valid.raw'
  'docs/design/planning/editor-performance-20261113/ordinary-closed.json'
  'docs/design/planning/editor-performance-20261113/ordinary-closed.raw'
  'docs/design/planning/editor-performance-20261113/ordinary-open.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/README.md'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/baseline-summary.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/capture-bounded.cs.txt'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/capture-trial-open-editor-active.cs.txt'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/capture-trial-open-foreground.cs.txt'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/compare.py'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/comparison.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/compile-console.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/compile-loaded.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/compile-request.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/environment-before.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/final-console.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/final-state.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/functional-ordinary.cs.txt'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/functional-ordinary.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/loaded-before-compile.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/ordinary-closed.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/ordinary-open.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/protected-after.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/protected-before.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/slowest-frame-diagnostics.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/slowest-ordinary-frames.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/summary-before-foreground-retry.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-closed.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-open-background.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-open-game-unfocused.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-open.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-start.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/trial-stop-request.json'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/workspace-after.txt'
  'docs/design/planning/editor-performance-20261113/post-title-upgrade/workspace-before.txt'
  'docs/design/planning/editor-performance-20261113/post-upgrade/EmberExtensions.before.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/README.md'
  'docs/design/planning/editor-performance-20261113/post-upgrade/api-timing.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/baseline-summary.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/binding-preview.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/binding-saved.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/capture-bounded.cs.txt'
  'docs/design/planning/editor-performance-20261113/post-upgrade/compare.py'
  'docs/design/planning/editor-performance-20261113/post-upgrade/comparison.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/compile-console.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/compile-loaded.json'
)
git add -- @(
  'docs/design/planning/editor-performance-20261113/post-upgrade/compile-request.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/ember-ai-skills.before.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/environment-before-play.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/final-console.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/final-state.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/functional-ordinary.cs.txt'
  'docs/design/planning/editor-performance-20261113/post-upgrade/functional-ordinary.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/ordinary-closed.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/ordinary-open.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/protected-inputs-after.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/protected-inputs-before.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/skill-directories-after.txt'
  'docs/design/planning/editor-performance-20261113/post-upgrade/skill-directories-before.txt'
  'docs/design/planning/editor-performance-20261113/post-upgrade/slowest-frame-diagnostics.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/title-preexisting-check.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/title-refresh-hotspot.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-before-retry.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-closed.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-invalidation-request.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-invalidation-result.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-open.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-retry.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/trial-start.json'
  'docs/design/planning/editor-performance-20261113/post-upgrade/workspace-after.txt'
  'docs/design/planning/editor-performance-20261113/post-upgrade/workspace-before.txt'
  'docs/design/planning/editor-performance-20261113/sampling-environment.json'
  'docs/design/planning/editor-performance-20261113/trial-closed.json'
  'docs/design/planning/editor-performance-20261113/trial-open.json'
  'docs/design/planning/editor-performance-20261113/windward-workspace-status.txt'
)
git diff --cached --stat
git commit -m 'docs(perf): 保存编辑器性能诊断与升级验证证据'
```

## 03 方案设计技能

- M .agents/skills/ember-solution-design/SKILL.md
- M .agents/skills/ember-solution-design/agents/openai.yaml

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  '.agents/skills/ember-solution-design/SKILL.md'
  '.agents/skills/ember-solution-design/agents/openai.yaml'
)
git diff --cached --stat
git commit -m 'docs(skills): 补充分对话设计与实施交接规范'
```

## 04 资源长路径缩短

- M Assets/Game/Module/WindwardPlayer/Editor/WindwardArchivedMapInputs.cs
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-left.p5000_5000-A10000_10000.asset
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-left.p5000_5000-A10000_10000.asset.meta
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000-A10000_10000.asset
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000-A10000_10000.asset.meta
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000.asset
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000.asset.meta
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-background-29.interior-MushroomAdopt-A5000_7500-dark-forest-background-29.dark-forest-background-29.interior.p5000_5000-A0_2500.asset
- D Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-background-29.interior-MushroomAdopt-A5000_7500-dark-forest-background-29.dark-forest-background-29.interior.p5000_5000-A0_2500.asset.meta
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-inner-top-left-A10000_10000-545ea844.asset
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-inner-top-left-A10000_10000-545ea844.asset.meta
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-A10000_10000-47b5c940.asset
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-A10000_10000-47b5c940.asset.meta
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-p5000_5000-a46b30e9.asset
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-p5000_5000-a46b30e9.asset.meta
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-interior-A0_2500-f4a27f68.asset
- A Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-interior-A0_2500-f4a27f68.asset.meta
- A docs/implementation/resource-path-shortening-20261111/README.md
- A docs/implementation/resource-path-shortening-20261111/alias-validation.json
- A docs/implementation/resource-path-shortening-20261111/guid-references-before.json
- A docs/implementation/resource-path-shortening-20261111/historical-path-references.json
- A docs/implementation/resource-path-shortening-20261111/rename-map.json
- A docs/implementation/resource-path-shortening-20261111/static-verification.json
- A docs/implementation/resource-path-shortening-20261111/unity-after.json
- A docs/implementation/resource-path-shortening-20261111/unity-before.json

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Module/WindwardPlayer/Editor/WindwardArchivedMapInputs.cs'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-left.p5000_5000-A10000_10000.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-left.p5000_5000-A10000_10000.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000-A10000_10000.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000-A10000_10000.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-quiet-V0-MushroomAdopt-A5000_5000-JoinLegacy-MushroomAdopt-A5000_7500-forest1-29.forest1.generated.v5.inner-top-right.p5000_5000.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-background-29.interior-MushroomAdopt-A5000_7500-dark-forest-background-29.dark-forest-background-29.interior.p5000_5000-A0_2500.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-background-29.interior-MushroomAdopt-A5000_7500-dark-forest-background-29.dark-forest-background-29.interior.p5000_5000-A0_2500.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-inner-top-left-A10000_10000-545ea844.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-33-inner-top-left-A10000_10000-545ea844.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-A10000_10000-47b5c940.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-A10000_10000-47b5c940.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-p5000_5000-a46b30e9.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/MushroomForest/Auto-56-inner-top-right-p5000_5000-a46b30e9.asset.meta'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-interior-A0_2500-f4a27f68.asset'
  'Assets/GameResource/Windward/Terrain/Adopted/Batch20261107/StandOnMantis/Manual-dark-forest-interior-A0_2500-f4a27f68.asset.meta'
  'docs/implementation/resource-path-shortening-20261111/README.md'
  'docs/implementation/resource-path-shortening-20261111/alias-validation.json'
  'docs/implementation/resource-path-shortening-20261111/guid-references-before.json'
  'docs/implementation/resource-path-shortening-20261111/historical-path-references.json'
  'docs/implementation/resource-path-shortening-20261111/rename-map.json'
  'docs/implementation/resource-path-shortening-20261111/static-verification.json'
  'docs/implementation/resource-path-shortening-20261111/unity-after.json'
  'docs/implementation/resource-path-shortening-20261111/unity-before.json'
)
git diff --cached --stat
git commit -m 'fix(resources): 缩短地形资源路径并兼容历史引用'
```

## 05 透明安全墙闭环

- M Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity
- M Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity
- M Assets/Game/Module/Entity/EntityLedgeProbe2D.cs
- M Assets/Game/Module/Entity/EntitySensors2D.cs
- M Assets/Game/Module/Player/PlayerCombatDashMotion.cs
- M Assets/Game/Module/Player/PlayerDashMotion.cs
- M docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/mechanisms.json
- M docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json
- M docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/app.js
- M docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/core.mjs
- M docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/eyedropper.mjs
- M docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/layers.mjs
- A Assets/Game/Module/Entity/EntityWallSurface2D.cs
- A Assets/Game/Module/Entity/EntityWallSurface2D.cs.meta
- A Assets/Game/Module/Player/Tests/PlayerSafetyWallTests.cs
- A Assets/Game/Module/Player/Tests/PlayerSafetyWallTests.cs.meta
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAcceptance.cs
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAcceptance.cs.meta
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAuthoring.cs
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAuthoring.cs.meta
- A Assets/Game/Module/WindwardFlow/WindwardTransparentSafetyWall.cs
- A Assets/Game/Module/WindwardFlow/WindwardTransparentSafetyWall.cs.meta
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall.meta
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Frictionless.physicsMaterial2D
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Frictionless.physicsMaterial2D.meta
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Material.asset
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Material.asset.meta
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Size.asset
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Size.asset.meta
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Terrain.asset
- A Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Terrain.asset.meta
- A docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/safety-walls.mjs
- A docs/Tools/RoomTerrainLabMiaoda/tools/check-safety-walls.mjs
- A docs/Tools/RoomTerrainLabMiaoda/tools/safety-wall-preview.mjs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardTransparentSafetyWall.cs
- A docs/implementation/transparent-safety-wall-20261111/README.md
- A docs/implementation/transparent-safety-wall-20261111/adoption-preview.json
- A docs/implementation/transparent-safety-wall-20261111/adoption-saved.json
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA.asset
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA.asset.meta
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity.meta
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud.asset
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud.asset.meta
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity.meta
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Entity/EntityLedgeProbe2D.cs
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Entity/EntitySensors2D.cs
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Player/PlayerCombatDashMotion.cs
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Player/PlayerDashMotion.cs
- A docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProtectionBuilder.cs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/mechanisms.json
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/rooms.json
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/app.js
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/calibration.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/camera.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/canonical-art.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/chapter-exits.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/cloud-baseline.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/cloud-drafts.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/core.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/decorations.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/editing.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/eyedropper.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/fall-death.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest-decorations.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest29.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/hazards.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/layered-decorations.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/layers.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/mechanism-authoring.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/mechanisms.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/pickups.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/port-guides.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/protection-view.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/room-actions.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/saved-unity.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/shape.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/style.css
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-board.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-placement.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-policy.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-rules.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/unity-progress.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/workspace.mjs
- A docs/implementation/transparent-safety-wall-20261111/backup/docs/implementation/current-state.md
- A docs/implementation/transparent-safety-wall-20261111/backup/manifest.json
- A docs/implementation/transparent-safety-wall-20261111/baseline-format-preservation.json
- A docs/implementation/transparent-safety-wall-20261111/baseline-update.json
- A docs/implementation/transparent-safety-wall-20261111/browser-export-check.json
- A docs/implementation/transparent-safety-wall-20261111/browser-two-room-export.json
- A docs/implementation/transparent-safety-wall-20261111/design-candidate.json
- A docs/implementation/transparent-safety-wall-20261111/final-file-verification.json
- A docs/implementation/transparent-safety-wall-20261111/final-incidental-verification.json
- A docs/implementation/transparent-safety-wall-20261111/final-incremental-check.json
- A docs/implementation/transparent-safety-wall-20261111/final-unity-state.json
- A docs/implementation/transparent-safety-wall-20261111/implementation.md
- A docs/implementation/transparent-safety-wall-20261111/incidental-observed/Assets/GameResource/Resources/UI/Common/Fonts/DefaultLight/DefaultLightSans.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-observed/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/410e2504c5fcf9f43a3d390f5cacdbd9/NovelSerif SDF.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-observed/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/a32ba8ab7d4aa814e8b5f0a267b29b42/DingTalk-JinBuTi SDF.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-observed/ProjectSettings/EditorBuildSettings.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-observed/ProjectSettings/EditorSettings.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-original/Assets/GameResource/Resources/UI/Common/Fonts/DefaultLight/DefaultLightSans.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-original/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/410e2504c5fcf9f43a3d390f5cacdbd9/NovelSerif SDF.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-original/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/a32ba8ab7d4aa814e8b5f0a267b29b42/DingTalk-JinBuTi SDF.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-original/ProjectSettings/EditorBuildSettings.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-original/ProjectSettings/EditorSettings.asset
- A docs/implementation/transparent-safety-wall-20261111/incidental-restore.json
- A docs/implementation/transparent-safety-wall-20261111/input-MoveWithCloud-exit.json
- A docs/implementation/transparent-safety-wall-20261111/input-MoveWithCloud.json
- A docs/implementation/transparent-safety-wall-20261111/input-PrologueA-exit.json
- A docs/implementation/transparent-safety-wall-20261111/input-PrologueA.json
- A docs/implementation/transparent-safety-wall-20261111/negative-frame-export.json
- A docs/implementation/transparent-safety-wall-20261111/new-runtime-assets.json
- A docs/implementation/transparent-safety-wall-20261111/normal-wall-dash-tests.json
- A docs/implementation/transparent-safety-wall-20261111/physics-check.cs.txt
- A docs/implementation/transparent-safety-wall-20261111/physics-check.json
- A docs/implementation/transparent-safety-wall-20261111/protection-sync.json
- A docs/implementation/transparent-safety-wall-20261111/readonly-audit.json
- A docs/implementation/transparent-safety-wall-20261111/safety-wall-dash-test.json
- A docs/implementation/transparent-safety-wall-20261111/saved-reopen.json
- A docs/implementation/transparent-safety-wall-20261111/scene-original-content-comparison.json
- A docs/implementation/transparent-safety-wall-20261111/temporary-folder-metas/GameResource.meta
- A docs/implementation/transparent-safety-wall-20261111/temporary-folder-metas/Terrain.meta
- A docs/implementation/transparent-safety-wall-20261111/temporary-folder-metas/Windward.meta
- A docs/implementation/transparent-safety-wall-20261111/web-local.png

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity'
  'Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity'
  'Assets/Game/Module/Entity/EntityLedgeProbe2D.cs'
  'Assets/Game/Module/Entity/EntitySensors2D.cs'
  'Assets/Game/Module/Player/PlayerCombatDashMotion.cs'
  'Assets/Game/Module/Player/PlayerDashMotion.cs'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/mechanisms.json'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/app.js'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/core.mjs'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/eyedropper.mjs'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/layers.mjs'
  'Assets/Game/Module/Entity/EntityWallSurface2D.cs'
  'Assets/Game/Module/Entity/EntityWallSurface2D.cs.meta'
  'Assets/Game/Module/Player/Tests/PlayerSafetyWallTests.cs'
  'Assets/Game/Module/Player/Tests/PlayerSafetyWallTests.cs.meta'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAcceptance.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAcceptance.cs.meta'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAuthoring.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardSafetyWallAuthoring.cs.meta'
  'Assets/Game/Module/WindwardFlow/WindwardTransparentSafetyWall.cs'
  'Assets/Game/Module/WindwardFlow/WindwardTransparentSafetyWall.cs.meta'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall.meta'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Frictionless.physicsMaterial2D'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Frictionless.physicsMaterial2D.meta'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Material.asset'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Material.asset.meta'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Size.asset'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Size.asset.meta'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Terrain.asset'
  'Assets/GameResource/Windward/Terrain/TransparentSafetyWall/Terrain.asset.meta'
  'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/safety-walls.mjs'
  'docs/Tools/RoomTerrainLabMiaoda/tools/check-safety-walls.mjs'
  'docs/Tools/RoomTerrainLabMiaoda/tools/safety-wall-preview.mjs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardTransparentSafetyWall.cs'
  'docs/implementation/transparent-safety-wall-20261111/README.md'
  'docs/implementation/transparent-safety-wall-20261111/adoption-preview.json'
  'docs/implementation/transparent-safety-wall-20261111/adoption-saved.json'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA.asset'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA.asset.meta'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Prologue/PrologueA_Content.unity.meta'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud.asset'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud.asset.meta'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Levels/Windward/Summit/MoveWithCloud_Content.unity.meta'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Entity/EntityLedgeProbe2D.cs'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Entity/EntitySensors2D.cs'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Player/PlayerCombatDashMotion.cs'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/Player/PlayerDashMotion.cs'
  'docs/implementation/transparent-safety-wall-20261111/backup/Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProtectionBuilder.cs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/mechanisms.json'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/rooms.json'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/app.js'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/calibration.mjs'
)
git add -- @(
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/camera.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/canonical-art.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/chapter-exits.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/cloud-baseline.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/cloud-drafts.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/core.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/decorations.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/editing.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/eyedropper.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/fall-death.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest-decorations.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest29.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/hazards.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/layered-decorations.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/layers.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/mechanism-authoring.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/mechanisms.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/pickups.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/port-guides.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/protection-view.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/room-actions.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/saved-unity.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/shape.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/style.css'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-board.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-placement.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-policy.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/terrain-rules.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/unity-progress.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/workspace.mjs'
  'docs/implementation/transparent-safety-wall-20261111/backup/docs/implementation/current-state.md'
  'docs/implementation/transparent-safety-wall-20261111/backup/manifest.json'
  'docs/implementation/transparent-safety-wall-20261111/baseline-format-preservation.json'
  'docs/implementation/transparent-safety-wall-20261111/baseline-update.json'
  'docs/implementation/transparent-safety-wall-20261111/browser-export-check.json'
  'docs/implementation/transparent-safety-wall-20261111/browser-two-room-export.json'
  'docs/implementation/transparent-safety-wall-20261111/design-candidate.json'
  'docs/implementation/transparent-safety-wall-20261111/final-file-verification.json'
  'docs/implementation/transparent-safety-wall-20261111/final-incidental-verification.json'
)
git add -- @(
  'docs/implementation/transparent-safety-wall-20261111/final-incremental-check.json'
  'docs/implementation/transparent-safety-wall-20261111/final-unity-state.json'
  'docs/implementation/transparent-safety-wall-20261111/implementation.md'
  'docs/implementation/transparent-safety-wall-20261111/incidental-observed/Assets/GameResource/Resources/UI/Common/Fonts/DefaultLight/DefaultLightSans.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-observed/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/410e2504c5fcf9f43a3d390f5cacdbd9/NovelSerif SDF.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-observed/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/a32ba8ab7d4aa814e8b5f0a267b29b42/DingTalk-JinBuTi SDF.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-observed/ProjectSettings/EditorBuildSettings.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-observed/ProjectSettings/EditorSettings.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-original/Assets/GameResource/Resources/UI/Common/Fonts/DefaultLight/DefaultLightSans.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-original/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/410e2504c5fcf9f43a3d390f5cacdbd9/NovelSerif SDF.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-original/Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/a32ba8ab7d4aa814e8b5f0a267b29b42/DingTalk-JinBuTi SDF.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-original/ProjectSettings/EditorBuildSettings.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-original/ProjectSettings/EditorSettings.asset'
  'docs/implementation/transparent-safety-wall-20261111/incidental-restore.json'
  'docs/implementation/transparent-safety-wall-20261111/input-MoveWithCloud-exit.json'
  'docs/implementation/transparent-safety-wall-20261111/input-MoveWithCloud.json'
  'docs/implementation/transparent-safety-wall-20261111/input-PrologueA-exit.json'
  'docs/implementation/transparent-safety-wall-20261111/input-PrologueA.json'
  'docs/implementation/transparent-safety-wall-20261111/negative-frame-export.json'
  'docs/implementation/transparent-safety-wall-20261111/new-runtime-assets.json'
  'docs/implementation/transparent-safety-wall-20261111/normal-wall-dash-tests.json'
  'docs/implementation/transparent-safety-wall-20261111/physics-check.cs.txt'
  'docs/implementation/transparent-safety-wall-20261111/physics-check.json'
  'docs/implementation/transparent-safety-wall-20261111/protection-sync.json'
  'docs/implementation/transparent-safety-wall-20261111/readonly-audit.json'
  'docs/implementation/transparent-safety-wall-20261111/safety-wall-dash-test.json'
  'docs/implementation/transparent-safety-wall-20261111/saved-reopen.json'
  'docs/implementation/transparent-safety-wall-20261111/scene-original-content-comparison.json'
  'docs/implementation/transparent-safety-wall-20261111/temporary-folder-metas/GameResource.meta'
  'docs/implementation/transparent-safety-wall-20261111/temporary-folder-metas/Terrain.meta'
  'docs/implementation/transparent-safety-wall-20261111/temporary-folder-metas/Windward.meta'
  'docs/implementation/transparent-safety-wall-20261111/web-local.png'
)
git add -p -- 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProtectionBuilder.cs'
git diff --cached --stat
git commit -m 'feat(levels): 采用两房透明安全墙并隔离墙面动作'
```

## 06 蓝图定位与一跳加载

- M Assets/Game/Levels/Windward/Forest/Forest_Graph.asset
- M Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset
- M Assets/Game/Levels/Windward/Summit/Summit_Graph.asset
- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardPassabilityProbe.cs
- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomAuthoring.cs
- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.cs
- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs
- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomPlacement.cs
- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomPuzzleAssembly.cs
- M Assets/Game/Module/WindwardFlow/WindwardAuthoringBuildProbe.cs
- M Assets/Game/Module/WindwardFlow/WindwardCheckpoint.cs
- M Assets/Game/Module/WindwardFlow/WindwardEnding.cs
- M Assets/Game/Module/WindwardFlow/WindwardFlowModule.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomChapterParticipant.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomContent.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomDefinition.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomGraph.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomProtectionPiece.cs
- M Assets/Game/Module/WindwardFlow/WindwardRun.cs
- M Assets/Game/Module/WindwardFlow/WindwardRunCommands.cs
- M Assets/Game/Module/WindwardStickers/WindwardStickerPickup.cs
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Content.unity
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Content.unity.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room.asset
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room.asset.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room_568105584918880212_Catalog.asset
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room_568105584918880212_Catalog.asset.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Content.unity
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Content.unity.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Room.asset
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Room.asset.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Graph.asset
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Graph.asset.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Level.asset
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Level.asset.meta
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Trial.asset
- A Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Trial.asset.meta
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphEditor.cs
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphEditor.cs.meta
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomLayoutAcceptance.cs
- A Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomLayoutAcceptance.cs.meta
- A Assets/Game/Module/WindwardFlow/WindwardRoomContentPlacement.cs
- A Assets/Game/Module/WindwardFlow/WindwardRoomContentPlacement.cs.meta
- A Assets/Game/Module/WindwardFlow/WindwardRoomLayout.cs
- A Assets/Game/Module/WindwardFlow/WindwardRoomLayout.cs.meta
- A Assets/Game/Module/WindwardFlow/WindwardRoomSavePlacement.cs
- A Assets/Game/Module/WindwardFlow/WindwardRoomSavePlacement.cs.meta
- A docs/design/planning/blueprint-room-placement-20261113/README.md
- A docs/design/planning/blueprint-room-placement-20261113/audit_graphs.py
- A docs/design/planning/blueprint-room-placement-20261113/graph-audit.json
- A docs/implementation/blueprint-room-placement-20261113/README.md
- A docs/implementation/blueprint-room-placement-20261113/baseline-csharp.json
- A docs/implementation/blueprint-room-placement-20261113/baseline-git-status.txt
- A docs/implementation/blueprint-room-placement-20261113/baseline-sha256.json
- A docs/implementation/blueprint-room-placement-20261113/cancel-result.txt
- A docs/implementation/blueprint-room-placement-20261113/changed-baseline-files.json
- A docs/implementation/blueprint-room-placement-20261113/compile-evidence.json
- A docs/implementation/blueprint-room-placement-20261113/content-script-inventory.json
- A docs/implementation/blueprint-room-placement-20261113/coordinate-inventory.md
- A docs/implementation/blueprint-room-placement-20261113/editor-transactions.json
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/EmberExtensions.json
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/ember-ai-skills.json
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-add-font/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-add-font/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-add-font/references/font-wiring.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-commit-review/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-commit-review/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-doc-maintenance/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-doc-maintenance/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-doc-maintenance/scripts/audit_docs.py
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/assets/EmberEuiSkillAdapter.cs
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/references/artwork-workflow.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/references/editor-api.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-generate-doc/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-generate-doc/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-generate-doc/references/api-documentation.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-capture-style/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-capture-style/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-inspector/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-inspector/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-inspector/references/inspector-review.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-package-scan/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-package-scan/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-region-organizer/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-region-organizer/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-solution-design/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-solution-design/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/agents/openai.yaml
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/references/large-project-recovery.md
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/scripts/recovery_snapshot.py
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/scripts/test_recovery_snapshot.py
- A docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-ui-normalize/SKILL.md
- A docs/implementation/blueprint-room-placement-20261113/extension-rebind.json
- A docs/implementation/blueprint-room-placement-20261113/extension-skill-sync-files.json
- A docs/implementation/blueprint-room-placement-20261113/final-unity-state.json
- A docs/implementation/blueprint-room-placement-20261113/formal-adoption.json
- A docs/implementation/blueprint-room-placement-20261113/formal-frozen-entry.json
- A docs/implementation/blueprint-room-placement-20261113/formal-graph-backup/Forest_Graph.asset
- A docs/implementation/blueprint-room-placement-20261113/formal-graph-backup/Prologue_Graph.asset
- A docs/implementation/blueprint-room-placement-20261113/formal-graph-backup/Summit_Graph.asset
- A docs/implementation/blueprint-room-placement-20261113/freeze-sample.json
- A docs/implementation/blueprint-room-placement-20261113/host-crossing.json
- A docs/implementation/blueprint-room-placement-20261113/host-death-recovery.json
- A docs/implementation/blueprint-room-placement-20261113/host-sample-ready.json
- A docs/implementation/blueprint-room-placement-20261113/host-save-restore-attempt1.json
- A docs/implementation/blueprint-room-placement-20261113/host-save-restore.json
- A docs/implementation/blueprint-room-placement-20261113/legacy-spatial-codec.json
- A docs/implementation/blueprint-room-placement-20261113/manual-prologue-release-console.json
- A docs/implementation/blueprint-room-placement-20261113/manual-prologue-release.json
- A docs/implementation/blueprint-room-placement-20261113/manual-prologue-session.json
- A docs/implementation/blueprint-room-placement-20261113/nonzero-content-play-attempt1-incomplete.json
- A docs/implementation/blueprint-room-placement-20261113/nonzero-content-play.json
- A docs/implementation/blueprint-room-placement-20261113/overlapping-source-content-play.json
- A docs/implementation/blueprint-room-placement-20261113/save-codec-tests.json
- A docs/implementation/blueprint-room-placement-20261113/solver-tests.json
- A docs/implementation/blueprint-room-placement-20261113/source-backup/Editor/LevelAuthoring/WindwardRoomBoard.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/Editor/LevelAuthoring/WindwardRoomPuzzleAssembly.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardCheckpoint.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardEnding.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardFlowModule.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomChapterParticipant.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomContent.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomDefinition.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomGraph.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomProtectionBuilder.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomProtectionPiece.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomTrial.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRun.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRunCommands.cs
- A docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardStickerPickup.cs
- A docs/implementation/commit-review-fixes-20261114/README.md
- A docs/implementation/commit-review-fixes-20261114/compile-and-guards.json
- A docs/implementation/commit-review-fixes-20261114/entry-mapping-validation.cs.txt
- A docs/implementation/commit-review-fixes-20261114/entry-mapping-validation.json
- A docs/implementation/commit-review-fixes-20261114/final-console.json
- A docs/implementation/commit-review-fixes-20261114/final-editor-state.json
- A docs/implementation/commit-review-fixes-20261114/final-git-status.json
- A docs/implementation/commit-review-fixes-20261114/final-unity-state.json
- A docs/implementation/commit-review-fixes-20261114/lfs-validation.json
- A docs/implementation/commit-review-fixes-20261114/protected-after.json
- A docs/implementation/commit-review-fixes-20261114/protected-before.json
- A docs/implementation/commit-review-fixes-20261114/protected-current.json
- A docs/implementation/commit-review-fixes-20261114/review-groups.json
- A docs/implementation/commit-review-fixes-20261114/review-groups.md
- A docs/implementation/commit-review-fixes-20261114/runtime-entry-save.cs.txt
- A docs/implementation/commit-review-fixes-20261114/runtime-entry-save.json
- A docs/implementation/commit-review-fixes-20261114/skill-preview.json
- A docs/implementation/commit-review-fixes-20261114/skill-sync-progress.json
- A docs/implementation/commit-review-fixes-20261114/skill-sync.json

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Levels/Windward/Forest/Forest_Graph.asset'
  'Assets/Game/Levels/Windward/Prologue/Prologue_Graph.asset'
  'Assets/Game/Levels/Windward/Summit/Summit_Graph.asset'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardPassabilityProbe.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomAuthoring.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomPlacement.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomPuzzleAssembly.cs'
  'Assets/Game/Module/WindwardFlow/WindwardAuthoringBuildProbe.cs'
  'Assets/Game/Module/WindwardFlow/WindwardCheckpoint.cs'
  'Assets/Game/Module/WindwardFlow/WindwardEnding.cs'
  'Assets/Game/Module/WindwardFlow/WindwardFlowModule.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomChapterParticipant.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomContent.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomDefinition.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomGraph.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomProtectionPiece.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRun.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRunCommands.cs'
  'Assets/Game/Module/WindwardStickers/WindwardStickerPickup.cs'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Content.unity'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Content.unity.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room.asset'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room.asset.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room_568105584918880212_Catalog.asset'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/BrokenRoad_Room_568105584918880212_Catalog.asset.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Content.unity'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Content.unity.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Room.asset'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/FirstStep_Room.asset.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Graph.asset'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Graph.asset.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Level.asset'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Level.asset.meta'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Trial.asset'
  'Assets/Game/Development/Windward/Reviews/BlueprintPlacement/Sample_Trial.asset.meta'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphEditor.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphEditor.cs.meta'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomLayoutAcceptance.cs'
  'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomLayoutAcceptance.cs.meta'
  'Assets/Game/Module/WindwardFlow/WindwardRoomContentPlacement.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomContentPlacement.cs.meta'
  'Assets/Game/Module/WindwardFlow/WindwardRoomLayout.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomLayout.cs.meta'
  'Assets/Game/Module/WindwardFlow/WindwardRoomSavePlacement.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomSavePlacement.cs.meta'
  'docs/design/planning/blueprint-room-placement-20261113/README.md'
  'docs/design/planning/blueprint-room-placement-20261113/audit_graphs.py'
  'docs/design/planning/blueprint-room-placement-20261113/graph-audit.json'
  'docs/implementation/blueprint-room-placement-20261113/README.md'
  'docs/implementation/blueprint-room-placement-20261113/baseline-csharp.json'
  'docs/implementation/blueprint-room-placement-20261113/baseline-git-status.txt'
  'docs/implementation/blueprint-room-placement-20261113/baseline-sha256.json'
  'docs/implementation/blueprint-room-placement-20261113/cancel-result.txt'
  'docs/implementation/blueprint-room-placement-20261113/changed-baseline-files.json'
  'docs/implementation/blueprint-room-placement-20261113/compile-evidence.json'
  'docs/implementation/blueprint-room-placement-20261113/content-script-inventory.json'
  'docs/implementation/blueprint-room-placement-20261113/coordinate-inventory.md'
  'docs/implementation/blueprint-room-placement-20261113/editor-transactions.json'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/EmberExtensions.json'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/ember-ai-skills.json'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-add-font/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-add-font/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-add-font/references/font-wiring.md'
)
git add -- @(
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-commit-review/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-commit-review/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-doc-maintenance/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-doc-maintenance/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-doc-maintenance/scripts/audit_docs.py'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/assets/EmberEuiSkillAdapter.cs'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/references/artwork-workflow.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-eui-build/references/editor-api.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-generate-doc/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-generate-doc/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-generate-doc/references/api-documentation.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-capture-style/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-capture-style/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-inspector/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-inspector/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-odin-inspector/references/inspector-review.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-package-scan/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-package-scan/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-region-organizer/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-region-organizer/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-solution-design/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-solution-design/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/agents/openai.yaml'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/references/large-project-recovery.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/scripts/recovery_snapshot.py'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-template-conflict-recovery/scripts/test_recovery_snapshot.py'
  'docs/implementation/blueprint-room-placement-20261113/extension-backup/agents/skills/ember-ui-normalize/SKILL.md'
  'docs/implementation/blueprint-room-placement-20261113/extension-rebind.json'
  'docs/implementation/blueprint-room-placement-20261113/extension-skill-sync-files.json'
  'docs/implementation/blueprint-room-placement-20261113/final-unity-state.json'
  'docs/implementation/blueprint-room-placement-20261113/formal-adoption.json'
  'docs/implementation/blueprint-room-placement-20261113/formal-frozen-entry.json'
  'docs/implementation/blueprint-room-placement-20261113/formal-graph-backup/Forest_Graph.asset'
  'docs/implementation/blueprint-room-placement-20261113/formal-graph-backup/Prologue_Graph.asset'
  'docs/implementation/blueprint-room-placement-20261113/formal-graph-backup/Summit_Graph.asset'
  'docs/implementation/blueprint-room-placement-20261113/freeze-sample.json'
  'docs/implementation/blueprint-room-placement-20261113/host-crossing.json'
  'docs/implementation/blueprint-room-placement-20261113/host-death-recovery.json'
  'docs/implementation/blueprint-room-placement-20261113/host-sample-ready.json'
  'docs/implementation/blueprint-room-placement-20261113/host-save-restore-attempt1.json'
  'docs/implementation/blueprint-room-placement-20261113/host-save-restore.json'
  'docs/implementation/blueprint-room-placement-20261113/legacy-spatial-codec.json'
  'docs/implementation/blueprint-room-placement-20261113/manual-prologue-release-console.json'
)
git add -- @(
  'docs/implementation/blueprint-room-placement-20261113/manual-prologue-release.json'
  'docs/implementation/blueprint-room-placement-20261113/manual-prologue-session.json'
  'docs/implementation/blueprint-room-placement-20261113/nonzero-content-play-attempt1-incomplete.json'
  'docs/implementation/blueprint-room-placement-20261113/nonzero-content-play.json'
  'docs/implementation/blueprint-room-placement-20261113/overlapping-source-content-play.json'
  'docs/implementation/blueprint-room-placement-20261113/save-codec-tests.json'
  'docs/implementation/blueprint-room-placement-20261113/solver-tests.json'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/Editor/LevelAuthoring/WindwardRoomBoard.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/Editor/LevelAuthoring/WindwardRoomPuzzleAssembly.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardCheckpoint.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardEnding.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardFlowModule.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomChapterParticipant.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomContent.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomDefinition.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomGraph.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomProtectionBuilder.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomProtectionPiece.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRoomTrial.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRun.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardRunCommands.cs'
  'docs/implementation/blueprint-room-placement-20261113/source-backup/WindwardStickerPickup.cs'
  'docs/implementation/commit-review-fixes-20261114/README.md'
  'docs/implementation/commit-review-fixes-20261114/compile-and-guards.json'
  'docs/implementation/commit-review-fixes-20261114/entry-mapping-validation.cs.txt'
  'docs/implementation/commit-review-fixes-20261114/entry-mapping-validation.json'
  'docs/implementation/commit-review-fixes-20261114/final-console.json'
  'docs/implementation/commit-review-fixes-20261114/final-editor-state.json'
  'docs/implementation/commit-review-fixes-20261114/final-git-status.json'
  'docs/implementation/commit-review-fixes-20261114/final-unity-state.json'
  'docs/implementation/commit-review-fixes-20261114/lfs-validation.json'
  'docs/implementation/commit-review-fixes-20261114/protected-after.json'
  'docs/implementation/commit-review-fixes-20261114/protected-before.json'
  'docs/implementation/commit-review-fixes-20261114/protected-current.json'
  'docs/implementation/commit-review-fixes-20261114/review-groups.json'
  'docs/implementation/commit-review-fixes-20261114/review-groups.md'
  'docs/implementation/commit-review-fixes-20261114/runtime-entry-save.cs.txt'
  'docs/implementation/commit-review-fixes-20261114/runtime-entry-save.json'
  'docs/implementation/commit-review-fixes-20261114/skill-preview.json'
  'docs/implementation/commit-review-fixes-20261114/skill-sync-progress.json'
  'docs/implementation/commit-review-fixes-20261114/skill-sync.json'
)
git add -p -- 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProtectionBuilder.cs'
git add -p -- 'Assets/Game/Module/WindwardFlow/WindwardRoomTrial.cs'
git diff --cached --stat
git commit -m 'feat(levels): 按蓝图冻结房间布局并映射检查点存档'
```

## 07 全能力临时试玩

- M Assets/Game/Module/WindwardFlow/WindwardLevel.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomAbilityRoute.cs
- M Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset
- A Assets/Game/Module/WindwardFlow/WindwardPlaytestAbilities.cs
- A Assets/Game/Module/WindwardFlow/WindwardPlaytestAbilities.cs.meta
- A docs/implementation/trial33-all-abilities-20261113/README.md
- A docs/implementation/trial33-all-abilities-20261113/build-result.json
- A docs/implementation/trial33-all-abilities-20261113/build-scenes.json
- A docs/implementation/trial33-all-abilities-20261113/config-verification.json
- A docs/implementation/trial33-all-abilities-20261113/package-manifest.json
- A docs/implementation/trial33-all-abilities-20261113/prologue-b-runtime.json
- A docs/implementation/trial33-all-abilities-20261113/source-hashes.json

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Module/WindwardFlow/WindwardLevel.cs'
  'Assets/Game/Module/WindwardFlow/WindwardRoomAbilityRoute.cs'
  'Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset'
  'Assets/Game/Module/WindwardFlow/WindwardPlaytestAbilities.cs'
  'Assets/Game/Module/WindwardFlow/WindwardPlaytestAbilities.cs.meta'
  'docs/implementation/trial33-all-abilities-20261113/README.md'
  'docs/implementation/trial33-all-abilities-20261113/build-result.json'
  'docs/implementation/trial33-all-abilities-20261113/build-scenes.json'
  'docs/implementation/trial33-all-abilities-20261113/config-verification.json'
  'docs/implementation/trial33-all-abilities-20261113/package-manifest.json'
  'docs/implementation/trial33-all-abilities-20261113/prologue-b-runtime.json'
  'docs/implementation/trial33-all-abilities-20261113/source-hashes.json'
)
git add -p -- 'Assets/Game/Module/WindwardFlow/WindwardRoomTrial.cs'
git diff --cached --stat
git commit -m 'feat(playtest): 开放已装配能力并禁用二段跳'
```

## 08 三章后处理与增强泛光

- M Assets/Game/Levels/Windward/Forest/ForestHost.unity
- M Assets/Game/Levels/Windward/Prologue/PrologueHost.unity
- M Assets/Game/Levels/Windward/Summit/SummitHost.unity
- A Assets/Game/Module/WindwardFlow/Editor/WindwardPostProcessingSetup.cs
- A Assets/Game/Module/WindwardFlow/Editor/WindwardPostProcessingSetup.cs.meta
- A Assets/Game/Module/WindwardFlow/WindwardPostProcessingParticipant.cs
- A Assets/Game/Module/WindwardFlow/WindwardPostProcessingParticipant.cs.meta
- A Assets/Game/Module/WindwardFlow/WindwardPostProcessingValidation.cs
- A Assets/Game/Module/WindwardFlow/WindwardPostProcessingValidation.cs.meta
- A Assets/GameResource/Windward/Rendering.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing/ForestPostProcess.asset
- A Assets/GameResource/Windward/Rendering/PostProcessing/ForestPostProcess.asset.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing/ProloguePostProcess.asset
- A Assets/GameResource/Windward/Rendering/PostProcessing/ProloguePostProcess.asset.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing/SummitPostProcess.asset
- A Assets/GameResource/Windward/Rendering/PostProcessing/SummitPostProcess.asset.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing/Textures.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt7.png
- A Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt7.png.meta
- A Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt8.png
- A Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt8.png.meta
- A docs/design/planning/post-processing-replication-20261114/README.md
- A docs/design/planning/post-processing-replication-20261114/collect-evidence.py
- A docs/design/planning/post-processing-replication-20261114/evidence.json
- A docs/implementation/post-processing-replication-20261114/README.md
- A docs/implementation/post-processing-replication-20261114/asset-audit.json
- A docs/implementation/post-processing-replication-20261114/audit-result.py
- A docs/implementation/post-processing-replication-20261114/calibration-v2/README.md
- A docs/implementation/post-processing-replication-20261114/calibration-v2/applied-values.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/asset-delta.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/backup/ForestPostProcess.asset.txt
- A docs/implementation/post-processing-replication-20261114/calibration-v2/backup/ProloguePostProcess.asset.txt
- A docs/implementation/post-processing-replication-20261114/calibration-v2/backup/SummitPostProcess.asset.txt
- A docs/implementation/post-processing-replication-20261114/calibration-v2/before-hashes.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/before-state.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/closeout-state.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/compile.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/final-compile.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/final-protection-check.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/final-state.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/protection-check.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/forest-bloom-off-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/forest-enhanced-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/preview.jpg
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/prologue-bloom-off-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/prologue-capture.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/prologue-enhanced-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/report.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-bloom-off-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-capture.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-enhanced-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-off-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-on-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-bloom-off-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-capture.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-enhanced-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-off-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-on-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/report.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-bloom-off-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-capture.json
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-enhanced-background-on.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-off-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-on-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/three-chapters-preview.jpg
- A docs/implementation/post-processing-replication-20261114/check-and-copy-sources.py
- A docs/implementation/post-processing-replication-20261114/delivered-file-hashes.json
- A docs/implementation/post-processing-replication-20261114/end-git-status.txt
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/README.md
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/attachment-comparison.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/bloom-only-comparison.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/final-diagnostic-state.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/forest-bloom-baseline.png
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/forest-bloom-diagnostic.png
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/forest-bloom-off.png
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/preserved-forest-state.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-background-off.png
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-bloom-baseline.png
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-bloom-candidate.png
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-camera.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-edge-collision.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-entry.json
- A docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-observed.png
- A docs/implementation/post-processing-replication-20261114/final-compile.json
- A docs/implementation/post-processing-replication-20261114/forest-110717/forest-off-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/forest-110717/forest-on-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/forest-110717/report.json
- A docs/implementation/post-processing-replication-20261114/forest-111023/forest-death-covered.png
- A docs/implementation/post-processing-replication-20261114/forest-111023/forest-off-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/forest-111023/forest-on-ui-swatches.png
- A docs/implementation/post-processing-replication-20261114/forest-111023/forest-pause.png
- A docs/implementation/post-processing-replication-20261114/forest-111023/forest-recovered.png
- A docs/implementation/post-processing-replication-20261114/forest-111023/report.json
- A docs/implementation/post-processing-replication-20261114/manual-forest-rest.png
- A docs/implementation/post-processing-replication-20261114/manual-handoff.json
- A docs/implementation/post-processing-replication-20261114/manual-preflight.json
- A docs/implementation/post-processing-replication-20261114/settled-entry-save.json
- A docs/implementation/post-processing-replication-20261114/source-recheck.json
- A docs/implementation/post-processing-replication-20261114/start-git-status.txt
- A docs/implementation/post-processing-replication-20261114/texture-copy.json
- A docs/implementation/post-processing-replication-20261114/three-112211/forest-baseline.png
- A docs/implementation/post-processing-replication-20261114/three-112211/menu-restored.png
- A docs/implementation/post-processing-replication-20261114/three-112211/prologue-baseline.png
- A docs/implementation/post-processing-replication-20261114/three-112211/report.json
- A docs/implementation/post-processing-replication-20261114/three-112211/summit-baseline.png
- A docs/implementation/post-processing-replication-20261114/three-113300/forest-baseline.png
- A docs/implementation/post-processing-replication-20261114/three-113300/menu-restored.png
- A docs/implementation/post-processing-replication-20261114/three-113300/prologue-baseline.png
- A docs/implementation/post-processing-replication-20261114/three-113300/report.json
- A docs/implementation/post-processing-replication-20261114/three-113300/summit-baseline.png
- A docs/implementation/post-processing-replication-20261114/ui-111430/forest-flag-off.png
- A docs/implementation/post-processing-replication-20261114/ui-111430/forest-flag-on.png
- A docs/implementation/post-processing-replication-20261114/ui-111430/report.json
- A docs/implementation/post-processing-replication-20261114/ui-111848/flag-interior-comparison.json
- A docs/implementation/post-processing-replication-20261114/ui-111848/forest-baseline-max6.png
- A docs/implementation/post-processing-replication-20261114/ui-111848/forest-candidate-max7.png
- A docs/implementation/post-processing-replication-20261114/ui-111848/forest-flag-off.png
- A docs/implementation/post-processing-replication-20261114/ui-111848/forest-flag-on.png
- A docs/implementation/post-processing-replication-20261114/ui-111848/forest-settings-paused.png
- A docs/implementation/post-processing-replication-20261114/ui-111848/image-comparison.json
- A docs/implementation/post-processing-replication-20261114/ui-111848/menu-restored.png
- A docs/implementation/post-processing-replication-20261114/ui-111848/report.json

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Levels/Windward/Forest/ForestHost.unity'
  'Assets/Game/Levels/Windward/Prologue/PrologueHost.unity'
  'Assets/Game/Levels/Windward/Summit/SummitHost.unity'
  'Assets/Game/Module/WindwardFlow/Editor/WindwardPostProcessingSetup.cs'
  'Assets/Game/Module/WindwardFlow/Editor/WindwardPostProcessingSetup.cs.meta'
  'Assets/Game/Module/WindwardFlow/WindwardPostProcessingParticipant.cs'
  'Assets/Game/Module/WindwardFlow/WindwardPostProcessingParticipant.cs.meta'
  'Assets/Game/Module/WindwardFlow/WindwardPostProcessingValidation.cs'
  'Assets/Game/Module/WindwardFlow/WindwardPostProcessingValidation.cs.meta'
  'Assets/GameResource/Windward/Rendering.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing/ForestPostProcess.asset'
  'Assets/GameResource/Windward/Rendering/PostProcessing/ForestPostProcess.asset.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing/ProloguePostProcess.asset'
  'Assets/GameResource/Windward/Rendering/PostProcessing/ProloguePostProcess.asset.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing/SummitPostProcess.asset'
  'Assets/GameResource/Windward/Rendering/PostProcessing/SummitPostProcess.asset.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing/Textures.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt7.png'
  'Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt7.png.meta'
  'Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt8.png'
  'Assets/GameResource/Windward/Rendering/PostProcessing/Textures/lensDirt8.png.meta'
  'docs/design/planning/post-processing-replication-20261114/README.md'
  'docs/design/planning/post-processing-replication-20261114/collect-evidence.py'
  'docs/design/planning/post-processing-replication-20261114/evidence.json'
  'docs/implementation/post-processing-replication-20261114/README.md'
  'docs/implementation/post-processing-replication-20261114/asset-audit.json'
  'docs/implementation/post-processing-replication-20261114/audit-result.py'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/README.md'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/applied-values.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/asset-delta.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/backup/ForestPostProcess.asset.txt'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/backup/ProloguePostProcess.asset.txt'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/backup/SummitPostProcess.asset.txt'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/before-hashes.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/before-state.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/closeout-state.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/compile.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/final-compile.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/final-protection-check.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/final-state.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/protection-check.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/forest-bloom-off-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/forest-enhanced-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/preview.jpg'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/prologue-bloom-off-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/prologue-capture.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/prologue-enhanced-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120142/report.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-bloom-off-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-capture.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-enhanced-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-off-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/forest-on-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-bloom-off-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-capture.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-enhanced-background-on.png'
)
git add -- @(
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-off-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/prologue-on-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/report.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-bloom-off-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-capture.json'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-enhanced-background-on.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-off-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/summit-on-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/calibration-v2/run-120653/three-chapters-preview.jpg'
  'docs/implementation/post-processing-replication-20261114/check-and-copy-sources.py'
  'docs/implementation/post-processing-replication-20261114/delivered-file-hashes.json'
  'docs/implementation/post-processing-replication-20261114/end-git-status.txt'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/README.md'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/attachment-comparison.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/bloom-only-comparison.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/final-diagnostic-state.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/forest-bloom-baseline.png'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/forest-bloom-diagnostic.png'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/forest-bloom-off.png'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/preserved-forest-state.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-background-off.png'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-bloom-baseline.png'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-bloom-candidate.png'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-camera.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-edge-collision.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-entry.json'
  'docs/implementation/post-processing-replication-20261114/feedback-20261114/summit-observed.png'
  'docs/implementation/post-processing-replication-20261114/final-compile.json'
  'docs/implementation/post-processing-replication-20261114/forest-110717/forest-off-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/forest-110717/forest-on-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/forest-110717/report.json'
  'docs/implementation/post-processing-replication-20261114/forest-111023/forest-death-covered.png'
  'docs/implementation/post-processing-replication-20261114/forest-111023/forest-off-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/forest-111023/forest-on-ui-swatches.png'
  'docs/implementation/post-processing-replication-20261114/forest-111023/forest-pause.png'
  'docs/implementation/post-processing-replication-20261114/forest-111023/forest-recovered.png'
  'docs/implementation/post-processing-replication-20261114/forest-111023/report.json'
  'docs/implementation/post-processing-replication-20261114/manual-forest-rest.png'
  'docs/implementation/post-processing-replication-20261114/manual-handoff.json'
  'docs/implementation/post-processing-replication-20261114/manual-preflight.json'
  'docs/implementation/post-processing-replication-20261114/settled-entry-save.json'
  'docs/implementation/post-processing-replication-20261114/source-recheck.json'
  'docs/implementation/post-processing-replication-20261114/start-git-status.txt'
  'docs/implementation/post-processing-replication-20261114/texture-copy.json'
  'docs/implementation/post-processing-replication-20261114/three-112211/forest-baseline.png'
  'docs/implementation/post-processing-replication-20261114/three-112211/menu-restored.png'
  'docs/implementation/post-processing-replication-20261114/three-112211/prologue-baseline.png'
  'docs/implementation/post-processing-replication-20261114/three-112211/report.json'
  'docs/implementation/post-processing-replication-20261114/three-112211/summit-baseline.png'
  'docs/implementation/post-processing-replication-20261114/three-113300/forest-baseline.png'
  'docs/implementation/post-processing-replication-20261114/three-113300/menu-restored.png'
  'docs/implementation/post-processing-replication-20261114/three-113300/prologue-baseline.png'
  'docs/implementation/post-processing-replication-20261114/three-113300/report.json'
  'docs/implementation/post-processing-replication-20261114/three-113300/summit-baseline.png'
)
git add -- @(
  'docs/implementation/post-processing-replication-20261114/ui-111430/forest-flag-off.png'
  'docs/implementation/post-processing-replication-20261114/ui-111430/forest-flag-on.png'
  'docs/implementation/post-processing-replication-20261114/ui-111430/report.json'
  'docs/implementation/post-processing-replication-20261114/ui-111848/flag-interior-comparison.json'
  'docs/implementation/post-processing-replication-20261114/ui-111848/forest-baseline-max6.png'
  'docs/implementation/post-processing-replication-20261114/ui-111848/forest-candidate-max7.png'
  'docs/implementation/post-processing-replication-20261114/ui-111848/forest-flag-off.png'
  'docs/implementation/post-processing-replication-20261114/ui-111848/forest-flag-on.png'
  'docs/implementation/post-processing-replication-20261114/ui-111848/forest-settings-paused.png'
  'docs/implementation/post-processing-replication-20261114/ui-111848/image-comparison.json'
  'docs/implementation/post-processing-replication-20261114/ui-111848/menu-restored.png'
  'docs/implementation/post-processing-replication-20261114/ui-111848/report.json'
)
git diff --cached --stat
git commit -m 'feat(rendering): 接入三章后处理与增强泛光配置'
```

## 09 贴纸图片分类迁移

- M Assets/Game/Module/WindwardStickers/Editor/WindwardFlagEditorSetup.cs
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-little.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-little.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/Flag-big.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/Flag-big.png.meta
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/back.png
- D Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/back.png.meta
- M Migration/Mountain/s5-flag-editor-plan.json
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-little.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-little.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/Flag-big.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/Flag-big.png.meta
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/back.png
- A Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/back.png.meta
- A docs/implementation/ui-image-classification-20261113/README.md
- A docs/implementation/ui-image-classification-20261113/moves.csv

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Module/WindwardStickers/Editor/WindwardFlagEditorSetup.cs'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/0-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/1-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/10-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/11-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/12-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/13-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/3-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/4-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/5-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/6-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/7-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/8-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/9-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/Flag-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/Flag-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/back.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/Atlas/back.png.meta'
  'Migration/Mountain/s5-flag-editor-plan.json'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/0-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-big.png.meta'
)
git add -- @(
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/1-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/10-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/11-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/12-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/13-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/3-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/4-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/5-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/6-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/7-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/8-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-little.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/DynamicTexture/9-little.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/Flag-big.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/Flag-big.png.meta'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/back.png'
  'Assets/GameResource/Resources/UI/Module/WindwardStickers/StaticTexture/back.png.meta'
  'docs/implementation/ui-image-classification-20261113/README.md'
  'docs/implementation/ui-image-classification-20261113/moves.csv'
)
git diff --cached --stat
git commit -m 'refactor(ui): 按用途迁移贴纸与旗面图片'
```

## 10 Windows 试玩构建证据与引导场景

- A Assets/Game/Development/Windward/Builds.meta
- A Assets/Game/Development/Windward/Builds/Trial20261113.meta
- A Assets/Game/Development/Windward/Builds/Trial20261113/FrameworkScene.unity
- A Assets/Game/Development/Windward/Builds/Trial20261113/FrameworkScene.unity.meta
- A docs/implementation/trial33-fullscreen-20261114/README.md
- A docs/implementation/trial33-fullscreen-20261114/build-result.json
- A docs/implementation/trial33-fullscreen-20261114/build-scenes.json
- A docs/implementation/trial33-fullscreen-20261114/compile-and-settings.json
- A docs/implementation/trial33-fullscreen-20261114/desktop-copy.json
- A docs/implementation/trial33-fullscreen-20261114/package-manifest.json
- A docs/implementation/trial33-fullscreen-20261114/smoke-capture-failed.json
- A docs/implementation/trial33-fullscreen-20261114/smoke-menu.json
- A docs/implementation/trial33-fullscreen-20261114/smoke-prologue.json
- A docs/implementation/trial33-fullscreen-20261114/smoke-result.json
- A docs/implementation/trial33-fullscreen-20261114/source-hashes.json
- A docs/implementation/trial33-fullscreen-20261114/source-protection-after-build.json

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'Assets/Game/Development/Windward/Builds.meta'
  'Assets/Game/Development/Windward/Builds/Trial20261113.meta'
  'Assets/Game/Development/Windward/Builds/Trial20261113/FrameworkScene.unity'
  'Assets/Game/Development/Windward/Builds/Trial20261113/FrameworkScene.unity.meta'
  'docs/implementation/trial33-fullscreen-20261114/README.md'
  'docs/implementation/trial33-fullscreen-20261114/build-result.json'
  'docs/implementation/trial33-fullscreen-20261114/build-scenes.json'
  'docs/implementation/trial33-fullscreen-20261114/compile-and-settings.json'
  'docs/implementation/trial33-fullscreen-20261114/desktop-copy.json'
  'docs/implementation/trial33-fullscreen-20261114/package-manifest.json'
  'docs/implementation/trial33-fullscreen-20261114/smoke-capture-failed.json'
  'docs/implementation/trial33-fullscreen-20261114/smoke-menu.json'
  'docs/implementation/trial33-fullscreen-20261114/smoke-prologue.json'
  'docs/implementation/trial33-fullscreen-20261114/smoke-result.json'
  'docs/implementation/trial33-fullscreen-20261114/source-hashes.json'
  'docs/implementation/trial33-fullscreen-20261114/source-protection-after-build.json'
)
git diff --cached --stat
git commit -m 'build(playtest): 保存全屏试玩引导与构建交付证据'
```

## 11 当前状态与实施导航

- M docs/implementation/README.md
- M docs/implementation/current-state.md
- M docs/implementation/stage-history-and-open-items.md

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward'
git add -- @(
  'docs/implementation/README.md'
  'docs/implementation/current-state.md'
  'docs/implementation/stage-history-and-open-items.md'
)
git diff --cached --stat
git commit -m 'docs(project): 更新实施索引及功能收束状态'
```

## 12 需要按差异块拆分的共享源码

- M Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomProtectionBuilder.cs
- M Assets/Game/Module/WindwardFlow/WindwardRoomTrial.cs

不提供整文件暂存命令；按上文拆分或保持排除。

## 13 保留不动且排除暂存的字体缓存与场景/项目设置

- M Assets/Game/Scenes/FrameworkScene.unity
- M Assets/GameResource/Resources/UI/Common/Fonts/DefaultLight/DefaultLightSans.asset
- M Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/410e2504c5fcf9f43a3d390f5cacdbd9/NovelSerif SDF.asset
- M Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/a32ba8ab7d4aa814e8b5f0a267b29b42/DingTalk-JinBuTi SDF.asset
- M ProjectSettings/EditorBuildSettings.asset
- M ProjectSettings/ProjectSettings.asset

不提供整文件暂存命令；按上文拆分或保持排除。

## 14 应排除的 Python 缓存

- A docs/design/planning/blueprint-room-placement-20261113/__pycache__/audit_graphs.cpython-314.pyc

不提供整文件暂存命令；按上文拆分或保持排除。

## 嵌套妙搭仓库的独立命令建议

功能 3 新增 / 6 修改 / 0 删除；启动器另为 1 新增。只建议本地提交，不包含推送或 release。

```powershell
Set-Location -LiteralPath 'C:/Users/wuyu/My/Windward/docs/Tools/RoomTerrainLabMiaoda'
git add -- @(
  'client/src/pages/terrain-studio/data/mechanisms.json'
  'client/src/pages/terrain-studio/data/unity-baseline.json'
  'client/src/pages/terrain-studio/legacy/app.js'
  'client/src/pages/terrain-studio/legacy/core.mjs'
  'client/src/pages/terrain-studio/legacy/eyedropper.mjs'
  'client/src/pages/terrain-studio/legacy/layers.mjs'
  'client/src/pages/terrain-studio/legacy/safety-walls.mjs'
  'tools/check-safety-walls.mjs'
  'tools/safety-wall-preview.mjs'
)
git diff --cached --stat
git commit -m 'feat(editor): 支持透明安全墙编辑与采用计划'

git add -- 'Start-Lab.cmd'
git commit -m 'chore(web): 跟踪公共编辑器启动器'
```



完整状态与精确分组见 final-git-status.json、review-groups.json；所有建议命令尚未执行。
