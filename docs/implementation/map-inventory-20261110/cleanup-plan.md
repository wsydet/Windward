> **清理已执行（2026-11-10）：** [最终执行、验证与回退记录](../level-cleanup-execution-20261110/README.md)。已按批准清单删除旧资产与缓存；当前32房及Approach保留，Approach独立查看入口已修复并实启验证。本文是清理前历史快照，不再重复执行旧清单。

> **最新清理提案（尚未执行）：** [32房＋FallingMantisApproach完整删除清单](../../archive/historical-entries/implementation/level-cleanup-manifest-20261110/README.md)。按当前GUID/实际引用重新列出旧地图、共享依赖及旧工具处理项，等待确认后统一执行。本页历史清单不能按旧路径叠加执行；Approach现有Review入口已查出Graph断配，修复方案已另列，尚未修复。

> **后续专项提案（2026-11-10）：** [美术与中间版本逐文件清单](../../archive/historical-entries/implementation/art-cleanup-20261110/README.md)已细化。旧C1对应新R3中的Python缓存，旧C2对应新R4，不能重复执行；旧A1等地图仍有工具引用，具体阻塞见新清单。本轮仍无删除授权或实施。

# 整理方案与执行边界

2026-11-10。本轮已完成只读盘点并执行文档索引整理。没有移动、重命名、删除资产/证据或切换路线。以下文件包只是可审阅提案，**C1/C2/A1/A2均尚未执行，需用户确认对应编号后才实施**。

## 先处理什么

建议先确认C1/C2缓存清理；旧地图先在索引中标历史，继续原处保留。当前最占空间的不是运行地图：枚举文件长度约为 Builds 9.27 GiB、.utmp 5.95 GiB、docs 4.94 GiB、Assets 0.36 GiB。Library/Temp/node_modules/.next/.git未计入，数值不是磁盘实际分配量。

docs中的妙搭 `dist` 已累计多个历史hash bundle，约1.32 GiB；三份性能Profiler原始采样约0.93 GiB是**唯一诊断证据**，不能因体积大当缓存清掉。.utmp最大一组是模板冲突恢复备份，约1.09 GiB；这涉及未提交版本保护，也不能按临时目录整体删除。完整目录体积与每包路径见 [storage-summary.json](storage-summary.json)。

## 保留清单

| 内容 | 精确入口/清单 | 原因及依赖 |
|---|---|---|
| 正式原整章、当前逐房采用源、章节候选、严格测试与FW候选 | [关系表](../../archive/historical-entries/implementation/map-inventory-20261110/README.md)、[191份Room/32份Graph](asset-catalog.md)、[4274份Level/Trial](trial-bindings.md) | 分别承载正式菜单、已采用内容与隔离测试；当前引用仍在，不替换绑定 |
| F/W/FW及S4 Scheme | `Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031/Profiles/`、`Assets/Game/Development/Windward/S4/Life/Scheme.asset` | 当前Room/FW候选使用旧目录内的共享能力；旧图有错误不代表Profile可删 |
| AdoptedStickerCatalog、原Content及其他专项拾取目录 | 9份目录逐一见asset-catalog；场景GUID入链见references | 原Content用于Legacy/历史专项；Adopted目录被当前9森林拾取Scene和PrologueD共10个Scene使用；目录的13定义/11身份与固定坐标口径不互换 |
| 检查点/恢复/拾取与章节组件 | [checkpoint-pickup-bindings.json](checkpoint-pickup-bindings.json)，140段原样序列化组件摘录 | 来源于当前逐房/Legacy的保存Scene，保留稳定身份、组件引用及恢复字段；未修改或重建检查点 |
| Mountain来源、97图、32原房+1上下文索引 | `Migration/Mountain`；`Assets/Game/Development/Windward/OriginalRoomReferences20261109/reference-index.json`；`docs/implementation/evidence/mountain-original-atlas-20261106` | 本轮97图片及其97来源文件共194次SHA检查均一致；图像不是当前缩略图或运行截图，来源不能覆盖 |
| 批准设计、写回目标、采用状态 | [33份采用/批准记录路径](adoption-record-paths.json)、`Assets/Game/Development/Windward/AdoptedArt20261105`、`docs/implementation/evidence/batch-writeback-20261107` | 设计JSON与后续Unity修复是不同版本层；本轮不改JSON、不重放位移或旧patch |
| 失败、成功、拒绝启动、存档、性能采样、制作回执 | evidence/passability、room-production、.utmp备份、对应Library隔离存储 | 历史失败与后续成功共同解释资格；Library未遍历，不能把它整体当缓存删除 |
| 当前网页维护源、旧Sites和草稿协议 | `docs/Tools/RoomTerrainLabMiaoda/client/server/shared`、package/lock、配置；旧RoomTerrainLab源码/冻结data与Start-Lab.cmd | 当前网页/旧来源/草稿各有不同责任；.env等只登记路径未公开内容；不清浏览器localStorage/IndexedDB |

## 可确认后执行的候选删除

所有文件的完整路径、长度、SHA256、源码对应关系及回退说明在 [proposed-actions.json](proposed-actions.json)，按id筛选。该文件是具体逐文件清单，不是授权执行脚本。

### C1：9份Python缓存，54,501字节

均位于 `Tools/__pycache__/`，九份当前对应 `.py` 均存在：

- `Check-AllThemeProtection.cpython-314.pyc`
- `Check-RoomRoutesProtection.cpython-314.pyc`
- `ForestWestRecipeTransform.cpython-314.pyc`
- `Import-AllThemeObservers.cpython-314.pyc`
- `Restore-AllThemeSideEffects.cpython-314.pyc`
- `Run-AllThemePlayer.cpython-314.pyc`
- `Run-ForestEntrancePlayer.cpython-314.pyc`
- `Stage-AllThemeObservers.cpython-314.pyc`
- `Update-AllThemeProgress.cpython-314.pyc`

没有Unity `.meta`/GUID，不影响场景绑定。确认后先按清单备份到 `.utmp/map-cleanup-approved/C1/`、校验SHA，再删除上述九文件，保留源码；不为重建缓存执行这些可能改资产的脚本。回退可原路径回拷，不依赖Git HEAD。

### C2：妙搭可再生成dist，289文件，1,416,671,714字节

精确目标：`docs/Tools/RoomTerrainLabMiaoda/dist/`；完整289项在proposed-actions的C2包，含多个历次hash bundle。`package.json`中的`build:server`和`build:client`为构建来源，client/server及package-lock保留。本次未运行build或部署，也未查询生产应用。

执行前检查本地服务是否正在消费dist；如果是，应先由用户许可停止对应服务或取消清理，不能删正在运行的输出。先整包备份到 `.utmp/map-cleanup-approved/C2/`并校验；确认后再删除dist包。回退整包回拷即可。重建还依赖现有Node环境/依赖/配置，本轮没有实际构建验证，因此删除资格保留此限制。该项可减少工作目录构建残留；备份仍在同盘时不会立即释放相同磁盘空间。

不把旧Sites `dist/rooms.json` 与此C2混同：前者是冻结导出/编辑器来源数据，不是本轮可删目标。

## 归档候选

### A1：RoomCoverage旧样板，184文件

完整资产与.meta路径、每个GUID的跨包资产引用见proposed-actions的A1。目录：`Assets/Game/Development/Windward/LevelAuthoring/RoomCoverage20261028/`。其中旧Graph及四房Scene已有被当前序章取代的采用记录，但以下代码仍实际指向或消费该旧组：

- `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomCoverageBuilder.cs`
- `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomCoverageAcceptance.cs`
- `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeNormalizer.cs`

**当前建议只逻辑归档，不物理移动。** 若以后批准物理整理，拟目标为 `Assets/Game/Development/Windward/Archive/LevelAuthoring/RoomCoverage20261028/`；须备份当前未提交版及.meta，用Unity AssetDatabase.MoveAsset保GUID，处理上述硬编码、跨目录引用与证据链接，按正式编译规范编译并核对受影响专项入口。单独移动目录会破坏脚本路径；本轮不做这些代码变更。回退使用MoveAsset成对回原位置，恢复本批明确差异，不重建身份或使用整仓reset。

其他Forest渐进样板见asset-catalog的全部图及trial-bindings，均先逻辑归档。未对它们分别设计安全迁移事务，因此没有把“历史”擅自升级为“已可批量搬走”。

### A2：五包历史设计/预览，38文件

都在 `docs/implementation/evidence/passability-20261107/` 下，按原目录逐包清单见proposed-actions的A2项：

| 原目录 | 文件数 | 当前用途 |
|---|---:|---|
| `travel-crossroad-standard-preview-20261109` | 5 | Travel下移11方案被否决、未实施 |
| `travel-original-route-buffer-preview-20261109` | 5 | 2×3外扩/缓冲与长阶梯路线被否决，保留设计失败依据 |
| `crossroad-linked-solution-20261110` | 10 | 大范围联动被后续专用配对方案取代、未采用 |
| `crossroad-special-block-20261110` | 8 | 专用规则中间方案，B/E曾用旧目标；不能作为最终施工来源 |
| `crossroad-travel-special-fixed-b-20261110` | 10 | **B原位作为最终采用基础**；E后续追加又变化，既不是全盘否决，也不是最终完成状态 |

建议继续原位保留，只通过本索引标记历史。若用户仍希望搬出活动目录，拟目标为 `docs/archive/map-design/<原目录名>/`，先核对所有Markdown/HTML/JSON及脚本路径并生成入链改写表，再经确认整体移动；不覆盖/删掉任何失败或批准原件。现在尚未生成全部入链改写事务，**A2当前不具备直接执行条件**；回退为整包回原位并恢复本次路径改写。本轮没有批量归档证据。

## 待确认清单与风险

| 项目 | 具体清单/位置 | 尚缺什么，当前决定 |
|---|---|---|
| 历史Windows构建约9.27 GiB | [storage-summary.json](storage-summary.json)中的 `Builds/Windows64/<每个实际包>`，逐文件在files.json.gz | 这些是成功/失败运行证据的可执行载体，不知是否需要长期离线复现；不因R1/R2同体积判重复。若归档需源包SHA、验证报告、依赖文件和完整备份，而非只保留exe |
| .utmp约5.95 GiB | file-register.json.gz逐文件、storage-summary各208组 | 包含模板冲突恢复、未提交源备份、批量写回前资产、真实隔离存档与失败草稿；先按任务逐包证明回退依赖已关闭再提案，不能整体清 |
| 1958张RoomPreviews | [preview-review.json](preview-review.json)，每张路径/是否被任一Room截图字段绑定 | 未绑定截图可能被证据/网页/旧回执使用。不能按后缀、时间或无直接绑定判可删；本轮没有把它们加入删除候选 |
| 未交付网页草稿、线上旧稿与浏览器存储 | RoomTerrainLab/Miaoda的草稿协议和迁移记录；本轮未读取浏览器/云库 | 用户稿可能比磁盘更新，不能替换/清缓存。本地/线上不同存储不自动合并 |
| 新美术/旧预览、资源映射/多套Tile/Prefab | DEV/AdoptedArt、CanonicalArt、NewTileScenes、ArtMigrationPreview、各主题目录；引用索引与file-register | 当前Scene/规则/工作台/素材包都可能依赖；未完成逐张视觉采用审计，默认保留 |
| 旧能力迁移图、旧Integer/V5/Adjacent预设 | Graph与Trial逐文件表；旧迁移图仍基线报错；33房查看包含Approach | 未承诺所有旧预设在新图上仍可启动。决定保留可执行性还是只保留历史数据需另定，不能为了清理自动修图/删Profile |
| 规范/历史文档中看似矛盾状态 | document-register.json.gz及最新入口 | 后续成功可覆盖状态，但失败原件仍保留。全库旧链接问题主要是拷贝快照相对路径失效；本次只修明确规范入口，未重写历史快照 |
| Trial编辑现场恢复失败状态 | 本轮MCP读取：Edit/无Trial/无清理，状态仍有旧失败文本 | 只是读取到现存状态，尚未定位原因；后续需要试玩时先复核，不自动Stop/Restore或恢复存档 |

不修改Mountain、PackageCache、框架包、模板部署基线、GUID、稳定身份、能力或事件门禁。不因清理引入玩法/路线变更。用户确认C1/C2也不扩大为A1/A2、Builds、.utmp或历史证据删除授权。

## 本轮已做与回退

已添加权威索引、资产/预设/来源/截图/文件分类账，给旧入口补历史用途指向，修复两处明确过期规范链接。未删除或移动文件。既有文档修改前工作区备份位于 `.utmp/map-inventory-20261110/docs-before/`，逐文件改动账见 [document-edits.json](document-edits.json)。撤销本次整理时只恢复该账所列文档的备份，并撤销本次新增索引；不要恢复业务资产或整仓工作区。纯文档未触发Unity编译或Play，验证见 [verification.md](verification.md)。
