# S7 序章检查点与森林首段增量（2026-10-24）

> 2026-10-25后续：[上层连接与贴纸10／5](S7-upper-mushroom-routes-20261025.md)已补齐从上层原检查点到蘑菇房、Mushroom Forest及两点物理收集。下文保留当时状态；下层到上层检查点本身仍未闭合，不由受控起点覆盖。

## 当前结论

序章第一、第四原检查点的死亡恢复及恢复后继续走跳已通过。森林正式入口→First Step→Broken Road、三座塌陷平台→右侧两墙接力→`forest-sticker-4` 真实收集与落盘已补证。Broken Road 上层连接仍失败／未闭合，Jump using Mushroom 及其后房间、其余九个森林贴纸的物理路线仍待补；S7 不整体收束。

Ember 0.22.0，platformer-2d 0.11.3，封存 hash `638e948a428eaa1d1f256e67d414776a`，Unity 6000.5.4f1。起始编辑态 FrameworkScene、编译／更新均否，Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 与已验证程序集一致。没有修改 Assets 脚本或资源，因此没有请求无必要的项目重编译；动态诊断片段不是项目编译证据。

复用已有 LaunchManual，仅启动一次，隔离存储 `Library/WindwardS4/20261024-232611-df22c3`，见[入口日志](evidence/s4-keyboard-manual-20261024-232611-df22c3.tsv)。按当前包正式 MCP 规则重连，第3次恢复，没有重复启动。全程未重新部署、重建资产、修改框架或 PackageCache、提交或推送。

## 序章检查点补验

使用[死亡诊断片段](evidence/s7-checkpoint-death-probe-20261024.cs.txt)调用既有 ManualDeath：暂时将既有伤害触发器安排到玩家位置，接正式接触／死亡／复生流程，随后恢复触发器。这是受控伤害，不冒充自然坠落路线。

| 原检查点 | 基线与结果 | 证据 |
| --- | --- | --- |
| 第一房 `prologue/690271518/...` | 233051自然走入原触发器；死亡1次、恢复1次，目标(-17,-5.5)，自然落地(-17,-6.36)，支撑和控制恢复；随后真实走跳到首阶(-7.72,-4.36) | [死亡报告](evidence/s7-checkpoint-death-20261024-233119.json)、[恢复后输入](evidence/s7-route-20261024-233133.tsv) |
| 第四房 `prologue/1791416312/...` | 原触发器自然激活已有上一轮证据，本轮通过公开 ActivateCheckpoint 安排目标，避免重跑前三房；死亡1次、恢复1次，目标(104.5,10.75)，自然落地(104.5,6.64)，支撑和控制恢复；随后走跳到(109.96,8.64) | [死亡报告](evidence/s7-checkpoint-death-20261024-233155.json)、[恢复后输入](evidence/s7-route-20261024-233205.tsv) |

[汇总](evidence/s7-prologue-checkpoints-continue-20261024.json) PASSED。第四点的基线安排不新增“自然触发”证明；与上一轮第二／第三点的真实死亡后继续证据合并，序章四原检查点已有各自恢复后继续范围。没有推定三关40点全部通过。

## 森林新路线与物理收集

序章补验后用现有 ManualLevel("forest") 准备正式森林入口；这次受控准备不重复声称序章自然转场。后续仅使用正式 gameplay 通道的虚拟键盘输入，没有传送、直接修改速度或调用拾取 API。沿用 V2 输入探针及设备恢复，完整15段索引见[轨迹索引](evidence/s7-checkpoint-forest-route-index-20261024.json)，各段均有计划文件。SEGMENT_DONE 仅表示输入结束，失败段同样有该标记。

| 范围 | 证据与判定 |
| --- | --- |
| 森林入口阶梯、高墙、挥旗间隙→Broken Road | [233309](evidence/s7-route-20261024-233309.tsv)、[233322](evidence/s7-route-20261024-233322.tsv)、[233351](evidence/s7-route-20261024-233351.tsv)、[233416](evidence/s7-route-20261024-233416.tsv)。无森林新增死亡，抵达(25.525,2.64)并激活 `forest/518576824/6271823670815076622/checkpoint-9025530827235013759`。实际房间连接是 First Step→Broken Road；Jump using Mushroom 在上方，资料枚举顺序不是路线顺序。 |
| Broken Road 三塌陷平台→右侧低地 | [233737](evidence/s7-route-20261024-233737.tsv)连续踏过(35,2.25)、(41.5,4.25)、(48.5,1.25)，到(55.765,1.64)。只验证路线连接，不重跑塌陷生命周期专项。 |
| 右侧竖井→贴纸4 | [234035](evidence/s7-route-20261024-234035.tsv)两墙交替接力越过柱顶，自然接触(52.5,14.25)的贴纸，最终(51.301,12.64)稳定落地。[拾取报告](evidence/s7-forest-sticker4-20261024.json) PASSED：Collected=true、Commits=1、LastSaveSucceeded=true、LastError=null，背包准确为 `pickup:forest-sticker-4`／typeId4。 |
| 原槽读取 | [修正后的读盘报告](evidence/s7-forest-disk-recheck-20261024.json)：RunId `a64ed649481449d2826973c2b72d4670`，forest／Broken Road原检查点，贴纸4与背包实例一致，死亡6；复生后在(22.5,2.64)稳定支撑。没有另起Play重复恢复隐藏专项。 |

这里是包含失败和段间观测停顿的可达性证据，不是无停顿／零死亡速通或帧率基准。两个序章受控死亡之后，森林新增4次死亡，最终累计6次。

## 保留的失败与未完成部分

- 233808：首次右侧攀爬，墙跳后松开 Space 过早，下降未接住对侧墙，死亡恢复。
- 233846：攀爬到约Y11.93后未完成下一墙跳，回落死亡。没有由此调整跳跃数值。
- 233917、233950：到达竖井中上部但未越过柱顶，最终回到右侧低地；不计通过，不新增死亡。234035改为在右墙重新触发跳跃后向左越顶，真实取得贴纸。
- 234122：尝试从右上层向左挥旗，未落到中柱顶，落在第一塌陷平台；观测停顿期间平台塌陷，后续已恢复到入口，死亡计数4→5。段内轨迹结束时尚活着，不能声称该TSV记录了完整死亡过程。
- 234227：左侧上攀尝试未接续墙跳，死亡5→6。Broken Road 上层检查点(26,13.5)及其到 Jump using Mushroom 的连接仍未通过。下次先核对中柱侧壁／左侧悬垂的原路线，再规划输入，不盲目重复这些失败计划。
- [首次读盘导出](evidence/s7-forest-disk-20261024.json)失败于诊断JSON序列化 Unity Vector2.normalized 自引用，内容是异常文本而非有效JSON报告；未写存档。随后诊断编译曾误用 `CheckpointProgress.Progress`（实际公开属性为 `Project`），该片段未执行。按源码改为只导出明确字段后的读盘成功，见上方 recheck；不覆盖首次失败。

## 危险带差异

Falling Mantis 只做本轮只读复核：[原数据摘录](evidence/s7-falling-mantis-hazard-source-20261024.json)来自 `Migration/Mountain/checkpoint-support-boxes.json`，对应原 `Danger.prefab:88`、实例1817493789；[正式运行时](evidence/s7-falling-mantis-hazard-runtime-20261024.json)范围X约[171.0002,190.9998]、Y约[161.75,162.75]，active/enabled/trigger均true，与来源精度内一致。

未关闭或移动危险带。S4在(182.46,163.05)上载具前死亡与S3白盒通过的差异仍存在，参见[S4组合首次失败](S4-product-progress-and-combination-20261023.md)。本次没有到达该房，不能将静态／运行时几何一致当成原解法已通过。

## 工具异常与保护边界

[Console证据](evidence/s7-screenshot-console-20261024.json)保留5条同类错误：MCP `ScreenshotUtility.CaptureCompositedAfterFrame` 第196行触发 PlayerLoop recursive call。调用链来自 MCP 截图，无业务脚本帧；停止使用该组合截图路径，不修改本地MCP依赖绕过，也不将本轮描述为Console全绿。截图只用于布局参考，不作为稳定帧时间或完整物理通过证据。

[结束保护核验](evidence/s7-checkpoint-forest-end-protected-20261024.json)82/82一致。所有新内容是文档、诊断片段和证据；已认可手感、输入配置、生产脚本与资产未修改。诊断Play结束后恢复 runInBackground=false；最终现场见同目录 `s7-checkpoint-forest-final-editor-20261024.json`。

下一步：先补 Broken Road 上层原检查点→Jump using Mushroom 的物理连接，随后贴纸10／5及未覆盖房间连接；复用既有S3专项，单独解决 Falling Mantis 正式危险带路线。森林剩余九点物理收集、后续分支、山顶连接、S7全路线与S8构建仍未完成。
