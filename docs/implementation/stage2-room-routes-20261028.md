# 第二阶段：C完整路线与森林入口候选（2026-10-28）

> **最新限定验收完成（2026-10-29）**：随后单独授权的森林双节点18项及Windows/Player链均通过。最终Broken Road出生为(25,2.66)，另两处浮空保存点也完成正式检查点启动/保存继续；详见[森林双节点验收](stage2-forest-entrance-20261028.md)。本页候选制作过程和旧状态保留为历史，不能取代该最新回执；R3其余覆盖/R4仍未完成。

接续[主工作文档](stage2-0243-acceptance-20261028.md)、[序章四节点](stage2-room-coverage-20261028.md)。MCP仅操作Windward@14c64878d656e2e5，根C:/Users/wuyu/My/Windward；起止现场均核对，不操作另一框架实例。13357份已有文件SHA256基线及必要字节备份保存在`.utmp/stage2-room-routes-20261028/`，不以Git版本覆盖用户未提交内容。

## C完整路线：本轮实际通过的范围

沿用用户已明确授权的“序章四节点定向验收”中的C连续挥旗路线尝试，不扩大为新一批原关测试。修改的是Editor输入观察器，不调整玩家Scheme、轨迹、速度、危险区或运行位置；从正式Position试玩入口的合法左入口(61.25,5.66)开始，后续仅通过现有Input System按键驱动。

| 用例 | 实际结果 | 内容与所有权 |
|---|---|---|
| C独立单关 | 179次采样，完成两处原空隙与两次既有挥旗，最后在(98.884964,6.639999)落地；0死亡 | 始终仅加载C，1玩家、同一run、BGM启动1次；镜头错位0 |
| C→D邻接 | 192次采样，完成相同两次挥旗后跨入D，在(106.148819,7.63995)落地并激活D检查点；0死亡 | 1次跨越、累计3载入/1卸载，末尾C+D；玩家和run各保持同一身份、BGM启动1次；镜头错位0 |

[本轮汇总及完整帧回执](evidence/stage2-room-routes-20261028/route-summary.json)。成功的单关目录为`editor-2d978550728c4345b85ab846bac986ed`，邻接为`editor-c3e7938c2be24548bbe7079282ddafc6`；两项都有停止清理回执：非Play、非Trial、非Cleaning、LastError=null、恢复干净B02Candidate。

首轮`editor-4873adb4df0a457a86bc097d5593c8d8`的两项都在第一空隙失败。观察显示反冲方向已正确，但出手过早，玩家到达中间立面前已落低；随后将输入触发条件改为实际位置x≥70.4/84.1，并在挥旗DirectionTime内短按左以产生向右反冲，保持跳键避免原跳跃截断。没有调整动作能力。第二轮邻接通过，但单关脚本持续向未加载右侧奔跑而超时；第三轮补上出口前释放输入后单关通过。失败回执完整保留，不能把脚本走出未加载内容描述为死亡系统通过，也没有为掩盖测试失败加墙或瞬移。

上述结论只覆盖C从左入口到右出口、以及接入D的路线；不据此声称D完整内部路线、所有序章秘密路线、跨章节或全量关卡已通过。C死亡恢复仍引用上一轮独立证据，本轮成功路线没有死亡。

本轮主动MCP编译并确认Editor新MVID依次为0028a3c5-5fcb-40bc-a6a3-8dc57fe8ccbe（最终单关观察器）、68a5e049-fab5-4575-b033-40a3a64268f5（新增森林候选制作器）；均非编译/非导入、scriptCompilationFailed=false后读取Console，最后一次新读取0错误/警告。制作器编译后尚未启动森林Gameplay。

## 森林入口：已实施，运行验收已授权并进行中

新资源根`Assets/Game/Development/Windward/LevelAuthoring/ForestEntrance20261028/`。已制作FirstStep_Content.unity、BrokenRoad_Content.unity、各自运行描述、ForestEntrance_Graph.asset、唯一ForestEntranceHost.unity，以及两关×Single/Adjacent×Locked/Ready/Spent共12套Trial/Config/Level。正式森林、原A/B及序章四节点内容、七场景发行注册均不替换；Next为空，保留但禁用原森林出口。新宿主仅清空自身原载具引用，内容中没有载具，不推断11条跨关引用已全部处理。

| 小关 | 稳定roomId | 源内容与依赖 |
|---|---|---|
| First Step | wwr-forest-0af5b60b7abb823f | 源块6271823672192556911、非同命名空间检查点1057989052、三条完整危险区；17源根 |
| Broken Road | wwr-forest-c91a320f94ea770a | 源块518576824、检查点427226069、三组原塌陷平台、完整危险区1900450275、原forest-sticker-4；19源根 |

四条原危险区明确归属：1107830734、1607925380、351540712归First Step，1900450275归Broken Road。351540712范围x[0.995630264,25.45897]跨接缝，整体只存First Step，不截断或复制StableId；Broken Road显式RequiredRoomIds包含First Step，因此其Single模式也会加载这份必要依赖，不能称其只加载一个内容Scene。相邻配置同样复用这份内容，不重复加载。更多森林危险区、共享Grid和其他节点未按空间位置自动分配。

源36根全部唯一归属，20份地图指纹（含秘密墙）与源一致，Grid/Anchor/Tile引用、每格颜色/矩阵/flags、世界矩阵和排序保持；源根几何/Prefab/组件类型/Collider形状对照除两处明确检查点位置外无差异。三组塌陷平台的三个Collider引用均指向同一平台根中的三个不同组件，原参数保留。历史源盘点中的collapse-occupancy记录不是当前正式Scene中的8个独立根，本轮以实际Scene为准，没有凭旧计数补造对象。[实际内容对照](evidence/stage2-forest-entrance-20261028/content-proof.json)。

## 实际端口与检查点映射

实际通道地面y=1.75；候选连接锚点(20,2.75)，First Step.Right/1↔Broken Road.Left/2，两个出口触发区均1×4。出生分别(18.75,2.66)、(21.25,2.66)。First Step连接边界(-20,-8.25,40,22)，Broken Road(20,-0.9166667,40,22)；连接边界用于固定槽位，不移动原地图或静态镜头姿态。两边原镜头检测横半宽19.25改为20，offset归零，消除接缝检测空隙；镜头原点、方向与内容坐标保留。

- First Step接缝检查点1057989052：(16.25,3.25)→(16.25,2.66)，原6×5触发范围与ID保持。
- Broken Road接缝检查点518576824/...：(22.5,2.75)→(22.5,2.66)，原4×10触发范围与ID保持。

补查正式检查点入口后，另外两个原保存点因浮空被地面支撑校验拒绝。候选仅把First Step左检查点保存位置(-16.5,-5)→(-16.5,-6.34)、Broken Road上层检查点(26,13.5)→(26,12.66)，原触发区Transform/范围与稳定ID保持；实际地面分别y=-7.25/11.75。首次失败回执[保留](evidence/stage2-forest-entrance-20261028/checkpoint-preflight-initial.json)，修正后四个检查点入口均0错误，[最终预检](evidence/stage2-forest-entrance-20261028/checkpoint-preflight-final.json)。三组平台、贴纸位置和内部内容保持。本轮接口候选只启用每关一个实际需要的槽位；未启用的后续分支不会伪造连接。旧新映射见[candidate-mapping.json](evidence/stage2-forest-entrance-20261028/candidate-mapping.json)，通道支撑探针与路线几何亦保留。12份正式预设入口Edit预检均0错误，各有1条“原出口未采用”的Info；这不是运行通行证据。[预检](evidence/stage2-forest-entrance-20261028/preflight.json)。

两份小关截图已通过现有隔离预览与其唯一正式宿主背景合成并逐张查看：森林背景、原地图及Broken Road贴纸均可见，720×396/NPOT None；不启动Gameplay、音乐或另建背景所有者。图仍固定100%，两个实际节点均1×1，图排版与世界坐标分离。

用户随后明确回复“授权这组森林入口双节点验收”，[授权范围](evidence/stage2-forest-entrance-20261028/authorization.json)已单独落盘；此前四节点授权没有被自动扩大。现已新增显式启动的Editor观察器并主动编译，MVID9f6d1559-3368-4826-9253-abadaaac80c4、非编译/非更新/无scriptCompilationFailed、Console新读取0错误/警告后开始第一批三态与往返。实际结果将在本节续记，未完成部分不能预写通过。测试预设仅现有挥旗初态，不实现第三阶段能力或D10持久解锁。

图上摘要已调整为三条固定单行、省略长文本并以tooltip保留全文，避免状态文字压住按钮；程序切换编排时选择器同步。真实森林截图和100%缩放保持，静态界面回执[见图](evidence/stage2-forest-entrance-20261028/graph-100-percent-final.png)。旧首张程序切换选择器未更新的截图保留，新回执已显示ForestEntrance_Graph。

## 实际E/W状态

E05-R1继续部分完成；R2既有A/B范围通过保持；R3新增C完整单关/邻接路线通过、森林入口两关实际候选已制作并Edit预检通过，森林运行及其余森林/山顶覆盖未完成。R4未评级、未制作X；W19—W21仍未整体签收。没有进入第三阶段，没有升级、部署、改包缓存/模板快照、提交、推送或发布；历史原生AV与旧失败独立保留。
