# S7 Sticker behind右侧连接与贴纸7（2026-10-25）

新增通过：Sticker behind入口原检查点→右检查点→Flying Mantis入口原检查点；Lonely Sticker自身原检查点→贴纸7物理取得与落盘。两项有受控准备断点，**Flying Mantis→Lonely Sticker连续连接尚未通过**，不能称为这三个房间连续通关。森林物理拾取累计覆盖4、10、5、6、7五点。

## 基线、会话和保护

实际Ember 0.22.0、platformer-2d 0.11.3、封存hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。起始Windward@14c64878d656e2e5处于Edit／FrameworkScene、场景未脏、非编译／非更新，Console错误／警告0；已加载Game MVID仍为 `0588b70a-ba83-481d-953f-ef7812ec8476`。本轮没有修改项目代码／Assets或待编译变更，不触发多余项目编译。动态CodeDOM探针不作为Unity项目编译证据。

一次LaunchManual启动产生[人工入口日志](evidence/s4-keyboard-manual-20261025-015602-f49c52.tsv)，隔离存储 `Library/WindwardS4/20261025-015602-f49c52`。启动期间execute_code工具注册丢失，按当前正式规则30秒间隔重连，第4次恢复；未重复启动、未用Editor.log等替代验证。恢复后等待同一次Boot完成，正式进入森林。新MCP会话 `a2966efe-f33f-4728-a491-992ff1d3ff9f`。

[开始保护](evidence/s7-sticker-right-start-protected-20261025.json)和[结束保护](evidence/s7-sticker-right-end-protected-20261025.json)82项全部一致。玩家方案、PlayerFeel、重力、风公式、场景、机关参数和碰撞均未修改。Mountain／框架／PackageCache只读。未创建候选、升级、部署、Git提交或推送。未调用异常MCP截图路径。

## 通过范围

| 新增范围 | 实际证据 |
| --- | --- |
| Sticker behind右侧原检查点 | 从原入口(97.5,81.64)使用原台阶和两株上弹蘑菇向右；悬垂下方左向挥旗产生右回弹，抵达(128.49,84.64)。[020205](evidence/s7-route-20261025-020205.tsv)。这是出口共享前段，未进入贴纸6左返支路。 |
| Sticker behind→Flying Mantis入口 | [020221](evidence/s7-route-20261025-020221.tsv)右壁跳跃后穿过原开口，在(133.61,88.64)稳定落地，自然激活 `forest/237546509/6271823670815076622/checkpoint-9025530827235013759`。[连接结果](evidence/s7-sticker-right-connection-20261025.json)。成功两段死亡保持2。 |
| Lonely Sticker→贴纸7 | 通过自身原检查点公开恢复至(154.64,97.64)，020745探明入口台阶与中央柱；[020920](evidence/s7-route-20261025-020920.tsv)由(153.515,97.64)跨台阶到柱右侧，两次墙跳后立即面右挥旗回弹向左，在(170.19,110.64)落柱顶并实际收集贴纸。此支路死亡保持8，无新增死亡。 |
| 提交与读盘 | [最终结果](evidence/s7-sticker-right-result-20261025.json)：贴纸7 Collected=true、Commits=1、LastSaveSucceeded=true、LastError=null；公开ReadAsync读盘RunId `eedd4d499cb34bf992ebc4db11d6bedc`，collectedPickupIds仅 `forest-sticker-7`，背包仅 `pickup:forest-sticker-7`／type7。贴纸6未收集、未重复验证。未重复新Play恢复专项。 |

全部[15段输入轨迹索引](evidence/s7-sticker-right-route-index-20261025.json)及各段 `.plan.json` 保留。沿用[v4输入驱动](evidence/s7-route-driver-v4-20261025.cs.txt)，仅使用正式gameplay通道的移动、跳跃、墙跳和挥旗；退出恢复输入设置／设备过滤并移除虚拟键盘。没有直接设置玩家位置／速度、调用TryCollect或授予产品进度。SEGMENT_DONE只代表输入结束。

## 未通过连接及失败记录

Flying Mantis主线到Dandelion Bounce相邻落地已有[S3证据](../archive/historical-entries/implementation/S3-flying-mantis-route.md)，本轮不重复整条主线。为寻找上方支路曾从右原检查点准备，再从入口原检查点准备；均没有得到连续进入Lonely Sticker的证据。随后单独使用Lonely Sticker原检查点验证贴纸，不能把受控准备代替物理连接。

- 020130：从第二株蘑菇直接右移，被悬垂挡住后落入底部危险，死亡1→2；020205在悬垂下方补右回弹通过。[实际危险范围](evidence/s7-sticker-right-hazards-20261025.json)保留。
- 020300：从Flying Mantis右检查点尝试直接左壁爬升，受悬垂阻挡回落；020326左行落入下层上弹蘑菇范围，均无死亡。
- 020354、020436：从下层蘑菇尝试左返，跨越高度不足，在正式危险带失败，死亡3→4→5。不能归因为玩家参数缺陷。
- 020526：从Flying Mantis入口到塌陷平台左缘；平台自然塌陷后落至(141.49,83.64)。020545向右跳／墙跳仍被竖墙与悬垂阻挡。020628尝试向下绕过竖墙，落入底部危险，死亡6→7。该分支原解法未解析完成。
- 020745：Lonely Sticker入口跨台阶到柱右侧，无死亡；020802第二次墙跳后停顿过长，挥旗时高度不足，回落右侧。
- 020822直接从柱旁起跳，先碰柱底后走到左侧；020853从更低台阶接近不足，未到预期右侧起跳点。均为输入计划起点／时序不适配，没有新增死亡。
- 020920补齐两级台阶并在第二次墙跳后及时挥旗，登顶通过。所有未通过轨迹原样保留，不把整批历史统称通过。

最终8次死亡＝4次受控准备（Sticker behind入口、Flying Mantis右检查点、Flying Mantis入口、Lonely Sticker入口）＋4次自然路线失败。计时包含观测等待，不作为速通／性能基准。来源地形见[静态索引](evidence/s7-sticker-right-source-20261025.json)，Lonely运行时采样见[地形记录](evidence/s7-lonely-grid-20261025.json)；静态／采样不等同可达验收。

## 结束与下一步

[Console](evidence/s7-sticker-right-console-20261025.json)错误／警告0；诊断Play释放、runInBackground恢复false，[最终状态](evidence/s7-sticker-right-final-editor-20261025.json)为FrameworkScene、非编译／非更新、未脏。

下一步优先核对Flying Mantis→Lonely Sticker是否确为原连续支路、原入口方向与危险带原解法，再补缺失连接；本轮不以“可能路径”作为确认。贴纸7已通过，不重跑登顶。也可按来源索引继续Dandelion Bounce→Rest与其后未覆盖连接，复用S3明确通过的Flying Mantis主线范围。

森林剩余未覆盖物理贴纸：1、8、9、11、12。Broken Road下层→上层、Falling Mantis正式危险带、其余房间／山顶及全部分支原解法仍待核对。S7未整体收束；S8构建和暂缓手柄不在本次通过范围。
