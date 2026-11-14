# UI 图片分类迁移回执（2026-11-13）

按用户授权迁移28张图片。26张贴纸转至 WindwardStickers/DynamicTexture；back.png、Flag-big.png转至StaticTexture；Cursor仍在Atlas。全部通过Unity AssetDatabase.MoveAsset完成，28个GUID和PNG/meta字节与迁移前备份一致。FlagLayout、旗帜Page和Snapshot Prefab字节未变，GUID引用继续有效。完整路径/GUID见moves.csv。

WindwardFlagEditorSetup.cs同步三类目录导入及Sprite路径选择；Migration/Mountain/s5-flag-editor-plan.json增加26张贴纸目标路径、背景/旗帜/光标分类映射，保留Mountain原始来源路径和来源GUID，不修改原工程。未改Binding或页面注册，未运行制作Build或重新生成配置。

## Unity 验证

目标 Windward@14c64878d656e2e5，Unity 6000.5.4f1，包0.25.3。正式活动模板platformer-2d 0.13.2，无编辑模板。初始FrameworkScene未修改、非Play、无Prefab Stage；结束仍为同一场景、未修改、非Play。

通过MCP显式请求全资源刷新及脚本重编译，确认idle、非编译/非更新、域重载结束。编辑器程序集MVID从04e00251-f988-45ab-8d8e-80248b37d297变为a95a88b7-bec0-4fa6-baea-6e17374e889d。随后Console无编译错误；有未修改文件WindwardPassabilityProbe.cs:162的Debug.LogException规范警告及汇总警告。

- 28/28 GUID回读、新Resources地址加载及Sprite类型验证通过。
- 13组定义、26张图片与FlagLayout和制作脚本实际加载结果一致；背景、旗帜、光标路径也可解析。
- 检查模块内3个Prefab的Image引用；Page和Snapshot的背景/旗帜均指向新路径。
- 在隔离Prefab内容中通过正式EUIItemFactory创建贴纸Item，执行26次Present（13组大小图），核对Sprite及RectTransform尺寸，随后Dispose并卸载隔离内容；通过。

验证为编辑器内资源加载、引用及Item行为验证，未启动Play、未签收完整旗帜编辑/保存/结局流程，未构建或发布。分类目录调整保留当前配置整套持有Sprite的加载模式，不宣称已实现独立按需加载或SpriteAtlas打包。

## 备份与证据

迁移前工作区备份、Git基线、原新路径清单、Unity移动回执和验证结果在 `.utmp/ui-image-migration-20261113/`。通过本次命令临时禁用Git LFS过滤器后成功取得Git状态；未更改Git配置。保留工作区原有改动，未提交。
