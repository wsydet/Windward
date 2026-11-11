# Windward 关卡能力、解锁路线与新增关卡流程接续

建档日期：2026-10-30；进度收束：2026-10-31。状态：**P1/P2、P4限定生命周期、P3安装与制作闭环已有实施及分范围证据；旧森林18关首批迁移已落盘并通过编辑期验证，实际输入/接触/通行待验。**

> 最新入口：[当前进度总览](progress-closeout-20261031.md)、[可复制接续提示词](../archive/historical-entries/implementation/continuation-prompt-20261031.md)、本文件第22节及[旧森林首批实施记录](forest-ability-migration-implementation-20261031.md)。第1—12节为原方案，第13节以后按阶段保留执行记录；旧“未实施/下一步”须结合后续记录阅读。性能已明确后置，正式路线、正式旧档迁移及模板业务Apply均未执行。历史测试只证明其明示范围，不视为当前全量验收。

本文件归 Windward 项目，供之后的框架升级/模板冲突处理任务使用。用户最新边界优先：**关卡连接图和连接规则是 Windward 自有业务，不迁入 Ember 框架。** 保留当前项目的关卡编辑、连接图和单关试玩实现，在其上接通真实能力、解锁进度与创建流程。

框架侧配套方案位于 `com.ember` 文档源的 `Documentation~/manual/level-authoring-boundary-plan.md`。本次框架侧新增文档尚未发布，现有 v0.25.0 不含此新方案；安装包的位置由 UPM 解析，不能固定为某台开发机的绝对路径。本文件自身包含消费端所需的职责、规则、迁移与验收步骤，不要求未来执行者能访问框架开发仓库的临时目录。

## 1. 接续目标与非目标

目标是让设计配置、地图连接与实际玩家行为一致：

1. 关卡能力限制选择真实能力定义；单关试玩按所选关卡的能力集合初始化，未允许的能力实际不能使用。
2. 普通相连关卡具有相同能力配置。能力集合变化必须经过解锁关卡，解锁由真实运行事件提交，不能仅放一个带名称的节点。
3. 检查局部连线与整图进度，覆盖分支、汇合、双向边、回环、多入口和绕过解锁的路线。
4. 新增关卡 Skill 先询问主题、能力限制/解锁、尺寸、出入口与出生方案，保存可审阅的制作计划，然后创建内容、编辑关卡、试玩，最后优化场景美术。
5. 当前关卡连接图、关卡编辑器与单关试玩互相接线，沿用现有唯一玩家、正式生命周期和隔离测试存储。

本方案不自动批准框架升级、模板覆盖、Bump、提交、发布、长测试或发行构建；不把现有全主题迁移、路线失败和人工验收待办宣布完成；不增加评级刻度、NPC 或无关新能力实现。关卡能引用的能力必须已经实现并能验证，不能把新增一个能力名称当作新增玩法完成。

## 2. 当前事实基线：保留哪些现有修改

| 对象 | 源码/配置事实 | 接续含义 |
| --- | --- | --- |
| 安装包 | manifest/lock 为 `v0.24.3`；commit `b04da0de17617a1a38685b0d2aebb557b05405b7`；解析包版本0.24.3，Unity6000.5.4f1 | 未消费框架0.25.0扩展门禁；升级后仍需项目接线 |
| 模板部署 | `Assets/Editor/EmberDeployedTemplates.json`：platformer-2d0.13.0，hash `ff217ca17005f39519049c46a83c138b` | 记录中的 frameworkVersion0.24.0 是部署时信息，不代替当前包版本 |
| 可比较的新基线 | 框架本地 tag `v0.25.0` 对应 commit `b9a8243739fa19e2e3982beeefe06633105b7dde`；平台模板0.13.1/hash `466b7434d6dc8bcf6fa55141b32ccc8f` | 后续实际升级时重新核对；本轮没有安装、部署或验证远端 |
| `WindwardRoomDefinition` | `_requiredAbilities` 为 `string[]`；校验没有将其解析为运行能力。已有稳定roomId、场景GUID、默认出生、端口、内容依赖、挑战/评级 | 原能力文本仅是迁移线索，不能直接解释为白名单 |
| 端口 | 已有 `LegacyTwelve`/`ScreenPerimeter`，后者数量为 `6*(width+height)`；有 `ActiveEndpoints`、`WindwardRoomOpening`、`Anchor(port)` | 保留尺寸槽网、多槽宽口、同边多口与实际开口范围；不得退回旧十二槽投影 |
| 连接图 | `WindwardRoomGraph.Validate` 校验引用、端口占用/方向、连续开口和实际锚点；尚无能力集合与解锁进度规则 | 在项目规则中增加能力检查，不换图资产格式 |
| 图与编辑器 | `WindwardRoomGraphWindow/Board` 有主题选择、固定100%画布、截图、默认出生/到达/检查点、宽口侧栏、Scene提示、内容生成和试玩 | 全部属于项目；升级合并时不得被旧框架样例覆盖 |
| 创建器 | `WindwardRoomCreator.CreatePlan/GenerateContent/CreateDefaultTrials` 已有“接口方案→空内容→默认试玩”步骤 | 复用并补主题/能力计划，不另建一套复制关卡工具 |
| 试玩 | `WindwardRoomTrial.Capture` 冻结图/房间；`WindwardRoomPlan` 持有范围和内容hash；已有 `waveUnlocked/waveUses/initialHealth` | 这是实际初态基础，尚未与房间能力文本统一 |
| 挥旗 | `WindwardRoomChapterParticipant.PrepareAsync` 调用 `WindwardFlagActor.ConfigureArrival`；`WindwardFlagSession` 通过 `WaveUnlocked/RemainingUses/CanWave` 执行资格 | 挥旗不由模板Player Powers统一控制，必须有产品能力接线 |
| 模板Powers | `EntityAbilityDefinition.Id`、`PlayerPowerSession.CreateNewGame/Restore/Capture`、`EntityPowerSnapshot` 已存在；`PlayerPowerProgress` 是只读查询 | 可复用运行数据基础，但不能声称已经支持任意运行中解锁提交 |
| 存档 | `WindwardProgress` 当前schema2，`WindwardProgressCodec` 接受1/2，现字段未包含通用能力解锁集合 | 新进度数据需要显式迁移；不把已有存档当作含有全部能力状态 |

核对来源位于 `Assets/Game/Module/WindwardFlow/`、其 `Editor/LevelAuthoring/`、`Assets/Game/Module/WindwardPlayer/WindwardFlagActor.cs`、`Assets/Game/Module/Player/Powers/` 和 `Entity/Powers/`。这些是项目相对路径，后续按当前源码复核，不依赖旧行号。

现有连接/创建脚本及很多场景候选为未跟踪文件，不能只备份 Git 已提交内容。已有迁移与验收记录：[全主题迁移顺序](stage2-all-theme-migration-20261030.md)、[尺寸外围槽](stage2-room-sized-ports-20261030.md)、[连接界面](stage2-room-graph-ui-20261028.md)、[关卡制作](level-authoring-20261027.md)。这些记录包含各自历史范围；本方案不改变其完成率、失败项或长测试授权。若执行期间项目继续变化，以新的源码/资产盘点替换此节事实基线。

## 3. 框架与项目的执行分工

| Windward 必须持有 | 框架只提供/核验 |
| --- | --- |
| 图、节点、端口、宽口、关系编辑、连接规则、布局与产品预览 | 已有通用内容制作API、编辑现场保护、必要的底层Unity设施 |
| 能力目录、房间能力配置、解锁事件、路线校验、错误解释 | 扩展正式启用、版本/hash、模板/模块隔离 |
| 主题/相机/玩法版型、场景生成、关卡新增Skill正文 | 项目自有Skill来源的通用隔离机制（若现有安装器缺失则补） |
| 试玩初态、能力运行接线、加载范围、存档与检查点 | `IEmberLevelAdapter` 和 `EmberLevelTrialSession` 生命周期 |
| 挑战、评级、美术、旧关迁移和人工通行验收 | 不定义Windward产品业务 |

**不接入 `ember.level.room-graph`，不以 `IEmberRoomGraphAdapter` 替换当前项目窗口。** 框架中已发布的房间图能力由框架团队评估弃用/兼容退出，本项目无需先删除自己的连接图。旧 `WindwardRoomGraphAdapter.cs.txt` 样例既与本次归属不符，也未覆盖最新 `ActiveEndpoints/Anchor`、宽口和空startPort默认出生，不能直接复制使用。

项目工具正式接线依赖 `ember.level.authoring`，试玩操作额外依赖 `ember.level.trial`；它们经 `ember.level.runtime`/`ember.core` 使用原机制。FSM蓝图按实际需求独立开启，不应成为关卡试玩的额外依赖。关闭Editor扩展不修改玩家运行时的已解锁能力。

## 4. 能力模型：选择的必须是可以执行的能力

以下名称是**项目设计概念/候选命名，不是已存在API**。

| 概念 | 语义 |
| --- | --- |
| 能力目录 | 稳定ID、显示名、现有Definition或产品实现引用、支持的初态/授予/查询/恢复方式；ID不依赖中文名称或FSM节点 |
| 已装配集合 `C` | 本次冻结玩家方案中实际实现并启用的能力 |
| 永久解锁集合 `U` | 本轮游戏真正已经获得的能力；由产品进度拥有 |
| 关卡允许集合 `A` | 当前普通关卡允许使用的能力白名单；可复用Profile，但比较其规范化内容，不能只比较资产GUID |
| 实际资格集合 `E` | 正式流程为 `C ∩ U ∩ A`；资源次数、冷却、动作占用等继续额外限制能否此刻发动 |
| 路线需求/挑战说明 | 通关需用到什么及设计依据。与允许集合分开，不能因“需要能力”就自动授予它 |

能力目录区分模板 `Ability`、模板 `Skill` 和产品自有能力，避免相同字符串跨种类冲突。引用现有Definition时保留其GUID；对挥旗等独立产品实现登记明确映射，统一从同一份冻结能力计划初始化和查询，不复制第二套挥旗计数/输入逻辑。

对移动、普通跳、墙跳等当前未纳入可控能力目录的行为，先确认它是不可裁剪的基础控制还是需要受关卡限制的能力。被声明为“受限制”的行为必须有真实运行入口校验；仅禁用按钮或仅在面板打勾均不合格。公共基础能力集合也要显式定义并参与展开，避免空白名单的歧义。

无配置/待迁移与明确空集合分开表示：未配置阻止新流程的正式验收，不能回退“全能力”；显式空集合表示没有任何可选能力，仍保留已声明的基础控制。未知ID、重复/缺失引用、已关闭装配、无法施加限制的能力均报错，不能静默忽略。

旧 `_requiredAbilities` 保留原字节和文本说明，提供“旧文本→真实能力→用途（允许/通关需求/仅说明）”审阅表。不能批量按中文相似度猜映射，也不能把空旧数组直接迁为禁止全部或允许全部。新字段使用明确版本/迁移状态，先兼容读取、后显式迁移，完成验收前保留旧字段。

## 5. 普通关卡与解锁关卡的连接规则

### 5.1 普通关卡

普通房间每个有效出入口使用同一规范化能力集合。A→B直接相连必须满足 `A.allowed == B.allowed`，顺序不影响比较，集合包含关系不能代替相等。物理端口方向/占用/宽口/世界锚点校验仍然全部保留。

房间能力配置修改后，要重新验证其所有入边、出边、试玩预设和受影响路线。旧图可保存为有明确错误的制作草稿，不能把错误图当可运行正式路线；保留断开错误边、撤销、修复配置的入口，不因全图存在错误而禁止一切修复。

### 5.2 解锁关卡

解锁关卡具有明确的 `before`、授予集合 `grants`、`after` 和唯一解锁事件身份。首版建议只支持增加：`after = before ∪ grants`，`grants` 非空且不含已在before中的能力；不能悄悄移除/替换旧能力。

它的端口必须声明处于解锁前还是解锁后阶段，不能只给房间设置一个 `IsUnlock` 标记然后允许任意连线。低阶段端口接before集合，高阶段端口接after集合；同一解锁关卡可以有多个端口，但每个端口的资格与方向必须明确。

推荐运行流程：从低阶段入口进入→以before能力活动→完成指定拾取/教学目标等产品事件→由现有会话提交一次grants→开放高阶段能力和出口。**不推荐进入解锁房间立即授予。** 此触发时机是实施建议，具体触发对象、完成条件和表现由关卡制作时明确选择；编辑器计划不得把未选择的触发条件写成有效解锁。

```mermaid
flowchart LR
    A[普通关卡 A：跳跃] --> B[普通关卡 B：跳跃]
    B --> X[解锁关卡 X：完成事件后获得挥旗]
    X --> C[普通关卡 C：跳跃、挥旗]
```

示例中的“跳跃/挥旗”是能力含义示意，实际配置必须使用项目能力目录的真实绑定。

| 候选关系/行为 | 结果 |
| --- | --- |
| `{跳跃}`普通关→`{跳跃}`普通关 | 允许；还须通过物理与方向校验 |
| `{跳跃}`普通关→`{跳跃,挥旗}`普通关 | 拒绝，提示缺少对应解锁过渡 |
| A→X低阶段口，X高阶段口→B；X正确授予差集 | 结构可通过；运行中X事件前高阶段出口必须拒绝 |
| A→任意标了“解锁”的房间→B，授予内容不匹配 | 拒绝，不能只看节点类型 |
| 有A→X→B，也有A经旁路直接进入B | 拒绝旁路；存在一条正确路线不能抵消错误路线 |
| `{跳跃,挥旗}`→解锁关→`{跳跃,冲刺}` | 首版拒绝，涉及移除挥旗，不是单纯解锁 |
| 两条分支分别获得不同能力后汇合 | 按实际可达状态逐条验证；不得把互斥分支获得集合做并集冒充玩家拥有两者 |

### 5.3 双向、回环和进度保存

双向线按两个有向边分别检查。建议解锁进度 `U` 单调增加，回旧区域只按当地 `A` 限制可使用能力，不删除已获得的能力；从高阶段返回X，再从低阶段口回旧区，不重复授予、不补满资源。若产品最终希望返程在旧关也能使用所有已解锁能力，必须明确修改“严格房间白名单”产品规则，不能让实现悄悄选择另一种含义。

整图校验至少从正式入口及显式测试起点遍历“房间、入口/出口阶段、已解锁集合、事件是否完成”的可达状态，检查所有可达过渡，不只比较邻接节点名称。循环去重，状态规模设有界上限；未完成分析必须标为未验证，不能截断后报通过。房间加载依赖 `RequiredRoomIds` 只是内容依赖，不能当作可通行边或隐式解锁路线。

结构校验提供必要条件；每个实际Portal和解锁事件也必须重新检查能力资格。不能仅靠拖线检查保证运行时无法绕过，也不能把逻辑图通过当作地形/跳跃可达验收。

## 6. 单关试玩：准确施加能力，而非只显示配置

复用 `WindwardLevelAuthoringAdapter` → `WindwardLevel.CreateEntry` → `WindwardRoomTrial.Capture/Plan` → `PlayerEntryRequest` → `WindwardRoomChapterParticipant` 的正式链路。

1. **启动前解析。** 同时冻结房间允许集合、能力目录/Definition、试玩资源初态、解锁阶段/事件配置及其版本/hash。要求所需绑定在 `C` 中有效，错误在进入Play前报告。
2. **普通单关测试。** 在隔离测试进度中准备恰好满足 `A` 的资格，其他受管可选能力关闭。`E` 必须等于预期允许集合；默认正式设计测试使用可用的资源初态。全局已解锁存档、Scheme默认开放、上次试玩状态都不得覆盖本次配置。
3. **到达状态测试。** `Ready/Spent` 是次数/冷却差异，不能改变能力集合；现有 `Locked` 属于明确的负向测试/历史诊断预设。若与房间正式Profile冲突，它不能伪装成普通单关测试或正式进度路线通过。
4. **解锁关测试。** 默认从before阶段开始，实际触发事件后验证after。需要“解锁后入口”时使用明确、可达的诊断预设，不自动跳过教学事件然后宣称解锁过程通过。
5. **运行接线。** 模板能力使用已有Powers快照/资格链；挥旗使用产品Session接线，保留其唯一计数、恢复、输入清理与Action所有权。当前 `ArrivalUnlocked` 被捕获为只读到达值，运行中解锁必须增加合适的项目提交路径，不能修改运行源资产、反射写私有字段或重建玩家会话冒充授予。
6. **相邻组合。** `includeNeighbors` 只决定加载范围，不为邻居逐个生成玩家或重置能力。真实跨边时验证已解锁集合和目标房间限制；普通跨关不赠送能力/补满资源，只有解锁事件或已有明确补充规则能改变资源。
7. **冻结和恢复。** 本轮Plan继续使用冻结A；编辑B影响下一轮。重试、死亡、检查点恢复和继续游戏均按本次会话及产品保存策略恢复，不读回最新制作资产覆盖冻结状态。
8. **清理。** Stop、取消、失败释放自身会话和临时能力状态，恢复编辑场景；关闭扩展不阻断停止。沿用现有隔离存储，正式槽位不作为兜底。

试玩面板显示“所选Profile/阶段、预期资格、实际资格、资源状态”，测试既查询结果，也通过真实输入尝试发动允许/禁止的能力。仅断言Inspector布尔值不足以验收。

## 7. 解锁事件与存档

建议在Windward现有Run/Flow所有权内提交解锁：稳定grantId、目标能力ID集合、来源roomId、进度revision。重复触发、重复加载/回头路、旧会话迟到回调必须幂等或被拒绝；不得新增独立常驻“解锁Manager”。

推荐首版语义：解锁成功即计入本轮进度，普通死亡不撤销；正式继续游戏恢复最后一次成功落盘的解锁集合和事件记录，保存失败沿用现有失败/重试流程并保留内存状态。若采用其他死亡/检查点回滚规则，必须在实施前写明并覆盖测试，不能用门禁开关临时拼出相互矛盾的规则。

`WindwardProgress`/Codec需要版本迁移，处理稳定能力ID、已完成grantId及必要兼容标记；保留既有DataTypeId语义、RunId/检查点/统计/旗面与拾取数据。新schema具体数字待实现确认，不直接把当前schema2改号就当迁移完成。

旧存档没有解锁集合，不能从“当前站在哪个房间”推导全部永久解锁。提供明确旧版本迁移策略和回执；信息不足时保留旧档、提示待迁移或运行兼容路线，不默认全解锁，也不以新游戏覆盖原档。隔离试玩的临时授予绝不写入正式进度。先在候选与临时存储验证，正式存档迁移/采用另行执行。

## 8. 新增关卡 Skill 的具体职责

拟用项目Skill ID：`windward-create-room`，**尚未创建/安装**。“Skill”在这里指AI制作技能，与玩家的Ability/Skill资源分开。它调用项目创建器和编辑器，不直接修改模板快照或PackageCache，不替用户自动选择产品设计。

每次先复用可发现的项目目录/版型，只询问缺失选择：

| 必填信息 | 选择与约束 |
| --- | --- |
| 主题与所属图 | 从项目真实主题配置/现有候选读取，例如当前序章/森林/山顶；不得把名称硬编码到框架 |
| 身份与版型 | 名称、候选目录、稳定roomId、占屏宽×高、同尺寸镜头/玩法版型；复用现有资源，不覆盖已有路径 |
| 关卡种类 | 普通/解锁；普通选真实能力Profile，解锁选before、grants、触发条件和after端口阶段 |
| 出入口 | 四边位置、入口/出口/双向、同边多口、连续宽口及实际范围；不强制左右各一个，不强制十二槽 |
| 出生与连接 | 默认出生、入口到达、必要检查点分别选择；可选连接的已有关卡/端口；世界对接位置与画布排版分开 |
| 制作约束 | 使用现有的地形/机关/危险区/背景素材与镜头行为；新能力或缺失版型明确列为前置工作 |

流程按以下可恢复阶段执行：

1. **生成制作计划。** 汇总用户选择、将创建/修改的路径、能力与连接影响、缺失前置项。计划成为草稿；尚未确认的业务选择不自动填默认值。用户已明确的选择不反复询问。
2. **保存接口与能力方案。** 复用 `CreatePlan`，扩展项目请求以保存主题和能力事实；新目录/ID碰撞拒绝。将节点加入目标图时仍保留Undo，不重建旧房间。
3. **生成空内容。** 复用 `GenerateContent`；保留同尺寸镜头引用重映射和拒绝外部场景引用检查。可补齐主题素材选择，但不能复制整关地形/机关/宿主当作新空关。
4. **制作白盒。** 用现有关卡编辑器与Scene预留提示铺地形、机关和出入口；校验出生支撑/净空、危险区、端口、能力限制及解锁事件。未完成白盒只标草稿。
5. **定向试玩。** 生成与正式Profile一致的默认试玩，以及必要负向/解锁前后测试。保留旧 `CreateDefaultTrials` 的历史三态夹具，但新正式预设不能继续无条件枚举Locked/Ready/Spent冒充有效能力配置。
6. **场景美术优化。** 功能小闭环通过后再处理主题背景、装饰、光照、截图；复用现有素材制作能力。保持碰撞、世界坐标、端口、出生和运行身份，若美术改动影响它们则补受影响测试。
7. **制作回执。** 记录roomId/场景GUID、能力Profile内容、解锁事件/端口阶段、连接diff、创建/修改清单、实测与待验项。重入同一计划时继续已有阶段，不能重复创建场景/ID。

创建过程支持分阶段失败恢复：方案已保存但内容未生成要可重试；生成失败只处理本次明确创建的对象，不删除旧资产；修改期间身份/版本/hash变化则停止写入并保留草稿。每阶段使用原正式创建/保存接口，不能用批量文件覆盖绕开业务校验。

Skill维护源应归项目，与模板受管源分开记录。候选位置可在 `Assets/Game/Documentation/Windward/` 下，最终路径以框架支持的项目来源契约为准；**当前固定TemplateSkills来源并不证明这个候选路径已可被安装器识别**。缺少项目来源全链路隔离时提交框架F2，不把它装入全局公共bundle或伪造成框架模板内容。关卡工具/Skill/专属操作文档都要检查扩展、模板版本/hash和Windward模块；普通迁移接续说明可离线阅读。

## 9. 模板升级冲突后的落地顺序

### 阶段P0：保护与三方合并

先读本项目AGENTS/CLAUDE和当时实际包内规则，保留正在进行的全主题候选及验收现场。必要时使用仓库提供的模板冲突恢复流程；不要为了验证身份切换当前模板。

备份必须包含：已跟踪和未跟踪的代码/场景/资源/.meta，`Assets/Editor/EmberDeployedTemplates.json`、`ProjectSettings/EmberTemplateBaseline~`、项目配置、Skill源与安装记录、窗口/Scene未保存草稿及正式存档保护清单。旧基线取真实部署原稿，不能用当前本地业务生成替代基线。

| 冲突组 | 合并原则 |
| --- | --- |
| `WindwardFlow/Editor/LevelAuthoring`、RoomDefinition/Graph/Trial/ChapterParticipant、WindwardFlagActor | 项目权威源；保留最新创建器、尺寸/宽口、默认出生、主题、截图和所有运行修复，不用框架旧样例覆盖 |
| Player/Entity、SceneFlow、PlayerData、启动状态 | 对照旧模板/新模板/本地三方合并；保留Windward生命周期、恢复、计时、输入与所有权接线 |
| 内容场景/Room/Graph/Trial资产、Scheme、Prefab、相机、Tilemap、字体 | 保留GUID、稳定ID、原坐标与用户修改；不靠重建资源消除文本冲突 |
| 扩展默认声明与项目配置 | 项目中心审阅当前身份/绑定后保存项目组合；启用authoring/trial，room-graph不作为本方案依赖；不手改hash |
| TemplateSkills、专属文档与发现副本 | 模板更新按受管来源处理，产品技能单独保留；不把生成副本作为唯一维护源，不覆盖本地修改 |
| 部署记录/基线 | 由正式升级事务维护；不手写版本/hash掩盖冲突 |

已有0.13.0→实际确认的0.13.1属于同major.minor候选增量路径，仍必须检查真实hash、冲突和当时升级器判定。只升级框架不自动合并Assets；本产品能力功能可通过项目代码接线完成，**不要求整套模板重新部署**。如果另有模板修复需要吸收，单独合并必要差异。

P0结束先编译并验证原关卡编辑/连接/单关试玩仍可使用，形成恢复后的基线，再开始新能力功能；不能把模板冲突和玩法规则变更混成不可回退的一批。

### 阶段P1：目录绑定与普通单关真实限制

新增项目能力目录/Profile和旧文本审阅迁移；接通Powers与挥旗初态；将默认单关试玩改为Profile驱动，保留明确标识的负向预设。先用小型候选验证允许/禁止能力，暂不批量改所有关卡。

### 阶段P2：解锁关、连接检查与运行事件

在项目图中增加端口阶段和过渡校验；接入运行事件、出口资格及幂等提交；覆盖两普通关+一个解锁关及一条故意绕过的边。确认返程与资源保留规则后再扩到分支/回环，避免先全图自动修线。

### 阶段P3：创建Skill与制作流程

补齐主题/能力选择和制作计划→接口→内容→白盒→试玩→美术→回执；先完成项目调用API，再建立正式Skill源与隔离。框架来源支持未交付时保留接线草稿，不能报告Skill已正式发布。

### 阶段P4：存量迁移与持久化

逐项审阅旧能力文本/试玩预设，迁移选定候选；实现并测试进度编码兼容。保留当前全主题迁移的顺序和独有待办，批量路线/构建测试另行说明范围、耗时并取得授权。正式路线采用和正式存档迁移在验证后单列交付，不因候选通过自动切换。

## 10. 验收清单

以下均是**待实施后的验收项，本轮未执行**。

| 编号 | 场景 | 必须观察的结果 |
| --- | --- | --- |
| A1 | 普通关仅允许部分能力，含挥旗禁止/允许各一例 | 实际输入与运行资格一致；禁止能力不产生动作/效果；不影响基础控制 |
| A2 | 缺失/未知/重复能力、装配未启用、Profile未配置 | 启动前明确拒绝；显式空集合与未配置不同；无全能力兜底 |
| A3 | Ready/Spent、负向Locked、编辑配置后重试 | 资源状态与解锁集合分开；正式预设不被诊断覆盖；冻结/重新捕获行为一致 |
| G1 | 相同集合/不同集合普通关连线 | 相同通过、不同拒绝；不改原图/资产/世界坐标；Undo/Redo正确 |
| G2 | 正确A→X→B、错误授予、未完成事件 | before/after及端口匹配；事件前B出口拒绝；完成后实际能力可用 |
| G3 | 旁路、双向返程、分支汇合、回环、多入口、不可达节点 | 不跳过解锁，不合并虚假进度；重复授予不发生；分析未完成不报通过 |
| G4 | 修改Profile、移除边、旧错误图 | 关联诊断刷新；保留草稿和修复入口；未通过图不能作为正式路线运行 |
| R1 | 解锁后死亡/检查点/保存继续、重复触发 | 依约恢复U/资源/grantId；同Run；保存失败可恢复；旧会话不写新会话 |
| R2 | Single/Adjacent、跨房间加载/卸载/取消/停止 | 唯一玩家和会话；能力不因加载邻居重置；真实存储不变，编辑现场恢复 |
| C1 | 新普通/解锁关，横长/竖长、多口/宽口、无默认出生 | 计划字段实际落入资产；不覆盖旧目录；无效出生阻止试玩；默认/入口/检查点各自正确 |
| C2 | 创建中断/重复执行、源码变化、域重载 | 可恢复草稿、不重复场景/ID；失效身份停止写入；已有场景/GUID不变 |
| I1 | 扩展/模块关闭、模板或版本/hash变化 | 菜单、API、旧窗口、Skill发现与执行、专属文档一致失效；Stop保留 |
| M1 | 模板合并前后、旧存档/旧Room资产 | 原GUID/程序集/类型/布局/实际世界坐标不变；未迁移内容不被默认为新规则通过 |

每个可运行代码阶段通过Unity MCP主动请求编译，确认本轮编译/域重载和新程序集加载，读取Console后再跑相关增量测试。人工体验至少包含真实拖线/修复错误提示、计划选择、单关能力行为、解锁前后出口、回头路和美术后的可读性。静态规则通过不等于真实关卡通行或人工签收。全量、长路线和构建分别遵守当前授权。

## 11. 资产兼容与回退

保留既有 `WindwardRoomDefinition/Graph/Trial` 类型、命名空间、程序集、`.meta`、roomId、Scene GUID、截图引用和稳定端口/开口ID；只增加显式项目配置/兼容字段，不能先删除旧字段再要求重建资产。`graphPosition` 是图排版，`authoredWorldOrigin`、连接边界、spawn、内容Transform是实际世界数据，任何排版都不能联动改后者。若单独调整真实对接位置，作为场景编辑变更预览、保存和验收。

没有计划把项目Runtime类型移动到框架程序集。若确需重命名字段/类型，实施时记录序列化迁移方式和引用检查，不能把本文当作已证明兼容。

回退顺序：停止试玩并等待恢复→保留本轮新建候选/进度备份→按阶段撤回自己的能力接线和新配置→恢复旧项目窗口/预设入口→只在需要时通过UPM Manager回退包。已写新schema的存档保留原件与迁移备份，不能让旧版本直接覆盖；读取能力不足时明确拒绝。模板恢复须使用正式流程和真实旧基线，不直接覆盖 `EmberTemplateBaseline~` 或包快照。回退不删除其他任务的新场景、证据、临时测试库或用户草稿。

仅当项目侧替代行为、调用方、场景引用和迁移结果全部验收后，才评估删除旧 `_requiredAbilities` 文本字段、只服务旧预设的桥接字段或确实无调用的代码。**当前连接图和关卡创建器是保留并增强对象，不在“迁移后删除”清单。**

## 12. 本轮交付与下一任务入口

本轮完成：读取当前源码和版本/部署记录、核对职责、写入此接续方案及框架侧方案、检查文档链接。没有修改任何游戏代码、资产、模板、PackageCache、依赖版本、正式存档或Unity现场；没有创建/安装新Skill，没有运行功能测试、构建或宣称新玩法已完成。

未来接续可使用以下任务描述：

> 先读取本文件、当前AGENTS/CLAUDE及项目最新实施记录。保护已跟踪/未跟踪修改，核对实际安装包、部署基线与目标模板，按已授权范围完成三方冲突处理并恢复原功能。关卡连接和能力进度全部留在Windward，不接入框架room-graph替换本地实现。按P1→P4分阶段实现真实能力限制、解锁路线与新增关卡Skill；保存/升级/发布及长测试分别遵守本次任务授权。以新的源码事实更新本文件，保留历史失败和未验范围。

## 13. 2026-10-31 接续实施记录（进行中）

### 身份、保护与冲突

实际解析包为`com.ember`0.25.1，manifest/lock与PackageCache指纹`5fe4a59b381eaec551ceb43ef85989d437df68a3`一致；Unity实例为`Windward@14c64878d656e2e5`，6000.5.4f1。活动部署仍为platformer-2d0.13.0/hash`ff217ca17005f39519049c46a83c138b`，包内目标0.13.1/hash`466b7434d6dc8bcf6fa55141b32ccc8f`。没有执行升级、全量部署或补丁Apply，没有改写部署记录/旧基线/PackageCache。

使用当前包算法复算O/N树与五个本地目录指纹，均与用户日志完全一致；重新调用正式Preview取得的日志仍只有五个GUID冲突。八个文件中O=N，故五个资源单元均应选择KeepChild，完整保留本地内容和GUID；无需改写这些文件。**这是冲突取舍完成，不是更新事务完成；项目中心仍为未提交状态。** 后续源码、资源或Skill变化会使旧plan失效，若另获应用授权，必须最后重新预览逐项核对，不能复用本次plan。

完整盘点记录在`.utmp/level-ability-progression-20261031/`：起始Git状态128项修改、24项删除、20,105项未跟踪；30,855文件/1,091,972,337字节指纹，潜在修改目标、技能及部署基线共2,484文件已复制并逐字节SHA256校验。该备份不是完整全量部署快照，不能据此执行全量部署。恢复MCP后确认当前B02Candidate场景与已打开窗口均未报告未保存修改，未丢弃草稿。五组本地GUID在Assets中各有唯一meta拥有者，旧模板GUID没有残留序列化引用；这不是运行引用验收。

最新ConnectionClosure候选的25项长测试、新构建/限定Player仍暂缓，本次未启动该批。原92项和旧构建证据仅保留原范围。

### 已确认产品选择

用户在本次对话明确采用D10语义：完成关内指定事件才授予；本轮解锁死亡不撤销；返程按当地白名单限制但保留已获能力；新轮重置；继续游戏恢复最后成功保存的解锁；旧档保留并标为待迁移。触发对象逐关明确。此确认不授权正式槽位迁移或正式路线采用。

### P1 当前源码与验证边界

新增`WindwardAbilityProfile/Plan`，用实际Ability/Skill资源引用及独立`windward/flag-wave`绑定允许集合，区分缺少Profile与明确空集合。普通基础控制v1明确保留移动/地面跳跃。捕获时校验装配引用与Enabled，冻结稳定身份；初始快照关闭未允许Powers并开启允许项，恢复提交重新施加冻结限制，保留次数/CD。挥旗沿用原Session的到达装配和唯一计数。

RoomDefinition保留旧`_requiredAbilities`并新增Profile引用；旧预设缺省识别为`LegacyDiagnostic`，明确警告不属于Profile能力验收。新创建器默认只生成Profile Ready/Spent，未选择真实Profile时拒绝生成。新图窗口提供Profile引用和预期资格显示。跨能力差集/解锁尚未接入，当前Profile组合测试保守要求图内集合相同，不能用它冒充P2完成。

已通过一次主动编译与新类型/MVID加载核对：Runtime`276fefce-85da-4fdf-96ad-37a17e8d2ef4`、Editor`bfb55b57-5961-4fee-93e1-eaf978ac6a10`，随后Console无错误/警告；8项[定向API检查](evidence/level-ability-progression-20261031/p1-static.json)通过。后续短验收器修订须重新确认新Editor程序集，不能复用此MVID宣称最新源码已加载。

两项隔离候选位于`Assets/Game/Development/Windward/LevelAuthoring/Ability20261031`，保留原内容场景/roomId/GUID，独立复制玩家方案与Powers，仅测试副本启用air-jump。原方案中air-jump被禁用，首次创建Allowed被正确拒绝；保留已创建Denied后续接，没有删除旧资产。新Profile分别为空和`{ability/air-jump,windward/flag-wave}`。首次两项输入验证均在等待正式Main/隔离存储超时，frames为空；[R1原失败及清理](evidence/level-ability-progression-20261031/input-r1-startup-failure/)保留，**没有输入行为通过证据**。已修订短验收器，使后台运行和Game焦点设置提前到等待就绪之前，最新编译/复验仍待核对。

首次正式试玩前发现项目尚无扩展组合/默认声明，可选集合为空。通过`EmberExtensionProject.Save`正式事务启用authoring/trial及依赖；框架room-graph保持关闭，没有开启蓝图作为试玩前置。配置变化不是能力解锁，也未推进模板业务部署版本。

### P3、P4准备与未完成事项

实际0.25.1已提供正式项目Skill协议`Documentation~/manual/project-ai-skills.md`，维护源为`ProjectSettings/EmberProjectSkills/`。已新增`windward-create-room`源与schema3 catalog，UTF-8无BOM，`skill-creator`格式验证通过。仍需完成Windward模块范围登记、正式预览/同步、执行guard与关闭条件验证；**尚未安装发现副本，不能称Skill发布/执行链完成**。创建器主题/解锁制作计划、解锁事件和进度持久化尚未实施。

对最新ConnectionClosure32个房间输出[旧能力文本逐项审阅表](evidence/level-ability-progression-20261031/legacy-ability-review.json)，保留原始YAML片段与文件SHA256；未自动把空数组或中文名称迁为白名单，未改写这些房间。P2路线分析候选仅在`.utmp`，没有接入运行源码。进度仍为schema2，没有修改正式存档或自动采用任何路线。

回退时先停止本次试玩并等待原场景恢复，再对照`.utmp/level-ability-progression-20261031/before/`与`p1-writes.json`只撤回本次写入且未被外部再次修改的源码；本次新候选、Profile、Skill源和失败证据先保留。扩展组合通过项目中心公开事务恢复，不手写hash；不要以Git reset/checkout覆盖原有大量未跟踪/修改内容，也不清理正式或隔离存档。

### P1实测及P2继续实施（覆盖上文进行中状态）

P1两项实际输入现已通过，原始成功帧及清理在[input-r5-success](evidence/level-ability-progression-20261031/input-r5-success/)，[摘要](evidence/level-ability-progression-20261031/p1-input-summary.json)：禁止用例22帧，仍有普通jump/fall，air-jump开放始终false/次数保持1，挥旗生成0；允许用例23帧，实际进入air-jump与windward-flag-air，air-jump次数1→0、挥旗生成1。两次均使用各自Library隔离库，恢复B02Candidate且场景不脏；当时Runtime MVID`276fefce-85da-4fdf-96ad-37a17e8d2ef4`、Editor`f19c0a8f-adc5-4192-a290-d5e38829786c`，最后Console0错误/警告。自动输入结果不等于人工体验签收。

用户已明确授权“这两项及必要启动诊断”，不包含此前25项矩阵或构建。失败轨迹保留：R1计时包含域重载，R2/R3及R4分别保留；R4启动记录显示Main资源加载单次主线程停顿约50秒，第55秒刚开始Gameplay加载，故随后将输入验收器启动预算限制在最多180秒，输入观察仍为2.2秒。没有通过伪造就绪、跳过Main或写正式存储取得成功。

P2已由离线候选推进到项目源码：新增冻结`WindwardRoomAbilityRoute`与Flow拥有的`WindwardAbilityRun`，区分before/after端口、明确grantId和授予差集，局部普通连接比较完整规范化集合；有界状态分析保留各分支的U与事件集合，分别处理反向边、回环、多入口及不可达，达到上限明确失败。新增明确接触事件`WindwardRoomUnlockZone`，运行时重新检查当前玩家、内容、会话和事件身份；高阶段出口同时需要能力与对应事件提交，实体碰撞门禁也要等待目标内容实际加载。

P2首版主动编译成功并加载Runtime`14d4712d-98ff-49a9-8a73-c891b4357b3c`、Player`873124da-9017-4150-9a33-19225f35e2ce`、Flag`03d3a078-2978-477a-8cb8-7643c58478e8`、Editor`554bbccb-8b3e-41a7-b8a5-406e6f5bfaed`，随后Console0；[27项定向元数据/状态检查](evidence/level-ability-progression-20261031/p2-static.json)通过，包含不同集合旁路、错误差集、缺事件/阶段、幂等、返程不撤销U、分支不虚假求并集、相同U不同事件的汇合状态、重复事件ID、循环去重、入口资格与分析上限。**这些不是实际门禁碰撞、事件拾取或连接通行通过。**

随后针对共享运行接线回归P1时，发现章节参与者先于玩家提交的真实顺序；新代码曾在章节Start提前读取Controller，产生[p2-player-order-failure](evidence/level-ability-progression-20261031/p2-player-order-failure.json)并恢复现场。已改为先订阅现有SessionCommitted，再在玩家提交后施加资格和创建门禁；资格/门禁施加异常会停止玩家，不能由观察者异常吞掉后继续无门禁运行。验收器也新增启动自行失败退出时的失败回执及程序集MVID记录。此修订仍须最新编译和两项实际输入回归确认，不能沿用P1旧成功作为新共享代码通过。

P2目前资格只在同一Flow/Run内保留；进度仍为schema2，尚未编码通用解锁集合。对于带Profile的存档恢复，当前明确拒绝并保留原文件，而不是按房间白名单推导永久解锁。P4完成并验证Codec及迁移之前不得采用为正式存档路线。P3仍只有已验证格式的项目Skill维护源；尚未登记/同步发现副本，创建计划的主题/解锁完整流程仍待实现。

本批备份另有`.utmp/level-ability-progression-20261031/p2-before/`，新增文件与后续补丁需对照本批实际差异撤回；不将平铺备份当作整项目恢复脚本，不触碰包、部署记录及旧基线。


### 最新两项回归收束、P2通行候选与P3制作计划

已修复章节先于玩家提交的初始化顺序，并完成用户授权的两项实际输入回归。[原始帧与恢复](evidence/level-ability-progression-20261031/input-p2-order-fix-success/)、[摘要](evidence/level-ability-progression-20261031/p2-input-regression-summary.json)：禁止用例23帧，普通jump/fall存在，air-jump关闭、次数1、挥旗0；允许用例40帧，实际air-jump和windward-flag-air、次数1→0、挥旗1。此批Runtime `3f1a2892-fa8b-4076-8a07-281539f3e036`、Editor `3971015b-4910-4cc0-9e53-5ee9ba3825c8`，退出后Console0错误/警告。两份隔离库保留，均恢复B02Candidate、不脏、无活动试玩。旧P1成功与P2启动顺序失败未覆盖或删除。

P2定向元数据/状态检查增至[29项](evidence/level-ability-progression-20261031/p2-static.json)，通过；首版27项另存first27。新建`AbilityProgression20261031`三房间碰撞白盒，使用原创建器生成新内容场景；[身份](evidence/level-ability-progression-20261031/p2-fixture-identities.json)与[官方预检](evidence/level-ability-progression-20261031/p2-fixture-preflight.json)保留，预检诊断为空。A和X-before为空集合、X明确授予挥旗、B允许挥旗；X的x50/y1.4接触标记需要主动跳起接触，地面路过不触发。封闭出口外区域只属于新诊断白盒，不改旧房间。该候选主要用于实体碰撞诊断，未美术化、未正式采用。

`WindwardProgressionAcceptance`只经显式Start运行：启动预算180秒，实际通行预算55秒，驱动真实方向/跳跃/挥旗，检查未解锁阻挡、唯一接触提交、到达B、同一Session返程、当地禁用与U保留，结束恢复输入设置和隔离现场。首次编译遇到Key常量遮蔽InputSystem枚举，已改InputKey别名。**新通行验证不属于此前两项长测试授权，已单独提出范围/5–10分钟及重载不确定性，尚未运行；必须等待明确答复。** 不默认启动旧25项矩阵。

P3新增项目`WindwardRoomProduction`，登记`windward.level-authoring`模块范围，Options可保存主题、真实before/after/grants、稳定事件、触发对象方案、端口和连续宽口；内部复用原CreatePlan，生成/试玩仍用原Creator。已保存RoomDefinition作为续接计划，不因目录已存在而重建。计划、空内容、试玩预设及后续阶段以追加JSON回执保留；whitebox/runtime/art/handoff要求已有docs证据，回执不判定验收。三房间新候选实际走此入口，制作回执位于`docs/implementation/room-production/`。

核对PlayerEditorAccess的O/N差异发现当前L=O缺模块登记；仅将N中的`RegisterModuleScope("platformer.player",...)`最小接线合入本地，保留原窗口与试玩逻辑，没有整体覆盖N。修改前已额外复制并校验107个Skill源/发现副本和该脚本到`.utmp/.../p3-before/`。官方[最新Skill预览](evidence/level-ability-progression-20261031/skill-preview-after-player-scope.json)无错误：四项关卡技能源可用；四项Player技能因FSM蓝图扩展未启用而拟退出发现；项目Skill拟安装。**未应用该同步，未开启蓝图来绕过条件，现有发现副本保持不动。** 这不是项目Skill已安装或完整制作流程验收。

保护复核30,855个原文件，缺失0；原场景、meta、模板基线及既有Skill文件未改写。除预期源码/文档外，两个原有未跟踪字体asset字节发生变化（DefaultLightSans与生成的DingTalk-JinBuTi SDF），归因尚未确认；保留当前文件并在`.utmp/.../observed-font-current/`额外复制，前后SHA记入`observed-font-changes.json`，不按Git旧版覆盖它们。进度仍schema2；P4及正式迁移/路线采用均未执行。

本批最后新驱动及Player范围编译已收到完成事件，新Editor `243309c9-1295-4867-9f40-e406a8060beb`已加载、driver类型存在、编译/更新false、scriptCompilationFailed=false、原场景未脏。最终Console读取仍须收束后追加结果。后续P2实测获准前不启动；P4继续在P2通行确认后推进。

回退：先停止当前试验并等隔离恢复；按before与p2-before/p3-before逐文件核对，只撤本任务改动。新增候选、制作回执、隔离存储、失败/成功记录及字体当前副本先留存。未应用模板或Skill事务，无版本推进可回退；不要恢复整个工作区、重建旧房间或更换GUID。

最终Console复核完成：最新驱动及模块范围编译后的Console为0错误/0警告；项目Skill维护源格式验证通过。没有启动新的通行测试或同步事务。


### 2026-10-31 A→X→B定向通行授权及实测收束

用户明确授权本次A→X→B定向通行及必要诊断，继续保留原修改与全部证据；授权原文记录于[p2-traversal-authorization](evidence/level-ability-progression-20261031/p2-traversal-authorization.json)。不包含旧25项矩阵、构建、正式存档迁移、正式路线采用、包升级/模板应用或Skill同步。

第一次运行在输入观察前失败：验收器误认为章节参与者与Flow.Active的Life位于同一GameObject。正式创建器实际将章节挂在Scope、Life挂在玩家；同时发现产品解锁提交存在相同GetComponent假设。已改为由章节核对其显式绑定Life及共享Flow能力会话的同一实例，仍要求当前会话可提交、RunId正确、章节已启动且未关闭。验收器在玩家所属宿主场景查找唯一章节。没有移动场景对象或修改旧接线。[首轮结果](evidence/level-ability-progression-20261031/p2-traversal-20261031T0232113860090Z.json)及清理、诊断均保留。

第二次实际从A进入X，在持续右输入下被挡在x=58.985，Crossings=1、UnlockCommits=0、events空、挥旗生成0。接触步骤因驱动在反向后滑到x≈47，离开原触发对象水平范围而失败。只调整验收器为短按/松键/等待制动，确认进入原范围后执行普通跳跃，并补录vx和排队键；没有扩大或移动触发对象，没有直接调用授予或改Transform。[第二轮完整帧](evidence/level-ability-progression-20261031/p2-traversal-20261031T0241151172733Z.json)和诊断保留。

第三次完整通过：[原始105帧](evidence/level-ability-progression-20261031/p2-traversal-20261031T0250568173263Z.json)、[摘要](evidence/level-ability-progression-20261031/p2-traversal-summary.json)。实际输入观察约19.2秒，不含此前域重载/正式启动等待。未解锁门禁持续挡在x=58.985；X中普通跳跃在x≈51.105/y≈0.720接触明确对象后首次提交fixture-wave-contact，U与实际允许集变为{windward/flag-wave}，提交计数1；随后实际通过X→B并输入挥旗，生成1；再经B→X→A完成总计4次跨关。返程A时U及事件仍保留，实际/预期允许集均为空、WaveUnlocked=false，再次J输入没有新增挥旗。所有记录样本的预期与实际允许集一致；每个驱动tick均断言同一玩家和同一挥旗Session。次数仍由原Session的落地等规则处理，不能将此结果解释为永不补充资源。

本批所有代码修订均主动经Unity MCP请求编译，并核对完成/新API和MVID后读取Console再启动。成功实测Runtime `d5b96e55-4db2-4b2d-8a16-be11c355a027`、Editor `b35c1b24-256f-4619-8546-73f4da275bd4`；相关完成事件与加载证据另存。结束后play/changing/trial/driver/cleaning/pacingOverride均false，恢复原B02Candidate且isDirty=false；最终Console0错误/0警告。独立存储Library/PlayerFormalAcceptance/eff9389393e54aac846dec9b4ef8d528保留，两次失败的隔离库与所有旧证据亦保留。

[本轮保护复核](evidence/level-ability-progression-20261031/p2-traversal-protection-after.json)对比授权后491份WindwardFlow/WindwardPlayer源码与诊断候选文件：无缺失，仅两份归属检查源码和验收器符合预期地变化；候选场景/资源/meta字节均未变。修改前字节分别留在`.utmp/.../traversal-owner-fix-before/`及`traversal-navigation-fix-before.cs`。不回滚既有修改、字体或其他草稿。

该结论仅覆盖本次A-X-B实体门禁、接触提交和同会话返程链路。分支/多入口/回环等仍只有此前29项元数据/状态检查证据；死亡、新轮、继续/保存语义及正式存档迁移未在本批验证，P4仍未实施。自动输入不代表人工体验签收。P3源/模块/计划已有接线，但官方发现同步仍未应用。模板更新事务仍未应用、业务部署仍0.13.0。

回退先确认试玩完全停止、原场景恢复，再对照本批字节备份和SHA仅撤回本任务对两个归属检查文件及验收器的差异；保留全部候选、隔离库、成功/失败帧及诊断。不要整目录恢复、清理旧资产或改GUID。


## 14. 2026-10-31 P4持久化实施（进行中，尚未全链验收）

用户同意先完成P4的隔离保存/继续小闭环，再推进P3安装与存量审阅；随后明确授权本批10–20分钟预计范围的生命周期验证及必要诊断。范围与授权见[测试计划](evidence/level-ability-persistence-20261031/lifecycle-test-plan.json)和[授权原文](evidence/level-ability-persistence-20261031/authorization.json)，不扩展为旧25项矩阵、构建、正式存档迁移、正式路线采用或模板应用。

新增WindwardAbilityProgress值保存U、已完成事件和已进入图的规则签名，仍嵌入原WindwardProgress/组合Codec/唯一保存事务；没有第二套存档管理器或存档文件。Profile新轮正式准备后投影为schema3；schema1/2仍可读并标记AbilityMigrationPending，旧档进入Profile路线会在加载前明确拒绝，不按房间推导解锁。规则签名只绑定稳定小关身份、能力集合、事件、端口阶段和连接，不绑定美术、图排版或实例排列；已进入的同一小关集合若规则改变，则保留存档并拒绝静默套用。尚不代表任意新旧图迁移方案已完成。

Flow保留同一运行对象供章节使用，解锁先验证可序列化候选再发布；产品普通编辑提交只采用权威能力投影。继续游戏按成功读取的磁盘记录重建U/事件，覆盖遗留的未保存内存状态；新轮清空能力运行对象，重开失败回滚恢复旧对象。新轮确认文案列明能力解锁会清空。次数/CD及临时动作仍归原玩家Session，本记录不宣称新增资源持久化语义。

首批主动MCP编译加载schema3后，14项[内存Codec/深拷贝/规则兼容检查](evidence/level-ability-persistence-20261031/p4-codec-checks.json)通过；最后一次加强了非空完成历史的独立复制断言。覆盖schema3往返、旧schema待迁移、未来schema拒绝、缺presence/重复ID/无效签名拒绝、规则/排版区分、事件缺能力不自动补发、新轮清空与历史保留。该证据不是磁盘生命周期通过。

[首轮P4实测](evidence/level-ability-persistence-20261031/p4-lifecycle-20261031T0315480458006Z.json)完成实际A-X-B后，确认内存已解锁而磁盘仍为空；注入Draining拒绝保存后，内存保留、失败可见、磁盘不变。随后放弃未保存会话的退出未完成。原Player退出流程会Drain所有未处理保存结果；验收器补充先明确验证该保护，再只确认已经记录并核对的唯一人为拒绝票据，其他失败不确认；生产保存保护未改。首轮结果、诊断、清理和隔离库保留。

[第二轮P4实测](evidence/level-ability-persistence-20261031/p4-lifecycle-20261031T0325348574487Z.json)通过18条断言（另有一条处理票据的观测回执）：旧磁盘恢复确实覆盖未保存U、再次实际接触解锁、成功保存并读回、A房间公开生命值归零触发的正常死亡恢复保留U、回菜单继续后A实际挥旗被禁用。随后继续游戏后的高出口移动超时，故整体未通过；没有实际新轮重置通过证据。该步骤当时只提交一次方向状态且缺少过程采样，超时原因尚未核实，不能断言门禁错误或输入错误。242帧、所有断言、失败堆栈和隔离库Library/PlayerFormalAcceptance/6173bc0449ce4ad0858c3cf0f82ef012保留；清理回执恢复B02Candidate且未脏。

进一步源码核对发现创建器使用roomId.default作为默认出生ID，章节归属表却只识别显式检查点和旧legacy/entry。已补精确ID映射，不猜最近房间、不改出生坐标或GUID。下一轮将从B触发死亡，验证回到A后CurrentRoom/CheckpointRoom/实体位置及白名单一致，并以逐帧持续方向输入和位置/速度/输入/门禁采样诊断高出口。诊断数据保存标量，避免Unity向量递归序列化；过渡期无玩家时单独记录。

**最新默认出生映射与加强驱动尚未完成Unity编译验证。** 保存后，MCP本地HTTP服务127.0.0.1:8080不可达，execute_code显式编译和refresh_unity编译请求均在传输阶段失败。已按包规范立即提示手动触发编译和恢复MCP；用户回复“正在处理”。仍按30秒间隔、最多10次有界重连；当前计数与后续状态以`.utmp/level-ability-persistence-20261031/resume-current.json`为准。恢复后必须显式MCP编译、确认新API/MVID和完成、读取Console，再复跑；不能用此前Runtime d0284478-1de8-42b0-b40b-5a732ef822b5 / Editor e8c7a82d-a0a7-44f8-9772-9697fbcc594a宣称最新修订已加载。

保护：阶段前494份当前源码/配置/项目Skill源与候选已复制并SHA256核验，Git状态另存；[阶段后保护复核](evidence/level-ability-persistence-20261031/protection-current.json)无缺失，7个预期既有脚本变化，旧候选场景/资源/meta与项目Skill源未改。两份新C#及meta保留，旧存档/测试库/全部已生成结果未清理。PackageCache、旧部署基线、业务部署记录和正式路线保持原样；未应用Skill同步。

回退先停止并确认隔离清理，再对照`.utmp/level-ability-persistence-20261031/before/`与后续局部备份逐文件核对，只撤本批差异；保留schema3隔离记录、失败结果、14项检查和源码快照。不要将旧版本直接用于覆盖schema3记录，不恢复整个目录，不清理旧修改、房间或GUID。P3发现安装、存量能力采用和正式迁移仍待后续阶段。

P4本轮最终阻塞记录：MCP HTTP初始请求失败后，按每次至少30秒间隔重试10次均失败，已停止依赖MCP的操作；没有重置计数或继续盲目请求。用户已回复“正在处理”。本次未完成最新修订的Unity编译验证；请在Unity中手动触发编译，若仍报错请保留首条及完整堆栈。恢复后先核对真实编译/现场状态，再经MCP显式编译和确认，继续同批已授权P4，不重复询问该范围授权。[当前摘要](evidence/level-ability-persistence-20261031/progress-summary.json)与.utmp本阶段resume-current.json为接续入口。正式迁移/路线/Skill同步仍未应用。


## 15. 2026-10-31 P4本批限定生命周期验证完成

本节覆盖第14节的HTTP阻塞和部分验证状态；此前失败、代码阶段和回退证据继续保留。用户确认MCP恢复并手动编译后，重新固定Windward实例和项目根，核对原B02Candidate未脏、无活动试验；通过MCP补发显式编译请求，取得新的完成标记及已加载Runtime `8cb0b419-01f8-41c8-892c-5382d225656a` / Editor `f6e488dc-d38d-490c-bf0d-62ed129b6131`，非编译/非更新、无编译失败，随后Console0。见[恢复编译证据](evidence/level-ability-persistence-20261031/recovered-compile-proof.json)。未依赖手动编译本身宣称自动验证完成。

第三轮使用加强观测验证B死亡后回A，已通过20条断言；但继续后的实体通行仍停在x≈59.480，方向输入x=1、时间倍率1、当前X预期/实际能力一致、四个运行门禁均为disabled、无章节错误/资格拒绝。[第三轮完整结果](evidence/level-ability-persistence-20261031/p4-lifecycle-20261031T0352565527132Z.json)及[诊断](evidence/level-ability-persistence-20261031/third-lifecycle-diagnostic.json)保留。由此排除本次方向未送达和资格门禁仍锁定；接缝端面是当时待验证的制作假设，不作为已证明的通用框架缺陷。

只在本任务新建的诊断X内容追加x60处缓坡碰撞盖片，沿用项目已有端面遮盖的制作几何方式，最多高出平地0.04；没有改玩家体积、移动参数、通用Motor、旧房间或包源码。原12个Transform逐一比较未变，Scene GUID `c45e980dc5ad66549a81f58627857b29`及meta字节保留，修改前scene/meta在`.utmp/level-ability-persistence-20261031/before-diagnostic-seam/`。形状及范围见[场景制作回执](evidence/level-ability-persistence-20261031/diagnostic-seam-authoring.json)。资源经MCP刷新后官方预检无诊断、Console0；本批没有C#改动，因此继续采用已核验程序集，不把资源刷新冒充新代码编译。

第四轮本批全链通过：[完整结果](evidence/level-ability-persistence-20261031/p4-lifecycle-20261031T0402432273698Z.json)、[权威摘要](evidence/level-ability-persistence-20261031/p4-lifecycle-summary.json)。27条生命周期断言通过，245帧实际输入记录跨两次重新获得能力的小闭环，40条后续移动观测；所有已采样预期/实际允许集合一致。

- 实际接触解锁后，磁盘仍为上次成功保存的空集合；Draining人为拒绝保存不撤销内存解锁，也不改写磁盘。
- 原退出事务确实阻止未处理的拒绝保存票据；记录并仅确认本测试注入的唯一拒绝后，经原退出事务放弃未保存会话。继续游戏读取磁盘，覆盖仍在内存中的未保存解锁；随后再走实际输入/接触重新获得能力。
- 普通产品编辑不能改权威U/事件，过期副本被拒绝；原保存/读取事务成功往返schema3，保留原RunId和精确集合。
- 实际移动进入已获资格的B，再通过公开生命值归零触发原死亡恢复。恢复到A的实体位置、CurrentRoom、CheckpointRoom和当地能力限制一致，U/完成事件仍保留。该步骤不是危险区碰撞输入验收。
- 保存回菜单并继续后，A实际挥旗被禁止；持续实际右输入通过X高出口进入B，实际挥旗生成1，无重复接触授予。此闭环在新增诊断接缝条件下通过，不推广为存量地图全部接缝已解决。
- 经既有确认和原子重开事务，RunId从旧轮变为新轮，磁盘及内存U/事件清空，新轮A仍受当地限制；最后保存回菜单并完成试验清理。

结束后再次通过MCP确认play/changing/trial/driver/cleaning/pacingOverride均false，编译/更新false，无编译失败；原B02Candidate恢复且isDirty=false，最终Console0错误/0警告。成功隔离库Library/PlayerFormalAcceptance/9ab1e1461e134293b49cd541da470cd2保留。四轮P4隔离库全部另复制到`.utmp/level-ability-persistence-20261031/storage-evidence/`，逐文件SHA256与原件核对，见[存档证据清单](evidence/level-ability-persistence-20261031/storage-evidence-manifest.json)。没有清理旧测试库或正式存档。

保护终检：[494份阶段前文件](evidence/level-ability-persistence-20261031/protection-final.json)无缺失，预期变化为7份脚本及本任务新诊断X场景；旧候选其他资源、原meta和项目Skill源未变。两份新增C#及meta和所有局部修改前快照继续保留。P4前已有修改未按Git旧版覆盖，也未改写旧基线/部署记录；业务部署仍0.13.0，模板和Skill事务未应用。

身份覆盖说明：本次诊断宿主实际沿用序列化`prologue/entry`，由原legacy回退归属起始A；新增`roomId.default`兼容分支已编译，但本次不能据此宣称所有创建器/宿主命名组合都经过运行验收。创建器的EntrySpawnId元数据和实际宿主基线命名需在P3制作闭环继续审阅，不能重命名旧保存ID来凑一致。

本批完成范围为新隔离A-X-B路线的失败保存/继续、成功保存/继续、当地实际输入和通行、B死亡回A、本轮解锁保留及新轮解锁重置。14项此前内存Codec检查仍只代表其范围；没有整进程冷启动续玩、旧档正式迁移、所有分支/多入口的实体通行、危险区碰撞或人工体验签收。旧25项矩阵、构建、正式路线采用、Skill同步、升级/部署、提交发布均未执行。后续阶段仍为P3正式项目Skill发现安装/guard/制作闭环及逐批存量审阅。

回退先确认试验已完全停止，保留schema3隔离记录和全部结果。按`.utmp/level-ability-persistence-20261031/before/`及后续局部备份核对七个脚本的本批差异；新文件先留存再撤出编译范围，勿覆盖后续外部修改。若需撤销诊断盖片，核对当前X场景仍为本批hash后使用before-diagnostic-seam单文件备份，meta/GUID保持不变，不重建房间。旧代码不应直接覆盖或回写schema3记录；不做整目录恢复或Git reset/clean。

## 16. 2026-10-31 P3项目Skill安装、guard及限定制作闭环

本节覆盖此前“P3未安装/仅维护源”的状态；P1/P2/P4历史失败及其验证边界继续保留。用户授权P3正式安装、guard和创建器制作，并另行明确授权本批Single Ready/Spent长试玩及必要诊断。未执行包升级、业务模板部署或原五组冲突的Apply，未采用正式路线或迁移正式存档。

### 官方同步及既有Skill影响

同步前已将当前389份相关源码、项目Skill源、全部发现副本/安装记录、模板Skill源、部署记录、依赖清单与接续文档复制到`.utmp/level-skill-installation-20261031/before/`，逐文件SHA256校验；Git状态单独保存。先取得[官方预览](evidence/level-skill-installation-20261031/official-preview-before.json)，Errors为空、NeedsBackupConfirmation为false，再调用Core公开SyncCurrentTemplateSkills正式事务。同步中MCP短暂断开，先查询实际结果，没有重复提交事务。

正式安装`windward-create-room`项目发现副本，安装记录schema v4，ownerKind=project/projectId=windward/revision=0.1.0。**项目Skill实际绑定业务platformer-2d 0.13.0及旧业务hash；0.13.1只属于独立模板Skill来源基线**，不把预览显示的来源版本当作业务升级。四个关卡素材Skill更新绑定；四个依赖未启用FSM蓝图的玩家Skill（add-attack/add-state/replace-animation/tune-feel）按官方计划移出发现目录，共23个文件。其维护源与逐文件备份仍保留，没有开启蓝图来绕过条件；其他原有Skill保持。官方事务备份另见`.utmp/ember-ai-skills/2fa3626a32cd4f05bd823843e7241da1/`及后续项目源修订事务。具体所有权、扩展条件与来源hash见[安装影响清单](evidence/level-skill-installation-20261031/installation-impact.json)。已载入的旧AI会话内容不能即时撤回，后续发现列表以新会话及每次执行guard为准。

项目源仍只维护在`ProjectSettings/EmberProjectSkills/`。正文改为调用受guard保护的Production入口；源修订经过再次官方预览/同步，没有手写安装记录或hash。UTF-8无BOM；`skill-creator`的quick_validate以Python UTF-8模式实际通过。首次本机默认GBK解码失败是校验器环境问题，保留执行事实，不因此改文件编码。

### 制作入口及新关默认出生

`WindwardRoomProduction`新增统一RequireExecution，以及包装原创建器的GenerateContent/CreateDefaultTrials；CreatePlan与WriteReceipt也在写入前调用官方Core guard，返回非空或抛错即停止。原创建窗口新增可序列化的主题、真实Profile、解锁事件/触发计划、端口阶段及槽/宽口选项，调用Production.CreatePlan，保留原Graph/Board/创建器。原创建器新增可选的创建前配置回调：完整接口计划在内存对象上校验通过后才创建目录和资产，错误计划不留下部分落盘资源。

修复创建器EntrySpawnId只有元数据、宿主实际仍用旧prologue/entry的问题：WindwardLevel在进入请求中把声明ID捕获进冻结WindwardRoomPlan；Windward场景参与者在Player入口基线已初始化后、Flow绑定前，用冻结ID建立本次新入口基线并更新房间归属。**有保存记录的进入分支完全沿用保存的Checkpoint，不改旧保存ID；非小关宿主不受此章节接线影响。** 本批实际验证是新默认出生入口，不扩大为所有显式端口/检查点进入组合已验证。

[12项guard检查](evidence/level-skill-installation-20261031/guard-checks.json)通过：真实Core上下文允许已安装Skill，未安装ID拒绝；对维护源和发现副本分别做同步、有界的字节变更后，Core及Production在创建目录前拒绝，finally逐字节恢复，最终预览无待变更。模块/扩展缺失使用真实已安装身份的只读门禁负向条件；反射只读取内部EnabledScopes，没有改注册表或绕过guard。**未实测关闭Windward模块后的自动撤回/重新安装生命周期**，不能把该只读负向当作此项通过。

### 独立制作候选与编辑期验证

新候选在`Assets/Game/Development/Windward/LevelAuthoring/SkillProduction20261031`，[制作计划](evidence/level-skill-installation-20261031/production-plan.md)与[身份回执](evidence/level-skill-installation-20261031/creator-candidate.json)保留。roomId=`wwr-authored-fd20388ee991458dba0ff1e41fbdaf26`，Scene GUID=`9d01c8c668b2d6547b5f16fa9d3f439e`。1×1屏、边界(140,-12.75,40,23)、默认出生(143,-2.34)，允许集合仅真实挥旗Session；没有解锁事件或外部连线，12个外围槽禁用。新场景只复制原同尺寸镜头及空Grid/Tilemap，后续制作连续地板并复用既有Tile图片；没有重建旧场景、改旧GUID或用图排版移动世界坐标。

创建脚本首次误把此挥旗起点声明为正式空能力新轮入口，路线校验正确拒绝“起点要求尚未获得的能力”。保留当时已保存Room/Content，从原计划续接隔离诊断Graph及四份默认点预设，未重建房间，也未降低正式路线入口校验。此候选不是新正式路线。

[16项创建器检查](evidence/level-skill-installation-20261031/creator-checks.json)通过：重复内容/预设拒绝覆盖、运行回执要求已保存docs证据、错误槽计划在目录创建前拒绝、四份预设精确声明default ID且进入后冻结不随源修改、四份官方项目预检均无诊断。它们是编辑期检查；实际输入另列下文。

每批脚本都主动经MCP请求重编译，等待完成标记及新API/MVID加载、非编译/非更新与无编译失败后读取Console，再启动验证。中间一次测试代码使用不可访问的EnabledScopes导致动态代码编译拒绝，改为只读反射后执行成功；没有改PackageCache。试玩驱动的过时FindFirstObjectByType警告已改为在明确宿主Scene内取唯一章节。最后一批Runtime `6fa9ef1d-99b9-44ed-9e8e-4a4be424a6cb`、Editor `f11bc064-fe23-4676-8d34-42d5573213b8`，证据见[最新编译](evidence/level-skill-installation-20261031/phased-compile-proof.json)，随后Console0错误/0警告。

### 实际输入、失败证据和收束

新增显式启动的WindwardProductionAcceptance，沿用原正式Main/工作台隔离存储、唯一玩家及冻结生命周期，不读取正式槽位兜底。前两轮失败均保留：第一轮玩家实际右移约4.34米后被正常挥旗反冲带回，测试器错误地仅按最终净位移判断；第二轮每帧约0.2–0.3秒，跨过测试器0.15秒短按窗口，跳跃/挥旗输入未送出。没有据此改游戏参数或碰撞。驱动改为持续发送输入并按真实状态推进，每阶段有超时；Spent先在任何跳跃落地补充之前尝试挥旗，以免误判已有补充语义。

第三轮[Ready原始结果](evidence/level-skill-installation-20261031/creator-input-20261031T0447593687592Z-0.json)11条断言/19帧通过；[Spent原始结果](evidence/level-skill-installation-20261031/creator-input-20261031T0447593687592Z-1.json)8条断言/14帧通过。真实默认出生ID/位置/房间归属、准确允许集合、方向移动、地面跳跃、Ready生成1次及Spent在落地补充前生成0均通过；Ready公开生命值归零后经原死亡事务恢复到同一默认位置/房间及声明检查点ID。此死亡不是危险区碰撞验收。两次恢复B02Candidate且isDirty=false，清理JSON与两张运行截图均保留。权威摘要见[运行摘要](evidence/level-skill-installation-20261031/runtime-summary.json)。

四份新隔离库（两轮失败各一份，成功Ready/Spent各一份）均原样保留，另复制至本批`.utmp/.../storage-evidence/`并逐文件SHA256核对，[清单](evidence/level-skill-installation-20261031/storage-evidence-manifest.json)保留。最后MCP确认play/changing/trial/stopping/pacing/cleaning均false、driver=-1、编译/更新false、无编译失败；原B02Candidate不脏，Core guard允许，官方Skill预览HasChanges=false/Errors为空，随后Console0，见[最终现场](evidence/level-skill-installation-20261031/final-editor-state.json)。

制作回执按plan→empty-content→trial-presets→whitebox→runtime→art→handoff追加，后四项链接实际docs证据，不自动作通过判定。已目视检查Ready运行图中的玩家、地面、既有山林背景及正式UI，未见明显缺图；[显示检查](evidence/level-skill-installation-20261031/art-review.md)明确背景来自原宿主、平地诊断不代表正式美术优化或人工签收。未为凑闭环改写旧素材或虚报美术验收。

### 保留范围、下一步与回退

本批保护终检见[保护清单](evidence/level-skill-installation-20261031/protection-final.json)：基线389份文件仍有逐字节备份；23个缺失项均为官方计划退出发现的四个玩家Skill副本，没有其他缺失；修改项仅本批预期源码、项目Skill正文、官方Skill安装记录/catalog与本接续文档。新增候选/驱动及meta、每轮失败和全部隔离库不清理。业务部署记录、包清单、扩展组合、旧候选及原meta不因本批回写；未应用原模板冲突事务。

后续可从已安装Skill启动真实关卡制作，先确定用户实际主题与目标图，续用原Graph/Board和明确计划；逐批审阅存量资产/预设，不默认全解锁。仍待：Windward模块真实关闭后的发现撤回/恢复专项、显式端口和检查点进入组合、正式美术与人工体验、实体分支矩阵、旧档正式迁移及正式路线采用。旧25项矩阵、构建、升级部署、提交发布均未运行。

回退先经原试玩事务完全停止，确认原场景恢复。对照本批before及局部before-phased-input备份，逐文件审阅后只撤本批差异；不要以Git旧版覆盖先前P1/P2/P4及用户修改。新候选/驱动/回执/隔离库先留存再决定撤出，旧roomId/GUID不重建。Skill发现状态通过匹配版本的官方预览/同步处理；本批官方退出发现的四个玩家Skill不应手工复制回来冒充有效条件。若需恢复旧Skill来源，先核对完整源/副本备份并评估对应扩展条件，不手写安装hash或业务部署记录。保留schema3历史与所有失败证据，不做整目录还原或清理存档。

## 17. 森林·风旗折径真实候选（2026-10-31）

用户选择“森林·风旗折径”，并授权主路→高口→歇脚→返程、挥旗捷径、实际危险区死亡恢复的定向试玩及必要诊断。已复用项目Skill及原创建器建立独立两关候选，未采用为正式路线。[人工入口与回退](forest-flag-path-20261031.md)、[计划及修订](evidence/forest-flag-path-20261031/production-plan.md)、[权威运行摘要](evidence/forest-flag-path-20261031/runtime-summary.json)为本轮入口。

### 身份、保护与模板状态

实际包仍为com.ember 0.25.1（5fe4a59b381e）。业务部署platformer-2d 0.13.0/hash ff217ca17005f39519049c46a83c138b，包内新模板0.13.1/hash 466b7434d6dc8bcf6fa55141b32ccc8f。此前五项GUID冲突的KeepChild审阅与Skill独立同步，不等于业务Apply；本轮未推进部署版本、未重复部署、未改PackageCache或旧基线。

阶段前1,889份相关文件及meta逐字节备份至`.utmp/forest-flag-path-20261031/before/`，SHA清单before.json保留。原代码、Skill、旧候选和图场景、扩展、包清单、部署记录及未跟踪文件均保留；本轮8次隔离库及失败结果不清理。新增主关roomId `wwr-authored-af37e83872b14787982650f97499be74`、Scene GUID `988dd610bc0049c419e058b52f8a5767`；歇脚roomId `wwr-authored-64f92ebbcd44494cb4d0a8fca35e7eb4`、Scene GUID `5f90b148608b89444a77b3dcf1dc513d`。旧roomId/GUID未重建。

### 内容、接线与项目修正

新目录`Assets/Game/Development/Windward/LevelAuthoring/ForestFlagPath20261031`包含独立图、两关、真实仅挥旗Profile及8份Single/Adjacent×Ready/Spent预设。两关均1×1屏，主关边界(400,-12.75,40,23)、出生(403,-2.34)，歇脚边界(440,-12.75,40,23)、出生(443,6.66)。Right/0↔Left/0双向高口，同能力集合。未声明为空能力正式新轮入口；隔离试玩到达授予不能冒充正式起点合规。主关左中未来口为仅入口且实体封边，未来接图须明确移除封边后验证。图排版未移动实际世界坐标。

主路七段木栈道，真实底部EntityContactTrap。第四轮捷径真实轨迹落点不足后，仅把本次新关上层平台左缘426延长到424，顶面2.75及其他平台不变；没有改玩家参数。高口接缝沿用项目缓坡盖片方式。歇脚不是新增安全区或无敌区，难度仍未评级。

两项制作诊断有实际依据：视觉TilemapCollider造成网格边缘阻挡，逐格None保存重开会被Tile定义还原，因此关闭新关重复的视觉碰撞组件，保留Box/Polygon实体地板；Windward门禁原来只找TilemapCollider，导致启动保护性拒绝并停止玩家，后续入口基线报错是其下游结果。项目侧CreateAbilityGates现支持同场景启用、active、非Trigger、无刚体/Static刚体且与玩家层可碰撞的Collider2D，仍拒绝无有效实体层，不选择动态机关/危险Trigger。物理运动Body.Cast无独立层掩码，地面/墙面传感掩码仍按原设计；资格检查与玩家手感未改。详见[最小复现](evidence/forest-flag-path-20261031/gate-static-floor-gap.md)。这是项目接线修正，没有修改框架。

### 编译、实际输入与限制

每批C#主动经MCP编译后取得完成标记、当前MVID/非编译非更新及Console证据再Play。最新R8 Runtime `2e61de39-7d9a-4184-ae48-f0e0435e9580`、Editor `cac1a35b-9db6-4345-8b87-d715caabe7b6`，[编译记录](evidence/forest-flag-path-20261031/compile-r8.json)。中间过时GetInstanceID编译错误已修复；只读动态查询两次命名空间/Validate签名错误已按实际源码纠正，不代表项目脚本编译失败。

八轮结果和完整失败证据分别保留：第一轮视觉碰撞阻挡；第二轮启动门禁拒绝，无实际输入；第三轮慢帧输入过冲，发生真实危险区伤害；第四轮14项通过至主路、高口往返、同一玩家及真实危险区死亡恢复，捷径落点不足；第五轮延长新平台后15项/136帧通过完整路线与空中挥旗回弹跨级、风场生成；第六轮14项通过主路及恢复，捷径因测试器额外左向保持失败；第七轮首段慢帧过冲失败；第八轮专门确认实际右输入跌落→死亡→默认恢复及两张已渲染截图，3项/33帧通过，明确不是整条路线重跑。全程通过InputSystem真实按键推进，不写玩家位置、速度、生命或直接授予能力。

第五轮完整通过早于未来左入口封边（不在当时路线中）；最新全路线重复未稳定通过，不报告当前自动控测稳定性已验收。所有风场接触/风速度采样为0，证明的是空中挥旗回弹跨级及风场生成，尚未证明风场平移助推，也不宣称挥旗是唯一解。其余七份预设仅预检，不能冒称实际输入覆盖。资源交付后[8份预检](evidence/forest-flag-path-20261031/preflight-delivery.json)均无诊断。人工体验、正式美术与评级待验。

第八轮死亡后森林图正常；第五轮暗截图原样保留，诊断为异步截图与Stop释放呈现的竞态。驱动增加落盘屏障后再Stop，未改产品背景。两关已登记来源明确的Preview，见[画面检查](evidence/forest-flag-path-20261031/art-review.md)。最终现场与Console见本批final-editor-state.json及final-console.json。

### Skill回执、收束与后续

将“独立实体地板关闭重复视觉碰撞、保存重开核对”和“异步截图完成后再停止”追加到项目维护源Skill，结构验证通过。官方新预览仅变更windward-create-room/SKILL.md，另外四个level Skill保持一致；通过SyncCurrentTemplateSkills提交，未手写发现副本/安装hash，未恢复FSM依赖的四个玩家Skill。最终官方预览HasChanges=false、Errors为空、guard=null；[预览](evidence/forest-flag-path-20261031/skill-refinement-preview.json)与[结果](evidence/forest-flag-path-20261031/skill-refinement-result.json)保留。制作回执追加链接实际whitebox/runtime/art/handoff证据，不自行判定人工通过。

八个隔离库原处保留，31份文件另复制并SHA核对，[存档证据清单](evidence/forest-flag-path-20261031/storage-evidence-current.json)包含失败启动的库。未迁移正式旧档、未默认全解锁或切换正式路线，未运行旧25矩阵、构建、提交发布。保护终检见protection-final.json，原清单无意外缺失；预期既有改动为项目门禁源码、维护/发现Skill、官方安装记录及本接续文档。

下一步优先按人工入口体验本候选，确认跳跃/挥旗朝向/接缝/危险提示，再决定美术与引导；自动输入慢帧重复稳定性另列待修，不能为凑测试改变玩家参数。之后按小批处理Skill模块真实关闭/恢复专项、显式端口/检查点组合与存量资产。正式路线采用、正式存档迁移仍需单独授权。

回退先停止试玩并确认原B02Candidate干净恢复；参考before.json、before-gate-static-floor.cs及新场景各局部快照逐文件撤本轮差异，不覆盖P1/P2/P4原修改。新关、回执、隔离库、失败帧和截图先留存，不重建旧身份。Skill回退须经匹配来源的官方预览/同步，不手写安装记录，不做整目录恢复或清理存档。

## 18. 人工相邻Ready停止与低帧反馈（2026-10-31）

用户要求打开相邻Ready人工体验；经既有MVID/非编译非更新/guard/Console确认后，调用原WindwardRoomGraphWindow.Start，无自动输入。正式就绪时默认出生x403、y约-2.36、真实default ID和房间归属正确，仅允许windward/flag-wave；新隔离库`61e7136af2f3468f9db565751c3ddd72`，启动与就绪证据前缀`manual-start-20261031T0622504184041Z`保留。动态证据序列化首次直接使用Vector2触发Json循环错误，改存x/y完成记录，未改项目代码或重启会话。

用户体验结束后反馈“试玩过程中帧数保持在10帧以下”，要求停止并整理待办。已经通过EmberLevelTrialSession.Stop停止，原B02Candidate恢复且isDirty=false；play/changing/trial/ready、项目试玩清理、PlayerDevelopmentEnvironment清理、自动driver/stopping/pacing均false，LastError=null，无编译/更新/编译失败。停止后Console0错误0警告。隔离库原处保留，5份文件另复制并SHA核对，全部原失败帧、截图、Skill和既有改动保留。

停止前记录unscaledDeltaTime=0.3418642秒、smoothDeltaTime=0.317854375秒，与用户低帧反馈相符；targetFrameRate60、VSync0、timeScale1、captureFramerate0、runInBackground=true、自动driver=false。当次MCP查询isFocused=false，不证明体验全程在后台；单点数据不等于全程平均或瓶颈定位。未开始性能采样、未更改参数、未把人工体验标为通过。

权威反馈与待办见[人工反馈及性能优先清单](evidence/forest-flag-path-20261031/manual-feedback-20261031.md)，含本次cleanup/Console/storage证据链接命名。优先级调整为：性能复现定位→性能恢复后人工逐项体验→自动控测重复稳定性→引导美术及评级→其余预设/显式入口检查点/Skill模块关闭恢复/存量资产。长时间性能Play或重测先说明范围耗时并授权；正式采用、迁移、模板Apply/升级、构建提交发布仍未执行。本轮只修改文档与证据，无新增代码/资源改动，无需重编译。

## 19. 低帧定向诊断完成，性能修复待框架侧（2026-10-31）

用户明确授权相邻Ready、单关Ready及必要窗口开销对照，预计8–15分钟且域重载不稳定。本轮执行两次静止默认出生试玩和相邻同会话Game最大化对照，没有自动输入或产品参数/资源/代码修改。启动前原场景干净、最新已验证程序集加载、guard允许、Console0；无新C#修改所以不新增编译。重载断连按30秒间隔有界恢复，未重复启动。

正式报告见[低帧诊断](forest-performance-diagnosis-20261031.md)，[原始摘要与SHA](evidence/forest-performance-20261031/summary.json)。Profiler CPU/GPU与编辑器数据开启，Deep Profile/分配栈关闭；原始三段.raw全部保留，分别244/249/177帧。每段取末段14个主线程帧（排除最后两帧）统计，不是全会话平均或无Profiler性能验收。相邻原布局整帧127.81ms、SceneView.Paint59.03ms、试玩Tick32.83ms、PlayerLoop6.33ms；同会话Game最大化整帧53.91ms、SceneView.Paint未出现、Tick32.13ms、PlayerLoop4.72ms；单关原布局整帧78.72ms、Scene38.89ms、Tick19.00ms、PlayerLoop5.30ms。Physics2D.Simulate均值0.016–0.027ms，仅适用于静止采样；GC.Alloc事件数较高但含编辑器且未提取字节，未据此归罪产品业务。

这些结果支持编辑器重绘与资格查询为主要已观测贡献项；不同会话波动不能将单关/相邻差值全归于多载一间房。Game最大化明显减轻开销但仍未达到稳定60FPS，已恢复原最大化false，没有关闭任何窗口或丢失草稿。没有静默改画质、几何、玩家参数或关卡能力来掩盖低帧。

框架最小缺口：EmberLevelTrialSession.Tick在Play早退前每次执行扩展/适配器资格检查，IsEnabled重新Resolve并触发身份/配置解析；5次只读微测均值扩展资格8.54ms、适配器可用性9.82ms、活动模板1.92ms，原始值保留。这是热路径低成本快照/失效机制的需求，须保留模块关闭及时停止和完整身份校验；禁止删检查、解绑Tick或项目伪造允许。报告给出复现、源码路径、原始Profiler和建议接口语义；未修改PackageCache或升级框架，也未把业务搬进框架。SceneView.Render/OnGUI内部细分仍待定位，不声称同一根因已完全解释所有低帧。

两个隔离库ffaea205a6754371b5836a5fa3f42fae、f9a86cf3c90c4b0cb60f2fd53979eb63原处保留，逐文件备份/SHA见storage-manifest.json。最终正式Stop、原B02Candidate恢复且不脏，Play/changing/trial/authoring与storage清理false、LastError=null；Profiler录制、profileEditor、Deep Profile、GPU恢复false、CPU/GPU区域恢复原false，其余区域不变。final-editor-state.json、final-profiler-status.json、final-console.json保存，最终Console0错误0警告。框架包、部署记录、旧基线、场景、Skill、旧档和先前失败证据未改；本轮仅增加诊断证据和文档，原文档快照在.utmp/forest-performance-20261031/before-docs。

下一步优先框架热路径与Scene视图开销修复，再按相同采样条件复验；包变更只经Ember/UPM Manager且须明确授权。在性能可接受前暂停美术/手感定案与人工签收。其余预设、输入重复稳定性、模块真实关闭恢复、存量资产和正式路线/存档采用保持既有待办及授权边界。回退本轮只需审阅文档追加，诊断窗口与Profiler已恢复；保留原始.raw、隔离库、逐帧数据，不删除证据或整目录还原。

## 20. 性能后置；P3真实模块关闭/恢复完成（2026-10-31）

用户随后明确同意将性能优化后置，继续项目Skill模块关闭/恢复与存量资产工作，覆盖第19节“下一步先性能”的安排；低帧诊断及尚未修复事实保留。本轮[正式记录](module-skill-lifecycle-20261031.md)、[计划](evidence/module-skill-lifecycle-20261031/plan.md)与该目录证据为接续入口。

保护前18,568份Skill源/发现副本、源码、候选场景/meta、历史隔离库、部署/扩展/包记录复制并SHA核对，清单`.utmp/module-skill-lifecycle-20261031/before.json`。实际开关为WindwardFlowModule.cs的EmberModule.Enabled，本轮仅临时关闭WindwardFlow，Player和扩展组合保持；不是反射注销scope或虚假门禁。关闭、恢复均主动MCP编译，取得新完成标记与重载后真实特性再读Console。关闭Runtime abf58cd7-6d5d-4aaf-a733-a3d05ab530e7、Editor 2f8c54d1-3245-4fa5-8c31-73b8ce8ea123；恢复源码逐字节等同原文件，Runtime回到2e61de39-7d9a-4184-ae48-f0e0435e9580、Editor cac1a35b-9db6-4345-8b87-d715caabe7b6，另有新完成事件证明本轮恢复编译。

关闭态WindwardFlow=false、Player=true，框架EmberExtensionDiscovery自动撤回失效项目Skill，预览时已无待同步变化，维护源保留。guard返回无有效所有权记录；RequireExecution/CreatePlan/GenerateContent/CreateDefaultTrials/WriteReceipt五个入口均按相同guard在写入前拒绝，测试目录未创建。恢复态官方预览仅安装windward-create-room，四个level Skill一致；审阅后正式SyncCurrentTemplateSkills恢复发现。曾有一次返回结果不完整，按实际restored-checks文件及官方状态确认事务已成功，未重复提交。最终guard=null、RequireExecution成功、源/发现正文一致、官方预览HasChanges=false/Errors为空；未手写安装记录/hash、未恢复FSM依赖的四个玩家Skill。

受影响森林新候选8份预设恢复后预检均无诊断，只是编辑期配置检查，没有新增实际输入/通行或人工验收。最终Console0错误、2条MCP WebSocket连接关闭警告，原样保留；无Play/试玩/清理、无编译/更新/失败，原B02Candidate干净，两个真实模块均启用。本轮未进入Play，未新增/迁移存档。保护终检无缺失：除官方安装记录5个Skill的installedAtUtc与本节文档追加外，源代码、Skill正文、候选/旧场景/meta、部署与扩展及全部原隔离库字节不变。

同步完成后只读审阅旧森林FirstStep、BrokenRoad、StandOnMantis三关。三关均无真实Profile、旧_requiredAbilities均空数组；各6份预设均LegacyDiagnostic，已登记检查点数2/2/1、均有默认出生。所属18房间旧图全部未绑定Profile。空旧文本不能自动解释为全允许或全禁止；Profile模式需整图能力路线，因此不能只把三关切换模式、留下其他15关未声明。旧Locked/Ready/Spent继续作为历史/负向诊断保留，没有就地修改旧资源。详情与原始ID/路径/Powers引用见legacy-forest-first3-review.json。

下一阶段：先形成该18房间图的明确能力/解锁分区迁移计划，再逐批审阅机关与能力用途并制作独立迁移预设；不默认全解锁，不采用正式路线，不重建旧房间/GUID。新森林候选的手感、引导美术、评级与自动控测稳定性仍待验，性能问题独立后置。长时间Play、正式旧档迁移/路线采用、业务模板Apply/升级、构建、提交发布仍按既有授权边界。

回退：本轮模块源码已恢复，不需撤任何功能实现；文档按备份逐项审阅撤销即可。Skill恢复走官方当前身份预览/同步，不用旧记录覆盖时间戳和有效绑定，不清理备份、存档、场景或失败证据。

## 22. 当前接续：旧森林首批能力迁移已实现，实际输入/通行待验（2026-10-31）

用户在方案和训练牌语义明确后授权“按照这个继续”。本批实施18关声明、F/W/FW真实Profile、独立训练牌与首批隔离预设，并执行主动编译及相关编辑期检查；未进入Play，未执行长试玩/108旧矩阵/构建/旧档迁移/路线采用。详细入口为[首批实施与待验](forest-ability-migration-implementation-20261031.md)，原始结果在 `evidence/forest-ability-migration-20261031/`。下方21节保留历史计划，不代表仍未实施。

新目录 `Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031`：F仅挥旗，W为真实wall-slide和wall-jump，FW并集；FirstStep/BrokenRoad F，JumpMushroom Bottom/0 before F、Right/2 after FW、事件forest.unlock.wall-tech.v1差集W，余15关FW。图复用18原房间/19边，正式abilityEntrances仍空。五新预设为FirstStep_Default_Ready、JumpMushroom_Bottom_Ready/Spent、JumpMushroom_Right_AfterDiagnostic、MushroomForest_Left_Ready；另复用FirstStep Level的原低检查点请求，未造新检查点身份。普通FW单关不伪造完成事件，After诊断明确种入事件，不代替接触。

JumpMushroom原场景新增训练牌(56.75,22.66)、0.75×1.5 Trigger及绑定，待完成/完成提示仅当前有效Profile房间呈现，Legacy隐藏并拒绝。原20Mono组件、34个Collider2D及其序列化内容/位置保留，只新增训练组件与一个触发器；旧场景GUID不变。18房间除主题/训练计划/验证备注/Profile与解锁声明外，其余序列化字段逐项文本一致；新旧图nodes（排版/世界原点）和connections完全一致，缺省与显式空abilityEntrances按空语义核对。原始比较缺省字段差异也保留为layout-identity-raw-r1.json，规范化结果通过，未为此修改资产。

七个WindwardFlow源码文件增强训练牌呈现、端口冻结基线/归属、guard预设创建与UI冻结入口限制。首次真实CreateEntry发现后段单关被完整进度分析误拒，保留frozen-entry-r1失败；修正为Single不承诺全图可达，声明/运行资格仍严格，相邻及完整分析保留。创建器先Capture再创建目录，禁止无完成事件的不可达后段相邻预设，禁止覆盖旧预设或隐式切after。

R3主动MCP编译完成UTC07:46:32.9804247，新Editor MVID b37ddbe5-cdfa-4b20-88ad-afdfbdb6464a，Runtime 7657cdf9-185e-4023-865f-8dd7f64e2dec；一次ping失败后按30秒规则重连成功，未重复提交编译。确认非编译/更新/失败并读取Console0条后，46项编辑期增量检查通过；五Position+一个原Checkpoint预检无诊断，五真实冻结入口全部成功。检查包括精确Powers/挥旗次数、真实出生与基线、门禁谓词前后、纯状态Grant幂等/返程屏蔽、提示状态/Legacy拒绝、旧三预设兼容、创建器/冻结入口拒绝、21状态完整分析和空owned拒绝。没有实际输入、物理接触、通行或存档提交，不能报告这些体验通过。R2旧45项、首次失败、全部日志与中间结果保留。

官方guard=null、Skill同步预览HasChanges=false/Errors空，未改Skill或安装记录。追加22份制作回执（三房trial-presets、Jump白盒、18房handoff），未写runtime/art通过回执。最终无Play/试玩，状态“编辑”；原B02Candidate干净、图和18房无脏修改，Console0条。保护5373指纹无缺失：108旧Level及配套预设文件、原图文件、所有受保护meta、所有既有隔离库存档不变；28个已存在文件变动为18房间+一场景+七源码+计划/接续两文档。新增资产与证据单独保留。共享房间会影响原图读取，旧Legacy只抽查三份冻结入口，不能声称108份运行全通过。

下一批先明确范围与耗时取得长试玩授权，再从Jump before真实操控验证禁墙技/Ready-Spent、高出口拒绝、主动接触后成功解锁和出口通行、MushroomForest及早期F返程限制、死亡恢复；FirstStep默认和低检查点真实主路另列。F主路可达训练牌、提示实机表现与手感尚待验。前序正式授旗仍未接线，不自动采用正式森林路线。性能继续后置。

回退按 `.utmp/forest-ability-migration-20261031/before/` 与protection-final逐文件审阅，保留后来草稿再恢复本批七源码/18房/训练场景并经MCP编译；新增目录先归档核对引用。不得Git reset、整目录覆盖或删除证据/回执/隔离库。正式存档、部署版本、包模板和旧基线未修改。

## 21. 旧森林18房间能力/解锁迁移计划已选，尚未实施（2026-10-31，历史计划阶段；首批实现见22）

用户要求继续计划，先核对机关、用途与连接，保留旧预设/GUID/存档/证据，性能后置，不采用正式路线。完整[迁移计划](forest-ability-migration-plan-20261031.md)、[逐关用途](evidence/forest-ability-plan-20261031/room-ability-rationale.md)、[18关矩阵](evidence/forest-ability-plan-20261031/room-matrix.md)及该证据目录为当前入口。方案设计Skill仅用于调研和决策，本轮不扩大为资产实施。

只读加载当前Forest_Graph，18房间、19条双向连接、108份旧LegacyDiagnostic预设、无正式abilityEntrances、18房间均未绑定Profile。旧Powers实际启用wall-slide/wall-jump，其余air-jump/drop-through/ledge/head-jump/dash未启用；独立挥旗有Locked/Ready/Spent初态。18个内容场景及ForestHost均只读Additive核对并finally关闭，未SaveScene或Play，无缺失脚本、读取后不脏；38个实际Portal归属/锚点/Trigger/镜头引用匹配，原图Validate无异常。当前机关对象与序列化字段逐关JSON保留；历史ChallengeEvidence只是旧说明，不作为本轮通行结果。其中BetweenWallDandelion当前4个危险区，历史写3个，保留双方证据不按旧文字删组件。

用户已集中选择：渐进候选，挥旗由前序明确事件取得；JumpMushroom主动接触新增训练牌后解锁墙滑＋墙跳，不要求蘑菇先弹射、不用检查点/进房自动授予。F={windward/flag-wave}，W={ability/wall-slide,ability/wall-jump}。FirstStep/BrokenRoad为F；JumpMushroom before F、Bottom/0，after FW、Right/2，grants恰为W，事件forest.unlock.wall-tech.v1；其余15房间FW。W成组是产品选择，不是源码强制依赖。FirstStep仅一个实际有效端口，不满足解锁关before/after至少各一口，故不把它强改成取旗房。原108份预设保持旧身份，不因空_requiredAbilities推导全允许或全禁止。

计划训练对象WindwardRoomContent/Unlocks/ForestWallTrainingSign，WindwardRoomUnlockZone绑定本场景RoomContent和该事件ID，独立Trigger尺寸0.75×1.5，位置候选(56.75,22.66)。现有PointCheck确认静态支撑/净空/危险区检查通过；按1×1.75玩家声明体积静态比对，不与默认点、两入口到达点或三检查点恢复位置重叠。未创建对象，未授予真实能力，F状态实际到达和接触仍待验证。触发只授予W，不补挥旗次数或改CD。

拓扑有两个独立回环：Crossroad→PlatformlessJump→WindAboveMantis→Crossroad，以及Crossroad↔TravelWithMantis的两个不同口；后段统一FW，不只关一个口而漏另一路。WindAboveMantis↔EndOfForest保持两槽14米高连续宽口。BrokenRoad加载FirstStep、MushroomForest加载JumpMushroom是内容依赖，不是通行/授予边。现有章节出口保留，未采用森林→山顶路线。

用未保存临时Graph/Room/Profile副本绑定真实Powers做模型检查：19边集合一致，给定前序F种子可遍历21状态达18房；空owned起点正确拒绝。事件前Right/2不放行，提交后放行，重复授予忽略；返程FirstStep有效F、owned保留W。所有副本finally销毁，无SaveAssets；只是状态分析，不等于实际输入/通行。另确认后段普通FW隔离Ready不自动含解锁完成事件，不能据能力已获冒称完整返程；需实际从Jump before提交，或显式Jump AfterUnlockDiagnostic，后者仍不替代实际接触验收。

正式前序授旗接线尚未确认，Graph.ValidateAbilityEntrances从空owned起算，不能用F种子分析替代；本图继续候选。方案下一实施阶段建议新建迁移图/预设并复用18旧房和19边，创建F/W/FW及训练牌；共享RoomDefinition/Profile/场景会影响旧图读取或显示，另建图不等于完全隔离，必须复核旧LegacyDiagnostic不误应用新能力规则。需完整18房有效声明，不能只切三房导致半图缺Profile。先做首批明确入口/默认/检查点和before/after预设，再逐关扩展，不默认跑108旧矩阵或长Play。源码/资源变更后按规则MCP主动编译与增量检查；长输入/通行验收先说明范围耗时授权。

本轮建立5,092份旧森林资产、Skill、部署/扩展/包及历史隔离库指纹，上一阶段全备份继续保留；最终原B02Candidate干净，图/18房无未保存修改，无Play/试玩/清理/编译失败。Console0错误、两条既有MCP断连警告保留。没有持久代码/玩法资产改动，无新增编译需求。保护终检除本节文档追加外无变动或缺失，原GUID、预设、旧档、失败帧与截图全部保留。当前回退只需审阅撤销计划/文档追加，不删除历史证据或恢复整目录。
