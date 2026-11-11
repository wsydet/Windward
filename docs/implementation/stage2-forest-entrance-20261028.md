# 第二阶段：森林入口双节点定向验收（2026-10-28—29）

接续[主工作文档](stage2-0243-acceptance-20261028.md)与[C路线/候选制作](stage2-room-routes-20261028.md)。First Step、Broken Road已完成本轮明确授权的独立小关与相邻组合验收，不能以此签收其余森林、山顶、R4或阶段2。

## 授权与实际资源

用户明确回复“授权这组森林入口双节点验收”，范围包括六种挥旗初态、往返、原危险区死亡/检查点恢复及保存继续、三组原塌陷平台、连续路线尝试、贴纸局部合法起点拾取/去重、停止/取消及独立Windows构建。[授权](evidence/stage2-forest-entrance-20261028/authorization.json)。没有扩大到其他森林小关、山顶或全量测试。

MCP唯一目标Windward@14c64878d656e2e5，根C:/Users/wuyu/My/Windward。新资源根`Assets/Game/Development/Windward/LevelAuthoring/ForestEntrance20261028/`包含两份_Content.unity、两份运行描述、ForestEntrance_Graph.asset、唯一ForestEntranceHost.unity、12套Trial/Config/Level和隔离构建引导副本ForestEntranceBuildBoot.unity。原三关、七场景注册、Scheme和旧A/B样板不替换。Next为空，原森林出口保留但禁用。

| 小关 | 稳定roomId | 源内容与依赖 |
|---|---|---|
| First Step | wwr-forest-0af5b60b7abb823f | 17源根：地图/秘密墙、生成支撑、2检查点、3条完整危险区 |
| Broken Road | wwr-forest-c91a320f94ea770a | 19源根：地图/秘密墙、生成支撑、2检查点、3组原塌陷平台、完整危险区、forest-sticker-4 |

36源根唯一归属，20份Tilemap指纹与源相同；Grid/Anchor/逐格Tile引用、颜色/矩阵/flags、世界矩阵、排序、Prefab和Collider几何保持。三组平台的实体/站立/净空Collider仍为同平台根中三个不同组件，原参数保持。[内容对照](evidence/stage2-forest-entrance-20261028/content-proof.json)。旧collapse-occupancy记录未被误当成当前Scene中的8个独立根补造。

危险区1107830734、1607925380、351540712归First Step，1900450275归Broken Road。351540712完整范围跨接缝至x=25.45897，整体只保留于First Step，不切片或复制StableId；Broken Road显式依赖First Step。因此Broken Road Single加载2份必要内容，First Step Single加载1份，唯一玩家/会话/相机/进度所有者仍在宿主。本次新增4条明确危险区归属，原72条待审减至68条，其余不按距离自动分配。新宿主仅清空自身原载具引用；本对内容没有载具，不声称11条跨关载具引用已全覆盖。

## 实际端口及检查点规范化

通道实测地面y=1.75。First Step.Right/1↔Broken Road.Left/2，锚点(20,2.75)，双方1×4触发区。连接边界分别(-20,-8.25,40,22)、(20,-0.9166667,40,22)，固定槽位采用已批准的1/6、1/2、5/6规则。原镜头检测横半宽19.25扩至20、offset归零；静态镜头姿态和地图世界坐标保持。只启用实际需要的一对槽。

First Step出生(18.75,2.66)。Broken Road首候选(21.25,2.66)反冲后退到First Step中的x=17.122；初版只检查地面的断言将其误记passed=true，已明确作废，不能签收该项。[纠正说明](evidence/stage2-forest-entrance-20261028/spawn-correction.json)。新增“结束仍在所选小关边界内”断言后内移出生；(26.5,2.66)又因地面已降至y=.75被正式支撑预检拒绝，未启动Play。最终使用实际地面仍为1.75的(25,2.66)，反冲后x=20.872，仍在本关且有支撑。[最终修正](evidence/stage2-forest-entrance-20261028/spawn-correction-r2.json)。没有移动运行玩家、改变动作参数、削危险区或删校验。

| 检查点 | 原保存位置→新位置 | 修改范围及实测 |
|---|---|---|
| First Step接缝1057989052 | (16.25,3.25)→(16.25,2.66) | 触发根下移，6×5和ID保持；真实死亡恢复/保存继续通过 |
| Broken Road接缝518576824/... | (22.5,2.75)→(22.5,2.66) | 触发根下移，4×10和ID保持；真实死亡恢复/保存继续通过 |
| First Step左侧6271823672192556911/... | (-16.5,-5)→(-16.5,-6.34) | 只改保存点，原触发Transform/范围/ID保持；正式检查点启动及保存继续通过 |
| Broken Road上层427226069 | (26,13.5)→(26,12.66) | 只改保存点，原触发Transform/范围/ID保持；正式检查点启动及保存继续通过 |

后两处首轮入口预检因浮空失败，回执保留；修正后4检查点入口均0错误。[完整旧新映射](evidence/stage2-forest-entrance-20261028/candidate-mapping.json)。最终12入口/4检查点预检见[preflight-final.json](evidence/stage2-forest-entrance-20261028/preflight-final.json)；Edit预检不代替运行验收。

## Editor实际运行

[逐项索引及汇总](evidence/stage2-forest-entrance-20261028/editor-summary.json)：18项选定回执通过并完成清理，其中17项有运行帧，另1项在Ready前取消；合计1833采样、镜头错位0、最多1玩家、17份记录到的独立存储根。同次场内跨关/死亡保持玩家及run；正式返回/继续建立新玩家并保持run/检查点。

| 用例 | 通过内容及边界 |
|---|---|
| 两关六种单关初态 | Locked/Ready/Spent通过；仅Ready生成挥旗，结束在所选边界内且落地。First Step旧帧另复核最终边界，Broken Road采用修正后回执 |
| 双向通行 | 实际跨越2次、累计载入2份内容，玩家/run不变、BGM一次、镜头错位0。双节点互为邻居且有必要依赖，运行期不期待卸载，不伪称第三节点动态释放；停止/取消另证内容退出 |
| 两关原危险区 | 各实际死亡1次、完整恢复并落地，再正式保存返回/继续及继续输入；不是结束在复生过程中 |
| 另外两处检查点 | 正式Checkpoint模式直接启动、原ID激活、落地/保存返回/继续及输入通过，未冒称另有死亡样本 |
| 三组原平台 | 各取得完整计时→隐藏→等待净空→恢复周期。35/48首轮观察错过初次计时，原失败保留；改为必须观察完整有序周期才判定，等待原平台自然运行，不改状态或时长。样本可能在后续再次下落时停止，完整玩家恢复引用独立Death用例 |
| First Step完整主路线 | 从(-18.25,-6.34)合法左侧地面出发，3次原挥旗，经小平台/中间高台到右侧地面，0死亡。首轮落点选过小平台右边界，按真实支撑修正输入目标后通过 |
| Broken Road下层主路线 | 从候选入口出发，4次原挥旗，经3组原平台至右端(57.1491,1.639996)地面，0死亡；未签收上层完整路线 |
| 原贴纸forest-sticker-4 | 从(51.5,12.66)合法局部起点真实跳跃拾取；提交一次、重复拒绝、保存继续后collectedPickupIds/背包各唯一一条。原位置(52.5,14.25)、catalog/pickupId保持，不算左入口完成秘密路线 |
| 停止/取消 | 均恢复干净B02Candidate、非Play/Trial/Cleaning、LastError=null；取消发生于Ready之前 |

观察器只用Input System虚拟键盘及正式试玩/保存/继续接口；不写运行位置、Motor速度、生命、机关状态或调参。关卡所需能力未擅自推定：使用挥旗的成功路线不证明它是唯一路径，预设不实现D10正式解锁持久化。

## Windows及Player

新的`Builds/Windows64/Stage2-ForestEntrance-20261028/Windward.exe`经MCP构建成功：64.575秒、218.78MB、构建错误0/警告0。[构建回执](evidence/stage2-forest-entrance-20261028/build-final.json)。本次显式传10个场景，不改持久七场景注册。引导副本绑定FirstStep_Adjacent_Ready并移除旧B02专用观察对象，正式引导不变。

[Player回执](evidence/stage2-forest-entrance-20261028/player-78ce035b4b01457abc7231cc525d83c1/summary.json)：加载/往返、原危险区死亡1次、First Step检查点完整恢复落地、正式保存返回/继续及输入通过；跨关/死亡保持同玩家，继续后新玩家保持同run。Menu末尾仅引导/MainScene，玩家0/内容0，退出码0。driverCompleted=true、roomErrors=[]、最多1玩家，完整轨迹压缩保留，没有强杀伪造退出。

Player有既有Graphics Ring Buffer空间提示，未改图形参数或扩大引擎调查；不能写Player全程无警告，不能据本次退出0关闭历史UIA原生AV。隐藏运行未取得有效Player截图，不扩为逐图渲染验收。构建后只更新两份描述的制作验收文字，未改几何、试玩参数、运行代码或再次构建。

## 编译、界面和保护

每轮C#修改主动MCP请求编译，新MVID、非编译/更新、scriptCompilationFailed=false并读Console后才Play。最后Editor MVID为cf60c82e-d445-4282-993a-9c48e4396a9b，最终First Step路线与构建前都经过此门槛。UI修订曾产生2条CS0618及误把resolvedStyle.translate分量当Length的2条CS1061；均在编辑模式修正，加载新程序集并新读Console0错误/警告后再Play，不用旧程序集绕过失败。

图固定100%，不装ContentZoomer。修复了用未解析style.scale判断而让平移回弹的问题：平移(123,90)保留为设备像素取整后的(122.666664,90)，非均匀缩放(2,.5,1)恢复(1,1,1)。全部节点本来能以100%放入视口时只平移居中，放不下仍定位单关/平移浏览，不缩小整图。摘要为3条单行，长文本省略、tooltip保留全文；程序换图时选择器同步。两实际节点均1×1，截图合成其唯一宿主的森林背景，720×396/NPOT None，未拉伸地图或预览。[界面证据](evidence/stage2-forest-entrance-20261028/ui-pan-scale-check.json)。

13357份已有文件以本轮脏工作区字节保护，不用Git旧版覆盖。构建自动改了2份项目字体和Input System预载设置；先另存生成原件，核对备份SHA和内存font/material/atlas均非dirty，再恢复本轮起始字节。最终13348份已有文件保持、9份为预期Editor制作/观察代码、样式、C制作状态及工作文档变化，非预期差异0；34份包字体、真实存档、原三关、旧A/B、包/模板及七场景注册保持，见[最终保护](evidence/stage2-room-routes-20261028/protection-final.json)。没有升级、部署、修改缓存/模板快照、提交、推送或发布。

最终[Editor现场](evidence/stage2-forest-entrance-20261028/final-editor.json)为干净B02Candidate、非Play/Trial/Cleaning、非编译/更新、无scriptCompilationFailed，图窗口选中ForestEntrance_Graph且scale=(1,1,1)，5份已加载项目字体及其material/atlas均非dirty。运行程序集MVID仍bd60c0a5-009d-4244-955a-41b206b0de98，本轮未改运行C#；最后[Console新读取](evidence/stage2-forest-entrance-20261028/console-final.json)为0错误/警告。实际完整双节点界面已查看并保留[100%最终截图](evidence/stage2-forest-entrance-20261028/graph-accepted-100-percent.png)。交接后没有继续修改触发编译的资源。

## 实际E/W

E05-R1仍部分；R2既有A/B限定通过保持；R3新增C完整路线及森林入口双节点限定通过，其他森林/山顶独立覆盖、68条危险区归属及后续载具/跨节点依赖仍待推进。R4未评级、未制作X，W19—W21及阶段2不整体签收，阶段3不启动。其余小关身份/内部内容和原整关对照保持，不把源候选数量当作已制作小关数。
