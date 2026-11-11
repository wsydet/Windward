# 森林 M1 执行 R2：真实输入、通行与恢复

2026-10-31，`C:\Users\wuyu\My\Windward`。本批承接 R1 已完成的 M0.01—M0.05、J02/J03；用户明确“授权了，你可以继续了”，完成 M0.06，并实际执行已说明的 T01—T08 定向验证。未解除 M3 暂缓，未构建、部署、采用正式路线、迁移旧档或提交发布。

本批实际完成M0.06，M0为6/6；M1限定分项完成6/8，M1.06返程仍未闭合，M1.08默认点通过、原低点未通过。J系列维持3/9，下一项J04/J05，未提前扩展J08。本批全部组合长链均未整体通过；独立分项按原始帧、里程碑和正式清理分别判断。所有失败保持原目录。

## 本批实现与保护

正式试玩的隔离冻结原来依赖 `PlayerEditorAccess.Available`，后者要求 FSM 开发模块开启。当前项目只启用原有 authoring/trial，正式 LevelTrial 会因此丢失 acceptance 标记。本批仅修正 `PlayerDevelopmentEnvironment.Freeze`：从正式下一次试玩标记读取 acceptance，再要求 `RequireSession(true)` 的 LevelTrial 权限；新库仍由原流程在 Init 前生成。不启用 FSM，不回退真实存档库。

新增显式 `WindwardForestMigrationAcceptance` 驱动：使用现有五组预设和 `WindwardRoomGraphWindow.Start` 正式入口、新隔离库、真实键盘输入，观察 Powers/状态/触牌成功提交/实体门/跨界/检查点/死亡恢复/表现与清理；不写玩家坐标、生命、能力或机关。仅可显式启动声明的 M1 用例，不自动重放历史全矩阵。单次入口最多等待 300 秒，Ready 后 180 秒，步骤最多 45 秒；结束恢复输入设备并调用正式 Stop。

每批源码修改均主动通过 MCP 请求编译。最终编译、加载与 Console 证据在同批证据目录；不能用刷新请求或 MCP 重连替代完成证明。历史早期驱动的短脉冲、入口等待、步骤切换与观察器错误均保留，不当作产品能力失败或通过。

本批起始保护 39,900 份既有文件、47 项原缺失记录，约 2.27GB 指纹，493 份原字节副本，并额外保存正式隔离入口源码原字节及哈希。原字节与完整指纹位于 `.utmp/forest-m1-20261031-r2/`。另保护包内字体相关 106 文件，仅比较，未修改 PackageCache。

最终逐文件比较为39,897份原文件字节不变、原47缺失项仍缺失，仅3份既有文件改变：隔离冻结入口源码、执行计划、阶段2主文档；没有原场景/房间/图/Profile/资源/meta/GUID/存档差异，106份包内字体无变化。见[保护对账](evidence/forest-m1-20261031-r2/protection-after.json)、[完整Git现场](evidence/forest-m1-20261031-r2/git-status-after.txt)、[新增文件哈希与证据链接核对](evidence/forest-m1-20261031-r2/new-file-inventory.json)。未恢复原47缺失项，没有SaveAll、Discard、Git清理或回到HEAD。

## 固定编号结果

| 编号 | 结果 | 证据与范围 |
|---|---|---|
| M0.06 | 已完成 | [授权记录](evidence/forest-m1-20261031-r2/authorization.json)，只覆盖本批M1，M3暂缓保持 |
| M1.01 / T01 | 已完成 | Ready真实F移动/地跳/挥旗消耗，before F空中贴墙新按跳与向墙下降均不执行W；由独立分项组合，不宣称任一失败组合整轮通过。 [T03记录](evidence/forest-m1-20261031-r2/T03-T07-120307-f4944a5b50c642eebda32cf2277f7bab/)、[T03记录](evidence/forest-m1-20261031-r2/T03-T07-before-gate-position-diagnostic-113733-8878a77df3b84086a075bfe2cc14fa4b/) |
| M1.02 / T02 | 已完成 | Spent初始0请求拒绝，原合法地跳/落地刷新后生成1次，全程实际F；不把0次解释为永久禁止，墙技禁止同时引用同一未变运行时代码及before F的T01实体分项。 [T02记录](evidence/forest-m1-20261031-r2/T02-095453-a973259fbe8b40f4a25135ac64b639a0/)、[T03记录](evidence/forest-m1-20261031-r2/T03-T07-before-gate-position-diagnostic-113733-8878a77df3b84086a075bfe2cc14fa4b/) |
| M1.03 / T03 | 已完成 | Bottom before F真实到牌并接触提交；另由正式Position独立诊断未提交事件前实体门拒绝，无跨界。诊断复用原Right/2坐标，无after事件种子，无Play中搬对象，不冒充同一条未触牌主路或正式授旗资格。 [T03记录](evidence/forest-m1-20261031-r2/T03-T07-120307-f4944a5b50c642eebda32cf2277f7bab/)、[T03记录](evidence/forest-m1-20261031-r2/T03-T07-before-gate-position-diagnostic-113733-8878a77df3b84086a075bfe2cc14fa4b/) |
| M1.04 / T04 | 已完成 | 同Bottom会话实际触牌提交1次，owned只新增W，墙滑/墙跳状态均发生，提示pending转completed，未改变挥旗资源配置。 [T03记录](evidence/forest-m1-20261031-r2/T03-T07-120307-f4944a5b50c642eebda32cf2277f7bab/) |
| M1.05 / T05 | 已完成 | 同解锁会话真实跨入MushroomForest并继续返程操作；稳定加载集合按实际保留检查点计算，目标镜头、玩家/run/旗Session和唯一表现所有者连续，BGM启动1次。不是J06延迟复用验收。 [T03记录](evidence/forest-m1-20261031-r2/T03-T07-120307-f4944a5b50c642eebda32cf2277f7bab/)、[T03记录](evidence/forest-m1-20261031-r2/T03-T07-120917-326a15491bba4e9eaed096ecc1dc5466/) |
| M1.06 / T06 | 失败待修 | 尚未在同解锁会话真实返回BrokenRoad/FirstStep。右侧原台阶返程触及第二原危险区，不据此认定几何无解；没有修改能力、出生、场景或碰撞。 [T03记录](evidence/forest-m1-20261031-r2/T03-T07-120307-f4944a5b50c642eebda32cf2277f7bab/)、[T03记录](evidence/forest-m1-20261031-r2/T03-T07-120917-326a15491bba4e9eaed096ecc1dc5466/) |
| M1.07 / T07 | 已完成 | 真实危险柱死亡，完整恢复健康/控制/检查点镜头/依赖后实际输入继续移动，owned与完成事件及当地FW保留。随后T06再次死亡不覆盖本分项，也不将组合记通过。 [T03记录](evidence/forest-m1-20261031-r2/T03-T07-120307-f4944a5b50c642eebda32cf2277f7bab/)、[T03记录](evidence/forest-m1-20261031-r2/T03-T07-120917-326a15491bba4e9eaed096ecc1dc5466/) |
| M1.08 / T08 | 失败待修 | 默认点短路独立通过；最新原低检查点完整F路线仍未通过，具体按原始帧；不以默认点或到达中段上层代替全路线。 [T08记录](evidence/forest-m1-20261031-r2/T08-default-100804-8be5905282704cad8898cbaa34524979/)、[T08记录](evidence/forest-m1-20261031-r2/T08-low-121747-41e3c804e86a481b972eacc31e14fb58/) |

## 证据与未覆盖

最终现场见[live-state-final.json](evidence/forest-m1-20261031-r2/live-state-final.json)和[Console](evidence/forest-m1-20261031-r2/console-final.json)：B02Candidate干净、非Play/Trial/清理/编译/导入，本批M1键盘0。另有3个`Windward progression input`命名设备，旧验收驱动未激活；它们不由本批M1驱动创建，未擅自删除，也不假定其创建时点。因此“本批输入清理通过”不等于全编辑器没有任何旧虚拟设备。编辑态原B02仍有1个Player，不是运行会话泄漏。

E05-R3/W19与W21新增的是森林首段限定真实输入、触牌、物理跨口及恢复分项证据；整体条目仍不签收。E05-R4/W20评级/X、全部旧关路线、必要连接关、独立构建与人工体验没有新增通过项。

主目录：[M1 R2 证据](evidence/forest-m1-20261031-r2/)。每轮包含 request、entry（实际隔离库）、frames、result 和 cleanup；分项结果与组合总结果分别保留。首轮入口超时没有输入帧，其清理保留中止错误，不能作为成功清理样本。

[结果审计](evidence/forest-m1-20261031-r2/result-audit.json)只核对本批指定用例和当前图的依赖集合，不声称全森林、构建或人工体验通过。[M/J 共用缺口矩阵](reconstruction-runtime-gap-matrix-20261031.md)合并后续真实接口/运行差项，J05 样板先于 J08 扩展。J08-a—c、M4.04 的必要连接关 K01+、M6.05 全部旧关和完整可试玩候选的新增要求保持原编号与后段依赖。

正式前序授旗仍未接线。隔离 F 初态、诊断种事件和纯 Grant 不能证明正式取得资格，本批也不这样宣称。未运行旧 M3 25 项、108 旧矩阵、全森林路线或构建；未进行人工体验验收。


### 编译、运行与人工边界

最后源码为R17。主动编译请求后，11:51:04Z完成回调落盘；12:00:46Z只读确认新Editor MVID `471365a4-9842-4c2a-bdb3-e33b1c5f18ad`、Player Editor `5792cde9-a870-437f-8370-34be18b8e27f`、Runtime `58d1f6b2-b60b-4ef4-be30-f21df26c1bc3` 已加载，非编译、非导入、无脚本编译失败，再读取Console0后运行。见[加载证明](evidence/forest-m1-20261031-r2/compile-r17-loaded.json)、[入Play前Console](evidence/forest-m1-20261031-r2/console-r17-before-play.json)。随后只使用已编译驱动和记录下来的真实输入宏，没有继续改C#或场景资源。

新增驱动GUID为`ef2c1719b495bbe4985fbfcb27118296`。R13曾遇恢复请求成功但最新代码仍未导入，已保留stale-loaded证据并另发真实编译完成后继续，未把空Console当成导入证明。一次早期组合入口在Console读取失败后误继续启动，该轮保留为诊断，不作为本回执选取的干净主路线证明。

正式Position门诊断使用现有Right/2出生坐标(58.25,22.66)，保留Bottom before F Profile与零完成事件；它不是after诊断种事件，不是Play中搬对象。主路从Bottom的F初态实际到牌、独立诊断的事件前门拒绝，两者组合覆盖计划明确允许拆开的T03范围。二者均不能冒充尚未接线的正式前序授旗资格。

运行观察包含真实键盘事件、原蘑菇Launched事件、真实训练牌接触提交、实体门阻挡、墙动作状态、物理跨房、危险区伤害与完整复生。提示pending/completed、相机与背景/BGM所有者仅为运行状态观察，没有人工视觉/手感签收。固定槽静态匹配、全部旧关完整路线、独立构建、人工体验均未由本批证明。

本批最初预计30—60分钟，实际连同多轮编译、Play启动/连接恢复和输入驱动修正约三小时。保留入口55秒误超时、观察器Vector2递归序列化失败、过短跳跃按键、同帧转向挥旗、自动路线步骤超时、低点掉落及返程二次危险区死亡等全部失败。部分属于驱动问题；返程和低点未闭合不能据此认定关卡几何无解，也不能据此增加W/挥旗次数或搬出生点。

T05审计曾错误要求跨入MushroomForest立即把检查点改为目标房。实际检查点合法保留Jump，按实际检查点房及其邻接/依赖计算所需集合后，选取主路有43帧稳定闭合，另一次有35帧；原始帧未改，审计修正不冒充运行修复。新J06全部一跳物理邻居与延迟回收仍未实现。

### 本批安全停点与下一编号

M线继续原M1.06，复用实际已解锁会话的返程路线，先解决原右侧台阶上的减速/按键释放和危险区输入，再证明Jump→Broken→First及当地F/owned保留；若确认是实际接口缺口，先形成旧位置→标准槽/新位置、碰撞/出生/净空/引用影响方案，纳入J05样板，不临时批量改旧房。M1.08仍按原低点补完整路线，默认点结果不替代它。既有本批M1授权继续有效；M2实际运行须先M1闭合并冻结新范围，M3暂缓不解除。

J线下一编号J04（J02/J03已完成），J05复用既有相邻候选做真实标准样板后才开始J08存量覆盖。J08-a—c的创建前整数尺寸/可变且不等量出入口、白色留空提示及编辑接口事务，M4.04必要K01+连接关与M6.05全部旧关完整可试玩候选，均已在安全停点重读并纳入同一缺口矩阵，未改编号、未宣称实现。

## 逐文件回退

回退前停止正式试玩并确认清理结束，另保存回退时当前字节；先比较本回执收尾哈希，若文件后来又被改动，按本批 diff 合并回退，不能覆盖后续工作。

| 文件 | 本批前状态与回退来源 |
|---|---|
| `Assets/Game/Module/Player/Editor/PlayerDevelopmentEnvironment.cs` | 将 `.utmp/forest-m1-20261031-r2/before/Assets/Game/Module/Player/Editor/PlayerDevelopmentEnvironment.cs` 原字节复制回原路径；原 SHA256 为 `1b102cab9dd6edd81bfd4b847b19fa3c29df3127f3ff03f10b11844df1d9a5c9`。不动 `.meta`，不回到 Git HEAD。 |
| `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestMigrationAcceptance.cs` 与 `.meta` | 本批新增。将这两个文件一起移入本批 `.utmp` 隔离归档，保留源码与新 GUID；不要删除历史证据或其他旧驱动。 |
| `docs/implementation/legacy-level-reconstruction-execution-plan-20261031.md` | 本批前原字节位于 `before/` 同相对路径；只撤回 R2 进度和授权记录，保留 R1 与并行补充的 0.4/0.5、J08-a—c、M4.04、M6.05。 |
| `docs/implementation/stage2-0243-acceptance-20261028.md` | 使用 `before/` 同相对路径对照，撤回 R2 区块，保留其他历史与并行内容。 |
| 本回执、共用缺口矩阵及本批证据/辅助脚本 | 本批新增，按需归档，保留失败记录；它们不替代原场景、存档或资源。 |

源码回退后仍须主动通过 Unity MCP 请求编译，确认回退程序集已加载、非编译/非更新，再读取 Console。回退本批不能撤掉 R1 已完成的 J02/J03、PlayerEditorAccess 补齐和官方 Skill 同步；也不恢复任何全库 Git 状态。
