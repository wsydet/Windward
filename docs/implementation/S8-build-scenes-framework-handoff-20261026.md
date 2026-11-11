# S8 构建场景覆盖：框架交接（2026-10-26）

适用版本：Ember0.22.0（2a56db9026f0）、Unity6000.5.4f1、platformer-2d0.11.3。只读框架源码，未改PackageCache。

## 复现与影响

1. 将Assets/Game/Levels/Windward/prologue.unity、forest.unity、summit.unity加入全局EditorBuildSettings，保留FrameworkScene首位及原Main／Gameplay／Settings。
2. 项目C#编译／域重载。
3. FrameworkSceneBootstrapper的延迟SyncBuildScenes把全局列表重置为Assets/Game/Scenes中的4场景。
4. 默认场景构建仍成功；Windows包新游戏入口失败，提示找不到序章。04号实际首败见evidence/s8-delta04-entry-failed-20261026.json；0构建错误不证明正式入口成功。

当前包源码Core/Editor/FrameworkSceneBootstrapper.cs：第19行固定ScenesFolder；第27行InitializeOnLoad订阅delayCall；第130—183行仅扫描该目录，第183行整体替换EditorBuildSettings.scenes。影响S7→S8正式关卡打包和消费项目自定义目录场景。

## 项目处理与所需公开契约

采用公开Unity BuildProfile overrideGlobalScenes及独立7场景；实际06号通过manage_build显式传同一7场景参数，成功进入正式序章。没有加入抢写InitializeOnLoad，没有迁移关卡，没有改私有字段或框架源码。

有效配置：Assets/Settings/Build Profiles/Windward Windows64 Validated.asset。第一次CreateBuildProfile动态回调持久化失败产生不完整资产；该失败资产与meta移到evidence的txt保留，05号按Profile构建失败Active build profile is null。随后CreateBuildProfile(callback:null)正常创建有效配置。未将05号记作可运行包。

框架维护需提供：扫描外自定义场景的公开注册／保留策略，或公开禁用自动覆盖全局列表的选项；同步不得静默丢弃消费项目已登记且存在的场景。新增契约应有域重载后的回读验证及真正入口加载验证。项目继续显式指定构建场景，框架升级另需授权。


07号继续使用显式7场景构建，实际进入正式序章且Player回读内置7场景，当前交付见[S8正式收束](../archive/stages/S8-delta-closeout-20261026.md)。专用Profile跨重载保持7场景，不将其等同于已验证Profile参数直接构建成功；05号失败与显式参数成功区分保留。
