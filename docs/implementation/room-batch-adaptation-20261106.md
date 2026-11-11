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

# 剩余关卡：逐关确认、本地归档、集中写回

2026-11-06 用户调整工作方式：剩余关卡仍逐关查看、修改和确认；确认版本先保存本地，最后统一写入 Unity 并同步发布网页。此规则替代此前每确认一关就保存发布的节奏。

## 森林 A–E 接口 r2 已确认，待集中写回（2026-11-07）

已冻结[候选与总图指纹](evidence/forest-red-ports-r2-20261107/approval.json)。[当前森林 18 关总图](evidence/forest-red-ports-r2-20261107/forest.png) · [更新后的写回提示词](evidence/forest-interface-audit-20261107/batch-writeback-prompt.md)。A–D 四个七格侧口及 E 封边按 r2 采用，运行时验证留到集中写回。07 r4 与 08／09 左井 r2 的确认继续有效。

**K 仍待布局决定。** 21「螳螂同行」和 22「下落的螳螂」的完整房框重叠 42 × 14 格，当前总图只显示玩法区。老项目 22 直连 16，现有 Graph 中间有 FallingMantisApproach。确认最终摆放和过渡路线前，暂缓关联空间变更；其余独立组可继续。[r2 坐标、关联接口、验收与处理范围](evidence/forest-red-ports-r2-20261107/handoff.md)

### r2 制作记录

A 保留七格侧口，将 12 原来降低一格的洞顶修平至木柱，并补齐框内缺失的十一格顶排。另图标出两房框的七格高差。B、C、D 重新衔接岩台、草沿和背景，C 的右岸接回原单向板。集中采用需在 r1 上叠加 r2；本轮仅本地候选。[对照、整图与本地差量](evidence/forest-red-ports-r2-20261107/handoff.md)

## 森林 A–E 接口修正 r1（2026-11-07，几何基线）

11／12 成对接平。按 Mountain 原碰撞，16 分别接 18 的下口、上口和 19 的左口，18 与 19 之间经 16 绕行。候选四个侧口的实物与槽心现已逐对核对，18／19 的上下封边相贴。08／09 左井 r2 的坐标保持。仅保存本地候选；上一轮红圈审计保留作修正前对照，K 的房框重叠另案处理。[整图、局部与写回清单](evidence/forest-red-ports-r1-20261107/handoff.md)

## 08／09 左井 r2 已确认，森林接口静态复核（2026-11-07）

07 r4、08／09 双井实拼及其左井 r2 为当前集中写回来源。已保存[左井确认清单](evidence/forest-08-09-left-sill-r2-20261107/approval.json)。森林 18 关共复核 22 处接口与路线位置。A–E 为几何错位或封闭，F–I 为可见接缝与岩顶台阶，J–M 为预留口、房框重叠和旧规格。圈注仅登记观察。集中写回前需要分别处理路线决策与美术复看。

[最新森林总图](evidence/forest-08-09-left-sill-r2-20261107/forest.png) · [圈注与测量](evidence/forest-interface-audit-20261107/handoff.md) · [新对话写回提示词](evidence/forest-interface-audit-20261107/batch-writeback-prompt.md)

## 08／09 左井接缝 r2 制作记录（现已确认）

[调整前、遮挡与消隐对照](evidence/forest-08-09-left-sill-r2-20261107/comparison.png) · [05–10 连片](evidence/forest-08-09-left-sill-r2-20261107/route.png) · [森林总图](evidence/forest-08-09-left-sill-r2-20261107/forest.png) · [相对上一版的美术差量](evidence/forest-08-09-left-sill-r2-20261107/visual-delta.json)。

旧隐藏墙的上缘为横排纯黑填充，09 枝叶也在同一房界收边。r2 将 08 左井上部的遮挡图修成随岩壁降低一至三格的凹面，原隐藏墙控制整片消隐；09 的叶片跨房界接入 08 的暗岩，井背改用居中切片消除四分之一格的露底，08 的编号挪到图外侧。此轮仅修改左井视觉，继承上一版的四格净口、两格单向板及两格回落缝。已静态比对右井与关内其他区域；正式触发、回落及跨房加载留待集中写回后验证。07 r4 的冻结状态沿用。

## 07 r4 已确认，08／09 双井实拼与森林总图（2026-11-07）

[07 r4 冻结清单](evidence/jumpmushroom-pillar-seam-r4-20261107/approval.json) · [森林 18 关总图](evidence/forest-08-09-paired-20261107/forest.png) · [05–10 连片](evidence/forest-08-09-paired-20261107/route.png) · [双井与隐藏墙两态](evidence/forest-08-09-paired-20261107/mouths.png) · [本地候选与机关映射](evidence/forest-08-09-paired-20261107/candidate.json)。

07 r4 已获确认。08/09 本轮为待审的本地候选，森林前段沿用 r2 摆放。08 和 09 的 42 格共边位于 Y=53.5，左井 X=[57.5,61.5)，右井 X=[81.5,85.5)。09 左井下段左移两格，井壁、踏面草边和距共边两格的单向板一起处理，向左留两格回落；右井沿用共边处的左侧两格单向板，向右回落。08 左井的原隐藏墙保留，两态图只切换其视觉层；两关在左井沿用暗岩底衬，消隐后可见。已静态核对边界实体、板面位置、四个活动单向碰撞的身份和 Effector 配置。候选数据中平台局部位移与房间刚性位移分开记录。原总图留作历史对照。集中写回时同步 Graph、整关世界坐标、出生／检查点恢复点；实际触发、上行与回落待统一试玩。

## 07 保留右岸小跳台，07／08 接口美术 r4（本地待审）

[整关与接缝实拼对照](evidence/jumpmushroom-pillar-seam-r4-20261107/comparison.png) · [纯接缝图](evidence/jumpmushroom-pillar-seam-r4-20261107/seam.png) · [局部映射](evidence/jumpmushroom-pillar-seam-r4-20261107/seam-mapping.json)。从当前保存版恢复荆棘右岸两格宽小石台的原高度、碰撞形状、顶面草沿和侧壁；右侧蘑菇、高处木挑台与旧井口沿用 r3 撤除方案。07／08 低口仍为齐平的七格净高；入口两侧采用同一片枝叶轮廓，暗岩沿顶壁伸入门内，草边使用原片错开。08 调整限于背景贴片。图为原像素静态拼接，待审后集中采用。

## 07 右侧平台和蘑菇撤除 · r3 本地参考

[调整前后与 08 入口实拼](evidence/jumpmushroom-right-clear-r3-20261107/comparison.png) · [07 干净整关图](evidence/jumpmushroom-right-clear-r3-20261107/room.png)。关闭右上井口，撤掉高处的木挑台、草台和附着装饰；右侧蘑菇与其下小石柱一起收平，草地接右侧低口。保留左侧蘑菇、荆棘及 08 原入口。拼接按 r2 房间摆放。本轮取自最近保存的 JumpMushroom-after.json，原图逐像素复现，并仅使用活动实体层核对开口。更正 r2 的数据口径：旧回读及非活动碰撞层混算得出的三格不适用于当前版，07 低口原本已有七格净高，本次无须额外抬高。仅供看图，玩法尚未试玩，Unity 与网页待集中采用。

## 森林前段接口 r2 · 07 单出口，08 与 09 全宽对接（本地提案待审）

[接口预览](evidence/forest-06-09-seam-r2-20261107/proposal.png) · [房框、槽位和实际碰撞行核对](evidence/forest-06-09-seam-r2-20261107/build.py)

取消 07 右上 Top/4 及上一版提出的右上横道，右上蘑菇和落脚台保留。05–07 相对已保存版整组平移（−8.5，−9.5），08 平移（−8.5，+7.5），09 上移 3.125，10 作为定位基准。07 Right/2 直接接 08 现有 Left/4，踏面同高，07 原侧口净高三格，拟在靠门一侧向上修四格。08 原入口、检查点和左侧隐藏墙留在关内原位。08 顶与 09 底在 Y=53.5、X=54.5 至 96.5 整边相接，Top/0 接 Bottom/0、Top/3 接 Bottom/3；两口各四格。09 左底实物口拟左移两格，右底原两格单向板与两格回落缝保留。06→07、09→10 接续沿用。候选阶段需实测蘑菇反弹上方净空、低口双向通行、左井消隐及回落。现仅记录布局建议，32 关总图和正式场景版本仍为此前状态。

## 森林前段 06–09 接口复核（2026-11-07，本地方案待审）

老森林在蘑菇教学分出右行与直上两路，蘑菇森林另有上口；破碎道路与蘑菇森林的共边封闭。建议以反向弹射为定位基准，保留前四关的相对位置，将教学上井的出口转接到蘑菇森林左井上段，08 的两个顶口各接 09 的四格底口。已核对拟定房框和槽位，隐藏墙切换、七格侧口及双向落脚留待候选验证。当前 32 关图仍展示原确认版本。

[老图、现状、方案对照](evidence/forest-06-09-seam-study-20261107/comparison.png) · [接口局部](evidence/forest-06-09-seam-study-20261107/junction.png) · [原始门洞与拟配对清单](evidence/forest-06-09-seam-study-20261107/handoff.md)

## 32 关审阅总图（2026-11-07）

山顶 r2 已确认并冻结。32 关已按章内坐标拼成一张图，序章 4 关、森林 18 关、山顶 10 关。图中采用已保存的关卡画面及最新本地候选，包含飞行螳螂右口、岔路长段左口及墙与跳跃东侧的联动修改。山顶天空按静态取景展示，章节之间分区排列。森林部分标准房框与接口的待办继续保留。正式写回、发布及玩法验收仍按集中计划进行。

[全尺寸总图](evidence/adapted-world-atlas-20261107/world.png) · [逐关来源及坐标](evidence/adapted-world-atlas-20261107/sources.json) · [山顶 r2 确认清单](evidence/top-east-edge-r2-20261107/approval.json)

## 当前基准

- 孤独的贴纸已完成正式写入与发布，不回退、不重复采用。
- 网页采用副本：`unity-2592b35695d2759a09b4`，13 关；发布提交 `9243acf03f045a9932927ba66c702184d1641e47`。
- 用户已确认蒲公英接力 r2 左侧绿色接缝，包含飞行螳螂右口的局部联动候选，标记为已确认／待批量写回；休息处 r2 及岔路长段底口局部已获用户确认、待批量写回；岔路长段r2已获用户确认并冻结；墙间蒲公英r3已确认并冻结；无平台跳跃r3已确认并冻结；下一关螳螂上方的风r2已确认并冻结；森林尽头r3已确认并冻结；螳螂同行及与岔路的两处侧口美术已确认，下落的螳螂已确认并冻结；山顶入口随云移动已确认并冻结，墙与跳跃 r2 已确认并冻结，从墙到云 r2 已冻结，两朵云 r1 已确认并冻结，跟随云朵 r1 已确认并冻结，跳向另一侧 r1 已确认并冻结，乘云到另一侧 r1 已确认并冻结，接近山顶 r3 已确认并冻结，近在咫尺 r2 已确认并冻结，山顶 r2 已确认并冻结。单关确认不触发正式保存或发布。

## 执行流程

1. 按关卡顺序，以老项目原始场景及原玩法路线为参照，应用已确认的瓦片、图层、碰撞和出入口规范。正式 Unity 当前文件用于身份、行为、引用和写回基准核对，不将已移动的内容误当老项目原版。
2. 每关输出原版/候选对照、关键改动说明与需要审阅的接口局部。先做本地几何、资源映射、碰撞/伤害范围及机关身份检查，尽早发现问题；候选检查不等于 Unity 保存后验证或 Play 验收。
3. 用户确认后，将该具体版本登记为“已确认／待批量写回”。候选数据、预览、旧到新资源映射、机关变更清单、源文件哈希、接口依赖和确认内容均保存到本地 evidence 目录；不能只保存一张预览图。
4. 然后继续下一关，单关确认不触发正式 Unity 保存、网页基准更新或发布。继续修改候选时保留已确认版本；影响已确认布局、美术或玩法的变更重新展示对应差异。
5. 全部目标关卡确认后，汇总最终队列和邻关接缝对照；用户发起统一写回时，按已确认版本执行一轮集中采用、核对和网页发布。未确认或有未解决冲突的版本不混入。

## 接口与集中采用

- 2026-11-07 最新选择：螳螂同行与岔路长段这两个侧口按各自 Unity 房框和实际端口版本的 Aperture 成对确定，侧口7格。旧记录中的4格实物口仅按各关历史范围理解。

- 2026-11-07用户明确的持续接口美术要求：后续经授权新增或补边的接口也沿用螳螂上方的风r2标准，原生边缘/草皮连续，少量独立苔藓过渡，避免纯黑填充截断边缘、竖描边或重复方框；局部前后和实际接缝预览核对。保留原出入口及玩法路线，该美术标准不构成新增、移动、缩窄或封闭原通道的授权。
- 邻关接口按成对关系维护：位置、方向、4 格净口、平台/回落净空和外围碰撞一起检查。涉及已采用邻关的修改也须列入候选依赖清单；不能在适配当前关时暗改邻关。
- 孤独的贴纸右下口仍为 4 格实物口，未登记邻关连接；后续按真实路线和邻关适配结果决定，不自动连接下一关。
- 集中采用前重核源文件哈希，保护用户期间的 Unity 修改，备份受影响文件。按房间记录预检/保存/重开回执，失败停在明确房间，续接不重复已经成功的写入。集中执行不代表不可追踪的一次巨型写入。
- 完成 Unity 引用、身份/行为、图层、碰撞与接口核对后，从实际保存结果统一更新网页采用副本；统一构建、发布一次并回读。若修改 C#/asmdef，仍须按正式规范主动请求并确认本轮编译完成。
- 保留旧素材、GUID、roomId 和原机关身份；冻结 rooms.json 不重新导出，不清理草稿/缓存/备份，不提交推送 Unity 主仓库，不自行全量或长测试。

## 本批队列

| 关卡 | 已确认候选版本/目录 | 状态 | 邻关依赖与待办 |
| --- | --- | --- | --- |
| 蒲公英接力左口＋飞行螳螂右口局部 | [r2绿色接缝对照与记录](evidence/dandelionbounce-left-seam-preview-20261106/handoff.md) | 已确认／待批量写回（2026-11-06用户明确确认左侧这版） | 两级短台阶与4格净空，成对采用；后续不得改动已确认左侧。蒲公英接力右上口已随休息处r2配对确认，采用时合并两份已确认依赖。 |
| 休息处上下口＋岔路长段底口局部 | [r2完整对照与出口修正](evidence/rest-top-exit-r2-20261106/handoff.md) | 已确认／待批量写回（用户：可以，就按这个来，我们继续下一关） | 底口与蒲公英配对不变；Top/3改为x240—244，中心(242,127.5)，新补2格单向踏板。岔路长段Bottom/3局部同步，整关r2亦已确认；旧细节引用须在批量采用前补精确映射。 |
| 岔路长段整关 | [r2出入口美术修整](evidence/crossroad-mouth-polish-20261107/handoff.md) | 已确认／待批量写回（2026-11-07；approval.json冻结） | 已确认底口45片保持；六个侧口本关过渡已做，邻关仍需成对核对。实际4格侧口与当前代码7格侧槽声明的差异须在集中采用前同步解决。 |
| 墙间蒲公英 | [r3左下空洞填满及原版对照](evidence/between-wall-dandelion-bottom-r3-20261107/handoff.md) | 已确认／待批量写回（2026-11-07；approval.json冻结） | Left/2与岔路长段Right/8同边界(255,133)，4格净口；保留两屏框和原坠落危险。旧细节精确映射、正式侧口契约及写入后引用/碰撞验证待集中处理。 |
| 无平台跳跃 | [r3恢复左侧上下两个原通道](evidence/platformless-jump-two-left-ports-r3-20261107/handoff.md) | 已确认／待批量写回（2026-11-07；approval.json冻结） | 原左上口4格、左下口6格与封闭岩顶保持；r2误封上口的4格新增补边已撤销。与岔路长段Right/5及上方现行图的连接差异待另行解决，不强改原口。保留历史入口反冲恢复待验；旧图精确映射与正式侧槽契约待集中处理。 |
| 螳螂上方的风 | [r2接口美术衔接](evidence/wind-above-mantis-mouth-polish-r2-20261107/handoff.md) | 已确认／待批量写回（2026-11-07；approval.json冻结） | 原左口4格、右侧连续开放区及右上缺口保持；不为当前图挖底口或封原口。42×24仅取景，正式两屏框未改；整体连接/摆放、旧图映射及采用后验证待集中处理。 |
| 森林尽头 | [r3单屏底部置空方案](evidence/end-of-forest-open-bottom-r3-20261107/handoff.md) | 已确认／待批量写回（2026-11-07；approval.json冻结） | 单屏42×24已确认：保留三处落脚区与间距；拟收掉右背面10片无贴图碰撞并收窄章节出口检测区；r3按用户要求撤销126片新增地基，下方置空、原坠落伤害保持。终点旗身份、网页坠落伤害、连接/相机/章节切换及旧图映射待核对。 |
| 螳螂同行＋岔路长段两处侧口 | [接口与隐藏墙美术候选](evidence/travel-crossroad-mouth-art-20261107/handoff.md) · [森林原坐标成对几何](evidence/travel-crossroad-forest-pair-20261107/handoff.md) | [已确认／待集中写回](evidence/travel-crossroad-mouth-art-20261107/approval.json) | 原森林 X=203；两侧口各7格，左下九格坠落伤害，岔路至休息处底口4格。美术候选保留两个独立的消隐归属，新增4片原像素合成切片待登记。岔路其他侧口和上方邻关的标准框另行配对。 |
| 下落的螳螂 | [老森林整关与右侧接口](evidence/falling-mantis-old-forest-20261107/handoff.md) | [已确认／待集中写回](evidence/falling-mantis-old-forest-20261107/approval.json) | 老图右口 X=203，踏面 Y=167.75，净高7格。岔路对侧差量独存，正式过渡房和下方标准框另行协调。 |
| 随云移动（山顶入口） | [已确认的本地版本](evidence/move-with-cloud-old-summit-20261107/approval.json) | 已确认／待集中写回 | 原踏面 X=20、Y=1.75，含墙与跳跃六格左缘指定图。 |
| 墙与跳跃 | [r2 确认清单](evidence/wall-and-jump-edge-r2-20261107/approval.json) | 基准已确认／待集中写回 | 东侧踏面另有从墙到云 r2 联动差量，已随该关确认。 |
| 从墙到云 | [r2 两端整平与板面核对](evidence/from-wall-to-cloud-flat-r2-20261107/handoff.md) | 已确认／待集中写回 | 左侧十一格平地，右侧岩台和两格单向板齐平。[冻结清单](evidence/from-wall-to-cloud-flat-r2-20261107/approval.json)。 |
| 两朵云 | [r1 整关、首跳与左右接口](evidence/two-cloud-old-summit-20261107/handoff.md) | 已确认／待集中写回 | 从整平板助跑可落首云，右口同高接长六格，与跟随云朵按七格净空配对。[冻结清单](evidence/two-cloud-old-summit-20261107/approval.json)。 |
| 跟随云朵 | [r1 与两端实物对照](evidence/follow-cloud-old-summit-20261107/handoff.md) | 已确认／待集中写回 | 左口接续已确认平地；右崖保留原落脚点，接平至「跳向另一侧」七格西口。[冻结清单](evidence/follow-cloud-old-summit-20261107/approval.json)。 |
| 跳向另一侧 | [r1、整关与两端实拼](evidence/jump-to-other-side-old-summit-20261107/handoff.md) | 已确认／待集中写回 | 保留双格破碎平台与右侧短板，落地后同高延长两格以连接乘云到另一侧。[冻结清单](evidence/jump-to-other-side-old-summit-20261107/approval.json)。 |
| 乘云到另一侧 | [r1 单屏预览、路线与两侧接缝](evidence/follow-cloud-to-other-side-old-summit-20261107/handoff.md) | 已确认／待集中写回 | 西接已确认岩台，保留乘云着陆段，落地后两级接「接近山顶」。[冻结清单](evidence/follow-cloud-to-other-side-old-summit-20261107/approval.json)。 |
| 接近山顶 | [r3 冻结清单](evidence/near-top-east-wall-r3-20261107/approval.json) | 已确认／待集中写回 | 右壁外沿补齐，四格直井、左侧两格回落与上下两段单向板已确认。 |
| 近在咫尺 | [r2 三格岩坎与整关对照](evidence/very-close-east-ledge-r2-20261107/handoff.md) | [已确认／待集中写回](evidence/very-close-east-ledge-r2-20261107/approval.json) | 底口接接近山顶，右岸落地后一次跃上三格岩坎，Right/0 接山顶 Left/1。 |
| 山顶 | [r2 右端补边与单屏整关](evidence/top-east-edge-r2-20261107/handoff.md) | [已确认／待集中写回](evidence/top-east-edge-r2-20261107/approval.json) | 西侧与近在咫尺 r2 接平。峰顶插旗点与右坡结局触发在集中采用后分别验证。 |

状态依次为：候选待确认 → 已确认／待批量写回 → 已保存待核对 → 已核对待发布 → 已发布。确认记录须关联具体候选版本，不能只记录“用户同意”。















## 2026-11-09 Travel 单屏与载具修复
真正房间定义改为1×1（42×24）；统一镜头视口限界修复，载具显示层纠正。真实FW登载和正式加载集成通过，288项数学检查及24项运行时镜头检查通过。完整路线仍待人工确认。详情：travel-single-screen-camera-carrier-fix-20261109.md（passability-20261107 证据目录）。不改变既有全覆盖通关结论。

