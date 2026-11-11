# M2.02：FirstStep 原低点至 Rest 的入口、输入与断言准备

2026-11-01，接续 M2.01；本轮只准备新范围。M0 6/6、M1 8/8 保持，M2 仍 1/6。M2.02 尚无实际运行/人工/构建结果，不能以本回执或跨口记录完成父任务。M3 原25项仍暂缓，J仍3/9，J05先于J08。

## 本批现场与保护

唯一目标 Windward@14c64878d656e2e5，Unity6000.5.4f1，Ember0.25.1，活动platformer-2d0.13.1。开始B02Candidate干净，无Play/Trial/清理/编译/导入；Runtime58d1f6b2-b60b-4ef4-be30-f21df26c1bc3、Editor3df9d6be-8f35-46ea-a668-6a15f154d708，M1驱动idle。既有3个progression虚拟设备保持。当前60/true只作为本轮开始实测值；R3首次pacing恢复false、最初原值无法证明精确恢复的限制继续保留。

[保护基线](evidence/forest-m2-02-preparation-20261101/protection-before.json)包含40,573路径、原47个缺失项；本批待改文件原字节在`.utmp/m2-02-preparation-20261101/before/`。[76文件核对](evidence/forest-m2-02-preparation-20261101/frozen-files-check.json)全部一致，未重建18房19边。新增文件不覆盖原失败、旧库或R2/R3证据。完整Git状态同证据目录。

## 可审查的正式入口

原FirstStep_Default_Ready的includeNeighbors=0，保留原样，不能拿它跑九边主路。准备独立`Trials/FirstStep_Adjacent_Ready_M20220261101/{Trial,Config,Level}.asset`，复用ForestAbilityMigration图及原FirstStep描述，经`WindwardRoomProduction.CreateTrialPreset(..., adjacent:true)`和官方guard创建，不复制房间或内容场景。正式启动仍用`WindwardRoomGraphWindow.Start(level, 原低检查点ID)`，沿原检查点(-16.5,-6.34)，Profile、Ready1次、health100，无after诊断种子；Next/ChapterRoute为空。

原低点ID为`forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759`。图依赖必须保持`d3676f07202984d3f923b7c3dc4553ee`。新增预设只用于隔离F模拟；正式前序授旗仍未接线，abilityEntrances为空，不代表正式取得F资格。

正式Trial在任何模块Init前生成新的GUID隔离库，位于Library/PlayerFormalAcceptance之下；Ready后记录实际绝对路径、唯一run/player/旗Session、实际Powers和空事件，禁止复用旧库或正式槽位兜底。旧库不删、不移动。

## 输入策略与分段断言

新增Editor驱动`WindwardForestMainRouteAcceptance`。启动要求本批明确授权落盘，准备阶段不生成authorization.json、不调用Start。Ready后显式BeginInputs；Input仅接受A/D/Space/J，每次0—5秒，并立即向同一测试键盘QueueStateEvent。Update持续提交同一状态，墙钟或游戏时限先到即松开；不额外InputSystem.Update或Tick玩法，不写玩家位置、速度、生命、能力或机关。新Space须先明确松开并观察FreshJumpRequested，不以持续按住冒充新跳；挥旗先观察实际转向，再请求J并等待GeneratedCount增加，之后依据实际接触/落脚接续。

采用反馈输入：按磁盘frames.ndjson观察的真实位置/速度/支撑、动作和机关回调推进条件；正式输入执行在游戏帧回调内，MCP只用于装配有界输入片段与停止，不以频繁主线程查询代替控制。每次片段改动保存源码及阈值到本次attempt子目录；不宣称已有整套自动驾驶或低帧重复稳定性签收。

| 分段/固定边 | 实际输入策略与来源 | 分段完成必须满足 |
|---|---|---|
| FirstStep低点→Right/1，F01→Broken Left/2 | 复用R3 low-edge真实通过的跑跳/反向挥旗/三原落脚反馈；末段在原中央地面跑至x≈3.253起跳，不能改为默认点；跨Right前先保留原右平台落脚 | 全程F/墙Powers关、原三个落脚有ground/实际坐标证据；F01精确一次，目标合法落脚；不能直接把M1内部通过当本次连续通过 |
| Broken Left/2→Top/0，F02→Jump Bottom/0 | 原塌陷落脚和向上F跳/旗；新Space边沿、反向制动按真实状态。R3只证明相反方向，不能直接倒放按键 | 原塌陷触发/承载证据，before F无W/事件；F02精确一次、进入原Bottom、实际支撑。失败先区分输入和原几何，保留帧 |
| Jump Bottom→训练牌→Right/2，F03→Mushroom Left/3 | R3 full-return-vertical-input中的真实到牌前缀及R2/R3未变依赖；原蘑菇触发、柱前向上/转向挥旗，主动接触(56.75,22.66)牌 | 真实成功提交恰1次、只新增W、不补次数/CD；跨Right前有完成事件，F03一次、同玩家/run，不用Grant/after预设补资格 |
| Mushroom Left/3→Top/1，F04→Stand Bottom/1 | 复用原四蘑菇、墙接触后松Space再新按的攀升路线；参考历史Canopy输入，只作导航，不自动复用旧Legacy通过 | 原蘑菇来源/实际弹射与本房竖向镜头范围，合法落脚和当前FW；F04一次、目标镜头/加载依赖正确 |
| Stand Bottom/1→Right/1，F05→Bounce Left/1 | 历史Stage2-ForestCanopyMainRoutes的s-low-left至s-to-bounce；原中台→登乘→风驱螳螂→上检查点→塌陷→右台阶；延迟参数改成真实条件 | HasRider、载具Strong/WeakBits与位移、原塌陷StableId含1137387767、原上检查点1820702166；离开载具后地形落脚、F05一次 |
| Bounce Left/1→Top/1，F06→Sticker Bottom/1 | 同历史o-left→o-upper-fly，以334394813/449786399两原方向蘑菇和578296993塌陷为锚；到原上台后再走真实口 | 两原方向弹射、中央平台Counting/承载、原上台ground；无跳过内部内容或近口诊断起点；F06一次 |
| Sticker Bottom/1→Right/1，F07→Flying Left/1 | 原蘑菇/塌陷/秘密墙路线，保留原贴纸与检查点来源；引用旧Ridge路径作导航，当前FW重新记录 | 本房完整入口到出口，秘密墙/奖励保持身份；若实际拾取需Collected/Commits/保存结果且不重复；F07一次 |
| Flying Left/1→Right/1，F09→Dandelion Left/1 | 旧Stage2-ForestRidgeFlyingPlan/CarrierPlanR10的原下层净空路线，按当前FW/真实载具位置反馈；不进入Lonely支线 | 真实登乘、风驱位移/再落脚、原机关来源与检查点；不绕F08；F09一次，原拾取身份不复制 |
| Dandelion Left/1→Top/1，F10→Rest Bottom/1→原Rest检查点 | 原六蒲公英接力与塌陷/墙攀输入；参考Stage2-ForestHubCaseBodies的dr-align/release/wall/land，须等待风散和占位恢复，不把允许F理解为随时能弹 | 原蒲公英Launched来源、InWind/LaunchEnabled时序、地形/平台落脚；F10一次；到Rest原检查点572031565并ground、低速稳定1秒，结束正式Stop |

九边有序矩阵保留F01/F02/F03/F04/F05/F06/F07/F09/F10，不计F08/F11及后段。Crossed回调记录实际From/To/Port/Ordinal、身体范围和物理时刻；跳过源房实际落脚、乱序、非预期边、死亡/恢复或会话变更即失败。每段完整路线与该段局部接缝分列。自动routePassed只指九边顺序和到Rest指定检查点，result始终parentCompleted=false；必须另审完整机关/拾取身份、镜头/依赖/清理后才能判M2.02。不得把相机新规J07、延迟缓存J06或标准槽J05/J08记完成。

## 证据、失败与清理

每次尝试唯一GUID目录：request（包含本次进入前fps/background及授权原文）、entry（隔离库绝对路径）、input-start、inputs.ndjson、frames.ndjson、crossings.ndjson、mechanisms.ndjson、actual-unlock、result含terminal、cleanup。输入变体源码另存，不覆盖旧轮。采样记录状态、有效/期望/owned/事件、资源、镜头/背景/音乐、加载/检查点、载具/贴纸；弹射与塌陷另订阅正式事件，后载入房间动态补订阅，不调用机关方法制造事件。

每次启动Ready最多300秒，Ready后等待输入最多300秒，每房分段180秒、单次连续路线1200秒。输入片段过期自动释放；死亡/恢复、内容错误、乱序立即保存失败并正式Stop，不拼接死亡前后路线，不自动重开；批次最多3次尝试或90分钟，先到即停止并汇报。低帧可能耗尽边界，不能靠调物理/能力或无限重试掩盖。

Finish先写结果，解除事件/设备路由、移除本次M2键盘，经EmberLevelTrialSession.Stop等待退出及authoring/storage清理完成。退出后从本次request独立文件恢复fps/background，再记录实际值及原场景脏状态、玩家/键盘数、LastError；逐项与request和本批起始现场对账，原3个progression设备保持。routePassed还须cleanup无错误、原场景和输入恢复才能作为有效证据。若中断/域重载导致数据缺失，保留未通过，不反推完全恢复。

## 编译、预检与运行授权

本轮三批源码均主动MCP请求编译。第一次编译GetInstanceID禁用错误2项已保留compile-r1-console.json，修订采用组件引用去重；输入/向量证据序列化不传Unity对象图。R2完成回调为UTC2026-10-31T16:17:01.9839517Z；之后新增机关/拾取记录及相邻入口常量的最后一批也显式请求编译。最终[新加载证明](evidence/forest-m2-02-preparation-20261101/compile-final-loaded.json)确认Editor MVID `46c3c6d4-7907-41e2-a01b-368138898b32`、新M2 API/最终相邻入口常量已加载，非编译/更新/失败；Runtime仍`58d1f6b2-b60b-4ef4-be30-f21df26c1bc3`，随后[Console](evidence/forest-m2-02-preparation-20261101/compile-final-console.json)错误/警告0。域重载后首次断连，按间隔至少30秒有界恢复，重试1—4失败，第5次成功，没有启动或重发Play。

官方guard=null后实际CreateTrialPreset成功，见[preset-created.json](evidence/forest-m2-02-preparation-20261101/preset-created.json)，新LevelId `windward-migration-269464960d2a4393ad00710d764c6a00`；原Single不改。资产经MCP刷新。随后运行保存的[编辑期预检源码](evidence/forest-m2-02-preparation-20261101/preflight.cs.txt)，[实际结果](evidence/forest-m2-02-preparation-20261101/entry-preflight.json)passed=true、issues=[]：原低点(-16.5,-6.34)、Profile/F、Adjacent=true、Ready1/health100、实际CreateEntry成功/释放、18房冻结内容依赖检查通过。无Play/真实接触/通行结果；准备完成可申请具体新批次授权。

准备完成后申请的具体新长测：上述九边、10房，从原低点F到真实训练牌取得W，再到Rest原检查点；覆盖完整内部路线、现有关机关、原拾取身份、当地Powers、镜头与唯一会话、停止清理。预计60—90分钟（含最多3次失败保留/输入修订、低帧与域重载开销，估计不确定），到90分钟或3次尝试即停。此范围用于补当前FW和正向连续主路证据；不重放旧108、M1整套、M3原25项，不构建/正式采用/迁移旧档。准备期间未生成授权记录或隔离试玩库。

## 逐文件回退与接续

本批新增验收驱动及meta需成对归档；原M1驱动和Routes保持字节不变。新增三份Trial/Config/Level及各meta只由此驱动使用，回退先核对引用后成组归档，保留原GUID与本批所有证据，不删旧房/场景/图/Profile。执行计划、阶段2主文档、共用缺口矩阵以本批before逐项撤回本批导航，保留M1 8/8、M2.01和J08-a—c/M4.04/M6.05。源码回退后主动MCP编译并确认加载/Console，不恢复Git HEAD。

本轮完成的是M2.02准备，M2.02仍待运行。下一编号仍M2.02；M2.03—M2.06未执行，M3暂缓、J04/J05未完成。最终全部旧关＋必要连接关＋完整试玩候选仍以M6.05为目标。

最终[保护对账](evidence/forest-m2-02-preparation-20261101/protection-final.json)：40,523原路径字节不变，原47缺失仍缺失，仅执行计划、阶段2主文档与本共用矩阵三份既有文档改变；76冻结文件、106字体全部匹配。新增驱动/meta、独立预设三资产/meta、文档/证据及清单另列[new-file-inventory.json](evidence/forest-m2-02-preparation-20261101/new-file-inventory.json)。原M1驱动和Routes、旧场景/图/Profile/Skill/存档均未改变。

最终[现场](evidence/forest-m2-02-preparation-20261101/live-state-final.json)仍为原B02Candidate干净，Play/Trial/清理/storageCleaning/编译/更新/脚本失败均false，M1/M2 idle，原图及18房无脏标记，本次M2键盘0，原3个progression设备保持；编辑场景内1个PlayerController不代表运行会话。[Console](evidence/forest-m2-02-preparation-20261101/console-final.json)错误/警告0。fps/background仍为本轮开始的60/true；R3首轮无法证明整批最初值精确恢复的限制保持。本轮未创建authorization.json或新隔离试玩库。
