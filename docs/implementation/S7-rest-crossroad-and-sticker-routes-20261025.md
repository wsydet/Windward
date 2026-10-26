# S7 Rest 后续连接与贴纸路线（2026-10-25）

新增通过：**正式森林 Rest 原检查点 → Crossroad 原检查点 → Between Wall and Dandelion 原检查点连续物理连接与自然激活**。两处新检查点实际自动落盘；随后从 Between 原检查点自然返回 Crossroad，为另一未覆盖支路继续准备。贴纸8、12均未取得，不增加森林物理贴纸覆盖数。Flying Mantis → Lonely Sticker 按用户“不记得原解法”的答复继续保留缺口，本轮未再尝试。

## 真实状态、版本与保护

起始为 Windward@14c64878d656e2e5、Edit／FrameworkScene、无脏场景、非编译／非更新，Console错误／警告0。实际 Ember 0.22.0、platformer-2d 0.11.3、封存hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1；Assembly-CSharp MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 与上轮相同，见[版本记录](evidence/s7-rest-versions-20261025.json)。

本轮没有修改生产 C#／程序集／Assets／方案／手感／重力／风公式或机关碰撞，没有待编译代码，不触发多余 Unity 项目编译。MCP execute_code 动态 CodeDOM 探针的编译不冒充项目编译证据。既有[Git差异](evidence/s7-rest-existing-git-status-20261025.txt)保留，无升级、部署、提交、推送或发布。Mountain、框架、PackageCache只读。

[开始保护](evidence/s7-rest-start-protected-20261025.json)与[结束保护](evidence/s7-rest-end-protected-20261025.json)82项全部一致。未运行已通过的独立S3/S4/S5/S6专项、贴纸6／7或Dandelion Bounce→Rest；本轮路线的共享前段仅为尚未通过的新连接／分支提供必要起点，不作为独立重测报告。

一次 LaunchManual 产生[入口日志](evidence/s4-keyboard-manual-20261025-042817-9b8415.tsv)，隔离目录 `Library/WindwardS4/20261025-042817-9b8415`。启动期间动态工具注销，无待编译变更；按正式30秒间隔规则，第4次重连恢复，未重复启动。恢复session为 `8b122217-8061-4272-b255-231fdc9f0111`。正式进入森林后，仅以 Rest 原检查点公开恢复作一次受控准备，死亡计数1；不以该准备代替之前已通过的Dandelion→Rest路径。

## 新增通过证据

| 范围 | 实际路线与证据 |
| --- | --- |
| Rest原检查点至Crossroad | 从(207,96.64)开始，经原阶梯、右绕悬垂、空中挥旗回弹及动作结束后的新墙跳，落上原上层台阶和两格单向支撑。最终[044017](evidence/s7-route-20261025-044017.tsv)在开口内先垂直起跳，再靠右墙两次墙跳，落到(225.92,120.64)。[通过状态](evidence/s7-rest-crossroad-passed-20261025.json)为自然Crossroad checkpoint、ground=true、Region=Safe、Counting=false。全链未做第二次准备，死亡始终1；中途回落低处的失败计划保留。 |
| Crossroad至Between入口 | 沿[044115](evidence/s7-route-20261025-044115.tsv)向右越过台阶、穿原房间开口，在(246.83,120.64)落稳并自然激活 `forest/1399359012/6271823670815076622/checkpoint-9025530827235013759`。[入口结果](evidence/s7-crossroad-between-entry-20261025.json)。死亡保持1。 |
| 自然返回Crossroad | 贴纸8尝试后，从自然复生的Between原检查点沿[045711](evidence/s7-route-20261025-045711.tsv)左跳穿原开口、正常左行回到Crossroad，在(225.94,120.64)落地。自然保存Crossroad，死亡5，没有通过检查点API作第二次准备。此返回是贴纸12新分支的必要连接，不重跑S3完整出口专项。 |

[Crossroad首次磁盘摘要](evidence/s7-rest-crossroad-disk-20261025.json)记录自然检查点、deaths=1；[最终磁盘摘要](evidence/s7-rest-final-disk-20261025.json)记录返回后的Crossroad checkpoint、deaths=5。两者RunId均为 `4023641033d24425bbfb83b07b9ca394`、LevelId=forest，收集／背包／旗面为空。没有写正式用户槽，也没有再运行新Play续玩专项。存档时间是激活检查点时的快照，不将后续诊断等待计时差值当作保存丢失。

## 未覆盖贴纸8：已推进，未通过

[原实例位置](evidence/s7-rest-sticker-source-20261025.json)：贴纸8(247,133)，该房原检查点(246.75,120.75)，塌陷平台(248,125.25)。实际平台实体X[247,249]、Y[124.75,125.75]，站立探头中心(248,125.8)、半尺寸(.95,.08)，下方碰顶不能推定已从上方站立触发。

- 入口附近两次直接上攀在原柱底／平台下沿碰顶、回落；原上方局部诊断起点(246.45,128.65)不能替代从正式原检查点上来的证据。
- 后续从原地面用实际蘑菇与两株花接力。[事件日志](evidence/s7-rest-sticker8-launch-events-20261025.tsv)记录原蘑菇(20,10)、下层与上层花的(-15,10)分支，未调用TryLaunch／TryCollect等入口。左返尝试被原顶板挡住；向右接台地的尝试也未形成安全落地。
- 正式场景保留了独立候选未覆盖的危险带，见[实际危险范围](evidence/s7-between-actual-hazards-20261025.json)：底部X[250,281.5]、Y[112.75,113.75]；左台地X约[258.5,261.5]、Y[115.75,123.25]；上方X约[258.5,261.5]、Y[130.25,131.75]；右花附近X约[275.5,276.5]、Y[123.75,129.75]。
- **S3独立候选的台地落地不能直接作为正式危险带下的S7通过。** 045436最后采样(259.31,123.72)的玩家实体范围与左台地危险带重叠，随后死亡；045303上层向右回弹后的范围与上方危险带也重叠。未额外记录伤害来源ID，不把仅有末行的段落宣称为精确接触当步记录。

本轮贴纸8有4次自然死亡，全部保留：044930、045032结束后的回落、045303、045436。045216在蘑菇未触发时按新增前置条件超时停止，无新增死亡。最终Ready=true、Collected=false、Commits=0、LastError=null；LastSaveSucceeded=false是未拾取时默认值，**不是保存失败**。

## 未覆盖贴纸12：已推进到上部，未通过

从自然返回的Crossroad原检查点继续原墙面／跳跃／挥旗组合，全段死亡保持5，没有重新准备。实际到达130.64原台地、135.64小台阶、第一块原塌陷平台、147.64右高台、153.64右台地，以及最终(230.36,156.64)原中间平台。

[050423](evidence/s7-route-20261025-050423.tsv)补到第一块塌陷平台实接：平台(231.5,144.25)上落地145.64，短暂停稳后跳离，再面左挥旗自回弹向右，于(239.01,147.64)落稳；[事件](evidence/s7-rest-crossroad-collapse-events-20261025.tsv)包含Counting→Hidden→WaitingForClearance→Ready。这里只作为新分支组合证据，不重新执行A07专项。

[050623](evidence/s7-route-20261025-050623.tsv)从147.64平台先向外起跳、回弹和墙跳，到153.64台地。此前050543起点仍在上方实体覆盖范围，起跳碰顶后回落，未通过。

[051036](evidence/s7-route-20261025-051036.tsv)补齐起点制动后，绕第二块平台下沿并接原中间柱壁，最终在156.64原中间平台落稳。第二块塌陷平台(237,158.25)及贴纸12(237,162.75)的最后连接仍未完成。未将高处到达或第一平台通过扩大为贴纸通过。

为规划下一段，仅做了[右侧碰撞对象查询](evidence/s7-crossroad-right-opening-20261025.json)与[玩家尺寸局部净空采样](evidence/s7-crossroad-right-clearance-20261025.json)。Tilemap整体bounds不代表单格实心；局部净空也不证明存在连续可达路线，更不能据此宣布必须经邻房回返。原解法仍待针对性核对。

## 输入诊断与全部失败的解释边界

[30段完整索引](evidence/s7-rest-route-index-20261025.json)包含每段原计划、首尾状态及终止原因。SEGMENT_DONE只表示计划结束；CONDITION_TIMEOUT与ROUTE_ABORT_DEATH不算通过。最终全会话5次死亡＝1次Rest受控准备＋4次贴纸8自然失败，Rest连接和贴纸12尝试没有新增死亡。

| 记录 | 失败或修订范围 |
| --- | --- |
| 043449、043542 | 从悬垂下直接上跳／过近回弹碰顶，回到较低台阶。 |
| 043616 | 已取得左墙，但墙跳按键在挥旗动作结束前触发；043700增加等待InAction=false后的新按键，通过局部上层。 |
| 043726 | 从低一格起跳，未落上单向支撑，后续输入回落；043822先站高台阶再原地跳，实际落上单向平台。 |
| 043904 | 过早向右起跳碰Crossroad地板下沿；044017先在开口内垂直跳再接墙，正式连接通过。先前[s7-rest-crossroad-result](evidence/s7-rest-crossroad-result-20261025.json)是这次未通过后的状态，不是通过报告；通过文件另存为passed。 |
| 044221、044319 | 台边位置／回弹前起点不足，碰到柱底／塌陷下沿回落。 |
| 044930 | 从Crossroad一侧开始却未跳过入口台阶，预期蘑菇未触发，后续计划仍推进并坠落。随后增加前置条件超时即停止。 |
| 045032、045303、045436 | 真实机关接力或受风后的落点未避开正式危险带，相关死亡原样保留。 |
| 045216 | 蘑菇起点过近而未触发，CONDITION_TIMEOUT及时停止。 |
| 045807～050306 | 墙跳后横向距离、起点位置、悬垂和落地时机未满足目标；部分段达到高度却未落上平台。严格高度／落地门槛逐步补入，不将超时后的后续动作记成功。 |
| 050543、050840 | 起点未充分离开覆盖范围，或低速反馈制动未到计划点，碰顶回落；051036用实际停止距离预测修正诊断输入，局部中间平台落地通过。 |

驱动v17～v22保存在evidence。均从正式gameplay输入通道发送合成键盘，沿用onBeforeUpdate Dynamic时点、死亡中止和设备清理；v17等待动作正式结束，v18记录机关事件并可按事件结束段，v19～v21补严格前置／高度／落地门槛，v22将目标制动改为位置加实际速度停止距离预测。它们只影响诊断输入，未更改玩家Tick、速度、资格、私有字段或框架。每段结束移除虚拟键盘并恢复输入设置／设备过滤。

没有调用异常Unity MCP截图路径。系统Computer Use枚举也未取得Windward目标窗口，因而没有截图、没有操作其他Unity窗口；这次没有可用画面证据，不以窗口枚举替代实际画面验收。

## 结束状态与下一步

[最终运行快照](evidence/s7-rest-final-runtime-20261025.json)确认贴纸8和12均Ready=true、Collected=false、Commits=0；当前产品进度数组为空。[运行结束Console](evidence/s7-rest-console-20261025.json)与[释放后Console](evidence/s7-rest-console-after-release-20261025.json)均错误／警告0。诊断Play已释放、runInBackground=false，[最终编辑器](evidence/s7-rest-final-editor-20261025.json)为未脏FrameworkScene，非编译／非更新。

下一起点为本轮自然保存的Crossroad原检查点；不重跑Rest→Crossroad或Dandelion→Rest。先核对Crossroad上部与Platformless Jump的真实连接、贴纸12走廊的可达入口，再做限定段验证；贴纸8先规划能避开正式危险带的接力与左返，不直接照搬独立候选落点。原解法未确认前不改手感、危险带、碰撞或检查点。

森林物理贴纸通过仍为4、10、5、6、7五点，1、8、9、11、12继续未覆盖；Flying Mantis→Lonely Sticker、其他房间／山顶全路线仍有缺口。S7未整体收束，S8构建／完整A01—A19与暂缓手柄不在本次通过范围。
