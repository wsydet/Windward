# 三主题集中连接：运行观测与待处理接口

本文件区分观察器问题、真实通路结果和仍未通过的接口。只使用AllThemes20261030新候选；旧候选、原三关及原生退出异常记录保留。观察器输入修订不等于地形修订。

## 山顶Move with Cloud → Wall and Jump

接口候选：Right/1 ↔ Left/1，世界锚点(20,2.75)，两侧合法入口点(18,2.66)/(22,2.66)。初始矩阵采用原地图支持面盘点，真实通行仍须运行。

1. 首连接批次的前两项因玩家无位移超时，第三项中断；全部清理完成，原30选择保存在`interrupted-input-selection.json`。见[观察器中断](evidence/stage2-all-theme-migration-20261030/input-harness-interruption.json)。不得把这两次无输入当作地形失败。
2. R4复验确认虚拟键盘D=true、设备启用、玩家输入Horizontal=1，实际由X18移动至X19.4800034，随后未跨界。输入修订有效，但接口仍未通过。见[实际回执](evidence/stage2-all-theme-migration-20261030/editor-batch-fe6eb50ad0ef4e9885b45ce60ac3819b/Edge-Summit-00.json)。
3. R5只补充读取运行时接触、速度指令和场景列表。玩家没有被冻结、没有其他动作接管，水平速度指令约2.4，实际速度约0；相邻WallAndJump内容的Tiles产生法线X≈-1的启用接触，源MoveWithCloud的Tiles提供向上支撑。检查点在身体先触及其原触发区时已激活，所需第三内容被加载；当前小关和镜头仍为源关。见[完整接触证据](evidence/stage2-all-theme-migration-20261030/editor-batch-bf0f70630dd04be28dc40a4bb66b3c24/Edge-Summit-00.json)。
4. 同坐标的Edit扫掠（包括处理Tilemap变化和生成Composite几何）没有返回对应实体阻挡；该静态结果不能否定实际运行接触，也不能据此签收接口净空。见[宿主与内容扫掠](evidence/stage2-all-theme-migration-20261030/summit-first-seam-edit-casts.json)、[生成Composite后扫掠](evidence/stage2-all-theme-migration-20261030/summit-first-seam-generated-casts.json)。
5. R6使用真实物理接触法线补足观察器的普通跳输入判断，保留按键保持时长和合法落脚高度断言。只执行已有普通跳，不改玩家/障碍物位置、速度、图或Scheme，不改地形/碰撞参数，不禁用原危险区或检查点。该输入计划需重新实测；即使跳跃通行通过，也不计为步行无阻通过。

当前没有证据足以认定框架公共API缺陷；不修改PackageCache、模板快照或通用玩家实现。源平齐接缝的步行卡边仍单列，不将测试输入修订描述成接口几何微调。

R6实际增量：[首连接往返回执](evidence/stage2-all-theme-migration-20261030/editor-batch-ac4d7a8ce1aa4b77ae0bfccf5ea03c64/Edge-Summit-00.json)与同批cleanup通过。两次跨界、最多1玩家、镜头偏差0、同一run/player、BGM一次、无死亡/恢复，返回源入口支撑面；原失败保留。首次跨界使用普通跳（观测X20.152/Y4.88），返回观测X19.76/Y2.64。Wall检查点在到达前沿触发，因此返回后依法保留该检查点的邻居，实际内容2→3，期望集合完全相等，本项卸载数为0；不能写成已发生无必要内容卸载。其他连接仍须分别验收增卸载，停止时全部内容已释放。

## 竖向边界的完整身体越界候选

首轮30组连接为25通过/5失败，所有项均清理。Bounce↔Sticker、Dandelion↔Rest曾在起跳最高点附近短暂跨过边界又落回，导致4次切换；没有把这类反复计作准确往返。新AllThemes的32份描述显式启用竖向完整身体越界：上行要求身体底部越过固定边界，下行要求身体顶部越过边界，并保留原完整开口净空检查。只在Top/Bottom门户启用，水平及宽口规则保持。字段默认关闭，102份旧描述未启用；新建小关默认采用新规则。

[迁移回执](evidence/stage2-all-theme-migration-20261030/vertical-whole-body-migration.json)记录13内容/14端点及7组受影响连接；[预检R3](evidence/stage2-all-theme-migration-20261030/preflight-r3.json)的6宿主/64房间无错误。7组连接必须取得新运行回执，旧规则通过只能保留为历史。此变更没有移动边界、出生点、地形或玩家，也没有删除校验。R8复验中Bounce↔Sticker、Dandelion↔Rest均准确跨界2次并完成清理；其余结果以[当前矩阵](evidence/stage2-all-theme-migration-20261030/connection-status-current.md)和原始回执为准。

R8未通过的两项上行仍保留：Broken↔Teaching的输入在Y22.58就切为落脚，实际又落回下关；Near Top↔Very Close在原上平台下方回落，峰值中心Y72.03576、身体底部Y71.16076，低于原单向平台顶Y71.75。两项均实际跨过又返回，但未到达声明支撑面，不能计通过。下一修订仅延长原墙跳路线并推迟原挥旗时机，仍需运行验证。

R9教学段增量：[Broken↔Teaching实际回执](evidence/stage2-all-theme-migration-20261030/editor-batch-008149eb5295496cb75087c5baea21ef/Edge-Forest-01.json)及cleanup通过。延长原墙跳至中心Y25.4后再向上关落脚，准确往返两次；未改变原地形、边界或出生点。R8的2次短暂切换后回落失败继续保留。

## R9集中其余项目与R10待复验

批次`editor-batch-008149eb5295496cb75087c5baea21ef`的32项均结束并正常清理，24通过/8失败。三主题9挥旗状态和3准备取消全部通过。恢复组8/12通过；宽口中部双向及End→Wind上部通过，Wind→End上部失败。两云朵均未计通过。当前逐项状态分别见[非连接清单](evidence/stage2-all-theme-migration-20261030/check-status-current.md)和[连接矩阵](evidence/stage2-all-theme-migration-20261030/connection-status-current.md)。

R10只修订观察器真实输入或清理后返回，不改变玩家手感、原地形、危险区或检查点，也不弱化原断言：

- Near Top上行已到Very Close原平台，最高中心Y74.04；左向返回被原墙阻挡。R10曾把认可Scheme中下穿定义的`_defaultOpen=1`误读成槽位已启用，尝试S+Space；后续实际输入成为普通跳。重新核对确认该定义fileID `5929997171916976090`对应槽位`_enabled=0`。此前“已启用”的判断不准确，保持槽位关闭，不授予能力。
- Two Cloud最近危险区中心在上方实体平台下面，输入在X101—106来回未能接触；明确选择本关原地板危险区`671313029`，沿原右侧落下。
- Top没有自有危险区，输入停在相邻Very Close的X323高台。改沿原左侧坡面走向已在Very Close恢复用例实际触发过的地板危险区区域，保留Top检查点。
- 序章A原死亡带中心X7.125位于实体中岛下，改走原第一空隙X0.75。[缺口静态检查](evidence/stage2-all-theme-migration-20261030/death-gap-survey-r1.json)在该处仅有死亡带触发、没有实体支撑；仍须真实运行。
- 森林Between确实由原藤蔓`627678824`致死并恢复，但不满足补回地板危险区`1837064306`的来源要求。原藤蔓X258.5—261.5/Y115.75—123.25，原地板X250—281.5/Y112.75—113.75；改向原左支撑边外X254.5落下，继续严格核对指定致死来源。
- Wind→End上部测试在起跳前为朝向持续向左走，从X279.25走到X275后落下死亡，未跨界。改先原地起跳，再空中短按朝向并保持至真实生成风；完整开口、上部高度及一次跨界断言保持。反方向已有真实上部通过，非图标对齐证据。
- Move with Cloud已记录实际承载、风响应位移及ReturnCount/OriginEventCount各1，但观察器成功触发清理后又调用Aim读取释放的玩家而抛空引用；修正成功分支立即返回并重验，原失败不改为通过。
- Follow Cloud初跳从X142落到X149.485原台阶，未再跳上X151.5云朵；补真实受阻跳输入后复验。

以上修订在R9批次结束并确认编辑器空闲后才写入C#，已请求R10编译；本文此时不表示R10已编译或运行通过。原始失败与实际功能事件全部保留。静态扫掠只指导输入，不能替代物理通行/恢复验收。

R10编译已完成：Editor MVID `630d9318-b50c-4a65-afb7-e2f4055e7ee5`，Runtime `52c81726-ae84-4875-bad9-90027b19151e`未变，Console错误0，仅MCP WebSocket重连警告1条。[增量批次](evidence/stage2-all-theme-migration-20261030/editor-batch-e27961b1221747e1b14e075ccf14fe32/Death-Summit-TwoCloud.json)进行中；Two Cloud和Top修订恢复已通过并清理，山顶返回仍失败。下一步准备新的Very Close内容副本，沿用此前森林已采用的两格单向支撑接缝预留流程，保留旧内容、生成支撑身份及默认检查点，移动底口到达点至剩余原平台；实际制作、源核对和运行尚待该批次结束后执行。

该8项批次随后以6通过/2失败、8份清理结束：四恢复修订和两云朵均通过；山顶返回及Wind→End上部仍失败。恢复组由此曾达到12/12、云朵2/2。Very Close新接缝制作后，其默认/相关接口/恢复旧结果已明确转为待复验，不能据旧结果签收新副本。

R11/R12实际制作：旧AllThemes VeryClose场景GUID `8148e14cdd1384746beb03f42c6b0a29`保留；新ReturnSeamR2内容GUID `e558540615fd1c241a908e3b1035acb1`保留相同roomId。删除视觉Tilemap单元(-16,-11)、(-15,-11)，保留对应生成支撑身份但在副本停用，形成X292—294实际返回空隙；Bottom/0到达点(294,72.66)→(295,72.66)，锚点(293.5,70.5)及默认检查点不动。见[逐格映射](evidence/stage2-all-theme-migration-20261030/summit-return-seam-r2.json)。[源核对R3](evidence/stage2-all-theme-migration-20261030/all-theme-source-proof-r3.json)确认334地图/51,456格/75危险区/668源根，只有旧10格及新2格接缝差异，危险区与其余地图属性无差异；新预览位于ReturnSeamR2/Editor/RoomPreviews。

Wind→End R10上部失败实际在低处Y177.713、grounded=true跨界，不满足上部或空中断言。轨迹在起跳后有约0.6秒观察器更新间隔，短按朝向被保持过久；R11把准备转向放回原支撑面、起跳后直接挥旗。候选测试点X282.25被[预检R4](evidence/stage2-all-theme-migration-20261030/preflight-r4.json)拦截为实体重叠，未启动该位置Play；改用原已通过中部测试的X281，[预检R5](evidence/stage2-all-theme-migration-20261030/preflight-r5.json)的此点及山顶4点均无错误。保持实际开口、上部高程、身体净空及准确一次跨界断言。

R12已主动MCP请求并确认Editor MVID `a00e1663-3f18-4ea3-b99e-ef600ad079a4`加载、编译/导入结束，Console错误/警告均0，Runtime MVID未变。随后5项受影响复验启动返回空结果，原批次`editor-batch-c1252180d22c42c2a4dd40319ffd9801`及首请求已生成但尚无运行回执；已请用户核对目标Unity现场，不重复启动。当前阻塞与恢复入口见[记录](evidence/stage2-all-theme-migration-20261030/editor-block-current.json)。Windows/Player、最终字体磁盘/内存还原与最终保护签收尚未完成。

用户随后明确Windward恢复响应并要求核对原5项。最初MCP只注册框架实例，未向该实例执行项目操作；一次30秒有界重连后Windward重新注册，继而主线程恢复。查询确认原`c125`批次已自行接续到index2、R12 MVID仍加载，未重复Start。该5项最终3通过（Very默认点、Very↔Top、Very原危险区恢复）/2失败（Near↔Very上行、Wind→End上部），均正常清理。山顶上行X始终293.25，虚拟键盘D=false、输入Horizontal=0，同时出现短跳，尚不能据此判断新返回空隙实际通行失败。宽口上部峰值181.115未达到181.3挥旗输入门槛，仍未计通过。

R13仅修改项目观察器的临时输入路由。实际空闲InputSettings为`PointersAndKeyboardsRespectGameViewFocus`，background为`ResetAndDisableNonBackgroundDevices`，settings资产路径为空。依据当前Input System公开API，验收期间捕获并切换为`AllDeviceInputAlwaysGoesToGameView`，配合既有IgnoreFocus；Finish恢复原两项值，Snapshot新增editorInput字段。没有修改包、项目持久设置、玩家或通路，也没有降低高度/净空/恢复断言。主动MCP编译确认Editor `eb341bfc-a358-422b-90ed-104c4a74ddb2`、Runtime未变、Console无错误/警告；只重新提交失败的S7与Wind→End上部，批次`editor-batch-99d3b38aa4c9450eb2ce27c46ecafb47`，实际结果待原回执，不重复32默认或其他已通过项。

## R13—R16最终增量结果（2026-10-31接续）

R13的Near Top↔Very Close已通过：新返回空隙实际往返两次，最多1玩家、镜头偏差0、死亡/恢复0、BGM启动1次，最高Y74.29。检查点与跨界依赖使本项保持4个加载内容，卸载数为0；不把该项写成发生卸载。Very Close新副本的默认点、Very↔Top和原危险区恢复此前已在原5项批次通过并清理，原请求没有重复启动。

Wind→End上部在R14/R15分别于Y182.946457、181.653976跨界，低于上部阈值183.083328，仍保留为失败。原输入在正式试玩起点朝向准备时行走距离不固定，导致起跳位置不同。R16只修订真实输入：先朝左，再沿原支撑面闭环走到X279.8并站稳，普通跳前0.08秒按左，升到Y181.3后实际挥旗，检测生成风后向右跨界。未移动玩家、地形、边界或危险区；完整开口176.75—190.75、空中状态、上部高程、准确一次跨界及目标站稳断言保持。

R16主动MCP编译确认Editor MVID `72301632-f851-4a2e-ae77-216f34a665dc`、Runtime `52c81726-ae84-4875-bad9-90027b19151e`。第一次启动在正式Main/隔离存储就绪前55秒超时，没有路线帧，正常清理；随后确认空闲、相同程序集和Console无错误，没有重复编译，以相同代码只复验该失败用例。

最终[上部实际回执](evidence/stage2-all-theme-migration-20261030/editor-batch-17ceeb4a29ce431ea4f17283ae842590/Wide-WindToEnd-Upper.json)及同批cleanup通过：实际跨界中心(283.193268,183.45845)，身体Y182.58345—184.33345，处于完整开口内且离地；准确1次跨界，落到End原支撑面(285.696472,177.639954)。同一run/player、最多1玩家、镜头偏差0、死亡/恢复0、BGM一次；加载3/卸载1，终态实际内容与期望集合一致，挥旗实际生成1次。准备启动超时与历次高程失败全部保留。

本组最新92项均已运行通过并正常清理：32默认点、30连接往返、9挥旗状态、12恢复、4宽口高程、2云朵、3准备取消。30连接是已声明的30组，不能外推未接边、章节转换、全部内部路线或评级/X；山顶首接口步行卡边观察仍保留。字体导入后的内存核对确认两份字体0字符/0字形、1×1空图集、资源和子资源均不脏，临时输入路由、后台行为和帧率均已还原。
