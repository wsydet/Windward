# S7 Platformless Jump 原检查点到双蒲公英（2026-10-25）

接续[入口连接](S7-platformless-entry-20261025.md)。本轮新增通过：原检查点→右向蘑菇→第一株蒲公英左向弹射→挥旗回接中央→第二株蒲公英中央的连续物理接力。右台危险带、左向蘑菇和上层左返仍未通过，没有新取得贴纸。

## 基线与实际会话

Ember 0.22.0、platformer-2d 0.11.3、封存 hash `638e948a428eaa1d1f256e67d414776a`、Unity 6000.5.4f1。起止均为未脏 FrameworkScene；Game MVID `0588b70a-ba83-481d-953f-ef7812ec8476` 未变。无本轮生产 C#／asmdef 修改和待编译改动，未请求冗余编译。仅使用已有正式资产、公开事件及临时 CodeDOM 输入诊断，未创建候选或修改框架／PackageCache。

只启动一次 LaunchManual：`s4-keyboard-manual-20261025-071400-8a3952.json` 为入口返回的目标报告路径，不声称该路径是完成的自动化报告。启动后工具暂未注册，按正式规则每30秒重试，第4次恢复为同一 Windward 实例；新 session `28b2c5bc-4e81-4fa3-bad7-415348db31ad`。恢复后原 runner 为 READY prologue，进入森林后，以 ActivateCheckpoint＋ManualDeath 准备 Platformless Jump 原检查点；这次受控准备不算物理路线。

[开始保护](evidence/s7-platformless-route2-start-protected-20261025.json)和[结束保护](evidence/s7-platformless-route2-end-protected-20261025.json)的82项全部一致。未改 PlayerFeel、重力、风公式、动作时间、危险带、检查点或已装配资产；未重跑 S3／S4～S6 套件或已通过的其他贴纸路线。重复前缀仅用于到达本轮未通过段，不作为新增独立验收计数。未调用异常 MCP 截图路径。

## 新增物理证据

原检查点为 `forest/1778836078/6271823670815076622/checkpoint-9025530827235013759`，稳定起点(245.5,147.64)。低台上方实体悬垂使从250.44直接向右跳无法取得蘑菇；改从台边约251.25起跳，并将空中横移目标限制到251.85，取得右向蘑菇真实弹射(20,10)。这是输入路线修订，不是修改玩家支撑或手感。

[072254](evidence/s7-route-20261025-072254.tsv)首次完成第一株中央回接：蘑菇先送入蒲公英左侧，接受(-15,10)；等弹射释放后 A＋J 挥旗，自身回弹向右，再控制到中央，由上方重入获得(0,15)，最后保持中央空中重复触发，无新增死亡。该记录只通过至第一株。

[072345](evidence/s7-route-20261025-072345.tsv)从原检查点重新接同一必要前缀，在第一株中央弹射释放后接 A＋J，控制落点到第二株中央，实际第二株事件为 `(264.9959,155.376)`、请求(0,15)。整段死亡数保持6，GeneratedCount=2；计划结束后仍保持在第二株空中重复触发。[运行快照](evidence/s7-platformless-two-flowers-20261025.json)记录第二株上方位置。**该证据通过至第二株，不含右台稳定落地／左向蘑菇／房间出口。**

[蒲公英事件表](evidence/s7-platformless-flower-events-20261025.tsv)各列为 Unity time、sourceId、玩家X、玩家Y、请求VX、请求VY；无表头，按实际原始追加顺序保留。中央停留期间会离开再进入而重复触发，不能以事件数量等同独立路线通过数量。临时 SessionState 计数只用于阶段条件，方向与结果还需结合此事件表和运动轨迹。

## 全部失败及范围

[11段索引](evidence/s7-platformless-route2-index-20261025.json)包含每段完整计划、首尾及终止原因。9段 ROUTE_ABORT_DEATH 均为失败；2段 SEGMENT_DONE 结合上述断言才限定为通过。全会话10次死亡＝1次受控起点准备＋9次自然失败。

| 记录 | 实际限制／失败 |
| --- | --- |
| [071938](evidence/s7-route-20261025-071938.tsv) | 从台边向右连续跳越过蘑菇下方，未触发，落入底部危险带。 |
| [072007](evidence/s7-route-20261025-072007.tsv) | 右向蘑菇与第一株已触发，但第一株左侧(-15,10)接力后坠落，第二株未触发。 |
| [072102](evidence/s7-route-20261025-072102.tsv) | 试图在蘑菇后、第一株前挥旗，造风完成前被第一株弹射中断，未建立后续接力。 |
| [072216](evidence/s7-route-20261025-072216.tsv) | 增加等待后已在左侧弹射锁中按旗，未造风（G0），后续坠落；不能将CanWave旧采样或已送按键当成功。 |
| [072312](evidence/s7-route-20261025-072312.tsv) | 从第一株停留现场任意时刻向右，未对齐新一次中央弹射，途中坠落。072345改为用实际中央触发与弹射释放时机接挥旗。 |
| [072453](evidence/s7-route-20261025-072453.tsv) | 第二株后过早挥旗，在右台危险带下降接触死亡，左向蘑菇未触发。 |
| [072533](evidence/s7-route-20261025-072533.tsv) | 挥旗后移到268.2后飞越右台，但到276.89时已降到153.84，错过高处左向蘑菇，最终底部危险带死亡。只证明这次越台未即刻触发上部危险，不是安全路线。 |
| [072620](evidence/s7-route-20261025-072620.tsv) | 第二株后贴右台左壁、真实墙跳已出现；设定160高度门槛未满足，在272.75降到157.66触发危险带。 |
| [072648](evidence/s7-route-20261025-072648.tsv) | 墙跳158.5后挥旗，G3已生成，但在273.54降到157.64触发危险带。左向蘑菇事件计数始终0。 |

驱动[v23](evidence/s7-route-driver-v23-20261025.cs.txt)在v22基础上增加W=CanWave、G=GeneratedCount、Q=Requested、B=IsLaunching诊断和launchLeft严格条件；不修改任何运行时玩法资格／速度。路线仅发送正式gameplay通道合成键盘，结束时移除设备、恢复输入设置与过滤。早期记录仍用v22或仅增加诊断列的版本，计划文件逐段保留。

## 结束与接续

[最终运行](evidence/s7-platformless-route2-final-runtime-20261025.json)为新检查点复生后的(245.5,147.64)、ground=true、死亡10、leftMushroom=0，拾取／背包／旗面数组均空。[磁盘读取](evidence/s7-platformless-route2-final-disk-20261025.json)为隔离RunId `bd19b7311c364fd88809613e93d2ec65`，同一森林检查点、死亡10；磁盘计时是保存时刻，运行计时快照较晚，不应要求两者完全一致。

[运行Console](evidence/s7-platformless-route2-console-20261025.json)与[释放后Console](evidence/s7-platformless-route2-console-after-release-20261025.json)均错误／警告0。Play已释放、runInBackground=false；[编辑器](evidence/s7-platformless-route2-final-editor-20261025.json)非编译／非更新，另经查询确认场景未脏、MVID未变。

下一步继续第二株到左向蘑菇：已有右台左壁接触和第一墙跳依据，需要核对持续按跳、松跳截断、挥旗接管与真实高度，再做限定输入；不修改危险带或手感来迁就自动路线。第二株可在中央自然重复触发作为中间现场，但这是临时空中位置，持久续玩仍回原检查点。未证明原版必须采用本轮这条接力，原解法仍需核对。

贴纸12上层左返仍未验证；Flying Mantis→Lonely Sticker及其余缺口沿用。森林物理贴纸仍为4、10、5、6、7五点，1、8、9、11、12未通过；S7整体、S8构建、完整A01—A19与手柄仍未签收。
