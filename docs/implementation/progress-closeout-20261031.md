<!-- RECONSTRUCTION:R1:BEGIN -->
> **2026-10-31执行R1当前状态**：M0.01—M0.05重新核对/保护/入口冻结/观察准备/编译预检完成，M0.06待本批T01—T08长试玩授权（估计30—60分钟），M1仍未运行。J02标准契约v1与J03原Board缩放已实施并完成主动MCP编译、新程序集加载及20/36项限定编辑期检查；五Level六请求预检通过。32份场景/旧接口/出生/身份未迁移，J05样板通过前不做J08存量覆盖。J09只完成官方原扩展组合重绑、当前项目Skill安装和guard；其余仍待办。首次编译8项既有PlayerEditorAccess缺失API已按当前包接口修复，原失败保留；活动0.13.1、扩展配置原0.13.0不匹配经官方事务修复，没有升级/部署。原B02干净，无Play/Trial/清理，Console0。E05/W19—W21没有新增实际输入/通行/人工或构建通过项，M3暂缓保持。详见[本批实际实现、证据与逐文件回退](reconstruction-r1-20261031.md)、[执行台账](legacy-level-reconstruction-execution-plan-20261031.md)、[J02契约](reconstruction-j02-contract-20261031.md)。下方各批“当前/本次”仍为历史时点。
<!-- RECONSTRUCTION:R1:END -->

# Windward 当前进度收束（2026-10-31）

> **后续执行入口**：[旧关卡重构与连接执行计划](legacy-level-reconstruction-execution-plan-20261031.md)。该轮重新只读核对实际源码、资产、完整Git路径状态与Unity现场，给出M0—M7顺序、森林T01—T08运行准备、19条连接、证据边界及逐文件回退。复用已转换32个独立内容，不从旧A/B草稿重做；长试玩仍待本批授权，ConnectionClosure原暂缓保持。下文“本次”保留原进度收束时点。

本次仅核对源码/包与部署元数据、既有文档及落盘证据，更新文档索引和提示词。没有修改代码、玩法资源、Skill或存档，没有重跑 Unity 编译/Play；下述编辑器现场与验证结果均为上一实施批的已记录状态，恢复工作时须重新查询，不能冒充此刻实时状态。

## 实施与验收状态

| 工作 | 已完成范围 | 保留的限制 |
| --- | --- | --- |
| P1/P2能力与连接资格 | 真实Powers与独立挥旗Session限制、解锁差集/门禁和A-X-B定向实现与证据，见主接续13节及后续修订 | 不推广为旧18房全部实体通行或全部输入组合通过 |
| P4持久化 | schema3；失败保存/放弃后继续、成功保存/继续、死亡恢复保留解锁、新轮清空；限定诊断路线27条断言，见15节 | 不是整进程冷启动、危险区碰撞、正式旧档迁移或所有分支验收 |
| P3项目Skill | 官方安装windward-create-room、guard、原创建器制作闭环；诊断Ready/Spent真实输入；真实模块关闭/撤回/恢复专项完成，见16、20节 | 不代表所有内容美术、显式入口或人工体验通过 |
| 新候选“森林·风旗折径” | 两关候选、一次完整15项路线通过及真实危险区恢复证据；人工试玩已停止，见17—19节 | 最新自动全路线重复未稳定；用户反馈低于10FPS，未签收手感/美术 |
| 性能 | Profiler原始采样、窗口对照、框架Tick资格查询最小缺口报告已保留 | 尚未修复；用户明确后置，不能顺带升级或改PackageCache |
| 旧森林18房迁移 | 18共享房间能力声明、F/W/FW、JumpMushroom训练牌、新图及五组预设；最新编译与46项编辑期检查通过，见22节 | 本批未Play，F主路可达性、真实禁用/允许、接触、出口、返程和死亡恢复尚待验 |

主接续：[level-ability-progression-handoff-20261030.md](level-ability-progression-handoff-20261030.md)。旧森林详细路径、出生ID、代码清单与回退：[forest-ability-migration-implementation-20261031.md](forest-ability-migration-implementation-20261031.md)。原计划保留为历史，不覆盖失败记录。

## 最新旧森林批次

目录 `Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031`。新图复用18原RoomDefinition及19边；FirstStep/BrokenRoad仅F={windward/flag-wave}；JumpMushroom before F（Bottom/0）、after FW（Right/2），主动接触独立ForestWallTrainingSign提交事件 `forest.unlock.wall-tech.v1`，授予W={ability/wall-slide,ability/wall-jump}；其他15房FW。其他受管能力关闭，基础移动/地面跳跃保留。不要求先被蘑菇弹射，不用检查点/进房自动解锁，不补挥旗次数/CD。

五组新预设：FirstStep_Default_Ready、JumpMushroom_Bottom_Ready、JumpMushroom_Bottom_Spent、JumpMushroom_Right_AfterDiagnostic、MushroomForest_Left_Ready。FirstStep低处原检查点复用原入口API，不另造ID。AfterDiagnostic明确种入完成事件；普通FW单关不种事件，不能证明整段返程。单关不执行完整进度可达承诺，相邻/完整分析与运行资格保持严格。

最终R3编译完成UTC07:46:32.9804247；Runtime MVID `7657cdf9-185e-4023-865f-8dd7f64e2dec`，Editor `b37ddbe5-cdfa-4b20-88ad-afdfbdb6464a`。Console0条；46项编辑期检查、六出生/检查点请求无诊断、五冻结入口成功、22份新增制作回执。证据入口：[summary.json](evidence/forest-ability-migration-20261031/summary.json)。所有纯状态Grant和资格谓词检查都不算真实接触/通行/保存提交。R1单关误拒与原始比较缺省字段差异等失败均保留。

最后记录现场：原B02Candidate干净，无Play/试玩、编译/更新/失败；官方guard=null，同步预览HasChanges=false/Errors空；图和18房无脏修改。保护5373指纹无缺失，原108预设及配套文件、原图文件、受保护meta和既有隔离库不变。房间实际坐标、出生、槽网/宽口、镜头、截图与旧检查点声明不变。共享房间声明已修改，会影响原图读取，不能说新图完全隔离；旧Legacy只抽查三份冻结入口。

## 身份、语义和授权边界

包清单及实际包文件均为com.ember0.25.1（5fe4a59b381e）；活动业务模板platformer-2d，部署记录仍0.13.0/hash `ff217ca17005f39519049c46a83c138b`。包内0.13.1/hash `466b7434d6dc8bcf6fa55141b32ccc8f`不是已部署业务版本。五项原GUID冲突已有KeepChild审阅，业务Apply未完成；不得宣称全升级完成或重复部署。Skill同步与业务部署是独立事务。

产品选择已定：指定对象事件成功提交才授予；本轮死亡不撤销；返程按当地白名单屏蔽但保留owned；新轮重置；继续恢复最后成功保存进度；旧档保留待迁移。各关触发对象逐关明确。挥旗须来自正式前序明确事件，目前仅隔离预设显式到达初态；森林正式前序授旗未接线、abilityEntrances空、Next/ChapterRoute未采用，不自动授予或切正式路线。

图、端口/宽口、连接、能力分区、主题与项目Skill归Windward；保留原Window/Board/Definition/Graph/Trial/创建器，不接入ember.level.room-graph替换。包内模板、旧基线只读，框架缺口写复现/最小接口需求；包升级仅经Ember/UPM Manager另行授权。保留四个因FSM条件未满足而官方撤回的玩家Skill状态，不手工复制回来或伪造安装记录。

## 下一阶段

1. 只读核对当前实际身份、所有新增本地修改、Unity现场与最新代码，保护未保存草稿；不要重放已成功的资产创建脚本。
2. 准备旧森林首批定向Play范围和可靠的预检/观测，说明耗时并获得本批长试玩授权，再启动。既往P4、新候选或性能授权不自动覆盖这次旧森林迁移。
3. 优先实际验证Jump before墙技禁止、Ready/Spent、高出口拒绝→走到并主动接触训练牌→墙技/Right出口开放→MushroomForest及早期F返程当地限制→死亡保留；FirstStep默认/低检查点主路另列，不能用After诊断种子替代接触。
4. 根据实测逐关扩展预设、支路/回环/多入口与引导美术；关键产品变化集中提出。性能继续后置，不自动采用正式路线、迁移正式旧档或扩大测试。

每批代码主动经MCP编译，确认本轮域重载/加载证据、非编译/更新后读Console，再做相关增量检查。断连按当前包规则30秒间隔最多10次。回退沿详细实施记录与 `.utmp/forest-ability-migration-20261031/before/` 逐文件审阅合并，保留后来改动，不Git reset/clean或整目录覆盖；隔离库、原始Profiler、失败帧、截图、Skill及回执全保留。

本次收束前文档备份在 `.utmp/progress-closeout-20261031/`。本次未执行编译、Play、升级/Apply、构建、正式存档迁移、正式路线采用或Git提交发布。
