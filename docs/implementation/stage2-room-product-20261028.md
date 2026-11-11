# 第二阶段：Windward 独立 A/B 小关产品样板

2026-10-28，接续主工作文档及小关方案1.4。范围仍是 E05-R1—R4、W19—W21。本轮已从“内容草稿/原整关观察”推进到 Windward 项目运行接线：独立内容场景、十二槽、二维图、到达状态、单关与相邻正式试玩。**当前证据只覆盖 A/B 样板；原三关逐小关重现、全体接口规范化、评级和 X 尚未完成，阶段2不整体签收。**

## 现场和授权

- 唯一目标 `Windward@14c64878d656e2e5`，实时路径 `C:/Users/wuyu/My/Windward`，Unity6000.5.4f1，Ember0.24.3；活动模板仍 platformer-2d0.13.0。起始为干净 B02Candidate、非Play。
- 完整读取最新小关方案、适配1.4、C12—C16/D10/D13—D17、关卡流程、三阶段顺序、主工作文档、三轮镜头记录及API负例。沿用 unity-mcp-orchestrator；检查点/Collider制作按 ember-level-add-mechanism 的正式门槛与实际API执行，门槛为空。
- 用户明确采用 A/B 候选规则，并授权这一组 A/B 较长定向验收；记录见 [authorization.json](evidence/stage2-room-product-20261028/authorization.json)。没有扩展为其余镜头或原三关全量运行。
- 起始 Git 状态、12,717文件SHA256、项目字体字节备份位于 `.utmp/stage2-room-product-20261028/`。原正式三关、原草稿、Scheme、包、模板快照、真实进度受保护；没有重跑 FormalAssembly、升级、部署、提交、推送或发布。

## 项目实现与正式生命周期

新候选目录为 `Assets/Game/Development/Windward/LevelAuthoring/RoomProduct20261028/`。保留既有 CameraRoomPreflight20261028 的草稿及描述；新运行描述复用原 A/B roomId，引用新的独立内容候选。

| 组成 | 本轮实现 |
| --- | --- |
| `WindwardRoomDefinition` | 稳定roomId、源Scene GUID/CameraKey、内容Scene GUID/路径、固定连接边界、明确十二槽、所需能力、挑战、未评级及验证信息；内容仍是Unity场景 |
| `WindwardRoomGraph` | 显式端口连线、方向/回返，节点图布局与已制作世界原点分开；不从距离或节点次序推断邻接 |
| `WindwardRoomTrial` / `WindwardRoomPlan` | 冻结图/描述的独立副本、起始端口、单关/相邻范围、挥旗解锁/次数、生命初态；关卡要求不自动授予玩家 |
| `WindwardRoomChapterParticipant` | 唯一宿主Scope的正式参与者；Prepare加载明确内容，Start订阅正式玩家提交，内容绑定命中和原相机表现；Dispose/框架停止等待取消及迟到加载清理 |
| `WindwardRoomContent` / `WindwardRoomPortal` | 内容身份与局部镜头引用、真实Collider端口；没有内容玩家、Scope或独立参与者；跨口不传送、不重启Gameplay |
| 二维图窗口 | `Windward/Level Authoring/二维小关编排`，节点、端口连线、未评级/挑战/状态、独立打开、图布局拖动、选择到达预设和正式试玩；可从内容对象选择检查点ID |

宿主为 `PrologueRoomHost.unity`，内容为 `PrologueA_Content.unity` / `PrologueB_Content.unity`。宿主来自原序章的候选副本，保留唯一玩家、Scope、原玩家相机适配、房间表现、BGM/背景、区域和产品进度参与者；移除候选宿主中的地图/机关/检查点和其他内容镜头。内容保留完整原地图、危险区、检查点、秘密墙及B生成支撑，并补各自原镜头和标准端口。运行时没有搬动内容根对象来躲过同场景校验。

复用现有 `GameSceneScope` 同场景规则。新增内容不是另一个 GameSceneParticipant。对实际缺口只在项目已部署源码补最小公开接线：`PlayerEntryRequest.OwnScenePreparation/TakeScenePreparation` 交接产品冻结数据的释放责任；`PlayerModule.RegisterHitContent` 返回场景凭证，内部仍由唯一 `PlayerHitScene` / `EntityHitBatch` 驱动原命中，卸载前释放凭证。没有复制命中结算、通用Manager、工作台或流送系统，没有改PackageCache或模板快照。

原 `WindwardLevel` 可选引用试玩配置；未配置的原正式三关沿旧路径。到达状态在玩家准备前装配到 `WindwardFlagActor`，由同一 `WindwardFlagSession.CanWave/Begin` 实际限制动作。默认未指定时保留既有行为；测试锁定、可用一份、耗尽三种状态独立于真实解锁进度，未实现I05或新二段跳。

## A/B 标准接口和实际微调

十二槽按用户本轮批准的各等分段中点取值。A/B只启用 A.Right/1 ↔ B.Left/1，其他11槽各自保持禁用。

| 项目 | 原位置/范围 | 最终候选 |
| --- | --- | --- |
| 两端固定连接平面 | 镜头检测边缘A=19.25，B=20.75，存在历史空带 | x=20，锚点(20,-1.25)，实际出口Trigger尺寸1×4 |
| A关内出生 | 原观察从(17,-2.35)进入整关，非标准端口 | Right/1内偏移至(18.75,-2.34)，零初速 |
| B关内出生 | 原检查点/原整关观察 | Left/1内偏移至(21.25,-2.34)，零初速 |
| 镜头触发范围 | A横向[-19.25,19.25]；B[20.75,59.25] | A[-20,20]；B[20,60]；原镜头高度/构图保留，绑定端口决定跨关切镜 |
| B检查点 | 原中心/恢复(22,-2)，触发4×10 | 中心/恢复(22.5,-2.34)，触发3×4，稳定检查点ID保持 |
| 地形/危险/Prefab | 原Grid、Anchor、地图、完整危险带、秘密墙源 | 零重铺、零整体位移；20地图指纹保持，两原危险ID/完整范围保持 |

连接边界是固定制作数据，不读取瞬时视口。出生点与锚点分开；实测 CompositeCollider 的边缘半径使最初 -2.375 的出生略有重叠，预检拒绝后改为 -2.34，保留约.035的脚底间隙，未改玩家形状或能力数值。入口/出口及检查点是实际Collider变化，地图原有接缝台阶仍使用普通跳跃越过，不以删碰撞消除挑战。

保存重开后的 [地图/危险/检查点对照](evidence/stage2-room-product-20261028/maps-hazards-and-checkpoints.json)覆盖20地图的Tile/GUID、格子、颜色/矩阵/flags、Grid/Anchor、姿态、排序和所检查Collider字段。原秘密墙Prefab联系保持；该指纹不冒充全量碰撞字段或完整内部路线行为通过。

## 实际验证与失败保留

1. 12份“起始A/B × 单关/相邻 × 锁定/可用/耗尽”配置已预检；新增镜头边缘、真实端口Collider/anchor与描述一致性检查，最终均0诊断。
2. 六个正式单关到达状态用例已运行，使用真实InputSystem的J输入。A/B各自只加载一个内容场景；锁定与耗尽均未生成风，可用状态生成一次风。每例通过正式Stop恢复干净B02Candidate，LastError=null。原始回执为本证据目录 `A_Single_*`、`B_Single_*`。
3. 最终 A/B 接缝、返回和死亡恢复回归见 [adjacent-input-death-r3.json](evidence/stage2-room-product-20261028/adjacent-input-death-r3.json) 及 [汇总](evidence/stage2-room-product-20261028/adjacent-r3-summary.json)：1134采样、failure=null，两次端口跨越；唯一玩家/RunId、BGM启动一次，原A危险区真实致死后完整恢复到B检查点，并继续输入。非死亡/复生阶段小关与镜头身份错位0帧。没有传送、改速度或额外Tick。
4. 首轮较早切镜有16帧身份错位。修正端口切镜后，第二轮又暴露本轮候选制作时B Collider offset重复位移，造成恢复后的镜头不一致；已修正并补预检。两轮原失败轨迹保留，不把它们称为最终镜头通过。
5. 内容准备期间取消，首轮清理成功但上报了无意义启动异常；修正取消令牌检查顺序后，`cancel-r2/`回执确认非Play、无Trial/清理、原场景不脏、LastError=null。清理依据是实际停止结果，不把取消请求返回当完成。
6. 初次构建43.18秒、274.7MB、0错误/警告。Player实际运行了独立A/B、跨越、原危险区死亡、检查点恢复、保存返回再继续、继续输入、回Menu；exitCode=0。跨小关与死亡期间玩家身份一致，显式卸载后继续生成新玩家，RunId和保存进度保持。此构建早于最终镜头修正，保留其通过边界，最终构建复验另记。

最终补验已完成：

- [B标准化检查点正式单关](evidence/stage2-room-product-20261028/B-single-checkpoint.json)：356采样，只有B内容场景、原B检查点ID、正确B镜头，挥旗生成一次；停止后恢复原编辑场景。
- [冻结/未消费释放](evidence/stage2-room-product-20261028/frozen-plan-and-unconsumed-disposal.json)：修改源副本的图布局、连线、出生点和次数，不改变旧Plan；请求未消费时释放Plan。没有修改认可Scheme或真实存档。
- [构建前最终业务编译](evidence/stage2-room-product-20261028/compile-final.json)：完成事件 `2026-10-28T10:48:00.4603719Z`；game MVID=`8b9c5733-6794-4ca7-84fa-e24f8a57d307`，Player MVID=`78b6888b-db2d-4a18-8783-262217918870`，Editor MVID=`6235e890-f34a-44e9-95ca-9b5350c0dec5`；scriptCompilationFailed=false，非编译/更新，随后Console0错误/警告。构建后仅修正Editor验收器的回执数量/新路径，见下文；运行程序集未再改变。
- [最终构建](evidence/stage2-room-product-20261028/build-result-r2.json)：`Builds/Windows64/Stage2-RoomProduct-20261028-r2/Windward.exe`，43.25秒、274.7MB、0构建错误/警告。使用本轮显式11场景集合，全局七场景列表未改变。
- [最终Player结果](evidence/stage2-room-product-20261028/player-d29547717b494c47a56c741d14505b07/summary.json)：正式进入READY、driverCompleted=true、roomErrors=[]，两个独立内容实际加载，A→B→A及死亡期间同一玩家、同一RunId；原危险区死亡1次，恢复(22.5,-2.36)，保存返回/继续后仍为B且继续输入有效，Menu后玩家0且内容全部卸载，进程退出0。
- Player为后台定向运行，本轮没有给最终Player摄取可用图像；不声称Player人工视觉/听感验收。两份Player各记录过一条 Graphics Ring Buffer空间警告，原日志保留，没有借本轮扩大引擎/历史AV调查。

取消单例复验的旧 `arrival-suite-complete.json` 错写了整套数量7，实际该子目录只运行1例取消；原始回执未改写，准确范围见 [数量勘误](evidence/stage2-room-product-20261028/receipt-count-correction.json)。六个状态用例另有各自轨迹和清理证据。已修正后续观察器使用全新证据子目录及实际数量，未因此重跑通过用例。此Editor改动主动MCP编译完成于 `2026-10-28T10:54:28.1266885Z`，Editor MVID=`774b9810-bbca-4f3d-9d02-baabacf3ab7d`；game MVID与最终构建保持相同，scriptCompilationFailed=false。Console再次出现既有6条包内空Editor asmdef诊断，原件保留于 `console-after-editor-receipt-fix.json`，本轮没有消除它们，也没有留人工Play现场。

最初业务编译出现SceneHandle隐式int转换错误、图窗口API签名错误及测试观察器过时API警告，已修正并主动重编译。后续均按MCP请求→完成事件/加载新MVID→非编译/更新→Console执行。构建后编译还出现历史6个包内空Editor asmdef诊断，原件见证据目录；scriptCompilationFailed=false，未修改缓存，不称全程无诊断。

## 当前E/W边界

| 项目 | 本轮实际进展与剩余 |
| --- | --- |
| E05-R1 | A/B运行身份、标准连接和相关检查点接线有新证据；其余候选有效边界、完整路线/支路回环、73危险区归属仍待审，最终数量未定 |
| E05-R2 | A/B正式样板在本轮定向范围通过：六种单关到达状态、B检查点直接启动、相邻/回返/真实死亡恢复、停止/取消及最终构建/Player继续/正常退出；不扩大为完整内部路线、任意世界初态或其他小关通过 |
| E05-R3 | 原三关全覆盖未展开；不把本轮两份内容样板或668根来源审计算全量重现 |
| E05-R4 | 二维图与未评级展示已编码；D14、逐关评级、已有机制X及A→X→B未实施 |
| W19 | A/B独立制作/保存重开/到达预设有增量；全三关、所有存量接口、旧填充存档迁移未覆盖，不整体签收 |
| W20 | 图、显式十二槽数据与正式启动入口已实现；手工图操作、评级、X、插入对照和新编排构建未签收 |
| W21 | A/B相邻、回返、连续输入、原危险区、检查点恢复及清理有实际证据；多于两关的保留/释放、活跃载具/跨边界机关、旧进度迁移未覆盖，不整体签收 |

本轮不会把未审的其余内容直接批量生成可运行小关。A/B最终闭环后，下一步仍是明确其余小关内容/共享依赖和实际接口，再按已明确顺序推进R3，评级时集中确认D14。未经新的较长测试授权，不把本轮A/B运行范围扩成原三关全量。

## 现场保护与制作入口

两次构建都自动添加了同一InputSystem preloadedAssets条目，已核对只有这一差异并从本轮构建前原字节备份恢复；没有用Git回退覆盖既有设置修改。运行期间两份项目自有可写字体产生动态Atlas字节变化，变化版本另存`.utmp`，在空闲且字体/Atlas dirty=false时从已验证匹配本轮起始SHA的原字节备份恢复；34份包字体源始终与迁移后基线相同。历史源写入负例和原生AV仍独立保留。

最终保护明细见本证据目录 `protection-final.json`：正式三关/GUID、Scheme、原草稿/描述、包manifest/lock、模板快照、原Prefab、地图、项目设置和真实存储均保持本轮起始范围。真实存储检查仍只覆盖既有空writer-lock基线，不代表填充旧槽迁移通过。

原B02Candidate保留、非Play、无Trial/清理、无脏场景；二维图窗口已打开。通过节点打开 `PrologueA_Content.unity` 或 `PrologueB_Content.unity`，选择对应的Single/Adjacent及Locked/Ready/Spent配置，从图按钮进入正式试玩。停止使用原正式Trial入口等待清理。内容场景本身没有Scope或玩家，不能直接按Play冒充正式启动。B检查点可在内容中选中后通过图中的检查点入口启动；其他未验证检查点仍遵守预检，不做静默位置兜底。
