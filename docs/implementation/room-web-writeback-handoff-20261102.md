> **2026-11-10 网页与Unity版本入口：** [地图/文件权威索引](../archive/historical-entries/implementation/map-inventory-20261110/README.md)。当前网页源码是docs/Tools/RoomTerrainLabMiaoda；RoomTerrainLab/Start-Lab.cmd已指向妙搭，旧Sites/8794说明为历史。Unity唯一当前采用源、原菜单Legacy、隔离FW资格分别核对，不重导出冻结rooms.json、不重放旧采用JSON或整房位移。

最新收束（2026-11-09）：[用户确认序章C通过及剩余事项](evidence/passability-20261107/closeout-20261109-user-prologue-c-pass.md)。C的P02已关闭；已保存退出Play。本轮结束，未改布局或框架。

更新（2026-11-09 三房实走）：[本轮复测结果](evidence/passability-20261107/three-room-retest-results-20261109.md)。Travel 新回程未覆盖，C长缺口与Flying上层最新尝试未通过；保留同一Play23暂停序章C原检查点，保存成功。无新增布局修改；JumpMushroom等待用户测试。

> 2026-11-09 最新：Jump底口右侧两块原生单向踏板已按用户选择删除（视觉+碰撞），保存重开通过；正式Start预检拒绝，运行双向回归待做。C按正确走法待复测；Flying/Travel关键阻挡与Mountain原版一致，接口差异另列。仅Jump源场景改动，网页未同步发布。见[本轮回执](evidence/passability-20261107/old-project-review-and-jump-removal-20261109.md)。Unity当前Edit，无暂停玩家。

> 2026-11-09 集中修复更新：山顶结局LevelId门禁已修复，Unity MCP实走原装出口→结局保存→最新完成槽位继续通过；126死亡/11收集保留。当前Play21暂停结局页，无玩家。P01–P04原因与可选方案见 [集中处理报告](evidence/passability-20261107/ending-levelid-fix-and-deferred-plans-20261109.md)。设计JSON/已确认布局/Graph未改，未发布。33房有测试记录不代表全通过。

> 2026-11-09 r229 最新测试：33/33来源房已有真实输入记录（不等于全通过）；声明图66方向65局部通过1失败；原山顶10房/9前向实走通过，仍属LegacyDiagnostic。P01–P05及辅助路径保留待集中修复，正式结局被LevelId门禁拒绝。原Play20暂停Top，健康100、126死亡/11贴纸，最新存档已核对。详见 [r229覆盖报告](evidence/passability-20261107/verification-continuation-20261109-r229.md)。未改设计JSON/已确认布局，未新增发布。

> 2026-11-09 用户最新排序：先完成其余关卡/连接方向及必要分支的测试覆盖，发现问题先记录；测试结束后集中处理并复测。Flying上层、序章C长缺口、Jump底口回落三项均暂存未通过，不再插入修补。测试覆盖完成≠全部通过；设计JSON/已确认布局与能力保护继续有效。详见 evidence/passability-20261107/deferred-issues-and-test-order-20261109.md。现场仍为r102原Play20暂停Jump阶梯，勿重复启动/导入旧档。
> 2026-11-09 最新接续 r102：Jump底口原因已查明：生成缺口X[17.5,18.75]正确；已确认原生阶梯两板覆盖缺口，源JSON/Unity一致、整房位移仅一次，属双向接口配置与既有布局整合冲突。保持布局/能力条件下未打通，未改产品代码/JSON/Scene/Room/Graph；回落实走仍失败，单列待处理。原Play20暂停Jump阶梯(17.984,15.39)，健康100、速度0，同Run118死亡/11贴纸已保存回读并导出，保护67文件指纹不变。Fly上层/C长缺口继续最后处理。详见 evidence/passability-20261107/jump-bottom-cause-review-20261109-r102.md 与 current-state.json。勿重复启动或导入旧档；未新发布。
> 2026-11-09 最新接续 r97：原Play20、同Run，新增森林8条+序章2条+山顶隔离FW候选9条反向接口实走健康落地通过（均为对应局部范围）。JumpMushroom Bottom/0→BrokenRoad Top/0回落被原生踏板支撑，本轮未通过、未改布局，单列待处理；Flying上层、序章C长缺口仍最后统一处理。当前暂停VeryClose右岸(342.96,92.64)，健康100、速度0，118死亡/11贴纸已保存回读/导出。67保护文件指纹不变；未新发布。详见 evidence/passability-20261107/verification-continuation-20261109-r97.md、reverse-connections-20261109-r97.json、current-state.json。勿重复启动/导入旧档。全项目未全验收。
> 2026-11-09 最新接续 r65：按用户要求暂缓 FlyingMantis 右岸→Top/3，最后统一处理；序章 C 内部长缺口仍未通过。新增 JumpMushroom 正式默认入口实走→MushroomForest Left/4、原蘑菇链→上层平台、Top/3↔StandOnMantis Bottom/3 实际往返通过。原 Play20 暂停 MushroomForest 上平台约(81.57,46.39)，健康100，同Run117死亡/11贴纸已保存回读并导出。未重复启动或导入旧档；设计JSON/67保护文件指纹不变。全项目未全验收，未新发布。详见 evidence/passability-20261107/verification-continuation-20261109-r65.md 与 current-state.json。
> 2026-11-09 最新接续 r43：原Play20暂停Crossroad Left6内(214.52,142.39)，健康100，同Run107死亡/11贴纸已保存回读。新增Flying默认→右岸检查点、C↔D接口往返、D上层完整往返、Crossroad Right3↔Platformless Left0及Left6↔Travel Right3局部往返通过。Flying右岸→Top3、C内部长缺口仍未通过；StandBottom3独立入口被Capture拒绝，只有Trial草稿、未生成Level/未启动，不绕过预检。设计JSON/已确认布局不改。详见 evidence/passability-20261107/verification-continuation-20261109-r43.md 与 current-state.json。勿重复Start或导入旧档。23/33仅实际输入覆盖，非全验收；未新发布。
## 2026-11-08 最新：预览显示修复通过，当前已回Edit

预览关闭后继续Play的地形丢失已修复并经Unity MCP编译、针对性回归；设计JSON和关卡布局不变。原Play15已结束，通关成果归档61死亡/六贴纸保留，当前无活动试玩。网页用户确认已恢复显示，本轮未重发版。全项目可通关性/联通性验收仍未完成。详见 [修复及进度报告](evidence/passability-20261107/terrain-preview-fix-and-status-20261108.md)。以下为历史记录，不能据旧条目假定仍暂停Top。

## 2026-11-08 验收范围澄清与进度快照

山顶隔离 FW 候选 10 房主线及 9 条前向连接通过；全项目可通关性与联通性尚未验收完成。FlyingMantis Top/3→LonelySticker Bottom/1、辅助分支/贴纸、必要反向接口、原 Legacy/正式路线及正式整章保存续玩仍需补验。本轮仅记录文档，不操作 Unity、不发布。最后已核验状态为 Play15 暂停 Top 原出口内、健康100、同 Run、累计死亡61、六枚贴纸。详见 [完整进度快照](evidence/passability-20261107/passability-connectivity-status-20261108.md)。以下保留历史记录，以本条和快照为最新范围说明。

## 2026-11-08 最新接续：山顶隔离 FW 主线 10 房 / 9 条前向连接通过

当前 Play 15 保持暂停于 Top 原出口内，健康 100；同一 Run，保存回读死亡 61、六枚贴纸。FollowCloud 和后五房已完成真实 FW/事件门禁通行；原 Legacy、正式路线、10 房来源资源指纹及连线保持。正式结局 Accepted=0（候选未绑定正式路线），辅助/反向路线和线上候选发布不在本次通过范围。详见 [验收汇总](evidence/passability-20261107/summit-main-route-validation-summary.md)、[逐关结果](evidence/passability-20261107/summit-fw-candidate-results.json) 和 [最终暂停状态](evidence/passability-20261107/summit-final-pause-and-save-verified.json)。旧记录按时间保留下方。

> 2026-11-08 山顶候选当前状态：十房隔离FW副本已保存，10原Room/Scene指纹未变，原Legacy无Profile且正式路线不变。前四房主线及前向接房通过；FollowCloud尚未通过，后五房未测。Play15暂停在FollowCloud原检查点(148,30.64)，接地健康100。正式Save/Read核实同RunId、54死亡（本候选新增14，均自然恢复）、6贴纸各一和实际FW/event；归档 earned-after-summit-four-room-validation-15.json，SHA 0cacb660a9197b3f6c9094f6bc710b5cd3fabd940b62b8ddcc1210eb06f5c9d6。Console0错误。本轮仅测试资产/文档，无项目C#或山顶场景修改，无正式采用或新发布。

> 2026-11-08 山顶范围已获用户明确批准：只创建隔离FW候选并逐关实测，保留原Legacy和正式路线。候选十房仅Profile字段不同，原场景/房框/端口不动，10状态9边Capture/Analyze通过。Play15原样恢复实际归档（Continue前byteIdentical=true），同RunId真实FW/event。MoveWithCloud、WallAndJump、FromWallToCloud、TwoCloud 主线及各自前向接房已实际通过；FollowCloud正在验证，后五房未验。原Legacy和正式章际转场未迁移/未验。详见evidence/passability-20261107/summit-fw-candidate-results.json。新候选不作为正式发布采用。

> 本轮后续记录：FlyingMantis 已复测下层岛、原风驱动载具离笼及停靠、真实登乘（HasRider/Support一致，健康100）。离载被右侧原蘑菇反向弹回后触险，Top/3→LonelySticker Bottom/1 仍未通过。新增7次实际死亡均自然恢复；正式 Save/Read 核实累计40、6贴纸各一、真实FW/event同RunId，归档SHA ad4d27d4bfc5c965a629622e03655894000b310fccdad6a4598f429b9ac52168。当前同一Play暂停于原检查点(141.5,94.39)，健康100、接地、Console0错误。场景未因本支路尝试修改。新增修复尚未再次同步发布妙搭。

> 2026-11-08 接续：MushroomForest Top/0 最终缩放1版已实际通过落脚、左缝回落、单向上穿、完整原图至 StandOnMantis Bottom/0 双向通行及长回落再返。实际FW/event、同一RunId、6贴纸、累计死亡33，Console无错误。现继续 FlyingMantis Top/3→LonelySticker Bottom/1 支路；上层首次尝试未通过，未新增死亡。山顶隔离候选等待既有选择回复。新修复尚未重新发布妙搭。

> 2026-11-08最新接续：Crossroad左花/高柱及方案A连接房往返通过；Falling原风→蘑菇→真实骑乘→离载/Right3返回通过，单向木板接缝已修复实测；贴纸9/下层花仍pending。累计死亡33、六贴纸、实获FW/event归档保持。MushroomForest Top0声明支撑缺失已补右侧薄板；渲染导致的新板错误缩放已纠正，最终世界宽2.5/左缝1.5保存重开，正在Play14增量复测，Play13不能计最终通过。山顶候选范围等待用户选择；新改动未发布妙搭。完整证据见 evidence/passability-20261107/progress.md。

> 2026-11-08接续：WindAboveMantis真实载具/蘑菇/风循环及EndOfForest主线出口落脚通过；章节转场未通过。六贴纸、实获FW/事件原样归档，deaths30。ForestHost两Safe区已保存重开修复，增量实测待续；剩余森林支线、山顶Profile采用与新妙搭发布仍未完成。详见 evidence/passability-20261107/progress.md。

## 2026-11-08 最新接续：PlatformlessJump已通行，进入WindAboveMantis

原Play接续测试后，PlatformlessJump入口、两花中央上弹、右侧塌落台、原右向/左向蘑菇、上层返回和Left/0→Crossroad Right/3已实际验证，五次失败死亡与自然恢复保留。Crossroad贴纸12已实际收集保存并正式Continue验证恢复后不重发；六贴纸4/5/8/11/1/12保持，存档累计死亡30。Crossroad中央高台、上层屋顶、Right/2→WindAboveMantis已通过；Left/2及左花独立补验、其余后续房间仍pending。

当前forest-start-10保持真实FW、forest.unlock.wall-tech.v1和原RunId，已进入WindAboveMantis，按原左支撑→风驱载具→蘑菇/蒲公英路线继续。正式Continue用于持久性及原检查点重试，不计作物理返程；本次Continue后的观察计数0不代表此前无死亡。当前状态见evidence/passability-20261107/current-state.json，详细逐关证据见room-results.json、progress.md、forest-start-10。休眠音频null-clip修复已MCP编译/回归；未改本批新房布局。线上仍为原批量基线，运行修复尚未发布。以下历史快照保留。

## 2026-11-08 最新接续：已修复休眠音频错误，恢复实际进度

本轮保持原暂停会话继续，补齐TravelWithMantis高入口往返、贴纸1收集保存及正式Continue后单次恢复；贴纸4/5/8/11/1、真实FW与解锁事件保持。Crossroad右下原木台路线以连续真实按键实测通过，后续上部及各未测房间仍pending，左侧低顶/蒲公英衔接失败单列。

发现并修复WindwardRoomResidency对无AudioClip音源读取timeSamples的运行错误，已主动MCP编译、域重载及临时场景回归验证。为载入代码修复才停止09并恢复10，非重复启动旧请求；原codec实际归档经正式保存/Continue恢复原RunId和全部产品进度，唯挑战时间正常推进，不能称Continue后编码字节一致。存档累计死亡25，09段历史恢复21，两者不混同。当前实际状态见evidence/passability-20261107/current-state.json，详细过程见progress.md和forest-start-10。线上仍为原批量基线，本轮修复尚未发布。以下保留历史快照。

## 2026-11-08 当前接续：Crossroad 分支验证

同一 forest-start-09 Play 持续测试，未重复启动。MushroomForest 左顶口双向穿行、危险接触死亡/恢复及正常避险路线已实测；独立 Top/0 声明到达点支撑仍单列。StandOnMantis、BounceOtherWay、StickerBehind、FlyingMantis、DandelionBounce、Rest 主路线已实测通过。Crossroad Bottom/3、Right/8 至 BetweenWallDandelion 往返、Left/6 至 Travel 低入口及 Left/5 高入口往返已通过。

BetweenWallDandelion 贴纸8、Travel 贴纸11已实际收集并正式 Save/Return/Continue 验证单次记录、单份背包和恢复后不再发放。Travel 高支线贴纸1已实际收集保存并返回，正式重载去重待补；左高台至右低口物理返程仍待补。Crossroad 上部支线尚未完成；左柱顶低顶/蒲公英处已实测风禁用与地面旗跳，但衔接失败如实保留，未改布局。后续未测房间保持 pending。

累计历史21次死亡恢复保留；正式 Continue 重建后的运行计数0不能表述为全轮零死亡。真实 FW、forest.unlock.wall-tech.v1 事件及唯一玩家保持，没有传送或写能力/事件。最新位置和暂停状态以 evidence/passability-20261107/current-state.json 为准，逐关证据见 room-results.json 与 progress.md。线上仍是原批量基线，本轮运行修补尚未重新导出发布。以下历史快照保留。

## 2026-11-08 MushroomForest阶段结果

## 2026-11-08 当前接续：Crossroad下层真实到达

继续原Play验证，未重复启动。继MushroomForest补验/尖刺修复复测、StandOnMantis、BounceOtherWay、StickerBehind、FlyingMantis主路线后，DandelionBounce主路线、四朵花受风禁用/风到期空位恢复、Top/4稳定进入Rest均通过。Rest主路线经过右墙墙跳/挥旗、两组木台及顶口补旗，Top/3稳定进入Crossroad。当前同一forest-start-09暂停于Crossroad(237.087,128.390)，ground=true、健康100、FW/真实解锁事件/唯一玩家保持，recoveries=16含此前失败和Mushroom尖刺复测。不得将全轮写为零死亡。

Crossroad关内和各分支继续待测；StickerBehind贴纸6、FlyingMantis Top/3、MushroomForest Top/0独立到达点支撑等附加项仍单列。逐关状态及失败/通过证据见 evidence/passability-20261107/room-results.json、progress.md、forest-start-09。临时测试节拍captureFramerate=60，稳定交接前恢复0，fixedDeltaTime/运动参数未改。线上仍是原批量基线，运行修补尚未重新导出发布。以下历史快照保留，当前状态以本节为准。


## 2026-11-08 当前实测接续：DandelionBounce入口

MushroomForest Top/0双向墙跳、长回落和隐藏墙补验通过；上层危险轮廓修复已保存重开、实际触碰死亡/恢复及正常避险路线复测通过。其独立Top/0声明到达点支撑仍待另核。StandOnMantis真实风驱登乘、右岸接续和Right/1通过；BounceOtherWay主路线/Top/0、StickerBehind两朵蘑菇/Right/1、FlyingMantis风驱登乘及载具底部蘑菇弹射/Right/0已实际通行，未改这些关卡的布局或运动参数。各关失败死亡如实保留，不写成整轮零死亡。StickerBehind贴纸6、FlyingMantis Top/3等支线仍待补，全部后续关卡未测项保持pending。

当前同一forest-start-09 Play暂停于DandelionBounce(182.969,95.890)，健康100、FW及真实forest.unlock.wall-tech.v1事件保持、唯一玩家；不要重复启动。Mushroom修复需停Play加载新场景时，已通过原编解码器原样转存真实进度，字节一致、原RunId保持，没有手工赋能/写事件或传送。最新逐关结果与原始证据见 evidence/passability-20261107/room-results.json、progress.md和forest-start-09。当前测试节拍captureFramerate=60，稳定交接前恢复原值0。线上仍为既有批量基线，尚未发布本轮运行修补。


上层高台、主路线Top/3→StandOnMantis稳定落脚及贴纸真实收集/保存/正式继续恢复通过；Top/0左分支、其余附加项和后续逐关未完成。本轮无场景/C#修改。当前原会话经保存继续恢复在MushroomForest右侧贴纸检查点[91,29.390]暂停，FW与解锁事件保持；禁止重复启动。见[最新验证记录](evidence/passability-20261107/progress.md)。

## 2026-11-07 主路线验证阶段结果

用户确认F单向踏板方案已写入BrokenRoad，共5块；完整入口→平台→贴纸→顶口主路线通过，贴纸实际收集/保存/正式继续后保持唯一。JumpMushroom真实蘑菇/中柱→解锁事件→Right/2跨MushroomForest通过，解锁前门挡和事件后FW已实测。附加项目与其余逐关未完成；当前暂停在MushroomForest入口，禁止重复启动。详见[当前验证进度](evidence/passability-20261107/progress.md)。本轮修补尚未线上发布。

## 2026-11-07 运行验证接续

MCP已恢复，FirstStep→BrokenRoad真实输入跨房成功，BrokenRoad到达点复核通过。已修复11贴纸点引用旧固定坐标目录的问题，独立目录保留身份与固定位置校验，BrokenRoad/JumpMushroom拾取Ready运行复测通过。BrokenRoad平台路线、JumpMushroom真实解锁及其余逐关仍未完成；详见[最新运行验证](evidence/passability-20261107/progress.md)。本轮修复尚未发布。下方为历史记录。

## 2026-11-07 可过关验证已启动

用户已授权真实能力/事件门禁下逐关输入试玩与问题修复复测。当前已建立33房记录；FirstStep正式入口发现并修复BrokenRoad Left/2到达点与原Composite阶梯重叠，x14→13.75，未改地形、机关、恢复点或整房位置。第二次正式启动请求后Unity MCP超时，按30秒间隔重连10次仍失败，已停止依赖MCP的操作。尚无实际输入通关证据；恢复后先查请求结果，禁止重复启动。最新状态见[可过关验证进度](evidence/passability-20261107/progress.md)及[逐房结果](evidence/passability-20261107/room-results.json)。下方回写/发布为上一阶段历史结论。

## 2026-11-07 集中写回及妙搭发布完成

森林07 r4、08/09双井和左井r2、后段r1→r2、山顶十关已保存并重开核对；整房位移一次。K按用户确认的**方案A**：22西置，保留FallingMantisApproach，四个完整框无重叠。森林蓝图19房21边、山顶10房9边，30对接缝及29份试关Config同步。

现有[Windward关卡工作台](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3)已发布，release `7705421769889467586` 返回 **finished**，实际提交 `61c190d20550ad28a43fcf5a90d45ef8e0105418`。网页快照 `unity-fbcc8fc1af7a91eedc8b`，32关加1个过渡房；18个JSON文件内容哈希与本地保存副本一致，线上33房加载、30条蓝图边、7房视图、过渡房/Top镜头报告与33房导出核对通过。原有可见范围、冻结rooms.json、草稿/缓存和备份保留；Unity主仓库未提交或推送。

Unity保存重开共37653格、353原生玩法组件身份/参数、33检查点恢复坐标及网页170388顶点核对通过。Play输入、完整路线、死亡恢复、跨房加载、隐藏墙实际触发、旗帜交互及结局过渡仍待统一运行验收，不报告实机通过。

[完整逐房回执与发布证据](evidence/batch-writeback-20261107/handoff.md) · [线上核对](evidence/batch-writeback-20261107/published-browser-check.json) · [最新接续](evidence/batch-writeback-20261107/progress.md)

凭据问题已查明并解决：复用现有windward-miaoda用户授权，通过Windows凭据管理器访问执行；两套profile均有效，无须用户重新授权。

以下保留此前各候选的历史过程；当前采用/暂缓/发布状态以上述回执为准。

## 森林接口 r2 已确认，留待新对话集中写回（2026-11-07）

森林 A–E 已确认并[冻结指纹](evidence/forest-red-ports-r2-20261107/approval.json)。采用顺序为各房既有基线、r1、r2、整房位移一次。21／22 的 42 × 14 格重叠及 22／16 过渡路线仍待定。网页从 Unity 已实际保存和核对的结果同步，暂缓组沿用已发布数据。[r2 总图与 K 待办](evidence/forest-red-ports-r2-20261107/handoff.md) · [新对话写回提示词](evidence/forest-interface-audit-20261107/batch-writeback-prompt.md)

## 森林 A–E 已出修正候选，待审（2026-11-07）

集中写回前以[批量进度](room-batch-adaptation-20261106.md)中的确认状态为准。A–E 的旧红圈已有[本地 r1 的真实逐层差量、端口映射及整图](evidence/forest-red-ports-r1-20261107/handoff.md)。待用户确认后叠加；K 的房框重叠单独保留。本轮未写回或发布。

## 森林 08／09 左井 r2 已确认，待集中写回（2026-11-07）

32 关来源清单的森林前段以 07 r4、08／09 双井实拼及左井 r2 的后续记录为准。森林 22 处静态复核已归档。集中写回前先看 A–E 的错位与封闭，以及 K 的房框重叠和过渡关关系。本次仅冻结本地候选与保存检查结果。[批量接续文档](room-batch-adaptation-20261106.md) · [接口复核与图示](evidence/forest-interface-audit-20261107/handoff.md) · [集中写回提示词](evidence/forest-interface-audit-20261107/batch-writeback-prompt.md)

## 山顶 r2 确认与 32 关总图（2026-11-07）

山顶 r2 已确认并冻结。32 关已按章内坐标拼成一张图，序章 4 关、森林 18 关、山顶 10 关。图中采用已保存的关卡画面及最新本地候选，包含飞行螳螂右口、岔路长段左口及墙与跳跃东侧的联动修改。山顶天空按静态取景展示，章节之间分区排列。森林部分标准房框与接口的待办继续保留。正式写回、发布及玩法验收仍按集中计划进行。

[全尺寸总图](evidence/adapted-world-atlas-20261107/world.png) · [逐关来源及坐标](evidence/adapted-world-atlas-20261107/sources.json) · [山顶 r2 确认清单](evidence/top-east-edge-r2-20261107/approval.json)

## 山顶 r2 · 结局出口补边

末关右侧岩台补齐至房框，天空按原像素密度续边。结局触发与峰顶旗位沿用 r1，已核对两版引用。仍按集中写回计划执行。[右缘与整关对照](evidence/top-east-edge-r2-20261107/handoff.md)

## 近在咫尺 r2 已确认，山顶 r1 待审（2026-11-07）

[近在咫尺 r2](evidence/very-close-east-ledge-r2-20261107/approval.json)冻结三格岩坎及坎后平地。山顶单屏承接七格西口，278 格主体碰撞与老图相对位置相同，峰顶启用插旗点与右侧结局触发分别登记。当前已做静态核对，集中写回时验证插旗交互和章节过渡。[整关、左口及旗位对照](evidence/top-old-summit-20261107/handoff.md)

## 近在咫尺 r2 · 右岸三格岩坎（本地待审）

右岸向上补三格主体和碰撞，一次跳上高台即可平走进山顶。已用同章节跳跃轨迹做静态净空核对。[局部对照与候选记录](evidence/very-close-east-ledge-r2-20261107/handoff.md)

## 接近山顶 r3 已确认，近在咫尺 r1 待审（2026-11-07）

[接近山顶 r3](evidence/near-top-east-wall-r3-20261107/approval.json)已冻结待集中写回。近在咫尺沿用四格直井、右侧两段板与左侧两格回落通道。原路线越过两处荆棘后落上右岸，候选在落地后用三级台阶与山顶七格侧口接平。底口已与冻结图比较，伤害盒、踏面与开口净空已做静态核对。[近在咫尺预览与写回记录](evidence/very-close-old-summit-20261107/handoff.md)

## 接近山顶 r3 · 右侧岩壁外沿补直（2026-11-07）

右侧凹槽补入六格山顶岩体和对应碰撞，旧接角收进黑色填充。右上直井、单向板和邻关接缝沿用 r2。r3 已保存本地，待审后集中写回。[局部与整关对照](evidence/near-top-east-wall-r3-20261107/handoff.md)

## 接近山顶 r2 · 右上出口改为四格直井（2026-11-07）

右上井道向右移三格，从末级岩台垂直对齐「近在咫尺」底口。两段单向板靠右，左侧两格连续可回落。已核对实心地形、危险区与单向板的几何关系，攀跳手感留待集中写回后试玩。当前为本地候选待审。[接口改前改后与整关预览](evidence/near-top-straight-r2-20261107/handoff.md)

## 乘云到另一侧 r1 已确认；接近山顶 r1 待审（2026-11-07）

[乘云到另一侧 r1](evidence/follow-cloud-to-other-side-old-summit-20261107/approval.json)冻结落地后的两级台阶。[接近山顶单屏与两处接口](evidence/near-top-old-summit-20261107/handoff.md)承接左侧七格入口，保留老攀登路线。右上由四格井口向上通往「近在咫尺」，原四块单向板分两段。两端现行八格触发的成对调整已记入候选，等待审图与集中写回。

## 跳向另一侧 r1 已确认；乘云到另一侧 r1 待审（2026-11-07）

[跳向另一侧确认清单](evidence/jump-to-other-side-old-summit-20261107/approval.json)已冻结左中进、右上出和原破碎平台。[乘云到另一侧单屏预览与两口实拼](evidence/follow-cloud-to-other-side-old-summit-20261107/handoff.md)沿用已确认岩台与跨关短板归属，原乘云至右岸着陆段保持相对坐标，落地后经两级一格台阶接「接近山顶」。两口七格净空已核对，集中写回后再试玩。

## 跟随云朵 r1 已确认；跳向另一侧 r1 待审（2026-11-07）

[跟随云朵 r1 冻结清单](evidence/follow-cloud-old-summit-20261107/approval.json)已纳入本地队列。[跳向另一侧整关与接口](evidence/jump-to-other-side-old-summit-20261107/handoff.md)沿用西口岩台，保留中央双格破碎平台、尖刺和短板相对位置。东口落地后同高延长两格，X=230、Y=46.75 与「乘云到另一侧」配对。原属邻关的一格单向板已登记集中采用归属。两口七格净空已做本地核对，Unity、网页与试玩留待统一采用。

## 两朵云 r1 已确认；跟随云朵 r1 待审（2026-11-07）

[两朵云冻结清单](evidence/two-cloud-old-summit-20261107/approval.json)纳入待集中写回。[跟随云朵整关及左右接口](evidence/follow-cloud-old-summit-20261107/handoff.md)沿用左侧平地，保留原乘云、蘑菇与两格破碎平台的位置关系；右崖第一落脚点之后接平，X=188 处与「跳向另一侧」共用 Y=39.75 的七格侧口。已核对本地碰撞、引用及左口像素。试玩与 Unity、网页采用留到集中写回。

## 从墙到云 r2 已确认；两朵云 r1 待审（2026-11-07）

[从墙到云 r2 确认清单](evidence/from-wall-to-cloud-flat-r2-20261107/approval.json)已冻结两侧整平与起跳板联动。[两朵云候选、两侧接缝与首跳轨迹](evidence/two-cloud-old-summit-20261107/handoff.md)沿用左板，历史普通跳样本换算后能落到首云，玩家盒靠近云边一侧余 0.68 格。右端沿原踏面接长六格，与跟随云朵成对保留七格净高。下一关承接 X=146、Y=29.75 的西口。当前只保存本地候选，集中采用后再试玩复核。

## 从墙到云 r2 · 两侧凹槽整平，待审（2026-11-07）

[整关与两侧局部](evidence/from-wall-to-cloud-flat-r2-20261107/handoff.md)。左侧接平至复活点，右侧低台与两格单向板连平。两口保留七格净空，复活脚底仍为 Y=1.75。右端起跳面低一格，至首云初始表面的高差为 1.5 格。墙与跳跃的原确认清单保留，本版另存西侧衔接差量；三个房间的联动候选待确认后集中采用。

## 墙与跳跃 r2 已确认，从墙到云待审（2026-11-07）

[墙与跳跃 r2](evidence/wall-and-jump-edge-r2-20261107/approval.json)已冻结，加入本地待采用队列。[从墙到云整关及两端对照](evidence/from-wall-to-cloud-old-summit-20261107/handoff.md)沿用该左口。候选恢复中心为 (63,2.625)，三点脚底均受 Y=1.75 平地支撑。右口与两朵云按山顶原图成对接到 X=104，留四格平地和七格净空，保留原乘云、接应平台与下一段起跳沿。本轮仅做本地候选和静态核对。

## 墙与跳跃 r2 边缘美术待审（2026-11-07）

[岩台下缘、右口踏面与整关对照](evidence/wall-and-jump-edge-r2-20261107/handoff.md)。已补接右下岩壁、台阶内角及后方两层山壁，把槽底矮石摆至中间踏面。与 r1 逐层核对的两关主体占格、碰撞和左口冻结切片一致。仅存本地候选，待审后进入集中采用队列。

## 随云移动已确认，墙与跳跃待审（2026-11-07）

[随云移动确认版本](evidence/move-with-cloud-old-summit-20261107/approval.json)已冻结。[墙与跳跃整关、跳跃路线与两侧接口](evidence/wall-and-jump-old-summit-20261107/handoff.md)沿用左口，右口由老总图 X=60 的平岩台过渡到标准房框 X=62 的七格露天口。中央路线、破碎平台及两处危险保持原位。右邻检查点下方的踏面随台阶降低，邻关审阅时核对恢复落脚。当前为本地候选，等待用户确认，最后统一写入 Unity 和网页。

## 下落的螳螂已确认，山顶入口随云移动待审（2026-11-07）

用户确认的[下落的螳螂本地候选](evidence/falling-mantis-old-forest-20261107/approval.json)已冻结。新候选[随云移动整关与右口对照](evidence/move-with-cloud-old-summit-20261107/handoff.md)保留山顶原图露天踏面，两房共边 X=20。拟定 7 格侧槽从 Y=1.75 起，主体碰撞、云、出生/检查点与坠落伤害均按旧位置。正式写回、运行验证及网页同步留到集中阶段。

## 螳螂同行已确认，下落的螳螂待审（2026-11-07）

按用户“可以，这关就这样，我们继续下一关”，将[两处接口和隐藏墙美术版本](evidence/travel-crossroad-mouth-art-20261107/approval.json)冻结为待集中写回。下一关[下落的螳螂整关与唯一右口](evidence/falling-mantis-old-forest-20261107/handoff.md)以老项目同坐标呈现。踏面保留，右口由四格增至七格，邻房差量独存。正式图插入的过渡房及标准框重叠记为采用前待决项。本轮仅本地归档。

## 螳螂同行与岔路接口美术（2026-11-07，本地候选待审）

[最新局部与隐藏墙双状态预览](evidence/travel-crossroad-mouth-art-20261107/handoff.md)。两处侧口重新衔接草沿与风化岩顶，隐藏墙遮挡和消隐分别匹配相邻主体轮廓。贴纸关闭时零像素外露；两房碰撞与机关图像沿用上一版，未运行试玩。

## 两处侧口放回森林原图（2026-11-07，本地候选待审）

[森林总图、原版对照与核对记录](evidence/travel-crossroad-forest-pair-20261107/handoff.md)。螳螂同行与岔路采用同一变换重新对齐原共边 X=203，两处净高均为 7 格。左下九格坠落伤害保留，岔路至休息处的四格底口与原确认记录一致。待本轮美术审阅，集中写回另行执行。

## 老项目 32 关整图与共边复核（2026-11-07）

按原世界坐标保存了[全部三章整图、邻接表和局部对照](evidence/mountain-world-seams-20261107/review.md)。螳螂同行左下九格为坠落伤害，右侧两个实物口接岔路长段。上一版七格侧口候选反投原图后存在一格横向差，暂缓采用。下一轮在整章上配对房框与槽位，长边单口居中开四格，再出本地候选。此次仅更新离线证据和进度。

## 螳螂同行与岔路长段采用 Unity 七格侧口候选（2026-11-07）

用户明确按 Unity 侧口规范做 7 格，两关成对修正。螳螂同行 r2 的四格同高检查与实际项目侧口不符，本次以岔路长段候选房框 Y=127.5 为基准，从两房实际端口经官方 Aperture 分别求出上口 Y=153.5–160.5、下口 Y=143.5–150.5，共享边 X=213。两侧更新实际地形、碰撞、到达位置以及触发区计划，右侧外围补24格保护墙。两关临时定义的四端几何检查及配对通过，双方锚点误差为0。两关候选待审阅，Unity/网页正式采用和实际双向试玩留到集中阶段。

[完整房框](evidence/travel-crossroad-seven-20261107/frames-and-slots.png) · [实物口对照](evidence/travel-crossroad-seven-20261107/paired-mouths.png) · [两房数据与核对](evidence/travel-crossroad-seven-20261107/handoff.md)。

## 当前接续：螳螂同行r2接口与右上角修整待审阅（2026-11-07）

按用户“出入口不适配并且右上角不好看”的反馈，右侧两口与岔路长段局部成对适配：上口y155—159，下口y145—149，均4格；上口半格台阶、下口三段半格短台阶，保留检查点原落脚区。边界两侧踏面/顶面一致，邻关批准候选未改。

右上隐藏墙扩展视觉覆盖原内部边缘与草边，正常显示轮廓连续，消隐后仍保留原内墙和贴纸；触发与对象身份不变。下口改高天花的悬空装饰残片已移除。接口局部碰撞随地形调整，其他玩法/机关/伤害不动。

[整关对照](evidence/travel-with-mantis-ports-r2-20261107/comparison.png) · [右上角前后](evidence/travel-with-mantis-ports-r2-20261107/upper-before-after.png) · [上口](evidence/travel-with-mantis-ports-r2-20261107/paired-upper.png) · [下口](evidence/travel-with-mantis-ports-r2-20261107/paired-lower.png) · [交接及待办](evidence/travel-with-mantis-ports-r2-20261107/handoff.md)。仅本地候选待确认，未写Unity/网页、未发布、未Play；正式接口契约与旧图映射待统一采用。

## 当前接续：森林尽头r3已确认，螳螂同行r1待审阅（2026-11-07）

用户确认森林尽头底部置空方案并要求继续；[批准记录](evidence/end-of-forest-open-bottom-r3-20261107/approval.json)已冻结，待最后批量采用。

新候选为森林尚未适配分支“螳螂同行”，参照Mountain原场景，368片主体/碰撞、40片荆棘、3个伤害对象、4个机关和2张贴纸保留。隐藏墙视觉与主体连续，荆棘在主体后，黑色内部和岩石分界保持。完整原素材取景44×27不改变正式42×48房框。

[原版/候选](evidence/travel-with-mantis-preview-20261107/comparison.png) · [隐藏区](evidence/travel-with-mantis-preview-20261107/secret-wall.png) · [接口与引用待办](evidence/travel-with-mantis-preview-20261107/handoff.md)。原右上3格、右下4格通道均未改；与岔路长段现有4格口高度/净空存在差异，已出局部接缝图待审阅，不宣称标准对接。74片原荆棘/装饰组装切片暂保留旧图。未写Unity/网页、未发布，最后统一采用。

## 当前接续：森林尽头r3底部置空（2026-11-07）

按用户要求撤销r2全部126格新增地基及对应碰撞，下方恢复原版悬空；原坠落伤害带、行为与身份保持。42×24候选房框、三处落脚区、旗帜、检查点及跳跃间距保持；右侧碰撞/出口调整沿用r2待审阅提案。没有新增地板。红框仅预览标示伤害，网页伤害登记缺项仍须批量接入。

[最新预览](evidence/end-of-forest-open-bottom-r3-20261107/single-screen-annotated.png) · [原版/候选](evidence/end-of-forest-open-bottom-r3-20261107/comparison.png) · [交接与检查](evidence/end-of-forest-open-bottom-r3-20261107/handoff.md)。只保存本地候选，未写Unity/网页、未发布。历史r2保留，最新版本为r3，待用户审阅。

## 当前接续：森林尽头r2单屏布局方案待审阅（2026-11-07）

用户指出r1不足以作为完整房间，并选择“整理成单屏关卡，先看布局方案”。r1仅完成素材/取景整理，未完成房框适配；本轮提出42×24房框[297,178.5,42,24]，左起跳台、中央木台、右高台前缘、两段跳跃间距、旗帜和检查点不移动。拟移除右高台背面超出框的两列10片无贴图碰撞，新增原伤害带以下的底部保护及两侧向下地基126片；拟收窄现有章节出口检测区为1×4。原通道和开放天空保持。

[单屏完整标注](evidence/end-of-forest-single-screen-r2-20261107/single-screen-annotated.png) · [原版/方案](evidence/end-of-forest-single-screen-r2-20261107/comparison.png) · [右侧变更局部](evidence/end-of-forest-single-screen-r2-20261107/right-ledge-check.png) · [精确参数和待办](evidence/end-of-forest-single-screen-r2-20261107/handoff.md)。362片候选碰撞均在框内、无重叠、新增地基不入原危险带。章节出口真实对象/组件及route已读取，参数调整仅提案；中央temp-flag身份映射仍待核对。仅本地方案待审阅，正式84×24框、Unity场景和网页未改，未Play/发布。

## 当前接续：螳螂上方的风r2已确认，森林尽头r1本地候选待审阅（2026-11-07）

用户确认螳螂上方的风r2，并要求后续接口补边同样接续边缘纹理、草皮和苔藓，避免纯黑截断与矩形描边；此持续美术约定已加入批量流程，不授权改变原口。[批准记录](evidence/wind-above-mantis-mouth-polish-r2-20261107/approval.json)已冻结。

下一关森林尽头以Mountain forest/1443000665原场景制作，保留原左侧接入地形、独立枝叶木台/终点旗、右高台、开放天空和下方坠落危险。原246片碰撞完整保持；88片枝叶覆盖、16片枯木独立视觉保持；左口草皮和原生顶边与上一关延续，去掉自动产生的裁切边描边。完整源取景48×29不表示改正式84×24房框。

[原版/候选](evidence/end-of-forest-preview-20261107/comparison.png) · [左侧接缝](evidence/end-of-forest-preview-20261107/paired-left-art.png) · [终点木台](evidence/end-of-forest-preview-20261107/finish-platform.png) · [数据和采用待办](evidence/end-of-forest-preview-20261107/handoff.md)。原终点旗触发/动画的正式身份映射尚待核对；Unity原坠落伤害存在但网页该房未登记，已记录原组件参数待批量接入。未宣称已接通终点逻辑。1385正式文件与47份批准候选/依赖哈希未变；未Play、未写Unity/网页、未发布。

## 当前接续：螳螂上方的风r2接口美术修整（2026-11-07）

按用户反馈修整接口纹理：左口上下沿、右侧地面共3片外侧黑色续接瓦片换为原生顶边/底边，补6片独立草皮、苔藓和灰绿悬垂碎片，使边缘延伸到画面外，不加竖描边。原开口、主体几何、碰撞、机关、伤害、平台与端口数据全部不变。

[左口前后](evidence/wind-above-mantis-mouth-polish-r2-20261107/left-before-after.png) · [右侧前后](evidence/wind-above-mantis-mouth-polish-r2-20261107/right-before-after.png) · [原版/最新候选](evidence/wind-above-mantis-mouth-polish-r2-20261107/comparison.png) · [数据与检查](evidence/wind-above-mantis-mouth-polish-r2-20261107/handoff.md)。r2仅本地候选待审阅，r1保留；未写Unity/网页、未发布，最后统一采用。

## 当前接续：无平台跳跃r3已确认，螳螂上方的风r1本地候选待审阅（2026-11-07）

用户确认无平台跳跃r3，并要求下一关继续保留老项目原出入口和玩法路线。[批准哈希](evidence/platformless-jump-two-left-ports-r3-20261107/approval.json)已归档；最新阶段只保存本地，最后统一采用。

螳螂上方的风以Mountain forest/1490415776原场景制作，先从原380片碰撞核对左侧4格通道、右侧14格连续开放区域及右上3格缺口，全部按原几何保留，无新增顶/底口或入口台阶。原吹风机关、两朵蒲公英、向上蘑菇、两个检查点与8处危险的相对位置保持；荆棘在主体后；森林/岩石交界66片使用新图库手动变体保留原纹理。

[原版/候选对照](evidence/wind-above-mantis-preview-20261107/comparison.png) · [左口局部](evidence/wind-above-mantis-preview-20261107/left-opening.png) · [右上开放空间](evidence/wind-above-mantis-preview-20261107/right-opening.png) · [数据、边界盘点与待办](evidence/wind-above-mantis-preview-20261107/handoff.md)。450片实体/碰撞对应，另2片原无碰撞黑色视觉片保留；1385正式文件及36份批准候选/依赖哈希未变。42×24为美术取景，未压缩正式两屏房框。现行图与原口差异另列待办，不强改原口。未Play、未写Unity/网页、未发布。

## 当前接续：无平台跳跃r3恢复左侧上下两个原通道（2026-11-07）

用户指出左侧原本有两个出入口。核对Mountain原碰撞确认：左上口4格（原y159.75—163.75）、左下口6格（原y146.75—152.75）。r2漏记上口，新增外侧续接列误挡住上口；本轮撤销该处4格新增主体/碰撞，两个原通道均保留，顶部仍封闭。此前“r2全部原口已恢复”的结论已纠正，后续必须按真实边界逐段检查，不以现行连接登记代替原口盘点。

[两口局部对照](evidence/platformless-jump-two-left-ports-r3-20261107/ports-comparison.png) · [整关对照](evidence/platformless-jump-two-left-ports-r3-20261107/comparison.png) · [数据与核对](evidence/platformless-jump-two-left-ports-r3-20261107/handoff.md)。原330片碰撞保留，总408片主体/碰撞一致，上下口均检查净空。只保存本地候选，未写Unity/网页、未发布。

## 当前接续：无平台跳跃r2保留原出入口（2026-11-07）

用户要求“不改原来的出入口”。已撤回r1左口四格化/短台阶和新增顶口；恢复Mountain原左口位置、6格净高和原封闭岩顶，只保留新瓦片美术与图层调整。原330片碰撞逐片保持，含外部续接共412片主体/碰撞。机关、原单向平台与危险范围保持。

[原版/候选](evidence/platformless-jump-original-ports-r2-20261107/comparison.png) · [数据与接续](evidence/platformless-jump-original-ports-r2-20261107/handoff.md)。r1接口提案作废；现行图与老项目门口的差异记录待解决，不为拼接改原路线，不宣称接口已配对。仅本地候选待审阅，未写Unity/网页、未发布。

## 当前接续：墙间蒲公英r3已确认，无平台跳跃r1候选待审阅（2026-11-07）

用户已确认墙间蒲公英r3整关，候选与机关/伤害计划的精确哈希见[批准记录](evidence/between-wall-dandelion-bottom-r3-20261107/approval.json)，标记已确认／待批量写回。

下一关无平台跳跃以Mountain原场景forest/1778836078制作42×24本地候选，保留两朵蒲公英、两组破碎平台、两只横向蘑菇、检查点及四处危险的原相对布局。左口与岔路长段Right/5中心(255,157)成对接上，右侧31片森林/岩石纹理用新图库手动变体保留，荆棘放主体后。顶部原为封闭洞顶，现有图登记Top/2→螳螂上方的风Bottom/2；本轮四格开口只是局部提案，须随下一关配对确认，未声称原版就有开口或已经验证到达路线。

[原版/候选对照](evidence/platformless-jump-preview-20261107/comparison.png) · [左口接缝](evidence/platformless-jump-preview-20261107/paired-seam.png) · [顶部差异](evidence/platformless-jump-preview-20261107/top-mouth-comparison.png) · [数据、检查和待办](evidence/platformless-jump-preview-20261107/handoff.md)。411片主体/碰撞一致、无重叠；新增碰撞不侵入原伤害范围。1385正式文件及27份批准候选/依赖哈希不变。未Play、未写Unity/网页、未发布，按批量队列继续逐关确认。

## 当前接续：墙间蒲公英r3填满左下空洞（2026-11-07）

用户截图明确指出r2左下主体下方不能留空。r3将该区域填满并去掉中间横向底边：新增13格实体与对应碰撞，修整8片旧底边/侧边，黑色主体连续延伸到预览下边界。新增范围止于x263，与从x263开始的原坠落伤害带不重叠；其余路线、机关、平台和接口保持。r2“只延伸一行／碰撞不变”不再代表这块区域的最新处理。

[局部前后](evidence/between-wall-dandelion-bottom-r3-20261107/left-bottom-before-after.png) · [原版/最新候选](evidence/between-wall-dandelion-bottom-r3-20261107/comparison.png) · [数据和检查](evidence/between-wall-dandelion-bottom-r3-20261107/handoff.md)。648片主体与碰撞对应、无重叠，正式文件和已批准候选未改。仅本地候选待审阅，未写Unity/网页、未发布、未Play；r1/r2保留。

## 当前接续：墙间蒲公英r2补齐底部一行（2026-11-07）

按用户“下面空的一行补齐”，将下边缘11片主体以原像素向下延伸一格，填补预览底部断开处；此行为原坠落伤害带内的视觉延伸，无新碰撞，不封住原坠落通道。机关、伤害范围、原碰撞、出入口及已确认邻关全部不变。r1保留，r2另存，仍为候选待审阅。

[底部前后对照](evidence/between-wall-dandelion-bottom-r2-20261107/bottom-before-after.png) · [原版/最新候选](evidence/between-wall-dandelion-bottom-r2-20261107/comparison.png) · [数据与检查](evidence/between-wall-dandelion-bottom-r2-20261107/handoff.md)。临时文档和批量队列已更新，仅本地保存，未写Unity/网页、未发布、未Play。

## 当前接续：岔路长段r2已确认，墙间蒲公英r1本地候选待审阅（2026-11-07）

用户已确认岔路长段r2，精确文件哈希已归档到[批准记录](evidence/crossroad-mouth-polish-20261107/approval.json)，状态为已确认／待批量写回；此前r2“待审阅”条目作为历史保留。

下一关墙间蒲公英以Mountain原场景制作：四朵蒲公英、横向蘑菇、塌落平台、贴纸、检查点与原攀升/坠落路线保持，原荆棘放主体后方。左口中心(255,133)、4格实物口，与岔路长段Right/8成对预览；本关边缘三列短台阶接回原地面，没有改动已确认邻关。保留42×48框，避免截掉镜头下方坠落危险；主图展示原玩法区域，完整框另附。

[原版/候选对照](evidence/between-wall-dandelion-preview-20261107/comparison.png) · [左口局部](evidence/between-wall-dandelion-preview-20261107/left-mouth-comparison.png) · [两关接缝](evidence/between-wall-dandelion-preview-20261107/paired-seam.png) · [数据、检查和待办](evidence/between-wall-dandelion-preview-20261107/handoff.md)。635片主体/碰撞相同、无重叠，原4个伤害Collider范围和身份已记录；1385正式文件及17份已确认候选哈希未变。16处29形外变化保留精确手动图，荆棘/平台/部分枯木的旧图精确映射与正式侧槽契约更新留待集中采用前完成。未Play、未写Unity/网页、未发布，继续按[批量队列](room-batch-adaptation-20261106.md)逐关确认。

## 当前接续：岔路长段r2出入口美术修整候选待审阅（2026-11-07）

用户要求修改过的口边地块更自然。本轮复用原森林边角/风化变体，给半格台阶按原生像素UV做收口，草皮按转角连接，零散草丛疏密变化，洞顶补少量灰绿悬垂苔藓，画面外延伸不加竖描边。未生成新贴图。入口位置、4格物理口、踏面、碰撞、平台、机关、背景与已确认底口保持。

[六口修整前后](evidence/crossroad-mouth-polish-20261107/mouths-before-after.png) · [整段对照](evidence/crossroad-mouth-polish-20261107/comparison.png) · [候选数据与保护检查](evidence/crossroad-mouth-polish-20261107/handoff.md)。原生像素覆盖与碰撞一致，碰撞/平台/原Sprite/端口数据逐项不变；1385正式文件及已批准候选哈希未变。未Play、未写Unity/网页、未发布。当前r2待审阅，继承r1的邻关配对、侧槽声明和剩余原图映射待办。按[批量队列](room-batch-adaptation-20261106.md)继续。

## 当前接续：休息处r2已确认，岔路长段r1本地候选待审阅

用户已确认休息处r2及岔路长段底口局部，确切文件哈希见[休息处批准回执](evidence/rest-top-exit-r2-20261106/approval.json)，状态为已确认／待批量写回。

下一关岔路长段以Mountain原版forest/1658144489制作，保持原60格纵向路线并使用42×72三屏房框；两颗蒲公英、两组破碎平台、贴纸/检查点/隐藏空间及公共树干保留。主体和背景换新规则，98片明亮苔藓保留独立覆盖；原36片Ground木头分离为装饰。已确认底口45片数据未变，六个侧口按登记槽中心做4格实物口及边缘3列局部台阶；各邻关仍待成对适配。当前代码侧槽仍为7格声明，集中采用前须与4格物理口契约同步，已明确列待办，不冒充正式接口已通过。

[原版/候选整段](evidence/crossroad-preview-20261106/comparison.png) · [六口局部对照](evidence/crossroad-preview-20261106/side-ports-comparison.png) · [完整接续、数据与剩余问题](evidence/crossroad-preview-20261106/handoff.md)。1302主体/碰撞一致、24处落脚身体净空静态检查通过；1385正式文件及已批准候选哈希未变。未Play、未写Unity/网页、未发布。按[批量队列](room-batch-adaptation-20261106.md)继续逐关审阅。

## 当前接续：休息处 r2 上方出口已修正为第4槽4格口，候选待审阅

用户明确要求按出口位置核对图修改。本轮已在本地实际重做休息处Top/3地形和碰撞，中心(242,127.5)，口宽4格（x240—244），补旧口顶部，保留原平台并新增2格单向踏板。岔路长段Bottom/3只制作同位置底口局部候选，含2格平台与2格回落缝；其他布局尚未适配。蒲公英已确认左侧、休息处底口、树干/隐藏墙/原机关保持。历史r1未覆盖。

[原版/候选整图](evidence/rest-top-exit-r2-20261106/comparison.png) · [出口前后局部](evidence/rest-top-exit-r2-20261106/top-comparison.png) · [本轮数据、依赖和检查](evidence/rest-top-exit-r2-20261106/handoff.md)。529主体/碰撞对应、11处静态净空、1385份正式文件保护检查通过；未Play、未写Unity/网页、未发布。具体r2效果仍待用户审阅，按[批量队列](room-batch-adaptation-20261106.md)归档。上轮“尚未改几何”的纠偏记录已由本轮候选更新，作为历史保留。

> **休息处出口位置纠偏（2026-11-06）**：用户指出出口不对。复核上方旧实体口中心x237、宽6格，与已登记Top/3中心x242、目标4格口不一致；底口配对一致。r1标记待修正，不能作为整关接口完成版本。见[出口位置复核](evidence/rest-preview-20261106/exit-position-audit.md)。未修改候选几何、Unity或网页。

## 当前接续：左侧绿色接口已确认，休息处 r1 与蒲公英顶口候选待审阅（2026-11-06）

用户已确认蒲公英接力左侧 r2，已将确切数据哈希写入[批准回执](evidence/dandelionbounce-left-seam-preview-20261106/approval.json)，状态为已确认／待批量写回；此次没有改动该版本。

休息处从 Mountain 原场景制作本地候选，保留中央树干、旗帜、检查点、右侧隐藏空间和原上行路线。目标房框[213,103.5,42,24]，Bottom/0与蒲公英接力Top/4对齐(218,103.5)，4格实物口；候选右侧2格平台＋左侧2格回落通道，绿色侧壁衔接。原Ground的16片枯木装饰分离，无新增碰撞。休息处自己的顶口仍待Crossroad配对，不提前改原6格上行通道。

[原版/候选完整对照](evidence/rest-preview-20261106/comparison.png) · [接缝局部对照](evidence/rest-preview-20261106/seam-comparison.png) · [候选数据、检查与后续待办](evidence/rest-preview-20261106/handoff.md)。531个主体/碰撞矩形一致，7处静态身体净空检查通过，1385份正式文件保护哈希未变；尚未Play。树干及复合装饰保留原像素，剩余旧细节引用已列清单，集中采用前补新图集映射。本轮只保存本地候选与文档，未写Unity/网页、未发布；按[批量队列](room-batch-adaptation-20261106.md)继续逐关确认。

## 历史接续：蒲公英接力左侧绿色接口 r2 候选待确认（2026-11-06）

已按用户要求制作与飞行螳螂右口成对的本地候选：抬高挡口上沿，接缝净空 y97—101 共4格；原落脚面通过新增0.5格、1格短台阶接到蒲公英接力原地面，踏面使用现有绿色草边/苔藓。接口下方外圈窄缝补黑色主体及碰撞，保留两关机关与原路线。右上出口明确等待下一关休息处，不改Rest。

[局部前后对照](evidence/dandelionbounce-left-seam-preview-20261106/comparison.png) · [完整修改清单与静态检查边界](evidence/dandelionbounce-left-seam-preview-20261106/handoff.md)。两房主体/碰撞、4格净空、9处声明身体落脚检查通过，1385份保护文件未变；未Play、未写Unity或网页、未发布。当前仍为候选待确认，确认后按[批量队列](room-batch-adaptation-20261106.md)归档成对依赖，最后集中写回。

## 历史接续：蒲公英接力 r1 本地候选待审阅（2026-11-06）

按逐关确认、集中写回方式，从 Mountain 原始 `forest/1547666139` 制作下一关；6颗蒲公英、1个破碎平台、原隐藏墙和关内路线保持，主体/两层背景换新图集，荆棘后置，补齐外围黑色延伸。候选提案原坐标统一(+11,+9.25)，目标框[181,79.5,42,24]，仅在本地数据中。两处接缝尚未完成：FlyingMantis右口旧实体及1.5格高差待局部配对，顶部待Rest适配；不宣称已连通。

[原版/候选对照](evidence/dandelionbounce-preview-20261106/comparison.png) · [候选整关](evidence/dandelionbounce-preview-20261106/candidate-room.png) · [隐藏墙消隐后查看](evidence/dandelionbounce-preview-20261106/hidden-wall-revealed.png) · [接缝待办与完整记录](evidence/dandelionbounce-preview-20261106/handoff.md)。本轮未改正式Unity/网页、未Play、未发布；候选待用户确认，不是已确认待写回。批量队列见[集中采用记录](room-batch-adaptation-20261106.md)。

## 当前工作方式：逐关确认，本地归档，最后集中写回（2026-11-06）

用户要求剩余关卡逐关制作和确认，确认后先保存本地候选、预览及完整修改清单；全部确认后集中写入 Unity 并同步发布网页。后续单关“确认”只进入待写回队列，不再逐关保存发布。已完成的孤独的贴纸及其网页基准保持不变，本批队列目前为空。执行细节、接口依赖、版本确认和写回回执统一记录在 [批量适配接续文档](room-batch-adaptation-20261106.md)。

## 已完成：孤独的贴纸已写入 Unity、发布网页并完成回读（2026-11-06）

本轮正式保存已完成，请勿重提保存请求。LonelySticker 342 格主体/碰撞、4 格原生单向平台保存重开核对通过；两侧 4 格实物底口按五槽对称，各保留 2 格平台与 2 格回落缝。左口 Bottom/1 与 FlyingMantis Top/3 对齐于 (168,103.5)，邻关补齐 22 格顶边及碰撞；右口按用户确认仅保留实物口，等待邻关适配，不登记新连接。贴纸、检查点、平台及既有机关身份/行为保留，Graph 连接拓扑不变。

网页采用副本 `unity-2592b35695d2759a09b4`（13 关），妙搭提交 `9243acf03f045a9932927ba66c702184d1641e47`，发布 `7705023085946686701` 已 finished。线上两关显示及实际导出核对通过，Unity 引用、机关身份/行为、房框/接口一致，无待执行机关创建/移动。冻结 rooms.json 未改，旧资源未删除，Unity 主仓库未提交或推送。本轮未进行 Play/真实通关验收。

[本轮完整接续与待办](evidence/lonelysticker-adopt-final-20261106/handoff.md) · [保存后整关图](evidence/lonelysticker-adopt-final-20261106/saved-room.png) · [线上显示](evidence/lonelysticker-adopt-final-20261106/published-lonely.png) · [发布导出核对](evidence/lonelysticker-adopt-final-20261106/published-check.json)。下方各阶段“待确认/未写入”均为历史状态，以本条为准。未进入房间时导出顶层冗余 frame 可能保留源值的既有问题已记入本轮接续；实际 patch.worldFrame 与显示正确，两关进入后导出核对通过。

## 历史接续：孤独的贴纸最终版已获采用授权，Unity独立预检进行中（2026-11-06）

用户批准外围342格主体/碰撞、两侧4格口与平台及整关(-4,+2.125)校准。右口明确仅保留实物开口，邻关适配时再连接；本次不新增Graph连接。左口与FlyingMantis Top/3配对。已备份24个正式文件、读取真实场景与资源。独立预检请求返回空结果，已询问编辑器处理状态，先查原请求回执，不重复执行；尚未保存正式场景或同步发布。详见 [本轮接续](evidence/lonelysticker-adopt-final-20261106/handoff.md)。

## 当前接续：孤独的贴纸补全外围、底口按五槽对称（2026-11-06，候选）

用户指出缺少外围主体和两个底口不对称，已修正：房框[155,103.5,42,24]的五槽中心160/168/176/184/192，选择第2/第4槽（Bottom/1、Bottom/3），开口166—170和182—186，各4格。右口及原2格平台相对上版左移3格，两口均保持2格支撑＋2格回落缝。新增88格缺失外围主体及对应碰撞，左/右/顶1格、底2格，两个口留空；主体/碰撞342格，平台4格。

[五槽参考图](evidence/lonelysticker-border-slots-preview-20261106/five-slot-reference.png) · [前后对照](evidence/lonelysticker-border-slots-preview-20261106/border-slot-comparison.png) · [无标注整关图](evidence/lonelysticker-border-slots-preview-20261106/candidate-room.png) · [本版接续](evidence/lonelysticker-border-slots-preview-20261106/handoff.md)。静态边界、4格口、对称中心、2格下行缝与对象保护检查通过，156处重选均由已有29形覆盖。未写Unity/网页、未发布或Play，21正式文件哈希不变。右口已对本关槽，但正式登记/对应邻关配对仍待完成；整关(-4,+2.125)摆放变换仍待用户确认。后续应以本候选取代旧right-exit版本，旧证据保留。

## 当前接续：孤独的贴纸右下原通路补足4格，仍待确认（2026-11-06）

用户指出右出口也要4格；上一版候选右下口确实只有3格。已在独立新版候选中向左扩1格，移除2格主体及匹配碰撞，原两格单向平台同向移1格，形成左2格平台＋右2格回落缝，草边同步收口。右侧高台、中央贴纸柱和左下配对方案保持上一版候选；主体/碰撞254格、平台4格。未写Unity/网页、未发布，原版候选完整保留。

[右出口局部对照](evidence/lonelysticker-right-exit-preview-20261106/right-exit-comparison.png) · [更新整关图](evidence/lonelysticker-right-exit-preview-20261106/candidate-room.png) · [完整接续](evidence/lonelysticker-right-exit-preview-20261106/handoff.md)。静态4格开口/2格回落缝和范围保护核对通过；右口没有正式端口/邻关配对，且其中心尚未对齐标准Bottom槽，不能宣称整关接口完成。上版整关(-4,+2.125)校准也仍待确认；此次纠正不等于批准写入。21正式保护文件哈希不变。

## 当前接续：孤独的贴纸底口成对适配候选待确认（2026-11-06）

用户批准写入后的预检发现：上一版原4格桥会恢复堵住回落口、现房框裁右墙且与飞行螳螂重叠2.5格；用户已改为**先看底口与邻关配对预览**。本轮未写Unity/网页、未发布。已核对原贴纸目录/动画身份和单向Effector，备份正式文件。

[整关对照](evidence/lonelysticker-seam-preview-20261106/room-comparison.png) · [两关摆放对照](evidence/lonelysticker-seam-preview-20261106/paired-overview.png) · [底口碰撞对照](evidence/lonelysticker-seam-preview-20261106/seam-collision-comparison.png) · [完整接续](evidence/lonelysticker-seam-preview-20261106/handoff.md)。候选：FlyingMantis原内容不动，共边外圈只补22格；LonelySticker整体(-4,+2.125)校准，中央柱/贴纸/检查点相对关系不变但绝对坐标改变，再在底口回填8/开8，保留右2格原生平台和左2格回落缝，移除错层重复支撑。两口按现有v7四格开口配对于(168,103.5)。**这项整关变换是新提案，尚未获写入授权。**

候选静态主体/碰撞、核心相对关系、旧对象保护检查通过；Unity MCP仅在内存克隆Room上核对接口相等/无框重叠/配置错误，没有保存。21正式文件哈希不变；未Play/真实通行验收、未改C#/asmdef。待用户确认本次成对方案后才继续独立候选校验、保存重开与同步发布。前一版prepared-placements只是初稿，不能直接写入。

## 当前接续：孤独的贴纸 Mountain 原版适配预览待确认（2026-11-06）

已直接从Mountain原始 `forest/521500712` 制作原版/新瓦片对照，未以移动后的关卡为原版。256格实体及原碰撞、6格单向平台、贴纸 `forest-sticker-7` 与原检查点位置保持。主体使用森林29形和黑填充/画外延伸；中央柱32格苔藓拆成主体上、玩家下的独立覆盖，原叶纹逐像素保留；518格背景按枝叶29形整理。1处mask159背景复用手动特殊片，38格花粒/藤蔓与6格平台保留原素材，没有强套。

[原版/候选对照](evidence/lonelysticker-preview-20261106/comparison.png) · [候选单图](evidence/lonelysticker-preview-20261106/candidate.png) · [来源、接口待办与完整接续](evidence/lonelysticker-preview-20261106/handoff.md)。本关没有荆棘/蘑菇/螳螂，不新增机关；原隐藏墙为空，不擅自补墙遮贴纸。取景 `[150,94.75,42,24]` 是原坐标审阅框，不是已采用的房框；确认后再明确正式Scene坐标及Bottom/1邻关映射。静态几何/像素/保护检查通过，未运行通关验收，未写Unity/网页、未Play、未发布。

## 当前接续：网页布局与加载修复已发布，线上核对完成（2026-11-06）

用户确认第三版发布，并反馈本人浏览器也停在读取Unity副本。先发布布局 `3c6580e`（release 7704993760812338469），随后在同一任务内修复只读数据加载：原约20MB脚本中的目录JSON及12.3MB Unity副本改为构建时无损gzip包（2011821 bytes），编辑主chunk降到138KB；浏览器SHA256校验后解压，显示下载百分比/素材阶段，设置请求超时。18份源JSON解压后逐字节相同，Unity基准仍 `unity-d5545dcfb45da9a1049e`。不改关卡数据；修改源JSON后dev需重新启动以重建生成包，每次正式build自动重建，生成物不提交。

最终提交 `38ffdc83e1de573cab30abbd6bc4798ef938f4b9` 已推送网页独立仓库origin/sprint/default。发布 `7704996482474560816` finished且commit一致。入口：https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3 。原windward-miaoda凭证在正常用户环境可用并自动刷新，另一套凭证访问本应用返回40300；无需扫码或修改可见权限。

线上真实关卡已加载，主体/背景/普通装饰/玩家前遮挡切换右图库通过；拖动双画布后复位回中央且修改计数不变；BounceOtherWay临时铺设1格（视觉+碰撞，1833→1835），撤销回1833，脚本错误0。验证页无draft参数，未保存云端草稿、未写Unity或改正式关卡。类型检查、构建、提交钩子、浏览器解压校验通过，18份数据JSON相对发布前无变化。未升级框架/CLI，未提交或推送Unity主仓库。

[线上最终截图](evidence/workbench-ui-20261106/published-verified.jpg) · [最终发布核对](evidence/workbench-ui-20261106/publish-check.json) · [数据包验证](evidence/workbench-ui-20261106/loading-fix-check.json)。此前“线上待验”的状态已由此条关闭。

## 当前接续：网页界面已发布，线上三项交互待数据加载完成（2026-11-06）

用户授权发布第三版并核对图层联动/双画布复位/编辑撤销。已提交推送网页独立仓库 `3c6580e1d0632614964eb3c941031a00ae8b216f`；发布 `7704993760812338469` 为 finished 且 commit 一致。发布入口：https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3 。网页加载的新页签、合并工具/图层布局、一键恢复位置与分割线已可见。

线上验证仍被数据加载阻塞：浏览器停在读取Unity副本，无脚本错误；CDN副本HEAD返回200、大小12322158字节。图层联动、复位与编辑撤销本地通过，但此次线上尚未执行，不能称线上验收完成；未以注入本地数据代替线上加载。已询问用户其浏览器是否能正常打开，等待反馈。后续数据加载恢复后，在无draft参数的新页面临时编辑再撤销，不保存云端草稿、不写关卡。

正常用户环境的windward-miaoda凭证验证与自动刷新成功；受限环境无法读安全凭证曾误报缺失。按用户要求只读试了另一套cli_aacd99f2eff81bd8，返回40300无权访问该应用，后续继续使用windward-miaoda，不要反复扫码。提交钩子、类型检查与构建通过；18个数据JSON与发布前一致，基准仍unity-d5545dcfb45da9a1049e。未改正式关卡/Unity主仓库、未清理旧素材或草稿。

[发布核对](evidence/workbench-ui-20261106/publish-check.json) · [线上加载状态截图](evidence/workbench-ui-20261106/published-loading.jpg) · [完整接续](evidence/workbench-ui-20261106/handoff.md)。

## 当前接续：常用编辑合并图层＋双画布复位（2026-11-06，第三版）

图层选择并入常用编辑页，同页两行显示工具与图层，保留房间与出入口、视图页。新增一键恢复位置：按左侧原版镜头范围、右侧当前房框分别居中，共用可完整显示两者的缩放；原有适合画布移到视图页（仍可包含框外素材）。复位不修改实体坐标，左右继续联动平移；原版取点/缩放计入视觉偏移。分割竖线增加到7px浅绿色，并保留左右边线。

[第三版预览](evidence/workbench-ui-20261106/combined-main.jpg)，本机 http://127.0.0.1:8869/ 。核对拖动画布后复位，左右视图恢复居中，修改计数不变；JS语法、客户端类型检查、构建通过。首次预览发现移动控件时fit被移除，已修正控件转移顺序后验证。未改关卡或Unity，未提交推送发布。

## 当前接续：网页操作区改为页签（2026-11-06，第二版）

用户反馈中间操作区太大，已改为常用编辑／图层／房间与出入口／视图四个互斥页签。默认常用编辑，标题旁持续显示当前编辑层并可一键切到图层页；房形信息收入房间页。保留原控件身份与事件、右侧按图层过滤逻辑。1280×720窗口下常用编辑画布外框高度从约252px增加到469px；页签切换通知现有画布重绘。

本机预览仍为 http://127.0.0.1:8869/ 。[页签版主视图](evidence/workbench-ui-20261106/tabs-main.jpg) · [图层页](evidence/workbench-ui-20261106/tabs-layers.jpg)。已核对页签切换、背景/主体图库联动、房形弹窗、出入口面板、视图控件与无脚本错误；客户端类型检查和构建通过。未改关卡/Unity数据，未提交推送发布。

## 当前接续：网页编辑布局第一版候选待审阅（2026-11-06）

按用户要求保留左侧，中间突出一键复制/房形/接口和图层选择，右侧按当前图层过滤图库；规则材质卡片优先，29形/变体收进细调入口。背景、普通装饰、玩家前遮挡独立筛选，机关/危险/平台等联动已有面板。已完成本地可操作预览、客户端类型检查/构建及定向交互核对，主体铺设与碰撞同步、撤销通过。

[候选说明与验证](evidence/workbench-ui-20261106/handoff.md) · [主体布局](evidence/workbench-ui-20261106/main.jpg) · [背景布局](evidence/workbench-ui-20261106/background.jpg)。本机 http://127.0.0.1:8869/ ，本地云端写入关闭、可导出试改。未改关卡/Unity/冻结数据，未提交推送发布，待用户继续调整界面。

## 当前接续：后续适配改以 Mountain 老项目为原版（2026-11-06）

用户要求一次保存全部老关卡，后续新瓦片适配不再参考移动/迁移后的关卡作为原版。已整理序章4、森林18、山顶10，共32个正式命名关卡，以及森林公共Grid的完整场景图。输出逐关净图、含原辅助标记静态图、全部原地块范围图、三大场景原坐标图和总览。

[浏览原始关卡图集](evidence/mountain-original-atlas-20261106/index.html) · [全部32关总览](evidence/mountain-original-atlas-20261106/all-rooms.png) · [来源、限制及后续规则](evidence/mountain-original-atlas-20261106/handoff.md)。图像为Mountain原场景/Prefab/原纹理的静态复原，不是运行截图；不使用迁移后的机关几何。原始Grid/矩阵/切片/排序保留，净图只隐藏检查点白块；动画/后处理/远景跟随未模拟。编号27背景17格原Sprite纹理为空、3个玩家初始Sprite缺原切片，已记录，不补假图。

下一关必须从这份原始参考及原Scene/Prefab核对玩法、机关、伤害、接口、框外内容，再制作新版候选。迁移关卡仅用于差异对照，不再标作原版。已确认的12关采用成果和用户人工调整保持，不因更换参考而自动回退；本轮未改任何Unity关卡、原素材或网页，未运行Play。上一轮荆棘统一后置仍有效；网页发布成功但在线资源加载核对待完成的状态保持。

## 当前接续：已采用关卡荆棘统一在主体后方（2026-11-06）

12个采用关卡中7关含荆棘，379格统一为背景上/主体下（Unity WW_Terrain/-1，网页order=-1）。本轮实际修改6关207格；飞行螳螂78格及背后的贴纸原94格原本正确。所有位置、伤害范围、碰撞、机关/贴纸身份与行为参数保持；7关保存重开及网页新放置排序通过。后续适配沿用此荆棘排序，不再使用WorldObjects/110或TerrainDecor覆盖主体。

网页基准 `unity-d5545dcfb45da9a1049e`，提交 `5bdb720`，发布 `7704962501046390018` finished。线上已加载本次提交的程序；页面仍停在“正在读取Unity副本”，尚未完成线上地图显示与导出回读。发布成功不等同于此项验证通过，待资源加载恢复后继续核对。 MCP刷新完成、Console error0；无C#/asmdef修改，无Play/全量长测，无主仓库提交推送，冻结rooms.json和旧素材不变。[完整接续与各关对照](evidence/thorn-behind-body-20261106/handoff.md) · [局部前后对照](evidence/thorn-behind-body-20261106/detail-comparison.png)。

## 当前接续：FlyingMantis 已写入Unity并同步发布（2026-11-06）

用户确认的左侧标准入口版已采用：405实体碰撞格，78荆棘恢复原0.6间距；8机关、2单向平台和5原伤害盒身份/参数保持。隐藏墙40格排序与候选一致，原消隐行为保留。保存重开及Unity/候选/网页画面逐像素核对通过；其余11关、旧素材与冻结rooms.json不变。

网页基准 `unity-29b34309ae1382a0dc9f`（累计12关），提交 `f98f66a`，发布 `7704958913957694712` finished；线上导出核对通过。临时脚本/原备份 `.utmp/flyingmantis-adopt-20261106`。本轮无C#/asmdef修改，MCP资源刷新完成、Console error0；未Play/全量长测，无Unity主仓库提交推送。

左口(139,99)与上一关右口(138.5,97)仍待配对；右/顶原触发保持，未移邻关或Graph。采用不代表全接口及整条路线通过。详见[完整回执](evidence/flyingmantis-adopt-20261106/handoff.md)、[保存后画面](evidence/flyingmantis-adopt-20261106/saved-native.png)。

## 当前接续：FlyingMantis 左侧标准入口局部预览待审阅（2026-11-06）

按用户“左侧做出我们规范后的处理”制作局部候选：Left/0 净高 7 格，外边 1 格；保留原踏面 y=95.5，向上清除 3×3 顶棚格，门内 4 格深保持完整净高，接回原轮廓；左上/口下补 21 格保护边、延续 1 格草纹。候选实体与碰撞 405 格（393−9＋21），8 机关、2 平台、78 荆棘及原伤害盒保持。

本口中心 (139,99)，上一关右口 (138.5,97)，横向 0.5/纵向 2 格差异仍待配对。这是标准尺寸口形预览，不是已完成双关接缝；未挪动邻关或整个房间，右/顶接口未处理。先审阅形状，再明确接缝方案，不能直接采用或宣称拼图兼容。1385 份正式保护文件不变，未写 Unity/网页、未 Play。

[左侧局部对照](evidence/flyingmantis-left-mouth-preview-20261106/left-detail.png) · [整关对照](evidence/flyingmantis-left-mouth-preview-20261106/comparison.png) · [完整接续与待办](evidence/flyingmantis-left-mouth-preview-20261106/handoff.md)。上一轮原几何恢复版本保留。

## 当前接续：FlyingMantis 原几何恢复＋新美术候选待确认（2026-11-06）

已按用户授权制作本关修正候选：78 格荆棘恢复 Mountain 的 0.6×0.6 网格间距；重新解析原 5 个伤害盒，确认当前伤害几何仍与老版一致，因此保持原盒/身份/行为，恢复错位的可见荆棘。补回 25 格主体及对应碰撞、8 格草饰，候选 393 个实体格与老版碰撞集合完全一致。8 机关、2 格单向平台保持世界位置与绑定，没有新增上一版的 82 格边界，没有封下层绕行或另加安全地板。

新美术保持森林黑填充、岩石分界、原木结构，背景补局部漏角。原岩石踏面下的黑填充正确归入岩石内部，避免多一条灰色底边。4 主体特殊转折、8 背景特殊转折、22 局部装饰继续保留原片，未强套错误图形。

原门洞已恢复，但与当前标准接口及相邻关未对齐；预览框 [139,79.5,42,24] 仅用于显示，不是采用后的 Room 边界。candidate 的 old-physical-* 是审阅标记，不能直接作为正式端口写入。确认画面后先做局部成对接口方案，再走正式采用。旧螳螂路线空间关系保留，本轮无 Play、无正式 Unity/网页写入。1385 份正式保护文件未变，缺图 0。

[原版/修正候选对照](evidence/flyingmantis-restored-preview-20261106/comparison.png) · [候选单图](evidence/flyingmantis-restored-preview-20261106/candidate.png) · [伤害范围叠加](evidence/flyingmantis-restored-preview-20261106/damage-overlay.png) · [完整接续、接口与待办](evidence/flyingmantis-restored-preview-20261106/handoff.md)。此前第一版停止采用，以本轮恢复候选为准，等待用户确认。

## 当前接续：FlyingMantis 回查 Mountain，第一版候选暂停采用（2026-11-06）

用户指出上一版“原场景”看似死关，已回查 Mountain 原始森林场景。更正：上一版左图是当前迁移场景，并非老项目原版。明确发现原荆棘 Grid Cell Size 为 0.6×0.6，迁移后为 1×1；78 格编号虽然保留，位置已拉散，48 格框外荆棘不能当作原本框外内容删除。原主体/碰撞各缺 25 格，草饰缺 8 格，集中在接口附近。

已生成 Mountain 原格子、切片与当前迁移场景的静态对照，30 份来源文件核对，1385 份正式保护文件未变。旧路线为破碎平台塌陷下落→下层挥旗/登乘螳螂→向上蘑菇接力→右侧台阶/出口；2026-10-22 原几何独立候选有历史通过记录，不代表当前迁移版通过。

第一版候选及房框上移/新增边界方案暂停采用。下一版先恢复原荆棘间距、核对实际伤害与原接口，再适配美术，不能继续在错误迁移几何上补边。尚未做新的候选修复或正式写入；Mountain 保持只读，未 Play，网页未变。

[老项目/迁移场景对照](evidence/flyingmantis-old-source-20261106/comparison.png) · [旧路线关键位置](evidence/flyingmantis-old-source-20261106/route-reference.png) · [完整调查与接续](evidence/flyingmantis-old-source-20261106/handoff.md)。

## 当前接续：FlyingMantis 第一版适配预览待确认（2026-11-06）

下一关“飞行螳螂”已制作真实原场景/新版规则对照：主体保持黑填充和底部岩石分界，木结构保留，背景补局部边缘；8 个原机关、2 格单向平台和 78 格荆棘世界位置及绑定保持。26 格实体木块保留指定图形，8 个原主体花粒分离为装饰。候选实体 450 格，原实体 368 格；正式碰撞尚未修改。

为展示完整顶部原内容，候选取景从 [139,77,42,24] 上移 2.5 格至 [139,79.5,42,24]，关内内容世界位置不动。该取景方案尚待确认；左口未与 StickerBehind 右口对齐，三口均待邻关成对核对。48 格原荆棘在框外，保留来源，采用前检查危险归属与范围。4 个主体特殊转折、8 个背景特殊转折、22 个局部装饰仍保留原片，不宣称全量新素材化。

仅候选，未写正式 Unity/网页、未发布、未 Play。1385 份正式保护文件未变，缺图 0。前一关 StickerBehind 已采用发布完成，正式基准仍为 unity-9396ee38949e96e5c8ac（11 关），不要重复写入上一批。

[原场景/候选对照](evidence/flyingmantis-preview-20261106/comparison.png) · [局部对照](evidence/flyingmantis-preview-20261106/details.png) · [本轮接续与待办](evidence/flyingmantis-preview-20261106/handoff.md)。等待用户审阅后再推进采用。

## 当前接续：StickerBehind 第二版已采用并发布（2026-11-06）

“背后的贴纸”已按用户确认版写入Unity并保存：两段单向平台连同Box/Effector下移3格，两处凹槽各补4×2格荆棘（露出一格、埋入一格），以原伤害对象绑定两处露出像素轮廓。403格实体碰撞保存重开通过；7个机关与贴纸身份、行为、引用保持。原空隐藏墙没有另补遮挡。

Unity真实渲染与候选逐像素一致，网页物化图与Unity逐像素一致。其他10关采用数据、135个机关、旧素材及冻结rooms.json保持。UnityProgress.json及StickerBehindResourceMapping.json已更新。本轮无项目C#/asmdef变更、无Play及全量测试；完整路线、右侧邻关和无缝通行待后续验收。

网页基准 `unity-9396ee38949e96e5c8ac`，累计11关。网页仓库提交 `18f512ecd32f6e93b0a7f95fd816c8bed3702c8c` 已推送origin/sprint/default，发布 `7704943070467886261` 已finished；线上显示与导出回读通过（7机关/1贴纸/110荆棘/2平台，无待重复移动或创建）。网页已支持已采用荆棘保留Unity前后排序和贴纸已采用排序。未提交或推送Unity主仓库。

详见 [本轮采用及发布回执](evidence/stickerbehind-adopt-20261106/handoff.md)、[线上核对](evidence/stickerbehind-adopt-20261106/published-check.json)、[保存后的Unity画面](evidence/stickerbehind-adopt-20261106/saved-native.png)。本关完成，后续按用户指示继续下一关；不要重复写入或重复发布本批。

## 最新：StickerBehind 第二版候选——平台下降3格、凹槽补荆棘（2026-11-06）

按用户要求，左下两格单向平台整体下降3格至本地y=23，支撑和一片附属草纹随行。三个台柱间两个四格宽凹槽各铺4×2格原荆棘，y=21外露、y=22嵌入原地面，共新增16格，地形不下沉。7机关、贴纸、主体、背景和接口方案其余保持第一版。

平台绑定保持；其余已有项逐项不变，1385份正式保护文件不变、缺图0。仅候选，未写Unity/网页、未发布或Play；正式采用前同步碰撞/伤害范围及核对原危险对象归属。第一版隐藏墙为空等待办保留。

[第二版完整预览](evidence/stickerbehind-preview-v2-20261106/candidate.png) · [上一版/本次调整](evidence/stickerbehind-preview-v2-20261106/comparison.png) · [接续记录](evidence/stickerbehind-preview-v2-20261106/handoff.md)。后续使用第二版。

## 历史：StickerBehind 第一版适配预览待确认（2026-11-06）

按前几关规律制作“背后的贴纸”原场景/候选对照：实际切片和矩阵核正来源，房框拟为[96.5,84.5,42,24]，内部玩法内容不平移；403格主体保留黑填充、细岩柱与外延，背景补边，5处悬空草纹贴回入口地面。7原机关、贴纸、2格单向平台和94荆棘来源位置/身份保持。底口拟与已采用BounceOtherWay顶口同中心；右口落脚为候选局部调整，邻关/碰撞/净空未验。

原隐藏墙的视觉和触发轮廓为空，本版保留贴纸可见，遮挡范围另待用户确认。2主体与8背景特殊转折保留；13藤蔓局部切片待明确整段/子矩形映射。框外危险来源仍保留，不能在采用时直接丢弃。1385份正式保护文件未变、缺图0；未写Unity/网页、未发布、未Play。仅预览授权，等待用户确认。

[原场景/候选对照](evidence/stickerbehind-preview-20261106/comparison.png) · [局部对照](evidence/stickerbehind-preview-20261106/details.png) · [本轮接续与待办](evidence/stickerbehind-preview-20261106/handoff.md)。

## 历史：BounceOtherWay v4 已采用并发布，线上核对完成（2026-11-06）

用户确认第四版已写入Unity。保存重开核对：455个实体格、两团23格荆棘、2格单向平台；1833项图形/碰撞位置无偏差。5个原机关身份、行为参数和引用保持。两处伤害对象改为荆棘不透明像素轮廓，另4处不对应可见荆棘的旧范围停用并保留对象。保存数据渲染与v4候选逐像素一致。

网页基准 `unity-22158f7070e9722e4c2f`。前端构建与正常pre-commit检查通过；网页提交 `34e94ae` 已推送，发布 `7704916441590647994` 为finished且commit一致。线上实际导出的patch/机关/荆棘与保存基准完全一致，接口位置一致，无未消耗移动/创建指令。其余9个已采用关卡及137个机关未变。

Unity主仓库未提交；原素材、冻结rooms.json、Graph与邻关保留。未运行Play；Left/2与Top/0邻关接缝以及完整反向弹射路线仍待验。

[本轮接续与证据](evidence/bounceotherway-adopt-20261106/handoff.md) · [Unity保存画面](evidence/bounceotherway-adopt-20261106/unity-saved.png) · [线上截图](evidence/bounceotherway-adopt-20261106/web-published-full.jpg)。后续基于本轮正式采用结果继续。

## 历史：BounceOtherWay 第四版候选，补齐泥土底边（2026-11-06）

按用户要求，将右侧岩石上方6格泥土改用底边与左下角瓦片，恢复“泥土底边＋岩石顶边”的原有分界，继续向右画外延伸。仅6格选图变化，v3其余候选项完全相同。正式Unity/网页未改，1385份保护文件不变、缺图0；碰撞、伤害盒与接口待办仍保留。

[分界局部对照](evidence/bounceotherway-preview-v4-20261106/soil-seam-detail.png) · [完整对照](evidence/bounceotherway-preview-v4-20261106/comparison.png) · [最新接续](evidence/bounceotherway-preview-v4-20261106/handoff.md)。后续使用v4。

## 历史：BounceOtherWay 第三版候选，恢复延伸并清除框外瓦片（2026-11-06）

按用户截图恢复右侧横向岩土分界向画外延伸，取消上一版内部竖向封边；顶部通道左右缺口各补2格，中央4格出口保持。候选移除205个框外/越界显示项（120装饰背景片、85荆棘格），不删除素材。保留已调整的两团23格荆棘、5机关、2格单向平台；正式Unity与网页未改。

117岩石格均1×1并按连接规则选图，v2两处主体mask9例外随几何补齐消除。1385份保护文件不变、缺图0、剩余越界显示项0。顶部新增实体、旧伤害范围与接口/玩法验证仍属采用前待办，未运行Play。

[第三版完整对照](evidence/bounceotherway-preview-v3-20261106/comparison.png) · [局部修正](evidence/bounceotherway-preview-v3-20261106/details.png) · [最新接续](evidence/bounceotherway-preview-v3-20261106/handoff.md)。后续从v3继续，下方v2仅为历史。

## 历史：BounceOtherWay 第二版候选，荆棘归入岩石区域（2026-11-06）

用户确认要调整画面内左下、右上两团荆棘。已将23格原荆棘移入左右岩石区域，右团随石阶收口；其余框外荆棘不是本次目标。核对发现第一版51处主体显示范围按Sprite矩形推算有误（含37格岩石），本轮按Unity实际网格顶点纠正，取消三格横向拉伸。岩石按原贴图归类和自身连接选图，右侧岩土分界明确保留，内部黑填充及画外延伸保持。

候选77岩石格均为1×1，76格连接规则＋1格指定转角；另1个森林转角同为29形未覆盖的mask9例外。5原机关、2格单向平台保持，108格荆棘全部保留。1385份正式保护文件未变，缺图0；未写Unity/网页、未发布。原6个独立伤害盒与荆棘图像的归属错位仍需采用前核对，本轮只记录新的图形范围与碰撞待办，不能直接按包围矩形套伤害盒或声称运行通过。

[原场景/第二版](evidence/bounceotherway-preview-v2-20261106/comparison.png) · [局部调整](evidence/bounceotherway-preview-v2-20261106/details.png) · [第二版接续](evidence/bounceotherway-preview-v2-20261106/handoff.md)。后续使用v2候选和来源数据，下方第一版为历史。

## 历史：BounceOtherWay 第一版原场景与优化候选待审（2026-11-06）

下一关为反向弹射，已从正确 Windward 实例只读提取实际 Tile/Sprite 变换与6个危险盒。给出同世界取景的原场景/候选对照：保持单屏及5机关、2格单向平台、108格荆棘的原世界位置；候选整理新版主体、低对比背景、顶部/底部延伸和原支撑。

原场景的荆棘图像与伤害范围有历史错位，已单独橙框标注，尚未重排危险区；候选实体、左右/顶部邻关接口配对、运行弹射仍待后续。1385份正式保护文件未变，缺图0；未写关卡/网页、未发布，尚未获正式采用授权。

[原场景/候选对照](evidence/bounceotherway-preview-20261106/comparison.png) · [完整方案与待办](evidence/bounceotherway-preview-20261106/handoff.md) · [危险错位核对](evidence/bounceotherway-preview-20261106/hazard-review.png)。

## 最新：StandOnMantis 两处平台收短并正式采用（2026-11-06）

用户已确认右下平台缩短一格，并追加左下平台缩短一格。已保存并重开 Unity 正式 Scene/Room：右下去掉右端一格，保留左端支撑；左下去掉自由左端一格，保留右端支撑。最终两处均为两格平台，底口保留两格通路，标准四格口未扩大。

434 格主体实体、10 格单向平台（6 格保留＋4 格挥旗站台）、17×1 外露荆棘伤害区已按实际世界边界验证；两个删除格的原对象保留但停用，不留隐形碰撞。螳螂 `(69,61,0)`、破碎平台 `(69.5,67.875,0)` 原身份、行为、实体/探针引用保持。修正三个机关 SpriteRenderer 的图层，保存重开缺图/缺组件均为0。独立 SolidGrid Tile 保证碰撞在重导入后仍为 Grid。

网页采用快照 `unity-1934d15fc4da80be9014`（9关），UnityProgress 与资源映射已导入。逐格对照 1346 个可见项的位置/素材一致，4 原生机关、10 平台，无未消费的创建/移动命令；2 个特殊边角显式手动选图。其余8关、138个其他原生机关、冻结 rooms.json 不变。网页最终修正提交 `3ffdad222132ef5c7b6929e545eb8162ad0c785e` 已推送，发布 `7704900718297844993` 已 finished 且提交匹配。已补 contentGridRevision，防止17处装饰/裁边被旧整格校准移动；最终线上CDN基准与Unity导入JSON一致（9032430字节），见 publication-reference-check.json。首版页面已核对；修正版最终浏览器显示/导出因资源加载与CDP超时未完成，不能称最终显示验收通过。

本轮没有项目 C#/asmdef 修改；MCP 资源刷新完成、Unity 空闲且 Console 错误0。前端生产构建和提交钩子通过。未运行 Play：承载、挥旗、破碎恢复和完整路线仍待实测；Bottom/3、Right/1 与邻关的 Graph/世界接缝待单独配对，未改邻关或Graph。Unity主仓库未提交/推送，旧素材保留。

[保存后实际素材预览](evidence/standonmantis-adopt-20261106/unity-saved.png) · [采用证据](evidence/standonmantis-adopt-20261106/handoff.md)。下方待确认/未采用状态仅为历史。

> **最新（2026-11-05）：融合隐藏墙与小石柱第二蘑菇已获授权并在JumpMushroom保存重开，采用快照unity-7e95ecc48bf1071cf0ad。100格持久原生遮挡盖住贴纸，原墙身份/视觉引用/消隐参数/Trigger保持，新蘑菇(49,29,0)独立身份；旧139机关身份、其他六关、Room资产及Right/2保持。Unity JSON已导入，网页86b9f88已推送／发布7704555482509528305已finished、提交一致，线上显示/控件已核对，CDN JSON与本机逐字节一致。短试玩被起点重叠预检拦住未进入Play，不能称实机消隐验收通过；详见[采用接续](evidence/secret-mushroom-adopt-20261105/handoff.md)。下方仅候选或旧位置为历史状态。**

## 历史：StandOnMantis 底口局部对照待确认（2026-11-06）

正确 Windward 已连接且 guard 通过。独立预览已退出，未保存正式 Scene/Room。发现三格入口平台仅余一格下行缝，双向四格标准口净空不满足；已纠正不可行的五格扩口建议。用户最新选择“先看局部对照”，两格平台＋两格通路候选尚待确认。网页维持原采用基准，1385 份保护文件未变；102 份本关辅助 Tile 仅为预览生成。原采用许可仍有效，但新增底口改变不能先写。[对照与接续](evidence/standonmantis-adopt-20261106/handoff.md)。

## 历史：StandOnMantis v6 已获正式采用授权，等待正确 Unity 连接（2026-11-06）

用户已授权写入当前 v6、同步地形/荆棘/平台真实碰撞、核对螳螂和破碎平台引用，再同步网页。本轮已备份原 Scene/Room 并整理 434 主体格、12 单向平台、4 原机关的完整采用目标；1385 份保护文件未变。尚未发送 Unity 写入请求，MCP 仅有 Program 项目，已请用户连接 Windward，不操作其他项目。网页仍为 8 关基准 unity-6ca45d3436238e68bf26 / 线上 462cbd4，冻结 rooms.json 未变。连接恢复后继续执行，无需重复询问采用许可；邻关 Graph/接缝待办保持。[本轮采用接续](evidence/standonmantis-adopt-20261106/handoff.md)。

## 历史：StandOnMantis 候选 v6——螳螂盒底对齐地面（2026-11-06）

用户指出螳螂碰撞疑似冲突。静态原生盒核对确认主盒进入候选地面0.375格；仅将螳螂候选上移0.375格，原盒尺寸/身份/行为保持。主体矩形相交由3降为0，荆棘相交0，其余候选项保持v5。原真实地面碰撞比候选图低半格，正式采用必须同步对齐，不能只移动螳螂后保留旧支撑高度。

仅静态预览，未写Unity/网页或Play；1385份保护文件保持。运行承载/挥旗通过仍待验证。

[碰撞框前后对照](evidence/standonmantis-teaching-v6-20261106/collision-comparison.png) · [当前全图](evidence/standonmantis-teaching-v6-20261106/candidate.png) · [接续](evidence/standonmantis-teaching-v6-20261106/handoff.md)。

## 历史：StandOnMantis 候选 v5——只沉荆棘，地形恢复（2026-11-06）

用户纠正后已撤销v4槽底下挖，主体逐条恢复v3；17格荆棘仍为两排图，但只有上排露在地面上，下排叠在地形上。破碎平台和右下三格单向平台各右移一格，原身份/行为保持。**v4下挖槽底与两格悬空危险方案作废，不能重放。**

仅候选，未写Unity/网页。危险外露高度按1格登记待验证；入口平台右移后右侧余隙为1格，通行需实际核对，不再沿用此前2格结论。1385份保护文件未变。

[新预览](evidence/standonmantis-teaching-v5-20261106/review.png) · [荆棘与地形叠放](evidence/standonmantis-teaching-v5-20261106/thorn-height-detail.png) · [接续](evidence/standonmantis-teaching-v5-20261106/handoff.md)。

## 历史：StandOnMantis 候选 v4——整格平台与满槽荆棘（2026-11-06）

破碎平台已在候选中从半格位置对齐到(13,6)；右下三格图像原已整格，补齐原实体半格偏差的目标踏面/左边计划，尚未写物理。荆棘改为凹槽完整17格宽并下沉1格，槽底同步下挖1格并重算边角，替代此前12格方案。其余站台/机关/房框保持。

仅静态候选，1385份保护文件未变，未写Unity/网页或试玩。正式采用须同步槽底碰撞、伤害区和原单向实体锚点，不可只替换图像。

[新候选](evidence/standonmantis-teaching-v4-20261106/candidate.png) · [网格局部](evidence/standonmantis-teaching-v4-20261106/grid-details.png) · [接续](evidence/standonmantis-teaching-v4-20261106/handoff.md)。

## 历史：StandOnMantis 候选 v3 与原始场景对照（2026-11-06）

用户纠正后，破碎平台已在候选中恢复螳螂正上方原位；原右下三格单向平台下沉一格至入口内侧，右侧两格短平台移至左竖直通道顶部右端。v2挥旗站台与12格荆棘保持。仅6个候选项变化，原身份/参数/绑定保留，其余候选项相同；未写正式关卡/网页。v2“破碎平台放到荆棘末端”方案已废止，不能重放其位移。

已按同范围同尺度输出原始正式场景与最新候选对比，另保留完整42×48旧框图。均为真实像素静态拼接，尚未运行验证；单屏接口、实体和跳跃/螳螂教学仍待验。

[原始／当前对比](evidence/standonmantis-teaching-v3-20261106/original-vs-current.png) · [位置标注](evidence/standonmantis-teaching-v3-20261106/positions-review.png) · [接续记录](evidence/standonmantis-teaching-v3-20261106/handoff.md)。

## 历史：StandOnMantis 按螳螂教学意图修订为 v2（2026-11-06）

用户指出上一版荆棘/破碎平台位置不对。已补左侧同层四格单向挥旗站台，将荆棘移到中段通路表面并先缩为12格，原破碎平台移到末端作短暂接应；螳螂位置与所有原机关身份/行为保留。**核心规律修正：先确认教学目标，再适配落脚面、危险与机关位置；不能仅因原位置未变就认定玩法保持正确。**

仅静态候选，未写 Unity/网页；单屏房框与接口待办沿用 v1。12格长度和箭头路径尚未实测，需核对左台可达性、挥旗登乘时机、跳跃绕过、承载与末端容错。1385份保护文件未变。

[教学预览](evidence/standonmantis-teaching-v2-20261106/teaching-review.png) · [前后对照](evidence/standonmantis-teaching-v2-20261106/comparison.png) · [完整接续](evidence/standonmantis-teaching-v2-20261106/handoff.md)。

## 最新：下一关 StandOnMantis 单屏适配预览待确认（2026-11-06）

已按用户要求总结前八关的手动适配规律，并在用户选择“同时压成单屏”后制作 42×24 候选。原机关/平台/荆棘的世界位置与身份保持；局部右口阶梯、黑填充、贴地草纹、边界延伸及低部背景已出真实像素拼接图。8 处特殊连接继续指定原图。**仅预览，未写 Unity/网页、未重接 Graph、未发布。**

当前 MCP 连接的是其他项目 Program，不对其实施操作；没有 Unity 运行或保存验证。静态 1385 份保护文件未变。单屏原点与邻关尚不共缝，旧图还指向上一关已移除的 Top/2，须确认出口配对后再做接口/镜头/实体采用，不能称已全流程适配完成。线上与采用基准保持 462cbd4 / unity-6ca45d3436238e68bf26。

[候选图](evidence/standonmantis-preview-20261106/candidate.png) · [原版对照](evidence/standonmantis-preview-20261106/comparison.png) · [规律、接口评估与续接](evidence/standonmantis-preview-20261106/handoff.md)。

## 最新：两关网页同步发布完成，线上显示与引用核对通过（2026-11-05）

原windward-miaoda授权完成，462cbd4已推送origin sprint/default，发布7704668036581985579已finished、提交精确匹配、error_logs为空。线上基准unity-6ca45d3436238e68bf26（8关）：JumpMushroom 7机关/2蘑菇/100遮挡格；MushroomForest 9机关/6蘑菇/236遮挡格，新增两格平台保留实际Unity对象引用。真实页面画面/列表/位置、真实导出身份/参数/来源与待执行命令为空核对通过，浏览器error0；未保存云草稿或再改Unity/Graph/Right2。

[完整发布接续与证据](evidence/mushroomforest-adopt-20261105/handoff.md)、[线上引用核对](evidence/mushroomforest-adopt-20261105/online-check.json)。下方“待授权/未发布”记录均是已完成的历史阶段；运行弹射/渐隐/单向穿越与路线仍未实机验收。

## 最新：MushroomForest确认v2已写入Unity，网页待原认证授权（2026-11-05）

本关已正式保存重开：左侧236格融合隐藏墙绑定原Tilemap/1秒消隐/Composite trigger，6只蘑菇含新增2只独立身份，两格带左端支撑单向平台有真实Box+Effector。3329格几何0错误、Sprite缺失0；下部310格改为持久原Sprite Tile，4处装饰重叠保留独立图层。原四蘑菇、两检查点与接口按第九版草稿采用，Graph未自动重连。

采用快照 **unity-6ca45d3436238e68bf26**（8关），UnityProgress/ResourceMapping已导入，142机关保留原140编辑身份，创建/覆盖/位移已消费。其他7关JSON及23670份其他保护资产不变。本轮无Play/运行通行验收，旧拾取Awake异常保留。网页数据本机准备完毕，HEAD2bbe74d加4份本轮未提交文件，线上仍86b9f88；用户要求原windward-miaoda重新授权后再发布。[完整接续与回执](evidence/mushroomforest-adopt-20261105/handoff.md)。此前“第二关仅候选”状态已被本节采用状态替代。

## 最新：MushroomForest候选v2与另一套飞书认证核对（2026-11-05）

第二关继续仅候选：下方新增687格背景，平台左端复用原生435号支撑，上方4格出口侧边改画外延伸。主体/碰撞/危险/机关/出口占位保持，正式Scene SHA未变。完整预览与接续见[本轮回执](evidence/two-room-edit-v2-20261105/handoff.md)。

另一套cli_aacd99f2eff81bd8用户认证已验证可用，无需扫码；但申请当前app_17hb7jtcyk3 Git凭证返回400002579“无权限访问该应用”。网页2bbe74d尚未推送/发布，线上仍86b9f88；原“仅需扫码”判断已被此更具体的权限结果替代。没有改权限、remote、默认profile或正式第二关。

网页本轮2bbe74d尚未推送发布：当前用户凭证token_missing，需扫码重新授权；第一关Unity已保存，线上仍旧版86b9f88。第二关候选待确认。

## 最新：两份草稿分批采用，MushroomForest待看图确认（2026-11-05）

JumpMushroom第八版只包含3检查点/1解锁区平移，已独立预览后保存重开，恢复点联动、身份/行为/引用保护；18图层/3 Sprite与各出口保持。快照unity-32752c786775c679d73f，采用JSON与机关目录已消费位移。

MushroomForest第九版仅候选：左侧复用空隐藏墙、两处新增蘑菇、红框平台向右两格、去旧蘑菇背景并补齐其他背景/297格黑填充；框外临时残片移除。正式第二关Scene未写，等待用户预览确认。网页空隐藏墙融合能力已补，发布情况见本轮回执。无Unity C#、Play、旧素材删除或冻结rooms重导。[完整接续](evidence/two-room-edit-20261105/handoff.md)。

> **最新（2026-11-05，用户红框纠正）：新蘑菇候选改为中间偏右小石柱(49,29,0)；隐藏墙改为与主体联合邻域、覆盖接缝且遮住贴纸的伪装候选，取消独立矩形边框。只出候选和文档，未改代码/正式Unity/网页基准；线上原矩形编辑器尚未包含此伪装模式，待确认后实施验证。参见[v2接续与预览](evidence/mushroom-secret-authoring-v2-20261105/handoff.md)。下方13×7与最右高台(58,33,0)为被纠正的旧候选。**

> **最新（2026-11-05）：用户(5).json的隐藏墙13×7覆盖与右台第二蘑菇(58,33,0)已出候选，完整保留其地形编辑；待看图确认，未写正式Unity或更新基准。网页已补模板蘑菇新增/移动/撤销和原墙矩形覆盖编辑/导入导出，旧移动工具遇创建/覆盖会拒绝避免漏写。独立网页36864b1已推送、发布7704546297445846307已finished、提交一致，线上UI已核对：蘑菇模板/新增入口与隐藏墙覆盖编辑器可见，当前Unity基准正确，浏览器error0，未保存云端草稿。Unity只读idle/guard，未做本轮新建/覆盖事务或运行验证；确认后先候选验证再采用。详见[本轮接续](evidence/mushroom-secret-authoring-20261105/handoff.md)。**

> **最新（2026-11-05）：其他漏登机关已补接到独立网页源码，共139个活动原生对象（新增135个），涵盖蘑菇、蒲公英、消失平台、螳螂/云、秘密墙、检查点、解锁区；支持原图或真实范围参考、整体平移、撤销及导出。当前写回工具为tools/unity-native-mechanism-writeback.cs.txt，保留完整原实例、行为和关联；检查点恢复坐标随同位移，BrokenRoad旧3平台的已采用补偿兼容。3201份保护文件全部不变，Unity快照仍unity-31d265cd9c80060d48cf，Right/2及正式布局不改。网页8b6a6b2／发布7704530499554233594已finished、提交一致且error_logs为空，线上核对通过，详见[本轮接续](evidence/native-mechanisms-20261105/handoff.md)与[逐关覆盖清单](evidence/native-mechanisms-20261105/coverage.md)。下方未登记清单为历史状态；无Play/正式Scene保存、主仓库提交推送。**

> **最新（2026-11-05）：用户已采用蘑菇落地候选，JumpMushroom原对象已在原Scene保存重开至(37,30,0)，完整身份与5个非Transform组件参数保持；17张Tilemap与Right/2出口不变。UnityProgress及资源映射已更新导入，当前采用快照unity-31d265cd9c80060d48cf（7关），已消费位移不重放。网页3a7e3a7／发布7704524190376447275已finished，线上复核见[正式采用接续](evidence/mushroom-adopt-20261105/handoff.md)。无Play、旧资源删除、冻结rooms.json重导出或Unity主仓库提交推送。下方候选待确认状态属于历史。**

> **最新（2026-11-05）：网页补接JumpMushroom原生蘑菇显示、选择、整体移动、撤销及导出，完整Prefab实例身份和行为指纹用于安全写回。独立网页5a50cd1／发布7704521792154553611已finished，线上显示、选择、移动与撤销已核对。本关蘑菇落地(36,30.25)→(37,30)仅为待用户审阅候选，未保存正式Scene；33关Scene保持。当前采用副本仍unity-7da55282c4447b20b555，Right/2出口及布局不改。其余漏登机关已清单化，未自动接入或移动；见[蘑菇接续与候选](evidence/mushroom-web-20261105/handoff.md)、[临时进度](terrain-art-progress-20261104.md)。**

> **此前（2026-11-05）：第7关JumpMushroom已采用用户11月5日JSON，在原Scene保存重开；当前Unity副本unity-7da55282c4447b20b555，含7关。Right/2出口兼容问题按用户要求留待单独处理，邻关和连接图未改。新增Top/4口v7已登记，Bottom/0保留既有v6；网页白框未写成Unity实体。独立网页d2cfcac／发布7704511240256982273已finished，静态副本匹配；当时线上视觉复核尚未完成，后续结果以上方最新接续为准，详见[该轮接续](evidence/jumpmushroom-writeback-20261105/handoff.md)。不重新导出冻结rooms.json、不删除旧素材、不重铺其他关卡。**

> **最新（2026-11-05，已完成）：六关新版美术已在原Unity Scene保存重开，当前采用快照unity-ba7ce0cce3a92d10c858；Unity内AdoptedArt20261105/UnityProgress.json与ResourceMapping.json已导入。网页图层和基准已同步发布，独立仓库fdef814、发布7704427239298829616 finished，线上复核通过。实际SHA/身份以[本轮采用回执](evidence/adopt-terrain-20261105/accepted-draft-state.json)及[接续](evidence/adopt-terrain-20261105/handoff.md)为准。冻结rooms.json、旧草稿/缓存和旧素材保留，Unity主仓库未提交推送，无Play或长测试。**

> **2026-11-04 最新：新版图集与图层已接入Unity并同步妙搭，15套29形（8主体＋5背景＋2覆盖）、22手动分类；35图集／932原像素Sprite、958逻辑映射。普通装饰在玩家下、显式玩家前遮挡独立层。网页选图仅保留新版，旧索引／素材包继续供旧房间与草稿显示，旧草稿连接行为保留；旧素材吸管不再提供旧瓦片新铺设。源码8c7122c／发布7704325822724689165 finished。Unity已主动编译、新MVID及像素／引用／离屏分层核对通过；33个正式Scene、冻结rooms.json未改，唯一基准仍unity-471018768bd2719d20b9。未删旧资源、未迁移关卡、未提交Unity主仓库。接续先读[临时进度最新节](terrain-art-progress-20261104.md)和[接入回执](evidence/atlas-layer-integration-20261104/handoff.md)，不要按下方历史17形／旧选图状态回退。后续逐房迁移完成后，仍需引用检查与备份才删除无引用旧素材。**

> **2026-11-04 用户纠正第17块语义：必须是四正交连接、四对角留空的十字瓦片（八邻域mask15），不能用内部填充mask255代替。网页改十字示意/缺项，不将推导兜底当真实十字素材；现有Unity基准与关卡不变。f59ceb1/发布7704156128309611775已finished，见[十字纠正回执](cross-tile-20261104.md)。后续素材登记用cross，见[17瓦片规范](../design/editor/windward-terrain-17-tile-art-spec.md)。**

> **2026-11-04 最新采用用户11-04.json，仅BrokenRoad：实际改一格(7,21)外观348→242，保存重开302主体匹配，47受保护组件及其他32Scene不变。当前唯一Unity基准unity-471018768bd2719d20b9。网页改17瓦片预览（4×4拼接板+十字连接），缺素材留空，完整原图排列保留。后续新地形素材按[17瓦片约定](../design/editor/windward-terrain-17-tile-art-spec.md)制作；见[本轮回执](art-board-20261104.md)。**

> **2026-11-04 网页新增吸管（I）：按当前可见编辑层吸取左侧原版瓦片，主体自动进入同材质手动外观，背景/装饰切到对应层，组合装饰整体放置。沿用主体自动碰撞、单格替换与撤销。妙搭73f17cc / 发布7704145495765716195已finished；本轮不改Unity，基准仍unity-1378c1d2307b2c5e421b。见[吸管回执](web-eyedropper-20261104.md)。**

> **2026-11-04 当前新增手动外观：网页展开每种规则全部瓦片，点选后terrainFill=manual/terrainTile随JSON保留，邻格变化不覆盖。Unity ResolveDraftTile已支持并主动编译/新MVID核对，手动Tile全部邻域检查通过。本关7格改为手动外观、绿色背景衔接到新地面，最新Unity副本unity-1378c1d2307b2c5e421b；见[手动外观回执](manual-terrain-artwork-20261104.md)。后续写回不得丢弃manual字段。**

> **2026-11-04 用户退回BrokenRoad四处美术后已修正：还原第二种原生竖壁材质、顶部出口收口、绿色背景叶片边缘和台阶苔藓。21处主体外观/12格背景，主体与碰撞占格及47个受保护组件保持。上轮视觉整理不能算美术完成。新采用副本unity-11b147a47cdf09d4b4d9，见[四处美术回执](brokenroad-art-20261104.md)及Unity实图对照。**

> **2026-11-04 BrokenRoad 已按用户2026-11-03.json逐房写回并保存重开：1×1、302主体/对应碰撞、原生3消失平台/2单向平台/贴纸保持；底行原生死亡区。Left/2与FirstStep保持配对，Top/0改显式v7中央4格，下一关旧8格连接暂存。网页实体碰撞锁定并自动随主体更新，新增背景素材与死亡矩形编辑。仅本关Scene变化，其余32关Scene不变；无Play、无Unity代码修改。六关Unity副本与妙搭发布见[回执](brokenroad-writeback-20261104.md)。**

> **当前网页入口已迁至妙搭（2026-11-04）：https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 ，已发布finished并回读公开免登录（scope=All、require_login=false）。线上匿名完整草稿保存及刷新回读通过。新源码仓库docs/Tools/RoomTerrainLabMiaoda，新飞书账号只用于应用归属/发布，Git迁移提交作者wuyu、Unity主仓库不提交推送。Unity仍唯一基准，原五关与冻结数据字节保持；原Sites、缓存和备份保留。见[迁移回执](miaoda-migration-20261103.md)。**

> **最新流程（2026-11-03）：改为维护原公开免登录网站，Unity为唯一认可基准；五关已保存副本手动发布，网页R2另存独立云端草稿，通过链接续接。只有用户交付明确房间并经对话审查才写回Unity，然后手动发布同步。已取消本机常驻任务，旧缓存/备份保留。网页源文件现在在docs/Tools/RoomTerrainLab/web，dist为生成产物；冻结rooms.json字节不变。详见[公开网页流程回执](public-web-cloud-20261103.md)。**

> **最新接口规则：上下保留5个8格占位槽，单口仅中央4格，左右7格不变。Unity显式v7及网页新设置已支持，v0—6和已采用Scene保持；未来上下接口写回按geometryVersion=7成对处理。BrokenRoad三个消失平台已可在网页机关层整体移动/撤销，原StableId、实体和双探头/时序绑定保留，写回须加载mechanisms.json，不重建为地形。见[本轮回执](centered-top-bottom-v7-and-web-mechanisms-20261103.md)。主动编译/新MVID与30项Node、20项Unity几何检查通过，无Play，33 Scene不变。**

> **网页新增整房操作：一键恢复取消本房全部临时修改，回到进入时/最近显式回读的Unity基准；一键复制左侧全层替换右侧、保留当前房形/接口/死亡区，唯一拾取物和原生平台绑定保持。均可撤销、不写Unity/浏览器存储。见[回执](web-whole-room-actions-20261103.md)。**

> **连接图入口注意：当前采用ConnectionClosure20261031/Prologue/Prologue_Graph.asset。用户曾误开同名RoomCoverage20261028旧样板（A/B旧窄口、D Left/2），窗口已切回当前图，三处世界Anchor差为0；旧图只对照，不修改。见[入口核对记录](../archive/historical-entries/implementation/graph-window-current-candidate-20261103.md)。**

> **FirstStep最右上格已按用户改为内部黑块：网页(41,0)、Unity cell(20,14)；使用显式terrainFill=interior与39da0e60-Interior-Aligned-129804337.asset规则资产。新增内部黑块预览/笔刷/框填，后续写回必须保留该意图，不能重新按默认外露拐角覆盖；未改其他格或碰撞。下方底行坠落死亡补齐保持。见[内部黑块回执](firststep-interior-rule-20261103.md)。**

> **FirstStep右下漏设坠落死亡已补齐：底部1行，世界[-21,-9,42,1]，网页[0,23,42,1]；原6段荆棘和全部原对象不动。保存重开/安全点核对通过，Unity副本与death-zones登记已更新。见[firststep坠落危险回执](firststep-fall-bottom-20261103.md)。**

> **最新采用FirstStep用户(14).json（2026-11-03）：仅森林第一关，来源指纹匹配、基于(13)已采用SHA续接。896可见矩形、356实体（345规则+11木块）、20荆棘/6段、2原生单向平台、出生/CP和Right/1→BrokenRoad Left/2静态核对通过；12花朵归装饰保留位置，碰撞缺71/多74格修正，旧白墙按whiteFrame=false删除。两原生板碰撞顶低0.5格已对齐。只改本关Scene，序章四关及其他房间不变。本机Unity读取副本加入FirstStep，合并文件仍为local-progress/prologue-current.json但现在含5关，另有FirstStep.json。待森林首关与D章节转场联调，未Play或正式采用路线。见[本轮回执](firststep-14-writeback-20261103.md)，继续使用已更新accepted-current SHA。**

> **D→森林章节出口网页标注已完成（2026-11-03）：D Right/0显示章节出口→森林/单向转场，普通关门/双向修改不作用于该槽；原Unity转场保持，等森林第一关调整好再联合验证。见[标注回执](prologue-d-chapter-exit-web-20261103.md)。**

> **2026-11-03 D贴纸澄清已修正：按左图相对地形位置，网页矩形[29.5,15.5,2,2]、Unity中心(134.5,-5.5,0)，位于右侧平台下凹槽、底层地面上方0.5格。此前绝对(131,6.75)为误解，仅保留历史。已保存重开，候选目录和本机Unity副本同步，原身份/正式目录不改。见[回执](prologue-d-sticker-relative-20261103.md)。**

> **2026-11-03 最新用户指令（覆盖下文浏览器保存策略）：一切以Unity副本为主，不保存浏览器部分。网页已取消localStorage/IndexedDB持久化、旧缓存恢复与加载前备份；旧数据保留但不读取。启动和重新读取均以本机Unity已采用副本为基准。网页仅临时编辑，导出JSON后先写回Unity、保存核对并更新本机副本，再回读进入关卡。尚未写回的修改不会跨刷新保留。此次只改网页，未改Unity资产。验证：四关读取成功；死亡区临时改2行、刷新后回到Unity副本1行；无browser error。

# 网页逐房制作与 Unity 写回接续

## 最新用户反馈已修正（2026-11-03）

用户确认C可通过，旧失败受高死亡区干扰，不再列为“布局不可通”。四关死亡区已统一最底1行：A/B世界[-20,-19]、C/D[-13,-12]，全宽42；网页透明显示并可调整高度/撤销，导出fallDeath/resolvedFallDeath。B两组原生平台4个Box原低0.5格，已只上移原spawn0.5，原Effector/Box参数及引用保持。背景原40×22.5现按实际镜头等比cover，运行42×23.625、scale1.05。A↔B↔C↔D已双向，宽口仍唯一Opening，世界接缝范围不变；D贴纸回正式原记录(131,6.75)，身份/正式目录SHA不变。

本机网页新增“读取 Unity 当前进度”：dist/local-progress/prologue-current.json及4个单房JSON，加载前备份现缓存，只替换勾选房间；原Chrome/缓存键/备份/8794/rooms.json保持，不重导出。JSON只保存在本机，未发布线上。新patch.worldFrame须保留实际放置，不再重复B的-14或D的-7平移；whiteFrame只是网页参考，仍不自动生成Unity墙。baseline里平台可能是added新ID，须用cell/sourceName找原生对象，并以可见木板顶对齐，不能依赖新旧item id相等。

4房accepted-current SHA已更新，回执[本轮完整记录](prologue-feedback-20261103.md)。主动编译/新MVID加载与Console通过；8项原生单向接触、43项相关Node、四关保存重开/当前JSON与Unity图形匹配通过。短Play已Stop、FrameworkScene干净，无完整路线/反向通行长测、无主仓库提交推送。原C失败证据保留历史，不将用户人工通过扩称统一验收。

**后置必须接续：所有关卡规范完成并验证后，复刻原项目后处理。先读取原Volume/Profile、Bloom/调色/曝光、URP和相机开关等真实配置，再实施和比较；本轮不提前做，不升级框架。**


## 最新纠偏：B/C/D两侧裁切残片已清理（2026-11-02）

44个旧RetainedVisual在用户明确采用稿中均deleted=true，但旧写回漏处理独立Sprite，出现悬空草皮/黑薄片。现已逐Renderer身份对照并删除，一并清除27关联旧RetainedPhysics及5旧OriginalWalkingHeight工具踏板，共B24/C35/D17对象。原生B4个oneWay spawn/机关不动；其余序列化对象/Tilemap语义保持、出生Safe。已保存重开和更新3图卡及B/C/D adopted-current SHA。见[完整回执](bcd-side-fragments-20261102.md)及evidence目录；备份.utmp/bcd-side-fragments-20261102/before。

后续必须处理独立Sprite及关联物理的用户删除状态，并检查计划外多余显示/碰撞；仅验证计划内Tilemap不能代表完整写回。C长断崖尚未通过，不以本次残片清理冒充通行修复。原Chrome/缓存/草稿/rooms.json保持，无Play/C#改动。


## 用户纠正优先：Unity不应有网页白盒保护边（2026-11-02）

已按用户明确纠正删除C/D全部生成Wall（含停用旧版本）和空Container，连同Renderer/Collider移除，不换皮或只隐藏。C8墙、D11墙，各1空Container；其余内容语义不变、出生Safe。Scene和图卡预览/accepted-current指纹已更新。见[删除回执](remove-cd-whitebox-20261102.md)，备份.utmp/remove-cd-whitebox-20261102/before。

**后续whiteFrame网页显示不构成向Unity生成白块或额外实体墙的授权，不得按历史apply脚本重新生成或恢复本轮删除内容。** 保留原地形/危险/机关自己的真实碰撞，原JSON和浏览器缓存不改；其他未交付候选不因此全量改动。


## 最新连接图显示同步（2026-11-02）

用户指出连接图不对，查明打开的Prologue候选资产正确，但graphPosition及AuthoringScreenshot仍是旧排版/旧预览。已备份并经原Board.Arrange按当前端口重排A/B同高、C/D向上78.75图像单位，正式Thumbnail.Capture从当前保存Scene和宿主重拍4图。仅Graph的graphPosition和Room的_authoringScreenshot改变，连接/世界原点/内容Scene及其余Room字段语义不变。证据evidence/prologue-board-refresh-20261102/refreshed.json和scope.json，备份.utmp/prologue-board-refresh-20261102/before。后续每房写回完成需同步图卡预览与端口排版，不能只开旧图让用户误认未采用。未Play/修改C#，浏览器缓存与冻结源不动。


## 最新人工查看：A/B旧辅助块已删除，准备ABC人工Play

用户明确授权将上轮已停用的5个工具辅助GO删除。已核对外部引用0、备份并保存重开，其他序列化内容保持；A/B当前SHA已更新，C/D/FirstStep不动。见[删除与人工入口](prologue-abc-manual-20261102.md)。随后从A既有Review入口启动，供用户手工查看C；不安装输入驱动，不自动控制。接续先查Unity是否仍Play，保护用户正在操作的现场，不擅自停止或重启。


## 最新定向试玩：A/B主路及两处连接通过，C主路待定（2026-11-02）

用户授权前三关定向Play。A、B主路、两组原生单向平台落脚和A→B→C连续跨房通过；C首段长断崖两次尝试未通过，实际触发危险死亡并两次回到本关原检查点(64.5,-4.11)、血100、唯一玩家。不能报告三关完整通过。初次预检发现A/B宽口内5旧生成碰撞助手未停用，已备份并停用，保留用户地形/原生平台及对象ID；随后正式启动通过，A/B当前采用SHA已更新，旧回执SHA不可再当当前值。其余已采用C/D/FirstStep Scene不变。详见[本轮实际试玩回执](prologue-abc-play-20261102.md)。

正式Stop完成，原B02Candidate干净，临时输入设备/后台设置恢复，隔离库及失败轨迹保留。未修改Unity C#/asmdef，无Play遗留、正式路线/存档采用、主仓库提交推送；Console error0，原Chrome/草稿/缓存/8794不动。后续先复核C长断崖的起跳/挥旗/回贴墙面时机，再决定是否需用户布局调整；不凭两次自动输入失败断言绝对不可通。


## 最新采用：FirstStep 用户(13).json（2026-11-02）

FirstStep已写回并保存重开，源用户(13).json；roomId wwr-forest-0af5b60b7abb823f，框[-21,-9,42,24]、1×1。863可见矩形、335规则主体+9木质主体、344实体、21荆棘格/4原生伤害段、2原生单向平台、63原对象身份通过静态核对。12误置主体花朵归装饰，位置不变。原3危险对象/参数/stableId保留，1克隆新增独立ID，精确覆盖21格，旧位置无残留。默认出生(16.25,0.91)，两检查点恢复(16.25,0.91)/(-16.5,-3.09)。最初顶棚落脚误取已纠正，保留初次回执，禁止重放apply。

FirstStep Right/1与既有BrokenRoad Left/2均世界x21、Y[0,7]双向，同宽/方向/实际净空和支撑匹配，保留原边；未修改或采用BrokenRoad。33内容Scene只有FirstStep改变，前四关当前SHA保持。接续需加入本关accepted-draft-state.json核对，不能只看原规则迁移SHA。详见[firststep回执](firststep-web-writeback-20261102.md)及对应evidence目录。

本轮无Unity C#/asmdef改动、Play/F02/全量或长测试、主仓库提交推送。MCP刷新完成，Console无项目error，4条MCP WebSocket历史warning保留，原B02Candidate干净。Unity/本机规则目录追加FirstStep的unityAlignment[0,-.5]、41组专属Anchor(.5,1)样式和源Sprite掩码保留；原Grid/Tilemap anchor不变。原Chrome草稿/缓存/备份/8794及rooms.json冻结。没有网页交互改动/新发布，线上仍第15版。后续需继续加载hazards/pickups目录再materialize，只采用用户明确交付房间。


## 最新网页修正：荆棘危险地形，第15版（2026-11-02）

用户(11).json用于反馈FirstStep荆棘被地块盖住，本轮**未将FirstStep或其他新布局采用到Unity**。ci素材10种、13房原生Tilemap原排序0，被旧网页作为普通装饰且低于主体2；现独立危险地形层/危险素材页，网页显示顺序6，保留原生Collider/EntityContactTrap区域身份和参数，不作为普通实墙或无害装饰。旧误层新增项按素材无损归类；坐标/删除状态不变。13房只读核对，33个Unity内容Scene及已采用A/B/C/D SHA不变，原B02Candidate dirty=false。详见[荆棘修正](thorn-layer-web-20261102.md)。

FirstStep的(11)稿将原30格ci全标deleted、没有新增ci；保持用户删除状态，不恢复框外旧稿。原Chrome/缓存键/备份/8794不变，rooms.json冻结。hazards.json登记原生危险来源，后续准备须configureHazards/enrichHazards再validate/materialize；导出hazardSources/resolvedHazards保留源危险区域。真正写回时必须同时核对Renderer顺序和实际Collider/伤害范围，删除视觉不能留下隐形伤害。新绘制危险素材要求本房有原生绑定；无绑定的旧装饰ci缓存仍保留可查看，带unbound/reviewRequired，不能因校验而清空旧稿。

第15版部署succeeded，公开权限不变，源37ee568319a990dab496e715fdc6cab20b602389，[发布证据](evidence/thorn-layer-web-20261102/site-release.json)。12项直接相关Node检查、独立IAB前景叠放/开关/撤销/导出关联通过。自动下载(12).json为本轮QA稿，不是用户交付，副本.utmp/thorns-20261102/qa-export.json。无Unity C#/asmdef修改、Play、全量/长测试、主仓库提交推送。

## 最新优先接续：第四关(9).json已采用、贴纸可编辑（2026-11-02）

PrologueD已按用户(9).json写回并保存重开，(8).json被新交付替代、未执行。只采用D；705可见地块、422规则主体/碰撞、原51对象身份及贴纸/保护边/镜头/接口通过静态核对。D为1×1，草稿框[104,-6,42,24]仅作世界放置(0,-7)，最终[104,-13,42,24]，C Right/1→D Left/1在x104、Y[-4,3]单向对齐。前三关Scene及已采用SHA不变，后续同时读取A/B/C/D adopted-current指纹，不能重放旧稿。D Right/0世界Y[3,10]，与未定稿森林房间的接缝继续待配对；旧章节出口触发区已对齐该口，原路线引用和条件保持，不采用新正式路线。详见[第四关回执](prologue-d-web-writeback-20261102.md)。

贴纸原生对象701193439、PickupId prologue-sticker-13、类型13保留，移至右侧告示牌旁平台上方(135,1.25)，离实体面0.25；触发2×2、动画/音效不变。正式固定位置目录保持原文件SHA；D单独的PrologueD_ContentPickups.asset采用候选authoring目录，身份/levelId/type/source保留并记录新位置。未改奖励/能力或正式存档。备份/计划/脚本在.utmp/prologue-d-draft-20261102，已采用状态及Scene范围保护在本次evidence目录。

网页第14版部署succeeded，源d5f8887709f4a33a1059933d628b5b82231d9007，公开权限及网址保持。本机8794同步，原Chrome草稿/主键/缓存/备份不动，rooms.json冻结不重导出。新增“拾取物”分层和“贴纸”页签，可定位、选中、拖动、吸附、对齐、方向键、撤销/重做；只移动现有奖励，不复制/删除。11个原生点通过pickups.json、pickup-sprites登记，运行时enrichPickupEditing补充原生身份与坐标。后续准备必须加载此目录并enrich，再validate/materialize；导出resolvedPickups用于复核，不盲信任意JSON绑定。13项相关Node检查与独立IAB移动/撤销/重做/刷新/导出检查通过。自动下载(10).json为本轮QA导出，不是用户交付，副本.utmp/prologue-d-draft-20261102/qa-export.json；未来仍以用户明确交付文件及实际SHA为准。[发布回执](evidence/prologue-d-web-writeback-20261102/site-release.json)。

本轮无Unity C#/asmdef修改，MCP资源刷新完成，Console无error，2条既有MCP WebSocket断开warning保留；B02Candidate dirty=false、未Play/编译/更新。无F02/全量或长测试/统一运行验收/Unity主仓库提交推送。

用户另询问当前运行时位置是否由图计算：已核对并说明当前仍按Scene保存的世界坐标Additive加载；graphPosition只排版，authoredWorldOrigin记录创作坐标，Load没有重摆整房。此为提问，尚未授权运行时局部坐标摆放机制的改造。

## 最新优先接续：第三关(7).json已采用（2026-11-02）

网页最终第13版部署succeeded，公开权限不变，源e8c995dc1cee8456bdaf03b1e893cfd2c56783e7。详见[evidence](evidence/prologue-c-web-writeback-20261102/site-release.json)；本机8794同步。第12版为本轮中间发布，已被13版替代。独立浏览器实测通过，线上生产环境由原生部署成功确认，本网络既有Cloudflare浏览器限制未作为权限问题处理。

第三关PrologueC已写回并保存重开：267可见地块匹配、148规则主体及实体、70原对象身份保留；草皮/花草混用归为装饰，原生机关/伤害参数保留。见[第三关回执](prologue-c-web-writeback-20261102.md)，后续必须同时核对A/B/C的accepted-draft-state当前SHA，不重放旧稿。只有C内容Scene变更，前两关未重复写。原C框[62,-13,42,24]不移动，B Right/0→C Left/1双方世界Y[-4,3]，单向；A→B原唯一宽口及Y[-11,3]不变。C→D待第四关明确交付，旧边完整保留pending。用户未授权其他房间稿采用。

网页主体统一规则笔刷/框填并提供材质邻域预览（含黑色内部）；下方排除规则碎片，提供草皮花草及完整告示牌、两格石头等装饰，整件放置/选择/复制/移动/删除/撤销。草皮/细节排序3及以上归为装饰，新增装饰只入装饰层且无碰撞。旧混用草稿通过materialize无损归类，不在加载时迁移浏览器缓存；坐标、来源、主键与备份不改。写回准备须同时configureDecorations、classifyLayers与configureTerrainRules，再materialize，不重导出rooms.json。C规则目录新增专属对齐/当前邻域源Sprite保留表，原A/B规则资产保持。14项相关Node检查及独立IAB整体物件测试通过；原Chrome未操作。

本轮未Unity C#/asmdef修改，无Play/F02/全量或长测试，正式路线/存档及Unity主仓库提交推送均未授权。原Unity现场仍B02Candidate dirty=false；Console无error，保留2条MCP断开历史warning。保护边Container误停用及原左下0.875缺口已经修正并保存重开实际碰撞核对，不再重放初次apply脚本。新逐房回执及发布细节见本次evidence目录。

更新时间：2026-11-02。本文件为本轮收束后的优先接续入口。用户继续在原 Chrome 网页调整后续关卡，逐份导出 JSON；新对话负责检查并逐关写回 Unity。不是重新开始，不重新执行旧批量迁移，不回 F02。

## 当前阶段

执行顺序固定：完成代码／网页工具 → 用户逐房调整布局 → Codex审查并写回该房间 → 用户逐房查看实机并修正 → 最后统一功能验收。原 M/J 编号与历史失败证据保留，不因静态检查提高人工验收计数。

已完成第一关 PrologueA 的用户网页定稿写回。第二关 PrologueB 正由用户在网页制作，尚未授权采用其具体布局；其余房间也未由本轮写回。JSON 中其他房间常含自动整数校准差异，不能把“导出文件中有修改”当作全部房间定稿授权。

## 第一关已完成与边界

- 来源：`C:/Users/wuyu/Downloads/Windward-地形草稿-2026-11-02 (3).json`；项目内第一关副本：[user-first-room.json](evidence/prologue-web-writeback-20261102/user-first-room.json)。收到后只采用PrologueA，其他32个内容Scene哈希保持不变。
- roomId：`wwr-prologue-e918f1e550fd598f`。
- Room资产：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Prologue/PrologueA.asset`。
- Scene：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Prologue/PrologueA_Content.unity`。
- 47个原GameObject身份保留；248格主体／实体碰撞、74格前景、9格细节、39格装饰；按用户画面修正隐藏碰撞20格缺口与2格多余项。普通地形通过原生Tilemap及每格变换矩阵保存，不拉伸Sprite。
- 出生点为 `(-18.5,-13.09)`；原检查点身份保留，触发位置／恢复字段及第一关隔离效果Config随新落脚面同步。危险区按主体位移 `(-1.5,-7.625)` 同步，不改变原机关参数。用户删除的旧裁切碎片与不用的白墙仅停用。
- 右侧是一个两槽宽出口：Opening ID `web-prologue-a-right-0-2`，Right firstSlot=0、slotCount=2、entrance=false、exit=true，实际纵向范围世界Y `[-11,3]`，宽口只有一个身份。
- 原A→B连接因B仍是旧窄口暂时从候选图移出，完整旧边保存在 [applied.json](evidence/prologue-web-writeback-20261102/applied.json) 的 pendingConnections。第二关完成后必须按相对边、同宽槽组、实际世界范围和通行方向重新配对，不能只恢复旧字符串或绕过图校验。不要为接第一关擅自重构用户第二关布局。
- 图：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Prologue/Prologue_Graph.asset`。
- 第一关隔离效果入口：`Assets/Game/Development/Windward/LevelAuthoring/IntegerGridV6_20261102/ReviewTrials/Prologue/PrologueA/Level.asset`。
- 已做：MCP guard通过、248实体格中心检查、保存重开370可见矩形逐一对照、资源刷新完成、Console error/warning=0。未Play、未F02、未统一验收。原B02Candidate现场保留；最后查询dirty=false，后续仍必须重新查询，不依据历史状态保存或丢弃现场。

详细回执：[第一关与工具更新](prologue-web-writeback-20261102.md)；[重开检查](evidence/prologue-web-writeback-20261102/reopened.json)；[其余Scene保护](evidence/prologue-web-writeback-20261102/scene-scope-audit.json)；[已采用草稿与新Scene指纹](evidence/prologue-web-writeback-20261102/accepted-draft-state.json)。

回退与实现参考：`.utmp/prologue-draft-20261102/before/` 保留Scene、Room、Graph和第一关ReviewTrials原文件；同目录 `user-draft.json`、`write-plan.json`、`prepare.mjs`、`apply.cs.txt` 保留输入与实际执行方法。**apply.cs.txt是一次性第一关脚本，有已执行回执与源SHA防重放；不能直接改名字用于第二关。** 正式whitebox回执在 `docs/implementation/room-production/wwr-prologue-e918f1e550fd598f/20261102T0651453316924Z-whitebox.json`。

## 网页使用与缓存保护

- 用户主入口：[本机工作台](http://127.0.0.1:8794/)，继续使用原Chrome及原浏览器配置。启动文件：`docs/Tools/RoomTerrainLab/Start-Lab.cmd`，只监听127.0.0.1:8794；重启后双击即可，不另换端口。原服务最后保持运行，接续时先确认可用，避免重复占用端口。
- 线上：[已发布工作台](https://windward-room-terrain-lab.zhhjay888.chatgpt.site/)。曾有Cloudflare拦截，不能以修改项目访问权限解决；用户可以继续本机版。线上与本机、不同端口、不同浏览器的localStorage不互通。
- 源码独立Site仓库：`docs/Tools/RoomTerrainLab`。project ID `appgprj_6ae7f30645188191957213de15e8d878`；最新源提交 `99400cc04ef46e2a5a0f5963dfdd7d1cd615b131`；第7版部署 `appgdep_6ae83907a27481918b4253ade49e171f` succeeded。既有custom共享范围保持，不扩大权限。
- 源数据 `dist/rooms.json`：33房来源、素材与指纹冻结；原始备份来自 `.utmp/j05-paired-20261101/before`，不覆盖。静态预览为导出基线，不随草稿变化；第一关最新Unity静态图见 `evidence/prologue-web-writeback-20261102/Unity-PrologueA.png`，不是运行截图。
- 草稿schema `windward-terrain-draft/v1`，revision `integer-grid-v6-20261102`，localStorage键 `windward-terrain-draft-v1`。校准前独立备份键为该键加 `-before-content-grid-r1`，界面“校准前备份”可下载。不能清缓存、改主键、换来源或用磁盘旧稿覆盖用户较新草稿。
- 网页已按 `integer-content-grid-20261102-r1` 一次性校准普通地形／碰撞／装饰；用户最新稿优先。新稿中各房往往都有校准项，不代表用户逐关定稿。首次迁移自动备份，原图不改；已校准标记防止重复移动。

最新工具能力：鼠标落点粘贴，逐块按当前吸附步长对齐；原版可复制，背景牌子可移动；旧房默认无自动白墙，新房可启用实体白框；安全范围半透明。出入口连续长度设2后点起始槽，导出单组count=2；关闭×关闭整个组。图层可按地形／背景装饰／平台／碰撞分组，每层独立显示、编辑、单独编辑，地形可关联碰撞。19项相关Node检查通过，最新平台、分层、宽口3项复核通过；独立8795实测结束，测试服务已停止，不是用户编辑入口。

## 后续写回必须处理的技术点

1. 先读根AGENTS.md、当前包内完整Unity验证规范、`.agents/skills/windward-create-room/SKILL.md`，使用正确Windward Unity MCP实例并执行官方guard。最后实例为 `Windward@14c64878d656e2e5`，必须重新查询实际项目／状态。不能保存或丢弃其他未保存场景。
2. 以用户明确点名的房间和最新JSON为准；核对roomId、Scene路径、来源指纹、删除、新增、notes、接口与平台绑定。对已采用第一关先查accepted-draft-state和回执，不能因后续JSON仍带第一关旧patch便重放，也不能把正常“第一关已写回后SHA变化”误判为丢失现场后覆盖。
3. 备份受影响Scene、Room、Graph和逐房查看Config后再写。保留GUID、稳定roomId、检查点／奖励／机关身份、真实能力装配；不修改正式路线／存档采用。
4. 网页为左上原点、Y向下；Unity为Y向上。房框为世界Rect，转换 `worldX=boundary.xMin+x`，`worldTopY=boundary.yMax-y`；地块左下Y再减h。Sprite pivot、Grid父变换、Tilemap tileAnchor及每格Matrix必须一起处理。
5. **旧export_rooms.py没有读取Tilemap每格Matrix，不能直接用于回读已经写回的第一关。** 第一关坐标已保存到每格矩阵，盲目重导出会显示错位并破坏浏览器来源。先做矩阵感知提取与旧草稿迁移方案，再更新来源；当前继续使用冻结网页基线即可制作第二关。
6. 第二关小平台是原生oneWay Tilemap，网页runtime经 `layers.mjs` 标为 `platform`。保留 `oneWay` 与 `platformBinding`（tilemapId、cell、actorId、sourceName、preserveMechanism）及copySource。必须同步原生spawn对象、单向Effector、碰撞和机关关联；不能按第一关普通Tilemap的ClearAllTiles重铺方式直接处理平台，否则可能重建／丢失机关身份。敌人、动态机关和危险区仍为锁定参考，不是可随意删除的背景。
7. 隐藏碰撞不能仅信草稿数量，按实际地形归属复核。第一关“主体217格＝碰撞217格逐格对应”是本房证据，不是其他关通用规则。保留装饰不参与实体；不可把前景草皮、背景、单向平台全部烘焙成实墙。
8. 网页只读出生／检查点／危险参考不会自动跟用户地形移动；回写时按用户布局查找实际落脚面，同步恢复字段和必要的危险区衔接，保留原参数与身份，记录差异，不能仅凭图片称完美保留玩法。
9. 连续宽口使用一个独立Opening身份，不能与保留槽键重名。第二关与第一关配对时核对世界Y范围[-11,3]、同宽与方向；1×2中跨模块两槽可能包含中间保护间距，不能只比slotCount而忽略实际跨度。必要的房间世界放置与连接影响应单列，不擅自移动其他未定稿房间。
10. 写后保存重开，比对用户可见矩形、实体、单向平台、支撑、恢复、接口、身份和受影响图；MCP资源刷新后读取Console。若修改C#／asmdef，必须主动MCP请求编译并证明该轮完成／新程序集加载，不能只看空Console。仍先完成功能／内容，用户逐房看效果，最后统一运行验收，不回F02、不自行全量或长测试。

## 新对话建议首步

读取本文件及第一关回执，确认网页／Unity现场；等待或读取用户第二关的新导出文件，只审查本次明确交付的房间。先列出普通地形、背景、原生平台、碰撞、只读恢复／危险、入口出口和待配对差异，再完成可审阅备份与实现。常规明确授权工作直接推进，不反复要求用户确认既定顺序。


## 后续网页工具补充：房形与图层（2026-11-02）

用户指出PrologueB原固定单屏内容不应被候选1×2标签误导，要求网页支持修改房形及清晰分层。本机8794已添加“修改房形”及常驻背景/主体/装饰/平台/碰撞/保护边显示与单组编辑。**本轮未更改用户Chrome草稿或任何Unity资产，PrologueB尚未收到用户新JSON，仍未写回。** 原rooms.json不变，1×2来自旧候选字段，不是网页根据截图自动推断。

新增patch.roomShape={size:[W,H],anchor:'top-left',contentTransform:'none'}。左上世界锚点保留，frame按42W×24H重算；导出sourceFrame保留基线，frame为草稿框。普通地形/平台/机关不自动移动或裁切，框外内容保留并提示；超出槽网的原接口及portEdits暂不参与预览/裁切，记录仍保留，扩框可恢复。写回必须显式处理roomShape并复核镜头/保护边/恢复/危险与邻接，不能因来源frame不同而覆盖稿，也不能只更新Room尺寸冒称完成。

源码备份：.utmp/room-lab-shape-layers-20261102/。23项Node检查通过；独立IAB验证1×1保存重载及分组开关，原Chrome未触碰。仅本机更新，未发布线上版本，未更改缓存主键/校准备份/基线指纹；刷新原页面可载入新代码。


## 最新接续：第二关已采用(4).json（2026-11-02）

第二关现已完成1×1写回、保存重开759矩形核对，第一关未变。以[第二关回执](prologue-b-web-writeback-20261102.md)及其accepted-draft-state为准，上文“第二关未授权/未写回”保留为历史。A→B已同宽相对边范围[-11,3]单向配对；第二关仅世界放置下移14，保留用户关内布局。B→C暂存待第三关定稿，不能恢复旧连接。只采用PrologueB，其他草稿不采用。网页右侧框已简化，原Chrome缓存与rooms.json保持。后续同时核对A、B已采用指纹，防止新导出夹带旧patch重放。无Play/统一验收/正式路线采用/提交推送。


## 最新接续：规则地形已接入（2026-11-02）

用户授权先完成规则地形，前两关亦迁移。32个原内容Scene主体10824格改为现有EmberTerrainTile，保存重开43296顶点与原外观一致；其他组件/平台/碰撞/Room/Graph不变。详见[规则接入与写回契约](terrain-rules-20261102.md)。后续必读此文再处理JSON：先加载terrain-rules目录再materialize；规则项走ResolveDraftTile，前两关使用Aligned资产和单位矩阵，不能再用原普通Tile矩阵脚本。A/B采用状态新增sceneSha256Current，优先用它核对当前资产；旧sourceFingerprint/rooms.json冻结不变，旧稿不能因SHA变化被重放。网页规则笔刷同步主体/碰撞并刷新邻域；装饰/草皮/原生平台仍手工。原Chrome缓存不变，8794服务已恢复，未上线部署。


## 最新线上发布：第8版公开免登录（2026-11-02）

用户明确授权将现有线上网址改为公开免ChatGPT登录，并同步最新功能。平台确认access_mode=public/revision2；第8版部署succeeded，源提交3999243a5d575fa84fe7006936e6cb2f11f91a5f。规则地形、房形修改、独立图层及简化相机框已上线，网址不变。详情见evidence/terrain-rules-20261102/public-site-release.json。原custom访问边界已被本次明确授权替代；仍不授权Unity主仓库提交推送。

增加noindex/nofollow/noarchive和robots.txt Disallow以减少收录，但公开网址不是访问保护。没有上传用户下载的草稿JSON、本机缓存或备份；localhost8794与线上localStorage仍独立，不导入旧稿覆盖本地。原rooms.json保持冻结。

部署与公开权限均成功，当前网络HTTP及独立IAB均被Cloudflare拦截，Ray a5422187bdd62aec；不能把此拦截误报为仍需GPT登录，也不以重新修改权限解决。线上浏览器功能复核尚受此限制，本机最新27项Node检查通过。


## 第9版：房框外工作区恢复（2026-11-02）

用户明确要求42×24仅作房框参考，框外需暂存背景、再拖回。移除绘制、粘贴、框选起点和拖动坐标的房框限制；网格延伸到整个可见工作区，允许负坐标。初始取景保持房框加少量留白，“适合画布”包含可见框外内容。框外内容保存在草稿/导出中，写回前复核，不自动裁切。不得再次把相机简化要求解释为禁止框外编辑。

线上第9版部署succeeded，公开权限保持；源b47b1b091a682bf90f3da051c182ecde6aed21d4。10项直接相关Node检查通过，独立IAB实测77项背景移至负坐标后框外重新抓取拖回、框外粘贴77项与撤销，browser error空。本机原8794同步，不操作用户原Chrome缓存，不改Unity。详见evidence/terrain-rules-20261102/workspace-release.json。


## 第10版：保护边颜色统一（2026-11-02）

用户指出编辑中间状态保护边深浅有误导性，本轮只改网页显示，不采用该截图布局。旧Sprite和新补边改用同一中性色，所有可见墙段合并为一个路径单次透明填色，避免重叠变亮；去掉相机外遮罩压暗底边。入口仍是真实几何缺口，单向/落脚支撑保留原画法，选中仍有高亮。4项相关Node检查及独立IAB预览通过，无browser error。线上第10版succeeded，公开权限保持，本机8794同步，原Chrome草稿/缓存/备份及Unity不变。证据evidence/terrain-rules-20261102/protection-view-release.json。


## 第11版：显式规则框填与主体唯一占位（2026-11-02）

用户要求规则填充更易找到、主体同层不可堆叠。画布上方新增规则笔刷和规则框填，自动切主体主层（非草皮/细节层），矩形填充同步碰撞，重复填充替换不增叠，单次5000格上限，可撤销且支持框外。手工同层绘制按相交范围替换；移动/微调/对齐/粘贴在提交前拒绝新建或加重的主体/碰撞同层重叠，并恢复未提交的预览。不同图层及背景/装饰仍可叠放，旧稿重叠只提示、不自动删。修复roomShape+whiteFrame分支漏掉规则求值，以及规则配置在带查询ES模块实例间不一致的测试问题。

12项直接相关Node检查通过，独立IAB实测20格框填及重复填充新增数不变，粘贴到已占主体整次拒绝，browser error空。线上第11版succeeded，源433f0c6086391c72ae35c847983a7c3097177c06；本机同步，不操作用户原Chrome或Unity，不采用本轮截图布局。证据evidence/terrain-rules-20261102/fill-release.json。















## 2026-11-09 Travel 单屏与载具修复
真正房间定义改为1×1（42×24）；统一镜头视口限界修复，载具显示层纠正。真实FW登载和正式加载集成通过，288项数学检查及24项运行时镜头检查通过。完整路线仍待人工确认。详情：travel-single-screen-camera-carrier-fix-20261109.md（passability-20261107 证据目录）。不改变既有全覆盖通关结论。

