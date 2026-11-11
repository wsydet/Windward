# S8 构建字体边界观察（2026-10-26）

## 真实复现

Windward，Unity6000.5.4f1，Ember0.22.0，platformer-2d0.11.3。通过 Unity MCP `manage_build(build, windows64)` 正常构建；未手工修改包内资源。

首构建 `build-98655745cb` 成功，144.0669612秒，185.97MiB，0错误／1警告。产物 `Builds/Windows64/S8-20261026-01/Windward.exe`。完整[报告](evidence/s8-build-01-report-20261026.json)和[诊断](evidence/s8-build-01-diagnostics-20261026.json)保留。

BuildReport 中警告为不可变包资源被修改，列出四个 `Packages/com.ember/SharedAssets/Fonts/` TMP字体：钉钉进步体、NotoSerifSC、NotoSansSymbols2、阿里妈妈东方大楷。Console另有URP默认Volume补齐提示和正常的URP资产列表。项目没有调用 SaveAssets 写字体，也未修改 PackageCache 源文件；具体自动写入机制须由框架维护进一步核对，不将其误判为游戏玩法编译失败。

## 源码依据与影响

`UIExtension/Runtime/UIExt/EmberFontSkins.cs` 从项目配置加载，未配置时使用包内 `SharedAssets/Resources/Ember/FontSkins/DefaultFontSkins.asset`。这个默认库本身在 Resources 下，其字体引用会进入构建闭包；仅创建项目库不自动证明包内默认库及动态字体已被排除。

`UIExtension/Editor/UIExt/EmberFontSkinWindow.cs` 提供公开 `CreateProjectCatalog`、`SaveAndGenerate`；前者创建项目配置时调用 `AssetDatabase.SaveAssets`，因此现场有包内脏资源时不应盲目调用。没有以私有字段、反射写入、直接改包内字体或手改默认库绕过。

影响 S8 A14构建资源纯度与字体构建警告收束；不构成 S4/S5/S6已签收业务撤销。源TTF实查支持本轮抽样中文、数字、符号，见[公开FontEngine字形查询](evidence/s8-source-font-glyphs-20261026.json)。先前缓存缺字结果不是源字形缺失，不能据此任意替换字体。

## 请求框架维护确认的公开流程

1. 确认默认字体库／动态TMP字体在消费项目构建时是否允许自动清理图集，以及如何保证不可变包资源只读。
2. 提供或文档化项目字体副本／项目库的构建准备流程，以及包内默认 Resources 是否始终打包的设计边界。
3. 若需排除未使用默认字体，提供正式构建过滤或资源接管入口；由框架维护源码、封存和后续授权消费，本对话不升级／改框架／改PackageCache。

本文件是本地交接材料，没有向其他聊天或维护者发送消息。当前构建成功与警告并存，不写成“无警告”或A14完整通过。

## 后续观察与空 Editor asmdef

第二构建 `build-45b578f733` 成功，0错误／0警告，没有重现首构建字体警告。首轮观察作为历史问题保留，不将其描述为每次构建必现或当前构建失败。

最后一轮显式编译已加载新项目程序集，Player.Runtime MVID未变，但Console保留6条 `Assembly ... will not be compiled, because it has no scripts associated with it`。源码核对为包内Input/UI/Camera/Scene/Resource/Audio的Editor目录各只有空Editor程序集定义，没有C#脚本；见[目录证据](evidence/s8-empty-editor-asmdef-source-20261026.json)与[Console](evidence/s8-final-compile-console-20261026.json)。新增项目C#没有CS错误，不能把这6条Error日志删去后写成Console零错误。

复现入口为正常Windows64构建后返回Editor并显式RequestScriptCompilation。框架维护应确认包发布时空Editor asmdef的保留／排除策略与Unity6000.5兼容性；项目不删除或改写PackageCache的asmdef。影响S8编译交付的清洁诊断门槛，尚无依据认定它会破坏已成功的Player构建或S4—S7业务。


## S8收束时的最新状态

07号Windows64包构建0错误／0警告，最终Editor Console为0错误／2条URP提示；上文首轮字体警告与重载时六条空Editor asmdef仍作为历史实际发生记录，不推断框架问题已修复。项目交付范围与证据见[S8正式收束](../archive/stages/S8-delta-closeout-20261026.md)。本交接待框架维护，本对话未修改框架或包缓存。
