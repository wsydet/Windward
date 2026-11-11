# 拼图制作规范与接续文档回执

日期：2026-10-31。本轮交付为用户要求的规则、可执行编号和项目Skill制作指引更新。**J01完成；J02—J09未实施/验收。原M0—M7运行状态不推进，E05-R/W19—W21没有新增运行通过项。**

## 1. 实际完成

- 新增[拼图编排与关卡制作规范](../design/editor/windward-room-puzzle-authoring-spec.md)：缩放、房间色块、入口凹/出口凸、导入/拖入、影子/吸附、显式连接、真实接口规范化、加载缓存及镜头行为。
- 用户确认宽×高：2×1横长、1×2竖长；每个基础块外边3槽，长边增加槽数。最后澄清已落实为**固定槽长、起始槽＋连续槽数**；占两槽的宽口在不同长度房间边上保持同一标准长度，不使用整边占比。
- 连续宽口以一段长凹/凸口显示，复用原Opening身份、一条连接和一个运行跨口所有者。保留双向、同边多口、连续槽组及实际出生/触发边界。
- [执行计划](legacy-level-reconstruction-execution-plan-20261031.md)新增J01—J09台账及第10.1节接续提示词，既有M/T/F编号不变。同步产品方案、本地适配1.5增补、C18—C22/D16/D18、阶段2主工作入口。
- 更新`ProjectSettings/EmberProjectSkills/windward-create-room/SKILL.md`维护源。保留官方guard和现有创建器流程，不手工安装发现副本、不改catalog或安装记录。

## 2. 核对依据与限制

文档修改前保存完整Git状态（含未跟踪）、6份目标文件原字节与SHA256，以及manifest/lock、部署记录、项目版本、Skill catalog和发现副本存在性快照。备份目录：`.utmp/puzzle-authoring-docs-20261031-164159/`。本轮不把Git已有删除视为清理目标。

已静态核对`WindwardRoomBoard.cs`强制1:1、原`WindwardRoomChapterParticipant`的Desired/RefreshContents/Unload、`WindwardRoomGraph.Neighbors`与OpeningProblem。已有邻接、依赖保留与宽口校验继续复用；新版缩放/拼图界面、完整一跳物理邻接、延迟缓存及按版型镜头尚不能算已交付。

实际包0.25.1；活动部署记录现为platformer-2d0.13.1，deployedAt为2026-10-31T08:26:20.5632546Z，hash为466b7434d6dc8bcf6fa55141b32ccc8f。该磁盘记录与初次计划轮0.13.0快照不同，已在计划中标注；本轮没有执行Apply，也没有据此宣布完整业务部署消费验收通过。

发现目录`.agents/skills/windward-create-room/SKILL.md`核对时不存在，维护源存在。本轮完成的是维护源规则，**新版官方同步、安装/guard及创建器实际消费属于J09待办**；后续要执行创建业务时先按包协议检查，不能绕过缺失状态。源变化后旧安装状态不能冒充当前新版本。

本轮没有修改C#、场景、资源/meta、正式存档或包；没有重新读取Unity实时现场，没有编译、Play、构建、部署、正式路线采用或提交发布。Unity旧现场快照保留为旧证据。纯Markdown/Skill维护不需要触发Unity编译；不能把下面的文档检查当作功能验收。

## 3. 文档检查与未覆盖

维护前运行consumer文档审计：4210份文档，3条既有坏链接。修改后执行同模式strict并比较新增问题；格式检查使用skill-creator的quick_validate。详细结果记录在本批`audit-before.json`、`audit-after.json`及`verification.json`，路径见下一节。strict若因这3项返回非零，保留原问题，不扩大到模板快照或无关历史文档：

| 原有问题文件 | 说明 |
| --- | --- |
| `ProjectSettings/EmberTemplateBaseline~/Assets/Game/Documentation/platformer-2d/glossary.md` | 模板基线中的失效本地目标；本轮不改模板快照 |
| `docs/design/implementation/validation.md` | 指向旧PackageCache路径 |
| `docs/implementation/stage2-forest-ridge-20261029.md` | 历史证据中的旧PackageCache路径 |

未覆盖：编辑器操作、真实输入/接触、标准口通行、门禁/返程/死亡、缓存释放与竞态、镜头体验、构建/Player和人工体验。后续从J02契约及J03缩放开始，真实接口先J05样板再J08存量覆盖；森林M1与旧M3分别遵守原授权/暂缓边界。评级、正式授旗、正式旧档迁移和路线采用仍待原计划处理。

## 4. 逐文件回退

本批备份根为`.utmp/puzzle-authoring-docs-20261031-164159/before/`，按下表相对路径保存原字节。恢复前比较备份、本批结果与当前文件；有后续修改时仅反向合并本批段落，不能整文件盖掉他人改动。不使用Git HEAD、reset/clean或旧模板替代本批基线。

| 文件 | 本轮变更 | 回退步骤 |
| --- | --- | --- |
| `docs/design/editor/windward-room-puzzle-authoring-spec.md` | 新增完整制作规范 | 保留后续修改/引用后撤销新增文件及本批入链；不触碰任何游戏资产 |
| `docs/design/editor/windward-room-graph-and-trials.md` | 最新规范入口，加载方向修订，旧界面条款标历史 | 从同路径before副本反向恢复这三部分，保留其他原文与后续更新 |
| `docs/design/editor/windward-level-authoring-adaptation.md` | 顶部1.5规则入口 | 仅撤本轮顶部增补；before副本可核对 |
| `docs/design/planning/decisions.md` | 顶部状态、C18—C22、D16修订、D18 | 按before逐段撤回，不删除旧决定或后续决策 |
| `docs/implementation/legacy-level-reconstruction-execution-plan-20261031.md` | J台账/规范入口、磁盘状态说明、回退与新提示词 | 对照before恢复本批段落；M0—M7及之前编号保持，不回退游戏进度 |
| `docs/implementation/stage2-0243-acceptance-20261028.md` | 顶部PUZZLE-AUTHORING区块 | 只撤对应标记区块，保留全部历史回执 |
| `ProjectSettings/EmberProjectSkills/windward-create-room/SKILL.md` | 规范入口和制作要点，限定接缝证据复用规则 | 对照before恢复维护源；如之后已经官方安装新源，后续用官方事务重新预览/同步，不手写发现副本/hash |
| `docs/implementation/puzzle-authoring-docs-20261031.md` | 本轮回执 | 保留需要的证据后撤销新增回执及对应入链 |

本批检查输出和辅助脚本位于同批`.utmp`目录，继续保留；没有为回退删除失败证据、用户草稿或存档。本轮回退仅涉及文档/维护源，不需要Unity编译；如后续功能代码已变，应另按其批次回执回退并主动MCP编译。


## 5. 后续追加：创建器参数和留空白块（2026-10-31）

用户要求将新建时选择尺寸/入口出口、进入编辑后白块标记应留空区域、编辑中继续修改这些参数放在计划后段。已追加到拼图规范第9节、主执行计划第0.4节的J08-a—J08-c；J08父项原存量范围保留，新增子项均待开始，在J04/J05后、J09收束前实施。没有重排编号、回退另一对话已有状态或改变当前执行入口。

本次仅修改本回执、`docs/design/editor/windward-room-puzzle-authoring-spec.md`及`docs/implementation/legacy-level-reconstruction-execution-plan-20261031.md`三份文档。当前计划已包含另一执行对话的R1进度，本次保留，未独立验收其运行结论。未改Skill维护源/发现副本或安装状态，避免打断其现用版本；实现后的Skill更新纳入J09。

原字节及哈希备份位于`.utmp/room-creation-guides-20261031-171530/before/`，完整Git与环境快照、文档审计保存在同批目录。回退只撤本次规范第9节、计划第0.4节与J08行新增说明、回执第5节；先比较后续修改，不整文件覆盖其他对话。无代码/资源修改，无Unity操作、编译、Play或构建；不新增任何功能通过项。


同轮后续补充：用户明确最终结果必须是全部旧关使用新框架实现、补齐必要连接关并可试玩。已写入规范第10节和主计划页首/第0.5节，新增M4.04连接关清单与制作、M6.05最终试玩交付；原M编号不重排，M子项由37增至39。M7标为后续可选正式采用准备，不因本次试玩交付自动实施。所有新项只记录需求，未新增实现、编译或运行结果。回退时再仅撤本段、规范第10节及计划对应新增目标/任务/阶段计数差异，保留其他对话的状态更新。


接口数量澄清：入口和出口各自可变且无需相等，一进两出、多进一出、多进多出、双向与同边多口均需支持；固定槽网不规定必须开几个口。已写入规范第2.2/9.1/9.3节及J08-a/J08-c验收，连续宽口仍算一个接口。编辑时可逐个增删，删除已连接接口必须处理受影响边。本次细化前的三份原字节另存同批`before-port-counts/`；只反向撤回这一增补，勿覆盖其他执行对话。仍仅改文档。
