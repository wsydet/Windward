# S7 Travel 上层腔室与贴纸1（2026-10-25）

接续[Crossroad西侧与Travel入口](S7-crossroad-west-and-travel-entry-20261025.md)。本轮新增正式关卡贴纸1物理拾取、背包提交与磁盘保存通过。森林物理拾取累计4、10、5、6、7、12、1七点；8、9、11仍未通过。S7尚未收束。

## 真实状态与保护

Ember 0.22.0、platformer-2d 0.11.3、模板hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。开始Edit、FrameworkScene未脏、非编译/更新、Console错误/警告0。本轮开始已加载Game MVID `06612bc5-5670-4839-8956-11d3f98c2a41`，不同于上一轮记录；不推断差异来源。本轮起止MVID一致，未修改生产C#、asmdef或资产，没有待编译改动，未提交冗余编译请求。诊断CodeDOM只发送键盘输入，不等于项目编译。

Git普通status被本机LFS/MSYS权限错误打断，关闭该次只读查询的LFS过滤后取得既有差异；未将历史差异当作本轮新改动，未提交/推送/部署。未修改Mountain、框架、PackageCache，未调用异常MCP截图。

[开始保护](evidence/s7-travel-start-protected-20261025.json)与[结束保护](evidence/s7-travel-end-protected-20261025.json)82项均匹配。贴纸12原隔离根 `Library/WindwardS4/20261025-080329-95e3ca` 的9个文件[开始](evidence/s7-travel-sticker12-start-20261025.json)/[结束](evidence/s7-travel-sticker12-end-20261025.json)全部一致；未重取贴纸12或覆盖其存档。

## 入口与原解法依据

重新读取[S3原检查点路线](../archive/historical-entries/implementation/S3-travel-mantis-checkpoint-exit.md)及[受控扫描最终更正](S3-travel-mantis-controlled-scan.md)：Travel中X193～195柱体连接顶部，不能从下层直接翻柱进入贴纸1口袋。已证实的原通路绕经Crossroad下层口、原竖井、右侧平台，再返上层墙，从X203上层开口进入。

[源对象位置](evidence/s7-travel-pocket-source-20261025.json)保留原检查点(201,135.25)、贴纸1(198,146.5)、贴纸11(166.25,146)及螳螂/蘑菇。地形与危险带沿用上一轮实际核对，不将CameraCheck/Confiner或净空样点当安全区。S3乘员弹射和完整旧用例未重跑，本轮只消费其原解法结论与输入顺序。

## 会话与增量路线

仅LaunchManual一次，实际观察[TSV](evidence/s4-keyboard-manual-20261025-181020-d82af0.tsv)，隔离根 `Library/WindwardS4/20261025-181020-d82af0`。入口返回json路径不代表已完成自动报告。进入Play后execute_code未注册，按30秒间隔重连，第4次恢复同一实例，session `594c4207-7c83-491a-9990-f2bf4378e373`；没有重复启动或编译。MANUAL_PENDING期间未执行ManualLevel，READY后才进入森林。后台验证runInBackground=true，结束恢复false。

在新隔离存档中公开ActivateCheckpoint＋ManualDeath准备Travel原检查点，落地(201,134.64)。这是1次受控准备，不算路线或新死亡业务验收。之后仅合成键盘，无中途传送、直接弹射、注入风或贴纸授予。

| 记录 | 实际结果 |
| --- | --- |
| [181609](evidence/s7-route-20261025-181609.tsv) | 首次右行起跳过早，停在(205.485,134.64)，locatedGround超时；失败保留。 |
| [181625](evidence/s7-route-20261025-181625.tsv) | 跳过台阶后右行过远，落到(210.515,134.64)，未落209.8小平台；超时保留。 |
| [181643](evidence/s7-route-20261025-181643.tsv) | 定向跳回原小平台，(209.795,136.64)实际稳定落地。 |
| [181702](evidence/s7-route-20261025-181702.tsv) | A+Space接左墙、松键、首次直墙跳、第二次外跳接D+Space，实际落原右平台(214.055,144.64)；段尾仍有水平速度，后续中性输入稳定至213.863，不能把段尾称为已静止。 |
| [181719](evidence/s7-route-20261025-181719.tsv) | 键盘走到(212.711,144.64)，返上层左墙(209.515,148.260)，首次直墙跳翻过原墙，自然下落到上层口，向左穿口袋，最终(197.983,144.640)ground=true、idle。自然触发贴纸1，提交一次。 |

各原始计划为对应 `.tsv.plan.json`，失败未覆盖。沿用[v25-located-ground输入驱动](evidence/s7-route-driver-v25-located-ground-20261025.cs.txt)，结束恢复动作设备过滤/InputSystem设置并移除虚拟键盘。以上为含失败与停顿的分段补齐，不称为单次无停顿完整路线，也不将SEGMENT_DONE直接视为业务通过。总死亡始终1，即受控准备；物理路线无新增死亡。

## 提交证据与结束状态

[运行证据](evidence/s7-sticker1-physical-passed-20261025.json)：Collected=true、Commits=1、LastSaveSucceeded=true、LastError=null。检查点仍为Travel原检查点。

[独立磁盘读取](evidence/s7-sticker1-disk-passed-20261025.json)：RunId `3338fb446f9641a3899179c75eca353e`，forest，collectedPickupIds包含forest-sticker-1，bag包含 `pickup:forest-sticker-1` / typeId=1，死亡1。只验证本轮实际拾取与保存，不重跑S5续玩/编辑套件，不把隔离存档的单项背包称为全贴纸收集存档。

运行及释放后Console错误/警告0。[最终编辑器](evidence/s7-travel-final-editor-20261025.json)确认Play已释放、FrameworkScene未脏、非编译/更新、runInBackground=false。

下一步补Falling Mantis上部原入口及贴纸9，或从Travel原检查点调查贴纸11的物理分支；不重跑本轮贴纸1。贴纸8、Flying Mantis→Lonely Sticker及其他森林/山顶完整路线仍缺失。S7、S8构建、完整A01—A19、手柄均未整体签收。
