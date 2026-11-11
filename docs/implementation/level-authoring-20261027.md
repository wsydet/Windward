> **历史用途与当前入口校正 · 2026-11-11**
> 本页保存0.24.0—0.24.2首次适配、W矩阵、失败与保护来源，后续B01/B02/B03及字体/退出复验按新记录读取。旧AuthoringCandidate、旧素材/构建表不是现行地图入口；仍存在的通用适配源码不等于旧验证资源全都保留。
> 当前操作见[规范与操作入口](current-workflows.md)，阶段结论/待办见[历史对账](stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# Windward 关卡编辑器本地适配与验收

最新状态（2026-10-28交接）：磁盘Ember已为0.24.3，尚未完成新版本Unity/Player消费验证。当前E00—E05、三个待复验问题及下一对话执行入口以[0.24.3交接](../archive/stages/stage2-0243-handoff-20261028.md)为准；下方表格保留0.24.2最后实际执行结果，不将版本更新视为销项。

0.24.2消费复验（2026-10-28）：已核对用户安装的Ember0.24.2及B02恢复类加载，保持platformer-2d0.13.0部署身份。原Variant与混合Tile夹具连续两次真实域重载、制作保存重开及Editor正式试玩／返回编辑通过。Windows构建成功，但Player首次加载规则Sprite为null、普通Tile正常，两次返回Menu后退出码均0xC0000005，形成B03及独立退出异常。**B02的Editor修复通过，完整消费回归未通过，阶段2仍不签收，当前不能进入第三阶段。** 最新E00—E05、证据及边界见[0.24.2复验记录](b02-0242-20261028.md)。以下各旧版本结果保留历史范围，不据旧文再次升级／部署。


剩余验收接续（2026-10-27）：已执行19个原生Box手柄及15项机关/流程对象实际触发、真实编译错误/隔离IO失败注入、整个Unity进程重开、森林副本283次持续编辑操作与键盘试玩。B01保持关闭；新发现B02规则瓦片在脚本域重载后丢失显示缓存，手动Refresh可恢复、完整进程重开对照正常。**阶段2仍待B02关闭，当前不能进入第三阶段。** 最新E00—E05状态、失败和证据见[剩余验收记录](e05-closeout-20261027.md)。此前“未执行这四类补验”的说明仅保留历史范围。


接续更新（2026-10-27，0.24.1）：已接入 `windward.scene-objects` 公开解析器并通过本轮编译。真实工作台按钮、非 Prefab 检查点/区域、非空载具/世界关联、Undo/Redo、实际 Scene 范围、保存重开、正式检查点试玩/死亡恢复/键盘操作已验证，B01 销项。0.24.1 Windows 构建成功，0 错误 1 警告；完整证据与剩余边界见[0.24.1 接续记录](level-object-resolution-0241-20261027.md)。下文 0.24.0 的阻断和结果保留历史范围，不再作为当前“未修复”的判断。

日期：2026-10-27。范围：E00—E05；使用现有玩法，不实施 E06、W12 或 I01—I09。**本地适配主体及代表性闭环已落地，0.24.1 接续已关闭存量对象解析阻断；其他未覆盖验收仍保留，尚不整体签收第二阶段或进入第三阶段。** 初次安装/保护和失败记录保留原时点语义。

## 实际交付与迁移核对

- 已安装 Ember **0.24.0 / v0.24.0**，UPM lock commit `b47fe03be500db38dafd5156fdeef8a810b55758`，实际缓存指纹 `fee8b9092700fb2a0aac4d65c9dff0b9b24e5d63`。
- 正式活动模板 `platformer-2d 0.13.0`，部署记录时间 `2026-10-27T09:41:12.2224396Z`，内容 hash `ff217ca17005f39519049c46a83c138b`。以上在本轮开始前已存在，本轮没有升级或重新部署。
- 阅读框架 `docs/dev/level-authoring/HANDOFF.md`、`release-0.24.0.md`，安装包 API 源码、部署的 `LevelAuthoring.md`、样例及四类正式制作 Skill。四项 `GetTemplateSkillExecutionBlockReason` 均返回 null，相关运行/编辑程序集实际已加载。
- 核对 Assets 的 `GameInitState`、`PlayerSessionContracts`、`PlayerLabEditorBridge`、`PlayerDevelopmentEnvironment`、`LaunchZone2D` 和 LevelAuthoring 模块：所需公开接点已部署。本轮无需再执行模板迁移，不修改模板快照/hash。
- 初始完整 Git 状态和保护清单位于 `.utmp/level-authoring-20261027/`。保护核验 **2,495 项一致**，包括正式三关及 Tile 资源、正式 Life/Scheme/Graph、包引用、部署身份和原 ProjectSettings 内容。原工作区大量模板/UI 修改均保留。

## E00—E05 实际状态

| 阶段 | 状态 | 本轮结果及退出条件 |
|---|---|---|
| E00 | 0.24.2交付与加载核对完成；消费回归发现B03 | B02 Editor恢复类及真实两轮域重载有效；Player首次加载不能由Editor结果推导通过 |
| E01 | 保护与必要接线完成 | 保持原platformer-2d0.13.0部署时间/hash；本轮不升级、不迁移／重部署 |
| E02 | 已实现并验证 | 最终17份关卡0诊断，正式三关稳定ID／GUID／Scheme保持，正式global七场景与Profile保持 |
| E03 | Editor对象／素材／制作／域重载通过；Player消费受B03阻断 | B01保持关闭；原12格Variant与非方形规则恢复通过，新15格制作更新保存重开通过；Player规则Sprite为null |
| E04 | Editor正式生命周期与恢复通过；Player画面失败 | 最终实际移动5.34、跳高1.80、秘密墙触发1次并淡出，停止恢复干净编辑态；旧故障注入证据保留 |
| E05 | 新建复制／身份／登记及0.24.2构建通过；Player回归失败，整体未签收 | Windows0错误1字体警告；两次Player均规则失显及退出AV，阶段2退出条件未满足 |

## 本地实现和权威数据

代码入口 `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/`：

- `WindwardLevelAuthoringAdapter` 实现框架 `IEmberLevelAdapter`，读取现有 `WindwardLevel`，不建立第二份运行时关卡表。
- `WindwardAuthoringAssets` 负责候选新建/复制、现有素材登记、观察得到的地形连接资产及正式场景登记。新建默认复制现有序章完整装配；只在 `Assets/Game/Development/Windward/` 下创建，不自动加主线/发行。失败回滚本次创建的文件。
- `WindwardObjectAdapter` 通过正式编辑事务维护检查点、世界/区域/机关来源 ID、载具/区域/世界复位显式数组、候选拾取目录和房间镜头注册；范围读取真实 BoxCollider2D。新房间使用已有 WindwardRoomPresentation，新增视差只绑定原主相机。
- `WindwardAuthoringAcceptance` 是本次显式增量验证入口，不挂每帧扫描，也不调用历史整场景装配。

运行侧只增加 `WindwardLevel.PlayerConfig` 公开只读入口、WindwardFlow 的编辑器专用 `StartAuthoringAsync` 及共享正式进入核心、`WindwardAuthoringPresentation` 的新增层绑定、可选开发构建探针。`WindwardStickerCatalog` 默认仍校验原 13 定义/11 点，只有独立候选目录允许新的投放身份和移动位置；正式资源无更改。

正式三关继续使用 `prologue / forest / summit`、原 Scene GUID 和 Scheme GUID `807358c2f40ab52499be6a6d8ec41ba6`。所有存量 Grid、Tile Anchor、单元格坐标、颜色/矩阵、碰撞和 Prefab 关系保持，不重铺旧地图。

## 资源与人工入口

资源根：`Assets/Game/Development/Windward/LevelAuthoring/`。

| 路径/ID | 用途 |
|---|---|
| `Candidates/AuthoringCandidate.unity` + Level/Config/Pickups | 序章候选副本；保留原玩法，增加地形预览板、尺寸样本和既有机关制作样例 |
| `Candidates/AuthoringCopy.unity` + 配套资源 | 新关复制身份/目录验证副本，不是新玩法关卡 |
| `Candidates/AuthoringCopyFinal.unity` + 配套资源 | 最新制作场景的复制复测，独立检查点/相机键/入口/拾取身份，路径冲突拒绝 |
| `Candidates/AuthoringBuildBoot.unity` | FrameworkScene 的独立构建验证副本；不登记默认发行集合 |
| `PlatformSize.asset`，`windward.platform.3_5x0_5` | 自定义 3.5×0.5 世界单位尺寸；已做 4.5→3.5 原位更新 |
| `Walls21.asset / Walls21Size.asset / Materials/Walls21.asset` | 现有 walls21 美术的首套观察映射，55 个精确邻域；其余 201 个有明确回退诊断，不宣称美术映射完整 |
| `CompatibleWhitebox.asset` | 与上述局部 1×1 / 世界 0.5×0.5 网格兼容的白盒样式，用于候选选区替换 |
| `Materials/Mechanism0`—`7.asset` | 蒲公英、三向蘑菇、云、螳螂、双格坍塌和秘密墙；引用现有 Prefab，源资产未改 |
| `AuthoringMushroom.prefab / Materials/SkillMushroom.asset` | 独立项目蘑菇制作/更新样例，公开 Configure 将竖直速度更新至 22；不替换正式蘑菇 |
| `SkillBackground.prefab / SkillDecoration.prefab` 及 Materials | 从现有背景图片/蘑菇 Sprite 制作纯表现资产，排序更新为 -131 / -6；装饰不带碰撞或机关代码 |
| `Checkpoint / Region / Hazard / Exit / Pickup / Room.prefab` 及 Materials | 已有流程对象的可登记 Prefab；房间素材包含自己的固定镜头和触发器，不复用旧房间相机身份 |
| `ProjectSettings/EmberBuildScenes.asset` | `windward.formal` 显式声明原正式三关；候选不加入发行 |

人工使用步骤：

1. 打开 `Ember/Level/2D 关卡制作工作台`，刷新目录，选择 `AuthoringCandidateLevel`，打开后再刷新一次目录。先在候选内制作，不把未签收行为应用到正式三关。
2. 地形页选择明确的 Tilemap 和兼容样式。样例白盒使用局部 0.5 网格；ArtTerrain 使用局部 1 网格/0.5 缩放，保持锚点。尺寸不能整除时工具拒绝，不调整 Grid 来迁就预设。
3. ArtTerrain 的新候选采用原生 Static Rigidbody2D + CompositeCollider2D 的连续轮廓，避免本次实际发现的细分格边缘阻滞。这个选择只作用于新验证板，原三关物理对象不变。
4. 从素材库放置**登记的 Prefab 根**，在真实组件 Inspector/Collider 手柄改参；复制、删除使用工作台事务。旧的非 Prefab 检查点/区域等目前不要使用工作台复制，原因和复现在下一节。
5. 新增基础视差后，选择新背景执行 `Windward/Level Authoring/Register Selected Parallax`，将它接入本关正式表现参与者。既有房间背景由 WindwardRoomPresentation 拥有，命令拒绝给它追加竞争视差。0=世界固定，1=完全跟随。
6. 保存后选择入口、有限且无实体重叠的测试位置，或填写唯一启用检查点 ID。工作台保存并走 Framework/Main/产品参与者流程；不会在进入后瞬移修补初始化。
7. A/D 或左右键移动，Space/K 跳跃，J 挥旗。停止等待正式异步关闭和测试存储释放，原场景组合与编辑视图由框架恢复。不要将 Play 中变化回写源资产。
8. 新建/复制只写候选目录，`WindwardLevel.Next` 仍是产品路线权威。正式采用与新增发行资格需再做对应路线/保存/构建验证，本轮没有把候选加入正式路线。

可重复安装项目目录：`Windward/Level Authoring/Install Project Materials`。原路径更新会保留现有目录项和自定义尺寸覆写。正式场景显式登记入口为 `Windward/Level Authoring/Register Formal Scenes`。四类 Skill 的正式前置检查和公开服务均已执行，复现脚本保存在 `.utmp/level-authoring-20261027/skill-assets.cs.txt`。

## 试玩和存储语义

每次由 PlayerDevelopmentEnvironment 创建新的 `Library/PlayerFormalAcceptance/<request>/` 根，在 PlayerData/WindwardFlow Init 前安装隔离配置。产品检查点、收集/背包和旗面都经过已有 PlayerData 组合记录；源码检查未发现这些产品数据的 PlayerPrefs/独立文件旁路。

入口走原 `WindwardLevel.CreateEntry`。位置和检查点走公开 `ForLevel(..., PlatformerSnapshot)`，从当前完整方案构造零初速、新游戏能力和生命初态；检查点世界基线由正式参与者建立，不加载真实用户磁盘进度。停止等待 `ShutdownFrameworkAsync`，随后才退出 Play，框架恢复编辑现场。

实测发现 `ForLevelTrial` 将会话标为 IsTrial，`PlayerModule.RestoreCheckpoint` 明确拒绝它。首次真实死亡恢复失败已保留，随后复用模板已经使用的正式快照入口解决；未修改 Player 通用恢复或另造生命周期。

真实存档根前后文件集合和 SHA256 相同。本机该根只有空 writer lock，没有已填充真实存档，因此不能把此证据扩成“覆盖所有真实旧档迁移”。运行中测试库保存读回确有收集和旗面数据。

## W01—W18 本轮证据与边界

证据目录：`docs/implementation/evidence/level-authoring-20261027/`；`PASSED` 只指各报告列出的断言，不代表整张矩阵全部通过。

| 用例 | 本轮结果 | 证据与未覆盖范围 |
|---|---|---|
| W01 | 代表范围通过 | `discovery.json`、`formal-performance.json`；三关及原候选无初始诊断；复制后身份校验通过 |
| W02 | 候选通过 | `editing-180524.json`，52 项编辑断言中的地形擦除、Undo/Redo、移动、保存重开；未全量改写旧地图 |
| W03 | 新 Prefab 及本轮存量定向通过 | 八机关放置/复制/删除撤销；0.24.1 新增原检查点/区域真实工作台按钮、载具/世界非空关联、拾取目录和失败回滚证据，见接续记录。旧版复现保留历史用途 |
| W04 | 本轮补齐登记素材范围 | `mechanism-trigger.json`：真实物理重叠令作者蘑菇 AcceptedCount+1，范围与 DrawScene 同源；本轮补齐19个原生Box手柄、Composite范围及15项实际触发，见最新剩余验收记录；不扩成全路线人工通关 |
| W05 | 代表范围通过 | 入口控制、`position-ready.json`、`checkpoint-runtime-fixed.json`：检查点真实接触死亡、恢复一次、运行控制恢复；新艺术板支持见运行报告。未把受控移动触发器称为完整原路线 |
| W06 | 代表范围通过 | `storage-product.json`、`storage-flag-fixed.json`：实际拾取触发及旗面 UI 放置、保存读回；`storage-comparison.json` 真实根未变；无已填充真实旧档夹具 |
| W07 | 本轮故障增量通过 | `negative-and-position-start.json`：非有限位置和连续启动拒绝；`start-cancel.json`：同次调用内取消启动，双场景和设置恢复。本轮已真实注入本地编译错误和隔离根IO失败，并验证拒绝/自动退出/清理及恢复后正常启动；不穷举所有故障排列 |
| W08 | 支持模式代表通过 | `multiscene-restored.json` 原双场景组合恢复；实际 Play 域重载；MCP 断连按规则第2次恢复。未强制杀进程/全部异常重载排列 |
| W09 | 代表范围通过 | 新建与复制产生独立关卡/场景/配置/拾取身份；`move-level.json` 移动关卡资产保留 GUID、关卡 ID 和 Scene GUID；未对正式场景文件名做旧档迁移 |
| W10 | 代表构建通过，保留失败/限制 | 首轮 `build-report.json`：56.29秒、269.94MB、0错误1警告；最终 `build-final.json`：46.69秒、269.96MB、0错误1警告。最终Player见 `player-final-summary.json`：右移2.54、跳高1.608、正常返回Menu、退出码0。Profile/global 列表互不覆盖见 `profile-registry.json`。本轮已补齐完整Unity退出重开，实际PID、关卡身份、列表与现场核验见最新记录 |
| W11 | 本轮持续制作代表范围通过 | 40/194/100 Tilemap，3,071/37,229/11,168 格；森林统计约996ms、校验约33ms。没有每帧全图扫描；本轮新增100秒/283次连续编辑及31秒稳定运行分位数、实际移动/跳跃；存在长帧，不称无卡顿或小时级压力通过 |
| W12 | 不适用 | 属第三阶段，本轮没有实施新玩法 |
| W13 | 四尺寸和自定义通过 | `physical-sizes.json` 实际 Collider/Renderer XY 分别为0.5×0.5、1×1、0.5×10、10×0.5，实际占格1/4/20/20；非整除拒绝；3.5×0.5预设原位更新 |
| W14 | 白盒事务通过；美术映射有限 | 矩形、加长、内洞、擦除、移动/Undo、原生 SetTile；`terrain-mapping.json` 保留55映射/201诊断；不宣称未映射美术角型完整 |
| W15 | 候选选区通过 | `art-terrain.json` 68格替换前后一致，兼容样式替换/Undo/Redo保持布局，不兼容拒绝；新板的 Grid/Tile Anchor 未改 |
| W16 | 代表范围通过 | `parallax-runtime.json` 相机位移(10,10)→层位移(1.5,1)，往返无漂移、切参考相机归零；锁定/隐藏不改运行启用，保存重开；未覆盖所有正式切房/死亡组合 |
| W17 | 代表范围通过 | 无物理装饰、允许变换、复制删除/Undo、保存重开；查看 `candidate-game.png`、`board-game.png` 的实际游戏相机画面；非全部路线遮挡检查 |
| W18 | 四 Skill 新增/更新通过 | `four-skill-updates.json`、52项资源回执及新增流程事务；实际参数/排序/尺寸变化，GUID保持；安装目录保留用户覆写 |

## 初轮框架最小修复需求与阶段门槛（历史；B01已关闭）

**阻断 B01：工作台无法给存量非 Prefab 对象解析项目适配器。**

安装版本中 `EmberLevelWorkbench.cs:238` 的 `AdapterFor` 只执行 `GetCorrespondingObjectFromOriginalSource(instance)`，再按素材 Prefab 相等查 adapterId。现有 WindwardCheckpoint 是合法场景对象，没有 Prefab 源；即使已注册 WindwardObjectAdapter，该方法仍返回 null。复制、删除关联事务和 DrawScene 都受影响。

最小复现（只在候选关，测试副本已撤销）：选择现有检查点 → 工作台相同解析逻辑得 null → `EmberLevelObjectEditing.Duplicate(checkpoint.gameObject, null)` → 新旧 CheckpointId 相同 → 项目校验阻断试玩。`framework-raw-object-repro.json` 保留实际源/副本 ID、adapterResolved=false、duplicateDetected=true。

所需最小公开扩展：允许消费项目按场景对象/组件解析 IEmberLevelObjectAdapter，或在 IEmberLevelAdapter 提供对象解析接点；工作台复制、删除、范围展示统一走该解析，支持对象不在素材目录或不带 Prefab 源。框架应补“不改旧对象Prefab关系，复制非Prefab检查点后唯一ID，删除维护引用，Undo/Redo恢复”的增量用例。不要要求消费项目为解决此问题把旧场景整体转为 Prefab。可单独转交的[最小修复请求](../design/editor/framework-level-authoring-gap-20261027.md)已整理；本轮未向其他聊天或外部服务发送。

本轮没有复制第二套通用编辑器，没有给 PackageCache 打补丁，也没有把旧对象批量改造成新 Prefab。新素材路径可继续用于候选制作；完整存量制作接入须等 B01 修复后重测。

另有非签收限制：共享动态字体在构建时被 Unity 报不可变包资产变化，路径及1条构建警告见 `build-report.json`；默认D3D12低完整性测试出现Graphics Ring Buffer警告、截图失败及退出码-1073741819，D3D11实测移动2.54/跳高1.608、先返回再退出码0。两次证据不相互抹除，不将黑色的隐藏窗口截图当作视觉验收。没有手改缓存字体或更换正式图形设置。

前一轮结论（已由本轮剩余验收记录接续）：**B01 已关闭，阶段2其他未覆盖项仍不算通过，尚不整体宣布具备进入第三阶段的条件。** 剩余主要是 W04 全部机关手柄/触发、W07 本地故障注入、W10 整个 Unity 进程重开、W11 大图持续制作等范围。本次定向验收不扩大成全项目重测；E06、W12 和新玩法未启动。无提交、推送、发布。

## 最终现场与复核

最终代码主动请求编译后，新 Editor 程序集 MVID 为 `23e1fe5e-a531-4025-96d4-de53061d476c`，Runtime MVID 为 `3bfdb174-6145-42fc-ac1b-d1da0fb45af3`；本轮新 API 已实际加载。`compile-final.json` 记录非编译、非导入、无编译失败、非Play、无活动试玩，候选场景不脏。归档既有字体/断连诊断后清空并读取Console，最终0错误0警告；历史诊断保留在两份console回执，不把清空作为编译完成证据。

最终发现14份Windward关卡配置，0校验错误；本项目素材21项，无重复素材ID；有效构建列表诊断为空。工作台已打开，现场为 `AuthoringCandidate.unity` 编辑态。`protected-check.json` 最终2,495项一致；构建自动写入的InputSystem preloadedAssets差异，已从与本轮开始SHA256完全相同的既有保护副本恢复，不回退其他用户设置。

新艺术板最初在独立格边缘出现移动阻滞；候选专用原生Composite轮廓修复后，0.45秒右移从x=-54到约-49.92并触发现有蘑菇，见 `board-outline-comparison.json`。这没有更改源地图物理方案。`board-composite-runtime.json` 的较大弹射计数来自写文档期间玩家反复落回蘑菇，不能当作单次触发去重测试。

最终构建路径 `Builds/Windows64/E05-20261027-Final/Windward.exe`，使用新独立测试根和 `-force-d3d11` 进入当前候选。`player-final-summary.json` 记录移动2.54、跳高1.608、返回Menu及退出0；最终运行无新业务错误记录。默认D3D12首次失败、隐藏窗口黑截图和字体警告仍保留为限制。没有进行整项目全量测试，也没有要求用户重复已通过的历史玩法验收。
