# S7 森林正式出口与山顶入口（2026-10-25）

接续[剩余贴纸收束](S7-remaining-stickers-20261025.md)。本轮新增通过 **Wind above Mantis右侧原检查点→End of Forest原检查点→正式森林出口→山顶入口**。没有重取11个已覆盖贴纸，不重跑独立机关、保存或表现套件。Flying Mantis→Lonely Sticker仍保留缺口。

## 真实基线与会话

Ember 0.22.0、platformer-2d 0.11.3、模板hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。起止Game.Player.Runtime MVID `06612bc5-5670-4839-8956-11d3f98c2a41`。开始Edit／FrameworkScene、未脏、非编译／导入、Console错误／警告0。

既有Git差异只读核对保留，未把它们当成本轮新修改。Git diff还输出大量行尾提示，未据此改写文件。本轮没有修改生产C#、asmdef、方案、场景、Prefab、PlayerFeel、重力或风公式；无本轮待编译修改，未提交冗余项目编译请求。CodeDOM输入探针不冒充项目编译。Mountain、框架、PackageCache只读；无重新部署、Git提交／推送或构建，未调用异常MCP截图。

仅LaunchManual一次，隔离根 `Library/WindwardS4/20261025-203631-9b6e89`，实际[观察TSV](evidence/s4-keyboard-manual-20261025-203631-9b6e89.tsv)。进入Play后工具注销，无待编译代码；按30秒间隔重连，第4次恢复，session `e0f10fe6-8b56-494c-93be-01da325218b8`。第一次恢复查询中的editor/state请求等待后返回no_unity_session，不计为已恢复；没有重复启动。

READY后进入正式森林，以公开ActivateCheckpoint和ManualDeath准备 `forest/994004380/checkpoint-9025530827235013759`（281.25,177.75），实际落地(281.25,177.640)。仅这1次受控准备，不代替前房间自然连接或新死亡业务验收。之后只发送键盘，无中途玩家放置、速度写入、风注入或直接调用出口事务。

## 来源与实际几何

复用[S3 Wind above Mantis](S3-wind-above-mantis-route.md)右侧原地形结论；本轮从已有右检查点续接，不重跑其完整候选机关路线。End of Forest来源为 `Migration/Mountain/TilemapInstances/forest-b78ccac2debfef41.json`，保留原台阶、两段间隙和上层出口。

[实际出口与危险带](evidence/s7-forest-exit-runtime-geometry-20261025.json)：出口X[324.06,325.06]、Y[182.39,197.89]；末房下方危险带约X[291,321]、Y[171.25,172.25]。只用于本段路线规划，不把相机区或静态网格空白当安全区。

## 五段增量输入与结果

| 轨迹 | 结果 |
| --- | --- |
| [204209](evidence/s7-route-20261025-204209.tsv) | 从右侧原检查点步行进入End of Forest，实际(285.66,177.64)支撑；自然激活末房原检查点。 |
| [204227](evidence/s7-route-20261025-204227.tsv) | 首次连续长跳停在(290.485,178.64)，目标180.5门槛超时；保留失败，不称为通过。无新增死亡。 |
| [204255](evidence/s7-route-20261025-204255.tsv) | 从当前台阶补普通跳，原高台落地后再跳、面左挥旗向右回弹，跨第一间隙，落(301.177,183.640)。 |
| [204330](evidence/s7-route-20261025-204330.tsv) | 原平台右行，普通跳接面左挥旗跨第二间隙，落(319.150,187.640)。 |
| [204406](evidence/s7-route-20261025-204406.tsv) | 键盘向右自然碰到正式出口；观察到IsTransitioning后立即撤销输入，随后独立确认转场完成与落盘。 |

[五段索引](evidence/s7-forest-exit-route-index-20261025.json)及全部原始plan.json保留。位于输入结束时的坐标不一律表示静止；最终入口通过由后续运行状态确认。驱动沿用v25，出口版本只增加观察IsTransitioning并清理键盘的终止条件，见[诊断源码](evidence/s7-forest-exit-driver-20261025.cs.txt)。EXIT_TRANSITION_OBSERVED本身不等于转场业务通过。

全程死亡维持1（只有受控准备），自然路线无死亡；含台阶超时和分段停顿，不称为无停顿速通。

## 运行与保存证据

[End of Forest检查点读盘](evidence/s7-end-forest-checkpoint-disk-20261025.json)确认自然激活 `forest/1443000665/6271823670815076622/checkpoint-9025530827235013759`，RunId `3ea8afeb37d14d6799c71a8353c57f95`。

[最终运行状态](evidence/s7-forest-summit-final-runtime-20261025.json)确认：
- Level=summit、checkpoint=summit/entry、IsTransitioning=false；
- 正式forest场景已卸载，正式summit场景已加载；
- 玩家(-18.5,-5.36001)，ground=true、CanActivateCheckpoint=true，死亡1；
- 山顶已批准入口安全区Counting=false，不外推整个山顶计时验收。

[独立读盘](evidence/s7-forest-summit-disk-20261025.json)为同一RunId、summit/entry、死亡1。challengeSeconds=147.98082包含等待，不是性能基准。本轮新隔离槽的收集数组为空，未修改上一轮的贴纸成果；也没有把空产品数据转场说成新完成的非空保存组合验收。

[82项开始](evidence/s7-forest-exit-start-protected-20261025.json)／[结束](evidence/s7-forest-exit-end-protected-20261025.json)全部匹配。上一轮三张贴纸存档根的54文件[开始](evidence/s7-forest-exit-previous-save-start-20261025.json)／[结束](evidence/s7-forest-exit-previous-save-end-20261025.json)字节一致。

## 收尾与接续门槛

[运行Console](evidence/s7-forest-exit-console-20261025.json)和[退出后Console](evidence/s7-forest-exit-final-console-20261025.json)错误／警告0。Play已释放，[最终编辑器](evidence/s7-forest-exit-final-editor-20261025.json)为FrameworkScene、非编译／更新；额外查询确认场景未脏、runInBackground=false、只剩1个物理键盘，没有本轮虚拟键盘遗留。

下一步从正式山顶入口推进房间连接和原解法，复用已有五个云房的独立证据，只补正式危险带、连接／分支及自然完成链。需要新Play时使用正式入口及隔离存档，不必重跑本轮森林末段。

仍未关闭：Flying Mantis→Lonely Sticker；Platformless Jump到Wind above Mantis等此前尚缺连接；Wind above Mantis从左入口到右检查点的正式场景综合范围；山顶完整路线、其他未覆盖检查点继续能力。本轮从右检查点起跑，不能据此称森林全程通过。11个贴纸物理点已闭合，保持不重跑。S7整体、S8 Windows构建、完整A01—A19和手柄均未签收。

