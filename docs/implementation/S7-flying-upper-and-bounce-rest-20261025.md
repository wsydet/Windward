# S7 上行入口核对与 Dandelion Bounce → Rest（2026-10-25）

新增通过：正式森林中 Dandelion Bounce 原检查点 → Rest 原检查点连续物理连接、自然激活和检查点自动落盘。Flying Mantis → Lonely Sticker 仍未通过；本轮进一步区分了上方单向入口和下方悬垂接触问题，没有修改已签收手感。

## 真实基线与会话

实际 Ember 0.22.0、platformer-2d 0.11.3、封存 hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。起始 Windward@14c64878d656e2e5 为 Edit／FrameworkScene、非编译／非更新、无脏场景，Console 错误／警告0；无待编译变更。Assembly-CSharp MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 与既有记录相同；另读到 Game.Player.Runtime MVID `06612bc5-5670-4839-8956-11d3f98c2a41`，不同程序集不混作版本变化。

本轮没有修改生产 C#、程序集、Assets、方案、碰撞或风公式，因此未请求多余项目编译。探针在 MCP execute_code 中动态 CodeDOM 编译，不冒充 Unity 项目编译证据。已有 Git 差异保留，未升级、部署、提交或推送；Mountain／框架／PackageCache 只读。未使用异常 MCP 截图路径。

只启动一次 LaunchManual，[入口日志](evidence/s4-keyboard-manual-20261025-034015-c9f773.tsv)，隔离存储 `Library/WindwardS4/20261025-034015-c9f773`。启动后工具暂时注销，按正式规则间隔30秒重连，第5次恢复；无待编译改动，没有重复启动。恢复后的 MCP session 为 `cfe7f82d-09bc-4997-ad61-602eb94d661d`。随后沿同一次 Play 进入正式森林。

[开始保护](evidence/s7-flying-upper-start-protected-20261025.json)／[结束保护](evidence/s7-flying-upper-end-protected-20261025.json)82项全部一致。贴纸6／7、已签收 S3/S4/S5/S6 专项未重跑。

## Flying Mantis 方向与局部物理结果

来源整理见[房间与检查点数据](evidence/s7-flying-upper-and-rest-source-20261025.json)，补充上一轮[上行连接定位](S7-flying-lonely-connection-20261025.md)。

- 上方 X[157,161] 保留单向平台，顶约95.75。Lonely Sticker 原检查点触发盒 X[152.64,156.64]、Y[93.5,103.5]，原点(154.64,98.5)，两者不能互换。其下方 Secret 图层是隐藏墙触发器，不是危险带。
- 使用 Lonely Sticker 自身原检查点进行独立准备后，[035835](evidence/s7-route-20261025-035835.tsv)走到(159.16,96.64)落在单向平台上。运行时公开能力查询为 drop-through=ProjectDisabled；下＋跳实际执行普通跳跃并回落。**没有验证出下行通道，也没有开启下穿能力。** 单向平台结构支持从下方上行的候选方向，但完整原解法仍需实际路线证明。
- [035316](evidence/s7-route-20261025-035316.tsv)左向蘑菇真实接触后延迟面右挥旗，自回弹向左穿过悬垂下方，到(149.17,85.89)仍上升；之后离目标墙过远，未接住墙跳，坠入危险带。只确认局部下穿，不是上平台通过。
- [035926](evidence/s7-route-20261025-035926.tsv)新增左右墙采样：蘑菇接触后通过到悬垂左侧的上行尝试没有得到目标 RightWall 接触；随后回落死亡。不存在“记录已证明有效右墙却拒绝墙跳”的结论，也不能据此修改玩家或框架契约。
- 从入口下绕后直接向右向蘑菇上跳，未越过原危险带；没有得到该蘑菇的玩家触发事件。[蘑菇实际事件](evidence/s7-flying-upper-mushroom-events-20261025.tsv)保留，不把来源存在当作玩家可达通过。

[14段上行诊断索引](evidence/s7-flying-upper-route-index-20261025.json)保留全部原计划和首尾状态：034553、034619、034644、034735、034841、034917、035017、035136、035316、035359、035435、035520、035835、035926。除035835只完成上方平台局部观测外，其余均未完成连接并发生自然路线死亡。早期驱动在死亡后仍执行后续段，索引如实保留复生后的记录，不能据其终点判断通过。

初次安装蘑菇事件观察器的动态代码因 lambda 内外局部变量同名而被 CodeDOM 拒绝，未开始执行；改名后才安装成功。这是探针编译错误，非生产 Unity 编译错误。输入驱动后来从 EditorApplication.update 改到 InputSystem.onBeforeUpdate 的 Dynamic 时点，并在新增死亡时立即中止，防止后台帧间隔导致反馈过晚和复生后继续输入。没有额外推进玩家 Tick 或修改运动状态。使用过的 v9、v10、v12～v16 探针均保存在 evidence；[最终v16](evidence/s7-route-driver-v16-20261025.cs.txt)包含慢速台边接近、墙接触记录和等待 CanWave。全部退出恢复输入设置／设备过滤、移除虚拟键盘。SEGMENT_DONE 仅表示计划结束。

## Dandelion Bounce → Rest 通过范围

上行解法未定后，按既有接续文档列出的下一连接推进；原检查点 `forest/1547666139/6271823670815076622/checkpoint-9025530827235013759` 只用于受控起点准备，不代替前房间连续路径。没有重跑 Flying Mantis 主线或贴纸路线。

最终成功链为 [040725](evidence/s7-route-20261025-040725.tsv) → [040819](evidence/s7-route-20261025-040819.tsv) → [040844](evidence/s7-route-20261025-040844.tsv)：

1. 原检查点(172.99,88.64)跳过入口台阶，沿悬墙下绕到(184.49,76.64)，再上原小台阶(186.26,77.64)。
2. 跳至原第二株蒲公英，真实请求在[事件记录](evidence/s7-bounce-rest-flower-events-20261025.tsv)中为(0,15)。等待 CanWave 后面左挥旗、自动回弹向右，接原台阶墙跳进入右侧台地。
3. 落地后面右挥旗，再向右通过末端花群，进入 X[205,209] 原竖井。该组合是实际键盘路线；未单独逐帧断言四株花的 InWind 状态，不将通过描述为新增全花群风刷新专项。
4. 沿竖井原右墙连续墙跳，进入 Rest 下层台地(211.04,97.64)，最后左跳落到原单向平台(206.94,96.64)。自然激活 Rest 原检查点，成功三段死亡均保持24，没有中间准备或传送。

[最终运行证据](evidence/s7-bounce-rest-final-runtime-20261025.json)：ground=true、原 Rest checkpoint、Region=Safe、Phase=Playing、Counting=false、targetFps=120（不是稳定120FPS证据）。检查点原点仍为(207,100.75)，落地96.64沿用[原支撑核对](checkpoint-support-resolution.md)和[已批准安全区](S4-safe-platform-proposal-20261023.md) Y[95.70,98.25]，未降低检查点或扩建平台。

[只读磁盘摘要](evidence/s7-bounce-rest-disk-20261025.json) LevelId=forest、Rest checkpoint、RunId `78f925231cc242818847e03f158679df`，deaths=24，收集／背包／旗面均空。保存是首次自然激活检查点时的快照，challengeSeconds=1372.5045606000349；之后到安全区前还在挑战计时，最终1395.5636081000557。不能把两时点差值当作保存丢时，也没有重复执行新Play续玩专项。

## 本轮新增失败保留

[11段 Dandelion→Rest 索引](evidence/s7-bounce-rest-route-index-20261025.json)覆盖040145～040844。

| 轨迹 | 实际结果与修订 |
| --- | --- |
| 040145 | 持续右移被入口小台阶挡住，无新增死亡；040159补跳后通过到下层。 |
| 040222 | 起跳初段被小台阶限制水平距离，未到蒲公英即落入危险带，19→20；补上高一格的小台阶起跳点。 |
| 040304、040328 | 真实蒲公英上弹后直接右移，触墙过低并回落危险，20→21→22；其终点不记通过。 |
| 040429 | 在弹射锁内按挥旗，实际未进入动作，A输入把玩家带回左侧，22→23；改为等待 CanWave。 |
| 040457 | 上弹后挥旗／墙跳越过中段，到右台地，无新增死亡；040620后续从侧面碰到末端花群，被原(-15,10)请求弹回左侧并死亡23→24。 |
| 040725、040819、040844 | 补面右挥旗后穿过末端，连续爬井和自然 Rest 激活通过，死亡保持24。 |

全会话24次死亡＝6次受控准备（Flying右、Flying入口、Flying右、Lonely入口、Flying右、Dandelion入口）＋18次自然失败；其中 Flying 定位13次，Dandelion新连接5次。等待和观测照常计时，不是速通／性能基准。

## 结束与下一步

[最终Console](evidence/s7-flying-upper-console-20261025.json)错误／警告0；诊断Play已释放，runInBackground=false，[最终编辑器状态](evidence/s7-flying-upper-final-editor-20261025.json)为未脏 FrameworkScene、非编译／非更新。未修改正式用户槽，隔离证据保留。

下一步从 Rest 原检查点补后续房间连接，继续未覆盖物理贴纸1、8、9、11、12；不重跑本次新通过的 Dandelion→Rest 或贴纸6／7。Flying Mantis→Lonely Sticker继续明确保留缺口，需结合原解法线索或来源核对后再做针对性验证，不继续凭失败推测改动手感。S7未整体收束，三关全部分支与山顶完整路线、S8构建和暂缓手柄均不包含在本次通过范围。
