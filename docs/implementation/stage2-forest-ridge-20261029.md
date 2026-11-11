# 相邻森林小关：Sticker behind / Flying Mantis（2026-10-29）

> 已获授权并实际执行：Sticker behind / Flying Mantis的新八节点候选当前选定Editor回执通过32/32项、2793采样；12种入口状态、两处往返、四检查点原危险区死亡恢复/保存继续、三平台完整周期、五个原蘑菇、贴纸去重/保存继续及准备取消已有通过回执。Flying左入口因原地面挥旗反冲由(133,88.66)内移至(135.5,88.66)，锚点/地形/检查点不变，三态复验通过。Sticker实际返回被原单向支撑阻挡后，仅新候选清除(-17,-9)/(-16,-9)两Tile并停用对应源根，形成世界x[94,96]回落口；底口出生x97.5→100.5保留原挥旗反冲余量，检查点不动，三态与上下往返复验通过。接缝修订后的R3 Windows构建及隔离Player邻接加载、死亡恢复、保存继续/Menu清理与退出0已通过。隐藏截图黑帧不作视觉证据。Editor修改经MCP主动编译并确认新程序集加载，Console历史警告/失败保留。三条正式入口完整主路线保持通过；Carrier-F辅助尾项已用原下层净空路线连续两次实际通过，无死亡/恢复，旧失败保留。原失败/旧候选/旧证据保留，不扩大为整体签收。 下方制作轮记录保留历史时点，以文末本组运行接续和最新汇总为准。

本轮已在新的 `Assets/Game/Development/Windward/LevelAuthoring/ForestRidge20261029` 制作两份独立内容，续接既有六节点，形成8节点、7条显式双向连接及84份试玩预设。**已制作、已编译、短Edit预检通过；新候选尚未进入Play、尚未构建、尚未通过通行/恢复/完整路线验收。** 旧六节点及上一轮三条主路线的原始证据继续按原范围保持。

实际目标仍为 `C:/Users/wuyu/My/Windward`、`Windward@14c64878d656e2e5`、Unity6000.5.4f1。开始时有576条Git状态记录；本轮先保存14981份文件的SHA256及工作区状态到 `.utmp/stage2-forest-ridge-20261029`，不以HEAD覆盖已有修改。不运行WindwardFormalAssembly，不修改正式三关、认可Scheme、运行时玩法、包或模板，不提交/发布。

## 独立内容与来源

| 新小关 | 稳定roomId | 实际保留内容 |
| --- | --- | --- |
| Sticker behind | wwr-forest-bec59908c3ed3e6f | 原地图/秘密墙、2塌陷平台、2方向蘑菇、2检查点、5完整危险区、原forest-sticker-6 |
| Flying Mantis | wwr-forest-11dbc64b059c3201 | 原地图/秘密墙、7格塌陷平台、原螳螂、3方向蘑菇、2检查点、5完整危险区 |

源资料明确记录Sticker behind→Flying Mantis；Bounce上方原竖井是续接Sticker behind的候选通道。没有按横坐标直接把Bounce接Flying，也没有制作新支线或新玩法。来源根清单及4处检查点旧新恢复点见[内容创建回执](evidence/stage2-forest-ridge-20261029/content-created.json)。同一宿主继续复用已有正式生命周期、独立内容命中/载具/拾取登记和必要邻居保留，不另建玩家、相机、进度、BGM或Manager。

[20地图与50源根对照](evidence/stage2-forest-ridge-20261029/normalized-content-proof.json)无差异；Grid/Anchor、单元格身份/矩阵/颜色、碰撞、Prefab、启用状态及危险区完整范围保持。[58个脚本组件对照](evidence/stage2-forest-ridge-20261029/reference-proof.json)核对序列化配置和对象引用，除声明的检查点恢复位置外均一致，跨场景引用0。候选目前无需额外跨房地形/载具依赖；这不提前证明实际卸载或跨边界运行通过。

原六份内容复制到新目录，保持roomId和内部对象身份；[六关副本对照](evidence/stage2-forest-ridge-20261029/old-six-content-copy-proof.json)核对原地图/几何/检查点无变化。只有新副本的Bounce增加上口和镜头检测上边，原ForestCanopy20261029全部资源不改。图排版位置独立于游戏原点，所有authoredWorldOrigin保持零。

## 十二槽与接口规范化候选

沿用已获准的固定对接区段三等分中点规则；每关仍显式12槽，只启用必要接口。本轮几何候选已经落盘，真实双向通行尚待新授权验收。

| 对接 | 原通道/检测边 | 固定段与锚点 | 关内出生与实际触发区 |
| --- | --- | --- | --- |
| Bounce.Top/1 ↔ Sticker.Bottom/1 | 原左上竖井x94—99；Bounce检测上沿76、Sticker检测下沿79 | 两端固定横段[94,99]；锚点(96.5,77.75)；检测边同步到77.75 | Bounce(96.5,69.66)，Sticker(97.5,81.66)；两端5×1 |
| Sticker.Right/1 ↔ Flying.Left/1 | 原横向开口y88.75—91.75；检测右边130.25、左边131.75 | 固定竖段[88.75,91.75]；锚点(131,90.25)；检测边同步到131 | Sticker(130,88.66)，Flying(133,88.66)；两端1×3 |

锚点不等于玩家出生点。较深的Bounce上口合法出生点仍在本关原有支撑上，不伪造边界空中初态；Sticker保留原单向落脚。没有删除、重铺或移动地形、平台、危险区、贴纸和原检查点触发器，也没有修改玩家体积/手感或原机关参数。后续实测若发现必要接缝，再单列旧新映射，不能只改图标。

4处检查点仅修改恢复点y：Sticker的(97.5,81.75)→(97.5,81.66)、(128,84.75)→(128,84.66)；Flying的(133,88.75)→(133,88.66)、(164,85.5)→(164,85.66)。稳定ID、触发范围不变。[接口回执](evidence/stage2-forest-ridge-20261029/interface-wiring.json)记录实际Portal与镜头检测旧新边，静态镜头姿态保持。Flying右侧及其余相邻源节点尚未接入。

## 试玩、编排与本轮验证

84份预设覆盖8节点的14个启用入口×单关/邻接×已实现挥旗Locked/Ready/Spent。测试已解锁状态与小关RequiredAbilities仍分开，未自动授予；未评级，不推断正式解锁持久化。

本轮只运行新增入口直接相关的[24份Edit入口预检](evidence/stage2-forest-ridge-20261029/preflight.json)，包括新两关3个入口及Bounce新上口、三种挥旗状态、单关/邻接，错误0。[4检查点独立单关预检](evidence/stage2-forest-ridge-20261029/checkpoint-preflight.json)同样错误0，检查实际实体占用和脚下支撑。没有重跑旧60份运行验收，没有把预检视为能力已实测或危险区真实死亡通过。

两张[含背景静态预览](evidence/stage2-forest-ridge-20261029/previews.json)已生成并实际查看，均720×414、NPOT None；读取唯一宿主背景，只在隔离预览Scene合成，无第二运行背景所有者。[图检查](evidence/stage2-forest-ridge-20261029/graph-inspection.json)为8节点、7连接、画布scale=(1,1)，新增两关1×1，既有跟随长段1×2保持；不缩放画布、不压缩左右比例。

新增制作器 `WindwardForestRidgeBuilder.cs` 经MCP scope=all主动编译；首次刷新等待超时后，按30秒有界恢复，第1次查询成功，新类型已加载、Editor MVID `bbddfa8f-f22b-4f82-8d18-641c886a99e8`，非编译/更新且scriptCompilationFailed=false，再读Console0错误/警告，见[编译回执](evidence/stage2-forest-ridge-20261029/compiled-builder.json)。批量创建预设另一次MCP返回不完整，原操作实际已生成84份；等待后第1次恢复，查询结果确认后未重复生成。4条MCP连接关闭警告保留在[原始Console](evidence/stage2-forest-ridge-20261029/console-after-wiring.json)。

取证脚本曾因旧API/诊断字段大小写、EditorJson外层包装和Vector2循环序列化失败，均为内存探针问题；未更改产品校验以消除诊断。初次引用对照包装误判另保留在 `reference-proof-initial-wrapper-mismatch.json`；修正读取方式后重新取得通过回执，旧失败不改成通过。最后通过MCP刷新所有新资源并检查现场。

[最终现场](evidence/stage2-forest-ridge-20261029/final-editor-state.json)为非Play/Trial/清理/编译/更新、scriptCompilationFailed=false、timeScale1、运行玩家0、字体及其材质/图集dirty为空，B02Candidate干净。Console历史快照先保存后清理，[最后读取](evidence/stage2-forest-ridge-20261029/console-final.json)为0错误/警告，不抹去此前连接警告。[14981份基线保护核对](evidence/stage2-forest-ridge-20261029/protection-final.json)仅两个总入口文档发生预期更新，14979份旧文件字节保持，非预期变化0，旧候选/旧证据变化0；34份包字体源和真实存储保持。

## 待授权的定向运行范围

预计25—40分钟，连续输入和接线修复时间不确定；仅本轮两新关、Bounce新上口与现有邻居，不扩其他森林/山顶或全量测试：

1. 新两关3入口的9种正式单关挥旗状态，加Bounce新上口3种状态；入口支撑、能力接受/拒绝与隔离。
2. Bounce↔Sticker上下往返、Sticker↔Flying横向往返与当前关＋直接邻居增卸载，保持同一玩家/run/唯一表现。
3. 4检查点原危险区真实死亡恢复、保存/返回/继续；原3塌陷平台、5方向蘑菇及螳螂实际承载/风驱/弹射；原贴纸合法局部起点拾取与去重。
4. Sticker正式下口→原右检查点/右口；同路线继续进入Flying原左检查点；Flying正式左口→原内部挑战→右检查点。要求连续真实输入，无死亡/恢复/中途重启；局部机关经过不代替完整路线。
5. 停止/准备取消清理；新的隔离Windows构建及Player邻接加载、死亡恢复、保存继续/Menu清理和退出。Editor完整路线与Player选定范围分开记录，不互相替代。

项目AGENTS指向的[正式规范入口](../../AGENTS.md#ember-项目公共规则自动同步)明确：“全量重测，或预计耗时较长的测试，必须先获得用户明确授权。”旧Stand/Bounce三路线授权已执行完成，因此本组尚未启动，待用户明确授权。

## E/W实际状态

| 项目 | 本轮状态与未覆盖 |
| --- | --- |
| E05-R1 | 源归属/接口候选继续补齐，仍部分；不重新以整关盘点替代实现 |
| E05-R2 | 原A/B限定通过保持；本轮新接口尚未运行通过 |
| E05-R3 / W19 | 森林新增2份独立内容、预设和编辑态对照；累计8节点候选，正式运行仍待本组验收；原三关全覆盖未完成 |
| E05-R4 / W20 | 图与真实槽位/截图/版型保持，评级刻度未定、未评级、未制作X |
| W21 | 新两处连接/恢复/卸载/连续输入/构建未验；旧限定通过不扩大 |

第二阶段整体未签收，第三阶段不启动。历史原生AV独立保留，未扩大引擎调查。

## 本组授权后的运行接续

已获授权并实际执行：Sticker behind / Flying Mantis的新八节点候选当前选定Editor回执通过32/32项、2793采样；12种入口状态、两处往返、四检查点原危险区死亡恢复/保存继续、三平台完整周期、五个原蘑菇、贴纸去重/保存继续及准备取消已有通过回执。Flying左入口因原地面挥旗反冲由(133,88.66)内移至(135.5,88.66)，锚点/地形/检查点不变，三态复验通过。Sticker实际返回被原单向支撑阻挡后，仅新候选清除(-17,-9)/(-16,-9)两Tile并停用对应源根，形成世界x[94,96]回落口；底口出生x97.5→100.5保留原挥旗反冲余量，检查点不动，三态与上下往返复验通过。接缝修订后的R3 Windows构建及隔离Player邻接加载、死亡恢复、保存继续/Menu清理与退出0已通过。隐藏截图黑帧不作视觉证据。Editor修改经MCP主动编译并确认新程序集加载，Console历史警告/失败保留。三条正式入口完整主路线保持通过；Carrier-F辅助尾项已用原下层净空路线连续两次实际通过，无死亡/恢复，旧失败保留。原失败/旧候选/旧证据保留，不扩大为整体签收。

本组32项均有选定通过及健康清理回执；只覆盖当前两新关、Bounce新上口与声明的既有邻居。

四检查点此前保存继续观察器失败，现已修正观察器代次/键盘释放边界并实际复验；最初Death-K0输入越过原危险区，改为在原下层坑内落下后实际死亡恢复通过。原始观察器、输入和接线负例均保留。螳螂局部试验与正式左入口完整路线分开记录，不扩展载具查询范围、不改原机关参数。

[三条完整路线](evidence/stage2-forest-ridge-20261029/main-routes-summary.json)分别为Sticker单关7.58秒、Sticker继续邻接Flying6.96秒、Flying单关9.58秒，共555采样；每条同一玩家/run、健康100/死亡恢复0、最多1玩家、BGM一次/镜头归属偏差0。Flying实际登乘、41个受风采样、受风样本x148.7161—159.100311及原载具4次弹射有原始证据。独立Carrier-F先前失败保留于[旧开放问题](evidence/stage2-forest-ridge-20261029/carrier-coverage-and-open-observer.json)；后续改为提前转入原下层净空、未到位置超时即失败，已[连续两次通过](evidence/stage2-forest-ridge-observer-20261029/carrier-two-consecutive-passes.json)，分别7.77/7.84秒，实际登乘/受风、健康100、死亡恢复0、镜头偏差0且清理健康。仅Editor观察器与独立输入计划变化，运行源码/场景/配置不动，R3构建及Player证据继续适用。

最新Editor输入驱动经MCP显式编译，已加载MVID `d5a89338-03df-4a7d-902c-92101a6b3305`，非编译/更新且scriptCompilationFailed=false，随后读取Console并保留六条既有包空Editor asmdef诊断与MCP警告；业务编译成功，新读取0错误/警告再Play，见[最新编译](evidence/stage2-forest-ridge-observer-20261029/compiled-r10.json)。中途HTTP服务断连及弹窗均保留过程，用户处理后先查询原操作/同实例，未重复启动。R7废弃字段CS0414已删除并重新编译；此前包内空Editor asmdef诊断与最初错误短构建场景表保留，不据最终Console空抹去历史。

[运行汇总](evidence/stage2-forest-ridge-20261029/runtime-summary.json)仅选择通过且正式清理健康的用例，并排除接缝修订前已失效的底口三态；[两格接缝旧新映射](evidence/stage2-forest-ridge-20261029/return-seam-r6.json)、[出生余量](evidence/stage2-forest-ridge-20261029/bottom-spawn-r6.json)、[修订后的50源根/20地图对照](evidence/stage2-forest-ridge-20261029/normalized-content-proof-r6.json)及[24入口预检](evidence/stage2-forest-ridge-20261029/preflight-r6.json)保留范围依据。

当前接缝版本的[R3 Windows构建](evidence/stage2-forest-ridge-20261029/build-r3.json)为64.01秒、275.22MB、0错误/警告，使用显式16场景清单，未更改正式场景登记；[隔离Player回执](evidence/stage2-forest-ridge-20261029/player-3635992e4ff347a5af511e8266799189/summary.json)通过内容3→2、最多1玩家、原危险区死亡1次/完整恢复站稳、同run保存继续/继续输入、Menu玩家0及退出0。隐藏截屏仍为黑帧，不据此声称图像通过；[新的编辑预览](evidence/stage2-forest-ridge-20261029/preview-sticker-r6.json)已实际查看，720×414、NPOT None，含原宿主背景并保持比例。R2构建及两次失败Player原始记录不覆盖。

[构建副作用恢复](evidence/stage2-forest-ridge-20261029/build-r3-side-effects-restored.json)仅恢复两份已确认动态字体和预加载列表至本轮实际未提交备份。[最终现场](evidence/stage2-forest-ridge-20261029/final-acceptance-verified-state.json)为非Play/Trial/清理/编译/更新、scriptCompilationFailed=false、timeScale1、运行玩家0、仅物理Keyboard、干净B02；B02中原制作PlayerController保留且IsRunning=false，不能为追求对象数0删除它。TMP源字体/材质/图集dirty为空；图窗口渲染另有原生TTF的只读NotEditable衍生Font Texture dirty，未保存或清除标记，TTF源字节保持。八节点/七连接图已打开，画布scale=(1,1)。

[15555文件基线保护](evidence/stage2-forest-ridge-20261029/protection-acceptance.json)记录19处预期变化、非预期0、旧候选/源场景/旧证据变化0、34包字体源保持及真实存储不变；新测试/证据/构建均用独立路径，没有提交、推送、发布、包升级或模板重部署。

| 项目 | 当前实际状态 |
| --- | --- |
| E05-R1 | 源归属与接口候选继续补齐，仍部分；不把源盘点当独立实现 |
| E05-R2 | A/B旧限定通过保持；新O-K/K-F两处实测往返与同会话加载通过 |
| E05-R3 / W19 | 八节点候选，本组Editor 32/32项；其余森林/山顶与原三关全覆盖未完成 |
| E05-R4 / W20 | 固定100%编排、真实槽位、含背景等比预览；未评级、未制作X |
| W21 | 仅按本组实际回执签认；原三关逐关覆盖及插入组合整体未签收 |

第二阶段整体未签收，第三阶段不启动。上方“未Play/待授权”等属于制作时点，现已由本节接续状态更新。
