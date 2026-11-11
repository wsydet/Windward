# 相邻森林双分支候选：Between Wall and Dandelion / Platformless Jump（2026-10-29）

<!-- JUNCTION:RUN:BEGIN -->
> 当前选定Editor为35/35项通过、2166采样；剩余：无（仅本组选定Editor范围）。原失败、已替代入口和中断队列全部保留，正常清理后才计通过。R1/R2 Windows构建成功；两次限定Player场景断言通过但退出0xC0000005，不计整体通过。旧十二节点及其证据保持，第二阶段整体未签收。
<!-- JUNCTION:RUN:END -->

> 重启后恢复：用户确认编辑器长期不响应并提供正确项目截图，截图显示资源更新禁用提示，但根因尚未确认。用户自行重启后，MCP已核对原路径、非Play/编译/更新、无编译失败，原B02无脏场景、字体无脏资源，原试玩及队列为空；已加载观察器MVID与提交存档一致，随后Console错误/警告0。1308份当前磁盘文件备份无错误/变化，不保证重启前未保存内存。原无回执请求保留为中断，不计通过。新隔离目录已通过一次性Editor update回调实际启动12入口状态组，运行结果按独立回执和正式清理汇总；不重复启动旧请求。见[恢复与启动证据](evidence/stage2-forest-junction-20261029/restart-recovery-and-resume.json)。

> 重启前接续：用户报告“没有报错，可以继续”后，首次状态查询及4次有界复核仍无法取得Unity现场（3次状态ping失败、1次直接只读执行返回空数据）。本次未耗尽新的10次上限；正等待目标Unity保持前台及实际HTTP Local地址/连接状态，以核对就绪探测。两验收脚本与原提交存档逐字节一致，无新增待编译代码、无重复启动，仍0/35、0采样、无新构建。见[本次只读复核](evidence/stage2-forest-junction-20261029/connection-after-no-errors-report-20261029.json)。

> 历史连接阻塞（用户重启前）：用户本次确认“Windward 已手动编译并恢复响应”后，仍按至少30秒间隔重试10次，全部无法取得目标Unity状态。另用全新标准HTTP MCP客户端成功初始化、列出并选中同一Windward实例，但状态仍报告ping未响应，不能归因于原调用会话缓存，也不能确认Unity侧原因。已停止依赖MCP操作，未重复入口请求；本组仍0/35、0采样，无新构建/Player。前轮观察器编译及Console0回执保持，本次尚未完成当前Unity编译验证。见[本次手动编译后诊断](evidence/stage2-forest-junction-20261029/connection-after-manual-compile-20261029.json)及[前次诊断](evidence/stage2-forest-junction-20261029/connection-after-user-recovered-20261029.json)。

> 历史制作阶段（运行前）：十四节点候选、13条双向连接、156份试玩预设已制作，用户明确授权本组35项定向运行范围。当时入口请求尚无首项运行回执，不能写成通过；当前结果以顶部和runtime-summary为准。原十二节点及其28/28 Editor、R1/R2构建/限定Player证据保持，见[上一轮](stage2-forest-hub-20261029.md)。

## 现场与保护

只操作 `C:/Users/wuyu/My/Windward` / `Windward@14c64878d656e2e5` / Unity6000.5.4f1，Ember0.24.3和platformer-2d既有活动身份保持。起始非Play/编译/导入、原B02无脏场景，上一轮MVID仍加载。18053份既有文件建立逐文件字节哈希基线；WindwardFlow源码、项目字体、ProjectSettings脏工作区内容及Git状态另有实际内容备份至`.utmp/stage2-forest-junction-20261029`，不把哈希清单写成全部文件内容备份。重启恢复另备份1308份当时磁盘文件，不保证重启前未保存内存。新资产只写`Assets/Game/Development/Windward/LevelAuthoring/ForestJunction20261029`。不覆盖Hub、Fork及更早候选，不重跑FormalAssembly、不升级/部署、不改PackageCache/模板快照、不提交/推送/发布。

## 独立内容与来源

| 小关 | 稳定身份 | 保留原内容 |
| --- | --- | --- |
| Between Wall and Dandelion | `wwr-forest-76b24395fccdde01`；源`forest/1399359012/` | 27根、10地图，原秘密墙/检查点、1塌陷平台、4蒲公英、1方向蘑菇、贴纸8及3危险区 |
| Platformless Jump | `wwr-forest-f832ece3672dc63f`；源`forest/1778836078/` | 25根、10地图，原检查点、2塌陷平台、2蒲公英、2方向蘑菇及4危险区 |

[只读原通道/镜头/物理探针](evidence/stage2-forest-junction-20261029/source-probe.json)、[创建映射与检查点旧新位置](evidence/stage2-forest-junction-20261029/content-created.json)、[52根20地图精确对照](evidence/stage2-forest-junction-20261029/source-content-before-seams.json)均保持源内部地形、Grid/Anchor、单格Tile/GUID/矩阵/颜色、碰撞及Prefab关系；本组没有清除Tile、移动墙体或增造机关/危险区。

[49行为配置和引用对照](evidence/stage2-forest-junction-20261029/reference-proof.json)：Between23、Platformless26，errors=[]、跨场景直接引用0。按规范化对象身份比较引用，不把不同场景实例ID当差异。[十二关副本对照](evidence/stage2-forest-junction-20261029/old-twelve-content-copy-proof.json)为errors=[]，旧内部地图/几何/检查点保持。新宿主复用上一轮正式生命周期及背景/区域/唯一玩家接线，新增内容不带玩家或全局Manager。

## 接口规范化候选及实际位置

两个分支都在Crossroad右侧，但高度不同。只在本Junction副本启用其右侧固定区段`y[117.75,153.75]`，三等分中点为147.75/135.75/123.75；启用Right/0和Right/2，中槽禁用。Crossroad原Bottom口、60单位跟随段和1×3版型保持。

| 连接 | 固定槽/锚点与触发范围 | 合法关内出生/恢复 |
| --- | --- | --- |
| Crossroad.Right/2 ↔ Between.Left/1 | (243,123.75)，1×8检测；Between左侧区段y[119.75,127.75] | Crossroad(240.5,121.66)原地面；Between(246.75,120.66)原地面；恢复(246.75,120.75)→(246.75,120.66) |
| Crossroad.Right/0 ↔ Platformless.Left/1 | (243,147.75)，1×6检测；Platformless左侧区段y[144.75,150.75] | Crossroad(240.5,147.66)原右支撑；Platformless出生(246.5,147.66)→(249.5,148.66)原左台阶（R2反冲余量候选）；恢复(245.5,148)→(245.5,147.66)保持 |

[逐口旧新映射](evidence/stage2-forest-junction-20261029/interface-wiring.json)：Crossroad镜头检测右边242.25→243，两新关检测左边243.75→243；不移动相机姿态。两原检查点触发器/ID保持，只微调恢复Y至实际支撑。原一步落差与回返所需跳跃保持，不能只凭图上对接宣称能走通。其余新关出口、Crossroad其他实际开口和分支未登记通行，本次不外推。

## 已完成验证与当前诊断

- [24份新增入口预检](evidence/stage2-forest-junction-20261029/preflight.json)、[2检查点预检](evidence/stage2-forest-junction-20261029/checkpoint-preflight.json)：错误0。
- [8处局部合法起点/终点预检](evidence/stage2-forest-junction-20261029/local-start-preflight-r2.json)：错误0；首轮7点回执保留。起点采用原支撑；Between塌陷平台精确中心(248,126.66)另有[实际支撑/净空探针](evidence/stage2-forest-junction-20261029/between-collapse-start-probe.json)，不能把网格半格枚举未采到该中心误判成无支撑。[合法源点枚举](evidence/stage2-forest-junction-20261029/legal-source-points.json)只作Edit几何依据，不代替可达路线。
- [图与捕获](evidence/stage2-forest-junction-20261029/graph-and-capture.json)：14节点、13双向连接、26启用口，各关显式12槽，156/156预设捕获，全部世界原点0，认可Scheme GUID `807358c2f40ab52499be6a6d8ec41ba6`保持；能力要求和测试解锁状态分离，未评级。
- [两份含背景预览](evidence/stage2-forest-junction-20261029/previews.json)已实际查看，Between720×432、Platformless720×414，NPOT None，均1×1版型；[图现场](evidence/stage2-forest-junction-20261029/graph-ui-saved.json)保持100%平移浏览，没有压缩关卡。
- 新制作器主动MCP请求编译，[新程序集MVID](evidence/stage2-forest-junction-20261029/compiled-builder.json)为`024ccf19-c2ac-45f6-b35e-462ed6a2655e`；非编译/更新、scriptCompilationFailed=false、实际类型已加载。[后续就绪](evidence/stage2-forest-junction-20261029/wiring-recovered.json)再次确认156配置及同程序集。
- 接线请求返回空结果时用户确认“无弹窗等待编译中”，未重复制作。原任务从114/114/115继续到156/156/156并写出最终回执；状态按30秒间隔有界重连，第2次状态查询恢复就绪。只读旧副本对照未生成回执，恢复后单独执行并通过。
- [Console原始诊断](evidence/stage2-forest-junction-20261029/console-after-candidate.json)含6条包内空Editor asmdef错误级日志（Input/UI/Camera/Scene/Resource/Audio）及MCP传输警告，不能写Console0。这些目录只有asmdef、无关联脚本，Unity报告未生成相应空程序集；本轮新C#程序集实际加载，scriptCompilationFailed=false。保留原堆栈，不修改包缓存或删校验。尚未据此进行本组Play或宣称产品运行通过。
- [最终候选现场](evidence/stage2-forest-junction-20261029/candidate-editor-state.json)：非Play/切换/编译/导入、无脚本编译失败、无Trial/清理、运行时玩家0；原B02与新图均无脏标记，缩放(1,1,1)，只保留物理Keyboard，字体源/材质/Atlas无脏标记。[保护核对](evidence/stage2-forest-junction-20261029/protection-candidate.json)确认18053份基线中18051份不变，仅主工作文档及实施README两份授权更新；旧候选/旧证据、20份项目字体和34份包字体无变化，真实存储保持。

## 本轮已授权的定向运行范围

[明确授权](evidence/stage2-forest-junction-20261029/authorization.json)已收到，预计40—60分钟，连续路线输入及修复耗时不确定。只限本组两新关和已声明Crossroad邻接，不扩其余森林/山顶、全量测试、评级、新能力或第三阶段。

[新观察器编译](evidence/stage2-forest-junction-20261029/compiled-observer-r1.json)确认MVID `17729c1e-40aa-4a5d-bf44-2e977d609490`、本轮类型加载、非编译/更新且scriptCompilationFailed=false；随后[Console为0](evidence/stage2-forest-junction-20261029/console-observer-r1.json)再提交Play。前述包内空asmdef旧诊断原样留档，不以本次Console0删除历史。入口组启动返回空结果后查询原请求，首项尚无运行回执，已请用户检查弹窗；不重复启动。

1. 两新Left口及Crossroad两个Right口，共12种正式单关挥旗锁定/可用/耗尽状态。
2. Crossroad↔Between、Crossroad↔Platformless真实往返、同Gameplay/玩家/进度/音乐所有权和邻居增卸载；保存/恢复不能靠重启掩盖接线。
3. 两新检查点的保存继续、各自原危险区真实接触死亡恢复；7危险区完整几何/启用状态对照不等于逐条死亡通过。
4. 3原塌陷平台完整周期、6原蒲公英与3原方向蘑菇实际触发，贴纸8从合法原支撑的局部拾取/去重/保存继续。局部机关用例不代替完整路线。
5. 三条连续、无死亡/恢复/中途重启的选定完整路线：Between正式Left口至原右端地面(279.5,117.66)；Crossroad新低Right口接入Between并走完同路线；Platformless正式Left口经原机关至原右侧塌陷平台(274.5,148.66)。最后一条止于本关原平台，不外推上层危险支路或下一节点。
6. 停止/准备取消清理、新独立Windows构建与限定Player邻接加载/原危险区恢复/保存继续/Menu清理/退出。

Crossroad自身检查点死亡恢复继续待覆盖：本次两个邻关的原检查点触发区覆盖各自选定入口，正常穿越会先激活新检查点；原底口返回亦会激活Rest检查点。不能把邻关恢复冒称Crossroad恢复，也不能为凑通过禁用检查点或移走危险区。须另行核对未接上部路线或明确合法测试初态方案，本组不提前计通过。

## 本轮实际运行与入口R2修订

重启后第一组12入口状态已完成正式试玩和停止清理：11项原始通过、1项失败。失败为Platformless Left Ready：实际生成1次挥旗，唯一玩家/会话/镜头/音乐保持，但反冲使x246.5→242.372，离开原支撑并持续下落，未满足稳定着地断言；原失败帧和清理回执保留，不改断言凑通过。

[入口R2旧新映射](evidence/stage2-forest-junction-20261029/port-r2-recoil-revision.json)：只将本Junction的Platformless Left出生偏移改为(249.5,148.66)，同步6份单关/邻接Config。锚点(243,147.75)、触发区、原地图/机关/危险区/检查点不变，内容场景依赖指纹前后一致。修订前7份资产字节已备份，制作器及其源配方同步修正；主动MCP编译后[加载新MVID](evidence/stage2-forest-junction-20261029/compiled-port-r2.json)为93046d0f-1894-49a3-873a-04e94302ac12，Console错误/警告0。[24入口预检](evidence/stage2-forest-junction-20261029/preflight-port-r2.json)、[2检查点](evidence/stage2-forest-junction-20261029/checkpoint-preflight-port-r2.json)、[156捕获](evidence/stage2-forest-junction-20261029/graph-and-capture-port-r2.json)均无错误。

修订后三态与其余23项已按原授权提交同一新队列。首项Locked已通过并清理，Ready启动前曾无回执并报告ping未响应，用户处理弹窗后原队列继续，R2三态及两处往返均已通过，未重复启动。第一项启动曾由用户选择弹窗后恢复进入原试玩，选择结果以实际Trial状态核对。当时项目字体磁盘字节仍与本轮基线一致，尚未做字体还原或新构建。汇总排除R2之前的三个Platformless入口回执；其余9个未受影响入口通过保留。最新计数以[runtime-summary](evidence/stage2-forest-junction-20261029/runtime-summary.json)为准，不能把候选/Edit/旧出生点通过计入当前R2验收。

### 输入与清理修复记录（R3—R5）

R3高位蒲公英去掉多余起跳后、Between蘑菇改为先垂直起跳再从右侧接近后，两项实际触发通过。贴纸起点246.5的碰撞皮肤贴近上台阶，实际最高仅128.86，不能达到贴纸y132；[R4合法局部起点](evidence/stage2-forest-junction-20261029/pickup-start-input-r4-preflight.json)微移至(246,128.66)，原贴纸位置/身份保持，正式拾取、拒绝重复提交、保存/继续及清理已通过。

R3贴纸尝试中断后，观察器在已释放的player.Context上解绑Health导致NullReferenceException，原始[Console堆栈](evidence/stage2-forest-junction-20261029/console-input-r3-cleanup-error.json)和[未清理队列状态](evidence/stage2-forest-junction-20261029/input-r3-queue-interrupted.json)保留，不计该尝试通过。R4观察器改为持有所订阅的原EntityHealth资源，并在finally保证正式停止；经主动MCP编译加载新MVID后Console0，随后的R4拾取和取消均正常清理。期间两次只读MCP探针分别因Vector序列化和用例切换空引用失败，未修改产品状态，不作为产品API缺陷或编译错误。

R4两平台、上蘑菇及三完整路线仍失败，真实危险区/边缘过冲/剩余输入问题均保留。R5仅修正观察器输入：平台间真实往返等候自然恢复、上蘑菇起跳长短按真实墙接触调整、Between提前制动与弹射返程、Platformless弹射后延后挥旗；不移动机关、危险区、Tile或玩家运行对象。[R3编译](evidence/stage2-forest-junction-20261029/compiled-input-r3.json)、[R4编译](evidence/stage2-forest-junction-20261029/compiled-input-r4.json)、[R5编译](evidence/stage2-forest-junction-20261029/compiled-input-r5.json)均有对应新MVID、非编译/更新和Console0记录。

## E/W实际状态

| 项目 | 本轮结论 |
| --- | --- |
| E05-R1 | 两分支源内容归属补齐，整体仍部分 |
| E05-R2 | 旧样板/十二节点限定通过保持；新两分支35/35选定Editor通过，含入口三态、邻接往返、两检查点恢复、局部机关及三条连续完整路线 |
| E05-R3 / W19 | 十四节点候选已制作；原三主题逐小关全覆盖未完成，本组正式单关与相邻组合的选定完整路线通过，不能外推剩余原三主题 |
| E05-R4 / W20 | 固定100%图、实际端口和含背景等比预览保持；本组未评级、X未做 |
| W21 | 本组选定Editor 35/35；R1/R2 Windows构建成功，限定Player两次场景通过但异常退出；Editor选定已无剩余；原生退出及全主题仍未整体签收 |

序章A—D及森林十二节点证据保持；继续森林后仍须制作山顶独立小关。第二阶段整体未完成，第三阶段不启动。


## 2026-10-30接续：已运行、失败及保护边界

R7开始只在验收观察器内保存/恢复Application.runInBackground与targetFrameRate，以避免失焦停顿；目标60，实际采样约36—53 FPS，不写稳定60。停止时还原原background=false、FPS=-1；不改PlayerSettings、Time.fixedDeltaTime、认可Scheme或正式手感。R6只作静态/编译衔接，不计独立运行通过。

R8上层方向蘑菇采用原右壁→原悬块右面→原蘑菇的真实墙跳输入，通过原sourceId事件确认；Platformless右平台完成Counting→Hidden→WaitingForClearance→Ready后返回落地。R10中央平台改为返程下降初段挥旗、瞄准同一原平台右半部(267.5,148.66)，避免相邻蒲公英；原起点(266.5,148.66)、平台位置/计时/Prefab与危险区保持。两平台通过均不是手动复位。

R17 Platformless完整路线正式Left口(249.5,148.66)→两原蒲公英→原右塌陷平台，通过连续真实输入：两花均中央上弹、三次挥旗，终点(275.028137,148.639969)、落地；没有死亡/恢复/中途重启。中间支撑短暂落地时使用新的跳跃按下，二花上方制动、末段延后挥旗；只修改Editor输入脚本，没移动玩家或机关。详见[选定事实](evidence/stage2-forest-junction-20261029/selected-facts.json)。

Between早期直接追风会从风场下缘落出；R14实际记录到风速+8，不能误写成风场未接线。原平台/悬顶只读物理网格及失败帧保留，上部尝试没有通过。R18后实际使用原蘑菇→原两花→右向风→返回原蘑菇→通过受风花朵→反向挥旗→原中柱的连续路线，已实测到中柱；后续右端路径仍以各次真实回执为准，不能把途中到柱、局部机关或无死亡但落空的尝试计作完整通过。观察器各轮主动编译记录（最终完整单关为[R23](evidence/stage2-forest-junction-20261029/compiled-input-r23.json)）含新MVID/编译导入状态及Console；中途R9六条既有包内空Editor asmdef诊断原样留档，其余对应轮次Console以实际回执为准，不改PackageCache。

[R1构建](evidence/stage2-forest-junction-20261029/build-r1-result.json)：66.564375秒、275.75MB、0错误/0警告，输出`Builds/Windows64/Stage2-ForestJunction-R1-20261029/Windward.exe`；显式22场景列表包含新Boot/宿主/14独立内容，EditorBuildSettings场景清单保持。后续变化仅为Editor观察器/输入脚本和本文档，未改变此Player产品内容版本。

[两次Player退出限制](evidence/stage2-forest-junction-20261029/native-exit-r1-limitation.json)：两个全新存储均完成Crossroad低右口→Between、内容4→2、玩家唯一、原危险区死亡一次/自身检查点恢复、同Run保存继续、Menu玩家0；但进程退出均0xC0000005，整体Player不计通过。既有本地退出门禁原样保留，日志已走正式框架清理/Application.Quit，不据此扩大引擎/原生AV调查。隐藏截图不作为视觉签收，Player限定场景也不外推三完整路线。

[构建副作用还原](evidence/stage2-forest-junction-20261029/build-side-effects-restored.json)仅精确还原本轮脏工作区的ProjectSettings已知preloadedAssets变动；两项目TMP字体磁盘未变化，20项目字体及34包字体按字节核对，不能把没有发生的字体写回声称为重新制作字体。最新保护/字体内存与Unity清理现场另见最终回执。B03/字体保护/本地退出的既有适用证据继续保留。

未覆盖仍包括Crossroad自身检查点死亡恢复、其余源分支/森林/山顶独立小关、逐条全部危险区恢复、D14难度标尺/逐关评级、X及A→X→B、原三主题组合；本组仍未整体签收，第三阶段不启动。


## 最终选定结果与交接（2026-10-30）

本组35/35选定Editor通过、2166帧采样，100次实际尝试中的62次失败原样保留，3份旧出生点入口通过已按R2修订排除。35份选定回执均有健康正式停止清理；不把100次尝试写成100项覆盖。[最终汇总](evidence/stage2-forest-junction-20261029/runtime-summary.json)、[逐项事实](evidence/stage2-forest-junction-20261029/selected-facts.json)可复核。

三条完整路线最终均为正式入口、连续真实输入，无死亡/恢复/中途重启、唯一玩家/Run/音乐保持、cameraMismatch=0：

| 完整路线 | 选定证据 | 终点 |
| --- | --- | --- |
| Between Left到原右地面 | R23 `editor-ac79e78295574472bf3aa6b3011f83e7/B-MainSingle.json` | (279.3546,117.639961)，落地 |
| Crossroad低Right接入Between并到原右地面 | R22 `editor-d7b76a80fa0b43fb8eebd0a2257b8c4e/C-B-MainAdjacent.json` | (279.554657,117.639977)，落地；crossings=1、Load4/Unload2，内容4→2 |
| Platformless Left经两原蒲公英到原右塌陷平台 | R17 `editor-f51a5a7381db44e2ba06d3bcfd718eb3/P-MainSingle.json` | (275.028137,148.639969)，落地；原平台进入Counting |

Between最终没有使用未通过的上部替代路径：原蘑菇→原左花→右向风→返回原蘑菇→通过受风花朵→左向挥旗→原中柱→沿原中柱右壁下降→右向风→原右地面。原柱壁实际承接反冲，末段原低蒲公英实际触发；两完整路线各3次挥旗，原高蒲公英的受风禁用有事件记录。R23只将中柱落地制动按实际速度的停止距离控制，输入阶段衔接后即出柱；不改玩家速度/重力/能力或柱体。此前出柱、悬顶、空中反冲落空及各种死亡尝试均不计通过。

[图卡状态同步](evidence/stage2-forest-junction-20261029/authoring-status-sync.json)与[逐字段对照](evidence/stage2-forest-junction-20261029/authoring-status-byte-proof.json)只更新Junction内Crossroad/Between/Platformless的验证文字及两新关已有挥旗需求标签；156份捕获通过。端口、身份、内容、评级、能力解锁/耗尽预设和所有权保持。需求标签不自动授予测试能力。

[R2 Windows构建](evidence/stage2-forest-junction-20261029/build-r2-result.json)：48.124844秒、275.75MB、错误0/警告0，输出`Builds/Windows64/Stage2-ForestJunction-R2-20261030/Windward.exe`，包含最终图卡信息。R1保留；R2未另运行Player，不把R1两次场景断言或R2构建通过写成R2 Player通过。原生进程退出0xC0000005仍独立未解决，W21本组/阶段整体均未签收，不扩大原生调查。

[R2设置还原](evidence/stage2-forest-junction-20261029/build-r2-side-effects-restored.json)、[20项目字体字节及观察器正文对照](evidence/stage2-forest-junction-20261029/project-font-final-20261030.json)、[最终保护](evidence/stage2-forest-junction-20261029/protection-final-20261030.json)：18053份既有基线中18051份不变，仅主工作文档/实施README两份授权更新；unexpected=[]，旧正式场景/候选/证据、20项目字体/34包字体及真实存储保持。构建前后两TMP字体源/材质/Atlas未发生需还原的磁盘变动，ProjectSettings按本轮实际脏字节精确恢复。

首次收尾探针错误地省略了字体子目录，返回空列表，未计字体内存通过；随后按真实5份TMP路径确认所有源/材质/Atlas无脏标记。发现并清除1份历史中断遗留、非native的本观察器虚拟键盘，见[定向清理](evidence/stage2-forest-junction-20261029/orphan-input-cleanup-20261030.json)，不冒称各次Stop回执自动覆盖了该遗留设备。

构建后观察器字节相对R23存档仅多UTF-8 BOM，正文逐字一致；随后再次主动MCP请求编译并确认[最终加载与Console](evidence/stage2-forest-junction-20261029/compiled-final-20261030.json)：当前MVID `c1c535f9-3974-49d2-9536-06b19f51e445`、新BrakeAim API已加载、非编译/导入、scriptCompilationFailed=false。Console有6条既有包内空Editor asmdef错误级诊断，非C#编译失败，但不能写Console0；原堆栈保留，未修改PackageCache。

[最终交接现场](evidence/stage2-forest-junction-20261029/final-handoff-20261030.json)：非Play/切换、Trial/清理/队列均空，background/FPS还原false/-1，只有物理Keyboard；原B02无脏场景，运行时玩家0（只有B02编辑对象，Context为空）。图已切到Junction14节点，缩放(1,1,1)，无图资产脏标记。此后不再修改触发编译的资源。
