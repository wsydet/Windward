# 空目录清理执行与保留说明 · 2026-11-11

用户已授权继续核查、备份并清理确认无依赖的空目录。本轮检查48个没有非meta资源的目录，通过Unity MCP删除其中28个目录及各自.meta，保留20个有明确工具/模板用途的目录。没有删除实际关卡、美术、代码或其他非目录资产，也没有改玩法、正式路线、冻结JSON或来源记录。

## 实际删除

逐项路径、原GUID、决定和理由见[48项目录决定表](decisions.csv)；实际28项按最深子目录优先记录在[删除日志](deletion-journal.json)，[删除白名单](delete-folders.json)保留原meta指纹。

|类别|目录数（含空子目录）|处理内容|
|---|---:|---|
|旧Windward目录壳|13|Carriers、CollapseSources、MushroomTailCandidate、S4/Life、SecretWalls；旧CoreModuleV4/ForestPair/Editor/Fragments、ForestAbilityMigration/Profiles、ProtectionResources|
|已采用美术中的空壳|10|Adopted/PrologueA～D及各自Tiles；Canonical/Manual 1和Manual/sign-family 1|
|制作来源空子目录|1|SourceData/PlacementRules/PrologueA/Tiles；同目录规则JSON和说明保留|
|旧UI/场景空位置|3|Game/UI/Prefabs、Game/UI/Runtime/Prefabs、Game/Scenes/Development；现行UI资源根/模块结构保留|
|旧资源根|1|GameResource/Levels；历史资源路径仍通过原兼容层转译|

这里只清理本批列出的文件夹，不递归扫除未列父目录。旧路径字符串若仅用于历史输入转译、已退役工具或模板快照，不要求留一个空目录冒充资源存在；这些字符串/证据本身原字节保留。

## 明确保留的20个空目录

|用途|目录数|保留依据|
|---|---:|---|
|Odin Visual Designer保存位置及父目录|5|现行OdinVisualDesignerConfig.asset的savePath明确指向 Assets/Plugins/Sirenix/Odin Inspector/Visual Designer/Saved，保留整条目录链|
|当前EUI模板与模块结构|12|EUIModuleTemplateService.Scan只读确认模板根、Animator/Atlas/Prefabs，以及Player、SceneFlow、UIFoundation、WindwardFlow、DevCenterSmoke等模块目录；空结构就是模板/模块配置的一部分|
|DevCenterSmoke业务代码输出结构|2|当前可发现UI模块的代码根及Page子目录，与现行businessCodeRoot约定对应|
|关卡制作入口根|1|Assets/Game/Development/Windward/LevelAuthoring仍是WindwardAuthoringAssets.Root和创建器认可的计划根；本轮删除退役子壳，保留该根|

20项确切路径/GUID见[保留表](keep-folders.json)。本轮没有将“没有资源文件”直接等同于无用途。

## 引用核对与执行

读取项目Assets、ProjectSettings、Tools及实际Ember包源码，检查目录GUID、路径常量和生成约定；包与模板快照只读。发现的183条GUID文本提及主要位于模板快照，不能当现行对象入链，也不能直接抹去。当前AssetDatabase对8,200份实际文件资产的依赖检查确认这48个目录没有现行对象引用入链；保留项另外根据现行工具路径/模板扫描决定。[静态引用表](current-references.csv)、[UI现状](current-ui-template.json)、[执行前Unity记录](before-unity.json)

删除使用Unity MCP正式manage_asset(action=delete)，每项删除前重新核对：同一Windward实例非Play/Trial/编译/更新，目录GUID和备份meta SHA一致，前置子目录已经删完且目录在物理上完全为空。动态代码执行入口拒绝直接调用删除模式后，改用正式资产工具执行；没有因此扩大白名单或用文件管理器删资产。

## 验证结果

- 28个批准目录及.meta均已不存在；20个保留目录及其GUID/meta字节保持。
- 19,498份执行前文件逐项核对，只有28份获准目录meta被移除，其余19,470份文件原字节保持，包括关卡、碰撞、美术、代码、工具、包清单与项目设置。[文件与引用验证](verification.json)
- AssetDatabase文件资产保持8,200份，GUID、路径与对象依赖集合一致；33 Room、130 Level身份集合、39个正式有效Build场景的GUID/路径/启用状态/顺序一致。
- 当前EUI模板根、三个模板子目录与可发现模块列表保持一致，UI模板扫描错误为空。
- 本轮无C#/程序集/代码生成改动。通过MCP刷新资源并读取Console，错误0，仍有2条既有WindwardPassabilityProbe.cs:162规范警告；没有以此次检查声称重新编译通过。程序集MVID与本轮开始一致。
- 编辑器保持FrameworkScene编辑态，非Play/Trial/编译/更新，Trial LastError为空。本轮没有启动试玩或重做玩法验收。[执行后Unity记录](after-unity.json)、[Console](final-console.json)

原32房＋Approach、老项目参考图和来源继续保留。351条既有未登记catalog路径不在本轮修复/生成/删除范围。后续地图与资源入口仍以[目录迁移接续](../development-layout-execution-20261110/README.md)为准。

## 备份与回退

备份根见[state.json](state.json)的backupRoot，本批在 `.utmp/empty-folder-cleanup-approved-20261111-102206/`。48个被审查目录的原.meta全部按原路径备份到before，复制后SHA读回一致；当前完整目录形状、GUID与保留/删除决定保存在decisions.json。没有用Git HEAD替代本地原件，没有改之前的回退包。

若需恢复，只还原deletion-journal中实际删除的28项目录：在无Play/Trial/编译状态下，通过MCP暂停资产导入，按原路径建立空目录，复制备份的原.meta字节，再恢复导入并刷新；逐项核对原GUID和当前对象依赖。不要手填新GUID、覆盖后续新增内容或恢复其他旧关卡。当前其余资产都没变，不需要整仓回滚或恢复存档。

现有索引文档更新前也保存本批原件；本目录保存静态核查、白名单、备份指纹、执行日志和验证结果，供后续直接接续。未提交、推送、发布、构建或升级依赖。

## 最终文档核查

consumer前后本地链接检查：2445 → 2445，新增0；strict因既有历史问题非零，未扩张修复。详见[文档比较](document-verification.json)。清理后重新扫描Assets，空目录恰为保留表中的20项，没有其他未列空壳。[剩余目录核对](after-empty-folders.json)
