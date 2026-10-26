# S7 左向蘑菇与贴纸12左返（2026-10-25）

接续[双蒲公英记录](S7-platformless-two-flowers-20261025.md)。本轮新增通过第二株→右台墙跳／挥旗→左向蘑菇→第二株、第二株→第一株，以及第一株→上层左返平台→贴纸12自然拾取并保存。均为正式装配中的物理路线，未修改生产实现或资产。

## 实际基线与会话

Ember 0.22.0、platformer-2d 0.11.3、封存hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1；Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 前后一致。开始为 Edit／未脏FrameworkScene、非编译／更新。无本轮生产C#／asmdef改动或待编译代码，未请求冗余编译；CodeDOM探针不冒充Unity项目编译。

只启动一次 LaunchManual，入口返回目标 `s4-keyboard-manual-20261025-080329-95e3ca.json`；实际会话观察为同名tsv，不把目标路径当作完成的自动验收报告。MCP工具暂未注册后按30秒间隔重试，第4次恢复，同一Windward实例session `a10ed3b5-60a0-4e77-b09e-1d2980ca4a62`。恢复时runner仍MANUAL_PENDING，第一次ManualLevel因busy没有执行；等READY后才再次请求森林，没有重复启动。为后台自动输入临时设置runInBackground=true，结束恢复false。

隔离存档根 `Library/WindwardS4/20261025-080329-95e3ca`，RunId `b36450d2ae214af79d3ba4a143b99e85`。起点仅以原Platformless Jump检查点ActivateCheckpoint＋ManualDeath准备一次，等ground=true；不作为物理连接证据。之后只发送正式gameplay通道键盘，无位置／速度写入、强触发拾取或关闭危险带。

[开始保护](evidence/s7-left-mushroom-start-protected-20261025.json)与[结束保护](evidence/s7-left-mushroom-end-protected-20261025.json)82项全部一致。PlayerFeel、重力、风公式、动作时长、已认可方案、原检查点和已装配资产不变。未部署、提交、推送或构建，未调用异常MCP截图路径。仅重走到未覆盖段所必需的前缀，没有重跑未受影响的套件／其他贴纸。

## 第二株到左向蘑菇：通过

[080910完整输入](evidence/s7-route-20261025-080910.tsv)从原检查点经既有必要前缀到第二株。右台左壁长按墙跳到159.2再A＋J＋Space挥旗，随后D＋Space飞行，真实触发 `forest/1009842111/directional-mushroom-4205716329157744143`。事件位置 `(277.0451,158.396)`，请求 `(-20,10)`；之后等待弹射释放，D＋J＋Space回弹左返，回到第二株中央并保持重复中央弹射。整段死亡数1不变（仅起点受控准备）。[首次结果](evidence/s7-left-mushroom-first-result-20261025.json)确认left=1。

[机关事件表](evidence/s7-left-mushroom-events-20261025.tsv)为time/sourceId/playerX/playerY/requestVX/requestVY，无表头，保留原始追加记录。中央停留会自然重复触发，不按次数重复计算路线通过。

源码／当前方案核对：墙跳最大保持0.21666667秒，挥旗后飞行启用按跳低速下降（速度阈值5、加速度60，常规120）。本轮修订的是输入保持与接续高度，不是调参。此次同时改变输入组合和接旗时刻，不能把成功归因于某一个单独参数。

[080958](evidence/s7-route-20261025-080958.tsv)从第二株等新中央触发，A＋Space、D＋J＋Space，再控制回第一株中央；无新增死亡。此段没有正式房间出口业务，也不新增S4转场通过项。

## 上层左返与贴纸12：通过

[081137](evidence/s7-route-20261025-081137.tsv)从原检查点接至第一株中央，再左移、D＋J＋Space向左回弹。接近左墙保持Space；实际贴墙后松开0.06秒再按跳，取得墙跳并落在 `(244.615,160.640)` 上层平台，死亡数2不变。该路径补齐Platformless Jump→Crossroad上部的物理左返；不是保存传送，也不证明原解法唯一如此。

[081422](evidence/s7-route-20261025-081422.tsv)从上层实际落点经过两次分开的跳跃，穿过贴纸右侧两个台阶，真实接触 `forest-sticker-12`，随后回弹返回上层稳定落地。没有新增死亡。

[拾取快照](evidence/s7-sticker12-physical-passed-20261025.json)：Collected=true、Commits=1、Saving=false、LastSaveSucceeded=true、LastError=null，最终 `(244.749,160.640)`、ground=true、死亡2。[磁盘读取](evidence/s7-sticker12-disk-passed-20261025.json)确认同一RunId、原Platformless Jump检查点，collectedPickupIds恰含forest-sticker-12，背包恰含instanceId=`pickup:forest-sticker-12`／typeId=12，旗面仍空。本轮没有额外执行死亡／续玩套件；磁盘保存与物理取得是本次新增通过范围。

## 首次失败与未取得记录

[8段索引](evidence/s7-left-mushroom-route-index-20261025.json)保留每段计划、首尾和终止原因。SEGMENT_DONE仅表示计划结束，并非整段任务通过。

| 记录 | 限定结果 |
| --- | --- |
| [081040](evidence/s7-route-20261025-081040.tsv) | 首次左返在尚未贴墙时落入左侧危险带；驱动接近墙阶段松Space，轨迹显示HFalse。自然死亡1次，保留原失败。 |
| [081137](evidence/s7-route-20261025-081137.tsv) | 修正接近保持／贴墙松跳再按后，上层落地通过。 |
| [081222](evidence/s7-route-20261025-081222.tsv) | 从过远位置起跳先碰顶再被贴纸右侧台阶挡住，未取得。后续安全返回，整份不算贴纸通过。 |
| [081256](evidence/s7-route-20261025-081256.tsv) | 目标移动未到241.1，实际在243.519受阻；随后的单跳仍未取到。不能按计划位置描述起点。 |
| [081331](evidence/s7-route-20261025-081331.tsv) | 改明确A仍在同处受阻；单次跳跃能接近240.515但不能一次跨完两段，未取得，安全返回。 |
| [081422](evidence/s7-route-20261025-081422.tsv) | 将路线分成落地后新按键的两次跳跃，自然拾取／提交／保存及返回通过。 |

全会话死亡2＝1次受控准备＋1次自然失败；后续未取得的三段没有死亡。之前所有失败文档和轨迹保持原样。

临时驱动[v24](evidence/s7-route-driver-v24-20261025.cs.txt)基于v23：新增长按墙跳、H=JumpHeld／V=WallActive诊断；后续approachHold仅在接近墙面时保持Space，贴墙后明确松开0.06秒再生成新按键。早期080910使用尚未增加approachHold的版本，实际计划已逐段存档。所有版本结束移除虚拟键盘、恢复输入设置及动作设备过滤，不改控制器驱动或运行时资格。

[上层点采样](evidence/s7-sticker12-return-solid-grid-20261025.txt)为X240.5～260.5每格、Y164.25～153.25；[口袋点采样](evidence/s7-sticker12-pocket-grid-20261025.txt)为X232.5～247.5、Y166.25～158.25。这里只是非trigger实体点查询，不代表玩家尺寸净空、所有单向平台边界或真实可达性；通过结论来自后续物理轨迹和拾取结果。

## 收束与下一步

[运行Console](evidence/s7-left-mushroom-console-20261025.json)和[释放后Console](evidence/s7-left-mushroom-final-console-20261025.json)均错误／警告0。Play已释放、runInBackground=false，[编辑器](evidence/s7-left-mushroom-final-editor-20261025.json)为FrameworkScene，非编译／更新；额外查询确认场景未脏、Game MVID未变。

森林10点中物理通过累计 **4、10、5、6、7、12六点**；剩余 **1、8、9、11四点**。[现有拾取位置只读表](evidence/s7-remaining-forest-pickups-after12-20261025.json)：1=(198,146.5)、9=(198,158.25)、11=(166.25,146)、8=(247,133)。这不是物理可达证据。Flying Mantis→Lonely Sticker缺口、其他森林／山顶完整路线仍保留。

下一步先解析Crossroad上层向左到贴纸1／9所在房间的原入口与危险带，选择一条尚未覆盖物理路线；或在已记录Between Wall and Dandelion正式危险带基础上规划贴纸8，不能照搬旧独立候选落点。贴纸11仍需核对原房间连接。持久化接续位置仍是本轮磁盘原Platformless Jump检查点，不是最终临时上层位置；S7未整体收束，S8构建、完整A01—A19、手柄尚未签收。
