# S7 Crossroad → Platformless Jump 入口增量（2026-10-25）

本轮补齐 Crossroad 上部台地到 Platformless Jump 原检查点的分段物理连接；贴纸12上层回返和 Platformless Jump 全房路线仍未通过。未修改生产脚本、场景、候选、玩家方案、PlayerFeel、重力、风公式或危险带，未部署、提交、推送或构建。

## 真实状态与执行边界

Ember 0.22.0、platformer-2d 0.11.3、封存 hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。开始为未脏 FrameworkScene、非 Play／编译／更新，Console错误／警告0；Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 前后一致。无待编译生产改动，未冗余请求编译；execute_code 为临时 CodeDOM 诊断，未写 Assets。

只启动一次 LaunchManual。进入 Play 后 MCP 动态工具暂失，按正式规则每30秒重试，第4次恢复，仍为同次入口；未重复启动。隔离存档目录 `Library/WindwardS4/20261025-053301-8910ec`，RunId `de7a922696e0421bbeab83b90ff2a47e`。

[开始保护](evidence/s7-platformless-start-protected-20261025.json)与[结束保护](evidence/s7-platformless-end-protected-20261025.json)的82项全部一致。不重跑 S3、S4～S6 独立通过套件或已通过贴纸路线。未调用异常 MCP 截图路径。

## 新通过范围

采用原 Crossroad 检查点作受控起点准备：ActivateCheckpoint 后 ManualDeath，并等复生完成。该准备不算物理路线证据。之后仅由正式 gameplay 通道的合成键盘移动、跳跃、墙跳、挥旗，无位置／速度设置、机关强触发或危险带停用。

[054236](evidence/s7-route-20261025-054236.tsv)实际到达 Crossroad 135.64 台地，但后续147.5高度门槛失败；整份记录不是通过。[054329](evidence/s7-route-20261025-054329.tsv)从同一台地出发，经过第一塌陷平台与147.64台地，连续穿过 X243 原中层开口，**自然激活 Platformless Jump 原检查点**。最终 `(245.501,147.640)`、ground=true、idle，死亡数保持4。[通过快照](evidence/s7-platformless-entry-passed-20261025.json)。这是分段补齐的连接；不宣称从原检查点起单次无停顿全路线通过。

新检查点为 `forest/1778836078/6271823670815076622/checkpoint-9025530827235013759`。原变换位置为(245.5,148)，实际稳定根位置147.64；未据此移动检查点。

[054405](evidence/s7-route-20261025-054405.tsv)从新检查点跳上右侧一格台阶，在 `(250.441,148.640)` 落稳；仅说明低台可达。

## 失败与修订证据

[8段完整索引](evidence/s7-platformless-route-index-20261025.json)包含各原计划、首尾状态与终止原因。SEGMENT_DONE仅表示计划结束，必须结合落地／自然检查点断言判断。

| 记录 | 实际结果 |
| --- | --- |
| [054032](evidence/s7-route-20261025-054032.tsv) | 起点正确为(226,120.64)。自动墙跳接续未成功，滑落后进入右下层并死亡。最初口头判断“起点错误”已由逐帧记录纠正；不是产品支撑缺陷的复现。 |
| [054136](evidence/s7-route-20261025-054136.tsv) | 明确松键后第一墙跳已进入，但高度不足131.2，超时停止。 |
| [054204](evidence/s7-route-20261025-054204.tsv) | 延迟读取期间角色已回落，接续从较低位置开始，未满足高度门槛；不能当成上层延续。 |
| [054236](evidence/s7-route-20261025-054236.tsv) | 明确三次跳跃按键后通过下部到135.64，后续自动上层墙跳未达147.5。 |
| [054302](evidence/s7-route-20261025-054302.tsv) | 挥旗结束后多等0.12秒再起跳，错过短壁，回到135.64。 |
| [054329](evidence/s7-route-20261025-054329.tsv) | 去掉这段等待，直接按跳接短壁；上层连接与自然检查点通过。仅修订验收输入时机，没有改动作时长或玩家代码。 |
| [054427](evidence/s7-route-20261025-054427.tsv) | 从148.64低台直接跳向右侧蘑菇失败，落入底部正式危险带；ROUTE_ABORT_DEATH，两株蒲公英事件计数均0。自然复生回新检查点，不能称为蘑菇／蒲公英路线通过。 |

全会话5次死亡＝3次受控检查点准备＋2次自然路线失败。此前失败保留，没有用新通过覆盖。

## 正式危险带与下一段依据

[原房间来源摘要](evidence/s7-platformless-room-source-20261025.json)及[实际碰撞危险带](evidence/s7-platformless-actual-hazards-20261025.json)已保存。危险带使用实际 collider bounds 与房间范围相交筛选，不以根节点位置代替范围。

正式危险带包括左上 X244.5003～250.7497/Y154.25～155.25、底部 X250.7499～280.0001/Y144.25～145.25、右侧 X278.5003～280.7497/Y146.75～162.75，以及 X271.2504～273.7496/Y156.25～157.25。最后一处与 S3 独立候选曾用的右台落脚范围相交，不能直接复用候选落点；这不推翻原 S3 有限范围证据，也不据此改危险带。

下一次从新检查点继续：先解析低台到(251,152.75)右向蘑菇的实际入口与支撑，再规划两株蒲公英和避开右台危险带的接力。此前 Crossroad 上层 X243/Y161～163 返回贴纸12的入口仍只是待验证方向，未证明原解法必须绕邻房。

## 结束与剩余门槛

[运行结束](evidence/s7-platformless-final-runtime-20261025.json)：新检查点复生后 `(245.5,147.640)`、ground=true，死亡5，产品数组仍空。[磁盘读取](evidence/s7-platformless-final-disk-20261025.json)确认同一RunId与新检查点已落盘；磁盘计时是上次保存时刻，不等于后来只读快照时刻。

[运行Console](evidence/s7-platformless-console-20261025.json)及[释放后Console](evidence/s7-platformless-console-after-release-20261025.json)均错误／警告0。Play已释放、runInBackground=false；[编辑器状态](evidence/s7-platformless-final-editor-20261025.json)为FrameworkScene，非编译／非更新，另经实际查询确认场景未脏、MVID未变。

森林物理贴纸仍仅4、10、5、6、7五点通过；1、8、9、11、12及 Flying Mantis→Lonely Sticker、其他森林／山顶全路线继续保留缺口。S7未整体收束，S8构建、完整A01—A19与暂缓手柄未通过。
