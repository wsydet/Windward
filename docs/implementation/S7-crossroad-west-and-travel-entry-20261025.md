# S7 Crossroad 西侧解析与 Travel with Mantis 入口（2026-10-25）

接续[左向蘑菇与贴纸12](S7-left-mushroom-and-sticker12-20261025.md)。新增通过 Crossroad 西侧必要接力／分段下降到 Travel with Mantis 原检查点，自然激活并落盘；贴纸1口袋和 Falling Mantis／贴纸9的物理路线仍未通过。未取得新贴纸。

## 基线和成果保护

Ember 0.22.0、platformer-2d 0.11.3、封存hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1；Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 起止一致。开始Edit、FrameworkScene未脏、非编译／更新。无本轮生产C#／asmdef或资产修改，未请求冗余项目编译。诊断CodeDOM不等于Unity项目编译；一个只读查询曾因List类型拼写错误未执行，随后修正，未写项目代码或触发域重载。

贴纸12使用上一轮隔离目录 `Library/WindwardS4/20261025-080329-95e3ca`，本轮不写该目录、不重取贴纸12；[原存档开始哈希](evidence/s7-sticker12-original-storage-protection-start-20261025.json)与[结束逐文件核对](evidence/s7-sticker12-original-storage-protection-end-20261025.json)一致。旧RunId、背包typeId=12及历史失败证据均保留。当前新诊断RunId的数据为空不代表旧成果丢失。

[82项开始](evidence/s7-crossroad-left-start-protected-20261025.json)与[结束](evidence/s7-crossroad-left-end-protected-20261025.json)全部一致。未改手感、风、重力、机关、检查点或既有资产；未部署、提交、推送、构建，未调用异常MCP截图路径。未重跑其他已通过套件／贴纸用例；必要前缀仅用于到达本轮未覆盖段。

## 真实会话

只LaunchManual一次，隔离根 `Library/WindwardS4/20261025-082021-bd094c`。返回json是入口报告目标，实际人工观察为同名tsv，不称为完成的自动报告。启动后MCP工具未注册，按30秒重试第4次恢复，同一Windward实例新session `1e0b0a6c-3fb0-4948-9c86-1d487ad91415`。随后Console一次2秒查询超时，暂停30秒后第1次恢复；未重复启动或触发编译。MANUAL_PENDING期间ManualLevel返回未执行，等READY后才进入森林。后台输入期间runInBackground=true，结束恢复false。

原Crossroad检查点受控准备共2次（ActivateCheckpoint＋ManualDeath，等待落地），不算物理路线证据。全会话最终死亡3＝2次受控准备＋1次自然失败。之后各超时／未取得记录没有新增死亡。

## 原房间入口与危险带

[原房间摘要](evidence/s7-crossroad-west-source-rooms-20261025.json)来自现有Migration/Mountain解析数据：

| 原房间 | 原始范围／目标 |
| --- | --- |
| Crossroad `forest/1658144489` | 西界X203；原检查点(226,120.75)。 |
| Travel with Mantis `forest/1128353692` | X163～203、Y约127.75～152.75；原检查点(201,135.25)，贴纸1=(198,146.5)、贴纸11=(166.25,146)。 |
| Falling Mantis `forest/608916339` | X163～203、Y约152.75～175.75；原检查点(193,167)，贴纸9=(198,158.25)。 |

上述是原房间范围，不是安全区或完整碰撞定义。[三房静态实体格摘要](evidence/s7-crossroad-west-source-grid-20261025.txt)仅为原solid cell中心，未包含全部机关／危险／单向平台约束。

[正式危险带与检查点](evidence/s7-crossroad-west-hazards-and-checkpoints-20261025.json)使用实际Collider.bounds与区域相交筛选。Travel附近危险包括X181～192/Y131.25～132.25、X176.5～181.5/Y131.75～135.25及更低X167～176/Y127.75～128.75。Falling包括X168～191/Y153.25～154.25、X171～191/Y161.75～162.75，以及约X178～179、182～183/Y172～174.75的竖带。不要将这些范围外推为全房所有危险，也不以Transform中心过滤代替范围。

[X203边界玩家尺寸净空](evidence/s7-crossroad-west-boundary-clearance-20261025.json)用1×1.75非旋转盒查询：样点Y135.64／136.64、146.25及169.5／170.5无非trigger实体／危险重叠；Y145.64／146.86、156.5、166.5～168.5有实体重叠。它区分下层正式检查点通道、贴纸1窄口及Falling上部开口，不证明可连续到达；边缘采样与当前角色落地可能有接触重叠，不能据此移动检查点或推翻实际物理结果。Falling上部尚未物理通过。

## 新通过的物理范围

1. [083246](evidence/s7-route-20261025-083246.tsv)在修正诊断高度门槛后，通过必要下部前缀，在(231.993,130.640)稳定落地；不重复计算为新S3或完整S7通过。
2. [083305](evidence/s7-route-20261025-083305.tsv)经右台、第一塌陷平台，落地后D＋J替换前次覆盖西侧的左向风，自身左返到(225,143.75)蒲公英，取得真实中央请求(0,15)，保持中央接力。
3. [083325](evidence/s7-route-20261025-083325.tsv)按新中央触发／弹射释放接A＋Space、D＋J＋Space，落在西侧(215.705,145.640)实体平台；无新增死亡。
4. 后续跨柱／高处蒲公英尝试未通过，角色自然回落到西侧较低平台，并非传送。[084046](evidence/s7-route-20261025-084046.tsv)从(210.303,136.640)向左穿过下层开口，**自然激活Travel with Mantis原检查点**，最终(200.991,134.640)、ground=true、idle，死亡3不变。

这是跨多个输入段、含失败与停顿补齐的物理连接，不称为Crossroad原检查点单次无停顿整路线通过；也不称为贴纸1／9通过。[运行结果](evidence/s7-travel-west-entry-passed-20261025.json)与[磁盘读取](evidence/s7-travel-west-entry-disk-20261025.json)确认RunId `dd4cffe7fdfb4a92b1895a9843625f2c`、森林原Travel检查点、死亡3，产品数组空。贴纸1和9均Collected=false、Commits=0；LastSaveSucceeded=false为未提交默认值，不是保存失败。

## 全部失败、修订与解释边界

[18段索引](evidence/s7-crossroad-west-route-index-20261025.json)包含原始计划、首尾和终止原因。SEGMENT_DONE仅表示计划结束，不可整体称为通过。所有首次失败和原计划保留。

| 记录 | 实际限制 |
| --- | --- |
| 082644 | 到达右侧135.64后墙跳高度超时，未达第一塌陷平台。 |
| 082716 | 前段已失败却从较低位置继续执行西移，花事件超时；该次接续的起点假设无效，不算高处路线。 |
| 082828 | 实际落到第一塌陷平台并左跳至225上方，但蒲公英未触发。前次左向风覆盖该花是根据原风范围和当前接线作出的原因推断，未保存当时InWind逐帧值，不能把推断写成直接门禁观测。083305替换旧风后真实触发。 |
| 082932、083207 | 低处第二墙跳最高约131.1，旧门槛131.2超时。最初口头怀疑输入接续遗漏，经逐帧确认墙跳实际发生；修订为130.9，足以转入130.64平台并以实际落地确认，不改跳跃参数。 |
| 083038 | 临时smartWall输入尝试仍未满足旧高度门槛，继续右行后自然死亡；不作为新驱动可靠的证据。 |
| 083411 | 更高蒲公英(210.25,151.25)从右侧真实弹射(15,10)，原跨柱计划失效，最终回落，未取得贴纸。 |
| 083510、083621、083651 | 柱顶向右伸出悬垂、起跳／接近位置及松键时机未满足跨越条件。局部点查询见[柱体网格](evidence/s7-west-column-local-grid-20261025.txt)，X207.25～211.25每0.5格、Y152.25～143.25。该查询不等于路线。 |
| 083753、083830、083911 | 起跳前台阶高度／位置不符；083830新增locatedGround明确识别实际144.64而非预期145.64，及时超时，没有继续把错误起点当通过。 |
| 083949 | 经两段跳跃到145.64平台后，两次均从高处蒲公英右侧进入，真实请求均(15,10)，没有取得中央接力。虽然SEGMENT_DONE，最终已回落，不算上部或贴纸通过。 |

[机关事件表](evidence/s7-crossroad-west-flower-events-20261025.tsv)为time/sourceId/playerX/playerY/requestVX/requestVY，无表头，保留实际记录。225中央停留会重复触发，不能以事件数量冒充独立路线数。

大部分段沿用v24诊断输入；失败smartWall版本保存在[v25-smart-wall](evidence/s7-route-driver-v25-smart-wall-20261025.cs.txt)，增加实际地面位置门槛的版本在[v25-located-ground](evidence/s7-route-driver-v25-located-ground-20261025.cs.txt)。它们只发送合成键盘，退出恢复输入设置、动作设备过滤并移除虚拟键盘，不改玩家状态／Tick／资格或私有字段。

## 结束与下一步

[运行Console](evidence/s7-crossroad-west-console-20261025.json)和[释放后Console](evidence/s7-crossroad-west-final-console-20261025.json)均错误／警告0。Play已释放、runInBackground=false；[编辑器](evidence/s7-crossroad-west-final-editor-20261025.json)为FrameworkScene、非编译／更新，额外查询确认场景未脏、MVID未变。

下一起点可用本轮自然保存的Travel with Mantis原检查点，先核对其右侧窄口与贴纸1口袋的原解法。也可继续高处蒲公英中央回接，再调查Falling上部入口；但不能从样点净空直接宣布贴纸9可达，不应继续沿用失效的台阶高度或任意触发计数。

本轮新增的是西侧下层检查点物理连接与入口／危险带解析。森林物理拾取仍为4、10、5、6、7、12六点；1、8、9、11仍未通过。Flying Mantis→Lonely Sticker、其他森林／山顶完整路线保留缺口；S7整体、S8构建、完整A01—A19及手柄未签收。
