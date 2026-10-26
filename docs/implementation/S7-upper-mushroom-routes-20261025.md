# S7 上层连接与贴纸10／5（2026-10-25）

## 本轮结论与范围

Broken Road 上层原检查点→Jump using Mushroom 的键盘物理连接通过；同一玩家继续真实取得贴纸10，穿过正式危险柱到 Mushroom Forest，再通过四株蘑菇接力与挥旗取得贴纸5。两个拾取均仅提交1次、保存成功；同槽读盘确认两个收集ID、背包类型10／5、最终原检查点与RunId一致。[最终报告](evidence/s7-upper-stickers-result-20261025.json) PASSED。

这是从上层检查点受控起点开始、含失败与观测停顿的路线，不是从森林入口零死亡连续通关，也没有证明所有原解法或全部分支。上一轮 Broken Road **下层→上层原检查点**仍未闭合；本轮不会以受控起点替代它。森林物理贴纸证据累计4／10／5三点，剩余七点待补。S7整体及S8构建未完成。

## 真实状态与准备

- 实际 Ember 0.22.0、platformer-2d 0.11.3、模板hash `638e948a428eaa1d1f256e67d414776a`、Unity6000.5.4f1。起始FrameworkScene编辑态、非编译／更新，Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 与上一轮一致。
- 完整读取当前包 `Documentation~/maintenance/unity-validation.md`，使用Unity MCP技能。没有修改生产代码、asmdef、场景或资源，不触发无必要的项目编译；动态诊断片段不充当项目编译证据。
- 既有 LaunchManual 仅调用一次，创建新的隔离测试存储 `Library/WindwardS4/20261025-005621-62cf68`，保留上一轮存储与证据。没有复制／重建场景或候选。[入口TSV](evidence/s4-keyboard-manual-20261025-005621-62cf68.tsv)。Play域重载后首次工具查询失败，按30秒间隔重试，1～3次实例数0，第4次恢复同一工程；未重复启动。
- 复用 ManualLevel("forest") 准备正式场景，再通过公开 ActivateCheckpoint 指定 `forest/427226069/checkpoint-9025530827235013759`，既有 ManualDeath 接真实接触恢复，目标(26,13.5)，落地(26,12.64)。这一次死亡计入准备，不能算自然激活上层检查点。
- 首次诊断片段把void的ActivateCheckpoint赋给变量，CodeDOM拒绝编译，未执行；删除该赋值后才执行准备。仅诊断调用修正，项目C#未修改。
- 使用已有V2输入驱动。V3只在文档诊断片段中增加按实际高度和上升速度结束等待，用于在蘑菇弹射时提交下一组键盘输入；不改位置、速度、弹射或时间。见[V3片段](evidence/s7-route-driver-v3-20261025.cs.txt)。每段均释放虚拟键盘并恢复设备过滤与输入设置。

## 通过证据

22段完整输入／轨迹及首尾状态见[索引](evidence/s7-upper-route-index-20261025.json)，各段均有同名计划JSON。SEGMENT_DONE表示输入计划结束，失败段也会输出，不代表PASS。

| 范围 | 路线与证据 |
| --- | --- |
| Broken Road上层→Jump using Mushroom | [010237](evidence/s7-route-20261025-010237.tsv)：从(26,12.64)向左起跳，沿X23～27竖井交替墙跳，越过边界并落地(30.519,23.64)。自然激活 `forest/75565365/6271823670815076622/checkpoint-9025530827235013759`。[连接记录](evidence/s7-upper-connection-20261025.json)。 |
| 蘑菇房贴纸10 | 010443首次真实接触蘑菇，轨迹记录向上速度20；010657完成弹射→向左挥旗回弹→左侧两次墙跳→隐藏平台，再跳跃接触(24.25,39.25)贴纸。[成功轨迹](evidence/s7-route-20261025-010657.tsv)、[拾取记录](evidence/s7-sticker10-20261025.json)。Collected=true、Commits=1、LastSaveSucceeded=true。 |
| 蘑菇房正式危险柱→Mushroom Forest | [010856](evidence/s7-route-20261025-010856.tsv)弹射后向右挥旗跨过危险柱，落到右侧低层通道；[010919](evidence/s7-route-20261025-010919.tsv)穿过原房间连接并落地(66.56,16.64)。随后010946进入原下层检查点和第一株蘑菇。 |
| Mushroom Forest四株蘑菇→贴纸5 | 011045证明(78,15.75)→(86,18.75)转接；011406完成到(76,24.75)的转接并保持弹射；011429接到(82,29.75)；[011452](evidence/s7-route-20261025-011452.tsv)再次挥旗到右上平台，自然收集(95.75,34.25)贴纸5，激活 `forest/315962002/checkpoint-9025530827235013759`，最终(96.16,33.64)稳定落地。 |
| 保存成果 | [最终读盘](evidence/s7-upper-stickers-result-20261025.json)：RunId `fee377800af14ed09f7af817f6dd5d2b`；collectedPickupIds仅含本轮新槽真实取得的10、5，bag准确为 `pickup:forest-sticker-10`／type10与 `pickup:forest-sticker-5`／type5。两个组件各Commits=1、LastSaveSucceeded=true、LastError=null。没有调用TryCollect或产品授予API，没有重复新Play恢复隐藏专项。 |

所有路线仅用既有移动、跳跃、墙跳、左右挥旗和机关弹射。读取源码确认挥旗按左右朝向生成风，没有引入向上瞄准能力。没有改PlayerFeel、重力、风公式、机关速度或危险体积。

## 失败与过程限制

- 010200：首段向右跳受悬垂限制，回落下层。之后使用一次受控ManualDeath回到上层原检查点；本次准备／回位累计2次死亡，不当作自然路线死亡。
- 010316、010341、010422：台阶接近不足、没有到预期蘑菇；不计弹射成功。010443才实际接触。
- 010527：向左挥旗后高度／距离不足，回落入口；010611已接左壁两次墙跳但过早松键，未回到上层平台；010630的输入计划对第二次墙跳用了起始就满足的minX条件，导致该段立即结束。010657移除该提前结束条件并保持跳跃完成。上述均保留，无额外死亡。
- 010749：隐藏平台向右上跳遇悬垂，落回蘑菇前台阶，未通过预期右向段。
- 010820：错误把中间柱当落脚点，在(41.749,30.696)接触正式危险体，死亡2→3。只读核对危险X[41.38,44.63]、Y[22.50,30.25]；[危险记录](evidence/s7-mushroom-hazards-20261025.json)。010856改用挥旗跨越，危险不动。
- 011016：第一株→右侧第二株仅用水平输入，高度不足，坠落死亡3→4；011045加入原挥旗接力后接上。
- 011109：第二株→左上株出旗／横移时机不足，未接住上层蘑菇，死亡4→5。
- 011329：已到左上株并真实弹射，但之后多余左移落回左侧下层安全地形；没有新增死亡。011406调整停止横移的位置，保持在该蘑菇弹射范围，随后继续上方路线。

最终死亡5次＝2次受控准备／回位＋3次真实路线失败。计时包含诊断观测停顿，不是速通或性能基准。来源几何与运行时采样用于规划，不能单独证明可达；原房间来源见[三房地图索引](evidence/s7-upper-source-plan-20261025.json)，运行时边界见[上层采样](evidence/s7-upper-surfaces-20261025.json)、[Mushroom Forest采样及危险](evidence/s7-mushroom-forest-surfaces-20261025.json)。

## 保护与下一步

[起始](evidence/s7-upper-start-protected-20261025.json)及[结束](evidence/s7-upper-end-protected-20261025.json)82项全部一致。没有调用已知异常的MCP截图路径；[本轮Console](evidence/s7-upper-console-20261025.json)错误／警告0，上一轮截图异常证据保留，未声称该工具已修复。没有重跑S3／S4／S5／S6专项、贴纸4路线或序章通过用例，没有升级、部署、提交、推送。

诊断Play已释放，runInBackground恢复false，最终现场见[编辑器记录](evidence/s7-upper-final-editor-20261025.json)。下一步可从Mushroom Forest右上原检查点继续到后续房间，补其余七个森林贴纸物理路线；Broken Road下层→上层连接与Falling Mantis正式危险带路线仍独立保留。山顶连接、全分支、手柄和S8构建不在本次通过范围。

后续增量已记录于 [Mushroom Forest后续连接与贴纸6](S7-after-mushroom-routes-20261025.md)，上文下一步为当时状态。
