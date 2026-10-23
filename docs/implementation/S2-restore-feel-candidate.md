# S2 还原手感独立候选与键盘对比

2026-10-19 后续节奏校准见[独立诊断与契约交接](S2-jump-rhythm-gap.md)：当前方案保留；更快重力诊断使特殊跳退化，已拒收，未替换本候选。

2026-10-19。Unity 6000.5.4f1 / Ember 0.20.1 / platformer-2d 0.6.0。按用户要求恢复基础移动、地空惯性并校准普通长短跳；Mountain、框架和 PackageCache 只读。手柄暂缓，S2 不签收。

## 方案与实际改动

使用 ember-platformer-tune-feel，门禁实际返回 READY。通过 `PlayerSchemeWorkflow.Copy` 从 WindwardFlagScheme 创建完整独立 `Assets/GameResource/Resources/Config/WindwardPlayer/WindwardRestoreFeelCandidate.asset`，通过 SerializedObject/Undo 修改并 Validate/Save。未设置项目默认、未修改原白盒 Config、未更换图或动画。最终检查原方案 speed=5/launch=14、候选 speed=10/launch=15.6，Movement/Jump 均不共享；[校验记录](evidence/s2-restore-feel-validation.json)。

| 字段 | 原白盒 → 候选 | 依据 |
| --- | --- | --- |
| 地面速度 | 5 → 10 | 旧 Player.prefab ±10 |
| 地面渐变 | 关闭 → 开启 | 恢复地面惯性 |
| 地面加速/刹车/转向 | 未生效的40/50/60 → 120/90/120 | 旧每1/60秒增量2/1.5/2换算 |
| 独立空中/空中渐变 | 关闭 → 开启 | 恢复独立空中惯性 |
| 空中速度/加速/刹车/转向 | 继承即时5 → 10/60/60/60 | 旧常规每步增量1；超速分支未逐条复制 |
| 普通跳初速度/松键限速 | 14/4 → 15.6/8 | 校准长跳约4、40ms短跳约1.6的高度范围 |
| 重力/墙跳/挥旗时窗/风 | 不变 | 避免扩大本轮修改面 |

完整[参数差异](evidence/s2-restore-feel-candidate-diff.txt)。能力范围不变：基础移动、跳跃、墙滑/墙跳、项目挥旗；未新增冲刺、空中普通二段跳、落地硬直或翻滚。

项目自有 `WindwardFlagDefinition` 的旗跳初速度原来错误地使用普通跳的 Feel.LaunchSpeed。本轮改为已有项目 ReboundSpeed（14），解除普通跳调参对特殊跳起跳速度的耦合。当前普通挥旗回弹和旗跳均仍为14，重力仍为3。恢复水平惯性会改变自由控制阶段的滑行，不能声称特殊跳整条轨迹逐帧不变；本轮验证初速度、单次风/音效、落地及原缺口可达。

## 真实测量与原路线

使用正式 Main→白盒→Main、隔离键盘、原地出生与相同按键请求；原路线使用同样来源场景、台阶/缺口/墙顶，不改碰撞几何。Enter 通过临时克隆 PlayerConfig 和公开 SelectScheme/PlayerEntryRequest 选候选，准备完成后释放临时 Config，运行使用冻结配置。finally 恢复输入设备、后台与候选引用。fixedDeltaTime约0.02，targetFPS=-1、VSync=0，不作为多帧率稳定性验收。

| 实测 | 原白盒 | 候选 |
| --- | --- | --- |
| 稳态地速 | 5 | 10 |
| 首个正速度样本到全速 | 0秒 | 约0.08秒（5个物理步） |
| 地面松键滑行距离 | 0 | 约0.46 |
| 40ms请求短跳高度/滞空 | 0.7575 / 0.422秒 | 1.5974 / 0.674秒 |
| 600ms请求长跳高度/滞空 | 3.1909 / 0.969秒 | 3.9800 / 1.066秒 |
| 空中松键 | 原即时归零 | 无墙接触的探针中7.2→4.8（40ms请求） |
| 特殊旗跳初速度 | 14 | 14 |
| 原两级台阶→旗跳缺口→墙滑/墙跳上三单位墙顶 | 通过 | 通过 |

时间是输入请求和观测值，非精确输入延迟。高度从实际脚底稳定出生至最高位置，滞空覆盖真实离地与着地，未用 Jump 状态片段冒充完整滞空。轨迹在 `evidence/restore-feel/`，[起步样本汇总](evidence/s2-restore-feel-trace-summary.txt)。

基线白盒结果在[第一份报告](evidence/s2-restore-feel-gap-setup-failed.txt)，基线路线及候选移动/跳高在[第二份报告](evidence/s2-restore-feel-air-observation-failed.txt)，候选无墙空中/特殊跳/台阶/缺口在[后续报告](evidence/s2-restore-feel-wall-approach-failed.txt)，最终候选墙顶连续路线在[最终续跑报告](evidence/s2-restore-feel.txt)。这些报告部分以失败结束，表中的通过项取自明确 PASS/OBS；最终续跑只跑候选路线，不冒称一份报告完整重跑所有用例，不累加为独立验收数量。

## 失败与修正

1. 新增脚本未被 scripts-only 刷新导入，编译找不到 partial 成员；完整导入后编译通过，[导入失败](evidence/s2-restore-feel-import-failed.txt)。
2. 公共路线脚本将低速基线停在x≈-2.65，距缺口过远；按实际刹车距离调整接近点。保留 `s2-restore-feel-gap-setup-failed.tsv`，未修改场景/玩法以通过测试。
3. 空中直接读 Motor 的时机不适合对比，改读同相位 MotionTrace；进一步复验发现候选高速已撞白盒x≈-6.515障碍，才是归零的重要原因。缩短自由空中输入为120ms并要求左右无墙。两份失败报告/轨迹均保留（air-observation-failed、air-wall-failed），不将它报告为模板惯性缺陷。
4. 普通跳调高后，原200ms接墙跳直接越过目标墙；脚本等待墙滑跑到x≈15的另一面墙而失败。候选接墙改为100ms，仍要求真实wall-slide、wall-jump和原墙顶落地。保留 wall-approach-failed 报告/轨迹，不把直接跳上墙算墙跳通过。两方案输入时长因此不同，不宣称同键序复刻。

最终脚本编译、两个方案正式 Validate、运行后 Console 0 错误。本轮只恢复和校准，不添加新玩法。

## 体验入口与剩余限制

菜单 `Windward/Acceptance/S2 Restore Feel Keyboard Manual` 使用独立候选进入原S2白盒；原 `S2 Keyboard Manual` 保留基线，可分别体验。候选不成为发行默认，不改变下次玩家开发工具选择。人工观察器继续只读真实键盘。

普通跳采用模板弹道，长短跳高度接近旧规则目标，但**没有复刻旧恒速保持期、旧跳跃总时长或首步+5水平助推**。尤其当前普通长跳滞空仍约1.07秒，不能称为已完全还原旧节奏。旧超速细分规则与模板单一braking存在差异。后续依据用户体验和原路线验证继续校准；不得仅为改滞空直接提高共享重力而破坏特殊跳。

本轮原路线仅序章已抽取局部，不是完整三关。候选多帧率、完整A01—A19、构建未签收。人工观感/听感仍待用户，特殊跳初速度与路线通过不等于全部表现回归。S2 门槛保持未完成。

本轮结束已实际启动候选人工白盒：Play=true、frame=1403，运行冻结 speed=10、launch=15.6、gravityScale=3；真实键盘观察器就绪，记录 evidence/s2-keyboard-manual-20261019-033509.tsv。最终 Console 0 错误。当前待用户操作，不记人工通过。
